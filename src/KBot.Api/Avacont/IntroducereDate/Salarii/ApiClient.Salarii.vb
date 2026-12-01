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

' Slice AV03-04 - the monthly pay roll. Wire field names exactly as routes/avacont/introducere_date/salarii/stat.py.
Partial Public Class ApiClient
    Implements ISalariiApi

    Private Const SalariiRoot As String = "/salarii"

    Private NotInheritable Class SrFormaWire
        Public Property clsff As String
        Public Property denumire As String
    End Class

    Private NotInheritable Class SrAntetWire
        Public Property idsalariih As Integer?
        Public Property idsubunitate As Integer
        Public Property clsff As String
        Public Property an As Integer
        Public Property luna As Integer
        Public Property explicatie As String
        Public Property zecimale As Integer
    End Class

    Private NotInheritable Class SrArboreWire
        Public Property idsalariih As Integer
        Public Property clsff As String
        Public Property formadenumire As String
        Public Property an As Integer
        Public Property luna As Integer
        Public Property explicatie As String
        Public Property zecimale As Integer
        Public Property ang As Decimal
        Public Property va As Decimal
        Public Property pc As Decimal
        Public Property pn As Decimal
        Public Property arepn As Boolean
        Public Property diferit As Boolean
        Public Property stare As String
        Public Property frunze As Dictionary(Of String, String)
    End Class

    Private NotInheritable Class SrContextWire
        Public Property forme As List(Of SrFormaWire)
        Public Property state As List(Of SrArboreWire)
    End Class

    Private NotInheritable Class SrRedenumireRequest
        Public Property idsalariih As Integer
        Public Property luna As Integer
        Public Property an As Integer
        Public Property explicatie As String
    End Class

    Private NotInheritable Class SrStergereRequest
        Public Property idsalariih As Integer
    End Class

    Private NotInheritable Class SrRandWire
        Public Property cheie As String
        Public Property fel As String
        Public Property explicatie As String
        Public Property contdebit As String
        Public Property contdebitden As String
        Public Property partdebit As String
        Public Property partdebitden As String
        Public Property contcredit As String
        Public Property contcreditden As String
        Public Property partcredit As String
        Public Property partcreditden As String
        Public Property cm As Boolean
        Public Property suma As Decimal?
        Public Property operatii As Integer
        Public Property inregistrat As Decimal?
        Public Property eroare As String
    End Class

    Private NotInheritable Class SrTotaluriWire
        Public Property va As Decimal
        Public Property plati As Decimal
        Public Property diferit As Boolean
    End Class

    Private NotInheritable Class SrArticolWire
        Public Property ids As Integer
        Public Property clasificatie As String
        Public Property explicatie As String
        Public Property eroare As String
        Public Property randuri As List(Of SrRandWire)
        Public Property totaluri As SrTotaluriWire
    End Class

    Private NotInheritable Class SrLasatWire
        Public Property clasificatie As String
        Public Property explicatie As String
        Public Property motiv As String
    End Class

    Private NotInheritable Class SrStatWire
        Public Property antet As SrAntetWire
        Public Property versiune As String
        Public Property articole As List(Of SrArticolWire)
        Public Property lasateafara As List(Of SrLasatWire)
    End Class

    Private NotInheritable Class SrSumaWire
        Public Property cheie As String
        Public Property suma As Decimal?
    End Class

    Private NotInheritable Class SrCalculRequest
        Public Property idsalariih As Integer?
        Public Property idsubunitate As Integer
        Public Property clsff As String
        Public Property an As Integer
        Public Property luna As Integer
        Public Property zecimale As Integer
        Public Property versiune As String
        Public Property randuri As List(Of SrSumaWire)
        Public Property modificat As SrSumaWire
    End Class

    Private NotInheritable Class SrCalculWire
        Public Property randuri As List(Of SrSumaWire)
        Public Property avertismente As List(Of String)
        Public Property totaluri As Dictionary(Of String, SrTotaluriWire)
        Public Property intrebare As String
        Public Property confirmari As List(Of String)
    End Class

    Private NotInheritable Class SrSalvareRequest
        Public Property idsalariih As Integer?
        Public Property idsubunitate As Integer
        Public Property clsff As String
        Public Property an As Integer
        Public Property luna As Integer
        Public Property zecimale As Integer
        Public Property explicatie As String
        Public Property versiune As String
        Public Property randuri As List(Of SrSumaWire)
        Public Property confirmari As List(Of String)
    End Class

    Private NotInheritable Class SrSalvareWire
        Public Property idsalariih As Integer
        Public Property operatii_modificate As Integer
        Public Property operatii_sterse As Integer
        Public Property mesaj As String
    End Class

    Public Async Function GetSalariiContextAsync(k_idSubunitate As Integer, k_an As Integer, ct As CancellationToken) As Task(Of SalariiContext) _
        Implements ISalariiApi.GetSalariiContextAsync
        Try
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}{SalariiRoot}/context?{OpQuery(k_idSubunitate, k_an)}", Nothing,
                "citirea datelor pentru salarii", ct).ConfigureAwait(False)
            Dim k_wire As SrContextWire = JsonSerializer.Deserialize(Of SrContextWire)(k_resp, _json)
            If k_wire Is Nothing Then Return New SalariiContext()
            ' The saved pay rolls of the answer carry no subunit: it is the one asked for.
            Return New SalariiContext() With {
                .Forme = If(k_wire.forme, New List(Of SrFormaWire)()).Select(
                    Function(k_f) New SalariiForma() With {.ClsfF = If(k_f.clsff, String.Empty), .Denumire = If(k_f.denumire, String.Empty)}).ToList(),
                .State = If(k_wire.state, New List(Of SrArboreWire)()).Select(Function(k_s) ToSalariiStatArbore(k_s, k_idSubunitate)).ToList()}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetSalariiContextAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetStatSalariiAsync(k_antet As SalariiAntet, ct As CancellationToken) As Task(Of SalariiStat) _
        Implements ISalariiApi.GetStatSalariiAsync
        Try
            ArgumentNullException.ThrowIfNull(k_antet)
            Dim k_query As String = If(k_antet.IdStat.HasValue,
                "idsalariih=" & k_antet.IdStat.Value.ToString(CultureInfo.InvariantCulture),
                String.Format(CultureInfo.InvariantCulture, "idsubunitate={0}&clsff={1}&an={2}&luna={3}&zecimale={4}",
                              k_antet.IdSubunitate, Uri.EscapeDataString(k_antet.ClsfF), k_antet.An, k_antet.Luna, k_antet.Zecimale))
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}{SalariiRoot}/stat?{k_query}", Nothing, "încărcarea statului de salarii", ct).ConfigureAwait(False)
            Dim k_wire As SrStatWire = JsonSerializer.Deserialize(Of SrStatWire)(k_resp, _json)
            If k_wire Is Nothing OrElse k_wire.antet Is Nothing Then Throw New ApiException("Serverul nu a trimis statul de salarii.")
            Return New SalariiStat() With {
                .Antet = ToSalariiAntet(k_wire.antet), .Versiune = If(k_wire.versiune, String.Empty),
                .Articole = If(k_wire.articole, New List(Of SrArticolWire)()).Select(AddressOf ToSalariiArticol).ToList(),
                .LasateAfara = If(k_wire.lasateafara, New List(Of SrLasatWire)()).Select(
                    Function(k_l) New SalariiLasatAfara() With {
                        .Clasificatie = If(k_l.clasificatie, String.Empty), .Explicatie = If(k_l.explicatie, String.Empty),
                        .Motiv = If(k_l.motiv, String.Empty)}).ToList()}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetStatSalariiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function CalculeazaSalariiAsync(k_antet As SalariiAntet, k_versiune As String, k_sume As IReadOnlyDictionary(Of String, Decimal?),
                                                 k_cheie As String, k_suma As Decimal?, ct As CancellationToken) As Task(Of SalariiCalcul) _
        Implements ISalariiApi.CalculeazaSalariiAsync
        Try
            ArgumentNullException.ThrowIfNull(k_antet)
            ArgumentNullException.ThrowIfNull(k_sume)
            Dim k_body As New SrCalculRequest() With {
                .idsalariih = k_antet.IdStat, .idsubunitate = k_antet.IdSubunitate, .clsff = k_antet.ClsfF, .an = k_antet.An, .luna = k_antet.Luna,
                .zecimale = k_antet.Zecimale, .versiune = k_versiune, .randuri = ToSumeWire(k_sume),
                .modificat = New SrSumaWire() With {.cheie = k_cheie, .suma = k_suma}}
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{AvacontRoot}{SalariiRoot}/stat/calculeaza", k_body, "calculul statului de salarii", ct).ConfigureAwait(False)
            Dim k_wire As SrCalculWire = JsonSerializer.Deserialize(Of SrCalculWire)(k_resp, _json)
            If k_wire Is Nothing Then Throw New ApiException("Serverul nu a trimis rezultatul calculului.")
            Dim k_totals As New Dictionary(Of Integer, SalariiTotaluri)()
            For Each k_pair As KeyValuePair(Of String, SrTotaluriWire) In If(k_wire.totaluri, New Dictionary(Of String, SrTotaluriWire)())
                k_totals(Integer.Parse(k_pair.Key, CultureInfo.InvariantCulture)) = ToSalariiTotaluri(k_pair.Value)
            Next
            Return New SalariiCalcul() With {
                .Sume = If(k_wire.randuri, New List(Of SrSumaWire)()).ToDictionary(Function(k_r) k_r.cheie, Function(k_r) k_r.suma, StringComparer.Ordinal),
                .Avertismente = If(k_wire.avertismente, New List(Of String)()), .Totaluri = k_totals,
                .Intrebare = If(k_wire.intrebare, String.Empty), .Confirmari = If(k_wire.confirmari, New List(Of String)())}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.CalculeazaSalariiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SalveazaStatSalariiAsync(k_antet As SalariiAntet, k_versiune As String, k_sume As IReadOnlyDictionary(Of String, Decimal?),
                                                   k_confirmari As IReadOnlyList(Of String), ct As CancellationToken) As Task(Of SalariiSalvare) _
        Implements ISalariiApi.SalveazaStatSalariiAsync
        Try
            ArgumentNullException.ThrowIfNull(k_antet)
            ArgumentNullException.ThrowIfNull(k_sume)
            ArgumentNullException.ThrowIfNull(k_confirmari)
            Dim k_body As New SrSalvareRequest() With {
                .idsalariih = k_antet.IdStat, .idsubunitate = k_antet.IdSubunitate, .clsff = k_antet.ClsfF, .an = k_antet.An, .luna = k_antet.Luna,
                .zecimale = k_antet.Zecimale, .explicatie = k_antet.Explicatie, .versiune = k_versiune, .randuri = ToSumeWire(k_sume),
                .confirmari = k_confirmari.ToList()}
            EnsureConfigured()
            Using k_message As New HttpRequestMessage(HttpMethod.Post, $"{AvacontRoot}{SalariiRoot}/stat/salveaza")
                k_message.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
                k_message.Content = New StringContent(JsonSerializer.Serialize(k_body, _json), Encoding.UTF8, "application/json")
                Using k_response As HttpResponseMessage = Await _http.SendAsync(k_message, ct).ConfigureAwait(False)
                    Dim k_text As String = Await k_response.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                    Dim k_status As Integer = CInt(k_response.StatusCode)
                    If Not k_response.IsSuccessStatusCode Then
                        ' The refusal body is {error, reason, confirmare?}: a question carries the code to send back.
                        Dim k_refusal As NotaManualaRefuz = If(k_status = 409, CitesteRefuz(k_text, k_status), Nothing)
                        If k_refusal IsNot Nothing AndAlso String.Equals(k_refusal.Reason, "CONFIRMARE", StringComparison.Ordinal) AndAlso
                           Not String.IsNullOrEmpty(k_refusal.Confirmare) Then
                            Throw New SalariiConfirmareException(k_refusal.Mesaj, k_refusal.Confirmare)
                        End If
                        Throw BuildApiException(k_text, "salvarea statului de salarii", k_status)
                    End If
                    Dim k_wire As SrSalvareWire = JsonSerializer.Deserialize(Of SrSalvareWire)(k_text, _json)
                    If k_wire Is Nothing Then Throw New ApiException("Serverul nu a trimis rezultatul salvării.")
                    Return New SalariiSalvare() With {
                        .IdStat = k_wire.idsalariih, .OperatiiModificate = k_wire.operatii_modificate, .OperatiiSterse = k_wire.operatii_sterse,
                        .Mesaj = If(k_wire.mesaj, String.Empty)}
                End Using
            End Using
        Catch ex As ApiException
            Throw
        Catch ex As SalariiConfirmareException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SalveazaStatSalariiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function RedenumesteStatSalariiAsync(k_idStat As Integer, k_luna As Integer, k_an As Integer, k_explicatie As String,
                                                      ct As CancellationToken) As Task Implements ISalariiApi.RedenumesteStatSalariiAsync
        Try
            Dim k_body As New SrRedenumireRequest() With {.idsalariih = k_idStat, .luna = k_luna, .an = k_an, .explicatie = k_explicatie}
            Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{AvacontRoot}{SalariiRoot}/stat/redenumeste", k_body, "redenumirea statului de salarii", ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.RedenumesteStatSalariiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function StergeStatSalariiAsync(k_idStat As Integer, ct As CancellationToken) As Task Implements ISalariiApi.StergeStatSalariiAsync
        Try
            Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{AvacontRoot}{SalariiRoot}/stat/sterge", New SrStergereRequest() With {.idsalariih = k_idStat},
                "ștergerea statului de salarii", ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.StergeStatSalariiAsync", ex)
            Throw
        End Try
    End Function

    ' The saved pay rolls of the answer carry no subunit: it is the one asked for.
    Private Shared Function ToSalariiStatArbore(k_wire As SrArboreWire, k_idSubunitate As Integer) As SalariiStatArbore
        Return New SalariiStatArbore() With {
            .Antet = New SalariiAntet() With {
                .IdStat = k_wire.idsalariih, .IdSubunitate = k_idSubunitate, .ClsfF = If(k_wire.clsff, String.Empty), .An = k_wire.an,
                .Luna = k_wire.luna, .Explicatie = If(k_wire.explicatie, String.Empty), .Zecimale = k_wire.zecimale},
            .FormaDenumire = If(k_wire.formadenumire, String.Empty), .Ang = k_wire.ang, .Va = k_wire.va, .Pc = k_wire.pc, .Pn = k_wire.pn,
            .ArePn = k_wire.arepn, .Diferit = k_wire.diferit, .Stare = If(k_wire.stare, String.Empty),
            .Frunze = If(k_wire.frunze, New Dictionary(Of String, String)())}
    End Function

    Private Shared Function ToSumeWire(k_sume As IReadOnlyDictionary(Of String, Decimal?)) As List(Of SrSumaWire)
        Return k_sume.Select(Function(k_p) New SrSumaWire() With {.cheie = k_p.Key, .suma = k_p.Value}).ToList()
    End Function

    Private Shared Function ToSalariiAntet(k_wire As SrAntetWire) As SalariiAntet
        Return New SalariiAntet() With {
            .IdStat = k_wire.idsalariih, .IdSubunitate = k_wire.idsubunitate, .ClsfF = If(k_wire.clsff, String.Empty), .An = k_wire.an,
            .Luna = k_wire.luna, .Explicatie = If(k_wire.explicatie, String.Empty), .Zecimale = k_wire.zecimale}
    End Function

    Private Shared Function ToSalariiTotaluri(k_wire As SrTotaluriWire) As SalariiTotaluri
        If k_wire Is Nothing Then Return New SalariiTotaluri()
        Return New SalariiTotaluri() With {.Va = k_wire.va, .Plati = k_wire.plati, .Diferit = k_wire.diferit}
    End Function

    Private Shared Function ToSalariiArticol(k_wire As SrArticolWire) As SalariiArticol
        Return New SalariiArticol() With {
            .Ids = k_wire.ids, .Clasificatie = If(k_wire.clasificatie, String.Empty), .Explicatie = If(k_wire.explicatie, String.Empty),
            .Eroare = If(k_wire.eroare, String.Empty), .Totaluri = ToSalariiTotaluri(k_wire.totaluri),
            .Randuri = If(k_wire.randuri, New List(Of SrRandWire)()).Select(
                Function(k_r) New SalariiRand() With {
                    .Cheie = k_r.cheie, .Fel = If(k_r.fel, String.Empty), .Explicatie = If(k_r.explicatie, String.Empty),
                    .ContDebit = If(k_r.contdebit, String.Empty), .ContDebitDenumire = If(k_r.contdebitden, String.Empty),
                    .PartDebit = If(k_r.partdebit, String.Empty), .PartDebitDenumire = If(k_r.partdebitden, String.Empty),
                    .ContCredit = If(k_r.contcredit, String.Empty), .ContCreditDenumire = If(k_r.contcreditden, String.Empty),
                    .PartCredit = If(k_r.partcredit, String.Empty), .PartCreditDenumire = If(k_r.partcreditden, String.Empty), .Cm = k_r.cm,
                    .Suma = k_r.suma, .Operatii = k_r.operatii, .Inregistrat = k_r.inregistrat,
                    .Eroare = If(k_r.eroare, String.Empty)}).ToList()}
    End Function

End Class
