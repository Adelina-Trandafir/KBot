Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' The partners of the tables (slice AV04-02). A code is unique only inside its unit, so every partner is kept: a stored line is shown by its
' IdPartener, a typed or chosen code is looked up among the partners of the article's chapter, and a cell that was not changed keeps its IdPartener.
Partial Public Class SablonSalariiView

    ''' <summary>The partner a cell was filled with: its code as shown and its IdPartener (0 = none).</summary>
    Private Structure CellPartner
        Public Code As String
        Public Id As Integer
    End Structure

    ''' <summary>Kept on a row of a table (<c>KBotDataRow.Tag</c>): the partners its two partner cells stand for.</summary>
    Private NotInheritable Class RowPartners
        Public Debit As CellPartner
        Public Credit As CellPartner
    End Class

    ' Every partner of every unit: IdPartener -> code.
    Private ReadOnly _partnerById As New Dictionary(Of Integer, String)()
    ' Every partner of every unit: IdPartener -> name.
    Private ReadOnly _partnerNameById As New Dictionary(Of Integer, String)()
    ' The partners of the chapter of the article in front: code -> the IdPartener of each one that carries it.
    Private ReadOnly _chapterPartners As New Dictionary(Of String, List(Of Integer))(StringComparer.OrdinalIgnoreCase)

    Private Sub FillPartnerIds()
        _partnerById.Clear()
        _partnerNameById.Clear()
        For Each k_p As SablonPartenerInfo In _catalog.Parteneri
            _partnerById(k_p.IdPartener) = If(k_p.Cod, String.Empty).Trim()
            _partnerNameById(k_p.IdPartener) = If(k_p.Denumire, String.Empty).Trim()
        Next
    End Sub

    ' The partners a chapter offers: those of the units on its sector+source; when more than one unit is on it and the chapter's own unit is among
    ' them, only that unit's. The partner columns of every table get them: the cell shows the code, the list also the name (and finds it by name).
    Private Sub ShowChapterPartners(k_article As SablonSalariiArticolInfo)
        _chapterPartners.Clear()
        Dim k_items As New List(Of Object) From {String.Empty}
        Dim k_codes As New List(Of String)()
        Dim k_chapter As SablonSubunitInfo = Nothing
        If k_article IsNot Nothing AndAlso _catalog IsNot Nothing Then
            k_chapter = _catalog.Subunitati.FirstOrDefault(Function(k_s) k_s.IdSubunitate = k_article.IdSubunitate)
        End If
        If k_chapter IsNot Nothing Then
            Dim k_onSource As List(Of SablonPartenerInfo) = _catalog.Parteneri.
                Where(Function(k_p) String.Equals(k_p.SursaSector, k_chapter.SursaSector, StringComparison.OrdinalIgnoreCase)).ToList()
            If k_onSource.Select(Function(k_p) k_p.IdUnitate).Distinct().Count() > 1 AndAlso
               k_onSource.Any(Function(k_p) k_p.IdUnitate = k_chapter.IdUnitate) Then
                k_onSource = k_onSource.Where(Function(k_p) k_p.IdUnitate = k_chapter.IdUnitate).ToList()
            End If
            For Each k_p As SablonPartenerInfo In k_onSource
                Dim k_code As String = If(k_p.Cod, String.Empty).Trim()
                If k_code.Length = 0 Then Continue For
                Dim k_ids As List(Of Integer) = Nothing
                If Not _chapterPartners.TryGetValue(k_code, k_ids) Then
                    k_ids = New List(Of Integer)()
                    _chapterPartners(k_code) = k_ids
                    k_codes.Add(k_code)
                End If
                k_ids.Add(k_p.IdPartener)
            Next
        End If
        For Each k_code As String In k_codes
            k_items.Add(PartnerItem(k_code, PartnerNames(_chapterPartners(k_code))))
        Next
        For Each k_grid As KBotDataView In Grids()
            k_grid.Column(ColPartD).ComboItems = k_items
            k_grid.Column(ColPartC).ComboItems = k_items
        Next
    End Sub

    ' An entry of a partner list: its face (what the cell keeps) is the code, its row «code - name».
    Private Shared Function PartnerItem(k_code As String, k_name As String) As KBotComboGroupedItem
        Return New KBotComboGroupedItem(k_code, String.Empty, If(String.IsNullOrEmpty(k_name), k_code, $"{k_code} - {k_name}"), Nothing, k_searchRow:=True)
    End Function

    ' The names behind some partner ids (a code carried by several partners shows them all).
    Private Function PartnerNames(k_ids As IEnumerable(Of Integer)) As String
        Dim k_names As New List(Of String)()
        For Each k_id As Integer In k_ids
            Dim k_name As String = Nothing
            If _partnerNameById.TryGetValue(k_id, k_name) AndAlso k_name.Length > 0 AndAlso Not k_names.Contains(k_name) Then k_names.Add(k_name)
        Next
        Return String.Join(" / ", k_names)
    End Function

    ' Whom a partner cell stands for: the partner it was filled with, else the chapter's partner of that code. Nothing = nobody to name.
    Private Function PartnerTip(k_row As KBotDataRow, k_column As String) As String
        Dim k_text As String = If(CellText(k_row, k_column), String.Empty)
        If k_text.Length = 0 Then Return Nothing
        Dim k_links As RowPartners = LinksOf(k_row)
        Dim k_cell As CellPartner = If(k_column = ColPartD, k_links.Debit, k_links.Credit)
        Dim k_names As String = Nothing
        Dim k_ids As List(Of Integer) = Nothing
        If IsKept(k_cell, k_text) Then
            k_names = PartnerNames({k_cell.Id})
        ElseIf _chapterPartners.TryGetValue(k_text, k_ids) Then
            k_names = PartnerNames(k_ids)
        End If
        Return If(String.IsNullOrEmpty(k_names), Nothing, k_names)
    End Function

    ' A stored side as a cell: the code of its fixed partner whatever unit it belongs to, or empty.
    Private Function StoredPartner(k_id As Integer?) As CellPartner
        Dim k_cell As New CellPartner() With {.Code = String.Empty}
        If k_id.HasValue Then
            k_cell.Id = k_id.Value
            Dim k_code As String = Nothing
            If _partnerById.TryGetValue(k_id.Value, k_code) Then k_cell.Code = k_code
        End If
        Return k_cell
    End Function

    ' Fills the two partner cells of a row from the stored article or line, and remembers whom they stand for.
    Private Sub PutPartners(k_row As KBotDataRow, k_debitId As Integer?, k_creditId As Integer?)
        Dim k_links As New RowPartners() With {.Debit = StoredPartner(k_debitId), .Credit = StoredPartner(k_creditId)}
        k_row(ColPartD) = k_links.Debit.Code
        k_row(ColPartC) = k_links.Credit.Code
        k_row.Tag = k_links
    End Sub

    Private Shared Function LinksOf(k_row As KBotDataRow) As RowPartners
        Dim k_links As RowPartners = TryCast(k_row.Tag, RowPartners)
        If k_links Is Nothing Then
            k_links = New RowPartners() With {
                .Debit = New CellPartner() With {.Code = String.Empty}, .Credit = New CellPartner() With {.Code = String.Empty}}
            k_row.Tag = k_links
        End If
        Return k_links
    End Function

    ' True when the text is still the code of the partner the cell was filled with.
    Private Shared Function IsKept(k_cell As CellPartner, k_text As String) As Boolean
        Return k_cell.Id > 0 AndAlso String.Equals(k_cell.Code, If(k_text, String.Empty), StringComparison.OrdinalIgnoreCase)
    End Function

    ' What a partner cell says: the IdPartener, or Nothing for an empty cell. A code that cannot be tied to one partner gives 0, so the server
    ' refuses the save and names the line (nothing is dropped without being said).
    Private Function PartnerOf(k_row As KBotDataRow, k_column As String) As Integer?
        Dim k_links As RowPartners = LinksOf(k_row)
        Dim k_cell As CellPartner = If(k_column = ColPartD, k_links.Debit, k_links.Credit)
        Dim k_text As String = If(CellText(k_row, k_column), String.Empty)
        If IsKept(k_cell, k_text) Then Return k_cell.Id
        If k_text.Length = 0 Then Return Nothing
        Dim k_ids As List(Of Integer) = Nothing
        If _chapterPartners.TryGetValue(k_text, k_ids) AndAlso k_ids.Count = 1 Then Return k_ids(0)
        Return 0
    End Function

    ' The debit partner of a retention row stands for the same partner as the credit of the article (used when the cell follows it).
    Private Sub FollowArticleCredit(k_retention As KBotDataRow)
        If gridAng.RowCount = 0 Then Return
        Dim k_article As KBotDataRow = gridAng.Rows(0)
        Dim k_id As Integer? = PartnerOf(k_article, ColPartC)
        LinksOf(k_retention).Debit = New CellPartner() With {
            .Code = If(CellText(k_article, ColPartC), String.Empty), .Id = If(k_id.HasValue, k_id.Value, 0)}
    End Sub

    ' The message that refuses a typed partner, Nothing when it is good: empty, the code the cell already stands for, or a code that only
    ' one partner of the chapter carries.
    Private Function PartnerRefusal(k_row As KBotDataRow, k_column As String, k_text As String) As String
        If k_text.Length = 0 Then Return Nothing
        Dim k_links As RowPartners = LinksOf(k_row)
        If IsKept(If(k_column = ColPartD, k_links.Debit, k_links.Credit), k_text) Then Return Nothing
        Dim k_ids As List(Of Integer) = Nothing
        If Not _chapterPartners.TryGetValue(k_text, k_ids) Then Return $"Partenerul «{k_text}» nu există pe sursa capitolului."
        If k_ids.Count > 1 Then
            Return $"Partenerul «{k_text}» există de {k_ids.Count.ToString(CultureInfo.CurrentCulture)} ori pe sursa capitolului; nu se poate ști care este."
        End If
        Return Nothing
    End Function

    ' The list of a partner cell: the chapter's codes, plus the code the cell holds when it is not among them (so passing through changes nothing).
    Private Sub Grid_ComboItemsRequested(sender As Object, e As KBotComboItemsEventArgs) _
        Handles gridAng.ComboItemsRequested, gridRet.ComboItemsRequested, gridVir.ComboItemsRequested, gridNum.ComboItemsRequested
        Try
            If e.ColumnKey <> ColPartD AndAlso e.ColumnKey <> ColPartC Then Return
            Dim k_grid As KBotDataView = DirectCast(sender, KBotDataView)
            If e.RowIndex < 0 OrElse e.RowIndex >= k_grid.RowCount Then Return
            Dim k_text As String = Convert.ToString(k_grid.Rows(e.RowIndex)(e.ColumnKey), CultureInfo.CurrentCulture)
            If String.IsNullOrEmpty(k_text) OrElse e.Items Is Nothing OrElse
               e.Items.Any(Function(k_item) String.Equals(Convert.ToString(k_item, CultureInfo.CurrentCulture), k_text, StringComparison.OrdinalIgnoreCase)) Then Return
            e.Items = New List(Of Object)(e.Items) From {PartnerItem(k_text, PartnerTip(k_grid.Rows(e.RowIndex), e.ColumnKey))}
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiView.Grid_ComboItemsRequested", ex)
        End Try
    End Sub

End Class
