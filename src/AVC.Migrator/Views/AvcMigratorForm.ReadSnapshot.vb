Imports System.Globalization
Imports System.Threading.Tasks

' SLICE-ME08-03
Partial Public Class AvcMigratorForm

    Private Const ReadSnapshotFilter As String = "Citire AVC Migrator (*.avccitire)|*.avccitire"
    Private _readSnapshot As AvcReadSnapshot

    Private Async Sub BtnSalveazaCitire_Click(p_sender As Object, p_e As EventArgs) Handles btnSalveazaCitire.Click
        If _busy OrElse _readSnapshot Is Nothing Then Return
        Try
            Dim drafts = BuildSubunitDrafts()
            Dim snapshot = _readSnapshot
            If snapshot Is Nothing Then Return

            Dim destination As String
            Using dialog As New SaveFileDialog With {
                .Title = "Salvați citirea unităților",
                .Filter = ReadSnapshotFilter,
                .DefaultExt = AvcReadSnapshot.Extension,
                .FileName = $"avc_citire_{snapshot.ReadAt:yyyyMMdd_HHmmss}.{AvcReadSnapshot.Extension}"
            }
                If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                destination = dialog.FileName
            End Using

            Dim units = CaiRegistry.UnitsOf(_units, snapshot.Context.Dc)
            Dim parents = _parents
            SetBusy(True)
            Try
                Say("Salvez citirea unităților…")
                Await Task.Run(Sub() snapshot.Save(destination, units, parents, drafts))
                Say($"Citire salvată în «{destination}».")
            Finally
                SetBusy(False)
            End Try
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.SaveReadSnapshot", "Citirea nu a putut fi salvată.", ex)
        End Try
    End Sub

    Private Async Sub BtnIncarcaCitire_Click(p_sender As Object, p_e As EventArgs) Handles btnIncarcaCitire.Click
        If _busy Then Return
        Try
            Dim source As String
            Using dialog As New OpenFileDialog With {
                .Title = "Alegeți o citire salvată",
                .Filter = ReadSnapshotFilter,
                .CheckFileExists = True
            }
                If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                source = dialog.FileName
            End Using

            SetBusy(True)
            Try
                Say("Încarc citirea salvată…")
                Dim loaded = Await Task.Run(Function() AvcReadSnapshot.Load(source))
                ApplyLoadedReading(loaded)
                Say($"Citire din {loaded.Result.ReadAt:dd.MM.yyyy HH:mm}, încărcată pentru «{loaded.Result.Context.Dc}». Apăsați «Verifică» pentru a continua.")
            Finally
                SetBusy(False)
            End Try
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.LoadReadSnapshot", "Citirea salvată nu a putut fi încărcată.", ex)
        End Try
    End Sub

    Private Sub ApplyLoadedReading(p_loaded As AvcReadSnapshot.LoadedReading)
        Dim reading = p_loaded.Result
        Dim context = reading.Context
        Dim selectedIds As New HashSet(Of Integer)(context.Units.Select(Function(p_unit) p_unit.IdUnitate))
        Dim drafts = p_loaded.Drafts.ToDictionary(Function(p_draft) p_draft.IdUnitateAccess)

        _units = context.DcUnits.ToList()
        _parents = p_loaded.Parents
        txtRegistru.Text = reading.RegistryPath
        txtEfPrimite.Text = context.EfReceivedFile
        Dim currentDc = Convert.ToString(cboDc.SelectedItem, CultureInfo.InvariantCulture)
        _fillingDcs = True
        cboDc.BeginUpdate()
        Try
            cboDc.Items.Clear()
            cboDc.Items.Add(context.Dc)
            cboDc.SelectedIndex = 0
        Finally
            cboDc.EndUpdate()
            _fillingDcs = False
        End Try
        If Not String.Equals(currentDc, context.Dc, StringComparison.OrdinalIgnoreCase) Then ShowCodFiscal()
        FillUnitList(p_restoring:=True)
        dgvUnitati.BeginUpdate()
        Try
            For Each row In dgvUnitati.Rows
                Dim unit = TryCast(row.Tag, CaiUnit)
                If unit Is Nothing OrElse Not selectedIds.Contains(unit.IdUnitate) Then Continue For
                row("bifa") = True
                Dim draft As AvcSubunit = Nothing
                ' slice ME01-52: a saved project tick comes back on every line, ported or not
                If drafts.TryGetValue(unit.IdUnitate, draft) AndAlso draft.Proiect.HasValue Then
                    _projectChoices(unit.IdUnitate) = draft.Proiect.Value
                    row("proiect") = draft.Proiect.Value
                End If
                If drafts.TryGetValue(unit.IdUnitate, draft) AndAlso PortedSubunit(unit) Is Nothing Then
                    row("denumire") = draft.Denumire
                    row("capitol") = draft.Capitol
                    row("zec") = draft.Zecimale.ToString(CultureInfo.InvariantCulture)
                End If
            Next
        Finally
            dgvUnitati.EndUpdate()
        End Try

        _context = context
        _steps = reading.Steps.Where(Function(p_step) p_step.Applies).ToList()
        _readFindings = reading.Findings
        _readSnapshot = reading
        FillSteps()
        ShowFindings()
        _reportFindingsAt = reading.ReadAt
    End Sub

End Class
