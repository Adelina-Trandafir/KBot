Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 2, step «Plati» (slice AV02-02): the Access <c>OPME</c>, <c>OPuri</c> and <c>PlatiFacturi</c> become <c>TZ_OPME</c>, <c>TZ_OPuri</c> and <c>TZ_PlatiFacturi</c> of the
''' subunit of the unit, and the flag that made the OP numbers common (<c>Scheme._OP9.C6</c>) becomes the setting <c>PlajaComunaOPuri</c> of that subunit in <c>TZ_Settings</c>.
''' </summary>
''' <remarks>
''' <para>
''' The history is moved AS IT IS: amounts, differences, dates, document numbers and the Access keys (kept in the columns ending in «Access»). Nothing is recalculated and
''' the reception protection of «Contari» is NOT applied here. Slice ME01-44: a row that cannot go whole (no operation, no evidence, no amount, a second order on
''' one operation, a partner that cannot be used) STOPS the migration and is named. The one thing that may stay empty is the order of an allocation, when the payment
''' operation has none or several; <c>OP</c>, <c>IDOP</c>, <c>ValoareOP</c> and <c>CodP</c> of the allocation arrive as they are.
''' </para>
''' <para>
''' The order is found through the PAYMENT operation: <c>PlatiFacturi.IDOP</c> found no order in the analysed copy, but <c>PlatiFacturi.IdPlata = OPuri.Oper</c> matched with equal
''' amounts, so an allocation takes the order whose <c>Oper</c> is its payment operation when that is unique; an ambiguous case is reported and the allocation stays without an order.
''' </para>
''' <para>
''' Needs the step «Operatii» to have run first (the payment and evidence operations are found by <c>TZ_Oper.IdOperatieAccess</c>). A repeat adds only what is missing.
''' </para>
''' <para>
''' Slice ME01-42: the received e-invoice of an allocation is found ONLY through its evidence operation (<see cref="AvcFacturaPrimita"/>); Access
''' <c>PlatiFacturi.IDEFT</c> was never used by Access and is not read.
''' </para>
''' </remarks>
Partial Friend NotInheritable Class AvcPlatiStep
    Inherits AvcStep

    Private Shared ReadOnly Tables As String() = {"TZ_OPME", "TZ_OPuri", "TZ_PlatiFacturi", "TZ_Settings"}

    Private _set As AvcPlatiSet
    Private _accessPartners As Dictionary(Of String, AvcPartnerRow)

    Public Overrides ReadOnly Property Key As String
        Get
            Return "Plati"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 2 - Introducere date"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Plăți ale facturilor și ordine de plată (OP, OPME, plaja comună de numere)"
        End Get
    End Property

    Public Overrides ReadOnly Property WritesPartners As Boolean
        Get
            Return True
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcPlatiReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return Tables
        End Get
    End Property

    Public Overrides ReadOnly Property DependsOn As IReadOnlyList(Of String)
        Get
            Return {"Subunitati", "Operatii"}
        End Get
    End Property

    Public Overrides Sub Reset()
        MyBase.Reset()
        _set = Nothing
        _accessPartners = Nothing
    End Sub

    Friend Overrides Sub VisitReadState(p_state As AvcReadState, p_context As AvcContext)
        p_state.Value(NameOf(_set), _set)
        p_state.PartnerRows(NameOf(_accessPartners), _accessPartners)
    End Sub

    Public Overrides Sub ReadAccess(k_context As AvcContext)
        _set = AvcPlatiReader.Read(k_context)
        _accessPartners = AvcOperatiiReader.ReadAllPartners(k_context)
        AccessRows = _set.Alocari.Count
        RowsToWrite = _set.Alocari.Count
    End Sub

    ' ── verification ────────────────────────────────────────────────────────────

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«Plăți» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count = k_context.Units.Count Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "Fișierele Access ale unităților bifate nu au tabelele PlatiFacturi și OPuri."))
                Return k_findings
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, AccessTable, String.Empty, "Coloane lipsă în Access: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If
            Dim k_db = k_context.TargetDatabase
            For Each k_table In Tables.Concat({"TZ_Subunitati", "TZ_PlanCont", "TZ_Jurnale", "TZ_Oper", "Clasificatii", "Parteneri"})
                If Not AvcSql.TableExists(k_cn, k_db, k_table) Then
                    k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, k_table, String.Empty,
                        If(Tables.Contains(k_table),
                           $"Tabelul «{k_table}» nu există în «{k_db}». Rulați sql/AVACONT/IntroducereDate/Operatii/AV02_02_plati_op_setari.sql pe AVACONT_SURSA și sincronizați schema.",
                           $"Tabelul «{k_table}» nu există în «{k_db}».")))
                End If
            Next
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings
            For Each k_column In AvcSql.MissingColumns(k_cn, k_db, "TZ_PlatiFacturi", {"NrOP", "IdOPAccess", "ValoareOP", "IdPartener"})
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, "TZ_PlatiFacturi", k_column,
                    $"Coloana «{k_column}» nu există în «TZ_PlatiFacturi» din «{k_db}». Rulați sql/AVACONT/IntroducereDate/Operatii/ME01_44_plati_coloane_access.sql pe AVACONT_SURSA și sincronizați schema."))
            Next
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings

            Dim k_look = LoadLookups(k_context, k_cn, Nothing, k_context)
            Dim k_plan = BuildPlan(k_look, k_context)
            If k_look.Opers.Count = 0 Then
                k_findings.Add(New Finding(AvcKinds.PAS_DEPENDENT, FindingClass.Atentie, "TZ_Oper", String.Empty,
                                           "«TZ_Oper» nu are operații migrate din Access. Dacă pasul «Operații» rulează în aceeași migrare, plățile se leagă la scriere; altfel rulați-l înainte."))
            End If
            If k_plan.FaraSubunitate.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_LIPSA, FindingClass.Blocant, "TZ_OPuri", "IdSubunitate",
                    $"Unitățile {String.Join(", ", k_plan.FaraSubunitate.Select(Function(k_uid) k_context.UnitLabel(k_uid)))} au nevoie de subunități. Bifați pasul «Subunități» în aceeași migrare sau creați-le înainte."))
            End If
            k_plan.Refused.AddFindings(k_findings, k_context, "TZ_PlatiFacturi")
            If _set.NumberedFromRange.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, "TZ_OPuri", "NrOP",
                                           "ordine fără număr în Access care primesc numărul din intervalul documentului operației lor (regula specială: «NumarDocument» = «primul - ultimul», " &
                                           "cu atâtea numere cât ordine are operația, în ordinea IDOP)", _set.NumberedFromRange.Sum(Function(k_n) k_n.Sources.Count - 1)).
                    WithDetail(String.Join(vbLf, _set.NumberedFromRange.Select(Function(k_n) k_n.Text))),
                    _set.NumberedFromRange.SelectMany(Function(k_n) k_n.Sources)))
            End If
            If k_plan.OpuriFaraOperatie > 0 Then
                If Not OperIsNullable(k_cn, k_db) Then
                    k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, "TZ_OPuri", "IdOper",
                        $"{k_plan.OpuriFaraOperatie} ordine de plată nu au operație în Access, iar «TZ_OPuri».«IdOper» din «{k_db}» nu acceptă gol. " &
                        "Rulați sql/AVACONT/IntroducereDate/Operatii/ME01_46_opuri_fara_operatie.sql pe AVACONT_SURSA și sincronizați schema."))
                Else
                    k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_OPuri", "IdOper",
                        "ordine de plată fără operație contabilă în Access; se aduc ca atare, fără operație", k_plan.OpuriFaraOperatie))
                End If
            End If
            If k_plan.AlocariFaraEvidentiere.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, "TZ_PlatiFacturi", "IdEvidentiere",
                                           "alocări de plăți ale căror operație de evidențiere (Access «IdFactura») nu mai există în «Oper»: NU se aduc; legăturile se refac în K-BOT", k_plan.AlocariFaraEvidentiere.Count).
                    WithDetail(String.Join(vbLf, k_plan.AlocariFaraEvidentiere.Select(Function(k_a) k_a.What))),
                    k_plan.AlocariFaraEvidentiere.Select(Function(k_a) k_a.Source)))
            End If
            k_plan.Partners.AddFindings(k_findings, k_context, "TZ_OPuri", "ordinele și alocările de plată Access")
            k_context.PlannedPartners.UnionWith(k_plan.Partners.ToAdd.Keys)
            k_context.PlannedOrders.UnionWith(k_plan.Opuri.Select(Function(k_o) (k_o.Row.IdUnitate, k_o.Row.IdOp)))
            If k_plan.AlocariCuOpAmbiguu > 0 OrElse k_plan.AlocariFaraOp > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, "TZ_PlatiFacturi", "IdOP",
                                           $"{k_plan.AlocariFaraOp} alocări nu găsesc niciun ordin prin operația de plată, {k_plan.AlocariCuOpAmbiguu} găsesc mai multe (ambigue): rămân fără ordin, nimic nu se ghicește."),
                                           k_plan.AlocariOpSources))
            End If
            k_findings.AddRange(AvcFacturaPrimita.CheckTarget(k_cn))
            k_findings.AddRange(RangeFindings(k_plan, k_look, k_context))
            RowsToWrite = k_plan.Alocari.Count
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_PlatiFacturi", String.Empty,
                                       $"{k_plan.Opme.Count} loturi OPME, {k_plan.Opuri.Count} ordine de plată, {k_plan.Alocari.Count} alocări de plăți " &
                                       $"(din {_set.Opme.Count} / {_set.Opuri.Count} / {_set.Alocari.Count} în Access).", k_plan.Alocari.Count))
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPlatiStep.Verify", ex)
            Throw
        End Try
    End Function

    ' Slice ME01-46: TZ_OPuri.IdOper accepts NULL (an order with no accounting operation).
    Private Shared Function OperIsNullable(k_cn As MySqlConnection, k_db As String) As Boolean
        Using k_cmd As New MySqlCommand("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'TZ_OPuri' " &
                                        "AND COLUMN_NAME = 'IdOper' AND IS_NULLABLE = 'YES'", k_cn)
            k_cmd.Parameters.AddWithValue("@db", k_db)
            Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0
        End Using
    End Function

    ' PlajaComunaOPuri: written only where Access had it ON. In K-BOT ON searches ALL subunits; in Access the range ran only over the units marked in LEGUNIT.
    Private Function RangeFindings(k_plan As Plan, k_look As Lookups, k_context As AvcContext) As List(Of Finding)
        Dim k_result As New List(Of Finding)()
        Dim k_on = k_plan.Plaje.Where(Function(k_p) k_p.Comuna).ToList()
        If k_on.Count = 0 Then
            k_result.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Settings", "PlajaComunaOPuri", "Nicio unitate nu avea numerotarea comună a ordinelor de plată (implicit: OFF)."))
            Return k_result
        End If
        k_result.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Settings", "PlajaComunaOPuri",
                                 $"«PlajaComunaOPuri» = ON pentru {k_on.Count} subunități: {String.Join(", ", k_on.Select(Function(k_p) k_context.UnitLabel(k_p.IdUnitate)))}.", k_on.Count))
        Dim k_allUnits As New HashSet(Of Integer)(k_look.Subunits.Keys)
        For Each k_p In k_on
            Dim k_linked As New HashSet(Of Integer)(k_p.Legate) From {k_p.IdUnitate}
            If Not k_linked.SetEquals(k_allUnits) Then
                k_result.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, "TZ_Settings", "PlajaComunaOPuri",
                    $"Unitatea {k_context.UnitLabel(k_p.IdUnitate)}: în Access numerotarea comună acoperea doar unitățile marcate în «LEGUNIT» ({k_linked.Count}); în K-BOT, ON caută în toate subunitățile ({k_allUnits.Count}). Verificați."),
                    k_p.Sources))
            End If
        Next
        Return k_result
    End Function

    ' ── write ───────────────────────────────────────────────────────────────────

    Private Shared Function Opt(k_value As Integer?) As Object
        Return If(k_value.HasValue, CObj(k_value.Value), Nothing)
    End Function

    Private Shared Function OptD(k_value As Date?) As Object
        Return If(k_value.HasValue, CObj(k_value.Value), Nothing)
    End Function

    Private Shared Function OptS(k_value As String) As Object
        Return If(String.IsNullOrEmpty(k_value), Nothing, k_value)
    End Function

    Private Shared Function OptM(k_value As Decimal?) As Object
        Return If(k_value.HasValue, CObj(k_value.Value), Nothing)
    End Function

    Private Shared Function PartnerValue(k_answer As AvcPartnerAnswer, k_new As Dictionary(Of String, Integer)) As Object
        If k_answer.IdPartener.HasValue Then Return k_answer.IdPartener.Value
        If k_answer.NewKey.Length > 0 Then Return k_new(k_answer.NewKey)
        Return Nothing
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("«Plăți» nu a fost citit din Access.")
            Dim k_look = LoadLookups(k_context, k_cn, k_transaction)
            Dim k_plan = BuildPlan(k_look, k_context)
            If k_plan.FaraSubunitate.Count > 0 Then Throw New InvalidOperationException("Unele unități nu au subunitate.")
            If k_plan.Refused.Count > 0 Then
                Throw New InvalidOperationException($"Plățile nu se pot scrie: {k_plan.Refused.FirstText()}. Verificați din nou.")
            End If
            Dim k_newPartners As Dictionary(Of String, Integer) = k_plan.Partners.Apply(k_context, k_cn, k_transaction, k_dump, k_progress, k_cancel,
                                                                                        "TZ_OPuri", "ordinele și alocările de plată Access")
            k_dump.WriteComment("TZ_OPuri", "Fostele OPME / OPuri / PlatiFacturi; CreatedAt = DTQ din Access; id-urile Access în coloanele *Access (o repetare adaugă doar ce lipsește).")
            Dim k_count As New Dictionary(Of String, Integer)(StringComparer.Ordinal) From {{"TZ_OPME", 0}, {"TZ_OPuri", 0}, {"TZ_PlatiFacturi", 0}, {"TZ_Settings", 0}}

            ' Slice AV19-04: through the batch; the keys of the new OPME and OP stay in session variables.
            Dim k_batch As New AvcBatch(k_cn, k_transaction, k_dump)
            Dim k_idOpme As New Dictionary(Of String, AvcRef)(StringComparer.Ordinal)
            For Each k_pair In k_look.OpmeAcces
                k_idOpme(k_pair.Key) = AvcRef.Existing(k_pair.Value)
            Next
            For Each k_row In k_plan.Opme
                k_cancel.ThrowIfCancellationRequested()
                Dim k_sub As Integer = k_look.Subunits(k_row.IdUnitate)
                If k_idOpme.ContainsKey(K2(k_sub, k_row.IdOpme)) Then Continue For
                Dim k_id As AvcRef = k_batch.Insert("TZ_OPME", $"OPME Access {k_row.IdOpme}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdSubunitate", k_sub}, {"An", AvcContext.TransferYear}, {"NrOPME", k_row.NrOpme}, {"DataDoc", OptD(k_row.DataDoc)}, {"NrRec", k_row.NrRec}, {"Total", k_row.Total},
                    {"Platitor", OptS(k_row.Platitor)}, {"CIF", OptS(k_row.Cif)}, {"Adresa", OptS(k_row.Adresa)}, {"IdOPMEAccess", k_row.IdOpme}, {"CreatedAt", OptD(k_row.Dtq)}}, True)
                k_idOpme(K2(k_sub, k_row.IdOpme)) = k_id
                k_count("TZ_OPME") += 1
            Next

            Dim k_idOp As New Dictionary(Of String, AvcRef)(StringComparer.Ordinal)
            For Each k_pair In k_look.OpuriAcces
                k_idOp(k_pair.Key) = AvcRef.Existing(k_pair.Value)
            Next
            Dim k_done As Integer = 0
            For Each k_p In k_plan.Opuri
                k_cancel.ThrowIfCancellationRequested()
                k_done += 1
                k_context.Tick(k_done, k_plan.Opuri.Count, "«TZ_OPuri»")
                Dim k_row = k_p.Row
                If k_idOp.ContainsKey(K2(k_p.IdSubunitate, k_row.IdOp)) Then Continue For
                Dim k_opme As AvcRef = Nothing
                If k_row.IdOpme.HasValue Then k_idOpme.TryGetValue(K2(k_p.IdSubunitate, k_row.IdOpme.Value), k_opme)
                Dim k_id As AvcRef = k_batch.Insert("TZ_OPuri", $"OP Access {k_row.IdOp}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdOper", Opt(k_p.IdOper)}, {"IdSubunitate", k_p.IdSubunitate}, {"IdOPME", CType(k_opme, Object)}, {"NrOP", k_row.NrOp.Value}, {"DataOP", k_row.Data.Value}, {"Valoare", k_row.Valoare},
                    {"Explicatie", k_row.Explicatie}, {"Documente", OptS(k_row.Documente)}, {"IdPartener", PartnerValue(k_p.Partner, k_newPartners)}, {"DenPartener", OptS(k_row.DenPartener)},
                    {"CFPartener", OptS(k_row.CfPartener)}, {"ContBeneficiar", OptS(k_row.ContBeneficiar)}, {"bBIC", OptS(k_row.BBic)}, {"DenUnitate", OptS(k_row.DenUnitate)},
                    {"CFUnitate", OptS(k_row.CfUnitate)}, {"ContUnitate", OptS(k_row.ContUnitate)}, {"pBIC", OptS(k_row.PBic)}, {"CodAngajament", OptS(k_row.CodAngajament)},
                    {"CodIndicator", OptS(k_row.CodIndicator)}, {"CodProgram", OptS(k_row.CodProgram)}, {"Auto", If(k_row.Auto, 1, 0)}, {"DataIN", OptD(k_row.DataIn)},
                    {"IdOPAccess", k_row.IdOp}, {"CreatedAt", OptD(k_row.Dtq)}}, True)
                k_idOp(K2(k_p.IdSubunitate, k_row.IdOp)) = k_id
                k_count("TZ_OPuri") += 1
            Next

            k_done = 0
            For Each k_a In k_plan.Alocari
                k_cancel.ThrowIfCancellationRequested()
                k_done += 1
                k_context.Tick(k_done, k_plan.Alocari.Count, "«TZ_PlatiFacturi»")
                Dim k_row = k_a.Row
                If k_look.AlocariAcces.Contains(K2(k_a.IdPlata, k_row.Id)) Then Continue For
                Dim k_op As AvcRef = Nothing
                If k_a.OpAccess.HasValue Then k_idOp.TryGetValue(K2(k_look.Subunits(k_row.IdUnitate), k_a.OpAccess.Value), k_op)
                k_batch.Insert("TZ_PlatiFacturi", $"alocarea Access {k_row.Id}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdPlata", k_a.IdPlata}, {"IdOP", CType(k_op, Object)}, {"IdEvidentiere", Opt(k_a.IdEvidentiere)}, {"IdEvidentiereAnterior", Opt(k_row.IdFacturaAA)},
                    {"NumarDocument", OptS(k_row.NrDoc)}, {"DataDocument", OptD(k_row.DtDoc)}, {"ValoareFactura", k_row.ValoareFactura}, {"Platit", k_row.Platit}, {"Diferenta", k_row.Diferenta},
                    {"ValoarePlata", k_row.ValoarePlata}, {"DataPlata", OptD(k_row.DataPlata)}, {"NrAL", Opt(k_row.NrAl)},
                    {"NrOP", Opt(k_row.NrOp)}, {"IdOPAccess", Opt(k_row.IdOp)}, {"ValoareOP", OptM(k_row.ValoareOp)}, {"IdPartener", PartnerValue(k_a.Partner, k_newPartners)},
                    {"Numerar", If(k_row.Numerar, 1, 0)}, {"AlteDetalii", OptS(k_row.AlteDetalii)}, {"IdAlocareAccess", k_row.Id}, {"CreatedAt", OptD(k_row.Dtq)}})
                k_count("TZ_PlatiFacturi") += 1
            Next

            ' the setting: only where Access had the common range ON (OFF is the default and needs no row); an existing row is never changed
            For Each k_p In k_plan.Plaje.Where(Function(k_x) k_x.Comuna)
                Dim k_sub As Integer
                If Not k_look.Subunits.TryGetValue(k_p.IdUnitate, k_sub) OrElse k_look.Setari.Contains(k_sub) Then Continue For
                k_batch.Insert("TZ_Settings", $"setarea unității {k_p.IdUnitate}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"SettingKey", "PlajaComunaOPuri"}, {"IdSubunitate", k_sub}, {"Valoare", "1"}})
                k_count("TZ_Settings") += 1
            Next
            k_batch.Flush()
            ' slice ME01-42: the links already in the target; the step «E-Factura», which runs after this one, does it again with the ones it writes
            AvcFacturaPrimita.Complete(k_cn, k_transaction, k_dump, k_progress)
            k_dump.FlushAll()
            k_progress.Report($"«TZ_PlatiFacturi»: {k_count("TZ_OPME")} OPME, {k_count("TZ_OPuri")} ordine, {k_count("TZ_PlatiFacturi")} alocări, {k_count("TZ_Settings")} setări (confirmate la COMMIT).")
            Dim k_written As List(Of AvcWritten) = Tables.Select(Function(k_t) New AvcWritten(k_t, k_count(k_t))).ToList()
            If k_newPartners.Count > 0 Then k_written.Add(New AvcWritten("Parteneri", k_newPartners.Count))
            Return k_written
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPlatiStep.Write", ex)
            Throw
        End Try
    End Function

End Class
