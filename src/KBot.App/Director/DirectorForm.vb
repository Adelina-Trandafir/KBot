Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' DIR1-05: the list holds DDF revisions, ordonantari and CAB correction notes; each opens in its own view. A DDF / ORD is
''' listed only while it waits for the «Ordonator» signature, a note as soon as it exists (the director signs it first).
''' </summary>
''' <summary>
''' Slice 0081-06 -- the director's K-BOT. Opened by <c>Program</c> instead of the main shell when
''' the login's role is <see cref="RolDirector"/>. «Aveti N documente de fundamentare de semnat»,
''' the list across every unit of the director (<c>GET /api/forexe/ddf/director/de-semnat</c>), and
''' the selected document in the DDF view on the right -- its signing session (slice 0078) is the
''' one that signs and uploads, so «Ordonator» lands in <c>Semnatura</c> -> S4.
'''
''' <para><b>Several units, one session.</b> A session is bound to one unit database, and the
''' document routes read the session's. DIR1-05: a director's list holds the documents of EVERY unit
''' of theirs; picking one of another unit moves the session there (<c>/api/auth/switch-unit</c>, no
''' password), and closing the window moves it back to the unit it was opened on.</para>
''' </summary>
Public Class DirectorForm

    ''' <summary>The <c>Unitati_Utilizatori.Rol</c> value of a director (operator, 25.09.2026).</summary>
    Public Const RolDirector As String = "Director"

    Private Const Titlu As String = "Documente de semnat"

    Private ReadOnly _apiClient As IApiClient
    Private ReadOnly _session As SessionContext
    Private ReadOnly _authApi As IAuthApi
    Private ReadOnly _loginFactory As Func(Of LoginForm)

    Private _ddfView As DdfView
    Private _ordView As OrdView
    Private _noteView As NoteCabView
    Private _loading As Boolean
    ' DIR1-05: the unit the window was opened on (the session goes back to it), and a unit change under way.
    Private _homeDc As String = String.Empty
    Private _switching As Boolean
    Private _restored As Boolean

    Public Sub New(apiClient As IApiClient, session As SessionContext, authApi As IAuthApi,
                   loginFactory As Func(Of LoginForm))
        ArgumentNullException.ThrowIfNull(apiClient)
        ArgumentNullException.ThrowIfNull(session)
        ArgumentNullException.ThrowIfNull(authApi)
        ArgumentNullException.ThrowIfNull(loginFactory)
        InitializeComponent()
        _apiClient = apiClient
        _session = session
        _authApi = authApi
        _loginFactory = loginFactory
        AddHandler Me.Load, Sub() ShellReauthNet.Install(Me, _session, Function(k_action) WithReauth(Of Object)(k_action))   ' slice 0097-16
    End Sub

    ''' <summary>Is this login a director's? Read by <c>Program</c> to pick the window.</summary>
    Public Shared Function EsteDirector(session As SessionContext) As Boolean
        Return session IsNot Nothing AndAlso String.Equals(session.Role, RolDirector, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Slice 0124-06: the roles that have a list of documents to sign inside the full K-BOT: the director, the accountant and
    ''' the FOREXE proxy. (A Secretar / Administrator has the narrowed window of their own, see <c>DeSemnatRestrans</c>.)</summary>
    Public Shared Function AreListaRol(k_rol As String) As Boolean
        Return String.Equals(k_rol, RolDirector, StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(k_rol, "Contabil", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(k_rol, "Imputernicit", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Shared Function AreListaDeSemnat(session As SessionContext) As Boolean
        Return session IsNot Nothing AndAlso AreListaRol(session.Role)
    End Function

    ''' <summary>
    ''' The list: the flow's list for every role (<c>GET /api/forexe/ddf/de-semnat</c>); a director also gets the older list (A and B
    ''' signed, no «Ordonator», <c>GET .../director/de-semnat</c>), the two joined without a revision twice.
    ''' </summary>
    Private Function CitesteListaAsync(k_api As IDdfSendApi) As Task(Of DdfDeSemnatLista)
        Return CitesteListaAsync(k_api, _session)
    End Function

    ''' <summary>Slice 0114-31: the same reading, shared with the ribbon (it asks only whether the list is empty).</summary>
    Friend Shared Async Function CitesteListaAsync(k_api As IDdfSendApi, k_session As SessionContext) As Task(Of DdfDeSemnatLista)
        Dim k_flux As DdfDeSemnatLista = Await k_api.GetDdfDeSemnatAsync(CancellationToken.None).ConfigureAwait(True)
        If Not EsteDirector(k_session) Then Return k_flux
        Dim k_vechi As DdfDeSemnatLista = Await k_api.GetDdfDeSemnatDirectorAsync(CancellationToken.None).ConfigureAwait(True)
        Dim k_all As DdfDeSemnatLista = k_vechi.Uneste(k_flux)
        ' DIR1-05: the flow's list also carries what the user signs with another role in other units.
        k_all.Revizii.RemoveAll(Function(k_rev) Not EsteDocumentAlDirectorului(k_rev))
        Return k_all
    End Function

    ''' <summary>DIR1-05: is this entry one the user signs as director? The director's route names no role; the flow's list
    ''' says whose turn it is.</summary>
    Public Shared Function EsteDocumentAlDirectorului(k_document As DdfDeSemnat) As Boolean
        Return k_document IsNot Nothing AndAlso (String.IsNullOrEmpty(k_document.DeSemnat) OrElse
               String.Equals(k_document.DeSemnat, RolDirector, StringComparison.OrdinalIgnoreCase))
    End Function

    Private Sub DirectorForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            _homeDc = _session.DbName
            If Not EsteDirector(_session) Then lstDocumente.Column("unit").Visible = KBotColumnVisibility.Hidden
            ArataUnitatea()
            IncarcaListaAsync()
        Catch ex As Exception
            ' UI boundary (Load): log and swallow.
            GlobalErrorLog.Write("DirectorForm.DirectorForm_Load", ex)
        End Try
    End Sub

    ' ── The list ─────────────────────────────────────────────────────────────────

    ' UI boundary: logs and SHOWS the error; started without await.
    Private Async Sub IncarcaListaAsync()
        If _loading Then Return
        _loading = True
        Try
            SetBusy(True)
            Dim sendApi As IDdfSendApi = TryCast(_apiClient, IDdfSendApi)
            If sendApi Is Nothing Then Throw New InvalidOperationException("The API client does not implement IDdfSendApi.")
            Dim lista As DdfDeSemnatLista = Await WithReauth(Of DdfDeSemnatLista)(
                Function() CitesteListaAsync(sendApi)).ConfigureAwait(True)
            If IsDisposed Then Return
            Umple(lista)
        Catch ex As ApiException
            GlobalErrorLog.Write("DirectorForm.IncarcaListaAsync", ex)
            If IsDisposed Then Return
            lblTitlu.Text = ex.Message
        Catch ex As Exception
            GlobalErrorLog.Write("DirectorForm.IncarcaListaAsync", ex)
            If IsDisposed Then Return
            lblTitlu.Text = "Lista nu a putut fi încărcată. Detalii în jurnalul de erori."
        Finally
            _loading = False
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Sub

    Private Sub Umple(lista As DdfDeSemnatLista)
        ' DIR1-05: a director sees every unit of theirs, the one of the session first; the others only the session's.
        Dim k_director As Boolean = EsteDirector(_session)
        Dim revizii As List(Of DdfDeSemnat) = If(lista?.Revizii, New List(Of DdfDeSemnat)()) _
            .Where(Function(k_rev) k_director OrElse IsSessionUnit(k_rev.DbName)) _
            .OrderBy(Function(k_rev) If(IsSessionUnit(k_rev.DbName), 0, 1)) _
            .ThenBy(Function(k_rev) k_rev.NumeUnitate, StringComparer.CurrentCultureIgnoreCase).ToList()
        Dim ro As New CultureInfo("ro-RO")
        lstDocumente.BeginUpdate()
        Try
            lstDocumente.ClearRows()
            For Each d As DdfDeSemnat In revizii
                Dim k_row As KBotDataRow = lstDocumente.AddRow()
                k_row.Tag = d
                k_row("unit") = d.NumeUnitate
                k_row("tip") = d.TipText
                k_row("cod") = d.CodAngajament
                k_row("obiect") = d.ObiectDdf
                k_row("rev") = d.NumarRev.ToString(CultureInfo.InvariantCulture)
                k_row("data") = If(d.DataRev.HasValue, d.DataRev.Value.ToString("dd.MM.yyyy", ro), String.Empty)
                k_row("total") = d.Total.ToString("#,##0.00", ro)
            Next
        Finally
            lstDocumente.EndUpdate()
        End Try

        SelecteazaRevizia(0)

        lblTitlu.Text = If(revizii.Count = 0,
                           "Nu aveți documente de semnat.",
                           If(revizii.Count = 1, "Aveți 1 document de semnat.", $"Aveți {revizii.Count} documente de semnat."))
        ' A director is told which units are missing; the others only when it is their own.
        If lista Is Nothing Then Return
        If k_director AndAlso lista.UnitatiNecitite.Count > 0 Then
            lblTitlu.Text &= "  Nu s-au putut citi acum: " & String.Join(", ", lista.UnitatiNecitite) & "."
        ElseIf Not k_director AndAlso lista.UnitatiNecitite.Any(Function(k_name) String.Equals(k_name, _session.NumeUnitate, StringComparison.OrdinalIgnoreCase)) Then
            lblTitlu.Text &= "  Lista unității nu a putut fi citită acum."
        End If
    End Sub

    ''' <summary>The document to pick as soon as the list is read (the tray's click on a document); 0 = none.</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property IdrevInitial As Integer

    ''' <summary>DIR1-05: what <see cref="IdrevInitial"/> is the key of (<c>DdfDeSemnat.Kind</c>).</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property KindInitial As String = DdfDeSemnat.KindDdf

    ''' <summary>DIR1-05: the unit of <see cref="IdrevInitial"/> (empty = any): keys repeat from one unit database to another.</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property DcInitial As String = String.Empty

    ''' <summary>
    ''' Picks the revision in the list, which opens its document. With 0 it picks <see cref="IdrevInitial"/> (once, when the
    ''' list has just been read). A revision that is not in the list (signed meanwhile, or the list is older than the tray's)
    ''' makes the list be read again first; if it is still not there, nothing is picked.
    ''' </summary>
    Public Sub SelecteazaRevizia(k_idrev As Integer, Optional k_kind As String = DdfDeSemnat.KindDdf, Optional k_dc As String = Nothing)
        Try
            Dim k_wanted As Integer = If(k_idrev > 0, k_idrev, IdrevInitial)
            Dim k_wantedKind As String = If(k_idrev > 0, k_kind, KindInitial)
            Dim k_wantedDc As String = If(k_idrev > 0, k_dc, DcInitial)
            If k_wanted <= 0 Then Return
            For k_index As Integer = 0 To lstDocumente.Rows.Count - 1
                Dim k_document As DdfDeSemnat = TryCast(lstDocumente.Rows(k_index).Tag, DdfDeSemnat)
                If k_document IsNot Nothing AndAlso k_document.Idrev = k_wanted AndAlso
                   String.Equals(k_document.Kind, k_wantedKind, StringComparison.Ordinal) AndAlso
                   (String.IsNullOrEmpty(k_wantedDc) OrElse String.Equals(k_document.DbName, k_wantedDc, StringComparison.OrdinalIgnoreCase)) Then
                    IdrevInitial = 0
                    lstDocumente.CurrentRowIndex = k_index   ' raises SelectionChanged, which opens the document
                    Return
                End If
            Next
            ' Not among the rows. After a fresh read (IdrevInitial was already tried once) it is simply gone.
            If k_idrev > 0 Then
                IdrevInitial = k_idrev
                KindInitial = k_kind
                DcInitial = k_dc
                IncarcaListaAsync()
            Else
                IdrevInitial = 0
            End If
        Catch ex As Exception
            ' UI boundary: log and swallow (the list stays as it is).
            GlobalErrorLog.Write("DirectorForm.SelecteazaRevizia", ex)
        End Try
    End Sub

    Private Sub LstDocumente_SelectionChanged(sender As Object, e As EventArgs) Handles lstDocumente.SelectionChanged
        Try
            Dim k_current As KBotDataRow = lstDocumente.CurrentRow
            If k_current Is Nothing Then Return
            Dim d As DdfDeSemnat = TryCast(k_current.Tag, DdfDeSemnat)
            If d Is Nothing OrElse _switching Then Return
            DeschideAsync(d)
        Catch ex As Exception
            ' UI boundary (event handler): log and show.
            GlobalErrorLog.Write("DirectorForm.LstDocumente_SelectionChanged", ex)
            KBotMessage.Show(Me, "Documentul nu a putut fi deschis. Detalii în jurnalul de erori.", Titlu,
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── The unit of the document (DIR1-05) ───────────────────────────────────────

    Private Function IsSessionUnit(k_dc As String) As Boolean
        Return String.IsNullOrEmpty(k_dc) OrElse String.Equals(k_dc, _session.DbName, StringComparison.OrdinalIgnoreCase)
    End Function

    ' Moves the session to the unit of the document, then opens it. UI boundary (async Sub): logged and shown.
    Private Async Sub DeschideAsync(d As DdfDeSemnat)
        Try
            If Not IsSessionUnit(d.DbName) Then
                Await TreciPeUnitateaAsync(d.DbName).ConfigureAwait(True)
                If IsDisposed Then Return
            End If
            Deschide(d)
        Catch ex As ApiException
            GlobalErrorLog.Write("DirectorForm.DeschideAsync", ex)
            KBotMessage.Show(Me, ex.Message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("DirectorForm.DeschideAsync", ex)
            KBotMessage.Show(Me, "Documentul nu a putut fi deschis. Detalii în jurnalul de erori.", Titlu,
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' The views hold the documents of the unit being left (and watch them for a signature): they are closed first.
    ' Reached only through DeschideAsync and the closing, which log.
    Private Async Function TreciPeUnitateaAsync(k_dc As String) As Task
        _switching = True
        lstDocumente.Enabled = False
        SetBusy(True)
        Try
            InchideVederile()
            Dim k_result As LoginResult = Await WithReauth(Of LoginResult)(
                Function() _authApi.SwitchUnitAsync(_session.Token, k_dc, Environment.MachineName, CancellationToken.None)).ConfigureAwait(True)
            _session.Populate(_session.OperatorName, k_result.Token, k_result.SessionContext)
            If Not IsDisposed Then ArataUnitatea()
        Finally
            _switching = False
            If Not IsDisposed Then
                lstDocumente.Enabled = True
                SetBusy(False)
            End If
        End Try
    End Function

    Private Sub InchideVederile()
        For Each k_view As Control In New Control() {_ddfView, _ordView, _noteView}
            If k_view Is Nothing Then Continue For
            TryCast(k_view, IPutAway)?.PutAway()
            pnlDocument.Controls.Remove(k_view)
            k_view.Dispose()
        Next
        _ddfView = Nothing
        _ordView = Nothing
        _noteView = Nothing
        lblDocument.Visible = True
    End Sub

    ' The window gives the session back on the unit it was opened on (the shell and the tray count on it).
    Private Async Sub DirectorForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            If _restored OrElse e.CloseReason <> CloseReason.UserClosing Then Return
            If _switching Then
                e.Cancel = True   ' a unit change is under way: close after it
                Return
            End If
            If IsSessionUnit(_homeDc) Then Return
            e.Cancel = True
            Try
                Await TreciPeUnitateaAsync(_homeDc).ConfigureAwait(True)
            Catch ex As Exception
                GlobalErrorLog.Write("DirectorForm.DirectorForm_FormClosing", ex)
            End Try
            _restored = True
            Close()
        Catch ex As Exception
            GlobalErrorLog.Write("DirectorForm.DirectorForm_FormClosing", ex)
        End Try
    End Sub

    ''' <summary>Opens the document in the view of its kind; the session is already on the document's unit.</summary>
    Private Sub Deschide(d As DdfDeSemnat)
        Dim k_info As New AngajamentTreeInfo() With {
            .CodAngajament = d.CodAngajament, .AreDDF = True, .IDDF = CLng(d.Iddf)}
        Select Case d.Kind
            Case DdfDeSemnat.KindDdf
                Dim k_view As DdfView = VedereaDdf()
                Arata(k_view)
                k_view.ArataRevizia(k_info, d.Idrev)
            Case DdfDeSemnat.KindOrd
                Dim k_view As OrdView = VedereaOrd()
                Arata(k_view)
                k_view.ArataOrdonantarea(k_info, d.Idrev)
            Case DdfDeSemnat.KindNote
                Dim k_view As NoteCabView = VedereaNote()
                Arata(k_view)
                k_view.ArataNota(k_info, d.Idrev)
            Case Else
                Throw New ArgumentException($"Unknown document kind: '{d.Kind}'.", NameOf(d))
        End Select
    End Sub

    ' One view on screen; the others let their document go first (all viewers share one Acrobat).
    Private Sub Arata(k_view As Control)
        For Each k_other As Control In New Control() {_ddfView, _ordView, _noteView}
            If k_other Is Nothing OrElse ReferenceEquals(k_other, k_view) OrElse Not k_other.Visible Then Continue For
            TryCast(k_other, IPutAway)?.PutAway()
            k_other.Visible = False
        Next
        lblDocument.Visible = False
        k_view.Visible = True
        k_view.BringToFront()
    End Sub

    ''' <summary>The views, created once each (their constructors take the API client, so they cannot be declared in the
    ''' Designer -- same as the shell's views). The write commands are not offered from this list.</summary>
    Private Function VedereaDdf() As DdfView
        If _ddfView IsNot Nothing Then Return _ddfView
        _ddfView = New DdfView(_apiClient, Function(op) WithReauth(Of DdfInfo)(op), _session, AddressOf ComandaRefuzata)
        _ddfView.ArboreAscuns = True   ' the revision is the one picked in the list: straight to «Vizualizare» / the document
        Gazduieste(_ddfView)
        Return _ddfView
    End Function

    Private Function VedereaOrd() As OrdView
        If _ordView IsNot Nothing Then Return _ordView
        _ordView = New OrdView(_apiClient, Function(op) WithReauth(Of OrdInfo)(op), _session)
        _ordView.ArboreAscuns = True
        Gazduieste(_ordView)
        Return _ordView
    End Function

    Private Function VedereaNote() As NoteCabView
        If _noteView IsNot Nothing Then Return _noteView
        _noteView = New NoteCabView(_apiClient, Function(op) WithReauth(Of List(Of CabCorrectionNote))(op), k_session:=_session)
        _noteView.ArboreAscuns = True
        Gazduieste(_noteView)
        Return _noteView
    End Function

    Private Sub Gazduieste(k_view As Control)
        k_view.Dock = DockStyle.Fill
        pnlDocument.Controls.Add(k_view)
        ThemeManager.Apply(k_view)
    End Sub

    Private Sub ComandaRefuzata(comanda As DdfComanda)
        KBotMessage.Show(Me, If(EsteDirector(_session), DirectorMode.ReadOnlyMessage,
                                "Din această listă documentele se deschid și se semnează. Celelalte comenzi se dau din fereastra principală."),
                        Titlu, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ''' <summary>
    ''' The 401 net: a silent re-login or a login dialog on the SAME unit, then one retry. A second failure propagates.
    ''' </summary>
    Private Async Function WithReauth(Of T)(action As Func(Of Task(Of T))) As Task(Of T)
        Dim expired As ApiException
        Dim k_usedToken As String = _session.Token
        Try
            Return Await action().ConfigureAwait(True)
        Catch ex As ApiException When ex.StatusCode.HasValue AndAlso ex.StatusCode.Value = 401
            expired = ex
        End Try
        ' Slice 0097-17: with a saved password no window is shown.
        If Not Await SilentRelogin.TryAsync(_session, _authApi, Nothing, k_usedToken,
                                            k_intervalRule:=False).ConfigureAwait(True) Then
            Using login As LoginForm = _loginFactory()
                login.PreferredDc = _session.DbName
                If login.ShowDialog(Me) <> DialogResult.OK Then Throw expired
            End Using
            ArataUnitatea()
        End If
        Return Await action().ConfigureAwait(True)
    End Function

    ' ── Footer / chrome ──────────────────────────────────────────────────────────

    Private Sub BtnReincarca_Click(sender As Object, e As EventArgs) Handles btnReincarca.Click
        IncarcaListaAsync()
    End Sub

    Private Sub BtnInchide_Click(sender As Object, e As EventArgs) Handles btnInchide.Click
        Close()
    End Sub

    Private Sub ArataUnitatea()
        lblStare.Text = $"{_session.OperatorName} — {_session.NumeUnitate}"
    End Sub

    Private Sub SetBusy(busy As Boolean)
        btnReincarca.Enabled = Not busy
        UseWaitCursor = busy
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim scheme As ThemeScheme = ThemeManager.Current
            Dim p As ThemePalette = scheme.Palette
            ' The form background IS the 1px outline of the window (Padding(1)).
            BackColor = p.BorderColor
            tlyMain.BackColor = scheme.PanelBack()
            split.BackColor = scheme.PanelBack()
            split.Panel1.BackColor = scheme.PanelBack()
            split.Panel2.BackColor = scheme.PanelBack()
            pnlDocument.BackColor = scheme.PanelBack()
            tlySubsol.BackColor = scheme.PanelBack()
            lblTitlu.BackColor = scheme.PanelBack()
            lblDocument.BackColor = scheme.PanelBack()
            lblDocument.ForeColor = p.TextDimColor
            lblStare.ForeColor = p.TextDimColor
            ButtonStyles.ApplyPrimary(btnReincarca, scheme)
            ButtonStyles.ApplySecondary(btnInchide, scheme)
        Catch ex As Exception
            GlobalErrorLog.Write("DirectorForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
