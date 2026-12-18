Option Strict On
Imports System.ComponentModel
Imports System.Text

' Input half of KBotTextTree (slice TTRN-01): mouse, selection, copy, keys and the menu on blank space.
' Every handler is a UI boundary: it logs and swallows (CONTROLS.md C7).

Partial Public NotInheritable Class KBotTextTree

    ''' <summary>A place in the text: a row and a character index in the WHOLE text of that row.</summary>
    Private Structure TextPos
        Public Node As KBotTextTreeNode
        Public Index As Integer
    End Structure

    ''' <summary>What is under a point.</summary>
    Private Enum HitRegion
        Blank
        Text
        Expander
    End Enum

    Private Structure HitInfo
        Public Region As HitRegion
        Public Node As KBotTextTreeNode
        Public Index As Integer
    End Structure

    Private _selAnchor As TextPos
    Private _selCaret As TextPos
    Private _dragging As Boolean
    Private _menu As CustomPopup

    Private Const MenuCollapseTitle As String = "collapse_title"
    Private Const MenuCollapseSubtitle As String = "collapse_subtitle"
    Private Const MenuCollapseAll As String = "collapse_all"
    Private Const MenuExpandTitle As String = "expand_title"
    Private Const MenuExpandSubtitle As String = "expand_subtitle"
    Private Const MenuExpandAll As String = "expand_all"

    ' ═══ Selection ═══════════════════════════════════════════════════════════

    Private Sub ClearSelectionCore()
        _selAnchor = Nothing
        _selCaret = Nothing
        _dragging = False
    End Sub

    Public Sub ClearSelection()
        ClearSelectionCore()
        Invalidate()
    End Sub

    ''' <summary>Is there at least one character selected?</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property HasSelection As Boolean
        Get
            Return _selAnchor.Node IsNot Nothing AndAlso _selCaret.Node IsNot Nothing AndAlso
                   (Not ReferenceEquals(_selAnchor.Node, _selCaret.Node) OrElse _selAnchor.Index <> _selCaret.Index)
        End Get
    End Property

    ''' <summary>Selects every open row.</summary>
    Public Sub SelectAll()
        Dim k_rows As List(Of KBotTextTreeNode) = VisibleRows()
        If k_rows.Count = 0 Then Return
        _selAnchor = New TextPos With {.Node = k_rows(0), .Index = 0}
        Dim k_last As KBotTextTreeNode = k_rows(k_rows.Count - 1)
        _selCaret = New TextPos With {.Node = k_last, .Index = k_last.Text.Length}
        Invalidate()
    End Sub

    Private Shared Function Before(k_a As TextPos, k_b As TextPos) As Boolean
        If k_a.Node.RowIndex <> k_b.Node.RowIndex Then Return k_a.Node.RowIndex < k_b.Node.RowIndex
        Return k_a.Index < k_b.Index
    End Function

    ''' <summary>The selected characters of one row, as [from, to) in its text. False when the row has none.</summary>
    Private Function SelectionIn(k_node As KBotTextTreeNode, ByRef k_from As Integer, ByRef k_to As Integer) As Boolean
        If Not HasSelection Then Return False
        Dim k_start As TextPos = If(Before(_selAnchor, _selCaret), _selAnchor, _selCaret)
        Dim k_end As TextPos = If(Before(_selAnchor, _selCaret), _selCaret, _selAnchor)
        If k_node.RowIndex < k_start.Node.RowIndex OrElse k_node.RowIndex > k_end.Node.RowIndex Then Return False
        k_from = If(ReferenceEquals(k_node, k_start.Node), k_start.Index, 0)
        k_to = If(ReferenceEquals(k_node, k_end.Node), k_end.Index, k_node.Text.Length)
        Return k_to > k_from
    End Function

    ''' <summary>The selected text: one row per line; with the indent (2 spaces per level, «- » on content) when asked.</summary>
    Public Function SelectedText(k_indented As Boolean) As String
        If Not HasSelection Then Return String.Empty
        EnsureLayout()
        Dim k_start As TextPos = If(Before(_selAnchor, _selCaret), _selAnchor, _selCaret)
        Dim k_end As TextPos = If(Before(_selAnchor, _selCaret), _selCaret, _selAnchor)
        Dim k_sb As New StringBuilder()
        For k_i As Integer = k_start.Node.RowIndex To k_end.Node.RowIndex
            Dim k_node As KBotTextTreeNode = _rows(k_i)
            Dim k_from As Integer = If(k_i = k_start.Node.RowIndex, k_start.Index, 0)
            Dim k_to As Integer = If(k_i = k_end.Node.RowIndex, k_end.Index, k_node.Text.Length)
            If k_to <= k_from Then Continue For
            If k_sb.Length > 0 Then k_sb.Append(Environment.NewLine)
            If k_indented Then
                k_sb.Append(" "c, 2 * k_node.Depth)
                If k_node.Kind = KBotTextTreeKind.Content AndAlso k_from = 0 Then k_sb.Append("- ")
            End If
            k_sb.Append(k_node.Text, k_from, k_to - k_from)
        Next
        Return k_sb.ToString()
    End Function

    ''' <summary>Puts the selection on the clipboard (nothing selected = nothing happens).</summary>
    Public Sub CopySelection(k_indented As Boolean)
        Try
            Dim k_text As String = SelectedText(k_indented)
            If k_text.Length > 0 Then Clipboard.SetText(k_text)
        Catch ex As Exception
            ' UI boundary: another program may hold the clipboard.
            GlobalErrorLog.Write("KBotTextTree.CopySelection", ex)
        End Try
    End Sub

    ' ═══ Hit testing ═════════════════════════════════════════════════════════

    Private Function HitTest(k_pt As Point) As HitInfo
        Dim k_hit As New HitInfo With {.Region = HitRegion.Blank}
        Dim k_rows As List(Of KBotTextTreeNode) = VisibleRows()
        Dim k_y As Integer = k_pt.Y + ScrollOffset
        Dim k_row As Integer = FindRow(k_y)
        If k_row < 0 Then Return k_hit
        Dim k_node As KBotTextTreeNode = k_rows(k_row)
        If k_y >= k_node.RowTop + k_node.RowHeight Then Return k_hit
        k_hit.Node = k_node
        If k_node.HasChildren AndAlso k_node.Kind <> KBotTextTreeKind.Header Then
            Dim k_slot As New Rectangle(k_node.TextLeft - Px(16), k_node.TextTop, Px(16), k_node.LineHeight)
            If k_slot.Contains(k_pt.X, k_y) Then
                k_hit.Region = HitRegion.Expander
                Return k_hit
            End If
        End If
        Dim k_textBottom As Integer = k_node.TextTop + k_node.LineStarts.Length * k_node.LineHeight
        If k_y < k_node.TextTop OrElse k_y >= k_textBottom Then Return k_hit
        Dim k_line As Integer = (k_y - k_node.TextTop) \ k_node.LineHeight
        Dim k_text As String = LineText(k_node, k_line)
        Dim k_font As Font = KindFont(k_node.Kind)
        Dim k_x As Integer = k_pt.X - k_node.TextLeft
        k_hit.Index = k_node.LineStarts(k_line) + CharAt(k_text, k_font, k_x)
        If k_x >= 0 AndAlso k_x <= TextWidth(k_text, k_font) Then k_hit.Region = HitRegion.Text
        Return k_hit
    End Function

    ''' <summary>The nearest place in the text to a point, even outside the rows (for a drag that leaves the surface).</summary>
    Private Function PosFromPoint(k_pt As Point) As TextPos
        Dim k_rows As List(Of KBotTextTreeNode) = VisibleRows()
        If k_rows.Count = 0 Then Return Nothing
        Dim k_y As Integer = k_pt.Y + ScrollOffset
        Dim k_row As Integer = FindRow(k_y)
        If k_row < 0 Then Return New TextPos With {.Node = k_rows(0), .Index = 0}
        Dim k_node As KBotTextTreeNode = k_rows(k_row)
        If k_row = k_rows.Count - 1 AndAlso k_y >= k_node.TextTop + k_node.LineStarts.Length * k_node.LineHeight Then
            Return New TextPos With {.Node = k_node, .Index = k_node.Text.Length}
        End If
        Dim k_line As Integer = Math.Max(0, Math.Min(k_node.LineStarts.Length - 1, (k_y - k_node.TextTop) \ k_node.LineHeight))
        Dim k_text As String = LineText(k_node, k_line)
        Dim k_index As Integer = k_node.LineStarts(k_line) + CharAt(k_text, KindFont(k_node.Kind), k_pt.X - k_node.TextLeft)
        Return New TextPos With {.Node = k_node, .Index = k_index}
    End Function

    ' ═══ Mouse ═══════════════════════════════════════════════════════════════

    Protected Overrides Sub OnMouseDown(k_e As MouseEventArgs)
        MyBase.OnMouseDown(k_e)
        Try
            Focus()
            Dim k_hit As HitInfo = HitTest(k_e.Location)
            If k_e.Button = MouseButtons.Left Then
                Select Case k_hit.Region
                    Case HitRegion.Expander
                        k_hit.Node.Expanded = Not k_hit.Node.Expanded
                    Case HitRegion.Text
                        _selAnchor = New TextPos With {.Node = k_hit.Node, .Index = k_hit.Index}
                        _selCaret = _selAnchor
                        _dragging = True
                        Capture = True
                        Invalidate()
                    Case Else
                        ClearSelection()
                End Select
            ElseIf k_e.Button = MouseButtons.Right AndAlso k_hit.Region = HitRegion.Blank Then
                ShowMenu()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotTextTree.OnMouseDown", ex)
        End Try
    End Sub

    Protected Overrides Sub OnMouseMove(k_e As MouseEventArgs)
        MyBase.OnMouseMove(k_e)
        Try
            If _dragging Then
                _selCaret = PosFromPoint(k_e.Location)
                If k_e.Y < 0 Then
                    ScrollBy(-Px(20))
                ElseIf k_e.Y > ClientSize.Height Then
                    ScrollBy(Px(20))
                End If
                Invalidate()
                Return
            End If
            Select Case HitTest(k_e.Location).Region
                Case HitRegion.Text : Cursor = Cursors.IBeam
                Case HitRegion.Expander : Cursor = Cursors.Hand
                Case Else : Cursor = Cursors.Default
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("KBotTextTree.OnMouseMove", ex)
        End Try
    End Sub

    Protected Overrides Sub OnMouseUp(k_e As MouseEventArgs)
        MyBase.OnMouseUp(k_e)
        Try
            If _dragging Then
                _dragging = False
                Capture = False
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotTextTree.OnMouseUp", ex)
        End Try
    End Sub

    ''' <summary>Double click on a title or subtitle line opens / closes it.</summary>
    Protected Overrides Sub OnMouseDoubleClick(k_e As MouseEventArgs)
        MyBase.OnMouseDoubleClick(k_e)
        Try
            If k_e.Button <> MouseButtons.Left Then Return
            Dim k_hit As HitInfo = HitTest(k_e.Location)
            If k_hit.Region = HitRegion.Text AndAlso k_hit.Node.HasChildren AndAlso
               k_hit.Node.Kind <> KBotTextTreeKind.Header Then
                k_hit.Node.Expanded = Not k_hit.Node.Expanded
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotTextTree.OnMouseDoubleClick", ex)
        End Try
    End Sub

    ' ═══ Keys ════════════════════════════════════════════════════════════════

    Protected Overrides Function IsInputKey(k_keyData As Keys) As Boolean
        Select Case k_keyData And Keys.KeyCode
            Case Keys.Up, Keys.Down, Keys.PageUp, Keys.PageDown, Keys.Home, Keys.End
                Return True
        End Select
        Return MyBase.IsInputKey(k_keyData)
    End Function

    Protected Overrides Sub OnKeyDown(k_e As KeyEventArgs)
        MyBase.OnKeyDown(k_e)
        Try
            If k_e.Control AndAlso k_e.KeyCode = Keys.C Then
                CopySelection(k_e.Shift)
                k_e.Handled = True
            ElseIf k_e.Control AndAlso k_e.KeyCode = Keys.A Then
                SelectAll()
                k_e.Handled = True
            Else
                Select Case k_e.KeyCode
                    Case Keys.Up : ScrollBy(-Px(20))
                    Case Keys.Down : ScrollBy(Px(20))
                    Case Keys.PageUp : ScrollBy(-Math.Max(1, ClientSize.Height - Px(20)))
                    Case Keys.PageDown : ScrollBy(Math.Max(1, ClientSize.Height - Px(20)))
                    Case Keys.Home : ScrollBy(-_contentHeight)
                    Case Keys.End : ScrollBy(_contentHeight)
                    Case Else : Return
                End Select
                k_e.Handled = True
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotTextTree.OnKeyDown", ex)
        End Try
    End Sub

    ' ═══ Menu on blank space ═════════════════════════════════════════════════

    Private Sub ShowMenu()
        Try
            If _menu IsNot Nothing AndAlso Not _menu.IsDisposed Then _menu.Dispose()
            _menu = New CustomPopup() With {.MinimumPopupWidth = 200, .MaximumPopupWidth = 280}
            _menu.Items.Add(New CustomPopupItem(MenuCollapseTitle, "Restrânge la Titlu"))
            _menu.Items.Add(New CustomPopupItem(MenuCollapseSubtitle, "Restrânge la Subtitlu"))
            _menu.Items.Add(New CustomPopupItem(MenuCollapseAll, "Restrânge tot"))
            _menu.Items.Add(CustomPopupItem.Separator())
            _menu.Items.Add(New CustomPopupItem(MenuExpandTitle, "Desfă la Titlu"))
            _menu.Items.Add(New CustomPopupItem(MenuExpandSubtitle, "Desfă la Subtitlu"))
            _menu.Items.Add(New CustomPopupItem(MenuExpandAll, "Desfă tot"))
            AddHandler _menu.ItemClicked, AddressOf Menu_ItemClicked
            _menu.ShowAtCursor(Me)
        Catch ex As Exception
            If _menu IsNot Nothing AndAlso Not _menu.IsDisposed Then _menu.Dispose()
            GlobalErrorLog.Write("KBotTextTree.ShowMenu", ex)
        End Try
    End Sub

    Private Sub Menu_ItemClicked(k_sender As Object, k_e As CustomPopupItemEventArgs)
        Try
            Select Case k_e.Item.Key
                Case MenuCollapseTitle : CollapseTo(KBotTextTreeKind.Title)
                Case MenuCollapseSubtitle : CollapseTo(KBotTextTreeKind.Subtitle)
                Case MenuCollapseAll : CollapseTo(KBotTextTreeKind.Title)
                Case MenuExpandTitle : ExpandTo(KBotTextTreeKind.Title)
                Case MenuExpandSubtitle : ExpandTo(KBotTextTreeKind.Subtitle)
                Case MenuExpandAll : ExpandAll()
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("KBotTextTree.Menu_ItemClicked", ex)
        End Try
    End Sub

End Class
