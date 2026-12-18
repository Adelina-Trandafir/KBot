Option Strict On
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' «Aplicație» (slice 0072): the global switches, how documents open, and the folders.
'''
''' <para><b>Three stores, one page.</b> The switches and the Excel option go to
''' <see cref="AppSettings"/> (<c>app_settings.json</c>, per user); the PDF engine keeps
''' living in <c>kbot_paths.json</c> (per machine -- what Adobe is installed there) through
''' <see cref="AdobeViewerSettings.Persist"/>, the same call the DDF view's combos make; the
''' folders keep living in <c>settings.json</c> through <see cref="SetariFoldere.Salveaza"/>.
''' The settings that only matter for the HOSTED Adobe window are NOT on the page
''' (slice 0072-01): choosing «Fereastră găzduită» opens <see cref="AdobeGazduireForm"/>,
''' and the «Opțiuni…» button under the combo reopens it later.</para>
'''
''' <para><b>Switches save on change; folders save on the button.</b> A switch is one value
''' and its effect is immediate. The folder grid is a set edited cell by cell, validated at
''' STARTUP (a path that cannot be written stops the launch), so it is written once, on
''' purpose, and the page says a restart is needed.</para>
'''
''' <para><b>The «Generale» tab is grouped by purpose (slice 0100):</b> «Fereastra principală» (how the
''' main window starts and its menu) and
''' «Avansat» (the advanced options and what hangs off them). Regrouping changed no behaviour. The multi-download
''' group that slice 0100 first put here moved to its own page, <see cref="SetariMultithreadView"/> (slice 0100-02:
''' the server decides whether it exists).</para>
'''
''' <para><b>The «FOREXE» tab (slice 0114-33)</b> holds what was the group «FOREXE» of «Generale» (the console, the browser button,
''' the reception picker, the two reception protections); it sits before «Finantare.Org».</para>
'''
''' <para><b>Three tabs (slice 0777).</b> A horizontal <see cref="KBotNavList"/> on top, like the
''' vertical one of the settings window: «Generale» (the switches), «Documente» (PDF / Excel)
''' and «KBOT» (the main tree: its order and, per order, the CODANGAJAMENT / SURSE columns --
''' the same keys the menu of the tree header's icon writes). The page follows
''' <see cref="AppSettings.Changed"/> so a choice made in that menu shows here at once.</para>
''' </summary>
Public Class SetariAplicatieView
    Implements ISetariView, IThemedContainer

    Public Event StatusChanged(text As String) Implements ISetariView.StatusChanged
    Public Event BusyChanged(busy As Boolean) Implements ISetariView.BusyChanged

    ' Guards the change handlers while the page fills its controls from the stores.
    Private _suppress As Boolean

    ' Tab keys of navPagini (authored in the designer).
    Private Const PAGE_GENERALE As String = "generale"
    Private Const PAGE_DOCUMENTE As String = "documente"
    Private Const PAGE_KBOT As String = "kbot"
    Private Const PAGE_AVACONT As String = "avacont"   ' slice AV08-01 (SetariAplicatieView.Avacont.vb)
    Private Const PAGE_FOREXE As String = "forexe"   ' slice 0114-33: after AVACONT, before «Finantare.Org»
    Private Const PAGE_FINANTARE As String = "finantare"   ' slice 0114-32: the page «Finantare.Org», after AVACONT

    ' Slice 0114-32: the server client of the page «Finantare.Org»; built at the first click on its tab.
    Private ReadOnly _apiClient As IApiClient
    Private ReadOnly _gate As ReauthGate   ' slice 0097-16
    Private _finantare As SetariFinantareView
    ' Slice DIR1-04: the page as a director has it (DirectorMode).
    Private ReadOnly _director As Boolean
    Private ReadOnly p_session As SessionContext

    ''' <summary>Designer only.</summary>
    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(k_apiClient As IApiClient, Optional k_gate As ReauthGate = Nothing, Optional k_director As Boolean = False,
                   Optional p_unitSession As SessionContext = Nothing)
        InitializeComponent()
        _apiClient = k_apiClient
        _gate = If(k_gate, ReauthGate.Direct)
        _director = k_director
        p_session = p_unitSession
        BuildCombos()
        If _director Then AplicaModulDirector()
        ' Raises SelectionChanged, which shows the first tab.
        navPagini.SelectedKey = PAGE_GENERALE
    End Sub

    ' Slice DIR1-04: a director has neither the group «Avansat» of the tab «Generale», nor the tabs «AVACONT», «FOREXE»
    ' and «Finantare.Org». The rows of the table are auto-sized: a hidden group leaves no gap.
    Private Sub AplicaModulDirector()
        Try
            For Each k_control As Control In New Control() {lblGrupAvansat, chkAvansate}
                k_control.Visible = False
            Next
            navPagini.SetItemVisible(PAGE_AVACONT, False)
            navPagini.SetItemVisible(PAGE_FOREXE, False)
            navPagini.SetItemVisible(PAGE_FINANTARE, False)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.AplicaModulDirector", ex)
            Throw
        End Try
    End Sub

    ' ---------------- tabs ----------------

    Private Sub NavPagini_SelectionChanged(key As String) Handles navPagini.SelectionChanged
        Try
            Dim page As Control
            Select Case key
                Case PAGE_GENERALE : page = tlyGenerale
                Case PAGE_DOCUMENTE : page = tlyPaginaDocumente
                Case PAGE_KBOT : page = tlyPaginaKbot
                Case PAGE_AVACONT : page = tlyPaginaAvacont
                Case PAGE_FOREXE : page = tlyPaginaForexe
                Case PAGE_FINANTARE : page = pnlFinantare
                Case Else
                    ' No silent no-ops: a tab added in the designer and forgotten here must show.
                    Throw New ArgumentException("Pagină necunoscută în setările aplicației: «" & key & "».")
            End Select
            If String.Equals(key, PAGE_FINANTARE, StringComparison.Ordinal) AndAlso _finantare Is Nothing AndAlso _apiClient IsNot Nothing Then
                _finantare = New SetariFinantareView(_apiClient, _gate)
                SetariChild.Embed(pnlFinantare, _finantare,
                                  Sub(k_text) RaiseEvent StatusChanged(k_text),
                                  Sub(k_busy) RaiseEvent BusyChanged(k_busy))
            End If
            For Each p As Control In New Control() {tlyGenerale, tlyPaginaDocumente, tlyPaginaKbot, tlyPaginaAvacont, tlyPaginaForexe, pnlFinantare}
                p.Visible = ReferenceEquals(p, page)
            Next
            If ReferenceEquals(page, pnlFinantare) AndAlso _finantare IsNot Nothing Then _finantare.Activated()
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("SetariAplicatieView.NavPagini_SelectionChanged", ex)
        End Try
    End Sub

    ' The shared store can change under the page (the tree header's menu): follow it while
    ' the page has a window. AppSettings is static, so the subscription ends with the handle.
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        AddHandler AppSettings.Changed, AddressOf AppSettings_Changed
    End Sub

    Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
        RemoveHandler AppSettings.Changed, AddressOf AppSettings_Changed
        MyBase.OnHandleDestroyed(e)
    End Sub

    Private Sub AppSettings_Changed(sender As Object, e As EventArgs)
        Try
            If IsDisposed OrElse Not IsHandleCreated Then Return
            If InvokeRequired Then
                BeginInvoke(New Action(AddressOf UrmeazaSetarile))
            Else
                UrmeazaSetarile()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.AppSettings_Changed", ex)
        End Try
    End Sub

    ' What follows the shared store: the tree tab and the advanced-options switch.
    Private Sub UrmeazaSetarile()
        IncarcaArborele()
        Dim before As Boolean = _suppress
        _suppress = True
        Try
            chkAvansate.Checked = AppSettings.Current.AdvancedOptions
            AplicaOptiunileAvansate(AppSettings.Current.AdvancedOptions)
            ' Slice 000T-13: the tutorial of the start switches itself off when it was seen to the end.
            chkTutorialInitial.Checked = AppSettings.Current.ShowStartTutorial
            chkAvertismentAdobe.Checked = AppSettings.Current.ShowAdobeAdvice
            chkHistoryCaption.Checked = AppSettings.Current.ShowNavigationHistoryCaption
            chkHistoryRibbon.Checked = AppSettings.Current.ShowNavigationHistoryRibbon
        Finally
            _suppress = before
        End Try
    End Sub

    ' ---------------- advanced options ----------------

    ' The documents tab is an advanced page (operator, 24.09.2026). Hidden while it is the
    ' selected tab -> back to the switches, so the page never shows a tab without its button.
    Private Sub AplicaOptiunileAvansate(shown As Boolean)
        shown = shown AndAlso Not _director   ' slice DIR1-04
        navPagini.SetItemVisible(PAGE_DOCUMENTE, shown)
        If Not shown AndAlso String.Equals(navPagini.SelectedKey, PAGE_DOCUMENTE, StringComparison.Ordinal) Then
            navPagini.SelectedKey = PAGE_GENERALE
        End If
    End Sub

    ' Ticking asks for the password; a wrong or abandoned prompt puts the tick back. Unticking
    ' needs nothing. The settings window follows AppSettings.Changed for its own pages.
    Private Sub ChkAvansate_CheckedChanged(sender As Object, e As EventArgs) Handles chkAvansate.CheckedChanged
        Try
            If _suppress Then Return
            If chkAvansate.Checked Then
                Dim ok As Boolean
                Using dlg As New ParolaAvansataForm()
                    ok = dlg.ShowDialog(FindForm()) = DialogResult.OK
                End Using
                If Not ok Then
                    _suppress = True
                    Try
                        chkAvansate.Checked = False
                    Finally
                        _suppress = False
                    End Try
                    RaiseEvent StatusChanged("Opțiunile avansate au rămas oprite.")
                    Return
                End If
            End If
            SalveazaComutator(Sub(s) s.AdvancedOptions = chkAvansate.Checked,
                              If(chkAvansate.Checked, "Opțiunile avansate sunt active.", "Opțiunile avansate sunt ascunse."))
            AplicaOptiunileAvansate(AppSettings.Current.AdvancedOptions)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.ChkAvansate_CheckedChanged", ex)
        End Try
    End Sub

    Public ReadOnly Property ViewKey As String Implements ISetariView.ViewKey
        Get
            Return "aplicatie"
        End Get
    End Property

    Public Function CanClose() As Boolean Implements ISetariView.CanClose
        Return _finantare Is Nothing OrElse _finantare.CanClose()
    End Function

    Public Sub Activated() Implements ISetariView.Activated
        Try
            IncarcaComutatoarele()
            IncarcaDocumentele()
            IncarcaArborele()
            IncarcaAvacont()
            If _finantare IsNot Nothing AndAlso pnlFinantare.Visible Then _finantare.Activated()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.Activated", ex)
        End Try
    End Sub

    ' ---------------- combos (labels only; values come at Activated) ----------------

    Private Sub BuildCombos()
        Try
            cboVerbose.Items.Add(New VerboseItem(Nothing, "Implicit (pornit pe Debug, oprit pe Release)"))
            cboVerbose.Items.Add(New VerboseItem(True, "Pornit — tot ce scrie robotul"))
            cboVerbose.Items.Add(New VerboseItem(False, "Oprit — doar <Log> și erorile"))

            ' The plain ActiveX engine is no longer offered (the code behind it stays). Only the Read Mode one is.
            For Each g As AdobePreviewEngine In New AdobePreviewEngine() {AdobePreviewEngine.WindowHost, AdobePreviewEngine.ActiveXReadMode}
                cboAdobeMotor.Items.Add(New AdobeEngineItem(g))
            Next
            For Each r As ExcelRibbonMode In New ExcelRibbonMode() {ExcelRibbonMode.HideDockWindow, ExcelRibbonMode.Excel4Macro}
                cboExcelRibbon.Items.Add(New RibbonItem(r))
            Next

            cboSortare.Items.Add(New SortItem(AppSettings.TreeSortName, "După nume"))
            cboSortare.Items.Add(New SortItem(AppSettings.TreeSortDate, "După data creării"))
            ' Index 0 = ascending, 1 = descending (read back by index in IncarcaArborele).
            cboOrdine.Items.Add("Crescătoare")
            cboOrdine.Items.Add("Descrescătoare")
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.BuildCombos", ex)
            Throw
        End Try
    End Sub

    ' ---------------- switches ----------------

    Private Sub IncarcaComutatoarele()
        _suppress = True
        Try
            Dim s As AppSettings = AppSettings.Current
            SelecteazaVerbose(s.VerboseLogging)
            chkRibbonCompact.Checked = s.RibbonCompact
            chkSidebarInSpate.Checked = s.SidebarBehindPages
            chkHistoryCaption.Checked = s.ShowNavigationHistoryCaption
            chkHistoryRibbon.Checked = s.ShowNavigationHistoryRibbon
            chkShowBrowser.Checked = s.ShowBrowserButton
            chkReceptii.Checked = s.ReceptiiCheckedOnOpen
            chkKeZi.Checked = s.KeBlockSameDayReception
            chkProtectiePlati.Checked = s.ContariProtectiePlati
            chkStartMaximized.Checked = s.StartMaximized
            chkTutorialInitial.Checked = s.ShowStartTutorial
            chkAvertismentAdobe.Checked = s.ShowAdobeAdvice
            chkAvansate.Checked = s.AdvancedOptions
            AplicaOptiunileAvansate(s.AdvancedOptions)
        Finally
            _suppress = False
        End Try
    End Sub

    Private Sub SelecteazaVerbose(value As Boolean?)
        For i As Integer = 0 To cboVerbose.Items.Count - 1
            Dim item As VerboseItem = DirectCast(cboVerbose.Items(i), VerboseItem)
            If Nullable.Equals(item.Value, value) Then
                cboVerbose.SelectedIndex = i
                Return
            End If
        Next
        cboVerbose.SelectedIndex = 0
    End Sub

    ''' <summary>
    ''' One saver for every switch: copies the current store, applies the change, writes it
    ''' (which makes it Current and raises Changed), and reports on the band. A write that
    ''' fails is said, and the control is put back to what the store still holds.
    ''' </summary>
    Private Sub SalveazaComutator(aplica As Action(Of AppSettings), mesaj As String)
        Try
            If _suppress Then Return
            Dim copie As AppSettings = AppSettings.Current.Clone()
            aplica(copie)
            copie.Save()
            RaiseEvent StatusChanged(mesaj)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.SalveazaComutator", ex)
            RaiseEvent StatusChanged("Setarea nu a putut fi salvată: " & ex.Message)
            IncarcaComutatoarele()
            IncarcaDocumentele()
            IncarcaArborele()
            IncarcaAvacont()
        End Try
    End Sub

    Private Sub CboVerbose_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboVerbose.SelectedIndexChanged
        Dim item As VerboseItem = TryCast(cboVerbose.SelectedItem, VerboseItem)
        If item Is Nothing Then Return
        SalveazaComutator(Sub(s) s.VerboseLogging = item.Value,
                          "Consola FOREXE: " & item.ToString() & ".")
        ' Effect at once on every open console (slice 0071 re-renders from its buffer).
        ' «Implicit» puts the build's own default back: on in Debug, off in Release.
        If Not _suppress Then
            Dim buildDefault As Boolean
#If DEBUG Then
            buildDefault = True
#Else
            buildDefault = False
#End If
            RichTextBoxLogger.VerboseLogging = If(item.Value, buildDefault)
        End If
    End Sub

    ' Slice 0114-24: the ribbon of the main window follows at once (AvacontMain listens to AppSettings.Changed).
    Private Sub ChkRibbonCompact_CheckedChanged(sender As Object, e As EventArgs) Handles chkRibbonCompact.CheckedChanged
        SalveazaComutator(Sub(s) s.RibbonCompact = chkRibbonCompact.Checked,
                          If(chkRibbonCompact.Checked, "Panglica este compactă.", "Panglica are mărimea obișnuită."))
    End Sub

    Private Sub ChkHistoryCaption_CheckedChanged(sender As Object, e As EventArgs) Handles chkHistoryCaption.CheckedChanged
        SalveazaComutator(Sub(s) s.ShowNavigationHistoryCaption = chkHistoryCaption.Checked,
                          If(chkHistoryCaption.Checked, "Istoricul se vede în bara de titlu.", "Istoricul este ascuns din bara de titlu."))
    End Sub

    Private Sub ChkHistoryRibbon_CheckedChanged(sender As Object, e As EventArgs) Handles chkHistoryRibbon.CheckedChanged
        SalveazaComutator(Sub(s) s.ShowNavigationHistoryRibbon = chkHistoryRibbon.Checked,
                          If(chkHistoryRibbon.Checked, "Istoricul se vede în ribbon.", "Istoricul este ascuns din ribbon."))
    End Sub

    ' The side panel of the main window follows at once (AvacontMain listens to AppSettings.Changed).
    Private Sub ChkSidebarInSpate_CheckedChanged(sender As Object, e As EventArgs) Handles chkSidebarInSpate.CheckedChanged
        SalveazaComutator(Sub(s) s.SidebarBehindPages = chkSidebarInSpate.Checked,
                          If(chkSidebarInSpate.Checked, "Meniul lateral stă în spatele machetelor.", "Meniul lateral se vede tot timpul."))
    End Sub

    Private Sub ChkShowBrowser_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowBrowser.CheckedChanged
        SalveazaComutator(Sub(s) s.ShowBrowserButton = chkShowBrowser.Checked,
                          If(chkShowBrowser.Checked, "Butonul «Arată browserul» este oferit.", "Butonul «Arată browserul» este ascuns."))
    End Sub

    Private Sub ChkReceptii_CheckedChanged(sender As Object, e As EventArgs) Handles chkReceptii.CheckedChanged
        SalveazaComutator(Sub(s) s.ReceptiiCheckedOnOpen = chkReceptii.Checked,
                          If(chkReceptii.Checked, "Selectorul de recepții pornește cu tot bifat.", "Selectorul de recepții pornește gol."))
    End Sub

    ' Slice KE06: a new reception for an invoice is refused when the angajament already has one on that date.
    Private Sub ChkKeZi_CheckedChanged(sender As Object, e As EventArgs) Handles chkKeZi.CheckedChanged
        SalveazaComutator(Sub(s) s.KeBlockSameDayReception = chkKeZi.Checked,
                          If(chkKeZi.Checked, "«Recepție nouă» nu mai merge într-o zi în care angajamentul are deja o recepție.",
                             "«Recepție nouă» poate face și a doua recepție în aceeași zi."))
    End Sub

    ' Slice 04EF-01: a payment in «Contari» for an invoice with no active reception is refused (on) or only warned about (off).
    Private Sub ChkProtectiePlati_CheckedChanged(sender As Object, e As EventArgs) Handles chkProtectiePlati.CheckedChanged
        SalveazaComutator(Sub(s) s.ContariProtectiePlati = chkProtectiePlati.Checked,
                          If(chkProtectiePlati.Checked, "În «Contări», o plată fără recepție asociată nu se mai poate salva.",
                             "În «Contări», lipsa recepției doar avertizează; plata se poate salva."))
    End Sub

    ' Slice 0097-02: the main window opens maximized. Read once, when the window opens.
    Private Sub ChkStartMaximized_CheckedChanged(sender As Object, e As EventArgs) Handles chkStartMaximized.CheckedChanged
        SalveazaComutator(Sub(s) s.StartMaximized = chkStartMaximized.Checked,
                          If(chkStartMaximized.Checked,
                             "Fereastra principală va porni mărită pe tot ecranul. Se aplică de la următoarea pornire.",
                             "Fereastra principală va porni la mărimea ei obișnuită. Se aplică de la următoarea pornire."))
    End Sub

    ' Slice 000T-13: the short tutorial of the start, until seen to the end or switched off.
    Private Sub ChkTutorialInitial_CheckedChanged(sender As Object, e As EventArgs) Handles chkTutorialInitial.CheckedChanged
        SalveazaComutator(Sub(s) s.ShowStartTutorial = chkTutorialInitial.Checked,
                          If(chkTutorialInitial.Checked,
                             "Tutorialul de început va porni singur la următoarea pornire a K-BOT.",
                             "Tutorialul de început nu mai pornește singur. Îl găsești oricând la «?», la «Tutoriale»."))
    End Sub

    ' The advice about the installed Adobe at start (free Reader 2025+ recommended). Read at start.
    Private Sub ChkAvertismentAdobe_CheckedChanged(sender As Object, e As EventArgs) Handles chkAvertismentAdobe.CheckedChanged
        SalveazaComutator(Sub(s) s.ShowAdobeAdvice = chkAvertismentAdobe.Checked,
                          If(chkAvertismentAdobe.Checked,
                             "K-BOT te va avertiza la pornire dacă Adobe e mai vechi de 2025.",
                             "K-BOT nu te mai avertizează despre versiunea Adobe."))
    End Sub

    ' ---------------- documents ----------------

    Private Sub IncarcaDocumentele()
        _suppress = True
        Try
            SelecteazaMotor(AdobeViewerSettings.CurrentEngine().Value)
            SelecteazaPanglica(OfficeHostSettings.CurrentExcelRibbon().Value)
            chkAcroTrace.Checked = AcroPdfTraceLog.SwitchedOn
            chkAcroNou.Checked = AppSettings.Current.AcroPdfFreshControl
            chkAcroLatime.Checked = AppSettings.Current.AcroPdfFitWidth
            chkAdobeClasic.Checked = AppSettings.Current.AdobeClassicUi
            IncarcaBifeleAdobe()
            ActualizeazaDisponibilitateaAdobe()
        Finally
            _suppress = False
        End Try
    End Sub

    ' The two checkboxes below mirror Adobe's own Preferences: the registry is the store, so they are
    ' read here every time the page is shown and never kept in app_settings.json.
    Private Sub IncarcaBifeleAdobe()
        Try
            chkAdobeHover.Checked = AdobeUserCheckboxes.GetFieldHoverBorder()
            chkAdobeSemnareModerna.Checked = AdobeUserCheckboxes.GetModernSigningUi()
        Catch ex As Exception
            ' GetXxx already logged; the page stays usable, the boxes are left disabled.
            chkAdobeHover.Enabled = False
            chkAdobeSemnareModerna.Enabled = False
            RaiseEvent StatusChanged("Preferințele Adobe nu au putut fi citite: " & ex.Message)
        End Try
    End Sub

    Private Sub SelecteazaMotor(engine As AdobePreviewEngine)
        For i As Integer = 0 To cboAdobeMotor.Items.Count - 1
            If DirectCast(cboAdobeMotor.Items(i), AdobeEngineItem).Engine = engine Then cboAdobeMotor.SelectedIndex = i : Return
        Next
    End Sub

    Private Sub SelecteazaPanglica(mode As ExcelRibbonMode)
        For i As Integer = 0 To cboExcelRibbon.Items.Count - 1
            If DirectCast(cboExcelRibbon.Items(i), RibbonItem).Mode = mode Then cboExcelRibbon.SelectedIndex = i : Return
        Next
    End Sub

    ' The «Opțiuni…» button is for the HOSTED WINDOW only; on ActiveX the settings behind
    ' it do nothing, and a button that opens a dialog which changes nothing would look like it
    ' acts (same rule as DdfDocumentPage). The reverse holds for the ActiveX rows and the script
    ' messages button: they are shown only while an ActiveX engine is the one in use.
    Private Sub ActualizeazaDisponibilitateaAdobe()
        ' Slice PDF01-01 (operator, 10.12.2026): PDFV2 is the only viewer. The hosted window is not offered any more: the engine
        ' combo, the options button for it, «control nou la fiecare document» and the old viewer's detailed trace are hidden (a
        ' switch that changes nothing looks like it acts). The page-width box and the alerts button stay.
        lblAdobeMotor.Visible = False
        cboAdobeMotor.Visible = False
        btnAdobeGazduire.Visible = False
        chkAcroTrace.Visible = False
        chkAcroNou.Visible = False
        chkAcroLatime.Visible = True
        btnMesajeAdobe.Visible = True
    End Sub

    ' The engine picked in the combo; with nothing picked (the stored engine is one the combo no
    ' longer offers) the stored one.
    Private Function MotorulCurent() As AdobePreviewEngine
        Dim motor As AdobeEngineItem = TryCast(cboAdobeMotor.SelectedItem, AdobeEngineItem)
        Return If(motor Is Nothing, AdobeViewerSettings.CurrentEngine().Value, motor.Engine)
    End Function

    Private Function MotorulEsteFereastra() As Boolean
        Return MotorulCurent() = AdobePreviewEngine.WindowHost
    End Function

    ''' <summary>
    ''' The engine saves into kbot_paths.json next to the two values it does not own (Persist
    ''' writes all three; they are read back from the store, untouched). Choosing the hosted
    ''' window then opens the dialog with its settings -- the operator's request: they
    ''' appear the moment that engine is picked, not as rows sitting on the page.
    ''' </summary>
    Private Sub CboAdobeMotor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAdobeMotor.SelectedIndexChanged
        Try
            If _suppress Then Return
            Dim motor As AdobeEngineItem = TryCast(cboAdobeMotor.SelectedItem, AdobeEngineItem)
            If motor Is Nothing Then Return
            ActualizeazaDisponibilitateaAdobe()

            Dim salvat As Boolean = AdobeViewerSettings.Persist(AdobeViewerSettings.CurrentMode().Value,
                                                                AdobeViewerSettings.CurrentNewInstance().Value,
                                                                motor.Engine)
            RaiseEvent StatusChanged(If(salvat,
                "Motorul PDF a fost salvat (kbot_paths.json). Documentul următor îl folosește.",
                "Motorul PDF s-a aplicat pentru sesiunea curentă, dar nu a putut fi salvat. Detalii în jurnalul de erori."))

            If motor.Engine = AdobePreviewEngine.WindowHost Then DeschideOptiunileGazduirii()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.CboAdobeMotor_SelectedIndexChanged", ex)
            RaiseEvent StatusChanged("Setările Adobe nu au putut fi salvate: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnAdobeGazduire_Click(sender As Object, e As EventArgs) Handles btnAdobeGazduire.Click
        Try
            DeschideOptiunileGazduirii()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.BtnAdobeGazduire_Click", ex)
            RaiseEvent StatusChanged("Fereastra de opțiuni nu a putut fi deschisă: " & ex.Message)
        End Try
    End Sub

    ' The list of Adobe script alerts closed automatically (AdobeMesajeForm writes it itself).
    Private Sub BtnMesajeAdobe_Click(sender As Object, e As EventArgs) Handles btnMesajeAdobe.Click
        Try
            Using dlg As New AdobeMesajeForm()
                If dlg.ShowDialog(FindForm()) = DialogResult.OK Then RaiseEvent StatusChanged(dlg.Rezumat)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.BtnMesajeAdobe_Click", ex)
            RaiseEvent StatusChanged("Lista mesajelor Adobe nu a putut fi deschisă: " & ex.Message)
        End Try
    End Sub

    Private Sub CfpStampClick(p_sender As Object, p_event As EventArgs) Handles p_btnCfpStamp.Click
        Try
            Using p_dialog As New CfpStampForm(If(p_session?.NumeUnitate, String.Empty), If(p_session?.DbName, String.Empty))
                p_dialog.ShowDialog(FindForm())
                RaiseEvent StatusChanged(p_dialog.ResultMessage)
            End Using
        Catch p_error As Exception
            GlobalErrorLog.Write("SetariAplicatieView.CfpStampClick", p_error)
            RaiseEvent StatusChanged(p_error.Message)
        End Try
    End Sub

    ' Modal, owned by the settings window; the dialog writes its own stores and hands back one
    ' line for the band. Abandoned = nothing changed, and the band says nothing.
    Private Sub DeschideOptiunileGazduirii()
        Using dlg As New AdobeGazduireForm()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then RaiseEvent StatusChanged(dlg.Rezumat)
        End Using
    End Sub

    ' The ActiveX viewer's exhaustive trace (AcroPdfTraceLog). NOT saved: held in memory for this
    ' run only, so every start of the application begins with it off (operator, 24.09.2026).
    ' It records from the next document load until that document is open or a blocking error.
    Private Sub ChkAcroTrace_CheckedChanged(sender As Object, e As EventArgs) Handles chkAcroTrace.CheckedChanged
        Try
            If _suppress Then Return
            AcroPdfTraceLog.SwitchedOn = chkAcroTrace.Checked
            RaiseEvent StatusChanged(If(chkAcroTrace.Checked,
                "Jurnalul de diagnostic ActiveX este pornit până la închiderea aplicației: Logs\" &
                "activex_check.log, de la următoarea deschidere de document.",
                "Jurnalul de diagnostic ActiveX este oprit."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.ChkAcroTrace_CheckedChanged", ex)
        End Try
    End Sub

    ' Adobe starts in its classic interface (slice 0078-10). Saved; AdobeUiPreference writes the
    ' registry value when the next document opens, and puts it back at exit. Switching it off
    ' puts the operator's own value back at once.
    Private Sub ChkAdobeClasic_CheckedChanged(sender As Object, e As EventArgs) Handles chkAdobeClasic.CheckedChanged
        If _suppress Then Return
        SalveazaComutator(Sub(s) s.AdobeClassicUi = chkAdobeClasic.Checked,
                          If(chkAdobeClasic.Checked,
                             "Adobe va porni în interfața clasică, de la următorul document deschis.",
                             "Adobe nu mai este pus pe interfața clasică. Valoarea ta din Adobe a fost pusă la loc."))
        If Not chkAdobeClasic.Checked Then AdobeUiPreference.Restore(Nothing)
    End Sub

    ' «Show border hover color for fields» -> written straight into Adobe's preferences.
    Private Sub ChkAdobeHover_CheckedChanged(sender As Object, e As EventArgs) Handles chkAdobeHover.CheckedChanged
        Try
            If _suppress Then Return
            AdobeUserCheckboxes.SetFieldHoverBorder(chkAdobeHover.Checked)
            RaiseEvent StatusChanged(If(chkAdobeHover.Checked,
                "Adobe: câmpurile au chenar colorat la trecerea mouse-ului. Se aplică de la următorul Adobe pornit.",
                "Adobe: câmpurile nu mai au chenar colorat la trecerea mouse-ului. Se aplică de la următorul Adobe pornit."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.ChkAdobeHover_CheckedChanged", ex)
            RaiseEvent StatusChanged("Preferința Adobe nu a putut fi salvată: " & ex.Message)
            IncarcaDocumentele()
        End Try
    End Sub

    ' «Use modern user interface for signing and Digital ID configuration» -> same.
    Private Sub ChkAdobeSemnareModerna_CheckedChanged(sender As Object, e As EventArgs) Handles chkAdobeSemnareModerna.CheckedChanged
        Try
            If _suppress Then Return
            AdobeUserCheckboxes.SetModernSigningUi(chkAdobeSemnareModerna.Checked)
            RaiseEvent StatusChanged(If(chkAdobeSemnareModerna.Checked,
                "Adobe: semnarea folosește interfața modernă. Se aplică de la următorul Adobe pornit.",
                "Adobe: semnarea folosește interfața clasică. Se aplică de la următorul Adobe pornit."))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.ChkAdobeSemnareModerna_CheckedChanged", ex)
            RaiseEvent StatusChanged("Preferința Adobe nu a putut fi salvată: " & ex.Message)
            IncarcaDocumentele()
        End Try
    End Sub

    ' ActiveX: a new AcroPDF control for every document asked for (DDF and ORD). Saved.
    Private Sub ChkAcroNou_CheckedChanged(sender As Object, e As EventArgs) Handles chkAcroNou.CheckedChanged
        If _suppress Then Return
        SalveazaComutator(Sub(s) s.AcroPdfFreshControl = chkAcroNou.Checked,
                          If(chkAcroNou.Checked,
                             "ActiveX: fiecare document nou se deschide într-un control Adobe nou.",
                             "ActiveX: documentele se încarcă în același control Adobe."))
    End Sub

    ' ActiveX only (slice 0078-15, operator 07.10.2026): Ctrl+2 after Adobe's Read Mode. Read at every load.
    Private Sub ChkAcroLatime_CheckedChanged(sender As Object, e As EventArgs) Handles chkAcroLatime.CheckedChanged
        If _suppress Then Return
        SalveazaComutator(Sub(s) s.AcroPdfFitWidth = chkAcroLatime.Checked,
                          If(chkAcroLatime.Checked,
                             "ActiveX: documentele se deschid cu pagina pe toată lățimea.",
                             "ActiveX: documentele se deschid la mărimea aleasă de Adobe."))
    End Sub

    Private Sub CboExcelRibbon_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboExcelRibbon.SelectedIndexChanged
        Dim item As RibbonItem = TryCast(cboExcelRibbon.SelectedItem, RibbonItem)
        If item Is Nothing Then Return
        SalveazaComutator(Sub(s) s.ExcelRibbon = OfficeHostSettings.ExcelRibbonToText(item.Mode),
                          "Panglica Excel: " & item.ToString() & ". Se aplică documentului următor.")
    End Sub

    ' ---------------- KBOT: the main tree (slice 0777) ----------------

    ' Also reached from AppSettings.Changed, i.e. possibly from inside SalveazaComutator's
    ' own Save: the previous suppress state is put back, not forced to False.
    Private Sub IncarcaArborele()
        Dim before As Boolean = _suppress
        _suppress = True
        Try
            Dim s As AppSettings = AppSettings.Current
            Dim wanted As String = If(s.TreeSortIsDate, AppSettings.TreeSortDate, AppSettings.TreeSortName)
            For i As Integer = 0 To cboSortare.Items.Count - 1
                If DirectCast(cboSortare.Items(i), SortItem).Value = wanted Then cboSortare.SelectedIndex = i : Exit For
            Next
            cboOrdine.SelectedIndex = If(s.TreeSortDescending, 1, 0)
            chkNumeCod.Checked = s.TreeNameShowCod
            chkNumeSurse.Checked = s.TreeNameShowSurse
            chkDataCod.Checked = s.TreeDateShowCod
            chkDataSurse.Checked = s.TreeDateShowSurse
            txtLatimeCod.Text = s.TreeCodColumnWidth.ToString(Globalization.CultureInfo.InvariantCulture)
            txtLatimeSurse.Text = s.TreeSurseColumnWidth.ToString(Globalization.CultureInfo.InvariantCulture)
        Finally
            _suppress = before
        End Try
    End Sub

    Private Sub CboOrdine_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboOrdine.SelectedIndexChanged
        If cboOrdine.SelectedIndex < 0 Then Return
        Dim descending As Boolean = (cboOrdine.SelectedIndex = 1)
        SalveazaComutator(Sub(s) s.TreeSortDescending = descending,
                          "Arborele de angajamente se ordonează " & If(descending, "descrescător", "crescător") & ".")
    End Sub

    Private Sub CboSortare_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSortare.SelectedIndexChanged
        Dim item As SortItem = TryCast(cboSortare.SelectedItem, SortItem)
        If item Is Nothing Then Return
        SalveazaComutator(Sub(s) s.TreeSort = item.Value,
                          "Arborele de angajamente se sortează " & item.ToString().ToLowerInvariant() & ".")
    End Sub

    Private Sub ChkNumeCod_CheckedChanged(sender As Object, e As EventArgs) Handles chkNumeCod.CheckedChanged
        SalveazaComutator(Sub(s) s.TreeNameShowCod = chkNumeCod.Checked,
                          ColumnMessage("CODANGAJAMENT", "după nume", chkNumeCod.Checked))
    End Sub

    Private Sub ChkNumeSurse_CheckedChanged(sender As Object, e As EventArgs) Handles chkNumeSurse.CheckedChanged
        SalveazaComutator(Sub(s) s.TreeNameShowSurse = chkNumeSurse.Checked,
                          ColumnMessage("SURSE", "după nume", chkNumeSurse.Checked))
    End Sub

    Private Sub ChkDataCod_CheckedChanged(sender As Object, e As EventArgs) Handles chkDataCod.CheckedChanged
        SalveazaComutator(Sub(s) s.TreeDateShowCod = chkDataCod.Checked,
                          ColumnMessage("CODANGAJAMENT", "după dată", chkDataCod.Checked))
    End Sub

    Private Sub ChkDataSurse_CheckedChanged(sender As Object, e As EventArgs) Handles chkDataSurse.CheckedChanged
        SalveazaComutator(Sub(s) s.TreeDateShowSurse = chkDataSurse.Checked,
                          ColumnMessage("SURSE", "după dată", chkDataSurse.Checked))
    End Sub

    ' The widths save when the field is left or on Enter -- not on every keystroke, where
    ' «1» on the way to «140» would already re-lay the tree with a 1 px column.
    Private Sub TxtLatimeCod_Leave(sender As Object, e As EventArgs) Handles txtLatimeCod.Leave
        SalveazaLatimea(txtLatimeCod, "CODANGAJAMENT",
                        Function(s) s.TreeCodColumnWidth, Sub(s, w) s.TreeCodColumnWidth = w)
    End Sub

    Private Sub TxtLatimeSurse_Leave(sender As Object, e As EventArgs) Handles txtLatimeSurse.Leave
        SalveazaLatimea(txtLatimeSurse, "SURSE",
                        Function(s) s.TreeSurseColumnWidth, Sub(s, w) s.TreeSurseColumnWidth = w)
    End Sub

    Private Sub TxtLatime_FieldKeyDown(sender As Object, e As KeyEventArgs) Handles txtLatimeCod.FieldKeyDown, txtLatimeSurse.FieldKeyDown
        Try
            If e.KeyCode <> Keys.Enter Then Return
            e.SuppressKeyPress = True
            If ReferenceEquals(sender, txtLatimeCod) Then
                TxtLatimeCod_Leave(sender, EventArgs.Empty)
            Else
                TxtLatimeSurse_Leave(sender, EventArgs.Empty)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.TxtLatime_FieldKeyDown", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Validates one width field and saves it. Not a whole number in range -> the band says
    ''' why and the field goes back to the stored value. Unchanged -> nothing is written.
    ''' </summary>
    Private Sub SalveazaLatimea(field As KBotTextField, column As String,
                                read As Func(Of AppSettings, Integer),
                                write As Action(Of AppSettings, Integer))
        Try
            If _suppress Then Return
            Dim stored As Integer = read(AppSettings.Current)
            Dim raw As String = If(field.Text, String.Empty).Trim()
            Dim asked As Integer
            If Not Integer.TryParse(raw, Globalization.NumberStyles.None,
                                    Globalization.CultureInfo.InvariantCulture, asked) OrElse
               Not AppSettings.IsValidTreeColumnWidth(asked) Then
                RaiseEvent StatusChanged("Lățimea coloanei " & column & " trebuie să fie un număr între " &
                                         AppSettings.TreeColumnWidthMin & " și " & AppSettings.TreeColumnWidthMax &
                                         ". A rămas " & stored & ".")
                UrmeazaSetarile()
                Return
            End If
            If asked = stored Then Return
            SalveazaComutator(Sub(s) write(s, asked),
                              "Coloana " & column & " are acum " & asked & " px.")
        Catch ex As Exception
            ' Reached from Leave / KeyDown only: UI boundary, log and swallow.
            GlobalErrorLog.Write("SetariAplicatieView.SalveazaLatimea", ex)
        End Try
    End Sub

    Private Shared Function ColumnMessage(column As String, sortText As String, shown As Boolean) As String
        Return "Coloana " & column & " este " & If(shown, "afișată", "ascunsă") &
               " la sortarea " & sortText & "."
    End Function

    ' ---------------- theme ----------------

    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim p As ThemePalette = scheme.Palette
            BackColor = scheme.PanelBack()
            For Each t As Control In New Control() {tlyGenerale, tlyComutatoare, tlyPaginaDocumente, tlyDocumente,
                                                   tlyPaginaKbot, tlyArbore, tlyPaginaAvacont, tlyPaginaForexe, tlyForexe, pnlFinantare}
                t.BackColor = scheme.PanelBack()
            Next
            For Each caption As Label In New Label() {lblVerbose, lblAdobeMotor, lblExcelRibbon,
                                                      lblSortare, lblOrdine, lblColoaneNume, lblColoaneData,
                                                      lblLatimeCod, lblLatimeSurse}
                caption.ForeColor = p.TextDimColor
                caption.BackColor = Color.Transparent
            Next
            ButtonStyles.ApplySecondary(btnAdobeGazduire, scheme)
            ButtonStyles.ApplySecondary(p_btnCfpStamp, scheme)
            ButtonStyles.ApplySecondary(btnMesajeAdobe, scheme)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAplicatieView.ApplyTheme", ex)
        End Try
    End Sub

    ' ---------------- combo items (POCOs, no Try/Catch) ----------------

    Private NotInheritable Class VerboseItem
        Public ReadOnly Property Value As Boolean?
        Private ReadOnly _label As String

        Public Sub New(value As Boolean?, label As String)
            Me.Value = value
            _label = label
        End Sub

        Public Overrides Function ToString() As String
            Return _label
        End Function
    End Class

    Private NotInheritable Class SortItem
        Public ReadOnly Property Value As String
        Private ReadOnly _label As String

        Public Sub New(value As String, label As String)
            Me.Value = value
            _label = label
        End Sub

        Public Overrides Function ToString() As String
            Return _label
        End Function
    End Class

    Private NotInheritable Class RibbonItem
        Public ReadOnly Property Mode As ExcelRibbonMode

        Public Sub New(mode As ExcelRibbonMode)
            Me.Mode = mode
        End Sub

        Public Overrides Function ToString() As String
            Return OfficeHostSettings.ExcelRibbonLabel(Mode)
        End Function
    End Class
End Class

''' <summary>O intrare din combo-ul «Motor previzualizare». POCO -&gt; fără Try/Catch.</summary>
Friend NotInheritable Class AdobeEngineItem
    Public ReadOnly Property Engine As AdobePreviewEngine

    Public Sub New(engine As AdobePreviewEngine)
        Me.Engine = engine
    End Sub

    Public Overrides Function ToString() As String
        Return AdobeViewerSettings.EngineLabel(Engine)
    End Function
End Class

''' <summary>O intrare din combo-ul «Instanță nouă Adobe». POCO -&gt; fără Try/Catch.</summary>
Friend NotInheritable Class AdobeNewInstanceItem
    Public ReadOnly Property Mode As AdobeNewInstanceMode

    Public Sub New(mode As AdobeNewInstanceMode)
        Me.Mode = mode
    End Sub

    Public Overrides Function ToString() As String
        Return AdobeViewerSettings.NewInstanceLabel(Mode)
    End Function
End Class
