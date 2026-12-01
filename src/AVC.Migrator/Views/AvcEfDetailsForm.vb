Imports KBot.Common
Imports KBot.Controls
Imports KBot.Migrator

''' <summary>
''' Slice ME01-41: every table of the E-Factura step as the last verification saw it: what was read, what the migration brings, what is
''' already there, what is left out and what is blocked; under the selected one, its rows with the same verdict and the reason. Reads nothing:
''' it shows what the verification kept in <see cref="AvcContext.EfTables"/>. Every control is declared in the designer file; only the columns
''' of the lower grid are made at run time (<see cref="AvcAccessGrid"/>).
''' </summary>
Public Class AvcEfDetailsForm

    Private Const AppTitle As String = "Migrare Avacont"
    Private Const FateColumn As String = "soarta"

    Private ReadOnly _plans As New List(Of EfTablePlan)()
    Private _shown As EfTablePlan

    Public Sub New()
        InitializeComponent()
    End Sub

    Friend Sub New(k_plans As IEnumerable(Of EfTablePlan))
        InitializeComponent()
        _plans.AddRange(k_plans)
    End Sub

    Private Sub AvcEfDetailsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If _plans.Count = 0 Then Return
            FillTables()
        Catch ex As Exception
            ShowError("AvcEfDetailsForm.Load", "Detaliile E-Factura nu au putut fi afișate.", ex)
        End Try
    End Sub

    ' ---- the tables ----------------------------------------------------------------------------------------------

    Private Sub FillTables()
        dgvTabele.BeginUpdate()
        Try
            dgvTabele.ClearRows()
            For Each k_plan In _plans
                Dim k_calculated As Boolean = k_plan.SourceTable.Length = 0
                Dim k_row = dgvTabele.AddRow()
                k_row.Tag = k_plan
                k_row("tabel") = If(k_calculated, "(calculat)", k_plan.SourceTable)
                k_row("tinta") = k_plan.TargetTable
                k_row("citite") = k_plan.RowsRead
                k_row("aduc") = CountOf(k_plan, EfRowFate.Brought)
                k_row("exista") = CountOf(k_plan, EfRowFate.Exists)
                k_row("lasate") = CountOf(k_plan, EfRowFate.LeftOut)
                k_row("blocate") = CountOf(k_plan, EfRowFate.Blocked)
                ' a calculated table is not counted before the run
                k_row("baza") = If(k_calculated, Nothing, CObj(k_plan.RowsBefore))
            Next
        Finally
            dgvTabele.EndUpdate()
        End Try
        lblStare.Text = $"Se aduc: {Total(EfRowFate.Brought)} · Există deja: {Total(EfRowFate.Exists)} · " &
                        $"Lăsate deoparte: {Total(EfRowFate.LeftOut)} · Blocate: {Total(EfRowFate.Blocked)}"
        dgvTabele.CurrentRowIndex = 0
        ShowCurrentTable()
    End Sub

    Private Shared Function CountOf(k_plan As EfTablePlan, k_fate As EfRowFate) As Integer
        Return k_plan.Rows.Where(Function(k_r) k_r.Fate = k_fate).Count()
    End Function

    Private Function Total(k_fate As EfRowFate) As Integer
        Return _plans.Sum(Function(k_p) CountOf(k_p, k_fate))
    End Function

    Private Sub DgvTabele_SelectionChanged(sender As Object, e As EventArgs) Handles dgvTabele.SelectionChanged
        Try
            ShowCurrentTable()
        Catch ex As Exception
            ShowError("AvcEfDetailsForm.SelectTable", "Rândurile tabelului nu au putut fi afișate.", ex)
        End Try
    End Sub

    ' ---- the rows ------------------------------------------------------------------------------------------------

    Private Sub ShowCurrentTable()
        Dim k_plan = TryCast(dgvTabele.CurrentRow?.Tag, EfTablePlan)
        If k_plan Is _shown AndAlso k_plan IsNot Nothing Then Return
        _shown = k_plan
        Dim k_previous = Cursor.Current
        Cursor.Current = Cursors.WaitCursor
        Try
            If k_plan Is Nothing Then
                lblTabel.Text = String.Empty
                AvcAccessGrid.Fill(dgvRanduri, Array.Empty(Of AvcSourceTable)(), Array.Empty(Of AvcSourceRow)())
                Return
            End If
            lblTabel.Text = DescribeTable(k_plan)
            Dim k_table As New AvcSourceTable(0, k_plan.TargetTable, k_plan.Columns)
            Dim k_rows = k_plan.Rows.Select(Function(k_r) New AvcSourceRow(k_table, k_r.Values)).ToList()
            AvcAccessGrid.Fill(dgvRanduri, {k_table}, k_rows, {
                New AvcLeadingColumn(FateColumn, "Ce se întâmplă", Function(k_index) FateText(k_plan.Rows(k_index).Fate)),
                New AvcLeadingColumn("motiv", "De ce", Function(k_index) k_plan.Rows(k_index).Reason)})
        Finally
            Cursor.Current = k_previous
        End Try
    End Sub

    Private Shared Function DescribeTable(k_plan As EfTablePlan) As String
        Dim k_from As String = If(k_plan.SourceTable.Length = 0, "legături calculate din facturile primite noi", $"Access «{k_plan.SourceTable}»")
        Dim k_text As String = $"{k_from} ▸ «{k_plan.TargetTable}» · rânduri: {k_plan.Rows.Count}"
        If k_plan.TargetTable = "EF_PrimiteOperatii" Then k_text &= " · legăturile venite din Access se șterg și se scriu din nou"
        Return k_text
    End Function

    Private Shared Function FateText(k_fate As EfRowFate) As String
        Select Case k_fate
            Case EfRowFate.Brought : Return "Se aduce"
            Case EfRowFate.Exists : Return "Există deja"
            Case EfRowFate.LeftOut : Return "Lăsat deoparte"
            Case EfRowFate.Blocked : Return "Blocat"
            Case Else : Throw New ArgumentOutOfRangeException(NameOf(k_fate), k_fate, "Unknown row fate.")
        End Select
    End Function

    ' The words stay in the cell (the column filter lists them); the icon is what is drawn.
    Private Sub DgvRanduri_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles dgvRanduri.CellFormatting
        Try
            If e.ColumnKey <> FateColumn OrElse e.Row Is Nothing Then Return
            Dim k_words As String = TryCast(e.Row(FateColumn), String)
            Dim k_palette = ThemeManager.Current.Palette
            Dim k_size As Integer = Math.Max(12, CInt(Math.Round(16 * DeviceDpi / 96.0)))
            For Each k_fate In {EfRowFate.Brought, EfRowFate.Exists, EfRowFate.LeftOut, EfRowFate.Blocked}
                If FateText(k_fate) <> k_words Then Continue For
                e.CellImage = AvcFateIcons.Draw(k_fate, ColorOf(k_fate, k_palette), k_palette.SurfaceColor, k_size)
                Return
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEfDetailsForm.FormatFate", ex)
        End Try
    End Sub

    Private Shared Function ColorOf(k_fate As EfRowFate, k_palette As ThemePalette) As Color
        Select Case k_fate
            Case EfRowFate.Brought : Return k_palette.SuccessColor
            Case EfRowFate.Exists : Return k_palette.AccentColor
            Case EfRowFate.Blocked : Return k_palette.ErrorColor
            Case Else : Return k_palette.DisabledTextColor
        End Select
    End Function

    Private Sub ShowError(k_where As String, k_message As String, k_error As Exception)
        GlobalErrorLog.Write(k_where, k_error)
        KBotMessage.Show(k_message & Environment.NewLine & Environment.NewLine & k_error.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class
