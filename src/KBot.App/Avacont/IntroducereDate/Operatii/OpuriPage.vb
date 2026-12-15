Option Strict On
Imports System.Collections.Generic
Imports System.Diagnostics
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
''' Slices AV02-10 / AV02-14 / OP01-01 / OP02-01 -- the «OP Cod Bare» page of the «Ordine de plata» window (the Access forms OPuri and OPuri_sub): ONLY the data of the order
''' selected and the invoices it pays. The tree of the orders of the subunit and year (by month, or by supplier) stands in the WINDOW (OpuriForm.Tree.vb): the page reads the list
''' and hands it over (ListRead), and the window asks the page to show the order of the node (OpuriPage.Orders.vb). From the ribbon: «Adauga OP» / «Salveaza OP» / «Renunta» /
''' «Tipareste» (the PDF is written and handed to the window, which shows it over the data). «Modifica» and «Sterge» are on the node of the order (right click).
''' Like Access, while an order is added or modified the tree is locked and the fields open. The amount paid is typed PER INVOICE (the grids of the invoices),
''' never above what is left to pay on that invoice; the total of the order is their total (with none ticked the value is typed). An order that is not locked can be
''' deleted from its node. The rules (lock, closed period, numbering, limits) are the server's; the page tells the operator what the server refused.
''' The angajament code and the indicator are shown, never typed (they change only in the association of the angajamente with the partners).
''' </summary>
Partial Public Class OpuriPage
    Implements IThemedControl, IRibbonActionsView

    Private Enum PageMode
        View
        Add
        Edit
    End Enum

    Private Const DateFormat As String = "dd.MM.yyyy"
    Private Const ViewAsociate As String = "asociate"
    Private Const ViewNeasociate As String = "neasociate"
    Private Const ViewAnterior As String = "anterior"
    Private Const ColPaid As String = "platit"
    Private Const ConfirmFaraCod As String = "FARA_COD_ANGAJAMENT"

    Private _api As IOpuriApi
    Private _opApi As IOperatiiApi
    Private _gate As ReauthGate
    Private _session As SessionContext
    ' Slice AV02-16: the subunit of the title bar; Nothing on «Toate» (the list then holds the orders of every subunit).
    Private _idSubunitate As Integer?
    ' The subunit of the order on screen (or of the one being added): the one every call about that order is made for.
    Private _workSid As Integer
    Private _allSubunits As IReadOnlyList(Of Integer) = New List(Of Integer)()
    ' The subunit the classifications and the partners in the combos were read for (0 = not read).
    Private _dataSid As Integer
    Private _bound As Boolean
    Private _filling As Boolean
    Private _busy As Boolean
    Private _dirty As Boolean
    Private _mode As PageMode = PageMode.View
    Private _explanationTyped As Boolean
    Private _ibanTouched As Boolean
    Private _nextNumber As Integer
    Private _classifications As OpuriClasificatii
    Private _details As OpuriDetalii
    Private _partnerData As FacturiPartener
    Private _partners As IReadOnlyList(Of FacturiPlatiPartener) = New List(Of FacturiPlatiPartener)()
    ' A read of the details that was started before the operator moved to another order is dropped when it answers late.
    Private _detailsSeq As Integer

    Public Event RibbonStateChanged As EventHandler

    Public Sub New()
        InitializeComponent()
        InitPartnersGrid()
        SetMode(PageMode.View)
    End Sub

    ''' <summary>Hands the page what it needs and reads the list, the partners and the classifications. UI boundary: a failure is shown to the operator and logged.</summary>
    ''' <param name="k_allSubunits">Every subunit of the application's selector: on «Toate» the list of each one is read and put together (slice AV02-16).</param>
    Public Async Sub Bind(k_api As IOpuriApi, k_opApi As IOperatiiApi, k_gate As ReauthGate, k_session As SessionContext, k_idSubunitate As Integer?,
                          Optional k_allSubunits As IReadOnlyList(Of Integer) = Nothing)
        Try
            ArgumentNullException.ThrowIfNull(k_api)
            ArgumentNullException.ThrowIfNull(k_opApi)
            ArgumentNullException.ThrowIfNull(k_gate)
            ArgumentNullException.ThrowIfNull(k_session)
            _api = k_api
            _opApi = k_opApi
            _gate = k_gate
            _session = k_session
            ResetAll()
            _idSubunitate = k_idSubunitate
            _allSubunits = If(k_allSubunits, New List(Of Integer)())
            _workSid = k_idSubunitate.GetValueOrDefault()
            _bound = True
            Await LoadAllAsync(0).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.Bind", ex)
        End Try
    End Sub

    ' Bind is also called when the subunit of the window changes: what the page held for the previous one goes away first.
    Private Sub ResetAll()
        _bound = False
        _detailsSeq += 1
        _details = Nothing
        _partnerData = Nothing
        _classifications = Nothing
        _partners = New List(Of FacturiPlatiPartener)()
        _dataSid = 0
        _dirty = False
        _filling = True
        Try
            _current = Nothing
            RaiseEvent ListCleared(Me, EventArgs.Empty)
            ClearDetails()
            ClearSubunitLists()
        Finally
            _filling = False
        End Try
        SetMode(PageMode.View)
    End Sub

    Private Sub ClearDetails()
        For Each k_box As KBotTextBox In {txtNrOP, txtValoare, txtCodProgram, txtExplicatie}
            k_box.Text = String.Empty
        Next
        ClearPartners()
        gridAsociate.ClearRows()
        gridNeasociate.ClearRows()
        gridAnterior.ClearRows()
    End Sub

    ' ── Reading ─────────────────────────────────────────────────────────────────

    ''' <summary>Reads the list, the partners and the classifications; selects the order with this id (0 = the first).</summary>
    Private Async Function LoadAllAsync(k_selectId As Integer) As Task
        Try
            SetBusy(True)
            Dim k_list As OpuriLista = Await ReadListAsync().ConfigureAwait(True)
            If IsDisposed Then Return
            _nextNumber = k_list.NumarOP
            ' the window builds its tree from the list and says which order it selected
            Dim k_read As New OpuriListEventArgs(k_list.Opuri, k_selectId, _resetKind)
            _resetKind = False
            _filling = True
            Try
                RaiseEvent ListRead(Me, k_read)
            Finally
                _filling = False
            End Try
            _current = k_read.Selected
            ' On «Toate» the combos are read for the subunit of the order on screen (LoadDetailsAsync).
            If _idSubunitate.HasValue Then
                Await EnsureSubunitDataAsync(_idSubunitate.Value).ConfigureAwait(True)
                If IsDisposed Then Return
            End If
            SetBusy(False)
            If _current IsNot Nothing Then Await LoadDetailsAsync().ConfigureAwait(True) Else ClearDetailsView()
        Catch ex As ApiException
            GlobalErrorLog.Write("OpuriPage.LoadAllAsync", ex)
            If Not IsDisposed Then
                SetBusy(False)
                KBotMessage.Show(Me, ex.Message, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.LoadAllAsync", ex)
            If Not IsDisposed Then
                SetBusy(False)
                KBotMessage.Show(Me, "Ordinele de plată nu au putut fi citite. Detalii în jurnalul de erori.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Function

    ' Slice AV02-16: the orders of the subunit in force, or on «Toate» of every subunit of the selector (the list of each one is read and the lines are put
    ' together, newest first; each line says its subunit). A subunit that refuses (for instance an inactive one) is left out; when every one refuses, the first refusal is raised.
    Private Async Function ReadListAsync() As Task(Of OpuriLista)
        Try
            If _idSubunitate.HasValue Then
                Dim k_sid As Integer = _idSubunitate.Value
                Dim k_one As OpuriLista = Await _gate.RunAsync(
                    Function() _api.GetOpuriListaAsync(k_sid, _session.An, CancellationToken.None)).ConfigureAwait(True)
                For Each k_line As OpuriLinie In k_one.Opuri
                    k_line.IdSubunitate = k_sid
                Next
                Return k_one
            End If
            Dim k_lines As New List(Of OpuriLinie)()
            Dim k_first As ApiException = Nothing
            Dim k_read As Integer = 0
            For Each k_id As Integer In _allSubunits
                Dim k_cur As Integer = k_id
                Try
                    Dim k_list As OpuriLista = Await _gate.RunAsync(
                        Function() _api.GetOpuriListaAsync(k_cur, _session.An, CancellationToken.None)).ConfigureAwait(True)
                    If IsDisposed Then Return New OpuriLista()
                    For Each k_line As OpuriLinie In k_list.Opuri
                        k_line.IdSubunitate = k_cur
                        k_lines.Add(k_line)
                    Next
                    k_read += 1
                Catch ex As ApiException
                    GlobalErrorLog.Write("OpuriPage.ReadListAsync", ex)
                    If k_first Is Nothing Then k_first = ex
                End Try
            Next
            If k_read = 0 AndAlso k_first IsNot Nothing Then Throw k_first
            Return New OpuriLista() With {
                .Opuri = k_lines.OrderByDescending(Function(k_l) k_l.DataOP).ThenByDescending(Function(k_l) k_l.NrOP).ThenByDescending(Function(k_l) k_l.IdOP).ToList()}
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.ReadListAsync", ex)
            Throw
        End Try
    End Function

    ' Slice AV02-16: the classifications and the partners belong to a subunit (its source and sector): they are read again when the order on screen
    ' belongs to another one. Risky boundary: logs and throws.
    Private Async Function EnsureSubunitDataAsync(k_sid As Integer) As Task
        Try
            If k_sid <= 0 OrElse (k_sid = _dataSid AndAlso _classifications IsNot Nothing) Then Return
            Dim k_classifications As OpuriClasificatii = Await _gate.RunAsync(
                Function() _api.GetOpuriClasificatiiAsync(k_sid, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            Dim k_context As FacturiPlatiContext = Await _gate.RunAsync(
                Function() _opApi.GetFacturiPlatiContextAsync(k_sid, _session.An, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _classifications = k_classifications
            _partners = k_context.Parteneri
            _dataSid = k_sid
            _filling = True
            Try
                FillSubunitLists()
            Finally
                _filling = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.EnsureSubunitDataAsync", ex)
            Throw
        End Try
    End Function

    Private Async Function LoadDetailsAsync() As Task
        Dim k_line As OpuriLinie = _current
        If k_line Is Nothing Then
            _details = Nothing
            _workSid = _idSubunitate.GetValueOrDefault()
            ClearDetailsView()
            RaiseRibbon()
            Return
        End If
        _detailsSeq += 1
        Dim k_seq As Integer = _detailsSeq
        Try
            Dim k_sid As Integer = If(k_line.IdSubunitate > 0, k_line.IdSubunitate, _idSubunitate.GetValueOrDefault())
            Dim k_details As OpuriDetalii = Await _gate.RunAsync(
                Function() _api.GetOpuriDetaliiAsync(k_sid, _session.An, k_line.IdOP, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed OrElse k_seq <> _detailsSeq Then Return
            Await EnsureSubunitDataAsync(k_sid).ConfigureAwait(True)
            If IsDisposed OrElse k_seq <> _detailsSeq Then Return
            _workSid = k_sid
            _details = k_details
            ShowDetails(k_details)
            RaiseRibbon()
        Catch ex As ApiException
            GlobalErrorLog.Write("OpuriPage.LoadDetailsAsync", ex)
            If Not IsDisposed AndAlso k_seq = _detailsSeq Then
                KBotMessage.Show(Me, ex.Message, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.LoadDetailsAsync", ex)
            If Not IsDisposed AndAlso k_seq = _detailsSeq Then
                KBotMessage.Show(Me, "Ordinul de plată nu a putut fi citit. Detalii în jurnalul de erori.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Function

    Private Sub ClearDetailsView()
        _filling = True
        Try
            ClearDetails()
        Finally
            _filling = False
        End Try
    End Sub

    Private Sub ShowDetails(k_d As OpuriDetalii)
        _filling = True
        Try
            txtNrOP.Text = k_d.NrOP.ToString(CultureInfo.InvariantCulture)
            If k_d.DataOP.HasValue Then dtpData.Value = k_d.DataOP.Value
            txtValoare.Text = FormatAmount(k_d.Valoare)
            txtCodProgram.Text = k_d.CodProgram
            txtExplicatie.Text = k_d.Explicatie
            ShowPartners(k_d)
            FillAssociated(k_d.Asociate)
            FillOpen(gridNeasociate, k_d.NeasociateCurent)
            FillOpen(gridAnterior, k_d.NeasociateAnterior)
        Finally
            _filling = False
        End Try
    End Sub

    Private Sub FillAssociated(k_items As IReadOnlyList(Of OpuriAlocare))
        gridAsociate.BeginUpdate()
        Try
            gridAsociate.ClearRows()
            For Each k_a As OpuriAlocare In k_items
                Dim k_row As KBotDataRow = gridAsociate.AddRow()
                k_row.Tag = k_a
                k_row("numar") = k_a.Numar
                k_row("data") = FormatDate(k_a.Data)
                k_row("valoare") = k_a.Valoare
                k_row(ColPaid) = k_a.Platit
            Next
        Finally
            gridAsociate.EndUpdate()
        End Try
    End Sub

    Private Shared Sub FillOpen(k_grid As KBotDataView, k_invoices As IReadOnlyList(Of FacturaDeschisa))
        k_grid.BeginUpdate()
        Try
            k_grid.ClearRows()
            For Each k_f As FacturaDeschisa In k_invoices
                Dim k_row As KBotDataRow = k_grid.AddRow()
                k_row.Tag = k_f
                k_row("numar") = k_f.Numar
                k_row("data") = FormatDate(k_f.Data)
                k_row("fel") = k_f.Fel
                k_row("valoare") = k_f.Valoare
                k_row("rest") = k_f.Rest
                k_row(ColPaid) = 0D
            Next
        Finally
            k_grid.EndUpdate()
        End Try
    End Sub

    ' ── Modes ───────────────────────────────────────────────────────────────────

    ' Like Access (EnableDisable): while an order is added or modified the fields open and the list is locked; otherwise the fields are shut and the list works.
    Private Sub SetMode(k_mode As PageMode)
        _mode = k_mode
        Dim k_edit As Boolean = k_mode <> PageMode.View
        dtpData.Enabled = k_edit
        txtNrOP.ReadOnly = Not k_edit
        txtExplicatie.ReadOnly = Not k_edit
        txtCodProgram.ReadOnly = Not k_edit
        gridParteneri.ReadOnlyGrid = Not k_edit
        gridParteneri.Invalidate()
        gridAsociate.ReadOnlyGrid = Not k_edit
        gridNeasociate.ReadOnlyGrid = Not k_edit
        gridAnterior.ReadOnlyGrid = Not k_edit
        RefreshValueLock()
        RaiseRibbon()
    End Sub

    ' The value is typed only while no invoice carries an amount.
    Private Sub RefreshValueLock()
        txtValoare.ReadOnly = _mode = PageMode.View OrElse HasAllocations()
    End Sub

    Private Function HasAllocations() As Boolean
        Return TotalOfGrid(gridAsociate) <> 0D OrElse TotalOfGrid(gridNeasociate) <> 0D OrElse TotalOfGrid(gridAnterior) <> 0D
    End Function

    Private Shared Function TotalOfGrid(k_grid As KBotDataView) As Decimal
        Dim k_total As Decimal = 0D
        For Each k_row As KBotDataRow In k_grid.Rows
            k_total += ParseAmount(k_row(ColPaid))
        Next
        Return k_total
    End Function

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        UseWaitCursor = k_busy
        RaiseRibbon()
    End Sub

    Private Sub RaiseRibbon()
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    ' ── Ribbon ──────────────────────────────────────────────────────────────────

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this page takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    ''' <summary>A default command is about to run: the window takes its PDF away first.</summary>
    Public Event ActionPressed As EventHandler

    Private ReadOnly Property CanView As Boolean
        Get
            Return _bound AndAlso Not _busy AndAlso _mode = PageMode.View
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        Dim k_edit As Boolean = _bound AndAlso Not _busy AndAlso _mode <> PageMode.View
        ' Slice AV02-16: a new order belongs to ONE subunit, so on «Toate» the button stays dimmed (no message).
        OpuriRibbon.Answer(e, CanView AndAlso _idSubunitate.HasValue, k_edit, k_edit)
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Async Sub Actions_Add(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.AddClicked
        Try
            RaiseEvent ActionPressed(Me, EventArgs.Empty)
            Await StartAddAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.Actions_Add", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Async Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        Try
            RaiseEvent ActionPressed(Me, EventArgs.Empty)
            FlushTyped()
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.Actions_Save", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Async Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.DiscardClicked
        Try
            RaiseEvent ActionPressed(Me, EventArgs.Empty)
            FlushTyped()
            Await DiscardAsync(True).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.Actions_Discard", ex)
        End Try
    End Sub

    Public Function RibbonState(k_key As String) As ViewButtonState
        Return OpuriRibbon.StateOf(k_key, CanView AndAlso _details IsNot Nothing)
    End Function

    ' UI boundary (ribbon click, passed by the window): the page logs and tells the operator; nothing is thrown.
    Public Async Sub RunRibbon(k_key As String)
        Try
            If RibbonState(k_key) <> ViewButtonState.Enabled Then Return
            If String.Equals(k_key, OpuriRibbon.KeyPrint, StringComparison.Ordinal) Then Await PrintAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.RunRibbon", ex)
        End Try
    End Sub

    ''' <summary>Reads what is still being typed (the ribbon does not take the focus).</summary>
    Public Sub FlushTyped()
        Try
            If _mode = PageMode.View Then Return
            gridAsociate.CommitPendingEdit()
            gridNeasociate.CommitPendingEdit()
            gridAnterior.CommitPendingEdit()
            dtpData.CommitText()
            gridParteneri.CommitPendingEdit()
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.FlushTyped", ex)
            Throw
        End Try
    End Sub

    ''' <summary>True when an order is being added or modified and something was typed.</summary>
    Public ReadOnly Property HasPending As Boolean
        Get
            Return _mode <> PageMode.View AndAlso _dirty
        End Get
    End Property

    ''' <summary>Asks about the unsaved order (Yes saves, No drops it, Cancel stays). True = the caller may go on.</summary>
    Public Async Function CommitAsync() As Task(Of Boolean)
        Try
            If Not HasPending Then Return True
            FlushTyped()
            Select Case KBotMessage.Show(Me, "Ordinul de plată are modificări nesalvate. Le salvați?", "Ordine de plată", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                Case DialogResult.Yes
                    Return Await SaveAsync().ConfigureAwait(True)
                Case DialogResult.No
                    Await DiscardAsync(False).ConfigureAwait(True)
                    Return True
                Case Else
                    Return False
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.CommitAsync", ex)
            Return False
        End Try
    End Function

    ' ── Add / modify / discard ──────────────────────────────────────────────────

    Private Async Function StartAddAsync() As Task
        If _classifications IsNot Nothing AndAlso _classifications.FaraSursaCont Then
            If Not Await FixTreasuryCodeAsync().ConfigureAwait(True) Then Return
            If IsDisposed Then Return
        End If
        _detailsSeq += 1
        _details = Nothing
        _partnerData = Nothing
        _workSid = _idSubunitate.GetValueOrDefault()
        _explanationTyped = False
        _ibanTouched = False
        _filling = True
        Try
            ClearDetails()
            txtNrOP.Text = _nextNumber.ToString(CultureInfo.InvariantCulture)
            Dim k_year As Integer = _session.An
            dtpData.Value = If(Date.Today.Year = k_year, Date.Today, New Date(k_year, 1, 1))
            txtCodProgram.Text = "0000000000"
            ' the payer is the unit itself: its name and fiscal code are shown from the start (the server writes the same ones on save)
            PutCell(RowDen, ColPayer, _session.NumeUnitate)
            PutCell(RowCui, ColPayer, _session.CF)
        Finally
            _filling = False
        End Try
        _dirty = True
        SetMode(PageMode.Add)
        gridParteneri.Focus()
    End Function

    ' The subunit has no treasury code, so no IBAN of the payer can be made: the message offers (extra button) the window of the subunit, opened on «Cod trezorerie».
    ' True = the code was saved and the classifications are read again, so the order can go on.
    Private Async Function FixTreasuryCodeAsync() As Task(Of Boolean)
        Try
            Const k_text As String = "Subunitatea nu are codul de trezorerie: fără el nu se poate face IBAN-ul plătitorului."
            Dim k_conturi As IConturiApi = TryCast(_api, IConturiApi)
            Dim k_sid As Integer = _idSubunitate.GetValueOrDefault()
            If k_conturi Is Nothing OrElse k_sid <= 0 Then
                KBotMessage.Show(Me, k_text, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
            KBotMessage.ShowExtra(Me, k_text, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning, "Adaugă")
            If Not KBotMessage.LastExtraClicked Then Return False
            Dim k_sub As SubunitateInfo
            Dim k_sources As IReadOnlyList(Of ClsfCont)
            SetBusy(True)
            Try
                Dim k_all As IReadOnlyList(Of SubunitateInfo) = Await _gate.RunAsync(Function() k_conturi.GetSubunitatiAsync(CancellationToken.None)).ConfigureAwait(True)
                k_sub = k_all.FirstOrDefault(Function(k_s) k_s.IdSubunitate = k_sid)
                Dim k_nomenclator As NomenclatorConturi = Await _gate.RunAsync(Function() k_conturi.GetNomenclatorConturiAsync(CancellationToken.None)).ConfigureAwait(True)
                k_sources = k_nomenclator.SurseSector
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
            If IsDisposed Then Return False
            If k_sub Is Nothing Then
                KBotMessage.Show(Me, "Subunitatea nu a fost găsită.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
            Using k_form As New SubunitateEditForm(k_conturi, _gate, k_sub, k_sources, False) With {.FocusTreasuryCode = True}
                If k_form.ShowDialog(Me) <> DialogResult.OK Then Return False
            End Using
            If IsDisposed Then Return False
            ' the classifications carry the IBAN made from the code: read them again
            _dataSid = 0
            Await EnsureSubunitDataAsync(k_sid).ConfigureAwait(True)
            Return _classifications IsNot Nothing AndAlso Not _classifications.FaraSursaCont
        Catch ex As ApiException
            GlobalErrorLog.Write("OpuriPage.FixTreasuryCodeAsync", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.FixTreasuryCodeAsync", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Codul de trezorerie nu a putut fi completat. Detalii în jurnalul de erori.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            Return False
        End Try
    End Function

    Private Async Function StartEditAsync() As Task
        If _details Is Nothing Then Return
        If _details.Blocat Then
            KBotMessage.Show(Me, _details.Motiv & " Ordinul nu se mai poate modifica.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        _explanationTyped = True
        _ibanTouched = False
        _dirty = False
        _filling = True
        Try
            _legInd = Nothing
            ' the partner of the order becomes a choice of the list (the cell held its name as text)
            Dim k_partner As Object = _partnerPicks.FirstOrDefault(Function(k_p) _details.IdPartener.HasValue AndAlso DirectCast(DirectCast(k_p, Pick).Tag, FacturiPlatiPartener).IdPartener = _details.IdPartener.Value)
            If k_partner IsNot Nothing Then PutCell(RowDen, ColBenef, k_partner)
        Finally
            _filling = False
        End Try
        SetMode(PageMode.Edit)
        ' the lists of the accounts and of the codes of the partner on the classification the order was made on; the order keeps its own account and code
        If _details.IdPartener.HasValue Then Await LoadPartnerAsync(_details.IdPartener.Value, False, False).ConfigureAwait(True)
    End Function

    Private Async Function DiscardAsync(k_ask As Boolean) As Task
        If _mode = PageMode.View Then Return
        If k_ask AndAlso _dirty AndAlso KBotMessage.Show(Me, "Renunțați la ordinul de plată în lucru?", "Ordine de plată",
                                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        _dirty = False
        SetMode(PageMode.View)
        If _current IsNot Nothing Then
            Await LoadDetailsAsync().ConfigureAwait(True)
        Else
            ClearDetailsView()
        End If
    End Function

    ' ── The amounts on the invoices ─────────────────────────────────────────────

    ' The amount is never above what is left to pay on the invoice, never of the other sign.
    Private Sub GridPaid_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridAsociate.CellValidating, gridNeasociate.CellValidating,
        gridAnterior.CellValidating
        Try
            If Not String.Equals(e.ColumnKey, ColPaid, StringComparison.Ordinal) Then Return
            Dim k_grid As KBotDataView = DirectCast(sender, KBotDataView)
            If e.RowIndex < 0 OrElse e.RowIndex >= k_grid.Rows.Count Then Return
            Dim k_row As KBotDataRow = k_grid.Rows(e.RowIndex)
            Dim k_limit As Decimal
            Dim k_asoc As OpuriAlocare = TryCast(k_row.Tag, OpuriAlocare)
            If k_asoc IsNot Nothing Then
                ' an invoice kept only as a number from the previous year cannot be changed here
                If Not k_asoc.IdOper.HasValue Then
                    e.ProposedValue = k_asoc.Platit
                    Return
                End If
                k_limit = k_asoc.Limita
            Else
                Dim k_open As FacturaDeschisa = TryCast(k_row.Tag, FacturaDeschisa)
                If k_open Is Nothing Then Return
                k_limit = k_open.Rest
            End If
            Dim k_value As Decimal = ParseAmount(e.ProposedValue)
            e.ProposedValue = If(k_limit >= 0D, Math.Min(Math.Max(k_value, 0D), k_limit), Math.Max(Math.Min(k_value, 0D), k_limit))
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.GridPaid_CellValidating", ex)
        End Try
    End Sub

    Private Sub GridPaid_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridAsociate.CellValueChanged, gridNeasociate.CellValueChanged,
        gridAnterior.CellValueChanged
        Try
            If _filling OrElse _mode = PageMode.View OrElse Not String.Equals(e.ColumnKey, ColPaid, StringComparison.Ordinal) Then Return
            _dirty = True
            Recompose()
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.GridPaid_CellValueChanged", ex)
        End Try
    End Sub

    ' The value of the order follows the invoices; the explanation, until the operator types one, is made from their numbers.
    Private Sub Recompose()
        _filling = True
        Try
            If HasAllocations() Then
                txtValoare.Text = FormatAmount(TotalOfGrid(gridAsociate) + TotalOfGrid(gridNeasociate) + TotalOfGrid(gridAnterior))
                If Not _explanationTyped Then txtExplicatie.Text = ComposeExplanation()
            End If
        Finally
            _filling = False
        End Try
        RefreshValueLock()
    End Sub

    Private Function ComposeExplanation() As String
        Dim k_numbers As New List(Of String)()
        For Each k_grid As KBotDataView In {gridAsociate, gridNeasociate, gridAnterior}
            For Each k_row As KBotDataRow In k_grid.Rows
                If ParseAmount(k_row(ColPaid)) <> 0D Then k_numbers.Add(Convert.ToString(k_row("numar"), CultureInfo.InvariantCulture))
            Next
        Next
        Dim k_text As String = "F " & String.Join(" ", k_numbers)
        Return If(k_text.Length > 75, k_text.Substring(0, 75).TrimEnd(), k_text)
    End Function

    Private Sub TxtExplicatie_TextChanged(sender As Object, e As EventArgs) Handles txtExplicatie.TextChanged
        Try
            If _filling OrElse _mode = PageMode.View Then Return
            _explanationTyped = True
            _dirty = True
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.TxtExplicatie_TextChanged", ex)
        End Try
    End Sub

    Private Sub Fields_Changed(sender As Object, e As EventArgs) Handles txtNrOP.TextChanged, txtValoare.TextChanged, txtCodProgram.TextChanged, dtpData.ValueChanged
        If Not _filling AndAlso _mode <> PageMode.View Then _dirty = True
    End Sub

    ' ── Saving ──────────────────────────────────────────────────────────────────

    ''' <summary>Saves the order in work. True = saved (the page is back to the list).</summary>
    Private Async Function SaveAsync() As Task(Of Boolean)
        Try
            If _mode = PageMode.View OrElse _busy Then Return False
            Dim k_partner As FacturiPlatiPartener = ChosenPartner()
            Dim k_idPartner As Integer? = If(k_partner IsNot Nothing, CType(k_partner.IdPartener, Integer?), If(_details Is Nothing, Nothing, _details.IdPartener))
            If Not k_idPartner.HasValue Then
                KBotMessage.Show(Me, "Alegeți beneficiarul.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                gridParteneri.Focus()
                Return False
            End If
            Dim k_clsf As OpuriClasificatie = SelectedClassification()
            If _mode = PageMode.Add AndAlso k_clsf Is Nothing Then
                KBotMessage.Show(Me, "Alegeți clasificația plătitorului: din ea se face IBAN-ul din care se plătește.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                gridParteneri.Focus()
                Return False
            End If
            Dim k_request As New OpuriCerere() With {
                .IdSubunitate = _workSid, .An = _session.An, .IdOP = If(_mode = PageMode.Edit AndAlso _details IsNot Nothing, CType(_details.IdOP, Integer?), Nothing),
                .IdPartener = k_idPartner.Value, .DataOP = dtpData.Value.Date, .Explicatie = txtExplicatie.Text, .CodProgram = txtCodProgram.Text.Trim(),
                .IdClsf = If(k_clsf Is Nothing, Nothing, CType(k_clsf.IdClsf, Integer?))}
            Dim k_number As Integer
            If Integer.TryParse(txtNrOP.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, k_number) AndAlso k_number > 0 Then k_request.NumarOP = k_number
            k_request.IdLegInd = _legInd
            Dim k_account As PlataCont = ChosenAccount()
            If _ibanTouched AndAlso k_account IsNot Nothing Then k_request.IdCont = k_account.IdCont
            For Each k_grid As KBotDataView In {gridAsociate, gridNeasociate, gridAnterior}
                For Each k_row As KBotDataRow In k_grid.Rows
                    Dim k_paid As Decimal = ParseAmount(k_row(ColPaid))
                    If k_paid = 0D Then Continue For
                    Dim k_idOper As Integer? = Nothing
                    Dim k_asoc As OpuriAlocare = TryCast(k_row.Tag, OpuriAlocare)
                    Dim k_open As FacturaDeschisa = TryCast(k_row.Tag, FacturaDeschisa)
                    If k_asoc IsNot Nothing Then k_idOper = k_asoc.IdOper
                    If k_open IsNot Nothing Then k_idOper = k_open.IdOper
                    If k_idOper.HasValue Then k_request.Alocari.Add(New OpuriAlocareCerere() With {.IdOper = k_idOper.Value, .Platit = k_paid})
                Next
            Next
            If k_request.Alocari.Count = 0 Then k_request.Valoare = ParseAmount(txtValoare.Text)

            SetBusy(True)
            Dim k_result As OpuriRezultat = Nothing
            Try
                Do
                    Try
                        k_result = Await _gate.RunAsync(Function() _api.SalveazaOpAsync(k_request, CancellationToken.None)).ConfigureAwait(True)
                        Exit Do
                    Catch k_ex As ApiException When k_ex.StatusCode.GetValueOrDefault() = 409 AndAlso String.Equals(k_ex.Reason, "CONFIRMARE", StringComparison.Ordinal) AndAlso
                                                    Not k_request.Confirmari.Contains(ConfirmFaraCod)
                        If KBotMessage.Show(Me, k_ex.Message, "Ordine de plată", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return False
                        k_request.Confirmari.Add(ConfirmFaraCod)
                    End Try
                Loop
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
            If IsDisposed Then Return True
            ' The number shown before the save is provisional: when the real one differs, the operator is told.
            If k_request.NumarOP.HasValue AndAlso k_request.NumarOP.Value <> k_result.NrOP Then
                KBotMessage.Show(Me, $"Ordinul de plată a primit numărul {k_result.NrOP.ToString(CultureInfo.InvariantCulture)}.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            ' a new order is one of a supplier (TZ_OPuri.Tip F): the tree shows that kind, so the order just saved is there
            If _mode = PageMode.Add Then _resetKind = True
            _dirty = False
            SetMode(PageMode.View)
            Await LoadAllAsync(k_result.IdOP).ConfigureAwait(True)
            Return True
        Catch ex As ApiException
            GlobalErrorLog.Write("OpuriPage.SaveAsync", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.SaveAsync", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Ordinul de plată nu a putut fi salvat. Detalii în jurnalul de erori.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            Return False
        End Try
    End Function

    ' ── The PDF «Ordin de plata» (slice AV02-15) ────────────────────────────────

    ' The PDF of the order selected is drawn like the Access report; the window shows it over the data (slice OP02-01).
    Private Async Function PrintAsync() As Task
        Try
            If _details Is Nothing OrElse _busy Then Return
            SetBusy(True)
            Dim k_print As OpuriTiparire
            Try
                Dim k_id As Integer = _details.IdOP
                k_print = Await _gate.RunAsync(Function() _api.GetOpuriTiparireAsync(_workSid, k_id, CancellationToken.None)).ConfigureAwait(True)
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
            If IsDisposed Then Return
            If k_print.FaraCoduriBic Then
                KBotMessage.Show(Me, "Tabelul codurilor de trezorerie nu este încărcat: câmpul «La» (banca beneficiarului) rămâne gol pe ordin.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            TempPdfStore.EnsureRoot()
            Dim k_path As String = TempPdfStore.PathFor($"OP_{k_print.NrOP.ToString(CultureInfo.InvariantCulture)}_{DateTime.Now:HHmmssfff}.pdf")
            OpPdfWriter.Write(k_path, k_print)
            RaiseEvent PdfReady(Me, New OpuriPdfEventArgs(k_path))
        Catch ex As ApiException
            GlobalErrorLog.Write("OpuriPage.PrintAsync", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.PrintAsync", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Ordinul de plată nu a putut fi pregătit pentru tipărire. Detalii în jurnalul de erori.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Function

    ' ── Helpers ─────────────────────────────────────────────────────────────────

    Private Shared Function FormatDate(k_value As Date?) As String
        Return If(k_value.HasValue, k_value.Value.ToString(DateFormat, CultureInfo.InvariantCulture), String.Empty)
    End Function

    Private Shared Function FormatAmount(k_value As Decimal) As String
        Return k_value.ToString("N2", CultureInfo.CurrentCulture)
    End Function

    Private Shared Function ParseAmount(k_value As Object) As Decimal
        If k_value Is Nothing Then Return 0D
        If TypeOf k_value Is Decimal Then Return Math.Round(CDec(k_value), 2)
        If TypeOf k_value Is Double Then Return Math.Round(CDec(CDbl(k_value)), 2)
        Dim k_text As String = Convert.ToString(k_value, CultureInfo.CurrentCulture)
        If String.IsNullOrWhiteSpace(k_text) Then Return 0D
        Dim k_number As Decimal
        If Decimal.TryParse(k_text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, k_number) OrElse
           Decimal.TryParse(k_text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, k_number) Then Return Math.Round(k_number, 2)
        Return 0D
    End Function

    ' The nav list shows ONE of the three grids at a time.
    Private Sub NavFacturi_SelectionChanged(k_key As String) Handles navFacturi.SelectionChanged
        Try
            gridAsociate.Visible = String.Equals(k_key, ViewAsociate, StringComparison.Ordinal)
            gridNeasociate.Visible = String.Equals(k_key, ViewNeasociate, StringComparison.Ordinal)
            gridAnterior.Visible = String.Equals(k_key, ViewAnterior, StringComparison.Ordinal)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.NavFacturi_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub MatchNavFrame()
        Dim k_t As Integer = Math.Max(1, CInt(Math.Round(gridAsociate.BorderWidth * DeviceDpi / 96.0)))
        pnlNav.Padding = New Padding(k_t, k_t, k_t, 0)
    End Sub

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If k_scheme Is Nothing Then Return
            BackColor = k_scheme.PanelBack()
            For Each k_c As Control In New Control() {splitDreapta, tlyDetalii, tlyView, pnlView}
                k_c.BackColor = k_scheme.PanelBack()
            Next
            ' The frame of the bar of the three views: the outer border of the grids (SLICE-0130 rule).
            pnlNav.BackColor = k_scheme.OuterBorder(k_scheme.Palette.BorderColor)
            MatchNavFrame()
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.ApplyTheme", ex)
        End Try
    End Sub

End Class
