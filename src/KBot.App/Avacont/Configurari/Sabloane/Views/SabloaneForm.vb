Option Strict On
Imports System.Globalization
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «Sabloane» window (slice AV01-14): the shell. A vertical bar like the one of the main window chooses the page, one at a time: «Operații cu clasificație»
''' (type M, the default: <see cref="SablonOperatiiView"/> with the operations hung under the classification) and «Operații diverse» (type A, the same page
''' with one flat list; read the first time it is shown) and «Salarii» (<see cref="SablonSalariiView"/>, the salary templates, slice AV01-15). Before the other page takes over, and before
''' the window closes, the page in front settles what it has pending (the question of unsaved changes); Cancel keeps the operator where they are.
''' </summary>
Public Class SabloaneForm
    Implements IKeepsMinimumWidth

    Private Const KeyOperatiiM As String = "op_m"
    Private Const KeyOperatiiA As String = "op_a"
    Private Const KeySalarii As String = "salarii"

    Private _api As ISablonOperatiiApi
    Private _salariiApi As ISablonSalariiApi
    Private _gate As ReauthGate
    Private _session As SessionContext
    ' Slice AV01-18: the subunit in force when the window opened (the window is modal: the title bar cannot change meanwhile).
    Private _idSubunitate As Integer?
    Private _subunitSs As String = String.Empty
    ' Slice 0113-07: the subunit selector of the window's bar; its private session (the application's is never written) is the one the pages follow.
    Private _period As PopupPeriod
    Private _picking As Boolean
    Private _activeKey As String = KeyOperatiiM
    Private _boundA As Boolean
    Private _boundSalarii As Boolean
    Private _switching As Boolean
    Private _closeAfterCommit As Boolean

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _gate = ReauthGate.Direct
    End Sub

    ''' <param name="k_salariiApi">The salary templates («Salarii» page). Nothing = the page is not offered (the API client lacks it).</param>
    ''' <param name="k_session">The session: the sector+source of the title bar decides which templates show.</param>
    ''' <param name="k_idSubunitate">The subunit in force: the operation templates of that subunit show, and a new one belongs to it. Nothing = none.</param>
    ''' <param name="k_subunitSs">The sector+source of that subunit (the source that shows on «Toate»).</param>
    ''' <param name="k_sources">The choices of the application's source selector (key, text): the sources the window may work on (slice 0113-07).</param>
    ''' <param name="k_subunits">Every subunit of the unit: the title bar lists them with «Toate» (slice 0113-07). Nothing = no selector.</param>
    Public Sub New(k_api As ISablonOperatiiApi, k_salariiApi As ISablonSalariiApi, k_gate As ReauthGate, k_session As SessionContext,
                   Optional k_idSubunitate As Integer? = Nothing, Optional k_subunitSs As String = Nothing,
                   Optional k_sources As IEnumerable(Of KeyValuePair(Of String, String)) = Nothing,
                   Optional k_subunits As IEnumerable(Of SubunitateInfo) = Nothing)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_session)
        InitializeComponent()
        _api = k_api
        _salariiApi = k_salariiApi
        _gate = k_gate
        _period = New PopupPeriod(k_session, k_sources, k_subunits, k_idSubunitate)
        _session = _period.Session   ' the pages follow the window's own source, not the application's
        _idSubunitate = k_idSubunitate
        _subunitSs = If(k_subunitSs, String.Empty)
        _period.ShowOn(capBar)
        SetCaption()
    End Sub

    ' ── The subunit selector of the title bar (slice 0113-07) ───────────────────

    ' UI boundary (event of the window's caption bar; also of the application's bar while the window is maximised): the page in front settles its pending
    ' changes first; on Cancel the selector stays where it is (it never moves by itself). A subunit moves the source to its own; «Toate» lifts it, and the
    ' operation pages then lay the tree out by subunit.
    Private Async Sub CapBar_SelectorChanged(sender As Object, e As CaptionSelectorChangedEventArgs) Handles capBar.SelectorChanged
        Try
            If _period Is Nothing OrElse _picking OrElse _switching OrElse
               Not String.Equals(e.Selector, KBotCaptionBar.SelectorSubunit, StringComparison.Ordinal) OrElse
               String.Equals(e.Key, _period.SubunitKey, StringComparison.Ordinal) Then Return
            _picking = True
            Try
                If Not Await ActivePage.CommitAsync().ConfigureAwait(True) Then Return
                If IsDisposed Then Return
                Dim k_id As Integer
                If Integer.TryParse(e.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, k_id) Then
                    Dim k_sub As SubunitateInfo = _period.Subunits.FirstOrDefault(Function(k_s) k_s.IdSubunitate = k_id)
                    If k_sub IsNot Nothing Then
                        _idSubunitate = k_sub.IdSubunitate   ' before the source moves: the period event rebuilds the pages with it
                        _subunitSs = k_sub.SursaSector
                        viewOperatiiM.SetSubunit(_idSubunitate, _subunitSs)
                        viewOperatiiA.SetSubunit(_idSubunitate, _subunitSs)
                    End If
                End If
                _period.PickSubunit(capBar, e.Key)
                ' A subunit of the same source raises no period event: the pages are laid out again for it.
                viewOperatiiM.RebuildFromMemory()
                viewOperatiiA.RebuildFromMemory()
                SetCaption()
            Finally
                _picking = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("SabloaneForm.CapBar_SelectorChanged", ex)
        End Try
    End Sub

    ' The default page (type M) reads its templates once the window is up.
    Private Sub SabloaneForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If _api Is Nothing Then Return
            viewOperatiiM.Bind(_api, _gate, _session, "M", _idSubunitate, _subunitSs, _period.Subunits)
        Catch ex As Exception
            GlobalErrorLog.Write("SabloaneForm.SabloaneForm_Load", ex)
        End Try
    End Sub

    Private ReadOnly Property ActivePage As ISablonRibbonPage
        Get
            Select Case _activeKey
                Case KeyOperatiiA
                    Return viewOperatiiA
                Case KeySalarii
                    Return viewSalarii
                Case Else
                    Return viewOperatiiM
            End Select
        End Get
    End Property

    Private Sub SetCaption()
        ' The window is modal: the sector+source and the year are the ones of the title bar as it was when the window opened.
        Dim k_year As String = If(_session Is Nothing, String.Empty, " · " & _session.An.ToString(CultureInfo.InvariantCulture))
        Dim k_ss As String = String.Empty
        If _session IsNot Nothing Then
            k_ss = If(_session.ToateSursele OrElse String.IsNullOrEmpty(_session.SectorSursa), " · toate sursele", " · " & _session.SectorSursa)
        End If
        Dim k_page As String = "operații cu clasificație"
        If _activeKey = KeyOperatiiA Then k_page = "operații diverse"
        If _activeKey = KeySalarii Then k_page = "salarii"
        capBar.Text = "K-BOT — Șabloane · " & k_page & k_ss & k_year
        Text = capBar.Text
    End Sub

    ' ── The vertical bar ────────────────────────────────────────────────────────

    ' UI boundary (event handler): the page in front settles its pending changes first; on Cancel the bar goes back to it.
    Private Async Sub NavSabloane_SelectionChanged(k_key As String) Handles navSabloane.SelectionChanged
        Try
            If _session Is Nothing OrElse _switching OrElse String.Equals(k_key, _activeKey, StringComparison.Ordinal) Then Return
            _switching = True
            Try
                If Not Await ActivePage.CommitAsync().ConfigureAwait(True) Then
                    navSabloane.SelectedKey = _activeKey
                    Return
                End If
                If IsDisposed Then Return
                If String.Equals(k_key, KeySalarii, StringComparison.Ordinal) AndAlso _salariiApi Is Nothing Then
                    navSabloane.SelectedKey = _activeKey
                    KBotMessage.Show(Me, "Această instalare nu poate citi șabloanele de salarii.", "Șabloane", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                ShowPage(k_key)
            Finally
                _switching = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("SabloaneForm.NavSabloane_SelectionChanged", ex)
        End Try
    End Sub

    ' Brings one page in front. The second page reads its templates the first time it is shown.
    Private Sub ShowPage(k_key As String)
        _activeKey = k_key
        Dim k_isA As Boolean = String.Equals(k_key, KeyOperatiiA, StringComparison.Ordinal)
        Dim k_isSalarii As Boolean = String.Equals(k_key, KeySalarii, StringComparison.Ordinal)
        If k_isA AndAlso Not _boundA Then
            _boundA = True
            viewOperatiiA.Bind(_api, _gate, _session, "A", _idSubunitate, _subunitSs, _period.Subunits)
        End If
        If k_isSalarii AndAlso Not _boundSalarii Then
            _boundSalarii = True
            viewSalarii.Bind(_salariiApi, _gate, _session)
        End If
        viewOperatiiM.Visible = Not k_isA AndAlso Not k_isSalarii
        viewOperatiiA.Visible = k_isA
        viewSalarii.Visible = k_isSalarii
        SetCaption()
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)   ' slice AV01-20: the ribbon follows the page in front
    End Sub

    ' ── Closing ─────────────────────────────────────────────────────────────────

    ' The save cannot be awaited inside FormClosing: the window cancels the closing, settles the page in front, and closes after it.
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            ' Slice AV01-20: «Inchide» of the ribbon does not take the focus, so what is still being typed is read first.
            If _session IsNot Nothing AndAlso Not _closeAfterCommit AndAlso e.CloseReason = CloseReason.UserClosing Then ActivePage.FlushTyped()
            If _session IsNot Nothing AndAlso Not _closeAfterCommit AndAlso e.CloseReason = CloseReason.UserClosing AndAlso ActivePage.HasPending Then
                e.Cancel = True
                CommitThenClose()
            End If
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            GlobalErrorLog.Write("SabloaneForm.OnFormClosing", ex)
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
            GlobalErrorLog.Write("SabloaneForm.CommitThenClose", ex)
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
            GlobalErrorLog.Write("SabloaneForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
