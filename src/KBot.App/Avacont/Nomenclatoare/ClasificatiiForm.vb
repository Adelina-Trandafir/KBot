Option Strict On
Imports System.Globalization
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «Clasificatii» window (slice 0087-01; the vertical bar and the revenue page came with slice AV01-11): the shell. A vertical bar like the one of the main
''' window chooses the page, one at a time: «Buget» (the default; <see cref="ClasificatiiBugetView"/>, the classifications of expenses with their budget,
''' what this window was before) and «Venituri» (<see cref="ClasificatiiVenituriView"/>, the revenue classifications, read the first time the page is
''' shown). Before the other page takes over, and before the window closes, the page in front settles what it has pending (the question of unsaved
''' changes); Cancel keeps the operator where they are.
''' Slice AV10-01: a MODAL window of the main window (a popup). Its own title bar carries the subunit selector (slice 0113-07: «Sursa/Sector» is concealed, the subunit stands for it), which starts
''' on the subunit / source of the main window and changes this window only (<see cref="PopupPeriod"/>); the year is the one the window opened with.
''' </summary>
Public Class ClasificatiiForm
    Implements IViewRibbon, IKeepsMinimumWidth, IRibbonActionsView

    Private Const KeyBuget As String = "buget"
    Private Const KeyVenituri As String = "venituri"
    ' Slice AV25-01: the ribbon button that brings the budget of finantare.org and shows what differs from the classifications (both pages).
    Public Const KeyFinantare As String = "clasificatii_finantare"

    Private _period As PopupPeriod
    Private _picking As Boolean
    Private _session As SessionContext
    Private _api As INomenclatoareApi
    Private _gate As ReauthGate
    Private _venituriApi As IClasificatiiVenituriApi
    Private _an As Integer
    Private _activeKey As String = KeyBuget
    Private _venituriBound As Boolean
    Private _switching As Boolean
    Private _closeAfterCommit As Boolean
    Private _finantareApi As IFinantareApi
    Private _robotReport As RobotWorkReport
    Private _finantareRunning As Boolean

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _gate = ReauthGate.Direct
    End Sub

    ''' <param name="k_api">The expenses side («Buget» page).</param>
    ''' <param name="k_venituriApi">The revenue side («Venituri» page). Nothing = the page is not offered (the API client lacks it).</param>
    ''' <param name="k_session">The application's session: the working year (the year opened) and the subunit the window starts on.</param>
    ''' <param name="k_yearSources">The sources of the working year.</param>
    ''' <param name="k_subunits">Every subunit of the unit: the title bar of the window lists them.</param>
    ''' <param name="k_finantareApi">Slice AV25-01: the Finantare.Org account and history. Nothing = the «Finantare.Org» button is not offered.</param>
    Public Sub New(k_api As INomenclatoareApi, k_venituriApi As IClasificatiiVenituriApi, k_gate As ReauthGate, k_session As SessionContext,
                   k_yearSources As IEnumerable(Of String), k_subunits As IEnumerable(Of SubunitateInfo),
                   Optional k_finantareApi As IFinantareApi = Nothing, Optional k_robotReport As RobotWorkReport = Nothing)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_session)
        InitializeComponent()
        _gate = k_gate
        _period = New PopupPeriod(k_session, k_yearSources, k_subunits)
        _session = _period.Session   ' the pages follow the window's own source, not the application's
        _venituriApi = k_venituriApi
        _finantareApi = k_finantareApi
        _robotReport = k_robotReport
        _api = k_api
        _an = k_session.An
        _period.ShowOn(capBar)
        SetCaption()
    End Sub

    ' ── The subunit selector of the title bar (slice AV10-01; subunits instead of sources since 0113-07) ────

    ' UI boundary (event of the window's caption bar; also of the application's bar while the window is maximised): the page in front settles its
    ' pending changes first; on Cancel the selector stays where it is (it never moves by itself). A subunit moves the source to its own.
    Private Async Sub CapBar_SelectorChanged(sender As Object, e As CaptionSelectorChangedEventArgs) Handles capBar.SelectorChanged
        Try
            If _period Is Nothing OrElse _picking OrElse _switching OrElse
               Not String.Equals(e.Selector, KBotCaptionBar.SelectorSubunit, StringComparison.Ordinal) OrElse
               String.Equals(e.Key, _period.CurrentKey, StringComparison.Ordinal) Then Return
            _picking = True
            Try
                If Not Await ActivePage.CommitAsync().ConfigureAwait(True) Then Return
                If IsDisposed Then Return
                _period.PickSubunit(capBar, e.Key)
            Finally
                _picking = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.CapBar_SelectorChanged", ex)
        End Try
    End Sub

    ' The default page («Buget») loads its tree once the window is up.
    Private Sub ClasificatiiForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If _api Is Nothing Then Return
            viewBuget.Bind(_api, _gate, _an, _session)
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.ClasificatiiForm_Load", ex)
        End Try
    End Sub

    Private ReadOnly Property ActivePage As IClasificatiiPage
        Get
            Return If(_activeKey = KeyVenituri, CType(viewVenituri, IClasificatiiPage), CType(viewBuget, IClasificatiiPage))
        End Get
    End Property

    Private Sub SetCaption()
        capBar.Text = If(_activeKey = KeyVenituri,
                         $"K-BOT — Clasificații venituri {_an.ToString(CultureInfo.InvariantCulture)}",
                         $"K-BOT — Clasificații cheltuieli {_an.ToString(CultureInfo.InvariantCulture)}")
        Text = capBar.Text
    End Sub

    ' ── The vertical bar ────────────────────────────────────────────────────────

    ' UI boundary (event handler): the page in front settles its pending changes first; on Cancel the bar goes back to it.
    Private Async Sub NavClasificatii_SelectionChanged(k_key As String) Handles navClasificatii.SelectionChanged
        Try
            If _session Is Nothing OrElse _switching OrElse String.Equals(k_key, _activeKey, StringComparison.Ordinal) Then Return
            _switching = True
            Try
                If Not Await ActivePage.CommitAsync().ConfigureAwait(True) Then
                    navClasificatii.SelectedKey = _activeKey
                    Return
                End If
                If IsDisposed Then Return
                If String.Equals(k_key, KeyVenituri, StringComparison.Ordinal) AndAlso _venituriApi Is Nothing Then
                    navClasificatii.SelectedKey = _activeKey
                    KBotMessage.Show(Me, "Această instalare nu poate citi clasificațiile de venituri.",
                                     "Clasificații", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                ShowPage(k_key)
            Finally
                _switching = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.NavClasificatii_SelectionChanged", ex)
        End Try
    End Sub

    ' Brings one page in front. The revenue page reads its data the first time it is shown.
    Private Sub ShowPage(k_key As String)
        _activeKey = k_key
        Dim k_venituri As Boolean = String.Equals(k_key, KeyVenituri, StringComparison.Ordinal)
        If k_venituri AndAlso Not _venituriBound Then
            _venituriBound = True
            viewVenituri.Bind(_venituriApi, _gate, _session)
        End If
        viewBuget.Visible = Not k_venituri
        viewVenituri.Visible = k_venituri
        SetCaption()
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    ' ── Ribbon: the buttons of the «Buget» page (slice 0126-03) ─────────────────
    ' While the window is open, «Salveaza» and «Verifica bugetul» are buttons of the ribbon's view group, made in the
    ' designer of AvacontMain. «Venituri» has «Salveaza» (the same button) and «Sterge clasificatia»; the page in front answers for both.

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    ' UI boundary (event of the page): passes it on to the ribbon.
    Private Sub ViewBuget_RibbonStateChanged(sender As Object, e As EventArgs) Handles viewBuget.RibbonStateChanged
        Try
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.ViewBuget_RibbonStateChanged", ex)
        End Try
    End Sub

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Clasificații"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Dim k_page As IReadOnlyList(Of String) = If(_activeKey = KeyBuget, ClasificatiiBugetView.RibbonKeys, ClasificatiiVenituriView.RibbonKeys)
            Return k_page.Concat({KeyFinantare}).ToList()
        End Get
    End Property

    ''' <summary>The default commands are those of the page in front (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return If(_activeKey = KeyBuget, viewBuget.RibbonActions, viewVenituri.RibbonActions)
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If String.Equals(k_key, KeyFinantare, StringComparison.Ordinal) Then
            If _finantareApi Is Nothing OrElse _api Is Nothing Then Return ViewButtonState.Hidden
            Return If(_finantareRunning, ViewButtonState.Dimmed, ViewButtonState.Enabled)
        End If
        Return If(_activeKey = KeyBuget, viewBuget.RibbonButtonState(k_key), viewVenituri.RibbonButtonState(k_key))
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        If String.Equals(k_key, KeyFinantare, StringComparison.Ordinal) Then
            RunFinantare()
            Return
        End If
        If _activeKey = KeyBuget Then viewBuget.RunRibbonButton(k_key) Else viewVenituri.RunRibbonButton(k_key)
    End Sub

    ' Slice AV25-01: UI boundary (async Sub): the flow tells the operator what it must; the button stays dimmed while it works.
    Private Async Sub RunFinantare()
        Try
            If _finantareRunning OrElse _finantareApi Is Nothing OrElse _api Is Nothing Then Return
            _finantareRunning = True
            _progressOn = True
            UseWaitCursor = True
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
            Try
                ' The progress goes to the footer of the tree (page «Buget») and, through _robotReport, to the shell's bar.
                Dim k_report As New RobotWorkReport(AddressOf ShowRobotProgress, AddressOf EndRobotProgress, _robotReport?.Logger)
                ' The demo database uses another unit's finantare.org account: its fiscal code is not checked.
                Dim k_demo As Boolean = _session IsNot Nothing AndAlso String.Equals(_session.DbName, "000_DEMO", StringComparison.OrdinalIgnoreCase)
                Await FinantareClasificatiiFlow.RunAsync(Me, _api, _finantareApi, _gate, _an, k_report, k_demo).ConfigureAwait(True)
            Finally
                EndRobotProgress()
                _finantareRunning = False
                If Not IsDisposed Then
                    UseWaitCursor = False
                    RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
                End If
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.RunFinantare", ex)
        End Try
    End Sub

    ' ── The robot's progress (slice AV25-03) ────────────────────────────────────

    ' True from the start of the Finantare.Org work until it ends: a line that reaches the UI thread after the end is dropped, so the footer
    ' never keeps a progress text.
    Private _progressOn As Boolean

    ' Any thread (the robot talks from its own). The text goes to the footer of the tree and to the shell's bar. Event boundary: logs and swallows.
    Private Sub ShowRobotProgress(k_text As String, k_percent As Integer)
        Try
            _robotReport?.Show.Invoke(k_text, k_percent)
            If IsDisposed OrElse Not IsHandleCreated Then Return
            Dim k_line As String = If(k_percent >= 0, $"{k_text} ({k_percent}%)", k_text)
            If InvokeRequired Then
                BeginInvoke(Sub() ShowTreeProgress(k_line))
            Else
                ShowTreeProgress(k_line)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.ShowRobotProgress", ex)
        End Try
    End Sub

    Private Sub ShowTreeProgress(k_line As String)
        If _progressOn AndAlso Not IsDisposed Then viewBuget.ShowProgress(k_line)
    End Sub

    ' The work is over, with success or with an error: the footer gets its usual text back and the shell's bar is freed. Called on the UI thread
    ' (the flow ends there); safe to call twice.
    Private Sub EndRobotProgress()
        Try
            _progressOn = False
            _robotReport?.Finish.Invoke()
            If Not IsDisposed Then viewBuget.ShowProgress(Nothing)
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.EndRobotProgress", ex)
        End Try
    End Sub

    ' UI boundary (event of the page): passes it on to the ribbon.
    Private Sub ViewVenituri_RibbonStateChanged(sender As Object, e As EventArgs) Handles viewVenituri.RibbonStateChanged
        Try
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.ViewVenituri_RibbonStateChanged", ex)
        End Try
    End Sub

    ' ── Closing ─────────────────────────────────────────────────────────────────

    ' The save cannot be awaited inside FormClosing: the window cancels the closing, settles the page in front, and closes after it.
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            If _session IsNot Nothing AndAlso Not _closeAfterCommit AndAlso e.CloseReason = CloseReason.UserClosing AndAlso ActivePage.HasPending Then
                e.Cancel = True
                CommitThenClose()
            End If
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.OnFormClosing", ex)
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub CommitThenClose()
        Try
            If Await ActivePage.CommitAsync().ConfigureAwait(True) AndAlso Not IsDisposed Then
                _closeAfterCommit = True
                Close()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.CommitThenClose", ex)
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim k_p As ThemePalette = ThemeManager.Current.Palette
            ' The form background IS the 1px outline of the window (Padding(2)).
            BackColor = k_p.BorderColor
            For Each k_c As Control In {tlyMain, pnlWork, pnlHost}
                k_c.BackColor = ThemeManager.Current.PanelBack()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
