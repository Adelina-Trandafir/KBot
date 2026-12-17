Option Strict On
Imports System.Text.Json
Imports System.Text.Json.Serialization

Friend NotInheritable Class ApplicationSqlSelectorCatalog
    <JsonPropertyName("definitions")>
    Public Property p_definitions As New Dictionary(Of String, ApplicationSqlSelectorDefinition)(StringComparer.Ordinal)
End Class

Friend NotInheritable Class ApplicationSqlSelectorDefinition
    <JsonPropertyName("label")>
    Public Property p_label As String
    <JsonPropertyName("database")>
    Public Property p_database As String
    <JsonPropertyName("value")>
    Public Property p_value As ApplicationSqlSelectorField
    <JsonPropertyName("display")>
    Public Property p_display As ApplicationSqlSelectorDisplay
    <JsonPropertyName("order_by")>
    Public Property p_order As New List(Of ApplicationSqlSelectorOrder)
    <JsonPropertyName("depends_on")>
    Public Property p_dependencies As New List(Of ApplicationSqlSelectorDependency)
    <JsonPropertyName("join")>
    Public Property p_join As ApplicationSqlSelectorJoin
    <JsonPropertyName("lookup_filters")>
    Public Property p_filters As New List(Of ApplicationSqlSelectorFilter)
End Class

Friend Class ApplicationSqlSelectorField
    <JsonPropertyName("table")>
    Public Property p_table As String
    <JsonPropertyName("column")>
    Public Property p_column As String
    <JsonPropertyName("format")>
    Public Property p_format As String
End Class

Friend NotInheritable Class ApplicationSqlSelectorOrder
    Inherits ApplicationSqlSelectorField

    <JsonPropertyName("type")>
    Public Property p_type As String
    <JsonPropertyName("direction")>
    Public Property p_direction As String
    <JsonPropertyName("culture")>
    Public Property p_culture As String
End Class

Friend NotInheritable Class ApplicationSqlSelectorFilter
    Inherits ApplicationSqlSelectorField

    <JsonPropertyName("value")>
    Public Property p_value As JsonElement
    <JsonPropertyName("null_as_zero")>
    Public Property p_nullAsZero As Boolean
End Class

Friend NotInheritable Class ApplicationSqlSelectorDisplay
    <JsonPropertyName("fields")>
    Public Property p_fields As New List(Of ApplicationSqlSelectorField)
    <JsonPropertyName("separator")>
    Public Property p_separator As String = " · "
End Class

Friend NotInheritable Class ApplicationSqlSelectorJoin
    <JsonPropertyName("table")>
    Public Property p_table As String
    <JsonPropertyName("columns")>
    Public Property p_columns As New List(Of String)
End Class

Friend NotInheritable Class ApplicationSqlSelectorDependency
    <JsonPropertyName("key")>
    Public Property p_key As String
    <JsonPropertyName("column")>
    Public Property p_column As String
    <JsonPropertyName("required")>
    Public Property p_required As Boolean
End Class

Friend NotInheritable Class ApplicationSqlSelectorLink
    <JsonPropertyName("ref")>
    Public Property p_ref As String
    <JsonPropertyName("targets")>
    Public Property p_targets As New List(Of ApplicationSqlSelectorField)
    <JsonPropertyName("dependency_bindings")>
    Public Property p_bindings As New List(Of ApplicationSqlSelectorBinding)
End Class

Friend NotInheritable Class ApplicationSqlSelectorBinding
    <JsonPropertyName("key")>
    Public Property p_key As String
    <JsonPropertyName("parameter_name")>
    Public Property p_parameter As String
End Class

Friend NotInheritable Class ApplicationSqlSelectorPlan
    Friend ReadOnly p_ref As String
    Friend ReadOnly p_definition As ApplicationSqlSelectorDefinition
    Friend ReadOnly p_dependencyFields As New Dictionary(Of String, String)(StringComparer.Ordinal)
    Friend ReadOnly p_dependencySelectors As New Dictionary(Of String, String)(StringComparer.Ordinal)
    Friend ReadOnly p_ownerColumn As String

    Friend Sub New(p_ref As String, p_definition As ApplicationSqlSelectorDefinition, Optional p_ownerColumn As String = Nothing)
        Me.p_ref = p_ref
        Me.p_definition = p_definition
        Me.p_ownerColumn = p_ownerColumn
    End Sub
End Class

Friend NotInheritable Class ApplicationSqlChoice
    Friend ReadOnly p_key As Object
    Friend Property p_caption As String

    Friend Sub New(p_key As Object, p_caption As String)
        Me.p_key = p_key
        Me.p_caption = p_caption
    End Sub

    Public Overrides Function ToString() As String
        Return p_caption
    End Function
End Class
