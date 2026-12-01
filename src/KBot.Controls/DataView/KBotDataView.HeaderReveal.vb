Option Strict On
Imports System.Diagnostics
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' Slice DGV0-08: the header title is laid on the whole cell while the filter funnel is hidden, and makes room for it when it shows,
''' with a short slide of the title and a fade of the funnel.
'''
''' <para>The title moves only as much as it must: a centred title that does not reach the funnel stays where it is; a longer one
''' slides left; one that does not fit beside the funnel ends in an ellipsis. A title on several lines does not slide: it takes the
''' narrow room at once. A column with a <see cref="KBotDataColumn.HeaderRightIcon"/> keeps its room as before. The funnel's own place,
''' the header height and the measured column widths still count it.</para>
'''
''' <para>The animation: one timer per grid, running only while some column is between the two states
''' (<see cref="RevealDurationMs"/>), repainting only the header band. None in the designer, in a Remote Desktop session or with the
''' Windows visual effects turned off.</para>
''' </summary>
Partial Class KBotDataView

    Private Const RevealDurationMs As Integer = 150

    ' How far the funnel of each column is revealed: 0 = hidden (title on the whole cell), 1 = shown (title beside it).
    Private ReadOnly _reveal As New Dictionary(Of String, Single)(StringComparer.Ordinal)
    Private ReadOnly _revealClock As New Stopwatch()

    Private Function AnimatesHeader() As Boolean
        Return _filterIconVisibility <> KBotFilterIconVisibility.Always AndAlso
               SystemInformation.UIEffectsEnabled AndAlso Not SystemInformation.TerminalServerSession AndAlso
               Not KBotDesignTime.IsDesignTime(Me)
    End Function

    ' The reveal to paint now. A column seen for the first time takes its state at once; later changes start the animation here, so
    ' whatever shows or hides a funnel (hover, filter, grouping, menu) only has to repaint. Covered by the boundary of OnPaint.
    Private Function FilterReveal(col As KBotDataColumn) As Single
        Dim k_target As Single = If(IsFilterIconShown(col), 1.0F, 0.0F)
        If col Is Nothing OrElse String.IsNullOrEmpty(col.Key) Then Return k_target
        Dim k_now As Single
        If Not AnimatesHeader() OrElse Not _reveal.TryGetValue(col.Key, k_now) Then
            _reveal(col.Key) = k_target
            Return k_target
        End If
        If k_now <> k_target AndAlso Not revealTimer.Enabled Then
            _revealClock.Restart()
            revealTimer.Start()
        End If
        Return k_now
    End Function

    Private Sub RevealTimer_Tick(sender As Object, e As EventArgs) Handles revealTimer.Tick
        Try
            ' By elapsed time, so that a late tick does not make the slide longer.
            Dim k_step As Single = CSng(_revealClock.Elapsed.TotalMilliseconds / RevealDurationMs)
            _revealClock.Restart()
            Dim k_moving As Boolean = False
            For Each c In _columns
                Dim k_now As Single
                If String.IsNullOrEmpty(c.Key) OrElse Not _reveal.TryGetValue(c.Key, k_now) Then Continue For
                Dim k_target As Single = If(IsFilterIconShown(c), 1.0F, 0.0F)
                If k_now = k_target Then Continue For
                k_now = If(k_target > k_now, Math.Min(k_target, k_now + k_step), Math.Max(k_target, k_now - k_step))
                _reveal(c.Key) = k_now
                If k_now <> k_target Then k_moving = True
            Next
            If Not k_moving Then revealTimer.Stop()
            Invalidate(New Rectangle(0, 0, Width, HeaderBandHeight()))
        Catch ex As Exception
            revealTimer.Stop()
            GlobalErrorLog.Write("KBotDataView.RevealTimer_Tick", ex)
        End Try
    End Sub

    ' Where the title is written. k_narrow = the room left beside the funnel. Covered by the boundary of OnPaint.
    Private Function HeaderTitleRect(col As KBotDataColumn, cellRect As Rectangle, k_narrow As Rectangle) As Rectangle
        If col.HeaderRightIcon IsNot Nothing OrElse FilterIconSizeFor(col).IsEmpty Then Return k_narrow

        Dim k_full As Rectangle = ComputeHeaderCellLayout(col, cellRect,
                                                          ScaleDpi(KBotDataColumn.HeaderIconPad),
                                                          ScaleDpi(KBotDataColumn.HeaderIconGap),
                                                          Size.Empty,
                                                          ScaleDpi(KBotDataColumn.HeaderTextPad)).Text
        Dim k_reveal As Single = FilterReveal(col)
        If HeaderIsMultiLine(col) Then Return If(k_reveal > 0.0F, k_narrow, k_full)

        Dim k_from As Rectangle = k_full
        Dim k_to As Rectangle = k_narrow
        If (HorizontalFlags(col.HeaderTextAlign) And TextFormatFlags.HorizontalCenter) <> 0 Then
            Dim k_textWidth As Integer = MeasureText(col.HeaderText, HeaderFontFor(col))
            If k_textWidth <= k_full.Width Then
                ' Exactly the title, centred on the cell: sliding it is moving this rectangle.
                k_from = New Rectangle(k_full.Left + (k_full.Width - k_textWidth) \ 2, k_full.Top, k_textWidth, k_full.Height)
                If k_from.Right <= k_narrow.Right Then Return k_from
                If k_textWidth <= k_narrow.Width Then k_to = New Rectangle(k_narrow.Right - k_textWidth, k_narrow.Top, k_textWidth, k_narrow.Height)
            End If
        End If

        Dim k_left As Integer = k_from.Left + CInt((k_to.Left - k_from.Left) * k_reveal)
        Dim k_right As Integer = k_from.Right + CInt((k_to.Right - k_from.Right) * k_reveal)
        Return Rectangle.FromLTRB(k_left, k_from.Top, Math.Max(k_left, k_right), k_from.Bottom)
    End Function

End Class
