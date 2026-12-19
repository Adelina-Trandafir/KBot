Option Strict On
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «Finantare.Org» (slice ORG0-01, operator 04.12.2026): the account of the unit on finantare.org (e-mail + password; the table lives on
''' the unit's database, the password is kept encrypted by the server and is never shown again). Since slice AV25-06 the page holds only the
''' account: the old XML history and its «Descarcă bugetele» button are gone; the robot is started from the window «Clasificații»
''' (button «Finantare.Org»).
''' </summary>
Public Class SetariFinantareView
    Implements ISetariView, IThemedContainer

    Private ReadOnly _api As IApiClient
    ' Slice 0097-16: every server call goes through it, so an expired session is renewed and the call repeated.
    Private ReadOnly _gate As ReauthGate
    Private _dirty As Boolean
    Private _filling As Boolean
    Private _loading As Boolean
    Private _hasPassword As Boolean
    Private _saved As Boolean

    Public Event StatusChanged(text As String) Implements ISetariView.StatusChanged
    Public Event BusyChanged(busy As Boolean) Implements ISetariView.BusyChanged

    Public Sub New(k_api As IApiClient, Optional k_gate As ReauthGate = Nothing)
        ArgumentNullException.ThrowIfNull(k_api)
        InitializeComponent()
        _api = k_api
        _gate = If(k_gate, ReauthGate.Direct)
    End Sub

    Public ReadOnly Property ViewKey As String Implements ISetariView.ViewKey
        Get
            Return "finantare"
        End Get
    End Property

    Public Function CanClose() As Boolean Implements ISetariView.CanClose
        Try
            If Not _dirty Then Return True
            Return KBotMessage.Show(FindForm(), "Contul Finantare.Org are modificări nesalvate. Închizi fără să le salvezi?",
                                    "Finantare.Org", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.CanClose", ex)
            Return True
        End Try
    End Function

    Public Sub Activated() Implements ISetariView.Activated
        Try
            If _dirty Then Return   ' mid-edit: do not reload under the operator
            LoadPageAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.Activated", ex)
        End Try
    End Sub

    ' ---- the account -----------------------------------------------------------

    ' UI boundary (async Sub): logs and tells the status band; never throws.
    Private Async Sub LoadPageAsync()
        If _loading Then Return
        _loading = True
        Try
            RaiseEvent BusyChanged(True)
            UpdateButtons()
            Dim k_fin As IFinantareApi = RequireApi()
            Dim k_cont As FinantareCont = Await _gate.RunAsync(Function() k_fin.GetFinantareContAsync(CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _filling = True
            Try
                txtEmail.Text = k_cont.Email
                txtParola.Text = String.Empty
            Finally
                _filling = False
            End Try
            _hasPassword = k_cont.AreParola
            _saved = k_cont.Configurat
            _dirty = False
            Dim k_account As String = If(k_cont.Configurat,
                                         If(k_cont.AreParola, "Contul este salvat (parola nu se afișează).", "Contul are e-mail, dar nu și parolă."),
                                         "Contul nu este salvat încă.")
            RaiseEvent StatusChanged(k_account)
        Catch ex As ApiException
            GlobalErrorLog.Write("SetariFinantareView.LoadPageAsync", ex)
            RaiseEvent StatusChanged(SetariStatus.Err(ex.Message))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.LoadPageAsync", ex)
            RaiseEvent StatusChanged("Pagina Finantare.Org nu a putut fi citită. Detalii în jurnalul de erori.")
        Finally
            _loading = False
            _filling = False
            If Not IsDisposed Then
                UpdateButtons()
                RaiseEvent BusyChanged(False)
            End If
        End Try
    End Sub

    Private Sub Field_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged, txtParola.TextChanged
        Try
            If _filling Then Return
            _dirty = True
            UpdateButtons()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.Field_TextChanged", ex)
        End Try
    End Sub

    ' UI boundary (async Sub): logs and tells the status band; never throws.
    Private Async Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            Dim k_email As String = txtEmail.Text.Trim()
            If k_email.Length = 0 Then
                KBotMessage.Show(FindForm(), "Scrie e-mailul contului.", "Finantare.Org", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtEmail.Focus()
                Return
            End If
            If txtParola.Text.Length = 0 AndAlso Not _hasPassword Then
                KBotMessage.Show(FindForm(), "Scrie parola contului: încă nu este salvată nici una.", "Finantare.Org",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtParola.Focus()
                Return
            End If
            RaiseEvent BusyChanged(True)
            Await _gate.RunAsync(Function() RequireApi().SalveazaFinantareContAsync(k_email, txtParola.Text, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _filling = True
            Try
                If txtParola.Text.Length > 0 Then _hasPassword = True
                txtParola.Text = String.Empty
            Finally
                _filling = False
            End Try
            _saved = True
            _dirty = False
            UpdateButtons()
            RaiseEvent StatusChanged("Contul Finantare.Org a fost salvat.")
        Catch ex As ApiException
            GlobalErrorLog.Write("SetariFinantareView.BtnSalveaza_Click", ex)
            RaiseEvent StatusChanged(SetariStatus.Err(ex.Message))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.BtnSalveaza_Click", ex)
            RaiseEvent StatusChanged("Contul nu a putut fi salvat: " & ex.Message)
        Finally
            If Not IsDisposed Then RaiseEvent BusyChanged(False)
        End Try
    End Sub

    ' ---- state of the controls -------------------------------------------------------------------------

    Private Sub UpdateButtons()
        btnSalveaza.Enabled = _dirty AndAlso Not _loading
    End Sub

    Private Function RequireApi() As IFinantareApi
        Dim k_fin As IFinantareApi = TryCast(_api, IFinantareApi)
        If k_fin Is Nothing Then Throw New InvalidOperationException("The API client does not implement IFinantareApi.")
        Return k_fin
    End Function

    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim p As ThemePalette = scheme.Palette
            BackColor = scheme.PanelBack()
            tlyTop.BackColor = scheme.PanelBack()
            tlyCont.BackColor = scheme.PanelBack()
            tlyButoane.BackColor = scheme.PanelBack()
            lblTitlu.ForeColor = p.TextColor
            lblTitlu.BackColor = Color.Transparent
            lblHint.ForeColor = p.TextDimColor
            lblHint.BackColor = Color.Transparent
            lblEmail.ForeColor = p.TextColor
            lblEmail.BackColor = Color.Transparent
            lblParola.ForeColor = p.TextColor
            lblParola.BackColor = Color.Transparent
            ButtonStyles.ApplyPrimary(btnSalveaza, scheme)
            txtEmail.ApplyTheme(scheme)
            txtParola.ApplyTheme(scheme)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.ApplyTheme", ex)
        End Try
    End Sub

End Class
