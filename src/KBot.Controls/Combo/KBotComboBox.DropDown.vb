Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' The list part of <see cref="KBotComboBox"/> (slice 0094): ONE window
''' (<see cref="KBotComboList"/>) for both ways of choosing. The arrow (or F4 / Alt+Down) opens it
''' with every item and the selected one highlighted; typing with <see cref="FindAsYouType"/>
''' re-fills it with the matching items only; with <see cref="OfferNewItem"/> it shows the «new
''' item» row when there is nothing else to show.
'''
''' <para>It closes on a click anywhere outside it and outside the box (a message filter watches
''' the mouse presses of the whole thread while it is open), when the field is left, and when the
''' host form moves, resizes or is deactivated.</para>
''' </summary>
Partial Public Class KBotComboBox

    Private _list As KBotComboList                ' created on first use
    Private _listHost As Form                     ' the form whose Move/Deactivate close the list
    Private _openedByArrow As Boolean = False     ' the whole list, not a search result
    Private _outsideClickFilter As OutsideClickFilter
    Private _maxDropDownItems As Integer = 8
    Private _dropDownWidth As Integer = 0
    Private _dropDownAnchorProvider As Func(Of Rectangle)
    Private _groupsStartCollapsed As Boolean = False
    Private _treeSettings As ClasificatiiComboSettings     ' slice CC00-01

    ''' <summary>The list opened.</summary>
    <Category("K-BOT Combo")>
    <Description("The list opened.")>
    Public Event DropDown As EventHandler

    ''' <summary>The list closed.</summary>
    <Category("K-BOT Combo")>
    <Description("The list closed.")>
    Public Event DropDownClosed As EventHandler

    ''' <summary>Raised when the operator PICKS a row of the list (click or Enter in it); not when the text is typed or the selection is set from code.</summary>
    Public Event ItemPicked As EventHandler

    ''' <summary>Keep the order of the items when filtering the list by typed text.</summary>
    <Category("K-BOT Combo")>
    <DefaultValue(False)>
    Public Property FindInItemOrder As Boolean

    ''' <summary>Keep the list within the monitor's working area, showing fewer rows if needed.</summary>
    <Category("K-BOT Combo")>
    <DefaultValue(False)>
    Public Property FitDropDownToWorkingArea As Boolean

    ''' <summary>How many rows the list shows before it scrolls.</summary>
    <Category("K-BOT Combo")>
    <Description("How many rows the list shows before it scrolls. Minimum 1.")>
    <DefaultValue(8)>
    Public Property MaxDropDownItems As Integer
        Get
            Return _maxDropDownItems
        End Get
        Set(value As Integer)
            If value < 1 Then
                Throw New ArgumentOutOfRangeException(NameOf(value), value, "MaxDropDownItems must be at least 1.")
            End If
            _maxDropDownItems = value
        End Set
    End Property

    ''' <summary>With grouped items (<see cref="IKBotComboGroupedItem"/>): the whole list opens with every group header folded, the operator unfolds the group
    ''' he needs. A typed search still shows its hits unfolded.</summary>
    <Category("K-BOT Combo")>
    <Description("With grouped items: the whole list opens with every group folded. A typed search still shows its hits.")>
    <DefaultValue(False)>
    Public Property GroupsStartCollapsed As Boolean
        Get
            Return _groupsStartCollapsed
        End Get
        Set(k_value As Boolean)
            _groupsStartCollapsed = k_value
        End Set
    End Property

    ''' <summary>Minimum width of the list, logical px (scaled at runtime). 0 = as wide as the box.</summary>
    <Category("K-BOT Combo")>
    <Description("Minimum width of the list, px @96dpi. 0 = as wide as the box.")>
    <DefaultValue(0)>
    Public Property DropDownWidth As Integer
        Get
            Return _dropDownWidth
        End Get
        Set(value As Integer)
            If value < 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(value), value, "DropDownWidth cannot be negative.")
            End If
            _dropDownWidth = value
        End Set
    End Property

    ''' <summary>
    ''' The SCREEN rectangle the list opens under, and inside which a click does not close it.
    ''' Nothing = the box itself. The grid gives the whole cell, so the list lines up with the cell
    ''' and a click on the cell's chevron toggles it instead of closing and re-opening it.
    ''' </summary>
    Friend Property DropDownAnchorProvider As Func(Of Rectangle)
        Get
            Return _dropDownAnchorProvider
        End Get
        Set(value As Func(Of Rectangle))
            _dropDownAnchorProvider = value
        End Set
    End Property

    ''' <summary>Is the list open? Setting True opens the WHOLE list; False closes it.</summary>
    <Browsable(False)> <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property DroppedDown As Boolean
        Get
            Return _list IsNot Nothing AndAlso Not _list.IsDisposed AndAlso
                   _list.Visible AndAlso _list.RowCount > 0
        End Get
        Set(value As Boolean)
            Try
                If value Then
                    If Not Enabled OrElse Not Visible Then Return
                    If Not ContainsFocus Then Focus()
                    ShowFullList()
                Else
                    CloseDropDown()
                End If
            Catch ex As Exception
                GlobalErrorLog.Write("KBotComboBox.DroppedDown", ex)
            End Try
        End Set
    End Property

    ' The box's rectangle on screen (or the one the host asked for).
    Private Function AnchorRect() As Rectangle
        If _dropDownAnchorProvider IsNot Nothing Then Return _dropDownAnchorProvider()
        Return RectangleToScreen(ClientRectangle)
    End Function

    Private Function ListMinWidth() As Integer
        Return If(_dropDownWidth > 0, ThemeShapes.ScaleDpi(Me, _dropDownWidth), 0)
    End Function

    ' The whole list, the selected item (or, while typing, the first item starting with the text)
    ' highlighted and scrolled into view. Nothing to show: the «new item» row, or nothing.
    Private Sub ShowFullList()
        If _items.Count = 0 Then
            If OffersNewItem Then
                _openedByArrow = True
                ShowNewItemRow()
            End If
            Return
        End If
        Dim highlight As Integer = OpenHighlightItem()
        Dim k_all As New List(Of Integer)(_items.Count)
        For i As Integer = 0 To _items.Count - 1
            k_all.Add(i)
        Next
        Dim k_highlightRow As Integer
        Dim rows As List(Of KBotComboListRow) = BuildRows(k_all, highlight, False, k_highlightRow)
        _openedByArrow = True
        ShowRows(rows, k_highlightRow, _groupsStartCollapsed, k_whole:=True)
    End Sub

    ''' <summary>
    ''' Slice CC00-01: the classification settings of this box. Nothing (the default) = the plain combo. With settings the list is the tree of the
    ''' "Clasificatii" window and typing finds by code and by name. <see cref="ClasificatiiCombo"/> owns its settings; the grid's combo editor takes the
    ''' column's while one of its cells is edited. The face text is the host's business (<see cref="CaptionSelector"/>).
    ''' </summary>
    Friend Property TreeSettings As ClasificatiiComboSettings
        Get
            Return _treeSettings
        End Get
        Set(k_value As ClasificatiiComboSettings)
            If ReferenceEquals(_treeSettings, k_value) Then Return
            CloseDropDown()
            _treeSettings = k_value
        End Set
    End Property

    ''' <summary>
    ''' The ITEM the whole list highlights and scrolls to when it opens (-1 = none). Only a look: no selection changes and no event is raised.
    ''' The default is the selected item or, when the box is editable, the item the text names. Slice CC00-01: with <see cref="TreeSettings"/> it is the
    ''' classification the text names.
    ''' </summary>
    Private Function OpenHighlightItem() As Integer
        If _treeSettings IsNot Nothing Then Return _treeSettings.OpenHighlightItem(Me)
        Dim highlight As Integer = _selectedIndex
        If _editable AndAlso (highlight < 0 OrElse
                              Not String.Equals(CaptionOf(_items(highlight)), Text, StringComparison.CurrentCultureIgnoreCase)) Then
            Dim exact As Integer = FindStringExact(Text)
            highlight = If(exact >= 0, exact, FirstPrefixMatch(Text))
        End If
        Return highlight
    End Function

    ' Slice CC00-01: the depth from which the headers of a tree open folded. -1 (no settings) = the old behaviour (GroupsStartCollapsed);
    ' 0 or more = folds are forgotten and every header at that depth or deeper is folded (Integer.MaxValue folds none).
    ' k_wholeList = the list of the arrow, False = a search result.
    Private Function ListFoldDepth(k_wholeList As Boolean) As Integer
        Return If(_treeSettings Is Nothing, -1, _treeSettings.ListFoldDepth(k_wholeList))
    End Function

    ' Slice CC00-01: the items the typed text finds, best first (indexes into Items). Without settings the caption search of FindMatches.
    Private Function FindHits(k_typed As String) As List(Of Integer)
        If _treeSettings IsNot Nothing Then Return _treeSettings.FindHits(Me, k_typed)
        Return FindMatches(SearchCaptions(), k_typed, _findFirstGroupCount)
    End Function

    ''' <summary>
    ''' The rows of the items <paramref name="k_indexes"/> (in the order given). Items that implement <see cref="IKBotComboGroupedItem"/> are listed under
    ''' one header row per group (groups in the order they first appear, the ungrouped items first, plain); with none of them the rows are the plain ones
    ''' of old. <paramref name="k_highlightRow"/> = the ROW of item <paramref name="k_highlightItem"/>; -1 when it is not listed, and then the first
    ''' ITEM row when <paramref name="k_firstWhenNone"/> (a search result highlights its first hit, never a header).
    ''' </summary>
    Private Function BuildRows(k_indexes As IList(Of Integer), k_highlightItem As Integer, k_firstWhenNone As Boolean,
                               ByRef k_highlightRow As Integer) As List(Of KBotComboListRow)
        If _treeSettings IsNot Nothing Then Return _treeSettings.BuildRows(Me, k_indexes, k_highlightItem, k_firstWhenNone, k_highlightRow)
        Dim k_rows As New List(Of KBotComboListRow)(k_indexes.Count + 4)
        k_highlightRow = -1
        Dim k_firstItemRow As Integer = -1

        Dim k_order As New List(Of String)()
        Dim k_members As New Dictionary(Of String, List(Of Integer))(StringComparer.CurrentCultureIgnoreCase)
        Dim k_plain As New List(Of Integer)()
        For Each k_i As Integer In k_indexes
            Dim k_grouped As IKBotComboGroupedItem = TryCast(_items(k_i), IKBotComboGroupedItem)
            Dim k_group As String = If(k_grouped Is Nothing, String.Empty, If(k_grouped.GroupCaption, String.Empty))
            If k_group.Length = 0 Then
                k_plain.Add(k_i)
                Continue For
            End If
            Dim k_list As List(Of Integer) = Nothing
            If Not k_members.TryGetValue(k_group, k_list) Then
                k_list = New List(Of Integer)()
                k_members.Add(k_group, k_list)
                k_order.Add(k_group)
            End If
            k_list.Add(k_i)
        Next

        For Each k_i As Integer In k_plain
            If k_i = k_highlightItem Then k_highlightRow = k_rows.Count
            If k_firstItemRow < 0 Then k_firstItemRow = k_rows.Count
            ' Slice AV04-03: an ungrouped item may also have a row text of its own.
            Dim k_plainText As String = TryCast(_items(k_i), IKBotComboGroupedItem)?.RowCaption
            k_rows.Add(New KBotComboListRow(k_i, If(String.IsNullOrEmpty(k_plainText), CaptionOf(_items(k_i)), k_plainText)))
        Next
        For Each k_group As String In k_order
            k_rows.Add(KBotComboListRow.Header(k_group))
            For Each k_i As Integer In k_members(k_group)
                If k_i = k_highlightItem Then k_highlightRow = k_rows.Count
                If k_firstItemRow < 0 Then k_firstItemRow = k_rows.Count
                Dim k_rowText As String = DirectCast(_items(k_i), IKBotComboGroupedItem).RowCaption
                k_rows.Add(KBotComboListRow.InGroup(k_i, If(String.IsNullOrEmpty(k_rowText), CaptionOf(_items(k_i)), k_rowText), k_group))
            Next
        Next
        If k_highlightRow < 0 AndAlso k_firstWhenNone Then k_highlightRow = k_firstItemRow
        Return k_rows
    End Function

    ' Only the «new item» row.
    Private Sub ShowNewItemRow()
        ShowRows(New List(Of KBotComboListRow) From {KBotComboListRow.NewItem(_offerNewItemText)}, 0)
    End Sub

    ' Opens (or re-fills) the list window. highlight = the ROW to highlight, -1 = none.
    Private Sub ShowRows(rows As List(Of KBotComboListRow), highlight As Integer, Optional k_foldAll As Boolean = False,
                         Optional k_whole As Boolean = False)
        If Not IsHandleCreated OrElse Not Visible Then Return
        Dim wasOpen As Boolean = DroppedDown
        If _list Is Nothing OrElse _list.IsDisposed Then
            _list = New KBotComboList(Me)
            AddHandler _list.RowChosen, AddressOf List_RowChosen
            AddHandler _list.NewItemChosen, AddressOf List_NewItemChosen
        End If
        HookListHost()
        ' A search result must show its hits: folds left from an earlier opening are forgotten.
        If _groupsStartCollapsed AndAlso Not k_foldAll Then _list.ResetGroups()
        _list.ShowRows(rows, _listHost, AnchorRect(), ListMinWidth(), highlight, k_foldAll, ListFoldDepth(k_whole))
        If _outsideClickFilter Is Nothing Then
            _outsideClickFilter = New OutsideClickFilter(Me)
            Application.AddMessageFilter(_outsideClickFilter)
        End If
        If Not wasOpen Then
            Invalidate()
            RaiseEvent DropDown(Me, EventArgs.Empty)
        End If
    End Sub

    ''' <summary>Closes the list, if it is open.</summary>
    Private Sub CloseDropDown()
        Try
            _openedByArrow = False
            If _outsideClickFilter IsNot Nothing Then
                Application.RemoveMessageFilter(_outsideClickFilter)
                _outsideClickFilter = Nothing
            End If
            If _list Is Nothing OrElse _list.IsDisposed OrElse Not _list.Visible Then Return
            _list.Hide()
            Invalidate()
            RaiseEvent DropDownClosed(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboBox.CloseDropDown", ex)
        End Try
    End Sub

    ' The list is placed in screen coordinates: when the box moves (a grid scrolling its editor,
    ' a layout pass), the list follows.
    Private Sub RepositionDropDown()
        Try
            If Not DroppedDown Then Return
            _list.Reposition(AnchorRect(), ListMinWidth())
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboBox.RepositionDropDown", ex)
        End Try
    End Sub

    ''' <summary>
    ''' After every edit the operator makes: with <see cref="FindAsYouType"/> and enough typed,
    ''' the list shows the matching rows; nothing matches and <see cref="OfferNewItem"/> applies =
    ''' the «new item» row. Otherwise a list opened by the arrow stays open with the first item
    ''' starting with the text highlighted, and a search result closes.
    ''' </summary>
    Private Sub AfterOperatorEdit()
        Try
            If Not _editable Then Return
            Dim typed As String = Text
            If SignificantLength() >= _findAfterNChars AndAlso (_findAsYouType OrElse OffersNewItem) Then
                Dim hits As List(Of Integer) = FindHits(typed)
                If hits.Count = 0 Then
                    If OffersNewItem Then ShowNewItemRow() Else CloseDropDown()
                    Return
                End If
                If _findAsYouType Then
                    If FindInItemOrder Then hits.Sort()
                    Dim k_highlightRow As Integer
                    Dim rows As List(Of KBotComboListRow) = BuildRows(hits, -1, True, k_highlightRow)
                    Dim keepArrow As Boolean = _openedByArrow
                    ShowRows(rows, k_highlightRow)
                    _openedByArrow = keepArrow
                    Return
                End If
            End If
            If _openedByArrow AndAlso DroppedDown Then
                ShowFullList()
            Else
                CloseDropDown()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboBox.AfterOperatorEdit", ex)
        End Try
    End Sub

    Private Sub List_RowChosen(itemIndex As Integer)
        Try
            AcceptRow(itemIndex)
            If _editable Then _edit.Focus() Else Focus()
            RaiseEvent ItemPicked(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboBox.List_RowChosen", ex)
        End Try
    End Sub

    Private Sub List_NewItemChosen()
        Try
            RequestNewItem()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboBox.List_NewItemChosen", ex)
        End Try
    End Sub

    ' The form that owns the list window; its Move/Resize/Deactivate close the list.
    Private Sub HookListHost()
        Dim host As Form = TryCast(TopLevelControl, Form)
        If ReferenceEquals(host, _listHost) Then Return
        UnhookListHost()
        _listHost = host
        If _listHost Is Nothing Then Return
        AddHandler _listHost.Move, AddressOf ListHost_Changed
        AddHandler _listHost.Resize, AddressOf ListHost_Changed
        AddHandler _listHost.Deactivate, AddressOf ListHost_Changed
    End Sub

    Private Sub UnhookListHost()
        If _listHost Is Nothing Then Return
        RemoveHandler _listHost.Move, AddressOf ListHost_Changed
        RemoveHandler _listHost.Resize, AddressOf ListHost_Changed
        RemoveHandler _listHost.Deactivate, AddressOf ListHost_Changed
        _listHost = Nothing
    End Sub

    Private Sub ListHost_Changed(sender As Object, e As EventArgs)
        ' Slice 0000-31: held open (help capture tool); closes when the guard is released.
        If KBot.Theming.KBotPopupGuard.KeepOpen Then
            KBot.Theming.KBotPopupGuard.CloseOnRelease(AddressOf CloseDropDown)
            Return
        End If
        CloseDropDown()
    End Sub

    ''' <summary>
    ''' A mouse press somewhere in the application while the list is open. On the list, on the box
    ''' or inside the anchor (the grid's cell) it is theirs; anywhere else it closes the list and
    ''' goes on to wherever it was aimed.
    ''' </summary>
    Private Sub OnMousePressAnywhere(hwnd As IntPtr)
        Try
            If Not DroppedDown Then Return
            Dim target As Control = Control.FromChildHandle(hwnd)
            If target IsNot Nothing Then
                If ReferenceEquals(target, _list) OrElse _list.Contains(target) Then Return
                If ReferenceEquals(target, Me) OrElse Contains(target) Then Return
            End If
            If _dropDownAnchorProvider IsNot Nothing AndAlso AnchorRect().Contains(MousePosition) Then Return
            If KBot.Theming.KBotPopupGuard.KeepOpen Then
                KBot.Theming.KBotPopupGuard.CloseOnRelease(AddressOf CloseDropDown)
                Return
            End If
            CloseDropDown()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboBox.OnMousePressAnywhere", ex)
        End Try
    End Sub

    ''' <summary>Watches the thread's mouse presses while the list is open. Never eats one.</summary>
    Private NotInheritable Class OutsideClickFilter
        Implements IMessageFilter

        Private Const WM_LBUTTONDOWN As Integer = &H201
        Private Const WM_RBUTTONDOWN As Integer = &H204
        Private Const WM_MBUTTONDOWN As Integer = &H207
        Private Const WM_NCLBUTTONDOWN As Integer = &HA1
        Private Const WM_NCRBUTTONDOWN As Integer = &HA4
        Private Const WM_NCMBUTTONDOWN As Integer = &HA7

        Private ReadOnly _owner As KBotComboBox

        Public Sub New(owner As KBotComboBox)
            _owner = owner
        End Sub

        Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
            Select Case m.Msg
                Case WM_LBUTTONDOWN, WM_RBUTTONDOWN, WM_MBUTTONDOWN,
                     WM_NCLBUTTONDOWN, WM_NCRBUTTONDOWN, WM_NCMBUTTONDOWN
                    _owner.OnMousePressAnywhere(m.HWnd)
            End Select
            Return False
        End Function
    End Class

    Protected Overrides Sub OnVisibleChanged(e As EventArgs)
        MyBase.OnVisibleChanged(e)
        If Not Visible Then CloseDropDown()
    End Sub

    Protected Overrides Sub OnParentChanged(e As EventArgs)
        MyBase.OnParentChanged(e)
        CloseDropDown()
    End Sub

    Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
        CloseDropDown()
        MyBase.OnHandleDestroyed(e)
    End Sub

    ''' <summary>The list is a window of its own: it goes with the box.</summary>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing Then
                CloseDropDown()
                UnhookListHost()
                If _list IsNot Nothing Then
                    RemoveHandler _list.RowChosen, AddressOf List_RowChosen
                    RemoveHandler _list.NewItemChosen, AddressOf List_NewItemChosen
                    _list.Dispose()
                    _list = Nothing
                End If
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

End Class
