Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Threading
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV20-08: the import window of the scholarships (plan <c>PLAN_AV_BURSE.md</c> §1.1, §5.4 and the decision of 02.12.2026). The operator gives the month, picks the
''' .xlsx file and ticks the sheets to take (one sheet = one bank, with its «Conventie» flag). The import is ALL OR NOTHING: when the server finds one wrong row (CNP, IBAN or
''' amount) nothing is written and a message through the system of messages says so, listing every wrong row; the operator corrects the file and imports it again.
''' </summary>
Public Class BurseImportForm

    Private Const Titlu As String = "Burse"
    ' The message lists at most this many wrong rows; the rest are counted.
    Private Const MaxErori As Integer = 25

    Private _api As IBurseApi
    Private _gate As ReauthGate
    Private _session As SessionContext
    Private _idSubunitate As Integer
    Private _sheets As New List(Of BurseExcelFoaie)()
    Private _busy As Boolean
    Private _filling As Boolean

    ''' <summary>What the server wrote (set when the window closes with OK).</summary>
    Public Property Rezultat As BurseImportRezultat

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>Hands the window what it needs and starts it on the current month of the work year.</summary>
    Public Sub Prepare(k_api As IBurseApi, k_gate As ReauthGate, k_session As SessionContext, k_idSubunitate As Integer)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_session)
        _api = k_api
        _gate = k_gate
        _session = k_session
        _idSubunitate = k_idSubunitate
        txtLuna.Text = Date.Today.Month.ToString("00", CultureInfo.InvariantCulture)
        txtAn.Text = k_session.An.ToString(CultureInfo.InvariantCulture)
        SetStatus("Alegeți fișierul Excel cu burse: câte o foaie pe bancă, cu coloanele din fișierul model.")
    End Sub

    ' ── The file ────────────────────────────────────────────────────────────────

    ' UI boundary (event handler): a file that cannot be read is told, the window stays.
    Private Sub BtnAlege_Click(sender As Object, e As EventArgs) Handles btnAlege.Click
        Try
            If _busy OrElse dlgFisier.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim k_sheets As List(Of BurseExcelFoaie)
            Try
                k_sheets = BurseExcel.Read(dlgFisier.FileName)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is InvalidDataException OrElse TypeOf ex Is UnauthorizedAccessException
                lblNumeFisier.Text = String.Empty
                _sheets = New List(Of BurseExcelFoaie)()
                FillSheets()
                KBotMessage.Show(Me, "Fișierul nu a putut fi citit: " & ex.Message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try
            _sheets = k_sheets.Where(Function(k_s) Not k_s.Ascunsa).ToList()
            lblNumeFisier.Text = dlgFisier.FileName
            FillSheets()
            SetStatus(If(_sheets.Count = 0, "Fișierul nu are nicio foaie vizibilă.",
                         "Bifați foile de importat. O foaie fără antetul din fișierul model nu se poate importa."))
        Catch ex As Exception
            GlobalErrorLog.Write("BurseImportForm.BtnAlege_Click", ex)
        End Try
    End Sub

    Private Sub FillSheets()
        _filling = True
        Try
            gridFoi.ClearRows()
            For Each k_s As BurseExcelFoaie In _sheets
                Dim k_row As KBotDataRow = gridFoi.AddRow()
                Dim k_ok As Boolean = k_s.Valida AndAlso k_s.Randuri.Count > 0
                k_row("preia") = k_ok
                k_row("foaie") = k_s.Nume
                k_row("randuri") = CDec(k_s.Randuri.Count)
                k_row("total") = k_s.Total
                k_row("conventie") = False
                k_row("probleme") = If(k_s.LipsaAntet.Count > 0, "Lipsesc coloanele: " & String.Join(", ", k_s.LipsaAntet) & ".",
                                       If(k_s.Randuri.Count = 0, "Foaia nu are rânduri de importat.", String.Empty))
                k_row.Tag = k_s
                k_row.Enabled = k_ok
            Next
        Finally
            _filling = False
        End Try
        gridFoi.Invalidate()
        RefreshState()
    End Sub

    ' The sheets ticked in the grid.
    Private Function Chosen() As List(Of BurseExcelFoaie)
        Dim k_result As New List(Of BurseExcelFoaie)()
        For Each k_row As KBotDataRow In gridFoi.Rows
            Dim k_s As BurseExcelFoaie = TryCast(k_row.Tag, BurseExcelFoaie)
            If k_s IsNot Nothing AndAlso k_row.Enabled AndAlso IsTicked(k_row("preia")) Then k_result.Add(k_s)
        Next
        Return k_result
    End Function

    Private Shared Function IsTicked(k_value As Object) As Boolean
        Return TypeOf k_value Is Boolean AndAlso CBool(k_value)
    End Function

    Private Sub GridFoi_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridFoi.CellValueChanged
        Try
            If Not _filling Then RefreshState()
        Catch ex As Exception
            GlobalErrorLog.Write("BurseImportForm.GridFoi_CellValueChanged", ex)
        End Try
    End Sub

    Private Sub RefreshState()
        btnImporta.Enabled = Not _busy AndAlso Chosen().Count > 0
        btnAlege.Enabled = Not _busy
        txtLuna.Enabled = Not _busy
        txtAn.Enabled = Not _busy
    End Sub

    Private Sub SetStatus(k_text As String)
        lblStare.Text = If(k_text, String.Empty)
    End Sub

    ' ── The import ──────────────────────────────────────────────────────────────

    ' UI boundary (event handler): the server checks every row; one wrong row refuses it all.
    Private Async Sub BtnImporta_Click(sender As Object, e As EventArgs) Handles btnImporta.Click
        Try
            If _busy OrElse _api Is Nothing Then Return
            Dim k_luna As Integer
            Dim k_an As Integer
            If txtLuna.Text.Trim().Length <> 2 OrElse Not Integer.TryParse(txtLuna.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, k_luna) OrElse k_luna < 1 OrElse k_luna > 12 Then
                KBotMessage.Show(Me, "Luna nu a fost introdusă corect!" & vbCrLf & "FORMATUL CORECT: 01; 02; 03; etc.", Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtLuna.Focus()
                Return
            End If
            If txtAn.Text.Trim().Length <> 4 OrElse Not Integer.TryParse(txtAn.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, k_an) OrElse k_an < 1000 Then
                KBotMessage.Show(Me, "Anul nu a fost introdus corect!" & vbCrLf & "FORMATUL CORECT: 2025; 2026; etc.", Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtAn.Focus()
                Return
            End If
            Dim k_request As New BurseImportCerere() With {.IdSubunitate = _idSubunitate, .An = k_an, .Luna = k_luna, .Foi = BuildSheets()}
            _busy = True
            RefreshState()
            SetStatus("Se importă…")
            Try
                Dim k_result As BurseImportRezultat = Await _gate.RunAsync(
                    Function() _api.ImportaBurseAsync(k_request, CancellationToken.None)).ConfigureAwait(True)
                If IsDisposed Then Return
                Rezultat = k_result
                OperatorLog.Write("BurseImportForm", Titlu, Summary(k_result))   ' informative: goes to the log, not to the operator
                DialogResult = DialogResult.OK
                Close()
            Catch ex As BurseImportRefuzatException
                GlobalErrorLog.Write("BurseImportForm.BtnImporta_Click", ex)
                If Not IsDisposed Then KBotMessage.Show(Me, Refusal(ex), Titlu, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As ApiException
                GlobalErrorLog.Write("BurseImportForm.BtnImporta_Click", ex)
                If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If Not IsDisposed Then
                    _busy = False
                    RefreshState()
                    SetStatus(String.Empty)
                End If
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("BurseImportForm.BtnImporta_Click", ex)
        End Try
    End Sub

    Private Function BuildSheets() As List(Of BurseImportFoaie)
        Dim k_result As New List(Of BurseImportFoaie)()
        For Each k_row As KBotDataRow In gridFoi.Rows
            Dim k_s As BurseExcelFoaie = TryCast(k_row.Tag, BurseExcelFoaie)
            If k_s Is Nothing OrElse Not k_row.Enabled OrElse Not IsTicked(k_row("preia")) Then Continue For
            k_result.Add(New BurseImportFoaie() With {
                .Foaie = k_s.Nume, .Banca = k_s.Nume, .Conventie = IsTicked(k_row("conventie")), .Randuri = k_s.Randuri})
        Next
        Return k_result
    End Function

    ' The message of a refused import: it says first, plainly, that NOTHING was imported, then names the wrong rows.
    Private Shared Function Refusal(k_ex As BurseImportRefuzatException) As String
        Dim k_text As New StringBuilder()
        k_text.AppendLine("IMPORTUL NU S-A FĂCUT.")
        k_text.AppendLine($"{k_ex.Erori.Count.ToString(CultureInfo.InvariantCulture)} rânduri ale fișierului sunt greșite și nu s-a scris nimic.")
        k_text.AppendLine("Corectați fișierul și importați-l din nou.")
        k_text.AppendLine()
        For Each k_e As BurseImportEroareRand In k_ex.Erori.Take(MaxErori)
            Dim k_where As String = $"Foaia «{k_e.Foaie}»" & If(k_e.Rand.HasValue, $", rândul {k_e.Rand.Value.ToString(CultureInfo.InvariantCulture)}", String.Empty)
            Dim k_value As String = If(String.IsNullOrEmpty(k_e.Valoare), String.Empty, $" «{k_e.Valoare}»")
            k_text.AppendLine($"{k_where}, {k_e.Camp}{k_value}: {k_e.Motiv}")
        Next
        If k_ex.Erori.Count > MaxErori Then k_text.AppendLine($"… și încă {(k_ex.Erori.Count - MaxErori).ToString(CultureInfo.InvariantCulture)} rânduri.")
        Return k_text.ToString().TrimEnd()
    End Function

    Private Shared Function Summary(k_result As BurseImportRezultat) As String
        Dim k_text As New StringBuilder()
        k_text.AppendLine("Importul s-a încheiat.")
        k_text.AppendLine($"Burse noi: {k_result.Noi.ToString(CultureInfo.InvariantCulture)}.")
        If k_result.Deja > 0 Then k_text.AppendLine($"Erau deja în lună (neimportate din nou): {k_result.Deja.ToString(CultureInfo.InvariantCulture)}.")
        If k_result.Zero > 0 Then k_text.AppendLine($"Rânduri cu suma zero, lăsate deoparte: {k_result.Zero.ToString(CultureInfo.InvariantCulture)}.")
        Return k_text.ToString().TrimEnd()
    End Function

End Class
