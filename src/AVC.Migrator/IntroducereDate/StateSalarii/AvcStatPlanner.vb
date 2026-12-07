Imports System.Globalization
Imports System.Text.RegularExpressions

' Slice AV03-10: turns the Access pay rolls into what the target gets, checking every row. Nothing is filled in, rounded or dropped: a row that does
' not fit is named with the reason, and that stops the migration. Every value comes from the Access pay-roll row; only the «CM» mark and the position
' of a line come from the Access template row (Access reads «CM» from there too).

''' <summary>What the planner needs from the target and from the earlier steps.</summary>
Friend NotInheritable Class AvcStatTarget
    Public Property Lookups As AvcOperatiiLookups
    ''' <summary>The salary template rows a pay roll can link to: held by the target with their Access keys, or brought by the template step.</summary>
    Public Property Template As Dictionary(Of (IdUnitate As Integer, Fel As String, Id As Long), AvcSalTemplateRef)
    ''' <summary>Slice ME10-01: the article and the reason of every Access template row, from the template step of this verification; may be empty.</summary>
    Public Property Notes As Dictionary(Of (IdUnitate As Integer, Fel As String, Id As Long), AvcSalRowNote)
    ''' <summary>Access unit -> chapter of its subunit.</summary>
    Public Property Chapters As Dictionary(Of Integer, String)
    ''' <summary><c>AVACONT_COMUN.DefaClsfF</c>.</summary>
    Public Property ClsfF As HashSet(Of String)
    ''' <summary>The pay rolls the target already holds, by (Access unit, Access number).</summary>
    Public Property Existing As HashSet(Of (IdUnitate As Integer, Stat As Integer))
End Class

