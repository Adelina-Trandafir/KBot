Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Vederea Sumar (felia 0011) — echivalentul Access frmFX_MAIN_Sumar: un bloc de
''' antet cu datele angajamentului plus o grilă continuă cu un rând per INDICATOR.
''' Read-only prin definiție (vedere de consultare); grila e un
''' <see cref="KBotDataView"/> cu <c>ReadOnlyGrid = True</c>.
''' Datele vin din GET /api/forexe/sumar, întotdeauna prin plasa de re-autentificare
''' a shell-ului (401 -> re-login -> reia o dată).
''' </summary>
Public Class SumarView
    Implements IAngajamentView, IThemedControl

    ' Cheile coloanelor — o singură definiție, folosită și la creare și la umplere,
    ' ca un typo să nu ajungă o coloană goală în producție.
    Private Const COL_CLSF As String = "clsf"
    Private Const COL_INDICATOR As String = "cod_indicator"
    Private Const COL_CREDIT_BUG As String = "credit_bug"
    Private Const COL_REZERVARI As String = "total_rezervari"
    Private Const COL_RECEPTII As String = "total_receptii"
    Private Const COL_PLATI As String = "total_plati"
    Private Const COL_REVIZII As String = "total_revizii"
    Private Const COL_ORDONANTARI As String = "total_ordonantari"
    ' Private Const COL_PARTENER As String = "partener"

    Private ReadOnly _apiClient As IApiClient
    ' Plasa 401 a shell-ului (MainForm.WithReauth), specializată pe SumarInfo:
    ' politica de re-login rămâne într-un singur loc, vederea doar o folosește.
    Private ReadOnly _withReauth As Func(Of Func(Of Task(Of SumarInfo)), Task(Of SumarInfo))

    ' Codul angajamentului CERUT ultima dată. Operatorul poate parcurge arborele
    ' rapid, iar răspunsurile pot veni în altă ordine decât cererile: un răspuns a
    ' cărui cheie nu mai e cea curentă se ARUNCĂ, altfel grila ar arăta datele unui
    ' angajament sub antetul altuia.
    Private _requestedCod As String

    ' Slice 0084-02: the 401 net of the «Asociaza parteneri» window. Optional: a host without it
    ' simply never shows the button.
    Private ReadOnly _partnersReauth As SumarPartnersReauth

    ' Slice 0084-04: can the angajament on screen be associated with partners (it has a DDF)? The ribbon button follows it.
    Private _canAssociatePartners As Boolean

    ''' <summary>True when the angajament shown has a DDF, so «Asociaza parteneri» has something to write to.</summary>
    Friend ReadOnly Property CanAssociatePartners As Boolean
        Get
            Return _canAssociatePartners
        End Get
    End Property

    ''' <summary>Raised when <see cref="CanAssociatePartners"/> changed (the ribbon button enables / dims).</summary>
    Friend Event PartnersAvailabilityChanged As EventHandler

    Private Sub SetCanAssociatePartners(k_value As Boolean)
        If _canAssociatePartners = k_value Then Return
        _canAssociatePartners = k_value
        RaiseEvent PartnersAvailabilityChanged(Me, EventArgs.Empty)
    End Sub

    Public Sub New(apiClient As IApiClient,
                   withReauth As Func(Of Func(Of Task(Of SumarInfo)), Task(Of SumarInfo)),
                   Optional partnersReauth As SumarPartnersReauth = Nothing)
        ArgumentNullException.ThrowIfNull(apiClient)
        ArgumentNullException.ThrowIfNull(withReauth)
        InitializeComponent()
        _apiClient = apiClient
        _withReauth = withReauth
        _partnersReauth = partnersReauth
        'BuildColumns()
        ShowEmpty("Selectați un angajament din arbore.")
    End Sub

    ''' <summary>
    ''' Slice 0097-15: the list of the active angajamente (the «Sumar Angajamente» overview) that this view shows while NO angajament is selected.
    ''' The shell hands it what it works with (<see cref="SumarAngajamenteView.Bind"/>).
    ''' </summary>
    Friend ReadOnly Property Overview As SumarAngajamenteView
        Get
            Return listaActive
        End Get
    End Property

    Public ReadOnly Property ViewKey As String Implements IAngajamentView.ViewKey
        Get
            Return "sumar"
        End Get
    End Property

    ' Coloanele grilei. Cele cinci coloane de bani sunt Text cu FormatString="N2" și
    ' aliniere la dreapta — nu se editează nimic, deci nu e nevoie de un tip numeric.
    'Private Sub BuildColumns()
    '    Try
    '        grid.AddColumn(COL_CLSF, "Clasificație", KBotColumnType.Text, 190)
    '        grid.AddColumn(COL_INDICATOR, "Indicator", KBotColumnType.Text, 120)
    '        AddMoneyColumn(COL_REZERVARI, "Rezervări")
    '        AddMoneyColumn(COL_RECEPTII, "Recepții")
    '        AddMoneyColumn(COL_PLATI, "Plăți")
    '        AddMoneyColumn(COL_REVIZII, "Revizii")
    '        AddMoneyColumn(COL_ORDONANTARI, "Ordonanțări")
    '        ' grid.AddColumn(COL_PARTENER, "Partener", KBotColumnType.Text, 220)
    '        ' Clasificația e cea mai lată și cea după care se citește tabelul —
    '        ' rămâne fixă la stânga când operatorul derulează spre coloanele de bani.
    '        grid.FrozenColumnCount = 1
    '    Catch ex As Exception
    '        GlobalErrorLog.Write("SumarView.BuildColumns", ex)
    '        Throw
    '    End Try
    'End Sub

    'Private Sub AddMoneyColumn(key As String, header As String)
    '    Dim col As KBotDataColumn = grid.AddColumn(key, header, KBotColumnType.Text, 110)
    '    col.FormatString = "N2"
    '    col.TextAlign = ContentAlignment.MiddleRight
    'End Sub

    ''' <summary>
    ''' Selecția din arbore s-a schimbat. Fără angajament (nod de capitol / deselectare)
    ''' NU se face niciun apel de rețea — doar se golește vederea.
    ''' </summary>
    Public Sub SetContext(info As AngajamentTreeInfo) Implements IAngajamentView.SetContext
        Try
            Dim cod As String = info?.CodAngajament
            If String.IsNullOrWhiteSpace(cod) Then
                ' Invalidează orice răspuns aflat în zbor (vezi _requestedCod).
                _requestedCod = Nothing
                SetCanAssociatePartners(False)
                ClearHeader()
                grid.ClearRows()
                ShowEmpty("Selectați un angajament din arbore.")
                ' Slice 0097-15: with nothing selected the view shows the list of the active angajamente, not an empty sentence.
                ShowOverview()
                Return
            End If

            _requestedCod = cod
            HideOverview()

            ' Slice 0084-02: the partners are associated with the angajament's DDF, so an
            ' angajament that has none has nothing to associate with and the ribbon button is dimmed.
            SetCanAssociatePartners(_partnersReauth IsNot Nothing AndAlso info.AreDDF)

            ' THE HEADER IS FILLED NOW, from the tree row (operator, 08.09.2026).
            ' An angajament that is only in the list -- added by the footer's right icon, with a
            ' header and nothing else -- has no indicators, so `GetSumarAsync` returns no header
            ' and the view stayed completely blank: not even the code the operator had just
            ' selected. The tree row already carries nearly the whole header (code, description,
            ' state, the two dates, loaded/taken), so what is KNOWN shows immediately and only
            ' then does whatever the server brings land on top. Nothing is invented: DataFX is
            ' the one header field the tree does not have, and it stays empty until the server
            ' answers.
            FillHeaderFromTree(info)
            ' Slice KM01-02: the grid stays on screen while the server answers, without the rows of
            ' the previous angajament.
            grid.ClearRows()
            ShowGrid()
            ' Fire-and-forget deliberat: SetContext e apelat dintr-un handler sincron
            ' al shell-ului, iar încărcarea nu are voie să blocheze firul UI. Metoda
            ' își tratează singură TOATE erorile (nu iese nicio excepție neobservată).
            LoadAsync(cod)
        Catch ex As Exception
            GlobalErrorLog.Write("SumarView.SetContext", ex)
            Throw
        End Try
    End Sub

    ' Slice 0097-15: the overview takes the place of the header and of the grid while no angajament is selected.
    Private Sub ShowOverview()
        Dim k_changed As Boolean = Not listaActive.Visible
        pnlHeader.Visible = False
        lblEmpty.Visible = False
        grid.Visible = False
        listaActive.Visible = True
        LoadOverviewIfNeeded()
        ' The ribbon follows (the manual download instead of «Asociaza parteneri»).
        If k_changed Then RaiseEvent PartnersAvailabilityChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub HideOverview()
        Dim k_changed As Boolean = listaActive.Visible
        listaActive.Visible = False
        pnlHeader.Visible = True
        If k_changed Then RaiseEvent PartnersAvailabilityChanged(Me, EventArgs.Empty)
    End Sub

    ''' <summary>Slice 0097-15: the list of the active angajamente is what the view shows now (no angajament selected).</summary>
    Friend ReadOnly Property OverviewShown As Boolean
        Get
            Return listaActive.Visible
        End Get
    End Property

    ' UI boundary (async Sub): the overview shows its own failures; a surprise is logged.
    Private Async Sub LoadOverviewIfNeeded()
        Try
            Await listaActive.EnsureLoadedAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SumarView.LoadOverviewIfNeeded", ex)
        End Try
    End Sub

    ' Încărcarea propriu-zisă. Boundary UI: logăm și ARĂTĂM eroarea, nu o aruncăm mai
    ' departe — nu există cine să o prindă (apelul e pornit fără await din SetContext).
    Private Async Sub LoadAsync(cod As String)
        Try
            Dim data As SumarInfo = Await _withReauth(
                Function() _apiClient.GetSumarAsync(cod, CancellationToken.None)).ConfigureAwait(True)

            ' Răspuns depășit: între timp operatorul a selectat alt angajament (sau a
            ' deselectat). Îl aruncăm — altfel ar suprascrie o selecție mai nouă.
            If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return

            If data Is Nothing OrElse data.Header Is Nothing Then
                ' The header is NOT cleared any more: the one SetContext put there from the
                ' tree row is everything known about this angajament, and it beats nothing. The
                ' server has no header because there are no indicators -- that does not delete
                ' what we already have.
                grid.ClearRows()
                ShowEmpty("Angajamentul nu are indicatori. Se arată doar datele din listă.")
                Return
            End If

            FillHeader(data.Header)
            FillRows(data.Rows)
        Catch ex As ApiException
            If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return
            GlobalErrorLog.Write("SumarView.LoadAsync", ex)
            ' The tree header STAYS on the error path too: the server did not answer, but the
            ' selected angajament is still the same one, and the operator has to see which.
            grid.ClearRows()
            ' Mesajul din câmpul «error» al serverului, deja în română — niciodată JSON brut.
            ShowEmpty(ex.Message)
        Catch ex As Exception
            If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return
            GlobalErrorLog.Write("SumarView.LoadAsync", ex)
            grid.ClearRows()
            ShowEmpty("Sumarul nu a putut fi încărcat. Detalii în jurnalul de erori.")
        End Try
    End Sub

    Private Sub FillHeader(header As SumarHeader)
        lblCod.Text = header.CodAngajament
        lblDataFx.Text = FormatDate(header.DataFX)
        lblDataCreare.Text = FormatDate(header.DataCreare)
        lblDataDef.Text = FormatDate(header.DataDefinitivare)
        lblStare.Text = header.Stare
        lblDescriere.Text = header.Descriere
        lblStatus.Text = $"{YesNo(header.Incarcat)} / {YesNo(header.Preluat)}"
    End Sub

    ''' <summary>
    ''' The header taken from the TREE ROW, shown before any network call, so that an
    ''' angajament which is only in the list (no indicators, no history) is still seen with what
    ''' it has: code, description, state, the dates, and loaded/taken.
    ''' </summary>
    ''' <remarks>
    ''' <c>DataFX</c> stays EMPTY: it is the one header field <c>GET /api/forexe/tree</c> does
    ''' not return, so there is nowhere to take it from here. It fills in if and when
    ''' <c>GetSumarAsync</c> answers.
    ''' </remarks>
    Private Sub FillHeaderFromTree(info As AngajamentTreeInfo)
        lblCod.Text = If(info.CodAngajament, String.Empty)
        lblDataFx.Text = String.Empty
        lblDataCreare.Text = FormatDate(info.DataCreare)
        lblDataDef.Text = FormatDate(info.DataDefinitivare)
        lblStare.Text = If(info.Stare, String.Empty)
        lblDescriere.Text = If(info.Descriere, String.Empty)
        lblStatus.Text = $"{YesNo(info.EIncarcat)} / {YesNo(info.EPreluat)}"
    End Sub

    Private Sub ClearHeader()
        lblCod.Text = String.Empty
        lblDataFx.Text = String.Empty
        lblDataCreare.Text = String.Empty
        lblDataDef.Text = String.Empty
        lblStare.Text = String.Empty
        lblDescriere.Text = String.Empty
        lblStatus.Text = String.Empty
    End Sub

    ' BeginUpdate/EndUpdate: o singură repictare la final, nu una per rând.
    Private Sub FillRows(rows As List(Of SumarRow))
        grid.BeginUpdate()
        Try
            grid.ClearRows()
            If rows IsNot Nothing Then
                For Each r As SumarRow In rows
                    Dim row As KBotDataRow = grid.AddRow()
                    row(COL_CLSF) = r.Clsf
                    row(COL_INDICATOR) = r.CodIndicator
                    row(COL_CREDIT_BUG) = r.CreditBugetar
                    row(COL_REZERVARI) = r.TotalRezervari
                    row(COL_RECEPTII) = r.TotalReceptii
                    row(COL_PLATI) = r.TotalPlati
                    row(COL_REVIZII) = r.TotalRevizii
                    row(COL_ORDONANTARI) = r.TotalOrdonantari
                    ' row(COL_PARTENER) = r.Partener
                Next
            End If
        Finally
            grid.EndUpdate()
        End Try

        If grid.RowCount = 0 Then
            ShowEmpty("Angajamentul nu are indicatori.")
        Else
            ShowGrid()
        End If
    End Sub

    ' Starea goală acoperă grila; antetul rămâne vizibil (poate purta deja date).
    Private Sub ShowEmpty(message As String)
        lblEmpty.Text = message
        lblEmpty.Visible = True
        grid.Visible = False
    End Sub

    Private Sub ShowGrid()
        lblEmpty.Visible = False
        grid.Visible = True
    End Sub

    Private Shared Function FormatDate(value As Date?) As String
        Return If(value.HasValue, value.Value.ToString("dd.MM.yyyy"), String.Empty)
    End Function

    Private Shared Function YesNo(value As Boolean) As String
        Return If(value, "Da", "Nu")
    End Function

    ''' <summary>
    ''' Reaplică culorile schemei. Grila NU se atinge aici: <c>KBotDataView</c> e el însuși
    ''' <c>IThemedControl</c> și își ia schema singur.
    '''
    ''' <para><b>Atenție la cum ajunge ea acolo</b> (bug găsit în 0028-03): <c>Traverse</c> se
    ''' OPREȘTE la primul <c>IThemedControl</c>, iar vederea asta e unul — deci grila nu era atinsă
    ''' de nimeni și rămânea pe culorile ei implicite, cât timp aceeași grilă pusă direct pe un
    ''' formular (bancul de probă) se colora corect. Predarea schemei către controalele
    ''' auto-tematizate IMBRICATE se face acum în <c>ThemeManager.ApplyToNestedThemed</c>, o dată
    ''' pentru toate vederile — nu prin câte un apel copiat în fiecare <c>ApplyTheme</c> de aici,
    ''' care s-ar uita exact la a șaptea vedere.</para>
    ''' </summary>
    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            ' Same background rule as every other panel / KBotTableLayoutPanel (0129-02): Classic Window, Dark SurfaceAlt, rest Surface.
            Dim k_surface As Color = If(scheme.Style.UseSystemColors, SystemColors.Window, If(scheme.IsDark, scheme.Palette.SurfaceAltColor, scheme.Palette.SurfaceColor))
            BackColor = k_surface

            pnlHeader.BackColor = k_surface
            tblHeader.BackColor = k_surface

            ' Etichetele-titlu sunt estompate; valorile stau în culoarea normală a textului.
            For Each caption As Label In New Label() {lblCodCaption, lblDataFxCaption,
                                                      lblDataCreareCaption, lblDataDefCaption,
                                                      lblStareCaption, lblStatusCaption,
                                                      lblDescriereCaption}
                caption.ForeColor = scheme.Palette.TextDimColor
                caption.BackColor = k_surface
            Next

            For Each value As Label In New Label() {lblCod, lblDataFx, lblDataCreare,
                                                    lblDataDef, lblStare, lblStatus,
                                                    lblDescriere}
                value.ForeColor = scheme.Palette.TextColor
                value.BackColor = k_surface
            Next

            lblEmpty.ForeColor = scheme.Palette.TextDimColor
            lblEmpty.BackColor = k_surface
        Catch ex As Exception
            ' Boundary UI (cascada de temă): logăm și înghițim.
            GlobalErrorLog.Write("SumarView.ApplyTheme", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0084-02: opens the window that associates the angajament with one or more partners.
    ''' The partners are written on its DDF; nothing on this view changes, so there is nothing to
    ''' reload afterwards. Slice 0084-03: a real modal popup over the shell, not a page of it.
    ''' Slice 0084-04: started from the ribbon button «Asociaza parteneri» (visible while this view is on screen),
    ''' not from a button of the view.
    ''' </summary>
    Friend Sub OpenPartnersWindow()
        Try
            Dim cod As String = _requestedCod
            If String.IsNullOrWhiteSpace(cod) OrElse _partnersReauth Is Nothing OrElse Not _canAssociatePartners Then Return
            Using f As New SumarPartnersForm(_apiClient, cod, _partnersReauth)
                f.ShowDialog(FindForm())
            End Using
        Catch ex As Exception
            ' Boundary UI (ribbon button): logged and said.
            GlobalErrorLog.Write("SumarView.OpenPartnersWindow", ex)
            KBotMessage.Show(FindForm(), "Fereastra de asociere a partenerilor nu s-a putut deschide. Detalii în jurnalul de erori.",
                             "Asociază parteneri", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lblCod_Click(sender As Object, e As EventArgs) Handles lblCod.Click
        'copy to clipboard
        If Not String.IsNullOrWhiteSpace(lblCod.Text) Then
            Try
                Clipboard.SetText(lblCod.Text)
            Catch ex As Exception
                GlobalErrorLog.Write("SumarView.lblCod_Click", ex)
                KBotMessage.Show(Me, "Nu s-a putut copia codul în clipboard.", "Eroare",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
End Class
