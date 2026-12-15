Option Strict On
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice AV01-20: the buttons of the page in the ribbon. «Adauga» on a node of the tree, «Modifica» on an operation, «Salveaza» and «Renunta»
' while something is open for typing or waits to be saved.
Partial Public Class SablonOperatiiView

    Public Event RibbonStateChanged As EventHandler Implements ISablonRibbonPage.RibbonStateChanged

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this page takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        Dim k_leaf As SablonOperatieInfo = SelectedTemplate()
        SablonRibbon.Answer(e, _loaded, _busy, CanAddHere(), k_leaf IsNot Nothing,
                            _editing AndAlso k_leaf Is _current,
                            _editing OrElse _changed.Count > 0 OrElse _deleted.Count > 0)
    End Sub

    ' The operation the tree has selected; Nothing on any other node.
    Private Function SelectedTemplate() As SablonOperatieInfo
        Dim k_node As AdvancedTreeControl.TreeItem = tree.SelectedNode
        Dim k_template As SablonOperatieInfo = TryCast(k_node?.Tag, SablonOperatieInfo)
        If k_template Is Nothing Then Return Nothing
        Dim k_own As AdvancedTreeControl.TreeItem = Nothing
        Return If(_nodeOf.TryGetValue(k_template, k_own) AndAlso k_own Is k_node, k_template, Nothing)
    End Function

    ' Type M: the selected node is one that carries the «+». Type A: its only node is the first row (which adds on a click, so it does not stay
    ' selected): «Adauga» stands whenever no operation is selected.
    ' Slice 0113-07: with «Toate» type A has a root per subunit (no first row that adds): «Adauga» stands on any selected node, and adds to the subunit of that node.
    Private Function CanAddHere() As Boolean
        If Not IsTypeM() Then
            If ToateMode() Then Return tree.SelectedNode IsNot Nothing
            Return SelectedTemplate() Is Nothing
        End If
        Dim k_node As AdvancedTreeControl.TreeItem = tree.SelectedNode
        Return k_node IsNot Nothing AndAlso _addTargets.ContainsKey(k_node)
    End Function

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Add(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.AddClicked
        Try
            If IsTypeM() Then
                AddUnderNode(tree.SelectedNode)
            Else
                UseRootOf(tree.SelectedNode)   ' slice 0113-07: with «Toate», the subunit of the selected node
                AddTemplate(String.Empty)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SablonOperatiiView.Actions_Add", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Modify(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.ModifyClicked
        Try
            OperationMenu_ItemClicked(SelectedTemplate(), MenuModify)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonOperatiiView.Actions_Modify", ex)
        End Try
    End Sub

    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        SaveFromRibbon()
    End Sub

    Private Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.DiscardClicked
        DiscardFromRibbon()
    End Sub

    ' The «+» of a classification node: the new operation goes under its key; a node that stands for several chapters asks which one.
    Private Sub AddUnderNode(k_node As AdvancedTreeControl.TreeItem)
        Dim k_keys As List(Of String) = Nothing
        If k_node Is Nothing OrElse Not _addTargets.TryGetValue(k_node, k_keys) OrElse k_keys.Count = 0 Then Return
        UseRootOf(k_node)   ' slice 0113-07: with «Toate», the new operation belongs to the subunit the node hangs under
        If k_keys.Count = 1 Then
            AddTemplate(k_keys(0))
            Return
        End If
        ' One node stands for several chapters: the operator says which classification gets the operation.
        Dim k_rows As New List(Of CustomPopupItem)()
        For Each k_key As String In k_keys
            k_rows.Add(New CustomPopupItem(MenuPickPrefix & k_key, Escape(k_key).Replace("&", "&&")))
        Next
        Dim k_menu As New CustomPopup(k_rows)
        AddHandler k_menu.ItemClicked, AddressOf PickMenu_ItemClicked
        k_menu.ShowAtCursor(tree)
    End Sub

    Public Sub FlushTyped() Implements ISablonRibbonPage.FlushTyped
        Try
            If Not _loaded OrElse _busy OrElse Not _editing Then Return   ' locked: nothing can be half typed
            gridLinii.CommitPendingEdit()
            ' The combos keep typed text until they are left.
            CmbCompartiment_Leave(cmbCompartiment, EventArgs.Empty)
            CmbFelOp_Leave(cmbFelOp, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonOperatiiView.FlushTyped", ex)
            Throw
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub SaveFromRibbon()
        Try
            FlushTyped()
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonOperatiiView.SaveFromRibbon", ex)
        End Try
    End Sub

    ' «Renunta»: everything not saved on this page is dropped, after a question when there is something to lose; with nothing typed, the right-hand
    ' side just locks again.
    ' UI boundary: started without await.
    Private Async Sub DiscardFromRibbon()
        Try
            ' A cell that refuses what was typed in it is something to lose too.
            Dim k_accepted As Boolean = gridLinii.CommitPendingEdit()
            FlushTyped()
            If k_accepted AndAlso Not HasPending Then
                ShowTemplate(_current)
                Return
            End If
            If KBotMessage.Show(Me, "Operațiile au modificări nesalvate." & vbLf & "Renunțați la toate?", "Șabloane de operații",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
            Await LoadAsync(_current).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonOperatiiView.DiscardFromRibbon", ex)
        End Try
    End Sub

    ' UI boundary (events of the tree): the buttons follow the selection. «SelectedNodesChanged» is not used: a tree with single selection does
    ' not raise it on a click. The press of a row, its release (the expander) and a released key (the arrows) cover every way of moving.
    Private Sub Tree_SelectionMoved() Handles tree.NodeMouseDown, tree.NodeMouseUp, tree.KeyUp
        Try
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonOperatiiView.Tree_SelectionMoved", ex)
        End Try
    End Sub

End Class
