Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice KE21: what the view «Recepții» of the received invoices does with the invoices of the tree (the tick boxes, the filter and the buttons are the tree's, EFacturaTree).
Partial Public Class FacturiCumparareView

    Private ReadOnly _keStates As New Dictionary(Of Integer, EFacturaKeStare)()
    Private _keSetSeq As Integer

    ''' <summary>
    ''' Gives the view the invoices it works on: the ticked ones; with none ticked, the one pressed (an invoice a reception already covers is then only looked at, read-only). The state of
    ''' each (its angajamente, links, lines) is read once and kept until the list is read again. A failure becomes a line in the notice of the view. Never throws.
    ''' </summary>
    Private Async Function ApplyReceptiiSetAsync() As Task
        Try
            Dim k_mySeq As Integer = Interlocked.Increment(_keSetSeq)
            Dim k_invoices As List(Of EFacturaPrimita) = arbore.CheckedInvoices()
            Dim k_viewOnly As Boolean
            If k_invoices.Count = 0 Then
                Dim k_shown As EFacturaPrimita = ShownInvoice()
                If k_shown Is Nothing Then
                    receptii.ClearInvoice()
                    RaiseEvent ReceptiiActionChanged(Me, EventArgs.Empty)
                    Return
                End If
                k_invoices.Add(k_shown)
                k_viewOnly = KeReceptiiView.IsCovered(k_shown) AndAlso Math.Abs(k_shown.Total) >= 0.01D
            End If
            For Each k_p As EFacturaPrimita In k_invoices
                If _keStates.ContainsKey(k_p.IdPrimita) Then Continue For
                Dim k_id As Integer = k_p.IdPrimita
                Dim k_state As EFacturaKeStare = Await _gate.RunAsync(Function() _api.GetKeAsync(k_id, _cts.Token)).ConfigureAwait(True)
                If IsDisposed OrElse k_mySeq <> _keSetSeq Then Return
                _keStates(k_id) = k_state
            Next
            If IsDisposed OrElse k_mySeq <> _keSetSeq Then Return
            If k_viewOnly Then
                receptii.EnterViewing(k_invoices(0), _keStates(k_invoices(0).IdPrimita))
            Else
                receptii.ShowInvoices(k_invoices, _keStates, _angajamentCode)
            End If
            RaiseEvent ReceptiiActionChanged(Me, EventArgs.Empty)
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.ApplyReceptiiSetAsync", ex)
            KeNotice(ex.Message, NoticeKind.Error)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.ApplyReceptiiSetAsync", ex)
            KeNotice("Recepțiile facturilor nu au putut fi afișate. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Function

    ' The message goes in the notice of the view (the detail, with its own notice, is hidden while the view «Recepții» is on screen).
    Private Sub KeNotice(k_text As String, k_kind As NoticeKind)
        DirectCast(receptii, IKeAngajamenteHost).ShowNotice(k_text, k_kind)
    End Sub

    ' ── The button of proposals of a supplier (the button is the tree's) ───────

    ' UI boundary (async Sub): the window only PROPOSES (nothing is saved until the accountant presses «Leagă» in it); when it wrote links the list is read again.
    Private Async Sub Arbore_ProposalsRequested(k_free As List(Of EFacturaPrimita)) Handles arbore.ProposalsRequested
        Try
            If _api Is Nothing OrElse receptii.Busy Then Return
            Dim k_written As Integer
            ' The supplier's angajamente are saved on the server (slice 0121-05): the window needs none sent.
            Using k_dialog As New KePropuneriForm(_api, _gate, EFacturaTree.SupplierName(k_free), k_free.Select(Function(k_p) k_p.IdPrimita), New List(Of String)())
                If k_dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
                k_written = k_dialog.Legate
            End Using
            If IsDisposed Then Return
            _keStates.Clear()
            Await ReloadAsync().ConfigureAwait(True)
            If IsDisposed Then Return
            KeNotice($"{k_written} {If(k_written = 1, "factură legată", "facturi legate")} de recepții.", NoticeKind.Success)
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_ProposalsRequested", ex)
            KeNotice(ex.Message, NoticeKind.Error)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_ProposalsRequested", ex)
            KeNotice("Propunerile nu au putut fi făcute. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Sub

    ' ── An invoice a reception covers: the link is taken off ────────────────────

    ' SLICE-KE20-06: the standard delete button of a reception row of an invoice only looked at. A row can represent several links, one per classification of the same reception.
    Private Async Sub Receptii_UnlinkRequested(k_invoice As EFacturaPrimita, k_links As EFacturaKeLegatura()) Handles receptii.UnlinkRequested
        Try
            If receptii.Busy OrElse IsDisposed Then Return
            Dim k_reception As EFacturaKeLegatura = k_links(0)
            Dim k_label As String = k_reception.DescriereR
            If k_reception.DataR.HasValue Then k_label = $"{k_label} ({k_reception.DataR.Value:dd.MM.yyyy})".Trim()
            Dim k_receptionText As String = If(String.IsNullOrWhiteSpace(k_label), "recepția selectată", $"recepția «{k_label}»")
            If KBotMessage.Show(FindForm(), $"Eliminați din K-BOT asocierea facturii {k_invoice.NrFact} cu {k_receptionText}?",
                                "Recepții", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            receptii.SetBusy(True)
            Try
                Dim k_id As Integer = k_invoice.IdPrimita
                Dim k_state As EFacturaKeStare = Await _gate.RunAsync(Function() _api.GetKeAsync(k_id, _cts.Token)).ConfigureAwait(True)
                If IsDisposed Then Return
                If Not k_state.PoateScrie Then
                    KeNotice("Numai un utilizator cu rolul «Contabil» poate elimina asocierea facturilor cu recepțiile.", NoticeKind.Warning)
                    Return
                End If
                Dim k_rowIds As New HashSet(Of Integer)(k_links.Select(Function(k_link) k_link.IdLegatura))
                Dim k_currentLinks As List(Of EFacturaKeLegatura) = k_state.Legaturi.Where(Function(k_link) k_rowIds.Contains(k_link.IdLegatura)).ToList()
                Dim k_removalError As Exception = Nothing
                Try
                    For Each k_link As EFacturaKeLegatura In k_currentLinks
                        Dim k_idLink As Integer = k_link.IdLegatura
                        Await _gate.RunAsync(Function() _api.RemoveKeLegaturaAsync(k_id, k_idLink, _cts.Token)).ConfigureAwait(True)
                        If IsDisposed Then Return
                    Next
                Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                    k_removalError = ex
                    GlobalErrorLog.Write("FacturiCumparareView.Receptii_UnlinkRequested", ex)
                End Try
                _keStates.Clear()
                Await ReloadAsync().ConfigureAwait(True)
                If IsDisposed Then Return
                If k_removalError IsNot Nothing Then
                    KeNotice(If(TypeOf k_removalError Is ApiException, k_removalError.Message,
                                "Eliminarea asocierii nu s-a încheiat. Detalii în jurnalul de erori."), NoticeKind.Error)
                ElseIf k_currentLinks.Count > 0 Then
                    KeNotice($"Asocierea facturii {k_invoice.NrFact} cu {k_receptionText} a fost eliminată.", NoticeKind.Success)
                End If
            Finally
                If Not IsDisposed Then receptii.SetBusy(False)
            End Try
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.Receptii_UnlinkRequested", ex)
            KeNotice(ex.Message, NoticeKind.Error)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Receptii_UnlinkRequested", ex)
            KeNotice("Asocierea nu a putut fi eliminată. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Sub

End Class