Friend NotInheritable Class AvcStatPlanner

    Private Shared ReadOnly MonthYear As New Regex("^([0-9]{1,2})/([0-9]{4})$", RegexOptions.CultureInvariant)
    Private Shared ReadOnly TwoPairs As New Regex("^([0-9]{2})\.([0-9]{2})$", RegexOptions.CultureInvariant)

    Private ReadOnly _set As AvcStatSet
    Private ReadOnly _target As AvcStatTarget
    Private ReadOnly _unitName As Func(Of Integer, String)
    Private ReadOnly _plan As New AvcStatPlan()
    ''' <summary>Every header number of Access; Nothing = refused or already in the target.</summary>
    Private ReadOnly _stats As New Dictionary(Of (IdUnitate As Integer, Stat As Integer), AvcStatPlanStat)()
    ''' <summary>(unit, stat, article) -> the ANG row; Nothing = refused.</summary>
    Private ReadOnly _ang As New Dictionary(Of (IdUnitate As Integer, Stat As Integer, Article As Long), AvcStatPlanRow)()
    ''' <summary>(unit, stat, kind, template key) -> the line; Nothing = refused.</summary>
    Private ReadOnly _lines As New Dictionary(Of (IdUnitate As Integer, Stat As Integer, Fel As String, Idx As Long), AvcStatPlanRow)()

    ''' <summary>The VA rows a PC line already pays: a VA line is paid by at most one PC line (slice AV03-11).</summary>
    Private ReadOnly _paidVa As New HashSet(Of AvcStatPlanRow)()

    Private Sub New(k_set As AvcStatSet, k_target As AvcStatTarget, k_unitName As Func(Of Integer, String))
        _set = k_set
        _target = k_target
        _unitName = k_unitName
    End Sub

    ''' <summary>The plan of the pay rolls. The same input gives the same plan; nothing is written.</summary>
    Public Shared Function Build(k_set As AvcStatSet, k_target As AvcStatTarget, k_unitName As Func(Of Integer, String)) As AvcStatPlan
        Dim k_planner As New AvcStatPlanner(k_set, k_target, k_unitName)
        k_planner.PlanHeaders()
        For Each k_row In k_set.Rows.Where(Function(k_r) k_r.Fel = "ANG")
            k_planner.PlanAng(k_row)
        Next
        ' VA before PC: a PC line points at the VA line it pays.
        For Each k_fel In {"VA", "PC", "PN"}
            For Each k_row In k_set.Rows.Where(Function(k_r) k_r.Fel = k_fel)
                k_planner.PlanLine(k_row)
            Next
        Next
        k_planner.PlanEdusal()
        Return k_planner._plan
    End Function

    Private Function StatText(k_idUnitate As Integer, k_stat As Integer) As String
        Return $"statul {k_stat.ToString(CultureInfo.InvariantCulture)} (unitatea {_unitName(k_idUnitate)})"
    End Function

    ' Slice ME10-01: a row is named with the Access numbers of its template row and article, so the findings file is enough to find it.
    Private Function RowText(k_row As AvcStatRow) As String
        Dim k_text As String = $"{StatText(k_row.IdUnitate, k_row.IdSalarii)}, {k_row.Fel} «{k_row.Explicatie}»"
        Dim k_line As String = If(k_row.Fel = "ANG", String.Empty, $"rând de șablon {KeyColumn(k_row.Fel)} {Number(k_row.Idx)}; ")
        Dim k_article As String = $"articol Access IDS {Number(k_row.IdArticol)}"
        Dim k_note As AvcSalRowNote = NoteOf(k_row.IdUnitate, "ANG", k_row.IdArticol)
        If k_note IsNot Nothing AndAlso k_note.Article.Length > 0 Then k_article &= " " & k_note.Article
        Return $"{k_text} [{k_line}{k_article}]"
    End Function

    Private Shared Function Number(k_value As Long) As String
        Return k_value.ToString(CultureInfo.InvariantCulture)
    End Function

    ' The Access column that numbers a template row of a kind, and its table.
    Private Shared Function KeyColumn(k_fel As String) As String
        Select Case k_fel
            Case "ANG" : Return "IDS"
            Case "VA" : Return "IDVA"
            Case "PC" : Return "IDPC"
            Case Else : Return "IDPN"
        End Select
    End Function

    Private Shared Function TemplateTable(k_fel As String) As String
        Return If(k_fel = "ANG", "DefaSalarii", "DefaSalarii" & k_fel)
    End Function

    Private Function NoteOf(k_idUnitate As Integer, k_fel As String, k_id As Long) As AvcSalRowNote
        Dim k_note As AvcSalRowNote = Nothing
        If _target.Notes IsNot Nothing Then _target.Notes.TryGetValue((k_idUnitate, k_fel, k_id), k_note)
        Return k_note
    End Function

    ' Why the template row (unit, kind, number) is neither in the target nor brought by this run.
    Private Function WhyNoTemplate(k_idUnitate As Integer, k_fel As String, k_id As Long) As String
        Dim k_name As String = $"{KeyColumn(k_fel)} {Number(k_id)}"
        Dim k_note As AvcSalRowNote = NoteOf(k_idUnitate, k_fel, k_id)
        If k_note IsNot Nothing Then
            If k_note.Why.Length > 0 Then Return $"{k_name}: {k_note.Why}"
            Return $"{k_name}: articolul lui este deja în bază fără acest rând, iar un articol existent rămâne neschimbat"
        End If
        If _target.Notes Is Nothing OrElse Not _target.Notes.Keys.Any(Function(k_key) k_key.IdUnitate = k_idUnitate) Then
            Return $"{k_name}: motivul nu se știe (pasul «Șabloane de salarii» nu a rulat în această verificare sau citirea salvată este veche; recitiți din Access)"
        End If
        Return $"{k_name} nu există în «{TemplateTable(k_fel)}» din fișierul Access al unității"
    End Function

    ' Why the VA line a PC pays is not there to be paid.
    Private Function WhyNoVa(k_row As AvcStatRow, k_va As AvcStatPlanRow) As String
        Dim k_name As String = $"VA IDVA {Number(k_row.IdVaa)}"
        If k_va IsNot Nothing Then Return $"{k_name} este în stat sub alt articol (IDS {Number(k_va.Row.IdArticol)})"
        If _lines.ContainsKey((k_row.IdUnitate, k_row.IdSalarii, "VA", k_row.IdVaa)) Then
            Return $"{k_name} este în stat, dar este el însuși refuzat (vedeți motivele lui)"
        End If
        Return $"{k_name} nu este în acest stat"
    End Function

    ' ── headers ─────────────────────────────────────────────────────────────────

    Private Sub PlanHeaders()
        For Each k_group In _set.Headers.GroupBy(Function(k_h) (k_h.IdUnitate, k_h.IdSalarii)).OrderBy(Function(k_g) k_g.Key.IdUnitate).ThenBy(Function(k_g) k_g.Key.IdSalarii)
            Dim k_key = (k_group.Key.IdUnitate, k_group.Key.IdSalarii)
            Dim k_header As AvcStatHeaderRow = k_group.First()
            Dim k_what As String = $"{StatText(k_header.IdUnitate, k_header.IdSalarii)}, luna «{k_header.LunaAn}»"
            _stats(k_key) = Nothing
            If k_header.IdSalarii <= 0 Then
                _plan.Refuse("Stat fără număr în Access (IdSalarii)", k_what, k_group.Select(Function(k_h) k_h.SourceRow).ToArray())
                Continue For
            End If
            If k_group.Count() > 1 Then
                _plan.Refuse("Același număr de stat apare de mai multe ori în SalariiH", k_what, k_group.Select(Function(k_h) k_h.SourceRow).ToArray())
                Continue For
            End If
            If _target.Existing.Contains(k_key) Then
                _plan.Existing.Add(k_header)
                Continue For
            End If
            _stats(k_key) = CheckHeader(k_header, k_what)
            If _stats(k_key) IsNot Nothing Then _plan.Stats.Add(_stats(k_key))
        Next
    End Sub

    Private Function CheckHeader(k_header As AvcStatHeaderRow, k_what As String) As AvcStatPlanStat
        Dim k_result As New AvcStatPlanStat() With {.Header = k_header}
        Dim k_ok As Boolean = True
        Dim k_sub As (IdSubunitate As Integer?, SursaSector As String) = (CType(Nothing, Integer?), String.Empty)
        If Not _target.Lookups.Subunits.TryGetValue(k_header.IdUnitate, k_sub) Then
            _plan.UnitsWithoutSubunit.Add(k_header.IdUnitate)
            k_ok = False
        End If
        k_result.IdSubunitate = k_sub.IdSubunitate
        ' The month is taken as Access holds it: fictitious months are used too, so no range is checked (slice AV03-11). Month and year
        ' are two numbers in the target, so the text must be two numbers.
        Dim k_month = MonthYear.Match(k_header.LunaAn)
        If k_month.Success Then
            k_result.Luna = Integer.Parse(k_month.Groups(1).Value, CultureInfo.InvariantCulture)
            k_result.An = Integer.Parse(k_month.Groups(2).Value, CultureInfo.InvariantCulture)
        Else
            _plan.Refuse("Luna statului nu este de forma LL/AAAA", k_what, k_header.SourceRow)
            k_ok = False
        End If
        ' The form of K-BOT = chapter + subchapter of the functional classification: «65.01» + «04.02» -> 650402.
        Dim k_chapter = TwoPairs.Match(k_header.Cap)
        Dim k_form = TwoPairs.Match(k_header.Forma)
        If k_chapter.Success AndAlso k_form.Success Then k_result.ClsfF = k_chapter.Groups(1).Value & k_form.Groups(1).Value & k_form.Groups(2).Value
        If k_result.ClsfF.Length = 0 OrElse Not _target.ClsfF.Contains(k_result.ClsfF) Then
            _plan.Refuse("Capitolul și forma statului nu dau o clasificație funcțională din nomenclator", $"{k_what}: capitol «{k_header.Cap}», forma «{k_header.Forma}»", k_header.SourceRow)
            k_ok = False
        End If
        Dim k_subChapter As String = Nothing
        If _target.Chapters.TryGetValue(k_header.IdUnitate, k_subChapter) AndAlso Not String.Equals(k_header.Cap, k_subChapter, StringComparison.Ordinal) Then
            _plan.Refuse("Capitolul statului nu este al subunității unității", $"{k_what}: capitol «{k_header.Cap}», al subunității «{k_subChapter}»", k_header.SourceRow)
            k_ok = False
        End If
        If k_header.Explicatie.Length = 0 OrElse k_header.Explicatie.Length > 100 Then
            _plan.Refuse("Explicația statului lipsește sau are peste 100 de caractere", k_what, k_header.SourceRow)
            k_ok = False
        End If
        If Not k_header.Zec2.HasValue Then
            _plan.Refuse("Statul nu spune câte zecimale are (Zec2 gol)", k_what, k_header.SourceRow)
            k_ok = False
        End If
        Return If(k_ok, k_result, Nothing)
    End Function

    ' False when the row is not looked at: its pay roll is already in the target, or Access has no header for it (refused here).
    Private Function Belongs(k_idUnitate As Integer, k_stat As Integer, k_what As String, k_source As AvcSourceRow) As Boolean
        If _target.Existing.Contains((k_idUnitate, k_stat)) Then Return False
        If _stats.ContainsKey((k_idUnitate, k_stat)) Then Return True
        _plan.Refuse("Rând fără antet de stat în Access (SalariiH)", k_what, k_source)
        Return False
    End Function

    ' ── ANG rows and lines ──────────────────────────────────────────────────────

    Private Sub PlanAng(k_row As AvcStatRow)
        Dim k_what As String = RowText(k_row)
        If Not Belongs(k_row.IdUnitate, k_row.IdSalarii, k_what, k_row.SourceRow) Then Return
        Dim k_key = (k_row.IdUnitate, k_row.IdSalarii, k_row.IdArticol)
        If _ang.ContainsKey(k_key) Then
            _plan.Refuse("Același rând apare de două ori în același stat", k_what, k_row.SourceRow)
            Return
        End If
        _ang(k_key) = Nothing
        Dim k_result As New AvcStatPlanRow() With {.Row = k_row}
        Dim k_pending As New AvcPartnerPending()
        Dim k_ok As Boolean = CheckTemplate(k_result, k_what)
        Dim k_idClsf As Integer
        If k_row.IdClsfAccess > 0 AndAlso _target.Lookups.TryClassification(k_row.IdUnitate, k_row.IdClsfAccess, k_idClsf) Then
            k_result.IdClsf = k_idClsf
        Else
            _plan.Refuse("Clasificația rândului ANG lipsește sau nu este în Clasificatii (pasul «Unități și clasificații»)", k_what, k_row.SourceRow)
            k_ok = False
        End If
        k_ok = CheckSides(k_result, k_what, k_pending) AndAlso k_ok
        If k_row.BadValue Then
            _plan.Refuse("Sumă care nu este un număr cu cel mult două zecimale", k_what, k_row.SourceRow)
            k_ok = False
        End If
        Dim k_stat As AvcStatPlanStat = _stats((k_row.IdUnitate, k_row.IdSalarii))
        If k_stat IsNot Nothing AndAlso (k_row.LunaAn <> k_stat.Header.LunaAn OrElse k_row.Forma <> k_stat.Header.Forma) Then
            _plan.OtherMonth.Add(($"{k_what}: pe rând «{k_row.LunaAn}» / «{k_row.Forma}», în antet «{k_stat.Header.LunaAn}» / «{k_stat.Header.Forma}»", k_row.SourceRow))
        End If
        If Not k_ok Then Return
        _ang(k_key) = k_result
        If k_stat Is Nothing Then Return
        k_stat.Ang.Add(k_result)
        If Not k_row.Valoare.HasValue Then _plan.EmptyAmounts.Add((k_what, k_row.SourceRow))
        _plan.Partners.Commit(k_pending, k_row.IdUnitate, k_row.IdSalarii, k_row.SourceRow)
    End Sub

    Private Sub PlanLine(k_row As AvcStatRow)
        Dim k_what As String = RowText(k_row)
        If Not Belongs(k_row.IdUnitate, k_row.IdSalarii, k_what, k_row.SourceRow) Then Return
        Dim k_key = (k_row.IdUnitate, k_row.IdSalarii, k_row.Fel, k_row.Idx)
        If _lines.ContainsKey(k_key) Then
            _plan.Refuse("Același rând apare de două ori în același stat", k_what, k_row.SourceRow)
            Return
        End If
        _lines(k_key) = Nothing
        Dim k_parent As AvcStatPlanRow = Nothing
        If Not _ang.TryGetValue((k_row.IdUnitate, k_row.IdSalarii, k_row.IdArticol), k_parent) Then
            _plan.Refuse("Linie fără rândul ANG al articolului în același stat", k_what, k_row.SourceRow)
            Return
        End If
        Dim k_result As New AvcStatPlanRow() With {.Row = k_row}
        Dim k_pending As New AvcPartnerPending()
        Dim k_ok As Boolean = CheckTemplate(k_result, k_what)
        If k_parent Is Nothing Then
            _plan.Refuse("Linie sub un rând ANG care nu se poate migra", k_what, k_row.SourceRow)
            k_ok = False
        ElseIf k_row.Fel <> "VA" AndAlso k_row.IdClsfAccess <> k_parent.Row.IdClsfAccess Then
            _plan.Refuse("Clasificația liniei PC / PN diferă de a rândului ANG (linia nu are clasificație proprie în K-BOT)", k_what, k_row.SourceRow, k_parent.Row.SourceRow)
            k_ok = False
        End If
        k_ok = CheckSides(k_result, k_what, k_pending) AndAlso k_ok
        If k_row.BadValue OrElse Not k_row.Valoare.HasValue Then
            _plan.Refuse("Linie VA / PC / PN fără sumă sau cu o sumă care nu are cel mult două zecimale", k_what, k_row.SourceRow)
            k_ok = False
        End If
        If k_row.Fel = "PC" AndAlso k_row.IdVaa > 0 Then
            Dim k_va As AvcStatPlanRow = Nothing
            If Not _lines.TryGetValue((k_row.IdUnitate, k_row.IdSalarii, "VA", k_row.IdVaa), k_va) OrElse k_va Is Nothing OrElse k_va.Row.IdArticol <> k_row.IdArticol Then
                _plan.Refuse("Linia PC plătește un VA care nu se aduce în același stat, sub același articol", $"{k_what} – {WhyNoVa(k_row, k_va)}", k_row.SourceRow)
                k_ok = False
            ElseIf Not _paidVa.Add(k_va) Then
                _plan.Refuse("Două linii PC plătesc aceeași linie VA în același stat (un VA are cel mult un PC)", k_what, k_row.SourceRow, k_va.Row.SourceRow)
                k_ok = False
            End If
            k_result.PaysVa = k_va
        End If
        If Not k_ok Then Return
        _lines(k_key) = k_result
        k_parent.Lines.Add(k_result)
        If _stats((k_row.IdUnitate, k_row.IdSalarii)) IsNot Nothing Then _plan.Partners.Commit(k_pending, k_row.IdUnitate, k_row.IdSalarii, k_row.SourceRow)
    End Sub

    Private Function CheckTemplate(k_result As AvcStatPlanRow, k_what As String) As Boolean
        Dim k_row As AvcStatRow = k_result.Row
        Dim k_ref As AvcSalTemplateRef = Nothing
        If Not _target.Template.TryGetValue((k_row.IdUnitate, k_row.Fel, k_row.Idx), k_ref) Then
            _plan.Refuse("Rândul de șablon al rândului de stat nu este în bază cu numărul din Access și nu îl aduce nici «Șabloane de salarii» în această rulare",
                         $"{k_what} – {WhyNoTemplate(k_row.IdUnitate, k_row.Fel, k_row.Idx)}", k_row.SourceRow)
            Return False
        End If
        If k_ref.ArticleAccessId <> k_row.IdArticol Then
            _plan.Refuse("Rândul de șablon al liniei este al altui articol decât cel din stat",
                         $"{k_what} – șablonul ține rândul la articolul Access IDS {Number(k_ref.ArticleAccessId)}", k_row.SourceRow)
            Return False
        End If
        k_result.Template = k_ref
        Return True
    End Function

    ' Text, the two accounts and the two partners.
    Private Function CheckSides(k_result As AvcStatPlanRow, k_what As String, k_pending As AvcPartnerPending) As Boolean
        Dim k_row As AvcStatRow = k_result.Row
        Dim k_ok As Boolean = True
        If k_row.Explicatie.Length = 0 OrElse k_row.Explicatie.Length > 255 Then
            _plan.Refuse("Explicația rândului lipsește sau are peste 255 de caractere", k_what, k_row.SourceRow)
            k_ok = False
        End If
        k_result.IdContDebit = Account(k_row, k_row.ContD, "debit", k_what, k_ok)
        k_result.IdContCredit = Account(k_row, k_row.ContC, "credit", k_what, k_ok)
        k_result.PartDebit = Partner(k_row, k_row.PartD, k_what, k_pending, k_ok)
        k_result.PartCredit = Partner(k_row, k_row.PartC, k_what, k_pending, k_ok)
        Return k_ok
    End Function

    Private Function Account(k_row As AvcStatRow, k_symbol As String, k_side As String, k_what As String, ByRef k_ok As Boolean) As Integer?
        Dim k_idCont As Integer?
        If k_symbol.Length > 0 AndAlso _target.Lookups.TryAccount(k_row.IdUnitate, k_symbol, k_idCont) Then Return k_idCont
        _plan.Refuse($"Contul de {k_side} «{k_symbol}» nu este în «TZ_PlanCont» (pasul «Plan de conturi»)", k_what, k_row.SourceRow)
        k_ok = False
        Return Nothing
    End Function

    Private Function Partner(k_row As AvcStatRow, k_code As String, k_what As String, k_pending As AvcPartnerPending, ByRef k_ok As Boolean) As AvcPartnerAnswer
        Dim k_answer As AvcPartnerAnswer = AvcPartnerChanges.Find(_target.Lookups, k_row.IdUnitate, k_code, k_row.SourceRow, k_pending)
        If k_answer.Refusal.Length > 0 Then
            _plan.Refuse(k_answer.Refusal, $"{k_what} – {k_answer.Who}", k_row.SourceRow, k_answer.AccessSource)
            k_ok = False
        End If
        Return k_answer
    End Function

    ' ── Edusal ──────────────────────────────────────────────────────────────────

    Private Sub PlanEdusal()
        Dim k_seen As New HashSet(Of (IdUnitate As Integer, Id As Long))()
        For Each k_row In _set.Edusal.OrderBy(Function(k_e) k_e.IdUnitate).ThenBy(Function(k_e) k_e.IdEdusal)
            Dim k_what As String = $"{StatText(k_row.IdUnitate, k_row.IdSalarii)}, plata EDUSAL {k_row.IdEdusal.ToString(CultureInfo.InvariantCulture)} «{k_row.DenB}», suma {k_row.Suma}"
            If Not Belongs(k_row.IdUnitate, k_row.IdSalarii, k_what, k_row.SourceRow) Then Continue For
            Dim k_ok As Boolean = True
            If k_row.IdEdusal <= 0 OrElse Not k_seen.Add((k_row.IdUnitate, k_row.IdEdusal)) Then
                _plan.Refuse("Plată EDUSAL fără număr propriu (IDSALEDU) sau cu numărul repetat", k_what, k_row.SourceRow)
                k_ok = False
            End If
            If k_row.NrDoc.Length = 0 OrElse k_row.NrDoc.Length > 20 OrElse k_row.ContP.Length = 0 OrElse k_row.ContP.Length > 34 OrElse
               k_row.ContB.Length = 0 OrElse k_row.ContB.Length > 34 Then
                _plan.Refuse("Plată EDUSAL cu numărul OP sau un IBAN lipsă ori prea lung", k_what, k_row.SourceRow)
                k_ok = False
            End If
            If k_row.CuiB.Length > 20 OrElse k_row.DenB.Length > 255 OrElse k_row.Explicatie.Length > 255 Then
                _plan.Refuse("Plată EDUSAL cu CUI, denumire sau explicație prea lungă", k_what, k_row.SourceRow)
                k_ok = False
            End If
            If k_row.BadValue OrElse Not k_row.Suma.HasValue Then
                _plan.Refuse("Plată EDUSAL fără sumă sau cu o sumă care nu are cel mult două zecimale", k_what, k_row.SourceRow)
                k_ok = False
            End If
            Dim k_result As New AvcStatPlanEdusal() With {.Row = k_row}
            Dim k_idClsf As Integer
            If k_row.IdClsfAccess > 0 AndAlso _target.Lookups.TryClassification(k_row.IdUnitate, k_row.IdClsfAccess, k_idClsf) Then
                k_result.IdClsf = k_idClsf
            Else
                _plan.Refuse("Clasificația plății EDUSAL lipsește sau nu este în Clasificatii (pasul «Unități și clasificații»)", k_what, k_row.SourceRow)
                k_ok = False
            End If
            Dim k_line As AvcStatPlanRow = Nothing
            Dim k_hasLine As Boolean = _lines.TryGetValue((k_row.IdUnitate, k_row.IdSalarii, "PC", k_row.IdPc), k_line)
            If k_hasLine Then
                If k_line Is Nothing Then
                    _plan.Refuse("Linia PC a plății EDUSAL nu se poate migra", k_what, k_row.SourceRow)
                    k_ok = False
                ElseIf k_line.Row.IdArticol <> k_row.IdArticol OrElse k_line.Row.IdVaa <> k_row.IdVa Then
                    _plan.Refuse("Plata EDUSAL arată alt articol sau alt VA decât linia PC pe care o plătește", k_what, k_row.SourceRow, k_line.Row.SourceRow)
                    k_ok = False
                End If
                k_result.Line = k_line
            End If
            Dim k_stat As AvcStatPlanStat = _stats((k_row.IdUnitate, k_row.IdSalarii))
            If Not k_ok OrElse k_stat Is Nothing Then Continue For
            k_stat.Edusal.Add(k_result)
            If Not k_hasLine Then _plan.WithoutPcLine.Add(($"{k_what} (în stat nu există linia PC cu IDPC {k_row.IdPc.ToString(CultureInfo.InvariantCulture)})", k_row.SourceRow))
        Next
    End Sub

End Class
