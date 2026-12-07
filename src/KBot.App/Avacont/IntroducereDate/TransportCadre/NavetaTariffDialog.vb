Option Strict On
Imports System.Linq
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

Friend NotInheritable Class NavetaTariffDialog
    Inherits NavetaDialog

    Private NotInheritable Class Station
        Public Property Number As Integer
        Public Property Caption As String
    End Class

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _month As Date
    Private ReadOnly _onlySubscriptions As Boolean
    Private ReadOnly _route As KBotComboBox = ComboField(Of NavetaRuta)(Function(p_item) $"{p_item.Denumire} · {p_item.Cod}, grupa {p_item.Grupa}")
    Private ReadOnly _start As KBotComboBox = ComboField(Of Station)(Function(p_item) $"{p_item.Caption} ({p_item.Number})")
    Private ReadOnly _end As KBotComboBox = ComboField(Of Station)(Function(p_item) $"{p_item.Caption} ({p_item.Number})")
    Private ReadOnly _product As KBotComboBox = ComboField(Of NavetaProdus)(Function(p_item) p_item.Denumire)
    Private ReadOnly _read As New KBotButton With {.Text = "Citește tariful"}
    Public Property Selection As NavetaSelectieTarif
    Public Property Quote As NavetaTarif

    Public Sub New(p_api As ApiClient, p_gate As ReauthGate, p_sid As Integer, p_month As Date, p_onlySubscriptions As Boolean)
        MyBase.New("Tarife CJ Prahova · " & p_month.ToString("MMMM yyyy", Ro), 375)
        _api = p_api
        _gate = p_gate
        _sid = p_sid
        _month = p_month
        _onlySubscriptions = p_onlySubscriptions
        AddField("Traseu", _route)
        AddField("Stație de plecare", _start)
        AddField("Stație de sosire", _end)
        AddField("Produs tarifar", _product)
        AddField("", _read)
        Confirm.Text = "Folosește tariful"
        ResetQuote()
        AddHandler _route.SelectedIndexChanged, AddressOf LoadRoute
        AddHandler _start.SelectedIndexChanged, Sub(p_sender, p_event) ResetQuote()
        AddHandler _end.SelectedIndexChanged, Sub(p_sender, p_event) ResetQuote()
        AddHandler _product.SelectedIndexChanged, Sub(p_sender, p_event) ResetQuote()
        AddHandler _read.Click, AddressOf ReadQuote
        AddHandler Confirm.Click, Sub(p_sender, p_event) AcceptResult()
    End Sub

    Protected Overrides Async Sub OnShown(p_event As EventArgs)
        MyBase.OnShown(p_event)
        StatusLine.Text = "Se încarcă traseele publicate…"
        Try
            Dim result = Await _gate.RunAsync(Function() _api.GetNavetaRuteAsync(_sid, _month, CancellationToken.None))
            If IsDisposed Then Return
            _route.Items.AddRange(result.OrderBy(Function(p_route) p_route.Denumire, Alfabetic).
                ThenBy(Function(p_route) p_route.Grupa).ThenBy(Function(p_route) p_route.Cod, Alfabetic))
            StatusLine.Text = If(result.Count = 0, "Catalogul nu are o publicație pentru luna aleasă.", "Alegeți traseul.")
        Catch ex As Exception
            ShowFailure(ex)
        End Try
    End Sub

    Private Async Sub LoadRoute(p_sender As Object, p_event As EventArgs)
        Dim route = TryCast(_route.SelectedItem, NavetaRuta)
        _start.Items.Clear()
        _end.Items.Clear()
        _product.Items.Clear()
        ResetQuote()
        If route Is Nothing Then Return
        _route.Enabled = False
        StatusLine.Text = "Se încarcă stațiile…"
        Try
            Dim result = Await _gate.RunAsync(Function() _api.GetNavetaTraseuAsync(_sid, _month, route, CancellationToken.None))
            If IsDisposed Then Return
            Dim stations = result.Statii.Select(Function(p_name, p_index) New Station With {.Number = p_index + 1, .Caption = p_name}).
                OrderBy(Function(p_station) p_station.Caption, Alfabetic).ThenBy(Function(p_station) p_station.Number).ToList()
            _start.Items.AddRange(stations)
            _end.Items.AddRange(stations)
            _product.Items.AddRange(result.Produse.Where(Function(p_product) Not _onlySubscriptions OrElse p_product.Cod <> "bilet").
                OrderBy(Function(p_product) p_product.Denumire, Alfabetic))
            StatusLine.Text = "Alegeți stațiile și produsul tarifar."
        Catch ex As Exception
            ShowFailure(ex)
        Finally
            If Not IsDisposed Then _route.Enabled = True
        End Try
    End Sub

    Private Sub ResetQuote()
        Selection = Nothing
        Quote = Nothing
        Confirm.Enabled = False
        _read.Enabled = _start.SelectedItem IsNot Nothing AndAlso _end.SelectedItem IsNot Nothing AndAlso _product.SelectedItem IsNot Nothing
        StatusLine.Text = ""
    End Sub

    Private Async Sub ReadQuote(p_sender As Object, p_event As EventArgs)
        Dim route = TryCast(_route.SelectedItem, NavetaRuta)
        Dim start = TryCast(_start.SelectedItem, Station)
        Dim destination = TryCast(_end.SelectedItem, Station)
        Dim product = TryCast(_product.SelectedItem, NavetaProdus)
        If route Is Nothing OrElse start Is Nothing OrElse destination Is Nothing OrElse product Is Nothing Then Return
        If start.Number = destination.Number Then
            StatusLine.Text = "Alegeți două stații diferite."
            Return
        End If
        Dim selected As New NavetaSelectieTarif With {.Grupa = route.Grupa, .Cod = route.Cod, .Revizie = route.Revizie,
            .Denumire = route.Denumire, .Produs = product.Cod, .Plecare = start.Number, .Sosire = destination.Number}
        ResetQuote()
        _read.Enabled = False
        _route.Enabled = False
        _start.Enabled = False
        _end.Enabled = False
        _product.Enabled = False
        Try
            Dim result = Await _gate.RunAsync(Function() _api.GetNavetaTarifAsync(_sid, _month, selected, CancellationToken.None))
            If IsDisposed Then Return
            Selection = selected
            Quote = result
            StatusLine.Text = $"{Money(result.Bani)} lei · {result.Pdf}, pag. {result.Pagina}"
            Confirm.Enabled = True
        Catch ex As Exception
            ShowFailure(ex)
        Finally
            If Not IsDisposed Then
                _read.Enabled = True
                _route.Enabled = True
                _start.Enabled = True
                _end.Enabled = True
                _product.Enabled = True
            End If
        End Try
    End Sub
End Class
