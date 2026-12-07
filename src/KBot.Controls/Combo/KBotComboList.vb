Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' The ONE list of <see cref="KBotComboBox"/>: opened by the arrow (every item, the selected one
''' highlighted) or by typing with <see cref="KBotComboBox.FindAsYouType"/> (only the matching
''' items). Slice 0094: before it there was also a native ComboBox list; now this window is the
''' only one, so the two ways of choosing look and behave the same.
'''
''' <para><b>It never takes the focus.</b> <c>WS_EX_NOACTIVATE</c> plus
''' <c>ShowWithoutActivation</c> plus <c>MA_NOACTIVATE</c> on a click: the caret stays in the
''' combo, the keys keep arriving there, and the combo drives this list (Up/Down/PageUp/PageDown,
''' Enter, Escape). A click on a row is reported through <see cref="RowChosen"/>.</para>
'''
''' <para>Every colour and the font are read from the owning combo at paint time, so there is
''' nothing of its own to theme; it implements <see cref="IThemedControl"/> only so the generic
''' traversal leaves it alone.</para>
''' </summary>
Friend NotInheritable Class KBotComboList
    Inherits Form
    Implements IThemedControl

    Private Const WS_EX_NOACTIVATE As Integer = &H8000000
    Private Const WS_EX_TOOLWINDOW As Integer = &H80
    Private Const CS_DROPSHADOW As Integer = &H20000
    Private Const WM_MOUSEACTIVATE As Integer = &H21
    Private Const MA_NOACTIVATE As Integer = 3

    ' Width of the scroll track, logical px. Wide enough to grab with the mouse.
    Private Const SCROLL_WIDTH As Integer = 8

    Private ReadOnly _combo As KBotComboBox
    ' _rows = the rows SHOWN; _allRows = every row the combo handed over (group headers included, the rows of a folded group too).
    Private ReadOnly _rows As New List(Of KBotComboListRow)()
    Private ReadOnly _allRows As New List(Of KBotComboListRow)()
    Private ReadOnly _collapsed As New HashSet(Of String)(StringComparer.CurrentCultureIgnoreCase)
    Private _anchor As Rectangle
    Private _minWidth As Integer
    Private _autoWidth As Integer          ' slice CC00-01: the width the rows ask for (a classification tree), device px; 0 = not used
    Private _selected As Integer = -1
    Private _top As Integer = 0

    ' Thumb drag: the offset between the press point and the thumb's top.
    Private _dragging As Boolean = False
    Private _dragOffset As Integer = 0

    ''' <summary>A row was clicked. The argument is the index in the COMBO's items.</summary>
    Public Event RowChosen(itemIndex As Integer)
    ''' <summary>The «new item» row (<see cref="KBotComboBox.OfferNewItem"/>) was clicked.</summary>
    Public Event NewItemChosen()

    Public Sub New(combo As KBotComboBox)
        ArgumentNullException.ThrowIfNull(combo)
        _combo = combo
        FormBorderStyle = FormBorderStyle.None
        ShowInTaskbar = False
        StartPosition = FormStartPosition.Manual
        ControlBox = False
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
    End Sub

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return True
        End Get
    End Property

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            cp.ExStyle = cp.ExStyle Or WS_EX_NOACTIVATE Or WS_EX_TOOLWINDOW
            cp.ClassStyle = cp.ClassStyle Or CS_DROPSHADOW
            Return cp
        End Get
    End Property

    ' A click must not activate the window: the focus -- and the caret -- stay in the combo.
    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = WM_MOUSEACTIVATE Then
            m.Result = New IntPtr(MA_NOACTIVATE)
            Return
        End If
        MyBase.WndProc(m)
    End Sub

    ''' <summary>How many rows are shown.</summary>
    Public ReadOnly Property RowCount As Integer
        Get
            Return _rows.Count
        End Get
    End Property

    ''' <summary>The highlighted row's index in the COMBO's items; -1 = none.</summary>
    Public ReadOnly Property SelectedItemIndex As Integer
        Get
            If _selected < 0 OrElse _selected >= _rows.Count Then Return -1
            Return _rows(_selected).ItemIndex
        End Get
    End Property

    ''' <summary>Is the highlighted row a group header (slice 00EF-46)? Enter or a click on it folds / unfolds the group.</summary>
    Public ReadOnly Property SelectedIsHeader As Boolean
        Get
            Return _selected >= 0 AndAlso _selected < _rows.Count AndAlso _rows(_selected).IsHeader
        End Get
    End Property

    ''' <summary>Is the highlighted row the «new item» row?</summary>
    Public ReadOnly Property SelectedIsNewItem As Boolean
        Get
            Return _selected >= 0 AndAlso _selected < _rows.Count AndAlso _rows(_selected).IsNewItem
        End Get
    End Property

    ''' <summary>
    ''' Shows <paramref name="rows"/> under (or, without room below, above) the screen rectangle
    ''' <paramref name="anchor"/>, at least <paramref name="minWidth"/> wide.
    ''' <paramref name="highlight"/> is the ROW to highlight and scroll into view (-1 = none).
    ''' </summary>
    Public Sub ShowRows(rows As List(Of KBotComboListRow), owner As Form, anchor As Rectangle,
                        minWidth As Integer, highlight As Integer, Optional k_foldAll As Boolean = False,
                        Optional k_foldDepth As Integer = -1)
        _allRows.Clear()
        _allRows.AddRange(rows)
        _anchor = anchor
        _minWidth = minWidth
        ' While the list stays open it only grows: a search that narrows the rows must not make the window jump narrower under the operator's eyes.
        Dim k_measured As Integer = MeasureAutoWidth()
        _autoWidth = If(Visible, Math.Max(_autoWidth, k_measured), k_measured)
        If k_foldDepth >= 0 Then
            ' Slice CC00-01: a tree of several levels. Folds are forgotten, every header from the depth k_foldDepth down is folded
            ' (Integer.MaxValue folds none), and the path to the highlighted row is opened so that the row is seen.
            _collapsed.Clear()
            For Each k_row As KBotComboListRow In _allRows
                If k_row.IsHeader AndAlso k_row.Depth >= k_foldDepth Then _collapsed.Add(k_row.GroupKey)
            Next
            If highlight >= 0 AndAlso highlight < _allRows.Count Then Reveal(_allRows(highlight))
        ElseIf k_foldAll Then
            ' The whole list opens with every group folded (KBotComboBox.GroupsStartCollapsed); nothing is highlighted inside a folded group.
            _collapsed.Clear()
            For Each k_row As KBotComboListRow In _allRows
                If k_row.IsHeader Then _collapsed.Add(k_row.GroupKey)
            Next
            highlight = -1
        ElseIf highlight >= 0 AndAlso highlight < _allRows.Count Then
            ' The highlighted row must be seen: a group that is folded and holds it is unfolded.
            Reveal(_allRows(highlight))
        End If
        Dim k_target As KBotComboListRow = If(highlight >= 0 AndAlso highlight < _allRows.Count, _allRows(highlight), Nothing)
        RebuildVisible()
        _selected = If(k_target IsNot Nothing, _rows.IndexOf(k_target), -1)
        _top = 0
        _dragging = False

        Place(anchor, minWidth)
        If _selected >= 0 Then EnsureVisible(_selected, centre:=True)

        If Not Visible Then
            If owner IsNot Nothing Then Show(owner) Else Show()
        End If
        Invalidate()
    End Sub

    ''' <summary>Follows the box when it moves or changes size while the list is open.</summary>
    Public Sub Reposition(anchor As Rectangle, minWidth As Integer)
        If Not Visible Then Return
        _anchor = anchor
        _minWidth = minWidth
        Place(anchor, minWidth)
        Invalidate()
    End Sub

    ' The shown rows = every row none of whose enclosing groups is folded (a plain list's headers always stay).
    Private Sub RebuildVisible()
        _rows.Clear()
        For Each k_row As KBotComboListRow In _allRows
            Dim k_hidden As Boolean = False
            For Each k_key As String In k_row.HiddenBy
                If _collapsed.Contains(k_key) Then
                    k_hidden = True
                    Exit For
                End If
            Next
            If Not k_hidden Then _rows.Add(k_row)
        Next
    End Sub

    ' Unfolds every group that encloses k_row (and, for a header, the group it opens), so the row can be seen.
    Private Sub Reveal(k_row As KBotComboListRow)
        For Each k_key As String In k_row.HiddenBy
            _collapsed.Remove(k_key)
        Next
        If k_row.GroupKey IsNot Nothing Then _collapsed.Remove(k_row.GroupKey)
    End Sub

    ''' <summary>The combo's items changed: forget which groups were folded.</summary>
    Public Sub ResetGroups()
        _collapsed.Clear()
    End Sub

    ''' <summary>Folds / unfolds the group of the highlighted header row (Enter on it).</summary>
    Public Sub ToggleSelectedHeader()
        If SelectedIsHeader Then ToggleGroup(_selected)
    End Sub

    ' Folds / unfolds the group of the header at shown row k_index; the header stays highlighted, the window takes the new height.
    Private Sub ToggleGroup(k_index As Integer)
        If k_index < 0 OrElse k_index >= _rows.Count OrElse Not _rows(k_index).IsHeader Then Return
        Dim k_header As KBotComboListRow = _rows(k_index)
        If Not _collapsed.Remove(k_header.GroupKey) Then _collapsed.Add(k_header.GroupKey)
        RebuildVisible()
        _selected = _rows.IndexOf(k_header)
        Place(_anchor, _minWidth)
        If _selected >= 0 Then EnsureVisible(_selected, centre:=False)
        Invalidate()
    End Sub

    Private Sub Place(anchor As Rectangle, minWidth As Integer)
        Dim rowH As Integer = RowHeight()
        Dim shownRows As Integer = Math.Max(1, Math.Min(_rows.Count, Math.Max(1, _combo.MaxDropDownItems)))
        Dim w As Integer = Math.Max(anchor.Width, minWidth)
        w = Math.Max(w, _autoWidth)
        Dim h As Integer = shownRows * rowH + 2

        Dim area As Rectangle = Screen.FromRectangle(anchor).WorkingArea
        Dim y As Integer = anchor.Bottom
        If _combo.FitDropDownToWorkingArea Then
            w = Math.Min(w, area.Width)
            Dim spaceBelow As Integer = Math.Max(0, area.Bottom - anchor.Bottom)
            Dim spaceAbove As Integer = Math.Max(0, anchor.Top - area.Top)
            If h > spaceBelow AndAlso spaceAbove > spaceBelow Then
                h = Math.Max(1, Math.Min(h, spaceAbove))
                y = anchor.Top - h
            Else
                h = Math.Max(1, Math.Min(h, spaceBelow))
            End If
        ElseIf y + h > area.Bottom Then
            Dim above As Integer = anchor.Top - h
            If above >= area.Top Then y = above
        End If
        Dim x As Integer = Math.Max(area.Left, Math.Min(anchor.Left, area.Right - w))
        Bounds = New Rectangle(x, y, w, h)
        _top = Math.Max(0, Math.Min(_top, MaxTop()))
    End Sub

    ''' <summary>Moves the highlight by <paramref name="delta"/> rows (a page = the visible
    ''' height), keeping it in view.</summary>
    Public Sub MoveSelection(delta As Integer)
        If _rows.Count = 0 Then Return
        _selected = Math.Max(0, Math.Min(_rows.Count - 1, If(_selected < 0, 0, _selected + delta)))
        EnsureVisible(_selected, centre:=False)
        Invalidate()
    End Sub

    ''' <summary>Highlights the first (<paramref name="toEnd"/> False) or last row.</summary>
    Public Sub MoveToEdge(toEnd As Boolean)
        If _rows.Count = 0 Then Return
        _selected = If(toEnd, _rows.Count - 1, 0)
        EnsureVisible(_selected, centre:=False)
        Invalidate()
    End Sub

    ''' <summary>Scrolls by <paramref name="rowsDelta"/> rows without moving the highlight.</summary>
    Public Sub ScrollBy(rowsDelta As Integer)
        _top = Math.Max(0, Math.Min(_top + rowsDelta, MaxTop()))
        Invalidate()
    End Sub

    ''' <summary>How many rows fit in the window.</summary>
    Public ReadOnly Property PageSize As Integer
        Get
            Return Math.Max(1, (ClientSize.Height - 2) \ Math.Max(1, RowHeight()))
        End Get
    End Property

    Private Function MaxTop() As Integer
        Return Math.Max(0, _rows.Count - PageSize)
    End Function

    Private Sub EnsureVisible(i As Integer, centre As Boolean)
        If centre AndAlso (i < _top OrElse i >= _top + PageSize) Then
            _top = i - PageSize \ 2
        Else
            If i < _top Then _top = i
            If i >= _top + PageSize Then _top = i - PageSize + 1
        End If
        _top = Math.Max(0, Math.Min(_top, MaxTop()))
    End Sub

    Private Function RowHeight() As Integer
        Return Math.Max(1, _combo.ItemHeight)
    End Function

    Private Function HasScrollBar() As Boolean
        Return _rows.Count > PageSize
    End Function

    Private Function ScrollWidthPx() As Integer
        Return If(HasScrollBar(), ThemeShapes.ScaleDpi(_combo, SCROLL_WIDTH), 0)
    End Function

    ' The scroll track and thumb, in client coordinates (inside the 1 px frame).
    Private Function TrackRect() As Rectangle
        Dim w As Integer = ScrollWidthPx()
        Return New Rectangle(ClientSize.Width - 1 - w, 1, w, Math.Max(0, ClientSize.Height - 2))
    End Function

    Private Function ThumbRect() As Rectangle
        Dim track As Rectangle = TrackRect()
        If track.Width = 0 OrElse _rows.Count = 0 Then Return Rectangle.Empty
        Dim thumbH As Integer = Math.Max(ThemeShapes.ScaleDpi(_combo, 16), track.Height * PageSize \ _rows.Count)
        thumbH = Math.Min(thumbH, track.Height)
        Dim room As Integer = Math.Max(0, track.Height - thumbH)
        Dim maxT As Integer = Math.Max(1, MaxTop())
        Return New Rectangle(track.Left, track.Top + room * _top \ maxT, track.Width, thumbH)
    End Function

    Private Function RowAt(p As Point) As Integer
        If p.Y < 1 Then Return -1
        If HasScrollBar() AndAlso p.X >= TrackRect().Left Then Return -1
        Dim i As Integer = _top + (p.Y - 1) \ RowHeight()
        Return If(i >= 0 AndAlso i < _rows.Count AndAlso i < _top + PageSize, i, -1)
    End Function

    ' =====================================================================
    ' PAINTING -- every colour comes from the combo
    ' =====================================================================

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Try
            Dim g As Graphics = e.Graphics
            Using b As New SolidBrush(_combo.BackColor)
                g.FillRectangle(b, ClientRectangle)
            End Using

            Dim rowH As Integer = RowHeight()
            Dim padX As Integer = ThemeShapes.ScaleDpi(_combo, 8)
            Dim scrollW As Integer = ScrollWidthPx()
            Dim last As Integer = Math.Min(_rows.Count - 1, _top + PageSize - 1)
            For i As Integer = _top To last
                Dim r As New Rectangle(1, 1 + (i - _top) * rowH, ClientSize.Width - 2 - scrollW, rowH)
                Dim sel As Boolean = (i = _selected)
                If sel Then
                    Using b As New SolidBrush(_combo.EffectiveSelectionBackColor)
                        g.FillRectangle(b, r)
                    End Using
                End If
                ' Slice 00EF-46: the rows of a group are indented under their header, which carries a fold triangle.
                Dim k_step As Integer = StepPx()
                ' Slice CC00-01: the indent is the row's depth (a plain grouped row is at depth 1, as before).
                Dim k_left As Integer = padX + _rows(i).Depth * k_step
                Dim textArea As New Rectangle(r.Left + k_left, r.Top, Math.Max(0, r.Width - k_left), r.Height)
                Dim fore As Color = If(sel, _combo.EffectiveSelectionForeColor, _combo.ForeColor)
                Const flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or
                                                 TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or
                                                 TextFormatFlags.SingleLine
                If _rows(i).IsHeader Then
                    ' The header sits at the row's left edge (not indented): triangle, then the group in bold.
                    Dim k_headX As Integer = padX + _rows(i).Depth * k_step
                    textArea = New Rectangle(r.Left + k_headX + k_step, r.Top, Math.Max(0, r.Width - k_headX - k_step), r.Height)
                    DrawFoldTriangle(g, New Rectangle(r.Left + k_headX, r.Top, k_step, r.Height), _collapsed.Contains(_rows(i).GroupKey), fore)
                    Using f As New Font(_combo.Font, FontStyle.Bold)
                        TextRenderer.DrawText(g, _rows(i).Caption, f, textArea, fore, flags)
                    End Using
                ElseIf _rows(i).IsNewItem Then
                    ' The «new item» row is an action, not a value: italic, so it never reads as one.
                    Using f As New Font(_combo.Font, FontStyle.Italic)
                        TextRenderer.DrawText(g, _rows(i).Caption, f, textArea, fore, flags)
                    End Using
                Else
                    TextRenderer.DrawText(g, _rows(i).Caption, _combo.Font, textArea, fore, flags)
                End If
            Next

            ' The thumb says "there is more than you see"; it can be dragged, the track paged.
            If scrollW > 0 Then
                Using b As New SolidBrush(_combo.EffectiveBorderColor)
                    g.FillRectangle(b, ThumbRect())
                End Using
            End If

            Using pen As New Pen(_combo.EffectiveBorderColor)
                g.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboList.OnPaint", ex)
        End Try
    End Sub

    ' Slice CC00-01: the width a classification tree asks for = its widest rows (indent, fold triangle, text, scroll strip), pulled into [Min, Max].
    ' Proportional text: the widest rows are among the longest captions of each depth, so only the longest few of each depth are measured. 0 = not a tree,
    ' or AutoDropDownWidth off.
    Private Function MeasureAutoWidth() As Integer
        Dim k_settings As ClasificatiiComboSettings = _combo.TreeSettings
        If k_settings Is Nothing OrElse Not k_settings.AutoDropDownWidth OrElse _allRows.Count = 0 Then Return 0
        Dim k_step As Integer = StepPx()
        Dim k_pad As Integer = ThemeShapes.ScaleDpi(_combo, 8)
        Dim k_widest As Integer = 0
        Const flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine
        Using k_bold As New Font(_combo.Font, FontStyle.Bold)
            For Each k_group As IGrouping(Of Integer, KBotComboListRow) In _allRows.GroupBy(Function(k_r) k_r.Depth)
                For Each k_row As KBotComboListRow In k_group.OrderByDescending(Function(k_r) k_r.Caption.Length).Take(12)
                    Dim k_font As Font = If(k_row.IsHeader, k_bold, _combo.Font)
                    Dim k_left As Integer = k_pad + k_row.Depth * k_step + If(k_row.IsHeader, k_step, 0)
                    k_widest = Math.Max(k_widest, k_left + TextRenderer.MeasureText(k_row.Caption, k_font, New Size(Integer.MaxValue, 0), flags).Width)
                Next
            Next
        End Using
        Dim k_wanted As Integer = k_widest + k_pad + ThemeShapes.ScaleDpi(_combo, SCROLL_WIDTH) + 2
        Dim k_min As Integer = ThemeShapes.ScaleDpi(_combo, k_settings.MinDropDownWidth)
        Dim k_max As Integer = Math.Max(k_min, ThemeShapes.ScaleDpi(_combo, k_settings.MaxDropDownWidth))
        Return Math.Max(k_min, Math.Min(k_max, k_wanted))
    End Function

    ' One indent step, device px: 16 logical for a plain group (as before), the settings' IndentStep for a classification tree.
    Private Function StepPx() As Integer
        Dim k_settings As ClasificatiiComboSettings = _combo.TreeSettings
        Return ThemeShapes.ScaleDpi(_combo, If(k_settings Is Nothing, 16, k_settings.IndentStep))
    End Function

    ' The fold triangle of a group header: pointing right when folded, down when open.
    Private Shared Sub DrawFoldTriangle(g As Graphics, k_area As Rectangle, k_folded As Boolean, k_color As Color)
        Dim k_size As Integer = Math.Max(3, k_area.Height \ 6)
        Dim k_cx As Integer = k_area.Left + k_area.Width \ 2 - 1
        Dim k_cy As Integer = k_area.Top + k_area.Height \ 2
        Dim k_points As Point()
        If k_folded Then
            k_points = {New Point(k_cx - k_size \ 2, k_cy - k_size), New Point(k_cx - k_size \ 2, k_cy + k_size), New Point(k_cx + k_size \ 2 + 1, k_cy)}
        Else
            k_points = {New Point(k_cx - k_size, k_cy - k_size \ 2), New Point(k_cx + k_size, k_cy - k_size \ 2), New Point(k_cx, k_cy + k_size \ 2 + 1)}
        End If
        Using b As New SolidBrush(k_color)
            g.FillPolygon(b, k_points)
        End Using
    End Sub

    ' =====================================================================
    ' MOUSE -- hover highlights, a click chooses, the wheel and the thumb scroll
    ' =====================================================================

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Try
            If _dragging Then
                Dim track As Rectangle = TrackRect()
                Dim thumb As Rectangle = ThumbRect()
                Dim room As Integer = Math.Max(1, track.Height - thumb.Height)
                Dim y As Integer = Math.Max(0, Math.Min(room, e.Y - _dragOffset - track.Top))
                Dim newTop As Integer = CInt(Math.Round(y * MaxTop() / CDbl(room)))
                If newTop <> _top Then
                    _top = newTop
                    Invalidate()
                End If
                Return
            End If
            Dim i As Integer = RowAt(e.Location)
            If i >= 0 AndAlso i <> _selected Then
                _selected = i
                Invalidate()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboList.OnMouseMove", ex)
        End Try
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        Try
            If e.Button <> MouseButtons.Left Then Return

            If HasScrollBar() AndAlso e.X >= TrackRect().Left Then
                Dim thumb As Rectangle = ThumbRect()
                If thumb.Contains(e.Location) Then
                    _dragging = True
                    _dragOffset = e.Y - thumb.Top
                Else
                    ScrollBy(If(e.Y < thumb.Top, -PageSize, PageSize))
                End If
                Return
            End If

            Dim i As Integer = RowAt(e.Location)
            If i < 0 Then Return
            If _rows(i).IsHeader Then
                ToggleGroup(i)
            ElseIf _rows(i).IsNewItem Then
                RaiseEvent NewItemChosen()
            Else
                RaiseEvent RowChosen(_rows(i).ItemIndex)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboList.OnMouseDown", ex)
        End Try
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        _dragging = False
    End Sub

    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        MyBase.OnMouseWheel(e)
        Try
            ScrollBy(-Math.Sign(e.Delta) * Math.Max(1, SystemInformation.MouseWheelScrollLines))
        Catch ex As Exception
            GlobalErrorLog.Write("KBotComboList.OnMouseWheel", ex)
        End Try
    End Sub

    ''' <summary>Nothing of its own to theme -- the colours are the combo's, read at paint time.</summary>
    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Invalidate()
    End Sub
End Class

''' <summary>One row of the list: what it shows and which of the combo's items it stands for.
''' The «new item» row stands for none (<see cref="ItemIndex"/> = -1).</summary>
Friend NotInheritable Class KBotComboListRow
    Public ReadOnly Property ItemIndex As Integer
    Public ReadOnly Property Caption As String
    Public ReadOnly Property IsNewItem As Boolean
    ''' <summary>Slice 00EF-46: the group this row belongs to (a header's own key too); Nothing = a plain row.</summary>
    Public ReadOnly Property GroupKey As String
    ''' <summary>Slice 00EF-46: a group header row. It stands for no item; a click or Enter folds / unfolds its group.</summary>
    Public ReadOnly Property IsHeader As Boolean
    ''' <summary>Slice CC00-01: how deep the row sits in the tree (indent = depth x one step). A plain row and a one-level header are 0, a row under a one-level header 1.</summary>
    Public ReadOnly Property Depth As Integer
    ''' <summary>Slice CC00-01: the keys of the headers that enclose the row, outermost first. The row is hidden while ANY of them is folded.</summary>
    Public ReadOnly Property HiddenBy As IReadOnlyList(Of String) = Array.Empty(Of String)()

    Public Sub New(itemIndex As Integer, caption As String)
        Me.ItemIndex = itemIndex
        Me.Caption = If(caption, String.Empty)
    End Sub

    ''' <summary>The row of item <paramref name="k_itemIndex"/> listed under the group <paramref name="k_groupKey"/>.</summary>
    Public Shared Function InGroup(k_itemIndex As Integer, k_caption As String, k_groupKey As String) As KBotComboListRow
        Dim k_row As New KBotComboListRow(k_itemIndex, k_caption)
        k_row._GroupKey = k_groupKey
        k_row._Depth = 1
        k_row._HiddenBy = New String() {k_groupKey}
        Return k_row
    End Function

    ''' <summary>Slice CC00-01: the header <paramref name="k_key"/> of a tree of several levels; shows <paramref name="k_caption"/>, sits at <paramref name="k_depth"/>
    ''' inside the headers <paramref name="k_ancestors"/> (outermost first).</summary>
    Public Shared Function NestedHeader(k_key As String, k_caption As String, k_depth As Integer, k_ancestors As IEnumerable(Of String)) As KBotComboListRow
        Dim k_row As New KBotComboListRow(-1, k_caption)
        k_row._GroupKey = k_key
        k_row._IsHeader = True
        k_row._Depth = k_depth
        k_row._HiddenBy = New List(Of String)(k_ancestors).ToArray()
        Return k_row
    End Function

    ''' <summary>Slice CC00-01: the row of item <paramref name="k_itemIndex"/> at <paramref name="k_depth"/> inside the headers <paramref name="k_ancestors"/> (outermost first).</summary>
    Public Shared Function NestedItem(k_itemIndex As Integer, k_caption As String, k_depth As Integer, k_ancestors As IEnumerable(Of String)) As KBotComboListRow
        Dim k_row As New KBotComboListRow(k_itemIndex, k_caption)
        k_row._Depth = k_depth
        k_row._HiddenBy = New List(Of String)(k_ancestors).ToArray()
        Return k_row
    End Function

    ''' <summary>The header row of the group <paramref name="k_groupKey"/>.</summary>
    Public Shared Function Header(k_groupKey As String) As KBotComboListRow
        Dim k_row As New KBotComboListRow(-1, k_groupKey)
        k_row._GroupKey = k_groupKey
        k_row._IsHeader = True
        Return k_row
    End Function

    ''' <summary>The row <see cref="KBotComboBox.OfferNewItem"/> shows when nothing matches.</summary>
    Public Shared Function NewItem(caption As String) As KBotComboListRow
        Dim r As New KBotComboListRow(-1, caption)
        r._IsNewItem = True
        Return r
    End Function
End Class
