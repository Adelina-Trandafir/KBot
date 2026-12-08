Option Strict On
Imports System.Diagnostics
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>What the operator asked for on a statement.</summary>
Public Enum ExtrasPdfAction
    Deschide = 0
    Tipareste = 1
End Enum

''' <summary>A statement row was chosen from the right-click menu of the panel.</summary>
Public NotInheritable Class ExtrasPdfEventArgs
    Inherits EventArgs

    Public ReadOnly Property Antet As ExtrasAntet
    Public ReadOnly Property Action As ExtrasPdfAction

    Public Sub New(antet As ExtrasAntet, action As ExtrasPdfAction)
        Me.Antet = antet
        Me.Action = action
    End Sub
End Class

''' <summary>
''' «Deschide extrasul» / «Tipărește extrasul» (slice EXT0-01), shared by the Extrase view and the
''' «Extrase de cont» window. The file is the original one: the server copy (through the local cache),
''' otherwise the file this computer already has. Nothing is generated and nothing is uploaded here.
''' </summary>
Friend NotInheritable Class ExtrasPdfActions

    Private Const TITLE As String = "Extrase de cont"

    Private Sub New()
    End Sub

    ''' <summary>UI boundary (called from an event handler without await): logs and shows the error.</summary>
    Friend Shared Async Sub Run(owner As IWin32Window, apiClient As IApiClient, e As ExtrasPdfEventArgs)
        Try
            Dim k_path As String = Await ObtainAsync(owner, apiClient, e.Antet)
            If k_path Is Nothing Then Return

            Select Case e.Action
                Case ExtrasPdfAction.Deschide
                    Using Process.Start(New ProcessStartInfo(k_path) With {.UseShellExecute = True})
                    End Using
                Case ExtrasPdfAction.Tipareste
                    Dim choice As PrinterChoice = PdfPrinter.ChoosePrinter(owner)
                    If choice Is Nothing Then Return
                    For copy As Integer = 1 To choice.Copies
                        Await PdfPrinter.PrintAsync(k_path, choice.PrinterName)
                    Next
                Case Else
                    Throw New ArgumentException("Acțiune necunoscută pe extras: " & e.Action.ToString())
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("ExtrasPdfActions.Run", ex)
            KBotMessage.Show(owner, "Extrasul nu a putut fi " &
                             If(e.Action = ExtrasPdfAction.Tipareste, "tipărit: ", "deschis: ") & ex.Message,
                             TITLE, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' The path of the statement's PDF on this computer; Nothing when there is none (already said).
    ' Reached only through Run, which logs.
    Private Shared Async Function ObtainAsync(owner As IWin32Window, apiClient As IApiClient,
                                              antet As ExtrasAntet) As Task(Of String)
        Dim name As String = antet.NumeFisier
        ' The same name and folder the download uses.
        Dim cachePath As String = If(String.IsNullOrWhiteSpace(name), String.Empty,
                                     Path.Combine(KBotPaths.FolderExtrase, AsciiNames.Fold(name)))

        If antet.IdExf.HasValue AndAlso Not String.IsNullOrWhiteSpace(antet.PdfSha256) AndAlso cachePath.Length > 0 Then
            Dim api As IExtrasPdfApi = TryCast(apiClient, IExtrasPdfApi)
            If api Is Nothing Then Throw New InvalidOperationException("The API client does not implement IExtrasPdfApi.")
            Dim idexf As Integer = antet.IdExf.Value
            Dim cached As PdfCacheResult = Await PdfCache.EnsureAsync(
                cachePath, antet.PdfSha256,
                Function(shaLocal) api.DownloadExtrasPdfAsync(idexf, shaLocal, CancellationToken.None))
            Select Case cached.Status
                Case PdfCacheStatus.Gata : Return cached.Cale
                Case PdfCacheStatus.Eroare : Throw New InvalidOperationException(cached.Mesaj)
            End Select
        End If

        ' No server copy (statement imported before EXT0-01): the file this computer may have.
        If Not String.IsNullOrWhiteSpace(antet.CaleFisier) AndAlso File.Exists(antet.CaleFisier) Then Return antet.CaleFisier
        If cachePath.Length > 0 AndAlso File.Exists(cachePath) Then Return cachePath

        KBotMessage.Show(owner,
            "PDF-ul acestui extras nu este pe server și nici pe acest calculator." &
            If(String.IsNullOrWhiteSpace(name), String.Empty, Environment.NewLine & "Fișier: " & name),
            TITLE, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Return Nothing
    End Function

End Class
