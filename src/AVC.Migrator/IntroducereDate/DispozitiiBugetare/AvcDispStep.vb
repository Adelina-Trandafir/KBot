Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice DISP-03, step «Dispozitii bugetare» (plan <c>PLAN_AV_DISPOZITII_BUGETARE.md</c>, section 7): the Access <c>Disp2020_H</c>, <c>Disp2020_S</c> and
''' <c>Disp2020_T</c> become <c>TZ_Disp_Capitol</c>, <c>TZ_Disp_Titlu</c> and <c>TZ_Disp_Articol</c> of the subunit of the unit.
''' </summary>
''' <remarks>
''' <para>
''' One Access row = one target row, every year the file holds. The classification is found by the Access number (<c>Clasificatii.IdClsfAcc</c>) in the
''' unit, else in its parent unit, as the operations step does. A row that cannot go whole STOPS the migration and is named. After writing, the migrated
''' orders are linked to the statement lines the target already holds (slice DISP-09, <see cref="AvcDispExtrase"/>).
''' </para>
''' <para>
''' An order is known by the subunit and <c>IdDispAccess</c>, and is written with its titles and lines in the same transaction: a repeat skips the whole
''' order and adds only the missing ones.
''' </para>
''' </remarks>
Friend NotInheritable Class AvcDispStep
    Inherits AvcStep

    Private Const HeaderTarget As String = "TZ_Disp_Capitol"
    Private Const TitleTarget As String = "TZ_Disp_Titlu"
    Private Const LineTarget As String = "TZ_Disp_Articol"

    Private Shared ReadOnly Tables As String() = {HeaderTarget, TitleTarget, LineTarget}

    Private _set As AvcDispSet

    Public Overrides ReadOnly Property Key As String
        Get
            Return "Dispozitii"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 5 - Extrabilanț"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Dispoziții bugetare (antet, titluri, desfășurare pe clasificații)"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcDispReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return Tables
        End Get
    End Property

    Public Overrides ReadOnly Property DependsOn As IReadOnlyList(Of String)
        Get
            Return {"Subunitati", "Unitati"}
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
        _set = AvcDispReader.Read(k_context)
        AccessRows = _set.Headers.Count
        RowsToWrite = _set.Headers.Count
    End Sub

    ' ── what the target already holds ───────────────────────────────────────────

    Private Shared Function K2(k_a As Integer, k_b As Integer) As String
        Return k_a.ToString(CultureInfo.InvariantCulture) & "|" & k_b.ToString(CultureInfo.InvariantCulture)
    End Function

    Private NotInheritable Class Target
        ''' <summary>Subunits and classifications, with what the earlier steps of the run will write (verification only).</summary>
        Public Property Lookups As AvcOperatiiLookups
        ''' <summary>The titles of the common nomenclator.</summary>
        Public ReadOnly Property Titles As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        ''' <summary>"IdUnitate|Access order" of the orders an earlier run wrote.</summary>
        Public ReadOnly Property Written As New HashSet(Of String)(StringComparer.Ordinal)
    End Class

    Private Shared Function LoadTarget(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_preview As Boolean) As Target
        Dim k_result As New Target() With {
            .Lookups = AvcOperatiiLookups.Load(k_cn, k_transaction, Nothing, New Dictionary(Of String, AvcPartnerRow)(), k_context.Codes,
                                               If(k_preview, k_context, Nothing))}
        Using k_cmd As New MySqlCommand($"SELECT `Titlu` FROM {AvcSql.Quote(k_context.CommonDatabase)}.`DefaTitlu`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Titles.Add(k_reader.GetString(0))
                End While
            End Using
        End Using
        Using k_cmd As New MySqlCommand("SELECT d.`IdDispAccess`, s.`IdUnitateAccess` FROM `TZ_Disp_Capitol` d " &
                                        "JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = d.`IdSubunitate` " &
                                        "WHERE d.`IdDispAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Written.Add(K2(k_reader.GetInt32(1), k_reader.GetInt32(0)))
                End While
            End Using
        End Using
        Return k_result
    End Function

    ' ── plan ────────────────────────────────────────────────────────────────────

    Private NotInheritable Class Plan
        Public ReadOnly Property Refused As New AvcRefusals()
        Public ReadOnly Property FaraSubunitate As New HashSet(Of Integer)()
        ''' <summary>Only the orders that are not in the target yet, with their titles and lines.</summary>
        Public ReadOnly Property Headers As New List(Of AvcDispHeaderRow)()
        Public ReadOnly Property Titles As New List(Of AvcDispTitleRow)()
        Public ReadOnly Property Lines As New List(Of (Row As AvcDispLineRow, IdClsf As Integer))()
    End Class

    Private Function BuildPlan(k_target As Target, k_context As AvcContext) As Plan
        Dim k_plan As New Plan()
        For Each k_bad In _set.BadRows
            k_plan.Refused.Add(k_bad.Reason, $"{k_bad.What} (unitatea {k_context.UnitLabel(k_bad.IdUnitate)})", k_bad.Source)
        Next
        Dim k_headerKeys As New HashSet(Of String)(_set.Headers.Select(Function(k_h) K2(k_h.IdUnitate, k_h.Id)), StringComparer.Ordinal)

        For Each k_row In _set.Headers
            If Not k_target.Lookups.Subunits.ContainsKey(k_row.IdUnitate) Then
                k_plan.FaraSubunitate.Add(k_row.IdUnitate)
                Continue For
            End If
            If Not k_target.Written.Contains(K2(k_row.IdUnitate, k_row.Id)) Then k_plan.Headers.Add(k_row)
        Next

        ' "IdUnitate|Access title" -> the order it belongs to is not in the target yet
        Dim k_titleIsNew As New Dictionary(Of String, Boolean)(StringComparer.Ordinal)
        For Each k_row In _set.Titles
            Dim k_what As String = $"titlul {k_row.Title} cu IDDispTitlu {k_row.Id.ToString(CultureInfo.InvariantCulture)} (unitatea {k_context.UnitLabel(k_row.IdUnitate)})"
            If Not k_row.IdHeader.HasValue OrElse Not k_headerKeys.Contains(K2(k_row.IdUnitate, k_row.IdHeader.Value)) Then
                k_plan.Refused.Add("Titlu fără dispoziție în Access", k_what, k_row.SourceRow)
                Continue For
            End If
            Dim k_isNew As Boolean = Not k_target.Written.Contains(K2(k_row.IdUnitate, k_row.IdHeader.Value))
            k_titleIsNew(K2(k_row.IdUnitate, k_row.Id)) = k_isNew
            If k_row.Title.Length > 0 AndAlso Not k_target.Titles.Contains(k_row.Title) Then
                k_plan.Refused.Add("Titlu care nu este în nomenclatorul comun (DefaTitlu)", k_what, k_row.SourceRow)
                Continue For
            End If
            If k_isNew Then k_plan.Titles.Add(k_row)
        Next

        For Each k_row In _set.Lines
            Dim k_what As String = $"rândul IDDispSub {k_row.Id.ToString(CultureInfo.InvariantCulture)}, clasificația {k_row.Classification} (unitatea {k_context.UnitLabel(k_row.IdUnitate)})"
            Dim k_isNew As Boolean = False
            If Not k_row.IdTitle.HasValue OrElse Not k_titleIsNew.TryGetValue(K2(k_row.IdUnitate, k_row.IdTitle.Value), k_isNew) Then
                k_plan.Refused.Add("Rând de desfășurare fără titlu în Access", k_what, k_row.SourceRow)
                Continue For
            End If
            Dim k_idClsf As Integer
            If Not k_row.IdClsfAccess.HasValue OrElse Not k_target.Lookups.TryClassification(k_row.IdUnitate, k_row.IdClsfAccess.Value, k_idClsf) Then
                k_plan.Refused.Add("Clasificația rândului nu este în «Clasificatii» (pasul «Unități și clasificații»)",
                                   $"{k_what}, IdClsf {If(k_row.IdClsfAccess.HasValue, k_row.IdClsfAccess.Value.ToString(CultureInfo.InvariantCulture), "gol")}", k_row.SourceRow)
                Continue For
            End If
            If k_isNew Then k_plan.Lines.Add((k_row, k_idClsf))
        Next
        Return k_plan
    End Function

    ' ── verification ────────────────────────────────────────────────────────────

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "Dispozițiile bugetare nu au fost citite din Access."))
                Return k_findings
            End If
            If _set.UnitsWithTable.Count = 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, AccessTable, String.Empty,
                                           "Fișierele Access ale unităților bifate nu au dispoziții bugetare: nimic de migrat."))
                RowsToWrite = 0
                Return k_findings
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, AccessTable, String.Empty,
                                           "Coloane lipsă în Access: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If

            Dim k_target = LoadTarget(k_context, k_cn, Nothing, True)
            Dim k_plan = BuildPlan(k_target, k_context)
            If k_plan.FaraSubunitate.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_LIPSA, FindingClass.Blocant, HeaderTarget, "IdSubunitate",
                    $"Unitățile {String.Join(", ", k_plan.FaraSubunitate.Select(Function(k_uid) k_context.UnitLabel(k_uid)))} au nevoie de subunități. Bifați pasul «Subunități» în aceeași migrare sau creați-le înainte."))
            End If
            k_plan.Refused.AddFindings(k_findings, k_context, HeaderTarget)
            RowsToWrite = k_plan.Headers.Count
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, HeaderTarget, String.Empty,
                                       $"{k_plan.Headers.Count} dispoziții noi, {k_plan.Titles.Count} titluri, {k_plan.Lines.Count} rânduri pe clasificații " &
                                       $"(din {_set.Headers.Count} / {_set.Titles.Count} / {_set.Lines.Count} în Access).", k_plan.Headers.Count))
            If k_plan.Refused.Count = 0 AndAlso HasStatements(k_context, k_cn, Nothing) Then
                ' What the write would link: the titles the target holds and the ones this run adds.
                Dim k_candidates = AvcDispExtrase.ReadStored(k_cn, Nothing)
                k_candidates.AddRange(PlannedCandidates(k_plan))
                AddLinkFindings(k_findings, AvcDispExtrase.Match(k_cn, Nothing, k_candidates, SourcesOf(k_target)))
            End If
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcDispStep.Verify", ex)
            Throw
        End Try
    End Function

    ' ── the statement lines (slice DISP-09) ─────────────────────────────────────

    Private Shared Function HasStatements(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As Boolean
        Return AvcSql.TableExists(k_cn, k_context.TargetDatabase, "FX_Extrase", k_transaction) AndAlso AvcSql.TableExists(k_cn, k_context.TargetDatabase, "FX_Extrase_H", k_transaction)
    End Function

    Private Shared Function SourcesOf(k_target As Target) As Dictionary(Of Integer, String)
        Return k_target.Lookups.Subunits.ToDictionary(Function(k_p) k_p.Key, Function(k_p) k_p.Value.SursaSector)
    End Function

    ' The titles of the orders this run will add, as the verification sees them (no target key yet).
    Private Shared Function PlannedCandidates(k_plan As Plan) As List(Of AvcDispCandidate)
        Dim k_titles = k_plan.Titles.ToLookup(Function(k_t) K2(k_t.IdUnitate, k_t.IdHeader.Value))
        Dim k_result As New List(Of AvcDispCandidate)()
        For Each k_header In k_plan.Headers.Where(Function(k_h) k_h.OrderDate.HasValue)
            Dim k_key As String = K2(k_header.IdUnitate, k_header.Id)
            For Each k_title In k_titles(k_key)
                k_result.Add(New AvcDispCandidate() With {
                    .OrderKey = "P|" & k_key, .Number = k_header.OrderNumber, .OrderDate = k_header.OrderDate.Value, .Account = k_header.Account,
                    .Title = k_title.Title, .Amount = k_title.Amount, .Migrated = True})
            Next
        Next
        Return k_result
    End Function

    Private Shared Sub AddLinkFindings(k_findings As List(Of Finding), k_match As AvcDispMatch)
        k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, TitleTarget, "IDFXE",
                                   $"{k_match.Links.Count} titluri se leagă de extrasele deja descărcate.", k_match.Links.Count))
        If k_match.OtherDate.Count > 0 Then
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, TitleTarget, "IDFXE",
                $"{k_match.OtherDate.Count} linii de extras au altă dată decât dispoziția și NU se leagă: în K-BOT, la dispoziție, «Modifică» apoi «Salvează» vă întreabă.",
                k_match.OtherDate.Count).WithDetail(String.Join(vbLf, k_match.OtherDate)))
        End If
        If k_match.NotLinked.Count > 0 Then
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, TitleTarget, "IDFXE",
                $"{k_match.NotLinked.Count} linii de extras nu se potrivesc și nu se leagă.", k_match.NotLinked.Count).WithDetail(String.Join(vbLf, k_match.NotLinked)))
        End If
    End Sub

    ' ── write ───────────────────────────────────────────────────────────────────

    Private Shared Function OptS(k_value As String) As Object
        Return If(String.IsNullOrEmpty(k_value), Nothing, k_value)
    End Function

    Private Shared Function OptD(k_value As Date?) As Object
        Return If(k_value.HasValue, CObj(k_value.Value), Nothing)
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("Dispozițiile bugetare nu au fost citite din Access.")
            Dim k_target = LoadTarget(k_context, k_cn, k_transaction, False)
            Dim k_plan = BuildPlan(k_target, k_context)
            If k_plan.FaraSubunitate.Count > 0 Then Throw New InvalidOperationException("Unele unități nu au subunitate.")
            If k_plan.Refused.Count > 0 Then
                Throw New InvalidOperationException($"Dispozițiile nu se pot scrie: {k_plan.Refused.FirstText()}. Verificați din nou.")
            End If
            k_dump.WriteComment(HeaderTarget, "Fostele Disp2020_H / Disp2020_S / Disp2020_T; numărul Access al dispoziției în IdDispAccess (o repetare adaugă doar ce lipsește).")

            Dim k_batch As New AvcBatch(k_cn, k_transaction, k_dump)
            Dim k_headerRef As New Dictionary(Of String, AvcRef)(StringComparer.Ordinal)
            Dim k_done As Integer = 0
            For Each k_row In k_plan.Headers
                k_cancel.ThrowIfCancellationRequested()
                k_done += 1
                k_context.Tick(k_done, k_plan.Headers.Count, "«TZ_Disp_Capitol»")
                k_headerRef(K2(k_row.IdUnitate, k_row.Id)) = k_batch.Insert(HeaderTarget, $"dispoziția Access {k_row.Id}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdSubunitate", k_target.Lookups.Subunits(k_row.IdUnitate).IdSubunitate.Value}, {"IdDispAccess", k_row.Id}, {"Numar", k_row.OrderNumber},
                    {"Data", k_row.OrderDate.Value}, {"Cap", k_row.Chapter}, {"CCB", k_row.Account}, {"CreatedAt", OptD(k_row.CreatedAt)}}, True)
            Next
            Dim k_titleRef As New Dictionary(Of String, AvcRef)(StringComparer.Ordinal)
            For Each k_row In k_plan.Titles
                k_cancel.ThrowIfCancellationRequested()
                k_titleRef(K2(k_row.IdUnitate, k_row.Id)) = k_batch.Insert(TitleTarget, $"titlul Access {k_row.Id}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IDDisp", k_headerRef(K2(k_row.IdUnitate, k_row.IdHeader.Value))}, {"Titlu", k_row.Title}, {"Suma", k_row.Amount},
                    {"Explicatie", OptS(k_row.Explanation)}, {"CreatedAt", OptD(k_row.CreatedAt)}}, True)
            Next
            k_done = 0
            For Each k_line In k_plan.Lines
                k_cancel.ThrowIfCancellationRequested()
                Dim k_row = k_line.Row
                k_done += 1
                k_context.Tick(k_done, k_plan.Lines.Count, "«TZ_Disp_Articol»")
                k_batch.Insert(LineTarget, $"rândul Access {k_row.Id}", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdDispTitlu", k_titleRef(K2(k_row.IdUnitate, k_row.IdTitle.Value))}, {"IdClsf", k_line.IdClsf}, {"Clsf", OptS(k_row.Classification)},
                    {"Valoare", k_row.Amount}, {"Explicatie", OptS(k_row.Explanation)}, {"CreatedAt", OptD(k_row.CreatedAt)}})
            Next
            k_batch.Flush()
            k_dump.FlushAll()
            Dim k_linked As Integer = 0
            If HasStatements(k_context, k_cn, k_transaction) Then
                Dim k_match = AvcDispExtrase.Match(k_cn, k_transaction, AvcDispExtrase.ReadStored(k_cn, k_transaction), SourcesOf(k_target))
                AvcDispExtrase.Link(k_cn, k_transaction, k_dump, k_match)
                k_linked = k_match.Links.Count
            End If
            k_progress.Report($"«TZ_Disp_Capitol»: {k_plan.Headers.Count} dispoziții, {k_plan.Titles.Count} titluri, " &
                              $"{k_plan.Lines.Count} rânduri pe clasificații, {k_linked} titluri legate de extras (confirmate la COMMIT).")
            Return New List(Of AvcWritten) From {
                New AvcWritten(HeaderTarget, k_plan.Headers.Count), New AvcWritten(TitleTarget, k_plan.Titles.Count), New AvcWritten(LineTarget, k_plan.Lines.Count)}
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcDispStep.Write", ex)
            Throw
        End Try
    End Function

End Class
