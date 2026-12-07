Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Security.Cryptography.X509Certificates
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Forexe
Imports KBot.Theming
' CertificateSelectionForm e în namespace global (din KBot.Forexe).

''' <summary>
''' Coordonatorul FOREXE (felia 0034) — SINGURUL loc care vorbește cu <see cref="IForexeRunner"/>.
''' Ține ciclul de viață al sesiunii, progresul, starea, anularea, certificatul ales și depozitul
''' local de rezultate. Cele două suprafețe de UI (banda din subsolul shell-ului și fereastra de
''' consolă) sunt PROSTE: se leagă la evenimentele de aici și cheamă intențiile de aici.
'''
''' <para>Singleton, ca runner-ul: starea unei sesiuni de browser nu are ce căuta într-un
''' formular care se poate închide.</para>
''' </summary>
Partial Public NotInheritable Class ForexeController

    Private ReadOnly _runner As IForexeRunner
    Private ReadOnly _session As SessionContext
    Private ReadOnly _store As New WorkflowResultStore()

    ' Un CancellationTokenSource per operație (butonul «Anulează» din consolă îl folosește).
    Private _cts As CancellationTokenSource
    Private _certificat As X509Certificate2
    Private _busy As Boolean
    Private _ultimulProcent As Integer
    Private _ultimaStare As String = String.Empty

    ' Why the LAST intent came back empty, or String.Empty when nothing went wrong.
    ' Slice 0057. A download can return Nothing for two very different reasons: the robot
    ' failed (or the workflow stopped itself because the angajament is not in the FOREXE
    ' list), or the operator simply cancelled the certificate dialog. The shell shows a
    ' message box for the first and stays quiet for the second, so the two must be told
    ' apart -- and a cancel deliberately leaves this EMPTY.
    Private _ultimulEsec As String = String.Empty

    ' Slice 0098: closed around every robot run, so no request reaches the server meanwhile.
    ' Nothing in a harness built without it -- then runs are simply not gated.
    Private ReadOnly _gate As ServerGate

    ''' <summary>
    ''' Fereastra-părinte pentru dialogurile modale (alegerea certificatului). O pune
    ''' shell-ul după creare; fără ea dialogul s-ar deschide fără proprietar.
    ''' </summary>
    Public Property Owner As IWin32Window

    ''' <param name="marcaje">
    ''' The markers handed to the FOREXE page, kept so the pictures taken beside a save can
    ''' hang off the same ids (operator, 28.09.2026). Optional: a harness without it simply
    ''' files its pictures without a number, and says so.
    ''' </param>
    ''' <param name="gate">Slice 0098: the server gate (see <see cref="RunGatedAsync"/>).</param>
    Public Sub New(runner As IForexeRunner, session As SessionContext,
                   Optional marcaje As MarcajeRecente = Nothing,
                   Optional gate As ServerGate = Nothing,
                   Optional k_authApi As IAuthApi = Nothing)
        ArgumentNullException.ThrowIfNull(runner)
        ArgumentNullException.ThrowIfNull(session)
        _runner = runner
        _session = session
        _authApi = k_authApi
        _marcaje = If(marcaje, New MarcajeRecente())
        _gate = gate
        ' The page holds the operator's click and asks for a picture: this answers it.
        _runner.SetCapturaProvider(AddressOf IaCapturaCerutaAsync)
        AddHandler _runner.StatusUpdated, AddressOf Runner_StatusUpdated
        AddHandler _runner.BrowserVisibilityChanged, AddressOf Runner_BrowserVisibilityChanged
        AddHandler _runner.OperationCaptured, AddressOf Runner_OperationCaptured
        ' The page follows K-BOT's theme (dark scheme = dark page, ForexeWatchConfig).
        AddHandler ThemeManager.ThemeChanged, AddressOf ThemeManager_ThemeChanged
    End Sub

    ' UI boundary (event handler): the page gets the new theme; a page that is not there
    ' gets it at its next dock. Never throws.
    Private Async Sub ThemeManager_ThemeChanged(sender As Object, e As EventArgs)
        Try
            If Not IsConnected Then Return
            Await _runner.ApplyPageConfigAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.ThemeManager_ThemeChanged", ex)
        End Try
    End Sub

    ' ── Stare ────────────────────────────────────────────────────────────

    ''' <summary>Există o sesiune FOREXE vie (browser deschis + autentificat)?</summary>
    Public ReadOnly Property IsConnected As Boolean
        Get
            Try
                Return _runner.HasLiveSession
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeController.IsConnected", ex)
                Throw
            End Try
        End Get
    End Property

    ''' <summary>
    ''' Slice 0125: FOREXE is answered by the simulated runner (Debug start entry «Aplicatia cu FOREXE
    ''' simulat»). Always False in Release, where the simulator does not exist.
    ''' </summary>
    Public ReadOnly Property ForexeSimulat As Boolean
        Get
#If DEBUG Then
            Return TypeOf _runner Is SimulatedForexeRunner
#Else
            Return False
#End If
        End Get
    End Property

    ''' <summary>O operație e în curs (conectare sau descărcare)?</summary>
    Public ReadOnly Property IsBusy As Boolean
        Get
            Return _busy
        End Get
    End Property

    ''' <summary>
    ''' Slice 0098: completes when no operation is running -- at once when idle. The robot queue
    ''' awaits it before each task, so an operation started outside the queue (the Conectare
    ''' button, the Browser view) finishes first instead of refusing the task as «busy».
    ''' </summary>
    Public Function WaitUntilIdleAsync() As Task
        If Not _busy Then Return Task.CompletedTask
        Dim idle As New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
        Dim watcher As EventHandler = Nothing
        watcher = Sub(s, e)
                      If _busy Then Return
                      RemoveHandler StateChanged, watcher
                      idle.TrySetResult(True)
                  End Sub
        AddHandler StateChanged, watcher
        ' It may have finished between the first check and the subscription.
        If Not _busy Then
            RemoveHandler StateChanged, watcher
            idle.TrySetResult(True)
        End If
        Return idle.Task
    End Function

    ''' <summary>Numele simplu al certificatului ales; gol dacă nu s-a ales niciunul.</summary>
    Public ReadOnly Property CertificateName As String
        Get
            Try
                If _certificat Is Nothing Then Return String.Empty
                Return _certificat.GetNameInfo(X509NameType.SimpleName, False)
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeController.CertificateName", ex)
                Throw
            End Try
        End Get
    End Property

    Public ReadOnly Property LastPercent As Integer
        Get
            Return _ultimulProcent
        End Get
    End Property

    Public ReadOnly Property LastStatus As String
        Get
            Return _ultimaStare
        End Get
    End Property

    ''' <summary>
    ''' Why the last intent came back empty, in Romanian, ready to be shown to the operator;
    ''' String.Empty when it succeeded or when the operator cancelled it themselves.
    ''' Set fresh by every intent, so it always describes the most recent one.
    ''' </summary>
    Public ReadOnly Property LastFailure As String
        Get
            Return _ultimulEsec
        End Get
    End Property

    ''' <summary>Depozitul local (memorie + JSON) al rezultatelor descărcate.</summary>
    Public ReadOnly Property Rezultate As WorkflowResultStore
        Get
            Return _store
        End Get
    End Property

    ' ── Evenimente (suprafețele de UI se leagă la ele) ───────────────────

    Public Event StateChanged As EventHandler
    Public Event ProgressChanged As EventHandler(Of Integer)
    Public Event StatusChanged As EventHandler(Of String)

    ''' <summary>
    ''' The floating K-BOT menu inside the FOREXE page saw the operator start, finish or
    ''' abandon an operation (slice 0073). Passed on from the runner as it is; it comes from
    ''' the Playwright callback thread, so the shell marshals to UI before acting. Only
    ''' <c>Kind = Finished</c> leads anywhere: the shell downloads the angajament and opens
    ''' its history for the interval.
    ''' </summary>
    Public Event OperatiuneCapturata As EventHandler(Of ForexeWatchEvent)

    ''' <summary>
    ''' Slice 0084: the FOREXE landing page, read right after a successful login, lists
    ''' «Operațiuni necorectate». Raised only when it has at least one row; the shell warns
    ''' the operator and saves the rows into FX_Operatiuni.
    ''' </summary>
    Public Event UncorrectedOperationsFound As EventHandler(Of UncorrectedOperationsPage)

    ''' <summary>
    ''' Slice 0100: a FOREXE connection has just succeeded and the controller is idle again (raised
    ''' after the busy flag went down). The shell starts the on-connect update of the old
    ''' angajamente from it. Comes from the flow that connected, which may itself be a queued task.
    ''' </summary>
    Public Event Connected As EventHandler

    ' ── Intenții ─────────────────────────────────────────────────────────

    ''' <summary>
    ''' Deschide o sesiune FOREXE: alege certificatul (dialogul existent, PIN manual) și
    ''' rulează workflow-ul «Conectare». Dacă sesiunea e deja vie, nu face nimic.
    ''' Întoarce False dacă operatorul a anulat alegerea certificatului sau conectarea a eșuat.
    ''' </summary>
    Public Async Function ConnectAsync() As Task(Of Boolean)
        Try
            ' A director does not work with FOREXE (DirectorMode): no connection, whatever asked for it.
            If DirectorMode.IsActive(_session) Then
                RaporteazaEsec(DirectorMode.ReadOnlyMessage)
                Return False
            End If
            If _replayMode Then
                RaporteazaStare("Mod reîncărcare: FOREXE nu se deschide; răspunsurile vin din «Rezultate_Forexe».")
                Return True
            End If
            If IsConnected Then Return True
            If _busy Then Return False
            _ultimulEsec = String.Empty

            Dim cert As X509Certificate2 = Nothing
            If NoTokenInDebug() Then
                ' With no token the certificate dialog is pointless: it opens empty and says
                ' so itself. Go straight on, without a certificate.
                RaporteazaStare("Fără token — pornesc sesiunea NEAUTENTIFICATĂ (doar Debug).")
            Else
                cert = SelectCertificate()
                If cert Is Nothing Then Return False   ' anulat / fără certificat
            End If

            IntraInLucru()
            Dim reusit As Boolean = False
            Try
                Dim job As New JobRequest With {
                    .WorkflowName = "Conectare",
                    .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.ConectareFile)
                }
                RaporteazaStare("Conectare la FOREXE...")
                Dim rezultat As JobResult = Await RunGatedAsync(Function() _runner.RunAsync(job, cert, Progres(), _cts.Token))
                If rezultat.Success Then
                    _certificat = cert
                    RaporteazaStare("Conectat.")
                    Await ReadUncorrectedOperationsAsync()
                Else
                    ' Closed first, so the status line keeps the reason of the failure.
                    Await CloseFailedSessionAsync()
                    RaporteazaEsec("Conectare eșuată: " & rezultat.Message)
                End If
                reusit = rezultat.Success
                Return reusit
            Finally
                IesDinLucru()
                If reusit Then RidicaConectat()
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.ConnectAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function ConnectAsync(certificat As X509Certificate2) As Task(Of Boolean)
        Try
            If DirectorMode.IsActive(_session) Then
                RaporteazaEsec(DirectorMode.ReadOnlyMessage)
                Return False
            End If
            If _replayMode Then
                RaporteazaStare("Mod reîncărcare: FOREXE nu se deschide; răspunsurile vin din «Rezultate_Forexe».")
                Return True
            End If
            If IsConnected Then Return True
            If _busy Then Return False
            _ultimulEsec = String.Empty
            IntraInLucru()
            Dim reusit As Boolean = False
            Try
                Dim job As New JobRequest With {
                    .WorkflowName = "Conectare",
                    .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.ConectareFile)
                }
                RaporteazaStare("Conectare la FOREXE...")
                Dim rezultat As JobResult = Await RunGatedAsync(Function() _runner.RunAsync(job, certificat, Progres(), _cts.Token))
                If rezultat.Success Then
                    _certificat = certificat
                    RaporteazaStare("Conectat.")
                    Await ReadUncorrectedOperationsAsync()
                Else
                    ' Closed first, so the status line keeps the reason of the failure.
                    Await CloseFailedSessionAsync()
                    RaporteazaEsec("Conectare eșuată: " & rezultat.Message)
                End If
                reusit = rezultat.Success
                Return reusit
            Finally
                IesDinLucru()
                If reusit Then RidicaConectat()
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.ConnectAsync", ex)
            Throw
        End Try
    End Function

    ' Slice 0034-03: a failed login leaves the hidden browser open. IsConnected only looks at
    ' the browser, so the "Conectare" button stayed disabled until the application was closed.
    Private Async Function CloseFailedSessionAsync() As Task
        Try
            If Not IsConnected Then Return
            Dim k_disconnect As IForexeDisconnect = TryCast(_runner, IForexeDisconnect)
            If k_disconnect Is Nothing Then
                Throw New InvalidOperationException("The FOREXE runner does not implement IForexeDisconnect.")
            End If
            Await k_disconnect.DisconnectAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.CloseFailedSessionAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Descarcă lista de angajamente («adlop - Lista Angajamente Curente.wfl»), o mapează în
    ''' forma de domeniu și o păstrează local (memorie + JSON). NU scrie nimic pe server —
    ''' upsert-ul e o treaptă separată, chemată din meniul de opțiuni al shell-ului.
    ''' Întoarce rândurile mapate, sau Nothing dacă fluxul nu a putut porni ori a eșuat.
    ''' </summary>
    ''' <remarks>
    ''' Slice 0113-08: the list covers every program. With no «last known angajament» remembered for this unit / year /
    ''' source the WHOLE list is read: stopping at a code the tree already shows would leave out the older angajamente
    ''' of the programs never downloaded.
    ''' </remarks>
    Public Async Function DownloadListaAsync() As Task(Of List(Of Angajament))
        ' Cutia neagră a descărcării (felia 0054): se deschide ÎNAINTE de orice ieșire, ca
        ' până și o cerere respinsă din start să lase o urmă pe disc.
        Dim jurnal As New ForexeRunDump("ListaAngajamente", String.Empty, _session)
        Try
            _ultimulEsec = String.Empty
            If _busy Then
                jurnal.Note("motiv", "O alta operatie FOREXE era deja in curs.")
                ScrieJurnal(jurnal, "ocupat", Nothing)
                RaporteazaEsec("Rulează deja o operație FOREXE — cererea a fost ignorată.")
                Return Nothing
            End If
            If Not Await AsiguraSesiuneAsync() Then
                jurnal.Note("motiv", "Sesiunea FOREXE nu s-a deschis (anulat sau esuat).")
                ScrieJurnal(jurnal, "fara-sesiune", Nothing)
                Return Nothing
            End If

            IntraInLucru()
            Try
                RaporteazaStare("Descarc lista de angajamente...")
                ' The source selector on «Toate» = the tree shows every source of the unit, so the list is
                ' not narrowed to one source either (operator, 02.10.2026; the choice is the selector's since 25.10.2026).
                Dim toateSursele As Boolean = _session.ToateSursele
                If toateSursele Then RaporteazaStare("Lista pe toate sursele unității (alegerea din bară: Toate).")
                ' Slice 0097-10: FOREXE lists the NEWEST angajament first, so the read goes forward from page 1 and stops at
                ' the first one K-BOT already has (everything after it is older).
                _listaCheie = CheieLista(toateSursele)
                _listaUltimCod = String.Empty
                Dim codIesire As String = CodIesireLista(_listaCheie)
                Dim job As JobRequest = JobBuilder.BuildListaAngajamente(_session, toateSursele, codIesire)
                jurnal.Note("cod_iesire", If(codIesire = WorkflowCatalog.DataIesireNiciuna, "niciunul (se citeste tot, de la sfarsit)", codIesire))
                jurnal.NoteRequest(job)
                Dim rezultat As JobResult = Await RunOrReplayAsync(job, String.Empty)
                If rezultat Is Nothing Then
                    jurnal.Note("motiv", "Reincarcarea a fost anulata de operator.")
                    ScrieJurnal(jurnal, "anulat", Nothing)
                    Return Nothing
                End If
                If Not rezultat.Success Then
                    ScrieJurnal(jurnal, "esuat", rezultat)
                    RaporteazaEsec("Lista de angajamente a eșuat: " & rezultat.Message)
                    Return Nothing
                End If

                Dim randuri As TabelRezultat = Nothing
                If Not rezultat.Tables.TryGetValue(WorkflowCatalog.ListaAngajamenteTable, randuri) Then
                    ' Slice 0097-10: read from the end, the very first row can be the known one - nothing new. The
                    ' flow then wrote the variable as an EMPTY array (which never becomes a table), unlike a flow that
                    ' wrote nothing at all.
                    Dim k_gol As String = Nothing
                    If rezultat.Data.TryGetValue(WorkflowCatalog.ListaAngajamenteTable, k_gol) AndAlso k_gol IsNot Nothing AndAlso k_gol.Trim() = "[]" Then
                        randuri = New TabelRezultat()
                    Else
                        jurnal.Note("tabel_asteptat", WorkflowCatalog.ListaAngajamenteTable)
                        ScrieJurnal(jurnal, "tabel-lipsa", rezultat)
                        RaporteazaEsec($"Tabelul «{WorkflowCatalog.ListaAngajamenteTable}» lipsește din rezultat (0 rânduri).")
                        Return Nothing
                    End If
                End If

                ' Slice 0097-10: FOREXE cut the read with its error page. What was read (the NEWEST part) is kept and
                ' goes on to the server, but it must not become the «last known» one: the older rows were never read.
                Dim incompleta As Boolean = rezultat.Data.ContainsKey(WorkflowCatalog.ListaAngajamenteTable & WorkflowCatalog.SufixIncomplet)
                If incompleta Then
                    jurnal.Note("citire_incompleta", "FOREXE a oprit citirea listei cu pagina de eroare; se pastreaza ce s-a citit pana atunci")
                    RaporteazaStare("Atenție: FOREXE a oprit citirea listei (pagina de eroare). Păstrez angajamentele citite până aici (cele mai noi); restul rămân pentru o altă descărcare.")
                End If

                ' Cheile BRUTE, ca o redenumire în FOREXE să se vadă în jurnal chiar și
                ' atunci când maparea trece — la fel ca pe calea veche a lui btnSinc.
                If randuri.Count > 0 Then
                    RaporteazaStare("Coloane citite: " & String.Join(",", randuri(0).Keys))
                End If

                Dim mapate As List(Of Angajament) = AngajamentMapper.FromListaAngajamenteResult(randuri)
                Dim cale As String = _store.SalveazaLista(mapate)
                ' Remembered only AFTER the server took the rows (ConfirmaListaPrimita): the list is newest first, so
                ' the FIRST row is the newest one.
                _listaUltimCod = If(incompleta OrElse mapate.Count = 0, String.Empty, mapate(0).CodAngajament)
                ScrieJurnal(jurnal, "ok", rezultat, mapate)
                RaporteazaStare($"{mapate.Count} angajamente mapate (din {randuri.Count} brute) → {Path.GetFileName(cale)}")
                Return mapate
            Finally
                IesDinLucru()
            End Try
        Catch ex As Exception
            jurnal.Note("exceptie", ex.ToString())
            ScrieJurnal(jurnal, "exceptie", Nothing)
            GlobalErrorLog.Write("ForexeController.DownloadListaAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>The folder FOREXE's Excel of the active angajamente is saved in (slice 0097-14): <c>&lt;AppDir&gt;\Downloads\SumarAngajamente</c>.</summary>
    Public Shared Function FolderSumarAngajamente() As String
        Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Downloads", "SumarAngajamente")
    End Function

    ''' <summary>
    ''' Slice 0097-14: «Afisare informatii complete angajamente active» -> «Export XLS» (<c>adlop - Sumar Angajamente.wfl</c>).
    ''' The Excel lands on disc; the caller reads it. NOTHING goes to the server from here. A file left by an earlier run is
    ''' deleted first, so a failed download can never be mistaken for a fresh one.
    ''' Returns the path of the saved file, or Nothing when the flow could not start or failed (<see cref="LastFailure"/> says why).
    ''' </summary>
    Public Async Function DownloadSumarAngajamenteAsync() As Task(Of String)
        Dim jurnal As New ForexeRunDump("SumarAngajamente", String.Empty, _session)
        Try
            _ultimulEsec = String.Empty
            If _replayMode Then
                ' Replay answers come from a saved JSON; this flow's answer is a file, so there is nothing to replay.
                jurnal.Note("motiv", "Mod reincarcare: nu se descarca fisiere.")
                ScrieJurnal(jurnal, "reincarcare", Nothing)
                Return Nothing
            End If
            If _busy Then
                jurnal.Note("motiv", "O alta operatie FOREXE era deja in curs.")
                ScrieJurnal(jurnal, "ocupat", Nothing)
                RaporteazaEsec("Rulează deja o operație FOREXE — cererea a fost ignorată.")
                Return Nothing
            End If
            If Not Await AsiguraSesiuneAsync() Then
                jurnal.Note("motiv", "Sesiunea FOREXE nu s-a deschis (anulat sau esuat).")
                ScrieJurnal(jurnal, "fara-sesiune", Nothing)
                Return Nothing
            End If

            IntraInLucru()
            Try
                RaporteazaStare("Descarc Excel-ul angajamentelor active...")
                Dim k_folder As String = FolderSumarAngajamente()
                Directory.CreateDirectory(k_folder)
                Dim k_fisier As String = Path.Combine(k_folder, WorkflowCatalog.SumarAngajamenteFisier)
                If File.Exists(k_fisier) Then File.Delete(k_fisier)

                Dim k_job As JobRequest = JobBuilder.BuildSumarAngajamente(k_folder)
                jurnal.NoteRequest(k_job)
                Dim k_rezultat As JobResult = Await RunGatedAsync(Function() _runner.RunJobAsync(k_job, Progres(), _cts.Token))
                If Not k_rezultat.Success Then
                    ScrieJurnal(jurnal, "esuat", k_rezultat)
                    RaporteazaEsec("Excel-ul angajamentelor active nu a putut fi descărcat: " & k_rezultat.Message)
                    Return Nothing
                End If
                If Not File.Exists(k_fisier) Then
                    jurnal.Note("fisier_asteptat", k_fisier)
                    ScrieJurnal(jurnal, "fisier-lipsa", k_rezultat)
                    RaporteazaEsec("FOREXE nu a lăsat fișierul Excel în «" & k_folder & "».")
                    Return Nothing
                End If
                ScrieJurnal(jurnal, "ok", k_rezultat)
                RaporteazaStare("Excel-ul angajamentelor active salvat: " & k_fisier)
                Return k_fisier
            Finally
                IesDinLucru()
            End Try
        Catch ex As Exception
            jurnal.Note("exceptie", ex.ToString())
            ScrieJurnal(jurnal, "exceptie", Nothing)
            GlobalErrorLog.Write("ForexeController.DownloadSumarAngajamenteAsync", ex)
            Throw
        End Try
    End Function

    ' Slice 0097-10: what the LAST list download wants remembered once the server has the rows.
    Private _listaCheie As String = String.Empty
    Private _listaUltimCod As String = String.Empty

    ''' <summary>
    ''' The key one remembered «last known angajament» belongs to: unit | year | program | source. Slice 0113-08: the
    ''' program is always «*» (the list is not narrowed by it), so what was remembered for one program is not reused.
    ''' </summary>
    Private Function CheieLista(toateSursele As Boolean) As String
        Return String.Join("|", _session.DbName, _session.An.ToString(Globalization.CultureInfo.InvariantCulture),
                           "*", If(toateSursele, "*", _session.SectorSursa))
    End Function

    ''' <summary>
    ''' The <c>COD_IESIRE</c> regular expression: the remembered newest angajament; failing that, the pattern that
    ''' matches nothing (the whole list is read).
    ''' </summary>
    Private Function CodIesireLista(k_cheie As String) As String
        Dim k_ultim As String = String.Empty
        Try
            k_ultim = WorkflowResultStore.UltimulCunoscut(k_cheie)
        Catch ex As Exception
            ' The store logged it. A damaged note must not stop the download: it only costs a longer read.
            RaporteazaStare("Ultimul angajament cunoscut nu a putut fi citit (" & ex.Message & "); citesc lista fără oprire.")
        End Try
        If k_ultim <> String.Empty Then Return System.Text.RegularExpressions.Regex.Escape(k_ultim)
        Return WorkflowCatalog.DataIesireNiciuna
    End Function

    ''' <summary>
    ''' To be called by whoever sent the list of the last <see cref="DownloadListaAsync"/> to the server, AFTER the
    ''' server took it: only then is its newest angajament remembered as the place the next read stops. A read cut by
    ''' FOREXE's error page, or one with nothing new, leaves what was remembered as it was.
    ''' </summary>
    Public Sub ConfirmaListaPrimita()
        Try
            If _listaCheie = String.Empty OrElse _listaUltimCod = String.Empty Then Return
            WorkflowResultStore.PastreazaUltimulCunoscut(_listaCheie, _listaUltimCod)
            _listaUltimCod = String.Empty
        Catch ex As Exception
            ' Not worth failing a download that already reached the server: the next read is only longer.
            GlobalErrorLog.Write("ForexeController.ConfirmaListaPrimita", ex)
        End Try
    End Sub

    ''' <summary>The skipped receptions, for the download journal: whole days, then single ones as date#rank.</summary>
    Private Shared Function DescrieSarite(sarite As ReceptiiSarite) As String
        Dim parti As New List(Of String)()
        Dim zile As String = WorkflowCatalog.ListaDatelorSarite(sarite.Zile)
        If zile <> String.Empty Then parti.Add("zile: " & zile)
        If sarite.Receptii.Count > 0 Then
            parti.Add("receptii: " & String.Join(",", sarite.Receptii.Select(
                Function(r) r.Data.ToString(WorkflowCatalog.DataReceptieFormat,
                                            Globalization.CultureInfo.InvariantCulture) & "#" & r.RangZi)))
        End If
        Return String.Join("; ", parti)
    End Function

    ''' <summary>
    ''' Descarcă un angajament întreg. Oglindește Access <c>FX_Angajament_InfoComplete</c>:
    ''' fără istoric local rulează «Prelucrare Completa», iar cu istoric rulează varianta
    ''' REVERSE pornind de la cea mai recentă <c>DataFX</c> cunoscută. Rezultatul (cinci
    ''' tabele + scalari) se păstrează BRUT — nu există încă mapper de ingestie.
    ''' </summary>
    ''' <param name="receptiiSarite">
    ''' Datele recepțiilor pe care operatorul NU le-a bifat în macheta de reîmprospătare
    ''' (felia 0060). Nothing / listă goală = se descarcă toate, adică exact ce se întâmpla
    ''' înainte. Se folosesc de DOUĂ ori: în workflow, ca să nu se mai deschidă pagina
    ''' fiecăreia, și aici, ca rândurile lor să nu plece deloc spre server — vezi
    ''' <c>WorkflowResultStore.FaraReceptiileSarite</c> pentru de ce nu e destul doar una.
    ''' </param>
    Public Async Function DownloadNodeAsync(cod As String,
                                            citesteIstoric As Func(Of String, CancellationToken, Task(Of IstoricInfo)),
                                            Optional receptiiSarite As ReceptiiSarite = Nothing) As Task(Of PrelucrareRezultat)
        ' Cutia neagră a descărcării (felia 0054) — vezi DownloadListaAsync.
        Dim jurnal As New ForexeRunDump("PrelucrareCompleta", cod, _session)
        Try
            _ultimulEsec = String.Empty
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If
            If _busy Then
                jurnal.Note("motiv", "O alta operatie FOREXE era deja in curs.")
                ScrieJurnal(jurnal, "ocupat", Nothing)
                RaporteazaEsec($"Rulează deja o operație FOREXE — cererea pentru «{cod}» a fost ignorată.")
                Return Nothing
            End If
            If Not Await AsiguraSesiuneAsync() Then
                jurnal.Note("motiv", "Sesiunea FOREXE nu s-a deschis (anulat sau esuat).")
                ScrieJurnal(jurnal, "fara-sesiune", Nothing)
                Return Nothing
            End If

            IntraInLucru()
            Try
                Dim stareLocala As StareLocala = Await StareLocalaAsync(cod, citesteIstoric)
                Dim ultimaData As Date? = stareLocala.UltimaData
                ' Slice 0108: «Informații complete contract» is opened ONCE per angajament.
                Dim citesteCredit As Boolean = Not stareLocala.CreditInitialCitit
                jurnal.Note("istoric_local",
                            If(ultimaData.HasValue,
                               $"REVERSE de la {ultimaData.Value:yyyy-MM-dd HH:mm:ss}",
                               "fara istoric local -> prelucrare completa"))
                jurnal.Note("credit_initial", If(citesteCredit, "se citeste (prima data)", "deja citit sau necunoscut"))

                If receptiiSarite IsNot Nothing AndAlso Not receptiiSarite.EsteGol Then
                    jurnal.Note("receptii_sarite",
                                DescrieSarite(receptiiSarite))
                End If

                Dim job As JobRequest
                If ultimaData.HasValue Then
                    RaporteazaStare($"Descarc «{cod}» (REVERSE, de la {ultimaData.Value:dd.MM.yyyy HH:mm:ss})...")
                    job = JobBuilder.BuildPrelucrareCompletaReverse(cod, ultimaData.Value, receptiiSarite?.Zile, citesteCredit)
                Else
                    RaporteazaStare($"Descarc «{cod}» (prelucrare completă)...")
                    job = JobBuilder.BuildPrelucrareCompleta(cod, receptiiSarite?.Zile, citesteCredit)
                End If
                jurnal.NoteRequest(job)

                Dim rezultat As JobResult = Await RunOrReplayAsync(job, cod)
                If rezultat Is Nothing Then
                    jurnal.Note("motiv", "Reincarcarea a fost anulata de operator.")
                    ScrieJurnal(jurnal, "anulat", Nothing)
                    Return Nothing
                End If
                If Not rezultat.Success Then
                    ' Slice 0057. This branch now ALSO catches the flow that stopped
                    ' itself because the angajament is not in the FOREXE list: RunJobAsync
                    ' turns an <Exit> into a failed job, so the download ends HERE, with
                    ' nothing sent to the server, and the shell shows the reason instead of
                    ' the operator reading it in the console while an empty package
                    ' travels on.
                    ScrieJurnal(jurnal, "esuat", rezultat)
                    RaporteazaEsec($"Prelucrarea lui «{cod}» a eșuat: " & rezultat.Message)
                    Return Nothing
                End If

                ' Rândurile recepțiilor nebifate se scot ÎNAINTE de salvarea locală, ca fișierul
                ' de pe disc să arate exact ce va pleca spre server — altfel jurnalul ar spune
                ' altceva decât cererea.
                Dim pachet As PrelucrareRezultat =
                    WorkflowResultStore.FaraReceptiileSarite(
                        WorkflowResultStore.DinJobResult(cod, rezultat), receptiiSarite)
                Dim cale As String = _store.SalveazaNod(cod, pachet)
                Dim total As Integer = pachet.Tabele.Values.Sum(Function(t) t.Count)
                ScrieJurnal(jurnal, "ok", rezultat, pachet)
                RaporteazaStare($"«{cod}»: {pachet.Tabele.Count} tabele, {total} rânduri → {Path.GetFileName(cale)}")
                ' Aici se termină treaba ROBOTULUI: pachetul e pe disc, nimic n-a plecat încă
                ' spre server. Ingestia (propunere ▸ așezare ▸ salvare, felia 0055) pornește din
                ' shell, cu pachetul întors mai jos — coordonatorul aduce datele, shell-ul le
                ' duce mai departe. Se spune pe consolă fiindcă între cele două trepte poate sta
                ' un dialog: dacă operatorul îl închide, descărcarea rămâne doar locală.
                RaporteazaStare($"«{cod}»: descărcarea s-a încheiat — pachetul e local; urmează ingestia.")
                Return pachet
            Finally
                IesDinLucru()
            End Try
        Catch ex As Exception
            jurnal.Note("exceptie", ex.ToString())
            ScrieJurnal(jurnal, "exceptie", Nothing)
            GlobalErrorLog.Write("ForexeController.DownloadNodeAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Reîmprospătarea PARȚIALĂ a unei familii de date — felia 0060. Iconița din DREAPTA
    ''' subsolului arborelui din vederea Recepții / Rezervări.
    ''' </summary>
    ''' <remarks>
    ''' <para><b>Același drum ca descărcarea unui nod, cu două deosebiri.</b> Rulează un .wfl
    ''' care e o TĂIETURĂ din prelucrarea completă (vezi <c>WorkflowCatalog</c>), și pachetul
    ''' NU intră în memoria din care se oferă reutilizarea — vezi
    ''' <c>WorkflowResultStore.SalveazaPartial</c> pentru de ce. Se scrie totuși pe disc, cu
    ''' familia în nume.</para>
    ''' <para>Nu duce nimic pe server: ingestia pornește din shell, cu pachetul întors de aici,
    ''' exact ca la <see cref="DownloadNodeAsync"/>.</para>
    ''' </remarks>
    ''' <param name="receptiiSarite">
    ''' Datele recepțiilor pe care operatorul NU le-a bifat. Nothing / listă goală = toate.
    ''' Se folosesc de DOUĂ ori: în workflow, ca să nu se mai deschidă pagina fiecăreia, și
    ''' aici, ca rândurile lor să nu plece deloc spre server.
    ''' </param>
    Public Async Function DownloadReceptiiAsync(
            cod As String,
            receptiiSarite As ReceptiiSarite) As Task(Of PrelucrareRezultat)
        Try
            Dim job As JobRequest = JobBuilder.BuildReceptiiAngajament(cod, receptiiSarite?.Zile)
            Return Await DescarcaPartialAsync(
                cod, "Receptii", "recepțiile",
                Function() Task.FromResult(job),
                receptiiSarite)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.DownloadReceptiiAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Reîmprospătarea PARȚIALĂ a rezervărilor — felia 0060. Perechea de mai sus, pe arborele
    ''' din vederea Rezervări.
    ''' </summary>
    ''' <remarks>
    ''' Aduce antetul, indicatorii și istoricul: <c>FX_Rezervari</c> se scrie pe server DIN
    ''' <c>FX_Istoric</c> (pașii 3c/3d), deci istoricul E sursa rezervărilor. Recepțiile lipsesc
    ''' cu totul din pachet, și tocmai asta e economia.
    ''' </remarks>
    Public Async Function DownloadRezervariAsync(cod As String) As Task(Of PrelucrareRezultat)
        Try
            Dim job As JobRequest = JobBuilder.BuildRezervariAngajament(cod)
            Return Await DescarcaPartialAsync(
                cod, "Rezervari", "rezervările",
                Function() Task.FromResult(job), Nothing)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.DownloadRezervariAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice 0076 - the reception the operator just SAVED by hand in the «Browser FOREXE»
    ''' view: «adlop - Receptie Editata.wfl», which starts on the page the operator is on,
    ''' reads that ONE reception and the history backwards (REVERSE, from the newest DataFX
    ''' K-BOT has). The package keeps only the reception(s) the flow opened
    ''' (<see cref="WorkflowResultStore.DoarReceptiileCitite"/>).
    ''' </summary>
    ''' <param name="dataReceptie">
    ''' The date of an EDITED reception; Nothing = a NEW one (the flow reads the last row).
    ''' </param>
    ''' <param name="citesteIstoric">The local history read, for the REVERSE stop (as in DownloadNodeAsync).</param>
    Public Async Function DownloadReceptieEditataAsync(
            cod As String, dataReceptie As Date?,
            citesteIstoric As Func(Of String, CancellationToken, Task(Of IstoricInfo))) As Task(Of PrelucrareRezultat)
        Try
            Return Await DescarcaPartialAsync(
                cod, "ReceptieEditata", "recepția salvată",
                Async Function()
                    Dim ultimaData As Date? = Await UltimaDataIstoric(cod, citesteIstoric)
                    Return JobBuilder.BuildReceptieEditata(cod, dataReceptie, ultimaData)
                End Function,
                Nothing,
                AddressOf WorkflowResultStore.DoarReceptiileCitite)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.DownloadReceptieEditataAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice 0097-07 - the angajament the operator just SAVED as new in the «Browser FOREXE» view:
    ''' «adlop - Prelucrare Angajament Nou.wfl», which starts on the page the operator is on and
    ''' reads only what an angajament in the state «Initial» has (header, indicators with their
    ''' budget, history). The header row on the server is inserted by the ingest from the
    ''' package's scalars, so the angajamente list is NOT downloaded first.
    ''' </summary>
    Public Async Function DownloadAngajamentNouAsync(k_cod As String) As Task(Of PrelucrareRezultat)
        Try
            Dim job As JobRequest = JobBuilder.BuildPrelucrareAngajamentNou(k_cod)
            Return Await DescarcaPartialAsync(
                k_cod, "AngajamentNou", "angajamentul nou",
                Function() Task.FromResult(job), Nothing)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.DownloadAngajamentNouAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice 0076 - the reservations the operator edited by hand in the «Browser FOREXE» view,
    ''' once they said they are done: «adlop - Rezervari Editate.wfl» reads the header and the
    ''' history backwards from the page they are on, and the indicator rows the page kept after
    ''' every save are put next to it (<see cref="WorkflowResultStore.CuIndicatoriMemorati"/>) -
    ''' the same package «Rezervari Angajament» would have produced, without reading the
    ''' indicators a second time.
    ''' </summary>
    Public Async Function DownloadRezervariEditateAsync(
            cod As String, indicatori As IReadOnlyList(Of RandTabel),
            citesteIstoric As Func(Of String, CancellationToken, Task(Of IstoricInfo))) As Task(Of PrelucrareRezultat)
        Try
            Return Await DescarcaPartialAsync(
                cod, "RezervariEditate", "rezervările editate",
                Async Function()
                    Dim ultimaData As Date? = Await UltimaDataIstoric(cod, citesteIstoric)
                    Return JobBuilder.BuildRezervariEditate(cod, ultimaData)
                End Function,
                Nothing,
                Function(p) WorkflowResultStore.CuIndicatoriMemorati(p, indicatori))
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.DownloadRezervariEditateAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Trunchiul comun al celor două reîmprospătări parțiale: aceleași porți (ocupat, sesiune),
    ''' aceeași cutie neagră, aceeași regulă a pachetului gol.
    ''' </summary>
    ''' <param name="construiesteJob">
    ''' Builds the job INSIDE the busy gate (slice 0076): the two «editate» flows first read the
    ''' local history for their REVERSE stop, and that read uses this operation's token.
    ''' </param>
    ''' <param name="transforma">
    ''' Slice 0076: what the package still needs before it is kept - the reception rows the
    ''' flow did not open taken out, or the indicator rows the page kept put in. Nothing = as
    ''' the flow returned it.
    ''' </param>
    Private Async Function DescarcaPartialAsync(
            cod As String, eticheta As String, familie As String,
            construiesteJob As Func(Of Task(Of JobRequest)),
            receptiiSarite As ReceptiiSarite,
            Optional transforma As Func(Of PrelucrareRezultat, PrelucrareRezultat) = Nothing) As Task(Of PrelucrareRezultat)
        ' Cutia neagră a descărcării (felia 0054) — vezi DownloadListaAsync.
        Dim jurnal As New ForexeRunDump(eticheta, cod, _session)
        Try
            _ultimulEsec = String.Empty
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If
            If _busy Then
                jurnal.Note("motiv", "O alta operatie FOREXE era deja in curs.")
                ScrieJurnal(jurnal, "ocupat", Nothing)
                RaporteazaEsec($"Rulează deja o operație FOREXE — cererea pentru «{cod}» a fost ignorată.")
                Return Nothing
            End If
            If Not Await AsiguraSesiuneAsync() Then
                jurnal.Note("motiv", "Sesiunea FOREXE nu s-a deschis (anulat sau esuat).")
                ScrieJurnal(jurnal, "fara-sesiune", Nothing)
                Return Nothing
            End If

            IntraInLucru()
            Try
                RaporteazaStare($"Reîmprospătez {familie} pentru «{cod}»...")
                Dim job As JobRequest = Await construiesteJob()
                jurnal.NoteRequest(job)

                Dim rezultat As JobResult = Await RunOrReplayAsync(job, cod)
                If rezultat Is Nothing Then
                    jurnal.Note("motiv", "Reincarcarea a fost anulata de operator.")
                    ScrieJurnal(jurnal, "anulat", Nothing)
                    Return Nothing
                End If
                If Not rezultat.Success Then
                    ScrieJurnal(jurnal, "esuat", rezultat)
                    RaporteazaEsec($"Reîmprospătarea {familie} pentru «{cod}» a eșuat: " & rezultat.Message)
                    Return Nothing
                End If

                ' Rândurile recepțiilor nebifate se scot ÎNAINTE de salvarea locală, ca fișierul
                ' de pe disc să arate exact ce a plecat spre server — altfel jurnalul ar spune
                ' altceva decât cererea.
                Dim pachet As PrelucrareRezultat =
                    WorkflowResultStore.FaraReceptiileSarite(
                        WorkflowResultStore.DinJobResult(cod, rezultat), receptiiSarite)
                If transforma IsNot Nothing Then pachet = transforma(pachet)

                Dim cale As String = _store.SalveazaPartial(cod, pachet, eticheta)
                Dim total As Integer = WorkflowResultStore.NumaraRanduri(pachet)
                ScrieJurnal(jurnal, "ok", rezultat, pachet)
                RaporteazaStare($"«{cod}»: {pachet.Tabele.Count} tabele, {total} rânduri → {Path.GetFileName(cale)}")
                Return pachet
            Finally
                IesDinLucru()
            End Try
        Catch ex As Exception
            jurnal.Note("exceptie", ex.ToString())
            ScrieJurnal(jurnal, "exceptie", Nothing)
            GlobalErrorLog.Write("ForexeController.DescarcaPartialAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Downloads the SNM bank statements from FOREXE and keeps them locally -- slice 0057.
    ''' The LEFT icon of the tree footer. Like the list, it writes NOTHING to the server:
    ''' the import is a separate step, started by the shell with what comes back from here.
    ''' </summary>
    ''' <param name="citesteUltimaData">
    ''' The most recent statement date already imported, so a press does not re-download the
    ''' whole FOREXE inbox. Nothing (or a read that failed) means «take everything», which is
    ''' correct, only slower -- the server rejects the duplicates anyway.
    ''' Same shape as <c>citesteIstoric</c> in <see cref="DownloadNodeAsync"/>.
    ''' </param>
    ''' <returns>
    ''' The statements downloaded (an empty list is a real answer: there were no new ones),
    ''' or Nothing when the flow could not start or failed -- in which case
    ''' <see cref="LastFailure"/> says why.
    ''' </returns>
    Public Async Function DownloadExtraseAsync(
            citesteUltimaData As Func(Of CancellationToken, Task(Of Date?))) As Task(Of List(Of ExtrasDescarcat))
        Try
            _ultimulEsec = String.Empty
            If _busy Then
                RaporteazaEsec("Rulează deja o operație FOREXE — cererea de extrase a fost ignorată.")
                Return Nothing
            End If
            If Not Await AsiguraSesiuneAsync() Then Return Nothing

            IntraInLucru()
            Try
                Dim deLa As Date? = Await UltimaDataExtras(citesteUltimaData)
                If deLa.HasValue Then
                    RaporteazaStare($"Descarc extrasele de cont, de la {deLa.Value:dd.MM.yyyy}...")
                Else
                    RaporteazaStare("Descarc extrasele de cont (toată cutia de mesaje)...")
                End If

                Dim folder As String = KBotPaths.FolderExtrase
                Dim extrase As List(Of ExtrasDescarcat) =
                    Await RunGatedAsync(Function() _runner.DescarcaExtraseAsync(folder, deLa, ProgresExtrase(), _cts.Token))

                RaporteazaStare($"{extrase.Count} extrase descărcate în «{folder}».")
                Return extrase
            Finally
                IesDinLucru()
            End Try
        Catch ex As OperationCanceledException
            ' The operator's own cancel: said on the console, but NOT a failure, so the
            ' shell stays quiet about it -- same rule as a cancelled certificate dialog.
            GlobalErrorLog.Write("ForexeController.DownloadExtraseAsync", ex)
            RaporteazaStare("Descărcarea extraselor a fost anulată.")
            Return Nothing
        Catch ex As Exception
            ' Boundary: the robot throws (it has no JobResult to hand back) and it stops
            ' here -- the shell reads the reason from LastFailure and shows it.
            GlobalErrorLog.Write("ForexeController.DownloadExtraseAsync", ex)
            RaporteazaEsec("Descărcarea extraselor a eșuat: " & ex.Message)
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' The most recent statement date already imported, or Nothing. A read that fails does
    ''' NOT stop the download: it takes the whole inbox (more work, but correct) and says so
    ''' on the console -- never a made-up date. The twin of <c>UltimaDataIstoric</c>.
    ''' </summary>
    Private Async Function UltimaDataExtras(
            citeste As Func(Of CancellationToken, Task(Of Date?))) As Task(Of Date?)
        If citeste Is Nothing Then Return Nothing
        Try
            Return Await citeste(_cts.Token)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.UltimaDataExtras", ex)
            RaporteazaStare($"Nu s-a putut citi data ultimului extras ({ex.Message}) — descarc toată cutia.")
            Return Nothing
        End Try
    End Function

    ' The statements' progress bridge: the robot's counter becomes a percentage for both UI
    ' surfaces, and its status line passes through unchanged. With no total (0) the bar does
    ' not move: a percentage worked out by dividing by zero would be an invented figure.
    Private Function ProgresExtrase() As Action(Of Integer, Integer, String)
        Return Sub(facute As Integer, total As Integer, mesaj As String)
                   If total > 0 Then
                       Dim procent As Integer = CInt(Math.Min(100L, 100L * facute \ total))
                       _ultimulProcent = procent
                       RaiseEvent ProgressChanged(Me, procent)
                   End If
                   RaporteazaStare(mesaj)
               End Sub
    End Function

    ''' <summary>
    ''' Writes one line on the FOREXE console without starting anything — for the shell, when it
    ''' takes a decision about the robot that the robot itself never sees.
    ''' </summary>
    ''' <remarks>
    ''' The only caller today (slice 0058) is the reuse of an in-memory package: no download
    ''' starts, so the console would have no way of knowing the work ran on data from ten
    ''' minutes ago. Without this line the log would show an ingest with no download behind it.
    ''' </remarks>
    Public Sub SpuneStare(mesaj As String)
        Try
            RaporteazaStare(mesaj)
        Catch ex As Exception
            ' Event boundary: a subscriber that throws must not stop the caller.
            GlobalErrorLog.Write("ForexeController.SpuneStare", ex)
        End Try
    End Sub

    ''' <summary>Anulează operația în curs (butonul «Anulează» din consolă).</summary>
    Public Sub Cancel()
        Try
            _cts?.Cancel()
            RaporteazaStare("Anulare cerută...")
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.Cancel", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0097 -- closes the live FOREXE session (the unit switch in the caption bar). The
    ''' remembered certificate (the one «Conectare» uses without asking) is kept, unless
    ''' <paramref name="forgetCertificate"/> -- the operator's switch in «Setari → FOREXE», off by
    ''' default -- asks for it to be forgotten, so the next connection asks for one. Refused
    ''' (InvalidOperationException) while an operation is running -- the caller checks
    ''' <see cref="IsBusy"/> first.
    ''' </summary>
    Public Async Function DisconnectAsync(Optional forgetCertificate As Boolean = False) As Task
        Try
            If _busy Then Throw New InvalidOperationException("O operație FOREXE este în curs.")
            Dim deconectare As IForexeDisconnect = TryCast(_runner, IForexeDisconnect)
            If deconectare Is Nothing Then
                Throw New InvalidOperationException("The FOREXE runner does not implement IForexeDisconnect.")
            End If
            If IsConnected Then Await deconectare.DisconnectAsync()
            ' The session's certificate goes with the session; the REMEMBERED one only on request.
            _certificat = Nothing
            If forgetCertificate Then CertificateService.ForgetLastUsedCertificate()
            RaporteazaStare("Deconectat de la FOREXE.")
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.DisconnectAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>Browserul FOREXE e la vedere acum?</summary>
    Public ReadOnly Property IsBrowserVisible As Boolean
        Get
            Try
                Return _runner.IsBrowserVisible
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeController.IsBrowserVisible", ex)
                Throw
            End Try
        End Get
    End Property

    ''' <summary>
    ''' Comută vizibilitatea browserului FOREXE. De la felia 0034-02 el PORNEȘTE ascuns
    ''' (stealth, ca în KBOT_IPC), deci butonul din consolă trebuie să meargă în ambele sensuri —
    ''' altfel, o dată arătat, n-ar mai putea fi ascuns la loc. «Arătat» înseamnă, de la felia
    ''' 0070, andocat în fereastra recorderului deschisă doar pentru privit — fereastra Chromium
    ''' nu mai apare niciodată singură pe ecran.
    ''' </summary>
    Public Async Function ToggleBrowserAsync() As Task
        Try
            If _runner.IsBrowserVisible Then
                Await _runner.HideBrowserAsync()
            Else
                Await _runner.ShowBrowserAsync(Owner)
            End If
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.ToggleBrowserAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>Arată browserul FOREXE, andocat în fereastra lui (vezi ToggleBrowserAsync).</summary>
    Public Async Function ShowBrowserAsync() As Task
        Try
            Await _runner.ShowBrowserAsync(Owner)
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.ShowBrowserAsync", ex)
            Throw
        End Try
    End Function

    ' ── The browser inside the shell's view (slice 0074) ─────────────────

    ''' <summary>The control the browser is docked into now, or Nothing (hidden, no session).</summary>
    Public ReadOnly Property BrowserHost As Control
        Get
            Try
                Return _runner.BrowserHost
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeController.BrowserHost", ex)
                Throw
            End Try
        End Get
    End Property

    ''' <summary>
    ''' Docks the FOREXE browser into a panel of the shell - the «Browser FOREXE» view - and
    ''' puts the floating K-BOT menu into the page. Takes it over from the recorder if that
    ''' is where it was. Throws without a live session; the view says why.
    ''' </summary>
    Public Async Function DockBrowserAsync(host As Control) As Task
        Try
            Await _runner.DockBrowserAsync(host)
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.DockBrowserAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>Undocks and hides the browser if <paramref name="host"/> holds it; quiet otherwise.</summary>
    Public Async Function ReleaseBrowserAsync(host As Control) As Task
        Try
            Await _runner.ReleaseBrowserAsync(host)
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.ReleaseBrowserAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>The angajament code the FOREXE page shows now; empty when none. Never throws.</summary>
    Public Async Function CitesteCodulPaginiiAsync() As Task(Of String)
        Try
            If _replayMode Then Return String.Empty
            Return Await _runner.ReadPageAngajamentAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.CitesteCodulPaginiiAsync", ex)
            Return String.Empty
        End Try
    End Function

    ''' <summary>
    ''' Sends the operator's page choices (developer tools, CSS rules - AppSettings.Current)
    ''' to the live FOREXE page. True when they went in; False (with the reason on the
    ''' console) when there is no page to send them to. Never throws: the settings are
    ''' saved either way and reach the page at its next dock.
    ''' </summary>
    Public Async Function AplicaSetarilePaginiiAsync() As Task(Of Boolean)
        Try
            If Not IsConnected Then Return False
            Await _runner.ApplyPageConfigAsync()
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.AplicaSetarilePaginiiAsync", ex)
            RaporteazaStare("Setările paginii nu au ajuns în browser: " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>The FOREXE page's element outline (JSON array); "[]" without a page. Never throws.</summary>
    Public Async Function CitesteElementelePaginiiAsync() As Task(Of String)
        Try
            If Not IsConnected Then Return "[]"
            Return Await _runner.ReadPageElementsAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.CitesteElementelePaginiiAsync", ex)
            Return "[]"
        End Try
    End Function

    ''' <summary>
    ''' Frames one element of the last listing in the live page (a negative index clears the
    ''' frame). True when the page drew it; False when there is no page, the frame was
    ''' cleared, or the page changed since the listing. Never throws.
    ''' </summary>
    Public Async Function EvidentiazaElementulAsync(index As Integer) As Task(Of Boolean)
        Try
            If Not IsConnected Then Return False
            Dim word As String = Await _runner.HighlightPageElementAsync(index)
            Return String.Equals(word, "shown", StringComparison.Ordinal)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.EvidentiazaElementulAsync", ex)
            Return False
        End Try
    End Function

    ''' <summary>Re-fits the docked browser to its host after a resize.</summary>
    Public Async Function SyncBrowserBoundsAsync() As Task
        Try
            Await _runner.SyncBrowserBoundsAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.SyncBrowserBoundsAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Opens ONE angajament in «Modificare» on the live session and stops there
    ''' («adlop - Deschide Angajament.wfl», slice 0074): the road the operator would walk by
    ''' hand - list, search by code, the row's menu, «Modificare» - taken by the robot when a
    ''' node is picked in the tree while the «Browser FOREXE» view is open. Nothing is
    ''' downloaded and nothing is written; the operator carries on from the page.
    ''' Returns False when the run could not start or failed - the reason is in
    ''' <see cref="LastFailure"/> and on the console.
    ''' </summary>
    Public Async Function DeschideAngajamentAsync(cod As String) As Task(Of Boolean)
        Try
            _ultimulEsec = String.Empty
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If
            If _busy Then
                RaporteazaEsec($"Rulează deja o operație FOREXE — deschiderea lui «{cod}» a fost ignorată.")
                Return False
            End If
            If Not IsConnected Then
                RaporteazaEsec($"Nu există o sesiune FOREXE — «{cod}» nu poate fi deschis în browser.")
                Return False
            End If

            IntraInLucru()
            Try
                RaporteazaStare($"Deschid «{cod}» în FOREXE...")
                Dim rezultat As JobResult = Await RunGatedAsync(Function() _runner.RunJobAsync(
                    JobBuilder.BuildDeschideAngajament(cod), Progres(), _cts.Token))
                If Not rezultat.Success Then
                    RaporteazaEsec($"«{cod}» nu s-a putut deschide în FOREXE: " & rezultat.Message)
                    Return False
                End If
                RaporteazaStare($"«{cod}» e deschis în FOREXE (Modificare).")
                Return True
            Finally
                IesDinLucru()
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.DeschideAngajamentAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice 0097-02: opens the EMPTY «Angajament nou» form on the live session and stops there
    ''' («adlop - Angajament Nou.wfl»). Nothing is filled in and nothing is written; the operator
    ''' carries on from the page, and the in-page watcher follows the save as it does for an
    ''' angajament started by hand. Returns False when the run could not start or failed - the
    ''' reason is in <see cref="LastFailure"/> and on the console.
    ''' </summary>
    Public Async Function DeschideAngajamentNouAsync() As Task(Of Boolean)
        Try
            _ultimulEsec = String.Empty
            If _busy Then
                RaporteazaEsec("Rulează deja o operație FOREXE — formularul de angajament nou nu a fost deschis.")
                Return False
            End If
            If Not IsConnected Then
                RaporteazaEsec("Nu există o sesiune FOREXE — formularul de angajament nou nu poate fi deschis.")
                Return False
            End If

            IntraInLucru()
            Try
                RaporteazaStare("Deschid formularul de angajament nou în FOREXE...")
                Dim rezultat As JobResult = Await RunGatedAsync(Function() _runner.RunJobAsync(
                    JobBuilder.BuildAngajamentNou(), Progres(), _cts.Token))
                If Not rezultat.Success Then
                    RaporteazaEsec("Formularul de angajament nou nu s-a putut deschide în FOREXE: " & rezultat.Message)
                    Return False
                End If
                RaporteazaStare("Formularul de angajament nou e deschis în FOREXE.")
                Return True
            Finally
                IesDinLucru()
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.DeschideAngajamentNouAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice 0081-04: runs one SENDING workflow (Creare / Incarca Rezervare / Definitivare /
    ''' Derulare) on the live session and hands back its result, FAILED ONES INCLUDED: a sending
    ''' run that stops halfway has already changed forexecab, and what it read before stopping (the
    ''' angajament code, the captures) is what the caller needs to save and resume. Nothing = the run
    ''' could not start (busy, no session, certificate cancelled); <see cref="LastFailure"/> says why.
    ''' Same black box on disk as the downloads (ForexeRunDump).
    ''' </summary>
    Public Async Function RuleazaTrimitereAsync(job As JobRequest, cod As String) As Task(Of JobResult)
        Dim jurnal As New ForexeRunDump(If(job?.WorkflowName, "Trimitere"), If(cod, String.Empty), _session)
        Try
            ArgumentNullException.ThrowIfNull(job)
            _ultimulEsec = String.Empty
            If _busy Then
                jurnal.Note("motiv", "O alta operatie FOREXE era deja in curs.")
                ScrieJurnal(jurnal, "ocupat", Nothing)
                RaporteazaEsec("Rulează deja o operație FOREXE — trimiterea nu a pornit.")
                Return Nothing
            End If
            If Not Await AsiguraSesiuneAsync() Then
                jurnal.Note("motiv", "Sesiunea FOREXE nu s-a deschis (anulat sau esuat).")
                ScrieJurnal(jurnal, "fara-sesiune", Nothing)
                If String.IsNullOrEmpty(_ultimulEsec) Then _ultimulEsec = "Sesiunea FOREXE nu s-a deschis."
                Return Nothing
            End If

            IntraInLucru()
            Try
                RaporteazaStare($"Trimit în FOREXE ({job.WorkflowName}) pentru «{cod}»...")
                jurnal.NoteRequest(job)
                Dim rezultat As JobResult = Await RunOrReplayAsync(job, cod)
                If rezultat Is Nothing Then
                    jurnal.Note("motiv", "Reincarcarea a fost anulata de operator.")
                    ScrieJurnal(jurnal, "anulat", Nothing)
                    Return Nothing
                End If
                If rezultat.Success Then
                    ScrieJurnal(jurnal, "ok", rezultat)
                    RaporteazaStare($"«{cod}»: {job.WorkflowName} încheiat.")
                Else
                    ScrieJurnal(jurnal, "esuat", rezultat)
                    RaporteazaEsec($"{job.WorkflowName} pentru «{cod}» s-a oprit: " & rezultat.Message)
                End If
                Return rezultat
            Finally
                IesDinLucru()
            End Try
        Catch ex As Exception
            jurnal.Note("exceptie", ex.ToString())
            ScrieJurnal(jurnal, "exceptie", Nothing)
            GlobalErrorLog.Write("ForexeController.RuleazaTrimitereAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Deschide bancul de înregistrare (K-BOT Recorder, felia 0053) peste sesiunea FOREXE.
    ''' Fereastra e modeless și trăiește în KBot.Forexe, lângă executorul pe care îl andochează;
    ''' aici trece doar intenția și proprietarul dialogului.
    ''' </summary>
    Public Sub ShowRecorder()
        Try
            _runner.ShowRecorder(Owner)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.ShowRecorder", ex)
            Throw
        End Try
    End Sub

    ' ── Slice 0081-07: dry run, replay, and the answers kept on disk ──────

    Private Const ReplayTitle As String = "Reîncarcă un răspuns FOREXE"

    Private _dryRunMode As Boolean
    Private _replayMode As Boolean

    ''' <summary>
    ''' The dry run: every job is sent with <see cref="JobRequest.StopBeforeSave"/>, so the robot
    ''' walks the real FOREXE pages and stops right before the first step that would save.
    ''' Session only -- it is off at every start of K-BOT, on purpose.
    ''' </summary>
    Public Property DryRunMode As Boolean
        Get
            Return _dryRunMode
        End Get
        Set(value As Boolean)
            If _dryRunMode = value Then Return
            _dryRunMode = value
            If value Then _replayMode = False
            RaporteazaStare(If(value,
                "Mod probă PORNIT: robotul se oprește înainte de orice pas care salvează în FOREXE.",
                "Mod probă oprit: robotul lucrează din nou normal în FOREXE."))
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <summary>
    ''' Replay: no job reaches FOREXE. Each one is answered from a file of
    ''' <see cref="ForexeAnswerStore.Folder"/> the operator picks, as if the workflow had run and
    ''' answered that. Session only, off at every start, and it turns the dry run off.
    ''' </summary>
    Public Property ReplayMode As Boolean
        Get
            Return _replayMode
        End Get
        Set(value As Boolean)
            If _replayMode = value Then Return
            _replayMode = value
            If value Then _dryRunMode = False
            RaporteazaStare(If(value,
                "Mod reîncărcare PORNIT: FOREXE nu se atinge; răspunsurile se aleg din «Rezultate_Forexe».",
                "Mod reîncărcare oprit: robotul lucrează din nou în FOREXE."))
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <summary>
    ''' THE one way a data job reaches the robot. Replay: the answer comes from a file. Otherwise
    ''' the job runs (as a dry run when <see cref="DryRunMode"/> is on) and its answer is written to
    ''' <see cref="ForexeAnswerStore.Folder"/> whatever the outcome. Nothing = the operator
    ''' cancelled the replay (nothing ran). Called inside the busy gate, with <c>_cts</c> set.
    ''' </summary>
    Private Async Function RunOrReplayAsync(job As JobRequest, code As String) As Task(Of JobResult)
        If _replayMode Then Return AnswerFromFile(job, code)

        job.StopBeforeSave = _dryRunMode
        Dim result As JobResult = Await RunGatedAsync(Function() _runner.RunJobAsync(job, Progres(), _cts.Token))
        Dim filePath As String = ForexeAnswerStore.Save(job, code, _session, result)
        If String.IsNullOrEmpty(filePath) Then
            RaporteazaStare("Răspunsul FOREXE nu s-a putut păstra în «Rezultate_Forexe» — vezi Logs\harness_errors.log.")
        Else
            RaporteazaStare("Răspunsul FOREXE păstrat: " & filePath)
        End If
        Return result
    End Function

    ''' <summary>
    ''' Replay: the operator picks the answer for THIS job; a different workflow is refused, and a
    ''' different angajament, database or parameter set is used only after a yes. Nothing when the
    ''' operator cancelled -- then nothing ran.
    ''' </summary>
    Private Function AnswerFromFile(job As JobRequest, code As String) As JobResult
        Dim folder As String = ForexeAnswerStore.Folder
        Directory.CreateDirectory(folder)
        Dim filePath As String
        Using dlg As New OpenFileDialog With {
            .Title = $"{ReplayTitle}: {job.WorkflowName}" & If(String.IsNullOrWhiteSpace(code), "", $" «{code}»"),
            .InitialDirectory = folder,
            .Filter = $"Răspunsuri {job.WorkflowName}|{ForexeAnswerStore.FilePattern(job.WorkflowName)}|Toate răspunsurile|*.json",
            .CheckFileExists = True,
            .Multiselect = False
        }
            Dim picked As DialogResult = If(Owner Is Nothing, dlg.ShowDialog(), dlg.ShowDialog(Owner))
            If picked <> DialogResult.OK Then
                RaporteazaStare($"Reîncărcarea pentru {job.WorkflowName} a fost anulată: nu s-a ales niciun răspuns.")
                Return Nothing
            End If
            filePath = dlg.FileName
        End Using

        Dim answer As ForexeAnswer = ForexeAnswerStore.Load(filePath)
        If Not String.Equals(answer.Workflow, job.WorkflowName, StringComparison.Ordinal) Then
            KBotMessage.Show(Owner,
                $"Răspunsul ales este al workflow-ului «{answer.Workflow}», iar K-BOT are nevoie acum de «{job.WorkflowName}». " &
                "Nu se folosește.", ReplayTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            RaporteazaStare($"Reîncărcarea pentru {job.WorkflowName} a fost oprită: s-a ales un răspuns de alt tip.")
            Return Nothing
        End If

        Dim differences As New List(Of String)()
        If Not String.Equals(answer.Code, If(code, String.Empty), StringComparison.OrdinalIgnoreCase) Then
            differences.Add($"angajamentul: «{answer.Code}» în fișier, «{code}» acum")
        End If
        If Not String.Equals(answer.DbName, _session.DbName, StringComparison.OrdinalIgnoreCase) Then
            differences.Add($"baza de date: «{answer.DbName}» în fișier, «{_session.DbName}» acum")
        End If
        Dim parameters As List(Of String) = ForexeAnswerStore.ParameterDifferences(answer, job)
        If parameters.Count > 0 Then differences.Add("datele trimise robotului: " & String.Join(", ", parameters))
        If differences.Count > 0 Then
            Dim question As String =
                $"Răspunsul «{Path.GetFileName(filePath)}» nu a fost înregistrat pentru aceeași cerere:" & vbCrLf & "  " &
                String.Join(vbCrLf & "  ", differences) & vbCrLf & vbCrLf &
                "Îl folosesc totuși, ca și cum FOREXE ar fi răspuns așa acum?"
            If KBotMessage.Show(Owner, question, ReplayTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                                MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
                RaporteazaStare($"Reîncărcarea pentru {job.WorkflowName} a fost anulată.")
                Return Nothing
            End If
        End If

        RaporteazaStare($"{job.WorkflowName}: răspuns reîncărcat din «{Path.GetFileName(filePath)}» — FOREXE nu a fost atins.")
        Return ForexeAnswerStore.ToJobResult(answer)
    End Function

    ' ── Interne ──────────────────────────────────────────────────────────

    ''' <summary>
    ''' Cea mai recentă <c>DataFX</c> din istoricul LOCAL al angajamentului, sau Nothing.
    ''' Un eșec de citire NU oprește descărcarea: cade pe fluxul complet (mai mult de lucru,
    ''' dar corect) și spune asta în starea afișată — niciodată o dată inventată.
    ''' </summary>
    Private Async Function UltimaDataIstoric(cod As String,
                                             citesteIstoric As Func(Of String, CancellationToken, Task(Of IstoricInfo))) As Task(Of Date?)
        Return (Await StareLocalaAsync(cod, citesteIstoric)).UltimaData
    End Function

    ''' <summary>
    ''' What the server already holds about an angajament and the download needs to choose its flow:
    ''' the latest local history date (REVERSE or complete) and, since slice 0108, whether the
    ''' initial credit was already read (it is read ONCE, so a failed or silent answer means
    ''' «already read»: the robot never opens «Informații complete contract» on a guess).
    ''' </summary>
    Friend NotInheritable Class StareLocala
        Public Property UltimaData As Date?
        Public Property CreditInitialCitit As Boolean = True
    End Class

    Private Async Function StareLocalaAsync(cod As String,
                                            citesteIstoric As Func(Of String, CancellationToken, Task(Of IstoricInfo))) As Task(Of StareLocala)
        Dim stare As New StareLocala()
        If citesteIstoric Is Nothing Then Return stare
        Try
            Dim info As IstoricInfo = Await citesteIstoric(cod, _cts.Token)
            If info Is Nothing Then Return stare
            stare.CreditInitialCitit = info.CreditInitialCitit
            If info.Randuri Is Nothing OrElse info.Randuri.Count = 0 Then Return stare
            Dim date_ = info.Randuri.Where(Function(r) r.DataFx.HasValue).Select(Function(r) r.DataFx.Value).ToList()
            If date_.Count = 0 Then Return stare
            stare.UltimaData = date_.Max()
            Return stare
        Catch ex As Exception
            ' Frontieră de decizie, nu de date: logăm, anunțăm și mergem pe fluxul complet.
            GlobalErrorLog.Write("ForexeController.StareLocalaAsync", ex)
            RaporteazaStare($"Istoricul local pentru «{cod}» nu s-a putut citi ({ex.Message}) — rulez prelucrarea completă.")
            Return New StareLocala()
        End Try
    End Function

    ''' <summary>
    ''' Scrie cutia neagră a unei descărcări și SPUNE unde a ajuns. Calea se anunță pe consolă
    ''' pentru că folderul e tot rostul feliei: operatorul trebuie să-l poată trimite mai
    ''' departe fără să-l caute. Dacă scrierea însăși a eșuat, se spune și asta — un jurnal
    ''' lipsă nu are voie să treacă neobservat.
    ''' </summary>
    Private Sub ScrieJurnal(jurnal As ForexeRunDump, rezultatFinal As String,
                            rezultat As JobResult, Optional mapat As Object = Nothing)
        Dim cale As String = jurnal.Save(rezultatFinal, rezultat, mapat)
        If String.IsNullOrEmpty(cale) Then
            RaporteazaStare("Jurnalul descărcării nu s-a putut scrie — vezi Logs\harness_errors.log.")
        Else
            RaporteazaStare("Jurnalul descărcării: " & cale)
        End If
    End Sub

    ''' <summary>
    ''' Slice 0084: reads the «Operațiuni necorectate» table of the page the login left the
    ''' browser on and raises <see cref="UncorrectedOperationsFound"/> when it has rows.
    ''' A page that cannot be read does NOT fail the connection: it is logged and said on the
    ''' console, and the session stays usable.
    ''' </summary>
    Private Async Function ReadUncorrectedOperationsAsync() As Task
        Dim page As UncorrectedOperationsPage
        Try
            page = UncorrectedOperations.FromPageJson(Await _runner.ReadUncorrectedOperationsAsync())
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.ReadUncorrectedOperationsAsync", ex)
            RaporteazaStare("Operațiunile necorectate din pagina FOREXE nu au putut fi citite: " & ex.Message)
            Return
        End Try
        If Not page.Found OrElse page.Rows.Count = 0 Then Return
        RaporteazaStare($"Pagina FOREXE arată {page.Rows.Count} operațiuni necorectate.")
        Try
            RaiseEvent UncorrectedOperationsFound(Me, page)
        Catch ex As Exception
            ' Event boundary: a subscriber that throws must not undo a good connection.
            GlobalErrorLog.Write("ForexeController.ReadUncorrectedOperationsAsync", ex)
        End Try
    End Function

    ' Slice 0100: tells the shell a connection succeeded. Event boundary: a subscriber that throws
    ' must not undo a good connection.
    Private Sub RidicaConectat()
        Try
            RaiseEvent Connected(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.RidicaConectat", ex)
        End Try
    End Sub

    ' Deschide sesiunea dacă nu există; False = operatorul a anulat sau conectarea a eșuat.
    Private Async Function AsiguraSesiuneAsync() As Task(Of Boolean)
        If _replayMode Then Return True
        If IsConnected Then Return True
        Return Await ConnectAsync()
    End Function

    ''' <summary>
    ''' Debug AND no certificate on the token/smartcard: Connect goes ahead WITHOUT one.
    ''' Authenticating to FOREXE will fail, but the browser stays open (decision A3 in
    ''' <c>ForexeRunner.RunAsync</c>), so docking, the recorder and the Wicket monitor can be
    ''' tried on a machine that does not have the token at hand.
    '''
    ''' <para>Release has no such door: there a missing token stops the connection, as before.
    ''' Neither does Debug when the token IS present - the certificate dialog opens normally
    ''' and an operator cancel stays a cancel.</para>
    ''' </summary>
    Private Shared Function NoTokenInDebug() As Boolean
        Return False
#If DEBUG Then
        Try
            Return CertificateService.GetSmartcardCertificates().Count = 0
        Catch ex As Exception
            ' The reader itself may be missing from the machine - still "no token".
            GlobalErrorLog.Write("ForexeController.NoTokenInDebug", ex)
            Return True
        End Try
#Else
        Return False
#End If
    End Function

    ''' <summary>Picker de certificat în mod manual de PIN (utilizatorul tastează PIN-ul în dialogul Windows).</summary>
    Private Function SelectCertificate() As X509Certificate2
        Try
            Using dlg As New CertificateSelectionForm(manualPin:=True)
                Dim rezultat As DialogResult = If(Owner Is Nothing, dlg.ShowDialog(), dlg.ShowDialog(Owner))
                If rezultat = DialogResult.OK Then Return dlg.SelectedCertificate
            End Using
            Return Nothing
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.SelectCertificate", ex)
            Throw
        End Try
    End Function

    ' Puntea de progres dată runner-ului: procentul 0..100 ajunge la ambele suprafețe.
    Private Function Progres() As IProgress(Of Integer)
        Return New Progress(Of Integer)(Sub(p)
                                            _ultimulProcent = p
                                            RaiseEvent ProgressChanged(Me, p)
                                        End Sub)
    End Function

    ' Slice 0097-16: the time the robot works must not count against the server session. Any request restarts its 30 minutes, so a
    ' small read goes out when a run starts, every 10 minutes while it lasts (a shorter run sends none in between) and when it
    ' ends or fails. A GET passes the closed gate. If K-BOT dies, the signals stop and the session expires by itself.
    Private Shared ReadOnly SessionSignalEvery As TimeSpan = TimeSpan.FromMinutes(10)
    Private ReadOnly _authApi As IAuthApi

    Private Async Function RunGatedAsync(Of T)(run As Func(Of Task(Of T))) As Task(Of T)
        ' First of all: an expired session is renewed before the robot starts.
        Await SignalSessionAsync(k_renew:=True).ConfigureAwait(True)
        Using k_runEnded As New CancellationTokenSource()
            Dim k_signals As Task = SignalWhileRunningAsync(k_runEnded.Token)
            Try
                Return Await RunBehindGateAsync(run).ConfigureAwait(True)
            Finally
                k_runEnded.Cancel()
                Dim k_last As Task = SignalSessionAsync(k_renew:=False)
            End Try
        End Using
    End Function

    Private Async Function SignalWhileRunningAsync(k_runEnded As CancellationToken) As Task
        Try
            Do
                Await Task.Delay(SessionSignalEvery, k_runEnded).ConfigureAwait(True)
                Await SignalSessionAsync(k_renew:=False).ConfigureAwait(True)
            Loop
        Catch ex As OperationCanceledException
            ' The run ended: nothing more to send.
        End Try
    End Function

    ' Never throws: the robot does not depend on it. Only the first signal may open the login window.
    Private Async Function SignalSessionAsync(k_renew As Boolean) As Task
        If _authApi Is Nothing OrElse Not _session.IsAuthenticated Then Return
        Try
            If k_renew Then
                Await ShellReauth.Gate.RunAsync(Function() ReadForSessionAsync()).ConfigureAwait(True)
            Else
                Await ReadForSessionAsync().ConfigureAwait(True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.SignalSessionAsync", ex)
        End Try
    End Function

    Private Async Function ReadForSessionAsync() As Task
        Using k_limit As New CancellationTokenSource(TimeSpan.FromSeconds(10))
            Await _authApi.GetMyUnitsAsync(_session.Token, k_limit.Token).ConfigureAwait(True)
        End Using
    End Function

    ''' <summary>
    ''' Slice 0098: one robot run with the server gate closed -- nothing goes to or comes from the
    ''' K-BOT server until it ends (the robot's own Excel / marker requests excepted, see
    ''' <see cref="ServerGate"/>). Closing waits for the requests already on the wire.
    ''' </summary>
    ''' <remarks>Around the runner call ONLY: the server reads an operation needs before the run
    ''' (the local history for REVERSE, the last statement date) happen before this, and the ingest
    ''' after it.</remarks>
    Private Async Function RunBehindGateAsync(Of T)(run As Func(Of Task(Of T))) As Task(Of T)
        If _gate Is Nothing Then Return Await run().ConfigureAwait(True)
        Await _gate.CloseAsync().ConfigureAwait(True)
        Try
            Return Await run().ConfigureAwait(True)
        Finally
            _gate.Open()
        End Try
    End Function

    Private Sub IntraInLucru()
        _cts = New CancellationTokenSource()
        _busy = True
        _ultimulProcent = 0
        RaiseEvent StateChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub IesDinLucru()
        _busy = False
        _cts?.Dispose()
        _cts = Nothing
        RaiseEvent StateChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub RaporteazaStare(mesaj As String)
        _ultimaStare = If(mesaj, String.Empty)
        RaiseEvent StatusChanged(Me, _ultimaStare)
    End Sub

    ''' <summary>
    ''' Says it on the console AND remembers it as the reason the intent came back empty,
    ''' so the shell can put it in front of the operator. Only for things that actually went
    ''' wrong -- an operator cancel goes through RaporteazaStare and leaves LastFailure empty.
    ''' </summary>
    Private Sub RaporteazaEsec(mesaj As String)
        _ultimulEsec = If(mesaj, String.Empty)
        RaporteazaStare(mesaj)
    End Sub

    ' Starea venită din executor (prin runner) merge mai departe neschimbată.
    Private Sub Runner_StatusUpdated(sender As Object, status As String)
        Try
            RaporteazaStare(status)
        Catch ex As Exception
            ' Frontieră de eveniment: un abonat care aruncă nu are voie să oprească robotul.
            GlobalErrorLog.Write("ForexeController.Runner_StatusUpdated", ex)
        End Try
    End Sub

    ' Browserul s-a andocat sau s-a ascuns fără ca butonul din consolă să fi fost apăsat
    ' (operatorul a închis fereastra care îl găzduia): eticheta «Arată/Ascunde browserul»
    ' se recitește prin StateChanged, ca la orice altă schimbare de stare.
    Private Sub Runner_BrowserVisibilityChanged(sender As Object, e As EventArgs)
        Try
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ForexeController.Runner_BrowserVisibilityChanged", ex)
        End Try
    End Sub

    ' The in-page watcher spoke (slice 0073). Re-raised unchanged; the shell decides.
    Private Sub Runner_OperationCaptured(sender As Object, ev As ForexeWatchEvent)
        Try
            RaiseEvent OperatiuneCapturata(Me, ev)
        Catch ex As Exception
            ' Event boundary: a subscriber that throws must not stop the robot.
            GlobalErrorLog.Write("ForexeController.Runner_OperationCaptured", ex)
        End Try
    End Sub

End Class
