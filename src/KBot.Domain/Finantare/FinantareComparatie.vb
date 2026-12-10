Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.RegularExpressions

''' <summary>
''' Slice AV25-01: one version of finantare.org with its whole-budget Excel (the four quarters of every line). What a rectification
''' CHANGED is not downloaded: it is the difference between its budget and the one of the version before it
''' (<see cref="FinantareComparator"/>).
''' </summary>
Public NotInheritable Class FinantareVersiuneCitita
    Public Property Versiune As FinantareVersiune
    ''' <summary>The whole-budget file of the version (this is also what is saved on the server).</summary>
    Public Property Buget As FinantareExcel
End Class

''' <summary>One row of the window of differences: what a version of finantare.org would change on a classification.</summary>
Public NotInheritable Class FinantareDiferenta
    ''' <summary>Nothing = the classification does not exist in K-BOT (or several match).</summary>
    Public Property IdClsf As Integer?
    Public Property Clsf As String = String.Empty
    Public Property Denumire As String = String.Empty
    Public Property Ss As String = String.Empty
    ''' <summary>What the version does: «Buget initial (rand nou)» or «Rectificare HCL nr.208/29.06.2026».</summary>
    Public Property Schimba As String = String.Empty
    Public Property DataVersiune As Date
    ''' <summary>What K-BOT holds now for it (total of the four quarters).</summary>
    Public Property Era As Decimal
    ''' <summary>What finantare.org says (total of the four quarters).</summary>
    Public Property Este As Decimal
    Public Property Dif1 As Decimal
    Public Property Dif2 As Decimal
    Public Property Dif3 As Decimal
    Public Property Dif4 As Decimal

    Public ReadOnly Property Diferenta As Decimal
        Get
            Return Este - Era
        End Get
    End Property
End Class

''' <summary>The result of the comparison: only the rows that differ.</summary>
Public NotInheritable Class FinantareComparatie
    Public ReadOnly Property Randuri As New List(Of FinantareDiferenta)()
    ''' <summary>The revenue lines of the files, which are not compared (the comparison covers the expenses).</summary>
    Public Property VenituriIgnorate As Integer
    ''' <summary>How many versions of the year were compared.</summary>
    Public Property VersiuniComparate As Integer
    ''' <summary>What could not be compared and why (operator text), e.g. a rectification with no version before it.</summary>
    Public ReadOnly Property Probleme As New List(Of String)()
End Class

''' <summary>
''' Slice AV25-01: compares the versions of finantare.org with the classifications of K-BOT, line by line.
''' A line is matched to its classification by the sector + source, the functional code and the economic code (keys only, never by name).
''' <list type="bullet">
''' <item>The INITIAL budget is compared with the budget K-BOT has in force on the day of the version; in K-BOT it is added as a new
''' row next to the 1/12 initial of the year before, it never replaces it.</item>
''' <item>A RECTIFICATION is compared with the rectifications K-BOT already holds with the same document («Motiv» of the site):
''' none = zero.</item>
''' </list>
''' A row is reported when any of the four quarters differs by a cent or more. No I/O, no logging.
''' </summary>
Public NotInheritable Class FinantareComparator

    Private Sub New()
    End Sub

    ''' <param name="k_catalog">The classifications of the unit.</param>
    ''' <param name="k_budgets">The budget versions and the rectifications of the year, by classification.</param>
    ''' <param name="k_versions">The versions to compare, in any order.</param>
    ''' <param name="k_an">The working year: a version of another year is left out.</param>
    ''' <param name="k_sector">The sector the robot works on («02»): the source letter of a line is added to it.</param>
    Public Shared Function Compare(k_catalog As ClasificatiiCatalog, k_budgets As IReadOnlyDictionary(Of Integer, BugetClasificatie),
                                   k_versions As IEnumerable(Of FinantareVersiuneCitita), k_an As Integer,
                                   k_sector As String) As FinantareComparatie
        ArgumentNullException.ThrowIfNull(k_catalog)
        ArgumentNullException.ThrowIfNull(k_budgets)
        ArgumentNullException.ThrowIfNull(k_versions)
        Dim k_result As New FinantareComparatie()

        Dim k_index As New Dictionary(Of String, List(Of Clasificatie))(StringComparer.Ordinal)
        For Each k_item As Clasificatie In k_catalog.Items
            Dim k_key As String = MatchKey(k_item.Ss, CodeF(k_item), CodeE(k_item))
            Dim k_list As List(Of Clasificatie) = Nothing
            If Not k_index.TryGetValue(k_key, k_list) Then
                k_list = New List(Of Clasificatie)()
                k_index(k_key) = k_list
            End If
            k_list.Add(k_item)
        Next

        Dim k_ordered As List(Of FinantareVersiuneCitita) = k_versions.
            Where(Function(k_v) k_v.Versiune.Data.HasValue AndAlso k_v.Versiune.Data.Value.Year = k_an).
            OrderBy(Function(k_v) k_v.Versiune.Data.Value).ThenBy(Function(k_v) k_v.Versiune.IdFinantare).ToList()
        k_result.VersiuniComparate = k_ordered.Count

        Dim k_revenueKeys As New HashSet(Of String)(StringComparer.Ordinal)
        Dim k_previous As Dictionary(Of String, FinantareExcelLinie) = Nothing
        For Each k_version As FinantareVersiuneCitita In k_ordered
            Dim k_date As Date = k_version.Versiune.Data.Value
            Dim k_what As String = If(k_version.Versiune.EsteInitial, "Buget inițial (rând nou)",
                                      "Rectificare " & k_version.Versiune.Motiv)
            ' The initial budget is its whole file; a rectification is what it changed: its budget minus the one of the version before it.
            Dim k_current As Dictionary(Of String, FinantareExcelLinie) = SumByLine(k_version.Buget.Linii)
            Dim k_lines As List(Of FinantareExcelLinie)
            If k_version.Versiune.EsteInitial Then
                k_lines = k_current.Values.ToList()
            ElseIf k_previous Is Nothing Then
                k_result.Probleme.Add($"«{k_version.Versiune.Denumire}» ({k_version.Versiune.DataText}) nu s-a putut compara: " &
                                      "nu există versiunea dinaintea ei, ca să se calculeze ce a schimbat.")
                k_previous = k_current
                Continue For
            Else
                k_lines = Difference(k_current, k_previous)
            End If
            k_previous = k_current
            For Each k_line As FinantareExcelLinie In k_lines
                If k_line.Venit Then
                    If k_revenueKeys.Add(LineKey(k_line)) Then k_result.VenituriIgnorate += 1
                    Continue For
                End If
                Dim k_ss As String = (k_sector & k_line.Sursa).ToUpperInvariant()
                Dim k_new As Decimal() = {k_line.Trim1, k_line.Trim2, k_line.Trim3, k_line.Trim4}
                Dim k_matches As List(Of Clasificatie) = Nothing
                k_index.TryGetValue(MatchKey(k_ss, k_line.ClsfF, k_line.ClsfE), k_matches)

                Dim k_row As New FinantareDiferenta() With {.Ss = k_ss, .DataVersiune = k_date, .Schimba = k_what}
                Dim k_old As Decimal() = {0D, 0D, 0D, 0D}
                If k_matches Is Nothing OrElse k_matches.Count = 0 Then
                    k_row.Clsf = $"{k_line.Cf} / {k_line.Ce}"
                    k_row.Denumire = k_line.Denumire
                    k_row.Schimba &= " — clasificația nu există în K-BOT"
                ElseIf k_matches.Count > 1 Then
                    k_row.Clsf = $"{k_line.Cf} / {k_line.Ce}"
                    k_row.Denumire = k_line.Denumire
                    k_row.Schimba &= " — mai multe clasificații potrivite"
                Else
                    Dim k_clsf As Clasificatie = k_matches(0)
                    k_row.IdClsf = k_clsf.IdClsf
                    k_row.Clsf = k_clsf.Clsf
                    k_row.Denumire = k_clsf.Denumire
                    Dim k_data As BugetClasificatie = Nothing
                    k_budgets.TryGetValue(k_clsf.IdClsf, k_data)
                    k_old = If(k_version.Versiune.EsteInitial, InForce(k_data, k_date), SameDocument(k_data, k_version.Versiune.Motiv))
                End If

                Dim k_differs As Boolean = False
                Dim k_diff(3) As Decimal
                For k_i As Integer = 0 To 3
                    k_diff(k_i) = k_new(k_i) - k_old(k_i)
                    If Math.Round(k_diff(k_i), 2) <> 0D Then k_differs = True
                Next
                If Not k_differs Then Continue For
                k_row.Era = k_old.Sum()
                k_row.Este = k_new.Sum()
                k_row.Dif1 = k_diff(0)
                k_row.Dif2 = k_diff(1)
                k_row.Dif3 = k_diff(2)
                k_row.Dif4 = k_diff(3)
                k_result.Randuri.Add(k_row)
            Next
        Next

        Dim k_sorted As List(Of FinantareDiferenta) = k_result.Randuri.
            OrderBy(Function(k_r) k_r.DataVersiune).ThenBy(Function(k_r) k_r.Ss, StringComparer.Ordinal).
            ThenBy(Function(k_r) k_r.Clsf, StringComparer.Ordinal).ToList()
        k_result.Randuri.Clear()
        k_result.Randuri.AddRange(k_sorted)
        Return k_result
    End Function

    Private Shared Function LineKey(k_line As FinantareExcelLinie) As String
        Return $"{k_line.Sursa.ToUpperInvariant()}|{k_line.Cf}|{k_line.Ce}"
    End Function

    ' One line per source + codes, the quarters of the lines that share them added up (a file can split a line by sub-source).
    Private Shared Function SumByLine(k_lines As IEnumerable(Of FinantareExcelLinie)) As Dictionary(Of String, FinantareExcelLinie)
        Dim k_out As New Dictionary(Of String, FinantareExcelLinie)(StringComparer.Ordinal)
        For Each k_line As FinantareExcelLinie In k_lines
            Dim k_sum As FinantareExcelLinie = Nothing
            If Not k_out.TryGetValue(LineKey(k_line), k_sum) Then
                k_sum = New FinantareExcelLinie() With {.Sursa = k_line.Sursa, .Cf = k_line.Cf, .Ce = k_line.Ce, .Denumire = k_line.Denumire}
                k_out.Add(LineKey(k_line), k_sum)
            End If
            k_sum.Trim1 += k_line.Trim1
            k_sum.Trim2 += k_line.Trim2
            k_sum.Trim3 += k_line.Trim3
            k_sum.Trim4 += k_line.Trim4
        Next
        Return k_out
    End Function

    ' The quarters of the new budget minus those of the old one; a line missing from one of them counts as zero there.
    Private Shared Function Difference(k_new As Dictionary(Of String, FinantareExcelLinie),
                                       k_old As Dictionary(Of String, FinantareExcelLinie)) As List(Of FinantareExcelLinie)
        Dim k_out As New List(Of FinantareExcelLinie)()
        For Each k_key As String In k_new.Keys.Union(k_old.Keys)
            Dim k_n As FinantareExcelLinie = Nothing
            Dim k_o As FinantareExcelLinie = Nothing
            k_new.TryGetValue(k_key, k_n)
            k_old.TryGetValue(k_key, k_o)
            Dim k_head As FinantareExcelLinie = If(k_n, k_o)
            k_out.Add(New FinantareExcelLinie() With {
                .Sursa = k_head.Sursa, .Cf = k_head.Cf, .Ce = k_head.Ce, .Denumire = k_head.Denumire,
                .Trim1 = If(k_n Is Nothing, 0D, k_n.Trim1) - If(k_o Is Nothing, 0D, k_o.Trim1),
                .Trim2 = If(k_n Is Nothing, 0D, k_n.Trim2) - If(k_o Is Nothing, 0D, k_o.Trim2),
                .Trim3 = If(k_n Is Nothing, 0D, k_n.Trim3) - If(k_o Is Nothing, 0D, k_o.Trim3),
                .Trim4 = If(k_n Is Nothing, 0D, k_n.Trim4) - If(k_o Is Nothing, 0D, k_o.Trim4)})
        Next
        Return k_out
    End Function

    ' The budget version with the latest start date up to the day (a budget is a version in force from its start date on).
    Private Shared Function InForce(k_data As BugetClasificatie, k_day As Date) As Decimal()
        If k_data Is Nothing Then Return {0D, 0D, 0D, 0D}
        Dim k_version As BudgetVersion = k_data.Budgets.
            Where(Function(k_b) k_b.StartDate.HasValue AndAlso k_b.StartDate.Value.Date <= k_day.Date).
            OrderByDescending(Function(k_b) k_b.StartDate.Value).FirstOrDefault()
        Return If(k_version Is Nothing, New Decimal() {0D, 0D, 0D, 0D}, Quarters(k_version.Amounts))
    End Function

    ' The rectifications K-BOT holds with this document, added up quarter by quarter.
    Private Shared Function SameDocument(k_data As BugetClasificatie, k_document As String) As Decimal()
        Dim k_sum As Decimal() = {0D, 0D, 0D, 0D}
        If k_data Is Nothing Then Return k_sum
        Dim k_want As String = NormalizeDocument(k_document)
        For Each k_correction As RectificareBugetara In k_data.Corrections
            If Not String.Equals(NormalizeDocument(k_correction.Document), k_want, StringComparison.Ordinal) Then Continue For
            Dim k_q As Decimal() = Quarters(k_correction.Amounts)
            For k_i As Integer = 0 To 3
                k_sum(k_i) += k_q(k_i)
            Next
        Next
        Return k_sum
    End Function

    Private Shared Function Quarters(k_amounts As QuarterAmounts) As Decimal()
        Return {k_amounts.Trim1.GetValueOrDefault(), k_amounts.Trim2.GetValueOrDefault(),
                k_amounts.Trim3.GetValueOrDefault(), k_amounts.Trim4.GetValueOrDefault()}
    End Function

    ''' <summary>A document number made comparable: runs of spaces collapsed, edges trimmed, upper case.</summary>
    Public Shared Function NormalizeDocument(k_text As String) As String
        Return Regex.Replace(If(k_text, String.Empty), "\s+", " ").Trim().ToUpperInvariant()
    End Function

    Private Shared Function MatchKey(k_ss As String, k_clsfF As String, k_clsfE As String) As String
        Return $"{If(k_ss, String.Empty).ToUpperInvariant()}|{k_clsfF}|{k_clsfE}"
    End Function

    ' The same two codes the generated columns ClsfF / ClsfE of the table hold: left(capitol, 2) + subcapitol without dots;
    ' articol without dots + alineat.
    Private Shared Function CodeF(k_item As Clasificatie) As String
        Dim k_cap As String = If(k_item.Capitol, String.Empty)
        Return If(k_cap.Length >= 2, k_cap.Substring(0, 2), k_cap) & If(k_item.Subcapitol, String.Empty).Replace(".", String.Empty)
    End Function

    Private Shared Function CodeE(k_item As Clasificatie) As String
        Return If(k_item.Articol, String.Empty).Replace(".", String.Empty) & If(k_item.Alineat, String.Empty)
    End Function
End Class
