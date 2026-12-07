Option Strict On
Imports System.Globalization
Imports System.Threading
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice 00EF-13 -- «Date Unitate»: the unit as the ISSUER of the E-Factura invoices (name, tax code, county, city, address, phone, e-mail,
''' series and first number of the invoices). It used to be the «Vânzător» view of <see cref="FacturiForm"/>; it is a window of its own now,
''' opened as a dialog from the button «Date unitate». The row is one per unit, kept in AVACONT_COMUN.Unitati_Date.
'''
''' <para>The series and the first number are written once: as soon as the unit has an issued invoice the server says so
''' (<see cref="EFacturaFurnizor.AreFacturi"/>) and they are shown read only (the server refuses a change anyway). The button «Preia de la
''' ANAF» takes the name, the county, the city and the address from ANAF, by the tax code the unit has in the list of units; it can be
''' used again whenever the operator wants them back. The window does it by itself when it opens and the name is empty. The unit's bank accounts have their own window, «Conturi Unitate», next to this one in the
''' menu of the invoice window's title bar.</para>
''' </summary>
Public Class DateUnitateForm

    Private ReadOnly _api As IEFacturaApi
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _cts As New CancellationTokenSource()
    Private _furnizor As EFacturaFurnizor
    Private _dirty As Boolean
    Private _working As Boolean
    Private _loading As Boolean

    ''' <summary>Slice 0114-32: something was typed and not saved yet.</summary>
    Friend ReadOnly Property IsDirty As Boolean
        Get
            Return _dirty
        End Get
    End Property

    ''' <summary>Slice 0114-32: a save or the call to ANAF is on its way.</summary>
    Friend ReadOnly Property IsWorking As Boolean
        Get
            Return _working
        End Get
    End Property

    ''' <summary>Slice 0114-32: <see cref="IsDirty"/> or <see cref="IsWorking"/> changed (the ribbon buttons follow).</summary>
    Friend Event StateChanged As EventHandler

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _gate = ReauthGate.Direct
    End Sub

    ''' <param name="k_api">The issuer's routes; the invoice window passes the one it has.</param>
    ''' <param name="k_gate">The shell's re-login net.</param>
    ''' <param name="k_furnizor">The issuer as the invoice window last read it; Nothing = the unit has not filled it in yet.</param>
    Public Sub New(k_api As IEFacturaApi, k_gate As ReauthGate, k_furnizor As EFacturaFurnizor)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _furnizor = k_furnizor
    End Sub

    ''' <summary>Slice 0114-31: the issuer was saved or taken from ANAF; <see cref="Furnizor"/> is the new one (the page that embeds the form tells the open invoices window).</summary>
    Friend Event FurnizorChanged As EventHandler

    ''' <summary>The issuer as the server last answered (after a save or the ANAF button); Nothing = still not filled in.</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property Furnizor As EFacturaFurnizor
        Get
            Return _furnizor
        End Get
    End Property

    ''' <summary>
    ''' Slice 0114-31: puts the form INSIDE <paramref name="k_host"/> instead of showing it as a dialog (the page «Unitate» of the settings
    ''' window). Without its title bar and its «Iesire» button: the page around it closes, not the form. The work is the dialog's, unchanged.
    ''' </summary>
    Friend Sub EmbedIn(k_host As Control)
        ArgumentNullException.ThrowIfNull(k_host)
        Try
            TopLevel = False
            FormBorderStyle = FormBorderStyle.None
            StartPosition = FormStartPosition.Manual
            ShowInTaskbar = False
            MinimumSize = Size.Empty
            AutoFitToTheme = False
            CenterOnScreen = False
            capBar.Visible = False
            btnIesire.Visible = False
            lblSep1.Visible = False
            ' Slice 0114-32: «Preia de la ANAF» and «Salveaza» are buttons of the ribbon now (the whole bottom band goes).
            pnlJos.Visible = False
            Dock = DockStyle.Fill
            k_host.Controls.Add(Me)
            Show()
        Catch ex As Exception
            GlobalErrorLog.Write("DateUnitateForm.EmbedIn", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' May the form go away: nothing unsaved, or the operator said the changes may be lost. The dialog asks it when it closes; an embedded
    ''' form (<see cref="EmbedIn"/>) is asked by the page that holds it.
    ''' </summary>
    Friend Function CanLeave() As Boolean
        Try
            If Not _dirty OrElse _working Then Return True
            Return KBotMessage.Show(Me, "Datele unității au modificări nesalvate. Le închideți fără să le salvați?", "Date Unitate",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes
        Catch ex As Exception
            GlobalErrorLog.Write("DateUnitateForm.CanLeave", ex)
            Return True
        End Try
    End Function

    ''' <summary>Slice 0114-31: an embedded form never closes, so the page tells it to stop what is on its way (the answers of the server).</summary>
    Friend Sub CancelPending()
        _cts.Cancel()
    End Sub

    ' UI boundary (async void Load): TakeFromAnafAsync shows its own failures.
    Private Async Sub DateUnitateForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If _api Is Nothing Then Return
            CountyList.Fill(cmbJud)
            ShowFurnizor(_furnizor)
            ' The tax code is the unit's own (Unitati); an empty name means the unit has not filled the issuer data in yet.
            If txtDen.Text.Trim().Length = 0 Then Await TakeFromAnafAsync(True).ConfigureAwait(True)
        Catch ex As Exception
            ' UI boundary (Load): log and swallow.
            GlobalErrorLog.Write("DateUnitateForm.DateUnitateForm_Load", ex)
        End Try
    End Sub

    Private Sub DateUnitateForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            If Not CanLeave() Then e.Cancel = True
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("DateUnitateForm.DateUnitateForm_FormClosing", ex)
        End Try
    End Sub

    Private Sub DateUnitateForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Try
            _cts.Cancel()
            _cts.Dispose()
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("DateUnitateForm.DateUnitateForm_FormClosed", ex)
        End Try
    End Sub

    ' ── Showing ─────────────────────────────────────────────────────────────────

    Private Sub ShowFurnizor(k_furnizor As EFacturaFurnizor)
        Dim k_was As Boolean = _loading
        _loading = True
        Try
            Dim k_f As EFacturaFurnizor = If(k_furnizor, New EFacturaFurnizor())
            txtDen.Text = k_f.Denumire
            txtCf.Text = k_f.CodFiscal
            CountyList.Choose(cmbJud, k_f.Judetul)
            txtOras.Text = k_f.Orasul
            txtAdresa.Text = k_f.Adresa
            txtTel.Text = k_f.Telefon
            txtMail.Text = k_f.Mail
            txtSerie.Text = k_f.SerieFactura
            txtNumar.Text = k_f.NumarInitial.ToString(CultureInfo.InvariantCulture)
            _dirty = False
        Finally
            _loading = k_was
        End Try
        ApplyState()
        RaiseEvent StateChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub ApplyState()
        Dim k_locked As Boolean = _furnizor IsNot Nothing AndAlso _furnizor.AreFacturi
        txtSerie.ReadOnly = k_locked OrElse _working
        txtNumar.ReadOnly = k_locked OrElse _working
        btnSalveaza.Enabled = Not _working
        btnAnaf.Enabled = Not _working
    End Sub

    Private Sub SetBusy(k_on As Boolean)
        _working = k_on
        busy.Running = k_on
        UseWaitCursor = k_on
        ApplyState()
        RaiseEvent StateChanged(Me, EventArgs.Empty)
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            lblNota.ForeColor = ThemeManager.Current.Palette.WarningColor
        Catch ex As Exception
            GlobalErrorLog.Write("DateUnitateForm.OnThemeChanged", ex)
        End Try
    End Sub

    ' ── Editing ─────────────────────────────────────────────────────────────────

    Private Sub Field_Changed(sender As Object, e As EventArgs) _
        Handles txtDen.TextChanged, txtCf.TextChanged, cmbJud.SelectedIndexChanged, txtOras.TextChanged, txtAdresa.TextChanged,
                txtTel.TextChanged, txtMail.TextChanged, txtSerie.TextChanged, txtNumar.TextChanged
        Try
            If _loading Then Return
            _dirty = True
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("DateUnitateForm.Field_Changed", ex)
        End Try
    End Sub

    Private Sub BtnIesire_Click(sender As Object, e As EventArgs) Handles btnIesire.Click
        Try
            Close()
        Catch ex As Exception
            GlobalErrorLog.Write("DateUnitateForm.BtnIesire_Click", ex)
        End Try
    End Sub

    ' ── ANAF ────────────────────────────────────────────────────────────────────

    ' UI boundary (async void): TakeFromAnafAsync shows its own failures.
    Private Async Sub BtnAnaf_Click(sender As Object, e As EventArgs) Handles btnAnaf.Click
        Try
            Await TakeFromAnafAsync(False).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("DateUnitateForm.BtnAnaf_Click", ex)
        End Try
    End Sub

    ''' <summary>Takes the name, county, city and address from ANAF and writes them. <paramref name="k_automatic"/> = the window
    ''' did it by itself on opening (no question: nothing typed is lost); the button asks first, because it overwrites the typed fields.
    ''' Slice 0114-32: Friend, the ribbon button «Preia de la ANAF» of the settings window calls it.</summary>
    Friend Async Function TakeFromAnafAsync(k_automatic As Boolean) As Task
        Try
            If _working Then Return
            If Not k_automatic Then
                Dim k_question As String = "Denumirea, județul, orașul și adresa unității se iau de la ANAF, după codul fiscal din lista unităților, și se scriu imediat." & vbLf &
                                           "Ce ați scris în aceste câmpuri se înlocuiește; restul datelor rămân." & vbLf & "Continuați?"
                If KBotMessage.Show(Me, k_question, "Preia de la ANAF", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                    MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
            End If
            SetBusy(True)
            ntfMesaj.Clear()
            Dim k_taken As EFacturaFurnizor = Await _gate.RunAsync(
                Function() _api.TakeFurnizorFromAnafAsync(_cts.Token)).ConfigureAwait(True)
            If IsDisposed Then Return
            _furnizor = k_taken
            ShowFurnizor(k_taken)
            ntfMesaj.Show("Denumirea, județul, orașul și adresa au fost preluate de la ANAF. Completați restul datelor și apăsați «Salvează».", NoticeKind.Success)
            RaiseEvent FurnizorChanged(Me, EventArgs.Empty)
        Catch ex As OperationCanceledException
            ' The window was closed while the answer was on its way: nothing to show.
        Catch ex As ApiException
            If Not IsDisposed Then
                If k_automatic Then
                    ntfMesaj.Show("Datele unității nu sunt completate și nu s-au putut lua de la ANAF: " & ex.Message &
                                  " Completați-le de mână sau apăsați «Preia de la ANAF», apoi «Salvează».", NoticeKind.Warning)
                Else
                    KBotMessage.Show(Me, ex.Message, "Preia de la ANAF", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("DateUnitateForm.TakeFromAnafAsync", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Datele nu au putut fi preluate de la ANAF. Detalii în jurnalul de erori.", "Preia de la ANAF",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' ── Saving ──────────────────────────────────────────────────────────────────

    ' UI boundary (async void): SaveAsync shows every failure to the operator.
    Private Async Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("DateUnitateForm.BtnSalveaza_Click", ex)
        End Try
    End Sub

    ''' <summary>Checks the data and writes it (the button of the dialog, the ribbon «Salveaza» of the settings window). Every failure is shown to the operator here.</summary>
    Friend Async Function SaveAsync() As Task
        Try
            If _working Then Return
            Dim k_number As Integer
            If txtDen.Text.Trim().Length = 0 Then
                Problem("Denumirea unității este obligatorie.", txtDen)
                Return
            End If
            If txtCf.Text.Trim().Length = 0 Then
                Problem("Codul fiscal al unității este obligatoriu.", txtCf)
                Return
            End If
            If txtTel.Text.Length > 0 AndAlso Not New KBotInputMask(txtTel.InputMask).IsComplete(txtTel.Text) Then
                Problem("Telefonul trebuie să aibă zece cifre sau să rămână gol.", txtTel)
                Return
            End If
            If Not Integer.TryParse(txtNumar.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, k_number) OrElse k_number < 1 Then
                Problem("Primul număr de factură trebuie să fie un număr întreg, cel puțin 1.", txtNumar)
                Return
            End If
            Dim k_request As New EFacturaFurnizor() With {
                .Denumire = txtDen.Text.Trim(),
                .CodFiscal = txtCf.Text.Replace(" ", String.Empty).Trim().ToUpperInvariant(),
                .Adresa = txtAdresa.Text.Trim(),
                .Orasul = txtOras.Text.Trim(),
                .Judetul = CountyList.CodeOf(cmbJud),
                .Mail = txtMail.Text.Trim(),
                .Telefon = txtTel.Text.Trim(),
                .SerieFactura = txtSerie.Text.Replace(" ", String.Empty).Trim().ToUpperInvariant(),
                .NumarInitial = k_number,
                .AfiseazaPrimiteNoi = If(_furnizor IsNot Nothing, _furnizor.AfiseazaPrimiteNoi, False)}
            SetBusy(True)
            ntfMesaj.Clear()
            Dim k_saved As EFacturaFurnizor = Await _gate.RunAsync(
                Function() _api.SaveFurnizorAsync(k_request, _cts.Token)).ConfigureAwait(True)
            If IsDisposed Then Return
            _furnizor = k_saved
            ShowFurnizor(k_saved)
            ntfMesaj.Show("Datele unității au fost salvate.", NoticeKind.Success)
            RaiseEvent FurnizorChanged(Me, EventArgs.Empty)
        Catch ex As OperationCanceledException
            ' The window was closed during the save: nothing to show.
        Catch ex As ApiException
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Date Unitate", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("DateUnitateForm.SaveAsync", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Datele unității nu au putut fi salvate. Detalii în jurnalul de erori.", "Date Unitate",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    Private Sub Problem(k_text As String, k_field As Control)
        KBotMessage.Show(Me, k_text, "Date Unitate", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        k_field.Focus()
    End Sub

End Class
