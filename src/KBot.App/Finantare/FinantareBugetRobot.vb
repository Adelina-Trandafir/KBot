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

''' <summary>What one run of the Finantare.Org robot brought back (slice ORG0-02).</summary>
Public NotInheritable Class FinantareDescarcare
    ''' <summary>The versions whose file is on disk, in the order of the site's table.</summary>
    Public ReadOnly Property Versiuni As New List(Of FinantareVersiune)()
    ''' <summary>Why the run did not bring everything; empty when it did.</summary>
    Public Property Eroare As String = String.Empty
End Class

''' <summary>
''' Slices ORG0-01 / ORG0-02: runs the Finantare.Org robot (<c>finantare - Buget.wfl</c>) and brings back the F1103 files of
''' every dated budget version that is not saved yet.
'''
''' The sector is always <see cref="Sector"/>, whatever the title bar of K-BOT is on: the file of the site carries every
''' source of financing of the unit (operator, 04.12.2026).
'''
''' Only the unit's own budget is taken: the first file whose fiscal code is another one stops the run. The list of versions is
''' written next to the files (<c>versiuni.json</c>), so what is already on disk is saved from there, not downloaded again
''' (<see cref="LocalVersions"/>).
'''
''' The robot gets a runner and a browser OF ITS OWN: the FOREXE session (certificate, docked page) is neither needed nor touched, and
''' it is never reconnected. The browser is closed when the run ends, whatever the outcome.
'''
''' The account (e-mail + password) is read from the server for this run only. The e-mail and the password travel as SECRETS of the job
''' (<see cref="JobRequest.Secrets"/>): they are not substituted in the workflow text, not part of the history entry, and the password
''' step of the workflow is masked in the log (<c>secret="true"</c>). Nothing here writes either of them anywhere.
''' </summary>
Public NotInheritable Class FinantareBugetRobot

    ''' <summary>The folder under the exports folder where the downloaded files are kept, one subfolder per run.</summary>
    Public Const FolderName As String = "Finantare.Org"

    ''' <summary>The sector the robot chooses on the site (the «02» of «02A»).</summary>
    Public Const Sector As String = "02"

    ' The executor variable of the workflow: JSON array of {id, denumire, data}.
    Private Const VersionsVariable As String = "Versiuni"
    ' The same array, kept in the folder of the run.
    Private Const ListFileName As String = "versiuni.json"

    Private Sub New()
    End Sub

    ''' <summary>
    ''' The versions an earlier run left on disk that are not in <paramref name="k_saved"/> and whose file carries the unit's
    ''' fiscal code; when a version is in several runs, the newest one. A list or a file that cannot be read is logged and left
    ''' out (the robot then brings that version again).
    ''' </summary>
    Public Shared Function LocalVersions(k_unitCui As String, k_saved As ICollection(Of Integer)) As List(Of FinantareVersiune)
        Try
            ArgumentNullException.ThrowIfNull(k_saved)
            If String.IsNullOrWhiteSpace(k_unitCui) Then Throw New ArgumentException("The unit's fiscal code is empty.", NameOf(k_unitCui))
            Dim k_found As New SortedDictionary(Of Integer, FinantareVersiune)()
            Dim k_root As String = Path.Combine(KBotPaths.FolderExporturi, FolderName)
            If Not Directory.Exists(k_root) Then Return New List(Of FinantareVersiune)()
            ' The folder names are the run's date and time: the newest first.
            For Each k_folder As String In Directory.GetDirectories(k_root).OrderByDescending(Function(k_d) k_d, StringComparer.Ordinal)
                Dim k_listPath As String = Path.Combine(k_folder, ListFileName)
                If Not File.Exists(k_listPath) Then Continue For
                Try
                    For Each k_version As FinantareVersiune In ReadList(File.ReadAllText(k_listPath), k_folder)
                        If k_saved.Contains(k_version.IdFinantare) OrElse k_found.ContainsKey(k_version.IdFinantare) Then Continue For
                        If Not File.Exists(k_version.Fisier) Then Continue For
                        Try
                            If F1103Reader.NormalizeCui(F1103Reader.ReadFile(k_version.Fisier).CuiIp) = k_unitCui Then
                                k_found.Add(k_version.IdFinantare, k_version)
                            End If
                        Catch ex As Exception
                            GlobalErrorLog.Write("FinantareBugetRobot.LocalVersions.File", ex)
                        End Try
                    Next
                Catch ex As Exception
                    GlobalErrorLog.Write("FinantareBugetRobot.LocalVersions.List", ex)
                End Try
            Next
            Return k_found.Values.ToList()
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetRobot.LocalVersions", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Logs in, chooses the sector and downloads every dated version whose number is not in <paramref name="k_known"/>.
    ''' A run that stops half way returns what it brought, with the reason in <see cref="FinantareDescarcare.Eroare"/>;
    ''' one that brought nothing at all throws. <paramref name="k_status"/> hears the robot's phases (called from background
    ''' threads: the caller marshals to the UI).
    ''' </summary>
    ''' <exception cref="ApiException">The account is not saved on the server.</exception>
    ''' <exception cref="InvalidOperationException">Nothing was brought, or the site's budget is another unit's.</exception>
    Public Shared Async Function DownloadAsync(k_api As IFinantareApi, k_known As IEnumerable(Of Integer), k_unitCui As String,
                                               k_status As Action(Of String), k_ct As CancellationToken) As Task(Of FinantareDescarcare)
        Try
            ArgumentNullException.ThrowIfNull(k_api)
            ArgumentNullException.ThrowIfNull(k_known)
            If String.IsNullOrWhiteSpace(k_unitCui) Then Throw New ArgumentException("The unit's fiscal code is empty.", NameOf(k_unitCui))

            Dim k_access As FinantareAcces = Await k_api.GetFinantareAccesAsync(k_ct).ConfigureAwait(True)

            Dim k_folder As String = Path.Combine(KBotPaths.FolderExporturi, FolderName,
                                                  Date.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture))
            Directory.CreateDirectory(k_folder)

            Dim k_wfl As String = WorkflowCatalog.ResolvePath(WorkflowCatalog.FinantareBugetFile)
            If Not File.Exists(k_wfl) Then
                Throw New FileNotFoundException("Fișierul robotului lipsește: " & k_wfl, k_wfl)
            End If

            Dim k_result As JobResult = Nothing
            ' Set by the check of a downloaded file; the run stops there.
            Dim k_otherUnit As String = Nothing
            Using k_box As New RichTextBox()
                Dim k_logger As New RichTextBoxLogger(k_box)
                Dim k_runner As New ForexeRunner(Nothing, Nothing)
                k_runner.AttachLogger(k_logger)
                Dim k_handler As EventHandler(Of String) = Sub(k_s As Object, k_text As String) k_status?.Invoke(k_text)
                AddHandler k_runner.StatusUpdated, k_handler
                ' VB cannot Await inside Finally: the run's exception is kept, the browser is closed, then it is rethrown.
                Dim k_runEx As Exception = Nothing
                Try
                    Dim k_job As New JobRequest() With {
                        .WorkflowName = "FINANTARE.ORG - Buget",
                        .WflPath = k_wfl}
                    k_job.Parameters("SECTOR") = Sector
                    k_job.Parameters("KNOWN") = String.Join(",", k_known)
                    k_job.Parameters("SAVE_FOLDER") = k_folder
                    k_job.Secrets("FIN_EMAIL") = k_access.Email
                    k_job.Secrets("FIN_PAROLA") = k_access.Parola
                    k_job.ReturnVariables.Add(VersionsVariable)
                    k_job.DownloadCheck = Sub(k_path As String)
                                              Dim k_doc As F1103Document = F1103Reader.ReadFile(k_path)
                                              Dim k_cui As String = F1103Reader.NormalizeCui(k_doc.CuiIp)
                                              If k_cui = k_unitCui Then Return
                                              k_otherUnit = $"Bugetul de pe finantare.org este al altei unități: CUI {k_cui} ({k_doc.NumeIp}), " &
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
                    GlobalErrorLog.Write("FinantareBugetRobot.DownloadAsync.Disconnect", k_ex)
                End Try
                If k_runEx IsNot Nothing Then
                    System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(k_runEx).Throw()
                End If
            End Using

            Return Collect(k_result, k_folder, k_otherUnit)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetRobot.DownloadAsync", ex)
            Throw
        End Try
    End Function

    ' The list as the workflow read it (or as it was kept), each version with the path its file has in the folder.
    Private Shared Function ReadList(k_list As String, k_folder As String) As List(Of FinantareVersiune)
        Dim k_out As New List(Of FinantareVersiune)()
        Using k_json As JsonDocument = JsonDocument.Parse(k_list)
            For Each k_item As JsonElement In k_json.RootElement.EnumerateArray()
                Dim k_version As New FinantareVersiune() With {
                    .IdFinantare = Integer.Parse(k_item.GetProperty("id").GetString(), CultureInfo.InvariantCulture),
                    .Denumire = k_item.GetProperty("denumire").GetString(),
                    .DataText = k_item.GetProperty("data").GetString()}
                ' Slice AV25-01: the «Motiv» (the document number of a rectification); a list written before it was kept has none.
                Dim k_motiv As JsonElement = Nothing
                If k_item.TryGetProperty("motiv", k_motiv) AndAlso k_motiv.ValueKind = JsonValueKind.String Then k_version.Motiv = k_motiv.GetString()
                k_version.Fisier = Path.Combine(k_folder, $"buget_{k_version.IdFinantare.ToString(CultureInfo.InvariantCulture)}.xml")
                k_out.Add(k_version)
            Next
        End Using
        Return k_out
    End Function

    ' Keeps the list next to the files and matches it with what was saved.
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
            If File.Exists(k_version.Fisier) Then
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
