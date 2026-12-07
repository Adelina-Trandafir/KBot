Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Slice 0097-14 -- routes/forexe/sumar_angajamente.py.
Partial Public Class ApiClient
    Implements ISumarAngajamenteApi

    ' Wire shapes: field names exactly as the route reads / writes them.
    Private NotInheritable Class SumarAngajamenteRequest
        Public Property coduri As List(Of String)
    End Class

    Private NotInheritable Class SumarAngajamenteRowWire
        Public Property cod_angajament As String
        Public Property cod_indicator As String
        Public Property id_clsf As Integer
        Public Property clsf As String
        Public Property buget_kbot As Double?
        Public Property total_rezervari As Double
        Public Property total_receptii As Double
        Public Property total_plati As Double
    End Class

    Private NotInheritable Class SumarAngajamenteResponse
        Public Property gasite As List(Of String)
        Public Property randuri As List(Of SumarAngajamenteRowWire)
    End Class

    Public Async Function GetSumarAngajamenteAsync(k_coduri As IReadOnlyCollection(Of String), ct As CancellationToken) _
        As Task(Of SumarAngajamenteKbot) Implements ISumarAngajamenteApi.GetSumarAngajamenteAsync
        Try
            EnsureConfigured()
            ArgumentNullException.ThrowIfNull(k_coduri)

            Using msg As New HttpRequestMessage(HttpMethod.Post, "/api/forexe/sumar-angajamente")
                ' A read (the list only travels in the body): it must pass the server gate like every other read.
                msg.Options.Set(ServerGate.Bypass, True)
                msg.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
                Dim k_body As String = JsonSerializer.Serialize(
                    New SumarAngajamenteRequest() With {.coduri = New List(Of String)(k_coduri)}, _json)
                msg.Content = New StringContent(k_body, Encoding.UTF8, "application/json")
                Using resp As HttpResponseMessage = Await _http.SendAsync(msg, ct).ConfigureAwait(False)
                    Dim respText As String = Await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                    If Not resp.IsSuccessStatusCode Then
                        Throw BuildApiException(respText, "citirea sumarului angajamentelor", CInt(resp.StatusCode))
                    End If
                    Dim k_payload As SumarAngajamenteResponse = JsonSerializer.Deserialize(Of SumarAngajamenteResponse)(respText, _json)
                    If k_payload Is Nothing Then Throw New ApiException("Serverul nu a întors sumarul angajamentelor.", CInt(resp.StatusCode))

                    Dim k_result As New SumarAngajamenteKbot()
                    For Each k_cod As String In If(k_payload.gasite, New List(Of String)())
                        If Not String.IsNullOrWhiteSpace(k_cod) Then k_result.Gasite.Add(k_cod.Trim())
                    Next
                    For Each k_w As SumarAngajamenteRowWire In If(k_payload.randuri, New List(Of SumarAngajamenteRowWire)())
                        k_result.Randuri.Add(New SumarAngajamentKbotRow() With {
                            .CodAngajament = If(k_w.cod_angajament, String.Empty),
                            .CodIndicator = If(k_w.cod_indicator, String.Empty),
                            .IdClsf = k_w.id_clsf,
                            .Clsf = If(k_w.clsf, String.Empty),
                            .BugetKbot = If(k_w.buget_kbot.HasValue, CType(Math.Round(CDec(k_w.buget_kbot.Value), 2), Decimal?), Nothing),
                            .TotalRezervari = Math.Round(CDec(k_w.total_rezervari), 2),
                            .TotalReceptii = Math.Round(CDec(k_w.total_receptii), 2),
                            .TotalPlati = Math.Round(CDec(k_w.total_plati), 2)})
                    Next
                    Return k_result
                End Using
            End Using
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetSumarAngajamenteAsync", ex)
            Throw
        End Try
    End Function

End Class
