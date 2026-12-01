Imports System.Globalization
Imports System.Threading
Imports KBot.Migrator
Imports MySqlConnector

' Slice AV19-04: a partner that has a supplier does not own accounts any more (operator, 01.12.2026). The accounts written on its row go
' to the supplier; an IBAN the supplier already has stays once, and the indicators that used the double row move to the one that stays.
Partial Friend NotInheritable Class AvcSupplierPrep

    Private NotInheritable Class OwnedAccount
        Public Property IdCont As Long
        Public Property Iban As String = String.Empty
        Public Property IdFurnizor As Long
        Public Property Who As String = String.Empty
    End Class

    Private Shared Sub MoveAccounts(k_context As AvcContext, k_cn As MySqlConnection, k_dump As SqlDumpWriter,
                                    k_outcome As AvcSupplierOutcome, k_progress As IProgress(Of String), k_cancel As CancellationToken)
        Using k_tx = k_cn.BeginTransaction()
            Dim k_accounts = ReadOwnedAccounts(k_context, k_cn, k_tx)
            If k_accounts.Count = 0 Then Return
            For Each k_account In k_accounts
                k_cancel.ThrowIfCancellationRequested()
                Dim k_values As New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"Old", k_account.IdCont}, {"IdFurnizor", k_account.IdFurnizor}, {"IBAN", k_account.Iban}}
                Dim k_kept As Long = Scalar(k_cn, k_tx,
                    "SELECT COALESCE(MAX(`IdCont`), 0) FROM `Parteneri_Conturi` WHERE `IdFurnizor` = @IdFurnizor AND `IBAN` = @IBAN", k_values)
                If k_kept > 0 Then
                    k_values("Kept") = k_kept
                    Dim k_moved As Integer = Execute(k_cn, k_tx, k_dump, "Parteneri_Angajamente_Indicatori",
                        "UPDATE `Parteneri_Angajamente_Indicatori` SET `IdCont` = @Kept WHERE `IdCont` = @Old", k_values)
                    Execute(k_cn, k_tx, k_dump, AvcPartnerAccounts.Table, "DELETE FROM `Parteneri_Conturi` WHERE `IdCont` = @Old", k_values)
                    k_outcome.AccountsMoved.Add($"{k_account.Who}: contul {k_account.Iban} era deja la furnizor; rândul dublu a fost șters" &
                                                If(k_moved > 0, $", {k_moved} indicatori au trecut pe cel rămas", String.Empty))
                Else
                    ' The supplier keeps at most one «implicit» account: a moved one gives its mark up when there is one already.
                    Execute(k_cn, k_tx, k_dump, AvcPartnerAccounts.Table,
                        "UPDATE `Parteneri_Conturi` c LEFT JOIN (SELECT DISTINCT `IdFurnizor` FROM `Parteneri_Conturi` " &
                        "WHERE `IdFurnizor` = @IdFurnizor AND `Implicit` = 1) d ON d.`IdFurnizor` = @IdFurnizor " &
                        "SET c.`Implicit` = IF(d.`IdFurnizor` IS NULL, c.`Implicit`, 0), c.`IdFurnizor` = @IdFurnizor, c.`IdPartener` = NULL " &
                        "WHERE c.`IdCont` = @Old", k_values)
                    k_outcome.AccountsMoved.Add($"{k_account.Who}: contul {k_account.Iban} a trecut la furnizor")
                End If
            Next
            AvcPartnerAccounts.MarkSingle(k_cn, k_tx, k_dump)
            k_dump.FlushAll()
            k_tx.Commit()
            k_progress.Report($"«{AvcPartnerAccounts.Table}»: {k_accounts.Count} conturi ale partenerilor cu furnizor au trecut la furnizor.")
        End Using
    End Sub

    Private Shared Function ReadOwnedAccounts(k_context As AvcContext, k_cn As MySqlConnection,
                                              k_transaction As MySqlTransaction) As List(Of OwnedAccount)
        Dim k_result As New List(Of OwnedAccount)()
        Using k_cmd As New MySqlCommand(
            "SELECT c.`IdCont`, c.`IBAN`, p.`IdFurnizor`, p.`IdUnitate`, p.`CodPartener`, p.`DenumirePartener` " &
            "FROM `Parteneri_Conturi` c JOIN `Parteneri` p ON p.`IdPartener` = c.`IdPartener` " &
            "WHERE p.`IdFurnizor` IS NOT NULL ORDER BY c.`IdCont`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    Dim k_unit As Integer = Convert.ToInt32(k_reader.GetValue(3), CultureInfo.InvariantCulture)
                    k_result.Add(New OwnedAccount() With {
                        .IdCont = Convert.ToInt64(k_reader.GetValue(0), CultureInfo.InvariantCulture),
                        .Iban = AvcSql.AsText(k_reader.GetValue(1)),
                        .IdFurnizor = Convert.ToInt64(k_reader.GetValue(2), CultureInfo.InvariantCulture),
                        .Who = $"unitatea {k_context.UnitLabel(k_unit)}, cod {AvcSql.AsText(k_reader.GetValue(4))} «{AvcSql.AsText(k_reader.GetValue(5))}»"})
                End While
            End Using
        End Using
        Return k_result
    End Function

    Private Shared Function Scalar(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_sql As String,
                                   k_values As Dictionary(Of String, Object)) As Long
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            For Each k_value In k_values
                k_cmd.Parameters.AddWithValue("@" & k_value.Key, k_value.Value)
            Next
            Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
        End Using
    End Function

    Private Shared Function Execute(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter, k_table As String,
                                    k_sql As String, k_values As Dictionary(Of String, Object)) As Integer
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            For Each k_value In k_values
                k_cmd.Parameters.AddWithValue("@" & k_value.Key, k_value.Value)
            Next
            k_dump.WriteStatement(k_table, AvcSql.RenderStatement(k_sql, k_values))
            Return k_cmd.ExecuteNonQuery()
        End Using
    End Function

End Class
