Option Strict On
Imports System.Runtime.ExceptionServices

''' <summary>The answer of <c>schema-dump</c>: where the server left the dump file and how big it is.</summary>
Public Class SchemaDumpResult
    Public Property Db As String = String.Empty
    Public Property Table As String = String.Empty
    Public Property Data As Boolean
    Public Property Path As String = String.Empty
    Public Property Size As Long
End Class

''' <summary>
''' SLICE-ME24-01: saves the dump of a database or of one table on this PC: the server makes the file (<c>schema-dump</c>, mariadb-dump), it is
''' brought over SFTP and then removed from the server.
''' </summary>
Public NotInheritable Class SchemaDumpRunner

    ''' <summary>How long the server may take to write the dump before the program gives up waiting.</summary>
    Private Const TimeoutSeconds As Integer = 1800

    Private Sub New()
    End Sub

    ''' <summary>Returns the size of the saved file. <paramref name="k_table"/> empty = the whole database.</summary>
    Public Shared Async Function SaveAsync(k_client As AdminClient, k_db As String, k_table As String, k_withData As Boolean, k_localPath As String) As Task(Of Long)
        Try
            Dim k_args As New List(Of String) From {"--db", k_db}
            If Not String.IsNullOrEmpty(k_table) Then k_args.AddRange({"--table", k_table})
            If k_withData Then k_args.Add("--data")
            Dim k_result As SchemaDumpResult = Await k_client.CallSideAsync(Of SchemaDumpResult)(TimeoutSeconds, "schema-dump", k_args.ToArray())
            If String.IsNullOrEmpty(k_result.Path) Then Throw New AdminException("Serverul nu a spus unde a scris fișierul.")
            ' The file leaves the server whether the download worked or not (VB has no Await inside Finally).
            Dim k_failed As ExceptionDispatchInfo = Nothing
            Try
                Await k_client.DownloadFileAsync(k_result.Path, k_localPath)
            Catch ex As Exception
                k_failed = ExceptionDispatchInfo.Capture(ex)   ' logged by DownloadFileAsync, thrown again below
            End Try
            Await RemoveFromServerAsync(k_client, k_result.Path)
            k_failed?.Throw()
            Return New IO.FileInfo(k_localPath).Length
        Catch ex As Exception
            GlobalErrorLog.Write("SchemaDumpRunner.SaveAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>Best effort: a file that cannot be removed now is logged and removed by a later <c>schema-dump</c>; the download stands.</summary>
    Private Shared Async Function RemoveFromServerAsync(k_client As AdminClient, k_remotePath As String) As Task
        Try
            Await k_client.DeleteRemoteAsync(k_remotePath)
        Catch ex As Exception
            GlobalErrorLog.Write("SchemaDumpRunner.RemoveFromServerAsync", ex)
        End Try
    End Function

End Class
