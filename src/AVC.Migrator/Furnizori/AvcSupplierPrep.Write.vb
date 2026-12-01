Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports KBot.Migrator
Imports MySqlConnector

' Slice AV19-03: writing a planned run. Unlike the migration it is NOT one transaction: the server data first, then each ANAF request,
' then the links, each committed on its own, so what was received stays when ANAF stops answering (plan §6.1). Safe to run again.
Partial Friend NotInheritable Class AvcSupplierPrep

    ''' <summary>
    ''' Writes <paramref name="k_plan"/>. A failure (ANAF or the server) or a stop asked by the operator ends the run; it is returned in
    ''' <see cref="AvcSupplierOutcome.StopReason"/> together with what had been committed.
    ''' </summary>
    Public Shared Function Execute(k_context As AvcContext, k_plan As AvcSupplierPlan, k_progress As IProgress(Of String),
                                   k_report As IProgress(Of AvcProgressInfo), k_cancel As CancellationToken) As AvcSupplierOutcome
        Try
            Dim k_outcome As New AvcSupplierOutcome()
            Using k_dump As New SqlDumpWriter(k_context.JournalRoot, k_context.TargetDatabase, Sub(m) k_progress.Report(m))
                k_outcome.JournalFolder = k_dump.Folder
                k_progress.Report("Jurnal SQL: " & k_dump.Folder)
                k_dump.WriteInfo({
                    "Aplicație: AVC.Migrator — Pregătire furnizori",
                    "Bază: " & k_context.TargetDatabase & "; baza comună: " & k_context.CommonDatabase,
                    "Server: " & k_context.Server.Describe(),
                    "Unități: " & String.Join(", ", k_context.Units.Select(Function(u) $"{u.IdUnitate} {AvcContext.LabelOf(u, u.IdUnitate)}")),
                    "Fiecare lot are tranzacția lui: ce s-a confirmat rămâne, și când pasul se oprește."})
                Try
                    Using k_cn = k_context.Server.Open(k_context.TargetDatabase)
                        AvcSql.UseStrictMode(k_cn, Nothing)
                        WriteSynced(k_context, k_plan, k_cn, k_dump, k_outcome, k_progress, k_cancel)
                        AskAnaf(k_context, k_plan, k_cn, k_dump, k_outcome, k_progress, k_report, k_cancel)
                        Link(k_context, k_plan, k_cn, k_dump, k_outcome, k_progress, k_cancel)
                        MoveAccounts(k_context, k_cn, k_dump, k_outcome, k_progress, k_cancel)
                        For Each k_supplier In ReadSuppliers(k_context, k_cn, Nothing)
                            k_outcome.Suppliers(k_supplier.Key) = k_supplier.Value
                        Next
                    End Using
                Catch ex As OperationCanceledException When k_cancel.IsCancellationRequested
                    k_outcome.StopReason = "Oprit de operator."
                Catch ex As Exception
                    GlobalErrorLog.Write("AvcSupplierPrep.Execute", ex)
                    k_outcome.StopReason = ex.Message
                End Try
                ' «COMMIT» here is true for the batches listed; a batch that failed was rolled back.
                k_dump.WriteFinal(True, {
                    $"«Furnizori»: {k_outcome.InsertedFromSync} din sincronizarea de pe server, {k_outcome.InsertedFromAnaf} de la ANAF.",
                    $"«Parteneri».IdFurnizor: {k_outcome.Linked} rânduri.",
                    $"«Parteneri_Conturi»: {k_outcome.AccountsMoved.Count} conturi trecute la furnizor.",
                    If(k_outcome.Finished, "Pasul s-a terminat.",
                       "Pasul s-a OPRIT: " & k_outcome.StopReason & " Lotul în curs a fost anulat; cele confirmate înainte rămân.")}, Nothing)
            End Using
            Return k_outcome
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSupplierPrep.ExecuteRun", ex)
            Throw
        End Try
    End Function

    ' The suppliers already synchronised on the server, as they are (H3), in one transaction.
    Private Shared Sub WriteSynced(k_context As AvcContext, k_plan As AvcSupplierPlan, k_cn As MySqlConnection, k_dump As SqlDumpWriter,
                                   k_outcome As AvcSupplierOutcome, k_progress As IProgress(Of String), k_cancel As CancellationToken)
        If k_plan.FromSync.Count = 0 Then Return
        Dim k_count As Integer = 0
        Using k_tx = k_cn.BeginTransaction()
            For Each k_item In k_plan.FromSync
                k_cancel.ThrowIfCancellationRequested()
                If Insert(k_context, k_cn, k_tx, k_dump, k_item.Code, k_item.Name, k_item.Address, k_item.SyncedAt, Nothing) Then k_count += 1
            Next
            k_dump.FlushAll()
            k_tx.Commit()
        End Using
        k_outcome.InsertedFromSync = k_count
        k_progress.Report($"«Furnizori»: {k_count} adăugați din sincronizările de pe server.")
    End Sub

    ' The other codes, up to 100 per request, one second apart; each answer is committed before the next question.
    Private Shared Sub AskAnaf(k_context As AvcContext, k_plan As AvcSupplierPlan, k_cn As MySqlConnection, k_dump As SqlDumpWriter,
                               k_outcome As AvcSupplierOutcome, k_progress As IProgress(Of String),
                               k_report As IProgress(Of AvcProgressInfo), k_cancel As CancellationToken)
        Dim k_total As Integer = k_plan.ToAsk.Count
        For k_from As Integer = 0 To k_total - 1 Step AvcAnaf.ChunkSize
            k_cancel.ThrowIfCancellationRequested()
            If k_from > 0 AndAlso k_cancel.WaitHandle.WaitOne(AvcAnaf.PauseMs) Then k_cancel.ThrowIfCancellationRequested()
            Dim k_chunk = k_plan.ToAsk.Skip(k_from).Take(AvcAnaf.ChunkSize).ToList()
            k_report?.Report(New AvcProgressInfo("Furnizori", k_from \ AvcAnaf.ChunkSize + 1, (k_total + AvcAnaf.ChunkSize - 1) \ AvcAnaf.ChunkSize,
                                                 "ANAF", $"codurile {k_from + 1}-{k_from + k_chunk.Count} din {k_total}", k_from / k_total))
            Dim k_notFoundPage As Boolean = False
            Dim k_found As Dictionary(Of String, AvcAnafEntry)
            Try
                k_found = AvcAnaf.Ask(k_chunk, k_cancel, k_notFoundPage)
            Catch ex As OperationCanceledException When k_cancel.IsCancellationRequested
                Throw
            Catch ex As Exception
                GlobalErrorLog.Write("AvcSupplierPrep.AskAnaf", ex)
                Throw New InvalidOperationException("ANAF nu răspunde: " & ex.Message, ex)
            End Try
            If k_notFoundPage Then
                k_outcome.NotFoundPages += 1
                k_progress.Report($"ANAF a răspuns «404» la un grup de {k_chunk.Count} coduri: trecute ca negăsite.")
            End If
            Dim k_count As Integer = 0
            Using k_tx = k_cn.BeginTransaction()
                For Each k_code In k_chunk
                    Dim k_entry As AvcAnafEntry = Nothing
                    If Not k_found.TryGetValue(k_code, k_entry) Then
                        k_outcome.NotFound.Add(k_code)
                    ElseIf k_entry.Name.Length = 0 Then
                        k_outcome.Incomplete.Add(k_code)
                    ElseIf k_entry.Name.Length > MaxText OrElse k_entry.Address.Length > MaxText Then
                        k_outcome.TooLong.Add(k_code)
                    ElseIf Insert(k_context, k_cn, k_tx, k_dump, k_code, k_entry.Name, k_entry.Address, Nothing, k_entry.RawJson) Then
                        k_count += 1
                    End If
                Next
                k_dump.FlushAll()
                k_tx.Commit()
            End Using
            k_outcome.InsertedFromAnaf += k_count
            k_progress.Report($"ANAF: {k_from + k_chunk.Count} din {k_total} coduri întrebate; {k_outcome.InsertedFromAnaf} furnizori adăugați.")
        Next
    End Sub

    ' One supplier. A row that is already there (written meanwhile by somebody else) is left exactly as it is; True = inserted now.
    Private Shared Function Insert(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter,
                                   k_code As String, k_name As String, k_address As String, k_syncedAt As DateTime?, k_answer As String) As Boolean
        Dim k_values As New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
            {"CodFiscal", k_code}, {"Denumire", k_name}, {"Adresa", AvcSql.NullIfEmpty(k_address)},
            {"DataSincronizare", If(k_syncedAt.HasValue, CObj(k_syncedAt.Value), Nothing)}, {"RaspunsAnaf", AvcSql.NullIfEmpty(k_answer)}}
        ' No date given = the data are read from ANAF now.
        Dim k_sql As String =
            $"INSERT INTO {SuppliersName(k_context)} (`CodFiscal`, `Denumire`, `Adresa`, `DataSincronizare`, `RaspunsAnaf`) " &
            "VALUES (@CodFiscal, @Denumire, @Adresa, COALESCE(@DataSincronizare, NOW()), @RaspunsAnaf) " &
            "ON DUPLICATE KEY UPDATE `IdFurnizor` = `IdFurnizor`"
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            For Each k_value In k_values
                k_cmd.Parameters.AddWithValue("@" & k_value.Key, If(k_value.Value, DBNull.Value))
            Next
            k_dump.WriteStatement(Suppliers, AvcSql.RenderStatement(k_sql, k_values))
            k_cmd.ExecuteNonQuery()
            Return k_cmd.LastInsertedId > 0
        End Using
    End Function

    ' Parteneri.IdFurnizor on the rows of the chosen database, by tax code and nothing else; a supplier already set stays.
    Private Shared Sub Link(k_context As AvcContext, k_plan As AvcSupplierPlan, k_cn As MySqlConnection, k_dump As SqlDumpWriter,
                            k_outcome As AvcSupplierOutcome, k_progress As IProgress(Of String), k_cancel As CancellationToken)
        ' The candidates of the plan (type 1, not the unit's own code), so the rule is the same as the one that chose the codes.
        Dim k_candidates As New Dictionary(Of Long, String)()
        For Each k_row In k_plan.Rows
            If Not k_row.FromAccess AndAlso Not k_row.IdFurnizor.HasValue AndAlso k_row.Code.Length > 0 Then k_candidates(k_row.IdPartener) = k_row.RawCode
        Next
        If k_candidates.Count = 0 Then Return
        Dim k_count As Integer = 0
        Using k_tx = k_cn.BeginTransaction()
            Dim k_suppliers = ReadSuppliers(k_context, k_cn, k_tx)
            Const k_sql As String = "UPDATE `Parteneri` SET `IdFurnizor` = @IdFurnizor " &
                                    "WHERE `IdPartener` = @IdPartener AND `IdFurnizor` IS NULL AND TRIM(`CodFiscal`) = @CodFiscal"
            For Each k_candidate In k_candidates
                k_cancel.ThrowIfCancellationRequested()
                Dim k_supplier As AvcSupplier = Nothing
                If Not k_suppliers.TryGetValue(AvcTaxCode.Normalize(k_candidate.Value), k_supplier) Then Continue For
                Dim k_values As New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdFurnizor", k_supplier.IdFurnizor}, {"IdPartener", k_candidate.Key}, {"CodFiscal", k_candidate.Value}}
                Using k_cmd As New MySqlCommand(k_sql, k_cn, k_tx)
                    For Each k_value In k_values
                        k_cmd.Parameters.AddWithValue("@" & k_value.Key, k_value.Value)
                    Next
                    k_dump.WriteStatement(Partners, AvcSql.RenderStatement(k_sql, k_values))
                    k_count += k_cmd.ExecuteNonQuery()
                End Using
            Next
            k_dump.FlushAll()
            k_tx.Commit()
        End Using
        k_outcome.Linked = k_count
        k_progress.Report($"«Parteneri»: {k_count} rânduri au primit furnizorul.")
    End Sub

End Class
