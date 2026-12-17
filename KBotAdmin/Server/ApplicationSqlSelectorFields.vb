Option Strict On

Friend NotInheritable Class ApplicationSqlSelectorFields
    Private ReadOnly p_catalog As ApplicationSqlSelectorCatalog
    Private ReadOnly p_actual As IReadOnlyList(Of QueryParamDef)
    Private ReadOnly p_context As New Dictionary(Of String, QueryParamDef)(StringComparer.Ordinal)
    Private ReadOnly p_added As New HashSet(Of String)(StringComparer.Ordinal)
    Private ReadOnly p_visiting As New HashSet(Of String)(StringComparer.Ordinal)
    Private ReadOnly p_ordered As New List(Of QueryParamDef)

    Private Sub New(p_params As IReadOnlyList(Of QueryParamDef), p_catalog As ApplicationSqlSelectorCatalog)
        p_actual = p_params
        Me.p_catalog = p_catalog
    End Sub

    Friend Shared Function Build(p_params As IReadOnlyList(Of QueryParamDef), p_catalog As ApplicationSqlSelectorCatalog) As IReadOnlyList(Of QueryParamDef)
        If p_catalog?.p_definitions Is Nothing OrElse p_catalog.p_definitions.Count = 0 Then Return p_params
        Dim p_builder As New ApplicationSqlSelectorFields(p_params, p_catalog)
        For Each p_param As QueryParamDef In p_params
            p_builder.Place(p_param)
        Next
        Return p_builder.p_ordered
    End Function

    Private Sub Place(p_param As QueryParamDef)
        If p_added.Contains(p_param.Name) OrElse Not p_visiting.Add(p_param.Name) Then Return
        Dim p_link As ApplicationSqlSelectorLink = p_param.p_selectorLink
        Dim p_definition As ApplicationSqlSelectorDefinition = Nothing
        If p_link IsNot Nothing AndAlso Not String.IsNullOrEmpty(p_link.p_ref) AndAlso
            p_catalog.p_definitions.TryGetValue(p_link.p_ref, p_definition) Then
            Dim p_ownerColumn As String = Nothing
            Dim p_planned As New Dictionary(Of String, String)(StringComparer.Ordinal)
            Dim p_sources As New Dictionary(Of String, String)(StringComparer.Ordinal)
            For Each p_dependency As ApplicationSqlSelectorDependency In p_definition.p_dependencies
                Dim p_binding As ApplicationSqlSelectorBinding = p_link.p_bindings.FirstOrDefault(Function(p_b) p_b.p_key = p_dependency.p_key)
                Dim p_field As QueryParamDef = Nothing
                If Not String.IsNullOrEmpty(p_binding?.p_parameter) Then
                    p_field = p_actual.FirstOrDefault(Function(p_other) p_other IsNot p_param AndAlso p_other.p_catalogName = p_binding.p_parameter AndAlso
                                                            Not p_visiting.Contains(p_other.Name))
                End If
                Dim p_expected As String = ContextSelector(p_link.p_ref, p_dependency.p_key)
                If p_expected IsNot Nothing AndAlso p_field?.p_selectorLink IsNot Nothing AndAlso p_field.p_selectorLink.p_ref <> p_expected Then
                    p_field = Nothing
                End If
                If p_dependency.p_key = "titular_cont" AndAlso p_field IsNot Nothing Then
                    Select Case p_field.p_selectorLink?.p_ref
                        Case "kbot.furnizor" : p_ownerColumn = "IdFurnizor"
                        Case "avacont.partener" : p_ownerColumn = "IdPartener"
                        Case Else : p_field = Nothing
                    End Select
                End If
                If p_field Is Nothing AndAlso p_dependency.p_required Then p_field = ContextField(p_link.p_ref, p_dependency.p_key)
                If p_field Is Nothing OrElse p_visiting.Contains(p_field.Name) Then Continue For
                Place(p_field)
                p_planned.Add(p_dependency.p_key, p_field.Name)
                If p_field.p_selector IsNot Nothing Then p_sources.Add(p_dependency.p_key, p_field.p_selector.p_ref)
            Next
            Dim p_plan As New ApplicationSqlSelectorPlan(p_link.p_ref, p_definition, p_ownerColumn)
            For Each p_binding As KeyValuePair(Of String, String) In p_planned
                p_plan.p_dependencyFields.Add(p_binding.Key, p_binding.Value)
            Next
            For Each p_source As KeyValuePair(Of String, String) In p_sources
                p_plan.p_dependencySelectors.Add(p_source.Key, p_source.Value)
            Next
            p_param.p_selector = p_plan
        End If
        p_visiting.Remove(p_param.Name)
        p_added.Add(p_param.Name)
        p_ordered.Add(p_param)
    End Sub

    Private Function ContextField(p_parent As String, p_key As String) As QueryParamDef
        Dim p_ref As String = ContextSelector(p_parent, p_key)
        If p_ref IsNot Nothing Then
            Dim p_matches As List(Of QueryParamDef) = p_actual.Where(Function(p_param) p_param.p_selectorLink?.p_ref = p_ref AndAlso
                                                                       Not p_visiting.Contains(p_param.Name)).ToList()
            If p_matches.Count = 1 Then Return p_matches(0)
        End If
        Dim p_name As String = "ctx:" & If(p_ref, p_key)
        Dim p_contextField As QueryParamDef = Nothing
        If p_context.TryGetValue(p_name, p_contextField) Then Return p_contextField
        Dim p_definition As ApplicationSqlSelectorDefinition = Nothing
        If p_ref IsNot Nothing AndAlso p_catalog.p_definitions.TryGetValue(p_ref, p_definition) Then
            p_contextField = New QueryParamDef(p_name, p_definition.p_label, QueryParamType.CatalogValue, True, "Context pentru opțiunile din bază.") With {
                .p_selectorLink = New ApplicationSqlSelectorLink With {.p_ref = p_ref}
            }
        Else
            Select Case p_key
                Case "operator_email"
                    p_contextField = New QueryParamDef(p_name, "E-mail operator", QueryParamType.Text, True, "Contul pentru care se citesc subunitățile ADECHIT.")
                Case "titular_cont"
                    p_contextField = New QueryParamDef(p_name, "Titular cont", QueryParamType.Text, True, "Introduceți furnizor:ID, partener:ID sau persoana:ID.")
                Case "unitate_contabila"
                    p_contextField = New QueryParamDef(p_name, "ID unitate contabilă", QueryParamType.WholeNumber, True, "Cheia IdUnitate din baza aleasă.")
                Case Else
                    p_contextField = New QueryParamDef(p_name, p_key, QueryParamType.WholeNumber, True, "Context pentru opțiunile din bază.")
            End Select
        End If
        p_context(p_name) = p_contextField
        Return p_contextField
    End Function

    Private Shared Function ContextSelector(p_parent As String, p_key As String) As String
        Select Case p_key
            Case "subunit"
                If p_parent.StartsWith("vercon.", StringComparison.Ordinal) Then Return "vercon.subunit"
                If p_parent.StartsWith("adechit.", StringComparison.Ordinal) Then Return "adechit.subunit"
                Return "avacont.subunit"
            Case "gestiune" : Return "vercon.gestiune"
            Case "exercitiu" : Return "vercon.exercitiu"
            Case "grupa" : Return "adechit.grupa"
            Case "copil" : Return "adechit.copil"
            Case "sursa_sector" : Return "avacont.sursa_sector"
            Case "jurnal" : Return "avacont.jurnal"
            Case "ddf" : Return "forexe.ddf"
            Case "client" : Return "efactura.client"
            Case "unitate_contabila" : Return "avacont.unitate_contabila"
            Case Else : Return Nothing
        End Select
    End Function
End Class
