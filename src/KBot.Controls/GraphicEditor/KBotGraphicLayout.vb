Option Strict On
Imports System.ComponentModel
Imports System.Collections.Generic
Imports System.Globalization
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
    Public Property AdditionalElements As List(Of KBotGraphicElement) = New List(Of KBotGraphicElement)()

    <JsonIgnore>
    Public ReadOnly Property AllElements As IEnumerable(Of KBotGraphicElement)
        Get
            Return Enumerable.Repeat(Of KBotGraphicElement)(Triangle, 1).Concat(Texts).Concat(AdditionalElements)
        End Get
    End Property

    <JsonIgnore>
    Public ReadOnly Property Elements As IEnumerable(Of KBotGraphicElement)
        Get
            Return AllElements.Where(Function(p_element) Not p_element.IsDeleted)
        End Get
    End Property

    ''' <summary>Returns the element's path in drawing coordinates, with rotation measured on the output page.</summary>
    Public Function CreateElementPath(p_element As KBotGraphicElement, ByRef p_path As GraphicsPath) As String
        Dim p_unrotatedBounds As RectangleF
        Return CreateElementPath(p_element, p_path, p_unrotatedBounds)
    End Function

    ''' <summary>Also returns the original bounds, which determine the rotation pivot and handle.</summary>
    Public Function CreateElementPath(p_element As KBotGraphicElement, ByRef p_path As GraphicsPath, ByRef p_unrotatedBounds As RectangleF) As String
        Try
            p_unrotatedBounds = RectangleF.Empty
            If p_element Is Nothing Then Return "Elementul grafic nu este disponibil."
            Dim p_message As String = p_element.CreatePath(p_path)
            If p_message.Length <> 0 Then Return p_message
            If p_path Is Nothing Then Return "Conturul elementului grafic nu este disponibil."
            If p_path.PointCount = 0 Then Return String.Empty
            p_unrotatedBounds = p_path.GetBounds()
            If p_element.RotationDegrees = 0 Then Return String.Empty

            Dim p_verticalScale As Single = VerticalScale
            If Not Single.IsFinite(p_verticalScale) OrElse p_verticalScale <= 0 Then
                p_path.Dispose()
                p_path = Nothing
                Return "Raportul machetei nu permite rotirea elementului."
            End If
            Dim p_center As New PointF(p_unrotatedBounds.Left + p_unrotatedBounds.Width / 2.0F,
                                       (p_unrotatedBounds.Top + p_unrotatedBounds.Height / 2.0F) * p_verticalScale)
            Using p_matrix As New Matrix()
                ' Rotate in output space, then return to the canonical coordinates of the editor and PDF writer.
                p_matrix.Scale(1.0F, p_verticalScale, MatrixOrder.Append)
                p_matrix.RotateAt(p_element.RotationDegrees, p_center, MatrixOrder.Append)
                p_matrix.Scale(1.0F, 1.0F / p_verticalScale, MatrixOrder.Append)
                p_path.Transform(p_matrix)
            End Using
            Return String.Empty
        Catch p_error As Exception
            GlobalErrorLog.Write("KBotGraphicLayout.CreateElementPath", p_error)
            Try
                p_path?.Dispose()
            Catch p_cleanupError As Exception
                GlobalErrorLog.Write("KBotGraphicLayout.CreateElementPath.Dispose", p_cleanupError)
            Finally
                p_path = Nothing
                p_unrotatedBounds = RectangleF.Empty
            End Try
            Return p_error.Message
        End Try
    End Function
End Class

<JsonPolymorphic(TypeDiscriminatorPropertyName:="kind"),
 JsonDerivedType(GetType(KBotGraphicText), "text"),
 JsonDerivedType(GetType(KBotGraphicTriangle), "triangle"),
 JsonDerivedType(GetType(KBotGraphicLine), "line"),
 JsonDerivedType(GetType(KBotGraphicCircle), "circle")>
