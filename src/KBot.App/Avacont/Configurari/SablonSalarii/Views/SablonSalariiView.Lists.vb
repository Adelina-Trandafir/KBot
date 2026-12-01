Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' The lists and rules around the cells (slice AV04-03): the account list as a tree (class > account), the names shown when the pointer rests on an
' account or partner cell, the window the classification of a new article is chosen in, and the «CM» tick.
Partial Public Class SablonSalariiView

    ' Account symbol -> name.
    Private ReadOnly _accountNames As New Dictionary(Of Integer, String)()
    ' The lines that were stored with «CM» ticked when the articles were read: several ticks of a table stay only among these.
    Private ReadOnly _storedMedicalLeave As New HashSet(Of Integer)()

    ' The account list of the tables' combo columns (grouped by class, like the tree of the chart of accounts), every partner by its id (the partner
    ' lists follow the article in front, see ShowChapterPartners) and the stored «CM» ticks.
    Private Sub FillLists()
        _accounts.Clear()
        _accountNames.Clear()
        FillPartnerIds()
        _storedMedicalLeave.Clear()
        _storedMedicalLeave.UnionWith(_catalog.Articole.SelectMany(Function(k_a) k_a.Linii).
            Where(Function(k_l) k_l.EsteCM AndAlso k_l.IDL > 0).Select(Function(k_l) k_l.IDL))
        Dim k_accountItems As New List(Of Object)(_catalog.Conturi.Count)
        For Each k_c As SablonContInfo In _catalog.Conturi.OrderBy(Function(k_x) k_x.Simbol)
            Dim k_code As String = k_c.Simbol.ToString(CultureInfo.InvariantCulture)
            Dim k_name As String = If(k_c.Denumire, String.Empty).Trim()
            _accounts.Add(k_c.Simbol)
            _accountNames(k_c.Simbol) = k_name
            ' The face of the item is the symbol (what the cell shows once chosen); its row in the list adds the name, and the search finds both.
            k_accountItems.Add(New KBotComboGroupedItem(k_code, ClassCaption(k_code.Substring(0, 1)),
                                                        If(k_name.Length = 0, k_code, $"{k_code} - {k_name}"), k_c.Simbol, k_searchRow:=True))
        Next
        For Each k_grid As KBotDataView In Grids()
            k_grid.Column(ColContD).ComboItems = k_accountItems
            k_grid.Column(ColContC).ComboItems = k_accountItems
        Next
    End Sub

    Private Function ClassCaption(k_digit As String) As String
        Dim k_class As ClasaCont = _catalog.Clase.FirstOrDefault(Function(k_x) k_x.Clasa.ToString(CultureInfo.InvariantCulture) = k_digit)
        Return If(String.IsNullOrWhiteSpace(k_class?.Denumire), $"CLASA {k_digit}", $"CLASA {k_digit} - {k_class.Denumire.Trim()}")
    End Function

    ' ── The names under the pointer ─────────────────────────────────────────────

    ' Every table: resting on an account or partner cell shows whom the code stands for, under the cell (so the code stays readable).
    Private Sub WireCellTips()
        For Each k_grid As KBotDataView In Grids()
            k_grid.CellTooltip.OverlayCell = False
            k_grid.CellTooltipTextProvider = AddressOf CellTip
        Next
    End Sub

    ' UI boundary (the grid asks while painting its tooltip). Nothing = the grid's own behaviour (the whole text of a cut cell).
    Private Function CellTip(k_column As String, k_row As KBotDataRow) As String
        Try
            Select Case k_column
                Case ColContD, ColContC
                    Dim k_name As String = Nothing
                    If _accountNames.TryGetValue(AccountOf(CellText(k_row, k_column)), k_name) AndAlso k_name.Length > 0 Then Return k_name
                Case ColPartD, ColPartC
                    Return PartnerTip(k_row, k_column)
            End Select
            Return Nothing
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiView.CellTip", ex)
            Return Nothing
        End Try
    End Function

    ' ── The classification of a new article ─────────────────────────────────────

    ' The classification the operator chooses for a new article of a chapter; Nothing = none (the window was closed, or there is nothing to choose).
    Private Function PickClassification(k_chapter As SablonSubunitInfo) As String
        Dim k_offered As List(Of SablonSalariiClsfInfo) = _catalog.Clasificatii.
            Where(Function(k_c) String.Equals(k_c.SursaSector, k_chapter.SursaSector, StringComparison.OrdinalIgnoreCase)).ToList()
        If k_offered.Count = 0 Then
            KBotMessage.Show(Me, "Nu există nicio clasificație pe sursa capitolului.", "Șabloane de salarii",
                             MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return Nothing
        End If
        Using k_dialog As New SablonSalariiClsfForm(k_offered, _catalog.NumeClsfE)
            If k_dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return Nothing
            Return k_dialog.SelectedClsf
        End Using
    End Function

    ' ── «CM» (medical leave) ────────────────────────────────────────────────────

    ' A tick beside another tick of the same table is refused: the box goes back and a message names the row that already has it. Rows stored ticked
    ' (articles ported from Access may have several) keep their ticks. True = refused.
    Private Function RefuseSecondMedicalLeave(k_grid As KBotDataView, k_rowIndex As Integer, k_oldValue As Object) As Boolean
        If k_rowIndex < 0 OrElse k_rowIndex >= k_grid.RowCount OrElse Not IsTicked(k_grid.Rows(k_rowIndex)) Then Return False
        Dim k_others As New List(Of KBotDataRow)()
        For k_i As Integer = 0 To k_grid.RowCount - 1
            If k_i <> k_rowIndex AndAlso IsTicked(k_grid.Rows(k_i)) Then k_others.Add(k_grid.Rows(k_i))
        Next
        If k_others.Count = 0 Then Return False
        ' Putting back a stored tick among stored ticks returns the table to what is saved.
        If _storedMedicalLeave.Contains(CellInt(k_grid.Rows(k_rowIndex), ColRef)) AndAlso
           k_others.All(Function(k_r) _storedMedicalLeave.Contains(CellInt(k_r, ColRef))) Then Return False
        k_grid.Rows(k_rowIndex)(ColCm) = k_oldValue
        k_grid.Invalidate()
        Dim k_names As String = String.Join(", ", k_others.Select(Function(k_r) $"«{CellText(k_r, ColExpl)}»"))
        Dim k_where As String = If(k_others.Count = 1, "la rândul", "la rândurile")
        Dim k_message As String = $"«CM» este deja bifat {k_where} {k_names}." & vbLf & "Se poate bifa un singur rând: debifați-l întâi."
        ' Shown after the grid finished its click.
        BeginInvoke(Sub() KBotMessage.Show(Me, k_message, "Șabloane de salarii", MessageBoxButtons.OK, MessageBoxIcon.Warning))
        Return True
    End Function

    Private Shared Function IsTicked(k_row As KBotDataRow) As Boolean
        Dim k_value As Object = k_row(ColCm)
        Return TypeOf k_value Is Boolean AndAlso DirectCast(k_value, Boolean)
    End Function

End Class
