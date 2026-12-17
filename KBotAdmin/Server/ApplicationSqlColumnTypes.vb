Option Strict On
Imports System.Globalization
Imports System.Text.Json
Imports System.Text.RegularExpressions

''' <summary>What a bound parameter of a statement is used for, and (once read from the base) the column behind it (slice ME23-15).</summary>
Friend NotInheritable Class SqlParamColumn
    ''' <summary>The tables that may hold the column, as written in the statement ("" schema = the chosen base).</summary>
    Friend ReadOnly p_tables As New List(Of (Schema As String, Table As String))
    Friend p_column As String = String.Empty
    ''' <summary>A comparison operator, «scrie» (INSERT / SET), «limit», «offset», or «functie» (YEAR(col) = ...).</summary>
    Friend p_usage As String = String.Empty
    Friend p_function As String = String.Empty

    ' filled from information_schema
    Friend p_table As String = String.Empty
    Friend p_columnType As String = String.Empty
    Friend p_dataType As String = String.Empty
    Friend p_nullable As Boolean
    Friend p_comment As String = String.Empty
End Class

''' <summary>
''' Finds, from the text of a statement, which column each parameter is compared with or written to, and reads the MariaDB type of
''' that column from information_schema. Only reading; a parameter it cannot place keeps its declared type.
''' </summary>
Friend Module ApplicationSqlColumnTypes

    Private Const Ident As String = "`?[A-Za-z_]\w*`?"
    Private Const Column As String = "(?:(?<alias>" & Ident & ")\s*\.\s*)?(?<column>" & Ident & ")"
    Private Const Marker As String = "(?:%s|\?|:\w+|%\(\w+\)s)"
    Private Const Operators As String = "<=>|<>|!=|<=|>=|=|<|>"
    Private Const Flags As RegexOptions = RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant

    Private ReadOnly p_compare As New Regex(Column & "\s*(?<op>" & Operators & "|\bNOT\s+LIKE|\bLIKE|\bNOT\s+IN\s*\(|\bIN\s*\()" &
                                            "(?:\s*" & Marker & "\s*,)*\s*$", Flags)
    Private ReadOnly p_between As New Regex(Column & "\s+BETWEEN\s+(?:" & Marker & "\s+AND\s+)?$", Flags)
    Private ReadOnly p_function As New Regex("\b(?<fn>YEAR|MONTH|DAY|DATE)\s*\(\s*" & Column & "\s*\)\s*(?<op>" & Operators & ")\s*$", Flags)
    Private ReadOnly p_limit As New Regex("\bLIMIT\s+(?:(?:" & Marker & "|\d+)\s*,\s*)?$", Flags)
    Private ReadOnly p_offset As New Regex("\bOFFSET\s+$", Flags)
    Private ReadOnly p_insert As New Regex("\b(?:INSERT(?:\s+IGNORE)?|REPLACE)\s+INTO\s+(?<table>" & Ident & "(?:\s*\.\s*" & Ident & ")?)\s*\((?<cols>[^()]*)\)\s*VALUES\s*\(", Flags)
    Private ReadOnly p_tableRef As New Regex("\b(?:FROM|JOIN|UPDATE|INTO)\s+(?<table>" & Ident & "(?:\s*\.\s*" & Ident & ")?)(?:\s+(?:AS\s+)?(?<alias>" & Ident & "))?", Flags)
    Private ReadOnly p_clause As New Regex("\b(SET|WHERE|HAVING|ON|SELECT|VALUES)\b", Flags)

    ''' <summary>Parameter position (index in <paramref name="k_params"/>) -> what it is used for. Positions not understood are missing.</summary>
    Friend Function Find(k_sql As String, k_params As IReadOnlyList(Of QueryParamDef)) As Dictionary(Of Integer, SqlParamColumn)
        Dim k_found As New Dictionary(Of Integer, SqlParamColumn)()
        Dim k_tables As List(Of Match) = p_tableRef.Matches(k_sql).Cast(Of Match)().ToList()
        Dim k_markers As List(Of Match) = SqlSplitter.ParameterMatches(k_sql)
        For k_index As Integer = 0 To k_markers.Count - 1
            Dim k_marker As Match = k_markers(k_index)
            Dim k_name As String = If(k_marker.Groups("name").Success, k_marker.Groups("name").Value, String.Empty)
            Dim k_key As String = If(k_name.Length > 0, "n:" & k_name, "p:" & (k_index + 1).ToString(CultureInfo.InvariantCulture))
            Dim k_param As Integer = -1
            For k_i As Integer = 0 To k_params.Count - 1
                If k_params(k_i).Name = k_key OrElse (k_name.Length > 0 AndAlso k_params(k_i).Name = k_name) Then k_param = k_i
            Next
            If k_param < 0 AndAlso k_name.Length = 0 AndAlso k_index < k_params.Count Then k_param = k_index
            If k_param < 0 OrElse k_found.ContainsKey(k_param) Then Continue For
            Dim k_target As SqlParamColumn = Place(k_sql, k_marker.Index, k_tables)
            If k_target IsNot Nothing Then k_found(k_param) = k_target
        Next
        Return k_found
    End Function

    Private Function Place(k_sql As String, k_at As Integer, k_tables As List(Of Match)) As SqlParamColumn
        Dim k_before As String = k_sql.Substring(0, k_at)
        If p_offset.IsMatch(k_before) Then Return New SqlParamColumn With {.p_usage = "offset"}
        If p_limit.IsMatch(k_before) Then Return New SqlParamColumn With {.p_usage = "limit"}

        Dim k_match As Match = p_function.Match(k_before)
        If k_match.Success Then
            Return Named(k_match, k_tables, "functie", k_match.Groups("fn").Value.ToUpperInvariant())
        End If
        k_match = p_between.Match(k_before)
        If k_match.Success Then Return Named(k_match, k_tables, "BETWEEN", String.Empty)
        k_match = p_compare.Match(k_before)
        If k_match.Success Then
            Dim k_op As String = Regex.Replace(k_match.Groups("op").Value, "\s*\($", String.Empty).ToUpperInvariant()
            If k_op = "=" Then
                Dim k_last As Match = p_clause.Matches(k_before).Cast(Of Match)().LastOrDefault()
                If k_last IsNot Nothing AndAlso k_last.Value.Equals("SET", StringComparison.OrdinalIgnoreCase) Then k_op = "scrie"
            End If
            Return Named(k_match, k_tables, k_op, String.Empty)
        End If

        ' INSERT INTO t (a, b) VALUES (%s, %s): the column at the same position
        For Each k_insert As Match In p_insert.Matches(k_sql)
            Dim k_depth As Integer = 0
            Dim k_item As Integer = 0
            For k_i As Integer = k_insert.Index + k_insert.Length To k_sql.Length - 1
                If k_i = k_at Then
                    Dim k_columns As String() = k_insert.Groups("cols").Value.Split(","c)
                    If k_item >= k_columns.Length Then Return Nothing
                    Dim k_result As New SqlParamColumn With {.p_usage = "scrie", .p_column = Clean(k_columns(k_item))}
                    k_result.p_tables.Add(Split(k_insert.Groups("table").Value))
                    Return k_result
                End If
                Select Case k_sql(k_i)
                    Case "("c : k_depth += 1
                    Case ")"c
                        If k_depth = 0 Then Exit For
                        k_depth -= 1
                    Case ","c
                        If k_depth = 0 Then k_item += 1
                End Select
            Next
        Next
        Return Nothing
    End Function

    Private Function Named(k_match As Match, k_tables As List(Of Match), k_usage As String, k_function As String) As SqlParamColumn
        Dim k_alias As String = Clean(k_match.Groups("alias").Value)
        Dim k_result As New SqlParamColumn With {.p_column = Clean(k_match.Groups("column").Value), .p_usage = k_usage, .p_function = k_function}
        For Each k_table As Match In k_tables
            Dim k_ref As (Schema As String, Table As String) = Split(k_table.Groups("table").Value)
            If k_alias.Length = 0 OrElse k_alias.Equals(Clean(k_table.Groups("alias").Value), StringComparison.OrdinalIgnoreCase) OrElse
               k_alias.Equals(k_ref.Table, StringComparison.OrdinalIgnoreCase) Then
                If Not k_result.p_tables.Contains(k_ref) Then k_result.p_tables.Add(k_ref)
            End If
        Next
        Return If(k_result.p_tables.Count = 0, Nothing, k_result)
    End Function

    Private Function Split(k_text As String) As (Schema As String, Table As String)
        Dim k_parts As String() = k_text.Split("."c)
        If k_parts.Length = 2 Then Return (Clean(k_parts(0)), Clean(k_parts(1)))
        Return (String.Empty, Clean(k_text))
    End Function

    Private Function Clean(k_text As String) As String
        Return k_text.Replace("`", String.Empty).Trim()
    End Function

    ''' <summary>Reads the columns behind <paramref name="k_targets"/> from information_schema (one query) and completes them.
    ''' A column held by several of the candidate tables is left unresolved.</summary>
    Friend Async Function ReadAsync(k_client As AdminClient, k_database As String,
                                    k_targets As Dictionary(Of Integer, SqlParamColumn)) As Task
        Dim k_wanted As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each k_target As SqlParamColumn In k_targets.Values
            For Each k_table As (Schema As String, Table As String) In k_target.p_tables
                Dim k_schema As String = If(k_table.Schema.Length = 0, k_database, k_table.Schema)
                k_wanted.Add("(TABLE_SCHEMA=" & ApplicationSqlBinding.SqlLiteral(k_schema) &
                             " AND TABLE_NAME=" & ApplicationSqlBinding.SqlLiteral(k_table.Table) & ")")
            Next
        Next
        If k_wanted.Count = 0 Then Return
        Dim k_sql As String = "SELECT TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME, COLUMN_TYPE, DATA_TYPE, IS_NULLABLE, COLUMN_COMMENT " &
                              "FROM information_schema.COLUMNS WHERE " & String.Join(" OR ", k_wanted) & " LIMIT 2000"
        Dim k_results As New List(Of MultiQueryResult)
        Await MultiQueryRunner.RunAsync(k_client, {k_database}, {k_sql}, k_results)
        Dim k_result As MultiQueryResult = k_results.SingleOrDefault()
        If k_result?.Table Is Nothing Then Throw New AdminException(If(k_result?.ErrorText, "Tipurile coloanelor nu au fost primite."))
        Dim k_rows As List(Of String()) = k_result.Table.Page.Rows.
            Select(Function(k_row) k_row.Select(Function(k_cell) If(k_cell.ValueKind = JsonValueKind.String, k_cell.GetString(), String.Empty)).ToArray()).ToList()
        For Each k_target As SqlParamColumn In k_targets.Values
            Dim k_hits As List(Of String()) = k_rows.Where(Function(k_row) k_row(2).Equals(k_target.p_column, StringComparison.OrdinalIgnoreCase) AndAlso
                k_target.p_tables.Any(Function(k_table) k_row(1).Equals(k_table.Table, StringComparison.OrdinalIgnoreCase) AndAlso
                    k_row(0).Equals(If(k_table.Schema.Length = 0, k_database, k_table.Schema), StringComparison.OrdinalIgnoreCase))).ToList()
            If k_hits.Count <> 1 Then Continue For
            k_target.p_table = k_hits(0)(1)
            k_target.p_column = k_hits(0)(2)
            k_target.p_columnType = k_hits(0)(3)
            k_target.p_dataType = k_hits(0)(4).ToLowerInvariant()
            k_target.p_nullable = k_hits(0)(5) = "YES"
            k_target.p_comment = k_hits(0)(6)
        Next
    End Function

End Module
