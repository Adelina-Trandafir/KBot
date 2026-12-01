Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Migrator

' Slice AV19-04: «Curatare parteneri» (plan PLAN_FURNIZORI.md §6.3). Same inputs as «Pregatire furnizori»: the DC picked and the ticked
' units. The lists are shown in the report window BEFORE anything is asked.
Partial Public Class AvcMigratorForm

    Private Const CleanupTitle As String = "Curățare parteneri"

    Private Async Sub BtnCurata_Click(sender As Object, e As EventArgs) Handles btnCurata.Click
        Try
            Await RunCleanupAsync()
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.CleanupClick", "Curățarea partenerilor a eșuat.", ex)
        End Try
    End Sub

    Private Async Function RunCleanupAsync() As Task
        If _busy Then Return
        Dim k_context = NewSuppliersContext()
        If k_context Is Nothing Then Return
        Try
            SetBusy(True)
            Say("Curățare parteneri: citesc fișierele Access și serverul...")
            Dim k_plan = Await Task.Run(Function() AvcPartnerCleanup.Plan(k_context))
            Dim k_findings = AvcCleanupReport.OfPlan(k_context, k_plan)
            ShowStepReport(k_context, k_findings, "Curățare parteneri: nu s-a șters nimic încă.", "warning", Nothing, String.Empty, CleanupTitle)
            SetBusy(False)

            If k_plan.ToDelete.Count = 0 AndAlso k_plan.Links.Count = 0 Then
                Say("Curățare parteneri: nu este nimic de șters.")
                KBotMessage.Show("Nu este nimic de șters.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            ' The operator sees the lists first (H7); the question comes after the report is closed.
            Using k_form As New AvcReportForm(AvcReportHtml.Create(_supplierReport), _supplierReport.Dc)
                k_form.ShowDialog(Me)
            End Using
            Dim k_answer = KBotMessage.Show(
                $"Din baza «{k_context.TargetDatabase}» de pe {_settings.Host} se șterg DEFINITIV:" & Environment.NewLine &
                $"{k_plan.ToDelete.Count} coduri de partener;" & Environment.NewLine &
                $"{k_plan.Links.Count} legături de angajament, cu {k_plan.Links.Sum(Function(k_l) k_l.Accounts)} conturi pe indicatori." &
                Environment.NewLine & Environment.NewLine &
                "Sunt cele din lista arătată (se poate revedea cu «Raport HTML»). Ștergerea nu se poate anula. Ștergeți?",
                AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If k_answer <> DialogResult.Yes Then
                Say("Curățare parteneri: nu s-a șters nimic.")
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
                        GlobalErrorLog.Write("AvcMigratorForm.CleanupProgress", ex)
                    End Try
                End Sub)
            Dim k_outcome = Await Task.Run(Function() AvcPartnerCleanup.Execute(k_context, k_plan, k_log, k_cancel))
            If k_outcome Is Nothing Then
                Say("Curățare oprită: nu s-a șters nimic (rollback confirmat).")
                KBotMessage.Show("Curățarea a fost oprită; nu s-a șters nimic.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            ' Parteneri changed: an earlier verification of the migration no longer applies.
            _report = Nothing
            Dim k_summary As String = $"Curățare terminată: {k_outcome.Partners} coduri de partener și {k_outcome.Links} legături de angajament șterse."
            Dim k_written As New List(Of AvcWritten) From {
                New AvcWritten("Parteneri (șterse)", k_outcome.Partners),
                New AvcWritten("Parteneri_Angajamente (șterse)", k_outcome.Links)}
            ShowStepReport(k_context, k_findings, k_summary, "success", k_written, k_outcome.JournalFolder, CleanupTitle)
            Say(k_summary)
            KBotMessage.Show(k_summary & Environment.NewLine & Environment.NewLine & "Jurnalul SQL: " & k_outcome.JournalFolder,
                             AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.Cleanup", "Curățarea partenerilor a eșuat. Nu s-a șters nimic dacă tranzacția nu a fost confirmată; " &
                               "verificați jurnalul.", ex)
        Finally
            SetBusy(False)
        End Try
    End Function

End Class
