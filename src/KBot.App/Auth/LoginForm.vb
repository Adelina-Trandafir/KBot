Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Theming

' Formularul de login al aplicatiei K-BOT: doua faze (credentiale -> unitate).
' Tema: KBotTheme.ApplyTheme + constantele confirmate. Rolul nu e afisat/enforced.
' Parola traieste in memorie doar cat dureaza fluxul si e stearsa la inchidere.
Public NotInheritable Class LoginForm

    Private ReadOnly _authApi As IAuthApi
    Private ReadOnly _session As SessionContext
    Private ReadOnly _certificateApi As ICertificateAuthApi

    ' Pastrate in memorie DOAR pe durata fluxului in doua faze; sterse la inchidere.
    Private _username As String
    Private _password As String

    ' Who logged in last on this Windows account (slice 0063): user name pre-filled at
    ' Load, unit pre-selected at phase 2. Read once; written only after a login SUCCEEDED.
    ' Never holds the password -- see LastLoginStore.
    Private _lastLogin As LastLoginStore

    ''' <summary>Slice 0081-06: the unit to pre-select at phase 2, over the remembered one -- the
    ''' director's window asks for a login on the unit of the document to sign. Nothing = as before.</summary>
    Public Property PreferredDc As String

    ''' <param name="certificateApi">Slice 0097-13: the sign-in with the ANAF token; <c>Nothing</c> = no "Intra cu token"
    ''' button (the tray, which keeps the password to check for documents).</param>
    Public Sub New(authApi As IAuthApi, session As SessionContext,
                   Optional certificateApi As ICertificateAuthApi = Nothing)
        ArgumentNullException.ThrowIfNull(authApi)
        ArgumentNullException.ThrowIfNull(session)
        _authApi = authApi
        _session = session
        _certificateApi = certificateApi
        InitializeComponent()
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Tematizarea structurala o face KBotThemedForm (base OnLoad -> ThemeManager.Apply);
            ' accentele/eroarea le pune OnThemeChanged (ruleaza dupa Apply si la comutare live).
            picLogo.Image = My.Resources.kbot_64
            capBar.IconImage = My.Resources.kbot_64
#If DEBUG Then
            txtUser.Text = "scavatarsoft@gmail.com"
            txtPass.Text = "Par0laN0u@"
