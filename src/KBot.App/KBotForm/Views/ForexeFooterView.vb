Option Strict On
Imports System.Security.Cryptography.X509Certificates
Imports KBot.Common

''' <summary>
''' Banda FOREXE din subsolul shell-ului (felia 0034): starea conexiunii, progresul,
''' certificatul ales, ULTIMA linie de stare și butonul care deschide consola.
''' Înlocuiește <c>lblProgram</c> și înghite ce arăta <c>lblForexe</c>.
'''
''' <para>Butonul «Conectare» NU mai stă aici: a urcat în antetul shell-ului
''' (<c>MainForm.btnConectare</c>, prima celulă din <c>tlyHeader</c>), unde vorbește cu
''' ACELAȘI <see cref="ForexeController"/> — banda rămâne pur informativă.</para>
'''
''' <para>Suprafață PROASTĂ: nu vorbește cu robotul, ci doar cu <see cref="ForexeController"/> —
''' se abonează la evenimentele lui și îi cheamă intențiile. Descărcările NU pornesc de aici,
''' ci din arbore.</para>
'''
''' <para>Implementează <see cref="IThemedControl"/> pentru că are copii proprii: fără asta
''' <c>ThemeManager.Traverse</c> ar recurge în ei și regulile generice pe tip le-ar rescrie
''' culorile (vezi regula casei — a mușcat deja de două ori).</para>
''' </summary>
Public Class ForexeFooterView
    Implements IThemedControl

    Private _controller As ForexeController

    ''' <summary>Operatorul a cerut consola FOREXE (butonul de extindere).</summary>
    Public Event ExpandRequested As EventHandler

    Public Event ConectareForexeRequested As EventHandler
    Public Event ConectareForexeDefaultRequested As EventHandler
    ''' <summary>
    ''' Operatorul a cerut istoricul acțiunilor FOREXE (felia 0040). Banda rămâne proastă:
    ''' fereastra o deține și o arată shell-ul, exact ca pe consolă.
    ''' </summary>
    Public Event HistoryRequested As EventHandler

    Public Event ShowBrowserRequested As EventHandler

    ''' <summary>Slice 0098: the operator asked for the robot queue window (the shell owns it).</summary>
    Public Event QueueRequested As EventHandler

    Private _queue As RobotQueue

    Public Property LastUsedCertificate As X509Certificate2

    Public Sub New()
        InitializeComponent()
        ' Starea de repaus, pusă AICI și nu în designer: pe suprafața de proiectare cele două
        ' rămân vizibile (altfel operatorul n-ar mai avea ce apuca), iar la rulare pornesc
        ' ascunse. Fiind andocate la stânga, ascunse nu ocupă deloc lățime.
        pbProgress.Visible = False
        lblCert.Visible = False
        btnBrowser.Visible = False
        btnIstoric.Visible = False
        btnExtinde.Visible = False
        btnCoada.Visible = False
    End Sub

    ''' <summary>
    ''' Leagă banda de coordonator. Controalele stau în designer, deci coordonatorul nu poate
    ''' veni prin constructor — shell-ul îl dă după creare, o singură dată.
    ''' </summary>
    Public Sub Bind(controller As ForexeController)
        Try
            ArgumentNullException.ThrowIfNull(controller)
            If _controller IsNot Nothing Then Return   ' o singură legare

            _controller = controller
            AddHandler _controller.StateChanged, AddressOf Controller_StateChanged
            AddHandler _controller.ProgressChanged, AddressOf Controller_ProgressChanged
            AddHandler _controller.StatusChanged, AddressOf Controller_StatusChanged
            ' The «Arată browserul» switch (slice 0072) can flip while the band is on screen.
            AddHandler AppSettings.Changed, AddressOf AppSettings_Changed
            ActualizeazaStarea()
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.Bind", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0098: binds the queue button to the robot queue -- visible only while the queue has a
    ''' task, with the count of tasks (running + waiting) on it.
    ''' </summary>
    Public Sub BindQueue(queue As RobotQueue)
        Try
            ArgumentNullException.ThrowIfNull(queue)
            If _queue IsNot Nothing Then Return   ' one binding
            _queue = queue
            AddHandler _queue.Changed, AddressOf Queue_Changed
            RefreshQueueButton()
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.BindQueue", ex)
            Throw
        End Try
    End Sub

    Private Sub Queue_Changed(sender As Object, e As EventArgs)
        Try
            PeFirulDeUI(AddressOf RefreshQueueButton)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.Queue_Changed", ex)
        End Try
    End Sub

    Private Sub RefreshQueueButton()
        If _queue Is Nothing Then Return
        Dim total As Integer = _queue.Waiting.Count + If(_queue.Current Is Nothing, 0, 1)
        btnCoada.Visible = total > 0
        btnCoada.Text = If(_queue.IsPaused, $"Coadă {total} ‖", $"Coadă {total}")
    End Sub

    Private Sub BtnCoada_Click(sender As Object, e As EventArgs) Handles btnCoada.Click
        Try
            RaiseEvent QueueRequested(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.btnCoada_Click", ex)
        End Try
    End Sub

    ''' <summary>Desface abonamentele (chemat din Dispose — coordonatorul e singleton și
    ''' trăiește mai mult decât banda, deci un abonament rămas ar ține controlul în viață).</summary>
    Friend Sub Dezleaga()
        Try
            If _controller Is Nothing Then Return
            RemoveHandler _controller.StateChanged, AddressOf Controller_StateChanged
            RemoveHandler _controller.ProgressChanged, AddressOf Controller_ProgressChanged
            RemoveHandler _controller.StatusChanged, AddressOf Controller_StatusChanged
            RemoveHandler AppSettings.Changed, AddressOf AppSettings_Changed
            If _queue IsNot Nothing Then RemoveHandler _queue.Changed, AddressOf Queue_Changed
            _queue = Nothing
            _controller = Nothing
        Catch ex As Exception
            ' Frontieră de eliberare: nu rearuncăm din Dispose.
            GlobalErrorLog.Write("ForexeFooterView.Dezleaga", ex)
        End Try
    End Sub

    ' Raised on the thread that saved the settings (the settings window, UI); marshalled anyway.
    Private Sub AppSettings_Changed(sender As Object, e As EventArgs)
        Try
            PeFirulDeUI(AddressOf ActualizeazaStarea)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.AppSettings_Changed", ex)
        End Try
    End Sub

    ' ── Evenimentele coordonatorului (pot veni de pe firul robotului) ────

    Private Sub Controller_StateChanged(sender As Object, e As EventArgs)
        Try
            PeFirulDeUI(AddressOf ActualizeazaStarea)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.Controller_StateChanged", ex)
        End Try
    End Sub

    Private Sub Controller_ProgressChanged(sender As Object, procent As Integer)
        Try
            PeFirulDeUI(Sub() pbProgress.Value = Math.Max(0, Math.Min(100, procent)))
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.Controller_ProgressChanged", ex)
        End Try
    End Sub

    Private Sub Controller_StatusChanged(sender As Object, stare As String)
        Try
            PeFirulDeUI(Sub() lblStatus.Text = If(stare, String.Empty))
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.Controller_StatusChanged", ex)
        End Try
    End Sub

    ' Tot ce depinde de starea coordonatorului, într-un singur loc.
    Private Sub ActualizeazaStarea()
        If _controller Is Nothing Then Return
        Dim conectat As Boolean = _controller.IsConnected
        Dim ocupat As Boolean = _controller.IsBusy

        btnConectare.Enabled = Not conectat
        btnSelectieCertificate.Enabled = Not conectat
        ' The browser button is also the operator's to hide (slice 0072, «Setări» -> Aplicație).
        btnBrowser.Visible = conectat AndAlso AppSettings.Current.ShowBrowserButton
        btnExtinde.Visible = conectat
        'lblConexiune.Text = If(conectat, "● Forexe: conectat", "● Forexe: neconectat")

        ' Linia de stare — perechea lui lblStatus din KBOT_IPC (felia 0040). Sursa e ULTIMA stare
        ' știută de coordonator, aceeași pe care o împinge StatusChanged: la legare (când încă
        ' n-a venit niciun eveniment) banda arată repausul, nu un gol care pare defect.
        lblStatus.Text = If(_controller.LastStatus.Length > 0, _controller.LastStatus, "În așteptare...")

        Dim p = ThemeManager.Current.Palette
        'lblConexiune.ForeColor = If(conectat, p.SuccessColor, p.TextDimColor)

        ' Certificatul: eticheta apare DOAR după ce s-a ales unul. Fără certificat n-are ce
        ' spune, iar un «Certificat: —» permanent e zgomot, nu informație.
        Dim cert As String = _controller.CertificateName
        Dim areCert As Boolean = Not String.IsNullOrEmpty(cert)
        lblCert.Visible = areCert
        If areCert Then lblCert.Text = "Certificat: " & cert

        ' Bara de progres se vede DOAR cât rulează ceva; în repaus se retrage la zero și dispare
        ' (fiind andocată la stânga, nu lasă gol în urmă).
        pbProgress.Visible = ocupat OrElse _external
        If Not ocupat AndAlso Not _external Then pbProgress.Value = 0
    End Sub

    ' ── Lucru din afara coordonatorului (felia AV25-02) ──────────────────

    ' Robotul Finantare.Org are propriul runner, deci coordonatorul nu e ocupat: banda arată totuși ce face.
    Private _external As Boolean

    ''' <summary>
    ''' Slice AV25-02: shows the text of a job that the controller does not run, and moves the progress bar to <paramref name="k_percent"/>
    ''' (a negative percent leaves it where it is). May be called from any thread. Event boundary: logs and swallows.
    ''' </summary>
    Public Sub ShowExternal(k_text As String, k_percent As Integer)
        Try
            PeFirulDeUI(Sub()
                            _external = True
                            lblStatus.Text = If(k_text, String.Empty)
                            pbProgress.Visible = True
                            If k_percent >= 0 Then pbProgress.Value = Math.Max(0, Math.Min(100, k_percent))
                        End Sub)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.ShowExternal", ex)
        End Try
    End Sub

    ''' <summary>Slice AV25-02: the outside job is over; the strip shows the controller's own state again.</summary>
    Public Sub EndExternal()
        Try
            PeFirulDeUI(Sub()
                            _external = False
                            ActualizeazaStarea()
                        End Sub)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.EndExternal", ex)
        End Try
    End Sub

    ' ── Butoane ──────────────────────────────────────────────────────────

    Private Sub BtnExtinde_Click(sender As Object, e As EventArgs) Handles btnExtinde.Click
        Try
            RaiseEvent ExpandRequested(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.btnExtinde_Click", ex)
        End Try
    End Sub

    Private Sub BtnIstoric_Click(sender As Object, e As EventArgs) Handles btnIstoric.Click
        Try
            RaiseEvent HistoryRequested(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.btnIstoric_Click", ex)
        End Try
    End Sub

    ' ── Temă ─────────────────────────────────────────────────────────────

    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim p = scheme.Palette

            ' Banda stă pe cardul de status al shell-ului: transparentă, ca linia lui să se vadă.
            BackColor = Color.Transparent

            lblCert.ForeColor = p.TextDimColor
            lblStatus.ForeColor = p.TextDimColor

            ButtonStyles.ApplyTrans(btnExtinde, scheme)
            ButtonStyles.ApplyTrans(btnIstoric, scheme)
            ButtonStyles.ApplyTrans(btnBrowser, scheme)
            ButtonStyles.ApplyTrans(btnCoada, scheme)
            ButtonStyles.ApplyNormal(btnConectare, scheme)
            ButtonStyles.ApplyNormal(btnSelectieCertificate, scheme)

            ' Bara de progres e ea însăși IThemedControl, dar banda ASTA e la rândul ei una:
            ' ThemeManager nu recurge în copiii unui IThemedControl, deci schema trebuie
            ' împinsă mai departe cu mâna. Fără rândul ăsta bara ar rămâne pe culorile
            ' implicite la fiecare comutare (exact capcana din regulile casei).
            pbProgress.ApplyTheme(scheme)

            ' Culoarea pastilei de conexiune depinde de STARE, nu doar de schemă.
            ActualizeazaStarea()
            Invalidate()
        Catch ex As Exception
            ' Frontieră de UI (cascada de temă): logăm și înghițim.
            GlobalErrorLog.Write("ForexeFooterView.ApplyTheme", ex)
        End Try
    End Sub

    ' Trecerea pe firul de UI: evenimentele coordonatorului vin de pe firul robotului.
    Private Sub PeFirulDeUI(actiune As Action)
        If IsDisposed OrElse Disposing Then Return
        If Not IsHandleCreated Then Return
        If InvokeRequired Then
            BeginInvoke(actiune)
        Else
            actiune()
        End If
    End Sub

    Private Sub BtnSelectieCertificate_Click(sender As Object, e As EventArgs) Handles btnSelectieCertificate.Click
        Try
            'btnSelectieCertificate.Enabled = False
            'btnConectare.Enabled = False
            RaiseEvent ConectareForexeRequested(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.BtnSelectieCertificate_Click", ex)
        End Try
    End Sub

    Private Sub BtnBrowser_Click(sender As Object, e As EventArgs) Handles btnBrowser.Click
        Try
            RaiseEvent ShowBrowserRequested(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.btnBrowser_Click", ex)
        End Try
    End Sub

    Private Sub btnConectare_Click(sender As Object, e As EventArgs) Handles btnConectare.Click
        Try
            LastUsedCertificate = CertificateService.LoadLastUsedCertificate()
            If LastUsedCertificate IsNot Nothing Then
                RaiseEvent ConectareForexeDefaultRequested(Me, EventArgs.Empty)
            Else
                RaiseEvent ConectareForexeRequested(Me, EventArgs.Empty)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeFooterView.btnConectare_Click", ex)
        End Try
    End Sub
End Class
