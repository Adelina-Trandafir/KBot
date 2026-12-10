Option Strict On
Imports System.Linq
Imports System.Threading.Tasks
Imports KBot.Common

' The two waits of the PDFV2 trap (slice PDFV-01): «a save in progress must finish first» and «the document is closing:
' answer Adobe's question, then wait until nothing more comes». Part of PdfV2SaveTrap.
'
' The old trap BLOCKED the user interface for both (Sleep(50) + Application.DoEvents, up to 15 s), because the events and
' the timer could only be delivered by pumping the messages by hand. Here the caller AWAITS a task and the interface stays
' free: the events that already drive the trap complete it.
'
'  * WaitIdleAsync ends on the trap's own «save finished» / «save cancelled» (CheckPending). Fallback: one deadline.
'  * WaitClosedAsync ends after a QUIET time: no Adobe dialog event for CloseQuietMs, nothing saving, no closing question
'    on screen. The question's DESTROY event starts the shorter wait CloseAfterPromptMs. «Nothing came» cannot be
'    announced by an event, so the quiet time is a deadline; every event restarts it. Fallback: the cap «close-max».
'
' Every step is logged and counted (trap.wait-idle.*, trap.close-wait.*).
Partial Public NotInheritable Class PdfV2SaveTrap

    Private _idleWaiter As TaskCompletionSource(Of Boolean)
    Private _closeWaiter As TaskCompletionSource(Of Boolean)

    ''' <summary>True while a <see cref="WaitClosedAsync"/> is running.</summary>
    Private ReadOnly Property WaitingForClose As Boolean
        Get
            Return _closeWaiter IsNot Nothing
        End Get
    End Property

    ''' <summary>
    ''' Completes when the Save As we pressed has finished (True), or after <paramref name="k_timeoutMs"/> (False). Already
    ''' completed when no save is running.
    ''' </summary>
    Public Function WaitIdleAsync(k_timeoutMs As Integer) As Task(Of Boolean)
        Try
            If _targetPath Is Nothing OrElse Not IsBusy Then Return Task.FromResult(True)
            If _idleWaiter IsNot Nothing Then Return _idleWaiter.Task
            _idleWaiter = New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
            PdfV2Log.Count("trap.wait-idle.begin")
            Tr($"WaitIdleAsync({k_timeoutMs} ms): a save is running; the interface stays free, the end of the save completes the wait; " & StateBrief())
            ' No deadline of its own: the save ends by its events; a save that never ends is cancelled by CancelPendingSave / Stop.
            Return _idleWaiter.Task
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.WaitIdleAsync", ex)
            Return Task.FromResult(False)
        End Try
    End Function

    ''' <summary>
    ''' Call after <see cref="BeginClose"/> and after the close was requested. Completes (True) when Adobe has nothing more to
    ''' ask: no dialog event for <paramref name="k_minQuietMs"/>, no save running, no closing question on screen. False
    ''' after the cap (<see cref="AdobeWindowTeardown.MaxExtendedWaitMs"/>).
    ''' </summary>
    Public Function WaitClosedAsync(k_minQuietMs As Integer) As Task(Of Boolean)
        Try
            If _targetPath Is Nothing OrElse Not _closing Then Return Task.FromResult(True)
            If _closeWaiter IsNot Nothing Then Return _closeWaiter.Task
            _closeWaiter = New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
            PdfV2Log.Count("trap.close-wait.begin")
            Tr($"WaitClosedAsync(quiet {k_minQuietMs} ms, cap {AdobeWindowTeardown.MaxExtendedWaitMs} ms); " & StateBrief())
            _deadlines.Arm(DlCloseMax, AdobeWindowTeardown.MaxExtendedWaitMs)
            ' One look at the windows that exist NOW (a question may have come before we subscribed to its event).
            Rescan("close-begin")
            If Not IsBusy AndAlso Not ClosingQuestionOpen() Then
                _deadlines.Arm(DlCloseQuiet, k_minQuietMs)
            Else
                Tr("close wait: not quiet yet (" & If(IsBusy, "a save is running", "a closing question is on screen") & ") - its end starts the quiet time")
            End If
            Return _closeWaiter.Task
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.WaitClosedAsync", ex)
            Return Task.FromResult(False)
        End Try
    End Function

    ' A closing question that is on screen (its window still exists).
    Private Function ClosingQuestionOpen() As Boolean
        Return _closeAttempts.Any(Function(k_kv) AdobeNativeMethods.IsWindow(k_kv.Key))
    End Function

    ' Starts (or restarts) the quiet time of a close wait that is running. Reached from the events (wrapped).
    Private Sub StartCloseQuiet(k_ms As Integer, k_why As String)
        If _closeWaiter Is Nothing Then Return
        Tr($"close wait: quiet time {k_ms} ms starts ({k_why})")
        _deadlines.Arm(DlCloseQuiet, k_ms)
    End Sub

    ' Any Adobe dialog event during a close restarts the quiet time.
    Private Sub RestartCloseQuiet(k_why As String)
        If _closeWaiter Is Nothing Then Return
        PdfV2Log.Count("trap.close-wait.restarted")
        _deadlines.Arm(DlCloseQuiet, CloseQuietMs)
    End Sub

    ' A closing question is being answered: the close is not quiet until it is gone.
    Private Sub HoldCloseQuiet(k_why As String)
        If _closeWaiter Is Nothing Then Return
        Tr($"close wait: quiet time held back ({k_why})")
        _deadlines.Cancel(DlCloseQuiet)
    End Sub

    ' The pressed Save is over (finished or cancelled). Reached from CheckPending (wrapped).
    Private Sub OnBusyEnded(k_why As String)
        If _idleWaiter IsNot Nothing Then CompleteIdle(True, k_why)
        If _closeWaiter IsNot Nothing Then StartCloseQuiet(CloseQuietMs, "a save ended while closing: " & k_why)
    End Sub

    ' Deadline «close-quiet»: look once more, then decide.
    Private Sub OnCloseQuiet()
        If _closeWaiter Is Nothing Then Return
        Rescan("close-quiet")
        If IsBusy Then
            Tr("close wait: quiet time passed but a save is running - its end restarts the quiet time")
            Return
        End If
        If ClosingQuestionOpen() Then
            Tr("close wait: quiet time passed but a closing question is on screen - its end restarts the quiet time")
            Return
        End If
        CompleteClose(True, "quiet")
    End Sub

    ' Deadline «close-max»: the cap.
    Private Sub OnCloseMax()
        If _closeWaiter Is Nothing Then Return
        PdfV2Log.Count("trap.close-wait.timeout")
        Report("PDFV2 WARNING: Adobe's closing did not settle in time; going on.")
        CompleteClose(False, "cap")
    End Sub

    Private Sub CompleteIdle(k_result As Boolean, k_why As String)
        Dim k_waiter As TaskCompletionSource(Of Boolean) = _idleWaiter
        If k_waiter Is Nothing Then Return
        _idleWaiter = Nothing
        PdfV2Log.Count("trap.wait-idle.done")
        Tr($"WaitIdleAsync completed ({If(k_result, "idle", "NOT idle")}): {k_why}")
        k_waiter.TrySetResult(k_result)
    End Sub

    Private Sub CompleteClose(k_result As Boolean, k_why As String)
        Dim k_waiter As TaskCompletionSource(Of Boolean) = _closeWaiter
        If k_waiter Is Nothing Then Return
        _closeWaiter = Nothing
        _deadlines.Cancel(DlCloseQuiet)
        _deadlines.Cancel(DlCloseMax)
        PdfV2Log.Count("trap.close-wait.done")
        Tr($"WaitClosedAsync completed ({If(k_result, "settled", "NOT settled")}): {k_why}")
        k_waiter.TrySetResult(k_result)
    End Sub

    ' Stop / halt: nobody is left to complete the waits, so they end now (the caller goes on).
    Private Sub CompleteWaiters(k_why As String)
        CompleteIdle(True, k_why)
        CompleteClose(True, k_why)
    End Sub

End Class
