Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Text
Imports KBot.Common
Imports KBot.Domain

''' <summary>The one status of a line of «Sumar angajamente» (slice 0097-15): nothing wrong / only reservations, receptions or payments differ / the budget differs (heaviest).</summary>
Friend Enum SumarStatus
    Ok = 0
    Operatii = 1
    Buget = 2
End Enum

''' <summary>One line of the «Sumar angajamente» grid: FOREXE's line, K-BOT's matching line (if any), and what differs.</summary>
Friend NotInheritable Class SumarAngajamenteRow

    ''' <summary>What the Excel of FOREXE says (never Nothing).</summary>
    Public Property Fx As SumarAngajamentFx

    ''' <summary>K-BOT's line for the same angajament + indicator; Nothing when there is none.</summary>
    Public Property Kbot As SumarAngajamentKbotRow

    ''' <summary>False = the angajament itself is not in K-BOT.</summary>
    Public Property ExistaAngajament As Boolean

    ''' <summary>True = a line of an OLDER version: it is shown as FOREXE said it then, with no K-BOT side and no marks (K-BOT is compared only with the current version).</summary>
    Public Property Istoric As Boolean

    ''' <summary>Empty = the credit bugetar of FOREXE equals K-BOT's budget of the classification; otherwise the sentence for the tooltip.</summary>
    Public Property ProblemaBuget As String = String.Empty

    ''' <summary>Empty = reservations, receptions and payments equal; otherwise the sentence (one line per difference) for the tooltip.</summary>
    Public Property ProblemaOperatii As String = String.Empty

    ''' <summary>
    ''' Slice 0097-15: ONE status for the line (the single status column): the budget problem wins over the operations one, because
    ''' it is the heavier (a wrong budget); both are in the tooltip. See <see cref="Status"/>.
    ''' </summary>
    Public ReadOnly Property Status As SumarStatus
        Get
            If ProblemaBuget.Length > 0 Then Return SumarStatus.Buget
            If ProblemaOperatii.Length > 0 Then Return SumarStatus.Operatii
            Return SumarStatus.Ok
        End Get
    End Property

    ''' <summary>The tooltip of the status: every problem of the line, each under its heading (empty = none).</summary>
    Public ReadOnly Property TextStatus As String
        Get
            ' Each sentence already says what it is about (the budget; or the reservations / receptions / payments line by line).
            Dim k_parts As New List(Of String)()
            If ProblemaBuget.Length > 0 Then k_parts.Add(ProblemaBuget)
            If ProblemaOperatii.Length > 0 Then k_parts.Add(ProblemaOperatii)
            Return String.Join(vbLf & vbLf, k_parts)
        End Get
    End Property

    ''' <summary>The «Sincronizeaza» button is live: the angajament exists in K-BOT and something of its operations differs.</summary>
    Public ReadOnly Property PoateSincroniza As Boolean
        Get
            Return ExistaAngajament AndAlso ProblemaOperatii.Length > 0
        End Get
    End Property
End Class

