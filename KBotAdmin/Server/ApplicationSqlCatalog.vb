Option Strict On
Imports System.IO
Imports System.Text.Json
Imports System.Text.Json.Serialization

Friend NotInheritable Class ApplicationSqlCatalog
    Friend Const p_defaultPath As String = "PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json"

    <JsonPropertyName("format")>
    Public Property p_format As String
    <JsonPropertyName("version")>
    Public Property p_version As Integer
    <JsonPropertyName("files")>
    Public Property p_files As New List(Of ApplicationSqlFile)
    <JsonPropertyName("queries")>
    Public Property p_queries As New List(Of ApplicationSqlEntry)
    <JsonPropertyName("parameter_selectors")>
    Public Property p_selectors As New ApplicationSqlSelectorCatalog
    <JsonPropertyName("writeback_files")>
    Public Property p_writebackFiles As New List(Of String)

    Friend Shared Function Load(p_path As String) As ApplicationSqlCatalog
        Return Read(File.ReadAllBytes(p_path))
    End Function

    Friend Shared Function Read(p_bytes As Byte()) As ApplicationSqlCatalog
        Dim p_result As ApplicationSqlCatalog = JsonSerializer.Deserialize(Of ApplicationSqlCatalog)(ReadText(p_bytes))
        If p_result Is Nothing OrElse p_result.p_format <> "kbot.application-sql-catalog" OrElse p_result.p_version <> 1 Then
            Throw New InvalidDataException("Alegeți un catalog kbot.application-sql-catalog, versiunea 1.")
        End If
        If p_result.p_queries Is Nothing OrElse p_result.p_files Is Nothing OrElse
           p_result.p_queries.Any(Function(p_entry) p_entry Is Nothing OrElse String.IsNullOrWhiteSpace(p_entry.p_id) OrElse
                p_entry.p_source Is Nothing OrElse String.IsNullOrWhiteSpace(p_entry.p_source.p_path) OrElse p_entry.p_sql Is Nothing) Then
            Throw New InvalidDataException("Catalogul conține poziții fără identificator, sursă sau SQL.")
        End If
        Return p_result
    End Function

    Friend Shared Function ReadText(p_bytes As Byte()) As String
        Dim p_offset As Integer = If(p_bytes.Length >= 3 AndAlso p_bytes(0) = &HEF AndAlso p_bytes(1) = &HBB AndAlso p_bytes(2) = &HBF, 3, 0)
        Return New System.Text.UTF8Encoding(False, True).GetString(p_bytes, p_offset, p_bytes.Length - p_offset)
    End Function
End Class

Friend NotInheritable Class ApplicationSqlEntry
    <JsonPropertyName("id")>
    Public Property p_id As String
    <JsonPropertyName("application")>
    Public Property p_application As String
    <JsonPropertyName("function")>
    Public Property p_function As String
    <JsonPropertyName("symbol")>
    Public Property p_symbol As String
    <JsonPropertyName("operation")>
    Public Property p_operation As String
    <JsonPropertyName("kind")>
    Public Property p_kind As String
    <JsonPropertyName("source")>
    Public Property p_source As ApplicationSqlSpan
    <JsonPropertyName("sql")>
    Public Property p_sql As ApplicationSqlText
    <JsonPropertyName("parameters")>
    Public Property p_parameters As New ApplicationSqlParameters
    <JsonPropertyName("writeback")>
    Public Property p_writeback As New ApplicationSqlWriteback
    <JsonPropertyName("uses")>
    Public Property p_uses As New List(Of ApplicationSqlUse)
    <JsonPropertyName("related_definition_ids")>
    Public Property p_relatedIds As New List(Of String)

    Friend ReadOnly Property p_editorText As String
        Get
            Return If(p_sql.p_text, If(p_sql.p_template, If(p_sql.p_procedure, If(p_sql.p_procedureTemplate, String.Empty))))
        End Get
    End Property

    Friend ReadOnly Property p_caption As String
        Get
            Return If(p_symbol, If(p_operation, If(p_kind = "fragment", "Fragment SQL", "SQL la rulare")))
        End Get
    End Property
End Class

Friend Class ApplicationSqlLocation
    <JsonPropertyName("path")>
    Public Property p_path As String
    <JsonPropertyName("start_line")>
    Public Property p_line As Integer
    <JsonPropertyName("start_byte")>
    Public Property p_start As Integer
    <JsonPropertyName("end_byte_exclusive")>
    Public Property p_end As Integer
End Class

Friend NotInheritable Class ApplicationSqlSpan
    Inherits ApplicationSqlLocation

    <JsonPropertyName("original")>
    Public Property p_original As String
    <JsonPropertyName("source_sha256")>
    Public Property p_fileHash As String
    <JsonPropertyName("span_sha256")>
    Public Property p_spanHash As String
