Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>How an attempt to host a document ended.</summary>
Public Enum AdobeHostStatus
    ''' <summary>The window was found and is now a child of the host panel.</summary>
    Hosted = 0
    ''' <summary>No Adobe executable on this machine.</summary>
    AdobeMissing = 1
    ''' <summary>Adobe could not be started at all.</summary>
    LaunchFailed = 2
    ''' <summary>Adobe started but no matching window appeared before the timeout.</summary>
    WindowNotFound = 3
    ''' <summary>The document was cancelled/replaced while we were waiting.</summary>
    Superseded = 4
    ''' <summary>Something else went wrong; the message carries the detail.</summary>
    Failed = 5
End Enum

''' <summary>The status plus the Romanian sentence the operator should see.</summary>
Public NotInheritable Class AdobeHostResult

    Public ReadOnly Property Status As AdobeHostStatus
    ''' <summary>Operator-facing, Romanian, already usable as a label. Empty on success.</summary>
    Public ReadOnly Property Message As String
    ''' <summary>The profile that was actually applied (Nothing when nothing was hosted).</summary>
    Public ReadOnly Property Choice As AdobeProfileChoice
    ''' <summary>Milliseconds from launch to embedded — 0 when nothing was hosted.</summary>
    Public ReadOnly Property ElapsedMs As Integer
    ''' <summary>How the window was identified. <see cref="AdobeCaptureMatch.ByTitle"/> means foreign.</summary>
    Public ReadOnly Property Match As AdobeCaptureMatch

    Public Sub New(status As AdobeHostStatus, message As String, choice As AdobeProfileChoice,
                   Optional elapsedMs As Integer = 0,
                   Optional match As AdobeCaptureMatch = AdobeCaptureMatch.None)
        Me.Status = status
        Me.Message = If(message, "")
        Me.Choice = choice
        Me.ElapsedMs = elapsedMs
        Me.Match = match
    End Sub

    Public ReadOnly Property Succeeded As Boolean
        Get
            Return Status = AdobeHostStatus.Hosted
        End Get
    End Property

End Class

''' <summary>
''' Hosts an Adobe window inside a panel.
'''
''' This is the shared engine of slice 0024: <c>ReaderHostPreview</c> and <c>DdfFisierPreview</c>
''' (KBot.App) drive it.
'''
''' PASS 03 CHANGED THE TWO THINGS THAT WERE ACTUALLY BROKEN:
'''  * the window is found by PROCESS ID and while still INVISIBLE, then hidden before anyone can
'''    see it — see <see cref="AdobeWindowCapture"/>;
'''  * teardown DROPS the window instead of handing it back. The old code restored the original
'''    style and re-parented to the desktop, which is how a stray Adobe window with a taskbar button
'''    survived every document change — see <see cref="AdobeWindowTeardown"/>.
'''
''' NO POSITIONING, NO HIDING (slice 0078-05, operator 29.09.2026). The window simply fills the
''' panel. The measured profiles (clipping the toolbar band off the top, pulling the window left,
''' «/A toolbar=0&amp;navpanes=0», hiding the floating badge) are gone from this class: Adobe
''' remembers the size and chrome of the window it closes, so the operator's own Adobe kept the
''' K-BOT layout after K-BOT was closed. The toolbars are hidden by Adobe's own Read Mode instead
''' (Ctrl+H, sent once when the page is laid out -- see <see cref="ArmReadMode"/>), which is a
''' state of the open document only and dies with it.
'''
''' WHAT THIS CLASS DELIBERATELY DOES NOT DO: it never writes <c>bEnableAv2</c>, or any other Adobe
''' preference. The single, documented exception (slice 0078) is <see cref="AdobePrefs"/>: the
''' standard Windows «Save As» dialog, written only when a SIGNING session starts, never by this class.
'''
''' <para><b>DEPRECATED (slice PDF01-01 / PDF01-02, operator 10.12.2026):</b> the hosted window is no longer offered. The application
''' shows PDFs through <see cref="PdfV2Viewer"/>; only the benches can still force this engine.</para>
''' </summary>
Public NotInheritable Class AdobeReaderHost
    Implements IDisposable

    Private ReadOnly _host As IHostSurface
    Private ReadOnly _log As Action(Of String)
    Private ReadOnly _capture As AdobeWindowCapture
    Private ReadOnly _teardown As AdobeWindowTeardown
    ' Slice 0078-05: the opt-in last release at the size of the screen (RestoreScreenSizeOnExit).
    Private ReadOnly _screenRelease As AdobeScreenRelease
    ' The hosted window's style before it became a child -- only the screen release writes it back.
    Private _originalStyle As Long
    ' The K-BOT window holding the panel, watched for its closing (RestoreScreenSizeOnExit).
    Private _closingForm As Form
    Private ReadOnly _launcher As IAdobeLauncher
    Private ReadOnly _hook As AdobeCreationHook
    ' Slice 0078-02: forces Adobe's «Save As» onto the hosted document's own path.
    Private ReadOnly _saveTrap As AdobeSaveTrap
    ' Slice ADB0-01: Adobe takes no input while a save is handled.
    Private ReadOnly _saveLock As AdobeSaveLock
    ' The document hosted right now -- the ONLY path the save trap may ever force.
    Private _hostedPath As String
    ' Slice 0078-12: the script windows (errors, messages, console) of the document hosted now, and
    ' whether any arrived since the summary was last written to the working log.
    Private ReadOnly _scriptMonitor As New AdobeScriptMonitor()
    Private _scriptSummaryDue As Boolean
    ' Slice 0078-12: this host opened a recording in AcroPdfTraceLog for the document being opened.
    Private _traceOpen As Boolean
    Private _product As AdobeProductInfo

    ' Every process id THIS host started. A PID outside this set is never killed.
    Private ReadOnly _launchedPids As New HashSet(Of Integer)()

    Private _hostedWindow As IntPtr = IntPtr.Zero
    Private _hostedPid As Integer = 0
    Private _startedPid As Integer = 0
    ' A newer ShowDocument invalidates an in-flight one.
    Private _generation As Integer = 0
    ' Slice 0078-07/08: notices Adobe resizing the hosted window by itself, and Adobe going quiet
    ' (see AdobeWindowWatcher).
    Private ReadOnly _windowWatcher As New AdobeWindowWatcher()
    ' Slice 0078-08: DocumentReady was raised for the document hosted now.
    Private _documentReady As Boolean
    ' Slice 0078-08: the latest a DocumentReady may come after hosting -- a safety net, so a document
    ' Adobe never finishes (an error box, a window that closed) cannot keep the trees locked.
    Private ReadOnly _readyDeadline As New System.Windows.Forms.Timer()
    Private Const ReadyDeadlineMs As Integer = 60000
    ' When K-BOT put the window back after Adobe changed it; too many in a short time = a fight.
    Private ReadOnly _sizeFixes As New List(Of DateTime)()
    Private _sizeWatchGaveUp As Boolean
    Private Const SizeFixLimit As Integer = 5
    Private Const SizeFixWindowMs As Integer = 3000

    Public Sub New(hostPanel As Control, log As Action(Of String))
        Me.New(New ControlHostSurface(hostPanel), log, Nothing, Nothing)
    End Sub

    ''' <summary>Full constructor — the seams default to the real ones. Tests pass fakes.</summary>
    Public Sub New(host As IHostSurface, log As Action(Of String),
                   Optional windows As INativeWindows = Nothing,
                   Optional launcher As IAdobeLauncher = Nothing)
        If host Is Nothing Then Throw New ArgumentNullException(NameOf(host))
        _host = host
        _log = log
        _launcher = If(launcher, ProcessAdobeLauncher.Instance)
        _capture = New AdobeWindowCapture(windows)
        _teardown = New AdobeWindowTeardown(windows, _launcher)
        _screenRelease = New AdobeScreenRelease(windows, _launcher)
        _hook = New AdobeCreationHook(AddressOf Report)
        _saveTrap = New AdobeSaveTrap(AddressOf Report)
        ' Slice 0078-12: writes to acropdf_trace.log too, but only while the trace switch is on AND
        ' this host has a recording open (BeginTrace) -- otherwise it writes nothing, as before.
        _saveTrap.Traced = True
        _saveLock = New AdobeSaveLock(Function() _host.Handle, AddressOf Report)
        AddHandler _saveTrap.Saving, AddressOf OnTrapSaving
        AddHandler _saveTrap.Saved, AddressOf OnTrapSaved
        AddHandler _saveTrap.Failed, AddressOf OnTrapFailed
        AddHandler _saveTrap.ScriptBurstEnded, AddressOf OnScriptBurstEnded
        AddHandler _saveTrap.ScriptAlertSeen, AddressOf OnScriptAlertSeen
        _readModeTimer.Interval = ReadModeTickMs
        AddHandler _readModeTimer.Tick, AddressOf OnReadModeTick
        AddHandler _windowWatcher.HostedWindowMoved, AddressOf OnAdobeResized
        AddHandler _windowWatcher.Quiet, AddressOf OnAdobeQuiet
        AddHandler _windowWatcher.HostedWindowClosed, AddressOf OnHostedWindowClosed
        _readyDeadline.Interval = ReadyDeadlineMs
        AddHandler _readyDeadline.Tick, AddressOf OnReadyDeadline
    End Sub

    ''' <summary>
    ''' Slice 0078-08: raised (UI thread) ONCE per hosted document, when Adobe has finished opening
    ''' it: the page is laid out, no script messages are running, the keys K-BOT sends on opening
    ''' (Ctrl+H, Ctrl+2) are sent or given up, and none of Adobe's windows changed for
    ''' <see cref="AdobeWindowWatcher.QuietMs"/>. At the latest <see cref="ReadyDeadlineMs"/> after
    ''' hosting (logged). Not raised when the document is released first (<see cref="Detach"/>).
    ''' </summary>
    Public Event DocumentReady As Action

    ''' <summary>Slice 0078-08: DocumentReady was already raised for the document hosted now.</summary>
    Public ReadOnly Property IsDocumentReady As Boolean
        Get
            Return IsHosting AndAlso _documentReady
        End Get
    End Property

    ''' <summary>
    ''' Slice 0078: raised (UI thread) after Adobe saved the hosted document through a trapped
    ''' «Save As». Argument = the document path. The file may still be settling on disk -- with a
    ''' signature, Adobe writes it only AFTER the dialog (and the token's PIN) is done.
    ''' </summary>
    Public Event DocumentSaved As Action(Of String)

    ''' <summary>Slice 0078: raised (UI thread) when a «Save As» had to be cancelled. Argument = Romanian reason.</summary>
    Public Event SaveTrapFailed As Action(Of String)

    ''' <summary>
    ''' Slice 0078-12: raised (UI thread) for every script window of Adobe the trap met while this
    ''' host holds a document: an error alert it pressed OK on, a message it left to the operator,
    ''' the JavaScript Debugger console it hid. After <see cref="ScriptMonitor"/> recorded it.
    ''' </summary>
    Public Event ScriptAlertSeen As Action(Of AdobeScriptAlert)

    ''' <summary>
    ''' Slice 0078-12: the script windows of the document hosted now (cleared at every document).
    ''' <see cref="AdobeScriptMonitor.Summary"/> goes to the working log when the document is open
    ''' and when it is let go.
    ''' </summary>
    Public ReadOnly Property ScriptMonitor As AdobeScriptMonitor
        Get
            Return _scriptMonitor
        End Get
    End Property

    ''' <summary>
    ''' Slice 0078-12: the Adobe this host launched for the last document (Nothing before the first
    ''' one). <see cref="AdobeProductInfo.IsBefore2024"/> tells the older Acrobat from the 2024 line.
    ''' </summary>
    Public ReadOnly Property AdobeProduct As AdobeProductInfo
        Get
            Return _product
        End Get
    End Property

    ' Trap event, UI thread: tally it and pass it on. UI boundary: log and swallow.
    Private Sub OnScriptAlertSeen(k_alert As AdobeScriptAlert)
        Try
            _scriptSummaryDue = True
            _scriptMonitor.Record(k_alert)
            RaiseEvent ScriptAlertSeen(k_alert)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnScriptAlertSeen", ex)
        End Try
    End Sub

    ' One line in the working log: what script windows this document gave. Called when the document
    ' is open and (only when something came since) when it is let go.
    Private Sub ReportScriptSummary(k_when As String)
        Report($"Mesaje de script Adobe {k_when}: {_scriptMonitor.Summary()}.")
        _scriptSummaryDue = False
    End Sub

    ' ── Trace (slice 0078-12) ───────────────────────────────────────────────────
    ' The hosted window writes to the same acropdf_trace.log as the ActiveX surface, under the source
    ' «AdobeReaderHost» (and «SaveTrap#n»). Nothing is written unless AcroPdfTraceLog.SwitchedOn.

    Private Sub BeginTrace(k_what As String)
        If Not AcroPdfTraceLog.SwitchedOn Then Return
        AcroPdfTraceLog.BeginSession("AdobeReaderHost", k_what)
        _traceOpen = True
    End Sub

    Private Sub EndTrace(k_reason As String)
        If Not _traceOpen Then Return
        _traceOpen = False
        AcroPdfTraceLog.EndSession("AdobeReaderHost", k_reason)
    End Sub

    ' The window tree of the hosted Adobe, only when the trace is writing (the walk is not free).
    Private Sub TraceTree(k_when As String)
        If Not AcroPdfTraceLog.Enabled OrElse _hostedWindow = IntPtr.Zero Then Return
        AcroPdfTraceLog.WriteBlock("AdobeReaderHost", $"Hosted window tree {k_when} (hwnd {AcroPdfTraceLog.Hex(_hostedWindow)}, pid {_hostedPid}):",
            AdobeWindowProbe.Walk(_hostedWindow, _host.Handle, 8).Select(Function(k_n) AdobeWindowProbe.DescribeNode(k_n)))
    End Sub

    ''' <summary>
    ''' Slice 0078: while True, every file dialog of the hosted Adobe is filled with the HOSTED
    ''' document's own path and confirmed, off screen (see <see cref="AdobeSaveTrap"/>). The target
    ''' is never a separate property: it cannot differ from the file actually on screen. Takes
    ''' effect immediately when a document is hosted, otherwise with the next one.
    ''' </summary>
    Public Property SaveTrapEnabled As Boolean
        Get
            Return _saveTrapEnabled
        End Get
        Set(value As Boolean)
            _saveTrapEnabled = value
            If value Then
                StartSaveTrap()
            Else
                _saveTrap.Stop()
            End If
        End Set
    End Property
    Private _saveTrapEnabled As Boolean

    ''' <summary>Slice 00EF-31: see <see cref="AdobeSaveTrap.ChooseSavePath"/> (the operator picks where a save goes).</summary>
    Public Property ChooseSavePath As Func(Of String, String)
        Get
            Return _saveTrap.ChooseSavePath
        End Get
        Set(value As Func(Of String, String))
            _saveTrap.ChooseSavePath = value
        End Set
    End Property

    ''' <summary>
    ''' Slice 0078-05: send Adobe's Read Mode (Ctrl+H) once the document is laid out, so the toolbars
    ''' are hidden by Adobe itself. True by default; the bench may switch it off.
    ''' </summary>
    Public Property ReadModeEnabled As Boolean = True

    ''' <summary>
    ''' Slice 0078-13: with Read Mode, also send F8 (no Ctrl) -- Acrobat's toggle for the right-hand
    ''' toolbar. True by default; the older-Adobe bench may switch it off to compare. F8 TOGGLES.
    ''' </summary>
    Public Property HideRightPaneEnabled As Boolean = True

    ''' <summary>The document hosted right now, or Nothing.</summary>
    Public ReadOnly Property HostedPath As String
        Get
            Return _hostedPath
        End Get
    End Property

    ''' <summary>
    ''' True while a Save pressed by the trap has not finished (slice 0078-05, for the bench: the
    ''' document must not be released while Adobe may still be writing it).
    ''' </summary>
    Public ReadOnly Property IsSaving As Boolean
        Get
            Return _saveTrap.IsBusy
        End Get
    End Property

    ' Starts the trap on the current document, when there is one. Wrapped: called from a setter.
    Private Sub StartSaveTrap()
        Try
            If Not _saveTrapEnabled OrElse Not IsHosting OrElse String.IsNullOrEmpty(_hostedPath) Then Return
            ' Slice 0078-10: armed paused when the panel is off screen (no timer for a viewer nobody sees).
            WatchScreenState()
            If PanelShown() Then _saveTrap.Resume() Else _saveTrap.Pause()
            _saveTrap.Start(_hostedPath, HostedPids())
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.StartSaveTrap", ex)
        End Try
    End Sub

    ' ── On screen / off screen (slice 0078-10) ───────────────────────────────────
    '
    ' Same rule as the ActiveX viewer (operator, 23.09.2026): the trap's timer and hooks stop while
    ' the panel is not on screen -- another page of the view, another view, or the form minimised --
    ' and start again when it is back. The window watch and the key timers are short-lived or
    ' event-driven and are left alone.

    Private _screenPanel As Control
    Private _screenForm As Form

    Private Function PanelShown() As Boolean
        Dim surface As ControlHostSurface = TryCast(_host, ControlHostSurface)
        If surface Is Nothing Then Return True
        If Not surface.Control.Visible Then Return False
        Dim form As Form = surface.Control.TopLevelForm()
        Return form Is Nothing OrElse form.WindowState <> FormWindowState.Minimized
    End Function

    ' Reached from StartSaveTrap (wrapped).
    Private Sub WatchScreenState()
        Dim panel As Control = TryCast(_host, ControlHostSurface)?.Control
        If panel IsNot _screenPanel Then
            UnwatchScreenState()
            _screenPanel = panel
            If panel IsNot Nothing Then
                AddHandler panel.VisibleChanged, AddressOf OnScreenStateChanged
                AddHandler panel.ParentChanged, AddressOf OnScreenStateChanged
            End If
        End If
        Dim form As Form = panel?.TopLevelForm()
        If form IsNot _screenForm Then
            If _screenForm IsNot Nothing Then RemoveHandler _screenForm.Resize, AddressOf OnScreenStateChanged
            _screenForm = form
            If form IsNot Nothing Then AddHandler form.Resize, AddressOf OnScreenStateChanged
        End If
    End Sub

    Private Sub UnwatchScreenState()
        If _screenPanel IsNot Nothing Then
            RemoveHandler _screenPanel.VisibleChanged, AddressOf OnScreenStateChanged
            RemoveHandler _screenPanel.ParentChanged, AddressOf OnScreenStateChanged
            _screenPanel = Nothing
        End If
        If _screenForm IsNot Nothing Then
            RemoveHandler _screenForm.Resize, AddressOf OnScreenStateChanged
            _screenForm = Nothing
        End If
    End Sub

    ' UI event (panel visibility, parent, form resize): log and swallow.
    Private Sub OnScreenStateChanged(sender As Object, e As EventArgs)
        Try
            WatchScreenState()
            Dim shown As Boolean = PanelShown()
            If shown AndAlso _saveTrap.IsPaused Then
                _saveTrap.Resume()
            ElseIf Not shown AndAlso Not _saveTrap.IsPaused Then
                _saveTrap.Pause()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnScreenStateChanged", ex)
        End Try
    End Sub

    Private Function HostedPids() As List(Of Integer)
        Dim pids As New List(Of Integer)()
        If _hostedPid <> 0 Then pids.Add(_hostedPid)
        If _startedPid <> 0 AndAlso Not pids.Contains(_startedPid) Then pids.Add(_startedPid)
        Return pids
    End Function

    ''' <summary>Slice ADB0-04: the document is being closed or replaced: the panel takes input again.</summary>
    Public Sub ReleaseSaveLock(Optional k_reason As String = Nothing)
        _saveLock.Release(k_reason)
    End Sub

    ''' <summary>Slice ADB0-02, for the bench: locks Adobe by hand, with no save running.</summary>
    Public Sub EngageSaveLock()
        _saveLock.Engage()
    End Sub

    ' Trap events arrive on the UI thread (hook + WinForms timer); forwarded as they are.
    Private Sub OnTrapSaving()
        _saveLock.Engage()
    End Sub

    Private Sub OnTrapSaved(path As String)
        Try
            _saveLock.Engage()   ' slice ADB0-04: the document is saved; nothing more reaches it
            RaiseEvent DocumentSaved(path)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnTrapSaved", ex)
        End Try
    End Sub

    Private Sub OnTrapFailed(reason As String)
        Try
            _saveLock.Release("salvarea a fost oprită")
            RaiseEvent SaveTrapFailed(reason)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnTrapFailed", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Whether «/n» is used. <see cref="AdobeNewInstanceMode.Auto"/> = yes: a process of K-BOT's own,
    ''' so the window reparented is never one the operator opened.
    ''' </summary>
    Public Property NewInstanceMode As AdobeNewInstanceMode = AdobeNewInstanceMode.Auto

    ''' <summary>Capture and teardown knobs. Never Nothing; assigning Nothing restores the defaults.</summary>
    Public Property Options As AdobeHostOptions
        Get
            Return _options
        End Get
        Set(value As AdobeHostOptions)
            _options = If(value, New AdobeHostOptions())
        End Set
    End Property
    Private _options As New AdobeHostOptions()

    ''' <summary>The window hosted right now, or IntPtr.Zero.</summary>
    Public ReadOnly Property HostedWindow As IntPtr
        Get
            Return _hostedWindow
        End Get
    End Property

    ''' <summary>The process that owns the hosted window, or 0.</summary>
    Public ReadOnly Property HostedPid As Integer
        Get
            Return _hostedPid
        End Get
    End Property

    Public ReadOnly Property IsHosting As Boolean
        Get
            Return _hostedWindow <> IntPtr.Zero
        End Get
    End Property

    ''' <summary>The Adobe executable, resolved once per call (Nothing when not installed).</summary>
    Public Shared Function ResolveAdobePath() As String
        Return AdobeWindowHosting.ResolveAdobePath()
    End Function

    ''' <summary>
    ''' Opens <paramref name="pdfPath"/> and embeds its window. Every failure path returns a result
    ''' carrying a Romanian sentence the caller can put on screen — never an exception, never a
    ''' silent grey rectangle (§6 of the slice brief).
    ''' </summary>
    Public Async Function ShowDocumentAsync(pdfPath As String) As Task(Of AdobeHostResult)
        Try
            Detach()
            _generation += 1
            Dim gen As Integer = _generation

            If String.IsNullOrWhiteSpace(pdfPath) OrElse Not File.Exists(pdfPath) Then
                Return New AdobeHostResult(AdobeHostStatus.Failed,
                                           "Documentul nu există pe disc.", Nothing)
            End If

            ' Slice 0078-12: a new document starts a new tally (the previous summary was written by Detach).
            _scriptMonitor.Reset()
            _scriptSummaryDue = False

            Dim adobePath As String = _launcher.ResolvePath()
            _product = AdobeProductInfo.Read(adobePath)
            BeginTrace($"hosted window: {Path.GetFileName(pdfPath)} -- {_product.Describe()}")
            Report("Adobe: " & _product.Describe())
            If String.IsNullOrEmpty(adobePath) Then
                EndTrace("Adobe not installed")
                Report("Adobe Reader/Acrobat nu a fost găsit pe această mașină.")
                ' Deliberately NO fallback to the default handler: these are LiveCycle/XFA documents
                ' and no other product renders them — a "helpful" fallback would show a broken page.
                Return New AdobeHostResult(AdobeHostStatus.AdobeMissing,
                                           "Nu am găsit niciun produs Adobe instalat. Documentul nu poate fi afișat.",
                                           Nothing)
            End If

            Return Await LaunchAndHostAsync(adobePath, pdfPath, gen)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.ShowDocumentAsync", ex)
            Return New AdobeHostResult(AdobeHostStatus.Failed,
                                       "Documentul nu a putut fi afișat. Detalii în jurnalul de erori.", Nothing)
        End Try
    End Function

    ' One launch + embed cycle. Reached only from ShowDocumentAsync (wrapped) -- transitive coverage.
    Private Async Function LaunchAndHostAsync(adobePath As String, pdfPath As String, gen As Integer) As Task(Of AdobeHostResult)
        ' «/n» + «/s» and the file, nothing else: no /A open parameters (they hid toolbars and panes).
        Dim newInstance As Boolean = NewInstanceMode <> AdobeNewInstanceMode.Nu
        ' Extra switches go BEFORE the file name, like every other one -- Adobe ignores anything after it.
        Dim extras As String = If(String.IsNullOrWhiteSpace(_options.ExtraArgs), "", _options.ExtraArgs.Trim() & " ")
        Dim args As String = If(newInstance, "/n ", "") & "/s " & extras & """" & pdfPath & """"
        Report($"Pornesc Adobe: {Path.GetFileName(adobePath)} {args}")
        Report("  " & _options.Describe())

        Dim pid As Integer
        Try
            pid = _launcher.Start(adobePath, args)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.LaunchAndHostAsync.Start", ex)
            EndTrace("launch failed: " & ex.Message)
            Return New AdobeHostResult(AdobeHostStatus.LaunchFailed,
                                       "Adobe nu a putut fi pornit. Detalii în jurnalul de erori.", Nothing)
        End Try

        _startedPid = pid
        If pid > 0 Then _launchedPids.Add(pid)

        ' The early catch, when it is switched on. Installed from THIS (UI) thread by contract.
        If _options.UseCreationHook Then _hook.Install(pid)

        ' The window is identified by the DOCUMENT NAME, and the PID only decides whether the match
        ' is labelled «ours» or «foreign»: Adobe hands the document to a running instance on EVERY
        ' launch, «/n» included, so a PID-strict search finds nothing.
        Dim opts As AdobeHostOptions = _options.Clone()
        Dim baseName As String = Path.GetFileNameWithoutExtension(pdfPath)
        Dim caught As AdobeCaptureResult =
            Await Task.Run(Function() _capture.Find(pid, baseName, opts)).ConfigureAwait(True)

        If _options.UseCreationHook Then _hook.Remove()

        If gen <> _generation Then
            ' A newer document took over while we waited. Ours must not be left running.
            AbandonLaunched(pid)
            EndTrace("superseded by a newer document before the window was found")
            Return New AdobeHostResult(AdobeHostStatus.Superseded, "", Nothing)
        End If

        If Not caught.Found Then
            Report($"Fereastra Adobe nu a apărut în {opts.FindTimeoutMs \ 1000} secunde.")
            EndTrace($"BLOCKING: no Adobe window within {opts.FindTimeoutMs \ 1000} s")
            Return New AdobeHostResult(AdobeHostStatus.WindowNotFound,
                                       "Adobe a pornit, dar fereastra documentului nu a apărut.",
                                       Nothing, caught.ElapsedMs, caught.Match)
        End If

        _hostedWindow = caught.Window
        _hostedPid = caught.OwnerPid
        _hostedPath = pdfPath
        Report($"Fereastră găsită în {caught.ElapsedMs} ms " &
               $"({If(caught.Match = AdobeCaptureMatch.ByPid, "după PID", "după titlu")}), PID {_hostedPid}.")

        ' The window we are about to reparent may belong to a process K-BOT did not create; closing
        ' it later would close THEIR work. Said loudly.
        If caught.Match = AdobeCaptureMatch.ByTitle Then
            Report($"ATENȚIE: fereastra încorporată (PID {_hostedPid}) NU a fost creată de K-BOT " &
                   $"(am pornit PID {_startedPid}). Adobe a predat documentul unei instanțe existente — " &
                   "procesul acela NU va fi închis de K-BOT.")
        End If

        ' The window is hidden at this point (AdobeWindowCapture hid it on sight). Everything from
        ' here to Reveal happens off screen.
        _originalStyle = _capture.AttachAsChild(_hostedWindow, _host.Handle).ToInt64()
        WatchClosingForm()
        Fill("Poziție")
        ' Only now does the window become visible — inside the panel, filling it.
        _capture.Reveal(_hostedWindow)

        ' Slice 0078: armed as soon as the window is visible -- the operator can sign from now on.
        StartSaveTrap()
        TraceTree("right after hosting")

        ' Adobe finishes its layout after the window appears; without this second pass the reparented
        ' window can stay blank.
        Await Task.Delay(_options.RedrawDelayMs).ConfigureAwait(True)
        If gen <> _generation Then
            EndTrace("superseded by a newer document while the window was being placed")
            Return New AdobeHostResult(AdobeHostStatus.Superseded, "", Nothing)
        End If
        Fill("Poziție (a doua trecere)")

        ' Slice 0078-07: from here on, a size Adobe gives its window by itself is put back to the panel.
        ' Slice 0078-08: the same watch says when Adobe has gone quiet (DocumentReady).
        _sizeFixes.Clear()
        _sizeWatchGaveUp = False
        _documentReady = False
        _readyDeadline.Stop()
        _readyDeadline.Start()
        If _windowWatcher.Start(_hostedWindow, _hostedPid) Then
            ' Adobe may be done already: then no event would ever come.
            _windowWatcher.Poke()
        Else
            Report("ATENȚIE: nu pot urmări ferestrele Adobe (Windows a refuzat): dimensiunea nu se mai readuce singură, " &
                   $"iar documentul se consideră deschis abia după {ReadyDeadlineMs \ 1000} s.")
        End If

        If ReadModeEnabled Then ArmReadMode()
        Return New AdobeHostResult(AdobeHostStatus.Hosted, "", Nothing, caught.ElapsedMs, caught.Match)
    End Function

    ' A superseded launch must not leak a process. Only ever applied to a PID we started ourselves.
    Private Sub AbandonLaunched(pid As Integer)
        Try
            If pid <= 0 OrElse Not _launchedPids.Contains(pid) Then Return
            Report($"Cerere depășită: opresc procesul {pid}, pornit pentru documentul abandonat.")
            _launcher.Kill(pid)
            _launchedPids.Remove(pid)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.AbandonLaunched", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Makes the hosted window fill the panel again. Called on every host resize; safe (and silent)
    ''' when nothing is hosted.
    ''' </summary>
    Public Sub Relayout()
        Try
            If Not IsHosting Then Return
            ' A panel resize is a fresh start for the size watch (slice 0078-07).
            _sizeFixes.Clear()
            _sizeWatchGaveUp = False
            Fill("Poziție (panoul s-a redimensionat)", onlyWhenWrong:=True)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.Relayout", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0078-07: Adobe moved or resized the hosted window by itself (AdobeWindowWatcher, UI
    ''' thread). Put back to the panel and logged, with whether the window still carries the
    ''' «maximized» flag. When Adobe keeps changing it (5 times in 3 s), K-BOT stops fighting until
    ''' the next panel resize, and says so. UI boundary: log and swallow.
    ''' </summary>
    Private Sub OnAdobeResized()
        Try
            If Not IsHosting OrElse _sizeWatchGaveUp Then Return
            Dim size As Size = _host.ClientSize
            If size.Width <= 0 OrElse size.Height <= 0 Then Return
            Dim wanted As New Rectangle(0, 0, size.Width, size.Height)
            Dim actual As Rectangle = AdobeWindowHosting.RectInParent(_hostedWindow)
            If actual = wanted OrElse actual.IsEmpty Then Return

            Dim now As DateTime = DateTime.Now
            _sizeFixes.RemoveAll(Function(t) (now - t).TotalMilliseconds > SizeFixWindowMs)
            _sizeFixes.Add(now)
            Dim maximized As Boolean =
                (AdobeNativeMethods.GetWindowLongPtrSafe(_hostedWindow, AdobeNativeMethods.GWL_STYLE).ToInt64() And
                 AdobeNativeMethods.WS_MAXIMIZE) <> 0
            Report($"Adobe și-a schimbat singur fereastra: {MoveOutcomeClassifier.Describe(actual)} " &
                   $"(panoul: {MoveOutcomeClassifier.Describe(wanted)}; marcată «maximizată»: {If(maximized, "da", "nu")}).")
            If _sizeFixes.Count > SizeFixLimit Then
                _sizeWatchGaveUp = True
                Report($"ATENȚIE: Adobe și-a schimbat fereastra de {_sizeFixes.Count} ori în {SizeFixWindowMs \ 1000} s; " &
                       "K-BOT nu o mai readuce până la următoarea redimensionare a panoului.")
                Return
            End If
            Fill("Poziție (readusă la panou)")
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnAdobeResized", ex)
        End Try
    End Sub

    ' The window gets exactly the panel's client area -- no offset, no oversize. REPORTS WHAT
    ' ACTUALLY HAPPENED: Adobe can refuse or clamp a size. Nothing as `what` = silent; onlyWhenWrong =
    ' reported only when the window did not end up at the panel's rectangle (slice 0078-07).
    Private Sub Fill(what As String, Optional onlyWhenWrong As Boolean = False)
        If Not IsHosting Then Return
        Dim size As Size = _host.ClientSize
        If size.Width <= 0 OrElse size.Height <= 0 Then Return
        Dim wanted As New Rectangle(0, 0, size.Width, size.Height)

        Dim before As Rectangle = AdobeWindowHosting.RectInParent(_hostedWindow)
        AdobeWindowHosting.Place(_hostedWindow, wanted)
        AdobeWindowHosting.NudgeRedraw(_hostedWindow, wanted)
        _host.Invalidate()
        If String.IsNullOrEmpty(what) Then Return

        Dim after As Rectangle = AdobeWindowHosting.RectInParent(_hostedWindow)
        If onlyWhenWrong AndAlso after = wanted Then Return
        Dim outcome As MoveOutcome = MoveOutcomeClassifier.Classify(True, True, before, after)
        Report($"{what}: cerut {MoveOutcomeClassifier.Describe(wanted)} — " &
               $"{MoveOutcomeClassifier.Label(outcome)} {MoveOutcomeClassifier.Describe(before)} -> " &
               MoveOutcomeClassifier.Describe(after))
        If after <> wanted Then
            Report("  ATENȚIE: fereastra nu a ajuns la dreptunghiul cerut (Adobe a refuzat sau a limitat).")
        End If
    End Sub

    ' ── Read Mode (Ctrl+H) ──────────────────────────────────────────────────────
    '
    ' Same conditions as the ActiveX surface's Read Mode, checked on a short timer (the hosted window
    ' has no load event of its own):
    '  1. the panel is on screen;
    '  2. the page view («AVPageView») inside the hosted window is visible and has a size;
    '  3. no burst of script alerts is running (AdobeSaveTrap.InScriptBurst) -- Ctrl+H sent while
    '     Adobe recovers from them did not hold on the ActiveX engine (24.09.2026);
    '  4. the K-BOT form holding the panel is ENABLED (no modal alert) and is the FOREGROUND window
    '     -- SendInput types into whatever has the keyboard;
    '  5. after SetFocus on the page view, the keyboard focus really is inside the hosted window.
    ' Since 23.10.2026 (slice 0123-04) Ctrl+H and Ctrl+2 are also decided by what the windows show -- see PlanKeys: Ctrl+H only while the panels
    ' are proven showing (it TOGGLES), Ctrl+2 only after Ctrl+H took effect. When the conditions never hold, the operator is told to press Ctrl+H.
    ' Read Mode is a state of the open document: nothing of it is saved in Adobe's preferences.

    Private Const ReadModeTickMs As Integer = 150
    Private Const ReadModeMaxMs As Integer = 30000
    Private Const PageViewTitle As String = "AVPageView"
    Private Const VK_H As UShort = &H48US
    Private Const VK_S As UShort = &H53US
    ' Slice 0078-07 (operator, 29.09.2026): Ctrl+2 right after Ctrl+H (Acrobat: zoom to the page width).
    Private Const VK_2 As UShort = &H32US
    ' Slice 0078-13 (operator, 06.10.2026): F8 -- sent WITHOUT Ctrl -- hides the right-hand toolbar (Tools pane).
    Private Const VK_F8 As UShort = &H77US
    Private ReadOnly _readModeTimer As New System.Windows.Forms.Timer()
    ' Slice 0078-05: the Ctrl+<key> combinations waiting for the conditions above (H = Read Mode,
    ' S = the save K-BOT asks for after a signature, see RequestSave). Sent in order, each once.
    Private ReadOnly _pendingKeys As New List(Of UShort)()
    Private _readModeUntil As DateTime
    Private _readModeWait As String
    ' Measured 29.09.2026: right after the Token Logon closed, SetFocus on the page did not take and
    ' Ctrl+S was dropped. The focus is tried again (the Adobe window first, then the page) a few
    ' times, a little later each time, before giving up.
    Private Const FocusAttempts As Integer = 3
    Private Const FocusRetryMs As Integer = 500
    Private _focusFailures As Integer
    Private _retryNotBefore As DateTime = DateTime.MinValue

    ' Slice 0123-04 (operator, 23.10.2026): Ctrl+H and Ctrl+2 are NOT sent blindly. Ctrl+H TOGGLES Read Mode, so it goes out only while the
    ' windows prove the panels are showing; Ctrl+2 only once Ctrl+H took effect and the page view has settled. Facts the operator captured
    ' (Window Detective, Acrobat DC hosted): panels showing = a window «AVTaskPaneView» 345 px wide at the right and the page view 1557 px of a 1902 px
    ' host; Read Mode = the page view 1876 px of 1902 px. What the pane window does in Read Mode (destroyed / hidden) was NOT captured:
    ' both are read as «hidden», and a missing pane window is waited for before it counts as «already in Read Mode».
    Private Const PaneViewTitle As String = "AVTaskPaneView"
    Private Const PaneHostTitle As String = "AVTaskPaneHostView"
    Private Const MaxReadModeSends As Integer = 2
    Private Const ReadModeRetryMs As Long = 700
    Private Const ReadModeGiveUpMs As Long = 8000
    Private Const PaneWaitMs As Double = 3000
    Private Const PanelNarrowPx As Integer = 100
    Private _hSends As Integer
    Private ReadOnly _hClock As New Stopwatch()
    Private _paneWaitSince As DateTime
    Private _lastPageWidth As Integer = -1
    Private _planNote As String

    ''' <summary>What one look at the hosted window's tree says about the panels (see the note above).</summary>
    Private NotInheritable Class PaneState
        Public Property PaneSeen As Boolean
        Public Property PaneVisible As Boolean
        Public Property PageWidth As Integer
        Public Property FrameWidth As Integer
        Public Property Evidence As String = String.Empty

        ''' <summary>Read Mode is OFF: a pane window shows, or the page view is clearly narrower than the host.</summary>
        Public ReadOnly Property PanelsVisible As Boolean
            Get
                Return PaneVisible OrElse FrameWidth - PageWidth > PanelNarrowPx
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Slice 0078-05: raised (UI thread) when the save K-BOT asked for (<see cref="RequestSave"/>)
    ''' could not be sent to Adobe. Argument = the Romanian sentence for the operator, who must save
    ''' by hand or the change the form made after the signature is lost.
    ''' </summary>
    Public Event SaveNotSent As Action(Of String)

    ''' <summary>Slice 0078-05: raised (UI thread) when the Ctrl+S asked for by <see cref="RequestSave"/> went out.</summary>
    Public Event SaveKeysSent As Action

    ' Reached from LaunchAndHostAsync (wrapped).
    Private Sub ArmReadMode()
        _hSends = 0
        _hClock.Reset()
        _paneWaitSince = DateTime.UtcNow
        _lastPageWidth = -1
        _planNote = Nothing
        QueueKey(VK_H)
        ' Slice 0078-13: F8 hides the right-hand toolbar. BEFORE Ctrl+2, so the zoom to the page width
        ' is taken once the pane is going away. Same for the old and the new Adobe (one code path).
        ' F8 removed from the flow (operator, 06.10.2026): Ctrl+H and Ctrl+2 are enough. To bring it back,
        ' restore:  If HideRightPaneEnabled Then QueueKey(VK_F8)
        ' If HideRightPaneEnabled Then QueueKey(VK_F8)
        ' Queued behind Ctrl+H: same conditions, same focus, sent in the same batch, in this order.
        QueueKey(VK_2)
    End Sub

    ''' <summary>
    ''' Slice 0078-05: asks the hosted Adobe to SAVE the document (Ctrl+S, under the same conditions
    ''' as Read Mode; a «Save As» it may show goes through the trap as usual). Used after a signature:
    ''' the form's postSign scripts change the document after it was saved, and that change -- which
    ''' unlocks the next signer -- is lost unless it is saved too. False when nothing is hosted.
    ''' </summary>
    Public Function RequestSave() As Boolean
        Try
            If Not IsHosting Then Return False
            Report("Salvare cerută de K-BOT după semnătură: Ctrl+S în așteptare.")
            QueueKey(VK_S)
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.RequestSave", ex)
            Return False
        End Try
    End Function

    Private Sub QueueKey(vk As UShort)
        If Not _pendingKeys.Contains(vk) Then _pendingKeys.Add(vk)
        _focusFailures = 0
        _retryNotBefore = DateTime.MinValue
        _readModeWait = Nothing
        _readModeUntil = DateTime.UtcNow.AddMilliseconds(ReadModeMaxMs)
        _readModeTimer.Start()
    End Sub

    Private Sub DisarmReadMode()
        _readModeTimer.Stop()
        _pendingKeys.Clear()
    End Sub

    ' Trap event, UI thread. Boundary: log and swallow.
    Private Sub OnScriptBurstEnded()
        Try
            If _readModeTimer.Enabled Then TrySendPendingKeys()
            ' The alert boxes closing make events of their own; Quiet follows them.
            _windowWatcher.Poke()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnScriptBurstEnded", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0078-10: the hosted Adobe window is gone without K-BOT having asked (the operator closed
    ''' the document in Adobe, or Adobe ended). Raised (UI thread) AFTER everything was stopped: the
    ''' trap's timer, the window watch, the key timer, the opening deadline. The owner should stop
    ''' whatever it started for the document (print watch) and tell the operator.
    ''' </summary>
    Public Event HostedWindowClosed As Action

    ' Watcher event, UI thread. The normal release does all the stopping (and ends a process K-BOT started).
    ' UI boundary: log and swallow.
    Private Sub OnHostedWindowClosed()
        Try
            If Not IsHosting Then Return
            Report("Fereastra Adobe a fost închisă din Adobe — opresc urmărirea documentului.")
            Detach()
            RaiseEvent HostedWindowClosed()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnHostedWindowClosed", ex)
        End Try
    End Sub

    ' ── Document ready (slice 0078-08) ──────────────────────────────────────────

    ' Watcher event, UI thread: Adobe's windows stopped changing. UI boundary: log and swallow.
    Private Sub OnAdobeQuiet()
        Try
            If Not IsHosting OrElse _documentReady Then Return
            ' Ctrl+H / Ctrl+2 still to go: Adobe will move again. Not waited for while the panel is hidden
            ' (K-BOT shows another page): the keys wait for the panel, the document itself is done.
            Dim onScreen As Boolean = _host.Handle <> IntPtr.Zero AndAlso AdobeNativeMethods.IsWindowVisible(_host.Handle)
            If _pendingKeys.Count > 0 AndAlso onScreen Then Return
            If _saveTrap.InScriptBurst Then Return
            If FindPageView(ownVisibility:=True) = IntPtr.Zero Then Return     ' the page is not laid out yet
            MarkDocumentReady($"pagina așezată, ferestrele Adobe nu s-au mai schimbat de {AdobeWindowWatcher.QuietMs} ms")
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnAdobeQuiet", ex)
        End Try
    End Sub

    ' Safety net: Adobe never reported the document done. UI boundary: log and swallow.
    Private Sub OnReadyDeadline(sender As Object, e As EventArgs)
        Try
            _readyDeadline.Stop()
            If Not IsHosting OrElse _documentReady Then Return
            MarkDocumentReady($"ATENȚIE: Adobe nu a terminat în {ReadyDeadlineMs \ 1000} s — documentul se consideră deschis")
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnReadyDeadline", ex)
        End Try
    End Sub

    Private Sub MarkDocumentReady(why As String)
        _documentReady = True
        _readyDeadline.Stop()
        Report($"Document gata în Adobe ({why}).")
        ' Slice 0078-12: the opening burst of script windows is over by now (DocumentReady waits for it).
        ReportScriptSummary("la deschidere")
        TraceTree("when the document is ready")
        EndTrace($"document ready: {why}")
        RaiseEvent DocumentReady()
    End Sub

    ' The laid-out page view («AVPageView», visible, with a size) of the hosted window, or Zero.
    ' ownVisibility (slice 0078-08): look at the view's OWN visible flag, so a document counts as
    ' done also while K-BOT shows another page and the panel is hidden; the keys need it on screen.
    Private Function FindPageView(Optional ownVisibility As Boolean = False) As IntPtr
        For Each h As IntPtr In AdobeNativeMethods.Descendants(_hostedWindow)
            If Not String.Equals(AdobeNativeMethods.GetTitle(h), PageViewTitle, StringComparison.Ordinal) Then Continue For
            Dim visible As Boolean = If(ownVisibility, AdobeNativeMethods.IsVisibleStyleSet(h), AdobeNativeMethods.IsWindowVisible(h))
            If Not visible Then Continue For
            Dim r As Rectangle = AdobeNativeMethods.RectInParent(h)
            If r.Width > 0 AndAlso r.Height > 0 Then Return h
        Next
        Return IntPtr.Zero
    End Function

    ' Timer: log and swallow.
    Private Sub OnReadModeTick(sender As Object, e As EventArgs)
        Try
            TrySendPendingKeys()
        Catch ex As Exception
            DisarmReadMode()
            GlobalErrorLog.Write("AdobeReaderHost.OnReadModeTick", ex)
        End Try
    End Sub

    ' A combination that will not be sent: logged; for the save, the operator is told as well.
    Private Sub GiveUp(vk As UShort, reason As String)
        Report($"{reason} {ManualHint(vk)}")
        If vk = VK_S Then
            _saveLock.Release("Ctrl+S nu a ajuns la Adobe")   ' the operator has to press Ctrl+S
            RaiseEvent SaveNotSent("K-BOT nu a putut salva documentul după semnătură (Adobe nu a primit tastele)." &
                                   Environment.NewLine & Environment.NewLine &
                                   "Faceți clic în document și apăsați Ctrl+S, ca schimbările făcute de formular după " &
                                   "semnare să fie salvate. Fără ele, semnătura următoare nu se poate aplica.")
        End If
    End Sub

    Private Shared Function KeyName(vk As UShort) As String
        If vk = VK_F8 Then Return "F8"
        Return "Ctrl+" & ChrW(vk)
    End Function

    ' What the operator must do by hand when a combination could not be sent.
    Private Shared Function ManualHint(vk As UShort) As String
        If vk = VK_S Then Return "Salvați documentul (Ctrl+S) ca să nu se piardă schimbarea de după semnătură."
        If vk = VK_F8 Then Return "Apăsați F8 în document pentru a ascunde bara din dreapta."
        If vk = VK_2 Then Return "Apăsați Ctrl+2 în document pentru a-l potrivi la lățimea panoului."
        Return "Apăsați Ctrl+H în document pentru a ascunde barele."
    End Function

    Private Sub TrySendPendingKeys()
        If Not IsHosting OrElse _pendingKeys.Count = 0 Then
            DisarmReadMode()
            Return
        End If
        If DateTime.UtcNow < _retryNotBefore Then Return
        Dim names As String = String.Join(", ", _pendingKeys.Select(Function(k) KeyName(k)))
        Dim page As IntPtr
        Dim wait As String = ReadModeBlocker(page)
        If wait IsNot Nothing Then
            If DateTime.UtcNow > _readModeUntil Then
                Dim failed As List(Of UShort) = _pendingKeys.ToList()
                DisarmReadMode()
                For Each vk As UShort In failed
                    GiveUp(vk, $"{KeyName(vk)} NU a fost trimis în {ReadModeMaxMs \ 1000} s ({wait}).")
                Next
            ElseIf wait <> _readModeWait Then
                _readModeWait = wait
                Report($"{names}: aștept — {wait}")
            End If
            Return
        End If

        ' Slice 0123-04: what goes out now. Decided from the windows BEFORE the focus moves into the document (waiting ticks must not
        ' pull the keyboard focus out of K-BOT every 150 ms).
        Dim planned As List(Of UShort) = PlanKeys(page)
        If planned.Count = 0 Then
            If _pendingKeys.Count = 0 Then _readModeTimer.Stop()
            Return
        End If

        ' Slice ADB0-01: the save after a signature is K-BOT's own: it goes through the lock.
        If planned.Contains(VK_S) Then _saveLock.LetKeysThrough()

        ' After a failed attempt the Adobe window itself is focused first, then the page.
        If _focusFailures > 0 Then AdobeNativeMethods.SetFocus(_hostedWindow)
        AdobeNativeMethods.SetFocus(page)
        Dim focus As IntPtr = AdobeNativeMethods.GetFocus()
        If focus <> page AndAlso focus <> _hostedWindow AndAlso Not AdobeNativeMethods.IsChild(_hostedWindow, focus) Then
            _focusFailures += 1
            If _focusFailures < FocusAttempts Then
                ' Keys stay queued; the timer tries again after a pause.
                Report($"{names}: documentul nu a primit focusul tastaturii (focus la 0x{focus.ToInt64():X}) — " &
                       $"reîncerc peste {FocusRetryMs} ms (încercarea {_focusFailures + 1}/{FocusAttempts}).")
                _retryNotBefore = DateTime.UtcNow.AddMilliseconds(FocusRetryMs)
                _readModeUntil = DateTime.UtcNow.AddMilliseconds(ReadModeMaxMs)
                Return
            End If
            Dim failed As List(Of UShort) = _pendingKeys.ToList()
            DisarmReadMode()
            For Each vk As UShort In failed
                GiveUp(vk, $"ATENȚIE — documentul nu a primit focusul tastaturii după {FocusAttempts} încercări; " &
                           $"{KeyName(vk)} NU a fost trimis (ar fi ajuns în K-BOT).")
            Next
            Return
        End If

        ' What goes now leaves the queue (Ctrl+H and Ctrl+2 may stay queued while they wait for the windows; Ctrl+S is as before).
        Dim keysToSend As List(Of UShort) = planned
        For Each vk As UShort In keysToSend
            _pendingKeys.Remove(vk)
        Next
        If _pendingKeys.Count = 0 Then _readModeTimer.Stop()

        For Each vk As UShort In keysToSend
            Dim keys As AdobeNativeMethods.INPUT() = If(vk = VK_F8,
                New AdobeNativeMethods.INPUT() {
                    AdobeNativeMethods.KeyInput(vk, False),
                    AdobeNativeMethods.KeyInput(vk, True)},
                New AdobeNativeMethods.INPUT() {
                    AdobeNativeMethods.KeyInput(AdobeNativeMethods.VK_CONTROL, False),
                    AdobeNativeMethods.KeyInput(vk, False),
                    AdobeNativeMethods.KeyInput(vk, True),
                    AdobeNativeMethods.KeyInput(AdobeNativeMethods.VK_CONTROL, True)})
            Dim sent As UInteger = AdobeNativeMethods.SendInput(CUInt(keys.Length), keys,
                Runtime.InteropServices.Marshal.SizeOf(GetType(AdobeNativeMethods.INPUT)))
            If sent = keys.Length Then
                Report($"{KeyName(vk)} trimis documentului.")
                If vk = VK_H Then
                    _hSends += 1
                    _hClock.Restart()
                End If
                If vk = VK_S Then RaiseEvent SaveKeysSent()
            Else
                Dim err As Integer = Runtime.InteropServices.Marshal.GetLastWin32Error()
                GiveUp(vk, $"ATENȚIE — {KeyName(vk)} nu a putut fi trimis ({sent}/{keys.Length} taste, eroarea {err}).")
            End If
        Next
        ' Slice 0078-08: Adobe re-lays out after the keys; DocumentReady waits for that to settle.
        _windowWatcher.Poke()
    End Sub

    ' Slice 0123-04: the keys to send on THIS tick. Everything but Ctrl+H / Ctrl+2 (the save after a signature) goes as it always did.
    '  - Ctrl+H queued: sent only while the panels are proven showing. Panels proven hidden = Read Mode is already on (Adobe kept it
    '    from the previous document): neither Ctrl+H nor Ctrl+2 is sent. No pane window yet: wait (PaneWaitMs), Adobe may still be building its UI.
    '  - Ctrl+H already sent, Ctrl+2 queued: panels still showing after ReadModeRetryMs -> Ctrl+H once more (at most MaxReadModeSends in all),
    '    then it is given up; panels hidden -> Ctrl+2 once, when the page view's width is the same on two ticks in a row.
    ' Called from TrySendPendingKeys (wrapped).
    Private Function PlanKeys(page As IntPtr) As List(Of UShort)
        Dim keys As New List(Of UShort)()
        For Each vk As UShort In _pendingKeys
            If vk <> VK_H AndAlso vk <> VK_2 Then keys.Add(vk)
        Next
        Dim hQueued As Boolean = _pendingKeys.Contains(VK_H)
        Dim fitQueued As Boolean = _pendingKeys.Contains(VK_2)
        If Not hQueued AndAlso Not fitQueued Then Return keys
        Dim panes As PaneState = ReadPanes(page)

        If hQueued Then
            If panes.PanelsVisible Then
                PlanNote($"Ctrl+H: {panes.Evidence} — panourile se văd, trimit Ctrl+H.")
                keys.Insert(0, VK_H)
            ElseIf Not panes.PaneSeen AndAlso (DateTime.UtcNow - _paneWaitSince).TotalMilliseconds < PaneWaitMs Then
                PlanNote($"Ctrl+H: {panes.Evidence} — fereastra panoului nu există încă, aștept.")
            Else
                PlanNote($"Ctrl+H: {panes.Evidence} — panourile sunt ascunse (mod citire deja pornit): nu trimit Ctrl+H, nici Ctrl+2.")
                _pendingKeys.Remove(VK_H)
                _pendingKeys.Remove(VK_2)
            End If
            Return keys
        End If

        ' Only Ctrl+2 is queued: Ctrl+H went out (a queued Ctrl+2 without a sent Ctrl+H is dropped, it was never proven needed).
        If _hSends = 0 Then
            _pendingKeys.Remove(VK_2)
            Return keys
        End If
        If panes.PanelsVisible Then
            If _hClock.ElapsedMilliseconds < ReadModeRetryMs Then Return keys   ' its effect may still be on the way
            If _hSends >= MaxReadModeSends Then
                _pendingKeys.Remove(VK_2)
                GiveUp(VK_H, $"ATENȚIE — Ctrl+H trimis de {_hSends} ori, dar panourile se văd încă ({panes.Evidence}); nu mai încerc și nu trimit Ctrl+2.")
                Return keys
            End If
            PlanNote($"Ctrl+H: {panes.Evidence} — panourile se văd încă {_hClock.ElapsedMilliseconds} ms după trimitere, îl trimit din nou.")
            keys.Insert(0, VK_H)
            Return keys
        End If
        Dim settled As Boolean = panes.PageWidth = _lastPageWidth OrElse _hClock.ElapsedMilliseconds > ReadModeGiveUpMs
        _lastPageWidth = panes.PageWidth
        If Not settled Then
            PlanNote($"Ctrl+2: {panes.Evidence} — panourile au dispărut, aștept să se așeze pagina.")
            Return keys
        End If
        PlanNote($"Ctrl+2: {panes.Evidence} — pagina s-a așezat, trimit Ctrl+2.")
        keys.Add(VK_2)
        Return keys
    End Function

    ' One look at the hosted window: the pane windows (visible or not, how wide) and the page view against the host. Called from PlanKeys (wrapped).
    Private Function ReadPanes(page As IntPtr) As PaneState
        Dim state As New PaneState()
        Dim seen As New List(Of String)()
        For Each h As IntPtr In AdobeNativeMethods.Descendants(_hostedWindow)
            Dim title As String = AdobeNativeMethods.GetTitle(h)
            If Not String.Equals(title, PaneViewTitle, StringComparison.Ordinal) AndAlso
               Not String.Equals(title, PaneHostTitle, StringComparison.Ordinal) Then Continue For
            state.PaneSeen = True
            Dim width As Integer = AdobeNativeMethods.RectInParent(h).Width
            Dim shown As Boolean = width > 0 AndAlso AdobeNativeMethods.IsWindowVisible(h)
            If shown Then state.PaneVisible = True
            seen.Add($"{title} {If(shown, "vizibil", "ascuns")} {width} px")
        Next
        state.PageWidth = AdobeNativeMethods.RectInParent(page).Width
        state.FrameWidth = AdobeNativeMethods.RectInParent(_hostedWindow).Width
        state.Evidence = If(seen.Count = 0, "nicio fereastră de panou", String.Join(", ", seen)) &
                         $"; pagina {state.PageWidth} px din {state.FrameWidth} px"
        Return state
    End Function

    ' The decision is logged when it CHANGES (the timer ticks every 150 ms).
    Private Sub PlanNote(note As String)
        If String.Equals(note, _planNote, StringComparison.Ordinal) Then Return
        _planNote = note
        Report(note)
    End Sub

    ' Nothing when the pending keys may be sent now; otherwise why not (Romanian, for the log).
    Private Function ReadModeBlocker(ByRef page As IntPtr) As String
        page = IntPtr.Zero
        If _host.Handle = IntPtr.Zero OrElse Not AdobeNativeMethods.IsWindowVisible(_host.Handle) Then Return "panoul nu e pe ecran"
        page = FindPageView()
        If page = IntPtr.Zero Then Return "pagina nu e încă așezată"
        If _saveTrap.InScriptBurst Then Return "mesaje de script în curs"
        Dim form As IntPtr = AdobeNativeMethods.GetAncestor(_host.Handle, AdobeNativeMethods.GA_ROOT)
        If form = IntPtr.Zero Then Return "panoul nu e într-o fereastră"
        If Not AdobeNativeMethods.IsWindowEnabled(form) Then Return "fereastra K-BOT e blocată de un mesaj"
        Dim fg As IntPtr = AdobeNativeMethods.GetForegroundWindow()
        If fg <> form Then
            ' Measured 29.09.2026: ~4.5 s of every open were lost here -- the foreground is taken by
            ' the Adobe process launched with «/n» (it hands the document over and lingers). When the
            ' foreground belongs to an Adobe process, K-BOT takes it back instead of waiting.
            Dim fgPid As Integer = AdobeNativeMethods.OwnerPid(fg)
            Dim fgText As String = $"0x{fg.ToInt64():X} «{AdobeNativeMethods.GetTitle(fg)}» clasă={AdobeNativeMethods.GetClass(fg)} proces={fgPid}"
            If IsAdobeProcess(fgPid) AndAlso AdobeNativeMethods.SetForegroundWindow(form) AndAlso
               AdobeNativeMethods.GetForegroundWindow() = form Then
                Report($"Prim-planul era la Adobe ({fgText}) — readus la K-BOT.")
                Return Nothing
            End If
            Return $"fereastra K-BOT nu e în prim-plan (prim-plan: {fgText})"
        End If
        Return Nothing
    End Function

    ' The foreground belongs to the hosted / launched Adobe, or to any Adobe viewer process.
    Private Function IsAdobeProcess(pid As Integer) As Boolean
        If pid <= 0 Then Return False
        If pid = _hostedPid OrElse pid = _startedPid OrElse _launchedPids.Contains(pid) Then Return True
        Return AdobeWindowHosting.AdobeProcessIds().Contains(pid)
    End Function

    ''' <summary>
    ''' Lets the hosted window go, in the mode <see cref="Options"/> selects.
    '''
    ''' THE WINDOW IS NEVER HANDED BACK. Restoring its style and re-parenting it to the desktop is
    ''' what left a stray Adobe window — with a taskbar button, showing the previous document —
    ''' behind every document change before pass 03. See <see cref="AdobeWindowTeardown"/>.
    ''' </summary>
    Public Sub Detach()
        Try
            _windowWatcher.Stop()
            _readyDeadline.Stop()
            _documentReady = False
            DisarmReadMode()
            _hook.Remove()
            ' Slice 0078-12: script windows that came after the opening summary (the operator's own
            ' validation messages, late errors) are tallied once, as the document is let go.
            If _scriptSummaryDue Then ReportScriptSummary("până la eliberarea documentului")
            EndTrace("document released")
            ' Slice 0078: a Save we pressed must finish before Adobe is closed or killed, or the
            ' signed file could be cut in half.
            If _saveTrap.IsBusy Then _saveTrap.WaitWhileBusy(5000)
            ' slice 0078-09 (operator, 01.10.2026): the trap stays on while the window closes, so Adobe's
            ' «save changes before closing?» box is answered instead of being left for the operator.
            ' It is stopped in the Finally, whatever happens below.
            _saveTrap.BeginClose()
            _hostedPath = Nothing

            Dim hwnd As IntPtr = _hostedWindow
            Dim pid As Integer = _hostedPid
            ' Cleared FIRST, so a teardown that fails cannot leave a stale handle behind to be
            ' re-used against a window that no longer exists.
            _hostedWindow = IntPtr.Zero
            _hostedPid = 0
            _startedPid = 0

            If hwnd = IntPtr.Zero AndAlso pid <= 0 Then Return

            Dim outcome As AdobeTeardownOutcome =
                _teardown.Run(hwnd, pid, _launchedPids, _options.DetachMode, _options.CloseGraceMs,
                              AddressOf _saveTrap.ClosePoll)
            If outcome.Message.Length > 0 Then Report(outcome.Message)
            If outcome.Action = AdobeTeardownAction.Killed OrElse
               outcome.Action = AdobeTeardownAction.ClosedThenKilled Then
                _launchedPids.Remove(pid)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.Detach", ex)
        Finally
            _saveTrap.Stop()
            _saveLock.Release("documentul se închide")
        End Try
    End Sub

    ' ── Last release at the size of the screen (slice 0078-05, opt-in) ────────────────────────

    ' Watches the form that holds the panel: its closing is the last release of the window.
    ' Reached from LaunchAndHostAsync (wrapped).
    Private Sub WatchClosingForm()
        Dim surface As ControlHostSurface = TryCast(_host, ControlHostSurface)
        Dim form As Form = surface?.Control.TopLevelForm()
        If form Is _closingForm Then Return
        UnwatchClosingForm()
        _closingForm = form
        If _closingForm IsNot Nothing Then AddHandler _closingForm.FormClosing, AddressOf OnClosingFormClosing
    End Sub

    Private Sub UnwatchClosingForm()
        If _closingForm Is Nothing Then Return
        RemoveHandler _closingForm.FormClosing, AddressOf OnClosingFormClosing
        _closingForm = Nothing
    End Sub

    ' UI boundary (event handler): log and swallow.
    Private Sub OnClosingFormClosing(sender As Object, e As FormClosingEventArgs)
        Try
            If e.Cancel Then Return
            ReleaseAtScreenSize()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.OnClosingFormClosing", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The last release, when <see cref="AdobeHostOptions.RestoreScreenSizeOnExit"/> is on: the
    ''' window leaves the panel, is maximized over the screen it is on and closed there, so Adobe
    ''' keeps that size instead of the panel's (see <see cref="AdobeScreenRelease"/>). Does nothing
    ''' when the option is off or nothing is hosted -- <see cref="Detach"/> stays the release then.
    ''' </summary>
    Private Sub ReleaseAtScreenSize()
        ' Outside the Try: the Finally below stops the trap, which Detach (the release that follows
        ' in Dispose) still needs when this one does nothing.
        If Not _options.RestoreScreenSizeOnExit OrElse Not IsHosting Then Return
        Try
            _windowWatcher.Stop()
            _readyDeadline.Stop()
            _documentReady = False
            DisarmReadMode()
            _hook.Remove()
            If _saveTrap.IsBusy Then _saveTrap.WaitWhileBusy(5000)
            _saveTrap.BeginClose()     ' slice 0078-09: see Detach
            _hostedPath = Nothing

            Dim hwnd As IntPtr = _hostedWindow
            Dim pid As Integer = _hostedPid
            _hostedWindow = IntPtr.Zero
            _hostedPid = 0
            _startedPid = 0

            Dim area As Rectangle = Screen.FromHandle(hwnd).WorkingArea
            Dim killed As Boolean
            Dim message As String = _screenRelease.Run(hwnd, pid, _originalStyle, area, _launchedPids, killed,
                                                       AddressOf _saveTrap.ClosePoll)
            If message.Length > 0 Then Report(message)
            If killed Then _launchedPids.Remove(pid)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.ReleaseAtScreenSize", ex)
        Finally
            _saveTrap.Stop()
        End Try
    End Sub

    Private Sub Report(line As String)
        _log?.Invoke(line)
        ' Slice 0078-12: every working-log line is mirrored in the trace (no-op unless it is writing),
        ' the same way the ActiveX surface does.
        AcroPdfTraceLog.Write("AdobeReaderHost", "REPORT: " & line)
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Try
            UnwatchClosingForm()
            UnwatchScreenState()
            ReleaseAtScreenSize()
            Detach()
            _readModeTimer.Dispose()
            RemoveHandler _windowWatcher.HostedWindowMoved, AddressOf OnAdobeResized
            RemoveHandler _windowWatcher.Quiet, AddressOf OnAdobeQuiet
            RemoveHandler _windowWatcher.HostedWindowClosed, AddressOf OnHostedWindowClosed
            _windowWatcher.Dispose()
            RemoveHandler _readyDeadline.Tick, AddressOf OnReadyDeadline
            _readyDeadline.Dispose()
            _hook.Dispose()
            RemoveHandler _saveTrap.Saving, AddressOf OnTrapSaving
            _saveLock.Dispose()
            RemoveHandler _saveTrap.Saved, AddressOf OnTrapSaved
            RemoveHandler _saveTrap.Failed, AddressOf OnTrapFailed
            RemoveHandler _saveTrap.ScriptBurstEnded, AddressOf OnScriptBurstEnded
            RemoveHandler _saveTrap.ScriptAlertSeen, AddressOf OnScriptAlertSeen
            _saveTrap.Dispose()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeReaderHost.Dispose", ex)
        End Try
    End Sub

End Class
