Imports KBot.Common

''' <summary>
''' Slice ME01-40: every table read from the Access files and, under the selected one, its rows exactly as read. Reads nothing: it shows what
''' the reading (and the verification) kept in <see cref="AvcContext.ReadLog"/>. Every control is declared in the designer file; only the
''' columns of the lower grid are made at run time (<see cref="AvcAccessGrid"/>).
''' </summary>
Public Class AvcTablesForm

    Private Const AppTitle As String = "Migrare Avacont"
    ''' <summary>The received e-invoice file belongs to no unit.</summary>
    Private Const SharedFileLabel As String = "Fișierul facturilor primite"

    Private ReadOnly _context As AvcContext
    Private _shown As AvcReadTable

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <param name="k_context">The context of the last reading: it holds the tables and names the units.</param>
    Friend Sub New(k_context As AvcContext)
        InitializeComponent()
        _context = k_context
    End Sub

    Private Sub AvcTablesForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If _context Is Nothing Then Return
            FillTables()
        Catch ex As Exception
            ShowError("AvcTablesForm.Load", "Tabelele citite nu au putut fi afișate.", ex)
        End Try
    End Sub

    ' ---- the tables ----------------------------------------------------------------------------------------------

    ' The tables of each ticked unit together, in the order they were read; the file that belongs to no unit last.
    Private Sub FillTables()
        Dim k_tables = _context.ReadLog.Tables.OrderBy(Function(k_t) UnitOrder(k_t.Table.IdUnitate)).ToList()
        dgvTabele.BeginUpdate()
        Try
            dgvTabele.ClearRows()
            For Each k_table In k_tables
                Dim k_row = dgvTabele.AddRow()
                k_row.Tag = k_table
                k_row("unitate") = UnitName(k_table.Table.IdUnitate)
                k_row("tabel") = k_table.Table.Name
                k_row("randuri") = k_table.Rows.Count
                k_row("coloane") = k_table.Table.Columns.Count
                k_row("citire") = ReadingText(k_table)
                k_row("pas") = String.Join("; ", k_table.Steps)
            Next
        Finally
            dgvTabele.EndUpdate()
        End Try
        lblStare.Text = $"Tabele citite: {k_tables.Count} · Rânduri: {k_tables.Sum(Function(k_t) k_t.Rows.Count)}"
        If k_tables.Count > 0 Then dgvTabele.CurrentRowIndex = 0
        ShowCurrentTable()
    End Sub

    Private Function UnitOrder(k_idUnitate As Integer) As Integer
        Dim k_index As Integer = _context.Units.FindIndex(Function(k_u) k_u.IdUnitate = k_idUnitate)
        Return If(k_index < 0, Integer.MaxValue, k_index)
    End Function

    Private Function UnitName(k_idUnitate As Integer) As String
        Return If(k_idUnitate = 0, SharedFileLabel, _context.UnitLabel(k_idUnitate))
    End Function

    Private Shared Function ReadingText(k_table As AvcReadTable) As String
        If Not k_table.Complete Then Return "Întreruptă"
        Return If(k_table.AllColumns, "Toate coloanele", "Doar coloanele cerute")
    End Function

    Private Sub DgvTabele_SelectionChanged(sender As Object, e As EventArgs) Handles dgvTabele.SelectionChanged
        Try
            ShowCurrentTable()
        Catch ex As Exception
            ShowError("AvcTablesForm.SelectTable", "Rândurile tabelului nu au putut fi afișate.", ex)
        End Try
    End Sub

    ' ---- the rows ------------------------------------------------------------------------------------------------

    Private Sub ShowCurrentTable()
        If _context Is Nothing Then Return
        Dim k_table = TryCast(dgvTabele.CurrentRow?.Tag, AvcReadTable)
        If k_table Is _shown AndAlso k_table IsNot Nothing Then Return
        _shown = k_table
        Dim k_previous = Cursor.Current
        Cursor.Current = Cursors.WaitCursor
        Try
            If k_table Is Nothing Then
                lblTabel.Text = String.Empty
                AvcAccessGrid.Fill(dgvRanduri, Array.Empty(Of AvcSourceTable)(), Array.Empty(Of AvcSourceRow)())
            Else
                lblTabel.Text = $"Tabelul «{k_table.Table.Name}» · {UnitName(k_table.Table.IdUnitate)} · rânduri: {k_table.Rows.Count}"
                AvcAccessGrid.Fill(dgvRanduri, {k_table.Table}, k_table.Rows)
            End If
        Finally
            Cursor.Current = k_previous
        End Try
    End Sub

    Private Sub ShowError(k_where As String, k_message As String, k_error As Exception)
        GlobalErrorLog.Write(k_where, k_error)
        KBotMessage.Show(k_message & Environment.NewLine & Environment.NewLine & k_error.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class
