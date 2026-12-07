Imports System
Imports System.Diagnostics
Imports System.IO
Imports System.Net.Http
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Forexe
Imports KBot.LocalStore
Imports KBot.Theming
Imports Microsoft.Extensions.DependencyInjection

Friend Module Program

    <STAThread>
    Friend Sub Main()
        ' Plase globale ÎNAINTE de orice form / message loop: nicio excepție ne-tratată
        ' din TOATĂ soluția (inclusiv codul importat FOREXE/Controls) nu se pierde.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
        AddHandler Application.ThreadException, AddressOf OnThreadException
        AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf OnUnhandledException
        AddHandler TaskScheduler.UnobservedTaskException, AddressOf OnUnobservedTaskException

        Try
            ' O singura instanta: al doilea proces ridica fereastra celui pornit deja si iese.
            If Not SingleInstance.TryAcquire() Then Return

            ' Setarile de folder se VALIDEAZA INAINTE DE ORICE, chiar inaintea temei
            ' (decizia D-O, 26.08.2026). Doua motive, amandoua practice:
            '
            '   * o cale configurata gresit trebuie sa opreasca LANSAREA, nu o ingestie
            '     ajunsa la jumatate. La prima folosire ar fi prea tarziu;
            '   * validarea CREEAZA folderele in care se scrie, deci tot ce vine dupa --
            '     jurnalul de erori inclusiv -- are unde sa scrie.
            '
            ' Niciodata o cadere tacuta pe implicit: un operator care a pus o cale si a
            ' primit-o pe cea veche a fost mintit, iar minciuna se descopera abia cand
            ' cauta un fisier care nu e unde l-a trimis.
            If Not ValideazaSetarileDeFolder() Then Return

            ' Slice 0078-05: the changes made once per machine after an update (ActiveX -> hosted
            ' Adobe window), before any window reads the settings they change.
            OneTimeActions.RunAll()

            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            ' PerMonitorV2 (0025-05), nu SystemAware. SystemAware citește DPI-ul monitorului
            ' PRINCIPAL o singură dată, la pornire, și nu-l mai actualizează: mutată pe un monitor
            ' cu altă scalare, fereastra e ÎNTINSĂ ca bitmap de Windows — exact aspectul „textul e
            ' mai gros și nu mai încape". PerMonitorV2 redimensionează și re-scalează real la
            ' fiecare schimbare de DPI.
            '
            ' Controalele K-BOT desenate de noi sunt pregătite: toate trec prin
            ' ThemeShapes.ScaleDpi(Me, …), care citește DeviceDpi la fiecare pictare, deci urmăresc
            ' DPI-ul nou fără cod în plus. NEVERIFICAT PE ECRAN: AdvancedTreeControl (netematizat,
            ' cu metrici proprii) și ferestrele fără chenar din KBotShellForm (WM_NCHITTEST /
            ' WM_GETMINMAXINFO) nu au fost privite la o schimbare de monitor.
            '
            ' Felia 0036: operatorul poate cere EXPLICIT calea cealaltă, din «Opțiuni temă».
            ' Bifa înseamnă „întinde-mi fereastra, Windows" — proporțiile ies identice cu cele de
            ' la proiectare (100%), cu prețul unui text mai moale la 150%. E o alegere, nu un
            ' implicit: fără bifă rămâne PerMonitorV2, exact ca până acum.
            '
            ' Setarea se citește AICI și nicăieri altundeva, fiindcă modul DPI al unui proces nu
            ' se mai poate schimba după prima fereastră — de aceea comutatorul din UI spune că
            ' cere repornire. Citirea trebuie deci să se facă înaintea lui ThemeManager.Initialize
            ' (care ar fi încărcat oricum aceeași valoare, dar prea târziu pentru apelul de mai jos).
            ThemeStore.LoadScaling()
            If AppScaling.DpiUnaware Then
                Application.SetHighDpiMode(HighDpiMode.DpiUnaware)
            Else
                Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)
            End If

            ' Tema: încarcă schema persistată (implicit Classic) ÎNAINTE de primul formular,
            ' apoi conectează subsistemele Forexe (RichTextBoxLogger) la ThemeManager.ThemeChanged.
            ThemeManager.Initialize()
            KBotTheme.WireSubsystems()

            ' From here on every KBotMessage.Show opens K-BOT's own themed message window instead of
            ' the native Windows box (KBot.Controls\MessageBox). Needs the theme, so after Initialize.
            KBot.Controls.KBotMessageBox.Install()

            ' The operator's switches (slice 0072, «Setări»). The FOREXE console verbosity is the
            ' one that has to be set BEFORE any console exists: RichTextBoxLogger starts on the
            ' build default (slice 0071) and only an explicit choice overrides it. The rest are
            ' read where they act (FeatureSwitches, the FOREXE band, the document hosts).
            If AppSettings.Current.VerboseLogging.HasValue Then
                RichTextBoxLogger.VerboseLogging = AppSettings.Current.VerboseLogging.Value
            End If

            ' Fontul de bază lipsește de pe mașină (felia 0052). Se spune O SINGURĂ DATĂ, aici,
            ' fiindcă e o proprietate a calculatorului, nu a ferestrei: aplicația merge înainte pe
            ' fontul de sistem, dar formularele au fost proiectate pe Calibri, deci măsurile lor nu
            ' se mai potrivesc și operatorul trebuie să știe de ce arată altfel. Tăcerea aici ar
            ' produce exact defectul pe care felia îl repară, doar că fără nicio explicație.
            If KBotFonts.IsFallback Then
                KBotMessage.Show(KBotFonts.MissingFontMessage, KBotFonts.MissingFontCaption,
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            ' Zona de lucru a PDF-urilor NESEMNATE (felia 0041) se golește la fiecare pornire.
            ' Ele sunt artefacte DERIVATE — se regenerează prin XfaWriter ori de câte ori
            ' operatorul cere să le vadă — deci un rest de la sesiunea trecută n-are nicio
            ' valoare și ar putea fi vechi. Cache-ul PDF-urilor SEMNATE (DdfPdfRoot / OrdPdfRoot)
            ' NU se atinge aici: acolo regula e „se înlocuiește doar când suma nu corespunde".
            ' Wipe NU aruncă niciodată (un fișier ținut deschis de Adobe se sare cu avertisment).
            TempPdfStore.Wipe()

            Dim services As New ServiceCollection()
            ConfigureServices(services)

            Using provider As ServiceProvider = services.BuildServiceProvider()
                ' Slice 0112-04: the «send the error» button of the message window needs the session and the API.
                MessageErrorReporter.Install(provider)
#If DEBUG Then
                ' Pe Debug, dezvoltatorul alege fereastra de pornire dintr-o listă tematizată
                ' (StartupLauncherForm). Apare DOAR în build-ul Debug; Release-ul nu are nicio
                ' alegere de făcut.
                '
                ' A Debug build INSTALLED on another PC (publish-debug.ps1 leaves a marker file next to
                ' the exe) checks exactly like Release, so a test copy cannot silently fall behind.
                ' A Debug run from the developer's own bin\Debug has no marker and never checks: it
                ' would overwrite itself. Same flow as Release below.
                Dim k_updatePending As Boolean = False
                If AppUpdateService.IsPublishedDebug Then
                    Dim k_updates As AppUpdateService = provider.GetRequiredService(Of AppUpdateService)()
                    ResolveClientKindAtStartup(k_updates)
                    If k_updates.RunStartupCheck() Then Return
                    k_updatePending = Not ClientProfile.AccessKnown
                End If
                RunLauncher(provider, k_updatePending)
#Else
                ' Release, BEFORE the login gate: the update check (slice 0067). True = the updater
                ' was started (or a mandatory update was refused) and the process exits now, so
                ' the files can be replaced. An unreachable server never blocks startup: it is
                ' logged and login follows. Debug never checks: a dev build with a lower
                ' FileVersion would overwrite itself.
                '
                ' Slice 0104: the check asks for the package of the client's own kind (with / without
                ' the Access components), so the server is asked FIRST what kind the remembered e-mail
                ' is. No remembered e-mail, or no answer: the check waits and the login window runs it
                ' as soon as the operator has typed an e-mail the server answers for.
                Dim updates As AppUpdateService = provider.GetRequiredService(Of AppUpdateService)()
                ResolveClientKindAtStartup(updates)
                If updates.RunStartupCheck() Then Return
                ' Then the only way in is the login gate before the shell.
                RunShellWithLogin(provider, updateCheckPending:=Not ClientProfile.AccessKnown)
#End If
            End Using

        Catch ex As Exception
            ' Erori la pornire (DI / construcție formă), în afara message loop-ului.
            GlobalErrorLog.Write("Main.Startup", ex)
            ShowFatal(ex)
        Finally
            SingleInstance.Release()
            ' Slice 0104-02: the Office Access driver crashes while the process unloads it, so a process that used it
            ' ends here, now, instead of by returning (see FastExit). Last statement of the application: everything
            ' above has been closed. Must stay inside Finally -- the Return statements above skip anything after it.
            FastExit.TerminateIfOfficeDriverLoaded()
        End Try
    End Sub

#If DEBUG Then
    ''' <summary>
    ''' Fereastra de pornire (Debug) și dispecerul ei. Launcher-ul e MODAL și se închide COMPLET
    ''' înainte să pornească ceva — bucla de mesaje a ferestrei alese rulează abia după, exact ca
    ''' la LoginForm.
    '''
    ''' O cheie necunoscută ARUNCĂ: dacă cineva adaugă o pornire în <c>StartupLauncherForm.PORNIRI</c>
    ''' și uită dispecerul, trebuie să afle imediat, nu să vadă un proces care iese tăcut.
    ''' </summary>
    Private Sub RunLauncher(provider As ServiceProvider, k_updatePending As Boolean)
        Dim alegere As String
        Using launcher As New StartupLauncherForm()
            AppScreen.SetReference(launcher)   ' the first window: every dialog after it lands on its screen (slice 0062)
            If launcher.ShowDialog() <> DialogResult.OK Then Return   ' renunțare -> ieșim curat
            alegere = launcher.Alegere
        End Using

        Select Case alegere
            Case StartupLauncherForm.KEY_APLICATIE
                RunShellWithLogin(provider, k_updatePending)
            Case StartupLauncherForm.KEY_APLICATIE_SIMULAT
                ' Slice 0125: the same application, but FOREXE is answered by SimulatedForexeRunner. The switch is read
                ' when the runner is first resolved, which happens inside the shell, after this line.
                SimulatedForexeSwitch.Active = True
                RunShellWithLogin(provider, k_updatePending)
            Case StartupLauncherForm.KEY_BANC
                RunHarness(provider)
            Case StartupLauncherForm.KEY_JURNALE
                ' Jurnalele, singure: fără autentificare (citesc fișiere locale) și fără shell.
                ' Grupul de jurnale de server rămâne acolo, dar fără sesiune apelul lui va pica —
                ' și o spune în notificarea proprie, ca orice altă cădere de server.
                Dim jurnale As LogViewerForm = provider.GetRequiredService(Of LogViewerForm)()
                AppScreen.SetReference(jurnale)
                Application.Run(jurnale)
            Case StartupLauncherForm.KEY_ACCESS
                ' Slice 0104-02: the Access probe window alone -- no login, no shell, no services beyond the settings.
                Using probe As New Global.KBot.DevHarness.AccessProbeForm()
                    AppScreen.SetReference(probe)
                    Application.Run(probe)
                End Using
            Case Else
                Throw New ArgumentException("Pornire necunoscută în launcher: «" & If(alegere, "<nimic>") & "».")
        End Select
    End Sub

    ' Calea "Banc de probă" (Debug): fereastra-rădăcină a buclei de mesaje este harness-ul.
    ' MainForm-ul se deschide din harness la cerere (un singur exemplar, re-deschis dacă a
    ' fost închis). La ÎNCHIDEREA harness-ului (pagina de teste) închidem și MainForm-ul, ca
    ' Application.Run să se termine curat și procesul să revină în VB.NET — fără fereastră
    ' orfană sau dispose în ordine greșită a serviciilor DI.
    Private Sub RunHarness(provider As ServiceProvider)
        Try
            Dim harness As Global.KBot.DevHarness.DevHarnessForm = provider.GetRequiredService(Of Global.KBot.DevHarness.DevHarnessForm)()

            Dim harnessMain As KbotForm = Nothing
            harness.OpenMainFormAction =
                Sub()
                    If harnessMain Is Nothing OrElse harnessMain.IsDisposed Then
                        harnessMain = provider.GetRequiredService(Of KbotForm)()
                        AddHandler harnessMain.FormClosed, Sub() harnessMain = Nothing
                    End If
                    harnessMain.Show()
                    harnessMain.BringToFront()
                End Sub

            ' Vizualizatorul de jurnale, deschis nemodal din butonul «Jurnale» al bancului — o
            ' singură fereastră, re-deschisă dacă a fost închisă, exact ca shell-ul de mai sus.
            Dim harnessLogs As LogViewerForm = Nothing
            harness.OpenLogViewerAction =
                Sub()
                    If harnessLogs Is Nothing OrElse harnessLogs.IsDisposed Then
                        harnessLogs = provider.GetRequiredService(Of LogViewerForm)()
                        AddHandler harnessLogs.FormClosed, Sub() harnessLogs = Nothing
                    End If
                    harnessLogs.Show()
                    harnessLogs.BringToFront()
                End Sub

            AddHandler harness.FormClosed,
                Sub()
                    If harnessMain IsNot Nothing AndAlso Not harnessMain.IsDisposed Then harnessMain.Close()
                    If harnessLogs IsNot Nothing AndAlso Not harnessLogs.IsDisposed Then harnessLogs.Close()
                End Sub

            AppScreen.SetReference(harness)   ' the bench is the application's window while it runs (slice 0062)
            Application.Run(harness)   ' se termină când harness-ul (pagina de teste) se închide
        Catch ex As Exception
            GlobalErrorLog.Write("Program.RunHarness", ex)
            Throw
        End Try
    End Sub
#End If

    ' Poarta de login -> shell (MainForm) -> logout best-effort la închidere.
    ' Folosită de calea Release și de opțiunea "Login" din dialogul de start Debug.
    ' LoginForm e MODAL (ShowDialog): se închide COMPLET înainte ca MainForm să se deschidă
    ' (Application.Run(MainForm) rulează abia după). La închiderea MainForm-ului bucla se
    ' termină și procesul revine în VB.NET; dacă login-ul e anulat, ieșim fără shell.
    ' Slice 0078 -- UI boundary (async void from the Shown handler): log and swallow.
    Private Async Sub RetryPendingPdfUploads(shell As Form, api As IApiClient)
        Try
            Dim result As PendingRetryResult = Await PendingPdfUploads.RetryAllAsync(api).ConfigureAwait(True)
            If result.Left.Count = 0 Then
                If result.Lines.Count > 0 Then SigningMessages.ShowRetrySummary(shell, result.Lines)
            Else
                ' Slice 0088-04: without this question an entry the server can never take (its
                ' document was deleted) comes back at every start.
                SigningMessages.AskDeletePending(shell, result)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("Program.RetryPendingPdfUploads", ex)
        End Try
    End Sub

    ' Slice 0104: asks the server what kind of client the e-mail of the last login is, before the update
    ' check. Nothing remembered (first start, or the memory is switched off) = nothing to ask. A server
    ' that does not answer is logged by the service and leaves the kind unknown.
    Private Sub ResolveClientKindAtStartup(updates As AppUpdateService)
        Try
            If Not AppSettings.Current.RememberLastLogin Then Return
            Dim email As String = LastLoginStore.Load().Username
            If String.IsNullOrWhiteSpace(email) Then Return
            Using cts As New CancellationTokenSource(TimeSpan.FromSeconds(10))
                Task.Run(Function() updates.ResolveAccessAsync(email, cts.Token)).GetAwaiter().GetResult()
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("Program.ResolveClientKindAtStartup", ex)
        End Try
    End Sub

    Private Sub RunShellWithLogin(provider As ServiceProvider, Optional updateCheckPending As Boolean = False)
        Try
            ' Slice 0000-01: help is on from the login window onwards (F1 and «?»).
            HelpService.Install(provider.GetRequiredService(Of HelpService)())

            Using login As LoginForm = provider.GetRequiredService(Of LoginForm)()
                AppScreen.SetReference(login)
                login.UpdateCheckPending = updateCheckPending
                ' Slice TRAY-01: started by the tray for a document of a unit? Sign in on that unit.
                Dim k_trayRequest As TrayRequest = TrayRequest.Peek(TrayRequestHub.MaxAge)
                If k_trayRequest IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(k_trayRequest.Dc) Then
                    login.PreferredDc = k_trayRequest.Dc
                End If
                If login.ShowDialog() <> DialogResult.OK Then
                    Return   ' anulat (sau actualizarea a pornit: login.ExitForUpdate) -> ieșim fără a lansa shell-ul
                End If
                login.Dispose()   ' nu mai avem nevoie de login, eliberăm resursele
            End Using

            Dim session As SessionContext = provider.GetRequiredService(Of SessionContext)()
            Dim authApi As IAuthApi = provider.GetRequiredService(Of IAuthApi)()
            Dim api As IApiClient = provider.GetRequiredService(Of IApiClient)()
            KBot.Xfa.TemplateDownloader.TokenProvider = Function() session.Token

            ' AvacontMain step 1: the main window hosts the shell (KbotForm) as its page.
            ' 30.10.2026: a director gets this same window, narrowed to the FOREXE part and to DDF / ORD / CAB notes
            ' (DirectorMode). The separate list window of slice 0081-06 (DirectorForm) is switched off, not deleted:
            ' it stays registered below and is no longer opened here.
            ' Slice 0124-06: a Secretar / Administrator gets the narrowed window (their documents and nothing else), not the main one.
            Dim k_restricted As Boolean = DeSemnatRestransForm.EsteRolRestrans(session)
            Dim shell As Form = If(k_restricted, CType(provider.GetRequiredService(Of DeSemnatRestransForm)(), Form),
                                   CType(provider.GetRequiredService(Of AvacontMain)(), Form))
            Dim k_kbotShell As KbotForm = TryCast(shell, AvacontMain)?.Shell
            If k_kbotShell IsNot Nothing Then
                ' The PDF template download runs on a worker thread outside ApiClient: on a 401 it asks the shell
                ' (UI thread) to re-sign the operator in, then retries once.
                KBot.Xfa.TemplateDownloader.ReauthenticateHook =
                    Function() DirectCast(k_kbotShell.Invoke(New Func(Of Task(Of Boolean))(AddressOf k_kbotShell.EnsureSessionAsync)), Task(Of Boolean)).Result
            End If
            AppScreen.SetReference(shell)   ' the shell replaces the login as the application's window (slice 0062)
            ' Slice 0078: signed PDFs whose upload failed earlier are retried once the shell is up.
            If Not k_restricted Then AddHandler shell.Shown, Sub(s, e) RetryPendingPdfUploads(shell, api)
            ' Slice TRAY-01: the tray application (documents to sign above the clock) is started from here, and what it asked
            ' of K-BOT is answered once the window has finished appearing (posted, not run inside the Shown event).
            TrayRequestHub.StartTray()
            Dim k_trayHub As TrayRequestHub = Nothing
            Dim k_main As AvacontMain = TryCast(shell, AvacontMain)
            If k_main IsNot Nothing Then
                k_trayHub = New TrayRequestHub(k_main)
                AddHandler shell.Shown, Sub(s, e) shell.BeginInvoke(New Action(AddressOf k_trayHub.Start))
            End If
            Try
                Application.Run(shell)
            Finally
                k_trayHub?.Dispose()
                ' Slice 0078-11: the Adobe processes K-BOT started do not outlive it (no ghosts in the Task Manager).
                KBot.Controls.AdobeProcessRegistry.Shutdown()
                ' Slice 0078-15: the local signed copies that were still locked by Adobe go now that it is gone.
                ReaderHostPreview.DeleteLeftoversAtExit()
            End Try

            'trebuie sa aduca in prim plan fereastra main, daca loginul a fost facut cu succes si s-a inchis formularul login

            ' --- logout best-effort la închidere (sink terminal; NU rearunca la ieșire). ---
            ' Citește token-ul curent din sesiune — cel post-reauth, dacă a existat un re-login.
            If session.IsAuthenticated AndAlso Not String.IsNullOrEmpty(session.Token) Then
                Try
                    Using cts As New CancellationTokenSource(TimeSpan.FromSeconds(5))
                        authApi.LogoutAsync(session.Token, cts.Token).GetAwaiter().GetResult()
                    End Using
                Catch ex As Exception
                    GlobalErrorLog.Write("Logout la închidere", ex)
                End Try
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("Program.RunShellWithLogin", ex)
            Throw
        End Try
    End Sub

    ' ---------- plase globale de erori + dialog fatal ----------
    ''' <summary>
    ''' Verifică setările de folder și creează folderele în care se scrie. Întoarce False
    ''' dacă aplicația nu poate porni — apelantul iese, fără fereastră principală.
    ''' </summary>
    ''' <remarks>
    ''' Graniță de UI: nu re-aruncă. Mesajul e cel din <see cref="SetariFoldereException"/>,
    ''' care numește SETAREA și CALEA, nu doar faptul că ceva n-a mers — un «acces refuzat»
    ''' fără cale nu-i spune operatorului ce să corecteze.
    '''
    ''' Problemele NEblocante ale fișierului (o cheie necunoscută, un JSON stricat pe care
    ''' s-a căzut pe implicite) se scriu în jurnal ACUM: <c>SetariFoldere.Incarca</c> nu are
    ''' voie să logheze, fiindcă jurnalul stă tocmai în folderul pe care el îl rezolvă.
    ''' </remarks>
    Private Function ValideazaSetarileDeFolder() As Boolean
        Try
            KBotPaths.ValideazaFoldere()
            For Each problema As String In KBotPaths.Foldere.Probleme
                GlobalErrorLog.Write("Program.SetariFoldere",
                                     New InvalidOperationException(problema))
            Next
            Return True

        Catch ex As SetariFoldereException
            GlobalErrorLog.Write("Program.ValideazaSetarileDeFolder", ex)
            KBotMessage.Show(ex.Message, "K-BOT — setări de folder",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False

        Catch ex As Exception
            GlobalErrorLog.Write("Program.ValideazaSetarileDeFolder", ex)
            KBotMessage.Show(
                "Setările de folder nu s-au putut verifica: " & ex.Message,
                "K-BOT — setări de folder", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Sub OnThreadException(sender As Object, e As ThreadExceptionEventArgs)
        GlobalErrorLog.Write("Application.ThreadException", e.Exception)
        ShowFatal(e.Exception)
    End Sub

    Private Sub OnUnhandledException(sender As Object, e As UnhandledExceptionEventArgs)
        Dim ex As Exception = TryCast(e.ExceptionObject, Exception)
        GlobalErrorLog.Write("AppDomain.UnhandledException (terminating=" & e.IsTerminating.ToString() & ")", ex)
        ShowFatal(ex)
    End Sub

    Private Sub OnUnobservedTaskException(sender As Object, e As UnobservedTaskExceptionEventArgs)
        GlobalErrorLog.Write("TaskScheduler.UnobservedTaskException", e.Exception)
        e.SetObserved()   ' marcat observat DUPĂ logare (deja suprafațat)
    End Sub

    Private Sub ShowFatal(ex As Exception)
        Try
            Dim logFile As String = LogPaths.Combine("harness_errors.log")
            Dim msg As String = "Eroare neașteptată. Detalii complete în:" & Environment.NewLine & logFile &
                                Environment.NewLine & Environment.NewLine & If(ex IsNot Nothing, ex.Message, "<necunoscut>")
            KBotMessage.Show(msg, "K-BOT — eroare", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch dialogEx As Exception
            ' SINK TERMINAL: dialogul nu poate fi afișat (ex. fără UI pe firul curent).
            ' Eroarea principală e deja în harness_errors.log; suprafațăm pe Trace, NU rearuncăm.
            Trace.WriteLine("ShowFatal dialog failure: " & dialogEx.Message)
        End Try
    End Sub

    ' Nu are Try/Catch propriu: ruleaza EXCLUSIV in interiorul Try-ului din Main
    ' (compozitia DI la pornire), deci orice esec e deja prins + logat acolo ->
    ' ShowFatal. Un wrapper aici ar dubla doar logarea.
    Private Sub ConfigureServices(services As IServiceCollection)
        ' Context de sesiune (înlocuiește glob*): singleton gol, populat de login
        ' (LoginForm -> Populate). ApiClient citește token-ul din aceeași instanță.
        services.AddSingleton(Of SessionContext)()
        ' The history of opened machete: per operator and unit, in memory only -- it starts empty on every run.
        services.AddSingleton(Of MachetaHistory)(
            Function(sp)
                Dim k_session As SessionContext = sp.GetRequiredService(Of SessionContext)()
                Return New MachetaHistory(New MemoryMachetaHistoryStore(),
                    Function() If(String.IsNullOrEmpty(k_session.OperatorName) OrElse String.IsNullOrEmpty(k_session.DbName),
                                  String.Empty, k_session.OperatorName & "__" & k_session.DbName))
            End Function)
        services.AddSingleton(Of MachetaRegistry)()

        ' Adresa serverului e o constantă în ApiOptions (hostname public, ne-secret).
        ' Nimic despre adresă nu se mai citește din mediu / config de pe PC-ul clientului.
        services.AddSingleton(New ApiOptions())

        ' HttpClient tipat: BaseAddress + Timeout din ApiOptions (token-ul bearer merge
        ' per-request din ApiClient/AuthApi). Gardă https: refuzăm orice adresă ne-https,
        ' ca un token să nu plece niciodată necriptat. Prinde doar o editare greșită
        ' viitoare a constantei — aruncă la pornire, prins de plasele globale -> ShowFatal.
        ' Slice 0098: every request passes the server gate (held while the FOREXE robot runs a
        ' workflow). The gate handler also carries the timeout, counted AFTER the wait -- hence the
        ' infinite HttpClient.Timeout (see ServerGateHandler).
        services.AddSingleton(Of ServerGate)()
        services.AddSingleton(Of HttpClient)(
            Function(sp)
                Dim opt As ApiOptions = sp.GetRequiredService(Of ApiOptions)()
                opt.EnsureHttpsBaseUrl()
                Dim handler As New ServerGateHandler(sp.GetRequiredService(Of ServerGate)(),
                                                     TimeSpan.FromSeconds(opt.TimeoutSeconds),
                                                     New HttpClientHandler())
                Dim client As New HttpClient(handler) With {.BaseAddress = New Uri(opt.BaseUrl)}
                client.Timeout = System.Threading.Timeout.InfiniteTimeSpan
                Return client
            End Function)
        services.AddSingleton(Of IApiClient, ApiClient)()

        ' Client de login (felia login). Fără stare — refolosește HttpClient + ApiOptions.
        services.AddSingleton(Of IAuthApi, AuthApi)()

        ' Slice 0097-13: sign-in with the ANAF token and its enrolment (the certificate host).
        services.AddSingleton(Of ICertificateAuthApi, CertificateAuthApi)()

        ' Update channel (slice 0067): two public GETs on the same HttpClient, and the service
        ' that holds the conversation with the operator. Startup calls it on Release only; the
        ' «Caută actualizări» buttons call it from anywhere.
        services.AddSingleton(Of IUpdateApi, UpdateApi)()
        ' Slice 0104: what kind of client the e-mail is (with / without Access) -- asked before the
        ' update check, which then asks for the package of that kind. Public, like the update calls.
        services.AddSingleton(Of IAccessTypeApi, AccessTypeApi)()
        services.AddSingleton(Of AppUpdateService)()

        ' Stocare temporară (SQLite in-memory).
        services.AddSingleton(Of ITempStore, SqliteTempStore)()

        ' Procesorul Excel pentru workflow-urile FOREXE: un mic pod către ApiClient, ca
        ' tot HTTP-ul să stea într-un singur loc. FOREXE nu depinde de KBot.Api — primește
        ' doar acest Func (ExcelJob din KBot.Common, văzut de ambele straturi).
        services.AddSingleton(Of Func(Of ExcelJob, CancellationToken, Task(Of String)))(
            Function(sp)
                Return Function(job As ExcelJob, ct As CancellationToken)
                           Return sp.GetRequiredService(Of IApiClient)().ProcessExcelAsync(job, ct)
                       End Function
            End Function)

        ' Slice 0076: the id markers the FOREXE page writes into a reservation's motive / a
        ' reception's description. Same bridge shape as the Excel one: ApiClient does the HTTP,
        ' FOREXE only receives the Func (tip, cod) -> marker text.
        services.AddSingleton(Of IMarcajApi)(
            Function(sp) DirectCast(sp.GetRequiredService(Of IApiClient)(), IMarcajApi))
        ' Slice 0114-26: freeing the reservations linked to a revision that does not cover them (Rezervari view).
        services.AddSingleton(Of IRezervariLegaturiApi)(
            Function(sp) DirectCast(sp.GetRequiredService(Of IApiClient)(), IRezervariLegaturiApi))
        ' The captures of the FOREXE page (operator, 28.09.2026), uploaded by the shell after
        ' the ingest has written the records they hang off.
        services.AddSingleton(Of IForexeCapturiApi)(
            Function(sp) DirectCast(sp.GetRequiredService(Of IApiClient)(), IForexeCapturiApi))
        ' Operator, 28.09.2026: the marker text is also kept here as it goes out. The pictures
        ' K-BOT takes beside the save hang off the ids it names, and a reception's pair cannot
        ' be asked for twice - a second request would reserve a snapshot that never existed.
        services.AddSingleton(Of MarcajeRecente)()
        services.AddSingleton(Of Func(Of String, String, CancellationToken, Task(Of String)))(
            Function(sp)
                Return Async Function(tip As String, cod As String, ct As CancellationToken)
                           ' Slice 0114-26: the check that a reservation may begin is not a marker - nothing to keep.
                           ' "ok" lets it begin; a refusal of the server (409: the angajament still has reservations
                           ' without a revision) comes back as "blocat:" + the reason, which the page shows. Any
                           ' other failure is thrown, and the FOREXE side lets the reservation begin.
                           ' Slice 0097-16: both requests go through the window's re-login net; the FOREXE side may be working for
                           ' longer than the session lives. Without a login nothing is let through: the operator presses again.
                           Const k_neconectat As String = "K-BOT nu s-a putut reconecta la server. Apăsați din nou și autentificați-vă."
                           Dim k_marker As IMarcajApi = sp.GetRequiredService(Of IMarcajApi)()
                           If String.Equals(tip, MarcajeRecente.TipVerificaRezervare, StringComparison.Ordinal) Then
                               Try
                                   Return Await ShellReauth.Gate.RunAsync(Function() k_marker.RezervaMarcajAsync(tip, cod, ct))
                               Catch ex As ApiException When ex.StatusCode.HasValue AndAlso ex.StatusCode.Value = 409
                                   GlobalErrorLog.Write("Program.VerificaRezervare", ex)
                                   Return "blocat:" & ex.Message
                               Catch ex As ApiException When ex.StatusCode.GetValueOrDefault() = 401
                                   GlobalErrorLog.Write("Program.VerificaRezervare", ex)
                                   Return "blocat:" & k_neconectat
                               End Try
                           End If
                           Dim marcaj As String
                           Try
                               marcaj = Await ShellReauth.Gate.RunAsync(Function() k_marker.RezervaMarcajAsync(tip, cod, ct))
                           Catch ex As ApiException When ex.StatusCode.GetValueOrDefault() = 401
                               GlobalErrorLog.Write("Program.RezervaMarcaj", ex)
                               Return MarcajeRecente.PrefixSalvareOprita & k_neconectat
                           End Try
                           sp.GetRequiredService(Of MarcajeRecente)().Pune(tip, cod, marcaj)
                           Return marcaj
                       End Function
            End Function)

        ' Executor FOREXE (in-process).
#If DEBUG Then
        ' Slice 0125 (Debug only): "Aplicatia cu FOREXE simulat" in the start window turns the switch on before
        ' the shell is built; the real runner stays registered, so the normal start is unchanged.
        services.AddSingleton(Of ForexeRunner)()
        services.AddSingleton(Of IForexeRunner)(
            Function(sp) If(SimulatedForexeSwitch.Active,
                            DirectCast(New SimulatedForexeRunner(
                                sp.GetRequiredService(Of Func(Of String, String, CancellationToken, Task(Of String)))()), IForexeRunner),
                            sp.GetRequiredService(Of ForexeRunner)()))
#Else
        services.AddSingleton(Of IForexeRunner, ForexeRunner)()
#End If

        ' Coordonatorul FOREXE (felia 0034) — SINGLETON, ca runner-ul: ține sesiunea, progresul,
        ' certificatul ales și depozitul local de rezultate. Cele două suprafețe de UI (banda din
        ' subsolul shell-ului și consola) se leagă la el, nu la runner.
        services.AddSingleton(Of ForexeController)()

        ' Slice 0000-01: the help (topics, F1, the «?» of every caption bar, the help window).
        ' Slice 0000-21: the questions typed there go to the server through ApiClient too.
        services.AddSingleton(Of IHelpFeedbackApi)(
            Function(sp) DirectCast(sp.GetRequiredService(Of IApiClient)(), IHelpFeedbackApi))
        services.AddSingleton(Of HelpService)()

        ' Slice CHAT-08: the shared chat (the robot of the opening page and its speech bubble). ApiClient does the HTTP;
        ' the service is the one object that polls and tells the page.
        services.AddSingleton(Of IChatApi)(
            Function(sp) DirectCast(sp.GetRequiredService(Of IApiClient)(), IChatApi))
        services.AddSingleton(Of ChatService)()

        ' Slice 0112-04: an error message can be sent to the server from the title bar of the message window.
        services.AddSingleton(Of IErrorReportApi)(
            Function(sp) DirectCast(sp.GetRequiredService(Of IApiClient)(), IErrorReportApi))

        ' Forms.
        services.AddTransient(Of KbotForm)()
        services.AddTransient(Of AvacontMain)()
        services.AddTransient(Of DirectorForm)()
        services.AddTransient(Of DeSemnatRestransForm)()
        services.AddTransient(Of LoginForm)()
        ' Vizualizatorul de jurnale (felia 0031-04). Transient: se deschide nemodal din meniul
        ' butonului de opțiuni al shell-ului și modal din bancul de probă — două vieți diferite,
        ' deci două instanțe. Primește IApiClient, deci vede și grupul de jurnale de SERVER.
        services.AddTransient(Of LogViewerForm)(
            Function(sp) New LogViewerForm(sp.GetRequiredService(Of IApiClient)()))

        ' Fabrică de LoginForm pentru re-login la 401 (MainForm.WithReauth) — fără
        ' service-locator în MainForm.
        services.AddSingleton(Of Func(Of LoginForm))(
            Function(sp) Function() sp.GetRequiredService(Of LoginForm)())

        ' The settings window (slice 0072): transient, opened modeless from the shell's
        ' options menu through the same factory pattern as LoginForm.
        services.AddTransient(Of SetariForm)()
        services.AddSingleton(Of Func(Of SetariForm))(
            Function(sp) Function() sp.GetRequiredService(Of SetariForm)())

#If DEBUG Then
        ' Banc de probă (Dev Harness) — doar pe Debug.
        services.AddTransient(Of Global.KBot.DevHarness.DevHarnessForm)()
        ' Puntea prin care proba vizuală a jurnalelor deschide fereastra din KBot.App fără ca
        ' bancul să refere KBot.App (vezi ILogViewerLauncher).
        services.AddSingleton(Of Global.KBot.DevHarness.ILogViewerLauncher)(
            Function(sp) New LogViewerLauncher(sp))
#End If
    End Sub

End Module
