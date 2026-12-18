Option Strict On
Imports System.ComponentModel
Imports System.Collections.Generic
Imports System.Linq
Imports System.Drawing.Drawing2D
Imports System.Text.Json.Serialization

''' <summary>ADB0-08. Vector drawing geometry measured in PDF points, with the origin at the top left.</summary>
Public NotInheritable Class KBotGraphicLayout
    Public Property CanvasWidth As Single = 250.0F
    Public Property CanvasHeight As Single = 40.0F
    ' When present, a second area of equal width is reserved for content rendered by the host.
    Public Property HasCompanionArea As Boolean
    ' Optional output aspect ratio. The element coordinates remain in the original drawing space.
    Public Property TargetAspectRatio As Single?

    <JsonIgnore>
    Public ReadOnly Property PreviewWidth As Single
        Get
            Return CanvasWidth * If(HasCompanionArea, 2.0F, 1.0F)
        End Get
    End Property

    <JsonIgnore>
    Public ReadOnly Property OutputHeight As Single
        Get
            If TargetAspectRatio.HasValue AndAlso Single.IsFinite(TargetAspectRatio.Value) AndAlso TargetAspectRatio.Value > 0 Then
                Return PreviewWidth / TargetAspectRatio.Value
            End If
            Return CanvasHeight
        End Get
    End Property

    <JsonIgnore>
    Public ReadOnly Property VerticalScale As Single
        Get
            Return OutputHeight / CanvasHeight
        End Get
    End Property

    Public Property Triangle As KBotGraphicTriangle = New KBotGraphicTriangle()
    Public Property Texts As List(Of KBotGraphicText) = New List(Of KBotGraphicText)()

    <JsonIgnore>
    Public ReadOnly Property Elements As IEnumerable(Of KBotGraphicElement)
        Get
            Return Enumerable.Repeat(Of KBotGraphicElement)(Triangle, 1).Concat(Texts)
        End Get
    End Property
End Class

Public MustInherit Class KBotGraphicElement
    Private p_x As Single
    Private p_y As Single
    <Browsable(False)>
    Public Property Key As String = String.Empty
    <Browsable(False)>
    Public Property Caption As String = String.Empty

    <Category("Poziție"), DisplayName("X (pt)"), Description("Poziția față de marginea stângă. Pentru text, punctul de aliniere.")>
    Public Property X As Single
        Get
            Return p_x
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_x = Math.Clamp(p_value, -10000.0F, 10000.0F)
        End Set
    End Property
    <Category("Poziție"), DisplayName("Y (pt)"), Description("Poziția față de marginea superioară. Pentru text, linia de bază.")>
    Public Property Y As Single
        Get
            Return p_y
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_y = Math.Clamp(p_value, -10000.0F, 10000.0F)
        End Set
    End Property

    <Browsable(False)>
    Public Property ColorArgb As Integer = Color.Black.ToArgb()

    <Category("Aspect"), DisplayName("Culoare"), JsonIgnore>
    Public Property InkColor As Color
        Get
            Return Color.FromArgb(ColorArgb)
        End Get
        Set(p_value As Color)
            ColorArgb = p_value.ToArgb()
        End Set
    End Property

    ''' <summary>A path in the very same coordinates used by the control and by PDF export.</summary>
    Public MustOverride Function CreatePath(ByRef p_path As GraphicsPath) As String

    Public Overrides Function ToString() As String
        Return Caption
    End Function
End Class

Public NotInheritable Class KBotGraphicTriangle
    Inherits KBotGraphicElement

    Private p_width As Single = 60.0F
    Private p_height As Single = 38.0F
    Private p_stroke As Single = 1.15F

    <Category("Dimensiuni"), DisplayName("Lățime (pt)")>
    Public Property Width As Single
        Get
            Return p_width
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_width = Math.Clamp(p_value, 0.1F, 10000.0F)
        End Set
    End Property

    <Category("Dimensiuni"), DisplayName("Înălțime (pt)")>
    Public Property Height As Single
        Get
            Return p_height
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_height = Math.Clamp(p_value, 0.1F, 10000.0F)
        End Set
    End Property

    <Category("Aspect"), DisplayName("Grosime contur (pt)")>
    Public Property StrokeWidth As Single
        Get
            Return p_stroke
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_stroke = Math.Clamp(p_value, 0.05F, 100.0F)
        End Set
    End Property

    Public Overrides Function CreatePath(ByRef p_path As GraphicsPath) As String
        Try
            p_path = New GraphicsPath()
            p_path.AddPolygon({New PointF(X, Y + Height), New PointF(X + Width / 2.0F, Y), New PointF(X + Width, Y + Height)})
            Return String.Empty
        Catch p_error As Exception
            GlobalErrorLog.Write("KBotGraphicTriangle.CreatePath", p_error)
            Try
                p_path?.Dispose()
            Catch p_cleanupError As Exception
                GlobalErrorLog.Write("KBotGraphicTriangle.CreatePath.Dispose", p_cleanupError)
            Finally
                p_path = Nothing
            End Try
            Return p_error.Message
        End Try
    End Function
