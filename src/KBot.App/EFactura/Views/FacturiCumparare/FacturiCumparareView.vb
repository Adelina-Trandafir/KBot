Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice 00EF-18 -- the received e-invoices as one control, used by the «E-Factura» view of the DDF (KBot.App) and by the window with
''' all the received invoices. On the left a TREE: a root «Toate facturile», under it the months, under each month the suppliers
''' (grouped by tax code), under each supplier the invoices (date, number, amount; the dot is neutral for now, its colour will carry a meaning to be decided).
''' The header of the tree has the search button and the filter-options button. On the right the chosen invoice, in VIEWS chosen from
''' a horizontal bar (the pattern of the DDF view): the first view (the supplier and the notes above, the lines below), «Factură PDF» (its own bar: the classic invoice K-BOT draws, the one ANAF
''' draws, and a popup with the attached files), «Atașamente» (the list, to save a file) and «Mesaje» (the last two only when the invoice has some). A right click on an invoice
''' offers «Salvează ca ZIP» and «Salvează ca XML» and, in the DDF view, the manual link.
'''
''' <para>Two modes. WITHOUT a DDF (<see cref="LoadAsync"/> with Nothing): every received invoice of the year. WITH a DDF: ONLY the invoices
''' of the DDF — the supplier is one of its partners (compared by tax code, «RO» and spaces ignored) or the operator linked it by hand
''' (slice 0114-17: the tick that showed all the invoices, with the unlinked ones in grey, is gone from the view of the angajament; an
''' invoice is linked to a DDF from the window with all the received invoices).</para>
'''
''' <para>The control holds no rules: what is linked to what, the amounts and the files come from the server (slice 00EF-17).
''' The embedded PDF viewer is <c>FacturaPdfViewer</c>; the host passes a factory of it (as for the issued invoices).</para>
''' </summary>
Public Class FacturiCumparareView
    Implements IThemedContainer, IPutAway


    Private _api As IEFacturaApi
    Private _gate As ReauthGate
    Private ReadOnly _cts As New CancellationTokenSource()

    Private _year As Integer
    Private _detail As EFacturaPrimitaDetaliu
    Private _shownId As Integer
    Private _seq As Integer
    Private _pdfSeq As Integer
    Private _xmlSeq As Integer
    Private _xmlShownId As Integer

    Private _angajamentView As Boolean

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        InitializeView()
    End Sub

    ''' <param name="k_api">The received-invoice routes; the shell passes its API client.</param>
    ''' <param name="k_gate">The shell's re-login net.</param>
    ''' <param name="k_viewerFactory">Makes the embedded PDF viewer (it lives in the shell's project); Nothing = the PDF view says there is none.</param>
    ''' <param name="k_year">Only the invoices dated in this year are listed when no DDF is given (0 = all years).</param>
    Public Sub New(k_api As IEFacturaApi, k_gate As ReauthGate, k_viewerFactory As Func(Of IFacturaPdfViewer), k_year As Integer)
        InitializeComponent()
        InitializeView()
        Initialize(k_api, k_gate, k_viewerFactory, k_year)
    End Sub

    Private Sub InitializeView()
        ' Slice KE21: the table of angajamente stands in the joker place of the view «Recepții».
        receptii.JokerPane.Controls.Add(angajamente)
        angajamente.Dock = DockStyle.Fill
        AddHandler detalii.navDetaliu.SelectionChanged, AddressOf NavDetaliu_SelectionChanged
        AddHandler detalii.pgPdf.ModeChanged, AddressOf PgPdf_ModeChanged
        AddHandler detalii.pgPdf.AttachmentChosen, AddressOf PgPdf_AttachmentChosen
        AddHandler detalii.pgMesaje.SendRequested, AddressOf PgMesaje_SendRequested
        AddHandler detalii.pgContare.ClasificatieAleasa, AddressOf PgContare_ClasificatieAleasa
        AddHandler detalii.pgContare.SablonAles, AddressOf PgContare_SablonAles
        AddHandler detalii.pgContare.PlatitSchimbat, AddressOf PgContare_PlatitSchimbat
        AddHandler detalii.pgContare.CodAles, AddressOf PgContare_CodAles
        AddHandler detalii.pgContare.ContAles, AddressOf PgContare_ContAles
        AddHandler detalii.pgContare.SalvareStareSchimbata, AddressOf PgContare_SalvareStareSchimbata
    End Sub

    ''' <summary>
    ''' Gives a control made by a designer (the host declares it in its own designer file) what it needs to work. Once, before the first
    ''' <see cref="LoadAsync"/>; parameters as in the constructor.
    ''' </summary>
    Public Sub Initialize(k_api As IEFacturaApi, k_gate As ReauthGate, k_viewerFactory As Func(Of IFacturaPdfViewer), k_year As Integer)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        If _api IsNot Nothing Then Throw New InvalidOperationException("FacturiCumparareView is already initialised.")
        _api = k_api
        _gate = k_gate
        _year = k_year
        arbore.Initialize(k_api, k_gate, k_year)
        arbore.AttachVercon(detalii.pgVercon)
        arbore.OfferAccounting = True
        detalii.pgPdf.ViewerFactory = k_viewerFactory
        receptii.Initialize(k_api, k_gate, k_year)
        receptii.AttachAngajamente(angajamente)
        AddHandler receptii.Committed, AddressOf KeForm_Committed
        AddHandler receptii.ActionStateChanged, AddressOf KeForm_ActionStateChanged
        ' While a document is still opening in Adobe no other row may be clicked (the same gate the other trees use).
        AdobeOpenGate.LockWhileOpening(arbore.InnerTree)
    End Sub

    ''' <summary>The invoices the list holds now (empty before the first successful read). A snapshot: a new read replaces it.</summary>
    Public ReadOnly Property Items As IReadOnlyList(Of EFacturaPrimita)
        Get
            Return arbore.Items
        End Get
    End Property

    ''' <summary>
    ''' Slice 0114-22: True when the control is the VIEW of an angajament (the shell's «E-Factura» view), False when it is the window with all
    ''' the received invoices. The view has no options button in the header of its tree and no supplier level: «Toate facturile» / month / invoice.
    ''' </summary>
    <System.ComponentModel.Category("K-BOT")>
    <System.ComponentModel.DefaultValue(False)>
    <System.ComponentModel.Description("Vederea unui angajament: fără butonul de opțiuni din antetul arborelui și fără nivelul Furnizor.")>
    Public Property AngajamentView As Boolean
        Get
            Return _angajamentView
        End Get
        Set(k_value As Boolean)
            If _angajamentView = k_value Then Return
            _angajamentView = k_value
            ' Slice 01EF-02: «Contari» is only in the window with all the invoices.
            detalii.navDetaliu.SetItemVisible(FacturiCumparareDetaliiView.ViewContare, Not k_value)
            detalii.navDetaliu.SetItemVisible(FacturiCumparareDetaliiView.ViewVercon, Not k_value)   ' slice 03EF-15
            arbore.AngajamentView = k_value
        End Set
    End Property

    ''' <summary>True once the list was read successfully at least once (slice 00EF-32: «what is new» needs a list to compare with).</summary>
    Public ReadOnly Property ListLoaded As Boolean
        Get
            Return arbore.ListLoaded
        End Get
    End Property

    ''' <summary>The DDF the list is for, or Nothing for all the invoices of the year.</summary>
    Public ReadOnly Property IdDdf As Integer?
        Get
            Return arbore.IdDdf
        End Get
    End Property

    ''' <summary>Shows nothing: no list, no invoice (the host has no DDF to show invoices for).</summary>
    Public Sub ClearAll()
        _seq += 1
        _angajamentCode = String.Empty
        ntfMesaj.Visible = False
        ResetContare()
        arbore.ClearAll()
        ClearDetail()
        ShowDetailSurface()
        pgLista.SetItems(Nothing)
    End Sub

    ''' <summary>Lets go of the PDF on screen (the view is put away).</summary>
    Public Sub ReleaseDocument()
        detalii.pgPdf.ReleaseDocument()
    End Sub

    ''' <summary>
    ''' Slice 0113-01: the window is about to be put away (another page or a modal window takes the work area): the bar moves to the
    ''' first view (the lines, no PDF) and the PDF is let go, so Adobe is closed while nobody looks at it. The bar stays shown.
    ''' </summary>
    Public Sub PutAway() Implements IPutAway.PutAway
        Try
            If String.Equals(detalii.navDetaliu.SelectedKey, FacturiCumparareDetaliiView.ViewPdf, StringComparison.Ordinal) Then detalii.navDetaliu.SelectedKey = FacturiCumparareDetaliiView.ViewLinii
            detalii.pgPdf.ReleaseDocument()
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.PutAway", ex)
            Throw
        End Try
    End Sub

    Private Sub FacturiCumparareView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If _api Is Nothing Then Return
            detalii.navDetaliu.SelectedKey = FacturiCumparareDetaliiView.ViewLinii
            ShowPage(FacturiCumparareDetaliiView.ViewLinii)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.FacturiCumparareView_Load", ex)
        End Try
    End Sub

    Private Sub FacturiCumparareView_HandleDestroyed(sender As Object, e As EventArgs) Handles MyBase.HandleDestroyed
        Try
            _cts.Cancel()
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.FacturiCumparareView_HandleDestroyed", ex)
        End Try
    End Sub

    ' ── Loading ─────────────────────────────────────────────────────────────────

    ''' <summary>
    ''' (Re)reads the list: of the DDF <paramref name="k_idDdf"/>, or Nothing for every received invoice of the year. The shown invoice
    ''' stays shown when it is still in the list. A failure becomes a line in the notice; nothing is thrown.
    ''' </summary>
    Public Async Function LoadAsync(k_idDdf As Integer?) As Task
        Try
            If _api Is Nothing Then Return
            If Not Nullable.Equals(arbore.IdDdf, k_idDdf) Then
                ClearDetail()
                ShowDetailSurface()
            End If
            Await arbore.LoadAsync(k_idDdf).ConfigureAwait(True)
        Catch ex As Exception
            ' UI boundary (called from handlers): log and tell the operator.
            GlobalErrorLog.Write("FacturiCumparareView.LoadAsync", ex)
            ShowProblem("Facturile primite nu au putut fi citite. Detalii în jurnalul de erori.")
        End Try
    End Function

    Private Function ReloadAsync() As Task
        Return LoadAsync(arbore.IdDdf)
    End Function

    ' ── What the tree tells ─────────────────────────────────────────────────────

    Private Sub Arbore_LoadStarted() Handles arbore.LoadStarted
        ntfMesaj.Clear()
        ntfMesaj.Visible = False
    End Sub

    Private Sub Arbore_Loaded() Handles arbore.Loaded
        Try
            If _shownId > 0 AndAlso Not arbore.HoldsInvoice(_shownId) Then ClearDetail()
            NotifyContare()   ' the archive and the shown invoice may have changed: the ribbon buttons of «Contari»
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_Loaded", ex)
        End Try
    End Sub

    ' The list is on screen: it follows the new tree (no root = the list goes away).
    Private Sub Arbore_Rebuilt() Handles arbore.Rebuilt
        Try
            If Not _listShown Then Return
            If arbore.HasRoot Then FillList() Else ShowDetailSurface()
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_Rebuilt", ex)
        End Try
    End Sub

    Private Async Sub Arbore_RootPressed() Handles arbore.RootPressed
        Try
            Await ShowListSurfaceAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_RootPressed", ex)
        End Try
    End Sub

    Private Async Sub Arbore_InvoicePressed(k_p As EFacturaPrimita) Handles arbore.InvoicePressed
        Try
            ' Coming back from the list: the bar and the pages return, and the invoice that was shown stays shown.
            If _listShown Then ShowDetailSurface()
            If k_p.IdPrimita = _shownId Then Return
            Await ShowInvoiceAsync(k_p.IdPrimita).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_InvoicePressed", ex)
        End Try
    End Sub

    Private Async Sub Arbore_LinksChanged(k_idPrimita As Integer) Handles arbore.LinksChanged
        Try
            If _shownId = k_idPrimita Then Await ShowInvoiceAsync(k_idPrimita).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_LinksChanged", ex)
        End Try
    End Sub

    Private Sub Arbore_Notice(k_text As String, k_kind As NoticeKind) Handles arbore.Notice
        Try
            If k_kind = NoticeKind.Error Then
                ShowProblem(k_text)
                Return
            End If
            ntfMesaj.Show(k_text, k_kind)
            ntfMesaj.Visible = True
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_Notice", ex)
        End Try
    End Sub

    ' ── «Actualizeaza»: the work is the tree's; the ribbon reaches it through here ──

    ''' <summary>Raised with the line that tells how an update goes (the same text the footer shows); a host may show it too.</summary>
    Public Event SyncStatus(k_text As String)

    Private Sub Arbore_SyncStatus(k_text As String) Handles arbore.SyncStatus
        RaiseEvent SyncStatus(k_text)
    End Sub

    ''' <summary>Brings the received invoices of the last <paramref name="k_days"/> days from ANAF (<see cref="EFacturaTree.SyncFromAnafAsync"/>).</summary>
    Public Function SyncFromAnafAsync(k_days As Integer) As Task
        Return arbore.SyncFromAnafAsync(k_days)
    End Function

    ''' <summary>Slice 03EF-01: the popup of the update, opened by the ribbon button, just under it.</summary>
    Public Sub OpenSyncPopup(k_anchor As Control, k_rect As Rectangle)
        arbore.OpenSyncPopup(k_anchor, k_rect)
    End Sub

    ' The list is read again and the invoice shown again (its links changed).
    Private Async Function ReloadKeepingSelectionAsync(k_id As Integer) As Task
        Await ReloadAsync().ConfigureAwait(True)
        If _shownId = k_id Then Await ShowInvoiceAsync(k_id).ConfigureAwait(True)
    End Function

    Private Function YearFilter() As Integer?
        Return If(_year > 0, CType(_year, Integer?), Nothing)
    End Function

    Private Sub ShowProblem(k_text As String)
        ' While the view «Recepții» is on screen the detail (and its notice) is hidden: the line goes in the view's own.
        If _receptiiWide Then
            DirectCast(receptii, IKeAngajamenteHost).ShowNotice(k_text, NoticeKind.Error)
            Return
        End If
        ntfMesaj.Show(k_text, NoticeKind.Error)
        ntfMesaj.Visible = True
    End Sub

    Private Sub ClearDetail()
        _shownId = 0
        _detail = Nothing
        arbore.CurrentId = 0
        arbore.Detail = Nothing
        If InContare AndAlso arbore.ContareCount = 0 Then detalii.pgContare.ShowEmpty()   ' slice 03EF-13
        NotifyContare()
        gridLinii().ClearRows()
        detalii.pgLinii.ClearSupplier()
        gridMesaje().ClearRows()
        detalii.navDetaliu.SetItemVisible(FacturiCumparareDetaliiView.ViewMesaje, False)
        detalii.navDetaliu.SetItemVisible(FacturiCumparareDetaliiView.ViewXml, False)
        ClearKe()   ' slice KE03: the links with receptions
        _xmlShownId = 0
        detalii.pgXml.Clear()
        detalii.pgPdf.SetAttachments(Nothing)
        detalii.pgPdf.ReleaseDocument()
    End Sub

    Private Function gridLinii() As KBotDataView
        Return detalii.pgLinii.gridLinii
    End Function

    Private Function gridMesaje() As KBotDataView
        Return detalii.pgMesaje.gridMesaje
    End Function

    ' ── Choosing an invoice ─────────────────────────────────────────────────────

    ''' <summary>Reads the invoice and fills the views; a failure becomes a line in the notice. Never throws.</summary>
    Private Async Function ShowInvoiceAsync(k_id As Integer) As Task
        Try
            ntfMesaj.Visible = False
            If k_id <> _shownId Then _keCod = String.Empty   ' slice KE02: the angajament chosen last belongs to the previous invoice
            _shownId = k_id
            arbore.CurrentId = k_id
            NotifyContare()   ' the buttons of «Contari» that work on the shown invoice
            Dim k_mySeq As Integer = Interlocked.Increment(_seq)
            Dim k_detail As EFacturaPrimitaDetaliu = Await _gate.RunAsync(
                Function() _api.GetPrimitaAsync(k_id, _cts.Token)).ConfigureAwait(True)
            If IsDisposed OrElse k_mySeq <> _seq OrElse k_id <> _shownId Then Return
            _detail = k_detail
            arbore.Detail = k_detail
            FillLines(k_detail)
            detalii.pgPdf.SetAttachments(k_detail.Atasamente)
            FillMessages(k_detail)
            If InContare Then Await ShowBookedAsync().ConfigureAwait(True)   ' slice 03EF-13: «Contari» shows the operations the invoice already has
            ' «Mesaje» is always there: it is where a message to the supplier is written.
            detalii.navDetaliu.SetItemVisible(FacturiCumparareDetaliiView.ViewMesaje, True)
            detalii.navDetaliu.SetItemVisible(FacturiCumparareDetaliiView.ViewXml, True)
            If detalii.navDetaliu.SelectedKey = FacturiCumparareDetaliiView.ViewXml Then RefreshXml()
            ' Slice KE03: the links with receptions (and the value with VAT of every line) come from the server in their own call.
            Await LoadKeAsync(k_id).ConfigureAwait(True)
            ' The attached files and the notes of the XML have no view of their own any more (operator, 15.10.2026): the files
            ' are in the popup of «Factura PDF», the notes are above the lines of «Continut».
            If detalii.navDetaliu.SelectedKey = FacturiCumparareDetaliiView.ViewPdf Then RefreshPdf()
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.ShowInvoiceAsync", ex)
            ShowProblem(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.ShowInvoiceAsync", ex)
            ShowProblem("Factura nu a putut fi citită. Detalii în jurnalul de erori.")
        End Try
    End Function

    Private Sub FillLines(k_detail As EFacturaPrimitaDetaliu)
        Dim k_lines As KBotDataView = gridLinii()
        k_lines.BeginUpdate()
        Try
            k_lines.ClearRows()
            For Each k_l As EFacturaPrimitaLinie In k_detail.Linii
                Dim k_row As KBotDataRow = k_lines.AddRow()
                k_row.Tag = k_l
                k_row("nr") = k_l.NrLinie
                k_row("denumire") = k_l.Denumire
                k_row("cpv") = k_l.Cpv
                k_row("um") = k_l.Unit
                k_row("cant") = k_l.Cant
                k_row("pret") = k_l.Pret
                k_row("valoare") = k_l.Valoare
            Next
        Finally
            k_lines.EndUpdate()
        End Try
        detalii.pgLinii.ShowSupplier(k_detail)
    End Sub

    ' «Mesaje»: only the messages of the E-Factura system about the invoice (the notes of the XML are above the lines of «Continut»).
    Private Sub FillMessages(k_detail As EFacturaPrimitaDetaliu)
        Dim k_grid As KBotDataView = gridMesaje()
        k_grid.BeginUpdate()
        Try
            k_grid.ClearRows()
            For Each k_m As EFacturaPrimitaMesaj In k_detail.Mesaje
                Dim k_row As KBotDataRow = k_grid.AddRow()
                k_row("data") = If(k_m.DataMesaj.HasValue, k_m.DataMesaj.Value.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture), String.Empty)
                k_row("text") = k_m.Mesaj
            Next
        Finally
            k_grid.EndUpdate()
        End Try
    End Sub

    ' ── The views ───────────────────────────────────────────────────────────────

    ' Reads the XML of the invoice shown and gives it to the view (only when it is the view on screen, and once per invoice).
    ' UI boundary (async Sub): logs and tells the operator in the view.
    Private Async Sub RefreshXml()
        Try
            Dim k_d As EFacturaPrimitaDetaliu = _detail
            If k_d Is Nothing OrElse _shownId = 0 Then
                detalii.pgXml.Clear()
                Return
            End If
            Dim k_id As Integer = k_d.Factura.IdPrimita
            If _xmlShownId = k_id Then Return
            Dim k_mySeq As Integer = Interlocked.Increment(_xmlSeq)
            detalii.pgXml.ShowNotice("Se aduce XML-ul facturii…")
            Dim k_bytes As Byte() = Await _gate.RunAsync(Function() _api.GetPrimitaXmlAsync(k_id, _cts.Token)).ConfigureAwait(True)
            If IsDisposed OrElse k_mySeq <> _xmlSeq Then Return
            detalii.pgXml.ShowXml(System.Text.Encoding.UTF8.GetString(k_bytes).TrimStart(ChrW(&HFEFF)))
            _xmlShownId = k_id
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.RefreshXml", ex)
            If Not IsDisposed Then detalii.pgXml.ShowNotice(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.RefreshXml", ex)
            If Not IsDisposed Then detalii.pgXml.ShowNotice("XML-ul facturii nu a putut fi citit. Detalii în jurnalul de erori.")
        End Try
    End Sub

    Private Sub NavDetaliu_SelectionChanged(k_key As String)
        Try
            ShowPage(k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.NavDetaliu_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub ShowPage(k_key As String)
        detalii.ShowPage(k_key)
        ApplyTreeMode(k_key)
        If detalii.pgXml.Visible Then RefreshXml()
        If detalii.pgPdf.Visible Then RefreshPdf()
        RaiseEvent ReceptiiActionChanged(Me, EventArgs.Empty)   ' the ribbon button of «Recepții» shows only while that view is on screen
    End Sub

    ' The shown view changed: the tree takes its place (in «Recepții») and the tick boxes of that view. By the key for «Recepții» and «Trimite la Vercon»: Visible
    ' reads False while the whole view is hidden.
    Private Sub ApplyTreeMode(k_key As String)
        Dim k_wide As Boolean = String.Equals(k_key, FacturiCumparareDetaliiView.ViewReceptii, StringComparison.Ordinal)
        Dim k_shapeChanged As Boolean = k_wide <> _receptiiWide
        ApplyReceptiiShape(k_wide)
        Dim k_mode As EFacturaTickMode = EFacturaTickMode.None
        If k_wide Then
            k_mode = EFacturaTickMode.Receptii
        ElseIf Not _angajamentView AndAlso detalii.pgContare.Visible Then
            k_mode = EFacturaTickMode.Contare
        ElseIf Not _angajamentView AndAlso String.Equals(k_key, FacturiCumparareDetaliiView.ViewVercon, StringComparison.Ordinal) Then
            k_mode = EFacturaTickMode.Vercon
        End If
        Dim k_wasContare As Boolean = InContare
        arbore.TickMode = k_mode
        If k_wasContare <> InContare Then ContareShownChanged()
        If k_shapeChanged Then
            Dim k_ignored As Task = ApplyReceptiiSetAsync()
        End If
    End Sub

    ''' <summary>
    ''' Opens the document the bar of «Factură PDF» asks for: the classic invoice K-BOT draws from the stored data, or the one ANAF's
    ''' service draws from the XML (an attachment is opened by <see cref="PgPdf_AttachmentChosen"/>). A failure becomes a line inside
    ''' the viewer. UI boundary (async Sub): logs and swallows.
    ''' </summary>
    Private Async Sub RefreshPdf()
        Try
            Dim k_d As EFacturaPrimitaDetaliu = _detail
            If k_d Is Nothing OrElse _shownId = 0 Then
                detalii.pgPdf.ShowNotice("Alegeți o factură din arbore.")
                Return
            End If
            Dim k_mode As String = detalii.pgPdf.Mode
            If String.Equals(k_mode, FacturiCumpararePdfPage.ModeAttachments, StringComparison.Ordinal) Then Return
            Dim k_id As Integer = k_d.Factura.IdPrimita
            Dim k_stamp As String = $"{k_id}|{k_mode}"
            If String.Equals(k_stamp, detalii.pgPdf.Stamp, StringComparison.Ordinal) Then Return
            Dim k_mySeq As Integer = Interlocked.Increment(_pdfSeq)
            Dim k_label As String = Regex.Replace(AsciiNames.Fold(k_d.Factura.NrFact), "[^A-Za-z0-9_.-]", "_")
            Dim k_path As String
            If String.Equals(k_mode, FacturiCumpararePdfPage.ModeAnaf, StringComparison.Ordinal) Then
                detalii.pgPdf.ShowNotice("Se aduce factura de la ANAF…")
                Dim k_bytes As Byte() = Await _gate.RunAsync(Function() _api.GetPrimitaPdfAsync(k_id, _cts.Token)).ConfigureAwait(True)
                If IsDisposed OrElse k_mySeq <> _pdfSeq Then Return
                TempPdfStore.EnsureRoot()
                k_path = TempPdfStore.PathFor($"primita_anaf_{k_label}_{DateTime.Now:HHmmssfff}.pdf")
                File.WriteAllBytes(k_path, k_bytes)
            Else
                TempPdfStore.EnsureRoot()
                k_path = TempPdfStore.PathFor($"primita_{k_label}_{DateTime.Now:HHmmssfff}.pdf")
                FacturaPrimitaPdf.Write(k_path, k_d)
            End If
            detalii.pgPdf.ShowDocument(k_path)
            detalii.pgPdf.Stamp = k_stamp
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.RefreshPdf", ex)
            If Not IsDisposed Then detalii.pgPdf.ShowNotice(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.RefreshPdf", ex)
            If Not IsDisposed Then detalii.pgPdf.ShowNotice("Documentul nu a putut fi pregătit. Detalii în jurnalul de erori.")
        End Try
    End Sub

    ' The bar of the «Factură PDF» view moved to «Factură clasică» / «Factură ANAF». UI boundary: logs and swallows.
    Private Sub PgPdf_ModeChanged(k_mode As String)
        Try
            If detalii.pgPdf.Visible Then RefreshPdf()
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.PgPdf_ModeChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The operator chose an attachment in the popup: it opens in the same document area (a PDF in the viewer, an image in the
    ''' picture box; any other kind is only named, the «Atașamente» view saves it). UI boundary (async Sub): logs and swallows.
    ''' </summary>
    Private Async Sub PgPdf_AttachmentChosen(k_index As Integer)
        Try
            Dim k_d As EFacturaPrimitaDetaliu = _detail
            If k_d Is Nothing Then Return
            Dim k_file As EFacturaPrimitaAtasament = k_d.Atasamente.FirstOrDefault(Function(k_a) k_a.Index = k_index)
            If k_file Is Nothing Then Return
            Dim k_id As Integer = k_d.Factura.IdPrimita
            Dim k_stamp As String = $"{k_id}|atas{k_index.ToString(CultureInfo.InvariantCulture)}"
            If String.Equals(k_stamp, detalii.pgPdf.Stamp, StringComparison.Ordinal) Then Return
            Dim k_mySeq As Integer = Interlocked.Increment(_pdfSeq)
            Dim k_ext As String = Path.GetExtension(k_file.Nume).ToLowerInvariant()
            Dim k_isPdf As Boolean = k_file.Mime.Contains("pdf", StringComparison.OrdinalIgnoreCase) OrElse k_ext = ".pdf"
            Dim k_isImage As Boolean = k_file.Mime.StartsWith("image/", StringComparison.OrdinalIgnoreCase) OrElse
                                       {".png", ".jpg", ".jpeg", ".gif", ".bmp", ".tif", ".tiff"}.Contains(k_ext)
            If Not k_isPdf AndAlso Not k_isImage Then
                detalii.pgPdf.ShowNotice($"«{k_file.Nume}» nu se poate afișa aici.")
                Return
            End If
            detalii.pgPdf.ShowNotice("Se deschide atașamentul…")
            Dim k_bytes As Byte() = Await _gate.RunAsync(
                Function() _api.GetPrimitaAtasamentAsync(k_id, k_index, _cts.Token)).ConfigureAwait(True)
            If IsDisposed OrElse k_mySeq <> _pdfSeq Then Return
            If k_isPdf Then
                Dim k_label As String = Regex.Replace(AsciiNames.Fold(k_d.Factura.NrFact), "[^A-Za-z0-9_.-]", "_")
                TempPdfStore.EnsureRoot()
                Dim k_path As String = TempPdfStore.PathFor($"primita_atas_{k_label}_{k_index.ToString(CultureInfo.InvariantCulture)}_{DateTime.Now:HHmmssfff}.pdf")
                File.WriteAllBytes(k_path, k_bytes)
                detalii.pgPdf.ShowDocument(k_path)
            Else
                detalii.pgPdf.ShowImage(k_bytes)
            End If
            detalii.pgPdf.Stamp = k_stamp
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.PgPdf_AttachmentChosen", ex)
            If Not IsDisposed Then detalii.pgPdf.ShowNotice(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.PgPdf_AttachmentChosen", ex)
            If Not IsDisposed Then detalii.pgPdf.ShowNotice("Atașamentul nu a putut fi deschis. Detalii în jurnalul de erori.")
        End Try
    End Sub

    ''' <summary>
    ''' The operator wrote a message for the supplier and pressed «Trimite»: after a confirmation it goes through ANAF, the invoice is read
    ''' again and the new message shows in the list. A failure becomes a line in the notice. UI boundary (async Sub): logs and swallows.
    ''' </summary>
    Private Async Sub PgMesaje_SendRequested(k_text As String)
        Try
            Dim k_id As Integer = _shownId
            If k_id = 0 Then Return
            If KBotMessage.Show(FindForm(), "Trimiteți mesajul furnizorului, prin ANAF? Mesajul nu mai poate fi retras.", "Mesaj către furnizor",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            ntfMesaj.Visible = False
            detalii.pgMesaje.SetBusy(True)
            Try
                Await _gate.RunAsync(Function() _api.SendPrimitaMesajAsync(k_id, k_text, _cts.Token)).ConfigureAwait(True)
                If IsDisposed Then Return
                detalii.pgMesaje.ClearInput()
            Finally
                If Not IsDisposed Then detalii.pgMesaje.SetBusy(False)
            End Try
            If _shownId = k_id Then Await ShowInvoiceAsync(k_id).ConfigureAwait(True)
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.PgMesaje_SendRequested", ex)
            ShowProblem(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.PgMesaje_SendRequested", ex)
            ShowProblem("Mesajul nu a putut fi trimis. Detalii în jurnalul de erori.")
        End Try
    End Sub

    ' ── Theme ───────────────────────────────────────────────────────────────────

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If k_scheme Is Nothing Then Return
            BackColor = k_scheme.PanelBack()
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.ApplyTheme", ex)
        End Try
    End Sub

End Class
