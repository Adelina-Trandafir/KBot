Option Strict On
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.App
Imports KBot.Common
Imports Xunit

''' <summary>
''' Slice 0097-16: the settings pages that talk to the server do it through the re-login gate, so a session the server no longer
''' knows is renewed and the call repeated with the new token. No window is shown: the pages are built and activated off screen.
''' </summary>
Public Class SetariReauthTests

    ' Refuses the old token the way the server does, accepts any other one.
    Private NotInheritable Class ExpiredTokenHandler
        Inherits HttpMessageHandler

        Public ReadOnly Property Calls As New List(Of String)()

        Protected Overrides Function SendAsync(request As HttpRequestMessage,
                                               cancellationToken As CancellationToken) As Task(Of HttpResponseMessage)
            Dim k_token As String = request.Headers.Authorization?.Parameter
            SyncLock Calls
                Calls.Add(request.RequestUri.AbsolutePath & " " & k_token)
            End SyncLock
            Dim k_expired As Boolean = String.Equals(k_token, "tok-old", StringComparison.Ordinal)
            Dim k_body As String = If(k_expired, "{""error"":""Sesiune necunoscută."",""reason"":""TOKEN_UNKNOWN""}", "{}")
            Return Task.FromResult(New HttpResponseMessage(If(k_expired, HttpStatusCode.Unauthorized, HttpStatusCode.OK)) With {
                .Content = New StringContent(k_body, Encoding.UTF8, "application/json")
            })
        End Function
    End Class

    ' What KbotForm.WithReauth does, without the login window: on a 401, a fresh token and one retry.
    Private Shared Function RenewingGate(k_session As SessionContext) As ReauthGate
        Return New ReauthGate(
            Async Function(k_action) As Task(Of Object)
                Try
                    Return Await k_action()
                Catch ex As ApiException When ex.StatusCode.GetValueOrDefault() = 401
                    k_session.Token = "tok-new"
                End Try
                Return Await k_action()
            End Function)
    End Function

    Private Shared Sub RunSta(k_body As Action)
        Dim k_failure As Exception = Nothing
        Dim k_thread As New Thread(Sub()
                                       Try
                                           k_body()
                                       Catch ex As Exception
                                           k_failure = ex
                                       End Try
                                   End Sub)
        k_thread.SetApartmentState(ApartmentState.STA)
        k_thread.Start()
        k_thread.Join()
        If k_failure IsNot Nothing Then Throw k_failure
    End Sub

    Private Shared Sub PumpUntil(k_done As Func(Of Boolean))
        Dim k_clock As Stopwatch = Stopwatch.StartNew()
        While Not k_done() AndAlso k_clock.Elapsed < TimeSpan.FromSeconds(10)
            Application.DoEvents()
            Thread.Sleep(10)
        End While
    End Sub

    Private Shared Sub AssertRenewedAndRepeated(k_makeView As Func(Of ApiClient, ReauthGate, ISetariView))
        RunSta(Sub()
                   Dim k_handler As New ExpiredTokenHandler()
                   Dim k_session As New SessionContext() With {.Token = "tok-old"}
                   Dim k_http As New HttpClient(k_handler) With {.BaseAddress = New Uri("http://localhost/")}
                   Dim k_api As New ApiClient(k_http, New ApiOptions(), k_session)
                   Dim k_view As ISetariView = k_makeView(k_api, RenewingGate(k_session))
                   Dim k_idle As Boolean = False
                   AddHandler k_view.BusyChanged, Sub(k_busy) k_idle = Not k_busy
                   Using DirectCast(k_view, Control)
                       k_view.Activated()
                       PumpUntil(Function() k_idle)
                   End Using

                   Assert.True(k_handler.Calls.Count >= 2, "The refused call was not repeated.")
                   Assert.EndsWith(" tok-old", k_handler.Calls(0))
                   Assert.Equal(k_handler.Calls(0).Replace("tok-old", "tok-new"), k_handler.Calls(1))
               End Sub)
    End Sub

    <Fact>
    Public Sub Finantare_page_renews_the_session_and_repeats_the_call()
        AssertRenewedAndRepeated(Function(k_api, k_gate) New SetariFinantareView(k_api, k_gate))
    End Sub

    <Fact>
    Public Sub Semnare_ddf_page_renews_the_session_and_repeats_the_call()
        AssertRenewedAndRepeated(Function(k_api, k_gate) New SetariSemnareDdfView(k_api, k_gate))
    End Sub

End Class
