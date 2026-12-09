Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «Note de corecție CAB» (slice 0088). Opened by the shell right after a FOREXE login when the
''' «Operațiuni necorectate» table brought NEW «ERRRRRRRRRR» operations, and from the menu
''' «Operațiuni necorelate» for every stored one that no note covers yet.
'''
''' <para><b>How it is filled</b> (operator, 28.09.2026): the operator selects EACH row of the grid
''' and fills the bottom part -- the angajament (those with an indicator on the operation's source
''' and classification come first) and its indicator (chosen by itself when the angajament has only
''' one). A complete row gets its tick in the first column. «Salvează» (slice CAB0-06, the only save
''' button) is enabled while at least one row is ticked and saves ONLY the ticked rows, all or nothing;
''' they leave the grid, the others stay, and the window closes when none is left. The saving code is in
''' <c>CabNoteForm.Save.vb</c>.</para>
'''
''' <para><b>Omitted rows</b> (operator, slice 0088-06): a row made by hand in FOREXE, with no documents in
''' K-BOT, cannot be corrected from here. «Omite rândul» marks it omitted ON THE SERVER
''' (<c>FX_Operatiuni.Omis</c>) and it leaves the grid: it is no longer asked for here, nor counted by the menu
''' and the ribbon, until it is brought back by hand. That happens in the same window opened from
''' «Operațiuni omise» (<c>skippedMode</c>): it lists ONLY the omitted rows, read-only, and «Reia rândul» sends
''' the chosen one back to «Operațiuni necorelate».</para>
'''
''' <para><b>Note numbers</b> (operator, slice 0088-05): the number is per row. Choosing an
''' angajament already chosen on another row brings that row's number; a new angajament gets the
''' next number free on the server and in this window. One number = one note = one PDF. A number
''' given to two angajamente, or already used on the server this year, stops the save: nothing is
''' stored.</para>
'''
''' <para>«Ieșire» saves nothing more (rows already saved stay saved): the operations are already in <c>FX_Operatiuni</c> (the login
''' stored them) and come back through the menu.</para>
''' </summary>
Public Class CabNoteForm

    ' The keys of `grdOperatii`'s columns -- identical to the designer's.
    Private Const ColDone As String = "gata"
    Private Const ColReference As String = "referinta"
    Private Const ColDocument As String = "nr_doc"
    Private Const ColDate As String = "data"
    Private Const ColKind As String = "tip"
    Private Const ColSsi As String = "ssi"
    Private Const ColAmount As String = "suma"
    Private Const ColState As String = "stare"

    Private ReadOnly _operations As List(Of UncorrectedOperation)
    Private ReadOnly _preparation As CabNotePreparation
    Private ReadOnly _api As ICabNotesApi
    ' Slice 0088-06: omit / bring back; Nothing = the button stays off.
    Private ReadOnly _opsApi As IUncorrectedOperationsApi
    ' Slice 0097-16: the saving calls go through it, so an expired session is renewed and the call repeated.
    Private ReadOnly _gate As ReauthGate
    ' True = the window of «Operațiuni omise»: only the omitted rows, nothing to fill or save.
    Private ReadOnly _skippedMode As Boolean
    Private ReadOnly _unitName As String
    Private ReadOnly _unitTaxCode As String

    ' Operation index -> what the operator filled for it so far.
    Private ReadOnly _drafts As New Dictionary(Of Integer, CabNoteCorrection)()
    ' Slice 0088-05: operation index -> the note number typed for it (text, as typed). One note per
    ' number: rows on the same angajament share it, each new angajament gets its own.
    Private ReadOnly _numberTexts As New Dictionary(Of Integer, String)()
    ' Slice 0088-06: what the operator filled for a row, kept by FX_Operatiuni.IDFXP while the grid is rebuilt
    ' (a row leaves it when it is omitted).
    Private ReadOnly _stash As New Dictionary(Of Integer, StashedRow)()
    ' What the two combos hold, in their order.
    Private ReadOnly _offeredCommitments As New List(Of CabCommitment)()
    Private ReadOnly _offeredIndicators As New List(Of CabCommitmentIndicator)()
    Private _current As Integer = -1
    Private _loading As Boolean
    Private _saving As Boolean
    ' Every note saved while this window was open.
    Private ReadOnly _savedNotes As New List(Of CabCorrectionNote)()

    ''' <summary>The notes saved by this window (one per number); empty when closed without saving.</summary>
    Public ReadOnly Property SavedNotes As IReadOnlyList(Of CabCorrectionNote)
        Get
            Return _savedNotes
        End Get
    End Property

    ''' <param name="operations">The ERR operations to correlate.</param>
    ''' <param name="preparation">Next number and the unit's angajamente with their indicators.</param>
    ''' <param name="opsApi">Omits / brings back rows (slice 0088-06); Nothing = no such button.</param>
    ''' <param name="skippedMode">Opens the list of omitted rows (<paramref name="preparation"/> may be Nothing).</param>
    Public Sub New(operations As IEnumerable(Of UncorrectedOperation), preparation As CabNotePreparation,
                   api As ICabNotesApi, unitName As String, unitTaxCode As String,
                   Optional opsApi As IUncorrectedOperationsApi = Nothing, Optional skippedMode As Boolean = False,
                   Optional k_gate As ReauthGate = Nothing)
        If Not skippedMode Then ArgumentNullException.ThrowIfNull(preparation)
        ArgumentNullException.ThrowIfNull(api)
        InitializeComponent()
        _operations = If(operations, Enumerable.Empty(Of UncorrectedOperation)()).Where(Function(o) o IsNot Nothing).ToList()
        _preparation = If(preparation, New CabNotePreparation())
        _api = api
        _opsApi = opsApi
        _gate = If(k_gate, ReauthGate.Direct)   ' slice 0097-16
        _skippedMode = skippedMode
        _unitName = If(unitName, String.Empty)
        _unitTaxCode = If(unitTaxCode, String.Empty)
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' Opening
    ' ══════════════════════════════════════════════════════════════════════════

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Try
            _loading = True
            Try
                txtDenumire.Text = CabCorrectionNoteRules.EntityName(_unitName)
                txtCif.Text = CabCorrectionNoteRules.TaxCode(_unitTaxCode)
                PopulateGrid()
                If _skippedMode Then SetEditorsEnabled(False)   ' only «Reia rândul» works there
            Finally
                _loading = False
            End Try
            ShowFirstOperation()
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteForm.OnLoad", ex)
            lblStare.Text = "Fereastra nu s-a putut pregăti. Detalii în jurnalul de erori."
        End Try
    End Sub

    ''' <summary>
    ''' (Re)builds the grid from <see cref="_operations"/>: a row the operator already filled keeps its
    ''' draft and number (by IDFXP), every other starts empty. The caller holds <c>_loading</c>.
    ''' </summary>
    Private Sub PopulateGrid()
        capBar.Text = If(_skippedMode, $"K-BOT — Operațiuni omise ({_operations.Count})",
                         $"K-BOT — Operațiuni necorelate ({_operations.Count})")
        Text = capBar.Text
        grdOperatii.ClearRows()
        _drafts.Clear()
        _numberTexts.Clear()
        For i As Integer = 0 To _operations.Count - 1
            Dim op As UncorrectedOperation = _operations(i)
            Dim kept As StashedRow = Nothing
            If _stash.TryGetValue(op.IdFxp, kept) Then
                _drafts(i) = kept.Draft
                _numberTexts(i) = kept.NumberText
            Else
                _drafts(i) = NewDraft(op)
                _numberTexts(i) = String.Empty
            End If
            Dim row As KBotDataRow = grdOperatii.AddRow()
            row(ColDone) = False
            row(ColReference) = op.TreasuryReference
            row(ColDocument) = op.DocumentNumber
            row(ColDate) = If(op.PaymentDate.HasValue, CabCorrectionNoteRules.FormDate(op.PaymentDate.Value), String.Empty)
            row(ColKind) = op.Kind
            row(ColSsi) = DisplaySsi(op)
            If op.Amount.HasValue Then row(ColAmount) = CDbl(op.Amount.Value)
            row(ColState) = If(_skippedMode, "Omisă", "De completat")
            row.Tag = op
        Next
    End Sub

    ' The first row on screen, or the line that says there is none.
    Private Sub ShowFirstOperation()
        _current = -1
        If _operations.Count > 0 Then
            grdOperatii.CurrentRowIndex = 0
            ShowOperation(0)
        Else
            lblStare.Text = If(_skippedMode, "Nu există operațiuni omise.",
                               "Nu mai există operațiuni «ERRRRRRRRRR» de corectat.")
        End If
        UpdateSaveEnabled()
    End Sub

    ' What a row starts with: everything FOREXE told about the operation; angajament and
    ' indicator empty.
    Private Function NewDraft(op As UncorrectedOperation) As CabNoteCorrection
        Return New CabNoteCorrection With {
            .IdFxp = op.IdFxp,
            .TreasuryReference = op.TreasuryReference,
            .DocumentNumber = op.DocumentNumber,
            .AccountSymbol = CabCorrectionNoteRules.AccountSymbol(op, _preparation.AccountPrefixes),
            .ProgramCode = op.Program,
            .OriginalOperationDate = op.PaymentDate.GetValueOrDefault(Date.MinValue),
            .AmountColumn = CabCorrectionNoteRules.AmountColumnFor(op.Kind),
            .Amount = CabCorrectionNoteRules.StornoAmount(op.Amount.GetValueOrDefault()),
            .Explanation = CabCorrectionNoteRules.DefaultExplanation(op)}
    End Function

    ' «02A-650401200103» (a stored row) -> «02A-65.04.01.20.01.03», as FOREXE prints it.
    Private Shared Function DisplaySsi(op As UncorrectedOperation) As String
        Dim c As String = op.Classification
        If c.Length = 12 AndAlso c.All(AddressOf Char.IsDigit) Then
            c = String.Join(".", Enumerable.Range(0, 6).Select(Function(k) c.Substring(k * 2, 2)))
            Return If(op.SectorSource.Length > 0, op.SectorSource & "-" & c, c)
        End If
        Return op.Ssi
    End Function

    Private Sub grdOperatii_SelectionChanged(sender As Object, e As EventArgs) Handles grdOperatii.SelectionChanged
        Try
            If _loading OrElse _saving Then Return
            Dim i As Integer = grdOperatii.CurrentRowIndex
            If i <> _current Then ShowOperation(i)
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteForm.grdOperatii_SelectionChanged", ex)
        End Try
    End Sub

    ''' <summary>Fills the bottom part from row <paramref name="index"/>'s draft.</summary>
    Private Sub ShowOperation(index As Integer)
        _current = index
        If index < 0 OrElse index >= _operations.Count Then Return
        Dim op As UncorrectedOperation = _operations(index)
        Dim d As CabNoteCorrection = _drafts(index)
        _loading = True
        Try
            FillCommitments(op)
            cmbAngajament.SelectedIndex = _offeredCommitments.FindIndex(
                Function(c) String.Equals(c.Code, d.CommitmentCode, StringComparison.OrdinalIgnoreCase))
            If cmbAngajament.SelectedIndex < 0 Then cmbAngajament.Text = String.Empty
            FillIndicators(op)
            cmbIndicator.SelectedIndex = _offeredIndicators.FindIndex(
                Function(i) String.Equals(i.Code, d.IndicatorCode, StringComparison.OrdinalIgnoreCase))
            txtSimbolCont.Text = d.AccountSymbol
            txtSimbolContCorectie.Text = d.CorrectionAccountSymbol
            txtCodProgram.Text = d.ProgramCode
            txtCodProgramCorectie.Text = d.CorrectionProgramCode
            If d.OriginalOperationDate = Date.MinValue Then
                txtDataOper.ClearValue()
            Else
                txtDataOper.Value = d.OriginalOperationDate
            End If
            txtExplicatii.Text = d.Explanation
            txtNrNota.Text = _numberTexts(index)
        Finally
            _loading = False
        End Try
        ShowRowState(index)
        If Not _skippedMode AndAlso String.IsNullOrEmpty(d.CommitmentCode) Then ActiveControl = cmbAngajament
    End Sub

    ' The unit's angajamente, those with an indicator on the operation's SS + classification first.
    Private Sub FillCommitments(op As UncorrectedOperation)
        Dim matching As List(Of CabCommitment) = _preparation.Commitments.
            Where(Function(c) c.Indicators.Any(Function(i) CabCorrectionNoteRules.Matches(i, op))).ToList()
        _offeredCommitments.Clear()
        _offeredCommitments.AddRange(matching)
        _offeredCommitments.AddRange(_preparation.Commitments.Where(Function(c) Not matching.Contains(c)))
        cmbAngajament.Items.Clear()
        For Each c As CabCommitment In _offeredCommitments
            cmbAngajament.Items.Add(If(String.IsNullOrWhiteSpace(c.Description), c.Code, c.Code & " — " & c.Description))
        Next
        cmbAngajament.FindFirstGroupCount = matching.Count
    End Sub

    ' The chosen angajament's indicators, those on the operation's SS + classification first.
    Private Sub FillIndicators(op As UncorrectedOperation)
        _offeredIndicators.Clear()
        cmbIndicator.Items.Clear()
        Dim c As CabCommitment = ChosenCommitment()
        If c Is Nothing Then Return
        _offeredIndicators.AddRange(c.Indicators.Where(Function(i) CabCorrectionNoteRules.Matches(i, op)))
        _offeredIndicators.AddRange(c.Indicators.Where(Function(i) Not CabCorrectionNoteRules.Matches(i, op)))
        For Each i As CabCommitmentIndicator In _offeredIndicators
            Dim label As String = i.Code & "  ·  " & i.Ss & "-" & i.Clsf
            If Not String.IsNullOrWhiteSpace(i.Name) Then label &= "  ·  " & i.Name
            cmbIndicator.Items.Add(label)
        Next
    End Sub

    Private Function ChosenCommitment() As CabCommitment
        Dim i As Integer = cmbAngajament.SelectedIndex
        If i < 0 OrElse i >= _offeredCommitments.Count Then Return Nothing
        Return _offeredCommitments(i)
    End Function

    Private Function ChosenIndicator() As CabCommitmentIndicator
        Dim i As Integer = cmbIndicator.SelectedIndex
        If i < 0 OrElse i >= _offeredIndicators.Count Then Return Nothing
        Return _offeredIndicators(i)
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' Editing -> the row's draft -> its tick
    ' ══════════════════════════════════════════════════════════════════════════

    Private Sub cmbAngajament_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAngajament.SelectedIndexChanged
        Try
            If _loading OrElse _current < 0 Then Return
            Dim op As UncorrectedOperation = _operations(_current)
            _loading = True
            Try
                FillIndicators(op)
                txtSimbolContCorectie.Text = String.Empty
                txtCodProgramCorectie.Text = String.Empty
            Finally
                _loading = False
            End Try
            ' Slice 0088-05 (operator): an angajament already used on another row brings that row's
            ' note number; a new one gets the next free number (not on the server, not in this window).
            Dim chosen As CabCommitment = ChosenCommitment()
            If chosen IsNot Nothing Then
                _loading = True
                Try
                    txtNrNota.Text = NumberFor(chosen.Code, _current).ToString(CultureInfo.InvariantCulture)
                    _numberTexts(_current) = txtNrNota.Text
                Finally
                    _loading = False
                End Try
            End If
            ' The operator's rule: an angajament with a single indicator needs no second choice.
            If _offeredIndicators.Count = 1 Then
                cmbIndicator.SelectedIndex = 0
            ElseIf _offeredIndicators.Count > 1 Then
                ActiveControl = cmbIndicator
            End If
            EditorsChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteForm.cmbAngajament_SelectedIndexChanged", ex)
        End Try
    End Sub

    Private Sub cmbIndicator_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbIndicator.SelectedIndexChanged
        Try
            If _loading OrElse _current < 0 Then Return
            Dim ind As CabCommitmentIndicator = ChosenIndicator()
            If ind IsNot Nothing Then
                _loading = True
                Try
                    Dim symbol As String = CabCorrectionNoteRules.AccountSymbol(ind.Ss, ind.ClsfSal, _preparation.AccountPrefixes)
                    ' Slice CAB0-01: no symbol from the nomenclature -> the storno row's one is copied only when
                    ' the indicator sits on the same SS + classification; on any other it would be wrong.
                    If symbol.Length = 0 AndAlso CabCorrectionNoteRules.Matches(ind, _operations(_current)) Then symbol = txtSimbolCont.Text
                    txtSimbolContCorectie.Text = symbol
                    txtCodProgramCorectie.Text = CabCorrectionNoteRules.CorrectionProgram(ind, txtCodProgram.Text)
                Finally
                    _loading = False
                End Try
            End If
            EditorsChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteForm.cmbIndicator_SelectedIndexChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The note number a row on <paramref name="commitmentCode"/> gets: the number of another row of
    ''' this window on the same angajament, else the next number free both on the server and here.
    ''' </summary>
    Private Function NumberFor(commitmentCode As String, row As Integer) As Integer
        For i As Integer = 0 To _operations.Count - 1
            If i = row Then Continue For
            Dim n As Integer = RowNumber(i)
            If n > 0 AndAlso String.Equals(_drafts(i).CommitmentCode, commitmentCode, StringComparison.OrdinalIgnoreCase) Then Return n
        Next
        Return NextFreeNumber(row)
    End Function

    ' The first number free on the server, on every row of the grid but k_exceptRow (-1 = on every row)
    ' and not among k_given (numbers already promised to other rows).
    Private Function NextFreeNumber(k_exceptRow As Integer, Optional k_given As IEnumerable(Of Integer) = Nothing) As Integer
        Dim taken As New HashSet(Of Integer)(_preparation.UsedNumbers)
        If k_given IsNot Nothing Then taken.UnionWith(k_given)
        For i As Integer = 0 To _operations.Count - 1
            If i <> k_exceptRow AndAlso RowNumber(i) > 0 Then taken.Add(RowNumber(i))
        Next
        Dim candidate As Integer = Math.Max(1, _preparation.NextNumber)
        While taken.Contains(candidate)
            candidate += 1
        End While
        Return candidate
    End Function

    ' The row's note number; 0 when it is empty or not a number.
    Private Function RowNumber(row As Integer) As Integer
        Dim n As Integer
        If Integer.TryParse(If(_numberTexts(row), String.Empty).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, n) Then Return n
        Return 0
    End Function

    ' Every editor of the row: the draft follows what is typed.
    Private Sub RowEditor_TextChanged(sender As Object, e As EventArgs) _
        Handles txtSimbolCont.TextChanged, txtSimbolContCorectie.TextChanged, txtCodProgram.TextChanged,
                txtCodProgramCorectie.TextChanged, txtExplicatii.TextChanged, txtNrNota.TextChanged
        Try
            If _loading OrElse _current < 0 Then Return
            EditorsChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteForm.RowEditor_TextChanged", ex)
        End Try
    End Sub

    ' The date control raises ValueChanged (not TextChanged): same draft update as the text editors.
    Private Sub DataOper_ValueChanged(sender As Object, e As EventArgs) Handles txtDataOper.ValueChanged
        Try
            If _loading OrElse _current < 0 Then Return
            EditorsChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteForm.DataOper_ValueChanged", ex)
        End Try
    End Sub

    ' The notes' header (entity): only the save button depends on it.
    Private Sub HeaderEditor_TextChanged(sender As Object, e As EventArgs) _
        Handles txtDenumire.TextChanged, txtCif.TextChanged
        Try
            If _loading Then Return
            UpdateSaveEnabled()
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteForm.HeaderEditor_TextChanged", ex)
        End Try
    End Sub

    Private Sub EditorsChanged()
        Dim d As CabNoteCorrection = _drafts(_current)
        Dim commitment As CabCommitment = ChosenCommitment()
        Dim ind As CabCommitmentIndicator = ChosenIndicator()
        d.CommitmentCode = If(commitment Is Nothing, String.Empty, commitment.Code)
        d.IndicatorCode = If(ind Is Nothing, String.Empty, ind.Code.Trim().ToUpperInvariant())
        d.CodAi = If(ind Is Nothing, String.Empty, ind.CodAi)
        d.AccountSymbol = txtSimbolCont.Text.Trim().ToUpperInvariant()
        d.CorrectionAccountSymbol = txtSimbolContCorectie.Text.Trim().ToUpperInvariant()
        d.ProgramCode = txtCodProgram.Text.Trim()
        d.CorrectionProgramCode = txtCodProgramCorectie.Text.Trim()
        d.OriginalOperationDate = If(txtDataOper.HasValue, txtDataOper.Value.Date, Date.MinValue)
        d.Explanation = CabCorrectionNoteRules.CleanText(txtExplicatii.Text, CabCorrectionNoteRules.MaxExplanation, allowPunctuation:=True)
        _numberTexts(_current) = txtNrNota.Text.Trim()
        ShowRowState(_current)
    End Sub

    ''' <summary>The row's tick, its «Stare» cell and the line under the editors.</summary>
    Private Sub ShowRowState(index As Integer)
        If _skippedMode Then
            ' Read-only list: the rows are greyed and only «Reia rândul» works.
            grdOperatii.Rows(index).Enabled = False
            grdOperatii.InvalidateRow(index)
            If index = _current Then lblStare.Text = "Rând omis: nu se cere în «Operațiuni necorelate». «Reia rândul» îl aduce înapoi."
            UpdateSaveEnabled()
            Return
        End If
        Dim problems As List(Of String) = RowProblems(index)
        Dim done As Boolean = problems.Count = 0
        grdOperatii.Item(ColDone, index) = done
        grdOperatii.Item(ColState, index) = If(done, $"Completă — nota nr. {RowNumber(index)}", "De completat")
        grdOperatii.InvalidateRow(index)
        If index = _current Then
            Dim open As Integer = _operations.Count - CompleteCount()
            lblStare.Text = If(done,
                               If(open = 0, "Toate rândurile sunt complete: «Salvează».",
                                            $"Rând complet. Mai sunt de completat {open}."),
                               problems(0))
        End If
        UpdateSaveEnabled()
    End Sub

    ' What keeps a row from its tick: the correction's own rules and a note number.
    Private Function RowProblems(index As Integer) As List(Of String)
        Dim problems As List(Of String) = CabCorrectionNoteRules.ValidateCorrection(_drafts(index), Date.Today)
        If RowNumber(index) <= 0 Then problems.Add("Numărul notei trebuie să fie un număr mai mare ca 0.")
        ExplainMissingSymbols(index, problems)
        Return problems
    End Function

    ' Slice CAB0-01: a symbol left empty because its sector has no account in the nomenclature says so.
    Private Sub ExplainMissingSymbols(index As Integer, problems As List(Of String))
        Dim d As CabNoteCorrection = _drafts(index)
        If String.IsNullOrEmpty(d.AccountSymbol) Then
            ExplainMissingSymbol(problems, CabCorrectionNoteRules.StornoSymbolError, "stornare", _operations(index).SectorSource)
        End If
        If String.IsNullOrEmpty(d.CorrectionAccountSymbol) Then
            Dim k_indicator As CabCommitmentIndicator = _preparation.Commitments.
                Where(Function(k_c) String.Equals(k_c.Code, d.CommitmentCode, StringComparison.OrdinalIgnoreCase)).
                SelectMany(Function(k_c) k_c.Indicators).
                FirstOrDefault(Function(k_i) String.Equals(k_i.Code, d.IndicatorCode, StringComparison.OrdinalIgnoreCase))
            If k_indicator IsNot Nothing Then
                ExplainMissingSymbol(problems, CabCorrectionNoteRules.CorrectionSymbolError, "corecție", k_indicator.Ss)
            End If
        End If
    End Sub

    Private Sub ExplainMissingSymbol(problems As List(Of String), k_error As String, k_row As String, k_ss As String)
        Dim k_at As Integer = problems.IndexOf(k_error)
        Dim k_sector As String = If(k_ss, String.Empty).Trim()
        If k_at < 0 OrElse k_sector.Length < 2 Then Return
        k_sector = k_sector.Substring(0, 2)
        If _preparation.AccountPrefixes.ContainsKey(k_sector) Then Return
        problems(k_at) = $"Sectorul {k_sector} nu are cont în nomenclator: scrieți simbolul contului de {k_row}."
    End Sub

    Private Function CompleteCount() As Integer
        Return Enumerable.Range(0, _operations.Count).Where(Function(i) RowProblems(i).Count = 0).Count()
    End Function

    ' Slice CAB0-06: «Salvează» works while at least one row is ticked. Never in the list of omitted rows.
    Private Sub UpdateSaveEnabled()
        btnSalveaza.Enabled = Not _skippedMode AndAlso Not _saving AndAlso CompleteCount() > 0
        btnOmite.Enabled = _opsApi IsNot Nothing AndAlso Not _saving AndAlso _current >= 0 AndAlso _current < _operations.Count
        btnOmite.Text = If(_skippedMode, "Reia rândul", "Omite rândul")
    End Sub

    ''' <summary>
    ''' Slice 0088-06: «Omite rândul» (the grid) / «Reia rândul» (the list of omitted rows). Both are stored on the server
    ''' at once; the row then leaves this grid. UI boundary (async Sub): log and tell, never rethrow.
    ''' </summary>
    Private Async Sub btnOmite_Click(sender As Object, e As EventArgs) Handles btnOmite.Click
        Try
            If _opsApi Is Nothing OrElse _saving OrElse _current < 0 OrElse _current >= _operations.Count Then Return
            Dim op As UncorrectedOperation = _operations(_current)
            If Not _skippedMode Then
                Dim question As String = $"Omiți operațiunea {op.TreasuryReference} / nr. {op.DocumentNumber}?" & Environment.NewLine & Environment.NewLine &
                                         "Rândul dispare din «Operațiuni necorelate» și nu mai este numărat în meniu, până îl reiei din " &
                                         "Meniu → «Operațiuni omise»."
                If KBotMessage.Show(Me, question, "Nota de corecție", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            End If
            btnOmite.Enabled = False
            Dim k_ids As New List(Of Integer) From {op.IdFxp}
            Try
                Await _gate.RunAsync(Function() _opsApi.SetOperationsSkippedAsync(k_ids, Not _skippedMode, CancellationToken.None))
            Catch ex As ApiException
                GlobalErrorLog.Write("CabNoteForm.btnOmite_Click.Save", ex)
                KBotMessage.Show(Me, "Nu s-a salvat nimic: " & ex.Message, "Nota de corecție", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            Finally
                UpdateSaveEnabled()
            End Try
            RemoveRows({op})
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteForm.btnOmite_Click", ex)
            KBotMessage.Show(Me, "Rândul nu a putut fi " & If(_skippedMode, "reluat", "omis") & ": " & ex.Message, "Nota de corecție",
                             MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' The rows stored (omitted, brought back, or saved) leave this grid; what the operator filled on
    ' the others stays.
    Private Sub RemoveRows(k_gone As IReadOnlyCollection(Of UncorrectedOperation))
        For i As Integer = 0 To _operations.Count - 1
            _stash(_operations(i).IdFxp) = New StashedRow With {.Draft = _drafts(i), .NumberText = _numberTexts(i)}
        Next
        For Each k_op As UncorrectedOperation In k_gone
            _stash.Remove(k_op.IdFxp)
            _operations.Remove(k_op)
        Next
        _loading = True
        Try
            PopulateGrid()
        Finally
            _loading = False
        End Try
        ShowFirstOperation()
        ' Every row's tick and «Stare» again: the rebuild left them all «De completat».
        If Not _skippedMode Then
            For i As Integer = 0 To _operations.Count - 1
                ShowRowState(i)
            Next
        End If
    End Sub

    ''' <summary>What the operator filled for a row, kept while the grid is rebuilt.</summary>
    Private NotInheritable Class StashedRow
        Public Property Draft As CabNoteCorrection
        Public Property NumberText As String
    End Class

    Private Sub SetEditorsEnabled(enabled As Boolean)
        For Each c As Control In {CType(cmbAngajament, Control), cmbIndicator, txtSimbolCont, txtSimbolContCorectie,
                                  txtCodProgram, txtCodProgramCorectie, txtNrNota, txtDataOper, txtExplicatii,
                                  txtDenumire, txtCif}
            c.Enabled = enabled
        Next
    End Sub

End Class
