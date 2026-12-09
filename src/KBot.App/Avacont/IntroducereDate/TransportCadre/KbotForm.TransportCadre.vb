Option Strict On
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common

Partial Public Class KbotForm
    Friend Const MachetaTransportCadre As String = "transport_cadre"

    Friend Async Function DeschideTransportCadreAsync() As Task
        Dim baza As String = _session.DbName
        Dim subunitate As Integer? = CurrentSubunitId
        Dim an As Integer = _session.An
        ' Slice AV02-16: no subunit (the title bar on «Toate») does not stop the window: it opens, warns and drops the subunit list down.
        If String.IsNullOrWhiteSpace(baza) OrElse (Not subunitate.HasValue AndAlso SubunitChoices().Count = 0) OrElse an < 2000 OrElse an > 9998 Then
            KBotMessage.Show(Me, "Alegeți unitatea, subunitatea și anul de lucru.", "Transport cadre",
                             MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Try
            Dim gate As New ReauthGate(Function(p_actiune) WithReauth(Of Object)(
                Function()
                    If Not String.Equals(_session.DbName, baza, StringComparison.Ordinal) Then
                        Throw New ApiException("Reveniți la unitatea în care ați deschis deconturile.", 409)
                    End If
                    Return p_actiune()
                End Function))
            Using window As New NavetaCadreForm(DirectCast(_apiClient, ApiClient), gate, subunitate, an, capBar, _session)
                Await ShowModalAsync(window, MachetaRef.Create(MachetaTransportCadre)).ConfigureAwait(True)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.DeschideTransportCadre", ex)
            KBotMessage.Show(Me, "Transport cadre nu a putut fi deschis.", "Transport cadre", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
End Class
