Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice AV20-05, step «Burse» of the data (plan <c>PLAN_AV_BURSE.md</c> §6, §9 step 1): the Access <c>BURSE_LUNI</c>, <c>BURSE_BANCI</c>, <c>BURSE_COPII</c>,
''' <c>BURSE_Oper</c> and <c>BURSE_Opuri</c> become <c>TZ_BurseLuni</c>, <c>TZ_BurseBanci</c>, <c>TZ_BurseCopii</c>, <c>TZ_BurseOper</c> and <c>TZ_BurseOpuri</c> of the
''' subunit of the unit.
''' </summary>
''' <remarks>
''' <para>
''' The data is moved AS IT IS: every row, doubles included, with its Access key in the column ending in «Access». No IBAN or CNP check (a wrong one is only
''' reported, §5.4), no partner is created, no key added. The one thing the step computes is <c>AmprentaRand</c>, the fingerprint of §5.1 (<see cref="AvcBurseFingerprint"/>).
''' A row that cannot go whole (a month that is no month, a link to an operation or an order that is not in the target, a bursa without bank or month)
''' STOPS the migration and is named, as in the payments step.
''' </para>
''' <para>
''' Needs «Operații» and «Plăți» before it (the links point at <c>TZ_Oper</c> by <c>IdOperatieAccess</c> and at <c>TZ_OPuri</c> by <c>IdOPAccess</c>). A repeat adds only what is missing.
''' </para>
''' </remarks>
Friend NotInheritable Class AvcBurseDateStep
    Inherits AvcStep

    Private Shared ReadOnly Tables As String() = {"TZ_BurseCopii", "TZ_BurseLuni", "TZ_BurseBanci", "TZ_BurseOper", "TZ_BurseOpuri"}

    Private _set As AvcBurseSet

    Public Overrides ReadOnly Property Key As String
        Get
            Return "BurseDate"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 4 - Burse"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Burse (luni, bănci, beneficiari, operații și ordine legate)"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcBurseReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return Tables
        End Get
    End Property

    Public Overrides ReadOnly Property DependsOn As IReadOnlyList(Of String)
        Get
            Return {"Subunitati", "Operatii", "Plati"}
        End Get
    End Property

    Public Overrides ReadOnly Property Applies As Boolean
        Get
            Return _set Is Nothing OrElse _set.UnitsWithTable.Count > 0
        End Get
    End Property

    Public Overrides Sub Reset()
        MyBase.Reset()
        _set = Nothing
    End Sub

    Friend Overrides Sub VisitReadState(p_state As AvcReadState, p_context As AvcContext)
        p_state.Value(NameOf(_set), _set)
    End Sub

    Public Overrides Sub ReadAccess(k_context As AvcContext)
        _set = AvcBurseReader.Read(k_context)
        AccessRows = _set.Children.Count
        RowsToWrite = _set.Children.Count
    End Sub

    Private Shared Function K2(k_a As Integer, k_b As Integer) As String
        Return k_a.ToString(CultureInfo.InvariantCulture) & "|" & k_b.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function PartnerKey(k_unit As Integer, k_code As String) As String
        Return k_unit.ToString(CultureInfo.InvariantCulture) & "|" & k_code
    End Function

    ' ── what the target already holds ───────────────────────────────────────────

    Private NotInheritable Class Lookups
        ''' <summary>IdUnitate (Access) ▸ subunit.</summary>
        Public ReadOnly Property Subunits As New Dictionary(Of Integer, Integer)()
        ''' <summary>"IdUnitate|Access operation" ▸ IdOper (0 = written by this run).</summary>
        Public ReadOnly Property Opers As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        ''' <summary>"IdUnitate|IDOP" ▸ IdOP (0 = written by this run).</summary>
        Public ReadOnly Property Orders As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        ''' <summary>What an earlier run wrote: "IdUnitate|Access id" ▸ target key.</summary>
        Public ReadOnly Property Months As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        Public ReadOnly Property Banks As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        Public ReadOnly Property Children As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        Public ReadOnly Property OperLinks As New HashSet(Of String)(StringComparer.Ordinal)
        Public ReadOnly Property OrderLinks As New HashSet(Of String)(StringComparer.Ordinal)
        ''' <summary>"IdUnitate|CodPartener" ▸ IdPartener, Nothing = not there.</summary>
        Public ReadOnly Property Partners As New Dictionary(Of String, Long?)(StringComparer.OrdinalIgnoreCase)
    End Class

    Private Shared Sub ReadPairs(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_sql As String, k_each As Action(Of MySqlDataReader))
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_each(k_reader)
                End While
            End Using
        End Using
    End Sub

    Private Function LoadLookups(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_preview As Boolean) As Lookups
        Dim k_result As New Lookups()
        For Each k_pair In AvcSubunitStore.UnitMap(k_cn, k_transaction)
            k_result.Subunits(k_pair.Key) = k_pair.Value.IdSubunitate
        Next
        If k_preview Then
            For Each k_pair In k_context.PlannedSubunits
                k_result.Subunits.TryAdd(k_pair.Key, 0)
            Next
        End If
        ReadPairs(k_cn, k_transaction, "SELECT o.`IdOper`, o.`IdOperatieAccess`, s.`IdUnitateAccess` FROM `TZ_Oper` o JOIN `TZ_Documente` d ON d.`IdDocument` = o.`IdDocument` " &
                  "JOIN `TZ_NoteC` n ON n.`IdNota` = d.`IdNota` JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = n.`IdSubunitate` WHERE o.`IdOperatieAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL",
                  Sub(k_r) k_result.Opers(K2(k_r.GetInt32(2), k_r.GetInt32(1))) = k_r.GetInt32(0))
        ReadPairs(k_cn, k_transaction, "SELECT p.`IdOP`, p.`IdOPAccess`, s.`IdUnitateAccess` FROM `TZ_OPuri` p JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = p.`IdSubunitate` " &
                  "WHERE p.`IdOPAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL",
                  Sub(k_r) k_result.Orders(K2(k_r.GetInt32(2), k_r.GetInt32(1))) = k_r.GetInt32(0))
        If k_preview Then
            For Each k_op In k_context.PlannedOperations
                k_result.Opers.TryAdd(K2(k_op.IdUnitate, k_op.IdOperatie), 0)
            Next
            For Each k_op In k_context.PlannedOrders
                k_result.Orders.TryAdd(K2(k_op.IdUnitate, k_op.IdOp), 0)
            Next
        End If
        ReadPairs(k_cn, k_transaction, "SELECT m.`IdLuna`, m.`IdLunaAccess`, s.`IdUnitateAccess` FROM `TZ_BurseLuni` m JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = m.`IdSubunitate` " &
                  "WHERE m.`IdLunaAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL",
                  Sub(k_r) k_result.Months(K2(k_r.GetInt32(2), k_r.GetInt32(1))) = k_r.GetInt32(0))
        ReadPairs(k_cn, k_transaction, "SELECT b.`IdBanca`, b.`IdBancaAccess`, s.`IdUnitateAccess` FROM `TZ_BurseBanci` b JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = b.`IdSubunitate` " &
                  "WHERE b.`IdBancaAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL",
                  Sub(k_r) k_result.Banks(K2(k_r.GetInt32(2), k_r.GetInt32(1))) = k_r.GetInt32(0))
        ReadPairs(k_cn, k_transaction, "SELECT c.`IdBursa`, c.`IdBursaAccess`, s.`IdUnitateAccess` FROM `TZ_BurseCopii` c JOIN `TZ_BurseLuni` m ON m.`IdLuna` = c.`IdLuna` " &
                  "JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = m.`IdSubunitate` WHERE c.`IdBursaAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL",
                  Sub(k_r) k_result.Children(K2(k_r.GetInt32(2), k_r.GetInt32(1))) = k_r.GetInt32(0))
        ReadPairs(k_cn, k_transaction, "SELECT o.`IdBursaOperAccess`, s.`IdUnitateAccess` FROM `TZ_BurseOper` o JOIN `TZ_BurseCopii` c ON c.`IdBursa` = o.`IdBursa` " &
                  "JOIN `TZ_BurseLuni` m ON m.`IdLuna` = c.`IdLuna` JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = m.`IdSubunitate` " &
                  "WHERE o.`IdBursaOperAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL",
                  Sub(k_r) k_result.OperLinks.Add(K2(k_r.GetInt32(1), k_r.GetInt32(0))))
        ReadPairs(k_cn, k_transaction, "SELECT o.`IdBursaOpAccess`, s.`IdUnitateAccess` FROM `TZ_BurseOpuri` o JOIN `TZ_BurseCopii` c ON c.`IdBursa` = o.`IdBursa` " &
                  "JOIN `TZ_BurseLuni` m ON m.`IdLuna` = c.`IdLuna` JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = m.`IdSubunitate` " &
                  "WHERE o.`IdBursaOpAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL",
                  Sub(k_r) k_result.OrderLinks.Add(K2(k_r.GetInt32(1), k_r.GetInt32(0))))
        Dim k_marks As New List(Of (Unit As Integer, Mark As String))()
        k_marks.AddRange(_set.Banks.Select(Function(k_b) (k_b.IdUnitate, k_b.PartnerCode)))
        k_marks.AddRange(_set.Children.Select(Function(k_c) (k_c.IdUnitate, k_c.PartnerCode)))
        AvcKeyLookup.PrimePartnerIds(k_cn, k_transaction, k_marks, k_result.Partners)
        Return k_result
    End Function

    ' The partner of a code: Nothing for an empty code or «XXX»; its key when the target has it; Nothing when not (the caller says so).
    Private Shared Function PartnerOf(k_look As Lookups, k_unit As Integer, k_code As String, ByRef k_missing As Boolean) As Long?
        k_missing = False
        Dim k_text As String = k_code.Trim()
        If k_text.Length = 0 OrElse String.Equals(k_text, "XXX", StringComparison.OrdinalIgnoreCase) Then Return Nothing
        Dim k_id As Long? = Nothing
        If k_look.Partners.TryGetValue(PartnerKey(k_unit, k_text), k_id) AndAlso k_id.HasValue Then Return k_id
        k_missing = True
        Return Nothing
    End Function

    ' ── plan ────────────────────────────────────────────────────────────────────

    Private NotInheritable Class Plan
        Public ReadOnly Property Refused As New AvcRefusals()
        Public ReadOnly Property FaraSubunitate As New HashSet(Of Integer)()
        Public ReadOnly Property Months As New List(Of AvcBurseMonthRow)()
        Public ReadOnly Property Banks As New List(Of AvcBurseBankRow)()
        Public ReadOnly Property Children As New List(Of AvcBurseChildRow)()
        Public ReadOnly Property Opers As New List(Of (Row As AvcBurseOperRow, IdOper As Integer))()
        Public ReadOnly Property Orders As New List(Of (Row As AvcBurseOrderRow, IdOp As Integer))()
        Public ReadOnly Property PartnersMissing As New List(Of String)()
        Public ReadOnly Property PartnersMissingSources As New List(Of AvcSourceRow)()
        Public ReadOnly Property IbanLength As New List(Of String)()
        Public ReadOnly Property IbanLengthSources As New List(Of AvcSourceRow)()
        Public ReadOnly Property CnpInvalid As New List(Of String)()
        Public ReadOnly Property CnpInvalidSources As New List(Of AvcSourceRow)()
    End Class

    Private Function BuildPlan(k_look As Lookups, k_context As AvcContext) As Plan
        Dim k_plan As New Plan()
        For Each k_bad In _set.BadRows
            k_plan.Refused.Add(k_bad.Reason, $"{k_bad.What} (unitatea {k_context.UnitLabel(k_bad.IdUnitate)})", k_bad.Source)
        Next
        Dim k_monthKeys As New HashSet(Of String)(_set.Months.Select(Function(k_m) K2(k_m.IdUnitate, k_m.Id)), StringComparer.Ordinal)
        Dim k_bankKeys As New HashSet(Of String)(_set.Banks.Select(Function(k_b) K2(k_b.IdUnitate, k_b.Id)), StringComparer.Ordinal)
        Dim k_childKeys As New HashSet(Of String)(_set.Children.Select(Function(k_c) K2(k_c.IdUnitate, k_c.Id)), StringComparer.Ordinal)
        Dim k_missingSub As Boolean = False

        For Each k_row In _set.Months
            If Not k_look.Subunits.ContainsKey(k_row.IdUnitate) Then
                k_plan.FaraSubunitate.Add(k_row.IdUnitate)
                Continue For
            End If
            k_plan.Months.Add(k_row)
        Next
        For Each k_row In _set.Banks
            If Not k_look.Subunits.ContainsKey(k_row.IdUnitate) Then
                k_plan.FaraSubunitate.Add(k_row.IdUnitate)
                Continue For
            End If
            k_plan.Banks.Add(k_row)
            Dim k_missing As Boolean
            PartnerOf(k_look, k_row.IdUnitate, k_row.PartnerCode, k_missing)
            If k_missing AndAlso Not k_context.PlannedPartners.Contains(PartnerKey(k_row.IdUnitate, k_row.PartnerCode)) Then
                k_plan.PartnersMissing.Add($"banca {k_row.Id.ToString(CultureInfo.InvariantCulture)} (unitatea {k_context.UnitLabel(k_row.IdUnitate)}): codul {k_row.PartnerCode}")
                k_plan.PartnersMissingSources.Add(k_row.SourceRow)
            End If
        Next
        For Each k_row In _set.Children
            If Not k_look.Subunits.ContainsKey(k_row.IdUnitate) Then
                k_plan.FaraSubunitate.Add(k_row.IdUnitate)
                Continue For
            End If
            Dim k_what As String = $"bursa {k_row.Id.ToString(CultureInfo.InvariantCulture)} (unitatea {k_context.UnitLabel(k_row.IdUnitate)})"
            If Not k_row.IdMonth.HasValue OrElse Not k_monthKeys.Contains(K2(k_row.IdUnitate, k_row.IdMonth.Value)) Then
                k_plan.Refused.Add("Bursă fără lună sau cu o lună care nu este în Access", k_what, k_row.SourceRow)
                Continue For
            End If
            If Not k_row.IdBank.HasValue OrElse Not k_bankKeys.Contains(K2(k_row.IdUnitate, k_row.IdBank.Value)) Then
                k_plan.Refused.Add("Bursă fără bancă sau cu o bancă care nu este în Access", k_what, k_row.SourceRow)
                Continue For
            End If
            k_plan.Children.Add(k_row)
            Dim k_missing As Boolean
            PartnerOf(k_look, k_row.IdUnitate, k_row.PartnerCode, k_missing)
            If k_missing AndAlso Not k_context.PlannedPartners.Contains(PartnerKey(k_row.IdUnitate, k_row.PartnerCode)) Then
                k_plan.PartnersMissing.Add($"{k_what}: codul {k_row.PartnerCode}")
                k_plan.PartnersMissingSources.Add(k_row.SourceRow)
            End If
            Dim k_iban As String = String.Concat(k_row.Iban.Where(Function(k_c) Not Char.IsWhiteSpace(k_c)))
            If k_iban.Length <> 24 Then
                k_plan.IbanLength.Add($"{k_what}: {k_iban.Length.ToString(CultureInfo.InvariantCulture)} caractere")
                k_plan.IbanLengthSources.Add(k_row.SourceRow)
            End If
            If AvcPersons.CnpOf(k_row.Cnp).Length = 0 Then
                k_plan.CnpInvalid.Add(k_what)
                k_plan.CnpInvalidSources.Add(k_row.SourceRow)
            End If
        Next
        For Each k_row In _set.Opers
            If Not k_look.Subunits.ContainsKey(k_row.IdUnitate) Then
                k_plan.FaraSubunitate.Add(k_row.IdUnitate)
                Continue For
            End If
            Dim k_what As String = $"legătura BURSE_Oper {k_row.Id.ToString(CultureInfo.InvariantCulture)} (unitatea {k_context.UnitLabel(k_row.IdUnitate)})"
            If Not k_row.IdChild.HasValue OrElse Not k_childKeys.Contains(K2(k_row.IdUnitate, k_row.IdChild.Value)) Then
                k_plan.Refused.Add("Legătură de operație fără bursă în Access", k_what, k_row.SourceRow)
                Continue For
            End If
            If k_row.Kind <> "E" AndAlso k_row.Kind <> "P" Then
                k_plan.Refused.Add("Legătură de operație cu alt tip decât E sau P", k_what, k_row.SourceRow)
                Continue For
            End If
            Dim k_idOper As Integer
            If Not k_row.IdOperation.HasValue OrElse Not k_look.Opers.TryGetValue(K2(k_row.IdUnitate, k_row.IdOperation.Value), k_idOper) Then
                k_plan.Refused.Add("Operația legăturii nu este în «TZ_Oper» (pasul «Operații»)", k_what, k_row.SourceRow)
                Continue For
            End If
            k_plan.Opers.Add((k_row, k_idOper))
        Next
        For Each k_row In _set.Orders
            If Not k_look.Subunits.ContainsKey(k_row.IdUnitate) Then
                k_plan.FaraSubunitate.Add(k_row.IdUnitate)
                Continue For
            End If
            Dim k_what As String = $"legătura BURSE_Opuri {k_row.Id.ToString(CultureInfo.InvariantCulture)} (unitatea {k_context.UnitLabel(k_row.IdUnitate)})"
            If Not k_row.IdChild.HasValue OrElse Not k_childKeys.Contains(K2(k_row.IdUnitate, k_row.IdChild.Value)) Then
                k_plan.Refused.Add("Legătură de ordin fără bursă în Access", k_what, k_row.SourceRow)
                Continue For
            End If
            Dim k_idOp As Integer
            If Not k_row.IdOrder.HasValue OrElse Not k_look.Orders.TryGetValue(K2(k_row.IdUnitate, k_row.IdOrder.Value), k_idOp) Then
                k_plan.Refused.Add("Ordinul legăturii nu este în «TZ_OPuri» (pasul «Plăți»)", k_what, k_row.SourceRow)
                Continue For
            End If
            k_plan.Orders.Add((k_row, k_idOp))
        Next
        Return k_plan
    End Function

    ' ── verification ────────────────────────────────────────────────────────────

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«Burse» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.UnitsWithTable.Count = 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, AccessTable, String.Empty, "Fișierele Access ale unităților bifate nu au burse: nimic de migrat."))
                RowsToWrite = 0
                Return k_findings
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, AccessTable, String.Empty, "Coloane lipsă în Access: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If
            Dim k_db = k_context.TargetDatabase
            For Each k_table In Tables.Concat({"TZ_Subunitati", "TZ_Oper", "TZ_OPuri", "Parteneri"})
                If Not AvcSql.TableExists(k_cn, k_db, k_table) Then
                    k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, k_table, String.Empty,
                        If(Tables.Contains(k_table),
                           $"Tabelul «{k_table}» nu există în «{k_db}». Rulați sql/AV20_03_01_burse.sql prin «Interogări unice» (TOATE BAZELE).",
                           $"Tabelul «{k_table}» nu există în «{k_db}».")))
                End If
            Next
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings

            Dim k_look = LoadLookups(k_context, k_cn, Nothing, True)
            Dim k_plan = BuildPlan(k_look, k_context)
            If k_plan.FaraSubunitate.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_LIPSA, FindingClass.Blocant, "TZ_BurseLuni", "IdSubunitate",
                    $"Unitățile {String.Join(", ", k_plan.FaraSubunitate.Select(Function(k_uid) k_context.UnitLabel(k_uid)))} au nevoie de subunități. Bifați pasul «Subunități» în aceeași migrare sau creați-le înainte."))
            End If
            k_plan.Refused.AddFindings(k_findings, k_context, "TZ_BurseCopii")
            If k_plan.PartnersMissing.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.PARTENER_LIPSA, FindingClass.Atentie, "TZ_BurseCopii", "IdPartener",
                    $"{k_plan.PartnersMissing.Count} coduri de partener nu sunt în «Parteneri»: rândul intră fără partener (nimic nu se creează).", k_plan.PartnersMissing.Count).
                    WithDetail(String.Join(vbLf, k_plan.PartnersMissing.Take(200))), k_plan.PartnersMissingSources))
            End If
            If k_plan.IbanLength.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, "TZ_BurseCopii", "ContIBAN",
                    $"{k_plan.IbanLength.Count} burse au un IBAN cu altă lungime decât 24: se aduc ca în Access (baza nu verifică IBAN-ul); de corectat din Access sau din K-BOT.", k_plan.IbanLength.Count).
                    WithDetail(String.Join(vbLf, k_plan.IbanLength.Take(200))), k_plan.IbanLengthSources))
            End If
            If k_plan.CnpInvalid.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, "TZ_BurseCopii", "CNP",
                    $"{k_plan.CnpInvalid.Count} burse au un CNP care nu trece validarea: se aduc ca în Access.", k_plan.CnpInvalid.Count).
                    WithDetail(String.Join(vbLf, k_plan.CnpInvalid.Take(200))), k_plan.CnpInvalidSources))
            End If
            Dim k_newChildren As Integer = k_plan.Children.Where(Function(k_c) Not k_look.Children.ContainsKey(K2(k_c.IdUnitate, k_c.Id))).Count()
            RowsToWrite = k_newChildren
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_BurseCopii", String.Empty,
                                       $"{k_plan.Months.Count} luni, {k_plan.Banks.Count} bănci, {k_plan.Children.Count} burse ({k_newChildren} noi), " &
                                       $"{k_plan.Opers.Count} legături de operații, {k_plan.Orders.Count} legături de ordine (din {_set.Months.Count} / {_set.Banks.Count} / " &
                                       $"{_set.Children.Count} / {_set.Opers.Count} / {_set.Orders.Count} în Access).", k_newChildren))
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcBurseDateStep.Verify", ex)
            Throw
        End Try
    End Function

    ' ── write ───────────────────────────────────────────────────────────────────

    Private Shared Function OptS(k_value As String) As Object
        Return If(String.IsNullOrEmpty(k_value), Nothing, k_value)
    End Function

    Private Shared Function OptD(k_value As Date?) As Object
        Return If(k_value.HasValue, CObj(k_value.Value), Nothing)
    End Function

    Private Shared Function OptM(k_value As Decimal?) As Object
        Return If(k_value.HasValue, CObj(k_value.Value), Nothing)
    End Function

    Private Shared Function OptI(k_value As Integer?) As Object
        Return If(k_value.HasValue, CObj(k_value.Value), Nothing)
    End Function

    Private Shared Function PartnerValue(k_look As Lookups, k_unit As Integer, k_code As String) As Object
        Dim k_missing As Boolean
        Dim k_id As Long? = PartnerOf(k_look, k_unit, k_code, k_missing)
        Return If(k_id.HasValue, CObj(k_id.Value), Nothing)
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("«Burse» nu a fost citit din Access.")
            Dim k_look = LoadLookups(k_context, k_cn, k_transaction, False)
            Dim k_plan = BuildPlan(k_look, k_context)
            If k_plan.FaraSubunitate.Count > 0 Then Throw New InvalidOperationException("Unele unități nu au subunitate.")
            If k_plan.Refused.Count > 0 Then
                Throw New InvalidOperationException($"Bursele nu se pot scrie: {k_plan.Refused.FirstText()}. Verificați din nou.")
            End If
            k_dump.WriteComment("TZ_BurseCopii", "Fostele BURSE_LUNI / BURSE_BANCI / BURSE_COPII / BURSE_Oper / BURSE_Opuri; id-urile Access în coloanele *Access (o repetare adaugă doar ce lipsește).")
            Dim k_count As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
            For Each k_table In Tables
                k_count(k_table) = 0
            Next

            Dim k_batch As New AvcBatch(k_cn, k_transaction, k_dump)
            Dim k_monthRef As New Dictionary(Of String, AvcRef)(StringComparer.Ordinal)
            For Each k_pair In k_look.Months
                k_monthRef(k_pair.Key) = AvcRef.Existing(k_pair.Value)
            Next
            For Each k_row In k_plan.Months
                k_cancel.ThrowIfCancellationRequested()
                Dim k_key As String = K2(k_row.IdUnitate, k_row.Id)
                If k_monthRef.ContainsKey(k_key) Then Continue For
                k_monthRef(k_key) = k_batch.Insert("TZ_BurseLuni", $"luna Access {k_row.Id}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdSubunitate", k_look.Subunits(k_row.IdUnitate)}, {"An", k_row.YearNumber}, {"Luna", k_row.MonthNumber}, {"Total", OptM(k_row.Total)}, {"IdLunaAccess", k_row.Id}}, True)
                k_count("TZ_BurseLuni") += 1
            Next
            Dim k_bankRef As New Dictionary(Of String, AvcRef)(StringComparer.Ordinal)
            For Each k_pair In k_look.Banks
                k_bankRef(k_pair.Key) = AvcRef.Existing(k_pair.Value)
            Next
            For Each k_row In k_plan.Banks
                k_cancel.ThrowIfCancellationRequested()
                Dim k_key As String = K2(k_row.IdUnitate, k_row.Id)
                If k_bankRef.ContainsKey(k_key) Then Continue For
                k_bankRef(k_key) = k_batch.Insert("TZ_BurseBanci", $"banca Access {k_row.Id}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdSubunitate", k_look.Subunits(k_row.IdUnitate)}, {"Banca", k_row.Name}, {"BIC", OptS(k_row.Bic)}, {"IdPartener", PartnerValue(k_look, k_row.IdUnitate, k_row.PartnerCode)},
                    {"Conventie", If(k_row.Convention, 1, 0)}, {"NrOPME", OptS(k_row.OpmeNumber)}, {"DataDoc", OptD(k_row.DocDate)}, {"Total", OptM(k_row.Total)},
                    {"IdBancaAccess", k_row.Id}}, True)
                k_count("TZ_BurseBanci") += 1
            Next
            Dim k_childRef As New Dictionary(Of String, AvcRef)(StringComparer.Ordinal)
            For Each k_pair In k_look.Children
                k_childRef(k_pair.Key) = AvcRef.Existing(k_pair.Value)
            Next
            Dim k_done As Integer = 0
            For Each k_row In k_plan.Children
                k_cancel.ThrowIfCancellationRequested()
                k_done += 1
                k_context.Tick(k_done, k_plan.Children.Count, "«TZ_BurseCopii»")
                Dim k_key As String = K2(k_row.IdUnitate, k_row.Id)
                If k_childRef.ContainsKey(k_key) Then Continue For
                k_childRef(k_key) = k_batch.Insert("TZ_BurseCopii", $"bursa Access {k_row.Id}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdLuna", k_monthRef(K2(k_row.IdUnitate, k_row.IdMonth.Value))}, {"IdBanca", k_bankRef(K2(k_row.IdUnitate, k_row.IdBank.Value))},
                    {"IdPartener", PartnerValue(k_look, k_row.IdUnitate, k_row.PartnerCode)}, {"NrCrt", OptI(k_row.SeqNo)}, {"NumeCopil", k_row.ChildName},
                    {"NumeTitular", k_row.HolderName}, {"ContIBAN", k_row.Iban}, {"CNP", k_row.Cnp}, {"Suma", k_row.Amount}, {"Explicatie", k_row.Explanation},
                    {"AmprentaRand", k_row.Fingerprint}, {"IdBursaAccess", k_row.Id}}, True)
                k_count("TZ_BurseCopii") += 1
            Next
            For Each k_link In k_plan.Opers
                k_cancel.ThrowIfCancellationRequested()
                Dim k_row = k_link.Row
                If k_look.OperLinks.Contains(K2(k_row.IdUnitate, k_row.Id)) Then Continue For
                k_batch.Insert("TZ_BurseOper", $"legătura BURSE_Oper {k_row.Id}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdBursa", k_childRef(K2(k_row.IdUnitate, k_row.IdChild.Value))}, {"IdOper", k_link.IdOper}, {"Tip", k_row.Kind}, {"IdBursaOperAccess", k_row.Id}})
                k_count("TZ_BurseOper") += 1
            Next
            For Each k_link In k_plan.Orders
                k_cancel.ThrowIfCancellationRequested()
                Dim k_row = k_link.Row
                If k_look.OrderLinks.Contains(K2(k_row.IdUnitate, k_row.Id)) Then Continue For
                k_batch.Insert("TZ_BurseOpuri", $"legătura BURSE_Opuri {k_row.Id}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdBursa", k_childRef(K2(k_row.IdUnitate, k_row.IdChild.Value))}, {"IdOP", k_link.IdOp}, {"IdBursaOpAccess", k_row.Id}})
                k_count("TZ_BurseOpuri") += 1
            Next
            k_batch.Flush()
            k_dump.FlushAll()
            k_progress.Report($"«TZ_BurseCopii»: {k_count("TZ_BurseLuni")} luni, {k_count("TZ_BurseBanci")} bănci, {k_count("TZ_BurseCopii")} burse, " &
                              $"{k_count("TZ_BurseOper")} legături de operații, {k_count("TZ_BurseOpuri")} legături de ordine (confirmate la COMMIT).")
            Return Tables.Select(Function(k_t) New AvcWritten(k_t, k_count(k_t))).ToList()
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcBurseDateStep.Write", ex)
            Throw
        End Try
    End Function

End Class
