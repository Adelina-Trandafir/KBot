Option Strict On
Imports System.Collections.Generic
Imports System.Net.Http
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Slice BRS0-02: the calls of the monthly scholarship statement (routes/avacont/introducere_date/burse_stat/routes.py).
Partial Public Class ApiClient
    Private Const StatBurseRoot As String = "/api/avacont/stat-burse"
    Private Shared ReadOnly StatBurseJson As New JsonSerializerOptions(JsonSerializerDefaults.Web)

    Public Function GetStatBurseSubunitatiAsync(k_ct As CancellationToken) As Task(Of List(Of StatBurseSubunitate))
        Return StatBurseAsync(Of List(Of StatBurseSubunitate))(HttpMethod.Get, "/subunitati", Nothing, k_ct)
    End Function

    Public Function GetStatBurseContextAsync(k_sid As Integer, k_anScolar As Integer, k_ct As CancellationToken) As Task(Of StatBurseContext)
        Return StatBurseAsync(Of StatBurseContext)(HttpMethod.Get, "/context?" & OpQuery(k_sid, k_anScolar), Nothing, k_ct)
    End Function

    Public Function GetStatBurseEleviAsync(k_sid As Integer, k_anScolar As Integer, k_ct As CancellationToken) As Task(Of List(Of StatBurseElev))
        Return StatBurseAsync(Of List(Of StatBurseElev))(HttpMethod.Get, "/elevi?" & OpQuery(k_sid, k_anScolar), Nothing, k_ct)
    End Function

    ''' <summary>The editions of the national values, and the one that applies to this month.</summary>
    Public Function GetStatBurseValoriAsync(k_sid As Integer, k_an As Integer, k_luna As Integer, k_ct As CancellationToken) As Task(Of StatBurseValori)
        Return StatBurseAsync(Of StatBurseValori)(HttpMethod.Get, "/valori?" & OpQuery(k_sid, k_an) & "&luna=" & k_luna.ToString(Globalization.CultureInfo.InvariantCulture), Nothing, k_ct)
    End Function

    Public Function SaveStatBurseElevAsync(k_sid As Integer, k_anScolar As Integer, k_elev As StatBurseElev, k_ct As CancellationToken) As Task(Of StatBurseElev)
        Return StatBurseAsync(Of StatBurseElev)(HttpMethod.Post, "/elev?" & OpQuery(k_sid, k_anScolar), k_elev, k_ct)
    End Function

    Public Function SaveStatBurseConditiiAsync(k_sid As Integer, k_anScolar As Integer, k_conditii As StatBurseConditii, k_ct As CancellationToken) As Task(Of JsonElement)
        Return StatBurseAsync(Of JsonElement)(HttpMethod.Post, "/conditii?" & OpQuery(k_sid, k_anScolar), k_conditii, k_ct)
    End Function

    ''' <summary>The absences of a calendar month.</summary>
    Public Function GetStatBurseAbsenteAsync(k_sid As Integer, k_an As Integer, k_luna As Integer, k_ct As CancellationToken) As Task(Of List(Of StatBurseAbsenta))
        Return StatBurseAsync(Of List(Of StatBurseAbsenta))(HttpMethod.Get, "/absente?" & OpQuery(k_sid, k_an) & "&luna=" & k_luna.ToString(Globalization.CultureInfo.InvariantCulture), Nothing, k_ct)
    End Function

    Public Function SaveStatBurseAbsenteAsync(k_sid As Integer, k_an As Integer, k_luna As Integer, k_randuri As List(Of StatBurseAbsenta), k_ct As CancellationToken) As Task(Of JsonElement)
        Dim k_body As New Dictionary(Of String, Object) From {{"randuri", k_randuri}}
        Return StatBurseAsync(Of JsonElement)(HttpMethod.Post, "/absente?" & OpQuery(k_sid, k_an) & "&luna=" & k_luna.ToString(Globalization.CultureInfo.InvariantCulture), k_body, k_ct)
    End Function

    Public Function SaveStatBurseClasaAsync(k_sid As Integer, k_anScolar As Integer, k_clasa As StatBurseClasa, k_ct As CancellationToken) As Task(Of JsonElement)
        Return StatBurseAsync(Of JsonElement)(HttpMethod.Post, "/clasa?" & OpQuery(k_sid, k_anScolar), k_clasa, k_ct)
    End Function

    Public Function SaveStatBurseVacanteAsync(k_sid As Integer, k_anScolar As Integer, k_randuri As List(Of StatBurseVacanta), k_ct As CancellationToken) As Task(Of List(Of StatBurseVacanta))
        Dim k_body As New Dictionary(Of String, Object) From {{"randuri", k_randuri}}
        Return StatBurseAsync(Of List(Of StatBurseVacanta))(HttpMethod.Post, "/vacante?" & OpQuery(k_sid, k_anScolar), k_body, k_ct)
    End Function

    Public Function DescarcaStatBurseZileLibereAsync(k_sid As Integer, k_an As Integer, k_ct As CancellationToken) As Task(Of JsonElement)
        Dim k_body As New Dictionary(Of String, Object) From {{"an", k_an}}
        Return StatBurseAsync(Of JsonElement)(HttpMethod.Post, "/zile-libere?" & StatBurseSubunit(k_sid), k_body, k_ct)
    End Function

    Public Function AddStatBurseLunaAsync(k_sid As Integer, k_anScolar As Integer, k_an As Integer, k_luna As Integer, k_ct As CancellationToken) As Task(Of StatBurseStat)
        Dim k_body As New Dictionary(Of String, Object) From {{"an", k_an}, {"luna", k_luna}}
        Return StatBurseAsync(Of StatBurseStat)(HttpMethod.Post, "/luna?" & OpQuery(k_sid, k_anScolar), k_body, k_ct)
    End Function

    Public Function GetStatBurseStatAsync(k_sid As Integer, k_idStat As Integer, k_ct As CancellationToken) As Task(Of StatBurseStat)
        Return StatBurseAsync(Of StatBurseStat)(HttpMethod.Get, "/stat?" & StatBurseSubunit(k_sid) & "&idstat=" & k_idStat.ToString(Globalization.CultureInfo.InvariantCulture), Nothing, k_ct)
    End Function

    Public Function CalculeazaStatBurseAsync(k_sid As Integer, k_idStat As Integer, k_ct As CancellationToken) As Task(Of StatBurseStat)
        Return StatBurseActionAsync("/calculeaza", k_sid, k_idStat, "", k_ct)
    End Function

    Public Function ValideazaStatBurseAsync(k_sid As Integer, k_idStat As Integer, k_ct As CancellationToken) As Task(Of StatBurseStat)
        Return StatBurseActionAsync("/valideaza", k_sid, k_idStat, "", k_ct)
    End Function

    Public Function RevizieStatBurseAsync(k_sid As Integer, k_idStat As Integer, k_motiv As String, k_ct As CancellationToken) As Task(Of StatBurseStat)
        Return StatBurseActionAsync("/revizie", k_sid, k_idStat, k_motiv, k_ct)
    End Function

    Public Function GetStatBurseDinBurseAsync(k_sid As Integer, k_anScolar As Integer, k_ct As CancellationToken) As Task(Of List(Of StatBurseRandImport))
        Return StatBurseAsync(Of List(Of StatBurseRandImport))(HttpMethod.Get, "/lista/din-burse?" & OpQuery(k_sid, k_anScolar), Nothing, k_ct)
    End Function

    Public Function AnalizeazaStatBurseListaAsync(k_sid As Integer, k_anScolar As Integer, k_randuri As List(Of StatBurseRandImport), k_ct As CancellationToken) As Task(Of StatBurseAnaliza)
        Dim k_body As New Dictionary(Of String, Object) From {{"randuri", k_randuri}}
        Return StatBurseAsync(Of StatBurseAnaliza)(HttpMethod.Post, "/lista/analizeaza?" & OpQuery(k_sid, k_anScolar), k_body, k_ct)
    End Function

    Public Function ImportaStatBurseListaAsync(k_sid As Integer, k_anScolar As Integer, k_randuri As List(Of StatBurseRandImport),
                                               k_tipuri As List(Of StatBurseTipText), k_ct As CancellationToken) As Task(Of StatBurseImportRezultat)
        Dim k_body As New Dictionary(Of String, Object) From {{"randuri", k_randuri}, {"tipuri", k_tipuri}}
        Return StatBurseAsync(Of StatBurseImportRezultat)(HttpMethod.Post, "/lista/importa?" & OpQuery(k_sid, k_anScolar), k_body, k_ct)
    End Function

    Public Function PrevizualizeazaStatBursePreluareAsync(k_sid As Integer, k_idStat As List(Of Integer), k_an As Integer, k_luna As Integer,
                                                          k_ct As CancellationToken) As Task(Of StatBursePreluare)
        Dim k_body As New Dictionary(Of String, Object) From {{"idStat", k_idStat}, {"an", k_an}, {"luna", k_luna}}
        Return StatBurseAsync(Of StatBursePreluare)(HttpMethod.Post, "/preluare/previzualizare?" & StatBurseSubunit(k_sid), k_body, k_ct)
    End Function

    Public Function ConfirmaStatBursePreluareAsync(k_sid As Integer, k_idStat As List(Of Integer), k_an As Integer, k_luna As Integer, k_total As Decimal,
                                                   k_ct As CancellationToken) As Task(Of StatBursePreluareRezultat)
        Dim k_body As New Dictionary(Of String, Object) From {{"idStat", k_idStat}, {"an", k_an}, {"luna", k_luna}, {"total", k_total}}
        Return StatBurseAsync(Of StatBursePreluareRezultat)(HttpMethod.Post, "/preluare/confirma?" & StatBurseSubunit(k_sid), k_body, k_ct)
    End Function

    Private Function StatBurseActionAsync(k_path As String, k_sid As Integer, k_idStat As Integer, k_motiv As String, k_ct As CancellationToken) As Task(Of StatBurseStat)
        Dim k_body As New Dictionary(Of String, Object) From {{"idStat", k_idStat}, {"motiv", k_motiv}}
        Return StatBurseAsync(Of StatBurseStat)(HttpMethod.Post, k_path & "?" & StatBurseSubunit(k_sid), k_body, k_ct)
    End Function

    Private Shared Function StatBurseSubunit(k_sid As Integer) As String
        Return "idsubunitate=" & k_sid.ToString(Globalization.CultureInfo.InvariantCulture)
    End Function

    Private Async Function StatBurseAsync(Of k_T)(k_method As HttpMethod, k_url As String, k_body As Object, k_ct As CancellationToken) As Task(Of k_T)
        Try
            Dim k_content As Object = Nothing
            If k_body IsNot Nothing Then k_content = JsonSerializer.SerializeToElement(k_body, k_body.GetType(), StatBurseJson)
            Dim k_response As String = Await SendNomenclatoareAsync(k_method, StatBurseRoot & k_url, k_content, "statul de burse", k_ct).ConfigureAwait(False)
            Return JsonSerializer.Deserialize(Of k_T)(k_response, StatBurseJson)
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.StatBurseAsync", ex)
            Throw
        End Try
    End Function
End Class
