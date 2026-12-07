Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

' Slice 0097-15 -- what a HEADER band of a group can carry besides its title: a picture (a status mark, set per group through
' GroupFormatting.Image) and, under every column with GroupHeaderButton, the button of that column (live or faded per group).
' The band is painted, not made of controls, so what was drawn is remembered as hit areas; the mouse (click, hover, tooltip) reads them.
' The areas are cleared at the start of every body paint (DrawRows) and filled while the bands are drawn: they never outlive what is on screen.
Partial Class KBotDataView

    ''' <summary>The operator pressed the button of a group header (a column with <see cref="KBotDataColumn.GroupHeaderButton"/>); the host acts on the rows named by the arguments.</summary>
    Public Event GroupHeaderButtonClick As EventHandler(Of KBotGroupHeaderValueEventArgs)

    ' One drawn thing of a header band: the button of a column, or the picture. Tip = what the mouse over it explains.
    Private NotInheritable Class GroupHit
        Friend Rect As Rectangle
        Friend IsButton As Boolean
        Friend Enabled As Boolean
        Friend Tip As String
        Friend GroupIndex As Integer
        Friend ColumnKey As String
    End Class

    Private ReadOnly _groupHits As New List(Of GroupHit)()
    ' The button under the mouse: group index + column key (-1 / empty = none).
    Private _hoverGroupButtonGroup As Integer = -1
    Private _hoverGroupButtonColumn As String = String.Empty

    ''' <summary>Called at the start of every body paint: what was drawn before is gone.</summary>
    Private Sub ResetGroupHits()
        _groupHits.Clear()
    End Sub

    ' ── Geometry ────────────────────────────────────────────────────────────────

    ''' <summary>X (client) of the first column with a header button, or <see cref="Integer.MaxValue"/>; the title of a band never runs under it.</summary>
    Private Function FirstGroupHeaderButtonLeft() As Integer
        For Each k_cl In _frozenLayout
            If k_cl.Column.GroupHeaderButton AndAlso k_cl.Column.ColumnType = KBotColumnType.Button Then Return k_cl.X
        Next
        Dim k_hOffset As Integer = HScrollOffset()
        For Each k_cl In _scrollLayout
            If k_cl.Column.GroupHeaderButton AndAlso k_cl.Column.ColumnType = KBotColumnType.Button Then Return _frozenBandWidth + k_cl.X - k_hOffset
        Next
        Return Integer.MaxValue
    End Function

    ''' <summary>X (client) of the left edge of a visible column, or -1 when it is not laid out (hidden, unknown key).</summary>
    Private Function ColumnLeftX(k_key As String) As Integer
        If String.IsNullOrEmpty(k_key) Then Return -1
        For Each k_cl In _frozenLayout
            If String.Equals(k_cl.Column.Key, k_key, StringComparison.Ordinal) Then Return k_cl.X
        Next
        Dim k_hOffset As Integer = HScrollOffset()
        For Each k_cl In _scrollLayout
            If String.Equals(k_cl.Column.Key, k_key, StringComparison.Ordinal) Then Return _frozenBandWidth + k_cl.X - k_hOffset
        Next
        Return -1
    End Function

    ' ── Painting (covered by the Try of OnPaint) ────────────────────────────────

    ''' <summary>The buttons of a header band, over the band already filled.</summary>
    Private Sub DrawGroupHeaderButtons(g As Graphics, k_node As KBotGroupNode, k_band As KBotBand, k_bandRect As Rectangle)
        If Not _groupArgs.ButtonVisible Then Return
        Dim k_hOffset As Integer = HScrollOffset()
        For Each k_cl In _scrollLayout
            If Not k_cl.Column.GroupHeaderButton OrElse k_cl.Column.ColumnType <> KBotColumnType.Button Then Continue For
            DrawGroupHeaderButton(g, k_band, k_cl.Column, _frozenBandWidth + k_cl.X - k_hOffset, k_bandRect, True)
        Next
        For Each k_cl In _frozenLayout
            If Not k_cl.Column.GroupHeaderButton OrElse k_cl.Column.ColumnType <> KBotColumnType.Button Then Continue For
            DrawGroupHeaderButton(g, k_band, k_cl.Column, k_cl.X, k_bandRect, False)
        Next
    End Sub

    ' The font of the second line of a two-line header text: the band font without bold (the first line may be bold, set by the host). One copy is kept.
    Private _groupRegularFont As Font

    Private Function RegularFontOf(k_font As Font) As Font
        If Not k_font.Bold Then Return k_font
        If _groupRegularFont Is Nothing OrElse Not _groupRegularFont.FontFamily.Equals(k_font.FontFamily) OrElse _groupRegularFont.Size <> k_font.Size Then
            _groupRegularFont?.Dispose()
            _groupRegularFont = New Font(k_font, FontStyle.Regular)
        End If
        Return _groupRegularFont
    End Function

    Private Sub DisposeGroupFonts()
        _groupRegularFont?.Dispose()
        _groupRegularFont = Nothing
    End Sub

    ''' <summary>The texts the host set for columns of this header band (<c>SetCellText</c>), each in its column's cell, with the column's alignment.</summary>
    Private Sub DrawGroupHeaderTexts(g As Graphics, k_band As KBotBand, k_bandRect As Rectangle)
        Dim k_hOffset As Integer = HScrollOffset()
        Dim k_prevClip As Region = g.Clip
        g.SetClip(New Rectangle(_frozenBandWidth, k_bandRect.Top, Math.Max(0, ViewportWidth() - _frozenBandWidth), k_bandRect.Height), Drawing2D.CombineMode.Intersect)
        For Each k_cl In _scrollLayout
            DrawGroupHeaderText(g, k_band, k_cl.Column, _frozenBandWidth + k_cl.X - k_hOffset, k_bandRect)
        Next
        g.Clip = k_prevClip
        k_prevClip.Dispose()
        For Each k_cl In _frozenLayout
            DrawGroupHeaderText(g, k_band, k_cl.Column, k_cl.X, k_bandRect)
        Next
    End Sub

    Private Sub DrawGroupHeaderText(g As Graphics, k_band As KBotBand, k_col As KBotDataColumn, k_x As Integer, k_bandRect As Rectangle)
        Dim k_text As String = Nothing
        If Not _groupArgs.TryGetCellText(k_col.Key, k_text) OrElse String.IsNullOrEmpty(k_text) Then Return
        Dim k_cell As New Rectangle(k_x, k_bandRect.Top, k_col.WidthPx, k_bandRect.Height)
        If k_cell.Right < 0 OrElse k_cell.Left > ClientSize.Width Then Return
        Dim k_content As Rectangle = CellContentRect(k_col, k_cell)
        If k_content.Width <= 0 Then Return
        Dim k_flags As TextFormatFlags = HorizontalFlags(k_col.TextAlign) Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
        Dim k_break As Integer = k_text.IndexOf(ControlChars.Lf)
        ' A text that does not fit is cut with «...»: its whole text is the tooltip of the cell.
        Dim k_widest As Integer = 0
        For Each k_line As String In k_text.Split(ControlChars.Lf)
            k_widest = Math.Max(k_widest, TextRenderer.MeasureText(g, k_line.TrimEnd(ControlChars.Cr), _groupArgs.Font).Width)
        Next
        If k_widest > k_content.Width Then
            _groupHits.Add(New GroupHit() With {
                .Rect = k_content, .IsButton = False, .Enabled = True, .Tip = k_text.Replace(ControlChars.Cr, String.Empty),
                .GroupIndex = k_band.GroupIndex, .ColumnKey = k_col.Key})
        End If
        If k_break < 0 Then
            TextRenderer.DrawText(g, k_text, _groupArgs.Font, k_content, _groupArgs.ForeColor, k_flags)
            Return
        End If
        ' Two lines (the text holds a line feed): the first in the band's colour, the second dimmer and not bold, the pair centred in the cell.
        Dim k_lineH As Integer = TextRenderer.MeasureText(g, "Ag", _groupArgs.Font).Height
        Dim k_top As Integer = k_content.Top + Math.Max(0, (k_content.Height - 2 * k_lineH) \ 2)
        TextRenderer.DrawText(g, k_text.Substring(0, k_break).TrimEnd(ControlChars.Cr), _groupArgs.Font,
                              New Rectangle(k_content.Left, k_top, k_content.Width, k_lineH), _groupArgs.ForeColor, k_flags)
        TextRenderer.DrawText(g, k_text.Substring(k_break + 1), RegularFontOf(_groupArgs.Font),
                              New Rectangle(k_content.Left, k_top + k_lineH, k_content.Width, k_lineH),
                              Blend(_groupArgs.ForeColor, _groupArgs.BackColor, 0.4), k_flags)
    End Sub

    Private Sub DrawGroupHeaderButton(g As Graphics, k_band As KBotBand, k_col As KBotDataColumn, k_x As Integer,
                                      k_bandRect As Rectangle, k_scrolls As Boolean)
        Dim k_cell As New Rectangle(k_x, k_bandRect.Top, k_col.WidthPx, k_bandRect.Height)
        If k_cell.Right < 0 OrElse k_cell.Left > ClientSize.Width Then Return
        ' A scrolled column may slide under the frozen band: its hit area is cut to what is really on screen.
        Dim k_visible As Rectangle = Rectangle.Intersect(k_cell, New Rectangle(If(k_scrolls, _frozenBandWidth, 0), k_bandRect.Top,
                                                                              ViewportWidth() - If(k_scrolls, _frozenBandWidth, 0), k_bandRect.Height))
        If k_visible.Width <= 0 Then Return

        Dim k_hover As Boolean = (_hoverGroupButtonGroup = k_band.GroupIndex AndAlso
                                  String.Equals(_hoverGroupButtonColumn, k_col.Key, StringComparison.Ordinal))
        Dim k_prevClip As Region = g.Clip
        g.SetClip(k_visible, Drawing2D.CombineMode.Intersect)
        DrawButtonCell(g, k_col, k_cell, ButtonCaptionFor(k_col, DefaultCellText(Nothing, k_col)), CellFontFor(k_col),
                       _groupArgs.ButtonEnabled, k_hover)
        g.Clip = k_prevClip
        k_prevClip.Dispose()

        Dim k_face As Rectangle = Rectangle.Intersect(ButtonFaceRect(k_col, k_cell), k_visible)
        If k_face.Width <= 0 OrElse k_face.Height <= 0 Then Return
        _groupHits.Add(New GroupHit() With {
            .Rect = k_face, .IsButton = True, .Enabled = _groupArgs.ButtonEnabled, .Tip = _groupArgs.ButtonTooltip,
            .GroupIndex = k_band.GroupIndex, .ColumnKey = k_col.Key})
    End Sub

    ''' <summary>
    ''' The picture of a header band, drawn at <paramref name="k_left"/> (the place after the folding triangle). Returns the X where the title may start:
    ''' unchanged when there is no picture or no room.
    ''' </summary>
    Private Function DrawGroupHeaderImage(g As Graphics, k_band As KBotBand, k_bandRect As Rectangle, k_left As Integer, k_right As Integer) As Integer
        Dim k_image As Image = _groupArgs.Image
        If k_image Is Nothing Then Return k_left
        Dim k_gap As Integer = ScaleDpi(KBotDataColumn.HeaderIconGap)
        Dim k_maxH As Integer = Math.Max(1, k_bandRect.Height - ScaleDpi(6))
        Dim k_w As Integer = k_image.Width
        Dim k_h As Integer = k_image.Height
        If k_h > k_maxH Then
            Dim k_f As Double = k_maxH / CDbl(k_h)
            k_w = Math.Max(1, CInt(Math.Floor(k_w * k_f)))
            k_h = k_maxH
        End If
        If k_left + k_w > k_right Then Return k_left
        Dim k_box As New Rectangle(k_left, k_bandRect.Top + (k_bandRect.Height - k_h) \ 2, k_w, k_h)
        g.DrawImage(k_image, k_box)
        If Not String.IsNullOrEmpty(_groupArgs.ImageTooltip) Then
            _groupHits.Add(New GroupHit() With {
                .Rect = k_box, .IsButton = False, .Enabled = True, .Tip = _groupArgs.ImageTooltip,
                .GroupIndex = k_band.GroupIndex, .ColumnKey = String.Empty})
        End If
        Return k_box.Right + k_gap
    End Function

    ' ── Mouse ───────────────────────────────────────────────────────────────────

    Private Function GroupHitAt(k_pt As Point) As GroupHit
        For Each k_hit As GroupHit In _groupHits
            If k_hit.Rect.Contains(k_pt) Then Return k_hit
        Next
        Return Nothing
    End Function

    ''' <summary>A press on a header band: true when it was on a header button (it acts, or does nothing when faded; the group is NOT folded).</summary>
    Private Function TryClickGroupHeaderButton(k_pt As Point) As Boolean
        Dim k_hit As GroupHit = GroupHitAt(k_pt)
        If k_hit Is Nothing OrElse Not k_hit.IsButton Then Return False
        If Not k_hit.Enabled OrElse KBotDesignTime.IsDesignTime(Me) Then Return True
        Dim k_rows As List(Of Integer) = GroupModelRows(k_hit.GroupIndex)
        RaiseEvent GroupHeaderButtonClick(Me, New KBotGroupHeaderValueEventArgs(k_hit.ColumnKey, Nothing, k_rows))
        Return True
    End Function

    ''' <summary>
    ''' The mouse moved over a header band: the hand and the hover wash over a live button, and the tooltip of the picture or of the button.
    ''' Returns True when the mouse is over one of them (the caller then leaves the cursor as set here).
    ''' </summary>
    Private Function UpdateGroupHeaderHover(k_pt As Point) As Boolean
        Dim k_hit As GroupHit = GroupHitAt(k_pt)
        Dim k_group As Integer = If(k_hit IsNot Nothing AndAlso k_hit.IsButton AndAlso k_hit.Enabled, k_hit.GroupIndex, -1)
        Dim k_column As String = If(k_group >= 0, k_hit.ColumnKey, String.Empty)
        If k_group <> _hoverGroupButtonGroup OrElse Not String.Equals(k_column, _hoverGroupButtonColumn, StringComparison.Ordinal) Then
            _hoverGroupButtonGroup = k_group
            _hoverGroupButtonColumn = k_column
            Invalidate()
        End If

        If k_hit Is Nothing Then
            HideButtonTip()
            Return False
        End If
        Cursor = If(k_group >= 0, Cursors.Hand, Cursors.Default)
        ShowButtonTip("grp:" & k_hit.GroupIndex.ToString(Globalization.CultureInfo.InvariantCulture) & ":" & k_hit.ColumnKey, k_hit.Tip)
        Return True
    End Function

    ''' <summary>The mouse left the grid: no header button is hovered any more.</summary>
    Private Sub ClearGroupHeaderHover()
        HideButtonTip()
        If _hoverGroupButtonGroup < 0 Then Return
        _hoverGroupButtonGroup = -1
        _hoverGroupButtonColumn = String.Empty
        Invalidate()
    End Sub

End Class
