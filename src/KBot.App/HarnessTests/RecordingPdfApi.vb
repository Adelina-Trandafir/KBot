Option Strict On
Imports System.Collections.Generic
Imports System.Reflection
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common

''' <summary>Slice CAB0-05: what the note bench's recording client has to look like. Bench only.</summary>
Public Interface IRecordingCabApi
    Inherits IApiClient, ICabNotesApi
End Interface

''' <summary>
''' Slice 0078-05, signing bench: an <see cref="IApiClient"/> that only RECORDS the signed-PDF
''' uploads. A real <see cref="PdfSigningSession"/> runs on it, so the bench sees exactly what the
''' session would send, and when -- with no server, no login and no row written.
'''
''' Built with <see cref="DispatchProxy"/>: the interface has some fifty members and the bench needs
''' two. Every other call throws <see cref="NotSupportedException"/>. Must stay a public,
''' non-sealed class with a parameterless constructor (DispatchProxy derives from it).
''' </summary>
Public Class RecordingPdfApi
    Inherits DispatchProxy

    ''' <summary>
    ''' Raised on the caller's thread (the session's: UI) for every upload. Arguments: document
    ''' type ("DDF"/"ORD"), id, the bytes, the roles («Semnatura»), the signature records.
    ''' </summary>
    Public Property Uploaded As Action(Of String, Integer, Byte(), String, IReadOnlyList(Of PdfSignatureRecord))

    ''' <summary>Slice ADB0-02: when set, a DDF / ORD upload IS this call and the session waits for its answer.</summary>
    Public Property Sending As Func(Of String, Integer, Byte(), String, IReadOnlyList(Of PdfSignatureRecord), Task(Of PutPdfResponse))

    ''' <summary>Slice ADB0-02: a client whose DDF / ORD uploads last as long as <paramref name="k_send"/> does.</summary>
    Public Shared Function ForAwaitedUploads(k_send As Func(Of String, Integer, Byte(), String, IReadOnlyList(Of PdfSignatureRecord), Task(Of PutPdfResponse))) As IApiClient
        Try
            Dim k_api As IApiClient = DispatchProxy.Create(Of IApiClient, RecordingPdfApi)()
            DirectCast(CObj(k_api), RecordingPdfApi).Sending = k_send
            Return k_api
        Catch ex As Exception
            GlobalErrorLog.Write("RecordingPdfApi.ForAwaitedUploads", ex)
            Throw
        End Try
    End Function

    ''' <summary>A recording client whose uploads go to <paramref name="onUpload"/>.</summary>
    Public Shared Function ForUploads(onUpload As Action(Of String, Integer, Byte(), String, IReadOnlyList(Of PdfSignatureRecord))) As IApiClient
        Try
            Dim api As IApiClient = DispatchProxy.Create(Of IApiClient, RecordingPdfApi)()
            DirectCast(CObj(api), RecordingPdfApi).Uploaded = onUpload
            Return api
        Catch ex As Exception
            GlobalErrorLog.Write("RecordingPdfApi.ForUploads", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice CAB0-05: the same, for a CAB correction note. The signing session reaches the note's upload
    ''' through <see cref="ICabNotesApi"/> on the same client object, so the proxy has both.
    ''' </summary>
    Public Shared Function ForCabUploads(k_onUpload As Action(Of String, Integer, Byte(), String, IReadOnlyList(Of PdfSignatureRecord))) As IApiClient
        Try
            Dim k_api As IRecordingCabApi = DispatchProxy.Create(Of IRecordingCabApi, RecordingPdfApi)()
            DirectCast(CObj(k_api), RecordingPdfApi).Uploaded = k_onUpload
            Return k_api
        Catch ex As Exception
            GlobalErrorLog.Write("RecordingPdfApi.ForCabUploads", ex)
            Throw
        End Try
    End Function

    Protected Overrides Function Invoke(targetMethod As MethodInfo, args As Object()) As Object
        Try
            Dim name As String = If(targetMethod Is Nothing, "", targetMethod.Name)
            Select Case name
                Case NameOf(ICabNotesApi.UploadCabNotePdfAsync)
                    Dim k_id As Integer = CInt(args(0))
                    Dim k_bytes As Byte() = DirectCast(args(1), Byte())
                    Dim k_roles As String = TryCast(args(3), String)
                    Uploaded?.Invoke("NC", k_id, k_bytes, k_roles, TryCast(args(4), IReadOnlyList(Of PdfSignatureRecord)))
                    Return Task.FromResult(New PutPdfResponse With {
                        .sha256 = PdfHash.Compute(k_bytes), .semnatura = k_roles, .dimensiune = k_bytes.Length})
                Case NameOf(IApiClient.UploadDdfPdfAsync), NameOf(IApiClient.UploadOrdPdfAsync)
                    Dim id As Integer = CInt(args(0))
                    Dim bytes As Byte() = DirectCast(args(1), Byte())
                    Dim semnatura As String = TryCast(args(3), String)
                    Dim records As IReadOnlyList(Of PdfSignatureRecord) = TryCast(args(4), IReadOnlyList(Of PdfSignatureRecord))
                    Dim k_type As String = If(name = NameOf(IApiClient.UploadDdfPdfAsync), "DDF", "ORD")
                    If Sending IsNot Nothing Then Return Sending.Invoke(k_type, id, bytes, semnatura, records)
                    Uploaded?.Invoke(k_type, id, bytes, semnatura, records)
                    Return Task.FromResult(New PutPdfResponse With {
                        .sha256 = PdfHash.Compute(bytes), .semnatura = semnatura, .dimensiune = bytes.Length})
                Case Else
                    Throw New NotSupportedException($"The recording client does not implement {name}.")
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("RecordingPdfApi.Invoke", ex)
            Throw
        End Try
    End Function

End Class
