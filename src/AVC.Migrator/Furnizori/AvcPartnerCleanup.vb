Imports System.Globalization
Imports KBot.Common
Imports KBot.Migrator
Imports MySqlConnector

''' <summary>One partner of the server that no Access file of its unit uses.</summary>
Friend NotInheritable Class AvcCleanupPartner
    Public Property IdPartener As Long
    Public Property IdUnitate As Integer
    Public Property Code As String = String.Empty
    Public Property Name As String = String.Empty
    Public Property TaxCode As String = String.Empty
    ''' <summary>The tables of the server that point at it; a partner with any is kept.</summary>
    Public ReadOnly Property KeptBy As New SortedSet(Of String)(StringComparer.OrdinalIgnoreCase)
    ''' <summary>Its own data that goes with it (ANAF mark, accounts, old codes).</summary>
    Public ReadOnly Property Extras As New List(Of String)()
End Class

''' <summary>One link of an angajament (<c>Parteneri_Angajamente</c>) whose fiscal code has no supplier.</summary>
Friend NotInheritable Class AvcCleanupLink
    Public Property IdLegAng As Long
    Public Property TaxCode As String = String.Empty
    Public Property CodAng As String = String.Empty
    ''' <summary>The partner names that carry the code in this database.</summary>
    Public Property Names As String = String.Empty
    ''' <summary>Its indicator rows, with the account of each.</summary>
    Public ReadOnly Property Indicators As New List(Of String)()
    Public Property Accounts As Integer
End Class

