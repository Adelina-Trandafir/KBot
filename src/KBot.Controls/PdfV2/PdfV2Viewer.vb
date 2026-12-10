Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' PDFV2 (slice PDFV-01): a COPY of <see cref="AcroPdfViewer"/> -- the AcroPDF ActiveX viewer of the DDF / ORD pages -- made
''' so the event-driven trap can be tried WITHOUT touching the control the application uses. Same public surface (document
''' in through <c>src</c>, Read Mode, size nudge, Save As trap), different insides:
'''  * the trap is <see cref="PdfV2SaveTrap"/> (events + one-shot deadlines, no sweep timer);
'''  * the window events come from the ONE hub (<see cref="PdfV2Events"/>), not from hooks of its own;
'''  * everything is written to <see cref="PdfV2Log"/> (<c>Logs\pdfv2.log</c>) with times and counters.
''' Left out on purpose: the primer (switched off in the original), the big ACTIVEX-CHECK watch and the release watch
''' (investigation tools of slice 0078-15; <see cref="PdfV2Log"/> replaces them).
''' </summary>
Partial Public NotInheritable Class PdfV2Viewer
    Implements IDisposable

    Private Shared _nextViewerId As Integer

    Private ReadOnly _id As Integer
    Private ReadOnly _panel As Control
    Private ReadOnly _log As Action(Of String)
    Private ReadOnly _clsid As String
    Private _host As AcroPdfHost
    Private _loadedPath As String
    ' When the current load started (the «+N ms» of the viewer's log lines).
    Private _clock As Diagnostics.Stopwatch
    ' Which ActiveX control (the 1st, 2nd... created by this viewer) and how many documents it has shown: the read mode is
    ' suspected to be remembered per control, so every Ctrl+H line says which control and which document it is.
    Private _hostSerial As Integer
    Private _hostDocs As Integer
    ' The one deadline of the viewer: «first-init-fallback» (see PdfV2Viewer.Keys.vb). No timer runs while nothing waits.
    Private ReadOnly _deadlines As PdfV2Deadlines

    Private Function HostDocText() As String
        Return $"control#{_hostSerial} doc#{_hostDocs}"
    End Function

    Public Sub New(k_hostPanel As Control, k_log As Action(Of String))
        If k_hostPanel Is Nothing Then Throw New ArgumentNullException(NameOf(k_hostPanel))
        _nextViewerId += 1
        _id = _nextViewerId
        _panel = k_hostPanel
        _log = k_log
        _clsid = AcroPdfDetector.NormaliseClsid(AcroPdfDetector.ResolveClsid())
        _deadlines = New PdfV2Deadlines($"Viewer#{_id}")
        AddHandler _deadlines.Due, AddressOf OnViewerDeadline
        InitSaveTrap()
        V($"created; AcroPDF clsid={If(_clsid, "(not registered)")}; panel={_panel.Name}")
    End Sub

    ''' <summary>False when AcroPDF is not registered -- the caller must then say so.</summary>
    Public ReadOnly Property IsAvailable As Boolean
        Get
            Return Not String.IsNullOrEmpty(_clsid)
        End Get
    End Property

    ' One load or one clear at a time: both now AWAIT the trap (the interface stays free), so a second click could
    ' otherwise start while the first is still waiting for Adobe's closing question.
    Private ReadOnly _gate As New Threading.SemaphoreSlim(1, 1)

    ''' <summary>
    ''' Loads the document into the control. Never throws -- every failure path returns a Romanian sentence the caller can
    ''' put on screen. When a document is being replaced (or a save is running) it WAITS for Adobe -- by events, with the
    ''' interface free (no Sleep, no DoEvents).
    ''' </summary>
    Public Async Function ShowDocumentAsync(k_pdfPath As String) As Task(Of AcroPdfResult)
        ' A load or close is already running, maybe waiting for a Save As: this second request cancels that dialog (no timeout).
        If _gate.CurrentCount = 0 Then _saveTrap.CancelPendingSave("o nouă cerere în timp ce salvarea încă aștepta")
        Await _gate.WaitAsync()
        Try
            Return Await ShowDocumentCoreAsync(k_pdfPath)
        Finally
            _gate.Release()
        End Try
    End Function

    Private Async Function ShowDocumentCoreAsync(k_pdfPath As String) As Task(Of AcroPdfResult)
        Try
            If Not IsAvailable Then
                Return New AcroPdfResult(AcroPdfStatus.NotRegistered, "Controlul Adobe (AcroPDF) nu este înregistrat pe această mașină.")
            End If
            If String.IsNullOrWhiteSpace(k_pdfPath) OrElse Not File.Exists(k_pdfPath) Then
                Return New AcroPdfResult(AcroPdfStatus.FileMissing, "Documentul nu există pe disc.")
            End If

            Dim k_host As AcroPdfHost = EnsureHost()
            If k_host Is Nothing Then
                Return New AcroPdfResult(AcroPdfStatus.Failed, "Controlul Adobe nu a putut fi creat. Detalii în jurnalul de erori.")
            End If

            _hostDocs += 1
            Report($"PDFV2: loading «{Path.GetFileName(k_pdfPath)}».")
            PdfV2Log.Count("viewer.load")
            _clock = Diagnostics.Stopwatch.StartNew()
            V($"===== LOAD {HostDocText()} «{k_pdfPath}» ({If(File.Exists(k_pdfPath), New FileInfo(k_pdfPath).Length.ToString() & " bytes", "missing")}) " &
              $"control={PdfV2Log.Hex(k_host.Handle)} form={DescribeForm()} foreground={Describe(AdobeNativeMethods.GetForegroundWindow())} via={If(LoadThroughSrc, "src", "LoadFile")}")
            StartEvents()
            ResetSizeNudge()
            ArmReadMode()
            ' A pressed Save of the previous document finishes first (the file may be half written).
            If _saveTrap.IsBusy Then Await _saveTrap.WaitIdleAsync(SaveWaitMs)
            ' Replacing a document is closing it: Adobe may ask «save changes?», and the trap answers «No».
            Dim k_replacing As Boolean = _loadedPath IsNot Nothing
            If k_replacing Then
                LogMoment("end of the previous document (replaced)")
                _saveTrap.BeginClose()
            End If
            _loadedPath = k_pdfPath

            LoadTraced(k_host, k_pdfPath)
            If k_replacing Then Await _saveTrap.WaitClosedAsync(ClosePromptMinMs)
            ' The trap re-armed on the new document right after the load, not after the page is laid out: the operator may
            ' sign while Adobe still lays out.
            _saveTrap.Stop()
            StartSaveTrap()
            Return New AcroPdfResult(AcroPdfStatus.Shown, "", collapsed:=True)
        Catch ex As Exception
            V("ShowDocument EXCEPTION: " & ex.ToString())
            GlobalErrorLog.Write("PdfV2Viewer.ShowDocument", ex)
            Return New AcroPdfResult(AcroPdfStatus.Failed, "Documentul nu a putut fi afișat. Detalii în jurnalul de erori.")
        End Try
    End Function

    ''' <summary>
    ''' Empties the viewer by DESTROYING the control; the next load creates a new one. A save that is running finishes first,
    ''' and Adobe's «save changes before closing?» is answered «No» -- both awaited by events, the interface stays free.
    ''' </summary>
    Public Async Function ClearAsync() As Task
        If _gate.CurrentCount = 0 Then _saveTrap.CancelPendingSave("o nouă cerere în timp ce salvarea încă aștepta")
        Await _gate.WaitAsync()
        Try
            Await ClearCoreAsync()
        Finally
            _gate.Release()
        End Try
    End Function

    Private Async Function ClearCoreAsync() As Task
        Try
            V("ClearAsync() called")
            PrepareClear()
            If _saveTrap.IsBusy Then Await _saveTrap.WaitIdleAsync(SaveWaitMs)
            Dim k_destroyed As Boolean = DestroyDocument()
            If k_destroyed Then Await _saveTrap.WaitClosedAsync(ClosePromptMinMs)
            _saveTrap.Stop()
        Catch ex As Exception
            _saveTrap.Stop()
            GlobalErrorLog.Write("PdfV2Viewer.ClearAsync", ex)
        End Try
    End Function

    ''' <summary>
    ''' The same, WITHOUT waiting: for Dispose, where nothing can be awaited. A save still running is not followed to its
    ''' end (logged as a warning and counted); a closing question is not answered.
    ''' </summary>
    Public Sub Clear()
        Try
            V("Clear() called (no waiting)")
            PrepareClear()
            If _saveTrap.IsBusy Then
                PdfV2Log.Count("viewer.cleared-while-saving")
                Report("PDFV2 WARNING: the document is released while a save is running (no waiting here).")
            End If
            DestroyDocument()
            _saveTrap.Stop()
        Catch ex As Exception
            _saveTrap.Stop()
            GlobalErrorLog.Write("PdfV2Viewer.Clear", ex)
        End Try
    End Sub

    ' What a clear does before anything is awaited. Reached from Clear / ClearCoreAsync (wrapped).
    Private Sub PrepareClear()
        _deadlines.CancelAll("clear")
        _firstInitWaiting = False
        ' The last look at the document, while the collection is still alive (StopEvents drops it).
        If _loadedPath IsNot Nothing Then LogMoment("end of the document (closing)")
        StopEvents()
        _readModePending = False
        _fitWidthPending = False
        _saveLock.Release("documentul se închide")
    End Sub

    ' Removes and disposes the control. True = a document was loaded and its control destroyed (Adobe may now ask about
    ' closing). Reached from Clear / ClearCoreAsync (wrapped).
    Private Function DestroyDocument() As Boolean
        Dim k_had As Boolean = _loadedPath IsNot Nothing
        If k_had Then _saveTrap.BeginClose()
        _loadedPath = Nothing
        Dim k_host As AcroPdfHost = _host
        _host = Nothing
        If k_host Is Nothing Then Return False
        Dim k_clock As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
        _panel.Controls.Remove(k_host)
        k_host.Dispose()
        V($"Clear: control removed and disposed in {k_clock.ElapsedMilliseconds} ms, IsDisposed={k_host.IsDisposed}")
        Return k_had
    End Function

    ' Creates the control on first use. AxHost needs a handle before GetOcx() returns anything.
    Private Function EnsureHost() As AcroPdfHost
        If _host IsNot Nothing Then Return _host
        Try
            Dim k_clock As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
            Dim k_host As New AcroPdfHost(_clsid) With {.Dock = DockStyle.Fill, .Name = "axAcroPdf"}
            _hostSerial += 1
            _hostDocs = 0
            _panel.Controls.Add(k_host)
            Dim k_handle As IntPtr = k_host.Handle
            _host = k_host
            WatchFormClose()
            V($"EnsureHost: control {PdfV2Log.Hex(k_handle)} created in {k_clock.ElapsedMilliseconds} ms, bounds={k_host.Bounds}, " &
              $"{AdobeNativeMethods.Descendants(k_handle).Count} window(s) inside")
            Return k_host
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.EnsureHost", ex)
            Return Nothing
        End Try
    End Function

    ' The form the control lives on. When it closes, the control is released while its windows still exist (measured
    ' 06.10.2026: released only from Dispose, Windows had already destroyed the form and Adobe's two processes stayed alive
    ' 10-30 s more).
    Private _form As Form

    Private Sub WatchFormClose()
        Dim k_form As Form = _panel.TopLevelForm()
        If k_form Is _form Then Return
        If _form IsNot Nothing Then RemoveHandler _form.FormClosed, AddressOf OnFormClosed
        _form = k_form
        If _form IsNot Nothing Then AddHandler _form.FormClosed, AddressOf OnFormClosed
    End Sub

    ' FormClosed comes before Windows destroys the form's windows. UI boundary: log and swallow.
    Private Async Sub OnFormClosed(k_sender As Object, k_e As FormClosedEventArgs)
        Try
            V($"form closed ({k_e.CloseReason}) -> releasing the control while its windows still exist")
            ' The control is destroyed at once when no save is running (nothing is awaited before that); otherwise the save ends first.
            Await ClearAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.OnFormClosed", ex)
        End Try
    End Sub

    ' src or LoadFile (see LoadThroughSrc), with the answer and timing in the log. Callers are wrapped.
    Private Sub LoadTraced(k_host As AcroPdfHost, k_path As String)
        Dim k_before As Long = Elapsed()
        If LoadThroughSrc Then
            Dim k_address As String = k_host.LoadThroughSrc(k_path)
            V($"+{Elapsed()} ms DOCUMENT: src=«{k_address}» set in {Elapsed() - k_before} ms")
        Else
            Dim k_answer As Boolean = k_host.LoadFile(k_path)
            V($"+{Elapsed()} ms DOCUMENT: LoadFile «{Path.GetFileName(k_path)}» returned {k_answer} in {Elapsed() - k_before} ms")
        End If
    End Sub

    ' ── Log helpers ────────────────────────────────────────────────────────────

    ' One line in the PDFV2 log, tagged with this viewer.
    Private Sub V(k_line As String)
        PdfV2Log.Write($"Viewer#{_id}", k_line)
    End Sub

    Private Function Elapsed() As Long
        Return If(_clock Is Nothing, 0L, _clock.ElapsedMilliseconds)
    End Function

    Private Sub Report(k_line As String)
        _log?.Invoke(k_line)
        V("REPORT: " & k_line)
    End Sub

    Private Function DescribeForm() As String
        Dim k_form As Form = _panel.TopLevelForm()
        If k_form Is Nothing OrElse Not k_form.IsHandleCreated Then Return "(none)"
        Return $"{PdfV2Log.Hex(k_form.Handle)} enabled={AdobeNativeMethods.IsWindowEnabled(k_form.Handle)} state={k_form.WindowState}"
    End Function

    Private Shared Function Describe(k_hwnd As IntPtr) As String
        If k_hwnd = IntPtr.Zero Then Return "(none)"
        Return $"{PdfV2Log.Hex(k_hwnd)} class={AdobeNativeMethods.GetClass(k_hwnd)} title=«{AdobeNativeMethods.GetTitle(k_hwnd)}» pid={AdobeNativeMethods.OwnerPid(k_hwnd)}"
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        Clear()
        Try
            DisposeSaveTrap()
            StopEvents()
            RemoveHandler _deadlines.Due, AddressOf OnViewerDeadline
            _deadlines.Dispose()
            If _form IsNot Nothing Then RemoveHandler _form.FormClosed, AddressOf OnFormClosed
            _form = Nothing
            V("disposed")
            PdfV2Log.Flush(1500)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.Dispose", ex)
        End Try
    End Sub

End Class
