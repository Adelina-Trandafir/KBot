Imports System.Globalization
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common

' Writing a verified migration («Migrează»).
Partial Public Class AvcMigratorForm

    ''' <summary>Asks, writes the ticked steps of the last verification in one transaction and shows the outcome.</summary>
    Private Async Function RunMigrationAsync() As Task
        If _busy Then Return
        Dim k_committed = False
        Try
            If _context Is Nothing OrElse _report Is Nothing OrElse Not _report.CanRun Then Return
            FillContextFromServer()
            Dim k_selected = _steps.Where(Function(s) s.Selected).ToList()
            Dim k_total = k_selected.Sum(Function(s) Math.Max(s.RowsToWrite, 0))
            Dim k_answer = KBotMessage.Show(
                $"Se scriu {k_total} rânduri (pașii: {String.Join(", ", k_selected.Select(Function(s) s.Title))}) în baza «{_context.TargetDatabase}» de pe {_settings.Host}." & Environment.NewLine &
                $"Unități: {String.Join(", ", _context.Units.Select(Function(u) AvcContext.LabelOf(u, u.IdUnitate)))}. An: {_context.Year}." & Environment.NewLine &
                "Scrierea folosește o singură tranzacție. Dacă rezultatul nu poate fi confirmat, verificați serverul înainte de reluare." & Environment.NewLine & Environment.NewLine &
                "Continuați?", AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If k_answer <> DialogResult.Yes Then Return

            _cancellation = New CancellationTokenSource()
            Dim k_cancel = _cancellation.Token
            SetBusy(True)
            Try
                Dim k_contextNow = _context
                Dim k_stepsNow = _steps
                Dim k_run = _operationFinished
                Dim k_progress As IProgress(Of String) = New Progress(Of String)(
                    Sub(k_message)
                        Try
                            If _busy AndAlso _operationFinished Is k_run AndAlso Not k_cancel.IsCancellationRequested Then AppendLog("INFO", k_message)
                        Catch ex As Exception
                            ShowOperationError("AvcMigratorForm.Progress", "Afișarea progresului a eșuat.", ex)
                        End Try
                    End Sub)
                Dim k_reporter = NewReporter()
                Dim k_written = Await Task.Run(Function() AvcRunner.Run(k_contextNow, k_stepsNow, k_progress, k_cancel, k_reporter))
                If k_written Is Nothing Then
                    _report = Nothing
                    RecordRun("Migrare oprită înainte de COMMIT: nu s-a scris nimic (rollback confirmat).", "warning", Nothing)
                    Say("Migrare oprită. Verificați din nou înainte de reluare.")
                    KBotMessage.Show("Migrarea a fost oprită; nu s-a scris nimic. Verificați din nou înainte de reluare.",
                                     AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                k_committed = True
                ' Committed counts come from the writer. A later failure to show them must not turn a committed run into a failure.
                _report = Nothing
                RecordRun("Migrare terminată: modificările sunt confirmate (COMMIT).", "success", k_written)
                Dim k_lines = k_written.Select(Function(w) $"{w.Table}: {w.Rows} rânduri")
                Say("Migrare terminată: " & String.Join("; ", k_lines))
                RefreshPortedRows(k_contextNow.Dc)
                ShowRunResult(k_lines, _context.JournalRoot)
            Catch ex As Exception
                _report = Nothing
                Dim k_message = If(k_committed, "Migrarea este confirmată, dar afișarea rezultatului a eșuat. Verificați jurnalul.",
                                   "Migrarea nu a fost confirmată. Verificați serverul și jurnalul înainte de reluare.")
                RecordRun(k_message & " " & ex.Message, If(k_committed, "warning", "blocking"), Nothing)
                ShowOperationError("AvcMigratorForm.Write", k_message, ex)
            End Try
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.Migrate", "Operația de migrare nu a putut fi finalizată.", ex)
        Finally
            SetBusy(False)
        End Try
    End Function

    ' slice ME01-48: the result of a committed run is written in «Constatari» (no message box); the verification findings it replaces are stale after a write.
    Private Sub ShowRunResult(k_lines As IEnumerable(Of String), k_journalRoot As String)
        rtbConstatari.Clear()
        Dim k_bold As New Font(rtbConstatari.Font, FontStyle.Bold)
        Try
            AppendLine("Migrare terminată (modificările sunt confirmate):", k_bold)
            For Each k_line In k_lines
                AppendLine("  • " & k_line, Nothing)
            Next
            AppendLine(String.Empty, Nothing)
            AppendLine("Jurnalele SQL sunt în: " & k_journalRoot, Nothing)
            AppendLine("Apăsați «Verifică» ca să vedeți starea bazei.", Nothing)
        Finally
            k_bold.Dispose()
        End Try
        rtbConstatari.SelectionStart = 0
        rtbConstatari.ScrollToCaret()
    End Sub

End Class
