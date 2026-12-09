Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' Slice AV02-15 -- the PDF «Ordin de plata» (OP Cod Bare) of ONE order, drawn to look like the Access report rptOP2: an A4 page with the order twice, the second below a dashed line, the
''' boxes, the texts in Times New Roman, the two circles of «L.S.» and the PDF417 bar code. The positions come from <see cref="OpPdfLayout"/> (generated from the report), the bars from
''' <see cref="Pdf417Shapes"/> (the bars of the font, drawn as rectangles: no font is embedded). The text of the bar code is the one of the Access report (CODBARE1 + CODBARE2),
''' encoded by <c>Pdf417VbaEncoder</c>. Written to a file, never returned: the viewer opens files. Risky boundary (file I/O, the PDF library): logs and rethrows.
''' </summary>
Friend NotInheritable Class OpPdfWriter

    Private Sub New()
    End Sub

    ' Where the first exemplar starts on the page, in twips (measured on the model PDF of the operator: left 1.0 cm, top 0.8 cm of an A4 page).
    Private Const MarginLeft As Integer = 582
    Private Const MarginTop As Integer = 467
    Private Const TwipsPerPoint As Single = 20.0F
    ' Access text boxes keep a little air between the border and the text.
    Private Const FieldInsetLeft As Integer = 40
    Private Const FieldInsetTop As Integer = 12
    Private Const LabelInsetTop As Integer = 0
    ' A field taller than this (twips) holds text that wraps (the explanation): its text stays at the top.
    Private Const TallBox As Integer = 500

    ''' <summary>Writes the PDF of the order to <paramref name="k_path"/>.</summary>
    Friend Shared Sub Write(k_path As String, k_data As OpuriTiparire)
        Try
            ArgumentNullException.ThrowIfNull(k_data)
            Dim k_values As Dictionary(Of String, String) = Values(k_data)
            Dim k_codes As String = BarcodeText(k_data)
            ' the code page 1250 of the bar code is not in .NET by default: it is registered before the first use
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
            Dim k_symbol As String = Avacont.Pdf417VbaEncoder.Encode(k_codes, Encoding.GetEncoding(1250))
            Dim k_fonts As New PdfFonts()
            Using k_stream As New FileStream(k_path, FileMode.Create, FileAccess.Write, FileShare.Read)
                Dim k_doc As New Document(PageSize.A4, 0, 0, 0, 0)
                Dim k_writer As PdfWriter = PdfWriter.GetInstance(k_doc, k_stream)
                k_doc.AddTitle("Ordin de plata " & k_data.NrOP.ToString(CultureInfo.InvariantCulture))
                k_doc.Open()
                Dim k_cb As PdfContentByte = k_writer.DirectContent
                Dim k_pageHeight As Single = k_doc.PageSize.Height
                ' Two passes: first every box, line and circle (and the dashed line), then every text and the bar code, so no text is ever covered by a box.
                For k_pass As Integer = 0 To 1
                    Dim k_shapes As Boolean = k_pass = 0
                    For k_copy As Integer = 0 To 1
                        Dim k_top As Integer = MarginTop + k_copy * (OpPdfLayout.ExemplarHeight + OpPdfLayout.SeparatorHeight)
                        DrawExemplar(k_cb, k_pageHeight, k_top, k_values, k_symbol, k_fonts, k_shapes)
                        If k_shapes AndAlso k_copy = 0 Then DrawSeparator(k_cb, k_pageHeight, k_top + OpPdfLayout.ExemplarHeight + OpPdfLayout.SeparatorLineTop)
                    Next
                Next
                k_doc.Close()
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("OpPdfWriter.Write", ex)
            Throw
        End Try
    End Sub

    ' ── The values ──────────────────────────────────────────────────────────────

    ''' <summary>Access <c>Replace(Format([valoare],"#.00;#.00;0.00;0.00"), ",", ".")</c>: two decimals, a dot, no zero before the dot under 1.</summary>
    Friend Shared Function AmountText(k_value As Decimal) As String
        If k_value = 0D Then Return "0.00"
        Dim k_text As String = k_value.ToString("0.00", CultureInfo.InvariantCulture)
        Return If(k_text.StartsWith("0.", StringComparison.Ordinal), k_text.Substring(1), If(k_text.StartsWith("-0.", StringComparison.Ordinal), "-" & k_text.Substring(2), k_text))
    End Function

    Private Shared Function DateText(k_value As Date?) As String
        Return If(k_value.HasValue, k_value.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), String.Empty)
    End Function

    ' The commas of a text go (the treasury refuses them); the cedilla letters become the comma ones the model prints.
    Private Shared Function NoComma(k_text As String) As String
        Return CommaLetters(If(k_text, String.Empty)).Replace(","c, " "c)
    End Function

    Private Shared Function CommaLetters(k_text As String) As String
        Return k_text.Replace(ChrW(&H15F), ChrW(&H219)).Replace(ChrW(&H163), ChrW(&H21B)).Replace(ChrW(&H15E), ChrW(&H218)).Replace(ChrW(&H162), ChrW(&H21A))
    End Function

    Private Shared Function Values(k_d As OpuriTiparire) As Dictionary(Of String, String)
        Dim k_unit As String = If(k_d.DenUnitate.Length > 30, k_d.DenUnitate.Substring(0, 30), k_d.DenUnitate)
        Return New Dictionary(Of String, String)(StringComparer.Ordinal) From {
            {"nrop", k_d.NrOP.ToString(CultureInfo.InvariantCulture)},
            {"valoare", AmountText(k_d.Valoare)},
            {"sumalit", NumberWordsRo.SumaLit(CDbl(k_d.Valoare)).Replace(","c, " și ")},
            {"denunitate", NoComma(k_unit)},
            {"cfunitate", k_d.CFUnitate},
            {"adresa", NoComma(k_d.Adresa)},
            {"pbic", k_d.PBic.Trim()},
            {"contunitate", k_d.ContUnitate},
            {"bancaplatitor", NoComma(k_d.BancaPlatitor)},
            {"codangajament", k_d.CodAngajament},
            {"codindicator", k_d.CodIndicator},
            {"codprogram", k_d.CodProgram},
            {"denpartener", NoComma(k_d.DenPartener)},
            {"cfpartener", k_d.CFPartener},
            {"bbic", k_d.BBic.Trim()},
            {"contbeneficiar", k_d.ContBeneficiar},
            {"bancabeneficiar", NoComma(k_d.BancaBeneficiar)},
            {"explicatie", NoComma(k_d.Explicatie)},
            {"data", DateText(k_d.DataOP)}}
    End Function

    ''' <summary>The text of the bar code: CODBARE1 + CODBARE2 of the Access report rptOP2, field by field.</summary>
    Friend Shared Function BarcodeText(k_d As OpuriTiparire) As String
        Dim k_unit As String = If(k_d.DenUnitate.Length > 30, k_d.DenUnitate.Substring(0, 30), k_d.DenUnitate)
        Dim k_first As String = "#" & k_d.NrOP.ToString(CultureInfo.InvariantCulture) & "#," & AmountText(k_d.Valoare) & ",#" &
            CommaLetters(k_unit).Replace(",", String.Empty).Replace(vbCr, String.Empty) & "#," & k_d.CFUnitate & ",#" & NoComma(k_d.Adresa) & "#,#" &
            k_d.ContUnitate & "#,#" & k_d.PBic.Trim() & "#,#" & CommaLetters(k_d.DenPartener).Replace(",", String.Empty).Replace(vbCr, String.Empty) & "#," &
            k_d.CFPartener & ",#" & k_d.ContBeneficiar & "#,#" & k_d.BBic.Trim() & "#,,#"
        Dim k_second As String = CommaLetters(k_d.Explicatie).Replace(","c, "."c) & "#," & DateText(k_d.DataOP) & ",#" & k_d.CodAngajament & "#,#" &
            k_d.CodIndicator & "#,#" & k_d.CodProgram & "#,"
        Return k_first & k_second
    End Function

    ' ── Drawing ─────────────────────────────────────────────────────────────────

    Private Shared Function X(k_twips As Integer) As Single
        Return k_twips / TwipsPerPoint
    End Function

    Private Shared Function Y(k_pageHeight As Single, k_twips As Integer) As Single
        Return k_pageHeight - k_twips / TwipsPerPoint
    End Function

    Private Shared Sub DrawExemplar(k_cb As PdfContentByte, k_pageHeight As Single, k_top As Integer, k_values As Dictionary(Of String, String), k_symbol As String, k_fonts As PdfFonts, k_shapes As Boolean)
        For Each k_item As OpPdfLayout.Item In OpPdfLayout.Items
            Dim k_left As Integer = MarginLeft + k_item.Left
            Dim k_itemTop As Integer = k_top + k_item.Top
            Select Case k_item.Kind
                Case OpPdfLayout.ItemKind.Rect
                    If Not k_shapes Then Continue For
                    k_cb.SetLineWidth(1.0F)
                    k_cb.SetColorStroke(BaseColor.BLACK)
                    k_cb.Rectangle(X(k_left), Y(k_pageHeight, k_itemTop + k_item.Height), X(k_item.Width), X(k_item.Height))
                    k_cb.Stroke()
                Case OpPdfLayout.ItemKind.Line
                    If Not k_shapes Then Continue For
                    k_cb.SetLineWidth(1.0F)
                    k_cb.SetColorStroke(BaseColor.BLACK)
                    k_cb.MoveTo(X(k_left), Y(k_pageHeight, k_itemTop))
                    k_cb.LineTo(X(k_left + k_item.Width), Y(k_pageHeight, k_itemTop))
                    k_cb.Stroke()
                Case OpPdfLayout.ItemKind.Circle
                    If Not k_shapes Then Continue For
                    k_cb.SetLineWidth(1.0F)
                    k_cb.SetColorStroke(BaseColor.BLACK)
                    k_cb.Circle(X(k_left + k_item.Width \ 2), Y(k_pageHeight, k_itemTop + k_item.Height \ 2), X(k_item.Height) / 2.0F)
                    k_cb.Stroke()
                Case OpPdfLayout.ItemKind.Label
                    If k_shapes Then Continue For
                    DrawText(k_cb, k_pageHeight, k_left, k_itemTop, k_item, k_item.Text, LabelInsetTop, 0, k_fonts)
                Case OpPdfLayout.ItemKind.Field
                    If k_shapes Then
                        k_cb.SetLineWidth(1.0F)
                        k_cb.SetColorStroke(BaseColor.BLACK)
                        k_cb.Rectangle(X(k_left), Y(k_pageHeight, k_itemTop + k_item.Height), X(k_item.Width), X(k_item.Height))
                        k_cb.Stroke()
                        Continue For
                    End If
                    Dim k_text As String = String.Empty
                    If k_item.Text.Length > 0 Then k_values.TryGetValue(k_item.Text, k_text)
                    If k_text IsNot Nothing AndAlso k_text.Length > 0 Then
                        DrawText(k_cb, k_pageHeight, k_left, k_itemTop, k_item, k_text, FieldInsetTop, FieldInsetLeft, k_fonts)
                    End If
                Case OpPdfLayout.ItemKind.Barcode
                    If k_shapes Then Continue For
                    DrawSymbol(k_cb, k_pageHeight, k_left, k_itemTop, k_item, k_symbol)
            End Select
        Next
    End Sub

    Private Shared Sub DrawSeparator(k_cb As PdfContentByte, k_pageHeight As Single, k_top As Integer)
        k_cb.SetLineWidth(1.0F)
        k_cb.SetColorStroke(BaseColor.BLACK)
        k_cb.SetLineDash(5.0F, 4.0F)
        k_cb.MoveTo(X(MarginLeft + OpPdfLayout.SeparatorLineLeft), Y(k_pageHeight, k_top))
        k_cb.LineTo(X(MarginLeft + OpPdfLayout.SeparatorLineLeft + OpPdfLayout.SeparatorLineWidth), Y(k_pageHeight, k_top))
        k_cb.Stroke()
        k_cb.SetLineDash(0.0F)
    End Sub

    Private Shared Sub DrawText(k_cb As PdfContentByte, k_pageHeight As Single, k_left As Integer, k_top As Integer, k_item As OpPdfLayout.Item, k_text As String,
                                k_insetTop As Integer, k_insetLeft As Integer, k_fonts As PdfFonts)
        Dim k_font As Font = k_fonts.Pick(k_item.Size, k_item.Bold)
        Dim k_phrase As New Phrase()
        Dim k_lines As String() = k_fonts.Fit(k_text).Split(vbLf(0))
        For k_i As Integer = 0 To k_lines.Length - 1
            If k_i > 0 Then k_phrase.Add(Chunk.NEWLINE)
            k_phrase.Add(New Chunk(k_lines(k_i), k_font))
        Next
        k_cb.SaveState()
        ' The text sits in the MIDDLE of its box (a label too, so a label and the field beside it share one baseline and no border cuts a text). A tall box of text that wraps
        ' (the explanation) keeps the text at the top, under its inset.
        Dim k_leading As Single = k_item.Size * 1.15F
        Dim k_topPts As Single = X(k_insetTop)
        If Not (k_item.Kind = OpPdfLayout.ItemKind.Field AndAlso k_item.Height > TallBox) Then
            Dim k_ascent As Single = k_font.BaseFont.GetFontDescriptor(BaseFont.ASCENT, k_item.Size)
            Dim k_descent As Single = -k_font.BaseFont.GetFontDescriptor(BaseFont.DESCENT, k_item.Size)
            Dim k_textHeight As Single = k_ascent + k_descent + (k_lines.Length - 1) * k_leading
            k_topPts = Math.Max(0.0F, (X(k_item.Height) - k_textHeight) / 2.0F)
        End If
        Dim k_column As New ColumnText(k_cb)
        k_column.SetSimpleColumn(k_phrase, X(k_left + k_insetLeft), Y(k_pageHeight, k_top + k_item.Height), X(k_left + k_item.Width - k_insetLeft), Y(k_pageHeight, k_top) - k_topPts, k_leading,
                                 AlignOf(k_item.Align))
        k_column.UseAscender = True
        k_column.Go()
        k_cb.RestoreState()
    End Sub

    Private Shared Function AlignOf(k_access As Integer) As Integer
        Select Case k_access
            Case 2
                Return Element.ALIGN_CENTER
            Case 3
                Return Element.ALIGN_RIGHT
            Case Else
                Return Element.ALIGN_LEFT
        End Select
    End Function

    ' The symbol: one text row per row of the glyph string, from the top-left of the box, no padding; every bar as tall as the row.
    Private Shared Sub DrawSymbol(k_cb As PdfContentByte, k_pageHeight As Single, k_left As Integer, k_top As Integer, k_item As OpPdfLayout.Item, k_symbol As String)
        Dim k_scale As Single = k_item.Size / CSng(Pdf417Shapes.UnitsPerEm)
        Dim k_rowHeight As Single = Pdf417Shapes.BarHeight * k_scale
        Dim k_rows As String() = k_symbol.Split({vbCrLf}, StringSplitOptions.RemoveEmptyEntries)
        k_cb.SetColorFill(BaseColor.BLACK)
        For k_row As Integer = 0 To k_rows.Length - 1
            Dim k_x As Single = X(k_left)
            Dim k_yTop As Single = Y(k_pageHeight, k_top) - k_row * k_rowHeight
            For Each k_char As Char In k_rows(k_row)
                Dim k_shape As Pdf417Shapes.Shape = Nothing
                If Not Pdf417Shapes.Glyphs.TryGetValue(k_char, k_shape) Then Throw New InvalidOperationException($"Glif necunoscut în simbolul PDF417: «{k_char}».")
                For k_b As Integer = 0 To k_shape.Bars.Length - 2 Step 2
                    k_cb.Rectangle(k_x + k_shape.Bars(k_b) * k_scale, k_yTop - k_rowHeight, (k_shape.Bars(k_b + 1) - k_shape.Bars(k_b)) * k_scale, k_rowHeight)
                Next
                k_x += k_shape.Advance * k_scale
            Next
        Next
        k_cb.Fill()
    End Sub

    ' ── The fonts ───────────────────────────────────────────────────────────────

    ''' <summary>Times New Roman from the Windows fonts folder, embedded (the model uses it); without it the standard Times, where the comma letters are written with their cedilla twins.</summary>
    Private NotInheritable Class PdfFonts

        Private ReadOnly _regular As BaseFont
        Private ReadOnly _bold As BaseFont
        Private ReadOnly _fold As Boolean
        Private ReadOnly _cache As New Dictionary(Of String, Font)(StringComparer.Ordinal)

        Friend Sub New()
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
            Dim k_dir As String = Environment.GetFolderPath(Environment.SpecialFolder.Fonts)
            Dim k_regularPath As String = Path.Combine(k_dir, "times.ttf")
            Dim k_boldPath As String = Path.Combine(k_dir, "timesbd.ttf")
            If File.Exists(k_regularPath) AndAlso File.Exists(k_boldPath) Then
                _regular = BaseFont.CreateFont(k_regularPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
                _bold = BaseFont.CreateFont(k_boldPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
            Else
                _regular = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1250, BaseFont.NOT_EMBEDDED)
                _bold = BaseFont.CreateFont(BaseFont.TIMES_BOLD, BaseFont.CP1250, BaseFont.NOT_EMBEDDED)
                _fold = True
            End If
        End Sub

        Friend Function Pick(k_size As Integer, k_bold As Boolean) As Font
            Dim k_key As String = k_size.ToString(CultureInfo.InvariantCulture) & If(k_bold, "b", "r")
            Dim k_font As Font = Nothing
            If Not _cache.TryGetValue(k_key, k_font) Then
                k_font = New Font(If(k_bold, _bold, _regular), k_size)
                _cache(k_key) = k_font
            End If
            Return k_font
        End Function

        Friend Function Fit(k_text As String) As String
            If Not _fold Then Return k_text
            Return k_text.Replace(ChrW(&H219), ChrW(&H15F)).Replace(ChrW(&H21B), ChrW(&H163)).Replace(ChrW(&H218), ChrW(&H15E)).Replace(ChrW(&H21A), ChrW(&H162))
        End Function

    End Class

End Class
