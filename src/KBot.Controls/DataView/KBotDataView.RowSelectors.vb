Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Partial Class KBotDataView
    Private _showRowSelectors As Boolean
    Private _drawSelector As Boolean = True
    Private _rowSelectorImage As Image
    Private ReadOnly _selectedRows As New HashSet(Of KBotDataRow)
    Private _rowSelectionAnchor As KBotDataRow
    Private _lastSelectedRow As KBotDataRow
    Private _selectorPressedRow As KBotDataRow
    Private _selectorPressPoint As Point
    Private _selectorPressButton As MouseButtons
    Private _selectorDragged As Boolean
    Private _selectorOpensMenu As Boolean
    Private _selectorDragAnchor As KBotDataRow
    Private _selectorDragBase As HashSet(Of KBotDataRow)
    Private _selectorDragRemoves As Boolean
    Private _selectorScrollTimer As Timer
    Private _selectorMenu As KBotDropDownMenu
    Private _hotSelectorCorner As Boolean

    <Category("K-BOT: Body"), DefaultValue(False)>
    Public Property ShowRowSelectors As Boolean
        Get
            Return _showRowSelectors
        End Get
        Set(p_value As Boolean)
            If _showRowSelectors = p_value Then Return
            _showRowSelectors = p_value
            If Not p_value Then
                EndRowSelectorGesture()
                _selectorMenu?.Close()
                If _rowSelectionAnchor IsNot Nothing Then
                    ClearRowSelectorSelection()
                    RaiseEvent SelectionChanged(Me, EventArgs.Empty)
                End If
            End If
            LayoutChanged()
        End Set
    End Property

    <Category("K-BOT: Body"), DefaultValue(True)>
    Public Property DrawSelector As Boolean
        Get
            Return _drawSelector
        End Get
        Set(p_value As Boolean)
            If _drawSelector = p_value Then Return
            _drawSelector = p_value
            InvalidateContent()
        End Set
    End Property

    <Category("K-BOT: Body"), DefaultValue(GetType(Image), Nothing)>
    Public Property RowSelectorImage As Image
        Get
            Return _rowSelectorImage
        End Get
        Set(p_value As Image)
            _rowSelectorImage = p_value
            InvalidateContent()
        End Set
    End Property

    <Category("K-BOT: Body"), DefaultValue(False)>
    Public Property ShowRowSelectorMenu As Boolean

    ''' <summary>Completați meniul de rânduri cu acțiunile ecranului înainte de afișare.</summary>
    Public Event RowSelectorMenuOpening As EventHandler(Of KBotRowSelectorMenuEventArgs)
    Public Event RowSelectorMenuItemClicked As EventHandler(Of KBotMenuItemClickedEventArgs)

    ''' <summary>Rândurile selectate prin bandă, în ordinea grilei după sortare, filtrare și grupare.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property SelectedRows As IReadOnlyList(Of KBotDataRow)
        Get
            Dim result As New List(Of KBotDataRow)
            If _selectedRows.Count = 0 Then Return result
            EnsureBands()
            For position As Integer = 0 To _view.Count - 1
                Dim row As KBotDataRow = _rows(ModelIndexAt(position))
                If _selectedRows.Contains(row) AndAlso BandIndexOfViewPosition(position) >= 0 Then result.Add(row)
            Next
            Return result
        End Get
    End Property

    Private Function RowSelectorWidth() As Integer
        Return If(_showRowSelectors, SX(22), 0)
    End Function

    Private Function RowSelectorBandOf(p_row As KBotDataRow) As Integer
        If p_row Is Nothing Then Return -1
        Return BandIndexOfViewPosition(ViewPositionOf(_rows.IndexOf(p_row)))
    End Function

    Private Sub ClearRowSelectorSelection()
        _selectedRows.Clear()
        _rowSelectionAnchor = Nothing
        _lastSelectedRow = Nothing
    End Sub

    Private Sub SetRowSelectorRange(p_anchor As KBotDataRow, p_targetBand As Integer,
                                    p_base As HashSet(Of KBotDataRow), p_remove As Boolean)
        Dim anchorBand As Integer = RowSelectorBandOf(p_anchor)
        If anchorBand < 0 Then anchorBand = p_targetBand
        Dim rowIndex As Integer = ModelIndexAt(BandAt(p_targetBand).ViewPosition)
        If rowIndex < 0 Then Return
        Dim nextSelection As New HashSet(Of KBotDataRow)
        If p_base IsNot Nothing Then nextSelection.UnionWith(p_base)
        For bandIndex As Integer = Math.Min(anchorBand, p_targetBand) To Math.Max(anchorBand, p_targetBand)
            Dim band As KBotBand = BandAt(bandIndex)
            If band.Kind <> KBotGroupBandKind.Data Then Continue For
            Dim row As KBotDataRow = _rows(ModelIndexAt(band.ViewPosition))
            If p_remove Then
                nextSelection.Remove(row)
            Else
                nextSelection.Add(row)
            End If
        Next
        Dim changed As Boolean = Not _selectedRows.SetEquals(nextSelection)
        _selectedRows.Clear()
        _selectedRows.UnionWith(nextSelection)
        _rowSelectionAnchor = _rows(ModelIndexAt(BandAt(anchorBand).ViewPosition))
        If Not p_remove Then
            _lastSelectedRow = _rows(rowIndex)
        ElseIf _lastSelectedRow Is Nothing OrElse Not _selectedRows.Contains(_lastSelectedRow) Then
            _lastSelectedRow = SelectedRows.LastOrDefault()
        End If
        SetCurrentCell(rowIndex, Nothing, p_fromSelector:=True, p_selectionChanged:=changed)
    End Sub

    Private Function HandleRowSelectorKey(p_e As KeyEventArgs) As Boolean
        If Not _showRowSelectors OrElse Not _selectable OrElse _editing Then Return False
        If p_e.KeyCode = Keys.C AndAlso
            (p_e.Modifiers = Keys.Control OrElse p_e.Modifiers = (Keys.Control Or Keys.Shift)) Then
            If _selectedRows.Count = 0 Then Return False
            CopySelectedRows(p_e.Shift)
        ElseIf p_e.Modifiers = Keys.Control AndAlso p_e.KeyCode = Keys.V Then
            If Not CanPasteOnCurrentRow() Then Return False
            PasteSelectedRows()
        ElseIf p_e.Shift AndAlso Not p_e.Alt AndAlso _rowSelectionAnchor IsNot Nothing AndAlso
            (p_e.KeyCode = Keys.Up OrElse p_e.KeyCode = Keys.Down) Then
            Dim stepBy As Integer = If(p_e.KeyCode = Keys.Up, -1, 1)
            Dim bandIndex As Integer = AnchorBandOfRow(_currentRowIndex) + stepBy
            While bandIndex >= 0 AndAlso bandIndex < BandCount()
                If BandAt(bandIndex).Kind = KBotGroupBandKind.Data Then
                    SetRowSelectorRange(_rowSelectionAnchor, bandIndex, If(p_e.Control, _selectedRows, Nothing), False)
                    Exit While
                End If
                bandIndex += stepBy
            End While
        Else
            Return False
        End If
        p_e.Handled = True
        p_e.SuppressKeyPress = True
        Return True
    End Function

    ''' <summary>Slice DGV0-21: selects every data row now in view (after filters and collapsed groups) and keeps the current row.</summary>
    Public Sub SelectAllRows()
        If Not _showRowSelectors OrElse Not _selectable Then Return
        Try
            EnsureBands()
            Dim k_all As New HashSet(Of KBotDataRow)
            Dim k_first As KBotDataRow = Nothing
            Dim k_last As KBotDataRow = Nothing
            For k_band As Integer = 0 To BandCount() - 1
                Dim k_info As KBotBand = BandAt(k_band)
                If k_info.Kind <> KBotGroupBandKind.Data Then Continue For
                Dim k_row As KBotDataRow = _rows(ModelIndexAt(k_info.ViewPosition))
                If k_row.IsDraft Then Continue For
                k_all.Add(k_row)
                If k_first Is Nothing Then k_first = k_row
                k_last = k_row
            Next
            If k_first Is Nothing Then Return
            Dim k_changed As Boolean = Not _selectedRows.SetEquals(k_all)
            _selectedRows.Clear()
            _selectedRows.UnionWith(k_all)
            _rowSelectionAnchor = k_first
            _lastSelectedRow = k_last
            Dim k_current As KBotDataRow = If(CurrentRow IsNot Nothing AndAlso k_all.Contains(CurrentRow), CurrentRow, k_first)
            SetCurrentCell(_rows.IndexOf(k_current), Nothing, p_fromSelector:=True, p_selectionChanged:=k_changed)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.SelectAllRows", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Slice DGV0-21: the corner of the header above the selector band; a left click selects every row.</summary>
    Private Function HandleRowSelectorCornerMouseDown(p_e As MouseEventArgs) As Boolean
        If Not _showRowSelectors OrElse p_e.X < 0 OrElse p_e.X >= RowSelectorWidth() OrElse
            p_e.Y < 0 OrElse p_e.Y >= HeaderBandHeight() Then Return False
        If Not _selectable OrElse p_e.Button <> MouseButtons.Left Then Return True
        If Not CommitPendingEdit() Then Return True
        Focus()
        SelectAllRows()
        Return True
    End Function

    Private Function SelectorAt(p_location As Point) As Integer
        If Not _showRowSelectors OrElse p_location.X < 0 OrElse
            p_location.X >= Math.Min(RowSelectorWidth(), ViewportWidth()) Then Return -1
        Return RowAtPoint(p_location)
    End Function

    Private Function HandleRowSelectorMouseDown(p_e As MouseEventArgs) As Boolean
        Dim rowIndex As Integer = SelectorAt(p_e.Location)
        If rowIndex < 0 Then Return False
        If Not _selectable OrElse (p_e.Button <> MouseButtons.Left AndAlso p_e.Button <> MouseButtons.Right) Then Return True
        If p_e.Button = MouseButtons.Right AndAlso Not ShowRowSelectorMenu Then Return True
        Dim row As KBotDataRow = _rows(rowIndex)
        If Not CommitPendingEdit() Then Return True
        Dim bandIndex As Integer = RowSelectorBandOf(row)
        If bandIndex < 0 Then Return True
        Focus()

        Dim modifiers As Keys = ModifierKeys
        Dim ctrl As Boolean = (modifiers And Keys.Control) <> Keys.None AndAlso p_e.Button = MouseButtons.Left
        Dim shift As Boolean = (modifiers And Keys.Shift) <> Keys.None AndAlso p_e.Button = MouseButtons.Left
        _selectorPressedRow = row
        _selectorPressPoint = p_e.Location
        _selectorPressButton = p_e.Button
        _selectorDragged = False
        _selectorOpensMenu = ShowRowSelectorMenu AndAlso
            (p_e.Button = MouseButtons.Right OrElse (Not _drawSelector AndAlso _rowSelectorImage IsNot Nothing AndAlso
                Not ctrl AndAlso Not shift AndAlso RowSelectorGlyphRect(
                    HeaderBandHeight() + BandAt(bandIndex).Top - VScrollOffset()).Contains(p_e.Location)))
        Dim anchor As KBotDataRow = If(_rowSelectionAnchor, CurrentRow)
        _selectorDragAnchor = If(shift AndAlso RowSelectorBandOf(anchor) >= 0, anchor, row)
        _selectorDragBase = If(ctrl, New HashSet(Of KBotDataRow)(_selectedRows), Nothing)
        _selectorDragRemoves = ctrl AndAlso Not shift AndAlso _selectedRows.Contains(row)
        If Not (_selectorOpensMenu AndAlso _selectedRows.Contains(row)) Then
            SetRowSelectorRange(_selectorDragAnchor, bandIndex, _selectorDragBase, _selectorDragRemoves)
        End If
        Capture = True
        Return True
    End Function

    Private Function HandleRowSelectorMouseMove(p_e As MouseEventArgs) As Boolean
        If _selectorPressedRow Is Nothing Then Return False
        If _selectorPressButton = MouseButtons.Right Then Return True
        Dim dragSize As Size = SystemInformation.DragSize
        Dim stillClick As Boolean = Math.Abs(p_e.X - _selectorPressPoint.X) < Math.Max(1, dragSize.Width \ 2) AndAlso
                                    Math.Abs(p_e.Y - _selectorPressPoint.Y) < Math.Max(1, dragSize.Height \ 2)
        If Not _selectorDragged AndAlso stillClick AndAlso SelectorAt(p_e.Location) = _rows.IndexOf(_selectorPressedRow) Then Return True
        _selectorDragged = True
        Dim direction As Integer = SelectorScrollDirection(p_e.Y)
        If direction <> 0 AndAlso _vScrollShown Then
            If _selectorScrollTimer Is Nothing Then
                _selectorScrollTimer = New Timer(components) With {.Interval = 55}
                AddHandler _selectorScrollTimer.Tick, AddressOf ScrollRowSelector
            End If
            _selectorScrollTimer.Start()
        Else
            _selectorScrollTimer?.Stop()
        End If
        ExtendRowSelector(p_e.Y)
        Return True
    End Function

    Private Function SelectorScrollDirection(p_y As Integer) As Integer
        Dim margin As Integer = Math.Min(SY(12), ViewportHeight() \ 3)
        If p_y < HeaderBandHeight() + margin Then Return -1
        If p_y >= FooterBandTop() - margin Then Return 1
        Return 0
    End Function

    Private Sub ScrollRowSelector(p_sender As Object, p_e As EventArgs)
        Try
            If _selectorPressedRow Is Nothing OrElse Not Capture OrElse Not _vScrollShown Then
                EndRowSelectorGesture()
                Return
            End If
            Dim y As Integer = PointToClient(System.Windows.Forms.Cursor.Position).Y
            Dim direction As Integer = SelectorScrollDirection(y)
            If direction = 0 Then
                _selectorScrollTimer.Stop()
                Return
            End If
            Dim maxOffset As Integer = Math.Max(0, vScroll.Maximum - vScroll.LargeChange + 1)
            vScroll.Value = Math.Clamp(vScroll.Value + direction * _rowHeight, 0, maxOffset)
            ExtendRowSelector(If(direction < 0, HeaderBandHeight(), FooterBandTop() - 1))
        Catch ex As Exception
            EndRowSelectorGesture()
            GlobalErrorLog.Write("KBotDataView.ScrollRowSelector", ex)
        End Try
    End Sub

    Private Sub ExtendRowSelector(p_y As Integer)
        If ViewportHeight() = 0 OrElse ContentHeight() = 0 Then Return
        Dim viewY As Integer = Math.Clamp(p_y, HeaderBandHeight(), FooterBandTop() - 1)
        Dim bandIndex As Integer = BandIndexAtOffset(Math.Min(ContentHeight() - 1, viewY - HeaderBandHeight() + VScrollOffset()))
        Dim stepBy As Integer = If(viewY >= _selectorPressPoint.Y, -1, 1)
        If p_y < HeaderBandHeight() Then stepBy = 1
        If p_y >= FooterBandTop() - 1 Then stepBy = -1
        While bandIndex >= 0 AndAlso bandIndex < BandCount()
            If BandAt(bandIndex).Kind = KBotGroupBandKind.Data Then
                SetRowSelectorRange(_selectorDragAnchor, bandIndex, _selectorDragBase, _selectorDragRemoves)
                Return
            End If
            bandIndex += stepBy
        End While
    End Sub

    Private Function HandleRowSelectorMouseUp(p_e As MouseEventArgs) As Boolean
        Dim rowIndex As Integer = SelectorAt(p_e.Location)
        If _selectorPressedRow Is Nothing OrElse p_e.Button <> _selectorPressButton Then Return False
        Dim openMenu As Boolean = _selectorOpensMenu AndAlso Not _selectorDragged AndAlso
                                  rowIndex >= 0 AndAlso ReferenceEquals(_rows(rowIndex), _selectorPressedRow)
        EndRowSelectorGesture()
        Capture = False
        If openMenu Then OpenRowSelectorMenu()
        Return True
    End Function

    Private Sub EndRowSelectorGesture()
        _selectorScrollTimer?.Stop()
        _selectorPressedRow = Nothing
        _selectorDragAnchor = Nothing
        _selectorDragBase = Nothing
    End Sub

    Private Sub OpenRowSelectorMenu()
        Dim selection As IReadOnlyList(Of KBotDataRow) = SelectedRows
        Dim anchor As KBotDataRow = _lastSelectedRow
        If RowSelectorBandOf(anchor) < 0 Then anchor = selection.LastOrDefault()
        Dim bandIndex As Integer = RowSelectorBandOf(anchor)
        If bandIndex < 0 Then Return
        Dim anchorIndex As Integer = ModelIndexAt(BandAt(bandIndex).ViewPosition)
        EnsureVisible(anchorIndex)
        If _selectorMenu Is Nothing Then
            _selectorMenu = New KBotDropDownMenu(components)
            AddHandler _selectorMenu.ItemClicked, AddressOf OnRowSelectorMenuItemClicked
        End If
        _selectorMenu.Close()
        _selectorMenu.Items.Clear()
        _selectorMenu.Items.Add(New KBotMenuItem("copy", "Copiază") With {
            .ShortcutText = "Ctrl+C", .Enabled = selection.Any(Function(p_row) Not p_row.IsDraft)})
        _selectorMenu.Items.Add(New KBotMenuItem("paste", "Lipește") With {
            .ShortcutText = "Ctrl+V", .Enabled = CanPasteOnCurrentRow() AndAlso HasRowClipboardData()})
        Dim args As New KBotRowSelectorMenuEventArgs(anchor, selection, _selectorMenu.Items)
        RaiseEvent RowSelectorMenuOpening(Me, args)
        If args.Cancel OrElse _selectorMenu.Items.Count = 0 Then Return
        Dim band As KBotBand = BandAt(bandIndex)
        Dim y As Integer = HeaderBandHeight() + band.Top - VScrollOffset()
        _selectorMenu.ShowAt(Me, PointToScreen(New Point(RowSelectorWidth(), y)))
    End Sub

    Private Sub OnRowSelectorMenuItemClicked(p_sender As Object, p_e As KBotMenuItemClickedEventArgs)
        Select Case p_e.Item.Key
            Case "copy"
                CopySelectedRows()
            Case "paste"
                PasteSelectedRows()
            Case Else
                RaiseEvent RowSelectorMenuItemClicked(Me, p_e)
        End Select
    End Sub

    Private Function RowSelectorGlyphRect(p_y As Integer) As Rectangle
        Dim size As Integer = Math.Max(1, Math.Min(Math.Min(SX(14), SY(14)), _rowHeight - 2))
        Return New Rectangle((RowSelectorWidth() - size) \ 2, p_y + (_rowHeight - size) \ 2, size, size)
    End Function

    ''' <summary>Slice DGV0-21: header cell above the selector band: plain header, with the same hover wash as the other header cells.</summary>
    Private Sub DrawRowSelectorCorner(p_g As Graphics, p_headerH As Integer)
        Dim k_width As Integer = RowSelectorWidth()
        If k_width <= 0 OrElse p_headerH <= 0 Then Return
        Dim k_rect As New Rectangle(0, 0, k_width, p_headerH)
        FillBand(p_g, k_rect, _bHeaderBack, _cHeaderGradientEnd)
        If _hotSelectorCorner AndAlso _resizingColumn Is Nothing AndAlso Not KBotDesignTime.IsDesignTime(Me) Then
            Using k_hoverBrush As New SolidBrush(HeaderCellHoverColor())
                p_g.FillRectangle(k_hoverBrush, k_rect)
            End Using
        End If
        Using k_separator As New Pen(_cHeaderSep)
            p_g.DrawLine(k_separator, k_width - 1, 0, k_width - 1, p_headerH - 1)
        End Using
    End Sub

    Private Sub SetHotSelectorCorner(p_hot As Boolean)
        If p_hot = _hotSelectorCorner Then Return
        _hotSelectorCorner = p_hot
        Invalidate(New Rectangle(0, 0, Math.Max(1, RowSelectorWidth()), Math.Max(1, HeaderBandHeight())))
    End Sub

    Private Sub DrawRowSelector(p_g As Graphics, p_row As KBotDataRow, p_rowIndex As Integer, p_y As Integer,
                                p_selected As Boolean, p_enabled As Boolean)
        Dim width As Integer = RowSelectorWidth()
        If width <= 0 Then Return
        Dim color As Color = If(p_selected, _cSelText, _cHeaderText)
        p_g.FillRectangle(If(p_selected, _bSelBack, _bHeaderBack), 0, p_y, width, _rowHeight)
        Using separator As New Pen(_cHeaderSep)
            p_g.DrawLine(separator, width - 1, p_y, width - 1, p_y + _rowHeight - 1)
        End Using
        Dim glyph As Rectangle = RowSelectorGlyphRect(p_y)
        If Not _drawSelector Then
            If _rowSelectorImage IsNot Nothing Then p_g.DrawImage(_rowSelectorImage, glyph)
            Return
        End If
        Dim cx As Integer = glyph.Left + glyph.Width \ 2
        Dim cy As Integer = glyph.Top + glyph.Height \ 2
        Dim radius As Integer = Math.Max(2, glyph.Width \ 3)
        Using brush As New SolidBrush(color), stroke As New Pen(color, Math.Max(1, SX(1)))
            If Not p_enabled Then
                p_g.DrawArc(stroke, cx - radius + 1, cy - radius - 1, 2 * radius - 2, 2 * radius, 180, 180)
                p_g.FillRectangle(brush, cx - radius, cy, 2 * radius + 1, radius + 1)
            ElseIf _editing AndAlso p_rowIndex = _editRowIndex Then
                p_g.FillPolygon(brush, {
                    New Point(cx - radius, cy + radius), New Point(cx - radius + 1, cy),
                    New Point(cx + radius - 1, cy - radius), New Point(cx + radius + 1, cy - radius + 2),
                    New Point(cx, cy + radius - 1)})
            ElseIf p_row.IsDraft Then
                p_g.DrawLine(stroke, cx, cy - radius, cx, cy + radius)
                p_g.DrawLine(stroke, cx - radius, cy - radius + 1, cx + radius, cy + radius - 1)
                p_g.DrawLine(stroke, cx - radius, cy + radius - 1, cx + radius, cy - radius + 1)
            ElseIf p_rowIndex = _currentRowIndex Then
                p_g.FillPolygon(brush, {
                    New Point(cx - radius, cy - radius), New Point(cx + radius, cy),
                    New Point(cx - radius, cy + radius)})
            End If
        End Using
    End Sub
End Class
