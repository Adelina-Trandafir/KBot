Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Threading
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice 00EF-12 -- «E-Factura — conturile unității»: the bank accounts (IBAN) of the open unit as the ISSUER of the invoices,
''' typed straight into a grid. The bank of each account is deduced by the server from the bank code inside the IBAN and shown
''' read only after a save. These are the unit's own accounts, never the accounts of the partners it pays.
'''
''' <para>Everything is written by «Salvează» (the server replaces the whole list in one step, checks every IBAN and refuses a
''' repeated one). The window is a dialog of <see cref="FacturiForm"/>: the same API client and the same re-login net.</para>
''' </summary>
Public Class ConturiForm

    Private Const ColCont As String = "cont"
    Private Const ColBanca As String = "banca"
    Private Const ColSterge As String = "sterge"
    Private Const DeleteCaption As String = "✕"
    ' The longest IBAN there is (the column of the table is varchar(34)).
    Private Const MaxIbanLength As Integer = 34

    Private ReadOnly _api As IEFacturaApi
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _unitName As String
    Private ReadOnly _cts As New CancellationTokenSource()
    Private _dirty As Boolean
    Private _working As Boolean
    Private _loading As Boolean
    ' Slice 0114-32: inside the page «Unitate» of the settings window (no buttons of its own; «+» under the grid; an account is edited, never deleted).
    Private _embedded As Boolean

    ''' <summary>Slice 0114-32: something was typed and not saved yet.</summary>
    Friend ReadOnly Property IsDirty As Boolean
        Get
            Return _dirty
        End Get
    End Property

    ''' <summary>Slice 0114-32: a read or a save is on its way.</summary>
    Friend ReadOnly Property IsWorking As Boolean
        Get
            Return _working
        End Get
    End Property

    ''' <summary>Slice 0114-32: <see cref="IsDirty"/> or <see cref="IsWorking"/> changed (the ribbon button follows).</summary>
    Friend Event StateChanged As EventHandler

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _gate = ReauthGate.Direct
        _unitName = String.Empty
    End Sub

    ''' <summary>Slice 0114-31: the list of accounts was saved (the page that embeds the form tells the open invoices window).</summary>
    Friend Event ConturiSaved As EventHandler

    ''' <param name="k_api">The routes of the accounts; the invoices window passes the one it has.</param>
    ''' <param name="k_gate">The shell's re-login net.</param>
    ''' <param name="k_unitName">The open unit's name, shown in the title bar.</param>
    Public Sub New(k_api As IEFacturaApi, k_gate As ReauthGate, k_unitName As String)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _unitName = If(k_unitName, String.Empty)
    End Sub

    ''' <summary>
    ''' Slice 0114-31: puts the form INSIDE <paramref name="k_host"/> instead of showing it as a dialog (the page «Unitate» of the settings
    ''' window). Without its title bar and its «Inchide» button: the page around it closes, not the form. The work is the dialog's, unchanged.
    ''' </summary>
    Friend Sub EmbedIn(k_host As Control)
        ArgumentNullException.ThrowIfNull(k_host)
        Try
            TopLevel = False
            FormBorderStyle = FormBorderStyle.None
            StartPosition = FormStartPosition.Manual
            ShowInTaskbar = False
            MinimumSize = Size.Empty
            AutoFitToTheme = False
            CenterOnScreen = False
            capBar.Visible = False
            btnInchide.Visible = False
            ' Slice 0114-32: «Cont nou» and «Salveaza» leave the page (the ribbon saves; the grid's «+» adds), and an account can be edited, not deleted.
            _embedded = True
            pnlJos.Visible = False
            gridConturi.Columns.First(Function(k_col) String.Equals(k_col.Key, ColSterge, StringComparison.Ordinal)).Visible = KBotColumnVisibility.Hidden
            gridConturi.FooterVisible = True
            gridConturi.FooterRightIcon = My.Resources.Resources.plus_green
            gridConturi.FooterRightIconTooltip = "Adaugă un cont" & vbLf & "Rândul nou se completează direct în tabel."
            Dock = DockStyle.Fill
            k_host.Controls.Add(Me)
            Show()
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.EmbedIn", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' May the form go away: nothing unsaved, or the operator said the changes may be lost. The dialog asks it when it closes; an embedded
    ''' form (<see cref="EmbedIn"/>) is asked by the page that holds it.
    ''' </summary>
    Friend Function CanLeave() As Boolean
        Try
            If Not _dirty OrElse _working Then Return True
            Return KBotMessage.Show(Me, "Există conturi nesalvate. Le închideți fără să le salvați?", "Conturile unității",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.CanLeave", ex)
            Return True
        End Try
    End Function

    ''' <summary>Slice 0114-31: an embedded form never closes, so the page tells it to stop what is on its way (the answers of the server).</summary>
    Friend Sub CancelPending()
        _cts.Cancel()
    End Sub

    Private Sub ConturiForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If _api Is Nothing Then Return
            If _unitName.Length > 0 Then capBar.Text = "E-Factura — conturile unității " & _unitName
            ApplyButtons()
            LoadConturi()
        Catch ex As Exception
            ' UI boundary (Load): log and swallow.
            GlobalErrorLog.Write("ConturiForm.ConturiForm_Load", ex)
        End Try
    End Sub

    Private Sub ConturiForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            If Not CanLeave() Then e.Cancel = True
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("ConturiForm.ConturiForm_FormClosing", ex)
        End Try
    End Sub

    Private Sub ConturiForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Try
            _cts.Cancel()
            _cts.Dispose()
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("ConturiForm.ConturiForm_FormClosed", ex)
        End Try
    End Sub

    ' ── Loading and showing ─────────────────────────────────────────────────────

    ' UI boundary: logs and shows the error; started without await.
    Private Async Sub LoadConturi()
        Try
            SetBusy(True)
            ntfMesaj.Clear()
            Dim k_list As List(Of EFacturaCont) = Await _gate.RunAsync(
                Function() _api.GetConturiAsync(_cts.Token)).ConfigureAwait(True)
            If IsDisposed Then Return
            FillGrid(k_list)
        Catch ex As OperationCanceledException
            ' The window was closed while the answer was on its way: nothing to show.
        Catch ex As ApiException
            If Not IsDisposed Then ntfMesaj.Show(ex.Message, NoticeKind.Error)
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.LoadConturi", ex)
            If Not IsDisposed Then ntfMesaj.Show("Conturile nu au putut fi citite. Detalii în jurnalul de erori.", NoticeKind.Error)
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Sub

    Private Sub FillGrid(k_list As List(Of EFacturaCont))
        _loading = True
        gridConturi.BeginUpdate()
        Try
            gridConturi.ClearRows()
            For Each k_cont As EFacturaCont In k_list
                Dim k_row As KBotDataRow = gridConturi.AddRow()
                k_row.Tag = k_cont
                k_row(ColCont) = k_cont.Cont
                k_row(ColBanca) = If(k_cont.Banca.Length = 0, "— banca nu este în listă —", k_cont.Banca)
                k_row(ColSterge) = DeleteCaption
            Next
        Finally
            gridConturi.EndUpdate()
            _loading = False
        End Try
        gridConturi.ClearDirty()
        _dirty = False
        RaiseEvent StateChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub SetBusy(k_on As Boolean)
        _working = k_on
        busy.Running = k_on
        UseWaitCursor = k_on
        ApplyButtons()
        RaiseEvent StateChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub ApplyButtons()
        btnNou.Enabled = Not _working
        btnSalveaza.Enabled = Not _working
        gridConturi.ReadOnlyGrid = _working
    End Sub

    ' ── Editing ─────────────────────────────────────────────────────────────────

    ' An IBAN as it is kept: no spaces, upper case.
    Private Shared Function CleanIban(k_value As Object) As String
        Dim k_text As String = Convert.ToString(k_value, CultureInfo.CurrentCulture)
        If k_text Is Nothing Then Return String.Empty
        Return String.Concat(k_text.Split(New Char() {" "c, Chr(160), ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant()
    End Function

    Private Sub GridConturi_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridConturi.CellValidating
        Try
            If e.ColumnKey <> ColCont Then Return
            Dim k_iban As String = CleanIban(e.ProposedValue)
            ' Slice 0114-32: an account the server already has is edited, never emptied (that would be a way to delete it).
            If _embedded AndAlso k_iban.Length = 0 AndAlso e.RowIndex >= 0 AndAlso e.RowIndex < gridConturi.RowCount AndAlso
               gridConturi.Rows(e.RowIndex).Tag IsNot Nothing Then
                e.Cancel = True
                ntfMesaj.Show("Un cont existent nu se poate șterge sau lăsa gol. Scrieți alt IBAN în locul lui.", NoticeKind.Warning)
                Return
            End If
            If k_iban.Length > MaxIbanLength Then
                e.Cancel = True
                ntfMesaj.Show($"Un IBAN are cel mult {MaxIbanLength} de caractere.", NoticeKind.Warning)
                Return
            End If
            e.ProposedValue = k_iban
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.GridConturi_CellValidating", ex)
        End Try
    End Sub

    Private Sub GridConturi_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridConturi.CellValueChanged
        Try
            If _loading OrElse e.ColumnKey <> ColCont Then Return
            ' The bank belongs to the old account: it is deduced again, by the server, at the next save.
            gridConturi.Rows(e.RowIndex)(ColBanca) = String.Empty
            gridConturi.InvalidateRow(e.RowIndex)
            _dirty = True
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.GridConturi_CellValueChanged", ex)
        End Try
    End Sub

    Private Sub GridConturi_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles gridConturi.ButtonClick
        Try
            If e.ColumnKey <> ColSterge OrElse _working Then Return
            If e.RowIndex < 0 OrElse e.RowIndex >= gridConturi.RowCount Then Return
            gridConturi.RemoveRowAt(e.RowIndex)
            _dirty = True
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.GridConturi_ButtonClick", ex)
        End Try
    End Sub

    Private Sub BtnNou_Click(sender As Object, e As EventArgs) Handles btnNou.Click
        AddAccountRow("ConturiForm.BtnNou_Click")
    End Sub

    ' Slice 0114-32: the «+» under the grid (embedded form) does what «Cont nou» does.
    Private Sub GridConturi_FooterRightIconClicked(sender As Object, e As EventArgs) Handles gridConturi.FooterRightIconClicked
        AddAccountRow("ConturiForm.GridConturi_FooterRightIconClicked")
    End Sub

    Private Sub AddAccountRow(k_source As String)
        Try
            If _working Then Return
            If Not gridConturi.CommitPendingEdit() Then Return
            Dim k_row As KBotDataRow = gridConturi.AddRow()
            k_row(ColCont) = String.Empty
            k_row(ColBanca) = String.Empty
            k_row(ColSterge) = DeleteCaption
            k_row.IsDirty = True
            _dirty = True
            RaiseEvent StateChanged(Me, EventArgs.Empty)
            Dim k_index As Integer = gridConturi.RowCount - 1
            gridConturi.EnsureVisible(k_index)
            gridConturi.EditCell(ColCont, k_index)
        Catch ex As Exception
            GlobalErrorLog.Write(k_source, ex)
        End Try
    End Sub

    ' Slice 0114-32 (embedded): Esc twice on a row the operator just added with «+» takes it away; a row from the server goes back as it was.
    Private Sub GridConturi_RowCancelRequested(sender As Object, e As KBotRowCancelEventArgs) Handles gridConturi.RowCancelRequested
        Try
            If Not _embedded OrElse _working OrElse e.RowIndex < 0 OrElse e.RowIndex >= gridConturi.RowCount Then Return
            If gridConturi.Rows(e.RowIndex).Tag IsNot Nothing Then Return
            e.Handled = True
            gridConturi.RemoveRowAt(e.RowIndex)
            ntfMesaj.Clear()
            _dirty = gridConturi.Rows.Any(Function(k_row) k_row.Tag Is Nothing OrElse k_row.IsDirty)
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.GridConturi_RowCancelRequested", ex)
        End Try
    End Sub

    Private Sub BtnInchide_Click(sender As Object, e As EventArgs) Handles btnInchide.Click
        Try
            Close()
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.BtnInchide_Click", ex)
        End Try
    End Sub

    ' ── Saving ──────────────────────────────────────────────────────────────────

    ' UI boundary (async void): SaveAsync shows every failure to the operator.
    Private Async Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.BtnSalveaza_Click", ex)
        End Try
    End Sub

    ''' <summary>Checks the accounts and writes them (the button of the dialog, the ribbon «Salveaza» of the settings window). Every failure is shown to the operator here.</summary>
    Friend Async Function SaveAsync() As Task
        Try
            If _working Then Return
            If Not gridConturi.CommitPendingEdit() Then Return
            Dim k_send As New List(Of EFacturaCont)()
            For k_i As Integer = 0 To gridConturi.RowCount - 1
                Dim k_iban As String = CleanIban(gridConturi.Rows(k_i)(ColCont))
                If k_iban.Length = 0 Then
                    gridConturi.EnsureVisible(k_i)
                    gridConturi.EditCell(ColCont, k_i)
                    ntfMesaj.Show(If(_embedded,
                                     $"Rândul {k_i + 1} nu are cont: scrieți IBAN-ul sau apăsați Esc de două ori ca să renunțați la rând.",
                                     $"Rândul {k_i + 1} nu are cont: scrieți IBAN-ul sau ștergeți rândul cu «✕»."), NoticeKind.Warning)
                    Return
                End If
                k_send.Add(New EFacturaCont() With {.Cont = k_iban})
            Next
            SetBusy(True)
            ntfMesaj.Clear()
            Dim k_saved As List(Of EFacturaCont) = Await _gate.RunAsync(
                Function() _api.SaveConturiAsync(k_send, _cts.Token)).ConfigureAwait(True)
            If IsDisposed Then Return
            FillGrid(k_saved)
            ntfMesaj.Show("Conturile au fost salvate.", NoticeKind.Success)
            RaiseEvent ConturiSaved(Me, EventArgs.Empty)
        Catch ex As OperationCanceledException
            ' The window was closed during the save: nothing to show.
        Catch ex As ApiException
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Conturile unității", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("ConturiForm.SaveAsync", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Conturile nu au putut fi salvate. Detalii în jurnalul de erori.", "Conturile unității",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

End Class
