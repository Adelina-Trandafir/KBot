Option Strict On
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports KBot.Theming

''' <summary>
''' Fereastra etichetei plutitoare K-BOT, folosită pentru text, tabele și celule de grilă.
''' <c>WS_EX_NOACTIVATE</c> + <see cref="ShowWithoutActivation"/> (nu fură focusul din formularul
''' de dedesubt), <c>WS_EX_TOOLWINDOW</c> (fără buton în bara de activități), afișare prin
''' <c>SetWindowPos(SWP_NOACTIVATE)</c> în loc de <c>Visible = True</c> (acela ar atinge
''' <c>Application.ActiveForm</c>) și <c>HTTRANSPARENT</c> pe <c>WM_NCHITTEST</c>, ca mouse-ul să
''' treacă PRIN ea la controlul de sub ea.
'''
''' <para>Ultimul punct nu e cosmetic: eticheta se așază lângă cursor și îl poate atinge. Fără
''' click-through, apariția ei ar scoate cursorul de pe control, ceea ce ar ascunde eticheta,
''' ceea ce ar readuce cursorul pe control… la nesfârșit.</para>
'''
''' <para><b>The topmost band is an EX STYLE, never the TopMost property.</b> Setting TopMost on a
''' form whose handle does not exist yet only records it; Form.CreateHandle then re-applies it with
''' a SetWindowPos(HWND_TOPMOST) that has no SWP_NOACTIVATE, and that call activates the label the
''' one time the handle is built -- WS_EX_NOACTIVATE guards clicks, not that. Born topmost through
''' CreateParams, the window never asks for activation at all.</para>
'''
''' <para><b>Nu e un <see cref="System.Windows.Forms.ToolTip"/>.</b> Acela își ia culorile din
''' sistem, nu se poate rotunji, n-are antet, n-are subsol, n-are linie despărțitoare și nu poate
''' scrie text îmbogățit. Toate cele cinci sunt cerute aici.</para>
'''
''' <para><b>Așezarea</b> se face pe secțiuni, de sus în jos: antet, linie, corp, linie, subsol.
''' O secțiune fără conținut nu ocupă nimic, iar linia dinaintea ei dispare odată cu ea.</para>
''' </summary>
Partial Friend NotInheritable Class KBotToolTipWindow
    Inherits Form

    Private Const WM_NCHITTEST As Integer = &H84
    Private Const HTTRANSPARENT As Integer = -1
    Private Const WS_EX_NOACTIVATE As Integer = &H8000000
    Private Const WS_EX_TOOLWINDOW As Integer = &H80
    Private Const WS_EX_TRANSPARENT As Integer = &H20
    Private Const WS_EX_TOPMOST As Integer = &H8
    Private Const HWND_TOPMOST As Integer = -1
    Private Const SWP_NOSIZE As UInteger = &H1
    Private Const SWP_NOMOVE As UInteger = &H2
    Private Const SWP_NOZORDER As UInteger = &H4
    Private Const SWP_NOACTIVATE As UInteger = &H10
    Private Const SWP_SHOWWINDOW As UInteger = &H40
    Private Const SWP_HIDEWINDOW As UInteger = &H80

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function IsWindowVisible(p_hWnd As IntPtr) As Boolean
    End Function

    <Runtime.InteropServices.DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function SetWindowPos(p_hWnd As IntPtr, p_hWndInsertAfter As IntPtr,
                                         p_x As Integer, p_y As Integer, p_width As Integer, p_height As Integer,
                                         p_flags As UInteger) As Boolean
    End Function

    ' ── Ce se pictează (rezolvat deja: aici nu mai există „gol = din temă") ────
    Private _style As KBotToolTipStyle
    Private _content As KBotToolTipContent
    Private _bodyFont As Font
    Private _headerFont As Font
    Private _footerFont As Font
    Private _headerFontDerived As Boolean
    Private _footerFontDerived As Boolean

    ' Culorile rezolvate din temă la fiecare afișare.
    Private _fill As Color = SystemColors.Info
    Private _fore As Color = SystemColors.InfoText
    Private _border As Color = SystemColors.ActiveBorder
    Private _headerFore As Color = SystemColors.InfoText
    Private _footerFore As Color = SystemColors.GrayText
    Private _sepFore As Color = SystemColors.ActiveBorder

    ' Așezarea calculată la ultima măsurătoare.
    Private _headerRect As Rectangle
    Private _bodyRect As Rectangle
    Private _footerRect As Rectangle
    Private _sepTop As Integer = -1
    Private _sepBottom As Integer = -1
    Private _bodyLayout As KBotRichText.RichLayout
    Private _headerLayout As KBotRichText.RichLayout
    Private _footerLayout As KBotRichText.RichLayout
    Private _headerIconRect As Rectangle
    Private _footerIconRect As Rectangle
    Private _imageRect As Rectangle   ' the picture under the body (BodyImage); empty = none
    Private _cellTextBounds As Rectangle

    ' Logical size the picture is fitted into (smaller pictures are not enlarged).
    Private Const ImageMaxWidth As Integer = 300
    Private Const ImageMaxHeight As Integer = 220
    Private Const ImageGap As Integer = 6

    Private ReadOnly _autoHide As New Timer()

    Friend Sub New()
        FormBorderStyle = FormBorderStyle.None
        ShowInTaskbar = False
        StartPosition = FormStartPosition.Manual
        ControlBox = False
        MinimizeBox = False
        MaximizeBox = False
        ' NO TopMost property here -- this was the whole bug. A TopMost set before the handle
        ' exists is only remembered; Form.CreateHandle re-applies it at the end with a
        ' SetWindowPos(HWND_TOPMOST) that carries NO SWP_NOACTIVATE, so Windows ACTIVATES the
        ' label the single time its handle gets built. WS_EX_NOACTIVATE does not stop that call:
        ' it only keeps a CLICK from activating. The form underneath was deactivated and lost the
        ' caret once per label window -- which is why it looked like a first-time-only glitch.
        ' The topmost band is asked for in CreateParams instead: the window is BORN topmost and
        ' nobody has to touch focus for it. ShowTip still re-asserts the band on every show, with
        ' SWP_NOACTIVATE spelled out.
        Text = String.Empty
        ' Fără autoscalare: primim Bounds în px DEJA scalați la DPI-ul ecranului pe care apărem.
        ' O a doua ajustare ar muta eticheta de lângă controlul ei.
        AutoScaleMode = AutoScaleMode.None
        DoubleBuffered = True
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer, True)
        AddHandler _autoHide.Tick, AddressOf AutoHideTick
    End Sub

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return True
        End Get
    End Property

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            cp.ExStyle = cp.ExStyle Or WS_EX_NOACTIVATE Or WS_EX_TOOLWINDOW Or WS_EX_TRANSPARENT Or
                         WS_EX_TOPMOST
            Return cp
        End Get
    End Property

    ' Regula casei lasă WndProc pe plasa globală Application.ThreadException: un Try/Catch aici
    ' ar risca să rupă contractul de mesaje al ferestrei.
    Protected Overrides Sub WndProc(ByRef m As Message)
        MyBase.WndProc(m)
        If m.Msg = WM_NCHITTEST Then m.Result = New IntPtr(HTTRANSPARENT)
    End Sub

    Friend ReadOnly Property IsTipVisible As Boolean
        Get
            Return Not IsDisposed AndAlso IsHandleCreated AndAlso IsWindowVisible(Handle)
        End Get
    End Property

    ' ══════════════════════════════════════════════════════════════════════════
    ' AFIȘARE
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Măsoară, așază și arată eticheta lângă <paramref name="p_screenPos"/> (poziția cursorului,
    ''' în coordonate de ECRAN). <paramref name="p_autoHideMs"/> &lt;= 0 înseamnă „nu se stinge
    ''' singură" — dispariția rămâne treaba componentei, la ieșirea cursorului.
    ''' </summary>
    Friend Sub ShowTip(p_content As KBotToolTipContent, p_style As KBotToolTipStyle,
                       p_controlFont As Font, p_screenPos As Point, p_autoHideMs As Integer)
        Try
            _autoHide.Stop()
            ReleaseLegacyText()
            _legacyLayout = False
            _content = p_content
            _style = p_style
            _cellTextBounds = Rectangle.Empty
            If _content Is Nothing OrElse _style Is Nothing Then Return

            ReleaseFonts()
            ResolveColors()
            ResolveFonts(p_controlFont)

            Dim ecran As Screen = Screen.FromPoint(p_screenPos)
            Dim wa As Rectangle = ecran.WorkingArea
            If Not IsHandleCreated OrElse Screen.FromControl(Me).DeviceName <> ecran.DeviceName Then
                Location = p_screenPos
            End If
            Dim bodyText As String = p_content.Text
            _tableModel = Nothing
            If Not String.IsNullOrEmpty(p_content.TableXml) Then
                Dim errorMessage As String = Nothing
                If Not TooltipTableParser.TryParse(p_content.TableXml, _tableModel, errorMessage) Then
                    bodyText = "<b>Tooltip XML invalid</b>" & vbLf & If(errorMessage, "").Replace("<", "<" & ChrW(&H200B))
                End If
            End If
            Dim roomBelow As Integer = wa.Bottom - p_screenPos.Y - Dpi(20)
            Dim roomAbove As Integer = p_screenPos.Y - wa.Top - Dpi(4)
            Dim size As Size = MeasureAll(bodyText, wa.Width, Math.Max(roomBelow, roomAbove))
            If size.Width <= 0 OrElse size.Height <= 0 Then
                HideTip()
                Return
            End If
            size = New Size(Math.Min(size.Width, wa.Width), Math.Min(size.Height, wa.Height))
            ' Sub cursor, la dreapta lui — locul obișnuit. Dacă nu încape, se întoarce peste
            ' cursor / la stânga lui, niciodată în afara ecranului de lucru.
            Dim x As Integer = p_screenPos.X + Dpi(16)
            Dim y As Integer = p_screenPos.Y + Dpi(20)
            If x + size.Width > wa.Right Then x = p_screenPos.X - size.Width - Dpi(4)
            If y + size.Height > wa.Bottom Then y = p_screenPos.Y - size.Height - Dpi(4)
            x = Math.Clamp(x, wa.Left, Math.Max(wa.Left, wa.Right - size.Width))
            y = Math.Clamp(y, wa.Top, Math.Max(wa.Top, wa.Bottom - size.Height))

            ShowInBounds(New Rectangle(x, y, size.Width, size.Height), p_autoHideMs)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotToolTipWindow.ShowTip", ex)
            Throw
        End Try
    End Sub

    Friend Sub ShowCellTip(p_text As String, p_style As KBotToolTipStyle, p_bounds As Rectangle, p_textBounds As Rectangle)
        _autoHide.Stop()
        ReleaseFonts()
        ReleaseLegacyText()
        _legacyLayout = False
        _tableModel = Nothing
        _style = p_style
        _content = New KBotToolTipContent With {.Text = p_text}
        _bodyFont = p_style.Font
        _cellTextBounds = p_textBounds
        ResolveColors()
        ShowInBounds(p_bounds, 0)
    End Sub

    Private Sub ShowInBounds(p_bounds As Rectangle, p_autoHideMs As Integer)
        Me.Bounds = p_bounds
        BackColor = _fill
        ApplyRegion()
        Invalidate()
        ' Afișarea nativă păstrează focusul pe formularul gazdă.
        SetWindowPos(Handle, New IntPtr(HWND_TOPMOST), p_bounds.X, p_bounds.Y, p_bounds.Width, p_bounds.Height,
                     SWP_NOACTIVATE Or SWP_SHOWWINDOW)
        If p_autoHideMs > 0 Then
            _autoHide.Interval = p_autoHideMs
            _autoHide.Start()
        End If
    End Sub

    ''' <summary>Stinge eticheta și oprește ceasul de auto-ascundere.</summary>
    Friend Sub HideTip()
        Try
            _autoHide.Stop()
            If IsTipVisible Then
                SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0,
                             SWP_HIDEWINDOW Or SWP_NOACTIVATE Or SWP_NOMOVE Or SWP_NOSIZE Or SWP_NOZORDER)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotToolTipWindow.HideTip", ex)
        End Try
    End Sub

    Private Sub AutoHideTick(sender As Object, e As EventArgs)
        Try
            _autoHide.Stop()
            HideTip()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotToolTipWindow.AutoHideTick", ex)
        End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' REZOLVAREA temei (gol = din schema activă)
    ' ══════════════════════════════════════════════════════════════════════════

    Private Sub ResolveColors()
        Dim p As ThemePalette = ThemeManager.Current.Palette
        _fill = If(_style.BackColor <> Color.Empty, _style.BackColor, p.SurfaceAltColor)
        _fore = If(_style.ForeColor <> Color.Empty, _style.ForeColor, p.TextColor)
        _border = If(_style.BorderColor <> Color.Empty, _style.BorderColor, p.BorderColor)
        _sepFore = If(_style.Separator.ForeColor <> Color.Empty, _style.Separator.ForeColor, p.BorderColor)
        ' Antetul poartă culoarea textului obișnuit; subsolul e o notă, deci mai stins. Asta e
        ' singura diferență de tratament între cele două benzi.
        _headerFore = If(_style.Header.ForeColor <> Color.Empty, _style.Header.ForeColor, p.TextColor)
        _footerFore = If(_style.Footer.ForeColor <> Color.Empty, _style.Footer.ForeColor, p.TextDimColor)
    End Sub

    ' Fontul corpului: cel din stil, altfel cel al controlului care a cerut eticheta.
    ' Antetul, dacă n-are font propriu, îl îngroașă pe al corpului — un antet care arată exact ca
    ' și corpul nu e antet.
    Private Sub ResolveFonts(controlFont As Font)
        _bodyFont = If(_style.Font, If(controlFont, SystemFonts.DefaultFont))

        If _style.Header.Font IsNot Nothing Then
            _headerFont = _style.Header.Font
            _headerFontDerived = False
        Else
            _headerFont = New Font(_bodyFont, _bodyFont.Style Or FontStyle.Bold)
            _headerFontDerived = True
        End If

        If _style.Footer.Font IsNot Nothing Then
            _footerFont = _style.Footer.Font
            _footerFontDerived = False
        Else
            _footerFont = _bodyFont
            _footerFontDerived = False
        End If
    End Sub

    Private Sub ReleaseFonts()
        If _headerFontDerived AndAlso _headerFont IsNot Nothing Then _headerFont.Dispose()
        If _footerFontDerived AndAlso _footerFont IsNot Nothing Then _footerFont.Dispose()
        _headerFont = Nothing
        _footerFont = Nothing
        _headerFontDerived = False
        _footerFontDerived = False
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' MĂSURAREA — de sus în jos, secțiune cu secțiune
    ' ══════════════════════════════════════════════════════════════════════════

    ' Valoare logică (px @96dpi) -> px la DPI-ul ferestrei. Toate măsurile din stil sunt logice;
    ' fonturile se scalează singure (sunt în puncte), deci NUMAI geometria trece pe aici.
    Private Function Dpi(logical As Integer) As Integer
        Dim d As Integer = 96
        Try
            d = DeviceDpi
        Catch
            d = 96
        End Try
        Return CInt(Math.Round(logical * d / 96.0))
    End Function

    Private Function MeasureAll(p_bodyText As String, p_availableWidth As Integer, p_availableHeight As Integer) As Size
        _headerRect = Rectangle.Empty
        _bodyRect = Rectangle.Empty
        _footerRect = Rectangle.Empty
        _headerIconRect = Rectangle.Empty
        _footerIconRect = Rectangle.Empty
        _imageRect = Rectangle.Empty
        _tableRect = Rectangle.Empty
        _sepTop = -1
        _sepBottom = -1

        Dim padL As Integer = Dpi(_style.Padding.Left)
        Dim padT As Integer = Dpi(_style.Padding.Top)
        Dim padR As Integer = Dpi(_style.Padding.Right)
        Dim padB As Integer = Dpi(_style.Padding.Bottom)
        Dim maxBody As Integer = Dpi(_style.MaxWidth)

        Dim antetText As String = _content.EffectiveHeaderText(_style)
        Dim antetIcon As Image = _content.EffectiveHeaderIcon(_style)
        Dim subsolText As String = _content.EffectiveFooterText(_style)
        Dim subsolIcon As Image = _content.EffectiveFooterIcon(_style)

        Dim areAntet As Boolean = _style.Header.Visible AndAlso
                                  (Not String.IsNullOrEmpty(antetText) OrElse antetIcon IsNot Nothing)
        Dim areSubsol As Boolean = _style.Footer.Visible AndAlso
                                   (Not String.IsNullOrEmpty(subsolText) OrElse subsolIcon IsNot Nothing)
        Dim hasTable As Boolean = _tableModel IsNot Nothing
        Dim areText As Boolean = Not hasTable AndAlso Not String.IsNullOrEmpty(p_bodyText)
        Dim poza As Image = _content.BodyImage
        Dim arePoza As Boolean = poza IsNot Nothing AndAlso poza.Width > 0 AndAlso poza.Height > 0
        Dim areCorp As Boolean = hasTable OrElse areText OrElse arePoza

        Dim latimeMax As Integer = 0
        Dim y As Integer = padT

        Using g As Graphics = CreateGraphics()
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

            ' ── Antet ────────────────────────────────────────────────────────
            Dim hAntet As Integer = 0
            If areAntet Then
                Dim iconW As Integer = 0
                Dim iconH As Integer = 0
                If antetIcon IsNot Nothing Then
                    iconW = Dpi(_style.Header.IconSize.Width)
                    iconH = Dpi(_style.Header.IconSize.Height)
                End If
                Dim gap As Integer = If(antetIcon IsNot Nothing AndAlso Not String.IsNullOrEmpty(antetText),
                                        Dpi(_style.Header.IconGap), 0)
                Dim latText As Integer = Math.Max(16, maxBody - iconW - gap)
                _headerLayout = LayoutOf(antetText, _headerFont, _headerFore, g, latText)

                Dim bandaPadT As Integer = Dpi(_style.Header.Padding.Top)
                Dim bandaPadB As Integer = Dpi(_style.Header.Padding.Bottom)
                hAntet = Math.Max(_headerLayout.Height, iconH) + bandaPadT + bandaPadB
                latimeMax = Math.Max(latimeMax, iconW + gap + _headerLayout.Width +
                                                Dpi(_style.Header.Padding.Left) + Dpi(_style.Header.Padding.Right))

                _headerRect = New Rectangle(padL, y, 0, hAntet)   ' lățimea se completează la final
                If antetIcon IsNot Nothing Then
                    _headerIconRect = New Rectangle(padL + Dpi(_style.Header.Padding.Left),
                                                    y + bandaPadT + Math.Max(0, (Math.Max(_headerLayout.Height, iconH) - iconH) \ 2),
                                                    iconW, iconH)
                End If
                y += hAntet
            End If

            ' ── Linia de sub antet ───────────────────────────────────────────
            If areAntet AndAlso (areCorp OrElse areSubsol) AndAlso _style.Separator.IsDrawn Then
                y += Dpi(_style.Separator.Margin)
                _sepTop = y
                y += Dpi(_style.Separator.Width) + Dpi(_style.Separator.Margin)
            End If

            ' ── Corp ─────────────────────────────────────────────────────────
            If hasTable Then
                MeasureTable(g, Math.Max(1, p_availableWidth - padL - padR))
                _tableRect = New Rectangle(padL, y, _tableWidth, _tableHeight)
                latimeMax = Math.Max(latimeMax, _tableWidth)
                y += _tableHeight
            ElseIf areText Then
                _bodyLayout = LayoutOf(p_bodyText, _bodyFont, _fore, g, maxBody)
                _bodyRect = New Rectangle(padL, y, _bodyLayout.Width, _bodyLayout.Height)
                latimeMax = Math.Max(latimeMax, _bodyLayout.Width)
                y += _bodyLayout.Height
            End If

            ' ── Poza de sub corp ─────────────────────────────────────────────
            If arePoza Then
                If areText OrElse hasTable Then y += Dpi(ImageGap)
                Dim scara As Double = Math.Min(1.0, Math.Min(Dpi(Math.Min(ImageMaxWidth, _style.MaxWidth)) / CDbl(poza.Width),
                                                             Dpi(ImageMaxHeight) / CDbl(poza.Height)))
                Dim pozaW As Integer = Math.Max(1, CInt(Math.Round(poza.Width * scara)))
                Dim pozaH As Integer = Math.Max(1, CInt(Math.Round(poza.Height * scara)))
                _imageRect = New Rectangle(padL, y, pozaW, pozaH)
                latimeMax = Math.Max(latimeMax, pozaW)
                y += pozaH
            End If

            ' ── Linia de deasupra subsolului ─────────────────────────────────
            If areSubsol AndAlso (areCorp OrElse areAntet) AndAlso _style.Separator.IsDrawn Then
                y += Dpi(_style.Separator.Margin)
                _sepBottom = y
                y += Dpi(_style.Separator.Width) + Dpi(_style.Separator.Margin)
            End If

            ' ── Subsol ───────────────────────────────────────────────────────
            If areSubsol Then
                Dim iconW As Integer = 0
                Dim iconH As Integer = 0
                If subsolIcon IsNot Nothing Then
                    iconW = Dpi(_style.Footer.IconSize.Width)
                    iconH = Dpi(_style.Footer.IconSize.Height)
                End If
                Dim gap As Integer = If(subsolIcon IsNot Nothing AndAlso Not String.IsNullOrEmpty(subsolText),
                                        Dpi(_style.Footer.IconGap), 0)
                Dim latText As Integer = Math.Max(16, maxBody - iconW - gap)
                _footerLayout = LayoutOf(subsolText, _footerFont, _footerFore, g, latText)

                Dim bandaPadT As Integer = Dpi(_style.Footer.Padding.Top)
                Dim bandaPadB As Integer = Dpi(_style.Footer.Padding.Bottom)
                Dim hSubsol As Integer = Math.Max(_footerLayout.Height, iconH) + bandaPadT + bandaPadB
                latimeMax = Math.Max(latimeMax, iconW + gap + _footerLayout.Width +
                                                Dpi(_style.Footer.Padding.Left) + Dpi(_style.Footer.Padding.Right))

                _footerRect = New Rectangle(padL, y, 0, hSubsol)
                If subsolIcon IsNot Nothing Then
                    _footerIconRect = New Rectangle(padL + Dpi(_style.Footer.Padding.Left),
                                                    y + bandaPadT + Math.Max(0, (Math.Max(_footerLayout.Height, iconH) - iconH) \ 2),
                                                    iconW, iconH)
                End If
                y += hSubsol
            End If
        End Using

        If latimeMax <= 0 Then Return Size.Empty

        If hasTable Then
            SetTableViewport(p_availableHeight - (y + padB - _tableRect.Height))
            Dim removedHeight As Integer = _tableRect.Height - _tableHeight
            _tableRect.Height = _tableHeight
            _imageRect.Offset(0, -removedHeight)
            If _sepBottom >= 0 Then _sepBottom -= removedHeight
            _footerRect.Offset(0, -removedHeight)
            _footerIconRect.Offset(0, -removedHeight)
            y -= removedHeight
        End If

        ' Lățimea finală o știm abia acum: benzile se întind pe toată eticheta, ca fundalul lor
        ' propriu (dacă îl au) să fie o BANDĂ, nu un dreptunghi cât textul.
        Dim latimeTotala As Integer = latimeMax + padL + padR
        Dim interior As Integer = latimeTotala - padL - padR
        If _headerRect.Height > 0 Then _headerRect.Width = interior
        If _footerRect.Height > 0 Then _footerRect.Width = interior
        If _bodyRect.Height > 0 Then _bodyRect.Width = interior

        Return New Size(latimeTotala, y + padB)
    End Function

    Private Function LayoutOf(text As String, f As Font, culoare As Color,
                              g As Graphics, maxWidth As Integer) As KBotRichText.RichLayout
        If String.IsNullOrEmpty(text) Then
            Return New KBotRichText.RichLayout With {.Lines = New List(Of KBotRichText.RichLine), .Width = 0, .Height = 0}
        End If
        Dim runs As List(Of KBotRichText.RichRun) = KBotRichText.Parse(text, f, culoare)
        Return KBotRichText.Layout(runs, g, maxWidth)
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' PICTAREA
    ' ══════════════════════════════════════════════════════════════════════════

    ' Colțurile se taie din FEREASTRĂ, nu doar din desen: altfel în colțuri s-ar vedea
    ' dreptunghiul ei peste formularul de dedesubt.
    Private Sub ApplyRegion()
        Try
            Dim raza As Integer = If(_cellTextBounds.IsEmpty, Dpi(_style.CornerRadius), _style.CornerRadius)
            If _legacyLayout Then raza = 0
            If raza <= 0 OrElse ClientSize.Width <= 0 OrElse ClientSize.Height <= 0 Then
                Region = Nothing
                Return
            End If
            Using path As GraphicsPath = ThemeShapes.RoundedRect(
                    New Rectangle(0, 0, ClientSize.Width, ClientSize.Height), raza)
                Region = New Region(path)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KBotToolTipWindow.ApplyRegion", ex)
        End Try
    End Sub

    Protected Overrides Sub OnPaint(p_e As PaintEventArgs)
        Try
            If _style Is Nothing OrElse _content Is Nothing Then Return
            Dim g As Graphics = p_e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

            DrawChrome(g)
            If _legacyLayout Then
                If _tableModel IsNot Nothing Then
                    PaintTable(g)
                ElseIf _lines IsNot Nothing Then
                    PaintRichText(g)
                End If
                Return
            End If
            If Not _cellTextBounds.IsEmpty Then
                TextRenderer.DrawText(g, _content.Text, _bodyFont, _cellTextBounds, _fore,
                                      TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak)
                Return
            End If
            DrawBand(g, _style.Header, _headerRect, _headerIconRect,
                     _content.EffectiveHeaderIcon(_style), _headerLayout)
            DrawSeparator(g, _sepTop)
            If _bodyRect.Height > 0 Then
                KBotRichText.Draw(g, _bodyLayout, _bodyRect, ContentAlignment.TopLeft)
            End If
            If _tableRect.Width > 0 AndAlso _tableRect.Height > 0 Then PaintTable(g)
            If _imageRect.Width > 0 AndAlso _content.BodyImage IsNot Nothing Then
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.DrawImage(_content.BodyImage, _imageRect)
                Using pen As New Pen(_border)
                    g.DrawRectangle(pen, New Rectangle(_imageRect.X, _imageRect.Y, _imageRect.Width - 1, _imageRect.Height - 1))
                End Using
            End If
            DrawSeparator(g, _sepBottom)
            DrawBand(g, _style.Footer, _footerRect, _footerIconRect,
                     _content.EffectiveFooterIcon(_style), _footerLayout)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotToolTipWindow.OnPaint", ex)
        End Try
    End Sub

    Private Sub DrawChrome(p_g As Graphics)
        Dim anchoredCell As Boolean = Not _cellTextBounds.IsEmpty
        Dim grosime As Integer = If(_legacyLayout OrElse anchoredCell, 1, Dpi(_style.BorderWidth))
        Dim raza As Integer = If(_legacyLayout, LegacyPixels(6),
                                 If(anchoredCell, Math.Max(1, _style.CornerRadius), Dpi(_style.CornerRadius)))
        Dim r As New Rectangle(0, 0, Math.Max(1, ClientSize.Width - 1), Math.Max(1, ClientSize.Height - 1))
        Using path As GraphicsPath = ThemeShapes.RoundedRect(r, raza)
            Using b As New SolidBrush(_fill)
                p_g.FillPath(b, path)
            End Using
            If grosime > 0 Then
                Using pen As New Pen(_border, grosime)
                    p_g.DrawPath(pen, path)
                End Using
            End If
        End Using
    End Sub

    Private Sub DrawBand(g As Graphics, band As KBotToolTipBand, rect As Rectangle,
                         iconRect As Rectangle, icon As Image, layout As KBotRichText.RichLayout)
        If rect.Height <= 0 Then Return

        ' Fundal propriu doar dacă s-a cerut. Transparent = se vede fundalul etichetei, deci nu
        ' se pictează nimic (a picta „transparent" ar șterge fundalul, nu l-ar păstra).
        If band.BackColor <> Color.Transparent AndAlso band.BackColor <> Color.Empty Then
            Using b As New SolidBrush(band.BackColor)
                g.FillRectangle(b, rect)
            End Using
        End If

        If icon IsNot Nothing AndAlso iconRect.Width > 0 AndAlso iconRect.Height > 0 Then
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.DrawImage(icon, iconRect)
        End If

        If layout.Lines Is Nothing OrElse layout.Height <= 0 Then Return
        Dim stanga As Integer = rect.X + Dpi(band.Padding.Left)
        If iconRect.Width > 0 Then stanga = iconRect.Right + Dpi(band.IconGap)
        Dim textRect As New Rectangle(stanga,
                                      rect.Y + Dpi(band.Padding.Top),
                                      Math.Max(0, rect.Right - Dpi(band.Padding.Right) - stanga),
                                      Math.Max(0, rect.Height - Dpi(band.Padding.Top) - Dpi(band.Padding.Bottom)))
        KBotRichText.Draw(g, layout, textRect, band.TextAlign)
    End Sub

    Private Sub DrawSeparator(g As Graphics, y As Integer)
        If y < 0 OrElse Not _style.Separator.IsDrawn Then Return
        Dim inset As Integer = Dpi(_style.Separator.Inset)
        Dim x1 As Integer = Dpi(_style.Padding.Left) + inset
        Dim x2 As Integer = ClientSize.Width - Dpi(_style.Padding.Right) - inset
        If x2 <= x1 Then Return
        Dim grosime As Integer = Math.Max(1, Dpi(_style.Separator.Width))
        Using b As New SolidBrush(_sepFore)
            g.FillRectangle(b, x1, y, x2 - x1, grosime)
        End Using
    End Sub

    Protected Overrides Sub Dispose(p_disposing As Boolean)
        If p_disposing Then
            _autoHide.Dispose()
            ReleaseFonts()
            ReleaseLegacyText()
        End If
        MyBase.Dispose(p_disposing)
    End Sub

End Class
