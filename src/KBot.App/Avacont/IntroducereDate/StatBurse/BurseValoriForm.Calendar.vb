Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' Slice BRS0-05 (the window of BRS0-02 moved here): the pages «Vacante» and «Clase» of the nomenclatures of «Stat burse» -- the vacations of
' the school year and the classes of the subunit.
Partial Friend Class BurseValoriForm

    Private Const ValoriKey As String = "valori"
    Private Const VacanteKey As String = "vacante"

    Private _vacations As List(Of StatBurseVacanta)
    Private _classes As List(Of StatBurseClasa)
    Private _dirtyVacations As Boolean
    Private ReadOnly _dirtyClasses As New HashSet(Of KBotDataRow)()
    Private _busy As Boolean

    ''' <summary>True when something was saved: the statement behind reads it again.</summary>
    Public Property Changed As Boolean

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If e.CloseReason = CloseReason.UserClosing OrElse e.CloseReason = CloseReason.None Then
            If _busy OrElse ((_dirtyVacations OrElse _dirtyClasses.Count > 0) AndAlso Not Intreaba(Me, "Renunțați la modificările nesalvate?")) Then e.Cancel = True
        End If
        MyBase.OnFormClosing(e)
    End Sub

    Private Sub FillVacations()
        _filling = True
        gridVacante.BeginUpdate()
        Try
            gridVacante.ClearRows()
            For Each k_item In _vacations
                Dim k_row = gridVacante.AddRow()
                k_row.Tag = k_item.IdVacanta
                k_row("denumire") = k_item.Denumire
                k_row("dela") = DataText(k_item.Dela)
                k_row("panala") = DataText(k_item.Panala)
            Next
            AddVacationDraft()
        Finally
            gridVacante.EndUpdate()
            _filling = False
        End Try
    End Sub

    Private Sub AddVacationDraft()
        Dim k_row = gridVacante.AddRow()
        k_row.IsDraft = True
        k_row("denumire") = ""
        k_row("dela") = ""
        k_row("panala") = ""
    End Sub

    Private Sub FillClasses()
        _filling = True
        gridClase.BeginUpdate()
        Try
            gridClase.ClearRows()
            For Each k_item In _classes
                Dim k_row = gridClase.AddRow()
                k_row.Tag = k_item.IdClasa
                k_row("nivel") = k_item.Nivel.ToString(RoBurse)
                k_row("litera") = k_item.Litera
                k_row("sfarsit") = DataText(k_item.Sfarsit)
                k_row("rezultate") = DataText(k_item.Rezultate)
            Next
            AddClassDraft()
        Finally
            gridClase.EndUpdate()
            _filling = False
        End Try
    End Sub

    Private Sub AddClassDraft()
        Dim k_row = gridClase.AddRow()
        k_row.IsDraft = True
        k_row("nivel") = ""
        k_row("litera") = ""
        k_row("sfarsit") = ""
        k_row("rezultate") = ""
    End Sub

    ' UI boundary.
    Private Sub Grid_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridVacante.CellValueChanged, gridClase.CellValueChanged
        Try
            If _filling Then Return
            Dim k_grid = DirectCast(sender, KBotDataView)
            Dim k_row = k_grid.Rows(e.RowIndex)
            If k_row.IsDraft Then
                k_row.IsDraft = False
                BeginInvoke(New Action(Sub()
                                           If k_grid Is gridVacante Then AddVacationDraft() Else AddClassDraft()
                                       End Sub))
            End If
            If k_grid Is gridVacante Then _dirtyVacations = True Else _dirtyClasses.Add(k_row)
        Catch ex As Exception
            GlobalErrorLog.Write("BurseValoriForm.Grid_CellValueChanged", ex)
        End Try
    End Sub

    ' UI boundary. The delete column of the vacations; a class is never deleted here.
    Private Sub GridVacante_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles gridVacante.ButtonClick
        Try
            Dim k_row = gridVacante.Rows(e.RowIndex)
            If _busy OrElse k_row.IsDraft OrElse Not gridVacante.CommitPendingEdit() Then Return
            If Not Intreaba(Me, $"Ștergeți vacanța «{TextCelula(k_row("denumire"))}»?") Then Return
            _vacations = ReadVacations(e.RowIndex)
            _dirtyVacations = True
            BeginInvoke(New Action(AddressOf FillVacations))
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseValoriForm.GridVacante_ButtonClick")
        End Try
    End Sub

    Private Function ReadVacations(k_skip As Integer) As List(Of StatBurseVacanta)
        Dim k_result As New List(Of StatBurseVacanta)()
        For k_index As Integer = 0 To gridVacante.Rows.Count - 1
            Dim k_row = gridVacante.Rows(k_index)
            If k_row.IsDraft OrElse k_index = k_skip Then Continue For
            k_result.Add(New StatBurseVacanta With {
                .IdVacanta = If(k_row.Tag Is Nothing, New Integer?(), CInt(k_row.Tag)), .Denumire = TextCelula(k_row("denumire")),
                .Dela = CitesteData(k_row("dela"), "Prima zi"), .Panala = CitesteData(k_row("panala"), "Ultima zi")})
        Next
        Return k_result
    End Function

    ' UI boundary.
    Private Sub Nav_SelectionChanged(k_key As String)
        Try
            ShowPage()
        Catch ex As Exception
            GlobalErrorLog.Write("BurseValoriForm.Nav_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub ShowPage()
        Dim k_page = navPagini.SelectedKey
        pnlValori.Visible = k_page = ValoriKey
        gridVacante.Visible = k_page = VacanteKey
        gridClase.Visible = k_page <> ValoriKey AndAlso k_page <> VacanteKey
        btnZileLibere.Visible = k_page = VacanteKey
        btnSalveaza.Visible = k_page <> ValoriKey
    End Sub

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        UseWaitCursor = k_busy
        btnSalveaza.Enabled = Not k_busy
        btnZileLibere.Enabled = Not k_busy
        gridVacante.Enabled = Not k_busy
        gridClase.Enabled = Not k_busy
    End Sub

    ' UI boundary.
    Private Async Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            If _busy OrElse Not gridVacante.CommitPendingEdit() OrElse Not gridClase.CommitPendingEdit() Then Return
            SetBusy(True)
            Try
                If _dirtyVacations Then
                    Dim k_rows = ReadVacations(-1)
                    _vacations = Await _gate.RunAsync(Function() _api.SaveStatBurseVacanteAsync(_sid, _year, k_rows, CancellationToken.None))
                    If IsDisposed Then Return
                    _dirtyVacations = False
                    Changed = True
                    FillVacations()
                End If
                Await SaveClassesAsync()
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseValoriForm.BtnSalveaza_Click")
        End Try
    End Sub

    ' One call per changed class: a refused one stays marked, the ones before it are saved.
    Private Async Function SaveClassesAsync() As Task
        For Each k_row In _dirtyClasses.ToList()
            Dim k_level As Integer
            If Not Integer.TryParse(TextCelula(k_row("nivel")), k_level) Then Throw New ArgumentException("Nivelul clasei este un număr de la 0 la 13.")
            Dim k_class As New StatBurseClasa With {
                .IdClasa = If(k_row.Tag Is Nothing, New Integer?(), CInt(k_row.Tag)), .Nivel = k_level, .Litera = TextCelula(k_row("litera")),
                .Sfarsit = CitesteData(k_row("sfarsit"), "Sfârșit cursuri"), .Rezultate = CitesteData(k_row("rezultate"), "Rezultate examen")}
            Dim k_reply = Await _gate.RunAsync(Function() _api.SaveStatBurseClasaAsync(_sid, _year, k_class, CancellationToken.None))
            If IsDisposed Then Return
            k_row.Tag = k_reply.GetProperty("idClasa").GetInt32()
            _dirtyClasses.Remove(k_row)
            Changed = True
        Next
    End Function

    ' UI boundary. The legal holidays of the two calendar years of the school year.
    Private Async Sub BtnZileLibere_Click(sender As Object, e As EventArgs) Handles btnZileLibere.Click
        Try
            If _busy Then Return
            SetBusy(True)
            Try
                For Each k_year In {_year, _year + 1}
                    Dim k_an = k_year
                    Await _gate.RunAsync(Function() _api.DescarcaStatBurseZileLibereAsync(_sid, k_an, CancellationToken.None))
                    If IsDisposed Then Return
                    Changed = True
                Next
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseValoriForm.BtnZileLibere_Click")
        End Try
    End Sub
End Class
