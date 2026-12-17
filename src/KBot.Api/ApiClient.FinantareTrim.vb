Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Net.Http
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Slice AV25-01 - the budget versions of finantare.org with their quarters (routes/forexe/finantare_buget_trim.py).
Partial Public Class ApiClient

    ' Wire shapes: field names exactly as finantare_buget_trim.py reads / writes them. Amounts travel as text.
    Private NotInheritable Class FinantareTrimLinieTrimisa
        Public Property sursa As String
        Public Property cf As String
        Public Property ce As String
        Public Property trim1 As String
        Public Property trim2 As String
        Public Property trim3 As String
        Public Property trim4 As String
    End Class

    Private NotInheritable Class FinantareTrimRequest
        Public Property id_finantare As Integer
        Public Property denumire As String
        Public Property data_text As String
        Public Property data As String
        Public Property motiv As String
        Public Property tip As String
        Public Property cui_unitate As String
        Public Property fel As String
        Public Property linii As List(Of FinantareTrimLinieTrimisa)
    End Class

    Private NotInheritable Class FinantareTrimSaveResponse
        Public Property salvat As Boolean
    End Class

    Private NotInheritable Class FinantareTrimVersiuneWire
        Public Property id_finantare As Integer
    End Class

    ' Slice AV25-06: one row of «Preia» (what the server writes into Clasificatii_Buget / Clasificatii_Rectificari).
    Private NotInheritable Class PreiaRandWire
        Public Property id_clsf As Integer
        Public Property tip As String
        Public Property data As String
        Public Property document As String
        Public Property trim1 As Double
        Public Property trim2 As Double
        Public Property trim3 As Double
        Public Property trim4 As Double
    End Class

    Private NotInheritable Class PreiaRequest
        Public Property an As Integer
        Public Property randuri As List(Of PreiaRandWire)
    End Class

    Private NotInheritable Class PreiaResponse
        Public Property initiale As Integer
        Public Property rectificari_noi As Integer
        Public Property rectificari_actualizate As Integer
    End Class

    Private NotInheritable Class FinantareTrimListResponse
        Public Property cui_unitate As String
        Public Property versiuni As List(Of FinantareTrimVersiuneWire)
    End Class

    Public Async Function GetFinantareTrimAsync(ct As CancellationToken) As Task(Of FinantareTrimIstoric) _
        Implements IFinantareApi.GetFinantareTrimAsync
        Dim k_resp As FinantareTrimListResponse = Await TrimiteJsonAsync(Of Object, FinantareTrimListResponse)(
            "/api/forexe/finantare/bugete-trim", Nothing, "citirea bugetelor cu trimestre",
            "ApiClient.GetFinantareTrimAsync", ct, HttpMethod.Get).ConfigureAwait(False)
        Try
            If k_resp?.versiuni Is Nothing Then
                Throw New ApiException("Serverul nu a trimis lista de bugete cu trimestre.", 502)
            End If
            Dim k_result As New FinantareTrimIstoric() With {.CuiUnitate = If(k_resp.cui_unitate, String.Empty)}
            For Each k_v As FinantareTrimVersiuneWire In k_resp.versiuni
                k_result.IdSalvate.Add(k_v.id_finantare)
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetFinantareTrimAsync", ex)
            Throw
        End Try
    End Function

    ' An amount sent as text (no float on the way); Nothing stays Nothing.
    Private Shared Function FinantareText(k_value As Decimal?) As String
        Return If(k_value.HasValue, k_value.Value.ToString(CultureInfo.InvariantCulture), Nothing)
    End Function

    ' Slice AV25-07: wire shapes of the route that reads the saved versions with their lines.
    Private NotInheritable Class FinantareLinieWire
        Public Property venit As Boolean
        Public Property id As Integer
        Public Property ss As String
        Public Property clsf As String
        Public Property denumire As String
        Public Property trim1 As String
        Public Property trim2 As String
        Public Property trim3 As String
        Public Property trim4 As String
    End Class

    Private NotInheritable Class FinantareVersiuneLiniiWire
        Public Property id_finantare As Integer
        Public Property denumire As String
        Public Property data_text As String
        Public Property data As String
        Public Property motiv As String
        Public Property tip As String
        Public Property fel As String
        Public Property linii As List(Of FinantareLinieWire)
    End Class

    Private NotInheritable Class FinantareLiniiResponse
        Public Property versiuni As List(Of FinantareVersiuneLiniiWire)
    End Class

    Public Async Function GetFinantareLiniiAsync(an As Integer, ct As CancellationToken) As Task(Of IReadOnlyList(Of FinantareVersiuneSalvata)) _
        Implements IFinantareApi.GetFinantareLiniiAsync
        Dim k_resp As FinantareLiniiResponse = Await TrimiteJsonAsync(Of Object, FinantareLiniiResponse)(
            $"/api/forexe/finantare/bugete-trim/linii?an={an.ToString(CultureInfo.InvariantCulture)}", Nothing,
            "citirea versiunilor de buget", "ApiClient.GetFinantareLiniiAsync", ct, HttpMethod.Get).ConfigureAwait(False)
        Try
            If k_resp?.versiuni Is Nothing Then
                Throw New ApiException("Serverul nu a trimis versiunile de buget.", 502)
            End If
            Dim k_result As New List(Of FinantareVersiuneSalvata)()
            For Each k_v As FinantareVersiuneLiniiWire In k_resp.versiuni
                Dim k_version As New FinantareVersiuneSalvata() With {
                    .IdFinantare = k_v.id_finantare, .Denumire = If(k_v.denumire, String.Empty),
                    .DataText = If(k_v.data_text, String.Empty), .Motiv = If(k_v.motiv, String.Empty),
                    .Tip = If(k_v.tip, String.Empty), .Fel = If(k_v.fel, String.Empty),
                    .Data = Date.ParseExact(k_v.data, "yyyy-MM-dd", CultureInfo.InvariantCulture)}
                For Each k_l As FinantareLinieWire In k_v.linii
                    k_version.Linii.Add(New FinantareLinieSalvata() With {
                        .Venit = k_l.venit, .Id = k_l.id, .Ss = If(k_l.ss, String.Empty), .Clsf = If(k_l.clsf, String.Empty),
                        .Denumire = If(k_l.denumire, String.Empty),
                        .Trim1 = FinantareAmount(k_l.trim1), .Trim2 = FinantareAmount(k_l.trim2),
                        .Trim3 = FinantareAmount(k_l.trim3), .Trim4 = FinantareAmount(k_l.trim4)})
                Next
                k_result.Add(k_version)
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetFinantareLiniiAsync", ex)
            Throw
        End Try
    End Function

    ' A quarter the file did not give is NULL on the server: it counts as zero, like an empty quarter of a budget in K-BOT.
    Private Shared Function FinantareAmount(k_text As String) As Decimal
        Return If(String.IsNullOrEmpty(k_text), 0D, Decimal.Parse(k_text, NumberStyles.Number, CultureInfo.InvariantCulture))
    End Function

    Public Async Function SalveazaFinantareTrimAsync(versiune As FinantareTrimVersiune, ct As CancellationToken) As Task(Of Boolean) _
        Implements IFinantareApi.SalveazaFinantareTrimAsync
        ArgumentNullException.ThrowIfNull(versiune)
        Dim k_req As New FinantareTrimRequest() With {
            .id_finantare = versiune.IdFinantare, .denumire = versiune.Denumire, .data_text = versiune.DataText,
            .data = versiune.Data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), .motiv = versiune.Motiv,
            .tip = versiune.Tip, .cui_unitate = versiune.CuiUnitate, .fel = versiune.Fel, .linii = New List(Of FinantareTrimLinieTrimisa)()}
        For Each k_l As FinantareTrimLinie In versiune.Linii
            k_req.linii.Add(New FinantareTrimLinieTrimisa() With {
                .sursa = k_l.Sursa, .cf = k_l.Cf, .ce = k_l.Ce,
                .trim1 = FinantareText(k_l.Buget(0)), .trim2 = FinantareText(k_l.Buget(1)),
                .trim3 = FinantareText(k_l.Buget(2)), .trim4 = FinantareText(k_l.Buget(3))})
        Next
        Dim k_resp As FinantareTrimSaveResponse = Await TrimiteJsonAsync(Of FinantareTrimRequest, FinantareTrimSaveResponse)(
            "/api/forexe/finantare/bugete-trim", k_req, "salvarea bugetului cu trimestre de pe finantare.org",
            "ApiClient.SalveazaFinantareTrimAsync", ct).ConfigureAwait(False)
        Return k_resp IsNot Nothing AndAlso k_resp.salvat
    End Function

    ''' <inheritdoc/>
    Public Async Function PreiaFinantareAsync(k_an As Integer, k_randuri As IReadOnlyList(Of FinantareDiferenta),
                                              ct As CancellationToken) As Task(Of FinantarePreluare) _
        Implements INomenclatoareApi.PreiaFinantareAsync
        Try
            ArgumentNullException.ThrowIfNull(k_randuri)
            Dim k_req As New PreiaRequest() With {.an = k_an, .randuri = New List(Of PreiaRandWire)()}
            For Each k_r As FinantareDiferenta In k_randuri
                If Not k_r.IdClsf.HasValue Then Throw New ArgumentException("A row without a classification cannot be taken over.", NameOf(k_randuri))
                k_req.randuri.Add(New PreiaRandWire() With {
                    .id_clsf = k_r.IdClsf.Value, .tip = k_r.Tip, .document = k_r.Document,
                    .data = If(k_r.DataScriere, k_r.DataVersiune).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    .trim1 = CDbl(k_r.Nou1), .trim2 = CDbl(k_r.Nou2), .trim3 = CDbl(k_r.Nou3), .trim4 = CDbl(k_r.Nou4)})
            Next
            Dim k_text As String = Await SendNomenclatoareAsync(HttpMethod.Post, $"{NomenclatoareRoot}/clasificatii/preia-finantare",
                                                                k_req, "preluarea din Finantare.Org", ct).ConfigureAwait(False)
            Dim k_resp As PreiaResponse = JsonSerializer.Deserialize(Of PreiaResponse)(k_text, _json)
            If k_resp Is Nothing Then Throw New ApiException("Serverul nu a răspuns la preluare.", 502)
            Return New FinantarePreluare() With {
                .Initiale = k_resp.initiale, .RectificariNoi = k_resp.rectificari_noi, .RectificariActualizate = k_resp.rectificari_actualizate}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.PreiaFinantareAsync", ex)
            Throw
        End Try
    End Function

End Class
