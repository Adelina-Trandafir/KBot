Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice 03EF-16: the tick boxes of «Contari» (slices 01EF-07 / 03EF-09) and of «Recepții» (KE13 / KE16 / KE21).
' Those of «Trimite la Vercon» are in EFacturaTree.Vercon.vb.
Partial Public Class EFacturaTree

    Private Const ContareUnaMacar As String = "Trebuie să rămână bifată cel puțin o factură. Pentru a renunța la tot, folosiți «Renunță»."
    Private Const KeFilterFree As String = "ke_fara"
    Private Const KeFilterAssociated As String = "ke_asociate"
    Private Const KeFilterAll As String = "ke_toate"

    Private ReadOnly _contareTicked As New HashSet(Of Integer)()
    Private _contareSupplier As String = String.Empty
    Private _keFilter As String = KeFilterFree

    ' ── «Contari» ───────────────────────────────────────────────────────────────

    Friend ReadOnly Property ContareCount As Integer
        Get
            Return _contareTicked.Count
        End Get
    End Property

    ''' <summary>The invoices ticked for the booking that are in the tree.</summary>
    Friend Function ContareIds() As List(Of Integer)
        Return _contareTicked.Where(Function(k_id) _nodes.ContainsKey(k_id)).OrderBy(Function(k_id) k_id).ToList()
    End Function

    Friend Function SupplierKeyOf(k_idPrimita As Integer) As String
        Dim k_leaf As AdvancedTreeControl.TreeItem = Nothing
        If Not _nodes.TryGetValue(k_idPrimita, k_leaf) Then Return String.Empty
        Dim k_p As EFacturaPrimita = TryCast(k_leaf.Tag, EFacturaPrimita)
        Return If(k_p Is Nothing, String.Empty, SupplierKey(k_p))
    End Function

    ''' <summary>A booking starts on one invoice: it is the only tick; the others of the tree get their boxes.</summary>
    Friend Sub StartContare(k_p As EFacturaPrimita)
        ClearContareTicks()
        _contareTicked.Add(k_p.IdPrimita)
        _contareSupplier = SupplierKey(k_p)
        ApplyContareBoxes()
        RestoreContareTicks()
        tree.Invalidate()
    End Sub

    ''' <summary>Takes every tick of the booking off. Raises no event.</summary>
    Friend Sub ClearContareTicks()
        If InContare Then
            _treeLoading = True
            Try
                For Each k_id As Integer In _contareTicked.ToList()
                    Dim k_leaf As AdvancedTreeControl.TreeItem = Nothing
                    If _nodes.TryGetValue(k_id, k_leaf) Then tree.SetItemCheckState(k_leaf, AdvancedTreeControl.TreeCheckState.Unchecked)
                Next
            Finally
                _treeLoading = False
            End Try
        End If
        _contareTicked.Clear()
        _contareSupplier = String.Empty
        ApplyContareBoxes()
    End Sub

    ' Every invoice has a box while a booking is on (slice 03EF-09), but only the invoices of one supplier stay ticked.
    Private Function ContareBox() As Boolean
        Return InContare AndAlso _contareTicked.Count > 0
    End Function

    ' Puts the boxes (back) on the leaves without building the tree again.
    Friend Sub ApplyContareBoxes()
        If Not InContare Then Return
        For Each k_leaf As AdvancedTreeControl.TreeItem In _nodes.Values
            k_leaf.HasCheckBox = ContareBox()
        Next
        tree.Invalidate()
    End Sub

    ' The ticks a rebuild gives back to the leaves (it runs with _treeLoading, so no event comes out of it).
    Private Sub RestoreContareTicks()
        If Not InContare Then Return
        For Each k_id As Integer In _contareTicked.ToList()
            Dim k_leaf As AdvancedTreeControl.TreeItem = Nothing
            If _nodes.TryGetValue(k_id, k_leaf) Then
                tree.SetItemCheckState(k_leaf, AdvancedTreeControl.TreeCheckState.Checked)
            Else
                _contareTicked.Remove(k_id)
            End If
        Next
    End Sub

    ' A tick of the booking changed: at least one invoice stays ticked; a tick on another supplier's invoice replaces the ticks of the old one (slice 03EF-09).
    Private Sub ContareTickChanged(k_node As AdvancedTreeControl.TreeItem)
        Dim k_ticked As List(Of Integer) = _nodes.Where(Function(k_pair) k_pair.Value.CheckState = AdvancedTreeControl.TreeCheckState.Checked).
                                                  Select(Function(k_pair) k_pair.Key).ToList()
        If k_ticked.Count = 0 Then
            _treeLoading = True
            Try
                tree.SetItemCheckState(k_node, AdvancedTreeControl.TreeCheckState.Checked)
            Finally
                _treeLoading = False
            End Try
            RaiseEvent Notice(ContareUnaMacar, NoticeKind.Warning)
            Return
        End If
        Dim k_p As EFacturaPrimita = TryCast(k_node.Tag, EFacturaPrimita)
        If k_p IsNot Nothing AndAlso k_node.CheckState = AdvancedTreeControl.TreeCheckState.Checked AndAlso
           Not String.Equals(SupplierKey(k_p), _contareSupplier, StringComparison.Ordinal) Then
            _treeLoading = True
            Try
                For Each k_id As Integer In k_ticked
                    Dim k_leaf As AdvancedTreeControl.TreeItem = Nothing
                    If k_id <> k_p.IdPrimita AndAlso _nodes.TryGetValue(k_id, k_leaf) Then tree.SetItemCheckState(k_leaf, AdvancedTreeControl.TreeCheckState.Unchecked)
                Next
            Finally
                _treeLoading = False
            End Try
            k_ticked = New List(Of Integer) From {k_p.IdPrimita}
            _contareSupplier = SupplierKey(k_p)
            tree.Invalidate()
        End If
        _contareTicked.Clear()
        _contareTicked.UnionWith(k_ticked)
        RaiseEvent TicksChanged()
    End Sub

    ' ── «Recepții» ──────────────────────────────────────────────────────────────

    ''' <summary>The invoices ticked (those already covered are ticked and locked: they are not among them).</summary>
    Friend Function CheckedInvoices() As List(Of EFacturaPrimita)
        Return _nodes.Values.Where(Function(k_n) k_n.CheckState = AdvancedTreeControl.TreeCheckState.Checked AndAlso Not k_n.CheckLocked).
            Select(Function(k_n) TryCast(k_n.Tag, EFacturaPrimita)).Where(Function(k_p) k_p IsNot Nothing).
            OrderBy(Function(k_p) k_p.DataFact).ThenBy(Function(k_p) k_p.IdPrimita).ToList()
    End Function

    ' While «Recepții» is on screen the tree lists by the filter of the header menu (in the view of an angajament, which has no menu, all of them).
    Private Function ReceptiiListed(k_p As EFacturaPrimita) As Boolean
        If Math.Abs(k_p.Total) < 0.01D Then Return False   ' nothing to receive
        If _angajamentView Then Return True
        Select Case _keFilter
            Case KeFilterAll : Return True
            Case KeFilterAssociated : Return k_p.Receptii.Count > 0
            Case Else : Return Not KeReceptiiView.IsCovered(k_p)   ' not associated IN FULL
        End Select
    End Function

    ' Slice KE13: an invoice a reception already covers is ticked and locked, written in the dim colour; the tooltip says by which receptions.
    Private Sub StyleReceptiiLeaf(k_leaf As AdvancedTreeControl.TreeItem, k_p As EFacturaPrimita)
        Dim k_locked As Boolean = KeReceptiiView.IsCovered(k_p) AndAlso Math.Abs(k_p.Total) >= 0.01D
        k_leaf.CheckLocked = k_locked
        k_leaf.NodeForeColor = If(k_locked, ThemeManager.Current.Palette.TextDimColor, System.Drawing.Color.Empty)
        Dim k_tip As String = AssociationTip(k_p)
        If k_tip.Length > 0 Then k_leaf.Tooltip = k_tip
        tree.SetItemCheckState(k_leaf, If(k_locked, AdvancedTreeControl.TreeCheckState.Checked, AdvancedTreeControl.TreeCheckState.Unchecked))
    End Sub

    Private Shared Function AssociationTip(k_p As EFacturaPrimita) As String
        If k_p.Receptii.Count = 0 Then Return String.Empty
        Dim k_sum As Decimal = k_p.Receptii.Sum(Function(k_r) k_r.Suma)
        Dim k_head As String = If(KeReceptiiView.IsCovered(k_p), "Recepționată integral.", $"Recepționată parțial: {k_sum.ToString("N2", _ro)} din {k_p.Total.ToString("N2", _ro)}.")
        Dim k_lines As IEnumerable(Of String) = k_p.Receptii.Select(
            Function(k_r) $"{If(k_r.DataR.HasValue, k_r.DataR.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), "recepție încă nedescărcată")} · {k_r.Suma.ToString("N2", _ro)}")
        Return k_head & vbLf & String.Join(vbLf, k_lines) & vbLf & "Un clic pe factură arată recepția ei și clasificațiile pe care e alocată."
    End Function

    ' Slice KE16: the invoices of a supplier that have no reception linked at all.
    Private Shared Function FreeInvoices(k_sup As AdvancedTreeControl.TreeItem) As List(Of EFacturaPrimita)
        Return k_sup.Children.Select(Function(k_c) TryCast(k_c.Tag, EFacturaPrimita)).
            Where(Function(k_p) k_p IsNot Nothing AndAlso k_p.Receptii.Count = 0 AndAlso Math.Abs(k_p.Total) >= 0.01D).ToList()
    End Function

    ' Slice KE16: a supplier with invoices without a reception gets, under the mouse, the button that opens the window of proposals.
    Private Sub StyleReceptiiSupplier(k_sup As AdvancedTreeControl.TreeItem)
        Dim k_free As Integer = FreeInvoices(k_sup).Count
        If k_free > 0 Then
            k_sup.RightIcon = FacturaIcons.Link(ThemeManager.Current.Palette, tree.RightIconSize.Width)
            k_sup.ShowRightIconOnHover = True
            k_sup.Tooltip = $"{k_free} {If(k_free = 1, "factură fără recepție", "facturi fără recepție")}. Butonul din dreapta rândului propune legarea lor de recepții."
        End If
    End Sub

    Private Sub Tree_RightIconClicked(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.RightIconClicked
        Try
            If Not InReceptii OrElse k_node Is Nothing Then Return
            Dim k_free As List(Of EFacturaPrimita) = FreeInvoices(k_node)
            If k_free.Count > 0 Then RaiseEvent ProposalsRequested(k_free)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.Tree_RightIconClicked", ex)
        End Try
    End Sub

    ' Slice KE13 / 02EF-06: which invoices the tree lists while «Recepții» is on screen.
    Private Function ReceptiiFilterItems() As List(Of CustomPopupItem)
        Return New List(Of CustomPopupItem) From {
            New CustomPopupItem(KeFilterFree, "Arată facturile fără &recepții") With {.Checked = String.Equals(_keFilter, KeFilterFree, StringComparison.Ordinal)},
            New CustomPopupItem(KeFilterAssociated, "Arată facturile &asociate") With {.Checked = String.Equals(_keFilter, KeFilterAssociated, StringComparison.Ordinal)},
            New CustomPopupItem(KeFilterAll, "Arată &toate facturile") With {.Checked = String.Equals(_keFilter, KeFilterAll, StringComparison.Ordinal)},
            CustomPopupItem.Separator()}
    End Function

    ' A row of the filter. True = it was one of the filter's rows (handled here).
    Private Function ChooseReceptiiFilter(k_key As String) As Boolean
        If Not (String.Equals(k_key, KeFilterFree, StringComparison.Ordinal) OrElse String.Equals(k_key, KeFilterAssociated, StringComparison.Ordinal) OrElse
                String.Equals(k_key, KeFilterAll, StringComparison.Ordinal)) Then Return False
        If String.Equals(k_key, _keFilter, StringComparison.Ordinal) Then Return True
        _keFilter = k_key
        Rebuild()
        RaiseEvent TicksChanged()
        Return True
    End Function

End Class
