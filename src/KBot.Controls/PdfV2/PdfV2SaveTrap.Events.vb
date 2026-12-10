Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Common

' The event side of the PDFV2 trap (slice PDFV-01): what the hub delivers, what a deadline that came due does, and the
' rescan (the one place a window list is walked). Part of PdfV2SaveTrap.
'
' THE QUESTION THIS EXPERIMENT ANSWERS: does Windows tell us about every Adobe dialog (SHOW / DIALOGSTART) in time? Every
' dialog is therefore recorded with the first event that announced it (_announced). A dialog the rescan finds WITHOUT
' an event is counted «trap.unannounced»; if its event shows up afterwards it was only a race (the event was still in the
' queue: «trap.late-event-after-rescan»), otherwise it is a real miss. Compare the two counters in the scorecard.
Partial Public NotInheritable Class PdfV2SaveTrap

    ' True when the DESTROY event of the pending Save As was seen (set in OnWindowGone, read in CheckPending).
    Private _pendingDestroyed As Boolean

    ' hwnd -> when (PdfV2Log clock) its DIALOGSTART arrived. Noted only, see OnWindowAppeared.
    Private ReadOnly _dialogStartAt As New Dictionary(Of IntPtr, Long)()

    ' ── From the hub ───────────────────────────────────────────────────────────

    ' Called by the hub inside the hook callback (UI thread). Must be quick: anything long is posted. Boundary: log and swallow.
    Public Sub OnPdfV2Event(k_event As PdfV2WinEvent) Implements IPdfV2EventSink.OnPdfV2Event
        Try
            If _targetPath Is Nothing Then
                PdfV2Log.Count("trap.ignored.stopped")
                Return
            End If
            ' Paused and idle: nothing to do. Paused but busy: the pressed Save is followed to its end.
            If _paused AndAlso Not IsBusy Then
                PdfV2Log.Count("trap.ignored.paused")
                Return
            End If
            Select Case k_event.Kind
                Case PdfV2EventKind.ObjectShow, PdfV2EventKind.DialogStart
                    OnWindowAppeared(k_event)
                Case PdfV2EventKind.ObjectHide, PdfV2EventKind.ObjectDestroy
                    OnWindowGone(k_event)
                Case PdfV2EventKind.ObjectCreate
                    ' Written by the hub. A window at CREATE has no children and no title yet: nothing to decide.
                    PdfV2Log.Count("trap.seen.create")
                Case Else
                    ' Foreground / DialogEnd / geometry: counted by the hub. An alert whose text is not final yet is judged again
                    ' on the next event of ITS window (no deadline).
                    If _recheck.ContainsKey(k_event.Hwnd) Then RecheckOne(k_event.Hwnd)
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.OnPdfV2Event", ex)
        End Try
    End Sub

    ' A window was shown (or a standard dialog started). Reached from OnPdfV2Event (wrapped).
    Private Sub OnWindowAppeared(k_event As PdfV2WinEvent)
        Dim k_hwnd As IntPtr = k_event.Hwnd
        ' Top-level only. Tested on WS_CHILD, NOT GetParent: for an owned popup (every modal dialog) GetParent returns the
        ' OWNER, so a GetParent test would skip the very dialog.
        If (AdobeNativeMethods.GetWindowLongPtrSafe(k_hwnd, AdobeNativeMethods.GWL_STYLE).ToInt64() And AdobeNativeMethods.WS_CHILD) <> 0 Then
            PdfV2Log.Count("trap.skip.child-window")
            Return
        End If
        If Not String.Equals(AdobeNativeMethods.GetClass(k_hwnd), AdobeSaveDialogFilter.DialogClass, StringComparison.Ordinal) Then
            PdfV2Log.Count("trap.skip.not-dialog-class")
            Return
        End If
        Dim k_pid As Integer = AdobeNativeMethods.OwnerPid(k_hwnd)
        ' A dialog of a process that is neither Adobe nor followed: not ours, and not worth reading (GatherFacts asks every
        ' static of the dialog for its text, 2 s timeout each).
        If Not PdfV2Events.IsAdobePid(k_pid) AndAlso Not _pids.Contains(k_pid) Then
            PdfV2Log.Count("trap.skip.foreign-dialog")
            Return
        End If
        If k_event.Kind = PdfV2EventKind.DialogStart Then
            ' NOTED ONLY. At DIALOGSTART the dialog's children may not exist yet, and a Save As without its name box is
            ' CANCELLED: acting here could cancel a good save. The SHOW event is what acts (as the old trap did). This line
            ' answers «does Windows send DIALOGSTART for Adobe's dialogs, and before or after SHOW?».
            Dim k_shownAt As String = Nothing
            _dialogStartAt(k_hwnd) = k_event.ReceivedAtMs
            PdfV2Log.Count("trap.dialogstart.adobe-dialog")
            If _announced.TryGetValue(k_hwnd, k_shownAt) Then
                PdfV2Log.Count("trap.dialogstart.after-show")
                Tr($"DIALOGSTART for {PdfV2Log.Hex(k_hwnd)} came AFTER its announcement ({k_shownAt}); lag {k_event.LagMs} ms")
            Else
                Tr($"DIALOGSTART for {PdfV2Log.Hex(k_hwnd)} (lag {k_event.LagMs} ms) - noted, not acted on; waiting for SHOW")
            End If
            Return
        End If
        Announce(k_hwnd, k_event)
        If Not _pids.Contains(k_pid) Then RefreshPids($"{k_event.KindName} of {PdfV2Log.Hex(k_hwnd)}")
        RestartCloseQuiet($"{k_event.KindName} of {PdfV2Log.Hex(k_hwnd)}")
        Handle(k_hwnd, k_event.KindName)
    End Sub

    ' A window was hidden or destroyed. Reached from OnPdfV2Event (wrapped).
    Private Sub OnWindowGone(k_event As PdfV2WinEvent)
        Dim k_hwnd As IntPtr = k_event.Hwnd
        Dim k_destroyed As Boolean = k_event.Kind = PdfV2EventKind.ObjectDestroy
        If k_hwnd = _pending Then
            Tr($"{k_event.KindName} of the pending Save As {PdfV2Log.Hex(k_hwnd)} (lag {k_event.LagMs} ms)")
            ' MEASURED 09.12.2026: when the DESTROY event arrives IsWindow still answers True for a moment, so a state read
            ' took the dialog for «hidden» and the save was declared done 1 s later (the hidden-done deadline). DESTROY is
            ' itself the proof the window is gone.
            If k_destroyed Then _pendingDestroyed = True
            CheckPending(k_event.KindName & " of the pending dialog")
            Return
        End If
        If Not k_destroyed Then Return
        _dialogStartAt.Remove(k_hwnd)
        If _announced.Remove(k_hwnd) Then PdfV2Log.Count("trap.window-gone.announced")
        _recheck.Remove(k_hwnd)
        _lastText.Remove(k_hwnd)
        If Claims.Remove(k_hwnd) Then Tr($"claim of {PdfV2Log.Hex(k_hwnd)} dropped (window destroyed)")
        If _closeAttempts.ContainsKey(k_hwnd) Then
            PdfV2Log.Count("trap.close-prompt.destroyed")
            Tr($"the closing question {PdfV2Log.Hex(k_hwnd)} is gone (DESTROY, lag {k_event.LagMs} ms)")
            StartCloseQuiet(CloseAfterPromptMs, "closing question destroyed")
        End If
    End Sub

    ' Remembers which event announced a dialog first, and how a later one relates. Reached from OnWindowAppeared (wrapped).
    Private Sub Announce(k_hwnd As IntPtr, k_event As PdfV2WinEvent)
        Dim k_first As String = Nothing
        If _announced.TryGetValue(k_hwnd, k_first) Then
            If k_first.StartsWith("RESCAN", StringComparison.Ordinal) Then
                ' The rescan found it first, the event came after: a race, not a miss.
                PdfV2Log.Count("trap.late-event-after-rescan")
                Tr($"event {k_event.KindName} for {PdfV2Log.Hex(k_hwnd)} arrived AFTER the rescan found it ({k_first}); lag {k_event.LagMs} ms -> not a miss, a race")
                _announced(k_hwnd) = k_first & " + " & k_event.KindName & "@+" & k_event.ReceivedAtMs & "ms"
            Else
                PdfV2Log.Count("trap.announced.again." & k_event.KindName)
                Tr($"{k_event.KindName} for {PdfV2Log.Hex(k_hwnd)} also reported (first: {k_first})")
            End If
            Return
        End If
        _announced(k_hwnd) = $"{k_event.KindName}@+{k_event.ReceivedAtMs}ms"
        PdfV2Log.Count("trap.announced." & k_event.KindName)
        Tr($"dialog {PdfV2Log.Hex(k_hwnd)} announced by {k_event.KindName} (lag {k_event.LagMs} ms, thread {k_event.ThreadId})")
        Dim k_startAt As Long
        If _dialogStartAt.TryGetValue(k_hwnd, k_startAt) Then
            PdfV2Log.Count("trap.dialogstart.before-show")
            Tr($"  its DIALOGSTART had come {k_event.ReceivedAtMs - k_startAt} ms before this SHOW")
        End If
    End Sub

    ' ── Rescan: the one pass over the windows ──────────────────────────────────

    ' One EnumWindows pass over the dialogs of Adobe processes (and the followed ones): each is handled (handling is
    ' idempotent) and the ones no event announced are recorded. Called at defined moments, never on a period.
    ' k_expectEvents = False for start / resume: a dialog already open then was never going to send one.
    Private Sub Rescan(k_reason As String, Optional k_expectEvents As Boolean = True)
        If _targetPath Is Nothing Then Return
        Dim k_clock As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
        Dim k_found As New List(Of IntPtr)()
        AdobeNativeMethods.EnumWindows(
            Function(k_h, k_l)
                If Not String.Equals(AdobeNativeMethods.GetClass(k_h), AdobeSaveDialogFilter.DialogClass, StringComparison.Ordinal) Then Return True
                Dim k_pid As Integer = AdobeNativeMethods.OwnerPid(k_h)
                If PdfV2Events.IsAdobePid(k_pid) OrElse _pids.Contains(k_pid) Then k_found.Add(k_h)
                Return True
            End Function, IntPtr.Zero)
        PdfV2Log.Count("trap.rescan." & k_reason)
        PruneShared()
        Dim k_unannounced As Integer = 0
        For Each k_h As IntPtr In k_found
            If _announced.ContainsKey(k_h) Then Continue For
            _announced(k_h) = $"RESCAN({k_reason})@+{PdfV2Log.Elapsed()}ms"
            If k_expectEvents Then
                k_unannounced += 1
                PdfV2Log.Count("trap.unannounced")
                Report($"PDFV2 EVENT GAP: dialog {PdfV2Log.Hex(k_h)} «{AdobeNativeMethods.GetTitle(k_h)}» (pid {AdobeNativeMethods.OwnerPid(k_h)}) was found by the rescan «{k_reason}» " &
                       "but no SHOW / DIALOGSTART event had announced it (a race or a miss - see the scorecard).")
            Else
                PdfV2Log.Count("trap.found-preexisting")
                Tr($"dialog {PdfV2Log.Hex(k_h)} already open at {k_reason}: handled, no event expected")
            End If
            If Not _pids.Contains(AdobeNativeMethods.OwnerPid(k_h)) Then RefreshPids($"rescan {k_reason}")
            Handle(k_h, "rescan:" & k_reason)
        Next
        If k_found.Count > 0 Then
            Tr($"RESCAN «{k_reason}»: {k_found.Count} Adobe dialog(s) in {k_clock.ElapsedMilliseconds} ms, {k_unannounced} without an event; {StateBrief()}")
        End If
    End Sub

    ' Windows that no longer exist leave the shared tables. Reached from Rescan (wrapped).
    Private Sub PruneShared()
        For Each k_h As IntPtr In Claims.Keys.Where(Function(k_k) Not AdobeNativeMethods.IsWindow(k_k)).ToList()
            Claims.Remove(k_h)
        Next
        Dismissed.RemoveWhere(Function(k_k) Not AdobeNativeMethods.IsWindow(k_k))
        LeftToOperator.RemoveWhere(Function(k_k) Not AdobeNativeMethods.IsWindow(k_k))
        For Each k_h As IntPtr In ScriptAttempts.Keys.Where(Function(k_k) Not AdobeNativeMethods.IsWindow(k_k)).ToList()
            ScriptAttempts.Remove(k_h)
        Next
        For Each k_h As IntPtr In _announced.Keys.Where(Function(k_k) Not AdobeNativeMethods.IsWindow(k_k)).ToList()
            _announced.Remove(k_h)
        Next
    End Sub

    ' ── Deadlines ──────────────────────────────────────────────────────────────

    ' A deadline came due (UI thread, from the timer). Boundary: log and swallow.
    Private Sub OnDeadline(k_name As String)
        Try
            If _targetPath Is Nothing Then Return
            Select Case k_name
                Case DlCloseQuiet
                    OnCloseQuiet()
                Case DlCloseMax
                    OnCloseMax()
                Case Else
                    Tr($"deadline «{k_name}» came due and nobody knows it")
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.OnDeadline", ex)
        End Try
    End Sub


End Class