#End If
            ' The last user who got in wins over the Debug default: that is the name the
            ' operator would otherwise type again. Load never throws (missing file = nothing).
            _lastLogin = LastLoginStore.Load()
            ' ...unless the operator switched the memory off («Setari» -> Autentificare, slice 0072).
            If AppSettings.Current.RememberLastLogin AndAlso Not String.IsNullOrWhiteSpace(_lastLogin.Username) Then
                txtUser.Text = _lastLogin.Username
            End If
            ConfigureRememberPassword()
            ConfigureTokenButton()
            Me.KeyPreview = True               ' Escape inchide (nu mai exista X nativ)
            ShowPhaseCreds()
        Catch ex As Exception
            ' Boundary UI (Load): logam si inghitim.
            GlobalErrorLog.Write("LoginForm.LoginForm_Load", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0097 -- «Tine minte parola pana la repornirea calculatorului». The box is on the
    ''' window whenever its switch in «Setari → Autentificare» is on, which it is by default; only
    ''' changing that switch needs the advanced options (<see cref="AppSettings.RememberPasswordInEffect"/>).
    ''' The window grows by its row only when the box is shown.
    ''' A pair stored for this Windows session (<see cref="SessionCredentials"/>) fills both fields
    ''' and ticks the box. Without the box, a stored pair is not used at all.
    ''' </summary>
    Private Sub ConfigureRememberPassword()
        Dim shown As Boolean = AppSettings.Current.RememberPasswordInEffect
        chkRememberPassword.Visible = shown
        If Not shown Then Return
        Height += chkRememberPassword.Height + chkRememberPassword.Margin.Vertical

        Dim user As String = Nothing, pass As String = Nothing
        If SessionCredentials.TryLoadForWindowsSession(user, pass) Then
            txtUser.Text = user
            txtPass.Text = pass
            chkRememberPassword.Checked = True
        End If
    End Sub

    ' Slice 0097: after a login the server accepted. The password is kept in this process for the
    ' silent re-login (KbotForm.WithReauth), and for the Windows session when the box is ticked --
    ' unticked, a pair stored earlier is erased. Never fails the login it follows.
    Private Sub RememberCredentials()
        Try
            SessionCredentials.Remember(_username, _password, interactive:=True)
            If chkRememberPassword.Visible Then
                If chkRememberPassword.Checked Then
                    SessionCredentials.SaveForWindowsSession(_username, _password)
                Else
                    SessionCredentials.ForgetWindowsSession()
                End If
            End If
        Catch ex As Exception
            ' Already logged by SessionCredentials. A convenience that cannot be stored is not a
            ' reason to fail a login that just succeeded.
        End Try
    End Sub

    ' Fara chenar nativ => fara buton X. Escape inchide dialogul cu Cancel.
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        Try
            MyBase.OnKeyDown(e)
            If e.KeyCode = Keys.Escape Then
                DialogResult = DialogResult.Cancel
                Close()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.OnKeyDown", ex)
        End Try
    End Sub

    ' Culorile theme-aware. Ruleaza DUPA structura temei (base OnLoad cheama
    ' OnThemeChanged dupa Apply) si la fiecare comutare de schema.
    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim p = ThemeManager.Current.Palette

            ' Fundalul formularului ESTE conturul de 1px al ferestrei: se vede prin Padding(1)
            ' de jur imprejurul cardului.
            BackColor = p.BorderColor

            ' Etichetele de camp / subtitlul sunt secundare -> text dim (ThemeManager le pune
            ' pe TextColor plin; titlul ramane full TextColor).
            For Each l As Label In {lblUser, lblPass, lblUnit, lblSubtitle}
                l.ForeColor = p.TextDimColor
            Next

            ApplyPrimaryButtons()
            ApplySecondaryButton()
        Catch ex As Exception
            ' Boundary UI (cascada de tema): logam si inghitim.
            GlobalErrorLog.Write("LoginForm.OnThemeChanged", ex)
        End Try
    End Sub

    ' Stilurile de buton au fost extrase in KBot.Theming.ButtonStyles (refolosite de
    ' MainForm); aici raman doar apelurile.
    Private Sub ApplyPrimaryButtons()
        Try
            For Each b As Button In {btnContinue, btnLogin}
                StylePrimaryButton(b)
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.ApplyPrimaryButtons", ex)
            Throw
        End Try
    End Sub

    ' A flat button keeps painting its accent BackColor when disabled, so the phase that
    ' is NOT active would still look clickable. Disabled = flat surface + dim text.
    Private Sub StylePrimaryButton(b As Button)
        Dim scheme = ThemeManager.Current
        ButtonStyles.ApplyPrimary(b, scheme)
        If Not b.Enabled Then
            Dim p = scheme.Palette
            b.BackColor = p.SurfaceAltColor
            b.ForeColor = p.DisabledTextColor
            b.FlatAppearance.BorderColor = p.BorderColor
        End If
    End Sub

    Private Sub PrimaryButton_EnabledChanged(sender As Object, e As EventArgs) Handles btnContinue.EnabledChanged, btnLogin.EnabledChanged
        Try
            StylePrimaryButton(CType(sender, Button))
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.PrimaryButton_EnabledChanged", ex)
        End Try
    End Sub

    Private Sub ApplySecondaryButton()
        Try
            ButtonStyles.ApplySecondary(btnBack, ThemeManager.Current)
            ButtonStyles.ApplySecondary(btnToken, ThemeManager.Current)
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.ApplySecondaryButton", ex)
            Throw
        End Try
    End Sub

    ' ---------------- comutare faze ----------------
    ' The form keeps ONE height: every control is always on screen and the phases only
    ' flip Enabled. Phase 1: credentials + Continua live; the unit combo is empty and
    ' disabled, Inapoi / Autentificare disabled.
    Private Sub ShowPhaseCreds()
        Try
            cboUnit.Items.Clear()
            cboUnit.Enabled = False
            btnBack.Enabled = False
            btnLogin.Enabled = False
            txtUser.Enabled = True
            txtPass.Enabled = True
            btnContinue.Enabled = True
            btnToken.Enabled = True
            _certificate = Nothing
            Me.AcceptButton = btnContinue
            ClearError()
            ' With the name already filled in (remembered or typed before «Inapoi»), the
            ' next thing to type is the password.
            If String.IsNullOrWhiteSpace(txtUser.Text) Then
                txtUser.FocusInput()
            Else
                txtPass.FocusInput()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.ShowPhaseCreds", ex)
            Throw
        End Try
    End Sub

    ' Phase 2: credentials are locked (the units were fetched with them); the combo was
    ' populated by the caller and becomes live together with Inapoi / Autentificare.
    Private Sub ShowPhaseUnit()
        Try
            txtUser.Enabled = False
            txtPass.Enabled = False
            btnContinue.Enabled = False
            btnToken.Enabled = False
            cboUnit.Enabled = True
            btnBack.Enabled = True
            btnLogin.Enabled = True
            Me.AcceptButton = btnLogin
            ClearError()
            cboUnit.Focus()
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.ShowPhaseUnit", ex)
            Throw
        End Try
    End Sub

    ' ---------------- helpers ----------------
    Private Sub ShowError(message As String)
        ntfError.Show(message, Global.KBot.Controls.NoticeKind.Error)
    End Sub

    Private Sub ClearError()
        ntfError.Clear()
    End Sub

    ' Cosmetic; chemata si din Finally-ul handler-elor de login => NU rearunca
    ' (un throw din Finally ar scapa din async Sub si ar darama procesul).
    Private Sub SetBusy(busy As Boolean)
        Try
            busyBar.Running = busy
            tlpBody.Enabled = Not busy        ' every control sits in tlpBody => all covered
            Me.UseWaitCursor = busy
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.SetBusy", ex)
        End Try
    End Sub

    ' ---------------- faza 1: obtinere unitati ----------------
    Private Async Sub BtnContinue_Click(sender As Object, e As EventArgs) Handles btnContinue.Click
        Dim user = txtUser.Text.Trim
        Dim pass = txtPass.Text
        If user.Length = 0 OrElse pass.Length = 0 Then
            ShowError("Introduceți utilizatorul și parola.")
            Return
        End If

        ClearError()
        SetBusy(True)
        Try
            Dim outcome As UnitsOutcome = Await _authApi.CheckAccessAsync(user, pass, CancellationToken.None)
            If outcome.PasswordChangeRequired Then
                Await RunMandatoryPasswordChangeAsync(outcome.RestrictedToken, pass)
                Return
            End If
            Dim units As IReadOnlyList(Of UnitInfo) = outcome.Units
            If units Is Nothing OrElse units.Count = 0 Then
                ShowError("Nu aveți nicio unitate accesibilă.")
                Return
            End If

            _username = user
            _password = pass

            FillUnits(user, units)
            ShowPhaseUnit()

        Catch ex As ApiException
            ShowError(ex.Message)                              ' mesajul roman al serverului
        Catch ex As Exception
            ShowError("Eroare la conectare. Verificați rețeaua.")
            GlobalErrorLog.Write("LoginForm.GetUnits", ex)     ' log detaliul complet; nu inghitim
        Finally
            SetBusy(False)
        End Try
    End Sub

    ' The units of the user in the combo, one pre-selected: the first, then the one remembered for this user,
    ' then the one the caller asked for. Used by both ways in (password, token).
    Private Sub FillUnits(k_user As String, units As IReadOnlyList(Of UnitInfo))
        Try
            ' The combo shows the unit's name, never the raw DC; the item itself stays the UnitInfo.
            cboUnit.CaptionSelector = Function(o) DirectCast(o, UnitInfo).Display
            cboUnit.Items.Clear()
            cboUnit.Items.AddRange(units)
            cboUnit.SelectedIndex = 0    ' caz mono-unitate: pre-selectat, un click de confirmat
            ' Same user as last time and their unit is still on the list -> pre-select it.
            ' Another user, or a unit gone from the list -> the first one, as before.
            If AppSettings.Current.RememberLastUnit AndAlso _lastLogin IsNot Nothing AndAlso
               String.Equals(_lastLogin.Username, k_user, StringComparison.OrdinalIgnoreCase) AndAlso
               Not String.IsNullOrWhiteSpace(_lastLogin.UnitDc) Then
                SelectUnit(units, _lastLogin.UnitDc)
            End If
            If Not String.IsNullOrWhiteSpace(PreferredDc) Then SelectUnit(units, PreferredDc)
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.FillUnits", ex)
            Throw
        End Try
    End Sub

    Private Sub SelectUnit(units As IReadOnlyList(Of UnitInfo), k_dc As String)
        For i As Integer = 0 To units.Count - 1
            If String.Equals(units(i).DC, k_dc, StringComparison.Ordinal) Then
                cboUnit.SelectedIndex = i
                Exit For
            End If
        Next
    End Sub

    ' Security plan S1: the account still has its initial password. The mandatory dialog runs on the
    ' restricted token; the application stays closed until the change succeeded, and then the
    ' operator signs in again with the NEW password (every old session was revoked by the server).
    Private Async Function RunMandatoryPasswordChangeAsync(k_restrictedToken As String, k_initialPassword As String) As Task
        Try
            Dim k_changed As Boolean = False
            Using k_dlg As New ForcedPasswordChangeForm(_authApi, k_restrictedToken, k_initialPassword)
                k_changed = (k_dlg.ShowDialog(Me) = DialogResult.OK)
            End Using

            If k_changed Then
                txtPass.Text = String.Empty
                txtPass.FocusInput()
                ShowNotice("Parola a fost schimbată. Autentificați-vă cu parola nouă.", Global.KBot.Controls.NoticeKind.Success)
            Else
                ' Closed without changing: end the restricted session (best effort) and stay on the credentials.
                Try
                    Await _authApi.LogoutAsync(k_restrictedToken, CancellationToken.None)
                Catch ex As Exception
                    GlobalErrorLog.Write("LoginForm.RunMandatoryPasswordChangeAsync.Logout", ex)
                End Try
                txtPass.Text = String.Empty
                ShowError("Pentru a folosi aplicația trebuie să schimbați parola inițială.")
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.RunMandatoryPasswordChangeAsync", ex)
            ShowError("Schimbarea parolei nu a putut fi pornită.")
        End Try
    End Function

    Private Sub ShowNotice(k_message As String, k_kind As Global.KBot.Controls.NoticeKind)
        ntfError.Show(k_message, k_kind)
    End Sub

    ' ---------------- faza 2: login ----------------
    Private Async Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim selected = TryCast(cboUnit.SelectedItem, UnitInfo)
        If selected Is Nothing Then
            ShowError("Selectați o unitate.")
            Return
        End If

        ClearError()
        SetBusy(True)
        Try
            Dim result As LoginResult
            If _certificate IsNot Nothing Then
                result = Await _certificateApi.OpenSessionAsync(
                    _certificate, selected.DC, Environment.MachineName, CancellationToken.None)
            Else
                result = Await _authApi.LoginAsync(
                    _username, _password, selected.DC,
                    Environment.MachineName, CancellationToken.None)
            End If

            _session.Populate(_username, result.Token, result.SessionContext)   ' OperatorName = e-mail
            _session.LastSS = result.LastSS                                     ' hint pentru MainForm
            If _certificate IsNot Nothing Then
                RememberTokenSignIn()
            Else
                RememberCredentials()
            End If

            ' Remember the pair for next time -- only now, after the server said yes, and only
            ' while the operator wants it remembered (slice 0072). With the memory off the file
            ' is not written at all: an unread file is still a file with the e-mail in it.
            Try
                If AppSettings.Current.RememberLastLogin Then
                    LastLoginStore.Save(_username, If(AppSettings.Current.RememberLastUnit, selected.DC, Nothing))
                End If
            Catch ex As Exception
                ' Already logged by Save. A convenience file that cannot be written is not a
                ' reason to fail a login that just succeeded.
            End Try

            DialogResult = DialogResult.OK
            Close()

        Catch ex As ApiException
            ShowError(ex.Message)
            SetBusy(False)
        Catch ex As Exception
            ShowError("Eroare la autentificare. Verificați rețeaua.")
            GlobalErrorLog.Write("LoginForm.Login", ex)
            SetBusy(False)
        End Try
    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Try
            _password = Nothing
            ShowPhaseCreds()
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.BtnBack_Click", ex)
        End Try
    End Sub

    Private Sub LoginForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Try
            ' Nu lasa credentialele in memorie dupa ce dialogul se incheie.
            _password = Nothing
            _username = Nothing
            _certificate = Nothing
        Catch ex As Exception
            GlobalErrorLog.Write("LoginForm.LoginForm_FormClosed", ex)
        End Try
    End Sub
End Class
