Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice 0087 -- the header menu (menuNou, opened by btnMeniu) and the two windows it opens besides
' «Angajament nou»: «Clasificatii bugetare» and «Parteneri», one of each at a time. Both are modal windows of the
' main window («Parteneri» since slice 0093-06, «Clasificatii» since AV10-01).
' Slice 0097-02 -- «Angajament nou» moved into the folder «Adaugare angajamente...», next to
' «Creeaza angajament in FOREXE» (KbotForm.Browser.vb).
Partial Public Class KbotForm

    Private _clasificatiiForm As ClasificatiiForm
    Private _parteneriForm As ParteneriForm

    ' Slice 0095-02: set at the first collapse of navViews; from then on btnMeniu's column follows
    ' the bar's width (also through a DPI change). Before it the designer's width stands.
    Private _menuFollowsNav As Boolean

    ''' <summary>
    ''' The bar of views collapsed or expanded (slice 0095-02): the header's menu button takes the
    ''' same width, and a collapsed button shows only its icon.
    ''' </summary>
    Private Sub NavViews_CollapseStateChanged(state As KBotNavCollapseState) Handles navViews.CollapseStateChanged
        Try
            _menuFollowsNav = True
            ApplyMenuButtonText()
            SyncMenuButtonWidth()
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("MainForm.NavViews_CollapseStateChanged", ex)
        End Try
    End Sub

    Private Sub NavViews_SizeChanged(sender As Object, e As EventArgs) Handles navViews.SizeChanged
        Try
            If _menuFollowsNav Then SyncMenuButtonWidth()
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("MainForm.NavViews_SizeChanged", ex)
        End Try
    End Sub

    ' Column 0 of the header holds btnMeniu with its margins; the button's left edge already lines
    ' up with the bar's (cell border + left margin = pnlWork's left padding), so the column is the
    ' bar's width plus the two margins. The table takes LOGICAL pixels: device / its scale.
    Private Sub SyncMenuButtonWidth()
        If IsDisposed OrElse Not IsHandleCreated Then Return
        Dim scale As Single = tlyHeader.DpiScale
        If scale <= 0F Then Return
        Dim device As Integer = navViews.Width + btnMeniu.Margin.Horizontal
        tlyHeader.SetColumnWidth(0, device / scale)
    End Sub

    ' The menu button's caption: none while the bar is collapsed (only the icon fits; the tooltip
    ' still tells about the «(!)» mark), otherwise «Meniu» with or without the mark.
    Private Sub ApplyMenuButtonText()
        If navViews.CollapseState <> KBotNavCollapseState.Expanded Then
            btnMeniu.Text = String.Empty
        Else
            btnMeniu.Text = If(_menuMarked, MenuButtonMarkedText, MenuButtonText)
        End If
    End Sub

    Private Sub MenuNou_ItemClicked(sender As Object, e As KBotMenuItemClickedEventArgs) Handles menuNou.ItemClicked
        Try
            Select Case e.Key
                Case "angajament_nou"
                    DeschideAngajamentNou()
                Case "angajament_forexe"
                    ' Slice 0097-02: the empty «Angajament nou» form, in the «Browser FOREXE» view
                    ' (KbotForm.Browser.vb).
                    CreeazaAngajamentInForexe()
                Case "extrase"
                    ' Slice 0095-02: the «Extrase de cont» window (KbotForm.Extrase.vb).
                    OpenRegistered(MachetaExtrase, AddressOf DeschideExtrasele)
                Case "efactura"
                    ' Slice 00EF-05: the E-Factura token window (KbotForm.EFactura.vb).
                    OpenRegistered(MachetaEFacturaVanzare, AddressOf DeschideEFactura)
                Case "clasificatii"
                    OpenRegistered(MachetaClasificatii, AddressOf DeschideClasificatiile)
                Case "parteneri"
                    OpenRegistered(MachetaParteneri, AddressOf DeschidePartenerii)
                Case HelpCaptureMenuKey
                    ' Slice 0000-02: the help screenshot list (KbotForm.HelpCapture.vb).
                    DeschideCapturileAjutorului()
                Case TutorialDesignerMenuKey
                    ' Slice 000T-03: the tutorial designer (KbotForm.Tutorial.vb), capture mode only.
                    DeschideDesignerulDeTutoriale()
                Case MessageCatalogMenuKey
                    ' Slice 0112: the message catalog (KbotForm.MessageCatalog.vb), Debug build only.
                    OpenRegistered(MachetaMesaje, AddressOf DeschideCatalogulDeMesaje)
                Case "jurnal"
                    OpenRegistered(MachetaJurnal, AddressOf ShowLog)
                Case "setari"
                    OpenRegistered(MachetaSetari, AddressOf ShowSettings)
                Case UncorrelatedMenuKey
                    ' Slice 0088: every stored ERR operation no note covers yet.
                    OpenRegistered(MachetaCabNote, AddressOf OpenUncorrelatedFromMenu)
                Case SkippedMenuKey
                    ' Slice 0088-06: the operations the operator omitted; the only place to bring them back.
                    OpenRegistered(MachetaCabOmise, AddressOf OpenSkippedFromMenu)
                Case Else
                    Throw New ArgumentException($"Unknown menu key '{e.Key}'.", NameOf(e))
            End Select
        Catch ex As Exception
            ' UI boundary (menu handler): log and swallow; each branch already told the operator.
            GlobalErrorLog.Write("MainForm.MenuNou_ItemClicked", ex)
        End Try
    End Sub

    ' Slice CC00-01: where the names of the upper levels of the classification tree are read from (once, when a window first needs them).
    Private Sub ConfigureClasificatiiNames()
        Dim k_gate As New ReauthGate(Function(k_action) WithReauth(Of Object)(k_action))
        ClasificatiiNamesCache.Configure(
            Function() As Task(Of ClasificatiiCatalog)
                Dim k_api As INomenclatoareApi = TryCast(_apiClient, INomenclatoareApi)
                If k_api Is Nothing OrElse String.IsNullOrWhiteSpace(_session.DbName) Then Return Task.FromResult(Of ClasificatiiCatalog)(Nothing)
                Return k_gate.RunAsync(Function() k_api.GetClasificatiiAsync(CancellationToken.None))
            End Function)
    End Sub

    ' The API and the re-login net the two windows share. Nothing (and a message) when no unit is open.
    Private Function NomenclatoareContext(caption As String, ByRef api As INomenclatoareApi,
                                          ByRef gate As ReauthGate) As Boolean
        If String.IsNullOrWhiteSpace(_session.DbName) OrElse _session.An = 0 Then
            KBotMessage.Show(Me, "Nu există o unitate deschisă: autentificați-vă întâi.",
                             caption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return False
        End If
        api = TryCast(_apiClient, INomenclatoareApi)
        If api Is Nothing Then Throw New InvalidOperationException("The API client does not implement INomenclatoareApi.")
        gate = New ReauthGate(Function(action) WithReauth(Of Object)(action))
        Return True
    End Function

    ' Slice AV10-01: a modal window over the main window, like «Parteneri». UI boundary (async Sub): logs and tells the operator.
    Private Async Sub DeschideClasificatiile()
        Try
            If _clasificatiiForm IsNot Nothing AndAlso Not _clasificatiiForm.IsDisposed Then Return   ' modal: it is on screen already
            Dim api As INomenclatoareApi = Nothing
            Dim gate As ReauthGate = Nothing
            If Not NomenclatoareContext("Clasificații cheltuieli", api, gate) Then Return
            Dim k_angajament As String = String.Empty
            ' Slice AV01-11: the window has a «Buget» page and a «Venituri» page; the second needs the revenue API and the session (year + source).
            ' Slice AV25-01: the «Finantare.Org» button of the ribbon needs the account and the history (the API client has them).
            Using k_form As New ClasificatiiForm(api, TryCast(_apiClient, IClasificatiiVenituriApi), gate, _session,
                                                 YearSources(), _subunitati, TryCast(_apiClient, IFinantareApi), CreateRobotReport())
                _clasificatiiForm = k_form
                Try
                    Await ShowModalAsync(k_form, MachetaRef.Create(MachetaClasificatii)).ConfigureAwait(True)
                    k_angajament = k_form.AngajamentToOpen
                Finally
                    _clasificatiiForm = Nothing
                End Try
            End Using
            ' Slice AV25-08: «Deschide angajamentul» of the window selects it in the tree, as «Selecteaza in K-BOT» does.
            If k_angajament.Length > 0 Then Await SelecteazaInKbotAsync(k_angajament)
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DeschideClasificatiile", ex)
            KBotMessage.Show(Me, "Fereastra clasificațiilor nu a putut fi deschisă. Detalii în jurnalul de erori.",
                             "Clasificații cheltuieli", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0093-02: the two ANAF buttons of the ribbon's form group while the «Parteneri» window is on screen. <paramref name="k_synchronise"/> False =
    ''' «Selecteaza Parteneri Sincronizare Anaf» (the list shows everybody with a tick box), True = «Sincronizeaza ANAF» (the ticked ones are read from
    ''' ANAF). The work is the window's. UI boundary (async Sub): logs and tells the operator.
    ''' </summary>
    Friend Async Sub RunParteneriAnaf(k_synchronise As Boolean)
        Try
            If _parteneriForm Is Nothing OrElse _parteneriForm.IsDisposed Then Return
            If k_synchronise Then
                Await _parteneriForm.RunAnafSyncAsync().ConfigureAwait(True)
            Else
                Await _parteneriForm.StartAnafSelectionAsync().ConfigureAwait(True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.RunParteneriAnaf", ex)
            KBotMessage.Show(Me, "Sincronizarea partenerilor cu ANAF nu a putut fi dusă la capăt. Detalii în jurnalul de erori.",
                             "Sincronizare ANAF", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Slice 0093-06: a modal window over the main window; its buttons are in the ribbon while it is open (AvacontMain).
    ' UI boundary (async Sub): logs and tells the operator.
    Private Async Sub DeschidePartenerii()
        Try
            If _parteneriForm IsNot Nothing AndAlso Not _parteneriForm.IsDisposed Then Return   ' modal: it is on screen already
            Dim api As INomenclatoareApi = Nothing
            Dim gate As ReauthGate = Nothing
            If Not NomenclatoareContext("Parteneri", api, gate) Then Return
            Using k_form As New ParteneriForm(api, gate, _session.SectorSursa, TryCast(_apiClient, IConturiApi), _session)
                _parteneriForm = k_form   ' the Access / ANAF buttons of the ribbon work on it
                Try
                    Await ShowModalAsync(k_form, MachetaRef.Create(MachetaParteneri)).ConfigureAwait(True)
                Finally
                    _parteneriForm = Nothing
                End Try
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DeschidePartenerii", ex)
            KBotMessage.Show(Me, "Fereastra partenerilor nu a putut fi deschisă. Detalii în jurnalul de erori.",
                             "Parteneri", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── The robot's bar for a job the FOREXE controller does not run (slice AV25-02) ──────────────

    ' True while the loading bar above the ribbon was started by such a job (so only that job stops it).
    Private _robotBarOnRibbon As Boolean

    ''' <summary>
    ''' Slice AV25-02: the way a job with its own runner (the Finantare.Org robot) shows what it does. While the shell is on screen its footer
    ''' shows the text and the progress bar; with a page over the shell, the loading bar above the ribbon runs.
    ''' </summary>
    Friend Function CreateRobotReport() As RobotWorkReport
        Return New RobotWorkReport(AddressOf ShowRobotWork, AddressOf EndRobotWork, _forexeLogger)
    End Function

    ' Any thread. Event boundary (the job's callbacks): logs and swallows.
    Private Sub ShowRobotWork(k_text As String, k_percent As Integer)
        Try
            If IsDisposed OrElse Not IsHandleCreated Then Return
            If InvokeRequired Then
                BeginInvoke(Sub() ShowRobotWork(k_text, k_percent))
                Return
            End If
            ' Re-decided at every call: the operator may move between the shell and a page while the job runs.
            If Visible AndAlso forexeFooter.Visible Then
                forexeFooter.ShowExternal(k_text, k_percent)
                If _robotBarOnRibbon Then
                    busyBar.Running = False
                    _robotBarOnRibbon = False
                End If
            Else
                forexeFooter.EndExternal()
                If Not _robotBarOnRibbon Then
                    busyBar.Running = True
                    _robotBarOnRibbon = True
                End If
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.ShowRobotWork", ex)
        End Try
    End Sub

    Private Sub EndRobotWork()
        Try
            If IsDisposed OrElse Not IsHandleCreated Then Return
            If InvokeRequired Then
                BeginInvoke(Sub() EndRobotWork())
                Return
            End If
            forexeFooter.EndExternal()
            If _robotBarOnRibbon Then
                busyBar.Running = False
                _robotBarOnRibbon = False
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.EndRobotWork", ex)
        End Try
    End Sub

End Class