''' <summary>
''' Slice 0097-14 -- puts FOREXE's export next to K-BOT's data and says, per line, what differs. Pure functions: no screen, no network.
''' The three differences of the operations compare FOREXE's TOTALS with the totals K-BOT keeps per angajament + indicator (the same
''' sums the «Sumar» view shows):
''' <list type="bullet">
''' <item>Rezervari: «Credit bugetar rezervat definitiv - An curent» against <c>SUM(R_Valoare)</c>.</item>
''' <item>Receptii: «ani precedenti» + «an curent» against <c>SUM(DIF)</c> of the receptions that were not deleted.</item>
''' <item>Plati: Trezor + Non-Trezor, «ani precedenti» + «an curent», against <c>SUM(Suma)</c>.</item>
''' </list>
''' The budget: «Prevedere bugetara - Credit bugetar - An curent» against the budget K-BOT holds for the classification today
''' (the latest version of the budget + its rectifications, as the classification window shows it).
''' </summary>
Friend NotInheritable Class SumarAngajamenteCompare

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Slice 0097-15: the source (SS = Sector + Sursa, as K-BOT's <c>Clasificatii.SS</c> / the source selector of the title bar write it: «02E») of a line of the export.
    ''' A sector of one digit is padded to two (the export may drop the leading zero). Upper case.
    ''' </summary>
    Friend Shared Function SursaOf(k_fx As SumarAngajamentFx) As String
        ArgumentNullException.ThrowIfNull(k_fx)
        Dim k_sector As String = k_fx.CodSector.Trim()
        If k_sector.Length = 1 AndAlso Char.IsDigit(k_sector(0)) Then k_sector = "0" & k_sector
        Return (k_sector & k_fx.CodSursa.Trim()).ToUpperInvariant()
    End Function

    ''' <summary>The grid lines for the whole export.</summary>
    Friend Shared Function Build(k_fx As IReadOnlyList(Of SumarAngajamentFx), k_kbot As SumarAngajamenteKbot) As List(Of SumarAngajamenteRow)
        Try
            ArgumentNullException.ThrowIfNull(k_fx)
            ArgumentNullException.ThrowIfNull(k_kbot)
            Dim k_byKey As Dictionary(Of String, SumarAngajamentKbotRow) = Index(k_kbot)
            Dim k_rows As New List(Of SumarAngajamenteRow)(k_fx.Count)
            For Each k_line As SumarAngajamentFx In k_fx
                k_rows.Add(Compare(k_line, k_kbot, k_byKey))
            Next
            Return k_rows
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteCompare.Build", ex)
            Throw
        End Try
    End Function

    ''' <summary>The lines of an older version: FOREXE's side only, nothing compared (today's K-BOT says nothing about that day).</summary>
    Friend Shared Function BuildHistorical(k_fx As IReadOnlyList(Of SumarAngajamentFx)) As List(Of SumarAngajamenteRow)
        Try
            ArgumentNullException.ThrowIfNull(k_fx)
            Return k_fx.Select(Function(k_l) New SumarAngajamenteRow() With {.Fx = k_l, .Istoric = True}).ToList()
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteCompare.BuildHistorical", ex)
            Throw
        End Try
    End Function

    ''' <summary>The same comparison for one line, against a fresher answer of the server (after a synchronisation).</summary>
    Friend Shared Function Rebuild(k_row As SumarAngajamenteRow, k_kbot As SumarAngajamenteKbot) As SumarAngajamenteRow
        Try
            ArgumentNullException.ThrowIfNull(k_row)
            ArgumentNullException.ThrowIfNull(k_kbot)
            Return Compare(k_row.Fx, k_kbot, Index(k_kbot))
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteCompare.Rebuild", ex)
            Throw
        End Try
    End Function

    Private Shared Function MakeKey(k_cod As String, k_indicator As String) As String
        Return k_cod.Trim().ToUpperInvariant() & "|" & k_indicator.Trim().ToUpperInvariant()
    End Function

    Private Shared Function Index(k_kbot As SumarAngajamenteKbot) As Dictionary(Of String, SumarAngajamentKbotRow)
        Dim k_map As New Dictionary(Of String, SumarAngajamentKbotRow)(StringComparer.Ordinal)
        For Each k_r As SumarAngajamentKbotRow In k_kbot.Randuri
            k_map(MakeKey(k_r.CodAngajament, k_r.CodIndicator)) = k_r
        Next
        Return k_map
    End Function

    Private Shared Function Compare(k_fx As SumarAngajamentFx, k_kbot As SumarAngajamenteKbot,
                                    k_byKey As Dictionary(Of String, SumarAngajamentKbotRow)) As SumarAngajamenteRow
        Dim k_row As New SumarAngajamenteRow() With {
            .Fx = k_fx,
            .ExistaAngajament = k_kbot.Gasite.Contains(k_fx.CodAngajament)}
        Dim k_match As SumarAngajamentKbotRow = Nothing
        If k_byKey.TryGetValue(MakeKey(k_fx.CodAngajament, k_fx.CodIndicatorAng), k_match) Then k_row.Kbot = k_match

        If Not k_row.ExistaAngajament Then
            k_row.ProblemaOperatii = "Angajamentul nu există în K-BOT. Descărcați mai întâi angajamentele noi (lista de angajamente)."
            Return k_row
        End If

        If k_match Is Nothing Then
            ' The angajament is in K-BOT, this indicator is not: neither the budget nor the totals can be compared.
            k_row.ProblemaOperatii = $"Indicatorul «{k_fx.CodIndicatorAng}» ({k_fx.CodIndicator}) nu există în K-BOT pentru acest angajament. " &
                                     "Sincronizarea îl aduce din FOREXE."
            Return k_row
        End If

        k_row.ProblemaBuget = BudgetProblem(k_fx, k_match)
        k_row.ProblemaOperatii = OperationsProblem(k_fx, k_match)
        Return k_row
    End Function

    Private Shared Function BudgetProblem(k_fx As SumarAngajamentFx, k_kbot As SumarAngajamentKbotRow) As String
        Dim k_clsf As String = If(k_kbot.Clsf.Length > 0, k_kbot.Clsf, k_fx.CodIndicator)
        If Not k_kbot.BugetKbot.HasValue Then
            Return $"Clasificația {k_clsf} nu are buget în K-BOT (nicio variantă de buget nu e valabilă azi). " &
                   $"FOREXE: credit bugetar {Money(k_fx.CreditBugetar)}."
        End If
        If Differ(k_fx.CreditBugetar, k_kbot.BugetKbot.Value) Then
            Return $"Creditul bugetar din FOREXE (an curent) este {Money(k_fx.CreditBugetar)}, " &
                   $"iar bugetul clasificației {k_clsf} în K-BOT (ultima variantă + rectificări) este {Money(k_kbot.BugetKbot.Value)}. " &
                   $"Diferență: {Money(k_fx.CreditBugetar - k_kbot.BugetKbot.Value)}."
        End If
        Return String.Empty
    End Function

    Private Shared Function OperationsProblem(k_fx As SumarAngajamentFx, k_kbot As SumarAngajamentKbotRow) As String
        Dim k_lines As New List(Of String)()
        AddIfDifferent(k_lines, "Rezervări", k_fx.RezervariDefinitive, k_kbot.TotalRezervari)
        AddIfDifferent(k_lines, "Recepții", k_fx.Receptii, k_kbot.TotalReceptii)
        AddIfDifferent(k_lines, "Plăți", k_fx.Plati, k_kbot.TotalPlati)
        Return String.Join(vbLf, k_lines)
    End Function

    Private Shared Sub AddIfDifferent(k_lines As List(Of String), k_what As String, k_fx As Decimal, k_kbot As Decimal)
        If Differ(k_fx, k_kbot) Then
            k_lines.Add($"{k_what}: FOREXE {Money(k_fx)} · K-BOT {Money(k_kbot)} (diferență {Money(k_fx - k_kbot)})")
        End If
    End Sub

    ' Compared to the cent: both sides are money, FOREXE's text and K-BOT's DOUBLE sums can differ in the far decimals.
    Friend Shared Function Differ(k_a As Decimal, k_b As Decimal) As Boolean
        Return Math.Round(k_a, 2, MidpointRounding.AwayFromZero) <> Math.Round(k_b, 2, MidpointRounding.AwayFromZero)
    End Function

    Private Shared Function Money(k_value As Decimal) As String
        Return k_value.ToString("N2", CultureInfo.CurrentCulture)
    End Function

End Class
