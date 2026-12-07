Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice 03EF-15: the editing of the lines and the two writes (send, take back) of the view «Trimite la Vercon».
Partial Public Class VerconTrimitereView

    ' ── Editing ─────────────────────────────────────────────────────────────────

    ' «Cont Vercon» takes «fără cont», «NU SE TRIMITE» or one of the accounts of the tree; typed text that is none of them is refused.
    Private Sub GridLinii_CellValidating(sender As Object, e As KBotCellValidatingEventArgs)
        Try
            If Not String.Equals(e.ColumnKey, ColCont, StringComparison.Ordinal) Then Return
            Dim k_text As String = Convert.ToString(e.ProposedValue, CultureInfo.InvariantCulture)
            If String.IsNullOrWhiteSpace(k_text) OrElse String.Equals(k_text, FaraCont, StringComparison.CurrentCultureIgnoreCase) Then
                e.ProposedValue = FaraCont
            ElseIf IsExcluded(k_text) Then
                e.ProposedValue = NuSeTrimite
            ElseIf Not _idByLabel.ContainsKey(k_text) Then
                e.Cancel = True
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("VerconTrimitereView.GridLinii_CellValidating", ex)
            e.Cancel = True
        End Try
    End Sub

    Private Sub GridLinii_CellValueChanged(sender As Object, e As KBotCellValueEventArgs)
        Try
            If _filling OrElse Not String.Equals(e.ColumnKey, ColCont, StringComparison.Ordinal) Then Return
            UpdateSummary()
        Catch ex As Exception
            GlobalErrorLog.Write("VerconTrimitereView.GridLinii_CellValueChanged", ex)
        End Try
    End Sub

    ' UI boundary: an account picked in the combo beside the note goes on ALL the lines of the grid (whatever invoices are ticked), whatever they had.
    Private Sub CmbCont_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCont.SelectedIndexChanged
        Try
            If _comboSync OrElse _filling OrElse cmbCont.SelectedIndex < 0 Then Return
            Dim k_text As String = ComboAccount()
            _filling = True
            Try
                For Each k_row As KBotDataRow In gridLinii.Rows
                    k_row(ColCont) = k_text
                Next
            Finally
                _filling = False
            End Try
            gridLinii.Invalidate()
            UpdateSummary()
        Catch ex As Exception
            GlobalErrorLog.Write("VerconTrimitereView.CmbCont_SelectedIndexChanged", ex)
        End Try
    End Sub

    ' UI boundary: an account picked on the header of an invoice goes on ALL its lines, whatever they had.
    Private Sub GridLinii_GroupHeaderValuePicked(sender As Object, e As KBotGroupHeaderValueEventArgs)
        Try
            If Not String.Equals(e.ColumnKey, ColCont, StringComparison.Ordinal) Then Return
            Dim k_text As String = Convert.ToString(e.Value, CultureInfo.InvariantCulture)
            If String.IsNullOrWhiteSpace(k_text) OrElse (Not String.Equals(k_text, FaraCont, StringComparison.CurrentCultureIgnoreCase) AndAlso Not IsExcluded(k_text) AndAlso
                                                         Not _idByLabel.ContainsKey(k_text)) Then Return
            _filling = True
            Try
                For Each k_index As Integer In e.RowIndexes
                    gridLinii.Rows(k_index)(ColCont) = k_text
                Next
            Finally
                _filling = False
            End Try
            gridLinii.Invalidate()
            UpdateSummary()
        Catch ex As Exception
            GlobalErrorLog.Write("VerconTrimitereView.GridLinii_GroupHeaderValuePicked", ex)
        End Try
    End Sub

    ' ── Writing ─────────────────────────────────────────────────────────────────

    Private Function AccountsOf(k_idPrimita As Integer) As List(Of EFacturaVerconContLinie)
        Dim k_list As New List(Of EFacturaVerconContLinie)()
        For Each k_row As KBotDataRow In gridLinii.Rows
            Dim k_tag As LineTag = TryCast(k_row.Tag, LineTag)
            If k_tag Is Nothing OrElse k_tag.IdPrimita <> k_idPrimita Then Continue For
            k_list.Add(New EFacturaVerconContLinie() With {.IdLinie = k_tag.IdLinie, .IdMasina = AccountOf(k_row(ColCont)),
                                                                   .NuSeTrimite = IsExcluded(k_row(ColCont))})
        Next
        Return k_list
    End Function

    ' After a write: the invoices written leave the lines grid (unticked, their state is read again), the others stay as they are; the column «Vercon» shows the new state.
    Private Async Function AfterWriteAsync(k_done As List(Of Integer)) As Task
        For Each k_id As Integer In k_done
            Dim k_state As EFacturaVerconStareFactura = Nothing
            If _states.TryGetValue(k_id, k_state) Then
                For Each k_l As EFacturaVerconLinie In k_state.Linii
                    _choices.Remove(k_l.IdLinie)
                Next
            End If
            _states.Remove(k_id)
            _host.VerconUntick(k_id)
        Next
        Await _host.VerconRefreshTreeAsync().ConfigureAwait(True)
        If IsDisposed Then Return
        FillGrid()
    End Function

    ' UI boundary (async Sub): logs and swallows; a failed invoice is named in a notice and stays with its accounts (the server writes one invoice all or none).
    Private Async Sub BtnTrimite_Click(sender As Object, e As EventArgs) Handles btnTrimite.Click
        Try
            If _api Is Nothing OrElse _busy OrElse _view OrElse Not _canWrite Then Return
            CaptureChoices()
            Dim k_todo As New List(Of Integer)()
            For Each k_row As KBotDataRow In gridLinii.Rows
                Dim k_tag As LineTag = TryCast(k_row.Tag, LineTag)
                If k_tag IsNot Nothing AndAlso Not k_todo.Contains(k_tag.IdPrimita) Then k_todo.Add(k_tag.IdPrimita)
            Next
            If k_todo.Count = 0 Then Return
            ' The partner of each invoice is found by tax code only: the one the server keeps for the code, or the only one, is used without asking; when several have it and none is kept the operator picks (once per tax code) and the server keeps the choice. Closing the box sends nothing.
            Dim k_partnerOf As New Dictionary(Of Integer, Integer)()
            Dim k_byCui As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            For Each k_id As Integer In k_todo
                Dim k_state As EFacturaVerconStareFactura = _states(k_id)
                If k_state.PartenerId.HasValue OrElse k_state.Parteneri.Count <= 1 Then Continue For
                Dim k_cui As String = k_state.Factura.CuiNormalizat
                Dim k_picked As Integer
                If Not k_byCui.TryGetValue(k_cui, k_picked) Then
                    Using k_dialog As New AlegePartenerForm("Trimite la Vercon", $"factura {k_state.Factura.NrFact}", k_cui, k_state.Parteneri)
                        If k_dialog.ShowDialog(FindForm()) <> DialogResult.OK OrElse k_dialog.Selected Is Nothing Then Return
                        k_picked = k_dialog.Selected.IdPartener
                    End Using
                    k_byCui(k_cui) = k_picked
                End If
                k_partnerOf(k_id) = k_picked
            Next
            ntfMesaj.Visible = False
            SetBusy(True)
            Dim k_failures As New List(Of String)()
            Dim k_done As New List(Of Integer)()
            Dim k_note As String = txtNota.Text
            Try
                For Each k_id As Integer In k_todo
                    Dim k_one As Integer = k_id
                    Dim k_name As String = _states(k_id).Factura.NrFact
                    Try
                        Dim k_accounts As List(Of EFacturaVerconContLinie) = AccountsOf(k_one)
                        Dim k_partnerId As Integer? = Nothing
                        Dim k_value As Integer
                        If k_partnerOf.TryGetValue(k_one, k_value) Then k_partnerId = k_value
                        Await _gate.RunAsync(Function() _api.SendVerconAsync(k_one, k_accounts, k_note, k_partnerId, _cts.Token)).ConfigureAwait(True)
                        If IsDisposed Then Return
                        k_done.Add(k_id)
                    Catch ex As OperationCanceledException
                        Throw
                    Catch ex As ApiException
                        GlobalErrorLog.Write("VerconTrimitereView.BtnTrimite_Click", ex)
                        k_failures.Add($"Factura {k_name}: {ex.Message}")
                    End Try
                Next
                Await AfterWriteAsync(k_done).ConfigureAwait(True)
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
            If IsDisposed Then Return
            If k_failures.Count > 0 Then
                ShowNotice(String.Join(vbCrLf, k_failures), NoticeKind.Error)
            ElseIf k_done.Count > 0 Then
                ShowNotice(If(k_done.Count = 1, "O factură a fost trimisă la Vercon.", $"{k_done.Count} facturi au fost trimise la Vercon."), NoticeKind.Success)
            End If
        Catch ex As OperationCanceledException
            ' The page was closed.
        Catch ex As Exception
            GlobalErrorLog.Write("VerconTrimitereView.BtnTrimite_Click", ex)
            If Not IsDisposed Then
                ShowNotice("Trimiterea nu a putut fi făcută. Detalii în jurnalul de erori.", NoticeKind.Error)
                SetBusy(False)
            End If
        End Try
    End Sub

    ' UI boundary (async Sub): logs and swallows; a refusal of the server (e.g. the Administrator took the invoice meanwhile) is said to the operator and the state is read again.
    Private Async Sub BtnRetrage_Click(sender As Object, e As EventArgs) Handles btnRetrage.Click
        Try
            If _api Is Nothing OrElse _busy OrElse Not _modify OrElse Not _canWrite Then Return
            Dim k_id As Integer = _viewId
            If k_id = 0 OrElse Not _states.ContainsKey(k_id) Then Return
            Dim k_state As EFacturaVerconStareFactura = _states(k_id)
            If k_state.Trimitere Is Nothing Then Return
            If KBotMessage.Show(FindForm(), $"Retragi factura {k_state.Factura.NrFact} de la Vercon? Administratorul nu o va mai vedea în lista lui. O poți trimite din nou oricând, și în altă parte (alt cont, altă gestiune).",
                                "Retrage de la Vercon", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            Dim k_sending As Integer = k_state.Trimitere.IdTrimitere
            ntfMesaj.Visible = False
            SetBusy(True)
            Try
                Dim k_withdrawn As Boolean
                Try
                    Await _gate.RunAsync(Function() _api.WithdrawVerconAsync(k_id, k_sending, _cts.Token)).ConfigureAwait(True)
                    k_withdrawn = True
                Catch ex As ApiException
                    GlobalErrorLog.Write("VerconTrimitereView.BtnRetrage_Click", ex)
                    If Not IsDisposed Then KBotMessage.Show(FindForm(), ex.Message, "Retrage de la Vercon", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
                If IsDisposed Then Return
                ' Withdrawn or refused, the state of the invoice changed on the server: it is read again either way.
                _viewId = 0
                Await AfterWriteAsync(New List(Of Integer) From {k_id}).ConfigureAwait(True)
                If IsDisposed Then Return
                If k_withdrawn Then
                    ' The invoice is free again: it is ticked (it was the only one on screen), so its lines are there to be sent where she wants.
                    _supplierNote = _host.VerconRetick(k_id)
                    _host.VerconTicksRead()
                    Await SyncTicksAsync().ConfigureAwait(True)
                    If Not IsDisposed Then ShowNotice("Factura a fost retrasă de la Vercon. O poți trimite acum în altă parte: alege contul și apasă «Trimite la Vercon».", NoticeKind.Success)
                End If
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
        Catch ex As OperationCanceledException
            ' The page was closed.
        Catch ex As Exception
            GlobalErrorLog.Write("VerconTrimitereView.BtnRetrage_Click", ex)
            If Not IsDisposed Then
                KBotMessage.Show(FindForm(), "Retragerea nu a putut fi făcută: " & ex.Message, "Retrage de la Vercon", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                SetBusy(False)
            End If
        End Try
    End Sub

End Class
