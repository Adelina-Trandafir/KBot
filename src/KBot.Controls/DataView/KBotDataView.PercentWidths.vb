Option Strict On
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' Slice AV02-05: column widths in percent. A grid is in this mode as soon as one of its columns has
''' a <see cref="KBotDataColumn.WidthPercent"/> (not -1); the pixel mode (auto-size, fill, shrink) is then not run.
'''
''' <para>Rules. The ELASTIC column is the fill column of <see cref="ColumnFillMode"/> (First / Last / Specific), else the last
''' visible column. A column with WidthPercent = -1 keeps its pixel width (authored, or measured when it sizes to content).
''' Slice DGV0-07: Base (the 100 %) = available width - the pixel columns - the Width of the elastic column. A percent column takes
''' its percent of the base, never under its MinWidth. The elastic column has its Width PLUS what the percent columns leave of the
''' 100 %, so it is never under its Width (or MinWidth, if larger); its own percent is ignored. The percentages of the visible
''' columns cannot be set above 100 together. When the columns do not fit, the AutoHide columns are dropped (rightmost first), then
''' the horizontal scrollbar shows.</para>
'''
''' <para>Dragging an edge. Slice DGV0-10: an edge between TWO columns that are not the elastic one moves width from one to the other
''' (the column on the left of the edge grows as the mouse goes right, the other shrinks by the same amount): their sum stays the same,
''' so the elastic column is not touched and the drag stops only at the MinWidth / MaxWidth of the two.</para>
'''
''' <para>An edge that has the elastic column on one side (slice AV02-05): the room comes from the elastic column and the drag stops when
''' that one is back at its Width. An edge left of the elastic column resizes the column on its left; an edge at or right of it resizes
''' the column on its right (the mouse counts backwards), so the edge always follows the mouse. The right edge of the last column
''' cannot be dragged.</para>
'''
''' <para>Slice DGV0-05: the Visual Studio designer shows the same layout. There the computed widths are kept apart
''' (<see cref="KBotDataColumn.PreviewWidthPx"/>), because the designer saves whatever <c>Width</c> says.</para>
''' </summary>
Partial Class KBotDataView

    ' Painted widths (device px) of the percent columns when the running drag started.
    Private ReadOnly _resizeStartPercentPx As New Dictionary(Of KBotDataColumn, Integer)()

    ' Slice DGV0-10: the running drag moves width between _resizingColumn and this column (Nothing = the room comes from the elastic
    ' column). _resizePairTotalPx is the sum of their painted widths when the drag started; it is kept, so rounding cannot drift.
    Private _resizePartner As KBotDataColumn
    Private _resizePairTotalPx As Integer

    ' A column's WidthPercent was set by the caller. Boundary (property grid): log and swallow.
    Friend Sub OnColumnPercentChanged()
        Try
            If _initializing Then Return
            InvalidateHeaderHeight()
            LayoutChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnColumnPercentChanged", ex)
        End Try
    End Sub

    Private Function UsesPercentWidths() As Boolean
        For Each c In _columns
            If c.IsPercent Then Return True
        Next
        Return False
    End Function

    ' For the text of a column in the designer's collection dialog (slice DGV0-05).
    Friend Function IsElasticOfPercentGrid(k_column As KBotDataColumn) As Boolean
        Return UsesPercentWidths() AndAlso ElasticColumn(VisibleColumns()) Is k_column
    End Function

    ' The column that takes what the others leave.
    Private Function ElasticColumn(vis As List(Of KBotDataColumn)) As KBotDataColumn
        If vis.Count = 0 Then Return Nothing
        Return If(FillTargetColumn(vis), vis(vis.Count - 1))
    End Function

    ' What the elastic column has before any share of the 100 %: its Width (or MinWidth, if larger).
    Private Shared Function ElasticFloorPx(k_elastic As KBotDataColumn) As Integer
        Return Math.Max(k_elastic.AuthoredWidthPx, k_elastic.EffectiveMinWidthPx)
    End Function

    ' The width (device px) the percentages are taken from: the 100 %.
    Private Function PercentBase(vis As List(Of KBotDataColumn), k_elastic As KBotDataColumn) As Integer
        Dim k_base As Integer = AutoSizeAvailableWidth() - ElasticFloorPx(k_elastic)
        For Each c In vis
            If c IsNot k_elastic AndAlso Not c.IsPercent Then k_base -= c.WidthPx
        Next
        Return Math.Max(0, k_base)
    End Function

    ' ── The figures behind the percentages (slice DGV0-07) ───────────────────────

    ' The percentages of the visible columns, the elastic one left out.
    Private Shared Function PercentSum(vis As List(Of KBotDataColumn), k_elastic As KBotDataColumn) As Decimal
        Dim k_sum As Decimal = 0D
        For Each c In vis
            If c IsNot k_elastic AndAlso c.IsPercent Then k_sum += c.WidthPercent
        Next
        Return k_sum
    End Function

    ' What the percent of one column must leave room for. 0 for a column whose percent does not count (elastic or not visible).
    Friend Function PercentOfOthers(k_column As KBotDataColumn) As Decimal
        If k_column.Visible <> KBotColumnVisibility.Visible Then Return 0D
        Dim k_elastic As KBotDataColumn = ElasticColumn(VisibleColumns())
        If k_column Is k_elastic Then Return 0D
        Dim k_sum As Decimal = 0D
        For Each c In _columns
            If c Is k_column OrElse c Is k_elastic Then Continue For
            If c.Visible = KBotColumnVisibility.Visible AndAlso c.IsPercent Then k_sum += c.WidthPercent
        Next
        Return k_sum
    End Function

    ' The share of the elastic column: what the others leave of 100.
    Friend Function ElasticShare() As Decimal
        Dim vis As List(Of KBotDataColumn) = VisibleColumns()
        Return Math.Max(0D, 100D - PercentSum(vis, ElasticColumn(vis)))
    End Function

    ' The base (what is left after the pixel columns), in logical px, at the present width of the grid.
    Friend Function PercentBaseText() As String
        Dim vis As List(Of KBotDataColumn) = VisibleColumns()
        If Not UsesPercentWidths() OrElse vis.Count = 0 Then Return "-"
        Return $"{UnscaleX(PercentBase(vis, ElasticColumn(vis)))} px"
    End Function

    ' How much of the 100 the percent columns have taken.
    Friend Function PercentTotalText() As String
        Dim vis As List(Of KBotDataColumn) = VisibleColumns()
        If Not UsesPercentWidths() OrElse vis.Count = 0 Then Return "-"
        Return $"{PercentSum(vis, ElasticColumn(vis)):0.00} %"
    End Function

    ' Designer only: the figures, in the lower left corner of the grid. Covered by the boundary of OnPaint.
    Private Sub DrawPercentFigures(g As Graphics)
        Dim k_text As String = PercentBaseText() & Environment.NewLine & PercentTotalText()
        Dim k_size As Size = TextRenderer.MeasureText(k_text, Font)
        Dim k_pad As Integer = ScaleDpi(6)
        Dim k_box As New Rectangle(k_pad, Math.Max(0, ClientSize.Height - FooterBandHeight() - k_size.Height - 3 * k_pad),
                                   k_size.Width + 2 * k_pad, k_size.Height + 2 * k_pad)
        g.FillRectangle(_bHeaderBack, k_box)
        If _pGridLine IsNot Nothing Then g.DrawRectangle(_pGridLine, k_box)
        TextRenderer.DrawText(g, k_text, Font, Rectangle.Inflate(k_box, -k_pad, -k_pad), _cHeaderText, TextFormatFlags.Left)
    End Sub

    ' The layout pass of the percent mode. Layout boundary: log and swallow, like PerformAutoSize.
    Private Sub PerformPercentLayout()
        _inAutoLayout = True
        Try
            ClearAutoHiddenState()

            ' A WhenRoom column stays shown only while everything still fits with it.
            If _showColumnsWhenRoom Then
                For Each c In _columns
                    If c.Visible <> KBotColumnVisibility.WhenRoom Then Continue For
                    c.AutoShown = True
                    If Not ApplyPercentWidths(VisibleColumns()) Then c.AutoShown = False
                Next
            End If

            Dim vis As List(Of KBotDataColumn) = VisibleColumns()
            Do While Not ApplyPercentWidths(vis)
                Dim k_elastic As KBotDataColumn = ElasticColumn(vis)
                Dim k_dropped As KBotDataColumn = vis.LastOrDefault(Function(k_c) k_c.AutoHide AndAlso k_c IsNot k_elastic)
                If k_dropped Is Nothing Then Exit Do
                k_dropped.AutoHidden = True
                vis = VisibleColumns()
            Loop
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.PerformPercentLayout", ex)
        Finally
            ' In Finally: computed widths must never stay in Width in the designer, which would save them.
            If KBotDesignTime.IsDesignTime(Me) Then KeepAsDesignPreview()
            _inAutoLayout = False
        End Try
    End Sub

    ' The designer: keep what was computed only for painting, and give every column its authored width back.
    Private Sub KeepAsDesignPreview()
        For Each c In _columns
            Dim k_painted As Integer = c.WidthPx
            c.LayoutExtraPx = 0
            c.RestoreAuthoredWidth()
            c.PreviewWidthPx = k_painted
        Next
    End Sub

    ' Writes the widths of the given columns. True = they fit in the available width.
    Private Function ApplyPercentWidths(vis As List(Of KBotDataColumn)) As Boolean
        Dim k_elastic As KBotDataColumn = ElasticColumn(vis)
        If k_elastic Is Nothing Then Return True

        ' 1) The pixel columns: they decide the base.
        For Each c In vis
            c.LayoutExtraPx = 0
            If c Is k_elastic OrElse c.IsPercent Then Continue For
            c.RestoreAuthoredWidth()
            If Not c.UserSized AndAlso EffectiveAutoSizeMode(c) = KBotAutoSizeMode.ToContent Then
                c.SetLayoutWidthAtLeast(MeasureColumnToContent(c))
            End If
        Next

        ' 2) The percent columns.
        Dim k_base As Integer = PercentBase(vis, k_elastic)
        For Each c In vis
            If c Is k_elastic OrElse Not c.IsPercent Then Continue For
            c.SetLayoutWidthAtMost(CInt(Math.Floor(k_base * c.WidthPercent / 100D)))
        Next

        ' 3) The elastic column: its Width plus the rest, and the few pixels lost to rounding.
        Dim k_available As Integer = AutoSizeAvailableWidth()
        Dim k_others As Integer = SumWidths(vis) - k_elastic.WidthPx
        k_elastic.SetLayoutWidthAtMost(Math.Max(ElasticFloorPx(k_elastic), k_available - k_others))
        Dim k_gap As Integer = k_available - SumWidths(vis)
        If k_gap > 0 AndAlso k_gap <= CInt(Math.Ceiling(DpiScaleX)) Then k_elastic.LayoutExtraPx = k_gap
        Return SumWidths(vis) <= k_available
    End Function

    ' ── Dragging an edge ─────────────────────────────────────────────────────────

    ' Which column the edge at the right of k_edge resizes; k_direction = -1 when the mouse counts backwards. Nothing = fixed edge.
    Private Function PercentResizeColumn(k_edge As KBotDataColumn, ByRef k_direction As Integer) As KBotDataColumn
        ' Slice DGV0-10: two columns that are not the elastic one share the width; the edge belongs to the column on its left.
        If PairPartnerOf(k_edge) IsNot Nothing Then
            k_direction = 1
            Return k_edge
        End If
        Dim vis As List(Of KBotDataColumn) = VisibleColumns()
        Dim k_edgeAt As Integer = vis.IndexOf(k_edge)
        If k_edgeAt < vis.IndexOf(ElasticColumn(vis)) Then Return k_edge
        If k_edgeAt + 1 >= vis.Count Then Return Nothing
        k_direction = -1
        Return vis(k_edgeAt + 1)
    End Function

    ' Slice DGV0-10: the column on the right of the edge of k_edge when neither of the two is the elastic column and both can be
    ' resized. Nothing = the edge has the elastic column on a side (or is the last one): the older rule.
    Private Function PairPartnerOf(k_edge As KBotDataColumn) As KBotDataColumn
        Dim vis As List(Of KBotDataColumn) = VisibleColumns()
        Dim k_elastic As KBotDataColumn = ElasticColumn(vis)
        Dim k_edgeAt As Integer = vis.IndexOf(k_edge)
        If k_elastic Is Nothing OrElse k_edgeAt < 0 OrElse k_edgeAt + 1 >= vis.Count Then Return Nothing
        Dim k_next As KBotDataColumn = vis(k_edgeAt + 1)
        If k_edge Is k_elastic OrElse k_next Is k_elastic Then Return Nothing
        Return If(k_next.Resizable, k_next, Nothing)
    End Function

    Private Sub BeginPercentResize()
        _resizeStartPercentPx.Clear()
        For Each c In VisibleColumns()
            If c.IsPercent Then _resizeStartPercentPx(c) = c.WidthPx
        Next
        ' Slice DGV0-10: _resizingColumn is already set by the caller.
        _resizePartner = Nothing
        If _resizingColumn IsNot Nothing AndAlso UsesPercentWidths() AndAlso _resizeDirection = 1 Then
            _resizePartner = PairPartnerOf(_resizingColumn)
            If _resizePartner IsNot Nothing Then _resizePairTotalPx = _resizingColumn.WidthPx + _resizePartner.WidthPx
        End If
    End Sub

    ' One mouse move of a drag. The caller runs the layout pass afterwards.
    Private Sub ResizeInPercentMode(k_column As KBotDataColumn, k_targetPx As Integer)
        Dim vis As List(Of KBotDataColumn) = VisibleColumns()
        Dim k_elastic As KBotDataColumn = ElasticColumn(vis)
        If k_elastic Is Nothing OrElse k_column Is k_elastic Then Return
        If _resizePartner IsNot Nothing Then
            ResizePairInPercentMode(vis, k_elastic, k_column, _resizePartner, k_targetPx)
            Return
        End If

        Dim k_room As Integer = Math.Max(0, k_elastic.WidthPx - ElasticFloorPx(k_elastic))
        Dim k_px As Integer = Math.Min(k_targetPx, Math.Min(k_column.WidthPx + k_room, k_column.MaxWidthPx))
        k_px = Math.Max(k_px, k_column.EffectiveMinWidthPx)
        ' Nothing to change: writing would only add rounding to the percent the column already has.
        If k_px = k_column.WidthPx Then Return

        If k_column.IsPercent Then
            Dim k_base As Integer = PercentBase(vis, k_elastic)
            If k_base > 0 Then k_column.SetWidthPercentFromDrag(PercentFor(k_px, k_base))
            Return
        End If

        ' A pixel column. Its change moves the base, so the percent columns get new percentages that keep their width on screen.
        k_column.Width = CInt(Math.Floor(k_px / DpiScaleX))
        k_column.UserSized = True
        Dim k_newBase As Integer = PercentBase(vis, k_elastic)
        If k_newBase <= 0 Then Return
        For Each k_pair In _resizeStartPercentPx
            ' A column held at its MinWidth keeps its percent: that width does not come from it.
            If k_pair.Key Is k_elastic OrElse k_pair.Value <= k_pair.Key.EffectiveMinWidthPx Then Continue For
            k_pair.Key.SetWidthPercentFromDrag(PercentFor(k_pair.Value, k_newBase))
        Next
    End Sub

    ' Slice DGV0-10: one mouse move of a drag between two columns that are not the elastic one. k_left follows the mouse, k_right gets
    ' what k_left gives or takes; their sum (_resizePairTotalPx) never changes, so the elastic column stays as it is.
    Private Sub ResizePairInPercentMode(vis As List(Of KBotDataColumn), k_elastic As KBotDataColumn, k_left As KBotDataColumn,
                                        k_right As KBotDataColumn, k_targetPx As Integer)
        Dim k_low As Integer = Math.Max(k_left.EffectiveMinWidthPx, _resizePairTotalPx - k_right.MaxWidthPx)
        Dim k_high As Integer = Math.Min(k_left.MaxWidthPx, _resizePairTotalPx - k_right.EffectiveMinWidthPx)
        If k_high < k_low Then Return
        Dim k_leftPx As Integer = Math.Min(Math.Max(k_targetPx, k_low), k_high)
        Dim k_rightPx As Integer = _resizePairTotalPx - k_leftPx
        ' Nothing to change: writing would only add rounding to the percent the columns already have.
        If k_leftPx = k_left.WidthPx Then Return

        ' The pixel columns first: they decide the base the percents are taken from.
        Dim k_pixelWritten As Boolean = False
        For Each k_pair In {New KeyValuePair(Of KBotDataColumn, Integer)(k_left, k_leftPx),
                            New KeyValuePair(Of KBotDataColumn, Integer)(k_right, k_rightPx)}
            If k_pair.Key.IsPercent Then Continue For
            k_pair.Key.Width = CInt(Math.Floor(k_pair.Value / DpiScaleX))
            k_pair.Key.UserSized = True
            k_pixelWritten = True
        Next

        Dim k_base As Integer = PercentBase(vis, k_elastic)
        If k_base <= 0 Then Return
        If k_left.IsPercent Then k_left.SetWidthPercentFromDrag(PercentFor(k_leftPx, k_base))
        If k_right.IsPercent Then k_right.SetWidthPercentFromDrag(PercentFor(k_rightPx, k_base))
        If Not k_pixelWritten Then Return

        ' A pixel column moved the base: the other percent columns get percentages that keep their width on screen.
        For Each k_start In _resizeStartPercentPx
            If k_start.Key Is k_elastic OrElse k_start.Key Is k_left OrElse k_start.Key Is k_right Then Continue For
            If k_start.Value <= k_start.Key.EffectiveMinWidthPx Then Continue For
            k_start.Key.SetWidthPercentFromDrag(PercentFor(k_start.Value, k_base))
        Next
    End Sub

    ' Rounded UP to two decimals, so that the pass (which rounds the pixels down) gives the same width back.
    Private Shared Function PercentFor(k_px As Integer, k_base As Integer) As Decimal
        Dim k_percent As Decimal = Math.Ceiling(k_px * 10000D / k_base) / 100D
        Return Math.Min(100D, Math.Max(0.01D, k_percent))
    End Function

End Class
