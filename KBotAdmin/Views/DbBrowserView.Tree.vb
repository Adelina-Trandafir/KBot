Option Strict On
Imports System.Globalization
Imports System.Text

''' <summary>The left tree of the page «Tabele»: the groups of tables, the families inside a group and the catalog queries.</summary>
Partial Public Class DbBrowserView

    ''' <summary>The groups the owner named: prefix of the table name -> what the group shows. Any other prefix shows as it is. The groups are ordered by the name they show.</summary>
    Private Shared ReadOnly GroupNames As New Dictionary(Of String, String)(StringComparer.Ordinal) From {
        {"AD_", "ADECHIT"}, {"EF_", "EFACTURA"}, {"FX_", "FOREXE"}, {"TZ_", "AVACONT"}, {"VC_", "VERCON"},
        {"Parteneri_", "PARTENERI"}, {"Clasificatii_", "CLASIFICATII"}, {"Burse_", "BURSE"}, {"Sablon_", "SABLOANE"}, {"Salarii_", "SALARII"}}
    ''' <summary>Groups made by a longer prefix; a table named like the prefix without «_» is that group's own table (a click on the group opens it, the others are under it).</summary>
    Private Shared ReadOnly LongPrefixes As String() = {"Parteneri_", "Clasificatii_", "Burse_", "Sablon_", "Salarii_"}
    ''' <summary>
    ''' Slice ME01-49: the families inside a group (today only in FOREXE). The tables of a family sit one level deeper, under a row named like the family;
    ''' the table named exactly like the family is that row's own (a click on the row opens it).
    ''' </summary>
    Private Shared ReadOnly Families As String() = {"FX_DDF", "FX_ORD", "FX_Extrase", "FX_Indicatori", "FX_NoteCAB", "FX_Receptii", "FX_Rezervari"}
    ''' <summary>The family whose tables do not all put «_» after its name (FX_RezervariMotiv, FX_Rezervarii_IMG): the start of the name is enough.</summary>
    Private Const LooseFamily As String = "FX_Rezervari"

    Private Sub BuildTree(k_result As DbTablesResult, k_keep As String)
        treeTables.Clear()
        _treeItems.Clear()
        treeTables.RootExpander = True   ' no single root: every group is a root that must open
        Dim k_select As AdvancedTreeControl.TreeItem = Nothing
        If Not String.Equals(k_result.Db, CommonDb, StringComparison.OrdinalIgnoreCase) Then AddQueryGroup()   ' the queries run on the unit databases only
        Dim k_groups As IEnumerable(Of IGrouping(Of String, DbTableSummary)) = k_result.Tables.GroupBy(Function(k_t) GroupOf(k_t.Name), StringComparer.Ordinal).
            OrderBy(Function(k_g) If(String.Equals(k_g.Key, NoGroup, StringComparison.Ordinal), 0, 1)).ThenBy(Function(k_g) GroupCaption(k_g.Key), StringComparer.OrdinalIgnoreCase)
        For Each k_group As IGrouping(Of String, DbTableSummary) In k_groups
            Dim k_holdsKept As Boolean = k_group.Any(Function(k_t) String.Equals(k_t.Name, k_keep, StringComparison.Ordinal))
            ' The table named like the prefix (Parteneri for «Parteneri_») is the group's own: the group row opens it, the rest is under it.
            Dim k_own As DbTableSummary = k_group.FirstOrDefault(Function(k_t) String.Equals(k_t.Name, k_group.Key.TrimEnd("_"c), StringComparison.OrdinalIgnoreCase) AndAlso LongPrefixes.Contains(k_group.Key))
            Dim k_members As List(Of DbTableSummary) = k_group.Where(Function(k_t) k_own Is Nothing OrElse Not ReferenceEquals(k_t, k_own)).ToList()
            Dim k_root As AdvancedTreeControl.TreeItem = treeTables.AddItem("g:" & k_group.Key, GroupCaption(k_group.Key) & "~~~" & k_members.Count.ToString(CultureInfo.CurrentCulture),
                                                                          Nothing, Nothing, Nothing, Nothing, If(k_own Is Nothing, GroupTagPrefix & k_group.Key, TablePrefix & k_own.Name), k_holdsKept)
            If k_own IsNot Nothing Then MarkAsTable(k_root, k_own, k_keep, k_select)
            ' A family takes the place of its first table; its other tables are skipped here because AddFamily put them all under it.
            Dim k_done As New HashSet(Of String)(StringComparer.Ordinal)
            For Each k_table As DbTableSummary In k_members
                Dim k_family As String = FamilyOf(k_table.Name)
                If k_family.Length = 0 Then
                    AddTableRow(k_root, k_table, ShortName(k_table.Name, k_group.Key), k_keep, k_select)
                ElseIf k_done.Add(k_family) Then
                    Dim k_kin As List(Of DbTableSummary) = k_members.Where(Function(k_t) String.Equals(FamilyOf(k_t.Name), k_family, StringComparison.Ordinal)).ToList()
                    AddFamily(k_root, k_family, k_group.Key, k_kin, k_keep, k_select)
                End If
            Next
        Next
        If k_select IsNot Nothing Then treeTables.SelectAndReveal(k_select)
        If _queryMode AndAlso _lastQuery IsNot Nothing Then RevealInTree(QueryPrefix & _lastQuery.Id)
    End Sub

    ''' <summary>
    ''' One family inside a group: its own row, then its tables under it. With the table named like the family the row opens that table; without it the row
    ''' is only a group. A family that has nothing but its own table is a plain table row.
    ''' </summary>
    Private Sub AddFamily(k_root As AdvancedTreeControl.TreeItem, k_family As String, k_groupKey As String, k_tables As List(Of DbTableSummary),
                          k_keep As String, ByRef k_select As AdvancedTreeControl.TreeItem)
        Dim k_own As DbTableSummary = k_tables.FirstOrDefault(Function(k_t) String.Equals(k_t.Name, k_family, StringComparison.OrdinalIgnoreCase))
        Dim k_under As List(Of DbTableSummary) = k_tables.Where(Function(k_t) k_t IsNot k_own).ToList()
        If k_own IsNot Nothing AndAlso k_under.Count = 0 Then
            AddTableRow(k_root, k_own, ShortName(k_own.Name, k_groupKey), k_keep, k_select)
            Return
        End If
        Dim k_holdsKept As Boolean = k_tables.Any(Function(k_t) String.Equals(k_t.Name, k_keep, StringComparison.Ordinal))
        Dim k_row As AdvancedTreeControl.TreeItem = treeTables.AddItem("f:" & k_family, ShortName(k_family, k_groupKey) & "~~~" & k_under.Count.ToString(CultureInfo.CurrentCulture),
                                                                      k_root, Nothing, Nothing, Nothing, If(k_own Is Nothing, GroupTagPrefix & k_family, TablePrefix & k_own.Name), k_holdsKept)
        If k_own IsNot Nothing Then MarkAsTable(k_row, k_own, k_keep, k_select)
        Dim k_start As String = k_family & "_"
        For Each k_table As DbTableSummary In k_under
            Dim k_caption As String = If(k_table.Name.StartsWith(k_start, StringComparison.OrdinalIgnoreCase), k_table.Name.Substring(k_start.Length), ShortName(k_table.Name, k_groupKey))
            AddTableRow(k_row, k_table, k_caption, k_keep, k_select)
        Next
    End Sub

    ''' <summary>The row of one table or view under a group or a family.</summary>
    Private Sub AddTableRow(k_parent As AdvancedTreeControl.TreeItem, k_table As DbTableSummary, k_caption As String, k_keep As String,
                            ByRef k_select As AdvancedTreeControl.TreeItem)
        Dim k_isView As Boolean = String.Equals(k_table.Kind, "VIEW", StringComparison.OrdinalIgnoreCase)
        Dim k_right As String = If(k_isView, "vizualizare", "~" & k_table.RowsEst.ToString("N0", CultureInfo.CurrentCulture))
        Dim k_row As AdvancedTreeControl.TreeItem = treeTables.AddItem("t:" & k_table.Name, k_caption & "~~~" & k_right, k_parent,
                                                                      Nothing, Nothing, Nothing, TablePrefix & k_table.Name)
        MarkAsTable(k_row, k_table, k_keep, k_select)
    End Sub

    ''' <summary>What every row that opens a table in the grid gets, whether it is a table row or a group row: bold (slice ME01-49), the tooltip, and its place in <see cref="_treeItems"/>.</summary>
    Private Sub MarkAsTable(k_row As AdvancedTreeControl.TreeItem, k_table As DbTableSummary, k_keep As String, ByRef k_select As AdvancedTreeControl.TreeItem)
        k_row.Bold = True
        k_row.Tooltip = DescribeTable(k_table)
        _treeItems(k_table.Name) = k_row
        If String.Equals(k_table.Name, k_keep, StringComparison.Ordinal) Then k_select = k_row
    End Sub

    ''' <summary>The family of a table (see <see cref="Families"/>), or an empty string when it has none.</summary>
    Private Shared Function FamilyOf(k_name As String) As String
        For Each k_family As String In Families
            If String.Equals(k_name, k_family, StringComparison.OrdinalIgnoreCase) OrElse
               k_name.StartsWith(k_family & "_", StringComparison.OrdinalIgnoreCase) OrElse
               (k_family = LooseFamily AndAlso k_name.StartsWith(k_family, StringComparison.OrdinalIgnoreCase)) Then Return k_family
        Next
        Return String.Empty
    End Function

    ''' <summary>
    ''' The group «_Interogari», first in the tree: one row per query FILE of the queries folder, read now (see <see cref="QueryCatalog"/>). A file that cannot be
    ''' read is a row marked «(greșit)»; a missing folder is one row saying where it was looked for. A click on a good row opens its parameter window
    ''' (<see cref="RunQueryFromTreeAsync"/>).
    ''' </summary>
    Private Sub AddQueryGroup()
        Dim k_folder As String = QueriesFolder()
        Dim k_catalog As QueryCatalogResult = QueryCatalog.Load(k_folder)
        _queryProblems.Clear()
        Dim k_root As AdvancedTreeControl.TreeItem = treeTables.AddItem("g:" & QueryGroup, QueryGroup & "~~~" & k_catalog.Queries.Count.ToString(CultureInfo.CurrentCulture),
                                                                      Nothing, Nothing, Nothing, Nothing, GroupTagPrefix & QueryGroup, _queryMode)
        k_root.Tooltip = "Interogări scrise de proprietar, care rulează pe baza aleasă. Un clic pe una deschide fereastra cu parametrii ei." & vbLf &
                         "Fișierele sunt în " & If(k_folder = String.Empty, "(folderul nu a fost găsit)", k_folder) & "; «Reîncarcă» le citește din nou."
        If Not k_catalog.FolderFound Then
            AddQueryProblem(k_root, "_folder", "Folderul interogărilor nu a fost găsit", "Folderul interogărilor nu există" & If(k_folder = String.Empty, ": nu am găsit KBot.sln deasupra programului și «QueriesFolder» din admin_settings.json e gol.", ": " & k_folder))
        End If
        For Each k_query As QueryDef In k_catalog.Queries
            Dim k_item As AdvancedTreeControl.TreeItem = treeTables.AddItem("q:" & k_query.Id, k_query.Title & "~~~interogare", k_root, Nothing, Nothing, Nothing, QueryPrefix & k_query.Id)
            k_item.Tooltip = k_query.Title & vbLf & k_query.Description
            _treeItems(QueryPrefix & k_query.Id) = k_item
        Next
        For Each k_problem As KeyValuePair(Of String, String) In k_catalog.Problems
            AddQueryProblem(k_root, k_problem.Key, k_problem.Key & " (greșit)", k_problem.Value)
        Next
    End Sub

    Private Sub AddQueryProblem(k_root As AdvancedTreeControl.TreeItem, k_id As String, k_caption As String, k_message As String)
        _queryProblems(k_id) = k_message
        Dim k_item As AdvancedTreeControl.TreeItem = treeTables.AddItem("qe:" & k_id, k_caption & "~~~citește-mă", k_root, Nothing, Nothing, Nothing, QueryProblemPrefix & k_id)
        k_item.Tooltip = k_message
    End Sub

    Private Function QueriesFolder() As String
        Return If(_context Is Nothing, String.Empty, _context.Client.Settings.EffectiveQueriesFolder())
    End Function

    ''' <summary>The name a table shows under its group: without the prefix the group already says (AD_Prezenta -> Prezenta). The tag, the tooltip and every call to the server keep the full name.</summary>
    Private Shared Function ShortName(k_name As String, k_groupKey As String) As String
        Return If(Not String.Equals(k_groupKey, NoGroup, StringComparison.Ordinal) AndAlso k_name.Length > k_groupKey.Length, k_name.Substring(k_groupKey.Length), k_name)
    End Function

    Private Shared Function GroupCaption(k_key As String) As String
        Dim k_name As String = Nothing
        Return If(GroupNames.TryGetValue(k_key, k_name), k_name, k_key)
    End Function

    ''' <summary>The group of a table: its first three characters when they are of the form «AD_» / «VC_» / «FX_» (two letters or digits and an underscore), else the group «_Fara Grupare».</summary>
    Private Shared Function GroupOf(k_name As String) As String
        ' Long prefixes (Parteneri_, Clasificatii_, Burse_, Sablon_, Salarii_): the table named exactly like the prefix without the underscore belongs to the group too (it is the group's own table).
        For Each k_long As String In LongPrefixes
            If String.Equals(k_name, k_long.TrimEnd("_"c), StringComparison.OrdinalIgnoreCase) OrElse
               (k_name.Length > k_long.Length AndAlso k_name.StartsWith(k_long, StringComparison.OrdinalIgnoreCase)) Then Return k_long
        Next
        If k_name.Length > 3 AndAlso k_name(2) = "_"c AndAlso Char.IsLetterOrDigit(k_name(0)) AndAlso Char.IsLetterOrDigit(k_name(1)) Then
            Return k_name.Substring(0, 3).ToUpperInvariant()
        End If
        Return NoGroup
    End Function

    Private Shared Function DescribeTable(k_table As DbTableSummary) As String
        Dim k_text As New StringBuilder()
        k_text.AppendLine(k_table.Name)
        k_text.Append("Coloane: ").Append(k_table.ColumnsN.ToString(CultureInfo.CurrentCulture))
        k_text.Append(",  rânduri (estimat): ").AppendLine(k_table.RowsEst.ToString("N0", CultureInfo.CurrentCulture))
        k_text.Append("Date: ").Append(UiRun.FormatBytes(k_table.DataBytes)).Append(",  indexuri: ").Append(UiRun.FormatBytes(k_table.IndexBytes))
        If Not String.IsNullOrWhiteSpace(k_table.Engine) Then k_text.AppendLine().Append("Motor: ").Append(k_table.Engine)
        If Not String.IsNullOrWhiteSpace(k_table.Comment) Then k_text.AppendLine().Append(k_table.Comment)
        Return k_text.ToString()
    End Function
End Class
