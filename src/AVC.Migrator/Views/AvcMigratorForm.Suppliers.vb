Imports System.Globalization
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Migrator

' Slice AV19-03: «Pregatire furnizori», the step run before the migration (plan PLAN_FURNIZORI.md §6.1). It works on the DC picked and
' the ticked units, does not need «Citeste» / «Verifica», and keeps its own report.
Partial Public Class AvcMigratorForm

    Private Const SuppliersTitle As String = "Pregătire furnizori"

    Private Async Sub BtnFurnizori_Click(sender As Object, e As EventArgs) Handles btnFurnizori.Click
        Try
            Await RunSuppliersAsync()
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.SuppliersClick", "Pregătirea furnizorilor a eșuat.", ex)
        End Try
    End Sub

    ''' <summary>Reads and plans, shows what will happen, asks, writes, shows how it ended.</summary>
    Private Async Function RunSuppliersAsync() As Task
        If _busy Then Return
        Dim k_context = NewSuppliersContext()
        If k_context Is Nothing Then Return
        Try
            SetBusy(True)
            Say("Pregătire furnizori: citesc fișierele Access și serverul...")
            Dim k_reporter = NewReporter()
            Dim k_plan = Await Task.Run(Function() AvcSupplierPrep.Plan(k_context, k_reporter))
            ShowStepReport(k_context, AvcSupplierReport.OfPlan(k_context, k_plan),
                           "Pregătire furnizori: nu s-a scris nimic încă.", "warning", Nothing, String.Empty, SuppliersTitle)
            SetBusy(False)

            Dim k_answer = KBotMessage.Show(
                $"Baza «{k_context.TargetDatabase}»: {k_plan.Codes.Count} coduri fiscale de furnizor." & Environment.NewLine &
                $"{k_plan.ExistingCount} sunt deja în «Furnizori» și rămân neschimbate." & Environment.NewLine &
                $"{k_plan.FromSync.Count} se adaugă cu datele sincronizate de pe server." & Environment.NewLine &
                $"{k_plan.ToAsk.Count} se întreabă la ANAF." & Environment.NewLine &
                "Conturile partenerilor care au furnizor trec la furnizor." & Environment.NewLine & Environment.NewLine &
                $"Se scrie în «{k_context.CommonDatabase}».«Furnizori» și în «Parteneri» (furnizorul fiecărui rând) din «{k_context.TargetDatabase}» de pe {_settings.Host}. " &
                "Dacă ANAF nu răspunde, pasul se oprește; ce s-a primit până atunci rămâne." & Environment.NewLine & Environment.NewLine &
                "Continuați?", AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If k_answer <> DialogResult.Yes Then
                Say("Pregătire furnizori: nu s-a scris nimic.")
                Return
            End If

            _cancellation = New CancellationTokenSource()
            Dim k_cancel = _cancellation.Token
            SetBusy(True)
            Dim k_run = _operationFinished
            Dim k_log As IProgress(Of String) = New Progress(Of String)(
                Sub(k_message)
                    Try
                        If _busy AndAlso _operationFinished Is k_run Then AppendLog("INFO", k_message)
                    Catch ex As Exception
                        GlobalErrorLog.Write("AvcMigratorForm.SuppliersProgress", ex)
                    End Try
                End Sub)
            Dim k_bar = NewReporter()
            _preparingSuppliers = True
            Dim k_outcome = Await Task.Run(Function() AvcSupplierPrep.Execute(k_context, k_plan, k_log, k_bar, k_cancel))
            ' Parteneri changed: an earlier verification of the migration no longer applies.
            _report = Nothing

            Dim k_written As New List(Of AvcWritten) From {
                New AvcWritten("Furnizori (din sincronizările de pe server)", k_outcome.InsertedFromSync),
                New AvcWritten("Furnizori (de la ANAF)", k_outcome.InsertedFromAnaf),
                New AvcWritten("Parteneri (rânduri legate de furnizor)", k_outcome.Linked),
                New AvcWritten("Conturi trecute la furnizor", k_outcome.AccountsMoved.Count)}
            Dim k_summary As String = If(k_outcome.Finished, "Pregătirea furnizorilor s-a terminat.",
                                         "Pregătirea furnizorilor s-a oprit: " & k_outcome.StopReason)
            ShowStepReport(k_context, AvcSupplierReport.OfRun(k_context, k_plan, k_outcome), k_summary,
                           If(k_outcome.Finished, "success", "blocking"), k_written, k_outcome.JournalFolder, SuppliersTitle)
            Say(k_summary)
            KBotMessage.Show(
                k_summary & Environment.NewLine & Environment.NewLine &
                String.Join(Environment.NewLine, k_written.Select(Function(w) $"{w.Table}: {w.Rows}")) & Environment.NewLine &
                $"Negăsite la ANAF: {k_outcome.NotFound.Count}; fără denumire la ANAF: {k_outcome.Incomplete.Count}." & Environment.NewLine & Environment.NewLine &
                "Detaliile sunt în «Raport HTML». Jurnalul SQL: " & k_outcome.JournalFolder,
                AppTitle, MessageBoxButtons.OK, If(k_outcome.Finished, MessageBoxIcon.Information, MessageBoxIcon.Warning))
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.Suppliers", "Pregătirea furnizorilor a eșuat.", ex)
        Finally
            _preparingSuppliers = False
            SetBusy(False)
        End Try
    End Function

    ' The context of the step; Nothing (with a message) when something is missing on the form.
    Private Function NewSuppliersContext() As AvcContext
        Dim k_dc = Convert.ToString(cboDc.SelectedItem, CultureInfo.InvariantCulture)
        If _server Is Nothing OrElse String.IsNullOrEmpty(k_dc) Then
            KBotMessage.Show("Citiți întâi registrul (se cere parola de Admin) și alegeți un DC.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return Nothing
        End If
        Dim k_ticked = TickedUnits()
        If k_ticked.Count = 0 Then
            KBotMessage.Show("Bifați cel puțin o unitate.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return Nothing
        End If
        Return New AvcContext(k_dc, k_ticked) With {
            .Server = _server,
            .CommonDatabase = _settings.CommonDatabase,
            .DcUnits = CaiRegistry.UnitsOf(_units, k_dc),
            .CodFiscal = txtCodFiscal.Text.Trim(),
            .JournalRoot = Path.Combine(AppContext.BaseDirectory, "Jurnale", "AVC")}
    End Function

    ' The findings in the panel, and the report «Raport HTML» shows until something else is read, verified or run.
    Private Sub ShowStepReport(k_context As AvcContext, k_findings As List(Of Finding), k_outcome As String, k_class As String,
                               k_written As IEnumerable(Of AvcWritten), k_journal As String, k_title As String)
        Dim k_data As New AvcReportData() With {
            .Dc = k_context.Dc, .Server = _server.Describe(), .CodFiscal = k_context.CodFiscal,
            .WasRead = True, .WasVerified = True, .CanRun = True, .WasRun = True,
            .Outcome = k_outcome, .OutcomeClass = k_class, .RunAt = DateTime.Now, .FindingsAt = DateTime.Now,
            .JournalFolder = k_journal, .RunTitle = k_title, .BlockingTitle = "Opriri"}
        k_data.Findings.AddRange(k_findings)
        If k_written IsNot Nothing Then k_data.Written.AddRange(k_written)
        _supplierReport = k_data
        RenderFindings(k_findings)
        RefreshReportButton()
    End Sub

End Class
