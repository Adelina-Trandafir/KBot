Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 1, step «Plan de conturi» (slices AV04-01, ME01-43): the Access <c>PlanCont</c> becomes <c>TZ_PlanCont</c>. The opening balances
''' have their own step (<see cref="AvcSoldContStep"/>).
''' </summary>
''' <remarks>
''' <para>
''' <c>SimbolCont</c> is the only key of an account (operator): the same symbol in two unit files is ONE row (the first one read is kept,
''' with the subunit of its unit), and a symbol the target already holds is not written. A symbol that would be written differently from
''' the Access key stops the run.
''' </para>
''' <para>
''' The unused accounts without an opening balance that the common nomenclators refuse are left out, with a warning.
''' </para>
''' </remarks>
Friend NotInheritable Class AvcPlanContStep
    Inherits AvcStep

    Private Const Table As String = "TZ_PlanCont"
    Private Shared ReadOnly Columns As String() = {
        "IdSubunitate", "SursaSector", "Cont", "Analitic", "ClsfF", "ClsfE", "SimbolCont", "Denumire", "FelCont", "Extra", "Activ"}

    Private _set As AvcPlanContSet

    Public Overrides ReadOnly Property Key As String
        Get
            Return "PlanCont"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 1 - Configurare"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Plan de conturi"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcPlanContReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return {Table}
        End Get
    End Property

    Public Overrides ReadOnly Property DependsOn As IReadOnlyList(Of String)
        Get
            Return {"Subunitati"}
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
        _set = AvcPlanContReader.Read(k_context)
        AccessRows = _set.Rows.Count
        RowsToWrite = _set.Rows.Count
    End Sub

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«PlanCont» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count = k_context.Units.Count Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty,
                                           "Fișierele Access ale unităților bifate nu au tabelul «PlanCont»."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count > 0 Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Informativ, AccessTable, String.Empty,
                                           "Fișierul Access nu are tabelul «PlanCont» la unitățile: " & String.Join(", ", _set.UnitsWithoutTable.Select(Function(k_uid) k_context.UnitLabel(k_uid))) & "."))
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.PLAN_CONT_INVALID, FindingClass.Blocant, Table, String.Empty,
                                           "«PlanCont» din Access nu are coloanele: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If
            If _set.Rows.Count = 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, String.Empty, "«PlanCont» nu are niciun rând; nu se scrie nimic."))
                Return k_findings
            End If

            Dim k_db = k_context.TargetDatabase
            For Each k_column In AvcSql.MissingColumns(k_cn, k_db, Table, Columns)
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, Table, k_column,
                                           $"Coloana «{k_column}» nu există în «{Table}» din «{k_db}»."))
            Next
            If Not AvcSql.HasUniqueIndex(k_cn, k_db, Table, "SimbolCont") Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, Table, "SimbolCont",
                                           AvcSchemaKeys.ScriptNeeded($"«{Table}» din «{k_db}» nu are cheia unică numai pe «SimbolCont».")))
            End If
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings

            Dim k_map = AvcSubunitStore.UnitMap(k_cn, Nothing)
            Dim k_without = _set.UnitsWithRows.Where(Function(u) Not k_map.ContainsKey(u) AndAlso Not k_context.PlannedSubunits.ContainsKey(u)).OrderBy(Function(u) u).ToList()
            If k_without.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_LIPSA, FindingClass.Blocant, "TZ_Subunitati", String.Empty,
                                           $"În «{k_db}» nu sunt încă subunități pentru unitățile: {String.Join(", ", k_without.Select(Function(u) k_context.UnitLabel(u)))}. " &
                                           "Bifați pasul «Subunități» și verificați din nou."))
                Return k_findings
            End If

            Dim k_lookups As AvcPlanContLookups
            Try
                k_lookups = AvcPlanContLookups.Load(k_cn, Nothing, k_context.CommonDatabase)
            Catch ex As Exception
                GlobalErrorLog.Write("AvcPlanContStep.Verify", ex)
                k_findings.Add(New Finding(AvcKinds.PLAN_CONT_INVALID, FindingClass.Blocant, Table, String.Empty,
                                           $"Nomenclatoarele din «{k_context.CommonDatabase}» (DefaCont, DefaClsfF, DefaClsfV, DefaClsfE, DefaSursaSector) nu au putut fi citite: {ex.Message}"))
                Return k_findings
            End Try
            For Each k_issue In _set.Validate(k_lookups)
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.PLAN_CONT_INVALID, k_issue.Severity, Table, k_issue.Column,
                                                                      k_issue.Message, k_issue.Count).WithDetail(k_issue.Detail), k_issue.Sources))
            Next

            Dim k_active = _set.ActiveRows()
            Dim k_existing As HashSet(Of String) = ExistingSymbols(k_cn, Nothing)
            Dim k_distinct = k_active.GroupBy(Function(k_r) k_r.ComposedSymbol(), StringComparer.OrdinalIgnoreCase).ToList()
            Dim k_new As Integer = k_distinct.Where(Function(k_g) Not k_existing.Contains(k_g.Key)).Count()
            RowsToWrite = k_new
            Dim k_shared = k_distinct.Where(Function(k_g) k_g.Count() > 1).ToList()
            If k_shared.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.PLAN_CONT_INVALID, FindingClass.Informativ, Table, "SimbolCont",
                                           "conturi cu același simbol în mai multe fișiere: se păstrează un singur rând", k_shared.Count).
                    WithDetail(String.Join(vbLf, k_shared.Select(Function(k_g) $"{k_g.Key}: {String.Join(", ", k_g.Select(Function(k_r) k_context.UnitLabel(k_r.IdUnitate)))}"))),
                    k_shared.SelectMany(Function(k_g) k_g).Select(Function(k_r) k_r.SourceRow)))
            End If
            If k_distinct.Count > k_new Then
                k_findings.Add(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Atentie, Table, "SimbolCont",
                                           "conturi care există deja (același simbol); rămân neschimbate", k_distinct.Count - k_new))
            End If
            ' Slice ME08-01: a revenue classification (only in DefaClsfV) is refused by the old foreign key of the column.
            Dim k_revenue = k_active.Where(Function(k_r) Not k_existing.Contains(k_r.ComposedSymbol()) AndAlso
                                                         k_lookups.IsRevenueOnly(k_r.ClsfF)).ToList()
            If k_revenue.Count > 0 AndAlso AvcSql.HasForeignKey(k_cn, k_db, Table, "ClsfF") Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, Table, "ClsfF",
                                           $"«{Table}» din «{k_db}» are încă cheia străină a coloanei «ClsfF» spre DefaClsfF, care refuză conturile cu clasificație " &
                                           "de venituri. Rulați sql/AVACONT/Configurari/PlanCont/ME08_01_plancont_clsff_venituri.sql pe AVACONT_SURSA, " &
                                           "apoi «Sincronizare schemă» pe baza unității, cu operațiile distructive permise.", k_revenue.Count).
                    WithDetail(String.Join(vbLf, k_revenue.Select(Function(k_r) $"unitatea {k_context.UnitLabel(k_r.IdUnitate)}, cont «{k_r.ComposedSymbol()}»"))),
                    k_revenue.Select(Function(k_r) k_r.SourceRow)))
            End If
            ' Slice ME08-01: the steps after this one see the accounts even when this step is blocked (a blocker stops the whole
            ' write anyway); otherwise every one of their rows is reported as having no account.
            k_context.PlannedAccounts.UnionWith(k_active.Select(Function(k_r) (k_r.IdUnitate, k_r.ComposedSymbol())))
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, String.Empty,
                                       $"{k_new} conturi noi ▸ «{Table}» (din {_set.Rows.Count} rânduri Access).", k_new))
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPlanContStep.Verify", ex)
            Throw
        End Try
    End Function

    ' The symbols are ASCII (digits, capitals, «_», «.»), so an ordinal comparison without case is the one the key makes.
    Private Shared Function ExistingSymbols(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As HashSet(Of String)
        Dim k_result As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Using k_cmd As New MySqlCommand("SELECT `SimbolCont` FROM `TZ_PlanCont`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Add(k_reader.GetString(0))
                End While
            End Using
        End Using
        Return k_result
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("«PlanCont» nu a fost citit din Access.")
            Dim k_written As Integer = 0
            If _set.Rows.Count > 0 Then
                Dim k_map = AvcSubunitStore.UnitMap(k_cn, k_transaction)
                Dim k_lookups = AvcPlanContLookups.Load(k_cn, k_transaction, k_context.CommonDatabase)
                _set.Validate(k_lookups)   ' sets aside again the unused accounts the nomenclators refuse
                Dim k_active = _set.ActiveRows()
                Dim k_known As HashSet(Of String) = ExistingSymbols(k_cn, k_transaction)
                k_dump.WriteComment(Table, "Un rând Access = un cont; cheia este SimbolCont. Soldurile inițiale le scrie pasul lor.")
                Dim k_new As New List(Of AvcBulkRow)()
                For Each k_row In k_active
                    Dim k_symbol As String = k_row.ComposedSymbol()
                    If Not k_known.Add(k_symbol) Then Continue For
                    Dim k_sub As AvcSubunitRef = Nothing
                    If Not k_map.TryGetValue(k_row.IdUnitate, k_sub) Then
                        Throw New InvalidOperationException($"Unitatea {k_context.UnitLabel(k_row.IdUnitate)} nu are subunitate; planul ei de conturi nu are unde intra.")
                    End If
                    Dim k_name As String = k_row.EffectiveDenumire(k_lookups)
                    k_new.Add(New AvcBulkRow($"unitatea {k_context.UnitLabel(k_row.IdUnitate)}, contul «{k_symbol}» {k_name}",
                        New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                            {"IdSubunitate", k_sub.IdSubunitate}, {"SursaSector", k_row.SursaSector}, {"Cont", k_row.Cont.Value},
                            {"Analitic", AvcSql.NullIfEmpty(k_row.Analitic)}, {"ClsfF", AvcSql.NullIfEmpty(k_row.ClsfF)}, {"ClsfE", AvcSql.NullIfEmpty(k_row.ClsfE)},
                            {"SimbolCont", k_symbol}, {"Denumire", k_name}, {"FelCont", k_row.EffectiveFel(k_lookups)},
                            {"Extra", If(k_row.Extra, 1, 0)}, {"Activ", 1}}))
                Next
                k_written = AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, Table, Columns, k_new, "«TZ_PlanCont»: conturi", k_cancel)
                If k_active.Count < _set.Rows.Count Then
                    k_progress.Report($"«{Table}»: {_set.Rows.Count - k_active.Count} conturi nefolosite și fără sold, refuzate de nomenclatoare, nu se migrează.")
                End If
            End If
            k_dump.FlushAll()
            k_progress.Report($"«{Table}»: {k_written} conturi (confirmate la COMMIT).")
            Return New List(Of AvcWritten) From {New AvcWritten(Table, k_written)}
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPlanContStep.Write", ex)
            Throw
        End Try
    End Function

End Class
