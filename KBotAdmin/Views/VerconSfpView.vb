Option Strict On
Imports System.Globalization
Imports System.Text.Json
Imports System.Text.RegularExpressions

Public Class VerconSfpView
    Implements IAdminView

    Private Const CatalogName As String = "Catalog rapoarte VERCON"
    Private Const DeleteOptionKey As String = "delete_option"
    Private Const ShowHiddenKey As String = "show_hidden"
    Private Const ShowActiveKey As String = "show_active"
    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower}
    Private Shared ReadOnly NodeCode As New Regex("^[A-Z0-9_]{1,80}\z", RegexOptions.CultureInvariant)
    Private _context As AdminContext
    Private ReadOnly _treeItems As New Dictionary(Of String, AdvancedTreeControl.TreeItem)(StringComparer.Ordinal)
    Private ReadOnly _nodes As New Dictionary(Of String, SfpNode)(StringComparer.Ordinal)
    Private ReadOnly _baseline As New Dictionary(Of String, String)(StringComparer.Ordinal)
    Private _formats As Dictionary(Of String, JsonElement)
    Private _active As SfpNode
    Private _version As String = String.Empty
    Private _painting As Boolean
    Private _busy As Boolean
    Private _treeChanged As Boolean
    Private _visibilityFilter As Boolean? = True

    Public Sub New()
        InitializeComponent()
        gridOptions.AddColumn("key", "Opțiune", KBotColumnType.Combo, 220)
        Dim typeColumn As KBotDataColumn = gridOptions.AddColumn("type", "Tip valoare", KBotColumnType.Combo, 115)
        typeColumn.ComboSelectOnly = True
        gridOptions.AddColumn("value", "Valoare", KBotColumnType.Combo, 235)
        Dim deleteColumn = gridOptions.AddColumn(DeleteOptionKey, String.Empty, KBotColumnType.Button, 34)
        deleteColumn.ButtonKind = KBotButtonKind.Delete
        UpdateButtons()
    End Sub

    Public Sub Attach(p_context As AdminContext) Implements IAdminView.Attach
        _context = p_context
    End Sub

    Public Function ActivatedAsync() As Task Implements IAdminView.ActivatedAsync
        If _busy OrElse _version.Length > 0 Then Return Task.CompletedTask
        Return ReadAsync()
    End Function

    Public Sub SelectionChanged() Implements IAdminView.SelectionChanged
        ' The shared catalog is independent of the selected unit.
    End Sub

    Private Async Sub BtnRead_Click(p_sender As Object, p_e As EventArgs) Handles btnRead.Click
        If _busy OrElse Not CanDiscard() Then Return
        Await ReadAsync()
    End Sub

    Private Async Function ReadAsync() As Task
        Await RunAsync("VerconSfpView.Read", Async Function()
            Dim snapshot = Await _context.Client.CallAsync(Of SfpSnapshot)("vercon-sfp-get")
            ApplySnapshot(snapshot, _active?.Code)
        End Function)
    End Function

    Private Sub ApplySnapshot(p_snapshot As SfpSnapshot, p_code As String)
        _version = p_snapshot.Version
        _formats = p_snapshot.OptionFormats
        gridOptions.Column("key").ComboItems = _formats.Keys.OrderBy(Function(p_key) p_key, AdminDataView.RomanianText).Cast(Of Object)().ToList()
        gridOptions.Column("type").ComboItems = p_snapshot.ValueTypes.Cast(Of Object)().ToList()
        _nodes.Clear()
        _baseline.Clear()
        For Each node In p_snapshot.Nodes
            _nodes.Add(node.Code, node)
            _baseline.Add(node.Code, JsonSerializer.Serialize(node, JsonOptions))
        Next
        RenderTree(p_code)
        lblState.Text = "Catalog comun · AVACONT_COMUN"
    End Sub

    Private Sub RenderTree(p_code As String)
        Dim openNodes As New HashSet(Of String)(_treeItems.Values.Where(Function(p_item) p_item.Expanded).Select(Function(p_item) p_item.Key), StringComparer.Ordinal)
        Dim included = TreeFilterWithParents()
        Dim nodes = _nodes.Values.Where(Function(p_node) included.Contains(p_node.Code)).ToList()
        Dim children = nodes.ToLookup(Function(p_node) If(p_node.Parent, String.Empty), StringComparer.Ordinal)
        _painting = True
        Try
            treeNodes.Clear()
            _treeItems.Clear()
            AddTreeNodes(children(String.Empty), Nothing, children, openNodes)
            ' Keep manually edited orphaned nodes available for correction in the editor.
            AddTreeNodes(nodes.Where(Function(p_node) Not _treeItems.ContainsKey(p_node.Code)).ToList(), Nothing, children, openNodes)
            Dim selected As AdvancedTreeControl.TreeItem = Nothing
            If Not String.IsNullOrEmpty(p_code) Then _treeItems.TryGetValue(p_code, selected)
            If selected?.Tag Is Nothing Then selected = _treeItems.Values.FirstOrDefault(Function(p_item) p_item.Tag IsNot Nothing)
            If selected IsNot Nothing Then treeNodes.SelectAndReveal(selected)
            treeNodes.RerunSearch()
            _treeChanged = False
        Finally
            _painting = False
        End Try
        ShowNode(TryCast(treeNodes.SelectedNode?.Tag, SfpNode))
    End Sub

    Private Function MatchesTreeFilter(p_node As SfpNode) As Boolean
        Return Not _visibilityFilter.HasValue OrElse p_node.Visible = _visibilityFilter.Value
    End Function

    Private Function TreeFilterWithParents() As HashSet(Of String)
        Dim included As New HashSet(Of String)(StringComparer.Ordinal)
        For Each node In _nodes.Values.Where(AddressOf MatchesTreeFilter)
            Dim current As SfpNode = node
            While current IsNot Nothing AndAlso included.Add(current.Code)
                Dim parent As SfpNode = Nothing
                If current.Parent IsNot Nothing Then _nodes.TryGetValue(current.Parent, parent)
                current = parent
            End While
        Next
        Return included
    End Function

    Private Sub AddTreeNodes(p_nodes As IEnumerable(Of SfpNode), p_parent As AdvancedTreeControl.TreeItem,
                             p_children As ILookup(Of String, SfpNode), p_open As HashSet(Of String))
        For Each node In p_nodes.OrderBy(Function(p_node) p_node.Order)
            If _treeItems.ContainsKey(node.Code) Then Continue For
            Dim caption As String = node.Label.Replace("<", "‹").Replace(">", "›")
            If Not node.Visible Then caption &= " (ascuns)"
            Dim matches As Boolean = MatchesTreeFilter(node)
            Dim expanded As Boolean = Not matches OrElse p_open.Contains(node.Code) OrElse p_open.Count = 0 AndAlso p_parent Is Nothing
            Dim item = treeNodes.AddItem(node.Code, caption, p_parent, pExpanded:=expanded)
            item.Italic = Not matches
            If matches Then
                item.Tag = node
                item.SearchExtra = (node.Code & " " & node.Report).Trim()
            End If
            _treeItems.Add(node.Code, item)
            AddTreeNodes(p_children(node.Code), item, p_children, p_open)
        Next
    End Sub

    Private Sub TreeNodes_HeaderRightIconClicked(p_e As MouseEventArgs) Handles treeNodes.HeaderRightIconClicked
        If _busy OrElse CustomPopup.ClosedJustNow Then Return
        Dim anchor = treeNodes.HeaderRightIconRect
        If anchor.IsEmpty Then Return
        Dim items As New List(Of CustomPopupItem) From {
            New CustomPopupItem(ShowHiddenKey, "Afișează doar elementele &ascunse") With {.Checked = Not _visibilityFilter.GetValueOrDefault(True)},
            New CustomPopupItem(ShowActiveKey, "Afișează doar elementele ac&tive") With {.Checked = _visibilityFilter.GetValueOrDefault(False)}}
        Dim menu As New CustomPopup(items)
        AddHandler menu.ItemClicked, AddressOf TreeOptions_ItemClicked
        menu.ShowBelow(treeNodes, anchor)
    End Sub

    Private Sub TreeOptions_ItemClicked(p_sender As Object, p_e As CustomPopupItemEventArgs)
        If _busy OrElse Not StageActive() Then Return
        Dim showActive As Boolean = p_e.Item.Key = ShowActiveKey
        If _visibilityFilter.HasValue AndAlso _visibilityFilter.Value = showActive Then
            _visibilityFilter = Nothing
        Else
            _visibilityFilter = showActive
        End If
        RenderTree(_active?.Code)
    End Sub

    Private Sub TreeNodes_NodeDragStarting(p_sender As Object, p_e As TreeDragStartEventArgs) Handles treeNodes.NodeDragStarting
        p_e.Cancel = _busy OrElse p_e.Item.Tag Is Nothing OrElse Not StageActive()
    End Sub

    Private Sub TreeNodes_NodeDragOver(p_sender As Object, p_e As TreeDragOverEventArgs) Handles treeNodes.NodeDragOver
        Dim asChild As Boolean = p_e.Placement = TreeRepositionPlacement.Child
        Dim destination = If(asChild, p_e.Target, p_e.Target.Parent)
        If Not asChild AndAlso Not String.Equals(_nodes(p_e.Target.Key).Parent, destination?.Key, StringComparison.Ordinal) Then
            p_e.Allow = False
            p_e.Motiv = "Selectați din nou nodul după schimbarea părintelui."
            Return
        End If
        If destination Is Nothing OrElse _nodes(destination.Key).HasChildren Then Return
        If Not asChild AndAlso p_e.Sources.All(Function(p_item) _nodes(p_item.Key).Parent = destination.Key) Then Return
        p_e.Allow = False
        p_e.Motiv = "Alegeți o ramură care are copii sau trageți la marginea unui rând."
    End Sub

    Private Sub TreeNodes_NodesRepositioned(p_sender As Object, p_e As TreeRepositionedEventArgs) Handles treeNodes.NodesRepositioned
        Dim parent As String = p_e.NewParent?.Key
        Dim moved = p_e.MovedNodes.Select(Function(p_item) _nodes(p_item.Key)).ToList()
        Dim siblings = OrderedSiblings(parent).Except(moved).ToList()
        Dim index As Integer = siblings.Count
        If p_e.Placement <> TreeRepositionPlacement.Child Then
            index = siblings.IndexOf(_nodes(p_e.Target.Key))
            If index < 0 Then
                RenderTree(_active?.Code)
                Return
            End If
            If p_e.Placement = TreeRepositionPlacement.After Then index += 1
        End If
        siblings.InsertRange(index, moved)
        For Each node In moved
            node.Parent = parent
        Next
        SetSiblingOrders(siblings)
        RenderTree(moved(0).Code)
        lblState.Text = "Modificări nesalvate"
    End Sub

    Private Function OrderedSiblings(p_parent As String) As IOrderedEnumerable(Of SfpNode)
        Return _nodes.Values.Where(Function(p_node) String.Equals(p_node.Parent, p_parent, StringComparison.Ordinal)).
            OrderBy(Function(p_node) p_node.Order)
    End Function

    Private Shared Sub SetSiblingOrders(p_siblings As IList(Of SfpNode))
        For index As Integer = 0 To p_siblings.Count - 1
            p_siblings(index).Order = (index + 1) * 10
        Next
    End Sub

    Private Sub AppendToParent(p_node As SfpNode, p_parent As String)
        Dim siblings = OrderedSiblings(p_parent).Where(Function(p_item) p_item IsNot p_node).ToList()
        Dim lastOrder As Integer = If(siblings.LastOrDefault()?.Order, 0)
        p_node.Parent = p_parent
        If lastOrder <= Integer.MaxValue - 10 Then
            p_node.Order = lastOrder + 10
        Else
            siblings.Add(p_node)
            SetSiblingOrders(siblings)
        End If
    End Sub

    Private Sub TreeNodes_NodeMouseUp(p_node As AdvancedTreeControl.TreeItem, p_e As MouseEventArgs) Handles treeNodes.NodeMouseUp
        If _painting OrElse p_node Is Nothing OrElse p_node IsNot treeNodes.SelectedNode Then Return
        Dim selected = TryCast(p_node.Tag, SfpNode)
        If selected Is _active Then Return
        If Not StageActive() Then
            _painting = True
            Try
                treeNodes.SelectAndReveal(_treeItems(_active.Code))
            Finally
                _painting = False
            End Try
            Return
        End If
        If _treeChanged Then
            RenderTree(selected?.Code)
        Else
            ShowNode(selected)
        End If
    End Sub

    Private Sub ShowNode(p_node As SfpNode)
        _active = p_node
        _painting = True
        Try
            txtCode.Text = If(p_node?.Code, String.Empty)
            txtLabel.Text = If(p_node?.Label, String.Empty)
            txtReport.Text = If(p_node?.Report, String.Empty)
            chkChildren.Checked = p_node IsNot Nothing AndAlso p_node.HasChildren
            chkVisible.Checked = p_node IsNot Nothing AndAlso p_node.Visible
            cmbParent.Items.Clear()
            cmbParent.Items.Add(New ParentChoice(Nothing, "Rădăcină"))
            Dim code As String = p_node?.Code
            For Each candidate In _nodes.Values.OrderBy(Function(p_item) p_item.Label, AdminDataView.RomanianText)
                If Not CanBeParent(code, candidate) Then Continue For
                cmbParent.Items.Add(New ParentChoice(candidate.Code, candidate.Label & "  [" & candidate.Code & "]"))
            Next
            cmbParent.SelectedIndex = 0
            If Not String.IsNullOrEmpty(p_node?.Parent) Then
                Dim selectedParent As Integer = 0
                For index As Integer = 1 To cmbParent.Items.Count - 1
                    If DirectCast(cmbParent.Items(index), ParentChoice).Code <> p_node.Parent Then Continue For
                    selectedParent = index
                    Exit For
                Next
                If selectedParent = 0 Then
                    cmbParent.Items.Add(New ParentChoice(p_node.Parent, p_node.Parent & " (părinte invalid)"))
                    selectedParent = cmbParent.Items.Count - 1
                End If
                cmbParent.SelectedIndex = selectedParent
            End If
            gridOptions.BeginUpdate()
            Try
                gridOptions.ClearRows()
                If p_node IsNot Nothing Then
                    For Each item In p_node.Options
                        Dim row = gridOptions.AddRow()
                        row.Tag = item
                        row("key") = item.Key
                        row("type") = item.Type
                        row("value") = If(item.Type = "DA_NU" AndAlso item.Value = "1", "Da",
                                          If(item.Type = "DA_NU" AndAlso item.Value = "0", "Nu", item.Value))
                    Next
                    AddOptionDraft()
                End If
            Finally
                gridOptions.EndUpdate()
            End Try
        Finally
            _painting = False
        End Try
        UpdateButtons()
    End Sub

    Private Function CanBeParent(p_code As String, p_candidate As SfpNode) As Boolean
        Dim seen As New HashSet(Of String)(StringComparer.Ordinal)
        Dim ancestor = p_candidate
        While ancestor IsNot Nothing
            If ancestor.Code = p_code OrElse Not seen.Add(ancestor.Code) Then Return False
            If ancestor.Parent Is Nothing Then Exit While
            Dim parent As SfpNode = Nothing
            _nodes.TryGetValue(ancestor.Parent, parent)
            ancestor = parent
        End While
        Return p_candidate.HasChildren OrElse p_candidate.Code = _active?.Parent
    End Function

    Private Function StageActive() As Boolean
        If _active Is Nothing Then Return True
        If Not gridOptions.CommitPendingEdit() Then Return False
        Dim label As String = txtLabel.Text.Trim()
        Dim parent As String = TryCast(cmbParent.SelectedItem, ParentChoice)?.Code
        Dim visible As Boolean = chkVisible.Checked
        Dim hasChildren As Boolean = chkChildren.Checked
        _treeChanged = _treeChanged OrElse label <> _active.Label OrElse parent <> _active.Parent OrElse
            visible <> _active.Visible OrElse hasChildren <> _active.HasChildren
        _active.Label = label
        If parent <> _active.Parent Then AppendToParent(_active, parent)
        _active.Visible = visible
        _active.HasChildren = hasChildren
        _active.Report = If(String.IsNullOrWhiteSpace(txtReport.Text), Nothing, txtReport.Text.Trim())
        _active.Options = gridOptions.Rows.Where(Function(p_row) Not p_row.IsDraft).Select(Function(p_row)
            Dim kind As String = Convert.ToString(p_row("type"), CultureInfo.InvariantCulture)
            Dim value As String = Convert.ToString(p_row("value"), CultureInfo.InvariantCulture).Trim()
            If kind = "DA_NU" AndAlso String.Equals(value, "Da", StringComparison.OrdinalIgnoreCase) Then value = "1"
            If kind = "DA_NU" AndAlso String.Equals(value, "Nu", StringComparison.OrdinalIgnoreCase) Then value = "0"
            Return New SfpOption With {.Key = Convert.ToString(p_row("key"), CultureInfo.InvariantCulture).Trim().ToUpperInvariant(),
                                       .Type = kind, .Value = value}
        End Function).OrderBy(Function(p_option) p_option.Key, StringComparer.Ordinal).ToList()
        Return True
    End Function

    Private Sub BtnAddNode_Click(p_sender As Object, p_e As EventArgs) Handles btnAddNode.Click
        If _busy OrElse Not StageActive() Then Return
        Dim code As String = txtNewCode.Text.Trim().ToUpperInvariant()
        If Not NodeCode.IsMatch(code) OrElse _nodes.ContainsKey(code) Then
            KBotMessage.Show("Introduceți un cod unic de nod, cu litere, cifre sau _.", CatalogName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim parent As String = If(_active?.HasChildren = True, _active.Code, _active?.Parent)
        Dim node As New SfpNode With {.Code = code, .Label = code, .Visible = True}
        AppendToParent(node, parent)
        _nodes.Add(code, node)
        If _visibilityFilter.HasValue AndAlso Not _visibilityFilter.Value Then _visibilityFilter = True
        txtNewCode.Text = String.Empty
        RenderTree(code)
        txtLabel.Focus()
    End Sub

    Private Sub AddOptionDraft()
        gridOptions.AddRow().IsDraft = True
    End Sub

    Private Sub GridOptions_CellFormatting(p_sender As Object, p_e As KBotCellFormattingEventArgs) Handles gridOptions.CellFormatting
        If p_e.ColumnKey <> DeleteOptionKey OrElse Not p_e.Row.IsDraft Then Return
        p_e.Enabled = False
        p_e.HideButton = True
    End Sub

    Private Sub GridOptions_ButtonClick(p_sender As Object, p_e As KBotButtonClickEventArgs) Handles gridOptions.ButtonClick
        If p_e.ColumnKey <> DeleteOptionKey OrElse Not gridOptions.CommitPendingEdit() Then Return
        If Not gridOptions.Rows(p_e.RowIndex).IsDraft Then gridOptions.RemoveRowAt(p_e.RowIndex)
    End Sub

    Private Sub GridOptions_RowCancelRequested(p_sender As Object, p_e As KBotRowCancelEventArgs) Handles gridOptions.RowCancelRequested
        Dim row = gridOptions.Rows(p_e.RowIndex)
        If row.IsDraft OrElse row.Tag IsNot Nothing Then Return
        p_e.Handled = True
        gridOptions.RemoveRowAt(p_e.RowIndex)
    End Sub

    Private Sub GridOptions_CellValueChanged(p_sender As Object, p_e As KBotCellValueEventArgs) Handles gridOptions.CellValueChanged
        If _painting Then Return
        Dim row = gridOptions.Rows(p_e.RowIndex)
        If p_e.ColumnKey = "key" Then
            Dim format As JsonElement
            Dim key As String = Convert.ToString(row("key"), CultureInfo.InvariantCulture).Trim().ToUpperInvariant()
            If _formats.TryGetValue(key, format) Then row("type") = format(0).GetString()
        End If
        If Not row.IsDraft OrElse String.IsNullOrWhiteSpace(Convert.ToString(p_e.NewValue, CultureInfo.InvariantCulture)) Then Return
        gridOptions.BeginUpdate()
        Try
            If row("type") Is Nothing Then row("type") = "TEXT"
            row.IsDraft = False
            AddOptionDraft()
        Finally
            gridOptions.EndUpdate()
        End Try
    End Sub

    Private Sub GridOptions_ComboItemsRequested(p_sender As Object, p_e As KBotComboItemsEventArgs) Handles gridOptions.ComboItemsRequested
        If p_e.ColumnKey <> "value" Then Return
        Dim row = gridOptions.Rows(p_e.RowIndex)
        Dim kind As String = Convert.ToString(row("type"), CultureInfo.InvariantCulture)
        If kind = "DA_NU" Then
            p_e.Items = New Object() {"Da", "Nu"}
            Return
        End If
        Dim format As JsonElement
        Dim key As String = Convert.ToString(row("key"), CultureInfo.InvariantCulture).Trim().ToUpperInvariant()
        If _formats.TryGetValue(key, format) Then
            p_e.Items = format(1).EnumerateArray().Select(Function(p_value) CObj(p_value.GetString())).ToList()
        End If
    End Sub

    Private Function ChangedNodes() As List(Of SfpNode)
        Return _nodes.Values.Where(Function(p_node)
            Dim prior As String = Nothing
            Return Not _baseline.TryGetValue(p_node.Code, prior) OrElse prior <> JsonSerializer.Serialize(p_node, JsonOptions)
        End Function).ToList()
    End Function

    Private Async Sub BtnSave_Click(p_sender As Object, p_e As EventArgs) Handles btnSave.Click
        If _busy OrElse Not StageActive() Then Return
        Dim edited = ChangedNodes()
        If edited.Count = 0 Then
            lblState.Text = "Catalogul este la zi."
            Return
        End If
        Await RunAsync("VerconSfpView.Save", Async Function()
            Dim snapshot = Await SaveBatchAsync(JsonSerializer.SerializeToUtf8Bytes(edited, JsonOptions))
            ApplySnapshot(snapshot, _active?.Code)
            lblState.Text = "Catalog salvat în AVACONT_COMUN."
        End Function)
    End Sub

    Private Async Function SaveBatchAsync(p_bytes As Byte()) As Task(Of SfpSnapshot)
        If p_bytes.Length <= 75000 Then
            Return Await _context.Client.CallAsync(Of SfpSnapshot)("vercon-sfp-save", "--version", _version,
                                                                 "--payload", Convert.ToBase64String(p_bytes))
        End If
        If p_bytes.Length > 2000000 Then Throw New AdminException("Lotul catalogului depășește 2 MB.")
        Dim remotePath As String = "/tmp/kbot-vercon-sfp-" & Guid.NewGuid().ToString("N") & ".json"
        Dim snapshot As SfpSnapshot = Nothing
        Dim failure As Exception = Nothing
        Try
            Await _context.Client.UploadBytesAsync(p_bytes, remotePath)
            snapshot = Await _context.Client.CallAsync(Of SfpSnapshot)("vercon-sfp-save", "--version", _version, "--payload-file", remotePath)
        Catch ex As Exception
            failure = ex
        End Try
        Try
            Await _context.Client.DeleteRemoteAsync(remotePath)
        Catch ex As Exception
            GlobalErrorLog.Write("VerconSfpView.SaveBatchAsync.Cleanup", ex)
        End Try
        If failure IsNot Nothing Then Throw New AdminException(failure.Message, failure)
        Return snapshot
    End Function

    Friend Function CanDiscard() As Boolean
        Return StageActive() AndAlso (ChangedNodes().Count = 0 OrElse
            UiRun.Confirm("Renunțați la modificările nesalvate ale catalogului?", CatalogName))
    End Function

    Private Async Function RunAsync(p_source As String, p_action As Func(Of Task)) As Task
        _busy = True
        UpdateButtons()
        Try
            Await UiRun.Guard(p_source, _context, p_action)
        Finally
            _busy = False
            UpdateButtons()
        End Try
    End Function

    Private Sub UpdateButtons()
        Dim loaded As Boolean = Not _busy AndAlso _version.Length > 0
        treeNodes.Enabled = loaded
        tlyDetails.Enabled = loaded AndAlso _active IsNot Nothing
        btnSave.Enabled = loaded
        btnAddNode.Enabled = loaded
        txtNewCode.Enabled = loaded
        btnRead.Enabled = Not _busy
    End Sub

    Friend NotInheritable Class ParentChoice
        Public ReadOnly Property Code As String
        Private ReadOnly _caption As String

        Public Sub New(p_code As String, p_caption As String)
            Code = p_code
            _caption = p_caption
        End Sub

        Public Overrides Function ToString() As String
            Return _caption
        End Function
    End Class

    Friend NotInheritable Class SfpSnapshot
        Public Property Version As String
        Public Property Nodes As List(Of SfpNode)
        Public Property ValueTypes As List(Of String)
        Public Property OptionFormats As Dictionary(Of String, JsonElement)
    End Class

    Friend NotInheritable Class SfpNode
        Public Property Code As String
        Public Property Parent As String
        Public Property Label As String
        Public Property Order As Integer
        Public Property HasChildren As Boolean
        Public Property Report As String
        Public Property Visible As Boolean
        Public Property Options As New List(Of SfpOption)()
    End Class

    Friend NotInheritable Class SfpOption
        Public Property Key As String
        Public Property Type As String
        Public Property Value As String
    End Class
End Class
