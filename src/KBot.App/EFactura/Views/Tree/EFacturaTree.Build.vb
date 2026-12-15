Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice 03EF-16: which invoices the tree lists, its shapes and what it writes on a row (moved out of FacturiCumparareView).
Partial Public Class EFacturaTree

    ' ── The tree ────────────────────────────────────────────────────────────────

    ' The invoices the tree shows: all, minus what the header menu filtered out.
    Friend Function ShownItems() As List(Of EFacturaPrimita)
        Dim k_list As IEnumerable(Of EFacturaPrimita) = _items
        ' Slice 01EF-03: the archive is a separate list: the working list has no archived invoice, the archive shows only them.
        If Not _angajamentView Then k_list = k_list.Where(Function(k_x) _archived.ContainsKey(k_x.IdPrimita) = _showArchived)
        If _onlyWithoutOperations Then k_list = k_list.Where(Function(k_x) k_x.NrOperatii = 0)
        If _onlyWithOperations Then k_list = k_list.Where(Function(k_x) k_x.NrOperatii > 0)
        If _onlyWithoutReceptii Then k_list = k_list.Where(Function(k_x) k_x.Receptii.Count = 0)
        If _onlyNew Then k_list = k_list.Where(Function(k_x) _newIds.Contains(k_x.IdPrimita))
        ' Slice 03EF-15: when the sendings could not be read nobody knows which are not sent, so none is listed (the notice says why).
        If _onlyNotSent Then k_list = If(_sendings.Known, k_list.Where(Function(k_x) _sendings.CanBeSent(k_x)), Enumerable.Empty(Of EFacturaPrimita)())
        If InReceptii Then k_list = k_list.Where(Function(k_x) ReceptiiListed(k_x))   ' slice KE21: the view «Recepții» lists by its own filter
        Return k_list.ToList()
    End Function

    ' Slice 0093-08: how many invoices the tree shows, as plain text on the left of its footer. Every filter of the header menu, an archived
    ' invoice and a reload all go through BuildTree, so the number follows them; the search of the tree's header narrows it too (the tree
    ' raises SearchFilterChanged when the search starts, changes or ends). While a search filter is on, only the invoices whose row passes it
    ' count. Romanian plural: «1 factură», «19 facturi», «20 de facturi».
    Private _countedInvoices As List(Of EFacturaPrimita) = New List(Of EFacturaPrimita)()

    Private Sub ShowInvoiceCount(k_shown As List(Of EFacturaPrimita))
        _countedInvoices = k_shown
        Dim k_count As Integer = k_shown.Count
        If tree.SearchFilterActive Then
            k_count = 0
            Dim k_node As AdvancedTreeControl.TreeItem = Nothing
            For Each k_p As EFacturaPrimita In k_shown
                If _nodes.TryGetValue(k_p.IdPrimita, k_node) AndAlso tree.IsShownBySearch(k_node) Then k_count += 1
            Next
        End If
        Dim k_rest As Integer = k_count Mod 100
        Dim k_text As String
        If k_count = 1 Then
            k_text = "1 factură"
        ElseIf k_count > 0 AndAlso (k_rest = 0 OrElse k_rest >= 20) Then
            k_text = $"{k_count.ToString(CultureInfo.InvariantCulture)} de facturi"
        Else
            k_text = $"{k_count.ToString(CultureInfo.InvariantCulture)} facturi"
        End If
        tree.FooterLeftText = k_text
    End Sub

    ''' <summary>
    ''' Rebuilds the tree from <c>_items</c> (less what the header menu filters out). Grouped by date (the default; slice 03EF-12): the root «Toate
    ''' facturile», the months newest first, under a month the days (dd.mm.yyyy, newest first), under a day its invoices, each as «Furnizor - Număr»
    ''' with the value. While the view «Recepții» is on screen the month still holds the suppliers (by tax code, in name order) with their invoices:
    ''' the button of a supplier proposes the links of its invoices. In the view of an angajament there is no supplier or day level: the invoices are
    ''' directly under their month (slice 0114-22).
    ''' Grouped by supplier: the suppliers are the roots, in name order, and their invoices are under them, ascending or descending by
    ''' date. The search of the tree's header narrows it; the tree is not rebuilt when an invoice is opened.
    ''' </summary>
    Private Sub BuildTree(k_selectId As Integer?)
        _treeLoading = True
        Try
            tree.Clear()
            _nodes.Clear()
            _rootNode = Nothing
            Dim k_scheme As ThemeScheme = ThemeManager.Current
            If k_scheme Is Nothing Then Return
            Dim k_palette As ThemePalette = k_scheme.Palette
            Dim k_icon As Image = FacturaIcons.Client(k_palette, tree.LeftIconSize.Width)
            Dim k_shown As List(Of EFacturaPrimita) = ShownItems()
            If _groupBySupplier Then
                BuildSupplierTree(k_shown, k_selectId, k_icon, k_palette)
            Else
                BuildMonthTree(k_shown, k_selectId, k_icon, k_palette)
            End If
            ShowInvoiceCount(k_shown)
            Dim k_node As AdvancedTreeControl.TreeItem = Nothing
            If RootSelected AndAlso _rootNode IsNot Nothing Then
                tree.SelectAndReveal(_rootNode)
            ElseIf k_selectId.HasValue AndAlso _nodes.TryGetValue(k_selectId.Value, k_node) Then
                tree.SelectAndReveal(k_node)
            End If
            RestoreContareTicks()
            RestoreVerconTicks()
            tree.Invalidate()
        Finally
            _treeLoading = False
        End Try
        RaiseEvent Rebuilt()
    End Sub

    Private Sub BuildMonthTree(k_shown As List(Of EFacturaPrimita), k_selectId As Integer?, k_icon As Image, k_palette As ThemePalette)
        Dim k_total As Decimal = k_shown.Sum(Function(k_x) k_x.Total)
        Dim k_root As AdvancedTreeControl.TreeItem = tree.AddItem(
            RootKey, $"Toate facturile~~~{k_total.ToString("N2", _ro)}",
            pLeftIconClosed:=k_icon, pLeftIconOpen:=k_icon, pExpanded:=True)
        k_root.Bold = True
        _rootNode = k_root
        ' The year is left out of a month's name (slice 00EF-40); it comes back only when the list holds more than one year, so two Septembers cannot be mistaken.
        Dim k_severalYears As Boolean = k_shown.Where(Function(k_x) k_x.DataFact.HasValue).Select(Function(k_x) k_x.DataFact.Value.Year).Distinct().Count() > 1
        Dim k_months As IEnumerable(Of IGrouping(Of Integer, EFacturaPrimita)) =
            k_shown.GroupBy(Function(k_x) MonthKey(k_x)).OrderByDescending(Function(k_g) k_g.Key)
        For Each k_group As IGrouping(Of Integer, EFacturaPrimita) In k_months
            Dim k_monthId As String = k_group.Key.ToString(CultureInfo.InvariantCulture)
            Dim k_hasSelected As Boolean = k_selectId.HasValue AndAlso k_group.Any(Function(k_x) k_x.IdPrimita = k_selectId.Value)
            Dim k_sum As Decimal = k_group.Sum(Function(k_x) k_x.Total)
            Dim k_month As AdvancedTreeControl.TreeItem = tree.AddItem(
                "M_" & k_monthId, $"{MonthLabel(k_group.Key, k_severalYears)}~~~{k_sum.ToString("N2", _ro)}", k_root,
                pLeftIconClosed:=k_icon, pLeftIconOpen:=k_icon, pExpanded:=k_hasSelected)
            k_month.Bold = True
            If _angajamentView Then
                AddInvoiceNodes(k_group.OrderByDescending(Function(k_x) k_x.DataFact).ThenByDescending(Function(k_x) k_x.IdPrimita), k_month, k_palette)
                Continue For
            End If
            ' Slice 03EF-16: «Recepții» and «Trimite la Vercon» keep the suppliers under a month (their ticks are by supplier).
            If Not (InReceptii OrElse InVercon) Then
                ' Slice 03EF-12: under a month the days, under a day the invoices as «Furnizor - Număr ~~~ Valoare».
                Dim k_days As IEnumerable(Of IGrouping(Of Date, EFacturaPrimita)) =
                    k_group.GroupBy(Function(k_x) If(k_x.DataFact.HasValue, k_x.DataFact.Value.Date, Date.MinValue)).OrderByDescending(Function(k_g) k_g.Key)
                For Each k_dayGroup As IGrouping(Of Date, EFacturaPrimita) In k_days
                    Dim k_dayHasSelected As Boolean = k_selectId.HasValue AndAlso k_dayGroup.Any(Function(k_x) k_x.IdPrimita = k_selectId.Value)
                    Dim k_daySum As Decimal = k_dayGroup.Sum(Function(k_x) k_x.Total)
                    Dim k_dayLabel As String = If(k_dayGroup.Key = Date.MinValue, "fără dată", k_dayGroup.Key.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture))
                    Dim k_day As AdvancedTreeControl.TreeItem = tree.AddItem(
                        "D_" & k_dayGroup.Key.ToString("yyyyMMdd", CultureInfo.InvariantCulture), $"{k_dayLabel}~~~{k_daySum.ToString("N2", _ro)}", k_month,
                        pLeftIconClosed:=k_icon, pLeftIconOpen:=k_icon, pExpanded:=k_dayHasSelected)
                    AddInvoiceNodes(k_dayGroup.OrderBy(Function(k_x) InvoiceSupplierName(k_x), StringComparer.CurrentCultureIgnoreCase).ThenBy(Function(k_x) k_x.NrFact, StringComparer.CurrentCultureIgnoreCase).ThenBy(Function(k_x) k_x.IdPrimita),
                                    k_day, k_palette, True)
                Next
                Continue For
            End If
            Dim k_suppliers As IEnumerable(Of IGrouping(Of String, EFacturaPrimita)) =
                k_group.GroupBy(Function(k_x) SupplierKey(k_x)).
                        OrderBy(Function(k_g) SupplierName(k_g), StringComparer.CurrentCultureIgnoreCase)
            For Each k_supGroup As IGrouping(Of String, EFacturaPrimita) In k_suppliers
                Dim k_supHasSelected As Boolean = k_selectId.HasValue AndAlso k_supGroup.Any(Function(k_x) k_x.IdPrimita = k_selectId.Value)
                AddSupplierNode(k_supGroup, "S_" & k_monthId & "_" & k_supGroup.Key, k_month, k_supHasSelected, True, k_icon, k_palette)
            Next
        Next
    End Sub

    Private Sub BuildSupplierTree(k_shown As List(Of EFacturaPrimita), k_selectId As Integer?, k_icon As Image, k_palette As ThemePalette)
        Dim k_suppliers As IEnumerable(Of IGrouping(Of String, EFacturaPrimita)) =
            k_shown.GroupBy(Function(k_x) SupplierKey(k_x)).
                    OrderBy(Function(k_g) SupplierName(k_g), StringComparer.CurrentCultureIgnoreCase)
        For Each k_supGroup As IGrouping(Of String, EFacturaPrimita) In k_suppliers
            Dim k_supHasSelected As Boolean = k_selectId.HasValue AndAlso k_supGroup.Any(Function(k_x) k_x.IdPrimita = k_selectId.Value)
            AddSupplierNode(k_supGroup, "S_" & k_supGroup.Key, Nothing, k_supHasSelected, False, k_icon, k_palette)
        Next
    End Sub

    ' A supplier row and its invoices. Under a month the invoices are newest first; with the supplier as the root they follow the
    ' operator's choice (ascending / descending by date).
    Private Sub AddSupplierNode(k_supGroup As IGrouping(Of String, EFacturaPrimita), k_key As String,
                                k_parent As AdvancedTreeControl.TreeItem, k_expanded As Boolean, k_underMonth As Boolean,
                                k_icon As Image, k_palette As ThemePalette)
        Dim k_showSupplierName As Boolean = k_underMonth OrElse Not (_angajamentView AndAlso _singleAssociatedSupplier)
        Dim k_caption As String = If(k_showSupplierName, SupplierName(k_supGroup), "Total facturi")
        Dim k_supSum As Decimal = k_supGroup.Sum(Function(k_x) k_x.Total)
        Dim k_supplier As AdvancedTreeControl.TreeItem = tree.AddItem(
            k_key, $"{k_caption}~~~{k_supSum.ToString("N2", _ro)}", k_parent,
            pLeftIconClosed:=k_icon, pLeftIconOpen:=k_icon, pExpanded:=k_expanded OrElse Not k_showSupplierName)
        If k_showSupplierName Then k_supplier.Tooltip = SupplierTooltip(k_supGroup)
        If Not k_underMonth Then k_supplier.Bold = True
        Dim k_invoices As IEnumerable(Of EFacturaPrimita)
        If Not k_underMonth AndAlso _ascending Then
            k_invoices = k_supGroup.OrderBy(Function(k_x) k_x.DataFact).ThenBy(Function(k_x) k_x.IdPrimita)
        Else
            k_invoices = k_supGroup.OrderByDescending(Function(k_x) k_x.DataFact).ThenByDescending(Function(k_x) k_x.IdPrimita)
        End If
        ' Slice 03EF-15: in «Trimite la Vercon» a tick on the supplier ticks all its invoices.
        If InVercon Then k_supplier.HasCheckBox = k_supGroup.Any(Function(k_x) _sendings.CanBeSent(k_x))
        AddInvoiceNodes(k_invoices, k_supplier, k_palette)
        If InReceptii Then StyleReceptiiSupplier(k_supplier)
    End Sub

    ' The invoice rows (leaves) under a parent: a supplier, or in the view of an angajament a month.
    ' Slice 03EF-12: k_underDay = the parent is a day, so the date is the parent's and the row says «Furnizor - Număr» instead.
    Private Sub AddInvoiceNodes(k_invoices As IEnumerable(Of EFacturaPrimita), k_parent As AdvancedTreeControl.TreeItem, k_palette As ThemePalette,
                                Optional k_underDay As Boolean = False)
        For Each k_p As EFacturaPrimita In k_invoices
            Dim k_dot As Image = FacturaIcons.StateDot(DotOf(k_p), k_palette, tree.LeftIconSize.Width)
            Dim k_date As String = If(k_p.DataFact.HasValue, k_p.DataFact.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), "fără dată")
            Dim k_number As String = $"{If(k_p.Tip = "NC", "NC ", String.Empty)}{k_p.NrFact}"
            Dim k_caption As String = If(k_underDay,
                $"{InvoiceSupplierName(k_p)} - {k_number}{VerconSuffix(k_p.IdPrimita)}~~~{k_p.Total.ToString("N2", _ro)}",
                $"{k_date} · {k_number}{VerconSuffix(k_p.IdPrimita)}~~~{k_p.Total.ToString("N2", _ro)}")
            Dim k_leaf As AdvancedTreeControl.TreeItem = tree.AddItem(
                "P_" & k_p.IdPrimita.ToString(CultureInfo.InvariantCulture), k_caption, k_parent,
                pLeftIconClosed:=k_dot, pLeftIconOpen:=k_dot)
            k_leaf.Tag = k_p
            k_leaf.Tooltip = TooltipOf(k_p)
            k_leaf.HasCheckBox = ContareBox() OrElse InReceptii
            If InReceptii Then StyleReceptiiLeaf(k_leaf, k_p)
            If InVercon Then StyleVerconLeaf(k_leaf, k_p)
            _nodes(k_p.IdPrimita) = k_leaf
        Next
    End Sub

    ' The supplier of an invoice by its tax code (the key of the group); an invoice with no code falls back to the name written on it.
    Friend Shared Function SupplierKey(k_p As EFacturaPrimita) As String
        If Not String.IsNullOrWhiteSpace(k_p.CuiNormalizat) Then Return k_p.CuiNormalizat.Trim()
        Return "N" & k_p.Furnizor.Trim().ToUpperInvariant()
    End Function

    ' The supplier as written on one invoice (the name, else the tax code), for the row of the invoice.
    Private Shared Function InvoiceSupplierName(k_p As EFacturaPrimita) As String
        If Not String.IsNullOrWhiteSpace(k_p.Furnizor) Then Return k_p.Furnizor.Trim()
        If Not String.IsNullOrWhiteSpace(k_p.Cui) Then Return k_p.Cui.Trim()
        Return "Furnizor necunoscut"
    End Function

    ' The name shown for a supplier: the one on its newest invoice (the same code may be written with different names).
    Friend Shared Function SupplierName(k_group As IEnumerable(Of EFacturaPrimita)) As String
        Dim k_newest As EFacturaPrimita = k_group.OrderByDescending(Function(k_x) k_x.DataFact).ThenByDescending(Function(k_x) k_x.IdPrimita).First()
        If Not String.IsNullOrWhiteSpace(k_newest.Furnizor) Then Return k_newest.Furnizor.Trim()
        If Not String.IsNullOrWhiteSpace(k_newest.Cui) Then Return k_newest.Cui.Trim()
        Return "Furnizor necunoscut"
    End Function

    Private Shared Function SupplierTooltip(k_group As IEnumerable(Of EFacturaPrimita)) As String
        Dim k_list As List(Of EFacturaPrimita) = k_group.ToList()
        Dim k_cui As String = k_list.Select(Function(k_x) k_x.Cui).FirstOrDefault(Function(k_c) Not String.IsNullOrWhiteSpace(k_c))
        Return $"{SupplierName(k_list)}" & If(String.IsNullOrWhiteSpace(k_cui), String.Empty, $" ({k_cui})") & vbLf &
               $"{k_list.Count} facturi · {k_list.Sum(Function(k_x) k_x.Total).ToString("N2", _ro)}"
    End Function

    ' yyyymm of the invoice date; 0 = no date.
    Private Shared Function MonthKey(k_p As EFacturaPrimita) As Integer
        Return If(k_p.DataFact.HasValue, k_p.DataFact.Value.Year * 100 + k_p.DataFact.Value.Month, 0)
    End Function

    Private Shared Function MonthLabel(k_key As Integer, k_withYear As Boolean) As String
        If k_key = 0 Then Return "Fără dată"
        Return If(k_withYear, $"{_monthNames(k_key Mod 100 - 1)} {k_key \ 100}", _monthNames(k_key Mod 100 - 1))
    End Function

    ' The dot: a grey ring = not linked to this DDF (cannot happen now that the list holds only the linked ones); otherwise a neutral dot. Whether a message was opened is NOT
    ' shown (operator, 15.10.2026): the colour of the dot will mean something else, to be decided.
    Private Function DotOf(k_p As EFacturaPrimita) As String
        If _idDdf.HasValue AndAlso Not _linked.ContainsKey(k_p.IdPrimita) Then Return EFacturaStare.Ciorna
        Return FacturaIcons.StareNeutra
    End Function

    Private Function TooltipOf(k_p As EFacturaPrimita) As String
        Dim k_lines As New List(Of String) From {
            $"{If(k_p.Tip = "NC", "Notă de credit", "Factura")} {k_p.NrFact}" & If(k_p.DataFact.HasValue, $" din {k_p.DataFact:dd.MM.yyyy}", String.Empty),
            $"Furnizor: {k_p.Furnizor} ({k_p.Cui})",
            $"Total: {k_p.Total.ToString("N2", _ro)} · TVA: {k_p.Tva.ToString("N2", _ro)}"}
        If k_p.DataScad.HasValue Then k_lines.Add($"Scadentă: {k_p.DataScad:dd.MM.yyyy}")
        Dim k_arch As EFacturaArhivaRand = Nothing
        If _archived.TryGetValue(k_p.IdPrimita, k_arch) Then
            k_lines.Add("În arhivă" & If(k_arch.DataArhivare.HasValue, $" din {k_arch.DataArhivare:dd.MM.yyyy}", String.Empty) &
                        If(String.IsNullOrWhiteSpace(k_arch.Un), String.Empty, $", de {k_arch.Un}") &
                        If(String.IsNullOrWhiteSpace(k_arch.Motiv), String.Empty, $": {k_arch.Motiv}") & ".")
        End If
        If _idDdf.HasValue Then
            Dim k_how As String = Nothing
            If _linked.TryGetValue(k_p.IdPrimita, k_how) Then
                k_lines.Add(If(k_how = "manual", "Legată de acest DDF de către operator.", "Furnizorul este partener al acestui DDF."))
            Else
                k_lines.Add("Nelegată de acest DDF (clic dreapta pentru a o lega).")
            End If
        End If
        Return String.Join(vbLf, k_lines)
    End Function

    ' Builds the tree again with the current invoice kept.
    Private Sub Rebuild()
        BuildTree(If(CurrentId > 0, CType(CurrentId, Integer?), Nothing))
    End Sub

    ' Builds the tree again where it was: the same rows open and the same scroll position.
    Private Sub RebuildKeepingView()
        If _items.Count = 0 Then Return
        Dim k_open As New HashSet(Of String)(StringComparer.Ordinal)
        CollectOpenKeys(tree.Items, k_open)
        Dim k_scroll As Integer = tree.ScrollOffsetY
        Rebuild()
        ReopenKeys(tree.Items, k_open)
        tree.ScrollOffsetY = k_scroll
        tree.Invalidate()
    End Sub

    Private Shared Sub CollectOpenKeys(k_nodes As IEnumerable(Of AdvancedTreeControl.TreeItem), k_into As HashSet(Of String))
        For Each k_node As AdvancedTreeControl.TreeItem In k_nodes
            If k_node.Children.Count > 0 AndAlso k_node.Expanded Then k_into.Add(k_node.Key)
            CollectOpenKeys(k_node.Children, k_into)
        Next
    End Sub

    Private Shared Sub ReopenKeys(k_nodes As IEnumerable(Of AdvancedTreeControl.TreeItem), k_open As HashSet(Of String))
        For Each k_node As AdvancedTreeControl.TreeItem In k_nodes
            If k_node.Children.Count > 0 AndAlso k_open.Contains(k_node.Key) Then k_node.Expanded = True
            ReopenKeys(k_node.Children, k_open)
        Next
    End Sub

End Class
