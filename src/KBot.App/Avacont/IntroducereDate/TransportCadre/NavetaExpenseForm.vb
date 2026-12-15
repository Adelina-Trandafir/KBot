Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>One settlement document of a person (slices SC01-02 / SC01-06). Slice SC01-13: no buttons in the window («Alege tarif» is its own
''' ribbon button, «Salvare» applies the settlement, «Renunță» leaves); with a catalog tariff the justifying document is written by the tariff
''' itself; the own car takes the locality of the person and the cheapest route to the other one.</summary>
Friend Class NavetaExpenseForm
    Implements IViewRibbon, IRibbonActionsView

    Friend Const KeyCatalog As String = "naveta_alege_tarif"

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _month As Date
    Private ReadOnly _others As List(Of NavetaDecont)
    Private ReadOnly _existing As NavetaDecont
    Private ReadOnly _ready As Boolean
    Private _selection As NavetaSelectieTarif
    Private _quote As NavetaTarif
    Private _baseFromCatalog As Boolean
    Private ReadOnly _ribbon As NavetaDialogRibbon
    Private ReadOnly _readOnly As Boolean

    Public Property Result As NavetaDecont

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_month As Date,
                   k_people As IEnumerable(Of NavetaPrezenta), k_expenses As IEnumerable(Of NavetaDecont),
                   k_existing As NavetaDecont, k_group As String, k_readOnly As Boolean)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _month = k_month
        _existing = k_existing
        _others = k_expenses.Where(Function(k_item) k_item IsNot k_existing).ToList()
        _readOnly = k_readOnly
        _ribbon = New NavetaDialogRibbon(Me, "Aplică decontul", "Păstrează decontul scris în fereastră; se salvează odată cu luna.",
                                         AddressOf Confirm, Function() True)

        cmbPersoana.CaptionSelector = AddressOf PersoanaCaption
        cmbPersoana.Items.AddRange(k_people.OrderBy(Function(k_item) k_item.Nume, Alfabetic))
        NavetaChoice.Fill(cmbTip, New NavetaChoice("abonament", ModeLabel("abonament")), New NavetaChoice("auto", ModeLabel("auto")),
                          New NavetaChoice("bilet", ModeLabel("bilet")), New NavetaChoice("tren-alternativ", ModeLabel("tren-alternativ")),
                          New NavetaChoice("tren", ModeLabel("tren")))
        NavetaChoice.Fill(cmbSursa, New NavetaChoice("catalog", "Catalog CJ Prahova"), New NavetaChoice("manual", "Introducere manuală"))
        NavetaChoice.Fill(cmbPerioada, New NavetaChoice(NavetaDecont.Lunar, PeriodLabel(NavetaDecont.Lunar)),
                          New NavetaChoice(NavetaDecont.Saptamanal, PeriodLabel(NavetaDecont.Saptamanal)))
        NavetaChoice.Fill(cmbExceptie, New NavetaChoice("fara-abonament", ReasonLabel("fara-abonament")),
                          New NavetaChoice("mai-multe-mijloace", ReasonLabel("mai-multe-mijloace")),
                          New NavetaChoice("mai-multe-unitati", ReasonLabel("mai-multe-unitati")))

        If k_existing Is Nothing Then
            NavetaChoice.Select(cmbTip, If(k_group = "", "abonament", k_group))
            If cmbPersoana.Items.Count = 1 Then cmbPersoana.SelectedIndex = 0
            DefaultDays()
        Else
            cmbPersoana.SelectedItem = k_people.First(Function(k_item) k_item.IdOm = k_existing.IdOm)
            NavetaChoice.Select(cmbTip, k_existing.[Mod])
            NavetaChoice.Select(cmbPerioada, k_existing.Perioada)
            NavetaChoice.Select(cmbExceptie, k_existing.MotivBilet)
            txtRuta.Text = k_existing.Ruta
            txtDocument.Text = k_existing.Document
            txtValoare.Text = Money(k_existing.DocumentBani)
            txtZile.Text = k_existing.Zile.ToString(Ro)
            txtZileBaza.Text = If(k_existing.ZileBaza > 0, k_existing.ZileBaza.ToString(Ro), "")
            txtReferinta.Text = If(k_existing.ReferintaBani > 0, Money(k_existing.ReferintaBani), "")
            txtDocReferinta.Text = k_existing.DocumentReferinta
            chkAuto.Checked = k_existing.AutoEligibil
            _selection = k_existing.Catalog
            _quote = k_existing.Tarif
            _baseFromCatalog = k_existing.EsteAutoSaptamanal()
        End If
        NavetaChoice.Select(cmbSursa, If(_selection Is Nothing, "manual", "catalog"))
        RefreshOptions()
        _ready = True
        If k_readOnly Then
            DoarCitire(tlyCampuri)
            _ribbon.ReadOnlyFiche = True
        End If
    End Sub

    Private Function UsesCatalog() As Boolean
        Return NavetaChoice.Selected(cmbSursa) = "catalog"
    End Function

    Private Shared Function IsSubscription(k_mode As String) As Boolean
        Return k_mode = "abonament" OrElse k_mode = "tren" OrElse k_mode = "tren-alternativ"
    End Function

    Private Function IsWeeklyProduct() As Boolean
        Return UsesCatalog() AndAlso _selection IsNot Nothing AndAlso _selection.Produs.StartsWith("saptamanal", StringComparison.Ordinal)
    End Function

    ' The days proposed from the attendance. A weekly subscription covers its own days, so the operator types them.
    Private Sub DefaultDays()
        Dim k_person = TryCast(cmbPersoana.SelectedItem, NavetaPrezenta)
        If k_person Is Nothing Then Return
        If IsSubscription(NavetaChoice.Selected(cmbTip)) AndAlso NavetaChoice.Selected(cmbPerioada) = NavetaDecont.Saptamanal Then
            txtZile.Text = ""
            txtZileBaza.Text = If(IsWeeklyProduct() AndAlso _quote?.Zile IsNot Nothing, _quote.Zile.Value.ToString(Ro), "")
        Else
            txtZile.Text = k_person.ZilePrezente.ToString(Ro)
            txtZileBaza.Text = k_person.ZileProgram.ToString(Ro)
        End If
    End Sub

    Private Sub RefreshOptions()
        Dim k_mode = NavetaChoice.Selected(cmbTip)
        Dim k_catalog = UsesCatalog()
        ' A ticket tariff and a subscription tariff are not interchangeable.
        If _selection IsNot Nothing AndAlso k_mode <> "" AndAlso (k_mode = "bilet") <> (_selection.Produs = "bilet") Then
            _selection = Nothing
            _quote = Nothing
        End If
        Dim k_subscription = IsSubscription(k_mode)
        cmbPerioada.Enabled = k_subscription AndAlso Not k_catalog
        If k_subscription AndAlso k_catalog AndAlso _selection IsNot Nothing Then
            NavetaChoice.Select(cmbPerioada, If(IsWeeklyProduct(), NavetaDecont.Saptamanal, NavetaDecont.Lunar))
        End If

        Dim k_weeklyCar = k_mode = "auto" AndAlso IsWeeklyProduct()
        If k_weeklyCar AndAlso _quote?.Zile IsNot Nothing Then
            txtZileBaza.Text = _quote.Zile.Value.ToString(Ro)
            _baseFromCatalog = True
        ElseIf _baseFromCatalog Then
            Dim k_person = TryCast(cmbPersoana.SelectedItem, NavetaPrezenta)
            txtZileBaza.Text = If(k_person Is Nothing, "", k_person.ZileProgram.ToString(Ro))
            _baseFromCatalog = False
        End If

        txtZileBaza.Enabled = k_mode <> "bilet" AndAlso Not k_weeklyCar
        cmbExceptie.Enabled = k_mode = "bilet"
        txtReferinta.Enabled = k_mode = "tren-alternativ" OrElse (k_mode = "auto" AndAlso Not k_catalog)
        txtDocReferinta.Enabled = k_mode = "auto" OrElse k_mode = "tren-alternativ"
        chkAuto.Enabled = k_mode = "auto"
        txtTarif.Text = If(k_catalog AndAlso _quote IsNot Nothing, $"{Money(_quote.Bani)} lei · {_quote.Pdf}, pag. {_quote.Pagina}", "")
        ' Slice SC01-13: with a catalog tariff the document is what the catalog says; it is not typed.
        txtDocument.ReadOnly = k_catalog
        If k_catalog AndAlso Not _readOnly Then txtDocument.Text = If(_selection IsNot Nothing AndAlso _quote IsNot Nothing, CatalogDocument(), "")
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    ' Slice SC01-13: the justifying document of a catalog tariff, from the nomenclature of CJ Prahova (200 characters at most).
    Private Function CatalogDocument() As String
        Dim k_text = $"Tarife CJ Prahova {_month.ToString("MMMM yyyy", Ro)}, traseu {_selection.Cod} {_selection.Denumire}, " &
                     $"{_quote.StatiePlecare} – {_quote.StatieSosire}, {_quote.Pdf}, pag. {_quote.Pagina}"
        Return If(k_text.Length > txtDocument.MaxLength, k_text.Substring(0, txtDocument.MaxLength), k_text)
    End Function

    ' UI boundary (the lists that change which fields apply).
    Private Sub Optiune_Changed(sender As Object, e As EventArgs) Handles cmbTip.SelectedIndexChanged, cmbSursa.SelectedIndexChanged
        If Not _ready Then Return
        Try
            RefreshOptions()
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaExpenseForm.Options")
        End Try
    End Sub

    ' UI boundary.
    Private Sub Zile_SourceChanged(sender As Object, e As EventArgs) Handles cmbPersoana.SelectedIndexChanged, cmbPerioada.SelectedIndexChanged
        If Not _ready Then Return
        Try
            DefaultDays()
            RefreshOptions()
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaExpenseForm.Days")
        End Try
    End Sub

    ' The catalog window of tariffs; the own car passes the city of the person (slice SC01-13). Called from the async ribbon handler.
    Private Async Function ChooseTariffAsync() As Task
        If _readOnly OrElse Not UsesCatalog() Then Return
        Try
            Dim k_mode = NavetaChoice.Selected(cmbTip)
            Dim k_city = If(TryCast(cmbPersoana.SelectedItem, NavetaPrezenta)?.Oras, "")
            Using k_box As New NavetaTariffForm(_api, _gate, _sid, _month, k_mode = "bilet", k_mode = "auto", k_city)
                Await AvacontMain.ShowModalAsync(Me, k_box, MachetaRef.Create(KbotForm.MachetaTransportCadre))
                If IsDisposed OrElse k_box.DialogResult <> DialogResult.OK Then Return
                Dim k_previous = If(_quote Is Nothing, "", $"{_quote.StatiePlecare} – {_quote.StatieSosire}")
                _selection = k_box.Selection
                _quote = k_box.Quote
                Dim k_route = txtRuta.Text.Trim()
                If k_route = "" OrElse k_route = k_previous Then txtRuta.Text = $"{_quote.StatiePlecare} – {_quote.StatieSosire}"
                RefreshOptions()
            End Using
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaExpenseForm.Catalog")
        End Try
    End Function

    ' UI boundary (ribbon «Salvare»). The server checks the same rules again when the month is saved.
    Private Sub Confirm()
        Try
            Dim k_expense = ReadExpense()
            Result = k_expense
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaExpenseForm.Apply")
        End Try
    End Sub

    Private Function ReadExpense() As NavetaDecont
        Dim k_person = TryCast(cmbPersoana.SelectedItem, NavetaPrezenta)
        Dim k_mode = NavetaChoice.Selected(cmbTip)
        If k_person Is Nothing OrElse k_mode = "" Then Throw New ArgumentException("Alegeți cadrul didactic și tipul de decont.")
        If k_person.ZilePrezente < 1 Then Throw New ArgumentException("Cadrul didactic nu are zile de prezență în pontajul lunii.")
        Dim k_catalog = UsesCatalog()
        If k_catalog AndAlso (_selection Is Nothing OrElse _quote Is Nothing) Then
            Throw New ArgumentException("Alegeți tariful din catalogul CJ Prahova.")
        End If
        Dim k_period = If(IsSubscription(k_mode), NavetaChoice.Selected(cmbPerioada), "")
        If IsSubscription(k_mode) AndAlso k_period = "" Then
            Throw New ArgumentException("Alegeți dacă abonamentul este lunar sau săptămânal.")
        End If
        Dim k_document = txtDocument.Text.Trim()
        Dim k_route = txtRuta.Text.Trim()
        If k_document = "" OrElse k_route = "" Then Throw New ArgumentException("Completați ruta și datele documentului justificativ.")

        Dim k_expense As New NavetaDecont With {.IdDecont = If(_existing Is Nothing, 0, _existing.IdDecont), .IdOm = k_person.IdOm,
            .[Mod] = k_mode, .Perioada = k_period, .Ruta = k_route, .Document = k_document,
            .Catalog = If(k_catalog, _selection, Nothing), .Tarif = If(k_catalog, _quote, Nothing)}
        k_expense.Zile = ReadInt(txtZile, "Zilele de navetă", 1, k_person.ZilePrezente)
        If k_expense.EsteAutoSaptamanal() Then
            If _quote.Zile Is Nothing Then Throw New ArgumentException("Catalogul nu spune câte zile are abonamentul săptămânal ales.")
            k_expense.ZileBaza = _quote.Zile.Value
        ElseIf k_mode <> "bilet" Then
            k_expense.ZileBaza = ReadInt(txtZileBaza, "Zilele de bază", k_expense.Zile, k_person.ZileProgram)
        End If
        k_expense.DocumentBani = ReadMoney(txtValoare, "Valoarea documentului")

        If k_mode = "bilet" Then
            k_expense.MotivBilet = NavetaChoice.Selected(cmbExceptie)
            If k_expense.MotivBilet = "" Then Throw New ArgumentException("Alegeți excepția aplicabilă biletelor zilnice.")
        End If
        If k_mode = "tren-alternativ" OrElse k_mode = "auto" Then
            k_expense.DocumentReferinta = txtDocReferinta.Text.Trim()
            If k_expense.DocumentReferinta = "" Then Throw New ArgumentException("Indicați documentul care justifică valoarea de referință.")
            If k_mode = "tren-alternativ" OrElse Not k_catalog Then k_expense.ReferintaBani = ReadMoney(txtReferinta, "Valoarea de referință")
        End If
        If k_mode = "auto" Then
            If Not chkAuto.Checked Then Throw New ArgumentException("Confirmați eligibilitatea autoturismului, inclusiv condiția transportului gratuit.")
            k_expense.AutoEligibil = True
        End If

        If k_expense.EsteLunar() AndAlso _others.Any(Function(k_item) k_item.IdOm = k_person.IdOm AndAlso k_item.EsteLunar()) Then
            Throw New ArgumentException($"{k_person.Nume} are deja un abonament lunar (sau un decont cu autoturismul) în această lună. Nu se poate adăuga al doilea.")
        End If
        k_expense.Calculeaza()
        If k_mode = "auto" AndAlso k_expense.SumaBani > k_expense.DocumentBani Then
            Throw New ArgumentException("Bonurile de carburant nu acoperă decontul calculat după abonament.")
        End If
        Return k_expense
    End Function

    ' ── Ribbon (slice SC01-13) ──────────────────────────────────────────────────

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Titlu
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyCatalog}
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If k_key <> KeyCatalog OrElse _readOnly Then Return ViewButtonState.Hidden
        Return If(UsesCatalog(), ViewButtonState.Enabled, ViewButtonState.Dimmed)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (ribbon click).
    Public Async Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            Select Case k_key
                Case KeyCatalog : Await ChooseTariffAsync()
                Case Else : Throw New ArgumentException($"Unknown ribbon key: {k_key}.", NameOf(k_key))
            End Select
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaExpenseForm.RunRibbonButton")
        End Try
    End Sub

    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _ribbon.Actions
        End Get
    End Property
End Class
