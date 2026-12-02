Option Strict On
Imports System.Threading

''' <summary>
''' The signal that the server is being worked on (slice ME01-47). Every door to the server (<see cref="AdminClient"/>,
''' <see cref="PushService"/>, <see cref="DeploymentPublisher"/>, <see cref="LoginApi"/>) calls <see cref="Begin"/> when it
''' starts and <see cref="Done"/> in its <c>Finally</c>; the windows listen and refuse clicks while it lasts.
''' One counter for all of them: nested or overlapping work raises <see cref="StartWorking"/> once (first in) and
''' <see cref="StopWorking"/> or <see cref="ErrorWorking"/> once (last out).
''' The events are raised on the thread that did the work, which can be a worker thread: listeners marshal to their
''' own thread and read <see cref="IsWorking"/> for the state to apply.
''' </summary>
Public NotInheritable Class ServerWork

    Private Shared _count As Integer

    ''' <summary>The first piece of server work started.</summary>
    Public Shared Event StartWorking()

    ''' <summary>The last piece of server work ended without an error.</summary>
    Public Shared Event StopWorking()

    ''' <summary>The last piece of server work ended with an error, already written to the error log.</summary>
    Public Shared Event ErrorWorking(k_error As Exception)

    Private Sub New()
    End Sub

    ''' <summary>True while any server work is running.</summary>
    Public Shared ReadOnly Property IsWorking As Boolean
        Get
            Return Volatile.Read(_count) > 0
        End Get
    End Property

    ''' <summary>A door starts talking to the server. Pair it with <see cref="Done"/> in a Finally.</summary>
    Public Shared Sub Begin()
        Try
            If Interlocked.Increment(_count) = 1 Then RaiseEvent StartWorking()
        Catch ex As Exception
            ' A listener failed: the work itself must still run (and its Done still pairs with this count).
            GlobalErrorLog.Write("ServerWork.Begin", ex)
        End Try
    End Sub

    ''' <summary>
    ''' A door is finished: <paramref name="k_error"/> is Nothing on success, else the exception the door's Catch has already
    ''' logged. Runs in a Finally, so it never throws: a listener's own failure is logged here.
    ''' </summary>
    Public Shared Sub Done(k_error As Exception)
        Try
            Dim k_left As Integer = Interlocked.Decrement(_count)
            If k_left < 0 Then
                Interlocked.Exchange(_count, 0)
                Throw New InvalidOperationException("ServerWork.Done fara Begin.")
            End If
            If k_left > 0 Then Return
            If k_error Is Nothing Then
                RaiseEvent StopWorking()
            Else
                RaiseEvent ErrorWorking(k_error)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ServerWork.Done", ex)
        End Try
    End Sub

End Class
