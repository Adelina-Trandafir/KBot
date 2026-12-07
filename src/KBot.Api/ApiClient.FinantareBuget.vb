Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Net.Http
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Slice ORG0-02 - the history of the budget versions of finantare.org (routes/forexe/finantare_buget.py).
Partial Public Class ApiClient

    ' Wire shapes: field names exactly as finantare_buget.py reads / writes them. Amounts travel as text.
    Private Class FinantareSumeWire
        Public Property cb_an_0 As String
        Public Property cb_an_1 As String
        Public Property cb_an_2 As String
        Public Property cb_an_3 As String
        Public Property cb_an_ult As String
        Public Property ca_an_0 As String
        Public Property limita_ca_an_0 As String
        Public Property cod_prog_bug As String
        Public Property sect As String
    End Class

    Private NotInheritable Class FinantareLinieTrimisa
        Inherits FinantareSumeWire
        Public Property cod_sec_bug As String
        Public Property cod_sfin As String
        Public Property cf_cap As String
        Public Property cf_scap As String
        Public Property cf_par As String
        Public Property ce_titlu As String
        Public Property ce_art As String
        Public Property ce_alin As String
    End Class

    Private NotInheritable Class FinantareAntetWire
        Public Property an As String
        Public Property luna_r As String
        Public Property tip_bug As String
        Public Property an_apr As String
        Public Property d_rec As String
        Public Property suma_control As String
        Public Property nume_ip As String
        Public Property cui_ip As String
        Public Property special As String
        Public Property ord_tert As String
    End Class

    Private NotInheritable Class FinantareBugetRequest
        Public Property id_finantare As Integer
        Public Property denumire As String
        Public Property data_text As String
        Public Property antet As FinantareAntetWire
        Public Property linii As List(Of FinantareLinieTrimisa)
    End Class

    Private NotInheritable Class FinantareBugetSaveResponse
        Public Property salvat As Boolean
    End Class

    Private NotInheritable Class FinantareLiniePrimita
        Inherits FinantareSumeWire
        Public Property venit As Boolean
        Public Property ss As String
        Public Property cod_functional As String
        Public Property cod_economic As String
        Public Property denumire As String
    End Class

    Private NotInheritable Class FinantareBugetWire
        Public Property id_finantare As Integer
        Public Property denumire As String
        Public Property data_text As String
        Public Property an As Integer
        Public Property luna_r As String
        Public Property tip_bug As String
        Public Property nume_ip As String
        Public Property cui_ip As String
        Public Property linii As List(Of FinantareLiniePrimita)
    End Class

    Private NotInheritable Class FinantareBugeteResponse
        Public Property cui_unitate As String
        Public Property bugete As List(Of FinantareBugetWire)
    End Class

    Public Async Function GetFinantareBugeteAsync(ct As CancellationToken) As Task(Of FinantareIstoric) _
        Implements IFinantareApi.GetFinantareBugeteAsync
        Dim k_resp As FinantareBugeteResponse = Await TrimiteJsonAsync(Of Object, FinantareBugeteResponse)(
            "/api/forexe/finantare/bugete", Nothing, "citirea istoricului de bugete",
            "ApiClient.GetFinantareBugeteAsync", ct, HttpMethod.Get).ConfigureAwait(False)
        Try
            If k_resp?.bugete Is Nothing Then
                Throw New ApiException("Serverul nu a trimis lista de bugete.", 502)
            End If
            Dim k_result As New FinantareIstoric() With {.CuiUnitate = If(k_resp.cui_unitate, String.Empty)}
            For Each k_b As FinantareBugetWire In k_resp.bugete
                Dim k_buget As New FinantareBugetSalvat() With {
                    .IdFinantare = k_b.id_finantare, .Denumire = If(k_b.denumire, String.Empty),
                    .DataText = If(k_b.data_text, String.Empty), .An = k_b.an, .LunaR = If(k_b.luna_r, String.Empty),
                    .TipBug = If(k_b.tip_bug, String.Empty), .NumeIp = If(k_b.nume_ip, String.Empty),
                    .CuiIp = If(k_b.cui_ip, String.Empty)}
                For Each k_l As FinantareLiniePrimita In If(k_b.linii, New List(Of FinantareLiniePrimita)())
                    k_buget.Linii.Add(New FinantareBugetLinie() With {
                        .Venit = k_l.venit, .SursaSector = If(k_l.ss, String.Empty),
                        .CodFunctional = If(k_l.cod_functional, String.Empty), .CodEconomic = If(k_l.cod_economic, String.Empty),
                        .Denumire = If(k_l.denumire, String.Empty), .CodProgBug = If(k_l.cod_prog_bug, String.Empty),
                        .Sect = If(k_l.sect, String.Empty),
                        .CbAn0 = FinantareSuma(k_l.cb_an_0), .CbAn1 = FinantareSuma(k_l.cb_an_1),
                        .CbAn2 = FinantareSuma(k_l.cb_an_2), .CbAn3 = FinantareSuma(k_l.cb_an_3),
                        .CbAnUlt = FinantareSuma(k_l.cb_an_ult), .CaAn0 = FinantareSuma(k_l.ca_an_0),
                        .LimitaCaAn0 = FinantareSuma(k_l.limita_ca_an_0)})
                Next
                k_result.Bugete.Add(k_buget)
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetFinantareBugeteAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SalveazaFinantareBugetAsync(versiune As FinantareVersiune, fisier As F1103Document,
                                                      ct As CancellationToken) As Task(Of Boolean) _
        Implements IFinantareApi.SalveazaFinantareBugetAsync
        ArgumentNullException.ThrowIfNull(versiune)
        ArgumentNullException.ThrowIfNull(fisier)
        Dim k_req As New FinantareBugetRequest() With {
            .id_finantare = versiune.IdFinantare, .denumire = versiune.Denumire, .data_text = versiune.DataText,
            .antet = New FinantareAntetWire() With {
                .an = fisier.An, .luna_r = fisier.LunaR, .tip_bug = fisier.TipBug, .an_apr = fisier.AnApr,
                .d_rec = fisier.DRec, .suma_control = fisier.SumaControl, .nume_ip = fisier.NumeIp,
                .cui_ip = fisier.CuiIp, .special = fisier.Special, .ord_tert = fisier.OrdTert},
            .linii = New List(Of FinantareLinieTrimisa)()}
        For Each k_b As F1103Buget In fisier.Bugete
            For Each k_i As F1103Indicator In k_b.Indicatori
                k_req.linii.Add(New FinantareLinieTrimisa() With {
                    .cod_sec_bug = k_b.CodSecBug, .cod_sfin = k_b.CodSfin, .cod_prog_bug = k_b.CodProgBug, .sect = k_b.Sect,
                    .cf_cap = k_i.CfCap, .cf_scap = k_i.CfScap, .cf_par = k_i.CfPar,
                    .ce_titlu = k_i.CeTitlu, .ce_art = k_i.CeArt, .ce_alin = k_i.CeAlin,
                    .cb_an_0 = FinantareText(k_i.CbAn0), .cb_an_1 = FinantareText(k_i.CbAn1),
                    .cb_an_2 = FinantareText(k_i.CbAn2), .cb_an_3 = FinantareText(k_i.CbAn3),
                    .cb_an_ult = FinantareText(k_i.CbAnUlt), .ca_an_0 = FinantareText(k_i.CaAn0),
                    .limita_ca_an_0 = FinantareText(k_i.LimitaCaAn0)})
            Next
        Next
        Dim k_resp As FinantareBugetSaveResponse = Await TrimiteJsonAsync(Of FinantareBugetRequest, FinantareBugetSaveResponse)(
            "/api/forexe/finantare/bugete", k_req, "salvarea bugetului de pe finantare.org",
            "ApiClient.SalveazaFinantareBugetAsync", ct).ConfigureAwait(False)
        Return k_resp IsNot Nothing AndAlso k_resp.salvat
    End Function

    ' A missing amount stays missing in both directions: never 0.
    Private Shared Function FinantareText(k_value As Decimal?) As String
        Return If(k_value.HasValue, k_value.Value.ToString(CultureInfo.InvariantCulture), Nothing)
    End Function

    Private Shared Function FinantareSuma(k_text As String) As Decimal?
        If String.IsNullOrWhiteSpace(k_text) Then Return Nothing
        Return Decimal.Parse(k_text, NumberStyles.Number, CultureInfo.InvariantCulture)
    End Function

End Class
