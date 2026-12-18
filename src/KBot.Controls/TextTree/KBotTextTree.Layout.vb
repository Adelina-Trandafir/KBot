Option Strict On

' Layout half of KBotTextTree (slice TTRN-01): which rows are open, where each one sits, how its text wraps,
' and the scrollbar. Everything here is in DEVICE pixels, in CONTENT coordinates (0 = top of the first row,
' before scrolling).

Partial Public NotInheritable Class KBotTextTree

    ''' <summary>How the text is measured AND drawn: the same flags, so the highlight sits exactly under the letters.</summary>
    Private Const TextFlags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix Or
                                                 TextFormatFlags.SingleLine Or TextFormatFlags.Left

    Private ReadOnly _rows As New List(Of KBotTextTreeNode)()
    Private _layoutValid As Boolean
    Private _contentHeight As Integer
    Private _hasBar As Boolean

    Private Function Px(k_logical As Integer) As Integer
        Return ThemeShapes.ScaleDpi(Me, k_logical)
    End Function

    ''' <summary>Rows (or their open/closed state, fonts, width) changed: relayout on the next paint.</summary>
    Friend Sub InvalidateLayout()
        _layoutValid = False
        If _updateDepth > 0 Then Return
        Invalidate()
    End Sub

    Protected Overrides Sub OnResize(k_e As EventArgs)
        MyBase.OnResize(k_e)
        InvalidateLayout()
    End Sub

    Protected Overrides Sub OnHandleCreated(k_e As EventArgs)
        MyBase.OnHandleCreated(k_e)
        InvalidateLayout()
    End Sub

    Protected Overrides Sub OnDpiChangedAfterParent(k_e As EventArgs)
        MyBase.OnDpiChangedAfterParent(k_e)
        InvalidateLayout()
    End Sub

    ''' <summary>The open rows, top to bottom (layout first).</summary>
    Private Function VisibleRows() As List(Of KBotTextTreeNode)
        EnsureLayout()
        Return _rows
    End Function

    Private Sub EnsureLayout()
        If _layoutValid Then Return
        _layoutValid = True
        Try
            _rows.Clear()
            For Each k_root As KBotTextTreeNode In _roots
                CollectRows(k_root)
            Next
            Dim k_barBand As Integer = Px(KBotScrollBar.GrosimeImplicita) + 1
            Dim k_height As Integer = Flow(ClientSize.Width)
            _hasBar = k_height > ClientSize.Height AndAlso ClientSize.Height > 0
            If _hasBar Then k_height = Flow(Math.Max(Px(60), ClientSize.Width - k_barBand))
            _contentHeight = k_height
            LayoutScrollBar()
        Catch ex As Exception
            _layoutValid = False
            GlobalErrorLog.Write("KBotTextTree.EnsureLayout", ex)
            Throw
        End Try
    End Sub

    Private Sub CollectRows(k_node As KBotTextTreeNode)
        _rows.Add(k_node)
        If Not k_node.Expanded Then Return
        For Each k_child As KBotTextTreeNode In k_node.Children
            CollectRows(k_child)
        Next
    End Sub

    ''' <summary>Places every open row for this width and returns the total height.</summary>
    Private Function Flow(k_width As Integer) As Integer
        Dim k_pad As Integer = Px(6)
        Dim k_slot As Integer = Px(16)
        Dim k_step As Integer = Px(_indentWidth)
        Dim k_vpad As Integer = Px(2)
        Dim k_y As Integer = k_pad
        For k_i As Integer = 0 To _rows.Count - 1
            Dim k_node As KBotTextTreeNode = _rows(k_i)
            Dim k_font As Font = KindFont(k_node.Kind)
            k_node.RowIndex = k_i
            k_node.LineHeight = Math.Max(1, k_font.Height)
            k_node.TextLeft = k_pad + k_node.Depth * k_step + k_slot
            Dim k_textWidth As Integer = Math.Max(Px(40), k_width - k_node.TextLeft - k_pad)
            Wrap(k_node, k_font, k_textWidth)
            Dim k_gap As Integer = 0
            If k_i > 0 Then
                If k_node.Kind = KBotTextTreeKind.Title Then
                    k_gap = Px(8)
                ElseIf k_node.Kind = KBotTextTreeKind.Subtitle Then
                    k_gap = Px(3)
                End If
            End If
            k_node.RowTop = k_y
            k_node.TextTop = k_y + k_gap + k_vpad
            k_node.RowHeight = k_gap + k_vpad * 2 + k_node.LineStarts.Length * k_node.LineHeight
            k_y += k_node.RowHeight
        Next
        Return k_y + k_pad
    End Function

    ' ── Wrapping ─────────────────────────────────────────────────────────────

    Friend Function TextWidth(k_text As String, k_font As Font) As Integer
        If String.IsNullOrEmpty(k_text) Then Return 0
        Return TextRenderer.MeasureText(k_text, k_font, New Size(Integer.MaxValue, Integer.MaxValue), TextFlags).Width
    End Function

    ''' <summary>The text of one wrapped line, without the space it broke at.</summary>
    Friend Shared Function LineText(k_node As KBotTextTreeNode, k_line As Integer) As String
        Return k_node.Text.Substring(k_node.LineStarts(k_line), k_node.LineLengths(k_line)).TrimEnd()
    End Function

    ''' <summary>Breaks the text of a row at spaces so every line fits <paramref name="k_maxWidth"/> (a word wider than the width is cut).</summary>
    Private Sub Wrap(k_node As KBotTextTreeNode, k_font As Font, k_maxWidth As Integer)
        Dim k_text As String = k_node.Text
        Dim k_starts As New List(Of Integer)()
        Dim k_lengths As New List(Of Integer)()
        Dim k_pos As Integer = 0
        If k_text.Length = 0 Then
            k_starts.Add(0)
            k_lengths.Add(0)
        End If
        While k_pos < k_text.Length
            If TextWidth(k_text.Substring(k_pos).TrimEnd(), k_font) <= k_maxWidth Then
                k_starts.Add(k_pos)
                k_lengths.Add(k_text.Length - k_pos)
                Exit While
            End If
            ' the last space after which the line still fits
            Dim k_cut As Integer = -1
            Dim k_from As Integer = k_pos
            While True
                Dim k_space As Integer = k_text.IndexOf(" "c, k_from)
                If k_space < 0 Then Exit While
                If k_space > k_pos AndAlso TextWidth(k_text.Substring(k_pos, k_space - k_pos), k_font) <= k_maxWidth Then
                    k_cut = k_space + 1
                    k_from = k_space + 1
                ElseIf k_space = k_pos Then
                    k_from = k_space + 1
                Else
                    Exit While
                End If
            End While
            If k_cut < 0 Then
                ' no space fits: cut inside the word, at least one letter
                Dim k_lo As Integer = k_pos + 1
                Dim k_hi As Integer = k_text.Length
                While k_lo < k_hi
                    Dim k_mid As Integer = (k_lo + k_hi + 1) \ 2
                    If TextWidth(k_text.Substring(k_pos, k_mid - k_pos), k_font) <= k_maxWidth Then k_lo = k_mid Else k_hi = k_mid - 1
                End While
                k_cut = k_lo
            End If
            k_starts.Add(k_pos)
            k_lengths.Add(k_cut - k_pos)
            k_pos = k_cut
        End While
        k_node.LineStarts = k_starts.ToArray()
        k_node.LineLengths = k_lengths.ToArray()
    End Sub

    ''' <summary>The index in <paramref name="k_text"/> whose left edge is nearest to <paramref name="k_x"/> pixels from its start.</summary>
    Friend Function CharAt(k_text As String, k_font As Font, k_x As Integer) As Integer
        If k_x <= 0 OrElse k_text.Length = 0 Then Return 0
        If k_x >= TextWidth(k_text, k_font) Then Return k_text.Length
        Dim k_lo As Integer = 0
        Dim k_hi As Integer = k_text.Length
        While k_lo < k_hi
            Dim k_mid As Integer = (k_lo + k_hi + 1) \ 2
            If TextWidth(k_text.Substring(0, k_mid), k_font) <= k_x Then k_lo = k_mid Else k_hi = k_mid - 1
        End While
        If k_lo < k_text.Length Then
            Dim k_left As Integer = TextWidth(k_text.Substring(0, k_lo), k_font)
            Dim k_right As Integer = TextWidth(k_text.Substring(0, k_lo + 1), k_font)
            If k_x - k_left > (k_right - k_left) \ 2 Then k_lo += 1
        End If
        Return k_lo
    End Function

    ''' <summary>Index into the open rows of the last row that starts at or above <paramref name="k_contentY"/>; -1 if none.</summary>
    Private Function FindRow(k_contentY As Integer) As Integer
        Dim k_lo As Integer = 0
        Dim k_hi As Integer = _rows.Count - 1
        Dim k_found As Integer = -1
        While k_lo <= k_hi
            Dim k_mid As Integer = (k_lo + k_hi) \ 2
            If _rows(k_mid).RowTop <= k_contentY Then
                k_found = k_mid
                k_lo = k_mid + 1
            Else
                k_hi = k_mid - 1
            End If
        End While
        Return k_found
    End Function

    ' ── Scrolling ────────────────────────────────────────────────────────────

    Private Sub LayoutScrollBar()
        Dim k_barWidth As Integer = Px(KBotScrollBar.GrosimeImplicita)
        If _hasBar AndAlso Not KBotDesignTime.IsDesignTime(Me) Then
            vScroll.SetBounds(ClientSize.Width - k_barWidth - 1, 1, k_barWidth, Math.Max(0, ClientSize.Height - 2))
            vScroll.SmallChange = Math.Max(1, Px(20))
            vScroll.SetRange(0, Math.Max(0, _contentHeight - 1), Math.Max(1, ClientSize.Height), vScroll.Value)
            vScroll.Visible = True
        Else
            vScroll.Visible = False
            vScroll.SetRange(0, 0, 1, 0)
        End If
    End Sub

    ''' <summary>How far the rows are scrolled up, in device px.</summary>
    Private ReadOnly Property ScrollOffset As Integer
        Get
            Return If(_hasBar, vScroll.Value, 0)
        End Get
    End Property

    Private Sub ScrollBy(k_delta As Integer)
        If Not _hasBar Then Return
        vScroll.Value += k_delta
    End Sub

    Private Sub vScroll_ValueChanged(k_sender As Object, k_e As EventArgs) Handles vScroll.ValueChanged
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseWheel(k_e As MouseEventArgs)
        MyBase.OnMouseWheel(k_e)
        Try
            ScrollBy(-Math.Sign(k_e.Delta) * Px(20) * 3)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotTextTree.OnMouseWheel", ex)
        End Try
    End Sub

End Class
