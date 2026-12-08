Option Strict On
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' The original PDF of a bank statement on the server (slice EXT0-01). Implemented by
''' <see cref="ApiClient"/>; kept apart from <see cref="IApiClient"/> like the other late families.
''' </summary>
Public Interface IExtrasPdfApi

    ''' <summary>
    ''' PUT /api/forexe/extrase/pdf/{idexf}: stores the file exactly as it is. For a statement that
    ''' has no copy yet; the server refuses to replace one.
    ''' </summary>
    Function UploadExtrasPdfAsync(idexf As Integer, continut As Byte(), ct As CancellationToken) As Task(Of PutPdfResponse)

    ''' <summary>GET /api/forexe/extrase/pdf/{idexf} -- same contract as <see cref="IApiClient.DownloadOrdPdfAsync"/>.</summary>
    Function DownloadExtrasPdfAsync(idexf As Integer, cachedSha As String, ct As CancellationToken) As Task(Of PdfDownloadResult)

End Interface
