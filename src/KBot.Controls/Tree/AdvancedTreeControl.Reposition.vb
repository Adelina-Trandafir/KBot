Option Strict On
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Globalization
Imports System.Text.RegularExpressions

Partial Public Class AdvancedTreeControl
    Private Shared ReadOnly RomanianNodeText As StringComparer = StringComparer.Create(CultureInfo.GetCultureInfo("ro-RO"), True)
    Private _repositionByDND As Boolean

    <Category("K-BOT: DND")>
    <Description("Permite mutarea nodurilor prin tragere sub un alt nod din același arbore.")>
    <DefaultValue(False)>
    Public Property RepositionByDND As Boolean
        Get
            Return _repositionByDND
        End Get
        Set(p_value As Boolean)
            If _repositionByDND = p_value Then Return
            _repositionByDND = p_value
            UpdateDragDropRegistration()
            CancelDrag()
        End Set
    End Property

    <Category("K-BOT: DND")>
    <Description("Cu RepositionByDND activ, marginile rândului permit inserarea înainte sau după nodul țintă.")>
    <DefaultValue(False)>
    Public Property RepositionBetweenNodes As Boolean

    ''' <summary>
    ''' Ordinea copiilor la destinație. Pentru numere, date sau etichete compuse, gazda furnizează
    ''' comparația pe valorile reale și în sensul ales în ecran. Implicit se compară textele în română.
    ''' Cu <see cref="RepositionBetweenNodes"/> activ, în lipsa unei comparații copiii noi se adaugă la sfârșitul ramurii.
    ''' Comparația se execută înaintea mutării și trebuie să citească datele fără să modifice arborele.
    ''' </summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property RepositionComparer As IComparer(Of TreeItem)

    ''' <summary>Arborele a fost actualizat după o mutare prin <see cref="RepositionByDND"/>.</summary>
    Public Event NodesRepositioned(p_sender As Object, p_e As TreeRepositionedEventArgs)

    Private Function RepositionPlacementAt(p_target As TreeItem, p_y As Integer) As TreeRepositionPlacement
        If Not RepositionBetweenNodes OrElse p_target Is Nothing Then Return TreeRepositionPlacement.Child
        Dim y As Integer = p_y - GetItemY(p_target)
        If y < _itemHeight \ 3 Then Return TreeRepositionPlacement.Before
        If y >= _itemHeight - _itemHeight \ 3 Then Return TreeRepositionPlacement.After
        Return TreeRepositionPlacement.Child
    End Function

    Private Function GetRepositionNodes(p_sources As IEnumerable(Of TreeItem), p_target As TreeItem,
                                        p_placement As TreeRepositionPlacement,
                                        ByRef p_reason As String) As List(Of TreeItem)
        Dim moved As New List(Of TreeItem)()
        If _selectionLocked OrElse Not ContainsRepositionNode(p_target) Then Return moved
        Dim asChild As Boolean = p_placement = TreeRepositionPlacement.Child
        Dim destination As TreeItem = If(asChild, p_target, p_target.Parent)
        If destination IsNot Nothing AndAlso
            ((destination.LazyNode AndAlso destination.Children.Count = 0) OrElse destination.Children.Exists(Function(p_child) p_child.IsLoader)) Then
            p_reason = "Deschide destinația și așteaptă încărcarea nodurilor."
            Return moved
        End If

        Dim sources As New HashSet(Of TreeItem)(p_sources)
        If Not asChild AndAlso sources.Contains(p_target) Then Return moved
        Dim ancestor As TreeItem = destination
        While ancestor IsNot Nothing
            If sources.Contains(ancestor) Then
                p_reason = "Un nod nu poate fi mutat pe el însuși sau sub unul dintre descendenții lui."
                Return moved
            End If
            ancestor = ancestor.Parent
        End While

        For Each source As TreeItem In p_sources.Distinct()
            If Not ContainsRepositionNode(source) Then
                moved.Clear()
                Return moved
            End If

            ' Un descendent selectat călătorește cu subarborele părintelui selectat.
            ancestor = source.Parent
            While ancestor IsNot Nothing AndAlso Not sources.Contains(ancestor)
                ancestor = ancestor.Parent
            End While
            If ancestor Is Nothing AndAlso (Not asChild OrElse source.Parent IsNot destination) Then moved.Add(source)
        Next

        If moved.Count = 0 Then p_reason = "Nodurile se află deja în această destinație."
        Return moved
    End Function

    Private Function ContainsRepositionNode(p_node As TreeItem) As Boolean
        If p_node Is Nothing OrElse p_node.IsLoader OrElse p_node.IsDropGhost Then Return False
        Dim current As TreeItem = p_node
        While current.Parent IsNot Nothing
            If Not current.Parent.Children.Contains(current) Then Return False
            current = current.Parent
        End While
        Return Items.Contains(current)
    End Function

    Private Function RepositionNodes(p_sources As List(Of TreeItem), p_target As TreeItem,
                                     p_placement As TreeRepositionPlacement) As TreeRepositionedEventArgs
        Dim reason As String = String.Empty
        Dim moved As List(Of TreeItem) = GetRepositionNodes(p_sources, p_target, p_placement, reason)
        If moved.Count = 0 Then Return Nothing

        Dim asChild As Boolean = p_placement = TreeRepositionPlacement.Child
        Dim destination As TreeItem = If(asChild, p_target, p_target.Parent)
        Dim siblings As List(Of TreeItem) = If(destination Is Nothing, Items, destination.Children)
        Dim ordered As List(Of TreeItem)
        If asChild Then
            Dim children = siblings.Concat(moved)
            Dim comparer = RepositionComparer
            If comparer IsNot Nothing Then
                ordered = children.OrderBy(Function(p_child) p_child, comparer).ToList()
            ElseIf RepositionBetweenNodes Then
                ordered = children.ToList()
            Else
                ordered = children.OrderBy(Function(p_child) Regex.Replace(If(p_child.Caption, String.Empty), "<[^>]+>", String.Empty),
                                           RomanianNodeText).ToList()
            End If
        Else
            ordered = siblings.Except(moved).ToList()
            Dim index As Integer = ordered.IndexOf(p_target)
            ordered.InsertRange(index + If(p_placement = TreeRepositionPlacement.After, 1, 0), moved)
            If siblings.SequenceEqual(ordered) Then Return Nothing
        End If

        Dim previousParents As New Dictionary(Of TreeItem, TreeItem)()
        For Each node As TreeItem In moved
            Dim previousParent As TreeItem = node.Parent
            Dim previousSiblings As List(Of TreeItem) = If(previousParent Is Nothing, Items, previousParent.Children)
            previousParents.Add(node, previousParent)
            previousSiblings.Remove(node)
            node.Parent = destination
            UpdateRepositionLevels(node, If(destination Is Nothing, 0, destination.Level + 1))
        Next
        siblings.Clear()
        siblings.AddRange(ordered)
        If destination IsNot Nothing Then destination.SetExpanded(True, expandParent:=True)

        If _checkBoxes AndAlso _radioButtonLevel < 0 Then
            For Each previousParent As TreeItem In previousParents.Values.Distinct()
                UpdateParentStateRecursive(previousParent)
            Next
            UpdateParentStateRecursive(destination)
        End If

        Dim hierarchy As New List(Of TreeHierarchyEntry)()
        CaptureRepositionHierarchy(Items, hierarchy)
        If _multiSelect AndAlso _selection.Count > 1 AndAlso pSelectedItem IsNot Nothing Then
            Dim selected As New HashSet(Of TreeItem)(_selection)
            Dim root As TreeItem = RootOf(pSelectedItem)
            _selection.Clear()
            For Each entry As TreeHierarchyEntry In hierarchy
                If selected.Contains(entry.Node) AndAlso RootOf(entry.Node) Is root Then _selection.Add(entry.Node)
            Next
            If Not _selection.Contains(_selectionAnchor) Then _selectionAnchor = pSelectedItem
        End If

        MarkFiltersStale()
        RefreshScrollVisibility()
        EnsureNodeVisible(moved(0))
        Return New TreeRepositionedEventArgs(moved, previousParents, destination, p_target, p_placement, hierarchy)
    End Function

    Private Shared Sub UpdateRepositionLevels(p_node As TreeItem, p_level As Integer)
        p_node.Level = p_level
        For Each child As TreeItem In p_node.Children
            UpdateRepositionLevels(child, p_level + 1)
        Next
    End Sub

    Private Shared Sub CaptureRepositionHierarchy(p_nodes As IEnumerable(Of TreeItem), p_entries As List(Of TreeHierarchyEntry))
        For Each node As TreeItem In p_nodes
            If node.IsLoader OrElse node.IsDropGhost Then Continue For
            p_entries.Add(New TreeHierarchyEntry(node))
            CaptureRepositionHierarchy(node.Children, p_entries)
        Next
    End Sub
End Class

Public Enum TreeRepositionPlacement
    Child
    Before
    After
End Enum

Public NotInheritable Class TreeRepositionedEventArgs
    Inherits EventArgs

    Friend Sub New(p_movedNodes As List(Of AdvancedTreeControl.TreeItem),
                   p_previousParents As Dictionary(Of AdvancedTreeControl.TreeItem, AdvancedTreeControl.TreeItem),
                   p_newParent As AdvancedTreeControl.TreeItem, p_target As AdvancedTreeControl.TreeItem,
                   p_placement As TreeRepositionPlacement, p_hierarchy As List(Of TreeHierarchyEntry))
        MovedNodes = p_movedNodes.AsReadOnly()
        PreviousParents = New ReadOnlyDictionary(Of AdvancedTreeControl.TreeItem, AdvancedTreeControl.TreeItem)(p_previousParents)
        NewParent = p_newParent
        Target = p_target
        Placement = p_placement
        Hierarchy = p_hierarchy.AsReadOnly()
    End Sub

    ''' <summary>Nodurile mutate direct. Subarborii lor sunt incluși în <see cref="Hierarchy"/>.</summary>
    Public ReadOnly Property MovedNodes As IReadOnlyList(Of AdvancedTreeControl.TreeItem)

    ''' <summary>Părintele anterior al fiecărui nod mutat. Pentru o fostă rădăcină valoarea este Nothing.</summary>
    Public ReadOnly Property PreviousParents As IReadOnlyDictionary(Of AdvancedTreeControl.TreeItem, AdvancedTreeControl.TreeItem)

    ''' <summary>Părintele după mutare. Pentru o inserare la rădăcină valoarea este Nothing.</summary>
    Public ReadOnly Property NewParent As AdvancedTreeControl.TreeItem
    Public ReadOnly Property Target As AdvancedTreeControl.TreeItem
    Public ReadOnly Property Placement As TreeRepositionPlacement

    ''' <summary>Ierarhia încărcată după mutare, în ordinea arborelui, inclusiv ramurile pliate sau filtrate.</summary>
    Public ReadOnly Property Hierarchy As IReadOnlyList(Of TreeHierarchyEntry)
End Class

''' <summary>Referința la un nod și părintele pe care îl avea când s-a emis evenimentul.</summary>
Public NotInheritable Class TreeHierarchyEntry
    Friend Sub New(p_node As AdvancedTreeControl.TreeItem)
        Node = p_node
        Parent = p_node.Parent
    End Sub

    Public ReadOnly Property Node As AdvancedTreeControl.TreeItem
    Public ReadOnly Property Parent As AdvancedTreeControl.TreeItem
End Class
