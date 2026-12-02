Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 3, step «State de salarii» (slice AV03-10): the Access <c>SalariiH</c>, <c>Salarii</c> (ANG), <c>SalariiVA</c>, <c>SalariiPC</c>,
''' <c>SalariiPN</c> and <c>SalariiED</c> become <c>TZ_Salarii</c>, <c>TZ_Salarii_Stat</c>, <c>TZ_Salarii_Stat_Linii</c> and <c>TZ_SalariiEdusal</c>.
''' </summary>
''' <remarks>
''' <para>
''' It runs after the salary templates are in the target and before «Operații», which puts the pay-roll keys on the salary documents and
''' operations (same run). Slice AV04-01: a pay-roll row finds its template row by the Access keys the target holds, or
''' among the rows «Șabloane de salarii» brings in the same run.
''' </para>
''' <para>
''' Nothing is invented: every value comes from the Access pay-roll row (the «CM» mark and the position of a line come from the Access template row); an
''' empty cell stays empty; <c>CreatedAt</c> takes the Access <c>DTQ</c> and stays empty where there is none. A row that does not fit stops the migration.
''' The one thing brought partly linked: an old Edusal payment with no PC line keeps the key of its pay roll only (decided 26.11.2026).
''' </para>
''' <para>A pay roll the target already holds (same unit and Access number) is left as it is.</para>
''' </remarks>
Friend NotInheritable Class AvcStatSalariiStep
    Inherits AvcStep

    Private Shared ReadOnly Tables As String() = {"TZ_Salarii", "TZ_Salarii_Stat", "TZ_Salarii_Stat_Linii", "TZ_SalariiEdusal"}
    Private Const AccessNumbers As String = "statele Access"

    Private _set As AvcStatSet
    Private _planContRows As AvcPlanContSet
    Private _accessPartners As Dictionary(Of String, AvcPartnerRow)

    Public Overrides ReadOnly Property Key As String
        Get
            Return "StateSalarii"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 2 - Introducere date"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "State de salarii (antet, ANG, VA, PC, PN, EDUSAL)"
        End Get
    End Property

    Public Overrides ReadOnly Property WritesPartners As Boolean
        Get
            Return True
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcStatReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return Tables
        End Get
    End Property

    Public Overrides ReadOnly Property DependsOn As IReadOnlyList(Of String)
        Get
            Return {"Subunitati", "PlanCont", "SablonSalarii"}
        End Get
    End Property

    Public Overrides Sub Reset()
        MyBase.Reset()
        _set = Nothing
        _planContRows = Nothing
        _accessPartners = Nothing
    End Sub

    Friend Overrides Sub VisitReadState(p_state As AvcReadState, p_context As AvcContext)
        p_state.Value(NameOf(_set), _set)
        p_state.Value(NameOf(_planContRows), _planContRows)
        p_state.PartnerRows(NameOf(_accessPartners), _accessPartners)
    End Sub

    Public Overrides Sub ReadAccess(k_context As AvcContext)
        _set = AvcStatReader.Read(k_context)
        _planContRows = AvcPlanContReader.Read(k_context)
        _accessPartners = AvcOperatiiReader.ReadAllPartners(k_context)
        AccessRows = _set.Headers.Count
        RowsToWrite = _set.Headers.Count
    End Sub

    ' ── what the target holds ───────────────────────────────────────────────────

    Private Shared Function ReadExisting(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As HashSet(Of (IdUnitate As Integer, Stat As Integer))
        Dim k_result As New HashSet(Of (IdUnitate As Integer, Stat As Integer))()
        Using k_cmd As New MySqlCommand("SELECT `IdUnitateAccess`, `IdSalariiAccess` FROM `TZ_Salarii` WHERE `IdUnitateAccess` IS NOT NULL AND `IdSalariiAccess` IS NOT NULL", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Add((k_reader.GetInt32(0), k_reader.GetInt32(1)))
                End While
            End Using
        End Using
        Return k_result
    End Function

    ' Slice AV04-01: the template rows the pay rolls can link to: the ones the target holds with their Access keys, and the ones the step «Șabloane de
    ' salarii» brings in this run (what this run writes wins).
    Private Shared Function TemplateRows(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) _
        As Dictionary(Of (IdUnitate As Integer, Fel As String, Id As Long), AvcSalTemplateRef)
        Dim k_result = AvcSalTemplateRef.LoadByAccessKeys(k_cn, k_transaction, k_context.TargetDatabase)
        For Each k_pair In k_context.SalaryTemplate
            k_result(k_pair.Key) = k_pair.Value
        Next
        Return k_result
    End Function

    ' The plan against the target. k_preview (verification only) adds what the earlier steps of the run will write. Server I/O: logs and rethrows.
    Private Function BuildPlan(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                               k_existing As HashSet(Of (IdUnitate As Integer, Stat As Integer)), k_preview As AvcContext) As AvcStatPlan
        Try
            Dim k_chapters As New Dictionary(Of Integer, String)()
            For Each k_pair In AvcSubunitStore.UnitMap(k_cn, k_transaction)
                k_chapters(k_pair.Key) = k_pair.Value.Capitol
            Next
            If k_preview IsNot Nothing Then
                For Each k_pair In k_preview.PlannedSubunits
                    k_chapters.TryAdd(k_pair.Key, k_pair.Value.Capitol)
                Next
            End If
            Dim k_target As New AvcStatTarget() With {
                .Lookups = AvcOperatiiLookups.Load(k_cn, k_transaction, _planContRows, _accessPartners, k_context.Codes, k_preview),
                .Template = TemplateRows(k_context, k_cn, k_transaction),
                .Chapters = k_chapters,
                .ClsfF = AvcPlanContLookups.Load(k_cn, k_transaction, k_context.CommonDatabase).ClsfF,
                .Existing = k_existing}
            Return AvcStatPlanner.Build(_set, k_target, AddressOf k_context.UnitLabel)
        Catch ex As Exception
            GlobalErrorLog.Write("AvcStatSalariiStep.BuildPlan", ex)
            Throw
        End Try
    End Function

    ' ── verification ────────────────────────────────────────────────────────────

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«State de salarii» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.MissingTables.Count > 0 Then
                Dim k_missing As String = String.Join("; ", _set.MissingTables.GroupBy(Function(k_m) k_m.IdUnitate).
                    Select(Function(k_g) $"unitatea {k_context.UnitLabel(k_g.Key)}: {String.Join(", ", k_g.Select(Function(k_m) k_m.Table))}"))
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Informativ, AccessTable, String.Empty, "Fișiere Access fără unele tabele ale statelor: " & k_missing & "."))
            End If
            If _set.IsEmpty Then
                RowsToWrite = 0
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Salarii", String.Empty, "Access nu are niciun stat de salarii; nu se scrie nimic."))
                Return k_findings
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, AccessTable, String.Empty, "Coloane lipsă în Access: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If
            CheckTarget(k_findings, k_context, k_cn)
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings

            Dim k_existing = ReadExisting(k_cn, Nothing)
            If TemplateRows(k_context, k_cn, Nothing).Count = 0 AndAlso _set.Headers.Any(Function(k_h) Not k_existing.Contains((k_h.IdUnitate, k_h.IdSalarii))) Then
                k_findings.Add(New Finding(AvcKinds.PAS_DEPENDENT, FindingClass.Blocant, "TZ_Salarii", String.Empty,
                                           "Nu există șabloane de salarii de care să se lege ștatele: în bază nu sunt șabloane cu numerele din Access, iar pasul " &
                                           "«Șabloane de salarii» nu aduce niciunul în această rulare. Bifați pasul «Șabloane de salarii»."))
                Return k_findings
            End If

            Dim k_plan As AvcStatPlan = BuildPlan(k_context, k_cn, Nothing, k_existing, k_context)
            If k_plan.UnitsWithoutSubunit.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_LIPSA, FindingClass.Blocant, "TZ_Salarii", "IdSubunitate",
                                           $"Unitățile {String.Join(", ", k_plan.UnitsWithoutSubunit.Select(Function(k_u) k_context.UnitLabel(k_u)))} au nevoie de subunități. " &
                                           "Bifați pasul «Subunități» în aceeași migrare sau creați-le înainte."))
            End If
            For Each k_pair In k_plan.Problems
                Dim k_detail As String = String.Join(vbLf, k_pair.Value.Take(200)) & If(k_pair.Value.Count > 200, vbLf & $"… și încă {k_pair.Value.Count - 200}.", String.Empty)
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.STAT_INVALID, FindingClass.Blocant, "TZ_Salarii", String.Empty,
                                           $"{k_pair.Value.Count} rânduri de stat NU se pot migra: {k_pair.Key}", k_pair.Value.Count).WithDetail(k_detail), k_plan.ProblemSources(k_pair.Key)))
            Next
            k_plan.Partners.AddFindings(k_findings, k_context, "TZ_Salarii_Stat", AccessNumbers)
            AddNotes(k_findings, k_context, k_plan)
            Plan(k_context, k_plan)
            RowsToWrite = k_plan.Stats.Count
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Salarii", String.Empty, Summary(k_plan), RowsToWrite))
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcStatSalariiStep.Verify", ex)
            Throw
        End Try
    End Function

    ' The tables the plan reads, and every column the write fills.
    Private Shared Sub CheckTarget(k_findings As List(Of Finding), k_context As AvcContext, k_cn As MySqlConnection)
        Dim k_db = k_context.TargetDatabase
        For Each k_table In {"TZ_Subunitati", "TZ_PlanCont", "Clasificatii", "Parteneri"}
            If Not AvcSql.TableExists(k_cn, k_db, k_table) Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, k_table, String.Empty, $"Tabelul «{k_table}» nu există în «{k_db}»."))
            End If
        Next
        For Each k_pair In {
            ("TZ_SablonSalarii", New String() {"IDS"}),
            ("TZ_SablonSalariiLinie", New String() {"IDL", "IDS"}),
            ("TZ_Salarii", New String() {"IdSalariiH", "IdSubunitate", "ClsfF", "An", "Luna", "Explicatie", "Zecimale", "IdUnitateAccess", "IdSalariiAccess", "CreatedAt"}),
            ("TZ_Salarii_Stat", New String() {"IdSalarii", "IdSalariiH", "IDS", "IdClsf", "Explicatie", "IdContDebit", "IdPartDebit", "IdContCredit", "IdPartCredit", "Suma", "IdxAccess", "CreatedAt"}),
            ("TZ_Salarii_Stat_Linii", New String() {"IdSalariiLinie", "IdSalarii", "IDL", "Fel", "IDLVA", "Explicatie", "IdContDebit", "IdPartDebit", "IdContCredit", "IdPartCredit", "EsteCM", "Suma", "Ordine", "IdxAccess", "CreatedAt"}),
            ("TZ_SalariiEdusal", New String() {"IdSalariiLinie", "IdSalariiH", "IdClsf", "NrOP", "DataOP", "IbanPlatitor", "CuiBeneficiar", "DenBeneficiar", "IbanBeneficiar", "Suma", "Explicatie", "IdUnitateAccess", "IdEdusalAccess", "CreatedAt"})}
            For Each k_column In AvcSql.MissingColumns(k_cn, k_db, k_pair.Item1, k_pair.Item2)
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, k_pair.Item1, k_column,
                                           $"Coloana «{k_column}» nu există în «{k_pair.Item1}» din «{k_db}». " & AvcSchemaKeys.SalaryScriptNeeded("Tabelele salariilor nu au forma cerută.")))
            Next
        Next
    End Sub

    ' What is brought as it is but should be looked at.
    Private Shared Sub AddNotes(k_findings As List(Of Finding), k_context As AvcContext, k_plan As AvcStatPlan)
        AddNote(k_findings, k_context, k_plan.WithoutPcLine, FindingClass.Atentie, "TZ_SalariiEdusal",
                "plăți EDUSAL vechi fără linie PC în stat: se aduc doar cu legătura spre stat; nu se creează nicio linie")
        AddNote(k_findings, k_context, k_plan.EmptyAmounts, FindingClass.Atentie, "TZ_Salarii_Stat",
                "rânduri ANG fără sumă în Access: suma rămâne goală")
        AddNote(k_findings, k_context, k_plan.OtherMonth, FindingClass.Atentie, "TZ_Salarii_Stat",
                "rânduri ANG cu altă lună sau formă decât antetul: se păstrează cele din antet, ca în Access")
        If k_plan.Existing.Count > 0 Then
            k_findings.Add(k_context.FindingRows.Link(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Atentie, "TZ_Salarii", String.Empty,
                                       $"{k_plan.Existing.Count} state există deja în țintă și rămân neschimbate.", k_plan.Existing.Count), k_plan.Existing.Select(Function(k_h) k_h.SourceRow)))
        End If
    End Sub

    Private Shared Sub AddNote(k_findings As List(Of Finding), k_context As AvcContext, k_rows As List(Of (Text As String, Source As AvcSourceRow)),
                               k_class As FindingClass, k_table As String, k_message As String)
        If k_rows.Count = 0 Then Return
        k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.STAT_INVALID, k_class, k_table, String.Empty, k_message, k_rows.Count).
            WithDetail(String.Join(vbLf, k_rows.Take(200).Select(Function(k_r) k_r.Text))), k_rows.Select(Function(k_r) k_r.Source)))
    End Sub

    ' What this step will write, for the verification of «Operații».
    Private Shared Sub Plan(k_context As AvcContext, k_plan As AvcStatPlan)
        For Each k_stat In k_plan.Stats
            Dim k_unit As Integer = k_stat.Header.IdUnitate
            Dim k_number As Integer = k_stat.Header.IdSalarii
            k_context.PlannedPayroll.Headers((k_unit, k_number)) = Nothing
            For Each k_ang In k_stat.Ang
                k_context.PlannedPayroll.Rows((k_unit, k_number, "ANG", k_ang.Row.Idx)) = Nothing
                For Each k_line In k_ang.Lines
                    k_context.PlannedPayroll.Rows((k_unit, k_number, k_line.Row.Fel, k_line.Row.Idx)) = Nothing
                Next
            Next
        Next
        k_context.PlannedPartners.UnionWith(k_plan.Partners.ToAdd.Keys)
    End Sub

    Private Function Summary(k_plan As AvcStatPlan) As String
        Return $"{k_plan.Stats.Count} state, {k_plan.AngCount()} rânduri ANG, {k_plan.LineCount("VA")} VA, {k_plan.LineCount("PC")} PC, {k_plan.LineCount("PN")} PN, " &
               $"{k_plan.EdusalCount()} plăți EDUSAL ▸ TZ_Salarii / TZ_Salarii_Stat / TZ_Salarii_Stat_Linii / TZ_SalariiEdusal " &
               $"(Access: {_set.Headers.Count} state, {_set.Rows.Count} rânduri, {_set.Edusal.Count} plăți EDUSAL)."
    End Function

    ' ── write ───────────────────────────────────────────────────────────────────

    Private Shared Function OrNull(k_value As Date?) As Object
        Return If(k_value.HasValue, CObj(k_value.Value), Nothing)
    End Function

    Private Shared Function TextOrNull(k_value As String) As Object
        Return If(k_value.Length > 0, k_value, Nothing)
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
            If _set Is Nothing Then Throw New InvalidOperationException("«State de salarii» nu a fost citit din Access.")
            If _set.IsEmpty Then
                k_progress.Report("«TZ_Salarii»: Access nu are state de salarii, nimic de scris.")
                Return Tables.Select(Function(k_t) New AvcWritten(k_t, 0)).ToList()
            End If
            ' The steps before this one wrote inside this transaction: their rows are found now.
            Dim k_plan As AvcStatPlan = BuildPlan(k_context, k_cn, k_transaction, ReadExisting(k_cn, k_transaction), Nothing)
            If k_plan.UnitsWithoutSubunit.Count > 0 Then
                Throw New InvalidOperationException($"Unitățile {String.Join(", ", k_plan.UnitsWithoutSubunit.Select(Function(k_u) k_context.UnitLabel(k_u)))} nu au subunitate.")
            End If
            If k_plan.Problems.Count > 0 Then
                Dim k_first = k_plan.Problems.First()
                Throw New InvalidOperationException($"Ștatele nu se pot scrie: {k_first.Key} ({k_first.Value.Count} rânduri, primul: {k_first.Value(0)}). Verificați din nou.")
            End If
            Dim k_newPartners As Dictionary(Of String, Integer) =
                k_plan.Partners.Apply(k_context, k_cn, k_transaction, k_dump, k_progress, k_cancel, "TZ_Salarii_Stat", AccessNumbers)
            k_dump.WriteComment("TZ_Salarii", "Fostele SalariiH / Salarii / SalariiVA / SalariiPC / SalariiPN / SalariiED; CreatedAt = DTQ din Access (gol unde nu există); numerele Access în coloanele *Access.")
            Dim k_count As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
            For Each k_table In Tables
                k_count(k_table) = 0
            Next
            Dim k_done As Integer = 0
            ' Slice AV19-04: the statements go out in groups, see AvcBatch.
            Dim k_batch As New AvcBatch(k_cn, k_transaction, k_dump)
            For Each k_stat In k_plan.Stats
                k_cancel.ThrowIfCancellationRequested()
                k_done += 1
                k_context.Tick(k_done, k_plan.Stats.Count, "«TZ_Salarii»: state")
                WriteStat(k_stat, k_newPartners, k_batch, k_count)
            Next
            k_batch.Flush()
            k_dump.FlushAll()
            k_progress.Report($"«TZ_Salarii»: {k_count("TZ_Salarii")} state, {k_count("TZ_Salarii_Stat")} rânduri ANG, {k_count("TZ_Salarii_Stat_Linii")} linii, " &
                              $"{k_count("TZ_SalariiEdusal")} plăți EDUSAL (confirmate la COMMIT).")
            Dim k_written As List(Of AvcWritten) = Tables.Select(Function(k_t) New AvcWritten(k_t, k_count(k_t))).ToList()
            If k_newPartners.Count > 0 Then k_written.Add(New AvcWritten("Parteneri", k_newPartners.Count))
            Return k_written
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcStatSalariiStep.Write", ex)
            Throw
        End Try
    End Function

    ' One pay roll: header, ANG rows, then their VA, PC and PN lines (a PC line takes the key of the VA line it pays), then the Edusal payments.
    ' Slice AV19-04: through the batch; the keys of the new rows stay in session variables.
    Private Shared Sub WriteStat(k_stat As AvcStatPlanStat, k_new As Dictionary(Of String, Integer), k_batch As AvcBatch, k_count As Dictionary(Of String, Integer))
        Dim k_header As AvcStatHeaderRow = k_stat.Header
        Dim k_idSalariiH As AvcRef = k_batch.Insert("TZ_Salarii", $"statul Access {k_header.IdSalarii}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
            {"IdSubunitate", k_stat.IdSubunitate.Value}, {"ClsfF", k_stat.ClsfF}, {"An", k_stat.An}, {"Luna", k_stat.Luna}, {"Explicatie", k_header.Explicatie},
            {"Zecimale", If(k_header.Zec2.Value, 2, 0)}, {"IdUnitateAccess", k_header.IdUnitate}, {"IdSalariiAccess", k_header.IdSalarii},
            {"CreatedAt", OrNull(k_header.Dtq)}}, True)
        k_count("TZ_Salarii") += 1
        Dim k_lineIds As New Dictionary(Of AvcStatPlanRow, AvcRef)()
        For Each k_ang In k_stat.Ang
            Dim k_row As AvcStatRow = k_ang.Row
            Dim k_idSalarii As AvcRef = k_batch.Insert("TZ_Salarii_Stat", $"statul Access {k_header.IdSalarii}, articolul {k_row.Idx}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                {"IdSalariiH", k_idSalariiH}, {"IDS", k_ang.Template.IDS.Value}, {"IdClsf", k_ang.IdClsf}, {"Explicatie", k_row.Explicatie},
                {"IdContDebit", k_ang.IdContDebit.Value}, {"IdPartDebit", PartnerValue(k_ang.PartDebit, k_new)},
                {"IdContCredit", k_ang.IdContCredit.Value}, {"IdPartCredit", PartnerValue(k_ang.PartCredit, k_new)},
                {"Suma", If(k_row.Valoare.HasValue, CObj(k_row.Valoare.Value), Nothing)}, {"IdxAccess", k_row.Idx}, {"CreatedAt", OrNull(k_row.Dtq)}}, True)
            k_count("TZ_Salarii_Stat") += 1
            For Each k_line In k_ang.Lines.OrderBy(Function(k_l) If(k_l.Row.Fel = "VA", 0, If(k_l.Row.Fel = "PC", 1, 2)))
                Dim k_item As AvcStatRow = k_line.Row
                k_lineIds(k_line) = k_batch.Insert("TZ_Salarii_Stat_Linii", $"statul Access {k_header.IdSalarii}, linia {k_item.Fel} {k_item.Idx}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdSalarii", k_idSalarii}, {"IDL", k_line.Template.IDL.Value},
                    {"Fel", AvcPayrollKeys.LineType(k_item.Fel)}, {"IDLVA", If(k_line.PaysVa Is Nothing, Nothing, CObj(k_lineIds(k_line.PaysVa)))},
                    {"Explicatie", k_item.Explicatie}, {"IdContDebit", k_line.IdContDebit.Value}, {"IdPartDebit", PartnerValue(k_line.PartDebit, k_new)},
                    {"IdContCredit", k_line.IdContCredit.Value}, {"IdPartCredit", PartnerValue(k_line.PartCredit, k_new)},
                    {"EsteCM", If(k_line.Template.EsteCM, 1, 0)}, {"Suma", k_item.Valoare.Value}, {"Ordine", k_line.Template.Ordine}, {"IdxAccess", k_item.Idx},
                    {"CreatedAt", OrNull(k_item.Dtq)}}, True)
                k_count("TZ_Salarii_Stat_Linii") += 1
            Next
        Next
        For Each k_payment In k_stat.Edusal
            Dim k_row As AvcStatEdusalRow = k_payment.Row
            ' Exactly one of the two keys: the PC line, or (old Access payment) the pay roll. SalariiED has no DTQ: CreatedAt stays empty.
            k_batch.Insert("TZ_SalariiEdusal", $"statul Access {k_header.IdSalarii}, plata EDUSAL {k_row.IdEdusal}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                {"IdSalariiLinie", If(k_payment.Line Is Nothing, Nothing, CObj(k_lineIds(k_payment.Line)))},
                {"IdSalariiH", If(k_payment.Line Is Nothing, CObj(k_idSalariiH), Nothing)},
                {"IdClsf", k_payment.IdClsf}, {"NrOP", k_row.NrDoc}, {"DataOP", OrNull(k_row.DataOp)}, {"IbanPlatitor", k_row.ContP},
                {"CuiBeneficiar", TextOrNull(k_row.CuiB)}, {"DenBeneficiar", TextOrNull(k_row.DenB)}, {"IbanBeneficiar", k_row.ContB},
                {"Suma", k_row.Suma.Value}, {"Explicatie", TextOrNull(k_row.Explicatie)},
                {"IdUnitateAccess", k_row.IdUnitate}, {"IdEdusalAccess", k_row.IdEdusal}, {"CreatedAt", Nothing}})
            k_count("TZ_SalariiEdusal") += 1
        Next
    End Sub

End Class
