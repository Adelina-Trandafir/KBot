Option Strict On
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' The settings window (slice 0072): the same shape as the shell -- caption bar, a
''' <see cref="KBotNavList"/> on the left, one page at a time on the right, a status band
''' below. Six pages, created lazily at first activation like the shell's views:
''' «Informații» (operator, licence, updates, password), «Aplicație» (switches, documents,
''' folders), «FOREXE», «Descărcări multiple» (only while the server allows it, slice 0100-02), «Access» (only for
''' an Access client, slice 0104-02), «Temă», «Autentificare» and -- pinned at the bottom of the list --
''' «Jurnal», the log viewer (slice 0072-01; it used to be a window of its own).
'''
''' <para><b>Modeless, one instance.</b> Opened from the shell's options menu and owned by
''' it; a second request brings the open window to the front (see <see cref="ShowFor"/>),
''' the same rule as <c>ThemeOptionsForm</c> -- two windows editing the same file would
''' contradict each other.</para>
'''
''' <para><b>Every setting saves as it changes.</b> There is no «Salvează» for the window
''' as a whole; each page writes its own store the moment a value is confirmed, and says so
''' on the status band. «Închide» just closes.</para>
''' </summary>
Public Class SetariForm

    Private ReadOnly _session As SessionContext
    Private ReadOnly _authApi As IAuthApi
    Private ReadOnly _updates As AppUpdateService
    Private ReadOnly _controller As ForexeController
    Private ReadOnly _apiOptions As ApiOptions
    Private ReadOnly _apiClient As IApiClient
    ' Slice 0097-13: the section "Tokenul meu" of the page "Autentificare".
    Private ReadOnly _certificateApi As ICertificateAuthApi

    ' Pages created lazily (key -> instance); one is visible.
    Private ReadOnly _views As New Dictionary(Of String, ISetariView)()
    Private _activeView As ISetariView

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
    ''' Shows the window modeless, owned by <paramref name="host"/>; if one is already open
    ''' for that host it is brought to the front instead. Inside <c>AvacontMain</c> it is a page of the
    ''' work area; Nothing = the page already open there refused to close, so nothing was shown.
    ''' </summary>
    Public Shared Function ShowFor(host As Form, factory As Func(Of SetariForm), Optional k_ref As MachetaRef = Nothing) As SetariForm
        ArgumentNullException.ThrowIfNull(host)
        ArgumentNullException.ThrowIfNull(factory)
        Try
            ' Step 2: inside the main window the settings are a page of its work area, not an owned window.
            Dim k_main As AvacontMain = TryCast(TryCast(host, KbotForm)?.HostForm, AvacontMain)
            If k_main IsNot Nothing Then
                ' Slice 0113-01: open already -- on screen or put away behind another page -- it comes back to the front.
                Dim k_open As SetariForm = k_main.FindPage(Of SetariForm)()
                If k_open IsNot Nothing Then
                    k_main.ShowPage(k_open, k_ref)
                    Return k_open
                End If
                Dim k_page As SetariForm = factory()
                If Not k_main.ShowPage(k_page, k_ref) Then
                    k_page.Dispose()   ' another page refused to close: stay where we are
                    Return Nothing
                End If
                Return k_page
            End If
            For Each f As Form In host.OwnedForms
                Dim existing As SetariForm = TryCast(f, SetariForm)
                If existing IsNot Nothing Then
                    existing.BringToFront()
                    existing.Activate()
                    Return existing
                End If
            Next
            Dim window As SetariForm = factory()
            window.Show(host)
            Return window
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.ShowFor", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Brings a page to the front by its nav key ("jurnal" from the shell's «Jurnal activitate»
    ''' row). Unknown key -> ArgumentException, from the nav list itself: a row added to the
    ''' menu and forgotten here must be seen, not swallowed.
    ''' </summary>
    Public Sub ShowPage(key As String)
        Try
            If String.IsNullOrWhiteSpace(key) Then Throw New ArgumentException("Cheia paginii lipsește.", NameOf(key))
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
            navViews.SelectedKey = "info"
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
    Friend Shared ReadOnly AdvancedPageKeys As String() = {"pagina", "tema", "foldere"}

    ' The page the server's Setari.Multithread switches on and off (slice 0100-02).
    Private Const KeyMultithread As String = "multithread"

    ' The page only an Access client has (slice 0104-02): the unit's Setari.Access is 1 AND the Access component
    ' is in this installation (AccessFeature.Enabled).
    Private Const KeyAccess As String = "access"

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
        Dim shown As Boolean = AppSettings.Current.AdvancedOptions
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

        Dim accessShown As Boolean = AccessFeature.Enabled
        navViews.SetItemVisible(KeyAccess, accessShown)
        If Not accessShown AndAlso String.Equals(navViews.SelectedKey, KeyAccess, StringComparison.Ordinal) Then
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
        Catch ex As Exception
            GlobalErrorLog.Write("SetariForm.ActivateView", ex)
            Throw
        End Try
    End Sub

    Private Function CreateView(key As String) As ISetariView
        Try
            Select Case key
                Case "info" : Return New SetariInfoView(_session, _authApi, _updates, AddressOf InchideAplicatia)
                Case "aplicatie" : Return New SetariAplicatieView()
                Case "forexe" : Return New SetariForexeView(_controller) With {.ApiClient = _apiClient}
                Case KeyMultithread : Return New SetariMultithreadView()
                Case KeyAccess : Return New SetariAccessView(_session)
                Case "pagina" : Return New SetariPaginaView(_controller)
                Case "extrase" : Return New SetariExtraseView()
                Case "semnareddf" : Return New SetariSemnareDdfView(_apiClient)
                Case "tema" : Return New SetariTemaView()
                Case "autentificare" : Return New SetariAutentificareView(_apiOptions, _session, _certificateApi)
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
