Option Strict On
Imports System.Globalization
Imports System.Text
Imports System.Text.RegularExpressions

Friend Module ApplicationSqlBinding
    Friend Function ParametersOf(p_sql As String, p_entry As ApplicationSqlEntry) As List(Of QueryParamDef)
        Dim p_matches As List(Of Match) = SqlSplitter.ParameterMatches(p_sql)
        Dim p_inputs As IEnumerable(Of ApplicationSqlInput) = p_entry.p_parameters.p_inputs.Concat(p_entry.p_parameters.p_context)
        Dim p_result As New List(Of QueryParamDef)
        Dim p_seen As New HashSet(Of String)(StringComparer.Ordinal)
        For p_index As Integer = 0 To p_matches.Count - 1
            Dim p_match As Match = p_matches(p_index)
            Dim p_name As String = ParameterKey(p_match, p_index)
            If Not p_seen.Add(p_name) Then Continue For
            Dim p_input As ApplicationSqlInput = If(p_match.Groups("name").Success,
                p_inputs.FirstOrDefault(Function(p_candidate) String.Equals(p_candidate.p_name, p_match.Groups("name").Value, StringComparison.Ordinal)),
                p_inputs.FirstOrDefault(Function(p_candidate) p_candidate.p_marker = p_match.Value AndAlso p_candidate.p_positions.Contains(p_index + 1)))
            Dim p_actual As ApplicationSqlBindingItem = p_entry.p_uses.Where(Function(p_call) p_call.p_binding IsNot Nothing).
                SelectMany(Function(p_call) p_call.p_binding.p_items).
                FirstOrDefault(Function(p_item) If(p_match.Groups("name").Success,
                    String.Equals(p_item.p_name, p_match.Groups("name").Value, StringComparison.Ordinal), p_item.p_position.GetValueOrDefault() = p_index + 1))
            Dim p_help As String = String.Join(" · ", New String() {If(p_input?.p_role, p_actual?.p_role),
                If(p_input?.p_sqlTarget, p_actual?.p_sqlTarget), p_actual?.p_expression}.
                Where(Function(p_piece) Not String.IsNullOrWhiteSpace(p_piece)).Distinct(StringComparer.Ordinal))
            Dim p_type As QueryParamType = ParameterType(If(p_input?.p_type, p_actual?.p_type))
            Dim p_caption As String = If(p_match.Groups("name").Success, p_match.Groups("name").Value,
                "Parametrul " & (p_index + 1).ToString(CultureInfo.InvariantCulture))
            Dim p_description As String = If(p_help.Length = 0, String.Empty, p_help & ". ") &
                If(p_type = QueryParamType.CatalogValue, "Text implicit. Tip explicit prin int:, num:, bool: sau hex:. ", String.Empty) &
                "NULL trimite valoarea SQL NULL." &
                If(p_type = QueryParamType.Text OrElse p_type = QueryParamType.CatalogValue, " text: păstrează textul literal.", String.Empty)
            Dim p_parameter As New QueryParamDef(p_name, p_caption, p_type, True, p_description, True) With {.p_catalogName = p_input?.p_name}
            If p_input?.p_selector IsNot Nothing AndAlso
               (Not p_match.Groups("name").Success AndAlso SelectorMatches(p_sql, p_entry, p_match, p_input) OrElse
                p_match.Groups("name").Success AndAlso p_matches.Where(Function(p_marker) p_marker.Groups("name").Value = p_match.Groups("name").Value).
                    All(Function(p_marker) SelectorMatches(p_sql, p_entry, p_marker, p_input))) Then p_parameter.p_selectorLink = p_input.p_selector
            p_result.Add(p_parameter)
        Next
        Return p_result
    End Function

    Friend Function SelectorMatches(p_sql As String, p_entry As ApplicationSqlEntry, p_marker As Match, p_input As ApplicationSqlInput) As Boolean
        If String.Equals(ApplicationSqlSourcePatch.Normalize(p_sql), ApplicationSqlSourcePatch.Normalize(p_entry.p_editorText), StringComparison.Ordinal) Then Return True
        ' If the draft changed, retain a lookup only when its predicate and table still match the catalog.
        Dim p_field As Match = Regex.Match(p_sql.Substring(0, p_marker.Index),
            "(?:(?<alias>`?[A-Za-z_]\w*`?)\s*\.\s*)?(?<column>`?[A-Za-z_]\w*`?)\s*(?:<=>|=|\bIN\s*\()\s*$",
            RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
        If Not p_field.Success Then Return False
        Dim p_column As String = p_field.Groups("column").Value.Trim(ChrW(96))
        Dim p_alias As String = p_field.Groups("alias").Value.Trim(ChrW(96))
        If p_input.p_selector.p_targets.Count = 0 Then
            Select Case p_input.p_name
                Case "scope_s" : Return p_column.Equals("SubunitId", StringComparison.OrdinalIgnoreCase)
                Case "scope_g" : Return p_column.Equals("GestiuneId", StringComparison.OrdinalIgnoreCase)
                Case "scope_e" : Return p_column.Equals("ExercitiuId", StringComparison.OrdinalIgnoreCase)
                Case Else : Return False
            End Select
        End If
        Dim p_tables As List(Of Match) = Regex.Matches(p_sql,
            "\b(?:FROM|JOIN|UPDATE|INTO)\s+(?<table>`?[A-Za-z_]\w*`?(?:\s*\.\s*`?[A-Za-z_]\w*`?)?)(?:\s+(?:AS\s+)?(?<alias>`?[A-Za-z_]\w*`?))?",
            RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant).Cast(Of Match)().ToList()
        If p_alias.Length = 0 AndAlso p_tables.Select(Function(p_table) CleanIdentifier(p_table.Groups("table").Value)).Distinct(StringComparer.OrdinalIgnoreCase).Count() <> 1 Then Return False
        Dim p_matching As List(Of String) = p_tables.Where(Function(p_table) p_alias.Length = 0 OrElse
            p_alias.Equals(p_table.Groups("alias").Value.Trim(ChrW(96)), StringComparison.OrdinalIgnoreCase) OrElse
            p_alias.Equals(CleanIdentifier(p_table.Groups("table").Value).Split("."c).Last(), StringComparison.OrdinalIgnoreCase)).
            Select(Function(p_table) CleanIdentifier(p_table.Groups("table").Value)).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
        Return p_matching.Count = 1 AndAlso p_input.p_selector.p_targets.Any(Function(p_target) p_column.Equals(p_target.p_column, StringComparison.OrdinalIgnoreCase) AndAlso
            p_matching(0).Equals(CleanIdentifier(p_target.p_table), StringComparison.OrdinalIgnoreCase))
    End Function

    Private Function CleanIdentifier(p_text As String) As String
        Return Regex.Replace(p_text.Replace(ChrW(96).ToString(), String.Empty), "\s+", String.Empty)
    End Function

    Private Function ParameterKey(p_marker As Match, p_index As Integer) As String
        If p_marker.Groups("name").Success Then Return "n:" & p_marker.Groups("name").Value
        Return "p:" & (p_index + 1).ToString(CultureInfo.InvariantCulture)
    End Function

    Private Function ParameterType(p_type As String) As QueryParamType
        Select Case p_type
            Case "int" : Return QueryParamType.WholeNumber
            Case "decimal", "number", "float" : Return QueryParamType.Number
            Case "date" : Return QueryParamType.Date
            Case "bool" : Return QueryParamType.BooleanValue
            Case "bytes" : Return QueryParamType.BinaryHex
            Case "text", "uuid", "datetime" : Return QueryParamType.Text
            Case Else : Return QueryParamType.CatalogValue
        End Select
    End Function

    Friend Function Bind(p_sql As String, p_values As IDictionary(Of String, Object)) As String
        Dim p_matches As List(Of Match) = SqlSplitter.ParameterMatches(p_sql)
        Dim p_result As New StringBuilder()
        Dim p_cursor As Integer = 0
        For p_index As Integer = 0 To p_matches.Count - 1
            Dim p_match As Match = p_matches(p_index)
            p_result.Append(p_sql, p_cursor, p_match.Index - p_cursor)
            p_result.Append(SqlLiteral(p_values(ParameterKey(p_match, p_index))))
            p_cursor = p_match.Index + p_match.Length
        Next
        p_result.Append(p_sql, p_cursor, p_sql.Length - p_cursor)
        Return p_result.ToString()
    End Function

    Friend Function SqlLiteral(p_value As Object) As String
        If p_value Is Nothing Then Return "NULL"
        If TypeOf p_value Is Boolean Then Return If(DirectCast(p_value, Boolean), "TRUE", "FALSE")
        If TypeOf p_value Is Long OrElse TypeOf p_value Is Decimal Then Return Convert.ToString(p_value, CultureInfo.InvariantCulture)
        If TypeOf p_value Is Byte() Then Return "X'" & Convert.ToHexString(DirectCast(p_value, Byte())) & "'"
        Dim p_text As String = DirectCast(p_value, String)
        ' Hex-encoded UTF-8 keeps supplied text independent of SQL-mode quoting rules.
        Return "CONVERT(X'" & Convert.ToHexString(Encoding.UTF8.GetBytes(p_text)) & "' USING utf8mb4)"
    End Function
End Module
