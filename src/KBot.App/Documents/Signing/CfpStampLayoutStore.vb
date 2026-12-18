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

    Public Shared Function Load() As KBotGraphicLayout
        Try
            SyncLock p_gate
                Dim p_file As String = Path.Combine(SetariFoldere.DirectorSetari(), p_fileName)
                If File.Exists(p_file) Then
                    Dim p_layout As KBotGraphicLayout = DeserializeLayout(File.ReadAllText(p_file))
                    Dim p_requiredKeys As String() = If(p_layout IsNot Nothing AndAlso p_layout.HasCompanionArea,
                                                        New String() {"number", "institution", "approved", "cfp", "cfp2"},
                                                        New String() {"number", "institution", "holder", "approved", "cfp"})
                    If p_layout IsNot Nothing AndAlso p_layout.Triangle IsNot Nothing AndAlso p_layout.Texts IsNot Nothing AndAlso
                       Single.IsFinite(p_layout.CanvasWidth) AndAlso Single.IsFinite(p_layout.CanvasHeight) AndAlso
                       p_layout.CanvasWidth > 0 AndAlso p_layout.CanvasHeight > 0 AndAlso p_layout.Texts.Count = p_requiredKeys.Length AndAlso
                       Not p_layout.Texts.Any(Function(p_text) p_text Is Nothing) AndAlso
                       p_requiredKeys.All(Function(p_key) p_layout.Texts.Where(Function(p_text) p_text.Key = p_key).Count() = 1) Then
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
        Return CfpStampPdf.DefaultLayout()
    End Function

    Public Shared Function Save(p_layout As KBotGraphicLayout) As String
        If p_layout Is Nothing Then Return "Macheta CFP nu este disponibilă."
        Dim p_temp As String = Nothing
        Try
            Dim p_snapshot As String = SerializeLayout(p_layout)
            If p_snapshot Is Nothing Then Return "Macheta CFP nu a putut fi serializată."
            SyncLock p_gate
                Dim p_directory As String = SetariFoldere.DirectorSetari()
                Directory.CreateDirectory(p_directory)
                Dim p_file As String = Path.Combine(p_directory, p_fileName)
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