End Class

Friend NotInheritable Class ApplicationSqlFile
    <JsonPropertyName("path")>
    Public Property p_path As String
    <JsonPropertyName("encoding")>
    Public Property p_encoding As String
    <JsonPropertyName("line_endings")>
    Public Property p_lineEndings As New List(Of String)
    <JsonPropertyName("bom_bytes")>
    Public Property p_bomBytes As Integer
    <JsonPropertyName("sha256")>
    Public Property p_hash As String
End Class

Friend NotInheritable Class ApplicationSqlText
    <JsonPropertyName("availability")>
    Public Property p_availability As String
    <JsonPropertyName("text")>
    Public Property p_text As String
    <JsonPropertyName("template")>
    Public Property p_template As String
    <JsonPropertyName("parts")>
    Public Property p_parts As New List(Of ApplicationSqlPart)
    <JsonPropertyName("procedure_name")>
    Public Property p_procedure As String
    <JsonPropertyName("procedure_name_template")>
    Public Property p_procedureTemplate As String
End Class

Friend NotInheritable Class ApplicationSqlPart
    <JsonPropertyName("kind")>
    Public Property p_kind As String
    <JsonPropertyName("text")>
    Public Property p_text As String
    <JsonPropertyName("expression")>
    Public Property p_expression As String
    <JsonPropertyName("conversion")>
    Public Property p_conversion As String
    <JsonPropertyName("format_spec")>
    Public Property p_formatSpec As String
    <JsonPropertyName("field")>
    Public Property p_field As String
    <JsonPropertyName("format")>
    Public Property p_percentFormat As String
    <JsonPropertyName("placeholder")>
    Public Property p_placeholder As String

    Friend ReadOnly Property p_marker As String
        Get
            Return "{{" & If(p_placeholder, p_expression) & "}}"
        End Get
    End Property
End Class

Friend NotInheritable Class ApplicationSqlParameters
    <JsonPropertyName("inputs")>
    Public Property p_inputs As New List(Of ApplicationSqlInput)
    <JsonPropertyName("context_supplied")>
    Public Property p_context As New List(Of ApplicationSqlInput)
End Class

Friend NotInheritable Class ApplicationSqlInput
    <JsonPropertyName("name")>
    Public Property p_name As String
    <JsonPropertyName("marker")>
    Public Property p_marker As String
    <JsonPropertyName("positions")>
    Public Property p_positions As New List(Of Integer)
    <JsonPropertyName("type")>
    Public Property p_type As String
    <JsonPropertyName("role")>
    Public Property p_role As String
    <JsonPropertyName("sql_target")>
    Public Property p_sqlTarget As String
    <JsonPropertyName("selector")>
    Public Property p_selector As ApplicationSqlSelectorLink
End Class

Friend NotInheritable Class ApplicationSqlUse
    <JsonPropertyName("application")>
    Public Property p_application As String
    <JsonPropertyName("function")>
    Public Property p_function As String
    <JsonPropertyName("location")>
    Public Property p_location As ApplicationSqlLocation
    <JsonPropertyName("transformation")>
    Public Property p_transformation As ApplicationSqlTransformation
    <JsonPropertyName("binding")>
    Public Property p_binding As ApplicationSqlBindingInfo
End Class

Friend NotInheritable Class ApplicationSqlBindingInfo
    <JsonPropertyName("items")>
    Public Property p_items As New List(Of ApplicationSqlBindingItem)
End Class

Friend NotInheritable Class ApplicationSqlBindingItem
    <JsonPropertyName("position")>
    Public Property p_position As Integer?
    <JsonPropertyName("name")>
    Public Property p_name As String
    <JsonPropertyName("expression")>
    Public Property p_expression As String
    <JsonPropertyName("type")>
    Public Property p_type As String
    <JsonPropertyName("role")>
    Public Property p_role As String
    <JsonPropertyName("sql_target")>
    Public Property p_sqlTarget As String
End Class

Friend NotInheritable Class ApplicationSqlTransformation
    <JsonPropertyName("sql_variant")>
    Public Property p_variant As ApplicationSqlVariant
End Class

Friend NotInheritable Class ApplicationSqlVariant
    <JsonPropertyName("text")>
    Public Property p_text As String
    <JsonPropertyName("complete")>
    Public Property p_complete As Boolean
End Class

Friend NotInheritable Class ApplicationSqlWriteback
    <JsonPropertyName("mode")>
    Public Property p_mode As String
    <JsonPropertyName("target")>
    Public Property p_target As String
End Class
