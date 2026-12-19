Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' The HOVER look of <see cref="CustomPopup"/>: the row under the pointer (or the keyboard) is filled with the colour of the
''' icon bar, fading to the colour of the popup (so it follows the theme: white, black, ...), and the fill SLIDES in from the
''' bar side over <see cref="HoverSlideMilliseconds"/>. The text keeps the normal text colour (the fill is pale).
'''
''' <para>The only timer of the popup, and it runs ONLY during a slide (about 300 ms after the highlight moves), then stops.</para>
''' </summary>
Partial Public Class CustomPopup
    Implements IBackdropProvider

    Private Const HoverTickMilliseconds As Integer = 15

    Private _hoverSlideMilliseconds As Integer = 300
    Private _hoverStartTick As Long          ' 0 = no slide in progress (the fill is complete)
    Private _hoverTimer As Timer

    ''' <summary>How long the hover fill takes to slide in from the icon-bar side, in ms. 0 = it appears at once.</summary>
    <Category("K-BOT Popup")>
    <Description("Duration of the slide of the hover colour, in ms. 0 = no slide.")>
    <DefaultValue(300)>
    Public Property HoverSlideMilliseconds As Integer
        Get
            Return _hoverSlideMilliseconds
        End Get
        Set(value As Integer)
            _hoverSlideMilliseconds = Math.Max(0, value)
        End Set
    End Property

    ' The highlight moved (keys, pointer, an input row): a new slide starts. Nothing slides while the popup is not on screen
    ' (the key chosen at open time is simply lit).
    Private Sub NoteHighlightChanged()
        Try
            If _hoverSlideMilliseconds <= 0 OrElse Not IsHandleCreated OrElse Not Visible OrElse KBotDesignTime.IsDesignTime(Me) Then
                _hoverStartTick = 0
                Return
            End If
            _hoverStartTick = Math.Max(1L, Environment.TickCount64)
            If _hoverTimer Is Nothing Then
                _hoverTimer = New Timer() With {.Interval = HoverTickMilliseconds}
                AddHandler _hoverTimer.Tick, AddressOf HoverTimerTick
            End If
            _hoverTimer.Start()
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.NoteHighlightChanged", ex)
        End Try
    End Sub

    ' UI boundary (timer): logs and swallows.
    Private Sub HoverTimerTick(k_sender As Object, k_e As EventArgs)
        Try
            If HoverProgress() >= 1.0 Then
                _hoverTimer?.Stop()
                _hoverStartTick = 0
            End If
            Invalidate()
            InvalidateInputControls()
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.HoverTimerTick", ex)
        End Try
    End Sub

    ''' <summary>How much of the hover fill is shown, 0..1 (eased out). 1 when nothing is sliding.</summary>
    Friend Function HoverProgress() As Double
        If _hoverStartTick = 0 OrElse _hoverSlideMilliseconds <= 0 Then Return 1.0
        Dim k_t As Double = (Environment.TickCount64 - _hoverStartTick) / CDbl(_hoverSlideMilliseconds)
        If k_t >= 1.0 Then Return 1.0
        If k_t <= 0.0 Then Return 0.0
        Return 1.0 - Math.Pow(1.0 - k_t, 3)
    End Function

    ''' <summary>
    ''' What shows behind a combo / text box: the popup colour, or -- while its row is lit -- the colour of the lit fill at the
    ''' middle of the control (the rounded corners of the control are painted with it, so they do not show a white square on the fill).
    ''' </summary>
    Public Function BackdropColorFor(k_child As Control) As Color Implements IBackdropProvider.BackdropColorFor
        Dim k_back As Color = EffectiveBackColor
        Try
            Dim k_index As Integer = InputRowOf(k_child)
            If k_index < 0 OrElse k_index <> _inputHoverIndex OrElse k_index >= _rows.Length Then Return k_back
            Dim k_inset As Integer = ThemeShapes.ScaleDpi(ScaleRef, 2)
            Dim k_h As Rectangle = Rectangle.Inflate(_rows(k_index), -k_inset, 0)
            If k_h.Width <= 0 Then Return k_back
            Dim k_onRight As Boolean = BarOnRight()
            Dim k_mid As Integer = k_child.Left + k_child.Width \ 2
            ' How far along the fade (0 = bar side, 1 = far side) the middle of the control is.
            Dim k_frac As Double = If(k_onRight, (k_h.Right - k_mid), (k_mid - k_h.Left)) / CDbl(k_h.Width)
            k_frac = Math.Max(0.0, Math.Min(1.0, k_frac))
            ' Not yet reached by the slide: still the popup colour.
            If k_frac > HoverProgress() Then Return k_back
            Dim k_bar As Color = EffectiveIconBarColor
            Return Color.FromArgb(255,
                                  CInt(k_bar.R + (k_back.R - k_bar.R) * k_frac),
                                  CInt(k_bar.G + (k_back.G - k_bar.G) * k_frac),
                                  CInt(k_bar.B + (k_back.B - k_bar.B) * k_frac))
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.BackdropColorFor", ex)
            Return k_back
        End Try
    End Function

    ' The input controls paint their corners from the backdrop, so they repaint with the fill (every step of a slide too).
    Private Sub InvalidateInputControls()
        For Each k_control As Control In _inputControls.Values
            k_control.Invalidate()
        Next
    End Sub

    Private Sub DisposeHoverTimer()
        If _hoverTimer Is Nothing Then Return
        _hoverTimer.Stop()
        _hoverTimer.Dispose()
        _hoverTimer = Nothing
    End Sub

    ''' <summary>
    ''' The fill of a lit row: the colour of the icon bar at the bar side, fading to the colour of the popup on the other side,
    ''' shown only as far as the slide has got (from the bar side). Same rounded shape as before.
    ''' </summary>
    Private Sub FillRowHighlight(k_g As Graphics, k_r As Rectangle)
        Dim k_inset As Integer = ThemeShapes.ScaleDpi(ScaleRef, 2)
        Dim k_h As Rectangle = Rectangle.Inflate(k_r, -k_inset, 0)
        If k_h.Width <= 0 OrElse k_h.Height <= 0 Then Return
        Dim k_w As Integer = CInt(Math.Round(k_h.Width * HoverProgress()))
        If k_w <= 0 Then Return
        Dim k_onRight As Boolean = BarOnRight()
        Dim k_shown As Rectangle = If(k_onRight,
            New Rectangle(k_h.Right - k_w, k_h.Top, k_w, k_h.Height),
            New Rectangle(k_h.Left, k_h.Top, k_w, k_h.Height))
        Dim k_bar As Color = EffectiveIconBarColor
        Dim k_back As Color = EffectiveBackColor
        Dim k_radius As Integer = Math.Max(0, EffectiveRadius() - 1)
        Using k_path As GraphicsPath = ThemeShapes.RoundedRect(k_h, k_radius)
            Using k_brush As New LinearGradientBrush(k_h, If(k_onRight, k_back, k_bar), If(k_onRight, k_bar, k_back), LinearGradientMode.Horizontal)
                k_g.SetClip(k_path)
                k_g.IntersectClip(k_shown)
                k_g.FillRectangle(k_brush, k_h)
                k_g.ResetClip()
            End Using
        End Using
    End Sub

End Class
