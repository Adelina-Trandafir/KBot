Imports System.Globalization
Imports System.IO
Imports System.Threading.Tasks
Imports KBot.Common

' The registry cale.accdb, the DC, the unit grid and the subunits it describes.
Partial Public Class AvcMigratorForm

    ' Slice ME01-52: the project marks the server holds, and the «Proiect» ticks the operator changed (IdUnitate -> tick).
    Private _projectState As New AvcProjectState()
    Private ReadOnly _projectChoices As New Dictionary(Of Integer, Boolean)()

    ' The operator's tick first, else what the unit table holds, else what the subunit holds.
    Private Function ShownProject(k_idUnitate As Integer) As Boolean
        Dim k_value As Boolean
        If _projectChoices.TryGetValue(k_idUnitate, k_value) Then Return k_value
        If _projectState.Units.TryGetValue(k_idUnitate, k_value) Then Return k_value
        If _projectState.Subunits.TryGetValue(k_idUnitate, k_value) Then Return k_value
        Return False
    End Function

    ' ---- the registry --------------------------------------------------------------------------------------------

    Private Sub BtnRasfoireRegistru_Click(sender As Object, e As EventArgs) Handles btnRasfoireRegistru.Click
        Try
            Using k_dialog As New OpenFileDialog With {
                .Title = "Alegeți registrul AVACONT (cale.accdb)",
                .Filter = "Baze Access (*.accdb;*.mdb)|*.accdb;*.mdb|Toate fișierele (*.*)|*.*",
                .CheckFileExists = True}
                If File.Exists(txtRegistru.Text) Then k_dialog.FileName = txtRegistru.Text
                If k_dialog.ShowDialog(Me) = DialogResult.OK Then txtRegistru.Text = k_dialog.FileName
            End Using
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.BrowseRegistry", "Alegerea fișierului a eșuat.", ex)
        End Try
    End Sub

    Private Sub BtnRasfoireEf_Click(sender As Object, e As EventArgs) Handles btnRasfoireEf.Click
        Try
            Using k_dialog As New OpenFileDialog With {
                .Title = "Alegeți fișierul de facturi primite (ef_2026.accdb)",
                .Filter = "Baze Access (*.accdb;*.mdb)|*.accdb;*.mdb|Toate fișierele (*.*)|*.*",
                .CheckFileExists = True}
                Dim k_current = ResolveEfReceivedFile()
                If File.Exists(k_current) Then k_dialog.FileName = k_current
                If k_dialog.ShowDialog(Me) = DialogResult.OK Then txtEfPrimite.Text = k_dialog.FileName
            End Using
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.BrowseEfReceived", "Alegerea fișierului a eșuat.", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Asks for the Admin password, connects with it and the default host / port / user, and only then reads the registry: the grid
    ''' shows what the DC database already holds as subunits, so the server must be reachable before the units are listed.
    ''' </summary>
    Private Async Sub BtnCitesteRegistru_Click(sender As Object, e As EventArgs) Handles BtnCitesteRegistru.Click
        If _busy Then Return
        Try
            Dim k_path = txtRegistru.Text.Trim
            If Not File.Exists(k_path) Then
                KBotMessage.Show($"Fișierul «{k_path}» nu există.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim k_server = AskServer()
            If k_server Is Nothing Then Return

            SetBusy(True)
            Try
                If Not Await TestServerAsync(k_server) Then Return
                _server = k_server
                ResetRead()

                _units = CaiRegistry.Read(k_path, String.Empty)
                _parents = AvcCaiParents.Read(k_path, String.Empty)
                _settings.RegistryPath = k_path
                SavePreferences()
                Say($"Registrul citit: {_units.Count} unități.")

                Dim k_previous = _settings.Dc
                _fillingDcs = True
                Try
                    cboDc.BeginUpdate()
                    cboDc.Items.Clear()
                    For Each k_dc In CaiRegistry.DistinctDcs(_units)
                        cboDc.Items.Add(k_dc)
                    Next
                    cboDc.EndUpdate()
                    If cboDc.Items.Count = 0 Then
                        KBotMessage.Show("Registrul nu conține niciun DC.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    Dim k_index = cboDc.Items.IndexOf(k_previous)
                    cboDc.SelectedIndex = If(k_index >= 0, k_index, 0)
                Finally
                    _fillingDcs = False
                End Try
                ' The same DC chosen again does not raise SelectedIndexChanged, but the units were re-read.
                ApplyDc()
            Finally
                SetBusy(False)
            End Try
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.ReadRegistry", "Registrul nu a putut fi citit.", ex)
        End Try
    End Sub

    Private Function AskServer() As TargetServer
        Using dialog As New AvcAdminPasswordForm(_settings.User, _settings.Host)
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return Nothing
            Return New TargetServer(New TargetConnection(_settings.Host, CUInt(_settings.Port), _settings.User, dialog.Password))
        End Using
    End Function

    Private Async Function TestServerAsync(p_server As TargetServer) As Task(Of Boolean)
        Say($"Mă conectez la {p_server.Describe()}...")
        Try
            Dim version = Await Task.Run(Function() p_server.TestConnection())
            Say($"Conectat la {p_server.Describe()} (MariaDB {version}).")
            Return True
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.Connect", "Conectarea la server a eșuat. Verificați parola de Admin.", ex)
            Return False
        End Try
    End Function

    Private Sub CboDc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDc.SelectedIndexChanged
        Try
            If _initializing OrElse _fillingDcs Then Return
            ApplyDc()
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.DcChanged", "Schimbarea DC-ului a eșuat.", ex)
        End Try
    End Sub

    ''' <summary>The DC picked (or re-read): its units, its CodFiscal, and the choice remembered for the next launch.</summary>
    Private Sub ApplyDc()
        FillUnitList()
        ShowCodFiscal()
        Dim k_dc = Convert.ToString(cboDc.SelectedItem, CultureInfo.InvariantCulture)
        If k_dc.Length > 0 Then
            _settings.Dc = k_dc
            SavePreferences()
        End If
    End Sub

    ''' <summary>Proposes the CodFiscal of the DC as the old application keeps it in the Windows registry; the operator may correct it.</summary>
    Private Sub ShowCodFiscal()
        Dim k_dc = Convert.ToString(cboDc.SelectedItem, CultureInfo.InvariantCulture)
        txtCodFiscal.Text = CodFiscalRegistry.ForDc(k_dc)
    End Sub

    ''' <summary>
    ''' Fills the unit grid, binding each <see cref="CaiUnit"/> to its row's Tag (the ticks are read back from the Tag, never by
    ''' row index, so a re-ordered grid cannot migrate the wrong unit).
    ''' </summary>
    Private Sub FillUnitList(Optional p_restoring As Boolean = False)
        Dim k_dc = Convert.ToString(cboDc.SelectedItem, CultureInfo.InvariantCulture)
        ResetRead()
        _projectChoices.Clear()
        Dim units As IEnumerable(Of CaiUnit) = CaiRegistry.UnitsOf(_units, k_dc)
        If p_restoring Then
            _projectState = New AvcProjectState()
            _existing.Clear()
            _subunitsKnown = False
            Dim comparer = StringComparer.Create(CultureInfo.GetCultureInfo("ro-RO"), True)
            units = units.OrderBy(Function(p_unit) p_unit.NumeUnitate, comparer)
        Else
            LoadSubunitState(k_dc)
        End If

        dgvUnitati.BeginUpdate()
        Try
            dgvUnitati.ClearRows()
            For Each k_unit In units
                Dim k_row = dgvUnitati.AddRow()
                k_row.Tag = k_unit
                k_row("bifa") = False
                k_row("id") = k_unit.IdUnitate.ToString(CultureInfo.InvariantCulture)
                k_row("nume") = k_unit.NumeUnitate
                k_row("sursa") = k_unit.Sursa
                k_row("proiect") = ShownProject(k_unit.IdUnitate)
                k_row("parinte") = If(_parents.ContainsKey(k_unit.IdUnitate), _parents(k_unit.IdUnitate).ToString(CultureInfo.InvariantCulture), String.Empty)
                k_row("anDate") = k_unit.AnDate

                Dim k_done = PortedSubunit(k_unit)
                If k_done IsNot Nothing Then
                    ShowPorted(k_row, k_done, _parents.GetValueOrDefault(k_unit.IdUnitate))
                Else
                    ' Every unit of a source gets the chapter of that source; a repeat is the operator's to keep or correct.
                    Dim k_capitol = AvcSubunitStore.SuggestedCapitol(k_unit.Sursa)
                    k_row("denumire") = If(String.IsNullOrWhiteSpace(k_unit.AlteDetalii), k_unit.NumeUnitate, k_unit.AlteDetalii.Trim())
                    k_row("capitol") = k_capitol
                    k_row("zec") = "0"
                    k_row("stare") = If(Not _subunitsKnown, "Stare necunoscută", If(k_capitol.Length = 0, "De portat (completați capitolul)", "De portat"))
                End If
            Next
        Finally
            dgvUnitati.EndUpdate()
        End Try
        If k_dc.Length > 0 Then Say($"DC «{k_dc}»: {dgvUnitati.RowCount} unități. Bifați-le pe cele de transferat.")
    End Sub

    ''' <summary>The subunit the server holds for this registry unit, or Nothing when it is not ported (or the server was not read).</summary>
    Private Function PortedSubunit(k_unit As CaiUnit) As AvcSubunit
        Return _existing.FirstOrDefault(Function(k_s) k_s.IdUnitateAccess = k_unit.IdUnitate)
    End Function

    ''' <summary>A ported unit shows the subunit as it is on the server; its denomination, chapter and decimals are no longer editable.</summary>
    Private Shared Sub ShowPorted(k_row As KBot.Controls.KBotDataRow, k_done As AvcSubunit, k_accessParent As Integer)
        k_row("denumire") = k_done.Denumire
        k_row("capitol") = k_done.Capitol
        k_row("zec") = k_done.Zecimale.ToString(CultureInfo.InvariantCulture)
        ' slice ME01-51: the line says when the run still has a parent to give this subunit
        Dim k_state = $"Portată (id {k_done.IdSubunitate.ToString(CultureInfo.InvariantCulture)})"
        If k_accessParent > 0 AndAlso k_done.IdSubunitateParinte = 0 Then k_state &= " - fără părinte, bifați pentru legare"
        k_row("stare") = k_state
    End Sub

    ''' <summary>
    ''' Reads the sectors of the common database and the subunits the DC database holds. A database or table that cannot be read leaves
    ''' the state unknown and is written to the log, not raised: the units are still listed and the operator is told in «Stare».
    ''' </summary>
    Private Sub LoadSubunitState(k_dc As String)
        _existing = New List(Of AvcSubunit)()
        _subunitsKnown = False
        _projectState = New AvcProjectState()
        If _server Is Nothing OrElse k_dc.Length = 0 Then Return
        Try
            Using k_cn = _server.Open(k_dc)
                If Not AvcSql.TableExists(k_cn, k_dc, "TZ_Subunitati") Then
                    AppendLog("ATENȚIE", $"Tabelul TZ_Subunitati lipsește din «{k_dc}»: rulați scriptele sql/AVACONT/Configurari/PlanCont/AV01_04*.sql, apoi «Sincronizare schemă».")
                    Return
                End If
                Dim k_missing = AvcSql.MissingColumns(k_cn, k_dc, "TZ_Subunitati", AvcSubunitStore.LinkColumns)
                If k_missing.Count > 0 Then
                    AppendLog("ATENȚIE", $"«TZ_Subunitati» din «{k_dc}» nu are coloanele: {String.Join(", ", k_missing)} (script AV01_04d).")
                    Return
                End If
                _existing = AvcSubunitStore.List(k_cn)
                _projectState = AvcProjectStore.Read(k_cn, k_dc)
                _subunitsKnown = True
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("AvcMigratorForm.LoadSubunitState", ex)
            AppendLog("ATENȚIE", $"Subunitățile din «{k_dc}» nu au putut fi citite: {ex.Message}")
        End Try
    End Sub

    ''' <summary>A ported unit's denomination, chapter and decimals show normally but cannot be edited.</summary>
    Private Sub DgvUnitati_CellFormatting(sender As Object, e As KBot.Controls.KBotCellFormattingEventArgs) Handles dgvUnitati.CellFormatting
        Try
            If e.Row Is Nothing Then Return
            If e.ColumnKey <> "denumire" AndAlso e.ColumnKey <> "capitol" AndAlso e.ColumnKey <> "zec" Then Return
            Dim k_unit = TryCast(e.Row.Tag, CaiUnit)
            If k_unit IsNot Nothing AndAlso PortedSubunit(k_unit) IsNot Nothing Then e.ReadOnlyCell = True
        Catch ex As Exception
            GlobalErrorLog.Write("AvcMigratorForm.UnitCellFormatting", ex)
        End Try
    End Sub

    ''' <summary>The salary decimals are 0 or 2: anything else is refused where it is typed.</summary>
    Private Sub DgvUnitati_CellValidating(sender As Object, e As KBot.Controls.KBotCellValidatingEventArgs) Handles dgvUnitati.CellValidating
        Try
            If e.ColumnKey <> "zec" Then Return
            Dim k_text = Convert.ToString(e.ProposedValue, CultureInfo.InvariantCulture)
            If k_text IsNot Nothing Then k_text = k_text.Trim()
            If k_text = "0" OrElse k_text = "2" Then
                e.ProposedValue = k_text
            Else
                e.Cancel = True
                lblStare.Text = "Zecimalele salariilor pot fi 0 sau 2."
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("AvcMigratorForm.CellValidating", ex)
        End Try
    End Sub

    Private Function TickedUnits() As List(Of CaiUnit)
        Dim k_units As New List(Of CaiUnit)()
        For Each k_row In dgvUnitati.Rows
            Dim k_unit = TryCast(k_row.Tag, CaiUnit)
            If k_unit IsNot Nothing AndAlso Convert.ToBoolean(k_row("bifa"), CultureInfo.InvariantCulture) Then k_units.Add(k_unit)
        Next
        Return k_units
    End Function

    Private Sub DgvUnitati_CellValueChanged(sender As Object, e As KBot.Controls.KBotCellValueEventArgs) Handles dgvUnitati.CellValueChanged
        Try
            If _busy OrElse _initializing Then Return
            If e.ColumnKey = "proiect" Then
                Dim k_unit = TryCast(dgvUnitati.Rows(e.RowIndex).Tag, CaiUnit)
                If k_unit IsNot Nothing Then _projectChoices(k_unit.IdUnitate) = Convert.ToBoolean(e.NewValue, CultureInfo.InvariantCulture)
                _report = Nothing
                RefreshMigrateButton()
                Return
            End If
            If e.ColumnKey = "denumire" OrElse e.ColumnKey = "capitol" OrElse e.ColumnKey = "zec" Then
                ' The subunit the step will create changed: what was verified no longer applies, what was read still does.
                _report = Nothing
                RefreshMigrateButton()
                Return
            End If
            If e.ColumnKey <> "bifa" Then Return
            ResetRead()
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.UnitTicked", "Schimbarea bifei a eșuat.", ex)
        End Try
    End Sub

    ''' <summary>The units, the DC or the file changed: what was read and verified no longer applies.</summary>
    Private Sub ResetRead()
        _readSnapshot = Nothing
        _context = Nothing
        _report = Nothing
        _readFindings = New List(Of Finding)()
        _reportFindings = Nothing
        _reportVerified = False
        _reportCanRun = False
        _wasRun = False
        _runWritten = New List(Of AvcWritten)()
        _supplierReport = Nothing
        _steps = AvcCatalog.Create()
        FillSteps()
        rtbConstatari.Clear()
        RefreshMigrateButton()
        RefreshReportButton()
    End Sub

    ''' <summary>Adds the server reached at «Citește registrul» and the CodFiscal to the context built at «Citește».</summary>
    Private Sub FillContextFromServer()
        If _server Is Nothing Then Throw New InvalidOperationException("Citiți întâi registrul: se cere parola de Admin a serverului.")
        _context.Server = _server
        _context.CommonDatabase = _settings.CommonDatabase
        _context.DcUnits = CaiRegistry.UnitsOf(_units, _context.Dc)
        _context.SubunitDrafts = BuildSubunitDrafts()
        _context.CodFiscal = txtCodFiscal.Text.Trim()
        _context.EfReceivedFile = ResolveEfReceivedFile()
        _context.JournalRoot = Path.Combine(AppContext.BaseDirectory, "Jurnale", "AVC")
    End Sub

    ''' <summary>
    ''' The received-invoices store: the path in the settings file, else <c>&lt;folder of cale.accdb&gt;\EFACTURA\ef_&lt;year&gt;.accdb</c>.
    ''' Needed already at «Citește» (the E-Factura step checks the file then), not only at «Verifică».
    ''' </summary>
    Private Function ResolveEfReceivedFile() As String
        Dim k_set = txtEfPrimite.Text.Trim()
        If Not String.Equals(k_set, _settings.EfReceivedFile, StringComparison.Ordinal) Then
            _settings.EfReceivedFile = k_set
            SavePreferences()
        End If
        If k_set.Length > 0 Then Return k_set
        Dim k_folder = If(Path.GetDirectoryName(txtRegistru.Text.Trim()), String.Empty)
        Return Path.Combine(k_folder, "EFACTURA", $"ef_{AvcContext.TransferYear.ToString(CultureInfo.InvariantCulture)}.accdb")
    End Function

    ' ---- subunits ------------------------------------------------------------------------------------------------

    ''' <summary>
    ''' One subunit draft per ticked unit, with the denomination, chapter and salary decimals as the grid shows them. The subunits step
    ''' of the run writes the ones the server does not hold yet, together with the rest of the migration (the chapter is in no Access table).
    ''' </summary>
    Private Function BuildSubunitDrafts() As List(Of AvcSubunit)
        dgvUnitati.CommitPendingEdit()
        Dim k_drafts As New List(Of AvcSubunit)()
        For Each k_row In dgvUnitati.Rows
            Dim k_unit = TryCast(k_row.Tag, CaiUnit)
            If k_unit Is Nothing OrElse Not Convert.ToBoolean(k_row("bifa"), CultureInfo.InvariantCulture) Then Continue For
            Dim k_zec As Integer
            If Not Integer.TryParse(Convert.ToString(k_row("zec"), CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, k_zec) Then k_zec = -1
            Dim k_parent As Integer = 0
            _parents.TryGetValue(k_unit.IdUnitate, k_parent)
            ' Nothing = the tick was not touched (an If() with Nothing would turn it into False).
            Dim k_project As Boolean? = Nothing
            Dim k_projectTick As Boolean
            If _projectChoices.TryGetValue(k_unit.IdUnitate, k_projectTick) Then k_project = k_projectTick
            k_drafts.Add(New AvcSubunit() With {
                .Proiect = k_project,
                .Denumire = Convert.ToString(k_row("denumire"), CultureInfo.InvariantCulture).Trim(),
                .Capitol = Convert.ToString(k_row("capitol"), CultureInfo.InvariantCulture).Trim(),
                .SursaSector = k_unit.Sursa.Trim().ToUpperInvariant(),
                .Zecimale = k_zec,
                .IdUnitateAccess = k_unit.IdUnitate,
                .ParinteUnitateAccess = k_parent})
        Next
        Return k_drafts
    End Function

    ''' <summary>Re-reads the subunits and shows them on the lines that are now ported, without rebuilding the grid (the ticks stay).</summary>
    Private Sub RefreshPortedRows(p_dc As String, Optional p_restoring As Boolean = False)
        LoadSubunitState(p_dc)
        dgvUnitati.BeginUpdate()
        Try
            For Each k_row In dgvUnitati.Rows
                Dim k_unit = TryCast(k_row.Tag, CaiUnit)
                If k_unit Is Nothing Then Continue For
                k_row("proiect") = ShownProject(k_unit.IdUnitate)
                Dim k_done = PortedSubunit(k_unit)
                If k_done IsNot Nothing Then
                    ShowPorted(k_row, k_done, _parents.GetValueOrDefault(k_unit.IdUnitate))
                ElseIf p_restoring AndAlso _subunitsKnown Then
                    Dim hasChapter = Not String.IsNullOrWhiteSpace(Convert.ToString(k_row("capitol"), CultureInfo.InvariantCulture))
                    k_row("stare") = If(hasChapter, "De portat", "De portat (completați capitolul)")
                End If
            Next
        Finally
            dgvUnitati.EndUpdate()
        End Try
    End Sub

End Class
