Option Strict On
Imports System.Globalization
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «Ordine de plata» window (slice AV02-10): the shell. A vertical bar like the one of «Operatii contabile» chooses the page; for now «OP Cod Bare»
''' (<see cref="OpuriPage"/>, the Access forms OPuri and OPuri_sub), «OP Multiplu» (OPME) comes later. The window works on the subunit and the year the application had
''' when it opened (it is modal); the subunit is chosen in the application's title bar before opening (a selector inside the window comes with the edit sub-slices).
''' </summary>
Public Class OpuriForm
    Implements IPopupCaptionContext

    Private _closeAfterCommit As Boolean
    Private ReadOnly _session As SessionContext
    Private _idSubunitate As Integer?
    ' Slice AV02-16: the application's caption bar (its subunit choices, «Toate» included, are the ones of this window's bar) and what the page was bound with.
    Private ReadOnly _mainBar As KBotCaptionBar
    Private _api As IOpuriApi
    Private _opApi As IOperatiiApi
    Private _gate As ReauthGate
    Private _switching As Boolean
    ' Slice OP02-01: the viewer of the PDF of the order, made the first time a PDF is shown (Adobe does not start with the window).
    Private _pdfViewer As IFacturaPdfViewer

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <param name="k_api">The API of the orders of payment.</param>
    ''' <param name="k_opApi">The API of the posting windows: the partners, their accounts and open invoices.</param>
    ''' <param name="k_gate">Runs a call and, when the session expired, signs in again.</param>
    ''' <param name="k_session">The application's session: the year and the subunit of the title bar.</param>
    ''' <param name="k_mainBar">The application's caption bar: this window's subunit selector holds its choices, and a pick goes to it.</param>
    Public Sub New(k_api As IOpuriApi, k_opApi As IOperatiiApi, k_gate As ReauthGate, k_session As SessionContext, Optional k_mainBar As KBotCaptionBar = Nothing)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_opApi)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_session)
        InitializeComponent()
        _session = k_session
        _idSubunitate = k_session.IdSubunitate
        _mainBar = k_mainBar
        _api = k_api
        _opApi = k_opApi
        _gate = k_gate
        ShowSubunits()
        SetCaption()
        BindPage()
    End Sub

    Private Sub BindPage()
        pageCodBare.Bind(_api, _opApi, _gate, _session, _idSubunitate, SubunitIds())
    End Sub

    ' Slice AV02-16: the window's selector holds the choices of the application's one, «Toate» included (the orders of every subunit can be listed).
    Private Sub ShowSubunits()
        If _mainBar Is Nothing Then Return
        Dim k_items As IReadOnlyList(Of KeyValuePair(Of String, String)) = _mainBar.GetSelectorItems(KBotCaptionBar.SelectorSubunit)
        Dim k_key As String = _mainBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit)
        If Not k_items.Any(Function(k_p) String.Equals(k_p.Key, k_key, StringComparison.Ordinal)) Then k_key = Nothing
        capBar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_items, k_key, p_showSingleChoice:=True)
    End Sub

    ' Every subunit of the selector, without «Toate».
    Private Function SubunitIds() As List(Of Integer)
        Dim k_ids As New List(Of Integer)()
        If _mainBar Is Nothing Then Return k_ids
        For Each k_p As KeyValuePair(Of String, String) In _mainBar.GetSelectorItems(KBotCaptionBar.SelectorSubunit)
            Dim k_id As Integer
            If Integer.TryParse(k_p.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, k_id) Then k_ids.Add(k_id)
        Next
        Return k_ids
    End Function

    ' UI boundary (event handler): the order in work is settled first; on Cancel the selector stays where it is. The application's bar takes the pick as one of its own.
    Private Async Sub CapBar_SelectorChanged(sender As Object, e As CaptionSelectorChangedEventArgs) Handles capBar.SelectorChanged
        Try
            If _session Is Nothing OrElse _mainBar Is Nothing OrElse _switching OrElse
               Not String.Equals(e.Selector, KBotCaptionBar.SelectorSubunit, StringComparison.Ordinal) Then Return
            If String.Equals(e.Key, capBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit), StringComparison.Ordinal) Then Return
            _switching = True
            Try
                If Not Await pageCodBare.CommitAsync().ConfigureAwait(True) Then Return
                If IsDisposed Then Return
                _mainBar.PickSelector(KBotCaptionBar.SelectorSubunit, e.Key)
                If IsDisposed OrElse Not String.Equals(_mainBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit), e.Key, StringComparison.Ordinal) Then Return
                _idSubunitate = _session.IdSubunitate
                capBar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, e.Key)
                BindPage()
            Finally
                _switching = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.CapBar_SelectorChanged", ex)
        End Try
    End Sub

    ' The save cannot be awaited inside FormClosing: the window cancels the closing, settles the order in work (the question of unsaved work), and closes after it.
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            If _session IsNot Nothing AndAlso Not _closeAfterCommit AndAlso e.CloseReason = CloseReason.UserClosing Then pageCodBare.FlushTyped()
            If _session IsNot Nothing AndAlso Not _closeAfterCommit AndAlso e.CloseReason = CloseReason.UserClosing AndAlso pageCodBare.HasPending Then
                e.Cancel = True
                CommitThenClose()
            End If
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.OnFormClosing", ex)
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub CommitThenClose()
        Try
            If Await pageCodBare.CommitAsync().ConfigureAwait(True) AndAlso Not IsDisposed Then
                _closeAfterCommit = True
                Close()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.CommitThenClose", ex)
        End Try
    End Sub

    ' What the window works on, shown on the application's caption bar while the window is maximised.
    Private ReadOnly Property CaptionYear As Integer? Implements IPopupCaptionContext.CaptionYear
        Get
            Return If(_session Is Nothing, Nothing, CType(_session.An, Integer?))
        End Get
    End Property

    Private ReadOnly Property CaptionSubunitId As Integer? Implements IPopupCaptionContext.CaptionSubunitId
        Get
            Return _idSubunitate
        End Get
    End Property

    Private Sub SetCaption()
        Dim k_year As String = If(_session Is Nothing, String.Empty, " · " & _session.An.ToString(CultureInfo.InvariantCulture))
        capBar.Text = "K-BOT — Ordine de plată · OP cod bare" & k_year
        Text = capBar.Text
    End Sub

    ' ── The PDF over the data (slice OP02-01) ───────────────────────────────────

    ' UI boundary (event of the page): the PDF covers the right side only; the tree stays.
    Private Sub Page_PdfReady(sender As Object, e As OpuriPdfEventArgs) Handles pageCodBare.PdfReady
        Try
            If _pdfViewer Is Nothing Then
                _pdfViewer = New FacturaPdfViewer()
                Dim k_surface As Control = _pdfViewer.Surface
                k_surface.Dock = DockStyle.Fill
                pnlPdf.Controls.Add(k_surface)
                ThemeManager.Apply(k_surface)
            End If
            pnlPdf.Visible = True
            pnlPdf.BringToFront()
            _pdfViewer.ShowDocument(e.Path)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.Page_PdfReady", ex)
            KBotMessage.Show(Me, "PDF-ul nu a putut fi afișat. Detalii în jurnalul de erori.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' The data of the order are shown again: the viewer lets go of the document.
    Private Sub HidePdf()
        Try
            If Not pnlPdf.Visible Then Return
            pnlPdf.Visible = False
            _pdfViewer?.Clear()
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.HidePdf", ex)
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim k_p As ThemePalette = ThemeManager.Current.Palette
            ' The form background IS the 1px outline of the window (Padding(3)).
            BackColor = k_p.BorderColor
            For Each k_c As Control In New Control() {tlyMain, pnlWork, pnlHost, splitPagina, pnlPdf}
                k_c.BackColor = ThemeManager.Current.PanelBack()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
