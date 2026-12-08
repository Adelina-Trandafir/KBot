Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 1, first step: every ticked unit that is not yet a subunit of the unit database becomes one (<c>TZ_Subunitati</c>), with the
''' denomination, chapter and salary decimals the operator saw and corrected in the unit grid. It runs before the chart of accounts, in the
''' same transaction, because each unit's chart goes into its own subunit. Units that are already subunits are left as they are,
''' with two exceptions: a subunit without a parent whose registry unit has one gets that parent, in place (slice ME01-51), and
''' the project mark follows the «Proiect» tick of the unit grid (slice ME01-52). The program code and the year are filled by the
''' step «Clasificații», which runs right after (slice 0133-05).
''' </summary>
''' <remarks>
''' The Access source is the registry itself (<c>cale.accdb</c> ▸ <c>cai</c>), already read by the form; the drafts arrive in
''' <see cref="AvcContext.SubunitDrafts"/>. What the server holds is read again at verification and at the write, so a subunit added
''' in between is never added twice.
''' </remarks>
Friend NotInheritable Class AvcSubunitsStep
    Inherits AvcStep

    Public Overrides ReadOnly Property Key As String
        Get
            Return "Subunitati"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 1 - Configurare"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Subunități (câte una pe unitate)"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return "cai (cale.accdb)"
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return {"TZ_Subunitati"}
        End Get
    End Property

    Public Overrides Sub ReadAccess(k_context As AvcContext)
        AccessRows = k_context.Units.Count
        RowsToWrite = k_context.Units.Count
    End Sub

    ''' <summary>The drafts of the ticked units the server does not hold as subunits yet. A ticked unit without a draft is a bug of the caller.</summary>
    Private Shared Function Pending(k_context As AvcContext, k_existing As IEnumerable(Of AvcSubunit)) As List(Of AvcSubunit)
        Dim k_ported As New HashSet(Of Integer)(k_existing.Where(Function(k_s) k_s.IdUnitateAccess > 0).Select(Function(k_s) k_s.IdUnitateAccess))
        Dim k_result As New List(Of AvcSubunit)()
        For Each k_unit In k_context.Units
            If k_ported.Contains(k_unit.IdUnitate) Then Continue For
            Dim k_unitId = k_unit.IdUnitate
            Dim k_draft = k_context.SubunitDrafts.FirstOrDefault(Function(k_d) k_d.IdUnitateAccess = k_unitId)
            If k_draft Is Nothing Then
                Throw New InvalidOperationException($"Unitatea {AvcSubunitRules.LabelOf(k_unit)} nu are datele subunității (denumire, capitol, zecimale).")
            End If
            k_result.Add(k_draft)
        Next
        Return k_result
    End Function

    ''' <summary>
    ''' Slice ME01-51: the ticked units that are already subunits WITHOUT a parent while the registry gives them one.
    ''' A subunit that has a parent is never changed.
    ''' </summary>
    Private Shared Function PendingLinks(k_context As AvcContext, k_existing As IEnumerable(Of AvcSubunit)) As List(Of (Child As AvcSubunit, ParentUnit As Integer))
        Dim k_ported = k_existing.Where(Function(k_s) k_s.IdUnitateAccess > 0).ToDictionary(Function(k_s) k_s.IdUnitateAccess)
        Dim k_result As New List(Of (Child As AvcSubunit, ParentUnit As Integer))()
        For Each k_unit In k_context.Units
            Dim k_server As AvcSubunit = Nothing
            If Not k_ported.TryGetValue(k_unit.IdUnitate, k_server) OrElse k_server.IdSubunitateParinte > 0 Then Continue For
            Dim k_unitId = k_unit.IdUnitate
            Dim k_draft = k_context.SubunitDrafts.FirstOrDefault(Function(k_d) k_d.IdUnitateAccess = k_unitId)
            If k_draft Is Nothing Then
                Throw New InvalidOperationException($"Unitatea {AvcSubunitRules.LabelOf(k_unit)} nu are datele subunității (denumire, capitol, zecimale).")
            End If
            If k_draft.ParinteUnitateAccess > 0 Then k_result.Add((k_server, k_draft.ParinteUnitateAccess))
        Next
        Return k_result
    End Function

    ''' <summary>
    ''' Slice ME01-52: the ticked units whose project mark has to be written. The value is the operator's tick; when the grid was
    ''' not touched, it is the mark the unit table already holds, copied to the subunit. A subunit about to be added starts at 0.
    ''' </summary>
    Private Shared Function PendingProjects(k_context As AvcContext, k_state As AvcProjectState) As List(Of (IdUnitate As Integer, Name As String, IsProject As Boolean))
        Dim k_result As New List(Of (IdUnitate As Integer, Name As String, IsProject As Boolean))()
        For Each k_unit In k_context.Units
            Dim k_unitId = k_unit.IdUnitate
            Dim k_draft = k_context.SubunitDrafts.FirstOrDefault(Function(k_d) k_d.IdUnitateAccess = k_unitId)
            If k_draft Is Nothing Then
                Throw New InvalidOperationException($"Unitatea {AvcSubunitRules.LabelOf(k_unit)} nu are datele subunității (denumire, capitol, zecimale).")
            End If
            Dim k_onUnit As Boolean = False
            Dim k_hasUnit = k_state.Units.TryGetValue(k_unitId, k_onUnit)
            Dim k_wanted As Boolean? = k_draft.Proiect
            If Not k_wanted.HasValue AndAlso k_hasUnit AndAlso k_state.HasSubunitColumn Then k_wanted = k_onUnit
            If Not k_wanted.HasValue Then Continue For
            Dim k_onSubunit As Boolean = False
            k_state.Subunits.TryGetValue(k_unitId, k_onSubunit)
            If k_onSubunit = k_wanted.Value AndAlso (Not k_hasUnit OrElse k_onUnit = k_wanted.Value) Then Continue For
            k_result.Add((k_unitId, k_draft.Denumire, k_wanted.Value))
        Next
        Return k_result
    End Function

    ''' <summary>Slice ME01-52: a tick the operator set cannot be written without both columns. The Romanian reason, or Nothing.</summary>
    Private Shared Function MissingProjectColumns(k_context As AvcContext, k_state As AvcProjectState) As String
        If k_state.HasSubunitColumn Then Return Nothing
        If Not k_context.SubunitDrafts.Any(Function(k_d) k_d.Proiect.HasValue) Then Return Nothing
        Return $"Baza «{k_context.TargetDatabase}» nu are coloana «Proiect» în «TZ_Subunitati». " &
               "Rulați docs/PLANS/PLAN_SUBUNITATE_SURSA_script.sql, apoi reluați."
    End Function

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            k_context.PlannedSubunits.Clear()
            k_context.PlannedParentLinks.Clear()
            Dim k_db = k_context.TargetDatabase
            For Each k_column In AvcSql.MissingColumns(k_cn, k_db, "TZ_Subunitati", AvcSubunitStore.LinkColumns)
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, "TZ_Subunitati", k_column,
                                           $"Coloana «{k_column}» nu există în «TZ_Subunitati» din «{k_db}». Rulați sql/AVACONT/Configurari/PlanCont/" &
                                           "AV01_04d_subunitati_unitate_parinte.sql pe AVACONT_SURSA, apoi «Sincronizare schemă» pe baza unității."))
            Next
            For Each k_column In AvcSql.MissingColumns(k_cn, k_db, "TZ_Subunitati", AvcProgramStore.Columns)
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, "TZ_Subunitati", k_column,
                                           $"Coloana «{k_column}» nu există în «TZ_Subunitati» din «{k_db}». Rulați docs/PLANS/PLAN_SUBUNITATE_SURSA_script.sql, apoi reluați."))
            Next
            If k_findings.Count > 0 Then Return k_findings

            Dim k_existing = AvcSubunitStore.List(k_cn)
            Dim k_todo = Pending(k_context, k_existing)
            Dim k_links = PendingLinks(k_context, k_existing)
            Dim k_projectState = AvcProjectStore.Read(k_cn, k_db)
            Dim k_columnReason = MissingProjectColumns(k_context, k_projectState)
            If k_columnReason IsNot Nothing Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, "TZ_Subunitati", "Proiect", k_columnReason))
                Return k_findings
            End If
            Dim k_projects = PendingProjects(k_context, k_projectState)
            RowsToWrite = k_todo.Count + k_links.Count + k_projects.Count
            If RowsToWrite = 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Subunitati", String.Empty,
                                           "Toate unitățile bifate sunt deja subunități; nu se adaugă, nu se leagă și nu se marchează nimic."))
                Return k_findings
            End If

            Dim k_unitOf = k_context.Units.ToDictionary(Function(k_u) k_u.IdUnitate)
            Dim k_sectors = AvcSubunitStore.SectorSources(k_cn, k_context.CommonDatabase)
            Dim k_reason = AvcSubunitRules.Check(k_todo, k_unitOf, k_context.DcUnits, k_existing, k_sectors, k_context.CommonDatabase)
            If k_reason Is Nothing AndAlso AvcSubunitRules.ParentsFirst(k_todo, k_existing) Is Nothing Then
                k_reason = "Legăturile de părinte dintre unitățile bifate se rotesc în cerc (o unitate ar fi propriul ei strămoș). Corectați-le în registru."
            End If
            If k_reason IsNot Nothing Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_INVALIDA, FindingClass.Blocant, "TZ_Subunitati", String.Empty,
                                           k_reason & " Corectați valoarea în tabelul de unități."))
                Return k_findings
            End If
            Dim k_linkReason = AvcSubunitRules.CheckLinks(k_links, k_todo, k_existing, k_context.DcUnits)
            If k_linkReason IsNot Nothing Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_INVALIDA, FindingClass.Blocant, "TZ_Subunitati", "IdSubunitateParinte", k_linkReason))
                Return k_findings
            End If
            For Each k_project In k_projects
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Subunitati", "Proiect",
                                           $"«{k_project.Name}» (unitatea {k_project.IdUnitate}): " &
                                           If(k_project.IsProject, "marcată ca proiect.", "scoasă dintre proiecte."), 1))
            Next
            For Each k_link In k_links
                k_context.PlannedParentLinks(k_link.Child.IdUnitateAccess) = k_link.ParentUnit
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Subunitati", "IdSubunitateParinte",
                                           $"Subunitatea existentă «{k_link.Child.Denumire}» (unitatea {k_link.Child.IdUnitateAccess}) primește ca părinte unitatea {k_link.ParentUnit}, ca în Access.", 1))
            Next

            For Each k_draft In k_todo
                k_context.PlannedSubunits(k_draft.IdUnitateAccess) = k_draft
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Subunitati", String.Empty,
                                           $"Unitatea {AvcSubunitRules.LabelOf(k_unitOf(k_draft.IdUnitateAccess))} devine subunitatea «{k_draft.Denumire}» " &
                                           $"(capitolul {k_draft.Capitol}, sursa {k_draft.SursaSector}, zecimale salarii {k_draft.Zecimale}) ▸ «TZ_Subunitati».", 1))
            Next
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSubunitsStep.Verify", ex)
            Throw
        End Try
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            k_cancel.ThrowIfCancellationRequested()
            Dim k_existing = AvcSubunitStore.List(k_cn, k_transaction)
            Dim k_todo = Pending(k_context, k_existing)
            Dim k_links = PendingLinks(k_context, k_existing)
            Dim k_projectState = AvcProjectStore.Read(k_cn, k_context.TargetDatabase, k_transaction)
            Dim k_columnReason = MissingProjectColumns(k_context, k_projectState)
            If k_columnReason IsNot Nothing Then Throw New InvalidOperationException(k_columnReason)
            Dim k_projects = PendingProjects(k_context, k_projectState)
            If k_todo.Count = 0 AndAlso k_links.Count = 0 AndAlso k_projects.Count = 0 Then
                k_progress.Report("«TZ_Subunitati»: toate unitățile bifate sunt deja subunități, nimic de scris.")
                Return New List(Of AvcWritten) From {New AvcWritten("TZ_Subunitati", 0)}
            End If

            Dim k_ordered = AvcSubunitRules.ParentsFirst(k_todo, k_existing)
            If k_ordered Is Nothing Then Throw New InvalidOperationException("Legăturile de părinte dintre unitățile bifate se rotesc în cerc.")
            Dim k_linkReason = AvcSubunitRules.CheckLinks(k_links, k_todo, k_existing, k_context.DcUnits)
            If k_linkReason IsNot Nothing Then Throw New InvalidOperationException(k_linkReason)
            Dim k_journal As Action(Of String, Dictionary(Of String, Object)) =
                Sub(k_sql, k_values) k_dump.WriteStatement("TZ_Subunitati", AvcSql.RenderStatement(k_sql, k_values))

            Dim k_count As Integer = 0
            If k_ordered.Count > 0 Then
                Dim k_sectors As New HashSet(Of String)(AvcSubunitStore.SectorSources(k_cn, k_context.CommonDatabase, k_transaction), StringComparer.OrdinalIgnoreCase)
                k_dump.WriteComment("TZ_Subunitati", "Câte o subunitate pentru fiecare unitate bifată care nu era încă una; planul ei de conturi intră în ea.")
                k_count = AvcSubunitStore.AddInTransaction(k_cn, k_transaction, k_context.CommonDatabase, k_ordered, k_sectors, k_journal)
            End If
            ' After the inserts: a parent may be one of the subunits just added.
            If k_links.Count > 0 Then
                k_dump.WriteComment("TZ_Subunitati", "Părintele din Access pus pe subunitățile care existau fără el.")
                For Each k_link In k_links
                    AvcSubunitStore.LinkParent(k_cn, k_transaction, k_link.Child, k_link.ParentUnit, k_journal)
                Next
            End If
            ' Last: the subunits just added need their mark too.
            For Each k_project In k_projects
                AvcProjectStore.Write(k_cn, k_transaction, k_project.IdUnitate, k_project.IsProject, k_projectState.HasUnitColumn,
                                      Sub(k_table, k_sql, k_values) k_dump.WriteStatement(k_table, AvcSql.RenderStatement(k_sql, k_values)))
            Next
            k_dump.FlushAll()
            k_progress.Report($"«TZ_Subunitati»: {k_count} subunități adăugate, {k_links.Count} legate de părinte, " &
                              $"{k_projects.Count} cu marcajul de proiect schimbat (confirmate la COMMIT).")
            Return New List(Of AvcWritten) From {New AvcWritten("TZ_Subunitati", k_count + k_links.Count + k_projects.Count)}
        Catch ex As OperationCanceledException
            Throw
        Catch ex As InvalidOperationException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSubunitsStep.Write", ex)
            Throw
        End Try
    End Function

End Class
