Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Text.RegularExpressions
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV19-01: the bank accounts of the partner (<c>gridConturi</c>, table <c>Parteneri_Conturi</c>). The last row is
''' empty: an IBAN typed in it adds an account. At most one account is «implicit», the one proposed on documents. The
''' bank follows the IBAN (AVACONT_COMUN.BIC) while it is empty or was filled that way. An account a code of the grid
''' below uses cannot be removed. The accounts are saved with the partner.
''' </summary>
Partial Public Class ParteneriForm

    Private Const ColAIban As String = "iban"
    Private Const ColABanca As String = "banca"
    Private Const ColAImplicit As String = "implicit"
    Private Const ColAId As String = "id_cont"
    Private Const AccountsCaption As String = "Conturi"

    ' The shape of an IBAN; the server also checks the two check digits.
    Private Shared ReadOnly IbanShape As New Regex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$", RegexOptions.CultureInvariant)
    Private Shared ReadOnly SpareAccountTag As New Object()

    Private ReadOnly _deletedAccounts As New List(Of Integer)()
    Private _accountsFilling As Boolean

    Private Sub FillAccounts(k_p As Partener)
        _accountsFilling = True
        gridConturi.BeginUpdate()
        Try
            gridConturi.ClearRows()
            _deletedAccounts.Clear()
            If k_p Is Nothing Then Return
            For Each k_a As PartenerCont In k_p.Conturi
                Dim k_row As KBotDataRow = gridConturi.AddRow()
                k_row(ColAId) = If(k_a.IdCont.HasValue, CObj(k_a.IdCont.Value), Nothing)
                k_row(ColAIban) = k_a.Iban
                k_row(ColABanca) = k_a.Banca
                k_row(ColAImplicit) = k_a.Implicit
                k_row(ColDelete) = DeleteCaption
            Next
            AddSpareAccount()
        Finally
            gridConturi.EndUpdate()
            _accountsFilling = False
        End Try
        gridConturi.ClearDirty()
    End Sub

    Private Sub AddSpareAccount()
        Dim k_row As KBotDataRow = gridConturi.AddRow()
        k_row.Tag = SpareAccountTag
        k_row(ColAImplicit) = False
    End Sub

    ' The accounts typed so far, as the codes offer them.
    Private Function AccountIbans() As List(Of String)
        Dim k_list As New List(Of String)()
        For k_i As Integer = 0 To gridConturi.RowCount - 1
            Dim k_iban As String = CellText(gridConturi(ColAIban, k_i))
            If k_iban.Length > 0 Then k_list.Add(k_iban)
        Next
        Return k_list
    End Function

    Private Shared Function CellText(k_value As Object) As String
        Return If(Convert.ToString(k_value, CultureInfo.CurrentCulture), String.Empty).Trim()
    End Function

    ' An IBAN is written without spaces and in capitals; the operator sees it so in the cell.
    Private Shared Function CompactIban(k_text As String) As String
        Return New String(If(k_text, String.Empty).Where(Function(k_ch) Not Char.IsWhiteSpace(k_ch)).ToArray()).ToUpperInvariant()
    End Function

    Private Sub GridConturi_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles gridConturi.CellFormatting
        If Not ReferenceEquals(e.Row?.Tag, SpareAccountTag) Then Return
        e.HideButton = e.ColumnKey = ColDelete
        e.ReadOnlyCell = e.ColumnKey <> ColAIban
        If e.HideButton OrElse e.ColumnKey = ColAImplicit Then
            e.Enabled = False
            e.HideGlyph = True
        End If
    End Sub

    Private Sub GridConturi_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridConturi.CellValidating
        Try
            If _accountsFilling Then Return
            If e.ColumnKey = ColABanca Then
                e.ProposedValue = CellText(e.ProposedValue)
                Return
            End If
            If e.ColumnKey <> ColAIban Then Return
            Dim k_iban As String = CompactIban(CellText(e.ProposedValue))
            Dim k_problem As String = Nothing
            If k_iban.Length = 0 Then
                If Not ReferenceEquals(gridConturi.Rows(e.RowIndex).Tag, SpareAccountTag) Then
                    k_problem = "Scrieți contul sau scoateți rândul."
                End If
            ElseIf Not IbanShape.IsMatch(k_iban) Then
                k_problem = "Nu este un IBAN: 2 litere, 2 cifre de control și restul contului."
            ElseIf Enumerable.Range(0, gridConturi.RowCount).Any(
                    Function(k_i) k_i <> e.RowIndex AndAlso
                                  String.Equals(CellText(gridConturi(ColAIban, k_i)), k_iban, StringComparison.Ordinal)) Then
                k_problem = "Contul există deja la acest partener."
            End If
            If k_problem Is Nothing Then
                e.ProposedValue = k_iban
                tips.HideNow()
            Else
                e.Cancel = True
                ShowBalanceEditTip(k_problem)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridConturi_CellValidating", ex)
        End Try
    End Sub

    Private Sub GridConturi_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridConturi.CellValueChanged
        Try
            If _accountsFilling Then Return
            Dim k_row As KBotDataRow = gridConturi.Rows(e.RowIndex)
            If e.ColumnKey = ColAIban Then
                Dim k_old As String = CellText(e.OldValue)
                Dim k_new As String = CellText(e.NewValue)
                If ReferenceEquals(k_row.Tag, SpareAccountTag) Then
                    If k_new.Length = 0 Then Return
                    k_row.Tag = Nothing
                    k_row(ColDelete) = DeleteCaption
                    FollowBank(k_row, k_old, k_new)
                    AddSpareAccount()
                Else
                    RenameAccountInCodes(k_old, k_new)
                    FollowBank(k_row, k_old, k_new)
                End If
            ElseIf e.ColumnKey = ColAImplicit AndAlso TypeOf e.NewValue Is Boolean AndAlso CBool(e.NewValue) Then
                For k_i As Integer = 0 To gridConturi.RowCount - 1
                    If k_i <> e.RowIndex Then gridConturi.Rows(k_i)(ColAImplicit) = False
                Next
                gridConturi.Invalidate()
            End If
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridConturi_CellValueChanged", ex)
        End Try
    End Sub

    ' The bank of the new IBAN replaces an empty one, or the one the old IBAN had given.
    Private Sub FollowBank(k_row As KBotDataRow, k_old As String, k_new As String)
        Dim k_bank As String = BankFromIban(k_new)
        If k_bank.Length = 0 Then Return
        Dim k_now As String = CellText(k_row(ColABanca))
        If k_now.Length = 0 OrElse String.Equals(k_now, BankFromIban(k_old), StringComparison.Ordinal) Then
            k_row(ColABanca) = k_bank
            gridConturi.Invalidate()
        End If
    End Sub

    ' A corrected IBAN stays on the codes that used it.
    Private Sub RenameAccountInCodes(k_old As String, k_new As String)
        If k_old.Length = 0 Then Return
        For k_i As Integer = 0 To gridCoduri.RowCount - 1
            If String.Equals(CellText(gridCoduri(ColCont, k_i)), k_old, StringComparison.Ordinal) Then
                gridCoduri.Rows(k_i)(ColCont) = k_new
            End If
        Next
        gridCoduri.Invalidate()
    End Sub

    ' The first code of the grid that uses this account («angajament-indicator»), or "".
    Private Function CodeUsing(k_iban As String) As String
        For k_i As Integer = 0 To gridCoduri.RowCount - 1
            If String.Equals(CellText(gridCoduri(ColCont, k_i)), k_iban, StringComparison.Ordinal) Then
                Dim k_ang As String = CellText(gridCoduri(ColCodAng, k_i))
                Dim k_ind As String = CellText(gridCoduri(ColCodInd, k_i))
                Return If(k_ind.Length = 0, k_ang, k_ang & "-" & k_ind)
            End If
        Next
        Return String.Empty
    End Function

    ' Esc twice removes an account just typed.
    Private Sub GridConturi_RowCancelRequested(sender As Object, e As KBotRowCancelEventArgs) Handles gridConturi.RowCancelRequested
        Try
            If _busy OrElse e.RowIndex < 0 OrElse e.RowIndex >= gridConturi.RowCount Then Return
            If gridConturi.Rows(e.RowIndex).Tag IsNot Nothing OrElse gridConturi(ColAId, e.RowIndex) IsNot Nothing Then Return
            If CodeUsing(CellText(gridConturi(ColAIban, e.RowIndex))).Length > 0 Then Return
            e.Handled = True
            gridConturi.RemoveRowAt(e.RowIndex)
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridConturi_RowCancelRequested", ex)
        End Try
    End Sub

    Private Sub GridConturi_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles gridConturi.ButtonClick
        Try
            If e.ColumnKey <> ColDelete OrElse _busy Then Return
            If e.RowIndex < 0 OrElse e.RowIndex >= gridConturi.RowCount Then Return
            If ReferenceEquals(gridConturi.Rows(e.RowIndex).Tag, SpareAccountTag) Then Return
            If Not gridCoduri.CommitPendingEdit() Then Return
            Dim k_iban As String = CellText(gridConturi(ColAIban, e.RowIndex))
            Dim k_code As String = CodeUsing(k_iban)
            If k_code.Length > 0 Then
                KBotMessage.Show(Me, $"Contul {k_iban} este folosit la codul de angajament {k_code}." & vbLf &
                                 "Alegeți acolo alt cont, apoi scoateți-l.", AccountsCaption,
                                 MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_id As Object = gridConturi(ColAId, e.RowIndex)
            If k_id IsNot Nothing Then _deletedAccounts.Add(Convert.ToInt32(k_id, CultureInfo.InvariantCulture))
            gridConturi.RemoveRowAt(e.RowIndex)
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridConturi_ButtonClick", ex)
        End Try
    End Sub

    ' The accounts as the grid shows them; the first row without an IBAN is reported and opened.
    Private Function ReadAccounts(ByRef k_problem As String) As List(Of PartenerCont)
        Dim k_list As New List(Of PartenerCont)()
        For k_i As Integer = 0 To gridConturi.RowCount - 1
            Dim k_row As KBotDataRow = gridConturi.Rows(k_i)
            If ReferenceEquals(k_row.Tag, SpareAccountTag) Then Continue For
            Dim k_iban As String = CellText(k_row(ColAIban))
            If Not IbanShape.IsMatch(k_iban) Then
                k_problem = $"Conturile, rândul {k_i + 1}: completați un IBAN sau scoateți rândul."
                gridConturi.EnsureVisible(k_i)
                gridConturi.EditCell(ColAIban, k_i)
                Return k_list
            End If
            Dim k_id As Object = k_row(ColAId)
            k_list.Add(New PartenerCont() With {
                .IdCont = If(k_id Is Nothing, CType(Nothing, Integer?), Convert.ToInt32(k_id, CultureInfo.InvariantCulture)),
                .Iban = k_iban,
                .Banca = CellText(k_row(ColABanca)),
                .Implicit = TypeOf k_row(ColAImplicit) Is Boolean AndAlso CBool(k_row(ColAImplicit))})
        Next
        Return k_list
    End Function

End Class
