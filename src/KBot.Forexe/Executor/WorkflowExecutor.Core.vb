Imports System.Security.Cryptography.X509Certificates
Imports System.Threading
Imports KBot.Common
Imports Microsoft.Playwright
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports WorkflowModels

Partial Public Class WorkflowExecutor
    Implements IAsyncDisposable

    ' --- EVENIMENTE ---
    Public Event OnStatusUpdate(status As String)
    Public Event OnActionStart(action As IWorkflowAction)
    Public Event OnLogMessage(message As String)
    Public Event OnBrowserClosed(message As String)
    ' -----------------------------------------------

    Private ReadOnly _logger As RichTextBoxLogger
    Private ReadOnly _certificate As X509Certificate2
    Private ReadOnly _headless As Boolean
    Private ReadOnly _stealthMode As Boolean

    Private _cancellationToken As CancellationToken
    'Private Property _pin As String

    Private _playwright As IPlaywright
    Private _browser As IBrowser
    Private _context As IBrowserContext
    Private _page As IPage
    Private _stepByStep As Boolean
    Private _stepOnlyCheckpoints As Boolean
    Private _useSnapAssist As Boolean

    Private _confirmStep As Func(Of String, StepResult)
    Private _workflowPath As String = Nothing

    ' The message of the <Exit> that stopped the last run, or Nothing when the run went
    ' all the way through. Slice 0057: an <Exit> is NOT a normal ending. Every one of the
    ' four workflows that has one uses it for the same thing -- "the thing I was sent to
    ' fetch is not there, I am stopping" -- so a run that ends this way has produced no
    ' tables, and the caller must be able to tell that apart from a run that succeeded and
    ' found nothing. Before this it could not: ExecuteAsync swallowed WorkflowExitException
    ' as a graceful stop, the runner reported Success, and the shell carried an empty
    ' package on to the server.
    Private _exitMessage As String = Nothing

    ''' <summary>
    ''' Slice 0081-07, the dry run: a Click marked <c>commits="true"</c> is NOT clicked; the
    ''' run stops right before it as if an &lt;Exit&gt; had been met. Set per job by the runner.
    ''' </summary>
    Public Property StopBeforeCommit As Boolean

    ''' <summary>True when the last run was stopped by <see cref="StopBeforeCommit"/>. Reset per run.</summary>
    Public ReadOnly Property StoppedBeforeCommit As Boolean
        Get
            Return _stoppedBeforeCommit
        End Get
    End Property
    Private _stoppedBeforeCommit As Boolean


    Private ReadOnly _windowsSecurityAutomation As WindowsSecurityAutomation
    Private ReadOnly _variables As New Dictionary(Of String, List(Of String))
    Private ReadOnly _isDebug As Boolean
    Private ReadOnly _progressCallback As Action(Of Integer, Integer)
    Private ReadOnly _showTechnicalMessage As Boolean = False

    Private _throttleSettings As ThrottleSettings = ThrottleSettings.None

    ' Procesorul Excel al sesiunii (setat de ForexeRunner). Executorul NU mai face HTTP
    ' direct la parseExcel: dă datele lui ApiClient (adresă + token bearer + POST acolo),
    ' printr-un Func care nu leagă FOREXE de KBot.Api. ExcelJob stă în KBot.Common.
    Private _excelProcessor As Func(Of ExcelJob, CancellationToken, Task(Of String))

    ' Clasă internă pentru a ține minte starea fiecărei bucle active
    Public Class LoopContext
        Public Property ActionType As String     ' "While", "ForEach", "Repeat"
        Public Property RuntimeIndex As Integer  ' 1, 2, 3...
        Public Property IndexVariableName As String ' "angIdx", "pageIdx", etc.
    End Class

    ' Asta ține minte ierarhia curentă (Cine e părintele, cine e copilul)
    Private ReadOnly _executionStack As New Stack(Of LoopContext)

    ' Enum extins cu Previous
    Public Enum StepResult
        [Continue]
        Skip
        [Stop]
        Previous
    End Enum

    Private _lastCheckpointIndex As Integer = -1
    Private _currentWorkflow As Workflow
    Private _currentActionIndex As Integer = 0

    Public IsReloaded As Boolean = False

    Public ReadOnly Property CurrentPage As IPage
        Get
            Return _page
        End Get
    End Property

    Public ReadOnly Property CurrentWorkflow As Workflow
        Get
            Return _currentWorkflow
        End Get
    End Property

    Public ReadOnly Property CurrentURL As String
        Get
            If _page IsNot Nothing Then
                Return _page.Url
            Else
                Return String.Empty
            End If
        End Get
    End Property

    Public ReadOnly Property LastCheckpointIndex As Integer
        Get
            Return _lastCheckpointIndex
        End Get
    End Property

    Public ReadOnly Property CanResumeFromCheckpoint As Boolean
        Get
            Return _lastCheckpointIndex >= 0 AndAlso _page IsNot Nothing
        End Get
    End Property

    Public ReadOnly Property IsBrowserOpen As Boolean
        Get
            Return _page IsNot Nothing AndAlso Not _page.IsClosed
        End Get
    End Property

    ''' <summary>
    ''' The message of the &lt;Exit&gt; that stopped the last run, or Nothing if none did.
    ''' Reset at the start of every ExecuteAsync, so it always describes THIS run.
    ''' </summary>
    Public ReadOnly Property ExitMessage As String
        Get
            Return _exitMessage
        End Get
    End Property

    ' --- PIN MANUAL (A3) ---
    ' Când e True, partea de UI Automation (WindowsSecurityAutomation) doar auto-selectează
    ' certificatul, iar PIN-ul îl tastează utilizatorul în dialogul Windows (niciun SendKeys de PIN).
    ' Valoarea se propagă la monitorul de securitate dacă/când acesta este construit.
    ' Notă: în build-ul curent _windowsSecurityAutomation nu este instanțiat și
    ' StartMonitoring() nu este apelat nicăieri (vezi raport A3 §2.4), deci setter-ul este
    ' un seam fără efect activ; rămâne pentru cablarea viitoare a monitorului.
    Private _manualPinMode As Boolean = False
    Public Property ManualPinMode As Boolean
        Get
            Return _manualPinMode
        End Get
        Set(value As Boolean)
            _manualPinMode = value
            _windowsSecurityAutomation?.SetManualPinMode(value)
        End Set
    End Property

#Disable Warning CA1068 ' CancellationToken parameters must come last
    Public Sub New(logger As RichTextBoxLogger,
                   certificate As X509Certificate2,
                   stealthMode As Boolean,
                   Optional stepByStep As Boolean = False,
                   Optional confirmStep As Func(Of String, StepResult) = Nothing,
                   Optional stepOnlyCheckpoints As Boolean = False,
                   Optional progressCallback As Action(Of Integer, Integer) = Nothing,
                   Optional useSnapAssist As Boolean = False,
                   Optional cancellationToken As CancellationToken = Nothing,
                   Optional showTechnicalMessage As Boolean = False)
        Try
#Enable Warning CA1068 ' CancellationToken parameters must come last
            _logger = logger
            _certificate = certificate
            _headless = False
            _stealthMode = stealthMode
            _cancellationToken = cancellationToken
            _stepByStep = stepByStep
            _confirmStep = confirmStep
            _progressCallback = progressCallback
            _stepOnlyCheckpoints = stepOnlyCheckpoints
            _useSnapAssist = useSnapAssist
            _showTechnicalMessage = showTechnicalMessage

#If DEBUG Then
            _isDebug = True
#Else
        _isDebug = False
#End If
        Catch ex As Exception
            _logger.LogError($"[WorkflowExecutor] Eroare la inițializare: {ex.Message}")
        End Try
    End Sub

    Public Sub SetWorkflowPath(path As String)
        _workflowPath = path
    End Sub

    Public Sub SetExcelProcessor(processor As Func(Of ExcelJob, CancellationToken, Task(Of String)))
        _excelProcessor = processor
    End Sub

    ' Slice ORG0-02: see JobRequest.DownloadCheck.
    Private _downloadCheck As Action(Of String)

    Public Sub SetDownloadCheck(check As Action(Of String))
        _downloadCheck = check
    End Sub

    Public Sub SetVariable(name As String, value As String)
        If String.IsNullOrEmpty(name) Then Return

        Dim valueList As List(Of String) = Nothing
        If Not _variables.TryGetValue(name, valueList) Then
            valueList = New List(Of String)()
            _variables(name) = valueList
        End If

        valueList.Add(value)
    End Sub

    Public Function GetVariable(name As String) As String
        Dim list As List(Of String) = Nothing
        If _variables.TryGetValue(name, list) AndAlso list.Count > 0 Then
            Return list.Last()
        End If
        Return ""
    End Function

    Public Sub DumpVariablesToLog()
        Dim vars = GetAllVariables()
        If vars.Count = 0 Then
            _logger.LogInfo("[VARS] Nicio variabilă în memorie.")
            Return
        End If

        _logger.Separator()
        _logger.LogInfo($"[VARS] {vars.Count} variabile în memorie la momentul opririi:")

        For Each kvp In vars.OrderBy(Function(k) k.Key)
            Dim val = kvp.Value
            If String.IsNullOrEmpty(val) Then
                _logger.LogInfo($"  [[{kvp.Key}]] = (gol)")
            ElseIf val.Length > 300 Then
                _logger.LogInfo($"  [[{kvp.Key}]] = {val.Substring(0, 300)}...")
            Else
                _logger.LogInfo($"  [[{kvp.Key}]] = {val}")
            End If
        Next

        _logger.Separator()
    End Sub

    Public Function GetAllVariables() As Dictionary(Of String, String)
        Dim result As New Dictionary(Of String, String)

        For Each kvp In _variables
            Dim key = kvp.Key
            Dim values = kvp.Value

            If values.Count = 1 Then
                ' Cazul simplu: O singură valoare -> String simplu (păstrăm compatibilitatea)
                result(key) = values(0)
            Else
                ' --- MODIFICARE PENTRU VBA / JSON COMPLEX ---
                ' Dacă avem mai multe valori (ex: ScrapeTable rulat de 2 ori),
                ' le combinăm într-un JArray real, nu Array de String-uri.

                Dim mergedArray As New JArray()

                For Each val As String In values
                    Try
                        ' Încercăm să detectăm dacă valoarea este un JSON valid (Array sau Object)
                        If val.Trim().StartsWith("["c) OrElse val.Trim().StartsWith("{"c) Then
                            Dim token As JToken = JToken.Parse(val)
                            mergedArray.Add(token)
                        Else
                            ' Dacă e text simplu, îl adăugăm ca atare
                            mergedArray.Add(val)
                        End If
                    Catch ex As Exception
                        ' Fallback: Dacă parsing-ul eșuează, îl punem ca string
                        mergedArray.Add(val)
                    End Try
                Next

                ' Serializăm rezultatul ca un JSON Array curat
                ' Rezultat: [ [{col:val}, {col:val}], [{col:val}] ]
                result(key) = mergedArray.ToString(Formatting.None)
            End If
        Next

        Return result
    End Function

    Public Sub ResetVariables()
        _variables.Clear()
    End Sub

    Public Sub ClearVariable(name As String)
        _variables.Remove(name)
    End Sub

    Public Sub ClearAllVariables()
        _variables.Clear()
    End Sub

    Private Sub StopAuthMonitoring()
        _windowsSecurityAutomation?.StopMonitoring()
    End Sub

    Public Sub UpdateThrottleSettings(settings As ThrottleSettings)
        _throttleSettings = If(settings, ThrottleSettings.None)
        _logger.LogInfo($"[EXECUTOR] Throttle actualizat: {_throttleSettings.Label}")
    End Sub

    ' ── Worker tabs (slice 0100) ─────────────────────────────────────────

    ' True for an executor made by OpenWorkerAsync: it owns ONE tab of the primary's browser
    ' context and nothing else. Closing it closes that tab only -- never the context, the browser
    ' or Playwright, which belong to the primary and keep the login of the session.
    Private _isWorkerTab As Boolean

    ''' <summary>
    ''' Slice 0100: a new executor with its OWN FOREXE tab in this executor's browser context. The
    ''' context is the same, so the login (cookies, the certificate choice) carries over: a download
    ''' running in the tab needs no second authentication. Variables, loop state and the workflow are
    ''' the worker's own, so several workers run side by side without seeing each other. The caller
    ''' closes it with <see cref="CloseAsync"/>, which closes the tab only.
    ''' </summary>
    ''' <remarks>
    ''' Docking, the in-page watcher and the browser window handle stay with the primary: the worker
    ''' never installs them. A new tab is brought to the front by Chromium, so the primary's tab is
    ''' put back in front here -- the window docked in the shell keeps showing the page it showed.
    ''' </remarks>
    Friend Async Function OpenWorkerAsync(cancellationToken As CancellationToken,
                                          Optional progressCallback As Action(Of Integer, Integer) = Nothing) As Task(Of WorkflowExecutor)
        If _context Is Nothing OrElse _page Is Nothing OrElse _page.IsClosed Then
            Throw New InvalidOperationException("Nu există o sesiune FOREXE deschisă — nu se poate deschide un tab nou.")
        End If
        Dim worker As New WorkflowExecutor(_logger, _certificate, _stealthMode,
                                           progressCallback:=progressCallback,
                                           cancellationToken:=cancellationToken)
        Try
            worker._isWorkerTab = True
            worker._playwright = _playwright
            worker._browser = _browser
            worker._context = _context
            worker._excelProcessor = _excelProcessor
            worker._page = Await _context.NewPageAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("WorkflowExecutor.OpenWorkerAsync", ex)
            Throw
        End Try
        Try
            Await _page.BringToFrontAsync()
        Catch ex As Exception
            ' Cosmetic: the docked window may show the worker's tab for a moment.
            _logger.LogDebug($"[Worker] BringToFront pe tabul principal a eșuat (ignorat): {ex.Message}")
        End Try
        Return worker
    End Function

    ''' <summary>
    ''' Slice 0100: closes every tab of the context except this executor's own, so ONE FOREXE tab is
    ''' left when a multi-thread download ends. A tab that will not close is logged and skipped.
    ''' </summary>
    ''' <returns>How many tabs were closed.</returns>
    Friend Async Function CloseOtherTabsAsync() As Task(Of Integer)
        If _context Is Nothing Then Return 0
        Dim closed As Integer = 0
        For Each p As IPage In _context.Pages.ToList()
            If ReferenceEquals(p, _page) OrElse p.IsClosed Then Continue For
            Try
                Await p.CloseAsync()
                closed += 1
            Catch ex As Exception
                GlobalErrorLog.Write("WorkflowExecutor.CloseOtherTabsAsync", ex)
                _logger.LogWarning($"Un tab FOREXE n-a putut fi închis: {ex.Message}")
            End Try
        Next
        Return closed
    End Function

    ''' <summary>
    ''' Slice 0100: the tab of <paramref name="worker"/> becomes THIS executor's page, and every other
    ''' tab -- the old main one included -- is closed, so the one tab left open is the one a download
    ''' finished in. The worker object is dropped without closing (its tab lives on as the page).
    ''' </summary>
    ''' <remarks>
    ''' What was installed in the old page (the floating K-BOT menu, the recorder, the Wicket monitor)
    ''' went with it: those flags are cleared, and the menu is put back in the new page when it was
    ''' running. The window (and so the docking) is the same Chromium frame; its active tab is the
    ''' adopted one. Closing the old page is K-BOT's own doing, not the operator's, so the
    ''' «browser closed» notice is muted for it.
    ''' </remarks>
    Friend Async Function AdoptTabAsync(worker As WorkflowExecutor) As Task
        ArgumentNullException.ThrowIfNull(worker)
        If worker._page Is Nothing OrElse worker._page.IsClosed Then Return
        If ReferenceEquals(worker._page, _page) Then Return

        Dim wasWatching As Boolean = _watchActive
        _suppressCloseNotice = True
        Try
            _page = worker._page
            worker._page = Nothing   ' the worker no longer owns it: a stray CloseAsync must not close the page
            _watchInstalled = False
            _watchActive = False
            _recorderInstalled = False
            _recordingActive = False
            ' The worker's Wicket monitors live on in this page: taken over, not installed again.
            TakeOverWicketMonitoring(worker)
            AttachCloseNotice(_page)
            Try
                Await _page.BringToFrontAsync()
            Catch ex As Exception
                _logger.LogDebug($"[Worker] BringToFront pe tabul păstrat a eșuat (ignorat): {ex.Message}")
            End Try
            Await CloseOtherTabsAsync()
        Finally
            _suppressCloseNotice = False
        End Try

        If wasWatching Then
            Try
                Await StartWatchingAsync()
            Catch ex As Exception
                GlobalErrorLog.Write("WorkflowExecutor.AdoptTabAsync", ex)
                _logger.LogWarning($"Meniul K-BOT nu a putut fi pus în tabul păstrat: {ex.Message}")
            End Try
        End If
    End Function

    Public Async Function CloseAsync(Optional keepOpen As Boolean = False) As Task
        StopAuthMonitoring()
        If _isWorkerTab Then
            ' Slice 0100: the tab only. The context, browser and Playwright are the primary's.
            Try
                If _page IsNot Nothing AndAlso Not _page.IsClosed Then Await _page.CloseAsync()
            Catch ex As Exception
                GlobalErrorLog.Write("WorkflowExecutor.CloseAsync(worker)", ex)
            End Try
            Return
        End If
        If keepOpen AndAlso _isDebug Then Return
        Try
            If _page IsNot Nothing Then Await _page.CloseAsync()
            If _context IsNot Nothing Then Await _context.CloseAsync()
            If _browser IsNot Nothing Then Await _browser.CloseAsync()
            _playwright?.Dispose()
        Catch
        End Try
    End Function

    Public Function DisposeAsync() As ValueTask Implements IAsyncDisposable.DisposeAsync
        Return New ValueTask(CloseAsync(False))
    End Function

    ' Funcție ajutătoare pentru afișarea mesajelor prietenoase
    Private Sub LogStep(action As IWorkflowAction, defaultTechnicalMessage As String)
        If Not String.IsNullOrEmpty(action.LogValue) Then
            If action.LogValue.Contains("_"c) Then Return
            ' Afișăm textul frumos din XML (ex: "Salvez factura...") -- written for the
            ' operator, so it stays on the console at any verbosity (slice 0071).
            _logger.LogOperator(action.LogValue)
        Else
            'If Not _showTechnicalMessage Then Return
            ' Afișăm detaliul tehnic (ex: "Click pe #btnSave")
            _logger.LogAction(defaultTechnicalMessage)
        End If
    End Sub

End Class