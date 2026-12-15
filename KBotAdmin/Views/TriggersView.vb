Option Strict On
Imports System.Globalization
Imports System.Text

''' <summary>
''' The «Triggere» page of «Baze de date» (slice ME07-01). The triggers of the row journal (slice JRN1-01) are generated from the
''' structure of each database; this page shows the REVISIONS of that trigger schema (each one with the slices that brought it and
''' the databases still behind it), the live state of every database, and brings the triggers up to date on the database chosen in
''' the tree or on all of them (the units and AVACONT_COMUN), with the server's progress shown as it happens. The work is done on the
''' server by <c>routes/admin_cli/journal_page.py</c>; this page only asks for it and shows the answers.
''' </summary>
Public Class TriggersView
    Implements IAdminView

    Private Const Caption As String = "Triggere"
    Private Const RowsLimit As Integer = 200

    Private _context As AdminContext
    Private ReadOnly _log As LogSink
    Private _running As Boolean
    Private _showRows As Boolean
    Private _state As TriggersStateResult

    Public Sub New()
        InitializeComponent()
        _log = New LogSink(logBox)
    End Sub

    Public Sub Attach(k_context As AdminContext) Implements IAdminView.Attach
        _context = k_context
    End Sub

    Public Async Function ActivatedAsync() As Task Implements IAdminView.ActivatedAsync
        ShowTarget()
        Await LoadStateAsync()
        If _showRows Then Await LoadRowsAsync()
    End Function

    Public Sub SelectionChanged() Implements IAdminView.SelectionChanged
        Try
            ShowTarget()
            If _showRows AndAlso Not _running Then
                Dim k_ignored As Task = LoadRowsAsync()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("TriggersView.SelectionChanged", ex)
        End Try
    End Sub

    ''' <summary>The target of «Aplică» follows the tree: one database, or all of them.</summary>
    Private Sub ShowTarget()
        If _context Is Nothing Then Return
        btnApply.Text = If(_context.IsAll, "Aplică pe toate bazele", "Aplică pe " & _context.SelectedDb)
        btnRemove.Enabled = Not _running AndAlso Not _context.IsAll
    End Sub

    ' ------------------------------------------------------------------
    ' The state: revisions and databases
    ' ------------------------------------------------------------------

    Private Async Function LoadStateAsync() As Task
        Await UiRun.Guard("TriggersView.LoadStateAsync", _context,
            Async Function()
                _context.Say("Se citește starea triggerelor pe fiecare bază...")
                Dim k_result As TriggersStateResult = Await _context.Client.CallAsync(Of TriggersStateResult)("triggers-state")
                _state = k_result
                FillRevisions(k_result.Revisions)
                FillDatabases(k_result.Dbs)
                ShowSummary()
            End Function)
    End Function

    ''' <summary>The line under the grids: how many databases are up to date, and whether it comes from the journal or from the server's own triggers.</summary>
    Private Sub ShowSummary()
        If _state Is Nothing Then Return
        Dim k_upToDate As Integer = _state.Dbs.Where(Function(k_d) k_d.UpToDate).Count()
        Dim k_checked As Integer = _state.Dbs.Where(Function(k_d) k_d.Checked).Count()
        lblState.Text = "Revizia " & _state.Latest.ToString(CultureInfo.InvariantCulture) & ": " &
                        k_upToDate.ToString(CultureInfo.InvariantCulture) & " din " &
                        _state.Dbs.Count.ToString(CultureInfo.InvariantCulture) & " baze au triggerele la zi" &
                        If(k_checked = 0, " (după jurnal; «Verifică» citește triggerele reale).",
                           " (" & k_checked.ToString(CultureInfo.InvariantCulture) & " verificate pe server).")
        _context.Say(lblState.Text)
    End Sub

    ' ------------------------------------------------------------------
    ' The real read (slice ME07-02)
    ' ------------------------------------------------------------------

    Private Async Sub BtnVerify_Click(k_sender As Object, e As EventArgs) Handles btnVerify.Click
        Try
            If _running Then Return
            Await CheckAsync(_context.DbArgument)
        Catch ex As Exception
            GlobalErrorLog.Write("TriggersView.BtnVerify_Click", ex)
        End Try
    End Sub

    ''' <summary>Compares the triggers the server has with the generated ones, on one database or on all, and puts the answer in the grid.</summary>
    Private Async Function CheckAsync(k_db As String) As Task
        Dim k_result As TriggersCheckResult = Nothing
        _running = True
        SetButtons(False)
        Try
            _log.Add(KBotLogLevel.Info, "== verificare pe " & k_db & " ==")
            Await UiRun.Guard("TriggersView.CheckAsync", _context,
                Async Function()
                    _context.Say("Se citesc triggerele reale (" & k_db & ")...")
                    k_result = Await _context.Client.CallStreamAsync(Of TriggersCheckResult)("triggers-check", AddressOf ReadLine, "--db", k_db)
                End Function)
        Finally
            _running = False
            SetButtons(True)
        End Try
        If k_result Is Nothing OrElse _state Is Nothing Then Return
        For Each k_new As TriggerDbState In k_result.Dbs
            Dim k_index As Integer = _state.Dbs.FindIndex(Function(k_d) String.Equals(k_d.Db, k_new.Db, StringComparison.OrdinalIgnoreCase))
            If k_index >= 0 Then _state.Dbs(k_index) = k_new Else _state.Dbs.Add(k_new)
            If k_new.Error <> String.Empty Then _log.Add(KBotLogLevel.Error, k_new.Db & ": " & k_new.Error)
        Next
        FillDatabases(_state.Dbs)
        ShowSummary()
    End Function

    Private Sub FillRevisions(k_revisions As IEnumerable(Of TriggerRevision))
        gridRev.BeginUpdate()
        Try
            gridRev.ClearRows()
            For Each k_rev As TriggerRevision In k_revisions
                Dim k_row As KBotDataRow = gridRev.AddRow()
                k_row.Tag = k_rev
                k_row("id") = k_rev.Id
                k_row("createdat") = AdminDataView.DateValue(k_rev.CreatedAt)
                k_row("slices") = String.Join(", ", k_rev.Slices)
                k_row("tables") = If(k_rev.Tables.Count = 0, "-", String.Join(", ", k_rev.Tables))
                k_row("changes") = k_rev.Added.ToString(CultureInfo.InvariantCulture) & " / " & k_rev.Changed.ToString(CultureInfo.InvariantCulture) &
                                   " / " & k_rev.Removed.ToString(CultureInfo.InvariantCulture)
                k_row("done") = k_rev.Done.ToString(CultureInfo.InvariantCulture) & "/" & k_rev.Total.ToString(CultureInfo.InvariantCulture)
                k_row("missing") = If(k_rev.Missing.Count = 0, "-", String.Join(", ", k_rev.Missing))
            Next
        Finally
            gridRev.EndUpdate()
        End Try
    End Sub

    Private Sub FillDatabases(k_dbs As IEnumerable(Of TriggerDbState))
        gridDb.BeginUpdate()
        Try
            gridDb.ClearRows()
            For Each k_db As TriggerDbState In k_dbs
                Dim k_row As KBotDataRow = gridDb.AddRow()
                k_row.Tag = k_db
                k_row("db") = k_db.Db
                k_row("state") = StateText(k_db)
                k_row("ok") = k_db.Ok
                If k_db.Checked Then   ' only the real read knows these; the journal does not
                    k_row("missing") = k_db.Missing
                    k_row("stale") = k_db.Stale
                    k_row("extra") = k_db.Extra
                    k_row("excluded") = k_db.Excluded
                End If
                If k_db.Revision.HasValue Then k_row("revision") = k_db.Revision.Value
                k_row("appliedat") = AdminDataView.DateValue(k_db.AppliedAt)
            Next
        Finally
            gridDb.EndUpdate()
        End Try
    End Sub

    Private Shared Function StateText(k_db As TriggerDbState) As String
        If k_db.Error <> String.Empty Then Return "EROARE: " & k_db.Error
        If k_db.UpToDate Then Return If(k_db.Checked, "la zi (verificat)", "la zi (după jurnal)")
        If k_db.Ok = 0 AndAlso k_db.Stale = 0 Then Return "fără triggere"
        Return If(k_db.Checked, "de aplicat", "în urmă (după jurnal)")
    End Function

    ' ------------------------------------------------------------------
    ' Apply / remove
    ' ------------------------------------------------------------------

    Private Async Sub BtnApply_Click(k_sender As Object, e As EventArgs) Handles btnApply.Click
        Try
            If _running Then Return
            Dim k_target As String = If(_context.IsAll, "TOATE bazele (unitățile și AVACONT_COMUN)", "baza " & _context.SelectedDb)
            If Not UiRun.Confirm("Se aduc la zi triggerele jurnalului pe " & k_target & ": se creează ce lipsește, se reface ce e în urmă și se scoate ce nu se mai generează." & vbLf &
                                 "Se schimbă structura bazelor (triggerele), nu datele. Continuați?", Caption) Then Return
            Await RunAsync("apply", _context.DbArgument, "aplicare pe " & k_target)
        Catch ex As Exception
            GlobalErrorLog.Write("TriggersView.BtnApply_Click", ex)
        End Try
    End Sub

    Private Async Sub BtnRemove_Click(k_sender As Object, e As EventArgs) Handles btnRemove.Click
        Try
            If _running Then Return
            Dim k_db As String = _context.RequireSingleDb("Scoaterea triggerelor")
            If k_db = String.Empty Then Return
            If Not UiRun.Confirm("Se scot TOATE triggerele jurnalului din baza " & k_db & ". De acum, schimbările din ea nu mai intră în jurnalul de rânduri." & vbLf &
                                 "Ce s-a scris deja în jurnal rămâne. Continuați?", Caption) Then Return
            Await RunAsync("remove", k_db, "scoatere din " & k_db)
        Catch ex As Exception
            GlobalErrorLog.Write("TriggersView.BtnRemove_Click", ex)
        End Try
    End Sub

    ''' <summary>Runs <c>triggers-apply</c> with the server's progress in the log as it arrives, then reloads the state.</summary>
    Private Async Function RunAsync(k_mode As String, k_db As String, k_title As String) As Task
        Const ServerGoesOn As String = "Serverul continuă singur cu restul bazelor. După ce revine netul, apăsați «Reîncarcă»."
        Dim k_result As TriggerApplyResult = Nothing
        Dim k_lost As Boolean = False
        _running = True
        SetButtons(False)
        Try
            _log.Add(KBotLogLevel.Info, "== " & k_title & " ==")
            Await UiRun.Guard("TriggersView.RunAsync", _context,
                Async Function()
                    _context.Say("Se lucrează: " & k_title & "...")
                    Try
                        k_result = Await _context.Client.CallStreamAsync(Of TriggerApplyResult)("triggers-apply", AddressOf ReadLine, "--db", k_db, "--mode", k_mode)
                    Catch ex As AdminLinkLostException
                        k_lost = True
                        Throw New AdminException(ex.Message & vbLf & ServerGoesOn, ex)
                    End Try
                End Function)
        Finally
            _running = False
            SetButtons(True)
        End Try
        If k_lost Then
            ' No reload here: without a link it would only raise a second message.
            lblState.Text = "Legătura cu serverul s-a rupt. " & ServerGoesOn
            _log.Add(KBotLogLevel.Warn, lblState.Text)
            _context.Say(lblState.Text)
            Return
        End If
        If k_result Is Nothing Then
            lblState.Text = "Oprit: serverul nu a terminat. Citiți jurnalul de mai sus."
            _log.Add(KBotLogLevel.Error, lblState.Text)
        Else
            Dim k_failed As Integer = k_result.Results.Where(Function(k_r) k_r.Errors > 0).Count()
            lblState.Text = "Gata: " & k_result.Results.Count.ToString(CultureInfo.InvariantCulture) & " baze, " &
                            k_result.Results.Sum(Function(k_r) k_r.Created).ToString(CultureInfo.InvariantCulture) & " create, " &
                            k_result.Results.Sum(Function(k_r) k_r.Rebuilt).ToString(CultureInfo.InvariantCulture) & " refăcute, " &
                            k_result.Results.Sum(Function(k_r) k_r.Removed).ToString(CultureInfo.InvariantCulture) & " scoase" &
                            If(k_failed = 0, ".", "; " & k_failed.ToString(CultureInfo.InvariantCulture) & " baze cu erori (vezi jurnalul).")
            _log.Add(If(k_failed = 0, KBotLogLevel.Info, KBotLogLevel.Warn), lblState.Text)
        End If
        _context.Say(lblState.Text)
        Await LoadStateAsync()
        ' An «Aplică» that ended with errors: the journal cannot be trusted for those databases, so read their real triggers.
        If k_result IsNot Nothing Then
            For Each k_bad As TriggerApplyDb In k_result.Results.Where(Function(k_r) k_r.Errors > 0).ToList()
                Await CheckAsync(k_bad.Db)
            Next
        End If
    End Function

    ''' <summary>Runs on the SSH reader thread: one progress line of the server.</summary>
    Private Sub ReadLine(k_line As String)
        Dim k_text As String = If(k_line, String.Empty)
        If k_text.Trim() = String.Empty Then Return
        _log.Add(If(k_text.Contains("EROARE"), KBotLogLevel.Error, KBotLogLevel.Info), k_text)
    End Sub

    ' ------------------------------------------------------------------
    ' The lower grid: databases or the last rows
    ' ------------------------------------------------------------------

    Private Sub BtnDbs_Click(k_sender As Object, e As EventArgs) Handles btnDbs.Click
        Try
            _showRows = False
            gridRows.Visible = False
            gridDb.Visible = True
        Catch ex As Exception
            GlobalErrorLog.Write("TriggersView.BtnDbs_Click", ex)
        End Try
    End Sub

    Private Async Sub BtnRows_Click(k_sender As Object, e As EventArgs) Handles btnRows.Click
        Try
            If _running Then Return
            _showRows = True
            gridDb.Visible = False
            gridRows.Visible = True
            Await LoadRowsAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("TriggersView.BtnRows_Click", ex)
        End Try
    End Sub

    Private Async Function LoadRowsAsync() As Task
        Await UiRun.Guard("TriggersView.LoadRowsAsync", _context,
            Async Function()
                Dim k_where As String = If(_context.IsAll, "toate bazele", _context.SelectedDb)
                _context.Say("Se citesc ultimele rânduri din jurnal (" & k_where & ")...")
                Dim k_result As TriggerRowsResult = Await _context.Client.CallAsync(Of TriggerRowsResult)("triggers-rows", "--db", _context.DbArgument,
                                                                                                         "--limit", RowsLimit.ToString(CultureInfo.InvariantCulture))
                gridRows.BeginUpdate()
                Try
                    gridRows.ClearRows()
                    For Each k_item As TriggerJournalRow In k_result.Rows
                        Dim k_row As KBotDataRow = gridRows.AddRow()
                        k_row.Tag = k_item
                        k_row("id") = k_item.Id
                        k_row("changedat") = AdminDataView.DateValue(k_item.ChangedAt)
                        k_row("db") = k_item.Db
                        k_row("table") = k_item.Table
                        k_row("action") = ActionText(k_item.Action)
                        k_row("cascade") = If(k_item.Cascade, "da", String.Empty)
                        k_row("user") = k_item.User
                        k_row("rowkey") = k_item.RowKey
                        k_row("before") = k_item.Before
                        k_row("after") = k_item.After
                    Next
                Finally
                    gridRows.EndUpdate()
                End Try
                lblState.Text = k_result.Rows.Count.ToString(CultureInfo.InvariantCulture) & " rânduri din jurnal (" & k_where & "), cele mai noi întâi. Dublu clic arată valorile întregi."
                _context.Say(lblState.Text)
            End Function)
    End Function

    Private Shared Function ActionText(k_action As String) As String
        Select Case k_action
            Case "A" : Return "adăugat"
            Case "M" : Return "modificat"
            Case "S" : Return "șters"
            Case Else : Return k_action
        End Select
    End Function

    Private Sub GridRows_CellDoubleClick(k_sender As Object, e As KBotCellEventArgs) Handles gridRows.CellDoubleClick
        Try
            If e.RowIndex < 0 OrElse e.RowIndex >= gridRows.Rows.Count Then Return
            Dim k_item As TriggerJournalRow = TryCast(gridRows.Rows(e.RowIndex).Tag, TriggerJournalRow)
            If k_item Is Nothing Then Return
            Dim k_sb As New StringBuilder()
            k_sb.AppendLine("Baza: " & k_item.Db & "   Tabel: " & k_item.Table & "   Fel: " & ActionText(k_item.Action) & If(k_item.Cascade, " (cascadă)", String.Empty))
            k_sb.AppendLine("Cheie: " & k_item.RowKey)
            k_sb.AppendLine("Utilizator: " & k_item.User & "   Operația: " & k_item.OpKey)
            k_sb.AppendLine()
            k_sb.AppendLine("ÎNAINTE:")
            k_sb.AppendLine(If(k_item.Before = String.Empty, "-", k_item.Before))
            k_sb.AppendLine()
            k_sb.AppendLine("DUPĂ:")
            k_sb.AppendLine(If(k_item.After = String.Empty, "-", k_item.After))
            ShowText("Rândul " & k_item.Id.ToString(CultureInfo.InvariantCulture) & " din jurnal", k_sb.ToString())
        Catch ex As Exception
            GlobalErrorLog.Write("TriggersView.GridRows_CellDoubleClick", ex)
        End Try
    End Sub

    Private Sub GridRev_CellDoubleClick(k_sender As Object, e As KBotCellEventArgs) Handles gridRev.CellDoubleClick
        Try
            If e.RowIndex < 0 OrElse e.RowIndex >= gridRev.Rows.Count Then Return
            Dim k_rev As TriggerRevision = TryCast(gridRev.Rows(e.RowIndex).Tag, TriggerRevision)
            If k_rev Is Nothing Then Return
            Dim k_sb As New StringBuilder()
            k_sb.AppendLine("Revizia " & k_rev.Id.ToString(CultureInfo.InvariantCulture) & ", văzută la " & k_rev.CreatedAt & " (UTC), generatorul " & k_rev.Generator)
            k_sb.AppendLine()
            k_sb.AppendLine("Adusă de: " & String.Join(", ", k_rev.Slices))
            k_sb.AppendLine("Triggere: " & k_rev.Added.ToString(CultureInfo.InvariantCulture) & " noi, " & k_rev.Changed.ToString(CultureInfo.InvariantCulture) &
                            " schimbate, " & k_rev.Removed.ToString(CultureInfo.InvariantCulture) & " scoase")
            k_sb.AppendLine()
            k_sb.AppendLine("Tabele (" & k_rev.Tables.Count.ToString(CultureInfo.InvariantCulture) & "):")
            For Each k_table As String In k_rev.Tables
                k_sb.AppendLine("  " & k_table)
            Next
            k_sb.AppendLine()
            k_sb.AppendLine("Încă de aplicat pe: " & If(k_rev.Missing.Count = 0, "-", String.Join(", ", k_rev.Missing)))
            ShowText("Revizia " & k_rev.Id.ToString(CultureInfo.InvariantCulture), k_sb.ToString())
        Catch ex As Exception
            GlobalErrorLog.Write("TriggersView.GridRev_CellDoubleClick", ex)
        End Try
    End Sub

    Private Sub ShowText(k_title As String, k_text As String)
        Dim k_size As Long = Encoding.UTF8.GetByteCount(k_text)
        Using k_form As New SqlTextForm(k_title, k_size, k_text, k_size, False)
            k_form.ShowDialog(Me)
        End Using
    End Sub

    ' ------------------------------------------------------------------
    ' Buttons
    ' ------------------------------------------------------------------

    Private Async Sub BtnReload_Click(k_sender As Object, e As EventArgs) Handles btnReload.Click
        Try
            If _running Then Return
            Await LoadStateAsync()
            If _showRows Then Await LoadRowsAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("TriggersView.BtnReload_Click", ex)
        End Try
    End Sub

    Private Sub SetButtons(k_on As Boolean)
        btnReload.Enabled = k_on
        btnApply.Enabled = k_on
        btnVerify.Enabled = k_on
        btnDbs.Enabled = k_on
        btnRows.Enabled = k_on
        btnRemove.Enabled = k_on AndAlso _context IsNot Nothing AndAlso Not _context.IsAll
    End Sub

End Class
