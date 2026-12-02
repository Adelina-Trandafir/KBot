Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>The opening balances of the partner (slice AV01-08, <c>gridSolduri</c>).</summary>
Partial Public Class ParteneriForm

    ' ── Opening balances of the partner (slice AV01-08) ─────────────────────────

    ' Without the accounts API the window has no balances section: its two rows take no room.
    Private Sub HideSolduri()
        navDetalii.SetItemVisible(ViewSoldKey, False)
        viewSolduri.Visible = False
    End Sub

    Private Function SoldAvailable() As Boolean
        Return _conturiApi IsNot Nothing AndAlso _session IsNot Nothing
    End Function

    Private Function AccountItem(account As ContDisponibil) As KBotComboGroupedItem
        Dim symbol As String = If(account.Simbol, String.Empty).Trim()
        Dim group As String = symbol.Substring(0, Math.Min(3, symbol.Length))
        If Not String.IsNullOrWhiteSpace(account.DenumireSintetic) Then
            group &= $" — {account.DenumireSintetic}"
        End If
        Dim caption As String = If(String.IsNullOrWhiteSpace(account.Denumire), symbol, $"{symbol} — {account.Denumire}")
        If _severalChapters Then caption &= $" ({account.Capitol})"
        Return New KBotComboGroupedItem(caption, group, caption, account)
    End Function

    ' Only active accounts are offered for new balances. The account id travels with the selected item.
    Private Async Function EnsureConturiAsync() As Task
        If _conturi IsNot Nothing Then Return
        Dim k_list As IReadOnlyList(Of ContDisponibil) = Await _gate.RunAsync(
            Function() _conturiApi.GetConturiDisponibileAsync(CancellationToken.None)).ConfigureAwait(True)
        If IsDisposed OrElse _conturi IsNot Nothing Then Return
        _severalChapters = k_list.Select(Function(k_c) k_c.Capitol).Distinct(StringComparer.Ordinal).Count() > 1
        Dim accounts As New Dictionary(Of Integer, KBotComboGroupedItem)()
        Dim captions As New HashSet(Of String)(StringComparer.CurrentCultureIgnoreCase)
        Dim k_items As New List(Of Object)()
        For Each account As ContDisponibil In k_list.OrderBy(Function(c) c.Simbol, StringComparer.Ordinal).
                ThenBy(Function(c) c.Denumire, RomanianText).ThenBy(Function(c) c.Capitol, StringComparer.Ordinal)
            If accounts.ContainsKey(account.IdCont) Then Continue For
            Dim item As KBotComboGroupedItem = AccountItem(account)
            accounts.Add(account.IdCont, item)
            If captions.Add(item.Text) Then k_items.Add(item)
        Next
        gridSolduri.Column(ColSCont).ComboItems = k_items
        _conturi = accounts
        If k_items.Count = 0 Then tips.SetToolTipText(gridSolduri, "Planul de conturi nu are conturi active.")
    End Function

    ' UI boundary: shows the balances of the partner for the working year. A stale answer (another partner was picked meanwhile) is dropped.
    Private Async Sub ShowSolduri(k_p As Partener)
        Dim k_version As Integer = Interlocked.Increment(_soldVersion)
        Try
            _soldReady = False
            _soldTouched = False
            gridSolduri.Enabled = False
            _soldFilling = True
            Try
                gridSolduri.ClearRows()
            Finally
                _soldFilling = False
            End Try
            If Not SoldAvailable() Then Return
            lblSolduri.Text = If(k_p Is Nothing, "Solduri inițiale", $"Solduri inițiale — anul {_session.An.ToString(CultureInfo.InvariantCulture)}")
            If k_p Is Nothing Then Return
            Await EnsureConturiAsync().ConfigureAwait(True)
            If IsDisposed OrElse k_version <> _soldVersion Then Return
            Dim k_rows As IReadOnlyList(Of SoldPartener) = New List(Of SoldPartener)()
            If k_p.IdPartener.HasValue Then
                Dim k_id As Integer = k_p.IdPartener.Value
                Dim k_an As Integer = _session.An
                k_rows = Await _gate.RunAsync(
                    Function() _conturiApi.GetSolduriPartenerAsync(k_id, k_an, CancellationToken.None)).ConfigureAwait(True)
            End If
            If IsDisposed OrElse k_version <> _soldVersion Then Return
            FillSolduri(k_rows)
            _soldReady = True
            gridSolduri.Enabled = True
        Catch ex As ApiException
            GlobalErrorLog.Write("ParteneriForm.ShowSolduri", ex)
            If Not IsDisposed AndAlso k_version = _soldVersion Then ShowWarning(ex.Message, "Solduri inițiale")
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.ShowSolduri", ex)
            If Not IsDisposed AndAlso k_version = _soldVersion Then
                ShowWarning("Soldurile inițiale nu au putut fi încărcate. Detalii în jurnalul de erori.", "Solduri inițiale")
            End If
        End Try
    End Sub

    Private Sub FillSolduri(k_rows As IEnumerable(Of SoldPartener))
        _soldFilling = True
        gridSolduri.BeginUpdate()
        Try
            gridSolduri.ClearRows()
            For Each k_s As SoldPartener In k_rows.OrderBy(Function(s) s.Simbol, StringComparer.Ordinal).
                    ThenBy(Function(s) s.Denumire, RomanianText).ThenBy(Function(s) s.Capitol, StringComparer.Ordinal)
                Dim item As KBotComboGroupedItem = Nothing
                If Not _conturi.TryGetValue(k_s.IdCont, item) Then
                    item = AccountItem(New ContDisponibil With {
                        .IdCont = k_s.IdCont, .Simbol = k_s.Simbol, .Denumire = k_s.Denumire, .Capitol = k_s.Capitol,
                        .DenumireSintetic = k_s.DenumireSintetic})
                End If
                Dim k_row As KBotDataRow = gridSolduri.AddRow()
                k_row.Tag = k_s
                k_row(ColSCont) = item
                k_row(ColSSid) = k_s.SoldDebitor
                k_row(ColSSic) = k_s.SoldCreditor
                k_row(ColSRpd) = k_s.RulajDebitor
                k_row(ColSRpc) = k_s.RulajCreditor
                k_row(ColDelete) = DeleteCaption
            Next
            gridSolduri.AddRow().Tag = SpareBalanceTag
        Finally
            gridSolduri.EndUpdate()
            _soldFilling = False
        End Try
        gridSolduri.ClearDirty()
    End Sub

    Private Sub GridSolduri_ComboItemsRequested(sender As Object, e As KBotComboItemsEventArgs) Handles gridSolduri.ComboItemsRequested
        If e.ColumnKey <> ColSCont Then Return
        Dim current As KBotComboGroupedItem = TryCast(gridSolduri(e.ColumnKey, e.RowIndex), KBotComboGroupedItem)
        If current Is Nothing OrElse e.Items.Contains(current) Then Return

        ' Keep the saved account selectable in this cell even when it is inactive or its caption matches another account.
        e.Items = e.Items.Cast(Of KBotComboGroupedItem)().
            Where(Function(item) Not StringComparer.CurrentCultureIgnoreCase.Equals(item.Text, current.Text)).
            Append(current).
            OrderBy(Function(item) DirectCast(item.Tag, ContDisponibil).Simbol, StringComparer.Ordinal).
            ThenBy(Function(item) DirectCast(item.Tag, ContDisponibil).Denumire, RomanianText).
            ThenBy(Function(item) DirectCast(item.Tag, ContDisponibil).Capitol, StringComparer.Ordinal).
            Cast(Of Object)().ToList()
    End Sub

    Private Sub GridSolduri_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles gridSolduri.CellFormatting
        If Not ReferenceEquals(e.Row?.Tag, SpareBalanceTag) Then Return
        e.HideButton = e.ColumnKey = ColDelete
        e.ReadOnlyCell = e.ColumnKey <> ColSCont OrElse _conturi.Count = 0
        If e.HideButton Then
            e.Enabled = False
            e.HideGlyph = True
        End If
    End Sub

    ' An amount typed by the operator: empty = 0, two decimals; a negative amount is valid (slice AV19-07).
    Private Shared Function TryAmount(k_text As String, ByRef k_value As Decimal) As Boolean
        Dim k_t As String = If(k_text, String.Empty).Trim()
        If k_t.Length = 0 Then
            k_value = 0D
            Return True
        End If
        If Not Decimal.TryParse(k_t, NumberStyles.Number, CultureInfo.CurrentCulture, k_value) AndAlso
           Not Decimal.TryParse(k_t, NumberStyles.Number, CultureInfo.InvariantCulture, k_value) Then Return False
        k_value = Math.Round(k_value, 2, MidpointRounding.AwayFromZero)
        Return True
    End Function

    Private Shared Function CellAmount(k_cell As Object) As Decimal
        If k_cell Is Nothing Then Return 0D
        If TypeOf k_cell Is Decimal Then Return CDec(k_cell)
        Dim k_v As Decimal
        Return If(TryAmount(Convert.ToString(k_cell, CultureInfo.CurrentCulture), k_v), k_v, 0D)
    End Function

    Private Sub GridSolduri_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridSolduri.CellValidating
        Try
            If _soldFilling Then Return
            If String.Equals(e.ColumnKey, ColSCont, StringComparison.Ordinal) Then
                If Not TypeOf e.ProposedValue Is KBotComboGroupedItem Then
                    e.Cancel = True
                    ShowBalanceEditTip("Alegeți un cont din listă.")
                Else
                    tips.HideNow()
                End If
                Return
            End If
            Dim k_value As Decimal
            If TryAmount(Convert.ToString(e.ProposedValue, CultureInfo.CurrentCulture), k_value) Then
                e.ProposedValue = k_value
                tips.HideNow()
            Else
                e.Cancel = True
                ShowBalanceEditTip("Introduceți o sumă: un număr.")
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridSolduri_CellValidating", ex)
        End Try
    End Sub

    Private Sub ShowBalanceEditTip(message As String)
        tips.ShowAt(Nothing, New KBotToolTipContent With {.Text = message}, Cursor.Position)
    End Sub

    Private Sub GridSolduri_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridSolduri.CellValueChanged
        Try
            If _soldFilling Then Return
            Dim row As KBotDataRow = gridSolduri.Rows(e.RowIndex)
            If ReferenceEquals(row.Tag, SpareBalanceTag) Then
                row.Tag = Nothing
                row(ColDelete) = DeleteCaption
                row(ColSSid) = 0D
                row(ColSSic) = 0D
                row(ColSRpd) = 0D
                row(ColSRpc) = 0D
                gridSolduri.AddRow().Tag = SpareBalanceTag
            End If
            _soldTouched = True
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridSolduri_CellValueChanged", ex)
        End Try
    End Sub

    Private Sub GridSolduri_RowCancelRequested(sender As Object, e As KBotRowCancelEventArgs) Handles gridSolduri.RowCancelRequested
        Try
            If _busy OrElse Not _soldReady OrElse e.RowIndex < 0 OrElse e.RowIndex >= gridSolduri.RowCount Then Return
            If gridSolduri.Rows(e.RowIndex).Tag IsNot Nothing Then Return
            e.Handled = True
            gridSolduri.RemoveRowAt(e.RowIndex)
            _soldTouched = True
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridSolduri_RowCancelRequested", ex)
        End Try
    End Sub

    Private Sub GridSolduri_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles gridSolduri.ButtonClick
        Try
            If e.ColumnKey <> ColDelete OrElse _busy OrElse Not _soldReady Then Return
            If e.RowIndex < 0 OrElse e.RowIndex >= gridSolduri.RowCount Then Return
            If ReferenceEquals(gridSolduri.Rows(e.RowIndex).Tag, SpareBalanceTag) Then Return
            gridSolduri.RemoveRowAt(e.RowIndex)
            _soldTouched = True
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridSolduri_ButtonClick", ex)
        End Try
    End Sub

    ' The balances as the grid shows them; the first row without an account (or an account used twice) is reported and opened.
    Private Function ReadSolduri(ByRef k_problem As String) As List(Of SoldPartener)
        Dim k_list As New List(Of SoldPartener)()
        Dim k_seen As New HashSet(Of Integer)()
        For k_i As Integer = 0 To gridSolduri.RowCount - 1
            Dim k_row As KBotDataRow = gridSolduri.Rows(k_i)
            If ReferenceEquals(k_row.Tag, SpareBalanceTag) Then Continue For
            Dim item As KBotComboGroupedItem = TryCast(k_row(ColSCont), KBotComboGroupedItem)
            Dim k_account As ContDisponibil = TryCast(item?.Tag, ContDisponibil)
            If k_account Is Nothing Then
                k_problem = $"Soldurile inițiale, rândul {k_i + 1}: alegeți contul."
            ElseIf Not k_seen.Add(k_account.IdCont) Then
                k_problem = $"Soldurile inițiale, rândul {k_i + 1}: contul {k_account.Simbol} apare de două ori."
            End If
            If k_problem IsNot Nothing Then
                gridSolduri.EnsureVisible(k_i)
                gridSolduri.EditCell(ColSCont, k_i)
                Return k_list
            End If
            k_list.Add(New SoldPartener() With {
                .IdCont = k_account.IdCont, .Simbol = k_account.Simbol, .Denumire = k_account.Denumire, .Capitol = k_account.Capitol,
                .SoldDebitor = CellAmount(k_row(ColSSid)), .SoldCreditor = CellAmount(k_row(ColSSic)),
                .RulajDebitor = CellAmount(k_row(ColSRpd)), .RulajCreditor = CellAmount(k_row(ColSRpc))})
        Next
        Return k_list
    End Function

End Class
