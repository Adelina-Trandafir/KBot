Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' Slice DGV0-12: a header on TWO rows. A column with <see cref="KBotDataColumn.HeaderGroup"/> set sits in the lower row; the neighbouring
''' visible columns that carry the same text share ONE cell in the upper row (the group title). A column without a group takes both rows,
''' its title centred on the whole band as before. With no group on any visible column nothing changes: one row, the old height.
'''
''' <para>The band is the upper row (<see cref="KBotDataView.HeaderHeight"/>, DPI scaled) plus the lower one (what a single-row header
''' measures). Everything that starts below the header (rows, bars, hit tests) already asks <c>HeaderBandHeight()</c>, so it follows.
''' A group never crosses the frozen / scrolled boundary: each side draws its own piece (title included), so a title is never doubled.
''' The group title takes the font and the alignment of the first column of the group (<see cref="KBotDataColumn.HeaderTextAlign"/>).</para>
'''
''' <para>The group cell is not a column: a click on it raises no <c>HeaderClick</c> (no sort), its edges do not resize, it has no icons,
''' no funnel and no title tip. The column cells under it work as always.</para>
''' </summary>
Partial Class KBotDataView

    ' One group cell: neighbouring visible columns, in ONE band (frozen or scrolled), with the same HeaderGroup text.
    ' Left / Right are client X; a scrolled span may reach under the frozen band or past the viewport (the paint clips it).
    Private Structure HeaderSpan
        Public Text As String
        Public First As KBotDataColumn
        Public Left As Integer
        Public Right As Integer
        Public Frozen As Boolean
    End Structure

    ' Height of the upper row of the band (0 = no visible column has a group). Set by MeasureHeaderBandHeight, together with the band.
    Private _headerGroupTierHeight As Integer = 0

    ''' <summary>Does any VISIBLE column carry a group text? Then the band has the upper row.</summary>
    Private Function AnyHeaderGroup() As Boolean
        For Each k_col In _columns
            If k_col.IsEffectivelyVisible AndAlso Not String.IsNullOrWhiteSpace(k_col.HeaderGroup) Then Return True
        Next
        Return False
    End Function

    ''' <summary>Height of the upper row (device px); 0 when the header has one row only.</summary>
    Private Function HeaderGroupTierHeight() As Integer
        EffectiveHeaderHeight()   ' the measuring sets the tier together with the band
        Return _headerGroupTierHeight
    End Function

    ''' <summary>True when the column sits in the lower row, under a group cell.</summary>
    Private Function IsHeaderGrouped(k_col As KBotDataColumn) As Boolean
        Return k_col IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(k_col.HeaderGroup) AndAlso HeaderGroupTierHeight() > 0
    End Function

    ''' <summary>
    ''' The cell of a column's own title, at client X <paramref name="k_x"/>: the lower row for a grouped column, the whole band otherwise.
    ''' The ONE source of it for painting, icons, funnel and hit tests: a second formula would draw an icon where it cannot be pressed.
    ''' </summary>
    Private Function HeaderCellRect(k_col As KBotDataColumn, k_x As Integer, k_bandH As Integer) As Rectangle
        If Not IsHeaderGrouped(k_col) Then Return New Rectangle(k_x, 0, k_col.WidthPx, k_bandH)
        Dim k_tier As Integer = HeaderGroupTierHeight()
        Return New Rectangle(k_x, k_tier, k_col.WidthPx, Math.Max(0, k_bandH - k_tier))
    End Function

    ''' <summary>True when the point is on a group cell (the upper row, over a grouped column). Such a point is not on any column.</summary>
    Private Function IsOnHeaderGroupCell(k_pt As Point) As Boolean
        If Not _showHeader Then Return False
        Dim k_tier As Integer = HeaderGroupTierHeight()
        If k_tier <= 0 OrElse k_pt.Y < 0 OrElse k_pt.Y >= k_tier Then Return False
        Return IsHeaderGrouped(ColumnAtX(k_pt.X))
    End Function

    ' The group cells of the whole header: frozen side first, then scrolled. Pure geometry, called by the paint.
    Private Function HeaderSpans() As List(Of HeaderSpan)
        Dim k_result As New List(Of HeaderSpan)()
        CollectHeaderSpans(_frozenLayout, 0, True, k_result)
        CollectHeaderSpans(_scrollLayout, _frozenBandWidth - HScrollOffset(), False, k_result)
        Return k_result
    End Function

    Private Sub CollectHeaderSpans(k_layout As List(Of ColLayout), k_originX As Integer, k_frozen As Boolean, k_result As List(Of HeaderSpan))
        Dim k_open As Boolean = False
        Dim k_cur As New HeaderSpan()
        For Each k_cl In k_layout
            Dim k_text As String = k_cl.Column.HeaderGroup
            Dim k_left As Integer = k_originX + k_cl.X
            Dim k_right As Integer = k_left + k_cl.Column.WidthPx
            If String.IsNullOrWhiteSpace(k_text) Then
                If k_open Then k_result.Add(k_cur)
                k_open = False
            ElseIf k_open AndAlso String.Equals(k_cur.Text, k_text, StringComparison.Ordinal) Then
                k_cur.Right = k_right
            Else
                If k_open Then k_result.Add(k_cur)
                k_cur = New HeaderSpan With {.Text = k_text, .First = k_cl.Column, .Left = k_left, .Right = k_right, .Frozen = k_frozen}
                k_open = True
            End If
        Next
        If k_open Then k_result.Add(k_cur)
    End Sub

    ' Paints the group cells of one side (frozen or scrolled). Called inside the clip of that side, from DrawHeader (covered by the
    ' Try of OnPaint). The line under the title and the one on its right edge are the inner lines of the header, same pen as the columns'.
    Private Sub DrawHeaderSpans(g As Graphics, k_spans As List(Of HeaderSpan), k_frozen As Boolean, k_tierH As Integer)
        If k_tierH <= 0 Then Return
        Dim k_viewW As Integer = ViewportWidth()
        Dim k_pad As Integer = ScaleDpi(KBotDataColumn.HeaderTextPad)
        For Each k_span In k_spans
            If k_span.Frozen <> k_frozen Then Continue For
            If k_span.Right < 0 OrElse k_span.Left > ClientSize.Width Then Continue For

            ' The title stays in the part of the cell that is on screen: a scrolled group half out of view keeps its title in view.
            Dim k_visLeft As Integer = k_span.Left
            Dim k_visRight As Integer = k_span.Right
            If Not k_frozen Then
                k_visLeft = Math.Max(k_visLeft, _frozenBandWidth)
                k_visRight = Math.Min(k_visRight, k_viewW)
            End If
            Dim k_text As New Rectangle(k_visLeft + k_pad, 0, Math.Max(0, k_visRight - k_visLeft - 2 * k_pad), k_tierH)
            If k_text.Width > 0 Then
                TextRenderer.DrawText(g, k_span.Text, HeaderFontFor(k_span.First), k_text, HeaderForeResolved(),
                                      HorizontalFlags(k_span.First.HeaderTextAlign) Or TextFormatFlags.EndEllipsis Or
                                      TextFormatFlags.SingleLine Or TextFormatFlags.VerticalCenter)
            End If

            If _pHeaderColSep IsNot Nothing Then
                g.DrawLine(_pHeaderColSep, k_span.Left, k_tierH - 1, k_span.Right - 1, k_tierH - 1)
                If Not RightEdgeTouchesBorder(k_span.Right) Then g.DrawLine(_pHeaderColSep, k_span.Right - 1, 0, k_span.Right - 1, k_tierH - 1)
            End If
        Next
    End Sub

End Class
