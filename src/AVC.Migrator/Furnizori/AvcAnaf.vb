Imports System.Globalization
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Threading
Imports KBot.Common

''' <summary>What ANAF answered about one tax code.</summary>
Friend NotInheritable Class AvcAnafEntry
    Public Property TaxCode As String = String.Empty
    ''' <summary>Empty = ANAF knows the code but gives no name («incomplete»).</summary>
    Public Property Name As String = String.Empty
    Public Property Address As String = String.Empty
    ''' <summary>The entry of «found» exactly as received (<c>Furnizori.RaspunsAnaf</c>, H33).</summary>
    Public Property RawJson As String = String.Empty
End Class

''' <summary>
''' Slice AV19-03: the ANAF lookup of the supplier preparation (the same call as <c>PYTHON/routes/inregistrare/anaf.py</c>: POST, v9, body
''' <c>[{"cui": n, "data": "yyyy-mm-dd"}]</c>, answer with «found» / «notFound»). One request takes up to <see cref="ChunkSize"/> codes;
''' the caller waits <see cref="PauseMs"/> between two requests. Nothing is written anywhere.
''' </summary>
Friend NotInheritable Class AvcAnaf

    Public Const ChunkSize As Integer = 100
    Public Const PauseMs As Integer = 1100
    Private Const ServiceUrl As String = "https://webservicesp.anaf.ro/api/PlatitorTvaRest/v9/tva"

    Private Shared ReadOnly Http As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(60)}

    Private Sub New()
    End Sub

    ''' <summary>
    ''' The entries ANAF returns for <paramref name="k_codes"/> (digits only), by code; a code that is not in the result is unknown to ANAF.
    ''' <paramref name="k_wasNotFoundPage"/> is True when ANAF answered the whole request with HTTP 404 (what v9 does for some codes that do
    ''' not exist). Throws when ANAF cannot be reached or answers with something that is not an answer.
    ''' </summary>
    Public Shared Function Ask(k_codes As IReadOnlyList(Of String), k_cancel As CancellationToken,
                               ByRef k_wasNotFoundPage As Boolean) As Dictionary(Of String, AvcAnafEntry)
        Try
            If k_codes.Count > ChunkSize Then Throw New ArgumentException($"Cel mult {ChunkSize} coduri într-o cerere ANAF.", NameOf(k_codes))
            k_wasNotFoundPage = False
            Dim k_result As New Dictionary(Of String, AvcAnafEntry)(StringComparer.Ordinal)
            If k_codes.Count = 0 Then Return k_result
            Dim k_day As String = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            Dim k_body As String = "[" & String.Join(",", k_codes.Select(Function(k_c) "{""cui"":" & k_c & ",""data"":""" & k_day & """}")) & "]"
            Using k_request As New HttpRequestMessage(HttpMethod.Post, ServiceUrl)
                k_request.Content = New StringContent(k_body, Encoding.UTF8, "application/json")
                k_request.Headers.UserAgent.ParseAdd("K-BOT")
                Using k_response = Http.Send(k_request, k_cancel)
                    If k_response.StatusCode = HttpStatusCode.NotFound Then
                        k_wasNotFoundPage = True
                        Return k_result
                    End If
                    k_response.EnsureSuccessStatusCode()
                    Dim k_text As String
                    Using k_reader As New IO.StreamReader(k_response.Content.ReadAsStream(k_cancel), Encoding.UTF8)
                        k_text = k_reader.ReadToEnd()
                    End Using
                    Parse(k_text, k_result)
                End Using
            End Using
            Return k_result
        Catch ex As OperationCanceledException When k_cancel.IsCancellationRequested
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcAnaf.Ask", ex)
            Throw
        End Try
    End Function

    ' An answer without a «found» list is not an answer: it must not count as "all codes unknown".
    Private Shared Sub Parse(k_text As String, k_result As Dictionary(Of String, AvcAnafEntry))
        If k_text.TrimStart().StartsWith("<", StringComparison.Ordinal) Then
            Throw New InvalidOperationException("ANAF a răspuns cu o pagină de eroare; încercați mai târziu.")
        End If
        Using k_doc = JsonDocument.Parse(k_text)
            Dim k_found As JsonElement
            If k_doc.RootElement.ValueKind <> JsonValueKind.Object OrElse Not k_doc.RootElement.TryGetProperty("found", k_found) OrElse
               k_found.ValueKind <> JsonValueKind.Array Then
                Throw New InvalidOperationException("ANAF a dat un răspuns neașteptat (fără lista «found»).")
            End If
            For Each k_item In k_found.EnumerateArray()
                Dim k_general As JsonElement
                If k_item.ValueKind <> JsonValueKind.Object OrElse Not k_item.TryGetProperty("date_generale", k_general) OrElse
                   k_general.ValueKind <> JsonValueKind.Object Then Continue For
                Dim k_entry As New AvcAnafEntry() With {
                    .TaxCode = TextOf(k_general, "cui"), .Name = TextOf(k_general, "denumire"),
                    .Address = TextOf(k_general, "adresa"), .RawJson = k_item.GetRawText()}
                If k_entry.TaxCode.Length > 0 Then k_result(k_entry.TaxCode) = k_entry
            Next
        End Using
    End Sub

    Private Shared Function TextOf(k_element As JsonElement, k_name As String) As String
        Dim k_value As JsonElement
        If Not k_element.TryGetProperty(k_name, k_value) Then Return String.Empty
        Select Case k_value.ValueKind
            Case JsonValueKind.String : Return k_value.GetString().Trim()
            Case JsonValueKind.Number : Return k_value.GetRawText()
            Case Else : Return String.Empty
        End Select
    End Function

End Class