''' <summary>What «Curatare parteneri» found.</summary>
Friend NotInheritable Class AvcCleanupPlan
    Public ReadOnly Property ToDelete As New List(Of AvcCleanupPartner)()
    Public ReadOnly Property Kept As New List(Of AvcCleanupPartner)()
    Public ReadOnly Property Links As New List(Of AvcCleanupLink)()
End Class

''' <summary>
''' Slice AV19-04: «Curatare parteneri» (plan <c>PLAN_FURNIZORI.md</c> §6.3, H7, H26). Two lists, shown before anything is deleted:
''' the partners of the ticked units that Access does not use and no row of the server points at; and the angajament links whose fiscal
''' code has no supplier (with the accounts on their indicators). This part reads; <c>AvcPartnerCleanup.Delete.vb</c> deletes.
''' </summary>
''' <remarks>
''' The partner's own data does not keep it (operator, 01.12.2026): <c>Parteneri_Anaf</c>, <c>Parteneri_Conturi</c> and the unused
''' <c>Parteneri_Coduri</c> go with it. Every other foreign key to <c>Parteneri</c> keeps it, and so do the columns without one:
''' <c>VC_FACTURI.PARTENER_ID</c>, <c>EF_FurnizorPartener.IdPartener</c> and <c>FX_Extrase.CodPartener</c>.
''' </remarks>
Partial Friend NotInheritable Class AvcPartnerCleanup

    Private Shared ReadOnly OwnData As String() = {"Parteneri_Anaf", "Parteneri_Conturi", "Parteneri_Coduri"}
    Private Const Links As String = "Parteneri_Angajamente"
    Private Const Indicators As String = "Parteneri_Angajamente_Indicatori"

    Private Sub New()
    End Sub

    ''' <summary>Reads Access and the server. Writes nothing. I/O: logs and rethrows.</summary>
    Public Shared Function Plan(k_context As AvcContext) As AvcCleanupPlan
        Try
            Dim k_noFile = k_context.Units.Where(Function(k_u) Not k_u.HasUnitFile).ToList()
            If k_noFile.Count > 0 Then
                Throw New InvalidOperationException("Unități fără fișier de nomenclatoare pe acest disc: " &
                    String.Join(", ", k_noFile.Select(Function(k_u) AvcContext.LabelOf(k_u, k_u.IdUnitate))) & ".")
            End If
            AvcUnitCodes.ReadSource(k_context)
            Dim k_codeProblem As String = AvcUnitCodes.Problem(k_context)
            If k_codeProblem.Length > 0 Then Throw New InvalidOperationException(k_codeProblem)
            ' Without the posting tables of a unit, almost every code of it would look unused.
            Dim k_used = AvcUsedPartners.Of(k_context)
            Dim k_blind = k_used.MissingTables.Where(Function(k_m) k_m.Table = "Debit" OrElse k_m.Table = "Credit").ToList()
            If k_blind.Count > 0 Then
                Throw New InvalidOperationException("Fișiere Access fără «Debit» sau «Credit»: nu se poate ști ce coduri sunt folosite, " &
                    "deci nu se șterge nimic. Unități: " &
                    String.Join(", ", k_blind.Select(Function(k_m) k_context.UnitLabel(k_m.IdUnitate)).Distinct()) & ".")
            End If

            Using k_cn = k_context.Server.Open(k_context.TargetDatabase)
                Dim k_structure As String = AvcSupplierLink.StructureProblem(k_context, k_cn)
                If k_structure.Length > 0 Then Throw New InvalidOperationException(k_structure)
                If Count(k_cn, Nothing, "SELECT COUNT(*) FROM `Parteneri` WHERE `IdFurnizor` IS NOT NULL") = 0 Then
                    Throw New InvalidOperationException($"Niciun partener din «{k_context.TargetDatabase}» nu are furnizor: rulați întâi " &
                        "«Pregătire furnizori». Altfel toate legăturile de angajament ar părea fără furnizor.")
                End If
                Return Read(k_context, k_cn, Nothing)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPartnerCleanup.Plan", ex)
            Throw
        End Try
    End Function

    ' The two lists from the server, as they are now (inside the delete they are read again, in its transaction).
    Private Shared Function Read(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As AvcCleanupPlan
        Dim k_plan As New AvcCleanupPlan()
        ReadLinks(k_context, k_cn, k_transaction, k_plan)

        Dim k_used = AvcUsedPartners.Of(k_context)
        Dim k_units As String = String.Join(",", k_context.Units.Select(Function(k_u) k_u.IdUnitate.ToString(CultureInfo.InvariantCulture)))
        Dim k_candidates As New Dictionary(Of Long, AvcCleanupPartner)()
        ForEachRow(k_cn, k_transaction,
              "SELECT `IdPartener`, `IdUnitate`, `CodPartener`, `DenumirePartener`, `CodFiscal` FROM `Parteneri` " &
              $"WHERE `IdUnitate` IN ({k_units}) ORDER BY `IdUnitate`, `CodPartener`",
              Sub(k_r)
                  Dim k_partner As New AvcCleanupPartner() With {
                      .IdPartener = Number(k_r, 0), .IdUnitate = CInt(Number(k_r, 1)), .Code = AvcSql.AsText(k_r.GetValue(2)),
                      .Name = AvcSql.AsText(k_r.GetValue(3)), .TaxCode = AvcSql.AsText(k_r.GetValue(4))}
                  If Not k_used.IsUsed(k_partner.IdUnitate, k_partner.Code) Then k_candidates(k_partner.IdPartener) = k_partner
              End Sub)
        If k_candidates.Count = 0 Then Return k_plan

        MarkForeignKeys(k_context, k_cn, k_transaction, k_candidates)
        MarkOtherColumns(k_context, k_cn, k_transaction, k_candidates)
        MarkAccountsInUse(k_cn, k_transaction, k_candidates, k_plan)
        ReadOwnData(k_context, k_cn, k_transaction, k_candidates)
        For Each k_partner In k_candidates.Values.OrderBy(Function(k_p) k_p.IdUnitate).ThenBy(Function(k_p) k_p.Code, StringComparer.OrdinalIgnoreCase)
            If k_partner.KeptBy.Count = 0 Then
                k_plan.ToDelete.Add(k_partner)
            Else
                k_plan.Kept.Add(k_partner)
            End If
        Next
        Return k_plan
    End Function

    ' A link has a supplier when its code passes the check, is not the unit's own and is in «Furnizori».
    Private Shared Sub ReadLinks(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_plan As AvcCleanupPlan)
        If Not AvcSql.TableExists(k_cn, k_context.TargetDatabase, Links, k_transaction) Then Return
        Dim k_suppliers = AvcSupplierLink.Load(k_context, k_cn, k_transaction)
        Dim k_names As New Dictionary(Of String, SortedSet(Of String))(StringComparer.Ordinal)
        ForEachRow(k_cn, k_transaction, "SELECT `CodFiscal`, `DenumirePartener` FROM `Parteneri`",
              Sub(k_r)
                  Dim k_code As String = AvcSupplierLink.Digits(AvcSql.AsText(k_r.GetValue(0)))
                  If k_code.Length = 0 Then Return
                  Dim k_set As SortedSet(Of String) = Nothing
                  If Not k_names.TryGetValue(k_code, k_set) Then
                      k_set = New SortedSet(Of String)(StringComparer.CurrentCultureIgnoreCase)
                      k_names(k_code) = k_set
                  End If
                  k_set.Add(AvcSql.AsText(k_r.GetValue(1)))
              End Sub)
        Dim k_found As New Dictionary(Of Long, AvcCleanupLink)()
        ForEachRow(k_cn, k_transaction, $"SELECT `IdLegAng`, `CodFiscal`, `CodAng` FROM `{Links}` ORDER BY `CodFiscal`, `CodAng`",
              Sub(k_r)
                  Dim k_raw As String = AvcSql.AsText(k_r.GetValue(1))
                  If k_suppliers.IdFor(k_raw, "1").HasValue Then Return
                  Dim k_set As SortedSet(Of String) = Nothing
                  k_names.TryGetValue(AvcSupplierLink.Digits(k_raw), k_set)
                  Dim k_link As New AvcCleanupLink() With {
                      .IdLegAng = Number(k_r, 0), .TaxCode = k_raw, .CodAng = AvcSql.AsText(k_r.GetValue(2)),
                      .Names = If(k_set Is Nothing, String.Empty, String.Join(" / ", k_set))}
                  k_found(k_link.IdLegAng) = k_link
                  k_plan.Links.Add(k_link)
              End Sub)
        If k_found.Count = 0 Then Return
        ' The old text column of the account may still be there (it is dropped by a later slice).
        Dim k_oldColumn As Boolean = Count(k_cn, k_transaction,
            "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() " &
            $"AND TABLE_NAME = '{Indicators}' AND COLUMN_NAME = 'ContBancar'") > 0
        Dim k_account As String = If(k_oldColumn, "COALESCE(c.`IBAN`, i.`ContBancar`)", "c.`IBAN`")
        ForEachRow(k_cn, k_transaction,
              $"SELECT i.`IdLegAng`, i.`CodAI`, {k_account} FROM `{Indicators}` i LEFT JOIN `Parteneri_Conturi` c ON c.`IdCont` = i.`IdCont` " &
              "ORDER BY i.`CodAI`",
              Sub(k_r)
                  Dim k_link As AvcCleanupLink = Nothing
                  If Not k_found.TryGetValue(Number(k_r, 0), k_link) Then Return
                  Dim k_iban As String = AvcSql.AsText(k_r.GetValue(2))
                  If k_iban.Length > 0 Then k_link.Accounts += 1
                  k_link.Indicators.Add(AvcSql.AsText(k_r.GetValue(1)) & If(k_iban.Length > 0, " cont " & k_iban, " fără cont"))
              End Sub)
    End Sub

    ' Every foreign key that points at Parteneri, except the partner's own data.
    Private Shared Sub MarkForeignKeys(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                       k_candidates As Dictionary(Of Long, AvcCleanupPartner))
        Dim k_keys As New List(Of (Database As String, Table As String, Column As String))()
        Using k_cmd As New MySqlCommand(
            "SELECT TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME FROM information_schema.KEY_COLUMN_USAGE " &
            "WHERE REFERENCED_TABLE_SCHEMA = @db AND REFERENCED_TABLE_NAME = 'Parteneri' AND REFERENCED_COLUMN_NAME = 'IdPartener'",
            k_cn, k_transaction)
            k_cmd.Parameters.AddWithValue("@db", k_context.TargetDatabase)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_keys.Add((AvcSql.AsText(k_reader.GetValue(0)), AvcSql.AsText(k_reader.GetValue(1)), AvcSql.AsText(k_reader.GetValue(2))))
                End While
            End Using
        End Using
        For Each k_key In k_keys
            If OwnData.Contains(k_key.Table, StringComparer.OrdinalIgnoreCase) Then Continue For
            MarkIds(k_cn, k_transaction, $"{AvcSql.Quote(k_key.Database)}.{AvcSql.Quote(k_key.Table)}", k_key.Column, k_key.Table, k_candidates)
        Next
    End Sub

    Private Shared Sub MarkOtherColumns(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                        k_candidates As Dictionary(Of Long, AvcCleanupPartner))
        Dim k_db As String = k_context.TargetDatabase
        For Each k_pair In {(Table:="VC_FACTURI", Column:="PARTENER_ID"), (Table:="EF_FurnizorPartener", Column:="IdPartener")}
            If AvcSql.TableExists(k_cn, k_db, k_pair.Table, k_transaction) Then
                MarkIds(k_cn, k_transaction, AvcSql.Quote(k_pair.Table), k_pair.Column, k_pair.Table, k_candidates)
            End If
        Next
        ' FX_Extrase holds the partner CODE (with the unit, when it has one).
        If Not AvcSql.TableExists(k_cn, k_db, "FX_Extrase", k_transaction) Then Return
        Dim k_codes As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim k_anyUnit As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        ForEachRow(k_cn, k_transaction,
              "SELECT DISTINCT `IdUnitate`, `CodPartener` FROM `FX_Extrase` WHERE TRIM(COALESCE(`CodPartener`, '')) <> ''",
              Sub(k_r)
                  Dim k_code As String = AvcSql.AsText(k_r.GetValue(1))
                  If k_r.IsDBNull(0) Then
                      k_anyUnit.Add(k_code)
                  Else
                      k_codes.Add(AvcUsedPartners.KeyOf(CInt(Number(k_r, 0)), k_code))
                  End If
              End Sub)
        For Each k_partner In k_candidates.Values
            If k_anyUnit.Contains(k_partner.Code) OrElse k_codes.Contains(AvcUsedPartners.KeyOf(k_partner.IdUnitate, k_partner.Code)) Then
                k_partner.KeptBy.Add("FX_Extrase")
            End If
        Next
    End Sub

    ' An account of the partner that an indicator of a link which stays uses cannot go: the partner stays with it.
    Private Shared Sub MarkAccountsInUse(k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                         k_candidates As Dictionary(Of Long, AvcCleanupPartner), k_plan As AvcCleanupPlan)
        Dim k_going As New HashSet(Of Long)(k_plan.Links.Select(Function(k_l) k_l.IdLegAng))
        ForEachRow(k_cn, k_transaction,
              $"SELECT c.`IdPartener`, i.`IdLegAng` FROM `{Indicators}` i JOIN `Parteneri_Conturi` c ON c.`IdCont` = i.`IdCont` " &
              "WHERE c.`IdPartener` IS NOT NULL",
              Sub(k_r)
                  Dim k_partner As AvcCleanupPartner = Nothing
                  If Not k_going.Contains(Number(k_r, 1)) AndAlso k_candidates.TryGetValue(Number(k_r, 0), k_partner) Then
                      k_partner.KeptBy.Add(Indicators)
                  End If
              End Sub)
    End Sub

    Private Shared Sub ReadOwnData(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                   k_candidates As Dictionary(Of Long, AvcCleanupPartner))
        Dim k_add As Action(Of String) =
            Sub(k_sql)
                ForEachRow(k_cn, k_transaction, k_sql,
                      Sub(k_r)
                          Dim k_partner As AvcCleanupPartner = Nothing
                          If k_candidates.TryGetValue(Number(k_r, 0), k_partner) Then k_partner.Extras.Add(AvcSql.AsText(k_r.GetValue(1)))
                      End Sub)
            End Sub
        k_add("SELECT `IdPartener`, CONCAT('marcaj ANAF ', `DataSincronizare`) FROM `Parteneri_Anaf`")
        k_add("SELECT `IdPartener`, CONCAT('cont ', `IBAN`) FROM `Parteneri_Conturi` WHERE `IdPartener` IS NOT NULL")
        If AvcSql.TableExists(k_cn, k_context.TargetDatabase, "Parteneri_Coduri", k_transaction) Then
            k_add("SELECT `IdPartener`, 'rând în Parteneri_Coduri' FROM `Parteneri_Coduri`")
        End If
    End Sub

    Private Shared Sub MarkIds(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_from As String, k_column As String,
                               k_name As String, k_candidates As Dictionary(Of Long, AvcCleanupPartner))
        ForEachRow(k_cn, k_transaction, $"SELECT DISTINCT {AvcSql.Quote(k_column)} FROM {k_from} WHERE {AvcSql.Quote(k_column)} IS NOT NULL",
              Sub(k_r)
                  Dim k_partner As AvcCleanupPartner = Nothing
                  If k_candidates.TryGetValue(Number(k_r, 0), k_partner) Then k_partner.KeptBy.Add(k_name)
              End Sub)
    End Sub

    Private Shared Sub ForEachRow(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_sql As String, k_row As Action(Of MySqlDataReader))
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_row(k_reader)
                End While
            End Using
        End Using
    End Sub

    Private Shared Function Number(k_reader As MySqlDataReader, k_index As Integer) As Long
        Return Convert.ToInt64(k_reader.GetValue(k_index), CultureInfo.InvariantCulture)
    End Function

    Private Shared Function Count(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_sql As String) As Long
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
        End Using
    End Function

End Class
