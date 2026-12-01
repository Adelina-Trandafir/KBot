Imports System.Globalization
Imports KBot.Common
Imports KBot.Migrator
Imports MySqlConnector

''' <summary>
''' Slice AV19-03: «Pregatire furnizori», the step run BEFORE the migration (plan <c>PLAN_FURNIZORI.md</c> §6.1). It fills
''' <c>AVACONT_COMUN.Furnizori</c> and puts <c>Parteneri.IdFurnizor</c> on the rows of the chosen database. This part reads and plans;
''' the writing is in <c>AvcSupplierPrep.Write.vb</c>.
''' </summary>
''' <remarks>
''' One run works on the chosen DC (operator, 01.12.2026): its <c>Parteneri</c> and the Access files of the ticked units. The ANAF marks
''' (<c>Parteneri_Anaf</c>) are read from every database of <c>AVACONT_COMUN.Unitati</c>, so that the newest synchronisation wins.
''' </remarks>
Partial Friend NotInheritable Class AvcSupplierPrep

    Private Const Suppliers As String = "Furnizori"
    Private Const Partners As String = "Parteneri"
    Private Const SyncMarks As String = "Parteneri_Anaf"
    Private Const SupplierType As String = "1"
    Private Const MaxText As Integer = 255
    Private Const ScriptHint As String = "Rulați sql/AV19_02_01_comun.sql pe AVACONT_COMUN, apoi sql/AV19_02_02_sursa.sql pe AVACONT_SURSA și «Sincronizare»."

    Private Sub New()
    End Sub

    ''' <summary>Reads Access and the server and says what a run would do. Writes nothing. I/O: logs and rethrows.</summary>
    Public Shared Function Plan(k_context As AvcContext, k_progress As IProgress(Of AvcProgressInfo)) As AvcSupplierPlan
        Try
            Dim k_noFile = k_context.Units.Where(Function(k_u) Not k_u.HasUnitFile).ToList()
            If k_noFile.Count > 0 Then
                Throw New InvalidOperationException("Unități fără fișier de nomenclatoare pe acest disc: " &
                    String.Join(", ", k_noFile.Select(Function(k_u) AvcContext.LabelOf(k_u, k_u.IdUnitate))) & ".")
            End If
            AvcUnitCodes.ReadSource(k_context)
            Dim k_codeProblem As String = AvcUnitCodes.Problem(k_context)
            If k_codeProblem.Length > 0 Then Throw New InvalidOperationException(k_codeProblem)

            Dim k_plan As New AvcSupplierPlan()
            k_progress?.Report(New AvcProgressInfo("Furnizori", 1, 3, "Fișierele Access", "partenerii unităților bifate", 0.05))
            Dim k_access = AvcOperatiiReader.ReadAllPartners(k_context).Values.ToList()
            For Each k_unit In k_context.Units
                If Not k_access.Any(Function(k_r) k_r.IdUnitate = k_unit.IdUnitate) Then
                    k_plan.UnitsWithoutPartners.Add(k_context.UnitLabel(k_unit.IdUnitate))
                End If
            Next

            k_progress?.Report(New AvcProgressInfo("Furnizori", 2, 3, "Serverul", "partenerii și furnizorii", 0.35))
            Using k_cn = k_context.Server.Open(k_context.TargetDatabase)
                RequireStructure(k_context, k_cn)
                Dim k_units = ReadUnitCodes(k_context, k_cn)
                Dim k_own = AvcSupplierLink.OwnCodes(k_context, OwnCodeOf(k_units, k_context.TargetDatabase))

                For Each k_row In ReadServerRows(k_cn, Nothing)
                    AddCandidate(k_plan, k_row.Row, k_row.Tip, k_own)
                Next
                For Each k_item In k_access
                    AddCandidate(k_plan, New AvcSupplierRow() With {
                        .FromAccess = True, .IdUnitate = k_item.IdUnitate, .CodPartener = k_item.CodPartener,
                        .Name = k_item.Denumire, .RawCode = k_item.CodFiscal}, k_item.Tip, k_own)
                Next
                k_plan.Codes.AddRange(k_plan.Rows.Where(Function(k_r) k_r.Code.Length > 0).Select(Function(k_r) k_r.Code).
                                      Distinct(StringComparer.Ordinal).OrderBy(Function(k_c) k_c, StringComparer.Ordinal))

                k_progress?.Report(New AvcProgressInfo("Furnizori", 3, 3, "Sincronizări ANAF de pe server", String.Empty, 0.6))
                Dim k_existing = ReadSuppliers(k_context, k_cn, Nothing)
                Dim k_synced = ReadSynced(k_cn, k_units, k_plan)
                For Each k_code In k_plan.Codes
                    Dim k_found As AvcSyncedSupplier = Nothing
                    If k_existing.ContainsKey(k_code) Then
                        k_plan.ExistingCount += 1
                    ElseIf k_synced.TryGetValue(k_code, k_found) Then
                        k_plan.FromSync.Add(k_found)
                    Else
                        k_plan.ToAsk.Add(k_code)
                    End If
                Next
            End Using
            k_progress?.Report(New AvcProgressInfo("Furnizori", 3, 3, String.Empty, "citire încheiată", 1.0))
            Return k_plan
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSupplierPrep.Plan", ex)
            Throw
        End Try
    End Function

    ' Only a partner of type 1 that is not the unit itself can be a supplier (plan §4).
    Private Shared Sub AddCandidate(k_plan As AvcSupplierPlan, k_row As AvcSupplierRow, k_tip As String, k_own As HashSet(Of String))
        If k_tip <> SupplierType Then
            k_plan.OtherTypeRows += 1
            Return
        End If
        If k_own.Contains(AvcSupplierLink.Digits(k_row.RawCode)) Then
            k_plan.UnitCodeRows += 1
            Return
        End If
        k_row.Code = AvcTaxCode.Normalize(k_row.RawCode)
        k_plan.Rows.Add(k_row)
    End Sub

    Private Shared Sub RequireStructure(k_context As AvcContext, k_cn As MySqlConnection)
        Dim k_common As String = k_context.CommonDatabase
        Dim k_db As String = k_context.TargetDatabase
        Dim k_missing = AvcSql.MissingColumns(k_cn, k_common, Suppliers,
            {"IdFurnizor", "CodFiscal", "Denumire", "Adresa", "DataSincronizare", "RaspunsAnaf"})
        If k_missing.Count > 0 Then
            Throw New InvalidOperationException($"Tabelul «{Suppliers}» din «{k_common}» lipsește sau nu are coloanele: {String.Join(", ", k_missing)}. {ScriptHint}")
        End If
        If AvcSql.MissingColumns(k_cn, k_db, Partners, {"IdFurnizor"}).Count > 0 Then
            Throw New InvalidOperationException($"«{Partners}» din «{k_db}» nu are coloana «IdFurnizor». {ScriptHint}")
        End If
        ' Slice AV19-04: the accounts move to the supplier, so their table must already have it as an owner.
        Dim k_problem As String = AvcSupplierLink.StructureProblem(k_context, k_cn)
        If k_problem.Length > 0 Then Throw New InvalidOperationException(k_problem)
        If Not AvcSql.TableExists(k_cn, k_db, SyncMarks) Then
            Throw New InvalidOperationException($"Tabelul «{SyncMarks}» lipsește din «{k_db}» (sql/0093_02_Parteneri_Anaf.sql).")
        End If
    End Sub

    ' Every database of the units with its own tax code: Unitati_Date.CodFiscal, else Unitati.CF.
    Private Shared Function ReadUnitCodes(k_context As AvcContext, k_cn As MySqlConnection) As List(Of (Database As String, Code As String))
        Dim k_common As String = AvcSql.Quote(k_context.CommonDatabase)
        Dim k_result As New List(Of (Database As String, Code As String))()
        Using k_cmd As New MySqlCommand(
            $"SELECT u.`DC`, COALESCE(NULLIF(TRIM(d.`CodFiscal`), ''), u.`CF`) FROM {k_common}.`Unitati` u " &
            $"LEFT JOIN {k_common}.`Unitati_Date` d ON d.`DC` = u.`DC` ORDER BY u.`DC`", k_cn)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Add((AvcSql.AsText(k_reader.GetValue(0)), AvcSql.AsText(k_reader.GetValue(1))))
                End While
            End Using
        End Using
        Return k_result
    End Function

    Private Shared Function OwnCodeOf(k_units As List(Of (Database As String, Code As String)), k_database As String) As String
        Return k_units.Where(Function(k_u) String.Equals(k_u.Database, k_database, StringComparison.OrdinalIgnoreCase)).
            Select(Function(k_u) k_u.Code).FirstOrDefault()
    End Function

    ' The partners of the chosen database (the connection's own).
    Private Shared Function ReadServerRows(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As List(Of (Row As AvcSupplierRow, Tip As String))
        Dim k_result As New List(Of (Row As AvcSupplierRow, Tip As String))()
        Using k_cmd As New MySqlCommand(
            "SELECT `IdPartener`, `IdUnitate`, `CodPartener`, `DenumirePartener`, `CodFiscal`, `Tip`, `IdFurnizor` FROM `Parteneri` " &
            "ORDER BY `IdUnitate`, `CodPartener`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    Dim k_row As New AvcSupplierRow() With {
                        .IdPartener = Convert.ToInt64(k_reader.GetValue(0), CultureInfo.InvariantCulture),
                        .IdUnitate = Convert.ToInt32(k_reader.GetValue(1), CultureInfo.InvariantCulture),
                        .CodPartener = AvcSql.AsText(k_reader.GetValue(2)),
                        .Name = AvcSql.AsText(k_reader.GetValue(3)),
                        .RawCode = AvcSql.AsText(k_reader.GetValue(4))}
                    If Not k_reader.IsDBNull(6) Then k_row.IdFurnizor = Convert.ToInt64(k_reader.GetValue(6), CultureInfo.InvariantCulture)
                    k_result.Add((k_row, AvcSql.AsText(k_reader.GetValue(5))))
                End While
            End Using
        End Using
        Return k_result
    End Function

    ' All of AVACONT_COMUN.Furnizori, by code.
    Private Shared Function ReadSuppliers(k_context As AvcContext, k_cn As MySqlConnection,
                                          k_transaction As MySqlTransaction) As Dictionary(Of String, AvcSupplier)
        Dim k_result As New Dictionary(Of String, AvcSupplier)(StringComparer.Ordinal)
        Using k_cmd As New MySqlCommand(
            $"SELECT `IdFurnizor`, `CodFiscal`, `Denumire` FROM {SuppliersName(k_context)}", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    Dim k_supplier As New AvcSupplier() With {
                        .IdFurnizor = Convert.ToInt64(k_reader.GetValue(0), CultureInfo.InvariantCulture),
                        .Code = AvcSql.AsText(k_reader.GetValue(1)),
                        .Name = AvcSql.AsText(k_reader.GetValue(2))}
                    k_result(k_supplier.Code) = k_supplier
                End While
            End Using
        End Using
        Return k_result
    End Function

    Private Shared Function SuppliersName(k_context As AvcContext) As String
        Return AvcSql.Quote(k_context.CommonDatabase) & "." & AvcSql.Quote(Suppliers)
    End Function

    ' The newest synchronised data of each code, over every unit database that has the two tables (H3, H18). A row that carries its own
    ' unit's code, an internal partner (Tip 2) and a scholarship beneficiary (Tip 3) are not suppliers.
    Private Shared Function ReadSynced(k_cn As MySqlConnection, k_units As List(Of (Database As String, Code As String)),
                                       k_plan As AvcSupplierPlan) As Dictionary(Of String, AvcSyncedSupplier)
        Dim k_with As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Using k_cmd As New MySqlCommand(
            "SELECT TABLE_SCHEMA FROM information_schema.TABLES WHERE TABLE_NAME IN (@partners, @marks) " &
            "GROUP BY TABLE_SCHEMA HAVING COUNT(*) = 2", k_cn)
            k_cmd.Parameters.AddWithValue("@partners", Partners)
            k_cmd.Parameters.AddWithValue("@marks", SyncMarks)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_with.Add(AvcSql.AsText(k_reader.GetValue(0)))
                End While
            End Using
        End Using

        Dim k_result As New Dictionary(Of String, AvcSyncedSupplier)(StringComparer.Ordinal)
        For Each k_unit In k_units
            If Not k_with.Contains(k_unit.Database) Then Continue For
            k_plan.SyncDatabases.Add(k_unit.Database)
            Dim k_db As String = AvcSql.Quote(k_unit.Database)
            Dim k_own As String = AvcSupplierLink.Digits(k_unit.Code)
            Using k_cmd As New MySqlCommand(
                $"SELECT p.`CodFiscal`, p.`Tip`, p.`DenumirePartener`, p.`Adresa`, a.`DataSincronizare` FROM {k_db}.`Parteneri_Anaf` a " &
                $"JOIN {k_db}.`Parteneri` p ON p.`IdPartener` = a.`IdPartener` ORDER BY a.`DataSincronizare`, p.`IdPartener`", k_cn)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        Dim k_tip As String = AvcSql.AsText(k_reader.GetValue(1))
                        If k_tip = "2" OrElse k_tip = "3" Then Continue While
                        Dim k_raw As String = AvcSql.AsText(k_reader.GetValue(0))
                        If k_own.Length > 0 AndAlso String.Equals(AvcSupplierLink.Digits(k_raw), k_own, StringComparison.Ordinal) Then Continue While
                        Dim k_code As String = AvcTaxCode.Normalize(k_raw)
                        Dim k_name As String = AvcSql.AsText(k_reader.GetValue(2))
                        If k_code.Length = 0 OrElse k_name.Length = 0 Then Continue While
                        Dim k_at As DateTime = Convert.ToDateTime(k_reader.GetValue(4), CultureInfo.InvariantCulture)
                        Dim k_old As AvcSyncedSupplier = Nothing
                        If k_result.TryGetValue(k_code, k_old) AndAlso k_old.SyncedAt >= k_at Then Continue While
                        k_result(k_code) = New AvcSyncedSupplier() With {
                            .Code = k_code, .Name = k_name, .Address = AvcSql.AsText(k_reader.GetValue(3)),
                            .SyncedAt = k_at, .Database = k_unit.Database}
                    End While
                End Using
            End Using
        Next
        Return k_result
    End Function

End Class
