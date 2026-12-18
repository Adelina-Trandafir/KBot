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
''' Vederea DDF (felia 0020) — echivalentul Access frmFX_MAIN_DDF: un arbore de revizii pe
''' DOUĂ niveluri la stânga (lună/an -> revizie) și, la dreapta, o sub-navigare ORIZONTALĂ
''' (decizia 8) cu paginile «Vizualizare» (felia 03), «Document» (PDF-ul real) și «Fișiere»
''' (felia 04). Read-only.
'''
''' Datele vin dintr-un SINGUR apel GET /api/forexe/ddf pentru tot CodAngajament-ul, prin
''' plasa de re-autentificare a shell-ului (401 -> re-login -> reia o dată). Un click în
''' arbore FILTREAZĂ datele deja încărcate — nu declanșează nicio cerere de rețea
''' (decizia 7).
'''
''' FELIA 0032 — SUB-PAGINI: cele patru pagini nu mai sunt panouri în acest designer, ci
''' UserControl-uri separate în <c>Views\Ddf\</c>, fiecare cu designerul lui. Găzduirea copiază
''' tiparul leneș din <c>MainForm.ActivateView</c>: pagina se creează la prima selecție din
''' <c>navSub</c>, se andochează în <c>pnlPages</c> și doar cea activă e vizibilă.
'''
''' Diferența față de MainForm: vederile shell-ului își aduc SINGURE datele, sub-paginile de aici
''' NU. Ele n-au nici client API, nici sesiune — primesc un <see cref="DdfPageContext"/> de la
''' această vedere. Altfel decizia 7 (o singură cerere pe CodAngajament) s-ar rupe: patru pagini
''' cu DI proprie ar însemna patru încărcări.
'''
''' ABATERI DELIBERATE de la Access (motivate în worklog-ul feliei):
'''   * valoarea unei frunze este SUM(ValCur) peste revizie, calculat pe server —
'''     Access aliază `SA.ValCur AS TotalRevizie` și afișează o linie ARBITRARĂ;
'''   * valoarea unei rădăcini de lună este suma reală a frunzelor ei — Access trimite
'''     literalul `0` în AddTree_Root;
'''   * o rădăcină e roșie doar când PROPRIUL ei total e negativ — Access copiază culoarea
'''     ultimei frunze procesate în părinte (`cRoot.foreColor = cNode.foreColor`), ceea ce
'''     face culoarea rădăcinii să depindă de ordinea de parcurgere. Accidental, nu intenționat.
''' </summary>
Public Class DdfView
    Implements IAngajamentView, IThemedControl, IReleasesDocument, IPutAway, IViewRibbon

    ' Slice 0114-27: the view's button in the ribbon's view group (key written in the designer of AvacontMain).
    Private Const KEY_REPARA_PROGRAM As String = "ddf_repara_program"
    Private Shared ReadOnly _ribbonKeys As String() = {KEY_REPARA_PROGRAM}

    ' Cheile paginilor sub-navigării — o singură definiție, folosită la creare și la comutare.
    '
    ' «valori» e PARCATĂ (decizie de operator, felia 0025, dusă mai departe în 0032): nu are
    ' intrare în navigație, deci pagina nu se activează și nici măcar nu se construiește. Codul ei
    ' rămâne viu în <c>DdfValoriPage</c> și are deja un caz în <c>CreatePage</c>.
    '
    ' CA SĂ O ADUCI ÎNAPOI: în designerul acestei vederi, adaugă în `navSub.Items` un element cu
    ' Key = "valori", Text = "Valori", pe prima poziție. Atât — restul e deja pe loc. (Opțional:
    ' schimbă selecția inițială din `BuildNav` înapoi pe PAGE_VALORI.)
    Private Const PAGE_VALORI As String = "valori"
    Private Const PAGE_PREVIEW As String = "previzualizare"
    ' «Document» = PDF-ul REAL (ReaderHostPreview), distinct de «Vizualizare» (reconstrucția XFA).
    Private Const PAGE_PDF As String = "document"
    Private Const PAGE_FISIERE As String = "fisiere"

    ' CHEILE ICONIȚELOR din «image_list» (ImageList-ul pus pe vedere în designer și legat
    ' de arbore prin tree.NodeImages). Felia 0033 §12 (cererea operatorului): arborele DDF
    ' rezolvă iconițele ÎNTÂI din listă, exact ca RezervariView, și abia dacă lista n-are cheia
    ' cade înapoi pe formele GDI din DdfIcons. Cum se scapă de fallback: pui pozele în listă.
    ' Căutarea cheii e insensibilă la litere mari/mici (ImageList.IndexOfKey), deci «Up» din
    ' listă răspunde și la «up».
    Private Const ICO_MONTH As String = "month"      ' rădăcină de lună (închis sau deschis)
    Private Const ICO_SUS As String = "up"        ' revizie încărcată ▲
    Private Const ICO_JOS As String = "down"      ' revizie preluată ▼
    Private Const ICO_NEUTRU As String = "neutral"

    ' Format românesc: separator de mii «.» și zecimală «,» (1.091.940,00).
    Private Shared ReadOnly _roCulture As New CultureInfo("ro-RO")

    Private ReadOnly _apiClient As IApiClient
    ' Plasa 401 a shell-ului (MainForm.WithReauth), specializată pe DdfInfo.
    Private ReadOnly _withReauth As Func(Of Func(Of Task(Of DdfInfo)), Task(Of DdfInfo))
    ' Sesiunea (globalii unității pentru constructorul de XML, felia 05). Poate fi Nothing în
    ' teste — atunci contextul de generare e gol.
    Private ReadOnly _session As SessionContext

    ' Sub-paginile create până acum (leneș, la prima activare) și cea vizibilă acum.
    Private ReadOnly _pages As New Dictionary(Of String, IDdfPage)(StringComparer.Ordinal)
    Private _activePage As IDdfPage
    ' Contextul împins paginilor: reconstruit la fiecare schimbare de nod și după o generare.
    Private _currentCtx As DdfPageContext

    ' Codul angajamentului CERUT ultima dată — stale-guard (identic cu Plăți/Recepții/Rezervări).
    Private _requestedCod As String
    ' IDDF preferat, din nodul de arbore al shell-ului — alege antetul când sunt mai multe.
    Private _preferredIddf As Integer

    ' Ultimele date încărcate — păstrate ca ApplyTheme să reconstruiască arborele
    ' (re-tintarea iconițelor) fără o nouă cerere de rețea.
    Private _revizii As List(Of RevizieRow)
    Private _liniiByRev As Dictionary(Of Integer, List(Of LinieSaRow))
    ' Antetul de lucru — poartă CUAL / PartAng / NumePartener pentru calea PDF (feliile 03-04).
    Private _antet As DdfAntet

    ' Rândurile nodului selectat acum — sursa grilei paginii «Valori».
    Private _nodeRows As List(Of LinieSaRow)
    ' Nodul selectat e o rădăcină de lună? O lună NU are un singur document, deci nu are cale PDF.
    Private _nodeIsRoot As Boolean
    ' Revizia frunzei selectate acum — ținta generării (felia 05) și sursa căii PDF.
    Private _selectedRevizie As RevizieRow
    ' Slice 0099: the revisions under the selected month / «Toate reviziile» root (what the print list
    ' shows); Nothing on a leaf.
    Private _nodeRevizii As List(Of RevizieRow)
    ' Slice 0099: the DDF read WITH the generation data, shared by the unsigned documents one print-list
    ' action generates (one read for the batch, not one per document). Reset whenever the list is shown.
    Private _genData As Task(Of DdfInfo)
    Private _genDataCod As String
    ' Calea REZOLVATĂ a documentului nodului curent (felia 0041): fie fișierul semnat adus în
    ' cache de pe server, fie cel NESEMNAT regenerat în zona de lucru. Gol până când una din
    ' cele două se întâmplă — de aceea nu se mai compune calea direct în BuildCurrentContext.
    Private _pdfPathRezolvat As String
    ' Revizia pentru care s-a rezolvat calea de mai sus — stale-guard: un răspuns care sosește
    ' după ce operatorul a dat click pe alt nod se aruncă, exact ca stale-guard-ul pe _requestedCod.
    Private _pdfRezolvatPentruIdrev As Integer
    ' Fișierul ales din lista paginii «Fișiere», care ÎNLOCUIEȘTE calea calculată din revizie
    ' până la următorul click în arbore. Fără el, alegerea unui fișier n-ar avea cum să ajungă la
    ' pagina «Document»: contextul se compune din revizia selectată, nu din listă.
    Private _pdfPathOverride As String
    ' O generare e în curs? Blochează re-invocarea butonului.
    Private _generating As Boolean
    ' Slice 0078: True when _pdfPathOverride is the document GENERATED for _selectedRevizie (so it
    ' may be signed and uploaded as that revision); False when it is a file picked from the list.
    Private _overrideIsGenerated As Boolean
    ' Slice 0078: the signing session of the document on screen (Nothing when there is none).
    Private _signing As PdfSigningSession
    ' Slice 0078-06: the documents with section B written into the A-signed PDF, per revision: the
    ' server sha they were built from (Key) and the work-area file (Value). Reused while the server
    ' copy is the same, so a second click does not build a second file.
    Private ReadOnly _inserariB As New Dictionary(Of Integer, KeyValuePair(Of String, String))()
    ' Slice 0078-06: revisions already told that their section B still has no FOREXE codes.
    Private ReadOnly _faraCoduriAnuntat As New HashSet(Of Integer)()

    ' Starea splitter-ului dinainte de strângerea arborelui, ca desfacerea să-l pună înapoi
    ' exact unde era (vezi Tree_CollapsedChanged). 0 = arborele n-a fost încă strâns.
    Private _splitterDistanceDesfasurat As Integer
    Private _panel1MinSizeDesfasurat As Integer

    ''' <summary>
    ''' The write commands of slice 0051, executed by the shell. Optional: a host that does
    ''' not supply it (the tests) still gets the full read-only view, and the menu says so
    ''' rather than doing nothing.
    ''' </summary>
    Private ReadOnly _executaComanda As Action(Of DdfComanda)

    ''' <summary>
    ''' Slice 0114-27 (operator, 23.10.2026): puts the program of the angajament's document right -- the ribbon button «Repară
    ''' programul». Runs in the shell (dry run, confirmation, write, tree reload) for the same reason as
    ''' <see cref="_executaComanda"/>. Nothing = the host does not offer it; the button is then hidden.
    ''' </summary>
    Private ReadOnly _reparaProgram As Action(Of String)

    ''' <summary>The tree node of the angajament shown; its <c>ProgramGresit</c> decides whether the ribbon button exists.</summary>
    Private _info As AngajamentTreeInfo

    Public Sub New(apiClient As IApiClient,
                   withReauth As Func(Of Func(Of Task(Of DdfInfo)), Task(Of DdfInfo)),
                   Optional session As SessionContext = Nothing,
                   Optional executaComanda As Action(Of DdfComanda) = Nothing,
                   Optional reparaProgram As Action(Of String) = Nothing)
        ArgumentNullException.ThrowIfNull(apiClient)
        ArgumentNullException.ThrowIfNull(withReauth)
        InitializeComponent()
        _reparaProgram = reparaProgram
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

    Public ReadOnly Property ViewKey As String Implements IAngajamentView.ViewKey
        Get
            Return "ddf"
        End Get
    End Property

    ' ── Găzduirea sub-paginilor ──────────────────────────────────────────────
    ' Sub-navigarea orizontală: intrările sunt AUTORITE ÎN DESIGNER, în `navSub.Items` (felia
    ' 0025). Aici rămâne doar selecția inițială: atribuirea e cea care ridică SelectionChanged
    ' și, prin ea, ActivatePage arată prima pagină. NU se activează a doua oară de mână — ar rula
    ' DUPĂ eveniment și ar ascunde exact pagina tocmai arătată.
    '
    ' Designer-ul scrie cheile ca LITERALE (nu poate referi constantele private de mai sus), deci
    ' cele două trebuie să rămână în acord. Dacă se desincronizează, atribuirea de mai jos aruncă
    ' ArgumentException pe cheie necunoscută — zgomotos, nu tăcut.
    Private Sub BuildNav()
        Try
            navSub.SelectedKey = PAGE_PREVIEW   ' pagina implicită de la parcarea lui «valori»
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.BuildNav", ex)
            Throw
        End Try
    End Sub

    Private Sub NavSub_SelectionChanged(key As String) Handles navSub.SelectionChanged
        Try
            ActivatePage(key)
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.NavSub_SelectionChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Arată pagina cerută, creând-o la prima activare — același tipar leneș ca
    ''' <c>MainForm.ActivateView</c>. O singură pagină vizibilă odată; contextul curent se împinge
    ''' abia acum, deci o pagină creată târziu nu pierde selecția făcută înainte de ea.
    ''' </summary>
    Private Sub ActivatePage(key As String)
        Try
            ' Slice 0101: on a month / «Toate reviziile» node the «Documente» tab is the print list, not
            ' the document page. The page that was on screen is put away; nothing is created.
            If IsListTab(key) Then
                If _activePage IsNot Nothing Then DirectCast(_activePage, Control).Visible = False
                _activePage = Nothing
                ShowListSurface()
                Return
            End If
            ShowPageSurface()

            Dim page As IDdfPage = Nothing
            If Not _pages.TryGetValue(key, page) Then
                page = CreatePage(key)
                Dim ctrl As Control = DirectCast(page, Control)
                ctrl.Dock = DockStyle.Fill
                ctrl.Visible = False
                pnlPages.Controls.Add(ctrl)
                ThemeManager.Apply(ctrl)
                _pages(key) = page
            End If

            Dim previous As IDdfPage = _activePage
            _activePage = page
            DirectCast(page, Control).Visible = True
            If previous IsNot Nothing AndAlso Not ReferenceEquals(previous, page) Then
                DirectCast(previous, Control).Visible = False
            End If
            ' Doar pagina ACTIVĂ primește contextul; celelalte îl primesc la activare.
            page.SetContext(_currentCtx)
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.ActivatePage", ex)
            Throw
        End Try
    End Sub

    Private Function CreatePage(key As String) As IDdfPage
        Try
            Dim page As IDdfPage
            Select Case key
                Case PAGE_VALORI : page = New DdfValoriPage()   ' parcată: fără intrare în navSub
                Case PAGE_PREVIEW : page = New DdfVizualizarePage()
                Case PAGE_PDF : page = New DdfDocumentPage()
                Case PAGE_FISIERE : page = New DdfFisierePage()
                Case Else
                    Throw New ArgumentException($"Pagină DDF necunoscută: '{key}'.", NameOf(key))
            End Select
            ' DIR1-05: a director does not generate documents.
            If DirectorMode.IsActive(_session) Then TryCast(page, DdfDocumentPage)?.HideGenerate(DirectorMode.NoDocumentMessage)
            ' Abonare UNIFORMĂ: paginile care n-au ce ridica pur și simplu nu ridică niciodată.
            AddHandler page.GenerateRequested, AddressOf OnGenerateRequested
            AddHandler page.FileActivated, AddressOf OnFileActivated
            Return page
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.CreatePage", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Contextul nodului selectat acum. <c>Nothing</c> cât timp nu s-a încărcat niciun
    ''' angajament. Calea PDF există DOAR pentru o frunză (o lună nu are un singur document) sau
    ''' când operatorul a ales un fișier din listă — atunci fișierul ales are întâietate.
    ''' </summary>
    Private Function BuildCurrentContext() As DdfPageContext
        Try
            If String.IsNullOrWhiteSpace(_requestedCod) OrElse _revizii Is Nothing Then Return Nothing

            ' FELIA 0041 — de unde vine calea, în ordinea de precedență:
            '   1. fișierul ales explicit din lista paginii «Fișiere» (are întâietate mereu);
            '   2. calea REZOLVATĂ de EnsureSignedPdfAsync pentru revizia selectată — fie
            '      cache-ul semnat validat prin sumă, fie documentul regenerat în zona de lucru;
            '   3. calea AȘTEPTATĂ a cache-ului semnat, cât timp rezolvarea încă nu s-a întors:
            '      dacă fișierul e deja acolo, se arată imediat, fără să pâlpâie ecranul gol.
            '
            ' SLICE 0078 -- the server copy is the single truth: a revision that HAS a signed PDF on
            ' the server shows NOTHING until EnsureSignedPdfAsync has checked (and if needed
            ' replaced) the local file. Showing the local file first would put a possibly altered
            ' copy on screen, and would keep it open in Adobe while it has to be overwritten.
            Dim pdfPath As String = Nothing
            If Not String.IsNullOrEmpty(_pdfPathOverride) Then
                pdfPath = _pdfPathOverride
            ElseIf Not _nodeIsRoot AndAlso _selectedRevizie IsNot Nothing AndAlso _antet IsNot Nothing Then
                If Not String.IsNullOrEmpty(_pdfPathRezolvat) AndAlso
                   _pdfRezolvatPentruIdrev = _selectedRevizie.Idrev Then
                    pdfPath = _pdfPathRezolvat
                ElseIf Not _selectedRevizie.ArePdfSemnat Then
                    ' No PDF on the server: NEVER a local file (operator, 23.09.2026). Only the
                    ' document «Generează» writes in the work area this session; until then the
                    ' path does not exist and the page shows the generate button.
                    Dim nume As String = IO.Path.GetFileName(
                        DdfPdfLocator.ExpectedPath(KBotPaths.Current.DdfPdfRoot, _antet, _selectedRevizie.NumarRev))
                    If Not String.IsNullOrEmpty(nume) Then pdfPath = TempPdfStore.PathFor(nume)
                End If
            End If
            Dim exists As Boolean = Not String.IsNullOrEmpty(pdfPath) AndAlso IO.File.Exists(pdfPath)

            ' Globalii unității pentru antetul paginii «Vizualizare». Sesiunea poate lipsi (teste)
            ' -> antetul își sare rândurile goale, ca în XfaXmlPreview.
            Dim ctx As New DdfPageContext(_antet, _nodeRows, _revizii, _nodeIsRoot, _selectedRevizie,
                                          _requestedCod, pdfPath, exists,
                                          If(_session Is Nothing, String.Empty, _session.NumeUnitate),
                                          If(_session Is Nothing, String.Empty, _session.CF))
            ctx.Signing = EnsureSigning(pdfPath, exists)
            ' Slice 0099: a print of this document is counted against the revision. Same rule as the
            ' signing session: a file picked from the list belongs to no revision.
            If Not _nodeIsRoot AndAlso _selectedRevizie IsNot Nothing AndAlso
               (String.IsNullOrEmpty(_pdfPathOverride) OrElse _overrideIsGenerated) Then
                ctx.PrintTarget = PdfPrintTarget.Create(PrintedDocumentKind.Ddf, _selectedRevizie.Idrev, _apiClient)
            End If
            Return ctx
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.BuildCurrentContext", ex)
            Throw
        End Try
    End Function

    ' Reconstruiește contextul și îl împinge paginii active. Singura cale de randare a paginilor —
    ' aceeași pentru un click în arbore, un fișier ales din listă și sfârșitul unei generări.
    Private Sub PushToActivePage()
        _currentCtx = BuildCurrentContext()
        ' Slice 0101: the nav bar stays on every node. On a month / «Toate reviziile» root the document
        ' tab is called «Documente» and shows the print list (slice 0099); the other tabs show the
        ' lines of the node, as on a leaf.
        navSub.SetItemText(PAGE_PDF, If(IsListNode(), "Documente", "Document PDF"))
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

    ' Slice 0101: the node on screen is a month or the «Toate reviziile» root (it has a print list). A
    ' file picked from the list (a revision-less document) takes the tab back for the document.
    Private Function IsListNode() As Boolean
        Return _currentCtx IsNot Nothing AndAlso _nodeIsRoot AndAlso _nodeRevizii IsNot Nothing AndAlso
               String.IsNullOrEmpty(_pdfPathOverride)
    End Function

    ' Slice 0101: does this tab show the print list on the node on screen?
    Private Function IsListTab(key As String) As Boolean
        Return String.Equals(key, PAGE_PDF, StringComparison.Ordinal) AndAlso IsListNode()
    End Function

    Friend Property SortTreeDatesDescending As Boolean

    ' ── Contextul shell-ului ─────────────────────────────────────────────────
    ''' <summary>
    ''' Selecția din arbore s-a schimbat. Fără angajament (nod de capitol / deselectare) sau
    ''' fără DDF (<c>AreDDF = False</c>) NU se face niciun apel de rețea — doar se golește vederea.
    ''' </summary>
    ''' <summary>
    ''' The revisions tree is out of sight and its column collapsed: the view shows only the pages («Vizualizare», «Document PDF»)
    ''' of the revision it was asked for. Used by the director's list of documents to sign, where the revision is picked in
    ''' the list and the tree has nothing left to choose.
    ''' </summary>
    Public Property ArboreAscuns As Boolean
        Get
            Return split.Panel1Collapsed
        End Get
        Set(k_value As Boolean)
            split.Panel1Collapsed = k_value
        End Set
    End Property

    ' Slice 0078-15: the shell put this view away -- every page lets its document go.
    Public Sub ReleaseDocument() Implements IReleasesDocument.ReleaseDocument
        Try
            For Each k_page As IDdfPage In _pages.Values
                TryCast(k_page, IReleasesDocument)?.ReleaseDocument()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.ReleaseDocument", ex)
        End Try
    End Sub

    ' Slice 0113-01: the shell is about to be put away (another page or a modal window takes the work area): the navigation bar
    ' moves to the tab without a PDF and the document is let go, so Adobe is closed while nobody looks at it. The bar stays
    ' shown. On the print list (a month / «Toate reviziile») the «Documente» tab shows no Adobe, so it stays.
    Public Sub PutAway() Implements IPutAway.PutAway
        Try
            If String.Equals(navSub.SelectedKey, PAGE_PDF, StringComparison.Ordinal) AndAlso Not IsListTab(PAGE_PDF) Then
                navSub.SelectedKey = PAGE_PREVIEW
            End If
            ReleaseDocument()
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.PutAway", ex)
            Throw
        End Try
    End Sub

    ' ── The button of the view in the ribbon (slice 0114-27) ─────────────────────────────────

    ''' <summary>Raised when what the ribbon button shows has changed (the window asks again).</summary>
    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "DDF"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return _ribbonKeys
        End Get
    End Property

    ''' <summary>«Repară programul» exists only while the document's program is not the one of its indicators' SS (the same
    ''' fact that paints the row of the main tree in its own red) and the host runs the repair.</summary>
    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If Not String.Equals(k_key, KEY_REPARA_PROGRAM, StringComparison.Ordinal) Then
            Throw New ArgumentException($"Buton de ribbon necunoscut pentru DDF: '{k_key}'.", NameOf(k_key))
        End If
        Return If(_reparaProgram IsNot Nothing AndAlso _info IsNot Nothing AndAlso _info.ProgramGresit IsNot Nothing,
                  ViewButtonState.Enabled, ViewButtonState.Hidden)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ''' <summary>A press on the button. UI boundary: logs and swallows.</summary>
    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            If Not String.Equals(k_key, KEY_REPARA_PROGRAM, StringComparison.Ordinal) Then
                Throw New ArgumentException($"Buton de ribbon necunoscut pentru DDF: '{k_key}'.", NameOf(k_key))
            End If
            If _reparaProgram Is Nothing OrElse _info Is Nothing OrElse String.IsNullOrWhiteSpace(_info.CodAngajament) Then Return
            _reparaProgram(_info.CodAngajament)
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.RunRibbonButton", ex)
        End Try
    End Sub

    Public Sub SetContext(info As AngajamentTreeInfo) Implements IAngajamentView.SetContext
        Try
            _info = info
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
            Dim cod As String = info?.CodAngajament
            If String.IsNullOrWhiteSpace(cod) Then
                ClearAll()
                ShowEmpty("Selectați un angajament din arbore.")
                Return
            End If
            If Not info.AreDDF Then
                ' Intrarea de navigare e deja ascunsă de shell; aici doar nu cerem nimic.
                ClearAll()
                ShowEmpty("Angajamentul nu are document de fundamentare.")
                Return
            End If

            ' Slice KM01-02: the view keeps its layout while the server answers; only the data of
            ' the previous angajament goes away (ClearAll also lets its document go).
            ClearAll()
            _requestedCod = cod
            _preferredIddf = If(info.IDDF.HasValue, CInt(info.IDDF.Value), 0)
            ShowContent()
            ' Fire-and-forget deliberat (handler sincron al shell-ului): metoda își tratează
            ' singură TOATE erorile — vezi comentariul din PlatiView/ReceptiiView.
            LoadAsync(cod)
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.SetContext", ex)
            Throw
        End Try
    End Sub

    ' Boundary UI: logăm și ARĂTĂM eroarea, nu o aruncăm mai departe (apelul e pornit fără
    ' await din SetContext, deci nu există cine să o prindă).
    Private Async Sub LoadAsync(cod As String)
        Try
            Dim data As DdfInfo = Await _withReauth(
                Function() _apiClient.GetDdfAsync(cod, CancellationToken.None)).ConfigureAwait(True)

            ' Răspuns depășit: între timp operatorul a selectat alt angajament. Îl aruncăm.
            If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return

            Dim revizii As List(Of RevizieRow) =
                If(data Is Nothing, New List(Of RevizieRow)(), data.Revizii)
            If revizii Is Nothing OrElse revizii.Count = 0 Then
                ClearAll()
                ShowEmpty("Angajamentul nu are revizii.")
                Return
            End If

            ' Antetul de lucru: cel cu IDDF-ul nodului de arbore, altfel primul. Nimic tacit —
            ' când sunt mai multe antete o spunem în jurnal (schema le permite, §2.7).
            _antet = data.AntetDeLucru(_preferredIddf)
            If data.Antet IsNot Nothing AndAlso data.Antet.Count > 1 Then
                GlobalErrorLog.Write("DdfView.LoadAsync",
                    New InvalidOperationException(
                        $"Angajamentul {cod} are {data.Antet.Count} antete FX_DDF; " &
                        $"s-a ales IDDF={If(_antet Is Nothing, 0, _antet.Iddf)}."))
            End If

            _revizii = revizii
            _liniiByRev = GroupLinii(data.Linii)
            BuildTree(revizii)

            ' Slice 0051: after a save or a delete, land back on the revision the operator was
            ' working on rather than resetting to "nothing selected". A revision that no
            ' longer exists (it was the one deleted) falls through to the normal path below.
            If _idrevDeReselectat > 0 Then
                Dim tinta As RevizieRow = revizii.FirstOrDefault(Function(r) r.Idrev = _idrevDeReselectat)
                _idrevDeReselectat = 0
                If tinta IsNot Nothing Then
                    _nodeRows = LiniiFor(tinta.Idrev)
                    _nodeIsRoot = False
                    _nodeRevizii = Nothing
                    _selectedRevizie = tinta
                    _pdfPathOverride = Nothing
                    _pdfPathRezolvat = Nothing
                    _pdfRezolvatPentruIdrev = 0
                    Dim nod As AdvancedTreeControl.TreeItem = Nothing
                    If _noduriRevizie.TryGetValue(tinta.Idrev, nod) Then tree.SelectAndReveal(nod)
                    ' Without the tree (the director's list) the revision picked IS the document: its PDF is the page shown.
                    If ArboreAscuns Then navSub.SelectedKey = PAGE_PDF
                    PushToActivePage()
                    ShowContent()
                    ' Slice 0078: a signed revision shows nothing until its copy is checked.
                    EnsureSignedPdfAsync(tinta)
                    Return
                End If
            End If

            ' „Nimic selectat" -> grila arată TOATE liniile angajamentului, ca în ReceptiiView
            ' (revizuire operator 2026-08-13). E aceeași vedere ca a unei rădăcini de lună,
            ' doar peste toate reviziile: listă plată, fără un document unic.
            _nodeRows = ToateLiniile(revizii)
            _nodeIsRoot = True
            _nodeRevizii = revizii
            _selectedRevizie = Nothing
            _pdfPathOverride = Nothing
            _pdfPathRezolvat = Nothing
            _pdfRezolvatPentruIdrev = 0
            PushToActivePage()
            ShowContent()
        Catch ex As ApiException
            If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return
            GlobalErrorLog.Write("DdfView.LoadAsync", ex)
            ClearAll()
            ShowEmpty(ex.Message)   ' mesaj românesc din câmpul «error» al serverului
        Catch ex As Exception
            If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return
            GlobalErrorLog.Write("DdfView.LoadAsync", ex)
            ClearAll()
            ShowEmpty("Documentul de fundamentare nu a putut fi încărcat. Detalii în jurnalul de erori.")
        End Try
    End Sub

    ' Liniile de secțiune A, grupate pe revizie. O revizie fără linii pur și simplu lipsește
    ' din dicționar -> nodul ei primește o listă goală (rămâne vizibil, cu total 0).
    Private Shared Function GroupLinii(linii As List(Of LinieSaRow)) As Dictionary(Of Integer, List(Of LinieSaRow))
        Dim map As New Dictionary(Of Integer, List(Of LinieSaRow))()
        If linii Is Nothing Then Return map
        For Each l As LinieSaRow In linii
            Dim bucket As List(Of LinieSaRow) = Nothing
            If Not map.TryGetValue(l.Idrev, bucket) Then
                bucket = New List(Of LinieSaRow)()
                map(l.Idrev) = bucket
            End If
            bucket.Add(l)
        Next
        Return map
    End Function

    ''' <summary>
    ''' Liniile TUTUROR reviziilor, în ordinea reviziilor primite de la server — starea
    ''' „nimic selectat" a grilei. Se trece prin <see cref="LiniiFor"/>, deci ia exact
    ''' liniile pe care le acoperă și arborele: o linie cu un IDREV care nu apare printre
    ''' revizii n-are unde să fie văzută, deci n-are ce căuta nici în listă.
    ''' </summary>
    Private Function ToateLiniile(revizii As List(Of RevizieRow)) As List(Of LinieSaRow)
        Dim toate As New List(Of LinieSaRow)()
        If revizii Is Nothing Then Return toate
        For Each r As RevizieRow In revizii
            toate.AddRange(LiniiFor(r.Idrev))
        Next
        Return toate
    End Function

    Private Function LiniiFor(idrev As Integer) As List(Of LinieSaRow)
        Dim bucket As List(Of LinieSaRow) = Nothing
        If _liniiByRev IsNot Nothing AndAlso _liniiByRev.TryGetValue(idrev, bucket) Then Return bucket
        Return New List(Of LinieSaRow)()
    End Function

    ' ── Arborele ─────────────────────────────────────────────────────────────
    ' DOUĂ niveluri: rădăcină de lună (cheia «LA_{yyyy}_{M}», valoarea = suma frunzelor ei)
    ' -> frunză de revizie (cheia «RC_{IDREV}», valoarea = TotalRevizie). Fiecare nod poartă
    ' în Tag liniile pe care le acoperă, ca un click să filtreze grila fără cerere de rețea.
    ' Rădăcinile sunt EXPANDATE (planul §5).
    Private Sub BuildTree(revizii As List(Of RevizieRow))
        Try
            tree.Clear()
            _noduriRevizie.Clear()
            Dim palette As ThemePalette = TryGetPalette()

            Dim groupedByMonth = revizii.GroupBy(Function(p_revizie) MonthKeyOf(p_revizie.DataRev))
            Dim monthGroups = If(SortTreeDatesDescending,
                                 groupedByMonth.OrderByDescending(Function(p_grup) p_grup.Key),
                                 groupedByMonth.OrderBy(Function(p_grup) p_grup.Key))

            ' Slice 0097: root «Toate reviziile», like «Tot istoricul» (0095). Clicking it shows
            ' every line, exactly what the view shows on load.
            Dim totalSum As Double = revizii.Sum(Function(r) r.TotalRevizie)
            Dim icoTot As Image = LunaIcon(ICO_MONTH, palette)
            Dim nodTot As AdvancedTreeControl.TreeItem =
                tree.AddItem(KEY_TOATE, $"Toate reviziile~~~{Money(totalSum)}",
                             pLeftIconClosed:=icoTot, pLeftIconOpen:=icoTot, pExpanded:=True)
            nodTot.Tag = New DdfNodeRows(ToateLiniile(revizii), isRoot:=True, revizii:=revizii, isAll:=True)
            nodTot.Bold = True
            If totalSum < 0 AndAlso palette IsNot Nothing Then nodTot.NodeForeColor = palette.ErrorColor

            For Each mg In monthGroups
                Dim monthRevs As List(Of RevizieRow) = mg.ToList()
                ' Valoarea rădăcinii = suma TOTALURILOR frunzelor ei (Access trimite literalul 0).
                Dim monthSum As Double = monthRevs.Sum(Function(r) r.TotalRevizie)
                Dim monthLines As New List(Of LinieSaRow)()
                For Each r As RevizieRow In monthRevs
                    monthLines.AddRange(LiniiFor(r.Idrev))
                Next

                ' Lista poate purta două poze pentru lună (închis / deschis); când n-are decât
                ' una — sau niciuna — amândouă cad pe aceeași imagine, ca înainte.
                Dim monthIconInchis As Image = LunaIcon(ICO_MONTH, palette)
                Dim monthIconDeschis As Image = LunaIcon(ICO_MONTH, palette)
                Dim monthItem As AdvancedTreeControl.TreeItem =
                    tree.AddItem(MonthKeyText(mg.Key), $"{MonthYearLabel(mg.Key)}~~~{Money(monthSum)}",
                                 nodTot, pLeftIconClosed:=monthIconInchis, pLeftIconOpen:=monthIconDeschis,
                                 pExpanded:=True)
                monthItem.Tag = New DdfNodeRows(monthLines, isRoot:=True, revizii:=monthRevs)
                monthItem.Bold = True
                ' Roșu doar când PROPRIUL total e negativ (Access copiază culoarea ultimei frunze).
                If monthSum < 0 AndAlso palette IsNot Nothing Then
                    monthItem.NodeForeColor = palette.ErrorColor
                End If

                Dim leaves As IEnumerable(Of RevizieRow) = monthRevs
                If SortTreeDatesDescending Then
                    leaves = leaves.OrderByDescending(Function(p_revizie) p_revizie.DataRev).
                                    ThenBy(Function(p_revizie) p_revizie.NumarRev)
                End If
                For Each r As RevizieRow In leaves
                    Dim leafIcon As Image = IconFor(StareOf(r), palette)
                    ' Slice 0081-01: the send state on the RIGHT (the left arrow is the sign
                    ' of the total -- see StareOf).
                    Dim stare As DdfRevisionState = r.Stare
                    Dim leafItem As AdvancedTreeControl.TreeItem =
                        tree.AddItem($"RC_{r.Idrev}", $"{r.EtichetaRevizie}~~~{Money(r.TotalRevizie)}",
                                     monthItem, pLeftIconClosed:=leafIcon, pLeftIconOpen:=leafIcon,
                                     pRightIcon:=StateIconFor(stare, palette))
                    leafItem.Tag = New DdfNodeRows(LiniiFor(r.Idrev), isRoot:=False, revizie:=r)
                    ' Slice 0051: remembered so `Reincarca` can land back on the revision the
                    ' operator was working on. Read-only behaviour is untouched by this.
                    _noduriRevizie(r.Idrev) = leafItem
                    leafItem.Tooltip = If(String.IsNullOrWhiteSpace(r.DescScurta), String.Empty, r.DescScurta & vbLf) &
                                       "Stare: " & DdfRevisionStates.Label(r)
                    If r.TotalRevizie < 0 AndAlso palette IsNot Nothing Then
                        leafItem.NodeForeColor = palette.ErrorColor
                    End If
                Next
            Next

            tree.Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.BuildTree", ex)
            Throw
        End Try
    End Sub

    ' Click pe orice nod -> se reconstruiește contextul și se împinge paginii active. Fără apel
    ' de rețea (decizia 7).
    Private Sub Tree_NodeMouseUp(pNode As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeMouseUp
        Try
            If pNode Is Nothing Then Return
            Dim payload As DdfNodeRows = TryCast(pNode.Tag, DdfNodeRows)
            If payload Is Nothing Then Return

            ' Slice 0106: the right button only opens the write commands. The menu takes its
            ' node from `pNode`/`payload`, not from the view's selection, so the context and
            ' the shown PDF stay as they are -- the PDF reloads on the LEFT click only.
            If e IsNot Nothing AndAlso e.Button = MouseButtons.Right Then
                AratatMeniulContextual(pNode, payload)
                Return
            End If

            _nodeRows = payload.Linii
            _nodeIsRoot = payload.IsRoot
            ' Revizia frunzei (Nothing pe o rădăcină) = ținta unei eventuale generări (felia 05)
            ' și sursa căii PDF calculate în BuildCurrentContext.
            _selectedRevizie = payload.Revizie
            _nodeRevizii = If(payload.IsRoot, payload.Revizii, Nothing)
            ' O selecție nouă în arbore ANULEAZĂ fișierul ales din lista paginii «Fișiere» ȘI
            ' calea rezolvată pentru nodul anterior.
            _pdfPathOverride = Nothing
            _overrideIsGenerated = False
            _pdfPathRezolvat = Nothing
            _pdfRezolvatPentruIdrev = 0

            PushToActivePage()
            ' Felia 0041: pe o frunză, aducem documentul SEMNAT de pe server (sau confirmăm că
            ' cel din cache e la zi) și abia apoi re-împingem contextul. Fire-and-forget
            ' deliberat, ca LoadAsync: metoda își tratează singură toate erorile.
            EnsureSignedPdfAsync(_selectedRevizie)
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.Tree_NodeMouseUp", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Aduce la zi cache-ul PDF-ului SEMNAT al reviziei selectate (felia 0041) și re-împinge
    ''' contextul.
    '''
    ''' O revizie fără <c>PdfSha256</c> nu are PDF semnat pe server: nu se face niciun apel, iar
    ''' documentul rămâne pe drumul lui obișnuit — se REGENEREAZĂ la cererea operatorului, în
    ''' zona de lucru (<c>TempPdf\</c>). Când există, cache-ul se validează prin sumă și se
    ''' descarcă doar la nepotrivire (vezi <see cref="PdfCache"/>).
    '''
    ''' Boundary UI async: loghează și înghite — nu există await care să prindă.
    ''' </summary>
    Private Async Sub EnsureSignedPdfAsync(revizie As RevizieRow)
        Try
            If revizie Is Nothing OrElse _antet Is Nothing Then Return
            Dim idrev As Integer = revizie.Idrev
            Dim cachePath As String =
                DdfPdfLocator.ExpectedPath(KBotPaths.Current.DdfPdfRoot, _antet, revizie.NumarRev)

            ' Slice 0078: a signed copy kept on this machine (its upload failed earlier) goes first.
            ' Uploaded now -> the normal check below finds it in the cache. Still failing -> THAT
            ' copy is shown, never the older server version over it.
            Dim pending As PendingPdfUpload = PendingPdfUploads.TryGet(PdfDocKind.Ddf, idrev, PendingPdfUploads.UnitOf(_apiClient))
            If pending IsNot Nothing AndAlso Not pending.Conflict Then
                If String.IsNullOrWhiteSpace(pending.CachePath) Then pending.CachePath = cachePath
                Try
                    Dim resp As PutPdfResponse = Await PendingPdfUploads.UploadAsync(_apiClient, pending).ConfigureAwait(True)
                    revizie.PdfSha256 = resp.sha256
                    If Not String.IsNullOrEmpty(resp.semnatura) Then revizie.Semnatura = resp.semnatura
                    SigningMessages.ShowPendingUploaded(FindForm())
                Catch ex As ApiException When ex.StatusCode.GetValueOrDefault() = 409
                    SigningMessages.ShowPendingConflict(FindForm())
                Catch ex As Exception
                    ' Already logged by UploadAsync. Show the kept copy.
                    GlobalErrorLog.Write("DdfView.EnsureSignedPdfAsync.Pending", ex)
                    If _selectedRevizie Is Nothing OrElse _selectedRevizie.Idrev <> idrev Then Return
                    _pdfPathRezolvat = pending.PdfPath
                    _pdfRezolvatPentruIdrev = idrev
                    PushToActivePage()
                    Return
                End Try
            End If

            If Not revizie.ArePdfSemnat Then
                If _selectedRevizie IsNot Nothing AndAlso _selectedRevizie.Idrev = idrev Then PushToActivePage()
                Return
            End If
            If String.IsNullOrEmpty(cachePath) Then Return

            Dim rezultat As PdfCacheResult = Await PdfCache.EnsureAsync(
                cachePath, revizie.PdfSha256,
                Function(shaLocal) _apiClient.DownloadDdfPdfAsync(idrev, shaLocal, CancellationToken.None)).ConfigureAwait(True)

            ' Stale-guard: între timp operatorul a dat click pe alt nod. Aruncăm răspunsul —
            ' altfel am arăta documentul nodului precedent peste selecția curentă.
            If _selectedRevizie Is Nothing OrElse _selectedRevizie.Idrev <> idrev Then Return

            Select Case rezultat.Status
                Case PdfCacheStatus.Gata
                    ' Slice 0078-06: a sent revision signed only on A gets forexecab's section B
                    ' written into it (a new file); Nothing = the server copy is shown as it is.
                    Dim cuB As String = Await SectiuneaBInseratAsync(revizie, rezultat.Cale).ConfigureAwait(True)
                    If _selectedRevizie Is Nothing OrElse _selectedRevizie.Idrev <> idrev Then Return
                    _pdfPathRezolvat = If(cuB, rezultat.Cale)
                    _pdfRezolvatPentruIdrev = idrev
                    PushToActivePage()
                    ' Slice 0078 (item 4): the local file was not the original -- say so.
                    If rezultat.LocalReplaced Then SigningMessages.ShowLocalReplaced(FindForm())
                Case PdfCacheStatus.Eroare
                    ' Documentul semnat nu s-a putut aduce. Nu inventăm o cădere pe regenerare:
                    ' operatorul trebuie să știe că EXISTĂ un document semnat pe care nu-l vedem.
                    ShowEmpty(rezultat.Mesaj)
                Case Else
                    ' Nesemnat (cursă: rândul a dispărut) — rămâne calea așteptată, iar pagina
                    ' «Document» arată suprafața „document lipsă" cu butonul de generare.
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.EnsureSignedPdfAsync", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0078-06 -- the path proven on the bench (0078-04/05): a revision sent to forexecab whose
    ''' stored PDF is signed on section A only gets the REAL section B (codes and indicators saved
    ''' after the send, the revision's FOREXE captures in Table4) written INTO that signed file, as
    ''' an incremental update, in a new file of the work area. That file is what the view shows and
    ''' the signing session watches: signing B uploads it; not signing leaves the server untouched.
    '''
    ''' <para>Returns the new file, or Nothing when the server copy is to be shown as it is (not due,
    ''' codes not saved yet, or the insert failed -- said to the operator). Called from
    ''' <see cref="EnsureSignedPdfAsync"/>, which already handles errors; the insert's own failure is
    ''' shown here and the A-signed document stays on screen.</para>
    ''' </summary>
    Private Async Function SectiuneaBInseratAsync(revizie As RevizieRow, signedPath As String) As Task(Of String)
        If Not DdfSectionBInsert.IsCandidate(revizie, _antet) Then Return Nothing
        Dim idrev As Integer = revizie.Idrev
        Dim facut As KeyValuePair(Of String, String) = Nothing
        If _inserariB.TryGetValue(idrev, facut) AndAlso
           String.Equals(facut.Key, revizie.PdfSha256, StringComparison.OrdinalIgnoreCase) AndAlso
           IO.File.Exists(facut.Value) Then
            Return facut.Value
        End If

        Try
            Dim cod As String = _requestedCod
            Dim data As DdfInfo = Await _withReauth(
                Function() _apiClient.GetDdfAsync(cod, CancellationToken.None, pentruGenerare:=True)).ConfigureAwait(True)
            If data Is Nothing Then Return Nothing
            Dim sb As List(Of SectiuneBRow) = data.SectiuneB.Where(Function(s) s.Idrev = idrev).ToList()
            If Not DdfSectionBInsert.ServerRowsReady(sb) Then
                If _faraCoduriAnuntat.Add(idrev) Then
                    KBotMessage.Show(FindForm(),
                        "Documentul este semnat pe Secțiunea A, dar Secțiunea B a reviziei nu are încă, pe server, " &
                        "codul angajamentului și indicatorii din FOREXE (sau nu are niciun rând)." & vbCrLf & vbCrLf &
                        "Se arată documentul semnat pe A. Secțiunea B se completează după ce trimiterea în FOREXE " &
                        "a salvat codurile.",
                        "Secțiunea B", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                Return Nothing
            End If

            Dim att As List(Of AtasamentRow) = data.Atasamente.Where(Function(a) a.Idrev = idrev).ToList()
            Dim capturi As List(Of String) = Await DdfPdfGenerator.CapturileAsync(att, AddressOf CitesteCapturaAsync).ConfigureAwait(True)
            Dim antet As DdfAntet = If(data.AntetDeLucru(revizie.Iddf), _antet)
            Dim r As DdfSectionBInsert.Rezultat = Await DdfSectionBInsert.InsertAsync(
                signedPath, DdfXmlBuilder.Context.ForDocument(_session, antet), antet, revizie, sb, capturi,
                If(antet?.Program, String.Empty)).ConfigureAwait(True)
            _inserariB(idrev) = New KeyValuePair(Of String, String)(revizie.PdfSha256, r.PdfPath)

            Dim text As String =
                $"Secțiunea B din FOREXE ({r.Rows} rând(uri), codul «{sb(0).CodAngajament}») a fost pusă în documentul " &
                "semnat pe Secțiunea A; semnătura A a rămas neatinsă." & vbCrLf & vbCrLf &
                "Semnați Secțiunea B: la semnare documentul se salvează pe server. Fără semnătură nu se salvează nimic."
            If r.CapturesInDocument < r.Captures Then
                text &= vbCrLf & vbCrLf & $"ATENȚIE: din {r.Captures} capturi FOREXE, în document au intrat {r.CapturesInDocument}."
            End If
            ' Slice 0114-27: the program is critical. A document signed on an older interim carried a placeholder program in
            ' section A; section B has the right one, so the two disagree and the operator must hear it.
            If r.ProgramSectiuneaA.Length > 0 AndAlso Not DdfSectiuneaAReguli.AcelasiProgram(r.ProgramSectiuneaA, r.ProgramSectiuneaB) Then
                text &= vbCrLf & vbCrLf & $"ATENȚIE: Secțiunea A semnată are programul {r.ProgramSectiuneaA}, iar Secțiunea B are " &
                    $"programul {r.ProgramSectiuneaB} (cel al documentului). Programul din Secțiunea A nu se mai poate schimba pe un " &
                    "document semnat; spuneți-mi dacă trebuie refăcută revizia."
            End If
            KBotMessage.Show(FindForm(), text, "Secțiunea B", MessageBoxButtons.OK, MessageBoxIcon.Information)
            OperatorLog.Write("DdfView.SectiuneaBInseratAsync", "Secțiunea B",
                              $"DDF IDREV {idrev}: fișier «{r.PdfPath}»; {r.NotafdNote}", KBotLogLevel.Info)
            Return r.PdfPath
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.SectiuneaBInseratAsync", ex)
            KBotMessage.Show(FindForm(),
                "Secțiunea B nu a putut fi pusă în documentul semnat pe Secțiunea A: " & ex.Message & vbCrLf & vbCrLf &
                "Se arată documentul de pe server, semnat doar pe Secțiunea A.",
                "Secțiunea B", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End Try
    End Function

    ' Is this the section-B document the view built for revision idrev?
    Private Function IsInsertedFile(idrev As Integer, path As String) As Boolean
        Dim facut As KeyValuePair(Of String, String) = Nothing
        Return Not String.IsNullOrEmpty(path) AndAlso _inserariB.TryGetValue(idrev, facut) AndAlso
               String.Equals(facut.Value, path, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>
    ''' Strângerea arborelui (felia 0028, aceeași înțelegere ca în MainForm): arborele e
    ''' <c>Dock = Fill</c> în <c>split.Panel1</c>, deci lățimea NU e a lui — el schimbă starea
    ''' și ne anunță, GAZDA mută splitter-ul. <c>Panel1MinSize</c> păzește TRAGEREA splitter-ului;
    ''' strângerea e o comandă, nu o tragere, deci coborâm paza cât ține starea.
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
            GlobalErrorLog.Write("DdfView.Tree_CollapsedChanged", ex)
        End Try
    End Sub

    ' Distanța splitter-ului adusă în intervalul acceptat de SplitContainer — o vedere îngustă
    ' n-are voie să transforme apăsarea butonului de strângere într-o excepție.
    Private Function ClampSplitter(dorit As Integer) As Integer
        Dim maxim As Integer = split.Width - split.Panel2MinSize - split.SplitterWidth
        If maxim < split.Panel1MinSize Then Return split.Panel1MinSize
        Return Math.Max(split.Panel1MinSize, Math.Min(dorit, maxim))
    End Function

    ' ── Evenimentele urcate de sub-pagini ────────────────────────────────────
    ' Un fișier ales din lista paginii «Fișiere» -> devine calea PDF a contextului, apoi comutăm
    ' pe «Document». NU comutăm pe «Vizualizare» (reconstrucția XFA) — cererea operatorului.
    Private Sub OnFileActivated(sender As Object, pdfPath As String)
        Try
            If String.IsNullOrWhiteSpace(pdfPath) Then Return
            ' Slice 0078 (item 4): the file of a known revision is opened AS that revision, so it
            ' goes through the same server check as a tree click -- never shown unchecked.
            Dim r As RevizieRow = RevizieForPath(pdfPath)
            If r IsNot Nothing Then
                _nodeRows = LiniiFor(r.Idrev)
                _nodeIsRoot = False
                _nodeRevizii = Nothing
                _selectedRevizie = r
                _pdfPathOverride = Nothing
                _overrideIsGenerated = False
                _pdfPathRezolvat = Nothing
                _pdfRezolvatPentruIdrev = 0
                Dim nod As AdvancedTreeControl.TreeItem = Nothing
                If _noduriRevizie.TryGetValue(r.Idrev, nod) Then tree.SelectAndReveal(nod)
                PushToActivePage()
                EnsureSignedPdfAsync(r)
                navSub.SelectedKey = PAGE_PDF
                Return
            End If
            _pdfPathOverride = pdfPath
            _overrideIsGenerated = False
            PushToActivePage()
            navSub.SelectedKey = PAGE_PDF      ' ridică SelectionChanged -> ActivatePage -> îl arată
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.OnFileActivated", ex)
        End Try
    End Sub

    ' «Generează documentul» de pe suprafața „document lipsă" (felia 05). Boundary UI async:
    ' loghează și înghite (NU rearuncă — nu există await care să prindă).
    Private Async Sub OnGenerateRequested(sender As Object, e As EventArgs)
        Try
            If _generating OrElse DirectorMode.IsActive(_session) Then Return   ' DIR1-05: a director never generates
            Dim cod As String = _requestedCod
            Dim revizie As RevizieRow = _selectedRevizie
            If String.IsNullOrWhiteSpace(cod) OrElse revizie Is Nothing OrElse _antet Is Nothing Then Return
            ' Slice 0000-14: a signed document is never generated again (operator, 30.09.2026).
            If EsteSemnata(revizie) Then
                SigningMessages.ShowSignedNeverRegenerated(FindForm())
                Return
            End If

            _generating = True
            Try
                ' Slice 0081-04: the steps (generation data, the revision's rows, XML, XfaWriter
                ' into the work area) moved to DdfPdfGenerator, shared with the send's final PDF.
                ' Slice 0081-02: a revision not sent yet gets the INTERIM document (no section B,
                ' no captures); from the send on, the whole one, captures included (0081-05).
                ' Slice 0124-04: a revision of the signing flow (the server set DeSemnat when it was created) that is not signed on A yet is
                ' generated, and signed on A, by the role the compartment names, on that person's own PC -- and ALWAYS by the accountant, whatever the
                ' compartment (operator, 30.10.2026: «contabilul e rege in fluxul asta»); for anyone else Generate only says so.
                ' Nothing is stored on the server before the signature.
                Dim k_flux As Boolean = revizie.InFluxulKbot AndAlso revizie.Stare = DdfRevisionState.Draft
                If k_flux AndAlso Not EsteAdresatMie(revizie.DeSemnat) Then
                    KBotMessage.Show(FindForm(),
                        $"Documentul este adresat rolului «{revizie.DeSemnat}» (după compartimentul documentului). " &
                        "Îl generează și îl semnează cel care are acest rol, din lista lui de documente de semnat.",
                        "Document de fundamentare", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                Dim mode As DdfPdfMode = If(k_flux, DdfPdfMode.OnlyA,
                                            If(DdfRevisionStates.IsSent(revizie.Stare), DdfPdfMode.Final, DdfPdfMode.Interim))
                Dim generat As DdfPdfGenerator.Rezultat = Await DdfPdfGenerator.GenereazaAsync(
                    Function() _withReauth(Function() _apiClient.GetDdfAsync(cod, CancellationToken.None, pentruGenerare:=True)),
                    AddressOf CitesteCapturaAsync, _session, revizie.Idrev, mode).ConfigureAwait(True)
                ' The target changed meanwhile? Drop it.
                If generat Is Nothing Then Return   ' not signed in: the operator was told
                If Not String.Equals(_requestedCod, cod, StringComparison.Ordinal) Then Return
                Dim pdfPath As String = generat.PdfPath

                ' 6. Fără scriere înapoi în bază și FĂRĂ încărcare pe server: documentul e
                ' nesemnat, iar felia 0041 stochează DOAR semnate (încărcarea vine cu felia de
                ' semnare, 0021). Existența se decide prin probă pe disc: reconstruim contextul
                ' (PdfExists tocmai a trecut din False în True) și îl re-împingem paginii active,
                ' care se re-randează pe calea ei normală. Nicio pagină n-are metodă de
                ' „reîmprospătare" — SetContext e singura. Garda paginii «Document» e pe perechea
                ' (cale, existență) tocmai ca acest salt să forțeze re-încorporarea deși calea a
                ' rămas aceeași.
                _pdfPathOverride = pdfPath
                _overrideIsGenerated = True
                PushToActivePage()
            Finally
                _generating = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.OnGenerateRequested", ex)
            ' The operator must see that the generation FAILED, not just that nothing happened.
            KBotMessage.Show(FindForm(),
                "Documentul nu a putut fi generat." & vbCrLf & vbCrLf & ex.Message,
                "DDF", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0124-04: may the logged-in user generate and sign section A of a document addressed to <paramref name="k_rol"/>? The role itself, a proxy
    ''' for what is the accountant's (the same rule the server applies to its lists), and the ACCOUNTANT always, whatever the role.
    ''' </summary>
    Private Function EsteAdresatMie(k_rol As String) As Boolean
        Dim k_mine As String = If(_session?.Role, String.Empty)
        If String.Equals(k_rol, k_mine, StringComparison.OrdinalIgnoreCase) Then Return True
        If String.Equals(k_mine, "Contabil", StringComparison.OrdinalIgnoreCase) Then Return True
        Return String.Equals(k_mine, "Imputernicit", StringComparison.OrdinalIgnoreCase) AndAlso
               String.Equals(k_rol, "Contabil", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Slice 0081-05: one FOREXE capture's bytes, for the final PDF's Table4. Risky
    ''' boundary (HTTP): logs and rethrows; the generation stops rather than drop a capture.</summary>
    Private Async Function CitesteCapturaAsync(idRevAtt As Integer) As Task(Of Byte())
        Try
            Dim r As PdfDownloadResult = Await _apiClient.GetDdfFisierAsync(idRevAtt, String.Empty, CancellationToken.None).ConfigureAwait(True)
            Return If(r IsNot Nothing AndAlso r.Status = PdfDownloadStatus.Content, r.Bytes, Nothing)
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.CitesteCapturaAsync", ex)
            Throw
        End Try
    End Function

    ' ── Lista de tipărire (slice 0099) ───────────────────────────────────────
    ' A non-leaf node (a month, or «Toate reviziile») shows, on its «Documente» tab, a list of its
    ' revisions with their signatures, print count and the two footer actions. Slice 0101: the nav bar
    ' stays, and the other tabs still show the node's data.
    Private Sub ShowPageSurface()
        printList.Visible = False
        navSub.Visible = True
        pnlPages.Visible = True
    End Sub

    Private Sub ShowListSurface()
        _genData = Nothing
        printList.SetItems(BuildPrintItems(_nodeRevizii))
        pnlPages.Visible = False
        printList.Visible = True
    End Sub

    Private Function BuildPrintItems(revizii As List(Of RevizieRow)) As List(Of PrintListItem)
        Dim items As New List(Of PrintListItem)()
        If revizii Is Nothing Then Return items
        For Each r As RevizieRow In revizii
            Dim rev As RevizieRow = r
            Dim item As New PrintListItem(PrintedDocumentKind.Ddf, rev.Idrev) With {
                .Label = $"Revizia {rev.NumarRev} · {rev.EtichetaRevizie}",
                .Signatures = rev.Semnatura,
                .SignedAt = If(rev.ArePdfSemnat, rev.PdfDataModif, Nothing),
                .PrintCount = rev.PrintCount
            }
            item.ObtainPdfAsync = Function() ObtainPrintPdfAsync(rev)
            item.CountChanged = Sub(n As Integer) rev.PrintCount = n
            items.Add(item)
        Next
        Return items
    End Function

    ''' <summary>
    ''' The PDF of one revision for the print list, without showing it: the signed copy through the
    ''' local cache (checked against the server, like a click on the leaf), or -- for an unsigned
    ''' revision -- the document generated into the work area, the way the «Generează» button does.
    ''' Risky boundary (HTTP, disk, XfaWriter): logs and re-throws.
    ''' </summary>
    Private Async Function ObtainPrintPdfAsync(rev As RevizieRow) As Task(Of String)
        Try
            Dim antet As DdfAntet = _antet
            Dim cod As String = _requestedCod
            If antet Is Nothing OrElse String.IsNullOrWhiteSpace(cod) Then
                Throw New InvalidOperationException("Angajamentul nu mai este încărcat.")
            End If

            If rev.ArePdfSemnat Then
                Dim idrev As Integer = rev.Idrev
                Dim cachePath As String = DdfPdfLocator.ExpectedPath(KBotPaths.Current.DdfPdfRoot, antet, rev.NumarRev)
                Dim rezultat As PdfCacheResult = Await PdfCache.EnsureAsync(
                    cachePath, rev.PdfSha256,
                    Function(shaLocal) _apiClient.DownloadDdfPdfAsync(idrev, shaLocal, CancellationToken.None)).ConfigureAwait(True)
                Select Case rezultat.Status
                    Case PdfCacheStatus.Gata : Return rezultat.Cale
                    Case PdfCacheStatus.Eroare : Throw New InvalidOperationException(rezultat.Mesaj)
                    ' Nesemnat: the row vanished meanwhile -> made like an unsigned one, below.
                End Select
            End If

            If DirectorMode.IsActive(_session) Then Throw New InvalidOperationException(DirectorMode.NoDocumentMessage)   ' DIR1-05
            Dim mode As DdfPdfMode = If(DdfRevisionStates.IsSent(rev.Stare), DdfPdfMode.Final, DdfPdfMode.Interim)
            Dim generat As DdfPdfGenerator.Rezultat = Await DdfPdfGenerator.GenereazaAsync(
                Function() GenerationDataAsync(cod), AddressOf CitesteCapturaAsync, _session, rev.Idrev, mode).ConfigureAwait(True)
            Return generat?.PdfPath
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.ObtainPrintPdfAsync", ex)
            Throw
        End Try
    End Function

    ' One read of the generation data (attachments included) for the whole batch.
    Private Function GenerationDataAsync(cod As String) As Task(Of DdfInfo)
        If _genData Is Nothing OrElse _genData.IsFaulted OrElse _genData.IsCanceled OrElse
           Not String.Equals(_genDataCod, cod, StringComparison.Ordinal) Then
            _genDataCod = cod
            _genData = _withReauth(Function() _apiClient.GetDdfAsync(cod, CancellationToken.None, pentruGenerare:=True))
        End If
        Return _genData
    End Function

    ' ── Stare goală / conținut ───────────────────────────────────────────────
    Private Sub ClearAll()
        _requestedCod = Nothing
        _revizii = Nothing
        _liniiByRev = Nothing
        _antet = Nothing
        _nodeRows = Nothing
        _nodeIsRoot = False
        _nodeRevizii = Nothing
        _selectedRevizie = Nothing
        _pdfPathOverride = Nothing
        _overrideIsGenerated = False
        _pdfPathRezolvat = Nothing
        _pdfRezolvatPentruIdrev = 0
        tree.Clear()
        ' Contextul devine Nothing -> pagina activă își arată starea goală.
        PushToActivePage()
    End Sub

    ' ── Semnare (slice 0078) ──────────────────────────────────────────────────
    ''' <summary>
    ''' The signing session for the document about to be shown: kept when it is the same revision
    ''' and file, replaced otherwise, Nothing when the context has no single revision document
    ''' (a month root, a file picked from the list that belongs to no revision).
    ''' </summary>
    Private Function EnsureSigning(pdfPath As String, exists As Boolean) As PdfSigningSession
        Dim r As RevizieRow = _selectedRevizie
        Dim wanted As Boolean = exists AndAlso Not _nodeIsRoot AndAlso r IsNot Nothing AndAlso _antet IsNot Nothing AndAlso
                                (String.IsNullOrEmpty(_pdfPathOverride) OrElse _overrideIsGenerated)
        If Not wanted Then
            EndSigning()
            Return Nothing
        End If
        ' A kept copy on screen started from ITS precedent, not from the server's current sha.
        Dim serverSha As String = r.PdfSha256
        Dim pending As PendingPdfUpload = PendingPdfUploads.TryGet(PdfDocKind.Ddf, r.Idrev, PendingPdfUploads.UnitOf(_apiClient))
        If pending IsNot Nothing AndAlso String.Equals(pending.PdfPath, pdfPath, StringComparison.OrdinalIgnoreCase) Then
            serverSha = If(pending.ShaPrecedent = ApiClient.ShaFaraRand, String.Empty, pending.ShaPrecedent)
        End If
        ' Slice 0078-04: kept only while the server version is the one it started from.
        If _signing IsNot Nothing AndAlso _signing.Matches(PdfDocKind.Ddf, r.Idrev, pdfPath, serverSha) Then Return _signing

        EndSigning()
        Dim cachePath As String = DdfPdfLocator.ExpectedPath(KBotPaths.Current.DdfPdfRoot, _antet, r.NumarRev)
        _signing = New PdfSigningSession(PdfDocKind.Ddf, r.Idrev, pdfPath, cachePath, serverSha, _apiClient)
        If DirectorMode.IsActive(_session) Then _signing.AllowedNewRoles = DirectorMode.SigningRoles
        _signing.ReopenFromTree = Not ArboreAscuns   ' slice ADB0-05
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
            GlobalErrorLog.Write("DdfView.EndSigning", ex)
        End Try
    End Sub

    ' UI thread (the session posts back to it). UI boundary: log and swallow.
    Private Sub OnSigningCompleted(session As PdfSigningSession, outcome As PdfSigningOutcome)
        Try
            If outcome Is Nothing Then Return
            Dim r As RevizieRow = _revizii?.FirstOrDefault(Function(x) x.Idrev = session.Id)
            Select Case outcome.Status
                Case PdfSigningStatus.Uploaded
                    If r IsNot Nothing Then
                        r.PdfSha256 = outcome.NewSha
                        r.Semnatura = outcome.Semnatura
                    End If
                    ' Slice ADB0-05: without the tree (the director's list) there is nothing to reopen from.
                    SigningMessages.ShowOutcome(FindForm(), outcome, k_reopenFromTree:=Not ArboreAscuns)
                    ' Slice 0078-06: B signed on the document built from the A-signed one -> the
                    ' shell decides whether the revision now has its final PDF (stage 3).
                    If r IsNot Nothing AndAlso r.StareTrimitere = DdfSendStage.SentInProgress AndAlso
                       IsInsertedFile(r.Idrev, session.DisplayedPath) AndAlso
                       DdfRevisionStates.HasRole(outcome.Semnatura, DdfRevisionStates.RoleB) Then
                        CereComanda(New DdfComanda(DdfActiune.FinalizeazaPdf, _requestedCod, r))
                    End If
                Case PdfSigningStatus.Conflict
                    SigningMessages.ShowOutcome(FindForm(), outcome)
                    ' Reload: the list brings the server's current sha, the reselect path downloads it.
                    If r IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(_requestedCod) Then
                        _idrevDeReselectat = r.Idrev
                        LoadAsync(_requestedCod)
                    End If
                Case PdfSigningStatus.Refused
                    SigningMessages.ShowOutcome(FindForm(), outcome)
                    RestoreAfterRefusalAsync(session)
                Case Else
                    SigningMessages.ShowOutcome(FindForm(), outcome, k_reopenFromTree:=Not ArboreAscuns)
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.OnSigningCompleted", ex)
        End Try
    End Sub

    ' Slice DIR1-03: after a refused signature the document goes back to the server's, by itself: the signing session ends, Adobe
    ' lets the document go, the local copies are deleted and the revision is loaded again (the original is downloaded).
    ' UI boundary (async Sub): log and swallow.
    Private Async Sub RestoreAfterRefusalAsync(k_session As PdfSigningSession)
        Try
            Dim k_cod As String = _requestedCod
            Dim k_idrev As Integer = k_session.Id
            EndSigning()
            ReleaseDocument()
            Await SigningRestore.DeleteLocalCopiesAsync(k_session).ConfigureAwait(True)
            If IsDisposed OrElse String.IsNullOrWhiteSpace(k_cod) Then Return
            _idrevDeReselectat = k_idrev
            LoadAsync(k_cod)
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.RestoreAfterRefusalAsync", ex)
        End Try
    End Sub

    ''' <summary>The revision whose canonical cache file is <paramref name="pdfPath"/>, or Nothing.</summary>
    Private Function RevizieForPath(pdfPath As String) As RevizieRow
        If _revizii Is Nothing OrElse _antet Is Nothing Then Return Nothing
        Dim full As String = IO.Path.GetFullPath(pdfPath)
        For Each r As RevizieRow In _revizii
            Dim expected As String = DdfPdfLocator.ExpectedPath(KBotPaths.Current.DdfPdfRoot, _antet, r.NumarRev)
            If Not String.IsNullOrEmpty(expected) AndAlso
               String.Equals(IO.Path.GetFullPath(expected), full, StringComparison.OrdinalIgnoreCase) Then Return r
        Next
        Return Nothing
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

    ' Cheia de lună = an*100 + lună din DataRev (0 dacă lipsește). Ordonabilă cronologic.
    Private Shared Function MonthKeyOf(value As Date?) As Integer
        If Not value.HasValue Then Return 0
        Return value.Value.Year * 100 + value.Value.Month
    End Function

    ' Cheia de nod a rădăcinii: «LA_{yyyy}_{M}» (planul §5). Fără dată -> «LA_0_0».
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

    ' Numele lunii în română (Ianuarie…), cu prima literă mare (ca în Plăți/Recepții/Rezervări).
    Private Shared Function MonthLabel(month As Integer) As String
        If month < 1 OrElse month > 12 Then Return CStr(month)
        Dim name As String = _roCulture.DateTimeFormat.GetMonthName(month)
        If String.IsNullOrEmpty(name) Then Return CStr(month)
        Return Char.ToUpper(name(0), _roCulture) & name.Substring(1)
    End Function

    ''' <summary>
    ''' Starea vizuală a unei revizii, dată de SEMNUL TOTALULUI: pozitiv → sus, negativ → jos,
    ''' exact zero → neutru. Aceeași axă ca la Rezervări (mărire ▲ / micșorare ▼) și aceeași cu
    ''' a culorii rândului, care e deja roșu când totalul e negativ.
    '''
    ''' <para>ÎNAINTE se citea starea de încărcare (<c>Incarcat</c> → sus, altfel <c>Preluat</c>
    ''' → jos), portare literală din <c>frmFX_MAIN_DDF.Show_Revizii</c>. E o axă DIFERITĂ de
    ''' semn, și în practică arăta ▼ pe aproape tot, fiindcă reviziile sunt de regulă preluate.
    ''' Dacă starea de încărcare trebuie să se vadă din nou, are nevoie de propriul semn vizual
    ''' (o iconiță în dreapta, îngroșare), nu de săgeata care înseamnă acum semnul sumei.</para>
    ''' </summary>
    Private Shared Function StareOf(r As RevizieRow) As DdfIcons.Stare
        If r Is Nothing Then Return DdfIcons.Stare.Neutru
        If r.TotalRevizie > 0 Then Return DdfIcons.Stare.Sus
        If r.TotalRevizie < 0 Then Return DdfIcons.Stare.Jos
        Return DdfIcons.Stare.Neutru
    End Function

    ''' <summary>
    ''' Iconița stării unei revizii. ÎNTÂI din «image_list» (pozele alese de operator în
    ''' designer), și abia dacă lista n-are cheia respectivă se cade înapoi pe formele GDI din
    ''' <see cref="DdfIcons"/>, colorate din paletă (sus=succes, jos=accent, neutru=estompat).
    ''' Felia 0033 §12: aceeași regulă listă-întâi ca în <c>RezervariView.TipIconOf</c>.
    ''' </summary>
    Private Function IconFor(stare As DdfIcons.Stare, palette As ThemePalette) As Image
        Dim cheie As String
        Select Case stare
            Case DdfIcons.Stare.Sus : cheie = ICO_SUS
            Case DdfIcons.Stare.Jos : cheie = ICO_JOS
            Case Else : cheie = ICO_NEUTRU
        End Select

        Dim dinLista As Image = tree.NodeImage(cheie)
        If dinLista IsNot Nothing Then Return dinLista

        ' Fallback GDI (se re-tintează pe paletă; imaginile din listă sunt fixe).
        If palette Is Nothing Then Return Nothing
        Dim color As Color
        Select Case stare
            Case DdfIcons.Stare.Sus : color = palette.SuccessColor
            Case DdfIcons.Stare.Jos : color = palette.AccentColor
            Case Else : color = palette.TextDimColor
        End Select
        Return DdfIcons.StatusIcon(stare, color, tree.LeftIconSize.Width)
    End Function

    ''' <summary>
    ''' Slice 0081-01: the right-hand state marker of a revision. List first, like
    ''' <see cref="IconFor"/>: a picture under «stare_&lt;state&gt;» in «image_list» (for example
    ''' «stare_signeda») wins; otherwise the GDI shape from <see cref="DdfIcons.StateIcon"/>,
    ''' coloured from the palette.
    ''' </summary>
    Private Function StateIconFor(stare As DdfRevisionState, palette As ThemePalette) As Image
        Dim dinLista As Image = tree.NodeImage("stare_" & stare.ToString().ToLowerInvariant())
        If dinLista IsNot Nothing Then Return dinLista
        If palette Is Nothing Then Return Nothing

        Dim color As Color
        Select Case stare
            Case DdfRevisionState.Draft : color = palette.TextDimColor
            Case DdfRevisionState.SignedA, DdfRevisionState.SignedAB : color = palette.AccentColor
            Case DdfRevisionState.SendInterrupted : color = palette.ErrorColor
            Case DdfRevisionState.SentInProgress, DdfRevisionState.FinalToSign : color = palette.WarningColor
            Case DdfRevisionState.Approved : color = palette.SuccessColor
            Case Else
                Throw New ArgumentOutOfRangeException(NameOf(stare), stare, "Stare de revizie necunoscută.")
        End Select
        Return DdfIcons.StateIcon(stare, color, tree.RightIconSize.Width)
    End Function

    ''' <summary>
    ''' Iconița folderului de lună pentru cheia dată («folder_closed» / «folder_open»), cu
    ''' aceeași regulă listă-întâi ca <see cref="IconFor"/>.
    ''' </summary>
    Private Function LunaIcon(cheie As String, palette As ThemePalette) As Image
        Dim dinLista As Image = tree.NodeImage(cheie)
        If dinLista IsNot Nothing Then Return dinLista
        If palette Is Nothing Then Return Nothing
        Return DdfIcons.LunaIcon(palette.TextDimColor, tree.LeftIconSize.Width)
    End Function

    Private Shared Function TryGetPalette() As ThemePalette
        ' Headless (teste) sau înainte de inițializarea temei: ThemeManager.Current poate fi
        ' Nothing. Atunci arborele se construiește fără iconițe/culori (structura e aceeași),
        ' iar ApplyTheme reconstruiește când tema devine disponibilă.
        Dim current As ThemeScheme = ThemeManager.Current
        Return current?.Palette
    End Function

    ''' <summary>
    ''' Reaplică schema pe ce a rămas la vedere după felia 0032 — arborele, splitter-ul, gazda
    ''' paginilor și starea goală — apoi CASCADEAZĂ spre sub-paginile deja create (fiecare își
    ''' temează singură conținutul). Paginile necreate n-au nevoie: primesc tema la activare,
    ''' prin <c>ThemeManager.Apply</c>. Reconstruiește arborele dacă are date, ca iconițele să se
    ''' re-tinteze.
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

            For Each page As IDdfPage In _pages.Values
                Dim themed As IThemedControl = TryCast(page, IThemedControl)
                themed?.ApplyTheme(scheme)
            Next

            ' Re-tintarea iconițelor pe noua paletă. Arborele se reconstruiește, deci selecția
            ' se pierde — paginile rămân cum sunt până la următorul click pe un nod.
            If _revizii IsNot Nothing AndAlso _revizii.Count > 0 Then
                BuildTree(_revizii)
            End If
        Catch ex As Exception
            ' Boundary UI (cascada de temă): logăm și înghițim.
            GlobalErrorLog.Write("DdfView.ApplyTheme", ex)
        End Try
    End Sub


    ' ══════════════════════════════════════════════════════════════════════════════════
    ' THE WRITE COMMANDS (slice 0051)
    '
    ' The read path above is untouched. This is the only thing the write slice added to the
    ' view: a context menu on the tree, plus a reload after each command.
    ' ══════════════════════════════════════════════════════════════════════════════════

    Private Const MENIU_MODIFICA As String = "modifica"
    Private Const MENIU_STERGE_REVIZIE As String = "sterge-revizie"
    Private Const MENIU_STERGE_DOC As String = "sterge-document"
    Private Const MENIU_STERGE_LUNA As String = "sterge-luna"
    Private Const MENIU_TRIMITE As String = "trimite"
    ' Slice 0097: the whole document, from the «Toate reviziile» root.
    Private Const MENIU_STERGE_TOATE As String = "sterge-toate"
    ' Slice 0097: the key of the «Toate reviziile» root. Never parses as a month.
    Private Const KEY_TOATE As String = "all"

    ''' <summary>Which revision the next tree build should land on; 0 = leave the selection
    ''' where the build puts it.</summary>
    Private _idrevDeReselectat As Integer

    ''' <summary>The leaf node of each revision, filled by the tree build. Only used to put
    ''' the selection back after a reload.</summary>
    Private ReadOnly _noduriRevizie As New Dictionary(Of Integer, AdvancedTreeControl.TreeItem)()

    ''' <summary>
    ''' The tree's context menu. What it offers depends on WHICH LEVEL was clicked: a month
    ''' root can only have its whole month deleted; a revision leaf can be edited, deleted, or
    ''' have its whole document deleted.
    '''
    ''' <para>There is deliberately NO «Adauga» entry. The two add commands are triggered from
    ''' the RESERVATIONS tree instead -- the "+" icon on a reservation leaf -- which is where
    ''' Access triggered them (<c>fxRezervari_AdaugaRevizie</c>). One trigger, in one
    ''' place.</para>
    ''' </summary>
    Private Sub AratatMeniulContextual(nod As AdvancedTreeControl.TreeItem, payload As DdfNodeRows)
        If String.IsNullOrWhiteSpace(_requestedCod) Then Return
        If payload Is Nothing Then Return

        Dim intrari As New List(Of CustomPopupItem)()
        If payload.IsRoot Then
            If payload.Revizii.Count > 0 AndAlso payload.Revizii.All(AddressOf PoateFiStearsa) Then
                If payload.IsAll Then
                    intrari.Add(New CustomPopupItem(MENIU_STERGE_TOATE, "Șterge &documentul (TOATE reviziile)"))
                Else
                    intrari.Add(New CustomPopupItem(MENIU_STERGE_LUNA, "Șterge &TOATE reviziile lunii"))
                End If
            End If
        Else
            If DdfRevisionStates.CanSend(payload.Revizie, AppSettings.Current.ForexeAllowUnsignedOperations) Then
                Dim eticheta As String = If(payload.Revizie.Stare = DdfRevisionState.SendInterrupted,
                                            "&Reia trimiterea în FOREXE", "&Trimite în FOREXE")
                intrari.Add(New CustomPopupItem(MENIU_TRIMITE, eticheta))
            End If
            If payload.Revizie IsNot Nothing AndAlso PoateFiStearsa(payload.Revizie) Then
                intrari.Add(New CustomPopupItem(MENIU_MODIFICA, "&Modifică revizia"))
                intrari.Add(New CustomPopupItem(MENIU_STERGE_REVIZIE, "Șter&ge revizia"))
                If _revizii IsNot Nothing AndAlso
                   _revizii.All(Function(r) r.Iddf <> payload.Revizie.Iddf OrElse r.StareTrimitere = DdfSendStage.NotSent) Then
                    intrari.Add(New CustomPopupItem(MENIU_STERGE_DOC, "Șterge &documentul"))
                End If
            End If
        End If
        If intrari.Count = 0 Then Return

        Dim cheieNod As String = If(nod Is Nothing, String.Empty, nod.Key)
        Dim revizie As RevizieRow = payload.Revizie
        Dim revizii As List(Of RevizieRow) = payload.Revizii
        Dim meniu As New CustomPopup(intrari)
        AddHandler meniu.ItemClicked,
            Sub(s As Object, ev As CustomPopupItemEventArgs)
                AplicaComandaDeMeniu(ev.Item.Key, revizie, cheieNod, revizii)
            End Sub
        meniu.ShowAtCursor(tree)
    End Sub

    Private Shared Function PoateFiStearsa(revizie As RevizieRow) As Boolean
        Return revizie.StareTrimitere = DdfSendStage.NotSent AndAlso Not EsteSemnata(revizie)
    End Function

    ''' <summary>
    ''' At least one signature on the revision (slice 0097): the roles written by the signing
    ''' upload, or a signed PDF stored on the server.
    ''' </summary>
    Friend Shared Function EsteSemnata(r As RevizieRow) As Boolean
        If r Is Nothing Then Return False
        Return Not String.IsNullOrWhiteSpace(r.Semnatura) OrElse r.ArePdfSemnat
    End Function

    Private Sub AplicaComandaDeMeniu(cheie As String, revizie As RevizieRow, cheieNod As String,
                                     revizii As List(Of RevizieRow))
        Try
            Select Case cheie
                Case MENIU_STERGE_TOATE
                    CereComanda(DdfComanda.Toate(_requestedCod, IddfCurent(), revizii))
                Case MENIU_TRIMITE
                    CereComanda(New DdfComanda(DdfActiune.Trimite, _requestedCod, revizie))
                Case MENIU_MODIFICA
                    CereComanda(New DdfComanda(DdfActiune.Modifica, _requestedCod, revizie))
                Case MENIU_STERGE_REVIZIE
                    CereComanda(New DdfComanda(DdfActiune.StergeRevizie, _requestedCod, revizie))
                Case MENIU_STERGE_DOC
                    CereComanda(New DdfComanda(DdfActiune.Sterge, _requestedCod, revizie))
                Case MENIU_STERGE_LUNA
                    Dim an As Integer, luna As Integer
                    If Not CitesteLunaDinCheie(cheieNod, an, luna) Then
                        KBotMessage.Show(Me, "Nu pot determina luna nodului selectat.", "K-BOT",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    CereComanda(DdfComanda.PeLuna(_requestedCod, IddfCurent(), an, luna))
                Case Else
                    ' No silent no-ops: an unknown key is a programming defect.
                    Throw New ArgumentException($"Comandă de meniu necunoscută: {cheie}", NameOf(cheie))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.AplicaComandaDeMeniu", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The month behind a root node's key. The key is «LA_{yyyy}_{M}», written by
    ''' <c>MonthKeyText</c>, so it is parsed rather than guessed -- and a key that does not
    ''' parse returns False instead of a silent zero, which would delete the wrong month.
    ''' </summary>
    Private Shared Function CitesteLunaDinCheie(cheie As String, ByRef an As Integer,
                                                ByRef luna As Integer) As Boolean
        an = 0
        luna = 0
        If String.IsNullOrWhiteSpace(cheie) OrElse Not cheie.StartsWith("LA_", StringComparison.Ordinal) Then
            Return False
        End If
        Dim parti As String() = cheie.Substring(3).Split("_"c)
        If parti.Length <> 2 Then Return False
        If Not Integer.TryParse(parti(0), NumberStyles.Integer, CultureInfo.InvariantCulture, an) Then Return False
        If Not Integer.TryParse(parti(1), NumberStyles.Integer, CultureInfo.InvariantCulture, luna) Then Return False
        Return an > 0 AndAlso luna >= 1 AndAlso luna <= 12
    End Function

    ''' <summary>
    ''' The document key of the angajament currently loaded. Every revision of one angajament
    ''' belongs to the same document, so the first one that carries a key answers for all --
    ''' and a month root, which carries no revision of its own, needs exactly that.
    ''' </summary>
    Private Function IddfCurent() As Integer
        If _revizii Is Nothing Then Return 0
        For Each r As RevizieRow In _revizii
            If r.Iddf > 0 Then Return r.Iddf
        Next
        Return 0
    End Function

    ''' <summary>Sends the command to the shell. With no action bound (the tests, or a host
    ''' that does not supply one) the operator is told -- it is not swallowed.</summary>
    Private Sub CereComanda(comanda As DdfComanda)
        If _executaComanda Is Nothing Then
            KBotMessage.Show(Me, "Editorul de documente de fundamentare nu este disponibil în acest context.",
                            "K-BOT", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        _executaComanda(comanda)
    End Sub

    ''' <summary>
    ''' Shows ONE revision of the angajament: the context and the revision to land on go in together, so there is a single load
    ''' (a context load followed by <see cref="Reincarca"/> started two, and the one without a revision won, leaving the «Toate
    ''' reviziile» node on screen).
    ''' </summary>
    Public Sub ArataRevizia(k_info As AngajamentTreeInfo, k_idrev As Integer)
        Try
            _idrevDeReselectat = k_idrev
            SetContext(k_info)
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.ArataRevizia", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Reloads the angajament after a write command and, when asked, remembers which revision
    ''' to land on. Goes through the existing <c>SetContext</c> path, so the reload is the same
    ''' one a normal selection performs -- there is no second loading route to keep in step.
    ''' </summary>
    Public Sub Reincarca(Optional idrevDeSelectat As Integer = 0)
        Try
            Dim cod As String = _requestedCod
            If String.IsNullOrWhiteSpace(cod) Then Return
            _idrevDeReselectat = idrevDeSelectat
            ShowEmpty("Se încarcă documentul de fundamentare…")
            LoadAsync(cod)
        Catch ex As Exception
            GlobalErrorLog.Write("DdfView.Reincarca", ex)
        End Try
    End Sub

End Class

''' <summary>
''' Ce acoperă un nod din arborele DDF: liniile de secțiune A pe care le arată pagina «Valori»,
''' dacă nodul e o rădăcină de lună (o lună nu are UN singur document) și — pentru frunze —
''' revizia însăși, din care se compune calea PDF-ului. POCO -&gt; fără Try/Catch.
''' </summary>
Friend NotInheritable Class DdfNodeRows
    Public ReadOnly Property Linii As List(Of LinieSaRow)
    Public ReadOnly Property IsRoot As Boolean
    ''' <summary>Revizia frunzei; Nothing pe o rădăcină de lună.</summary>
    Public ReadOnly Property Revizie As RevizieRow
    ''' <summary>Slice 0097: the revisions under a month / the «Toate» root (what a delete of
    ''' the node takes, checked for signatures); empty on a leaf.</summary>
    Public ReadOnly Property Revizii As List(Of RevizieRow)
    ''' <summary>Slice 0097: the «Toate reviziile» root.</summary>
    Public ReadOnly Property IsAll As Boolean

    Public Sub New(linii As List(Of LinieSaRow), isRoot As Boolean, Optional revizie As RevizieRow = Nothing,
                   Optional revizii As List(Of RevizieRow) = Nothing, Optional isAll As Boolean = False)
        Me.Linii = If(linii, New List(Of LinieSaRow)())
        Me.IsRoot = isRoot
        Me.Revizie = revizie
        Me.Revizii = If(revizii, New List(Of RevizieRow)())
        Me.IsAll = isAll
    End Sub
End Class
