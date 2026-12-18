Option Strict On
Imports System.Net.Http
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common

''' <summary>
''' Slice 0097-20: puts the unit of the running robot operation on every request it sends, in the <c>X-Unit</c> header. The server
''' (<c>routes/auth/guard.py</c>) checks that the user has that unit and works the request on it, whatever unit the token points to
''' by then. Outside a queued operation (<see cref="WorkScope.Current"/> is Nothing) nothing is added: the request goes on the
''' unit of the token, as before. A server that does not know the header ignores it.
''' </summary>
''' <remarks>Sits between <see cref="ServerGateHandler"/> and the real handler; the value flows to here through the awaits of the operation (AsyncLocal).</remarks>
Public NotInheritable Class UnitHeaderHandler
    Inherits DelegatingHandler

    ''' <summary>The header the server reads (routes/auth/unit_access.py, <c>UNIT_HEADER</c>).</summary>
    Public Const HeaderName As String = "X-Unit"

    Public Sub New(inner As HttpMessageHandler)
        MyBase.New(inner)
    End Sub

    Protected Overrides Function SendAsync(request As HttpRequestMessage,
                                           cancellationToken As CancellationToken) As Task(Of HttpResponseMessage)
        Try
            Dim k_work As SessionContext = WorkScope.Current
            If k_work IsNot Nothing AndAlso Not String.IsNullOrEmpty(k_work.DbName) AndAlso Not request.Headers.Contains(HeaderName) Then
                request.Headers.TryAddWithoutValidation(HeaderName, k_work.DbName)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("UnitHeaderHandler.SendAsync", ex)
            Throw
        End Try
        Return MyBase.SendAsync(request, cancellationToken)
    End Function
End Class
