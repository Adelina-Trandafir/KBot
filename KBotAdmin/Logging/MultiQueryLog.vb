Option Strict On
Imports System.Globalization
Imports System.IO
Imports System.Text

''' <summary>
''' SLICE-ME23-05: the local record of what «Interogări pe baze» ran as a script (anything but plain reads, SLICE-ME23-08): <c>&lt;AppDir&gt;\Logs\interogari_baze.log</c>, one file on this PC, nothing goes to the server.
''' A run is written in three steps: the start (who, which databases, the exact statements) BEFORE the server is called; one line per database and statement when the answer
''' comes; the end line. If the call itself fails, one line says so (the state of the databases is then not known unless the server refused the text).
''' Unlike <see cref="OnceLog"/>, the start line is a condition: when it cannot be written the run does not start, because a write nobody can trace must not happen.
''' The text is ASCII on purpose (a log is read in any editor); the SQL is written exactly as sent. Reads are not logged.
''' </summary>
Public Module MultiQueryLog

    Private ReadOnly Gate As New Object()

    Private Function LogPath() As String
        Return Path.Combine(AppContext.BaseDirectory, "Logs", "interogari_baze.log")
    End Function

    ''' <summary>Appends the lines under the lock; False (and the error in the global log) when the file cannot be written.</summary>
    Private Function Append(k_lines As IEnumerable(Of String)) As Boolean
        Try
            SyncLock Gate
                Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "Logs"))
                Dim k_text As New StringBuilder()
                Dim k_stamp As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)
                For Each k_line As String In k_lines
                    k_text.Append(k_stamp).Append("  ").AppendLine(k_line)
                Next
                File.AppendAllText(LogPath(), k_text.ToString(), New UTF8Encoding(False))
            End SyncLock
            Return True
        Catch ex As IOException
            GlobalErrorLog.Write("MultiQueryLog.Append", ex)
            Return False
        Catch ex As UnauthorizedAccessException
            GlobalErrorLog.Write("MultiQueryLog.Append", ex)
            Return False
        End Try
    End Function

    ''' <summary>The statement as lines of the log: its number, then the text as typed, every line indented.</summary>
    Private Function StatementLines(k_statements As IReadOnlyList(Of String)) As List(Of String)
        Dim k_lines As New List(Of String)()
        For k_i As Integer = 0 To k_statements.Count - 1
            Dim k_parts As String() = k_statements(k_i).Replace(vbCr, String.Empty).Split(ControlChars.Lf)
            k_lines.Add("   instructiunea " & (k_i + 1).ToString(CultureInfo.InvariantCulture) & ":")
            For Each k_part As String In k_parts
                k_lines.Add("      " & k_part)
            Next
        Next
        Return k_lines
    End Function

    ''' <summary>
    ''' Writes the start of a run. Returns its id (short, to tie the lines of one run together), or an empty text when the log cannot be written; then the caller must not run anything.
    ''' </summary>
    Public Function BeginRun(k_dbs As IReadOnlyList(Of String), k_statements As IReadOnlyList(Of String)) As String
        Dim k_id As String = Guid.NewGuid().ToString("N").Substring(0, 8)
        Dim k_lines As New List(Of String) From {
            "RULARE " & k_id & " - START (script) - utilizator Windows " & Environment.UserName & ", calculator " & Environment.MachineName,
            "   baze (" & k_dbs.Count.ToString(CultureInfo.InvariantCulture) & "): " & String.Join(", ", k_dbs)
        }
        k_lines.AddRange(StatementLines(k_statements))
        k_lines.Add("   se trimite la server")
        Return If(Append(k_lines), k_id, String.Empty)
    End Function

    ''' <summary>The operator was asked and said no: nothing ran.</summary>
    Public Sub Declined(k_dbs As IReadOnlyList(Of String), k_statements As IReadOnlyList(Of String))
        Dim k_lines As New List(Of String) From {
            "RULARE ANULATA de operator la confirmare (nu s-a trimis nimic) - baze (" & k_dbs.Count.ToString(CultureInfo.InvariantCulture) & "): " & String.Join(", ", k_dbs)
        }
        k_lines.AddRange(StatementLines(k_statements))
        Append(k_lines)
    End Sub

    ''' <summary>One line per database and statement of the answer, then the end line.</summary>
    Public Sub Answer(k_id As String, k_results As IReadOnlyList(Of MultiQueryResult))
        Dim k_lines As New List(Of String)()
        Dim k_ok As Integer = 0
        Dim k_bad As Integer = 0
        For Each k_result As MultiQueryResult In k_results
            Dim k_head As String = "   " & k_result.Db & "  instructiunea " & (k_result.Statement + 1).ToString(CultureInfo.InvariantCulture) & "  "
            If k_result.ErrorText.Length > 0 Then
                k_bad += 1
                k_lines.Add(k_head & "EROARE: " & k_result.ErrorText.Replace(vbCr, " ").Replace(vbLf, " "))
            Else
                k_ok += 1
                k_lines.Add(k_head & If(k_result.ReturnedRows, "OK, randuri intoarse: " & k_result.RowCount.ToString(CultureInfo.InvariantCulture),
                                        "OK, randuri afectate: " & k_result.AffectedRows.ToString(CultureInfo.InvariantCulture)))
            End If
            If k_result.Note.Length > 0 Then k_lines.Add(k_head & "NOTA: " & k_result.Note)
        Next
        k_lines.Add("RULARE " & k_id & " - GATA: " & k_ok.ToString(CultureInfo.InvariantCulture) & " reusite, " & k_bad.ToString(CultureInfo.InvariantCulture) & " cu eroare sau sarite")
        Append(k_lines)
    End Sub

    ''' <summary>The call failed: the server may have refused the text (nothing ran) or the line may have dropped half-way (unknown).</summary>
    Public Sub CallFailed(k_id As String, k_message As String)
        Append({"RULARE " & k_id & " - APEL ESUAT: " & k_message.Replace(vbCr, " ").Replace(vbLf, " "),
                "   daca mesajul nu e un refuz al serverului, nu se stie ce s-a executat: verificati bazele"})
    End Sub

End Module
