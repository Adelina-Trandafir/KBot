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

' Slice AV20-07 - the scholarships. Wire field names exactly as routes/avacont/introducere_date/burse/burse.py.
Partial Public Class ApiClient
    Implements IBurseApi

    Private Const BurseRoot As String = "/burse"

    Private NotInheritable Class BrLunaWire
        Public Property idluna As Integer
        Public Property an As Integer
        Public Property luna As Integer
        Public Property copii As Integer
        Public Property operati As Integer
        Public Property total As Decimal
    End Class

    Private NotInheritable Class BrSubunitateWire
        Public Property idsubunitate As Integer
        Public Property denumire As String
    End Class

    Private NotInheritable Class BrContextWire
        Public Property subunitate As BrSubunitateWire
        Public Property luni As List(Of BrLunaWire)
    End Class

    Private NotInheritable Class BrBancaWire
        Public Property idbanca As Integer
        Public Property banca As String
        Public Property idpartener As Integer?
        Public Property conventie As Boolean
        Public Property copii As Integer
        Public Property operati As Integer
        Public Property neoperati As Integer
        Public Property total As Decimal
        Public Property total_neoperat As Decimal
    End Class

    Private NotInheritable Class BrBanciWire
        Public Property banci As List(Of BrBancaWire)
    End Class

    Private NotInheritable Class BrBeneficiarWire
        Public Property idbursa As Integer
        Public Property nrcrt As Integer?
        Public Property titular As String
        Public Property copil As String
        Public Property cnp As String
        Public Property iban As String
        Public Property suma As Decimal
        Public Property explicatie As String
        Public Property operat As Boolean
        Public Property nrop As Integer?
    End Class

    Private NotInheritable Class BrBeneficiariWire
        Public Property beneficiari As List(Of BrBeneficiarWire)
        Public Property total As Decimal
        Public Property total_neoperat As Decimal
    End Class

    Private NotInheritable Class BrRandRequest
        Public Property rand As Integer
        Public Property nrcrt As String
        Public Property copil As String
        Public Property titular As String
        Public Property cnp As String
        Public Property iban As String
        Public Property suma As String
        Public Property explicatie As String
    End Class

    Private NotInheritable Class BrFoaieRequest
        Public Property foaie As String
        Public Property idbanca As Integer?
        Public Property banca As String
        Public Property idpartener As Integer?
        Public Property conventie As Boolean
        Public Property randuri As List(Of BrRandRequest)
    End Class

    Private NotInheritable Class BrImportRequest
        Public Property idsubunitate As Integer
        Public Property an As Integer
        Public Property luna As Integer
        Public Property foi As List(Of BrFoaieRequest)
    End Class

    Private NotInheritable Class BrFoaieRezultatWire
        Public Property foaie As String
        Public Property idbanca As Integer
        Public Property banca As String
        Public Property noi As Integer
        Public Property deja As Integer
        Public Property zero As Integer
        Public Property total_noi As Decimal
    End Class

    Private NotInheritable Class BrImportWire
        Public Property idluna As Integer
        Public Property luna_noua As Boolean
        Public Property foi As List(Of BrFoaieRezultatWire)
        Public Property noi As Integer
        Public Property deja As Integer
        Public Property zero As Integer
    End Class

    Private NotInheritable Class BrEroareWire
        Public Property foaie As String
        Public Property rand As Integer?
        Public Property camp As String
        Public Property valoare As String
        Public Property motiv As String
    End Class

    Private NotInheritable Class BrRefuzWire
        Public Property [error] As String
        Public Property erori As List(Of BrEroareWire)
    End Class

    Public Async Function GetBurseContextAsync(k_idSubunitate As Integer, k_an As Integer, ct As CancellationToken) As Task(Of BurseContext) _
        Implements IBurseApi.GetBurseContextAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}{BurseRoot}/context?{OpQuery(k_idSubunitate, k_an)}", Nothing, "citirea burselor", ct).ConfigureAwait(False)
            Dim k_wire As BrContextWire = JsonSerializer.Deserialize(Of BrContextWire)(k_resp, _json)
            Dim k_result As New BurseContext() With {.IdSubunitate = k_idSubunitate}
            If k_wire Is Nothing Then Return k_result
            If k_wire.subunitate IsNot Nothing Then
                k_result.IdSubunitate = k_wire.subunitate.idsubunitate
                k_result.Subunitate = If(k_wire.subunitate.denumire, String.Empty)
            End If
            k_result.Luni = If(k_wire.luni, New List(Of BrLunaWire)()).Select(
                Function(k_l) New BurseLuna() With {.IdLuna = k_l.idluna, .An = k_l.an, .Luna = k_l.luna, .Copii = k_l.copii, .Operati = k_l.operati, .Total = k_l.total}).ToList()
            Return k_result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetBurseContextAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetBurseBanciAsync(k_idSubunitate As Integer, k_idLuna As Integer, ct As CancellationToken) As Task(Of IReadOnlyList(Of BurseBanca)) _
        Implements IBurseApi.GetBurseBanciAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}{BurseRoot}/banci?idsubunitate={k_idSubunitate.ToString(CultureInfo.InvariantCulture)}&idluna={k_idLuna.ToString(CultureInfo.InvariantCulture)}",
                Nothing, "citirea băncilor de burse", ct).ConfigureAwait(False)
            Dim k_wire As BrBanciWire = JsonSerializer.Deserialize(Of BrBanciWire)(k_resp, _json)
            Return If(k_wire Is Nothing OrElse k_wire.banci Is Nothing, New List(Of BurseBanca)(), k_wire.banci.Select(
                Function(k_b) New BurseBanca() With {
                    .IdBanca = k_b.idbanca, .Banca = If(k_b.banca, String.Empty), .IdPartener = k_b.idpartener, .Conventie = k_b.conventie, .Copii = k_b.copii,
                    .Operati = k_b.operati, .Neoperati = k_b.neoperati, .Total = k_b.total, .TotalNeoperat = k_b.total_neoperat}).ToList())
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetBurseBanciAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetBurseBeneficiariAsync(k_idSubunitate As Integer, k_idLuna As Integer, k_idBanca As Integer, ct As CancellationToken) As Task(Of BurseBeneficiari) _
        Implements IBurseApi.GetBurseBeneficiariAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}{BurseRoot}/beneficiari?idsubunitate={k_idSubunitate.ToString(CultureInfo.InvariantCulture)}" &
                $"&idluna={k_idLuna.ToString(CultureInfo.InvariantCulture)}&idbanca={k_idBanca.ToString(CultureInfo.InvariantCulture)}",
                Nothing, "citirea beneficiarilor de burse", ct).ConfigureAwait(False)
            Dim k_wire As BrBeneficiariWire = JsonSerializer.Deserialize(Of BrBeneficiariWire)(k_resp, _json)
            If k_wire Is Nothing Then Return New BurseBeneficiari()
            Return New BurseBeneficiari() With {
                .Total = k_wire.total, .TotalNeoperat = k_wire.total_neoperat,
                .Randuri = If(k_wire.beneficiari, New List(Of BrBeneficiarWire)()).Select(
                    Function(k_r) New BurseBeneficiar() With {
                        .IdBursa = k_r.idbursa, .NrCrt = k_r.nrcrt, .Titular = If(k_r.titular, String.Empty), .Copil = If(k_r.copil, String.Empty),
                        .Cnp = If(k_r.cnp, String.Empty), .Iban = If(k_r.iban, String.Empty), .Suma = k_r.suma, .Explicatie = If(k_r.explicatie, String.Empty),
                        .Operat = k_r.operat, .NrOp = k_r.nrop}).ToList()}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetBurseBeneficiariAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function ImportaBurseAsync(k_cerere As BurseImportCerere, ct As CancellationToken) As Task(Of BurseImportRezultat) _
        Implements IBurseApi.ImportaBurseAsync
        Try
            ArgumentNullException.ThrowIfNull(k_cerere)
            Dim k_body As New BrImportRequest() With {
                .idsubunitate = k_cerere.IdSubunitate, .an = k_cerere.An, .luna = k_cerere.Luna,
                .foi = k_cerere.Foi.Select(Function(k_f) New BrFoaieRequest() With {
                    .foaie = k_f.Foaie, .idbanca = k_f.IdBanca, .banca = k_f.Banca, .idpartener = k_f.IdPartener, .conventie = k_f.Conventie,
                    .randuri = k_f.Randuri.Select(Function(k_r) New BrRandRequest() With {
                        .rand = k_r.Rand, .nrcrt = k_r.NrCrt, .copil = k_r.Copil, .titular = k_r.Titular, .cnp = k_r.Cnp, .iban = k_r.Iban,
                        .suma = k_r.Suma, .explicatie = k_r.Explicatie}).ToList()}).ToList()}
            EnsureConfigured()
            Using k_message As New HttpRequestMessage(HttpMethod.Post, $"{AvacontRoot}{BurseRoot}/import")
                k_message.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
                k_message.Content = New StringContent(JsonSerializer.Serialize(k_body, _json), Encoding.UTF8, "application/json")
                Using k_response As HttpResponseMessage = Await _http.SendAsync(k_message, ct).ConfigureAwait(False)
                    Dim k_text As String = Await k_response.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                    Dim k_status As Integer = CInt(k_response.StatusCode)
                    If Not k_response.IsSuccessStatusCode Then
                        ' A 400 with rows: the file has wrong rows and nothing was written.
                        If k_status = 400 Then
                            Dim k_refuz As BrRefuzWire = TryParseRefuz(k_text)
                            If k_refuz IsNot Nothing AndAlso k_refuz.erori IsNot Nothing AndAlso k_refuz.erori.Count > 0 Then
                                Throw New BurseImportRefuzatException(If(k_refuz.error, String.Empty), k_refuz.erori.Select(
                                    Function(k_e) New BurseImportEroareRand() With {
                                        .Foaie = If(k_e.foaie, String.Empty), .Rand = k_e.rand, .Camp = If(k_e.camp, String.Empty),
                                        .Valoare = If(k_e.valoare, String.Empty), .Motiv = If(k_e.motiv, String.Empty)}).ToList())
                            End If
                        End If
                        Throw BuildApiException(k_text, "importul burselor", k_status)
                    End If
                    Dim k_wire As BrImportWire = JsonSerializer.Deserialize(Of BrImportWire)(k_text, _json)
                    If k_wire Is Nothing Then Throw New ApiException("Serverul nu a trimis rezultatul importului.")
                    Return New BurseImportRezultat() With {
                        .IdLuna = k_wire.idluna, .LunaNoua = k_wire.luna_noua, .Noi = k_wire.noi, .Deja = k_wire.deja, .Zero = k_wire.zero,
                        .Foi = If(k_wire.foi, New List(Of BrFoaieRezultatWire)()).Select(
                            Function(k_f) New BurseImportFoaieRezultat() With {
                                .Foaie = If(k_f.foaie, String.Empty), .IdBanca = k_f.idbanca, .Banca = If(k_f.banca, String.Empty), .Noi = k_f.noi, .Deja = k_f.deja,
                                .Zero = k_f.zero, .TotalNoi = k_f.total_noi}).ToList()}
                End Using
            End Using
        Catch ex As ApiException
            Throw
        Catch ex As BurseImportRefuzatException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.ImportaBurseAsync", ex)
            Throw
        End Try
    End Function

    ' The body of a refusal as {error, erori}; Nothing when it is not that (the caller falls back to the plain message).
    Private Shared Function TryParseRefuz(k_text As String) As BrRefuzWire
        Try
            Return JsonSerializer.Deserialize(Of BrRefuzWire)(k_text, _json)
        Catch ex As JsonException
            GlobalErrorLog.Write("ApiClient.TryParseRefuz", ex)
            Return Nothing
        End Try
    End Function

End Class
