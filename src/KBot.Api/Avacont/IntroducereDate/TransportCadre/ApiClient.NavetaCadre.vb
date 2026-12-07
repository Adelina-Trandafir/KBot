Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Net.Http
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

Partial Public Class ApiClient
    Private Const NavetaRoot As String = "/api/avacont/transport-cadre"
    Private Shared ReadOnly NavetaJson As New JsonSerializerOptions(JsonSerializerDefaults.Web)

    Public Function GetNavetaLuniAsync(p_subunitate As Integer, p_an As Integer, p_ct As CancellationToken) As Task(Of List(Of NavetaLunaInfo))
        Return NavetaRequestAsync(Of List(Of NavetaLunaInfo))(HttpMethod.Get, "/luni?" & OpQuery(p_subunitate, p_an), Nothing, p_ct)
    End Function

    Public Function GetNavetaLunaAsync(p_subunitate As Integer, p_luna As Date, p_ct As CancellationToken) As Task(Of NavetaLuna)
        Return NavetaRequestAsync(Of NavetaLuna)(HttpMethod.Get, "/luna?" & NavetaQuery(p_subunitate, p_luna), Nothing, p_ct)
    End Function

    Public Function GetNavetaStareAsync(p_subunitate As Integer, p_luna As Date, p_ct As CancellationToken) As Task(Of NavetaStare)
        Return NavetaRequestAsync(Of NavetaStare)(HttpMethod.Get, "/stare?" & NavetaQuery(p_subunitate, p_luna), Nothing, p_ct)
    End Function

    Public Function SaveNavetaLunaAsync(p_subunitate As Integer, p_luna As Date, p_date As NavetaLuna, p_ct As CancellationToken) As Task(Of NavetaLuna)
        Return NavetaRequestAsync(Of NavetaLuna)(HttpMethod.Post, "/luna?" & NavetaQuery(p_subunitate, p_luna), p_date, p_ct)
    End Function

    Public Function GetNavetaPersoaneAsync(p_subunitate As Integer, p_nume As String, p_ct As CancellationToken) As Task(Of List(Of NavetaPersoana))
        Dim query As String = $"idsubunitate={p_subunitate.ToString(CultureInfo.InvariantCulture)}&nume={Uri.EscapeDataString(p_nume)}"
        Return NavetaRequestAsync(Of List(Of NavetaPersoana))(HttpMethod.Get, "/persoane?" & query, Nothing, p_ct)
    End Function

    Public Function GetNavetaRuteAsync(p_subunitate As Integer, p_luna As Date, p_ct As CancellationToken) As Task(Of List(Of NavetaRuta))
        Return NavetaRequestAsync(Of List(Of NavetaRuta))(HttpMethod.Get, "/catalog?" & NavetaQuery(p_subunitate, p_luna), Nothing, p_ct)
    End Function

    Public Function GetNavetaTraseuAsync(p_subunitate As Integer, p_luna As Date, p_ruta As NavetaRuta, p_ct As CancellationToken) As Task(Of NavetaTraseu)
        Return NavetaRequestAsync(Of NavetaTraseu)(HttpMethod.Get, "/traseu?" & NavetaQuery(p_subunitate, p_luna) & RutaQuery(p_ruta), Nothing, p_ct)
    End Function

    Public Function GetNavetaTarifAsync(p_subunitate As Integer, p_luna As Date, p_selectie As NavetaSelectieTarif, p_ct As CancellationToken) As Task(Of NavetaTarif)
        Dim query As String = NavetaQuery(p_subunitate, p_luna) & RutaQuery(p_selectie) &
            FormattableString.Invariant($"&produs={Uri.EscapeDataString(p_selectie.Produs)}&plecare={p_selectie.Plecare}&sosire={p_selectie.Sosire}")
        Return NavetaRequestAsync(Of NavetaTarif)(HttpMethod.Get, "/tarif?" & query, Nothing, p_ct)
    End Function

    Private Shared Function NavetaQuery(p_subunitate As Integer, p_luna As Date) As String
        Return OpQuery(p_subunitate, p_luna.Year) & FormattableString.Invariant($"&luna={p_luna.Month}")
    End Function

    Private Shared Function RutaQuery(p_ruta As NavetaRuta) As String
        Return FormattableString.Invariant($"&revizie={p_ruta.Revizie}&grupa={p_ruta.Grupa}&cod={Uri.EscapeDataString(p_ruta.Cod)}")
    End Function

    Private Async Function NavetaRequestAsync(Of p_T)(p_metoda As HttpMethod, p_url As String, p_body As NavetaLuna,
                                                        p_ct As CancellationToken) As Task(Of p_T)
        Dim body As Object = Nothing
        If p_body IsNot Nothing Then body = JsonSerializer.SerializeToElement(p_body, NavetaJson)
        Dim response As String = Await SendNomenclatoareAsync(p_metoda, NavetaRoot & p_url, body, "Transport cadre", p_ct).ConfigureAwait(False)
        Return JsonSerializer.Deserialize(Of p_T)(response, NavetaJson)
    End Function
End Class
