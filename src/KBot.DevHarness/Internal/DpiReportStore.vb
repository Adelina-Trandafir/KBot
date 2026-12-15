Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Text
Imports KBot.Common

''' <summary>
''' The file of the DPI report (slice 0066-04): <c>&lt;AppDir&gt;\Logs\dpi_report.txt</c>. Every run
''' APPENDS its sections, so the same file collects 100 %, 125 % and 150 % one after another; nothing
''' ever deletes it by itself -- only <see cref="Delete"/>, from the button of the report window.
''' </summary>
Friend NotInheritable Class DpiReportStore

    Private Sub New()
    End Sub

    ''' <summary>Where the report lives.</summary>
    Friend Shared ReadOnly Property FilePath As String
        Get
            Return Path.Combine(AppContext.BaseDirectory, "Logs", "dpi_report.txt")
        End Get
    End Property

    ''' <summary>Adds lines at the end of the file; the file and its folder are created when missing.</summary>
    Friend Shared Sub Append(k_lines As IEnumerable(Of String))
        Try
            Dim k_dir As String = Path.GetDirectoryName(FilePath)
            If Not String.IsNullOrEmpty(k_dir) Then Directory.CreateDirectory(k_dir)
            File.AppendAllLines(FilePath, k_lines, New UTF8Encoding(False))
        Catch ex As Exception
            GlobalErrorLog.Write("DpiReportStore.Append", ex)
            Throw
        End Try
    End Sub

    ''' <summary>The whole report, or an empty string when there is none.</summary>
    Friend Shared Function ReadAll() As String
        Try
            If Not File.Exists(FilePath) Then Return String.Empty
            Return File.ReadAllText(FilePath, Encoding.UTF8)
        Catch ex As Exception
            GlobalErrorLog.Write("DpiReportStore.ReadAll", ex)
            Throw
        End Try
    End Function

    ''' <summary>True when a report file exists.</summary>
    Friend Shared Function Exists() As Boolean
        Return File.Exists(FilePath)
    End Function

    ''' <summary>Deletes the report. Nothing happens when there is none.</summary>
    Friend Shared Sub Delete()
        Try
            If File.Exists(FilePath) Then File.Delete(FilePath)
        Catch ex As Exception
            GlobalErrorLog.Write("DpiReportStore.Delete", ex)
            Throw
        End Try
    End Sub

End Class
