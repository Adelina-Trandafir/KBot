Option Strict On
Imports System.Globalization

''' <summary>
''' SLICE-ME23-01, the answers of the page «Interogări pe baze»: the bar of statements, the tree of the databases that answered and the grid. The grid shows the
''' statement chosen in the bar; with «TOATE» chosen in the tree its rows of all databases are grouped by database (and ONLY then), with one database chosen
''' the rows are its own and nothing is grouped. The columns are the union of the columns the databases returned, in the order they were first seen.
''' </summary>
Partial Public Class MultiQueryView

    Private Const DbColumnKey As String = "__baza"
    ''' <summary>The longest query text the label of the bar shows; past it the text is cut with a note.</summary>
    Private Const MaxTipLength As Integer = 6000
    ''' <summary>The content of the label of the bar: one object, rewritten before every show (see KBotToolTip.md).</summary>
    Private ReadOnly _tipContent As New KBotToolTipContent()

    ''' <summary>Nothing on screen: the page before a run, and the start of a new one.</summary>
    Private Sub ShowEmpty()
        tipsQuery.HideNow()
        _filling = True
        Try
            navQueries.ClearSelection()
            navQueries.Items.Clear()
            navQueries.Visible = False
            treeBaze.Clear()
            gridRes.BeginUpdate()
            Try
                gridRes.ClearAllFilters()
                gridRes.ApplySort(Nothing, KBotSortDirection.None)
                gridRes.ClearGrouping()
                gridRes.ClearRows()
                gridRes.Columns.Clear()
            Finally
                gridRes.EndUpdate()
            End Try
        Finally
            _filling = False
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' The bar of statements
    ' ------------------------------------------------------------------

    ''' <summary>The caption of a button of the bar: «Query1», «Query2»...; the query itself is in the label that opens on hover (<see cref="NavQueries_HoverItemChanged"/>).</summary>
    Private Shared Function StatementCaption(k_index As Integer) As String
        Return "Query" & (k_index + 1).ToString(CultureInfo.InvariantCulture)
    End Function

    ''' <summary>
    ''' The cursor is on a button of the bar (or left it): a label with the WHOLE query, coloured as in the editor, that stays until the cursor leaves the button; the footer says
    ''' how many rows the statement gave. A text over <see cref="MaxTipLength"/> characters is cut, with a note: the label has to fit a screen.
    ''' </summary>
    Private Sub NavQueries_HoverItemChanged(k_key As String, k_itemBounds As Rectangle) Handles navQueries.HoverItemChanged
        Try
            Dim k_index As Integer
            If k_key Is Nothing OrElse Not k_key.StartsWith(StatementPrefix, StringComparison.Ordinal) OrElse
               Not Integer.TryParse(k_key.Substring(StatementPrefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, k_index) OrElse k_index >= _statements.Count Then
                tipsQuery.HideNow()
                Return
            End If
            If _summaryShown AndAlso k_index = 0 Then   ' the summary stands for no single query
                tipsQuery.HideNow()
                Return
            End If
            Dim k_sql As String = _statements(k_index)
            Dim k_cut As Boolean = k_sql.Length > MaxTipLength
            If k_cut Then k_sql = k_sql.Substring(0, MaxTipLength)
            Dim k_rows As Long = _results.Where(Function(k_r) k_r.Statement = k_index).Sum(Function(k_r) CLng(k_r.RowCount))
            _tipContent.HeaderText = _captions(k_index)
            _tipContent.Text = KBotSqlBox.ToRichMarkup(k_sql, ThemeManager.Current.Palette) & If(k_cut, vbLf & "... (textul continuă)", String.Empty)
            _tipContent.FooterText = k_rows.ToString("N0", CultureInfo.CurrentCulture) & " rânduri (toate bazele)"
            tipsQuery.ShowAt(navQueries, _tipContent, navQueries.PointToScreen(New Point(k_itemBounds.Left, k_itemBounds.Bottom + 4)))
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.NavQueries_HoverItemChanged", ex)
        End Try
    End Sub

    ''' <summary>One entry per statement; the bar shows only when there is more than one.</summary>
    Private Sub FillStatements()
        _filling = True
        Try
            navQueries.ClearSelection()
            navQueries.Items.Clear()
            For k_i As Integer = 0 To _statements.Count - 1
                navQueries.AddItem(StatementPrefix & k_i.ToString(CultureInfo.InvariantCulture), _captions(k_i))
                navQueries.Items(k_i).AutoSize = True
            Next
            navQueries.Visible = _statements.Count > 1
            If _statements.Count > 0 Then navQueries.SelectedKey = StatementPrefix & "0"
        Finally
            _filling = False
        End Try
    End Sub

    Private Sub NavQueries_SelectionChanged(k_key As String) Handles navQueries.SelectionChanged
        Try
            If _filling OrElse k_key Is Nothing Then Return
            Dim k_index As Integer
            If k_key.StartsWith(StatementPrefix, StringComparison.Ordinal) AndAlso
               Integer.TryParse(k_key.Substring(StatementPrefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, k_index) AndAlso
               k_index < _statements.Count Then
                ShowStatement(k_index)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.NavQueries_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub ShowStatement(k_index As Integer)
        _shownStatement = k_index
        BuildAnswerTree()
        ShowGrid()
    End Sub

    ' ------------------------------------------------------------------
    ' The tree of the databases that answered
    ' ------------------------------------------------------------------

    ''' <summary>«TOATE» (all the rows of the statement) and a row per database with its number of rows; the database chosen before stays chosen when it is still there.</summary>
    Private Sub BuildAnswerTree()
        Dim k_answers As List(Of MultiQueryResult) = _results.Where(Function(k_r) k_r.Statement = _shownStatement).ToList()
        Dim k_palette As ThemePalette = ThemeManager.Current.Palette
        _filling = True
        Try
            treeBaze.Clear()
            Dim k_total As Integer = k_answers.Sum(Function(k_r) k_r.RowCount)
            Dim k_root As AdvancedTreeControl.TreeItem = treeBaze.AddItem(AllKey, "<b>TOATE</b>~~~" & k_total.ToString("N0", CultureInfo.CurrentCulture),
                                                                        Nothing, Nothing, Nothing, Nothing, AllKey, True)
            Dim k_select As AdvancedTreeControl.TreeItem = k_root
            For Each k_answer As MultiQueryResult In k_answers
                Dim k_right As String = If(k_answer.ErrorText.Length > 0, "eroare", k_answer.RowCount.ToString("N0", CultureInfo.CurrentCulture) & If(k_answer.IsCut, "+", String.Empty))
                Dim k_item As AdvancedTreeControl.TreeItem = treeBaze.AddItem(DbTagPrefix & k_answer.Db, k_answer.Db & "~~~" & k_right, k_root,
                                                                            Nothing, Nothing, Nothing, DbTagPrefix & k_answer.Db)
                If k_answer.ErrorText.Length > 0 Then
                    k_item.NodeForeColor = k_palette.ErrorColor
                    k_item.Tooltip = k_answer.ErrorText
                ElseIf k_answer.IsCut Then
                    k_item.NodeForeColor = k_palette.WarningColor
                    k_item.Tooltip = "Rezultatul a fost tăiat la " & MultiQueryRunner.RowLimit.ToString("N0", CultureInfo.CurrentCulture) & " de rânduri."
                End If
                If _shownDb.Length > 0 AndAlso String.Equals(k_answer.Db, _shownDb, StringComparison.OrdinalIgnoreCase) Then k_select = k_item
            Next
            If ReferenceEquals(k_select, k_root) Then _shownDb = String.Empty
            treeBaze.SelectAndReveal(k_select)
        Finally
            _filling = False
        End Try
    End Sub

    Private Sub TreeBaze_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles treeBaze.NodeMouseUp
        TakeAnswerSelection(k_node)
    End Sub

    Private Sub TreeBaze_KeyUp(k_sender As Object, e As KeyEventArgs) Handles treeBaze.KeyUp
        TakeAnswerSelection(treeBaze.SelectedNode)
    End Sub

    ''' <summary>A click on «TOATE» or on a database: the grid shows all the rows (grouped by database) or only that database's rows.</summary>
    Private Sub TakeAnswerSelection(k_node As AdvancedTreeControl.TreeItem)
        Try
            If _filling OrElse k_node Is Nothing Then Return
            Dim k_tag As String = Convert.ToString(k_node.Tag, CultureInfo.InvariantCulture)
            Dim k_db As String
            If String.Equals(k_tag, AllKey, StringComparison.Ordinal) Then
                k_db = String.Empty
            ElseIf k_tag.StartsWith(DbTagPrefix, StringComparison.Ordinal) Then
                k_db = k_tag.Substring(DbTagPrefix.Length)
            Else
                Return
            End If
            If String.Equals(k_db, _shownDb, StringComparison.OrdinalIgnoreCase) Then Return
            _shownDb = k_db
            ShowGrid()
            Dim k_refused As MultiQueryResult = _results.FirstOrDefault(Function(k_r) k_r.Statement = _shownStatement AndAlso k_r.ErrorText.Length > 0 AndAlso
                                                                                      String.Equals(k_r.Db, _shownDb, StringComparison.OrdinalIgnoreCase))
            If k_refused IsNot Nothing Then lblState.Text = k_refused.Db & ": " & k_refused.ErrorText
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.TakeAnswerSelection", ex)
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' The grid
    ' ------------------------------------------------------------------

    Private Sub ShowGrid()
        Dim k_answers As List(Of MultiQueryResult) = _results.Where(Function(k_r) k_r.Statement = _shownStatement AndAlso k_r.Table IsNot Nothing AndAlso
                                                                                  (_shownDb.Length = 0 OrElse String.Equals(k_r.Db, _shownDb, StringComparison.OrdinalIgnoreCase))).ToList()
        ' The rows of several databases come with a column «Baza»; they are grouped by it ONLY with «TOATE» chosen, and the operator can take the grouping off from the menu of the header of the column «Baza» (tab «Grupare», untick «Grupează după «Baza»»; the grid has <c>EnableGrouping</c> on, as «Tabele» has).
        Dim k_withDb As Boolean = _shownDb.Length = 0 AndAlso k_answers.Count > 1
        Dim k_grouped As Boolean = k_withDb
        Dim k_columns As New List(Of DbColumnInfo)()
        Dim k_kinds As New Dictionary(Of String, QueryColumnFormat.CellKind)(StringComparer.Ordinal)
        For Each k_answer As MultiQueryResult In k_answers
            For Each k_col As DbColumnInfo In k_answer.Table.Columns
                If Not k_kinds.ContainsKey(k_col.Name) Then
                    k_kinds(k_col.Name) = QueryColumnFormat.KindOf(k_col)
                    k_columns.Add(k_col)
                End If
            Next
        Next
        gridRes.BeginUpdate()
        Try
            gridRes.ClearAllFilters()
            gridRes.ApplySort(Nothing, KBotSortDirection.None)
            gridRes.ClearGrouping()
            gridRes.ClearRows()
            gridRes.Columns.Clear()
            If k_withDb Then
                Dim k_dbColumn As KBotDataColumn = gridRes.AddColumn(DbColumnKey, "Baza", KBotColumnType.Text, 120)
                k_dbColumn.ReadOnly = True
            End If
            For Each k_col As DbColumnInfo In k_columns
                Dim k_kind As QueryColumnFormat.CellKind = k_kinds(k_col.Name)
                Dim k_column As KBotDataColumn = gridRes.AddColumn(k_col.Name, k_col.Name, KBotColumnType.Text, 100)
                k_column.ReadOnly = True
                k_column.ValueType = QueryColumnFormat.ValueTypeOf(k_kind)
                Dim k_format As String = QueryColumnFormat.FormatOf(k_kind, k_col)
                If k_format.Length > 0 Then k_column.FormatString = k_format
                If k_kind = QueryColumnFormat.CellKind.Whole OrElse k_kind = QueryColumnFormat.CellKind.Fixed OrElse k_kind = QueryColumnFormat.CellKind.Floating Then
                    k_column.TextAlign = ContentAlignment.MiddleRight
                End If
                k_column.MinWidth = 50
                k_column.MaxWidth = 420
            Next
            For Each k_answer As MultiQueryResult In k_answers
                Dim k_names As List(Of DbColumnInfo) = k_answer.Table.Columns
                For Each k_cells As List(Of System.Text.Json.JsonElement) In k_answer.Table.Page.Rows
                    Dim k_row As KBotDataRow = gridRes.AddRow()
                    If k_withDb Then k_row(DbColumnKey) = k_answer.Db
                    For k_i As Integer = 0 To Math.Min(k_names.Count, k_cells.Count) - 1
                        Dim k_value As Object = QueryColumnFormat.Parse(k_cells(k_i), k_kinds(k_names(k_i).Name))
                        If k_value IsNot Nothing Then k_row(k_names(k_i).Name) = k_value
                    Next
                Next
            Next
            If k_grouped Then gridRes.GroupBy(DbColumnKey)
            gridRes.AutoSizeColumns()
        Finally
            gridRes.EndUpdate()
        End Try
    End Sub

End Class
