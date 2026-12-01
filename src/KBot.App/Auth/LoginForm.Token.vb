Option Strict On
Imports System.Security.Cryptography.X509Certificates
Imports System.Threading
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Domain

' Slice 0097-13: "Intra cu token". The certificate of the ANAF token takes the place of the user name and
' the password: it names the user and the units; the second phase (unit, sign-in) is the usual one.
Partial Public Class LoginForm

    ' The certificate that named the user, while the unit is being chosen; Nothing = a password sign-in.
    Private _certificate As X509Certificate2

    ' The button is on the window only where the token service was given (the tray's window signs in with
    ' the password only). Without it the window shrinks by the button's row.
    Private Sub ConfigureTokenButton()
        If _certificateApi IsNot Nothing Then Return
        btnToken.Visible = False
        Height -= btnToken.Height + btnToken.Margin.Vertical
    End Sub

    Private Async Sub BtnToken_Click(sender As Object, e As EventArgs) Handles btnToken.Click
        Try
            ClearError()
            Dim k_chosen As X509Certificate2 = ChooseCertificate()
            If k_chosen Is Nothing Then Return

            SetBusy(True)
            tmrAccess.Stop()
            Dim k_signIn As CertificateSignIn = Await _certificateApi.SignInAsync(k_chosen, CancellationToken.None)
            If k_signIn.Units.Count = 0 Then
                ShowError("Nu aveți nicio unitate accesibilă.")
                Return
            End If

            ' The account is shown in its box; its kind (slice 0104) is asked as for a typed e-mail.
            txtUser.Text = k_signIn.Email
            tmrAccess.Stop()
            Await ResolveKindAsync(k_signIn.Email)
            If ExitForUpdate Then Return

            _certificate = k_chosen
            _username = k_signIn.Email
            _password = Nothing
            txtPass.Text = String.Empty
            FillUnits(k_signIn.Email, k_signIn.Units)
            ShowPhaseUnit()
        Catch ex As Global.KBot.Api.ApiException
            ShowError(ex.Message)
        Catch ex As Exception
            ShowError("Eroare la intrarea cu token.")
            GlobalErrorLog.Write("LoginForm.BtnToken_Click", ex)
        Finally
            SetBusy(False)
        End Try
    End Sub

    ' The same picker as FOREXE's. The choice is not saved as the active certificate here, only after the
    ' sign-in succeeded (RememberTokenSignIn).
    Private Function ChooseCertificate() As X509Certificate2
        Using k_dialog As New CertificateSelectionForm(manualPin:=True, k_remember:=False)
            If k_dialog.ShowDialog(Me) <> DialogResult.OK OrElse k_dialog.SelectedCertificate Is Nothing Then Return Nothing
            Dim k_withKey As X509Certificate2 = CertificateService.ResolveFromStore(k_dialog.SelectedCertificate)
            If k_withKey Is Nothing Then ShowError("Tokenul cu certificatul ales nu este conectat.")
            Return k_withKey
        End Using
    End Function

    ' After a sign-in with the token the server accepted: the certificate stays the active one -- for the
    ' silent re-login of this process and for FOREXE's "Conectare". Never fails the login it follows.
    Private Sub RememberTokenSignIn()
        Try
            SessionCredentials.RememberCertificate(_certificate, interactive:=True)
            CertificateService.SaveLastUsedCertificate(_certificate)
        Catch ex As Exception
            ' Already logged by the service. A certificate that cannot be saved is not a reason to fail
            ' a login that just succeeded.
            GlobalErrorLog.Write("LoginForm.RememberTokenSignIn", ex)
        End Try
    End Sub

End Class
