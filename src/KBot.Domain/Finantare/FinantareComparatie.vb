Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.RegularExpressions

''' <summary>
''' One row of the grid of the Finantare.Org window (slice AV25-07): one line of one version, with what K-BOT holds for it.
''' </summary>
Public NotInheritable Class FinantareDiferenta
    ''' <summary>The version the line comes from.</summary>
    Public Property IdFinantare As Integer
    ''' <summary>Nothing on a revenue line (revenues are shown, not compared).</summary>
    Public Property IdClsf As Integer?
    ''' <summary>True when some quarter differs by a cent or more from what K-BOT holds.</summary>
    Public Property Difera As Boolean
    ''' <summary>Why the row is not compared or cannot be written (operator text); empty otherwise.</summary>
    Public Property Observatie As String = String.Empty
    Public Property Clsf As String = String.Empty
    Public Property Denumire As String = String.Empty
    Public Property Ss As String = String.Empty
    Public Property DataVersiune As Date
    ''' <summary>The day an initial budget is written from, as the operator said; Nothing = the date of the version.</summary>
    Public Property DataScriere As Date?
    ''' <summary>What K-BOT holds now for it, quarter by quarter.</summary>
    Public Property Kbot1 As Decimal
    Public Property Kbot2 As Decimal
    Public Property Kbot3 As Decimal
    Public Property Kbot4 As Decimal
    ''' <summary>The influence: some quarter of the version differs from the version before it.</summary>
    Public Property AreInfluenta As Boolean

    ''' <summary>Slice AV25-06: what the row is, so «Preia» knows where to write it: <see cref="TipInitial"/> or <see cref="TipRectificare"/>.</summary>
    Public Property Tip As String = String.Empty
    ''' <summary>Slice AV25-06: the document of a rectification (the «Motiv» of the site); empty on the initial budget.</summary>
    Public Property Document As String = String.Empty
    ''' <summary>Slice AV25-06: what is written into Clasificatii: the values (initial budget) or the influence (rectification).</summary>
    Public Property Nou1 As Decimal
    Public Property Nou2 As Decimal
    Public Property Nou3 As Decimal
    Public Property Nou4 As Decimal

    Public Const TipInitial As String = "initial"
    Public Const TipRectificare As String = "rectificare"

    ''' <summary>Only a row that differs from K-BOT, points at a classification and has nothing against it can be written into Clasificatii.</summary>
    Public ReadOnly Property Preluabil As Boolean
        Get
            Return AreInfluenta AndAlso Difera AndAlso IdClsf.HasValue AndAlso Observatie.Length = 0
        End Get
    End Property
End Class

