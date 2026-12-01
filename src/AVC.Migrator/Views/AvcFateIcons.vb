Imports System.Drawing.Drawing2D
Imports KBot.Migrator

''' <summary>
''' Slice ME01-41: the icons of the column «Ce se intampla» of «Detalii E-Factura»: a filled circle with a check mark (written), two bars
''' (already there), one bar (left out) or a cross (blocked), so they read without colour too. Drawn with GDI in colours of the theme palette
''' and cached; the grid does not dispose them. UI thread only.
''' </summary>
Friend NotInheritable Class AvcFateIcons

    Private Sub New()
    End Sub

    Private Shared ReadOnly _cache As New Dictionary(Of String, Image)(StringComparer.Ordinal)

    ''' <param name="k_color">The body of the icon.</param>
    ''' <param name="k_glyph">The mark drawn on it.</param>
    Public Shared Function Draw(k_fate As EfRowFate, k_color As Color, k_glyph As Color, k_size As Integer) As Image
        Dim k_key As String = $"{CInt(k_fate)}:{k_color.ToArgb()}:{k_glyph.ToArgb()}:{k_size}"
        Dim k_cached As Image = Nothing
        If _cache.TryGetValue(k_key, k_cached) Then Return k_cached
        Dim k_bitmap As New Bitmap(k_size, k_size)
        Using k_graphics As Graphics = Graphics.FromImage(k_bitmap)
            k_graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using k_brush As New SolidBrush(k_color), k_pen As New Pen(k_glyph, Math.Max(1.4F, k_size * 0.12F))
                k_pen.StartCap = LineCap.Round
                k_pen.EndCap = LineCap.Round
                Dim k_margin As Single = k_size * 0.08F
                k_graphics.FillEllipse(k_brush, k_margin, k_margin, k_size - 2 * k_margin, k_size - 2 * k_margin)
                Dim k_low As Single = k_size * 0.3F
                Dim k_high As Single = k_size * 0.7F
                Select Case k_fate
                    Case EfRowFate.Brought
                        k_graphics.DrawLines(k_pen, New PointF() {
                            New PointF(k_low, k_size * 0.52F), New PointF(k_size * 0.44F, k_size * 0.66F), New PointF(k_high, k_size * 0.36F)})
                    Case EfRowFate.Exists
                        k_graphics.DrawLine(k_pen, k_low, k_size * 0.4F, k_high, k_size * 0.4F)
                        k_graphics.DrawLine(k_pen, k_low, k_size * 0.6F, k_high, k_size * 0.6F)
                    Case EfRowFate.LeftOut
                        k_graphics.DrawLine(k_pen, k_low, k_size * 0.5F, k_high, k_size * 0.5F)
                    Case EfRowFate.Blocked
                        k_graphics.DrawLine(k_pen, k_size * 0.34F, k_size * 0.34F, k_size * 0.66F, k_size * 0.66F)
                        k_graphics.DrawLine(k_pen, k_size * 0.34F, k_size * 0.66F, k_size * 0.66F, k_size * 0.34F)
                    Case Else
                        Throw New ArgumentOutOfRangeException(NameOf(k_fate), k_fate, "Unknown row fate.")
                End Select
            End Using
        End Using
        _cache(k_key) = k_bitmap
        Return k_bitmap
    End Function

End Class
