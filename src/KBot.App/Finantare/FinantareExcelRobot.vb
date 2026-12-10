Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Forexe

''' <summary>
''' Slice AV25-01: runs the Finantare.Org robot that brings the EXCEL file (<c>finantare - Buget Excel.wfl</c>, «Download Excel»): the whole
''' budget of every dated version, with its four quarters. What a rectification changed is computed from two versions, not downloaded. Same account, same
''' sector (<see cref="FinantareBugetRobot.Sector"/>), same own browser as <see cref="FinantareBugetRobot"/>, which stays as it is: the
''' history of the page «Finantare.Org» in Settings still uses the XML.
'''
''' The files are kept on disk, one subfolder per run, with <c>versiuni.json</c> (the list as the site showed it, with the «Motiv»):
''' what is on disk is not asked from the site again (<see cref="LocalVersions"/>), so the first run brings everything and the next
''' ones only the new versions. Only the unit's own budget is taken: the first file whose fiscal code is another one stops the run.
''' </summary>
Public NotInheritable Class FinantareExcelRobot

    ''' <summary>The subfolder of the Finantare.Org exports folder where these runs are kept.</summary>
    Public Const FolderName As String = "Excel"

    ' The executor variable of the workflow: JSON array of {id, denumire, data, motiv, tip}.
    Private Const VersionsVariable As String = "Versiuni"
    Private Const ListFileName As String = "versiuni.json"

    Private Sub New()
    End Sub

    Private Shared Function RootFolder() As String
        Return Path.Combine(KBotPaths.FolderExporturi, FinantareBugetRobot.FolderName, FolderName)
    End Function

    ''' <summary>
    ''' (<paramref name="k_checkUnit"/> False = no fiscal code check, for the demo database.)
    ''' The versions earlier runs left on disk with their budget file and whose file carries the unit's fiscal code; when a version is in several runs, the newest one. A list or a file that cannot be read is logged and left
    ''' out (the robot then brings that version again).
    ''' </summary>
    Public Shared Function LocalVersions(k_unitCui As String, Optional k_checkUnit As Boolean = True) As List(Of FinantareVersiune)
        Try
            If k_checkUnit AndAlso String.IsNullOrWhiteSpace(k_unitCui) Then Throw New ArgumentException("The unit's fiscal code is empty.", NameOf(k_unitCui))
            Dim k_found As New SortedDictionary(Of Integer, FinantareVersiune)()
            Dim k_root As String = RootFolder()
            If Not Directory.Exists(k_root) Then Return New List(Of FinantareVersiune)()
            ' The folder names are the run's date and time: the newest first.
            For Each k_folder As String In Directory.GetDirectories(k_root).OrderByDescending(Function(k_d) k_d, StringComparer.Ordinal)
                Dim k_listPath As String = Path.Combine(k_folder, ListFileName)
                If Not File.Exists(k_listPath) Then Continue For
                Try
                    For Each k_version As FinantareVersiune In ReadList(File.ReadAllText(k_listPath), k_folder)
                        If k_found.ContainsKey(k_version.IdFinantare) OrElse Not HasAllFiles(k_version) Then Continue For
                        Try
                            If Not k_checkUnit OrElse FinantareExcelReader.ReadFile(k_version.Fisier).CuiUnitate = k_unitCui Then
                                k_found.Add(k_version.IdFinantare, k_version)
                            End If
                        Catch ex As Exception
                            GlobalErrorLog.Write("FinantareExcelRobot.LocalVersions.File", ex)
                        End Try
                    Next
                Catch ex As Exception
                    GlobalErrorLog.Write("FinantareExcelRobot.LocalVersions.List", ex)
                End Try
            Next
            Return k_found.Values.ToList()
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareExcelRobot.LocalVersions", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Logs in, chooses the sector and downloads the Excel files of every dated version whose number is not in <paramref name="k_known"/>.
    ''' A run that stops half way returns what it brought, with the reason in <see cref="FinantareDescarcare.Eroare"/>; one that brought
    ''' nothing at all throws.
    ''' </summary>
    ''' <exception cref="ApiException">The account is not saved on the server.</exception>
    ''' <exception cref="InvalidOperationException">Nothing was brought, or the site's budget is another unit's.</exception>
    Public Shared Async Function DownloadAsync(k_api As IFinantareApi, k_known As IEnumerable(Of Integer), k_unitCui As String,
                                               k_ct As CancellationToken,
                                               Optional k_status As Action(Of String) = Nothing,
                                               Optional k_journal As RichTextBoxLogger = Nothing,
                                               Optional k_checkUnit As Boolean = True) As Task(Of FinantareDescarcare)
        Try
            ArgumentNullException.ThrowIfNull(k_api)
            ArgumentNullException.ThrowIfNull(k_known)
            If k_checkUnit AndAlso String.IsNullOrWhiteSpace(k_unitCui) Then Throw New ArgumentException("The unit's fiscal code is empty.", NameOf(k_unitCui))

            Dim k_access As FinantareAcces = Await k_api.GetFinantareAccesAsync(k_ct).ConfigureAwait(True)

            Dim k_folder As String = Path.Combine(RootFolder(), Date.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture))
            Directory.CreateDirectory(k_folder)

            Dim k_wfl As String = WorkflowCatalog.ResolvePath(WorkflowCatalog.FinantareBugetExcelFile)
            If Not File.Exists(k_wfl) Then
                Throw New FileNotFoundException("Fișierul robotului lipsește: " & k_wfl, k_wfl)
            End If

            Dim k_result As JobResult = Nothing
            ' Set by the check of a downloaded file; the run stops there.
            Dim k_otherUnit As String = Nothing
            Using k_box As New RichTextBox()
                ' The robot writes into the journal of the shell (console + Logs\Log_*.txt) when it is given; else into a file of its own.
                Dim k_logger As RichTextBoxLogger = k_journal
                If k_logger Is Nothing Then
                    k_logger = New RichTextBoxLogger(k_box) With {
                        .EnableUI = False,
                        .LogFilePath = Path.Combine(LogPaths.LogsDirectory(), $"Finantare_{Date.Now:yyyyMMdd_HHmmss}.txt")}
                End If
                Dim k_runner As New ForexeRunner(Nothing, Nothing)
                k_runner.AttachLogger(k_logger)
                ' What the robot says (called from background threads: the caller marshals to the UI).
                Dim k_handler As EventHandler(Of String) = Sub(k_s As Object, k_text As String) k_status?.Invoke(k_text)
                AddHandler k_runner.StatusUpdated, k_handler
                ' VB cannot Await inside Finally: the run's exception is kept, the browser is closed, then it is rethrown.
                Dim k_runEx As Exception = Nothing
                Try
                    Dim k_job As New JobRequest() With {
                        .WorkflowName = "FINANTARE.ORG - Buget Excel",
                        .WflPath = k_wfl}
                    k_job.Parameters("SECTOR") = FinantareBugetRobot.Sector
                    k_job.Parameters("KNOWN") = String.Join(",", k_known)
                    k_job.Parameters("SAVE_FOLDER") = k_folder
                    k_job.Secrets("FIN_EMAIL") = k_access.Email
                    k_job.Secrets("FIN_PAROLA") = k_access.Parola
                    k_job.ReturnVariables.Add(VersionsVariable)
                    k_job.DownloadCheck = Sub(k_path As String)
                                              ' The demo database works with another unit's account on purpose: no check there.
                                              If Not k_checkUnit Then Return
                                              Dim k_cui As String = FinantareExcelReader.ReadFile(k_path).CuiUnitate
                                              If k_cui.Length = 0 OrElse k_cui = k_unitCui Then Return
                                              k_otherUnit = $"Bugetul de pe finantare.org este al altei unități: CUI {k_cui}, " &
                                                            $"iar unitatea în care sunteți are CUI {k_unitCui}. Verificați contul finantare.org salvat în Setări."
                                              Throw New InvalidOperationException(k_otherUnit)
                                          End Sub

                    k_result = Await k_runner.RunAsync(k_job, Nothing, Nothing, k_ct).ConfigureAwait(True)
                Catch k_ex As Exception
                    k_runEx = k_ex
                End Try
                RemoveHandler k_runner.StatusUpdated, k_handler
                Try
                    Await CType(k_runner, IForexeDisconnect).DisconnectAsync().ConfigureAwait(True)
                Catch k_ex As Exception
                    GlobalErrorLog.Write("FinantareExcelRobot.DownloadAsync.Disconnect", k_ex)
                End Try
                If k_runEx IsNot Nothing Then
                    System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(k_runEx).Throw()
                End If
            End Using

            Return Collect(k_result, k_folder, k_otherUnit)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareExcelRobot.DownloadAsync", ex)
            Throw
        End Try
    End Function

    ' A version is whole when its budget file is there.
    Private Shared Function HasAllFiles(k_version As FinantareVersiune) As Boolean
        Return File.Exists(k_version.Fisier)
    End Function

    ' The list as the workflow read it (or as it was kept), each version with the paths its files have in the folder.
    Private Shared Function ReadList(k_list As String, k_folder As String) As List(Of FinantareVersiune)
        Dim k_out As New List(Of FinantareVersiune)()
        Using k_json As JsonDocument = JsonDocument.Parse(k_list)
            For Each k_item As JsonElement In k_json.RootElement.EnumerateArray()
                Dim k_version As New FinantareVersiune() With {
                    .IdFinantare = Integer.Parse(k_item.GetProperty("id").GetString(), CultureInfo.InvariantCulture),
                    .Denumire = k_item.GetProperty("denumire").GetString(),
                    .DataText = k_item.GetProperty("data").GetString()}
                Dim k_motiv As JsonElement = Nothing
                If k_item.TryGetProperty("motiv", k_motiv) AndAlso k_motiv.ValueKind = JsonValueKind.String Then k_version.Motiv = k_motiv.GetString()
                Dim k_tip As JsonElement = Nothing
                If k_item.TryGetProperty("tip", k_tip) AndAlso k_tip.ValueKind = JsonValueKind.String Then k_version.Tip = k_tip.GetString()
                Dim k_id As String = k_version.IdFinantare.ToString(CultureInfo.InvariantCulture)
                k_version.Fisier = Path.Combine(k_folder, $"buget_{k_id}.xlsx")
                k_out.Add(k_version)
            Next
        End Using
        Return k_out
    End Function

    ' Keeps the list next to the files and matches it with what was downloaded.
    Private Shared Function Collect(k_result As JobResult, k_folder As String, k_otherUnit As String) As FinantareDescarcare
        Dim k_out As New FinantareDescarcare()
        If Not k_result.Success Then k_out.Eroare = k_result.Message

        Dim k_list As String = Nothing
        If Not k_result.Data.TryGetValue(VersionsVariable, k_list) OrElse Not If(k_list, String.Empty).StartsWith("["c) Then
            ' The run stopped before the table was read.
            Throw New InvalidOperationException(If(k_out.Eroare.Length > 0, k_out.Eroare,
                                                   "Robotul s-a încheiat fără lista versiunilor de buget."))
        End If

        File.WriteAllText(Path.Combine(k_folder, ListFileName), k_list)
        If k_otherUnit IsNot Nothing Then Throw New InvalidOperationException(k_otherUnit)

        Dim k_missing As New List(Of String)()
        For Each k_version As FinantareVersiune In ReadList(k_list, k_folder)
            If HasAllFiles(k_version) Then
                k_out.Versiuni.Add(k_version)
            Else
                k_missing.Add($"«{k_version.Denumire}» ({k_version.DataText})")
            End If
        Next

        If k_missing.Count > 0 Then
            Dim k_text As String = "Versiuni nedescărcate: " & String.Join(", ", k_missing) & "."
            k_out.Eroare = If(k_out.Eroare.Length > 0, k_out.Eroare & vbLf & k_text, k_text)
        End If
        If k_out.Versiuni.Count = 0 AndAlso k_out.Eroare.Length > 0 Then Throw New InvalidOperationException(k_out.Eroare)
        Return k_out
    End Function

End Class
