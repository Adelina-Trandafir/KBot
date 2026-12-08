Option Strict On
Imports System.Threading
Imports System.Threading.Tasks

Partial Public Class ApiClient
    Implements IExtrasPdfApi

    Public Function UploadExtrasPdfAsync(idexf As Integer, continut As Byte(), ct As CancellationToken) _
        As Task(Of PutPdfResponse) Implements IExtrasPdfApi.UploadExtrasPdfAsync

        ' No previous sum, no signer roles: a statement is stored once, never replaced.
        Return UploadPdfAsync($"/api/forexe/extrase/pdf/{idexf}", continut, Nothing, Nothing, Nothing,
                              "salvarea PDF-ului extrasului", "ApiClient.UploadExtrasPdfAsync", ct)
    End Function

    Public Function DownloadExtrasPdfAsync(idexf As Integer, cachedSha As String, ct As CancellationToken) _
        As Task(Of PdfDownloadResult) Implements IExtrasPdfApi.DownloadExtrasPdfAsync

        Return DownloadPdfAsync($"/api/forexe/extrase/pdf/{idexf}", cachedSha,
                                "descărcarea PDF-ului extrasului", "ApiClient.DownloadExtrasPdfAsync", ct)
    End Function

End Class
