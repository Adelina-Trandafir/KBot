Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>One window to photograph: a short file name and how to build it (a Form, or a page to host in one).</summary>
Public NotInheritable Class DpiShotTarget

    Public Sub New(k_name As String, k_create As Func(Of Control))
        ArgumentException.ThrowIfNullOrWhiteSpace(k_name)
        ArgumentNullException.ThrowIfNull(k_create)
        Name = k_name
        Create = k_create
    End Sub

    Public ReadOnly Property Name As String
    Public ReadOnly Property Create As Func(Of Control)

End Class

''' <summary>
''' Photo mode of the DPI check (slice 0066-04, run by <c>tools\DpiShots\Run-DpiShots.ps1</c>, once per
''' Windows scale). Opens the probe (stamped 96 / 120 / 144) and then each real window it is given,
''' saves a picture of each into the folder, appends the numbers to <c>Logs\dpi_report.txt</c> -- for
''' a real window: the field heights of every table row and the controls its tables cut -- and returns.
''' A window that throws is written into <c>errors.txt</c> and the run goes on. A window that shows a
''' message box blocks until the script's time limit ends the process.
''' </summary>
Public NotInheritable Class DpiShotRunner

    Private Sub New()
    End Sub

    Public Shared Sub Run(k_folder As String, k_targets As IEnumerable(Of DpiShotTarget))
        Try
            ArgumentException.ThrowIfNullOrWhiteSpace(k_folder)
            ArgumentNullException.ThrowIfNull(k_targets)
            Directory.CreateDirectory(k_folder)
            RunProbes(k_folder)
            For Each k_target As DpiShotTarget In k_targets
                Shoot(k_folder, k_target)
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("DpiShotRunner.Run", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Draws the window into a PNG (the whole window, also what the screen would cut).</summary>
    Friend Shared Sub SavePicture(k_form As Form, k_file As String)
        Try
            Using k_bmp As New Bitmap(Math.Max(1, k_form.Width), Math.Max(1, k_form.Height))
                k_form.DrawToBitmap(k_bmp, New Rectangle(0, 0, k_bmp.Width, k_bmp.Height))
                k_bmp.Save(k_file, ImageFormat.Png)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("DpiShotRunner.SavePicture", ex)
            Throw
        End Try
    End Sub

    Private Shared Function Percent(k_c As Control) As String
        Return CInt(Math.Round(k_c.DeviceDpi * 100 / 96.0)).ToString(CultureInfo.InvariantCulture) & "pct"
    End Function

    Private Shared Sub RunProbes(k_folder As String)
        For Each k_stamp As Integer In New Integer() {96, 120, 144}
            Try
                Using k_probe As New DpiProbeForm(k_stamp)
                    k_probe.CaptureTo = Path.Combine(k_folder, Percent(k_probe) & "_probe_" & k_stamp & ".png")
                    k_probe.ShowDialog()
                    If k_probe.MeasuredLines.Count > 0 Then DpiReportStore.Append(k_probe.MeasuredLines)
                End Using
            Catch ex As Exception
                Fail(k_folder, "probe " & k_stamp, ex)
            End Try
        Next
    End Sub

    ' A form is shown as it is; a page (UserControl) is put in a themed window of its own size.
    Private Shared Sub Shoot(k_folder As String, k_target As DpiShotTarget)
        Try
            Dim k_content As Control = k_target.Create.Invoke()
            Dim k_form As Form = TryCast(k_content, Form)
            If k_form Is Nothing Then k_form = Host(k_content)
            Using k_form
                Dim k_problem As Exception = Nothing
                AddHandler k_form.Shown,
                    Sub()
                        ' Two turns of the message loop: theme, text size and the table passes are done.
                        k_form.BeginInvoke(Sub() k_form.BeginInvoke(
                            Sub()
                                Try
                                    k_form.PerformLayout()
                                    SavePicture(k_form, Path.Combine(k_folder, Percent(k_form) & "_" & k_target.Name & ".png"))
                                    DpiReportStore.Append(CheckWindow(k_target.Name, k_form))
                                Catch ex As Exception
                                    k_problem = ex
                                Finally
                                    k_form.Close()
                                End Try
                            End Sub))
                    End Sub
                k_form.ShowDialog()
                If k_problem IsNot Nothing Then Fail(k_folder, k_target.Name, k_problem)
            End Using
        Catch ex As Exception
            Fail(k_folder, k_target.Name, ex)
        End Try
    End Sub

    ' The room a page has inside the application on a full screen, logical px: a host only as big as
    ' the page's designer size cut fields that the real window shows.
    Private Const HostLogicalWidth As Integer = 1500
    Private Const HostLogicalHeight As Integer = 850

    Private Shared Function Host(k_page As Control) As Form
        Dim k_form As New KBotThemedForm() With {.ShowInTaskbar = False, .StartPosition = FormStartPosition.CenterScreen}
        k_form.AutoScaleMode = AutoScaleMode.None   ' the page scales itself; the host only gives it room
        Dim k_scale As Double = k_form.DeviceDpi / 96.0
        k_form.ClientSize = New Size(Math.Max(k_page.Width, CInt(HostLogicalWidth * k_scale)),
                                     Math.Max(k_page.Height, CInt(HostLogicalHeight * k_scale)))
        k_page.Dock = DockStyle.Fill
        k_form.Controls.Add(k_page)
        Return k_form
    End Function

    Private Shared Sub Fail(k_folder As String, k_what As String, ex As Exception)
        GlobalErrorLog.Write("DpiShotRunner." & k_what, ex)
        File.AppendAllText(Path.Combine(k_folder, "errors.txt"), k_what & ": " & ex.ToString() & vbCrLf)
    End Sub

    ' ── The numbers of a real window ─────────────────────────────────────────────

    Private Shared Function CheckWindow(k_name As String, k_form As Form) As List(Of String)
        Dim k_lines As New List(Of String)() From {
            "", "=== WINDOW " & k_name & " | DeviceDpi " & k_form.DeviceDpi & " | client " & k_form.ClientSize.Width & "x" & k_form.ClientSize.Height & " ==="}
        Dim k_fails As Integer = CheckTables(k_form, k_lines)
        k_lines.Add("--- window " & k_name & ": " & k_fails & " FAIL ---")
        Return k_lines
    End Function

    Private Shared Function CheckTables(k_c As Control, k_lines As List(Of String)) As Integer
        Dim k_fails As Integer = 0
        Dim k_t As KBotTableLayoutPanel = TryCast(k_c, KBotTableLayoutPanel)
        If k_t IsNot Nothing AndAlso k_t.Visible Then
            For k_row As Integer = 0 To k_t.RowStyles.Count - 1
                Dim k_min As Integer = Integer.MaxValue
                Dim k_max As Integer = 0
                Dim k_count As Integer = 0
                Dim k_sb As New StringBuilder()
                For Each k_child As Control In k_t.Controls
                    If Not k_child.Visible OrElse k_t.GetRow(k_child) <> k_row OrElse k_t.GetRowSpan(k_child) <> 1 OrElse Not DpiMeasure.IsField(k_child) Then Continue For
                    k_count += 1
                    k_min = Math.Min(k_min, k_child.Height)
                    k_max = Math.Max(k_max, k_child.Height)
                    If k_sb.Length > 0 Then k_sb.Append(", ")
                    k_sb.Append(k_child.Name).Append(" ").Append(k_child.Height)
                Next
                If k_count = 0 Then Continue For
                Dim k_bad As Boolean = k_count > 1 AndAlso k_max - k_min > 1
                If k_bad Then k_fails += 1
                k_lines.Add("  [" & If(k_bad, "FAIL", "OK") & "] ROW-FIELDS " & k_t.Name & " row " & k_row & ": " & k_sb.ToString())
            Next
            For Each k_child As Control In k_t.Controls
                If Not k_child.Visible Then Continue For
                Dim k_cut As Integer = k_child.Bottom - k_t.ClientSize.Height
                Dim k_cutX As Integer = k_child.Right - k_t.ClientSize.Width
                If (k_cut > 0 OrElse k_cutX > 0) AndAlso Not k_t.AutoScroll Then
                    k_fails += 1
                    k_lines.Add("  [FAIL] CLIPPED " & k_t.Name & "." & k_child.Name & " cut by " & Math.Max(0, k_cutX) & " px right, " & Math.Max(0, k_cut) & " px bottom")
                End If
            Next
        End If
        For Each k_inner As Control In k_c.Controls
            k_fails += CheckTables(k_inner, k_lines)
        Next
        Return k_fails
    End Function

End Class
