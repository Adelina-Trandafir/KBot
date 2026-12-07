Option Strict On
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' Slice DGV0-14: the "Inregistrarea n / t" label shown while the operator scrolls the list, and the
''' immediate repaint that makes the list follow the scroll bar live.
'''
''' <para>The label is painted by the grid itself (no tooltip window): n = the data row at the top of the
''' body (the first one under the header), t = the rows that pass the filters. It shows only for scrolling
''' the operator does (thumb drag, arrows, rail, wheel), never for a move the grid makes by itself
''' (<c>EnsureVisible</c>, a reload), and it fades out a moment after the last step.</para>
''' </summary>
Partial Class KBotDataView

    ' How long the label stays after the last scroll step (ms).
    Private Const ScrollHintHoldMs As Integer = 800

    Private _scrollHintVisible As Boolean
    Private _scrollHintText As String = String.Empty
    ' Where the label was last drawn (client px), so the fade-out repaints only that.
    Private _scrollHintRect As Rectangle = Rectangle.Empty
    Private _scrollHintTimer As Timer
    ' True while OnMouseWheel moves the vertical bar: tells OnScrollValueChanged the step is the operator's.
    Private _wheelScrolling As Boolean

    ''' <summary>
    ''' Called from the bar's ValueChanged BEFORE the repaint: when the vertical step is the operator's,
    ''' refreshes the label text and (re)starts the hold timer.
    ''' </summary>
    Private Sub NoteVerticalScrollStep()
        Try
            If Not (_wheelScrolling OrElse vScroll.IsInteracting) Then Return
            Dim k_total As Integer = ViewCount()
            If k_total <= 0 Then Return
            _scrollHintText = $"Înregistrarea {TopDataRowNumber()} / {k_total}"
            _scrollHintVisible = True
            StartScrollHintTimer()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.NoteVerticalScrollStep", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Repaints the grid and the bar NOW. <c>Invalidate</c> alone queues a WM_PAINT, which Windows serves only
    ''' when no input message is waiting; a drag or a run of wheel notches keeps the queue full, so the list
    ''' (and the thumb) only caught up when the scroll ended.
    ''' </summary>
    Private Sub PaintScrollNow(k_bar As KBotScrollBar)
        Try
            ' Not inside a layout pass (the bar's range is being rewritten, the grid is mid-change) and not while
            ' a BeginUpdate holds the repaints back.
            If _inLayout OrElse _updateDepth > 0 Then Return
            If Not IsHandleCreated OrElse Not Visible Then Return
            Update()
            If k_bar IsNot Nothing AndAlso k_bar.Visible AndAlso k_bar.IsHandleCreated Then k_bar.Update()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.PaintScrollNow", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The 1-based number, among the rows that pass the filters, of the data row at the top of the body.
    ''' A group header at the top is skipped to the first data row below it; with only group footers left,
    ''' the last row.
    ''' </summary>
    Private Function TopDataRowNumber() As Integer
        Dim k_first As Integer = FirstVisibleBand()
        If k_first < 0 Then Return 0
        Dim k_count As Integer = BandCount()
        For k_i As Integer = k_first To k_count - 1
            Dim k_band As KBotBand = BandAt(k_i)
            If k_band.Kind = KBotGroupBandKind.Data AndAlso k_band.ViewPosition >= 0 Then Return k_band.ViewPosition + 1
        Next
        Return ViewCount()
    End Function

    Private Sub StartScrollHintTimer()
        If _scrollHintTimer Is Nothing Then
            _scrollHintTimer = New Timer(components) With {.Interval = ScrollHintHoldMs}
            AddHandler _scrollHintTimer.Tick, AddressOf OnScrollHintTick
        End If
        _scrollHintTimer.Stop()
        _scrollHintTimer.Start()
    End Sub

    Private Sub OnScrollHintTick(sender As Object, e As EventArgs)
        Try
            ' A thumb held still under the mouse is still a scroll in progress: the label stays.
            If vScroll.IsInteracting Then Return
            _scrollHintTimer.Stop()
            _scrollHintVisible = False
            If Not _scrollHintRect.IsEmpty Then Invalidate(_scrollHintRect)
            _scrollHintRect = Rectangle.Empty
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnScrollHintTick", ex)
        End Try
    End Sub

    ' Last thing OnPaint draws inside the border: a small panel at the top right of the body, left of the bar.
    ' Colours are the footer band's and the header accent line (all from the theme). Transitively covered by
    ' the Try of OnPaint.
    Private Sub DrawScrollHint(g As Graphics)
        If Not _scrollHintVisible OrElse _scrollHintText.Length = 0 OrElse BodyIsCollapsed() Then Return

        Dim k_padX As Integer = ScaleDpi(8)
        Dim k_padY As Integer = ScaleDpi(3)
        Dim k_margin As Integer = ScaleDpi(8)
        Dim k_flags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine
        Dim k_textSize As Size = TextRenderer.MeasureText(g, _scrollHintText, Font, New Size(Integer.MaxValue, Integer.MaxValue), k_flags)

        Dim k_w As Integer = k_textSize.Width + 2 * k_padX
        Dim k_h As Integer = k_textSize.Height + 2 * k_padY
        Dim k_right As Integer = ViewportWidth() - k_margin
        Dim k_rect As New Rectangle(k_right - k_w, HeaderBandHeight() + k_margin, k_w, k_h)
        ' No room (a tiny grid): no label.
        If k_rect.Left < 0 OrElse k_rect.Bottom > ViewportHeight() + HeaderBandHeight() Then Return

        Using k_back As New SolidBrush(_cFooterBack)
            g.FillRectangle(k_back, k_rect)
        End Using
        Using k_pen As New Pen(_cHeaderBaseline)
            g.DrawRectangle(k_pen, New Rectangle(k_rect.X, k_rect.Y, k_rect.Width - 1, k_rect.Height - 1))
        End Using
        TextRenderer.DrawText(g, _scrollHintText, Font, k_rect, _cFooterText,
                              k_flags Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        _scrollHintRect = Rectangle.Inflate(k_rect, 1, 1)
    End Sub

End Class
