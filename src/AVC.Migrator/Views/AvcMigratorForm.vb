Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common

''' <summary>
''' The migration console of Avacont, built like KBot.Migrator's: read the registry <c>cale.accdb</c>, pick the DC, tick the
''' units, read their Access files, verify against the server, migrate. The steps (chart of accounts, journals, templates, ...)
''' come from <see cref="AvcCatalog"/> and run in that order inside one transaction.
''' Every control is declared in the designer file; this class only wires behaviour.
''' </summary>
Public Class AvcMigratorForm

    Private Const AppTitle As String = "Migrare Avacont"

    Private ReadOnly _settings As AvcSettings = AvcSettings.Load()
    Private _units As New List(Of CaiUnit)()
    ''' <summary>IdUnitate ▸ IdUnitate of the parent, from <c>cai.IdUnitateParinte</c> (only the units that have one).</summary>
    Private _parents As New Dictionary(Of Integer, Integer)()
    Private _steps As List(Of AvcStep) = AvcCatalog.Create()
    ''' <summary>The units as they were read; Nothing = nothing read yet, or the ticks / the DC changed since.</summary>
    Private _context As AvcContext
    Private _readFindings As List(Of Finding) = New List(Of Finding)()
    ''' <summary>The last verification; Nothing = none yet, or an input changed since.</summary>
    Private _report As VerificationReport
    Private _busy As Boolean
    ''' <summary>Started with every read / verification / migration; the progress line shows it and estimates the time left from it.</summary>
    Private ReadOnly _opClock As New Stopwatch()
    ''' <summary>The last read / verification step written to the log, so each one is logged once.</summary>
    Private _lastLoggedStep As String = String.Empty
    Private _cancellation As CancellationTokenSource
    Private _operationFinished As TaskCompletionSource(Of Boolean)
    Private _initializing As Boolean = True
    ''' <summary>True while «Citește registrul» refills the DC list: the selection handler waits for the final pick.</summary>
    Private _fillingDcs As Boolean
    ''' <summary>The server reached with the default host / port / user and the Admin password asked at «Citește registrul»; Nothing = not asked yet.</summary>
    Private _server As TargetServer
    ''' <summary>The subunits the DC database holds, as read when the DC was picked (and after a run).</summary>
    Private _existing As New List(Of AvcSubunit)()
    ' What the HTML report shows: the findings of the last reading / verification (kept after a migration, which clears _report) and the
    ' outcome of the last migration. Nothing = nothing read yet; all cleared when the units or the DC change.
    Private _reportFindings As List(Of Finding)
    Private _reportFindingsAt As DateTime
    Private _reportVerified As Boolean
    Private _reportCanRun As Boolean
    Private _wasRun As Boolean
    Private _runOutcome As String = String.Empty
    Private _runClass As String = "success"
    Private _runAt As DateTime
    Private _runWritten As New List(Of AvcWritten)()
    ''' <summary>Slice AV19-03: the report of the last «Pregatire furnizori»; Nothing once something else was read, verified or run.</summary>
    Private _supplierReport As AvcReportData
    ''' <summary>True while «Pregatire furnizori» writes: stopping it keeps what was already committed.</summary>
    Private _preparingSuppliers As Boolean
    ''' <summary>False when the subunits of the DC could not be read (database or table missing): the «Stare» column then says so.</summary>
    Private _subunitsKnown As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ---- lifetime ------------------------------------------------------------------------------------------------

    Private Sub AvcMigratorForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            txtRegistru.Text = _settings.RegistryPath
            txtEfPrimite.Text = _settings.EfReceivedFile
            FillSteps()
            RefreshMigrateButton()
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.Load", "Inițializarea ferestrei a eșuat.", ex)
        Finally
            _initializing = False
        End Try
    End Sub

    ''' <summary>Keep the process alive until the worker has released its connections.</summary>
    Private Async Sub AvcMigratorForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            If Not _busy Then Return
            e.Cancel = True
            If KBotMessage.Show("O operație este în curs. Închideți după terminarea ei?",
                                AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            _cancellation?.Cancel()
            Dim k_pending = _operationFinished
            If k_pending IsNot Nothing Then Await k_pending.Task
            Close()
        Catch ex As Exception
            e.Cancel = True
            ShowOperationError("AvcMigratorForm.FormClosing", "Închiderea a eșuat.", ex)
        End Try
    End Sub

    ' ---- busy, messages, log -------------------------------------------------------------------------------------

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        grpUnitate.Enabled = Not k_busy
        dgvPasi.Enabled = Not k_busy
        btnCiteste.Enabled = Not k_busy
        btnVerifica.Enabled = Not k_busy
        btnFurnizori.Enabled = Not k_busy
        btnLegaturiEf.Enabled = Not k_busy AndAlso _context IsNot Nothing
        btnCurata.Enabled = Not k_busy
        btnStop.Enabled = k_busy AndAlso _cancellation IsNot Nothing
        pbProgres.Value = 0
        If k_busy Then
            _opClock.Restart()
            _lastLoggedStep = String.Empty
            _operationFinished = New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
            btnMigreaza.Enabled = False
        Else
            _opClock.Reset()
            _cancellation?.Dispose()
            _cancellation = Nothing
            _operationFinished?.TrySetResult(True)
            RefreshMigrateButton()
        End If
        RefreshReportButton()
        UseWaitCursor = k_busy
    End Sub

    ''' <summary>UI errors stay visible; the shared log preserves their technical details.</summary>
    Private Sub ShowOperationError(k_context As String, k_message As String, k_error As Exception)
        GlobalErrorLog.Write(k_context, k_error)
        AppendLog("EROARE", k_message & Environment.NewLine & k_error.ToString())
        Say(k_message)
        KBotMessage.Show(k_message & Environment.NewLine & Environment.NewLine & k_error.Message,
                         AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ''' <summary>
    ''' The reporter a background operation sends its progress to: posted to this thread, ignored once that operation is over.
    ''' Call it after <see cref="SetBusy"/>(True), which names the operation.
    ''' </summary>
    Private Function NewReporter() As IProgress(Of AvcProgressInfo)
        Dim k_run = _operationFinished
        Return New Progress(Of AvcProgressInfo)(
            Sub(k_info)
                Try
                    If _busy AndAlso _operationFinished Is k_run Then ShowProgress(k_info)
                Catch ex As Exception
                    GlobalErrorLog.Write("AvcMigratorForm.ShowProgress", ex)
                End Try
            End Sub)
    End Function

    ''' <summary>Moves the bar and writes the step / table line with the time passed and, once the pace is known, the time left.</summary>
    Private Sub ShowProgress(k_info As AvcProgressInfo)
        pbProgres.Value = CInt(k_info.Fraction * pbProgres.Maximum)
        Dim k_elapsed = _opClock.Elapsed
        Dim k_text = k_info.Describe() & " · au trecut " & ClockText(k_elapsed)
        If k_info.Fraction >= 0.03 AndAlso k_info.Fraction < 1.0 AndAlso k_elapsed.TotalSeconds >= 5 Then
            k_text &= " · mai durează cca " & ClockText(TimeSpan.FromSeconds(k_elapsed.TotalSeconds * (1.0 - k_info.Fraction) / k_info.Fraction))
        End If
        lblStare.Text = k_text
        ' The run logs its own steps and tables; the read and the verification only show the bar, so their steps go in the log here.
        Dim k_key = k_info.Phase & "|" & k_info.StepNo.ToString(CultureInfo.InvariantCulture)
        If k_info.Phase <> "Scriere" AndAlso k_info.Title.Length > 0 AndAlso k_key <> _lastLoggedStep Then
            _lastLoggedStep = k_key
            AppendLog("INFO", k_info.Describe())
        End If
    End Sub

    Private Shared Function ClockText(k_span As TimeSpan) As String
        Return If(k_span.TotalHours >= 1, k_span.ToString("h\:mm\:ss", CultureInfo.InvariantCulture), k_span.ToString("mm\:ss", CultureInfo.InvariantCulture))
    End Function

    Private Sub Say(k_text As String)
        lblStare.Text = k_text
        AppendLog("INFO", k_text)
    End Sub

    Private Sub AppendLog(k_level As String, k_message As String)
        If rtbLog Is Nothing OrElse rtbLog.IsDisposed Then Return
        rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {k_level}: {k_message}" & Environment.NewLine)
        rtbLog.SelectionStart = rtbLog.TextLength
        rtbLog.ScrollToCaret()
    End Sub

    Private Sub SavePreferences()
        Try
            _settings.Save()
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.SavePreferences", "Setările locale nu au putut fi salvate. Lucrul poate continua.", ex)
        End Try
    End Sub

    ' ---- reading the unit files ----------------------------------------------------------------------------------

    Private Async Sub BtnCiteste_Click(sender As Object, e As EventArgs) Handles btnCiteste.Click
        If _busy Then Return
        Try
            Dim k_dc = Convert.ToString(cboDc.SelectedItem, CultureInfo.InvariantCulture)
            If k_dc.Length = 0 Then
                KBotMessage.Show("Citiți registrul și alegeți un DC.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_ticked = TickedUnits()
            If k_ticked.Count = 0 Then
                KBotMessage.Show("Bifați cel puțin o unitate de transferat.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            SetBusy(True)
            Say("Citesc fișierele Access ale unităților bifate...")
            Try
                _report = Nothing
                _readSnapshot = Nothing
                _steps = AvcCatalog.Create()
                _context = New AvcContext(k_dc, k_ticked)
                _context.EfReceivedFile = ResolveEfReceivedFile()
                Dim k_contextNow = _context
                Dim k_stepsNow = _steps
                Dim k_reporter = NewReporter()
                _readFindings = Await Task.Run(Function() AvcRunner.ReadAll(k_contextNow, k_stepsNow, k_reporter))
                ' slice AV19-04: a step the files have nothing for (scholarships) is not shown
                _steps = _steps.Where(Function(k_s) k_s.Applies).ToList()
                FillSteps()
                ShowFindings()
                _readSnapshot = New AvcReadSnapshot(_context, k_stepsNow, _readFindings, _reportFindingsAt, txtRegistru.Text.Trim())
                For Each k_finding In _readFindings
                    AppendLog("EROARE CITIRE", k_finding.Message)
                Next
                Say(If(_readFindings.Count = 0, "Unitățile au fost citite. Completați serverul și apăsați «Verifică».",
                       "Citirea nu a reușit complet — vezi constatările."))
            Catch ex As Exception
                _context = Nothing
                _readSnapshot = Nothing
                ShowOperationError("AvcMigratorForm.ReadSource", "Fișierele nu au putut fi citite.", ex)
            End Try
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.Read", "Citirea unităților a eșuat.", ex)
        Finally
            SetBusy(False)
        End Try
    End Sub

    ' ---- the grid and the findings -------------------------------------------------------------------------------

    Private Sub FillSteps()
        dgvPasi.BeginUpdate()
        Try
            dgvPasi.ClearRows()
            For Each k_step In _steps
                Dim k_row = dgvPasi.AddRow()
                k_row.Tag = k_step
                k_row("bifat") = k_step.Selected
                k_row("etapa") = k_step.Stage
                k_row("pas") = k_step.Title
                k_row("tabel") = k_step.AccessTable
                k_row("randuriAccess") = If(k_step.AccessRows >= 0, k_step.AccessRows.ToString(CultureInfo.InvariantCulture), "—")
                k_row("deScris") = If(k_step.RowsToWrite >= 0, k_step.RowsToWrite.ToString(CultureInfo.InvariantCulture), "—")
                k_row("inBaza") = ExistingText(k_step)
            Next
        Finally
            dgvPasi.EndUpdate()
        End Try
    End Sub

    Private Shared Function ExistingText(k_step As AvcStep) As String
        If k_step.ExistingRows.Count = 0 Then Return "—"
        Dim k_first As Long
        If Not k_step.ExistingRows.TryGetValue(k_step.TargetTables(0), k_first) Then Return "—"
        Return If(k_first < 0, "lipsă", k_first.ToString(CultureInfo.InvariantCulture))
    End Function

    Private Sub DgvPasi_CellValueChanged(sender As Object, e As KBot.Controls.KBotCellValueEventArgs) Handles dgvPasi.CellValueChanged
        Try
            If _busy OrElse _initializing Then Return
            If e.ColumnKey <> "bifat" Then Return
            For Each k_row In dgvPasi.Rows
                Dim k_step = TryCast(k_row.Tag, AvcStep)
                If k_step IsNot Nothing Then k_step.Selected = Convert.ToBoolean(k_row("bifat"), CultureInfo.InvariantCulture)
            Next
            _report = Nothing
            RefreshMigrateButton()
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.StepTicked", "Schimbarea bifei a eșuat.", ex)
        End Try
    End Sub

    ''' <summary>The read errors and the verification, worst first, with the detail under the message.</summary>
    Private Sub ShowFindings()
        Dim k_all As New List(Of Finding)(_readFindings)
        If _report IsNot Nothing Then k_all.AddRange(_report.Findings)
        _reportFindings = k_all
        _reportFindingsAt = DateTime.Now
        _reportVerified = _report IsNot Nothing
        _reportCanRun = _report IsNot Nothing AndAlso _report.CanRun
        _supplierReport = Nothing
        RefreshReportButton()
        RenderFindings(k_all)
    End Sub

    ''' <summary>The panel «Constatări»: blocks first, then warnings, then information.</summary>
    Private Sub RenderFindings(k_all As IReadOnlyList(Of Finding))
        rtbConstatari.Clear()
        If k_all.Count = 0 Then Return

        Dim k_bold As New Font(rtbConstatari.Font, FontStyle.Bold)
        Try
            For Each k_group In {FindingClass.Blocant, FindingClass.Atentie, FindingClass.Informativ}
                Dim k_inGroup = k_all.Where(Function(f) f.Severity = k_group).ToList()
                If k_inGroup.Count = 0 Then Continue For
                AppendLine(GroupTitle(k_group), k_bold)
                For Each k_finding In k_inGroup
                    AppendLine("  • " & k_finding.Message, Nothing)
                    If k_finding.Detail.Length > 0 Then
                        For Each k_line In k_finding.Detail.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
                            AppendLine("      " & k_line, Nothing)
                        Next
                    End If
                Next
                AppendLine(String.Empty, Nothing)
            Next
        Finally
            k_bold.Dispose()
        End Try
        rtbConstatari.SelectionStart = 0
        rtbConstatari.ScrollToCaret()
    End Sub

    ' SLICE-ME08-02
    Private Sub RtbConstatari_TextChanged(p_sender As Object, p_e As EventArgs) Handles rtbConstatari.TextChanged
        btnSalveazaConstatari.Enabled = rtbConstatari.TextLength > 0
    End Sub

    Private Sub BtnSalveazaConstatari_Click(p_sender As Object, p_e As EventArgs) Handles btnSalveazaConstatari.Click
        Dim findingsText = rtbConstatari.Text
        If findingsText.Length = 0 Then Return

        Try
            Using dialog As New SaveFileDialog() With {
                .Title = "Salvați constatările",
                .DefaultExt = "txt",
                .Filter = "Fișier text (*.txt)|*.txt",
                .FileName = $"avc_constatari_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            }
                If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                File.WriteAllText(dialog.FileName, findingsText, New UTF8Encoding(False))
                lblStare.Text = "Constatări salvate în " & dialog.FileName
            End Using
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.SaveFindings", "Constatările nu au putut fi salvate.", ex)
        End Try
    End Sub

    Private Shared Function GroupTitle(k_group As FindingClass) As String
        Select Case k_group
            Case FindingClass.Blocant : Return "Blocaje (opresc migrarea):"
            Case FindingClass.Atentie : Return "Atenționări (de citit înainte):"
            Case Else : Return "Informații:"
        End Select
    End Function

    Private Sub AppendLine(k_text As String, k_font As Font)
        If k_font IsNot Nothing Then rtbConstatari.SelectionFont = k_font
        rtbConstatari.AppendText(k_text & Environment.NewLine)
        If k_font IsNot Nothing Then rtbConstatari.SelectionFont = rtbConstatari.Font
    End Sub

    ' ---- verify --------------------------------------------------------------------------------------------------

    Private Async Sub BtnVerifica_Click(sender As Object, e As EventArgs) Handles btnVerifica.Click
        If _busy Then Return
        Try
            If _context Is Nothing Then
                KBotMessage.Show("Citiți unitățile bifate sau încărcați o citire salvată.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim server = _server
            If server Is Nothing Then
                server = AskServer()
                If server Is Nothing Then Return
            End If
            SetBusy(True)
            If _server Is Nothing Then
                If Not Await TestServerAsync(server) Then Return
                _server = server
            End If
            If _context.IsRestoredRead AndAlso Not _subunitsKnown Then RefreshPortedRows(_context.Dc, p_restoring:=True)
            FillContextFromServer()
            Say("Verific serverul și datele citite...")
            Try
                _report = Nothing
                Dim k_contextNow = _context
                Dim k_stepsNow = _steps
                Dim k_reporter = NewReporter()
                _report = Await Task.Run(Function() AvcRunner.Verify(k_contextNow, k_stepsNow, k_reporter))
                FillSteps()
                ShowFindings()
                Say(_report.Summary())
            Catch ex As Exception
                _report = Nothing
                ShowOperationError("AvcMigratorForm.Verify", "Verificarea nu a putut fi făcută. Citiți din nou registrul (cu parola de Admin) și verificați numele bazelor.", ex)
            End Try
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.VerifyClick", "Verificarea a eșuat.", ex)
        Finally
            SetBusy(False)
        End Try
    End Sub

    ''' <summary>«Migrează» is enabled only after a verification without blocks, on the units that were read, while nothing runs.</summary>
    Private Sub RefreshMigrateButton()
        btnMigreaza.Enabled = Not _busy AndAlso _context IsNot Nothing AndAlso _report IsNot Nothing AndAlso _report.CanRun
    End Sub

    ' ---- the HTML report -----------------------------------------------------------------------------------------

    ''' <summary>«Raport HTML» is available once something was read (it shows the verification) or a migration ran, and not while one runs.</summary>
    Private Sub RefreshReportButton()
        btnSalveazaCitire.Enabled = Not _busy AndAlso _readSnapshot IsNot Nothing
        BtnRaportHTML.Enabled = Not _busy AndAlso (_reportFindings IsNot Nothing OrElse _wasRun OrElse _supplierReport IsNot Nothing)
        btnRanduri.Enabled = RowsAvailable()
        btnTabele.Enabled = TablesAvailable()
        btnDetaliiEf.Enabled = EfDetailsAvailable()
    End Sub

    ''' <summary>Everything the report shows, from what the form already holds: no Access, no server.</summary>
    Private Function BuildReportData() As AvcReportData
        Dim k_data As New AvcReportData() With {
            .Dc = Convert.ToString(cboDc.SelectedItem, CultureInfo.InvariantCulture),
            .Server = If(_server Is Nothing, String.Empty, _server.Describe()),
            .CodFiscal = txtCodFiscal.Text.Trim(),
            .WasRead = _reportFindings IsNot Nothing,
            .WasVerified = _reportVerified,
            .CanRun = _reportCanRun,
            .WasRun = _wasRun,
            .Outcome = _runOutcome,
            .OutcomeClass = _runClass,
            .JournalFolder = If(_wasRun AndAlso _context IsNot Nothing, _context.JournalRoot, String.Empty)}
        If _reportFindings IsNot Nothing Then
            k_data.Findings.AddRange(_reportFindings)
            k_data.FindingsAt = _reportFindingsAt
        End If
        If _wasRun Then
            k_data.RunAt = _runAt
            k_data.Written.AddRange(_runWritten)
        End If
        For Each k_row In dgvUnitati.Rows
            k_data.Units.Add(New AvcReportUnit() With {
                .Ticked = Convert.ToBoolean(k_row("bifa"), CultureInfo.InvariantCulture),
                .Id = Convert.ToString(k_row("id"), CultureInfo.InvariantCulture),
                .Name = Convert.ToString(k_row("nume"), CultureInfo.InvariantCulture),
                .Denomination = Convert.ToString(k_row("denumire"), CultureInfo.InvariantCulture),
                .Chapter = Convert.ToString(k_row("capitol"), CultureInfo.InvariantCulture),
                .Source = Convert.ToString(k_row("sursa"), CultureInfo.InvariantCulture),
                .Decimals = Convert.ToString(k_row("zec"), CultureInfo.InvariantCulture),
                .Parent = Convert.ToString(k_row("parinte"), CultureInfo.InvariantCulture),
                .AnDate = Convert.ToString(k_row("anDate"), CultureInfo.InvariantCulture),
                .State = Convert.ToString(k_row("stare"), CultureInfo.InvariantCulture)})
        Next
        For Each k_step In _steps
            k_data.Steps.Add(New AvcReportStep() With {
                .Selected = k_step.Selected,
                .Stage = k_step.Stage,
                .Title = k_step.Title,
                .AccessTable = k_step.AccessTable,
                .AccessRows = If(k_step.AccessRows >= 0, k_step.AccessRows.ToString(CultureInfo.InvariantCulture), "—"),
                .ToWrite = If(k_step.RowsToWrite >= 0, k_step.RowsToWrite.ToString(CultureInfo.InvariantCulture), "—"),
                .InDatabase = ExistingText(k_step)})
        Next
        Return k_data
    End Function

    Private Sub BtnRaportHtml_Click(sender As Object, e As EventArgs) Handles BtnRaportHTML.Click
        Try
            If _busy OrElse Not (_reportFindings IsNot Nothing OrElse _wasRun OrElse _supplierReport IsNot Nothing) Then Return
            Dim k_data = If(_supplierReport, BuildReportData())
            Using k_form As New AvcReportForm(AvcReportHtml.Create(k_data), k_data.Dc)
                k_form.ShowDialog(Me)
            End Using
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.ReportHtml", "Raportul HTML nu a putut fi deschis.", ex)
        End Try
    End Sub

    ' ---- migrate -------------------------------------------------------------------------------------------------

    Private Sub BtnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        Try
            _cancellation?.Cancel()
            btnStop.Enabled = False
            Say(If(_preparingSuppliers,
                   "Oprire solicitată. Lotul în curs se anulează; ce s-a scris înainte rămâne.",
                   "Oprire solicitată. Se așteaptă terminarea instrucțiunii curente și rollback-ul."))
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.Stop", "Oprirea nu a putut fi solicitată.", ex)
        End Try
    End Sub

    ''' <summary>Keeps how the last migration ended, for the HTML report (it survives the verification being cleared).</summary>
    Private Sub RecordRun(k_outcome As String, k_class As String, k_written As IEnumerable(Of AvcWritten))
        _wasRun = True
        _runOutcome = k_outcome
        _runClass = k_class
        _runAt = DateTime.Now
        _runWritten = If(k_written Is Nothing, New List(Of AvcWritten)(), New List(Of AvcWritten)(k_written))
        _supplierReport = Nothing
        RefreshReportButton()
    End Sub

    Private Async Sub BtnMigreaza_Click(sender As Object, e As EventArgs) Handles btnMigreaza.Click
        Try
            Await RunMigrationAsync()   ' in AvcMigratorForm.Run.vb
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.MigrateClick", "Operația de migrare nu a putut fi finalizată.", ex)
        End Try
    End Sub
End Class
