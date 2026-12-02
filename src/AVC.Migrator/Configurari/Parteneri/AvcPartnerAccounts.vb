Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' The account (Access <c>Parteneri.ContIBAN / Banca</c>) of a partner AVC.Migrator adds becomes a row of <c>Parteneri_Conturi</c>
''' (slice AV19-01). Owner (slice AV19-04): the partner's supplier; the partner row when it has none. A value that is not an IBAN blocks
''' and is named: nothing is skipped or corrected.
''' </summary>
Friend NotInheritable Class AvcPartnerAccounts

    Public Const Table As String = "Parteneri_Conturi"
    Public Const SqlFile As String = "sql/AV19_04_01_conturi_furnizor.sql"
    Public Shared ReadOnly TableColumns As String() = {"IdFurnizor", "IdPartener", "IBAN", "Banca", "Implicit"}

    Private Sub New()
    End Sub

    ''' <summary>True when the partner has an account that cannot be written.</summary>
    Public Shared Function IsBad(k_row As AvcPartnerRow) As Boolean
        If k_row Is Nothing Then Return False
        Dim k_iban As String = PartnerAccounts.Compact(k_row.ContIBAN)
        Return k_iban.Length > 0 AndAlso Not PartnerAccounts.IsIban(k_iban)
    End Function

    ''' <summary>One blocking finding for the partners to be added whose account is not an IBAN.</summary>
    Public Shared Sub AddBadFinding(k_findings As List(Of Finding), k_context As AvcContext, k_rows As IEnumerable(Of AvcPartnerRow))
        Dim k_bad As List(Of AvcPartnerRow) = k_rows.Where(AddressOf IsBad).ToList()
        If k_bad.Count = 0 Then Return
        k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Blocant, Table, "IBAN",
                           "parteneri de adăugat al căror cont nu este un IBAN; corectați-l în Access", k_bad.Count).
            WithDetail(String.Join(vbLf, k_bad.Select(Function(k_r) $"unitatea {k_context.UnitLabel(k_r.IdUnitate)}, cod {k_r.CodPartener} «{k_r.Denumire}»: «{k_r.ContIBAN}»"))),
            k_bad.Select(Function(k_r) k_r.SourceRow)))
    End Sub

    ''' <summary>
    ''' The account of a partner just added: <paramref name="k_idPartener"/> its key, <paramref name="k_idFurnizor"/> its supplier
    ''' (Nothing = none, the partner row owns the account). A missing bank name comes from characters 5-8 of the IBAN (the BIC list of
    ''' the common database). True when the partner has an account. Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                 k_dump As SqlDumpWriter, k_row As AvcPartnerRow, k_idPartener As Long, k_idFurnizor As Long?) As Boolean
        Try
            If k_row Is Nothing Then Return False
            Dim k_iban As String = PartnerAccounts.Compact(k_row.ContIBAN)
            If k_iban.Length = 0 Then Return False
            If Not PartnerAccounts.IsIban(k_iban) Then
                Throw New InvalidOperationException($"Contul «{k_row.ContIBAN}» al partenerului {k_row.CodPartener} nu este un IBAN. Verificați din nou.")
            End If
            Dim k_sql As String =
                $"INSERT INTO `{Table}` (`IdFurnizor`, `IdPartener`, `IBAN`, `Banca`) VALUES (@IdFurnizor, @IdPartener, @IBAN, " &
                $"COALESCE(@Banca, (SELECT `Banca` FROM {AvcSql.Quote(k_context.CommonDatabase)}.`BIC` WHERE `Cod` = SUBSTRING(@IBAN, 5, 4) LIMIT 1))) " &
                "ON DUPLICATE KEY UPDATE `IdCont` = `IdCont`"
            Dim k_values As New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                {"IdFurnizor", If(k_idFurnizor.HasValue, CObj(k_idFurnizor.Value), Nothing)},
                {"IdPartener", If(k_idFurnizor.HasValue, Nothing, CObj(k_idPartener))},
                {"IBAN", k_iban},
                {"Banca", If(String.IsNullOrWhiteSpace(k_row.Banca), Nothing, k_row.Banca.Trim())}}
            Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                For Each k_value In k_values
                    k_cmd.Parameters.AddWithValue("@" & k_value.Key, If(k_value.Value, DBNull.Value))
                Next
                k_dump.WriteStatement(Table, AvcSql.RenderStatement(k_sql, k_values))
                k_cmd.ExecuteNonQuery()
            End Using
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPartnerAccounts.Write", ex)
            Throw
        End Try
    End Function

    ''' <summary>An owner with exactly one account gets it as «implicit»; with several, none is chosen (the operator does).
    ''' Server I/O: logs and rethrows.</summary>
    Public Shared Sub MarkSingle(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter)
        Try
            Dim k_sql As String = $"UPDATE `{Table}` c JOIN (SELECT MIN(`IdCont`) AS `IdCont` FROM `{Table}` GROUP BY `IdFurnizor`, `IdOm`, `IdPartener` " &
                                  "HAVING COUNT(*) = 1 AND MAX(`Implicit`) = 0) u ON u.`IdCont` = c.`IdCont` SET c.`Implicit` = 1"
            Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                k_dump.WriteStatement(Table, k_sql)
                k_cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPartnerAccounts.MarkSingle", ex)
            Throw
        End Try
    End Sub

    ''' <summary>IdPartener -> the accounts it has in the target (its own and the ones of its supplier). Server I/O: logs and rethrows.</summary>
    Public Shared Function OfPartners(k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                      k_ids As IReadOnlyCollection(Of Long)) As Dictionary(Of Long, HashSet(Of String))
        Try
            Dim k_result As New Dictionary(Of Long, HashSet(Of String))()
            If k_ids.Count = 0 Then Return k_result
            Dim k_list As String = String.Join(",", k_ids.Select(Function(k_id) k_id.ToString(CultureInfo.InvariantCulture)))
            Using k_cmd As New MySqlCommand(
                    $"SELECT p.`IdPartener`, c.`IBAN` FROM `Parteneri` p JOIN `{Table}` c ON c.`IdPartener` = p.`IdPartener` " &
                    $"OR c.`IdFurnizor` = p.`IdFurnizor` OR c.`IdOm` = p.`IdOm` WHERE p.`IdPartener` IN ({k_list})", k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        Dim k_id As Long = Convert.ToInt64(k_reader.GetValue(0), CultureInfo.InvariantCulture)
                        Dim k_set As HashSet(Of String) = Nothing
                        If Not k_result.TryGetValue(k_id, k_set) Then
                            k_set = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                            k_result(k_id) = k_set
                        End If
                        k_set.Add(k_reader.GetString(1))
                    End While
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPartnerAccounts.OfPartners", ex)
            Throw
        End Try
    End Function

End Class
