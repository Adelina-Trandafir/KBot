Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' SUBSOLUL arborelui — sora benzii de antet (partiala .Header), plus singura piesă fără
''' corespondent sus: BUTONUL DE STRÂNGERE.
'''
''' Strângerea aduce arborele la <see cref="_minimumCollapsedWidth"/> (implicit 100px) exact ca
''' <c>KBotNavList</c>: lățimea desfășurată se ține minte la fiecare redimensionare făcută de
''' altcineva decât noi, ca butonul să aibă unde se întoarce. Din același motiv ca acolo,
''' <c>Collapsed</c> NU se serializează — e stare de rulare, nu valoare de designer.
'''
''' <para><b>Ce vede operatorul cât e strâns.</b> Cu <see cref="CollapsedFlyout"/> (implicit True),
''' hover-ul pe un nod scoate spre dreapta <see cref="TreeNodeFlyout"/>: rândul ÎNTREG, cu iconița
''' la același X și textul îmbogățit desfășurându-se, FĂRĂ ca arborele să se lățească. Fără el, un
''' arbore strâns la 100px e o coloană de text tăiat.</para>
''' </summary>
Partial Public Class AdvancedTreeControl

    ' ══════════════ FOOTER — STARE ══════════════
    Private _collapsed As Boolean = False
    Private _expandedWidth As Integer = 0            ' lățimea la care se întoarce desfășurarea
    Private _applyingCollapseExtent As Boolean = False
    Private _footerButtonHover As Boolean = False

    ' Which icon's button the caption belongs to (BAND RULE, 07.11.2026: the label is part of the
    ' button -- same hover plate, same click). Set while painting, read by the hit tests.
    Private Enum CaptionOwner
        None
        FooterLeft
        FooterRight
        HeaderSearch
        HeaderRight
    End Enum
    Private _footerCaptionRect As Rectangle = Rectangle.Empty
    Private _footerCaptionOwner As CaptionOwner = CaptionOwner.None

    ' Nodul plutitor al arborelui strâns. Aceleași piese ca la KBotNavList: un cronometru de
    ' așteptare (cât stă cursorul înainte să iasă) și unul de animație (desfășurarea spre dreapta).
    Private Const FlyoutTickMs As Integer = 15
    Private _flyoutEnabled As Boolean = True
    Private _flyoutSelectedNode As Boolean = False    ' nodul selectat NU iese, implicit
    Private _flyoutDelay As Integer = 250
    Private _flyoutSlide As Integer = 120
    Private _flyout As TreeNodeFlyout
    Private _flyoutDelayTimer As Timer
    Private _flyoutAnimTimer As Timer
    Private _flyoutItem As TreeItem = Nothing        ' nodul pentru care iese
    Private _flyoutProgress As Double = 0.0          ' 0 = doar rândul strâns, 1 = rândul întreg
    Private _flyoutFullWidth As Integer = 0          ' măsurat O DATĂ, la fixarea țintei
    Private _flyoutParts As List(Of RichTextPart) = Nothing
    Private _flyoutBaseFont As Font = Nothing        ' fontul derivat (bold/italic de nod), al nostru

    ''' <summary>Evenimentul de strângere/desfășurare — gazda își poate ajusta layout-ul.</summary>
    Public Event CollapsedChanged(collapsed As Boolean)

    ''' <summary>Înălțimea ocupată jos de banda de subsol (0 dacă e ascunsă).</summary>
    Friend ReadOnly Property FooterOffset As Integer
        Get
            Return If(_footerVisible, _footerHeight, 0)
        End Get
    End Property

    ' ══════════════════════════════════════════════════════════════════
    ' FOOTER — DRAWING
    ' ══════════════════════════════════════════════════════════════════
    Friend Sub DrawFooter(g As Graphics)
        Dim bandRect As New Rectangle(0, Math.Max(0, Me.Height - _footerHeight),
                                      Math.Max(1, Me.Width), Math.Max(1, _footerHeight))

        ' Fundal — plin sau în degrade din FooterBackColor spre FooterGradientEndColor.
        If _footerBackStyle = En_HeaderBackStyle.Solid Then
            Using bg As New SolidBrush(FooterBackColor)
                g.FillRectangle(bg, bandRect)
            End Using
        Else
            Dim directie As LinearGradientMode =
                If(_footerBackStyle = En_HeaderBackStyle.GradientHorizontal,
                   LinearGradientMode.Horizontal, LinearGradientMode.Vertical)
            Using bg As New LinearGradientBrush(bandRect, FooterBackColor,
                                                FooterGradientEndColor, directie)
                g.FillRectangle(bg, bandRect)
            End Using
        End If

        ' Separator sus — perechea liniei de sub antet, cu aceleași două reglaje (felia 0038).
        Dim latimeSep As Integer = SY(FooterSeparatorWidth)
        If latimeSep > 0 Then
            Using sep As New Pen(FooterSeparatorColor, latimeSep)
                g.DrawLine(sep, 0, bandRect.Top, Me.Width, bandRect.Top)
            End Using
        End If

        ' ── Butonul de strângere (stânga sau dreapta) ────────────────────
        ' Dreptunghiul vine din ACEEAȘI funcție pe care o folosește hit-testul — desenul nu-l
        ' „publică" într-un câmp, fiindcă atunci apăsarea ar depinde de o repictare anterioară.
        Dim butonRect As Rectangle = ComputeFooterButtonRect(bandRect)
        If Not butonRect.IsEmpty Then DrawCollapseButton(g, butonRect)

        Dim x As Integer = PaddingTreeStartPx
        Dim rx As Integer = Me.Width - PaddingTreeEndPx

        If Not butonRect.IsEmpty Then
            If _footerCollapseButtonPosition = En_FooterButtonPosition.Left Then
                x = butonRect.Right + PaddingIconGapPx
            Else
                rx = butonRect.Left - PaddingIconGapPx
            End If
        End If

        ' ── End icons ─────────────────────────────────────────────────
        ' Symmetric rule: the collapse button takes the side it sits on and the icon there is
        ' ignored (see ShowFooterLeftIcon / ShowFooterRightIcon). The rectangles come from the same
        ' pure functions the hit test uses. They are computed FIRST (drawing comes after), because a
        ' button's hover plate also covers its caption, and the caption sits in the space left
        ' between the icons.
        Dim leftR As Rectangle = Rectangle.Empty
        Dim rightR As Rectangle = Rectangle.Empty
        If ShowFooterLeftIcon() Then
            leftR = ComputeFooterLeftIconRect(bandRect)
            x = leftR.Right + PaddingIconGapPx
        End If
        If ShowFooterRightIcon() Then
            rightR = ComputeFooterRightIconRect(bandRect)
            rx = rightR.Left - PaddingIconGapPx
        End If

        ' ── Caption (rich text, in the remaining space) ───────────────
        ' The caption is PART of its icon's button (BAND RULE, 07.11.2026): same hover, same click.
        ' Its rectangle is kept here for the hit test; empty = not shown.
        _footerCaptionRect = Rectangle.Empty
        _footerCaptionOwner = CaptionOwner.None
        Dim availW As Integer = Math.Max(0, rx - x)
        Dim parts As List(Of RichTextPart) = Nothing
        Dim fmt As StringFormat = StringFormat.GenericTypographic
        Dim cx As Single = 0
        Dim cy As Single = 0
        Dim latimeTotala As Single = 0
        If FooterCaptionShown() AndAlso availW > 0 Then
            fmt.FormatFlags = fmt.FormatFlags Or StringFormatFlags.MeasureTrailingSpaces
            parts = ParseRichText(_footerCaption, Me.FooterCaptionFont, Me.FooterCaptionForeColor)

            Dim inaltimeMax As Single = 0
            For Each part In parts
                Dim sz As SizeF = g.MeasureString(part.Text, part.Font, PointF.Empty, fmt)
                latimeTotala += sz.Width
                inaltimeMax = Math.Max(inaltimeMax, sz.Height)
            Next

            cx = AlignStartX(_footerTextAlign, x, availW, latimeTotala)
            ' Whole pixel -- see the note at the header caption (DrawHeader).
            cy = CSng(bandRect.Top + Math.Floor(AlignStartY(_footerTextAlign, _footerHeight, inaltimeMax)))

            _footerCaptionRect = New Rectangle(CInt(Math.Floor(cx)), CInt(cy),
                                               CInt(Math.Ceiling(Math.Min(latimeTotala, CSng(availW)))),
                                               CInt(Math.Ceiling(inaltimeMax)))
            ' With two icons the caption belongs to the one it is aligned toward; else to the only one.
            _footerCaptionOwner = If(Not leftR.IsEmpty AndAlso
                                     (rightR.IsEmpty OrElse IsLeftAligned(_footerTextAlign)),
                                     CaptionOwner.FooterLeft, CaptionOwner.FooterRight)
        End If

        ' ── Hover plates + icons (the plate sits UNDER the picture and the text) ───
        If Not leftR.IsEmpty Then
            If _footerLeftIconHover Then DrawButtonHover(g, FooterLeftButtonRect, FooterLeftIconHoverColor)
            g.DrawImage(_footerLeftIcon, leftR)
        End If
        If Not rightR.IsEmpty Then
            If _footerRightIconHover Then DrawButtonHover(g, FooterRightButtonRect, FooterRightIconHoverColor)
            g.DrawImage(_footerRightIcon, rightR)
        End If

        If _footerCaptionStandalone AndAlso Not String.IsNullOrEmpty(_footerCaption) AndAlso availW > 0 Then
            DrawStandaloneFooterCaption(g, New Rectangle(x, bandRect.Top, availW, bandRect.Height))
        End If
        ' Slice 0093-08: the plain left text. It takes what the icons and the caption leave: up to the caption (right-aligned or centred)
        ' or up to the right icon. A left-aligned or standalone caption already owns the left side, so then it is not drawn.
        If Not String.IsNullOrEmpty(_footerLeftText) Then
            Dim leftLimit As Integer = rx
            If Not _footerCaptionRect.IsEmpty Then leftLimit = Math.Min(leftLimit, _footerCaptionRect.Left - PaddingIconGapPx)
            If _footerCaptionStandalone AndAlso Not String.IsNullOrEmpty(_footerCaption) Then leftLimit = x
            If leftLimit - x > 0 Then DrawFooterLeftText(g, New Rectangle(x, bandRect.Top, leftLimit - x, bandRect.Height))
        End If
        If parts Is Nothing Then Return

        Dim oldClip As Region = g.Clip.Clone()
        g.SetClip(New Rectangle(x, bandRect.Top, availW, _footerHeight))

        ' The caption's own plate (empty = none): drawn ONCE, under all the text. Through the
        ' PROPERTY, not the field: on a dark scheme the property answers Empty. The band rule says
        ' the caption text is transparent, so a designer never sets this.
        Dim captionBackPlate As Color = FooterCaptionBackColor
        If captionBackPlate <> Color.Empty Then
            Using b As New SolidBrush(captionBackPlate)
                g.FillRectangle(b, cx, bandRect.Top, Math.Min(latimeTotala, availW), _footerHeight)
            End Using
        End If

        For Each part In parts
            Dim sz As SizeF = g.MeasureString(part.Text, part.Font, PointF.Empty, fmt)
            If cx + sz.Width > x + availW Then Exit For
            If part.HasBackColor Then
                Using b As New SolidBrush(part.BackColor)
                    g.FillRectangle(b, cx, bandRect.Top, sz.Width, _footerHeight)
                End Using
            End If
            Using b As New SolidBrush(part.ForeColor)
                g.DrawString(part.Text, part.Font, b, cx, cy, fmt)
            End Using
            cx += sz.Width
        Next
        g.Clip = oldClip
    End Sub

    ''' <summary>Slice 0093-08: <see cref="FooterLeftText"/>, one line, left-aligned, centred vertically, cut with «...» when it does not fit.</summary>
    Private Sub DrawFooterLeftText(g As Graphics, bounds As Rectangle)
        Dim flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or
                                       TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or TextFormatFlags.PreserveGraphicsClipping
        TextRenderer.DrawText(g, _footerLeftText, FooterCaptionFont, bounds, FooterCaptionForeColor, flags)
    End Sub

    Private Sub DrawStandaloneFooterCaption(g As Graphics, bounds As Rectangle)
        Dim flags As TextFormatFlags = TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or
                                       TextFormatFlags.NoPrefix Or TextFormatFlags.PreserveGraphicsClipping
        If IsRightAligned(_footerTextAlign) Then
            flags = flags Or TextFormatFlags.Right
        ElseIf Not IsLeftAligned(_footerTextAlign) Then
            flags = flags Or TextFormatFlags.HorizontalCenter
        End If
        Select Case _footerTextAlign
            Case ContentAlignment.MiddleLeft, ContentAlignment.MiddleCenter, ContentAlignment.MiddleRight
                flags = flags Or TextFormatFlags.VerticalCenter
            Case ContentAlignment.BottomLeft, ContentAlignment.BottomCenter, ContentAlignment.BottomRight
                flags = flags Or TextFormatFlags.Bottom
        End Select
        TextRenderer.DrawText(g, _footerCaption, FooterCaptionFont, bounds, FooterCaptionForeColor, flags)
    End Sub

    ''' <summary>
    ''' Butonul: pictograma stării curente dacă operatorul a pus una, altfel unghiul desenat
    ''' («‹» strâns → «se desface spre dreapta», «›» desfășurat → «se strânge»).
    ''' </summary>
    Private Sub DrawCollapseButton(g As Graphics, r As Rectangle)
        ' Plaja de survolare: aceeași funcție ca la celelalte butoane (vezi .ButtonHover), ca ele
        ' să se aprindă identic. Era scrisă aici în cod — acum e o proprietate de designer.
        If _footerButtonHover Then
            DrawButtonHover(g, r, FooterCollapseButtonHoverColor)
        End If

        Dim img As Image = If(_collapsed, _footerCollapseCollapsedImage, _footerCollapseExpandedImage)
        If img IsNot Nothing Then
            g.DrawImage(img, r)
            Return
        End If

        Dim oldSmooth As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        ' Grosimea unghiului urmează scara, ca și pătratul în care e desenat.
        Using pen As New Pen(FooterForeColor, CheckMarkPenWidthPx)
            pen.StartCap = LineCap.Round
            pen.EndCap = LineCap.Round
            pen.LineJoin = LineJoin.Round
            Dim mx As Single = r.Left + r.Width / 2.0F
            Dim my As Single = r.Top + r.Height / 2.0F
            Dim dx As Single = r.Width / 4.0F
            Dim dy As Single = r.Height / 4.0F
            If _collapsed Then
                g.DrawLines(pen, {New PointF(mx - dx, my - dy), New PointF(mx + dx, my),
                                  New PointF(mx - dx, my + dy)})
            Else
                g.DrawLines(pen, {New PointF(mx + dx, my - dy), New PointF(mx - dx, my),
                                  New PointF(mx + dx, my + dy)})
            End If
        End Using
        g.SmoothingMode = oldSmooth
    End Sub

    ' Dreptunghiul butonului (gol dacă nu e cerut). Ținut ca funcție pură: îl folosesc și desenul,
    ' și hit-testul, și testele — o a doua formulă ar fi un buton care se desenează unde nu se apasă.
    Private Function ComputeFooterButtonRect(bandRect As Rectangle) As Rectangle
        If Not _footerCollapseButton Then Return Rectangle.Empty
        Dim side As Integer = Math.Min(_footerCollapseButtonSize, Math.Max(1, _footerHeight - FooterButtonAirPx))
        Dim top As Integer = bandRect.Top + (bandRect.Height - side) \ 2
        Dim left As Integer
        If _footerCollapseButtonPosition = En_FooterButtonPosition.Left Then
            left = PaddingTreeStartPx
        Else
            left = Math.Max(0, Me.Width - PaddingTreeEndPx - side)
        End If
        Return New Rectangle(left, top, side, side)
    End Function

    ''' <summary>
    ''' Butonul de strângere e cerut ȘI stă pe latura dată? Purtătorul regulii simetrice: latura
    ''' pe care stă butonul îi aparține, iar iconița de capăt de acolo nu se mai desenează.
    ''' </summary>
    Private Function ButonPeLatura(latura As En_FooterButtonPosition) As Boolean
        Return _footerCollapseButton AndAlso _footerCollapseButtonPosition = latura
    End Function

    ''' <summary>
    ''' Textul subsolului se vede? Textul e eticheta iconiței (slice 00EF-33: «Actualizare…» lângă
    ''' pictograma de reîmprospătare). Când au fost puse iconițe, dar niciuna nu se vede (butonul de
    ''' strângere le-a luat colțul) SAU gazda le-a scos (<c>FooterRightIcon = Nothing</c>, ca la
    ''' «Actualizează» din Extrase când descărcarea nu e permisă), textul se ascunde odată cu ele —
    ''' altfel rămâne un text fără buton.
    ''' </summary>
    Private Function FooterCaptionShown() As Boolean
        If _footerCaptionStandalone OrElse String.IsNullOrEmpty(_footerCaption) Then Return False
        Return ShowFooterLeftIcon() OrElse ShowFooterRightIcon()
    End Function

    ''' <summary>Iconița din stânga se vede? (există ȘI butonul nu i-a luat colțul)</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property ShowFooterLeftIcon As Boolean
        Get
            Return _footerLeftIcon IsNot Nothing AndAlso Not ButonPeLatura(En_FooterButtonPosition.Left)
        End Get
    End Property

    ''' <summary>Iconița din dreapta se vede? (există ȘI butonul nu i-a luat colțul)</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property ShowFooterRightIcon As Boolean
        Get
            Return _footerRightIcon IsNot Nothing AndAlso Not ButonPeLatura(En_FooterButtonPosition.Right)
        End Get
    End Property

    ' The area of the RIGHT footer button: its icon plus its caption (when the caption belongs to it).
    ' Hover and click use this, so the label is as clickable as the icon.
    Friend ReadOnly Property FooterRightButtonRect As Rectangle
        Get
            Dim r As Rectangle = FooterRightIconRect
            If r.IsEmpty OrElse _footerCaptionOwner <> CaptionOwner.FooterRight OrElse _footerCaptionRect.IsEmpty Then Return r
            Return Rectangle.Union(r, _footerCaptionRect)
        End Get
    End Property

    ' The area of the LEFT footer button: icon plus caption (when it belongs to it).
    Friend ReadOnly Property FooterLeftButtonRect As Rectangle
        Get
            Dim r As Rectangle = FooterLeftIconRect
            If r.IsEmpty OrElse _footerCaptionOwner <> CaptionOwner.FooterLeft OrElse _footerCaptionRect.IsEmpty Then Return r
            Return Rectangle.Union(r, _footerCaptionRect)
        End Get
    End Property

    Friend Shared Function IsLeftAligned(aliniere As ContentAlignment) As Boolean
        Return aliniere = ContentAlignment.TopLeft OrElse aliniere = ContentAlignment.MiddleLeft OrElse
               aliniere = ContentAlignment.BottomLeft
    End Function

    Friend Shared Function IsRightAligned(aliniere As ContentAlignment) As Boolean
        Return aliniere = ContentAlignment.TopRight OrElse aliniere = ContentAlignment.MiddleRight OrElse
               aliniere = ContentAlignment.BottomRight
    End Function

    ' Dreptunghiul iconiței din dreapta. Ca la buton: funcție pură, folosită și de desen și de
    ' hit-test — o a doua formulă ar fi o iconiță care se desenează unde nu se apasă.
    Private Function ComputeFooterRightIconRect(bandRect As Rectangle) As Rectangle
        If Not ShowFooterRightIcon() Then Return Rectangle.Empty
        Dim latime As Integer = _footerIconSize.Width
        Dim inaltime As Integer = _footerIconSize.Height
        Dim top As Integer = bandRect.Top + (bandRect.Height - inaltime) \ 2
        Return New Rectangle(Math.Max(0, Me.Width - PaddingTreeEndPx - latime), top, latime, inaltime)
    End Function

    ''' <summary>Slice 00EF-34: the whole footer band, in client coordinates (empty = no footer). A popup opens from it.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property FooterBandRect As Rectangle
        Get
            If Not _footerVisible Then Return Rectangle.Empty
            Return New Rectangle(0, Math.Max(0, Me.Height - _footerHeight), Math.Max(1, Me.Width), Math.Max(1, _footerHeight))
        End Get
    End Property

    ''' <summary>Dreptunghiul curent al iconiței din dreapta subsolului (gol = nu se vede).</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property FooterRightIconRect As Rectangle
        Get
            If Not _footerVisible Then Return Rectangle.Empty
            Return ComputeFooterRightIconRect(New Rectangle(0, Math.Max(0, Me.Height - _footerHeight),
                                                            Math.Max(1, Me.Width), Math.Max(1, _footerHeight)))
        End Get
    End Property

    ' Dreptunghiul iconiței din stânga. Perechea lui ComputeFooterRightIconRect: aceeași funcție
    ' pură pentru desen și hit-test. Când iconița se vede, butonul de strângere NU e pe stânga
    ' (vezi ShowFooterLeftIcon), deci începutul benzii îi aparține — de aici PaddingTreeStartPx.
    Private Function ComputeFooterLeftIconRect(bandRect As Rectangle) As Rectangle
        If Not ShowFooterLeftIcon() Then Return Rectangle.Empty
        Dim latime As Integer = _footerIconSize.Width
        Dim inaltime As Integer = _footerIconSize.Height
        Dim top As Integer = bandRect.Top + (bandRect.Height - inaltime) \ 2
        Return New Rectangle(PaddingTreeStartPx, top, latime, inaltime)
    End Function

    ''' <summary>Dreptunghiul curent al iconiței din stânga subsolului (gol = nu se vede).</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property FooterLeftIconRect As Rectangle
        Get
            If Not _footerVisible Then Return Rectangle.Empty
            Return ComputeFooterLeftIconRect(New Rectangle(0, Math.Max(0, Me.Height - _footerHeight),
                                                           Math.Max(1, Me.Width), Math.Max(1, _footerHeight)))
        End Get
    End Property

    ''' <summary>Dreptunghiul curent al butonului de strângere (gol = nu există). Pentru teste/gazdă.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property FooterCollapseButtonRect As Rectangle
        Get
            If Not _footerVisible Then Return Rectangle.Empty
            Return ComputeFooterButtonRect(New Rectangle(0, Math.Max(0, Me.Height - _footerHeight),
                                                         Math.Max(1, Me.Width), Math.Max(1, _footerHeight)))
        End Get
    End Property

    ' Alinierea textului — aceleași două funcții ca la antet, scoase în comun ca subsolul să nu
    ' aibă o a doua interpretare a lui ContentAlignment.
    Friend Shared Function AlignStartX(aliniere As ContentAlignment, stanga As Integer,
                                       disponibil As Integer, latime As Single) As Single
        Select Case aliniere
            Case ContentAlignment.TopCenter, ContentAlignment.MiddleCenter, ContentAlignment.BottomCenter
                Return stanga + Math.Max(0.0F, (disponibil - latime) / 2.0F)
            Case ContentAlignment.TopRight, ContentAlignment.MiddleRight, ContentAlignment.BottomRight
                Return stanga + Math.Max(0.0F, disponibil - latime)
            Case Else
                Return stanga
        End Select
    End Function

    Friend Shared Function AlignStartY(aliniere As ContentAlignment, inaltimeBanda As Integer,
                                       inaltime As Single) As Single
        Select Case aliniere
            Case ContentAlignment.TopLeft, ContentAlignment.TopCenter, ContentAlignment.TopRight
                Return 0.0F
            Case ContentAlignment.BottomLeft, ContentAlignment.BottomCenter, ContentAlignment.BottomRight
                Return Math.Max(0.0F, inaltimeBanda - inaltime)
            Case Else
                Return Math.Max(0.0F, (inaltimeBanda - inaltime) / 2.0F)
        End Select
    End Function

    ' ══════════════════════════════════════════════════════════════════
    ' FOOTER — MOUSE (chemate din partiala .Overrides)
    ' ══════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Click în banda de subsol. Întoarce True dacă subsolul a consumat evenimentul — arborele
    ''' nu mai caută niciun nod sub el.
    ''' </summary>
    Friend Function HandleFooterMouseDown(location As Point, e As MouseEventArgs) As Boolean
        If Not _footerVisible Then Return False
        If location.Y < Me.Height - _footerHeight Then Return False

        Dim butonRect As Rectangle = FooterCollapseButtonRect
        If Not butonRect.IsEmpty AndAlso butonRect.Contains(location) Then
            If Not KBotDesignTime.IsDesignTime(Me) Then ToggleCollapse()
            Return True
        End If

        ' The button = icon + its caption: a click on the label is a click on the icon.
        Dim iconRect As Rectangle = FooterRightButtonRect
        If Not iconRect.IsEmpty AndAlso iconRect.Contains(location) Then
            If Not KBotDesignTime.IsDesignTime(Me) Then RaiseEvent FooterRightIconClicked(e)
            Return True
        End If

        Dim leftRect As Rectangle = FooterLeftButtonRect
        If Not leftRect.IsEmpty AndAlso leftRect.Contains(location) Then
            If Not KBotDesignTime.IsDesignTime(Me) Then RaiseEvent FooterLeftIconClicked(e)
        End If
        Return True                       ' the band is the footer's, wherever it was pressed
    End Function

    ''' <summary>
    ''' Hover peste subsol și peste nodul plutitor. Întoarce True dacă cursorul e în bandă (deci
    ''' nu e peste niciun nod).
    ''' </summary>
    Friend Function HandleFooterMouseMove(location As Point) As Boolean
        Dim inFooter As Boolean = _footerVisible AndAlso location.Y >= Me.Height - _footerHeight
        Dim butonRect As Rectangle = If(inFooter, FooterCollapseButtonRect, Rectangle.Empty)
        Dim hover As Boolean = Not butonRect.IsEmpty AndAlso butonRect.Contains(location)

        ' Iconița din dreapta subsolului e și ea un buton (ridică FooterRightIconClicked), deci
        ' se aprinde la fel — vezi .ButtonHover.
        Dim iconRect As Rectangle = If(inFooter, FooterRightButtonRect, Rectangle.Empty)
        Dim hoverIcon As Boolean = Not iconRect.IsEmpty AndAlso iconRect.Contains(location)

        ' Iconița din stânga e la fel un buton (ridică FooterLeftIconClicked) — se aprinde identic.
        Dim leftRect As Rectangle = If(inFooter, FooterLeftButtonRect, Rectangle.Empty)
        Dim hoverLeft As Boolean = Not leftRect.IsEmpty AndAlso leftRect.Contains(location)

        If hover <> _footerButtonHover OrElse hoverIcon <> _footerRightIconHover OrElse
           hoverLeft <> _footerLeftIconHover Then
            _footerButtonHover = hover
            _footerRightIconHover = hoverIcon
            _footerLeftIconHover = hoverLeft
            RefreshButtonTip()    ' aceeași schimbare de stare hrănește și eticheta butonului
            Me.Invalidate()
        End If
        ' Cursorul în bandă = niciun nod survolat, deci nicio etichetă plutitoare.
        UpdateCollapsedFlyout(If(inFooter, Nothing, CollapsedFlyoutTargetAt(location)))
        Return inFooter
    End Function

    Friend Sub HandleFooterMouseLeave()
        If _footerButtonHover OrElse _footerRightIconHover OrElse _footerLeftIconHover Then
            _footerButtonHover = False
            _footerRightIconHover = False
            _footerLeftIconHover = False
            HideButtonTip()
            Me.Invalidate()
        End If
        CancelCollapsedFlyout()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    ' STRÂNGERE
    ' ══════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Comută starea de strângere. Spre deosebire de setterul <see cref="Collapsed"/>, NU aruncă
    ''' dacă butonul lipsește: nu e o cerere de la cod, ci apăsarea unui buton care oricum nu se
    ''' desenează fără <see cref="FooterCollapseButton"/>.
    ''' </summary>
    Public Sub ToggleCollapse()
        Try
            If Not _footerCollapseButton Then Return
            ApplyCollapsedState(Not _collapsed)
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.ToggleCollapse", ex)
        End Try
    End Sub

    Private Sub ApplyCollapsedState(value As Boolean)
        If value = _collapsed Then Return
        ' Lățimea desfășurată se reține ÎNAINTE de strângere: după, Width e deja cea strânsă.
        If value AndAlso Me.Width > 0 Then _expandedWidth = Me.Width
        _collapsed = value
        If Not _collapsed Then CancelCollapsedFlyout()   ' desfășurat, eticheta n-are rost
        ApplyCollapseExtent()
        RefreshScrollVisibility()
        Me.Invalidate()
        RaiseEvent CollapsedChanged(_collapsed)
    End Sub

    ''' <summary>
    ''' True când NU noi hotărâm lățimea, ci layout-ul gazdei: orice <c>Dock</c> și orice ancorare
    ''' pe amândouă laturile. Într-un asemenea host, o scriere de <c>Width</c> ține exact până la
    ''' următoarea trecere de layout, care o dă înapoi — adică fix ce s-a văzut în <c>MainForm</c>
    ''' (arbore <c>Dock=Fill</c> în <c>split.Panel1</c>): se strângea și se desfăcea instantaneu.
    ''' Acolo strângerea NU se face scriind <c>Width</c>, ci mutând splitter-ul gazdei — de aceea
    ''' există <see cref="CollapsedChanged"/> și <see cref="ExpandedWidth"/>.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property HostOwnsWidth As Boolean
        Get
            If Me.Dock <> DockStyle.None Then Return True
            Return (Me.Anchor And AnchorStyles.Left) = AnchorStyles.Left AndAlso
                   (Me.Anchor And AnchorStyles.Right) = AnchorStyles.Right
        End Get
    End Property

    ''' <summary>
    ''' Ultima lățime avută DESFĂȘURAT — lățimea la care trebuie readus arborele. O citește gazda
    ''' care-i ține lățimea (vezi <see cref="HostOwnsWidth"/>) ca să știe unde să pună splitter-ul.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property ExpandedWidth As Integer
        Get
            Return _expandedWidth
        End Get
    End Property

    ''' <summary>
    ''' Aplică lățimea stării curente. Steagul oprește <c>OnResize</c> să confunde lățimea strânsă
    ''' cu «lățimea desfășurată».
    '''
    ''' NU se bate cu layout-ul gazdei: dacă lățimea nu e a noastră (<see cref="HostOwnsWidth"/>),
    ''' nu scriem nimic — starea se schimbă, <see cref="CollapsedChanged"/> se ridică, iar gazda
    ''' își mută splitter-ul. Un <c>Width</c> scris acolo n-ar fi decât o pâlpâire.
    ''' </summary>
    Private Sub ApplyCollapseExtent()
        If HostOwnsWidth Then Return
        Dim target As Integer = If(_collapsed, _minimumCollapsedWidth, _expandedWidth)
        If target <= 0 OrElse target = Me.Width Then Return
        _applyingCollapseExtent = True
        Try
            Me.Width = target
        Finally
            _applyingCollapseExtent = False
        End Try
    End Sub

    ''' <summary>
    ''' Chemată din <c>OnResize</c>: lățimea la care se întoarce butonul = ultima lățime avută
    ''' DESFĂȘURAT. Redimensionările făcute de noi (<c>_applyingCollapseExtent</c>) nu contează —
    ''' altfel prima strângere ar deveni noua «lățime desfășurată» și arborele n-ar mai reveni.
    ''' </summary>
    Friend Sub RememberExpandedWidth()
        If _applyingCollapseExtent OrElse _collapsed Then Return
        If Me.Width > 0 Then _expandedWidth = Me.Width
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    ' NODUL PLUTITOR (arbore strâns)
    ' ══════════════════════════════════════════════════════════════════
    ' Ca la KBotNavList: geometria stă în funcții pure, folosite și la afișare și de teste.
    ' Fereastra (TreeNodeFlyout) e doar randare — decizia «pentru cine, cât de desfășurat, unde»
    ' se ia AICI și rămâne calculabilă fără ecran.

    ''' <summary>
    ''' X-ul de la care începe TEXTUL unui nod — aceeași formulă ca în <c>DrawContent</c>. Nodul
    ''' plutitor trebuie să-l folosească pe ACELAȘI, altfel textul ar sări la stânga/dreapta în
    ''' clipa în care iese fereastra și iluzia de «rând care se desface» s-ar rupe.
    ''' </summary>
    Friend Function NodeTextStartX(it As TreeItem) As Integer
        Dim gridLeft As Integer = (it.Level * m_Indent) + PaddingTreeStartPx
        Dim xBase As Integer = If(it.Level = 0 AndAlso Not _RootExpander,
                                  gridLeft, gridLeft + m_Indent + PaddingExpanderGapPx)
        If NodeHasCheckControl(it) Then xBase += _checkBoxSize + PaddingCheckBoxGapPx
        If it.LeftIconClosed IsNot Nothing AndAlso _hasNodeIcons Then
            Return xBase + _leftIconSize.Width + PaddingIconGapPx
        End If
        Return xBase
    End Function

    ''' <summary>Dreptunghiul iconiței din stânga, relativ la rând (gol = nicio iconiță).</summary>
    Friend Function NodeIconRect(it As TreeItem) As Rectangle
        If Not _hasNodeIcons Then Return Rectangle.Empty
        Dim icon As Image = If(it.Expanded, it.LeftIconOpen, it.LeftIconClosed)
        If icon Is Nothing Then icon = If(it.LeftIconClosed, it.LeftIconOpen)
        If icon Is Nothing Then Return Rectangle.Empty
        Dim gridLeft As Integer = (it.Level * m_Indent) + PaddingTreeStartPx
        Dim xBase As Integer = If(it.Level = 0 AndAlso Not _RootExpander,
                                  gridLeft, gridLeft + m_Indent + PaddingExpanderGapPx)
        If NodeHasCheckControl(it) Then xBase += _checkBoxSize + PaddingCheckBoxGapPx
        Return New Rectangle(xBase, (_itemHeight - _leftIconSize.Height) \ 2,
                             _leftIconSize.Width, _leftIconSize.Height)
    End Function

    ''' <summary>
    ''' Pentru ce nod ar trebui să iasă eticheta la un punct dat (Nothing = niciunul). Cere: arbore
    ''' STRÂNS, etichetă activată, nu design time, un nod sub cursor — și ca acel nod să aibă voie
    ''' (vezi <see cref="FlyoutSelectedNode"/>: nodul selectat e sărit, implicit).
    ''' </summary>
    Friend Function CollapsedFlyoutTargetAt(location As Point) As TreeItem
        If Not _flyoutEnabled Then Return Nothing
        If Not _collapsed Then Return Nothing
        If KBotDesignTime.IsDesignTime(Me) Then Return Nothing
        Dim it As TreeItem = HitTestItem(location)
        If FlyoutSuppressedFor(it) Then Return Nothing
        Return it
    End Function

    ''' <summary>
    ''' Nodul ăsta e scutit de etichetă? Doar cel SELECTAT, și doar cât
    ''' <see cref="FlyoutSelectedNode"/> e False. E o suprimare pe UN rând, nu o stingere a
    ''' etichetei: vecinii lui ies în continuare.
    ''' </summary>
    Friend Function FlyoutSuppressedFor(it As TreeItem) As Boolean
        If it Is Nothing Then Return False
        Return Not _flyoutSelectedNode AndAlso it Is pSelectedItem
    End Function

    ''' <summary>
    ''' Retrage eticheta dacă nodul pentru care ieșise tocmai a devenit scutit — cazul obișnuit e
    ''' «am survolat un rând, a ieșit eticheta, am dat clic pe el»: din clipa în care e selectat,
    ''' eticheta n-are ce mai arăta. Chemată din <c>OnMouseDown</c> și din setterul proprietății.
    ''' </summary>
    Friend Sub EnsureCollapsedFlyoutStillAllowed()
        If _flyoutItem Is Nothing Then Return
        If FlyoutSuppressedFor(_flyoutItem) Then CancelCollapsedFlyout()
    End Sub

    ''' <summary>
    ''' Lățimea COMPLETĂ a etichetei: textul măsurat de la <see cref="NodeTextStartX"/> + aer la
    ''' dreapta. Măsurată O SINGURĂ DATĂ, la fixarea țintei — nu la fiecare cadru.
    ''' </summary>
    Private Function ComputeFlyoutFullWidth(it As TreeItem) As Integer
        Dim total As Single = 0
        If _flyoutParts IsNot Nothing Then
            If Me.IsHandleCreated Then
                ' Aceeași măsurătoare ca desenul (GDI+), deci lățimea e exactă.
                Using g As Graphics = Me.CreateGraphics()
                    Dim fmt As StringFormat = StringFormat.GenericTypographic
                    fmt.FormatFlags = fmt.FormatFlags Or StringFormatFlags.MeasureTrailingSpaces
                    For Each part In _flyoutParts
                        total += g.MeasureString(part.Text, part.Font, PointF.Empty, fmt).Width
                    Next
                End Using
            Else
                ' Fără fereastră (bancul de probă, headless) CreateGraphics ar forța un handle
                ' doar ca să măsoare. TextRenderer nu cere niciunul, iar diferența GDI↔GDI+ e de
                ' câțiva px ÎN PLUS — adică joc, nu text tăiat.
                For Each part In _flyoutParts
                    total += TextRenderer.MeasureText(part.Text, part.Font).Width
                Next
            End If
        End If
        Return NodeTextStartX(it) + CInt(Math.Ceiling(total)) + PaddingTreeEndPx
    End Function

    ''' <summary>
    ''' Dreptunghiul etichetei în coordonatele CLIENT ale arborelui, la un progres dat (0..1).
    ''' Pleacă EXACT din rândul strâns și crește doar spre dreapta.
    ''' </summary>
    Friend Function FlyoutClientBounds(it As TreeItem, progress As Double) As Rectangle
        If it Is Nothing Then Return Rectangle.Empty
        Dim y As Integer = GetItemY(it)
        If y < 0 Then Return Rectangle.Empty
        Dim t As Double = Math.Max(0.0, Math.Min(1.0, progress))
        Dim w As Integer = Me.Width + CInt(Math.Round((_flyoutFullWidth - Me.Width) * t))
        Return New Rectangle(0, y, Math.Max(Me.Width, w), _itemHeight)
    End Function

    ' Cursorul s-a mutat pe alt nod (sau pe niciunul): reprogramează. Același nod = nu se atinge
    ' nimic, altfel fiecare pixel de mișcare ar reporni temporizarea.
    Private Sub UpdateCollapsedFlyout(target As TreeItem)
        If target Is _flyoutItem Then Return
        CancelCollapsedFlyout()
        If target Is Nothing Then Return

        _flyoutItem = target
        PrepareFlyoutContent(target)
        If _flyoutDelay <= 0 Then
            BeginFlyoutSlide()
            Return
        End If
        EnsureFlyoutTimers()
        _flyoutDelayTimer.Interval = _flyoutDelay
        _flyoutDelayTimer.Start()
    End Sub

    ' Textul îmbogățit + lățimea completă, calculate O DATĂ per nod survolat. Fonturile ies din
    ' ParseRichText ALOCATE, deci sunt ale noastre: le eliberează CancelCollapsedFlyout.
    Private Sub PrepareFlyoutContent(it As TreeItem)
        Dim baseColor As Color = If(it.NodeForeColor <> Color.Empty, it.NodeForeColor,
                                    If(Me.ForeColor <> Color.Empty, Me.ForeColor, Color.Black))
        Dim style As FontStyle = Me.Font.Style
        If it.Bold Then style = style Or FontStyle.Bold
        If it.Italic Then style = style Or FontStyle.Italic
        Dim baseFont As Font = Me.Font
        If style <> Me.Font.Style Then
            _flyoutBaseFont = New Font(Me.Font, style)
            baseFont = _flyoutBaseFont
        End If

        ' Eticheta e exact atât de lată cât îi trebuie, deci n-are zonă dreaptă rezervată:
        ' separatorul «~~~» al rândului devine simplu spațiu.
        Dim caption As String = If(it.Caption, String.Empty).Replace("~~~", "    ")
        _flyoutParts = ParseRichText(caption, baseFont, baseColor)
        _flyoutFullWidth = ComputeFlyoutFullWidth(it)
    End Sub

    ''' <summary>Ascunde eticheta și uită nodul pentru care ieșise. Sigur de chemat oricând.</summary>
    Friend Sub CancelCollapsedFlyout()
        _flyoutDelayTimer?.Stop()
        _flyoutAnimTimer?.Stop()
        _flyoutItem = Nothing
        _flyoutProgress = 0.0
        _flyoutFullWidth = 0
        If _flyoutParts IsNot Nothing Then
            For Each part In _flyoutParts
                part.Font?.Dispose()
            Next
            _flyoutParts = Nothing
        End If
        _flyoutBaseFont?.Dispose()
        _flyoutBaseFont = Nothing
        If _flyout IsNot Nothing AndAlso Not _flyout.IsDisposed AndAlso _flyout.Visible Then _flyout.Hide()
    End Sub

    ' Pornește desfășurarea. Starea (nodul + progresul) avansează INDEPENDENT de existența unei
    ' ferestre — headless și în designer nu se afișează nimic, dar calculul rămâne verificabil.
    Private Sub BeginFlyoutSlide()
        _flyoutProgress = If(_flyoutSlide <= 0, 1.0, 0.0)
        RenderCollapsedFlyout()
        If _flyoutSlide <= 0 Then Return
        EnsureFlyoutTimers()
        _flyoutAnimTimer.Interval = FlyoutTickMs
        _flyoutAnimTimer.Start()
    End Sub

    Private Sub EnsureFlyoutTimers()
        If _flyoutDelayTimer Is Nothing Then
            _flyoutDelayTimer = New Timer()
            AddHandler _flyoutDelayTimer.Tick, AddressOf FlyoutDelayTick
        End If
        If _flyoutAnimTimer Is Nothing Then
            _flyoutAnimTimer = New Timer() With {.Interval = FlyoutTickMs}
            AddHandler _flyoutAnimTimer.Tick, AddressOf FlyoutAnimTick
        End If
    End Sub

    ' Cronometru = graniță de UI: se loghează și se înghite (n-are cui să arunce mai departe).
    Private Sub FlyoutDelayTick(sender As Object, e As EventArgs)
        Try
            _flyoutDelayTimer.Stop()
            If _flyoutItem Is Nothing Then Return
            BeginFlyoutSlide()
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.FlyoutDelayTick", ex)
        End Try
    End Sub

    Private Sub FlyoutAnimTick(sender As Object, e As EventArgs)
        Try
            AdvanceFlyout()
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.FlyoutAnimTick", ex)
        End Try
    End Sub

    ' Un pas de desfășurare. Scos din handler ca testele să-l poată chema direct, fără cronometru.
    Private Sub AdvanceFlyout()
        If _flyoutItem Is Nothing Then
            _flyoutAnimTimer?.Stop()
            Return
        End If
        _flyoutProgress += CDbl(FlyoutTickMs) / Math.Max(1, _flyoutSlide)
        If _flyoutProgress >= 1.0 Then
            _flyoutProgress = 1.0
            _flyoutAnimTimer?.Stop()
        End If
        RenderCollapsedFlyout()
    End Sub

    ' Partea care chiar atinge ecranul. Se retrage tăcut când nu există fereastră de arătat
    ' (arbore fără handle / nepus pe un formular / design time) — nu e o eroare, e absența unui ecran.
    Private Sub RenderCollapsedFlyout()
        If _flyoutItem Is Nothing OrElse Not _collapsed Then Return
        ' Selecția se poate schimba și fără mouse (tastatură, cod) cât eticheta se desfășoară.
        If FlyoutSuppressedFor(_flyoutItem) Then
            CancelCollapsedFlyout()
            Return
        End If
        If KBotDesignTime.IsDesignTime(Me) Then Return
        If Not IsHandleCreated OrElse Not Visible Then Return
        Dim host As Form = FindForm()
        If host Is Nothing Then Return

        Dim rect As Rectangle = FlyoutClientBounds(_flyoutItem, _flyoutProgress)
        If rect.IsEmpty Then Return

        If _flyout Is Nothing OrElse _flyout.IsDisposed Then _flyout = New TreeNodeFlyout()
        _flyout.SetContent(BuildFlyoutStyle(_flyoutItem))
        _flyout.Bounds = RectangleToScreen(rect)
        If Not _flyout.Visible Then _flyout.Show(host)
    End Sub

    ''' <summary>
    ''' Culorile/măsurile rândului, gata calculate. Aceleași reguli ca în <c>DrawSelection</c> —
    ''' selectat = fundal de selecție + contur de selecție, restul = fundal de hover (nodul E
    ''' survolat, prin definiție).
    ''' </summary>
    Private Function BuildFlyoutStyle(it As TreeItem) As TreeNodeFlyoutStyle
        Dim selectat As Boolean = (it Is pSelectedItem)
        Dim icon As Image = Nothing
        If _hasNodeIcons Then
            icon = If(it.Expanded, it.LeftIconOpen, it.LeftIconClosed)
            If icon Is Nothing Then icon = If(it.LeftIconClosed, it.LeftIconOpen)
        End If
        Return New TreeNodeFlyoutStyle With {
            .Fill = If(selectat, SelectedBackColor, HoverBackColor),
            .Border = If(selectat, SelectedBorderColor, LineColor),
            .Radius = SelectionCornerRadiusPx,
            .ItemHeight = _itemHeight,
            .IconRect = NodeIconRect(it),
            .Icon = icon,
            .TextX = NodeTextStartX(it),
            .Parts = _flyoutParts}
    End Function

    ' ── Cârlige de test (headless): starea etichetei fără ecran ──────────────────
    Friend Function DebugFlyoutItem() As TreeItem
        Return _flyoutItem
    End Function

    Friend Function DebugFlyoutProgress() As Double
        Return _flyoutProgress
    End Function

    Friend Function DebugFlyoutFullWidth() As Integer
        Return _flyoutFullWidth
    End Function

    Friend Sub DebugFlyoutFireDelay()
        FlyoutDelayTick(Nothing, EventArgs.Empty)
    End Sub

    Friend Sub DebugFlyoutTick()
        AdvanceFlyout()
    End Sub

    Protected Overrides Sub Dispose(p_disposing As Boolean)
        If p_disposing Then
            CancelCollapsedFlyout()
            _flyoutDelayTimer?.Dispose()
            _flyoutDelayTimer = Nothing
            _flyoutAnimTimer?.Dispose()
            _flyoutAnimTimer = Nothing
            _flyout?.Dispose()
            _flyout = Nothing
            _butonTooltip?.Dispose()
            _butonTooltip = Nothing
            TooltipTimer.Dispose()
            _nodeTooltip?.Dispose()
            _nodeTooltip = Nothing
        End If
        MyBase.Dispose(p_disposing)
    End Sub
End Class
