Option Strict On
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions

Friend NotInheritable Class ApplicationSqlSourcePatch
    Private Shared ReadOnly p_templateNames As New Regex("\{\{[^{}\r\n]+\}\}|(?<!\{)\{[A-Za-z_]\w*(?:[^{}\r\n]*)\}(?!\})", RegexOptions.CultureInvariant)
    Private Shared ReadOnly p_pythonTokens As New Regex(
        "(?<literal>(?i:[rub]{0,2})(?:'''(?:\\[\s\S]|(?!''')[\s\S])*'''|\x22{3}(?:\\[\s\S]|(?!\x22{3})[\s\S])*\x22{3}|'(?:\\[\s\S]|[^'\\\r\n])*'|\x22(?:\\[\s\S]|[^\x22\\\r\n])*\x22))|(?<comment>#[^\r\n]*)|[\s()+]+",
        RegexOptions.CultureInvariant)

    Private ReadOnly p_fullPath As String
    Friend ReadOnly p_bytes As Byte()
    Friend ReadOnly p_codec As Encoding
    Friend ReadOnly p_preparedHash As String
    Friend ReadOnly p_before As String
    Friend ReadOnly p_after As String
    Friend ReadOnly p_start As Integer
    Friend ReadOnly p_oldEnd As Integer
    Friend ReadOnly p_newEnd As Integer
    Friend ReadOnly p_line As Integer
    Friend ReadOnly p_lineDelta As Integer
    Friend ReadOnly p_resultHash As String
    Friend ReadOnly p_resultSpanHash As String

    Private Sub New(p_fullPath As String, p_originalBytes As Byte(), p_codec As Encoding,
                    p_start As Integer, p_oldEnd As Integer, p_before As String, p_after As String)
        Me.p_fullPath = p_fullPath
        Me.p_codec = p_codec
        Me.p_start = p_start
        Me.p_oldEnd = p_oldEnd
        Me.p_before = p_before
        Me.p_after = p_after
        p_preparedHash = Hash(p_originalBytes)
        Dim p_replacement As Byte() = p_codec.GetBytes(p_after)
        p_newEnd = p_start + p_replacement.Length
        p_bytes = New Byte(p_originalBytes.Length - (p_oldEnd - p_start) + p_replacement.Length - 1) {}
        Buffer.BlockCopy(p_originalBytes, 0, p_bytes, 0, p_start)
        Buffer.BlockCopy(p_replacement, 0, p_bytes, p_start, p_replacement.Length)
        Buffer.BlockCopy(p_originalBytes, p_oldEnd, p_bytes, p_newEnd, p_originalBytes.Length - p_oldEnd)
        p_line = LineCount(p_codec.GetString(p_originalBytes, 0, p_start)) + 1
        p_lineDelta = LineCount(p_after) - LineCount(p_before)
        p_resultHash = Hash(p_bytes)
        p_resultSpanHash = Hash(p_replacement)
    End Sub

    Friend Shared Function CanApply(p_entry As ApplicationSqlEntry) As Boolean
        Select Case p_entry.p_writeback?.p_mode
            Case "replace_sql_file_content", "replace_python_string_literal", "replace_python_expression_with_string_literal"
                Return p_entry.p_writeback.p_target = "source" AndAlso p_entry.p_sql.p_text IsNot Nothing
            Case "edit_python_expression_preserving_inputs"
                Return p_entry.p_writeback.p_target = "source" AndAlso TemplateMode(p_entry) IsNot Nothing
            Case Else
                Return False
        End Select
    End Function

    Friend Shared Function Prepare(p_root As String, p_file As ApplicationSqlFile, p_entry As ApplicationSqlEntry, p_sql As String) As ApplicationSqlSourcePatch
        If Not CanApply(p_entry) OrElse p_file Is Nothing Then Throw New InvalidOperationException("Această poziție nu are o înlocuire SQL directă în sursă.")
        If String.IsNullOrWhiteSpace(p_sql) Then Throw New ArgumentException("SQL-ul nu poate fi gol.", NameOf(p_sql))
        Dim p_source As ApplicationSqlSpan = p_entry.p_source
        Dim p_path As String = SourcePath(p_root, p_source.p_path)
        Dim p_codec As Encoding = Encoding.GetEncoding(p_file.p_encoding, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)
        Dim p_fileBytes As Byte() = File.ReadAllBytes(p_path)
        Dim p_expected As Byte() = p_codec.GetBytes(p_source.p_original)
        If p_expected.Length = 0 OrElse Not String.Equals(Hash(p_expected), p_source.p_spanHash, StringComparison.OrdinalIgnoreCase) Then
            Throw New InvalidDataException("Fragmentul original și amprenta din catalog nu coincid.")
        End If
        Dim p_start As Integer = p_source.p_start
        Dim p_wholeFile As Boolean = p_entry.p_writeback.p_mode = "replace_sql_file_content"
        If p_wholeFile <> Path.GetExtension(p_path).Equals(".sql", StringComparison.OrdinalIgnoreCase) OrElse
           (p_wholeFile AndAlso (p_start <> p_file.p_bomBytes OrElse p_source.p_end <> p_fileBytes.Length)) Then
            Throw New InvalidDataException("Tipul sau intervalul scrierii nu corespunde fișierului din catalog.")
        End If
        If Not String.Equals(Hash(p_fileBytes), p_source.p_fileHash, StringComparison.OrdinalIgnoreCase) Then
            Throw New IOException("Fișierul local s-a schimbat față de versiunea din catalog. Deschideți un catalog pentru versiunea curentă.")
        ElseIf p_source.p_end - p_start <> p_expected.Length OrElse Not MatchesAt(p_fileBytes, p_expected, p_start) Then
            Throw New InvalidDataException("Intervalul indicat de catalog nu corespunde fragmentului original.")
        End If

        Dim p_oldSql As String = Normalize(p_entry.p_editorText)
        Dim p_newSql As String = Normalize(p_sql)
        If String.Equals(p_oldSql, p_newSql, StringComparison.Ordinal) Then Throw New InvalidOperationException("SQL-ul din editor este identic cu cel din catalog.")
        Dim p_tokens As String() = TemplateTokens(p_entry)
        If Not MarkersOf(p_oldSql, p_tokens).SequenceEqual(MarkersOf(p_newSql, p_tokens), StringComparer.Ordinal) Then
            Throw New InvalidOperationException("Marcatorii de parametri sau de șablon s-au schimbat. Actualizați și legarea parametrilor în codul Python.")
        End If

        Dim p_eol As String = vbLf
        If p_source.p_original.Contains(vbCrLf) OrElse (Not p_source.p_original.Contains(vbLf) AndAlso p_file.p_lineEndings.Contains("CRLF")) Then
            p_eol = vbCrLf
        ElseIf p_file.p_lineEndings.SequenceEqual({"CR"}) Then
            p_eol = vbCr
        End If
        Dim p_after As String
        Select Case p_entry.p_writeback.p_mode
            Case "replace_sql_file_content"
                p_after = p_newSql.Replace(vbLf, p_eol)
                If Normalize(p_source.p_original).EndsWith(vbLf, StringComparison.Ordinal) AndAlso Not p_after.EndsWith(p_eol, StringComparison.Ordinal) Then p_after &= p_eol
            Case "edit_python_expression_preserving_inputs"
                Dim p_prefix As String = Normalize(p_codec.GetString(p_fileBytes, 0, p_start))
                Dim p_indent As String = Regex.Match(p_prefix.Substring(p_prefix.LastIndexOf(ControlChars.Lf) + 1), "^[ \t]*").Value
                Dim p_mode As String = TemplateMode(p_entry)
                p_after = If(p_mode = "concatenation", InterpolatedExpression(p_entry, p_newSql, p_eol, p_indent),
                             ReplaceFormatLiteral(p_entry, p_newSql, p_mode))
            Case Else
                p_after = PythonLiteral(p_newSql, p_source.p_original)
        End Select
        Return New ApplicationSqlSourcePatch(p_path, p_fileBytes, p_codec, p_start, p_start + p_expected.Length, p_source.p_original, p_after)
    End Function

    Friend Sub CheckCurrent(p_root As String, p_relative As String)
        If Not String.Equals(SourcePath(p_root, p_relative), p_fullPath, StringComparison.OrdinalIgnoreCase) Then
            Throw New IOException("Calea locală s-a schimbat după previzualizare.")
        End If
        If Not String.Equals(Hash(File.ReadAllBytes(p_fullPath)), p_preparedHash, StringComparison.OrdinalIgnoreCase) Then
            Throw New IOException("Fișierul s-a schimbat după previzualizare. Deschideți din nou diferența.")
        End If
    End Sub

    Friend Sub Apply(p_root As String, p_relative As String)
        CheckCurrent(p_root, p_relative)
        Dim p_temp As String = Path.Combine(Path.GetDirectoryName(p_fullPath), ".kbot-sql-" & Guid.NewGuid().ToString("N") & ".tmp")
        Try
            Using p_stream As New FileStream(p_temp, FileMode.CreateNew, FileAccess.Write, FileShare.None)
                p_stream.Write(p_bytes, 0, p_bytes.Length)
                p_stream.Flush(True)
            End Using
            If Not String.Equals(Hash(File.ReadAllBytes(p_fullPath)), p_preparedHash, StringComparison.OrdinalIgnoreCase) Then
                Throw New IOException("Fișierul s-a schimbat înaintea înlocuirii locale.")
            End If
            File.Replace(p_temp, p_fullPath, Nothing)
        Finally
            If File.Exists(p_temp) Then File.Delete(p_temp)
        End Try
    End Sub

    Private Shared Function SourcePath(p_root As String, p_relative As String) As String
        If Not DeploymentRegistry.SafePath(p_relative) OrElse Not p_relative.StartsWith("PYTHON/", StringComparison.OrdinalIgnoreCase) OrElse
           p_relative.Contains(":"c) OrElse Not {".py", ".sql"}.Contains(Path.GetExtension(p_relative), StringComparer.OrdinalIgnoreCase) Then
            Throw New IOException("Catalogul trebuie să indice un fișier Python sau SQL din dosarul PYTHON al proiectului.")
        End If
        Return LocalPath(p_root, p_relative)
    End Function

    Friend Shared Function LocalPath(p_root As String, p_relative As String) As String
        Dim p_current As String = Path.GetFullPath(p_root)
        For Each p_part As String In p_relative.Split("/"c)
            If p_part.EndsWith(".", StringComparison.Ordinal) OrElse p_part.EndsWith(" ", StringComparison.Ordinal) OrElse
               p_part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 Then Throw New IOException("Calea sursei conține o componentă invalidă: " & p_relative)
            p_current = Path.Combine(p_current, p_part)
            If (File.GetAttributes(p_current) And FileAttributes.ReparsePoint) <> 0 Then Throw New IOException("Calea sursei trece printr-o legătură: " & p_relative)
        Next
        Return p_current
    End Function

    Private Shared Function MatchesAt(p_bytes As Byte(), p_expected As Byte(), p_index As Integer) As Boolean
        If p_index < 0 OrElse p_index > p_bytes.Length - p_expected.Length Then Return False
        For p_offset As Integer = 0 To p_expected.Length - 1
            If p_bytes(p_index + p_offset) <> p_expected(p_offset) Then Return False
        Next
        Return True
    End Function

    Friend Shared Function Hash(p_bytes As Byte()) As String
        Return Convert.ToHexString(SHA256.HashData(p_bytes)).ToLowerInvariant()
    End Function

    Friend Shared Function Normalize(p_text As String) As String
        Return If(p_text, String.Empty).Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)
    End Function

    Private Shared Function LineCount(p_text As String) As Integer
        Return Normalize(p_text).Count(Function(p_character) p_character = ControlChars.Lf)
    End Function

    Friend Shared Function TemplateTokens(p_entry As ApplicationSqlEntry) As String()
        Return p_entry.p_sql.p_parts.Where(Function(p_part) p_part.p_kind <> "literal").
            Select(Function(p_part) p_part.p_marker).Distinct(StringComparer.Ordinal).ToArray()
    End Function

    Friend Shared Function TemplateHoles(p_sql As String, p_tokens As String()) As List(Of Match)
        If p_tokens.Length = 0 Then Return p_templateNames.Matches(p_sql).Cast(Of Match)().ToList()
        Dim p_pattern As String = String.Join("|", p_tokens.OrderByDescending(Function(p_token) p_token.Length).
            Select(Function(p_token) Regex.Escape(p_token))) & "|" & p_templateNames.ToString()
        Return Regex.Matches(p_sql, p_pattern, RegexOptions.CultureInvariant).Cast(Of Match)().ToList()
    End Function

    Friend Shared Function SqlMarkers(p_sql As String, p_holes As IEnumerable(Of Match)) As List(Of Match)
        Dim p_masked As Char() = p_sql.ToCharArray()
        For Each p_hole As Match In p_holes
            Array.Fill(p_masked, " "c, p_hole.Index, p_hole.Length)
        Next
        Return SqlSplitter.ParameterMatches(New String(p_masked))
    End Function

    Private Shared Function MarkersOf(p_sql As String, p_tokens As String()) As IEnumerable(Of String)
        Dim p_holes As List(Of Match) = TemplateHoles(p_sql, p_tokens)
        Return SqlMarkers(p_sql, p_holes).Concat(p_holes).OrderBy(Function(p_match) p_match.Index).Select(Function(p_match) p_match.Value)
    End Function

    Private Shared Function PythonLiteral(p_text As String, p_original As String) As String
        Dim p_literals As New List(Of Match)
        Dim p_index As Integer
        For Each p_token As Match In p_pythonTokens.Matches(p_original)
            If p_token.Index <> p_index Then Throw New InvalidOperationException("Expresia Python conține alte operații decât șiruri literale. Modificați definiția în sursă.")
            If p_token.Groups("literal").Success Then
                If Regex.IsMatch(p_token.Value, "^(?i:[ru]?b)") Then Throw New InvalidOperationException("Șirul Python este binar. Modificați definiția în sursă.")
                p_literals.Add(p_token)
            End If
            p_index = p_token.Index + p_token.Length
        Next
        If p_index <> p_original.Length OrElse p_literals.Count = 0 Then Throw New InvalidOperationException("Expresia Python nu poate fi înlocuită ca șir literal.")

        ' Keep the source's concatenation, comments, and whitespace between adjacent string tokens.
        Dim p_result As New StringBuilder()
        Dim p_sourceStart As Integer = 0
        Dim p_textStart As Integer = 0
        For p_position As Integer = 0 To p_literals.Count - 1
            Dim p_literal As Match = p_literals(p_position)
            Dim p_remaining As Integer = p_text.Length - p_textStart
            Dim p_length As Integer = If(p_position = p_literals.Count - 1, p_remaining, Math.Min(p_remaining, Math.Max(0, p_literal.Length - 2)))
            If p_length > 0 AndAlso p_length < p_remaining AndAlso Char.IsHighSurrogate(p_text(p_textStart + p_length - 1)) Then p_length -= 1
            p_result.Append(p_original, p_sourceStart, p_literal.Index - p_sourceStart)
            p_result.Append(QuotePython(p_text.Substring(p_textStart, p_length)))
            p_textStart += p_length
            p_sourceStart = p_literal.Index + p_literal.Length
        Next
        Return p_result.Append(p_original, p_sourceStart, p_original.Length - p_sourceStart).ToString()
    End Function

    Private Shared Function QuotePython(p_text As String) As String
        Dim p_result As New StringBuilder()
        p_result.Append(""""c)
        For Each p_character As Char In p_text
            Select Case p_character
                Case """"c, "\"c
                    p_result.Append("\"c).Append(p_character)
                Case ControlChars.Lf
                    p_result.Append("\n")
                Case ControlChars.Cr
                    p_result.Append("\r")
                Case ControlChars.Tab
                    p_result.Append("\t")
                Case Else
                    If Char.IsControl(p_character) Then
                        p_result.Append("\u").Append(AscW(p_character).ToString("x4", Globalization.CultureInfo.InvariantCulture))
                    Else
                        p_result.Append(p_character)
                    End If
            End Select
        Next
        Return p_result.Append(""""c).ToString()
    End Function

    Private Shared Function TemplateMode(p_entry As ApplicationSqlEntry) As String
        If p_entry.p_sql.p_parts Is Nothing OrElse String.IsNullOrEmpty(p_entry.p_source.p_original) Then Return Nothing
        Dim p_parts As List(Of ApplicationSqlPart) = p_entry.p_sql.p_parts.Where(Function(p_part) p_part.p_kind <> "literal").ToList()
        If p_parts.Count = 0 Then Return Nothing
        If p_parts.All(Function(p_part) (p_part.p_kind = "formatted_python_expression" OrElse
                 p_part.p_kind = "python_expression" OrElse p_part.p_kind = "conditional_expression") AndAlso
                 Not String.IsNullOrEmpty(p_part.p_expression) AndAlso
                 Normalize(p_entry.p_source.p_original).Contains(Normalize(p_part.p_expression), StringComparison.Ordinal)) Then Return "concatenation"
        If p_parts.All(Function(p_part) p_part.p_kind = "string_format" AndAlso p_part.p_field IsNot Nothing) Then Return "string_format"
        If p_parts.All(Function(p_part) p_part.p_kind = "percent_format" AndAlso Not String.IsNullOrEmpty(p_part.p_percentFormat)) Then Return "percent_format"
        Return Nothing
    End Function

    Private Shared Function InterpolatedExpression(p_entry As ApplicationSqlEntry, p_sql As String, p_eol As String, p_indent As String) As String
        If p_pythonTokens.Matches(p_entry.p_source.p_original).Cast(Of Match)().Any(Function(p_token) p_token.Groups("comment").Success) Then
            Throw New InvalidOperationException("Șablonul Python conține comentarii care trebuie păstrate prin editare în sursă.")
        End If
        Dim p_result As New List(Of String)
        Dim p_scan As Integer = 0
        For Each p_part As ApplicationSqlPart In p_entry.p_sql.p_parts.Where(Function(p_item) p_item.p_kind <> "literal")
            Dim p_at As Integer = p_sql.IndexOf(p_part.p_marker, p_scan, StringComparison.Ordinal)
            If p_at < 0 Then Throw New InvalidOperationException("Lipsește expresia Python " & p_part.p_marker & ".")
            If p_at > p_scan Then p_result.Add(QuotePython(p_sql.Substring(p_scan, p_at - p_scan)))
            p_scan = p_at + p_part.p_marker.Length
            If p_part.p_kind <> "formatted_python_expression" Then
                p_result.Add("(" & Normalize(p_part.p_expression).Replace(vbLf, p_eol) & ")")
                Continue For
            End If
            Dim p_code As String = "(" & p_part.p_expression & ")" &
                If(String.IsNullOrEmpty(p_part.p_conversion), String.Empty, "!" & p_part.p_conversion) &
                If(p_part.p_formatSpec Is Nothing, String.Empty, ":" & p_part.p_formatSpec)
            Dim p_quote As String = If(p_code.Contains("'''"), New String(""""c, 3), "'''")
            If p_code.Contains(p_quote) OrElse p_code.Contains("{{") Then Throw New InvalidOperationException("Expresia formatată trebuie adaptată în sursă.")
            p_result.Add("f" & p_quote & "{" & p_code & "}" & p_quote)
        Next
        If p_scan < p_sql.Length Then p_result.Add(QuotePython(p_sql.Substring(p_scan)))
        Dim p_continuation As String = p_eol & p_indent & "    "
        Return "(" & p_continuation & String.Join(" +" & p_continuation, p_result) & p_eol & p_indent & ")"
    End Function

    Private Shared Function ReplaceFormatLiteral(p_entry As ApplicationSqlEntry, p_sql As String, p_mode As String) As String
        Dim p_original As String = p_entry.p_source.p_original
        Dim p_prefixEnd As Integer
        For Each p_token As Match In p_pythonTokens.Matches(p_original)
            If p_token.Index <> p_prefixEnd Then Exit For
            p_prefixEnd = p_token.Index + p_token.Length
        Next
        Dim p_suffix As String = p_original.Substring(p_prefixEnd)
        Dim p_prefix As String = p_original.Substring(0, p_prefixEnd)
        Dim p_parts As List(Of ApplicationSqlPart) = p_entry.p_sql.p_parts.Where(Function(p_part) p_part.p_kind <> "literal").ToList()
        Dim p_braces As Boolean = p_mode = "string_format"
        Dim p_fields As String = If(p_braces, "(?<!\{)\{[^{}\r\n]*\}(?!\})", "(?:%%)|(?<marker>%(?:\([^)]+\))?[#0 +\-]*(?:\d+|\*)?(?:\.(?:\d+|\*))?[hlL]?[diouxXeEfFgGcrsa])")
        Dim p_number As Integer = Regex.Matches(p_prefix, p_fields).Cast(Of Match)().
            Count(Function(p_match) p_braces OrElse p_match.Groups("marker").Success)
        If p_prefixEnd = 0 OrElse Not p_suffix.StartsWith(If(p_braces, ".format(", "%"), StringComparison.Ordinal) OrElse p_number <> p_parts.Count Then
            Throw New InvalidOperationException("Șablonul de formatare combină mai multe expresii Python. Modificați definiția în sursă.")
        End If

        Dim p_result As New StringBuilder()
        Dim p_cursor As Integer
        For Each p_part As ApplicationSqlPart In p_parts
            Dim p_at As Integer = p_sql.IndexOf(p_part.p_marker, p_cursor, StringComparison.Ordinal)
            If p_at < 0 Then Throw New InvalidOperationException("Lipsește expresia Python " & p_part.p_marker & ".")
            p_result.Append(EscapeFormatting(p_sql.Substring(p_cursor, p_at - p_cursor), p_braces))
            If p_braces Then
                p_result.Append("{" & p_part.p_field &
                    If(String.IsNullOrEmpty(p_part.p_conversion), String.Empty, "!" & p_part.p_conversion) &
                    If(p_part.p_formatSpec Is Nothing, String.Empty, ":" & p_part.p_formatSpec) & "}")
            Else
                p_result.Append(p_part.p_percentFormat)
            End If
            p_cursor = p_at + p_part.p_marker.Length
        Next
        p_result.Append(EscapeFormatting(p_sql.Substring(p_cursor), p_braces))
        Return PythonLiteral(p_result.ToString(), p_prefix) & p_suffix
    End Function

    Private Shared Function EscapeFormatting(p_text As String, p_braces As Boolean) As String
        If p_braces Then Return p_text.Replace("{", "{{").Replace("}", "}}")
        Return p_text.Replace("%", "%%")
    End Function
End Class
