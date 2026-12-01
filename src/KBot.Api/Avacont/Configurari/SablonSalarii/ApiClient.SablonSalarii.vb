Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Net.Http
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Slice AV01-15 - the salary templates. Wire field names exactly as routes/avacont/configurari/sablon_salarii/sablon_salarii.py.
Partial Public Class ApiClient
    Implements ISablonSalariiApi

    Private NotInheritable Class SalLinieWire
        Public Property idl As Integer?
        Public Property ref As Integer
        Public Property refva As Integer?
        Public Property tip As String
        Public Property explicatie As String
        Public Property contdebit As Integer
        Public Property contcredit As Integer
        Public Property idpartdebit As Integer?
        Public Property idpartcredit As Integer?
        Public Property estecm As Boolean
    End Class

    ' The server's GET names the VA line a line pays "idlva" (a database id); the window's POST names it "refva" (a ref).
    Private NotInheritable Class SalLinieReadWire
        Public Property idl As Integer?
        Public Property idlva As Integer?
        Public Property tip As String
        Public Property explicatie As String
        Public Property contdebit As Integer
        Public Property contcredit As Integer
        Public Property idpartdebit As Integer?
        Public Property idpartcredit As Integer?
        Public Property estecm As Boolean
    End Class

    Private NotInheritable Class SalArticolReadWire
        Public Property ids As Integer?
        Public Property idsubunitate As Integer
        Public Property clasificatie As String
        Public Property explicatie As String
        Public Property contdebit As Integer
        Public Property contcredit As Integer
        Public Property idpartdebit As Integer?
        Public Property idpartcredit As Integer?
        Public Property linii As List(Of SalLinieReadWire)
    End Class

    Private NotInheritable Class SalArticolWire
        Public Property ids As Integer?
        Public Property idsubunitate As Integer
        Public Property clasificatie As String
        Public Property explicatie As String
        Public Property contdebit As Integer
        Public Property contcredit As Integer
        Public Property idpartdebit As Integer?
        Public Property idpartcredit As Integer?
        Public Property linii As List(Of SalLinieWire)
    End Class

    Private NotInheritable Class SalSubunitWire
        Public Property idsubunitate As Integer
        Public Property capitol As String
        Public Property sursasector As String
        Public Property denumire As String
        Public Property idunitate As Integer?
    End Class

    Private NotInheritable Class SalClsfWire
        Public Property ss As String
        Public Property articol As String
        Public Property alineat As String
    End Class

    Private NotInheritable Class SabloaneSalariiResponse
        Public Property articole As List(Of SalArticolReadWire)
        Public Property subunitati As List(Of SalSubunitWire)
        Public Property conturi As List(Of SablonContWire)
        Public Property parteneri As List(Of SablonPartenerWire)
        Public Property clase As List(Of ClasaContWire)
        Public Property clasificatii As List(Of SalClsfWire)
        Public Property nume_clsfe As List(Of SablonNumeWire)
    End Class

    Private NotInheritable Class SabloaneSalariiSaveRequest
        Public Property articole As List(Of SalArticolWire)
        Public Property sterse As List(Of Integer)
    End Class

    Public Async Function GetSabloaneSalariiAsync(ct As CancellationToken) As Task(Of SabloaneSalariiCatalog) _
        Implements ISablonSalariiApi.GetSabloaneSalariiAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}/sabloane-salarii", Nothing, "citirea șabloanelor de salarii", ct).ConfigureAwait(False)
            Dim k_payload As SabloaneSalariiResponse = JsonSerializer.Deserialize(Of SabloaneSalariiResponse)(k_resp, _json)
            If k_payload Is Nothing Then Return New SabloaneSalariiCatalog()
            Return New SabloaneSalariiCatalog() With {
                .Articole = If(k_payload.articole, New List(Of SalArticolReadWire)()).Select(AddressOf ToArticol).ToList(),
                .Subunitati = If(k_payload.subunitati, New List(Of SalSubunitWire)()).Select(
                    Function(k_s) New SablonSubunitInfo() With {
                        .IdSubunitate = k_s.idsubunitate, .Capitol = If(k_s.capitol, String.Empty),
                        .SursaSector = If(k_s.sursasector, String.Empty), .Denumire = If(k_s.denumire, String.Empty),
                        .IdUnitate = If(k_s.idunitate, 0)}).ToList(),
                .Conturi = If(k_payload.conturi, New List(Of SablonContWire)()).Select(
                    Function(k_c) New SablonContInfo() With {.Simbol = k_c.simbol, .Denumire = If(k_c.denumire, String.Empty)}).ToList(),
                .Parteneri = If(k_payload.parteneri, New List(Of SablonPartenerWire)()).Select(
                    Function(k_p) New SablonPartenerInfo() With {
                        .IdPartener = k_p.idpartener, .Cod = If(k_p.cod, String.Empty), .Denumire = If(k_p.denumire, String.Empty),
                        .IdUnitate = If(k_p.idunitate, 0), .SursaSector = If(k_p.sursasector, String.Empty)}).ToList(),
                .Clase = If(k_payload.clase, New List(Of ClasaContWire)()).Select(
                    Function(k_c) New ClasaCont() With {.Clasa = k_c.clasa, .Denumire = If(k_c.denumire, String.Empty)}).ToList(),
                .Clasificatii = If(k_payload.clasificatii, New List(Of SalClsfWire)()).Select(
                    Function(k_c) New SablonSalariiClsfInfo() With {
                        .SursaSector = If(k_c.ss, String.Empty), .Articol = If(k_c.articol, String.Empty), .Alineat = If(k_c.alineat, String.Empty)}).ToList(),
                .NumeClsfE = If(k_payload.nume_clsfe, New List(Of SablonNumeWire)()).
                    Where(Function(k_n) Not String.IsNullOrEmpty(k_n.cod)).
                    GroupBy(Function(k_n) k_n.cod, StringComparer.Ordinal).
                    ToDictionary(Function(k_g) k_g.Key, Function(k_g) If(k_g.First().denumire, String.Empty), StringComparer.Ordinal)}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetSabloaneSalariiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SaveSabloaneSalariiAsync(k_articole As IReadOnlyList(Of SablonSalariiArticolInfo), k_sterse As IReadOnlyList(Of Integer), ct As CancellationToken) As Task _
        Implements ISablonSalariiApi.SaveSabloaneSalariiAsync
        Try
            ArgumentNullException.ThrowIfNull(k_articole)
            ArgumentNullException.ThrowIfNull(k_sterse)
            Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{AvacontRoot}/sabloane-salarii",
                New SabloaneSalariiSaveRequest() With {
                    .articole = k_articole.Select(AddressOf ToArticolWire).ToList(),
                    .sterse = k_sterse.ToList()},
                "salvarea șabloanelor de salarii", ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SaveSabloaneSalariiAsync", ex)
            Throw
        End Try
    End Function

    ' Pure mapping, reached only through the two wrapped methods above. The server names the VA line a line pays by database id; the Ref of a
    ' saved line IS its id, so the VA of a line read from the server is the Ref of the line it names.
    Private Shared Function ToArticol(k_w As SalArticolReadWire) As SablonSalariiArticolInfo
        Return New SablonSalariiArticolInfo() With {
            .IDS = If(k_w.ids, 0), .IdSubunitate = k_w.idsubunitate, .Clasificatie = If(k_w.clasificatie, String.Empty),
            .Explicatie = If(k_w.explicatie, String.Empty), .ContDebit = k_w.contdebit, .ContCredit = k_w.contcredit,
            .IdPartDebit = k_w.idpartdebit, .IdPartCredit = k_w.idpartcredit,
            .Linii = If(k_w.linii, New List(Of SalLinieReadWire)()).Select(
                Function(k_l) New SablonSalariiLinieInfo() With {
                    .IDL = If(k_l.idl, 0), .Ref = If(k_l.idl, 0), .RefVA = If(k_l.idlva, 0),
                    .Tip = If(k_l.tip, SablonSalariiTipuri.Retinere), .Explicatie = If(k_l.explicatie, String.Empty),
                    .ContDebit = k_l.contdebit, .ContCredit = k_l.contcredit,
                    .IdPartDebit = k_l.idpartdebit, .IdPartCredit = k_l.idpartcredit,
                    .EsteCM = k_l.estecm}).ToList()}
    End Function

    Private Shared Function ToArticolWire(k_a As SablonSalariiArticolInfo) As SalArticolWire
        Return New SalArticolWire() With {
            .ids = If(k_a.IDS > 0, CType(k_a.IDS, Integer?), Nothing), .idsubunitate = k_a.IdSubunitate,
            .clasificatie = k_a.Clasificatie, .explicatie = k_a.Explicatie, .contdebit = k_a.ContDebit, .contcredit = k_a.ContCredit,
            .idpartdebit = k_a.IdPartDebit, .idpartcredit = k_a.IdPartCredit,
            .linii = k_a.Linii.Select(
                Function(k_l) New SalLinieWire() With {
                    .idl = If(k_l.IDL > 0, CType(k_l.IDL, Integer?), Nothing), .ref = k_l.Ref,
                    .refva = If(k_l.RefVA <> 0, CType(k_l.RefVA, Integer?), Nothing),
                    .tip = k_l.Tip, .explicatie = k_l.Explicatie, .contdebit = k_l.ContDebit, .contcredit = k_l.ContCredit,
                    .idpartdebit = k_l.IdPartDebit, .idpartcredit = k_l.IdPartCredit,
                    .estecm = k_l.EsteCM}).ToList()}
    End Function

End Class
