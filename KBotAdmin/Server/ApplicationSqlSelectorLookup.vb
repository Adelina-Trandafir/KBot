Option Strict On
Imports System.Globalization
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Threading

Friend NotInheritable Class ApplicationSqlSelectorLookup
    Private Shared ReadOnly p_identifier As New Regex("\A[A-Za-z_][A-Za-z_0-9]*\z", RegexOptions.CultureInvariant)
    Private Shared ReadOnly p_ro As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")

    Private Sub New()
    End Sub

    Friend Shared Async Function ReadAsync(p_client As AdminClient, p_database As String, p_plan As ApplicationSqlSelectorPlan,
                                           p_context As IReadOnlyDictionary(Of String, Object),
                                           p_cancel As CancellationToken) As Task(Of List(Of ApplicationSqlChoice))
        Dim p_definition As ApplicationSqlSelectorDefinition = p_plan.p_definition
        Dim p_db As String = If(p_definition.p_database = "selected_unit", p_database, p_definition.p_database)
        Dim p_slots As Integer = p_definition.p_display.p_fields.Count
        Dim p_projection As New List(Of String) From {FieldSql(p_definition, p_definition.p_value) & " AS choice_key"}
        For p_index As Integer = 0 To p_slots - 1
            p_projection.Add(FieldSql(p_definition, p_definition.p_display.p_fields(p_index)) & " AS " & AliasOf("visible_", p_index))
        Next
        Dim p_orderSql As New List(Of String)
        For p_index As Integer = 0 To p_definition.p_order.Count - 1
            Dim p_field As ApplicationSqlSelectorOrder = p_definition.p_order(p_index)
            Dim p_alias As String = AliasOf("sort_", p_index)
            p_projection.Add(FieldSql(p_definition, p_field) & " AS " & p_alias)
            p_orderSql.Add(p_alias & If(p_field.p_direction = "desc", " DESC", " ASC"))
        Next
        p_orderSql.Add("choice_key")
        For p_index As Integer = 0 To p_slots - 1
            p_orderSql.Add(AliasOf("visible_", p_index))
        Next

        Dim p_from As String = TableSql(p_definition.p_value.p_table) & " AS b"
        If p_definition.p_join IsNot Nothing Then
            If p_definition.p_join.p_columns.Count = 0 Then Throw New AdminException("Catalogul nu precizează cheile de legătură pentru " & p_definition.p_label & ".")
            p_from &= " INNER JOIN " & TableSql(p_definition.p_join.p_table) & " AS j ON " &
                String.Join(" AND ", p_definition.p_join.p_columns.Select(Function(p_column) "b." & Identifier(p_column) & "=j." & Identifier(p_column)))
        End If
        Dim p_conditions As New List(Of String) From {FieldSql(p_definition, p_definition.p_value) & " IS NOT NULL"}
        For Each p_filter As ApplicationSqlSelectorFilter In p_definition.p_filters
            Dim p_field As String = FieldSql(p_definition, p_filter)
            If p_filter.p_nullAsZero Then p_field = "COALESCE(" & p_field & ",0)"
            Dim p_value As Object = KeyValue(p_filter.p_value)
            p_conditions.Add(p_field & If(p_value Is Nothing, " IS NULL", "=" & ApplicationSqlBinding.SqlLiteral(p_value)))
        Next
        AddContext(p_conditions, p_plan, p_context)
        Dim p_sql As String = "SELECT DISTINCT " & String.Join(", ", p_projection) & " FROM " & p_from &
            " WHERE " & String.Join(" AND ", p_conditions) & " ORDER BY " & String.Join(", ", p_orderSql)

        Dim p_offset As Integer = 0
        Dim p_rows As New List(Of List(Of JsonElement))
        Do
            p_cancel.ThrowIfCancellationRequested()
            Dim p_results As New List(Of MultiQueryResult)
            Dim p_pageSql As String = p_sql & " LIMIT " & (MultiQueryRunner.RowLimit + 1).ToString(CultureInfo.InvariantCulture) &
                " OFFSET " & p_offset.ToString(CultureInfo.InvariantCulture)
            Await MultiQueryRunner.RunAsync(p_client, {p_db}, {p_pageSql}, p_results)
            p_cancel.ThrowIfCancellationRequested()
            Dim p_result As MultiQueryResult = p_results.SingleOrDefault()
            If p_result?.Table Is Nothing Then Throw New AdminException(If(p_result?.ErrorText, "Lista de opțiuni nu a fost primită."))
            p_rows.AddRange(p_result.Table.Page.Rows)
            If Not p_result.IsCut Then Exit Do
            p_offset += p_result.RowCount
        Loop
        Dim p_sorted = p_rows.OrderBy(Function(p_row) p_row, Comparer(Of List(Of JsonElement)).Create(
            Function(p_left, p_right) CompareRows(p_left, p_right, p_definition, p_slots)))
        Dim p_seen As New HashSet(Of Object)
        Dim p_choices As New List(Of ApplicationSqlChoice)
        For Each p_row As List(Of JsonElement) In p_sorted
            Dim p_key As Object = KeyValue(p_row(0))
            If p_key Is Nothing OrElse Not p_seen.Add(p_key) Then Continue For
            Dim p_display As List(Of String) = Enumerable.Range(0, p_slots).
                Select(Function(p_index) DisplayValue(p_row(p_index + 1), p_definition.p_display.p_fields(p_index).p_format)).ToList()
            Dim p_label As String = If(p_display.All(Function(p_text) p_text.Length = 0), InvariantKey(p_key),
                String.Join(p_definition.p_display.p_separator, p_display.Select(Function(p_text) If(p_text.Length = 0, "—", p_text))))
            p_choices.Add(New ApplicationSqlChoice(p_key, p_label))
        Next
        For Each p_duplicate In p_choices.GroupBy(Function(p_choice) p_choice.p_caption, AdminDataView.RomanianText).Where(Function(p_group) p_group.Count() > 1)
            For Each p_choice As ApplicationSqlChoice In p_duplicate
                p_choice.p_caption &= " · " & InvariantKey(p_choice.p_key)
            Next
        Next
        Return p_choices
    End Function

    Private Shared Sub AddContext(p_conditions As List(Of String), p_plan As ApplicationSqlSelectorPlan,
                                  p_values As IReadOnlyDictionary(Of String, Object))
        For Each p_dependency As ApplicationSqlSelectorDependency In p_plan.p_definition.p_dependencies
            Dim p_value As Object = Nothing
            If Not p_values.TryGetValue(p_dependency.p_key, p_value) OrElse p_value Is Nothing Then Continue For
            Dim p_literal As String = ApplicationSqlBinding.SqlLiteral(p_value)
            Select Case p_dependency.p_key
                Case "operator_email"
                    p_conditions.Add("(NOT EXISTS (SELECT 1 FROM AD_SubunitAccess a WHERE a.SubunitId=b.SubunitId) OR " &
                        "EXISTS (SELECT 1 FROM AD_SubunitAccess a WHERE a.SubunitId=b.SubunitId AND a.Email=" & p_literal & "))")
                Case "titular_cont"
                    AddOwnerCondition(p_conditions, p_plan.p_ownerColumn, p_value)
                Case Else
                    Dim p_condition As String = ContextPredicate(p_plan, p_dependency, p_literal, p_values)
                    If p_condition IsNot Nothing Then p_conditions.Add(p_condition)
            End Select
        Next
    End Sub

    Private Shared Function ContextPredicate(p_plan As ApplicationSqlSelectorPlan, p_dependency As ApplicationSqlSelectorDependency,
                                             p_literal As String, p_values As IReadOnlyDictionary(Of String, Object)) As String
        Dim p_ref As String = p_plan.p_ref
        Dim p_key As String = p_dependency.p_key
        If p_key = "luna" AndAlso (p_ref = "adechit.copil" OrElse p_ref = "adechit.grupa") Then
            Dim p_join As String = If(p_ref = "adechit.copil", "r.IDP=b.IDP", "r.IDG=b.IDG AND r.IDP IS NOT NULL")
            Dim p_group As Object = Nothing
            If p_ref = "adechit.copil" AndAlso p_values.TryGetValue("grupa", p_group) AndAlso p_group IsNot Nothing Then
                p_join &= " AND r.IDG=" & ApplicationSqlBinding.SqlLiteral(p_group)
            End If
            Return "EXISTS (SELECT 1 FROM AD_Prezenta r WHERE r.SubunitId=b.SubunitId AND " & p_join & " AND r.IDL=" & p_literal & ")"
        End If
        If p_key = "grupa" AndAlso p_ref = "adechit.copil" AndAlso p_values.ContainsKey("luna") Then Return Nothing
        If p_ref = "avacont.partener" AndAlso (p_key = "an" OrElse p_key = "sursa_sector") Then Return Nothing
        If p_key = "an" AndAlso p_ref.StartsWith("efactura.factura_", StringComparison.Ordinal) Then Return "YEAR(b." & Identifier(p_dependency.p_column) & ")=" & p_literal
        If p_key = "luna" AndAlso p_ref = "efactura.factura_primita" Then Return "MONTH(b.DataFact)=" & p_literal
        Dim p_dependencySelector As String = Nothing
        If p_key = "furnizor" AndAlso p_ref = "efactura.factura_primita" AndAlso
           p_plan.p_dependencySelectors.TryGetValue(p_key, p_dependencySelector) AndAlso p_dependencySelector = "kbot.furnizor" Then
            Return "b.CuiNormalizat=(SELECT f.CodFiscal FROM AVACONT_COMUN.Furnizori f WHERE f.IdFurnizor=" & p_literal & ")"
        End If
        Return If(String.IsNullOrEmpty(p_dependency.p_column), Nothing, "b." & Identifier(p_dependency.p_column) & "=" & p_literal)
    End Function

    Private Shared Sub AddOwnerCondition(p_conditions As List(Of String), p_column As String, p_value As Object)
        If p_column Is Nothing Then
            Dim p_text As String = Convert.ToString(p_value, CultureInfo.InvariantCulture)
            Dim p_parts As String() = p_text.Split(":"c)
            Dim p_id As Long
            If p_parts.Length <> 2 OrElse Not Long.TryParse(p_parts(1), NumberStyles.None, CultureInfo.InvariantCulture, p_id) OrElse p_id <= 0 Then
                Throw New AdminException("Titularul contului se introduce ca furnizor:ID, partener:ID sau persoana:ID.")
            End If
            Select Case p_parts(0).ToLowerInvariant()
                Case "furnizor" : p_column = "IdFurnizor"
                Case "partener" : p_column = "IdPartener"
                Case "persoana" : p_column = "IdOm"
                Case Else : Throw New AdminException("Tip necunoscut pentru titularul contului.")
            End Select
            p_value = p_id
        End If
        p_conditions.Add("b." & Identifier(p_column) & "=" & ApplicationSqlBinding.SqlLiteral(p_value))
    End Sub

    Private Shared Function CompareRows(p_left As List(Of JsonElement), p_right As List(Of JsonElement),
                                        p_definition As ApplicationSqlSelectorDefinition, p_slots As Integer) As Integer
        For p_index As Integer = 0 To p_definition.p_order.Count - 1
            Dim p_sort As ApplicationSqlSelectorOrder = p_definition.p_order(p_index)
            Dim p_leftValue As String = InvariantKey(KeyValue(p_left(1 + p_slots + p_index)))
            Dim p_rightValue As String = InvariantKey(KeyValue(p_right(1 + p_slots + p_index)))
            Dim p_result As Integer = CompareValue(p_leftValue, p_rightValue, p_sort)
            If p_result <> 0 Then Return If(p_sort.p_direction = "desc", -Math.Sign(p_result), p_result)
        Next
        Return 0
    End Function

    Private Shared Function CompareValue(p_left As String, p_right As String, p_sort As ApplicationSqlSelectorOrder) As Integer
        If p_sort.p_type = "number" Then
            Dim p_a, p_b As Decimal
            If Decimal.TryParse(p_left, NumberStyles.Float, CultureInfo.InvariantCulture, p_a) AndAlso
               Decimal.TryParse(p_right, NumberStyles.Float, CultureInfo.InvariantCulture, p_b) Then Return p_a.CompareTo(p_b)
        ElseIf p_sort.p_type = "date" Then
            Dim p_a, p_b As DateTime
            If DateTime.TryParse(p_left, CultureInfo.InvariantCulture, DateTimeStyles.None, p_a) AndAlso
               DateTime.TryParse(p_right, CultureInfo.InvariantCulture, DateTimeStyles.None, p_b) Then Return p_a.CompareTo(p_b)
        End If
        Return If(p_sort.p_culture = "ro-RO", p_ro.CompareInfo, CultureInfo.InvariantCulture.CompareInfo).
            Compare(p_left, p_right, CompareOptions.IgnoreCase)
    End Function

    Private Shared Function DisplayValue(p_cell As JsonElement, p_format As String) As String
        Dim p_value As Object = KeyValue(p_cell)
        If p_value Is Nothing Then Return String.Empty
        Dim p_number As Decimal
        If (p_format = "vat_percent" OrElse p_format = "abs") AndAlso
           Decimal.TryParse(InvariantKey(p_value), NumberStyles.Float, CultureInfo.InvariantCulture, p_number) Then
            If p_format = "vat_percent" Then Return (p_number / 100D).ToString("0.##", p_ro) & "%"
            Return Math.Abs(p_number).ToString(CultureInfo.InvariantCulture)
        End If
        Dim p_text As String = InvariantKey(p_value)
        Dim p_date As DateTime
        If p_format = "date" AndAlso DateTime.TryParse(p_text, CultureInfo.InvariantCulture, DateTimeStyles.None, p_date) Then Return p_date.ToString("dd.MM.yyyy", p_ro)
        Return p_text
    End Function

    Friend Shared Function InvariantKey(p_value As Object) As String
        Return If(Convert.ToString(p_value, CultureInfo.InvariantCulture), String.Empty)
    End Function

    Private Shared Function KeyValue(p_cell As JsonElement) As Object
        Select Case p_cell.ValueKind
            Case JsonValueKind.Null, JsonValueKind.Undefined : Return Nothing
            Case JsonValueKind.Number
                Dim p_whole As Long
                If p_cell.TryGetInt64(p_whole) Then Return p_whole
                Return p_cell.GetDecimal()
            Case JsonValueKind.String : Return p_cell.GetString()
            Case JsonValueKind.True, JsonValueKind.False : Return p_cell.GetBoolean()
            Case JsonValueKind.Object
                Dim p_text As JsonElement
                If p_cell.TryGetProperty("t", p_text) Then Return p_text.GetString()
        End Select
        Return Nothing
    End Function

    Private Shared Function FieldSql(p_definition As ApplicationSqlSelectorDefinition, p_field As ApplicationSqlSelectorField) As String
        If String.Equals(p_field.p_table, p_definition.p_value.p_table, StringComparison.OrdinalIgnoreCase) Then Return "b." & Identifier(p_field.p_column)
        If String.Equals(p_field.p_table, p_definition.p_join?.p_table, StringComparison.OrdinalIgnoreCase) Then Return "j." & Identifier(p_field.p_column)
        Throw New AdminException("Câmpul " & p_field.p_column & " nu aparține tabelelor selectorului.")
    End Function

    Private Shared Function AliasOf(p_prefix As String, p_index As Integer) As String
        Return p_prefix & p_index.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function TableSql(p_table As String) As String
        Return String.Join(".", p_table.Split("."c).Select(AddressOf Identifier))
    End Function

    Private Shared Function Identifier(p_name As String) As String
        If String.IsNullOrWhiteSpace(p_name) OrElse Not p_identifier.IsMatch(p_name) Then Throw New AdminException("Identificator SQL invalid în catalogul selectoarelor.")
        Return ChrW(96) & p_name & ChrW(96)
    End Function
End Class