Public MustInherit Class KBotGraphicElement
    Private p_x As Single
    Private p_y As Single
    Private p_rotationDegrees As Single
    <Browsable(False)>
    Public Property Key As String = String.Empty
    <Browsable(False)>
    Public Property Caption As String = String.Empty
    <Browsable(False)>
    Public Property IsDeleted As Boolean

    <Category("Poziție"), DisplayName("X (pt)"), Description("Poziția față de marginea stângă.")>
    Public Property X As Single
        Get
            Return p_x
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_x = Math.Clamp(p_value, -10000.0F, 10000.0F)
        End Set
    End Property
    <Category("Poziție"), DisplayName("Y (pt)"), Description("Poziția față de marginea superioară.")>
    Public Property Y As Single
        Get
            Return p_y
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_y = Math.Clamp(p_value, -10000.0F, 10000.0F)
        End Set
    End Property

    <Category("Poziție"), DisplayName("Unghi (°)"), Description("Rotația în jurul centrului elementului. Unghiurile pozitive rotesc în sens orar."), DefaultValue(0.0F)>
    Public Property RotationDegrees As Single
        Get
            Return p_rotationDegrees
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_rotationDegrees = CSng(p_value Mod 360.0F)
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

    ''' <summary>The unrotated outline in the canonical drawing coordinates.</summary>
    Public MustOverride Function CreatePath(ByRef p_path As GraphicsPath) As String

    Public Overrides Function ToString() As String
        Return Caption
    End Function
End Class

Public MustInherit Class KBotGraphicStrokedElement
    Inherits KBotGraphicElement

    Private p_stroke As Single = 1.15F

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
            AppendPath(p_path)
            Return String.Empty
        Catch p_error As Exception
            GlobalErrorLog.Write(Me.GetType().Name & ".CreatePath", p_error)
            Try
                p_path?.Dispose()
            Catch p_cleanupError As Exception
                GlobalErrorLog.Write(Me.GetType().Name & ".CreatePath.Dispose", p_cleanupError)
            Finally
                p_path = Nothing
            End Try
            Return p_error.Message
        End Try
    End Function

    Protected MustOverride Sub AppendPath(p_path As GraphicsPath)
End Class

Public MustInherit Class KBotGraphicBoxElement
    Inherits KBotGraphicStrokedElement

    Private p_width As Single = 60.0F
    Private p_height As Single = 38.0F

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

End Class

Public NotInheritable Class KBotGraphicTriangle
    Inherits KBotGraphicBoxElement

    Protected Overrides Sub AppendPath(p_path As GraphicsPath)
        p_path.AddPolygon({New PointF(X, Y + Height), New PointF(X + Width / 2.0F, Y), New PointF(X + Width, Y + Height)})
    End Sub
End Class

Public NotInheritable Class KBotGraphicCircle
    Inherits KBotGraphicBoxElement

    Protected Overrides Sub AppendPath(p_path As GraphicsPath)
        p_path.AddEllipse(X, Y, Width, Height)
    End Sub
End Class

Public NotInheritable Class KBotGraphicLine
    Inherits KBotGraphicStrokedElement

    Private p_length As Single = 20.0F

    <Category("Dimensiuni"), DisplayName("Lungime (pt)")>
    Public Property Length As Single
        Get
            Return p_length
        End Get
        Set(p_value As Single)
            If Single.IsFinite(p_value) Then p_length = Math.Clamp(p_value, 0.1F, 10000.0F)
        End Set
    End Property

    Protected Overrides Sub AppendPath(p_path As GraphicsPath)
        p_path.AddLine(X, Y, X + Length, Y)
    End Sub
End Class

Public Enum KBotGraphicTextAlignment
    Left = 0
    Center = 1
    Right = 2
End Enum

Public Enum KBotGraphicTextField
    Unspecified = 0
    UnitName = 1
    SignerName = 2
    SealNumber = 3
End Enum

Public NotInheritable Class KBotGraphicTextFieldConverter
    Inherits EnumConverter

    Public Sub New(p_type As Type)
        MyBase.New(p_type)
    End Sub

    Public Overrides Function GetStandardValues(p_context As ITypeDescriptorContext) As StandardValuesCollection
        Return New StandardValuesCollection(New KBotGraphicTextField() {
            KBotGraphicTextField.UnitName, KBotGraphicTextField.SignerName, KBotGraphicTextField.SealNumber})
    End Function

    Public Overrides Function ConvertTo(p_context As ITypeDescriptorContext, p_culture As CultureInfo,
                                        p_value As Object, p_destinationType As Type) As Object
        Try
            If p_destinationType Is GetType(String) AndAlso TypeOf p_value Is KBotGraphicTextField Then
                Select Case DirectCast(p_value, KBotGraphicTextField)
                    Case KBotGraphicTextField.UnitName : Return "Numele unității"
                    Case KBotGraphicTextField.SignerName : Return "Numele semnatarului"
                    Case KBotGraphicTextField.SealNumber : Return "Numărul ștampilei"
                    Case Else : Return String.Empty
                End Select
            End If
            Return MyBase.ConvertTo(p_context, p_culture, p_value, p_destinationType)
        Catch p_error As Exception
            GlobalErrorLog.Write("KBotGraphicTextFieldConverter.ConvertTo", p_error)
            Return If(p_destinationType Is GetType(String), String.Empty, Nothing)
        End Try
    End Function

    Public Overrides Function ConvertFrom(p_context As ITypeDescriptorContext, p_culture As CultureInfo, p_value As Object) As Object
        Try
            If TypeOf p_value Is String Then
                Select Case CStr(p_value)
                    Case "Numele unității" : Return KBotGraphicTextField.UnitName
                    Case "Numele semnatarului" : Return KBotGraphicTextField.SignerName
                    Case "Numărul ștampilei" : Return KBotGraphicTextField.SealNumber
                End Select
            End If
            Return MyBase.ConvertFrom(p_context, p_culture, p_value)
        Catch p_error As Exception
            GlobalErrorLog.Write("KBotGraphicTextFieldConverter.ConvertFrom", p_error)
            Dim p_text As KBotGraphicText = If(p_context Is Nothing, Nothing, TryCast(p_context.Instance, KBotGraphicText))
            Return If(p_text Is Nothing, KBotGraphicTextField.UnitName, p_text.AutomaticField)
        End Try
    End Function
End Class

<TypeDescriptionProvider(GetType(KBotGraphicTextDescriptionProvider))>
Public NotInheritable Class KBotGraphicText
    Inherits KBotGraphicElement

    Private p_fontSize As Single = 8.4F
    Private p_automaticText As String

    <Browsable(False)>
    Public Property CustomText As String

    <Browsable(False)>
    Public Property AutomaticTextEnabled As Boolean

    <Category("Text"), DisplayName("Text"), Description("Textul afisat in control"), JsonIgnore>
    Public Property Text As String
        Get
            Return If(AutomaticTextEnabled, If(p_automaticText, String.Empty), If(CustomText, String.Empty))
        End Get
        Set(p_value As String)
            CustomText = If(p_value, String.Empty)
            AutomaticTextEnabled = False
        End Set
    End Property

    <Category("Text"), DisplayName("Text automat"), Description("Activ - preia textul din campul de mai jos / Inactiv - textul configurat manual in proprietatea 'Text'"),
     RefreshProperties(RefreshProperties.All), JsonIgnore>
    Public Property UseAutomaticText As Boolean
        Get
            Return AutomaticTextEnabled
        End Get
        Set(p_value As Boolean)
            If Not p_value AndAlso CustomText Is Nothing Then CustomText = If(p_automaticText, String.Empty)
            AutomaticTextEnabled = p_value
        End Set
    End Property

    <Category("Text"), DisplayName("Tip câmp automat"), Description("Câmpul preluat când Text automat este activ."),
     TypeConverter(GetType(KBotGraphicTextFieldConverter))>
    Public Property AutomaticField As KBotGraphicTextField

    Public Sub SetAutomaticText(p_value As String)
        p_automaticText = If(p_value, String.Empty)
    End Sub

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
            If String.IsNullOrWhiteSpace(Text) Then Return String.Empty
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
