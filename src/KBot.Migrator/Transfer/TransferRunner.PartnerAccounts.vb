Imports System.Globalization
Imports System.Threading
Imports MySqlConnector

' Slice AV19-01: the accounts of the partners (Parteneri_Conturi), written with the partners and with the supplier <->
' angajament links. Both writes are upserts on (owner, IBAN): an account already there is left as it is.
Partial Public Class TransferRunner

    ' The accounts of the partners just written (Access Parteneri.ContIBAN / Banca).
    Private Function WritePartnerAccounts(k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                          k_dump As SqlDumpWriter, k_cancel As CancellationToken) As TableOutcome
        Dim k_outcome As New TableOutcome(PartnerAccounts.Table)
        k_outcome.ColumnsWritten = PartnerAccounts.Columns.Length
        Dim k_rows = PartnerAccounts.Read(_request)
        k_outcome.RowsRead = k_rows.Count
        Dim k_unitCode = PartnerAccounts.UnitCode(_request, k_cn, k_transaction)

        For Each k_row In k_rows
            k_cancel.ThrowIfCancellationRequested()
            If Not PartnerAccounts.IsIban(k_row.Iban) Then
                ' The verifier blocks on this; a run never writes around it.
                Throw New InvalidOperationException($"Cont care nu este IBAN: {k_row}.")
            End If
            Dim k_code = PartnerAccounts.CodeOwner(k_row.CodFiscal, k_row.Tip, k_unitCode)
            Dim k_idPartener As Long? = Nothing
            If k_code.Length = 0 Then
                Using k_cmd As New MySqlCommand(
                        "SELECT `IdPartener` FROM `Parteneri` WHERE `IdUnitate` = @IdUnitate AND `CodPartener` = @CodPartener",
                        k_cn, k_transaction)
                    k_cmd.Parameters.AddWithValue("@IdUnitate", k_row.IdUnitate)
                    k_cmd.Parameters.AddWithValue("@CodPartener", k_row.CodPartener)
                    Dim k_found = k_cmd.ExecuteScalar()
                    If k_found Is Nothing Then
                        Throw New InvalidOperationException($"Partenerul contului nu a ajuns în «Parteneri»: {k_row}.")
                    End If
                    k_idPartener = Convert.ToInt64(k_found, CultureInfo.InvariantCulture)
                End Using
            End If
            PartnerAccounts.Ensure(k_cn, k_transaction, k_dump, _request.CommonDatabase, k_code, k_idPartener, k_row.Iban, k_row.Banca)
            k_outcome.RowsWritten += 1
        Next

        k_dump.FlushAll()
        Say(Describe(k_outcome))
        Return k_outcome
    End Function

End Class
