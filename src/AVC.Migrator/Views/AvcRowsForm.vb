Imports KBot.Common
Imports KBot.Controls
Imports KBot.Migrator

''' <summary>
''' Slice ME01-40: the errors and warnings of the last verification and, under the selected one, the Access rows it is about, with every
''' column of their table (one table at a time, picked in the combo). Reads nothing: the rows were kept when the Access files were read.
''' Every control is declared in the designer file; only the columns of the lower grid are made at run time (<see cref="AvcAccessGrid"/>).
''' </summary>
Public Class AvcRowsForm

    Private Const AppTitle As String = "Migrare Avacont"

    ''' <summary>The rows of one Access table, from every unit, behind the selected finding.</summary>
    Private NotInheritable Class TableRows
        Public Sub New(k_name As String)
            Name = k_name
        End Sub

        Public ReadOnly Property Name As String
        Public ReadOnly Property Rows As New List(Of AvcSourceRow)()
    End Class

    Private ReadOnly _problems As List(Of Finding) = New List(Of Finding)()
    Private ReadOnly _context As AvcContext
    Private _tables As New List(Of TableRows)()
    Private _shownFinding As Finding
    Private _filling As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <param name="k_findings">The findings of the reading and of the verification; only errors and warnings are listed.</param>
    ''' <param name="k_context">The context they came from: it holds their steps and Access rows, and names the units.</param>
    Friend Sub New(k_findings As IEnumerable(Of Finding), k_context As AvcContext)
        InitializeComponent()
        _problems = Problems(k_findings)
        _context = k_context
    End Sub

    ''' <summary>The errors (they stop the migration), then the warnings, each group in the order they were found.</summary>
    Friend Shared Function Problems(k_findings As IEnumerable(Of Finding)) As List(Of Finding)
        Return k_findings.Where(Function(k_f) k_f.Severity <> FindingClass.Informativ).
                          OrderBy(Function(k_f) If(k_f.Severity = FindingClass.Blocant, 0, 1)).ToList()
    End Function

    Private Sub AvcRowsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If _context Is Nothing Then Return
            FillFindings()
        Catch ex As Exception
            ShowError("AvcRowsForm.Load", "Constatările nu au putut fi afișate.", ex)
        End Try
    End Sub

    ' ---- the findings --------------------------------------------------------------------------------------------

    Private Sub FillFindings()
        dgvConstatari.BeginUpdate()
        Try
            dgvConstatari.ClearRows()
            For Each k_finding In _problems
                Dim k_row = dgvConstatari.AddRow()
                k_row.Tag = k_finding
                k_row("sev") = If(k_finding.Severity = FindingClass.Blocant, "Eroare", "Atenționare")
                k_row("pas") = _context.FindingRows.StepOf(k_finding)
                k_row("mesaj") = k_finding.Message
                Dim k_count As Integer = _context.FindingRows.RowsOf(k_finding).Count
                k_row("randuri") = If(k_count > 0, CObj(k_count), Nothing)
            Next
        Finally
            dgvConstatari.EndUpdate()
        End Try
        Dim k_errors As Integer = _problems.Where(Function(k_f) k_f.Severity = FindingClass.Blocant).Count()
        lblStare.Text = $"Erori (opresc migrarea): {k_errors} · Atenționări: {_problems.Count - k_errors}"
        If _problems.Count > 0 Then dgvConstatari.CurrentRowIndex = 0
        ShowCurrentFinding()
    End Sub

    Private Sub DgvConstatari_SelectionChanged(sender As Object, e As EventArgs) Handles dgvConstatari.SelectionChanged
        Try
            ShowCurrentFinding()
        Catch ex As Exception
            ShowError("AvcRowsForm.SelectFinding", "Rândurile constatării nu au putut fi afișate.", ex)
        End Try
    End Sub

    Private Sub DgvConstatari_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles dgvConstatari.CellFormatting
        Try
            If e.ColumnKey <> "sev" Then Return
            Dim k_finding = TryCast(e.Row?.Tag, Finding)
            If k_finding Is Nothing Then Return
            Dim k_palette = ThemeManager.Current.Palette
            Dim k_size As Integer = Math.Max(12, CInt(Math.Round(16 * DeviceDpi / 96.0)))
            e.CellImage = AvcSeverityIcons.Draw(k_finding.Severity, If(k_finding.Severity = FindingClass.Blocant, k_palette.ErrorColor, k_palette.WarningColor),
                                                k_palette.SurfaceColor, k_size)
        Catch ex As Exception
            GlobalErrorLog.Write("AvcRowsForm.FormatFinding", ex)
        End Try
    End Sub

    ' ---- the Access rows -----------------------------------------------------------------------------------------

    ' Fills the table combo with the tables of the selected finding and shows the first one.
    Private Sub ShowCurrentFinding()
        Dim k_finding = TryCast(dgvConstatari.CurrentRow?.Tag, Finding)
        If k_finding Is _shownFinding AndAlso k_finding IsNot Nothing Then Return
        _shownFinding = k_finding
        _tables = If(k_finding Is Nothing, New List(Of TableRows)(), GroupByTable(_context.FindingRows.RowsOf(k_finding)))
        _filling = True
        Try
            cboTabel.BeginUpdate()
            cboTabel.Items.Clear()
            For Each k_table In _tables
                cboTabel.Items.Add($"{k_table.Name} (rânduri: {k_table.Rows.Count})")
            Next
            cboTabel.EndUpdate()
            If _tables.Count > 0 Then cboTabel.SelectedIndex = 0
        Finally
            _filling = False
        End Try
        cboTabel.Enabled = _tables.Count > 1
        lblRanduri.Text = If(k_finding Is Nothing OrElse _tables.Count > 0, String.Empty,
                             "Constatarea nu are rânduri din Access de arătat (privește structura, baza sau un pas, nu anumite rânduri).")
        ShowTable(If(_tables.Count > 0, _tables(0), Nothing))
    End Sub

    ' The tables in the order their first row was attached.
    Private Shared Function GroupByTable(k_sources As IEnumerable(Of AvcSourceRow)) As List(Of TableRows)
        Dim k_result As New List(Of TableRows)()
        Dim k_byName As New Dictionary(Of String, TableRows)(StringComparer.OrdinalIgnoreCase)
        For Each k_source In k_sources
            Dim k_table As TableRows = Nothing
            If Not k_byName.TryGetValue(k_source.Table.Name, k_table) Then
                k_table = New TableRows(k_source.Table.Name)
                k_byName(k_table.Name) = k_table
                k_result.Add(k_table)
            End If
            k_table.Rows.Add(k_source)
        Next
        Return k_result
    End Function

    Private Sub CboTabel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTabel.SelectedIndexChanged
        Try
            If _filling OrElse cboTabel.SelectedIndex < 0 OrElse cboTabel.SelectedIndex >= _tables.Count Then Return
            ShowTable(_tables(cboTabel.SelectedIndex))
        Catch ex As Exception
            ShowError("AvcRowsForm.SelectTable", "Rândurile tabelului nu au putut fi afișate.", ex)
        End Try
    End Sub

    ' The unit, then every Access column of the table.
    Private Sub ShowTable(k_table As TableRows)
        If k_table Is Nothing Then
            AvcAccessGrid.Fill(dgvRanduri, Array.Empty(Of AvcSourceTable)(), Array.Empty(Of AvcSourceRow)())
        Else
            AvcAccessGrid.Fill(dgvRanduri, k_table.Rows.Select(Function(k_r) k_r.Table).Distinct(), k_table.Rows, {
                New AvcLeadingColumn("unitate", "Unitate", Function(k_index) _context.UnitLabel(k_table.Rows(k_index).Table.IdUnitate))})
        End If
    End Sub

    Private Sub ShowError(k_where As String, k_message As String, k_error As Exception)
        GlobalErrorLog.Write(k_where, k_error)
        KBotMessage.Show(k_message & Environment.NewLine & Environment.NewLine & k_error.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class
