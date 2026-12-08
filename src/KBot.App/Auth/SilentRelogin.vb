Option Strict On
Imports System.Security.Cryptography.X509Certificates
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' The re-login WITHOUT the window (slice 0097), shared by every window that has a re-login net (slice 0097-17: the main
''' one, the director's list and the restricted one of a Secretar / Administrator).
''' </summary>
Friend NotInheritable Class SilentRelogin

    ' One silent re-login at a time: several calls can hit the same expiry together.
    Private Shared ReadOnly _gate As New SemaphoreSlim(1, 1)

    Private Sub New()
    End Sub

    ''' <summary>
    ''' True = the session has a fresh token and the call can be retried; False = the window must be shown.
    '''
    ''' <para>Silent when the password is saved («Ține minte parola», slice 0097-17): at any time. Without a saved password,
    ''' only where <paramref name="k_intervalRule"/> asks for it (the main window): the password of this process's login -- or,
    ''' slice 0097-13, the certificate of a login made with the token -- is known (<see cref="SessionCredentials"/>), AND either
    ''' the operator (advanced options) turned the window off, or the last login typed in the window is younger than the interval
    ''' («Setari → Autentificare»). Always on the SAME unit (<c>DbName</c>). A token already replaced by a concurrent re-login is
    ''' simply reused. A server refusal (the password was changed elsewhere) drops the kept password and returns False; any
    ''' other failure also returns False, logged. Must be awaited on the window's thread.</para>
    ''' </summary>
    Friend Shared Async Function TryAsync(k_session As SessionContext, k_authApi As IAuthApi,
                                          k_certificateApi As ICertificateAuthApi, k_usedToken As String,
                                          k_intervalRule As Boolean) As Task(Of Boolean)
        Await _gate.WaitAsync().ConfigureAwait(True)
        Try
            ' Somebody else already logged back in while this call waited.
            If Not String.IsNullOrEmpty(k_session.Token) AndAlso
               Not String.Equals(k_session.Token, k_usedToken, StringComparison.Ordinal) Then Return True

            Dim k_savedPassword As String = Nothing
            Dim k_saved As Boolean = TryGetSavedPassword(k_session, k_savedPassword)
            If Not k_saved Then
                If Not k_intervalRule Then Return False
                Dim k_settings As AppSettings = AppSettings.Current
                If k_settings.ReloginPromptInEffect Then
                    Dim k_last As DateTime = SessionCredentials.LastInteractiveLoginUtc
                    If k_last = DateTime.MinValue Then Return False
                    If DateTime.UtcNow - k_last >= TimeSpan.FromMinutes(k_settings.ReloginMinutesInEffect) Then Return False
                End If
            End If

            ' Slice 0097-13: the last login was made with the token -> the same certificate, else the password.
            Dim k_certificate As X509Certificate2 = Nothing
            Dim k_withToken As Boolean = k_certificateApi IsNot Nothing AndAlso
                                         SessionCredentials.TryRecallCertificate(k_certificate)
            Dim k_user As String = k_session.OperatorName, k_pass As String = Nothing
            If Not k_withToken AndAlso Not SessionCredentials.TryRecall(k_user, k_pass) Then
                ' No password in this process (the tray signs in straight from the saved pair): the saved one.
                If Not k_saved Then Return False
                k_user = k_session.OperatorName
                k_pass = k_savedPassword
            End If
            If String.IsNullOrWhiteSpace(k_user) OrElse String.IsNullOrWhiteSpace(k_session.DbName) Then Return False

            Dim k_dc As String = k_session.DbName
            Dim k_lastSs As String = k_session.LastSS
            Try
                Dim k_result As LoginResult
                If k_withToken Then
                    k_result = Await k_certificateApi.OpenSessionAsync(
                        k_certificate, k_dc, Environment.MachineName, CancellationToken.None).ConfigureAwait(True)
                Else
                    k_result = Await k_authApi.LoginAsync(
                        k_user, k_pass, k_dc, Environment.MachineName, CancellationToken.None).ConfigureAwait(True)
                End If
                k_session.Populate(k_user, k_result.Token, k_result.SessionContext)
                k_session.LastSS = k_lastSs
                If k_withToken Then
                    SessionCredentials.RememberCertificate(k_certificate, interactive:=False)
                Else
                    SessionCredentials.Remember(k_user, k_pass, interactive:=False)
                End If
                Return True
            Catch ex As ApiException When ex.StatusCode.HasValue AndAlso
                                          (ex.StatusCode.Value = 401 OrElse (k_withToken AndAlso ex.StatusCode.Value = 403))
                ' The kept password or certificate is no longer accepted: the window, and forget it.
                GlobalErrorLog.Write("SilentRelogin.TryAsync", ex)
                SessionCredentials.ForgetInProcess()
                Return False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("SilentRelogin.TryAsync", ex)
            Return False
        Finally
            _gate.Release()
        End Try
    End Function

    ' The password saved for this Windows session counts only while the login window shows its box, and only for the user
    ' signed in now. A sign-in made with the token is not covered by it.
    Private Shared Function TryGetSavedPassword(k_session As SessionContext, ByRef k_password As String) As Boolean
        k_password = Nothing
        If Not AppSettings.Current.RememberPasswordInEffect Then Return False
        Dim k_certificate As X509Certificate2 = Nothing
        If SessionCredentials.TryRecallCertificate(k_certificate) Then Return False
        Dim k_user As String = Nothing, k_pass As String = Nothing
        If Not SessionCredentials.TryLoadForWindowsSession(k_user, k_pass) Then Return False
        If Not String.Equals(k_user, k_session.OperatorName, StringComparison.OrdinalIgnoreCase) Then Return False
        k_password = k_pass
        Return True
    End Function

End Class
