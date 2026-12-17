Option Strict On
Imports System.Globalization
Imports System.IO
Imports System.Text.RegularExpressions

Public Class ApplicationSqlView
    Implements IAdminView

    Private Const p_title As String = "SQL aplicații"
    Private Shared ReadOnly p_trialMarker As New Regex("\{\{[^{}\r\n]+\}\}|(?<!\{)\{[A-Za-z_]\w*\}(?!\})", RegexOptions.CultureInvariant)
    Private p_context As AdminContext
    Private p_root As String = String.Empty
    Private p_catalogPath As String = String.Empty
    Private p_catalogHash As String = String.Empty
    Private p_catalog As ApplicationSqlCatalog
    Private p_selected As ApplicationSqlEntry
    Private p_loading As Boolean
    Private p_initialized As Boolean
    Private p_entries As New Dictionary(Of String, ApplicationSqlEntry)(StringComparer.Ordinal)
    Private p_files As New Dictionary(Of String, ApplicationSqlFile)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly p_drafts As New Dictionary(Of String, String)(StringComparer.Ordinal)
    Private ReadOnly p_lastValues As New Dictionary(Of String, Dictionary(Of String, String))(StringComparer.Ordinal)
    Private ReadOnly p_firstNodes As New Dictionary(Of String, AdvancedTreeControl.TreeItem)(StringComparer.Ordinal)
    ''' <summary>SLICE-ME23-14: for every row of an entry, the file and the line its double click opens.</summary>
    Private ReadOnly _nodeSources As New Dictionary(Of AdvancedTreeControl.TreeItem, (FilePath As String, Line As Integer))()
    Private _showingFile As Boolean

    ''' <summary>SLICE-ME23-13: one of the «Can...» values changed; the window updates the ribbon buttons of the page.</summary>
    Friend Event CommandStateChanged()

    Private _canOpenCatalog As Boolean
    Private _canShowDefinition As Boolean
    Private _canShowDiff As Boolean

    Friend ReadOnly Property CanOpenCatalog As Boolean
        Get
            Return _canOpenCatalog
        End Get
    End Property

    Friend ReadOnly Property CanShowDefinition As Boolean
        Get
            Return _canShowDefinition
        End Get
    End Property

    Friend ReadOnly Property CanShowDiff As Boolean
        Get
            Return _canShowDiff
        End Get
    End Property

    Friend ReadOnly Property CanRunNow As Boolean
        Get
            Return Not _showingFile AndAlso p_executor.CanRunNow
        End Get
    End Property

    ''' <summary>SLICE-ME23-14: a source file is on screen in place of the SQL and its answers.</summary>
    Friend ReadOnly Property IsFileOpen As Boolean
        Get
            Return _showingFile
        End Get
    End Property

    ''' <summary>The ribbon button «Închide fișierul»: back to the SQL and its answers.</summary>
    Friend Sub CloseFileCommand()
        If Not _showingFile Then Return
        _showingFile = False
        p_executor.Visible = True
        viewFile.Visible = False
        UpdateButtons()
    End Sub

    ''' <summary>The ribbon button «Rulează».</summary>
    Friend Sub RunCommand()
        p_executor.RunCommand()
    End Sub

    ''' <summary>The ribbon button «Verifică SQL».</summary>
    Friend Sub CheckCommand()
        p_executor.CheckCommand()
    End Sub

    Public Sub New()
        InitializeComponent()
        p_executor.UseApplicationCatalog(AddressOf PrepareExecution)
    End Sub

    Public Sub Attach(p_adminContext As AdminContext) Implements IAdminView.Attach
        p_context = p_adminContext
        p_executor.Attach(p_adminContext)
    End Sub

    Public Async Function ActivatedAsync() As Task Implements IAdminView.ActivatedAsync
        Await p_executor.ActivatedAsync()
        If p_initialized Then Return
        p_initialized = True
        Try
            p_root = FindRepository(String.Empty)
            Dim p_default As String = Path.Combine(p_root, ApplicationSqlCatalog.p_defaultPath)
            If File.Exists(p_default) Then
                Await OpenCatalogAsync(p_default)
                Return
            End If
        Catch p_problem As IOException
            p_context.Say(p_problem.Message)
        Catch p_problem As ApplicationException
            p_context.Say(p_problem.Message)
        End Try
    End Function

    Public Sub SelectionChanged() Implements IAdminView.SelectionChanged
        p_executor.SelectionChanged()
    End Sub

    Private Function FindRepository(p_path As String) As String
        Dim p_local As String = p_context.Client.Settings.EffectiveLocalRoot()
        If Not String.IsNullOrWhiteSpace(p_local) Then Return DeploymentRegistry.RepositoryRoot(p_local)
        If p_path.Length > 0 Then Return DeploymentRegistry.RepositoryRoot(Path.GetDirectoryName(p_path))
        Throw New IOException("Alegeți catalogul din copia locală a proiectului KBOT.")
    End Function

    ''' <summary>The ribbon button «Deschide JSON…».</summary>
    Friend Async Sub OpenCatalogCommand()
        Try
            If p_loading OrElse p_executor.p_catalogBusy Then Return
            Using p_dialog As New OpenFileDialog With {
                .Title = "Deschide catalogul SQL al aplicațiilor",
                .Filter = "Catalog JSON (*.json)|*.json",
                .CheckFileExists = True,
                .FileName = If(p_catalogPath.Length = 0, Path.GetFileName(ApplicationSqlCatalog.p_defaultPath), p_catalogPath)
            }
                If p_root.Length > 0 Then p_dialog.InitialDirectory = Path.GetDirectoryName(Path.Combine(p_root, ApplicationSqlCatalog.p_defaultPath))
                If p_dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                If p_drafts.Count > 0 AndAlso Not UiRun.Confirm("Deschiderea catalogului renunță la editările din memorie. Continuați?", p_title) Then Return
                Await OpenCatalogAsync(p_dialog.FileName)
            End Using
        Catch p_problem As Exception
            GlobalErrorLog.Write("ApplicationSqlView.OpenCatalogCommand", p_problem)
            KBotMessage.Show(p_problem.Message, p_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Async Function OpenCatalogAsync(p_path As String) As Task
        p_loading = True
        p_executor.LockCatalogEditor(True)
        UpdateButtons()
        Try
            Await UiRun.Guard("ApplicationSqlView.OpenCatalog", p_context,
                Async Function()
                    Dim p_repo As String = FindRepository(p_path)
                    Dim p_bytes As Byte() = Await Task.Run(Function() File.ReadAllBytes(p_path))
                    Dim p_next As ApplicationSqlCatalog = Await Task.Run(Function() ApplicationSqlCatalog.Read(p_bytes))
                    SetCatalog(p_next, ApplicationSqlSourcePatch.Hash(p_bytes))
                    p_root = p_repo
                    p_catalogPath = Path.GetFullPath(p_path)
                    p_drafts.Clear()
                    p_lastValues.Clear()
                    SelectEntry(Nothing)
                    FillTree()
                    p_context.Say(p_entries.Count.ToString("N0", CultureInfo.GetCultureInfo("ro-RO")) & " poziții din catalogul SQL.")
                End Function)
        Finally
            p_loading = False
            p_executor.LockCatalogEditor(False)
            UpdateButtons()
        End Try
    End Function

    Private Sub SetCatalog(p_next As ApplicationSqlCatalog, p_hash As String)
        p_entries = p_next.p_queries.ToDictionary(Function(p_entry) p_entry.p_id, StringComparer.Ordinal)
        p_files = p_next.p_files.ToDictionary(Function(p_file) p_file.p_path, StringComparer.OrdinalIgnoreCase)
        p_catalog = p_next
        p_catalogHash = p_hash
    End Sub

    Private Sub FillTree()
        p_tree.Clear()
        p_firstNodes.Clear()
        _nodeSources.Clear()
        Dim k_lines As New Dictionary(Of (FilePath As String, Id As String), Integer)()
        Dim p_items As New List(Of (App As String, File As String, Method As String, Entry As ApplicationSqlEntry))
        For Each p_entry As ApplicationSqlEntry In p_catalog.p_queries
            p_items.Add((If(p_entry.p_application, "Servicii comune K-BOT"), p_entry.p_source.p_path, If(p_entry.p_function, "(modul)"), p_entry))
            k_lines.TryAdd((p_entry.p_source.p_path, p_entry.p_id), p_entry.p_source.p_line)
            For Each p_use As ApplicationSqlUse In p_entry.p_uses
                If p_use.p_location Is Nothing OrElse String.IsNullOrWhiteSpace(p_use.p_location.p_path) Then Continue For
                p_items.Add((If(p_use.p_application, If(p_entry.p_application, "Servicii comune K-BOT")),
                             p_use.p_location.p_path, If(p_use.p_function, "(modul)"), p_entry))
                k_lines.TryAdd((p_use.p_location.p_path, p_entry.p_id), p_use.p_location.p_line)
            Next
        Next
        Dim p_sort As StringComparer = AdminDataView.RomanianText
        Dim p_key As Integer = 0
        For Each p_appGroup In p_items.Distinct().GroupBy(Function(p_item) p_item.App).OrderBy(Function(p_group) p_group.Key, p_sort)
            Dim p_appNode As AdvancedTreeControl.TreeItem = p_tree.AddItem("app:" & p_appGroup.Key, p_appGroup.Key)
            For Each p_fileGroup In p_appGroup.GroupBy(Function(p_item) p_item.File).
                     OrderBy(Function(p_group) Path.GetFileName(p_group.Key), p_sort).ThenBy(Function(p_group) p_group.Key, p_sort)
                p_key += 1
                Dim p_fileNode As AdvancedTreeControl.TreeItem = p_tree.AddItem("f:" & p_key, Path.GetFileName(p_fileGroup.Key), p_appNode, pTag:=p_fileGroup.Key)
                p_fileNode.Tooltip = p_fileGroup.Key
                For Each p_methodGroup In p_fileGroup.GroupBy(Function(p_item) p_item.Method).OrderBy(Function(p_group) p_group.Key, p_sort)
                    p_key += 1
                    Dim p_methodNode As AdvancedTreeControl.TreeItem = p_tree.AddItem("m:" & p_key, p_methodGroup.Key, p_fileNode)
                    For Each p_item In p_methodGroup.OrderBy(Function(p_row) p_row.Entry.p_caption, p_sort).ThenBy(Function(p_row) p_row.Entry.p_source.p_line)
                        p_key += 1
                        Dim p_entry As ApplicationSqlEntry = p_item.Entry
                        Dim p_node As AdvancedTreeControl.TreeItem = p_tree.AddItem("q:" & p_key, p_entry.p_caption & " · " &
                            p_entry.p_source.p_line.ToString(CultureInfo.InvariantCulture), p_methodNode, pTag:=p_entry.p_id)
                        p_node.Tooltip = p_entry.p_source.p_path
                        p_firstNodes.TryAdd(p_entry.p_id, p_node)
                        _nodeSources(p_node) = (p_fileGroup.Key, k_lines((p_fileGroup.Key, p_entry.p_id)))
                        If p_entry.p_relatedIds.Count <= 1 Then Continue For
                        For Each p_related As ApplicationSqlEntry In p_entry.p_relatedIds.Where(Function(p_id) p_entries.ContainsKey(p_id)).
                                 Select(Function(p_id) p_entries(p_id)).OrderBy(Function(p_row) p_row.p_caption, p_sort).ThenBy(Function(p_row) p_row.p_source.p_line)
                            p_key += 1
                            Dim k_child As AdvancedTreeControl.TreeItem = p_tree.AddItem("d:" & p_key, p_related.p_caption & " · " &
                                p_related.p_source.p_line.ToString(CultureInfo.InvariantCulture), p_node, pTag:=p_related.p_id)
                            k_child.Tooltip = p_related.p_source.p_path
                            _nodeSources(k_child) = (p_related.p_source.p_path, p_related.p_source.p_line)
                        Next
                    Next
                Next
            Next
        Next
    End Sub

    Private Sub TreeClicked(p_node As AdvancedTreeControl.TreeItem, p_event As MouseEventArgs) Handles p_tree.NodeMouseUp
        If p_event.Button = MouseButtons.Left Then TakeNode(p_node)
    End Sub

    Private Sub TreeKeyUp(p_sender As Object, p_event As KeyEventArgs) Handles p_tree.KeyUp
        TakeNode(p_tree.SelectedNode)
    End Sub

    Private Sub TakeNode(p_node As AdvancedTreeControl.TreeItem)
        If p_loading OrElse p_executor.p_catalogBusy OrElse p_node Is Nothing Then Return
        Dim p_id As String = TryCast(p_node.Tag, String)
        Dim p_entry As ApplicationSqlEntry = Nothing
        If p_id IsNot Nothing AndAlso p_entries.TryGetValue(p_id, p_entry) AndAlso p_entry IsNot p_selected Then SelectEntry(p_entry)
    End Sub

    ''' <summary>SLICE-ME23-14: a double click on a leaf opens its file at its line, in place of the SQL and its answers.</summary>
    Private Async Sub TreeDoubleClicked(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles p_tree.NodeDoubleClicked
        Try
            Dim k_source As (FilePath As String, Line As Integer) = Nothing
            If e.Button <> MouseButtons.Left OrElse p_loading OrElse p_executor.p_catalogBusy OrElse k_node Is Nothing OrElse
               k_node.Children.Count > 0 OrElse Not _nodeSources.TryGetValue(k_node, k_source) Then Return
            Dim k_path As String = ApplicationSqlSourcePatch.LocalPath(p_root, k_source.FilePath)
            _showingFile = True
            viewFile.Visible = True
            p_executor.Visible = False
            UpdateButtons()
            Await viewFile.OpenAsync(k_path, k_source.Line)
        Catch ex As Exception
            ' UI boundary (async void).
            GlobalErrorLog.Write("ApplicationSqlView.TreeDoubleClicked", ex)
            CloseFileCommand()
            KBotMessage.Show("Fișierul nu se poate deschide: " & ex.Message, p_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub SelectEntry(p_entry As ApplicationSqlEntry)
        CloseFileCommand()   ' another entry: its SQL is what must be seen
        p_selected = Nothing
        Dim p_text As String = String.Empty
        If p_entry IsNot Nothing AndAlso Not p_drafts.TryGetValue(p_entry.p_id, p_text) Then
            p_text = InitialSql(p_entry)
        End If
        p_executor.EditCatalogSql(p_text, p_entry IsNot Nothing)
        p_selected = p_entry
        UpdateButtons()
    End Sub

    Private Shared Function InitialSql(p_entry As ApplicationSqlEntry) As String
        If p_entry.p_kind <> "procedure" Then Return p_entry.p_editorText
        Dim p_arguments As Integer = p_entry.p_uses.Select(Function(p_use) If(p_use.p_binding?.p_items?.Count, 0)).DefaultIfEmpty().Max()
        Return "CALL " & p_entry.p_editorText & "(" & String.Join(", ", Enumerable.Repeat("%s", p_arguments)) & ")"
    End Function

    Private Sub ExecutorTextChanged() Handles p_executor.CatalogSqlChanged
        If p_selected Is Nothing Then Return
        Dim p_original As String = InitialSql(p_selected)
        Dim p_latest As String = p_executor.p_catalogText
        If String.Equals(ApplicationSqlSourcePatch.Normalize(p_latest), ApplicationSqlSourcePatch.Normalize(p_original), StringComparison.Ordinal) Then
            p_drafts.Remove(p_selected.p_id)
        Else
            p_drafts(p_selected.p_id) = p_latest
        End If
        UpdateButtons()
    End Sub

    Private Sub ExecutorBusyChanged(p_busy As Boolean) Handles p_executor.CatalogBusyChanged
        UpdateButtons()
    End Sub

    Private Sub UpdateButtons()
        Dim p_available As Boolean = Not p_loading AndAlso Not p_executor.p_catalogBusy
        _canOpenCatalog = p_available
        p_tree.Enabled = p_available
        _canShowDefinition = p_available AndAlso p_selected IsNot Nothing AndAlso p_selected.p_relatedIds.Count = 1 AndAlso
            p_firstNodes.ContainsKey(p_selected.p_relatedIds(0))
        _canShowDiff = p_available AndAlso IsProjectCatalog() AndAlso p_selected IsNot Nothing AndAlso p_drafts.ContainsKey(p_selected.p_id) AndAlso
            ApplicationSqlSourcePatch.CanApply(p_selected)
        RaiseEvent CommandStateChanged()
    End Sub

    Private Function IsProjectCatalog() As Boolean
        Return p_catalogPath.Length > 0 AndAlso String.Equals(p_catalogPath,
            Path.GetFullPath(Path.Combine(p_root, ApplicationSqlCatalog.p_defaultPath)), StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>The ribbon button «Definiție».</summary>
    Friend Sub ShowDefinitionCommand()
        If Not CanShowDefinition OrElse p_selected Is Nothing OrElse p_selected.p_relatedIds.Count <> 1 Then Return
        Dim p_node As AdvancedTreeControl.TreeItem = Nothing
        If p_firstNodes.TryGetValue(p_selected.p_relatedIds(0), p_node) Then
            p_tree.SelectAndReveal(p_node)
            TakeNode(p_node)
        End If
    End Sub

    Private Function PrepareExecution(p_text As String, p_databases As IReadOnlyList(Of String)) As String
        Dim p_entry As ApplicationSqlEntry = p_selected
        If p_entry Is Nothing OrElse p_loading Then Return Nothing
        Try
            If p_entry.p_sql.p_availability = "template" OrElse p_entry.p_kind = "procedure" OrElse
               p_entry.p_kind = "fragment" OrElse p_entry.p_sql.p_availability = "runtime" Then
                Dim p_trial As String = p_text
                If String.Equals(ApplicationSqlSourcePatch.Normalize(p_trial), ApplicationSqlSourcePatch.Normalize(p_entry.p_editorText), StringComparison.Ordinal) Then
                    Dim p_variant As ApplicationSqlVariant = p_entry.p_uses.Select(Function(p_use) p_use.p_transformation?.p_variant).
                        FirstOrDefault(Function(p_candidate) p_candidate IsNot Nothing AndAlso p_candidate.p_complete)
                    If p_variant IsNot Nothing Then p_trial = p_variant.p_text
                End If
                Dim p_hint As String = "Completați fragmentele sau contextul cerut de interogare. Această copie se folosește doar la rularea de probă."
                Do
                    Dim k_found = ApplicationSqlReplacements.ForTrial(p_root, p_entry.p_id, p_trial)
                    Dim k_note As String = If(k_found.Rows.Count = 0, String.Empty, If(k_found.Verified,
                        " Interogarea completată așa a fost verificată pe baza de probă.", " Completarea de mai jos nu a fost verificată: citiți-o înainte."))
                    p_text = ApplicationSqlReviewForm.TrialSql(Me, p_trial, p_hint & k_note, k_found.Rows)
                    If p_text Is Nothing Then Return Nothing
                    Dim p_missing As Match = p_trialMarker.Match(p_text)
                    If Not p_missing.Success AndAlso Not p_entry.p_sql.p_parts.Any(Function(p_part) p_part.p_kind <> "literal" AndAlso
                        p_text.Contains(p_part.p_marker, StringComparison.Ordinal)) Then Exit Do
                    p_trial = p_text
                    p_hint = If(p_missing.Success, "Completați marcatorul " & p_missing.Value & ".", "Completați expresiile Python rămase în copia de probă.")
                Loop
            End If
            Dim p_parameters As IReadOnlyList(Of QueryParamDef) = ApplicationSqlSelectorFields.Build(
                ApplicationSqlBinding.ParametersOf(p_text, p_entry), p_catalog.p_selectors)
            If p_parameters.Count = 0 Then Return p_text
            Dim p_database As String = p_databases.Single()
            Dim p_memoryKey As String = p_entry.p_id & ChrW(0) & p_database
            Dim p_previous As Dictionary(Of String, String) = Nothing
            p_lastValues.TryGetValue(p_memoryKey, p_previous)
            Dim p_query As New QueryDef(p_entry.p_id, p_entry.p_caption, p_entry.p_source.p_path, p_parameters, p_text)
            Using p_form As New QueryParamsForm(p_query, p_database, p_previous, "Baza aleasă: " & p_database)
                If p_parameters.Any(Function(p_param) p_param.p_selector IsNot Nothing) Then
                    p_form.UseCatalogSelectors(p_context.Client, p_database, p_previous)
                End If
                p_form.UseColumnTypes(p_context.Client, p_database)
                If p_form.ShowDialog(Me) <> DialogResult.OK Then Return Nothing
                p_lastValues(p_memoryKey) = p_form.TypedTexts()
                Return ApplicationSqlBinding.Bind(p_text, p_form.Values)
            End Using
        Catch p_problem As Exception
            GlobalErrorLog.Write("ApplicationSqlView.PrepareExecution", p_problem)
            KBotMessage.Show(p_problem.Message, p_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End Try
    End Function

    ''' <summary>The ribbon button «Vezi diferența».</summary>
    Friend Async Sub ShowDiffCommand()
        Dim p_entry As ApplicationSqlEntry = p_selected
        If p_entry Is Nothing OrElse p_loading OrElse p_executor.p_catalogBusy Then Return
        Dim p_text As String = p_executor.p_catalogText
        Dim p_file As ApplicationSqlFile = Nothing
        p_files.TryGetValue(p_entry.p_source.p_path, p_file)
        p_loading = True
        p_executor.LockCatalogEditor(True)
        UpdateButtons()
        Try
            Await UiRun.Guard("ApplicationSqlView.ApplyLocalSql", p_context,
                Async Function()
                    Dim p_patch As ApplicationSqlSourcePatch = Await Task.Run(Function() ApplicationSqlSourcePatch.Prepare(p_root, p_file, p_entry, p_text))
                    If Not ApplicationSqlReviewForm.ConfirmPatch(Me, p_entry, p_patch) Then Return
                    Dim p_result As (Catalog As ApplicationSqlCatalog, Hash As String) = Await Task.Run(
                        Function() ApplicationSqlCatalogWriteback.Apply(p_root, p_catalogPath, p_catalogHash, p_patch, p_entry, p_file, p_text))
                    SetCatalog(p_result.Catalog, p_result.Hash)
                    p_drafts.Remove(p_entry.p_id)
                    FillTree()
                    Dim p_node As AdvancedTreeControl.TreeItem = Nothing
                    If p_firstNodes.TryGetValue(p_entry.p_id, p_node) Then p_tree.SelectAndReveal(p_node)
                    SelectEntry(p_entries(p_entry.p_id))
                    p_context.Say("Aplicat local în sursă și catalog. Bifați ambele fișiere în același lot de publicare.")
                End Function)
        Finally
            p_loading = False
            p_executor.LockCatalogEditor(False)
            UpdateButtons()
        End Try
    End Sub

End Class
