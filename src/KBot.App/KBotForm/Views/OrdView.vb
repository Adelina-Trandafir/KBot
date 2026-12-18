Option Strict On
Imports System.Globalization
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Vederea ORD (felia 0033) — Ordonanțările unui angajament. Ultima dintre cele trei vederi
''' reale rămase. Read-only în felia asta.
'''
''' Formă: aceeași cu a sub-vederilor DDF — un arbore de ordonanțări pe DOUĂ niveluri la
''' stânga (lună -&gt; ordonanțare, ca la <c>RezervariView</c>) și, la dreapta, o sub-navigare
''' ORIZONTALĂ cu două pagini leneșe: «Vizualizare» (liniile FX_ORD_TBL, grilă) și «Document»
''' (PDF-ul real). Părintele deține datele; paginile sunt proaste și redau ce li se dă.
'''
''' Datele vin dintr-un SINGUR apel GET /api/forexe/ord pentru tot CodAngajament-ul, prin
''' plasa de re-autentificare a shell-ului (401 -&gt; re-login -&gt; reia o dată). Un click în
''' arbore FILTREAZĂ datele deja încărcate — nicio cerere de rețea.
'''
''' AMÂNAT DELIBERAT (felii ulterioare, NU scăpări): generarea PDF-ului, paginile Atașamente
''' (FX_ORD_ATT), Documente (FX_ORD_DOC) și Fișiere, gruparea pe beneficiar (FX_ORD_PART) în
''' grilă, și bifele de selecție multiplă din formularul Access (ORD-plăți în lot).
'''
''' ABATERE DELIBERATĂ de la Access: valoarea unei ordonanțări este SUM(Valoare) peste
''' liniile ei, calculat pe server printr-o subinterogare scalară. Access o adună peste un
''' join cu FX_ORD_PART, unde mai mulți beneficiari pot umfla totalul (familia de defect
''' `aggOrd` / `aggRev`).
''' </summary>
Public Class OrdView
    Implements IAngajamentView, IThemedControl, IReleasesDocument, IPutAway

    ' Cheile paginilor sub-navigării — o singură definiție, folosită la creare și la comutare.
    ' Designerul le scrie ca LITERALE în navSub.Items, deci cele două trebuie să rămână în
    ' acord; dacă se desincronizează, atribuirea din BuildNav aruncă ArgumentException pe
    ' cheie necunoscută — zgomotos, nu tăcut.
    Private Const PAGE_VIZUALIZARE As String = "vizualizare"
    Private Const PAGE_DOCUMENT As String = "document"

    ' CHEILE ICONIȚELOR din «image_list» (legat de arbore prin tree.NodeImages). O cheie lipsă
    ' întoarce Nothing, deci nodul rămâne fără iconiță — ORD nu are clasă de iconițe GDI, iar
    ' remediul e să pui poza în designer, nu să desenezi una în cod.
    Private Const ICO_LUNA As String = "month"
    Private Const ICO_SUS As String = "up"       ' total pozitiv ▲
    Private Const ICO_JOS As String = "down"     ' total negativ ▼
    Private Const ICO_NEUTRU As String = "neutral"   ' nici una, nici alta

    ' Format românesc: separator de mii «.» și zecimală «,» (1.091.940,00).
    Private Shared ReadOnly _roCulture As New CultureInfo("ro-RO")

    Private ReadOnly _apiClient As IApiClient
    ' Plasa 401 a shell-ului (MainForm.WithReauth), specializată pe OrdInfo.
    Private ReadOnly _withReauth As Func(Of Func(Of Task(Of OrdInfo)), Task(Of OrdInfo))
    ' Sesiunea (globalii unității pentru banda de antet a paginii «Vizualizare»). Poate fi
    ' Nothing în teste — atunci antetul își sare rândurile de unitate. Același tipar ca DdfView.
    Private ReadOnly _session As SessionContext

    ' Sub-paginile create până acum (leneș, la prima activare) și cea vizibilă acum.
    Private ReadOnly _pages As New Dictionary(Of String, IOrdPage)(StringComparer.Ordinal)
    Private _activePage As IOrdPage
    ' Contextul împins paginilor: reconstruit la fiecare schimbare de nod.
    Private _currentCtx As OrdPageContext

    ' Actiunea de SCRIERE (felia 0049), data de shell: vederea ramane read-only, comenzile care
    ' scriu (adauga / modifica / sterge / lot) traiesc in MainForm, unde e plasa de re-login.
    ' Nothing in teste si in orice gazda care nu le da.
    Private ReadOnly _executaComanda As Action(Of OrdComanda)

    ' Ordonantarea de re-selectat dupa o reincarcare (dupa o salvare, de pilda); 0 = niciuna.
    Private _idordpDeSelectat As Integer

    ' Frunzele arborelui dupa IDORDP, umplute la construirea lui. Arborele nu are cautare
    ' dupa cheie, iar re-selectarea de dupa o salvare are nevoie de nodul insusi.
    Private ReadOnly _noduriOrd As New Dictionary(Of Integer, AdvancedTreeControl.TreeItem)()

    ' Cheile meniului contextual.
    Private Const MENIU_ADAUGA As String = "adauga"
    Private Const MENIU_MODIFICA As String = "modifica"
    Private Const MENIU_STERGE As String = "sterge"
    Private Const MENIU_LOT As String = "lot"
    ' Slice 0097: delete every ordonantare of a month / of the whole angajament.
    Private Const MENIU_STERGE_LUNA As String = "sterge-luna"
    Private Const MENIU_STERGE_TOATE As String = "sterge-toate"

    ' Codul angajamentului CERUT ultima dată — stale-guard (identic cu DDF/Plăți/Rezervări).
    Private _requestedCod As String
    ''' <summary>Slice 0114-27: the distinct SSs of the selected angajament's indicators (the tree node's <c>Surse</c>); the
    ''' ordonantare's program comes from them, not from the session.</summary>
    Private _surse As String = String.Empty

    ' Ultimele date încărcate — păstrate ca ApplyTheme să reconstruiască arborele fără o nouă
    ' cerere de rețea, și ca un click în arbore să filtreze local.
    Private _ordonantari As List(Of OrdHeaderRow)
    Private _linii As List(Of OrdLinieRow)

    ' Nodul selectat acum: liniile lui, dacă e rădăcină de lună, și — pe frunză — ordonanțarea.
    Private _nodeLinii As List(Of OrdLinieRow)
    Private _nodeIsRoot As Boolean
    Private _selectedOrd As OrdHeaderRow
    ' Slice 0099: the ordonantari under the selected month / «Toate ordonantarile» root (what the
    ' print list shows); Nothing on a leaf.
    Private _nodeOrdonantari As List(Of OrdHeaderRow)
    ' Calea REZOLVATĂ a documentului nodului curent (felia 0041): fișierul semnat adus în cache
    ' de pe server. Gol până când rezolvarea se întoarce.
    Private _pdfPathRezolvat As String
    ' Ordonanțarea pentru care s-a rezolvat calea de mai sus — stale-guard, ca la DDF.
    Private _pdfRezolvatPentruIdordp As Integer
    ' The document just GENERATED (unsigned, in TempPdf), which replaces the computed path
    ' until the next click in the tree. Same role as DdfView._pdfPathOverride.
    Private _pdfPathOverride As String
    ' A generation is running? Blocks re-entry from the button.
    Private _generating As Boolean
    ' Slice 0078: the signing session of the document on screen (Nothing when there is none).
    Private _signing As PdfSigningSession

    ' Starea splitter-ului dinainte de strângerea arborelui, ca desfacerea să-l pună înapoi
    ' exact unde era (vezi Tree_CollapsedChanged). 0 = arborele n-a fost încă strâns.
    Private _splitterDistanceDesfasurat As Integer
    Private _panel1MinSizeDesfasurat As Integer

    Public Sub New(apiClient As IApiClient,
                   withReauth As Func(Of Func(Of Task(Of OrdInfo)), Task(Of OrdInfo)),
                   Optional session As SessionContext = Nothing,
                   Optional executaComanda As Action(Of OrdComanda) = Nothing)
        ArgumentNullException.ThrowIfNull(apiClient)
        ArgumentNullException.ThrowIfNull(withReauth)
        InitializeComponent()
        ' Slice 0078-08: no new row while a document is still opening in Adobe (AdobeOpenGate).
        AdobeOpenGate.LockWhileOpening(tree)
        _apiClient = apiClient
        _withReauth = withReauth
        _session = session
        _executaComanda = executaComanda
        ' Slice 0099: the print list counts prints through the same client (Nothing = a test double).
        printList.Initialize(TryCast(apiClient, IPrintCountApi))
        ' Slice 0078: the session's FileSystemWatcher must not outlive the view.
        AddHandler Disposed, Sub(s, e) EndSigning()
        BuildNav()
        ShowEmpty("Selectați un angajament din arbore.")
    End Sub

    ' ── Punctele de intrare ale EDITORULUI (felia 0049) ─────────────────────────

    ''' <summary>
    ''' Reincarca ordonantarile angajamentului curent si, daca i se cere, selecteaza o anume.
    ''' Gazda o cheama dupa fiecare salvare sau stergere: ce a ramas pe ecran nu mai e adevarat.
    ''' </summary>
    Public Sub Reincarca(Optional idordpDeSelectat As Integer = 0)
        Try
            If String.IsNullOrWhiteSpace(_requestedCod) Then Return
            _idordpDeSelectat = idordpDeSelectat
            ShowEmpty("Se încarcă ordonanțările…")
            LoadAsync(_requestedCod)
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.Reincarca", ex)
        End Try
    End Sub

    ''' <summary>
    ''' DIR1-05: the tree is out of sight and the view shows only the pages of the ordonantare it was asked for (the director's
    ''' list of documents to sign, as <c>DdfView.ArboreAscuns</c>). Runtime only.
    ''' </summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property ArboreAscuns As Boolean
        Get
            Return split.Panel1Collapsed
        End Get
        Set(k_value As Boolean)
            split.Panel1Collapsed = k_value
        End Set
    End Property

    Friend Property SortTreeDatesDescending As Boolean

    ''' <summary>DIR1-05: loads the angajament and lands on one ordonantare, in a single load.</summary>
    Public Sub ArataOrdonantarea(k_info As AngajamentTreeInfo, k_idordp As Integer)
        Try
            _idordpDeSelectat = k_idordp
            SetContext(k_info)
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.ArataOrdonantarea", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Butonul din subsolul arborelui («+ Adauga Ordonantare») — punctul de intrare
    ''' «Adauga». Cere shell-ului comanda; toata reteaua traieste acolo.
    ''' </summary>
    Private Sub Tree_FooterRightIconClicked(e As MouseEventArgs) Handles tree.FooterRightIconClicked
        Try
            CereComanda(OrdActiune.Adauga)
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.Tree_FooterRightIconClicked", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The tree's context menu. What it offers depends on the node:
    ''' <list type="bullet">
    ''' <item>a SIGNED ordonantare (at least one signature, slice 0097): no menu at all -- it is
    ''' neither edited nor deleted, and «Adauga» / «Generare in lot» go with the rest;</item>
    ''' <item>an unsigned leaf: add, edit, delete, batch;</item>
    ''' <item>a month or the «Toate ordonantarile» root: add, batch, and the delete of every
    ''' ordonantare under it -- offered only when NONE of them is signed.</item>
    ''' </list>
    ''' </summary>
    Private Sub AratatMeniulContextual(nod As AdvancedTreeControl.TreeItem)
        If String.IsNullOrWhiteSpace(_requestedCod) Then Return

        Dim payload As OrdNodePayload = TryCast(If(nod Is Nothing, Nothing, nod.Tag), OrdNodePayload)
        Dim ordonantare As OrdHeaderRow = If(payload Is Nothing, Nothing, payload.Ordonantare)
        If ordonantare IsNot Nothing AndAlso EsteSemnata(ordonantare) Then Return

        Dim intrari As New List(Of CustomPopupItem)()
        intrari.Add(New CustomPopupItem(MENIU_ADAUGA, "&Adaugă ordonanțare…"))
        If ordonantare IsNot Nothing Then
            intrari.Add(New CustomPopupItem(MENIU_MODIFICA, "&Modifică ordonanțarea"))
            intrari.Add(New CustomPopupItem(MENIU_STERGE, "Șter&ge ordonanțarea"))
        End If
        intrari.Add(New CustomPopupItem(MENIU_LOT, "Generare în &lot…"))

        ' A month or the root: the delete of everything under it, only when nothing is signed.
        Dim grup As List(Of OrdHeaderRow) = If(payload Is Nothing, Nothing, payload.Ordonantari)
        If ordonantare Is Nothing AndAlso grup IsNot Nothing AndAlso grup.Count > 0 AndAlso
           Not grup.Any(Function(o) EsteSemnata(o)) Then
            If payload.IsAll Then
                intrari.Add(New CustomPopupItem(MENIU_STERGE_TOATE, "Șterge &TOATE ordonanțările"))
            Else
                intrari.Add(New CustomPopupItem(MENIU_STERGE_LUNA, "Șterge &TOATE ordonanțările lunii"))
            End If
        End If

        Dim eticheta As String = If(payload Is Nothing, String.Empty, payload.Eticheta)
        Dim meniu As New CustomPopup(intrari)
        AddHandler meniu.ItemClicked,
            Sub(s As Object, ev As CustomPopupItemEventArgs) AplicaComandaDeMeniu(ev.Item.Key, ordonantare, grup, eticheta)
        meniu.ShowAtCursor(tree)
    End Sub

    ''' <summary>
    ''' At least one signature on the ordonantare (slice 0097): the roles written by the signing
    ''' upload, or a signed PDF stored on the server.
    ''' </summary>
    Friend Shared Function EsteSemnata(o As OrdHeaderRow) As Boolean
        If o Is Nothing Then Return False
        Return Not String.IsNullOrWhiteSpace(o.Semnatura) OrElse o.ArePdfSemnat
    End Function

    Private Sub AplicaComandaDeMeniu(cheie As String, ordonantare As OrdHeaderRow,
                                     grup As List(Of OrdHeaderRow), eticheta As String)
        Try
            Select Case cheie
                Case MENIU_ADAUGA : CereComanda(OrdActiune.Adauga)
                Case MENIU_MODIFICA : CereComanda(OrdActiune.Modifica, ordonantare)
                Case MENIU_STERGE : CereComanda(OrdActiune.Sterge, ordonantare)
                Case MENIU_LOT : CereComanda(OrdActiune.Lot)
                Case MENIU_STERGE_LUNA, MENIU_STERGE_TOATE
                    CereComandaGrup(OrdComanda.StergereGrup(_requestedCod, grup, eticheta))
                Case Else
                    ' Fara no-op-uri tacute: o cheie necunoscuta e un defect de programare.
                    Throw New ArgumentException($"Comandă de meniu necunoscută: {cheie}", NameOf(cheie))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.AplicaComandaDeMeniu", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Trimite comanda spre shell. Fara actiune legata (teste, sau o gazda care nu o da), se
    ''' spune operatorului — nu se inghite tacut.
    ''' </summary>
    Private Sub CereComanda(actiune As OrdActiune, Optional ordonantare As OrdHeaderRow = Nothing)
        If _executaComanda Is Nothing Then
            KBotMessage.Show(Me, "Editorul de ordonanțări nu este disponibil în acest context.",
                            "K-BOT", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        _executaComanda(New OrdComanda(actiune, _requestedCod, ordonantare))
    End Sub

    ' Slice 0097: the group delete carries its list, so it is built by the caller.
    Private Sub CereComandaGrup(comanda As OrdComanda)
        If _executaComanda Is Nothing Then
            KBotMessage.Show(Me, "Editorul de ordonanțări nu este disponibil în acest context.",
                            "K-BOT", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        _executaComanda(comanda)
    End Sub

    Public ReadOnly Property ViewKey As String Implements IAngajamentView.ViewKey
        Get
            Return "ord"
        End Get
    End Property

    ' ── Găzduirea sub-paginilor ──────────────────────────────────────────────
    ' Intrările sub-navigării sunt AUTORITE ÎN DESIGNER (navSub.Items). Aici rămâne doar
    ' selecția inițială: atribuirea e cea care ridică SelectionChanged și, prin ea,
    ' ActivatePage arată prima pagină. NU se activează a doua oară de mână — ar rula DUPĂ
    ' eveniment și ar ascunde exact pagina tocmai arătată.
    Private Sub BuildNav()
        Try
            navSub.SelectedKey = PAGE_VIZUALIZARE
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.BuildNav", ex)
            Throw
        End Try
    End Sub

    Private Sub NavSub_SelectionChanged(key As String) Handles navSub.SelectionChanged
        Try
            ActivatePage(key)
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.NavSub_SelectionChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Arată pagina cerută, creând-o la prima activare — același tipar leneș ca
    ''' <c>DdfView.ActivatePage</c> / <c>MainForm.ActivateView</c>. O singură pagină vizibilă
    ''' odată; contextul curent se împinge abia acum, deci o pagină creată târziu nu pierde
    ''' selecția făcută înainte de ea.
    ''' </summary>
    Private Sub ActivatePage(key As String)
        Try
            ' Slice 0101: on a month / «Toate ordonanțările» node the «Documente» tab is the print list,
            ' not the document page. The page that was on screen is put away; nothing is created.
            If IsListTab(key) Then
                If _activePage IsNot Nothing Then DirectCast(_activePage, Control).Visible = False
                _activePage = Nothing
                ShowListSurface()
                Return
            End If
            ShowPageSurface()

            Dim page As IOrdPage = Nothing
            If Not _pages.TryGetValue(key, page) Then
                page = CreatePage(key)
                Dim ctrl As Control = DirectCast(page, Control)
                ctrl.Dock = DockStyle.Fill
                ctrl.Visible = False
                pnlPages.Controls.Add(ctrl)
                ThemeManager.Apply(ctrl)
                _pages(key) = page
            End If

            Dim previous As IOrdPage = _activePage
            _activePage = page
            DirectCast(page, Control).Visible = True
            If previous IsNot Nothing AndAlso Not ReferenceEquals(previous, page) Then
                DirectCast(previous, Control).Visible = False
            End If
            ' Doar pagina ACTIVĂ primește contextul; celelalte îl primesc la activare.
            page.SetContext(_currentCtx)
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.ActivatePage", ex)
            Throw
        End Try
    End Sub

    Private Function CreatePage(key As String) As IOrdPage
        Try
            Dim page As IOrdPage
            Select Case key
                Case PAGE_VIZUALIZARE : page = New OrdVizualizarePage()
                Case PAGE_DOCUMENT : page = New OrdDocumentPage()
                Case Else
                    Throw New ArgumentException($"Pagină ORD necunoscută: '{key}'.", NameOf(key))
            End Select
            ' DIR1-05: a director does not generate documents.
            If DirectorMode.IsActive(_session) Then TryCast(page, OrdDocumentPage)?.HideGenerate(DirectorMode.NoDocumentMessage)
            ' Uniform subscription, as in DdfView: a page with nothing to raise never raises.
            AddHandler page.GenerateRequested, AddressOf OnGenerateRequested
            Return page
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.CreatePage", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Contextul nodului selectat acum. <c>Nothing</c> cât timp nu s-a încărcat niciun
    ''' angajament. Calea PDF există DOAR pentru o frunză: o lună nu are un singur document.
    ''' </summary>
    Private Function BuildCurrentContext() As OrdPageContext
        Try
            If String.IsNullOrWhiteSpace(_requestedCod) OrElse _ordonantari Is Nothing Then Return Nothing

            ' FELIA 0041 — calea rezolvată de EnsureSignedPdfAsync (cache-ul semnat validat prin
            ' sumă) are întâietate; cât timp rezolvarea nu s-a întors, se folosește calea
            ' AȘTEPTATĂ, ca un fișier deja prezent să se vadă imediat.
            Dim pdfPath As String = Nothing
            If Not _nodeIsRoot AndAlso _selectedOrd IsNot Nothing Then
                If Not String.IsNullOrEmpty(_pdfPathOverride) Then
                    ' The document generated just now (unsigned, TempPdf) wins until the
                    ' next click in the tree -- same precedence as in DdfView.
                    pdfPath = _pdfPathOverride
                ElseIf Not String.IsNullOrEmpty(_pdfPathRezolvat) AndAlso
                   _pdfRezolvatPentruIdordp = _selectedOrd.Idordp Then
                    pdfPath = _pdfPathRezolvat
                ElseIf Not _selectedOrd.ArePdfSemnat Then
                    ' Slice 0078: a SIGNED ordonantare shows nothing until EnsureSignedPdfAsync
                    ' has checked the local copy against the server (the server is the truth).
                    ' No PDF on the server: NEVER a local file (operator, 23.09.2026) -- only what
                    ' «Generează» wrote in the work area this session; else the generate button.
                    Dim nume As String = IO.Path.GetFileName(
                        OrdPdfLocator.ExpectedPath(KBotPaths.Current.OrdPdfRoot, _selectedOrd, _requestedCod))
                    If Not String.IsNullOrEmpty(nume) Then pdfPath = TempPdfStore.PathFor(nume)
                End If
            End If
            ' Existența fișierului se decide printr-o probă pe discul clientului. Serverul spune
            ' acum dacă EXISTĂ un PDF semnat (`PdfSha256`), dar calea locală rămâne a clientului.
            Dim exists As Boolean = Not String.IsNullOrEmpty(pdfPath) AndAlso IO.File.Exists(pdfPath)

            ' Antetul întreg + globalii unității: banda de antet a paginii «Vizualizare» îi
            ' folosește. Sesiunea poate lipsi (teste) -> rândurile ei se sar, banda nu se rupe.
            Dim ctx As New OrdPageContext(_nodeLinii, _nodeIsRoot,
                                          If(_selectedOrd Is Nothing, 0, _selectedOrd.NrOrd),
                                          If(_selectedOrd Is Nothing, Nothing, _selectedOrd.DataOrd),
                                          _requestedCod, pdfPath, exists,
                                          _selectedOrd,
                                          If(_session Is Nothing, String.Empty, _session.NumeUnitate),
                                          If(_session Is Nothing, String.Empty, _session.CF))
            ctx.Signing = EnsureSigning(pdfPath, exists)
            ' Slice 0099: a print of this document is counted against the ordonantare.
            If Not _nodeIsRoot AndAlso _selectedOrd IsNot Nothing Then
                ctx.PrintTarget = PdfPrintTarget.Create(PrintedDocumentKind.Ord, _selectedOrd.Idordp, _apiClient)
            End If
            Return ctx
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.BuildCurrentContext", ex)
            Throw
        End Try
    End Function

    ' Reconstruiește contextul și îl împinge paginii active. Singura cale de randare a
    ' paginilor — nicio pagină n-are metodă de reîmprospătare.
    Private Sub PushToActivePage()
        _currentCtx = BuildCurrentContext()
        ' Slice 0101: the nav bar stays on every node. On a month / «Toate ordonantarile» root the
        ' document tab is called «Documente» and shows the print list (slice 0099); «Vizualizare»
        ' shows the lines of the node, as on a leaf.
        navSub.SetItemText(PAGE_DOCUMENT, If(IsListNode(), "Documente", "Document"))
        Dim listMode As Boolean = IsListTab(navSub.SelectedKey)
        ' Back to the pages BEFORE they get the context (a hidden page does not mount a document);
        ' away from them only AFTER, so a document shown a moment ago is cleared while its page is
        ' still on screen.
        If Not listMode Then
            ShowPageSurface()
            ' Coming back from the list tab no page was on screen: the selected tab's page is shown now.
            If _activePage Is Nothing AndAlso Not String.IsNullOrEmpty(navSub.SelectedKey) Then
                ActivatePage(navSub.SelectedKey)
                Return
            End If
        End If
        _activePage?.SetContext(_currentCtx)
        If listMode Then ShowListSurface()
    End Sub

    ' Slice 0101: the node on screen is a month or the «Toate ordonantarile» root (it has a print list).
    Private Function IsListNode() As Boolean
        Return _currentCtx IsNot Nothing AndAlso _nodeIsRoot AndAlso _nodeOrdonantari IsNot Nothing
    End Function

    ' Slice 0101: does this tab show the print list on the node on screen?
    Private Function IsListTab(key As String) As Boolean
        Return String.Equals(key, PAGE_DOCUMENT, StringComparison.Ordinal) AndAlso IsListNode()
    End Function

    ' ── Contextul shell-ului ─────────────────────────────────────────────────
    ''' <summary>
    ''' Selecția din arbore s-a schimbat. Fără angajament (nod de capitol / deselectare) NU se
    ''' face niciun apel de rețea — doar se golește vederea.
    ''' </summary>
    ' Slice 0078-15: the shell put this view away -- every page lets its document go.
    Public Sub ReleaseDocument() Implements IReleasesDocument.ReleaseDocument
        Try
            For Each k_page As IOrdPage In _pages.Values
                TryCast(k_page, IReleasesDocument)?.ReleaseDocument()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.ReleaseDocument", ex)
        End Try
    End Sub

    ' Slice 0113-01: the shell is about to be put away: the navigation bar moves to the tab without a PDF and the document is let
    ' go, so Adobe is closed while nobody looks at it. The bar stays shown (the print list shows no Adobe, so that tab stays).
    Public Sub PutAway() Implements IPutAway.PutAway
        Try
            If String.Equals(navSub.SelectedKey, PAGE_DOCUMENT, StringComparison.Ordinal) AndAlso Not IsListTab(PAGE_DOCUMENT) Then
                navSub.SelectedKey = PAGE_VIZUALIZARE
            End If
            ReleaseDocument()
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.PutAway", ex)
            Throw
        End Try
    End Sub

    Public Sub SetContext(info As AngajamentTreeInfo) Implements IAngajamentView.SetContext
        Try
            Dim cod As String = info?.CodAngajament
            If String.IsNullOrWhiteSpace(cod) Then
                ClearAll()
                ShowEmpty("Selectați un angajament din arbore.")
                Return
            End If

            ' Slice KM01-02: the view keeps its layout while the server answers; only the data of
            ' the previous angajament goes away (ClearAll also lets its document go).
            ClearAll()
            _requestedCod = cod
            _surse = If(info.Surse, String.Empty)
            ShowContent()
            ' Fire-and-forget deliberat (handler sincron al shell-ului): metoda își tratează
            ' singură TOATE erorile — vezi comentariul din DdfView/PlatiView.
            LoadAsync(cod)
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.SetContext", ex)
            Throw
        End Try
    End Sub

    ' Boundary UI: logăm și ARĂTĂM eroarea, nu o aruncăm mai departe (apelul e pornit fără
    ' await din SetContext, deci nu există cine să o prindă).
    Private Async Sub LoadAsync(cod As String)
        Try
            Dim data As OrdInfo = Await _withReauth(
                Function() _apiClient.GetOrdAsync(cod, CancellationToken.None)).ConfigureAwait(True)

            ' Răspuns depășit: între timp operatorul a selectat alt angajament. Îl aruncăm.
            If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return

            Dim ordonantari As List(Of OrdHeaderRow) =
                If(data Is Nothing, New List(Of OrdHeaderRow)(), data.Ordonantari)
            If ordonantari Is Nothing OrElse ordonantari.Count = 0 Then
                ClearAll()
                ShowEmpty("Angajamentul nu are ordonanțări.")
                Return
            End If

            _ordonantari = ordonantari
            _linii = If(data.Linii, New List(Of OrdLinieRow)())
            BuildTree(ordonantari)
            ' Dupa o salvare, gazda cere sa se revina pe ordonantarea scrisa (felia 0049).
            If _idordpDeSelectat > 0 Then
                Dim tinta As OrdHeaderRow = ordonantari.FirstOrDefault(Function(o) o.Idordp = _idordpDeSelectat)
                _idordpDeSelectat = 0
                If tinta IsNot Nothing Then
                    _nodeLinii = LiniiFor(tinta.Idordp)
                    _nodeIsRoot = False
                    _nodeOrdonantari = Nothing
                    _selectedOrd = tinta
                    _pdfPathOverride = Nothing
                    _pdfPathRezolvat = Nothing
                    _pdfRezolvatPentruIdordp = 0
                    Dim nod As AdvancedTreeControl.TreeItem = Nothing
                    If _noduriOrd.TryGetValue(tinta.Idordp, nod) Then tree.SelectAndReveal(nod)
                    ' DIR1-05: without the tree the ordonantare picked IS the document.
                    If ArboreAscuns Then navSub.SelectedKey = PAGE_DOCUMENT
                    PushToActivePage()
                    ShowContent()
                    ' Slice 0078: a signed ordonantare shows nothing until its copy is checked.
                    EnsureSignedPdfAsync(tinta)
                    Return
                End If
            End If
            ' „Nimic selectat" -> paginile văd TOATE liniile angajamentului, ca la DDF: e
            ' aceeași vedere ca a unei rădăcini de lună, doar peste toate ordonanțările.
            _nodeLinii = _linii
            _nodeIsRoot = True
            _nodeOrdonantari = ordonantari
            _selectedOrd = Nothing
            _pdfPathOverride = Nothing
            _pdfPathRezolvat = Nothing
            _pdfRezolvatPentruIdordp = 0
            PushToActivePage()
            ShowContent()
        Catch ex As ApiException
            If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return
            GlobalErrorLog.Write("OrdView.LoadAsync", ex)
            ClearAll()
            ShowEmpty(ex.Message)   ' mesaj românesc din câmpul «error» al serverului
        Catch ex As Exception
            If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return
            GlobalErrorLog.Write("OrdView.LoadAsync", ex)
            ClearAll()
            ShowEmpty("Ordonanțările nu au putut fi încărcate. Detalii în jurnalul de erori.")
        End Try
    End Sub

    ' Liniile unei ordonanțări, filtrate local pe cheia MariaDB (IDORDP — capcana „...P").
    Private Function LiniiFor(idordp As Integer) As List(Of OrdLinieRow)
        Dim rezultat As New List(Of OrdLinieRow)()
        If _linii Is Nothing Then Return rezultat
        For Each l As OrdLinieRow In _linii
            If l.Idordp = idordp Then rezultat.Add(l)
        Next
        Return rezultat
    End Function

    ' ── Arborele ─────────────────────────────────────────────────────────────
    ' DOUĂ niveluri, ca la Rezervări: rădăcină de lună («LA_{yyyy}_{M}», valoarea = suma
    ' ordonanțărilor ei) -> frunză de ordonanțare («ORD_{IDORDP}», valoarea = TotalOrd).
    ' Fiecare nod poartă în Tag ce acoperă, ca un click să filtreze fără cerere de rețea.
    Private Sub BuildTree(ordonantari As List(Of OrdHeaderRow))
        Try
            tree.Clear()
            _noduriOrd.Clear()
            Dim palette As ThemePalette = TryGetPalette()

            Dim groupedByMonth = ordonantari.GroupBy(Function(p_ordonantare) MonthKeyOf(p_ordonantare.DataOrd))
            Dim months = If(SortTreeDatesDescending,
                            groupedByMonth.OrderByDescending(Function(p_grup) p_grup.Key),
                            groupedByMonth.OrderBy(Function(p_grup) p_grup.Key))

            ' Slice 0097: root «Toate ordonantarile», like «Tot istoricul» (0095). Clicking it
            ' shows every line, exactly what the view shows on load.
            Dim totalSum As Double = ordonantari.Sum(Function(o) o.TotalOrd)
            Dim icoTot As Image = tree.NodeImage(ICO_LUNA)
            Dim nodTot As AdvancedTreeControl.TreeItem =
                tree.AddItem(KEY_TOATE, $"Toate ordonanțările~~~{Money(totalSum)}",
                             pLeftIconClosed:=icoTot, pLeftIconOpen:=icoTot, pExpanded:=True)
            nodTot.Tag = New OrdNodePayload(If(_linii, New List(Of OrdLinieRow)()), isRoot:=True,
                                            ordonantari:=ordonantari, isAll:=True,
                                            eticheta:="toate ordonanțările angajamentului")
            nodTot.Bold = True
            If totalSum < 0 AndAlso palette IsNot Nothing Then nodTot.NodeForeColor = palette.ErrorColor

            For Each mg In months
                Dim monthOrds As List(Of OrdHeaderRow) = mg.ToList()
                Dim monthSum As Double = monthOrds.Sum(Function(o) o.TotalOrd)
                Dim monthLinii As New List(Of OrdLinieRow)()
                For Each o As OrdHeaderRow In monthOrds
                    monthLinii.AddRange(LiniiFor(o.Idordp))
                Next

                Dim icoLuna As Image = tree.NodeImage(ICO_LUNA)
                Dim root As AdvancedTreeControl.TreeItem =
                    tree.AddItem(MonthKeyText(mg.Key), $"{MonthYearLabel(mg.Key)}~~~{Money(monthSum)}",
                                 nodTot, pLeftIconClosed:=icoLuna, pLeftIconOpen:=icoLuna,
                                 pExpanded:=True)
                root.Tag = New OrdNodePayload(monthLinii, isRoot:=True, ordonantari:=monthOrds,
                                              eticheta:=MonthDeleteLabel(mg.Key))
                root.Bold = True
                ' Roșu doar când PROPRIUL total e negativ (ca la Rezervări/DDF).
                If monthSum < 0 AndAlso palette IsNot Nothing Then
                    root.NodeForeColor = palette.ErrorColor
                End If

                Dim leaves As IEnumerable(Of OrdHeaderRow) = monthOrds
                If SortTreeDatesDescending Then
                    leaves = leaves.OrderByDescending(Function(p_ordonantare) p_ordonantare.DataOrd).
                                    ThenBy(Function(p_ordonantare) p_ordonantare.NrOrd)
                End If
                For Each o As OrdHeaderRow In leaves
                    Dim leafIcon As Image = StareIconOf(o)
                    Dim leaf As AdvancedTreeControl.TreeItem =
                        tree.AddItem($"ORD_{o.Idordp}", $"{o.EtichetaOrd}~~~{Money(o.TotalOrd)}",
                                     root, pLeftIconClosed:=leafIcon, pLeftIconOpen:=leafIcon)
                    leaf.Tag = New OrdNodePayload(LiniiFor(o.Idordp), isRoot:=False, ordonantare:=o)
                    _noduriOrd(o.Idordp) = leaf
                    If o.TotalOrd < 0 AndAlso palette IsNot Nothing Then
                        leaf.NodeForeColor = palette.ErrorColor
                    End If
                Next
            Next

            tree.Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.BuildTree", ex)
            Throw
        End Try
    End Sub

    ' Click pe orice nod -> se reconstruiește contextul și se împinge paginii active. Fără
    ' apel de rețea.
    Private Sub Tree_NodeMouseUp(pNode As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeMouseUp
        Try
            If pNode Is Nothing Then Return
            Dim payload As OrdNodePayload = TryCast(pNode.Tag, OrdNodePayload)
            If payload Is Nothing Then Return

            ' Clic DREAPTA -> doar meniul de comenzi (felia 0049). Meniul isi ia nodul de sub
            ' cursor din `pNode`, nu din selectia vederii; contextul si PDF-ul NU se schimba
            ' (felia 0106: PDF-ul se reincarca doar la clic stanga).
            If e IsNot Nothing AndAlso e.Button = MouseButtons.Right Then
                AratatMeniulContextual(pNode)
                Return
            End If

            _nodeLinii = payload.Linii
            _nodeIsRoot = payload.IsRoot
            _selectedOrd = payload.Ordonantare
            _nodeOrdonantari = If(payload.IsRoot, payload.Ordonantari, Nothing)
            ' O selecție nouă anulează calea rezolvată pentru nodul anterior (felia 0041).
            _pdfPathOverride = Nothing
            _pdfPathRezolvat = Nothing
            _pdfRezolvatPentruIdordp = 0

            PushToActivePage()
            ' Felia 0041: pe o frunză, aducem documentul SEMNAT de pe server (sau confirmăm că
            ' cel din cache e la zi) și abia apoi re-împingem contextul. Fire-and-forget
            ' deliberat, ca LoadAsync: metoda își tratează singură toate erorile.
            EnsureSignedPdfAsync(_selectedOrd)
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.Tree_NodeMouseUp", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Aduce la zi cache-ul PDF-ului SEMNAT al ordonanțării selectate (felia 0041) și
    ''' re-împinge contextul. Sora lui <c>DdfView.EnsureSignedPdfAsync</c>, cu aceeași regulă:
    ''' fără <c>PdfSha256</c> nu se face niciun apel — documentul rămâne unul nesemnat, care se
    ''' produce local. Boundary UI async: loghează și înghite.
    ''' </summary>
    Private Async Sub EnsureSignedPdfAsync(ordonantare As OrdHeaderRow)
        Try
            If ordonantare Is Nothing Then Return
            Dim idordp As Integer = ordonantare.Idordp
            Dim cachePath As String =
                OrdPdfLocator.ExpectedPath(KBotPaths.Current.OrdPdfRoot, ordonantare, _requestedCod)

            ' Slice 0078: a signed copy kept on this machine (its upload failed earlier) goes first
            ' -- same rule as DdfView.EnsureSignedPdfAsync.
            Dim pending As PendingPdfUpload = PendingPdfUploads.TryGet(PdfDocKind.Ord, idordp, PendingPdfUploads.UnitOf(_apiClient))
            If pending IsNot Nothing AndAlso Not pending.Conflict Then
                If String.IsNullOrWhiteSpace(pending.CachePath) Then pending.CachePath = cachePath
                Try
                    Dim resp As PutPdfResponse = Await PendingPdfUploads.UploadAsync(_apiClient, pending).ConfigureAwait(True)
                    ordonantare.PdfSha256 = resp.sha256
                    If Not String.IsNullOrEmpty(resp.semnatura) Then ordonantare.Semnatura = resp.semnatura
                    SigningMessages.ShowPendingUploaded(FindForm())
                Catch ex As ApiException When ex.StatusCode.GetValueOrDefault() = 409
                    SigningMessages.ShowPendingConflict(FindForm())
                Catch ex As Exception
                    GlobalErrorLog.Write("OrdView.EnsureSignedPdfAsync.Pending", ex)
                    If _selectedOrd Is Nothing OrElse _selectedOrd.Idordp <> idordp Then Return
                    _pdfPathRezolvat = pending.PdfPath
                    _pdfRezolvatPentruIdordp = idordp
                    PushToActivePage()
                    Return
                End Try
            End If

            If Not ordonantare.ArePdfSemnat Then
                If _selectedOrd IsNot Nothing AndAlso _selectedOrd.Idordp = idordp Then PushToActivePage()
                Return
            End If
            If String.IsNullOrEmpty(cachePath) Then Return

            Dim rezultat As PdfCacheResult = Await PdfCache.EnsureAsync(
                cachePath, ordonantare.PdfSha256,
                Function(shaLocal) _apiClient.DownloadOrdPdfAsync(idordp, shaLocal, CancellationToken.None)).ConfigureAwait(True)

            ' Stale-guard: între timp operatorul a dat click pe alt nod.
            If _selectedOrd Is Nothing OrElse _selectedOrd.Idordp <> idordp Then Return

            Select Case rezultat.Status
                Case PdfCacheStatus.Gata
                    _pdfPathRezolvat = rezultat.Cale
                    _pdfRezolvatPentruIdordp = idordp
                    PushToActivePage()
                    ' Slice 0078 (item 4): the local file was not the original -- say so.
                    If rezultat.LocalReplaced Then SigningMessages.ShowLocalReplaced(FindForm())
                Case PdfCacheStatus.Eroare
                    ' EXISTĂ un document semnat pe care nu-l putem aduce — o spunem, nu cădem
                    ' tăcut pe „nu are PDF".
                    ShowEmpty(rezultat.Mesaj)
                Case Else
                    ' Nesemnat (cursă: rândul a dispărut) — rămâne calea așteptată.
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.EnsureSignedPdfAsync", ex)
        End Try
    End Sub

    ' "Genereaza documentul" on the "document lipsa" surface -- the same path as
    ' DdfView.OnGenerateRequested. Async UI boundary: log and swallow (no await to catch).
    '
    ' The 401 net (_withReauth) is typed on OrdInfo, so the two calls below go straight to
    ' the client, exactly like EnsureSignedPdfAsync does for the signed PDF.
    Private Async Sub OnGenerateRequested(sender As Object, e As EventArgs)
        Try
            If _generating OrElse DirectorMode.IsActive(_session) Then Return   ' DIR1-05: a director never generates
            Dim cod As String = _requestedCod
            Dim ordonantare As OrdHeaderRow = _selectedOrd
            If String.IsNullOrWhiteSpace(cod) OrElse ordonantare Is Nothing OrElse _nodeIsRoot Then Return
            ' Slice 0000-14: a signed document is never generated again (operator, 30.09.2026).
            If EsteSemnata(ordonantare) Then
                SigningMessages.ShowSignedNeverRegenerated(FindForm())
                Return
            End If

            _generating = True
            Try
                Dim idordp As Integer = ordonantare.Idordp

                ' 1. The whole graph (partners, lines, documents, attachment rows) -- what
                ' Access copied into tmpFX_ORD*. The read-only view call drops most of it.
                Dim draft As OrdDraft = Await _apiClient.GetOrdDraftAsync(idordp, CancellationToken.None).ConfigureAwait(True)
                If draft Is Nothing Then Return
                If Not EsteIncaTinta(cod, idordp) Then Return

                ' 2. The image bytes, one download per attachment (they no longer travel with
                ' the graph). 404 = no image, a normal state: the row stays empty, as in Access.
                Dim imagini As New Dictionary(Of Integer, String)()
                For Each att As OrdDraftAtt In draft.Atasamente
                    If att.Idordattp <= 0 Then Continue For
                    Dim img As PdfDownloadResult = Await _apiClient.GetOrdAtasamentAsync(
                        att.Idordattp, Nothing, CancellationToken.None).ConfigureAwait(True)
                    If img IsNot Nothing AndAlso img.Status = PdfDownloadStatus.Content AndAlso img.Bytes IsNot Nothing Then
                        imagini(att.Idordattp) = Convert.ToBase64String(img.Bytes)
                    End If
                Next
                If Not EsteIncaTinta(cod, idordp) Then Return

                ' 3. The XML (form1 + Attachments).
                ' Slice 0114-27 (operator, 23.10.2026): the program is the angajament's, from its indicators' SS, not the session's.
                Dim ctx As OrdXmlBuilder.Context = OrdXmlBuilder.Context.ForAngajament(_session, _surse)
                Dim xml As String = OrdXmlBuilder.BuildComplete(ctx, draft, imagini)

                ' 4. Unsigned -> derived artifact: the work area (TempPdf, wiped at start),
                ' not the signed cache and not the server. File name from the convention,
                ' folder flattened. The .xml sibling sits next to it.
                Dim numeFisier As String = IO.Path.GetFileName(
                    OrdPdfLocator.ExpectedPath(KBotPaths.Current.OrdPdfRoot, ordonantare, cod))
                If String.IsNullOrEmpty(numeFisier) Then Return
                TempPdfStore.EnsureRoot()
                Dim pdfPath As String = TempPdfStore.PathFor(numeFisier)
                Dim xmlPath As String = IO.Path.ChangeExtension(pdfPath, ".xml")
                IO.File.WriteAllText(xmlPath, xml, New Text.UTF8Encoding(False))

                ' 5. The generation itself, off the UI thread. XfaWriter logs + rethrows at
                ' its boundary; no second catch layer here -- it lands in the one below.
                Dim k_xfa As Global.KBot.Xfa.XfaResult = Await Task.Run(
                    Function() Global.KBot.Xfa.XfaWriter.Genereaza(xmlPath, pdfPath, "ORD", deschidePdf:=False)).ConfigureAwait(True)
                If Not k_xfa.Reusit Then Return   ' not signed in: the operator was told

                ' 6. Nothing written back, nothing uploaded (unsigned). Existence is decided
                ' by probing the disk: the context is rebuilt (PdfExists just went False ->
                ' True on the same path) and pushed to the active page, whose (path, exists)
                ' guard forces the re-embed.
                If Not EsteIncaTinta(cod, idordp) Then Return
                _pdfPathOverride = pdfPath
                PushToActivePage()
            Finally
                _generating = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.OnGenerateRequested", ex)
            ' The operator must see that the generation FAILED, not just that nothing happened.
            KBotMessage.Show(FindForm(),
                "Documentul nu a putut fi generat." & vbCrLf & vbCrLf & ex.Message,
                "Ordonanțare", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' Stale-guard for the awaits above: the operator may have clicked another angajament
    ' or another ordonantare while a call was in flight.
    Private Function EsteIncaTinta(cod As String, idordp As Integer) As Boolean
        Return String.Equals(_requestedCod, cod, StringComparison.Ordinal) AndAlso
               _selectedOrd IsNot Nothing AndAlso _selectedOrd.Idordp = idordp
    End Function

    ''' <summary>
    ''' Strângerea arborelui (felia 0028, aceeași înțelegere ca în MainForm): arborele e
    ''' <c>Dock = Fill</c> în <c>split.Panel1</c>, deci lățimea NU e a lui — el schimbă starea
    ''' și ne anunță, GAZDA mută splitter-ul. <c>Panel1MinSize</c> păzește TRAGEREA
    ''' splitter-ului; strângerea e o comandă, nu o tragere, deci coborâm paza cât ține starea.
    ''' </summary>
    Private Sub Tree_CollapsedChanged(collapsed As Boolean) Handles tree.CollapsedChanged
        Try
            Dim padStanga As Integer = split.Panel1.Padding.Left
            If collapsed Then
                _splitterDistanceDesfasurat = split.SplitterDistance
                _panel1MinSizeDesfasurat = split.Panel1MinSize
                Dim tinta As Integer = tree.MinimumCollapsedWidth + padStanga
                split.Panel1MinSize = Math.Min(_panel1MinSizeDesfasurat, tinta)
                split.SplitterDistance = ClampSplitter(tinta)
                split.IsSplitterFixed = True
            Else
                split.IsSplitterFixed = False
                If _panel1MinSizeDesfasurat > 0 Then split.Panel1MinSize = _panel1MinSizeDesfasurat
                Dim tinta As Integer = If(_splitterDistanceDesfasurat > 0,
                                          _splitterDistanceDesfasurat,
                                          tree.ExpandedWidth + padStanga)
                split.SplitterDistance = ClampSplitter(tinta)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.Tree_CollapsedChanged", ex)
        End Try
    End Sub

    ' Distanța splitter-ului adusă în intervalul acceptat de SplitContainer — o vedere îngustă
    ' n-are voie să transforme apăsarea butonului de strângere într-o excepție.
    Private Function ClampSplitter(dorit As Integer) As Integer
        Dim maxim As Integer = split.Width - split.Panel2MinSize - split.SplitterWidth
        If maxim < split.Panel1MinSize Then Return split.Panel1MinSize
        Return Math.Max(split.Panel1MinSize, Math.Min(dorit, maxim))
    End Function

    ' ── Stare goală / conținut ───────────────────────────────────────────────
    Private Sub ClearAll()
        _requestedCod = Nothing
        _surse = String.Empty
        _ordonantari = Nothing
        _linii = Nothing
        _nodeLinii = Nothing
        _nodeIsRoot = False
        _nodeOrdonantari = Nothing
        _selectedOrd = Nothing
        _pdfPathOverride = Nothing
        _pdfPathRezolvat = Nothing
        _pdfRezolvatPentruIdordp = 0
        tree.Clear()
        ' Contextul devine Nothing -> pagina activă își arată starea goală.
        PushToActivePage()
    End Sub

    ' ── Semnare (slice 0078) ──────────────────────────────────────────────────
    ''' <summary>
    ''' The signing session for the document about to be shown: kept when it is the same
    ''' ordonantare and file, replaced otherwise, Nothing on a month root or a missing file.
    ''' </summary>
    Private Function EnsureSigning(pdfPath As String, exists As Boolean) As PdfSigningSession
        Dim o As OrdHeaderRow = _selectedOrd
        If Not exists OrElse _nodeIsRoot OrElse o Is Nothing Then
            EndSigning()
            Return Nothing
        End If
        ' A kept copy on screen started from ITS precedent, not from the server's current sha.
        Dim serverSha As String = o.PdfSha256
        Dim pending As PendingPdfUpload = PendingPdfUploads.TryGet(PdfDocKind.Ord, o.Idordp, PendingPdfUploads.UnitOf(_apiClient))
        If pending IsNot Nothing AndAlso String.Equals(pending.PdfPath, pdfPath, StringComparison.OrdinalIgnoreCase) Then
            serverSha = If(pending.ShaPrecedent = ApiClient.ShaFaraRand, String.Empty, pending.ShaPrecedent)
        End If
        ' Slice 0078-04: kept only while the server version is the one it started from.
        If _signing IsNot Nothing AndAlso _signing.Matches(PdfDocKind.Ord, o.Idordp, pdfPath, serverSha) Then Return _signing

        EndSigning()
        Dim cachePath As String = OrdPdfLocator.ExpectedPath(KBotPaths.Current.OrdPdfRoot, o, _requestedCod)
        _signing = New PdfSigningSession(PdfDocKind.Ord, o.Idordp, pdfPath, cachePath, serverSha, _apiClient)
        If DirectorMode.IsActive(_session) Then _signing.AllowedNewRoles = DirectorMode.SigningRoles
        _signing.ReopenFromTree = Not ArboreAscuns   ' slice ADB0-05; no tree in the director's list (DIR1-05)
        AddHandler _signing.Completed, AddressOf OnSigningCompleted
        _signing.Begin()
        Return _signing
    End Function

    Private Sub EndSigning()
        Try
            If _signing Is Nothing Then Return
            RemoveHandler _signing.Completed, AddressOf OnSigningCompleted
            _signing.Dispose()
            _signing = Nothing
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.EndSigning", ex)
        End Try
    End Sub

    ' UI thread (the session posts back to it). UI boundary: log and swallow.
    Private Sub OnSigningCompleted(session As PdfSigningSession, outcome As PdfSigningOutcome)
        Try
            If outcome Is Nothing Then Return
            Dim o As OrdHeaderRow = _ordonantari?.FirstOrDefault(Function(x) x.Idordp = session.Id)
            Select Case outcome.Status
                Case PdfSigningStatus.Uploaded
                    If o IsNot Nothing Then
                        o.PdfSha256 = outcome.NewSha
                        o.Semnatura = outcome.Semnatura
                    End If
                    SigningMessages.ShowOutcome(FindForm(), outcome, k_reopenFromTree:=Not ArboreAscuns)
                Case PdfSigningStatus.Conflict
                    SigningMessages.ShowOutcome(FindForm(), outcome)
                    ' Reload: the list brings the server's current sha, the reselect path downloads it.
                    If o IsNot Nothing Then Reincarca(o.Idordp)
                Case PdfSigningStatus.Refused
                    SigningMessages.ShowOutcome(FindForm(), outcome)
                    RestoreAfterRefusalAsync(session, If(o Is Nothing, 0, o.Idordp))
                Case Else
                    SigningMessages.ShowOutcome(FindForm(), outcome, k_reopenFromTree:=Not ArboreAscuns)
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.OnSigningCompleted", ex)
        End Try
    End Sub

    ' Slice DIR1-03: after a refused signature the document goes back to the server's, by itself (see DdfView). UI boundary.
    Private Async Sub RestoreAfterRefusalAsync(k_session As PdfSigningSession, k_idordp As Integer)
        Try
            EndSigning()
            ReleaseDocument()
            Await SigningRestore.DeleteLocalCopiesAsync(k_session).ConfigureAwait(True)
            If IsDisposed OrElse k_idordp <= 0 Then Return
            Reincarca(k_idordp)
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.RestoreAfterRefusalAsync", ex)
        End Try
    End Sub

    ' ── Lista de tipărire (slice 0099) ───────────────────────────────────────
    ' A non-leaf node (a month, or «Toate ordonanțările») shows, on its «Documente» tab, a list of its
    ' ordonantari with their signatures, print count and the two footer actions. Slice 0101: the nav bar
    ' stays, and «Vizualizare» still shows the node's data.
    Private Sub ShowPageSurface()
        printList.Visible = False
        navSub.Visible = True
        pnlPages.Visible = True
    End Sub

    Private Sub ShowListSurface()
        printList.SetItems(BuildPrintItems(_nodeOrdonantari))
        pnlPages.Visible = False
        printList.Visible = True
    End Sub

    Private Function BuildPrintItems(ordonantari As List(Of OrdHeaderRow)) As List(Of PrintListItem)
        Dim items As New List(Of PrintListItem)()
        If ordonantari Is Nothing Then Return items
        For Each o As OrdHeaderRow In ordonantari
            Dim ord As OrdHeaderRow = o
            Dim item As New PrintListItem(PrintedDocumentKind.Ord, ord.Idordp) With {
                .Label = $"Ordonanțarea {ord.EtichetaOrd}",
                .Signatures = ord.Semnatura,
                .SignedAt = If(ord.ArePdfSemnat, ord.PdfDataModif, Nothing),
                .PrintCount = ord.PrintCount
            }
            item.ObtainPdfAsync = Function() ObtainPrintPdfAsync(ord)
            item.CountChanged = Sub(n As Integer) ord.PrintCount = n
            items.Add(item)
        Next
        Return items
    End Function

    ''' <summary>
    ''' The PDF of one ordonantare for the print list, without showing it: the signed copy through the
    ''' local cache (checked against the server, like a click on the leaf), or -- for an unsigned one --
    ''' the document generated into the work area. Risky boundary (HTTP, disk, XfaWriter): logs and
    ''' re-throws.
    ''' </summary>
    Private Async Function ObtainPrintPdfAsync(ordonantare As OrdHeaderRow) As Task(Of String)
        Try
            Dim cod As String = _requestedCod
            If String.IsNullOrWhiteSpace(cod) Then Throw New InvalidOperationException("Angajamentul nu mai este încărcat.")

            If ordonantare.ArePdfSemnat Then
                Dim idordp As Integer = ordonantare.Idordp
                Dim cachePath As String = OrdPdfLocator.ExpectedPath(KBotPaths.Current.OrdPdfRoot, ordonantare, cod)
                Dim rezultat As PdfCacheResult = Await PdfCache.EnsureAsync(
                    cachePath, ordonantare.PdfSha256,
                    Function(shaLocal) _apiClient.DownloadOrdPdfAsync(idordp, shaLocal, CancellationToken.None)).ConfigureAwait(True)
                Select Case rezultat.Status
                    Case PdfCacheStatus.Gata : Return rezultat.Cale
                    Case PdfCacheStatus.Eroare : Throw New InvalidOperationException(rezultat.Mesaj)
                    ' Nesemnat: the row vanished meanwhile -> made like an unsigned one, below.
                End Select
            End If

            If DirectorMode.IsActive(_session) Then Throw New InvalidOperationException(DirectorMode.NoDocumentMessage)   ' DIR1-05
            Return Await OrdPdfGenerator.GenereazaAsync(_apiClient, _session, ordonantare, cod, _surse).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("OrdView.ObtainPrintPdfAsync", ex)
            Throw
        End Try
    End Function

    Private Sub ShowEmpty(message As String)
        lblEmpty.Text = message
        lblEmpty.Visible = True
        split.Visible = False
    End Sub

    Private Sub ShowContent()
        lblEmpty.Visible = False
        split.Visible = True
    End Sub

    ' ── Formatare / iconițe ──────────────────────────────────────────────────
    Private Shared Function Money(value As Double) As String
        Return value.ToString("N2", _roCulture)
    End Function

    ' Cheia de lună = an*100 + lună din DataORD (0 dacă lipsește). Ordonabilă cronologic.
    Private Shared Function MonthKeyOf(value As Date?) As Integer
        If Not value.HasValue Then Return 0
        Return value.Value.Year * 100 + value.Value.Month
    End Function

    ' Slice 0097: the key of the «Toate ordonantarile» root. Never parses as a month.
    Private Const KEY_TOATE As String = "all"

    ' «luna Ianuarie 2026» -- the month in the delete confirmation.
    Private Shared Function MonthDeleteLabel(monthKey As Integer) As String
        If monthKey <= 0 Then Return "ordonanțările fără dată"
        Return $"luna {MonthLabel(monthKey Mod 100)} {monthKey \ 100}"
    End Function

    ' Cheia de nod a rădăcinii: «LA_{yyyy}_{M}» (ca la DDF). Fără dată -> «LA_0_0».
    Private Shared Function MonthKeyText(monthKey As Integer) As String
        If monthKey <= 0 Then Return "LA_0_0"
        Return $"LA_{monthKey \ 100}_{monthKey Mod 100}"
    End Function

    Private Shared Function MonthYearLabel(monthKey As Integer) As String
        If monthKey <= 0 Then Return "(fără dată)"
        Dim y As Integer = monthKey \ 100
        Dim m As Integer = monthKey Mod 100
        Return $"{MonthLabel(m)}" '/{y}"
    End Function

    ' Numele lunii în română (Ianuarie…), cu prima literă mare (ca în celelalte vederi).
    Private Shared Function MonthLabel(month As Integer) As String
        If month < 1 OrElse month > 12 Then Return CStr(month)
        Dim name As String = _roCulture.DateTimeFormat.GetMonthName(month)
        If String.IsNullOrEmpty(name) Then Return CStr(month)
        Return Char.ToUpper(name(0), _roCulture) & name.Substring(1)
    End Function

    ''' <summary>
    ''' Iconița frunzei, dată de SEMNUL TOTALULUI ordonanțării: pozitiv → «sus», negativ →
    ''' «jos», exact zero → neutru. Aceeași axă ca la Rezervări și ca la DDF, și aceeași cu a
    ''' culorii rândului, care e deja roșu când totalul e negativ. Se ia DOAR din «image_list»;
    ''' o cheie lipsă lasă nodul fără iconiță, iar remediul e o poză în designer.
    '''
    ''' <para>ÎNAINTE se citea starea de încărcare (<c>Incarcat</c> → sus, altfel
    ''' <c>Preluat</c> → jos). E o axă DIFERITĂ de semn, și în practică arăta ▼ pe aproape tot,
    ''' fiindcă ordonanțările sunt de regulă preluate.</para>
    ''' </summary>
    Private Function StareIconOf(o As OrdHeaderRow) As Image
        If o Is Nothing Then Return Nothing
        If o.TotalOrd > 0 Then Return tree.NodeImage(ICO_SUS)
        If o.TotalOrd < 0 Then Return tree.NodeImage(ICO_JOS)
        Return tree.NodeImage(ICO_NEUTRU)
    End Function

    Private Shared Function TryGetPalette() As ThemePalette
        ' Headless (teste) sau înainte de inițializarea temei: ThemeManager.Current poate fi
        ' Nothing. Atunci arborele se construiește fără culori (structura e aceeași), iar
        ' ApplyTheme reconstruiește când tema devine disponibilă.
        Dim current As ThemeScheme = ThemeManager.Current
        Return current?.Palette
    End Function

    ''' <summary>
    ''' Reaplică schema pe arbore, splitter, gazda paginilor și starea goală, apoi CASCADEAZĂ
    ''' spre sub-paginile deja create (fiecare își temează singură conținutul). Paginile
    ''' necreate primesc tema la activare, prin <c>ThemeManager.Apply</c>.
    ''' </summary>
    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim p As ThemePalette = scheme.Palette

            BackColor = scheme.PanelBack()
            split.BackColor = scheme.PanelBack()
            split.Panel1.BackColor = scheme.PanelBack()
            split.Panel2.BackColor = scheme.PanelBack()

            ' Arborele e IThemedControl: își ia singur paleta, iar ThemeManager nu mai recurge
            ' în copiii lui. Culorile puse în designer câștigă; cele lăsate goale urmează tema.

            pnlPages.BackColor = scheme.PanelBack()
            printList.ApplyTheme(scheme)
            lblEmpty.ForeColor = p.TextDimColor
            lblEmpty.BackColor = scheme.PanelBack()

            For Each page As IOrdPage In _pages.Values
                Dim themed As IThemedControl = TryCast(page, IThemedControl)
                themed?.ApplyTheme(scheme)
            Next

            ' Culorile nodurilor (roșul valorilor negative) se re-iau din noua paletă. Arborele
            ' se reconstruiește, deci selecția se pierde — paginile rămân cum sunt până la
            ' următorul click pe un nod.
            If _ordonantari IsNot Nothing AndAlso _ordonantari.Count > 0 Then
                BuildTree(_ordonantari)
            End If
        Catch ex As Exception
            ' Boundary UI (cascada de temă): logăm și înghițim.
            GlobalErrorLog.Write("OrdView.ApplyTheme", ex)
        End Try
    End Sub

End Class

''' <summary>
''' Ce acoperă un nod din arborele ORD: liniile pe care le arată grila, dacă nodul e o
''' rădăcină de lună (o lună nu are UN singur document) și — pentru frunze — ordonanțarea
''' însăși, din care se compune calea PDF-ului. POCO -&gt; fără Try/Catch.
''' </summary>
Friend NotInheritable Class OrdNodePayload
    Public ReadOnly Property Linii As List(Of OrdLinieRow)
    Public ReadOnly Property IsRoot As Boolean
    ''' <summary>Ordonanțarea frunzei; Nothing pe o rădăcină de lună.</summary>
    Public ReadOnly Property Ordonantare As OrdHeaderRow
    ''' <summary>Slice 0097: the ordonantari under a month / the «Toate» root (the targets of the
    ''' group delete); empty on a leaf.</summary>
    Public ReadOnly Property Ordonantari As List(Of OrdHeaderRow)
    ''' <summary>Slice 0097: the «Toate ordonantarile» root.</summary>
    Public ReadOnly Property IsAll As Boolean
    ''' <summary>Slice 0097: what the group is called in the delete confirmation.</summary>
    Public ReadOnly Property Eticheta As String

    Public Sub New(linii As List(Of OrdLinieRow), isRoot As Boolean,
                   Optional ordonantare As OrdHeaderRow = Nothing,
                   Optional ordonantari As List(Of OrdHeaderRow) = Nothing,
                   Optional isAll As Boolean = False,
                   Optional eticheta As String = Nothing)
        Me.Linii = If(linii, New List(Of OrdLinieRow)())
        Me.IsRoot = isRoot
        Me.Ordonantare = ordonantare
        Me.Ordonantari = If(ordonantari, New List(Of OrdHeaderRow)())
        Me.IsAll = isAll
        Me.Eticheta = If(eticheta, String.Empty)
    End Sub
End Class
