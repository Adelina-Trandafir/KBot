Option Strict On
Imports System.Linq
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain

''' <summary>The choice of one published segment tariff (slices SC01-02 / SC01-06).</summary>
Friend Class NavetaTariffForm

    Private NotInheritable Class Station
        Public Property Number As Integer
        Public Property Caption As String
    End Class

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _month As Date
    Private ReadOnly _ticketOnly As Boolean

    Public Property Selection As NavetaSelectieTarif
    Public Property Quote As NavetaTarif

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_month As Date, k_ticketOnly As Boolean)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _month = k_month
        _ticketOnly = k_ticketOnly
        capBar.Text = $"{capBar.Text} · {k_month.ToString("MMMM yyyy", Ro)}"
        cmbTraseu.CaptionSelector = Function(k_item)
                                        Dim k_route = DirectCast(k_item, NavetaRuta)
                                        Return $"{k_route.Denumire} · {k_route.Cod}, grupa {k_route.Grupa}"
                                    End Function
        cmbPlecare.CaptionSelector = AddressOf StationCaption
        cmbSosire.CaptionSelector = AddressOf StationCaption
        cmbProdus.CaptionSelector = Function(k_item) DirectCast(k_item, NavetaProdus).Denumire
        ResetQuote()
    End Sub

    Private Shared Function StationCaption(k_item As Object) As String
        Dim k_station = DirectCast(k_item, Station)
        Return $"{k_station.Caption} ({k_station.Number})"
    End Function

    ' UI boundary (async Sub).
    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            UseWaitCursor = True
            Dim k_routes = Await _gate.RunAsync(Function() _api.GetNavetaRuteAsync(_sid, _month, CancellationToken.None))
            If IsDisposed Then Return
            cmbTraseu.Items.AddRange(k_routes.OrderBy(Function(k_route) k_route.Denumire, Alfabetic).
                ThenBy(Function(k_route) k_route.Grupa).ThenBy(Function(k_route) k_route.Cod, Alfabetic))
            If k_routes.Count = 0 Then Avertizeaza(Me, "Catalogul nu are o publicație pentru luna aleasă.")
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaTariffForm.Routes")
        Finally
            If Not IsDisposed Then UseWaitCursor = False
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub CmbTraseu_Changed(sender As Object, e As EventArgs) Handles cmbTraseu.SelectedIndexChanged
        Try
            Dim k_route = TryCast(cmbTraseu.SelectedItem, NavetaRuta)
            cmbPlecare.Items.Clear()
            cmbSosire.Items.Clear()
            cmbProdus.Items.Clear()
            ResetQuote()
            If k_route Is Nothing Then Return
            cmbTraseu.Enabled = False
            UseWaitCursor = True
            Dim k_line = Await _gate.RunAsync(Function() _api.GetNavetaTraseuAsync(_sid, _month, k_route, CancellationToken.None))
            If IsDisposed Then Return
            Dim k_stations = k_line.Statii.Select(Function(k_name, k_index) New Station With {.Number = k_index + 1, .Caption = k_name}).
                OrderBy(Function(k_station) k_station.Caption, Alfabetic).ThenBy(Function(k_station) k_station.Number).ToList()
            cmbPlecare.Items.AddRange(k_stations)
            cmbSosire.Items.AddRange(k_stations)
            cmbProdus.Items.AddRange(k_line.Produse.Where(Function(k_product) (k_product.Cod = "bilet") = _ticketOnly).
                OrderBy(Function(k_product) k_product.Denumire, Alfabetic))
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaTariffForm.Route")
        Finally
            If Not IsDisposed Then
                cmbTraseu.Enabled = True
                UseWaitCursor = False
            End If
        End Try
    End Sub

    ' UI boundary.
    Private Sub Segment_Changed(sender As Object, e As EventArgs) _
        Handles cmbPlecare.SelectedIndexChanged, cmbSosire.SelectedIndexChanged, cmbProdus.SelectedIndexChanged
        Try
            ResetQuote()
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaTariffForm.Segment")
        End Try
    End Sub

    Private Sub ResetQuote()
        Selection = Nothing
        Quote = Nothing
        txtTarif.Text = ""
        btnConfirma.Enabled = False
        btnCiteste.Enabled = cmbPlecare.SelectedItem IsNot Nothing AndAlso cmbSosire.SelectedItem IsNot Nothing AndAlso
                             cmbProdus.SelectedItem IsNot Nothing
    End Sub

    Private Sub LockChoices(k_locked As Boolean)
        cmbTraseu.Enabled = Not k_locked
        cmbPlecare.Enabled = Not k_locked
        cmbSosire.Enabled = Not k_locked
        cmbProdus.Enabled = Not k_locked
        btnCiteste.Enabled = Not k_locked
        UseWaitCursor = k_locked
    End Sub

    ' UI boundary.
    Private Async Sub BtnCiteste_Click(sender As Object, e As EventArgs) Handles btnCiteste.Click
        Try
            Dim k_route = TryCast(cmbTraseu.SelectedItem, NavetaRuta)
            Dim k_start = TryCast(cmbPlecare.SelectedItem, Station)
            Dim k_end = TryCast(cmbSosire.SelectedItem, Station)
            Dim k_product = TryCast(cmbProdus.SelectedItem, NavetaProdus)
            If k_route Is Nothing OrElse k_start Is Nothing OrElse k_end Is Nothing OrElse k_product Is Nothing Then Return
            If k_start.Number = k_end.Number Then
                Avertizeaza(Me, "Alegeți două stații diferite.")
                Return
            End If
            Dim k_selection As New NavetaSelectieTarif With {.Grupa = k_route.Grupa, .Cod = k_route.Cod, .Revizie = k_route.Revizie,
                .Denumire = k_route.Denumire, .Produs = k_product.Cod, .Plecare = k_start.Number, .Sosire = k_end.Number}
            ResetQuote()
            LockChoices(True)
            Try
                Dim k_quote = Await _gate.RunAsync(Function() _api.GetNavetaTarifAsync(_sid, _month, k_selection, CancellationToken.None))
                If IsDisposed Then Return
                Selection = k_selection
                Quote = k_quote
                txtTarif.Text = $"{Money(k_quote.Bani)} lei · {k_quote.Pdf}, pag. {k_quote.Pagina}"
                btnConfirma.Enabled = True
            Finally
                If Not IsDisposed Then LockChoices(False)
            End Try
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaTariffForm.Quote")
        End Try
    End Sub

    Private Sub BtnConfirma_Click(sender As Object, e As EventArgs) Handles btnConfirma.Click
        DialogResult = DialogResult.OK
    End Sub
End Class
