Option Strict On
Imports System.Globalization
Imports System.Text
Imports System.Text.RegularExpressions

''' <summary>
''' The «Interogări pe baze» page (SLICE-ME23-01): a text with one or more statements run on several databases at once. A text of plain reads (SELECT, WITH, SHOW,
''' DESCRIBE, EXPLAIN) runs at once, read only. Anything else (SLICE-ME23-08; only DELETE / ALTER before) is a script: it runs as typed, after a confirmation
''' that names the statements and the databases and warns about the dangerous ones, and every such run is written in
''' <c>Logs\interogari_baze.log</c> (<see cref="MultiQueryLog"/>) before it is sent.
''' The databases are the ones ticked in the main tree on the left (the tree shows tick boxes only while this page is open; «TOATE BAZELE» ticked = every unit database),
''' else the database chosen there, else (SLICE-ME23-07) AVACONT_COMUN when «TOATE BAZELE» is chosen and nothing is ticked. The whole batch (every statement on every database) goes to the server in ONE call, <c>query-run-many</c>.
'''
''' <para>Layout: the text and, on its right, the tables of AVACONT_SURSA with their columns (<c>MariaDB_Schema\AVACONT_SURSA.sql</c>; columns are dragged over the text);
''' under them the databases of the answer (with «TOATE» as root), the statements (a bar, only when there is more than one) and the rows. Rows are grouped by database
''' ONLY while «TOATE» is chosen in the tree of the answer; with one database chosen there is no grouping.</para>
''' This file: the page and the run. What a script answers: <c>MultiQueryView.Script.vb</c>. The answers: <c>MultiQueryView.Results.vb</c>; the tree of SURSA and the drag: <c>MultiQueryView.Source.vb</c>.
''' </summary>
Public Class MultiQueryView
    Implements IAdminView

    Private Const AllKey As String = "*ALL*"
    Private Const DbTagPrefix As String = "db|"
    Private Const StatementPrefix As String = "q"

    Private _context As AdminContext
    Private _running As Boolean
    Private _filling As Boolean
    ''' <summary>True when the first entry of the bar is the summary of a script («Execuție»), not a statement.</summary>
    Private _summaryShown As Boolean
    ''' <summary>The entries of the bar: the text each one stands for and its caption.</summary>
    Private _statements As New List(Of String)()
    Private _captions As New List(Of String)()
    Private ReadOnly _results As New List(Of MultiQueryResult)()
    Private _shownStatement As Integer
    ''' <summary>The database chosen in the tree of the answer; empty = «TOATE».</summary>
    Private _shownDb As String = String.Empty
    Private p_prepareCatalogSql As Func(Of String, IReadOnlyList(Of String), String)
    Private p_catalogEditable As Boolean
    Private p_catalogLocked As Boolean
    ''' <summary>SLICE-ME23-18: the query on screen may be run and checked but not edited (its result is read by position in the Python code).</summary>
    Private p_catalogFrozen As Boolean
    ''' <summary>SLICE-ME23-13: <see cref="CanRunNow"/> changed; the window updates the ribbon buttons «Rulează» / «Verifică SQL».</summary>
    Friend Event CommandStateChanged()
    Friend Event CatalogSqlChanged()
    Friend Event CatalogBusyChanged(p_busy As Boolean)

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub Attach(k_context As AdminContext) Implements IAdminView.Attach
        _context = k_context
    End Sub

    Public Async Function ActivatedAsync() As Task Implements IAdminView.ActivatedAsync
        If p_prepareCatalogSql Is Nothing Then Await LoadSourceTreeAsync()
    End Function

    Public Sub SelectionChanged() Implements IAdminView.SelectionChanged
        ' The target databases are read from the main tree at every run: nothing on the page follows the selection.
    End Sub

    Friend Sub UseApplicationCatalog(p_prepare As Func(Of String, IReadOnlyList(Of String), String))
        p_prepareCatalogSql = p_prepare
        splitTop.Panel2Collapsed = True
        tlyMain.Padding = New Padding(0, 0, 0, tlyMain.Padding.Bottom)
        SetButtons()
    End Sub

    Friend ReadOnly Property p_catalogBusy As Boolean
        Get
            Return _running
        End Get
    End Property

    Friend ReadOnly Property p_catalogText As String
        Get
            Return txtSql.Text
        End Get
    End Property

    Friend Sub LockCatalogEditor(p_locked As Boolean)
        p_catalogLocked = p_locked
        SetButtons()
    End Sub

    Friend Sub EditCatalogSql(p_sql As String, p_editable As Boolean, Optional k_frozen As Boolean = False)
        p_catalogEditable = p_editable
        p_catalogFrozen = k_frozen
        txtSql.Text = p_sql
        _results.Clear()
        _statements.Clear()
        _captions.Clear()
        _shownDb = String.Empty
        _shownStatement = 0
        _summaryShown = False
        ShowEmpty()
        lblState.Text = String.Empty
        SetButtons()
    End Sub

    Private Sub SqlTextChanged(p_sender As Object, p_event As EventArgs) Handles txtSql.TextChanged
        If p_prepareCatalogSql IsNot Nothing Then RaiseEvent CatalogSqlChanged()
    End Sub

    ' ------------------------------------------------------------------
    ' The databases to run on
    ' ------------------------------------------------------------------

    ''' <summary>
    ''' The ticked databases (never AVACONT_COMUN: it has no box of its own); none ticked: the database chosen in the main tree; «TOATE BAZELE» chosen: AVACONT_COMUN
    ''' (SLICE-ME23-07); a user (no database) chosen: none, so a run never covers more than the operator pointed at.
    ''' </summary>
    Private Function TargetDatabases() As List(Of String)
        Dim k_known As List(Of String) = _context.Databases.Select(Function(k_db) k_db.Db).ToList()
        If p_prepareCatalogSql Is Nothing AndAlso _context.CheckedDatabases.Count > 0 Then
            Return k_known.Where(Function(k_db) _context.CheckedDatabases.Contains(k_db, StringComparer.OrdinalIgnoreCase)).ToList()
        End If
        If _context.SelectedDb <> String.Empty Then
            Return k_known.Where(Function(k_db) String.Equals(k_db, _context.SelectedDb, StringComparison.OrdinalIgnoreCase)).ToList()
        End If
        If _context.SelectedAccount = String.Empty Then Return New List(Of String) From {AdminContext.CommonDatabase}
        Return New List(Of String)()
    End Function

    ' ------------------------------------------------------------------
    ' The run
    ' ------------------------------------------------------------------

    ''' <summary>SLICE-ME23-13: true when «Rulează» / «Verifică SQL» may be pressed (nothing runs; on the page PYTHON also an entry is chosen and not locked).</summary>
    Friend ReadOnly Property CanRunNow As Boolean
        Get
            Return Not _running AndAlso (p_prepareCatalogSql Is Nothing OrElse (p_catalogEditable AndAlso Not p_catalogLocked))
        End Get
    End Property

    ''' <summary>The ribbon button «Rulează».</summary>
    Friend Async Sub RunCommand()
        Try
            If CanRunNow Then Await RunAsync(String.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.RunCommand", ex)
        End Try
    End Sub

    ''' <summary>The ribbon button «EXPLAIN» (SLICE-ME23-23): the plan of every query of the text, nothing is read from the tables.</summary>
    Friend Async Sub ExplainCommand()
        Try
            If CanRunNow Then Await RunAsync("EXPLAIN")
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.ExplainCommand", ex)
        End Try
    End Sub

    ''' <summary>The ribbon button «ANALYZE» (SLICE-ME23-23): runs every query of the text and answers with the plan and the real figures (rows read, time).</summary>
    Friend Async Sub AnalyzeCommand()
        Try
            If CanRunNow Then Await RunAsync("ANALYZE")
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.AnalyzeCommand", ex)
        End Try
    End Sub

    ''' <summary>
    ''' SLICE-ME23-23: puts «EXPLAIN» / «ANALYZE» in front of every statement. Only a plain SELECT / WITH takes it: for anything else the operator is told which statement
    ''' and nothing runs. Nothing (after the message) when a statement is refused.
    ''' </summary>
    Private Shared Function WithPlanPrefix(k_statements As List(Of String), k_prefix As String) As List(Of String)
        Dim k_result As New List(Of String)(k_statements.Count)
        For k_i As Integer = 0 To k_statements.Count - 1
            If Not SqlSplitter.IsQuery(k_statements(k_i)) Then
                KBotMessage.Show(k_prefix & " se aplică doar unei interogări SELECT sau WITH, fără INTO. Instrucțiunea " & (k_i + 1).ToString(CultureInfo.InvariantCulture) &
                                 " este altceva.", "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return Nothing
            End If
            k_result.Add(k_prefix & " " & k_statements(k_i).TrimStart())
        Next
        Return k_result
    End Function

    ''' <summary>The ribbon button «Verifică SQL».</summary>
    Friend Async Sub CheckCommand()
        Try
            If CanRunNow Then Await CheckSqlAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("MultiQueryView.CheckCommand", ex)
        End Try
    End Sub

    ''' <summary>The database the check runs on: the only target; with several, the one chosen in the tree when it is among them; else none (the operator is told).</summary>
    Private Function CheckDatabase() As String
        Dim k_targets As List(Of String) = TargetDatabases()
        If k_targets.Count = 1 Then Return k_targets(0)
        If k_targets.Count > 1 AndAlso _context.SelectedDb <> String.Empty Then
            For Each k_db As String In k_targets
                If String.Equals(k_db, _context.SelectedDb, StringComparison.OrdinalIgnoreCase) Then Return k_db
            Next
        End If
        KBotMessage.Show("Verificarea se face pe o singură bază. Alegeți una în arborele din stânga sau bifați doar una.", "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Return String.Empty
    End Function

    ''' <summary>
    ''' «Verifică SQL»: every statement is prepared on ONE database (nothing runs). The problems are listed with the number of the statement; after the message the cursor goes to the first
    ''' statement with a problem, if the text is still the one that was checked.
    ''' </summary>
    Private Async Function CheckSqlAsync() As Task
        If _running Then Return
        Dim k_snapshot As String = txtSql.Text
        Dim k_db As String = Nothing
        If p_prepareCatalogSql IsNot Nothing Then
            k_db = CheckDatabase()
            If k_db.Length = 0 Then Return
            k_snapshot = p_prepareCatalogSql(k_snapshot, New String() {k_db})
            If k_snapshot Is Nothing Then Return
        End If
        Dim k_spans As List(Of SqlStatementSpan) = SqlSplitter.SplitWithSpans(k_snapshot)
        If k_spans.Count = 0 Then
            KBotMessage.Show("Scrieți cel puțin o interogare.", "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If k_db Is Nothing Then k_db = CheckDatabase()
        If k_db.Length = 0 Then Return
        Dim k_result As SqlCheckResult = Nothing
        _running = True
        SetButtons()
        lblState.Text = "Se verifică pe " & k_db & "..."
        Try
            Await UiRun.Guard("MultiQueryView.CheckSqlAsync", _context,
                Async Function()
                    k_result = Await MultiQueryRunner.CheckAsync(_context.Client, k_db, k_spans.Select(Function(k_span) k_span.Text).ToList())
                End Function)
        Finally
            _running = False
            SetButtons()
        End Try
        If k_result Is Nothing Then
            lblState.Text = "Verificarea nu s-a putut face (serverul nu a răspuns sau nu are încă verbul «query-check»)."
            Return
        End If
        ShowCheck(k_result, k_spans, k_snapshot)
    End Function

    Private Sub ShowCheck(k_result As SqlCheckResult, k_spans As List(Of SqlStatementSpan), k_snapshot As String)
        Dim k_unchecked As String = If(k_result.Unchecked.Count = 0, String.Empty, "; " & k_result.Unchecked.Count.ToString(CultureInfo.InvariantCulture) & " nu se pot verifica (serverul nu le poate pregăti)")
        If k_result.Diagnostics.Count = 0 Then
            lblState.Text = "Verificate " & k_result.Count.ToString(CultureInfo.InvariantCulture) & If(k_result.Count = 1, " instrucțiune", " instrucțiuni") & " pe " & k_result.Db & ": fără probleme" & k_unchecked & "."
            Return
        End If
        lblState.Text = "Verificare pe " & k_result.Db & ": " & k_result.Diagnostics.Count.ToString(CultureInfo.InvariantCulture) & " probleme" & k_unchecked & "."
        Dim k_message As New StringBuilder()
        k_message.AppendLine("Pe baza " & k_result.Db & " (nu s-a rulat nimic):")
        If k_spans.Any(Function(k_span) Not SqlSplitter.IsPlainRead(k_span.Text)) Then
            k_message.AppendLine("Atenție: un tabel sau o coloană creată mai sus în același script apare aici ca lipsă.")
        End If
        For Each k_item As SqlCheckDiagnostic In k_result.Diagnostics
            k_message.AppendLine("• Instrucțiunea " & (k_item.Statement + 1).ToString(CultureInfo.InvariantCulture) & " (" & KindText(k_item.Kind) & "): " & k_item.Message)
        Next
        KBotMessage.Show(k_message.ToString().TrimEnd(), "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        ' The cursor goes to the first statement with a problem only when the text is still the one that was checked.
        Dim k_first As Integer = k_result.Diagnostics.Min(Function(k_d) k_d.Statement)
        If String.Equals(txtSql.Text, k_snapshot, StringComparison.Ordinal) AndAlso k_first >= 0 AndAlso k_first < k_spans.Count Then
            txtSql.Focus()
            txtSql.Select(k_spans(k_first).Start, k_spans(k_first).Length)
            txtSql.ScrollToCaret()
        End If
    End Sub

    Private Shared Function KindText(k_kind As String) As String
        Select Case k_kind
            Case "rule" : Return "regulă"
            Case "syntax" : Return "sintaxă"
            Case "schema" : Return "schemă"
            Case Else : Return "server"
        End Select
    End Function

    ''' <param name="k_planPrefix">Empty = run the text as typed; «EXPLAIN» or «ANALYZE» (SLICE-ME23-23) = run the plan of each query instead.</param>
    Private Async Function RunAsync(k_planPrefix As String) As Task
        If _running Then Return
        Dim k_dbs As List(Of String) = TargetDatabases()
        Dim p_runText As String = txtSql.Text
        If p_prepareCatalogSql IsNot Nothing AndAlso k_dbs.Count > 0 Then
            p_runText = p_prepareCatalogSql(p_runText, k_dbs)
            If p_runText Is Nothing Then Return
        End If
        Dim k_statements As List(Of String) = SqlSplitter.Split(p_runText)
        If k_statements.Count = 0 Then
            KBotMessage.Show("Scrieți cel puțin o interogare.", "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If k_planPrefix.Length > 0 Then
            k_statements = WithPlanPrefix(k_statements, k_planPrefix)
            If k_statements Is Nothing Then Return
        End If
        For k_i As Integer = 0 To k_statements.Count - 1
            Dim k_refusal As String = SqlSplitter.Refusal(k_statements(k_i))
            If k_refusal.Length > 0 Then
                KBotMessage.Show("Instrucțiunea " & (k_i + 1).ToString(CultureInfo.InvariantCulture) & ": " & k_refusal, "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
        Next
        If k_dbs.Count = 0 Then
            KBotMessage.Show(If(p_prepareCatalogSql Is Nothing,
                "Alegeți în arborele din stânga o bază de date sau «TOATE BAZELE», sau bifați bazele.",
                "Alegeți o bază în arborele din stânga."), "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ' Anything but plain reads: the whole text is a script (it runs as typed, database by database).
        Dim k_script As Boolean = k_statements.Any(Function(k_one) Not SqlSplitter.IsPlainRead(k_one))

        Dim k_runId As String = String.Empty
        If k_script Then
            If Not UiRun.Confirm(ScriptQuestion(k_statements, k_dbs), "Interogări pe baze") Then
                MultiQueryLog.Declined(k_dbs, k_statements)
                Return
            End If
            k_runId = MultiQueryLog.BeginRun(k_dbs, k_statements)
            If k_runId.Length = 0 Then
                KBotMessage.Show("Jurnalul local nu se poate scrie (" & LogFileHint() & "). Nu s-a rulat nimic: o scriere care nu se poate urmări nu se face.",
                                 "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        _results.Clear()
        _summaryShown = False
        _statements = k_statements
        _captions = Enumerable.Range(0, k_statements.Count).Select(Function(k_i) StatementCaption(k_i)).ToList()
        _shownStatement = 0
        _shownDb = String.Empty
        ShowEmpty()
        _running = True
        SetButtons()
        lblState.Text = If(k_script, "Se execută ", "Se rulează ") & CountText(k_statements.Count, k_script) & " pe " &
                        k_dbs.Count.ToString(CultureInfo.InvariantCulture) & " baze, într-un singur apel către server..."
        Try
            Await UiRun.Guard("MultiQueryView.RunAsync", _context,
                Async Function()
                    Try
                        If k_script Then
                            Await MultiQueryRunner.ExecAsync(_context.Client, k_dbs, k_statements, _results)
                        Else
                            Await MultiQueryRunner.RunAsync(_context.Client, k_dbs, k_statements, _results)
                        End If
                    Catch ex As Exception
                        If k_runId.Length > 0 Then MultiQueryLog.CallFailed(k_runId, ex.Message)
                        Throw
                    End Try
                End Function)
        Finally
            _running = False
            SetButtons()
        End Try
        If k_runId.Length > 0 AndAlso _results.Count > 0 Then MultiQueryLog.Answer(k_runId, _results)
        ShowAll(k_dbs.Count, k_script, k_statements)
    End Function

    Private Shared Function CountText(k_count As Integer, k_script As Boolean) As String
        Dim k_word As String
        If k_script Then
            k_word = If(k_count = 1, " instrucțiune", " instrucțiuni")
        Else
            k_word = If(k_count = 1, " interogare", " interogări")
        End If
        Return k_count.ToString(CultureInfo.InvariantCulture) & k_word
    End Function

    Private Shared Function LogFileHint() As String
        Return IO.Path.Combine("Logs", "interogari_baze.log")
    End Function

    ''' <summary>The question before a script: what runs, on how many databases, what is dangerous in it. The statement texts are cut for the box.</summary>
    Private Shared Function ScriptQuestion(k_statements As IReadOnlyList(Of String), k_dbs As IReadOnlyList(Of String)) As String
        Dim k_text As New StringBuilder()
        k_text.Append("Scriptul poate modifica bazele: ").Append(CountText(k_statements.Count, True))
        k_text.Append(" pe ").Append(k_dbs.Count.ToString(CultureInfo.InvariantCulture)).Append(If(k_dbs.Count = 1, " bază.", " baze.")).AppendLine()
        k_text.AppendLine()
        For k_i As Integer = 0 To Math.Min(k_statements.Count, 6) - 1
            Dim k_one As String = Regex.Replace(k_statements(k_i), "\s+", " ").Trim()
            If k_one.Length > 160 Then k_one = k_one.Substring(0, 160) & " ..."
            k_text.Append((k_i + 1).ToString(CultureInfo.InvariantCulture)).Append(". ").AppendLine(k_one)
        Next
        If k_statements.Count > 6 Then k_text.AppendLine("... și încă " & (k_statements.Count - 6).ToString(CultureInfo.InvariantCulture) & ".")
        AppendWarning(k_text, k_statements, AddressOf SqlSplitter.IsWithoutWhere, "DELETE / UPDATE fără WHERE (atinge TOATE rândurile)")
        AppendWarning(k_text, k_statements, AddressOf SqlSplitter.IsDropping, "DROP / TRUNCATE (șterge structură sau tot conținutul)")
        If k_dbs.Contains(AdminContext.CommonDatabase) Then
            k_text.AppendLine().AppendLine("ATENȚIE: rulează pe " & AdminContext.CommonDatabase & ", baza folosită de toate unitățile.")
        Else
            AppendWarning(k_text, k_statements, AddressOf SqlSplitter.NamesSharedSchema, "numesc AVACONT_COMUN / AVACONT_SURSA (și rulează câte o dată pentru FIECARE bază aleasă)")
        End If
        k_text.AppendLine().Append("Baze: ").Append(String.Join(", ", k_dbs.Take(10)))
        If k_dbs.Count > 10 Then k_text.Append(" ... și încă ").Append((k_dbs.Count - 10).ToString(CultureInfo.InvariantCulture))
        k_text.AppendLine().AppendLine()
        k_text.AppendLine("Ce se modifică nu se poate anula din program. Ce se rulează și pe ce bază rămâne în Logs\interogari_baze.log.")
        k_text.Append("Continuați?")
        Return k_text.ToString()
    End Function

    ''' <summary>One warning line with the numbers of the statements the test finds; nothing when it finds none.</summary>
    Private Shared Sub AppendWarning(k_text As StringBuilder, k_statements As IReadOnlyList(Of String), k_test As Func(Of String, Boolean), k_what As String)
        Dim k_found As New List(Of String)()
        For k_i As Integer = 0 To k_statements.Count - 1
            If k_test(k_statements(k_i)) Then k_found.Add((k_i + 1).ToString(CultureInfo.InvariantCulture))
        Next
        If k_found.Count = 0 Then Return
        Dim k_numbers As String = String.Join(", ", k_found.Take(12)) & If(k_found.Count > 12, " ...", String.Empty)
        k_text.AppendLine().AppendLine("ATENȚIE, instrucțiunile " & k_numbers & ": " & k_what & ".")
    End Sub

    Private Sub SetButtons()
        If p_prepareCatalogSql IsNot Nothing Then
            txtSql.ReadOnly = Not CanRunNow OrElse p_catalogFrozen
            RaiseEvent CatalogBusyChanged(_running)
        End If
        RaiseEvent CommandStateChanged()
    End Sub

    ''' <summary>After the run: the bar, the tree of the answer and the grid; the line of state; a message when some database refused or something needs saying.</summary>
    Private Sub ShowAll(k_dbCount As Integer, k_script As Boolean, k_all As IReadOnlyList(Of String))
        Dim k_errors As List(Of MultiQueryResult) = _results.Where(Function(k_r) k_r.ErrorText.Length > 0).ToList()
        Dim k_notes As List(Of MultiQueryResult) = _results.Where(Function(k_r) k_r.Note.Length > 0).ToList()
        Dim k_rows As Long = _results.Where(Function(k_r) Not k_script OrElse k_r.ReturnedRows).Sum(Function(k_r) CLng(k_r.RowCount))
        Dim k_affected As Long = If(k_script, _results.Sum(Function(k_r) k_r.AffectedRows), 0L)
        Dim k_cut As Integer = _results.Where(Function(k_r) k_r.IsCut).Count()
        If k_script Then BuildScriptViews(k_all)
        FillStatements()
        ShowStatement(0)
        Dim k_text As New StringBuilder()
        k_text.Append(If(k_script, "Executat pe ", "Rulat pe ")).Append(k_dbCount.ToString(CultureInfo.InvariantCulture)).Append(" baze, ")
        k_text.Append(CountText(k_all.Count, k_script)).Append(": ")
        If k_script Then k_text.Append(k_affected.ToString("N0", CultureInfo.CurrentCulture)).Append(" rânduri afectate, ")
        k_text.Append(k_rows.ToString("N0", CultureInfo.CurrentCulture)).Append(If(k_script, " rânduri întoarse", " rânduri"))
        If k_errors.Count > 0 Then k_text.Append(", ").Append(k_errors.Count.ToString(CultureInfo.InvariantCulture)).Append(" cu eroare")
        If k_cut > 0 Then k_text.Append(", ").Append(k_cut.ToString(CultureInfo.InvariantCulture)).Append(" rezultate tăiate (cel mult ").
                                 Append(MultiQueryRunner.RowLimit.ToString("N0", CultureInfo.CurrentCulture)).Append(" de rânduri fiecare)")
        k_text.Append(".")
        lblState.Text = k_text.ToString()
        _context.Say(lblState.Text)
        If k_errors.Count = 0 AndAlso k_notes.Count = 0 Then Return
        Dim k_message As New StringBuilder()
        If k_errors.Count > 0 Then
            k_message.AppendLine(If(k_script, "Serverul a refuzat sau a sărit ", "Serverul a refuzat interogarea pe ") & k_errors.Count.ToString(CultureInfo.InvariantCulture) & " rezultate:")
            AppendResultLines(k_message, k_errors, Function(k_r) k_r.ErrorText)
        End If
        AppendResultLines(k_message, k_notes, Function(k_r) k_r.Note)
        KBotMessage.Show(k_message.ToString().TrimEnd(), "Interogări pe baze", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ''' <summary>At most eight lines «database (statement n): text».</summary>
    Private Shared Sub AppendResultLines(k_message As StringBuilder, k_items As IReadOnlyList(Of MultiQueryResult), k_what As Func(Of MultiQueryResult, String))
        For Each k_item As MultiQueryResult In k_items.Take(8)
            k_message.AppendLine("• " & k_item.Db & " (instrucțiunea " & (k_item.Statement + 1).ToString(CultureInfo.InvariantCulture) & "): " & k_what(k_item))
        Next
        If k_items.Count > 8 Then k_message.AppendLine("... și încă " & (k_items.Count - 8).ToString(CultureInfo.InvariantCulture) & ".")
    End Sub

End Class
