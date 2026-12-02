Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 1, step 6 (slice AV01-15): the Access salary template (<c>DefaSalarii</c> articles with their <c>DefaSalariiVA</c> retentions, <c>DefaSalariiPC</c> viraments and
''' <c>DefaSalariiPN</c> cash payments) becomes <c>TZ_SablonSalarii</c> + <c>TZ_SablonSalariiLinie</c> (named SablonSalarii by the operator).
''' </summary>
''' <remarks>
''' <para>
''' An article goes to the subunit of its unit (the chapter <c>Cap</c> must be the one of that subunit). Accounts are the BASE accounts (the first seven digits of the Access
''' symbol, which must be in <c>DefaCont</c>); a partner code is a fixed partner (it must exist in <c>Parteneri</c>), empty is none (NULL). A salary template has no
''' «partner of the operation»: a mark <c>XXX</c> on a line that would be brought stops the migration (slice AV03-11).
''' Nothing Access holds is changed on the way (slice ME01-39): an article is LEFT OUT whole and named in the verification when the target would refuse it (no virament,
''' an account or partner that is missing ...) or when writing it would mean changing it: a retention whose debit is not the credit of its article, a virament paying a
''' retention that is hidden or under another article, two «CM» lines of the same kind. A virament whose retention is gone from Access altogether (slice ME01-46)
''' is brought with no retention (<c>NULL</c> parent) and named as a warning. Article 10.03.06 is the one
''' special case (see <see cref="AvcSal100306"/>). Rows hidden in Access (<c>Ascuns</c>) are not migrated.
''' </para>
''' <para>
''' An article is recognised ONLY by its Access keys (unit + <c>IDS</c>; each line keeps <c>IDVA</c> / <c>IDPC</c> / <c>IDPN</c>), and several articles with the
''' same chapter, classification and explanation are all written. The write adds the articles the target does not have and changes nothing else.
''' </para>
''' </remarks>
Partial Friend NotInheritable Class AvcSablonSalariiStep
    Inherits AvcStep

    Private Shared ReadOnly ClsfRegex As New Regex("^[0-9]{2}\.[0-9]{2}\.[0-9]{2}$", RegexOptions.CultureInvariant)
    Private Shared ReadOnly SixDigits As New Regex("^[0-9]{6}$", RegexOptions.CultureInvariant)
    Private Shared ReadOnly HeaderColumns As String() = {"IdSubunitate", "Clasificatie", "Explicatie", "ContDebit", "ContCredit", "IdPartDebit", "IdPartCredit"}
    Private Shared ReadOnly LineColumns As String() = {"IDS", "Tip", "IDLVA", "Ordine", "Explicatie", "ContDebit", "ContCredit", "IdPartDebit", "IdPartCredit", "EsteCM"}

    ' The Access keys of an article and of a line (slice AV04-01).
    Private Shared ReadOnly HeaderKeyColumns As String() = {"IdUnitateAccess", "IdArticolAccess"}
    Private Shared ReadOnly LineKeyColumns As String() = {"IdLinieAccess"}

    Private NotInheritable Class ResolvedLine
        Public Property Source As AvcSalLinieRow
        Public Property ContDebit As Integer
        Public Property ContCredit As Integer
        Public Property IdPartDebit As Long?
        Public Property IdPartCredit As Long?
        Public Property EsteCM As Boolean
    End Class

    Private NotInheritable Class Resolved
        Public Sub New(k_row As AvcSalArticolRow)
            Row = k_row
        End Sub

        Public ReadOnly Property Row As AvcSalArticolRow
        Public Property IdSubunitate As Long?
        Public Property Clasificatie As String = String.Empty
        Public Property ContDebit As Integer
        Public Property ContCredit As Integer
        Public Property IdPartDebit As Long?
        Public Property IdPartCredit As Long?
        ''' <summary>Slice AV03-11: the sides that hold «XXX» (partner of the operation), which a salary template cannot hold.</summary>
        Public ReadOnly Property OperationMarks As New List(Of String)()
        Public ReadOnly Property OperationMarkSources As New List(Of AvcSourceRow)()
        Public ReadOnly Property Linii As New List(Of ResolvedLine)()
        Public ReadOnly Property Problems As New List(Of String)()
        ''' <summary>Slice ME01-39: the lines of article 10.03.06 that are not brought, by name.</summary>
        Public ReadOnly Property NotBrought As New List(Of String)()
        ''' <summary>Slice ME01-40: the Access rows of <see cref="NotBrought"/>.</summary>
        Public ReadOnly Property NotBroughtSources As New List(Of AvcSourceRow)()
        ''' <summary>Slice ME01-46: the viraments whose retention (<c>IDVAA</c>) does not exist in Access at all; brought with no retention, to be linked in K-BOT.</summary>
        Public ReadOnly Property Orphans As New List(Of String)()
        Public ReadOnly Property OrphanSources As New List(Of AvcSourceRow)()
    End Class

    Private _set As AvcSalSet

    Public Overrides ReadOnly Property Key As String
        Get
            Return "SablonSalarii"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 1 - Configurare"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Șabloane de salarii"
        End Get
    End Property

    Public Overrides ReadOnly Property WritesPartners As Boolean
        Get
            Return True
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcSalReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return {"TZ_SablonSalarii", "TZ_SablonSalariiLinie"}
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
        _set = AvcSalReader.Read(k_context)
        AccessRows = _set.Rows.Count
        RowsToWrite = _set.Rows.Count
    End Sub

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«DefaSalarii» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count = k_context.Units.Count Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty,
                                           "Fișierele Access ale unităților bifate nu au tabelele «DefaSalarii», «DefaSalariiVA», «DefaSalariiPC» și «DefaSalariiPN»."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count > 0 Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Informativ, AccessTable, String.Empty,
                                           "Fișierul Access nu are tabelele șablonului de salarii la unitățile: " & String.Join(", ", _set.UnitsWithoutTable.Select(Function(k_uid) k_context.UnitLabel(k_uid))) & "."))
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Blocant, "TZ_SablonSalarii", String.Empty,
                                           "Tabelele șablonului de salarii din Access nu au coloanele: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If

            Dim k_db = k_context.TargetDatabase
            For Each k_table In {"TZ_SablonSalarii", "TZ_SablonSalariiLinie", "TZ_Subunitati", "Parteneri"}
                If Not AvcSql.TableExists(k_cn, k_db, k_table) Then
                    k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, k_table, String.Empty,
                                               $"Tabelul «{k_table}» nu există în «{k_db}». Pentru TZ_SablonSalarii* rulați sql/AVACONT/Configurari/SablonSalarii/AV01_15_sablon_salarii.sql " &
                                               "pe AVACONT_SURSA și sincronizați schema; «Parteneri» vine din KBot.Migrator."))
                End If
            Next
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings
            If AvcSql.MissingColumns(k_cn, k_db, "TZ_SablonSalarii", {"IDS"}).Count > 0 OrElse
               AvcSql.MissingColumns(k_cn, k_db, "TZ_SablonSalariiLinie", {"IDL", "IDS", "IDLVA"}).Count > 0 Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, "TZ_SablonSalarii", "IDS",
                                           AvcSchemaKeys.SalaryScriptNeeded($"Șabloanele de salarii din «{k_db}» au coloanele vechi.")))
                Return k_findings
            End If
            If AvcSql.MissingColumns(k_cn, k_db, "TZ_SablonSalarii", HeaderKeyColumns).Count > 0 OrElse
               AvcSql.MissingColumns(k_cn, k_db, "TZ_SablonSalariiLinie", LineKeyColumns).Count > 0 Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, "TZ_SablonSalarii", "IdArticolAccess",
                                           AvcSchemaKeys.ScriptNeeded($"Șabloanele de salarii din «{k_db}» nu au cheile din Access.")))
                Return k_findings
            End If
            If _set.Rows.Count = 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_SablonSalarii", String.Empty, "«DefaSalarii» nu are niciun articol; nu se scrie nimic."))
                Return k_findings
            End If
            Dim k_noSub As List(Of Integer) = _set.Rows.Select(Function(k_r) k_r.IdUnitate).Distinct().
                Where(Function(k_u) Not k_context.PlannedSubunits.ContainsKey(k_u) AndAlso Not AvcSubunitStore.UnitMap(k_cn, Nothing).ContainsKey(k_u)).ToList()
            If k_noSub.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_LIPSA, FindingClass.Blocant, "TZ_SablonSalarii", "IdSubunitate",
                                           $"Articolele unităților {String.Join(", ", k_noSub.Select(Function(k_uid) k_context.UnitLabel(k_uid)))} merg la subunitatea lor, iar ele nu au încă subunitate. " &
                                           "Bifați pasul «Subunități» (le creează în aceeași migrare) și verificați din nou."))
                Return k_findings
            End If

            If _set.SpecialPayroll.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Blocant, "TZ_SablonSalarii", String.Empty, AvcSal100306.PayrollBlock, _set.SpecialPayroll.Count).
                    WithDetail(String.Join(vbLf, _set.SpecialPayroll.Select(Function(k_s) $"unitatea {k_context.UnitLabel(k_s.IdUnitate)}, {k_s.Text}"))),
                    _set.SpecialPayroll.SelectMany(Function(k_s) k_s.Sources)))
            End If

            _ensure = Nothing
            Dim k_resolved As List(Of Resolved) = Resolve(k_context, k_cn, Nothing)
            _ensure.AddFindings(k_findings, k_context, "TZ_SablonSalarii", AddressOf WrittenOwner)
            Dim k_marked As List(Of Resolved) = k_resolved.Where(Function(k_r) k_r.OperationMarks.Count > 0).ToList()
            If k_marked.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Blocant, "TZ_SablonSalarii", "IdPartDebit",
                                           OperationMarkBlock, k_marked.Sum(Function(k_r) k_r.OperationMarks.Count)).
                    WithDetail(String.Join(vbLf, k_marked.Select(Function(k_r) $"unitatea {k_context.UnitLabel(k_r.Row.IdUnitate)}, «{k_r.Row.Clsf}» {k_r.Row.Explicatie}: {String.Join(", ", k_r.OperationMarks)}"))),
                    k_marked.SelectMany(Function(k_r) k_r.OperationMarkSources)))
            End If
            Dim k_partial As List(Of Resolved) = k_resolved.Where(Function(k_r) k_r.NotBrought.Count > 0).ToList()
            If k_partial.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Atentie, "TZ_SablonSalarii", "Explicatie",
                                           "articolul 10.03.06: se aduce doar partea normală (liniile cu debitul = creditul articolului); liniile de mai jos NU se aduc",
                                           k_partial.Sum(Function(k_r) k_r.NotBrought.Count)).
                    WithDetail(String.Join(vbLf, k_partial.Select(Function(k_r) $"unitatea {k_context.UnitLabel(k_r.Row.IdUnitate)}, «{k_r.Row.Explicatie}»: {String.Join(", ", k_r.NotBrought)}"))),
                    k_partial.SelectMany(Function(k_r) {k_r.Row.SourceRow}.Concat(k_r.NotBroughtSources))))
            End If
            Dim k_orphaned As List(Of Resolved) = k_resolved.Where(Function(k_r) k_r.Orphans.Count > 0).ToList()
            If k_orphaned.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Atentie, "TZ_SablonSalariiLinie", "IdParinte",
                                           "linii de virament care arată spre o reținere ștearsă din Access; se aduc FĂRĂ reținere (legătura se poate face în K-BOT)",
                                           k_orphaned.Sum(Function(k_r) k_r.Orphans.Count)).
                    WithDetail(String.Join(vbLf, k_orphaned.Select(Function(k_r) $"unitatea {k_context.UnitLabel(k_r.Row.IdUnitate)}, «{k_r.Row.Clsf}» {k_r.Row.Explicatie}: {String.Join("; ", k_r.Orphans)}"))),
                    k_orphaned.SelectMany(Function(k_r) k_r.OrphanSources)))
            End If
            Dim k_clean As List(Of Resolved) = k_resolved.Where(Function(k_r) k_r.Problems.Count = 0).ToList()
            Dim k_left As List(Of Resolved) = k_resolved.Where(Function(k_r) k_r.Problems.Count > 0).ToList()
            If k_left.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Atentie, "TZ_SablonSalarii", "Explicatie",
                                           "articole lăsate pe dinafară (se scriu doar cele fără probleme); fiecare rând spune de ce", k_left.Count).
                    WithDetail(String.Join(vbLf, k_left.Select(Function(k_r) $"unitatea {k_context.UnitLabel(k_r.Row.IdUnitate)}, «{k_r.Row.Clsf}» {k_r.Row.Explicatie}: {String.Join("; ", k_r.Problems)}"))),
                    k_left.SelectMany(Function(k_r) {k_r.Row.SourceRow}.Concat(k_r.Row.Linii.Select(Function(k_l) k_l.SourceRow)))))
            End If
            If _set.HiddenRows > 0 Then
                k_findings.Add(New Finding(AvcKinds.SABLON_INVALID, FindingClass.Informativ, "TZ_SablonSalarii", String.Empty,
                                           "rânduri ascunse în Access (ștergerea de acolo); nu se migrează", _set.HiddenRows))
            End If
            RegisterPlanned(k_context, k_cn, k_clean)
            RowsToWrite = k_clean.Count
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_SablonSalarii", String.Empty,
                                       $"{k_clean.Count} articole, {k_clean.Sum(Function(k_r) k_r.Linii.Count)} linii ▸ «TZ_SablonSalarii» / «TZ_SablonSalariiLinie» (din {_set.Rows.Count} articole Access).", k_clean.Count))
            Using k_cmd As New MySqlCommand("SELECT COUNT(*) FROM `TZ_SablonSalarii`", k_cn)
                Dim k_existing As Long = Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
                If k_existing > 0 Then
                    k_findings.Add(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Atentie, "TZ_SablonSalarii", "Explicatie",
                                               $"«TZ_SablonSalarii» are deja {k_existing} articole. Un articol existent rămâne neschimbat (ce ați editat în fereastră nu se suprascrie); " &
                                               "se adaugă doar cele care lipsesc. Un articol se recunoaște numai după numerele din Access: unul venit dintr-o migrare veche, fără ele, " &
                                               "intră a doua oară.", CInt(Math.Min(k_existing, Integer.MaxValue))))
                End If
            End Using
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSablonSalariiStep.Verify", ex)
            Throw
        End Try
    End Function

    Private Const OperationMarkBlock As String = "partenerul «XXX» (al operației) în șablonul de salarii: aici partenerul e fix sau lipsește"

    ' Slice AV03-10: the template rows this run will bring, for the verification of the pay-roll step. An article the target already holds (by
    ' its Access keys) is not written again; the pay-roll step reads that one from the target.
    Private Shared Sub RegisterPlanned(k_context As AvcContext, k_cn As MySqlConnection, k_clean As List(Of Resolved))
        Dim k_existing As Dictionary(Of String, Long) = ReadArticleIds(k_cn, Nothing)
        For Each k_item In k_clean
            If k_existing.ContainsKey(AccessKey(k_item.Row.IdUnitate, k_item.Row.Ids)) Then Continue For
            Dim k_unit As Integer = k_item.Row.IdUnitate
            k_context.SalaryTemplate((k_unit, "ANG", k_item.Row.Ids)) = New AvcSalTemplateRef() With {.ArticleAccessId = k_item.Row.Ids}
            For Each k_line In k_item.Linii
                k_context.SalaryTemplate((k_unit, KindCode(k_line.Source.Tip), k_line.Source.IdAccess)) =
                    New AvcSalTemplateRef() With {.ArticleAccessId = k_item.Row.Ids, .EsteCM = k_line.EsteCM}
            Next
        Next
    End Sub

    ' Slice ME01-36: the partners that the templates name and the target lacks (created at the write, NOT suppliers)
    Private _ensure As AvcPartnerEnsure
    ' "IdUnitate|CodPartener" of the partners the step «Parteneri» of this run will add (verification only).
    Private _planned As HashSet(Of String)

    Private Shared Function WrittenOwner(k_owner As Object) As Boolean
        Return DirectCast(k_owner, Resolved).Problems.Count = 0
    End Function

    ' Puts the target values on every article, or the reasons it cannot be written. Server I/O: logs and rethrows.
    Private Function Resolve(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As List(Of Resolved)
        Try
            Dim k_result As New List(Of Resolved)()
            If _ensure Is Nothing Then _ensure = New AvcPartnerEnsure(AvcOperatiiReader.ReadAllPartners(k_context), k_context)
            _planned = If(k_transaction Is Nothing, k_context.PlannedPartners, Nothing)
            Dim k_map = AvcSubunitStore.UnitMap(k_cn, k_transaction)
            Dim k_accounts As New HashSet(Of Integer)()
            Using k_cmd As New MySqlCommand($"SELECT `Simbol` FROM {AvcSql.Quote(k_context.CommonDatabase)}.`DefaCont`", k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        k_accounts.Add(k_reader.GetInt32(0))
                    End While
                End Using
            End Using
            Dim k_partners As New Dictionary(Of String, Long?)(StringComparer.OrdinalIgnoreCase)
            PrimeLookups(k_cn, k_transaction, k_partners)   ' slice AV04-01: one query for all, not one per line
            Using k_partnerCmd As New MySqlCommand("SELECT `IdPartener` FROM `Parteneri` WHERE `IdUnitate` = @unit AND `CodPartener` = @cod", k_cn, k_transaction)
                k_partnerCmd.Parameters.Add("@unit", MySqlDbType.Int32)
                k_partnerCmd.Parameters.Add("@cod", MySqlDbType.VarChar)
                For Each k_row In _set.Rows
                    Dim k_item As New Resolved(k_row)
                    k_result.Add(k_item)
                    ResolveArticle(k_row, k_item, k_map, k_context, k_accounts, k_partners, k_partnerCmd)
                Next
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSablonSalariiStep.Resolve", ex)
            Throw
        End Try
    End Function

    Private Sub ResolveArticle(k_row As AvcSalArticolRow, k_item As Resolved, k_map As Dictionary(Of Integer, AvcSubunitRef), k_context As AvcContext,
                               k_accounts As HashSet(Of Integer), k_partners As Dictionary(Of String, Long?), k_partnerCmd As MySqlCommand)
        Dim k_sub As AvcSubunitRef = Nothing
        Dim k_planned As AvcSubunit = Nothing
        Dim k_capitol As String = String.Empty
        If k_map.TryGetValue(k_row.IdUnitate, k_sub) Then
            k_item.IdSubunitate = k_sub.IdSubunitate
            k_capitol = k_sub.Capitol
        ElseIf k_context.PlannedSubunits.TryGetValue(k_row.IdUnitate, k_planned) Then
            k_capitol = k_planned.Capitol
            ' Planned by this run: its id is not known yet; the write finds it (the verification only checks the rest).
        End If
        If k_row.Cap.Length > 0 AndAlso k_capitol.Length > 0 AndAlso Not String.Equals(k_row.Cap.Trim(), k_capitol, StringComparison.Ordinal) Then
            k_item.Problems.Add($"capitolul «{k_row.Cap}» nu este al subunității unității ({k_capitol})")
        End If
        Dim k_clsf As String = k_row.Clsf.Trim()
        If SixDigits.IsMatch(k_clsf) Then k_clsf = $"{k_clsf.Substring(0, 2)}.{k_clsf.Substring(2, 2)}.{k_clsf.Substring(4, 2)}"
        If Not ClsfRegex.IsMatch(k_clsf) Then k_item.Problems.Add($"clasificația «{k_row.Clsf}» nu este de felul 10.01.01")
        k_item.Clasificatie = k_clsf
        If String.IsNullOrWhiteSpace(k_row.Explicatie) OrElse k_row.Explicatie.Length > 255 Then k_item.Problems.Add("explicația lipsește sau este prea lungă")
        k_item.ContDebit = BaseAccount(k_row.ContD, k_accounts, "angajamentului (debit)", k_item)
        k_item.ContCredit = BaseAccount(k_row.ContC, k_accounts, "angajamentului (credit)", k_item)
        ResolvePartner(k_row.IdUnitate, k_row.PartD, "angajamentului (debit)", k_row.SourceRow, k_partners, k_partnerCmd, k_item, k_item.IdPartDebit)
        ResolvePartner(k_row.IdUnitate, k_row.PartC, "angajamentului (credit)", k_row.SourceRow, k_partners, k_partnerCmd, k_item, k_item.IdPartCredit)
        Dim k_brought As List(Of AvcSalLinieRow) = k_row.Linii
        If AvcSal100306.IsSpecial(k_clsf) Then
            k_brought = k_row.Linii.Where(Function(k_l) AvcSal100306.IsNormalLine(k_row, k_l)).ToList()
            Dim k_out As List(Of AvcSalLinieRow) = k_row.Linii.Where(Function(k_l) Not AvcSal100306.IsNormalLine(k_row, k_l)).ToList()
            k_item.NotBrought.AddRange(k_out.Select(Function(k_l) $"«{k_l.Explicatie}» ({KindCode(k_l.Tip)})"))
            k_item.NotBroughtSources.AddRange(k_out.Select(Function(k_l) k_l.SourceRow))
        End If
        For Each k_line In k_brought
            Dim k_resolved As New ResolvedLine() With {.Source = k_line, .EsteCM = k_line.CM}
            Dim k_where As String = $"linia «{k_line.Explicatie}» ({k_line.Tip.ToLowerInvariant()})"
            If String.IsNullOrWhiteSpace(k_line.Explicatie) OrElse k_line.Explicatie.Length > 255 Then k_item.Problems.Add($"{k_where}: explicația lipsește sau este prea lungă")
            k_resolved.ContDebit = BaseAccount(k_line.ContD, k_accounts, "liniei " & k_where & " (debit)", k_item)
            k_resolved.ContCredit = BaseAccount(k_line.ContC, k_accounts, "liniei " & k_where & " (credit)", k_item)
            ResolvePartner(k_row.IdUnitate, k_line.PartD, "liniei " & k_where & " (debit)", k_line.SourceRow, k_partners, k_partnerCmd, k_item, k_resolved.IdPartDebit)
            ResolvePartner(k_row.IdUnitate, k_line.PartC, "liniei " & k_where & " (credit)", k_line.SourceRow, k_partners, k_partnerCmd, k_item, k_resolved.IdPartCredit)
            If k_line.Tip = "RETINERE" AndAlso Not AvcSal100306.SameSide(k_line.ContD, k_line.PartD, k_row.ContC, k_row.PartC) Then
                k_item.Problems.Add($"{k_where}: debitul din Access («{k_line.ContD}» partener «{k_line.PartD}») nu este creditul articolului («{k_row.ContC}» partener «{k_row.PartC}»)")
            End If
            If k_line.Tip = "VIRAMENT" AndAlso k_line.IdParinteAccess > 0 AndAlso
               Not k_brought.Any(Function(k_l) k_l.Tip = "RETINERE" AndAlso k_l.IdAccess = k_line.IdParinteAccess) Then
                If _set.AllRetentions.Contains((k_row.IdUnitate, k_line.IdParinteAccess)) Then
                    k_item.Problems.Add($"{k_where}: plătește o reținere care nu se aduce (ascunsă sau în alt articol)")
                Else
                    ' Slice ME01-46: its retention is gone from Access (deleted there); the line is brought with no retention, to be linked in K-BOT if needed.
                    k_item.Orphans.Add($"«{k_line.Explicatie}» (PC {k_line.IdAccess.ToString(CultureInfo.InvariantCulture)}, reținerea {k_line.IdParinteAccess.ToString(CultureInfo.InvariantCulture)} nu există)")
                    k_item.OrphanSources.Add(k_line.SourceRow)
                End If
            End If
            k_item.Linii.Add(k_resolved)
        Next
        If Not k_item.Linii.Any(Function(k_l) k_l.Source.Tip = "VIRAMENT") Then k_item.Problems.Add("nu are niciun virament (un articol cere cel puțin unul)")
        For Each k_tip In {"RETINERE", "VIRAMENT"}
            Dim k_marked As List(Of ResolvedLine) = k_item.Linii.Where(Function(k_l) k_l.Source.Tip = k_tip AndAlso k_l.EsteCM).ToList()
            If k_marked.Count > 1 Then
                k_item.Problems.Add($"liniile {String.Join(", ", k_marked.Select(Function(k_l) $"«{k_l.Source.Explicatie}»"))} ({KindCode(k_tip)}) sunt toate bifate «CM»; se poate cel mult una")
            End If
        Next
    End Sub

    ' The short name of a kind of line, as the Access tables and the salary operations write it.
    Private Shared Function KindCode(k_tip As String) As String
        Select Case k_tip
            Case "RETINERE" : Return "VA"
            Case "VIRAMENT" : Return "PC"
            Case Else : Return "PN"
        End Select
    End Function

    ' The base account: the first seven digits of the Access symbol, which must be in DefaCont.
    Private Shared Function BaseAccount(k_symbol As String, k_accounts As HashSet(Of Integer), k_side As String, k_item As Resolved) As Integer
        Dim k_text As String = k_symbol.Trim()
        Dim k_number As Integer
        If k_text.Length < 7 OrElse Not Integer.TryParse(k_text.Substring(0, 7), NumberStyles.None, CultureInfo.InvariantCulture, k_number) Then
            k_item.Problems.Add($"contul {k_side} «{k_symbol}» nu începe cu un cont de șapte cifre")
            Return 0
        End If
        If Not k_accounts.Contains(k_number) Then
            k_item.Problems.Add($"contul {k_number.ToString(CultureInfo.InvariantCulture)} {k_side} nu este în nomenclatorul de conturi")
            Return 0
        End If
        Return k_number
    End Function

    ' A code = a fixed partner (it must exist), empty = none; «XXX» is noted and stops the migration.
    Private Sub ResolvePartner(k_idUnitate As Integer, k_mark As String, k_side As String, k_source As AvcSourceRow, k_partners As Dictionary(Of String, Long?),
                                      k_cmd As MySqlCommand, k_item As Resolved, ByRef k_id As Long?)
        Dim k_text As String = k_mark.Trim()
        k_id = Nothing
        If k_text.Length = 0 Then Return
        If String.Equals(k_text, "XXX", StringComparison.OrdinalIgnoreCase) Then
            k_item.OperationMarks.Add(k_side)
            k_item.OperationMarkSources.Add(k_source)
            Return
        End If
        Dim k_key As String = $"{k_idUnitate.ToString(CultureInfo.InvariantCulture)}|{k_text}"
        If Not k_partners.TryGetValue(k_key, k_id) Then
            k_cmd.Parameters("@unit").Value = k_idUnitate
            k_cmd.Parameters("@cod").Value = k_text
            Dim k_found As Object = k_cmd.ExecuteScalar()
            k_id = If(k_found Is Nothing OrElse k_found Is DBNull.Value, CType(Nothing, Long?), Convert.ToInt64(k_found, CultureInfo.InvariantCulture))
            k_partners(k_key) = k_id
        End If
        If k_id.HasValue Then Return
        If _planned IsNot Nothing AndAlso _planned.Contains(k_key) Then Return   ' the step «Parteneri» of this run adds it before the write
        ' Missing from Parteneri: created at the write (not a supplier); until then it only counts as known.
        If Not _ensure.Ensure(k_idUnitate, k_text, k_side, k_item, k_source, k_id) Then
            k_item.Problems.Add($"partenerul «{k_text}» {k_side} nu este în «Parteneri» (bifați pasul «Parteneri»)")
        End If
    End Sub

    ' VA lines first (a PC line may point at one), then PC, then PN; inside a kind, the order of Access.
    Private Shared Function InWriteOrder(k_item As Resolved) As IEnumerable(Of ResolvedLine)
        Return k_item.Linii.OrderBy(Function(k_l) If(k_l.Source.Tip = "RETINERE", 0, If(k_l.Source.Tip = "VIRAMENT", 1, 2)))
    End Function

    ' The columns of an article as written (the write adds the Access keys).
    Private Shared Function HeaderValues(k_item As Resolved) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase) From {
            {"IdSubunitate", k_item.IdSubunitate.Value}, {"Clasificatie", k_item.Clasificatie}, {"Explicatie", k_item.Row.Explicatie},
            {"ContDebit", k_item.ContDebit}, {"ContCredit", k_item.ContCredit},
            {"IdPartDebit", If(k_item.IdPartDebit.HasValue, CObj(k_item.IdPartDebit.Value), DBNull.Value)},
            {"IdPartCredit", If(k_item.IdPartCredit.HasValue, CObj(k_item.IdPartCredit.Value), DBNull.Value)}}
    End Function

    ' The columns of a line as written (the write adds the Access key).
    Private Shared Function LineValues(k_line As ResolvedLine, k_idArticol As Long, k_parent As Long?, k_position As Integer) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase) From {
            {"IDS", k_idArticol}, {"Tip", k_line.Source.Tip}, {"IDLVA", If(k_parent.HasValue, CObj(k_parent.Value), DBNull.Value)},
            {"Ordine", k_position}, {"Explicatie", k_line.Source.Explicatie},
            {"ContDebit", k_line.ContDebit}, {"ContCredit", k_line.ContCredit},
            {"IdPartDebit", If(k_line.IdPartDebit.HasValue, CObj(k_line.IdPartDebit.Value), DBNull.Value)},
            {"IdPartCredit", If(k_line.IdPartCredit.HasValue, CObj(k_line.IdPartCredit.Value), DBNull.Value)},
            {"EsteCM", If(k_line.EsteCM, 1, 0)}}
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("«DefaSalarii» nu a fost citit din Access.")
            If _set.SpecialPayroll.Count > 0 Then Throw New InvalidOperationException(AvcSal100306.PayrollBlock)
            If _set.Rows.Count = 0 Then
                k_progress.Report("«TZ_SablonSalarii»: «DefaSalarii» nu are articole, nimic de scris.")
                Return New List(Of AvcWritten) From {New AvcWritten("TZ_SablonSalarii", 0), New AvcWritten("TZ_SablonSalariiLinie", 0)}
            End If
            k_context.SalaryTemplate.Clear()   ' slice AV03-10: the pay-roll step reads what is written here from the target
            ' The subunits step wrote its subunits inside this transaction: they are found now.
            _ensure = Nothing
            Resolve(k_context, k_cn, k_transaction)   ' first pass: collects the missing partners (nothing is written)
            _ensure.CreateNeeded(k_cn, k_transaction, k_dump, AddressOf WrittenOwner, k_cancel)
            _ensure.ReportCreated(k_context, k_dump, k_progress)
            Dim k_resolved As List(Of Resolved) = Resolve(k_context, k_cn, k_transaction)
            If k_resolved.Any(Function(k_r) k_r.OperationMarks.Count > 0) Then
                Throw New InvalidOperationException($"{OperationMarkBlock}. Verificați din nou.")
            End If
            Dim k_noSub As Integer = k_resolved.Where(Function(k_r) k_r.Problems.Count = 0 AndAlso Not k_r.IdSubunitate.HasValue).Count()
            If k_noSub > 0 Then Throw New InvalidOperationException($"{k_noSub} articole nu au subunitate în țintă: bifați pasul «Subunități».")
            Dim k_toWrite As List(Of Resolved) = k_resolved.Where(Function(k_r) k_r.Problems.Count = 0).
                OrderBy(Function(k_r) k_r.IdSubunitate.Value).ThenBy(Function(k_r) k_r.Clasificatie, StringComparer.Ordinal).ToList()
            For Each k_item In k_resolved.Where(Function(k_r) k_r.Problems.Count > 0)
                k_progress.Report($"«TZ_SablonSalarii»: NU se scrie «{k_item.Row.Clsf}» {k_item.Row.Explicatie} (unitatea {k_context.UnitLabel(k_item.Row.IdUnitate)}): {String.Join("; ", k_item.Problems)}")
            Next
            For Each k_item In k_toWrite.Where(Function(k_r) k_r.NotBrought.Count > 0)
                k_progress.Report($"«TZ_SablonSalarii»: din «{k_item.Row.Clsf}» NU se aduc liniile {String.Join(", ", k_item.NotBrought)} (unitatea {k_context.UnitLabel(k_item.Row.IdUnitate)}).")
            Next
            k_dump.WriteComment("TZ_SablonSalarii", "Fostele «DefaSalarii» + VA / PC / PN: articol pe subunitatea unității, conturi de bază, viramentul păstrează legătura cu reținerea.")

            ' Written in groups; an article the target holds with the same Access keys stays as it is (slice AV04-01).
            Return _ensure.AppendWritten(WriteByAccessKeys(k_context, k_cn, k_transaction, k_dump, k_progress, k_cancel, k_toWrite))
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSablonSalariiStep.Write", ex)
            Throw
        End Try
    End Function

End Class
