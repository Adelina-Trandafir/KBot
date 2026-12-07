Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Implementarea clientului de login. Refoloseste HttpClient-ul injectat (BaseAddress
' + Timeout setate la DI, ca ApiClient). Apelurile pre-auth (units, login) NU poarta
' niciun header de autorizare — credentialele sunt in corp, peste TLS; logout / periods /
' last-ss poarta token-ul bearer. Caile sunt relative "/api/auth/..." — acelasi tipar
' ca ApiClient.
Public NotInheritable Class AuthApi
    Implements IAuthApi

    Private ReadOnly _http As HttpClient

    ' PropertyNamingPolicy=Nothing => numele proprietatilor raman verbatim (contract
    ' Python). DTO-urile de cerere isi forteaza cheile lowercase cu <JsonPropertyName>.
    ' Deserializarea accepta si potriviri case-insensitive pentru robustete.
    Private Shared ReadOnly _json As JsonSerializerOptions =
        New JsonSerializerOptions With {
            .PropertyNamingPolicy = Nothing,
            .PropertyNameCaseInsensitive = True
        }

    Public Sub New(http As HttpClient)
        If http Is Nothing Then Throw New ArgumentNullException(NameOf(http))
        _http = http
    End Sub

    Public Async Function GetUnitsAsync(username As String, password As String,
                                        ct As CancellationToken) _
        As Task(Of IReadOnlyList(Of UnitInfo)) Implements IAuthApi.GetUnitsAsync

        Try
            Dim payload As New UnitsRequest With {.Username = username, .Password = password}
            Dim respText As String = Await PostAsync("/api/auth/units", payload, "listarea unităților", ct).ConfigureAwait(False)

            Dim body As UnitsResponse = JsonSerializer.Deserialize(Of UnitsResponse)(respText, _json)
            If body Is Nothing OrElse body.Units Is Nothing Then Return Array.Empty(Of UnitInfo)()
            Return body.Units
        Catch ex As ApiException
            ' Excepție tipată, cu mesaj pentru operator, tratată în UI — nu logăm (control-flow).
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.GetUnitsAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function CheckAccessAsync(username As String, password As String,
                                           ct As CancellationToken) _
        As Task(Of UnitsOutcome) Implements IAuthApi.CheckAccessAsync

        Try
            Dim payload As New UnitsRequest With {.Username = username, .Password = password}
            Dim respText As String = Await PostAsync("/api/auth/units", payload, "listarea unităților", ct).ConfigureAwait(False)

            Dim body As UnitsResponse = JsonSerializer.Deserialize(Of UnitsResponse)(respText, _json)
            If body Is Nothing Then Throw New ApiException("Răspuns invalid de la server la listarea unităților.")
            If body.PasswordChangeRequired Then
                If String.IsNullOrEmpty(body.Token) Then
                    Throw New ApiException("Răspuns invalid de la server: lipsește sesiunea pentru schimbarea parolei.")
                End If
                Return New UnitsOutcome(Nothing, True, body.Token)
            End If
            Return New UnitsOutcome(If(body.Units, New List(Of UnitInfo)()), False, Nothing)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.CheckAccessAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetPasswordPolicyAsync(token As String, ct As CancellationToken) _
        As Task(Of PasswordPolicyInfo) Implements IAuthApi.GetPasswordPolicyAsync

        Try
            Dim respText As String = Await GetAsync("/api/auth/password/policy", "citirea cerințelor de parolă", ct,
                                                    bearer:=token).ConfigureAwait(False)
            Dim body As PasswordPolicyResponse = JsonSerializer.Deserialize(Of PasswordPolicyResponse)(respText, _json)
            If body Is Nothing OrElse body.Policy Is Nothing Then
                Throw New ApiException("Răspuns invalid de la server la citirea cerințelor de parolă.")
            End If
            Return body.Policy
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.GetPasswordPolicyAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function LoginAsync(username As String, password As String, dc As String,
                                     machine As String, ct As CancellationToken) _
        As Task(Of LoginResult) Implements IAuthApi.LoginAsync

        Try
            Dim payload As New LoginRequest With {
                .Username = username, .Password = password, .DbName = dc, .Machine = machine}
            Dim respText As String = Await PostAsync("/api/auth/login", payload, "autentificare", ct).ConfigureAwait(False)

            Dim result As LoginResult = JsonSerializer.Deserialize(Of LoginResult)(respText, _json)
            If result IsNot Nothing AndAlso result.PasswordChangeRequired Then
                ' The account was flagged while this session was open (silent re-login): the full
                ' sign-in window must run, which opens the mandatory password change.
                Throw New ApiException("Trebuie să vă schimbați parola. Autentificați-vă din nou.", 403,
                                       "PASSWORD_CHANGE_REQUIRED")
            End If
            If result Is Nothing OrElse result.SessionContext Is Nothing OrElse String.IsNullOrEmpty(result.Token) Then
                Throw New ApiException("Răspuns de autentificare invalid de la server.")
            End If
            Return result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.LoginAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function LogoutAsync(token As String, ct As CancellationToken) _
        As Task Implements IAuthApi.LogoutAsync
        Try
            ' Corp gol; token-ul din header identifica sesiunea de revocat.
            Await PostAsync("/api/auth/logout", New Object(), "deconectare", ct, bearer:=token).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.LogoutAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function GetPeriodsAsync(token As String, dbName As String,
                                          ct As CancellationToken) _
        As Task(Of IReadOnlyList(Of PeriodInfo)) Implements IAuthApi.GetPeriodsAsync

        Try
            Dim url As String = "/api/auth/periods?db_name=" & Uri.EscapeDataString(If(dbName, String.Empty))
            Dim respText As String = Await GetAsync(url, "citirea perioadelor", ct, bearer:=token).ConfigureAwait(False)

            Dim body As PeriodsResponse = JsonSerializer.Deserialize(Of PeriodsResponse)(respText, _json)
            If body Is Nothing OrElse body.Periods Is Nothing Then Return Array.Empty(Of PeriodInfo)()
            Return body.Periods
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.GetPeriodsAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>Slice 0097: every unit of the logged-in user (the caption-bar selector).</summary>
    Public Async Function GetMyUnitsAsync(token As String, ct As CancellationToken) _
        As Task(Of IReadOnlyList(Of UnitInfo)) Implements IAuthApi.GetMyUnitsAsync

        Try
            Dim respText As String = Await GetAsync("/api/auth/my-units", "listarea unităților", ct, bearer:=token).ConfigureAwait(False)
            Dim body As UnitsResponse = JsonSerializer.Deserialize(Of UnitsResponse)(respText, _json)
            If body Is Nothing OrElse body.Units Is Nothing Then Return Array.Empty(Of UnitInfo)()
            Return body.Units
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.GetMyUnitsAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice 0097: opens another unit of the same user on the live token (no password). The
    ''' answer has the login's shape; the old token is revoked by the server.
    ''' </summary>
    Public Async Function SwitchUnitAsync(token As String, dc As String, machine As String,
                                          ct As CancellationToken) _
        As Task(Of LoginResult) Implements IAuthApi.SwitchUnitAsync

        Try
            Dim payload As New SwitchUnitRequest With {.DbName = dc, .Machine = machine}
            Dim respText As String = Await PostAsync("/api/auth/switch-unit", payload, "schimbarea unității", ct,
                                                     bearer:=token).ConfigureAwait(False)
            Dim result As LoginResult = JsonSerializer.Deserialize(Of LoginResult)(respText, _json)
            If result Is Nothing OrElse result.SessionContext Is Nothing OrElse String.IsNullOrEmpty(result.Token) Then
                Throw New ApiException("Răspuns invalid de la server la schimbarea unității.")
            End If
            Return result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.SwitchUnitAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SaveLastSsAsync(token As String, ss As String, ct As CancellationToken) _
        As Task Implements IAuthApi.SaveLastSsAsync

        Try
            Dim payload As New LastSsRequest With {.Ss = ss}
            Await PostAsync("/api/auth/last-ss", payload, "salvarea SS", ct, bearer:=token).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.SaveLastSsAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function RequestPasswordCodeAsync(token As String, currentPassword As String,
                                                   ct As CancellationToken) _
        As Task(Of PasswordCodeInfo) Implements IAuthApi.RequestPasswordCodeAsync

        Try
            Dim payload As New PasswordCodeRequest With {.CurrentPassword = currentPassword}
            Dim respText As String = Await PostAsync("/api/auth/password/code", payload,
                                                     "trimiterea codului de confirmare", ct, bearer:=token).ConfigureAwait(False)
            Dim info As PasswordCodeInfo = JsonSerializer.Deserialize(Of PasswordCodeInfo)(respText, _json)
            If info Is Nothing Then Throw New ApiException("Răspuns invalid de la server la trimiterea codului.")
            Return info
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.RequestPasswordCodeAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function ChangePasswordAsync(token As String, currentPassword As String, code As String,
                                              newPassword As String, ct As CancellationToken) _
        As Task(Of PasswordChangeResult) Implements IAuthApi.ChangePasswordAsync

        Try
            Dim payload As New PasswordChangeRequest With {
                .CurrentPassword = currentPassword, .Code = code, .NewPassword = newPassword}
            Dim respText As String = Await PostAsync("/api/auth/password/change", payload,
                                                     "schimbarea parolei", ct, bearer:=token).ConfigureAwait(False)
            Dim result As PasswordChangeResult = JsonSerializer.Deserialize(Of PasswordChangeResult)(respText, _json)
            If result Is Nothing OrElse Not result.Ok Then
                Throw New ApiException("Răspuns invalid de la server la schimbarea parolei.")
            End If
            Return result
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AuthApi.ChangePasswordAsync", ex)
            Throw
        End Try
    End Function

    ' POST JSON (+ Authorization: Bearer doar cand exista token). Intoarce corpul brut
    ' la 2xx; altfel Throw ApiException cu mesajul serverului (sau fallback pe cod) si
    ' codul HTTP atasat. Nu inghite niciodata.
    Private Async Function PostAsync(path As String, payload As Object,
                                     actiune As String, ct As CancellationToken,
                                     Optional bearer As String = Nothing) As Task(Of String)
        EnsureConfigured()
        Dim body As String = JsonSerializer.Serialize(payload, _json)
        Using msg As New HttpRequestMessage(HttpMethod.Post, path)
            ' Slice 0097-16: signing in again writes no unit data, and a robot run may be waiting for it: it passes the closed gate.
            If path = "/api/auth/login" OrElse path = "/api/auth/units" Then msg.Options.Set(ServerGate.Bypass, True)
            If Not String.IsNullOrEmpty(bearer) Then
                msg.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearer)
            End If
            msg.Content = New StringContent(body, Encoding.UTF8, "application/json")
            Return Await SendAsync(msg, actiune, ct).ConfigureAwait(False)
        End Using
    End Function

    ' GET (+ Authorization: Bearer). Aceleasi reguli de eroare ca PostAsync.
    Private Async Function GetAsync(path As String, actiune As String, ct As CancellationToken,
                                    Optional bearer As String = Nothing) As Task(Of String)
        EnsureConfigured()
        Using msg As New HttpRequestMessage(HttpMethod.Get, path)
            If Not String.IsNullOrEmpty(bearer) Then
                msg.Headers.Authorization = New Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearer)
            End If
            Return Await SendAsync(msg, actiune, ct).ConfigureAwait(False)
        End Using
    End Function

    Private Async Function SendAsync(msg As HttpRequestMessage, actiune As String,
                                     ct As CancellationToken) As Task(Of String)
        Using resp As HttpResponseMessage = Await _http.SendAsync(msg, ct).ConfigureAwait(False)
            Dim respText As String = Await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(False)
            If resp.IsSuccessStatusCode Then Return respText
            ' Non-2xx -> ApiException cu mesajul roman al serverului, codul HTTP si
            ' codul-motiv ("reason"), parsate in ApiErrorBody (comun cu ApiClient).
            Dim body As ApiErrorBody = ApiErrorBody.Parse(respText)
            Dim failure As PasswordPolicyFailure = Nothing
            If String.Equals(body.Reason, "PASSWORD_POLICY_FAILED", StringComparison.Ordinal) Then
                failure = New PasswordPolicyFailure(body.Policy, body.Violations)
            End If
            Throw New ApiException(body.MessageOrFallback(actiune, CInt(resp.StatusCode)),
                                   CInt(resp.StatusCode), body.Reason, failure)
        End Using
    End Function

    ' Fara BaseAddress, caile relative "/api/..." arunca o exceptie criptica de
    ' framework ("An invalid request URI..."); o transformam intr-un mesaj clar pentru
    ' operator. Nu inghite niciodata — arunca ApiException, ca restul stratului.
    Private Sub EnsureConfigured()
        If _http.BaseAddress Is Nothing Then
            Throw New ApiException(
            "Configurație lipsă: adresa serverului nu este setată. Contactați administratorul.")
        End If
    End Sub

    ' ---- DTO-uri de cerere: forteaza cheile lowercase pe care serverul le citeste ----
    ' (serializatorul pastreaza numele verbatim, deci le fixam explicit).
    Private NotInheritable Class UnitsRequest
        <JsonPropertyName("username")> Public Property Username As String
        <JsonPropertyName("password")> Public Property Password As String
    End Class

    Private NotInheritable Class LoginRequest
        <JsonPropertyName("username")> Public Property Username As String
        <JsonPropertyName("password")> Public Property Password As String
        <JsonPropertyName("db_name")> Public Property DbName As String
        <JsonPropertyName("machine")> Public Property Machine As String
    End Class

    Private NotInheritable Class SwitchUnitRequest
        <JsonPropertyName("db_name")> Public Property DbName As String
        <JsonPropertyName("machine")> Public Property Machine As String
    End Class

    Private NotInheritable Class LastSsRequest
        <JsonPropertyName("ss")> Public Property Ss As String
    End Class

    Private NotInheritable Class PasswordCodeRequest
        <JsonPropertyName("current_password")> Public Property CurrentPassword As String
    End Class

    Private NotInheritable Class PasswordChangeRequest
        <JsonPropertyName("current_password")> Public Property CurrentPassword As String
        <JsonPropertyName("code")> Public Property Code As String
        <JsonPropertyName("new_password")> Public Property NewPassword As String
    End Class

    ' ---- DTO-uri de raspuns ----
    Private NotInheritable Class UnitsResponse
        <JsonPropertyName("units")> Public Property Units As List(Of UnitInfo)
        <JsonPropertyName("password_change_required")> Public Property PasswordChangeRequired As Boolean
        <JsonPropertyName("Token")> Public Property Token As String
    End Class

    Private NotInheritable Class PeriodsResponse
        <JsonPropertyName("periods")> Public Property Periods As List(Of PeriodInfo)
    End Class
End Class
