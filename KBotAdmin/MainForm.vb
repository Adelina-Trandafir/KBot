Option Strict On
Imports System.Globalization

''' <summary>
''' The main window (slice ME01, ribbon since ME01-05). Top: the ribbon, which holds every page and the actions that open a window.
''' Left: ONE tree (no tick boxes; a search box always on top of it finds by code, by name and by account), chosen by the bar above it: the databases (one level under «&lt;TOATE BAZELE&gt;») and, under
''' each database, the accounts linked to it, or the users first and, under each user, the databases it is linked to.
''' Right: the pages. The chosen database is the context every
''' page works in; a page learns about a change through <see cref="IAdminView.SelectionChanged"/>.
''' </summary>
Public Class MainForm

    Private Const AllKey As String = "*ALL*"
    Private Const DbTagPrefix As String = "db|"
    Private Const AccountTagPrefix As String = "acc|"
    Private Const DailyBackupReason As String = "Backup zilnic automat"
    Private Const UserTagPrefix As String = "usr|"

    Private ReadOnly _client As AdminClient
    Private ReadOnly _context As AdminContext
    Private ReadOnly _views As New Dictionary(Of String, Control)(StringComparer.Ordinal)
    Private _activeKey As String = String.Empty
    Private _accounts As New List(Of AccountLink)()
    Private _loading As Boolean
    Private _byUser As Boolean          ' the tree shows the users first (root) and their databases (leaves)
    Private _ticks As Boolean           ' SLICE-ME23-01: the tree shows tick boxes on the databases (only while the page «Interogări pe baze» is open)
    Private ReadOnly _checkedDbs As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)   ' the databases ticked; kept while the tree is rebuilt or the page is left

    Public Sub New(k_client As AdminClient)
        InitializeComponent()
        Icon = AdminIcon.Value
        capBar.IconImage = AdminIcon.Small()
        treeDb.FooterRightIcon = AdminIcons.Get("sync")   ' embedded in KBotAdmin.vbproj, so it cannot be set in the designer
        notify.Icon = AdminIcon.Value
        notify.Visible = True
        _client = k_client
        _context = New AdminContext(k_client)
        AddHandler _context.StatusChanged, AddressOf OnStatusChanged
        AddHandler _context.BusyChanged, AddressOf OnBusyChanged
        AddHandler _context.RefreshRequested, AddressOf OnRefreshRequested
        AddHandler _context.SelectionRequested, AddressOf OnSelectionRequested
        ListenToServerWork()
        AddHandler viewDbBrowser.TreeSelectionChanged, AddressOf UpdateDumpButtons
        AddHandler viewMulti.CommandStateChanged, AddressOf UpdateQueryButtons
        AddHandler p_viewApplicationSql.CommandStateChanged, AddressOf UpdateQueryButtons

        _views("comenzi") = viewCommands
        _views("sincronizare") = viewSync
        _views("drepturi") = viewRights
        _views("loguri") = viewLogs
        _views("audit") = viewAudit
        _views("vizite") = viewVisits
        _views("server") = viewServer
        _views("copii") = viewBackups
        _views("cereri") = viewRequests
        _views("publicare") = viewPublish
        _views("unice") = viewOnce
        _views("sursa") = viewSource
        _views("triggere") = viewTriggers
        _views("proiecte") = viewProjectUnits
        _views("login") = viewLogin
        _views("vercon-reports") = viewVerconReports
        _views("vercon-sfp") = viewVerconSfp
        _views("mf-import") = viewMfImport
        _views("inventory-compare") = viewInventoryCompare
        _views("demo") = viewDemo
        _views("copii-locale") = viewLocalBackup
        _views("istoric-md") = viewMdHistory
        _views("scripturi") = viewScripts
        _views("noutati") = viewReleaseNotes
        _views("schema-graf") = viewSchemaGraph
        _views("schema-istoric") = viewSchemaHistory
        _views("tabele") = viewDbBrowser
        _views(KeyMulti) = viewMulti
        _views(p_keyApplicationSql) = p_viewApplicationSql
        For Each k_view As Control In _views.Values
            DirectCast(k_view, IAdminView).Attach(_context)
        Next
        ' The tick box of the view group of the ribbon (right side), shown only on the page «Tabele»: the log of the walk through tables, off at every start.
        Dim k_navLog As KBotRibbonField = ribbon.FindField(KeyNavLog)
        If k_navLog Is Nothing Then Throw New InvalidOperationException("Lipseste caseta '" & KeyNavLog & "' din ribbon.")
        AddHandler k_navLog.CheckedChanged, AddressOf NavLog_CheckedChanged
    End Sub

    Private Const KeyNavLog As String = "tabele_log"
    Private Const KeyMulti As String = "interogari-baze"
    Private Const p_keyApplicationSql As String = "interogari-aplicatii"
    Private Const KeyTabele As String = "tabele"

    ' ------------------------------------------------------------------
    ' The window closes into the tray; only the tray menu closes the program
    ' ------------------------------------------------------------------

    Private Const WM_ACTIVATE As Integer = &H6
    Private Const WM_ACTIVATEAPP As Integer = &H1C
    Private Const WM_NCACTIVATE As Integer = &H86

    Private _exiting As Boolean
    Private _tipShown As Boolean

    ''' <summary>Coming back to the program (taskbar, Alt+Tab) must show an open message box, not hide it behind this window.</summary>
    Protected Overrides Sub WndProc(ByRef m As Message)
        TrayLog.Trace(m)
        MyBase.WndProc(m)
        If m.Msg = SingleInstance.ShowMessage Then
            ' A second launch asked this (maybe tray-hidden) instance to come forward.
            BeginInvoke(New Action(AddressOf ShowFromTray))
            Return
        End If
        If (m.Msg = WM_ACTIVATEAPP OrElse m.Msg = WM_ACTIVATE OrElse m.Msg = WM_NCACTIVATE) AndAlso IsHandleCreated Then
            BeginInvoke(New Action(AddressOf ModalGuard.RaiseModal))
        End If
    End Sub

    ''' <summary>The window state the form had before it was minimized (the X button minimizes into the tray).</summary>
    Private _lastState As FormWindowState = FormWindowState.Normal

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If WindowState <> FormWindowState.Minimized Then _lastState = WindowState
    End Sub

    ''' <summary>
    ''' A real close (taskbar menu «Close», Alt+F4, the tray's «Închide», Windows shutting down): the program ends. The X button of the
    ''' caption bar never gets here, it minimizes into the tray (<see cref="CapBar_MinimizedToTray"/>).
    ''' </summary>
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        MyBase.OnFormClosing(e)
        Try
            If e.Cancel OrElse _exiting Then Return
            If e.CloseReason = CloseReason.UserClosing AndAlso busy.Running AndAlso
               Not UiRun.Confirm("O operație rulează încă pe server. Închid programul oricum?", "KBotAdmin") Then
                e.Cancel = True
                Return
            End If
            If e.CloseReason = CloseReason.UserClosing AndAlso Not viewVerconSfp.CanDiscard() Then
                e.Cancel = True
                Return
            End If
            notify.Visible = False
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.OnFormClosing", ex)
        End Try
    End Sub

    ''' <summary>The caption bar's X minimized the window: it leaves the screen and the taskbar and lives on in the tray.</summary>
    Private Sub CapBar_MinimizedToTray(k_sender As Object, e As EventArgs) Handles capBar.MinimizedToTray
        Try
            TrayLog.BeginClose(Me, "before hide")
            Dim k_area As Rectangle = Screen.FromControl(Me).Bounds
            Hide()
            TrayLog.Snapshot(Me, "after Hide")
            ShowInTaskbar = False
            TrayLog.Snapshot(Me, "after ShowInTaskbar=False")
            HideNativeWindow()
            TrayLog.Snapshot(Me, "after HideNativeWindow")
            ' The maximized window leaves its picture on the screen (it vanishes at the first click on it): ask the desktop to repaint that area.
            BeginInvoke(New Action(Sub() RepaintDesktop(k_area)))
            LogWindowsLaterAsync()
            If Not _tipShown Then
                _tipShown = True
                notify.ShowBalloonTip(2500, "KBotAdmin", "Rulează în zona de notificări. Clic pe iconiță pentru meniu.", ToolTipIcon.Info)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.CapBar_MinimizedToTray", ex)
        End Try
    End Sub

    Private Const DWMWA_TRANSITIONS_FORCEDISABLED As Integer = 3

    <Runtime.InteropServices.DllImport("dwmapi.dll")>
    Private Shared Function DwmSetWindowAttribute(k_handle As IntPtr, k_attribute As Integer, ByRef k_value As Integer, k_size As Integer) As Integer
    End Function

    ''' <summary>
    ''' No fade animation when the window is hidden into the tray: the animation's picture stayed on the screen after the FIRST close (the handle
    ''' is made again right after the hide, when the taskbar button goes). Done for every handle, as ShowInTaskbar makes a new one.
    ''' </summary>
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        Try
            Dim k_on As Integer = 1
            DwmSetWindowAttribute(Handle, DWMWA_TRANSITIONS_FORCEDISABLED, k_on, 4)
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.OnHandleCreated", ex)
        End Try
    End Sub

    Private Const SW_HIDE As Integer = 0

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function ShowWindow(k_handle As IntPtr, k_command As Integer) As Boolean
    End Function

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function IsWindowVisible(k_handle As IntPtr) As Boolean
    End Function

    ''' <summary>
    ''' Changing ShowInTaskbar makes a NEW window handle, and for this maximized window the new one is created VISIBLE although the form is hidden
    ''' (minimizare_tray.log: WinForms Visible=False, the system's IsWindowVisible=True): that was the picture left on the screen after the first
    ''' close; the second close hid it because the handle was not made again. Hides the new handle too.
    ''' </summary>
    Private Sub HideNativeWindow()
        If Visible OrElse Not IsHandleCreated Then Return
        If IsWindowVisible(Handle) Then ShowWindow(Handle, SW_HIDE)
    End Sub

    Private Const RDW_INVALIDATE As Integer = &H1
    Private Const RDW_ERASE As Integer = &H4
    Private Const RDW_ALLCHILDREN As Integer = &H80
    Private Const RDW_UPDATENOW As Integer = &H100

    <Runtime.InteropServices.StructLayout(Runtime.InteropServices.LayoutKind.Sequential)>
    Private Structure NativeRect
        Public Left As Integer
        Public Top As Integer
        Public Right As Integer
        Public Bottom As Integer
    End Structure

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function RedrawWindow(k_handle As IntPtr, ByRef k_rect As NativeRect, k_region As IntPtr, k_flags As Integer) As Boolean
    End Function

    ''' <summary>Repaints a screen area of the desktop and of every window under it (what a click on a stale picture does).</summary>
    Private Shared Sub RepaintDesktop(k_area As Rectangle)
        Try
            Dim k_rect As New NativeRect With {.Left = k_area.Left, .Top = k_area.Top, .Right = k_area.Right, .Bottom = k_area.Bottom}
            RedrawWindow(IntPtr.Zero, k_rect, IntPtr.Zero, RDW_INVALIDATE Or RDW_ERASE Or RDW_ALLCHILDREN Or RDW_UPDATENOW)
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.RepaintDesktop", ex)
        End Try
    End Sub

    ''' <summary>The windows of this program right after a close, 0.4 s and 2 s later (see <see cref="TrayLog"/>).</summary>
    Private Async Sub LogWindowsLaterAsync()
        Try
            TrayLog.SnapshotWindows("right after close")
            Await Task.Delay(400)
            TrayLog.Snapshot(Me, "0.4 s after close")
            TrayLog.SnapshotWindows("0.4 s after close")
            Await Task.Delay(1600)
            TrayLog.Snapshot(Me, "2 s after close")
            TrayLog.SnapshotWindows("2 s after close")
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.LogWindowsLaterAsync", ex)
        End Try
    End Sub

    Private Sub ShowFromTray()
        Try
            TrayLog.Write("----- ShowFromTray")
            ShowInTaskbar = True
            Show()
            If WindowState = FormWindowState.Minimized Then WindowState = _lastState
            Activate()
            BringToFront()
            TrayLog.Snapshot(Me, "after ShowFromTray")
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.ShowFromTray", ex)
        End Try
    End Sub

    Private Sub Notify_MouseUp(k_sender As Object, e As MouseEventArgs) Handles notify.MouseUp
        Try
            ' The icon's menu opens on a left click too (WinForms opens it on the right click only).
            If e.Button = MouseButtons.Left Then
                GetType(NotifyIcon).GetMethod("ShowContextMenu", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic).Invoke(notify, Nothing)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.Notify_MouseUp", ex)
        End Try
    End Sub

    Private Sub MnuShow_Click(k_sender As Object, e As EventArgs) Handles mnuShow.Click
        ShowFromTray()
    End Sub

    ''' <summary>The scripts page is about to start publish-admin.ps1 (which replaces this program): refuses while an operation is still running.</summary>
    Private Sub ViewScripts_CloseProgramQuery(ByRef k_allowed As Boolean) Handles viewScripts.CloseProgramQuery
        Try
            If busy.Running AndAlso Not UiRun.Confirm("O operație rulează încă pe server. Închid programul oricum?", "KBotAdmin") Then k_allowed = False
            If k_allowed AndAlso Not viewVerconSfp.CanDiscard() Then k_allowed = False
        Catch ex As Exception
            k_allowed = False
            GlobalErrorLog.Write("MainForm.ViewScripts_CloseProgramQuery", ex)
        End Try
    End Sub

    ''' <summary>The detached script was started: the program ends (like the tray menu's «Închide») so that the script can replace it.</summary>
    Private Sub ViewScripts_CloseProgramRequested() Handles viewScripts.CloseProgramRequested
        Try
            _exiting = True
            notify.Visible = False
            BeginInvoke(New Action(AddressOf Close))
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.ViewScripts_CloseProgramRequested", ex)
        End Try
    End Sub

    Private Sub MnuExit_Click(k_sender As Object, e As EventArgs) Handles mnuExit.Click
        Try
            If busy.Running AndAlso Not UiRun.Confirm("O operație rulează încă pe server. Închid programul oricum?", "KBotAdmin") Then Return
            If Not viewVerconSfp.CanDiscard() Then Return
            _exiting = True
            notify.Visible = False
            Close()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.MnuExit_Click", ex)
        End Try
    End Sub

    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            RemindSchoolCalendar()
            Await RefreshAllAsync()
            WarnCertificateExpiry()
            Await RemindLocalBackupAsync()
        Catch ex As Exception
            ' UI boundary (async void): shown to the operator, logged, never rethrown.
            GlobalErrorLog.Write("MainForm.OnShown", ex)
        End Try
    End Sub

    Private Sub RemindSchoolCalendar()
        Try
            Dim p_today As Date = Date.Today
            If p_today.Month <> 8 Then Return

            Dim p_settings As AdminSettings = _client.Settings
            If p_settings.p_LastSchoolCalendarReminder.GetValueOrDefault() = p_today Then Return

            Dim p_schoolYear As String = $"{p_today.Year}–{p_today.Year + 1}"
            KBotMessage.Show(Me, $"Este momentul să căutați calendarul pentru anul școlar {p_schoolYear}.",
                             "Calendar școlar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            p_settings.p_LastSchoolCalendarReminder = p_today
            AdminSettingsStore.Save(p_settings)
        Catch p_exception As Exception
            GlobalErrorLog.Write("MainForm.RemindSchoolCalendar", p_exception)
        End Try
    End Sub

    ''' <summary>At start-up (ME12-01): says so when the certificate kept for the CJ Prahova site ends within a month, or has ended.</summary>
    Private Sub WarnCertificateExpiry()
        Try
            Dim k_text As String = CertificateWatch.ExpiryWarning(_client.Settings.EffectiveLocalRoot(), Date.Today)
            If k_text.Length > 0 Then KBotMessage.Show(k_text, "Certificat CJ Prahova", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            ' UI boundary (start-up): already logged by the check; the program starts all the same.
            GlobalErrorLog.Write("MainForm.WarnCertificateExpiry", ex)
        End Try
    End Sub

    ''' <summary>
    ''' At start-up (ME02): when no local copy of the databases was made TODAY, says so and offers to make one now. The copies are never
    ''' made by themselves; this message is the only prompt. The check opens the store with the key kept on this PC, if there is one.
    ''' </summary>
    Private Async Function RemindLocalBackupAsync() As Task
        Try
            ' A dump made by today's sync is already a backup of the day: no message.
            If Await SyncBackupMadeTodayAsync() Then Return
            Dim k_settings As AdminSettings = _client.Settings
            Dim k_text As String
            Dim k_canRun As Boolean = True
            If String.IsNullOrWhiteSpace(k_settings.BackupRoot) OrElse Not BackupStore.Exists(k_settings.BackupRoot) Then
                k_text = "Nu există încă nicio copie locală a bazelor de pe server. O faceți acum?"
            Else
                Dim k_store As BackupStore = _context.LocalStore
                If k_store Is Nothing Then
                    Dim k_keys As BackupKeys = BackupKeyring.TryLoad(BackupStore.ReadStoreId(k_settings.BackupRoot))
                    If k_keys IsNot Nothing Then
                        Try
                            k_store = BackupStore.OpenWithKeys(k_settings.BackupRoot, k_keys)
                        Catch ex As BackupException
                            GlobalErrorLog.Write("MainForm.RemindLocalBackupAsync", ex)
                        End Try
                    End If
                End If
                If k_store Is Nothing Then
                    k_text = "Nu pot verifica dacă s-a făcut azi o copie locală (cheia nu e păstrată pe acest calculator). Deschid pagina «Copii locale», ca să scrieți parola?"
                    k_canRun = False
                Else
                    _context.LocalStore = k_store
                    Dim k_madeToday As Boolean = Await Task.Run(Function() k_store.ListSnapshots().Items.Any(Function(k_m) k_m.FinishedAt.Date = DateTime.Today))
                    If k_madeToday Then Return
                    k_text = "Azi nu s-a făcut încă nicio copie locală a bazelor de pe server. O faceți acum?"
                End If
            End If
            If Not UiRun.Confirm(k_text, "Copie locală") Then Return
            Await ShowViewAsync("copii-locale")
            If k_canRun Then Await viewLocalBackup.RunNowAsync(DailyBackupReason)
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.RemindLocalBackupAsync", ex)
        End Try
    End Function

    ''' <summary>
    ''' True when the server already holds a dump made TODAY by a schema sync: a «copie» file modified today with no reason in the
    ''' journal (the dumps made by hand in «Copii» always carry one). A failed check is logged and counts as «none», so the reminder still shows.
    ''' </summary>
    Private Async Function SyncBackupMadeTodayAsync() As Task(Of Boolean)
        Try
            Dim k_result As BackupsResult = Await _context.Client.CallAsync(Of BackupsResult)("backups", "--db", "ALL")
            For Each k_file As BackupFile In k_result.Files
                If Not String.Equals(k_file.Kind, "copie", StringComparison.Ordinal) OrElse Not String.IsNullOrWhiteSpace(k_file.Reason) Then Continue For
                Dim k_modified As DateTime
                If DateTime.TryParse(k_file.Modified, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal Or DateTimeStyles.AdjustToUniversal, k_modified) AndAlso
                   k_modified.ToLocalTime().Date = DateTime.Today Then Return True
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.SyncBackupMadeTodayAsync", ex)
        End Try
        Return False
    End Function

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            ' The form background IS the 1px outline of the window (Padding(1, 2, 1, 2)).
            BackColor = ThemeManager.Current.Palette.BorderColor
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.OnThemeChanged", ex)
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' Status and busy
    ' ------------------------------------------------------------------

    Private Sub OnStatusChanged(k_text As String)
        lblStatus.Text = k_text
    End Sub

    Private Sub OnBusyChanged(k_busy As Boolean)
        busy.Running = k_busy
    End Sub

    ''' <summary>Slice ME09-03: the page «Tabele» moved to another database (a link, or the way back): the tree shows it chosen. The page does its own reading; nothing is notified.</summary>
    Private Sub OnSelectionRequested(k_db As String)
        Try
            Dim k_tag As String = If(k_db.Length = 0, AllKey, DbTagPrefix & k_db)
            Dim k_node As AdvancedTreeControl.TreeItem = FindByTag(treeDb.Items, k_tag)
            If k_node Is Nothing Then Return
            Dim k_was As Boolean = _loading
            _loading = True   ' the selection is a result here, not a click: TakeSelection must not run
            Try
                treeDb.SelectAndReveal(k_node)
            Finally
                _loading = k_was
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.OnSelectionRequested", ex)
        End Try
    End Sub

    Private Shared Function FindByTag(k_items As IEnumerable(Of AdvancedTreeControl.TreeItem), k_tag As String) As AdvancedTreeControl.TreeItem
        For Each k_item As AdvancedTreeControl.TreeItem In k_items
            If String.Equals(Convert.ToString(k_item.Tag, CultureInfo.InvariantCulture), k_tag, StringComparison.Ordinal) Then Return k_item
            Dim k_found As AdvancedTreeControl.TreeItem = FindByTag(k_item.Children, k_tag)
            If k_found IsNot Nothing Then Return k_found
        Next
        Return Nothing
    End Function

    Private Async Sub OnRefreshRequested()
        Try
            Await RefreshAllAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.OnRefreshRequested", ex)
        End Try
    End Sub

    Private Sub TreeDb_FooterRightIconClicked(e As MouseEventArgs) Handles treeDb.FooterRightIconClicked
        OnRefreshRequested()   ' already wrapped: logs and swallows
    End Sub

    ' ------------------------------------------------------------------
    ' The two trees
    ' ------------------------------------------------------------------

    ''' <summary>Reloads the databases and the accounts of the chosen database.</summary>
    Private Async Function RefreshAllAsync() As Task
        If _loading Then Return
        _loading = True
        Try
            Await UiRun.Guard("MainForm.RefreshAllAsync", _context,
                Async Function()
                    _context.Say("Se citesc bazele de date...")
                    Dim k_dbs As DatabasesResult = Await _client.CallAsync(Of DatabasesResult)("databases", "--no-stats")   ' ME02-10: never the sizes (see DescribeDb)
                    k_dbs.Databases.RemoveAll(Function(k_d) Not k_d.Exists) ' a database that is not on the server appears nowhere
                    _context.Databases = k_dbs.Databases
                    Dim k_acc As AccountsResult = Await _client.CallAsync(Of AccountsResult)("accounts")
                    _accounts = k_acc.Accounts
                    BuildDbTree()
                    ShowPendingRequests(Math.Max(0, k_dbs.PendingRequests))
                    capBar.Text = "KBotAdmin - " & k_dbs.Databases.Count.ToString(CultureInfo.InvariantCulture) & " baze"
                    _context.Say("Gata. Server: " & k_dbs.ServerTime.Replace("T", " "))
                End Function)
        Finally
            _loading = False
        End Try
    End Function

    Private Sub BuildDbTree()
        Dim k_open As HashSet(Of String) = OpenBranches()
        treeDb.Clear()
        treeDb.RootExpander = _byUser   ' the single root of the database view stays open; the users are roots that must open
        Dim k_select As AdvancedTreeControl.TreeItem = If(_byUser, BuildUserBranches(k_open), BuildDatabaseBranches(k_open))
        If Not _byUser AndAlso k_select.Level < 2 Then _context.SelectedAccount = String.Empty   ' the chosen account is gone (or none was chosen)
        If k_select IsNot Nothing Then treeDb.SelectAndReveal(k_select)
        treeDb.RerunSearch()   ' the rows are new: a search typed before the reload filters them again
        ApplyTicks()
        PublishChecked()
    End Sub

    ''' <summary>Root «all databases», a branch per database, the accounts of each database as its leaves.</summary>
    Private Function BuildDatabaseBranches(k_open As HashSet(Of String)) As AdvancedTreeControl.TreeItem
        Dim k_root As AdvancedTreeControl.TreeItem = treeDb.AddItem(AllKey, "<b>" & AdminContext.AllDatabasesCaption & "</b>",
                                                                  Nothing, Nothing, Nothing, Nothing, AllKey, True)
        Dim k_select As AdvancedTreeControl.TreeItem = k_root
        For Each k_db As DatabaseInfo In _context.Databases
            Dim k_right As String = k_db.Name
            If k_db.SyncPending > 0 Then k_right = "schemă: " & k_db.SyncPending.ToString(CultureInfo.InvariantCulture) & "  " & k_right
            Dim k_item As AdvancedTreeControl.TreeItem = treeDb.AddItem(DbKey(k_db.Db), k_db.Db & "~~~" & k_right, k_root,
                                                                      Nothing, Nothing, Nothing, DbTagPrefix & k_db.Db)
            DescribeNode(k_item, k_db)
            Dim k_isChosen As Boolean = String.Equals(k_db.Db, _context.SelectedDb, StringComparison.OrdinalIgnoreCase)
            If k_isChosen Then k_select = k_item
            Dim k_dbName As String = k_db.Db
            ' The accounts of this database are its leaves. The same account shows under every database it is linked to.
            For Each k_link As AccountLink In _accounts.Where(Function(k_a) String.Equals(k_a.Dc, k_dbName, StringComparison.OrdinalIgnoreCase)).
                                                       OrderBy(Function(k_a) k_a.Un, StringComparer.OrdinalIgnoreCase)
                Dim k_extra As String = If(k_link.Roles.Count > 0, "  +" & k_link.Roles.Count.ToString(CultureInfo.InvariantCulture), String.Empty)
                Dim k_leaf As AdvancedTreeControl.TreeItem = treeDb.AddItem(AccountKey(k_db.Db, k_link.Un), k_link.Un & "~~~" & k_link.Rol & k_extra, k_item,
                                                                          Nothing, Nothing, Nothing, AccountTagPrefix & k_db.Db & "|" & k_link.Un)
                If k_isChosen AndAlso _context.SelectedAccount <> String.Empty AndAlso
                   String.Equals(k_link.Un, _context.SelectedAccount, StringComparison.OrdinalIgnoreCase) Then k_select = k_leaf
            Next
            k_item.Expanded = k_isChosen OrElse k_open.Contains(DbTagPrefix & k_db.Db)
        Next
        Return k_select
    End Function

    ''' <summary>A root per user, the databases it is linked to as its leaves (only databases that exist on the server). Nothing, when nothing in the tree matches the choice.</summary>
    Private Function BuildUserBranches(k_open As HashSet(Of String)) As AdvancedTreeControl.TreeItem
        Dim k_known As New Dictionary(Of String, DatabaseInfo)(StringComparer.OrdinalIgnoreCase)
        For Each k_db As DatabaseInfo In _context.Databases
            k_known(k_db.Db) = k_db
        Next
        Dim k_select As AdvancedTreeControl.TreeItem = Nothing
        Dim k_users As IEnumerable(Of IGrouping(Of String, AccountLink)) = _accounts.Where(Function(k_a) k_known.ContainsKey(k_a.Dc)).
            GroupBy(Function(k_a) k_a.Un, StringComparer.OrdinalIgnoreCase).OrderBy(Function(k_g) k_g.Key, StringComparer.OrdinalIgnoreCase)
        For Each k_group As IGrouping(Of String, AccountLink) In k_users
            Dim k_links As List(Of AccountLink) = k_group.OrderBy(Function(k_a) k_a.Dc, StringComparer.OrdinalIgnoreCase).ToList()
            Dim k_user As AdvancedTreeControl.TreeItem = treeDb.AddItem(UserTagPrefix & k_group.Key, k_group.Key & "~~~" & k_links.Count.ToString(CultureInfo.InvariantCulture) & " baze",
                                                                      Nothing, Nothing, Nothing, Nothing, UserTagPrefix & k_group.Key,
                                                                      k_open.Contains(UserTagPrefix & k_group.Key))
            Dim k_isChosenUser As Boolean = _context.SelectedAccount <> String.Empty AndAlso
                                            String.Equals(k_group.Key, _context.SelectedAccount, StringComparison.OrdinalIgnoreCase)
            If k_isChosenUser AndAlso _context.SelectedDb = String.Empty Then k_select = k_user
            For Each k_link As AccountLink In k_links
                Dim k_extra As String = If(k_link.Roles.Count > 0, "  +" & k_link.Roles.Count.ToString(CultureInfo.InvariantCulture), String.Empty)
                Dim k_leaf As AdvancedTreeControl.TreeItem = treeDb.AddItem(AccountKey(k_link.Dc, k_link.Un), k_link.Dc & "~~~" & k_link.Rol & k_extra, k_user,
                                                                          Nothing, Nothing, Nothing, AccountTagPrefix & k_link.Dc & "|" & k_link.Un)
                k_leaf.SearchExtra = k_known(k_link.Dc).Name   ' the user view finds a database by its name too (the code is in the caption)
                DescribeNode(k_leaf, k_known(k_link.Dc))
                If k_isChosenUser AndAlso String.Equals(k_link.Dc, _context.SelectedDb, StringComparison.OrdinalIgnoreCase) Then k_select = k_leaf
            Next
        Next
        If k_select Is Nothing AndAlso _context.SelectedAccount <> String.Empty Then _context.SelectedAccount = String.Empty   ' that user is gone
        Return k_select
    End Function

    ''' <summary>The tooltip and the colour of a database row (red: errors, amber: warnings or schema waiting).</summary>
    Private Shared Sub DescribeNode(k_node As AdvancedTreeControl.TreeItem, k_db As DatabaseInfo)
        Dim k_pal As ThemePalette = ThemeManager.Current.Palette
        k_node.Tooltip = DescribeDb(k_db)
        If k_db.Err24 > 0 OrElse k_db.SyncErrors > 0 Then
            k_node.NodeForeColor = k_pal.ErrorColor
        ElseIf k_db.Warn24 > 0 OrElse k_db.SyncPending > 0 Then
            k_node.NodeForeColor = k_pal.WarningColor
        End If
    End Sub

    Private Shared Function DbKey(k_db As String) As String
        Return DbTagPrefix & k_db
    End Function

    Private Shared Function AccountKey(k_db As String, k_un As String) As String
        Return AccountTagPrefix & k_db & "|" & k_un
    End Function

    Private Shared Iterator Function AllNodes(k_nodes As IEnumerable(Of AdvancedTreeControl.TreeItem)) As IEnumerable(Of AdvancedTreeControl.TreeItem)
        For Each k_node As AdvancedTreeControl.TreeItem In k_nodes
            Yield k_node
            For Each k_child As AdvancedTreeControl.TreeItem In AllNodes(k_node.Children)
                Yield k_child
            Next
        Next
    End Function

    ''' <summary>The tags of the branches that are open now, so a reload of the tree does not fold them.</summary>
    Private Function OpenBranches() As HashSet(Of String)
        Dim k_open As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each k_node As AdvancedTreeControl.TreeItem In AllNodes(treeDb.Items)
            If k_node.Expanded AndAlso k_node.Children.Count > 0 Then k_open.Add(Convert.ToString(k_node.Tag, CultureInfo.InvariantCulture))
        Next
        Return k_open
    End Function

    Private Sub NavMode_SelectionChanged(k_key As String) Handles navMode.SelectionChanged
        Try
            Dim k_byUser As Boolean = String.Equals(k_key, "utilizatori", StringComparison.Ordinal)
            If k_byUser = _byUser Then Return
            _byUser = k_byUser
            If _context Is Nothing OrElse _loading Then Return   ' the bar raises this once while the window is being built
            BuildDbTree()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.NavMode_SelectionChanged", ex)
        End Try
    End Sub

    Private Shared Function DescribeDb(k_db As DatabaseInfo) As String
        Dim k_text As New System.Text.StringBuilder()
        k_text.Append(k_db.Db).Append(" - ").AppendLine(k_db.Name)
        k_text.Append("Conturi: ").Append(k_db.Accounts)
        If k_db.Tables = 0 AndAlso k_db.Mb = 0 AndAlso String.IsNullOrEmpty(k_db.LastWrite) Then
            ' ME02-10: the list is read without sizes and error counts (reading them loaded the server), so there is nothing to show about them.
            k_text.AppendLine()
        Else
            k_text.Append(",  tabele: ").Append(k_db.Tables).Append(",  ")
            k_text.Append(k_db.Mb.ToString("0.#", CultureInfo.InvariantCulture)).AppendLine(" MB")
            k_text.Append("Ultima scriere: ").AppendLine(If(String.IsNullOrEmpty(k_db.LastWrite), "-", k_db.LastWrite.Replace("T", " ")))
            k_text.Append("Erori 24 h: ").Append(k_db.Err24).Append(",  avertismente: ").Append(k_db.Warn24).AppendLine()
        End If
        k_text.Append("Schemă în așteptare: ").Append(k_db.SyncPending)
        If k_db.SyncDestructive > 0 Then k_text.Append(" (").Append(k_db.SyncDestructive).Append(" distructive)")
        If k_db.SyncErrors > 0 Then k_text.Append(", ").Append(k_db.SyncErrors).Append(" cu eroare")
        If Not k_db.InCai Then k_text.AppendLine().Append("Atenție: baza nu e în registrul CAI.")
        Return k_text.ToString()
    End Function

    Private Sub TreeDb_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles treeDb.NodeMouseUp
        TakeSelection(k_node)
    End Sub

    Private Sub TreeDb_KeyUp(k_sender As Object, e As KeyEventArgs) Handles treeDb.KeyUp
        TakeSelection(treeDb.SelectedNode)
    End Sub

    ''' <summary>A click on the root, on a database or on an account under a database. An account also chooses its database.</summary>
    Private Sub TakeSelection(k_node As AdvancedTreeControl.TreeItem)
        Try
            If k_node Is Nothing OrElse _loading Then Return
            Dim k_tag As String = Convert.ToString(k_node.Tag, CultureInfo.InvariantCulture)
            Dim k_db As String
            Dim k_account As String = String.Empty
            If k_tag = AllKey Then
                k_db = String.Empty
            ElseIf k_tag.StartsWith(AccountTagPrefix, StringComparison.Ordinal) Then
                Dim k_parts As String() = k_tag.Substring(AccountTagPrefix.Length).Split({"|"c}, 2)
                If k_parts.Length < 2 Then Return
                k_db = k_parts(0)
                k_account = k_parts(1)
            ElseIf k_tag.StartsWith(DbTagPrefix, StringComparison.Ordinal) Then
                k_db = k_tag.Substring(DbTagPrefix.Length)
            ElseIf k_tag.StartsWith(UserTagPrefix, StringComparison.Ordinal) Then
                k_db = String.Empty   ' a user is not in one database: every database is the context
                k_account = k_tag.Substring(UserTagPrefix.Length)
            Else
                Return
            End If
            Dim k_dbChanged As Boolean = Not String.Equals(k_db, _context.SelectedDb, StringComparison.OrdinalIgnoreCase)
            Dim k_accountChanged As Boolean = Not String.Equals(k_account, _context.SelectedAccount, StringComparison.OrdinalIgnoreCase)
            If Not k_dbChanged AndAlso Not k_accountChanged Then Return
            _context.SelectedDb = k_db
            _context.SelectedAccount = k_account
            If k_account <> String.Empty Then
                _context.Say("Cont ales: " & k_account & " în " & k_db)
            Else
                _context.Say("Baza aleasă: " & If(k_db = String.Empty, AdminContext.AllDatabasesCaption, k_db))
            End If
            If k_dbChanged Then
                NotifyActiveView()
            ElseIf _activeKey = "drepturi" Then
                viewRights.SelectionChanged()   ' only the account changed: the rights page just moves to its row
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.TakeSelection", ex)
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' The pages
    ' ------------------------------------------------------------------

    ''' <summary>A ribbon button: a page to open, or an action of the rights page (which opens that page first).</summary>
    Private Async Sub Ribbon_ItemClicked(k_sender As Object, e As KBotRibbonItemClickedEventArgs) Handles ribbon.ItemClicked
        Try
            Select Case e.Key
                Case "rights_ad"
                    Await ShowRightsActionAsync(AddressOf viewRights.OpenAdechitAsync)
                Case "rights_vr"
                    Await ShowRightsActionAsync(AddressOf viewRights.OpenVerconAsync)
                Case "acct_add"
                    Await ShowRightsActionAsync(AddressOf viewRights.AddAccountAsync)
                Case "acct_grant"
                    Await ShowRightsActionAsync(AddressOf viewRights.GrantDatabaseAsync)
                Case "acct_role"
                    Await ShowRightsActionAsync(AddressOf viewRights.ChangeRoleAsync)
                Case KeyDumpTableSchema, KeyDumpTableData, KeyDumpDbSchema, KeyDumpDbData, KeyDumpSourceSchema
                    Await SaveDumpAsync(e.Key)
                Case KeySqlRun, KeySqlCheck, KeySqlExplain, KeySqlAnalyze, KeyPyOpen, KeyPyDefinition, KeyPyDiff, KeyPyClose
                    RunQueryCommand(e.Key)
                Case KeyMulti
                    Await ShowViewAsync(_queryPageKey)   ' SLICE-ME23-13: the page SQL or PYTHON used last
                Case "publish_admin"
                    viewScripts.RunPublishAdmin()
                Case ExternalApps.KeyIconManager, ExternalApps.KeyXfaExtractor
                    LaunchExternalApp(e.Key)
                Case Else
                    Await ShowViewAsync(e.Key)
            End Select
        Catch ex As Exception
            ' UI boundary (async void): the page reports its own problems; this is the last wall.
            GlobalErrorLog.Write("MainForm.Ribbon_ItemClicked", ex)
        End Try
    End Sub

    ''' <summary>A button of the tab «Aplicatii» (SLICE-ME25-01): starts the program; no page opens.</summary>
    Private Sub LaunchExternalApp(k_key As String)
        Try
            ExternalApps.Launch(k_key)
        Catch ex As Exception
            ' UI boundary: Launch already logged it; the operator is told what did not start.
            KBotMessage.Show("Programul nu a putut porni: " & ex.Message, "Aplicații", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>The rights page is the one that knows the chosen row: open it if it is not open, then run the action.</summary>
    Private Async Function ShowRightsActionAsync(k_action As Func(Of Task)) As Task
        If _activeKey <> "drepturi" Then Await ShowViewAsync("drepturi")
        Await k_action()
    End Function

    ''' <summary>Shows the page with this key (hides the others), opens the ribbon tab that holds its button, and lets the page load.</summary>
    Private Async Function ShowViewAsync(k_key As String) As Task
        If Not _views.ContainsKey(k_key) Then Throw New ArgumentException("Pagina necunoscuta: " & k_key, NameOf(k_key))
        _activeKey = k_key
        SetTicks(String.Equals(k_key, KeyMulti, StringComparison.Ordinal))
        For Each k_pair As KeyValuePair(Of String, Control) In _views
            k_pair.Value.Visible = String.Equals(k_pair.Key, k_key, StringComparison.Ordinal)
        Next
        _views(k_key).BringToFront()
        ShowQueryBar(k_key)
        ButtonFit.Apply(_views(k_key))
        SelectRibbonTabOf(If(String.Equals(k_key, p_keyApplicationSql, StringComparison.Ordinal), KeyMulti, k_key))
        UpdateViewGroup()
        Await DirectCast(_views(k_key), IAdminView).ActivatedAsync()
    End Function

    ''' <summary>
    ''' The ribbon's view groups (right side): what the page on screen offers. Only the page «Tabele» has something: the group «Tabele» (saving the chosen
    ''' table, the tick box «Jurnal navigare») and, since SLICE-ME24-01, the groups «Baza de date» and «Avacont_Sursa»; on every other page none is shown.
    ''' </summary>
    Private Sub UpdateViewGroup()
        Dim k_field As KBotRibbonField = ribbon.FindField(KeyNavLog)
        Dim k_show As Boolean = String.Equals(_activeKey, KeyTabele, StringComparison.Ordinal)
        If k_field IsNot Nothing Then k_field.Visible = k_show
        ribbon.RightGroup.Text = If(k_show, "Tabele", String.Empty)
        UpdateDumpButtons()
        UpdateQueryButtons()
    End Sub

    ''' <summary>The tick box «Jurnal navigare»: switches the log of the walk through tables on or off (off at every start).</summary>
    Private Sub NavLog_CheckedChanged(k_sender As Object, e As EventArgs)
        Try
            Dim k_on As Boolean = ribbon.FindField(KeyNavLog).Checked
            TableNavLog.SetEnabled(k_on)
            If k_on Then
                viewDbBrowser.LogCurrentState()
                lblStatus.Text = "Jurnalul navigării prin tabele e pornit: " & TableNavLog.LogPath
            Else
                lblStatus.Text = "Jurnalul navigării prin tabele e oprit."
            End If
        Catch ex As Exception
            ' UI boundary (control event): the log is a diagnostic, it must not break the window.
            GlobalErrorLog.Write("MainForm.NavLog_CheckedChanged", ex)
        End Try
    End Sub

    Private Sub SelectRibbonTabOf(k_key As String)
        For k_index As Integer = 0 To ribbon.Tabs.Count - 1
            For Each k_group As KBotRibbonGroup In ribbon.Tabs(k_index).Groups
                If k_group.Buttons.Any(Function(k_b) String.Equals(k_b.Key, k_key, StringComparison.Ordinal)) Then
                    ribbon.SelectedTabIndex = k_index
                    Return
                End If
            Next
        Next
    End Sub

    ''' <summary>The number of new-account requests waiting, written on the «Cereri» button (the ribbon has no badge).</summary>
    Private Sub ShowPendingRequests(k_count As Integer)
        Dim k_button As KBotRibbonButton = ribbon.FindButton("cereri")
        If k_button Is Nothing Then Return
        k_button.Text = If(k_count > 0, "Cereri (" & k_count.ToString(CultureInfo.InvariantCulture) & ")", "Cereri")
        ribbon.InvalidateLayout()
    End Sub

    ' ------------------------------------------------------------------
    ' SLICE-ME23-01: tick boxes on the databases, only for the page «Interogări pe baze»
    ' ------------------------------------------------------------------

    Private Sub SetTicks(k_on As Boolean)
        If k_on = _ticks Then Return
        _ticks = k_on
        ApplyTicks()
        PublishChecked()
    End Sub

    ''' <summary>Shows the boxes on «TOATE BAZELE» and on every database (never on accounts or users) and puts back the ones ticked before; a root with some databases ticked is half ticked.</summary>
    Private Sub ApplyTicks()
        Try
            treeDb.CheckBoxes = _ticks
            Dim k_root As AdvancedTreeControl.TreeItem = Nothing
            Dim k_dbCount As Integer = 0
            Dim k_ticked As Integer = 0
            For Each k_node As AdvancedTreeControl.TreeItem In AllNodes(treeDb.Items)
                Dim k_tag As String = Convert.ToString(k_node.Tag, CultureInfo.InvariantCulture)
                If String.Equals(k_tag, AllKey, StringComparison.Ordinal) Then
                    k_node.HasCheckBox = _ticks
                    k_root = k_node
                ElseIf k_tag.StartsWith(DbTagPrefix, StringComparison.Ordinal) Then
                    k_node.HasCheckBox = _ticks
                    Dim k_on As Boolean = _ticks AndAlso _checkedDbs.Contains(k_tag.Substring(DbTagPrefix.Length))
                    k_node.CheckState = If(k_on, AdvancedTreeControl.TreeCheckState.Checked, AdvancedTreeControl.TreeCheckState.Unchecked)
                    k_dbCount += 1
                    If k_on Then k_ticked += 1
                End If
            Next
            If k_root IsNot Nothing Then
                k_root.CheckState = If(k_ticked = 0, AdvancedTreeControl.TreeCheckState.Unchecked,
                                       If(k_ticked = k_dbCount, AdvancedTreeControl.TreeCheckState.Checked, AdvancedTreeControl.TreeCheckState.Indeterminate))
            End If
            treeDb.Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.ApplyTicks", ex)
        End Try
    End Sub

    ''' <summary>Takes the ticked databases from the tree (while the boxes show) and tells the pages through the context; with the boxes off the context has none.</summary>
    Private Sub PublishChecked()
        Try
            If _ticks Then
                _checkedDbs.Clear()
                For Each k_node As AdvancedTreeControl.TreeItem In AllNodes(treeDb.Items)
                    Dim k_tag As String = Convert.ToString(k_node.Tag, CultureInfo.InvariantCulture)
                    If k_tag.StartsWith(DbTagPrefix, StringComparison.Ordinal) AndAlso k_node.CheckState = AdvancedTreeControl.TreeCheckState.Checked Then
                        _checkedDbs.Add(k_tag.Substring(DbTagPrefix.Length))
                    End If
                Next
            End If
            _context.CheckedDatabases = If(_ticks, _checkedDbs.ToList(), New List(Of String)())
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.PublishChecked", ex)
        End Try
    End Sub

    Private Sub TreeDb_NodeChecked(k_node As AdvancedTreeControl.TreeItem) Handles treeDb.NodeChecked
        Try
            If Not _ticks OrElse _loading Then Return
            PublishChecked()
            NotifyActiveView()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.TreeDb_NodeChecked", ex)
        End Try
    End Sub

    Private Sub NotifyActiveView()
        If _activeKey = String.Empty OrElse Not _views.ContainsKey(_activeKey) Then Return
        DirectCast(_views(_activeKey), IAdminView).SelectionChanged()
    End Sub

End Class
