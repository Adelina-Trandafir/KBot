Option Strict On
Imports System.Drawing
Imports KBot.Theming

Partial Friend NotInheritable Class KBotToolTipWindow

    Private Const LegacyMaxLines As Integer = 10
    Private _legacyLayout As Boolean
    Private _legacyScale As Single = 1.0F
    Private _parts As List(Of AdvancedTreeControl.RichTextPart)
    Private _lines As List(Of List(Of AdvancedTreeControl.RichTextPart))
    Private _lineHeight As Integer
    Private _contentWidth As Integer
    Private _contentHeight As Integer

    Private Function LegacyPixels(p_logical As Integer) As Integer
        Return CInt(Math.Round(p_logical * _legacyScale))
    End Function

    Private Sub ReleaseLegacyText()
        If _parts IsNot Nothing Then
            For Each part As AdvancedTreeControl.RichTextPart In _parts
                part.Font.Dispose()
            Next
        End If
        _parts = Nothing
        _lines = Nothing
    End Sub

    ' SLICE-0035-02: existing node and grid-provider tooltips keep their layout.
    Friend Sub ShowLegacyTip(p_content As KBotToolTipContent, p_style As KBotToolTipStyle,
                             p_controlFont As Font, p_screenPos As Point, p_autoHideMs As Integer,
                             p_scrollable As Boolean)
        _autoHide.Stop()
        ReleaseFonts()
        ReleaseLegacyText()
        _legacyLayout = True
        _content = p_content
        _style = p_style
        _cellTextBounds = Rectangle.Empty
        _tableModel = Nothing
        _tableRect = Rectangle.Empty
        ResolveColors()
        _fill = Color.FromArgb(255, _fill)
        _border = Color.FromArgb(180, CInt(_fill.R * 0.6), CInt(_fill.G * 0.6), CInt(_fill.B * 0.6))

        Dim screen As Screen = Screen.FromPoint(p_screenPos)
        If Not IsHandleCreated OrElse Screen.FromControl(Me).DeviceName <> screen.DeviceName Then
            Me.Location = p_screenPos
        End If
        If Not IsHandleCreated Then CreateHandle()
        _legacyScale = AppScaling.FactorFor(Me)

        Dim area As Rectangle = screen.WorkingArea
        Dim gap As Integer = LegacyPixels(4)
        Dim padding As Integer = LegacyPixels(4)
        Dim x As Integer = p_screenPos.X + LegacyPixels(16)
        Dim y As Integer = p_screenPos.Y + LegacyPixels(20)
        Dim width As Integer
        Dim height As Integer
        Dim errorMessage As String = Nothing
        If Not String.IsNullOrEmpty(p_content.TableXml) AndAlso
            TooltipTableParser.TryParse(p_content.TableXml, _tableModel, errorMessage) Then
            Using graphics As Graphics = CreateGraphics()
                MeasureTable(graphics, Integer.MaxValue)
            End Using
            Dim roomBelow As Integer = area.Bottom - y
            Dim roomAbove As Integer = p_screenPos.Y - area.Top - gap
            _firstTableRow = 0
            _visibleTableRows = _tableModel.Rows.Count
            If p_scrollable Then SetTableViewport(Math.Max(roomAbove, roomBelow) - padding * 2 - gap)
            _tableRect = New Rectangle(padding, padding, _tableWidth, _tableHeight)
            width = _tableWidth + padding * 2
            height = Math.Min(_tableHeight + padding * 2, area.Height)
            If p_scrollable AndAlso roomAbove > roomBelow Then
                y = p_screenPos.Y - height - gap
            ElseIf y + height > area.Bottom Then
                y = area.Bottom - height - gap
            End If
            y = Math.Max(y, area.Top)
        Else
            Dim text As String = p_content.Text
            If errorMessage IsNot Nothing Then
                text = "<color=#CC0000><b>Tooltip XML invalid</b></color>" & vbLf & errorMessage
            End If
            Using tooltipFont As New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point)
                _parts = AdvancedTreeControl.ParseRichText(If(text, String.Empty), tooltipFont, _fore)
                MeasureContent(p_controlFont, _fore)
            End Using
            width = _contentWidth + padding * 2
            height = _contentHeight + padding * 2
            If y + height > area.Bottom Then y = p_screenPos.Y - height - gap
        End If
        If x + width > area.Right Then x = p_screenPos.X - width - gap
        If _tableModel IsNot Nothing Then x = Math.Max(x, area.Left)
        ShowInBounds(New Rectangle(x, y, width, height), p_autoHideMs)
    End Sub

    Private Sub MeasureContent(p_baseFont As Font, p_baseColor As Color)
        Try
            Using fmt As StringFormat = StringFormat.GenericTypographic,
                  g As Graphics = CreateGraphics()
                fmt.FormatFlags = fmt.FormatFlags Or StringFormatFlags.MeasureTrailingSpaces
                _lineHeight = p_baseFont.Height + LegacyPixels(2)

                ' ── Step 1: Split _parts în linii logice (după \n explicit) ──────────────
                Dim logicalLines As New List(Of List(Of AdvancedTreeControl.RichTextPart))
                Dim currentLine As New List(Of AdvancedTreeControl.RichTextPart)

                For Each part In _parts
                    If part.Text.Contains(vbLf) OrElse part.Text.Contains(vbCrLf) Then
                        Dim subLines() As String = part.Text.Replace(vbCrLf, vbLf).Split(vbLf)
                        For i = 0 To subLines.Length - 1
                            If subLines(i).Length > 0 Then
                                Dim sub_part = part
                                sub_part.Text = subLines(i)
                                currentLine.Add(sub_part)
                            End If
                            If i < subLines.Length - 1 Then
                                logicalLines.Add(currentLine)
                                currentLine = New List(Of AdvancedTreeControl.RichTextPart)
                            End If
                        Next
                    Else
                        currentLine.Add(part)
                    End If
                Next
                If currentLine.Count > 0 Then logicalLines.Add(currentLine)
                If logicalLines.Count = 0 Then logicalLines.Add(New List(Of AdvancedTreeControl.RichTextPart))

                ' ── Step 2: Word-wrap fiecare linie logică → linii vizuale ───────────────
                Dim allVisualLines As New List(Of List(Of AdvancedTreeControl.RichTextPart))
                For Each logLine In logicalLines
                    For Each vLine In WrapLogicalLine(logLine, LegacyPixels(400), g, fmt)
                        allVisualLines.Add(vLine)
                    Next
                Next

                ' ── Step 3: Aplică LegacyMaxLines — trunchează cu "…" dacă e nevoie ───────────
                Dim truncated As Boolean = allVisualLines.Count > LegacyMaxLines
                If truncated Then
                    _lines = allVisualLines.GetRange(0, LegacyMaxLines)
                    ' Adaugă "…" la ultimul part din ultima linie
                    Dim lastLine = _lines(LegacyMaxLines - 1)
                    If lastLine.Count > 0 Then
                        Dim lp = lastLine(lastLine.Count - 1)
                        lastLine(lastLine.Count - 1) = New AdvancedTreeControl.RichTextPart With {
                    .Text = lp.Text.TrimEnd() & "…",
                    .Font = lp.Font,
                    .ForeColor = lp.ForeColor,
                    .BackColor = lp.BackColor,
                    .HasBackColor = lp.HasBackColor
                }
                    Else
                        lastLine.Add(New AdvancedTreeControl.RichTextPart With {
                    .Text = "…",
                    .Font = p_baseFont,
                    .ForeColor = p_baseColor,
                    .HasBackColor = False
                })
                    End If
                Else
                    _lines = allVisualLines
                End If

                ' ── Step 4: Calculează dimensiunile finale ────────────────────────────────
                Dim maxLineW As Single = 0
                For Each line In _lines
                    Dim lineW As Single = 0
                    Dim aerRand As Integer = LegacyPixels(2)
                    Dim lineH As Integer = p_baseFont.Height + aerRand
                    For Each part In line
                        Dim sz As SizeF = g.MeasureString(If(part.Text = "", " ", part.Text), part.Font, PointF.Empty, fmt)
                        lineW += sz.Width
                        If part.Font.Height + aerRand > lineH Then lineH = part.Font.Height + aerRand
                    Next
                    If lineW > maxLineW Then maxLineW = lineW
                    If lineH > _lineHeight Then _lineHeight = lineH
                Next

                _contentWidth = CInt(Math.Ceiling(maxLineW))
                _contentHeight = _lines.Count * _lineHeight
            End Using

        Catch ex As Exception
            GlobalErrorLog.Write("KBotToolTipWindow.MeasureContent", ex)
        End Try
    End Sub

    Private Shared Function WrapLogicalLine(p_parts As List(Of AdvancedTreeControl.RichTextPart), p_maxWidth As Integer, p_g As Graphics, p_fmt As StringFormat) As List(Of List(Of AdvancedTreeControl.RichTextPart))
        Try
            Dim result As New List(Of List(Of AdvancedTreeControl.RichTextPart))
            Dim curLine As New List(Of AdvancedTreeControl.RichTextPart)
            Dim curW As Single = 0

            For Each part In p_parts
                Dim tokens As List(Of String) = SplitToWordTokens(part.Text)

                For Each token In tokens
                    ' La începutul unui rând nou eliminăm spațiile de leading
                    Dim word As String = If(curW = 0, token.TrimStart(" "c), token)
                    If word.Length = 0 Then Continue For

                    Dim wordW As Single = p_g.MeasureString(word, part.Font, PointF.Empty, p_fmt).Width

                    If wordW > p_maxWidth Then
                        ' ── Cuvânt prea lung: flush linie curentă, apoi rupe caracter cu caracter ──
                        If curLine.Count > 0 Then
                            result.Add(curLine)
                            curLine = New List(Of AdvancedTreeControl.RichTextPart)
                            curW = 0
                        End If
                        Dim remaining As String = word.TrimStart(" "c)
                        While remaining.Length > 0
                            Dim chunk As String = ""
                            For c As Integer = 1 To remaining.Length
                                Dim test As String = remaining.Substring(0, c)
                                If p_g.MeasureString(test, part.Font, PointF.Empty, p_fmt).Width <= p_maxWidth Then
                                    chunk = test
                                Else
                                    Exit For
                                End If
                            Next
                            If chunk.Length = 0 Then chunk = remaining.Substring(0, 1) ' safety

                            curLine.Add(New AdvancedTreeControl.RichTextPart With {
                            .Text = chunk,
                            .Font = part.Font,
                            .ForeColor = part.ForeColor,
                            .BackColor = part.BackColor,
                            .HasBackColor = part.HasBackColor
                        })
                            curW = p_g.MeasureString(chunk, part.Font, PointF.Empty, p_fmt).Width
                            remaining = remaining.Substring(chunk.Length)

                            If remaining.Length > 0 Then
                                result.Add(curLine)
                                curLine = New List(Of AdvancedTreeControl.RichTextPart)
                                curW = 0
                            End If
                        End While

                    ElseIf curW + wordW <= p_maxWidth Then
                        ' ── Încape pe linia curentă ───────────────────────────────────────────
                        curLine.Add(New AdvancedTreeControl.RichTextPart With {
                        .Text = word,
                        .Font = part.Font,
                        .ForeColor = part.ForeColor,
                        .BackColor = part.BackColor,
                        .HasBackColor = part.HasBackColor
                    })
                        curW += wordW

                    Else
                        ' ── Nu încape: rupe linia, pune cuvântul pe rândul următor ───────────
                        If curLine.Count > 0 Then
                            result.Add(curLine)
                            curLine = New List(Of AdvancedTreeControl.RichTextPart)
                            curW = 0
                        End If
                        Dim trimmed As String = token.TrimStart(" "c)
                        If trimmed.Length > 0 Then
                            curLine.Add(New AdvancedTreeControl.RichTextPart With {
                            .Text = trimmed,
                            .Font = part.Font,
                            .ForeColor = part.ForeColor,
                            .BackColor = part.BackColor,
                            .HasBackColor = part.HasBackColor
                        })
                            curW = p_g.MeasureString(trimmed, part.Font, PointF.Empty, p_fmt).Width
                        End If
                    End If
                Next
            Next

            If curLine.Count > 0 Then result.Add(curLine)
            If result.Count = 0 Then result.Add(New List(Of AdvancedTreeControl.RichTextPart))
            Return result

        Catch ex As Exception
            GlobalErrorLog.Write("KBotToolTipWindow.WrapLogicalLine", ex)
            ' În caz de eroare, returnăm totul pe o singură linie (fără word-wrap)
            Return New List(Of List(Of AdvancedTreeControl.RichTextPart)) From {p_parts}
        End Try
    End Function

    Private Shared Function SplitToWordTokens(p_text As String) As List(Of String)
        Dim tokens As New List(Of String)
        If String.IsNullOrEmpty(p_text) Then Return tokens
        Dim i As Integer = 0
        While i < p_text.Length
            Dim start As Integer = i
            ' Citim caractere non-spațiu
            While i < p_text.Length AndAlso p_text(i) <> " "c
                i += 1
            End While
            ' Citim spațiile trailing
            While i < p_text.Length AndAlso p_text(i) = " "c
                i += 1
            End While
            tokens.Add(p_text.Substring(start, i - start))
        End While
        Return tokens
    End Function

    Private Sub PaintRichText(p_g As Graphics)
        Using fmt As StringFormat = StringFormat.GenericTypographic
            fmt.FormatFlags = fmt.FormatFlags Or StringFormatFlags.MeasureTrailingSpaces

            Dim y As Single = LegacyPixels(4)
            For Each line In _lines
                Dim x As Single = LegacyPixels(4)
                For Each part In line
                    Dim sz As SizeF = p_g.MeasureString(If(part.Text = "", " ", part.Text), part.Font, PointF.Empty, fmt)

                    If part.HasBackColor Then
                        Using bb As New SolidBrush(part.BackColor)
                            p_g.FillRectangle(bb, x, y, sz.Width, _lineHeight)
                        End Using
                    End If

                    Dim textY As Single = y + (_lineHeight - part.Font.Height) / 2.0F
                    Using tb As New SolidBrush(part.ForeColor)
                        p_g.DrawString(part.Text, part.Font, tb, x, textY, fmt)
                    End Using

                    x += sz.Width
                Next
                y += _lineHeight
            Next
        End Using
    End Sub
End Class
