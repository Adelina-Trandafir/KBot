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

' Slice 0097-14 -- routes/forexe/sumar_angajamente_versiuni.py: the history of the list of active angajamente.
Partial Public Class ApiClient

    ' Wire shapes: field names exactly as the route reads / writes them.
    Private NotInheritable Class SumarLinieWire
        Public Property cod_angajament As String
        Public Property cod_indicator_ang As String
        Public Property descriere As String
        Public Property cod_indicator As String
        Public Property denumire_indicator As String
        Public Property cod_program As String
        Public Property cod_sector As String
        Public Property cod_sursa As String
        Public Property data_creare As String
        Public Property data_derulare As String
        Public Property stare As String
        Public Property credit_bugetar As Decimal
        Public Property rezervari_definitive As Decimal
        Public Property receptii As Decimal
        Public Property plati As Decimal
    End Class

    Private NotInheritable Class SumarSalvareRequest
        Public Property linii As List(Of SumarLinieWire)
    End Class

    Private NotInheritable Class SumarVersiuneWire
        Public Property id_versiune As Integer
        Public Property nr_versiune As Integer
        Public Property data_versiune As String
        Public Property ultima_verificare As String
        Public Property nr_linii As Integer
        Public Property adaugate As Integer
        Public Property scoase As Integer
        Public Property modificate As Integer
        Public Property un As String
    End Class

    Private NotInheritable Class SumarSalvareResponse
        Public Property schimbat As Boolean
        Public Property versiune As SumarVersiuneWire
    End Class

    Private NotInheritable Class SumarVersiuniResponse
        Public Property versiuni As List(Of SumarVersiuneWire)
    End Class

    Private NotInheritable Class SumarVersiuneCompletaResponse
        Public Property versiune As SumarVersiuneWire
        Public Property linii As List(Of SumarLinieWire)
    End Class

    Private Shared Function SumarVersiuneFromWire(k_w As SumarVersiuneWire) As SumarAngajamenteVersiune
        If k_w Is Nothing Then Throw New ApiException("Serverul nu a întors versiunea sumarului angajamentelor.", 0)
        Return New SumarAngajamenteVersiune() With {
            .IdVersiune = k_w.id_versiune,
            .NrVersiune = k_w.nr_versiune,
            .DataVersiune = SumarParseDate(k_w.data_versiune),
            .UltimaVerificare = SumarParseDate(k_w.ultima_verificare),
            .NrLinii = k_w.nr_linii,
            .Adaugate = k_w.adaugate,
            .Scoase = k_w.scoase,
            .Modificate = k_w.modificate,
            .Un = If(k_w.un, String.Empty)}
    End Function

    ' The server writes «YYYY-MM-DDTHH:MM:SS» (ISO, no zone): read the same way whatever the PC's regional settings are.
    Private Shared Function SumarParseDate(k_text As String) As Date
        Dim k_value As Date
        If Date.TryParse(k_text, CultureInfo.InvariantCulture, DateTimeStyles.None, k_value) Then Return k_value
        Return Date.MinValue
    End Function

    Private Shared Function SumarLinieToWire(k_l As SumarAngajamentFx) As SumarLinieWire
        Return New SumarLinieWire() With {
            .cod_angajament = k_l.CodAngajament, .cod_indicator_ang = k_l.CodIndicatorAng, .descriere = k_l.Descriere,
            .cod_indicator = k_l.CodIndicator, .denumire_indicator = k_l.DenumireIndicator, .cod_program = k_l.CodProgram,
            .cod_sector = k_l.CodSector, .cod_sursa = k_l.CodSursa, .data_creare = k_l.DataCreare, .data_derulare = k_l.DataDerulare,
            .stare = k_l.Stare, .credit_bugetar = k_l.CreditBugetar, .rezervari_definitive = k_l.RezervariDefinitive,
            .receptii = k_l.Receptii, .plati = k_l.Plati}
    End Function

    Private Shared Function SumarLinieFromWire(k_w As SumarLinieWire, k_nr As Integer) As SumarAngajamentFx
        Return New SumarAngajamentFx() With {
            .Nr = k_nr,
            .CodAngajament = If(k_w.cod_angajament, String.Empty), .CodIndicatorAng = If(k_w.cod_indicator_ang, String.Empty),
            .Descriere = If(k_w.descriere, String.Empty), .CodIndicator = If(k_w.cod_indicator, String.Empty),
            .DenumireIndicator = If(k_w.denumire_indicator, String.Empty), .CodProgram = If(k_w.cod_program, String.Empty),
            .CodSector = If(k_w.cod_sector, String.Empty), .CodSursa = If(k_w.cod_sursa, String.Empty),
            .DataCreare = If(k_w.data_creare, String.Empty), .DataDerulare = If(k_w.data_derulare, String.Empty),
            .Stare = If(k_w.stare, String.Empty), .CreditBugetar = k_w.credit_bugetar,
            .RezervariDefinitive = k_w.rezervari_definitive, .Receptii = k_w.receptii, .Plati = k_w.plati}
    End Function

    Public Async Function SaveSumarVersiuneAsync(k_linii As IReadOnlyList(Of SumarAngajamentFx), ct As CancellationToken) _
        As Task(Of SumarAngajamenteSalvare) Implements ISumarAngajamenteApi.SaveSumarVersiuneAsync
        Try
            EnsureConfigured()
            ArgumentNullException.ThrowIfNull(k_linii)

            ' A WRITE: no gate bypass -- while the robot runs the request waits, and leaves the moment it is done.
            Using msg As New HttpRequestMessage(HttpMethod.Post, "/api/forexe/sumar-angajamente/versiuni")
                msg.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
                Dim k_body As String = JsonSerializer.Serialize(
                    New SumarSalvareRequest() With {.linii = k_linii.Select(Function(k_l) SumarLinieToWire(k_l)).ToList()}, _json)
                msg.Content = New StringContent(k_body, Encoding.UTF8, "application/json")
                Using resp As HttpResponseMessage = Await _http.SendAsync(msg, ct).ConfigureAwait(False)
                    Dim respText As String = Await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                    If Not resp.IsSuccessStatusCode Then
                        Throw BuildApiException(respText, "păstrarea versiunii sumarului angajamentelor", CInt(resp.StatusCode))
                    End If
                    Dim k_payload As SumarSalvareResponse = JsonSerializer.Deserialize(Of SumarSalvareResponse)(respText, _json)
                    If k_payload Is Nothing Then Throw New ApiException("Serverul nu a confirmat păstrarea versiunii.", CInt(resp.StatusCode))
                    Return New SumarAngajamenteSalvare() With {
                        .Schimbat = k_payload.schimbat, .Versiune = SumarVersiuneFromWire(k_payload.versiune)}
                End Using
            End Using
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SaveSumarVersiuneAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetSumarVersiuniAsync(ct As CancellationToken) As Task(Of List(Of SumarAngajamenteVersiune)) _
        Implements ISumarAngajamenteApi.GetSumarVersiuniAsync
        Try
            EnsureConfigured()
            Using msg As New HttpRequestMessage(HttpMethod.Get, "/api/forexe/sumar-angajamente/versiuni")
                msg.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
                Using resp As HttpResponseMessage = Await _http.SendAsync(msg, ct).ConfigureAwait(False)
                    Dim respText As String = Await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                    If Not resp.IsSuccessStatusCode Then
                        Throw BuildApiException(respText, "citirea versiunilor sumarului angajamentelor", CInt(resp.StatusCode))
                    End If
                    Dim k_payload As SumarVersiuniResponse = JsonSerializer.Deserialize(Of SumarVersiuniResponse)(respText, _json)
                    If k_payload Is Nothing Then Throw New ApiException("Serverul nu a întors versiunile.", CInt(resp.StatusCode))
                    Return If(k_payload.versiuni, New List(Of SumarVersiuneWire)()).Select(Function(k_w) SumarVersiuneFromWire(k_w)).ToList()
                End Using
            End Using
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetSumarVersiuniAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetSumarVersiuneAsync(k_idVersiune As Integer, ct As CancellationToken) _
        As Task(Of SumarAngajamenteVersiuneCompleta) Implements ISumarAngajamenteApi.GetSumarVersiuneAsync
        Try
            EnsureConfigured()
            Using msg As New HttpRequestMessage(HttpMethod.Get,
                                                "/api/forexe/sumar-angajamente/versiuni/" & k_idVersiune.ToString(CultureInfo.InvariantCulture))
                msg.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
                Using resp As HttpResponseMessage = Await _http.SendAsync(msg, ct).ConfigureAwait(False)
                    Dim respText As String = Await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                    If Not resp.IsSuccessStatusCode Then
                        Throw BuildApiException(respText, "citirea versiunii sumarului angajamentelor", CInt(resp.StatusCode))
                    End If
                    Dim k_payload As SumarVersiuneCompletaResponse = JsonSerializer.Deserialize(Of SumarVersiuneCompletaResponse)(respText, _json)
                    If k_payload Is Nothing Then Throw New ApiException("Serverul nu a întors versiunea.", CInt(resp.StatusCode))
                    Dim k_result As New SumarAngajamenteVersiuneCompleta() With {.Versiune = SumarVersiuneFromWire(k_payload.versiune)}
                    Dim k_nr As Integer = 0
                    For Each k_w As SumarLinieWire In If(k_payload.linii, New List(Of SumarLinieWire)())
                        k_nr += 1
                        k_result.Linii.Add(SumarLinieFromWire(k_w, k_nr))
                    Next
                    Return k_result
                End Using
            End Using
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetSumarVersiuneAsync", ex)
            Throw
        End Try
    End Function

End Class
