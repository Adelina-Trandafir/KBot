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
''' Slice AV20-09 / AV20-12 -- the save of the «Burse» page (plan <c>PLAN_AV_BURSE.md</c> §1.2, §8). The beneficiaries of a bank are ticked (all at first); the classification, the two ticks
''' «OP / Beneficiar» and «Operatii / Beneficiar» (the three ways of working: A one order on the account of the bank, B one order per beneficiary on the same payment, C one evidence, one payment
''' and one order per beneficiary) and the templates of evidence and payment (lists as in «Facturi si plati») give the two documents; saving books both together. Only the beneficiaries that are
''' not operated yet and are ticked go into a save. The partner of the bank (ways A and B) is the one associated with it from the tree.
''' </summary>
Partial Public Class BursePage

    Private Const DateFormat As String = "dd.MM.yyyy"
    Private Const FelEvidenta As String = "EV. BURSE"
    Private Const ColBenef As String = "benef"

    ' The numbers of the notes of the year (the choices of the «Nota contabila» cell).
    Private ReadOnly _noteItems As New List(Of Object)()
    Private _saveCtx As FacturiPlatiContext
    Private _clsf As FacturiPlatiClasificatie
    Private _bankData As FacturiPartener
    Private _idSablonE As Integer
    Private _idSablonP As Integer
    Private _beneficiari As New List(Of BurseBeneficiar)()
    Private _dirty As Boolean
    Private _salvareIncerta As Boolean
    ' Slice AV20-12: the bank chosen is operated in full: the page SHOWS what it was operated with (classification, templates, documents) and changes nothing.
    Private _viewing As Boolean

    Private Sub InitializeSave()
        gridEvidenta.ReadOnlyGrid = False
        gridPlata.ReadOnlyGrid = False
    End Sub

    ' Bind is also called when the sector+source of the window changes: what the page held for the previous one goes away first.
    Private Sub ResetSave()
        _saveCtx = Nothing
        _clsf = Nothing
        _bankData = Nothing
        _idSablonE = 0
        _idSablonP = 0
        _beneficiari = New List(Of BurseBeneficiar)()
        _dirty = False
        _salvareIncerta = False
        _noteItems.Clear()
        Dim k_was As Boolean = _filling
        _filling = True
        Try
            cmbClsf.Items.Clear()
            cmbClsf.SelectedIndex = -1
            cmbClsf.Text = String.Empty
            cmbClsf.Enabled = False
            chkOpPeBeneficiar.Enabled = False
            chkOperatiiPeBeneficiar.Enabled = False
            lstEvidentiere.ClearRows()
            lstPlata.ClearRows()
            lstEvidentiere.Enabled = False
            lstPlata.Enabled = False
            gridEvidenta.ClearRows()
            gridPlata.ClearRows()
            gridEvidenta.Enabled = False
            gridPlata.Enabled = False
        Finally
            _filling = k_was
        End Try
    End Sub

    Private Function YearOfWork() As Integer
        Return If(_session Is Nothing OrElse _session.An = 0, Date.Today.Year, _session.An)
    End Function

    ''' <summary>The way of working from the two ticks: A, B or C.</summary>
    Private Function ModOp() As String
        If Not chkOpPeBeneficiar.Checked Then Return "A"
        Return If(chkOperatiiPeBeneficiar.Checked, "C", "B")
    End Function

    ' ── What the page reads for a save ──────────────────────────────────────────

    ' The names for the headers of the classification tree: the shared ones, with the names of the forms (the subcapitols) this page read, until the shared read ends.
    Private Function FormeNames() As ClasificatiiComboNames
        ClasificatiiNamesCache.EnsureLoaded()
        For Each k_pair As KeyValuePair(Of String, String) In _forme
            ClasificatiiNamesCache.Names.Subcapitol.TryAdd(k_pair.Key, k_pair.Value)
        Next
        Return ClasificatiiNamesCache.Names
    End Function

    ' The order the combo always had: by the form of education (chapter + form), then by code.
    Private Shared Function FormKey(k_c As FacturiPlatiClasificatie) As String
        Dim k_capitol As String = k_c.Clsf.Split("."c)(0)
        Return $"{If(k_capitol.Length > 2, k_capitol.Substring(0, 2), k_capitol)}.{k_c.Forma}"
    End Function

    ' Notes, partners and the classifications with templates. A failure is told through the messages; the page can still read.
    Private Async Function LoadSaveContextAsync() As Task
        Try
            If Not _bound OrElse _api Is Nothing Then Return
            Dim k_ctx As FacturiPlatiContext = Await _gate.RunAsync(
                Function() _api.GetBurseSalvareContextAsync(_idSubunitate, _session.An, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            ' the classification in work stays; at the first reading, the one the page was last operated on
            Dim k_wanted As String = If(_clsf Is Nothing, AppSettings.Current.BurseClasificatie, _clsf.Clsf)
            _saveCtx = k_ctx
            _filling = True
            Try
                ' Slice CC00-01: the tree of the "Clasificatii" window (the forms are its subcapitols); it opens folded at them.
                cmbClsf.SetClasificatii(k_ctx.Clasificatii.OrderBy(Function(k_x) FormKey(k_x), StringComparer.Ordinal).ThenBy(Function(k_x) k_x.Clsf, StringComparer.Ordinal).
                    Select(AddressOf ClasificatiiComboFeed.FromFacturiPlati), FormeNames())
                Dim k_chosen As ClasificatiiComboItem = cmbClsf.Items.Cast(Of ClasificatiiComboItem)().
                    FirstOrDefault(Function(k_x) String.Equals(k_x.Clsf, k_wanted, StringComparison.Ordinal))
                _noteItems.Clear()
                For Each k_n As OperatiiNotaInfo In k_ctx.Baza.Note
                    _noteItems.Add(CType(k_n.NumarNC.ToString(CultureInfo.InvariantCulture), Object))
                Next
                cmbClsf.SelectedClasificatie = k_chosen
                _clsf = TryCast(k_chosen?.Tag, FacturiPlatiClasificatie)
                FillTemplates()
            Finally
                _filling = False
            End Try
            If k_ctx.Clasificatii.Count = 0 Then Warn("Subunitatea nu are clasificații cu șabloane de operații. Adăugați șabloane în «Șabloane».")
            RefreshSaveState()
        Catch ex As ApiException
            GlobalErrorLog.Write("BursePage.LoadSaveContextAsync", ex)
            Warn(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LoadSaveContextAsync", ex)
            Warn("Datele pentru operarea burselor nu au putut fi citite. Detalii în jurnalul de erori.")
        End Try
    End Function

    ' What was chosen in the tree is read: the two ticks start from the way of the bank, the account and the codes of its partner are read, then the documents are built.
    Private Async Function OnBeneficiariesLoadedAsync(k_result As BurseBeneficiari) As Task
        Try
            _beneficiari = k_result.Randuri.ToList()
            If _selBanca IsNot Nothing AndAlso _beneficiari.Count > 0 AndAlso _beneficiari.All(Function(k_b) k_b.Operat) Then
                Await ShowSavedAsync().ConfigureAwait(True)
                Return
            End If
            LeaveViewing()
            _filling = True
            Try
                chkOpPeBeneficiar.Checked = _selBanca Is Nothing OrElse Not _selBanca.Conventie
                chkOperatiiPeBeneficiar.Checked = False
            Finally
                _filling = False
            End Try
            _dirty = False
            Await LoadBankDataAsync().ConfigureAwait(True)
            RebuildDocs()
            RefreshSaveState()
        Catch ex As ApiException
            GlobalErrorLog.Write("BursePage.OnBeneficiariesLoadedAsync", ex)
            Warn(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.OnBeneficiariesLoadedAsync", ex)
            Warn("Datele băncii nu au putut fi pregătite pentru operare. Detalii în jurnalul de erori.")
        End Try
    End Function

    ' The accounts and the angajament codes of the partner of the bank on the chosen classification, and the provisional number of the next order.
    Private Async Function LoadBankDataAsync() As Task
        Try
            _bankData = Nothing
            If _selBanca Is Nothing OrElse Not _selBanca.IdPartener.HasValue OrElse _api Is Nothing Then Return
            Dim k_bank As BurseBanca = _selBanca
            Dim k_clsfId As Integer = If(_clsf Is Nothing, 0, _clsf.IdClsf)
            Dim k_data As FacturiPartener = Await _gate.RunAsync(
                Function() _api.GetBurseBancaAsync(_idSubunitate, YearOfWork(), k_bank.IdPartener.Value, k_clsfId, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed OrElse Not ReferenceEquals(k_bank, _selBanca) Then Return
            _bankData = k_data
        Catch ex As ApiException
            GlobalErrorLog.Write("BursePage.LoadBankDataAsync", ex)
            Warn(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LoadBankDataAsync", ex)
            Warn("Contul și codurile partenerului băncii nu au putut fi citite. Detalii în jurnalul de erori.")
        End Try
    End Function

    ' ── The templates ───────────────────────────────────────────────────────────

    Private Sub FillTemplates()
        _idSablonE = 0
        _idSablonP = 0
        ' One template of a kind is the choice (the operator can still take it off).
        If _clsf IsNot Nothing Then
            If _clsf.SabloaneE.Count = 1 Then _idSablonE = _clsf.SabloaneE(0).IdSablon
            If _clsf.SabloaneP.Count = 1 Then _idSablonP = _clsf.SabloaneP(0).IdSablon
        End If
        FillTemplateList(lstEvidentiere, If(_clsf Is Nothing, Nothing, _clsf.SabloaneE), _idSablonE)
        FillTemplateList(lstPlata, If(_clsf Is Nothing, Nothing, _clsf.SabloaneP), _idSablonP)
    End Sub

    Private Shared Sub FillTemplateList(k_list As KBotDataView, k_templates As IReadOnlyList(Of FacturiPlatiSablon), k_chosen As Integer)
        k_list.BeginUpdate()
        Try
            k_list.ClearRows()
            Dim k_chosenRow As Integer = -1
            If k_templates IsNot Nothing Then
                For Each k_s As FacturiPlatiSablon In k_templates
                    Dim k_row As KBotDataRow = k_list.AddRow()
                    k_row.Tag = k_s
                    k_row("nume") = k_s.Explicatie
                    If k_s.IdSablon = k_chosen Then k_chosenRow = k_list.Rows.Count - 1
                Next
            End If
            k_list.CurrentRowIndex = k_chosenRow
        Finally
            k_list.EndUpdate()
        End Try
    End Sub

    Private Function TemplateAt(k_list As KBotDataView, k_index As Integer) As FacturiPlatiSablon
        If _filling OrElse _busy OrElse k_index < 0 OrElse k_index >= k_list.Rows.Count Then Return Nothing
        Return TryCast(k_list.Rows(k_index).Tag, FacturiPlatiSablon)
    End Function

    ' A click on a template chooses it; a click on the chosen one takes it off (no template = no document).
    Private Sub LstEvidentiere_CellClick(sender As Object, e As KBotCellEventArgs) Handles lstEvidentiere.CellClick
        Try
            If _viewing Then Return
            Dim k_template As FacturiPlatiSablon = TemplateAt(lstEvidentiere, e.RowIndex)
            If k_template Is Nothing Then Return
            _idSablonE = If(_idSablonE = k_template.IdSablon, 0, k_template.IdSablon)
            FillTemplateList(lstEvidentiere, _clsf.SabloaneE, _idSablonE)
            RebuildDocs()
            RefreshSaveState()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LstEvidentiere_CellClick", ex)
        End Try
    End Sub

    Private Sub LstPlata_CellClick(sender As Object, e As KBotCellEventArgs) Handles lstPlata.CellClick
        Try
            If _viewing Then Return
            Dim k_template As FacturiPlatiSablon = TemplateAt(lstPlata, e.RowIndex)
            If k_template Is Nothing Then Return
            _idSablonP = If(_idSablonP = k_template.IdSablon, 0, k_template.IdSablon)
            FillTemplateList(lstPlata, _clsf.SabloaneP, _idSablonP)
            RebuildDocs()
            RefreshSaveState()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LstPlata_CellClick", ex)
        End Try
    End Sub

    ' ── The choices of the page ─────────────────────────────────────────────────

    ' UI boundary (event handler): a new classification has its own templates and its own codes; it is remembered for the next time.
    Private Async Sub CmbClsf_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbClsf.SelectedIndexChanged
        Try
            If _filling OrElse _saveCtx Is Nothing Then Return
            Dim k_clsf As FacturiPlatiClasificatie = TryCast(cmbClsf.SelectedClasificatie?.Tag, FacturiPlatiClasificatie)
            If k_clsf Is Nothing OrElse (_clsf IsNot Nothing AndAlso k_clsf.IdClsf = _clsf.IdClsf) Then Return
            _clsf = k_clsf
            Dim k_settings As AppSettings = AppSettings.Current
            k_settings.BurseClasificatie = k_clsf.Clsf
            k_settings.Save()
            _filling = True
            Try
                FillTemplates()
            Finally
                _filling = False
            End Try
            Await LoadBankDataAsync().ConfigureAwait(True)
            RebuildDocs()
            RefreshSaveState()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.CmbClsf_SelectedIndexChanged", ex)
        End Try
    End Sub

    ' The two ticks: «Operatii / Beneficiar» exists only with «OP / Beneficiar».
    Private Sub ChkWay_CheckedChanged(sender As Object, e As EventArgs) Handles chkOpPeBeneficiar.CheckedChanged, chkOperatiiPeBeneficiar.CheckedChanged
        Try
            ' also raised while the designer code runs (the default tick), when nothing is loaded yet
            If _filling OrElse _saveCtx Is Nothing Then Return
            If sender Is chkOpPeBeneficiar AndAlso Not chkOpPeBeneficiar.Checked Then
                _filling = True
                Try
                    chkOperatiiPeBeneficiar.Checked = False
                Finally
                    _filling = False
                End Try
            End If
            _dirty = True
            RebuildDocs()
            RefreshSaveState()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.ChkWay_CheckedChanged", ex)
        End Try
    End Sub

    ' UI boundary (event handler): a tick of the list changes what is saved.
    Private Sub GridBeneficiari_RowChecked(sender As Object, e As KBotRowCheckedEventArgs) Handles gridBeneficiari.RowChecked
        Try
            If _filling Then Return
            RebuildDocs()
            RefreshSaveState()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.GridBeneficiari_RowChecked", ex)
        End Try
    End Sub

    ' ── The documents ───────────────────────────────────────────────────────────

    ' The rows that go into a save: ticked and not operated yet, in the order of the list.
    Private Function TickedPending() As List(Of BurseBeneficiar)
        Dim k_rows As New List(Of BurseBeneficiar)()
        If _selBanca Is Nothing Then Return k_rows
        For k_i As Integer = 0 To gridBeneficiari.Rows.Count - 1
            Dim k_b As BurseBeneficiar = TryCast(gridBeneficiari.Rows(k_i).Tag, BurseBeneficiar)
            If k_b IsNot Nothing AndAlso Not k_b.Operat AndAlso gridBeneficiari.GetRowChecked(k_i) Then k_rows.Add(k_b)
        Next
        Return k_rows
    End Function

    Private Function DefaultNote() As String
        Return If(_saveCtx IsNot Nothing AndAlso _saveCtx.Baza.Urmatoare > 0, _saveCtx.Baza.Urmatoare.ToString(CultureInfo.InvariantCulture), String.Empty)
    End Function

    Private Function DefaultDate() As String
        Return If(Date.Today.Year = YearOfWork(), Date.Today, New Date(YearOfWork(), 1, 1)).ToString(DateFormat, CultureInfo.InvariantCulture)
    End Function

    ' The document number starts from the month of the scholarships.
    Private Function DefaultNumber() As String
        Return If(_selLuna Is Nothing, String.Empty, _selLuna.Luna.ToString(CultureInfo.InvariantCulture))
    End Function

    Private Shared Function TextOf(k_row As KBotDataRow, k_key As String) As String
        Return Convert.ToString(k_row(k_key), CultureInfo.InvariantCulture)
    End Function

    Private Shared Function ChildKey(k_row As KBotDataRow) As Integer
        Dim k_b As BurseBeneficiar = TryCast(k_row.Tag, BurseBeneficiar)
        Return If(k_b Is Nothing, 0, k_b.IdBursa)
    End Function

    ' What the operator typed in the rows now, by beneficiary (0 = the one row of the ways A and B).
    Private Shared Function Snapshot(k_grid As KBotDataView, k_keys As String()) As Dictionary(Of Integer, Dictionary(Of String, String))
        Dim k_out As New Dictionary(Of Integer, Dictionary(Of String, String))()
        For Each k_row As KBotDataRow In k_grid.Rows
            Dim k_values As New Dictionary(Of String, String)()
            For Each k_key As String In k_keys
                k_values(k_key) = TextOf(k_row, k_key)
            Next
            k_out(ChildKey(k_row)) = k_values
        Next
        Return k_out
    End Function

    ' The explanation the order of way A starts with: the one of the rows when they all have it, else the kind written on the template, else «Virament burse».
    Private Function DefaultExplanation(k_rows As List(Of BurseBeneficiar)) As String
        Dim k_distinct As List(Of String) = k_rows.Select(Function(k_b) k_b.Explicatie.Trim()).Where(Function(k_t) k_t.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
        Dim k_template As FacturiPlatiSablon = If(_clsf Is Nothing, Nothing, _clsf.SabloaneP.FirstOrDefault(Function(k_s) k_s.IdSablon = _idSablonP))
        Dim k_text As String = If(k_distinct.Count = 1, k_distinct(0), If(k_template IsNot Nothing AndAlso k_template.FelOP.Trim().Length > 0, k_template.FelOP, "Virament burse"))
        Dim k_clean As String = OpExplicatie.Clean(k_text)
        Return If(k_clean.Length > OpExplicatie.MaxLength, k_clean.Substring(0, OpExplicatie.MaxLength), k_clean)
    End Function

    ' Rebuilds the two document tables from the ticked rows, the ways and the templates; what was typed stays (a new row takes what the first row has).
    ' A table stays EMPTY until its template is chosen (as in «Facturi si plati»).
    Private Sub RebuildDocs()
        If _viewing Then Return   ' what is shown is what was saved
        Dim k_was As Boolean = _filling
        _filling = True
        Try
            Dim k_rows As List(Of BurseBeneficiar) = TickedPending()
            Dim k_perChild As Boolean = String.Equals(ModOp(), "C", StringComparison.Ordinal)
            Dim k_keysE As String() = {"nota", "data", "numar"}
            Dim k_keysP As String() = {"nota", "data", "explicatie", "codang", "codind"}
            Dim k_oldE As Dictionary(Of Integer, Dictionary(Of String, String)) = Snapshot(gridEvidenta, k_keysE)
            Dim k_oldP As Dictionary(Of Integer, Dictionary(Of String, String)) = Snapshot(gridPlata, k_keysP)
            Dim k_defaultsE As New Dictionary(Of String, String) From {{"nota", DefaultNote()}, {"data", DefaultDate()}, {"numar", DefaultNumber()}}
            Dim k_defaultsP As New Dictionary(Of String, String) From {{"nota", DefaultNote()}, {"data", DefaultDate()}, {"explicatie", DefaultExplanation(k_rows)}, {"codang", String.Empty}, {"codind", String.Empty}}
            FillDocRows(gridEvidenta, _idSablonE > 0, k_rows, k_perChild, k_keysE, k_oldE, k_defaultsE)
            FillDocRows(gridPlata, _idSablonP > 0, k_rows, k_perChild, k_keysP, k_oldP, k_defaultsP)
            For Each k_row As KBotDataRow In gridEvidenta.Rows
                k_row("fel") = FelEvidenta
            Next
            SyncDocumentNumbers()
            gridEvidenta.Columns.First(Function(k_c) String.Equals(k_c.Key, ColBenef, StringComparison.Ordinal)).Visible = If(k_perChild, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
            gridPlata.Columns.First(Function(k_c) String.Equals(k_c.Key, ColBenef, StringComparison.Ordinal)).Visible = If(k_perChild, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
            ' the text of the order is written only in way A; in the other ways every order takes the explanation of its beneficiary
            gridPlata.Columns.First(Function(k_c) String.Equals(k_c.Key, "explicatie", StringComparison.Ordinal)).Visible =
                If(String.Equals(ModOp(), "A", StringComparison.Ordinal), KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
            ShowProvisionalNumbers()
        Finally
            _filling = k_was
        End Try
        gridEvidenta.Invalidate()
        gridPlata.Invalidate()
    End Sub

    Private Sub FillDocRows(k_grid As KBotDataView, k_active As Boolean, k_children As List(Of BurseBeneficiar), k_perChild As Boolean, k_keys As String(),
                            k_old As Dictionary(Of Integer, Dictionary(Of String, String)), k_defaults As Dictionary(Of String, String))
        k_grid.BeginUpdate()
        Try
            k_grid.ClearRows()
            If Not k_active OrElse k_children.Count = 0 Then Return
            Dim k_first As Dictionary(Of String, String) = If(k_old.Count > 0, k_old.Values.First(), k_defaults)
            If k_perChild Then
                For Each k_child As BurseBeneficiar In k_children
                    Dim k_row As KBotDataRow = k_grid.AddRow()
                    k_row.Tag = k_child
                    Dim k_values As Dictionary(Of String, String) = If(k_old.ContainsKey(k_child.IdBursa), k_old(k_child.IdBursa), k_first)
                    For Each k_key As String In k_keys
                        k_row(k_key) = k_values(k_key)
                    Next
                    k_row(ColBenef) = If(k_child.Copil.Length > 0, k_child.Copil, k_child.Titular)
                    k_row("valoare") = k_child.Suma
                Next
            Else
                Dim k_row As KBotDataRow = k_grid.AddRow()
                Dim k_values As Dictionary(Of String, String) = If(k_old.ContainsKey(0), k_old(0), k_first)
                For Each k_key As String In k_keys
                    k_row(k_key) = k_values(k_key)
                Next
                k_row("valoare") = k_children.Sum(Function(k_b) k_b.Suma)
            End If
        Finally
            k_grid.EndUpdate()
        End Try
    End Sub

    ' The «Documente» cell of the payment is the number of the evidence document it pays (the same child in way C, the one row otherwise).
    Private Sub SyncDocumentNumbers()
        For Each k_row As KBotDataRow In gridPlata.Rows
            Dim k_key As Integer = ChildKey(k_row)
            Dim k_ev As KBotDataRow = gridEvidenta.Rows.FirstOrDefault(Function(k_e) ChildKey(k_e) = k_key)
            k_row("documente") = If(k_ev Is Nothing, String.Empty, TextOf(k_ev, "numar"))
        Next
    End Sub

    ' The numbers of the orders shown before the save are PROVISIONAL: the save answers the real ones.
    Private Sub ShowProvisionalNumbers()
        Dim k_mode As String = ModOp()
        Dim k_children As Integer = TickedPending().Count
        For k_i As Integer = 0 To gridPlata.Rows.Count - 1
            Dim k_text As String = String.Empty
            If _bankData IsNot Nothing AndAlso _bankData.NumarOP > 0 Then
                Dim k_first As Integer = _bankData.NumarOP + If(String.Equals(k_mode, "C", StringComparison.Ordinal), k_i, 0)
                Dim k_last As Integer = If(String.Equals(k_mode, "B", StringComparison.Ordinal), k_first + k_children - 1, k_first)
                k_text = If(k_last > k_first, $"{k_first.ToString(CultureInfo.InvariantCulture)}-{k_last.ToString(CultureInfo.InvariantCulture)} (provizoriu)",
                            $"{k_first.ToString(CultureInfo.InvariantCulture)} (provizoriu)")
            End If
            gridPlata.Rows(k_i)("nrop") = k_text
        Next
    End Sub

    ' UI boundary (event handler).
    Private Sub GridDocs_ComboItemsRequested(sender As Object, e As KBotComboItemsEventArgs) Handles gridEvidenta.ComboItemsRequested, gridPlata.ComboItemsRequested
        e.Items = _noteItems
    End Sub

    ' What the operator types in the explanation is made valid (ASCII, no comma, at most 75 characters).
    Private Sub GridPlata_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridPlata.CellValidating
        Try
            If Not String.Equals(e.ColumnKey, "explicatie", StringComparison.Ordinal) Then Return
            Dim k_clean As String = OpExplicatie.Clean(Convert.ToString(e.ProposedValue, CultureInfo.InvariantCulture))
            If k_clean.Length > OpExplicatie.MaxLength Then k_clean = k_clean.Substring(0, OpExplicatie.MaxLength)
            e.ProposedValue = k_clean
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.GridPlata_CellValidating", ex)
        End Try
    End Sub

    ' UI boundary (event handler): a change of the first row goes down to the rows that still have the old value (the date, the note and the document go down).
    Private Sub GridDocs_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridEvidenta.CellValueChanged, gridPlata.CellValueChanged
        Try
            If _filling Then Return
            Dim k_grid As KBotDataView = DirectCast(sender, KBotDataView)
            If e.RowIndex = 0 AndAlso String.Equals(ModOp(), "C", StringComparison.Ordinal) AndAlso Not String.Equals(e.ColumnKey, "valoare", StringComparison.Ordinal) Then
                Dim k_old As String = Convert.ToString(e.OldValue, CultureInfo.InvariantCulture)
                Dim k_new As Object = e.NewValue
                _filling = True
                Try
                    For k_i As Integer = 1 To k_grid.Rows.Count - 1
                        If String.Equals(TextOf(k_grid.Rows(k_i), e.ColumnKey), k_old, StringComparison.Ordinal) Then k_grid.Rows(k_i)(e.ColumnKey) = k_new
                    Next
                Finally
                    _filling = False
                End Try
            End If
            _filling = True
            Try
                SyncDocumentNumbers()
            Finally
                _filling = False
            End Try
            k_grid.Invalidate()
            gridPlata.Invalidate()
            _dirty = True
            RefreshSaveState()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.GridDocs_CellValueChanged", ex)
        End Try
    End Sub

    ' ── State of the controls ───────────────────────────────────────────────────

    Private Function HasBank() As Boolean
        Return _loaded AndAlso _selBanca IsNot Nothing AndAlso _saveCtx IsNot Nothing
    End Function

    ''' <summary>True when something can be saved now: a bank, ticked beneficiaries not operated yet, a classification and both templates.</summary>
    Private Function CanSave() As Boolean
        Return HasBank() AndAlso Not _busy AndAlso Not _salvareIncerta AndAlso _clsf IsNot Nothing AndAlso _idSablonE > 0 AndAlso _idSablonP > 0 AndAlso TickedPending().Count > 0
    End Function

    Private Sub RefreshSaveState()
        Dim k_bank As Boolean = HasBank() AndAlso Not _busy
        Dim k_pending As Boolean = k_bank AndAlso _beneficiari.Any(Function(k_b) Not k_b.Operat)
        chkOpPeBeneficiar.Enabled = k_pending
        chkOperatiiPeBeneficiar.Enabled = k_pending AndAlso chkOpPeBeneficiar.Checked
        cmbClsf.Enabled = k_pending AndAlso _saveCtx.Clasificatii.Count > 0
        Dim k_show As Boolean = k_pending OrElse (k_bank AndAlso _viewing)
        lstEvidentiere.Enabled = k_show AndAlso _clsf IsNot Nothing AndAlso lstEvidentiere.Rows.Count > 0
        lstPlata.Enabled = k_show AndAlso _clsf IsNot Nothing AndAlso lstPlata.Rows.Count > 0
        gridEvidenta.Enabled = k_show AndAlso gridEvidenta.Rows.Count > 0
        gridPlata.Enabled = k_show AndAlso gridPlata.Rows.Count > 0
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    ' ── What a bank was operated with (AV20-12) ─────────────────────────────────

    ' The bank is operated in full: its classification, its templates and its documents are shown as they were saved. Nothing can be changed here; a beneficiary is taken out with «Elimina debifatii».
    Private Async Function ShowSavedAsync() As Task
        Dim k_bank As BurseBanca = _selBanca
        Dim k_month As BurseLuna = _selLuna
        Dim k_ops As IReadOnlyList(Of BurseOperatie) = Await _gate.RunAsync(
            Function() _api.GetBurseOperatiiAsync(_idSubunitate, k_month.IdLuna, k_bank.IdBanca, CancellationToken.None)).ConfigureAwait(True)
        If IsDisposed OrElse Not ReferenceEquals(k_bank, _selBanca) Then Return
        Dim k_evidences As List(Of BurseOperatie) = k_ops.Where(Function(k_o) String.Equals(k_o.Tip, "E", StringComparison.Ordinal)).ToList()
        Dim k_payments As List(Of BurseOperatie) = k_ops.Where(Function(k_o) String.Equals(k_o.Tip, "P", StringComparison.Ordinal)).ToList()
        Dim k_idClsf As Integer? = k_ops.Select(Function(k_o) k_o.IdClsf).FirstOrDefault(Function(k_c) k_c.HasValue)
        Dim k_names As Dictionary(Of Integer, String) = _beneficiari.ToDictionary(Function(k_b) k_b.IdBursa, Function(k_b) If(k_b.Copil.Length > 0, k_b.Copil, k_b.Titular))
        Dim k_perChild As Boolean = k_evidences.Count > 1
        Dim k_oneOrder As Boolean = k_payments.Count > 0 AndAlso k_payments.All(Function(k_p) k_p.NrOrdine <= 1) AndAlso Not k_perChild AndAlso k_payments(0).IdBurse.Count > 1
        _viewing = True
        _filling = True
        Try
            ' classification and templates (the same lists as when operating, with the chosen ones marked; nothing is remembered)
            _clsf = If(k_idClsf.HasValue AndAlso _saveCtx IsNot Nothing, _saveCtx.Clasificatii.FirstOrDefault(Function(k_c) k_c.IdClsf = k_idClsf.Value), Nothing)
            cmbClsf.SelectedClasificatie = cmbClsf.Items.Cast(Of ClasificatiiComboItem)().FirstOrDefault(Function(k_x) _clsf IsNot Nothing AndAlso ReferenceEquals(k_x.Tag, _clsf))
            _idSablonE = If(k_evidences.Count > 0 AndAlso k_evidences(0).IdSablon.HasValue, k_evidences(0).IdSablon.Value, 0)
            _idSablonP = If(k_payments.Count > 0 AndAlso k_payments(0).IdSablon.HasValue, k_payments(0).IdSablon.Value, 0)
            FillTemplateList(lstEvidentiere, If(_clsf Is Nothing, Nothing, _clsf.SabloaneE), _idSablonE)
            FillTemplateList(lstPlata, If(_clsf Is Nothing, Nothing, _clsf.SabloaneP), _idSablonP)
            ' the way of working, read from what was saved
            chkOpPeBeneficiar.Checked = k_perChild OrElse Not k_oneOrder
            chkOperatiiPeBeneficiar.Checked = k_perChild
            gridEvidenta.ReadOnlyGrid = True
            gridPlata.ReadOnlyGrid = True
            gridEvidenta.ClearRows()
            gridPlata.ClearRows()
            For Each k_e As BurseOperatie In k_evidences
                Dim k_row As KBotDataRow = gridEvidenta.AddRow()
                k_row("nota") = k_e.NumarNC.ToString(CultureInfo.InvariantCulture)
                k_row("data") = If(k_e.Data.HasValue, k_e.Data.Value.ToString(DateFormat, CultureInfo.InvariantCulture), String.Empty)
                k_row("numar") = k_e.Numar
                k_row("fel") = k_e.Fel
                k_row(ColBenef) = If(k_perChild, NamesOf(k_e, k_names), String.Empty)
                k_row("valoare") = k_e.Valoare
            Next
            For Each k_p As BurseOperatie In k_payments
                Dim k_row As KBotDataRow = gridPlata.AddRow()
                k_row("nrop") = If(k_p.NrOpMin.HasValue, If(k_p.NrOpMax.HasValue AndAlso k_p.NrOpMax.Value <> k_p.NrOpMin.Value,
                                   $"{k_p.NrOpMin.Value.ToString(CultureInfo.InvariantCulture)}-{k_p.NrOpMax.Value.ToString(CultureInfo.InvariantCulture)}", k_p.NrOpMin.Value.ToString(CultureInfo.InvariantCulture)), String.Empty)
                k_row("data") = If(k_p.Data.HasValue, k_p.Data.Value.ToString(DateFormat, CultureInfo.InvariantCulture), String.Empty)
                k_row("nota") = k_p.NumarNC.ToString(CultureInfo.InvariantCulture)
                Dim k_pay As BurseOperatie = k_p
                Dim k_ev As BurseOperatie = k_evidences.FirstOrDefault(Function(k_x) k_x.IdBurse.Intersect(k_pay.IdBurse).Any())
                k_row("documente") = If(k_ev Is Nothing, String.Empty, k_ev.Numar)
                k_row("explicatie") = k_p.Explicatie
                k_row(ColBenef) = If(k_perChild, NamesOf(k_p, k_names), String.Empty)
                k_row("valoare") = k_p.Valoare
            Next
            gridEvidenta.Columns.First(Function(k_c) String.Equals(k_c.Key, ColBenef, StringComparison.Ordinal)).Visible = If(k_perChild, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
            gridPlata.Columns.First(Function(k_c) String.Equals(k_c.Key, ColBenef, StringComparison.Ordinal)).Visible = If(k_perChild, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
            gridPlata.Columns.First(Function(k_c) String.Equals(k_c.Key, "explicatie", StringComparison.Ordinal)).Visible = If(k_oneOrder, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
        Finally
            _filling = False
        End Try
        gridEvidenta.Invalidate()
        gridPlata.Invalidate()
        RefreshSaveState()
    End Function

    Private Shared Function NamesOf(k_op As BurseOperatie, k_names As Dictionary(Of Integer, String)) As String
        Return String.Join(", ", k_op.IdBurse.Select(Function(k_id) If(k_names.ContainsKey(k_id), k_names(k_id), String.Empty)).Where(Function(k_n) k_n.Length > 0))
    End Function

    ' Back to operating: the tables are editable again and the classification is the one remembered.
    Private Sub LeaveViewing()
        If Not _viewing Then Return
        _viewing = False
        gridEvidenta.ReadOnlyGrid = False
        gridPlata.ReadOnlyGrid = False
        Dim k_was As Boolean = _filling
        _filling = True
        Try
            gridEvidenta.ClearRows()
            gridPlata.ClearRows()
            Dim k_wanted As String = AppSettings.Current.BurseClasificatie
            _clsf = If(_saveCtx Is Nothing, Nothing, _saveCtx.Clasificatii.FirstOrDefault(Function(k_c) String.Equals(k_c.Clsf, k_wanted, StringComparison.Ordinal)))
            cmbClsf.SelectedClasificatie = cmbClsf.Items.Cast(Of ClasificatiiComboItem)().FirstOrDefault(Function(k_x) _clsf IsNot Nothing AndAlso ReferenceEquals(k_x.Tag, _clsf))
            FillTemplates()
        Finally
            _filling = k_was
        End Try
    End Sub

    ' ── Save ────────────────────────────────────────────────────────────────────

    Private Shared Function ParseDate(k_text As Object, ByRef k_date As Date) As Boolean
        Return Date.TryParseExact(Convert.ToString(k_text, CultureInfo.InvariantCulture).Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, k_date)
    End Function

    ' The note of a row: the number, and whether it is an existing note or a new one (a number that does not exist yet opens a new note).
    Private Function ReadNote(k_row As KBotDataRow, k_label As String, ByRef k_number As Integer, ByRef k_idNota As Integer?, ByRef k_new As Boolean?) As String
        If Not Integer.TryParse(TextOf(k_row, "nota").Trim(), NumberStyles.None, CultureInfo.InvariantCulture, k_number) OrElse k_number <= 0 Then
            Return $"Nota contabilă a {k_label} trebuie să fie un număr întreg pozitiv."
        End If
        Dim k_number2 As Integer = k_number
        Dim k_dest As OperatiiNotaInfo = _saveCtx.Baza.Note.FirstOrDefault(Function(k_n) k_n.NumarNC = k_number2)
        k_idNota = If(k_dest IsNot Nothing AndAlso k_dest.IdNota > 0, k_dest.IdNota, CType(Nothing, Integer?))
        k_new = If(k_dest Is Nothing OrElse k_dest.IdNota > 0, CType(k_dest Is Nothing, Boolean?), Nothing)
        Return String.Empty
    End Function

    ' Why the bank cannot be paid with what the page has, or "" (ways A and B: the partner of the bank, and in A its account).
    Private Function BankProblem(k_mode As String) As String
        If _selBanca Is Nothing OrElse Not _selBanca.IdPartener.HasValue Then
            Return "Banca nu are partener asociat. Alegeți-l din meniul băncii din arbore, «Partener asociat»."
        End If
        If _bankData Is Nothing Then Return "Contul și codurile partenerului băncii nu au putut fi citite. Alegeți din nou banca."
        If String.Equals(k_mode, "A", StringComparison.Ordinal) AndAlso Not _bankData.IdCont.HasValue Then
            Return If(_bankData.Conturi.Count > 0, "Partenerul băncii are mai multe conturi și niciunul «implicit»: stabiliți contul implicit în «Parteneri».",
                      "Partenerul băncii nu are niciun cont bancar configurat: nu se poate face ordinul de plată.")
        End If
        Return String.Empty
    End Function

    ' Checks what the server also checks, so the operator is told at once; the server stays the judge.
    Private Function ValidateRequest(ByRef k_request As BurseSalveazaCerere) As String
        If _selLuna Is Nothing OrElse _selBanca Is Nothing Then Return "Alegeți o bancă în arbore."
        Dim k_rows As List(Of BurseBeneficiar) = TickedPending()
        If k_rows.Count = 0 Then Return "Nu este nicio bursă bifată care să nu fie deja operată."
        If _clsf Is Nothing Then Return "Alegeți clasificația bugetară."
        If _idSablonE = 0 OrElse _idSablonP = 0 Then Return "Alegeți șablonul de evidențiere și pe cel de plată: bursele se salvează cu ambele."
        Dim k_mode As String = ModOp()
        Dim k_perChild As Boolean = String.Equals(k_mode, "C", StringComparison.Ordinal)
        If Not k_perChild Then
            Dim k_problem As String = BankProblem(k_mode)
            If k_problem.Length > 0 Then Return k_problem
        End If
        If gridEvidenta.Rows.Count = 0 OrElse gridPlata.Rows.Count = 0 Then Return "Documentele de evidențiere și de plată nu au rânduri."
        Dim k_cerere As New BurseSalveazaCerere() With {
            .IdSubunitate = _idSubunitate, .An = YearOfWork(), .IdLuna = _selLuna.IdLuna, .IdBanca = _selBanca.IdBanca, .OpPeBeneficiar = chkOpPeBeneficiar.Checked,
            .OperatiiPeBeneficiar = chkOperatiiPeBeneficiar.Checked, .IdClsf = _clsf.IdClsf, .IdSablonE = _idSablonE, .IdSablonP = _idSablonP,
            .IdPartener = If(k_perChild, CType(Nothing, Integer?), _selBanca.IdPartener),
            .IdCont = If(String.Equals(k_mode, "A", StringComparison.Ordinal) AndAlso _bankData IsNot Nothing, _bankData.IdCont, CType(Nothing, Integer?)),
            .IdLegInd = If(k_perChild OrElse _bankData Is Nothing, CType(Nothing, Integer?), _bankData.IdLegInd)}
        k_cerere.Ids.AddRange(k_rows.Select(Function(k_b) k_b.IdBursa))
        For Each k_row As KBotDataRow In gridEvidenta.Rows
            Dim k_child As BurseBeneficiar = TryCast(k_row.Tag, BurseBeneficiar)
            Dim k_what As String = If(k_child Is Nothing, "evidențierii", $"evidențierii bursei «{k_child.Copil}»")
            Dim k_nc As Integer, k_idNota As Integer?, k_newNote As Boolean?, k_date As Date
            Dim k_problem As String = ReadNote(k_row, k_what, k_nc, k_idNota, k_newNote)
            If k_problem.Length > 0 Then Return k_problem
            If Not ParseDate(k_row("data"), k_date) Then Return $"Data {k_what} nu este validă (zz.ll.aaaa)."
            If k_date.Year <> YearOfWork() Then Return $"Data {k_what} trebuie să fie în anul de lucru ({YearOfWork()})."
            Dim k_number As String = TextOf(k_row, "numar").Trim()
            If k_number.Length = 0 Then Return $"Numărul documentului {k_what} lipsește."
            k_cerere.Evidente.Add(New BurseRandEvidenta() With {.IdBursa = k_child?.IdBursa, .NumarNC = k_nc, .IdNota = k_idNota, .NotaNoua = k_newNote, .Data = k_date, .Numar = k_number})
        Next
        For Each k_row As KBotDataRow In gridPlata.Rows
            Dim k_child As BurseBeneficiar = TryCast(k_row.Tag, BurseBeneficiar)
            Dim k_what As String = If(k_child Is Nothing, "plății", $"plății bursei «{k_child.Copil}»")
            Dim k_nc As Integer, k_idNota As Integer?, k_newNote As Boolean?, k_date As Date
            Dim k_problem As String = ReadNote(k_row, k_what, k_nc, k_idNota, k_newNote)
            If k_problem.Length > 0 Then Return k_problem
            If Not ParseDate(k_row("data"), k_date) Then Return $"Data {k_what} nu este validă (zz.ll.aaaa)."
            If k_date.Year <> YearOfWork() Then Return $"Data {k_what} trebuie să fie în anul de lucru ({YearOfWork()})."
            k_cerere.Plati.Add(New BurseRandPlata() With {
                .IdBursa = k_child?.IdBursa, .NumarNC = k_nc, .IdNota = k_idNota, .NotaNoua = k_newNote, .Data = k_date,
                .Explicatie = TextOf(k_row, "explicatie").Trim(), .CodAng = TextOf(k_row, "codang").Trim(), .CodInd = TextOf(k_row, "codind").Trim()})
        Next
        ' several angajament codes and none in force: the operator writes the code on the payment row
        If Not k_perChild AndAlso _bankData IsNot Nothing AndAlso _bankData.Coduri.Count > 1 AndAlso Not _bankData.IdLegInd.HasValue AndAlso k_cerere.Plati(0).CodAng.Length = 0 Then
            Return "Partenerul băncii are mai multe coduri de angajament pe această clasificație: scrieți codul de angajament pe rândul de plată."
        End If
        k_request = k_cerere
        Return String.Empty
    End Function

    Private Async Function SaveAsync() As Task(Of Boolean)
        If Not CanSave() Then Return False
        Dim k_request As BurseSalveazaCerere = Nothing
        Dim k_problem As String = ValidateRequest(k_request)
        If k_problem.Length > 0 Then
            KBotMessage.Show(Me, k_problem, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return False
        End If
        Dim k_asteaptaRaspuns As Boolean = False
        Try
            SetBusy(True)
            k_asteaptaRaspuns = True
            Dim k_result As BurseSalveazaRezultat = Nothing
            Do
                Dim k_ask As BurseConfirmareException = Nothing
                Try
                    k_result = Await _gate.RunAsync(
                        Function() _api.SalveazaBurseAsync(k_request, CancellationToken.None)).ConfigureAwait(True)
                Catch k_ex As BurseConfirmareException When Not k_request.Confirmari.Contains(k_ex.Cod)
                    k_ask = k_ex
                End Try
                k_asteaptaRaspuns = False
                If k_ask Is Nothing Then Exit Do
                ' the server asks first and wrote nothing: «Nu» stops the save and what was typed stays
                SetBusy(False)
                If IsDisposed Then Return False
                If KBotMessage.Show(Me, k_ask.Message, Titlu, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return False
                k_request.Confirmari.Add(k_ask.Cod)
                SetBusy(True)
                k_asteaptaRaspuns = True
            Loop
            If IsDisposed Then Return True
            _dirty = False
            Dim k_numbers As String = String.Join(", ", k_result.Plati.Select(Function(k_o) k_o.NrOP.ToString(CultureInfo.InvariantCulture)))
            LogInfo($"Salvare burse ({k_result.ModDeLucru}): {k_request.Ids.Count.ToString(CultureInfo.InvariantCulture)} burse, valoare {Money(k_result.Valoare)}, " &
                    $"nota contabilă {String.Join(", ", k_result.Note.Select(Function(k_n) k_n.ToString(CultureInfo.InvariantCulture)))}, ordine de plată {k_numbers}, " &
                    $"{k_result.ParteneriNoi.ToString(CultureInfo.InvariantCulture)} parteneri noi.")
            Dim k_luna As Integer = _selLuna.IdLuna
            Dim k_banca As Integer = _selBanca.IdBanca
            SetBusy(False)
            Await LoadAsync(k_luna, k_banca).ConfigureAwait(True)
            Return True
        Catch ex As ApiException
            GlobalErrorLog.Write("BursePage.SaveAsync", ex)
            _salvareIncerta = k_asteaptaRaspuns AndAlso (Not ex.StatusCode.HasValue OrElse ex.StatusCode.Value >= 500)
            Warn(If(_salvareIncerta, "Rezultatul salvării este incert. Verificați lista burselor înainte de a relua.", ex.Message))
            Return False
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.SaveAsync", ex)
            _salvareIncerta = k_asteaptaRaspuns
            Warn(If(_salvareIncerta, "Rezultatul salvării este incert. Verificați lista burselor înainte de a relua.", "Datele burselor nu au putut fi reîncărcate. Detalii în jurnalul de erori."))
            Return False
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' UI boundary: started without await (ribbon).
    Private Async Sub SaveFromRibbon()
        Try
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.SaveFromRibbon", ex)
        End Try
    End Sub

    ' «Renunta»: the documents go back to what the page proposes.
    Private Sub DiscardEdits()
        Try
            _dirty = False
            _filling = True
            Try
                gridEvidenta.ClearRows()
                gridPlata.ClearRows()
            Finally
                _filling = False
            End Try
            RebuildDocs()
            RefreshSaveState()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.DiscardEdits", ex)
        End Try
    End Sub

End Class
