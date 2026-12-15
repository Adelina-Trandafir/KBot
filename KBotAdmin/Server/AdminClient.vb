Option Strict On
Imports System.Text
Imports System.Text.Json
Imports System.Threading

''' <summary>A refusal or a failure reported by the server half (admin_cli.py), already readable.</summary>
Public Class AdminException
    Inherits Exception

    Public Sub New(k_message As String)
        MyBase.New(k_message)
    End Sub

    Public Sub New(k_message As String, k_inner As Exception)
        MyBase.New(k_message, k_inner)
    End Sub
End Class

''' <summary>
''' The connection dropped while a streamed command was already running on the server, before its answer came
''' (slice ME07-03). The server may well have gone on with the work.
''' </summary>
Public Class AdminLinkLostException
    Inherits AdminException

    Public Sub New(k_message As String)
        MyBase.New(k_message)
    End Sub

    Public Sub New(k_message As String, k_inner As Exception)
        MyBase.New(k_message, k_inner)
    End Sub
End Class

''' <summary>
''' The one door to the server (slice ME01): every call runs <c>routes.admin_cli.admin_cli</c> over SSH
''' and reads back the single JSON object it prints. Calls are serialized (one command at a time on
''' the one session), which also keeps the schema sync from overlapping with a refresh.
''' </summary>
Public NotInheritable Class AdminClient
    Implements IDisposable

    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {
        .PropertyNameCaseInsensitive = True,
        .PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    }

    Private ReadOnly _settings As AdminSettings
    Private ReadOnly _gate As New SemaphoreSlim(1, 1)
    Private _ssh As SshSession

    Public Sub New(k_settings As AdminSettings)
        _settings = k_settings
    End Sub

    Public ReadOnly Property Settings As AdminSettings
        Get
            Return _settings
        End Get
    End Property

    Public ReadOnly Property IsConnected As Boolean
        Get
            Return _ssh IsNot Nothing AndAlso _ssh.IsConnected
        End Get
    End Property

    ''' <summary>The fingerprint the server showed on the last connect (for the operator to pin).</summary>
    Public ReadOnly Property ObservedFingerprint As String
        Get
            Return If(_ssh Is Nothing, String.Empty, _ssh.ObservedFingerprint)
        End Get
    End Property

    Public Async Function ConnectAsync() As Task
        Dim k_failure As Exception = Nothing
        ServerWork.Begin()
        Try
            Await _gate.WaitAsync().ConfigureAwait(True)
            Try
                If _ssh IsNot Nothing Then _ssh.Dispose()
                _ssh = New SshSession(_settings)
                Dim k_session As SshSession = _ssh
                Await Task.Run(Sub() k_session.Connect()).ConfigureAwait(True)
            Finally
                _gate.Release()
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("AdminClient.ConnectAsync", ex)
            k_failure = ex
            Throw
        Finally
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>
    ''' The session, connected again when the server (or a firewall) dropped it while the program sat idle. Runs on a
    ''' worker thread inside the gate. Before the first connect there is nothing to repeat, so that is an error.
    ''' </summary>
    Private Function LiveSession() As SshSession
        If _ssh Is Nothing Then Throw New AdminException("Nu există conexiune la server. Conectați-vă mai întâi.")
        If _ssh.IsConnected Then Return _ssh
        Dim k_fresh As New SshSession(_settings)
        Try
            k_fresh.Connect()
        Catch ex As Exception
            k_fresh.Dispose()
            Throw
        End Try
        _ssh.Dispose()
        _ssh = k_fresh
        Return _ssh
    End Function

    ' ------------------------------------------------------------------
    ' Commands
    ' ------------------------------------------------------------------

    ''' <summary>Single-quotes a value for the remote shell.</summary>
    Public Shared Function Quote(k_value As String) As String
        Return "'" & If(k_value, String.Empty).Replace("'", "'\''") & "'"
    End Function

    Private Function CliCommand(k_verb As String, k_args As IEnumerable(Of String), Optional k_timing As Boolean = False) As String
        Dim k_sb As New StringBuilder()
        k_sb.Append("cd ").Append(Quote(_settings.RemoteRoot))
        ' ME02-09: KBOT_ADMIN_TIMING=1 makes admin_cli print its stage times on stderr (a server file not yet published ignores it).
        k_sb.Append(" && ").Append(If(k_timing, "KBOT_ADMIN_TIMING=1 ", String.Empty)).Append("PYTHONIOENCODING=utf-8 PYTHONUNBUFFERED=1 ").Append(Quote(_settings.RemotePython))
        k_sb.Append(" -m routes.admin_cli.admin_cli ").Append(k_verb)
        For Each k_arg As String In k_args
            k_sb.Append(" ").Append(Quote(k_arg))
        Next
        Return k_sb.ToString()
    End Function

    ''' <summary>Runs one admin_cli verb and returns its <c>data</c> element, or throws AdminException.</summary>
    Public Async Function CallRawAsync(k_verb As String, ParamArray k_args As String()) As Task(Of JsonElement)
        Dim k_failure As Exception = Nothing
        Dim k_times As New CallTimingLog.CallTimes()
        Dim k_result As SshResult = Nothing
        ServerWork.Begin()
        Try
            Dim k_command As String = CliCommand(k_verb, k_args, True)
            CallTimingLog.WriteStart(k_verb, k_args)
            Dim k_gateStart As Long = Stopwatch.GetTimestamp()
            Await _gate.WaitAsync().ConfigureAwait(True)
            k_times.GateWaitMs = CLng(Stopwatch.GetElapsedTime(k_gateStart).TotalMilliseconds)
            Try
                k_result = Await Task.Run(
                    Function()
                        Dim k_connectStart As Long = Stopwatch.GetTimestamp()
                        Dim k_session As SshSession = LiveSession()
                        k_times.ReconnectMs = CLng(Stopwatch.GetElapsedTime(k_connectStart).TotalMilliseconds)
                        Dim k_runStart As Long = Stopwatch.GetTimestamp()
                        Try
                            Return k_session.Run(k_command)
                        Finally
                            k_times.SshMs = CLng(Stopwatch.GetElapsedTime(k_runStart).TotalMilliseconds)
                        End Try
                    End Function).ConfigureAwait(True)
            Finally
                _gate.Release()
            End Try
            k_times.OutChars = k_result.StdOut.Length
            Dim k_parseStart As Long = Stopwatch.GetTimestamp()
            Try
                Return ParseEnvelope(k_result)
            Finally
                k_times.ParseMs = CLng(Stopwatch.GetElapsedTime(k_parseStart).TotalMilliseconds)
            End Try
        Catch ex As Exception
            ' A refusal of the server (AdminException) is logged here too, before ErrorWorking goes out.
            GlobalErrorLog.Write("AdminClient.CallRawAsync", ex)
            k_times.Outcome = "FAIL"
            k_failure = ex
            Throw
        Finally
            CallTimingLog.Write(k_verb, k_args, k_times, If(k_result Is Nothing, String.Empty, k_result.StdErr))
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>
    ''' ME02-10: like <see cref="CallAsync"/> but on its OWN SSH connection, outside the gate (so a slow read of sizes does not hold up every other call)
    ''' and with a time limit. For read-only verbs that nothing else waits for. After the limit the connection is closed and the call fails with a
    ''' readable message; the server may still finish the work by itself.
    ''' </summary>
    Public Async Function CallSideAsync(Of T)(k_timeoutSeconds As Integer, k_verb As String, ParamArray k_args As String()) As Task(Of T)
        Dim k_failure As Exception = Nothing
        Dim k_times As New CallTimingLog.CallTimes()
        Dim k_result As SshResult = Nothing
        ServerWork.Begin()
        Try
            CallTimingLog.WriteStart(k_verb & " (own connection)", k_args)
            Dim k_command As String = CliCommand(k_verb, k_args, True)
            Dim k_data As JsonElement
            Using k_session As New SshSession(_settings)
                Dim k_work As Task(Of SshResult) = Task.Run(
                    Function()
                        Dim k_connectStart As Long = Stopwatch.GetTimestamp()
                        k_session.Connect()
                        k_times.ReconnectMs = CLng(Stopwatch.GetElapsedTime(k_connectStart).TotalMilliseconds)
                        Dim k_runStart As Long = Stopwatch.GetTimestamp()
                        Try
                            Return k_session.Run(k_command)
                        Finally
                            k_times.SshMs = CLng(Stopwatch.GetElapsedTime(k_runStart).TotalMilliseconds)
                        End Try
                    End Function)
                Dim k_first As Task = Await Task.WhenAny(k_work, Task.Delay(TimeSpan.FromSeconds(k_timeoutSeconds))).ConfigureAwait(True)
                If Not ReferenceEquals(k_first, k_work) Then
                    k_times.Outcome = "TIMEOUT"
                    k_times.SshMs = k_timeoutSeconds * 1000L
                    k_session.Dispose()   ' closes the connection; the worker then ends with an error that is only logged
                    Dim k_observed As Task = k_work.ContinueWith(Sub(k_late) GlobalErrorLog.Write("AdminClient.CallSideAsync (after the time limit)", k_late.Exception),
                                                                 TaskContinuationOptions.OnlyOnFaulted)
                    Throw New AdminException("Serverul nu a răspuns în " & k_timeoutSeconds.ToString(Globalization.CultureInfo.InvariantCulture) & " s (" & k_verb & ").")
                End If
                k_result = Await k_work.ConfigureAwait(True)
            End Using
            k_times.OutChars = k_result.StdOut.Length
            Dim k_parseStart As Long = Stopwatch.GetTimestamp()
            k_data = ParseEnvelope(k_result)
            k_times.ParseMs = CLng(Stopwatch.GetElapsedTime(k_parseStart).TotalMilliseconds)
            Try
                Return JsonSerializer.Deserialize(Of T)(k_data.GetRawText(), JsonOptions)
            Catch ex As JsonException
                Throw New AdminException("Răspunsul serverului nu a putut fi citit (" & k_verb & ").", ex)
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("AdminClient.CallSideAsync", ex)
            If k_times.Outcome = "ok" Then k_times.Outcome = "FAIL"
            k_failure = ex
            Throw
        Finally
            CallTimingLog.Write(k_verb & " (own connection)", k_args, k_times, If(k_result Is Nothing, String.Empty, k_result.StdErr))
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>Runs one admin_cli verb and reads its data as <typeparamref name="T"/>.</summary>
    Public Async Function CallAsync(Of T)(k_verb As String, ParamArray k_args As String()) As Task(Of T)
        ' The reading of the answer counts as server work too: a failure to read it ends in ErrorWorking.
        Dim k_failure As Exception = Nothing
        ServerWork.Begin()
        Try
            Dim k_data As JsonElement = Await CallRawAsync(k_verb, k_args).ConfigureAwait(True)
            Try
                Return JsonSerializer.Deserialize(Of T)(k_data.GetRawText(), JsonOptions)
            Catch ex As JsonException
                GlobalErrorLog.Write("AdminClient.CallAsync", ex)
                Throw New AdminException("Răspunsul serverului nu a putut fi citit (" & k_verb & ").", ex)
            End Try
        Catch ex As Exception
            ' Already logged by CallRawAsync or by the JSON catch above.
            k_failure = ex
            Throw
        Finally
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>
    ''' Runs an admin_cli verb that prints progress lines (<c>LINE&lt;TAB&gt;text</c>) before its JSON answer and
    ''' hands each progress text to <paramref name="k_onLine"/> as it arrives (on a worker thread).
    ''' </summary>
    Public Async Function CallStreamAsync(Of T)(k_verb As String, k_onLine As Action(Of String), ParamArray k_args As String()) As Task(Of T)
        Dim k_failure As Exception = Nothing
        ServerWork.Begin()
        Try
            Dim k_command As String = CliCommand(k_verb, k_args)
            Const LinkLost As String = "Legătura cu serverul s-a rupt înainte de răspunsul final."
            Dim k_started As Boolean = False   ' a progress line arrived, so the command is running there
            Dim k_result As SshResult
            Try
                k_result = Await StreamAsync(k_command,
                    Sub(k_line)
                        If k_line.StartsWith("LINE" & vbTab, StringComparison.Ordinal) Then
                            k_started = True
                            k_onLine?.Invoke(k_line.Substring(5))
                        End If
                    End Sub).ConfigureAwait(True)
            Catch ex As Exception When k_started AndAlso (TypeOf ex Is Renci.SshNet.Common.SshException OrElse
                                                          TypeOf ex Is Net.Sockets.SocketException OrElse
                                                          TypeOf ex Is IO.IOException OrElse TypeOf ex Is ObjectDisposedException)
                Throw New AdminLinkLostException(LinkLost, ex)
            End Try
            ' A dropped channel may also end quietly: no exit status and no JSON answer.
            If k_started AndAlso k_result.ExitStatus = -1 AndAlso AnswerLine(k_result.StdOut) = String.Empty Then
                Throw New AdminLinkLostException(LinkLost)
            End If
            Dim k_data As JsonElement = ParseEnvelope(k_result)
            Return JsonSerializer.Deserialize(Of T)(k_data.GetRawText(), JsonOptions)
        Catch ex As JsonException
            GlobalErrorLog.Write("AdminClient.CallStreamAsync", ex)
            Dim k_unreadable As New AdminException("Răspunsul serverului nu a putut fi citit (" & k_verb & ").", ex)
            k_failure = k_unreadable
            Throw k_unreadable
        Catch ex As Exception
            ' A refusal of the server (AdminException) is logged here too, before ErrorWorking goes out.
            GlobalErrorLog.Write("AdminClient.CallStreamAsync", ex)
            k_failure = ex
            Throw
        Finally
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>
    ''' Runs an admin_cli verb whose output is a stream of JSON lines too big to keep (the local backup, ME02): each stdout line
    ''' goes to <paramref name="k_onLine"/> on a worker thread and nothing is accumulated. The answer holds the exit status and the tail of stderr.
    ''' </summary>
    Public Async Function StreamLinesAsync(k_onLine As Action(Of String), k_verb As String, ParamArray k_args As String()) As Task(Of SshResult)
        Dim k_failure As Exception = Nothing
        Dim k_label As String = CallTimingLog.StreamLabel(CliCommand(k_verb, k_args))
        Dim k_gateMs As Long = 0
        Dim k_runMs As Long = 0
        Dim k_lines As Long = 0
        Dim k_chars As Long = 0
        Dim k_exit As Integer = -1
        Dim k_outcome As String = "ok"
        ServerWork.Begin()
        Try
            Dim k_command As String = CliCommand(k_verb, k_args)
            CallTimingLog.WriteStreamStart(k_label)
            Dim k_counted As Action(Of String) =
                Sub(k_line)
                    k_lines += 1   ' (one worker thread at a time reads the stream)
                    k_chars += k_line.Length
                    k_onLine?.Invoke(k_line)
                End Sub
            Dim k_gateStart As Long = Stopwatch.GetTimestamp()
            Await _gate.WaitAsync().ConfigureAwait(True)
            k_gateMs = CLng(Stopwatch.GetElapsedTime(k_gateStart).TotalMilliseconds)
            Dim k_runStart As Long = Stopwatch.GetTimestamp()
            Try
                Dim k_result As SshResult = Await Task.Run(Function() LiveSession().RunStreamingLean(k_command, k_counted)).ConfigureAwait(True)
                k_exit = k_result.ExitStatus
                Return k_result
            Finally
                k_runMs = CLng(Stopwatch.GetElapsedTime(k_runStart).TotalMilliseconds)
                _gate.Release()
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("AdminClient.StreamLinesAsync", ex)
            k_outcome = "FAIL"
            k_failure = ex
            Throw
        Finally
            CallTimingLog.WriteStream(k_label, k_gateMs, k_runMs, k_lines, k_chars, k_exit, k_outcome)
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>Puts a small file on the server (own SFTP connection, owner-only permissions).</summary>
    Public Async Function UploadBytesAsync(k_bytes As Byte(), k_remotePath As String) As Task
        Dim k_failure As Exception = Nothing
        ServerWork.Begin()
        Try
            Await Task.Run(
                Sub()
                    Using k_sftp As New SftpSession(_settings)
                        k_sftp.Connect()
                        k_sftp.UploadBytes(k_bytes, k_remotePath)
                    End Using
                End Sub).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("AdminClient.UploadBytesAsync", ex)
            k_failure = ex
            Throw
        Finally
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>
    ''' Brings a file of the server to this PC (own SFTP connection). It is written beside the target first and moved over it only when complete,
    ''' so a download that fails leaves an earlier file of the same name as it was.
    ''' </summary>
    Public Async Function DownloadFileAsync(k_remotePath As String, k_localPath As String) As Task
        Dim k_failure As Exception = Nothing
        ServerWork.Begin()
        Try
            Await Task.Run(
                Sub()
                    Dim k_part As String = k_localPath & ".part"
                    Try
                        Using k_sftp As New SftpSession(_settings)
                            k_sftp.Connect()
                            k_sftp.DownloadFile(k_remotePath, k_part)
                        End Using
                        IO.File.Move(k_part, k_localPath, True)
                    Finally
                        If IO.File.Exists(k_part) Then IO.File.Delete(k_part)
                    End Try
                End Sub).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("AdminClient.DownloadFileAsync", ex)
            k_failure = ex
            Throw
        Finally
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>Removes a file this program put on the server (best effort cleanup is the caller's choice).</summary>
    Public Async Function DeleteRemoteAsync(k_remotePath As String) As Task
        Dim k_failure As Exception = Nothing
        ServerWork.Begin()
        Try
            Await Task.Run(
                Sub()
                    Using k_sftp As New SftpSession(_settings)
                        k_sftp.Connect()
                        k_sftp.DeleteRemote(k_remotePath)
                    End Using
                End Sub).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("AdminClient.DeleteRemoteAsync", ex)
            k_failure = ex
            Throw
        Finally
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>
    ''' Runs an arbitrary command line on the server and streams its lines (the schema sync). The line
    ''' handler runs on a worker thread.
    ''' </summary>
    Public Async Function StreamAsync(k_commandLine As String, k_onLine As Action(Of String)) As Task(Of SshResult)
        Dim k_failure As Exception = Nothing
        Dim k_label As String = CallTimingLog.StreamLabel(k_commandLine)
        Dim k_gateMs As Long = 0
        Dim k_runMs As Long = 0
        Dim k_lines As Long = 0
        Dim k_chars As Long = 0
        Dim k_exit As Integer = -1
        Dim k_outcome As String = "ok"
        ServerWork.Begin()
        Try
            CallTimingLog.WriteStreamStart(k_label)
            Dim k_counted As Action(Of String) =
                Sub(k_line)
                    k_lines += 1
                    k_chars += k_line.Length
                    k_onLine?.Invoke(k_line)
                End Sub
            Dim k_gateStart As Long = Stopwatch.GetTimestamp()
            Await _gate.WaitAsync().ConfigureAwait(True)
            k_gateMs = CLng(Stopwatch.GetElapsedTime(k_gateStart).TotalMilliseconds)
            Dim k_runStart As Long = Stopwatch.GetTimestamp()
            Try
                Dim k_result As SshResult = Await Task.Run(Function() LiveSession().RunStreaming(k_commandLine, k_counted)).ConfigureAwait(True)
                k_exit = k_result.ExitStatus
                Return k_result
            Finally
                k_runMs = CLng(Stopwatch.GetElapsedTime(k_runStart).TotalMilliseconds)
                _gate.Release()
            End Try
        Catch ex As Exception
            ' A refusal (AdminException, no session yet) is logged here too, before ErrorWorking goes out.
            GlobalErrorLog.Write("AdminClient.StreamAsync", ex)
            k_outcome = "FAIL"
            k_failure = ex
            Throw
        Finally
            CallTimingLog.WriteStream(k_label, k_gateMs, k_runMs, k_lines, k_chars, k_exit, k_outcome)
            ServerWork.Done(k_failure)
        End Try
    End Function

    ''' <summary>
    ''' The schema_sync command line, as AvacontPush builds it. Targets Nothing/empty = every unit
    ''' database (the server discovers them). <paramref name="k_allowDestructive"/> pipes the typed «DA»
    ''' the command line asks for; the caller has already asked the operator.
    ''' </summary>
    Public Function SyncCommand(k_mode As String, k_targets As String, k_viewOnly As Boolean, k_allowDestructive As Boolean,
                                Optional k_tables As String = "", Optional k_planToken As String = "") As String
        If k_mode <> "SAFE" AndAlso k_mode <> "FORCE" Then Throw New ArgumentException("Mod necunoscut: " & k_mode, NameOf(k_mode))
        ' ME21-01: k_tables limits the comparison (plan only); k_planToken runs the plan that was shown instead of comparing again.
        If Not String.IsNullOrWhiteSpace(k_tables) AndAlso Not k_viewOnly Then Throw New ArgumentException("Tabelele limiteaza doar planul, nu executia.", NameOf(k_tables))
        If Not String.IsNullOrWhiteSpace(k_planToken) Then
            If k_viewOnly Then Throw New ArgumentException("Amprenta planului se dă doar la execuție.", NameOf(k_planToken))
            If Not PlanTokenFormat.IsMatch(k_planToken) Then Throw New ArgumentException("Amprenta planului nu e valida: " & k_planToken, NameOf(k_planToken))
        End If
        Dim k_sb As New StringBuilder()
        k_sb.Append("cd ").Append(Quote(_settings.RemoteRoot)).Append(" && ")
        If k_allowDestructive AndAlso Not k_viewOnly Then k_sb.Append("printf 'DA\n' | ")
        k_sb.Append("PYTHONIOENCODING=utf-8 PYTHONUNBUFFERED=1 ").Append(Quote(_settings.RemotePython))
        k_sb.Append(" -m routes.schema_sync.schema_sync --mode ").Append(k_mode)
        If Not String.IsNullOrWhiteSpace(k_targets) Then k_sb.Append(" --targets ").Append(Quote(k_targets))
        If Not String.IsNullOrWhiteSpace(k_tables) Then k_sb.Append(" --tables ").Append(Quote(k_tables))
        If k_viewOnly Then
            k_sb.Append(" --view")
        ElseIf String.IsNullOrWhiteSpace(k_planToken) Then
            k_sb.Append(" --run")
        Else
            k_sb.Append(" --run-plan ").Append(Quote(k_planToken))
        End If
        If k_allowDestructive AndAlso Not k_viewOnly Then k_sb.Append(" --allow-destructive")
        Return k_sb.ToString()
    End Function

    ''' <summary>The fingerprint the server prints for a plan (16 hex digits); anything else never reaches the command line.</summary>
    Private Shared ReadOnly PlanTokenFormat As New System.Text.RegularExpressions.Regex("^[0-9a-f]{8,64}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant)

    ' ------------------------------------------------------------------

    ''' <summary>The JSON answer in what a command printed, or an empty string.</summary>
    Private Shared Function AnswerLine(k_stdOut As String) As String
        ' The JSON is the last line that starts with "{": anything the interpreter printed before it
        ' (a warning) must not break the read.
        Dim k_json As String = String.Empty
        For Each k_line As String In k_stdOut.Split({ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries)
            Dim k_trim As String = k_line.Trim()
            If k_trim.StartsWith("{", StringComparison.Ordinal) Then k_json = k_trim
        Next
        Return k_json
    End Function

    Private Shared Function ParseEnvelope(k_result As SshResult) As JsonElement
        Dim k_json As String = AnswerLine(k_result.StdOut)
        If k_json = String.Empty Then
            Dim k_err As String = k_result.StdErr.Trim()
            If k_err.Length > 600 Then k_err = k_err.Substring(k_err.Length - 600)
            Throw New AdminException("Serverul nu a răspuns cu date (cod " & k_result.ExitStatus & "). " & k_err)
        End If
        Try
            Using k_doc As JsonDocument = JsonDocument.Parse(k_json)
                Dim k_root As JsonElement = k_doc.RootElement
                Dim k_ok As JsonElement
                If Not k_root.TryGetProperty("ok", k_ok) Then Throw New AdminException("Răspuns necunoscut de la server.")
                If k_ok.ValueKind <> JsonValueKind.True Then
                    Dim k_message As JsonElement
                    Dim k_text As String = If(k_root.TryGetProperty("error", k_message), k_message.GetString(), "Eroare necunoscută.")
                    Throw New AdminException(k_text)
                End If
                Dim k_data As JsonElement
                If Not k_root.TryGetProperty("data", k_data) Then Throw New AdminException("Răspunsul serverului nu are date.")
                Return k_data.Clone()
            End Using
        Catch ex As JsonException
            Throw New AdminException("Răspunsul serverului nu este JSON valid.", ex)
        End Try
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        If _ssh IsNot Nothing Then _ssh.Dispose()
        _gate.Dispose()
    End Sub

End Class
