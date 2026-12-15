Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Forexe
Imports KBot.Theming

''' <summary>
''' Slice AV25-01: the work of the «Finantare.Org» button of the «Clasificatii» window.
''' <list type="number">
''' <item>The Excel files already on disk are taken as they are; the robot brings only the versions that are not there (the first time: all of
''' them), like the page «Finantare.Org» of Settings does with the XML.</item>
''' <item>Every version is read from its Excel (the four quarters of each line) and saved on the server: the whole budget for the initial
''' version, only the influences («Download influente excel») for a rectification (slice AV25-06).</item>
''' <item>They are compared with the classifications K-BOT holds for the year (<see cref="FinantareComparator"/>).</item>
''' <item>Only when something differs, the window of differences opens. Nothing is written into the classifications until the operator
''' presses «Preia» in it (slice AV25-06).</item>
''' </list>
''' </summary>
Public NotInheritable Class FinantareClasificatiiFlow

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Runs the whole thing. Never throws: a failure is told to the operator (a robot that fails half way does not hide what is already on
    ''' disk, which is compared all the same). <paramref name="k_report"/> (slice AV25-02) shows what happens and how far it is in the robot's
    ''' progress bar: the robot's steps up to 70 %, saving on the server up to 95 %, then the comparison.
    ''' </summary>
    Public Shared Async Function RunAsync(k_owner As IWin32Window, k_api As INomenclatoareApi, k_finantare As IFinantareApi,
                                          k_gate As ReauthGate, k_an As Integer,
                                          Optional k_report As RobotWorkReport = Nothing,
                                          Optional k_skipUnitCheck As Boolean = False) As Task
        Const k_caption As String = "Finantare.Org"
        Try
            ArgumentNullException.ThrowIfNull(k_api)
            ArgumentNullException.ThrowIfNull(k_finantare)
            ArgumentNullException.ThrowIfNull(k_gate)
            ' Every phase goes to the progress bar AND to the journal of the robot (console + Logs), so a stop can be read afterwards.
            Dim k_say As Action(Of String, Integer) =
                Sub(k_text As String, k_percent As Integer)
                    k_report?.Show.Invoke(k_text, k_percent)
                    k_report?.Logger?.LogOperator(k_text, LogLevel.Info)
                End Sub
            k_say("Finantare.Org: verific serverul", 2)

            ' The unit's own fiscal code: only its budget is taken, and a file of another unit stops the run.
            Dim k_istoric As FinantareTrimIstoric = Await k_gate.RunAsync(
                Function() k_finantare.GetFinantareTrimAsync(CancellationToken.None)).ConfigureAwait(True)
            ' The demo database (k_skipUnitCheck) works with the account of another unit on purpose: no code is checked there, not even a missing one.
            If k_istoric.CuiUnitate.Length = 0 AndAlso Not k_skipUnitCheck Then
                k_report?.Finish.Invoke()
                KBotMessage.Show(Owner(k_owner), "Unitatea nu are cod fiscal în datele ei, deci nu se poate verifica al cui este bugetul.",
                                 k_caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim k_problems As New List(Of String)()
            ' Slice AV25-04: what is new is decided by ORG_Buget on the server (IdSalvate), never by files on disk; the files are deleted after use.
            Dim k_versions As New List(Of FinantareVersiune)()
            Dim k_known As New HashSet(Of Integer)(k_istoric.IdSalvate)

            ' What the robot says, turned into text and percent: «Descarc N versiuni» gives the total, every «Versiunea ...» line the one it is on.
            Dim k_total As Integer = 0
            Dim k_started As Integer = 0
            Dim k_robotSays As Action(Of String) =
                Sub(k_text As String)
                    If String.IsNullOrWhiteSpace(k_text) Then Return
                    ' The footer is short: only a few short texts, never the robot's own (long) lines; those are in the journal.
                    Dim k_count As Match = Regex.Match(k_text, "^Descarc (\d+) versiun")
                    If k_count.Success Then
                        k_total = Integer.Parse(k_count.Groups(1).Value, CultureInfo.InvariantCulture)
                        k_say($"Finantare.Org: {k_total} de adus", 5)
                    ElseIf k_text.StartsWith("Versiunea ", StringComparison.Ordinal) Then
                        k_started += 1
                        k_say($"Finantare.Org: descarc {k_started}/{k_total}", If(k_total > 0, 5 + CInt(65 * (k_started - 1) / k_total), 5))
                    ElseIf k_text.StartsWith("Încep descărcarea", StringComparison.Ordinal) Then
                        k_say("Finantare.Org: conectare", 4)
                    End If
                End Sub

            Dim k_reused As Boolean = False
#If DEBUG Then
            ' Slice AV25-05 (Debug only): the files of the last run stay on disk; the operator may use them instead of the robot.
            Dim k_kept As FinantareDescarcare = AskReuseKept(k_owner, k_caption)
            If k_kept IsNot Nothing Then
                k_versions.AddRange(k_kept.Versiuni)
                k_reused = True
                k_report?.Logger?.LogOperator("Finantare.Org: se folosesc fișierele de pe disc, fără o descărcare nouă.", LogLevel.Info)
            Else
                FinantareExcelRobot.DeleteFiles()   ' a new download replaces the kept one
            End If
#End If

            If Not k_reused Then
                ' A robot that fails stops here: the problem is shown, nothing else is read.
                Try
                    k_say("Finantare.Org: pornesc robotul", 3)
                    Dim k_run As FinantareDescarcare = Await FinantareExcelRobot.DownloadAsync(
                        k_finantare, k_known, k_istoric.CuiUnitate, CancellationToken.None, k_robotSays, k_report?.Logger,
                        Not k_skipUnitCheck).ConfigureAwait(True)
                    If k_run.Eroare.Length > 0 Then k_problems.Add(k_run.Eroare)
                    k_versions.AddRange(k_run.Versiuni)
                Catch ex As Exception
                    GlobalErrorLog.Write("FinantareClasificatiiFlow.RunAsync.Robot", ex)
                    k_report?.Logger?.LogError("Finantare.Org: robotul s-a oprit: " & ex.Message)
                    k_problems.Add(ex.Message)
                End Try
            End If

            k_say("Finantare.Org: citesc fișierele", 72)
            Dim k_read As New List(Of FinantareVersiuneCitita)()
            For Each k_version As FinantareVersiune In k_versions
                Try
                    k_read.Add(ReadVersion(k_version))
                Catch ex As Exception
                    GlobalErrorLog.Write("FinantareClasificatiiFlow.RunAsync.Read", ex)
                    k_problems.Add($"«{k_version.Denumire}» ({k_version.DataText}): {ex.Message}")
                End Try
            Next

            ' Saved on the server one by one (whole or not at all); a version it refuses does not stop the others, and is still compared below.
            Dim k_toSave As List(Of FinantareVersiuneCitita) = k_read.Where(
                Function(k_r) Not k_istoric.IdSalvate.Contains(k_r.Versiune.IdFinantare)).ToList()
            For k_i As Integer = 0 To k_toSave.Count - 1
                Dim k_item As FinantareVersiuneCitita = k_toSave(k_i)
                k_say($"Finantare.Org: salvez {k_i + 1}/{k_toSave.Count}",
                      75 + CInt(20 * k_i / k_toSave.Count))
                Try
                    Await k_gate.RunAsync(Function() k_finantare.SalveazaFinantareTrimAsync(BuildSave(k_item), CancellationToken.None)).ConfigureAwait(True)
                Catch ex As Exception
                    GlobalErrorLog.Write("FinantareClasificatiiFlow.RunAsync.Save", ex)
                    k_problems.Add($"«{k_item.Versiune.Denumire}» ({k_item.Versiune.DataText}) nu s-a salvat pe server: {ex.Message}")
                End Try
            Next

#If Not DEBUG Then
            ' The files were only a stop on the way: what the comparison needs is in memory (and, for the version before a new one, on the server).
            Try
                FinantareExcelRobot.DeleteFiles()
            Catch ex As Exception
                k_problems.Add("Fișierele descărcate nu s-au putut șterge: " & ex.Message)
            End Try
#End If

            Dim k_comparison As FinantareComparatie = Nothing
            k_say("Finantare.Org: compar cu clasificațiile", 96)
            If k_read.Count > 0 Then
                Dim k_catalog As ClasificatiiCatalog = Await k_gate.RunAsync(
                    Function() k_api.GetClasificatiiAsync(CancellationToken.None)).ConfigureAwait(True)
                Dim k_budgets As IReadOnlyDictionary(Of Integer, BugetClasificatie) = Await k_gate.RunAsync(
                    Function() k_api.GetAllBudgetsAsync(k_an, CancellationToken.None)).ConfigureAwait(True)
                k_comparison = FinantareComparator.Compare(k_catalog, k_budgets, k_read, k_an, FinantareExcelRobot.Sector)
                k_problems.AddRange(k_comparison.Probleme)
            End If

            k_report?.Finish.Invoke()   ' the bar is free before the operator's messages and window
            ' What went wrong comes first; the differences found in what could be read still follow.
            If k_problems.Count > 0 Then
                KBotMessage.Show(Owner(k_owner), String.Join(vbLf & vbLf, k_problems), k_caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            If k_comparison IsNot Nothing AndAlso k_comparison.Randuri.Count > 0 Then
                Await FinantareDiferenteForm.ShowRowsAsync(Owner(k_owner), k_comparison.Randuri, k_an, k_api, k_gate).ConfigureAwait(True)
            End If
        Catch ex As ApiException
            GlobalErrorLog.Write("FinantareClasificatiiFlow.RunAsync", ex)
            k_report?.Finish.Invoke()   ' the footer has its text back before the message is on screen
            KBotMessage.Show(Owner(k_owner), ex.Message, k_caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareClasificatiiFlow.RunAsync", ex)
            k_report?.Finish.Invoke()
            KBotMessage.Show(Owner(k_owner), "Bugetul de pe finantare.org nu a putut fi comparat cu clasificațiile: " & ex.Message,
                             k_caption, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            k_report?.Finish.Invoke()   ' also on a failure: the bar must never stay on
        End Try
    End Function

#If DEBUG Then
    ' Debug only (slice AV25-05): the files of the last run are still on disk. Yes = use them, No = the robot downloads again. Nothing = none kept.
    Private Shared Function AskReuseKept(k_owner As IWin32Window, k_caption As String) As FinantareDescarcare
        Try
            Dim k_moment As Date
            Dim k_kept As FinantareDescarcare = FinantareExcelRobot.TryLoadKept(k_moment)
            If k_kept Is Nothing Then Return Nothing
            Dim k_answer As DialogResult = KBotMessage.Show(
                Owner(k_owner),
                $"Fișierele de pe finantare.org au fost deja descărcate la {k_moment:HH:mm:ss} ({k_moment:dd.MM.yyyy}), " &
                $"cu {k_kept.Versiuni.Count} versiuni, și sunt încă pe disc." & vbLf & vbLf &
                "Da = folosesc fișierele de pe disc (imediat)." & vbLf &
                "Nu = descarc din nou de pe finantare.org (durează, dar aduce orice s-a schimbat între timp).",
                k_caption & " — descărcare", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            Return If(k_answer = DialogResult.Yes, k_kept, Nothing)
        Catch ex As Exception
            ' UI boundary: if the question fails, download again; never reuse silently.
            GlobalErrorLog.Write("FinantareClasificatiiFlow.AskReuseKept", ex)
            Return Nothing
        End Try
    End Function
#End If

    ' The window that asked may have been closed while the robot worked (it takes minutes): a message or the window of differences then goes over
    ' the active window, not over a disposed one (that is what made ShowDialog throw).
    Private Shared Function Owner(k_owner As IWin32Window) As IWin32Window
        Dim k_control As Control = TryCast(k_owner, Control)
        If k_control Is Nothing OrElse Not k_control.IsDisposed Then Return k_owner
        Return Form.ActiveForm
    End Function

    ' The file of the version: the whole budget (initial) or the influences (rectification).
    Private Shared Function ReadVersion(k_version As FinantareVersiune) As FinantareVersiuneCitita
        Dim k_result As New FinantareVersiuneCitita() With {.Versiune = k_version}
        k_result.Buget = FinantareExcelReader.ReadFile(k_version.Fisier)
        Return k_result
    End Function

    ' The version as the server saves it: the quarters of the budget, line by line (lines that share the same source and codes are added up).
    Private Shared Function BuildSave(k_read As FinantareVersiuneCitita) As FinantareTrimVersiune
        Dim k_version As FinantareVersiune = k_read.Versiune
        Dim k_result As New FinantareTrimVersiune() With {
            .IdFinantare = k_version.IdFinantare, .Denumire = k_version.Denumire, .DataText = k_version.DataText,
            .Data = k_version.Data.Value, .Motiv = k_version.Motiv, .Tip = k_version.Tip, .CuiUnitate = k_read.Buget.CuiUnitate}
        Dim k_lines As New Dictionary(Of String, FinantareTrimLinie)(StringComparer.Ordinal)
        For Each k_line As FinantareExcelLinie In k_read.Buget.Linii
            Dim k_out As FinantareTrimLinie = Slot(k_lines, k_result, k_line)
            k_out.Buget(0) = k_out.Buget(0).GetValueOrDefault() + k_line.Trim1
            k_out.Buget(1) = k_out.Buget(1).GetValueOrDefault() + k_line.Trim2
            k_out.Buget(2) = k_out.Buget(2).GetValueOrDefault() + k_line.Trim3
            k_out.Buget(3) = k_out.Buget(3).GetValueOrDefault() + k_line.Trim4
        Next
        Return k_result
    End Function

    Private Shared Function Slot(k_lines As Dictionary(Of String, FinantareTrimLinie), k_version As FinantareTrimVersiune,
                                 k_line As FinantareExcelLinie) As FinantareTrimLinie
        Dim k_key As String = $"{k_line.Sursa}|{k_line.Cf}|{k_line.Ce}"
        Dim k_out As FinantareTrimLinie = Nothing
        If Not k_lines.TryGetValue(k_key, k_out) Then
            k_out = New FinantareTrimLinie() With {.Sursa = k_line.Sursa, .Cf = k_line.Cf, .Ce = k_line.Ce}
            k_lines.Add(k_key, k_out)
            k_version.Linii.Add(k_out)
        End If
        Return k_out
    End Function

End Class
