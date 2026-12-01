Option Strict On
Imports System.IO

''' <summary>
''' Slice ME09-01: everything the «Interogari unice» page shows in its log panel, appended to <c>&lt;AppDir&gt;\Logs\interogari_unice.log</c>,
''' so the error of a run that stopped (for example <c>Duplicate entry '...'</c>) is still there after the panel is cleared.
''' A trace must never break the work it traces, so a failed write is dropped.
''' </summary>
Public Module OnceLog

    Private ReadOnly Gate As New Object()

    Public Sub Write(k_text As String)
        Try
            SyncLock Gate
                Dim k_dir As String = Path.Combine(AppContext.BaseDirectory, "Logs")
                Directory.CreateDirectory(k_dir)
                File.AppendAllText(Path.Combine(k_dir, "interogari_unice.log"),
                                   DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", Globalization.CultureInfo.InvariantCulture) & "  " & k_text & Environment.NewLine)
            End SyncLock
        Catch ex As IOException
            ' Dropped on purpose: see the summary.
        Catch ex As UnauthorizedAccessException
            ' Dropped on purpose: see the summary.
        End Try
    End Sub

End Module
