Option Strict On
Imports System.Collections.Generic
Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Slice 0131: the types of angajament, the list and the one of an angajament.
Partial Public Class ApiClient
    Implements IDdfTipApi

    Private NotInheritable Class TipuriAngajamentResponse
        Public Property tipuri As List(Of TipAngajamentRow)
    End Class

    Private NotInheritable Class TipAngajamentRow
        Public Property id_tip As Integer
        Public Property denumire As String
    End Class

    Public Async Function GetTipuriAngajamentAsync(ct As CancellationToken) _
        As Task(Of List(Of TipAngajament)) Implements IDdfTipApi.GetTipuriAngajamentAsync

        Try
            EnsureConfigured()
            Using msg As New HttpRequestMessage(HttpMethod.Get, "/api/forexe/ddf/tipuri-angajament")
                msg.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
                Using resp As HttpResponseMessage = Await _http.SendAsync(msg, ct).ConfigureAwait(False)
                    Dim respText As String = Await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                    If Not resp.IsSuccessStatusCode Then
                        Throw BuildApiException(respText, "citirea tipurilor de angajament", CInt(resp.StatusCode))
                    End If
                    Dim payload As TipuriAngajamentResponse =
                        JsonSerializer.Deserialize(Of TipuriAngajamentResponse)(respText, _json)
                    Dim k_result As New List(Of TipAngajament)()
                    If payload Is Nothing OrElse payload.tipuri Is Nothing Then Return k_result
                    For Each k_row As TipAngajamentRow In payload.tipuri
                        k_result.Add(New TipAngajament() With {
                            .IdTip = k_row.id_tip, .Denumire = If(k_row.denumire, String.Empty)})
                    Next
                    Return k_result
                End Using
            End Using
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetTipuriAngajamentAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SaveTipAngajamentAsync(cod As String, idTip As Integer?, ct As CancellationToken) _
        As Task(Of Boolean) Implements IDdfTipApi.SaveTipAngajamentAsync

        Try
            EnsureConfigured()
            ArgumentException.ThrowIfNullOrWhiteSpace(cod)
            Dim k_body As String = JsonSerializer.Serialize(
                New Dictionary(Of String, Object) From {{"cod", cod}, {"id_tip", idTip}}, _json)
            Using msg As New HttpRequestMessage(HttpMethod.Post, "/api/forexe/ddf/tipuri-angajament")
                msg.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", _session.Token)
                msg.Content = New StringContent(k_body, Encoding.UTF8, "application/json")
                Using resp As HttpResponseMessage = Await _http.SendAsync(msg, ct).ConfigureAwait(False)
                    Dim respText As String = Await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
                    If Not resp.IsSuccessStatusCode Then
                        Throw BuildApiException(respText, "salvarea tipului angajamentului", CInt(resp.StatusCode))
                    End If
                    Return True
                End Using
            End Using
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.SaveTipAngajamentAsync", ex)
            Throw
        End Try
    End Function

End Class
