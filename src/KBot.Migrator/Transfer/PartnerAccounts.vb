Imports System.Text.RegularExpressions
Imports KBot.Common
Imports MySqlConnector

''' <summary>The account of one partner of a unit's Access file, as it will be written.</summary>
Friend NotInheritable Class PartnerAccountRow

    Public Property IdUnitate As Integer
    Public Property CodPartener As String = String.Empty
    Public Property Denumire As String = String.Empty
    Public Property CodFiscal As String = String.Empty
    Public Property Tip As String = String.Empty
    ''' <summary>The account as Access holds it.</summary>
    Public Property ContAccess As String = String.Empty
    ''' <summary>The same account without spaces, in capitals.</summary>
    Public Property Iban As String = String.Empty
    Public Property Banca As String = String.Empty

    Public Overrides Function ToString() As String
        Return $"unitatea {IdUnitate}, «{CodPartener}» {Denumire}: «{ContAccess}»"
    End Function

End Class

''' <summary>
''' Slice AV19-01: the bank accounts. Access <c>Parteneri.ContIBAN / Banca</c> and <c>ParteneriAng.ContBanca</c> become rows
''' of <c>Parteneri_Conturi</c>; the owner of an account is the partner's normalized CodFiscal, or the partner row itself when
''' it is internal (Tip 2, or the unit's own code) or has no code. The same rules as PYTHON/utils/partner_accounts.py and
''' sql/AV19_01_02_mutare_conturi.sql. A value that is not an IBAN blocks (nothing is skipped or corrected).
''' Public: AVC.Migrator writes the accounts of the partners it adds through the same <see cref="Ensure"/>.
''' </summary>
Public NotInheritable Class PartnerAccounts

    Public Const Table As String = "Parteneri_Conturi"
    Public Const SqlFile As String = "sql/AV19_01_01_sursa.sql"

    ''' <summary>The columns the upsert of an account names.</summary>
    Friend Shared ReadOnly Columns As String() = {"CodFiscal", "IdPartener", "IBAN", "Banca"}

    Private Shared ReadOnly IbanShape As New Regex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$", RegexOptions.CultureInvariant)

    Private Sub New()
    End Sub

    Public Shared Function Compact(k_text As String) As String
        Return New String(If(k_text, String.Empty).Where(Function(k_ch) Not Char.IsWhiteSpace(k_ch)).ToArray()).ToUpperInvariant()
    End Function

    Public Shared Function IsIban(k_compact As String) As Boolean
        Return IbanShape.IsMatch(If(k_compact, String.Empty))
    End Function

    ''' <summary>Every partner with an account, in the ticked units' Access files. Access I/O: logs and rethrows.</summary>
    Friend Shared Function Read(k_request As TransferRequest) As List(Of PartnerAccountRow)
        Try
            Dim k_rows As New List(Of PartnerAccountRow)()
            For Each k_unit In k_request.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_request.UnitFilePassword)
                    Dim k_table = AccessSchema.ResolveTableName(k_cn, "Parteneri")
                    If k_table Is Nothing Then Continue For
                    Using k_reader = AccessSchema.OpenReader(k_cn, k_table)
                        While k_reader.Read()
                            Dim k_account = Verifier.AsText(k_reader.ValueOrMissing("ContIBAN")).Trim()
                            If Compact(k_account).Length = 0 Then Continue While
                            k_rows.Add(New PartnerAccountRow() With {
                                .IdUnitate = k_unit.IdUnitate,
                                .CodPartener = Verifier.AsText(k_reader.ValueOrMissing("CodPartener")),
                                .Denumire = Verifier.AsText(k_reader.ValueOrMissing("DenumirePartener")).Trim(),
                                .CodFiscal = Verifier.AsText(k_reader.ValueOrMissing("CodFiscal")),
                                .Tip = Verifier.AsText(k_reader.ValueOrMissing("Tip")).Trim(),
                                .ContAccess = k_account,
                                .Iban = Compact(k_account),
                                .Banca = Verifier.AsText(k_reader.ValueOrMissing("Banca")).Trim()})
                        End While
                    End Using
                End Using
            Next
            Return k_rows
        Catch ex As Exception
            GlobalErrorLog.Write("PartnerAccounts.Read", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' The unit's own code, normalized: <c>Unitati_Date.CodFiscal</c>, else <c>Unitati.CF</c> (common database), else the one the
    ''' run uses (registry or typed). MariaDB I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function UnitCode(k_request As TransferRequest, k_cn As MySqlConnection,
                                    k_transaction As MySqlTransaction) As String
        Try
            Dim k_common = TargetServer.Quote(k_request.CommonDatabase)
            For Each k_sql In {$"SELECT `CodFiscal` FROM {k_common}.`Unitati_Date` WHERE `DC` = @DC",
                               $"SELECT `CF` FROM {k_common}.`Unitati` WHERE `DC` = @DC"}
                Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                    k_cmd.Parameters.AddWithValue("@DC", k_request.TargetDatabase)
                    Dim k_code = EfCui.Normalize(Verifier.AsText(k_cmd.ExecuteScalar()))
                    If k_code.Length > 0 Then Return k_code
                End Using
            Next
            Return EfCui.Normalize(k_request.ResolvedCodFiscal())
        Catch ex As Exception
            GlobalErrorLog.Write("PartnerAccounts.UnitCode", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Writes one account (exactly one of the two owners: <paramref name="k_codFiscal"/>, else <paramref name="k_idPartener"/>)
    ''' unless the owner already has it, and returns its key. A missing bank name comes from characters 5-8 of the IBAN (the
    ''' BIC list of the common database). The «implicit» marks are not touched (see <see cref="MarkSingle"/>). MariaDB I/O:
    ''' logs and rethrows.
    ''' </summary>
    Public Shared Function Ensure(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter,
                                  k_commonDatabase As String, k_codFiscal As String, k_idPartener As Long?,
                                  k_iban As String, k_banca As String) As Long
        Try
            Dim k_table = TargetServer.Quote(Table)
            Dim k_sql = $"INSERT INTO {k_table} (`CodFiscal`, `IdPartener`, `IBAN`, `Banca`) " &
                        "VALUES (@CodFiscal, @IdPartener, @IBAN, COALESCE(@Banca, (SELECT `Banca` FROM " &
                        $"{TargetServer.Quote(k_commonDatabase)}.`BIC` WHERE `Cod` = SUBSTRING(@IBAN, 5, 4) LIMIT 1))) " &
                        "ON DUPLICATE KEY UPDATE `IdCont` = LAST_INSERT_ID(`IdCont`)"
            Dim k_byCode = Not String.IsNullOrEmpty(k_codFiscal)
            Dim k_values As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase) From {
                {"CodFiscal", If(k_byCode, CObj(k_codFiscal), DBNull.Value)},
                {"IdPartener", If(k_byCode, CObj(DBNull.Value), k_idPartener.Value)},
                {"IBAN", k_iban},
                {"Banca", If(String.IsNullOrWhiteSpace(k_banca), CObj(DBNull.Value), k_banca.Trim())}}
            Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                Dim k_text = k_sql
                For Each k_column In Columns
                    k_cmd.Parameters.AddWithValue("@" & k_column, k_values(k_column))
                    k_text = k_text.Replace("@" & k_column, ValueConverter.ToLiteral(k_values(k_column)))
                Next
                k_dump.WriteStatement(Table, k_text)
                k_cmd.ExecuteNonQuery()
                If k_cmd.LastInsertedId > 0 Then Return k_cmd.LastInsertedId
            End Using
            Dim k_owner = If(k_byCode, "`CodFiscal` = @Owner", "`IdPartener` = @Owner")
            Using k_lookup As New MySqlCommand($"SELECT `IdCont` FROM {k_table} WHERE {k_owner} AND `IBAN` = @IBAN",
                                               k_cn, k_transaction)
                k_lookup.Parameters.AddWithValue("@Owner", If(k_byCode, CObj(k_codFiscal), k_idPartener.Value))
                k_lookup.Parameters.AddWithValue("@IBAN", k_iban)
                Return Convert.ToInt64(k_lookup.ExecuteScalar(), Globalization.CultureInfo.InvariantCulture)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("PartnerAccounts.Ensure", ex)
            Throw
        End Try
    End Function

    ''' <summary>An owner with exactly one account gets it as «implicit»; with several, none is chosen (the operator does).
    ''' MariaDB I/O: logs and rethrows.</summary>
    Public Shared Sub MarkSingle(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter)
        Try
            Dim k_table = TargetServer.Quote(Table)
            Dim k_sql = $"UPDATE {k_table} c JOIN (SELECT MIN(`IdCont`) AS `IdCont` FROM {k_table} GROUP BY `CodFiscal`, `IdPartener` " &
                        "HAVING COUNT(*) = 1 AND MAX(`Implicit`) = 0) u ON u.`IdCont` = c.`IdCont` SET c.`Implicit` = 1"
            Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                k_dump.WriteStatement(Table, k_sql)
                k_cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("PartnerAccounts.MarkSingle", ex)
            Throw
        End Try
    End Sub

    ''' <summary>The fiscal code that owns the accounts of such a partner, or "" when the partner row itself owns them.</summary>
    Public Shared Function CodeOwner(k_codFiscal As String, k_tip As String, k_unitCode As String) As String
        Dim k_code = EfCui.Normalize(k_codFiscal)
        If k_code.Length = 0 OrElse String.Equals(If(k_tip, String.Empty).Trim(), "2", StringComparison.Ordinal) OrElse
           String.Equals(k_code, k_unitCode, StringComparison.OrdinalIgnoreCase) Then Return String.Empty
        Return k_code
    End Function

End Class
