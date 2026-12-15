Option Strict On
Imports System.Globalization
Imports System.IO
Imports System.Text.RegularExpressions

''' <summary>
''' SLICE-ME23-01, the tree on the right of the text: the tables of AVACONT_SURSA with their columns, read from the dump on the owner's disk
''' (<c>MariaDB_Schema\AVACONT_SURSA.sql</c>, the same file «Schema bazelor» reads; the server is not asked). Several rows can be chosen with Ctrl and Shift and
''' dragged over the text: columns land qualified as <c>Tabel.col1, Tabel.col2</c>, a table as its name. The structure of a unit database may be behind SURSA's (the schema sync brings it up).
''' </summary>
Partial Public Class MultiQueryView

    Private Const TableTagPrefix As String = "t|"
    Private Const ColumnTagPrefix As String = "c|"
    Private Const GroupTagPrefix As String = "g|"
    Private Const SourceLabel As String = "SURSA"
    Private Const SourceFile As String = "AVACONT_SURSA.sql"

    Private Shared ReadOnly PlainName As New Regex("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled Or RegexOptions.CultureInvariant)

    ''' <summary>When the dump on disk was last written, as of the tree on screen; not read again until it changes.</summary>
    Private _sourceStamp As Date = Date.MinValue
    Private _sourceMissingTold As Boolean
    ''' <summary>The rows being dragged out of the tree of SURSA (set when the drag starts).</summary>
    Private _dragging As List(Of AdvancedTreeControl.TreeItem)
    ''' <summary>SLICE-ME23-04: knows the tables of SURSA and works out the suggestions of <c>sense</c> (fed with the same tables as the tree).</summary>
    Private ReadOnly _sqlSense As New SqlSense()

    Private Async Function LoadSourceTreeAsync() As Task
        Try
            Await ReadSourceTreeAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.LoadSourceTreeAsync", ex)
            Throw
        End Try
    End Function

    Private Async Function ReadSourceTreeAsync() As Task
        Dim k_folder As String = SchemaScanner.FindFolder(AdminSettingsStore.Load().EffectiveLocalRoot())
        Dim k_path As String = If(k_folder.Length = 0, String.Empty, Path.Combine(k_folder, SourceFile))
        If k_path.Length = 0 OrElse Not File.Exists(k_path) Then
            If Not _sourceMissingTold Then
                _sourceMissingTold = True
                KBotMessage.Show("Nu găsesc " & SourceFile & " în folderul MariaDB_Schema de lângă KBot.sln, deci arborele cu tabelele SURSEI rămâne gol." & vbLf &
                                 "Folderul e pe discul dumneavoastră (nu vine din git); se refă din «Interogare pe SURSA» după o rulare.", "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            Return
        End If
        Dim k_stamp As Date = File.GetLastWriteTime(k_path)
        If k_stamp = _sourceStamp Then Return
        Await UiRun.Guard("MultiQueryView.LoadSourceTreeAsync", _context,
            Async Function()
                _context.Say("Se citește structura SURSEI din MariaDB_Schema...")
                Dim k_corpus As SchemaCorpus = Await Task.Run(Function() SchemaScanner.Scan(k_folder))
                Dim k_source As List(Of SchemaTable) = k_corpus.Tables.Where(Function(k_t) String.Equals(k_t.Schema, SourceLabel, StringComparison.Ordinal)).OrderBy(Function(k_t) k_t.Name, StringComparer.OrdinalIgnoreCase).ToList()
                _sqlSense.SetTables(k_source)
                FillSourceTree(k_source)
                _sourceStamp = k_stamp
                _context.Say("Gata: " & treeSurse.Items.Count.ToString(CultureInfo.InvariantCulture) & " tabele în SURSA.")
            End Function)
    End Function

    ''' <summary>
    ''' The same groups and families as the tree of «Tabele» (<c>TableGrouping</c>): a group per prefix, the FOREXE families a level deeper, then the tables, and under each
    ''' table its columns (the primary key in bold, the type on the right). The table named like its group's prefix, or like its family, is a row of its own inside the group.
    ''' </summary>
    Private Sub FillSourceTree(k_tables As IEnumerable(Of SchemaTable))
        treeSurse.Clear()
        Dim k_groups As IEnumerable(Of IGrouping(Of String, SchemaTable)) = k_tables.GroupBy(Function(k_t) TableGrouping.GroupOf(k_t.Name), StringComparer.Ordinal).
            OrderBy(Function(k_g) If(String.Equals(k_g.Key, TableGrouping.NoGroup, StringComparison.Ordinal), 0, 1)).ThenBy(Function(k_g) TableGrouping.GroupCaption(k_g.Key), StringComparer.OrdinalIgnoreCase)
        For Each k_group As IGrouping(Of String, SchemaTable) In k_groups
            Dim k_root As AdvancedTreeControl.TreeItem = treeSurse.AddItem("g:" & k_group.Key, TableGrouping.GroupCaption(k_group.Key) & "~~~" & k_group.Count().ToString(CultureInfo.InvariantCulture),
                                                                         Nothing, Nothing, Nothing, Nothing, GroupTagPrefix & k_group.Key)
            Dim k_done As New HashSet(Of String)(StringComparer.Ordinal)
            For Each k_table As SchemaTable In k_group
                Dim k_family As String = TableGrouping.FamilyOf(k_table.Name)
                If k_family.Length = 0 Then
                    AddSourceTable(k_root, k_table, TableGrouping.ShortName(k_table.Name, k_group.Key))
                ElseIf k_done.Add(k_family) Then
                    AddSourceFamily(k_root, k_family, k_group.Key, k_group.Where(Function(k_t) String.Equals(TableGrouping.FamilyOf(k_t.Name), k_family, StringComparison.Ordinal)).ToList())
                End If
            Next
        Next
    End Sub

    ''' <summary>A family: its own row, then its tables under it (the one named like the family says so).</summary>
    Private Sub AddSourceFamily(k_root As AdvancedTreeControl.TreeItem, k_family As String, k_groupKey As String, k_tables As List(Of SchemaTable))
        If k_tables.Count = 1 AndAlso String.Equals(k_tables(0).Name, k_family, StringComparison.OrdinalIgnoreCase) Then
            AddSourceTable(k_root, k_tables(0), TableGrouping.ShortName(k_family, k_groupKey))   ' a family of one table is a plain table row, as in «Tabele»
            Return
        End If
        Dim k_row As AdvancedTreeControl.TreeItem = treeSurse.AddItem("f:" & k_family, TableGrouping.ShortName(k_family, k_groupKey) & "~~~" & k_tables.Count.ToString(CultureInfo.InvariantCulture),
                                                                    k_root, Nothing, Nothing, Nothing, GroupTagPrefix & k_family)
        Dim k_start As String = k_family & "_"
        For Each k_table As SchemaTable In k_tables
            Dim k_caption As String
            If String.Equals(k_table.Name, k_family, StringComparison.OrdinalIgnoreCase) Then
                k_caption = TableGrouping.ShortName(k_family, k_groupKey) & " (tabelul)"
            ElseIf k_table.Name.StartsWith(k_start, StringComparison.OrdinalIgnoreCase) Then
                k_caption = k_table.Name.Substring(k_start.Length)
            Else
                k_caption = TableGrouping.ShortName(k_table.Name, k_groupKey)
            End If
            AddSourceTable(k_row, k_table, k_caption)
        Next
    End Sub

    ''' <summary>The row of one table (bold, with its number of columns) and its columns under it.</summary>
    Private Sub AddSourceTable(k_parent As AdvancedTreeControl.TreeItem, k_table As SchemaTable, k_caption As String)
        Dim k_row As AdvancedTreeControl.TreeItem = treeSurse.AddItem("t:" & k_table.Name, k_caption & "~~~" & k_table.Columns.Count.ToString(CultureInfo.InvariantCulture),
                                                                    k_parent, Nothing, Nothing, Nothing, TableTagPrefix & k_table.Name)
        k_row.Bold = True
        k_row.Tooltip = k_table.Name
        For Each k_column As SchemaColumn In k_table.Columns
            Dim k_leaf As AdvancedTreeControl.TreeItem = treeSurse.AddItem("c:" & k_table.Name & "." & k_column.Name, k_column.Name & "~~~" & k_column.TypeText, k_row,
                                                                         Nothing, Nothing, Nothing, ColumnTagPrefix & k_column.Name)
            k_leaf.Bold = k_column.IsPrimary
        Next
    End Sub

    ' ------------------------------------------------------------------
    ' Dragging over the text
    ' ------------------------------------------------------------------

    ''' <summary>The suggestions under the caret of the text: tables after FROM / JOIN, columns after <c>tabel.</c> or <c>alias.</c>, more with Ctrl+Space (see <c>SqlSense</c>).</summary>
    Private Sub Sense_SenseRequested(k_sender As Object, e As KBotSenseRequestEventArgs) Handles sense.SenseRequested
        Try
            _sqlSense.Suggest(e)
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.Sense_SenseRequested", ex)
        End Try
    End Sub

    Private Sub TreeSurse_NodeDragStarting(k_sender As Object, e As TreeDragStartEventArgs) Handles treeSurse.NodeDragStarting
        Try
            _dragging = New List(Of AdvancedTreeControl.TreeItem)(e.Items)
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.TreeSurse_NodeDragStarting", ex)
        End Try
    End Sub

    Private Sub TxtSql_DragEnter(k_sender As Object, e As DragEventArgs) Handles txtSql.DragEnter
        Try
            e.Effect = If(_dragging IsNot Nothing AndAlso _dragging.Count > 0, DragDropEffects.Move, DragDropEffects.None)
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.TxtSql_DragEnter", ex)
        End Try
    End Sub

    Private Sub TxtSql_DragOver(k_sender As Object, e As DragEventArgs) Handles txtSql.DragOver
        Try
            e.Effect = If(_dragging IsNot Nothing AndAlso _dragging.Count > 0, DragDropEffects.Move, DragDropEffects.None)
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.TxtSql_DragOver", ex)
        End Try
    End Sub

    ''' <summary>the names dropped are written where the mouse let go, with a space before and after when the neighbour is not a space (none after at the end of the text); the box takes the focus.</summary>
    Private Sub TxtSql_DragDrop(k_sender As Object, e As DragEventArgs) Handles txtSql.DragDrop
        Try
            Dim k_text As String = DraggedText()
            _dragging = Nothing
            If k_text.Length = 0 Then Return
            Dim k_at As Integer = txtSql.GetCharIndexFromPosition(txtSql.PointToClient(New Point(e.X, e.Y)))
            Dim k_all As String = txtSql.Text
            Dim k_position As Integer = Math.Max(0, Math.Min(k_at, k_all.Length))
            ' A space before when something sits right before the place and is not a space; a space after only when something follows and is not a space (at the end: none).
            Dim k_before As String = If(k_position > 0 AndAlso Not Char.IsWhiteSpace(k_all(k_position - 1)), " ", String.Empty)
            Dim k_after As String = If(k_position < k_all.Length AndAlso Not Char.IsWhiteSpace(k_all(k_position)), " ", String.Empty)
            txtSql.SelectionStart = k_position
            txtSql.SelectionLength = 0
            txtSql.ReplaceSelectionAsEdit(k_before & k_text & k_after)   ' one step of Ctrl+Z
            txtSql.Focus()
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.TxtSql_DragDrop", ex)
        End Try
    End Sub

    ''' <summary>
    ''' What the dragged rows write, in the order they stand in the tree, once each, separated by «, »: a column as <c>Tabel.coloana</c> (qualified by the table it sits under,
    ''' so two tables with a column of the same name never clash), a table as its name. A name that is not plain is put in backticks.
    ''' </summary>
    Private Function DraggedText() As String
        Dim k_names As New List(Of String)()
        If _dragging Is Nothing Then Return String.Empty
        For Each k_item As AdvancedTreeControl.TreeItem In _dragging
            Dim k_tag As String = Convert.ToString(k_item.Tag, CultureInfo.InvariantCulture)
            Dim k_name As String
            If k_tag.StartsWith(TableTagPrefix, StringComparison.Ordinal) Then
                k_name = Quoted(k_tag.Substring(TableTagPrefix.Length))
            ElseIf k_tag.StartsWith(ColumnTagPrefix, StringComparison.Ordinal) Then
                Dim k_table As String = If(k_item.Parent Is Nothing, String.Empty, Convert.ToString(k_item.Parent.Tag, CultureInfo.InvariantCulture))
                If Not k_table.StartsWith(TableTagPrefix, StringComparison.Ordinal) Then Continue For   ' a column always sits under its table
                k_name = Quoted(k_table.Substring(TableTagPrefix.Length)) & "." & Quoted(k_tag.Substring(ColumnTagPrefix.Length))
            Else
                Continue For
            End If
            If Not k_names.Contains(k_name, StringComparer.Ordinal) Then k_names.Add(k_name)
        Next
        Return String.Join(", ", k_names)
    End Function

    Private Shared Function Quoted(k_name As String) As String
        Return If(PlainName.IsMatch(k_name), k_name, "`" & k_name.Replace("`", "``") & "`")
    End Function

End Class
