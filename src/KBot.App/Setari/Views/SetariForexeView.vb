Option Strict On
Imports System.Security.Cryptography.X509Certificates
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Forexe
Imports KBot.Theming

''' <summary>
''' «FOREXE» (slice 0072): what the robot is doing now, the certificate it will propose
''' next time (and the button that forgets it), the docked-browser toolbar switch, and the
''' folders it reads and writes (read-only here -- they are edited on the application page).
''' Slice 0081-07 adds the two test modes (dry run, replay), both session only.
'''
''' <para>Reads the state from <see cref="ForexeController"/> and follows its
''' <c>StateChanged</c> while the page is alive, so a connection made while the window is
''' open shows up without reopening it.</para>
''' </summary>
Public Class SetariForexeView
    Implements ISetariView, IThemedContainer

    Private ReadOnly _controller As ForexeController

    Public Event StatusChanged(text As String) Implements ISetariView.StatusChanged
    Public Event BusyChanged(busy As Boolean) Implements ISetariView.BusyChanged

    Private _suppress As Boolean

    ''' <summary>
    ''' The server client, set by the settings window. The section «Istoric» (deleting the last
    ''' month of the history) needs it; without one (the harness) the section says so.
    ''' </summary>
    Public Property ApiClient As IApiClient

    ''' <summary>Slice 0097-16: the shell's re-login net for the server calls of this page.</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Reauth As ReauthGate = ReauthGate.Direct

    Public Sub New(controller As ForexeController)
        ArgumentNullException.ThrowIfNull(controller)
        ' The designer sets Checked / CheckState / SelectedIndex while it builds the page, which
        ' raises the change handlers before _controller is assigned. Keep them quiet until then.
        _suppress = True
        Try
            InitializeComponent()
        Finally
            _suppress = False
        End Try
        _controller = controller
        AddHandler _controller.StateChanged, AddressOf Controller_StateChanged
        ' The controller is a singleton and outlives the page: unhook, or it keeps us alive.
        AddHandler Me.Disposed, Sub() RemoveHandler _controller.StateChanged, AddressOf Controller_StateChanged
        ' Raises SelectionChanged, which shows the first tab.
        navPagini.SelectedKey = PAGE_STARE
    End Sub

    ' ---------------- tabs (slice 0114-32) ----------------

    ' Tab keys of navPagini (authored in the designer).
    Private Const PAGE_STARE As String = "stare"
    Private Const PAGE_BROWSER As String = "browser"
    Private Const PAGE_INTERNET As String = "internet"
    Private Const PAGE_AVANSAT As String = "avansat"
    Private Const PAGE_FOLDERE As String = "foldere"

    ' The page «Pagina FOREXE» (the style rules of the page), under the options of the browser; built at the first click on that tab.
    Private _pagina As SetariPaginaView

    Private Sub NavPagini_SelectionChanged(key As String) Handles navPagini.SelectionChanged
        Try
            Dim k_page As Control
            Select Case key
                Case PAGE_STARE : k_page = tlyPaginaStare
                Case PAGE_BROWSER : k_page = tlyPaginaBrowser
                Case PAGE_INTERNET : k_page = tlyPaginaInternet
                Case PAGE_AVANSAT : k_page = tlyPaginaAvansat
                Case PAGE_FOLDERE : k_page = tlyPaginaFoldere
                Case Else
                    ' No silent no-ops: a tab added in the designer and forgotten here must show.
                    Throw New ArgumentException("Pagina necunoscuta in setarile FOREXE: '" & key & "'.")
            End Select
            For Each k_panel As Control In New Control() {tlyPaginaStare, tlyPaginaBrowser, tlyPaginaInternet, tlyPaginaAvansat, tlyPaginaFoldere}
                k_panel.Visible = ReferenceEquals(k_panel, k_page)
            Next
            If String.Equals(key, PAGE_BROWSER, StringComparison.Ordinal) Then ArataPaginaForexe()
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("SetariForexeView.NavPagini_SelectionChanged", ex)
        End Try
    End Sub

    ' «Pagina FOREXE» is an advanced page (it used to be shown only with the advanced options switch of the application page): it shows
    ' under the browser options only while that switch is on. Called at the click on the tab and at every activation.
    Private Sub ArataPaginaForexe()
        Dim k_avansat As Boolean = AppSettings.Current.AdvancedOptions
        pnlPagina.Visible = k_avansat
        If Not k_avansat Then Return
        If _pagina Is Nothing Then
            _pagina = New SetariPaginaView(_controller)
            SetariChild.Embed(pnlPagina, _pagina,
                              Sub(k_text) RaiseEvent StatusChanged(k_text),
                              Sub(k_busy) RaiseEvent BusyChanged(k_busy))
        End If
        _pagina.Activated()
    End Sub

    Public ReadOnly Property ViewKey As String Implements ISetariView.ViewKey
        Get
            Return "forexe"
        End Get
    End Property

    Public Function CanClose() As Boolean Implements ISetariView.CanClose
        Return _pagina Is Nothing OrElse _pagina.CanClose()
    End Function

    Public Sub Activated() Implements ISetariView.Activated
        Try
            If tlyPaginaBrowser.Visible Then ArataPaginaForexe()
            ActualizeazaStarea()
            ActualizeazaCertificatulMemorat()
            _suppress = True
            Try
                chkHideChrome.Checked = AppSettings.Current.ForexeHideBrowserChrome
                chkDevTools.Checked = AppSettings.Current.ForexeDevToolsAllowed
                chkMeniuPagina.Checked = AppSettings.Current.ForexeShowPageMenu
                chkPoartaRezervari.Checked = AppSettings.Current.ForexeReservationGate
                chkOperatiuniFaraSemnatura.Checked = AppSettings.Current.ForexeAllowUnsignedOperations
                chkFaraMasca.Checked = AppSettings.Current.ForexeNoBusyVeil
                chkUitaCertificatLaUnitate.Checked = AppSettings.Current.ForexeForgetCertificateOnUnitSwitch
                UmpleCapturile()
                UmpleMultiplicatorul()
                ArataViteza()
            Finally
                _suppress = False
            End Try
            ' The labels ellipsize a long path; the full one is in the tooltip.
            AratatCalea(lblWorkflows, KBotPaths.FolderWorkflows)
            AratatCalea(lblRezultate, KBotPaths.FolderRezultateWorkflow)
            AratatCalea(lblExtrase, KBotPaths.FolderExtrase)
            AratatCalea(lblAnswers, KBotPaths.FolderRezultateForexe)
            ArataSectiuneaIstoric()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.Activated", ex)
        End Try
    End Sub

    Private Sub AratatCalea(eticheta As Label, cale As String)
        eticheta.Text = cale
        tips.SetToolTipHeader(eticheta, "Folder")
        tips.SetToolTipText(eticheta, cale)
    End Sub

    ' ---------------- state ----------------

    Private Sub Controller_StateChanged(sender As Object, e As EventArgs)
        Try
            If IsDisposed OrElse Not IsHandleCreated Then Return
            If InvokeRequired Then
                BeginInvoke(New Action(AddressOf ActualizeazaStarea))
            Else
                ActualizeazaStarea()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.Controller_StateChanged", ex)
        End Try
    End Sub

    Private Sub ActualizeazaStarea()
        Try
            Dim conectat As Boolean = _controller.IsConnected
            lblConexiune.Text = If(conectat,
                                   If(_controller.IsBusy, "Conectat — o operație este în curs", "Conectat"),
                                   "Neconectat")
            Dim p As ThemePalette = ThemeManager.Current.Palette
            lblConexiune.ForeColor = If(conectat, p.SuccessColor, p.TextDimColor)
            Dim nume As String = _controller.CertificateName
            lblCertificat.Text = If(String.IsNullOrEmpty(nume), "— (se alege la conectare)", nume)
            ' Slice 0081-07: the two test modes live on the controller (session only); the boxes
            ' follow it, so a mode turned off elsewhere (one turns the other off) shows here.
            _suppress = True
            Try
                chkDryRun.Checked = _controller.DryRunMode
                chkReplay.Checked = _controller.ReplayMode
            Finally
                _suppress = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ActualizeazaStarea", ex)
        End Try
    End Sub

    ' ---------------- remembered certificate ----------------

    Private Sub ActualizeazaCertificatulMemorat()
        Try
            Dim cert As X509Certificate2 = CertificateService.LoadLastUsedCertificate()
            If cert Is Nothing Then
                lblCertMemorat.Text = "Niciunul — se alege la prima conectare."
                btnUitaCertificat.Enabled = False
                Return
            End If
            Using cert
                lblCertMemorat.Text = cert.GetNameInfo(X509NameType.SimpleName, False) &
                                      " · expiră " & cert.NotAfter.ToString("dd.MM.yyyy", Globalization.CultureInfo.InvariantCulture)
            End Using
            btnUitaCertificat.Enabled = True
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ActualizeazaCertificatulMemorat", ex)
            lblCertMemorat.Text = "Nu s-a putut citi certificatul memorat. Detalii în jurnalul de erori."
            btnUitaCertificat.Enabled = True
        End Try
    End Sub

    ' Slice 0097: forget the remembered certificate on a unit switch too (off by default).
    Private Sub ChkUitaCertificatLaUnitate_CheckedChanged(sender As Object, e As EventArgs) Handles chkUitaCertificatLaUnitate.CheckedChanged
        Try
            If _suppress Then Return
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeForgetCertificateOnUnitSwitch = chkUitaCertificatLaUnitate.Checked
            copie.Save()
            RaiseEvent StatusChanged(If(chkUitaCertificatLaUnitate.Checked,
                "La schimbarea unității se uită și certificatul memorat; «Conectare» îl cere din nou.",
                "La schimbarea unității certificatul memorat rămâne; «Conectare» îl folosește tot pe el."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkUitaCertificatLaUnitate_CheckedChanged", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnUitaCertificat_Click(sender As Object, e As EventArgs) Handles btnUitaCertificat.Click
        Try
            If KBotMessage.Show(FindForm(),
                    "Certificatul memorat și regula de alegere automată a certificatului din browser se șterg de pe acest calculator; la următoarea conectare îl alegi din nou. Dacă regula nu se poate șterge direct, Windows cere permisiunea de administrator. Continui?",
                    "Uită certificatul", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            Dim sters As Boolean = CertificateService.ForgetLastUsedCertificate()
            ActualizeazaCertificatulMemorat()
            RaiseEvent StatusChanged(If(sters, "Certificatul memorat a fost șters.", "Nu era niciun certificat memorat."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.BtnUitaCertificat_Click", ex)
            RaiseEvent StatusChanged("Certificatul nu a putut fi șters: " & ex.Message)
        End Try
    End Sub

    ' ---------------- browser ----------------

    Private Sub ChkHideChrome_CheckedChanged(sender As Object, e As EventArgs) Handles chkHideChrome.CheckedChanged
        Try
            If _suppress Then Return
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeHideBrowserChrome = chkHideChrome.Checked
            copie.Save()
            RaiseEvent StatusChanged(If(chkHideChrome.Checked,
                                        "Bara browserului rămâne în afara panoului. Se aplică de la următoarea lucrare.",
                                        "Bara browserului se vede în panou. Se aplică de la următoarea lucrare."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkHideChrome_CheckedChanged", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    ' The switch is saved at once and pushed into the open page (operator, 21.09.2026).
    Private Async Sub ChkDevTools_CheckedChanged(sender As Object, e As EventArgs) Handles chkDevTools.CheckedChanged
        Try
            If _suppress Then Return
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeDevToolsAllowed = chkDevTools.Checked
            copie.Save()
            Dim inPagina As Boolean = Await _controller.AplicaSetarilePaginiiAsync()
            RaiseEvent StatusChanged(If(chkDevTools.Checked,
                                        "Instrumentele pentru dezvoltatori sunt permise în pagina FOREXE.",
                                        "Instrumentele pentru dezvoltatori sunt oprite în pagina FOREXE.") &
                                     If(inPagina, " Aplicat în pagina deschisă.", " Se aplică la următoarea deschidere a browserului."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkDevTools_CheckedChanged", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    ' Slice 0097-02: the floating K-BOT menu of the page. Saved at once and pushed into the open
    ' page, like the developer tools switch.
    Private Async Sub ChkMeniuPagina_CheckedChanged(sender As Object, e As EventArgs) Handles chkMeniuPagina.CheckedChanged
        Try
            If _suppress Then Return
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeShowPageMenu = chkMeniuPagina.Checked
            copie.Save()
            Dim inPagina As Boolean = Await _controller.AplicaSetarilePaginiiAsync()
            RaiseEvent StatusChanged(If(chkMeniuPagina.Checked,
                                        "Mini-meniul K-BOT se vede în pagina FOREXE.",
                                        "Mini-meniul K-BOT nu se mai vede în pagina FOREXE.") &
                                     If(inPagina, " Aplicat în pagina deschisă.", " Se aplică la următoarea deschidere a browserului."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkMeniuPagina_CheckedChanged", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    ' The reservation gate (slice 0114-26) is optional (operator, 07.11.2026). Saved at once and pushed into the
    ' open page, like the menu switch.
    Private Async Sub ChkPoartaRezervari_CheckedChanged(sender As Object, e As EventArgs) Handles chkPoartaRezervari.CheckedChanged
        Try
            If _suppress Then Return
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeReservationGate = chkPoartaRezervari.Checked
            copie.Save()
            Dim inPagina As Boolean = Await _controller.AplicaSetarilePaginiiAsync()
            RaiseEvent StatusChanged(If(chkPoartaRezervari.Checked,
                                        "Rezervarea nouă se oprește dacă angajamentul are rezervări fără revizie.",
                                        "Rezervarea nouă începe fără verificarea rezervărilor fără revizie.") &
                                     If(inPagina, " Aplicat în pagina deschisă.", " Se aplică la următoarea deschidere a browserului."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkPoartaRezervari_CheckedChanged", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    Private Sub ChkOperatiuniFaraSemnatura_CheckedChanged(sender As Object, e As EventArgs) Handles chkOperatiuniFaraSemnatura.CheckedChanged
        If _suppress Then Return
        Try
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeAllowUnsignedOperations = chkOperatiuniFaraSemnatura.Checked
            copie.Save()
            RaiseEvent StatusChanged(If(copie.ForexeAllowUnsignedOperations,
                                        "Operațiunile DDF pot fi salvate în FOREXE înainte de semnarea Secțiunii A.",
                                        "Operațiunile DDF cer semnătura pe Secțiunea A înainte de salvarea în FOREXE."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkOperatiuniFaraSemnatura_CheckedChanged", ex)
            _suppress = True
            Try
                chkOperatiuniFaraSemnatura.Checked = AppSettings.Current.ForexeAllowUnsignedOperations
            Finally
                _suppress = False
            End Try
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    ' Slice 0097-11 (advanced options): the robot works on an UNCOVERED page. Saved at once and pushed into the open page.
    Private Async Sub ChkFaraMasca_CheckedChanged(sender As Object, e As EventArgs) Handles chkFaraMasca.CheckedChanged
        Try
            If _suppress Then Return
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeNoBusyVeil = chkFaraMasca.Checked
            copie.Save()
            Dim inPagina As Boolean = Await _controller.AplicaSetarilePaginiiAsync()
            RaiseEvent StatusChanged(If(chkFaraMasca.Checked,
                                        "Cât lucrează robotul, pagina FOREXE nu mai este acoperită.",
                                        "Cât lucrează robotul, pagina FOREXE este acoperită ca până acum.") &
                                     If(inPagina, " Aplicat în pagina deschisă.", " Se aplică la următoarea deschidere a browserului."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkFaraMasca_CheckedChanged", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    ' ---------------- the captures for the documents (28.09.2026) ----------------

    ' The two choices, in the order of the setting: index 0 = «Pagina originală» (True).
    Private Const CapturaOriginala As String = "Pagina originală"
    Private Const CapturaCumSeVede As String = "Așa cum se vede"

    Private Sub UmpleCapturile()
        If cmbCaptura.Items.Count = 0 Then
            cmbCaptura.Items.Add(CapturaOriginala)
            cmbCaptura.Items.Add(CapturaCumSeVede)
        End If
        cmbCaptura.SelectedIndex = If(AppSettings.Current.ForexeCapturaPaginaOriginala, 0, 1)
    End Sub

    ''' <summary>
    ''' Saved at once. Nothing is pushed into the page: the choice is read when a picture is
    ''' taken, so it reaches the very next capture without touching the open page.
    ''' </summary>
    Private Sub CmbCaptura_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCaptura.SelectedIndexChanged
        Try
            If _suppress Then Return
            Dim originala As Boolean = cmbCaptura.SelectedIndex <= 0
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeCapturaPaginaOriginala = originala
            copie.Save()
            RaiseEvent StatusChanged(If(originala,
                "Capturile pentru documente arată pagina așa cum o trimite FOREXE (fără regulile dumneavoastră de stil).",
                "Capturile pentru documente păstrează regulile dumneavoastră de stil.") &
                " Meniul K-BOT și modul întunecat nu apar în ele niciodată.")
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.CmbCaptura_SelectedIndexChanged", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    ' ---------------- speed and waits (slice 0091) ----------------

    Private Shared ReadOnly Ro As Globalization.CultureInfo = Globalization.CultureInfo.GetCultureInfo("ro-RO")

    ''' <summary>
    ''' The last measured speed, and what it means for the double read: offered (and in force
    ''' when ticked) only under <see cref="AppSettings.SlowInternetMbps"/>. Called with
    ''' <c>_suppress</c> set by the caller when it touches the tick box.
    ''' </summary>
    Private Sub ArataViteza()
        Dim s As AppSettings = AppSettings.Current
        If s.ForexeSpeedMbps.HasValue Then
            lblViteza.Text = $"{s.ForexeSpeedMbps.Value.ToString("0.#", Ro)} Mb/s" &
                             If(s.ForexeSpeedTestedAt.HasValue, $" · {s.ForexeSpeedTestedAt.Value:dd.MM.yyyy HH:mm}", "")
        Else
            lblViteza.Text = "Netestată"
        End If

        chkValidareDubla.Enabled = s.ForexeConnectionIsSlow
        chkValidareDubla.Checked = s.ForexeValidateTwiceInEffect
        Dim prag As String = AppSettings.SlowInternetMbps.ToString("0", Ro)
        If Not s.ForexeSpeedMbps.HasValue Then
            lblVitezaHint.Text = $"Testați viteza: sub {prag} Mb/s se poate cere citirea de două ori a tabelelor."
        ElseIf s.ForexeConnectionIsSlow Then
            lblVitezaHint.Text = $"Conexiune lentă (sub {prag} Mb/s): citirea de două ori a tabelelor poate fi bifată."
        Else
            lblVitezaHint.Text = $"Conexiune bună (peste {prag} Mb/s): citirea de două ori nu își are rostul și rămâne oprită."
        End If
    End Sub

    Private Sub UmpleMultiplicatorul()
        If cmbMultiplicator.Items.Count = 0 Then
            For Each m As Double In AppSettings.TimeoutMultipliers
                cmbMultiplicator.Items.Add(If(m = 1.0, "× 1 (cum sunt scriși în fișiere)", "× " & m.ToString("0.#", Ro)))
            Next
        End If
        ' The closest offered value: a hand-edited file may hold one the list does not have.
        Dim curent As Double = AppSettings.Current.ForexeTimeoutMultiplier
        Dim cel As Integer = 0
        For i As Integer = 1 To AppSettings.TimeoutMultipliers.Count - 1
            If Math.Abs(AppSettings.TimeoutMultipliers(i) - curent) < Math.Abs(AppSettings.TimeoutMultipliers(cel) - curent) Then cel = i
        Next
        cmbMultiplicator.SelectedIndex = cel
    End Sub

    Private Async Sub BtnTesteazaViteza_Click(sender As Object, e As EventArgs) Handles btnTesteazaViteza.Click
        Try
            btnTesteazaViteza.Enabled = False
            btnTesteazaViteza.Text = "Se măsoară…"
            RaiseEvent BusyChanged(True)
            RaiseEvent StatusChanged("Se măsoară viteza prin fast.com (10–30 de secunde)…")
            Dim mbps As Double
            Try
                mbps = Await Task.Run(Function() ForexeSpeedTest.MeasureMbpsAsync())
            Finally
                RaiseEvent BusyChanged(False)
                btnTesteazaViteza.Text = "Testează viteza"
                btnTesteazaViteza.Enabled = True
            End Try

            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeSpeedMbps = mbps
            copie.ForexeSpeedTestedAt = DateTime.Now
            copie.Save()
            _suppress = True
            Try
                ArataViteza()
            Finally
                _suppress = False
            End Try
            RaiseEvent StatusChanged($"Viteza de descărcare: {mbps.ToString("0.#", Ro)} Mb/s." &
                                     If(copie.ForexeConnectionIsSlow,
                                        " Conexiune lentă: citirea de două ori a tabelelor poate fi bifată.",
                                        " Conexiune bună: citirea de două ori nu este necesară."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.BtnTesteazaViteza_Click", ex)
            RaiseEvent StatusChanged("Viteza nu a putut fi măsurată: " & ex.Message)
        End Try
    End Sub

    Private Sub ChkValidareDubla_CheckedChanged(sender As Object, e As EventArgs) Handles chkValidareDubla.CheckedChanged
        Try
            If _suppress Then Return
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeValidateTwice = chkValidareDubla.Checked
            copie.Save()
            RaiseEvent StatusChanged(If(chkValidareDubla.Checked,
                "Tabelele din FOREXE se vor citi de două ori și se vor compara. Se aplică de la următoarea lucrare.",
                "Tabelele din FOREXE se citesc o singură dată. Se aplică de la următoarea lucrare."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkValidareDubla_CheckedChanged", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    Private Sub CmbMultiplicator_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMultiplicator.SelectedIndexChanged
        Try
            If _suppress OrElse cmbMultiplicator.SelectedIndex < 0 Then Return
            Dim m As Double = AppSettings.TimeoutMultipliers(cmbMultiplicator.SelectedIndex)
            Dim copie As AppSettings = AppSettings.Current.Clone()
            copie.ForexeTimeoutMultiplier = m
            copie.Save()
            RaiseEvent StatusChanged(If(m = 1.0,
                "Timpii de așteptare sunt cei scriși în fișierele WFL.",
                $"Timpii de așteptare din WFL se înmulțesc cu {m.ToString("0.#", Ro)}.") &
                " Se aplică de la următoarea lucrare.")
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.CmbMultiplicator_SelectedIndexChanged", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
        End Try
    End Sub

    ' ---------------- dry run / replay (slice 0081-07) ----------------

    Private Sub ChkDryRun_CheckedChanged(sender As Object, e As EventArgs) Handles chkDryRun.CheckedChanged
        Try
            If _suppress Then Return
            _controller.DryRunMode = chkDryRun.Checked
            RaiseEvent StatusChanged(If(chkDryRun.Checked,
                "Mod probă pornit: robotul se oprește înainte de orice pas care salvează în FOREXE.",
                "Mod probă oprit."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkDryRun_CheckedChanged", ex)
            RaiseEvent StatusChanged("Modul probă nu a putut fi schimbat: " & ex.Message)
        End Try
    End Sub

    Private Sub ChkReplay_CheckedChanged(sender As Object, e As EventArgs) Handles chkReplay.CheckedChanged
        Try
            If _suppress Then Return
            _controller.ReplayMode = chkReplay.Checked
            RaiseEvent StatusChanged(If(chkReplay.Checked,
                "Mod reîncărcare pornit: FOREXE nu se atinge; răspunsurile se aleg din «Rezultate_Forexe».",
                "Mod reîncărcare oprit."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ChkReplay_CheckedChanged", ex)
            RaiseEvent StatusChanged("Modul reîncărcare nu a putut fi schimbat: " & ex.Message)
        End Try
    End Sub

    ' ---------------- delete the last month of the history (operator, 12.10.2026) ----------------

    ''' <summary>
    ''' The section is for the special account only: it shows while the advanced options switch of the
    ''' application page is on (the one that asks for the password). Called on every activation, so
    ''' coming back from that page picks the switch up.
    ''' </summary>
    Private Sub ArataSectiuneaIstoric()
        Dim k_avansat As Boolean = AppSettings.Current.AdvancedOptions
        lblTitluIstoric.Visible = k_avansat
        chkFaraMasca.Visible = k_avansat   ' slice 0097-11: advanced options only
        tlyIstoric.Visible = k_avansat
        If k_avansat Then IncarcaUltimaLunaAsync()
    End Sub

    ' UI boundary (Async Sub): reads the last month and what deleting it removes; failures are shown on the label.
    Private Async Sub IncarcaUltimaLunaAsync()
        Try
            btnStergeLuna.Enabled = False
            Dim k_api As IIstoricLuniApi = TryCast(ApiClient, IIstoricLuniApi)
            If k_api Is Nothing Then
                lblIstoricLuna.Text = "Serverul nu este disponibil în această fereastră."
                Return
            End If
            lblIstoricLuna.Text = "Se citește ultima lună din istoric…"
            Dim k_info As IstoricLunaInfo = Await Reauth.RunAsync(Function() k_api.CitesteUltimaLunaIstoricAsync(CancellationToken.None))
            lblIstoricLuna.Text = DescrieLuna(k_info)
            btnStergeLuna.Enabled = Not String.IsNullOrEmpty(k_info.Luna)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.IncarcaUltimaLunaAsync", ex)
            lblIstoricLuna.Text = "Ultima lună din istoric nu a putut fi citită: " & ex.Message
        End Try
    End Sub

    Private Shared Function DescrieLuna(k_info As IstoricLunaInfo) As String
        If k_info Is Nothing OrElse String.IsNullOrEmpty(k_info.Luna) Then Return "Istoricul este gol."
        Dim k_text As String = $"Ultima lună din istoric: {k_info.Eticheta} — {k_info.RanduriIstoric} rânduri, " &
                               $"{k_info.Angajamente} angajamente, {k_info.Rezervari} rezervări, " &
                               $"{k_info.Receptii} recepții, {k_info.Plati} plăți."
        If k_info.Blocata Then k_text &= vbCrLf & k_info.Motiv
        Return k_text
    End Function

    Private Async Sub BtnStergeLuna_Click(sender As Object, e As EventArgs) Handles btnStergeLuna.Click
        Const k_titlu As String = "Șterge ultima lună din istoric"
        Try
            Dim k_api As IIstoricLuniApi = TryCast(ApiClient, IIstoricLuniApi)
            If k_api Is Nothing Then Return
            btnStergeLuna.Enabled = False
            RaiseEvent BusyChanged(True)
            Dim k_info As IstoricLunaInfo
            Try
                ' Fresh read: the numbers on the label may be minutes old.
                k_info = Await Reauth.RunAsync(Function() k_api.CitesteUltimaLunaIstoricAsync(CancellationToken.None))
            Finally
                RaiseEvent BusyChanged(False)
            End Try
            lblIstoricLuna.Text = DescrieLuna(k_info)
            If String.IsNullOrEmpty(k_info.Luna) Then Return
            If k_info.Blocata Then
                KBotMessage.Show(FindForm(), k_info.Motiv, k_titlu, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If KBotMessage.Show(FindForm(),
                    $"Se șterge luna {k_info.Eticheta} din istoric: {k_info.RanduriIstoric} rânduri, {k_info.Rezervari} rezervări, " &
                    $"{k_info.Receptii} recepții și {k_info.Plati} plăți, pe {k_info.Angajamente} angajamente." & vbCrLf & vbCrLf &
                    "Valorile se refac la următoarea descărcare din FOREXE. Operația nu se poate anula. Continuați?",
                    k_titlu, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return

            RaiseEvent BusyChanged(True)
            Dim k_rezultat As IstoricLunaInfo
            Try
                k_rezultat = Await Reauth.RunAsync(Function() k_api.StergeLunaIstoricAsync(k_info.Luna, CancellationToken.None))
            Finally
                RaiseEvent BusyChanged(False)
            End Try
            RaiseEvent StatusChanged($"Luna {k_rezultat.Eticheta} a fost ștearsă din istoric.")
            KBotMessage.Show(FindForm(),
                $"Luna {k_rezultat.Eticheta} a fost ștearsă din istoric ({k_rezultat.RanduriIstoric} rânduri)." & vbCrLf & vbCrLf &
                "Reîncărcați arborele și descărcați din nou din FOREXE angajamentele lunii, ca valorile să se refacă.",
                k_titlu, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As ApiException
            GlobalErrorLog.Write("SetariForexeView.BtnStergeLuna_Click", ex)
            KBotMessage.Show(FindForm(), ex.Message, k_titlu, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.BtnStergeLuna_Click", ex)
            KBotMessage.Show(FindForm(), "Luna nu a putut fi ștearsă. Detalii în jurnalul de erori.",
                             k_titlu, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            IncarcaUltimaLunaAsync()
        End Try
    End Sub

    ' ---------------- theme ----------------

    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim p As ThemePalette = scheme.Palette
            BackColor = scheme.PanelBack()
            For Each k_panel As Control In New Control() {tlyPaginaStare, tlyPaginaBrowser, pnlPagina, tlyPaginaInternet, tlyPaginaAvansat, tlyPaginaFoldere}
                k_panel.BackColor = scheme.PanelBack()
            Next
            tlyStare.BackColor = scheme.PanelBack()
            tlyCertificat.BackColor = scheme.PanelBack()
            tlyBrowser.BackColor = scheme.PanelBack()
            tlyCaptura.BackColor = scheme.PanelBack()
            cmbCaptura.ApplyTheme(scheme)
            tlyFoldere.BackColor = scheme.PanelBack()
            tlyTests.BackColor = scheme.PanelBack()
            tlyIstoric.BackColor = scheme.PanelBack()
            ButtonStyles.ApplySecondary(btnStergeLuna, scheme)
            lblIstoricLuna.ForeColor = p.TextDimColor
            lblIstoricLuna.BackColor = Color.Transparent
            lblIstoricHint.ForeColor = p.TextDimColor
            lblIstoricHint.BackColor = Color.Transparent
            tlyViteza.BackColor = scheme.PanelBack()
            cmbMultiplicator.ApplyTheme(scheme)
            ButtonStyles.ApplySecondary(btnTesteazaViteza, scheme)
            For Each caption As Label In New Label() {lblConexiuneCaption, lblCertificatCaption, lblCertMemoratCaption,
                                                      lblWorkflowsCaption, lblRezultateCaption, lblExtraseCaption, lblFoldereHint,
                                                      lblAnswersCaption, lblTestsHint, lblCapturaCaption,
                                                      lblVitezaCaption, lblMultiplicatorCaption, lblVitezaHint}
                caption.ForeColor = p.TextDimColor
                caption.BackColor = Color.Transparent
            Next
            ButtonStyles.ApplySecondary(btnUitaCertificat, scheme)
            ' The connection colour depends on the STATE, not only on the scheme.
            ActualizeazaStarea()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForexeView.ApplyTheme", ex)
        End Try
    End Sub

End Class
