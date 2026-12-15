Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' The first list of pupils (slice BRS0-02), from the scholarship Excel file or from the rows already in «Burse». The operator ties
''' every text of «Tip bursa» to a kind and, for a new name under a known holder, says whether it is one of the holder's pupils.
''' </summary>
Friend Class BurseListaImportForm

    Private Const CopilNou As String = "Copil nou"

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _year As Integer
    Private _rows As New List(Of StatBurseRandImport)()
    Private _analysis As StatBurseAnaliza
    Private _fromAccounting As Boolean
    Private _busy As Boolean

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_year As Integer)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _year = k_year
        CancelButton = btnRenunta
        RefreshState()
    End Sub

    ' UI boundary.
    Private Async Sub BtnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        Try
            If _busy Then Return
            Using k_dialog As New OpenFileDialog With {.Filter = "Excel (*.xlsx)|*.xlsx"}
                If k_dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                Dim k_sheets = BurseExcel.Read(k_dialog.FileName).Where(Function(k_s) Not k_s.Ascunsa).ToList()
                Dim k_bad = k_sheets.Where(Function(k_s) k_s.LipsaAntet.Count > 0).ToList()
                If k_bad.Count > 0 Then
                    AvertizeazaBurse(Me, "Aceste foi nu au coloanele din fișierul model și nu se citesc: " & String.Join(", ", k_bad.Select(Function(k_s) k_s.Nume)) & ".")
                End If
                Dim k_rows As New List(Of StatBurseRandImport)()
                For Each k_sheet In k_sheets.Where(Function(k_s) k_s.LipsaAntet.Count = 0)
                    For Each k_line In k_sheet.Randuri
                        k_rows.Add(New StatBurseRandImport With {
                            .Rand = k_line.Rand, .Foaie = k_sheet.Nume, .Copil = k_line.Copil, .Clasa = k_line.Clasa, .Titular = k_line.Titular,
                            .Cnp = k_line.Cnp, .Iban = k_line.Iban, .Tip = k_line.Explicatie})
                    Next
                Next
                _fromAccounting = False
                Await AnalyseAsync(k_rows)
            End Using
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is InvalidDataException OrElse TypeOf ex Is UnauthorizedAccessException
            GlobalErrorLog.Write("BurseListaImportForm.BtnExcel_Click", ex)
            AvertizeazaBurse(Me, "Fișierul nu a putut fi citit: " & ex.Message)
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseListaImportForm.BtnExcel_Click")
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub BtnDinBurse_Click(sender As Object, e As EventArgs) Handles btnDinBurse.Click
        Try
            If _busy Then Return
            Dim k_rows As List(Of StatBurseRandImport)
            SetBusy(True)
            Try
                k_rows = Await _gate.RunAsync(Function() _api.GetStatBurseDinBurseAsync(_sid, _year, CancellationToken.None))
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
            If IsDisposed Then Return
            _fromAccounting = True
            Await AnalyseAsync(k_rows)
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseListaImportForm.BtnDinBurse_Click")
        End Try
    End Sub

    Private Async Function AnalyseAsync(k_rows As List(Of StatBurseRandImport)) As Task
        If k_rows.Count = 0 Then
            AvertizeazaBurse(Me, "Nu există niciun rând de citit.")
            Return
        End If
        SetBusy(True)
        Try
            Dim k_analysis = Await _gate.RunAsync(Function() _api.AnalizeazaStatBurseListaAsync(_sid, _year, k_rows, CancellationToken.None))
            If IsDisposed Then Return
            _rows = k_rows
            _analysis = k_analysis
            FillGrids()
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    Private Sub FillGrids()
        gridTipuri.BeginUpdate()
        Try
            gridTipuri.ClearRows()
            For Each k_kind In _analysis.Tipuri
                Dim k_row = gridTipuri.AddRow()
                k_row("text") = k_kind.Text
                k_row("tip") = TipEticheta(k_kind.Tip)
                k_row("criteriu") = k_kind.Criteriu
            Next
        Finally
            gridTipuri.EndUpdate()
        End Try
        gridRanduri.BeginUpdate()
        Try
            gridRanduri.ClearRows()
            For Each k_checked In _analysis.Randuri
                Dim k_source = _rows(k_checked.Index)
                Dim k_row = gridRanduri.AddRow()
                k_row.Tag = k_checked
                k_row("foaie") = k_source.Foaie
                k_row("rand") = k_source.Rand.ToString(RoBurse)
                k_row("copil") = k_source.Copil
                k_row("clasa") = k_source.Clasa
                k_row("titular") = k_source.Titular
                k_row("tip") = k_source.Tip
                k_row("stare") = If(k_checked.Stare = "existent", "Există", If(k_checked.Stare = "nou", "Nou", "Greșit"))
                k_row("elev") = If(k_checked.Stare = "nou", CopilNou, "")
                k_row("motiv") = If(k_checked.ClasaNecunoscuta, "Clasa nu este înțeleasă: elevul intră fără clasă. ", "") & k_checked.Motiv
            Next
        Finally
            gridRanduri.EndUpdate()
        End Try
    End Sub

    ' UI boundary. «Copil nou», or one of the holder's pupils.
    Private Sub GridRanduri_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles gridRanduri.CellFormatting
        Try
            If e.ColumnKey <> "elev" Then Return
            Dim k_checked = TryCast(e.Row.Tag, StatBurseRandAnalizat)
            If k_checked Is Nothing OrElse k_checked.Candidati.Count = 0 Then e.ReadOnlyCell = True
        Catch ex As Exception
            GlobalErrorLog.Write("BurseListaImportForm.GridRanduri_CellFormatting", ex)
        End Try
    End Sub

    ' UI boundary.
    Private Sub Grid_ComboItemsRequested(sender As Object, e As KBotComboItemsEventArgs) _
        Handles gridTipuri.ComboItemsRequested, gridRanduri.ComboItemsRequested
        Try
            If e.ColumnKey = "tip" Then
                e.Items = TipAlegeri().Select(Function(k_c) CObj(k_c.Caption)).ToList()
            ElseIf e.ColumnKey = "elev" Then
                Dim k_checked = DirectCast(gridRanduri.Rows(e.RowIndex).Tag, StatBurseRandAnalizat)
                e.Items = New String() {CopilNou}.Concat(k_checked.Candidati.Select(Function(k_c) k_c.Nume)).Select(Function(k_n) CObj(k_n)).ToList()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("BurseListaImportForm.Grid_ComboItemsRequested", ex)
        End Try
    End Sub

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        UseWaitCursor = k_busy
        RefreshState()
    End Sub

    Private Sub RefreshState()
        btnExcel.Enabled = Not _busy
        btnDinBurse.Enabled = Not _busy
        btnImporta.Enabled = Not _busy AndAlso _analysis IsNot Nothing
    End Sub

    ' UI boundary.
    Private Async Sub BtnImporta_Click(sender As Object, e As EventArgs) Handles btnImporta.Click
        Try
            If _busy OrElse _analysis Is Nothing OrElse Not gridTipuri.CommitPendingEdit() OrElse Not gridRanduri.CommitPendingEdit() Then Return
            Dim k_kinds As New List(Of StatBurseTipText)()
            For Each k_row In gridTipuri.Rows
                Dim k_text = TextCelula(k_row("tip"))
                Dim k_kind = TipAlegeri().FirstOrDefault(Function(k_c) k_c.Caption = k_text)
                If k_kind Is Nothing Then Throw New ArgumentException($"Alegeți ce fel de bursă este «{TextCelula(k_row("text"))}».")
                k_kinds.Add(New StatBurseTipText With {.Text = TextCelula(k_row("text")), .Tip = k_kind.Key, .Criteriu = TextCelula(k_row("criteriu"))})
            Next
            For Each k_row In gridRanduri.Rows
                Dim k_checked = DirectCast(k_row.Tag, StatBurseRandAnalizat)
                Dim k_chosen = TextCelula(k_row("elev"))
                _rows(k_checked.Index).IdElev = k_checked.Candidati.FirstOrDefault(Function(k_c) k_c.Nume = k_chosen)?.IdElev
            Next
            Dim k_new = _analysis.Randuri.Where(Function(k_r) k_r.Stare = "nou").Count()
            Dim k_wrong = New HashSet(Of Integer)(_analysis.Randuri.Where(Function(k_r) k_r.Stare = "eroare").Select(Function(k_r) k_r.Index))
            Dim k_send = _rows
            Dim k_question = $"Importați {_rows.Count} rânduri ({k_new} cu elevi care nu sunt încă în listă)?"
            ' A wrong row of the Excel file is corrected in the file (the server refuses it all); a wrong row already in «Burse» cannot be.
            If _fromAccounting AndAlso k_wrong.Count > 0 Then
                k_send = _rows.Where(Function(k_r, k_index) Not k_wrong.Contains(k_index)).ToList()
                If k_send.Count = 0 Then Throw New ArgumentException("Toate rândurile au probleme; nu e nimic de importat.")
                k_question = $"{k_wrong.Count} rânduri au probleme și NU se importă (sunt în tabel, cu motivul)." & vbLf &
                             $"Importați celelalte {k_send.Count} rânduri?"
            End If
            If Not Intreaba(Me, k_question) Then Return
            SetBusy(True)
            Try
                Await _gate.RunAsync(Function() _api.ImportaStatBurseListaAsync(_sid, _year, k_send, k_kinds, CancellationToken.None))
                If IsDisposed Then Return
                _busy = False
                DialogResult = DialogResult.OK
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseListaImportForm.BtnImporta_Click")
        End Try
    End Sub
End Class
