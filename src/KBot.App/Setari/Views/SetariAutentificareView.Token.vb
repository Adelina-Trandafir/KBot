Option Strict On
Imports System.Globalization
Imports System.Security.Cryptography.X509Certificates
Imports System.Text.RegularExpressions
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Theming

' Slice 0097-13: the section "Tokenul meu" -- which certificate the signed-in user has enrolled for the
' sign-in with the token. As in the web portal, it is seen and changed only after the password and a code
' e-mailed to the account: the token then takes the password's place.
Partial Public Class SetariAutentificareView

    Private Shared ReadOnly SubjectName As New Regex("(?:^|[,/])\s*CN=([^,/]+)",
        RegexOptions.CultureInvariant Or RegexOptions.IgnoreCase)

    ' The session that manages the enrolment (password + code); Nothing = not confirmed yet.
    Private _enrolToken As String
    ' The step waiting for the e-mailed code.
    Private _pending As String
    ' The certificate enrolled now, as the server lists it; Nothing = none.
    Private _enrolled As EnrolledCertificate
    Private _tokenBusy As Boolean

    ' What the section offers at this step.
    Private Sub ArataToken()
        Dim k_open As Boolean = Not String.IsNullOrEmpty(_enrolToken)
        Dim k_free As Boolean = Not _tokenBusy
        txtTokenParola.Enabled = k_free AndAlso Not k_open
        btnTokenCod.Enabled = k_free AndAlso Not k_open
        txtTokenCod.Enabled = k_free AndAlso Not k_open AndAlso Not String.IsNullOrEmpty(_pending)
        btnTokenConfirma.Enabled = txtTokenCod.Enabled
        btnTokenInroleaza.Enabled = k_free AndAlso k_open
        btnTokenDezactiveaza.Enabled = k_free AndAlso k_open AndAlso _enrolled IsNot Nothing
        If Not k_open Then
            lblTokenStare.Text = "— (confirmă parola și codul)"
        ElseIf _enrolled Is Nothing Then
            lblTokenStare.Text = "Niciun token înrolat"
        Else
            lblTokenStare.Text = Descrie(_enrolled)
        End If
    End Sub

    ' "Name -- valabil pana la dd.MM.yyyy", from what the server kept of the certificate.
    Private Shared Function Descrie(k_item As EnrolledCertificate) As String
        Dim k_match As Match = SubjectName.Match(If(k_item.Subject, String.Empty))
        Dim k_text As String = If(k_match.Success, k_match.Groups(1).Value.Trim(), If(k_item.Subject, "Certificat"))
        Dim k_until As Date
        If Date.TryParse(k_item.ValidUntil, CultureInfo.InvariantCulture, DateTimeStyles.None, k_until) Then
            k_text &= " — valabil până la " & k_until.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
        End If
        Return k_text
    End Function

    ' One server step at a time: the section is held, the refusal goes to the status band.
    Private Async Function RuleazaTokenAsync(k_source As String, k_work As Func(Of Task)) As Task
        If _tokenBusy Then Return
        _tokenBusy = True
        Try
            RaiseEvent BusyChanged(True)
            ArataToken()
            Await k_work()
        Catch ex As ApiException
            Select Case ex.Reason
                Case "SESIUNE_EXPIRATA"
                    _enrolToken = Nothing
                    _enrolled = Nothing
                Case "COD_EXPIRAT", "COD_EPUIZAT"
                    _pending = Nothing
            End Select
            RaiseEvent StatusChanged(SetariStatus.Err(ex.Message))
        Catch ex As Exception
            GlobalErrorLog.Write(k_source, ex)
            RaiseEvent StatusChanged("Operația cu tokenul nu a reușit: " & ex.Message)
        Finally
            _tokenBusy = False
            RaiseEvent BusyChanged(False)
            ArataToken()
        End Try
    End Function

    Private Async Function CitesteTokenulAsync() As Task
        Dim k_list As IReadOnlyList(Of EnrolledCertificate) =
            Await _certificateApi.GetEnrolledAsync(_enrolToken, CancellationToken.None)
        _enrolled = k_list.FirstOrDefault(Function(c) c.Active)
    End Function

    Private Async Sub BtnTokenCod_Click(sender As Object, e As EventArgs) Handles btnTokenCod.Click
        Try
            Dim k_secret As String = txtTokenParola.Text
            If k_secret.Length = 0 Then
                RaiseEvent StatusChanged("Introdu parola contului.")
                Return
            End If
            Await RuleazaTokenAsync("SetariAutentificareView.BtnTokenCod_Click",
                Async Function() As Task
                    Dim k_step As PortalSignInStep = Await _certificateApi.StartEnrolSessionAsync(
                        _session.OperatorName, k_secret, CancellationToken.None)
                    txtTokenParola.Text = String.Empty
                    If Not String.IsNullOrEmpty(k_step.Token) Then
                        _enrolToken = k_step.Token
                        Await CitesteTokenulAsync()
                    Else
                        _pending = k_step.Pending
                        RaiseEvent StatusChanged("Codul a fost trimis la " & k_step.EmailMasked & ".")
                    End If
                End Function)
            If txtTokenCod.Enabled Then txtTokenCod.FocusInput()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAutentificareView.BtnTokenCod_Click", ex)
        End Try
    End Sub

    Private Async Sub BtnTokenConfirma_Click(sender As Object, e As EventArgs) Handles btnTokenConfirma.Click
        Try
            Dim k_code As String = txtTokenCod.Text.Trim()
            If k_code.Length = 0 Then
                RaiseEvent StatusChanged("Introdu codul primit pe e-mail.")
                Return
            End If
            Await RuleazaTokenAsync("SetariAutentificareView.BtnTokenConfirma_Click",
                Async Function() As Task
                    _enrolToken = Await _certificateApi.ConfirmEnrolCodeAsync(_pending, k_code, CancellationToken.None)
                    _pending = Nothing
                    txtTokenCod.Text = String.Empty
                    Await CitesteTokenulAsync()
                    RaiseEvent StatusChanged("Confirmat. Poți înrola sau dezactiva tokenul.")
                End Function)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAutentificareView.BtnTokenConfirma_Click", ex)
        End Try
    End Sub

    Private Async Sub BtnTokenInroleaza_Click(sender As Object, e As EventArgs) Handles btnTokenInroleaza.Click
        Try
            If _enrolled IsNot Nothing AndAlso KBotMessage.Show(FindForm(),
                    "Tokenul înrolat acum se dezactivează și rămâne cel pe care îl alegi. Continui?",
                    "Înrolează tokenul", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

            Dim k_certificate As X509Certificate2 = Nothing
            Using k_dialog As New CertificateSelectionForm(manualPin:=True, k_remember:=False)
                If k_dialog.ShowDialog(FindForm()) <> DialogResult.OK OrElse k_dialog.SelectedCertificate Is Nothing Then Return
                k_certificate = CertificateService.ResolveFromStore(k_dialog.SelectedCertificate)
            End Using
            If k_certificate Is Nothing Then
                RaiseEvent StatusChanged("Tokenul cu certificatul ales nu este conectat.")
                Return
            End If

            Await RuleazaTokenAsync("SetariAutentificareView.BtnTokenInroleaza_Click",
                Async Function() As Task
                    Await _certificateApi.EnrolAsync(_enrolToken, k_certificate, CancellationToken.None)
                    Await CitesteTokenulAsync()
                    RaiseEvent StatusChanged("Tokenul a fost înrolat. La următoarea intrare poți folosi «Intră cu token».")
                End Function)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAutentificareView.BtnTokenInroleaza_Click", ex)
            RaiseEvent StatusChanged("Tokenul nu a putut fi înrolat: " & ex.Message)
        End Try
    End Sub

    Private Async Sub BtnTokenDezactiveaza_Click(sender As Object, e As EventArgs) Handles btnTokenDezactiveaza.Click
        Try
            Dim k_current As EnrolledCertificate = _enrolled
            If k_current Is Nothing Then Return
            If KBotMessage.Show(FindForm(),
                    "Tokenul nu va mai putea fi folosit la intrarea în K-BOT și în portal. Continui?",
                    "Dezactivează tokenul", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            Await RuleazaTokenAsync("SetariAutentificareView.BtnTokenDezactiveaza_Click",
                Async Function() As Task
                    Await _certificateApi.DisableAsync(_enrolToken, k_current.Id, CancellationToken.None)
                    Await CitesteTokenulAsync()
                    RaiseEvent StatusChanged("Tokenul a fost dezactivat.")
                End Function)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariAutentificareView.BtnTokenDezactiveaza_Click", ex)
            RaiseEvent StatusChanged("Tokenul nu a putut fi dezactivat: " & ex.Message)
        End Try
    End Sub

End Class
