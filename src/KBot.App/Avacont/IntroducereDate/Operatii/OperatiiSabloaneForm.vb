Option Strict On
Imports System.Globalization
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «OperatiiSabloane» window (slices AV02-03 / AV02-04): the shell. A vertical bar like the one of «Sabloane» chooses the page, one at a time: «Operatii diverse»
''' (<see cref="OperatiiDiversePage"/>, the Access form OP9), «Facturi si plati» (<see cref="FacturiPlatiPage"/>, OPuri2017) and, slice AV03-04, «Salarii»
''' (<see cref="SalariiPage"/>, Salarii2015); the last two are read the first time they are shown.
''' Before the other page takes over, and before the window closes, the page in front settles what it has pending (the question of unsaved work); Cancel keeps the
''' operator where they are. The window follows the year of the title bar as it was when it opened (it is modal). Slice AV02-06: its own title bar carries the
''' source selector (no «Toate»: a partner is kept once per sector+source, so the pages work on ONE). It opens on the source of the main window, or on 02A when
''' the main window says «Toate»; the subunit of the pages is the one of that source (the main window's subunit when it belongs to it).
''' Slice 0113-07 (operator, 06.12.2026): the bar lists the SUBUNITS (every active one whose source the window offers), not the sources; «Sursa/Sector»
''' is concealed and the choice of a subunit puts its source in force.
''' </summary>
Public Class OperatiiSabloaneForm
    Implements IPopupCaptionContext, IKeepsMinimumWidth

    Private Const KeyDiverse As String = "diverse"
    Private Const KeyFacturi As String = "facturi"
    Private Const KeySalarii As String = "salarii"
    Private Const KeyBurse As String = "burse"
    ' What the window opens on when the main window says «Toate» (the operator's rule, AV02-06).
    Private Const DefaultSs As String = "02A"

    Private _api As IOperatiiApi
    Private _sablonApi As ISablonOperatiiApi
    Private _salariiApi As ISalariiApi
    Private _burseApi As IBurseApi
    Private _gate As ReauthGate
    Private _session As SessionContext
    Private _idSubunitate As Integer?
    Private _subunitSs As String = String.Empty
    Private _subunits As IReadOnlyList(Of SubunitateInfo)
    ' What the main window gave at open (the subunit and its source): kept, the choice of the selector can come back to it.
    Private _mainSubunit As Integer?
    Private _mainSs As String = String.Empty
    Private _sources As New List(Of String)()
    Private _currentSs As String = String.Empty
    Private _activeKey As String = KeyDiverse
    Private _boundDiverse As Boolean
    Private _boundFacturi As Boolean
    Private _boundSalarii As Boolean
    Private _boundBurse As Boolean
    Private _switching As Boolean
    Private _closeAfterCommit As Boolean

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _gate = ReauthGate.Direct
    End Sub

    ''' <param name="k_api">The posting API of the two pages of operations.</param>
    ''' <param name="k_sablonApi">The operation templates (the page «Operatii diverse» lists the ones of type A).</param>
    ''' <param name="k_salariiApi">The API of the page «Salarii».</param>
    ''' <param name="k_burseApi">The API of the page «Burse» (slice AV20-08).</param>
    ''' <param name="k_session">The session: the year of the title bar.</param>
    ''' <param name="k_idSubunitate">The subunit in force in the main window; Nothing = none.</param>
    ''' <param name="k_subunitSs">The sector+source of that subunit (used when the list of subunits is not known).</param>
    ''' <param name="k_subunits">Every subunit of the unit (the pages follow the one of the chosen source); Nothing = not read yet.</param>
    ''' <param name="k_sources">The sectors+sources the window offers (no «Toate»); empty = only the one of the subunit.</param>
    ''' <param name="k_openOperation">Opens the editor of an operation (operation, subunit, year); True = saved. The page «Salarii» uses it.</param>
    Public Sub New(k_api As IOperatiiApi, k_sablonApi As ISablonOperatiiApi, k_salariiApi As ISalariiApi, k_burseApi As IBurseApi, k_gate As ReauthGate, k_session As SessionContext,
                   Optional k_idSubunitate As Integer? = Nothing, Optional k_subunitSs As String = Nothing,
                   Optional k_subunits As IReadOnlyList(Of SubunitateInfo) = Nothing, Optional k_sources As IEnumerable(Of String) = Nothing,
                   Optional k_openOperation As Func(Of Integer, Integer, Integer, Threading.Tasks.Task(Of Boolean)) = Nothing)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_sablonApi)
        ArgumentNullException.ThrowIfNull(k_salariiApi)
        ArgumentNullException.ThrowIfNull(k_burseApi)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_session)
        InitializeComponent()
        pageSalarii.OpenOperationEditor = k_openOperation   ' slice AV03-06: «Modifica operatie» of the salary operations
        _api = k_api
        _sablonApi = k_sablonApi
        _salariiApi = k_salariiApi
        _burseApi = k_burseApi
        _gate = k_gate
        _session = k_session
        _idSubunitate = k_idSubunitate
        _subunitSs = If(k_subunitSs, String.Empty)
        _subunits = k_subunits
        _mainSubunit = k_idSubunitate
        _mainSs = _subunitSs
        StartSources(k_sources)
        SetCaption()
    End Sub

    ' The choices of the «Sursa/Sector» selector and the one it opens on: the source of the main window, else 02A (when «Toate»), else the first one.
    Private Sub StartSources(k_sources As IEnumerable(Of String))
        _sources = If(k_sources, Enumerable.Empty(Of String)()).Where(Function(k_s) Not String.IsNullOrWhiteSpace(k_s)).Distinct(StringComparer.OrdinalIgnoreCase).
            OrderBy(Function(k_s) k_s, StringComparer.OrdinalIgnoreCase).ToList()
        Dim k_main As String = If(_session.ToateSursele OrElse String.IsNullOrEmpty(_session.SectorSursa), String.Empty, _session.SectorSursa)
        Dim k_start As String = k_main
        If k_start.Length = 0 Then
            k_start = If(_sources.Any(Function(k_s) String.Equals(k_s, DefaultSs, StringComparison.OrdinalIgnoreCase)), DefaultSs,
                         If(_sources.Count > 0, _sources(0), If(_subunitSs.Length > 0, _subunitSs, DefaultSs)))
        End If
        If Not _sources.Any(Function(k_s) String.Equals(k_s, k_start, StringComparison.OrdinalIgnoreCase)) Then _sources.Insert(0, k_start)
        _currentSs = _sources.First(Function(k_s) String.Equals(k_s, k_start, StringComparison.OrdinalIgnoreCase))
        ' Slice 0113-07: the bar lists SUBUNITS, not sources; «Sursa/Sector» stays concealed (the subunit's source is the one in force).
        capBar.SetSelectorConcealed(KBotCaptionBar.SelectorSector, True)
        ResolveSubunit()
        ShowSubunits()
    End Sub

    ' The subunits the window offers: the active ones whose source it offers (no «Toate»: the pages work on ONE subunit and its source). The one
    ' in force is shown; none yet (a source with several subunits and no default one) = an empty box until the operator picks.
    Private Function OfferedSubunits() As List(Of SubunitateInfo)
        If _subunits Is Nothing Then Return New List(Of SubunitateInfo)()
        Return _subunits.Where(Function(k_u) k_u.Activ AndAlso Not String.IsNullOrEmpty(k_u.SursaSector) AndAlso
            _sources.Any(Function(k_s) String.Equals(k_s, k_u.SursaSector, StringComparison.OrdinalIgnoreCase))).ToList()
    End Function

    Private Sub ShowSubunits()
        Dim k_offered As List(Of SubunitateInfo) = OfferedSubunits()
        Dim k_key As String = If(_idSubunitate.HasValue AndAlso k_offered.Any(Function(k_u) k_u.IdSubunitate = _idSubunitate.Value),
                                 _idSubunitate.Value.ToString(CultureInfo.InvariantCulture), Nothing)
        capBar.SetSelectorItems(KBotCaptionBar.SelectorSubunit,
            k_offered.Select(Function(k_u) New KeyValuePair(Of String, String)(k_u.IdSubunitate.ToString(CultureInfo.InvariantCulture), PopupPeriod.ChoiceText(k_u))), k_key)
    End Sub

    ' Slice 0113-05: what the window works on, shown on the application's caption bar while the window is maximised (the
    ' subunit selector itself is taken from the window's own bar, where it can be picked).
    Private ReadOnly Property CaptionYear As Integer? Implements IPopupCaptionContext.CaptionYear
        Get
            Return If(_session Is Nothing, Nothing, CType(_session.An, Integer?))
        End Get
    End Property

    Private ReadOnly Property CaptionSs As String Implements IPopupCaptionContext.CaptionSs
        Get
            Return _currentSs
        End Get
    End Property

    Private ReadOnly Property CaptionSubunitId As Integer? Implements IPopupCaptionContext.CaptionSubunitId
        Get
            Return _idSubunitate
        End Get
    End Property

    ' The main window's selected subunit or the single configured destination of the source.
    Private Sub ResolveSubunit()
        _subunitSs = _currentSs
        If _subunits Is Nothing Then
            ' The list of subunits is not known: only the subunit the main window gave can be used, and only for its own source.
            _idSubunitate = If(String.Equals(_mainSs, _currentSs, StringComparison.OrdinalIgnoreCase), _mainSubunit, Nothing)
            Return
        End If
        Dim k_mine As List(Of SubunitateInfo) = _subunits.Where(Function(k_u) k_u.Activ AndAlso String.Equals(k_u.SursaSector, _currentSs, StringComparison.OrdinalIgnoreCase)).ToList()
        Dim k_keep As Integer? = _mainSubunit
        Dim k_pick As SubunitateInfo = k_mine.FirstOrDefault(Function(k_u) k_keep.HasValue AndAlso k_u.IdSubunitate = k_keep.Value)
        If k_pick Is Nothing Then
            Dim k_implicite As List(Of SubunitateInfo) = k_mine.Where(Function(k_u) k_u.Implicita).ToList()
            If k_implicite.Count = 1 Then k_pick = k_implicite(0)
        End If
        If k_pick Is Nothing AndAlso k_mine.Count = 1 Then k_pick = k_mine(0)
        _idSubunitate = If(k_pick Is Nothing, Nothing, CType(k_pick.IdSubunitate, Integer?))
    End Sub

    ' The first page reads its data once the window is up.
    Private Sub OperatiiSabloaneForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If _api Is Nothing Then Return
            EnsureBound(KeyDiverse)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.OperatiiSabloaneForm_Load", ex)
        End Try
    End Sub

    ' A page reads its data the first time it is shown, and again after the source changed.
    Private Sub EnsureBound(k_key As String)
        If String.Equals(k_key, KeySalarii, StringComparison.Ordinal) Then
            If _boundSalarii Then Return
            _boundSalarii = True
            pageSalarii.Bind(_salariiApi, _gate, _session, _idSubunitate)
        ElseIf String.Equals(k_key, KeyBurse, StringComparison.Ordinal) Then
            If _boundBurse Then Return
            _boundBurse = True
            pageBurse.Bind(_burseApi, _gate, _session, _idSubunitate)
        ElseIf String.Equals(k_key, KeyFacturi, StringComparison.Ordinal) Then
            If _boundFacturi Then Return
            _boundFacturi = True
            pageFacturi.Bind(_api, _gate, _session, _idSubunitate)
        Else
            If _boundDiverse Then Return
            _boundDiverse = True
            pageDiverse.Bind(_api, _sablonApi, _gate, _session, _idSubunitate)
        End If
    End Sub

    ' UI boundary (event handler): the page in front settles its pending work first; on Cancel the selector stays where it is (it never moves by itself).
    Private Async Sub CapBar_SelectorChanged(sender As Object, e As CaptionSelectorChangedEventArgs) Handles capBar.SelectorChanged
        Try
            If _session Is Nothing OrElse _switching OrElse Not String.Equals(e.Selector, KBotCaptionBar.SelectorSubunit, StringComparison.Ordinal) Then Return
            Dim k_id As Integer
            If Not Integer.TryParse(e.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, k_id) Then Return
            If _idSubunitate.HasValue AndAlso _idSubunitate.Value = k_id Then Return
            Dim k_new As SubunitateInfo = OfferedSubunits().FirstOrDefault(Function(k_u) k_u.IdSubunitate = k_id)
            If k_new Is Nothing Then Return
            _switching = True
            Try
                If Not Await ActivePage.CommitAsync().ConfigureAwait(True) Then Return
                If IsDisposed Then Return
                ' Slice 0113-07: the subunit and its source are in force before the selector moves: whoever listens to the bar reads the new subunit (slice 0113-05).
                _currentSs = k_new.SursaSector
                _subunitSs = _currentSs
                _idSubunitate = k_new.IdSubunitate
                capBar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, e.Key)
                ' Every page reads again for the new source: the one in front now, the others when they are shown.
                _boundDiverse = False
                _boundFacturi = False
                _boundSalarii = False
                _boundBurse = False
                EnsureBound(_activeKey)
            Finally
                _switching = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.CapBar_SelectorChanged", ex)
        End Try
    End Sub

    Private ReadOnly Property ActivePage As ISablonRibbonPage
        Get
            Select Case _activeKey
                Case KeyFacturi
                    Return pageFacturi
                Case KeySalarii
                    Return pageSalarii
                Case KeyBurse
                    Return pageBurse
                Case Else
                    Return pageDiverse
            End Select
        End Get
    End Property

    Private Sub SetCaption()
        Dim k_year As String = If(_session Is Nothing, String.Empty, " · " & _session.An.ToString(CultureInfo.InvariantCulture))
        Dim k_page As String = If(String.Equals(_activeKey, KeyFacturi, StringComparison.Ordinal), "facturi și plăți",
                                  If(String.Equals(_activeKey, KeySalarii, StringComparison.Ordinal), "salarii",
                                     If(String.Equals(_activeKey, KeyBurse, StringComparison.Ordinal), "burse", "operații diverse")))
        capBar.Text = "K-BOT — Operații contabile · " & k_page & k_year
        Text = capBar.Text
    End Sub

    ' ── The vertical bar ────────────────────────────────────────────────────────

    ' UI boundary (event handler): the page in front settles its pending work first; on Cancel the bar goes back to it.
    Private Async Sub NavOperatii_SelectionChanged(k_key As String) Handles navOperatii.SelectionChanged
        Try
            If _session Is Nothing OrElse _switching OrElse String.Equals(k_key, _activeKey, StringComparison.Ordinal) Then Return
            _switching = True
            Try
                If Not Await ActivePage.CommitAsync().ConfigureAwait(True) Then
                    navOperatii.SelectedKey = _activeKey
                    Return
                End If
                If IsDisposed Then Return
                ShowPage(k_key)
            Finally
                _switching = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.NavOperatii_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub ShowPage(k_key As String)
        _activeKey = k_key
        EnsureBound(k_key)
        pageDiverse.Visible = String.Equals(k_key, KeyDiverse, StringComparison.Ordinal)
        pageFacturi.Visible = String.Equals(k_key, KeyFacturi, StringComparison.Ordinal)
        pageSalarii.Visible = String.Equals(k_key, KeySalarii, StringComparison.Ordinal)
        pageBurse.Visible = String.Equals(k_key, KeyBurse, StringComparison.Ordinal)
        SetCaption()
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)   ' slice AV02-09: the ribbon follows the page in front
    End Sub

    ' ── Closing ─────────────────────────────────────────────────────────────────

    ' The save cannot be awaited inside FormClosing: the window cancels the closing, settles the page in front, and closes after it.
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            ' Slice AV02-09: «Inchide» of the ribbon does not take the focus, so what is still being typed is read first.
            If _session IsNot Nothing AndAlso Not _closeAfterCommit AndAlso e.CloseReason = CloseReason.UserClosing Then ActivePage.FlushTyped()
            If _session IsNot Nothing AndAlso Not _closeAfterCommit AndAlso e.CloseReason = CloseReason.UserClosing AndAlso ActivePage.HasPending Then
                e.Cancel = True
                CommitThenClose()
            End If
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.OnFormClosing", ex)
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub CommitThenClose()
        Try
            If Await ActivePage.CommitAsync().ConfigureAwait(True) AndAlso Not IsDisposed Then
                _closeAfterCommit = True
                Close()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.CommitThenClose", ex)
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim k_p As ThemePalette = ThemeManager.Current.Palette
            ' The form background IS the 1px outline of the window (Padding(2)).
            BackColor = k_p.BorderColor
            For Each k_c As Control In {tlyMain, pnlWork, pnlHost}
                k_c.BackColor = ThemeManager.Current.PanelBack()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
