Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Slice 0087 - the «Clasificatii bugetare» and «Parteneri» windows. Wire field names exactly as
' routes/forexe/clasificatii_edit.py and routes/forexe/parteneri_edit.py read / write them.
Partial Public Class ApiClient
    Implements INomenclatoareApi

    Private Const NomenclatoareRoot As String = "/api/forexe/nomenclatoare"

    ' ── Wire shapes ─────────────────────────────────────────────────────────────
    Private NotInheritable Class ClsfItemWire
        Public Property id_clsf As Integer
        Public Property id_unitate As Integer?
        Public Property id_clsf_acc As Integer?
        Public Property in_forexe As Boolean
        Public Property capitol As String
        Public Property subcapitol As String
        Public Property articol As String
        Public Property alineat As String
        Public Property denumire As String
        Public Property ss As String
        Public Property clsf As String
    End Class

    Private NotInheritable Class ClsfNamesWire
        Public Property capitol As Dictionary(Of String, String)
        Public Property subcapitol As Dictionary(Of String, String)
        Public Property titlu As Dictionary(Of String, String)
        Public Property articol As Dictionary(Of String, String)
        Public Property ss As Dictionary(Of String, String)
    End Class

    Private NotInheritable Class ClsfChildSourceWire
        Public Property parinte As String
        Public Property copii As List(Of String)
    End Class

    Private NotInheritable Class ClsfTreeResponse
        Public Property items As List(Of ClsfItemWire)
        Public Property names As ClsfNamesWire
        Public Property subunitati_copil As Dictionary(Of String, ClsfChildSourceWire)
    End Class

    Private NotInheritable Class CorrectionWire
        Public Property id As Integer?
        Public Property document As String
        Public Property data As String
        Public Property trim1 As Double?
        Public Property trim2 As Double?
        Public Property trim3 As Double?
        Public Property trim4 As Double?
        ''' <summary>Slice AV25-06: read only; a request never fills it (the server decides the source).</summary>
        Public Property sursa As Integer?
        ''' <summary>Slice AV25-08: read only; the quarters of finantare.org, null when not known.</summary>
        Public Property fin As QuartersWire
    End Class

    ' Slice AV25-08: the four quarters finantare.org gives for a row.
    Private NotInheritable Class QuartersWire
        Public Property trim1 As Double?
        Public Property trim2 As Double?
        Public Property trim3 As Double?
        Public Property trim4 As Double?
    End Class

    Private NotInheritable Class BudgetVersionWire
        Public Property id As Integer?
        Public Property data_inceput As String
        Public Property trim1 As Double?
        Public Property trim2 As Double?
        Public Property trim3 As Double?
        Public Property trim4 As Double?
        Public Property sursa As Integer?
        ''' <summary>Slice AV25-08: read only; the quarters of finantare.org, null when not known.</summary>
        Public Property fin As QuartersWire
    End Class

    Private NotInheritable Class BudgetResponse
        Public Property budgets As List(Of BudgetVersionWire)
        Public Property corrections As List(Of CorrectionWire)
    End Class

    ' Slice 0126-05: one classification of the all-budgets answer.
    Private NotInheritable Class AllBudgetWire
        Public Property id_clsf As Integer
        Public Property budgets As List(Of BudgetVersionWire)
        Public Property corrections As List(Of CorrectionWire)
    End Class

    Private NotInheritable Class AllBudgetsResponse
        Public Property items As List(Of AllBudgetWire)
    End Class

    Private NotInheritable Class SummaryRowWire
        Public Property id_clsf As Integer
        Public Property activ As Boolean
        Public Property budget As BudgetVersionWire
        Public Property corrections As CorrectionWire
    End Class

    Private NotInheritable Class SummaryResponse
        Public Property items As List(Of SummaryRowWire)
    End Class

    Private NotInheritable Class AngajamenteRequest
        Public Property ids As List(Of Integer)
    End Class

    ' Slice 0126-05: {"all": true} = every classification.
    Private NotInheritable Class AngajamenteAllRequest
        Public Property all As Boolean = True
    End Class

    Private NotInheritable Class AngajamentWire
        Public Property id_clsf As Integer
        Public Property cod_angajament As String
        Public Property descriere As String
        Public Property cod_indicator As String
        Public Property total_rezervari As Double?
        Public Property total_receptii As Double?
        Public Property total_plati As Double?
    End Class

    Private NotInheritable Class AngajamenteResponse
        Public Property items As List(Of AngajamentWire)
    End Class

    Private NotInheritable Class BudgetRequest
        Public Property an As Integer
        Public Property budgets As List(Of BudgetVersionWire)
        Public Property deleted_budgets As List(Of Integer)
        Public Property corrections As List(Of CorrectionWire)
        Public Property deleted As List(Of Integer)
    End Class

    Private NotInheritable Class CheckRowWire
        Public Property id_clsf As Integer
        Public Property id_unitate As Integer?
        Public Property clsf As String
        Public Property denumire As String
        Public Property ss As String
        Public Property buget_kbot As Double?
        Public Property credit_fx As Double?
        Public Property diferenta As Double
        Public Property egal As Boolean
    End Class

    Private NotInheritable Class CheckResponse
        Public Property data As String
        Public Property items As List(Of CheckRowWire)
    End Class

    Private NotInheritable Class CodeNameWire
        Public Property code As String
        Public Property name As String
    End Class

    Private NotInheritable Class CodeListWire
        Public Property codes As List(Of CodeNameWire)
        Public Property groups As Dictionary(Of String, String)
    End Class

    Private NotInheritable Class ChapterWire
        Public Property ss As String
        Public Property capitol As String
    End Class

    Private NotInheritable Class NomenclatorResponse
        Public Property ss As List(Of CodeNameWire)
        Public Property capitole As List(Of ChapterWire)
        Public Property f As CodeListWire
        Public Property e As CodeListWire
    End Class

    Private NotInheritable Class AddClsfRequest
        Public Property an As Integer
        Public Property ss As List(Of String)
        Public Property f As List(Of String)
        Public Property e As List(Of String)
    End Class

    Private NotInheritable Class AddClsfResponse
        Public Property requested As Integer
        Public Property inserted As Integer
        Public Property existing As Integer
    End Class

    Private NotInheritable Class PartnerCodeWire
        Public Property id As Integer?
        Public Property id_leg As Integer?
        Public Property id_clsf As Integer?
        Public Property clsf As String
        Public Property denumire_clsf As String
        Public Property cont_bancar As String
        Public Property id_cont As Integer?
        Public Property cod_ang As String
        Public Property cod_ind As String
    End Class

    ' Slice AV19-01: one account of a partner.
    Private NotInheritable Class PartnerAccountWire
        Public Property id_cont As Integer?
        Public Property iban As String
        Public Property banca As String
        Public Property implicit As Boolean
    End Class

    ' Slice AV19-05: the supplier of a partner and a beneficiary of its invoices.
    Private NotInheritable Class PartnerSupplierWire
        Public Property id_furnizor As Integer
        Public Property cod_fiscal As String
        Public Property denumire As String
        Public Property adresa As String
        Public Property sincronizat As String
    End Class

    Private NotInheritable Class PartnerBeneficiaryWire
        Public Property id_furnizor As Integer
        Public Property cod_fiscal As String
        Public Property denumire As String
    End Class

    Private NotInheritable Class PartnerWire
        Public Property id_partener As Integer?
        Public Property id_unitate As Integer
        Public Property ss As String
        Public Property cod_partener As String
        Public Property denumire As String
        Public Property cod_fiscal As String
        Public Property adresa As String
        Public Property tip As String
        Public Property grup As String
        Public Property ascuns As Boolean
        Public Property activ As Boolean
        Public Property in_furnizori As Boolean?
        Public Property in_persoane As Boolean
        Public Property are_angajamente As Boolean?
        Public Property reprezentant_furnizor As Boolean?
        Public Property anaf_sincronizat As String
        Public Property conturi As List(Of PartnerAccountWire)
        Public Property coduri As List(Of PartnerCodeWire)
        Public Property id_furnizor As Integer?
        Public Property furnizor As PartnerSupplierWire
        Public Property beneficiari As List(Of PartnerBeneficiaryWire)
    End Class

    ' What a save sends about the partner: no account fields (a server reads "cont_iban" only from the K-BOT versions
    ' from before the accounts list).
    Private NotInheritable Class PartnerSaveDataWire
        Public Property id_partener As Integer?
        Public Property id_unitate As Integer
        Public Property ss As String
        Public Property cod_partener As String
        Public Property denumire As String
        Public Property cod_fiscal As String
        Public Property adresa As String
        Public Property ascuns As Boolean
    End Class

    Private NotInheritable Class ClsfOptionWire
        Public Property id_clsf As Integer
        Public Property clsf As String
        Public Property denumire As String
        Public Property ss As String
        Public Property id_unitate As Integer?
    End Class

    Private NotInheritable Class PartnerUnitWire
        Public Property id_unitate As Integer
        Public Property ss As String
    End Class

    Private NotInheritable Class PartnersResponse
        Public Property partners As List(Of PartnerWire)
        Public Property clasificatii As List(Of ClsfOptionWire)
        Public Property units As List(Of PartnerUnitWire)
        Public Property bic As Dictionary(Of String, String)
        Public Property cf_unitate As String
    End Class

    Private NotInheritable Class PartnerAnafWire
        Public Property cui As String
        Public Property denumire As String
        Public Property adresa As String
    End Class

    ' Slice 0093-02: the answer of POST .../parteneri/{id}/anaf-sync.
    Private NotInheritable Class PartnerAnafSyncWire
        Public Property rezultat As String
        Public Property denumire As String
        Public Property adresa As String
        Public Property modificat As Boolean
        Public Property sincronizat As String
        Public Property id_furnizor As Integer?
    End Class

    Private NotInheritable Class PartnerSaveWire
        Public Property partner As PartnerSaveDataWire
        Public Property conturi As List(Of PartnerAccountWire)
        Public Property conturi_sterse As List(Of Integer)
        Public Property coduri As List(Of PartnerCodeWire)
        Public Property coduri_sterse As List(Of Integer)
        Public Property legaturi_sterse As List(Of Integer)
        Public Property beneficiari As List(Of Integer)
    End Class

    Private NotInheritable Class PartnerSaveResponse
        Public Property id_partener As Integer
    End Class

    ' ── Clasificatii ────────────────────────────────────────────────────────────

    Public Async Function GetClasificatiiAsync(ct As CancellationToken) As Task(Of ClasificatiiCatalog) _
        Implements INomenclatoareApi.GetClasificatiiAsync
        Try
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Get, $"{NomenclatoareRoot}/clasificatii",
                                                                  Nothing, "citirea clasificațiilor", ct).ConfigureAwait(False)
            Dim payload As ClsfTreeResponse = JsonSerializer.Deserialize(Of ClsfTreeResponse)(respText, _json)
            Dim result As New ClasificatiiCatalog()
            If payload Is Nothing Then Return result
            For Each w As ClsfItemWire In If(payload.items, New List(Of ClsfItemWire)())
                result.Items.Add(New Clasificatie() With {
                    .IdClsf = w.id_clsf,
                    .IdUnitate = w.id_unitate,
                    .IdClsfAcc = w.id_clsf_acc.GetValueOrDefault(),
                    .Capitol = If(w.capitol, String.Empty),
                    .Subcapitol = If(w.subcapitol, String.Empty),
                    .Articol = If(w.articol, String.Empty),
                    .Alineat = If(w.alineat, String.Empty),
                    .Denumire = If(w.denumire, String.Empty),
                    .Ss = If(w.ss, String.Empty),
                    .Clsf = If(w.clsf, String.Empty),
                    .InForexe = w.in_forexe})
            Next
            If payload.names IsNot Nothing Then
                CopyNames(payload.names.capitol, result.CapitolNames)
                CopyNames(payload.names.subcapitol, result.SubcapitolNames)
                CopyNames(payload.names.titlu, result.TitluNames)
                CopyNames(payload.names.articol, result.ArticolNames)
                CopyNames(payload.names.ss, result.SsNames)
            End If
            If payload.subunitati_copil IsNot Nothing Then
                For Each pair In payload.subunitati_copil
                    result.ChildSources(pair.Key) = New ChildSourceInfo() With {
                        .Parinte = If(pair.Value?.parinte, String.Empty),
                        .Copii = If(pair.Value?.copii, New List(Of String)())}
                Next
            End If
            Return result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetClasificatiiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetBugetClasificatieAsync(idClsf As Integer, an As Integer,
                                                    ct As CancellationToken) As Task(Of BugetClasificatie) _
        Implements INomenclatoareApi.GetBugetClasificatieAsync
        Try
            Dim url As String = $"{NomenclatoareRoot}/clasificatii/{idClsf.ToString(CultureInfo.InvariantCulture)}/buget" &
                                $"?an={an.ToString(CultureInfo.InvariantCulture)}"
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Get, url, Nothing,
                                                                  "citirea bugetului", ct).ConfigureAwait(False)
            Return ReadBudget(respText)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetBugetClasificatieAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>Slice 0126-05: every classification's budget versions and corrections of the year in one answer.</summary>
    Public Async Function GetAllBudgetsAsync(an As Integer, ct As CancellationToken) _
        As Task(Of IReadOnlyDictionary(Of Integer, BugetClasificatie)) _
        Implements INomenclatoareApi.GetAllBudgetsAsync
        Try
            Dim url As String = $"{NomenclatoareRoot}/clasificatii/buget-toate?an={an.ToString(CultureInfo.InvariantCulture)}"
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Get, url, Nothing,
                                                                  "citirea bugetelor", ct).ConfigureAwait(False)
            Dim payload As AllBudgetsResponse = JsonSerializer.Deserialize(Of AllBudgetsResponse)(respText, _json)
            Dim result As New Dictionary(Of Integer, BugetClasificatie)()
            If payload Is Nothing Then Return result
            For Each w As AllBudgetWire In If(payload.items, New List(Of AllBudgetWire)())
                result(w.id_clsf) = MapBudget(w.budgets, w.corrections)
            Next
            Return result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetAllBudgetsAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetBudgetSummaryAsync(an As Integer, ct As CancellationToken) _
        As Task(Of IReadOnlyList(Of BudgetSummaryRow)) _
        Implements INomenclatoareApi.GetBudgetSummaryAsync
        Try
            Dim url As String = $"{NomenclatoareRoot}/clasificatii/sumar-buget?an={an.ToString(CultureInfo.InvariantCulture)}"
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Get, url, Nothing,
                                                                  "citirea sumarului de buget", ct).ConfigureAwait(False)
            Dim payload As SummaryResponse = JsonSerializer.Deserialize(Of SummaryResponse)(respText, _json)
            Dim result As New List(Of BudgetSummaryRow)()
            If payload Is Nothing Then Return result
            For Each w As SummaryRowWire In If(payload.items, New List(Of SummaryRowWire)())
                Dim row As New BudgetSummaryRow() With {.IdClsf = w.id_clsf, .Active = w.activ}
                If w.budget IsNot Nothing Then
                    Dim start As Date
                    Dim hasStart As Boolean = Date.TryParseExact(If(w.budget.data_inceput, String.Empty), "yyyy-MM-dd",
                                                                 CultureInfo.InvariantCulture, DateTimeStyles.None, start)
                    row.LastBudget = New BudgetVersion() With {
                        .Id = w.budget.id,
                        .StartDate = If(hasStart, start, CType(Nothing, Date?)),
                        .Amounts = New QuarterAmounts() With {
                            .Trim1 = ToDecimal(w.budget.trim1), .Trim2 = ToDecimal(w.budget.trim2),
                            .Trim3 = ToDecimal(w.budget.trim3), .Trim4 = ToDecimal(w.budget.trim4)}}
                End If
                If w.corrections IsNot Nothing Then
                    row.CorrectionsTotal = New QuarterAmounts() With {
                        .Trim1 = ToDecimal(w.corrections.trim1), .Trim2 = ToDecimal(w.corrections.trim2),
                        .Trim3 = ToDecimal(w.corrections.trim3), .Trim4 = ToDecimal(w.corrections.trim4)}
                End If
                result.Add(row)
            Next
            Return result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetBudgetSummaryAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetClasificatiiAngajamenteAsync(idClsfs As IReadOnlyList(Of Integer), ct As CancellationToken) _
        As Task(Of IReadOnlyList(Of ClasificatieAngajament)) _
        Implements INomenclatoareApi.GetClasificatiiAngajamenteAsync
        Try
            ArgumentNullException.ThrowIfNull(idClsfs)
            Dim result As New List(Of ClasificatieAngajament)()
            If idClsfs.Count = 0 Then Return result
            Dim respText As String = Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{NomenclatoareRoot}/clasificatii/angajamente",
                New AngajamenteRequest() With {.ids = idClsfs.ToList()},
                "citirea angajamentelor clasificației", ct).ConfigureAwait(False)
            Return ReadAngajamente(respText)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetClasificatiiAngajamenteAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>Slice 0126-05: every classification's angajamente in one answer (the window keeps them in memory).</summary>
    Public Async Function GetAllClasificatiiAngajamenteAsync(ct As CancellationToken) _
        As Task(Of IReadOnlyList(Of ClasificatieAngajament)) _
        Implements INomenclatoareApi.GetAllClasificatiiAngajamenteAsync
        Try
            Dim respText As String = Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{NomenclatoareRoot}/clasificatii/angajamente",
                New AngajamenteAllRequest(),
                "citirea angajamentelor clasificațiilor", ct).ConfigureAwait(False)
            Return ReadAngajamente(respText)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetAllClasificatiiAngajamenteAsync", ex)
            Throw
        End Try
    End Function

    ' Parses the answer of the angajamente route (one row per indicator). Throws on bad JSON; the callers log.
    Private Function ReadAngajamente(k_respText As String) As IReadOnlyList(Of ClasificatieAngajament)
        Dim result As New List(Of ClasificatieAngajament)()
        Try
            Dim payload As AngajamenteResponse = JsonSerializer.Deserialize(Of AngajamenteResponse)(k_respText, _json)
            If payload Is Nothing Then Return result
            For Each w As AngajamentWire In If(payload.items, New List(Of AngajamentWire)())
                result.Add(New ClasificatieAngajament() With {
                    .IdClsf = w.id_clsf,
                    .CodAngajament = If(w.cod_angajament, String.Empty),
                    .Descriere = If(w.descriere, String.Empty),
                    .CodIndicator = If(w.cod_indicator, String.Empty),
                    .TotalRezervari = ToDecimal(w.total_rezervari).GetValueOrDefault(),
                    .TotalReceptii = ToDecimal(w.total_receptii).GetValueOrDefault(),
                    .TotalPlati = ToDecimal(w.total_plati).GetValueOrDefault()})
            Next
            Return result
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.ReadAngajamente", ex)
            Throw
        End Try
    End Function

    Public Async Function SaveBugetClasificatieAsync(idClsf As Integer, an As Integer,
                                                     budgets As IReadOnlyList(Of BudgetVersion),
                                                     deletedBudgetIds As IReadOnlyList(Of Integer),
                                                     corrections As IReadOnlyList(Of RectificareBugetara),
                                                     deletedIds As IReadOnlyList(Of Integer),
                                                     ct As CancellationToken) As Task(Of BugetClasificatie) _
        Implements INomenclatoareApi.SaveBugetClasificatieAsync
        Try
            ArgumentNullException.ThrowIfNull(budgets)
            ArgumentNullException.ThrowIfNull(corrections)
            Dim request As New BudgetRequest() With {
                .an = an,
                .budgets = budgets.Select(Function(b) New BudgetVersionWire() With {
                    .id = b.Id,
                    .data_inceput = If(b.StartDate.HasValue, b.StartDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Nothing),
                    .trim1 = ToDouble(b.Amounts.Trim1), .trim2 = ToDouble(b.Amounts.Trim2),
                    .trim3 = ToDouble(b.Amounts.Trim3), .trim4 = ToDouble(b.Amounts.Trim4)}).ToList(),
                .deleted_budgets = If(deletedBudgetIds Is Nothing, New List(Of Integer)(), deletedBudgetIds.ToList()),
                .corrections = corrections.Select(Function(c) New CorrectionWire() With {
                    .id = c.Id,
                    .document = c.Document,
                    .data = If(c.Data.HasValue, c.Data.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Nothing),
                    .trim1 = ToDouble(c.Amounts.Trim1), .trim2 = ToDouble(c.Amounts.Trim2),
                    .trim3 = ToDouble(c.Amounts.Trim3), .trim4 = ToDouble(c.Amounts.Trim4)}).ToList(),
                .deleted = If(deletedIds Is Nothing, New List(Of Integer)(), deletedIds.ToList())
            }
            Dim url As String = $"{NomenclatoareRoot}/clasificatii/{idClsf.ToString(CultureInfo.InvariantCulture)}/buget"
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Post, url, request,
                                                                  "salvarea bugetului", ct).ConfigureAwait(False)
            Return ReadBudget(respText)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SaveBugetClasificatieAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetBudgetCheckAsync(day As Date, ct As CancellationToken,
                                              Optional codAngajament As String = Nothing) As Task(Of BudgetCheck) _
        Implements INomenclatoareApi.GetBudgetCheckAsync
        Try
            Dim url As String = $"{NomenclatoareRoot}/clasificatii/verificare-buget" &
                                $"?data={day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}"
            If Not String.IsNullOrWhiteSpace(codAngajament) Then url &= "&angajament=" & Uri.EscapeDataString(codAngajament.Trim())
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Get, url, Nothing,
                                                                  "verificarea bugetului", ct).ConfigureAwait(False)
            Dim payload As CheckResponse = JsonSerializer.Deserialize(Of CheckResponse)(respText, _json)
            Dim result As New BudgetCheck() With {.Day = day}
            If payload Is Nothing Then Return result
            For Each w As CheckRowWire In If(payload.items, New List(Of CheckRowWire)())
                result.Rows.Add(New BudgetCheckRow() With {
                    .IdClsf = w.id_clsf,
                    .IdUnitate = w.id_unitate,
                    .Clsf = If(w.clsf, String.Empty),
                    .Denumire = If(w.denumire, String.Empty),
                    .Ss = If(w.ss, String.Empty),
                    .BugetKbot = ToDecimal(w.buget_kbot),
                    .CreditFx = ToDecimal(w.credit_fx),
                    .Diferenta = Math.Round(CDec(w.diferenta), 2),
                    .Egal = w.egal})
            Next
            Return result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetBudgetCheckAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetClasificatiiNomenclatorAsync(an As Integer, ct As CancellationToken) As Task(Of ClasificatiiNomenclator) _
        Implements INomenclatoareApi.GetClasificatiiNomenclatorAsync
        Try
            Dim url As String = $"{NomenclatoareRoot}/clasificatii/nomenclator?an={an.ToString(CultureInfo.InvariantCulture)}"
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Get, url, Nothing,
                                                                  "citirea nomenclatoarelor", ct).ConfigureAwait(False)
            Dim payload As NomenclatorResponse = JsonSerializer.Deserialize(Of NomenclatorResponse)(respText, _json)
            Dim result As New ClasificatiiNomenclator()
            If payload Is Nothing Then Return result
            result.SectorSources.AddRange(ToCodeNames(payload.ss))
            For Each k_w As ChapterWire In If(payload.capitole, New List(Of ChapterWire)())
                If String.IsNullOrWhiteSpace(k_w.ss) OrElse String.IsNullOrWhiteSpace(k_w.capitol) Then Continue For
                Dim k_list As List(Of String) = Nothing
                If Not result.ChaptersBySs.TryGetValue(k_w.ss, k_list) Then
                    k_list = New List(Of String)()
                    result.ChaptersBySs(k_w.ss) = k_list
                End If
                If Not k_list.Contains(k_w.capitol) Then k_list.Add(k_w.capitol)
            Next
            If payload.f IsNot Nothing Then
                result.FunctionalCodes.AddRange(ToCodeNames(payload.f.codes))
                CopyNames(payload.f.groups, result.FunctionalGroups)
            End If
            If payload.e IsNot Nothing Then
                result.EconomicCodes.AddRange(ToCodeNames(payload.e.codes))
                CopyNames(payload.e.groups, result.EconomicGroups)
            End If
            Return result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetClasificatiiNomenclatorAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function AddClasificatiiAsync(an As Integer, sectorSources As IReadOnlyList(Of String),
                                               functionalCodes As IReadOnlyList(Of String),
                                               economicCodes As IReadOnlyList(Of String),
                                               ct As CancellationToken) As Task(Of ClasificatiiAddResult) _
        Implements INomenclatoareApi.AddClasificatiiAsync
        Try
            ArgumentNullException.ThrowIfNull(sectorSources)
            ArgumentNullException.ThrowIfNull(functionalCodes)
            ArgumentNullException.ThrowIfNull(economicCodes)
            Dim request As New AddClsfRequest() With {
                .an = an, .ss = sectorSources.ToList(), .f = functionalCodes.ToList(), .e = economicCodes.ToList()}
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Post, $"{NomenclatoareRoot}/clasificatii/adauga",
                                                                  request, "adăugarea clasificațiilor", ct).ConfigureAwait(False)
            Dim payload As AddClsfResponse = JsonSerializer.Deserialize(Of AddClsfResponse)(respText, _json)
            If payload Is Nothing Then Throw New ApiException("Serverul nu a întors rezultatul adăugării.")
            Return New ClasificatiiAddResult() With {
                .Requested = payload.requested, .Inserted = payload.inserted, .Existing = payload.existing}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.AddClasificatiiAsync", ex)
            Throw
        End Try
    End Function

    ' ── Parteneri ───────────────────────────────────────────────────────────────

    Public Async Function GetParteneriAsync(ct As CancellationToken) As Task(Of ParteneriCatalog) _
        Implements INomenclatoareApi.GetParteneriAsync
        Try
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Get, $"{NomenclatoareRoot}/parteneri?grupuri=toate&filtre=macheta",
                                                                  Nothing, "citirea partenerilor", ct).ConfigureAwait(False)
            Dim payload As PartnersResponse = JsonSerializer.Deserialize(Of PartnersResponse)(respText, _json)
            Dim result As New ParteneriCatalog()
            If payload Is Nothing Then Return result
            For Each w As PartnerWire In If(payload.partners, New List(Of PartnerWire)())
                Dim p As New Partener() With {
                    .IdPartener = w.id_partener, .IdUnitate = w.id_unitate, .Ss = If(w.ss, String.Empty),
                    .CodPartener = If(w.cod_partener, String.Empty), .Denumire = If(w.denumire, String.Empty),
                    .CodFiscal = If(w.cod_fiscal, String.Empty), .Adresa = If(w.adresa, String.Empty),
                    .Tip = If(w.tip, String.Empty), .Grup = ParseGroup(w.grup), .Ascuns = w.ascuns, .Activ = w.activ,
                    .AnafSyncedAt = ParseStamp(w.anaf_sincronizat), .IdFurnizor = w.id_furnizor,
                    .InFurnizori = w.in_furnizori.GetValueOrDefault(w.furnizor IsNot Nothing),
                    .InPersoane = w.in_persoane}
                p.ReprezentantFurnizor = w.reprezentant_furnizor.GetValueOrDefault(p.Grup = PartenerGrup.Furnizor)
                If w.furnizor IsNot Nothing Then
                    p.Furnizor = New PartenerFurnizor() With {
                        .IdFurnizor = w.furnizor.id_furnizor, .CodFiscal = If(w.furnizor.cod_fiscal, String.Empty),
                        .Denumire = If(w.furnizor.denumire, String.Empty), .Adresa = If(w.furnizor.adresa, String.Empty),
                        .SyncedAt = ParseStamp(w.furnizor.sincronizat)}
                End If
                For Each k_b As PartnerBeneficiaryWire In If(w.beneficiari, New List(Of PartnerBeneficiaryWire)())
                    p.Beneficiari.Add(New PartenerBeneficiar() With {
                        .IdFurnizor = k_b.id_furnizor, .CodFiscal = If(k_b.cod_fiscal, String.Empty), .Denumire = If(k_b.denumire, String.Empty)})
                Next
                For Each k_a As PartnerAccountWire In If(w.conturi, New List(Of PartnerAccountWire)())
                    p.Conturi.Add(New PartenerCont() With {
                        .IdCont = k_a.id_cont, .Iban = If(k_a.iban, String.Empty), .Banca = If(k_a.banca, String.Empty),
                        .Implicit = k_a.implicit})
                Next
                For Each c As PartnerCodeWire In If(w.coduri, New List(Of PartnerCodeWire)())
                    p.Coduri.Add(New PartenerCod() With {
                        .Id = c.id, .IdLeg = c.id_leg, .IdClsf = c.id_clsf, .Clsf = If(c.clsf, String.Empty),
                        .DenumireClsf = If(c.denumire_clsf, String.Empty),
                        .ContBancar = If(c.cont_bancar, String.Empty), .IdCont = c.id_cont, .CodAng = If(c.cod_ang, String.Empty),
                        .CodInd = If(c.cod_ind, String.Empty)})
                Next
                p.AreAngajamente = w.are_angajamente.GetValueOrDefault(p.Coduri.Count > 0)
                result.Partners.Add(p)
            Next
            For Each kv As KeyValuePair(Of String, String) In If(payload.bic, New Dictionary(Of String, String)())
                result.Bic(kv.Key) = If(kv.Value, String.Empty)
            Next
            result.CfUnitate = If(payload.cf_unitate, String.Empty)
            For Each k_u As PartnerUnitWire In If(payload.units, New List(Of PartnerUnitWire)())
                result.Units.Add(New ParteneriUnit() With {.IdUnitate = k_u.id_unitate, .Ss = If(k_u.ss, String.Empty)})
            Next
            For Each o As ClsfOptionWire In If(payload.clasificatii, New List(Of ClsfOptionWire)())
                result.Clasificatii.Add(New ClasificatieOption() With {
                    .IdClsf = o.id_clsf, .Clsf = If(o.clsf, String.Empty), .Denumire = If(o.denumire, String.Empty),
                    .Ss = If(o.ss, String.Empty), .IdUnitate = o.id_unitate})
            Next
            Return result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetParteneriAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SavePartenerAsync(request As PartenerSaveRequest, ct As CancellationToken) As Task(Of Integer) _
        Implements INomenclatoareApi.SavePartenerAsync
        Try
            ArgumentNullException.ThrowIfNull(request)
            ArgumentNullException.ThrowIfNull(request.Partner)
            Dim p As Partener = request.Partner
            Dim wire As New PartnerSaveWire() With {
                .partner = New PartnerSaveDataWire() With {
                    .id_partener = p.IdPartener, .id_unitate = p.IdUnitate, .ss = p.Ss,
                    .cod_partener = p.CodPartener, .denumire = p.Denumire, .cod_fiscal = p.CodFiscal,
                    .adresa = p.Adresa, .ascuns = p.Ascuns},
                .conturi = p.Conturi.Select(Function(k_a) New PartnerAccountWire() With {
                    .id_cont = k_a.IdCont, .iban = k_a.Iban, .banca = k_a.Banca, .implicit = k_a.Implicit}).ToList(),
                .conturi_sterse = request.ConturiSterse.ToList(),
                .coduri = request.Coduri.Select(Function(c) New PartnerCodeWire() With {
                    .id = c.Id, .id_leg = c.IdLeg, .cont_bancar = c.ContBancar, .id_cont = c.IdCont,
                    .cod_ang = c.CodAng, .cod_ind = c.CodInd}).ToList(),
                .coduri_sterse = request.CoduriSterse.ToList(),
                .legaturi_sterse = request.LegaturiSterse.ToList(),
                .beneficiari = request.Beneficiari.ToList()
            }
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Post, $"{NomenclatoareRoot}/parteneri",
                                                                  wire, "salvarea partenerului", ct).ConfigureAwait(False)
            Dim payload As PartnerSaveResponse = JsonSerializer.Deserialize(Of PartnerSaveResponse)(respText, _json)
            If payload Is Nothing Then Throw New ApiException("Serverul nu a întors partenerul salvat.")
            Return payload.id_partener
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SavePartenerAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function DeletePartenerAsync(idPartener As Integer, ct As CancellationToken) As Task _
        Implements INomenclatoareApi.DeletePartenerAsync
        Try
            Dim url As String = $"{NomenclatoareRoot}/parteneri/{idPartener.ToString(CultureInfo.InvariantCulture)}"
            Await SendNomenclatoareAsync(HttpMethod.Delete, url, Nothing, "ștergerea partenerului", ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.DeletePartenerAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetPartenerAnafAsync(codFiscal As String, ct As CancellationToken) As Task(Of PartenerAnaf) _
        Implements INomenclatoareApi.GetPartenerAnafAsync
        Try
            Dim url As String = $"{NomenclatoareRoot}/parteneri/anaf/{Uri.EscapeDataString(If(codFiscal, String.Empty).Trim())}"
            Dim respText As String = Await SendNomenclatoareAsync(HttpMethod.Get, url, Nothing,
                                                                  "căutarea codului fiscal la ANAF", ct).ConfigureAwait(False)
            Dim payload As PartnerAnafWire = JsonSerializer.Deserialize(Of PartnerAnafWire)(respText, _json)
            If payload Is Nothing Then Throw New ApiException("Serverul nu a întors datele de la ANAF.")
            Return New PartenerAnaf() With {
                .Cui = If(payload.cui, String.Empty), .Denumire = If(payload.denumire, String.Empty),
                .Adresa = If(payload.adresa, String.Empty)}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetPartenerAnafAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SyncPartenerWithAnafAsync(k_idPartener As Integer, ct As CancellationToken) As Task(Of PartenerAnafSync) _
        Implements INomenclatoareApi.SyncPartenerWithAnafAsync
        Try
            Dim k_url As String = $"{NomenclatoareRoot}/parteneri/{k_idPartener.ToString(CultureInfo.InvariantCulture)}/anaf-sync"
            Dim k_text As String = Await SendNomenclatoareAsync(HttpMethod.Post, k_url, New Object(), "sincronizarea partenerului cu ANAF", ct).ConfigureAwait(False)
            Dim k_wire As PartnerAnafSyncWire = JsonSerializer.Deserialize(Of PartnerAnafSyncWire)(k_text, _json)
            If k_wire Is Nothing Then Throw New ApiException("Serverul nu a întors rezultatul sincronizării cu ANAF.")
            Dim k_result As PartenerAnafSyncResult
            Select Case If(k_wire.rezultat, String.Empty)
                Case "ok"
                    k_result = PartenerAnafSyncResult.Synced
                Case "negasit"
                    k_result = PartenerAnafSyncResult.NotFound
                Case "incomplet"
                    k_result = PartenerAnafSyncResult.Incomplete
                Case "cod_invalid"
                    k_result = PartenerAnafSyncResult.InvalidCode
                Case Else
                    Throw New ApiException($"Serverul a întors un rezultat necunoscut al sincronizării cu ANAF: «{k_wire.rezultat}».")
            End Select
            Return New PartenerAnafSync() With {
                .Result = k_result, .Denumire = If(k_wire.denumire, String.Empty), .Adresa = If(k_wire.adresa, String.Empty),
                .Changed = k_wire.modificat, .SyncedAt = ParseStamp(k_wire.sincronizat), .IdFurnizor = k_wire.id_furnizor}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SyncPartenerWithAnafAsync", ex)
            Throw
        End Try
    End Function

    ' ── Helpers (reached only through the wrapped methods above) ────────────────

    ' The server's "grup" of a partner. An unknown value is a fault of the exchange, not a supplier.
    Private Shared Function ParseGroup(k_text As String) As PartenerGrup
        Select Case If(k_text, String.Empty)
            Case "furnizor"
                Return PartenerGrup.Furnizor
            Case "intern"
                Return PartenerGrup.Intern
            Case "burse"
                Return PartenerGrup.Burse
            Case "altul"
                Return PartenerGrup.Altul
            Case Else
                Throw New ApiException($"Serverul a întors un fel de partener necunoscut: «{k_text}».")
        End Select
    End Function

    ' «yyyy-MM-dd HH:mm:ss» written by the server; Nothing for empty or unreadable text.
    Private Shared Function ParseStamp(k_text As String) As Date?
        Dim k_value As Date
        If Date.TryParseExact(If(k_text, String.Empty), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, k_value) Then Return k_value
        Return Nothing
    End Function

    ''' <summary>One bearer request; returns the body text of a 2xx, throws ApiException otherwise.</summary>
    Private Async Function SendNomenclatoareAsync(method As HttpMethod, url As String, body As Object,
                                                  action As String, ct As CancellationToken) As Task(Of String)
        EnsureConfigured()
        Using msg As New HttpRequestMessage(method, url)
            msg.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
            If body IsNot Nothing Then
                msg.Content = New StringContent(JsonSerializer.Serialize(body, body.GetType(), _json),
                                                Encoding.UTF8, "application/json")
            End If
            Using resp As HttpResponseMessage = Await _http.SendAsync(msg, ct).ConfigureAwait(False)
                Dim respText As String = Await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                If Not resp.IsSuccessStatusCode Then
                    Throw BuildApiException(respText, action, CInt(resp.StatusCode))
                End If
                Return respText
            End Using
        End Using
    End Function

    Private Shared Function ReadBudget(respText As String) As BugetClasificatie
        Dim payload As BudgetResponse = JsonSerializer.Deserialize(Of BudgetResponse)(respText, _json)
        If payload Is Nothing Then Return New BugetClasificatie()
        Return MapBudget(payload.budgets, payload.corrections)
    End Function

    ' The wire rows of one classification as the domain objects (slice 0126-05: shared by the single and the all-budgets answers).
    Private Shared Function MapBudget(k_budgets As List(Of BudgetVersionWire), k_corrections As List(Of CorrectionWire)) As BugetClasificatie
        Dim result As New BugetClasificatie()
        For Each b As BudgetVersionWire In If(k_budgets, New List(Of BudgetVersionWire)())
            Dim start As Date
            Dim hasStart As Boolean = Date.TryParseExact(If(b.data_inceput, String.Empty), "yyyy-MM-dd",
                                                         CultureInfo.InvariantCulture, DateTimeStyles.None, start)
            result.Budgets.Add(New BudgetVersion() With {
                .Id = b.id,
                .StartDate = If(hasStart, start, CType(Nothing, Date?)),
                .Sursa = If(b.sursa, SursaValori.Manual),
                .Finantare = ToQuarters(b.fin),
                .Amounts = New QuarterAmounts() With {
                    .Trim1 = ToDecimal(b.trim1), .Trim2 = ToDecimal(b.trim2),
                    .Trim3 = ToDecimal(b.trim3), .Trim4 = ToDecimal(b.trim4)}})
        Next
        For Each c As CorrectionWire In If(k_corrections, New List(Of CorrectionWire)())
            Dim day As Date
            Dim hasDay As Boolean = Date.TryParseExact(If(c.data, String.Empty), "yyyy-MM-dd",
                                                       CultureInfo.InvariantCulture, DateTimeStyles.None, day)
            result.Corrections.Add(New RectificareBugetara() With {
                .Id = c.id,
                .Document = If(c.document, String.Empty),
                .Data = If(hasDay, day, CType(Nothing, Date?)),
                .Sursa = If(c.sursa, SursaValori.Manual),
                .Finantare = ToQuarters(c.fin),
                .Amounts = New QuarterAmounts() With {
                    .Trim1 = ToDecimal(c.trim1), .Trim2 = ToDecimal(c.trim2),
                    .Trim3 = ToDecimal(c.trim3), .Trim4 = ToDecimal(c.trim4)}})
        Next
        Return result
    End Function

    Private Shared Function ToQuarters(k_wire As QuartersWire) As QuarterAmounts
        If k_wire Is Nothing Then Return Nothing
        Return New QuarterAmounts() With {
            .Trim1 = ToDecimal(k_wire.trim1), .Trim2 = ToDecimal(k_wire.trim2),
            .Trim3 = ToDecimal(k_wire.trim3), .Trim4 = ToDecimal(k_wire.trim4)}
    End Function

    Private Shared Function ToDouble(value As Decimal?) As Double?
        If Not value.HasValue Then Return Nothing
        Return CDbl(value.Value)
    End Function

    Private Shared Function ToDecimal(value As Double?) As Decimal?
        If Not value.HasValue Then Return Nothing
        Return Math.Round(CDec(value.Value), 2)
    End Function

    Private Shared Function ToCodeNames(list As List(Of CodeNameWire)) As IEnumerable(Of CodeName)
        If list Is Nothing Then Return Enumerable.Empty(Of CodeName)()
        Return list.Select(Function(w) New CodeName() With {
            .Code = If(w.code, String.Empty), .Name = If(w.name, String.Empty)})
    End Function

    Private Shared Sub CopyNames(source As Dictionary(Of String, String), target As Dictionary(Of String, String))
        If source Is Nothing Then Return
        For Each kv As KeyValuePair(Of String, String) In source
            target(kv.Key) = If(kv.Value, String.Empty)
        Next
    End Sub

End Class
