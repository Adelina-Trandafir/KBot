Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' Slice 00EF-48 -- the page «Trimite la Vercon» of the E-Factura ribbon: the accountant sends received invoices to VERCON, where the Administrator takes them over in «Adaugare NIR».
''' It opens from the ribbon like «Cumpărare» and «Recepții» and stays open. Slice 03EF-16: it is a simplified copy of the view «Trimite la Vercon» of the received invoices, made of
''' the same two pieces: the tree <see cref="EFacturaTree"/> (filters, grouping, «Actualizează», the menu of an invoice, the ticks) and <see cref="VerconTrimitereView"/> (the lines,
''' the accounts, the note, send and take back). The form only puts them together; it has no tree code and no sending code of its own.
''' </summary>
Public Class VerconForm
    Implements IContextAware

    ' ── Slice 0097-18: follows the unit / year of the title bar ─────────────────

    ''' <summary>Asked before the unit or year changes. This page asks nothing when it is closed, so it asks nothing here.</summary>
    Public Function CanFollowAsync(k_kinds As ContextKinds) As Task(Of Boolean) Implements IContextAware.CanFollowAsync
        Return Task.FromResult(True)
    End Function

    ''' <summary>Another unit or year: the page is built again (it holds the old unit's lists, accounts and clients).</summary>
    Public Function OnContextChangedAsync(k_e As ContextChangedEventArgs) As Task(Of ContextReaction) Implements IContextAware.OnContextChangedAsync
        Return Task.FromResult(If(k_e.Has(ContextKinds.Unit) OrElse k_e.Has(ContextKinds.Year), ContextReaction.Rebuilds, ContextReaction.Ignores))
    End Function

    Private ReadOnly _api As IEFacturaApi
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _cts As New CancellationTokenSource()
    Private _detailSeq As Integer

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _gate = ReauthGate.Direct
    End Sub

    ''' <param name="k_api">The E-Factura routes; the shell passes its API client.</param>
    ''' <param name="k_gate">The shell's re-login net.</param>
    ''' <param name="k_unitName">The open unit's name, shown in the title.</param>
    ''' <param name="k_year">The year chosen in K-BOT; only the invoices dated in it are listed (0 = all years).</param>
    Public Sub New(k_api As IEFacturaApi, k_gate As ReauthGate, k_unitName As String, k_year As Integer)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        capBar.Text = "Trimite la Vercon" & If(k_year > 0, $" {k_year}", String.Empty) &
                      If(String.IsNullOrWhiteSpace(k_unitName), String.Empty, " — " & k_unitName)
        arbore.Initialize(k_api, k_gate, k_year)
        arbore.AttachVercon(trimitere)
    End Sub

    ' UI boundary (Load, async Sub): logs and swallows; the tree tells its own failures.
    Private Async Sub VerconForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If _api Is Nothing Then Return
            arbore.TickMode = EFacturaTickMode.Vercon
            Await arbore.LoadAsync(Nothing).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("VerconForm.VerconForm_Load", ex)
            ShowTreeNotice("Datele pentru Vercon nu au putut fi citite. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Sub

    Private Sub VerconForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            _cts.Cancel()
        Catch ex As Exception
            GlobalErrorLog.Write("VerconForm.VerconForm_FormClosing", ex)
        End Try
    End Sub

    Private Sub ShowTreeNotice(k_text As String, k_kind As NoticeKind)
        ntfMesaj.Show(k_text, k_kind)
        ntfMesaj.Visible = True
    End Sub

    Private Sub Arbore_LoadStarted() Handles arbore.LoadStarted
        ntfMesaj.Clear()
        ntfMesaj.Visible = False
    End Sub

    Private Sub Arbore_Notice(k_text As String, k_kind As NoticeKind) Handles arbore.Notice
        Try
            ShowTreeNotice(k_text, k_kind)
        Catch ex As Exception
            GlobalErrorLog.Write("VerconForm.Arbore_Notice", ex)
        End Try
    End Sub

    ' The menu of an invoice offers to take off its links with a DDF: they come with the detail of the invoice, read when it is pressed.
    Private Async Sub Arbore_InvoicePressed(k_p As EFacturaPrimita) Handles arbore.InvoicePressed
        Try
            arbore.CurrentId = k_p.IdPrimita
            Await ReadDetailAsync(k_p.IdPrimita).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("VerconForm.Arbore_InvoicePressed", ex)
        End Try
    End Sub

    Private Async Sub Arbore_LinksChanged(k_idPrimita As Integer) Handles arbore.LinksChanged
        Try
            If arbore.CurrentId = k_idPrimita Then Await ReadDetailAsync(k_idPrimita).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("VerconForm.Arbore_LinksChanged", ex)
        End Try
    End Sub

    ' Never throws: a failure becomes a line in the notice (the menu then has no row to take a link off).
    Private Async Function ReadDetailAsync(k_idPrimita As Integer) As Task
        Try
            Dim k_mySeq As Integer = Interlocked.Increment(_detailSeq)
            arbore.Detail = Nothing
            Dim k_detail As EFacturaPrimitaDetaliu = Await _gate.RunAsync(Function() _api.GetPrimitaAsync(k_idPrimita, _cts.Token)).ConfigureAwait(True)
            If IsDisposed OrElse k_mySeq <> _detailSeq Then Return
            arbore.Detail = k_detail
        Catch ex As OperationCanceledException
            ' The page was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("VerconForm.ReadDetailAsync", ex)
            If Not IsDisposed Then ShowTreeNotice(ex.Message, NoticeKind.Error)
        Catch ex As Exception
            GlobalErrorLog.Write("VerconForm.ReadDetailAsync", ex)
            If Not IsDisposed Then ShowTreeNotice("Factura nu a putut fi citită. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Function

End Class
