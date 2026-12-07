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

' Slices AV20-09 / AV20-10 - the save of the scholarships and taking beneficiaries out of their operations. Wire field names exactly as
' routes/avacont/introducere_date/burse/burse_salvare.py. The notes, partners, classifications and accounts come from the routes of «Facturi si plati».
Partial Public Class ApiClient

    Private Const BurseIso As String = "yyyy-MM-dd"

    Private NotInheritable Class BrEvidentaRequest
        Public Property idbursa As Integer?
        Public Property numarnc As Integer
        Public Property idnota As Integer?
        Public Property nota_noua As Boolean?
        Public Property data As String
        Public Property numar As String
    End Class

    Private NotInheritable Class BrPlataRequest
        Public Property idbursa As Integer?
        Public Property numarnc As Integer
        Public Property idnota As Integer?
        Public Property nota_noua As Boolean?
        Public Property data As String
        Public Property explicatie As String
        Public Property codang As String
        Public Property codind As String
    End Class

    Private NotInheritable Class BrSalveazaRequest
        Public Property idsubunitate As Integer
        Public Property an As Integer
        Public Property idluna As Integer
        Public Property idbanca As Integer
        Public Property ids As List(Of Integer)
        Public Property op_pe_beneficiar As Boolean
        Public Property operatii_pe_beneficiar As Boolean
        Public Property idclsf As Integer
        Public Property idsablone As Integer
        Public Property idsablonp As Integer
        Public Property idpartener As Integer?
        Public Property idcont As Integer?
        Public Property idlegind As Integer?
        Public Property evidente As List(Of BrEvidentaRequest)
        Public Property plati As List(Of BrPlataRequest)
        Public Property confirmari As List(Of String)
    End Class

    Private NotInheritable Class BrOrdinWire
        Public Property idop As Integer
        Public Property nrop As Integer
        Public Property idoper As Integer
    End Class

    Private NotInheritable Class BrSalveazaWire
        Public Property numarnc As Integer
        Public Property note As List(Of Integer)
        Public Property an As Integer
        Public Property [mod] As String
        Public Property evidente As Integer
        Public Property plati As List(Of BrOrdinWire)
        Public Property valoare As Decimal
        Public Property parteneri_noi As Integer
    End Class

    Private NotInheritable Class BrConfirmareWire
        Public Property [error] As String
        Public Property reason As String
        Public Property confirmare As String
    End Class

    Private NotInheritable Class BrScoateRequest
        Public Property idsubunitate As Integer
        Public Property idluna As Integer
        Public Property idbanca As Integer
        Public Property ids As List(Of Integer)
    End Class

    Private NotInheritable Class BrScoateWire
        Public Property eliminate As Integer
        Public Property plati_sterse As Integer
        Public Property evidente_sterse As Integer
    End Class

    Public Function GetBurseSalvareContextAsync(k_idSubunitate As Integer, k_an As Integer, ct As CancellationToken) As Task(Of FacturiPlatiContext) _
        Implements IBurseApi.GetBurseSalvareContextAsync
        Return GetFacturiPlatiContextAsync(k_idSubunitate, k_an, ct)
    End Function

    Public Function GetBurseBancaAsync(k_idSubunitate As Integer, k_an As Integer, k_idPartener As Integer, k_idClsf As Integer, ct As CancellationToken) As Task(Of FacturiPartener) _
        Implements IBurseApi.GetBurseBancaAsync
        Return GetFacturiPartenerAsync(k_idSubunitate, k_an, k_idPartener, k_idClsf, ct)
    End Function

    Public Async Function SalveazaBurseAsync(k_cerere As BurseSalveazaCerere, ct As CancellationToken) As Task(Of BurseSalveazaRezultat) _
        Implements IBurseApi.SalveazaBurseAsync
        Try
            ArgumentNullException.ThrowIfNull(k_cerere)
            Dim k_body As New BrSalveazaRequest() With {
                .idsubunitate = k_cerere.IdSubunitate, .an = k_cerere.An, .idluna = k_cerere.IdLuna, .idbanca = k_cerere.IdBanca, .ids = k_cerere.Ids,
                .op_pe_beneficiar = k_cerere.OpPeBeneficiar, .operatii_pe_beneficiar = k_cerere.OperatiiPeBeneficiar, .idclsf = k_cerere.IdClsf,
                .idsablone = k_cerere.IdSablonE, .idsablonp = k_cerere.IdSablonP, .idpartener = k_cerere.IdPartener, .idcont = k_cerere.IdCont,
                .idlegind = k_cerere.IdLegInd, .confirmari = k_cerere.Confirmari,
                .evidente = k_cerere.Evidente.Select(Function(k_e) New BrEvidentaRequest() With {
                    .idbursa = k_e.IdBursa, .numarnc = k_e.NumarNC, .idnota = k_e.IdNota, .nota_noua = k_e.NotaNoua,
                    .data = k_e.Data.ToString(BurseIso, CultureInfo.InvariantCulture), .numar = k_e.Numar}).ToList(),
                .plati = k_cerere.Plati.Select(Function(k_p) New BrPlataRequest() With {
                    .idbursa = k_p.IdBursa, .numarnc = k_p.NumarNC, .idnota = k_p.IdNota, .nota_noua = k_p.NotaNoua,
                    .data = k_p.Data.ToString(BurseIso, CultureInfo.InvariantCulture), .explicatie = k_p.Explicatie, .codang = k_p.CodAng, .codind = k_p.CodInd}).ToList()}
            EnsureConfigured()
            Using k_message As New HttpRequestMessage(HttpMethod.Post, $"{AvacontRoot}{BurseRoot}/salveaza")
                k_message.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
                k_message.Content = New StringContent(JsonSerializer.Serialize(k_body, _json), Encoding.UTF8, "application/json")
                Using k_response As HttpResponseMessage = Await _http.SendAsync(k_message, ct).ConfigureAwait(False)
                    Dim k_text As String = Await k_response.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                    Dim k_status As Integer = CInt(k_response.StatusCode)
                    If Not k_response.IsSuccessStatusCode Then
                        ' A 409 CONFIRMARE: the server asks first and wrote nothing.
                        If k_status = 409 Then
                            Dim k_ask As BrConfirmareWire = TryParseConfirmare(k_text)
                            If k_ask IsNot Nothing AndAlso String.Equals(k_ask.reason, "CONFIRMARE", StringComparison.Ordinal) AndAlso Not String.IsNullOrEmpty(k_ask.confirmare) Then
                                Throw New BurseConfirmareException(If(k_ask.error, String.Empty), k_ask.confirmare)
                            End If
                        End If
                        Throw BuildApiException(k_text, "salvarea burselor", k_status)
                    End If
                    Dim k_wire As BrSalveazaWire = JsonSerializer.Deserialize(Of BrSalveazaWire)(k_text, _json)
                    If k_wire Is Nothing Then Throw New ApiException("Serverul nu a trimis rezultatul salvării burselor.")
                    Dim k_result As New BurseSalveazaRezultat() With {
                        .NumarNC = k_wire.numarnc, .An = k_wire.an, .ModDeLucru = If(k_wire.mod, String.Empty), .Evidente = k_wire.evidente, .Valoare = k_wire.valoare,
                        .ParteneriNoi = k_wire.parteneri_noi}
                    If k_wire.note IsNot Nothing Then k_result.Note.AddRange(k_wire.note)
                    If k_wire.plati IsNot Nothing Then
                        k_result.Plati.AddRange(k_wire.plati.Select(Function(k_o) New BurseOrdinSalvat() With {.IdOP = k_o.idop, .NrOP = k_o.nrop, .IdOper = k_o.idoper}))
                    End If
                    Return k_result
                End Using
            End Using
        Catch ex As ApiException
            Throw
        Catch ex As BurseConfirmareException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SalveazaBurseAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function ScoateBurseAsync(k_cerere As BurseScoateCerere, ct As CancellationToken) As Task(Of BurseScoateRezultat) _
        Implements IBurseApi.ScoateBurseAsync
        Try
            ArgumentNullException.ThrowIfNull(k_cerere)
            Dim k_body As New BrScoateRequest() With {.idsubunitate = k_cerere.IdSubunitate, .idluna = k_cerere.IdLuna, .idbanca = k_cerere.IdBanca, .ids = k_cerere.Ids}
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{AvacontRoot}{BurseRoot}/elimina", k_body, "scoaterea burselor din operații", ct).ConfigureAwait(False)
            Dim k_wire As BrScoateWire = JsonSerializer.Deserialize(Of BrScoateWire)(k_resp, _json)
            If k_wire Is Nothing Then Return New BurseScoateRezultat()
            Return New BurseScoateRezultat() With {.Eliminate = k_wire.eliminate, .PlatiSterse = k_wire.plati_sterse, .EvidenteSterse = k_wire.evidente_sterse}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.ScoateBurseAsync", ex)
            Throw
        End Try
    End Function

    ' The body of a 409 as {error, reason, confirmare}; Nothing when it is not that (the caller falls back to the plain message).
    Private Shared Function TryParseConfirmare(k_text As String) As BrConfirmareWire
        Try
            Return JsonSerializer.Deserialize(Of BrConfirmareWire)(k_text, _json)
        Catch ex As JsonException
            GlobalErrorLog.Write("ApiClient.TryParseConfirmare", ex)
            Return Nothing
        End Try
    End Function

End Class
