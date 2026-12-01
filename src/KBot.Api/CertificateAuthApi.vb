Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.Net
Imports System.Net.Http
Imports System.Security.Cryptography.X509Certificates
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' Slice 0097-13: the portal's certificate routes, used by the desktop application. Two hosts:
''' the injected <see cref="HttpClient"/> (the K-BOT server) for what needs no certificate, and one client per
''' certificate for the certificate host. That client is kept for the life of the process, so the choice of a
''' unit and the sign-in that follows reuse the same connection instead of asking for the PIN twice.
''' </summary>
Public NotInheritable Class CertificateAuthApi
    Implements ICertificateAuthApi

    Private Const PortalTokenHeader As String = "X-Portal-Token"

    ' The token's PIN window opens during the TLS handshake and counts in this time.
    Private Shared ReadOnly CertificateTimeout As TimeSpan = TimeSpan.FromSeconds(150)

    Private Shared ReadOnly _json As JsonSerializerOptions =
        New JsonSerializerOptions With {.PropertyNamingPolicy = Nothing, .PropertyNameCaseInsensitive = True}

    Private ReadOnly _http As HttpClient
    Private ReadOnly _options As ApiOptions
    Private ReadOnly _gate As ServerGate
    Private ReadOnly _clients As New Dictionary(Of String, HttpClient)(StringComparer.OrdinalIgnoreCase)

    Public Sub New(http As HttpClient, options As ApiOptions, gate As ServerGate)
        ArgumentNullException.ThrowIfNull(http)
        ArgumentNullException.ThrowIfNull(options)
        ArgumentNullException.ThrowIfNull(gate)
        _http = http
        _options = options
        _gate = gate
    End Sub

    ' ---------------- sign-in ----------------

    Public Async Function SignInAsync(certificate As X509Certificate2, ct As CancellationToken) _
        As Task(Of CertificateSignIn) Implements ICertificateAuthApi.SignInAsync

        ArgumentNullException.ThrowIfNull(certificate)
        Try
            Dim k_opened As TokenResponse = Parse(Of TokenResponse)(
                Await SendWithCertificateAsync(certificate, "/api/portal/certificat/login", New Object(), Nothing, ct).ConfigureAwait(False))
            If String.IsNullOrEmpty(k_opened.Token) Then Throw New ApiException("Răspuns invalid de la server la intrarea cu token.")

            Dim k_me As MeResponse = Parse(Of MeResponse)(
                Await SendAsync(HttpMethod.Get, "/api/portal/me", Nothing, k_opened.Token, ct).ConfigureAwait(False))
            If String.IsNullOrEmpty(k_me.Email) Then Throw New ApiException("Răspuns invalid de la server la citirea unităților.")

            Await CloseSessionAsync(k_opened.Token, ct).ConfigureAwait(False)
            Return New CertificateSignIn(k_me.Email, If(k_me.Units, New List(Of UnitInfo)()))
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("CertificateAuthApi.SignInAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function OpenSessionAsync(certificate As X509Certificate2, dc As String, machine As String,
                                           ct As CancellationToken) _
        As Task(Of LoginResult) Implements ICertificateAuthApi.OpenSessionAsync

        ArgumentNullException.ThrowIfNull(certificate)
        Try
            Dim k_payload As New SessionRequest With {.DbName = dc, .Machine = machine}
            Dim k_result As LoginResult = Parse(Of LoginResult)(
                Await SendWithCertificateAsync(certificate, "/api/portal/certificat/kbot", k_payload, Nothing, ct).ConfigureAwait(False))
            If k_result.SessionContext Is Nothing OrElse String.IsNullOrEmpty(k_result.Token) Then
                Throw New ApiException("Răspuns de autentificare invalid de la server.")
            End If
            Return k_result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("CertificateAuthApi.OpenSessionAsync", ex)
            Throw
        End Try
    End Function

    ' ---------------- enrolment ----------------

    Public Async Function StartEnrolSessionAsync(email As String, password As String, ct As CancellationToken) _
        As Task(Of PortalSignInStep) Implements ICertificateAuthApi.StartEnrolSessionAsync

        Try
            Dim k_payload As New PortalLoginRequest With {.Email = email, .Password = password}
            Dim k_step As PortalSignInStep = Parse(Of PortalSignInStep)(
                Await SendAsync(HttpMethod.Post, "/api/portal/login", k_payload, Nothing, ct).ConfigureAwait(False))
            If String.IsNullOrEmpty(k_step.Pending) AndAlso String.IsNullOrEmpty(k_step.Token) Then
                Throw New ApiException("Răspuns invalid de la server la trimiterea codului.")
            End If
            Return k_step
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("CertificateAuthApi.StartEnrolSessionAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function ConfirmEnrolCodeAsync(pending As String, code As String, ct As CancellationToken) _
        As Task(Of String) Implements ICertificateAuthApi.ConfirmEnrolCodeAsync

        Try
            Dim k_payload As New PortalCodeRequest With {.Pending = pending, .Code = code}
            Dim k_opened As TokenResponse = Parse(Of TokenResponse)(
                Await SendAsync(HttpMethod.Post, "/api/portal/verifica", k_payload, Nothing, ct).ConfigureAwait(False))
            If String.IsNullOrEmpty(k_opened.Token) Then Throw New ApiException("Răspuns invalid de la server la verificarea codului.")
            Return k_opened.Token
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("CertificateAuthApi.ConfirmEnrolCodeAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetEnrolledAsync(enrolToken As String, ct As CancellationToken) _
        As Task(Of IReadOnlyList(Of EnrolledCertificate)) Implements ICertificateAuthApi.GetEnrolledAsync

        Try
            Dim k_state As StateResponse = Parse(Of StateResponse)(
                Await SendAsync(HttpMethod.Get, "/api/portal/certificat/stare", Nothing, enrolToken, ct).ConfigureAwait(False))
            Return If(k_state.Certificates, New List(Of EnrolledCertificate)())
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("CertificateAuthApi.GetEnrolledAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function EnrolAsync(enrolToken As String, certificate As X509Certificate2, ct As CancellationToken) _
        As Task Implements ICertificateAuthApi.EnrolAsync

        ArgumentNullException.ThrowIfNull(certificate)
        Try
            Await SendWithCertificateAsync(certificate, "/api/portal/certificat/inroleaza", New Object(), enrolToken, ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("CertificateAuthApi.EnrolAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function DisableAsync(enrolToken As String, id As Integer, ct As CancellationToken) _
        As Task Implements ICertificateAuthApi.DisableAsync

        Try
            Await SendAsync(HttpMethod.Post, "/api/portal/certificat/dezactiveaza", New DisableRequest With {.Id = id},
                            enrolToken, ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("CertificateAuthApi.DisableAsync", ex)
            Throw
        End Try
    End Function

    ' The short session that only read the units is closed at once. Best effort: it expires by itself, and a
    ' sign-in that already has its answer must not fail on it.
    Private Async Function CloseSessionAsync(portalToken As String, ct As CancellationToken) As Task
        Try
            Await SendAsync(HttpMethod.Post, "/api/portal/logout", New Object(), portalToken, ct).ConfigureAwait(False)
        Catch ex As Exception
            GlobalErrorLog.Write("CertificateAuthApi.CloseSessionAsync", ex)
        End Try
    End Function

    ' ---------------- transport ----------------

    ' A call to the K-BOT server, no certificate.
    Private Async Function SendAsync(method As HttpMethod, path As String, payload As Object, portalToken As String,
                                     ct As CancellationToken) As Task(Of String)
        If _http.BaseAddress Is Nothing Then
            Throw New ApiException("Configurație lipsă: adresa serverului nu este setată. Contactați administratorul.")
        End If
        Using k_message As HttpRequestMessage = BuildMessage(method, path, payload, portalToken)
            Using k_response As HttpResponseMessage = Await _http.SendAsync(k_message, ct).ConfigureAwait(False)
                Return Await ReadAsync(k_response, ct).ConfigureAwait(False)
            End Using
        End Using
    End Function

    ' A POST to the certificate host. A connection that cannot be made (PIN given up, token pulled out) is
    ' told to the operator in plain words and logged in full.
    Private Async Function SendWithCertificateAsync(certificate As X509Certificate2, path As String, payload As Object,
                                                    portalToken As String, ct As CancellationToken) As Task(Of String)
        Dim k_client As HttpClient = ClientFor(certificate)
        Try
            Using k_message As HttpRequestMessage = BuildMessage(HttpMethod.Post, path, payload, portalToken)
                Using k_response As HttpResponseMessage = Await k_client.SendAsync(k_message, ct).ConfigureAwait(False)
                    Return Await ReadAsync(k_response, ct).ConfigureAwait(False)
                End Using
            End Using
        Catch ex As ApiException When ex.Reason = "CERT_ABSENT" OrElse ex.Reason = "CERT_INVALID"
            ' This connection went out without a usable certificate: never reuse it.
            Forget(certificate)
            Throw
        Catch ex As Exception When TypeOf ex Is HttpRequestException OrElse
                                   (TypeOf ex Is TaskCanceledException AndAlso Not ct.IsCancellationRequested)
            GlobalErrorLog.Write("CertificateAuthApi.SendWithCertificateAsync", ex)
            Forget(certificate)
            Throw New ApiException("Conectarea cu tokenul nu a reușit. Verificați că tokenul este conectat, " &
                                   "că PIN-ul a fost introdus și că aveți internet.", ex)
        End Try
    End Function

    Private Function ClientFor(certificate As X509Certificate2) As HttpClient
        SyncLock _clients
            Dim k_client As HttpClient = Nothing
            If _clients.TryGetValue(certificate.Thumbprint, k_client) Then Return k_client

            Dim k_address As String = _options.CertificateBaseUrl
            If String.IsNullOrWhiteSpace(k_address) OrElse
               Not k_address.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then
                Throw New InvalidOperationException("Adresa serverului de certificate trebuie să folosească https.")
            End If
            Dim k_handler As New HttpClientHandler With {
                .ClientCertificateOptions = ClientCertificateOption.Manual,
                .AllowAutoRedirect = False,
                .UseCookies = False}
            k_handler.ClientCertificates.Add(certificate)
            k_client = New HttpClient(New ServerGateHandler(_gate, CertificateTimeout, k_handler)) With {
                .BaseAddress = New Uri(k_address),
                .Timeout = Timeout.InfiniteTimeSpan}
            _clients(certificate.Thumbprint) = k_client
            Return k_client
        End SyncLock
    End Function

    ' After a failed connection the next attempt starts from nothing (a refused PIN must be asked again).
    Private Sub Forget(certificate As X509Certificate2)
        SyncLock _clients
            Dim k_client As HttpClient = Nothing
            If _clients.Remove(certificate.Thumbprint, k_client) Then k_client.Dispose()
        End SyncLock
    End Sub

    Private Shared Function BuildMessage(method As HttpMethod, path As String, payload As Object,
                                         portalToken As String) As HttpRequestMessage
        Dim k_message As New HttpRequestMessage(method, path)
        If Not String.IsNullOrEmpty(portalToken) Then k_message.Headers.Add(PortalTokenHeader, portalToken)
        If payload IsNot Nothing Then
            k_message.Content = New StringContent(JsonSerializer.Serialize(payload, payload.GetType(), _json),
                                                  Encoding.UTF8, "application/json")
        End If
        Return k_message
    End Function

    Private Shared Async Function ReadAsync(response As HttpResponseMessage, ct As CancellationToken) As Task(Of String)
        Dim k_text As String = Await response.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
        If response.IsSuccessStatusCode Then Return k_text
        Dim k_body As ApiErrorBody = ApiErrorBody.Parse(k_text)
        Dim k_status As Integer = CInt(response.StatusCode)
        Throw New ApiException(MessageFor(k_body, response.StatusCode), k_status, k_body.Reason)
    End Function

    ' The server's certificate refusals are written for the web page ("the browser..."): said again here for
    ' the application. Every other refusal keeps the server's own sentence.
    Private Shared Function MessageFor(body As ApiErrorBody, status As HttpStatusCode) As String
        Select Case body.Reason
            Case "CERT_ABSENT", "CERT_INVALID"
                Return "Serverul nu a acceptat certificatul. Verificați tokenul; certificatul poate fi de la o " &
                       "autoritate pe care serverul nu o recunoaște."
            Case "CERT_NEINROLAT"
                Return "Tokenul nu este înrolat. Intrați cu utilizator și parolă și înrolați-l din Setări ▸ Autentificare."
            Case "CERT_EXPIRAT"
                Return "Certificatul de pe token a expirat. Intrați cu parola și înrolați certificatul nou din Setări ▸ Autentificare."
        End Select
        If status = HttpStatusCode.NotFound AndAlso String.IsNullOrEmpty(body.Reason) Then
            Return "Serverul K-BOT nu are încă intrarea cu token (cod 404). Este nevoie de actualizarea serverului."
        End If
        Return body.MessageOrFallback("intrarea cu token", CInt(status))
    End Function

    Private Shared Function Parse(Of T As Class)(text As String) As T
        Dim k_result As T = JsonSerializer.Deserialize(Of T)(text, _json)
        If k_result Is Nothing Then Throw New ApiException("Răspuns invalid de la server.")
        Return k_result
    End Function

    ' ---- request / response shapes ----
    Private NotInheritable Class SessionRequest
        <JsonPropertyName("db_name")> Public Property DbName As String
        <JsonPropertyName("machine")> Public Property Machine As String
    End Class

    Private NotInheritable Class PortalLoginRequest
        <JsonPropertyName("email")> Public Property Email As String
        <JsonPropertyName("parola")> Public Property Password As String
    End Class

    Private NotInheritable Class PortalCodeRequest
        <JsonPropertyName("pending")> Public Property Pending As String
        <JsonPropertyName("cod")> Public Property Code As String
    End Class

    Private NotInheritable Class DisableRequest
        <JsonPropertyName("id")> Public Property Id As Integer
    End Class

    Private NotInheritable Class TokenResponse
        <JsonPropertyName("token")> Public Property Token As String
    End Class

    Private NotInheritable Class MeResponse
        <JsonPropertyName("email")> Public Property Email As String
        <JsonPropertyName("units")> Public Property Units As List(Of UnitInfo)
    End Class

    Private NotInheritable Class StateResponse
        <JsonPropertyName("certificate")> Public Property Certificates As List(Of EnrolledCertificate)
    End Class
End Class
