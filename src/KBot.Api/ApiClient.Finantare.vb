Option Strict On
Imports System.Net.Http
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

' Slice ORG0-01 - the Finantare.Org account (routes/forexe/finantare_cont.py).
Partial Public Class ApiClient
    Implements IFinantareApi

    ' Wire shapes: field names exactly as finantare_cont.py reads / writes them.
    Private NotInheritable Class FinantareContResponse
        Public Property configurat As Boolean
        Public Property email As String
        Public Property are_parola As Boolean
    End Class

    Private NotInheritable Class FinantareContRequest
        Public Property email As String
        Public Property parola As String
    End Class

    Private NotInheritable Class FinantareAccesResponse
        Public Property email As String
        Public Property parola As String
    End Class

    Public Async Function GetFinantareContAsync(ct As CancellationToken) As Task(Of FinantareCont) _
        Implements IFinantareApi.GetFinantareContAsync
        Dim k_resp As FinantareContResponse = Await TrimiteJsonAsync(Of Object, FinantareContResponse)(
            "/api/forexe/finantare/cont", Nothing, "citirea contului Finantare.Org",
            "ApiClient.GetFinantareContAsync", ct, HttpMethod.Get).ConfigureAwait(False)
        Return New FinantareCont() With {
            .Configurat = k_resp IsNot Nothing AndAlso k_resp.configurat,
            .Email = If(k_resp?.email, String.Empty),
            .AreParola = k_resp IsNot Nothing AndAlso k_resp.are_parola}
    End Function

    Public Function SalveazaFinantareContAsync(email As String, parola As String, ct As CancellationToken) As Task _
        Implements IFinantareApi.SalveazaFinantareContAsync
        If String.IsNullOrWhiteSpace(email) Then Throw New ArgumentException("E-mailul lipseste.", NameOf(email))
        Return TrimiteJsonAsync(Of FinantareContRequest, Object)(
            "/api/forexe/finantare/cont",
            New FinantareContRequest() With {.email = email.Trim(), .parola = If(parola, String.Empty)},
            "salvarea contului Finantare.Org", "ApiClient.SalveazaFinantareContAsync", ct, HttpMethod.Put)
    End Function

    Public Async Function GetFinantareAccesAsync(ct As CancellationToken) As Task(Of FinantareAcces) _
        Implements IFinantareApi.GetFinantareAccesAsync
        Dim k_resp As FinantareAccesResponse = Await TrimiteJsonAsync(Of Object, FinantareAccesResponse)(
            "/api/forexe/finantare/cont/acces", Nothing, "citirea accesului Finantare.Org",
            "ApiClient.GetFinantareAccesAsync", ct, HttpMethod.Post).ConfigureAwait(False)
        If k_resp Is Nothing OrElse String.IsNullOrWhiteSpace(k_resp.email) OrElse String.IsNullOrEmpty(k_resp.parola) Then
            Throw New ApiException("Contul Finantare.Org nu este configurat (Setări › Finantare.Org).", 409)
        End If
        Return New FinantareAcces() With {.Email = k_resp.email, .Parola = k_resp.parola}
    End Function

End Class
