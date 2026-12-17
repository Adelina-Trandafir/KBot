Option Strict On
Imports System.IO
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Text.RegularExpressions

''' <summary>One value a {{marker}} can take in the program, and when.</summary>
Friend NotInheritable Class SqlMarkerOption
    <JsonPropertyName("value")>
    Public Property p_value As String = String.Empty
    <JsonPropertyName("when")>
    Public Property p_when As String = String.Empty

    Public Overrides Function ToString() As String
        Return SqlMarkerInfo.Shown(p_value) & If(String.IsNullOrEmpty(p_when), String.Empty, "   ·   " & p_when)
    End Function
End Class

''' <summary>What stands behind one {{marker}} of a query (slice ME23-16).</summary>
Friend NotInheritable Class SqlMarkerInfo
    ''' <summary>How an empty replacement is shown: the piece is left out of the statement.</summary>
    Friend Const EmptyText As String = "(nimic)"

    <JsonPropertyName("marker")>
    Public Property p_marker As String = String.Empty
    <JsonPropertyName("expression")>
    Public Property p_expression As String = String.Empty
    <JsonPropertyName("meaning")>
    Public Property p_meaning As String = String.Empty
    ''' <summary>False = the value could not be told from the code; <see cref="p_value"/> is only a neutral filler.</summary>
    <JsonPropertyName("known")>
    Public Property p_known As Boolean
    <JsonPropertyName("value")>
    Public Property p_value As String = String.Empty
    <JsonPropertyName("options")>
    Public Property p_options As New List(Of SqlMarkerOption)

    Friend Shared Function Shown(k_value As String) As String
        Return If(String.IsNullOrEmpty(k_value), EmptyText, k_value)
    End Function
End Class

Friend NotInheritable Class SqlMarkerEntry
    <JsonPropertyName("verified")>
    Public Property p_verified As Boolean
    <JsonPropertyName("markers")>
    Public Property p_markers As New List(Of SqlMarkerInfo)
End Class

''' <summary>
''' The replacements worked out from the Python code by tools/SqlReplacements (file KBotAdmin/Json/sql_inlocuiri.json of the
''' repository). Read again at every trial, so a regenerated file is used at once. A missing file only means an empty table.
''' </summary>
Friend NotInheritable Class ApplicationSqlReplacements

    Private Const RelativePath As String = "KBotAdmin/Json/sql_inlocuiri.json"
    ''' <summary>A {{marker}} of the catalog, or a «{name}» field the program fills later (the trial window asks for both).</summary>
    Friend Shared ReadOnly p_markerPattern As New Regex("\{\{[^{}\r\n]+\}\}|(?<!\{)\{[A-Za-z_]\w*\}(?!\})", RegexOptions.CultureInvariant)

    <JsonPropertyName("entries")>
    Public Property p_entries As New Dictionary(Of String, SqlMarkerEntry)(StringComparer.Ordinal)

    Private Shared Function Load(k_root As String) As ApplicationSqlReplacements
        Try
            Dim k_path As String = Path.Combine(k_root, RelativePath)
            If Not File.Exists(k_path) Then Return New ApplicationSqlReplacements()
            Return If(JsonSerializer.Deserialize(Of ApplicationSqlReplacements)(File.ReadAllBytes(k_path)), New ApplicationSqlReplacements())
        Catch ex As Exception
            GlobalErrorLog.Write("ApplicationSqlReplacements.Load", ex)
            Return New ApplicationSqlReplacements()
        End Try
    End Function

    ''' <summary>One row for every distinct {{marker}} of <paramref name="k_sql"/>, in the order they appear. The verdict says
    ''' whether the statement filled with these values passed MariaDB's check when the file was made.</summary>
    Friend Shared Function ForTrial(k_root As String, k_entryId As String, k_sql As String) As (Rows As List(Of SqlMarkerInfo), Verified As Boolean)
        Dim k_entry As SqlMarkerEntry = Nothing
        Load(k_root).p_entries.TryGetValue(k_entryId, k_entry)
        Dim k_known As Dictionary(Of String, SqlMarkerInfo) = If(k_entry Is Nothing, New Dictionary(Of String, SqlMarkerInfo)(),
            k_entry.p_markers.GroupBy(Function(k_m) k_m.p_marker).ToDictionary(Function(k_g) k_g.Key, Function(k_g) k_g.First()))
        Dim k_rows As New List(Of SqlMarkerInfo)
        For Each k_marker As String In p_markerPattern.Matches(k_sql).Cast(Of Match)().Select(Function(k_m) k_m.Value).Distinct(StringComparer.Ordinal)
            Dim k_info As SqlMarkerInfo = Nothing
            If Not k_known.TryGetValue(k_marker, k_info) Then
                k_info = New SqlMarkerInfo With {.p_marker = k_marker, .p_value = k_marker,
                                                 .p_meaning = "Marcator care nu este în lista de înlocuiri; scrieți voi valoarea."}
            End If
            k_rows.Add(k_info)
        Next
        Return (k_rows, k_entry IsNot Nothing AndAlso k_entry.p_verified)
    End Function

End Class
