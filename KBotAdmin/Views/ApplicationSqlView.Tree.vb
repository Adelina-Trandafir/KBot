Option Strict On
Imports System.Globalization
Imports System.IO
Imports System.Text

''' <summary>
''' SLICE-ME23-17: the tree of the page. Under each application the files are grouped by the «_» in their names (primite, primite_ke, primite_ke_propuneri ->
''' primite / ke / propuneri), so a file can have its own SQL and other files under it. Under a file: its sub-files, then its functions, then the functions that
''' only hold parts of queries. Real queries (SELECT, UPDATE, INSERT, DELETE) are bold, parts of queries are italic and last.
''' </summary>
Partial Class ApplicationSqlView

    ''' <summary>One place where a catalog entry is shown: the application, the file, the function and the entry itself.</summary>
    Private Structure SqlRow
        Public App As String
        Public FilePath As String
        Public Method As String
        Public Entry As ApplicationSqlEntry
    End Structure

    ''' <summary>One level of the file grouping: a part of a file name, the file that ends here (if any) and the levels under it.</summary>
    Private NotInheritable Class SqlBranch
        Public Name As String
        Public FilePath As String
        Public Rows As List(Of SqlRow)
        Public ReadOnly Children As New Dictionary(Of String, SqlBranch)(StringComparer.OrdinalIgnoreCase)
    End Class

    ''' <summary>The rows of the tree that are files, with what each file holds.</summary>
    Private ReadOnly _fileNodes As New Dictionary(Of AdvancedTreeControl.TreeItem, SqlBranch)()
    Private _fileLines As Dictionary(Of (FilePath As String, Id As String), Integer)
    ''' <summary>The file whose SQL is in the editor; Nothing when a query or nothing is there.</summary>
    Private _shownFile As AdvancedTreeControl.TreeItem
    ''' <summary>SLICE-ME23-19: the tree shows only the locked queries (the option in the header of the tree). At the start: all of them.</summary>
    Private _onlyLocked As Boolean
    Private Const KeyOnlyLocked As String = "only-locked"
    Private Const KeyAllQueries As String = "all-queries"

    ''' <summary>A query as written in the source that reads or changes rows. Calls without their own SQL, transactions and parts of queries are not.</summary>
    Private Shared Function IsRealQuery(k_entry As ApplicationSqlEntry) As Boolean
        If k_entry.p_kind <> "statement" AndAlso k_entry.p_kind <> "report_template" Then Return False
        Select Case k_entry.p_operation
            Case "SELECT", "UPDATE", "INSERT", "DELETE", "WITH"
                Return True
            Case Else
                Return False
        End Select
    End Function

    ''' <summary>SLICE-ME23-21: the picture of a row (the same one open and closed, so a row with rows under it keeps it).</summary>
    Private Shared Sub SetNodeIcon(k_node As AdvancedTreeControl.TreeItem, k_name As String)
        k_node.LeftIconClosed = AdminIcons.Get(k_name)
        k_node.LeftIconOpen = k_node.LeftIconClosed
    End Sub

    ''' <summary>SLICE-ME23-18: why this query cannot be edited here (its result is read by position in the Python code), or Nothing.</summary>
    Private Function LockReason(k_entry As ApplicationSqlEntry) As String
        Return _locked.Reason(k_entry)
    End Function

    ''' <summary>A part of a query (a condition, a WHERE, an ORDER BY...), completed by the program before it runs.</summary>
    Private Shared Function IsPartial(k_entry As ApplicationSqlEntry) As Boolean
        Return k_entry.p_kind = "fragment"
    End Function

    Private Sub FillTree()
        p_tree.Clear()
        p_firstNodes.Clear()
        _nodeSources.Clear()
        _fileNodes.Clear()
        _shownFile = Nothing
        Dim k_lines As New Dictionary(Of (FilePath As String, Id As String), Integer)()
        _fileLines = k_lines
        Dim k_rows As New List(Of SqlRow)
        For Each k_entry As ApplicationSqlEntry In p_catalog.p_queries
            If _onlyLocked AndAlso LockReason(k_entry) Is Nothing Then Continue For
            k_rows.Add(New SqlRow With {.App = If(k_entry.p_application, "Servicii comune K-BOT"), .FilePath = k_entry.p_source.p_path,
                                        .Method = If(k_entry.p_function, "(modul)"), .Entry = k_entry})
            k_lines.TryAdd((k_entry.p_source.p_path, k_entry.p_id), k_entry.p_source.p_line)
            For Each k_use As ApplicationSqlUse In k_entry.p_uses
                If k_use.p_location Is Nothing OrElse String.IsNullOrWhiteSpace(k_use.p_location.p_path) Then Continue For
                k_rows.Add(New SqlRow With {.App = If(k_use.p_application, If(k_entry.p_application, "Servicii comune K-BOT")),
                                            .FilePath = k_use.p_location.p_path, .Method = If(k_use.p_function, "(modul)"), .Entry = k_entry})
                k_lines.TryAdd((k_use.p_location.p_path, k_entry.p_id), k_use.p_location.p_line)
            Next
        Next
        Dim k_key As Integer = 0
        For Each k_app In k_rows.Distinct().GroupBy(Function(k_row) k_row.App).OrderBy(Function(k_g) k_g.Key, AdminDataView.RomanianText)
            Dim k_appNode As AdvancedTreeControl.TreeItem = p_tree.AddItem("app:" & k_app.Key, k_app.Key)
            SetNodeIcon(k_appNode, "sql_group")
            AddBranches(k_appNode, GroupByName(k_app), k_lines, k_key)
        Next
    End Sub

    ''' <summary>The files of one application, one level for each part of their names between «_». __init__ and the like stay whole.</summary>
    Private Shared Function GroupByName(k_rows As IEnumerable(Of SqlRow)) As SqlBranch
        Dim k_root As New SqlBranch()
        Dim k_files = k_rows.GroupBy(Function(k_row) k_row.FilePath).ToList()
        Dim k_repeated As New HashSet(Of String)(k_files.GroupBy(Function(k_f) Path.GetFileNameWithoutExtension(k_f.Key), StringComparer.OrdinalIgnoreCase).
                                                        Where(Function(k_g) k_g.Count() > 1).Select(Function(k_g) k_g.Key), StringComparer.OrdinalIgnoreCase)
        For Each k_file In k_files
            Dim k_stem As String = Path.GetFileNameWithoutExtension(k_file.Key)
            Dim k_parts As String() = If(k_stem.StartsWith("_"c), New String() {k_stem}, k_stem.Split("_"c, StringSplitOptions.RemoveEmptyEntries))
            ' Two files with one name (routes.py in several folders) stay apart, told by their folder.
            If k_repeated.Contains(k_stem) Then k_parts(k_parts.Length - 1) &= " (" & Path.GetFileName(Path.GetDirectoryName(k_file.Key)) & ")"
            Dim k_branch As SqlBranch = k_root
            For Each k_part As String In k_parts
                Dim k_next As SqlBranch = Nothing
                If Not k_branch.Children.TryGetValue(k_part, k_next) Then
                    k_next = New SqlBranch With {.Name = k_part}
                    k_branch.Children.Add(k_part, k_next)
                End If
                k_branch = k_next
            Next
            ' Same name in the same folder (x.py and x.sql): the second one gets its whole file name.
            If k_branch.FilePath IsNot Nothing Then
                Dim k_extra As New SqlBranch With {.Name = Path.GetFileName(k_file.Key)}
                k_branch.Children.Add(k_extra.Name, k_extra)
                k_branch = k_extra
            End If
            k_branch.FilePath = k_file.Key
            k_branch.Rows = k_file.ToList()
        Next
        Return k_root
    End Function

    Private Sub AddBranches(k_parent As AdvancedTreeControl.TreeItem, k_branch As SqlBranch,
                            k_lines As Dictionary(Of (FilePath As String, Id As String), Integer), ByRef k_key As Integer)
        For Each k_item As SqlBranch In k_branch.Children.Values.OrderBy(Function(k_b) k_b.Name, AdminDataView.RomanianText)
            Dim k_shown As SqlBranch = k_item
            Dim k_caption As String = k_shown.Name
            ' A level with no file of its own and one thing under it is not a level: facturi / store stays «facturi_store».
            While k_shown.FilePath Is Nothing AndAlso k_shown.Children.Count = 1
                k_shown = k_shown.Children.Values.First()
                k_caption &= "_" & k_shown.Name
            End While
            k_key += 1
            Dim k_node As AdvancedTreeControl.TreeItem
            If k_shown.FilePath Is Nothing Then
                k_node = p_tree.AddItem("g:" & k_key, k_caption, k_parent)
                SetNodeIcon(k_node, "sql_group")
            Else
                k_node = p_tree.AddItem("f:" & k_key, k_caption, k_parent, pTag:=k_shown.FilePath)
                k_node.Tooltip = k_shown.FilePath
                ' A file with SQL of its own (the bold ones) is not only a group: locked when all its queries are locked, else editable.
                Dim k_own As List(Of ApplicationSqlEntry) = k_shown.Rows.Where(Function(k_row) IsRealQuery(k_row.Entry)).
                    Select(Function(k_row) k_row.Entry).ToList()
                ' No SQL of its own: only a group, or (SLICE-ME23-22) a file that holds nothing but parts of queries.
                SetNodeIcon(k_node, If(k_own.Count = 0, If(k_shown.Rows.All(Function(k_row) IsPartial(k_row.Entry)), "sql_part", "sql_group"), If(k_own.All(Function(k_e) LockReason(k_e) IsNot Nothing), "sql_locked", "sql_editable")))
                k_node.Bold = k_shown.Rows.Any(Function(k_row) IsRealQuery(k_row.Entry))
                _fileNodes(k_node) = k_shown
            End If
            AddBranches(k_node, k_shown, k_lines, k_key)
            If k_shown.FilePath IsNot Nothing Then AddFunctions(k_node, k_shown, k_lines, k_key)
        Next
    End Sub

    ''' <summary>The functions of one file and, under each, its queries; what holds only parts of queries comes last.</summary>
    Private Sub AddFunctions(k_fileNode As AdvancedTreeControl.TreeItem, k_branch As SqlBranch,
                             k_lines As Dictionary(Of (FilePath As String, Id As String), Integer), ByRef k_key As Integer)
        Dim k_sort As StringComparer = AdminDataView.RomanianText
        For Each k_method In k_branch.Rows.GroupBy(Function(k_row) k_row.Method).
                 OrderBy(Function(k_g) k_g.All(Function(k_row) IsPartial(k_row.Entry))).ThenBy(Function(k_g) k_g.Key, k_sort)
            k_key += 1
            Dim k_methodNode As AdvancedTreeControl.TreeItem = p_tree.AddItem("m:" & k_key, k_method.Key, k_fileNode)
            SetNodeIcon(k_methodNode, If(k_method.All(Function(k_row) IsPartial(k_row.Entry)), "sql_part", "sql_group"))
            k_methodNode.Italic = k_method.All(Function(k_row) IsPartial(k_row.Entry))
            For Each k_row As SqlRow In k_method.OrderBy(Function(k_r) IsPartial(k_r.Entry)).
                     ThenBy(Function(k_r) k_r.Entry.p_caption, k_sort).ThenBy(Function(k_r) k_r.Entry.p_source.p_line)
                Dim k_entry As ApplicationSqlEntry = k_row.Entry
                Dim k_node As AdvancedTreeControl.TreeItem = AddQuery("q:", k_entry, k_methodNode, k_key)
                p_firstNodes.TryAdd(k_entry.p_id, k_node)
                _nodeSources(k_node) = (k_branch.FilePath, k_lines((k_branch.FilePath, k_entry.p_id)))
                If k_entry.p_relatedIds.Count <= 1 Then Continue For
                For Each k_related As ApplicationSqlEntry In k_entry.p_relatedIds.Where(Function(k_id) p_entries.ContainsKey(k_id) AndAlso
                             (Not _onlyLocked OrElse LockReason(p_entries(k_id)) IsNot Nothing)).
                         Select(Function(k_id) p_entries(k_id)).OrderBy(Function(k_e) IsPartial(k_e)).
                         ThenBy(Function(k_e) k_e.p_caption, k_sort).ThenBy(Function(k_e) k_e.p_source.p_line)
                    Dim k_child As AdvancedTreeControl.TreeItem = AddQuery("d:", k_related, k_node, k_key)
                    _nodeSources(k_child) = (k_related.p_source.p_path, k_related.p_source.p_line)
                Next
            Next
        Next
    End Sub

    Private Function AddQuery(k_prefix As String, k_entry As ApplicationSqlEntry, k_parent As AdvancedTreeControl.TreeItem,
                              ByRef k_key As Integer) As AdvancedTreeControl.TreeItem
        k_key += 1
        Dim k_node As AdvancedTreeControl.TreeItem = p_tree.AddItem(k_prefix & k_key, k_entry.p_caption & " · " &
            k_entry.p_source.p_line.ToString(CultureInfo.InvariantCulture), k_parent, pTag:=k_entry.p_id)
        k_node.Tooltip = k_entry.p_source.p_path
        Dim k_lock As String = LockReason(k_entry)
        ' SLICE-ME23-21: a locked query, a query whose SQL can be edited, and any other row of the tree (only a group or a call without SQL of its own).
        If k_lock IsNot Nothing Then
            k_node.Tooltip &= vbCrLf & k_lock
            SetNodeIcon(k_node, "sql_locked")
        ElseIf IsPartial(k_entry) Then
            SetNodeIcon(k_node, "sql_part")   ' SLICE-ME23-22: only a part of a query, not real SQL
        ElseIf ApplicationSqlSourcePatch.CanApply(k_entry) Then
            SetNodeIcon(k_node, "sql_editable")
        Else
            SetNodeIcon(k_node, "sql_group")
        End If
        k_node.Bold = IsRealQuery(k_entry)
        k_node.Italic = IsPartial(k_entry)
        Return k_node
    End Function

    ''' <summary>SLICE-ME23-19: the button of the header of the tree: «Arată doar interogările blocate» / «Arată toate interogările».</summary>
    Private Sub TreeOptionsClicked(k_e As MouseEventArgs) Handles p_tree.HeaderRightIconClicked
        Try
            If p_loading OrElse p_executor.p_catalogBusy OrElse CustomPopup.ClosedJustNow Then Return
            Dim k_anchor As Rectangle = p_tree.HeaderRightIconRect
            If k_anchor.IsEmpty Then Return
            Dim k_items As New List(Of CustomPopupItem) From {
                New CustomPopupItem(KeyOnlyLocked, "Arată &doar interogările blocate") With {.Checked = _onlyLocked},
                New CustomPopupItem(KeyAllQueries, "Arată &toate interogările") With {.Checked = Not _onlyLocked}}
            Dim k_menu As New CustomPopup(k_items)
            AddHandler k_menu.ItemClicked, AddressOf TreeOptionChosen
            k_menu.ShowBelow(p_tree, k_anchor)
        Catch ex As Exception
            ' UI boundary.
            GlobalErrorLog.Write("ApplicationSqlView.TreeOptionsClicked", ex)
        End Try
    End Sub

    Private Sub TreeOptionChosen(k_sender As Object, k_e As CustomPopupItemEventArgs)
        Try
            Dim k_only As Boolean = String.Equals(k_e.Item.Key, KeyOnlyLocked, StringComparison.Ordinal)
            If k_only = _onlyLocked OrElse p_catalog Is Nothing Then Return
            _onlyLocked = k_only
            Dim k_keep As ApplicationSqlEntry = p_selected
            FillTree()
            Dim k_node As AdvancedTreeControl.TreeItem = Nothing
            If k_keep IsNot Nothing AndAlso p_firstNodes.TryGetValue(k_keep.p_id, k_node) Then
                p_tree.SelectAndReveal(k_node)
            Else
                SelectEntry(Nothing)
            End If
        Catch ex As Exception
            ' UI boundary.
            GlobalErrorLog.Write("ApplicationSqlView.TreeOptionChosen", ex)
        End Try
    End Sub

    ''' <summary>A click on a file: all its SQL in the editor, only to be read. One query is run or changed from its own row.</summary>
    Private Sub ShowFileSql(k_node As AdvancedTreeControl.TreeItem)
        Dim k_branch As SqlBranch = Nothing
        If k_node Is _shownFile OrElse Not _fileNodes.TryGetValue(k_node, k_branch) Then Return
        SelectEntry(Nothing)   ' no query is chosen: the source file, if open, closes too
        p_executor.EditCatalogSql(FileSql(k_branch), False)
        _shownFile = k_node
    End Sub

    ''' <summary>The SQL of one file, each query once, in the order of the source; the parts of queries at the end. Calls without their own SQL are left out.</summary>
    Private Function FileSql(k_branch As SqlBranch) As String
        Dim k_text As New StringBuilder()
        Dim k_count As Integer = 0
        For Each k_row As SqlRow In k_branch.Rows.GroupBy(Function(k_r) k_r.Entry.p_id).Select(Function(k_g) k_g.First()).
                 OrderBy(Function(k_r) IsPartial(k_r.Entry)).ThenBy(Function(k_r) _fileLines((k_branch.FilePath, k_r.Entry.p_id)))
            Dim k_sql As String = Nothing
            If Not p_drafts.TryGetValue(k_row.Entry.p_id, k_sql) Then k_sql = InitialSql(k_row.Entry)
            k_sql = k_sql.Trim()
            If k_sql.Length = 0 Then Continue For
            k_count += 1
            k_text.Append("-- ").Append(k_row.Method).Append(" · linia ").
                Append(_fileLines((k_branch.FilePath, k_row.Entry.p_id)).ToString(CultureInfo.InvariantCulture))
            If IsPartial(k_row.Entry) Then k_text.Append(" · parte de interogare")
            If LockReason(k_row.Entry) IsNot Nothing Then k_text.Append(" · blocată (citită după poziție)")
            k_text.Append(vbLf).Append(k_sql)
            If Not k_sql.EndsWith(";"c) Then k_text.Append(";"c)
            k_text.Append(vbLf).Append(vbLf)
        Next
        Dim k_head As String = "-- " & k_branch.FilePath & vbLf & If(k_count = 0, "-- Fișierul nu are SQL propriu.",
            "-- Doar de citit. Ca să rulați sau să schimbați o interogare, alegeți-o din arbore.") & vbLf & vbLf
        Return k_head & k_text.ToString()
    End Function

    ''' <summary>
    ''' A click on a file opens it, so that its own queries and the files under it show. It waits for the tree to finish the click: when the click was on
    ''' the arrow, the tree has opened or closed the row by itself and nothing more is done.
    ''' </summary>
    Private Sub OpenFileNode(k_node As AdvancedTreeControl.TreeItem)
        If k_node Is Nothing OrElse k_node.Children.Count = 0 OrElse Not k_node.Key.StartsWith("f:", StringComparison.Ordinal) Then Return
        Dim k_wasOpen As Boolean = k_node.Expanded
        BeginInvoke(Sub()
                        Try
                            If k_wasOpen OrElse k_node.Expanded Then Return
                            k_node.Expanded = True
                            p_tree.Invalidate()
                        Catch ex As Exception
                            ' UI boundary.
                            GlobalErrorLog.Write("ApplicationSqlView.OpenFileNode", ex)
                        End Try
                    End Sub)
    End Sub

End Class
