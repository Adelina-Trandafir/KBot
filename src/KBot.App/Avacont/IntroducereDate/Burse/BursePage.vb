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
''' Slice AV20-08 -- the «Burse» page of «Operatii contabile» (plan <c>PLAN_AV_BURSE.md</c> §8; the Access form Burse): the months of the year and the banks of the
''' chosen month on the left, the beneficiaries of the chosen bank on the right. The page reads; «Importa Excel» of the ribbon opens the import window
''' (<see cref="BurseImportForm"/>). Saving the operations (evidence, payment, orders) comes with the next step of the plan.
''' </summary>
Public Class BursePage
    Implements IThemedControl, ISablonRibbonPage

    Private _api As IBurseApi
    Private _gate As ReauthGate
    Private _session As SessionContext
    Private _idSubunitate As Integer
    Private _bound As Boolean
    Private _loaded As Boolean
    Private _busy As Boolean
    Private _filling As Boolean
    Private _luni As New List(Of BurseLuna)()
    Private _banci As New List(Of BurseBanca)()
    Private _idLuna As Integer?
    Private _idBanca As Integer?
    ' Bumped by every read of a list: an answer that comes back after a newer click is dropped.
    Private _stamp As Integer

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>Hands the page what it needs and reads the months. UI boundary: a failure is shown in the status line.</summary>
    ''' <param name="k_idSubunitate">The subunit in force; Nothing = none (the page stays locked and says so).</param>
    Public Async Sub Bind(k_api As IBurseApi, k_gate As ReauthGate, k_session As SessionContext, k_idSubunitate As Integer?)
        Try
            ArgumentNullException.ThrowIfNull(k_api)
            ArgumentNullException.ThrowIfNull(k_gate)
            ArgumentNullException.ThrowIfNull(k_session)
            _api = k_api
            _gate = k_gate
            _session = k_session
            ResetAll()
            If Not k_idSubunitate.HasValue Then
                SetStatus("Sursa/Sectorul ales nu are nicio subunitate: bursele aparțin unei subunități. Creați-o în «Plan de conturi».")
                Return
            End If
            _idSubunitate = k_idSubunitate.Value
            _bound = True
            Await LoadAsync(Nothing).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.Bind", ex)
        End Try
    End Sub

    ' Bind is also called when the sector+source of the window changes: what the page held for the previous one goes away first.
    Private Sub ResetAll()
        _bound = False
        _loaded = False
        _luni = New List(Of BurseLuna)()
        _banci = New List(Of BurseBanca)()
        _idLuna = Nothing
        _idBanca = Nothing
        _stamp += 1
        _filling = True
        Try
            lstLuni.ClearRows()
            lstBanci.ClearRows()
            gridBeneficiari.ClearRows()
        Finally
            _filling = False
        End Try
        lstLuni.Enabled = False
        lstBanci.Enabled = False
        gridBeneficiari.Enabled = False
    End Sub

    ''' <summary>Reads the months of the year again and opens the one asked for (else the last one). Used by the page and after an import.</summary>
    Public Async Function LoadAsync(k_openMonth As Integer?) As Task(Of Boolean)
        Try
            If Not _bound OrElse _api Is Nothing Then Return False
            SetBusy(True)
            SetStatus("Se încarcă…")
            Dim k_context As BurseContext = Await _gate.RunAsync(
                Function() _api.GetBurseContextAsync(_idSubunitate, _session.An, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return False
            _luni = k_context.Luni.OrderBy(Function(k_l) k_l.Luna).ThenBy(Function(k_l) k_l.IdLuna).ToList()
            _loaded = True
            FillMonths()
            Dim k_pick As BurseLuna = _luni.FirstOrDefault(Function(k_l) k_openMonth.HasValue AndAlso k_l.IdLuna = k_openMonth.Value)
            If k_pick Is Nothing AndAlso _luni.Count > 0 Then k_pick = _luni(_luni.Count - 1)
            _idLuna = If(k_pick Is Nothing, Nothing, CType(k_pick.IdLuna, Integer?))
            _idBanca = Nothing
            MarkMonth()
            SetStatus(If(_luni.Count = 0, "Nu există burse în anul " & _session.An.ToString(CultureInfo.InvariantCulture) &
                         ". Importați un fișier Excel cu «Importă Excel» din panglică.", String.Empty))
            If _idLuna.HasValue Then Await LoadBanksAsync().ConfigureAwait(True)
            Return True
        Catch ex As ApiException
            GlobalErrorLog.Write("BursePage.LoadAsync", ex)
            If Not IsDisposed Then SetStatus(ex.Message)
            Return False
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LoadAsync", ex)
            If Not IsDisposed Then SetStatus("Datele nu au putut fi citite. Detalii în jurnalul de erori.")
            Return False
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' ── The months ──────────────────────────────────────────────────────────────

    Private Sub FillMonths()
        _filling = True
        Try
            lstLuni.ClearRows()
            For Each k_l As BurseLuna In _luni
                Dim k_row As KBotDataRow = lstLuni.AddRow()
                k_row("luna") = k_l.Luna.ToString("00", CultureInfo.InvariantCulture) & "/" & k_l.An.ToString(CultureInfo.InvariantCulture)
                k_row("copii") = CDec(k_l.Copii)
                k_row("operati") = CDec(k_l.Operati)
                k_row("total") = k_l.Total
                k_row.Tag = k_l
            Next
        Finally
            _filling = False
        End Try
        lstLuni.Invalidate()
    End Sub

    ' The highlighted row follows the month in work.
    Private Sub MarkMonth()
        For k_index As Integer = 0 To lstLuni.Rows.Count - 1
            Dim k_l As BurseLuna = TryCast(lstLuni.Rows(k_index).Tag, BurseLuna)
            If k_l IsNot Nothing AndAlso _idLuna.HasValue AndAlso k_l.IdLuna = _idLuna.Value Then
                lstLuni.CurrentRowIndex = k_index
                Exit For
            End If
        Next
    End Sub

    ' UI boundary (event handler): a click on a month reads its banks.
    Private Async Sub LstLuni_CellClick(sender As Object, e As KBotCellEventArgs) Handles lstLuni.CellClick
        Try
            If _filling OrElse _busy OrElse e.RowIndex < 0 OrElse e.RowIndex >= lstLuni.Rows.Count Then Return
            Dim k_l As BurseLuna = TryCast(lstLuni.Rows(e.RowIndex).Tag, BurseLuna)
            If k_l Is Nothing OrElse (_idLuna.HasValue AndAlso _idLuna.Value = k_l.IdLuna) Then Return
            _idLuna = k_l.IdLuna
            _idBanca = Nothing
            Await LoadBanksAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LstLuni_CellClick", ex)
        End Try
    End Sub

    ' ── The banks of the month ──────────────────────────────────────────────────

    Private Async Function LoadBanksAsync() As Task
        Dim k_mine As Integer = Interlocked.Increment(_stamp)
        Try
            If Not _idLuna.HasValue Then Return
            SetBusy(True)
            Dim k_id As Integer = _idLuna.Value
            Dim k_list As IReadOnlyList(Of BurseBanca) = Await _gate.RunAsync(
                Function() _api.GetBurseBanciAsync(_idSubunitate, k_id, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed OrElse k_mine <> _stamp Then Return
            _banci = k_list.ToList()
            _filling = True
            Try
                lstBanci.ClearRows()
                gridBeneficiari.ClearRows()
                For Each k_b As BurseBanca In _banci
                    Dim k_row As KBotDataRow = lstBanci.AddRow()
                    k_row("banca") = k_b.Banca
                    k_row("copii") = CDec(k_b.Copii)
                    k_row("neoperati") = CDec(k_b.Neoperati)
                    k_row("total_neoperat") = k_b.TotalNeoperat
                    k_row.Tag = k_b
                Next
            Finally
                _filling = False
            End Try
            lstBanci.Invalidate()
            gridBeneficiari.Invalidate()
            If _banci.Count > 0 Then
                _idBanca = _banci(0).IdBanca
                lstBanci.CurrentRowIndex = 0
                Await LoadBeneficiariesAsync().ConfigureAwait(True)
            End If
        Catch ex As ApiException
            GlobalErrorLog.Write("BursePage.LoadBanksAsync", ex)
            If Not IsDisposed Then SetStatus(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LoadBanksAsync", ex)
            If Not IsDisposed Then SetStatus("Băncile lunii nu au putut fi citite. Detalii în jurnalul de erori.")
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' UI boundary (event handler): a click on a bank reads its beneficiaries.
    Private Async Sub LstBanci_CellClick(sender As Object, e As KBotCellEventArgs) Handles lstBanci.CellClick
        Try
            If _filling OrElse _busy OrElse e.RowIndex < 0 OrElse e.RowIndex >= lstBanci.Rows.Count Then Return
            Dim k_b As BurseBanca = TryCast(lstBanci.Rows(e.RowIndex).Tag, BurseBanca)
            If k_b Is Nothing OrElse (_idBanca.HasValue AndAlso _idBanca.Value = k_b.IdBanca) Then Return
            _idBanca = k_b.IdBanca
            Await LoadBeneficiariesAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LstBanci_CellClick", ex)
        End Try
    End Sub

    ' ── The beneficiaries of the bank ───────────────────────────────────────────

    Private Async Function LoadBeneficiariesAsync() As Task
        Dim k_mine As Integer = Interlocked.Increment(_stamp)
        Try
            If Not _idLuna.HasValue OrElse Not _idBanca.HasValue Then Return
            SetBusy(True)
            Dim k_luna As Integer = _idLuna.Value
            Dim k_banca As Integer = _idBanca.Value
            Dim k_result As BurseBeneficiari = Await _gate.RunAsync(
                Function() _api.GetBurseBeneficiariAsync(_idSubunitate, k_luna, k_banca, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed OrElse k_mine <> _stamp Then Return
            _filling = True
            Try
                gridBeneficiari.ClearRows()
                For Each k_r As BurseBeneficiar In k_result.Randuri
                    Dim k_row As KBotDataRow = gridBeneficiari.AddRow()
                    k_row("nrcrt") = If(k_r.NrCrt.HasValue, CType(CDec(k_r.NrCrt.Value), Object), Nothing)
                    k_row("titular") = k_r.Titular
                    k_row("copil") = k_r.Copil
                    k_row("cnp") = k_r.Cnp
                    k_row("iban") = k_r.Iban
                    k_row("suma") = k_r.Suma
                    k_row.Tag = k_r
                Next
            Finally
                _filling = False
            End Try
            gridBeneficiari.Invalidate()
            SetStatus($"{k_result.Randuri.Count.ToString(CultureInfo.InvariantCulture)} burse, din care {k_result.Randuri.Where(Function(k_r) Not k_r.Operat).Count().ToString(CultureInfo.InvariantCulture)} fără operații contabile.")
        Catch ex As ApiException
            GlobalErrorLog.Write("BursePage.LoadBeneficiariesAsync", ex)
            If Not IsDisposed Then SetStatus(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LoadBeneficiariesAsync", ex)
            If Not IsDisposed Then SetStatus("Beneficiarii nu au putut fi citiți. Detalii în jurnalul de erori.")
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' ── The import ──────────────────────────────────────────────────────────────

    ' UI boundary: started without await (ribbon). The window imports; the page reads again and opens the month that was imported.
    Private Async Sub ImportFromRibbon()
        Try
            If Not _loaded OrElse _busy Then Return
            Dim k_month As Integer?
            Using k_box As New BurseImportForm()
                k_box.Prepare(_api, _gate, _session, _idSubunitate)
                If k_box.ShowDialog(FindForm()) <> DialogResult.OK OrElse k_box.Rezultat Is Nothing Then Return
                k_month = k_box.Rezultat.IdLuna
            End Using
            If IsDisposed Then Return
            Await LoadAsync(k_month).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.ImportFromRibbon", ex)
        End Try
    End Sub

    ' ── State ───────────────────────────────────────────────────────────────────

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        lstLuni.Enabled = _loaded AndAlso Not k_busy AndAlso _luni.Count > 0
        lstBanci.Enabled = _loaded AndAlso Not k_busy AndAlso _banci.Count > 0
        gridBeneficiari.Enabled = _loaded AndAlso _banci.Count > 0
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub SetStatus(k_text As String)
        lblStare.Text = If(k_text, String.Empty)
    End Sub

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If k_scheme Is Nothing Then Return
            BackColor = k_scheme.PanelBack()
            For Each k_c As Control In {tlyPagina, tlyStanga, tlyJos}
                k_c.BackColor = k_scheme.PanelBack()
            Next
            lblStare.ForeColor = k_scheme.Palette.TextDimColor
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.ApplyTheme", ex)
        End Try
    End Sub

End Class
