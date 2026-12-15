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

''' <summary>What one run of the Finantare.Org robot brought back (slices ORG0-02 / AV25-01).</summary>
Public NotInheritable Class FinantareDescarcare
    ''' <summary>The versions whose file is on disk, in the order of the site's table.</summary>
    Public ReadOnly Property Versiuni As New List(Of FinantareVersiune)()
    ''' <summary>Why the run did not bring everything; empty when it did.</summary>
    Public Property Eroare As String = String.Empty
End Class

''' <summary>
''' Slices AV25-01 / AV25-06: runs the Finantare.Org robot that brings the EXCEL file of every dated version (<c>finantare - Buget Excel.wfl</c>):
''' «Download Excel» (the whole budget, four quarters) for the initial budget and «Download influente excel» (only what the rectification
''' changed, four quarters) for a rectification. The run has its own browser and runner (the FOREXE session is never touched) and always works on
''' <see cref="Sector"/>. Since slice AV25-06 this is the only Finantare.Org robot: the old XML robot was removed.
'''
''' Which versions are new is decided by the server's table <c>ORG_Buget</c> (<c>k_known</c>), never by what is on disk: the first run brings
''' everything, the next ones only the versions the server does not hold. The files of a run stay in one subfolder only until the flow has
''' read and saved them (<see cref="DeleteFiles"/>). Only the unit's own budget is taken: the first file whose fiscal code is another one stops the run.
''' </summary>
Public NotInheritable Class FinantareExcelRobot

    ''' <summary>The folder under the exports folder where the downloaded files are kept.</summary>
    Public Const RootFolderName As String = "Finantare.Org"

    ''' <summary>The sector the robot chooses on the site (the «02» of «02A»): the file carries every source of financing of the unit.</summary>
    Public Const Sector As String = "02"

    ''' <summary>The subfolder of the Finantare.Org exports folder where these runs are kept.</summary>
    Public Const FolderName As String = "Excel"

    ' The executor variable of the workflow: JSON array of {id, denumire, data, motiv, tip}.
    Private Const VersionsVariable As String = "Versiuni"

    Private Sub New()
    End Sub

    Private Shared Function RootFolder() As String
        Return Path.Combine(KBotPaths.FolderExporturi, RootFolderName, FolderName)
    End Function

    ''' <summary>
    ''' Slice AV25-04: deletes the files of every run (the subfolders of the Excel folder): they are only a stop on the way to the server.
    ''' Called by the flow when it has read and saved what the robot brought, and after a run that failed.
    ''' </summary>
    Public Shared Sub DeleteFiles()
        Try
            Dim k_root As String = RootFolder()
            If Not Directory.Exists(k_root) Then Return
            For Each k_folder As String In Directory.GetDirectories(k_root)
                Directory.Delete(k_folder, True)
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareExcelRobot.DeleteFiles", ex)
            Throw
        End Try
    End Sub

#If DEBUG Then
    ' Debug only (slice AV25-05): a run is kept on disk with its list of versions, so the next run can offer to use it instead of the robot.
    Private Const KeptListFile As String = "versiuni.json"

    ''' <summary>
    ''' Debug only: the newest kept run whose every version has its file, or Nothing. <paramref name="k_moment"/> is when it was downloaded
    ''' (the name of its folder).
    ''' </summary>
    Public Shared Function TryLoadKept(ByRef k_moment As Date) As FinantareDescarcare
        Try
            Dim k_root As String = RootFolder()
            If Not Directory.Exists(k_root) Then Return Nothing
            Dim k_folders As String() = Directory.GetDirectories(k_root)
            Array.Sort(k_folders, StringComparer.Ordinal)
            For k_i As Integer = k_folders.Length - 1 To 0 Step -1
                Dim k_listPath As String = Path.Combine(k_folders(k_i), KeptListFile)
                If Not File.Exists(k_listPath) Then Continue For
                Dim k_versions As List(Of FinantareVersiune) = ReadList(File.ReadAllText(k_listPath), k_folders(k_i))
                If k_versions.Count = 0 OrElse Not k_versions.All(AddressOf HasAllFiles) Then Continue For
                If Not Date.TryParseExact(Path.GetFileName(k_folders(k_i)), "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, k_moment) Then
                    k_moment = Directory.GetCreationTime(k_folders(k_i))
                End If
                Dim k_out As New FinantareDescarcare()
                k_out.Versiuni.AddRange(k_versions)
                Return k_out
            Next
            Return Nothing
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareExcelRobot.TryLoadKept", ex)
            Throw
        End Try
    End Function
#End If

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
                    k_job.Parameters("SECTOR") = Sector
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

        If k_otherUnit IsNot Nothing Then Throw New InvalidOperationException(k_otherUnit)

#If DEBUG Then
        ' Debug only (slice AV25-05): the list stays next to the files, so the run can be offered again.
        File.WriteAllText(Path.Combine(k_folder, KeptListFile), k_list)
#End If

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
