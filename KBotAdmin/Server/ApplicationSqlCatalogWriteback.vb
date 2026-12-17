Option Strict On
Imports System.IO
Imports System.Text
Imports System.Text.Encodings.Web
Imports System.Text.Json
Imports System.Text.Json.Nodes
Imports System.Text.Json.Serialization.Metadata
Imports System.Text.RegularExpressions
Imports System.Threading

' SLICE-SQ01-06. Patch the full JSON document so metadata outside the reader's DTOs survives.
Friend NotInheritable Class ApplicationSqlCatalogWriteback
    Private Shared ReadOnly p_indented As New JsonSerializerOptions With {
        .WriteIndented = True, .Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, .TypeInfoResolver = New DefaultJsonTypeInfoResolver()}
    Private Shared ReadOnly p_compact As New JsonSerializerOptions With {
        .Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, .TypeInfoResolver = New DefaultJsonTypeInfoResolver()}
    Private ReadOnly p_patch As ApplicationSqlSourcePatch
    Private ReadOnly p_entry As ApplicationSqlEntry
    Private ReadOnly p_file As ApplicationSqlFile
    Private ReadOnly p_sql As String

    Private Sub New(p_patch As ApplicationSqlSourcePatch, p_entry As ApplicationSqlEntry, p_file As ApplicationSqlFile, p_sql As String)
        Me.p_patch = p_patch
        Me.p_entry = p_entry
        Me.p_file = p_file
        Me.p_sql = ApplicationSqlSourcePatch.Normalize(p_sql)
    End Sub

    Friend Shared Function Apply(p_root As String, p_catalogPath As String, p_catalogHash As String, p_patch As ApplicationSqlSourcePatch,
                                 p_entry As ApplicationSqlEntry, p_file As ApplicationSqlFile, p_sql As String) As (Catalog As ApplicationSqlCatalog, Hash As String)
        Dim p_canonical As String = ApplicationSqlSourcePatch.LocalPath(p_root, ApplicationSqlCatalog.p_defaultPath)
        If Not Path.GetFullPath(p_catalogPath).Equals(p_canonical, StringComparison.OrdinalIgnoreCase) Then
            Throw New IOException("Deschideți catalogul proiectului pentru a aplica SQL-ul: " & ApplicationSqlCatalog.p_defaultPath)
        End If
        Dim p_mutexKey As String = ApplicationSqlSourcePatch.Hash(Encoding.UTF8.GetBytes(p_canonical.ToUpperInvariant()))
        Using p_mutex As New Mutex(False, "KBOT.ApplicationSql." & p_mutexKey)
            Dim p_locked As Boolean
            Try
                Try
                    p_locked = p_mutex.WaitOne(0)
                Catch p_abandoned As AbandonedMutexException
                    p_locked = True
                End Try
                If Not p_locked Then Throw New IOException("Catalogul SQL este salvat deja de altă fereastră KBOTADMIN.")
                Dim p_original As Byte() = File.ReadAllBytes(p_canonical)
                If ApplicationSqlSourcePatch.Hash(p_original) <> p_catalogHash Then
                    Throw New IOException("Catalogul SQL s-a schimbat pe disc. Redeschideți catalogul înainte de aplicare.")
                End If
                Dim p_document As JsonObject = JsonNode.Parse(ApplicationSqlCatalog.ReadText(p_original)).AsObject()
                Dim p_update As New ApplicationSqlCatalogWriteback(p_patch, p_entry, p_file, p_sql)
                p_update.UpdateDocument(p_document)
                Dim p_nextBytes As Byte() = EncodeCatalog(p_document)
                Dim p_next As ApplicationSqlCatalog = ApplicationSqlCatalog.Read(p_nextBytes)
                Dim p_nextHash As String = ApplicationSqlSourcePatch.Hash(p_nextBytes)
                SavePair(p_root, p_canonical, p_catalogHash, p_nextBytes, p_nextHash, p_patch, p_file.p_path)
                Return (p_next, p_nextHash)
            Finally
                If p_locked Then p_mutex.ReleaseMutex()
            End Try
        End Using
    End Function

    Private Shared Sub SavePair(p_root As String, p_path As String, p_oldHash As String, p_bytes As Byte(), p_newHash As String,
                                p_patch As ApplicationSqlSourcePatch, p_sourcePath As String)
        Dim p_temp As String = Path.Combine(Path.GetDirectoryName(p_path), ".kbot-sql-" & Guid.NewGuid().ToString("N") & ".tmp")
        Dim p_backup As String = p_temp & ".bak"
        Dim p_keepBackup As Boolean = False
        Try
            Using p_stream As New FileStream(p_temp, FileMode.CreateNew, FileAccess.Write, FileShare.None)
                p_stream.Write(p_bytes, 0, p_bytes.Length)
                p_stream.Flush(True)
            End Using
            If ApplicationSqlSourcePatch.Hash(File.ReadAllBytes(p_path)) <> p_oldHash Then
                Throw New IOException("Catalogul SQL s-a schimbat în timpul pregătirii. Redeschideți catalogul.")
            End If
            p_patch.CheckCurrent(p_root, p_sourcePath)
            ' Catalog first: if the process stops here, publication sees the new expected source hash.
            Try
                File.Replace(p_temp, p_path, p_backup)
            Catch p_writeError As IOException
                p_keepBackup = File.Exists(p_backup)
                If p_keepBackup Then Throw New IOException("Înlocuirea catalogului a eșuat. Copia anterioară se află în " & p_backup & ".", p_writeError)
                Throw
            End Try
            Try
                p_patch.Apply(p_root, p_sourcePath)
            Catch p_writeError As Exception
                Try
                    If ApplicationSqlSourcePatch.Hash(File.ReadAllBytes(p_path)) <> p_newHash Then
                        Throw New IOException("Catalogul a fost schimbat de alt proces.")
                    End If
                    File.Replace(p_backup, p_path, Nothing)
                Catch p_restoreError As Exception
                    p_keepBackup = True
                    Throw New IOException("Aplicarea a eșuat, iar catalogul anterior trebuie recuperat din " & p_backup & ".",
                                          New AggregateException(p_writeError, p_restoreError))
                End Try
                Throw
            End Try
        Finally
            Cleanup(p_temp)
            If Not p_keepBackup Then Cleanup(p_backup)
        End Try
    End Sub

    Private Shared Sub Cleanup(p_path As String)
        Try
            File.Delete(p_path)
        Catch p_problem As IOException
            GlobalErrorLog.Write("ApplicationSqlCatalogWriteback.Cleanup", p_problem)
        Catch p_problem As UnauthorizedAccessException
            GlobalErrorLog.Write("ApplicationSqlCatalogWriteback.Cleanup", p_problem)
        End Try
    End Sub

    Private Sub UpdateDocument(p_document As JsonObject)
        Dim p_fileNode As JsonObject = p_document("files").AsArray().Select(Function(p_node) p_node.AsObject()).
            Single(Function(p_node) IsCurrentFile(p_node))
        p_fileNode("sha256") = JsonValue.Create(p_patch.p_resultHash)
        Dim p_lines As New JsonArray()
        Dim p_sourceText As String = SourceText(p_file.p_bomBytes, p_patch.p_bytes.Length)
        For Each p_eol As String In Regex.Matches(p_sourceText, "\r\n|\r|\n").Cast(Of Match)().Select(Function(p_match) p_match.Value).Distinct()
            p_lines.Add(If(p_eol = vbCrLf, "CRLF", If(p_eol = vbCr, "CR", "LF")))
        Next
        p_fileNode("line_endings") = p_lines

        Dim p_queries As JsonArray = p_document("queries").AsArray()
        For Each p_query As JsonObject In p_queries.Select(Function(p_node) p_node.AsObject())
            UpdateQuery(p_query)
        Next
        Dim p_selectors As JsonObject = TryCast(p_document("parameter_selectors"), JsonObject)
        If p_selectors IsNot Nothing Then
            Dim p_definitions As JsonObject = p_selectors("definitions").AsObject()
            For Each p_definition As KeyValuePair(Of String, JsonNode) In p_definitions
                For Each p_evidence As JsonObject In Objects(p_definition.Value("evidence"))
                    MoveReference(p_evidence)
                Next
            Next
            UpdateSelectorCounts(p_queries, TryCast(p_selectors("counts"), JsonObject))
        End If

        Dim p_files As JsonArray = TryCast(p_document("writeback_files"), JsonArray)
        If p_files Is Nothing Then
            p_files = New JsonArray()
            p_document("writeback_files") = p_files
        End If
        If Not p_files.Any(Function(p_node) p_file.p_path.Equals(p_node.GetValue(Of String)(), StringComparison.OrdinalIgnoreCase)) Then
            p_files.Add(p_file.p_path)
        End If
    End Sub

    Private Sub UpdateQuery(p_query As JsonObject)
        Dim p_source As JsonObject = p_query("source").AsObject()
        Dim p_editSql As Boolean = String.Equals(Text(p_query, "id"), p_entry.p_id, StringComparison.Ordinal)
        If IsCurrentFile(p_source) Then
            Dim p_start As Integer = Number(p_source, "start_byte")
            Dim p_end As Integer = Number(p_source, "end_byte_exclusive")
            If Not String.Equals(Text(p_source, "source_sha256"), p_patch.p_preparedHash, StringComparison.OrdinalIgnoreCase) Then
                Throw New IOException("Catalogul conține poziții din altă versiune a fișierului " & p_file.p_path & ".")
            End If
            If Not p_editSql AndAlso p_start < p_patch.p_oldEnd AndAlso p_end > p_patch.p_start Then
                Dim p_text As JsonObject = p_query("sql").AsObject()
                p_editSql = p_start = p_patch.p_start AndAlso p_end = p_patch.p_oldEnd AndAlso
                    String.Equals(If(Text(p_text, "text"), Text(p_text, "template")), p_entry.p_editorText, StringComparison.Ordinal)
                If Not p_editSql AndAlso Text(p_text, "availability") <> "runtime" AndAlso
                   Not CanRemapUnchanged(p_source, p_start, p_end) Then
                    Throw New IOException("Modificarea se suprapune cu altă definiție SQL (" & Text(p_query, "id") &
                                          "). Actualizați împreună definițiile în sursă și în catalog.")
                End If
            End If
            MoveRange(p_source)
            p_start = Number(p_source, "start_byte")
            p_end = Number(p_source, "end_byte_exclusive")
            p_source("original") = JsonValue.Create(SourceText(p_start, p_end))
            p_source("span_sha256") = JsonValue.Create(ApplicationSqlSourcePatch.Hash(p_patch.p_bytes.Skip(p_start).Take(p_end - p_start).ToArray()))
            p_source("source_sha256") = JsonValue.Create(p_patch.p_resultHash)
        End If
        If p_editSql Then
            Dim p_metadata As ApplicationSqlEntry = If(Text(p_query, "id") = p_entry.p_id, p_entry, p_query.Deserialize(Of ApplicationSqlEntry)())
            ApplicationSqlCatalogSqlEdit.Update(p_query, p_metadata, p_sql)
        End If
        For Each p_use As JsonObject In Objects(p_query("uses"))
            MoveRange(TryCast(p_use("location"), JsonObject))
            Dim p_argument As JsonObject = TryCast(p_use("sql_argument"), JsonObject)
            Dim p_argChanged As Boolean = IsCurrentFile(p_argument) AndAlso
                Number(p_argument, "start_byte") < p_patch.p_oldEnd AndAlso Number(p_argument, "end_byte_exclusive") > p_patch.p_start
            MoveRange(p_argument)
            If p_argChanged AndAlso p_use.ContainsKey("sql_expression") Then
                p_use("sql_expression") = JsonValue.Create(SourceText(Number(p_argument, "start_byte"), Number(p_argument, "end_byte_exclusive")))
            End If
        Next
        Dim p_parameters As JsonObject = TryCast(p_query("parameters"), JsonObject)
        If p_parameters Is Nothing Then Return
        For Each p_context As JsonObject In Objects(p_parameters("context_supplied"))
            MoveReference(TryCast(p_context("source"), JsonObject))
        Next
    End Sub

    Private Function CanRemapUnchanged(p_location As JsonObject, p_start As Integer, p_end As Integer) As Boolean
        If p_start < p_patch.p_start OrElse p_end > p_patch.p_oldEnd OrElse
           (p_start = p_patch.p_start AndAlso p_end = p_patch.p_oldEnd) Then Return False
        Return UniqueReplacementOffset(Text(p_location, "original")) >= 0
    End Function

    Private Function UniqueReplacementOffset(p_original As String) As Integer
        If String.IsNullOrEmpty(p_original) Then Return -1
        Dim p_at As Integer = p_patch.p_after.IndexOf(p_original, StringComparison.Ordinal)
        If p_at < 0 OrElse p_patch.p_after.IndexOf(p_original, p_at + 1, StringComparison.Ordinal) >= 0 Then Return -1
        Return p_patch.p_start + p_patch.p_codec.GetByteCount(p_patch.p_after.Substring(0, p_at))
    End Function

    Private Sub MoveRange(p_location As JsonObject)
        If Not IsCurrentFile(p_location) Then Return
        Dim p_start As Integer = Number(p_location, "start_byte")
        Dim p_end As Integer = Number(p_location, "end_byte_exclusive")
        If p_start < p_file.p_bomBytes OrElse p_end < p_start OrElse p_end > p_patch.p_bytes.Length + p_patch.p_oldEnd - p_patch.p_newEnd Then
            Throw New InvalidDataException("Interval invalid în catalogul SQL pentru " & p_file.p_path & ".")
        End If
        If p_end <= p_patch.p_start Then Return
        If p_start >= p_patch.p_start AndAlso p_end <= p_patch.p_oldEnd AndAlso Not (p_start = p_patch.p_start AndAlso p_end = p_patch.p_oldEnd) Then
            Dim p_oldBytes As Byte() = p_patch.p_codec.GetBytes(p_patch.p_before)
            Dim p_at As Integer = UniqueReplacementOffset(p_patch.p_codec.GetString(p_oldBytes, p_start - p_patch.p_start, p_end - p_start))
            If p_at < 0 Then Throw New IOException("O poziție din interiorul expresiei SQL trebuie actualizată direct în catalog.")
            p_end = p_at + p_end - p_start
            p_start = p_at
        Else
            If (p_start > p_patch.p_start AndAlso p_start < p_patch.p_oldEnd) OrElse
               (p_end > p_patch.p_start AndAlso p_end < p_patch.p_oldEnd) Then
                Throw New IOException("Un interval din catalog traversează limita expresiei SQL. Actualizați poziția în catalog.")
            End If
            p_start = ShiftOffset(p_start, False)
            p_end = ShiftOffset(p_end, True)
        End If
        Dim p_first As (Line As Integer, Column As Integer) = Position(p_start)
        Dim p_last As (Line As Integer, Column As Integer) = Position(p_end)
        p_location("start_byte") = JsonValue.Create(p_start)
        p_location("end_byte_exclusive") = JsonValue.Create(p_end)
        p_location("start_line") = JsonValue.Create(p_first.Line)
        p_location("end_line") = JsonValue.Create(p_last.Line)
        p_location("start_column") = JsonValue.Create(p_first.Column)
        p_location("end_column_exclusive") = JsonValue.Create(p_last.Column)
    End Sub

    Private Function ShiftOffset(p_offset As Integer, p_end As Boolean) As Integer
        If p_offset <= p_patch.p_start Then Return p_offset
        If p_offset >= p_patch.p_oldEnd Then Return p_offset + p_patch.p_newEnd - p_patch.p_oldEnd
        Return If(p_end, p_patch.p_newEnd, p_patch.p_start)
    End Function

    Private Sub MoveReference(p_reference As JsonObject)
        If Not IsCurrentFile(p_reference) OrElse p_reference("line") Is Nothing Then Return
        Dim p_line As Integer = Number(p_reference, "line")
        Dim p_last As Integer = p_patch.p_line + ApplicationSqlSourcePatch.Normalize(p_patch.p_before).Count(Function(p_char) p_char = ControlChars.Lf)
        If p_line > p_last Then p_reference("line") = JsonValue.Create(p_line + p_patch.p_lineDelta)
    End Sub

    Private Function IsCurrentFile(p_location As JsonObject) As Boolean
        Return p_location IsNot Nothing AndAlso p_file.p_path.Equals(Text(p_location, "path"), StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function SourceText(p_start As Integer, p_end As Integer) As String
        Return p_patch.p_codec.GetString(p_patch.p_bytes, p_start, p_end - p_start)
    End Function

    Private Function Position(p_offset As Integer) As (Line As Integer, Column As Integer)
        Dim p_text As String = ApplicationSqlSourcePatch.Normalize(SourceText(p_file.p_bomBytes, p_offset))
        Dim p_lineStart As Integer = p_text.LastIndexOf(ControlChars.Lf) + 1
        Return (1 + p_text.Count(Function(p_char) p_char = ControlChars.Lf), 1 + CodePoints(p_text, p_lineStart, p_text.Length))
    End Function

    Friend Shared Function CodePoints(p_text As String, p_start As Integer, p_end As Integer) As Integer
        Dim p_count As Integer
        For p_index As Integer = p_start To p_end - 1
            If Not Char.IsLowSurrogate(p_text(p_index)) Then p_count += 1
        Next
        Return p_count
    End Function

    Private Shared Sub UpdateSelectorCounts(p_queries As JsonArray, p_counts As JsonObject)
        If p_counts Is Nothing Then Return
        Dim p_inputs As Integer
        Dim p_context As Integer
        Dim p_matchedQueries As Integer
        For Each p_query As JsonObject In p_queries.Select(Function(p_node) p_node.AsObject())
            Dim p_parameters As JsonObject = TryCast(p_query("parameters"), JsonObject)
            If p_parameters Is Nothing Then Continue For
            Dim p_inputCount As Integer = Objects(p_parameters("inputs")).Count(Function(p_node) p_node("selector") IsNot Nothing)
            Dim p_contextCount As Integer = Objects(p_parameters("context_supplied")).Count(Function(p_node) p_node("selector") IsNot Nothing)
            p_inputs += p_inputCount
            p_context += p_contextCount
            If p_inputCount + p_contextCount > 0 Then p_matchedQueries += 1
        Next
        p_counts("query_inputs") = JsonValue.Create(p_inputs)
        p_counts("context_inputs") = JsonValue.Create(p_context)
        p_counts("queries") = JsonValue.Create(p_matchedQueries)
    End Sub

    Private Shared Function EncodeCatalog(p_document As JsonObject) As Byte()
        Dim p_queries As JsonArray = p_document("queries").AsArray()
        p_document.Remove("queries")
        Dim p_header As String = p_document.ToJsonString(p_indented).TrimEnd()
        Dim p_buffer As New StringBuilder(p_header.Substring(0, p_header.LastIndexOf(ControlChars.Lf)))
        p_buffer.Append("," & vbLf & "  ""queries"": [" & vbLf)
        For p_index As Integer = 0 To p_queries.Count - 1
            If p_index > 0 Then p_buffer.Append("," & vbLf)
            p_buffer.Append("    ").Append(p_queries(p_index).ToJsonString(p_compact))
        Next
        p_buffer.Append(vbLf & "  ]" & vbLf & "}" & vbLf)
        Return Encoding.UTF8.GetBytes(p_buffer.ToString())
    End Function

    Friend Shared Function Objects(p_node As JsonNode) As IEnumerable(Of JsonObject)
        Dim p_array As JsonArray = TryCast(p_node, JsonArray)
        Return If(p_array?.OfType(Of JsonObject)(), Enumerable.Empty(Of JsonObject)())
    End Function

    Friend Shared Function Text(p_node As JsonObject, p_key As String) As String
        Return If(p_node(p_key)?.GetValue(Of String)(), Nothing)
    End Function

    Friend Shared Function Number(p_node As JsonObject, p_key As String) As Integer
        If p_node(p_key) Is Nothing Then Throw New InvalidDataException("Poziție incompletă în catalog: " & p_key)
        Return p_node(p_key).GetValue(Of Integer)()
    End Function
End Class
