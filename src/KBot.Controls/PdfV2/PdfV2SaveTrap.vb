Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' The Save As trap of PDFV2 (slice PDFV-01): the same job as <see cref="AdobeSaveTrap"/> -- take Adobe's «Save As» away
''' from the operator, write the document's own path into it, read it back, press Save, answer «replace?», answer
''' «save changes before closing?» with «No», press OK on the trapped script alerts, hide the script console, bring the
''' signing / PIN windows to the front -- but DRIVEN BY EVENTS, not by a 200 ms sweep.
'''
''' WHAT CHANGED against the old trap (the proposal of 09.12.2026):
'''  * ONE hub (<see cref="PdfV2Events"/>) delivers the window events of the whole process; the trap subscribes while it
'''    works and unsubscribes when it does not. No hook per Adobe pid, no pid-discovery timer: a dialog of an Adobe
'''    process that is not yet known makes the trap re-ask <see cref="PidSource"/> at that moment.
'''  * NO sweep timer. <see cref="PdfV2Deadlines"/> holds one-shot deadlines (hidden for 1 s = done, click retry, burst
'''    end, 20 s timeout) and the timer exists only while one waits.
'''  * A rescan (one EnumWindows pass) runs only at defined moments (start, resume, the blocking waits of closing) and LOGS
'''    every dialog the events did not deliver («MISS») -- that is how this experiment learns whether events alone are enough.
'''  * Everything is written to <see cref="PdfV2Log"/> with times and counters.
'''
''' WHAT DID NOT CHANGE: the rules (any doubt cancels the Save As; clicks are POSTED, never sent; messages, never
''' keystrokes; one Save As has exactly one owner among the running traps -- <see cref="Claims"/>, because every AcroPDF
''' control of the process is served by the same Acrobat broker).
''' </summary>
Partial Public NotInheritable Class PdfV2SaveTrap
    Implements IDisposable
    Implements IPdfV2EventSink

    ' ── Timings (the values to change for a manual test) ──
    ''' <summary>How many times one dialog may be pressed before it is cancelled.</summary>
    Public Const MaxPresses As Integer = 3
    ''' <summary>After this long with no new script box, the burst is over.</summary>
    Public Const ScriptBurstQuietMs As Integer = 3000
    ''' <summary>A script console that shows up within this long of a load opened itself and is hidden.</summary>
    Public Const ConsoleAfterLoadMs As Integer = 10000
    ''' <summary>While the document closes: how long with no Adobe dialog event counts as «nothing more will come» (see <c>WaitClosedAsync</c>).</summary>
    Public Const CloseQuietMs As Integer = 300
    ''' <summary>After the closing question's window is destroyed: the quiet time before the close counts as over.</summary>
    Public Const CloseAfterPromptMs As Integer = 600
    ''' <summary>How many times such an alert is looked at again.</summary>
    Public Const MaxRechecks As Integer = 6

    ' Deadline names (see PdfV2Deadlines).
    Private Const DlCloseQuiet As String = "close-quiet"
    Private Const DlCloseMax As String = "close-max"

    ''' <summary>Title prefixes of the alert boxes raised by the form's own scripts, one per Adobe interface language.</summary>
    Public Shared ReadOnly ScriptAlertTitles As String() = {"Warning: JavaScript Window", "Avertisment: Fereastr", "Adobe Acrobat"}
    ''' <summary>Titles of the windows of the signature itself (Adobe's signing window, the token's PIN window).</summary>
    Public Shared ReadOnly SigningDialogTitles As String() = {"Token Logon", "Signing", "Sign Document"}
    ''' <summary>Titles of Adobe's script console (English and Romanian).</summary>
    Public Shared ReadOnly ScriptConsoleTitles As String() = {"JavaScript Debugger", "Depanator JavaScript"}

    ' Every running trap of the process, and which trap a Save As was handed to. UI thread only: no lock.
    Private Shared ReadOnly Running As New List(Of PdfV2SaveTrap)()
    Private Shared ReadOnly Claims As New Dictionary(Of IntPtr, PdfV2SaveTrap)()
    ' Script windows already reported as hidden / left on screen, and the OK clicks per alert -- process-wide, so two
    ' traps never both press one box.
    Private Shared ReadOnly Dismissed As New HashSet(Of IntPtr)()
    Private Shared ReadOnly ScriptAttempts As New Dictionary(Of IntPtr, Integer)()
    Private Shared ReadOnly LeftToOperator As New HashSet(Of IntPtr)()
    Private Shared _lastScriptAlert As DateTime = DateTime.MinValue
    Private Shared _nextId As Integer

    Private ReadOnly _id As Integer
    Private ReadOnly _log As Action(Of String)
    Private ReadOnly _deadlines As PdfV2Deadlines
    Private ReadOnly _seen As New HashSet(Of IntPtr)()
    Private ReadOnly _fronted As New HashSet(Of IntPtr)()
    Private ReadOnly _answered As New HashSet(Of IntPtr)()
    ' hwnd -> «KIND@+ms» of the FIRST event that announced it (a dialog found without one is a MISS).
    Private ReadOnly _announced As New Dictionary(Of IntPtr, String)()
    ' Script alerts pressed (retry while still there) and alerts to judge again (text not readable yet).
    Private ReadOnly _recheck As New Dictionary(Of IntPtr, Integer)()
    Private ReadOnly _closeAttempts As New Dictionary(Of IntPtr, Integer)()

    Private _targetPath As String
    Private _pids As New List(Of Integer)()
    Private _subscribed As Boolean
    Private _paused As Boolean
    ' The Save As we pressed and are waiting on (IntPtr.Zero when idle).
    Private _pending As IntPtr = IntPtr.Zero
    Private _confirmed As Boolean
    Private _stampBefore As String
    ' The pressed Save As was seen hidden (not destroyed yet).
    Private _hidden As Boolean
    Private _presses As Integer
    Private _startedAt As DateTime = DateTime.MinValue
    Private _lastDialog As IntPtr = IntPtr.Zero
    ' The operator chooses where to save (slice 00EF-31 behaviour, kept).
    Private _choosing As IntPtr = IntPtr.Zero
    Private _chosenPath As String
    Private _syncContext As Threading.SynchronizationContext
    Private _closing As Boolean

    ''' <summary>The quiet time after the last script box, PER TRAP (the ActiveX viewer sets a shorter one).</summary>
    Public Property BurstQuietMs As Integer = ScriptBurstQuietMs

    ''' <summary>When set, a Save As is NOT written onto the document's own path: the function answers the path the operator chose, or Nothing.</summary>
    Public Property ChooseSavePath As Func(Of String, String)

    ''' <summary>Optional: re-asked when an Adobe dialog of an unknown process shows up, for the processes whose dialogs are trapped.</summary>
    Public Property PidSource As Func(Of IEnumerable(Of Integer))

    ''' <summary>Optional: True when this trap's viewer is on screen (decides who owns a Save As when the name matches nobody).</summary>
    Public Property IsOnScreen As Func(Of Boolean)

    ''' <summary>Raised on the UI thread the moment a Save As is taken over, before its name is written.</summary>
    Public Event Saving As Action
    ''' <summary>Raised on the UI thread after a trapped Save As closed. Argument = the target path.</summary>
    Public Event Saved As Action(Of String)
    ''' <summary>Raised on the UI thread when a Save As had to be cancelled. Argument = Romanian reason.</summary>
    Public Event Failed As Action(Of String)

    Public Sub New(k_log As Action(Of String))
        _log = k_log
        _nextId += 1
        _id = _nextId
        _deadlines = New PdfV2Deadlines($"Trap#{_id}")
        AddHandler _deadlines.Due, AddressOf OnDeadline
        PdfV2Log.Write($"Trap#{_id}", "created")
    End Sub

    Public ReadOnly Property SinkName As String Implements IPdfV2EventSink.SinkName
        Get
            Return $"Trap#{_id} {If(_targetPath Is Nothing, "(idle)", Path.GetFileName(_targetPath))}"
        End Get
    End Property

    ''' <summary>The path this trap forces (Nothing when stopped).</summary>
    Public ReadOnly Property TargetPath As String
        Get
            Return _targetPath
        End Get
    End Property

    ''' <summary>True while a Save we pressed has not finished (the file may be half written).</summary>
    Public ReadOnly Property IsBusy As Boolean
        Get
            Return _pending <> IntPtr.Zero
        End Get
    End Property

    ''' <summary>Started and not paused: this trap is watching right now.</summary>
    Public ReadOnly Property IsRunning As Boolean
        Get
            Return _targetPath IsNot Nothing AndAlso Not _paused
        End Get
    End Property

    ''' <summary>True between <see cref="Pause"/> and <see cref="[Resume]"/>.</summary>
    Public ReadOnly Property IsPaused As Boolean
        Get
            Return _paused
        End Get
    End Property

    ' The short form for the lines written at every step of a save (the full one is for start / stop / pause / resume): only what
    ' is not at rest.
    Private Function StateBrief() As String
        Return $"pend={PdfV2Log.Hex(_pending)} presses={_presses}" & If(_paused, " paused", "") & If(_confirmed, " confirmed", "") &
               If(_hidden, " hidden", "") & If(_closing, " closing", "") & $" dl=[{_deadlines.Describe()}]"
    End Function

    Private Sub Tr(k_line As String)
        PdfV2Log.Write($"Trap#{_id}", k_line)
    End Sub

    ' One line in pdfv2.log (no screen message) for every message or dialog the trap answers BY ITSELF (operator, 10.12.2026): the
    ' kind, the button, the file the trap works for, the dialog's title and text, and how it was pressed. Grep: «PRESSED».
    Private Sub LogPressed(k_kind As String, k_button As String, k_title As String, k_text As String, k_how As String)
        Dim k_file As String = If(_targetPath Is Nothing, "(none)", Path.GetFileName(_targetPath))
        Dim k_slug As String = k_kind.Split(" "c)(0).ToLowerInvariant()
        PdfV2Log.Count("trap.pressed." & k_slug)
        Tr($"PRESSED kind=«{k_kind}» button=«{k_button}» file=«{k_file}» window=«{k_title}» text=«{k_text}» how=«{k_how}» target=«{_targetPath}»")
        ' ALSO into K-BOT's own Adobe working log (adobe_preview.log, AdobeHostLog): the line stays there when PDFV2 replaces the old
        ' system. One line, the text cut at 300 characters.
        Dim k_short As String = If(k_text, "").Replace(vbCr, " ").Replace(vbLf, " ")
        If k_short.Length > 300 Then k_short = k_short.Substring(0, 300) & "..."
        AdobeHostLog.Write($"PDFV2 trap pressed: {k_kind}, button «{k_button}», file «{k_file}», window «{k_title}», text «{k_short}», how: {k_how}")
    End Sub

    ' The owner's log writes the sentence into pdfv2.log itself (REPORT:); written here only when nobody listens.
    Private Sub Report(k_line As String)
        _log?.Invoke(k_line)
        If _log Is Nothing Then Tr("REPORT: " & k_line)
    End Sub

    ' ── Lifecycle ──────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Stops watching while the viewer is off screen (no subscription, no deadline). Target, processes and claims
    ''' are kept for <see cref="[Resume]"/>. A Save already pressed is followed to its end first.
    ''' </summary>
    Public Sub Pause()
        Try
            Tr("Pause() called; " & StateBrief())
            If _paused Then Return
            _paused = True
            If _targetPath Is Nothing Then Return
            If IsBusy Then
                Report("PDFV2 trap: viewer left the screen - stopping after the save in progress.")
                Return
            End If
            HaltWatching("viewer off screen")
            Report("PDFV2 trap suspended (viewer not on screen).")
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.Pause", ex)
        End Try
    End Sub

    ''' <summary>Subscribes again when the viewer is back on screen, and rescans once (a dialog may have come while away).</summary>
    Public Sub [Resume]()
        Try
            Tr("Resume() called; " & StateBrief())
            If Not _paused Then Return
            _paused = False
            If _targetPath Is Nothing Then Return
            If Not _subscribed Then
                Subscribe()
                Rescan("resume", k_expectEvents:=False)
                Report("PDFV2 trap resumed (viewer on screen again).")
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.Resume", ex)
        End Try
    End Sub

    ' No subscription, no deadline; target, pids and claims untouched.
    Private Sub HaltWatching(k_why As String)
        _deadlines.CancelAll("halt: " & k_why)
        CompleteWaiters("halt: " & k_why)
        If _subscribed Then
            PdfV2Events.Unsubscribe(Me)
            _subscribed = False
        End If
        Tr($"HaltWatching ({k_why}) done")
    End Sub

    ' Reached from Start / Resume (wrapped).
    Private Sub Subscribe()
        If _subscribed Then Return
        PdfV2Events.Subscribe(Me)
        _subscribed = True
    End Sub

    ''' <summary>
    ''' Starts trapping the file dialogs of <paramref name="adobePids"/>, forcing <paramref name="targetPath"/>. Call from
    ''' the UI thread (the hooks need its message pump).
    ''' </summary>
    Public Sub Start(targetPath As String, adobePids As IEnumerable(Of Integer))
        Try
            Tr($"Start(target={targetPath}, pids=[{If(adobePids Is Nothing, "", String.Join(",", adobePids))}]) pidSource={PidSource IsNot Nothing} isOnScreen={IsOnScreen IsNot Nothing}")
            [Stop]()
            If String.IsNullOrWhiteSpace(targetPath) Then
                Tr("Start: empty target -> not started")
                Return
            End If
            _targetPath = targetPath
            _startedAt = DateTime.UtcNow
            _pids = If(adobePids Is Nothing, New List(Of Integer)(), New List(Of Integer)(adobePids))
            _pids.RemoveAll(Function(k_p) k_p <= 0)
            If _pids.Count = 0 AndAlso PidSource Is Nothing Then
                Report("PDFV2 trap did NOT start: no Adobe process identified.")
                Return
            End If
            If Not Running.Contains(Me) Then Running.Add(Me)
            If _paused Then
                Report($"PDFV2 trap armed, suspended (viewer not on screen). Target: {_targetPath}")
                Return
            End If
            Subscribe()
            Rescan("start", k_expectEvents:=False)
            Tr("Start done; " & StateBrief())
            Report($"PDFV2 trap started for {String.Join(", ", _pids)} (events, no sweep timer). Target: {_targetPath}")
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.Start", ex)
            Throw
        End Try
    End Sub

    ' Adds the pids PidSource reports now and did not report before. Reached from the event path / Rescan (wrapped).
    Private Sub RefreshPids(k_why As String)
        If PidSource Is Nothing Then Return
        Dim k_current As IEnumerable(Of Integer) = PidSource.Invoke()
        If k_current Is Nothing Then Return
        For Each k_pid As Integer In k_current
            If k_pid <= 0 OrElse _pids.Contains(k_pid) Then Continue For
            _pids.Add(k_pid)
            PdfV2Log.Count("trap.pid-added")
            Report($"PDFV2 trap: new Adobe process followed {k_pid} ({PdfV2Events.ProcessNameOf(k_pid)}), found by {k_why}.")
        Next
    End Sub

    ''' <summary>Stops trapping. Safe to call twice and when never started.</summary>
    Public Sub [Stop]()
        Try
            Tr("Stop() called; " & StateBrief())
            HaltWatching("stop")
            If _targetPath IsNot Nothing Then Report("PDFV2 trap stopped.")
            _seen.Clear()
            _fronted.Clear()
            _answered.Clear()
            _announced.Clear()
            _dialogStartAt.Clear()
            _lastText.Clear()
            _recheck.Clear()
            If _pending <> IntPtr.Zero AndAlso AdobeNativeMethods.IsWindow(_pending) Then
                ' An invisible modal dialog must not outlive the trap: Adobe would stay frozen.
                AdobeNativeMethods.PostMessage(_pending, AdobeNativeMethods.WM_COMMAND, New IntPtr(AdobeNativeMethods.IDCANCEL), IntPtr.Zero)
                PdfV2Log.Count("trap.saveas.cancelled-at-stop")
                LogPressed("save-as dialog", "Cancel", AdobeNativeMethods.ReadText(_pending), "the trap stopped while the Save As was still open", "WM_COMMAND IDCANCEL posted")
                Tr($"Stop: the pending Save As {PdfV2Log.Hex(_pending)} is cancelled")
            End If
            _pending = IntPtr.Zero
            _hidden = False
            _presses = 0
            _closing = False
            _closeAttempts.Clear()
            CompleteWaiters("stop")
            _targetPath = Nothing
            _pids.Clear()
            Running.Remove(Me)
            For Each k_h As IntPtr In Claims.Where(Function(k_kv) k_kv.Value Is Me).Select(Function(k_kv) k_kv.Key).ToList()
                Claims.Remove(k_h)
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.Stop", ex)
        End Try
    End Sub

    ''' <summary>
    ''' K-BOT is about to close the document this trap watches: Adobe's «save changes before closing?» for it is answered
    ''' «No». Call BEFORE the close is requested; a paused trap is resumed.
    ''' </summary>
    Public Sub BeginClose()
        Try
            If _targetPath Is Nothing Then Return
            _closing = True
            If _paused Then [Resume]()
            Report("PDFV2 trap: the document is closing - Adobe's «save changes?» will be answered «No».")
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.BeginClose", ex)
        End Try
    End Sub

    Private Function OnScreen() As Boolean
        Try
            Return IsOnScreen IsNot Nothing AndAlso IsOnScreen.Invoke()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.OnScreen", ex)
            Return False
        End Try
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        Try
            [Stop]()
            RemoveHandler _deadlines.Due, AddressOf OnDeadline
            _deadlines.Dispose()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.Dispose", ex)
        End Try
    End Sub

End Class