''' <summary>
''' Slice AV25-01 / AV25-07: compares the saved versions of finantare.org with the budget and rectifications K-BOT holds. The lines come
''' already linked to their classification by key (IdClsf), so nothing is matched by text or name here.
''' <list type="bullet">
''' <item>The INFLUENCE of a line is the version minus the version before it (by date), from the saved versions only.</item>
''' <item>The INITIAL budget is compared with the LAST budget version K-BOT holds for the year; it is written from the day the
''' operator says the approved budget applies (<see cref="FinantareDiferenta.DataScriere"/>), so the 1/12 budget can stay.</item>
''' <item>A RECTIFICATION (its influence) is compared with the rectifications K-BOT holds with the same document
''' («Motiv» of the site), added up. When none carries that document, the ones typed by hand on the date of the version are
''' the same rectification (the number is often typed short): equal values = nothing to write; other values = the row is not
''' taken over, so a second rectification is never added next to a typed one. Nothing at all = zero.</item>
''' <item>Two versions that would be written into the same place (same classification and same document, or same day for the
''' initial budget) cannot be taken over: writing one would replace the other.</item>
''' </list>
''' No I/O, no logging.
''' </summary>
Public NotInheritable Class FinantareComparator

    Private Sub New()
    End Sub

    ''' <param name="k_budgets">The budget versions and the rectifications of the year, by classification.</param>
    ''' <param name="k_versions">The saved versions of the year.</param>
    ''' <returns>One row for every line of every version, in the order of the version dates.</returns>
    Public Shared Function Compare(k_budgets As IReadOnlyDictionary(Of Integer, BugetClasificatie),
                                   k_versions As IEnumerable(Of FinantareVersiuneSalvata)) As List(Of FinantareDiferenta)
        ArgumentNullException.ThrowIfNull(k_budgets)
        ArgumentNullException.ThrowIfNull(k_versions)
        Dim k_rows As New List(Of FinantareDiferenta)()
        Dim k_places As New Dictionary(Of String, List(Of FinantareDiferenta))(StringComparer.Ordinal)

        ' The budget of every line (revenue or not + classification) as it stands after the versions already read.
        Dim k_before As New Dictionary(Of (Boolean, Integer), Decimal())()

        For Each k_version As FinantareVersiuneSalvata In k_versions.OrderBy(Function(k_v) k_v.Data).ThenBy(Function(k_v) k_v.IdFinantare)
            For Each k_line As FinantareLinieSalvata In k_version.Linii
                Dim k_values As Decimal() = {k_line.Trim1, k_line.Trim2, k_line.Trim3, k_line.Trim4}
                Dim k_line_key As (Boolean, Integer) = (k_line.Venit, k_line.Id)
                Dim k_prev As Decimal() = Nothing
                If Not k_before.TryGetValue(k_line_key, k_prev) Then k_prev = {0D, 0D, 0D, 0D}
                ' A file of influences says the change itself. Else the change is version minus version before; a rectification
                ' line on zero in a version of unknown kind is an unchanged line of a file of influences, not a budget cut to zero.
                Dim k_influences As Boolean = String.Equals(k_version.Fel, FinantareVersiuneSalvata.FelInfluente, StringComparison.Ordinal) OrElse
                    (k_version.Fel.Length = 0 AndAlso Not k_version.EsteInitial AndAlso k_values.All(Function(k_x) k_x = 0D))
                Dim k_delta As Decimal()
                If k_influences Then
                    k_delta = k_values
                    k_before(k_line_key) = {k_prev(0) + k_values(0), k_prev(1) + k_values(1), k_prev(2) + k_values(2), k_prev(3) + k_values(3)}
                Else
                    k_delta = {k_values(0) - k_prev(0), k_values(1) - k_prev(1), k_values(2) - k_prev(2), k_values(3) - k_prev(3)}
                    k_before(k_line_key) = k_values
                End If
                Dim k_new As Decimal() = If(k_version.EsteInitial, k_values, k_delta)
                Dim k_row As New FinantareDiferenta() With {
                    .IdFinantare = k_version.IdFinantare, .Ss = k_line.Ss, .Clsf = k_line.Clsf, .Denumire = k_line.Denumire,
                    .DataVersiune = k_version.Data,
                    .Tip = If(k_version.EsteInitial, FinantareDiferenta.TipInitial, FinantareDiferenta.TipRectificare),
                    .Document = If(k_version.EsteInitial, String.Empty, k_version.Motiv),
                    .Nou1 = k_new(0), .Nou2 = k_new(1), .Nou3 = k_new(2), .Nou4 = k_new(3),
                    .AreInfluenta = k_delta.Any(Function(k_d) Math.Round(k_d, 2) <> 0D)}
                k_rows.Add(k_row)
                If k_line.Venit Then
                    k_row.Observatie = "Venit: nu se compară"
                    Continue For
                End If

                k_row.IdClsf = k_line.Id
                Dim k_data As BugetClasificatie = Nothing
                k_budgets.TryGetValue(k_line.Id, k_data)
                Dim k_old As Decimal()
                Dim k_typed As Boolean = False   ' compared with a rectification typed by hand, found by its date
                If k_version.EsteInitial Then
                    k_old = LastBudget(k_data)
                Else
                    Dim k_found As List(Of RectificareBugetara) = WithDocument(k_data, k_version.Motiv)
                    If k_found.Count = 0 Then
                        k_found = TypedOnDay(k_data, k_version.Data)
                        k_typed = k_found.Count > 0
                    End If
                    k_old = Added(k_found)
                End If
                For k_i As Integer = 0 To 3
                    If Math.Round(k_new(k_i) - k_old(k_i), 2) <> 0D Then k_row.Difera = True
                Next
                k_row.Kbot1 = k_old(0)
                k_row.Kbot2 = k_old(1)
                k_row.Kbot3 = k_old(2)
                k_row.Kbot4 = k_old(3)
                ' A line with no influence has nothing to be written.
                If Not k_row.AreInfluenta Then Continue For

                Dim k_place As String = k_row.Tip & "|" & k_line.Id.ToString(Globalization.CultureInfo.InvariantCulture) & "|" &
                    If(k_version.EsteInitial, k_version.Data.ToString("yyyyMMdd", Globalization.CultureInfo.InvariantCulture),
                       NormalizeDocument(k_version.Motiv))
                Dim k_same As List(Of FinantareDiferenta) = Nothing
                If Not k_places.TryGetValue(k_place, k_same) Then
                    k_same = New List(Of FinantareDiferenta)()
                    k_places.Add(k_place, k_same)
                End If
                k_same.Add(k_row)

                If Not k_version.EsteInitial AndAlso NormalizeDocument(k_version.Motiv).Length = 0 Then
                    k_row.Observatie = "Versiunea nu are număr de document"
                ElseIf k_typed AndAlso k_row.Difera Then
                    k_row.Observatie = "La această dată există o rectificare scrisă de mână cu alte valori: se scrie de mână"
                End If
            Next
        Next

        For Each k_same As List(Of FinantareDiferenta) In k_places.Values
            If k_same.Count < 2 Then Continue For
            For Each k_row As FinantareDiferenta In k_same
                k_row.Observatie = If(k_row.Tip = FinantareDiferenta.TipInitial,
                                      "Aceeași dată în mai multe versiuni: se scrie de mână",
                                      "Același document în mai multe versiuni: se scrie de mână")
            Next
        Next
        Return k_rows
    End Function

    ' The LAST budget version K-BOT holds for the year (the greatest start date), whatever the date of the version of the site.
    Private Shared Function LastBudget(k_data As BugetClasificatie) As Decimal()
        If k_data Is Nothing Then Return {0D, 0D, 0D, 0D}
        Dim k_version As BudgetVersion = k_data.Budgets.
            Where(Function(k_b) k_b.StartDate.HasValue).
            OrderByDescending(Function(k_b) k_b.StartDate.Value).FirstOrDefault()
        Return If(k_version Is Nothing, New Decimal() {0D, 0D, 0D, 0D}, Quarters(k_version.Amounts))
    End Function

    ' The rectifications K-BOT holds with this document.
    Private Shared Function WithDocument(k_data As BugetClasificatie, k_document As String) As List(Of RectificareBugetara)
        If k_data Is Nothing Then Return New List(Of RectificareBugetara)()
        Dim k_want As String = NormalizeDocument(k_document)
        Return k_data.Corrections.Where(
            Function(k_c) String.Equals(NormalizeDocument(k_c.Document), k_want, StringComparison.Ordinal)).ToList()
    End Function

    ' The rectifications of this day that were typed (or changed) by hand. A row taken from finantare.org keeps the document of the
    ' site, so on the same day it belongs to another version.
    Private Shared Function TypedOnDay(k_data As BugetClasificatie, k_day As Date) As List(Of RectificareBugetara)
        If k_data Is Nothing Then Return New List(Of RectificareBugetara)()
        Return k_data.Corrections.Where(
            Function(k_c) k_c.Data.HasValue AndAlso k_c.Data.Value.Date = k_day.Date AndAlso k_c.Sursa <> SursaValori.DinFinantare).ToList()
    End Function

    ' Added up quarter by quarter.
    Private Shared Function Added(k_corrections As List(Of RectificareBugetara)) As Decimal()
        Dim k_sum As Decimal() = {0D, 0D, 0D, 0D}
        For Each k_correction As RectificareBugetara In k_corrections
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
End Class
