Option Strict On
Imports System.Text.Json.Nodes
Imports System.Text.RegularExpressions

Friend Module ApplicationSqlCatalogSqlEdit
    Private ReadOnly p_predicate As New Regex(
        "(?<field>(?:(?:\x60?[A-Za-z_]\w*\x60?)\s*\.\s*)?\x60?[A-Za-z_]\w*\x60?)\s*(?<operator><=>|<=|>=|<>|!=|=|<|>|\b(?:NOT\s+)?(?:LIKE|IN)\b)\s*\(?\s*$",
        RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
    Private ReadOnly p_reportTable As New Regex("\{\{TABLE:(?<table>[A-Za-z_]\w*)\}\}", RegexOptions.CultureInvariant)

    Friend Sub Update(p_query As JsonObject, p_entry As ApplicationSqlEntry, p_sql As String)
        Dim p_definition As JsonObject = p_query("sql").AsObject()
        Dim p_previous As String = ApplicationSqlSourcePatch.Normalize(p_entry.p_editorText)
        Dim p_tokens As String() = ApplicationSqlSourcePatch.TemplateTokens(p_entry)
        Dim p_holes As List(Of Match) = ApplicationSqlSourcePatch.TemplateHoles(p_sql, p_tokens)
        Dim p_markers As List(Of Match) = ApplicationSqlSourcePatch.SqlMarkers(p_sql, p_holes)
        Dim p_oldMarkers As List(Of Match) = ApplicationSqlSourcePatch.SqlMarkers(p_previous,
            ApplicationSqlSourcePatch.TemplateHoles(p_previous, p_tokens))
        p_definition(If(p_definition("text") Is Nothing, "template", "text")) = JsonValue.Create(p_sql)
        UpdateParts(p_definition, p_entry, p_sql)

        Dim p_parameters As JsonObject = TryCast(p_query("parameters"), JsonObject)
        If p_parameters Is Nothing Then
            p_parameters = New JsonObject()
            p_query("parameters") = p_parameters
        End If
        Dim p_selectSql As String = p_reportTable.Replace(p_sql,
            Function(p_match) p_match.Groups("table").Value.PadRight(p_match.Length))
        Dim p_targets As String() = p_markers.Select(Function(p_marker) SqlTarget(p_sql, p_marker)).ToArray()
        UpdatePlaceholders(p_parameters, p_sql, p_markers, p_targets)
        For Each p_input As JsonObject In ApplicationSqlCatalogWriteback.Objects(p_parameters("inputs")).
            Concat(ApplicationSqlCatalogWriteback.Objects(p_parameters("context_supplied")))
            Dim p_name As String = ApplicationSqlCatalogWriteback.Text(p_input, "name")
            Dim p_positions As New List(Of Integer)
            Dim p_positional As JsonArray = TryCast(p_input("positions"), JsonArray)
            If p_positional IsNot Nothing Then p_positions.AddRange(p_positional.Select(Function(p_node) p_node.GetValue(Of Integer)() - 1))
            Dim p_indexes As Integer() = Enumerable.Range(0, p_markers.Count).
                Where(Function(p_index) BelongsTo(p_markers(p_index), p_index, p_name, p_positions)).ToArray()
            If p_indexes.Length = 0 Then Continue For
            UpdateTarget(p_input, p_indexes.Select(Function(p_index) p_targets(p_index)))
            Dim p_selector As ApplicationSqlInput = p_entry.p_parameters.p_inputs.Concat(p_entry.p_parameters.p_context).
                FirstOrDefault(Function(p_candidate) String.Equals(p_candidate.p_name, p_name, StringComparison.Ordinal))
            If p_selector?.p_selector IsNot Nothing AndAlso Not p_indexes.All(
                Function(p_index) ApplicationSqlBinding.SelectorMatches(p_selectSql, p_entry, p_markers(p_index), p_selector) OrElse
                    (p_index < p_oldMarkers.Count AndAlso SamePredicate(p_previous, p_oldMarkers(p_index), p_sql, p_markers(p_index)))) Then
                p_input.Remove("selector")
            End If
        Next
        For Each p_use As JsonObject In ApplicationSqlCatalogWriteback.Objects(p_query("uses"))
            Dim p_binding As JsonObject = TryCast(p_use("binding"), JsonObject)
            If p_binding IsNot Nothing Then
                For Each p_item As JsonObject In ApplicationSqlCatalogWriteback.Objects(p_binding("items"))
                    Dim p_name As String = ApplicationSqlCatalogWriteback.Text(p_item, "name")
                    Dim p_position As Integer = If(p_item("position")?.GetValue(Of Integer)(), 0) - 1
                    Dim p_indexes As Integer() = Enumerable.Range(0, p_markers.Count).
                        Where(Function(p_index) BelongsTo(p_markers(p_index), p_index, p_name, {p_position})).ToArray()
                    If p_indexes.Length > 0 Then UpdateTarget(p_item, p_indexes.Select(Function(p_index) p_targets(p_index)))
                Next
            End If
            Dim p_transformation As JsonObject = TryCast(p_use("transformation"), JsonObject)
            If p_transformation IsNot Nothing Then UpdateVariant(p_transformation, p_previous, p_sql, p_tokens)
        Next
    End Sub

    Private Sub UpdateParts(p_definition As JsonObject, p_entry As ApplicationSqlEntry, p_sql As String)
        Dim p_existing As JsonObject() = ApplicationSqlCatalogWriteback.Objects(p_definition("parts")).ToArray()
        If p_existing.Length = 0 Then Return
        Dim p_parts As New JsonArray()
        Dim p_start As Integer
        For p_index As Integer = 0 To p_existing.Length - 1
            If p_entry.p_sql.p_parts(p_index).p_kind = "literal" Then Continue For
            Dim p_marker As String = p_entry.p_sql.p_parts(p_index).p_marker
            Dim p_at As Integer = p_sql.IndexOf(p_marker, p_start, StringComparison.Ordinal)
            If p_at < 0 Then Throw New InvalidOperationException("Lipsește expresia Python din șablon: " & p_marker)
            If p_at > p_start Then p_parts.Add(New JsonObject From {{"kind", JsonValue.Create("literal")}, {"text", JsonValue.Create(p_sql.Substring(p_start, p_at - p_start))}})
            p_parts.Add(p_existing(p_index).DeepClone())
            p_start = p_at + p_marker.Length
        Next
        If p_start < p_sql.Length Then p_parts.Add(New JsonObject From {{"kind", JsonValue.Create("literal")}, {"text", JsonValue.Create(p_sql.Substring(p_start))}})
        p_definition("parts") = p_parts
    End Sub

    Private Sub UpdatePlaceholders(p_parameters As JsonObject, p_sql As String, p_markers As List(Of Match), p_targets As String())
        Dim p_previous As Dictionary(Of Integer, JsonObject) = ApplicationSqlCatalogWriteback.Objects(p_parameters("placeholders")).
            ToDictionary(Function(p_node) ApplicationSqlCatalogWriteback.Number(p_node, "position"))
        Dim p_result As New JsonArray()
        For p_index As Integer = 0 To p_markers.Count - 1
            Dim p_marker As Match = p_markers(p_index)
            Dim p_prior As JsonObject = Nothing
            Dim p_markerNode As JsonObject = New JsonObject()
            If p_previous.TryGetValue(p_index + 1, p_prior) AndAlso ApplicationSqlCatalogWriteback.Text(p_prior, "marker") = p_marker.Value Then
                p_markerNode = DirectCast(p_prior.DeepClone(), JsonObject)
            End If
            p_markerNode("position") = JsonValue.Create(p_index + 1)
            p_markerNode("marker") = JsonValue.Create(p_marker.Value)
            p_markerNode("offset") = JsonValue.Create(ApplicationSqlCatalogWriteback.CodePoints(p_sql, 0, p_marker.Index))
            If p_marker.Groups("name").Success Then p_markerNode("name") = JsonValue.Create(p_marker.Groups("name").Value)
            UpdateTarget(p_markerNode, {p_targets(p_index)})
            p_result.Add(p_markerNode)
        Next
        p_parameters("placeholders") = p_result
    End Sub

    Private Sub UpdateTarget(p_node As JsonObject, p_targets As IEnumerable(Of String))
        Dim p_target As String() = p_targets.Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
        If p_target.Length = 1 AndAlso p_target(0) IsNot Nothing Then
            p_node("sql_target") = JsonValue.Create(p_target(0))
        Else
            p_node.Remove("sql_target")
        End If
    End Sub

    Private Function BelongsTo(p_marker As Match, p_index As Integer, p_name As String, p_positions As IEnumerable(Of Integer)) As Boolean
        Return If(p_marker.Groups("name").Success, String.Equals(p_marker.Groups("name").Value, p_name, StringComparison.Ordinal), p_positions.Contains(p_index))
    End Function

    Private Function SqlTarget(p_sql As String, p_marker As Match) As String
        Dim p_match As Match = p_predicate.Match(p_sql.Substring(0, p_marker.Index))
        If Not p_match.Success Then Return Nothing
        Return p_match.Groups("field").Value & " " & p_match.Groups("operator").Value
    End Function

    Private Function SamePredicate(p_before As String, p_oldMarker As Match, p_after As String, p_newMarker As Match) As Boolean
        ' Identical code before the marker also preserves targets the table resolver cannot prove (e.g. INSERT VALUES).
        Dim p_oldPrefix As String = p_before.Substring(0, p_oldMarker.Index).TrimEnd()
        Dim p_newPrefix As String = p_after.Substring(0, p_newMarker.Index).TrimEnd()
        Return String.Equals(p_oldPrefix, p_newPrefix, StringComparison.Ordinal)
    End Function

    Private Sub UpdateVariant(p_transformation As JsonObject, p_previous As String, p_sql As String, p_tokens As String())
        Dim p_variant As JsonObject = TryCast(p_transformation("sql_variant"), JsonObject)
        If p_variant Is Nothing Then Return
        Dim p_oldHoles As List(Of Match) = ApplicationSqlSourcePatch.TemplateHoles(p_previous, p_tokens)
        Dim p_newHoles As List(Of Match) = ApplicationSqlSourcePatch.TemplateHoles(p_sql, p_tokens)
        Dim p_variantText As String = ApplicationSqlSourcePatch.Normalize(ApplicationSqlCatalogWriteback.Text(p_variant, "text"))
        Dim p_result As New System.Text.StringBuilder()
        Dim p_oldStart As Integer
        Dim p_newStart As Integer
        Dim p_at As Integer
        For p_index As Integer = 0 To p_oldHoles.Count
            Dim p_oldEnd As Integer = If(p_index = p_oldHoles.Count, p_previous.Length, p_oldHoles(p_index).Index)
            Dim p_newEnd As Integer = If(p_index = p_newHoles.Count, p_sql.Length, p_newHoles(p_index).Index)
            Dim p_literal As String = p_previous.Substring(p_oldStart, p_oldEnd - p_oldStart)
            Dim p_literalAt As Integer = If(p_index = 0, 0,
                If(p_index = p_oldHoles.Count, p_variantText.Length - p_literal.Length,
                   p_variantText.IndexOf(p_literal, p_at, StringComparison.Ordinal)))
            If p_literalAt < p_at OrElse p_literalAt + p_literal.Length > p_variantText.Length OrElse
               Not String.Equals(p_literal, p_variantText.Substring(p_literalAt, p_literal.Length), StringComparison.Ordinal) OrElse
               (p_index > 0 AndAlso p_index < p_oldHoles.Count AndAlso
                (p_literal.Length = 0 OrElse p_variantText.IndexOf(p_literal, p_literalAt + 1, StringComparison.Ordinal) >= 0)) Then
                p_transformation.Remove("sql_variant")
                Return
            End If
            p_result.Append(p_variantText, p_at, p_literalAt - p_at).Append(p_sql, p_newStart, p_newEnd - p_newStart)
            p_at = p_literalAt + p_literal.Length
            If p_index < p_oldHoles.Count Then
                p_oldStart = p_oldEnd + p_oldHoles(p_index).Length
                p_newStart = p_newEnd + p_newHoles(p_index).Length
            End If
        Next
        If p_at <> p_variantText.Length Then
            p_transformation.Remove("sql_variant")
            Return
        End If
        Dim p_next As String = p_result.ToString()
        Dim p_markers As List(Of Match) = SqlSplitter.ParameterMatches(p_next)
        p_variant("text") = JsonValue.Create(p_next)
        UpdatePlaceholders(p_variant, p_next, p_markers, p_markers.Select(Function(p_marker) SqlTarget(p_next, p_marker)).ToArray())
    End Sub
End Module
