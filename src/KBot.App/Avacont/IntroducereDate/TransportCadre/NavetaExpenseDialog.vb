Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

Friend NotInheritable Class NavetaExpenseDialog
    Inherits NavetaDialog

    Private NotInheritable Class Choice
        Public ReadOnly Key As String
        Public ReadOnly Caption As String

        Public Sub New(p_key As String, p_caption As String)
            Key = p_key
            Caption = p_caption
        End Sub
    End Class

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _month As Date
    Private ReadOnly _person As KBotComboBox = ComboField(Of NavetaPrezenta)(Function(p_item) p_item.Nume)
    Private ReadOnly _mode As KBotComboBox = ComboField(Of Choice)(Function(p_item) p_item.Caption)
    Private ReadOnly _tariffSource As KBotComboBox = ComboField(Of Choice)(Function(p_item) p_item.Caption)
    Private ReadOnly _reason As KBotComboBox = ComboField(Of Choice)(Function(p_item) p_item.Caption)
    Private ReadOnly _route As KBotTextBox = TextField(250)
    Private ReadOnly _document As KBotTextBox = TextField(200)
    Private ReadOnly _days As KBotTextBox = TextField(2)
    Private ReadOnly _baseDays As KBotTextBox = TextField(2)
    Private ReadOnly _paid As KBotTextBox = TextField(13)
    Private ReadOnly _referenceValue As KBotTextBox = TextField(13)
    Private ReadOnly _referenceDocument As KBotTextBox = TextField(200)
    Private ReadOnly _autoEligible As New KBotCheckBox With {.Text = "Eligibilitatea pentru autoturism a fost verificată"}
    Private ReadOnly _catalogLabel As New Label With {.TextAlign = ContentAlignment.MiddleLeft, .AutoEllipsis = True}
    Private ReadOnly _catalogButton As New KBotButton With {.Text = "Alege tarif CJ Prahova"}
    Private _selection As NavetaSelectieTarif
    Private _quote As NavetaTarif
    Public Property Result As NavetaDecont

    Public Sub New(p_api As ApiClient, p_gate As ReauthGate, p_sid As Integer, p_month As Date,
                   p_people As IEnumerable(Of NavetaPrezenta), p_existing As NavetaDecont, p_group As String)
        MyBase.New("Decont navetă", 620)
        _api = p_api
        _gate = p_gate
        _sid = p_sid
        _month = p_month
        _person.Items.AddRange(p_people.OrderBy(Function(p_item) p_item.Nume, Alfabetic))
        _mode.Items.AddRange({New Choice("abonament", "Abonament auto/naval"), New Choice("auto", "Autoturism propriu"),
            New Choice("bilet", "Bilete zilnice"), New Choice("tren-alternativ", "Tren alternativ clasa a II-a"),
            New Choice("tren", "Tren clasa a II-a")})
        _reason.Items.AddRange({New Choice("fara-abonament", "Pe rută nu se emite abonament"),
            New Choice("mai-multe-mijloace", "Se folosesc mai multe mijloace de transport"),
            New Choice("mai-multe-unitati", "Normă în unități din localități diferite")})
        _tariffSource.Items.AddRange({New Choice("catalog", "Catalog CJ Prahova"), New Choice("manual", "Introducere manuală")})
        _route.PlaceholderText = "Localitate de plecare – localitate de destinație"

        AddField("Cadru didactic", _person)
        AddField("Tip de decont", _mode)
        AddField("Sursa tarifului", _tariffSource)
        AddField("Ruta efectuată", _route)
        AddField("Catalog de tarife", _catalogButton)
        AddField("Tarif ales", _catalogLabel)
        AddField("Document justificativ", _document)
        AddField("Valoare document / bonuri (lei)", _paid)
        AddField("Zile de navetă pentru decont", _days)
        AddField("Zile de bază pentru proporție", _baseDays)
        AddField("Excepție pentru bilete zilnice", _reason)
        AddField("Abonament / plafon manual (lei)", _referenceValue)
        AddField("Documentul de referință", _referenceDocument)
        AddField("Autoturism", _autoEligible)
        Confirm.Text = "Aplică decontul"

        If p_existing Is Nothing Then
            SetChoice(_mode, If(p_group = "", "abonament", p_group))
            If _person.Items.Count = 1 Then _person.SelectedIndex = 0
            DefaultDays()
        Else
            _person.SelectedItem = p_people.First(Function(p_person) p_person.IdOm = p_existing.IdOm)
            SetChoice(_mode, p_existing.[Mod])
            SetChoice(_reason, p_existing.MotivBilet)
            _route.Text = p_existing.Ruta
            _document.Text = p_existing.Document
            _paid.Text = Money(p_existing.DocumentBani)
            _days.Text = p_existing.Zile.ToString(Ro)
            _baseDays.Text = If(p_existing.ZileBaza > 0, p_existing.ZileBaza.ToString(Ro), "")
            _referenceValue.Text = If(p_existing.ReferintaBani > 0, Money(p_existing.ReferintaBani), "")
            _referenceDocument.Text = p_existing.DocumentReferinta
            _autoEligible.Checked = p_existing.AutoEligibil
            _selection = p_existing.Catalog
            _quote = p_existing.Tarif
        End If
        SetChoice(_tariffSource, If(_selection Is Nothing, "manual", "catalog"))
        RefreshOptions()
        AddHandler _mode.SelectedIndexChanged, Sub(p_sender, p_event) RefreshOptions()
        AddHandler _tariffSource.SelectedIndexChanged, Sub(p_sender, p_event) RefreshOptions()
        AddHandler _person.SelectedIndexChanged, Sub(p_sender, p_event) DefaultDays()
        AddHandler _catalogButton.Click, AddressOf SelectTariff
        AddHandler Confirm.Click, AddressOf ApplyExpense
    End Sub

    Private Shared Sub SetChoice(p_combo As KBotComboBox, p_key As String)
        For index As Integer = 0 To p_combo.Items.Count - 1
            If DirectCast(p_combo.Items(index), Choice).Key <> p_key Then Continue For
            p_combo.SelectedIndex = index
            Exit For
        Next
    End Sub

    Private Sub DefaultDays()
        Dim person = TryCast(_person.SelectedItem, NavetaPrezenta)
        If person Is Nothing Then Return
        _days.Text = person.ZilePrezente.ToString(Ro)
        _baseDays.Text = person.ZileProgram.ToString(Ro)
    End Sub

    Private Sub RefreshOptions()
        Dim mode = TryCast(_mode.SelectedItem, Choice)?.Key
        Dim fromCatalog = UsesCatalog()
        _baseDays.Enabled = mode <> "bilet"
        _reason.Enabled = mode = "bilet"
        _referenceValue.Enabled = mode = "tren-alternativ" OrElse (mode = "auto" AndAlso Not fromCatalog)
        _referenceDocument.Enabled = mode = "auto" OrElse mode = "tren-alternativ"
        _autoEligible.Enabled = mode = "auto"
        _catalogButton.Enabled = fromCatalog
        _catalogLabel.Text = If(fromCatalog AndAlso _quote IsNot Nothing, $"{Money(_quote.Bani)} lei · {_quote.Pdf}, pag. {_quote.Pagina}", "")
    End Sub

    Private Function UsesCatalog() As Boolean
        Return TryCast(_tariffSource.SelectedItem, Choice)?.Key = "catalog"
    End Function

    Private Sub SelectTariff(p_sender As Object, p_event As EventArgs)
        Try
            Dim onlySubscriptions As Boolean = TryCast(_mode.SelectedItem, Choice)?.Key = "auto"
            Using dialogue As New NavetaTariffDialog(_api, _gate, _sid, _month, onlySubscriptions)
                If dialogue.ShowDialog(Me) <> DialogResult.OK Then Return
                Dim previousRoute As String = If(_quote Is Nothing, "", $"{_quote.StatiePlecare} – {_quote.StatieSosire}")
                _selection = dialogue.Selection
                _quote = dialogue.Quote
                Dim itinerary = _route.Text.Trim()
                If itinerary = "" OrElse itinerary = previousRoute Then _route.Text = $"{_quote.StatiePlecare} – {_quote.StatieSosire}"
                RefreshOptions()
            End Using
        Catch ex As Exception
            ShowFailure(ex)
        End Try
    End Sub

    Private Sub ApplyExpense(p_sender As Object, p_event As EventArgs)
        Try
            Dim person = TryCast(_person.SelectedItem, NavetaPrezenta)
            Dim mode = TryCast(_mode.SelectedItem, Choice)?.Key
            Dim document = _document.Text.Trim()
            Dim itinerary = _route.Text.Trim()
            Dim referenceDocument = _referenceDocument.Text.Trim()
            If person Is Nothing OrElse mode Is Nothing Then Throw New ArgumentException("Alegeți cadrul didactic și tipul de decont.")
            If person.ZilePrezente < 1 Then Throw New ArgumentException("Cadrul didactic nu are zile de prezență în pontajul lunii.")
            Dim fromCatalog = UsesCatalog()
            Dim selection = If(fromCatalog, _selection, Nothing)
            Dim quote = If(fromCatalog, _quote, Nothing)
            If fromCatalog AndAlso (selection Is Nothing OrElse quote Is Nothing) Then Throw New ArgumentException("Alegeți tariful din catalogul CJ Prahova.")
            If document = "" OrElse itinerary = "" Then Throw New ArgumentException("Completați ruta și datele documentului justificativ.")
            Dim days = ReadInt(_days, "Zilele de navetă", 1, person.ZilePrezente)
            Dim baseDays = If(mode = "bilet", 0, ReadInt(_baseDays, "Zilele de bază", days, person.ZileProgram))
            Dim paid = ReadMoney(_paid, "Valoarea documentului")
            Dim reason = If(TryCast(_reason.SelectedItem, Choice)?.Key, "")
            Dim referenceValue = 0
            If mode = "bilet" AndAlso reason = "" Then Throw New ArgumentException("Alegeți excepția aplicabilă biletelor zilnice.")
            If mode = "tren-alternativ" OrElse mode = "auto" Then
                If referenceDocument = "" Then Throw New ArgumentException("Indicați documentul care justifică valoarea de referință.")
                If mode = "tren-alternativ" OrElse Not fromCatalog Then referenceValue = ReadMoney(_referenceValue, "Valoarea de referință")
            End If
            If mode = "auto" Then
                If Not _autoEligible.Checked Then Throw New ArgumentException("Confirmați eligibilitatea autoturismului, inclusiv condiția transportului gratuit.")
                If selection IsNot Nothing AndAlso selection.Produs = "bilet" Then Throw New ArgumentException("Alegeți un abonament pentru calculul autoturismului.")
            End If
            Dim expense As New NavetaDecont With {.IdOm = person.IdOm, .[Mod] = mode, .Ruta = itinerary, .Document = document,
                .Zile = days, .ZileBaza = baseDays, .DocumentBani = paid, .ReferintaBani = referenceValue,
                .MotivBilet = If(mode = "bilet", reason, ""), .AutoEligibil = mode = "auto" AndAlso _autoEligible.Checked,
                .DocumentReferinta = If(mode = "auto" OrElse mode = "tren-alternativ", referenceDocument, ""), .Catalog = selection, .Tarif = quote}
            expense.Calculeaza()
            If mode = "auto" AndAlso expense.SumaBani > paid Then Throw New ArgumentException("Bonurile de carburant nu acoperă decontul calculat după abonament.")
            Result = expense
            AcceptResult()
        Catch ex As Exception
            ShowFailure(ex)
        End Try
    End Sub
End Class
