Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>Which tick boxes the tree of the received invoices has: those of the view on screen beside it.</summary>
Friend Enum EFacturaTickMode
    None
    Contare
    Receptii
    Vercon
End Enum

''' <summary>
''' Slice 03EF-16 -- THE tree of the received invoices, the only one: used by the received invoices (<see cref="FacturiCumparareView"/>, also the «E-Factura» view of an
''' angajament) and by the page «Trimite la Vercon» (<see cref="VerconForm"/>). It reads the list itself and holds everything that belongs to a tree of invoices: the filters and
''' the grouping of the header menu, the search, the count and «Actualizează» of the footer, the menu of an invoice (ZIP / XML, links with a DDF, archive) and the tick
''' boxes of every view (<see cref="EFacturaTickMode"/>). The host shows what is beside the tree and hears the events.
''' </summary>
Public Class EFacturaTree
    Implements IThemedContainer

    Private Shared ReadOnly _ro As New CultureInfo("ro-RO")
    Private Shared ReadOnly _monthNames As String() = {"Ianuarie", "Februarie", "Martie", "Aprilie", "Mai", "Iunie", "Iulie",
                                                       "August", "Septembrie", "Octombrie", "Noiembrie", "Decembrie"}
    Private Const RootKey As String = "R"

    Private _api As IEFacturaApi
    Private _gate As ReauthGate
    Private ReadOnly _cts As New CancellationTokenSource()
    Private ReadOnly _nodes As New Dictionary(Of Integer, AdvancedTreeControl.TreeItem)()
    Private _rootNode As AdvancedTreeControl.TreeItem

    Private _year As Integer
    Private _idDdf As Integer?
    Private _items As New List(Of EFacturaPrimita)()
    Private _linked As New Dictionary(Of Integer, String)()
    Private _treeLoading As Boolean
    Private _loadSeq As Integer
    Private _listLoaded As Boolean
    Private _syncing As Boolean
    Private _mode As EFacturaTickMode = EFacturaTickMode.None

    ' Slice 00EF-35 -- the options of the header menu (the session's, not stored): what is shown, how the tree is grouped.
    Private _onlyWithoutOperations As Boolean
    ' Slice 03EF-14 / 0093-08 / 03EF-15: «without operations», «with operations», «without receptions», «not sent to VERCON» and the archive are one choice.
    Private _onlyWithOperations As Boolean
    Private _onlyWithoutReceptii As Boolean
    Private _onlyNotSent As Boolean
    Private _onlyNew As Boolean
    Private _groupBySupplier As Boolean
    Private _ascending As Boolean
    ' Slice 01EF-03 -- the archive: the archived invoices leave the list; the header menu can show ONLY them. Not used in the view of an angajament.
    Private _showArchived As Boolean
    Private _archived As New Dictionary(Of Integer, EFacturaArhivaRand)()
    ' Slice 0114-22 -- the view of an angajament (see AngajamentView) and the filter icon the designer gave the header.
    Private _angajamentView As Boolean
    Private _singleAssociatedSupplier As Boolean
    Private _filterIcon As Image
    ' The invoices this session brought from ANAF: only those are known to be new.
    Private ReadOnly _newIds As New HashSet(Of Integer)()

    ' ── What the host hears ─────────────────────────────────────────────────────

    ''' <summary>A read of the list begins (the host clears its old message).</summary>
    Friend Event LoadStarted()
    ''' <summary>The list was read and the tree built.</summary>
    Friend Event Loaded()
    ''' <summary>The tree was built again (filter, grouping, tick mode, list).</summary>
    Friend Event Rebuilt()
    ''' <summary>An invoice was pressed with the left button.</summary>
    Friend Event InvoicePressed(k_p As EFacturaPrimita)
    ''' <summary>The root «Toate facturile» was pressed.</summary>
    Friend Event RootPressed()
    ''' <summary>The ticks of «Contari» or of «Recepții» changed (those of «Trimite la Vercon» go straight to its view).</summary>
    Friend Event TicksChanged()
    ''' <summary>«Adaugă operații contabile» of an invoice (offered only when <see cref="OfferAccounting"/>).</summary>
    Friend Event AccountingRequested(k_p As EFacturaPrimita)
    ''' <summary>The menu changed the links of an invoice with a DDF; the list was already read again.</summary>
    Friend Event LinksChanged(k_idPrimita As Integer)
    ''' <summary>The button of a supplier in «Recepții»: propose the links of these invoices.</summary>
    Friend Event ProposalsRequested(k_invoices As List(Of EFacturaPrimita))
    ''' <summary>A line the operator must see.</summary>
    Friend Event Notice(k_text As String, k_kind As NoticeKind)
    ''' <summary>The line that tells how an update goes (the same text the footer shows).</summary>
    Friend Event SyncStatus(k_text As String)

    Public Sub New()
        InitializeComponent()
        AddHandler Disposed, AddressOf Tree_Disposed
    End Sub

    ''' <summary>Gives the tree what it needs; once, before the first read.</summary>
    Friend Sub Initialize(k_api As IEFacturaApi, k_gate As ReauthGate, k_year As Integer)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        If _api IsNot Nothing Then Throw New InvalidOperationException("EFacturaTree is already initialised.")
        _api = k_api
        _gate = k_gate
        _year = k_year
        ' Slice 03EF-13: starts grouped by supplier and showing only the invoices without operations in AVACONT (the header menu changes both).
        If Not _angajamentView Then
            _groupBySupplier = True
            _onlyWithoutOperations = True
        End If
    End Sub

    Private Sub Tree_Disposed(sender As Object, e As EventArgs)
        Try
            _cts.Cancel()
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.Tree_Disposed", ex)
        End Try
    End Sub

    ' ── What the host asks ──────────────────────────────────────────────────────

    ''' <summary>The tree itself, for what takes the generic control (the Adobe gate).</summary>
    Friend ReadOnly Property InnerTree As AdvancedTreeControl
        Get
            Return tree
        End Get
    End Property

    Friend ReadOnly Property Items As IReadOnlyList(Of EFacturaPrimita)
        Get
            Return _items
        End Get
    End Property

    Friend ReadOnly Property ListLoaded As Boolean
        Get
            Return _listLoaded
        End Get
    End Property

    Friend ReadOnly Property IdDdf As Integer?
        Get
            Return _idDdf
        End Get
    End Property

    ''' <summary>The invoice the host shows: the one a rebuild keeps selected (0 = none).</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Friend Property CurrentId As Integer

    ''' <summary>The detail of the invoice shown, when the host read it: the menu offers to take off its manual links.</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Friend Property Detail As EFacturaPrimitaDetaliu

    ''' <summary>The root «Toate facturile» is the chosen row (the host shows the list).</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Friend Property RootSelected As Boolean

    ''' <summary>The host has the view «Contari»: the menu of an invoice offers «Adaugă operații contabile».</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Friend Property OfferAccounting As Boolean

    Friend ReadOnly Property HasRoot As Boolean
        Get
            Return _rootNode IsNot Nothing
        End Get
    End Property

    ''' <summary>Slice 0114-22: the view of an angajament has no options button in the tree header.</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Friend Property AngajamentView As Boolean
        Get
            Return _angajamentView
        End Get
        Set(k_value As Boolean)
            If _angajamentView = k_value Then Return
            _angajamentView = k_value
            ' The designer sets the icon of the header before this property: keep it, to give it back.
            If k_value AndAlso tree.HeaderRightIcon IsNot Nothing Then _filterIcon = tree.HeaderRightIcon
            tree.HeaderRightIcon = If(k_value, Nothing, _filterIcon)
        End Set
    End Property

    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Friend Property AngajamentCode As String

    ''' <summary>The tick boxes of the view beside the tree. A change builds the tree again.</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Friend Property TickMode As EFacturaTickMode
        Get
            Return _mode
        End Get
        Set(k_value As EFacturaTickMode)
            If _mode = k_value Then Return
            _mode = k_value
            tree.CheckBoxes = k_value <> EFacturaTickMode.None
            If _items.Count > 0 Then Rebuild()
            If k_value = EFacturaTickMode.Vercon AndAlso _listLoaded Then
                Dim k_ignored As Task = OpenVerconAsync()   ' never throws: it reports into the view
            End If
        End Set
    End Property

    Private ReadOnly Property InContare As Boolean
        Get
            Return _mode = EFacturaTickMode.Contare
        End Get
    End Property

    Private ReadOnly Property InReceptii As Boolean
        Get
            Return _mode = EFacturaTickMode.Receptii
        End Get
    End Property

    Private ReadOnly Property InVercon As Boolean
        Get
            Return _mode = EFacturaTickMode.Vercon
        End Get
    End Property

    Friend Function HoldsInvoice(k_idPrimita As Integer) As Boolean
        Return _nodes.ContainsKey(k_idPrimita)
    End Function

    ''' <summary>The invoice as the LIST holds it (only the list carries NrOperatii); Nothing when it is not in it.</summary>
    Friend Function Find(k_idPrimita As Integer) As EFacturaPrimita
        Return _items.FirstOrDefault(Function(k_p) k_p.IdPrimita = k_idPrimita)
    End Function

    Friend Function IsArchived(k_idPrimita As Integer) As Boolean
        Return _archived.ContainsKey(k_idPrimita)
    End Function

    ' ── Reading ─────────────────────────────────────────────────────────────────

    ''' <summary>
    ''' (Re)reads the list: of the DDF <paramref name="k_idDdf"/>, or Nothing for every received invoice of the year. A failure becomes a <see cref="Notice"/>; nothing is thrown.
    ''' </summary>
    Friend Async Function LoadAsync(k_idDdf As Integer?) As Task
        Try
            If _api Is Nothing Then Return
            _idDdf = k_idDdf
            Dim k_angajamentCode As String = AngajamentCode
            RaiseEvent LoadStarted()
            Dim k_mySeq As Integer = Interlocked.Increment(_loadSeq)
            Dim k_year As Integer? = If(Not k_idDdf.HasValue AndAlso _year > 0, CType(_year, Integer?), Nothing)
            ' With a DDF the server answers only the invoices linked to it (by the supplier or by hand); without one, those of the year.
            Dim k_list As List(Of EFacturaPrimita) = Await _gate.RunAsync(
                Function() _api.GetPrimiteAsync(k_year, Nothing, Nothing, k_idDdf, _cts.Token)).ConfigureAwait(True)
            Dim k_linkedIds As New Dictionary(Of Integer, String)()
            If k_idDdf.HasValue Then
                For Each k_p As EFacturaPrimita In k_list
                    k_linkedIds(k_p.IdPrimita) = k_p.Legatura
                Next
            End If
            Dim k_singleAssociatedSupplier As Boolean = False
            If _angajamentView AndAlso k_idDdf.HasValue Then
                If IsDisposed OrElse k_mySeq <> _loadSeq Then Return
                k_singleAssociatedSupplier = Await HasSingleAssociatedSupplierAsync(k_angajamentCode, k_idDdf.Value, k_list).ConfigureAwait(True)
            End If
            Dim k_archive As Dictionary(Of Integer, EFacturaArhivaRand) = Await ReadArchiveAsync().ConfigureAwait(True)
            If Not _angajamentView Then Await _sendings.ReadAsync(_api, _gate, _cts.Token).ConfigureAwait(True)
            If IsDisposed OrElse k_mySeq <> _loadSeq Then Return
            _items = k_list
            _singleAssociatedSupplier = k_singleAssociatedSupplier
            _archived = k_archive
            _listLoaded = True
            _linked = k_linkedIds
            Rebuild()
            If _onlyNotSent AndAlso Not _sendings.Known Then RaiseEvent Notice(VerconStariNecitite, NoticeKind.Error)
            RaiseEvent Loaded()
            VerconListRead()
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("EFacturaTree.LoadAsync", ex)
            RaiseEvent Notice(ex.Message, NoticeKind.Error)
        Catch ex As Exception
            ' UI boundary (called from handlers): log and tell the operator.
            GlobalErrorLog.Write("EFacturaTree.LoadAsync", ex)
            RaiseEvent Notice("Facturile primite nu au putut fi citite. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Function

    ' Slice 03EF-17: decide from the DDF's partners and all its invoices, before the tree applies filters.
    Private Async Function HasSingleAssociatedSupplierAsync(p_code As String, p_idDdf As Integer, p_invoices As List(Of EFacturaPrimita)) As Task(Of Boolean)
        Dim k_partnersApi As IDdfParteneriApi = TryCast(_api, IDdfParteneriApi)
        If k_partnersApi Is Nothing OrElse String.IsNullOrWhiteSpace(p_code) OrElse p_invoices.Count = 0 Then Return False

        Dim k_invoice As EFacturaPrimita = p_invoices(0)
        Dim k_supplierKey As String = SupplierKey(k_invoice)
        If p_invoices.Any(Function(p_invoice) SupplierKey(p_invoice) <> k_supplierKey) Then Return False

        Dim k_cui As String = If(String.IsNullOrWhiteSpace(k_invoice.CuiNormalizat), k_invoice.Cui, k_invoice.CuiNormalizat)
        Dim k_partnerKey As String = DdfPartenerAsociat.Cheie(k_cui)
        If k_partnerKey.Length = 0 Then Return False

        Try
            Dim k_partners As DdfParteneriAsociati = Await _gate.RunAsync(
                Function() k_partnersApi.GetDdfParteneriAsociatiAsync(p_code, _cts.Token)).ConfigureAwait(True)
            Return k_partners IsNot Nothing AndAlso k_partners.Iddf = p_idDdf AndAlso k_partners.Parteneri.Count = 1 AndAlso
                String.Equals(DdfPartenerAsociat.Cheie(k_partners.Parteneri(0).CodFiscal), k_partnerKey, StringComparison.Ordinal)
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.HasSingleAssociatedSupplierAsync", ex)
            Return False
        End Try
    End Function

    Private Function ReloadAsync() As Task
        Return LoadAsync(_idDdf)
    End Function

    ' Slice 01EF-03: the archive of the unit (not in the view of an angajament). A failure does not stop the list: the archive is then taken as empty and the operator is told.
    Private Async Function ReadArchiveAsync() As Task(Of Dictionary(Of Integer, EFacturaArhivaRand))
        Dim k_result As New Dictionary(Of Integer, EFacturaArhivaRand)()
        If _angajamentView Then Return k_result
        Try
            Dim k_rows As List(Of EFacturaArhivaRand) = Await _gate.RunAsync(Function() _api.GetArhivaAsync(_cts.Token)).ConfigureAwait(True)
            For Each k_r As EFacturaArhivaRand In k_rows
                k_result(k_r.IdPrimita) = k_r
            Next
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.ReadArchiveAsync", ex)
            RaiseEvent Notice("Arhiva facturilor nu a putut fi citită; facturile sunt afișate fără ea.", NoticeKind.Error)
        End Try
        Return k_result
    End Function

    ''' <summary>Shows nothing: no list, no ticks.</summary>
    Friend Sub ClearAll()
        _loadSeq += 1
        _idDdf = Nothing
        AngajamentCode = Nothing
        _singleAssociatedSupplier = False
        _items = New List(Of EFacturaPrimita)()
        _linked = New Dictionary(Of Integer, String)()
        tree.Clear()
        _countedInvoices = New List(Of EFacturaPrimita)()
        tree.FooterLeftText = String.Empty
        _nodes.Clear()
        _rootNode = Nothing
        CurrentId = 0
        Detail = Nothing
        ClearContareTicks()
        _verconTicked.Clear()
        _verconView?.ForgetStates()
    End Sub

    ' ── The tree's events ───────────────────────────────────────────────────────

    ' Slice 0093-08: the search of the tree's header started, changed or ended: the footer count follows it. UI boundary: log and swallow.
    Private Sub Tree_SearchFilterChanged() Handles tree.SearchFilterChanged
        Try
            If _treeLoading OrElse IsDisposed Then Return
            ShowInvoiceCount(_countedInvoices)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.Tree_SearchFilterChanged", ex)
        End Try
    End Sub

    Private Sub Tree_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeMouseUp
        Try
            If _treeLoading OrElse k_node Is Nothing Then Return
            ' The root «Toate facturile» has the list of all the invoices (slice 00EF-41); a month has no page of its own.
            If String.Equals(k_node.Key, RootKey, StringComparison.Ordinal) Then
                If e Is Nothing OrElse e.Button = MouseButtons.Left Then RaiseEvent RootPressed()
                Return
            End If
            Dim k_p As EFacturaPrimita = TryCast(k_node.Tag, EFacturaPrimita)
            If k_p Is Nothing Then Return
            If e IsNot Nothing AndAlso e.Button = MouseButtons.Right Then
                ShowMenu(k_p, tree.PointToScreen(New Point(e.X, e.Y)))
                Return
            End If
            If e IsNot Nothing AndAlso e.Button <> MouseButtons.Left Then Return
            RaiseEvent InvoicePressed(k_p)
            If InVercon Then VerconInvoicePressed(k_node, k_p.IdPrimita)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.Tree_NodeMouseUp", ex)
        End Try
    End Sub

    Private Sub Tree_NodeChecked(k_node As AdvancedTreeControl.TreeItem) Handles tree.NodeChecked
        Try
            If _treeLoading Then Return
            Select Case _mode
                Case EFacturaTickMode.Receptii
                    RaiseEvent TicksChanged()   ' slice KE21: several invoices on one reception
                Case EFacturaTickMode.Vercon
                    VerconTickChanged()
                Case EFacturaTickMode.Contare
                    ContareTickChanged(k_node)
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.Tree_NodeChecked", ex)
        End Try
    End Sub

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If k_scheme Is Nothing Then Return
            BackColor = k_scheme.PanelBack()
            If _items.Count > 0 Then Rebuild()
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.ApplyTheme", ex)
        End Try
    End Sub

End Class
