Option Strict On
Imports System.Collections.Generic
Imports System.Drawing.Drawing2D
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
''' «Sumar angajamente» (slice 0097-14, reshaped by 0097-15): the HISTORY of the list of ACTIVE angajamente as FOREXE reports it. Left: a tree of the VERSIONS
''' (a version is stored only when the list CHANGED against the previous one: a line added, gone or different; a check that finds nothing
''' new makes none), with «Sincronizeaza» in its footer (the download again) and the options of the list in its header. Right: the lines of the
''' version picked in the tree, newest picked on opening, GROUPED by angajament (the groups start folded).
''' <list type="bullet">
''' <item>On the CURRENT version (the newest) the list is put next to what K-BOT holds: ONE status column (a mark; the budget problem wins over
''' the operations one, both are in the tooltip) and the same mark on the group's row (the worst of its lines); the K-BOT figure that differs from
''' FOREXE's (the base) is drawn in red bold; the «Sincronizeaza» button lives ONLY on the group's row (an angajament is synchronised whole, never one
''' indicator), exactly as the right icon of its node in the tree does.</item>
''' <item>An OLDER version shows FOREXE's side only: today's K-BOT says nothing about that day, so nothing is compared.</item>
''' <item>The lines with reservations FOREXE = 0 are not shown (they are the inactive ones); the option of the tree header shows ONLY them.
''' The source of the title bar narrows the list to that source (<see cref="SetSursa"/>); «Toate» = every source.</item>
''' </list>
''' The view writes nothing itself: the versions are stored by the shell after each download (<c>KbotForm.SumarAngajamente.vb</c>), which tells
''' the view through <see cref="NoteSavedAsync"/>. It lives in a modal window (<see cref="SumarAngajamenteForm"/>, opened from the ribbon, tab «Angajamente», next to «Lista angajamentelor») and in the main «Sumar» view (no angajament selected, no tree, one angajament never selected there);
''' it does NOT depend on the angajament selected in the tree of the main window.
''' </summary>
Public Class SumarAngajamenteView
    Implements IThemedControl

    Private Const COL_STATUS As String = "status"
    Private Const COL_COD As String = "cod"
    Private Const COL_IND As String = "ind"
    Private Const COL_DESCRIERE As String = "descriere"
    Private Const COL_SURSA As String = "sursa"
    Private Const COL_CLSF As String = "clsf"
    Private Const COL_CB_FX As String = "cb_fx"
    Private Const COL_CB_KBOT As String = "cb_kbot"
    Private Const COL_REZ_FX As String = "rez_fx"
    Private Const COL_REZ_KBOT As String = "rez_kbot"
    Private Const COL_REC_FX As String = "rec_fx"
    Private Const COL_REC_KBOT As String = "rec_kbot"
    Private Const COL_PLT_FX As String = "plt_fx"
    Private Const COL_PLT_KBOT As String = "plt_kbot"
    Private Const COL_STARE As String = "stare"
    Private Const COL_SYNC As String = "sync"

    ' The columns that only make sense on the current version (K-BOT's side, the status, the button).
    Private Shared ReadOnly KbotColumns As String() = {COL_STATUS, COL_CB_KBOT, COL_REZ_KBOT, COL_REC_KBOT, COL_PLT_KBOT, COL_SYNC}

    ' The row of the tree-header menu.
    Private Const OPT_INACTIVE As String = "inactive"
    ' The rows of the menu of a group row.
    Private Const MENU_SYNC As String = "grp_sync"
    Private Const MENU_SELECT As String = "grp_select"

    Private Const MARK As String = "!"
    Private Const IconLogicalSize As Integer = 16
    ' A group tooltip names at most this many lines with a difference, then says how many more there are.
    Private Const MaxTipLines As Integer = 6
    ' The source selector of the title bar writes «*» for «Toate».
    Private Const SURSA_TOATE As String = "*"

    ' What a group (an angajament) is as the group row shows it: the worst status of its lines, its tooltip, whether the button is live.
    Private NotInheritable Class GroupInfo
        Public Property Cod As String = String.Empty
        Public Property Descriere As String = String.Empty
        Public Property Status As SumarStatus
        Public Property StatusTip As String = String.Empty
        Public Property CanSync As Boolean
        Public Property Exists As Boolean
        ' The source(s) of the lines of the angajament, as SS («02E»), several joined by a comma.
        Public Property Sursa As String = String.Empty
        ' The K-BOT columns whose TOTAL over the group differs from FOREXE's (drawn red bold on the group row).
        Public ReadOnly Property DiffColumns As New HashSet(Of String)(StringComparer.Ordinal)
    End Class

    ' The API already wrapped in the shell's 401 net (one re-login policy, in one place).
    Private _api As ISumarAngajamenteApi
    ' What the button of a group does: the shell queues the whole download of that angajament (as the node's right icon does).
    Private _syncAngajament As Func(Of String, Task)
    ' «Sincronizeaza» of the tree footer: the shell queues the robot that downloads the Excel again (and stores a version if something changed).
    Private _redownload As Func(Of Task)
    ' «Selecteaza in KBot» of the menu of a group: the shell brings the main window (opening it if it is not on screen) and selects the angajament in its tree.
    Private _selectInKbot As Action(Of String)

    Private _versions As New List(Of SumarAngajamenteVersiune)()
    ' The version on screen (the one picked in the tree); Nothing = none yet.
    Private _shown As SumarAngajamenteVersiune
    ' True = the version on screen is the current one (compared with K-BOT).
    Private _isCurrent As Boolean
    ' Every line of the version on screen (the grid holds the ones that pass the filters of ShownRows).
    Private _rows As New List(Of SumarAngajamenteRow)()
    Private _groups As New Dictionary(Of String, GroupInfo)(StringComparer.OrdinalIgnoreCase)
    ' Newest request wins: an answer that is not the last one asked for is thrown away.
    Private _loadId As Integer
    Private _syncing As Boolean
    Private _redownloading As Boolean
    ' The option of the tree header: True = show ONLY the inactive lines (reservations FOREXE = 0); False = only the active ones.
    Private _showInactive As Boolean
    ' True = the code, the description and the source are written only on the group row (the tree-less mode, see ShowVersions).
    Private _onlyOnGroupRow As Boolean
    ' The source of the title bar («02E»; empty or «*» = every source).
    Private _sursa As String = String.Empty

    ' The marks, drawn for the active theme (see ApplyTheme); Nothing until the theme was applied: the cell then shows «!» as text.
    Private _iconBuget As Image
    Private _iconOper As Image
    ' The colour and the font of a K-BOT figure that differs from FOREXE's (the base).
    Private _diffColor As Color = Color.Empty
    Private _diffFont As Font
    Private _plainFont As Font
    ' The background of the group rows: the surface of the view (see ApplyTheme).
    Private _groupBack As Color = Color.Empty

    ''' <summary>Designer-friendly: the page declares the view in its designer; <see cref="Bind"/> gives it what it works with.</summary>
    Public Sub New()
        InitializeComponent()
        ' The synchronise icon is the one of the tree of the main window (the right icon of a node), in the variant of the active theme.
        grid.Column(COL_SYNC).ButtonImage = FxIcons.MenuIcon()
        grid.CellTooltipTextProvider = AddressOf TooltipOf
        ShowEmpty("Versiunile listei angajamentelor active se păstrează după fiecare conectare la FOREXE.")
        lblStatus.Text = String.Empty
    End Sub

    ''' <summary>
    ''' Slice 0097-15: False = NO tree of versions (the main «Sumar» view shows the newest version only): the panel of the tree is gone, and what lived in its header and footer
    ''' («Sincronizeaza», the options of the list) is gone from the screen except the options, which move to the header of the last column (the one of the synchronise buttons).
    ''' Default True (the window of the ribbon).
    ''' </summary>
    <System.ComponentModel.DefaultValue(True)>
    Public Property ShowVersions As Boolean
        Get
            Return Not splitTree.Panel1Collapsed
        End Get
        Set(k_value As Boolean)
            splitTree.Panel1Collapsed = Not k_value
            ApplyLayout()
        End Set
    End Property

    ''' <summary>
    ''' Slice 0097-15: the compact grid, the same in the main «Sumar» view and in the window of the ribbon: «Stare» and «Clasificatia» are not shown; the code, the indicator, the description and
    ''' the source of an angajament share ONE column, «Angajament» (the column of the DESCRIPTION: it filters on the name): on the group row (two lines, taller) the name in bold over the
    ''' code and the source(s), on a line only the indicator; the status line goes under the grid, and the sums get the room the three columns left. Default False (the old layout).
    ''' </summary>
    <System.ComponentModel.DefaultValue(False)>
    Public Property CompactGrid As Boolean
        Get
            Return _onlyOnGroupRow
        End Get
        Set(k_value As Boolean)
            _onlyOnGroupRow = k_value
            ApplyLayout()
        End Set
    End Property

    ' Puts the columns, the group row, the status line and the options icon where the two switches above ask. Called by both setters (a designer writes them in any order).
    Private Sub ApplyLayout()
        Dim k_compact As Boolean = _onlyOnGroupRow
        pnlTop.Dock = If(k_compact, DockStyle.Bottom, DockStyle.Top)
        ' Without the tree the options of the list have no header to live in: they take the header of the last column.
        Dim k_sync As KBotDataColumn = grid.Column(COL_SYNC)
        Dim k_gear As Boolean = Not ShowVersions
        k_sync.HeaderRightIcon = If(k_gear, My.Resources.Resources.settings__1_, Nothing)
        k_sync.HeaderRightIconTooltip = If(k_gear, "Opțiunile listei:" & vbLf & "arată și angajamentele inactive (cu rezervări FOREXE 0).", String.Empty)
        ' The compact grid: the state and the classification are left out, and the code, the indicator, the description and the source become ONE column, «Angajament». It is the column
        ' of the DESCRIPTION (so its funnel searches the name, not the code; the groups stay on the hidden code column), wider (230 + 25 %), left aligned, its lines indented; the room
        ' comes from the sums.
        Dim k_state As KBotColumnVisibility = If(k_compact, KBotColumnVisibility.Hidden, KBotColumnVisibility.Visible)
        For Each k_col As KBotDataColumn In grid.Columns
            Select Case k_col.Key
                Case COL_STARE, COL_CLSF, COL_IND, COL_SURSA, COL_COD
                    k_col.Visible = k_state
                Case COL_DESCRIERE
                    k_col.HeaderText = If(k_compact, "Angajament", "Descriere")
                    k_col.MinWidth = If(k_compact, 190, 140)
                    k_col.Width = If(k_compact, 288, 200)
                    k_col.CellPadding = If(k_compact, New Padding(18, 0, 4, 0), New Padding(6, 0, 6, 0))
                Case COL_CB_FX, COL_CB_KBOT, COL_REZ_FX, COL_REZ_KBOT, COL_REC_FX, COL_REC_KBOT, COL_PLT_FX, COL_PLT_KBOT
                    k_col.Width = If(k_compact, 113, 100)
            End Select
        Next
        ' The group row holds two lines (the name over the code and the source).
        If grid.Groups.Count > 0 Then grid.Groups(0).HeaderHeight = If(k_compact, 40, 0)
    End Sub

    ''' <summary>Hands the view the API (already wrapped in the shell's re-login net) and the three actions it asks of the shell (see the fields). Called once by the page.</summary>
    Friend Sub Bind(k_api As ISumarAngajamenteApi,
                    k_syncAngajament As Func(Of String, Task),
                    k_redownload As Func(Of Task),
                    k_selectInKbot As Action(Of String))
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_syncAngajament)
        ArgumentNullException.ThrowIfNull(k_redownload)
        ArgumentNullException.ThrowIfNull(k_selectInKbot)
        _api = k_api
        _syncAngajament = k_syncAngajament
        _redownload = k_redownload
        _selectInKbot = k_selectInKbot
    End Sub

    ''' <summary>
    ''' The source chosen in the title bar (<c>*</c> or empty = «Toate»): the list narrows to the lines of that source (SS = sector + source).
    ''' Called by the shell when the page opens and every time the selector changes. UI boundary: logs and swallows.
    ''' </summary>
    Friend Sub SetSursa(k_ss As String)
        Try
            Dim k_new As String = If(k_ss, String.Empty).Trim()
            If String.Equals(k_new, _sursa, StringComparison.OrdinalIgnoreCase) Then Return
            _sursa = k_new
            If _shown IsNot Nothing AndAlso _rows.Count > 0 Then
                FillGrid()
                UpdateStatus(_shown, _isCurrent)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.SetSursa", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0097-15: for a view that is shown and hidden (the main «Sumar» view with no angajament selected): the versions are read only when
    ''' there are none yet (first showing, or a reading that failed); what is on screen is kept otherwise. Not bound yet = nothing to do.
    ''' </summary>
    Friend Async Function EnsureLoadedAsync() As Task
        Try
            If _api Is Nothing OrElse _versions.Count > 0 Then Return
            Await LoadVersionsAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.EnsureLoadedAsync", ex)
        End Try
    End Function

    ''' <summary>
    ''' Reads the versions from the server, fills the tree and shows one: <paramref name="k_keepId"/> when it is still there, otherwise the
    ''' newest. UI boundary: a failure is logged and shown in the view (the sentence of the error), never thrown at the caller.
    ''' </summary>
    Friend Async Function LoadVersionsAsync(Optional k_keepId As Integer = 0) As Task
        Dim k_id As Integer = Interlocked.Increment(_loadId)
        Try
            ShowEmpty("Se citesc versiunile listei angajamentelor active…")
            lblStatus.Text = String.Empty
            Dim k_list As List(Of SumarAngajamenteVersiune) = Await _api.GetSumarVersiuniAsync(CancellationToken.None).ConfigureAwait(True)
            If k_id <> _loadId Then Return

            _versions = k_list
            FillTree()
            If _versions.Count = 0 Then
                _shown = Nothing
                _rows = New List(Of SumarAngajamenteRow)()
                grid.ClearRows()
                ShowEmpty("Nu există încă nicio versiune. Prima se păstrează după conectarea la FOREXE.")
                Return
            End If

            Dim k_pick As SumarAngajamenteVersiune = _versions.FirstOrDefault(Function(k_v) k_v.IdVersiune = k_keepId)
            If k_pick Is Nothing Then k_pick = _versions(0)
            Await ShowVersionAsync(k_pick).ConfigureAwait(True)
        Catch ex As Exception
            If k_id <> _loadId Then Return
            GlobalErrorLog.Write("SumarAngajamenteView.LoadVersionsAsync", ex)
            ShowFailure(ex, "Versiunile listei angajamentelor active nu au putut fi citite.")
        End Try
    End Function

    ''' <summary>
    ''' The shell stored (or only re-checked) the list after a download: the tree is read again. The operator who is looking at an older
    ''' version stays there; one who is looking at the current version (or at nothing) is taken to the newest, so the new version appears.
    ''' </summary>
    Friend Async Function NoteSavedAsync() As Task
        Try
            Dim k_onLatest As Boolean = _shown Is Nothing OrElse _versions.Count = 0 OrElse _shown.IdVersiune = _versions(0).IdVersiune
            Await LoadVersionsAsync(If(k_onLatest, 0, _shown.IdVersiune)).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.NoteSavedAsync", ex)
        End Try
    End Function

    ''' <summary>
    ''' Slice AV23-01: a download from FOREXE has written to K-BOT: the K-BOT figures of the lines on screen are read again, in place (the
    ''' chosen version and the scroll stay). Nothing to do on an older version (FOREXE's side only) or with nothing on screen.
    ''' UI boundary: logs and tells the operator.
    ''' </summary>
    Friend Async Function RefreshKbotAsync() As Task
        Try
            If _api Is Nothing OrElse _shown Is Nothing OrElse Not _isCurrent OrElse _rows.Count = 0 Then Return
            Dim k_id As Integer = _loadId
            Dim k_codes As List(Of String) = _rows.Select(Function(k_r) k_r.Fx.CodAngajament).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            Dim k_fresh As SumarAngajamenteKbot = Await _api.GetSumarAngajamenteAsync(k_codes, CancellationToken.None).ConfigureAwait(True)
            ' Another version was asked for meanwhile: its own reading brings fresh figures.
            If k_id <> _loadId OrElse IsDisposed Then Return
            ApplyKbot(SumarAngajamenteCompare.Build(_rows.Select(Function(k_r) k_r.Fx).ToList(), k_fresh))
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.RefreshKbotAsync", ex)
            KBotMessage.Show(FindForm(), "Cifrele K-BOT din sumarul angajamentelor nu au putut fi recitite. Detalii în jurnalul de erori.",
                             "Sumar angajamente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Function

    ' The new lines take the place of the old ones, in the list and in the grid rows (a grid row carries its line in Tag).
    Private Sub ApplyKbot(k_rows As List(Of SumarAngajamenteRow))
        _rows = k_rows
        Dim k_byFx As New Dictionary(Of SumarAngajamentFx, SumarAngajamenteRow)(ReferenceEqualityComparer.Instance)
        For Each k_r As SumarAngajamenteRow In _rows
            k_byFx(k_r.Fx) = k_r
        Next
        grid.BeginUpdate()
        Try
            For Each k_gridRow As KBotDataRow In grid.Rows
                Dim k_old As SumarAngajamenteRow = TryCast(k_gridRow.Tag, SumarAngajamenteRow)
                Dim k_new As SumarAngajamenteRow = Nothing
                If k_old IsNot Nothing AndAlso k_byFx.TryGetValue(k_old.Fx, k_new) Then PutRow(k_gridRow, k_new)
            Next
            RebuildGroups()
        Finally
            grid.EndUpdate()
        End Try
        grid.Invalidate()
        If _shown IsNot Nothing Then UpdateStatus(_shown, True)
    End Sub

    ''' <summary>Tells the view the download of the Excel failed (the robot already said why on the console): the view says so too.</summary>
    Friend Sub ShowDownloadFailed(k_reason As String)
        ShowProblem(If(String.IsNullOrWhiteSpace(k_reason), "Excel-ul angajamentelor active nu a putut fi descărcat din FOREXE.",
                       "Excel-ul angajamentelor active nu a putut fi descărcat din FOREXE: " & k_reason))
    End Sub

    ''' <summary>
    ''' A sentence for the operator about the last download / storing (it failed). Versions already on screen stay: the sentence goes to
    ''' the status line, not over the list; with nothing on screen it takes the place of the list.
    ''' </summary>
    Friend Sub ShowProblem(k_sentence As String)
        Try
            If _rows.Count > 0 OrElse _versions.Count > 0 Then
                lblStatus.Text = k_sentence
                Return
            End If
            Interlocked.Increment(_loadId)
            grid.ClearRows()
            lblStatus.Text = String.Empty
            ShowEmpty(k_sentence)
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.ShowProblem", ex)
        End Try
    End Sub

    ' ApiException carries a sentence in Romanian; anything else gets the generic one.
    Private Sub ShowFailure(k_ex As Exception, k_generic As String)
        _rows = New List(Of SumarAngajamenteRow)()
        grid.ClearRows()
        ShowEmpty(If(TypeOf k_ex Is ApiException, k_ex.Message, k_generic & " Detalii în jurnalul de erori."))
    End Sub

    ' ------------------------------------------------------------------------------------------------
    ' The tree of versions
    ' ------------------------------------------------------------------------------------------------

    Private Sub FillTree()
        tree.Clear()
        Dim k_icon As Image = My.Resources.Resources.calendar
        For k_i As Integer = 0 To _versions.Count - 1
            Dim k_v As SumarAngajamenteVersiune = _versions(k_i)
            ' The date only: the hour is in the tooltip (the caption is short, the panel is narrow).
            Dim k_node As AdvancedTreeControl.TreeItem = tree.AddItem(
                "V_" & k_v.IdVersiune.ToString(CultureInfo.InvariantCulture),
                $"Versiunea {k_v.NrVersiune} · {k_v.DataVersiune:dd.MM.yyyy}~~~{k_v.NrLinii}",
                pLeftIconClosed:=k_icon, pLeftIconOpen:=k_icon)
            k_node.Tag = k_v
            k_node.Bold = (k_i = 0)
            k_node.Tooltip = NodeTooltip(k_v, k_i = 0)
        Next
        tree.Invalidate()
    End Sub

    Private Shared Function NodeTooltip(k_v As SumarAngajamenteVersiune, k_current As Boolean) As String
        Dim k_lines As New List(Of String)()
        k_lines.Add($"Versiunea {k_v.NrVersiune}" & If(k_current, " (curentă)", String.Empty))
        k_lines.Add($"Păstrată: {k_v.DataVersiune:dd.MM.yyyy HH:mm}")
        k_lines.Add($"Ultima verificare care a găsit lista așa: {k_v.UltimaVerificare:dd.MM.yyyy HH:mm}")
        k_lines.Add($"Linii: {k_v.NrLinii}")
        If k_v.NrVersiune = 1 Then
            k_lines.Add("Prima versiune păstrată.")
        Else
            k_lines.Add($"Față de versiunea anterioară: {k_v.Adaugate} adăugate, {k_v.Scoase} scoase, {k_v.Modificate} modificate.")
        End If
        If k_v.Un.Length > 0 Then k_lines.Add("Păstrată de: " & k_v.Un)
        Return String.Join(vbLf, k_lines)
    End Function

    ' UI boundary (async Sub from a tree event): logs and swallows; ShowVersionAsync shows its own failures.
    Private Async Sub Tree_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeMouseUp
        Try
            If k_node Is Nothing OrElse e.Button <> MouseButtons.Left Then Return
            Dim k_v As SumarAngajamenteVersiune = TryCast(k_node.Tag, SumarAngajamenteVersiune)
            If k_v Is Nothing OrElse (_shown IsNot Nothing AndAlso _shown.IdVersiune = k_v.IdVersiune) Then Return
            Await ShowVersionAsync(k_v).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.Tree_NodeMouseUp", ex)
        End Try
    End Sub

    ''' <summary>
    ''' «Sincronizeaza» of the tree footer (its icon and its text): the list is downloaded again from FOREXE and compared with K-BOT. UI boundary
    ''' (async Sub): logs and tells the operator. The shell does the same once a day, at connection.
    ''' </summary>
    Private Sub Tree_FooterRightIconClicked(e As MouseEventArgs) Handles tree.FooterRightIconClicked
        RedownloadAsync()
    End Sub

    ''' <summary>The download of the list again from FOREXE, as «Sincronizeaza» of the tree footer does (the ribbon's «Descarca lista» of the window calls it).</summary>
    Friend Sub Redownload()
        RedownloadAsync()
    End Sub

    ' UI boundary (async Sub): logs and tells the operator.
    Private Async Sub RedownloadAsync()
        Try
            If _redownloading OrElse _redownload Is Nothing Then Return
            _redownloading = True
            Try
                Await _redownload().ConfigureAwait(True)
            Finally
                _redownloading = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.RedownloadAsync", ex)
            KBotMessage.Show(FindForm(), "Descărcarea nu a reușit: " & ex.Message, "Sumar angajamente",
                             MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>The options icon of the tree header opens the menu of the list under it.</summary>
    Private Sub Tree_HeaderRightIconClicked(e As MouseEventArgs) Handles tree.HeaderRightIconClicked
        ShowOptionsMenu(tree, tree.HeaderRightIconRect)
    End Sub

    ' The same menu from the options icon in the header of the last column (the tree-less mode).
    Private Sub Grid_HeaderRightIconClicked(sender As Object, e As KBotColumnEventArgs) Handles grid.HeaderRightIconClicked
        ShowOptionsMenu(grid, e.IconBounds)
    End Sub

    Private Sub ShowOptionsMenu(k_owner As Control, k_anchor As Rectangle)
        Try
            ' A second press on the icon CLOSES the menu (the press already closed it, so without this guard it would reopen at once).
            If CustomPopup.ClosedJustNow Then Return
            If k_anchor.IsEmpty Then Return
            Dim k_items As New List(Of CustomPopupItem) From {
                New CustomPopupItem(OPT_INACTIVE, "Arată Angajamentele Inactive", My.Resources.Resources.cells) With {.Checked = _showInactive}}
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_items)
            AddHandler k_menu.ItemClicked, AddressOf TreeMenu_ItemClicked
            k_menu.ShowBelow(k_owner, k_anchor)
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("SumarAngajamenteView.ShowOptionsMenu", ex)
        End Try
    End Sub

    Private Sub TreeMenu_ItemClicked(sender As Object, e As CustomPopupItemEventArgs)
        Try
            Select Case e.Item.Key
                Case OPT_INACTIVE
                    _showInactive = Not _showInactive
                    If _shown IsNot Nothing AndAlso _rows.Count > 0 Then
                        FillGrid()
                        UpdateStatus(_shown, _isCurrent)
                    End If
                Case Else
                    ' No silent no-ops: a row added to the menu and forgotten here must show.
                    Throw New ArgumentException("Rând necunoscut în meniul listei: «" & e.Item.Key & "».")
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.TreeMenu_ItemClicked", ex)
            KBotMessage.Show(FindForm(), "Opțiunea nu a putut fi aplicată: " & ex.Message, "Sumar angajamente",
                             MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ------------------------------------------------------------------------------------------------
    ' One version on screen
    ' ------------------------------------------------------------------------------------------------

    ''' <summary>The lines of one version; on the current one they are put next to K-BOT, on an older one only FOREXE's side is shown.</summary>
    Private Async Function ShowVersionAsync(k_version As SumarAngajamenteVersiune) As Task
        Dim k_id As Integer = Interlocked.Increment(_loadId)
        Try
            _shown = k_version
            SelectNodeOf(k_version)
            ShowEmpty($"Se citește versiunea {k_version.NrVersiune}…")
            Dim k_full As SumarAngajamenteVersiuneCompleta = Await _api.GetSumarVersiuneAsync(k_version.IdVersiune, CancellationToken.None).ConfigureAwait(True)
            If k_id <> _loadId Then Return

            Dim k_current As Boolean = _versions.Count > 0 AndAlso _versions(0).IdVersiune = k_version.IdVersiune
            Dim k_rows As List(Of SumarAngajamenteRow)
            If k_current Then
                Dim k_coduri As List(Of String) = k_full.Linii.Select(Function(k_l) k_l.CodAngajament).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
                Dim k_kbot As SumarAngajamenteKbot = Await _api.GetSumarAngajamenteAsync(k_coduri, CancellationToken.None).ConfigureAwait(True)
                If k_id <> _loadId Then Return
                k_rows = SumarAngajamenteCompare.Build(k_full.Linii, k_kbot)
            Else
                k_rows = SumarAngajamenteCompare.BuildHistorical(k_full.Linii)
            End If
            _rows = k_rows
            _isCurrent = k_current
            _shown = k_full.Versiune
            SetKbotColumns(k_current)
            FillGrid()
            UpdateStatus(_shown, k_current)
        Catch ex As Exception
            If k_id <> _loadId Then Return
            GlobalErrorLog.Write("SumarAngajamenteView.ShowVersionAsync", ex)
            lblStatus.Text = String.Empty
            ShowFailure(ex, $"Versiunea {k_version.NrVersiune} nu a putut fi citită.")
        End Try
    End Function

    Private Sub SelectNodeOf(k_version As SumarAngajamenteVersiune)
        Dim k_key As String = "V_" & k_version.IdVersiune.ToString(CultureInfo.InvariantCulture)
        For Each k_node As AdvancedTreeControl.TreeItem In tree.Items
            If String.Equals(k_node.Key, k_key, StringComparison.Ordinal) Then
                tree.SelectAndReveal(k_node)
                Return
            End If
        Next
    End Sub

    ' K-BOT's side exists only on the current version; on an older one those columns leave the screen.
    Private Sub SetKbotColumns(k_visible As Boolean)
        Dim k_state As KBotColumnVisibility = If(k_visible, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
        For Each k_col As KBotDataColumn In grid.Columns
            If KbotColumns.Contains(k_col.Key) Then k_col.Visible = k_state
        Next
    End Sub

    ' A line of the source of the title bar (no source chosen or «Toate» = every source).
    Private Function InSursa(k_r As SumarAngajamenteRow) As Boolean
        If _sursa.Length = 0 OrElse String.Equals(_sursa, SURSA_TOATE, StringComparison.Ordinal) Then Return True
        Return String.Equals(SumarAngajamenteCompare.SursaOf(k_r.Fx), _sursa, StringComparison.OrdinalIgnoreCase)
    End Function

    ' Inactive = reservations FOREXE 0: not shown, unless the option of the tree header asks for exactly those.
    Private Shared Function IsInactive(k_r As SumarAngajamenteRow) As Boolean
        Return k_r.Fx.RezervariDefinitive = 0D
    End Function

    Private Sub FillGrid()
        Dim k_shown As List(Of SumarAngajamenteRow) = _rows.Where(Function(k_r) InSursa(k_r) AndAlso IsInactive(k_r) = _showInactive).ToList()
        grid.BeginUpdate()
        Try
            grid.ClearRows()
            For Each k_r As SumarAngajamenteRow In k_shown
                PutRow(grid.AddRow(), k_r)
            Next
            RebuildGroups()
        Finally
            grid.EndUpdate()
        End Try
        If grid.RowCount = 0 Then
            ShowEmpty(EmptyMessage())
        Else
            ShowGrid()
        End If
    End Sub

    ' Why nothing is shown: the version has no line at all, or the filters (source, inactive) left none.
    Private Function EmptyMessage() As String
        If _rows.Count = 0 Then Return "Versiunea aceasta nu are nicio linie: FOREXE nu avea angajamente active."
        Dim k_source As String = If(_sursa.Length = 0 OrElse _sursa = SURSA_TOATE, String.Empty, $" din sursa {_sursa}")
        If _showInactive Then Return $"Nicio linie inactivă{k_source}: toate au rezervări FOREXE diferite de 0."
        Return $"Nicio linie activă{k_source}: cele cu rezervări FOREXE 0 sunt ascunse (vezi opțiunile listei, în antetul arborelui)."
    End Function

    Private Shared Function StatusText(k_status As SumarStatus) As String
        Select Case k_status
            Case SumarStatus.Buget : Return "Buget"
            Case SumarStatus.Operatii : Return "Rezervări / recepții / plăți"
            Case Else : Return String.Empty
        End Select
    End Function

    Private Shared Sub PutRow(k_gridRow As KBotDataRow, k_r As SumarAngajamenteRow)
        k_gridRow.Tag = k_r
        ' The text is what the filter of the column offers; the picture (a mark) is drawn instead of it (Grid_CellFormatting).
        k_gridRow(COL_STATUS) = StatusText(k_r.Status)
        k_gridRow(COL_COD) = k_r.Fx.CodAngajament
        k_gridRow(COL_IND) = k_r.Fx.CodIndicatorAng
        k_gridRow(COL_DESCRIERE) = k_r.Fx.Descriere
        k_gridRow(COL_SURSA) = SumarAngajamenteCompare.SursaOf(k_r.Fx)
        k_gridRow(COL_CLSF) = k_r.Fx.CodIndicator
        k_gridRow(COL_CB_FX) = k_r.Fx.CreditBugetar
        k_gridRow(COL_CB_KBOT) = If(k_r.Kbot IsNot Nothing AndAlso k_r.Kbot.BugetKbot.HasValue, CObj(k_r.Kbot.BugetKbot.Value), Nothing)
        k_gridRow(COL_REZ_FX) = k_r.Fx.RezervariDefinitive
        k_gridRow(COL_REZ_KBOT) = If(k_r.Kbot IsNot Nothing, CObj(k_r.Kbot.TotalRezervari), Nothing)
        k_gridRow(COL_REC_FX) = k_r.Fx.Receptii
        k_gridRow(COL_REC_KBOT) = If(k_r.Kbot IsNot Nothing, CObj(k_r.Kbot.TotalReceptii), Nothing)
        k_gridRow(COL_PLT_FX) = k_r.Fx.Plati
        k_gridRow(COL_PLT_KBOT) = If(k_r.Kbot IsNot Nothing, CObj(k_r.Kbot.TotalPlati), Nothing)
        k_gridRow(COL_STARE) = k_r.Fx.Stare
        k_gridRow(COL_SYNC) = String.Empty
    End Sub

    ''' <summary>
    ''' What every group row shows, from the lines now in the grid: the worst status (the budget problem beats the operations one), its tooltip
    ''' (the lines with a difference, at most <see cref="MaxTipLines"/>), and whether the button is live (the angajament exists in K-BOT and something differs).
    ''' </summary>
    Private Sub RebuildGroups()
        _groups = New Dictionary(Of String, GroupInfo)(StringComparer.OrdinalIgnoreCase)
        Dim k_byCod As New Dictionary(Of String, List(Of SumarAngajamenteRow))(StringComparer.OrdinalIgnoreCase)
        For Each k_gridRow As KBotDataRow In grid.Rows
            Dim k_r As SumarAngajamenteRow = TryCast(k_gridRow.Tag, SumarAngajamenteRow)
            If k_r Is Nothing Then Continue For
            Dim k_list As List(Of SumarAngajamenteRow) = Nothing
            If Not k_byCod.TryGetValue(k_r.Fx.CodAngajament, k_list) Then
                k_list = New List(Of SumarAngajamenteRow)()
                k_byCod(k_r.Fx.CodAngajament) = k_list
            End If
            k_list.Add(k_r)
        Next

        For Each k_pair As KeyValuePair(Of String, List(Of SumarAngajamenteRow)) In k_byCod
            Dim k_info As New GroupInfo() With {
                .Cod = k_pair.Key,
                .Descriere = k_pair.Value(0).Fx.Descriere,
                .Exists = k_pair.Value.Any(Function(k_r) k_r.ExistaAngajament),
                .Sursa = String.Join(", ", k_pair.Value.Select(Function(k_r) SumarAngajamenteCompare.SursaOf(k_r.Fx)).Distinct(StringComparer.OrdinalIgnoreCase))}
            Dim k_problems As List(Of SumarAngajamenteRow) = k_pair.Value.Where(Function(k_r) k_r.Status <> SumarStatus.Ok).ToList()
            If k_problems.Count > 0 Then
                k_info.Status = CType(k_problems.Max(Function(k_r) CInt(k_r.Status)), SumarStatus)
                Dim k_lines As New List(Of String)()
                For Each k_p As SumarAngajamenteRow In k_problems.Take(MaxTipLines)
                    k_lines.Add($"Indicator {k_p.Fx.CodIndicatorAng} ({k_p.Fx.CodIndicator}):")
                    k_lines.Add(k_p.TextStatus)
                Next
                If k_problems.Count > MaxTipLines Then k_lines.Add($"… și încă {k_problems.Count - MaxTipLines} linii cu diferențe.")
                k_info.StatusTip = String.Join(vbLf, k_lines)
            End If
            k_info.CanSync = k_pair.Value.Any(Function(k_r) k_r.PoateSincroniza)
            FindTotalDifferences(k_info, k_pair.Value)
            _groups(k_pair.Key) = k_info
        Next
    End Sub

    ' The totals of the group row are the sums of the cells below it (an empty K-BOT cell adds nothing): a K-BOT total that differs from FOREXE's, to the cent, is marked.
    Private Shared Sub FindTotalDifferences(k_info As GroupInfo, k_rows As List(Of SumarAngajamenteRow))
        Dim k_withKbot As List(Of SumarAngajamenteRow) = k_rows.Where(Function(k_r) k_r.Kbot IsNot Nothing).ToList()
        If k_withKbot.Count = 0 Then Return
        If SumarAngajamenteCompare.Differ(k_rows.Sum(Function(k_r) k_r.Fx.CreditBugetar),
                                          k_withKbot.Where(Function(k_r) k_r.Kbot.BugetKbot.HasValue).Sum(Function(k_r) k_r.Kbot.BugetKbot.Value)) Then k_info.DiffColumns.Add(COL_CB_KBOT)
        If SumarAngajamenteCompare.Differ(k_rows.Sum(Function(k_r) k_r.Fx.RezervariDefinitive), k_withKbot.Sum(Function(k_r) k_r.Kbot.TotalRezervari)) Then k_info.DiffColumns.Add(COL_REZ_KBOT)
        If SumarAngajamenteCompare.Differ(k_rows.Sum(Function(k_r) k_r.Fx.Receptii), k_withKbot.Sum(Function(k_r) k_r.Kbot.TotalReceptii)) Then k_info.DiffColumns.Add(COL_REC_KBOT)
        If SumarAngajamenteCompare.Differ(k_rows.Sum(Function(k_r) k_r.Fx.Plati), k_withKbot.Sum(Function(k_r) k_r.Kbot.TotalPlati)) Then k_info.DiffColumns.Add(COL_PLT_KBOT)
    End Sub

    Private Sub UpdateStatus(k_version As SumarAngajamenteVersiune, k_current As Boolean)
        Dim k_listed As List(Of SumarAngajamenteRow) = _rows.Where(Function(k_r) InSursa(k_r) AndAlso IsInactive(k_r) = _showInactive).ToList()
        Dim k_angajamente As Integer = k_listed.Select(Function(k_r) k_r.Fx.CodAngajament).Distinct(StringComparer.OrdinalIgnoreCase).Count()
        ' What the filters keep out of the list: said, so a missing line is never a mystery.
        Dim k_other As Integer = _rows.Where(Function(k_r) InSursa(k_r) AndAlso IsInactive(k_r) <> _showInactive).Count()
        Dim k_filters As String = If(_showInactive, " · se arată doar angajamentele inactive (rezervări FOREXE 0)",
                                     If(k_other > 0, $" · {k_other} linii inactive ascunse (rezervări FOREXE 0)", String.Empty))
        If Not (_sursa.Length = 0 OrElse _sursa = SURSA_TOATE) Then k_filters &= $" · sursa {_sursa}"

        If Not k_current Then
            lblStatus.Text = $"Versiunea {k_version.NrVersiune}, așa cum o raporta FOREXE între {k_version.DataVersiune:dd.MM.yyyy HH:mm} și " &
                             $"{k_version.UltimaVerificare:dd.MM.yyyy HH:mm} · {k_listed.Count} linii, {k_angajamente} angajamente" & k_filters &
                             " · K-BOT se compară doar cu versiunea curentă."
            Return
        End If
        Dim k_buget As Integer = k_listed.Where(Function(k_r) k_r.ProblemaBuget.Length > 0).Count()
        Dim k_oper As Integer = k_listed.Select(Function(k_r) If(k_r.ProblemaOperatii.Length > 0, k_r.Fx.CodAngajament, Nothing)).
            Where(Function(k_c) k_c IsNot Nothing).Distinct(StringComparer.OrdinalIgnoreCase).Count()
        lblStatus.Text = $"Versiunea curentă: {k_version.NrVersiune} din {k_version.DataVersiune:dd.MM.yyyy HH:mm}, verificată ultima dată " &
                         $"{k_version.UltimaVerificare:dd.MM.yyyy HH:mm} · {k_listed.Count} linii, {k_angajamente} angajamente · " &
                         $"{k_buget} linii cu diferență de buget · {k_oper} angajamente cu diferențe la rezervări / recepții / plăți" & k_filters
    End Sub

    ' ------------------------------------------------------------------------------------------------
    ' Status marks, red figures, tooltips, the button of a group
    ' ------------------------------------------------------------------------------------------------

    Private Function MarkOf(k_status As SumarStatus) As Image
        Select Case k_status
            Case SumarStatus.Buget : Return _iconBuget
            Case SumarStatus.Operatii : Return _iconOper
            Case Else : Return Nothing
        End Select
    End Function

    Private Sub Grid_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles grid.CellFormatting
        Try
            Dim k_r As SumarAngajamenteRow = TryCast(e.Row?.Tag, SumarAngajamenteRow)
            If k_r Is Nothing Then Return
            Select Case e.ColumnKey
                Case COL_STATUS
                    e.CellImage = MarkOf(k_r.Status)
                Case COL_DESCRIERE
                    ' The tree-less mode: the column is the one of the angajament (its value is the name, so it filters on the name); a line shows only its indicator, in the plain font.
                    If _onlyOnGroupRow Then
                        e.Text = k_r.Fx.CodIndicatorAng
                        If e.Font IsNot Nothing Then e.Font = PlainOf(e.Font)
                    End If
                Case COL_SYNC
                    ' The button lives on the row of the group, never on a line: an angajament is synchronised whole.
                    e.HideButton = True
                Case COL_CB_KBOT
                    If k_r.Kbot IsNot Nothing AndAlso k_r.Kbot.BugetKbot.HasValue AndAlso
                       SumarAngajamenteCompare.Differ(k_r.Fx.CreditBugetar, k_r.Kbot.BugetKbot.Value) Then MarkDifference(e)
                Case COL_REZ_KBOT
                    If k_r.Kbot IsNot Nothing AndAlso SumarAngajamenteCompare.Differ(k_r.Fx.RezervariDefinitive, k_r.Kbot.TotalRezervari) Then MarkDifference(e)
                Case COL_REC_KBOT
                    If k_r.Kbot IsNot Nothing AndAlso SumarAngajamenteCompare.Differ(k_r.Fx.Receptii, k_r.Kbot.TotalReceptii) Then MarkDifference(e)
                Case COL_PLT_KBOT
                    If k_r.Kbot IsNot Nothing AndAlso SumarAngajamenteCompare.Differ(k_r.Fx.Plati, k_r.Kbot.TotalPlati) Then MarkDifference(e)
            End Select
        Catch ex As Exception
            ' UI boundary (paint): log and swallow.
            GlobalErrorLog.Write("SumarAngajamenteView.Grid_CellFormatting", ex)
        End Try
    End Sub

    ' The K-BOT figure that differs from FOREXE's (the base): red and bold (the error colour of the theme).
    Private Sub MarkDifference(e As KBotCellFormattingEventArgs)
        If Not _diffColor.IsEmpty Then e.ForeColor = _diffColor
        If e.Font Is Nothing Then Return
        e.Font = BoldOf(e.Font)
    End Sub

    ' A regular copy of a font (the code column is bold), kept like the bold one.
    Private Function PlainOf(k_font As Font) As Font
        If Not k_font.Bold Then Return k_font
        If _plainFont Is Nothing OrElse Not _plainFont.FontFamily.Equals(k_font.FontFamily) OrElse _plainFont.Size <> k_font.Size Then
            _plainFont?.Dispose()
            _plainFont = New Font(k_font, FontStyle.Regular)
        End If
        Return _plainFont
    End Function

    ' A bold copy of a font, kept (one at a time) so painting does not create a font per cell.
    Private Function BoldOf(k_font As Font) As Font
        If _diffFont Is Nothing OrElse Not _diffFont.FontFamily.Equals(k_font.FontFamily) OrElse _diffFont.Size <> k_font.Size Then
            _diffFont?.Dispose()
            _diffFont = New Font(k_font, FontStyle.Bold)
        End If
        Return _diffFont
    End Function

    ''' <summary>
    ''' The row of a group (one angajament): the worst status of its lines as a mark before the title, the title itself (code and description),
    ''' and the state of the «Sincronizeaza» button. Raised by the grid for every header band painted: it must stay cheap (the groups are cached).
    ''' </summary>
    Private Sub Grid_GroupFormatting(sender As Object, e As KBotGroupFormattingEventArgs) Handles grid.GroupFormatting
        Try
            If e.BandKind <> KBotGroupBandKind.GroupHeader Then Return
            Dim k_info As GroupInfo = Nothing
            If Not _groups.TryGetValue(e.DisplayValue, k_info) Then Return
            ' The row of a group is on the surface of the view (white on the classic scheme), not on the tinted band of the theme.
            If Not _groupBack.IsEmpty Then e.BackColor = _groupBack
            ' A K-BOT total that differs from FOREXE's: red bold, like the figure of a line.
            If _isCurrent AndAlso Not _diffColor.IsEmpty AndAlso e.Font IsNot Nothing Then
                For Each k_col As String In k_info.DiffColumns
                    e.SetAggregateStyle(k_col, _diffColor, BoldOf(e.Font))
                Next
            End If
            ' The code starts over its own column (the triangle and the status mark stay in the first one).
            e.TitleColumnKey = COL_COD
            ' The sums: 2 px inside, left and right, as in the cells of the lines.
            e.AggregatePaddingX = 2
            If _onlyOnGroupRow Then
                ' One column, two lines: the name in bold, then the code and the source(s); no title.
                e.Caption = String.Empty
                If e.Font IsNot Nothing Then e.Font = BoldOf(e.Font)
                e.SetCellText(COL_DESCRIERE, k_info.Descriere & vbLf & k_info.Cod & If(k_info.Sursa.Length > 0, " · " & k_info.Sursa, String.Empty))
            Else
                e.Caption = $"{k_info.Cod} · {k_info.Descriere}" & If(e.RowCount > 1, $"  ({e.RowCount} linii)", String.Empty)
            End If
            If Not _isCurrent Then
                e.ButtonVisible = False
                Return
            End If
            e.Image = MarkOf(k_info.Status)
            e.ImageTooltip = k_info.StatusTip
            ' The button is a menu (Actualizeaza / Selecteaza in KBot): always live, each row decides for itself.
            e.ButtonEnabled = Not _syncing
            e.ButtonTooltip = "Meniul angajamentului " & k_info.Cod & ": actualizare din FOREXE, selectare în K-BOT."
        Catch ex As Exception
            ' UI boundary (paint): log and swallow.
            GlobalErrorLog.Write("SumarAngajamenteView.Grid_GroupFormatting", ex)
        End Try
    End Sub

    Private Function TooltipOf(k_column As String, k_row As KBotDataRow) As String
        Try
            Dim k_r As SumarAngajamenteRow = TryCast(k_row?.Tag, SumarAngajamenteRow)
            If k_r Is Nothing Then Return String.Empty
            If String.Equals(k_column, COL_STATUS, StringComparison.Ordinal) Then Return k_r.TextStatus
            Return String.Empty
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.TooltipOf", ex)
            Return String.Empty
        End Try
    End Function

    ' The angajament whose menu is open (the group row the button was pressed on).
    Private _menuCod As String = String.Empty

    ' UI boundary (grid event): the button of a group row opens ITS menu (Actualizeaza / Selecteaza in KBot); logs and swallows.
    Private Sub Grid_GroupHeaderButtonClick(sender As Object, e As KBotGroupHeaderValueEventArgs) Handles grid.GroupHeaderButtonClick
        Try
            If Not String.Equals(e.ColumnKey, COL_SYNC, StringComparison.Ordinal) Then Return
            ' A second press on the button CLOSES the menu (the press already closed it, so without this guard it would reopen at once).
            If CustomPopup.ClosedJustNow Then Return
            If _syncing OrElse e.RowIndexes.Count = 0 Then Return
            Dim k_first As Integer = e.RowIndexes(0)
            If k_first < 0 OrElse k_first >= grid.Rows.Count Then Return
            Dim k_r As SumarAngajamenteRow = TryCast(grid.Rows(k_first).Tag, SumarAngajamenteRow)
            If k_r Is Nothing Then Return
            Dim k_info As GroupInfo = Nothing
            If Not _groups.TryGetValue(k_r.Fx.CodAngajament, k_info) Then Return
            _menuCod = k_r.Fx.CodAngajament
            Dim k_items As New List(Of CustomPopupItem) From {
                New CustomPopupItem(MENU_SYNC, "Actualizează", FxIcons.RefreshIcon()) With {.Enabled = k_info.CanSync},
                New CustomPopupItem(MENU_SELECT, "Selectează în K-BOT", My.Resources.Resources.Ang) With {.Enabled = _selectInKbot IsNot Nothing}}
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_items)
            AddHandler k_menu.ItemClicked, AddressOf GroupMenu_ItemClicked
            k_menu.ShowAtCursor(grid)
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.Grid_GroupHeaderButtonClick", ex)
        End Try
    End Sub

    ' UI boundary (async Sub from a popup event): logs and tells the operator.
    Private Async Sub GroupMenu_ItemClicked(sender As Object, e As CustomPopupItemEventArgs)
        Try
            Dim k_cod As String = _menuCod
            If k_cod.Length = 0 Then Return
            Select Case e.Item.Key
                Case MENU_SYNC
                    If _syncing Then Return
                    Dim k_info As GroupInfo = Nothing
                    If Not _groups.TryGetValue(k_cod, k_info) OrElse Not k_info.CanSync Then Return
                    Await SyncAsync(k_cod).ConfigureAwait(True)
                Case MENU_SELECT
                    _selectInKbot?.Invoke(k_cod)
                Case Else
                    ' No silent no-ops: a row added to the menu and forgotten here must show.
                    Throw New ArgumentException("Rând necunoscut în meniul angajamentului: «" & e.Item.Key & "».")
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.GroupMenu_ItemClicked", ex)
            KBotMessage.Show(FindForm(), "Operația nu a reușit: " & ex.Message, "Sumar angajamente",
                             MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' One angajament, downloaded again through the shell (the robot queue), then compared again: every line of it is rebuilt from a fresh
    ''' answer of the server. A line that still differs stays marked (the download may not have changed what FOREXE says).
    ''' </summary>
    Private Async Function SyncAsync(k_cod As String) As Task
        _syncing = True
        grid.Invalidate()
        Try
            Await _syncAngajament(k_cod).ConfigureAwait(True)
            Dim k_codes As New List(Of String) From {k_cod}
            Dim k_fresh As SumarAngajamenteKbot = Await _api.GetSumarAngajamenteAsync(k_codes, CancellationToken.None).ConfigureAwait(True)

            ' Only the lines of this angajament take the fresh answer, which covers nothing else.
            ApplyKbot(_rows.Select(Function(k_r) If(String.Equals(k_r.Fx.CodAngajament, k_cod, StringComparison.OrdinalIgnoreCase),
                                                    SumarAngajamenteCompare.Rebuild(k_r, k_fresh), k_r)).ToList())
        Finally
            _syncing = False
            grid.Invalidate()
        End Try
    End Function

    ' ------------------------------------------------------------------------------------------------
    ' Empty state, theme, marks
    ' ------------------------------------------------------------------------------------------------

    Private Sub ShowEmpty(k_message As String)
        lblEmpty.Text = k_message
        lblEmpty.Visible = True
        grid.Visible = False
    End Sub

    Private Sub ShowGrid()
        lblEmpty.Visible = False
        grid.Visible = True
    End Sub

    ''' <summary>
    ''' Recolours the view; the grid is <c>IThemedControl</c> itself and is handed the scheme by <c>ThemeManager.ApplyToNestedThemed</c>.
    ''' The two marks are drawn here, from the palette: «Buget» in the error colour, «Oper.» in the warning one (no colour is written in code);
    ''' a K-BOT figure that differs from FOREXE's takes the error colour too.
    ''' </summary>
    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim k_surface As Color = If(scheme.Style.UseSystemColors, SystemColors.Window, If(scheme.IsDark, scheme.Palette.SurfaceAltColor, scheme.Palette.SurfaceColor))
            BackColor = k_surface
            pnlTop.BackColor = k_surface
            splitTree.BackColor = k_surface
            splitTree.Panel1.BackColor = k_surface
            splitTree.Panel2.BackColor = k_surface
            lblStatus.BackColor = k_surface
            lblStatus.ForeColor = scheme.Palette.TextDimColor
            lblEmpty.BackColor = k_surface
            lblEmpty.ForeColor = scheme.Palette.TextDimColor
            _diffColor = scheme.Palette.ErrorColor
            _groupBack = k_surface
            grid.Column(COL_SYNC).ButtonImage = FxIcons.MenuIcon()   ' light / dark variant

            Dim k_oldBuget As Image = _iconBuget
            Dim k_oldOper As Image = _iconOper
            _iconBuget = DrawMark(scheme.Palette.ErrorColor)
            _iconOper = DrawMark(scheme.Palette.WarningColor)
            k_oldBuget?.Dispose()
            k_oldOper?.Dispose()
            grid.Invalidate()
        Catch ex As Exception
            ' UI boundary (theme cascade): log and swallow.
            GlobalErrorLog.Write("SumarAngajamenteView.ApplyTheme", ex)
        End Try
    End Sub

    ' A filled circle with a white «!», 16 logical px at the screen's DPI.
    Private Function DrawMark(k_color As Color) As Image
        Dim k_size As Integer = Math.Max(12, CInt(Math.Round(IconLogicalSize * DeviceDpi / 96.0)))
        Dim k_bmp As New Bitmap(k_size, k_size)
        Try
            Using k_g As Graphics = Graphics.FromImage(k_bmp)
                k_g.SmoothingMode = SmoothingMode.AntiAlias
                k_g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit
                Using k_brush As New SolidBrush(k_color)
                    k_g.FillEllipse(k_brush, 0, 0, k_size - 1, k_size - 1)
                End Using
                Using k_font As New Font("Segoe UI", k_size * 0.62F, FontStyle.Bold, GraphicsUnit.Pixel)
                    Using k_format As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                        k_g.DrawString(MARK, k_font, Brushes.White, New RectangleF(0, 0, k_size, k_size + 1), k_format)
                    End Using
                End Using
            End Using
            Return k_bmp
        Catch
            k_bmp.Dispose()
            Throw
        End Try
    End Function

    ' The designer file owns Dispose(disposing): the marks are let go from the Disposed event instead.
    Private Sub SumarAngajamenteView_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        Try
            _iconBuget?.Dispose()
            _iconOper?.Dispose()
            _diffFont?.Dispose()
            _plainFont?.Dispose()
            _plainFont = Nothing
            _iconBuget = Nothing
            _iconOper = Nothing
            _diffFont = Nothing
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteView.Disposed", ex)
        End Try
    End Sub

End Class
