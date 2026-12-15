Option Strict On
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common

' Slice BRS0-02: «Stat burse», opened from the ribbon of the main window.
Partial Public Class KbotForm
    Friend Const MachetaStatBurse As String = "stat_burse"

    Friend Async Function DeschideStatBurseAsync() As Task
        Try
            Dim k_database As String = _session.DbName
            Dim k_subunit As Integer? = CurrentSubunitId
            If String.IsNullOrWhiteSpace(k_database) OrElse (Not k_subunit.HasValue AndAlso SubunitChoices().Count = 0) Then
                KBotMessage.Show(Me, "Alegeți unitatea și subunitatea de lucru.", "Stat burse", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_gate As New ReauthGate(Function(k_action) WithReauth(Of Object)(
                Function()
                    If Not String.Equals(_session.DbName, k_database, StringComparison.Ordinal) Then
                        Throw New ApiException("Reveniți la unitatea în care ați deschis statul de burse.", 409)
                    End If
                    Return k_action()
                End Function))
            Using k_window As New BurseStatForm(DirectCast(_apiClient, ApiClient), k_gate, _session, k_subunit, capBar)
                Await ShowModalAsync(k_window, MachetaRef.Create(MachetaStatBurse)).ConfigureAwait(True)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.DeschideStatBurse", ex)
            KBotMessage.Show(Me, "Statul de burse nu a putut fi deschis.", "Stat burse", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
End Class
