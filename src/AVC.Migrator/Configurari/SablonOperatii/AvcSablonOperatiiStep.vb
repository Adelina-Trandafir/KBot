Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 1, step 5 (slice AV01-14): the Access <c>DefaNoteA</c> + <c>DefaNote</c> (the operation templates, button OCI, form <c>Operatii2020</c>) become
''' <c>Sablon_Operatii</c> + <c>Sablon_OperatiiLinie</c> (named SablonOperatii by the operator, 27.10.2026).
''' </summary>
''' <remarks>
''' <para>
''' Type: the Access types <c>C</c> and <c>M</c> become <c>M</c> (an operation with a classification and a partner on one side), <c>A</c> stays <c>A</c> (and then the kind
''' is <c>A</c>). The classification key of type M is the header's <c>CodPartener</c> when the type was <c>C</c>; otherwise (and when that is not a key) it is read
''' from the classification of the first line, through <c>Clasificatii.IdClsfAcc</c> (the Access <c>IDClsf</c>).
''' </para>
''' <para>
''' Lines: the account is the BASE account, the first seven digits of the resolved Access symbol, and the analytic is what follows the dot of the symbol
''' (<c>421000002A.01</c> -> 4210000 + 01; slice AV01-17; it must exist in <c>TZ_PlanCont</c>); the partner mark <c>XXX</c> becomes «the partner of the operation»,
''' a code becomes a fixed partner (it must exist in <c>Parteneri</c>), empty becomes none. The Access <c>DefaNote.Clsf</c> (the <c>IDClsf</c> of the line) becomes
''' <c>IdClsf</c> through <c>Clasificatii.IdClsfAcc</c>: type M and type A both keep it; type A keeps no form, and keeps the three flags only when the line has a
''' classification. A template with anything the target would refuse (unknown type, journal or
''' account missing, a partner that is not in <c>Parteneri</c>, a classification of a type-A line that is not in <c>Clasificatii</c>, an analytic that is not in the chart
''' of accounts ...) is LEFT OUT whole and named in the verification: a template is never half written.
''' </para>
''' <para>
''' Subunit (slice AV01-18, operator 02.11.2026): as in Access, NOTHING is common between units, so every template is written into the subunit of the unit it comes from
''' (<c>IdSubunitate</c>); the same template in the files of two units is written once for each. The write adds the templates that are not there yet and changes
''' nothing else: a template the operator edited in the window is not overwritten.
''' </para>
''' <para>
''' A template is recognised ONLY by its Access keys (unit + <c>IDA</c>; each line keeps <c>DefaNote.ID</c>), identical templates are all written, two lines of
''' the same form are accepted, and the journal is found by its code alone (slice AV04-01).
''' </para>
''' </remarks>
Partial Friend NotInheritable Class AvcSablonOperatiiStep
    Inherits AvcStep

    Private Shared ReadOnly KeyRegex As New Regex("^[0-9X.]{1,30}$", RegexOptions.CultureInvariant)
    Private Shared ReadOnly FormRegex As New Regex("^[0-9]{2}\.[0-9]{2}$", RegexOptions.CultureInvariant)
    Private Shared ReadOnly HeaderColumns As String() = {"IdJurnal", "IdSubunitate", "Tip", "Fel", "Explicatie", "Compartiment", "FelOP", "Cheie"}
    Private Shared ReadOnly AnalyticRegex As New Regex("^[0-9A-Z_]{1,10}$", RegexOptions.CultureInvariant)
    Private Shared ReadOnly LineColumns As String() = {"IdSablon", "Forma", "IdClsf", "ContDebit", "AnaliticDebit", "ContCredit", "AnaliticCredit", "PartDebitMod", "IdPartDebit",
                                                       "PartCreditMod", "IdPartCredit", "PA", "Ordonantare", "Chelt"}
    ' The Access keys of a template and of a line (slice AV04-01).
    Private Shared ReadOnly HeaderKeyColumns As String() = {"IdUnitateAccess", "IdSablonAccess"}
    Private Shared ReadOnly LineKeyColumns As String() = {"IdLinieAccess"}
    ' The columns slice AV01-17 added to Sablon_OperatiiLinie.
    Private Shared ReadOnly NewLineColumns As String() = {"IdClsf", "AnaliticDebit", "AnaliticCredit"}

    ''' <summary>The classification an Access line points at, as the target holds it (<c>Clasificatii.IdClsfAcc</c> = the Access id).</summary>
    Private NotInheritable Class ClassRef
        Public Property Key As String = String.Empty
        Public Property Form As String = String.Empty
        Public Property IdClsf As Long
    End Class

    ''' <summary>A line with its target values.</summary>
    Private NotInheritable Class ResolvedLine
        Public Property IdAccess As Long
        Public Property Forma As String = String.Empty
        Public Property IdClsf As Long?
        Public Property ContDebit As Integer
        Public Property AnaliticDebit As String = String.Empty
        Public Property ContCredit As Integer
        Public Property AnaliticCredit As String = String.Empty
        ''' <summary>Nothing = no partner.</summary>
        Public Property PartDebitMod As String
        Public Property IdPartDebit As Long?
        Public Property PartCreditMod As String
        Public Property IdPartCredit As Long?
        Public Property PA As Boolean
        Public Property Ordonantare As Boolean
        Public Property Chelt As Boolean
    End Class

    ''' <summary>A template with its target values, or the reasons it is left out.</summary>
    Private NotInheritable Class Resolved
        Public Sub New(k_row As AvcSablonRow)
            Row = k_row
        End Sub

        Public ReadOnly Property Row As AvcSablonRow
        Public Property SursaSector As String = String.Empty
        Public Property IdJurnal As Long?
        ''' <summary>The subunit of the unit the template comes from (Nothing at Verify when the Subunits step of this run has not written it yet).</summary>
        Public Property IdSubunitate As Long?
        ''' <summary>True when an analytic of a line is not in TZ_PlanCont YET (Verify only: the PlanCont step of this run writes it before this step).</summary>
        Public Property PlanPending As Boolean
        Public Property Tip As String = "M"
        Public Property Fel As String = "E"
        Public Property Cheie As String = String.Empty
        Public ReadOnly Property Linii As New List(Of ResolvedLine)()
        Public ReadOnly Property Problems As New List(Of String)()

    End Class

    Private _set As AvcSablonSet

    Public Overrides ReadOnly Property Key As String
        Get
            Return "SablonOperatii"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 1 - Configurare"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Șabloane de operații"
        End Get
    End Property

    Public Overrides ReadOnly Property WritesPartners As Boolean
        Get
            Return True
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcSablonReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return {"Sablon_Operatii", "Sablon_OperatiiLinie"}
        End Get
    End Property

    Public Overrides ReadOnly Property DependsOn As IReadOnlyList(Of String)
        Get
            Return {"Subunitati", "Jurnale", "PlanCont"}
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
        _set = AvcSablonReader.Read(k_context)
        AccessRows = _set.Rows.Count
        RowsToWrite = _set.Rows.Count
    End Sub

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«DefaNoteA» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count = k_context.Units.Count Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty,
                                           "Fișierele Access ale unităților bifate nu au tabelele «DefaNoteA» și «DefaNote»."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count > 0 Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Informativ, AccessTable, String.Empty,
                                           "Fișierul Access nu are «DefaNoteA» / «DefaNote» la unitățile: " & String.Join(", ", _set.UnitsWithoutTable.Select(Function(k_uid) k_context.UnitLabel(k_uid))) & "."))
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Blocant, "Sablon_Operatii", String.Empty,
                                           "«DefaNoteA» / «DefaNote» din Access nu au coloanele: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If

            Dim k_db = k_context.TargetDatabase
            For Each k_table In {"Sablon_Operatii", "Sablon_OperatiiLinie", "TZ_Jurnale", "TZ_Subunitati", "TZ_PlanCont", "Parteneri", "Clasificatii"}
                If Not AvcSql.TableExists(k_cn, k_db, k_table) Then
                    k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, k_table, String.Empty,
                                               $"Tabelul «{k_table}» nu există în «{k_db}». Pentru Sablon_Operatii* rulați sql/AVACONT/Configurari/SablonOperatii/AV01_14_sablon_operatii.sql " &
                                               "pe AVACONT_SURSA și sincronizați schema; «TZ_PlanCont» vine din AV01_04; «Parteneri» și «Clasificatii» vin din KBot.Migrator."))
                End If
            Next
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings
            Dim k_noColumns As List(Of String) = AvcSql.MissingColumns(k_cn, k_db, "Sablon_OperatiiLinie", NewLineColumns)
            If k_noColumns.Count > 0 Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, "Sablon_OperatiiLinie", String.Join(", ", k_noColumns),
                                           "Liniile de șablon nu au coloanele: " & String.Join(", ", k_noColumns) & ". Rulați sql/AVACONT/Configurari/SablonOperatii/AV01_17_sablon_linie_clasificatie_analitic.sql " &
                                           "pe AVACONT_SURSA și sincronizați schema."))
                Return k_findings
            End If
            Dim k_noSubunit As List(Of String) = AvcSql.MissingColumns(k_cn, k_db, "Sablon_Operatii", {"IdSubunitate"})
            If k_noSubunit.Count > 0 Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, "Sablon_Operatii", "IdSubunitate",
                                           "Șabloanele nu au coloana «IdSubunitate». Rulați sql/AVACONT/Configurari/SablonOperatii/AV01_18_sablon_operatii_subunitate.sql " &
                                           "pe AVACONT_SURSA și sincronizați schema."))
                Return k_findings
            End If
            If AvcSql.MissingColumns(k_cn, k_db, "Sablon_Operatii", HeaderKeyColumns).Count > 0 OrElse
               AvcSql.MissingColumns(k_cn, k_db, "Sablon_OperatiiLinie", LineKeyColumns).Count > 0 OrElse
               AvcSql.HasUniqueIndex(k_cn, k_db, "Sablon_OperatiiLinie", "IdSablon", "Forma") Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, "Sablon_Operatii", "IdSablonAccess",
                                           AvcSchemaKeys.ScriptNeeded($"Șabloanele de operații din «{k_db}» nu au cheile din Access sau nu primesc două linii de aceeași formă.")))
                Return k_findings
            End If
            If Not AvcSql.IsNullableColumn(k_cn, k_db, "Sablon_OperatiiLinie", "PartDebitMod") OrElse
               Not AvcSql.IsNullableColumn(k_cn, k_db, "Sablon_OperatiiLinie", "PartCreditMod") Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, "Sablon_OperatiiLinie", "PartDebitMod",
                                           AvcSchemaKeys.SalaryScriptNeeded($"Liniile șabloanelor de operații din «{k_db}» nu primesc «fără partener» gol (NULL).")))
                Return k_findings
            End If
            If _set.Rows.Count = 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "Sablon_Operatii", String.Empty, "«DefaNoteA» nu are niciun rând; nu se scrie nimic."))
                Return k_findings
            End If

            Dim k_missingUnits As List(Of Integer) = UnitsWithoutSubunit(k_context, k_cn, Nothing)
            If k_missingUnits.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_LIPSA, FindingClass.Blocant, "Sablon_Operatii", "IdSubunitate",
                                           $"Șabloanele unităților {String.Join(", ", k_missingUnits.Select(Function(k_uid) k_context.UnitLabel(k_uid)))} intră în subunitatea lor, iar ele nu au încă subunitate. " &
                                           "Bifați pasul «Subunități» (le creează în aceeași migrare) și verificați din nou."))
                Return k_findings
            End If

            _ensure = Nothing
            Dim k_resolved As List(Of Resolved) = Resolve(k_context, k_cn, Nothing)
            _ensure.AddFindings(k_findings, k_context, "Sablon_Operatii", AddressOf WrittenOwner)
            Dim k_clean As List(Of Resolved) = k_resolved.Where(Function(k_r) k_r.Problems.Count = 0).ToList()
            Dim k_left As List(Of Resolved) = k_resolved.Where(Function(k_r) k_r.Problems.Count > 0).ToList()
            ' slice ME01-48: what this step will write, for the verification of «Operatii» (it reads the target, which has no templates yet)
            For Each k_item In k_clean
                k_context.PlannedTemplates((k_item.Row.IdUnitate, k_item.Row.Ida)) = New HashSet(Of Long)(k_item.Linii.Select(Function(k_l) k_l.IdAccess))
            Next
            If k_left.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Atentie, "Sablon_Operatii", "Explicatie",
                                           "șabloane lăsate pe dinafară (se scriu doar cele fără probleme); fiecare rând spune de ce", k_left.Count).
                    WithDetail(String.Join(vbLf, k_left.Select(Function(k_r) $"unitatea {k_context.UnitLabel(k_r.Row.IdUnitate)}, «{k_r.Row.Explicatie}»: {String.Join("; ", k_r.Problems)}"))),
                    k_left.SelectMany(Function(k_r) {k_r.Row.SourceRow}.Concat(k_r.Row.Linii.Select(Function(k_l) k_l.SourceRow)))))
            End If
            RowsToWrite = k_clean.Count
            Dim k_notYet As Integer = k_clean.Where(Function(k_r) Not k_r.IdJurnal.HasValue).Count()
            If k_notYet > 0 Then
                k_findings.Add(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Informativ, "Sablon_Operatii", "IdJurnal",
                                           "șabloane al căror jurnal nu este încă în «TZ_Jurnale»; se caută din nou la scriere, după pasul «Jurnale» (bifați-l); " &
                                           "un șablon al cărui jurnal tot lipsește nu se scrie", k_notYet))
            End If
            Dim k_planNotYet As Integer = k_clean.Where(Function(k_r) k_r.PlanPending).Count()
            If k_planNotYet > 0 Then
                k_findings.Add(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Informativ, "Sablon_Operatii", "AnaliticDebit",
                                           "șabloane cu conturi analitice care nu sunt încă în «TZ_PlanCont»; se caută din nou la scriere, după pasul «PlanCont» (bifați-l); " &
                                           "un șablon al cărui analitic tot lipsește nu se scrie", k_planNotYet))
            End If
            Dim k_mCount As Integer = k_clean.Where(Function(k_r) k_r.Tip = "M").Count()
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "Sablon_Operatii", String.Empty,
                                       $"{k_clean.Count} șabloane ({k_mCount} cu clasificație, {k_clean.Count - k_mCount} diverse), {k_clean.Sum(Function(k_r) k_r.Linii.Count)} linii " &
                                       $"▸ «Sablon_Operatii» / «Sablon_OperatiiLinie» (din {_set.Rows.Count} rânduri Access).", k_clean.Count))

            Using k_cmd As New MySqlCommand("SELECT COUNT(*) FROM `Sablon_Operatii`", k_cn)
                Dim k_existing As Long = Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
                If k_existing > 0 Then
                    k_findings.Add(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Atentie, "Sablon_Operatii", "Explicatie",
                                               $"«Sablon_Operatii» are deja {k_existing} șabloane. Un șablon existent rămâne neschimbat (ce ați editat în fereastră nu se suprascrie); " &
                                               "se adaugă doar cele care lipsesc. Un șablon se recunoaște numai după numerele din Access: unul venit dintr-o migrare veche, fără ele, " &
                                               "intră a doua oară.", CInt(Math.Min(k_existing, Integer.MaxValue))))
                End If
            End Using
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSablonOperatiiStep.Verify", ex)
            Throw
        End Try
    End Function

    ' The units that have templates and no subunit (neither in the target nor planned by the subunits step of this run).
    Private Function UnitsWithoutSubunit(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As List(Of Integer)
        Dim k_map = AvcSubunitStore.UnitMap(k_cn, k_transaction)
        Return _set.Rows.Select(Function(k_r) k_r.IdUnitate).Distinct().
            Where(Function(k_u) Not k_map.ContainsKey(k_u) AndAlso Not k_context.PlannedSubunits.ContainsKey(k_u)).OrderBy(Function(k_u) k_u).ToList()
    End Function

    ' Slice ME01-36: the partners that the templates name and the target lacks (created at the write, NOT suppliers)
    Private _ensure As AvcPartnerEnsure
    ' "IdUnitate|CodPartener" of the partners the step «Parteneri» of this run will add (verification only).
    Private _planned As HashSet(Of String)

    Private Shared Function WrittenOwner(k_owner As Object) As Boolean
        Return DirectCast(k_owner, Resolved).Problems.Count = 0
    End Function

    ' Puts the target values on every template, or the reasons it cannot be written. Server I/O: logs and rethrows.
    Private Function Resolve(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As List(Of Resolved)
        Try
            Dim k_result As New List(Of Resolved)()
            If _ensure Is Nothing Then _ensure = New AvcPartnerEnsure(AvcOperatiiReader.ReadAllPartners(k_context), k_context)
            _planned = If(k_transaction Is Nothing, k_context.PlannedPartners, Nothing)
            Dim k_map = AvcSubunitStore.UnitMap(k_cn, k_transaction)
            Dim k_accounts As HashSet(Of Integer) = LoadAccounts(k_context, k_cn, k_transaction)
            Dim k_journals As Dictionary(Of String, Long) = LoadJournals(k_cn, k_transaction)
            Dim k_analytics As HashSet(Of String) = LoadAnalytics(k_cn, k_transaction)
            ' At Verify the chart of accounts of this run is not written yet: an analytic that is missing then is only noted, and a problem at the write.
            Dim k_atWrite As Boolean = k_transaction IsNot Nothing
            Dim k_partners As New Dictionary(Of String, Long?)(StringComparer.OrdinalIgnoreCase)
            Dim k_classes As New Dictionary(Of String, ClassRef)(StringComparer.Ordinal)
            PrimeLookups(k_cn, k_transaction, k_partners, k_classes)   ' slice AV04-01: one query for all, not one per line
            If k_transaction Is Nothing Then
                ' slice ME01-46: a classification the step «Unități și clasificații» of this run adds (no target id yet)
                For Each k_planned In k_context.PlannedClassifications
                    Dim k_plannedKey As String = $"{k_planned.Key.IdUnitate.ToString(CultureInfo.InvariantCulture)}|{k_planned.Key.IdClsfAcc.ToString(CultureInfo.InvariantCulture)}"
                    Dim k_held As ClassRef = Nothing
                    If k_classes.TryGetValue(k_plannedKey, k_held) AndAlso k_held IsNot Nothing Then Continue For
                    k_classes(k_plannedKey) = New ClassRef() With {.Key = k_planned.Value.ClsfX, .Form = k_planned.Value.Form, .IdClsf = 0}
                Next
            End If
            Using k_partnerCmd As New MySqlCommand("SELECT `IdPartener` FROM `Parteneri` WHERE `IdUnitate` = @unit AND `CodPartener` = @cod", k_cn, k_transaction)
                Using k_classCmd As New MySqlCommand("SELECT `ClsfX`, `Subcapitol`, `IDClsf` FROM `Clasificatii` WHERE `IdClsfAcc` = @id AND `IdUnitate` = @unit LIMIT 1", k_cn, k_transaction)
                    k_partnerCmd.Parameters.Add("@unit", MySqlDbType.Int32)
                    k_partnerCmd.Parameters.Add("@cod", MySqlDbType.VarChar)
                    k_classCmd.Parameters.Add("@id", MySqlDbType.Int64)
                    k_classCmd.Parameters.Add("@unit", MySqlDbType.Int32)
                    For Each k_row In _set.Rows
                        Dim k_item As New Resolved(k_row)
                        k_result.Add(k_item)
                        ResolveHeader(k_row, k_item, k_map, k_context, k_journals, k_cn, k_transaction)
                        If k_item.Linii.Count = 0 AndAlso k_row.Linii.Count = 0 Then k_item.Problems.Add("nu are nicio linie")
                        For Each k_line In k_row.Linii
                            ResolveLine(k_row, k_line, k_item, k_accounts, k_analytics, k_atWrite, k_partners, k_partnerCmd, k_classes, k_classCmd)
                        Next
                        FinishKey(k_row, k_item, k_classes, k_classCmd)
                        CheckTemplate(k_item)
                    Next
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSablonOperatiiStep.Resolve", ex)
            Throw
        End Try
    End Function

    Private Shared Function LoadAccounts(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As HashSet(Of Integer)
        Dim k_result As New HashSet(Of Integer)()
        Using k_cmd As New MySqlCommand($"SELECT `Simbol` FROM {AvcSql.Quote(k_context.CommonDatabase)}.`DefaCont`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Add(k_reader.GetInt32(0))
                End While
            End Using
        End Using
        Return k_result
    End Function

    ' The accounts with an analytic the chart of accounts has, as «base|analytic».
    Private Shared Function LoadAnalytics(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As HashSet(Of String)
        Dim k_result As New HashSet(Of String)(StringComparer.Ordinal)
        Using k_cmd As New MySqlCommand("SELECT DISTINCT `Cont`, `Analitic` FROM `TZ_PlanCont` WHERE `Analitic` IS NOT NULL AND `Analitic` <> ''", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Add($"{k_reader.GetInt32(0).ToString(CultureInfo.InvariantCulture)}|{k_reader.GetString(1)}")
                End While
            End Using
        End Using
        Return k_result
    End Function

    ' The journals by their code, the only key of a journal (slice AV04-01).
    Private Shared Function LoadJournals(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As Dictionary(Of String, Long)
        Dim k_result As New Dictionary(Of String, Long)(StringComparer.OrdinalIgnoreCase)
        Using k_cmd As New MySqlCommand("SELECT `IdJurnal`, `Cod` FROM `TZ_Jurnale`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result(k_reader.GetString(1)) = k_reader.GetInt64(0)
                End While
            End Using
        End Using
        Return k_result
    End Function

    ' Type, kind, journal. Verify and Write both go through here; at Verify time a journal the Jurnale step of this run will write is not in the target yet,
    ' so a missing journal is only a problem when the table has been written (the caller decides: see Write).
    Private Sub ResolveHeader(k_row As AvcSablonRow, k_item As Resolved, k_map As Dictionary(Of Integer, AvcSubunitRef), k_context As AvcContext,
                              k_journals As Dictionary(Of String, Long), k_cn As MySqlConnection, k_transaction As MySqlTransaction)
        Dim k_sub As AvcSubunitRef = Nothing
        Dim k_planned As AvcSubunit = Nothing
        If k_map.TryGetValue(k_row.IdUnitate, k_sub) Then
            k_item.SursaSector = k_sub.SursaSector
            k_item.IdSubunitate = k_sub.IdSubunitate
        ElseIf k_context.PlannedSubunits.TryGetValue(k_row.IdUnitate, k_planned) Then
            k_item.SursaSector = k_planned.SursaSector
        End If
        Select Case k_row.TipAccess
            Case "A"
                k_item.Tip = "A"
                k_item.Fel = "A"
            Case "C", "M"
                k_item.Tip = "M"
                If k_row.Fel = "E" OrElse k_row.Fel = "P" Then
                    k_item.Fel = k_row.Fel
                Else
                    ' slice AV20-02: the message names the Access column and says what it holds, an empty one included
                    k_item.Problems.Add($"în Access («DefaNoteA») șablonul are tipul «{k_row.TipAccess}» (operație cu clasificație), " &
                                        If(String.IsNullOrWhiteSpace(k_row.Fel), "dar coloana «Fel» este goală",
                                           $"dar coloana «Fel» are «{k_row.Fel}»") &
                                        "; ea trebuie să fie E (evidențiere) sau P (plată). Completați-o în Access")
                End If
            Case Else
                k_item.Problems.Add($"tipul «{k_row.TipAccess}» nu este A, C sau M")
        End Select
        If String.IsNullOrWhiteSpace(k_row.Explicatie) Then k_item.Problems.Add("fără explicație")
        If k_row.Explicatie.Length > 255 OrElse k_row.Compartiment.Length > 50 OrElse k_row.FelOP.Length > 50 Then k_item.Problems.Add("explicația, compartimentul sau felul OP sunt prea lungi")
        Dim k_id As Long = 0
        If k_journals.TryGetValue(k_row.Jurnal, k_id) Then k_item.IdJurnal = k_id
    End Sub

    Private Sub ResolveLine(k_row As AvcSablonRow, k_line As AvcSablonLinieRow, k_item As Resolved, k_accounts As HashSet(Of Integer),
                            k_analytics As HashSet(Of String), k_atWrite As Boolean,
                            k_partners As Dictionary(Of String, Long?), k_partnerCmd As MySqlCommand,
                            k_classes As Dictionary(Of String, ClassRef), k_classCmd As MySqlCommand)
        Dim k_resolved As New ResolvedLine() With {.IdAccess = k_line.IdAccess, .PA = k_line.PA, .Ordonantare = k_line.Ordonantare, .Chelt = k_line.Chelt}
        k_resolved.ContDebit = BaseAccount(k_line.ContDebit, k_accounts, k_analytics, k_atWrite, "debit", k_item, k_resolved.AnaliticDebit)
        k_resolved.ContCredit = BaseAccount(k_line.ContCredit, k_accounts, k_analytics, k_atWrite, "credit", k_item, k_resolved.AnaliticCredit)
        ResolvePartner(k_row, k_line.PartDebit, "debit", k_line.SourceRow, k_partners, k_partnerCmd, k_item, k_resolved.PartDebitMod, k_resolved.IdPartDebit)
        ResolvePartner(k_row, k_line.PartCredit, "credit", k_line.SourceRow, k_partners, k_partnerCmd, k_item, k_resolved.PartCreditMod, k_resolved.IdPartCredit)
        ' The classification of the line (Access DefaNote.Clsf = Clasificatii.IdClsfAcc).
        Dim k_class As ClassRef = Nothing
        If k_line.Clsf > 0 Then k_class = LookUpClass(k_row.IdUnitate, k_line.Clsf, k_classes, k_classCmd)
        Dim k_form As String = k_line.Forma.Trim()
        If k_form.Length = 0 AndAlso k_item.Tip = "M" AndAlso k_class IsNot Nothing Then k_form = k_class.Form
        If k_form.Length > 0 AndAlso Not FormRegex.IsMatch(k_form) Then k_item.Problems.Add($"forma «{k_form}» nu este de felul NN.NN")
        k_resolved.Forma = k_form
        If k_class IsNot Nothing Then k_resolved.IdClsf = k_class.IdClsf
        If k_item.Tip = "A" Then
            ' Type A: no form; the classification belongs to the line, and so do the flags, which need it.
            k_resolved.Forma = String.Empty
            If k_line.Clsf > 0 AndAlso k_class Is Nothing Then
                k_item.Problems.Add($"clasificația liniei (IDClsf {k_line.Clsf.ToString(CultureInfo.InvariantCulture)}) nu este în «Clasificatii» (bifați pasul «Unități și clasificații»)")
            End If
            If Not k_resolved.IdClsf.HasValue Then
                k_resolved.PA = False
                k_resolved.Ordonantare = False
                k_resolved.Chelt = False
            End If
        Else
            If k_resolved.PA AndAlso k_item.Fel <> "E" Then k_resolved.PA = False
            If k_resolved.Ordonantare AndAlso k_item.Fel <> "P" Then k_resolved.Ordonantare = False
        End If
        k_item.Linii.Add(k_resolved)
    End Sub

    ' The base account: the first seven digits of the Access symbol, which must be in DefaCont; what follows the dot is the analytic (it must be in TZ_PlanCont).
    Private Shared Function BaseAccount(k_symbol As String, k_accounts As HashSet(Of Integer), k_analytics As HashSet(Of String), k_atWrite As Boolean,
                                        k_side As String, k_item As Resolved, ByRef k_analytic As String) As Integer
        Dim k_text As String = k_symbol.Trim()
        k_analytic = String.Empty
        Dim k_dot As Integer = k_text.IndexOf("."c)
        If k_dot >= 0 Then
            k_analytic = k_text.Substring(k_dot + 1).Trim().ToUpperInvariant()
            k_text = k_text.Substring(0, k_dot)
        End If
        Dim k_number As Integer
        If k_text.Length < 7 OrElse Not Integer.TryParse(k_text.Substring(0, 7), NumberStyles.None, CultureInfo.InvariantCulture, k_number) Then
            k_item.Problems.Add($"contul de la {k_side} «{k_symbol}» nu începe cu un cont de șapte cifre")
            k_analytic = String.Empty
            Return 0
        End If
        If Not k_accounts.Contains(k_number) Then
            k_item.Problems.Add($"contul {k_number.ToString(CultureInfo.InvariantCulture)} de la {k_side} nu este în nomenclatorul de conturi")
            k_analytic = String.Empty
            Return 0
        End If
        If k_analytic.Length > 0 Then
            If Not AnalyticRegex.IsMatch(k_analytic) Then
                k_item.Problems.Add($"analiticul «{k_analytic}» al contului {k_number.ToString(CultureInfo.InvariantCulture)} de la {k_side} nu are doar cifre, litere mari și _ (cel mult 10)")
                k_analytic = String.Empty
            ElseIf Not k_analytics.Contains($"{k_number.ToString(CultureInfo.InvariantCulture)}|{k_analytic}") Then
                If k_atWrite Then
                    k_item.Problems.Add($"contul {k_number.ToString(CultureInfo.InvariantCulture)}.{k_analytic} de la {k_side} nu este în planul de conturi (rulați pasul «PlanCont»)")
                Else
                    k_item.PlanPending = True
                End If
            End If
        End If
        Return k_number
    End Function

    ' XXX = the partner of the operation, a code = a fixed partner (it must exist), empty = none.
    Private Sub ResolvePartner(k_row As AvcSablonRow, k_mark As String, k_side As String, k_source As AvcSourceRow, k_partners As Dictionary(Of String, Long?),
                                      k_cmd As MySqlCommand, k_item As Resolved, ByRef k_mode As String, ByRef k_id As Long?)
        Dim k_text As String = k_mark.Trim()
        k_mode = Nothing
        k_id = Nothing
        If k_text.Length = 0 Then Return
        If String.Equals(k_text, "XXX", StringComparison.OrdinalIgnoreCase) Then
            k_mode = "OPERATIE"
            Return
        End If
        Dim k_key As String = $"{k_row.IdUnitate.ToString(CultureInfo.InvariantCulture)}|{k_text}"
        If Not k_partners.TryGetValue(k_key, k_id) Then
            k_cmd.Parameters("@unit").Value = k_row.IdUnitate
            k_cmd.Parameters("@cod").Value = k_text
            Dim k_found As Object = k_cmd.ExecuteScalar()
            k_id = If(k_found Is Nothing OrElse k_found Is DBNull.Value, CType(Nothing, Long?), Convert.ToInt64(k_found, CultureInfo.InvariantCulture))
            k_partners(k_key) = k_id
        End If
        If k_id.HasValue Then
            k_mode = "FIX"
        ElseIf _planned IsNot Nothing AndAlso _planned.Contains(k_key) Then
            k_mode = "FIX"   ' the step «Parteneri» of this run adds it before the write reaches the templates
        ElseIf _ensure.Ensure(k_row.IdUnitate, k_text, k_side, k_item, k_source, k_id) Then
            k_mode = "FIX"   ' missing from Parteneri: created at the write (not a supplier); until then it only counts as known
        Else
            k_item.Problems.Add($"partenerul «{k_text}» de la {k_side} nu este în «Parteneri» (bifați pasul «Parteneri»)")
        End If
    End Sub

    ' The key and the subchapter of the classification an Access line points at (the target holds the Access id in IdClsfAcc); Nothing = not found.
    Private Shared Function LookUpClass(k_idUnitate As Integer, k_idClsf As Long, k_classes As Dictionary(Of String, ClassRef), k_cmd As MySqlCommand) As ClassRef
        Dim k_cacheKey As String = $"{k_idUnitate.ToString(CultureInfo.InvariantCulture)}|{k_idClsf.ToString(CultureInfo.InvariantCulture)}"
        Dim k_value As ClassRef = Nothing
        If k_classes.TryGetValue(k_cacheKey, k_value) Then Return k_value
        k_cmd.Parameters("@id").Value = k_idClsf
        k_cmd.Parameters("@unit").Value = k_idUnitate
        Using k_reader = k_cmd.ExecuteReader()
            If k_reader.Read() Then
                k_value = New ClassRef() With {
                    .Key = Convert.ToString(k_reader.GetValue(0), CultureInfo.InvariantCulture), .Form = Convert.ToString(k_reader.GetValue(1), CultureInfo.InvariantCulture),
                    .IdClsf = Convert.ToInt64(k_reader.GetValue(2), CultureInfo.InvariantCulture)}
            End If
        End Using
        k_classes(k_cacheKey) = k_value
        Return k_value
    End Function

    ' The key of a type-M template: the header's CodPartener when it is one (the old type C), else the classification of the first line that has one.
    Private Shared Sub FinishKey(k_row As AvcSablonRow, k_item As Resolved, k_classes As Dictionary(Of String, ClassRef), k_cmd As MySqlCommand)
        If k_item.Tip <> "M" Then Return
        If String.Equals(k_row.TipAccess, "C", StringComparison.Ordinal) AndAlso KeyRegex.IsMatch(k_row.CodPartener.Trim().ToUpperInvariant()) Then
            k_item.Cheie = k_row.CodPartener.Trim().ToUpperInvariant()
            Return
        End If
        For Each k_line In k_row.Linii.Where(Function(k_l) k_l.Clsf > 0)
            Dim k_class As ClassRef = LookUpClass(k_row.IdUnitate, k_line.Clsf, k_classes, k_cmd)
            If k_class IsNot Nothing AndAlso KeyRegex.IsMatch(k_class.Key.ToUpperInvariant()) Then
                k_item.Cheie = k_class.Key.ToUpperInvariant()
                Return
            End If
        Next
        k_item.Problems.Add("nu se poate stabili cheia clasificației (nici antetul, nici liniile nu duc la o clasificație din «Clasificatii»)")
    End Sub

    ' What the target would refuse: a partner on both sides or on none for type M (two lines of the same form are accepted).
    Private Shared Sub CheckTemplate(k_item As Resolved)
        If k_item.Tip = "M" Then
            Dim k_bad As Integer = k_item.Linii.Where(Function(k_l) (k_l.PartDebitMod IsNot Nothing) = (k_l.PartCreditMod IsNot Nothing)).Count()
            If k_bad > 0 Then k_item.Problems.Add($"{k_bad} linii fără partener sau cu partener pe amândouă părțile (o operație cu clasificație are partener pe o singură parte)")
        End If
        If k_item.Linii.Count = 0 AndAlso Not k_item.Problems.Contains("nu are nicio linie") Then k_item.Problems.Add("nu are nicio linie")
    End Sub

    ' The columns of a template as written (the write adds the Access keys).
    Private Shared Function HeaderValues(k_item As Resolved) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase) From {
            {"IdJurnal", k_item.IdJurnal.Value}, {"IdSubunitate", k_item.IdSubunitate.Value}, {"Tip", k_item.Tip}, {"Fel", k_item.Fel}, {"Explicatie", k_item.Row.Explicatie},
            {"Compartiment", If(k_item.Row.Compartiment.Length = 0, DBNull.Value, CObj(k_item.Row.Compartiment))},
            {"FelOP", If(k_item.Fel <> "P" OrElse k_item.Row.FelOP.Length = 0, DBNull.Value, CObj(k_item.Row.FelOP))},
            {"Cheie", If(k_item.Cheie.Length = 0, DBNull.Value, CObj(k_item.Cheie))}}
    End Function

    ' The columns of a line as written (the write adds the Access key).
    Private Shared Function LineValues(k_line As ResolvedLine, k_idSablon As Long) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase) From {
            {"IdSablon", k_idSablon},
            {"Forma", If(k_line.Forma.Length = 0, DBNull.Value, CObj(k_line.Forma))},
            {"IdClsf", If(k_line.IdClsf.HasValue, CObj(k_line.IdClsf.Value), DBNull.Value)},
            {"ContDebit", k_line.ContDebit}, {"ContCredit", k_line.ContCredit},
            {"AnaliticDebit", If(k_line.AnaliticDebit.Length = 0, DBNull.Value, CObj(k_line.AnaliticDebit))},
            {"AnaliticCredit", If(k_line.AnaliticCredit.Length = 0, DBNull.Value, CObj(k_line.AnaliticCredit))},
            {"PartDebitMod", If(k_line.PartDebitMod Is Nothing, DBNull.Value, CObj(k_line.PartDebitMod))}, {"IdPartDebit", If(k_line.IdPartDebit.HasValue, CObj(k_line.IdPartDebit.Value), DBNull.Value)},
            {"PartCreditMod", If(k_line.PartCreditMod Is Nothing, DBNull.Value, CObj(k_line.PartCreditMod))}, {"IdPartCredit", If(k_line.IdPartCredit.HasValue, CObj(k_line.IdPartCredit.Value), DBNull.Value)},
            {"PA", If(k_line.PA, 1, 0)}, {"Ordonantare", If(k_line.Ordonantare, 1, 0)}, {"Chelt", If(k_line.Chelt, 1, 0)}}
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("«DefaNoteA» nu a fost citit din Access.")
            If _set.Rows.Count = 0 Then
                k_progress.Report("«Sablon_Operatii»: «DefaNoteA» nu are rânduri, nimic de scris.")
                Return New List(Of AvcWritten) From {New AvcWritten("Sablon_Operatii", 0), New AvcWritten("Sablon_OperatiiLinie", 0)}
            End If
            If UnitsWithoutSubunit(k_context, k_cn, k_transaction).Count > 0 Then
                Throw New InvalidOperationException("Unele unități cu șabloane nu au subunitate: bifați pasul «Subunități».")
            End If
            ' The journals step wrote its journals inside this transaction: they are found now.
            _ensure = Nothing
            Resolve(k_context, k_cn, k_transaction)   ' first pass: collects the missing partners (nothing is written)
            _ensure.CreateNeeded(k_cn, k_transaction, k_dump, AddressOf WrittenOwner, k_cancel)
            _ensure.ReportCreated(k_context, k_dump, k_progress)
            Dim k_resolved As List(Of Resolved) = Resolve(k_context, k_cn, k_transaction)
            For Each k_noSub In k_resolved.Where(Function(k_r) k_r.Problems.Count = 0 AndAlso Not k_r.IdSubunitate.HasValue)
                k_noSub.Problems.Add("unitatea nu are subunitate în țintă (bifați pasul «Subunități»)")
            Next
            Dim k_noJournal As List(Of Resolved) = k_resolved.Where(Function(k_r) k_r.Problems.Count = 0 AndAlso Not k_r.IdJurnal.HasValue).ToList()
            If k_noJournal.Count > 0 Then
                k_progress.Report($"«Sablon_Operatii»: {k_noJournal.Count} șabloane au un jurnal care nu există în «TZ_Jurnale» (bifați pasul «Jurnale»); nu se scriu.")
            End If
            Dim k_ready As IEnumerable(Of Resolved) = k_resolved.Where(Function(k_r) k_r.Problems.Count = 0 AndAlso k_r.IdJurnal.HasValue)
            Dim k_toWrite As List(Of Resolved) = k_ready.
                OrderBy(Function(k_r) k_r.SursaSector, StringComparer.Ordinal).ThenBy(Function(k_r) k_r.Tip, StringComparer.Ordinal).
                ThenBy(Function(k_r) k_r.Cheie, StringComparer.Ordinal).ThenBy(Function(k_r) k_r.Row.Explicatie, StringComparer.OrdinalIgnoreCase).ToList()
            k_dump.WriteComment("Sablon_Operatii", "Fostele «DefaNoteA» + «DefaNote»: tip A sau M (C și M din Access devin M), subunitatea și jurnalul unității, cheia clasificației; conturile sunt cele de bază cu analitic, iar fiecare linie are clasificația ei (IdClsf).")

            ' Written in groups; a template the target holds with the same Access keys stays as it is (slice AV04-01).
            Return _ensure.AppendWritten(WriteByAccessKeys(k_context, k_cn, k_transaction, k_dump, k_progress, k_cancel, k_toWrite))
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSablonOperatiiStep.Write", ex)
            Throw
        End Try
    End Function

End Class
