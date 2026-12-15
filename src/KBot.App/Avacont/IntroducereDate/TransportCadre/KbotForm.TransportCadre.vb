Option Strict On
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common

Partial Public Class KbotForm
    Friend Const MachetaTransportCadre As String = "transport_cadre"

    ' Slice SC01-13: a simple view (a page of the main window), one at a time; asking again brings the open one to the front, unless the
    ' unit, the year or the subunit changed since it opened: then it is closed (it asks about unsaved changes) and a new one opens.
    Private _transportCadreForm As NavetaCadreForm
    Private _transportCadreKey As String = ""

    Friend Sub DeschideTransportCadre()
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
            Dim pageKey As String = FormattableString.Invariant($"{baza}|{an}|{subunitate}")
            If _transportCadreForm IsNot Nothing AndAlso Not _transportCadreForm.IsDisposed Then
                If String.Equals(pageKey, _transportCadreKey, StringComparison.Ordinal) Then
                    ShowMachetaPage(_transportCadreForm, MachetaRef.Create(MachetaTransportCadre))
                    Return
                End If
                _transportCadreForm.Close()
                If _transportCadreForm IsNot Nothing AndAlso Not _transportCadreForm.IsDisposed Then
                    ShowMachetaPage(_transportCadreForm, MachetaRef.Create(MachetaTransportCadre))   ' it did not close: unsaved changes kept
                    Return
                End If
            End If
            Dim gate As New ReauthGate(Function(p_actiune) WithReauth(Of Object)(
                Function()
                    If Not String.Equals(_session.DbName, baza, StringComparison.Ordinal) Then
                        Throw New ApiException("Reveniți la unitatea în care ați deschis deconturile.", 409)
                    End If
                    Return p_actiune()
                End Function))
            _transportCadreForm = New NavetaCadreForm(DirectCast(_apiClient, ApiClient), gate, subunitate, an, capBar, _session, CreateRobotReport())
            _transportCadreKey = pageKey
            Dim opened As NavetaCadreForm = _transportCadreForm
            AddHandler opened.FormClosed, Sub()
                                              If ReferenceEquals(_transportCadreForm, opened) Then _transportCadreForm = Nothing
                                          End Sub
            ShowMachetaPage(opened, MachetaRef.Create(MachetaTransportCadre))
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.DeschideTransportCadre", ex)
            KBotMessage.Show(Me, "Transport cadre nu a putut fi deschis.", "Transport cadre", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
