Option Strict On
Imports System.ComponentModel
Imports System.Collections.Generic
Imports System.Drawing.Drawing2D
Imports System.Linq

''' <summary>ADB0-08. Owner-drawn vector editor; page coordinates stay independent of viewport zoom.</summary>
<ToolboxItem(True)>
Partial Public NotInheritable Class KBotGraphicEditor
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
    Private p_rotating As Boolean
    Private p_resizing As Boolean
    Private p_rotationHandle As RectangleF = RectangleF.Empty
    Private ReadOnly p_resizeHandles(3) As RectangleF
    Private p_selectedBounds As RectangleF
    Private p_handlePivot As PointF
    Private p_rotationPivot As PointF
    Private p_previousPointerAngle As Double
    Private p_rotationAngle As Double
    Private p_resizeCorner As Integer
    Private p_resizeStartBounds As RectangleF
    Private p_resizeAnchor As PointF
    Private p_resizePosition As PointF
    Private p_resizeFontSize As Single
    Private p_mouseOrigin As Point
    Private p_panOrigin As PointF
    Private p_backPinned As Boolean
    Private p_forePinned As Boolean
    Private p_fontPinned As Boolean

    Public Event SelectionChanged(p_element As KBotGraphicElement)
    Public Event PositionChanged(p_element As KBotGraphicElement)
    Public Event ElementResized(p_element As KBotGraphicElement)
    Public Event ElementRotated(p_element As KBotGraphicElement)
    Public Event EditCompleted()
    Public Event ZoomChanged(p_percent As Integer)
    Public Event ContextRequested(p_element As KBotGraphicElement, p_screenPoint As Point, p_pagePoint As PointF)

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
            SelectElements(If(p_element Is Nothing, Array.Empty(Of KBotGraphicElement)(), New KBotGraphicElement() {p_element}))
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
            Dim p_margin As Single = ThemeShapes.ScaleDpi(Me, 20)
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
            p_rotationHandle = RectangleF.Empty
            ClearResizeHandles()
            Dim p_graphics As Graphics = p_event.Graphics
            p_graphics.Clear(MyBase.BackColor)
            If p_layout Is Nothing Then Return
            p_graphics.SmoothingMode = SmoothingMode.AntiAlias
            Dim p_errorMessage As String = String.Empty
            Dim p_selectionBounds As New Dictionary(Of KBotGraphicElement, RectangleF)()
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
                    Dim p_originalBounds As RectangleF
                    Dim p_result As String = p_layout.CreateElementPath(p_element, p_path, p_originalBounds)
                    If p_result.Length <> 0 Then
                        If p_errorMessage.Length = 0 Then p_errorMessage = p_result
                        Continue For
                    End If
                    Using p_path
                        If p_path.PointCount = 0 Then Continue For
                        Dim p_clip As GraphicsState = p_graphics.Save()
                        Try
                            p_graphics.SetClip(p_page, CombineMode.Intersect)
                            Dim p_stroked As KBotGraphicStrokedElement = TryCast(p_element, KBotGraphicStrokedElement)
                            If p_stroked IsNot Nothing Then
                                Using p_pen As New Pen(p_stroked.InkColor, p_stroked.StrokeWidth)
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
                        If p_selection.Contains(p_element) Then p_selectionBounds.Add(p_element, p_originalBounds)
                    End Using
                Next
            Finally
                p_graphics.Restore(p_state)
            End Try
            For Each p_element As KBotGraphicElement In p_selection
                Dim p_bounds As RectangleF
                If p_selectionBounds.TryGetValue(p_element, p_bounds) Then DrawSelection(p_graphics, p_element, p_bounds)
            Next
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

    Private Sub DrawSelection(p_graphics As Graphics, p_element As KBotGraphicElement, p_bounds As RectangleF)
        Try
            Dim p_single As Boolean = p_selection.Count = 1
            If p_single Then p_selectedBounds = p_bounds
            Dim p_color As Color = If(p_scheme Is Nothing, Color.DodgerBlue, p_scheme.Palette.AccentColor)
            Dim p_yScale As Single = p_scale * p_layout.VerticalScale
            Dim p_screenBounds As New RectangleF(p_panX + p_bounds.Left * p_scale, p_panY + p_bounds.Top * p_yScale,
                                                  p_bounds.Width * p_scale, p_bounds.Height * p_yScale)
            Dim p_pivot As New PointF(p_screenBounds.Left + p_screenBounds.Width / 2.0F, p_screenBounds.Top + p_screenBounds.Height / 2.0F)
            If p_single Then p_handlePivot = p_pivot
            Dim p_padding As Single = ThemeShapes.ScaleDpi(Me, 2)
            Dim p_handleOffset As Single = ThemeShapes.ScaleDpi(Me, 11)
            Dim p_radius As Single = ThemeShapes.ScaleDpi(Me, 5)
            p_screenBounds.Inflate(p_padding, p_padding)
            Dim p_corners As PointF() = {
                New PointF(p_screenBounds.Left, p_screenBounds.Top), New PointF(p_screenBounds.Right, p_screenBounds.Top),
                New PointF(p_screenBounds.Right, p_screenBounds.Bottom), New PointF(p_screenBounds.Left, p_screenBounds.Bottom)}
            Dim p_handlePoints As PointF() = {
                New PointF(p_pivot.X, p_screenBounds.Top), New PointF(p_pivot.X, p_screenBounds.Top - p_handleOffset)}
            Dim p_resizePoints As PointF() = p_corners
            Using p_matrix As New Matrix()
                p_matrix.RotateAt(p_element.RotationDegrees, p_pivot)
                p_matrix.TransformPoints(p_corners)
                p_matrix.TransformPoints(p_handlePoints)
                If TypeOf p_element Is KBotGraphicLine Then
                    p_resizePoints = {New PointF(p_screenBounds.Left, p_pivot.Y), New PointF(p_screenBounds.Right, p_pivot.Y)}
                    p_matrix.TransformPoints(p_resizePoints)
                End If
            End Using
            Dim p_reference As Boolean = Not p_single AndAlso ReferenceEquals(p_element, p_selected)
            Using p_pen As New Pen(p_color, If(p_reference, 2.0F, 1.5F)) With {.DashStyle = If(p_reference, DashStyle.Solid, DashStyle.Dash)}
                p_graphics.DrawPolygon(p_pen, p_corners)
            End Using
            If Not p_single Then Return
            p_rotationHandle = New RectangleF(p_handlePoints(1).X - p_radius, p_handlePoints(1).Y - p_radius, p_radius * 2.0F, p_radius * 2.0F)
            Using p_pen As New Pen(p_color, 1.5F)
                p_graphics.DrawLine(p_pen, p_handlePoints(0), p_handlePoints(1))
                p_graphics.FillEllipse(Brushes.White, p_rotationHandle)
                p_graphics.DrawEllipse(p_pen, p_rotationHandle)
                Dim p_size As Single = ThemeShapes.ScaleDpi(Me, 8)
                For p_index As Integer = 0 To p_resizePoints.Length - 1
                    Dim p_handle As New RectangleF(p_resizePoints(p_index).X - p_size / 2.0F, p_resizePoints(p_index).Y - p_size / 2.0F, p_size, p_size)
                    p_resizeHandles(p_index) = p_handle
                    p_graphics.FillRectangle(Brushes.White, p_handle)
                    p_graphics.DrawRectangle(p_pen, p_handle.X, p_handle.Y, p_handle.Width, p_handle.Height)
                Next
            End Using
        Catch p_error As Exception
            p_rotationHandle = RectangleF.Empty
            ClearResizeHandles()
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.DrawSelection", p_error)
        End Try
    End Sub

    Private Sub ClearResizeHandles()
        Array.Clear(p_resizeHandles, 0, p_resizeHandles.Length)
    End Sub

    Private Function ResizeHandleAt(p_point As Point) As Integer
        Try
            Dim p_best As Integer = -1
            Dim p_distance As Single = Single.MaxValue
            For p_index As Integer = 0 To p_resizeHandles.Length - 1
                Dim p_handle As RectangleF = p_resizeHandles(p_index)
                If p_handle.IsEmpty OrElse Not p_handle.Contains(p_point.X, p_point.Y) Then Continue For
                Dim p_dx As Single = p_point.X - (p_handle.Left + p_handle.Width / 2.0F)
                Dim p_dy As Single = p_point.Y - (p_handle.Top + p_handle.Height / 2.0F)
                Dim p_candidateDistance As Single = p_dx * p_dx + p_dy * p_dy
                If p_candidateDistance < p_distance Then
                    p_best = p_index
                    p_distance = p_candidateDistance
                End If
            Next
            Return p_best
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ResizeHandleAt", p_error)
            Return -1
        End Try
    End Function

    Private Function ElementAt(p_point As PointF) As KBotGraphicElement
        Try
            If p_layout Is Nothing Then Return Nothing
            If p_layout.HasCompanionArea AndAlso p_point.X >= p_layout.CanvasWidth Then Return Nothing
            For Each p_element As KBotGraphicElement In p_layout.Elements.Reverse()
                Dim p_path As GraphicsPath = Nothing
                Dim p_bounds As RectangleF
                If p_layout.CreateElementPath(p_element, p_path, p_bounds).Length <> 0 Then Continue For
                Using p_path
                    If p_path.PointCount = 0 Then Continue For
                    Dim p_hitPoint As PointF = p_point
                    If p_element.RotationDegrees <> 0 Then
                        Dim p_verticalScale As Single = p_layout.VerticalScale
                        Dim p_center As New PointF(p_bounds.Left + p_bounds.Width / 2.0F,
                                                   (p_bounds.Top + p_bounds.Height / 2.0F) * p_verticalScale)
                        Dim p_points As PointF() = {New PointF(p_point.X, p_point.Y * p_verticalScale)}
                        Using p_matrix As New Matrix()
                            p_matrix.RotateAt(-p_element.RotationDegrees, p_center)
                            p_matrix.TransformPoints(p_points)
                        End Using
                        p_hitPoint = New PointF(p_points(0).X, p_points(0).Y / p_verticalScale)
                    End If
                    p_bounds.Inflate(2.0F / p_scale, 2.0F / (p_scale * p_layout.VerticalScale))
                    If p_bounds.Contains(p_hitPoint) Then Return p_element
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

    Protected Overrides Function ProcessCmdKey(ByRef p_message As Message, p_keyData As Keys) As Boolean
        Try
            Dim p_modifiers As Keys = p_keyData And Keys.Modifiers
            If p_selected IsNot Nothing AndAlso Not (p_dragging OrElse p_panning OrElse p_rotating OrElse p_resizing) AndAlso
               (p_modifiers = Keys.Alt OrElse p_modifiers = (Keys.Alt Or Keys.Shift)) Then
                Dim p_direction As Integer
                Select Case p_keyData And Keys.KeyCode
                    Case Keys.Left, Keys.Up : p_direction = -1
                    Case Keys.Right, Keys.Down : p_direction = 1
                End Select
                If p_direction <> 0 Then
                    If p_selection.Count > 1 Then Return True
                    Dim p_step As Decimal = If(p_modifiers = Keys.Alt, 1D, 0.1D)
                    p_selected.RotationDegrees = CSng(CDec(p_selected.RotationDegrees) + p_direction * p_step)
                    Invalidate()
                    RaiseEvent ElementRotated(p_selected)
                    RaiseEvent EditCompleted()
                    Return True
                End If
            End If
            Return MyBase.ProcessCmdKey(p_message, p_keyData)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ProcessCmdKey", p_error)
            Return False
        End Try
    End Function

    Protected Overrides Sub OnKeyDown(p_event As KeyEventArgs)
        Try
            MyBase.OnKeyDown(p_event)
            If p_event.Handled OrElse p_selected Is Nothing OrElse p_dragging OrElse p_panning OrElse p_rotating OrElse p_resizing Then Return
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
                If p_selection.Count > 1 Then Return
                Dim p_box As KBotGraphicBoxElement = TryCast(p_selected, KBotGraphicBoxElement)
                Dim p_line As KBotGraphicLine = TryCast(p_selected, KBotGraphicLine)
                Dim p_text As KBotGraphicText = TryCast(p_selected, KBotGraphicText)
                If p_box IsNot Nothing Then
                    If p_deltaX <> 0 Then p_box.Width = CSng(CDec(p_box.Width) + p_deltaX * p_step)
                    If p_deltaY <> 0 Then p_box.Height = CSng(CDec(p_box.Height) + p_deltaY * p_step)
                ElseIf p_line IsNot Nothing Then
                    p_line.Length = CSng(CDec(p_line.Length) + (p_deltaX - p_deltaY) * p_step)
                ElseIf p_text IsNot Nothing Then
                    p_text.FontSize = CSng(CDec(p_text.FontSize) + (p_deltaX - p_deltaY) * p_step)
                End If
                Invalidate()
                RaiseEvent ElementResized(p_selected)
            Else
                For Each p_element As KBotGraphicElement In p_selection
                    If p_deltaX <> 0 Then p_element.X = CSng(CDec(p_element.X) + p_deltaX * p_step)
                    If p_deltaY <> 0 Then p_element.Y = CSng(CDec(p_element.Y) + p_deltaY * p_step)
                Next
                NotifySelectionMoved()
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
            If p_dragging OrElse p_panning OrElse p_rotating OrElse p_resizing Then Return
            Focus()
            p_mouseOrigin = p_event.Location
            p_panOrigin = New PointF(p_panX, p_panY)
            If p_event.Button = MouseButtons.Left AndAlso (ModifierKeys And Keys.Control) = Keys.Control Then
                ToggleSelection(ElementAt(PagePoint(p_event.Location)))
                Return
            End If
            If p_event.Button = MouseButtons.Left AndAlso p_selection.Count = 1 AndAlso p_rotationHandle.Contains(p_event.X, p_event.Y) Then
                p_rotationPivot = p_handlePivot
                p_previousPointerAngle = Math.Atan2(p_event.Y - p_rotationPivot.Y, p_event.X - p_rotationPivot.X) * 180.0 / Math.PI
                p_rotationAngle = p_selected.RotationDegrees
                p_rotating = True
                p_dragging = False
                p_panning = False
                Capture = True
                Cursor = Cursors.Hand
                Return
            End If
            Dim p_corner As Integer = If(p_event.Button = MouseButtons.Left AndAlso p_selection.Count = 1, ResizeHandleAt(p_event.Location), -1)
            If p_corner >= 0 Then
                p_resizeCorner = p_corner
                p_resizeStartBounds = p_selectedBounds
                p_resizeAnchor = OutputCorner(p_resizeStartBounds, (p_corner + 2) Mod 4, p_selected.RotationDegrees)
                p_resizePosition = New PointF(p_selected.X, p_selected.Y)
                Dim p_text As KBotGraphicText = TryCast(p_selected, KBotGraphicText)
                p_resizeFontSize = If(p_text Is Nothing, 0.0F, p_text.FontSize)
                p_resizing = True
                Capture = True
                Cursor = ResizeCursor(p_corner)
                Return
            End If
            If p_event.Button = MouseButtons.Left Then
                Dim p_hit As KBotGraphicElement = ElementAt(PagePoint(p_event.Location))
                If p_hit Is Nothing OrElse Not p_selection.Contains(p_hit) Then SelectElement(p_hit)
            End If
            p_dragging = p_event.Button = MouseButtons.Left AndAlso p_selected IsNot Nothing
            p_panning = Not p_dragging
            If p_dragging Then
                p_dragOrigins.Clear()
                For Each p_element As KBotGraphicElement In p_selection
                    p_dragOrigins.Add(p_element, New PointF(p_element.X, p_element.Y))
                Next
            End If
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
            If p_rotating AndAlso p_selected IsNot Nothing Then
                RotateSelection(p_event.Location)
            ElseIf p_resizing AndAlso p_selected IsNot Nothing Then
                ResizeSelection(p_event.Location)
            ElseIf p_dragging AndAlso p_selected IsNot Nothing Then
                Dim p_dx As Single = (p_event.X - p_mouseOrigin.X) / p_scale
                Dim p_dy As Single = (p_event.Y - p_mouseOrigin.Y) / (p_scale * p_layout.VerticalScale)
                If p_dragOrigins.Count = 1 Then
                    Dim p_origin As PointF = p_dragOrigins(p_selected)
                    p_selected.X = CSng(Math.Round(p_origin.X + p_dx, 1))
                    p_selected.Y = CSng(Math.Round(p_origin.Y + p_dy, 1))
                Else
                    p_dx = CSng(Math.Round(p_dx, 1))
                    p_dy = CSng(Math.Round(p_dy, 1))
                    For Each p_origin As KeyValuePair(Of KBotGraphicElement, PointF) In p_dragOrigins
                        p_origin.Key.X = p_origin.Value.X + p_dx
                        p_origin.Key.Y = p_origin.Value.Y + p_dy
                    Next
                End If
                NotifySelectionMoved()
            ElseIf p_panning Then
                p_fit = False
                p_panX = p_panOrigin.X + p_event.X - p_mouseOrigin.X
                p_panY = p_panOrigin.Y + p_event.Y - p_mouseOrigin.Y
                Invalidate()
            Else
                Dim p_corner As Integer = If(p_selected IsNot Nothing, ResizeHandleAt(p_event.Location), -1)
                If p_selected IsNot Nothing AndAlso p_rotationHandle.Contains(p_event.X, p_event.Y) Then
                    Cursor = Cursors.Hand
                ElseIf p_corner >= 0 Then
                    Cursor = ResizeCursor(p_corner)
                Else
                    Cursor = Cursors.Default
                End If
            End If
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.OnMouseMove", p_error)
        End Try
    End Sub

    Private Function ResizeCursor(p_corner As Integer) As Cursor
        If TypeOf p_selected Is KBotGraphicLine Then Return Cursors.SizeWE
        Return If(p_corner Mod 2 = 0, Cursors.SizeNWSE, Cursors.SizeNESW)
    End Function

    Private Function OutputCorner(p_bounds As RectangleF, p_corner As Integer, p_angle As Single) As PointF
        Dim p_verticalScale As Single = p_layout.VerticalScale
        Dim p_centerX As Double = p_bounds.Left + p_bounds.Width / 2.0F
        Dim p_centerY As Double = (p_bounds.Top + p_bounds.Height / 2.0F) * p_verticalScale
        Dim p_x As Double = If(p_corner = 0 OrElse p_corner = 3, p_bounds.Left, p_bounds.Right) - p_centerX
        Dim p_y As Double = If(p_corner = 0 OrElse p_corner = 1, p_bounds.Top, p_bounds.Bottom) * p_verticalScale - p_centerY
        Dim p_radians As Double = p_angle * Math.PI / 180.0
        Return New PointF(CSng(p_centerX + p_x * Math.Cos(p_radians) - p_y * Math.Sin(p_radians)),
                          CSng(p_centerY + p_x * Math.Sin(p_radians) + p_y * Math.Cos(p_radians)))
    End Function

    Private Sub ResizeSelection(p_point As Point)
        Dim p_element As KBotGraphicElement = p_selected
        If p_element Is Nothing Then Return
        Dim p_box As KBotGraphicBoxElement = TryCast(p_element, KBotGraphicBoxElement)
        Dim p_line As KBotGraphicLine = TryCast(p_element, KBotGraphicLine)
        Dim p_text As KBotGraphicText = TryCast(p_element, KBotGraphicText)
        Dim p_previousPosition As New PointF(p_element.X, p_element.Y)
        Dim p_previousWidth As Single = If(p_box IsNot Nothing, p_box.Width, If(p_line IsNot Nothing, p_line.Length, 0.0F))
        Dim p_previousHeight As Single = If(p_box IsNot Nothing, p_box.Height, 0.0F)
        Dim p_previousFontSize As Single = If(p_text IsNot Nothing, p_text.FontSize, 0.0F)
        Dim p_applied As Boolean = False
        Try
            Dim p_verticalScale As Single = p_layout.VerticalScale
            Dim p_radians As Double = p_element.RotationDegrees * Math.PI / 180.0
            Dim p_dx As Double = p_point.X - p_mouseOrigin.X
            Dim p_dy As Double = p_point.Y - p_mouseOrigin.Y
            Dim p_localX As Double = (p_dx * Math.Cos(p_radians) + p_dy * Math.Sin(p_radians)) / p_scale
            Dim p_localY As Double = (-p_dx * Math.Sin(p_radians) + p_dy * Math.Cos(p_radians)) / (p_scale * p_verticalScale)
            Dim p_signX As Integer = If(p_resizeCorner = 0 OrElse p_resizeCorner = 3, -1, 1)
            Dim p_signY As Integer = If(p_resizeCorner = 0 OrElse p_resizeCorner = 1, -1, 1)
            Dim p_width As Double = p_resizeStartBounds.Width + p_signX * p_localX
            Dim p_height As Double = p_resizeStartBounds.Height + p_signY * p_localY

            If p_box IsNot Nothing Then
                p_box.Width = CSng(Math.Round(p_width, 1))
                p_box.Height = CSng(Math.Round(p_height, 1))
            ElseIf p_line IsNot Nothing Then
                p_line.Length = CSng(Math.Round(p_width, 1))
            ElseIf p_text IsNot Nothing Then
                Dim p_startWidth As Double = p_resizeStartBounds.Width
                Dim p_startHeight As Double = p_resizeStartBounds.Height * p_verticalScale
                Dim p_denominator As Double = p_startWidth * p_startWidth + p_startHeight * p_startHeight
                If p_denominator <= 0 Then Return
                Dim p_factor As Double = (p_startWidth * p_width + p_startHeight * p_height * p_verticalScale) / p_denominator
                p_text.FontSize = CSng(Math.Round(p_resizeFontSize * p_factor, 1))
            Else
                Return
            End If

            p_element.X = p_resizePosition.X
            p_element.Y = p_resizePosition.Y
            Dim p_path As GraphicsPath = Nothing
            Dim p_bounds As RectangleF
            If p_layout.CreateElementPath(p_element, p_path, p_bounds).Length <> 0 Then Return
            Using p_path
                If p_path.PointCount = 0 Then Return
                Dim p_anchor As PointF = OutputCorner(p_bounds, (p_resizeCorner + 2) Mod 4, p_element.RotationDegrees)
                p_element.X += p_resizeAnchor.X - p_anchor.X
                p_element.Y += (p_resizeAnchor.Y - p_anchor.Y) / p_verticalScale
            End Using
            p_applied = True
            Invalidate()
            RaiseEvent ElementResized(p_element)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ResizeSelection", p_error)
        Finally
            If Not p_applied Then
                Try
                    p_element.X = p_previousPosition.X
                    p_element.Y = p_previousPosition.Y
                    If p_box IsNot Nothing Then
                        p_box.Width = p_previousWidth
                        p_box.Height = p_previousHeight
                    ElseIf p_line IsNot Nothing Then
                        p_line.Length = p_previousWidth
                    ElseIf p_text IsNot Nothing Then
                        p_text.FontSize = p_previousFontSize
                    End If
                    Invalidate()
                Catch p_restoreError As Exception
                    If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ResizeSelection.Restore", p_restoreError)
                End Try
            End If
        End Try
    End Sub

    Private Sub RotateSelection(p_point As Point)
        Try
            Dim p_dx As Double = p_point.X - p_rotationPivot.X
            Dim p_dy As Double = p_point.Y - p_rotationPivot.Y
            If p_dx * p_dx + p_dy * p_dy < 4.0 Then Return
            Dim p_pointerAngle As Double = Math.Atan2(p_dy, p_dx) * 180.0 / Math.PI
            Dim p_delta As Double = p_pointerAngle - p_previousPointerAngle
            If p_delta > 180.0 Then
                p_delta -= 360.0
            ElseIf p_delta < -180.0 Then
                p_delta += 360.0
            End If
            p_previousPointerAngle = p_pointerAngle
            p_rotationAngle += p_delta
            Dim p_previousDegrees As Single = p_selected.RotationDegrees
            p_selected.RotationDegrees = CSng(Math.Round(p_rotationAngle, 1))
            If p_selected.RotationDegrees = p_previousDegrees Then Return
            Invalidate()
            RaiseEvent ElementRotated(p_selected)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.RotateSelection", p_error)
        End Try
    End Sub

    Protected Overrides Sub OnMouseUp(p_event As MouseEventArgs)
        Try
            MyBase.OnMouseUp(p_event)
            If p_event.Button = MouseButtons.Right AndAlso ClientRectangle.Contains(p_event.Location) AndAlso
               Not (p_dragging OrElse p_panning OrElse p_rotating OrElse p_resizing) AndAlso p_layout IsNot Nothing Then
                Dim p_pagePoint As PointF = PagePoint(p_event.Location)
                Dim p_element As KBotGraphicElement = Nothing
                If p_pagePoint.X >= 0 AndAlso p_pagePoint.X <= p_layout.CanvasWidth AndAlso
                   p_pagePoint.Y >= 0 AndAlso p_pagePoint.Y <= p_layout.CanvasHeight Then
                    p_element = ElementAt(p_pagePoint)
                End If
                Focus()
                If p_element Is Nothing OrElse Not p_selection.Contains(p_element) Then SelectElement(p_element)
                RaiseEvent ContextRequested(p_element, PointToScreen(p_event.Location), p_pagePoint)
            End If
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
            Dim p_wasEditing As Boolean = p_dragging OrElse p_rotating OrElse p_resizing
            p_dragging = False
            p_panning = False
            p_rotating = False
            p_resizing = False
            p_dragOrigins.Clear()
            If p_wasEditing Then RaiseEvent EditCompleted()
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.FinishPointerEdit", p_error)
        End Try
    End Sub

    Protected Overrides Sub OnMouseWheel(p_event As MouseEventArgs)
        Try
            MyBase.OnMouseWheel(p_event)
            If p_dragging OrElse p_panning OrElse p_rotating OrElse p_resizing Then Return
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
