Imports System
Imports System.Collections.Concurrent
Imports System.IO
Imports System.Linq
Imports System.Security.Cryptography.X509Certificates
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms   ' RecorderForm (bancul de înregistrare) + IWin32Window.
Imports GeneralClasses   ' JobHistoryManager (istoricul lucrărilor FOREXE).
Imports KBot.Common      ' ExcelJob (payload-ul parseExcel dat procesorului).
Imports KBot.Domain      ' CelulaTabel / RandTabel / TabelRezultat (decizia D-N).
Imports Newtonsoft.Json.Linq
Imports WorkflowModels   ' Workflow (modelele). WorkflowExecutor e în namespace global.

Namespace KBot.Forexe

    ''' <summary>
    ''' Rulează workflow-uri .wfl in-process prin WorkflowExecutor.
    ''' Singleton cu stare: după o conectare reușită ține executorul (deci sesiunea
    ''' browser/autentificarea) viu pentru job-urile următoare. Conectarea NU închide browserul.
    ''' </summary>
    Public Class ForexeRunner
        Implements IForexeRunner, Global.IForexeDocumentUpload, Global.IForexeDisconnect

        Private _logger As RichTextBoxLogger
        Private _executor As WorkflowExecutor
        ' Gardianul ferestrei de PIN (port din KBOT_IPC): cedează prim-planul cât e PIN-ul pe
        ' ecran și îl repune după. Trăiește cât sesiunea; se oprește singur la anularea token-ului.
        Private _guardian As PinWindowGuardian

        ' Bancul de înregistrare (felia 0053). Modeless, creat la prima cerere și ținut cât
        ' trăiește: se închide singur, iar la închidere se anulează referința de aici.
        Private _recorder As RecorderForm

        ' Procesorul Excel (bridge DI către ApiClient.ProcessExcelAsync): executorul
        ' primește prin el conversia Excel->JSON fără ca FOREXE să depindă de KBot.Api.
        ' Token-ul bearer și adresa stau în ApiClient; re-login-ul e transparent aici.
        Private ReadOnly _excelProcessor As Func(Of ExcelJob, CancellationToken, Task(Of String))

        ' Slice 0076: who reserves the ids the FOREXE page writes into a reservation's motive /
        ' a reception's description - (tip, cod) -> the marker text. The same kind of DI bridge
        ' as the Excel one: the HTTP call lives in ApiClient, FOREXE only gets this Func.
        Private ReadOnly _marcajProvider As Func(Of String, String, CancellationToken, Task(Of String))

        Public Sub New(excelProcessor As Func(Of ExcelJob, CancellationToken, Task(Of String)),
                       marcajProvider As Func(Of String, String, CancellationToken, Task(Of String)))
            _excelProcessor = excelProcessor
            _marcajProvider = marcajProvider
        End Sub

        ''' <summary>
        ''' Leagă logger-ul FOREXE (panoul de log K-BOT). Apelat o singură dată, după ce panoul există.
        ''' RichTextBoxLogger cere RichTextBox-ul la construcție, deci nu poate fi injectat în ctor
        ''' (runner-ul e singleton creat înainte de MainForm). Aici e seam-ul pentru viitorul
        ''' logger-fișier centralizat (se va atașa o variantă compusă).
        ''' </summary>
        Public Sub AttachLogger(logger As RichTextBoxLogger)
            _logger = logger
        End Sub

        ''' <summary>
        ''' LINIA DE STARE, retransmisă gazdelor — echivalentul exact al lui <c>lblStatus</c> din
        ''' <c>KBOT_IPC</c> (felia 0040).
        '''
        ''' <para>Ce trece prin ea, la fel ca acolo: frazele de FAZĂ ale robotului («Lansare
        ''' browser...», «Execut: X.wfl...», «În așteptare...») și mesajele <c>OnLogMessage</c> ale
        ''' executorului — adică pașii <c>Log</c> scriși în workflow și rândurile de progres ale
        ''' scrapingului. Astea sunt propoziții pentru operator.</para>
        '''
        ''' <para>Ce NU mai trece: <c>OnStatusUpdate</c>, adică «[MAIN] Pasul 7/23: Click [#btn]».
        ''' Aceea e trasarea pas cu pas a motorului, iar în KBOT_IPC nu a ajuns niciodată în
        ''' <c>lblStatus</c> — rămâne unde îi e locul, în jurnalul consolei.</para>
        ''' </summary>
        Public Event StatusUpdated As EventHandler(Of String) Implements IForexeRunner.StatusUpdated

        ''' <summary>True dacă există o sesiune (executor cu browser deschis).</summary>
        Public ReadOnly Property HasLiveSession As Boolean Implements IForexeRunner.HasLiveSession
            Get
                Return _executor IsNot Nothing AndAlso _executor.IsBrowserOpen
            End Get
        End Property

        ''' <summary>
        ''' Browserul s-a andocat într-un formular sau s-a ascuns (felia 0070). Vine de pe firul
        ''' care a terminat operația — gazdele trec pe firul de UI înainte de a atinge un control.
        ''' </summary>
        Public Event BrowserVisibilityChanged As EventHandler Implements IForexeRunner.BrowserVisibilityChanged

        ''' <summary>
        ''' The floating K-BOT menu in the page reported an operation (slice 0073). Comes
        ''' straight from the executor's callback thread; hosts marshal to UI themselves.
        ''' </summary>
        Public Event OperationCaptured As EventHandler(Of ForexeWatchEvent) Implements IForexeRunner.OperationCaptured

        ''' <summary>
        ''' Arată pagina browserului — ANDOCATĂ în fereastra recorderului, deschisă doar pentru
        ''' privit (panoul de înregistrare stins). Fereastra Chromium nu apare niciodată singură
        ''' pe ecran (felia 0070): are buton de închidere, iar o apăsare pe el omoară sesiunea
        ''' FOREXE cu tot ce urma să ruleze pe ea. Dacă recorderul e deja deschis pentru
        ''' înregistrare, rămâne așa — doar e adus în față și, la nevoie, browserul e andocat la loc.
        ''' Fără sesiune vie nu e un no-op tăcut: apelantul (butonul «Arată browserul») trebuie
        ''' să afle de ce nu s-a întâmplat nimic.
        ''' </summary>
        Public Async Function ShowBrowserAsync(owner As IWin32Window) As Task Implements IForexeRunner.ShowBrowserAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then
                Throw New InvalidOperationException("Nicio sesiune activă — nu există browser de arătat.")
            End If
            Try
                Dim form As RecorderForm = ShowRecorderCore(owner, viewOnly:=True)
                ' Un formular NOU se andochează singur la Shown; unul deja deschis trebuie
                ' întrebat aici — poate operatorul îl detașase între timp.
                If form.IsHandleCreated AndAlso form.Visible Then
                    Await form.EnsureDockedAsync()
                End If
            Catch ex As Exception
                _logger?.LogException(ex, "Eroare la aducerea browserului în față")
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Ascunde browserul (perechea lui ShowBrowserAsync): îl detașează din orice formular îl
        ''' găzduiește și îl parchează în afara ecranului. Recorderul deschis doar pentru privit
        ''' se închide — nu mai are ce arăta; cel deschis pentru înregistrare rămâne, cu pașii
        ''' lui, și își stinge singur butoanele de andocare.
        ''' </summary>
        Public Async Function HideBrowserAsync() As Task Implements IForexeRunner.HideBrowserAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then
                Throw New InvalidOperationException("Nicio sesiune activă — nu există browser de ascuns.")
            End If
            Try
                ' Întâi browserul, apoi fereastra: la închidere recorderul găsește browserul
                ' deja detașat și nu mai are nimic de făcut decât să dispară.
                Await _executor.HideBrowserWindowAsync()
                Dim form As RecorderForm = _recorder
                If form IsNot Nothing AndAlso Not form.IsDisposed AndAlso form.ViewOnly Then
                    form.Close()
                End If
            Catch ex As Exception
                _logger?.LogException(ex, "Eroare la ascunderea browserului")
                Throw
            End Try
        End Function

        ''' <summary>Browserul e la vedere acum (andocat într-un formular)? False și când nu există sesiune.</summary>
        Public ReadOnly Property IsBrowserVisible As Boolean Implements IForexeRunner.IsBrowserVisible
            Get
                If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return False
                Return _executor.IsBrowserVisible
            End Get
        End Property

        ''' <summary>The panel the browser is docked into, or Nothing (slice 0074).</summary>
        Public ReadOnly Property BrowserHost As Control Implements IForexeRunner.BrowserHost
            Get
                If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return Nothing
                Return _executor.DockHost
            End Get
        End Property

        ''' <summary>
        ''' Docks the live browser into a host of the shell (the «Browser FOREXE» view, slice
        ''' 0074) and puts the floating K-BOT menu into the page. A browser docked elsewhere is
        ''' taken over: the view was asked for, so it wins; a recorder opened only for looking
        ''' has nothing left to show and closes, one opened for recording stays (its buttons
        ''' follow the dock state by themselves).
        ''' </summary>
        Public Async Function DockBrowserAsync(host As Control) As Task Implements IForexeRunner.DockBrowserAsync
            ArgumentNullException.ThrowIfNull(host)
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then
                Throw New InvalidOperationException("Nicio sesiune activă — nu există browser de andocat.")
            End If
            Try
                If _executor.IsDocked Then
                    If _executor.DockHost Is host Then
                        Await _executor.StartWatchingAsync()
                        Return
                    End If
                    Await _executor.UndockBrowserAsync()
                    Dim form As RecorderForm = _recorder
                    If form IsNot Nothing AndAlso Not form.IsDisposed AndAlso form.ViewOnly Then
                        form.Close()
                    End If
                End If
                Await _executor.DockBrowserToAsync(host)
                ' The menu is the view's whole point (zoom, the watcher, «which angajament is
                ' on the page»), so a page that will not take it is reported, not hidden.
                Await _executor.StartWatchingAsync()
            Catch ex As Exception
                _logger?.LogException(ex, "Eroare la andocarea browserului în vederea shell-ului")
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Undocks and hides the browser only when <paramref name="host"/> holds it. A host
        ''' that is going away (the view was hidden, the shell is closing) must not touch a
        ''' browser that another host took over in the meantime.
        ''' </summary>
        Public Async Function ReleaseBrowserAsync(host As Control) As Task Implements IForexeRunner.ReleaseBrowserAsync
            If host Is Nothing Then Return
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return
            If Not _executor.IsDocked OrElse _executor.DockHost IsNot host Then Return
            Try
                Await _executor.HideBrowserWindowAsync()
            Catch ex As Exception
                _logger?.LogException(ex, "Eroare la eliberarea browserului din vederea shell-ului")
                Throw
            End Try
        End Function

        ''' <summary>The angajament code on the page now; empty without a session (slice 0074).</summary>
        Public Async Function ReadPageAngajamentAsync() As Task(Of String) Implements IForexeRunner.ReadPageAngajamentAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return String.Empty
            Return Await _executor.ReadPageAngajamentAsync()
        End Function

        ''' <summary>The «Operatiuni necorectate» table of the page (slice 0084); empty without a session.</summary>
        Public Async Function ReadUncorrectedOperationsAsync() As Task(Of String) Implements IForexeRunner.ReadUncorrectedOperationsAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return String.Empty
            Try
                Return Await _executor.ReadUncorrectedOperationsAsync()
            Catch ex As Exception
                _logger?.LogException(ex, "Eroare la citirea operațiunilor necorectate din pagina FOREXE")
                Throw
            End Try
        End Function

        ''' <summary>Slice 0088: a PDF into «Transmitere documente electronice»; FOREXE's answer.</summary>
        Public Async Function UploadElectronicDocumentAsync(pdfPath As String) As Task(Of String) _
            Implements Global.IForexeDocumentUpload.UploadElectronicDocumentAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then
                Throw New InvalidOperationException("Nu există o sesiune FOREXE deschisă.")
            End If
            Try
                Return Await _executor.UploadElectronicDocumentAsync(pdfPath)
            Catch ex As Exception
                _logger?.LogException(ex, "Eroare la încărcarea documentului în FOREXE")
                Throw
            End Try
        End Function

        ''' <summary>Slice 0088-04: the FOREXE receipt of an uploaded document, from the SNM inbox.</summary>
        Public Async Function FindReceiptAsync(registrationIndex As String) As Task(Of ForexeReceipt) _
            Implements Global.IForexeDocumentUpload.FindReceiptAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then
                Throw New InvalidOperationException("Nu există o sesiune FOREXE deschisă.")
            End If
            If _logger Is Nothing Then
                Throw New InvalidOperationException("Logger neatașat — apelează AttachLogger înainte de FindReceiptAsync.")
            End If
            Try
                Return Await ForexeSNM.CautaRecipisaAsync(_executor.CurrentPage, _logger, registrationIndex,
                                                          CancellationToken.None).ConfigureAwait(False)
            Catch ex As Exception
                _logger.LogException(ex, "Eroare la căutarea recipisei în FOREXE")
                Throw
            End Try
        End Function

        ''' <summary>The operator's page choices, sent to the live page; a no-op without one.</summary>
        Public Async Function ApplyPageConfigAsync() As Task Implements IForexeRunner.ApplyPageConfigAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return
            Try
                Await _executor.ApplyWatchConfigAsync(ForexeWatchConfig.JsonNow())
            Catch ex As Exception
                _logger?.LogException(ex, "Eroare la trimiterea setărilor paginii în browser")
                Throw
            End Try
        End Function

        ''' <summary>The page's element outline; "[]" without a session.</summary>
        Public Async Function ReadPageElementsAsync() As Task(Of String) Implements IForexeRunner.ReadPageElementsAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return "[]"
            Return Await _executor.ReadPageElementsAsync()
        End Function

        ''' <summary>A frame over one listed element of the page; "" without a session.</summary>
        Public Async Function HighlightPageElementAsync(index As Integer) As Task(Of String) Implements IForexeRunner.HighlightPageElementAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return String.Empty
            Return Await _executor.HighlightPageElementAsync(index)
        End Function

        ''' <summary>
        ''' A picture of the live page for the two documents (operator, 28.09.2026); Nothing
        ''' without a session. The capture itself never throws - a missing picture must not
        ''' cost the operator the work it was taken beside.
        ''' </summary>
        Public Async Function CapturePaginaAsync(paginaOriginala As Boolean) As Task(Of Byte()) Implements IForexeRunner.CapturePaginaAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return Nothing
            Return Await _executor.CapturePageAsync(paginaOriginala)
        End Function

        ''' <summary>«Informații complete contract», scrolled right; Nothing without a session.</summary>
        Public Async Function CaptureInfoCompleteAsync(paginaOriginala As Boolean) As Task(Of Byte()) Implements IForexeRunner.CaptureInfoCompleteAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return Nothing
            Return Await _executor.CaptureInfoCompleteAsync(paginaOriginala)
        End Function

        ''' <summary>
        ''' Who answers the page when it holds a click for a picture. Kept on the runner, like
        ''' the marker bridge, so a session opened later gets it too (see RunJobAsync).
        ''' </summary>
        Public Sub SetCapturaProvider(provider As Func(Of String, CancellationToken, Task(Of Boolean))) Implements IForexeRunner.SetCapturaProvider
            _capturaProvider = provider
            If _executor IsNot Nothing Then _executor.SetCapturaProvider(provider)
        End Sub

        Private _capturaProvider As Func(Of String, CancellationToken, Task(Of Boolean))

        ''' <summary>The next reservation session photographs again; quiet without a session.</summary>
        Public Async Function ResetShotSessionAsync() As Task Implements IForexeRunner.ResetShotSessionAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then Return
            Await _executor.ResetShotSessionAsync()
        End Function

        ''' <summary>Re-fits the docked browser to its host; a no-op when it is not docked.</summary>
        Public Async Function SyncBrowserBoundsAsync() As Task Implements IForexeRunner.SyncBrowserBoundsAsync
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen OrElse Not _executor.IsDocked Then Return
            Try
                Await _executor.SyncDockedBoundsAsync()
            Catch ex As Exception
                _logger?.LogException(ex, "Eroare la resincronizarea browserului andocat")
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Deschide bancul de înregistrare peste sesiunea curentă. Fără sesiune vie nu are ce
        ''' andoca și ce înregistra, deci aruncă — apelantul trebuie să afle de ce nu se
        ''' întâmplă nimic, la fel ca la «Arată browserul». Un recorder deschis doar pentru
        ''' privit trece în modul de înregistrare — panoul din dreapta se aprinde.
        ''' </summary>
        Public Sub ShowRecorder(owner As IWin32Window) Implements IForexeRunner.ShowRecorder
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then
                Throw New InvalidOperationException(
                    "Nicio sesiune activă — recorderul are nevoie de un browser pornit.")
            End If

            Try
                ShowRecorderCore(owner, viewOnly:=False)
            Catch ex As Exception
                _logger?.LogException(ex, "Eroare la deschiderea recorderului")
                Throw
            End Try
        End Sub

        ''' <summary>
        ''' O singură fereastră de recorder pentru amândouă intențiile. Modul se poate doar
        ''' RIDICA (privit → înregistrare), niciodată coborî: o cerere de «arată browserul» peste
        ''' un recorder în care operatorul înregistrează nu are voie să-i stingă panoul.
        ''' Fereastra nouă se andochează singură la Shown (RecorderForm).
        ''' </summary>
        Private Function ShowRecorderCore(owner As IWin32Window, viewOnly As Boolean) As RecorderForm
            Dim fresh As Boolean = _recorder Is Nothing OrElse _recorder.IsDisposed
            If fresh Then
                _recorder = New RecorderForm()
                AddHandler _recorder.FormClosed, AddressOf Recorder_FormClosed
            End If

            If fresh OrElse Not viewOnly Then _recorder.ViewOnly = viewOnly

            ' Legarea se reface la fiecare deschidere: o reconectare a schimbat executorul.
            _recorder.AttachExecutor(_executor)

            If _recorder.Visible Then
                If _recorder.WindowState = FormWindowState.Minimized Then
                    _recorder.WindowState = FormWindowState.Normal
                End If
                _recorder.Activate()
            ElseIf owner Is Nothing Then
                _recorder.Show()
            Else
                _recorder.Show(owner)
            End If
            Return _recorder
        End Function

        Private Sub Recorder_FormClosed(sender As Object, e As FormClosedEventArgs)
            _recorder = Nothing
        End Sub

        Private Sub OnExecutorDockStateChanged(docked As Boolean)
            Try
                RaiseEvent BrowserVisibilityChanged(Me, EventArgs.Empty)
            Catch ex As Exception
                ' Frontieră de eveniment: un abonat care aruncă nu are voie să oprească andocarea.
                _logger?.LogException(ex, "Eroare la anunțarea schimbării de vizibilitate a browserului")
            End Try
        End Sub

        ' The in-page watcher spoke (slice 0073): passed on as it is. The executor already
        ' wrote the line the operator reads in the console.
        Private Sub OnExecutorWatchEvent(ev As ForexeWatchEvent)
            Try
                RaiseEvent OperationCaptured(Me, ev)
            Catch ex As Exception
                ' Event boundary: a subscriber that throws must not reach the Playwright callback.
                GlobalErrorLog.Write("ForexeRunner.OnExecutorWatchEvent", ex)
                _logger?.LogException(ex, "Eroare la anunțarea operațiunii urmărite în FOREXE")
            End Try
        End Sub

        ''' <summary>
        ''' Desprinde recorderul de executorul care urmează să moară. Fără asta ar rămâne cu un
        ''' executor închis în mână și cu butoanele de andocare aprinse degeaba. Recorderul
        ''' deschis doar pentru privit se închide de tot: fără browser nu mai are rost.
        ''' </summary>
        Private Sub DetachRecorder()
            Dim form As RecorderForm = _recorder
            If form Is Nothing OrElse form.IsDisposed Then Return
            Try
                Dim release As Action = Sub()
                                            form.DetachExecutor()
                                            If form.ViewOnly Then form.Close()
                                        End Sub
                If form.IsHandleCreated AndAlso form.InvokeRequired Then
                    form.BeginInvoke(release)
                Else
                    release()
                End If
            Catch ex As Exception
                ' Curățenie: o desprindere ratată nu are voie să oprească închiderea sesiunii.
                _logger?.LogException(ex, "Eroare la desprinderea recorderului")
            End Try
        End Sub

        Public Async Function RunAsync(job As JobRequest,
                                       certificate As X509Certificate2,
                                       progress As IProgress(Of Integer),
                                       ct As CancellationToken) As Task(Of JobResult) Implements IForexeRunner.RunAsync

            If _logger Is Nothing Then
                Throw New InvalidOperationException("Logger neatașat — apelează AttachLogger înainte de RunAsync.")
            End If

            ' Conectarea forțează întotdeauna o sesiune nouă.
            Await DisposeExecutorAsync()

            ' Istoricul se DESCHIDE înainte de orice altceva: de aici încolo fiecare linie scrisă
            ' în jurnal intră și în intrarea acestei lucrări (RichTextBoxLogger → AppendLog), deci
            ' și un eșec de la prima verificare are unde să se vadă.
            JobHistoryManager.StartJob(job.WorkflowName, DescrieCererea(job))

            Try
                If String.IsNullOrEmpty(job.WflPath) OrElse Not File.Exists(job.WflPath) Then
                    Return Failed($"Fișierul workflow lipsește: {job.WflPath}")
                End If

                ' Bridge progres: (currentStep, totalSteps) -> procent 0..100
                Dim progressAction As Action(Of Integer, Integer) =
                    Sub(currentStep As Integer, totalSteps As Integer)
                        If progress Is Nothing Then Return
                        Dim pct As Integer = If(totalSteps > 0, CInt(Math.Min(100, currentStep / totalSteps * 100)), 0)
                        progress.Report(pct)
                    End Sub

                ' Stealth ÎNTOTDEAUNA (felia 0070). KBOT_IPC avea `isStealth = Not
                ' jobToRun.ShowBrowser`; aici fereastra Chromium se naște off-screen, în afara
                ' Taskbar/Alt-Tab, și nu apare niciodată singură pe ecran. Operatorul vede
                ' pagina doar andocată în recorder — vezi ShowBrowserAsync / HideBrowserAsync.
                _executor = New WorkflowExecutor(
                    logger:=_logger,
                    certificate:=certificate,
                    stealthMode:=True,
                    stepByStep:=False,
                    confirmStep:=Nothing,
                    stepOnlyCheckpoints:=False,
                    progressCallback:=progressAction,
                    useSnapAssist:=False,
                    cancellationToken:=ct)

                ' PIN MANUAL (decizie A3): utilizatorul tastează PIN-ul în dialogul Windows.
                ' Niciun SendKeys de PIN.
                _executor.ManualPinMode = True

                ' The operator's choice (slice 0072, «Setări» -> FOREXE): whether the docked
                ' browser keeps its own toolbar out of the viewer. Read per job, so a change in
                ' the window reaches the next job without a restart.
                _executor.HideChromeWhenDocked = AppSettings.Current.ForexeHideBrowserChrome
                ApplyPacing()

                ' Procesorul Excel pentru apelurile parseExcel din workflow. Tot HTTP-ul
                ' (adresă + token bearer + POST) stă în ApiClient; re-login-ul e transparent.
                _executor.SetExcelProcessor(_excelProcessor)
                _executor.SetDownloadCheck(job.DownloadCheck)
                _executor.SetMarcajProvider(_marcajProvider)
                ' Operator, 28.09.2026: who takes the picture when the page holds a click.
                _executor.SetCapturaProvider(_capturaProvider)

                AddHandler _executor.OnStatusUpdate, AddressOf OnExecutorStatus
                AddHandler _executor.OnLogMessage, AddressOf OnExecutorLogMessage
                AddHandler _executor.OnBrowserClosed, AddressOf OnExecutorBrowserClosed
                AddHandler _executor.OnDockStateChanged, AddressOf OnExecutorDockStateChanged
                AddHandler _executor.OnWatchEvent, AddressOf OnExecutorWatchEvent

                ' Gardianul ferestrei de PIN, pornit ÎNAINTE de lansarea browserului — ca în
                ' KBOT_IPC, unde StartUiGuardian merge imediat după inițializarea executorului.
                ' Cu browserul ascuns, dialogul de PIN e singurul lucru vizibil din tot fluxul:
                ' dacă rămâne acoperit, conectarea pare blocată.
                _guardian = New PinWindowGuardian(_logger)
                _guardian.Start()

                ' Frazele de fază — aceleași ca în KBOT_IPC, care le punea direct în lblStatus.
                Anunta("Lansare browser...")
                Await Task.Run(Function() _executor.LaunchAndPositionBrowserAsync())

                Anunta("Autentificare...")
                Dim xml As String = File.ReadAllText(job.WflPath)
                ' Slice ORG0-01: a run that is not a FOREXE connection (the Finantare.Org robot) carries plain parameters
                ' ({{NAME}} in the file) and secrets (only in the executor's memory, read as [[NAME]]).
                xml = ApplyPlainParameters(xml, job)
                _executor.ClearAllVariables()
                For Each k_secret In job.Secrets
                    _executor.SetVariable(k_secret.Key, k_secret.Value)
                Next
                WorkflowParser.Logger = _logger
                Dim workflow As Workflow = WorkflowParser.Parse(xml, job.WflPath)
                _executor.SetWorkflowPath(job.WflPath)

                Anunta($"Execut: {Path.GetFileName(job.WflPath)}...")
                Await Task.Run(Function() _executor.ExecuteAsync(workflow))

                ' Same rule as RunJobAsync (slice 0057): a flow that stopped itself has not
                ' connected. «Conectare» carries no <Exit> today, but the two paths must not
                ' answer differently if one is ever added.
                Dim opritDeExit As String = _executor.ExitMessage
                If Not String.IsNullOrWhiteSpace(opritDeExit) Then
                    _logger.LogWarning("Conectare oprită — " & opritDeExit)
                    RidicaStare("Oprit: " & opritDeExit)
                    Return WithReturnVariables(Failed(opritDeExit), job)
                End If

                _logger.LogSuccess("Conectare reușită!")
                RidicaStare("Conectat. În așteptare...")
                JobHistoryManager.FinishJob("Succes")
                Return WithReturnVariables(New JobResult With {.Success = True, .Message = "Conectare reușită."}, job)

            Catch ex As OperationCanceledException
                _logger.LogWarning("Conectare anulată.")
                RidicaStare("Operație anulată.")
                ' Anulat NU e eroare: închidem intrarea cu statusul corect ÎNAINTE de Failed
                ' (care ar fi scris «Eroare»; pe o intrare deja închisă nu mai are efect).
                JobHistoryManager.FinishJob("Anulat")
                Return WithReturnVariables(Failed("Conectare anulată."), job)

            Catch ex As Exception
                _logger.LogException(ex, "Eroare conectare")
                RidicaStare("Eroare!")
                ' The type and the full stack, for the file journal and the verbose console
                ' (slice 0071: Debug, so the operator sees the sentence above once, not three times).
                _logger.LogDebug("[DIAG][STACK] " & ex.ToString())
                ' The browser is left to the caller: ForexeController closes it (slice 0034-03).
                Return WithReturnVariables(Failed(ex.Message), job)
            End Try
        End Function

        ' Slice ORG0-02: copies the variables the job asked for (JobRequest.ReturnVariables) into the result. A variable the
        ' run never set comes back empty. Reached only from RunAsync, which already wraps and logs.
        Private Function WithReturnVariables(k_result As JobResult, k_job As JobRequest) As JobResult
            If _executor Is Nothing OrElse k_job.ReturnVariables Is Nothing Then Return k_result
            For Each k_name As String In k_job.ReturnVariables
                k_result.Data(k_name) = _executor.GetVariable(k_name)
            Next
            Return k_result
        End Function

        ''' <summary>
        ''' Rulează un workflow pe sesiunea EXISTENTĂ (fără relansare de browser).
        ''' Injectează job.Parameters (JSON -> SetVariable, plate -> ApplyVariables,
        ''' ca în KBOT_IPC.WorkFlow), execută .wfl-ul și întoarce variabilele
        ''' executorului în JobResult (Data plat + Tables tabelar).
        ''' </summary>
        Public Async Function RunJobAsync(job As JobRequest,
                                          progress As IProgress(Of Integer),
                                          ct As CancellationToken) As Task(Of JobResult) Implements IForexeRunner.RunJobAsync

            If _logger Is Nothing Then
                Throw New InvalidOperationException("Logger neatașat — apelează AttachLogger înainte de RunJobAsync.")
            End If
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then
                Throw New InvalidOperationException("Nicio sesiune activă — rulează Conectare (RunAsync) înainte de RunJobAsync.")
            End If

            ' O intrare de istoric per lucrare, deschisă înaintea primei verificări — vezi RunAsync.
            JobHistoryManager.StartJob(job.WorkflowName, DescrieCererea(job))

            Try
                If String.IsNullOrEmpty(job.WflPath) OrElse Not File.Exists(job.WflPath) Then
                    Return Failed($"Fișierul workflow lipsește: {job.WflPath}")
                End If

                ct.ThrowIfCancellationRequested()

                Dim xml As String = File.ReadAllText(job.WflPath)

                ' THE EXECUTOR'S MEMORY IS CLEARED BEFORE EVERY JOB.
                '
                ' `SetVariable` APPENDS to a per-name list, and `GetAllVariables` wraps a list
                ' holding more than one value into a JArray. A FOREXE session keeps ONE executor
                ' for all its jobs, so without this the values piled up across runs: by the third
                ' press `CodAngajament` went to the server as
                ' `["AAB3TTGSA3T","AAB4SN5DKFN","AAB4SN5DKFN"]` -- the first code belonging to an
                ' angajament downloaded on some other day entirely. The server then rejected
                ' `DataAngajament`, correctly, as "Data invalida (asteptat zz.ll.aaaa)": it was
                ' handed a list where the contract asks for a date (operator, 08.09.2026).
                ' `PopulateResult` reads the same dictionary, which is why another job's table
                ' travelled along too.
                '
                ' KBOT_IPC did exactly this -- `ResetVariables()` after each flow and
                ' `ClearAllVariables()` in its Finally (see `_reference/KBOT_IPC.WorkFlow.vb`) --
                ' and the clearing was lost in the port. It happens BEFORE, not after: a run that
                ' died on an exception or was cancelled never gets to tidy up after itself, and
                ' the next job still has to start on an empty memory.
                '
                ' The place is HERE, ahead of the injection below, and NOT in `ExecuteAsync`: the
                ' job's JSON parameters also go in through `SetVariable`, so clearing from inside
                ' the executor would wipe exactly the ones just put there.
                _executor.ClearAllVariables()
                _executor.StopBeforeCommit = job.StopBeforeSave
                ' Read per job, so a change in «Setări» reaches the next job without a reconnect.
                ApplyPacing()

                ' Injectare variabile — separat pe tip (ca în KBOT_IPC.WorkFlow):
                ' JSON -> executor (SetVariable), plate -> substituție în XML (ApplyVariables).
                If job.Parameters IsNot Nothing AndAlso job.Parameters.Count > 0 Then
                    Dim varMeta As Dictionary(Of String, WorkflowVariable) = WorkflowParser.ExtractVariablesDetailed(xml)
                    Dim flatVars As New Dictionary(Of String, String)
                    For Each kvp In job.Parameters
                        Dim meta As WorkflowVariable = Nothing
                        Dim isJson As Boolean = varMeta.TryGetValue(kvp.Key, meta) AndAlso
                                                meta.VarType.Equals("JSON", StringComparison.OrdinalIgnoreCase)
                        If isJson Then
                            _executor.SetVariable(kvp.Key, kvp.Value)
                        Else
                            flatVars(kvp.Key) = kvp.Value
                        End If
                    Next
                    If flatVars.Count > 0 Then xml = WorkflowParser.ApplyVariables(xml, flatVars)
                End If

                WorkflowParser.Logger = _logger
                Dim workflow As Workflow = WorkflowParser.Parse(xml, job.WflPath)
                _executor.SetWorkflowPath(job.WflPath)

                _logger.LogInfo($"Rulez workflow-ul '{job.WorkflowName}' pe sesiunea existentă...")
                ' Linia de stare arată FIȘIERUL, ca «Execut: ...» din KBOT_IPC; numele de workflow
                ' rămâne în jurnal, unde se poate citi pe îndelete.
                RidicaStare($"Execut: {Path.GetFileName(job.WflPath)}...")
                ' The in-page watcher (slice 0073) sleeps while the robot drives: its clicks
                ' would arm operations, and its floating menu would sit over click targets.
                ' VB cannot Await inside Finally, so the run's exception is caught, the
                ' watcher is woken, and only then is it rethrown to the handlers below.
                ' And the docked window is shut to the operator until the job is over: a
                ' click of theirs in the middle of the robot's clicks would derail it.
                ' The veil over the page names the job (operator, 21.09.2026).
                Dim numeLucrare As String = If(String.IsNullOrWhiteSpace(workflow.Name), job.WorkflowName, workflow.Name)
                Await _executor.SetWatchSuspendedAsync(True, "K-BOT lucrează în FOREXE: " & numeLucrare)
                _executor.LockDockedInput(True)
                Dim runEx As Exception = Nothing
                Try
                    Await Task.Run(Function() _executor.ExecuteAsync(workflow))
                Catch ex As Exception
                    runEx = ex
                End Try
                _executor.LockDockedInput(False)
                Await _executor.SetWatchSuspendedAsync(False)
                If runEx IsNot Nothing Then
                    System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(runEx).Throw()
                End If

                ' Slice 0057 -- an <Exit> STOPS here. All four workflows that carry one use
                ' it the same way: the angajament (or the code) was not found, so there is
                ' nothing to bring back. Before this the run reported Success with zero
                ' tables and the shell carried an empty package on to the server, which then
                ' worked on nothing. The Exit's own message is the one the operator reads:
                ' the workflow wrote it for exactly this moment.
                Dim opritDeExit As String = _executor.ExitMessage
                If Not String.IsNullOrWhiteSpace(opritDeExit) Then
                    _logger.LogWarning($"'{job.WorkflowName}': flux oprit — {opritDeExit}")
                    RidicaStare("Oprit: " & opritDeExit)
                    Dim stopped As JobResult = FailedWithVariables(opritDeExit)
                    stopped.StoppedBeforeSave = _executor.StoppedBeforeCommit
                    Return stopped
                End If

                Dim result As New JobResult With {.Success = True, .Message = $"'{job.WorkflowName}' rulat."}
                ' Perechea lui «Salvare raport final...» din KBOT_IPC. Acolo se scria fișierul de
                ' output; aici se strâng variabilele executorului, iar salvarea locală o face
                ' coordonatorul mai încolo — deci fraza spune ce se întâmplă ACUM, nu ce se scria.
                RidicaStare("Colectare rezultate...")
                PopulateResult(result)
                InregistreazaRezultat(result)
                progress?.Report(100)
                RidicaStare("În așteptare...")
                JobHistoryManager.FinishJob("Succes")
                Return result

            Catch ex As OperationCanceledException
                _logger.LogWarning($"'{job.WorkflowName}' anulat.")
                RidicaStare("Operație anulată.")
                JobHistoryManager.FinishJob("Anulat")
                Return FailedWithVariables($"'{job.WorkflowName}' anulat.")

            Catch ex As Exception
                _logger.LogException(ex, $"Eroare rulare '{job.WorkflowName}'")
                RidicaStare("Eroare!")
                _logger.LogDebug("[DIAG][STACK] " & ex.ToString())
                Return FailedWithVariables(ex.Message)
            End Try
        End Function

        ' ── Slice 0100: several jobs at once, one tab each ──────────────────────

        ''' <summary>
        ''' Runs <paramref name="jobs"/> on the EXISTING session, up to <c>min(maxThreads, 10)</c> at a
        ''' time, each in a tab of its own (same browser, same login). See
        ''' <see cref="IForexeRunner.RunJobsParallelAsync"/> for the contract.
        ''' </summary>
        ''' <remarks>
        ''' <para><b>The queue is FIFO and the threads are the workers.</b> N workers start; each takes
        ''' the next job off the queue, runs it in a FRESH tab, closes the tab, and takes the next. So
        ''' the thread count is the most downloads that run together, not the most jobs allowed.</para>
        ''' <para><b>One job's trouble is that job's own.</b> An exception, an &lt;Exit&gt; or a timeout inside a
        ''' tab becomes that job's failed outcome and the worker goes on to the next job; the other
        ''' workers never notice. A cancel stops the workers from taking new jobs: the ones still
        ''' queued come back as «not started».</para>
        ''' <para><b>Nothing is processed here.</b> The answers only pile up in the returned list (the
        ''' order they finished in); the caller works through them after the whole run.</para>
        ''' <para><b>One history entry for the whole run</b> (<c>JobHistoryManager</c> keeps a single
        ''' «current job», so a history entry per tab would overwrite each other).</para>
        ''' </remarks>
        Public Async Function RunJobsParallelAsync(jobs As IReadOnlyList(Of JobRequest),
                                                   maxThreads As Integer,
                                                   jobFinished As Action(Of ParallelJobOutcome),
                                                   hooks As ParallelRunHooks,
                                                   ct As CancellationToken) As Task(Of List(Of ParallelJobOutcome)) _
            Implements IForexeRunner.RunJobsParallelAsync
            ArgumentNullException.ThrowIfNull(jobs)
            If _logger Is Nothing Then
                Throw New InvalidOperationException("Logger neatașat — apelează AttachLogger înainte de RunJobsParallelAsync.")
            End If
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then
                Throw New InvalidOperationException("Nicio sesiune activă — rulează Conectare (RunAsync) înainte de RunJobsParallelAsync.")
            End If

            Dim outcomes As New List(Of ParallelJobOutcome)()
            If jobs.Count = 0 Then Return outcomes

            ' Never more tabs than the settings allow, never more than there are jobs.
            Dim threads As Integer = Math.Min(Math.Min(Math.Max(1, maxThreads), AppSettings.DownloadThreadsMax), jobs.Count)
            Dim fifo As New ConcurrentQueue(Of JobRequest)(jobs)
            Dim run As New ParallelRun()
            ' The session this run started on: a reconnect meanwhile must not change it under the workers.
            Dim primary As WorkflowExecutor = _executor

            JobHistoryManager.StartJob("DescarcareMultipla",
                                       $"{jobs.Count} lucrări, cel mult {threads} taburi FOREXE deodată")
            Dim runEx As Exception = Nothing
            Try
                _logger.LogInfo($"Descărcare multiplă: {jobs.Count} lucrări, {threads} taburi FOREXE deodată.")
                RidicaStare($"Descărcare multiplă: 0/{jobs.Count}...")
                ' The docked window is shut to the operator while the robot drives, as in RunJobAsync.
                Await primary.SetWatchSuspendedAsync(True, "K-BOT lucrează în FOREXE: descărcare multiplă")
                primary.LockDockedInput(True)

                Dim workers As New List(Of Task)()
                For n As Integer = 1 To threads
                    Dim workerNo As Integer = n
                    workers.Add(Task.Run(Function() WorkerLoopAsync(primary, workerNo, fifo, run, outcomes, jobs.Count, jobFinished, hooks, ct)))
                Next
                Await Task.WhenAll(workers)
            Catch ex As Exception
                runEx = ex
            End Try

            ' Jobs a cancel kept from starting are still reported, so the caller can tell «not run» from «forgotten».
            Dim left As JobRequest = Nothing
            While fifo.TryDequeue(left)
                SyncLock outcomes
                    outcomes.Add(New ParallelJobOutcome With {
                        .Job = left, .Worker = 0, .StartedAt = Date.Now, .FinishedAt = Date.Now,
                        .Result = New JobResult With {.Success = False, .Message = "Nu a pornit: descărcarea multiplă a fost oprită."}})
                End SyncLock
            End While

            ' ONE tab left, whatever happened above: the tab of the LAST job that finished without an
            ' error (a failed job's tab was closed when it ended, so the one before it is still the
            ' kept one -- operator, 01.10.2026). When no job succeeded the main tab stays.
            Try
                If run.Keeper IsNot Nothing Then
                    Await primary.AdoptTabAsync(run.Keeper)
                    _logger.LogInfo("Descărcare multiplă: a rămas deschis un singur tab FOREXE — cel al ultimei descărcări reușite.")
                Else
                    Dim closed As Integer = Await primary.CloseOtherTabsAsync()
                    If closed > 0 Then _logger.LogInfo($"Descărcare multiplă: {closed} taburi FOREXE în plus au fost închise; a rămas tabul principal.")
                End If
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeRunner.RunJobsParallelAsync", ex)
                _logger.LogWarning($"Taburile în plus nu s-au putut închide: {ex.Message}")
            End Try
            Try
                primary.LockDockedInput(False)
                Await primary.SetWatchSuspendedAsync(False)
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeRunner.RunJobsParallelAsync", ex)
                _logger.LogWarning($"Pagina FOREXE nu a putut fi redeschisă operatorului: {ex.Message}")
            End Try

            Dim reusite As Integer = outcomes.Where(Function(o) o.Result IsNot Nothing AndAlso o.Result.Success).Count()
            If runEx IsNot Nothing Then
                GlobalErrorLog.Write("ForexeRunner.RunJobsParallelAsync", runEx)
                RidicaStare("Eroare!")
                JobHistoryManager.FailJob(runEx.Message)
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(runEx).Throw()
            End If
            RidicaStare("În așteptare...")
            _logger.LogInfo($"Descărcare multiplă încheiată: {reusite} reușite din {outcomes.Count}.")
            JobHistoryManager.FinishJob(If(ct.IsCancellationRequested, "Anulat", "Succes"))
            Return outcomes
        End Function

        ''' <summary>The tab a multi-thread run keeps open: the last job that finished without an error (slice 0100).</summary>
        Private NotInheritable Class ParallelRun
            Public Keeper As WorkflowExecutor
        End Class

        ' Slice 0100-03: the three calls below sit on the edge to whoever shows the run. A callback
        ' that throws must never stop a download, so each logs and swallows.
        Private Shared Sub NotifyJobStarted(hooks As ParallelRunHooks, job As JobRequest, workerNo As Integer)
            Try
                hooks?.JobStarted?.Invoke(job, workerNo)
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeRunner.NotifyJobStarted", ex)
            End Try
        End Sub

        ' Called from the worker's thread, once per main-flow step.
        Private Shared Sub NotifyJobProgress(hooks As ParallelRunHooks, job As JobRequest, k_step As Integer, k_steps As Integer)
            Try
                hooks?.JobProgress?.Invoke(job, k_step, k_steps)
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeRunner.NotifyJobProgress", ex)
            End Try
        End Sub

        ' Runs on the thread that asked for the stop (the UI's), so the close is handed to the pool.
        Private Shared Sub CloseTabOfStoppedJob(k_tab As WorkflowExecutor)
            Try
                Task.Run(Function() k_tab.CloseAsync())
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeRunner.CloseTabOfStoppedJob", ex)
            End Try
        End Sub

        ''' <summary>One worker thread: takes jobs off the FIFO queue until it is empty (or the run is cancelled).</summary>
        Private Async Function WorkerLoopAsync(primary As WorkflowExecutor, workerNo As Integer,
                                               fifo As ConcurrentQueue(Of JobRequest), run As ParallelRun,
                                               outcomes As List(Of ParallelJobOutcome), total As Integer,
                                               jobFinished As Action(Of ParallelJobOutcome),
                                               hooks As ParallelRunHooks,
                                               ct As CancellationToken) As Task
            Try
                Do
                    Dim job As JobRequest = Nothing
                    If ct.IsCancellationRequested OrElse Not fifo.TryDequeue(job) Then Exit Do

                    Dim outcome As ParallelJobOutcome
                    If hooks IsNot Nothing AndAlso hooks.IsStopped(job) Then
                        ' The operator took it out while it waited: no tab is opened for it.
                        outcome = New ParallelJobOutcome With {
                            .Job = job, .Worker = 0, .StartedAt = Date.Now, .FinishedAt = Date.Now, .StoppedByOperator = True,
                            .Result = New JobResult With {.Success = False, .Message = "Stopped by the operator before it started."}}
                    Else
                        outcome = Await RunJobOnOwnTabAsync(primary, workerNo, job, run, hooks, ct)
                    End If

                    Dim done As Integer
                    SyncLock outcomes
                        outcomes.Add(outcome)
                        done = outcomes.Count
                    End SyncLock
                    RidicaStare($"Descărcare multiplă: {done}/{total}...")
                    Try
                        jobFinished?.Invoke(outcome)
                    Catch ex As Exception
                        ' Event boundary: a callback that throws must not stop the worker.
                        GlobalErrorLog.Write("ForexeRunner.WorkerLoopAsync", ex)
                    End Try
                Loop
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeRunner.WorkerLoopAsync", ex)
                Throw
            End Try
        End Function

        ''' <summary>
        ''' One job in a fresh tab. NEVER throws: whatever goes wrong becomes the outcome's failed
        ''' result, and the tab is closed either way. No call here touches <c>JobHistoryManager</c>
        ''' (one entry for the whole run is kept by the caller).
        ''' </summary>
        Private Async Function RunJobOnOwnTabAsync(primary As WorkflowExecutor, workerNo As Integer,
                                                   job As JobRequest, run As ParallelRun,
                                                   hooks As ParallelRunHooks,
                                                   ct As CancellationToken) As Task(Of ParallelJobOutcome)
            Dim outcome As New ParallelJobOutcome With {.Job = job, .Worker = workerNo, .StartedAt = Date.Now}
            Dim cod As String = String.Empty
            If job.Parameters IsNot Nothing Then job.Parameters.TryGetValue(WorkflowCatalog.VarCodAngajament, cod)
            ' Every line this job writes (and its executor's) starts with the code, so the interleaved
            ' lines of the tabs can be told apart in the console and the file.
            RichTextBoxLogger.ScopeTag = If(String.IsNullOrEmpty(cod), job.WorkflowName, cod)

            Dim worker As WorkflowExecutor = Nothing
            Dim result As JobResult
            ' Slice 0100-03: the operator's «stop this one» for THIS job (never fires without hooks).
            Dim k_stopToken As CancellationToken = If(hooks IsNot Nothing, hooks.StopTokenOf(job), CancellationToken.None)
            Dim k_linked As CancellationTokenSource = Nothing
            Dim k_registration As CancellationTokenRegistration = Nothing
            Try
                If String.IsNullOrEmpty(job.WflPath) OrElse Not File.Exists(job.WflPath) Then
                    result = New JobResult With {.Success = False, .Message = $"Fișierul workflow lipsește: {job.WflPath}"}
                Else
                    ct.ThrowIfCancellationRequested()
                    _logger.LogInfo($"Tab {workerNo}: pornesc '{job.WorkflowName}'.")
                    NotifyJobStarted(hooks, job, workerNo)
                    k_linked = CancellationTokenSource.CreateLinkedTokenSource(ct, k_stopToken)
                    Dim k_progress As Action(Of Integer, Integer) = Nothing
                    If hooks IsNot Nothing AndAlso hooks.JobProgress IsNot Nothing Then
                        k_progress = Sub(k_step As Integer, k_steps As Integer) NotifyJobProgress(hooks, job, k_step, k_steps)
                    End If
                    worker = Await primary.OpenWorkerAsync(k_linked.Token, k_progress)
                    ' Closing the tab is what cuts a step that waits on the page short; the token is only
                    ' looked at between steps. Fires at once when the stop came while the tab was opening.
                    Dim k_tab As WorkflowExecutor = worker
                    k_registration = k_stopToken.Register(Sub() CloseTabOfStoppedJob(k_tab))
                    worker.ManualPinMode = True
                    worker.TimeoutMultiplier = AppSettings.Current.ForexeTimeoutMultiplier
                    worker.ValidateReadsTwice = AppSettings.Current.ForexeValidateTwiceInEffect
                    worker.StopBeforeCommit = job.StopBeforeSave

                    Dim workflow As Workflow = ParseJobWorkflow(worker, job)
                    Await Task.Run(Function() worker.ExecuteAsync(workflow))

                    Dim opritDeExit As String = worker.ExitMessage
                    If Not String.IsNullOrWhiteSpace(opritDeExit) Then
                        _logger.LogWarning($"'{job.WorkflowName}': flux oprit — {opritDeExit}")
                        result = New JobResult With {.Success = False, .Message = opritDeExit,
                                                     .StoppedBeforeSave = worker.StoppedBeforeCommit}
                    Else
                        result = New JobResult With {.Success = True, .Message = $"'{job.WorkflowName}' rulat."}
                    End If
                    PopulateResult(worker, result)
                End If
            Catch ex As Exception When k_stopToken.IsCancellationRequested
                ' The operator stopped this download: the closed tab's own error is not news.
                _logger.LogDebug("[STOP] " & ex.Message)
                result = New JobResult With {.Success = False, .Message = "Oprit de operator."}
            Catch ex As OperationCanceledException
                _logger.LogWarning($"'{job.WorkflowName}' anulat.")
                result = New JobResult With {.Success = False, .Message = $"'{job.WorkflowName}' anulat."}
                CollectQuietly(worker, result)
            Catch ex As Exception
                ' A timeout or any other failure of THIS tab: it is this job's answer, nothing more.
                _logger.LogException(ex, $"Eroare rulare '{job.WorkflowName}'")
                _logger.LogDebug("[DIAG][STACK] " & ex.ToString())
                result = New JobResult With {.Success = False, .Message = ex.Message}
                CollectQuietly(worker, result)
            End Try
            k_registration.Dispose()
            k_linked?.Dispose()

            ' A stop that came in time is the operator's decision about this angajament, whatever the
            ' robot had reached: nothing of it is kept, and its tab closes now (never the kept tab).
            If k_stopToken.IsCancellationRequested Then
                If result Is Nothing OrElse result.Success Then
                    result = New JobResult With {.Success = False, .Message = "Oprit de operator."}
                End If
                outcome.StoppedByOperator = True
                _logger.LogInfo($"«{cod}»: descărcarea a fost oprită de operator.")
            End If

            ' The tab of a job that ended WITHOUT an error is kept until a later such job replaces it, so
            ' when the run is over the last good tab is still open (never more than N + 1 tabs at once).
            ' A failed job's tab closes now.
            If worker IsNot Nothing Then
                Dim toClose As WorkflowExecutor = worker
                If result.Success Then
                    SyncLock run
                        toClose = run.Keeper
                        run.Keeper = worker
                    End SyncLock
                End If
                If toClose IsNot Nothing Then
                    Try
                        Await toClose.CloseAsync()
                    Catch ex As Exception
                        GlobalErrorLog.Write("ForexeRunner.RunJobOnOwnTabAsync", ex)
                    End Try
                End If
            End If
            outcome.Result = result
            outcome.FinishedAt = Date.Now
            Return outcome
        End Function

        ''' <summary>A failed run's variables, when they can be read; never hides the failure.</summary>
        Private Sub CollectQuietly(worker As WorkflowExecutor, result As JobResult)
            If worker Is Nothing Then Return
            Try
                PopulateResult(worker, result)
            Catch ex As Exception
                _logger?.LogWarning("Variabilele fluxului oprit nu au putut fi colectate: " & ex.Message)
            End Try
        End Sub

        ''' <summary>
        ''' The workflow of <paramref name="job"/> for <paramref name="executor"/>: JSON parameters go
        ''' into the executor's variables, the plain ones are written into the XML -- the same split
        ''' <c>RunJobAsync</c> makes (KBOT_IPC.WorkFlow), for a worker tab's own executor.
        ''' </summary>
        Private Function ParseJobWorkflow(executor As WorkflowExecutor, job As JobRequest) As Workflow
            Dim xml As String = File.ReadAllText(job.WflPath)
            If job.Parameters IsNot Nothing AndAlso job.Parameters.Count > 0 Then
                Dim varMeta As Dictionary(Of String, WorkflowVariable) = WorkflowParser.ExtractVariablesDetailed(xml)
                Dim flatVars As New Dictionary(Of String, String)
                For Each kvp In job.Parameters
                    Dim meta As WorkflowVariable = Nothing
                    Dim isJson As Boolean = varMeta.TryGetValue(kvp.Key, meta) AndAlso
                                            meta.VarType.Equals("JSON", StringComparison.OrdinalIgnoreCase)
                    If isJson Then
                        executor.SetVariable(kvp.Key, kvp.Value)
                    Else
                        flatVars(kvp.Key) = kvp.Value
                    End If
                Next
                If flatVars.Count > 0 Then xml = WorkflowParser.ApplyVariables(xml, flatVars)
            End If
            WorkflowParser.Logger = _logger
            Dim workflow As Workflow = WorkflowParser.Parse(xml, job.WflPath)
            executor.SetWorkflowPath(job.WflPath)
            Return workflow
        End Function

        ''' <summary>
        ''' Slice 0081-04: a failed run that STILL carries what the executor collected before it
        ''' stopped (<see cref="JobResult.Data"/> / <see cref="JobResult.Tables"/>). A sending
        ''' workflow that stops halfway has already changed forexecab: the angajament code it read
        ''' and the captures it took are what lets the send resume without creating a second
        ''' angajament. Every existing caller checks <c>Success</c> first, so the extra data changes
        ''' nothing for them. Collecting must never hide the failure: if it throws, it is logged and
        ''' the plain failed result goes back.
        ''' </summary>
        Private Function FailedWithVariables(message As String) As JobResult
            Dim result As JobResult = Failed(message)
            Try
                PopulateResult(result)
            Catch ex As Exception
                _logger?.LogWarning("Variabilele fluxului oprit nu au putut fi colectate: " & ex.Message)
            End Try
            Return result
        End Function


        ''' <summary>
        ''' Downloads the SNM bank statements on the EXISTING session -- slice 0057.
        ''' </summary>
        ''' <remarks>
        ''' There is no .wfl behind this one and there never was: FOREXE's message inbox is a
        ''' plain JSON endpoint, and the old system called this path SNM_INTERNAL for the same
        ''' reason. It still goes through the runner rather than straight from the coordinator,
        ''' because the runner is the only thing that owns a live page — and because the job
        ''' history must carry this download like every other.
        '''
        ''' Throws instead of returning a failed JobResult: this is not a workflow run, so
        ''' there is no JobResult to hand back, and the coordinator above turns the exception
        ''' into the operator's message.
        ''' </remarks>
        Public Async Function DescarcaExtraseAsync(folderDescarcare As String,
                                                   dataDeLa As Date?,
                                                   progres As Action(Of Integer, Integer, String),
                                                   ct As CancellationToken) As Task(Of List(Of ExtrasDescarcat)) Implements IForexeRunner.DescarcaExtraseAsync
            If _logger Is Nothing Then
                Throw New InvalidOperationException("Logger neatașat — apelează AttachLogger înainte de DescarcaExtraseAsync.")
            End If
            If _executor Is Nothing OrElse Not _executor.IsBrowserOpen Then
                Throw New InvalidOperationException("Nicio sesiune activă — rulează Conectare (RunAsync) înainte de DescarcaExtraseAsync.")
            End If

            Dim descriere As String = If(dataDeLa.HasValue,
                                         $"Extrase SNM de la {dataDeLa.Value:dd.MM.yyyy}",
                                         "Extrase SNM (toată cutia)")
            JobHistoryManager.StartJob("ExtraseSNM", descriere)

            Try
                ct.ThrowIfCancellationRequested()
                RidicaStare("Descarc extrasele de cont...")

                Dim extrase As List(Of ExtrasDescarcat) =
                    Await ForexeSNM.DescarcaExtraseAsync(_executor.CurrentPage, _logger,
                                                         folderDescarcare, dataDeLa, progres, ct).ConfigureAwait(False)

                RidicaStare("În așteptare...")
                JobHistoryManager.FinishJob("Succes")
                Return extrase

            Catch ex As OperationCanceledException
                _logger.LogWarning("Descărcarea extraselor a fost anulată.")
                RidicaStare("Operație anulată.")
                JobHistoryManager.FinishJob("Anulat")
                Throw

            Catch ex As Exception
                _logger.LogException(ex, "Eroare descărcare extrase SNM")
                RidicaStare("Eroare!")
                JobHistoryManager.FailJob(ex.Message)
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Copiază variabilele executorului în JobResult: toate ca Data plat, iar
        ''' cele care conțin un JSON array de obiecte și în Tables (rând = coloană->valoare).
        ''' </summary>
        Private Sub PopulateResult(result As JobResult)
            PopulateResult(_executor, result)
        End Sub

        ''' <summary>The same, for a given executor (a worker tab's own, slice 0100).</summary>
        Private Shared Sub PopulateResult(executor As WorkflowExecutor, result As JobResult)
            Dim vars As Dictionary(Of String, String) = executor.GetAllVariables()
            For Each kvp In vars
                result.Data(kvp.Key) = kvp.Value
                Dim table As TabelRezultat = TryParseTable(kvp.Value)
                If table IsNot Nothing Then result.Tables(kvp.Key) = table
            Next
        End Sub

        ''' <summary>
        ''' Parsează un JSON array de obiecte în listă de rânduri. Întoarce Nothing
        ''' dacă valoarea nu e un array de obiecte (clasificare, nu eroare — la fel ca
        ''' detecția JSON din WorkflowExecutor.GetAllVariables).
        ''' Public: this is the single raw-JSON -> Tables() parsing seam; the harness
        ''' test ListaAngajamenteEnrichmentTest exercises it directly.
        ''' </summary>
        ''' <remarks>
        ''' STRUCTURA SE PĂSTREAZĂ (decizia D-N, 26.08.2026). Până atunci fiecare celulă
        ''' trecea prin <c>prop.Value.ToString()</c>. Pentru un scalar e fără pierdere;
        ''' pentru o celulă imbricată — <c>ListaReceptii.Detaliu</c>,
        ''' <c>TabelIndicatori.BugetIndicator</c> — dădea textul JSON, adică o listă
        ''' deghizată în text, pe care serverul trebuia apoi să o parseze a doua oară.
        ''' Executorul păstrează deja structura (<c>BuildCollectedRow</c> face
        ''' <c>JToken.Parse</c>); aici se pierdea, și aici s-a oprit.
        ''' </remarks>
        Public Shared Function TryParseTable(value As String) As TabelRezultat
            If String.IsNullOrWhiteSpace(value) Then Return Nothing
            Dim trimmed As String = value.Trim()
            If Not trimmed.StartsWith("["c) Then Return Nothing

            Dim token As JToken
            Try
                token = JToken.Parse(trimmed)
            Catch
                Return Nothing   ' nu e JSON valid -> nu e tabel
            End Try

            Dim arr As JArray = TryCast(token, JArray)
            If arr Is Nothing OrElse arr.Count = 0 Then Return Nothing

            Dim rows As New TabelRezultat()
            For Each item In arr
                Dim obj As JObject = TryCast(item, JObject)
                If obj Is Nothing Then Return Nothing   ' array de valori, nu de obiecte
                Dim row As New RandTabel()
                For Each prop In obj.Properties()
                    row.Pune(prop.Name, DinJToken(prop.Value))
                Next
                rows.Adauga(row)
            Next
            Return rows
        End Function

        ''' <summary>
        ''' Un <c>JToken</c> al lui Newtonsoft ▸ o <see cref="CelulaTabel"/>, recursiv.
        ''' Singurul loc din soluție în care cele două reprezentări se ating: executorul
        ''' lucrează cu Newtonsoft, restul lanțului cu <c>CelulaTabel</c> și
        ''' <c>System.Text.Json</c>, iar <c>KBot.Domain</c> nu referă Newtonsoft.
        ''' </summary>
        ''' <remarks>
        ''' Numerele și valorile logice devin TEXT, fiindcă exact asta produce scraperul
        ''' (celulele vin din HTML) și exact asta parsează fiecare consumator
        ''' (<c>parse_amount</c> și frații lui). O celulă numerică inventată aici ar da
        ''' aceleiași coloane două forme — chiar lucrul de care scăpăm.
        ''' </remarks>
        Friend Shared Function DinJToken(token As JToken) As CelulaTabel
            If token Is Nothing Then Return CelulaTabel.Gol

            Select Case token.Type
                Case JTokenType.Array
                    Dim elemente As New List(Of CelulaTabel)()
                    For Each element As JToken In CType(token, JArray)
                        elemente.Add(DinJToken(element))
                    Next
                    Return CelulaTabel.DinLista(elemente)

                Case JTokenType.Object
                    Dim membri As New List(Of KeyValuePair(Of String, CelulaTabel))()
                    For Each prop In CType(token, JObject).Properties()
                        membri.Add(New KeyValuePair(Of String, CelulaTabel)(
                            prop.Name, DinJToken(prop.Value)))
                    Next
                    Return CelulaTabel.DinObiect(membri)

                Case JTokenType.Null, JTokenType.Undefined
                    Return CelulaTabel.Gol

                Case Else
                    Return CelulaTabel.DinText(If(token.ToString(), String.Empty))
            End Select
        End Function

        ''' <summary>
        ''' Slice 0091: the operator's settings for slow connections (Setări → FOREXE) -- the
        ''' multiplier for the WFL waits and the double read of tables (only in effect when the
        ''' last speed test found a slow connection). Said on the console when not the defaults.
        ''' </summary>
        Private Sub ApplyPacing()
            Dim s As AppSettings = AppSettings.Current
            _executor.TimeoutMultiplier = s.ForexeTimeoutMultiplier
            _executor.ValidateReadsTwice = s.ForexeValidateTwiceInEffect
            If s.ForexeTimeoutMultiplier <> 1.0 Then
                _logger.LogInfo($"Timpii de așteptare din WFL × {s.ForexeTimeoutMultiplier.ToString("0.#", Globalization.CultureInfo.GetCultureInfo("ro-RO"))} (Setări → FOREXE).")
            End If
            If s.ForexeValidateTwiceInEffect Then
                _logger.LogInfo("Tabelele se citesc de două ori și se compară (Setări → FOREXE, conexiune lentă).")
            End If
        End Sub

        ''' <summary>
        ''' Trasarea pas cu pas a motorului («[MAIN] Pasul 7/23: Click [#btn]») — DOAR în jurnal.
        ''' Până în felia 0040 urca și în linia de stare, care astfel clipea de zeci de ori pe
        ''' secundă cu selectoare; în KBOT_IPC <c>OnStatusUpdate</c> nu era legat de
        ''' <c>lblStatus</c> deloc. Vezi <see cref="StatusUpdated"/>.
        ''' </summary>
        Private Sub OnExecutorStatus(status As String)
            _logger.LogInfo(status)
        End Sub

        ''' <summary>
        ''' Mesajele <c>OnLogMessage</c> ale executorului — pașii <c>Log</c> din workflow și
        ''' rândurile de progres ale scrapingului. ASTA e sursa lui <c>lblStatus</c> din
        ''' <c>KBOT_IPC</c> (<c>WireLogMessage</c>). Nu le mai scriem în jurnal: acțiunea
        ''' <c>Log</c> a scris deja acolo, pe nivelul ei (vezi <c>ExecuteLog</c>), iar un al doilea
        ''' rând ar dubla fiecare mesaj al workflow-ului.
        ''' </summary>
        Private Sub OnExecutorLogMessage(message As String)
            RidicaStare(message)
        End Sub

        ''' <summary>Frază de fază: intră ȘI în jurnal, ȘI în linia de stare.</summary>
        Private Sub Anunta(mesaj As String)
            _logger.LogInfo(mesaj)
            RidicaStare(mesaj)
        End Sub

        ' Un abonat care aruncă nu are voie să oprească robotul.
        Private Sub RidicaStare(mesaj As String)
            Try
                RaiseEvent StatusUpdated(Me, mesaj)
            Catch ex As Exception
                _logger.LogWarning($"Un abonat la StatusUpdated a aruncat: {ex.Message}")
            End Try
        End Sub

        Private Sub OnExecutorBrowserClosed(message As String)
            _logger.LogWarning($"Browser închis: {message}")
        End Sub

        ''' <summary>
        ''' Eșecul, într-un singur loc — inclusiv închiderea intrării din istoric. Așa nicio cale
        ''' de ieșire nu poate lăsa în urmă o lucrare veșnic «În execuție...»: toate trec pe aici.
        ''' <c>FailJob</c> nu face nimic dacă nu există lucrare deschisă.
        ''' </summary>
        Private Shared Function Failed(message As String) As JobResult
            JobHistoryManager.FailJob(message)
            Return New JobResult With {.Success = False, .Message = message}
        End Function

        ''' <summary>
        ''' Ce s-a cerut robotului, pentru coloana «intrare» a istoricului: numele workflow-ului,
        ''' fișierul .wfl și parametrii injectați. Valorile lungi se scurtează — un JSON de câteva
        ''' sute de kilobiți nu e o descriere, e o arhivă (aceea stă în WorkflowResultStore).
        ''' </summary>
        ''' <summary>
        ''' Slice ORG0-01: puts the job's plain parameters into the .wfl text ({{NAME}}). The value is made safe for the two
        ''' places it passes through: XML (an attribute) and the regex replacement of <c>ApplyVariables</c> («$» is special there).
        ''' Secrets are NOT here (see <see cref="JobRequest.Secrets"/>).
        ''' </summary>
        Private Shared Function ApplyPlainParameters(xml As String, job As JobRequest) As String
            If job.Parameters Is Nothing OrElse job.Parameters.Count = 0 Then Return xml
            Dim k_safe As New Dictionary(Of String, String)
            For Each k_pair In job.Parameters
                k_safe(k_pair.Key) = Net.WebUtility.HtmlEncode(If(k_pair.Value, String.Empty)).Replace("$", "$$")
            Next
            Return WorkflowParser.ApplyVariables(xml, k_safe)
        End Function

        Private Shared Function DescrieCererea(job As JobRequest) As String
            Dim sb As New Text.StringBuilder()
            sb.AppendLine($"Workflow: {job.WorkflowName}")
            sb.AppendLine($"Fișier:   {job.WflPath}")
            If job.Parameters IsNot Nothing AndAlso job.Parameters.Count > 0 Then
                sb.AppendLine("Parametri:")
                For Each kvp In job.Parameters
                    sb.AppendLine($"  {kvp.Key} = {Scurteaza(kvp.Value, 500)}")
                Next
            End If
            Return sb.ToString()
        End Function

        ''' <summary>Taie un text la o lungime maximă și SPUNE că l-a tăiat.</summary>
        Private Shared Function Scurteaza(text As String, maxim As Integer) As String
            If String.IsNullOrEmpty(text) OrElse text.Length <= maxim Then Return If(text, String.Empty)
            Return text.Substring(0, maxim) & $"… (+{text.Length - maxim} caractere)"
        End Function

        ''' <summary>
        ''' Rezultatele lucrării, în forma în care le arată istoricul: scalarii ca valoare
        ''' (scurtată), iar tabelele ca dimensiune + capul de tabel. Conținutul integral nu se
        ''' dublează aici — el e deja salvat de <c>WorkflowResultStore</c>, pe disc.
        ''' </summary>
        Private Shared Sub InregistreazaRezultat(result As JobResult)
            Dim rezumat As New Dictionary(Of String, String)
            For Each kvp In result.Data
                Dim tabel As TabelRezultat = Nothing
                If result.Tables.TryGetValue(kvp.Key, tabel) Then
                    Dim coloane As String = If(tabel.Count > 0, String.Join(", ", tabel(0).Keys), "—")
                    ' Coloanele IMBRICATE se numesc pe litere. Istoricul lucrărilor e primul
                    ' loc în care cineva se uită după o descărcare, iar «Detaliu e o listă»
                    ' e chiar lucrul care se pierdea tăcut înainte de decizia D-N.
                    Dim imbricate As IReadOnlyList(Of String) = tabel.ColoaneImbricate()
                    rezumat(kvp.Key) = $"{tabel.Count} rânduri × {If(tabel.Count > 0, tabel(0).Count, 0)} coloane" &
                                       Environment.NewLine & "Coloane: " & coloane &
                                       If(imbricate.Count = 0, String.Empty,
                                          Environment.NewLine & "Imbricate: " & String.Join(", ", imbricate))
                Else
                    rezumat(kvp.Key) = Scurteaza(kvp.Value, 2000)
                End If
            Next
            JobHistoryManager.SaveOutputVariables(rezumat)
        End Sub

        ''' <summary>
        ''' Slice 0097 -- the operator's disconnect (the unit switch): the same teardown a new
        ''' connection does first, then the hosts are told the browser is gone.
        ''' </summary>
        Public Async Function DisconnectAsync() As Task Implements Global.IForexeDisconnect.DisconnectAsync
            Try
                If _executor Is Nothing Then Return
                Await DisposeExecutorAsync()
                _logger?.LogOperator("Sesiunea FOREXE a fost închisă.")
                RaiseEvent BrowserVisibilityChanged(Me, EventArgs.Empty)
            Catch ex As Exception
                GlobalErrorLog.Write("ForexeRunner.DisconnectAsync", ex)
                Throw
            End Try
        End Function

        Private Async Function DisposeExecutorAsync() As Task
            ' Gardianul trăiește cât sesiunea: se oprește ODATĂ cu executorul, altfel ar
            ' rămâne să scaneze la nesfârșit, câte un fir în plus la fiecare reconectare.
            _guardian?.Stop()
            _guardian = Nothing

            ' Recorderul ține executorul curent: îl desprindem ÎNAINTE de a-l închide.
            DetachRecorder()

            If _executor Is Nothing Then Return
            Try
                RemoveHandler _executor.OnStatusUpdate, AddressOf OnExecutorStatus
                RemoveHandler _executor.OnLogMessage, AddressOf OnExecutorLogMessage
                RemoveHandler _executor.OnBrowserClosed, AddressOf OnExecutorBrowserClosed
                RemoveHandler _executor.OnDockStateChanged, AddressOf OnExecutorDockStateChanged
                RemoveHandler _executor.OnWatchEvent, AddressOf OnExecutorWatchEvent
                Await _executor.CloseAsync()
            Catch
                ' ignorăm erorile de cleanup
            Finally
                _executor = Nothing
            End Try
        End Function

    End Class

End Namespace
