Option Strict On
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Partial Friend NotInheritable Class KBotToolTipWindow

    ' Coloanele automate păstrează loc pentru elipsă când XML-ul limitează lățimea.
    Private Const MIN_AUTO_COL_WIDTH As Integer = 24

    ' ── Stare mod tabel ─────────────────────────────────────────────────
    Private _tableRect As Rectangle
    Private _tableModel As TooltipTableModel = Nothing

    ' Dimensiuni în pixeli după scalarea măsurilor din XML.
    Private _colWidths() As Integer = Array.Empty(Of Integer)()
    Private _rowHeight As Integer = 0
    Private _tableWidth As Integer
    Private _tableHeight As Integer
    Private _firstTableRow As Integer
    Private _visibleTableRows As Integer

    Private Function TablePixels(p_logical As Integer) As Integer
        Return If(_legacyLayout, LegacyPixels(p_logical), Dpi(p_logical))
    End Function

    Private Sub SetTableViewport(p_availableHeight As Integer)
        _firstTableRow = 0
        _visibleTableRows = _tableModel.Rows.Count
        If _rowHeight <= 0 Then Return

        Dim k_bands As Integer = If(_tableModel.HeaderRow Is Nothing, 0, 1) + If(_tableModel.FooterRow Is Nothing, 0, 1)
        Dim k_rowsOnScreen As Integer = p_availableHeight \ _rowHeight - k_bands
        _visibleTableRows = Math.Min(_visibleTableRows, Math.Max(1, k_rowsOnScreen))
        _tableHeight = (_visibleTableRows + k_bands) * _rowHeight
    End Sub

    Friend Function ScrollTable(p_rows As Integer) As Boolean
        If Not IsTipVisible OrElse _tableModel Is Nothing Then Return False
        Dim k_lastStart As Integer = _tableModel.Rows.Count - _visibleTableRows
        If k_lastStart <= 0 Then Return False
        _firstTableRow = Math.Clamp(_firstTableRow + p_rows, 0, k_lastStart)
        Invalidate()
        Return True
    End Function

    ' ====================================================================
    '  MĂSURARE
    ' ====================================================================
    Private Sub MeasureTable(p_g As Graphics, p_availableWidth As Integer)
        _tableWidth = 0
        _tableHeight = 0
        _rowHeight = 0
        Try
            If _tableModel Is Nothing Then Return
            Dim cfg As TableConfig = _tableModel.Config
            Dim nCols As Integer = _tableModel.ColCount
            If nCols < 1 Then Return

            Using tableFont As New Font(cfg.FontName, cfg.FontSize, FontStyle.Regular, GraphicsUnit.Point)

                ' Măsurile din XML sunt LOGICE (px @96dpi) — cine scrie tooltipul le tastează o
                ' dată, la 100%, și se așteaptă ca la 150% tabelul să crească odată cu textul
                ' (felia 0040). Se scalează AICI, la măsurare, ca tot restul geometriei.
                Dim padH As Integer = TablePixels(cfg.CellPaddingH)
                Dim padV As Integer = TablePixels(cfg.CellPaddingV)

                ' rowHeight: fix (din config) sau auto (din font + padding vertical)
                If cfg.RowHeight > 0 Then
                    _rowHeight = TablePixels(cfg.RowHeight)
                Else
                    Dim fontHeight As Integer = If(_legacyLayout, tableFont.Height, CInt(Math.Ceiling(tableFont.GetHeight(p_g))))
                    _rowHeight = fontHeight + padV * 2
                End If

                ReDim _colWidths(nCols - 1)
                Dim isFixed(nCols - 1) As Boolean

                ' 1. Lățimi FIXE din celulele de header cu Width > 0
                If _tableModel.HeaderRow IsNot Nothing Then
                    Dim hr As TtRow = _tableModel.HeaderRow
                    Dim lim As Integer = Math.Min(nCols, hr.Cells.Count) - 1
                    For i As Integer = 0 To lim
                        Dim hc As TtCell = hr.Cells(i)
                        If hc.Width > 0 Then
                            _colWidths(i) = TablePixels(hc.Width)  ' Width = lățimea TOTALĂ a coloanei, logică
                            isFixed(i) = True
                        End If
                    Next
                End If

                ' 2. Lățimi AUTO = max(conținut pe toată coloana) + 2*PadH
                For i As Integer = 0 To nCols - 1
                    If Not isFixed(i) Then
                        Dim maxContent As Integer = 0
                        maxContent = Math.Max(maxContent, MeasureCellContent(p_g, tableFont, RowCellAt(_tableModel.HeaderRow, i)))
                        For Each r As TtRow In _tableModel.Rows
                            maxContent = Math.Max(maxContent, MeasureCellContent(p_g, tableFont, RowCellAt(r, i)))
                        Next
                        maxContent = Math.Max(maxContent, MeasureCellContent(p_g, tableFont, RowCellAt(_tableModel.FooterRow, i),
                                                                             Not _legacyLayout AndAlso cfg.FooterItalic))
                        _colWidths(i) = maxContent + padH * 2
                    End If
                Next

                ' 3. Aplică MaxWidth (S2): strânge DOAR coloanele auto, proporțional, cu plafon minim
                Dim natural As Integer = _colWidths.Sum()
                Dim latimeMaxima As Integer = TablePixels(cfg.MaxWidth)
                If cfg.MaxWidth > 0 AndAlso natural > latimeMaxima Then
                    ShrinkAutoColumns(_colWidths, isFixed, latimeMaxima)
                End If

                ' 4. Dimensiuni finale
                FitTableToScreen(p_availableWidth)
                _tableWidth = _colWidths.Sum()

                Dim nRows As Integer = 0
                If _tableModel.HeaderRow IsNot Nothing Then nRows += 1
                nRows += _tableModel.Rows.Count
                If _tableModel.FooterRow IsNot Nothing Then nRows += 1
                _tableHeight = nRows * _rowHeight
            End Using

        Catch ex As Exception
            GlobalErrorLog.Write("KBotToolTipWindow.MeasureTable", ex)
        End Try
    End Sub

    ' XML MaxWidth păstrează coloanele fixe. Limita fizică a monitorului se aplică tuturor.
    Private Sub FitTableToScreen(p_availableWidth As Integer)
        Dim naturalWidth As Integer = _colWidths.Sum()
        If naturalWidth <= p_availableWidth Then Return
        Dim right As Integer = 0
        Dim scaledLeft As Integer = 0
        For i As Integer = 0 To _colWidths.Length - 1
            right += _colWidths(i)
            Dim scaledRight As Integer = CInt(Math.Round(right * CDbl(p_availableWidth) / naturalWidth))
            _colWidths(i) = scaledRight - scaledLeft
            scaledLeft = scaledRight
        Next
    End Sub

    ' ====================================================================
    '  DESENARE
    ' ====================================================================
    Private Sub PaintTable(p_g As Graphics)
        Dim previous As GraphicsState = p_g.Save()
        Try
            If _tableModel Is Nothing OrElse _colWidths.Length = 0 Then Return
            Dim cfg As TableConfig = _tableModel.Config

            If Not _legacyLayout Then p_g.SetClip(_tableRect, CombineMode.Intersect)
            p_g.SmoothingMode = SmoothingMode.None   ' grilă 1px crisp (fundalul rotunjit s-a desenat deja cu AntiAlias)

            Using tableFont As New Font(cfg.FontName, cfg.FontSize, FontStyle.Regular, GraphicsUnit.Point)
                Using gridPen As New Pen(cfg.GridColor, 1)

                    Dim x0 As Integer = _tableRect.Left
                    Dim y As Integer = _tableRect.Top

                    ' ── Header ──────────────────────────────────────────────
                    If _tableModel.HeaderRow IsNot Nothing Then
                        Using hb As New SolidBrush(cfg.HeaderBackColor)
                            p_g.FillRectangle(hb, x0, y, _tableWidth, _rowHeight)
                        End Using
                        PaintRow(p_g, tableFont, _tableModel.HeaderRow, x0, y, cfg, p_isHeader:=True, p_isFooter:=False)
                        y += _rowHeight
                        If cfg.GridVisible Then p_g.DrawLine(gridPen, x0, y, x0 + _tableWidth, y)
                    End If

                    ' ── Rânduri de date ─────────────────────────────────────
                    Dim hasFooter As Boolean = (_tableModel.FooterRow IsNot Nothing)
                    Dim lastBody As Integer = _firstTableRow + _visibleTableRows - 1
                    For idx As Integer = _firstTableRow To lastBody
                        Dim r As TtRow = _tableModel.Rows(idx)
                        If Not r.BackColor.IsEmpty Then
                            Using rb As New SolidBrush(r.BackColor)
                                p_g.FillRectangle(rb, x0, y, _tableWidth, _rowHeight)
                            End Using
                        End If
                        PaintRow(p_g, tableFont, r, x0, y, cfg, p_isHeader:=False, p_isFooter:=False)
                        y += _rowHeight
                        ' suprimă linia sub ultimul rând de date dacă urmează footer (separatorul footer-ului o desenează)
                        If cfg.GridVisible AndAlso Not (idx = lastBody AndAlso hasFooter) Then
                            p_g.DrawLine(gridPen, x0, y, x0 + _tableWidth, y)
                        End If
                    Next

                    ' ── Footer ───────────────────────────────────────────────
                    If _tableModel.FooterRow IsNot Nothing Then
                        ' separator discret 1px deasupra footer-ului, în GridColor
                        If cfg.FooterSeparator Then p_g.DrawLine(gridPen, x0, y, x0 + _tableWidth, y)
                        If Not _tableModel.FooterRow.BackColor.IsEmpty Then
                            Using fb As New SolidBrush(_tableModel.FooterRow.BackColor)
                                p_g.FillRectangle(fb, x0, y, _tableWidth, _rowHeight)
                            End Using
                        End If
                        PaintRow(p_g, tableFont, _tableModel.FooterRow, x0, y, cfg, p_isHeader:=False, p_isFooter:=True)
                        y += _rowHeight
                    End If

                    ' ── Linii verticale de grilă (peste toată înălțimea) ──────
                    If cfg.GridVisible Then
                        Dim vx As Integer = x0
                        For i As Integer = 0 To _colWidths.Length - 2   ' nu după ultima coloană
                            vx += _colWidths(i)
                            p_g.DrawLine(gridPen, vx, _tableRect.Top, vx, _tableRect.Bottom)
                        Next
                    End If

                End Using
            End Using

        Catch ex As Exception
            GlobalErrorLog.Write("KBotToolTipWindow.PaintTable", ex)
        Finally
            p_g.Restore(previous)
        End Try
    End Sub

    Private Sub PaintRow(p_g As Graphics, p_baseFont As Font, p_row As TtRow,
                         p_x0 As Integer, p_y As Integer, p_cfg As TableConfig,
                         p_isHeader As Boolean, p_isFooter As Boolean)

        Using fmt As New StringFormat(StringFormat.GenericTypographic)
            fmt.FormatFlags = fmt.FormatFlags Or StringFormatFlags.MeasureTrailingSpaces Or StringFormatFlags.NoWrap
            fmt.LineAlignment = StringAlignment.Center
            fmt.Trimming = StringTrimming.EllipsisCharacter

            Dim x As Integer = p_x0
            For i As Integer = 0 To _colWidths.Length - 1
                Dim colW As Integer = _colWidths(i)
                Dim cell As TtCell = RowCellAt(p_row, i)

                If cell IsNot Nothing Then
                    ' Fundal celulă (suprascrie fundalul rândului)
                    If Not cell.BackColor.IsEmpty Then
                        Using cb As New SolidBrush(cell.BackColor)
                            p_g.FillRectangle(cb, x, p_y, colW, _rowHeight)
                        End Using
                    End If

                        If Not String.IsNullOrEmpty(cell.Text) AndAlso colW > TablePixels(p_cfg.CellPaddingH) * 2 AndAlso
                            _rowHeight > TablePixels(p_cfg.CellPaddingV) * 2 Then
                        ' Font derivat per celulă
                        Dim fs As FontStyle = FontStyle.Regular
                        If cell.Bold Then fs = fs Or FontStyle.Bold
                        If cell.Italic OrElse (p_isFooter AndAlso p_cfg.FooterItalic) Then fs = fs Or FontStyle.Italic

                        Using cf As New Font(p_baseFont, fs)
                            ' Culoare text: explicit > header-default > tooltip-default
                            Dim fore As Color
                            If Not cell.ForeColor.IsEmpty Then
                                fore = cell.ForeColor
                            ElseIf p_isHeader Then
                                fore = p_cfg.HeaderForeColor
                            Else
                                fore = _fore
                            End If

                            ' Aliniere
                            Select Case cell.Align
                                Case HorizontalAlignment.Right : fmt.Alignment = StringAlignment.Far
                                Case HorizontalAlignment.Center : fmt.Alignment = StringAlignment.Center
                                Case Else : fmt.Alignment = StringAlignment.Near
                            End Select

                            ' Aceleași margini scalate ca la măsurare (MeasureTable) — două
                            ' interpretări ar însemna un text care nu încape în celula măsurată.
                                Dim padH As Integer = TablePixels(p_cfg.CellPaddingH)
                                Dim padV As Integer = TablePixels(p_cfg.CellPaddingV)
                            Dim cellRect As New RectangleF(
                                x + padH,
                                p_y + padV,
                                Math.Max(0, colW - padH * 2),
                                Math.Max(0, _rowHeight - padV * 2))

                            Using tb As New SolidBrush(fore)
                                p_g.DrawString(cell.Text, cf, tb, cellRect, fmt)
                            End Using
                        End Using
                    End If
                End If

                x += colW
            Next
        End Using
    End Sub

    ' ====================================================================
    '  HELPERS
    ' ====================================================================

    ' Lățimea conținutului unei celule (fără padding), cu fontul derivat (Bold/Italic).
    Private Function MeasureCellContent(p_g As Graphics, p_baseFont As Font, p_cell As TtCell, Optional p_italic As Boolean = False) As Integer
        If p_cell Is Nothing OrElse String.IsNullOrEmpty(p_cell.Text) Then Return 0

        Dim fs As FontStyle = FontStyle.Regular
        If p_cell.Bold Then fs = fs Or FontStyle.Bold
        If p_cell.Italic OrElse p_italic Then fs = fs Or FontStyle.Italic

        Using f As New Font(p_baseFont, fs)
            Using fmt As New StringFormat(StringFormat.GenericTypographic)
                fmt.FormatFlags = fmt.FormatFlags Or StringFormatFlags.MeasureTrailingSpaces
                Dim sz As SizeF = p_g.MeasureString(p_cell.Text, f, PointF.Empty, fmt)
                Return CInt(Math.Ceiling(sz.Width))
            End Using
        End Using
    End Function

    ' Celula i dintr-un rând, sau Nothing dacă rândul lipsește / are mai puține celule (ragged).
    Private Function RowCellAt(p_row As TtRow, p_i As Integer) As TtCell
        If p_row Is Nothing Then Return Nothing
        If p_i < 0 OrElse p_i >= p_row.Cells.Count Then Return Nothing
        Return p_row.Cells(p_i)
    End Function

    ' Strânge proporțional DOAR coloanele auto ca Σ ≤ maxWidth, cu plafon minim.
    ' Coloanele fixe rămân neatinse; dacă fixele singure depășesc maxWidth,
    ' coloanele auto cad la plafon și se acceptă overflow.
    Private Sub ShrinkAutoColumns(ByRef p_widths() As Integer, p_isFixed() As Boolean, p_maxWidth As Integer)
        Dim fixedSum As Integer = 0
        Dim autoSum As Integer = 0
        For i As Integer = 0 To p_widths.Length - 1
            If p_isFixed(i) Then fixedSum += p_widths(i) Else autoSum += p_widths(i)
        Next
        If autoSum <= 0 Then Return   ' nimic auto de strâns

        Dim avail As Integer = p_maxWidth - fixedSum
        Dim scale As Double = If(avail > 0, avail / CDbl(autoSum), 0.0)

        ' Plafonul e logic ca tot restul: la 150% «loc de …» înseamnă mai mulți pixeli.
        Dim plafon As Integer = TablePixels(MIN_AUTO_COL_WIDTH)
        For i As Integer = 0 To p_widths.Length - 1
            If Not p_isFixed(i) Then
                Dim w As Integer = CInt(Math.Floor(p_widths(i) * scale))
                If w < plafon Then w = plafon
                p_widths(i) = w
            End If
        Next
    End Sub
End Class
