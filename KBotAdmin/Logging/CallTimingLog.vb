Option Strict On
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.Json

''' <summary>
''' Slice ME02-09: how long every call to the server takes and where the time goes, one line per call, appended to
''' <c>&lt;AppDir&gt;\Logs\apeluri_server.log</c>. The client side (waiting for the gate, reconnecting, the SSH command, reading the answer)
''' is measured here; the server side (Python start and imports, MariaDB connection, metadata queries) comes from the TIMING line that
''' admin_cli prints on stderr when asked. A server file that is not yet published has no such line: the log then shows the client side only.
''' Only the verb and the harmless options (--db, --table, --offset, --limit, --mode) are written, never other arguments (they can hold passwords or SQL).
''' A trace must never break the work it traces, so a failed write is dropped.
''' </summary>
Public Module CallTimingLog

    Private ReadOnly Gate As New Object()
    Private ReadOnly SafeOptions As New HashSet(Of String)({"--db", "--table", "--offset", "--limit", "--mode", "--state", "--name"}, StringComparer.Ordinal)

    ''' <summary>What one call measured on this side, in milliseconds.</summary>
    Public NotInheritable Class CallTimes
        Public Property GateWaitMs As Long
        Public Property ReconnectMs As Long
        Public Property SshMs As Long
        Public Property ParseMs As Long
        Public Property OutChars As Integer
        Public Property Outcome As String = "ok"
    End Class

    ''' <summary>The line written when a call STARTS, so a call that never ends (a server that does not answer) is still visible in the log.</summary>
    Public Sub WriteStart(k_verb As String, k_args As String())
        Try
            Append("START " & Describe(k_verb, k_args))
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            ' Dropped on purpose: see the summary.
        End Try
    End Sub

    Private Function Describe(k_verb As String, k_args As String()) As String
        Dim k_sb As New StringBuilder()
        k_sb.Append("verb=").Append(k_verb)
        If k_args IsNot Nothing Then
            For k_i As Integer = 0 To k_args.Length - 2
                If SafeOptions.Contains(k_args(k_i)) Then k_sb.Append(" ").Append(k_args(k_i).TrimStart("-"c)).Append("=").Append(Clip(k_args(k_i + 1)))
            Next
        End If
        Return k_sb.ToString()
    End Function

    ''' <summary>Slice ME02-12: the label of a streamed command line (module and first word after it), never its other arguments.</summary>
    Public Function StreamLabel(k_commandLine As String) As String
        Dim k_match As System.Text.RegularExpressions.Match = System.Text.RegularExpressions.Regex.Match(If(k_commandLine, String.Empty), "-m (\S+)( [^\s'-]\S*)?")
        Return If(k_match.Success, "verb=" & k_match.Groups(1).Value & k_match.Groups(2).Value, "verb=?") & " (stream)"
    End Function

    ''' <summary>Slice ME02-12: the end of a streamed call (a local copy, a schema sync): how long it waited for the gate, how long it ran, how much it sent.</summary>
    Public Sub WriteStream(k_label As String, k_gateMs As Long, k_runMs As Long, k_lines As Long, k_chars As Long, k_exit As Integer, k_outcome As String)
        Try
            Append(k_label & " | total=" & (k_gateMs + k_runMs).ToString(CultureInfo.InvariantCulture) & "ms gate=" & k_gateMs.ToString(CultureInfo.InvariantCulture) &
                   " ssh=" & k_runMs.ToString(CultureInfo.InvariantCulture) & " lines=" & k_lines.ToString(CultureInfo.InvariantCulture) &
                   " out=" & (k_chars \ 1024).ToString(CultureInfo.InvariantCulture) & "KB exit=" & k_exit.ToString(CultureInfo.InvariantCulture) & " " & k_outcome)
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            ' Dropped on purpose: see the summary.
        End Try
    End Sub

    Public Sub WriteStreamStart(k_label As String)
        Try
            Append("START " & k_label)
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            ' Dropped on purpose: see the summary.
        End Try
    End Sub

    Public Sub Write(k_verb As String, k_args As String(), k_times As CallTimes, k_stdErr As String)
        Try
            Dim k_sb As New StringBuilder(Describe(k_verb, k_args))
            Dim k_total As Long = k_times.GateWaitMs + k_times.ReconnectMs + k_times.SshMs + k_times.ParseMs
            k_sb.Append(" | total=").Append(k_total.ToString(CultureInfo.InvariantCulture)).Append("ms")
            k_sb.Append(" gate=").Append(k_times.GateWaitMs.ToString(CultureInfo.InvariantCulture))
            k_sb.Append(" reconnect=").Append(k_times.ReconnectMs.ToString(CultureInfo.InvariantCulture))
            k_sb.Append(" ssh=").Append(k_times.SshMs.ToString(CultureInfo.InvariantCulture))
            k_sb.Append(" parse=").Append(k_times.ParseMs.ToString(CultureInfo.InvariantCulture))
            k_sb.Append(" out=").Append((k_times.OutChars \ 1024).ToString(CultureInfo.InvariantCulture)).Append("KB")
            k_sb.Append(" ").Append(k_times.Outcome)
            k_sb.Append(" | ").Append(ServerPart(k_stdErr, k_times.SshMs))
            Append(k_sb.ToString())
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            ' Dropped on purpose: see the summary.
        End Try
    End Sub

    Private Function Clip(k_value As String) As String
        Dim k_text As String = If(k_value, String.Empty)
        Return If(k_text.Length > 40, k_text.Substring(0, 40), k_text)
    End Function

    ' The TIMING line of the server, as «server: ...». Without it, a note that says why.
    Private Function ServerPart(k_stdErr As String, k_sshMs As Long) As String
        For Each k_line As String In If(k_stdErr, String.Empty).Split({ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries)
            Dim k_trim As String = k_line.Trim()
            If Not k_trim.StartsWith("TIMING ", StringComparison.Ordinal) Then Continue For
            Try
            Using k_doc As JsonDocument = JsonDocument.Parse(k_trim.Substring(7))
                Dim k_root As JsonElement = k_doc.RootElement
                Dim k_totalMs As Double = Number(k_root, "total_ms")
                Dim k_sb As New StringBuilder("server: ")
                k_sb.Append("import=").Append(Number(k_root, "import_ms").ToString("0", CultureInfo.InvariantCulture))
                k_sb.Append(" connect=").Append(Number(k_root, "connect_ms").ToString("0", CultureInfo.InvariantCulture))
                k_sb.Append("(").Append(Number(k_root, "connects").ToString("0", CultureInfo.InvariantCulture)).Append(")")
                k_sb.Append(" meta=").Append(Number(k_root, "query_ms").ToString("0", CultureInfo.InvariantCulture))
                k_sb.Append("(").Append(Number(k_root, "queries").ToString("0", CultureInfo.InvariantCulture)).Append(")")
                k_sb.Append(" logs=").Append(Number(k_root, "logs_ms").ToString("0", CultureInfo.InvariantCulture))
                k_sb.Append(" run=").Append(Number(k_root, "run_ms").ToString("0", CultureInfo.InvariantCulture))
                k_sb.Append(" total=").Append(k_totalMs.ToString("0", CultureInfo.InvariantCulture))
                ' Outside the script: the Python interpreter starting, the SSH command and the answer travelling.
                k_sb.Append(" outside=").Append((k_sshMs - k_totalMs).ToString("0", CultureInfo.InvariantCulture))
                Dim k_slow As JsonElement
                If k_root.TryGetProperty("slowest", k_slow) AndAlso k_slow.ValueKind = JsonValueKind.Array Then
                    For Each k_item As JsonElement In k_slow.EnumerateArray()
                        k_sb.Append(" [").Append(Number(k_item, "ms").ToString("0", CultureInfo.InvariantCulture)).Append("ms ")
                        k_sb.Append(k_item.GetProperty("sql").GetString()).Append("]")
                    Next
                End If
                Return k_sb.ToString()
            End Using
            Catch ex As JsonException
                Return "server: TIMING line unreadable"
            End Try
        Next
        Return "server: no TIMING line (server file not published yet)"
    End Function

    Private Function Number(k_element As JsonElement, k_name As String) As Double
        Dim k_value As JsonElement
        If k_element.TryGetProperty(k_name, k_value) AndAlso k_value.ValueKind = JsonValueKind.Number Then Return k_value.GetDouble()
        Return 0
    End Function

    Private Sub Append(k_text As String)
        SyncLock Gate
            Dim k_dir As String = Path.Combine(AppContext.BaseDirectory, "Logs")
            Directory.CreateDirectory(k_dir)
            File.AppendAllText(Path.Combine(k_dir, "apeluri_server.log"),
                               DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) & "  " & k_text & Environment.NewLine)
        End SyncLock
    End Sub

End Module
