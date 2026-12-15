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

' Slice DISP-05 - the budget credit orders. Wire field names exactly as routes/avacont/introducere_date/dispozitii/.
Partial Public Class ApiClient
    Implements IDispozitiiApi

    Private Const DispozitiiRoot As String = AvacontRoot & "/dispozitii"

    Private NotInheritable Class DispSubunitateWire
        Public Property idsubunitate As Integer
        Public Property denumire As String
        Public Property ccb As String
    End Class

    Private NotInheritable Class DispTitluNomWire
        Public Property titlu As String
        Public Property denumire As String
    End Class

    Private NotInheritable Class DispClsfWire
        Public Property idclsf As Integer
        Public Property clsf As String
        Public Property capitol As String
        Public Property titlu As String
        Public Property denumire As String
    End Class

    Private NotInheritable Class DispContextResponse
        Public Property subunitate As DispSubunitateWire
        Public Property capitole As List(Of String)
        Public Property titluri As List(Of DispTitluNomWire)
        Public Property clasificatii As List(Of DispClsfWire)
    End Class

    Private NotInheritable Class DispRandWire
        Public Property iddisp As Integer
        Public Property numar As String
        Public Property data As String
        Public Property cap As String
        Public Property ccb As String
        Public Property suma As Decimal
        Public Property titluri As Integer
        Public Property legate As Integer
    End Class

    Private NotInheritable Class DispListaResponse
        Public Property dispozitii As List(Of DispRandWire)
    End Class

    Private NotInheritable Class DispExtrasWire
        Public Property idfxe As Integer
        Public Property nrdoc As String
        Public Property data As String
        Public Property suma As Decimal
    End Class

    Private NotInheritable Class DispLinieWire
        Public Property idlinie As Integer?
        Public Property idclsf As Integer?
        ' Read only: the server takes the text and the name from the classification.
        Public Property clsf As String
        Public Property denumire As String
        Public Property valoare As Decimal
        Public Property explicatie As String
    End Class

    Private NotInheritable Class DispTitluWire
        Public Property idtitlu As Integer?
        Public Property titlu As String
        ' Read only.
        Public Property denumire As String
        Public Property suma As Decimal
        Public Property explicatie As String
        Public Property extras As DispExtrasWire
        Public Property linii As List(Of DispLinieWire)
    End Class

    Private NotInheritable Class DispWire
        Public Property iddisp As Integer?
        Public Property idsubunitate As Integer
        Public Property numar As String
        Public Property data As String
        Public Property cap As String
        ' Read only.
        Public Property ccb As String
        Public Property titluri As List(Of DispTitluWire)
    End Class

    Private NotInheritable Class DispResponse
        Public Property dispozitie As DispWire
    End Class

    Private NotInheritable Class DispLinieExtrasWire
        Public Property idfxe As Integer
        Public Property nrdoc As String
        Public Property numar As String
        Public Property data As String
        Public Property titlu As String
        Public Property cont As String
        Public Property suma As Decimal?
        Public Property idsubunitate As Integer?
        Public Property ccb As String
        Public Property iddisp As Integer?
        Public Property idtitlu As Integer?
        Public Property datadisp As String
        Public Property mesaj As String
    End Class

    Private NotInheritable Class DispNouaTitluWire
        Public Property titlu As String
        Public Property suma As Decimal?
        Public Property idfxe As Integer
    End Class

    Private NotInheritable Class DispNouaWire
        Public Property numar As String
        Public Property data As String
        Public Property ccb As String
        Public Property idsubunitate As Integer
        Public Property titluri As List(Of DispNouaTitluWire)
    End Class

    Private NotInheritable Class DispLegareWire
        ' Missing in the answer of a save, which only comes from a database that has the tables.
        Public Property activ As Boolean?
        Public Property legate As List(Of DispLinieExtrasWire)
        Public Property de_confirmat As List(Of DispLinieExtrasWire)
        Public Property nepotrivite As List(Of DispLinieExtrasWire)
        Public Property fara_dispozitie As List(Of DispNouaWire)
    End Class

    Private NotInheritable Class DispSalvataResponse
        Public Property iddisp As Integer
        Public Property legare As DispLegareWire
    End Class

    Private NotInheritable Class DispLeagaRequest
        Public Property idtitlu As Integer
        Public Property idfxe As Integer
    End Class

    Private NotInheritable Class DispDezleagaRequest
        Public Property idtitlu As Integer
    End Class

    Public Async Function GetDispozitiiContextAsync(k_idSubunitate As Integer, k_ct As CancellationToken) As Task(Of DispozitiiContext) _
        Implements IDispozitiiApi.GetDispozitiiContextAsync
        Try
            Dim k_payload = Await DispozitiiAsync(Of DispContextResponse)(HttpMethod.Get,
                "/context?idsubunitate=" & k_idSubunitate.ToString(CultureInfo.InvariantCulture), Nothing, "citirea datelor pentru dispoziții", k_ct).ConfigureAwait(False)
            Dim k_sub = If(k_payload.subunitate, New DispSubunitateWire())
            Return New DispozitiiContext() With {
                .IdSubunitate = k_sub.idsubunitate, .Subunitate = If(k_sub.denumire, String.Empty), .Ccb = If(k_sub.ccb, String.Empty),
                .Capitole = If(k_payload.capitole, New List(Of String)()),
                .Titluri = If(k_payload.titluri, New List(Of DispTitluNomWire)()).Select(
                    Function(k_t) New DispozitieTitluNomenclator() With {.Titlu = If(k_t.titlu, String.Empty), .Denumire = If(k_t.denumire, String.Empty)}).ToList(),
                .Clasificatii = If(k_payload.clasificatii, New List(Of DispClsfWire)()).Select(
                    Function(k_c) New DispozitieClasificatie() With {
                        .IdClsf = k_c.idclsf, .Clsf = If(k_c.clsf, String.Empty), .Capitol = If(k_c.capitol, String.Empty),
                        .Titlu = If(k_c.titlu, String.Empty), .Denumire = If(k_c.denumire, String.Empty)}).ToList()}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetDispozitiiContextAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetDispozitiiAsync(k_idSubunitate As Integer, k_an As Integer, k_ct As CancellationToken) As Task(Of IReadOnlyList(Of DispozitieRand)) _
        Implements IDispozitiiApi.GetDispozitiiAsync
        Try
            Dim k_query As String = "?idsubunitate=" & k_idSubunitate.ToString(CultureInfo.InvariantCulture) &
                                    If(k_an > 0, "&an=" & k_an.ToString(CultureInfo.InvariantCulture), String.Empty)
            Dim k_payload = Await DispozitiiAsync(Of DispListaResponse)(HttpMethod.Get, k_query, Nothing, "citirea dispozițiilor bugetare", k_ct).ConfigureAwait(False)
            Return If(k_payload.dispozitii, New List(Of DispRandWire)()).Select(
                Function(k_r) New DispozitieRand() With {
                    .IdDisp = k_r.iddisp, .Numar = If(k_r.numar, String.Empty), .Data = DispDate(k_r.data), .Cap = If(k_r.cap, String.Empty),
                    .Ccb = If(k_r.ccb, String.Empty), .Suma = k_r.suma, .Titluri = k_r.titluri, .TitluriLegate = k_r.legate}).ToList()
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetDispozitiiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetDispozitieAsync(k_idDisp As Integer, k_ct As CancellationToken) As Task(Of Dispozitie) Implements IDispozitiiApi.GetDispozitieAsync
        Try
            Dim k_payload = Await DispozitiiAsync(Of DispResponse)(HttpMethod.Get, "/" & k_idDisp.ToString(CultureInfo.InvariantCulture), Nothing,
                                                                   "citirea dispoziției", k_ct).ConfigureAwait(False)
            If k_payload.dispozitie Is Nothing Then Throw New InvalidOperationException("Răspuns neașteptat: dispoziția lipsește.")
            Return ToDispozitie(k_payload.dispozitie)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetDispozitieAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SaveDispozitieAsync(k_dispozitie As Dispozitie, k_ct As CancellationToken) As Task(Of DispozitieSalvata) _
        Implements IDispozitiiApi.SaveDispozitieAsync
        Try
            ArgumentNullException.ThrowIfNull(k_dispozitie)
            Dim k_payload = Await DispozitiiAsync(Of DispSalvataResponse)(HttpMethod.Post, "/salveaza", ToWire(k_dispozitie), "salvarea dispoziției", k_ct).ConfigureAwait(False)
            Return New DispozitieSalvata() With {.IdDisp = k_payload.iddisp, .Legare = ToLegare(k_payload.legare)}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SaveDispozitieAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function DeleteDispozitieAsync(k_idDisp As Integer, k_ct As CancellationToken) As Task Implements IDispozitiiApi.DeleteDispozitieAsync
        Try
            Await SendNomenclatoareAsync(HttpMethod.Delete, DispozitiiRoot & "/" & k_idDisp.ToString(CultureInfo.InvariantCulture), Nothing,
                                         "ștergerea dispoziției", k_ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.DeleteDispozitieAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetDispozitiiExtraseAsync(k_ct As CancellationToken) As Task(Of DispozitiiLegare) Implements IDispozitiiApi.GetDispozitiiExtraseAsync
        Try
            Return ToLegare(Await DispozitiiAsync(Of DispLegareWire)(HttpMethod.Get, "/extrase", Nothing, "citirea liniilor de extras", k_ct).ConfigureAwait(False))
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetDispozitiiExtraseAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function VerificaDispozitiiExtraseAsync(k_ct As CancellationToken) As Task(Of DispozitiiLegare) Implements IDispozitiiApi.VerificaDispozitiiExtraseAsync
        Try
            Return ToLegare(Await DispozitiiAsync(Of DispLegareWire)(HttpMethod.Post, "/extrase/verifica", Nothing, "legarea dispozițiilor de extras", k_ct).ConfigureAwait(False))
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.VerificaDispozitiiExtraseAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function LeagaDispozitieExtrasAsync(k_idTitlu As Integer, k_idFxe As Integer, k_ct As CancellationToken) As Task _
        Implements IDispozitiiApi.LeagaDispozitieExtrasAsync
        Try
            Await SendNomenclatoareAsync(HttpMethod.Post, DispozitiiRoot & "/extrase/leaga", New DispLeagaRequest() With {.idtitlu = k_idTitlu, .idfxe = k_idFxe},
                                         "legarea liniei de extras", k_ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.LeagaDispozitieExtrasAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function DezleagaDispozitieExtrasAsync(k_idTitlu As Integer, k_ct As CancellationToken) As Task Implements IDispozitiiApi.DezleagaDispozitieExtrasAsync
        Try
            Await SendNomenclatoareAsync(HttpMethod.Post, DispozitiiRoot & "/extrase/dezleaga", New DispDezleagaRequest() With {.idtitlu = k_idTitlu},
                                         "dezlegarea liniei de extras", k_ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.DezleagaDispozitieExtrasAsync", ex)
            Throw
        End Try
    End Function

    ' Reached only through the wrapped methods above.
    Private Async Function DispozitiiAsync(Of TAnswer As Class)(k_method As HttpMethod, k_path As String, k_body As Object, k_action As String,
                                                                k_ct As CancellationToken) As Task(Of TAnswer)
        Dim k_resp As String = Await SendNomenclatoareAsync(k_method, DispozitiiRoot & k_path, k_body, k_action, k_ct).ConfigureAwait(False)
        Dim k_answer As TAnswer = JsonSerializer.Deserialize(Of TAnswer)(k_resp, _json)
        ' A 2xx with no object is never read as an empty answer.
        If k_answer Is Nothing Then Throw New InvalidOperationException("Răspuns neașteptat (corp JSON gol) la " & k_action & ".")
        Return k_answer
    End Function

    ' Pure mapping, reached only through the wrapped methods above.
    Private Shared Function DispDate(k_text As String) As Date?
        Dim k_date As Date
        If Date.TryParseExact(k_text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, k_date) Then Return k_date
        Return Nothing
    End Function

    Private Shared Function ToDispozitie(k_w As DispWire) As Dispozitie
        Dim k_date As Date? = DispDate(k_w.data)
        If Not k_date.HasValue Then Throw New InvalidOperationException("Răspuns neașteptat: dispoziția nu are dată.")
        Return New Dispozitie() With {
            .IdDisp = If(k_w.iddisp, 0), .IdSubunitate = k_w.idsubunitate, .Numar = If(k_w.numar, String.Empty), .Data = k_date.Value,
            .Cap = If(k_w.cap, String.Empty), .Ccb = If(k_w.ccb, String.Empty),
            .Titluri = If(k_w.titluri, New List(Of DispTitluWire)()).Select(
                Function(k_t) New DispozitieTitlu() With {
                    .IdTitlu = If(k_t.idtitlu, 0), .Titlu = If(k_t.titlu, String.Empty), .Denumire = If(k_t.denumire, String.Empty), .Suma = k_t.suma,
                    .Explicatie = If(k_t.explicatie, String.Empty),
                    .Extras = If(k_t.extras Is Nothing, Nothing, New DispozitieExtras() With {
                        .IdFxe = k_t.extras.idfxe, .NrDoc = If(k_t.extras.nrdoc, String.Empty), .Data = DispDate(k_t.extras.data), .Suma = k_t.extras.suma}),
                    .Linii = If(k_t.linii, New List(Of DispLinieWire)()).Select(
                        Function(k_l) New DispozitieLinie() With {
                            .IdLinie = If(k_l.idlinie, 0), .IdClsf = If(k_l.idclsf, 0), .Clsf = If(k_l.clsf, String.Empty),
                            .Denumire = If(k_l.denumire, String.Empty), .Valoare = k_l.valoare, .Explicatie = If(k_l.explicatie, String.Empty)}).ToList()}).ToList()}
    End Function

    Private Shared Function ToWire(k_d As Dispozitie) As DispWire
        Return New DispWire() With {
            .iddisp = If(k_d.IdDisp > 0, CType(k_d.IdDisp, Integer?), Nothing), .idsubunitate = k_d.IdSubunitate, .numar = k_d.Numar,
            .data = k_d.Data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), .cap = k_d.Cap,
            .titluri = k_d.Titluri.Select(
                Function(k_t) New DispTitluWire() With {
                    .idtitlu = If(k_t.IdTitlu > 0, CType(k_t.IdTitlu, Integer?), Nothing), .titlu = k_t.Titlu, .explicatie = k_t.Explicatie,
                    .linii = k_t.Linii.Select(
                        Function(k_l) New DispLinieWire() With {
                            .idlinie = If(k_l.IdLinie > 0, CType(k_l.IdLinie, Integer?), Nothing),
                            .idclsf = If(k_l.IdClsf > 0, CType(k_l.IdClsf, Integer?), Nothing),
                            .valoare = k_l.Valoare, .explicatie = k_l.Explicatie}).ToList()}).ToList()}
    End Function

    Private Shared Function ToLegare(k_w As DispLegareWire) As DispozitiiLegare
        If k_w Is Nothing Then Throw New InvalidOperationException("Răspuns neașteptat: lipsește rezultatul legării de extras.")
        Return New DispozitiiLegare() With {
            .Activ = k_w.activ.GetValueOrDefault(True),
            .Legate = ToLiniiExtras(k_w.legate), .DeConfirmat = ToLiniiExtras(k_w.de_confirmat), .Nepotrivite = ToLiniiExtras(k_w.nepotrivite),
            .FaraDispozitie = If(k_w.fara_dispozitie, New List(Of DispNouaWire)()).Select(
                Function(k_n) New DispozitieNoua() With {
                    .Numar = If(k_n.numar, String.Empty), .Data = DispDate(k_n.data), .Ccb = If(k_n.ccb, String.Empty), .IdSubunitate = k_n.idsubunitate,
                    .Titluri = If(k_n.titluri, New List(Of DispNouaTitluWire)()).Select(
                        Function(k_t) New DispozitieNouaTitlu() With {.Titlu = If(k_t.titlu, String.Empty), .Suma = k_t.suma, .IdFxe = k_t.idfxe}).ToList()}).ToList()}
    End Function

    Private Shared Function ToLiniiExtras(k_rows As List(Of DispLinieExtrasWire)) As IReadOnlyList(Of DispozitieLinieExtras)
        Return If(k_rows, New List(Of DispLinieExtrasWire)()).Select(
            Function(k_l) New DispozitieLinieExtras() With {
                .IdFxe = k_l.idfxe, .NrDoc = If(k_l.nrdoc, String.Empty), .Numar = If(k_l.numar, String.Empty), .Data = DispDate(k_l.data),
                .Titlu = If(k_l.titlu, String.Empty), .Cont = If(k_l.cont, String.Empty), .Suma = k_l.suma, .IdSubunitate = If(k_l.idsubunitate, 0),
                .Ccb = If(k_l.ccb, String.Empty), .IdDisp = If(k_l.iddisp, 0), .IdTitlu = If(k_l.idtitlu, 0), .DataDispozitie = DispDate(k_l.datadisp),
                .Mesaj = If(k_l.mesaj, String.Empty)}).ToList()
    End Function

End Class
