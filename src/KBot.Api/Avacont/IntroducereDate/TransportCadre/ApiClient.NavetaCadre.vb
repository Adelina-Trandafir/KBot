Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Net.Http
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

Partial Public Class ApiClient
    Private Const NavetaRoot As String = "/api/avacont/transport-cadre"
    Private Shared ReadOnly NavetaJson As New JsonSerializerOptions(JsonSerializerDefaults.Web)

    Public Function GetNavetaLuniAsync(p_subunitate As Integer, p_an As Integer, p_ct As CancellationToken) As Task(Of List(Of NavetaLunaInfo))
        Return NavetaRequestAsync(Of List(Of NavetaLunaInfo))(HttpMethod.Get, "/luni?" & OpQuery(p_subunitate, p_an), Nothing, p_ct)
    End Function

    Public Function GetNavetaLunaAsync(p_subunitate As Integer, p_luna As Date, p_ct As CancellationToken) As Task(Of NavetaLuna)
        Return NavetaRequestAsync(Of NavetaLuna)(HttpMethod.Get, "/luna?" & NavetaQuery(p_subunitate, p_luna), Nothing, p_ct)
    End Function

    Public Function GetNavetaStareAsync(p_subunitate As Integer, p_luna As Date, p_ct As CancellationToken) As Task(Of NavetaStare)
        Return NavetaRequestAsync(Of NavetaStare)(HttpMethod.Get, "/stare?" & NavetaQuery(p_subunitate, p_luna), Nothing, p_ct)
    End Function

    Public Function SaveNavetaLunaAsync(p_subunitate As Integer, p_luna As Date, p_date As NavetaLuna, p_ct As CancellationToken) As Task(Of NavetaLuna)
        Return NavetaRequestAsync(Of NavetaLuna)(HttpMethod.Post, "/luna?" & NavetaQuery(p_subunitate, p_luna), p_date, p_ct)
    End Function

    ''' <summary>SLICE-SC01-12: the working days of a month.</summary>
    Public Function GetNavetaCalendarAsync(p_subunitate As Integer, p_luna As Date, p_ct As CancellationToken) As Task(Of NavetaCalendar)
        Return NavetaRequestAsync(Of NavetaCalendar)(HttpMethod.Get, "/calendar?" & NavetaQuery(p_subunitate, p_luna), Nothing, p_ct)
    End Function

    ''' <summary>SLICE-SC01-12: the working days and the holidays of every month of a year.</summary>
    Public Function GetNavetaZileAnAsync(p_subunitate As Integer, p_an As Integer, p_ct As CancellationToken) As Task(Of List(Of NavetaCalendar))
        Return NavetaRequestAsync(Of List(Of NavetaCalendar))(HttpMethod.Get, "/zile-libere?" & OpQuery(p_subunitate, p_an), Nothing, p_ct)
    End Function

    ''' <summary>SLICE-SC01-12: asks the server to bring the legal holidays of a year.</summary>
    Public Function DescarcaNavetaZileLibereAsync(p_subunitate As Integer, p_an As Integer, p_ct As CancellationToken) As Task(Of NavetaZileLibere)
        Dim query As String = $"idsubunitate={p_subunitate.ToString(CultureInfo.InvariantCulture)}"
        Dim body As New Dictionary(Of String, Integer) From {{"an", p_an}}
        Return NavetaRequestAsync(Of NavetaZileLibere)(HttpMethod.Post, "/zile-libere/descarca?" & query, body, p_ct)
    End Function

    Public Function GetNavetaPersoaneAsync(p_subunitate As Integer, p_nume As String, p_ct As CancellationToken) As Task(Of List(Of NavetaPersoana))
        Dim query As String = $"idsubunitate={p_subunitate.ToString(CultureInfo.InvariantCulture)}&nume={Uri.EscapeDataString(p_nume)}"
        Return NavetaRequestAsync(Of List(Of NavetaPersoana))(HttpMethod.Get, "/persoane?" & query, Nothing, p_ct)
    End Function

    Public Function AddNavetaPersoanaAsync(p_subunitate As Integer, p_persoana As NavetaPersoanaNoua, p_ct As CancellationToken) As Task(Of NavetaPersoana)
        Dim query As String = $"idsubunitate={p_subunitate.ToString(CultureInfo.InvariantCulture)}"
        Return NavetaRequestAsync(Of NavetaPersoana)(HttpMethod.Post, "/persoane?" & query, p_persoana, p_ct)
    End Function

    Public Function GetNavetaRuteAsync(p_subunitate As Integer, p_luna As Date, p_ct As CancellationToken) As Task(Of List(Of NavetaRuta))
        Return NavetaRequestAsync(Of List(Of NavetaRuta))(HttpMethod.Get, "/catalog?" & NavetaQuery(p_subunitate, p_luna), Nothing, p_ct)
    End Function

    Public Function GetNavetaTraseuAsync(p_subunitate As Integer, p_luna As Date, p_ruta As NavetaRuta, p_ct As CancellationToken) As Task(Of NavetaTraseu)
        Return NavetaRequestAsync(Of NavetaTraseu)(HttpMethod.Get, "/traseu?" & NavetaQuery(p_subunitate, p_luna) & RutaQuery(p_ruta), Nothing, p_ct)
    End Function

    Public Function GetNavetaTarifAsync(p_subunitate As Integer, p_luna As Date, p_selectie As NavetaSelectieTarif, p_ct As CancellationToken) As Task(Of NavetaTarif)
        Dim query As String = NavetaQuery(p_subunitate, p_luna) & RutaQuery(p_selectie) &
            FormattableString.Invariant($"&produs={Uri.EscapeDataString(p_selectie.Produs)}&plecare={p_selectie.Plecare}&sosire={p_selectie.Sosire}")
        Return NavetaRequestAsync(Of NavetaTarif)(HttpMethod.Get, "/tarif?" & query, Nothing, p_ct)
    End Function

    ''' <summary>SLICE-SC01-13: every station name of the month's publication, once (the localities of the own-car choice).</summary>
    Public Function GetNavetaStatiiAsync(p_subunitate As Integer, p_luna As Date, p_ct As CancellationToken) As Task(Of List(Of String))
        Return NavetaRequestAsync(Of List(Of String))(HttpMethod.Get, "/statii?" & NavetaQuery(p_subunitate, p_luna), Nothing, p_ct)
    End Function

    ''' <summary>SLICE-SC01-13: the cheapest route between two stations for a product; the price stands for the distance.</summary>
    Public Function GetNavetaDrumScurtAsync(p_subunitate As Integer, p_luna As Date, p_plecare As String, p_sosire As String, p_produs As String,
                                            p_ct As CancellationToken) As Task(Of NavetaDrumScurt)
        Dim query As String = NavetaQuery(p_subunitate, p_luna) &
            $"&plecare={Uri.EscapeDataString(p_plecare)}&sosire={Uri.EscapeDataString(p_sosire)}&produs={Uri.EscapeDataString(p_produs)}"
        Return NavetaRequestAsync(Of NavetaDrumScurt)(HttpMethod.Get, "/drum-scurt?" & query, Nothing, p_ct)
    End Function

    Public Function GetNavetaNomenclatorPersoaneAsync(p_subunitate As Integer, p_ct As CancellationToken) As Task(Of List(Of NavetaPersoanaNomenclator))
        Dim query As String = $"idsubunitate={p_subunitate.ToString(CultureInfo.InvariantCulture)}"
        Return NavetaRequestAsync(Of List(Of NavetaPersoanaNomenclator))(HttpMethod.Get, "/nomenclator-persoane?" & query, Nothing, p_ct)
    End Function

    Public Function GetNavetaPublicatiiAsync(p_subunitate As Integer, p_ct As CancellationToken) As Task(Of List(Of NavetaPublicatie))
        Dim query As String = $"idsubunitate={p_subunitate.ToString(CultureInfo.InvariantCulture)}"
        Return NavetaRequestAsync(Of List(Of NavetaPublicatie))(HttpMethod.Get, "/publicatii?" & query, Nothing, p_ct)
    End Function

    Public Function GetNavetaTarifeTraseuAsync(p_subunitate As Integer, p_luna As Date, p_ruta As NavetaRuta, p_ct As CancellationToken) As Task(Of NavetaTarifeTraseu)
        Return NavetaRequestAsync(Of NavetaTarifeTraseu)(HttpMethod.Get, "/tarife-traseu?" & NavetaQuery(p_subunitate, p_luna) & RutaQuery(p_ruta), Nothing, p_ct)
    End Function

    ''' <summary>SLICE-SC01-09: asks the server to download the tariffs of a month from the CJ Prahova site (nothing is downloaded when the month is already published).</summary>
    Public Function StartNavetaDescarcareAsync(p_subunitate As Integer, p_luna As Date, p_ct As CancellationToken) As Task(Of NavetaDescarcarePornire)
        Dim query As String = $"idsubunitate={p_subunitate.ToString(CultureInfo.InvariantCulture)}"
        Dim body As New Dictionary(Of String, Integer) From {{"an", p_luna.Year}, {"luna", p_luna.Month}}
        Return NavetaRequestAsync(Of NavetaDescarcarePornire)(HttpMethod.Post, "/nomenclatoare/descarca?" & query, body, p_ct)
    End Function

    ''' <summary>SLICE-SC01-09: the state of the download and the journal lines from <paramref name="p_de"/> on.</summary>
    Public Function GetNavetaDescarcareAsync(p_subunitate As Integer, p_de As Integer, p_ct As CancellationToken) As Task(Of NavetaDescarcareStare)
        Dim query As String = FormattableString.Invariant($"idsubunitate={p_subunitate}&de={p_de}")
        Return NavetaRequestAsync(Of NavetaDescarcareStare)(HttpMethod.Get, "/nomenclatoare/descarcare?" & query, Nothing, p_ct)
    End Function

    Private Shared Function NavetaQuery(p_subunitate As Integer, p_luna As Date) As String
        Return OpQuery(p_subunitate, p_luna.Year) & FormattableString.Invariant($"&luna={p_luna.Month}")
    End Function

    Private Shared Function RutaQuery(p_ruta As NavetaRuta) As String
        Return FormattableString.Invariant($"&revizie={p_ruta.Revizie}&grupa={p_ruta.Grupa}&cod={Uri.EscapeDataString(p_ruta.Cod)}")
    End Function

    Private Async Function NavetaRequestAsync(Of p_T)(p_metoda As HttpMethod, p_url As String, p_body As Object,
                                                        p_ct As CancellationToken) As Task(Of p_T)
        Try
            Dim k_content As Object = Nothing
            If p_body IsNot Nothing Then k_content = JsonSerializer.SerializeToElement(p_body, p_body.GetType(), NavetaJson)
            Dim k_response As String = Await SendNomenclatoareAsync(p_metoda, NavetaRoot & p_url, k_content, "Transport cadre", p_ct).ConfigureAwait(False)
            Return JsonSerializer.Deserialize(Of p_T)(k_response, NavetaJson)
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.NavetaRequestAsync", ex)
            Throw
        End Try
    End Function
End Class
