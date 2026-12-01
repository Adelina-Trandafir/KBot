Imports System.Data
Imports System.Threading
Imports KBot.Common
Imports KBot.Migrator
Imports MySqlConnector

''' <summary>How many rows a cleanup deleted, and where its SQL journal is.</summary>
Friend NotInheritable Class AvcCleanupOutcome
    Public Property Partners As Integer
    Public Property Links As Integer
    Public Property JournalFolder As String = String.Empty
End Class

' Slice AV19-04: the delete of «Curatare parteneri», in ONE transaction.
Partial Friend NotInheritable Class AvcPartnerCleanup

    ''' <summary>
    ''' Deletes what <paramref name="k_shown"/> listed and the server still agrees with: the lists are read again inside the transaction
    ''' (serializable, so nothing starts pointing at a row meanwhile), and a row that was not shown is never deleted. Nothing = stopped by
    ''' the operator before COMMIT. Any failure rolls everything back and is rethrown.
    ''' </summary>
    Public Shared Function Execute(k_context As AvcContext, k_shown As AvcCleanupPlan, k_progress As IProgress(Of String),
                                   k_cancel As CancellationToken) As AvcCleanupOutcome
        Try
            Dim k_outcome As New AvcCleanupOutcome()
            Dim k_partnerIds As New HashSet(Of Long)(k_shown.ToDelete.Select(Function(k_p) k_p.IdPartener))
            Dim k_linkIds As New HashSet(Of Long)(k_shown.Links.Select(Function(k_l) k_l.IdLegAng))
            Using k_dump As New SqlDumpWriter(k_context.JournalRoot, k_context.TargetDatabase, Sub(m) k_progress.Report(m))
                k_outcome.JournalFolder = k_dump.Folder
                k_progress.Report("Jurnal SQL: " & k_dump.Folder)
                k_dump.WriteInfo({
                    "Aplicație: AVC.Migrator — Curățare parteneri",
                    "Bază: " & k_context.TargetDatabase,
                    "Server: " & k_context.Server.Describe(),
                    "Unități: " & String.Join(", ", k_context.Units.Select(Function(u) $"{u.IdUnitate} {AvcContext.LabelOf(u, u.IdUnitate)}"))})
                Using k_cn = k_context.Server.Open(k_context.TargetDatabase)
                    Using k_tx = k_cn.BeginTransaction(IsolationLevel.Serializable)
                        Try
                            Dim k_now = Read(k_context, k_cn, k_tx)
                            ' The links first: their indicators point at accounts that go with the partners.
                            For Each k_link In k_now.Links.Where(Function(k_l) k_linkIds.Contains(k_l.IdLegAng))
                                k_cancel.ThrowIfCancellationRequested()
                                k_dump.WriteComment(Links, AvcCleanupReport.Describe(k_link))
                                k_outcome.Links += DeleteRow(k_cn, k_tx, k_dump, Links, "IdLegAng", k_link.IdLegAng)
                            Next
                            For Each k_partner In k_now.ToDelete.Where(Function(k_p) k_partnerIds.Contains(k_p.IdPartener))
                                k_cancel.ThrowIfCancellationRequested()
                                k_dump.WriteComment("Parteneri", AvcCleanupReport.Describe(k_context, k_partner))
                                k_outcome.Partners += DeleteRow(k_cn, k_tx, k_dump, "Parteneri", "IdPartener", k_partner.IdPartener)
                            Next
                            k_cancel.ThrowIfCancellationRequested()
                            k_tx.Commit()
                        Catch ex As OperationCanceledException
                            k_tx.Rollback()
                            k_dump.WriteFinal(False, {"Curățare oprită. Rollback confirmat."}, Nothing)
                            Return Nothing
                        Catch ex As Exception
                            k_dump.WriteFinal(False, {"Curățare nereușită; tranzacția nu a fost confirmată."}, ex)
                            Throw
                        End Try
                    End Using
                End Using
                k_dump.WriteFinal(True, {$"«Parteneri»: {k_outcome.Partners} coduri șterse.", $"«{Links}»: {k_outcome.Links} legături șterse."}, Nothing)
            End Using
            Return k_outcome
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPartnerCleanup.Execute", ex)
            Throw
        End Try
    End Function

    Private Shared Function DeleteRow(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter,
                                      k_table As String, k_keyColumn As String, k_id As Long) As Integer
        Dim k_sql As String = $"DELETE FROM {AvcSql.Quote(k_table)} WHERE {AvcSql.Quote(k_keyColumn)} = @Id"
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            k_cmd.Parameters.AddWithValue("@Id", k_id)
            k_dump.WriteStatement(k_table, AvcSql.RenderStatement(k_sql, New Dictionary(Of String, Object) From {{"Id", k_id}}))
            Return k_cmd.ExecuteNonQuery()
        End Using
    End Function

End Class
