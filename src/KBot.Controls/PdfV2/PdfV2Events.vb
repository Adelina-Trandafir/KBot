Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' THE ONE WinEvent hub of PDFV2 (slice PDFV-01, the proposal of 09.12.2026): one set of out-of-context hooks for the
''' whole process, shared by every viewer and every trap -- instead of one hook (and one sweep timer) per trap plus one
''' per viewer.
'''
''' Hooks (all desktop-wide, pid 0 -- so a NEW Adobe process needs no discovery timer; the subscribers decide by owner
''' pid whether a window is theirs):
'''  * objects CREATE..HIDE (0x8000..0x8003): windows appearing, disappearing, shown, hidden;
'''  * FOREGROUND (0x3): who has the foreground;
'''  * DIALOGSTART..DIALOGEND (0x10..0x11): standard dialogs -- registered for the log, to learn whether Windows reports
'''    Adobe's dialogs this way too;
'''  * STATECHANGE..LOCATIONCHANGE (0x800A..0x800B): only while a subscriber asks for geometry events (the viewer, until
'''    its layout fixes are done) -- they are the noisy ones.
'''
''' All of them out-of-context: the callback runs on the UI thread of the process that installed them (they must be
''' installed from it). The delegate is held in a field for the life of the hooks -- a collected delegate is a crash
''' inside user32.
'''
''' A cheap filter runs first (only the window object itself; counters by reason), then the event is logged when it
''' concerns an Adobe process or a dialog (or always, with <see cref="PdfV2Log.LogAllTopLevel"/>), then every subscriber
''' gets it. UI thread only: no locks.
''' </summary>
Partial Public Module PdfV2Events

    Private Const EventSystemForeground As UInteger = &H3UI
    Private Const EventSystemDialogStart As UInteger = &H10UI
    Private Const EventSystemDialogEnd As UInteger = &H11UI
    Private Const EventObjectHide As UInteger = &H8003UI
    ' How long a pid -> process name answer is trusted (pids are reused).
    Private Const PidNameTtlMs As Long = 60000

    Private NotInheritable Class SinkEntry
        Public Property Sink As IPdfV2EventSink
        Public Property WantGeometry As Boolean
    End Class

    Private NotInheritable Class PidName
        Public Property Name As String
        Public Property AtMs As Long
    End Class

    Private ReadOnly _sinks As New List(Of SinkEntry)()
    ' The top-level windows written so far -> shown? Only a CHANGE of this collection is written (see LogEvent).
    Private ReadOnly _topShown As New Dictionary(Of IntPtr, Boolean)()
    Private ReadOnly _pidNames As New Dictionary(Of Integer, PidName)()
    ' Held for the life of the hooks (a collected delegate crashes inside user32).
    Private ReadOnly _proc As AdobeNativeMethods.WinEventProc = AddressOf OnWinEvent
    Private _hookObjects As IntPtr = IntPtr.Zero
    Private _hookForeground As IntPtr = IntPtr.Zero
    Private _hookDialogs As IntPtr = IntPtr.Zero
    Private _hookGeometry As IntPtr = IntPtr.Zero

    ''' <summary>True while the base hooks are installed.</summary>
    Public ReadOnly Property IsInstalled As Boolean
        Get
            Return _hookObjects <> IntPtr.Zero
        End Get
    End Property

    ''' <summary>
    ''' Subscribes <paramref name="k_sink"/>; the first subscriber installs the hooks. UI thread only. Subscribing twice
    ''' only updates <paramref name="k_wantGeometry"/>.
    ''' </summary>
    Public Sub Subscribe(k_sink As IPdfV2EventSink, Optional k_wantGeometry As Boolean = False)
        Try
            ArgumentNullException.ThrowIfNull(k_sink)
            Dim k_entry As SinkEntry = Find(k_sink)
            If k_entry Is Nothing Then
                _sinks.Add(New SinkEntry With {.Sink = k_sink, .WantGeometry = k_wantGeometry})
                PdfV2Log.Count("hub.subscribe")
            Else
                k_entry.WantGeometry = k_wantGeometry
            End If
            Refresh()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Events.Subscribe", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Asks for (or stops asking for) the geometry events of one subscriber. Hooks follow at once.</summary>
    Public Sub SetGeometry(k_sink As IPdfV2EventSink, k_want As Boolean)
        Try
            Dim k_entry As SinkEntry = Find(k_sink)
            If k_entry Is Nothing OrElse k_entry.WantGeometry = k_want Then Return
            k_entry.WantGeometry = k_want
            Refresh()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Events.SetGeometry", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Removes a subscriber; the last one out removes the hooks. Safe when not subscribed.</summary>
    Public Sub Unsubscribe(k_sink As IPdfV2EventSink)
        Try
            Dim k_entry As SinkEntry = Find(k_sink)
            If k_entry Is Nothing Then Return
            _sinks.Remove(k_entry)
            Refresh()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Events.Unsubscribe", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' The process name of an owner pid, cached for a minute («?» when it has ended). Used by the subscribers to tell an
    ''' Adobe window from any other.
    ''' </summary>
    Public Function ProcessNameOf(k_pid As Integer) As String
        If k_pid <= 0 Then Return "?"
        Dim k_now As Long = PdfV2Log.Elapsed()
        Dim k_cached As PidName = Nothing
        If _pidNames.TryGetValue(k_pid, k_cached) AndAlso k_now - k_cached.AtMs < PidNameTtlMs Then Return k_cached.Name
        Dim k_name As String = "?"
        Try
            Using k_proc As Diagnostics.Process = Diagnostics.Process.GetProcessById(k_pid)
                k_name = k_proc.ProcessName
            End Using
        Catch ex As ArgumentException
            ' The process ended between the event and the lookup: a normal race, not an error.
            k_name = "?"
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Events.ProcessNameOf", ex)
        End Try
        _pidNames(k_pid) = New PidName With {.Name = k_name, .AtMs = k_now}
        Return k_name
    End Function

    ''' <summary>True when the process is one of Adobe's (Acrobat, AcroRd32, AcroCEF, Rdr…).</summary>
    Public Function IsAdobePid(k_pid As Integer) As Boolean
        Dim k_name As String = ProcessNameOf(k_pid)
        Return k_name.StartsWith("Acro", StringComparison.OrdinalIgnoreCase) OrElse
               k_name.StartsWith("Rdr", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function Find(k_sink As IPdfV2EventSink) As SinkEntry
        For Each k_entry As SinkEntry In _sinks
            If k_entry.Sink Is k_sink Then Return k_entry
        Next
        Return Nothing
    End Function

    ' Brings the installed hooks in line with the subscribers. Reached from Subscribe / SetGeometry / Unsubscribe (wrapped).
    Private Sub Refresh()
        Dim k_needBase As Boolean = _sinks.Count > 0
        Dim k_needGeometry As Boolean = False
        For Each k_entry As SinkEntry In _sinks
            If k_entry.WantGeometry Then k_needGeometry = True
        Next

        If k_needBase Then
            If _hookObjects = IntPtr.Zero Then _hookObjects = Install("objects CREATE..HIDE", AdobeNativeMethods.EVENT_OBJECT_CREATE, EventObjectHide)
            If _hookForeground = IntPtr.Zero Then _hookForeground = Install("foreground", EventSystemForeground, EventSystemForeground)
            If _hookDialogs = IntPtr.Zero Then _hookDialogs = Install("dialogs START..END", EventSystemDialogStart, EventSystemDialogEnd)
        Else
            Remove("objects", _hookObjects)
            Remove("foreground", _hookForeground)
            Remove("dialogs", _hookDialogs)
            _hookObjects = IntPtr.Zero
            _hookForeground = IntPtr.Zero
            _hookDialogs = IntPtr.Zero
        End If

        If k_needGeometry AndAlso k_needBase Then
            If _hookGeometry = IntPtr.Zero Then
                _hookGeometry = Install("geometry STATECHANGE..LOCATIONCHANGE",
                                        AdobeNativeMethods.EVENT_OBJECT_STATECHANGE, AdobeNativeMethods.EVENT_OBJECT_LOCATIONCHANGE)
            End If
        ElseIf _hookGeometry <> IntPtr.Zero Then
            Remove("geometry", _hookGeometry)
            _hookGeometry = IntPtr.Zero
        End If
    End Sub

    Private Function Install(k_what As String, k_min As UInteger, k_max As UInteger) As IntPtr
        Dim k_hook As IntPtr = AdobeNativeMethods.SetWinEventHook(k_min, k_max, IntPtr.Zero, _proc, 0UI, 0UI,
                                                                  AdobeNativeMethods.WINEVENT_OUTOFCONTEXT)
        Dim k_error As Integer = Runtime.InteropServices.Marshal.GetLastWin32Error()
        PdfV2Log.Count(If(k_hook = IntPtr.Zero, "hub.hook.failed", "hub.hook.installed"))
        ' Only a failure is written; installs and removals are counted (hub.hook.*).
        If k_hook = IntPtr.Zero Then
            PdfV2Log.Write("Hub", $"SetWinEventHook {k_what} FAILED (Win32 error {k_error}); UI thread={Environment.CurrentManagedThreadId} message loop={Application.MessageLoop}")
        End If
        Return k_hook
    End Function

    Private Sub Remove(k_what As String, k_hook As IntPtr)
        If k_hook = IntPtr.Zero Then Return
        Dim k_ok As Boolean = AdobeNativeMethods.UnhookWinEvent(k_hook)
        PdfV2Log.Count("hub.hook.removed")
        If Not k_ok Then PdfV2Log.Write("Hub", $"UnhookWinEvent {k_what} {PdfV2Log.Hex(k_hook)} FAILED")
    End Sub

    ' How long ago the event happened, by the system tick count it carries (32-bit, wraps).
    Private Function LagOf(k_timestamp As UInteger) As Long
        Dim k_now As Long = Environment.TickCount64 And &HFFFFFFFFL
        Dim k_lag As Long = k_now - CLng(k_timestamp)
        If k_lag < 0 Then k_lag += &H100000000L
        Return k_lag
    End Function

    Private Function KindOf(k_eventType As UInteger, ByRef k_kind As PdfV2EventKind) As Boolean
        Select Case k_eventType
            Case AdobeNativeMethods.EVENT_OBJECT_CREATE : k_kind = PdfV2EventKind.ObjectCreate
            Case AdobeNativeMethods.EVENT_OBJECT_DESTROY : k_kind = PdfV2EventKind.ObjectDestroy
            Case AdobeNativeMethods.EVENT_OBJECT_SHOW : k_kind = PdfV2EventKind.ObjectShow
            Case EventObjectHide : k_kind = PdfV2EventKind.ObjectHide
            Case AdobeNativeMethods.EVENT_OBJECT_STATECHANGE : k_kind = PdfV2EventKind.StateChange
            Case AdobeNativeMethods.EVENT_OBJECT_LOCATIONCHANGE : k_kind = PdfV2EventKind.LocationChange
            Case EventSystemForeground : k_kind = PdfV2EventKind.Foreground
            Case EventSystemDialogStart : k_kind = PdfV2EventKind.DialogStart
            Case EventSystemDialogEnd : k_kind = PdfV2EventKind.DialogEnd
            Case Else : Return False
        End Select
        Return True
    End Function

    ' The callback boundary (user32 calls it across a process boundary): it must never throw. Log and swallow.
    Private Sub OnWinEvent(k_hook As IntPtr, k_eventType As UInteger, k_hwnd As IntPtr,
                           k_idObject As Integer, k_idChild As Integer,
                           k_threadId As UInteger, k_timestamp As UInteger)
        Try
            Dim k_kind As PdfV2EventKind
            If Not KindOf(k_eventType, k_kind) Then
                PdfV2Log.Count("evt.skip.unknown-type")
                Return
            End If
            Dim k_isSystem As Boolean = k_kind = PdfV2EventKind.Foreground OrElse k_kind = PdfV2EventKind.DialogStart OrElse k_kind = PdfV2EventKind.DialogEnd
            PdfV2Log.Count("evt.recv." & k_kind.ToString())

            If k_hwnd = IntPtr.Zero Then
                PdfV2Log.Count("evt.skip.no-hwnd")
                Return
            End If
            ' Object events: only the window itself, not an accessibility child, cursor or caret.
            If Not k_isSystem AndAlso (k_idObject <> AdobeNativeMethods.OBJID_WINDOW OrElse k_idChild <> 0) Then
                PdfV2Log.Count("evt.skip.not-window-object")
                Return
            End If

            Dim k_event As New PdfV2WinEvent With {
                .Kind = k_kind, .Hwnd = k_hwnd, .IdObject = k_idObject, .IdChild = k_idChild,
                .ThreadId = k_threadId, .Timestamp = k_timestamp, .LagMs = LagOf(k_timestamp),
                .ReceivedAtMs = PdfV2Log.Elapsed()}
            LogEvent(k_event)

            Dim k_snapshot As SinkEntry() = _sinks.ToArray()
            For Each k_entry As SinkEntry In k_snapshot
                Try
                    k_entry.Sink.OnPdfV2Event(k_event)
                Catch ex As Exception
                    PdfV2Log.Count("evt.sink-exception")
                    PdfV2Log.Write("Hub", $"EXCEPTION in sink «{k_entry.Sink.SinkName}» on {k_event.KindName} {PdfV2Log.Hex(k_hwnd)}: {ex}")
                    GlobalErrorLog.Write("PdfV2Events.OnWinEvent(" & k_entry.Sink.SinkName & ")", ex)
                End Try
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Events.OnWinEvent", ex)
        End Try
    End Sub

    ' One line per event worth a line: top-level windows of Adobe processes and dialogs (everything with LogAllTopLevel);
    ' the rest only counts. Child windows (the thousands inside Adobe's view) are counted, not written.
    Private Sub LogEvent(k_event As PdfV2WinEvent)
        Dim k_hwnd As IntPtr = k_event.Hwnd
        Dim k_isGeometry As Boolean = k_event.Kind = PdfV2EventKind.StateChange OrElse k_event.Kind = PdfV2EventKind.LocationChange
        If k_isGeometry Then
            PdfV2Log.Count("evt.geometry")
            Return
        End If
        If k_event.Kind = PdfV2EventKind.Foreground Then
            ' Only an Adobe window coming to the front is written; K-BOT's own windows are counted.
            If PdfV2Log.LogAllTopLevel OrElse IsAdobePid(AdobeNativeMethods.OwnerPid(k_hwnd)) Then
                PdfV2Log.Write("Evt", $"FOREGROUND {Describe(k_hwnd)} lag={k_event.LagMs} ms")
            Else
                PdfV2Log.Count("evt.foreground-not-adobe")
            End If
            Return
        End If

        Dim k_isChild As Boolean = (AdobeNativeMethods.GetWindowLongPtrSafe(k_hwnd, AdobeNativeMethods.GWL_STYLE).ToInt64() And
                                    AdobeNativeMethods.WS_CHILD) <> 0
        If k_isChild AndAlso k_event.Kind <> PdfV2EventKind.DialogStart AndAlso k_event.Kind <> PdfV2EventKind.DialogEnd Then
            PdfV2Log.Count("evt.child-window")
            Return
        End If
        Dim k_class As String = AdobeNativeMethods.GetClass(k_hwnd)
        Dim k_pid As Integer = AdobeNativeMethods.OwnerPid(k_hwnd)
        Dim k_adobe As Boolean = IsAdobePid(k_pid)
        Dim k_dialog As Boolean = String.Equals(k_class, AdobeSaveDialogFilter.DialogClass, StringComparison.Ordinal)
        ' Adobe's windows only (the trap reads its own dialogs); K-BOT's own dialogs (the file chooser...) are counted.
        If Not (PdfV2Log.LogAllTopLevel OrElse k_adobe) Then
            PdfV2Log.Count("evt.top-other-not-logged")
            Return
        End If
        ' Same rule as inside the control: a line only when the collection of top-level windows CHANGES. DIALOGSTART / DIALOGEND
        ' are not a change of a window (the trap writes its own DIALOGSTART line, and they are counted); a SHOW of a window
        ' already shown or a HIDE of one already hidden is counted as a duplicate.
        If k_event.Kind = PdfV2EventKind.DialogStart OrElse k_event.Kind = PdfV2EventKind.DialogEnd Then
            PdfV2Log.Count("evt.dialog-" & If(k_event.Kind = PdfV2EventKind.DialogStart, "start", "end"))
            Return
        End If
        Dim k_wasShown As Boolean
        Dim k_known As Boolean = _topShown.TryGetValue(k_hwnd, k_wasShown)
        Select Case k_event.Kind
            Case PdfV2EventKind.ObjectCreate
                _topShown(k_hwnd) = False
            Case PdfV2EventKind.ObjectShow
                If k_known AndAlso k_wasShown Then
                    PdfV2Log.Count("evt.duplicate.show")
                    Return
                End If
                _topShown(k_hwnd) = True
            Case PdfV2EventKind.ObjectHide
                If k_known AndAlso Not k_wasShown Then
                    PdfV2Log.Count("evt.duplicate.hide")
                    Return
                End If
                _topShown(k_hwnd) = False
            Case PdfV2EventKind.ObjectDestroy
                _topShown.Remove(k_hwnd)
        End Select
        PdfV2Log.Count("evt.logged." & k_event.KindName)
        Dim k_rect As Rectangle = AdobeNativeMethods.RectOnScreen(k_hwnd)
        Dim k_owner As IntPtr = AdobeNativeMethods.GetWindow(k_hwnd, AdobeNativeMethods.GW_OWNER)
        PdfV2Log.Write("Evt", $"{k_event.KindName,-7} {PdfV2Log.Hex(k_hwnd)} {k_class} «{AdobeNativeMethods.GetTitle(k_hwnd)}» pid={k_pid} " &
                       $"{k_rect.X},{k_rect.Y} {k_rect.Width}x{k_rect.Height}" & If(k_event.LagMs >= 100, $" lag={k_event.LagMs}ms", "") &
                       If(k_owner <> IntPtr.Zero, $" owner={PdfV2Log.Hex(k_owner)}", ""))
        If PdfV2Log.LogChildren AndAlso k_adobe AndAlso k_event.Kind = PdfV2EventKind.ObjectShow Then
            DumpChildren(k_hwnd, "children at SHOW (may still be filling)")
        End If
    End Sub

    ' hwnd, class, caption, owner process, visibility, rectangle, owner window -- the same facts for every window listing.
    Private Function DescribeWindow(k_hwnd As IntPtr) As String
        Dim k_pid As Integer = AdobeNativeMethods.OwnerPid(k_hwnd)
        Return $"{PdfV2Log.Hex(k_hwnd)} class={AdobeNativeMethods.GetClass(k_hwnd)} title=«{AdobeNativeMethods.GetTitle(k_hwnd)}» " &
               $"pid={k_pid}({ProcessNameOf(k_pid)}) visible={AdobeNativeMethods.IsWindowVisible(k_hwnd)} " &
               $"enabled={AdobeNativeMethods.IsWindowEnabled(k_hwnd)} rect={AdobeNativeMethods.RectOnScreen(k_hwnd)} " &
               $"owner={PdfV2Log.Hex(AdobeNativeMethods.GetWindow(k_hwnd, AdobeNativeMethods.GW_OWNER))}"
    End Function

    ' The child windows of one window (id, class, caption by GetTitle: no message is sent to Adobe), indented by depth.
    Private Sub DumpChildren(k_hwnd As IntPtr, k_header As String)
        Dim k_lines As New List(Of String)()
        For Each k_c As IntPtr In AdobeNativeMethods.Descendants(k_hwnd)
            Dim k_depth As Integer = 0
            Dim k_p As IntPtr = AdobeNativeMethods.GetParent(k_c)
            While k_p <> IntPtr.Zero AndAlso k_p <> k_hwnd AndAlso k_depth < 30
                k_depth += 1
                k_p = AdobeNativeMethods.GetParent(k_p)
            End While
            k_lines.Add(New String(" "c, k_depth * 2) & $"{PdfV2Log.Hex(k_c)} class={AdobeNativeMethods.GetClass(k_c)} " &
                        $"id={AdobeNativeMethods.GetDlgCtrlID(k_c)} title=«{AdobeNativeMethods.GetTitle(k_c)}» " &
                        $"visible={AdobeNativeMethods.IsVisibleStyleSet(k_c)} rect={AdobeNativeMethods.RectOnScreen(k_c)}")
        Next
        PdfV2Log.WriteBlock("Evt", $"{k_header} of {PdfV2Log.Hex(k_hwnd)}: {k_lines.Count} child window(s)", k_lines)
    End Sub

    Private Function Describe(k_hwnd As IntPtr) As String
        If k_hwnd = IntPtr.Zero Then Return "(none)"
        Dim k_pid As Integer = AdobeNativeMethods.OwnerPid(k_hwnd)
        Return $"{PdfV2Log.Hex(k_hwnd)} class={AdobeNativeMethods.GetClass(k_hwnd)} title=«{AdobeNativeMethods.GetTitle(k_hwnd)}» pid={k_pid}({ProcessNameOf(k_pid)})"
    End Function

End Module
