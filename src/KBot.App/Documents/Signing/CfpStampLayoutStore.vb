Option Strict On
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Text.Json
Imports KBot.Common
Imports KBot.Controls

''' <summary>ADB0-08. Local reusable CFP drawing template. Text values come from the form.</summary>
Friend NotInheritable Class CfpStampLayoutStore
    Private Const p_fileName As String = "cfp_stamp_layout.json"
    Private Shared ReadOnly p_gate As New Object()
    Private Shared ReadOnly p_json As New JsonSerializerOptions With {.WriteIndented = True, .PropertyNameCaseInsensitive = True}

    Private Sub New()
    End Sub

    Public Shared Function SerializeLayout(p_layout As KBotGraphicLayout) As String
        Try
            If p_layout Is Nothing Then Return Nothing
            Return JsonSerializer.Serialize(p_layout, p_json)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampLayoutStore.SerializeLayout", p_error)
            Return Nothing
        End Try
    End Function

    Public Shared Function DeserializeLayout(p_snapshot As String) As KBotGraphicLayout
        Try
            If String.IsNullOrWhiteSpace(p_snapshot) Then Return Nothing
            Return JsonSerializer.Deserialize(Of KBotGraphicLayout)(p_snapshot, p_json)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampLayoutStore.DeserializeLayout", p_error)
            Return Nothing
        End Try
    End Function

    Public Shared Function SerializeElement(p_element As KBotGraphicElement) As String
        Try
            If p_element Is Nothing OrElse p_element.IsDeleted Then Return Nothing
            Return JsonSerializer.Serialize(Of KBotGraphicElement)(p_element, p_json)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampLayoutStore.SerializeElement", p_error)
            Return Nothing
        End Try
    End Function

    Public Shared Function DeserializeElement(p_snapshot As String) As KBotGraphicElement
        Try
            If String.IsNullOrWhiteSpace(p_snapshot) Then Return Nothing
            Return JsonSerializer.Deserialize(Of KBotGraphicElement)(p_snapshot, p_json)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampLayoutStore.DeserializeElement", p_error)
            Return Nothing
        End Try
    End Function

    ''' <summary>SLICE-PDF01-03: the key of one signature layout (unit, role, holder, variant), ASCII only, safe in a file name.</summary>
    Public Shared Function KeyFor(k_unit As String, k_role As String, k_holder As String, k_variant As Integer) As String
        Return Ascii(k_unit) & "__" & Ascii(k_role) & "__" & Ascii(k_holder) & "__v" & k_variant.ToString(Globalization.CultureInfo.InvariantCulture)
    End Function

    Private Shared Function Ascii(k_text As String) As String
        Dim k_built As New StringBuilder()
        For Each k_char As Char In If(k_text, String.Empty).Trim().Normalize(NormalizationForm.FormD)
            If Globalization.CharUnicodeInfo.GetUnicodeCategory(k_char) = Globalization.UnicodeCategory.NonSpacingMark Then Continue For
            k_built.Append(If(k_char < ChrW(128) AndAlso Char.IsLetterOrDigit(k_char), k_char, "_"c))
        Next
        Return If(k_built.Length = 0, "_", k_built.ToString())
    End Function

    Private Shared Function FileFor(k_key As String) As String
        Dim k_name As String = If(String.IsNullOrEmpty(k_key), p_fileName, "cfp_stamp_layout_" & k_key & ".json")
        Return Path.Combine(SetariFoldere.DirectorSetari(), k_name)
    End Function

    Public Shared Function Load(Optional k_key As String = "", Optional k_withSignature As Boolean = False) As KBotGraphicLayout
        Try
            SyncLock p_gate
                Dim p_file As String = FileFor(k_key)
                If File.Exists(p_file) Then
                    Dim p_layout As KBotGraphicLayout = DeserializeLayout(File.ReadAllText(p_file))
                    Dim p_requiredKeys As String() = If(p_layout IsNot Nothing AndAlso p_layout.HasCompanionArea,
                                                        New String() {"number", "institution", "approved", "cfp", "cfp2"},
                                                        New String() {"number", "institution", "holder", "approved", "cfp"})
                    If p_layout IsNot Nothing AndAlso p_layout.Triangle IsNot Nothing AndAlso p_layout.Texts IsNot Nothing AndAlso
                       p_layout.AdditionalElements IsNot Nothing AndAlso Not p_layout.AdditionalElements.Any(Function(p_element) p_element Is Nothing) AndAlso
                       Single.IsFinite(p_layout.CanvasWidth) AndAlso Single.IsFinite(p_layout.CanvasHeight) AndAlso
                       p_layout.CanvasWidth > 0 AndAlso p_layout.CanvasHeight > 0 AndAlso p_layout.Texts.Count = p_requiredKeys.Length AndAlso
                       Not p_layout.Texts.Any(Function(p_text) p_text Is Nothing) AndAlso
                       p_requiredKeys.All(Function(p_key) p_layout.Texts.Where(Function(p_text) p_text.Key = p_key).Count() = 1) AndAlso
                       p_layout.AdditionalElements.All(Function(p_element) Not String.IsNullOrWhiteSpace(p_element.Key)) AndAlso
                       p_layout.AllElements.Select(Function(p_element) p_element.Key).Distinct(StringComparer.Ordinal).Count() = p_layout.AllElements.Count() Then
                        If Not p_layout.TargetAspectRatio.HasValue OrElse Not Single.IsFinite(p_layout.TargetAspectRatio.Value) OrElse
                           p_layout.TargetAspectRatio.Value < CfpStampPdf.p_minimumAspectRatio OrElse p_layout.TargetAspectRatio.Value > CfpStampPdf.p_maximumAspectRatio Then
                            p_layout.TargetAspectRatio = CfpStampPdf.p_defaultAspectRatio
                        End If
                        Return p_layout
                    End If
                End If
            End SyncLock
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampLayoutStore.Load", p_error)
        End Try
        Return CfpStampPdf.DefaultLayout(k_withSignature)
    End Function

    Public Shared Function Save(p_layout As KBotGraphicLayout, Optional k_key As String = "") As String
        If p_layout Is Nothing Then Return "Macheta CFP nu este disponibilă."
        Dim p_temp As String = Nothing
        Try
            Dim p_snapshot As String = SerializeLayout(p_layout)
            If p_snapshot Is Nothing Then Return "Macheta CFP nu a putut fi serializată."
            SyncLock p_gate
                Dim p_directory As String = SetariFoldere.DirectorSetari()
                Directory.CreateDirectory(p_directory)
                Dim p_file As String = FileFor(k_key)
                p_temp = p_file & "." & Guid.NewGuid().ToString("N") & ".tmp"
                File.WriteAllText(p_temp, p_snapshot, New UTF8Encoding(False))
                File.Move(p_temp, p_file, overwrite:=True)
            End SyncLock
            Return String.Empty
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampLayoutStore.Save", p_error)
            Return p_error.Message
        Finally
            Try
                If p_temp IsNot Nothing AndAlso File.Exists(p_temp) Then File.Delete(p_temp)
            Catch p_error As Exception
                GlobalErrorLog.Write("CfpStampLayoutStore.Save cleanup", p_error)
            End Try
        End Try
    End Function
End Class
