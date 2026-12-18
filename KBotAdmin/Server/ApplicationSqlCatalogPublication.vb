Option Strict On
Imports System.IO
Imports System.Text.Json
Imports System.Text.RegularExpressions

' SLICE-SQ01-06. Check the exact file snapshots sealed in the deployment plan.
Friend Module ApplicationSqlCatalogPublication
    Friend Function HashScanPaths(p_repository As String) As HashSet(Of String)
        Dim p_paths As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {ApplicationSqlCatalog.p_defaultPath}
        Dim p_catalogPath As String = Path.Combine(p_repository, ApplicationSqlCatalog.p_defaultPath)
        If Not File.Exists(p_catalogPath) Then Return p_paths
        Try
            Using p_catalog As JsonDocument = JsonDocument.Parse(ApplicationSqlCatalog.ReadText(File.ReadAllBytes(p_catalogPath)))
                Dim p_files As JsonElement
                If p_catalog.RootElement.ValueKind = JsonValueKind.Object AndAlso
                   p_catalog.RootElement.TryGetProperty("writeback_files", p_files) AndAlso p_files.ValueKind = JsonValueKind.Array Then
                    For Each p_file As JsonElement In p_files.EnumerateArray()
                        If p_file.ValueKind = JsonValueKind.String Then p_paths.Add(p_file.GetString())
                    Next
                End If
            End Using
        Catch p_problem As Exception When TypeOf p_problem Is IOException OrElse TypeOf p_problem Is JsonException OrElse
                                           TypeOf p_problem Is System.Text.DecoderFallbackException OrElse
                                           TypeOf p_problem Is UnauthorizedAccessException
            GlobalErrorLog.Write("ApplicationSqlCatalogPublication.HashScanPaths", p_problem)
        End Try
        Return p_paths
    End Function

    Friend Sub CheckBatch(p_repository As String, p_publishRoot As String, p_plan As DeploymentPlan)
        Dim p_catalogPath As String = Path.GetFullPath(Path.Combine(p_repository, ApplicationSqlCatalog.p_defaultPath))
        Dim p_items As Dictionary(Of String, DeploymentItem) = p_plan.Items.ToDictionary(
            Function(p_item) Path.GetRelativePath(p_repository, p_item.PushFile.LocalFullPath).Replace("\"c, "/"c),
            StringComparer.OrdinalIgnoreCase)
        Dim p_catalogItem As DeploymentItem = Nothing
        p_items.TryGetValue(ApplicationSqlCatalog.p_defaultPath, p_catalogItem)
        If p_catalogItem Is Nothing AndAlso
           (Not File.Exists(p_catalogPath) OrElse Not p_items.Keys.Any(AddressOf IsPythonSource)) Then Return

        Dim p_catalog As ApplicationSqlCatalog = If(p_catalogItem Is Nothing, ApplicationSqlCatalog.Load(p_catalogPath),
                                                   ApplicationSqlCatalog.Read(p_catalogItem.Bytes))
        Dim p_managed As New HashSet(Of String)(If(p_catalog.p_writebackFiles, New List(Of String)), StringComparer.OrdinalIgnoreCase)
        If p_catalogItem Is Nothing Then
            Dim p_withoutCatalog As String() = p_items.Keys.Where(Function(p_path) p_managed.Contains(p_path)).ToArray()
            If p_withoutCatalog.Length > 0 Then
                Throw New IOException("Bifați catalogul SQL în același lot cu " & String.Join(", ", p_withoutCatalog) &
                                      "." & vbCrLf & ApplicationSqlCatalog.p_defaultPath)
            End If
            Return
        End If

        Dim p_catalogFiles As Dictionary(Of String, ApplicationSqlFile) = p_catalog.p_files.ToDictionary(
            Function(p_file) p_file.p_path, StringComparer.OrdinalIgnoreCase)
        Dim p_unregistered As New List(Of String)
        Dim p_sources As ILookup(Of String, ApplicationSqlEntry) = p_catalog.p_queries.ToLookup(
            Function(p_entry) p_entry.p_source.p_path, StringComparer.OrdinalIgnoreCase)
        For Each p_path As String In p_managed.Concat(p_items.Keys.Where(Function(p_key) p_catalogFiles.ContainsKey(p_key))).
                               Distinct(StringComparer.OrdinalIgnoreCase)
            Dim p_catalogFile As ApplicationSqlFile = Nothing
            If Not DeploymentRegistry.SafePath(p_path) OrElse Not IsPythonSource(p_path) OrElse
               p_path.Contains(":"c) OrElse Not p_path.StartsWith("PYTHON/", StringComparison.OrdinalIgnoreCase) OrElse
               Not p_catalogFiles.TryGetValue(p_path, p_catalogFile) OrElse
               Not Regex.IsMatch(If(p_catalogFile.p_hash, String.Empty), "^[a-fA-F0-9]{64}$", RegexOptions.CultureInvariant) OrElse
               p_sources(p_path).Any(Function(p_entry) Not SameHash(p_catalogFile.p_hash, p_entry.p_source.p_fileHash)) Then
                Throw New IOException("Catalogul SQL are amprente lipsă sau neconcordante pentru " & p_path & ".")
            End If
            Dim p_sourceItem As DeploymentItem = Nothing
            If p_items.TryGetValue(p_path, p_sourceItem) Then
                If Not SameHash(p_sourceItem.Hash, p_catalogFile.p_hash) Then
                    p_unregistered.Add(p_path)
                End If
            Else
                ' Previously published pairs do not have to be sent again. The server verifies the installed bytes.
                Dim p_relative As String = Path.GetRelativePath(p_publishRoot, Path.Combine(p_repository, p_path)).Replace("\"c, "/"c)
                If Not DeploymentRegistry.SafePath(p_relative) Then
                    Throw New IOException("Sursa din catalog este în afara rădăcinii de publicare: " & p_path & ".")
                End If
                p_plan.p_sqlSourceDependencies.Add(p_relative, p_catalogFile.p_hash.ToLowerInvariant())
            End If
        Next
        ' SLICE-ME01-62: all the files whose hash differs from the catalog, listed once.
        If p_unregistered.Count > 0 Then
            Throw New IOException("Fișierele următoare nu sunt înregistrate complet:" & vbCrLf & String.Join(vbCrLf, p_unregistered))
        End If
    End Sub

    Private Function IsPythonSource(p_path As String) As Boolean
        Dim p_extension As String = Path.GetExtension(p_path)
        Return p_extension.Equals(".py", StringComparison.OrdinalIgnoreCase) OrElse p_extension.Equals(".sql", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function SameHash(p_left As String, p_right As String) As Boolean
        Return String.Equals(p_left, p_right, StringComparison.OrdinalIgnoreCase)
    End Function
End Module
