Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' The choice of one published segment tariff (slices SC01-02 / SC01-06). Slice SC01-13: «Traseu» (and the stations) can be typed, by name or
''' by route number; the window has no buttons («Citește tariful» is its own ribbon button, «Salvare» uses the tariff, «Renunță» leaves);
''' for the own car (<c>k_auto</c>) the two lists are localities, the departure one starts from the city of the person, and the route is the
''' cheapest the catalog has between them (the price stands for the distance).
''' </summary>
Friend Class NavetaTariffForm
    Implements IViewRibbon, IRibbonActionsView

    Friend Const KeyCiteste As String = "naveta_citeste_tarif"

    Private NotInheritable Class Station
        Public Property Number As Integer
        Public Property Caption As String
    End Class

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _month As Date
    Private ReadOnly _ticketOnly As Boolean
    Private ReadOnly _auto As Boolean
    Private ReadOnly _city As String
    Private ReadOnly _ribbon As NavetaDialogRibbon
    Private _busy As Boolean

    Public Property Selection As NavetaSelectieTarif
    Public Property Quote As NavetaTarif

    ''' <param name="k_auto">The own car: localities instead of the stations of one route, and the cheapest route between them.</param>
    ''' <param name="k_city">The city of the person (own car): the departure locality starts from it.</param>
    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_month As Date, k_ticketOnly As Boolean,
                   Optional k_auto As Boolean = False, Optional k_city As String = "")
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _month = k_month
        _ticketOnly = k_ticketOnly
        _auto = k_auto
        _city = If(k_city, "")
        _ribbon = New NavetaDialogRibbon(Me, "Folosește tariful", "Păstrează tariful citit pentru decont.", AddressOf Confirm,
                                         Function() Quote IsNot Nothing AndAlso Not _busy)
        capBar.Text = $"{capBar.Text} · {k_month.ToString("MMMM yyyy", Ro)}"
        cmbTraseu.CaptionSelector = Function(k_item)
                                        Dim k_route = DirectCast(k_item, NavetaRuta)
                                        Return $"{k_route.Denumire} · {k_route.Cod}, grupa {k_route.Grupa}"
                                    End Function
        cmbPlecare.CaptionSelector = AddressOf StationCaption
        cmbSosire.CaptionSelector = AddressOf StationCaption
        cmbProdus.CaptionSelector = Function(k_item) DirectCast(k_item, NavetaProdus).Denumire
        If _auto Then
            lblTraseu.Text = "Traseul cel mai scurt"
            lblPlecare.Text = "Localitate de plecare"
            lblSosire.Text = "Localitate de sosire"
            cmbTraseu.Editable = False
            cmbTraseu.Enabled = False
            cmbProdus.Items.AddRange(AutoProducts())
        End If
        ResetQuote()
    End Sub

    Private Function StationCaption(k_item As Object) As String
        Dim k_station = DirectCast(k_item, Station)
        Return If(_auto, k_station.Caption, $"{k_station.Caption} ({k_station.Number})")
    End Function

    ' UI boundary (async Sub).
    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            UseWaitCursor = True
            If _auto Then
                Await LoadLocalitiesAsync()
                Return
            End If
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

    ' Own car: every station name of the month is a locality; the departure one is the city of the person when the catalog has it.
    Private Async Function LoadLocalitiesAsync() As Task
        Dim k_names = Await _gate.RunAsync(Function() _api.GetNavetaStatiiAsync(_sid, _month, CancellationToken.None))
        If IsDisposed Then Return
        If k_names.Count = 0 Then
            Avertizeaza(Me, "Catalogul nu are o publicație pentru luna aleasă.")
            Return
        End If
        Dim k_stations = k_names.OrderBy(Function(k_name) k_name, Alfabetic).
            Select(Function(k_name) New Station With {.Number = 0, .Caption = k_name}).ToList()
        cmbPlecare.Items.AddRange(k_stations)
        cmbSosire.Items.AddRange(k_stations)
        Dim k_wanted = Plain(_city)
        If k_wanted.Length = 0 Then Return
        Dim k_index = k_stations.FindIndex(Function(k_item) Plain(k_item.Caption) = k_wanted)
        If k_index < 0 Then k_index = k_stations.FindIndex(Function(k_item) Plain(k_item.Caption).StartsWith(k_wanted, StringComparison.Ordinal))
        If k_index >= 0 Then cmbPlecare.SelectedIndex = k_index
    End Function

    ' UI boundary.
    Private Async Sub CmbTraseu_Changed(sender As Object, e As EventArgs) Handles cmbTraseu.SelectedIndexChanged
        Try
            If _auto Then Return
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
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    Private Function CanRead() As Boolean
        Return Not _busy AndAlso cmbPlecare.SelectedItem IsNot Nothing AndAlso cmbSosire.SelectedItem IsNot Nothing AndAlso
               cmbProdus.SelectedItem IsNot Nothing
    End Function

    Private Sub LockChoices(k_locked As Boolean)
        _busy = k_locked
        cmbTraseu.Enabled = Not k_locked AndAlso Not _auto
        cmbPlecare.Enabled = Not k_locked
        cmbSosire.Enabled = Not k_locked
        cmbProdus.Enabled = Not k_locked
        UseWaitCursor = k_locked
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    Private Async Function ReadQuoteAsync() As Task
        If Not CanRead() Then Return
        Dim k_start = TryCast(cmbPlecare.SelectedItem, Station)
        Dim k_end = TryCast(cmbSosire.SelectedItem, Station)
        Dim k_product = TryCast(cmbProdus.SelectedItem, NavetaProdus)
        If k_start Is Nothing OrElse k_end Is Nothing OrElse k_product Is Nothing Then Return
        If _auto Then
            If String.Equals(k_start.Caption, k_end.Caption, StringComparison.Ordinal) Then
                Avertizeaza(Me, "Alegeți două localități diferite.")
                Return
            End If
            ResetQuote()
            LockChoices(True)
            Try
                Dim k_best = Await _gate.RunAsync(Function() _api.GetNavetaDrumScurtAsync(_sid, _month, k_start.Caption, k_end.Caption,
                                                                                           k_product.Cod, CancellationToken.None))
                If IsDisposed Then Return
                Selection = k_best.Selectie
                Quote = k_best.Tarif
                ShowChosenRoute(k_best.Selectie)
                txtTarif.Text = $"{Money(k_best.Tarif.Bani)} lei · {k_best.Tarif.Pdf}, pag. {k_best.Tarif.Pagina}"
            Finally
                If Not IsDisposed Then LockChoices(False)
            End Try
            Return
        End If
        Dim k_route = TryCast(cmbTraseu.SelectedItem, NavetaRuta)
        If k_route Is Nothing Then Return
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
        Finally
            If Not IsDisposed Then LockChoices(False)
        End Try
    End Function

    ' Own car: the route the server found is shown in the (locked) list at the top.
    Private Sub ShowChosenRoute(k_selection As NavetaSelectieTarif)
        cmbTraseu.Items.Clear()
        cmbTraseu.Items.Add(New NavetaRuta With {.Revizie = k_selection.Revizie, .Grupa = k_selection.Grupa, .Cod = k_selection.Cod,
                                                 .Denumire = k_selection.Denumire})
        cmbTraseu.SelectedIndex = 0
    End Sub

    ' UI boundary (ribbon «Salvare»).
    Private Sub Confirm()
        Try
            If Quote Is Nothing Then Return
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaTariffForm.Confirm")
        End Try
    End Sub

    ' ── Ribbon (slice SC01-13) ──────────────────────────────────────────────────

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Titlu
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyCiteste}
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If k_key <> KeyCiteste Then Return ViewButtonState.Hidden
        Return If(CanRead(), ViewButtonState.Enabled, ViewButtonState.Dimmed)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (ribbon click).
    Public Async Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            Select Case k_key
                Case KeyCiteste : Await ReadQuoteAsync()
                Case Else : Throw New ArgumentException($"Unknown ribbon key: {k_key}.", NameOf(k_key))
            End Select
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaTariffForm.Quote")
        End Try
    End Sub

    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _ribbon.Actions
        End Get
    End Property
End Class
