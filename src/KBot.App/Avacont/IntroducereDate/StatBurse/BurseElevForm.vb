Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' The fiche of a pupil (slice BRS0-02): the data, the class of the school year, who is paid and the approved scholarships.
''' A scholarship is never removed: it is ended with «Pana la» and a reason.
''' </summary>
Friend Class BurseElevForm

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _year As Integer
    Private ReadOnly _existing As StatBurseElev
    Private _busy As Boolean

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_year As Integer, k_context As StatBurseContext, k_pupil As StatBurseElev)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _year = k_year
        _existing = k_pupil

        BurseAlegere.Fill(cmbClasa, k_context.Clase.Select(Function(k_c) New BurseAlegere(k_c.IdClasa.GetValueOrDefault().ToString(RoBurse), ClasaEticheta(k_c))))
        BurseAlegere.Fill(cmbPlata, {New BurseAlegere("", "Nestabilit"), New BurseAlegere("V", "Virament"), New BurseAlegere("N", "Numerar")}, "")
        BurseAlegere.Fill(cmbBanca, {New BurseAlegere("", "(fără)")}.Concat(
            k_context.Banci.Select(Function(k_b) New BurseAlegere(k_b.IdBanca.ToString(RoBurse), k_b.Banca))), "")

        If k_pupil IsNot Nothing Then
            txtNume.Text = k_pupil.Nume
            txtCnpElev.Text = k_pupil.CnpElev
            txtCnpTitular.Text = k_pupil.CnpTitular
            txtNumeTitular.Text = k_pupil.NumeTitular
            txtIban.Text = k_pupil.Iban
            BurseAlegere.Select(cmbPlata, k_pupil.Plata)
            If k_pupil.IdBanca.HasValue Then BurseAlegere.Select(cmbBanca, k_pupil.IdBanca.Value.ToString(RoBurse))
            If k_pupil.IdClasa.HasValue Then BurseAlegere.Select(cmbClasa, k_pupil.IdClasa.Value.ToString(RoBurse))
        End If
        FillRights()
        AcceptButton = Nothing
        CancelButton = btnRenunta
    End Sub

    Private Sub FillRights()
        gridDrepturi.BeginUpdate()
        Try
            gridDrepturi.ClearRows()
            If _existing IsNot Nothing Then
                For Each k_right In _existing.Drepturi
                    Dim k_row = gridDrepturi.AddRow()
                    k_row.Tag = k_right.IdDrept
                    k_row("tip") = TipEticheta(k_right.Tip)
                    k_row("criteriu") = k_right.Criteriu
                    k_row("dela") = DataText(k_right.Dela)
                    k_row("panala") = DataText(k_right.Panala)
                    k_row("suma") = If(k_right.Suma.HasValue, k_right.Suma.Value.ToString("0.00", RoBurse), "")
                    k_row("sursa") = k_right.Sursa
                    k_row("actnumar") = k_right.ActNumar
                    k_row("actdata") = DataText(k_right.ActData)
                    k_row("motiv") = k_right.Motiv
                Next
            End If
            AddDraft()
        Finally
            gridDrepturi.EndUpdate()
        End Try
    End Sub

    Private Sub AddDraft()
        Dim k_row = gridDrepturi.AddRow()
        k_row.IsDraft = True
        For Each k_key In {"tip", "criteriu", "dela", "panala", "suma", "sursa", "actnumar", "actdata", "motiv"}
            k_row(k_key) = ""
        Next
    End Sub

    ' UI boundary.
    Private Sub GridDrepturi_ComboItemsRequested(sender As Object, e As KBotComboItemsEventArgs) Handles gridDrepturi.ComboItemsRequested
        Try
            If e.ColumnKey = "tip" Then e.Items = TipAlegeri().Select(Function(k_c) CObj(k_c.Caption)).ToList()
        Catch ex As Exception
            GlobalErrorLog.Write("BurseElevForm.GridDrepturi_ComboItemsRequested", ex)
        End Try
    End Sub

    ' UI boundary. The spare row becomes a real one once a kind is chosen, and a new spare row follows it.
    Private Sub GridDrepturi_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridDrepturi.CellValueChanged
        Try
            Dim k_row = gridDrepturi.Rows(e.RowIndex)
            If Not k_row.IsDraft OrElse TextCelula(k_row("tip")) = "" Then Return
            k_row.IsDraft = False
            BeginInvoke(New Action(AddressOf AddDraft))
        Catch ex As Exception
            GlobalErrorLog.Write("BurseElevForm.GridDrepturi_CellValueChanged", ex)
        End Try
    End Sub

    Private Function ReadRights() As List(Of StatBurseDrept)
        Dim k_result As New List(Of StatBurseDrept)()
        For Each k_row In gridDrepturi.Rows
            If k_row.IsDraft Then Continue For
            Dim k_text = TextCelula(k_row("tip"))
            Dim k_kind = TipAlegeri().FirstOrDefault(Function(k_c) k_c.Caption = k_text)
            If k_kind Is Nothing Then Throw New ArgumentException("Alegeți tipul bursei pe fiecare rând.")
            k_result.Add(New StatBurseDrept With {
                .IdDrept = If(k_row.Tag Is Nothing, New Integer?(), CInt(k_row.Tag)), .Tip = k_kind.Key,
                .Criteriu = TextCelula(k_row("criteriu")),
                .Dela = CitesteData(k_row("dela"), "De la"), .Panala = CitesteData(k_row("panala"), "Până la"),
                .Suma = CitesteSuma(k_row("suma"), "Supliment"), .Sursa = TextCelula(k_row("sursa")),
                .ActNumar = TextCelula(k_row("actnumar")), .ActData = CitesteData(k_row("actdata"), "Data actului"),
                .Motiv = TextCelula(k_row("motiv"))})
        Next
        Return k_result
    End Function

    Private Shared Function Number(k_key As String) As Integer?
        Return If(k_key = "", New Integer?(), Integer.Parse(k_key, RoBurse))
    End Function

    ' UI boundary.
    Private Async Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            If _busy OrElse Not gridDrepturi.CommitPendingEdit() Then Return
            Dim k_pupil As New StatBurseElev With {
                .IdElev = _existing?.IdElev, .Nume = txtNume.Text.Trim(), .CnpElev = txtCnpElev.Text.Trim(),
                .CnpTitular = txtCnpTitular.Text.Trim(), .NumeTitular = txtNumeTitular.Text.Trim(), .Iban = txtIban.Text.Trim(),
                .Plata = BurseAlegere.Selected(cmbPlata), .IdBanca = Number(BurseAlegere.Selected(cmbBanca)),
                .BancaNoua = txtBancaNoua.Text.Trim(), .IdClasa = Number(BurseAlegere.Selected(cmbClasa)),
                .ClaseDeLa = CitesteData(txtClasaDeLa.Text, "În clasa nouă din"), .Drepturi = ReadRights()}
            If k_pupil.Nume = "" Then Throw New ArgumentException("Completați numele elevului.")
            _busy = True
            UseWaitCursor = True
            btnSalveaza.Enabled = False
            Try
                Await _gate.RunAsync(Function() _api.SaveStatBurseElevAsync(_sid, _year, k_pupil, CancellationToken.None))
                If IsDisposed Then Return
                DialogResult = DialogResult.OK
            Finally
                If Not IsDisposed Then
                    _busy = False
                    UseWaitCursor = False
                    btnSalveaza.Enabled = True
                End If
            End Try
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseElevForm.BtnSalveaza_Click")
        End Try
    End Sub
End Class
