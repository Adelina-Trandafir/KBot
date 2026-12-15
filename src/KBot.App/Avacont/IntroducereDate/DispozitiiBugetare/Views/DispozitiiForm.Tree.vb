Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' Slice DISP-06 -- the tree: root «Toate», then month / year (newest first), then number / date. The header button chooses between the two lists, which
' exclude each other: the new orders (from the statements) and the existing ones.
Partial Public Class DispozitiiForm

    Private Const MenuNew As String = "noi"
    Private Const MenuExisting As String = "existente"

    ' True while the tree is being built: its own events are not the operator's.
    Private _building As Boolean

    Private Sub ClearTree()
        treeDisp.Clear()
        _rows = New List(Of DispozitieRand)()
        _found = New List(Of DispozitieNoua)()
    End Sub

    ' Builds the tree from the list in memory and returns the node to show (the one of k_selectId, else the first), or Nothing for an empty list.
    Private Function BuildTree(k_selectId As Integer) As AdvancedTreeControl.TreeItem
        _building = True
        Try
            treeDisp.Clear()
            treeDisp.HeaderCaption = If(_listKind = ListKind.Existing, " DISPOZIȚII EXISTENTE", " DISPOZIȚII NOI")
            Dim k_folder As Image = My.Resources.Resources.folder_open
            Dim k_card As Image = My.Resources.Resources.credit_card
            Dim k_root As AdvancedTreeControl.TreeItem = treeDisp.AddItem("R", "Toate", pLeftIconClosed:=k_folder, pLeftIconOpen:=k_folder, pExpanded:=True)
            k_root.Bold = True
            Dim k_leaves As New List(Of (Number As String, When_ As Date, Key As String, Item As Object, Id As Integer))()
            If _listKind = ListKind.Existing Then
                For Each k_r As DispozitieRand In _rows
                    k_leaves.Add((k_r.Numar, k_r.Data.GetValueOrDefault(), "D|" & k_r.IdDisp.ToString(CultureInfo.InvariantCulture), k_r, k_r.IdDisp))
                Next
            Else
                For k_i As Integer = 0 To _found.Count - 1
                    k_leaves.Add((_found(k_i).Numar, _found(k_i).Data.GetValueOrDefault(), "N|" & k_i.ToString(CultureInfo.InvariantCulture), _found(k_i), 0))
                Next
            End If
            Dim k_target As AdvancedTreeControl.TreeItem = Nothing
            Dim k_first As AdvancedTreeControl.TreeItem = Nothing
            For Each k_month In k_leaves.GroupBy(Function(k_l) New Date(k_l.When_.Year, k_l.When_.Month, 1)).OrderByDescending(Function(k_g) k_g.Key)
                Dim k_node As AdvancedTreeControl.TreeItem = treeDisp.AddItem(
                    "M|" & k_month.Key.ToString("yyyyMM", CultureInfo.InvariantCulture), k_month.Key.ToString("MM'/'yyyy", CultureInfo.InvariantCulture), k_root,
                    pLeftIconClosed:=k_folder, pLeftIconOpen:=k_folder, pExpanded:=k_first Is Nothing)
                For Each k_leaf In k_month.OrderByDescending(Function(k_l) k_l.When_).ThenByDescending(Function(k_l) k_l.Id)
                    Dim k_child As AdvancedTreeControl.TreeItem = treeDisp.AddItem(
                        k_leaf.Key, PlainText(k_leaf.Number) & " / " & k_leaf.When_.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), k_node,
                        pLeftIconClosed:=k_card, pLeftIconOpen:=k_card)
                    k_child.Tag = k_leaf.Item
                    If k_first Is Nothing Then k_first = k_child
                    If k_selectId > 0 AndAlso k_leaf.Id = k_selectId Then k_target = k_child
                Next
            Next
            If k_target Is Nothing Then k_target = k_first
            If k_target IsNot Nothing Then treeDisp.SelectAndReveal(k_target)
            treeDisp.Invalidate()
            Return k_target
        Finally
            _building = False
        End Try
    End Function

    ' The tree reads «<» as the start of its markup and «~~~» as a separator; numbers are plain text.
    Private Shared Function PlainText(k_text As String) As String
        Return If(k_text, String.Empty).Replace("<", "‹").Replace(">", "›").Replace("~~~", "~ ~ ~")
    End Function

    Private Async Function ShowNodeAsync(k_node As AdvancedTreeControl.TreeItem) As Task
        Dim k_row As DispozitieRand = TryCast(k_node.Tag, DispozitieRand)
        If k_row IsNot Nothing Then
            Await ShowExistingAsync(k_row.IdDisp).ConfigureAwait(True)
            Return
        End If
        Dim k_found As DispozitieNoua = TryCast(k_node.Tag, DispozitieNoua)
        If k_found IsNot Nothing Then ShowFound(k_found)
    End Function

    ' UI boundary (tree event): a click on an order shows it. A click on a month only opens or closes it (the tree does that).
    Private Async Sub TreeDisp_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles treeDisp.NodeMouseUp
        Try
            If k_node Is Nothing OrElse k_node.Tag Is Nothing OrElse _building OrElse _busy OrElse _mode <> PageMode.View OrElse e.Button <> MouseButtons.Left Then Return
            treeDisp.SelectAndReveal(k_node)
            Await ShowNodeAsync(k_node).ConfigureAwait(True)
            RaiseRibbon()
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.TreeDisp_NodeMouseUp", ex)
        End Try
    End Sub

    ' UI boundary (tree event): the two lists, one of them in force.
    Private Sub TreeDisp_HeaderRightIconClicked(e As MouseEventArgs) Handles treeDisp.HeaderRightIconClicked
        Try
            ' A second press on the icon CLOSES the menu (the press already closed it, so without this guard it would reopen at once).
            If CustomPopup.ClosedJustNow OrElse _session Is Nothing OrElse _busy OrElse _mode <> PageMode.View Then Return
            Dim k_anchor As Rectangle = treeDisp.HeaderRightIconRect
            If k_anchor.IsEmpty Then Return
            Dim k_items As New List(Of CustomPopupItem) From {
                New CustomPopupItem(MenuNew, "Dispoziții &noi (din extrase)", My.Resources.Resources.folder_open) With {.Checked = _listKind = ListKind.Found},
                New CustomPopupItem(MenuExisting, "Dispoziții &existente", My.Resources.Resources.folder_open) With {.Checked = _listKind = ListKind.Existing}}
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_items)
            AddHandler k_menu.ItemClicked, AddressOf ListMenu_ItemClicked
            k_menu.ShowBelow(treeDisp, k_anchor)
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.TreeDisp_HeaderRightIconClicked", ex)
        End Try
    End Sub

    ' UI boundary (menu click).
    Private Async Sub ListMenu_ItemClicked(sender As Object, e As CustomPopupItemEventArgs)
        Try
            If _busy OrElse _mode <> PageMode.View Then Return
            Dim k_kind As ListKind = If(String.Equals(e.Item.Key, MenuNew, StringComparison.Ordinal), ListKind.Found, ListKind.Existing)
            If k_kind = _listKind Then Return
            _listKind = k_kind
            Await ReloadAsync(0).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.ListMenu_ItemClicked", ex)
        End Try
    End Sub

End Class
