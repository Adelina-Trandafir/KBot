Imports System.Globalization
Imports System.IO
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' The three operations over the steps: read the Access file, verify against the unit database, write. Verify-then-write:
''' the writer only runs on a verification without a blocking finding. (The check that the Access files had not changed since
''' they were read was removed in slice ME01-37: the file never changes between «Verifică» and «Migrează».)
''' </summary>
Friend NotInheritable Class AvcRunner

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Reads the Access table of every step (ticked or not, so the grid shows all the counts).
    ''' A step that cannot be read does not stop the others: its error comes back as a blocking finding.
    ''' </summary>
    Public Shared Function ReadAll(k_context As AvcContext, k_steps As IEnumerable(Of AvcStep), Optional k_report As IProgress(Of AvcProgressInfo) = Nothing) As List(Of Finding)
        Try
            If k_context.Units.Count = 0 Then Throw New InvalidOperationException("Bifați cel puțin o unitate.")
            Dim k_errors As New List(Of Finding)()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then
                    k_errors.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, String.Empty, String.Empty,
                                             $"Unitatea {AvcContext.LabelOf(k_unit, k_unit.IdUnitate)} nu are fișier de nomenclatoare pe acest disc: " &
                                             If(k_unit.UnitFilePath.Length = 0, "registrul nu numește niciunul.", k_unit.UnitFilePath)))
                End If
            Next
            If k_errors.Count > 0 Then
                For Each k_step In k_steps
                    k_step.Reset()
                Next
                Return k_errors
            End If
            ' slice ME01-45: the tax code of the unit the data comes from
            AvcUnitCodes.ReadSource(k_context)
            If k_context.SourceCuiProblem.Length > 0 Then
                k_errors.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, "UNIT", "CUI", k_context.SourceCuiProblem))
            End If
            Dim k_all = k_steps.ToList()
            Dim k_index As Integer = 0
            For Each k_step In k_all
                k_index += 1
                k_report?.Report(New AvcProgressInfo("Citire", k_index, k_all.Count, k_step.Title, $"tabelul Access «{k_step.AccessTable}»", (k_index - 1) / k_all.Count))
                k_step.Reset()
                Try
                    k_context.ReadLog.CurrentStep = k_step.Title
                    k_step.ReadAccess(k_context)
                Catch ex As Exception
                    GlobalErrorLog.Write("AvcRunner.ReadAll." & k_step.Key, ex)
                    k_step.Reset()
                    Dim k_failed As New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, k_step.AccessTable, String.Empty,
                                                $"«{k_step.Title}» nu a putut fi citit din Access: {ex.Message}")
                    k_context.FindingRows.SetStep(k_failed, k_step.Title)
                    k_errors.Add(k_failed)
                End Try
            Next
            k_context.ReadLog.CurrentStep = String.Empty
            k_report?.Report(New AvcProgressInfo("Citire", k_all.Count, k_all.Count, String.Empty, "citire încheiată", 1.0))
            Return k_errors
        Catch ex As Exception
            GlobalErrorLog.Write("AvcRunner.ReadAll", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Checks the ticked steps against the unit database. Read-only on the server. Server I/O: logs and rethrows
    ''' (a database that does not exist, a wrong password).
    ''' </summary>
    Public Shared Function Verify(k_context As AvcContext, k_steps As IReadOnlyList(Of AvcStep), Optional k_progress As IProgress(Of AvcProgressInfo) = Nothing) As VerificationReport
        Try
            RequireTarget(k_context)
            k_context.PlannedClassifications.Clear()
            k_context.PlannedSubunits.Clear()
            k_context.PlannedParentLinks.Clear()
            k_context.PlannedAccounts.Clear()
            k_context.PlannedJournals.Clear()
            k_context.PlannedOperations.Clear()
            k_context.PlannedOrders.Clear()
            k_context.PlannedPartners.Clear()
            k_context.SalaryTemplate.Clear()
            k_context.SalaryRowNotes.Clear()
            k_context.PlannedPayroll.Clear()
            k_context.PlannedTemplates.Clear()
            k_context.EfTables.Clear()
            Dim k_report As New VerificationReport()
            Dim k_selected = k_steps.Where(Function(s) s.Selected).ToList()
            If k_selected.Count = 0 Then
                k_report.Add(AvcKinds.NICIUN_PAS, FindingClass.Blocant, String.Empty, String.Empty, "Nu este bifat niciun pas de migrat.")
                Return k_report
            End If

            ' slice ME01-45: without both tax codes the steps cannot be judged; with them the verification names them
            Dim k_codeProblem As String = AvcUnitCodes.Problem(k_context)
            If k_codeProblem.Length > 0 Then
                k_report.Add(AvcKinds.REZUMAT, FindingClass.Blocant, "UNIT", "CodFiscal", k_codeProblem)
                Return k_report
            End If
            k_report.Add(AvcKinds.REZUMAT, FindingClass.Informativ, "UNIT", "CodFiscal", k_context.Codes.Describe())

            Dim k_selectedKeys As New HashSet(Of String)(k_selected.Select(Function(s) s.Key), StringComparer.OrdinalIgnoreCase)
            For Each k_step In k_selected
                For Each k_needed In k_step.DependsOn
                    If k_selectedKeys.Contains(k_needed) Then Continue For
                    Dim k_other = k_steps.FirstOrDefault(Function(s) String.Equals(s.Key, k_needed, StringComparison.OrdinalIgnoreCase))
                    AddForStep(k_context, k_report, k_step,
                               New Finding(AvcKinds.PAS_DEPENDENT, FindingClass.Atentie, String.Empty, String.Empty,
                                           $"«{k_step.Title}» are nevoie de «{If(k_other Is Nothing, k_needed, k_other.Title)}», care nu e bifat: " &
                                           "trebuie să fi fost migrat deja, altfel scrierea poate fi refuzată de cheile străine."))
                Next
            Next

            k_progress?.Report(New AvcProgressInfo("Verificare", 0, k_selected.Count, String.Empty, "număr rândurile din țintă", 0.0))
            Using k_cn = k_context.Server.Open(k_context.TargetDatabase)
                ' slice AV19-04: without the supplier structure the steps that write partners cannot even be checked
                If k_selected.Any(Function(s) s.WritesPartners) Then
                    Dim k_structure As String = AvcSupplierLink.StructureProblem(k_context, k_cn)
                    If k_structure.Length > 0 Then
                        k_report.Add(Finding.TABEL_LIPSA, FindingClass.Blocant, "Parteneri", "IdFurnizor", k_structure)
                        Return k_report
                    End If
                End If

                For Each k_step In k_steps
                    k_step.ExistingRows.Clear()
                    For Each k_table In k_step.TargetTables
                        k_step.ExistingRows(k_table) = AvcSql.CountRows(k_cn, k_context.TargetDatabase, k_table)
                    Next
                Next

                Dim k_verified As Integer = 0
                For Each k_step In k_selected
                    k_verified += 1
                    k_progress?.Report(New AvcProgressInfo("Verificare", k_verified, k_selected.Count, k_step.Title, String.Empty, (k_verified - 1) / k_selected.Count))
                    If k_step.AccessRows < 0 Then
                        AddForStep(k_context, k_report, k_step,
                                   New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, k_step.AccessTable, String.Empty,
                                               $"«{k_step.Title}» nu a fost citit din Access. Apăsați «Citește» și rezolvați eroarea."))
                        Continue For
                    End If
                    Dim k_missing = k_step.TargetTables.Where(Function(t) k_step.ExistingRows(t) < 0).ToList()
                    For Each k_table In k_missing
                        AddForStep(k_context, k_report, k_step,
                                   New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, k_table, String.Empty,
                                               $"Tabelul «{k_table}» nu există în «{k_context.TargetDatabase}» (pasul «{k_step.Title}»). " &
                                               "Scriptul sql/AVACONT/... al pasului trebuie rulat pe AVACONT_SURSA, apoi «Sincronizare schemă»."))
                    Next
                    If k_missing.Count > 0 Then Continue For
                    k_context.ReadLog.CurrentStep = k_step.Title
                    For Each k_finding In k_step.Verify(k_context, k_cn)
                        AddForStep(k_context, k_report, k_step, k_finding)
                    Next
                Next
            End Using
            k_context.ReadLog.CurrentStep = String.Empty
            Return k_report
        Catch ex As Exception
            GlobalErrorLog.Write("AvcRunner.Verify", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Writes every ticked step inside ONE transaction. Returns what was written, or Nothing when the operator stopped it
    ''' before COMMIT (rollback confirmed). Server I/O: any failure rolls everything back and is rethrown.
    ''' </summary>
    Public Shared Function Run(k_context As AvcContext, k_steps As IReadOnlyList(Of AvcStep),
                               k_progress As IProgress(Of String), k_cancel As CancellationToken,
                               Optional k_report As IProgress(Of AvcProgressInfo) = Nothing) As List(Of AvcWritten)
        Try
            RequireTarget(k_context)
            Dim k_selected = k_steps.Where(Function(s) s.Selected).ToList()
            If k_selected.Count = 0 Then Throw New InvalidOperationException("Nu este bifat niciun pas de migrat.")
            If k_cancel.IsCancellationRequested Then Return Nothing
            Dim k_codeProblem As String = AvcUnitCodes.Problem(k_context)
            If k_codeProblem.Length > 0 Then Throw New InvalidOperationException(k_codeProblem)

            Dim k_written As New List(Of AvcWritten)()
            Using k_dump As New SqlDumpWriter(k_context.JournalRoot, k_context.TargetDatabase, Sub(m) k_progress.Report(m))
                k_progress.Report("Jurnal SQL: " & k_dump.Folder)
                k_dump.WriteInfo({
                    "Aplicație: AVC.Migrator",
                    "Bază destinație: " & k_context.TargetDatabase,
                    "Cod fiscal (țintă): " & k_context.CodFiscal,
                    "Cod fiscal sursă (fișierele unităților): " & k_context.SourceCui,
                    "Server: " & k_context.Server.Describe(),
                    "Unități: " & String.Join(", ", k_context.Units.Select(Function(u) $"{u.IdUnitate} {AvcContext.LabelOf(u, u.IdUnitate)}")),
                    "An: " & k_context.Year.ToString(CultureInfo.InvariantCulture),
                    "Pași: " & String.Join(", ", k_selected.Select(Function(s) s.Key))})

                Using k_cn = k_context.Server.Open(k_context.TargetDatabase)
                    Using k_tx = k_cn.BeginTransaction()
                        Dim k_commitAttempted = False
                        Try
                            ' slice ME01-44: a value that does not fit is refused by the server, never cut
                            AvcSql.UseStrictMode(k_cn, k_tx)
                            ' The bar moves by rows to write (a step with more rows weighs more); a step with none weighs one.
                            Dim k_weights = k_selected.Select(Function(s) CDbl(Math.Max(s.RowsToWrite, 1))).ToList()
                            Dim k_totalWeight As Double = k_weights.Sum()
                            Dim k_doneWeight As Double = 0
                            Dim k_stepNo As Integer = 0
                            For Each k_step In k_selected
                                If RollbackIfStopped(k_tx, k_cancel, k_dump) Then Return Nothing
                                k_stepNo += 1
                                Dim k_no = k_stepNo
                                Dim k_title = k_step.Title
                                Dim k_before = k_doneWeight
                                Dim k_weight = k_weights(k_no - 1)
                                k_progress.Report($"Pasul «{k_step.Title}»...")
                                k_report?.Report(New AvcProgressInfo("Scriere", k_no, k_selected.Count, k_title, String.Empty, k_before / k_totalWeight))
                                If k_report IsNot Nothing Then
                                    k_context.OnTick = Sub(k_done, k_total, k_what)
                                                           Dim k_share = If(k_total <= 0, 0.0, Math.Min(1.0, k_done / k_total))
                                                           k_report.Report(New AvcProgressInfo("Scriere", k_no, k_selected.Count, k_title,
                                                                                               $"{k_what} {k_done} din {k_total}", (k_before + k_weight * k_share) / k_totalWeight))
                                                       End Sub
                                End If
                                k_written.AddRange(k_step.Write(k_context, k_cn, k_tx, k_dump, k_progress, k_cancel))
                                k_doneWeight += k_weight
                            Next
                            k_context.OnTick = Nothing
                            If RollbackIfStopped(k_tx, k_cancel, k_dump) Then Return Nothing
                            k_report?.Report(New AvcProgressInfo("Scriere", k_selected.Count, k_selected.Count, String.Empty, "confirm tranzacția (COMMIT)", 0.99))
                            k_commitAttempted = True
                            k_tx.Commit()
                            k_report?.Report(New AvcProgressInfo("Scriere", k_selected.Count, k_selected.Count, String.Empty, "terminat", 1.0))
                            k_dump.WriteFinal(True, k_written.Select(Function(w) $"{w.Table}: {w.Rows} rânduri"), Nothing)
                        Catch ex As OperationCanceledException
                            k_tx.Rollback()
                            k_dump.WriteFinal(False, {"Migrare oprită. Rollback confirmat."}, Nothing)
                            Return Nothing
                        Catch ex As Exception
                            Try
                                k_tx.Rollback()
                            Catch rollbackEx As Exception
                                k_dump.WriteComment("_outcome", "Rezultat necunoscut: rollback neconfirmat. Verificați serverul înainte de reluare.")
                                k_dump.FlushAll()
                                Throw New AggregateException("Rezultatul tranzacției nu poate fi confirmat. Verificați serverul înainte de reluare.", ex, rollbackEx)
                            End Try
                            ' A COMMIT that was sent but not acknowledged may have been applied.
                            If k_commitAttempted Then
                                k_dump.WriteComment("_outcome", "COMMIT neconfirmat. Verificați tabelele pe server înainte de reluare.")
                                k_dump.FlushAll()
                                Throw New InvalidOperationException("Confirmarea COMMIT nu a fost primită. Verificați serverul înainte de reluare.", ex)
                            End If
                            k_dump.WriteFinal(False, {"Rollback confirmat."}, ex)
                            Throw
                        End Try
                    End Using
                End Using
            End Using
            Return k_written
        Catch ex As Exception
            GlobalErrorLog.Write("AvcRunner.Run", ex)
            Throw
        Finally
            k_context.OnTick = Nothing
        End Try
    End Function

    ' Slice ME01-40: every finding of a step remembers the step, for the window «Randuri cu probleme».
    Private Shared Sub AddForStep(k_context As AvcContext, k_report As VerificationReport, k_step As AvcStep, k_finding As Finding)
        k_context.FindingRows.SetStep(k_finding, k_step.Title)
        k_report.Add(k_finding)
    End Sub

    Private Shared Sub RequireTarget(k_context As AvcContext)
        If k_context.Server Is Nothing OrElse String.IsNullOrWhiteSpace(k_context.TargetDatabase) Then
            Throw New InvalidOperationException("Serverul și baza unității trebuie completate.")
        End If
    End Sub

    ''' <summary>The normal stop path: confirm the rollback instead of throwing a cancellation into the debugger.</summary>
    Private Shared Function RollbackIfStopped(k_tx As MySqlTransaction, k_cancel As CancellationToken, k_dump As SqlDumpWriter) As Boolean
        If Not k_cancel.IsCancellationRequested Then Return False
        k_tx.Rollback()
        k_dump.WriteFinal(False, {"Migrare oprită. Rollback confirmat."}, Nothing)
        Return True
    End Function

End Class
