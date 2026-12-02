Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 2, step «Operatii» (slice AV02-01): the Access <c>NoteC</c>, <c>Documente</c>, <c>Oper</c>, <c>Debit</c> and <c>Credit</c> become <c>TZ_NoteC</c>,
''' <c>TZ_Documente</c>, <c>TZ_Oper</c>, <c>TZ_Debit</c> and <c>TZ_Credit</c> of the subunit of the unit. NO INVOICE is moved here.
''' </summary>
''' <remarks>
''' <para>
''' Verification resolves subunits, accounts and journals against the target and the plans of earlier selected steps.
''' The writer resolves their actual IDs inside the transaction. Partners and classifications must already be in the target.
''' Slice ME01-44: nothing is left behind: an operation that cannot be resolved, a row without its parent, a note without documents, a line without an
''' exact amount or a unit without one of the five tables is named by the verification and STOPS the migration, at the write too.
''' </para>
''' <para>
''' The Access ids are kept in <c>IdDocumentAccess</c> / <c>IdOperatieAccess</c> (and the salary links in <c>IdSalariiAccess</c> / <c>IdxAccess</c>), so a repeat adds only what is missing.
''' <c>CreatedAt</c> takes the Access <c>DTQ</c>.
''' </para>
''' <para>
''' Slice AV04-01: an operation with a template (<c>IDA</c>) gets <c>IdSablon</c> and, when exactly one line of that template has its debit and its
''' credit account, <c>IdSablonLinie</c> (<see cref="AvcSablonLinks"/>). The others are written with what is certain and listed by the verification.
''' </para>
''' <para>
''' Slice AV03-10: a salary document and a salary operation (<c>Fel</c> ANG / VA / PC / PN) are saved only with the key of their pay roll and pay-roll row
''' (<c>IdSalariiH</c>, <c>IdSalarii</c> / <c>IdSalariiLinie</c>), found by <c>Documente.IDSalarii</c> + <c>Fel</c> + <c>Oper.IDX</c>; without it they are
''' left out, which stops the migration.
''' </para>
''' <para>
''' LAST STATEMENT: the links of the invoices (<c>EF_PrimiteOperatii</c>) keep the Access operation number in their own column <c>IdOperatieAccess</c>; <c>IdOperatie</c> is the key of
''' the operation (<c>TZ_Oper.IdOper</c>). The statement sets <c>IdOperatie</c> for every link that has an Access number, matching the operation by Access number + unit
''' (<c>IdUnitate</c> = the Access unit of the subunit). It reads only <c>IdOperatieAccess</c>, so it is safe on every run and in any order with the import of the invoices, and K-BOT links
''' (<c>IdOperatieAccess</c> NULL) are never touched. Needs <c>sql/00EF_66_primite_operatii_id_access.sql</c>.
''' </para>
''' </remarks>
Friend NotInheritable Class AvcOperatiiStep
    Inherits AvcStep

    Private Shared ReadOnly Tables As String() = {"TZ_NoteC", "TZ_Documente", "TZ_Oper", "TZ_Debit", "TZ_Credit"}

    Private _set As AvcOperatiiSet
    ' Slice ME01-39: the 10.03.06 template keys of the unit files; a salary operation on one of them stops the migration.
    Private _special As HashSet(Of (IdUnitate As Integer, Fel As String, Id As Long))
    Private _planContRows As AvcPlanContSet
    ' Slice AV04-01: the Access operation templates, where the template line of an operation is found.
    Private _templates As AvcSablonSet

    Public Overrides ReadOnly Property Key As String
        Get
            Return "Operatii"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 2 - Introducere date"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Operații contabile (note, documente, operații, debit, credit)"
        End Get
    End Property

    Public Overrides ReadOnly Property WritesPartners As Boolean
        Get
            Return True
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcOperatiiReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return Tables
        End Get
    End Property

    Public Overrides ReadOnly Property DependsOn As IReadOnlyList(Of String)
        Get
            Return {"Subunitati", "PlanCont", "Jurnale"}
        End Get
    End Property

    Public Overrides Sub Reset()
        MyBase.Reset()
        _set = Nothing
        _planContRows = Nothing
        _special = Nothing
        _templates = Nothing
    End Sub

    Friend Overrides Sub VisitReadState(p_state As AvcReadState, p_context As AvcContext)
        p_state.Value(NameOf(_set), _set)
        p_state.Value(NameOf(_special), _special)
        p_state.Value(NameOf(_planContRows), _planContRows)
        p_state.Value(NameOf(_templates), _templates)
    End Sub

    Public Overrides Sub ReadAccess(k_context As AvcContext)
        _set = AvcOperatiiReader.Read(k_context)
        _planContRows = AvcPlanContReader.Read(k_context)
        _special = AvcSal100306.ReadAllTemplateKeys(k_context)
        _templates = AvcSablonReader.Read(k_context)
        AccessRows = _set.Operatii.Count
        RowsToWrite = _set.Operatii.Count
    End Sub

    ' ── the plan ────────────────────────────────────────────────────────────────

    Private Shared Sub ReadPairs(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_sql As String, k_each As Action(Of MySqlDataReader))
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_each(k_reader)
                End While
            End Using
        End Using
    End Sub

    Private Shared Function Key2(k_a As Integer, k_b As String) As String
        Return k_a.ToString(CultureInfo.InvariantCulture) & "|" & k_b
    End Function

    ''' <summary>Resolves operations without writing. The same lookups give the same plan.</summary>
    Private Function BuildPlan(k_look As AvcOperatiiLookups, k_context As AvcContext, k_payroll As AvcPayrollKeys, k_links As AvcSablonLinks) As AvcOperatiiPlan
        Dim k_plan As New AvcOperatiiPlan() With {.UnitName = AddressOf k_context.UnitLabel}
        Dim k_notes = _set.Note.GroupBy(Function(k_n) Key2(k_n.IdUnitate, k_n.NumarNC.ToString(CultureInfo.InvariantCulture))).ToDictionary(Function(k_g) k_g.Key, Function(k_g) k_g.First(), StringComparer.Ordinal)
        Dim k_opsByDoc = _set.Operatii.Where(Function(k_o) k_o.IdDocument.HasValue).GroupBy(Function(k_o) Key2(k_o.IdUnitate, k_o.IdDocument.Value.ToString(CultureInfo.InvariantCulture))).
            ToDictionary(Function(k_g) k_g.Key, Function(k_g) k_g.ToList(), StringComparer.Ordinal)
        Dim k_debit = _set.Debit.GroupBy(Function(k_l) Key2(k_l.IdUnitate, k_l.IdOperatie.ToString(CultureInfo.InvariantCulture))).ToDictionary(Function(k_g) k_g.Key, Function(k_g) k_g.ToList(), StringComparer.Ordinal)
        Dim k_credit = _set.Credit.GroupBy(Function(k_l) Key2(k_l.IdUnitate, k_l.IdOperatie.ToString(CultureInfo.InvariantCulture))).ToDictionary(Function(k_g) k_g.Key, Function(k_g) k_g.ToList(), StringComparer.Ordinal)
        AvcOperatiiChecks.Run(_set, k_plan)
        For Each k_op In _set.Operatii.Where(Function(k_o) Not k_o.IdDocument.HasValue)
            k_plan.Omit("Operații fără document în Access", k_plan.Describe(k_op), {k_op.SourceRow})
        Next

        Dim k_groups = _set.Documente.GroupBy(Function(k_d) New With {k_d.IdUnitate, .Nota = k_d.NumarNC.GetValueOrDefault(0)})
        For Each k_group In k_groups.OrderBy(Function(k_g) k_g.Key.IdUnitate).ThenBy(Function(k_g) k_g.Key.Nota)
            Dim k_sub As (IdSubunitate As Integer?, SursaSector As String) = (CType(Nothing, Integer?), String.Empty)
            If Not k_look.Subunits.TryGetValue(k_group.Key.IdUnitate, k_sub) Then
                k_plan.UnitatiFaraSubunitate.Add(k_group.Key.IdUnitate)
                Continue For
            End If
            If k_group.Key.Nota = 0 Then
                For Each k_doc In k_group
                    k_plan.Omit("Documente fără număr de notă contabilă", $"{k_doc.NumarDocument} (unitatea {k_context.UnitLabel(k_doc.IdUnitate)})", DocumentSources(k_doc, k_opsByDoc))
                Next
                Continue For
            End If
            Dim k_noteRow As AvcNotaRow = Nothing
            k_notes.TryGetValue(Key2(k_group.Key.IdUnitate, k_group.Key.Nota.ToString(CultureInfo.InvariantCulture)), k_noteRow)
            If k_noteRow Is Nothing OrElse Not k_noteRow.DataNc.HasValue Then
                Dim k_why As String = If(k_noteRow Is Nothing, "Documente cu un număr de notă care nu există în «NoteC»", "Documente ale unei note fără dată în «NoteC»")
                For Each k_doc In k_group
                    k_plan.Omit(k_why, $"{k_doc.NumarDocument}, nota {k_group.Key.Nota.ToString(CultureInfo.InvariantCulture)} (unitatea {k_context.UnitLabel(k_doc.IdUnitate)})",
                                DocumentSources(k_doc, k_opsByDoc))
                Next
                Continue For
            End If
            Dim k_nota As New AvcPlanNota() With {
                .IdUnitate = k_group.Key.IdUnitate, .IdSubunitate = k_sub.IdSubunitate, .NumarNC = k_group.Key.Nota, .DataNc = k_noteRow.DataNc}
            For Each k_doc In k_group.OrderBy(Function(k_d) k_d.IdDocument)
                Dim k_planDoc As New AvcPlanDoc() With {.Row = k_doc}
                Dim k_ops As List(Of AvcOperRow) = Nothing
                If Not k_opsByDoc.TryGetValue(Key2(k_doc.IdUnitate, k_doc.IdDocument.ToString(CultureInfo.InvariantCulture)), k_ops) Then k_ops = New List(Of AvcOperRow)()
                If Not k_doc.DataDocument.HasValue Then
                    k_plan.Omit("Documente fără dată", $"{k_doc.NumarDocument} (unitatea {k_context.UnitLabel(k_doc.IdUnitate)})", DocumentSources(k_doc, k_opsByDoc))
                    Continue For
                End If
                If k_doc.IdSalarii.HasValue Then
                    Dim k_idSalariiH As Integer? = Nothing
                    If Not k_payroll.Headers.TryGetValue((k_doc.IdUnitate, k_doc.IdSalarii.Value), k_idSalariiH) Then
                        k_plan.OmitSalary("Documente de salarii al căror stat nu se migrează (pasul «State de salarii»)",
                                          $"{k_doc.NumarDocument} (unitatea {k_context.UnitLabel(k_doc.IdUnitate)}), statul {k_doc.IdSalarii.Value.ToString(CultureInfo.InvariantCulture)}",
                                          DocumentSources(k_doc, k_opsByDoc))
                        Continue For
                    End If
                    k_planDoc.IdSalariiH = k_idSalariiH
                End If
                For Each k_op In k_ops.OrderBy(Function(k_o) k_o.IdOperatie)
                    Dim k_planOp = ResolveOperation(k_op, k_doc, k_look, k_debit, k_credit, k_payroll, k_links, k_plan)
                    If k_planOp IsNot Nothing Then k_planDoc.Operatii.Add(k_planOp)
                Next
                If k_planDoc.Operatii.Count = 0 Then
                    If k_ops.Count = 0 Then k_plan.Omit("Documente fără operații", $"{k_doc.NumarDocument} (unitatea {k_context.UnitLabel(k_doc.IdUnitate)})", {k_doc.SourceRow})
                    Continue For
                End If
                k_nota.Documente.Add(k_planDoc)
            Next
            If k_nota.Documente.Count > 0 Then k_plan.Note.Add(k_nota)
        Next
        Return k_plan
    End Function

    ' Slice ME01-40: the Access rows of a document that is left out: the document and its operations.
    Private Shared Function DocumentSources(k_doc As AvcDocumentRow, k_opsByDoc As Dictionary(Of String, List(Of AvcOperRow))) As List(Of AvcSourceRow)
        Dim k_result As New List(Of AvcSourceRow) From {k_doc.SourceRow}
        Dim k_ops As List(Of AvcOperRow) = Nothing
        If k_opsByDoc.TryGetValue(Key2(k_doc.IdUnitate, k_doc.IdDocument.ToString(CultureInfo.InvariantCulture)), k_ops) Then
            k_result.AddRange(k_ops.Select(Function(k_o) k_o.SourceRow))
        End If
        Return k_result
    End Function

    ' Slice ME01-40: the operation with whatever debit and credit lines it has.
    Private Shared Function OperationSources(k_op As AvcOperRow, k_debitLines As List(Of AvcLinieRow), k_creditLines As List(Of AvcLinieRow)) As List(Of AvcSourceRow)
        Dim k_result As New List(Of AvcSourceRow) From {k_op.SourceRow}
        If k_debitLines IsNot Nothing Then k_result.AddRange(k_debitLines.Select(Function(k_l) k_l.SourceRow))
        If k_creditLines IsNot Nothing Then k_result.AddRange(k_creditLines.Select(Function(k_l) k_l.SourceRow))
        Return k_result
    End Function

    Private Shared Function ResolveOperation(k_op As AvcOperRow, k_doc As AvcDocumentRow, k_look As AvcOperatiiLookups,
                                             k_debit As Dictionary(Of String, List(Of AvcLinieRow)), k_credit As Dictionary(Of String, List(Of AvcLinieRow)),
                                             k_payroll As AvcPayrollKeys, k_links As AvcSablonLinks, k_plan As AvcOperatiiPlan) As AvcPlanOper
        Dim k_result As New AvcPlanOper() With {.Row = k_op}
        Dim k_pending As New AvcPartnerPending()
        If AvcPayrollKeys.IsSalaryKind(k_op.Fel) Then
            Dim k_refusal As String = LinkPayroll(k_result, k_doc, k_payroll)
            If k_refusal.Length > 0 Then
                k_plan.OmitSalary(k_refusal, k_plan.Describe(k_op), {k_op.SourceRow, k_doc.SourceRow})
                Return Nothing
            End If
        End If
        If Not k_op.DataOperatie.HasValue Then
            k_plan.Omit("Operații fără dată", k_plan.Describe(k_op), {k_op.SourceRow})
            Return Nothing
        End If
        Dim k_journal As Integer?
        If Not k_look.Jurnale.TryGetValue(k_op.CodJurnal, k_journal) Then
            k_plan.Omit($"Jurnalul «{k_op.CodJurnal}» nu este în «TZ_Jurnale» (pasul «Jurnale»)", k_plan.Describe(k_op), {k_op.SourceRow})
            Return Nothing
        End If
        k_result.IdJurnal = k_journal
        If k_op.IdClsfAccess.HasValue Then
            Dim k_clsf As Integer
            If Not k_look.TryClassification(k_op.IdUnitate, k_op.IdClsfAccess.Value, k_clsf) Then
                k_plan.Omit("Clasificație negăsită în Clasificatii la unitate și la unitatea-părinte (le aduce pasul «Unități și clasificații»)", k_plan.Describe(k_op), {k_op.SourceRow})
                Return Nothing
            End If
            k_result.IdClsf = k_clsf
        End If
        Dim k_key As String = Key2(k_op.IdUnitate, k_op.IdOperatie.ToString(CultureInfo.InvariantCulture))
        Dim k_d As List(Of AvcLinieRow) = Nothing
        Dim k_c As List(Of AvcLinieRow) = Nothing
        Dim k_hasDebit As Boolean = k_debit.TryGetValue(k_key, k_d)
        Dim k_hasCredit As Boolean = k_credit.TryGetValue(k_key, k_c)
        If Not k_hasDebit OrElse Not k_hasCredit Then
            k_plan.Omit("Operații fără linii de debit sau de credit", k_plan.Describe(k_op), OperationSources(k_op, k_d, k_c))
            Return Nothing
        End If
        If k_d.Concat(k_c).Any(Function(k_l) k_l.BadAmount) Then
            k_plan.Omit("Linii de debit sau de credit fără sumă ori cu o sumă care nu are cel mult două zecimale", k_plan.Describe(k_op), OperationSources(k_op, k_d, k_c))
            Return Nothing
        End If
        For Each k_pair In {Tuple.Create(k_d, k_result.Debit), Tuple.Create(k_c, k_result.Credit)}
            For Each k_line In k_pair.Item1
                Dim k_idCont As Integer?
                If Not k_look.TryAccount(k_line.IdUnitate, k_line.SimbolCont, k_idCont) Then
                    k_plan.Omit($"Contul «{k_line.SimbolCont}» nu este în «TZ_PlanCont» (pasul «Plan de conturi»)", k_plan.Describe(k_op),
                                {k_op.SourceRow, k_line.SourceRow})
                    Return Nothing
                End If
                ' slice ME01-36 / ME01-44: by code, else by tax code, else added (AvcPartnerChanges)
                Dim k_partner As AvcPartnerAnswer = AvcPartnerChanges.Find(k_look, k_line.IdUnitate, k_line.CodPartener, k_line.SourceRow, k_pending)
                If k_partner.Refusal.Length > 0 Then
                    k_plan.Omit(k_partner.Refusal, k_plan.Describe(k_op) & " – " & k_partner.Who, {k_op.SourceRow, k_line.SourceRow, k_partner.AccessSource})
                    Return Nothing
                End If
                k_pair.Item2.Add(New AvcPlanLinie() With {.IdCont = k_idCont, .IdPartener = k_partner.IdPartener, .NewPartnerKey = k_partner.NewKey, .Suma = k_line.Suma})
            Next
        Next
        If k_result.Debit.Sum(Function(k_l) k_l.Suma) <> k_result.Credit.Sum(Function(k_l) k_l.Suma) Then
            k_plan.Omit("Operații cu debitul diferit de credit", k_plan.Describe(k_op), OperationSources(k_op, k_d, k_c))
            Return Nothing
        End If
        ' the allocations to another partner count only for operations that are kept
        k_plan.Partners.Commit(k_pending, k_op.IdUnitate, k_op.IdOperatie, k_op.SourceRow)
        k_links.Apply(k_result, k_d, k_c, k_plan)
        Return k_result
    End Function

    ' Slice AV04-01: True when an Access operation was made from a template, so the template keys are needed.
    Private Function HasTemplates() As Boolean
        Return _set.Operatii.Any(Function(k_o) k_o.Ida.HasValue)
    End Function

    ' Slice AV03-10: puts on a salary operation the key of its pay-roll row (Access Documente.IDSalarii + Oper.Fel + Oper.IDX). Returns why it
    ' cannot be done; empty = done.
    Private Shared Function LinkPayroll(k_result As AvcPlanOper, k_doc As AvcDocumentRow, k_payroll As AvcPayrollKeys) As String
        Dim k_op As AvcOperRow = k_result.Row
        Dim k_kind As String = AvcPayrollKeys.Kind(k_op.Fel)
        If Not k_doc.IdSalarii.HasValue Then Return "Operații de salarii pe un document fără stat (Documente.IDSalarii gol)"
        If AvcPayrollKeys.Kind(k_doc.Fel) <> k_kind Then Return "Operații de salarii al căror fel diferă de felul documentului"
        If Not k_op.Idx.HasValue Then Return "Operații de salarii fără rândul de stat (Oper.IDX gol)"
        Dim k_id As Integer? = Nothing
        If Not k_payroll.Rows.TryGetValue((k_op.IdUnitate, k_doc.IdSalarii.Value, k_kind, CLng(k_op.Idx.Value)), k_id) Then
            Return "Operații de salarii al căror rând de stat nu se migrează (pasul «State de salarii»)"
        End If
        If k_kind = "ANG" Then
            k_result.IdSalarii = k_id
        Else
            k_result.IdSalariiLinie = k_id
        End If
        Return String.Empty
    End Function

    ' Slice AV03-10: the key columns are needed only when Access has salary documents or operations.
    Private Function HasSalaries() As Boolean
        Return _set.Documente.Any(Function(k_d) k_d.IdSalarii.HasValue) OrElse _set.Operatii.Any(Function(k_o) AvcPayrollKeys.IsSalaryKind(k_o.Fel))
    End Function

    ' ── verification ────────────────────────────────────────────────────────────

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«Operații» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count = k_context.Units.Count Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty,
                                           "Fișierele Access ale unităților bifate nu au tabelele NoteC, Documente, Oper, Debit și Credit."))
                Return k_findings
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, AccessTable, String.Empty, "Coloane lipsă în Access: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If
            k_findings.AddRange(AvcSal100306.CheckOperations(k_context, _set, _special))
            Dim k_db = k_context.TargetDatabase
            For Each k_table In Tables.Concat({"TZ_Subunitati", "TZ_PlanCont", "TZ_Jurnale", "Clasificatii", "Parteneri"})
                If Not AvcSql.TableExists(k_cn, k_db, k_table) Then
                    k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, k_table, String.Empty,
                        If(Tables.Contains(k_table),
                           $"Tabelul «{k_table}» nu există în «{k_db}». Rulați sql/AVACONT/IntroducereDate/Operatii/AV02_01_operatii.sql pe AVACONT_SURSA și sincronizați schema.",
                           $"Tabelul «{k_table}» nu există în «{k_db}».")))
                End If
            Next
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings
            For Each k_pair In {("TZ_Oper", New String() {"IdDocument", "IdJurnal", "IdClsf", "IdSablon", "DataOperatie", "Explicatie", "Tip", "Fel", "Compartiment", "Cfpp", "Angajament", "Propunere",
                                                           "Ordonantare", "Chelt", "NrAng", "NrOpe", "Auto", "Platit", "IdOperatieAccess", "IdxAccess", "CreatedAt"}),
                                ("TZ_Documente", New String() {"IdNota", "NumarDocument", "DataDocument", "FelDocument", "Fel", "Auto", "EditManual", "Platit", "IdDocumentAccess", "IdSalariiAccess", "CreatedAt"})}
                For Each k_column In AvcSql.MissingColumns(k_cn, k_db, k_pair.Item1, k_pair.Item2)
                    k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, k_pair.Item1, k_column, $"Coloana «{k_column}» nu există în «{k_pair.Item1}» din «{k_db}»."))
                Next
            Next
            Dim k_hasSalaries As Boolean = HasSalaries()
            If k_hasSalaries Then
                For Each k_pair In {("TZ_Documente", New String() {"IdSalariiH"}), ("TZ_Oper", New String() {"IdSalarii", "IdSalariiLinie"})}
                    For Each k_column In AvcSql.MissingColumns(k_cn, k_db, k_pair.Item1, k_pair.Item2)
                        k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, k_pair.Item1, k_column,
                                                   $"Coloana «{k_column}» nu există în «{k_pair.Item1}» din «{k_db}». Rulați sql/AVACONT/IntroducereDate/Salarii/AV03_02_salarii.sql pe AVACONT_SURSA și sincronizați schema."))
                    Next
                Next
            End If
            If HasTemplates() Then
                For Each k_pair In {("TZ_Oper", New String() {"IdSablonLinie"}, "sql/AVACONT/IntroducereDate/Operatii/AV04_01_oper_linie_sablon.sql"),
                                    ("TZ_SablonOperatii", New String() {"IdUnitateAccess", "IdSablonAccess"}, "sql/AVACONT/Configurari/Migrare/AV04_01_chei_migrare_v2.sql"),
                                    ("TZ_SablonOperatiiLinie", New String() {"IdLinieAccess"}, "sql/AVACONT/Configurari/Migrare/AV04_01_chei_migrare_v2.sql")}
                    For Each k_column In AvcSql.MissingColumns(k_cn, k_db, k_pair.Item1, k_pair.Item2)
                        k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, k_pair.Item1, k_column,
                                                   $"Coloana «{k_column}» nu există în «{k_pair.Item1}» din «{k_db}». Rulați {k_pair.Item3} ca «Interogare unică»."))
                    Next
                Next
            End If
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings

            Dim k_payroll As AvcPayrollKeys = AvcPayrollKeys.Load(k_cn, Nothing)
            k_payroll.AddPlanned(k_context.PlannedPayroll)
            Dim k_plan = BuildPlan(AvcOperatiiLookups.Load(k_cn, Nothing, _planContRows, _set.Parteneri, k_context.Codes, k_context), k_context, k_payroll,
                                   AvcSablonLinks.Load(k_cn, Nothing, _templates, HasTemplates()))
            If k_plan.UnitatiFaraSubunitate.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_LIPSA, FindingClass.Blocant, "TZ_NoteC", "IdSubunitate",
                                           $"Unitățile {k_plan.UnitatiFaraSubunitateText()} au nevoie de subunități. Bifați pasul «Subunități» în aceeași migrare sau creați-le înainte."))
            End If
            For Each k_pair In k_plan.Omise
                ' slice ME01-36: a row that cannot be migrated stops the migration (BLOCKING); the detail names the rows (the number after «operația» is the Access IdOperatie)
                Dim k_detail As String = String.Join(vbLf, k_pair.Value.Take(200)) & If(k_pair.Value.Count > 200, vbLf & $"… și încă {k_pair.Value.Count - 200}.", String.Empty)
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Blocant, "TZ_Oper", String.Empty,
                                           $"{k_pair.Value.Count} rânduri NU se migrează: {k_pair.Key}", k_pair.Value.Count).WithDetail(k_detail), k_plan.OmiseSources(k_pair.Key)))
            Next
            If k_plan.EmptyNotes.Count > 0 Then
                Dim k_detail As String = String.Join(vbLf, k_plan.EmptyNotes.Take(200)) &
                    If(k_plan.EmptyNotes.Count > 200, vbLf & $"… și încă {k_plan.EmptyNotes.Count - 200}.", String.Empty)
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, "TZ_NoteC", String.Empty,
                                           $"{k_plan.EmptyNotes.Count} note contabile fără niciun document: nu se migrează.", k_plan.EmptyNotes.Count).WithDetail(k_detail), k_plan.EmptyNoteSources))
            End If
            k_plan.Partners.AddFindings(k_findings, k_context, "TZ_Oper", "operațiile Access")
            ' Slice AV04-01: these operations are written; only the template or the template line stays empty.
            For Each k_pair In k_plan.FaraLegatura
                Dim k_detail As String = String.Join(vbLf, k_pair.Value.Take(200).Select(Function(k_r) k_r.Text)) &
                    If(k_pair.Value.Count > 200, vbLf & $"… și încă {k_pair.Value.Count - 200}.", String.Empty)
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, "TZ_Oper", "IdSablonLinie",
                                           $"{k_pair.Value.Count} operații: {k_pair.Key}", k_pair.Value.Count).WithDetail(k_detail), k_pair.Value.Select(Function(k_r) k_r.Source)))
            Next
            Dim k_tied = k_plan.TiedCounts()
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Oper", "IdSablon",
                                       $"{k_tied.Templates} operații primesc șablonul, dintre ele {k_tied.Lines} și rândul de șablon.", k_tied.Templates))
            ' slice ME01-41: what this step will write, for the verification of the steps after it
            k_context.PlannedPartners.UnionWith(k_plan.Partners.ToAdd.Keys)
            k_context.PlannedOperations.UnionWith(k_plan.Note.SelectMany(Function(k_n) k_n.Documente).SelectMany(Function(k_d) k_d.Operatii).
                                                  Select(Function(k_o) (k_o.Row.IdUnitate, k_o.Row.IdOperatie)))
            RowsToWrite = k_plan.OperatiiCount()
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Oper", String.Empty,
                                       $"{k_plan.Note.Count} note, {k_plan.DocumenteCount()} documente, {RowsToWrite} operații ▸ TZ_NoteC / TZ_Documente / TZ_Oper / TZ_Debit / TZ_Credit " &
                                       $"(din {_set.Operatii.Count} operații Access).", RowsToWrite))
            Dim k_existing As Long = AvcSql.CountRows(k_cn, k_db, "TZ_Oper")
            If k_existing > 0 Then
                k_findings.Add(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Atentie, "TZ_Oper", String.Empty,
                                           $"«TZ_Oper» are deja {k_existing} operații. Se adaugă doar ce lipsește (după numerele din Access); nimic existent nu se modifică.", CInt(Math.Min(k_existing, Integer.MaxValue))))
            End If
            If k_hasSalaries AndAlso k_existing > 0 Then AddUnlinkedSalaries(k_findings, k_cn)
            If AvcSql.TableExists(k_cn, k_db, "EF_PrimiteOperatii") Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "EF_PrimiteOperatii", "IdOperatie",
                                           "Ultima instrucțiune: legăturile facturilor care au numărul din Access (IdOperatieAccess) primesc cheia operației noi (IdOperatie = TZ_Oper.IdOper); poate rula oricând, de câte ori."))
            End If
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcOperatiiStep.Verify", ex)
            Throw
        End Try
    End Function

    ' Slice AV03-10: salary operations an earlier run wrote without their pay-roll keys stay as they are (a repeat changes nothing).
    Private Shared Sub AddUnlinkedSalaries(k_findings As List(Of Finding), k_cn As MySqlConnection)
        Using k_cmd As New MySqlCommand("SELECT COUNT(*) FROM `TZ_Oper` WHERE `IdOperatieAccess` IS NOT NULL AND `Fel` IN ('ANG', 'VA', 'PC', 'PN') " &
                                        "AND `IdSalarii` IS NULL AND `IdSalariiLinie` IS NULL", k_cn)
            Dim k_unlinked As Long = Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
            If k_unlinked = 0 Then Return
            k_findings.Add(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Atentie, "TZ_Oper", String.Empty,
                                       $"{k_unlinked} operații de salarii migrate mai devreme nu au legătura cu statul, iar o repetare nu le modifică: goliți datele contabile și migrați de la început.",
                                       CInt(Math.Min(k_unlinked, Integer.MaxValue))))
        End Using
    End Sub

    ' ── write ───────────────────────────────────────────────────────────────────

    Private Shared Function Nb(k_value As Boolean) As Object
        Return If(k_value, 1, 0)
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("«Operații» nu a fost citit din Access.")
            If AvcSal100306.CheckOperations(k_context, _set, _special).Count > 0 Then Throw New InvalidOperationException(AvcSal100306.OperationsBlock)
            Dim k_plan = BuildPlan(AvcOperatiiLookups.Load(k_cn, k_transaction, _planContRows, _set.Parteneri, k_context.Codes), k_context, AvcPayrollKeys.Load(k_cn, k_transaction),
                                   AvcSablonLinks.Load(k_cn, k_transaction, _templates, HasTemplates()))
            If k_plan.UnitatiFaraSubunitate.Count > 0 Then Throw New InvalidOperationException($"Unitățile {k_plan.UnitatiFaraSubunitateText()} nu au subunitate.")
            If k_plan.SalaryOmitted > 0 Then
                Throw New InvalidOperationException($"{k_plan.SalaryOmitted} documente sau operații de salarii nu au statul în țintă: bifați pasul «State de salarii» și verificați din nou.")
            End If
            ' slice ME01-44: a row that cannot be tied at the write stops it; nothing is left out
            If k_plan.Omise.Count > 0 Then
                Dim k_first = k_plan.Omise.First()
                Throw New InvalidOperationException($"Operațiile nu se pot scrie: {k_first.Key} ({k_first.Value.Count} rânduri, primul: {k_first.Value(0)}). Verificați din nou.")
            End If
            Dim k_newPartners As Dictionary(Of String, Integer) = k_plan.Partners.Apply(k_context, k_cn, k_transaction, k_dump, k_progress, k_cancel, "TZ_Debit", "operațiile Access")
            k_dump.WriteComment("TZ_NoteC", "Fostele NoteC / Documente / Oper / Debit / Credit; CreatedAt = DTQ din Access; id-urile Access în coloanele *Access (o repetare adaugă doar ce lipsește).")

            ' What is already there (a repeat adds only what is missing).
            Dim k_notes As New Dictionary(Of String, AvcRef)(StringComparer.Ordinal)
            ReadPairs(k_cn, k_transaction, "SELECT `IdNota`, `IdSubunitate`, `An`, `NumarNC` FROM `TZ_NoteC`",
                      Sub(k_r) k_notes(k_r.GetInt32(1).ToString(CultureInfo.InvariantCulture) & "|" & k_r.GetInt32(2).ToString(CultureInfo.InvariantCulture) & "|" & k_r.GetInt32(3).ToString(CultureInfo.InvariantCulture)) = AvcRef.Existing(k_r.GetInt32(0)))
            Dim k_docs As New Dictionary(Of String, AvcRef)(StringComparer.Ordinal)
            ReadPairs(k_cn, k_transaction, "SELECT `IdDocument`, `IdNota`, `IdDocumentAccess` FROM `TZ_Documente` WHERE `IdDocumentAccess` IS NOT NULL",
                      Sub(k_r) k_docs(k_r.GetInt32(1).ToString(CultureInfo.InvariantCulture) & "|" & k_r.GetInt32(2).ToString(CultureInfo.InvariantCulture)) = AvcRef.Existing(k_r.GetInt32(0)))
            Dim k_ops As New HashSet(Of String)(StringComparer.Ordinal)
            ReadPairs(k_cn, k_transaction, "SELECT `IdDocument`, `IdOperatieAccess` FROM `TZ_Oper` WHERE `IdOperatieAccess` IS NOT NULL",
                      Sub(k_r) k_ops.Add(k_r.GetInt32(0).ToString(CultureInfo.InvariantCulture) & "|" & k_r.GetInt32(1).ToString(CultureInfo.InvariantCulture)))
            Dim k_count As New Dictionary(Of String, Integer)(StringComparer.Ordinal) From {{"TZ_NoteC", 0}, {"TZ_Documente", 0}, {"TZ_Oper", 0}, {"TZ_Debit", 0}, {"TZ_Credit", 0}}
            Dim k_docsTotal As Integer = k_plan.DocumenteCount()
            Dim k_docsDone As Integer = 0
            ' Slice AV19-04: the statements go out in groups; the key of a new note, document or operation stays in a session variable for its children.
            Dim k_batch As New AvcBatch(k_cn, k_transaction, k_dump)
            For Each k_nota In k_plan.Note
                k_cancel.ThrowIfCancellationRequested()
                Dim k_idSubunitate = k_nota.IdSubunitate.Value
                Dim k_noteKey As String = $"{k_idSubunitate.ToString(CultureInfo.InvariantCulture)}|{AvcContext.TransferYear.ToString(CultureInfo.InvariantCulture)}|{k_nota.NumarNC.ToString(CultureInfo.InvariantCulture)}"
                Dim k_idNota As AvcRef = Nothing
                If Not k_notes.TryGetValue(k_noteKey, k_idNota) Then
                    k_idNota = k_batch.Insert("TZ_NoteC", $"nota {k_nota.NumarNC}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                        {"IdSubunitate", k_idSubunitate}, {"An", AvcContext.TransferYear}, {"NumarNC", k_nota.NumarNC},
                        {"DataNc", If(k_nota.DataNc.HasValue, CObj(k_nota.DataNc.Value), Nothing)}, {"CreatedAt", If(k_nota.DataNc.HasValue, CObj(k_nota.DataNc.Value), Nothing)}}, True)
                    k_notes(k_noteKey) = k_idNota
                    k_count("TZ_NoteC") += 1
                End If
                For Each k_doc In k_nota.Documente
                    k_docsDone += 1
                    k_context.Tick(k_docsDone, k_docsTotal, "«TZ_Oper»: documente")
                    Dim k_docKey As String = $"{k_idNota.Token}|{k_doc.Row.IdDocument.ToString(CultureInfo.InvariantCulture)}"
                    Dim k_idDoc As AvcRef = Nothing
                    If Not k_docs.TryGetValue(k_docKey, k_idDoc) Then
                        Dim k_docValues As New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                            {"IdNota", k_idNota}, {"NumarDocument", k_doc.Row.NumarDocument}, {"DataDocument", k_doc.Row.DataDocument.Value}, {"FelDocument", k_doc.Row.FelDocument},
                            {"Fel", If(k_doc.Row.Fel.Length > 0, k_doc.Row.Fel, Nothing)}, {"Auto", Nb(k_doc.Row.Auto)}, {"EditManual", Nb(k_doc.Row.EditManual)}, {"Platit", Nb(k_doc.Row.Platit)},
                            {"IdDocumentAccess", k_doc.Row.IdDocument}, {"IdSalariiAccess", If(k_doc.Row.IdSalarii.HasValue, CObj(k_doc.Row.IdSalarii.Value), Nothing)},
                            {"CreatedAt", If(k_doc.Row.Dtq.HasValue, CObj(k_doc.Row.Dtq.Value), Nothing)}}
                        If k_doc.IdSalariiH.HasValue Then k_docValues.Add("IdSalariiH", k_doc.IdSalariiH.Value)
                        k_idDoc = k_batch.Insert("TZ_Documente", $"nota {k_nota.NumarNC}, documentul Access {k_doc.Row.IdDocument}", k_docValues, True)
                        k_docs(k_docKey) = k_idDoc
                        k_count("TZ_Documente") += 1
                    End If
                    For Each k_op In k_doc.Operatii
                        Dim k_opKey As String = $"{k_idDoc.Token}|{k_op.Row.IdOperatie.ToString(CultureInfo.InvariantCulture)}"
                        If k_ops.Contains(k_opKey) Then Continue For
                        Dim k_created As Object = If(k_op.Row.Dtq.HasValue, CObj(k_op.Row.Dtq.Value), Nothing)
                        Dim k_operValues As New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                            {"IdDocument", k_idDoc}, {"IdJurnal", k_op.IdJurnal.Value}, {"IdClsf", If(k_op.IdClsf.HasValue, CObj(k_op.IdClsf.Value), Nothing)},
                            {"DataOperatie", k_op.Row.DataOperatie.Value}, {"Explicatie", k_op.Row.Explicatie}, {"Tip", If(k_op.Row.Tip.Length > 0, k_op.Row.Tip, Nothing)},
                            {"Fel", If(k_op.Row.Fel.Length > 0, k_op.Row.Fel, Nothing)}, {"Compartiment", If(k_op.Row.Comp.Length > 0, k_op.Row.Comp, Nothing)},
                            {"Cfpp", Nb(k_op.Row.Cfpp)}, {"Angajament", Nb(k_op.Row.Angajament)}, {"Propunere", Nb(k_op.Row.Propunere)}, {"Ordonantare", Nb(k_op.Row.Ordonantare)},
                            {"Chelt", Nb(k_op.Row.Chelt)}, {"NrAng", If(k_op.Row.NrAng.HasValue, CObj(k_op.Row.NrAng.Value), Nothing)}, {"NrOpe", If(k_op.Row.NrOpe.HasValue, CObj(k_op.Row.NrOpe.Value), Nothing)},
                            {"Auto", Nb(k_op.Row.Auto)}, {"Platit", Nb(k_op.Row.Platit)}, {"IdOperatieAccess", k_op.Row.IdOperatie},
                            {"IdxAccess", If(k_op.Row.Idx.HasValue, CObj(k_op.Row.Idx.Value), Nothing)}, {"CreatedAt", k_created}}
                        If k_op.IdSalarii.HasValue Then k_operValues.Add("IdSalarii", k_op.IdSalarii.Value)
                        If k_op.IdSalariiLinie.HasValue Then k_operValues.Add("IdSalariiLinie", k_op.IdSalariiLinie.Value)
                        If k_op.IdSablon.HasValue Then k_operValues.Add("IdSablon", k_op.IdSablon.Value)
                        If k_op.IdSablonLinie.HasValue Then k_operValues.Add("IdSablonLinie", k_op.IdSablonLinie.Value)
                        Dim k_opLabel As String = $"nota {k_nota.NumarNC}, operația Access {k_op.Row.IdOperatie}"
                        Dim k_idOper As AvcRef = k_batch.Insert("TZ_Oper", k_opLabel, k_operValues, True)
                        k_count("TZ_Oper") += 1
                        For Each k_pair In {Tuple.Create("TZ_Debit", k_op.Debit), Tuple.Create("TZ_Credit", k_op.Credit)}
                            For Each k_line In k_pair.Item2
                                k_batch.Insert(k_pair.Item1, k_opLabel, New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                                    {"IdOper", k_idOper}, {"IdCont", k_line.IdCont.Value}, {"IdPartener", If(k_line.IdPartener.HasValue, CObj(k_line.IdPartener.Value), If(k_line.NewPartnerKey.Length > 0, CObj(k_newPartners(k_line.NewPartnerKey)), Nothing))},
                                    {"Suma", k_line.Suma}, {"CreatedAt", k_created}})
                                k_count(k_pair.Item1) += 1
                            Next
                        Next
                    Next
                Next
            Next
            ' The last statement reads what the batch wrote.
            k_batch.Flush()
            PointInvoiceLinks(k_cn, k_transaction, k_dump, k_progress)
            k_dump.FlushAll()
            k_progress.Report($"«TZ_Oper»: {k_count("TZ_NoteC")} note, {k_count("TZ_Documente")} documente, {k_count("TZ_Oper")} operații (confirmate la COMMIT).")
            Dim k_written As List(Of AvcWritten) = Tables.Select(Function(k_t) New AvcWritten(k_t, k_count(k_t))).ToList()
            If k_newPartners.Count > 0 Then k_written.Add(New AvcWritten("Parteneri", k_newPartners.Count))
            Return k_written
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcOperatiiStep.Write", ex)
            Throw
        End Try
    End Function

    ' The last statement: EVERY link of an invoice that still holds only the Access number (IdOperatieAccess) gets the key of its operation (IdOperatie = TZ_Oper.IdOper).
    ' The operation is found by Access number + unit (unique); the Access number stays in its own column, so the statement can run again and again: it never reads
    ' IdOperatie as an Access number and no K-BOT link is ever touched (those have IdOperatieAccess NULL). Needs sql/00EF_66 (the column).
    Private Shared Sub PointInvoiceLinks(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter, k_progress As IProgress(Of String))
        If Not AvcSql.TableExists(k_cn, k_cn.Database, "EF_PrimiteOperatii", k_transaction) Then
            k_progress.Report("«EF_PrimiteOperatii»: tabelul lipsește, legăturile facturilor nu s-au actualizat.")
            Return
        End If
        Dim k_hasColumn As Boolean
        Using k_cmd As New MySqlCommand("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'EF_PrimiteOperatii' AND COLUMN_NAME = 'IdOperatieAccess'", k_cn, k_transaction)
            k_hasColumn = Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0
        End Using
        If Not k_hasColumn Then
            k_progress.Report("«EF_PrimiteOperatii»: lipsește coloana «IdOperatieAccess» (rulați sql/00EF_66_primite_operatii_id_access.sql); legăturile facturilor nu s-au actualizat.")
            Return
        End If
        Dim k_update As String = "UPDATE `EF_PrimiteOperatii` e JOIN (SELECT o.`IdOper`, o.`IdOperatieAccess`, s.`IdUnitateAccess` FROM `TZ_Oper` o " &
            "JOIN `TZ_Documente` d ON d.`IdDocument` = o.`IdDocument` JOIN `TZ_NoteC` n ON n.`IdNota` = d.`IdNota` JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = n.`IdSubunitate` " &
            "WHERE o.`IdOperatieAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL) m ON e.`IdOperatieAccess` = m.`IdOperatieAccess` AND e.`IdUnitate` = m.`IdUnitateAccess` " &
            "SET e.`IdOperatie` = m.`IdOper` WHERE e.`IdOperatie` <> m.`IdOper`"
        k_dump.WriteStatement("EF_PrimiteOperatii", k_update)
        Dim k_changed As Integer
        Using k_cmd As New MySqlCommand(k_update, k_cn, k_transaction)
            k_changed = k_cmd.ExecuteNonQuery()
        End Using
        k_progress.Report($"«EF_PrimiteOperatii»: {k_changed.ToString(CultureInfo.InvariantCulture)} legături de facturi au primit cheia operației (IdOperatie = TZ_Oper.IdOper).")
    End Sub

End Class
