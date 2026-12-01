Option Strict On
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Globalization
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV03-06: a new document of a pay roll, for one kind. Below, what is left to book (the new document of the Access form Salarii2019): every row
''' starts ticked, with all that is left of it in «Curent». Above, the header (the Access form SalariiSavDoc2019): note, document number, date, kind of
''' document, journal and department, all required; «STAT PLATA» and «Secretariat» to start with. The note is an existing one or a new number. The box
''' saves by itself, so that a refusal of the server keeps what was typed.
''' <para>The same box changes a saved document (operator, 30.11.2026): its operations come ticked with their amounts, the rows left to book unticked. A
''' changed amount changes the operation, an unticked operation is deleted, a ticked row is added to the document.</para>
''' </summary>
Public Class SalariiDocumentForm

    Private Const Titlu As String = "Salarii"
    Private Const MesajIncomplet As String = "Nu ai completat toate informațiile!"
    Private Const FelImplicit As String = "ȘTAT PLATĂ"
    Private Const CompartimentImplicit As String = "Secretariat"
    Private Shared ReadOnly _kinds As String() = {"CEC", "CENTRALIZATOR", "NC", "OP", "OPTM", FelImplicit}

    Private Const ColTick As String = "ales"
    Private Const ColCurrent As String = "curent"

    Private Shared ReadOnly _romanian As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")

    Private _data As SalariiDocumente
    ' The saved document being changed; Nothing = a new one.
    Private _document As SalariiDocument
    ' The rows of the grid, and the operations of the saved document among them with the amount each has.
    Private ReadOnly _rows As New List(Of SalariiLinieDocument)()
    Private ReadOnly _saved As New Dictionary(Of SalariiLinieDocument, Decimal)()
    Private _title As String = String.Empty
    Private _year As Integer
    Private _saving As Boolean
    Private _filling As Boolean
    ' What the next click on the header of the ticks does (as Access: the first one unticks all).
    Private _allTicked As Boolean = True
    ' A warning about a typed amount waits to be shown: the button pressed with that amount still in its box does not go on.
    Private _warningPending As Boolean

    ''' <summary>Sends the new document to the server; throws <see cref="ApiException"/> with the reason of a refusal.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SaveDocument As Func(Of SalariiDocumentCerere, Task(Of Integer))

    Public Sub New()
        InitializeComponent()
        cmbNota.CaptionSelector = Function(k_o) CaptionOf(k_o)
        cmbJurnal.CaptionSelector = Function(k_o) CaptionOf(k_o)
        gridNou.CellTooltipTextProvider = Function(k_column, k_row) TooltipOf(k_column, k_row)
    End Sub

    ''' <param name="k_data">The kind of the pay roll: what is left to book, the notes, the journals and the departments.</param>
    ''' <param name="k_title">The pay roll and the kind, as shown on top.</param>
    ''' <param name="k_year">The work year.</param>
    ''' <param name="k_document">The saved document to change; Nothing = a new one.</param>
    Public Sub Prepare(k_data As SalariiDocumente, k_title As String, k_year As Integer, Optional k_document As SalariiDocument = Nothing)
        ArgumentNullException.ThrowIfNull(k_data)
        _data = k_data
        _document = k_document
        _title = If(k_title, String.Empty)
        _year = k_year
        FillRows()
        cmbNota.Items.Clear()
        cmbNota.Items.AddRange(k_data.Note.Cast(Of Object)().ToList())
        cmbJurnal.Items.Clear()
        cmbJurnal.Items.AddRange(k_data.Jurnale.Cast(Of Object)().ToList())
        cmbFel.Items.Clear()
        cmbFel.Items.AddRange(_kinds.Cast(Of Object)().ToList())
        cmbFel.Text = FelImplicit
        cmbCompartiment.Items.Clear()
        cmbCompartiment.Items.AddRange(k_data.Compartimente.Cast(Of Object)().ToList())
        cmbCompartiment.Text = CompartimentImplicit
        dtpData.ClearValue()   ' the date is chosen (as Access: empty to start with)
        If k_document IsNot Nothing Then ShowHeader(k_document)
    End Sub

    ' The header of the saved document, as it is.
    Private Sub ShowHeader(k_document As SalariiDocument)
        Text = "Modificare document"
        capBar.Text = "Modificare document"
        Dim k_note As SalariiNota = _data.Note.FirstOrDefault(Function(k_n) k_n.IdNota = k_document.IdNota)
        If k_note Is Nothing Then
            cmbNota.Text = k_document.NumarNC.ToString(CultureInfo.InvariantCulture)
        Else
            cmbNota.SelectedItem = k_note
        End If
        txtNumar.Text = k_document.Numar
        dtpData.Value = k_document.Data
        cmbFel.Text = k_document.FelDocument
        cmbJurnal.SelectedItem = _data.Jurnale.FirstOrDefault(Function(k_j) k_j.Id = k_document.IdJurnal.GetValueOrDefault())
        cmbCompartiment.Text = k_document.Compartiment
    End Sub

    ' ── The rows left to book: ticks and amounts ────────────────────────────────

    ' A new document, as Access: every row left starts ticked, with all that is left of it. A saved one: its operations ticked, with their
    ' amounts, then the rows left that it does not have yet, unticked.
    Private Sub CollectRows()
        _rows.Clear()
        _saved.Clear()
        If _document Is Nothing Then
            For Each k_line As SalariiLinieDocument In _data.Nou
                k_line.Ales = True
                k_line.Curent = k_line.Rest
                _rows.Add(k_line)
            Next
            Return
        End If
        For Each k_operation As SalariiLinieDocument In _document.Operatii
            k_operation.Ales = True
            ' What the operation may take: the amount of the row less what the other documents hold.
            k_operation.Rest = If(k_operation.Stat.HasValue, k_operation.Stat.Value - k_operation.AlteDoc, k_operation.Curent)
            _saved(k_operation) = k_operation.Curent
            _rows.Add(k_operation)
        Next
        Dim k_taken As New HashSet(Of Integer)(_document.Operatii.Where(Function(k_o) k_o.IdRand.HasValue).Select(Function(k_o) k_o.IdRand.Value))
        For Each k_line As SalariiLinieDocument In _data.Nou.Where(Function(k_l) Not k_taken.Contains(k_l.Id))
            k_line.Ales = False
            k_line.Curent = 0D
            _rows.Add(k_line)
        Next
    End Sub

    ' A row ticked or unticked: an operation of the document takes back its amount, a row left takes all that is left.
    Private Sub Tick(k_line As SalariiLinieDocument, k_ticked As Boolean)
        k_line.Ales = k_ticked
        Dim k_amount As Decimal = 0D
        If k_ticked AndAlso Not _saved.TryGetValue(k_line, k_amount) Then k_amount = k_line.Rest
        k_line.Curent = k_amount
    End Sub

    ' The operations of the saved document that are to be deleted.
    Private Function GivenUp() As Integer
        Return _saved.Keys.Where(Function(k_l) Not k_l.Ales OrElse k_l.Curent = 0D).Count()
    End Function

    Private Sub FillRows()
        For Each k_key As String In New String() {"stat", "alte", ColCurrent}
            gridNou.Column(k_key).DecimalPlaces = _data.Zecimale
        Next
        CollectRows()
        _allTicked = _document Is Nothing
        _filling = True
        gridNou.BeginUpdate()
        Try
            gridNou.ClearRows()
            For Each k_line As SalariiLinieDocument In _rows
                Dim k_row As KBotDataRow = gridNou.AddRow()
                k_row.Tag = k_line
                SalariiPage.FillLine(k_row, k_line)
                If k_line.Stat.HasValue Then k_row("stat") = k_line.Stat.Value
                k_row("alte") = k_line.AlteDoc
                k_row(ColTick) = k_line.Ales
                k_row(ColCurrent) = k_line.Curent
            Next
        Finally
            gridNou.EndUpdate()
            _filling = False
        End Try
        ShowSummary()
    End Sub

    ' The rows that go into the document.
    Private Function ChosenRows() As List(Of SalariiLinieDocument)
        Return _rows.Where(Function(k_l) k_l.Ales AndAlso k_l.Curent <> 0D).ToList()
    End Function

    Private Sub ShowSummary()
        Dim k_rows As List(Of SalariiLinieDocument) = ChosenRows()
        Dim k_format As String = "N" & _data.Zecimale.ToString(CultureInfo.InvariantCulture)
        lblStat.Text = _title & vbCrLf & String.Format(_romanian, "Rânduri alese: {0}  ·  total {1}",
                                                       k_rows.Count, k_rows.Sum(Function(k_r) k_r.Curent).ToString(k_format, _romanian))
        Dim k_gone As Integer = GivenUp()
        If k_gone > 0 Then lblStat.Text &= $"  ·  operații de șters: {k_gone}"
    End Sub

    ' UI boundary (event handler). As Access: ticking a row takes all that is left of it, unticking empties it; an amount of zero unticks it.
    ' An amount over what is left is taken, with a warning (operator, 30.11.2026).
    Private Sub GridNou_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridNou.CellValueChanged
        Try
            If _filling OrElse _data Is Nothing OrElse e.RowIndex < 0 OrElse e.RowIndex >= gridNou.Rows.Count Then Return
            Dim k_line As SalariiLinieDocument = TryCast(gridNou.Rows(e.RowIndex).Tag, SalariiLinieDocument)
            If k_line Is Nothing Then Return
            Dim k_column As String = e.ColumnKey
            Dim k_value As Object = e.NewValue
            Dim k_warning As String = String.Empty
            If String.Equals(k_column, ColTick, StringComparison.Ordinal) Then
                Tick(k_line, Convert.ToBoolean(k_value, CultureInfo.InvariantCulture))
            ElseIf String.Equals(k_column, ColCurrent, StringComparison.Ordinal) Then
                Dim k_typed As Decimal? = Nothing
                If Not SalariiPage.TryReadAmount(k_value, k_typed) Then
                    k_warning = "Suma scrisă nu este un număr."
                ElseIf k_typed.HasValue AndAlso Decimal.Round(k_typed.Value, _data.Zecimale) <> k_typed.Value Then
                    k_warning = If(_data.Zecimale = 0, "Statul nu are zecimale.", "Suma poate avea cel mult două zecimale.")
                Else
                    k_line.Curent = k_typed.GetValueOrDefault()
                    ' On a saved document an amount written ticks its row: it is never left out without being seen.
                    If _document IsNot Nothing AndAlso k_line.Curent <> 0D Then k_line.Ales = True
                    If k_line.Curent = 0D Then
                        k_line.Ales = False
                    ElseIf Math.Abs(k_line.Curent) > Math.Abs(k_line.Rest) OrElse Math.Sign(k_line.Curent) <> Math.Sign(k_line.Rest) Then
                        k_warning = "Suma depășește ce a rămas de înregistrat pe rând (" & k_line.Rest.ToString(
                            "N" & _data.Zecimale.ToString(CultureInfo.InvariantCulture), _romanian) & ")."
                    End If
                End If
            Else
                Return
            End If
            If k_warning.Length > 0 Then _warningPending = True
            ' The grid finishes its own commit first.
            BeginInvoke(New Action(Sub() ShowTyped(k_warning)))
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiDocumentForm.GridNou_CellValueChanged", ex)
        End Try
    End Sub

    ' UI boundary (deferred call).
    Private Sub ShowTyped(k_warning As String)
        Try
            If IsDisposed OrElse _data Is Nothing Then Return
            ShowTicks()
            If k_warning.Length > 0 Then
                KBotMessage.Show(Me, k_warning, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                _warningPending = False
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiDocumentForm.ShowTyped", ex)
        End Try
    End Sub

    ' The ticks and the amounts of the model on the grid.
    Private Sub ShowTicks()
        _filling = True
        gridNou.BeginUpdate()
        Try
            For Each k_row As KBotDataRow In gridNou.Rows
                Dim k_line As SalariiLinieDocument = TryCast(k_row.Tag, SalariiLinieDocument)
                If k_line Is Nothing Then Continue For
                k_row(ColTick) = k_line.Ales
                k_row(ColCurrent) = k_line.Curent
            Next
        Finally
            gridNou.EndUpdate()
            _filling = False
        End Try
        gridNou.Invalidate()
        ShowSummary()
    End Sub

    ' UI boundary (event handler): a click on the header of the ticks ticks or unticks every row. A new document keeps the amounts (as Access); on a
    ' saved one each row gets or loses its amount, as when ticked by hand.
    Private Sub GridNou_HeaderClick(sender As Object, e As KBotCellEventArgs) Handles gridNou.HeaderClick
        Try
            If _saving OrElse _data Is Nothing OrElse Not String.Equals(e.ColumnKey, ColTick, StringComparison.Ordinal) Then Return
            gridNou.CommitPendingEdit()
            _allTicked = Not _allTicked
            For Each k_line As SalariiLinieDocument In _rows
                If _document Is Nothing Then
                    k_line.Ales = _allTicked
                Else
                    Tick(k_line, _allTicked)
                End If
            Next
            ShowTicks()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiDocumentForm.GridNou_HeaderClick", ex)
        End Try
    End Sub

    ' UI boundary (called by the grid).
    Private Shared Function TooltipOf(k_column As String, k_row As KBotDataRow) As String
        Try
            Dim k_line As SalariiLinieDocument = TryCast(k_row.Tag, SalariiLinieDocument)
            Return If(k_line Is Nothing, Nothing, SalariiPage.LineTooltip(k_column, k_line))
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiDocumentForm.TooltipOf", ex)
            Return Nothing
        End Try
    End Function

    ' ── The header ──────────────────────────────────────────────────────────────

    Private Shared Function CaptionOf(k_item As Object) As String
        Dim k_note As SalariiNota = TryCast(k_item, SalariiNota)
        If k_note IsNot Nothing Then Return k_note.Numar.ToString(CultureInfo.InvariantCulture)
        Dim k_journal As SalariiJurnal = TryCast(k_item, SalariiJurnal)
        If k_journal IsNot Nothing Then Return If(k_journal.Denumire.Length = 0, k_journal.Cod, $"{k_journal.Cod} - {k_journal.Denumire}")
        Return Convert.ToString(k_item, CultureInfo.InvariantCulture)
    End Function

    ' The request from the boxes; Nothing = something is missing or wrong, already told.
    Private Function Request(k_rows As IReadOnlyList(Of SalariiLinieDocument)) As SalariiDocumentCerere
        Dim k_noteText As String = cmbNota.Text.Trim()
        Dim k_number As String = txtNumar.Text.Trim()
        Dim k_kind As String = cmbFel.Text.Trim()
        Dim k_department As String = cmbCompartiment.Text.Trim()
        Dim k_journal As SalariiJurnal = TryCast(cmbJurnal.SelectedItem, SalariiJurnal)
        Dim k_missing As Control = Nothing
        If k_noteText.Length = 0 Then
            k_missing = cmbNota
        ElseIf k_number.Length = 0 Then
            k_missing = txtNumar
        ElseIf Not dtpData.HasValue Then
            k_missing = dtpData
        ElseIf k_kind.Length = 0 Then
            k_missing = cmbFel
        ElseIf k_journal Is Nothing Then
            k_missing = cmbJurnal
        ElseIf k_department.Length = 0 Then
            k_missing = cmbCompartiment
        End If
        If k_missing IsNot Nothing Then
            Refuz(MesajIncomplet, k_missing)
            Return Nothing
        End If
        Dim k_noteNumber As Integer
        If Not Integer.TryParse(k_noteText, NumberStyles.None, CultureInfo.InvariantCulture, k_noteNumber) OrElse k_noteNumber <= 0 Then
            Refuz("Numărul notei contabile trebuie să fie un număr întreg pozitiv.", cmbNota)
            Return Nothing
        End If
        Dim k_note As SalariiNota = _data.Note.FirstOrDefault(Function(k_n) k_n.Numar = k_noteNumber)
        Dim k_added As IReadOnlyList(Of SalariiLinieDocument) = k_rows.Where(Function(k_l) Not _saved.ContainsKey(k_l)).ToList()
        Dim k_operations As List(Of SalariiOperatieCerere) = _saved.Select(
            Function(k_p) New SalariiOperatieCerere() With {
                .IdOper = k_p.Key.Id, .Vechi = k_p.Value, .Suma = If(k_p.Key.Ales, k_p.Key.Curent, 0D)}).ToList()
        Return New SalariiDocumentCerere() With {
            .IdDocument = _document?.IdDocument, .Operatii = k_operations,
            .IdStat = _data.IdStat, .Fel = _data.Fel, .An = _year, .IdNota = k_note?.IdNota, .NumarNC = k_noteNumber, .Numar = k_number,
            .Data = dtpData.Value.Date, .FelDocument = k_kind, .IdJurnal = k_journal.Id, .Compartiment = k_department, .Randuri = k_added}
    End Function

    ' UI boundary (button). A refusal of the server is shown and the box stays.
    Private Async Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            If _saving OrElse _data Is Nothing OrElse SaveDocument Is Nothing Then Return
            gridNou.CommitPendingEdit()          ' an amount still in its box is taken now
            If _warningPending Then Return       ' the operator reads the warning and presses again
            Dim k_rows As List(Of SalariiLinieDocument) = ChosenRows()
            If k_rows.Count = 0 Then
                Refuz(If(_document Is Nothing, "Nu există înregistrări cărora le poți genera operații contabile!",
                         "Documentul ar rămâne fără nicio operație. Folosiți «Șterge document»."), gridNou)
                Return
            End If
            Dim k_request As SalariiDocumentCerere = Request(k_rows)
            If k_request Is Nothing Then Return
            ' Nothing is deleted without the operator knowing it.
            Dim k_gone As Integer = GivenUp()
            If k_gone > 0 AndAlso KBotMessage.Show(Me, $"Operații din document care vor fi șterse: {k_gone}. Continuați?", "CONFIRMARE",
                                                   MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            _saving = True
            btnSalveaza.Enabled = False
            btnRenunta.Enabled = False
            Try
                Await SaveDocument(k_request).ConfigureAwait(True)
            Finally
                _saving = False
                If Not IsDisposed Then
                    btnSalveaza.Enabled = True
                    btnRenunta.Enabled = True
                End If
            End Try
            If IsDisposed Then Return
            DialogResult = DialogResult.OK
            Close()
        Catch ex As ApiException
            GlobalErrorLog.Write("SalariiDocumentForm.BtnSalveaza_Click", ex)
            ' Without a clear refusal the document may have been saved: the operator checks before trying again.
            Dim k_unsure As Boolean = Not ex.StatusCode.HasValue OrElse ex.StatusCode.Value >= 500
            If Not IsDisposed Then
                KBotMessage.Show(Me, If(k_unsure, ex.Message & vbCrLf & "Închideți caseta și verificați documentele statului înainte de a relua.", ex.Message),
                                 Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiDocumentForm.BtnSalveaza_Click", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Documentul nu a putut fi salvat. Detalii în jurnalul de erori.", Titlu,
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Try
    End Sub

    ' UI boundary (event handler): not closed while the document is being saved.
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        MyBase.OnFormClosing(e)
        If _saving AndAlso e.CloseReason = CloseReason.UserClosing Then e.Cancel = True
    End Sub

    Private Sub Refuz(k_message As String, k_box As Control)
        KBotMessage.Show(Me, k_message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        k_box.Focus()
    End Sub

End Class
