Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Net.Http
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Slice AV25-01 - the budget versions of finantare.org with their quarters (routes/forexe/finantare_buget_trim.py).
Partial Public Class ApiClient

    ' Wire shapes: field names exactly as finantare_buget_trim.py reads / writes them. Amounts travel as text.
    Private NotInheritable Class FinantareTrimLinieTrimisa
        Public Property sursa As String
        Public Property cf As String
        Public Property ce As String
        Public Property trim1 As String
        Public Property trim2 As String
        Public Property trim3 As String
        Public Property trim4 As String
    End Class

    Private NotInheritable Class FinantareTrimRequest
        Public Property id_finantare As Integer
        Public Property denumire As String
        Public Property data_text As String
        Public Property data As String
        Public Property motiv As String
        Public Property tip As String
        Public Property cui_unitate As String
        Public Property linii As List(Of FinantareTrimLinieTrimisa)
    End Class

    Private NotInheritable Class FinantareTrimSaveResponse
        Public Property salvat As Boolean
    End Class

    Private NotInheritable Class FinantareTrimVersiuneWire
        Public Property id_finantare As Integer
    End Class

    Private NotInheritable Class FinantareTrimListResponse
        Public Property cui_unitate As String
        Public Property versiuni As List(Of FinantareTrimVersiuneWire)
    End Class

    Public Async Function GetFinantareTrimAsync(ct As CancellationToken) As Task(Of FinantareTrimIstoric) _
        Implements IFinantareApi.GetFinantareTrimAsync
        Dim k_resp As FinantareTrimListResponse = Await TrimiteJsonAsync(Of Object, FinantareTrimListResponse)(
            "/api/forexe/finantare/bugete-trim", Nothing, "citirea bugetelor cu trimestre",
            "ApiClient.GetFinantareTrimAsync", ct, HttpMethod.Get).ConfigureAwait(False)
        Try
            If k_resp?.versiuni Is Nothing Then
                Throw New ApiException("Serverul nu a trimis lista de bugete cu trimestre.", 502)
            End If
            Dim k_result As New FinantareTrimIstoric() With {.CuiUnitate = If(k_resp.cui_unitate, String.Empty)}
            For Each k_v As FinantareTrimVersiuneWire In k_resp.versiuni
                k_result.IdSalvate.Add(k_v.id_finantare)
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetFinantareTrimAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function SalveazaFinantareTrimAsync(versiune As FinantareTrimVersiune, ct As CancellationToken) As Task(Of Boolean) _
        Implements IFinantareApi.SalveazaFinantareTrimAsync
        ArgumentNullException.ThrowIfNull(versiune)
        Dim k_req As New FinantareTrimRequest() With {
            .id_finantare = versiune.IdFinantare, .denumire = versiune.Denumire, .data_text = versiune.DataText,
            .data = versiune.Data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), .motiv = versiune.Motiv,
            .tip = versiune.Tip, .cui_unitate = versiune.CuiUnitate, .linii = New List(Of FinantareTrimLinieTrimisa)()}
        For Each k_l As FinantareTrimLinie In versiune.Linii
            k_req.linii.Add(New FinantareTrimLinieTrimisa() With {
                .sursa = k_l.Sursa, .cf = k_l.Cf, .ce = k_l.Ce,
                .trim1 = FinantareText(k_l.Buget(0)), .trim2 = FinantareText(k_l.Buget(1)),
                .trim3 = FinantareText(k_l.Buget(2)), .trim4 = FinantareText(k_l.Buget(3))})
        Next
        Dim k_resp As FinantareTrimSaveResponse = Await TrimiteJsonAsync(Of FinantareTrimRequest, FinantareTrimSaveResponse)(
            "/api/forexe/finantare/bugete-trim", k_req, "salvarea bugetului cu trimestre de pe finantare.org",
            "ApiClient.SalveazaFinantareTrimAsync", ct).ConfigureAwait(False)
        Return k_resp IsNot Nothing AndAlso k_resp.salvat
    End Function

End Class
