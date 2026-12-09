Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slices OP01-01 / OP02-01 -- the tree of the orders of the «Ordine de plata» window (it replaced the grid of the list; since OP02-01 it stands in the window, beside the page, which
''' holds only the data). Root «Toate OPurile»; under it the months (newest first), each with its orders newest first; or, from the options of the header, the suppliers (alphabetically)
''' with their orders newest first. The total of every group is the figure at the right of its row. The search bar of the tree finds an order by its number / date or by its
''' beneficiary. The node of an order has its own menu (right click): «Modifica» and «Sterge» (the latter only while the order is not locked).
''' The tree shows ONE kind of beneficiary at a time (suppliers by default; scholarships, salaries or transport from the options of the header): the options are exclusive,
''' the kind in force is not offered again and the tree holds only its orders, never «all of them». The kind is the order's own (TZ_OPuri.Tip).
''' The list comes from the page (<see cref="OpuriPage.ListRead"/>); the tree says which order it selected and asks the page to show it.
''' </summary>
Partial Public Class OpuriForm

    Private Const RootKey As String = "R"
    Private Const MenuGroupBySupplier As String = "grupeaza_furnizori"
    Private Const MenuKindPrefix As String = "tip_"
    Private Const MenuModify As String = "modifica_op"
    Private Const MenuDelete As String = "sterge_op"

    Private _lines As IReadOnlyList(Of OpuriLinie) = New List(Of OpuriLinie)()
    Private _groupBySupplier As Boolean
    ' The kind of beneficiary shown: F suppliers (the default), B scholarships, S salaries, T transport.
    Private _kind As String = "F"
    Private Shared ReadOnly Kinds As String() = {"F", "B", "S", "T"}
    Private ReadOnly _nodeOf As New Dictionary(Of Integer, AdvancedTreeControl.TreeItem)()
    ' True while the tree is being built: its own events are not the operator's.
    Private _building As Boolean

    Private Sub ClearTree()
        treeOpuri.Clear()
        _nodeOf.Clear()
        _lines = New List(Of OpuriLinie)()
    End Sub

    ' ── Events of the page ──────────────────────────────────────────────────────

    ' The page is bound again (another subunit): what the tree held goes away.
    Private Sub Page_ListCleared(sender As Object, e As EventArgs) Handles pageCodBare.ListCleared
        Try
            ClearTree()
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.Page_ListCleared", ex)
        End Try
    End Sub

    ' The list was read: the tree is built and the order selected is handed back to the page. Risky boundary of the page's read: logs and rethrows.
    Private Sub Page_ListRead(sender As Object, e As OpuriListEventArgs) Handles pageCodBare.ListRead
        Try
            If e.ResetKind Then _kind = "F"
            e.Selected = BuildTree(e.Lines, e.SelectId)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.Page_ListRead", ex)
            Throw
        End Try
    End Sub

    ' ── Building ────────────────────────────────────────────────────────────────

    ''' <summary>Puts the orders in the tree and selects the one with this id (0 or not found = the first one of the tree); returns it.</summary>
    Private Function BuildTree(k_all As IReadOnlyList(Of OpuriLinie), k_selectId As Integer) As OpuriLinie
        _building = True
        Try
            ClearTree()
            _lines = k_all
            Dim k_orders As List(Of OpuriLinie) = k_all.Where(Function(k_o) String.Equals(k_o.Tip, _kind, StringComparison.OrdinalIgnoreCase)).ToList()
            treeOpuri.HeaderCaption = " OPURI - " & KindName(_kind).ToUpper(CultureInfo.GetCultureInfo("ro-RO"))
            Dim k_folder As Image = My.Resources.Resources.folder_open
            Dim k_card As Image = My.Resources.Resources.credit_card
            Dim k_root As AdvancedTreeControl.TreeItem = treeOpuri.AddItem(
                RootKey, "Toate OPurile" & FigureSuffix(k_orders.Sum(Function(k_o) k_o.Valoare)),
                pLeftIconClosed:=k_folder, pLeftIconOpen:=k_folder, pExpanded:=True)
            k_root.Bold = True
            If _groupBySupplier Then
                BuildBySupplier(k_root, k_orders, k_folder, k_card)
            Else
                BuildByMonth(k_root, k_orders, k_folder, k_card)
            End If
            Dim k_target As OpuriLinie = Nothing
            If k_selectId > 0 Then k_target = k_orders.FirstOrDefault(Function(k_o) k_o.IdOP = k_selectId)
            If k_target Is Nothing Then k_target = FirstLeaf(k_root)
            If k_target IsNot Nothing Then
                Dim k_node As AdvancedTreeControl.TreeItem = Nothing
                If _nodeOf.TryGetValue(k_target.IdOP, k_node) Then treeOpuri.SelectAndReveal(k_node)
            End If
            treeOpuri.Invalidate()
            Return k_target
        Finally
            _building = False
        End Try
    End Function

    Private Shared Function KindName(k_kind As String) As String
        Select Case k_kind
            Case "B"
                Return "Burse"
            Case "S"
                Return "Salarii"
            Case "T"
                Return "Transport"
            Case Else
                Return "Furnizori"
        End Select
    End Function

    ' The months, newest first; an order sits under the month of its date.
    Private Sub BuildByMonth(k_root As AdvancedTreeControl.TreeItem, k_orders As IReadOnlyList(Of OpuriLinie), k_folder As Image, k_card As Image)
        Dim k_ro As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")
        Dim k_months = k_orders.GroupBy(Function(k_o) New Date(k_o.DataOP.GetValueOrDefault().Year, k_o.DataOP.GetValueOrDefault().Month, 1)).
                                OrderByDescending(Function(k_g) k_g.Key)
        For Each k_month In k_months
            Dim k_name As String = k_ro.DateTimeFormat.GetMonthName(k_month.Key.Month)
            If k_name.Length > 0 Then k_name = Char.ToUpper(k_name(0), k_ro) & k_name.Substring(1)
            Dim k_node As AdvancedTreeControl.TreeItem = treeOpuri.AddItem(
                "M|" & k_month.Key.ToString("yyyyMM", CultureInfo.InvariantCulture), k_name & FigureSuffix(k_month.Sum(Function(k_o) k_o.Valoare)), k_root,
                pLeftIconClosed:=k_folder, pLeftIconOpen:=k_folder)
            For Each k_o As OpuriLinie In Newest(k_month)
                AddLeaf(k_node, k_o, k_card)
            Next
        Next
    End Sub

    ' The suppliers (beneficiaries) alphabetically; an order sits under its beneficiary.
    Private Sub BuildBySupplier(k_root As AdvancedTreeControl.TreeItem, k_orders As IReadOnlyList(Of OpuriLinie), k_folder As Image, k_card As Image)
        Dim k_comparer As StringComparer = StringComparer.Create(CultureInfo.GetCultureInfo("ro-RO"), True)
        Dim k_groups = k_orders.GroupBy(Function(k_o) If(k_o.IdPartener.HasValue, "P" & k_o.IdPartener.Value.ToString(CultureInfo.InvariantCulture), "N" & k_o.DenPartener)).
                                Select(Function(k_g) New With {.Id = k_g.Key, .Name = k_g.First().DenPartener, .Orders = k_g.ToList()}).
                                OrderBy(Function(k_g) k_g.Name, k_comparer)
        For Each k_group In k_groups
            Dim k_name As String = If(String.IsNullOrWhiteSpace(k_group.Name), "(fără beneficiar)", k_group.Name)
            Dim k_node As AdvancedTreeControl.TreeItem = treeOpuri.AddItem(
                "F|" & k_group.Id, Escape(k_name) & FigureSuffix(k_group.Orders.Sum(Function(k_o) k_o.Valoare)), k_root,
                pLeftIconClosed:=k_folder, pLeftIconOpen:=k_folder)
            For Each k_o As OpuriLinie In Newest(k_group.Orders)
                AddLeaf(k_node, k_o, k_card)
            Next
        Next
    End Sub

    ' Newest first: by date, then by number, then by id.
    Private Shared Function Newest(k_orders As IEnumerable(Of OpuriLinie)) As IEnumerable(Of OpuriLinie)
        Return k_orders.OrderByDescending(Function(k_o) k_o.DataOP.GetValueOrDefault()).
                        ThenByDescending(Function(k_o) k_o.NrOP).
                        ThenByDescending(Function(k_o) k_o.IdOP)
    End Function

    ' «number / date» and the value at the right; the order of a leaf is known by its number and date, no word before them.
    Private Sub AddLeaf(k_parent As AdvancedTreeControl.TreeItem, k_order As OpuriLinie, k_card As Image)
        Dim k_date As String = If(k_order.DataOP.HasValue, k_order.DataOP.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), String.Empty)
        Dim k_node As AdvancedTreeControl.TreeItem = treeOpuri.AddItem(
            "O|" & k_order.IdOP.ToString(CultureInfo.InvariantCulture),
            $"{k_order.NrOP.ToString(CultureInfo.InvariantCulture)} / {k_date}" & FigureSuffix(k_order.Valoare), k_parent,
            pLeftIconClosed:=k_card, pLeftIconOpen:=k_card)
        k_node.Tag = k_order
        ' the search finds the order by its beneficiary too
        k_node.SearchExtra = k_order.DenPartener
        k_node.Tooltip = If(String.IsNullOrWhiteSpace(k_order.DenPartener), String.Empty, k_order.DenPartener) &
                         If(k_order.Blocat, If(String.IsNullOrWhiteSpace(k_order.DenPartener), String.Empty, vbLf) & "Ordin blocat: nu se mai modifică.", String.Empty)
        _nodeOf(k_order.IdOP) = k_node
    End Sub

    ' The first order of the tree in screen order.
    Private Shared Function FirstLeaf(k_node As AdvancedTreeControl.TreeItem) As OpuriLinie
        Dim k_line As OpuriLinie = TryCast(k_node.Tag, OpuriLinie)
        If k_line IsNot Nothing Then Return k_line
        For Each k_child As AdvancedTreeControl.TreeItem In k_node.Children
            Dim k_found As OpuriLinie = FirstLeaf(k_child)
            If k_found IsNot Nothing Then Return k_found
        Next
        Return Nothing
    End Function

    ' « ~~~ ~~~ figure »: the tree keeps a THIRD «~~~» part at the right edge of the row, right-aligned (slice 0126-01); the middle part stays empty.
    Private Shared Function FigureSuffix(k_value As Decimal) As String
        Return "~~~~~~" & k_value.ToString("N2", CultureInfo.CurrentCulture)
    End Function

    ' The tree reads «<» as the start of its markup and «~~~» as a separator; names are plain text.
    Private Shared Function Escape(k_text As String) As String
        Return If(k_text, String.Empty).Replace("<", "‹").Replace(">", "›").Replace("~~~", "~ ~ ~")
    End Function

    ' ── Choosing an order ───────────────────────────────────────────────────────

    ' UI boundary (tree event): a click on an order shows it (and takes the PDF away); a right click shows its menu. A click on a month / supplier only opens or closes it (the tree does that).
    Private Async Sub TreeOpuri_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles treeOpuri.NodeMouseUp
        Try
            If k_node Is Nothing OrElse _building OrElse _session Is Nothing OrElse Not pageCodBare.CanPick Then Return
            Dim k_line As OpuriLinie = TryCast(k_node.Tag, OpuriLinie)
            If k_line Is Nothing Then Return
            If e.Button <> MouseButtons.Left AndAlso e.Button <> MouseButtons.Right Then Return
            HidePdf()
            treeOpuri.SelectAndReveal(k_node)
            Await pageCodBare.ShowOrderAsync(k_line).ConfigureAwait(True)
            If e.Button = MouseButtons.Right Then ShowNodeMenu(k_line)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.TreeOpuri_NodeMouseUp", ex)
        End Try
    End Sub

    ' ── The menu of the node ────────────────────────────────────────────────────

    Private Sub ShowNodeMenu(k_line As OpuriLinie)
        If pageCodBare.IsWorking Then Return
        Dim k_rows As New List(Of CustomPopupItem) From {
            New CustomPopupItem(MenuModify, "&Modifică", My.Resources.Resources.Papirus_Team_Papirus_Apps_Accessories_text_editor_512_resized)}
        ' a locked order has no delete (the server refuses it anyway)
        If Not k_line.Blocat Then
            k_rows.Add(New CustomPopupItem(MenuDelete, "&Șterge", My.Resources.Resources.Everaldo_Crystal_Clear_Action_cancel_128_resized))
        End If
        ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
        Dim k_menu As New CustomPopup(k_rows)
        AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) NodeMenu_ItemClicked(k_line, k_args.Item.Key)
        k_menu.ShowAtCursor(treeOpuri)
    End Sub

    ' UI boundary (menu click).
    Private Async Sub NodeMenu_ItemClicked(k_line As OpuriLinie, k_key As String)
        Try
            If pageCodBare.IsWorking OrElse pageCodBare.IsEditing Then Return
            If String.Equals(k_key, MenuModify, StringComparison.Ordinal) Then
                HidePdf()
                Await pageCodBare.ModifyOrderAsync(k_line).ConfigureAwait(True)
            ElseIf String.Equals(k_key, MenuDelete, StringComparison.Ordinal) Then
                HidePdf()
                Await pageCodBare.DeleteOrderAsync(k_line).ConfigureAwait(True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.NodeMenu_ItemClicked", ex)
        End Try
    End Sub

    ' ── The options of the tree (the right icon of its header) ──────────────────

    ' UI boundary: the right icon of the header opens the options under it: the kind of beneficiary (the ones that are not shown now) and «Grupeaza dupa furnizori».
    Private Sub TreeOpuri_HeaderRightIconClicked(e As MouseEventArgs) Handles treeOpuri.HeaderRightIconClicked
        Try
            ' A second press on the icon CLOSES the menu (the press already closed it, so without this guard it would reopen at once).
            If CustomPopup.ClosedJustNow OrElse _session Is Nothing OrElse Not pageCodBare.CanPick Then Return
            Dim k_anchor As Rectangle = treeOpuri.HeaderRightIconRect
            If k_anchor.IsEmpty Then Return
            Dim k_rows As New List(Of CustomPopupItem)()
            For Each k_kind As String In Kinds
                If Not String.Equals(k_kind, _kind, StringComparison.Ordinal) Then
                    k_rows.Add(New CustomPopupItem(MenuKindPrefix & k_kind, "Arată beneficiari " & KindName(k_kind), My.Resources.Resources.folder_open))
                End If
            Next
            k_rows.Add(CustomPopupItem.Separator())
            k_rows.Add(New CustomPopupItem(MenuGroupBySupplier, "Grupează după &furnizori", My.Resources.Resources.folder_open) With {.Checked = _groupBySupplier})
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_rows)
            AddHandler k_menu.ItemClicked, AddressOf TreeMenu_ItemClicked
            k_menu.ShowBelow(treeOpuri, k_anchor)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.TreeOpuri_HeaderRightIconClicked", ex)
        End Try
    End Sub

    ' UI boundary (menu click): the tree is built again (in the other grouping, or for the other kind of beneficiary); the order on screen stays selected when it is still there.
    Private Async Sub TreeMenu_ItemClicked(sender As Object, e As CustomPopupItemEventArgs)
        Try
            If pageCodBare.IsEditing Then Return
            If String.Equals(e.Item.Key, MenuGroupBySupplier, StringComparison.Ordinal) Then
                _groupBySupplier = Not _groupBySupplier
            ElseIf e.Item.Key.StartsWith(MenuKindPrefix, StringComparison.Ordinal) Then
                _kind = e.Item.Key.Substring(MenuKindPrefix.Length)
            Else
                Return
            End If
            HidePdf()
            Dim k_current As OpuriLinie = pageCodBare.CurrentOrder
            Dim k_target As OpuriLinie = BuildTree(_lines, If(k_current Is Nothing, 0, k_current.IdOP))
            If k_target Is Nothing Then
                pageCodBare.ClearOrder()
            Else
                Await pageCodBare.ShowOrderAsync(k_target).ConfigureAwait(True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.TreeMenu_ItemClicked", ex)
        End Try
    End Sub

End Class
