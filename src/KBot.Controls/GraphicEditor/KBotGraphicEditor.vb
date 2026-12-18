Option Strict On
Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Linq

''' <summary>ADB0-08. Owner-drawn vector editor; page coordinates stay independent of viewport zoom.</summary>
<ToolboxItem(True)>
Public NotInheritable Class KBotGraphicEditor
    Inherits Control
    Implements IThemedControl

    Private Const p_fineStep As Decimal = 0.1D
    Private Const p_normalStep As Decimal = 0.5D
    Private p_layout As KBotGraphicLayout
    Private p_selected As KBotGraphicElement
    Private p_scheme As ThemeScheme
    Private p_scale As Single = 1.0F
    Private p_panX As Single
    Private p_panY As Single
    Private p_fit As Boolean = True
    Private p_dragging As Boolean
    Private p_panning As Boolean
    Private p_mouseOrigin As Point
    Private p_objectOrigin As PointF
    Private p_panOrigin As PointF
    Private p_backPinned As Boolean
    Private p_forePinned As Boolean
    Private p_fontPinned As Boolean

    Public Event SelectionChanged(p_element As KBotGraphicElement)
    Public Event PositionChanged(p_element As KBotGraphicElement)
    Public Event ElementResized(p_element As KBotGraphicElement)
    Public Event EditCompleted()
    Public Event ZoomChanged(p_percent As Integer)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw Or ControlStyles.Selectable, True)
        TabStop = True
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property SelectedElement As KBotGraphicElement
        Get
            Return p_selected
        End Get
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CompanionPreviewText As String = String.Empty

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property ZoomPercent As Integer
        Get
            Try
                Return CInt(Math.Round(p_scale / NativeScale() * 100.0F))
            Catch p_error As Exception
                If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ZoomPercent", p_error)
                Return 100
            End Try
        End Get
    End Property

    Public Overrides Property BackColor As Color
        Get
            Return MyBase.BackColor
        End Get
        Set(p_value As Color)
            Try
                p_backPinned = True
                MyBase.BackColor = p_value
                Invalidate()
            Catch p_error As Exception
                If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.BackColor", p_error)
            End Try
        End Set
    End Property

    Public Function ShouldSerializeBackColor() As Boolean
        Return p_backPinned
    End Function

    Public Overrides Sub ResetBackColor()
        Try
            MyBase.ResetBackColor()
            p_backPinned = False
            Invalidate()
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ResetBackColor", p_error)
        End Try
    End Sub

    Public Overrides Property ForeColor As Color
        Get
            Return MyBase.ForeColor
        End Get
        Set(p_value As Color)
            Try
                p_forePinned = True
                MyBase.ForeColor = p_value
                Invalidate()
            Catch p_error As Exception
                If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ForeColor", p_error)
            End Try
        End Set
    End Property

    Public Function ShouldSerializeForeColor() As Boolean
        Return p_forePinned
    End Function

    Public Overrides Sub ResetForeColor()
        Try
            MyBase.ResetForeColor()
            p_forePinned = False
            Invalidate()
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ResetForeColor", p_error)
        End Try
    End Sub

    Public Overrides Property Font As Font
        Get
            Return MyBase.Font
        End Get
        Set(p_value As Font)
            Try
                p_fontPinned = True
                MyBase.Font = p_value
                Invalidate()
            Catch p_error As Exception
                If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.Font", p_error)
            End Try
        End Set
    End Property

    Public Function ShouldSerializeFont() As Boolean
        Return p_fontPinned
    End Function

    Public Overrides Sub ResetFont()
        Try
            MyBase.ResetFont()
            p_fontPinned = False
            Invalidate()
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ResetFont", p_error)
        End Try
    End Sub

    Public Sub SetLayout(p_value As KBotGraphicLayout)
        SetLayout(p_value, False)
    End Sub

    Public Sub SetLayout(p_value As KBotGraphicLayout, p_keepViewport As Boolean)
        Try
            p_layout = p_value
            SelectElement(Nothing)
            If Not p_keepViewport OrElse p_fit Then
                FitToView()
            Else
                Invalidate()
            End If
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.SetLayout", p_error)
        End Try
    End Sub

    Public Sub SelectElement(p_element As KBotGraphicElement)
        Try
            If ReferenceEquals(p_selected, p_element) Then Return
            p_selected = p_element
            Invalidate()
            RaiseEvent SelectionChanged(p_selected)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.SelectElement", p_error)
        End Try
    End Sub

    Public Sub RefreshDrawing()
        Try
            Invalidate()
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.RefreshDrawing", p_error)
        End Try
    End Sub

    Public Sub FitToView()
        Try
            p_fit = True
            If p_layout Is Nothing OrElse ClientSize.Width < 10 OrElse ClientSize.Height < 10 Then Return
            Dim p_margin As Single = ThemeShapes.ScaleDpi(Me, 16)
            p_scale = Math.Clamp(Math.Min((ClientSize.Width - p_margin * 2) / p_layout.PreviewWidth,
                                         (ClientSize.Height - p_margin * 2) / p_layout.OutputHeight), NativeScale() * 0.25F, NativeScale() * 32.0F)
            p_panX = (ClientSize.Width - p_layout.PreviewWidth * p_scale) / 2.0F
            p_panY = (ClientSize.Height - p_layout.OutputHeight * p_scale) / 2.0F
            Invalidate()
            RaiseEvent ZoomChanged(ZoomPercent)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.FitToView", p_error)
        End Try
    End Sub

    Public Sub SetZoomPercent(p_percent As Integer)
        Try
            ZoomAt(NativeScale() * Math.Clamp(p_percent, 25, 3200) / 100.0F,
                   New PointF(ClientSize.Width / 2.0F, ClientSize.Height / 2.0F))
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.SetZoomPercent", p_error)
        End Try
    End Sub

    Private Function NativeScale() As Single
        Return If(KBotDesignTime.IsDesignTime(Me), 96.0F, CSng(DeviceDpi)) / 72.0F
    End Function

    Private Sub ZoomAt(p_nextScale As Single, p_anchor As PointF)
        Try
            ' Same pointer-anchored zoom as KBotGraphView.
            Dim p_zoom As Single = Math.Clamp(p_nextScale, NativeScale() * 0.25F, NativeScale() * 32.0F)
            Dim p_ratio As Single = p_zoom / p_scale
            p_panX = p_anchor.X - (p_anchor.X - p_panX) * p_ratio
            p_panY = p_anchor.Y - (p_anchor.Y - p_panY) * p_ratio
            p_scale = p_zoom
            p_fit = False
            Invalidate()
            RaiseEvent ZoomChanged(ZoomPercent)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ZoomAt", p_error)
        End Try
    End Sub

    Private Function PagePoint(p_point As Point) As PointF
        Dim p_verticalScale As Single = If(p_layout Is Nothing, 1.0F, p_layout.VerticalScale)
        Return New PointF((p_point.X - p_panX) / p_scale, (p_point.Y - p_panY) / (p_scale * p_verticalScale))
    End Function

    Protected Overrides Sub OnPaint(p_event As PaintEventArgs)
        Try
            MyBase.OnPaint(p_event)
            Dim p_graphics As Graphics = p_event.Graphics
            p_graphics.Clear(MyBase.BackColor)
            If p_layout Is Nothing Then Return
            p_graphics.SmoothingMode = SmoothingMode.AntiAlias
            Dim p_errorMessage As String = String.Empty
            Dim p_state As GraphicsState = p_graphics.Save()
            Try
                p_graphics.TranslateTransform(p_panX, p_panY)
                p_graphics.ScaleTransform(p_scale, p_scale * p_layout.VerticalScale)
                Dim p_page As New RectangleF(0, 0, p_layout.CanvasWidth, p_layout.CanvasHeight)
                Dim p_preview As New RectangleF(0, 0, p_layout.PreviewWidth, p_layout.CanvasHeight)
                p_graphics.FillRectangle(Brushes.White, p_preview)
                Using p_border As New Pen(Color.Gray, 1.0F / p_scale)
                    p_graphics.DrawRectangle(p_border, p_preview.X, p_preview.Y, p_preview.Width, p_preview.Height)
                End Using
                If p_layout.HasCompanionArea Then DrawCompanionPreview(p_graphics, p_page)
                For Each p_element As KBotGraphicElement In p_layout.Elements
                    Dim p_path As GraphicsPath = Nothing
                    Dim p_result As String = p_element.CreatePath(p_path)
                    If p_result.Length <> 0 Then
                        If p_errorMessage.Length = 0 Then p_errorMessage = p_result
                        Continue For
                    End If
                    Using p_path
                        If p_path.PointCount = 0 Then Continue For
                        Dim p_clip As GraphicsState = p_graphics.Save()
                        Try
                            p_graphics.SetClip(p_page, CombineMode.Intersect)
                            Dim p_triangle As KBotGraphicTriangle = TryCast(p_element, KBotGraphicTriangle)
                            If p_triangle IsNot Nothing Then
                                Using p_pen As New Pen(p_triangle.InkColor, p_triangle.StrokeWidth)
                                    p_graphics.DrawPath(p_pen, p_path)
                                End Using
                            Else
                                Using p_brush As New SolidBrush(p_element.InkColor)
                                    p_graphics.FillPath(p_brush, p_path)
                                End Using
                            End If
                        Finally
                            p_graphics.Restore(p_clip)
                        End Try
                        If ReferenceEquals(p_element, p_selected) Then DrawSelection(p_graphics, p_path.GetBounds())
                    End Using
                Next
            Finally
                p_graphics.Restore(p_state)
            End Try
            If p_errorMessage.Length <> 0 Then
                Dim p_band As New Rectangle(5, Math.Max(0, ClientSize.Height - 36), Math.Max(1, ClientSize.Width - 10), 36)
                TextRenderer.DrawText(p_graphics, p_errorMessage, Font, p_band, ForeColor, TextFormatFlags.WordBreak)
            End If
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnPaint", p_error)
        End Try
    End Sub

    Private Sub DrawCompanionPreview(p_graphics As Graphics, p_page As RectangleF)
        Try
            Using p_divider As New Pen(Color.Gray, 1.0F / p_scale) With {.DashStyle = DashStyle.Dash}
                p_graphics.DrawLine(p_divider, p_page.Right, p_page.Top, p_page.Right, p_page.Bottom)
            End Using
            Dim p_textBounds As New RectangleF(p_page.Right + 4.0F, p_page.Top + 2.0F,
                                                Math.Max(1.0F, p_page.Width - 8.0F), Math.Max(1.0F, p_page.Height - 4.0F))
            Using p_textFont As New Font("Arial", 8.5F, FontStyle.Regular, GraphicsUnit.Pixel)
                Using p_format As New StringFormat With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center,
                                                           .Trimming = StringTrimming.EllipsisCharacter}
                    p_graphics.DrawString(CompanionPreviewText, p_textFont, Brushes.Black, p_textBounds, p_format)
                End Using
            End Using
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.DrawCompanionPreview", p_error)
        End Try
    End Sub

    Private Sub DrawSelection(p_graphics As Graphics, p_bounds As RectangleF)
        Try
            Dim p_color As Color = If(p_scheme Is Nothing, Color.DodgerBlue, p_scheme.Palette.AccentColor)
            p_bounds.Inflate(2.0F / p_scale, 2.0F / (p_scale * p_layout.VerticalScale))
            Using p_pen As New Pen(p_color, 1.5F / p_scale) With {.DashStyle = DashStyle.Dash}
                p_graphics.DrawRectangle(p_pen, p_bounds.X, p_bounds.Y, p_bounds.Width, p_bounds.Height)
            End Using
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.DrawSelection", p_error)
        End Try
    End Sub

    Private Function ElementAt(p_point As PointF) As KBotGraphicElement
        Try
            If p_layout Is Nothing Then Return Nothing
            If p_layout.HasCompanionArea AndAlso p_point.X >= p_layout.CanvasWidth Then Return Nothing
            For Each p_element As KBotGraphicElement In p_layout.Elements.Reverse()
                Dim p_path As GraphicsPath = Nothing
                If p_element.CreatePath(p_path).Length <> 0 Then Continue For
                Using p_path
                    If p_path.PointCount = 0 Then Continue For
                    Dim p_bounds As RectangleF = p_path.GetBounds()
                    p_bounds.Inflate(2.0F / p_scale, 2.0F / (p_scale * p_layout.VerticalScale))
                    If p_bounds.Contains(p_point) Then Return p_element
                End Using
            Next
            Return Nothing
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ElementAt", p_error)
            Return Nothing
        End Try
    End Function

    Protected Overrides Function IsInputKey(p_keyData As Keys) As Boolean
        Try
            If p_selected IsNot Nothing AndAlso (p_keyData And Keys.Alt) = Keys.None Then
                Select Case p_keyData And Keys.KeyCode
                    Case Keys.Left, Keys.Right, Keys.Up, Keys.Down
                        Return True
                End Select
            End If
            Return MyBase.IsInputKey(p_keyData)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.IsInputKey", p_error)
            Return False
        End Try
    End Function

    Protected Overrides Sub OnKeyDown(p_event As KeyEventArgs)
        Try
            MyBase.OnKeyDown(p_event)
            If p_event.Handled OrElse p_selected Is Nothing OrElse p_dragging OrElse p_panning Then Return
            If p_event.Alt Then Return

            Dim p_deltaX As Integer = 0
            Dim p_deltaY As Integer = 0
            Select Case p_event.KeyCode
                Case Keys.Left : p_deltaX = -1
                Case Keys.Right : p_deltaX = 1
                Case Keys.Up : p_deltaY = -1
                Case Keys.Down : p_deltaY = 1
                Case Else : Return
            End Select

            p_event.SuppressKeyPress = True
            Dim p_step As Decimal = If(p_event.Control, p_fineStep, p_normalStep)
            If p_event.Shift Then
                Dim p_triangle As KBotGraphicTriangle = TryCast(p_selected, KBotGraphicTriangle)
                Dim p_text As KBotGraphicText = TryCast(p_selected, KBotGraphicText)
                If p_triangle IsNot Nothing Then
                    If p_deltaX <> 0 Then p_triangle.Width = CSng(CDec(p_triangle.Width) + p_deltaX * p_step)
                    If p_deltaY <> 0 Then p_triangle.Height = CSng(CDec(p_triangle.Height) + p_deltaY * p_step)
                ElseIf p_text IsNot Nothing Then
                    p_text.FontSize = CSng(CDec(p_text.FontSize) + (p_deltaX - p_deltaY) * p_step)
                End If
                Invalidate()
                RaiseEvent ElementResized(p_selected)
            Else
                If p_deltaX <> 0 Then p_selected.X = CSng(CDec(p_selected.X) + p_deltaX * p_step)
                If p_deltaY <> 0 Then p_selected.Y = CSng(CDec(p_selected.Y) + p_deltaY * p_step)
                Invalidate()
                RaiseEvent PositionChanged(p_selected)
            End If
            RaiseEvent EditCompleted()
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnKeyDown", p_error)
        End Try
    End Sub

    Protected Overrides Sub OnMouseDown(p_event As MouseEventArgs)
        Try
            MyBase.OnMouseDown(p_event)
            If p_event.Button <> MouseButtons.Left AndAlso p_event.Button <> MouseButtons.Middle Then Return
            Focus()
            p_mouseOrigin = p_event.Location
            p_panOrigin = New PointF(p_panX, p_panY)
            If p_event.Button = MouseButtons.Left Then SelectElement(ElementAt(PagePoint(p_event.Location)))
            p_dragging = p_event.Button = MouseButtons.Left AndAlso p_selected IsNot Nothing
            p_panning = Not p_dragging
            If p_dragging Then p_objectOrigin = New PointF(p_selected.X, p_selected.Y)
            Capture = True
            Cursor = Cursors.SizeAll
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnMouseDown", p_error)
            Try
                FinishPointerEdit()
                Capture = False
                Cursor = Cursors.Default
            Catch p_cleanupError As Exception
                If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnMouseDown.Cleanup", p_cleanupError)
            End Try
        End Try
    End Sub

    Protected Overrides Sub OnMouseMove(p_event As MouseEventArgs)
        Try
            MyBase.OnMouseMove(p_event)
            If p_dragging AndAlso p_selected IsNot Nothing Then
                p_selected.X = CSng(Math.Round(p_objectOrigin.X + (p_event.X - p_mouseOrigin.X) / p_scale, 1))
                p_selected.Y = CSng(Math.Round(p_objectOrigin.Y + (p_event.Y - p_mouseOrigin.Y) / (p_scale * p_layout.VerticalScale), 1))
                Invalidate()
                RaiseEvent PositionChanged(p_selected)
            ElseIf p_panning Then
                p_fit = False
                p_panX = p_panOrigin.X + p_event.X - p_mouseOrigin.X
                p_panY = p_panOrigin.Y + p_event.Y - p_mouseOrigin.Y
                Invalidate()
            End If
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnMouseMove", p_error)
        End Try
    End Sub

    Protected Overrides Sub OnMouseUp(p_event As MouseEventArgs)
        Try
            MyBase.OnMouseUp(p_event)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnMouseUp", p_error)
        Finally
            Try
                FinishPointerEdit()
                Capture = False
                Cursor = Cursors.Default
            Catch p_cleanupError As Exception
                If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnMouseUp.Cleanup", p_cleanupError)
            End Try
        End Try
    End Sub

    Protected Overrides Sub OnMouseCaptureChanged(p_event As EventArgs)
        Try
            MyBase.OnMouseCaptureChanged(p_event)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnMouseCaptureChanged", p_error)
        Finally
            Try
                If Not Capture Then
                    FinishPointerEdit()
                    Cursor = Cursors.Default
                End If
            Catch p_cleanupError As Exception
                If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnMouseCaptureChanged.Cleanup", p_cleanupError)
            End Try
        End Try
    End Sub

    Private Sub FinishPointerEdit()
        Try
            Dim p_wasDragging As Boolean = p_dragging
            p_dragging = False
            p_panning = False
            If p_wasDragging Then RaiseEvent EditCompleted()
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.FinishPointerEdit", p_error)
        End Try
    End Sub

    Protected Overrides Sub OnMouseWheel(p_event As MouseEventArgs)
        Try
            MyBase.OnMouseWheel(p_event)
            If p_dragging OrElse p_panning Then Return
            ZoomAt(p_scale * CSng(Math.Pow(1.0015, p_event.Delta)), New PointF(p_event.X, p_event.Y))
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnMouseWheel", p_error)
        End Try
    End Sub

    Protected Overrides Sub OnSizeChanged(p_event As EventArgs)
        Try
            MyBase.OnSizeChanged(p_event)
            If p_fit Then FitToView()
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnSizeChanged", p_error)
        End Try
    End Sub

    Public Sub ApplyTheme(p_value As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If p_value Is Nothing Then Return
            p_scheme = p_value
            If Not p_backPinned Then MyBase.BackColor = p_value.Palette.SurfaceAltColor
            If Not p_forePinned Then MyBase.ForeColor = p_value.Palette.TextColor
            Invalidate()
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ApplyTheme", p_error)
        End Try
    End Sub
End Class
