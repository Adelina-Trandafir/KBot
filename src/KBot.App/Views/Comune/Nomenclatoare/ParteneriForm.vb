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
''' «Adaugare / editare parteneri» (slice 0087-02, operator 26.09.2026): the Access partner form
''' with the list turned into a tree on the left (code in the first column, name in the second,
''' search in the header) and the partner's details on the right, with its «Coduri angajament»
''' typed straight in the grid (Insert adds a row, «✕» removes one). A new partner goes into the unit of the working sector-source.
''' <para>Leaving the fiscal code (or Enter) asks ANAF and fills the name and address. The partner's accounts, codes and
''' balances are in <c>Conturi</c>, <c>Coduri</c> and <c>Solduri</c>.</para>
''' <para>SLICE-AV20-12: the list header selects one exclusive supplier, partner or natural-person filter.</para>
''' <para>Slice 0093-06: a modal window of the main window (the size of «Operatii contabile»); its buttons stay in the ribbon.</para>
''' </summary>
Public Class ParteneriForm
    Implements IViewRibbon, IKeepsMinimumWidth, IRibbonActionsView

    Friend Const RibbonSterge As String = "parteneri_sterge"

    Private Shared ReadOnly ParteneriRibbonKeys As IReadOnlyList(Of String) = {RibbonSterge}
    Private Shared ReadOnly RomanianText As StringComparer = StringComparer.Create(CultureInfo.GetCultureInfo("ro-RO"), True)
    Private Shared ReadOnly SpareBalanceTag As New Object()

    Private Const ColClsf As String = "clasificatie"
    Private Const ColCont As String = "cont_bancar"
    Private Const ColCodAng As String = "cod_ang"
    Private Const ColCodInd As String = "cod_ind"
    Private Const ColDelete As String = "sterge"
    Private Const ColId As String = "id"
    Private Const ColIdLeg As String = "id_leg"
    Private Const DeleteCaption As String = "✕"
    ' Slice AV01-08: the balances grid (gridSolduri).
    Private Const ColSCont As String = "cont"
    Private Const ColSSid As String = "sid"
    Private Const ColSSic As String = "sic"
    Private Const ColSRpd As String = "rpd"
    Private Const ColSRpc As String = "rpc"

    Private ReadOnly _api As INomenclatoareApi
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _ss As String
    Private ReadOnly _deletedCodes As New List(Of Integer)()
    Private ReadOnly _deletedLegs As New List(Of Integer)()
    Private _catalog As ParteneriCatalog
    Private _current As Partener
    Private _currentNode As AdvancedTreeControl.TreeItem
    Private _dirty As Boolean
    Private _loading As Boolean
    Private _busy As Boolean
    Private _closeAfterSave As Boolean
    ' The fiscal code (digits only) last shown or looked up: leaving the field unchanged asks nothing.
    Private _cfChecked As String = String.Empty
    ' Slice AV01-08: the opening balances of the partner (the accounts API is Nothing = no balances section).
    Private ReadOnly _conturiApi As IConturiApi
    Private ReadOnly _session As SessionContext
    Private _conturi As Dictionary(Of Integer, KBotComboGroupedItem)
    Private _severalChapters As Boolean
    Private _soldFilling As Boolean
    ' True once the partner's balances are on screen (a failed read keeps the grid off, so an empty grid is never saved over the stored rows).
    Private _soldReady As Boolean
    Private _soldTouched As Boolean
    Private _soldVersion As Integer
    Private Enum ListGroup
        Suppliers
        Partners
        People
    End Enum

    Private Enum ListMode
        All
        NoActivity
        OpeningBalance
        Commitments
        Internal
        Scholarships
        Hidden
    End Enum

    Private _listFilter As (Category As ListGroup, Mode As ListMode) = (ListGroup.Suppliers, ListMode.All)
    Private _filterMenuClosedOnIcon As Long = -1000
    Private _withSold As New HashSet(Of Integer)()

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        BindViews()
        _gate = ReauthGate.Direct
        _ss = String.Empty
    End Sub

    ''' <param name="ss">The working sector-source; a new partner goes into its unit.</param>
    ''' <param name="conturiApi">The accounts API of the balances grid; Nothing = the window has no balances.</param>
    ''' <param name="session">The working year of the balances.</param>
    Public Sub New(api As INomenclatoareApi, gate As ReauthGate, ss As String,
                   Optional conturiApi As IConturiApi = Nothing, Optional session As SessionContext = Nothing)
        ArgumentNullException.ThrowIfNull(api)
        ArgumentNullException.ThrowIfNull(gate)
        InitializeComponent()
        BindViews()
        _api = api
        _gate = gate
        _ss = If(ss, String.Empty)
        _conturiApi = conturiApi
        _session = session
        If conturiApi Is Nothing OrElse session Is Nothing Then HideSolduri()
    End Sub

    Private Sub ParteneriForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If _api Is Nothing Then Return
            ' KBotTextField forwards TextChanged but NOT Leave (see DdfEditForm_Load).
            AddHandler txtCodFiscal.InnerTextBox.Leave, AddressOf TxtCodFiscal_Leave
            ShowPartner(Nothing)
            LoadCatalog(Nothing)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.ParteneriForm_Load", ex)
        End Try
    End Sub

    ' ── List ────────────────────────────────────────────────────────────────────

    ' UI boundary: started without await.
    Private Async Sub LoadCatalog(selectId As Integer?)
        Try
            Await LoadCatalogAsync(selectId).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.LoadCatalog", ex)
        End Try
    End Sub

    ' UI boundary: logs and shows the error; awaited by «Preia date din Access» (slice 0093-01), which needs the list read before it counts.
    Private Async Function LoadCatalogAsync(selectId As Integer?) As Task
        Try
            SetBusy(True, "Se încarcă partenerii…")
            Dim catalog As ParteneriCatalog = Await _gate.RunAsync(
                Function() _api.GetParteneriAsync(CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _catalog = catalog
            Await ReadWithSoldAsync().ConfigureAwait(True)
            If IsDisposed Then Return
            BuildTree(selectId)
            Dim selected As Partener = If(selectId.HasValue,
                catalog.Partners.FirstOrDefault(Function(p) Nullable.Equals(p.IdPartener, selectId)), Nothing)
            ShowPartner(selected)
        Catch ex As ApiException
            GlobalErrorLog.Write("ParteneriForm.LoadCatalog", ex)
            If Not IsDisposed Then ShowWarning(ex.Message, "Parteneri")
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.LoadCatalog", ex)
            If Not IsDisposed Then ShowWarning("Partenerii nu au putut fi încărcați. Detalii în jurnalul de erori.", "Parteneri")
        Finally
            If Not IsDisposed Then SetBusy(False, Nothing)
        End Try
    End Function

    ' The partners with an opening balance this year, for the «cu sold inițial» choice. A failed read leaves the choice empty and says so (the list itself still loads).
    Private Async Function ReadWithSoldAsync() As Task
        _withSold.Clear()
        If Not SoldAvailable() Then Return
        Try
            Dim k_an As Integer = _session.An
            Dim k_ids As IReadOnlyList(Of Integer) = Await _gate.RunAsync(
                Function() _conturiApi.GetParteneriCuSolduriAsync(k_an, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _withSold = New HashSet(Of Integer)(k_ids)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.ReadWithSoldAsync", ex)
            If Not IsDisposed Then ShowWarning("Partenerii cu sold inițial nu au putut fi aflați. Detalii în jurnalul de erori.", "Parteneri")
        End Try
    End Function

    Private Sub BuildTree(selectId As Integer?)
        tree.Clear()
        _currentNode = Nothing
        ' Slice 0093-02: while the partners are chosen for the ANAF synchronisation every row has a tick box.
        tree.CheckBoxes = _anafSelecting
        If _catalog Is Nothing Then Return
        Dim dimColor As Color = ThemeManager.Current.Palette.TextDimColor
        Dim severalUnits As Boolean = _catalog.Partners.Select(Function(p) p.Ss).Distinct(StringComparer.Ordinal).Count() > 1
        Dim shown As Integer = 0
        For Each p As Partener In _catalog.Partners.OrderBy(Function(x) x.Denumire, RomanianText).
                ThenBy(Function(x) x.Ss, RomanianText)
            If Not IsListed(p) Then Continue For
            Dim name As String = Escape(p.Denumire)
            If severalUnits Then name &= $" ({p.Ss})"
            Dim node As AdvancedTreeControl.TreeItem = tree.AddItem(
                $"P|{p.IdPartener}", $"<b>{Escape(p.CodPartener)}</b>~~~{name}")
            node.Tag = p
            ' Slice 0093-03: the search also finds a partner by its fiscal code, as written and as bare digits («RO 21015411» and «21015411»).
            node.SearchExtra = $"{p.CodFiscal} {NormalizeCf(p.CodFiscal)}"
            node.Tooltip = If(String.IsNullOrEmpty(p.CodFiscal), p.Denumire, $"{p.Denumire}{vbLf}CF {p.CodFiscal}")
            If p.Ascuns Then
                node.Italic = True
                node.NodeForeColor = dimColor
            End If
            If _anafSelecting Then PrepareAnafNode(node, p)
            If selectId.HasValue AndAlso p.IdPartener = selectId.Value Then
                tree.SelectAndReveal(node)
                _currentNode = node
            End If
            shown += 1
        Next
        _treeShown = shown
        UpdateTreeCaption()
        tree.Invalidate()
    End Sub

    Private Shared Function Escape(text As String) As String
        Return If(text, String.Empty).Replace("<", "‹").Replace(">", "›").Replace("~~~", "~ ~ ~")
    End Function

    Private Function IsListed(p_partner As Partener) As Boolean
        If _anafSelecting Then Return p_partner.ReprezentantFurnizor
        If p_partner.Ascuns <> (_listFilter.Mode = ListMode.Hidden) Then Return False

        Select Case _listFilter.Category
            Case ListGroup.Suppliers
                If Not p_partner.InFurnizori Then Return False
            Case ListGroup.Partners
                If p_partner.InFurnizori Then Return False
            Case ListGroup.People
                If Not p_partner.InPersoane Then Return False
        End Select

        Select Case _listFilter.Mode
            Case ListMode.NoActivity
                Return Not p_partner.Activ
            Case ListMode.OpeningBalance
                Return p_partner.IdPartener.HasValue AndAlso _withSold.Contains(p_partner.IdPartener.Value)
            Case ListMode.Commitments
                Return p_partner.AreAngajamente
            Case ListMode.Internal
                Return p_partner.Tip = "1"
            Case ListMode.Scholarships
                Return p_partner.Tip = "3"
            Case Else
                Return True
        End Select
    End Function

    Private Sub Tree_HeaderRightIconClicked(p_e As MouseEventArgs) Handles tree.HeaderRightIconClicked
        Try
            Dim anchor As Rectangle = tree.HeaderRightIconRect
            If anchor.IsEmpty OrElse _busy Then Return
            If _anafSelecting Then
                If CustomPopup.ClosedJustNow Then Return
                Dim menu As New CustomPopup(AnafMenuRows())
                AddHandler menu.ItemClicked, AddressOf AnafMenu_ItemClicked
                menu.ShowBelow(tree, anchor)
                Return
            End If
            ' The menu dismisses on mouse-down before the header icon raises its click.
            If Environment.TickCount64 - _filterMenuClosedOnIcon < 250 Then Return
            BuildFilterMenu()
            filterMenu.ShowAt(tree, tree.PointToScreen(New Point(anchor.Left, anchor.Bottom)))
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.Tree_HeaderRightIconClicked", ex)
        End Try
    End Sub

    Private Sub BuildFilterMenu()
        Dim suppliers As New KBotMenuItem("furnizori", "Furnizori", My.Resources.Resources.binvoice)
        suppliers.Items.AddRange({
            FilterItem(ListGroup.Suppliers, ListMode.All, "Toți", My.Resources.Resources.table),
            KBotMenuItem.Separator(),
            FilterItem(ListGroup.Suppliers, ListMode.NoActivity, "Fără activitate", My.Resources.Resources.stop_round),
            FilterItem(ListGroup.Suppliers, ListMode.OpeningBalance, "Cu sold inițial", My.Resources.Resources.numerar),
            FilterItem(ListGroup.Suppliers, ListMode.Commitments, "Cu angajament", My.Resources.Resources.Ang),
            KBotMenuItem.Separator(),
            FilterItem(ListGroup.Suppliers, ListMode.Hidden, "Ascunși", My.Resources.Resources.minus_red)})

        Dim partners As New KBotMenuItem("parteneri", "Parteneri", My.Resources.Resources.folder_open)
        partners.Items.AddRange({
            FilterItem(ListGroup.Partners, ListMode.All, "Toți", My.Resources.Resources.table),
            KBotMenuItem.Separator(),
            FilterItem(ListGroup.Partners, ListMode.Internal, "Interni", My.Resources.Resources.application),
            FilterItem(ListGroup.Partners, ListMode.Scholarships, "Burse", My.Resources.Resources.card),
            KBotMenuItem.Separator(),
            FilterItem(ListGroup.Partners, ListMode.Hidden, "Ascunși", My.Resources.Resources.minus_red)})

        Dim people As New KBotMenuItem("persoane", "Persoane fizice", FacturaIcons.Client(ThemeManager.Current.Palette, 20))
        people.Items.AddRange({
            FilterItem(ListGroup.People, ListMode.All, "Toți", My.Resources.Resources.table),
            KBotMenuItem.Separator(),
            FilterItem(ListGroup.People, ListMode.Scholarships, "Burse", My.Resources.Resources.card),
            KBotMenuItem.Separator(),
            FilterItem(ListGroup.People, ListMode.Hidden, "Ascunși", My.Resources.Resources.minus_red)})

        filterMenu.Items.Clear()
        filterMenu.Items.AddRange({suppliers, partners, people})
    End Sub

    Private Function FilterItem(p_group As ListGroup, p_mode As ListMode, p_text As String, p_icon As Image) As KBotMenuItem
        Dim active As Boolean = _listFilter.Category = p_group AndAlso _listFilter.Mode = p_mode
        Return New KBotMenuItem($"{p_group}_{p_mode}", p_text, p_icon) With {
            .Tag = (p_group, p_mode), .ShortcutText = If(active, "✓", String.Empty)}
    End Function

    Private Sub FilterMenu_ItemClicked(p_sender As Object, p_e As KBotMenuItemClickedEventArgs) Handles filterMenu.ItemClicked
        Try
            _listFilter = DirectCast(p_e.Item.Tag, ValueTuple(Of ListGroup, ListMode))
            BuildTree(_current?.IdPartener)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.FilterMenu_ItemClicked", ex)
        End Try
    End Sub

    Private Sub FilterMenu_Closed(p_sender As Object, p_e As EventArgs) Handles filterMenu.Closed
        If tree.IsHandleCreated AndAlso tree.RectangleToScreen(tree.HeaderRightIconRect).Contains(Control.MousePosition) Then
            _filterMenuClosedOnIcon = Environment.TickCount64
        End If
    End Sub

    Private Sub AnafMenu_ItemClicked(p_sender As Object, p_e As CustomPopupItemEventArgs)
        Try
            ApplyAnafMenu(p_e.Item.Key)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.AnafMenu_ItemClicked", ex)
        End Try
    End Sub

    Private Sub Tree_NodeMouseUp(pNode As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeMouseUp
        Try
            ' Slice 0093-02: the press of a tick box already ran (NodeChecked); it must not also load the partner for every tick.
            If _anafTickJustNow Then
                _anafTickJustNow = False
                Return
            End If
            If pNode Is Nothing OrElse pNode Is _currentNode Then Return
            Dim previous As AdvancedTreeControl.TreeItem = _currentNode
            ChangeSelection(pNode, previous)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.Tree_NodeMouseUp", ex)
        End Try
    End Sub

    ' UI boundary: asks about unsaved changes, then shows the partner.
    Private Async Sub ChangeSelection(node As AdvancedTreeControl.TreeItem, previous As AdvancedTreeControl.TreeItem)
        Try
            If Not Await ConfirmLeaveAsync().ConfigureAwait(True) Then
                If previous IsNot Nothing Then tree.SelectAndReveal(previous)
                Return
            End If
            _currentNode = node
            ShowPartner(TryCast(node.Tag, Partener))
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.ChangeSelection", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Unsaved changes: Yes saves (False when the save fails), No drops them, Cancel stays. True =
    ''' the caller may go on.
    ''' </summary>
    Private Async Function ConfirmLeaveAsync() As Task(Of Boolean)
        If _busy Then Return False
        If Not _dirty Then Return True
        Dim answer As DialogResult = KBotMessage.Show(Me, "Partenerul are modificări nesalvate." & vbLf & "Le salvați?",
                                                      "Parteneri", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
        If answer = DialogResult.Cancel Then Return False
        If answer = DialogResult.No Then Return True
        Return Await SaveAsync().ConfigureAwait(True)
    End Function

    ' ── Details ─────────────────────────────────────────────────────────────────

    ''' <summary>Fills the right side from a partner (Nothing = empty, nothing selected).</summary>
    Private Sub ShowPartner(p As Partener)
        _loading = True
        Try
            _current = p
            _deletedCodes.Clear()
            _deletedLegs.Clear()
            txtCod.Text = If(p?.CodPartener, String.Empty)
            txtCodFiscal.Text = If(p?.CodFiscal, String.Empty)
            _cfChecked = NormalizeCf(p?.CodFiscal)
            txtDenumire.Text = If(p?.Denumire, String.Empty)
            txtAdresa.Text = If(p?.Adresa, String.Empty)
            chkAscuns.Checked = p IsNot Nothing AndAlso p.Ascuns
            FillAccounts(p)
            FillCodes(p)
            ShowSolduri(p)
            FillBeneficiaries(p)
            ShowSupplier(p)
            tlyDetalii.Enabled = p IsNot Nothing
            UpdateCodesState()
            UpdateBeneficiariesState()
        Finally
            _loading = False
        End Try
        SetDirty(p IsNot Nothing AndAlso Not p.IdPartener.HasValue)
    End Sub

    Private Sub Field_TextChanged(sender As Object, e As EventArgs) _
        Handles txtCod.TextChanged, txtCodFiscal.TextChanged, txtDenumire.TextChanged,
                txtAdresa.TextChanged, chkAscuns.CheckedChanged
        Try
            If Not _loading AndAlso _current IsNot Nothing Then SetDirty(True)
            If Not _loading Then UpdateCodesState()
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.Field_TextChanged", ex)
        End Try
    End Sub

    ' ── Ribbon actions (slice 0093-05) ───────────────────────────────────────────

    Private Async Sub AddPartner()
        Try
            ' Slice 0133-01: a partner is kept per sector-source, so a new one needs a subunit.
            If _ss.Length = 0 Then
                KBotMessage.Show(Me, "Partenerul nou se adaugă pe sursa unei subunități. Închideți fereastra, alegeți o subunitate în bara de titlu și deschideți din nou «Parteneri».",
                                 "Parteneri", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Not Await ConfirmLeaveAsync().ConfigureAwait(True) Then Return
            Dim unit As Integer = If(_catalog?.Partners.FirstOrDefault(Function(p) String.Equals(p.Ss, _ss, StringComparison.Ordinal))?.IdUnitate, 0)
            Dim fresh As New Partener() With {.Ss = _ss, .IdUnitate = unit, .CodPartener = NextCode(_ss), .Tip = "1"}
            _currentNode = Nothing
            ShowPartner(fresh)
            txtCodFiscal.Focus()
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.AddPartner", ex)
        End Try
    End Sub

    ' The next free numeric code among the partners of the sector-source, three digits at least.
    Private Function NextCode(ss As String) As String
        If _catalog Is Nothing Then Return "001"
        Dim max As Integer = 0
        For Each p As Partener In _catalog.Partners.Where(Function(x) String.Equals(x.Ss, ss, StringComparison.Ordinal))
            Dim n As Integer
            If Integer.TryParse(p.CodPartener.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, n) Then max = Math.Max(max, n)
        Next
        Return (max + 1).ToString("000", CultureInfo.InvariantCulture)
    End Function

    Private Sub DiscardChanges()
        Try
            If _current Is Nothing Then Return
            Dim original As Partener = If(_current.IdPartener.HasValue,
                _catalog?.Partners.FirstOrDefault(Function(p) Nullable.Equals(p.IdPartener, _current.IdPartener)), Nothing)
            ShowPartner(original)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.DiscardChanges", ex)
        End Try
    End Sub

    Private Async Sub DeletePartner()
        Try
            If _current Is Nothing OrElse Not _current.IdPartener.HasValue OrElse _busy Then Return
            If _current.Activ Then
                KBotMessage.Show(Me, "Partenerul apare pe documente (DDF / ORD) și nu se poate șterge." & vbLf &
                                 "Bifați «Partener ascuns» ca să nu mai apară în liste.",
                                 "Ștergere partener", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If KBotMessage.Show(Me, $"Ștergeți partenerul «{_current.Denumire}»?" & vbLf & "Conturile și codurile de angajament legate de codul lui fiscal rămân.",
                                "Ștergere partener", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
            Dim id As Integer = _current.IdPartener.Value
            SetBusy(True, "Se șterge partenerul…")
            Try
                Await _gate.RunAsync(Function() _api.DeletePartenerAsync(id, CancellationToken.None)).ConfigureAwait(True)
            Finally
                If Not IsDisposed Then SetBusy(False, Nothing)
            End Try
            If IsDisposed Then Return
            _dirty = False
            LoadCatalog(Nothing)
        Catch ex As ApiException
            GlobalErrorLog.Write("ParteneriForm.DeletePartner", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Ștergere partener", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.DeletePartner", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Partenerul nu a putut fi șters. Detalii în jurnalul de erori.",
                                 "Ștergere partener", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Async Sub SavePartner()
        Try
            If _busy Then Return
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.SavePartner", ex)
        End Try
    End Sub

    ''' <summary>Writes the partner, its accounts and its codes. True = saved. Every failure is shown here.</summary>
    Private Async Function SaveAsync() As Task(Of Boolean)
        If _current Is Nothing OrElse _api Is Nothing Then Return True
        Try
            If Not gridConturi.CommitPendingEdit() Then Return False
            If Not gridCoduri.CommitPendingEdit() Then Return False
            If Not gridSolduri.CommitPendingEdit() Then Return False
            If Not gridBeneficiari.CommitPendingEdit() Then Return False
            Dim problem As String = Nothing
            Dim cf As String = NormalizeCf(txtCodFiscal.Text)
            ' A legacy duplicate (brought over from Access) stays savable while its code is unchanged.
            Dim cfChanged As Boolean = Not _current.IdPartener.HasValue OrElse
                                       Not String.Equals(cf, NormalizeCf(_current.CodFiscal), StringComparison.Ordinal)
            If txtCod.Text.Trim().Length = 0 Then
                problem = "Codul partenerului este obligatoriu."
                txtCod.Focus()
            ElseIf cf.Length = 0 AndAlso Not IsTypeTwo(_current) Then
                problem = "Codul fiscal al partenerului este obligatoriu."
                txtCodFiscal.Focus()
            ElseIf cfChanged AndAlso FiscalCodeProblem(cf) IsNot Nothing Then
                problem = FiscalCodeProblem(cf)
                txtCodFiscal.Focus()
            ElseIf txtDenumire.Text.Trim().Length = 0 Then
                problem = "Denumirea partenerului este obligatorie."
                txtDenumire.Focus()
            End If
            Dim k_accounts As List(Of PartenerCont) = If(problem Is Nothing, ReadAccounts(problem), Nothing)
            Dim codes As List(Of PartenerCod) = If(problem Is Nothing, ReadCodes(k_accounts, problem), Nothing)
            ' Slice AV01-08: the balances are sent only when the operator touched them (and they were read well).
            Dim solduri As List(Of SoldPartener) = If(problem Is Nothing AndAlso _soldReady AndAlso _soldTouched, ReadSolduri(problem), Nothing)
            Dim beneficiari As List(Of Integer) = ReadBeneficiaries()
            If problem IsNot Nothing Then
                KBotMessage.Show(Me, problem, "Salvare partener", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            Dim p As New Partener() With {
                .IdPartener = _current.IdPartener, .IdUnitate = _current.IdUnitate,
                .Ss = If(String.IsNullOrEmpty(_current.Ss), _ss, _current.Ss),
                .CodPartener = txtCod.Text.Trim(), .Tip = _current.Tip, .Grup = _current.Grup,
                .CodFiscal = txtCodFiscal.Text.Trim(), .Denumire = txtDenumire.Text.Trim(), .Conturi = k_accounts,
                .Adresa = txtAdresa.Text.Trim(), .Ascuns = chkAscuns.Checked}
            Dim request As New PartenerSaveRequest() With {.Partner = p, .Coduri = codes,
                                                            .ConturiSterse = New List(Of Integer)(_deletedAccounts),
                                                            .CoduriSterse = New List(Of Integer)(_deletedCodes),
                                                            .Beneficiari = New List(Of Integer)(beneficiari),
                                                            .LegaturiSterse = New List(Of Integer)(_deletedLegs)}
            SetBusy(True, "Se salvează partenerul…")
            Dim id As Integer
            Try
                id = Await _gate.RunAsync(Function() _api.SavePartenerAsync(request, CancellationToken.None)).ConfigureAwait(True)
            Finally
                If Not IsDisposed Then SetBusy(False, Nothing)
            End Try
            If IsDisposed Then Return True
            If solduri IsNot Nothing Then
                Dim k_an As Integer = _session.An
                Try
                    SetBusy(True, "Se salvează soldurile inițiale…")
                    Await _gate.RunAsync(Function() _conturiApi.SaveSolduriPartenerAsync(id, k_an, solduri, CancellationToken.None)).ConfigureAwait(True)
                Catch ex As ApiException
                    GlobalErrorLog.Write("ParteneriForm.SaveAsync.Solduri", ex)
                    If Not IsDisposed Then
                        KBotMessage.Show(Me, "Partenerul a fost salvat, dar soldurile inițiale nu:" & vbLf & ex.Message,
                                         "Salvare partener", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        _dirty = False
                        LoadCatalog(id)
                    End If
                    Return False
                Finally
                    If Not IsDisposed Then SetBusy(False, Nothing)
                End Try
                If IsDisposed Then Return True
            End If
            _dirty = False
            LoadCatalog(id)
            Return True
        Catch ex As ApiException
            GlobalErrorLog.Write("ParteneriForm.SaveAsync", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Salvare partener", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.SaveAsync", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Partenerul nu a putut fi salvat. Detalii în jurnalul de erori.",
                                 "Salvare partener", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            Return False
        End Try
    End Function

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            If _dirty AndAlso Not _closeAfterSave AndAlso e.CloseReason = CloseReason.UserClosing Then
                Dim answer As DialogResult = KBotMessage.Show(Me, "Partenerul are modificări nesalvate." & vbLf & "Le salvați?",
                                                              "Parteneri", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                If answer = DialogResult.Cancel Then
                    e.Cancel = True
                ElseIf answer = DialogResult.Yes Then
                    e.Cancel = True
                    SaveThenClose()
                End If
            End If
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.OnFormClosing", ex)
        End Try
    End Sub

    ' UI boundary: the save cannot be awaited inside FormClosing; the window closes after it.
    Private Async Sub SaveThenClose()
        Try
            If Await SaveAsync().ConfigureAwait(True) AndAlso Not IsDisposed Then
                _closeAfterSave = True
                Close()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.SaveThenClose", ex)
        End Try
    End Sub

    ' ── State ───────────────────────────────────────────────────────────────────

    Private Sub SetDirty(value As Boolean)
        _dirty = value
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub SetBusy(busy As Boolean, status As String)
        _busy = busy
        UseWaitCursor = busy
        If busy AndAlso status IsNot Nothing Then
            ShowProgress(status)
        ElseIf Not busy Then
            UpdateTreeCaption()
        End If
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub ShowProgress(message As String)
        tree.HeaderCaption = " " & message
    End Sub

    Private Sub ShowWarning(message As String, caption As String)
        KBotMessage.Show(Me, message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Parteneri"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return ParteneriRibbonKeys
        End Get
    End Property

    Public Function RibbonButtonState(key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If Not ParteneriRibbonKeys.Contains(key) Then Return ViewButtonState.Hidden
        If _busy Then Return ViewButtonState.Dimmed
        Return If(_current IsNot Nothing AndAlso _current.IdPartener.HasValue, ViewButtonState.Enabled, ViewButtonState.Dimmed)
    End Function

    Public Function RibbonButtonText(key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    Public Sub RunRibbonButton(key As String) Implements IViewRibbon.RunRibbonButton
        If RibbonButtonState(key) <> ViewButtonState.Enabled Then Return
        DeletePartner()
    End Sub

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this window takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        Select Case e.Action
            Case KBotRibbonAction.Add
                e.Show(Not _busy, "Adăugare", "Golește câmpurile pentru un partener nou.")
            Case KBotRibbonAction.Save
                e.Show(Not _busy AndAlso _current IsNot Nothing AndAlso _dirty, "Salvare", "Salvează partenerul și modificările din tabele.")
            Case KBotRibbonAction.Discard
                e.Show(Not _busy AndAlso _current IsNot Nothing AndAlso _dirty, "Renunță", "Renunță la modificările nesalvate ale partenerului.")
        End Select
    End Sub

    Private Sub Actions_Add(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.AddClicked
        AddPartner()
    End Sub

    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        SavePartner()
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.DiscardClicked
        Try
            DiscardChanges()
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.Actions_Discard", ex)
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim scheme As ThemeScheme = ThemeManager.Current
            Dim p As ThemePalette = scheme.Palette
            ' The form background IS the 1px outline of the window (Padding(1)).
            BackColor = p.BorderColor
            tree.BorderColor = scheme.OuterBorder(p.BorderColor)   ' SLICE-0130
            For Each c As Control In {tlyMain, pnlCard, tlyBody, tlyLeft, tlyDetalii}
                c.BackColor = scheme.PanelBack()
            Next
            lblConturi.ForeColor = p.TextColor
            lblCoduri.ForeColor = p.TextColor
            lblSolduri.ForeColor = p.TextColor
            lblBeneficiari.ForeColor = p.TextColor
            lblFurnizor.ForeColor = p.TextColor
            pnlViews.BackColor = scheme.PanelBack()
            If _catalog IsNot Nothing Then BuildTree(_current?.IdPartener)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