End Class

Public Enum KBotGraphicTextAlignment
    Left = 0
    Center = 1
    Right = 2
End Enum

Public NotInheritable Class KBotGraphicText
    Inherits KBotGraphicElement

    Private p_fontSize As Single = 8.4F

    <Browsable(False), JsonIgnore>
    Public Property Text As String = String.Empty

    <Category("Font"), DisplayName("Familie font"), TypeConverter(GetType(InstalledFontNameConverter))>
    Public Property FontName As String = "Arial"

    <Category("Font"), DisplayName("Mărime (pt)")>
    Public Property FontSize As Single
        Get
            Return p_fontSize
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_fontSize = Math.Clamp(p_value, 1.0F, 500.0F)
        End Set
    End Property

    <Category("Font"), DisplayName("Aldin")>
    Public Property Bold As Boolean = True
    <Category("Font"), DisplayName("Italic")>
    Public Property Italic As Boolean
    <Category("Font"), DisplayName("Subliniere")>
    Public Property Underline As Boolean
    <Category("Poziție"), DisplayName("Aliniere orizontală")>
    Public Property Alignment As KBotGraphicTextAlignment

    Public Overrides Function CreatePath(ByRef p_path As GraphicsPath) As String
        Try
            p_path = New GraphicsPath(FillMode.Winding)
            If String.IsNullOrEmpty(Text) Then Return String.Empty
            If String.IsNullOrWhiteSpace(FontName) Then
                p_path.Dispose()
                p_path = Nothing
                Return "Alegeți familia fontului."
            End If
            Dim p_style As FontStyle = If(Bold, FontStyle.Bold, FontStyle.Regular) Or If(Italic, FontStyle.Italic, FontStyle.Regular)
            Using p_font As New Font(FontName, FontSize, p_style, GraphicsUnit.Pixel)
                If Not String.Equals(p_font.FontFamily.Name, FontName, StringComparison.OrdinalIgnoreCase) OrElse Not p_font.FontFamily.IsStyleAvailable(p_style) Then
                    p_path.Dispose()
                    p_path = Nothing
                    Return $"Fontul «{FontName}» cu stilul ales nu este disponibil."
                End If
                Using p_format As New StringFormat(StringFormat.GenericTypographic)
                    p_path.AddString(Text, p_font.FontFamily, CInt(p_style), FontSize, PointF.Empty, p_format)
                End Using
                If p_path.PointCount = 0 Then
                    p_path.Dispose()
                    p_path = Nothing
                    Return $"Textul nu poate fi desenat cu fontul «{FontName}»."
                End If
                Dim p_bounds As RectangleF = p_path.GetBounds()
                Dim p_ascent As Single = FontSize * p_font.FontFamily.GetCellAscent(p_style) / p_font.FontFamily.GetEmHeight(p_style)
                Dim p_left As Single = X
                Select Case Alignment
                    Case KBotGraphicTextAlignment.Center : p_left -= p_bounds.Width / 2.0F
                    Case KBotGraphicTextAlignment.Right : p_left -= p_bounds.Width
                End Select
                Using p_matrix As New Matrix()
                    p_matrix.Translate(p_left - p_bounds.Left, Y - p_ascent)
                    p_path.Transform(p_matrix)
                End Using
                If Underline Then
                    Dim p_thickness As Single = Math.Max(0.35F, FontSize * 0.05F)
                    p_path.AddRectangle(New RectangleF(p_left, Y + FontSize * 0.077F, p_bounds.Width, p_thickness))
                End If
            End Using
            Return String.Empty
        Catch p_error As Exception
            GlobalErrorLog.Write("KBotGraphicText.CreatePath", p_error)
            Try
                p_path?.Dispose()
            Catch p_cleanupError As Exception
                GlobalErrorLog.Write("KBotGraphicText.CreatePath.Dispose", p_cleanupError)
            Finally
                p_path = Nothing
            End Try
            Return p_error.Message
        End Try
    End Function
End Class
