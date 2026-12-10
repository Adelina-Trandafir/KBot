Option Strict On
Imports System.Collections.Concurrent
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text
Imports KBot.Common

' PDFV2 BENCH-ONLY members (slice PDFV-01, operator 10.12.2026): everything in this ONE file is for the bench and for diagnosis;
' none of it is needed by the application's normal flow. When PDFV2 replaces the old viewer this file goes, together with the few
' lines in the other files that call into it (see PDFV-01.md, «PdfV2Tests.vb»).
'
'   1. PdfV2Log          -- the log of the experiment (pdfv2.log), its counters and its scorecard;
'   2. PdfV2Viewer       -- LoadThroughSrc, MarkOperatorSeen;
'   3. PdfV2Events       -- SnapshotAdobeWindows (the bench's «Ferestre» button).

' ── PdfV2Log: the log of the experiment ──────────────────────────────────────

''' <summary>
''' The EXHAUSTIVE log of the PDFV2 control (slice PDFV-01): <c>&lt;AppDir&gt;\Logs\pdfv2.log</c>.
'''
''' Why a file of its own: PDFV2 is an experiment ("does an event-driven trap work, or not?"). The answer can only come
''' from a record of everything the trap saw and did, with TIMES. Every line carries the wall clock, the milliseconds
''' since this log started, and the managed thread id; event lines also say how long the event waited in our queue.
'''
''' Counters: every thing that happens is also COUNTED by name (<see cref="Count"/>), so a run ends with a scorecard
''' (<see cref="Summary"/>): events received / skipped by reason, deadlines armed / fired / cancelled, dialogs handled by
''' event vs found only by a rescan (a MISS = something the events did not deliver).
'''
''' Written by a background thread: the UI thread (where the hooks run) only queues the line. Terminal sink like
''' <see cref="GlobalErrorLog"/>: a failed write is traced and never thrown. On by default; <see cref="Enabled"/> = False
''' stops it (the counters keep counting).
''' </summary>
Public Module PdfV2Log

    ''' <summary>The file name, under <c>Logs\</c>.</summary>
    Public Const FileNameOnly As String = "pdfv2.log"

    Private ReadOnly _queue As New BlockingCollection(Of String)(New ConcurrentQueue(Of String)())
    Private ReadOnly _counters As New ConcurrentDictionary(Of String, Long)()
    Private ReadOnly _clock As Stopwatch = Stopwatch.StartNew()
    Private ReadOnly _gate As New Object()
    Private _writer As Threading.Thread
    Private _handlerWired As Boolean

    ''' <summary>False = no line is written (counters still count). True by default.</summary>
    Public Property Enabled As Boolean = True

    ''' <summary>
    ''' True = EVERY top-level window event of EVERY process is written (a lot: menus, tooltips, other programs). False
    ''' (default) = only the events of Adobe processes, of dialog windows (#32770) and of this application's own windows;
    ''' the rest is counted only.
    ''' </summary>
    Public Property LogAllTopLevel As Boolean

    ''' <summary>
    ''' True = when an Adobe top-level window is SHOWN, its child windows are written too (id, class, caption, visibility,
    ''' rectangle) -- the buttons and texts of a dialog. False (default) = only the window itself.
    ''' </summary>
    Public Property LogChildren As Boolean

    ''' <summary>Milliseconds since this log started (the monotonic clock every line is stamped with).</summary>
    Public Function Elapsed() As Long
        Return _clock.ElapsedMilliseconds
    End Function

    ''' <summary>Hex form of a window handle.</summary>
    Public Function Hex(k_hwnd As IntPtr) As String
        Return "0x" & k_hwnd.ToInt64().ToString("X")
    End Function

    ''' <summary>Adds one to the counter <paramref name="k_name"/>.</summary>
    Public Sub Count(k_name As String)
        _counters.AddOrUpdate(k_name, 1L, Function(k_key, k_old) k_old + 1L)
    End Sub

    ''' <summary>The value of a counter (0 when never counted).</summary>
    Public Function CountOf(k_name As String) As Long
        Dim k_value As Long = 0
        _counters.TryGetValue(k_name, k_value)
        Return k_value
    End Function

    ''' <summary>Forgets every counter (a new run of the bench).</summary>
    Public Sub ResetCounters()
        _counters.Clear()
    End Sub

    ''' <summary>The scorecard: one «name = value» line per counter, in name order.</summary>
    Public Function Summary() As String
        Dim k_text As New StringBuilder()
        For Each k_pair As KeyValuePair(Of String, Long) In _counters.OrderBy(Function(k_p) k_p.Key, StringComparer.Ordinal)
            k_text.Append(k_pair.Key).Append(" = ").Append(k_pair.Value).Append(Environment.NewLine)
        Next
        Return k_text.ToString()
    End Function

    ''' <summary>One line: wall clock, +ms, thread, source, text. Never throws.</summary>
    Public Sub Write(k_source As String, k_line As String)
        If Not Enabled Then Return
        Try
            EnsureWriter()
            Dim k_stamp As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")
            _queue.Add($"{k_stamp}  +{_clock.ElapsedMilliseconds,7} ms T{Environment.CurrentManagedThreadId,-3} [{k_source}] {k_line}")
        Catch ex As Exception
            Trace.WriteLine("PdfV2Log.Write failure: " & ex.Message)
        End Try
    End Sub

    ''' <summary>A header with indented lines under it (a window tree, a state dump). Never throws.</summary>
    Public Sub WriteBlock(k_source As String, k_header As String, k_lines As IEnumerable(Of String))
        If Not Enabled Then Return
        Try
            Dim k_text As New StringBuilder(k_header)
            If k_lines IsNot Nothing Then
                For Each k_one As String In k_lines
                    k_text.Append(Environment.NewLine).Append("        ").Append(k_one)
                Next
            End If
            Write(k_source, k_text.ToString())
        Catch ex As Exception
            Trace.WriteLine("PdfV2Log.WriteBlock failure: " & ex.Message)
        End Try
    End Sub

    ''' <summary>Writes the scorecard into the log, under a header.</summary>
    Public Sub WriteSummary(k_why As String)
        WriteBlock("Summary", $"===== SCORECARD ({k_why}) =====", Summary().Split({Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries))
    End Sub

    ''' <summary>Waits (at most <paramref name="k_timeoutMs"/>) until every queued line is on disk. Never throws.</summary>
    Public Sub Flush(Optional k_timeoutMs As Integer = 2000)
        Try
            Dim k_limit As Long = _clock.ElapsedMilliseconds + k_timeoutMs
            While _queue.Count > 0 AndAlso _clock.ElapsedMilliseconds < k_limit
                Threading.Thread.Sleep(10)
            End While
            ' The batch the writer has already taken out of the queue is being written: give it a moment.
            Threading.Thread.Sleep(30)
        Catch ex As Exception
            Trace.WriteLine("PdfV2Log.Flush failure: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Empties the log file (what is still queued is written first, so nothing old lands in the emptied file). True = emptied or
    ''' nothing to empty. Never throws.
    ''' </summary>
    Public Function ClearFile() As Boolean
        Try
            Flush()
            Dim k_file As String = LogPaths.Combine(FileNameOnly)
            If Not File.Exists(k_file) Then Return True
            Using k_stream As New FileStream(k_file, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite)
            End Using
            Return True
        Catch ex As Exception
            Trace.WriteLine("PdfV2Log.ClearFile failure: " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>The full path of the log file (nothing is created).</summary>
    Public Function FilePath() As String
        Return LogPaths.Combine(FileNameOnly)
    End Function

    Private Sub EnsureWriter()
        If _writer IsNot Nothing Then Return
        SyncLock _gate
            If _writer IsNot Nothing Then Return
            _writer = New Threading.Thread(AddressOf DrainQueue) With {.IsBackground = True, .Name = "PdfV2Log writer"}
            _writer.Start()
            If Not _handlerWired Then
                _handlerWired = True
                AddHandler AppDomain.CurrentDomain.ProcessExit, Sub(k_sender, k_args) Flush(1500)
            End If
        End SyncLock
    End Sub

    ' Background thread: appends the queued lines in batches. Must not throw.
    Private Sub DrainQueue()
        Try
            LogPaths.EnsureLogsDirectory()
            Dim k_file As String = LogPaths.Combine(FileNameOnly)
            Dim k_batch As New StringBuilder()
            For Each k_line As String In _queue.GetConsumingEnumerable()
                k_batch.Clear()
                k_batch.AppendLine(k_line)
                Dim k_more As String = Nothing
                While k_batch.Length < 200000 AndAlso _queue.TryTake(k_more)
                    k_batch.AppendLine(k_more)
                End While
                Try
                    LogRotation.Roll(k_file)
                    File.AppendAllText(k_file, k_batch.ToString(), New UTF8Encoding(True))
                Catch ex As IOException
                    Trace.WriteLine("PdfV2Log.DrainQueue write failure: " & ex.Message)
                End Try
            Next
        Catch ex As Exception
            Trace.WriteLine("PdfV2Log.DrainQueue failure: " & ex.Message)
        End Try
    End Sub

End Module

' ── PdfV2Viewer: members only the bench uses ───────────────────────────────────

Partial Public NotInheritable Class PdfV2Viewer

    ''' <summary>
    ''' True (default) = the document goes in through the control's <c>src</c> property (<c>file:///…</c>); False =
    ''' <c>LoadFile</c>. Read at each load.
    ''' </summary>
    Public Property LoadThroughSrc As Boolean = True

    ''' <summary>The operator says the document LOOKS loaded: written with the time since the load and the whole tree at that moment.</summary>
    Public Sub MarkOperatorSeen()
        Try
            V($"+{Elapsed()} ms >>>>> OPERATOR: the document is seen loaded <<<<< form={DescribeForm()} foreground={Describe(AdobeNativeMethods.GetForegroundWindow())}")
            Dim k_layout As AdobeLayout = If(_host IsNot Nothing AndAlso _host.IsHandleCreated, ReadLayout(), New AdobeLayout())
            V($"+{Elapsed()} ms state seen by the operator on {HostDocText()}: {LayoutFacts(k_layout)}")
            CheckDrift("operator saw it loaded")
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.MarkOperatorSeen", ex)
        End Try
    End Sub

End Class

' ── PdfV2Events: the bench's snapshot ───────────────────────────────────────────

Partial Public Module PdfV2Events

    ''' <summary>
    ''' Every top-level window of an Adobe process RIGHT NOW (visible or not): hwnd, class, caption, process, visibility,
    ''' rectangle, owner window -- and, with <paramref name="k_withChildren"/>, the children of each. Written to the log and
    ''' returned, one line per window. For the bench: what Adobe has open at this moment.
    ''' </summary>
    Public Function SnapshotAdobeWindows(k_reason As String, k_withChildren As Boolean) As List(Of String)
        Dim k_found As New List(Of IntPtr)()
        Try
            AdobeNativeMethods.EnumWindows(
                Function(k_h, k_l)
                    If IsAdobePid(AdobeNativeMethods.OwnerPid(k_h)) Then k_found.Add(k_h)
                    Return True
                End Function, IntPtr.Zero)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Events.SnapshotAdobeWindows", ex)
        End Try
        PdfV2Log.Count("hub.snapshot")
        Dim k_lines As New List(Of String)()
        For Each k_h As IntPtr In k_found
            k_lines.Add(DescribeWindow(k_h))
        Next
        PdfV2Log.WriteBlock("Snapshot", $"ADOBE WINDOWS NOW ({k_reason}): {k_found.Count} top-level window(s)", k_lines)
        If k_withChildren Then
            For Each k_h As IntPtr In k_found
                DumpChildren(k_h, "snapshot children")
            Next
        End If
        Return k_lines
    End Function

End Module
