Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «Dispozitii bugetare» window (slice DISP-06; the Access form Disp2020; plan PLAN_AV_DISPOZITII_BUGETARE.md, layout drawn by the operator).
''' The tree lists ONE of two things, chosen with the button of its header: the NEW orders (found only in the bank statements) or the EXISTING ones.
''' A new order has «Adauga» in the ribbon, an existing one «Modifica»; while one is written, «Salveaza» and «Renunta» work and the tree is locked.
''' The window works on the subunit and the year of the title bar. The rules (numbering, links to the statement) are the server's.
''' Files: this one (shell and reading), .Tree, .Grid, .Edit, .Ribbon.
''' </summary>
Public Class DispozitiiForm
    Implements IPopupCaptionContext

    Private Const Title As String = "Dispoziții bugetare"

    Private Enum ListKind
        Existing
        Found
    End Enum

    Private Enum PageMode
        View
        Add
        Edit
    End Enum

    Private ReadOnly _api As IDispozitiiApi
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _session As SessionContext
    ' The application's caption bar: this window's subunit selector holds its choices, and a pick goes to it.
    Private ReadOnly _mainBar As KBotCaptionBar
    Private _idSubunitate As Integer?
    Private _context As DispozitiiContext
    Private _listKind As ListKind = ListKind.Existing
    Private _mode As PageMode = PageMode.View
    Private _rows As IReadOnlyList(Of DispozitieRand) = New List(Of DispozitieRand)()
    Private _found As IReadOnlyList(Of DispozitieNoua) = New List(Of DispozitieNoua)()
    ' The order on screen: an existing one (read from the server), or one found in the statements. At most one of the two.
    Private _current As Dispozitie
    Private _currentFound As DispozitieNoua
    Private _busy As Boolean
    Private _filling As Boolean
    Private _dirty As Boolean
    Private _switching As Boolean

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <param name="k_api">The API of the budget credit orders.</param>
    ''' <param name="k_gate">Runs a call and, when the session expired, signs in again.</param>
    ''' <param name="k_session">The application's session: the year and the subunit of the title bar.</param>
    ''' <param name="k_mainBar">The application's caption bar.</param>
    ''' <param name="k_startNew">True = open on the list of the new orders (after a statement download brought some).</param>
    Public Sub New(k_api As IDispozitiiApi, k_gate As ReauthGate, k_session As SessionContext, Optional k_mainBar As KBotCaptionBar = Nothing,
                   Optional k_startNew As Boolean = False)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_session)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _session = k_session
        _mainBar = k_mainBar
        If k_startNew Then _listKind = ListKind.Found
        _idSubunitate = k_session.IdSubunitate
        ShowSubunits()
        Dim k_year As String = " · " & _session.An.ToString(CultureInfo.InvariantCulture)
        capBar.Text = "K-BOT — " & Title & k_year
        Text = capBar.Text
    End Sub

    ' UI boundary: the first reading starts when the window is on screen.
    Protected Overrides Async Sub OnShown(e As EventArgs)
        Try
            MyBase.OnShown(e)
            If _session Is Nothing Then Return
            If Not _idSubunitate.HasValue Then
                KBotMessage.Show(Me, "Alegeți o subunitate în bara de titlu a ferestrei.", Title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Await ReloadAsync(0).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.OnShown", ex)
        End Try
    End Sub

    ' ── Reading ─────────────────────────────────────────────────────────────────

    ' Runs one piece of server work: the ribbon is dimmed meanwhile, a refusal is shown as the server wrote it. False = it failed.
    Private Async Function GuardAsync(k_work As Func(Of Task), k_failed As String) As Task(Of Boolean)
        _busy = True
        RaiseRibbon()
        UseWaitCursor = True
        Try
            Await k_work().ConfigureAwait(True)
            Return True
        Catch ex As ApiException
            GlobalErrorLog.Write("DispozitiiForm.GuardAsync", ex)
            KBotMessage.Show(Me, ex.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.GuardAsync", ex)
            KBotMessage.Show(Me, k_failed & " Detalii în jurnalul de erori.", Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            _busy = False
            If Not IsDisposed Then
                UseWaitCursor = False
                RaiseRibbon()
            End If
        End Try
    End Function

    ' Reads the context and the list of the kind chosen, builds the tree and shows the order chosen (k_selectId = an existing one to select; 0 = the first).
    Private Async Function ReloadAsync(k_selectId As Integer) As Task
        ClearOrder()
        ClearTree()
        _context = Nothing
        If Not _idSubunitate.HasValue Then Return
        Dim k_sid As Integer = _idSubunitate.Value
        Dim k_read As Boolean = Await GuardAsync(
            Async Function() As Task
                _context = Await _gate.RunAsync(Function() _api.GetDispozitiiContextAsync(k_sid, CancellationToken.None)).ConfigureAwait(True)
                If _listKind = ListKind.Existing Then
                    _rows = Await _gate.RunAsync(Function() _api.GetDispozitiiAsync(k_sid, _session.An, CancellationToken.None)).ConfigureAwait(True)
                Else
                    Dim k_lines = Await _gate.RunAsync(Function() _api.GetDispozitiiExtraseAsync(CancellationToken.None)).ConfigureAwait(True)
                    ' The statement knows the source, not the subunit: the list is the one of the sector+source and year.
                    _found = k_lines.FaraDispozitie.Where(
                        Function(k_n) String.Equals(k_n.Ccb, _context.Ccb, StringComparison.OrdinalIgnoreCase) AndAlso
                                      k_n.Data.HasValue AndAlso k_n.Data.Value.Year = _session.An).ToList()
                End If
            End Function, "Dispozițiile nu au putut fi citite.").ConfigureAwait(True)
        If Not k_read OrElse IsDisposed Then Return
        FillChapters()
        Dim k_node As AdvancedTreeControl.TreeItem = BuildTree(k_selectId)
        If k_node IsNot Nothing Then Await ShowNodeAsync(k_node).ConfigureAwait(True)
        RaiseRibbon()
    End Function

    ' ── Showing ─────────────────────────────────────────────────────────────────

    Private Sub ClearOrder()
        _filling = True
        Try
            _current = Nothing
            _currentFound = Nothing
            _dirty = False
            txtNumar.Text = String.Empty
            dtpData.Value = DefaultDate()
            txtCcb.Text = String.Empty
            cboCap.SelectedIndex = -1
            gridDisp.ClearRows()
        Finally
            _filling = False
        End Try
    End Sub

    Private Function DefaultDate() As Date
        If _session Is Nothing Then Return Date.Today
        Return If(Date.Today.Year = _session.An, Date.Today, New Date(_session.An, 1, 1))
    End Function

    Private Sub FillChapters()
        _filling = True
        Try
            cboCap.Items.Clear()
            If _context Is Nothing Then Return
            For Each k_cap As String In _context.Capitole
                cboCap.Items.Add(k_cap)
            Next
        Finally
            _filling = False
        End Try
    End Sub

    ' Puts the chapter in the combo; one that the subunit no longer has (an old order) is added so that it can be shown.
    Private Sub SelectChapter(k_cap As String)
        Dim k_index As Integer = -1
        For k_i As Integer = 0 To cboCap.Items.Count - 1
            If String.Equals(Convert.ToString(cboCap.Items(k_i), CultureInfo.InvariantCulture), k_cap, StringComparison.Ordinal) Then k_index = k_i
        Next
        If k_index < 0 AndAlso Not String.IsNullOrEmpty(k_cap) Then k_index = cboCap.Items.Add(k_cap)
        cboCap.SelectedIndex = k_index
    End Sub

    Private Function SelectedChapter() As String
        If cboCap.SelectedIndex < 0 Then Return String.Empty
        Return Convert.ToString(cboCap.Items(cboCap.SelectedIndex), CultureInfo.InvariantCulture)
    End Function

    ' An existing order: read, header filled, its lines in the grid.
    Private Async Function ShowExistingAsync(k_idDisp As Integer) As Task
        ClearOrder()
        Dim k_read As Dispozitie = Nothing
        If Not Await GuardAsync(
            Async Function() As Task
                k_read = Await _gate.RunAsync(Function() _api.GetDispozitieAsync(k_idDisp, CancellationToken.None)).ConfigureAwait(True)
            End Function, "Dispoziția nu a putut fi citită.").ConfigureAwait(True) Then Return
        If IsDisposed Then Return
        _current = k_read
        _filling = True
        Try
            txtNumar.Text = k_read.Numar
            dtpData.Value = k_read.Data
            txtCcb.Text = k_read.Ccb
            SelectChapter(k_read.Cap)
        Finally
            _filling = False
        End Try
        FillGrid()
    End Function

    ' An order found only in the statements: the header is filled, the grid waits for «Adauga».
    Private Sub ShowFound(k_found As DispozitieNoua)
        ClearOrder()
        _currentFound = k_found
        _filling = True
        Try
            txtNumar.Text = k_found.Numar
            If k_found.Data.HasValue Then dtpData.Value = k_found.Data.Value
            txtCcb.Text = k_found.Ccb
            If _context IsNot Nothing AndAlso _context.Capitole.Count = 1 Then SelectChapter(_context.Capitole(0))
        Finally
            _filling = False
        End Try
    End Sub

    ' ── Subunit and closing ─────────────────────────────────────────────────────

    ' The window's selector holds the choices of the application's one.
    Private Sub ShowSubunits()
        If _mainBar Is Nothing Then Return
        Dim k_items As IReadOnlyList(Of KeyValuePair(Of String, String)) = _mainBar.GetSelectorItems(KBotCaptionBar.SelectorSubunit)
        Dim k_key As String = _mainBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit)
        If Not k_items.Any(Function(k_p) String.Equals(k_p.Key, k_key, StringComparison.Ordinal)) Then k_key = Nothing
        capBar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_items, k_key, p_showSingleChoice:=True)
    End Sub

    ' True = there is nothing unsaved, or the operator gave it up.
    Private Function MayLeave() As Boolean
        If _mode = PageMode.View OrElse Not _dirty Then Return True
        Return KBotMessage.Show(Me, "Renunțați la modificările nesalvate?", Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function

    ' UI boundary (event handler).
    Private Async Sub CapBar_SelectorChanged(sender As Object, e As CaptionSelectorChangedEventArgs) Handles capBar.SelectorChanged
        Try
            If _session Is Nothing OrElse _mainBar Is Nothing OrElse _switching OrElse _busy OrElse
               Not String.Equals(e.Selector, KBotCaptionBar.SelectorSubunit, StringComparison.Ordinal) Then Return
            If String.Equals(e.Key, capBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit), StringComparison.Ordinal) Then Return
            If Not MayLeave() Then Return
            _switching = True
            Try
                EndEditing()
                _mainBar.PickSelector(KBotCaptionBar.SelectorSubunit, e.Key)
                If IsDisposed OrElse Not String.Equals(_mainBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit), e.Key, StringComparison.Ordinal) Then Return
                _idSubunitate = _session.IdSubunitate
                capBar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, e.Key)
                Await ReloadAsync(0).ConfigureAwait(True)
            Finally
                _switching = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.CapBar_SelectorChanged", ex)
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            If _session IsNot Nothing AndAlso e.CloseReason = CloseReason.UserClosing Then
                gridDisp.CommitPendingEdit()
                If Not MayLeave() Then e.Cancel = True
            End If
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.OnFormClosing", ex)
        End Try
    End Sub

    ' What the window works on, shown on the application's caption bar while the window is maximised.
    Private ReadOnly Property CaptionYear As Integer? Implements IPopupCaptionContext.CaptionYear
        Get
            Return If(_session Is Nothing, Nothing, CType(_session.An, Integer?))
        End Get
    End Property

    Private ReadOnly Property CaptionSubunitId As Integer? Implements IPopupCaptionContext.CaptionSubunitId
        Get
            Return _idSubunitate
        End Get
    End Property

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim k_p As ThemePalette = ThemeManager.Current.Palette
            ' The form background IS the 1px outline of the window (Padding(3)).
            BackColor = k_p.BorderColor
            For Each k_c As Control In New Control() {tlyMain, pnlWork, splitPagina, tlyAntet}
                k_c.BackColor = ThemeManager.Current.PanelBack()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
