Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' Takes validated statements into «Burse» (slice BRS0-02): the operator ticks the months of right, gives the accounting month,
''' looks at what would happen to every position and confirms. The posting is made afterwards on the «Burse» page.
''' </summary>
Friend Class BursePreluareForm

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private _preview As StatBursePreluare
    Private _ids As List(Of Integer)
    Private _an As Integer
    Private _luna As Integer
    Private _busy As Boolean

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_months As List(Of StatBurseLuna))
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        txtLuna.Text = Date.Today.Month.ToString("00", CultureInfo.InvariantCulture)
        txtAn.Text = Date.Today.Year.ToString(CultureInfo.InvariantCulture)
        For Each k_month In k_months
            Dim k_row = gridLuni.AddRow()
            k_row.Tag = k_month.IdStat
            k_row("preia") = k_month.Preluate = 0
            k_row("luna") = LunaEticheta(k_month.An, k_month.Luna)
            k_row("total") = k_month.Total
            k_row("preluate") = $"{k_month.Preluate} din {k_month.Randuri}"
        Next
        AddHandler txtLuna.TextChanged, AddressOf Choice_Changed
        AddHandler txtAn.TextChanged, AddressOf Choice_Changed
        CancelButton = btnRenunta
        RefreshState()
    End Sub

    ' UI boundary. A preview is good only for the choice it was made with.
    Private Sub Choice_Changed(sender As Object, e As EventArgs)
        Try
            ClearPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePreluareForm.Choice_Changed", ex)
        End Try
    End Sub

    ' UI boundary.
    Private Sub GridLuni_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridLuni.CellValueChanged
        Try
            ClearPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePreluareForm.GridLuni_CellValueChanged", ex)
        End Try
    End Sub

    Private Sub ClearPreview()
        _preview = Nothing
        gridPrevizualizare.ClearRows()
        RefreshState()
    End Sub

    Private Sub RefreshState()
        btnPrevizualizare.Enabled = Not _busy
        btnPreia.Enabled = Not _busy AndAlso _preview IsNot Nothing AndAlso _preview.Randuri.Any(Function(k_r) k_r.Actiune = "nou" OrElse k_r.Actiune = "legat")
        gridLuni.Enabled = Not _busy
    End Sub

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        UseWaitCursor = k_busy
        RefreshState()
    End Sub

    Private Shared Function ActionText(k_action As String) As String
        Select Case k_action
            Case "nou" : Return "Se adaugă"
            Case "legat" : Return "Se leagă"
            Case "conflict" : Return "Nepreluat: conflict"
            Case "problema" : Return "Nepreluat: date lipsă"
            Case "numerar" : Return "Numerar"
            Case Else : Return k_action
        End Select
    End Function

    ' UI boundary.
    Private Async Sub BtnPrevizualizare_Click(sender As Object, e As EventArgs) Handles btnPrevizualizare.Click
        Try
            If _busy OrElse Not gridLuni.CommitPendingEdit() Then Return
            Dim k_ids = gridLuni.Rows.Where(Function(k_r) TypeOf k_r("preia") Is Boolean AndAlso CBool(k_r("preia"))).Select(Function(k_r) CInt(k_r.Tag)).ToList()
            If k_ids.Count = 0 Then Throw New ArgumentException("Bifați cel puțin o lună de preluat.")
            Dim k_luna As Integer
            Dim k_an As Integer
            If Not Integer.TryParse(txtLuna.Text.Trim(), k_luna) OrElse k_luna < 1 OrElse k_luna > 12 Then Throw New ArgumentException("Luna contabilă este de la 01 la 12.")
            If Not Integer.TryParse(txtAn.Text.Trim(), k_an) OrElse k_an < 2000 OrElse k_an > 9998 Then Throw New ArgumentException("Scrieți anul cu patru cifre.")
            SetBusy(True)
            Try
                Dim k_preview = Await _gate.RunAsync(Function() _api.PrevizualizeazaStatBursePreluareAsync(_sid, k_ids, k_an, k_luna, CancellationToken.None))
                If IsDisposed Then Return
                _preview = k_preview
                _ids = k_ids
                _an = k_an
                _luna = k_luna
                FillPreview()
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BursePreluareForm.BtnPrevizualizare_Click")
        End Try
    End Sub

    Private Sub FillPreview()
        gridPrevizualizare.BeginUpdate()
        Try
            gridPrevizualizare.ClearRows()
            For Each k_line In _preview.Randuri
                Dim k_row = gridPrevizualizare.AddRow()
                k_row("luna") = LunaEticheta(k_line.An, k_line.Luna)
                k_row("elev") = k_line.Elev
                k_row("titular") = k_line.Titular
                k_row("banca") = k_line.Banca
                k_row("suma") = k_line.Suma
                k_row("explicatie") = k_line.Explicatie
                k_row("actiune") = ActionText(k_line.Actiune)
                k_row("motiv") = k_line.Motiv
            Next
        Finally
            gridPrevizualizare.EndUpdate()
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub BtnPreia_Click(sender As Object, e As EventArgs) Handles btnPreia.Click
        Try
            If _busy OrElse _preview Is Nothing Then Return
            Dim k_left = _preview.Randuri.Where(Function(k_r) k_r.Actiune = "conflict" OrElse k_r.Actiune = "problema").Count()
            Dim k_question = $"Preluați în luna {_luna:00}.{_an}?{vbLf}{vbLf}De virat: {_preview.TotalVirament.ToString("N2", RoBurse)} lei." &
                If(_preview.TotalNumerar > 0D, $"{vbLf}Numerar (nu se preia): {_preview.TotalNumerar.ToString("N2", RoBurse)} lei.", "") &
                If(k_left > 0, $"{vbLf}Poziții care rămân nepreluate: {k_left}.", "")
            If Not Intreaba(Me, k_question) Then Return
            SetBusy(True)
            Try
                Await _gate.RunAsync(Function() _api.ConfirmaStatBursePreluareAsync(_sid, _ids, _an, _luna, _preview.TotalVirament, CancellationToken.None))
                If IsDisposed Then Return
                _busy = False
                DialogResult = DialogResult.OK
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BursePreluareForm.BtnPreia_Click")
        End Try
    End Sub
End Class
