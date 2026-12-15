Option Strict On
Imports System.Diagnostics
Imports System.IO
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' The window of the DPI report (slice 0066-04). One button opens the probe window three times,
''' once for each dpi it pretends to have been saved at (96, 120, 144), reads what each one looks
''' like on THIS screen and APPENDS the numbers to <c>&lt;AppDir&gt;\Logs\dpi_report.txt</c>. Run it
''' on the 100 %, 125 % and 150 % screens (or after changing the Windows scale and signing in
''' again), keep the file, and read it. The file is never deleted by itself: the delete button is
''' the only way.
''' </summary>
Public NotInheritable Class DpiReportForm

    Private Const ReportTitle As String = "Raport DPI"
    Private ReadOnly _log As Action(Of String)

    Public Sub New(k_log As Action(Of String))
        _log = k_log
        InitializeComponent()
    End Sub

    ' UI boundary (Load): show what the file already holds.
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Try
            LoadReport(k_scrollToEnd:=True)
        Catch ex As Exception
            GlobalErrorLog.Write("DpiReportForm.OnLoad", ex)
        End Try
    End Sub

    ' ── Buttons ──────────────────────────────────────────────────────────────────

    ' UI boundary: a failed run is told to the operator and leaves the file as it was.
    Private Sub btnRun_Click(sender As Object, e As EventArgs) Handles btnRun.Click
        Try
            SetBusy(True)
            For Each k_stamp As Integer In New Integer() {96, 120, 144}
                Using k_probe As New DpiProbeForm(k_stamp)
                    k_probe.ShowDialog(Me)
                    If k_probe.MeasuredLines.Count > 0 Then DpiReportStore.Append(k_probe.MeasuredLines)
                    If _log IsNot Nothing Then _log("probe stamp " & k_stamp & ": " & k_probe.MeasuredLines.Count & " lines")
                End Using
            Next
            LoadReport(k_scrollToEnd:=True)
        Catch ex As Exception
            GlobalErrorLog.Write("DpiReportForm.btnRun_Click", ex)
            KBotMessage.Show(Me, "Măsurătorile nu s-au putut face: " & ex.Message, ReportTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If Not DpiReportStore.Exists() Then
                KBotMessage.Show(Me, "Nu există niciun raport de șters.", ReportTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_answer As DialogResult = KBotMessage.Show(Me, "Ștergi raportul DPI? Toate măsurătorile strânse până acum se pierd.", ReportTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If k_answer <> DialogResult.Yes Then Return
            DpiReportStore.Delete()
            LoadReport(k_scrollToEnd:=False)
        Catch ex As Exception
            GlobalErrorLog.Write("DpiReportForm.btnDelete_Click", ex)
            KBotMessage.Show(Me, "Raportul nu s-a putut șterge: " & ex.Message, ReportTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Try
            LoadReport(k_scrollToEnd:=True)
        Catch ex As Exception
            GlobalErrorLog.Write("DpiReportForm.btnReload_Click", ex)
            KBotMessage.Show(Me, "Raportul nu s-a putut citi: " & ex.Message, ReportTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnOpenFolder_Click(sender As Object, e As EventArgs) Handles btnOpenFolder.Click
        Try
            Dim k_folder As String = Path.GetDirectoryName(DpiReportStore.FilePath)
            If String.IsNullOrEmpty(k_folder) Then Return
            Directory.CreateDirectory(k_folder)
            Process.Start(New ProcessStartInfo("explorer.exe", """" & k_folder & """") With {.UseShellExecute = True})
        Catch ex As Exception
            GlobalErrorLog.Write("DpiReportForm.btnOpenFolder_Click", ex)
            KBotMessage.Show(Me, "Folderul nu s-a putut deschide: " & ex.Message, ReportTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── Helpers ──────────────────────────────────────────────────────────────────

    Private Sub SetBusy(k_busy As Boolean)
        btnRun.Enabled = Not k_busy
        btnDelete.Enabled = Not k_busy
        btnReload.Enabled = Not k_busy
        btnOpenFolder.Enabled = Not k_busy
    End Sub

    Private Sub LoadReport(k_scrollToEnd As Boolean)
        Dim k_text As String = DpiReportStore.ReadAll()
        txtReport.Text = k_text
        If k_scrollToEnd Then
            txtReport.SelectionStart = txtReport.TextLength
            txtReport.ScrollToCaret()
        End If
        Dim k_runs As Integer = 0
        Dim k_at As Integer = k_text.IndexOf("=== RUN", StringComparison.Ordinal)
        While k_at >= 0
            k_runs += 1
            k_at = k_text.IndexOf("=== RUN", k_at + 1, StringComparison.Ordinal)
        End While
        lblInfo.Text = DpiReportStore.FilePath & "  |  " & k_runs & " rulări  |  " & (k_text.Length \ 1024) & " KB" &
                       If(DpiReportStore.Exists(), String.Empty, "  |  nu există încă")
    End Sub

End Class
