Option Strict On
Imports System.Collections.Generic
Imports System.ComponentModel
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

' Slice AV03-06, part 2: the operations of a saved pay roll (the right side of the Access form Salarii2019), on the same two grids as the pay roll:
' ANG on top, VA / PC / PN under the list of kinds. The bar on top chooses between «Stat Salarii» and «Operatii Contabile»; on its right are the
' saved documents of the kind of the active grid (the one last clicked), and the chosen document fills its grid. «Adauga document» (a box with what
' is left to book), «Modifica operatie», «Sterge operatie» and «Sterge document» are in the ribbon and work on the active grid.
Partial Public Class SalariiPage

    Private Const ViewStat As String = "stat"
    Private Const ViewOperations As String = "op"
    Private Const KindAng As String = "ANG"
    Private Const ColClsf As String = "clsf"
    Private Const ColStat As String = "stat"

    ' The pay roll whose operations are on screen; Nothing = the view of the pay roll.
    Private _opStat As Integer?
    ' The kind of the active grid (ANG, VA, PC, PN).
    Private _opKind As String = String.Empty
    ' The kind of the lower grid (VA, PC, PN), and the one it is filled with.
    Private _opLower As String = FelVa
    Private _opShownLower As String = String.Empty
    ' What the server sent, by kind, and the chosen document of each kind.
    Private ReadOnly _opData As New Dictionary(Of String, SalariiDocumente)(StringComparer.Ordinal)
    Private ReadOnly _opChosen As New Dictionary(Of String, Integer)(StringComparer.Ordinal)

    ''' <summary>
    ''' Opens the editor of an accounting operation (the operation, the subunit, the year of its note); True = it was saved. Given by the window.
    ''' </summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property OpenOperationEditor As Func(Of Integer, Integer, Integer, Task(Of Boolean))

    Private ReadOnly Property InOperations As Boolean
        Get
            Return _opStat.HasValue
        End Get
    End Property

    Private Shared Function KindName(k_kind As String) As String
        Select Case k_kind
            Case KindAng : Return "Angajamente"
            Case FelVa : Return "Rețineri"
            Case FelPc : Return "Plată Card"
            Case FelPn : Return "Numerar"
            Case Else
                Throw New ArgumentException($"Unknown kind '{k_kind}'.", NameOf(k_kind))
        End Select
    End Function

    ' ── Opening and closing the view ────────────────────────────────────────────

    ' A pay roll not saved cannot be booked: it is asked about first. k_kind = the kind to make active.
    Private Async Function OpenOperationsAsync(k_idStat As Integer, k_kind As String) As Task
        If _opStat.GetValueOrDefault() = k_idStat Then
            Await ActivateKindAsync(k_kind).ConfigureAwait(True)
            Return
        End If
        FlushTyped()
        If Not Await CommitAsync().ConfigureAwait(True) Then
            SyncSelection()
            RefreshState()
            Return
        End If
        If IsDisposed OrElse _busy Then Return
        Dim k_entry As SalariiStatArbore = EntryOf(k_idStat)
        Dim k_lower As String = If(String.Equals(k_kind, KindAng, StringComparison.Ordinal), _fel, k_kind)
        If String.Equals(k_lower, FelPn, StringComparison.Ordinal) AndAlso (k_entry Is Nothing OrElse Not k_entry.ArePn) Then k_lower = FelVa
        CloseOperations()
        ResetStat()
        _opStat = k_idStat
        _opKind = k_kind
        _opLower = k_lower
        ApplyGridMode()
        Await LoadOperationsAsync().ConfigureAwait(True)
    End Function

    Private Sub CloseOperations()
        If Not InOperations Then Return
        _opStat = Nothing
        _opKind = String.Empty
        _opShownLower = String.Empty
        _opData.Clear()
        _opChosen.Clear()
        ClearGrids()
        ClearDocumentList()
        SetStatus(String.Empty)
        ApplyGridMode()
        RefreshState()
    End Sub

    ' The same two grids show a pay roll or its operations: other columns, other headers.
    Private Sub ApplyGridMode()
        Dim k_op As Boolean = InOperations
        Dim k_extra As KBotColumnVisibility = If(k_op, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
        Dim k_state As KBotColumnVisibility = If(k_op, KBotColumnVisibility.Hidden, KBotColumnVisibility.Visible)
        gridLinii.Column(ColClsf).Visible = k_extra
        For Each k_grid As KBotDataView In {gridAng, gridLinii}
            k_grid.Column(ColStare).Visible = k_state
            k_grid.Column(ColStat).Visible = k_extra
            k_grid.Column(ColSuma).HeaderText = If(k_op, "Curent", "Valoare")
            k_grid.Column(ColSuma).ReadOnly = k_op
            ' The accounts give up room to the «Stat» column; what is left goes to the explanation.
            Dim k_account As Decimal = If(k_op, 18D, If(ReferenceEquals(k_grid, gridAng), 24D, 26D))
            k_grid.Column("contd").WidthPercent = k_account
            k_grid.Column("contc").WidthPercent = k_account
            k_grid.Column(ColSuma).WidthPercent = If(k_op, 11D, 13D)
        Next
        gridAng.FooterCaption = If(k_op, "Total Angajamente", "Total stat de plată")
        chkZecimale.Visible = Not k_op
    End Sub

    ' The bar on top is there for a saved pay roll only. Called with every change of the state of the page.
    Private Sub ShowTopBar()
        Dim k_saved As Boolean = InOperations OrElse (_stat IsNot Nothing AndAlso _stat.Antet.IdStat.HasValue)
        splitVedere.Visible = OperationsViewEnabled AndAlso k_saved
        Dim k_was As Boolean = _filling
        _filling = True
        Try
            If k_saved Then
                navVedere.SelectedKey = If(InOperations, ViewOperations, ViewStat)
            Else
                navVedere.ClearSelection()
            End If
            navVedere.SetItemEnabled(ViewStat, Not _busy)
            navVedere.SetItemEnabled(ViewOperations, Not _busy)
        Finally
            _filling = k_was
        End Try
        If Not InOperations Then ClearDocumentList()
    End Sub

    ' UI boundary (event handler): «Stat Salarii» / «Operatii Contabile».
    Private Async Sub NavVedere_SelectionChanged(k_key As String) Handles navVedere.SelectionChanged
        Try
            If _filling OrElse String.IsNullOrEmpty(k_key) Then Return
            If _busy Then
                ShowTopBar()
                Return
            End If
            If String.Equals(k_key, ViewOperations, StringComparison.Ordinal) Then
                If Not InOperations AndAlso _stat IsNot Nothing AndAlso _stat.Antet.IdStat.HasValue Then
                    Await OpenOperationsAsync(_stat.Antet.IdStat.Value, KindAng).ConfigureAwait(True)
                End If
            ElseIf InOperations Then
                Dim k_id As Integer = _opStat.Value
                CloseOperations()
                Await OpenStatAsync(k_id).ConfigureAwait(True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.NavVedere_SelectionChanged", ex)
        End Try
    End Sub

    ' ── Data ────────────────────────────────────────────────────────────────────

    ' Reads what is not read yet of the two kinds on screen, then shows them.
    Private Async Function LoadOperationsAsync() As Task
        If Not InOperations Then Return
        Try
            SetBusy(True)
            SetStatus("Se încarcă…")
            Dim k_id As Integer = _opStat.Value
            For Each k_kind As String In New String() {KindAng, _opLower}
                If _opData.ContainsKey(k_kind) Then Continue For
                Dim k_wanted As String = k_kind
                Dim k_data As SalariiDocumente = Await _gate.RunAsync(
                    Function() _api.GetDocumenteSalariiAsync(k_id, k_wanted, _session.An, CancellationToken.None)).ConfigureAwait(True)
                If IsDisposed OrElse _opStat.GetValueOrDefault() <> k_id Then Return
                _opData(k_wanted) = k_data
            Next
            ShowOperations()
        Catch ex As ApiException
            GlobalErrorLog.Write("SalariiPage.LoadOperationsAsync", ex)
            If Not IsDisposed Then
                SetStatus(ex.Message)
                KBotMessage.Show(Me, ex.Message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.LoadOperationsAsync", ex)
            If Not IsDisposed Then SetStatus("Documentele nu au putut fi citite. Detalii în jurnalul de erori.")
        Finally
            If Not IsDisposed Then
                SetBusy(False)
                SyncSelection()
            End If
        End Try
    End Function

    Private Function ActiveData() As SalariiDocumente
        Dim k_data As SalariiDocumente = Nothing
        If InOperations Then _opData.TryGetValue(_opKind, k_data)
        Return k_data
    End Function

    ' The chosen document of a kind: the one picked, else the first one. Nothing = the kind has none (or is not read).
    Private Function ChosenDocument(k_kind As String) As SalariiDocument
        Dim k_data As SalariiDocumente = Nothing
        If Not InOperations OrElse Not _opData.TryGetValue(k_kind, k_data) Then Return Nothing
        Dim k_id As Integer = 0
        _opChosen.TryGetValue(k_kind, k_id)
        Return If(k_data.Documente.FirstOrDefault(Function(k_d) k_d.IdDocument = k_id), k_data.Documente.FirstOrDefault())
    End Function

    Private Function ActiveGrid() As KBotDataView
        Return If(String.Equals(_opKind, KindAng, StringComparison.Ordinal), gridAng, gridLinii)
    End Function

    ' ── What is on screen ───────────────────────────────────────────────────────

    Private Sub ShowOperations()
        FillOperationGrid(gridAng, KindAng)
        FillLowerOperations()
        ShowDocumentList()
        DescribeDocument()
        RefreshState()
    End Sub

    Private Sub FillLowerOperations()
        Dim k_was As Boolean = _filling
        _filling = True
        Try
            navFel.SelectedKey = _opLower
        Finally
            _filling = k_was
        End Try
        FillOperationGrid(gridLinii, _opLower)
        _opShownLower = _opLower
        ShowFooter()
    End Sub

    ' The operations of the chosen document of a kind.
    Private Sub FillOperationGrid(k_grid As KBotDataView, k_kind As String)
        Dim k_data As SalariiDocumente = Nothing
        _opData.TryGetValue(k_kind, k_data)
        Dim k_document As SalariiDocument = ChosenDocument(k_kind)
        _filling = True
        k_grid.BeginUpdate()
        Try
            k_grid.ClearRows()
            If k_data IsNot Nothing Then
                k_grid.Column(ColStat).DecimalPlaces = k_data.Zecimale
                k_grid.Column(ColSuma).DecimalPlaces = k_data.Zecimale
            End If
            If k_document IsNot Nothing Then
                For Each k_line As SalariiLinieDocument In k_document.Operatii
                    Dim k_row As KBotDataRow = k_grid.AddRow()
                    k_row.Tag = k_line
                    FillLine(k_row, k_line)
                    k_row(ColStat) = Boxed(k_line.Stat)
                    k_row(ColSuma) = k_line.Curent
                Next
            End If
        Finally
            k_grid.EndUpdate()
            _filling = False
        End Try
    End Sub

    ' The cells an operation and a row left to book have in common.
    Friend Shared Sub FillLine(k_row As KBotDataRow, k_line As SalariiLinieDocument)
        Dim k_code As String = k_line.Clasificatie
        k_row(ColClsf) = If(k_code.Length > 8, k_code.Substring(k_code.Length - 8), k_code)
        k_row("explicatie") = k_line.Explicatie
        k_row("contd") = k_line.ContDebit
        k_row("partd") = k_line.PartDebit
        k_row("contc") = k_line.ContCredit
        k_row("partc") = k_line.PartCredit
    End Sub

    Private Shared Function DocumentKey(k_document As SalariiDocument) As String
        Return "d" & k_document.IdDocument.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Sub ClearDocumentList()
        If navDoc.Items.Count = 0 Then Return
        Dim k_was As Boolean = _filling
        _filling = True
        Try
            navDoc.ClearSelection()
            navDoc.Items.Clear()
        Finally
            _filling = k_was
        End Try
    End Sub

    ' On the right of the top bar: the documents of the kind of the active grid.
    Private Sub ShowDocumentList()
        ClearDocumentList()
        Dim k_data As SalariiDocumente = ActiveData()
        If k_data Is Nothing Then Return
        Dim k_was As Boolean = _filling
        _filling = True
        Try
            For Each k_document As SalariiDocument In k_data.Documente
                navDoc.AddItem(DocumentKey(k_document), String.Format(CultureInfo.InvariantCulture, "{0} - {1:dd.MM.yyyy}",
                                                                      k_document.Numar, k_document.Data), KBotNavAlign.Far)
            Next
            Dim k_chosen As SalariiDocument = ChosenDocument(_opKind)
            If k_chosen IsNot Nothing Then navDoc.SelectedKey = DocumentKey(k_chosen)
        Finally
            _filling = k_was
        End Try
    End Sub

    ' The status line: whose documents are listed and what the chosen one is.
    Private Sub DescribeDocument()
        Dim k_data As SalariiDocumente = ActiveData()
        If k_data Is Nothing Then Return
        Dim k_document As SalariiDocument = ChosenDocument(_opKind)
        If k_document IsNot Nothing Then
            SetStatus(String.Format(CultureInfo.InvariantCulture, "{0}: nota {1}  ·  document {2} din {3:dd.MM.yyyy}  ·  {4}",
                                    KindName(_opKind), k_document.NumarNC, k_document.Numar, k_document.Data, k_document.FelDocument))
        ElseIf k_data.RefuzNou.Length > 0 Then
            SetStatus($"{KindName(_opKind)}: {k_data.RefuzNou}")
        ElseIf k_data.Nou.Count = 0 Then
            SetStatus($"{KindName(_opKind)}: nu mai este nimic de înregistrat.")
        Else
            SetStatus($"{KindName(_opKind)}: niciun document. Apăsați «Adaugă document».")
        End If
    End Sub

    ' ── The active grid and the chosen document ─────────────────────────────────

    ' Makes a kind the active one: its documents are listed. A lower kind also fills the lower grid.
    Private Async Function ActivateKindAsync(k_kind As String) As Task
        If Not InOperations OrElse _busy Then Return
        Dim k_lower As Boolean = Not String.Equals(k_kind, KindAng, StringComparison.Ordinal)
        ' Nothing to do for the kind already active, read and shown (a failed reading is tried again).
        If String.Equals(k_kind, _opKind, StringComparison.Ordinal) AndAlso _opData.ContainsKey(k_kind) AndAlso
           (Not k_lower OrElse String.Equals(k_kind, _opShownLower, StringComparison.Ordinal)) Then Return
        _opKind = k_kind
        If k_lower Then _opLower = k_kind
        If Not _opData.ContainsKey(KindAng) OrElse Not _opData.ContainsKey(_opLower) Then
            Await LoadOperationsAsync().ConfigureAwait(True)
            Return
        End If
        ' The grid being clicked is not filled again: only a lower grid that shows another kind.
        If Not String.Equals(_opLower, _opShownLower, StringComparison.Ordinal) Then FillLowerOperations()
        ShowDocumentList()
        DescribeDocument()
        SyncSelection()
        RefreshState()
    End Function

    ' UI boundary: started without await.
    Private Async Sub ActivateKind(k_kind As String)
        Try
            Await ActivateKindAsync(k_kind).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.ActivateKind", ex)
        End Try
    End Sub

    ' UI boundary (event handler): a click or the focus on a grid makes it the active one. A locked page moves the focus by itself: ignored.
    Private Sub Grid_Activated(sender As Object, e As EventArgs) _
        Handles gridAng.MouseDown, gridAng.Enter, gridLinii.MouseDown, gridLinii.Enter
        Try
            If Not InOperations OrElse _busy OrElse _filling Then Return
            ActivateKind(If(ReferenceEquals(sender, gridAng), KindAng, _opLower))
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.Grid_Activated", ex)
        End Try
    End Sub

    ' UI boundary (event handler): a click on the kind already chosen under the top grid also makes the lower grid the active one.
    Private Sub NavFel_MouseUp(sender As Object, e As MouseEventArgs) Handles navFel.MouseUp
        Try
            If InOperations AndAlso Not _busy Then ActivateKind(_opLower)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.NavFel_MouseUp", ex)
        End Try
    End Sub

    ' UI boundary (event handler): a document picked on the right of the top bar.
    Private Sub NavDoc_SelectionChanged(k_key As String) Handles navDoc.SelectionChanged
        Try
            If _filling OrElse String.IsNullOrEmpty(k_key) Then Return
            Dim k_data As SalariiDocumente = ActiveData()
            If _busy OrElse k_data Is Nothing Then Return
            Dim k_document As SalariiDocument = k_data.Documente.FirstOrDefault(
                Function(k_d) String.Equals(DocumentKey(k_d), k_key, StringComparison.Ordinal))
            If k_document Is Nothing Then Return
            _opChosen(_opKind) = k_document.IdDocument
            FillOperationGrid(ActiveGrid(), _opKind)
            ShowFooter()
            DescribeDocument()
            RefreshState()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.NavDoc_SelectionChanged", ex)
        End Try
    End Sub

    ' UI boundary (event handler): the ribbon follows the chosen operation.
    Private Sub Grid_OperationChosen(sender As Object, e As EventArgs) Handles gridAng.SelectionChanged, gridLinii.SelectionChanged
        Try
            If InOperations AndAlso Not _filling Then RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.Grid_OperationChosen", ex)
        End Try
    End Sub

    ' UI boundary (event handler): a double click opens the operation (as Access).
    Private Sub Grid_OperationDoubleClick(sender As Object, e As KBotCellEventArgs) Handles gridAng.CellDoubleClick, gridLinii.CellDoubleClick
        Try
            If InOperations AndAlso e.RowIndex >= 0 Then EditOperationFromRibbon()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.Grid_OperationDoubleClick", ex)
        End Try
    End Sub

    ' The chosen row of the active grid.
    Private Function ChosenOperation() As SalariiLinieDocument
        If Not InOperations Then Return Nothing
        Dim k_grid As KBotDataView = ActiveGrid()
        Dim k_index As Integer = k_grid.CurrentRowIndex
        If k_index < 0 OrElse k_index >= k_grid.Rows.Count Then Return Nothing
        Return TryCast(k_grid.Rows(k_index).Tag, SalariiLinieDocument)
    End Function

    ' ── Ribbon actions ──────────────────────────────────────────────────────────

    ' The pay roll and the kind, as the operator reads them.
    Private Function OperationsTitle() As String
        Dim k_entry As SalariiStatArbore = EntryOf(_opStat.GetValueOrDefault())
        If k_entry Is Nothing Then Return KindName(_opKind)
        Return $"{FormCode(k_entry.Antet.ClsfF)} · {MonthCaption(k_entry.Antet.Luna, k_entry.Antet.An)} · {k_entry.Antet.Explicatie} · {KindName(_opKind)}"
    End Function

    ' UI boundary: started without await.
    Private Async Sub AddDocumentFromRibbon()
        Try
            Dim k_data As SalariiDocumente = ActiveData()
            If _busy OrElse k_data Is Nothing Then Return
            If k_data.RefuzNou.Length > 0 Then
                KBotMessage.Show(Me, k_data.RefuzNou, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If k_data.Nou.Count = 0 Then
                KBotMessage.Show(Me, "Nu există înregistrări cărora le poți genera operații contabile!", Titlu,
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim k_kind As String = _opKind
            Dim k_new As Integer = 0
            Using k_box As New SalariiDocumentForm()
                k_box.Prepare(k_data, OperationsTitle(), _session.An)
                k_box.SaveDocument = Async Function(k_request)
                                         k_new = Await _gate.RunAsync(
                                             Function() _api.AdaugaDocumentSalariiAsync(k_request, CancellationToken.None)).ConfigureAwait(True)
                                         Return k_new
                                     End Function
                If k_box.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            End Using
            Await ReloadOperationsAsync(k_kind, k_new).ConfigureAwait(True)
            If Not IsDisposed AndAlso InOperations Then SetStatus("Documentul a fost adăugat.")
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.AddDocumentFromRibbon", ex)
        End Try
    End Sub

    ' The tree (its icons and sums) and the documents, read again; k_idDocument = the one to show for the kind.
    Private Async Function ReloadOperationsAsync(k_kind As String, k_idDocument As Integer) As Task
        _opData.Clear()
        _opShownLower = String.Empty
        _opChosen(k_kind) = k_idDocument
        ' What is on screen is no longer true: it comes back with the new reading.
        ClearGrids()
        ClearDocumentList()
        Await LoadContextAsync().ConfigureAwait(True)
        If Not IsDisposed Then Await LoadOperationsAsync().ConfigureAwait(True)
    End Function

    ' UI boundary: started without await.
    Private Async Sub EditOperationFromRibbon()
        Try
            Dim k_line As SalariiLinieDocument = ChosenOperation()
            Dim k_document As SalariiDocument = ChosenDocument(_opKind)
            If _busy OrElse k_document Is Nothing OrElse k_line Is Nothing OrElse OpenOperationEditor Is Nothing Then Return
            Dim k_kind As String = _opKind
            If Not Await OpenOperationEditor(k_line.Id, _idSubunitate, k_document.An).ConfigureAwait(True) Then Return
            If Not IsDisposed AndAlso InOperations Then Await ReloadOperationsAsync(k_kind, k_document.IdDocument).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.EditOperationFromRibbon", ex)
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub DeleteOperationFromRibbon()
        Try
            Dim k_line As SalariiLinieDocument = ChosenOperation()
            Dim k_document As SalariiDocument = ChosenDocument(_opKind)
            If _busy OrElse k_document Is Nothing OrElse k_line Is Nothing Then Return
            Dim k_kind As String = _opKind
            If KBotMessage.Show(Me, "Dorești ștergerea operației selectate (rândului curent)?", "CONFIRMARE",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Dim k_id As Integer = k_line.Id
            If Not Await ChangeSavedAsync(Async Function() As Task(Of Boolean)
                                              Await _api.StergeOperatieSalariiAsync(k_id, CancellationToken.None).ConfigureAwait(True)
                                              Return True
                                          End Function).ConfigureAwait(True) Then Return
            Await ReloadOperationsAsync(k_kind, k_document.IdDocument).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.DeleteOperationFromRibbon", ex)
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub DeleteDocumentFromRibbon()
        Try
            Dim k_document As SalariiDocument = ChosenDocument(_opKind)
            If _busy OrElse k_document Is Nothing Then Return
            Dim k_kind As String = _opKind
            Dim k_entry As SalariiStatArbore = EntryOf(_opStat.GetValueOrDefault())
            Dim k_month As String = If(k_entry Is Nothing, String.Empty,
                                       String.Format(CultureInfo.InvariantCulture, "{0:00}/{1}", k_entry.Antet.Luna, k_entry.Antet.An))
            Dim k_question As String = $"Dorești ștergerea documentului contabil: {k_document.Numar} ștatul {k_month}?" & vbCrLf & vbCrLf &
                "!!!ATENȚIE!!! Ștergerea documentului selectat presupune și ștergerea operațiilor contabile asociate acestuia!"
            If KBotMessage.Show(Me, k_question, "CONFIRMARE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Dim k_id As Integer = k_document.IdDocument
            If Not Await ChangeSavedAsync(Async Function() As Task(Of Boolean)
                                              Await _api.StergeDocumentSalariiAsync(k_id, CancellationToken.None).ConfigureAwait(True)
                                              Return True
                                          End Function).ConfigureAwait(True) Then Return
            Await ReloadOperationsAsync(k_kind, 0).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.DeleteDocumentFromRibbon", ex)
        End Try
    End Sub

End Class
