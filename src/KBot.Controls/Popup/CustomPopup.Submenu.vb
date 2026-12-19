Option Strict On
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' The SUBMENU of a <see cref="CustomPopup"/>: a row with <see cref="CustomPopupItem.Submenu"/> and <see cref="CustomPopupItem.SubItems"/>
''' opens a second <see cref="CustomPopup"/> beside it -- the same control, the same look (the child copies the parent's), so the two
''' menus are congruent. Click, Enter or Right opens it; Left or Esc closes only it; a click on another row of the parent closes it.
''' Picking a row of the child closes both and raises <c>ItemClicked</c> on the PARENT with that row.
'''
''' <para>The child is OWNED by the parent, so closing it hands the activation back to the parent (and not to the form below, which
''' would make the parent close itself on <c>Deactivate</c>); while the child is up, the parent does not close when it loses the
''' activation to it.</para>
''' </summary>
Partial Public Class CustomPopup

    Private _child As CustomPopup
    Private _parentPopup As CustomPopup
    Private _childRowIndex As Integer = -1

    ''' <summary>True while this popup has its own submenu (shown or being shown).</summary>
    Friend ReadOnly Property HasOpenChild As Boolean
        Get
            Return _child IsNot Nothing AndAlso Not _child.IsDisposed
        End Get
    End Property

    ''' <summary>The row opens a submenu built by this popup (not by the host).</summary>
    Friend Function OpensOwnSubmenu(k_index As Integer) As Boolean
        If k_index < 0 OrElse k_index >= _items.Count Then Return False
        Dim k_item As CustomPopupItem = _items(k_index)
        Return k_item.Submenu AndAlso k_item.SubItems.Count > 0
    End Function

    ''' <summary>Opens the submenu of the row <paramref name="k_index"/> beside it; <paramref name="k_selectFirst"/> = keyboard entry.</summary>
    Friend Sub OpenSubmenu(k_index As Integer, k_selectFirst As Boolean)
        Try
            If Not OpensOwnSubmenu(k_index) OrElse _scaleSource Is Nothing Then Return
            If HasOpenChild AndAlso _childRowIndex = k_index Then Return
            CloseChild()
            Dim k_row As Rectangle = RowScreenBounds(_items(k_index).Key)
            If k_row.IsEmpty Then Return

            Dim k_sub As New CustomPopup(_items(k_index).SubItems)
            CopyLookTo(k_sub)
            k_sub._parentPopup = Me
            AddHandler k_sub.FormClosed, AddressOf ChildClosed
            _child = k_sub
            _childRowIndex = k_index
            ' Beside the row; when there is no room on the right it opens on the left of the row (the alternatives are the row's own edges).
            Dim k_at As New Point(k_row.Right, k_row.Top)
            k_sub.ShowCore(_scaleSource, k_at, k_row.Left, k_row.Bottom)
            If k_selectFirst Then k_sub.SelectEdge(True)
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.OpenSubmenu", ex)
            Throw
        End Try
    End Sub

    ' Closes the submenu, without taking this popup with it (the pointer went to another row, Left / Esc, a new submenu).
    Friend Sub CloseChild()
        Dim k_child As CustomPopup = _child
        _child = Nothing
        _childRowIndex = -1
        If k_child Is Nothing OrElse k_child.IsDisposed Then Return
        RemoveHandler k_child.FormClosed, AddressOf ChildClosed
        k_child.CloseWith(Nothing, -1)
    End Sub

    ' UI boundary (FormClosed of the child): logs and swallows. A row picked there closes this popup too, answering ITS ItemClicked;
    ' dismissed (Esc, a click): this popup stays only if it is the active window again (settled after the activation messages).
    Private Sub ChildClosed(k_sender As Object, k_e As FormClosedEventArgs)
        Try
            Dim k_child As CustomPopup = TryCast(k_sender, CustomPopup)
            If k_child Is Nothing Then Return
            RemoveHandler k_child.FormClosed, AddressOf ChildClosed
            If ReferenceEquals(_child, k_child) Then
                _child = Nothing
                _childRowIndex = -1
            End If
            If _closing OrElse IsDisposed Then Return
            Dim k_picked As CustomPopupItem = k_child.ClickedItem
            If k_picked IsNot Nothing Then
                CloseWith(k_picked, k_child.Items.IndexOf(k_picked))
                Return
            End If
            BeginInvoke(New Action(AddressOf CloseIfNotActive))
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.ChildClosed", ex)
        End Try
    End Sub

    Private Sub CloseIfNotActive()
        Try
            If Not IsDisposed AndAlso Not _closing AndAlso Not HasOpenChild AndAlso Form.ActiveForm IsNot Me Then CloseWith(Nothing, -1)
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.CloseIfNotActive", ex)
        End Try
    End Sub

    ' The child looks exactly like its parent (so the two menus are congruent).
    Private Sub CopyLookTo(k_other As CustomPopup)
        k_other.ImageSize = ImageSize
        k_other.ItemHeight = ItemHeight
        k_other.MinimumPopupWidth = MinimumPopupWidth
        k_other.MaximumPopupWidth = MaximumPopupWidth
        k_other.CornerRadius = CornerRadius
        k_other.ItemGradient = ItemGradient
        k_other.FontSizeOffset = FontSizeOffset
        k_other.IconBarVisible = IconBarVisible
        k_other.IconBarSide = IconBarSide
        k_other.IconBarColor = IconBarColor
        k_other.HoverSlideMilliseconds = HoverSlideMilliseconds
        k_other.PopupBackColor = PopupBackColor
        k_other.BorderColor = BorderColor
        k_other.ItemForeColor = ItemForeColor
        k_other.DisabledForeColor = DisabledForeColor
        k_other.HighlightBackColor = HighlightBackColor
        k_other.HighlightForeColor = HighlightForeColor
        k_other.SeparatorColor = SeparatorColor
    End Sub

End Class
