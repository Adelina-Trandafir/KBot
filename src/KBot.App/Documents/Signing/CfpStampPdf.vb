Option Strict On
Imports System.Collections.Generic
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions
Imports iTextSharp.text.pdf
Imports KBot.Common
Imports KBot.Controls

''' <summary>ADB0-08. Exports the exact vector paths used by the CFP graphic editor.</summary>
Friend NotInheritable Class CfpStampPdf
    Public Const p_defaultAspectRatio As Single = 5.0F
    Public Const p_minimumAspectRatio As Single = 1.0F
    Public Const p_maximumAspectRatio As Single = 20.0F
    Private Shared ReadOnly p_blue As Color = Color.FromArgb(29, 65, 130)

    Private Sub New()
    End Sub

    Public Shared Function ProfileName(p_unitKey As String, p_number As String) As String
        Return $"KBOT CFP - {p_unitKey.Trim()} - {p_number.Trim()}"
    End Function

    Public Shared Function DefaultLayout(Optional p_withSignature As Boolean = False) As KBotGraphicLayout
        If p_withSignature Then
            Return New KBotGraphicLayout With {
                .CanvasWidth = 125.0F, .CanvasHeight = 40.0F, .HasCompanionArea = True, .TargetAspectRatio = p_defaultAspectRatio,
                .Triangle = New KBotGraphicTriangle With {.Key = "triangle", .Caption = "Triunghi", .X = 1, .Y = 1,
                    .Width = 38, .Height = 38, .StrokeWidth = 1.15F, .InkColor = p_blue},
                .Texts = New List(Of KBotGraphicText) From {
                    CreateText("number", "Cifra din triunghi", 20, 34, 13.5F, p_blue, KBotGraphicTextAlignment.Center),
                    CreateText("institution", "Instituția", 43, 8.5F, 6.8F, Color.Black),
                    CreateText("approved", "VIZAT PENTRU", 43, 18, 7.2F, p_blue),
                    CreateText("cfp", "CONTROL FINANCIAR", 43, 27.5F, 7.2F, p_blue),
                    CreateText("cfp2", "PREVENTIV PROPRIU", 43, 37, 7.2F, p_blue)}}
        End If
        Return New KBotGraphicLayout With {
            .CanvasWidth = 250.0F, .CanvasHeight = 40.0F, .TargetAspectRatio = p_defaultAspectRatio,
            .Triangle = New KBotGraphicTriangle With {.Key = "triangle", .Caption = "Triunghi", .X = 1, .Y = 1,
                .Width = 60, .Height = 38, .StrokeWidth = 1.15F, .InkColor = p_blue},
            .Texts = New List(Of KBotGraphicText) From {
                CreateText("number", "Cifra din triunghi", 31, 34, 13.5F, p_blue, KBotGraphicTextAlignment.Center),
                CreateText("institution", "Instituția", 66, 7.2F, 8.4F, Color.Black),
                CreateText("holder", "Titular CFP", 66, 17, 10.4F, p_blue, p_underline:=True),
                CreateText("approved", "VIZAT PENTRU", 66, 26.1F, 8.4F, p_blue),
                CreateText("cfp", "CONTROL FINANCIAR PREVENTIV PROPRIU", 66, 35.3F, 8.4F, p_blue)}}
    End Function

    Private Shared Function CreateText(p_key As String, p_caption As String, p_x As Single, p_y As Single, p_size As Single, p_color As Color,
                                       Optional p_alignment As KBotGraphicTextAlignment = KBotGraphicTextAlignment.Left,
                                       Optional p_underline As Boolean = False) As KBotGraphicText
        Return New KBotGraphicText With {.Key = p_key, .Caption = p_caption, .X = p_x, .Y = p_y, .FontName = "Arial",
                                         .FontSize = p_size, .InkColor = p_color, .Bold = True, .Underline = p_underline, .Alignment = p_alignment}
    End Function

    ''' <summary>Content comes from the current form, while positions and styles come from its layout.</summary>
    Public Shared Sub SetContent(p_layout As KBotGraphicLayout, p_institution As String, p_holder As String, p_number As String, p_showSamples As Boolean)
        Dim p_culture As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")
        Dim p_institutionText As String = Regex.Replace(If(p_institution, "").Trim(), "\s+", " ").ToUpper(p_culture)
        Dim p_holderText As String = Regex.Replace(If(p_holder, "").Trim(), "\s+", " ").ToUpper(p_culture)
        Dim p_numberText As String = If(p_number, "").Trim()
        For Each p_text As KBotGraphicText In p_layout.AllElements.OfType(Of KBotGraphicText)()
            InitializeTextField(p_text, p_layout.HasCompanionArea)
            Select Case p_text.AutomaticField
                Case KBotGraphicTextField.UnitName : p_text.SetAutomaticText(If(p_showSamples AndAlso p_institutionText.Length = 0, "DENUMIREA INSTITUȚIEI", p_institutionText))
                Case KBotGraphicTextField.SignerName : p_text.SetAutomaticText(If(p_showSamples AndAlso p_holderText.Length = 0, "NUME TITULAR CFP", p_holderText))
                Case KBotGraphicTextField.SealNumber : p_text.SetAutomaticText(If(p_showSamples AndAlso p_numberText.Length = 0, "1", p_numberText))
            End Select
        Next
    End Sub

    ''' <summary>Assigns the explicit source and mode when loading a layout made before the source property existed.</summary>
    Private Shared Sub InitializeTextField(p_text As KBotGraphicText, p_withSignature As Boolean)
        If p_text.AutomaticField <> KBotGraphicTextField.Unspecified AndAlso
           [Enum].IsDefined(GetType(KBotGraphicTextField), p_text.AutomaticField) Then Return

        Select Case p_text.Key
            Case "institution"
                p_text.AutomaticField = KBotGraphicTextField.UnitName
                p_text.AutomaticTextEnabled = p_text.CustomText Is Nothing
            Case "holder"
                p_text.AutomaticField = KBotGraphicTextField.SignerName
                p_text.AutomaticTextEnabled = p_text.CustomText Is Nothing
            Case "number"
                p_text.AutomaticField = KBotGraphicTextField.SealNumber
                p_text.AutomaticTextEnabled = p_text.CustomText Is Nothing
            Case Else
                p_text.AutomaticField = KBotGraphicTextField.UnitName
                p_text.AutomaticTextEnabled = False
                If p_text.CustomText IsNot Nothing Then Return
                Select Case p_text.Key
                    Case "approved" : p_text.CustomText = "VIZAT PENTRU"
                    Case "cfp" : p_text.CustomText = If(p_withSignature, "CONTROL FINANCIAR", "CONTROL FINANCIAR PREVENTIV PROPRIU")
                    Case "cfp2" : p_text.CustomText = "PREVENTIV PROPRIU"
                    Case Else : p_text.CustomText = String.Empty
                End Select
        End Select
    End Sub

    Public Shared Function Write(p_path As String, p_layout As KBotGraphicLayout, p_institution As String, p_holder As String, p_number As String) As String
        If p_layout Is Nothing Then Return "Macheta CFP nu este disponibilă."
        If String.IsNullOrWhiteSpace(p_institution) Then Return "Completați denumirea instituției."
        If Not p_layout.HasCompanionArea AndAlso String.IsNullOrWhiteSpace(p_holder) Then Return "Completați numele titularului CFP."
        If String.IsNullOrWhiteSpace(p_number) OrElse p_number.Contains(ControlChars.Cr) OrElse p_number.Contains(ControlChars.Lf) Then
            Return "Completați numărul sigiliului pe un singur rând."
        End If

        Dim p_paths As New List(Of GraphicsPath)()
        Try
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
            SetContent(p_layout, p_institution, p_holder, p_number, False)
            Dim p_elements As List(Of KBotGraphicElement) = p_layout.Elements.ToList()
            If p_elements.Count = 0 Then Return "Macheta CFP nu conține elemente grafice."
            For Each p_element As KBotGraphicElement In p_elements
                Dim p_vector As GraphicsPath = Nothing
                Dim p_message As String = p_layout.CreateElementPath(p_element, p_vector)
                If p_message.Length <> 0 Then Return $"{p_element.Caption}: {p_message}"
                p_paths.Add(p_vector)
                If p_vector.PointCount = 0 Then Continue For
                Dim p_bounds As RectangleF = p_vector.GetBounds()
                Dim p_stroked As KBotGraphicStrokedElement = TryCast(p_element, KBotGraphicStrokedElement)
                If p_stroked IsNot Nothing Then p_bounds.Inflate(p_stroked.StrokeWidth / 2.0F, p_stroked.StrokeWidth / 2.0F)
                If p_bounds.Left < -0.05F OrElse p_bounds.Top < -0.05F OrElse p_bounds.Right > p_layout.CanvasWidth + 0.05F OrElse
                   p_bounds.Bottom > p_layout.CanvasHeight + 0.05F Then
                    Return $"Elementul «{p_element.Caption}» depășește marginea machetei. Ajustați poziția, dimensiunea sau unghiul în editor."
                End If
            Next
            If Not p_paths.Any(Function(p_vector) p_vector.PointCount > 0) Then Return "Macheta CFP nu conține grafică vizibilă."

            Using p_stream As New FileStream(p_path, FileMode.Create, FileAccess.Write, FileShare.None)
                Dim p_document As New iTextSharp.text.Document(New iTextSharp.text.Rectangle(p_layout.CanvasWidth, p_layout.OutputHeight), 0, 0, 0, 0)
                Try
                    Dim p_writer As PdfWriter = PdfWriter.GetInstance(p_document, p_stream)
                    p_document.Open()
                    Dim p_canvas As PdfContentByte = p_writer.DirectContent
                    p_canvas.SaveState()
                    Try
                        ' Match the editor's vertical scaling before Adobe fits the imported page.
                        p_canvas.ConcatCTM(1.0F, 0.0F, 0.0F, p_layout.VerticalScale, 0.0F, 0.0F)
                        For p_index As Integer = 0 To p_elements.Count - 1
                            Dim p_pathMessage As String = WritePath(p_canvas, p_elements(p_index), p_paths(p_index), p_layout.CanvasHeight)
                            If p_pathMessage.Length <> 0 Then Return p_pathMessage
                        Next
                    Finally
                        p_canvas.RestoreState()
                    End Try
                Finally
                    p_document.Close()
                End Try
            End Using
            Return String.Empty
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampPdf.Write", p_error)
            Return p_error.Message
        Finally
            For Each p_vector As GraphicsPath In p_paths
                Try
                    p_vector.Dispose()
                Catch p_cleanupError As Exception
                    GlobalErrorLog.Write("CfpStampPdf.Write.DisposePath", p_cleanupError)
                End Try
            Next
        End Try
    End Function

    ''' <summary>Converts GDI+ outline points to PDF, reversing only the Y axis. No rasterization.</summary>
    Private Shared Function WritePath(p_canvas As PdfContentByte, p_element As KBotGraphicElement, p_path As GraphicsPath, p_height As Single) As String
        Dim p_savedState As Boolean = False
        Dim p_message As String = String.Empty
        Try
            If p_path.PointCount = 0 Then Return String.Empty
            Dim p_ink As Color = p_element.InkColor
            Dim p_color As New iTextSharp.text.BaseColor(p_ink.R, p_ink.G, p_ink.B)
            p_canvas.SaveState()
            p_savedState = True
            p_canvas.SetColorStroke(p_color)
            p_canvas.SetColorFill(p_color)
            If p_ink.A <> 255 Then
                p_canvas.SetGState(New PdfGState With {.StrokeOpacity = p_ink.A / 255.0F, .FillOpacity = p_ink.A / 255.0F})
            End If
            Dim p_points As PointF() = p_path.PathPoints
            Dim p_types As Byte() = p_path.PathTypes
            Dim p_index As Integer = 0
            While p_index < p_points.Length
                Dim p_point As PointF = p_points(p_index)
                Select Case CInt(p_types(p_index)) And CInt(PathPointType.PathTypeMask)
                    Case CInt(PathPointType.Start)
                        p_canvas.MoveTo(p_point.X, p_height - p_point.Y)
                    Case CInt(PathPointType.Line)
                        p_canvas.LineTo(p_point.X, p_height - p_point.Y)
                    Case CInt(PathPointType.Bezier3)
                        Dim p_second As PointF = p_points(p_index + 1)
                        Dim p_end As PointF = p_points(p_index + 2)
                        p_canvas.CurveTo(p_point.X, p_height - p_point.Y, p_second.X, p_height - p_second.Y, p_end.X, p_height - p_end.Y)
                        p_index += 2
                End Select
                If (CInt(p_types(p_index)) And CInt(PathPointType.CloseSubpath)) <> 0 Then p_canvas.ClosePath()
                p_index += 1
            End While
            Dim p_stroked As KBotGraphicStrokedElement = TryCast(p_element, KBotGraphicStrokedElement)
            If p_stroked IsNot Nothing Then
                p_canvas.SetLineWidth(p_stroked.StrokeWidth)
                p_canvas.Stroke()
            Else
                p_canvas.Fill()
            End If
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampPdf.WritePath", p_error)
            p_message = "Elementul «" & p_element.Caption & "» nu a putut fi desenat în PDF: " & p_error.Message
        Finally
            If p_savedState Then
                Try
                    p_canvas.RestoreState()
                Catch p_restoreError As Exception
                    GlobalErrorLog.Write("CfpStampPdf.WritePath.RestoreState", p_restoreError)
                    If p_message.Length = 0 Then p_message = "Starea grafică PDF nu a putut fi restaurată: " & p_restoreError.Message
                End Try
            End If
        End Try
        Return p_message
    End Function
End Class
