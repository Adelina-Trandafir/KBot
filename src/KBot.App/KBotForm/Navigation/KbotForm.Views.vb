Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' The left navigation of the shell (slice 0086 split out of KbotForm.vb): lazy creation of
''' the views, switching between them, and the Are* gate that decides which entries show.
''' </summary>
Partial Public Class KbotForm

    ' Slice 0097-02: «Creeaza angajament in FOREXE» is in force -- no selection, only the browser.
    Private _formularNouActiv As Boolean

    ' The page that stands in when no entry of the navigation is selected (the director's shell, before an angajament with a
    ' document is picked). It is not an entry of the navigation: nothing is highlighted while it shows.
    Private Const EmptyViewKey As String = "gol"

    ''' <summary>The shell of a director (DirectorMode): only DDF, ORD and the CAB notes, and no FOREXE.</summary>
    Private ReadOnly Property ModDirector As Boolean
        Get
            Return DirectorMode.IsActive(_session)
        End Get
    End Property

    Private Sub NavViews_SelectionChanged(key As String) Handles navViews.SelectionChanged
        Try
            If String.IsNullOrEmpty(key) Then
                ActivateView(EmptyViewKey)
                Return
            End If
            ActivateView(key)
            NoteViewOpened(key)   ' KbotForm.Machete.vb: the history of the opened machete
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.navViews_SelectionChanged", ex)
        End Try
    End Sub

    ' Creates the view on first activation (lazy), shows it and pushes the current context to it.
    Private Sub ActivateView(key As String)
        Try
            Dim view As IAngajamentView = Nothing
            If Not _state.Views.TryGetValue(key, view) Then
                view = CreateView(key)
                ' Slice 0114-15: a view with buttons in the ribbon tells the window when they change.
                Dim k_ribbonView As IViewRibbon = TryCast(view, IViewRibbon)
                If k_ribbonView IsNot Nothing Then AddHandler k_ribbonView.RibbonStateChanged, AddressOf SumarPartnersAvailabilityChanged
                Dim ctrl As System.Windows.Forms.Control = DirectCast(view, System.Windows.Forms.Control)
                ctrl.Dock = DockStyle.Fill
                ctrl.Visible = False
                viewHost.Controls.Add(ctrl)
                ThemeManager.Apply(ctrl)
                _state.Views(key) = view
            End If

            Dim previous As IAngajamentView = _state.ActiveView
            _state.ActiveView = view
            DirectCast(view, System.Windows.Forms.Control).Visible = True
            If previous IsNot Nothing AndAlso Not ReferenceEquals(previous, view) Then
                DirectCast(previous, System.Windows.Forms.Control).Visible = False
                ' Slice 0078-15: the view put away lets its document go (local signed copy deleted); it is fetched
                ' again, sum checked, when the view comes back and gets the context below.
                ' Deactivated with the deletion (ReaderHostPreview.LocalCopyDeleteEnabled), kept in the code.
                If ReaderHostPreview.LocalCopyDeleteEnabled Then TryCast(previous, IReleasesDocument)?.ReleaseDocument()
            End If
            ' Only the ACTIVE view gets the context; the others get it when activated.
            view.SetContext(_state.CurrentInfo)
            RaiseEvent ActiveViewChanged(Me, EventArgs.Empty)   ' the ribbon's page buttons follow (AvacontMain)
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.ActivateView", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Raised when another view of the left navigation became the active one, or the active view changed what
    ''' the ribbon offers for it (slice 0084-04).</summary>
    Friend Event ActiveViewChanged As EventHandler

    ''' <summary>The key of the view on screen in the shell («sumar», «rezervari», ...); empty when none yet.</summary>
    Friend ReadOnly Property ActiveViewKey As String
        Get
            Return If(_state.ActiveView Is Nothing, String.Empty, _state.ActiveView.ViewKey)
        End Get
    End Property

    ''' <summary>
    ''' Slice 0113-01: the main window is about to put the shell away (another page or a modal window takes the work area): the
    ''' view on screen moves to a tab without a PDF and lets its document go, so Adobe is closed while nobody looks at it.
    ''' The navigation bars stay shown. Views that hold no document do nothing.
    ''' </summary>
    Friend Sub PutAway()
        Try
            TryCast(_state.ActiveView, IPutAway)?.PutAway()
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.PutAway", ex)
            Throw
        End Try
    End Sub

    ''' <summary>True when the «Sumar» view is on screen and its angajament has a DDF to associate partners with.</summary>
    Friend ReadOnly Property CanAssociatePartners As Boolean
        Get
            Dim k_sumar As SumarView = TryCast(_state.ActiveView, SumarView)
            Return k_sumar IsNot Nothing AndAlso k_sumar.CanAssociatePartners
        End Get
    End Property

    ''' <summary>The view on screen when it has buttons in the ribbon's view group (slice 0114-15); Nothing otherwise.</summary>
    Friend ReadOnly Property ActiveViewRibbon As IViewRibbon
        Get
            Return TryCast(_state.ActiveView, IViewRibbon)
        End Get
    End Property

    ''' <summary>A press on a button of the ribbon's view group: the view on screen does what the button stands for.</summary>
    Friend Sub RunViewRibbonButton(k_key As String)
        ActiveViewRibbon?.RunRibbonButton(k_key)
    End Sub

    ''' <summary>Slice 0097-15: True when the «Sumar» view is on screen and shows the LIST of the active angajamente (no angajament selected): the ribbon then offers the manual download, not «Asociaza parteneri».</summary>
    Friend ReadOnly Property SumarShowsOverview As Boolean
        Get
            Dim k_sumar As SumarView = TryCast(_state.ActiveView, SumarView)
            Return k_sumar IsNot Nothing AndAlso k_sumar.OverviewShown
        End Get
    End Property

    ''' <summary>The ribbon's «Asociaza parteneri»: opens the popup of the «Sumar» view on screen.</summary>
    Friend Sub OpenSumarPartners()
        TryCast(_state.ActiveView, SumarView)?.OpenPartnersWindow()
    End Sub

    Private Sub SumarPartnersAvailabilityChanged(sender As Object, e As EventArgs)
        If ReferenceEquals(sender, _state.ActiveView) Then RaiseEvent ActiveViewChanged(Me, EventArgs.Empty)
    End Sub

    Private Function CreateView(key As String) As IAngajamentView
        Try
            Select Case key
                ' The first real view (slice 0011). It gets the API client + the shell's 401
                ' net, so the re-login policy stays in one place.
                ' Slice 0084-02: plus the 401 net of the «Asociaza parteneri» window.
                ' Slice 0084-04: the «Asociaza parteneri» button is in the ribbon; the view tells the shell (and the
                ' ribbon through it) when the angajament on screen can be associated.
                Case "sumar"
                    Dim k_sumar As New SumarView(_apiClient, Function(op) WithReauth(Of SumarInfo)(op),
                                                 New SumarPartnersReauth(
                                                     Function(op) WithReauth(Of List(Of DdfPartener))(op),
                                                     Function(op) WithReauth(Of DdfParteneriAsociati)(op)))
                    AddHandler k_sumar.PartnersAvailabilityChanged, AddressOf SumarPartnersAvailabilityChanged
                    ' Slice 0097-15: with no angajament selected this view shows the list of the active angajamente (newest version, no tree).
                    k_sumar.Overview.Bind(SumarApi(), AddressOf SincronizeazaDinSumarAsync, AddressOf DescarcaSumarAngajamenteAsync, AddressOf SelecteazaDinSumar)
                    k_sumar.Overview.SetSursa(_session.SourceFilter)
                    Return k_sumar
                Case "indicatori" : Return New PlaceholderView(key, "Indicatori")
                Case "istoric" : Return New IstoricView(_apiClient, Function(op) WithReauth(Of IstoricInfo)(op))
                Case "revizii" : Return New PlaceholderView(key, "Revizii")
                ' The "+" icon on the reservations tree asks for a DDF on that reservation --
                ' Access: fxRezervari_AdaugaRevizie in frmFX_MAIN. It goes through the SAME
                ' ExecutaComandaDdf as DdfView: one re-login policy, one place where the editor
                ' opens.
                ' Slice 0081-02: the footer LEFT icon (the DDF sending actions) reads the DDF
                ' through the same 401 net and hands the chosen option back here.
                Case "rezervari" : Return New RezervariView(_apiClient, Function(op) WithReauth(Of RezervariInfo)(op),
                                                            AddressOf ExecutaComandaDdf,
                                                            AddressOf ReparaRezervari,
                                                            Function(c) WithReauth(Of DdfInfo)(
                                                                Function() _apiClient.GetDdfAsync(c, CancellationToken.None)),
                                                            AddressOf ExecutaMeniulRezervari)
                Case "partener" : Return New PlaceholderView(key, "Partener")
                Case "receptii" : Return New ReceptiiView(_apiClient, Function(op) WithReauth(Of ReceptiiInfo)(op),
                                                         AddressOf DeschideLegaturileReceptiilor,
                                                         AddressOf _ingest.RefreshReceptii,
                                                         AddressOf RebuildReceptiiFromIstoric)
                ' The "+" on the payments tree asks for the day's ordonantare / the month's
                ' batch -- Access: fxPlati_AdaugareOrdonantare / fxPlati_AdaugareOrdonantari in
                ' frmFX_MAIN. It goes through the SAME ExecutaComandaOrd as OrdView: one re-login
                ' policy, one place where the editor opens.
                Case "plati" : Return New PlatiView(_apiClient, Function(op) WithReauth(Of PlatiInfo)(op),
                                                    AddressOf ExecutaComandaOrd)
                ' Slice 0080-02: the angajament's bank statements. The download is the ribbon button (no tree icon).
                Case "extrase" : Return New ExtraseView(_apiClient, Function(op) WithReauth(Of ExtraseInfo)(op))
                ' Slice 0114-27: plus the ribbon button «Repară programul» (the DDF holds a program that is not the one of its
                ' indicators' SS).
                Case "ddf" : Return New DdfView(_apiClient, Function(op) WithReauth(Of DdfInfo)(op), _session,
                                                AddressOf ExecutaComandaDdf, AddressOf ReparaProgramDdf) With {
                                                .SortTreeDatesDescending = True}
                Case "ord" : Return New OrdView(_apiClient, Function(op) WithReauth(Of OrdInfo)(op), _session,
                                                AddressOf ExecutaComandaOrd) With {.SortTreeDatesDescending = True}
                ' Slice 0088: the CAB correction notes whose correction row went to this angajament.
                ' «Încarcă în CAB» goes through the same step as the note window; «Validează
                ' documentul» (page «Recipisă», slice 0088-04) opens the shell's receipt window.
                Case "notecab" : Return New NoteCabView(_apiClient, Function(op) WithReauth(Of List(Of CabCorrectionNote))(op),
                                                        AddressOf UploadCabNoteAsync, AddressOf OpenReceiptWindow, _session,
                                                        AddressOf DeleteCabNotesAsync) With {.SortTreeDatesDescending = True}
                ' The live FOREXE page, docked into the shell (slice 0074). Only the
                ' coordinator: the view docks, opens angajamente and follows the page
                ' through it, and the shell keeps the reference for page-to-tree selection.
                Case "browser" : Return CreeazaVedereaBrowser()
                ' SLICE-02EF-14: the shared FacturiCumparareView with the context of the selected angajament.
                Case "efactura" : Return New FacturiCumparareAngajamentView(_apiClient, Function(op) WithReauth(Of DdfInfo)(op),
                                                                  New ReauthGate(Function(action) WithReauth(Of Object)(action)),
                                                                  Sub(k_cod As String, k_idrh As Integer) GenereazaOrdonantareDinReceptie(k_cod, k_idrh))
                Case EmptyViewKey : Return New PlaceholderView(key, "Documente",
                    "Alegeți din listă un angajament." & vbCrLf & vbCrLf &
                    "Documentul de fundamentare, ordonanțările și notele de corecție CAB ale lui apar aici.")
                Case Else
                    Throw New ArgumentException($"Vedere necunoscută: '{key}'.", NameOf(key))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.CreateView", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' The view gate: every Are* flag drives exactly one navigation entry.
    ''' With no node selected (info = Nothing) only «sumar» stays enabled.
    ''' A FALSE flag HIDES the entry (SetItemVisible), it does not merely disable it -- a
    ''' hidden entry takes no space, is not painted, cannot be selected and is skipped by
    ''' keyboard navigation.
    ''' </summary>
    Private Sub ApplyViewGating(info As AngajamentTreeInfo)
        Try
            ' Slice 0097-02: while the empty «Angajament nou» form of FOREXE is the subject there
            ' is no angajament, so «Sumar» has nothing to show either; any selection ends that
            ' state, and so does the loss of the FOREXE session (nothing else would be left).
            If info IsNot Nothing OrElse Not BrowserDisponibil() Then _formularNouActiv = False
            navViews.SetItemVisible("sumar", Not _formularNouActiv)
            'navViews.SetItemVisible("indicatori", info IsNot Nothing AndAlso info.AreIndicatori)
            navViews.SetItemVisible("istoric", info IsNot Nothing AndAlso info.AreIstoric)
            'navViews.SetItemVisible("revizii", info IsNot Nothing AndAlso info.AreRevizii)
            navViews.SetItemVisible("rezervari", info IsNot Nothing AndAlso info.AreRezervari)
            'navViews.SetItemVisible("partener", info IsNot Nothing AndAlso info.ArePartener)
            navViews.SetItemVisible("receptii", info IsNot Nothing AndAlso info.AreReceptii)
            navViews.SetItemVisible("plati", info IsNot Nothing AndAlso info.ArePlati)
            navViews.SetItemVisible("extrase", info IsNot Nothing AndAlso info.AreExtrase)
            navViews.SetItemVisible("ddf", info IsNot Nothing AndAlso info.AreDDF)
            navViews.SetItemVisible("ord", info IsNot Nothing AndAlso info.AreORD)
            ' Slice 0097: only when the branch has notes, like ORD and DDF (operator). The server
            ' sends 0 when the notes table does not exist on the unit database.
            navViews.SetItemVisible("notecab", info IsNot Nothing AndAlso info.AreNoteCab)
            ' Slice 00EF-18 / 00EF-22: the received e-invoices show ONLY when the angajament's DDF has some -- the server says so in the tree
            ' (ArePrimite), like the other flags: no request of its own.
            navViews.SetItemVisible("efactura", info IsNot Nothing AndAlso info.AreDDF AndAlso info.ArePrimite)
            ' «Browser FOREXE» (slice 0074) hangs on the SESSION, not on the node: with no
            ' selection the operator can still browse; without a session there is no page.
            navViews.SetItemVisible("browser", BrowserDisponibil())

            ' A director sees only DDF, ORD and the CAB notes (DirectorMode), whatever the node holds.
            If ModDirector Then
                For Each k_key As String In {"sumar", "istoric", "rezervari", "receptii", "plati", "extrase", "efactura", "browser"}
                    navViews.SetItemVisible(k_key, False)
                Next
                ' The open one stays when the node still has it; else the first of the three the node has; else the empty page.
                If Not DirectorMode.ViewKeys.Contains(navViews.SelectedKey) OrElse Not IsViewEnabled(navViews.SelectedKey, info) Then
                    navViews.SelectedKey = DirectorViewKey(info)
                    If Not String.Equals(ActiveViewKey, If(String.IsNullOrEmpty(navViews.SelectedKey), EmptyViewKey, navViews.SelectedKey), StringComparison.Ordinal) Then
                        ActivateView(If(String.IsNullOrEmpty(navViews.SelectedKey), EmptyViewKey, navViews.SelectedKey))
                    End If
                End If
                Return
            End If

            ' If the active view has just closed, fall back to «sumar» (always enabled) so the
            ' shell does not stay on a page the operator can no longer leave.
            If Not IsViewEnabled(navViews.SelectedKey, info) OrElse
               (_formularNouActiv AndAlso navViews.SelectedKey = "sumar") Then
                navViews.SelectedKey = If(_formularNouActiv, "browser", "sumar")
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.ApplyViewGating", ex)
            Throw
        End Try
    End Sub

    ' The view a director's shell opens for this node: the first of DDF / ORD / CAB notes the node has. Empty = none of them
    ' (no node, or a node without those documents): the empty page shows.
    Private Shared Function DirectorViewKey(info As AngajamentTreeInfo) As String
        For Each k_key As String In DirectorMode.ViewKeys
            If IsViewEnabled(k_key, info) Then Return k_key
        Next
        Return String.Empty
    End Function

    ' True when the view is allowed to be active for the given context.
    Private Shared Function IsViewEnabled(key As String, info As AngajamentTreeInfo) As Boolean
        If String.IsNullOrEmpty(key) OrElse key = "sumar" OrElse key = "browser" Then Return True
        If info Is Nothing Then Return False
        Select Case key
            'Case "indicatori" : Return info.AreIndicatori
            Case "istoric" : Return info.AreIstoric
            'Case "revizii" : Return info.AreRevizii
            Case "rezervari" : Return info.AreRezervari
            'Case "partener" : Return info.ArePartener
            Case "receptii" : Return info.AreReceptii
            Case "plati" : Return info.ArePlati
            Case "extrase" : Return info.AreExtrase
            Case "ddf" : Return info.AreDDF
            Case "ord" : Return info.AreORD
            Case "notecab" : Return info.AreNoteCab
            Case "efactura" : Return info.AreDDF AndAlso info.ArePrimite
            ' Gated by the session in ApplyViewGating / the coordinator's StateChanged
            ' (KbotForm.Browser.vb), never by the node.
            Case "browser" : Return True
            Case Else
                Throw New ArgumentException($"Vedere necunoscută: '{key}'.", NameOf(key))
        End Select
    End Function
End Class
