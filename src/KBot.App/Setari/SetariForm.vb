Option Strict On
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' The settings window (slice 0072): the same shape as the shell -- caption bar, a
''' <see cref="KBotNavList"/> on the left, one page at a time on the right, a status band
''' below. Pages, created lazily at first activation like the shell's views:
''' «Informatii» (operator, licence, updates, password; tab «Autentificare»), «Aplicatie» (switches, documents, the main tree, AVACONT, FOREXE; tab
''' «Finantare.Org»), «Unitate» (the unit as the issuer of the e-invoices: its data and its accounts, slice 0114-31; tab «Semnare DDF»),
''' «FOREXE» (tabs Starea / Browser / Internet / Avansat / Foldere), «Descarcari multiple» (only while the server allows it, slice 0100-02),
''' «Extrase», «Tema» and «Cai fisiere». Slice 0114-32: the pages «Autentificare», «Finantare.Org», «Semnare DDF» and «Pagina FOREXE» are
''' tabs of the pages above, and the page «Access» is gone.
'''
''' <para><b>A popup window (slice 0114-32).</b> A <see cref="KBotModalForm"/> of the main window, with the width of the other popup windows
''' («Operatii contabile»): opened by <c>KbotForm.DeschideSetari</c>, answered and gone, not a page of the work area. While it is
''' open the right end of the ribbon works: «Inchide» closes it, and the page on screen may have buttons there
''' (<see cref="ISetariRibbon"/>: «Preia de la ANAF» and «Salveaza» of the page «Unitate»).</para>
'''
''' <para><b>Every setting saves as it changes.</b> There is no «Salvează» for the window
''' as a whole; each page writes its own store the moment a value is confirmed, and says so
''' on the status band. «Inchide» just closes. The page «Unitate» is the exception: it saves with the ribbon button.</para>
''' </summary>
Public Class SetariForm
    Implements IViewRibbon, IRibbonActionsView

    Private ReadOnly _session As SessionContext
    Private ReadOnly _authApi As IAuthApi
    Private ReadOnly _updates As AppUpdateService
    Private ReadOnly _controller As ForexeController
    Private ReadOnly _apiOptions As ApiOptions
    Private ReadOnly _apiClient As IApiClient
    ' Slice 0097-13: the section "Tokenul meu" of the page "Autentificare".
    Private ReadOnly _certificateApi As ICertificateAuthApi
    ' Slice 0097-16: the re-login net of the main window, for the pages that talk to the server.
    Private _reauth As ReauthGate = ReauthGate.Direct

    ' Pages created lazily (key -> instance); one is visible.
    Private ReadOnly _views As New Dictionary(Of String, ISetariView)()
    Private _activeView As ISetariView
    ' The page the window opens on, asked for before it is shown (ShowPage); Nothing = «Informatii».
    Private _startKey As String

    Public Sub New(session As SessionContext, authApi As IAuthApi, updates As AppUpdateService,
                   controller As ForexeController, apiOptions As ApiOptions, apiClient As IApiClient,
                   certificateApi As ICertificateAuthApi)
        ArgumentNullException.ThrowIfNull(session)
        ArgumentNullException.ThrowIfNull(authApi)
        ArgumentNullException.ThrowIfNull(updates)
        ArgumentNullException.ThrowIfNull(controller)
        ArgumentNullException.ThrowIfNull(apiOptions)
        ArgumentNullException.ThrowIfNull(apiClient)
        InitializeComponent()
        _session = session
        _authApi = authApi
        _updates = updates
        _controller = controller
        _apiOptions = apiOptions
        _apiClient = apiClient
        _certificateApi = certificateApi
    End Sub

    ''' <summary>
    ''' Slice 0097-16: hands the window the shell's re-login net. Called before the window is shown: a page takes it when it is made.
    ''' </summary>
    Public Sub UseReauth(k_gate As ReauthGate)
        ArgumentNullException.ThrowIfNull(k_gate)
        _reauth = k_gate
    End Sub

    ''' <summary>
    ''' Selects a page by its nav key (a settings page named by a help topic, or the one the window opens on). Called before the window is
    ''' shown, it is the page the window opens on. Unknown key -> ArgumentException, from the nav list itself: a row added to the
    ''' menu and forgotten here must be seen, not swallowed.
    ''' </summary>
    Public Sub ShowPage(key As String)
        Try
            If String.IsNullOrWhiteSpace(key) Then Throw New ArgumentException("Cheia paginii lipsește.", NameOf(key))
            ' Not shown yet: the page is made when the window loads, as the first one.
            If Not IsHandleCreated Then
                _startKey = key
                Return
            End If
            navViews.SelectedKey = key
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.ShowPage", ex)
            Throw
        End Try
    End Sub

    Private Sub SetariForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Me.KeyPreview = True   ' Escape closes: there is no native X on a borderless window
            ' The first page. Assigning here (not in the designer) is what raises
            ' SelectionChanged and therefore creates it -- same reasoning as the shell.
            ' Slice 0114-32: the page asked for before the window was shown (ShowPage) comes first.
            ' Slice DIR1-04: unless a director does not have that page.
            Dim k_first As String = If(String.IsNullOrEmpty(_startKey), "info", _startKey)
            If EsteDirector Then
                For Each k_key As String In DirectorHiddenPageKeys
                    navViews.SetItemVisible(k_key, False)
                Next
                If DirectorHiddenPageKeys.Contains(k_first) OrElse AdvancedPageKeys.Contains(k_first) Then k_first = "info"
            End If
            navViews.SelectedKey = k_first
            AplicaOptiunileAvansate()
            AplicaSetarileServerului()
            AddHandler AppSettings.Changed, AddressOf AppSettings_Changed
            AddHandler ServerSettings.Changed, AddressOf ServerSettings_Changed
        Catch ex As Exception
            ' UI boundary (Load): log and swallow.
            GlobalErrorLog.Write("SetariForm.SetariForm_Load", ex)
        End Try
    End Sub

    ' AppSettings.Changed is static: the subscription must end with the window.
    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        RemoveHandler AppSettings.Changed, AddressOf AppSettings_Changed
        RemoveHandler ServerSettings.Changed, AddressOf ServerSettings_Changed
        MyBase.OnFormClosed(e)
    End Sub

    ' ---------------- advanced options ----------------

    ''' <summary>
    ''' The pages shown only with the advanced options switch ticked on the application page
    ''' (<see cref="AppSettings.AdvancedOptions"/>, operator, 24.09.2026). The fourth advanced
    ''' page, the documents tab, lives inside <see cref="SetariAplicatieView"/>.
    ''' </summary>
    ' Slice 0114-32: «Pagina FOREXE» is no longer a page of its own (it is under the tab «Browser» of «FOREXE», shown by the same switch there).
    Friend Shared ReadOnly AdvancedPageKeys As String() = {"tema", "foldere"}

    ' Slice DIR1-04: the pages a director does not have (DirectorMode: no FOREXE, no bank statements).
    Private Shared ReadOnly DirectorHiddenPageKeys As String() = {"forexe", "extrase"}

    Private ReadOnly Property EsteDirector As Boolean
        Get
            Return DirectorMode.IsActive(_session)
        End Get
    End Property

    ' The page the server's Setari.Multithread switches on and off (slice 0100-02).
    Private Const KeyMultithread As String = "multithread"

    Private Sub AppSettings_Changed(sender As Object, e As EventArgs)
        Try
            If IsDisposed OrElse Not IsHandleCreated Then Return
            If InvokeRequired Then
                BeginInvoke(New Action(AddressOf AplicaOptiunileAvansate))
            Else
                AplicaOptiunileAvansate()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.AppSettings_Changed", ex)
        End Try
    End Sub

    ' Shows / hides the advanced pages. A page hidden while it is on screen hands over to
    ' «Aplicatie», where the switch that hid it is.
    Private Sub AplicaOptiunileAvansate()
        ' Slice DIR1-04: a director never has the advanced pages, whatever the switch saved on this PC says.
        Dim shown As Boolean = AppSettings.Current.AdvancedOptions AndAlso Not EsteDirector
        For Each key As String In AdvancedPageKeys
            navViews.SetItemVisible(key, shown)
        Next
        If Not shown AndAlso AdvancedPageKeys.Contains(navViews.SelectedKey) Then
            navViews.SelectedKey = "aplicatie"
        End If
    End Sub

    ' ---------------- what the server decides (slice 0100-02) ----------------

    ' ServerSettings.Changed is static and may fire on any thread: same shape as AppSettings_Changed.
    Private Sub ServerSettings_Changed(sender As Object, e As EventArgs)
        Try
            If IsDisposed OrElse Not IsHandleCreated Then Return
            If InvokeRequired Then
                BeginInvoke(New Action(AddressOf AplicaSetarileServerului))
            Else
                AplicaSetarileServerului()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.ServerSettings_Changed", ex)
        End Try
    End Sub

    ' «Descarcari multiple» exists only while the server has Setari.Multithread on. The page is hidden
    ' while it is on screen -> hand over to «Aplicatie», the same rule as the advanced pages.
    Private Sub AplicaSetarileServerului()
        Dim shown As Boolean = ServerSettings.MultithreadAllowed
        navViews.SetItemVisible(KeyMultithread, shown)
        If Not shown AndAlso String.Equals(navViews.SelectedKey, KeyMultithread, StringComparison.Ordinal) Then
            navViews.SelectedKey = "aplicatie"
        End If
    End Sub

    ' Every page created so far gets a say: the theme page may hold unsaved scheme edits.
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            MyBase.OnFormClosing(e)
            If e.Cancel Then Return
            For Each view As ISetariView In _views.Values
                If Not view.CanClose() Then
                    e.Cancel = True
                    Return
                End If
            Next
        Catch ex As Exception
            ' UI boundary: a throw from closing would leave the window stuck.
            GlobalErrorLog.Write("SetariForm.OnFormClosing", ex)
        End Try
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        Try
            MyBase.OnKeyDown(e)
            If e.KeyCode = Keys.Escape Then Close()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.OnKeyDown", ex)
        End Try
    End Sub

    ' ---------------- pages ----------------

    Private Sub NavViews_SelectionChanged(key As String) Handles navViews.SelectionChanged
        Try
            ActivateView(key)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.NavViews_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub ActivateView(key As String)
        Try
            Dim view As ISetariView = Nothing
            If Not _views.TryGetValue(key, view) Then
                view = CreateView(key)
                Dim ctrl As Control = DirectCast(view, Control)
                ctrl.Dock = DockStyle.Fill
                ctrl.Visible = False
                viewHost.Controls.Add(ctrl)
                ThemeManager.Apply(ctrl)
                AddHandler view.StatusChanged, AddressOf View_StatusChanged
                AddHandler view.BusyChanged, AddressOf View_BusyChanged
                Dim k_ribbon As ISetariRibbon = TryCast(view, ISetariRibbon)
                If k_ribbon IsNot Nothing Then AddHandler k_ribbon.RibbonStateChanged, AddressOf View_RibbonStateChanged
                _views(key) = view
            End If

            Dim previous As ISetariView = _activeView
            _activeView = view
            DirectCast(view, Control).Visible = True
            If previous IsNot Nothing AndAlso Not ReferenceEquals(previous, view) Then
                DirectCast(previous, Control).Visible = False
            End If
            SetStatus(String.Empty)
            view.Activated()
            ' The buttons in the ribbon are those of the page now on screen (slice 0114-32).
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.ActivateView", ex)
            Throw
        End Try
    End Sub

    Private Function CreateView(key As String) As ISetariView
        Try
            Select Case key
                ' Slice 0114-32: «Autentificare» is a tab of «Informatii», «Finantare.Org» of «Aplicatie», «Semnare DDF» of «Unitate», «Pagina FOREXE» of «FOREXE»; «Access» is gone.
                Case "info" : Return New SetariInfoView(_session, _authApi, _updates, AddressOf InchideAplicatia, _apiOptions, _certificateApi, _reauth)
                Case "aplicatie" : Return New SetariAplicatieView(_apiClient, _reauth, EsteDirector, _session)
                Case "unitate" : Return New SetariUnitateView(_session, _apiClient, _reauth)   ' slice 0114-31
                Case "forexe" : Return New SetariForexeView(_controller) With {.ApiClient = _apiClient, .Reauth = _reauth}
                Case KeyMultithread : Return New SetariMultithreadView()
                Case "extrase" : Return New SetariExtraseView()
                Case "tema" : Return New SetariTemaView()
                Case "foldere" : Return New SetariFolder()
                Case Else
                    Throw New ArgumentException($"Pagină de setări necunoscută: '{key}'.", NameOf(key))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.CreateView", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' The update flow said the process must exit now (updater started, or a mandatory
    ''' update refused). The window closes and the application follows -- the same handover
    ''' the startup path does by returning from Main.
    ''' </summary>
    Private Sub InchideAplicatia()
        Try
            Close()
            Application.Exit()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.InchideAplicatia", ex)
        End Try
    End Sub

    ' ---------------- the ribbon (slice 0114-32) ----------------
    ' The window is a modal window of the main window: its buttons are in the right group of the ribbon while it is open. They belong to the
    ' page on screen (ISetariRibbon), which says how each one looks and does the work; a page with none shows none.

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    ' Every button a page of this window can have (the buttons themselves are made in the designer of AvacontMain).
    Private Shared ReadOnly AllRibbonKeys As IReadOnlyList(Of String) = New String() {SetariUnitateView.KeyAnaf}

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Dim k_page As ISetariRibbon = TryCast(_activeView, ISetariRibbon)
            Return If(k_page Is Nothing, "Setări", k_page.RibbonCaption)
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return AllRibbonKeys
        End Get
    End Property

    ''' <summary>The default commands are those of the page on screen (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return TryCast(_activeView, IRibbonActionsView)?.RibbonActions
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        Dim k_page As ISetariRibbon = TryCast(_activeView, ISetariRibbon)
        If k_page Is Nothing OrElse Not k_page.RibbonKeys.Contains(k_key) Then Return ViewButtonState.Hidden
        Return k_page.RibbonButtonState(k_key)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (ribbon click): the page logs and tells the operator; nothing is thrown.
    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            Dim k_page As ISetariRibbon = TryCast(_activeView, ISetariRibbon)
            If k_page Is Nothing OrElse Not k_page.RibbonKeys.Contains(k_key) Then Return
            k_page.RunRibbonButton(k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.RunRibbonButton", ex)
        End Try
    End Sub

    ' UI boundary (event of a page). Only the page in front owns the buttons.
    Private Sub View_RibbonStateChanged(sender As Object, e As EventArgs)
        Try
            If Not ReferenceEquals(sender, _activeView) Then Return
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.View_RibbonStateChanged", ex)
        End Try
    End Sub

    ' ---------------- status band ----------------

    Private Sub View_StatusChanged(text As String)
        Try
            SetStatus(text)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.View_StatusChanged", ex)
        End Try
    End Sub

    Private Sub View_BusyChanged(busy As Boolean)
        Try
            busyBar.Running = busy
            Me.UseWaitCursor = busy
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.View_BusyChanged", ex)
        End Try
    End Sub

    Private Sub SetStatus(text As String)
        lblStatus.Text = If(text, String.Empty)
    End Sub

    Private Sub BtnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    ' ---------------- theme ----------------

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim p As ThemePalette = ThemeManager.Current.Palette
            ' The form background IS the 1px outline of the window (Padding(1, 2, 1, 2)).
            BackColor = p.BorderColor
            lblStatus.ForeColor = p.TextDimColor
            ButtonStyles.ApplySecondary(btnClose, ThemeManager.Current)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.OnThemeChanged", ex)
        End Try
    End Sub

    ' The two cards (root and status) draw the same 1px top line the shell's cards draw.
    Private Sub PnlStatus_Paint(sender As Object, e As PaintEventArgs) Handles pnlStatus.Paint
        Try
            Using pen As New Pen(ThemeManager.Current.Palette.BorderColor)
                e.Graphics.DrawLine(pen, 0, 0, pnlStatus.Width, 0)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.PnlStatus_Paint", ex)
        End Try
    End Sub

End Class
