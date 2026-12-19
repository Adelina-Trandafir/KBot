#If DEBUG Then
Option Strict On
Imports System.IO
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls

''' <summary>ADB0-07. A local ORD copy, the real PDFV2 viewer and the production CFP configuration dialog.</summary>
Public NotInheritable Class CfpStampHarnessForm
    Private ReadOnly p_viewer As PdfV2Viewer
    Private ReadOnly p_log As Action(Of String)
    Private p_copyPath As String
    Private p_busy As Boolean

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(p_report As Action(Of String))
        InitializeComponent()
        p_log = p_report
        p_viewer = New PdfV2Viewer(p_host, Nothing) With {.SaveTrapEnabled = True, .LockAfterSave = True}
        AddHandler p_viewer.DocumentSaved, AddressOf DocumentSaved
        AddHandler p_viewer.SaveTrapFailed, AddressOf SaveFailed
        Write("Configurează aspectul CFP în Adobe, apoi deschide o ordonanțare locală. Proba semnează o copie, fără conexiune la server.")
        Write("După semnătura 3, redeschide copia și verifică aspectul vizual și integritatea semnăturilor. În PDFV2, salvarea blochează documentul până la redeschidere.")
    End Sub

    Private Async Sub OpenClick(p_sender As Object, p_event As EventArgs) Handles p_btnOpen.Click
        Try
            Using p_dialog As New OpenFileDialog With {.Filter = "Ordonanțare PDF (*.pdf)|*.pdf", .CheckFileExists = True}
                If p_dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                SetBusy(True)
                Await p_viewer.ClearAsync()
                Dim p_source As String = p_dialog.FileName
                TempPdfStore.EnsureRoot()
                p_copyPath = TempPdfStore.PathFor("ORD-CFP-BANC-" & Guid.NewGuid().ToString("N") & ".pdf")
                File.Copy(p_source, p_copyPath)
                Write("Sursă: " & p_source)
                Write("Copie de probă: " & p_copyPath)
                Await OpenCopyAsync()
                ReadReport()
            End Using
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampHarnessForm.OpenClick", p_error)
            Write(p_error.Message)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Async Sub ConfigureClick(p_sender As Object, p_event As EventArgs) Handles p_btnConfigure.Click
        Try
            SetBusy(True)
            Await p_viewer.ClearAsync()
            Using p_dialog As New CfpSignatureForm("Unitate proba", "Rol proba", "Titular proba", 2, "000")
                p_dialog.ShowDialog(Me)
            End Using
            If Not String.IsNullOrEmpty(p_copyPath) Then Await OpenCopyAsync()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampHarnessForm.ConfigureClick", p_error)
            Write(p_error.Message)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Async Sub ReopenClick(p_sender As Object, p_event As EventArgs) Handles p_btnReopen.Click
        Try
            If String.IsNullOrEmpty(p_copyPath) Then Return
            SetBusy(True)
            Await p_viewer.ClearAsync()
            Await OpenCopyAsync()
            ReadReport()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampHarnessForm.ReopenClick", p_error)
            Write(p_error.Message)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Async Function OpenCopyAsync() As Task
        Dim p_result As AcroPdfResult = Await p_viewer.ShowDocumentAsync(p_copyPath)
        p_lblFile.Text = If(p_result.Succeeded, p_copyPath, p_result.Message)
        Write(If(p_result.Succeeded, "Copia ORD este deschisă.", p_result.Message))
    End Function

    Private Sub ReadClick(p_sender As Object, p_event As EventArgs) Handles p_btnRead.Click
        ReadReport()
    End Sub

    Private Sub ReadReport()
        Try
            If String.IsNullOrEmpty(p_copyPath) OrElse Not File.Exists(p_copyPath) Then Return
            For Each p_line As String In PdfSignatureReport.Lines("ORD local", SignedPdfFiles.ReadShared(p_copyPath), "ORD")
                Write(p_line)
            Next
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampHarnessForm.ReadReport", p_error)
            Write("Fișierul nu poate fi citit încă: " & p_error.Message)
        End Try
    End Sub

    Private Sub DocumentSaved(p_path As String)
        Write("Adobe a trecut de dialogul de salvare: " & p_path & ". Recitește după confirmarea PIN-ului sau redeschide copia.")
    End Sub

    Private Sub SaveFailed(p_reason As String)
        Write("Salvarea Adobe a fost oprită: " & p_reason)
    End Sub

    Private Sub SetBusy(p_value As Boolean)
        Try
            p_busy = p_value
            If IsDisposed OrElse Disposing Then Return
            p_btnConfigure.Enabled = Not p_value
            p_btnOpen.Enabled = Not p_value
            p_btnReopen.Enabled = Not p_value AndAlso Not String.IsNullOrEmpty(p_copyPath)
            p_btnRead.Enabled = p_btnReopen.Enabled
            p_btnPass.Enabled = Not p_value
            p_btnFail.Enabled = Not p_value
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampHarnessForm.SetBusy", p_error)
            Write(p_error.Message)
        End Try
    End Sub

    Private Sub Write(p_message As String)
        Try
            If IsDisposed OrElse Disposing Then Return
            If InvokeRequired Then
                If IsHandleCreated Then BeginInvoke(New Action(Of String)(AddressOf Write), p_message)
                Return
            End If
            p_txtLog.AppendText(DateTime.Now.ToString("HH:mm:ss") & "  " & p_message & Environment.NewLine)
            p_log?.Invoke(p_message)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampHarnessForm.Write", p_error)
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(p_event As FormClosingEventArgs)
        Try
            If p_busy Then p_event.Cancel = True
            MyBase.OnFormClosing(p_event)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampHarnessForm.OnFormClosing", p_error)
            p_event.Cancel = True
            Write(p_error.Message)
        End Try
    End Sub

    Private Sub ShutDown()
        If p_viewer Is Nothing Then Return
        Try
            RemoveHandler p_viewer.DocumentSaved, AddressOf DocumentSaved
            RemoveHandler p_viewer.SaveTrapFailed, AddressOf SaveFailed
            p_viewer.Dispose()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampHarnessForm.ShutDown", p_error)
        End Try
    End Sub
End Class
#End If
