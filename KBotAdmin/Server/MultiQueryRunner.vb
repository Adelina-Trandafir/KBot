Option Strict On
Imports System.Globalization
Imports System.Runtime.ExceptionServices
Imports System.Text
Imports System.Text.Json
Imports System.Text.RegularExpressions

''' <summary>
''' SLICE-ME23-01: cuts the text of a query box into its statements (on «;» outside quotes and comments). A part with no code in it (only
''' spaces and comments) is dropped. The text that goes to the server keeps its comments.
''' SLICE-ME23-08: a line <c>DELIMITER xx</c> changes the separator (bodies of procedures and triggers), and an executable comment
''' (<c>/*! ... */</c>) counts as code.
''' </summary>
Public NotInheritable Class SqlSplitter

    Private Const Options As RegexOptions = RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant

    ''' <summary>The words a statement that only reads starts with: the server's <c>query-run-many</c> accepts nothing else (admin_query.py).</summary>
    ''' <remarks>SLICE-ME23-23: <c>ANALYZE [FORMAT=JSON] SELECT|WITH</c> runs the query and reports the real figures; it is a read (the server runs it in a READ ONLY transaction). <c>ANALYZE TABLE</c> is not.</remarks>
    Private Shared ReadOnly ReadStart As New Regex("^\s*(SELECT|WITH|SHOW|DESCRIBE|DESC|EXPLAIN|ANALYZE\s+(?:FORMAT\s*=\s*\w+\s+)?(?:SELECT|WITH))\b", Options Or RegexOptions.Compiled)
    ''' <summary>SLICE-ME23-23: a statement «EXPLAIN» / «ANALYZE» can be put in front of.</summary>
    Private Shared ReadOnly QueryStart As New Regex("^\s*(SELECT|WITH)\b", Options Or RegexOptions.Compiled)
    ''' <summary>What makes a read one that does more than read (or that the read-only call refuses): it then runs as a script.</summary>
    Private Shared ReadOnly MoreThanRead As New Regex("\bINTO\b|:=|\bFOR\s+UPDATE\b|\bLOCK\s+IN\s+SHARE\s+MODE\b", Options Or RegexOptions.Compiled)
    ''' <summary>A WHERE outside quotes and comments; used only to warn about a DELETE or an UPDATE that has none.</summary>
    Private Shared ReadOnly WhereWord As New Regex("\bWHERE\b", Options Or RegexOptions.Compiled)
    Private Shared ReadOnly SharedSchema As New Regex("\bAVACONT_(COMUN|SURSA)\b", Options Or RegexOptions.Compiled)
    Private Shared ReadOnly DelimiterLine As New Regex("\GDELIMITER[ \t]+(\S+)[^\n]*", Options Or RegexOptions.Compiled)

    Private Sub New()
    End Sub

    ''' <summary>The statements of the text, each trimmed, with the place where it starts in the text (UTF-16 index of its first character).</summary>
    Public Shared Function SplitWithSpans(k_text As String) As List(Of SqlStatementSpan)
        Dim k_list As New List(Of SqlStatementSpan)()
        If String.IsNullOrEmpty(k_text) Then Return k_list
        Dim k_current As New StringBuilder()
        Dim k_segmentStart As Integer = 0
        Dim k_hasCode As Boolean = False
        Dim k_delimiter As String = ";"
        Dim k_lineIsBlank As Boolean = True   ' only spaces since the last line break
        Dim k_i As Integer = 0
        Dim k_n As Integer = k_text.Length
        Do While k_i < k_n
            Dim k_c As Char = k_text(k_i)
            Dim k_end As Integer
            If k_lineIsBlank AndAlso (k_c = "d"c OrElse k_c = "D"c) Then
                Dim k_match As Match = DelimiterLine.Match(k_text, k_i)
                If k_match.Success Then
                    If k_hasCode Then AddSpan(k_list, k_current.ToString(), k_segmentStart)
                    k_current.Clear()
                    k_hasCode = False
                    k_delimiter = k_match.Groups(1).Value
                    k_i += k_match.Length
                    k_segmentStart = k_i
                    Continue Do
                End If
            End If
            If k_c = ControlChars.Lf Then
                k_lineIsBlank = True
            ElseIf Not Char.IsWhiteSpace(k_c) Then
                k_lineIsBlank = False
            End If
            If String.CompareOrdinal(k_text, k_i, k_delimiter, 0, k_delimiter.Length) = 0 Then
                If k_hasCode Then AddSpan(k_list, k_current.ToString(), k_segmentStart)
                k_current.Clear()
                k_hasCode = False
                k_i += k_delimiter.Length
                k_segmentStart = k_i
            ElseIf k_c = "'"c OrElse k_c = """"c OrElse k_c = "`"c Then
                k_end = QuoteEnd(k_text, k_i)
                k_current.Append(k_text, k_i, k_end - k_i)
                k_hasCode = True
                k_i = k_end
            ElseIf k_c = "/"c AndAlso k_i + 1 < k_n AndAlso k_text(k_i + 1) = "*"c Then
                Dim k_close As Integer = k_text.IndexOf("*/", k_i + 2, StringComparison.Ordinal)
                k_end = If(k_close < 0, k_n, k_close + 2)
                k_current.Append(k_text, k_i, k_end - k_i)
                If IsExecutableComment(k_text, k_i) Then k_hasCode = True
                k_i = k_end
            ElseIf IsLineComment(k_text, k_i) Then
                k_end = k_text.IndexOf(vbLf, k_i, StringComparison.Ordinal)
                If k_end < 0 Then k_end = k_n
                k_current.Append(k_text, k_i, k_end - k_i)
                k_i = k_end
            Else
                k_current.Append(k_c)
                If Not Char.IsWhiteSpace(k_c) Then k_hasCode = True
                k_i += 1
            End If
        Loop
        If k_hasCode Then AddSpan(k_list, k_current.ToString(), k_segmentStart)
        Return k_list
    End Function

    Private Shared Sub AddSpan(k_spans As List(Of SqlStatementSpan), k_segment As String, k_segmentStart As Integer)
        Dim k_leading As Integer = k_segment.Length - k_segment.TrimStart().Length
        k_spans.Add(New SqlStatementSpan(k_segment.Trim(), k_segmentStart + k_leading))
    End Sub

    ''' <summary>The statements of the text (see <see cref="SplitWithSpans"/>), only their texts.</summary>
    Public Shared Function Split(k_text As String) As List(Of String)
        Return SplitWithSpans(k_text).Select(Function(k_span) k_span.Text).ToList()
    End Function

    ''' <summary>The index just after the quote that closes the one opened at <paramref name="k_start"/>, or the end of the text when it never closes.</summary>
    Private Shared Function QuoteEnd(k_text As String, k_start As Integer) As Integer
        Dim k_quote As Char = k_text(k_start)
        Dim k_j As Integer = k_start + 1
        Do While k_j < k_text.Length
            If k_text(k_j) = "\"c AndAlso k_quote <> "`"c Then
                k_j += 2
                Continue Do
            End If
            If k_text(k_j) = k_quote Then
                If k_j + 1 < k_text.Length AndAlso k_text(k_j + 1) = k_quote Then
                    k_j += 2
                    Continue Do
                End If
                Return k_j + 1
            End If
            k_j += 1
        Loop
        Return k_text.Length
    End Function

    Private Shared Function IsExecutableComment(k_text As String, k_at As Integer) As Boolean
        Return String.CompareOrdinal(k_text, k_at, "/*!", 0, 3) = 0 OrElse String.CompareOrdinal(k_text, k_at, "/*M!", 0, 4) = 0
    End Function

    Private Shared Function IsLineComment(k_text As String, k_at As Integer) As Boolean
        If k_text(k_at) = "#"c Then Return True
        Return k_text(k_at) = "-"c AndAlso k_at + 1 < k_text.Length AndAlso k_text(k_at + 1) = "-"c AndAlso
               (k_at + 2 >= k_text.Length OrElse Char.IsWhiteSpace(k_text(k_at + 2)))
    End Function

    ''' <summary>Parameter markers in executable text, with offsets in the original SQL.</summary>
    Friend Shared Function ParameterMatches(p_text As String) As List(Of Match)
        Dim p_mask As Char() = p_text.ToCharArray()
        Dim p_index As Integer = 0
        While p_index < p_text.Length
            Dim p_end As Integer = p_index
            Select Case p_text(p_index)
                Case "'"c, """"c, ChrW(96)
                    p_end = Math.Min(QuoteEnd(p_text, p_index), p_text.Length)
                Case "/"c
                    If p_index + 1 < p_text.Length AndAlso p_text(p_index + 1) = "*"c AndAlso
                       Not IsExecutableComment(p_text, p_index) Then
                        Dim p_close As Integer = p_text.IndexOf("*/", p_index + 2, StringComparison.Ordinal)
                        p_end = If(p_close < 0, p_text.Length, p_close + 2)
                    End If
                Case "-"c, "#"c
                    If IsLineComment(p_text, p_index) Then
                        p_end = p_text.IndexOf(ControlChars.Lf, p_index)
                        If p_end < 0 Then p_end = p_text.Length
                    End If
            End Select
            If p_index < p_end Then
                Array.Fill(p_mask, " "c, p_index, p_end - p_index)
                p_index = p_end
            Else
                p_index += 1
            End If
        End While
        Return Regex.Matches(New String(p_mask), "(?<!%)%\((?<name>[A-Za-z_]\w*)\)s|(?<!%)%s|\?|(?<!:):(?<name>[A-Za-z_]\w*)",
                             RegexOptions.CultureInvariant).Cast(Of Match)().ToList()
    End Function

    ''' <summary>The words of a statement: quoted parts and comments are blanked; what an executable comment holds stays.</summary>
    Private Shared Function CodeOnly(k_statement As String) As String
        Dim k_text As String = If(k_statement, String.Empty)
        Dim k_code As New StringBuilder()
        Dim k_i As Integer = 0
        Do While k_i < k_text.Length
            Dim k_c As Char = k_text(k_i)
            If k_c = "'"c OrElse k_c = """"c OrElse k_c = "`"c Then
                k_i = QuoteEnd(k_text, k_i)
                k_code.Append(" "c)
            ElseIf k_c = "/"c AndAlso IsExecutableComment(k_text, k_i) Then
                k_i = k_text.IndexOf("!"c, k_i) + 1
                Do While k_i < k_text.Length AndAlso Char.IsDigit(k_text(k_i))
                    k_i += 1
                Loop
                k_code.Append(" "c)
            ElseIf k_c = "/"c AndAlso k_i + 1 < k_text.Length AndAlso k_text(k_i + 1) = "*"c Then
                Dim k_close As Integer = k_text.IndexOf("*/", k_i + 2, StringComparison.Ordinal)
                k_i = If(k_close < 0, k_text.Length, k_close + 2)
                k_code.Append(" "c)
            ElseIf k_c = "*"c AndAlso k_i + 1 < k_text.Length AndAlso k_text(k_i + 1) = "/"c Then
                k_i += 2   ' the end of an executable comment
                k_code.Append(" "c)
            ElseIf IsLineComment(k_text, k_i) Then
                Dim k_end As Integer = k_text.IndexOf(vbLf, k_i, StringComparison.Ordinal)
                k_i = If(k_end < 0, k_text.Length, k_end)
                k_code.Append(" "c)
            Else
                k_code.Append(k_c)
                k_i += 1
            End If
        Loop
        Return k_code.ToString().Trim()
    End Function

    ''' <summary>SLICE-ME23-08: empty when the page may run the statement; else why not (the server refuses the same two).</summary>
    Public Shared Function Refusal(k_statement As String) As String
        Dim k_code As String = CodeOnly(k_statement)
        If Regex.IsMatch(k_code, "^USE\b", Options) Then Return "USE nu se folosește aici: bazele se aleg în arborele din stânga."
        If Regex.IsMatch(k_code, "^DROP\s+(DATABASE|SCHEMA)\b", Options) Then Return "DROP DATABASE / DROP SCHEMA nu se rulează din această pagină."
        Return String.Empty
    End Function

    ''' <summary>True when the statement only reads and can go to the read-only call (no confirmation).</summary>
    Public Shared Function IsPlainRead(k_statement As String) As Boolean
        Dim k_text As String = If(k_statement, String.Empty)
        If k_text.Contains("/*!", StringComparison.Ordinal) OrElse k_text.Contains("/*M!", StringComparison.Ordinal) Then Return False
        Dim k_code As String = CodeOnly(k_text)
        Return ReadStart.IsMatch(k_code) AndAlso Not MoreThanRead.IsMatch(k_code)
    End Function

    ''' <summary>SLICE-ME23-23: true for a plain SELECT / WITH, the only statements «EXPLAIN» and «ANALYZE» are put in front of.</summary>
    Public Shared Function IsQuery(k_statement As String) As Boolean
        Dim k_text As String = If(k_statement, String.Empty)
        If Not IsPlainRead(k_text) Then Return False
        Return QueryStart.IsMatch(CodeOnly(k_text))
    End Function

    ''' <summary>True for a DELETE or an UPDATE with no WHERE (it touches every row, on every database). A hint for the confirmation only.</summary>
    Public Shared Function IsWithoutWhere(k_statement As String) As Boolean
        Dim k_code As String = CodeOnly(k_statement)
        Return Regex.IsMatch(k_code, "^(DELETE|UPDATE)\b", Options) AndAlso Not WhereWord.IsMatch(k_code)
    End Function

    ''' <summary>True for DROP, TRUNCATE and an ALTER that drops something. A hint for the confirmation only.</summary>
    Public Shared Function IsDropping(k_statement As String) As Boolean
        Dim k_code As String = CodeOnly(k_statement)
        Return Regex.IsMatch(k_code, "^(DROP|TRUNCATE)\b", Options) OrElse
               (Regex.IsMatch(k_code, "^ALTER\b", Options) AndAlso Regex.IsMatch(k_code, "\bDROP\b", Options))
    End Function

    ''' <summary>True when the text names AVACONT_COMUN or AVACONT_SURSA. A hint for the confirmation only.</summary>
    Public Shared Function NamesSharedSchema(k_statement As String) As Boolean
        Return SharedSchema.IsMatch(If(k_statement, String.Empty))
    End Function

End Class

''' <summary>One statement of a text: what it says and where it starts in the text (UTF-16 index, as the text box counts).</summary>
Public NotInheritable Class SqlStatementSpan
    Public Sub New(k_text As String, k_start As Integer)
        Text = k_text
        Start = k_start
    End Sub

    Public ReadOnly Property Text As String
    Public ReadOnly Property Start As Integer
    Public ReadOnly Property Length As Integer
        Get
            Return Text.Length
        End Get
    End Property
End Class

''' <summary>One thing the server found wrong with a statement (<c>query-check</c>): its kind is rule, syntax, schema or server.</summary>
Public Class SqlCheckDiagnostic
    Public Property Statement As Integer
    Public Property Kind As String = String.Empty
    Public Property Message As String = String.Empty
    Public Property Errno As Integer?
End Class

Public Class SqlCheckResult
    Public Property Db As String = String.Empty
    Public Property Count As Integer
    Public Property Diagnostics As New List(Of SqlCheckDiagnostic)()
    ''' <summary>The statements (from 0) this server cannot PREPARE: neither valid nor invalid.</summary>
    Public Property Unchecked As New List(Of Integer)()
End Class

''' <summary>The answer of ONE statement on ONE database: the table of rows, or the text of what the server refused.</summary>
Public NotInheritable Class MultiQueryResult

    Public Sub New(k_db As String, k_statement As Integer, k_table As DbTableResult, k_error As String,
                   Optional k_returnedRows As Boolean = False, Optional k_note As String = Nothing)
        ReturnedRows = k_returnedRows
        Note = If(k_note, String.Empty)
        Db = k_db
        Statement = k_statement
        Table = k_table
        ErrorText = If(k_error, String.Empty)
    End Sub

    Public ReadOnly Property Db As String
    ''' <summary>The place of the statement in the text, from 0.</summary>
    Public ReadOnly Property Statement As Integer
    ''' <summary>Nothing when the server refused the statement on this database.</summary>
    Public ReadOnly Property Table As DbTableResult
    Public ReadOnly Property ErrorText As String
    ''' <summary>SLICE-ME23-08, a script: True when the statement gave rows (a table of its own), False when it gave a number of affected rows.</summary>
    Public ReadOnly Property ReturnedRows As Boolean
    ''' <summary>SLICE-ME23-08: what else happened (more result sets, a transaction left open); empty when nothing.</summary>
    Public ReadOnly Property Note As String

    Public ReadOnly Property RowCount As Integer
        Get
            Return If(Table Is Nothing, 0, Table.Page.Rows.Count)
        End Get
    End Property

    ''' <summary>SLICE-ME23-05: the rows a writing statement reported as affected (the one cell of its table); 0 when there is none.</summary>
    Public ReadOnly Property AffectedRows As Long
        Get
            If ReturnedRows OrElse Table Is Nothing OrElse Table.Page.Rows.Count = 0 OrElse Table.Page.Rows(0).Count = 0 Then Return 0
            Dim k_cell As JsonElement = Table.Page.Rows(0)(0)
            Dim k_value As Long
            Return If(k_cell.ValueKind = JsonValueKind.Number AndAlso k_cell.TryGetInt64(k_value), k_value, 0L)
        End Get
    End Property

    Public ReadOnly Property IsCut As Boolean
        Get
            Return Table IsNot Nothing AndAlso Table.Page.HasMore
        End Get
    End Property

End Class

''' <summary>One result of the answer of <c>query-run-many</c>: the shape of <c>query-run</c> plus the statement it belongs to, or an <c>error_text</c>.</summary>
Public Class QueryManyItem
    Public Property Db As String = String.Empty
    ''' <summary>The place of the statement in the batch, from 0.</summary>
    Public Property Statement As Integer
    Public Property ErrorText As String = String.Empty
    Public Property Columns As New List(Of DbColumnInfo)()
    Public Property Page As New DbRowsPage()
    Public Property ElapsedMs As Long
    Public Property ReturnedRows As Boolean
    Public Property Note As String = String.Empty
End Class

Public Class QueryManyResult
    Public Property Results As New List(Of QueryManyItem)()
End Class

''' <summary>
''' SLICE-ME23-01: runs every statement on every database in ONE server call. <c>RunAsync</c> (<c>query-run-many</c>) reads only (READ ONLY, 60 s per
''' statement, at most <see cref="RowLimit"/> rows per result and <see cref="TotalRowLimit"/> for the batch); <c>ExecAsync</c> (<c>query-exec-many</c>,
''' SLICE-ME23-05, any statement since SLICE-ME23-08) is the one call that writes. The answer comes when the whole batch is done; there is nothing to stop half-way.
''' </summary>
Public NotInheritable Class MultiQueryRunner

    Public Const RowLimit As Integer = 5000
    ''' <summary>The server stops keeping rows past this many for the whole batch (admin_query.py MAX_TOTAL_ROWS).</summary>
    Public Const TotalRowLimit As Integer = 100000
    ''' <summary>How long a call that reads may take before the page gives up waiting (the server may still finish by itself).</summary>
    Private Const TimeoutSeconds As Integer = 600
    ''' <summary>The same for a script.</summary>
    Private Const ScriptTimeoutSeconds As Integer = 1800
    ''' <summary>The biggest script the server reads from a file (admin_query.py MAX_SCRIPT_BYTES).</summary>
    Private Const MaxScriptBytes As Integer = 2 * 1024 * 1024

    Private Sub New()
    End Sub

    ''' <summary>The statements as the JSON array the server reads.</summary>
    Private Shared Function EncodeStatements(k_statements As IReadOnlyList(Of String)) As Byte()
        Return Encoding.UTF8.GetBytes(JsonSerializer.Serialize(k_statements))
    End Function

    Private Shared Function TooLong(k_length As Integer, k_limit As Integer) As AdminException
        Return New AdminException("Textul interogărilor e prea lung: " & k_length.ToString("N0", CultureInfo.CurrentCulture) & " de octeți (cel mult " &
                                  k_limit.ToString("N0", CultureInfo.CurrentCulture) & ").")
    End Function

    ''' <summary>
    ''' Hands the statements to <paramref name="k_call"/> as an option and its value: on the command line when they fit, else as a file put on the
    ''' server first and removed after the call (SLICE-ME23-08).
    ''' </summary>
    Private Shared Async Function WithStatementsAsync(Of T)(k_client As AdminClient, k_statements As IReadOnlyList(Of String),
                                                           k_call As Func(Of String, String, Task(Of T))) As Task(Of T)
        Dim k_bytes As Byte() = EncodeStatements(k_statements)
        If k_bytes.Length <= OnceQuery.MaxSqlBytes Then Return Await k_call("--statements-b64", Convert.ToBase64String(k_bytes))
        If k_bytes.Length > MaxScriptBytes Then Throw TooLong(k_bytes.Length, MaxScriptBytes)
        Dim k_remote As String = "/tmp/kbot-script-" & Guid.NewGuid().ToString("N") & ".json"
        Await k_client.UploadBytesAsync(k_bytes, k_remote)
        Dim k_answer As T = Nothing
        Dim k_failed As ExceptionDispatchInfo = Nothing
        Try
            k_answer = Await k_call("--statements-file", k_remote)
        Catch ex As Exception
            k_failed = ExceptionDispatchInfo.Capture(ex)   ' thrown again after the file is removed
        End Try
        Try
            Await k_client.DeleteRemoteAsync(k_remote)
        Catch ex As Exception
            ' The answer stands; a file left in /tmp is only logged.
            GlobalErrorLog.Write("MultiQueryRunner.WithStatementsAsync", ex)
        End Try
        k_failed?.Throw()
        Return k_answer
    End Function

    ''' <summary>
    ''' SLICE-ME23-03: asks the server (<c>query-check</c>) whether every statement parses and resolves on ONE database, without running it.
    ''' A verb not yet on the server, or a failed call, is an AdminException (the check is then unavailable, nothing else is tried).
    ''' </summary>
    Public Shared Async Function CheckAsync(k_client As AdminClient, k_db As String, k_statements As IReadOnlyList(Of String)) As Task(Of SqlCheckResult)
        Try
            Return Await WithStatementsAsync(k_client, k_statements,
                Function(k_option, k_value) k_client.CallAsync(Of SqlCheckResult)("query-check", "--db", k_db, k_option, k_value))
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryRunner.CheckAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Fills <paramref name="k_results"/>, statement by statement. A statement the server does not allow refuses the whole call (AdminException, nothing ran); a database
    ''' that cannot answer gives its own result with an error text and the rest is there.
    ''' </summary>
    Public Shared Async Function RunAsync(k_client As AdminClient, k_dbs As IReadOnlyList(Of String), k_statements As IReadOnlyList(Of String),
                                          k_results As List(Of MultiQueryResult)) As Task
        Try
            Dim k_bytes As Byte() = EncodeStatements(k_statements)
            If k_bytes.Length > OnceQuery.MaxSqlBytes Then Throw TooLong(k_bytes.Length, OnceQuery.MaxSqlBytes)
            Dim k_answer As QueryManyResult = Await k_client.CallSideAsync(Of QueryManyResult)(TimeoutSeconds, "query-run-many", "--dbs", String.Join(",", k_dbs),
                                                                                                "--statements-b64", Convert.ToBase64String(k_bytes),
                                                                                                "--limit", RowLimit.ToString(CultureInfo.InvariantCulture))
            AddResults(k_answer, k_results)
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryRunner.RunAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' SLICE-ME23-05 / ME23-08: runs a script (any statements) on every database in ONE server call (<c>query-exec-many</c>). The caller has already asked the
    ''' operator and has already written the start of the run in the local log. A database whose statement fails stops there (the later statements are
    ''' skipped on it) and the other databases go on. A statement that returns rows gives its table, any other a one-row table «Randuri afectate».
    ''' </summary>
    Public Shared Async Function ExecAsync(k_client As AdminClient, k_dbs As IReadOnlyList(Of String), k_statements As IReadOnlyList(Of String),
                                           k_results As List(Of MultiQueryResult)) As Task
        Try
            Dim k_answer As QueryManyResult = Await WithStatementsAsync(k_client, k_statements,
                Function(k_option, k_value) k_client.CallSideAsync(Of QueryManyResult)(ScriptTimeoutSeconds, "query-exec-many", "--dbs", String.Join(",", k_dbs),
                                                                                       k_option, k_value, "--limit", RowLimit.ToString(CultureInfo.InvariantCulture)))
            AddResults(k_answer, k_results)
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryRunner.ExecAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>The items of a server answer as the results the page shows.</summary>
    Private Shared Sub AddResults(k_answer As QueryManyResult, k_results As List(Of MultiQueryResult))
        For Each k_item As QueryManyItem In k_answer.Results
            Dim k_table As DbTableResult = Nothing
            If k_item.ErrorText.Length = 0 Then k_table = New DbTableResult With {.Db = k_item.Db, .Columns = k_item.Columns, .Page = k_item.Page, .ElapsedMs = k_item.ElapsedMs}
            k_results.Add(New MultiQueryResult(k_item.Db, k_item.Statement, k_table, k_item.ErrorText, k_item.ReturnedRows, k_item.Note))
        Next
    End Sub

End Class
