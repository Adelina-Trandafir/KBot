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

' Slice AV02-10 - the orders of payment. Wire field names exactly as routes/avacont/introducere_date/operatii/opuri.py (all lowercase).
Partial Public Class ApiClient
    Implements IOpuriApi

    Private NotInheritable Class OpuLinieWire
        Public Property idop As Integer
        Public Property nrop As Integer
        Public Property dataop As String
        Public Property idpartener As Integer?
        Public Property denpartener As String
        Public Property valoare As Decimal
        Public Property tip As String
        Public Property idopme As Integer?
        Public Property blocat As Boolean
    End Class

    Private NotInheritable Class OpuBancaResponse
        Public Property banca As String
        Public Property fara_coduribic As Boolean
    End Class

    Private NotInheritable Class OpuListaResponse
        Public Property opuri As List(Of OpuLinieWire)
        Public Property numarop As Integer
    End Class

    Private NotInheritable Class OpuAlocareWire
        Public Property idalocare As Integer
        Public Property idoper As Integer?
        Public Property numar As String
        Public Property data As String
        Public Property valoare As Decimal
        Public Property platit As Decimal
        Public Property limita As Decimal
        Public Property anterior As Boolean
    End Class

    Private NotInheritable Class OpuNeasociateWire
        Public Property curent As List(Of FpFacturaWire)
        Public Property anterior As List(Of FpFacturaWire)
    End Class

    Private NotInheritable Class OpuDetaliiResponse
        Public Property idop As Integer
        Public Property idoper As Integer?
        Public Property idopme As Integer?
        Public Property nrop As Integer
        Public Property dataop As String
        Public Property valoare As Decimal
        Public Property explicatie As String
        Public Property documente As String
        Public Property idpartener As Integer?
        Public Property denpartener As String
        Public Property cfpartener As String
        Public Property contbeneficiar As String
        Public Property bbic As String
        Public Property denunitate As String
        Public Property cfunitate As String
        Public Property contunitate As String
        Public Property pbic As String
        Public Property bancaplatitor As String
        Public Property bancabeneficiar As String
        Public Property codangajament As String
        Public Property codindicator As String
        Public Property codprogram As String
        Public Property blocat As Boolean
        Public Property motiv As String
        Public Property asociate As List(Of OpuAlocareWire)
        Public Property neasociate As OpuNeasociateWire
    End Class

    Public Async Function GetOpuriListaAsync(k_idSubunitate As Integer, k_an As Integer, ct As CancellationToken) As Task(Of OpuriLista) _
        Implements IOpuriApi.GetOpuriListaAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}/opuri/lista?{OpQuery(k_idSubunitate, k_an)}", Nothing, "citirea ordinelor de plată", ct).ConfigureAwait(False)
            Dim k_payload As OpuListaResponse = JsonSerializer.Deserialize(Of OpuListaResponse)(k_resp, _json)
            If k_payload Is Nothing Then Return New OpuriLista()
            Return New OpuriLista() With {
                .NumarOP = k_payload.numarop,
                .Opuri = If(k_payload.opuri, New List(Of OpuLinieWire)()).Select(
                    Function(k_o) New OpuriLinie() With {
                        .IdOP = k_o.idop, .NrOP = k_o.nrop, .DataOP = OpDate(k_o.dataop), .IdPartener = k_o.idpartener, .DenPartener = If(k_o.denpartener, String.Empty),
                        .Valoare = k_o.valoare, .Tip = If(String.IsNullOrEmpty(k_o.tip), "F", k_o.tip), .IdOPME = k_o.idopme, .Blocat = k_o.blocat}).ToList()}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetOpuriListaAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetOpuriDetaliiAsync(k_idSubunitate As Integer, k_an As Integer, k_idOP As Integer, ct As CancellationToken) As Task(Of OpuriDetalii) _
        Implements IOpuriApi.GetOpuriDetaliiAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}/opuri/{k_idOP.ToString(CultureInfo.InvariantCulture)}?{OpQuery(k_idSubunitate, k_an)}", Nothing,
                "citirea ordinului de plată", ct).ConfigureAwait(False)
            Dim k_p As OpuDetaliiResponse = JsonSerializer.Deserialize(Of OpuDetaliiResponse)(k_resp, _json)
            If k_p Is Nothing Then Return New OpuriDetalii()
            Return New OpuriDetalii() With {
                .IdOP = k_p.idop, .IdOper = k_p.idoper, .IdOPME = k_p.idopme, .NrOP = k_p.nrop, .DataOP = OpDate(k_p.dataop), .Valoare = k_p.valoare,
                .Explicatie = If(k_p.explicatie, String.Empty), .Documente = If(k_p.documente, String.Empty), .IdPartener = k_p.idpartener,
                .DenPartener = If(k_p.denpartener, String.Empty), .CFPartener = If(k_p.cfpartener, String.Empty), .ContBeneficiar = If(k_p.contbeneficiar, String.Empty),
                .BBic = If(k_p.bbic, String.Empty), .DenUnitate = If(k_p.denunitate, String.Empty), .CFUnitate = If(k_p.cfunitate, String.Empty),
                .ContUnitate = If(k_p.contunitate, String.Empty), .PBic = If(k_p.pbic, String.Empty), .CodAngajament = If(k_p.codangajament, String.Empty),
                .BancaPlatitor = If(k_p.bancaplatitor, String.Empty), .BancaBeneficiar = If(k_p.bancabeneficiar, String.Empty),
                .CodIndicator = If(k_p.codindicator, String.Empty), .CodProgram = If(k_p.codprogram, String.Empty), .Blocat = k_p.blocat,
                .Motiv = If(k_p.motiv, String.Empty),
                .Asociate = If(k_p.asociate, New List(Of OpuAlocareWire)()).Select(
                    Function(k_a) New OpuriAlocare() With {
                        .IdAlocare = k_a.idalocare, .IdOper = k_a.idoper, .Numar = If(k_a.numar, String.Empty), .Data = OpDate(k_a.data),
                        .Valoare = k_a.valoare, .Platit = k_a.platit, .Limita = k_a.limita, .Anterior = k_a.anterior}).ToList(),
                .NeasociateCurent = MapFpFacturi(k_p.neasociate?.curent), .NeasociateAnterior = MapFpFacturi(k_p.neasociate?.anterior)}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetOpuriDetaliiAsync", ex)
            Throw
        End Try
    End Function

    Private NotInheritable Class OpuClasificatieWire
        Public Property idclsf As Integer
        Public Property clsf As String
        Public Property denumire As String
        Public Property iban As String
    End Class

    Private NotInheritable Class OpuClasificatiiResponse
        Public Property fara_sursacont As Boolean
        Public Property clasificatii As List(Of OpuClasificatieWire)
    End Class

    Private NotInheritable Class OpuAlocareRequest
        Public Property idoper As Integer
        Public Property platit As Decimal
    End Class

    Private NotInheritable Class OpuSalveazaRequest
        Public Property idsubunitate As Integer
        Public Property an As Integer
        Public Property idpartener As Integer
        Public Property dataop As String
        Public Property explicatie As String
        Public Property codprogram As String
        Public Property idcont As Integer?
        Public Property idclsf As Integer?
        Public Property idleg As Integer?
        Public Property valoare As Decimal?
        Public Property numarop As Integer?
        Public Property confirmari As List(Of String)
        Public Property alocari As List(Of OpuAlocareRequest)
    End Class

    Private NotInheritable Class OpuSalveazaResponse
        Public Property idop As Integer
        Public Property nrop As Integer
        Public Property valoare As Decimal
    End Class

    Public Async Function GetOpuriClasificatiiAsync(k_idSubunitate As Integer, ct As CancellationToken) As Task(Of OpuriClasificatii) _
        Implements IOpuriApi.GetOpuriClasificatiiAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}/opuri/clasificatii?idsubunitate={k_idSubunitate.ToString(CultureInfo.InvariantCulture)}", Nothing,
                "citirea clasificațiilor ordinelor de plată", ct).ConfigureAwait(False)
            Dim k_p As OpuClasificatiiResponse = JsonSerializer.Deserialize(Of OpuClasificatiiResponse)(k_resp, _json)
            If k_p Is Nothing Then Return New OpuriClasificatii()
            Return New OpuriClasificatii() With {
                .FaraSursaCont = k_p.fara_sursacont,
                .Clasificatii = If(k_p.clasificatii, New List(Of OpuClasificatieWire)()).Select(
                    Function(k_c) New OpuriClasificatie() With {
                        .IdClsf = k_c.idclsf, .Clsf = If(k_c.clsf, String.Empty), .Denumire = If(k_c.denumire, String.Empty), .Iban = If(k_c.iban, String.Empty)}).ToList()}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetOpuriClasificatiiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetOpuriBancaAsync(k_iban As String, ct As CancellationToken) As Task(Of String) _
        Implements IOpuriApi.GetOpuriBancaAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}/opuri/banca?iban={Uri.EscapeDataString(If(k_iban, String.Empty))}", Nothing,
                "citirea băncii", ct).ConfigureAwait(False)
            Dim k_p As OpuBancaResponse = JsonSerializer.Deserialize(Of OpuBancaResponse)(k_resp, _json)
            Return If(k_p Is Nothing OrElse k_p.banca Is Nothing, String.Empty, k_p.banca)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetOpuriBancaAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SalveazaOpAsync(k_cerere As OpuriCerere, ct As CancellationToken) As Task(Of OpuriRezultat) _
        Implements IOpuriApi.SalveazaOpAsync
        Try
            ArgumentNullException.ThrowIfNull(k_cerere)
            Dim k_body As New OpuSalveazaRequest() With {
                .idsubunitate = k_cerere.IdSubunitate, .an = k_cerere.An, .idpartener = k_cerere.IdPartener,
                .dataop = k_cerere.DataOP.ToString(OpIso, CultureInfo.InvariantCulture), .explicatie = k_cerere.Explicatie, .codprogram = k_cerere.CodProgram,
                .idcont = k_cerere.IdCont, .idclsf = k_cerere.IdClsf, .idleg = k_cerere.IdLegInd, .valoare = k_cerere.Valoare, .numarop = k_cerere.NumarOP,
                .confirmari = k_cerere.Confirmari.ToList(),
                .alocari = k_cerere.Alocari.Select(Function(k_a) New OpuAlocareRequest() With {.idoper = k_a.IdOper, .platit = k_a.Platit}).ToList()}
            Dim k_url As String = $"{AvacontRoot}/opuri"
            Dim k_method As HttpMethod = HttpMethod.Post
            If k_cerere.IdOP.HasValue Then
                k_url &= "/" & k_cerere.IdOP.Value.ToString(CultureInfo.InvariantCulture)
                k_method = HttpMethod.Put
            End If
            Dim k_resp As String = Await SendNomenclatoareAsync(k_method, k_url, k_body, "salvarea ordinului de plată", ct).ConfigureAwait(False)
            Dim k_p As OpuSalveazaResponse = JsonSerializer.Deserialize(Of OpuSalveazaResponse)(k_resp, _json)
            If k_p Is Nothing Then Return New OpuriRezultat()
            Return New OpuriRezultat() With {.IdOP = k_p.idop, .NrOP = k_p.nrop, .Valoare = k_p.valoare}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SalveazaOpAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function StergeOpAsync(k_idSubunitate As Integer, k_an As Integer, k_idOP As Integer, ct As CancellationToken) As Task _
        Implements IOpuriApi.StergeOpAsync
        Try
            Await SendNomenclatoareAsync(HttpMethod.Delete, $"{AvacontRoot}/opuri/{k_idOP.ToString(CultureInfo.InvariantCulture)}?{OpQuery(k_idSubunitate, k_an)}", Nothing,
                                         "ștergerea ordinului de plată", ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.StergeOpAsync", ex)
            Throw
        End Try
    End Function

    Private NotInheritable Class OpuTiparireResponse
        Public Property nrop As Integer
        Public Property valoare As Decimal
        Public Property dataop As String
        Public Property explicatie As String
        Public Property denunitate As String
        Public Property cfunitate As String
        Public Property adresa As String
        Public Property contunitate As String
        Public Property pbic As String
        Public Property bancaplatitor As String
        Public Property denpartener As String
        Public Property cfpartener As String
        Public Property contbeneficiar As String
        Public Property bbic As String
        Public Property bancabeneficiar As String
        Public Property codangajament As String
        Public Property codindicator As String
        Public Property codprogram As String
        Public Property fara_coduribic As Boolean
    End Class

    Public Async Function GetOpuriTiparireAsync(k_idSubunitate As Integer, k_idOP As Integer, ct As CancellationToken) As Task(Of OpuriTiparire) _
        Implements IOpuriApi.GetOpuriTiparireAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}/opuri/{k_idOP.ToString(CultureInfo.InvariantCulture)}/tiparire?idsubunitate={k_idSubunitate.ToString(CultureInfo.InvariantCulture)}", Nothing,
                "citirea datelor ordinului de plată", ct).ConfigureAwait(False)
            Dim k_p As OpuTiparireResponse = JsonSerializer.Deserialize(Of OpuTiparireResponse)(k_resp, _json)
            If k_p Is Nothing Then Return New OpuriTiparire()
            Return New OpuriTiparire() With {
                .NrOP = k_p.nrop, .Valoare = k_p.valoare, .DataOP = OpDate(k_p.dataop), .Explicatie = If(k_p.explicatie, String.Empty),
                .DenUnitate = If(k_p.denunitate, String.Empty), .CFUnitate = If(k_p.cfunitate, String.Empty), .Adresa = If(k_p.adresa, String.Empty),
                .ContUnitate = If(k_p.contunitate, String.Empty), .PBic = If(k_p.pbic, String.Empty), .BancaPlatitor = If(k_p.bancaplatitor, String.Empty),
                .DenPartener = If(k_p.denpartener, String.Empty), .CFPartener = If(k_p.cfpartener, String.Empty), .ContBeneficiar = If(k_p.contbeneficiar, String.Empty),
                .BBic = If(k_p.bbic, String.Empty), .BancaBeneficiar = If(k_p.bancabeneficiar, String.Empty), .CodAngajament = If(k_p.codangajament, String.Empty),
                .CodIndicator = If(k_p.codindicator, String.Empty), .CodProgram = If(k_p.codprogram, String.Empty), .FaraCoduriBic = k_p.fara_coduribic}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetOpuriTiparireAsync", ex)
            Throw
        End Try
    End Function

End Class
