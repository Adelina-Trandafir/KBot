Option Strict On
Imports System.Drawing.Drawing2D

' Painting half of KBotTextTree (slice TTRN-01). Colours: palette only.

Partial Public NotInheritable Class KBotTextTree

    Protected Overrides Sub OnPaint(k_e As PaintEventArgs)
        Try
            EnsureLayout()
            Dim k_g As Graphics = k_e.Graphics
            Dim k_pal As ThemePalette = Pal()
            k_g.Clear(k_pal.InputBackColor)
            Dim k_offset As Integer = ScrollOffset
            Dim k_first As Integer = Math.Max(0, FindRow(k_offset))
            For k_i As Integer = k_first To _rows.Count - 1
                Dim k_node As KBotTextTreeNode = _rows(k_i)
                If k_node.RowTop - k_offset > ClientSize.Height Then Exit For
                PaintRow(k_g, k_node, k_offset, k_pal)
            Next
            Using k_pen As New Pen(k_pal.InputBorderColor)
                k_g.DrawRectangle(k_pen, 0, 0, Width - 1, Height - 1)
            End Using
        Catch ex As Exception
            ' UI boundary (OnPaint): cannot re-throw.
            GlobalErrorLog.Write("KBotTextTree.OnPaint", ex)
        End Try
    End Sub

    Private Sub PaintRow(k_g As Graphics, k_node As KBotTextTreeNode, k_offset As Integer, k_pal As ThemePalette)
        Dim k_font As Font = KindFont(k_node.Kind)
        Dim k_color As Color = KindColor(k_node.Kind)
        Dim k_top As Integer = k_node.TextTop - k_offset
        Dim k_slot As Integer = Px(16)
        Dim k_slotRect As New Rectangle(k_node.TextLeft - k_slot, k_top, k_slot, k_node.LineHeight)
        If k_node.Kind <> KBotTextTreeKind.Header Then
            If k_node.HasChildren Then
                DrawExpander(k_g, k_slotRect, k_node.Expanded, k_pal.TextDimColor)
            ElseIf k_node.Kind = KBotTextTreeKind.Content Then
                DrawBullet(k_g, k_slotRect, k_pal.TextDimColor)
            End If
        End If

        Dim k_selFrom As Integer
        Dim k_selTo As Integer
        Dim k_selected As Boolean = SelectionIn(k_node, k_selFrom, k_selTo)
        For k_line As Integer = 0 To k_node.LineStarts.Length - 1
            Dim k_text As String = LineText(k_node, k_line)
            Dim k_y As Integer = k_top + k_line * k_node.LineHeight
            If k_selected Then
                Dim k_start As Integer = k_node.LineStarts(k_line)
                Dim k_a As Integer = Math.Max(k_selFrom, k_start) - k_start
                Dim k_b As Integer = Math.Min(k_selTo, k_start + k_text.Length) - k_start
                If k_b > k_a Then
                    Dim k_x1 As Integer = k_node.TextLeft + TextWidth(k_text.Substring(0, k_a), k_font)
                    Dim k_x2 As Integer = k_node.TextLeft + TextWidth(k_text.Substring(0, k_b), k_font)
                    Using k_brush As New SolidBrush(ThemeShapes.Blend(k_pal.InputBackColor, k_pal.AccentColor, 0.35))
                        k_g.FillRectangle(k_brush, k_x1, k_y, Math.Max(2, k_x2 - k_x1), k_node.LineHeight)
                    End Using
                End If
            End If
            If k_text.Length > 0 Then
                TextRenderer.DrawText(k_g, k_text, k_font, New Point(k_node.TextLeft, k_y), k_color, TextFlags)
            End If
        Next
    End Sub

    ''' <summary>The small triangle: pointing right when closed, down when open.</summary>
    Private Sub DrawExpander(k_g As Graphics, k_slot As Rectangle, k_open As Boolean, k_color As Color)
        Dim k_cx As Integer = k_slot.Left + k_slot.Width \ 2
        Dim k_cy As Integer = k_slot.Top + k_slot.Height \ 2
        Dim k_r As Integer = Math.Max(3, Px(4))
        Dim k_points() As Point
        If k_open Then
            k_points = {New Point(k_cx - k_r, k_cy - k_r \ 2), New Point(k_cx + k_r, k_cy - k_r \ 2), New Point(k_cx, k_cy + k_r \ 2 + 1)}
        Else
            k_points = {New Point(k_cx - k_r \ 2, k_cy - k_r), New Point(k_cx - k_r \ 2, k_cy + k_r), New Point(k_cx + k_r \ 2 + 1, k_cy)}
        End If
        Dim k_mode As SmoothingMode = k_g.SmoothingMode
        k_g.SmoothingMode = SmoothingMode.AntiAlias
        Using k_brush As New SolidBrush(k_color)
            k_g.FillPolygon(k_brush, k_points)
        End Using
        k_g.SmoothingMode = k_mode
    End Sub

    Private Sub DrawBullet(k_g As Graphics, k_slot As Rectangle, k_color As Color)
        Dim k_d As Integer = Math.Max(3, Px(4))
        Dim k_mode As SmoothingMode = k_g.SmoothingMode
        k_g.SmoothingMode = SmoothingMode.AntiAlias
        Using k_brush As New SolidBrush(k_color)
            k_g.FillEllipse(k_brush, k_slot.Left + k_slot.Width \ 2 - k_d \ 2, k_slot.Top + k_slot.Height \ 2 - k_d \ 2, k_d, k_d)
        End Using
        k_g.SmoothingMode = k_mode
    End Sub

End Class
