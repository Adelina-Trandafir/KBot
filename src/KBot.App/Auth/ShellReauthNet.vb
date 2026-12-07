Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common

''' <summary>
''' Slice 0097-16: installs a window's re-login net as <see cref="ShellReauth.Gate"/> and takes it back when the window closes.
''' Two things the net adds to the window's own: the call is moved to the window's thread (the FOREXE requests come from another one,
''' and only that thread may open the login window), and nothing is repeated on another unit than the one the call was made for.
''' </summary>
Friend NotInheritable Class ShellReauthNet

    ''' <summary>Called from the window's Load, on its thread.</summary>
    Friend Shared Sub Install(k_window As Form, k_session As SessionContext,
                              k_withReauth As Func(Of Func(Of Task(Of Object)), Task(Of Object)))
        Try
            Dim k_ui As SynchronizationContext = SynchronizationContext.Current
            Dim k_gate As New ReauthGate(
                Function(k_action)
                    Dim k_sameUnit As Func(Of Task(Of Object)) = SameUnit(k_session, k_action)
                    Return OnThread(k_ui, Function() k_withReauth(k_sameUnit))
                End Function)
            ShellReauth.Gate = k_gate
            AddHandler k_window.FormClosed,
                Sub()
                    If ReferenceEquals(ShellReauth.Gate, k_gate) Then ShellReauth.Gate = ReauthGate.Direct
                End Sub
        Catch ex As Exception
            GlobalErrorLog.Write("ShellReauthNet.Install", ex)
        End Try
    End Sub

    ' A login typed in the window may pick another unit: what the caller holds belongs to the unit it was made for.
    Private Shared Function SameUnit(k_session As SessionContext, k_action As Func(Of Task(Of Object))) As Func(Of Task(Of Object))
        Dim k_unit As String = k_session.DbName
        Return Function()
                   If Not String.Equals(k_session.DbName, k_unit, StringComparison.Ordinal) Then
                       Throw New ApiException("Reconectarea s-a făcut pe altă unitate; nu s-a trimis nimic.", 401)
                   End If
                   Return k_action()
               End Function
    End Function

    Private Shared Function OnThread(k_ui As SynchronizationContext, k_run As Func(Of Task(Of Object))) As Task(Of Object)
        If k_ui Is Nothing OrElse ReferenceEquals(SynchronizationContext.Current, k_ui) Then Return k_run()
        Dim k_source As New TaskCompletionSource(Of Object)(TaskCreationOptions.RunContinuationsAsynchronously)
        k_ui.Post(
            Async Sub(k_state As Object)
                Try
                    k_source.SetResult(Await k_run())
                Catch ex As Exception
                    k_source.SetException(ex)
                End Try
            End Sub, Nothing)
        Return k_source.Task
    End Function

End Class
