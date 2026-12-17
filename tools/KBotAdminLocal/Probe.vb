Option Strict On
Imports System.Collections
Imports System.Diagnostics
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Reflection
Imports System.Runtime.InteropServices

''' <summary>
''' Drives the page «SQL aplicatii» of the LOCAL test copy without anybody at the keyboard (copied into the copy by make.ps1, never
''' part of KBotAdmin). The window is kept off screen; every step saves a picture and a line of log under run\probe-out.
''' Start: KBotAdminLocal.exe --probe
''' </summary>
Friend Module Probe

    <DllImport("user32.dll")>
    Private Function PrintWindow(k_hwnd As IntPtr, k_hdc As IntPtr, k_flags As UInteger) As Boolean
    End Function

    Private Const Database As String = "000_DEMO"
    ' a read query with one label and no bound values, and one with the row lock label and two bound values
    Private Const EntryNoValues As String = "sql-c9509f50f25762992246f54c"
    Private Const EntryRowLock As String = "sql-a19960d7f3484d72804d82e2"
    ' two values: a subunit picked from a list and a year typed
    Private Const EntrySelector As String = "sql-97ace1011269351ab4185748"

    Private ReadOnly _replacements As New Dictionary(Of String, String)(StringComparer.Ordinal)
    Private ReadOnly _ticks As New Dictionary(Of Form, Integer)()
    Private _out As String = String.Empty
    Private _log As StreamWriter
    Private _step As String = "start"
    Private _host As Form

    Friend Sub Run()
        _out = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "probe-out"))
        Directory.CreateDirectory(_out)
        _log = New StreamWriter(Path.Combine(_out, "probe.log"), False) With {.AutoFlush = True}
        _host = New Form With {.Text = "KBotAdmin probe", .StartPosition = FormStartPosition.Manual, .Location = New Point(-6000, 0),
                               .Size = New Size(1500, 900), .ShowInTaskbar = False}
        Dim k_timer As New System.Windows.Forms.Timer With {.Interval = 700}
        AddHandler k_timer.Tick, Sub(k_sender As Object, e As EventArgs) WatchDialogs()
        AddHandler _host.Shown, Async Sub(k_sender As Object, e As EventArgs)
                                    Try
                                        k_timer.Start()
                                        Await ScenarioAsync()
                                        Note("END")
                                    Catch ex As Exception
                                        Note("FAILED at " & _step & ": " & ex.ToString())
                                        Environment.ExitCode = 1
                                    Finally
                                        k_timer.Stop()
                                        _host.Close()
                                    End Try
                                End Sub
        Application.Run(_host)
        _log.Dispose()
    End Sub

    Private Async Function ScenarioAsync() As Task
        _step = "1-connect"
        Dim k_settings As AdminSettings = AdminSettingsStore.Load()
        Note("server: " & k_settings.User & "@" & k_settings.Host & ":" & k_settings.Port.ToString())
        If k_settings.Host <> "127.0.0.1" Then Throw New InvalidOperationException("The probe runs only against 127.0.0.1.")
        Using k_client As New AdminClient(k_settings)
            Await k_client.ConnectAsync()
            Dim k_context As New AdminContext(k_client)
            AddHandler k_context.StatusChanged, Sub(k_status As String) Note("status: " & k_status)
            k_context.Databases = (Await k_client.CallAsync(Of DatabasesResult)("databases", "--no-stats")).Databases
            k_context.SelectedDb = Database
            Note("databases: " & k_context.Databases.Count.ToString() & ", chosen " & Database)

            Dim k_view As New ApplicationSqlView With {.Dock = DockStyle.Fill}
            _host.Controls.Add(k_view)
            k_view.Attach(k_context)
            Await k_view.ActivatedAsync()
            Await SettleAsync(k_view)
            Shot(_host, "1-catalog")

            If Environment.GetCommandLineArgs().Contains("--tree") Then
                _step = "tree"
                Await TreeAsync(k_view)
                Return
            End If

            _step = "2-run-no-values"
            SelectEntry(k_view, EntryNoValues)
            _replacements.Clear()
            _replacements("{{FARA_PROIECTE}}") = "IdClsf > 0"
            k_view.RunCommand()
            Await SettleAsync(k_view)
            Shot(_host, "2-result")

            _step = "3-run-row-lock"
            SelectEntry(k_view, EntryRowLock)
            _replacements.Clear()
            _replacements("{{FOR_UPDATE}}") = ""
            k_view.RunCommand()
            Await SettleAsync(k_view)
            Shot(_host, "3-result")

            _step = "3b-run-selector-and-year"
            SelectEntry(k_view, EntrySelector)
            _replacements.Clear()
            k_view.RunCommand()
            Await SettleAsync(k_view)
            Shot(_host, "3b-result")

            _step = "3c-date"
            SelectEntry(k_view, "sql-ac31d77085f98d7b13ede2b8")
            _replacements.Clear()
            k_view.RunCommand()
            Await SettleAsync(k_view)
            Shot(_host, "3c-result")

            For Each k_id As String In Extra()
                _step = "5-" & k_id.Substring(4, 6)
                SelectEntry(k_view, k_id)
                _replacements.Clear()
                k_view.RunCommand()
                Await SettleAsync(k_view)
                Shot(_host, _step & "-result")
            Next

            _step = "4-apply-local"
            SelectEntry(k_view, EntryNoValues)
            Dim k_editor As Object = Member(Member(k_view, "p_executor"), "txtSql")
            Dim k_text As String = CStr(Member(k_editor, "Text"))
            SetMember(k_editor, "Text", k_text.Replace("ORDER BY SS, Clsf", "ORDER BY SS DESC, Clsf"))
            Await SettleAsync(k_view)
            Note("can show the difference: " & k_view.CanShowDiff.ToString())
            k_view.ShowDiffCommand()
            Await SettleAsync(k_view)
            Shot(_host, "4-applied")
            Note("editor after apply: " & CStr(Member(k_editor, "Text")))
        End Using
    End Function

    ''' <summary>--probe --tree: opens e-Factura down to primite_ke (by the same code a click runs) and writes the rows it finds.</summary>
    Private Async Function TreeAsync(k_view As ApplicationSqlView) As Task
        Dim k_nodes = DirectCast(Member(k_view, "p_firstNodes"), Dictionary(Of String, AdvancedTreeControl.TreeItem))
        Dim k_all As New HashSet(Of AdvancedTreeControl.TreeItem)()
        For Each k_node As AdvancedTreeControl.TreeItem In k_nodes.Values
            Dim k_up As AdvancedTreeControl.TreeItem = k_node
            While k_up IsNot Nothing AndAlso k_all.Add(k_up)
                k_up = k_up.Parent
            End While
        Next
        Note("catalog entries: " & DirectCast(Member(k_view, "p_entries"), ICollection).Count.ToString() & ", with a row: " & k_nodes.Count.ToString())
        For Each k_app As AdvancedTreeControl.TreeItem In k_all.Where(Function(k_n) k_n.Parent Is Nothing).OrderBy(Function(k_n) k_n.Caption)
            Note("APP " & k_app.Caption)
            WriteRows(k_app, 1, If(k_app.Caption = "e-Factura", 9, 1))
        Next
        Dim k_efactura = k_all.First(Function(k_n) k_n.Parent Is Nothing AndAlso k_n.Caption = "e-Factura")
        Dim k_primite = k_efactura.Children.First(Function(k_n) k_n.Caption = "primite")
        Dim k_ke = k_primite.Children.First(Function(k_n) k_n.Caption = "ke")
        k_efactura.Expanded = True
        k_primite.Expanded = True
        GetType(ApplicationSqlView).GetMethod("OpenFileNode", BindingFlags.Instance Or BindingFlags.NonPublic).Invoke(k_view, New Object() {k_ke})
        Await Task.Delay(500)
        Note("ke open after the click code: " & k_ke.Expanded.ToString())
        For Each k_child As AdvancedTreeControl.TreeItem In k_ke.Children
            If k_child.Caption = "_cond_h" OrElse k_child.Caption = "_cote" OrElse k_child.Caption = "angajamente" Then k_child.Expanded = True
        Next
        DirectCast(Member(k_view, "p_tree"), Control).Invalidate()
        Await Task.Delay(800)
        Shot(_host, "5-tree")

        ' the click itself, on a file with files under it, then on one of its queries
        Dim k_click As MethodInfo = GetType(ApplicationSqlView).GetMethod("TreeClicked", BindingFlags.Instance Or BindingFlags.NonPublic)
        Dim k_left As New MouseEventArgs(MouseButtons.Left, 1, 0, 0, 0)
        Dim k_executor As Object = Member(k_view, "p_executor")
        Dim k_editor As Object = Member(k_executor, "txtSql")
        k_click.Invoke(k_view, New Object() {k_ke, k_left})
        Await Task.Delay(1500)
        Dim k_text As String = CStr(Member(k_editor, "Text"))
        Note("file clicked: " & k_text.Length.ToString() & " characters, read only " & CStr(Member(k_editor, "ReadOnly").ToString()) &
             ", run allowed " & Member(k_executor, "CanRunNow").ToString())
        Note(k_text.Substring(0, Math.Min(700, k_text.Length)))
        Shot(_host, "6-file-sql")
        Dim k_query As AdvancedTreeControl.TreeItem = k_ke.Children.First(Function(k_n) k_n.Caption = "_cote").Children(0)
        k_click.Invoke(k_view, New Object() {k_query, k_left})
        Await Task.Delay(500)
        Note("query clicked after it: read only " & Member(k_editor, "ReadOnly").ToString() & ", run allowed " & Member(k_executor, "CanRunNow").ToString())
        Note(CStr(Member(k_editor, "Text")))
        Dim k_clock As Stopwatch = Stopwatch.StartNew()
        Dim k_biggest = DirectCast(Member(k_view, "_fileNodes"), IDictionary).Keys.Cast(Of AdvancedTreeControl.TreeItem)().
            OrderByDescending(Function(k_n) CStr(k_n.Tag).EndsWith("/forexe/ddf_edit.py", StringComparison.Ordinal)).First()
        k_click.Invoke(k_view, New Object() {k_biggest, k_left})
        Note("biggest file " & k_biggest.Caption & ": " & CStr(Member(k_editor, "Text")).Length.ToString() & " characters in " & k_clock.ElapsedMilliseconds.ToString() & " ms")
    End Function

    Private Sub WriteRows(k_node As AdvancedTreeControl.TreeItem, k_depth As Integer, k_limit As Integer)
        If k_depth > k_limit Then Return
        For Each k_child As AdvancedTreeControl.TreeItem In k_node.Children
            Note(New String(" "c, k_depth * 3) & k_child.Caption & If(k_child.Bold, "  [bold]", "") & If(k_child.Italic, "  [italic]", ""))
            WriteRows(k_child, k_depth + 1, k_limit)
        Next
    End Sub

    ''' <summary>More queries to try, one id per line in run-probe\probe-ids.txt (none when the file is absent).</summary>
    Private Function Extra() As String()
        Dim k_file As String = Path.Combine(_out, "..", "probe-ids.txt")
        Return If(File.Exists(k_file), File.ReadAllLines(k_file).Where(Function(k_line) k_line.StartsWith("sql-", StringComparison.Ordinal)).ToArray(), Array.Empty(Of String)())
    End Function

    ''' <summary>Waits until nothing runs and no dialog is open.</summary>
    Private Async Function SettleAsync(k_view As ApplicationSqlView) As Task
        Dim k_quiet As Integer = 0
        Dim k_limit As Date = Date.Now.AddSeconds(90)
        While k_quiet < 4
            If Date.Now > k_limit Then Throw New TimeoutException("the page did not settle")
            Await Task.Delay(500)
            Dim k_busy As Boolean = CBool(Member(k_view, "p_loading")) OrElse CBool(Member(Member(k_view, "p_executor"), "_running")) OrElse
                                    Application.OpenForms.Cast(Of Form)().Any(Function(k_form) k_form IsNot _host AndAlso k_form.Visible)
            k_quiet = If(k_busy, 0, k_quiet + 1)
        End While
    End Function

    Private Sub SelectEntry(k_view As ApplicationSqlView, k_id As String)
        Dim k_entries As Dictionary(Of String, ApplicationSqlEntry) = DirectCast(Member(k_view, "p_entries"), Dictionary(Of String, ApplicationSqlEntry))
        Dim k_entry As ApplicationSqlEntry = k_entries(k_id)
        GetType(ApplicationSqlView).GetMethod("SelectEntry", BindingFlags.Instance Or BindingFlags.NonPublic).Invoke(k_view, New Object() {k_entry})
        Note("selected " & k_id & " (" & k_entry.p_source.p_path & ")")
        Note("editor: " & CStr(Member(Member(Member(k_view, "p_executor"), "txtSql"), "Text")))
    End Sub

    ' ------------------------------------------------------------------
    ' Dialogs
    ' ------------------------------------------------------------------

    Private Sub WatchDialogs()
        Try
            For Each k_form As Form In Application.OpenForms.Cast(Of Form)().ToList()
                If k_form Is _host OrElse Not k_form.Visible Then Continue For
                Dim k_seen As Integer
                _ticks.TryGetValue(k_form, k_seen)
                _ticks(k_form) = k_seen + 1
                If k_seen = 3 Then Answer(k_form)   ' lists of choices have had time to load
            Next
        Catch ex As Exception
            Note("dialog: " & ex.ToString())
        End Try
    End Sub

    Private Sub Answer(k_form As Form)
        Dim k_kind As String = k_form.GetType().Name
        Shot(k_form, _step & "-" & k_kind)
        Note("dialog " & k_kind & ": " & k_form.Text)
        Select Case k_kind
            Case "ApplicationSqlReviewForm"
                Dim k_before As String = CStr(Member(Member(k_form, "p_beforeBox"), "Text"))
                Dim k_after As Object = Member(k_form, "p_afterBox")
                Dim k_markers As KBotDataView = DirectCast(Member(k_form, "dgvMarkers"), KBotDataView)
                If k_markers.Visible Then
                    For Each k_marker As KBotDataRow In k_markers.Rows
                        Note("marker " & Convert.ToString(k_marker("marker")) & " -> [" & DirectCast(k_marker.Tag, SqlMarkerInfo).p_value & "] " & Convert.ToString(k_marker("meaning")))
                    Next
                Else
                    Note("left side:" & Environment.NewLine & k_before)
                End If
                Dim k_text As String = CStr(Member(k_after, "Text"))
                If Not CBool(Member(k_after, "ReadOnly")) Then
                    For Each k_pair As KeyValuePair(Of String, String) In _replacements
                        k_text = k_text.Replace(k_pair.Key, k_pair.Value)
                    Next
                    SetMember(k_after, "Text", k_text)
                End If
                Note("right side:" & Environment.NewLine & k_text)
                DirectCast(Member(k_form, "p_accept"), IButtonControl).PerformClick()
            Case "QueryParamsForm"
                If _step = "3c-date" Then
                    Dim k_grid As KBotDataView = DirectCast(Member(k_form, "dgvParams"), KBotDataView)
                    Note("types: " & String.Join(", ", k_grid.Rows.Select(Function(k_row) Convert.ToString(k_row("type")))))
                    Note("edit date opened: " & k_grid.EditCell("value", 0).ToString())
                    Dim k_calendar As MethodInfo = GetType(KBotDataView).GetMethod("ShowDateCalendar", BindingFlags.Instance Or BindingFlags.NonPublic)
                    k_calendar.Invoke(k_grid, Nothing)
                    Application.DoEvents()
                    Dim k_popup As Form = TryCast(Member(k_grid, "_datePopup"), Form)
                    Note("calendar open: " & (k_popup IsNot Nothing).ToString())
                    If k_popup IsNot Nothing Then
                        Shot(k_popup, "3c-calendar")
                        _ticks(k_popup) = 100
                        k_popup.Close()
                    End If
                    Shot(k_form, "3c-editing-date")
                    k_grid.CommitPendingEdit()
                End If
                If _step = "3b-run-selector-and-year" Then
                    ' type the start of a choice into the list cell: it must end up holding the choice, not the text
                    Dim k_list As KBotDataView = DirectCast(Member(k_form, "dgvParams"), KBotDataView)
                    Note("edit list opened: " & k_list.EditCell("value", 0).ToString())
                    Dim k_combo As Object = Member(k_list, "editCombo")
                    Note("choices in the list: " & DirectCast(Member(k_combo, "Items"), ICollection).Count.ToString())
                    SetMember(k_combo, "Text", "isj")
                    Note("committed: " & k_list.CommitPendingEdit().ToString())
                    Dim k_held As Object = k_list.Rows(0)("value")
                    Note("the cell holds: " & k_held.GetType().Name & " «" & k_held.ToString() & "»")
                End If
                Fill(DirectCast(k_form, QueryParamsForm))
                Shot(k_form, _step & "-QueryParamsForm-filled")
                DirectCast(Member(k_form, "btnOk"), IButtonControl).PerformClick()
            Case Else
                Note("message: " & String.Join(" | ", AllControls(k_form).Select(Function(k_control) k_control.Text).Where(Function(k_line) k_line.Length > 0)))
                k_form.DialogResult = DialogResult.Cancel
                k_form.Close()
        End Select
    End Sub

    ''' <summary>Gives every empty value of the parameter grid: the first row of its list, else 2026 for a year, else 1.</summary>
    Private Sub Fill(k_form As QueryParamsForm)
        Dim k_grid As KBotDataView = DirectCast(Member(k_form, "dgvParams"), KBotDataView)
        Dim k_lists As IDictionary = DirectCast(Member(k_form, "p_catalogRows"), IDictionary)
        For k_i As Integer = 0 To k_grid.Rows.Count - 1
            Dim k_row As KBotDataRow = k_grid.Rows(k_i)
            If k_lists.Contains(k_i) Then
                Dim k_items As IList = DirectCast(Member(k_lists(k_i), "p_items"), IList)
                If k_row("value") Is Nothing AndAlso k_items.Count > 0 Then k_row("value") = k_items(0)
            ElseIf Convert.ToString(k_row("type")).StartsWith("date", StringComparison.Ordinal) Then
                k_row("value") = If(k_i = 0, "2026-01-01", "2027-01-01")
            ElseIf Convert.ToString(k_row("value")).Length = 0 Then
                k_row("value") = If(Convert.ToString(k_row("name")).StartsWith("An", StringComparison.OrdinalIgnoreCase), "2026", "1")
            End If
            Note(String.Format("param {0} | {1} | {2} | {3}", k_row("name"), k_row("type"), k_row("value"), k_row("explain")))
        Next
        k_grid.Invalidate()
    End Sub

    Private Function AllControls(k_root As Control) As IEnumerable(Of Control)
        Return k_root.Controls.Cast(Of Control)().SelectMany(Function(k_child) New Control() {k_child}.Concat(AllControls(k_child)))
    End Function

    ' ------------------------------------------------------------------
    ' Helpers
    ' ------------------------------------------------------------------

    ''' <summary>A property or a field, private ones included (designer controls are properties over «_name» fields).</summary>
    Private Function Member(k_target As Object, k_name As String) As Object
        Const k_flags As BindingFlags = BindingFlags.Instance Or BindingFlags.Public Or BindingFlags.NonPublic
        Dim k_type As Type = k_target.GetType()
        While k_type IsNot Nothing
            Dim k_property As PropertyInfo = k_type.GetProperty(k_name, k_flags Or BindingFlags.DeclaredOnly)
            If k_property IsNot Nothing Then Return k_property.GetValue(k_target)
            Dim k_field As FieldInfo = k_type.GetField(k_name, k_flags Or BindingFlags.DeclaredOnly)
            If k_field IsNot Nothing Then Return k_field.GetValue(k_target)
            k_type = k_type.BaseType
        End While
        Throw New MissingMemberException(k_target.GetType().Name, k_name)
    End Function

    Private Sub SetMember(k_target As Object, k_name As String, k_value As Object)
        Dim k_type As Type = k_target.GetType()
        While k_type IsNot Nothing
            Dim k_property As PropertyInfo = k_type.GetProperty(k_name, BindingFlags.Instance Or BindingFlags.Public Or BindingFlags.DeclaredOnly)
            If k_property IsNot Nothing AndAlso k_property.CanWrite Then
                k_property.SetValue(k_target, k_value)
                Return
            End If
            k_type = k_type.BaseType
        End While
        Throw New MissingMemberException(k_target.GetType().Name, k_name)
    End Sub

    Private Sub Shot(k_form As Form, k_name As String)
        Using k_picture As New Bitmap(k_form.Width, k_form.Height, PixelFormat.Format32bppArgb)
            Using k_graphics As Graphics = Graphics.FromImage(k_picture)
                Dim k_hdc As IntPtr = k_graphics.GetHdc()
                PrintWindow(k_form.Handle, k_hdc, 2UI)   ' 2 = the whole content, also of a window off screen
                k_graphics.ReleaseHdc(k_hdc)
            End Using
            k_picture.Save(Path.Combine(_out, k_name & ".png"), ImageFormat.Png)
        End Using
    End Sub

    Private Sub Note(k_text As String)
        _log.WriteLine(Date.Now.ToString("HH:mm:ss") & "  " & k_text)
    End Sub

End Module
