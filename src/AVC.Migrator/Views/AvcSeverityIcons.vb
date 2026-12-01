Imports System.Drawing.Drawing2D
Imports KBot.Migrator

''' <summary>
''' Slice ME01-40: the icons of the column «Tip» of «Randuri cu probleme»: an error is a filled circle with a cross, a warning a filled
''' triangle with an exclamation mark (two shapes, so they read without colour too). Drawn with GDI in colours of the theme palette and
''' cached; the grid does not dispose them. UI thread only.
''' </summary>
Friend NotInheritable Class AvcSeverityIcons

    Private Sub New()
    End Sub

    Private Shared ReadOnly _cache As New Dictionary(Of String, Image)(StringComparer.Ordinal)

    ''' <param name="k_color">The body of the icon.</param>
    ''' <param name="k_glyph">The cross or the exclamation mark drawn on it.</param>
    Public Shared Function Draw(k_severity As FindingClass, k_color As Color, k_glyph As Color, k_size As Integer) As Image
        Dim k_key As String = $"{CInt(k_severity)}:{k_color.ToArgb()}:{k_glyph.ToArgb()}:{k_size}"
        Dim k_cached As Image = Nothing
        If _cache.TryGetValue(k_key, k_cached) Then Return k_cached
        Dim k_bitmap As New Bitmap(k_size, k_size)
        Using k_graphics As Graphics = Graphics.FromImage(k_bitmap)
            k_graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using k_brush As New SolidBrush(k_color), k_pen As New Pen(k_glyph, Math.Max(1.4F, k_size * 0.12F))
                k_pen.StartCap = LineCap.Round
                k_pen.EndCap = LineCap.Round
                Select Case k_severity
                    Case FindingClass.Blocant
                        Dim k_margin As Single = k_size * 0.08F
                        k_graphics.FillEllipse(k_brush, k_margin, k_margin, k_size - 2 * k_margin, k_size - 2 * k_margin)
                        Dim k_low As Single = k_size * 0.34F
                        Dim k_high As Single = k_size * 0.66F
                        k_graphics.DrawLine(k_pen, k_low, k_low, k_high, k_high)
                        k_graphics.DrawLine(k_pen, k_low, k_high, k_high, k_low)
                    Case FindingClass.Atentie
                        k_graphics.FillPolygon(k_brush, New PointF() {
                            New PointF(k_size * 0.5F, k_size * 0.04F),
                            New PointF(k_size * 0.98F, k_size * 0.92F),
                            New PointF(k_size * 0.02F, k_size * 0.92F)})
                        k_graphics.DrawLine(k_pen, k_size * 0.5F, k_size * 0.36F, k_size * 0.5F, k_size * 0.6F)
                        k_graphics.DrawLine(k_pen, k_size * 0.5F, k_size * 0.76F, k_size * 0.5F, k_size * 0.77F)
                    Case Else
                        Throw New ArgumentOutOfRangeException(NameOf(k_severity), k_severity, "Only errors and warnings have an icon.")
                End Select
            End Using
        End Using
        _cache(k_key) = k_bitmap
        Return k_bitmap
    End Function

End Class
