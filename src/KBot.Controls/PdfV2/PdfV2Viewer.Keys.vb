Option Strict On
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

' The two fixes of the viewer (slice PDFV-01), ported from AcroPdfViewer.SizeNudge.vb / .ReadMode.vb with the same logic,
' driven by the hub's events (PdfV2Viewer.Events.vb) and written to the PDFV2 log:
'  * SIZE NUDGE: Adobe's window born 0x0 gets the control's rectangle again (measured 07.10.2026);
'  * READ MODE (Ctrl+H, then optionally Ctrl+2): sent as soon as the page view is visible with a size, verified in the
'    window tree (right pane and tab strip hidden). ONE key per cycle, tied to its event; a second one only when an event proves
'    a reason (Adobe re-opened a panel: READ MODE LOST). Never «because time passed» or «because some event came».
' Every Ctrl+H / Ctrl+2 is written with its moment, the control and document number and the state it was decided on; the
' window changes around it are in the log through the collection of PdfV2Viewer.Events.vb.
' WHEN Ctrl+H GOES (operator, 10.12.2026): as soon as the page view is visible with a size, as in the original -- a document with
' no signature opens straight in Read Mode, with no delay. If Adobe then brings a panel back (documents with signatures: the left
' strip and the signature panel, ~400 ms after Read Mode was verified, 13-15 ms after the CREATE of the Acrobat broker's window
' «TaskBarTabMessage_Receiver_Window» that carries the file address of OUR document), the loss is seen in the window changes and
' Ctrl+H is sent ONCE more, only then. The marker is written as a milestone (DOCUMENT READY) for the timeline.
' EXCEPTION, only for the FIRST document an Adobe process opens (operator, 10.12.2026: the first Ctrl+H after Adobe starts is lost,
' every later one works): that key goes at the LAST event of Adobe's first initialization -- the CREATE of its «AVWebViewWindow»
' (with «Font Capture», «Chrome_MessageWindow»: windows seen ONLY in the first load of a new Adobe process, ~340 ms AFTER the
' document marker; a key sent at the marker was lost too, 10:06). The process is told by the owner of the page view. The only
' deadline is the fallback for that window never coming (FirstInitFallbackMs).
' A key swallowed by a menu or a dialog (script alert) is sent again when none of them is on screen (real state read at each HIDE / DESTROY), while Read Mode is still off.
' No timer: every window event inside the control, every foreground change and our form being enabled again re-check.
Partial Public NotInheritable Class PdfV2Viewer

    ' ── Size nudge ─────────────────────────────────────────────────────────────
    Private Const MaxNudges As Integer = 3
    Private Const NudgeGapMs As Long = 250

    Private _nudges As Integer
    Private _nudgePending As Boolean
    Private ReadOnly _nudgeClock As New Diagnostics.Stopwatch()

    ' Called by ShowDocument before every load.
    Private Sub ResetSizeNudge()
        _nudges = 0
        _nudgePending = False
        _nudgeClock.Reset()
    End Sub

    ' Called from the hub callback for every event inside the control (wrapped there). The nudge itself is posted.
    Private Sub NudgeIfAdobeWindowEmpty()
        If _seenPageView OrElse _nudgePending OrElse _nudges >= MaxNudges Then Return
        If _nudgeClock.IsRunning AndAlso _nudgeClock.ElapsedMilliseconds < NudgeGapMs Then Return
        If _host Is Nothing OrElse Not _host.IsHandleCreated OrElse _host.Width <= 1 OrElse _host.Height <= 1 Then Return
        Dim k_empty As IntPtr = EmptyChildOfControl()
        If k_empty = IntPtr.Zero Then Return
        _nudgePending = True
        _panel.BeginInvoke(New Action(Sub() Nudge(k_empty)))
    End Sub

    ' A window directly inside the control with no width or no height, or Zero.
    Private Function EmptyChildOfControl() As IntPtr
        Dim k_child As IntPtr = AdobeNativeMethods.GetWindow(_host.Handle, AdobeNativeMethods.GW_CHILD)
        While k_child <> IntPtr.Zero
            Dim k_rect As Rectangle = AdobeNativeMethods.RectInParent(k_child)
            If k_rect.Width <= 0 OrElse k_rect.Height <= 0 Then Return k_child
            k_child = AdobeNativeMethods.GetWindow(k_child, AdobeNativeMethods.GW_HWNDNEXT)
        End While
        Return IntPtr.Zero
    End Function

    ' Posted from the hub callback: log and swallow.
    Private Sub Nudge(k_empty As IntPtr)
        Try
            _nudgePending = False
            If _seenPageView OrElse _host Is Nothing OrElse Not _host.IsHandleCreated Then Return
            _nudges += 1
            _nudgeClock.Restart()
            Dim k_answer As String = _host.ResendRectangle()
            PdfV2Log.Count("viewer.size-nudge")
            V($"+{Elapsed()} ms >>>>> SIZE NUDGE {_nudges}/{MaxNudges}: window {PdfV2Log.Hex(k_empty)} inside the control was 0x0 " &
              $"-> control rectangle {_host.Bounds} sent again ({k_answer}); that window is now {AdobeNativeMethods.RectInParent(k_empty)} <<<<<")
            Report("AcroPDF: fereastra Adobe din control era goală (0×0) — i-am retrimis dimensiunea controlului.")
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.Nudge", ex)
        End Try
    End Sub

    ' ── Read Mode (Ctrl+H) and Ctrl+2 ──────────────────────────────────────────
    Private Const VK_H As UShort = &H48US
    Private Const VK_2 As UShort = &H32US
    ' The class of the Acrobat broker's window created when a document has been opened; its caption is the file address.
    Private Const DocumentMarkerClass As String = "TaskBarTabMessage_Receiver_Window"
    ' The window Adobe creates LAST in its first initialization (never again in the same process).
    Private Const FirstInitEndClass As String = "AVWebViewWindow"
    ' It did not come this long after the wait began: the key goes (a deadline: «nothing came»).
    Private Const FirstInitFallbackMs As Integer = 5000
    Private Const DlFirstInit As String = "first-init-fallback"
    ' Adobe creates this window with each of its menus (context menu) and destroys it when the menu closes. While one is open Adobe
    ' does not finish its initialization, so the fallback deadline is paused (no key may go into a menu).
    Private Const MenuHelperClass As String = "AcrobatMenuHelperWnd"
    ' The menu window itself. A menu open while Ctrl+H is typed swallows the key (seen 10.12.2026 14:51: a right click queued during
    ' the load opened a menu 23 ms after the key; read mode never came). A key swallowed by a menu is sent again when the menu is gone.
    Private Const MenuPopupClass As String = "#32768"
    ' A dialog box (class #32770) of the same process: a script alert, «save changes?», a message. Modal to Adobe like a menu: it
    ' swallows the key too (10.12.2026: the F1135 alert opened 24 ms after the key; a second one, NotSupportedError, 45 ms after the
    ' first was closed). Same treatment as a menu: the key waits while one is visible and is sent again when none is.
    Private Const DialogClass As String = "#32770"
    ' A chain of alerts (F1135, then NotSupportedError) swallows a key per link.
    Private Const MaxMenuResends As Integer = 3
    Private Const TaskPaneTitle As String = "AVTaskPaneHostView"
    Private Const TabStripTitle As String = "AVDockableTabStripView"
    Private Const HeaderTitle As String = "AVDocumentHeaderView"

    ''' <summary>True = Ctrl+2 (page width) once Read Mode is on (Setari > Documente). Read when Read Mode is seen on.</summary>
    Public Property FitWidthAfterReadMode As Boolean
    ' Ctrl+2 still to send (set when Read Mode was verified on, if FitWidthAfterReadMode).
    Private _fitWidthPending As Boolean

    Private _readModePending As Boolean
    Private _readModePosted As Boolean
    Private _readModeWait As String
    Private _readModeSends As Integer
    ' The first decision of a document is written in full; the following ones only when something is sent or changes.
    Private _decisionLogged As Boolean
    ' Read mode was verified on for this document (or was on at the first check), when (ms on the load clock), and whether it is
    ' on now as far as the window changes told: Adobe may bring the panels back later (the signature panel).
    Private _readModeVerified As Boolean
    Private _readModeState As Boolean
    Private _readModeOnAtMs As Long
    ' The Adobe renderer processes that have completed a document (marker seen): a process NOT in this set is starting up. Shared by
    ' every viewer of the application.
    Private Shared ReadOnly InitializedRenderers As New HashSet(Of Integer)()
    ' The renderer that owns this load's page view (read at the first check), 0 = not known yet.
    Private _loadPid As Integer
    ' This load is the first of its Adobe process and its key waits for the end of the initialization.
    Private _firstInitWaiting As Boolean
    ' Menu helper windows of the waited Adobe process that are open now (seen by CREATE, removed by DESTROY).
    Private ReadOnly _menuHelpers As New HashSet(Of IntPtr)()
    ' Menu windows of this load's Adobe process seen while read mode is pending; a menu is open while one of them is visible (the
    ' real state is read, because the close events of a menu do not always arrive).
    Private ReadOnly _menuPopups As New HashSet(Of IntPtr)()
    ' A menu opened after the key was sent (or was open when it was sent), and read mode is still off.
    Private _menuAfterKey As Boolean
    Private _menuResends As Integer

    ' The document-ready marker was seen for this load (a milestone of the log; nothing waits for it).
    Private _docReady As Boolean
    ' Ctrl+H was already sent again once after Read Mode was lost (once per document).
    Private _readModeResent As Boolean
    Private ReadOnly _readModeClock As New Diagnostics.Stopwatch()

    ''' <summary>What of Adobe's layout Read Mode looks at, read in one walk of the control's windows.</summary>
    Private NotInheritable Class AdobeLayout
        Public Property Page As IntPtr
        Public Property TaskPane As IntPtr
        Public Property TabStrip As IntPtr
        Public Property HeaderHeight As Integer

        ''' <summary>Both the right pane and the left tab strip exist and are hidden THEMSELVES (their own visible bit).</summary>
        Public ReadOnly Property ReadModeOn As Boolean
            Get
                Return TaskPane <> IntPtr.Zero AndAlso TabStrip <> IntPtr.Zero AndAlso
                       Not AdobeNativeMethods.IsVisibleStyleSet(TaskPane) AndAlso Not AdobeNativeMethods.IsVisibleStyleSet(TabStrip)
            End Get
        End Property
    End Class

    ' Called by ShowDocument before every load.
    Private Sub ArmReadMode()
        _readModePending = True
        _fitWidthPending = False
        _readModePosted = False
        _readModeWait = Nothing
        _readModeSends = 0
        _decisionLogged = False
        _readModeVerified = False
        _readModeResent = False
        _docReady = False
        _loadPid = 0
        _firstInitWaiting = False
        _menuHelpers.Clear()
        _menuPopups.Clear()
        _menuAfterKey = False
        _menuResends = 0
        _deadlines.Cancel(DlFirstInit)
        _readModeClock.Reset()
    End Sub

    ' The last window of Adobe's first initialization, of the process we are waiting for.
    Private Function IsFirstInitEnd(k_hwnd As IntPtr) As Boolean
        If Not _firstInitWaiting OrElse _loadPid <= 0 Then Return False
        Return String.Equals(AdobeNativeMethods.GetClass(k_hwnd), FirstInitEndClass, StringComparison.Ordinal) AndAlso
               AdobeNativeMethods.OwnerPid(k_hwnd) = _loadPid
    End Function

    ' Adobe's first initialization is over (its last window came, or the fallback): the process is marked and the key goes.
    ' Called from the hub callback / the deadline (wrapped).
    Private Sub FirstInitDone(k_how As String)
        If Not _firstInitWaiting Then Return
        _firstInitWaiting = False
        _menuHelpers.Clear()
        _deadlines.Cancel(DlFirstInit)
        If _loadPid > 0 Then InitializedRenderers.Add(_loadPid)
        PdfV2Log.Count("viewer.first-init-done." & If(k_how.StartsWith("fallback", StringComparison.Ordinal), "fallback", "event"))
        V($"+{Elapsed()} ms >>>>> FIRST INITIALIZATION OF ADOBE PROCESS {_loadPid} OVER ({k_how}) on {HostDocText()} <<<<<")
        ReadModeOnEvent()
    End Sub

    ' An Adobe menu of the waited process opened: while it is open the initialization cannot finish, so the fallback deadline is
    ' paused. Called from the hub callback (wrapped).
    Private Sub NoteMenuOpened(k_hwnd As IntPtr)
        If Not _firstInitWaiting OrElse _loadPid <= 0 Then Return
        If Not String.Equals(AdobeNativeMethods.GetClass(k_hwnd), MenuHelperClass, StringComparison.Ordinal) Then Return
        If AdobeNativeMethods.OwnerPid(k_hwnd) <> _loadPid Then Return
        If _menuHelpers.Add(k_hwnd) AndAlso _menuHelpers.Count = 1 Then
            _deadlines.Cancel(DlFirstInit)
            PdfV2Log.Count("viewer.first-init-menu-pause")
            V($"+{Elapsed()} ms Adobe menu opened ({PdfV2Log.Hex(k_hwnd)}): the first-init fallback is paused until it closes")
        End If
    End Sub

    ' A window was destroyed: if it was a menu we follow and no other is open, the fallback runs again. Called from the hub callback.
    Private Sub NoteMenuClosed(k_hwnd As IntPtr)
        If _menuHelpers.Count = 0 OrElse Not _menuHelpers.Remove(k_hwnd) Then Return
        If _menuHelpers.Count = 0 AndAlso _firstInitWaiting Then
            _deadlines.Arm(DlFirstInit, FirstInitFallbackMs)
            V($"+{Elapsed()} ms Adobe menu closed ({PdfV2Log.Hex(k_hwnd)}): the first-init fallback runs again ({FirstInitFallbackMs} ms)")
        End If
    End Sub

    ' A menu or dialog window of the load's Adobe process was created while read mode is pending. If a key is already out, it may
    ' have swallowed it. Called from the hub callback (wrapped).
    Private Sub NoteMenuPopup(k_hwnd As IntPtr)
        If Not _readModePending OrElse _loadPid <= 0 Then Return
        Dim k_class As String = AdobeNativeMethods.GetClass(k_hwnd)
        Dim k_isMenu As Boolean = String.Equals(k_class, MenuPopupClass, StringComparison.Ordinal)
        If Not k_isMenu AndAlso Not String.Equals(k_class, DialogClass, StringComparison.Ordinal) Then Return
        If AdobeNativeMethods.OwnerPid(k_hwnd) <> _loadPid Then Return
        _menuPopups.Add(k_hwnd)
        If _readModeSends > 0 AndAlso Not _menuAfterKey Then
            _menuAfterKey = True
            PdfV2Log.Count("viewer.menu-after-key")
            V($"+{Elapsed()} ms Adobe {If(k_isMenu, "menu", "dialog")} «{AdobeNativeMethods.GetTitle(k_hwnd)}» opened {_readModeClock.ElapsedMilliseconds} ms after the key ({PdfV2Log.Hex(k_hwnd)}) while read mode is off: the key is taken as swallowed; it is sent again when none is open")
        End If
    End Sub

    ' True while a menu window we saw is still on screen (dead ones are dropped).
    Private Function MenuIsOpen() As Boolean
        If _menuPopups.Count = 0 Then Return False
        Dim k_open As Boolean = False
        Dim k_dead As New List(Of IntPtr)()
        For Each k_menu As IntPtr In _menuPopups
            If Not AdobeNativeMethods.IsWindow(k_menu) Then
                k_dead.Add(k_menu)
            ElseIf AdobeNativeMethods.IsWindowVisible(k_menu) Then
                k_open = True
            Else
                k_dead.Add(k_menu)
            End If
        Next
        For Each k_menu As IntPtr In k_dead
            _menuPopups.Remove(k_menu)
        Next
        Return k_open
    End Function

    ' Called at every control event: the menu that swallowed the key is gone and read mode is still off -> the key is sent again
    ' (at most MaxMenuResends times per document). A real-state check on an event, no clock.
    Private Sub CheckMenuGone()
        If Not _menuAfterKey OrElse Not _readModePending OrElse _readModeSends = 0 Then Return
        If MenuIsOpen() Then Return
        _menuAfterKey = False
        If _menuResends >= MaxMenuResends Then Return
        If _host Is Nothing OrElse Not _host.IsHandleCreated Then Return
        If ReadLayout().ReadModeOn Then Return
        _menuResends += 1
        _readModeSends = 0
        _readModeWait = Nothing
        PdfV2Log.Count("viewer.readmode-resend-after-menu")
        V($"+{Elapsed()} ms no menu or dialog is open and read mode is still off: Ctrl+H sent again ({_menuResends}/{MaxMenuResends})")
    End Sub

    ' The «first-init-fallback» deadline came due.
    Private Sub OnViewerDeadline(k_name As String)
        Try
            If k_name = DlFirstInit Then FirstInitDone($"fallback: no {FirstInitEndClass} {FirstInitFallbackMs} ms after the wait began")
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.OnViewerDeadline", ex)
        End Try
    End Sub

    ' The window the Acrobat broker creates when it has opened OUR document: its class and its caption (the file address).
    Private Function IsDocumentMarker(k_hwnd As IntPtr) As Boolean
        If _loadedPath Is Nothing Then Return False
        If Not String.Equals(AdobeNativeMethods.GetClass(k_hwnd), DocumentMarkerClass, StringComparison.Ordinal) Then Return False
        Dim k_title As String = AdobeNativeMethods.GetTitle(k_hwnd)
        If Not k_title.StartsWith("file:///", StringComparison.OrdinalIgnoreCase) Then Return False
        Dim k_name As String = Uri.UnescapeDataString(k_title.Substring(k_title.LastIndexOf("/"c) + 1))
        Return String.Equals(k_name, IO.Path.GetFileName(_loadedPath), StringComparison.OrdinalIgnoreCase)
    End Function

    ' The marker came: the document is open. A milestone only. Called from the hub callback (wrapped there).
    Private Sub NoteDocumentReady(k_how As String)
        If _docReady Then Return
        _docReady = True
        PdfV2Log.Count("viewer.docready")
        V($"+{Elapsed()} ms >>>>> DOCUMENT READY ({k_how}) on {HostDocText()} <<<<<")
        ' Only a record: a key is out and read mode is still off when the document is ready -> the key was lost (or its effect is
        ' still on the way). No second key is sent for that (events only); the line says how often it happens.
        If _readModePending AndAlso _readModeSends > 0 AndAlso _host IsNot Nothing AndAlso _host.IsHandleCreated Then
            Dim k_layout As AdobeLayout = ReadLayout()
            If Not k_layout.ReadModeOn Then
                PdfV2Log.Count("viewer.readmode-not-on-at-ready")
                V($"+{Elapsed()} ms read mode is NOT on at DOCUMENT READY, {_readModeClock.ElapsedMilliseconds} ms after the key (lost, or its effect still queued); no second key; {LayoutFacts(k_layout)}")
            End If
        End If
    End Sub

    ' Called from the hub callback (wrapped there). Only flags; the attempt is posted, so it runs after the callback returned.
    Private Sub ReadModeOnEvent()
        CheckMenuGone()
        If Not KeysPending() OrElse _readModePosted OrElse Not _seenPageView Then Return
        If _host Is Nothing OrElse Not _host.IsHandleCreated OrElse Not _panel.IsHandleCreated Then Return
        _readModePosted = True
        _panel.BeginInvoke(New MethodInvoker(AddressOf TrySendReadMode))
    End Sub

    ' Posted from the hub callback: log and swallow.
    Private Sub TrySendReadMode()
        Try
            _readModePosted = False
            ' A callback posted for the PREVIOUS document can run after the next load started: no page view yet = not its turn.
            If Not KeysPending() OrElse Not _seenPageView OrElse _host Is Nothing OrElse Not _host.IsHandleCreated Then Return
            Dim k_layout As AdobeLayout = ReadLayout()

            If _readModePending Then
                If Not _decisionLogged Then LogFirstDecision(k_layout)
                If Not k_layout.ReadModeOn Then
                    SendReadModeStep(k_layout)
                    If Not KeysPending() Then FixesDone()
                    Return
                End If
                _readModePending = False
                PdfV2Log.Count("viewer.readmode-on")
                V($"+{Elapsed()} ms >>>>> READ MODE ON on {HostDocText()} (right pane and tab strip hidden) after {_readModeSends} Ctrl+H send(s)" &
                  If(_readModeSends > 0, $", {_readModeClock.ElapsedMilliseconds} ms after the last one", ", none sent: it was already on when first checked") & " <<<<<")
                _readModeVerified = True
                _readModeState = True
                _readModeOnAtMs = Elapsed()
                CheckDrift("read mode ON")
                If _readModeSends > 0 Then Report("AcroPDF: mod citire activ.")
                _fitWidthPending = FitWidthAfterReadMode
            End If

            If _fitWidthPending Then SendFitWidthStep(k_layout)
            If Not KeysPending() Then FixesDone()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.TrySendReadMode", ex)
        End Try
    End Sub

    ' Something still to type into the document: Ctrl+H or Ctrl+2.
    Private Function KeysPending() As Boolean
        Return _readModePending OrElse _fitWidthPending
    End Function

    ' Read Mode still off: send Ctrl+H. ONE key per cycle (a cycle starts at the load and again after a READ MODE LOST): once a key
    ' is out, nothing here sends another one -- not a clock, not just any window event. Ctrl+H is a toggle, so a key sent while
    ' the first one is still queued in Adobe would undo it (measured: a key waited 627 ms in Adobe's queue).
    Private Sub SendReadModeStep(k_layout As AdobeLayout)
        If _readModeSends > 0 Then Return
        ' The first document of an Adobe process that is still starting up: its first Ctrl+H is lost (seen 10.12.2026, chitanta, first
        ' load of the run; every later load worked). The key waits for the LAST event of the initialization (FirstInitDone calls this again).
        If k_layout.Page <> IntPtr.Zero Then
            If _loadPid = 0 Then _loadPid = AdobeNativeMethods.OwnerPid(k_layout.Page)
            If _loadPid > 0 AndAlso Not InitializedRenderers.Contains(_loadPid) Then
                If Not _firstInitWaiting Then
                    _firstInitWaiting = True
                    _deadlines.Arm(DlFirstInit, FirstInitFallbackMs)
                    PdfV2Log.Count("viewer.readmode-first-init-wait")
                End If
                WaitReason($"FIRST INITIALIZATION of Adobe process {_loadPid}: Ctrl+H waits for the last event ({FirstInitEndClass})")
                Return
            End If
        End If

        ' A menu or dialog is open: it would swallow the key. The key waits; the next event (HIDE / DESTROY of it) wakes it.
        If MenuIsOpen() Then
            WaitReason("an Adobe menu or dialog is open: Ctrl+H waits for it to close")
            Return
        End If

        Dim k_focus As IntPtr = FocusForKeys(k_layout)
        If k_focus = IntPtr.Zero Then Return
        Dim k_error As Integer = 0
        Dim k_ok As Boolean = SendCtrlChord(VK_H, k_error)
        _readModeSends += 1
        _readModeClock.Restart()
        _readModeWait = Nothing
        PdfV2Log.Count("viewer.ctrl-h-sent")
        V($"+{Elapsed()} ms >>>>> CTRL+H KEY #{_readModeSends} PRESSED on {HostDocText()}: ok={k_ok}" & If(k_error <> 0, $", Win32 error {k_error}", "") &
          $"; state when decided: {LayoutFacts(k_layout)}; focus {Describe(k_focus)} <<<<<")
        If Not k_ok Then
            _readModePending = False
            Report($"AcroPDF: ATENȚIE — Ctrl+H nu a putut fi trimis (eroarea {k_error}).")
        End If
    End Sub

    ' Ctrl+2 once, under the same conditions as Ctrl+H; it is not a toggle, so it is not verified.
    Private Sub SendFitWidthStep(k_layout As AdobeLayout)
        Dim k_focus As IntPtr = FocusForKeys(k_layout)
        If k_focus = IntPtr.Zero Then Return
        Dim k_error As Integer = 0
        Dim k_ok As Boolean = SendCtrlChord(VK_2, k_error)
        _fitWidthPending = False
        PdfV2Log.Count("viewer.ctrl-2-sent")
        V($"+{Elapsed()} ms >>>>> CTRL+2 KEY PRESSED on {HostDocText()}: ok={k_ok}" & If(k_error <> 0, $", Win32 error {k_error}", "") &
          $"; state when decided: {LayoutFacts(k_layout)}; focus {Describe(k_focus)} <<<<<")
        If Not k_ok Then Report($"AcroPDF: ATENȚIE — Ctrl+2 nu a putut fi trimis (eroarea {k_error}).")
    End Sub

    ' The conditions for typing into the document, then the keyboard focus on the page view. Returns the focus when it is
    ' really inside the control, otherwise Zero (the reason goes to WaitReason).
    Private Function FocusForKeys(k_layout As AdobeLayout) As IntPtr
        Dim k_wait As String = ReadModeBlocker(k_layout)
        If k_wait IsNot Nothing Then
            WaitReason(k_wait)
            Return IntPtr.Zero
        End If
        AdobeNativeMethods.SetFocus(k_layout.Page)
        Dim k_focus As IntPtr = AdobeNativeMethods.GetFocus()
        If k_focus = _host.Handle OrElse AdobeNativeMethods.IsChild(_host.Handle, k_focus) Then Return k_focus
        WaitReason($"keyboard focus not inside the control after SetFocus (focus {Describe(k_focus)})")
        Return IntPtr.Zero
    End Function

    ' Ctrl + one key, in one SendInput call. True when all four key events went out.
    Private Shared Function SendCtrlChord(k_vk As UShort, ByRef k_error As Integer) As Boolean
        Dim k_keys As AdobeNativeMethods.INPUT() = {
            AdobeNativeMethods.KeyInput(AdobeNativeMethods.VK_CONTROL, False),
            AdobeNativeMethods.KeyInput(k_vk, False),
            AdobeNativeMethods.KeyInput(k_vk, True),
            AdobeNativeMethods.KeyInput(AdobeNativeMethods.VK_CONTROL, True)}
        Dim k_sent As UInteger = AdobeNativeMethods.SendInput(CUInt(k_keys.Length), k_keys,
            Runtime.InteropServices.Marshal.SizeOf(GetType(AdobeNativeMethods.INPUT)))
        k_error = If(k_sent = k_keys.Length, 0, Runtime.InteropServices.Marshal.GetLastWin32Error())
        Return k_sent = k_keys.Length
    End Function

    ' After Read Mode was verified on: a change of one of the windows that carry it is checked, and the moment Adobe brings the
    ' panels back (or they go again) is written with its cause and the time since the verification. Called from the hub
    ' callback (wrapped there).
    Private Sub CheckReadModeHeld(k_cause As String)
        If Not _readModeVerified OrElse _host Is Nothing OrElse Not _host.IsHandleCreated Then Return
        Dim k_layout As AdobeLayout = ReadLayout()
        If k_layout.ReadModeOn = _readModeState Then Return
        _readModeState = k_layout.ReadModeOn
        PdfV2Log.Count(If(_readModeState, "viewer.readmode-back-on", "viewer.readmode-lost"))
        V($"+{Elapsed()} ms >>>>> READ MODE {If(_readModeState, "BACK ON", "LOST")} {Elapsed() - _readModeOnAtMs} ms after it was verified on, on {HostDocText()}; " &
          $"caused by: {k_cause}; {LayoutFacts(k_layout)} <<<<<")
        ' Adobe re-opened a panel: Ctrl+H once more (the signature panel is built in ~25 ms, so the key lands after it).
        If Not _readModeState AndAlso Not _readModeResent Then
            _readModeResent = True
            _readModeVerified = False
            _readModePending = True
            _readModeSends = 0
            _readModeWait = Nothing
            _readModeClock.Reset()
            PdfV2Log.Count("viewer.readmode-resend")
            V($"+{Elapsed()} ms Ctrl+H will be sent once more (the only retry after a loss)")
            ReadModeOnEvent()
        End If
    End Sub

    ' What the decision to send Ctrl+H rests on, in one line.
    Private Function LayoutFacts(k_layout As AdobeLayout) As String
        Return $"readModeOn={k_layout.ReadModeOn} taskPane={PaneState(k_layout.TaskPane)} tabStrip={PaneState(k_layout.TabStrip)} " &
               $"topBar={k_layout.HeaderHeight}px page={If(k_layout.Page = IntPtr.Zero, "(none)", AdobeNativeMethods.RectInParent(k_layout.Page).ToString())}"
    End Function

    Private Shared Function PaneState(k_hwnd As IntPtr) As String
        If k_hwnd = IntPtr.Zero Then Return "absent"
        Return If(AdobeNativeMethods.IsVisibleStyleSet(k_hwnd), "shown", "hidden")
    End Function

    ' The first look of a document at its read mode: full state, plus the baseline of the window tree. The question it answers
    ' (operator, 10.12.2026): is read mode ALREADY on from the previous document of this control when the new one starts?
    Private Sub LogFirstDecision(k_layout As AdobeLayout)
        _decisionLogged = True
        PdfV2Log.Count("viewer.readmode-first-check." & If(k_layout.ReadModeOn, "already-on", "off"))
        V($"+{Elapsed()} ms READ MODE first check on {HostDocText()}: {LayoutFacts(k_layout)}" &
          If(k_layout.ReadModeOn, " -> ALREADY ON: no Ctrl+H will be sent", " -> off: Ctrl+H will be sent"))
        CheckDrift("first check")
    End Sub

    ' The reason it waits, in the log once per change of reason.
    Private Sub WaitReason(k_why As String)
        If k_why = _readModeWait Then Return
        _readModeWait = k_why
        PdfV2Log.Count("viewer.keys-waiting")
        V($"+{Elapsed()} ms keys waiting: {k_why}")
    End Sub

    ' One walk of the control's windows: the sized page view, the right pane, the tab strip, the top bar's height.
    Private Function ReadLayout() As AdobeLayout
        Dim k_layout As New AdobeLayout()
        For Each k_h As IntPtr In AdobeNativeMethods.Descendants(_host.Handle)
            Select Case AdobeNativeMethods.GetTitle(k_h)
                Case PageViewTitle
                    If k_layout.Page = IntPtr.Zero AndAlso AdobeNativeMethods.IsWindowVisible(k_h) Then
                        Dim k_rect As Rectangle = AdobeNativeMethods.RectInParent(k_h)
                        If k_rect.Width > 0 AndAlso k_rect.Height > 0 Then k_layout.Page = k_h
                    End If
                Case TaskPaneTitle
                    If k_layout.TaskPane = IntPtr.Zero Then k_layout.TaskPane = k_h
                Case TabStripTitle
                    If k_layout.TabStrip = IntPtr.Zero Then k_layout.TabStrip = k_h
                Case HeaderTitle
                    If AdobeNativeMethods.IsWindowVisible(k_h) Then
                        k_layout.HeaderHeight = Math.Max(k_layout.HeaderHeight, AdobeNativeMethods.RectInParent(k_h).Height)
                    End If
            End Select
        Next
        Return k_layout
    End Function

    ' Nothing when the keys may go now; otherwise why not.
    Private Function ReadModeBlocker(k_layout As AdobeLayout) As String
        If Not _host.Visible OrElse Not _panel.Visible Then Return "viewer not on screen"
        If k_layout.Page = IntPtr.Zero Then Return "page view not visible with a size"
        Dim k_form As Form = _panel.TopLevelForm()
        If k_form Is Nothing OrElse Not k_form.IsHandleCreated Then Return "no form"
        If Not AdobeNativeMethods.IsWindowEnabled(k_form.Handle) Then Return "form disabled (a modal box is up)"
        Dim k_foreground As IntPtr = AdobeNativeMethods.GetForegroundWindow()
        If k_foreground <> k_form.Handle Then Return $"K-BOT is not the foreground window (foreground {Describe(k_foreground)})"
        Return Nothing
    End Function

End Class
