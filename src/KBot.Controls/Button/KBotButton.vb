Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' K-BOT's own push button: a rounded face drawn from the active theme (no system colours, no
''' <c>FlatStyle</c> tricks). Works as a form's <c>AcceptButton</c> / <c>CancelButton</c> and carries a
''' <see cref="DialogResult"/> like a <c>Button</c>, so a dialog built from it needs no extra code.
'''
''' <para><see cref="Primary"/> = the accent-filled face (the action the dialog is for). The face
''' follows the theme's corner radius; every pixel metric is logical and scaled with the dpi.</para>
''' </summary>
<ToolboxItem(True)>
<DefaultEvent("Click")>
Public Class KBotButton
    Inherits Control
    Implements IButtonControl
    Implements IThemedControl

    Private _scheme As ThemeScheme
    Private _dialogResult As DialogResult = DialogResult.None
    Private _isDefault As Boolean
    Private _primary As Boolean
    Private _hover As Boolean
    Private _pressed As Boolean
    Private _spaceDown As Boolean
    Private _image As Image
    Private _isToggle As Boolean
    Private _toggleValue As Boolean
    Private _toggleGroup As String = String.Empty

    ''' <summary>
    ''' The value of a toggle button changed (<see cref="ToggleValue"/>), by a click or by code --
    ''' also when a sibling of the same <see cref="ToggleGroup"/> was chosen and this one let go.
    ''' </summary>
    Public Event ToggleValueChanged As EventHandler

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.Selectable Or ControlStyles.StandardClick Or
                 ControlStyles.StandardDoubleClick, True)
        TabStop = True
        Size = New Size(100, 32)
        AccessibleRole = AccessibleRole.PushButton
    End Sub

    ' ---------------- properties ----------------

    <Category("K-BOT")>
    <Description("Fața plină, în culoarea de accent: acțiunea pentru care există fereastra.")>
    <DefaultValue(False)>
    Public Property Primary As Boolean
        Get
            Return _primary
        End Get
        Set(k_value As Boolean)
            If _primary = k_value Then Return
            _primary = k_value
            Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    <Description("Pictograma de pe față. Fără text stă la mijloc; cu text stă în stânga lui. Gol = fără pictogramă.")>
    Public Property Image As Image
        Get
            Return _image
        End Get
        Set(k_value As Image)
            If ReferenceEquals(_image, k_value) Then Return
            _image = k_value
            Invalidate()
        End Set
    End Property

    Private Function ShouldSerializeImage() As Boolean
        Return _image IsNot Nothing
    End Function

    Private Sub ResetImage()
        Image = Nothing
    End Sub

    <Category("Behavior")>
    <Description("Buton cu două stări: un clic îl apasă și rămâne apăsat (ToggleValue = True), al doilea îl ridică. Cu ToggleGroup, se comportă ca un buton de opțiune.")>
    <DefaultValue(False)>
    Public Property IsToggleButton As Boolean
        Get
            Return _isToggle
        End Get
        Set(k_value As Boolean)
            If _isToggle = k_value Then Return
            _isToggle = k_value
            Invalidate()
        End Set
    End Property

    <Category("Behavior")>
    <Description("Starea unui buton cu două stări: True = apăsat. Contează doar când IsToggleButton este True.")>
    <DefaultValue(False)>
    Public Property ToggleValue As Boolean
        Get
            Return _toggleValue
        End Get
        Set(k_value As Boolean)
            If _toggleValue = k_value Then Return
            _toggleValue = k_value
            Invalidate()
            ' Like an option button: choosing this one lets go of the others of its group.
            If k_value AndAlso _isToggle Then ReleaseGroupSiblings()
            RaiseEvent ToggleValueChanged(Me, EventArgs.Empty)
        End Set
    End Property

    <Category("Behavior")>
    <Description("Numele grupului: butoanele cu două stări cu același nume, din același container, se aleg unul câte unul (ca niște butoane de opțiune), iar un clic pe cel ales nu-l ridică. Gol = buton de sine stătător.")>
    <DefaultValue("")>
    Public Property ToggleGroup As String
        Get
            Return _toggleGroup
        End Get
        Set(k_value As String)
            _toggleGroup = If(k_value, String.Empty)
        End Set
    End Property

    ' The other toggle buttons of the same parent and the same non-empty group let go.
    Private Sub ReleaseGroupSiblings()
        If _toggleGroup.Length = 0 OrElse Parent Is Nothing Then Return
        For Each k_sibling As Control In Parent.Controls
            Dim k_other As KBotButton = TryCast(k_sibling, KBotButton)
            If k_other Is Nothing OrElse ReferenceEquals(k_other, Me) Then Continue For
            If k_other._isToggle AndAlso String.Equals(k_other._toggleGroup, _toggleGroup, StringComparison.OrdinalIgnoreCase) Then
                k_other.ToggleValue = False
            End If
        Next
    End Sub

    <Category("Behavior")>
    <Description("Rezultatul pe care îl primește fereastra când se apasă butonul.")>
    <DefaultValue(DialogResult.None)>
    Public Property DialogResult As DialogResult Implements IButtonControl.DialogResult
        Get
            Return _dialogResult
        End Get
        Set(k_value As DialogResult)
            _dialogResult = k_value
        End Set
    End Property

    Public Sub NotifyDefault(k_value As Boolean) Implements IButtonControl.NotifyDefault
        If _isDefault = k_value Then Return
        _isDefault = k_value
        Invalidate()
    End Sub

    Public Sub PerformClick() Implements IButtonControl.PerformClick
        If Enabled AndAlso Visible Then OnClick(EventArgs.Empty)
    End Sub

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        _scheme = k_scheme
        Invalidate()
    End Sub

    ' ---------------- size ----------------

    Public Overrides Function GetPreferredSize(k_proposed As Size) As Size
        Dim k_text As Size = TextRenderer.MeasureText(If(Text, String.Empty), Font,
                                                      New Size(Integer.MaxValue, Integer.MaxValue),
                                                      TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
        Dim k_img As Integer = If(_image Is Nothing, 0, _image.Width + If(String.IsNullOrEmpty(Text), 0, ThemeShapes.ScaleDpi(Me, 4)))
        Return New Size(k_text.Width + k_img + ThemeShapes.ScaleDpi(Me, 28), Math.Max(k_text.Height + ThemeShapes.ScaleDpi(Me, 14), ThemeShapes.ScaleDpi(Me, 30)))
    End Function

    ' ---------------- input ----------------

    Protected Overrides Sub OnMouseEnter(k_e As EventArgs)
        MyBase.OnMouseEnter(k_e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(k_e As EventArgs)
        MyBase.OnMouseLeave(k_e)
        _hover = False
        _pressed = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(k_e As MouseEventArgs)
        MyBase.OnMouseDown(k_e)
        If k_e.Button <> MouseButtons.Left Then Return
        Focus()
        _pressed = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseUp(k_e As MouseEventArgs)
        _pressed = False
        Invalidate()
        MyBase.OnMouseUp(k_e)
    End Sub

    Protected Overrides Sub OnKeyDown(k_e As KeyEventArgs)
        MyBase.OnKeyDown(k_e)
        If k_e.KeyCode = Keys.Space AndAlso Not _spaceDown Then
            _spaceDown = True
            _pressed = True
            Invalidate()
            k_e.Handled = True
        End If
    End Sub

    Protected Overrides Sub OnKeyUp(k_e As KeyEventArgs)
        MyBase.OnKeyUp(k_e)
        If k_e.KeyCode = Keys.Space AndAlso _spaceDown Then
            _spaceDown = False
            _pressed = False
            Invalidate()
            PerformClick()
            k_e.Handled = True
        End If
    End Sub

    Protected Overrides Function IsInputKey(k_keyData As Keys) As Boolean
        Return k_keyData = Keys.Space OrElse MyBase.IsInputKey(k_keyData)
    End Function

    Protected Overrides Sub OnClick(k_e As EventArgs)
        ' A toggle changes state BEFORE the Click handlers run, so they read the new value. In a group the
        ' chosen one stays chosen; alone it flips.
        If _isToggle AndAlso Enabled Then
            ToggleValue = If(_toggleGroup.Length > 0, True, Not _toggleValue)
        End If
        ' Like Button: a result on the button closes the dialog it sits in.
        If _dialogResult <> DialogResult.None Then
            Dim k_form As Form = FindForm()
            If k_form IsNot Nothing Then k_form.DialogResult = _dialogResult
        End If
        MyBase.OnClick(k_e)
    End Sub

    Protected Overrides Sub OnGotFocus(k_e As EventArgs)
        MyBase.OnGotFocus(k_e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(k_e As EventArgs)
        MyBase.OnLostFocus(k_e)
        _pressed = False
        _spaceDown = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(k_e As EventArgs)
        MyBase.OnEnabledChanged(k_e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnTextChanged(k_e As EventArgs)
        MyBase.OnTextChanged(k_e)
        Invalidate()
    End Sub

    ' ---------------- painting ----------------

    Protected Overrides Sub OnPaint(k_e As PaintEventArgs)
        Try
            Dim k_scheme As ThemeScheme = If(_scheme, ThemeManager.Current)
            Dim k_p As ThemePalette = k_scheme.Palette
            Dim k_g As Graphics = k_e.Graphics
            k_g.SmoothingMode = SmoothingMode.AntiAlias

            ' The surface behind the rounded corners.
            Dim k_behind As Color = If(Parent IsNot Nothing AndAlso Parent.BackColor.A = 255, Parent.BackColor, k_p.SurfaceColor)
            k_g.Clear(k_behind)

            Dim k_back As Color
            Dim k_border As Color
            Dim k_text As Color
            If Not Enabled Then
                k_back = k_p.SurfaceAltColor
                k_border = k_p.BorderColor
                k_text = k_p.DisabledTextColor
            ElseIf _primary Then
                k_back = If(_pressed, ThemeShapes.Darken(k_p.AccentColor, 0.15), If(_hover, k_p.AccentHoverColor, k_p.AccentColor))
                k_border = k_back
                k_text = k_p.AccentTextColor
            Else
                Dim k_on As Boolean = _isToggle AndAlso _toggleValue
                k_back = If(_pressed OrElse k_on, k_p.ButtonPressedColor, If(_hover, k_p.ButtonHoverColor, k_p.ButtonBackColor))
                k_border = If(_isDefault OrElse Focused OrElse k_on, k_p.AccentColor, k_p.ButtonBorderColor)
                k_text = k_p.ButtonTextColor
            End If

            Dim k_rect As New Rectangle(0, 0, Width - 1, Height - 1)
            Dim k_radius As Integer = ThemeShapes.CornerRadiusPx(Me, -1)
            ' Half pixels: the outline fills whole pixel rows and the corner arc keeps the weight of
            ' the sides (see ThemeShapes.RoundedRectF).
            Dim k_thick As Integer = If(_isDefault AndAlso Not _primary, 2, 1)
            k_g.PixelOffsetMode = PixelOffsetMode.Half
            Using k_path As GraphicsPath = ThemeShapes.RoundedRectF(ThemeShapes.FrameBounds(Size, k_thick), k_radius)
                Using k_brush As New SolidBrush(k_back)
                    k_g.FillPath(k_brush, k_path)
                End Using
                Using k_pen As New Pen(k_border, CSng(k_thick))
                    k_g.DrawPath(k_pen, k_path)
                End Using
            End Using
            k_g.PixelOffsetMode = PixelOffsetMode.Default

            If Focused AndAlso ShowFocusCues Then
                Dim k_inner As Rectangle = Rectangle.Inflate(k_rect, -ThemeShapes.ScaleDpi(Me, 3), -ThemeShapes.ScaleDpi(Me, 3))
                If k_inner.Width > 2 AndAlso k_inner.Height > 2 Then
                    Using k_pen As New Pen(k_p.FocusRingColor) With {.DashStyle = DashStyle.Dot}
                        k_g.DrawRectangle(k_pen, k_inner)
                    End Using
                End If
            End If

            Dim k_offset As Integer = If(_pressed, 1, 0)
            Dim k_area As New Rectangle(ThemeShapes.ScaleDpi(Me, 6) + k_offset, k_offset,
                                        Math.Max(1, Width - ThemeShapes.ScaleDpi(Me, 12)), Height)

            ' The icon: centred when there is no text (shrunk to fit, never enlarged), else to the left
            ' of the text, which then takes what is left.
            If _image IsNot Nothing Then
                Dim k_hasText As Boolean = Not String.IsNullOrEmpty(Text)
                Dim k_pad As Integer = ThemeShapes.ScaleDpi(Me, If(k_hasText, 6, 3))
                Dim k_fitW As Integer = Math.Max(1, If(k_hasText, Height, Width) - 2 * k_pad)
                Dim k_fitH As Integer = Math.Max(1, Height - 2 * k_pad)
                Dim k_ratio As Double = Math.Min(1.0R, Math.Min(k_fitW / CDbl(_image.Width), k_fitH / CDbl(_image.Height)))
                Dim k_iw As Integer = Math.Max(1, CInt(_image.Width * k_ratio))
                Dim k_ih As Integer = Math.Max(1, CInt(_image.Height * k_ratio))
                Dim k_ix As Integer = If(k_hasText, ThemeShapes.ScaleDpi(Me, 8), (Width - k_iw) \ 2) + k_offset
                Dim k_iy As Integer = (Height - k_ih) \ 2 + k_offset
                k_g.InterpolationMode = InterpolationMode.HighQualityBicubic
                Dim k_target As New Rectangle(k_ix, k_iy, k_iw, k_ih)
                If Enabled Then
                    k_g.DrawImage(_image, k_target)
                Else
                    Using k_small As New Bitmap(_image, k_iw, k_ih)
                        ControlPaint.DrawImageDisabled(k_g, k_small, k_ix, k_iy, k_back)
                    End Using
                End If
                If k_hasText Then
                    Dim k_shift As Integer = k_ix + k_iw + ThemeShapes.ScaleDpi(Me, 4)
                    k_area = New Rectangle(k_shift, k_offset, Math.Max(1, Width - k_shift - ThemeShapes.ScaleDpi(Me, 6)), Height)
                End If
            End If
            TextRenderer.DrawText(k_g, If(Text, String.Empty), Font, k_area, k_text,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                                  TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine)
        Catch ex As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotButton.OnPaint", ex)
        End Try
    End Sub

End Class
