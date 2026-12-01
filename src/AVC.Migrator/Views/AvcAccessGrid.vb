Imports System.Globalization
Imports KBot.Controls

''' <summary>A column shown before the Access ones: its text for the row at an index of the rows given.</summary>
Friend NotInheritable Class AvcLeadingColumn

    Public Sub New(k_key As String, k_caption As String, k_textAt As Func(Of Integer, String))
        Key = k_key
        Caption = k_caption
        TextAt = k_textAt
    End Sub

    Public ReadOnly Property Key As String
    Public ReadOnly Property Caption As String
    Public ReadOnly Property TextAt As Func(Of Integer, String)

End Class

''' <summary>
''' Slice ME01-40: shows Access rows in a grid exactly as read, for «Randuri cu probleme», «Tabele citite» and «Detalii E-Factura»: every column of their tables
''' (put together by name, because the units' files may differ), dates without the time, Access NULL as an empty cell. The columns are made
''' here, not in a designer, because they depend on the table.
''' </summary>
Friend NotInheritable Class AvcAccessGrid

    ''' <summary>Logical pixels; a longer text is read in the cell tooltip.</summary>
    Private Const MaxColumnWidth As Integer = 420

    Private Sub New()
    End Sub

    ''' <summary>Replaces the whole content of the grid. UI work: the caller handles the errors.</summary>
    ''' <param name="k_tables">The tables the columns come from, so a table with no row still shows its columns. Empty = an empty grid.</param>
    ''' <param name="k_rows">Rows of those tables.</param>
    ''' <param name="k_leading">Columns shown first (the unit, a verdict); Nothing = none.</param>
    Public Shared Sub Fill(k_grid As KBotDataView, k_tables As IEnumerable(Of AvcSourceTable), k_rows As IReadOnlyList(Of AvcSourceRow),
                           Optional k_leading As IReadOnlyList(Of AvcLeadingColumn) = Nothing)
        k_grid.BeginUpdate()
        Try
            k_grid.ApplySort(Nothing, KBotSortDirection.None)
            k_grid.ClearAllFilters()
            k_grid.ClearRows()
            k_grid.Columns.Clear()

            ' Per source table: column name ▸ position.
            Dim k_names As New List(Of String)()
            Dim k_positions As New Dictionary(Of AvcSourceTable, Dictionary(Of String, Integer))()
            Dim k_known As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each k_table In k_tables
                Dim k_map As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
                For k_index = 0 To k_table.Columns.Count - 1
                    k_map(k_table.Columns(k_index)) = k_index
                    If k_known.Add(k_table.Columns(k_index)) Then k_names.Add(k_table.Columns(k_index))
                Next
                k_positions(k_table) = k_map
            Next
            If k_positions.Count = 0 Then Return

            Dim k_first As IReadOnlyList(Of AvcLeadingColumn) = If(k_leading, Array.Empty(Of AvcLeadingColumn)())
            For Each k_lead In k_first
                AddColumn(k_grid, k_lead.Key, k_lead.Caption).ValueType = KBotValueType.Text
            Next

            Dim k_cells(Math.Max(0, k_rows.Count - 1), Math.Max(0, k_names.Count - 1)) As Object
            For k_column = 0 To k_names.Count - 1
                Dim k_raw As New List(Of Object)(k_rows.Count)
                For Each k_source In k_rows
                    Dim k_position As Integer = 0
                    k_raw.Add(If(k_positions(k_source.Table).TryGetValue(k_names(k_column), k_position), k_source.ValueAt(k_position), Nothing))
                Next
                Dim k_type As KBotValueType = TypeOfColumn(k_raw)
                Dim k_new = AddColumn(k_grid, KeyOf(k_column), k_names(k_column))
                k_new.ValueType = k_type
                If k_type = KBotValueType.DateTime Then k_new.FormatString = "dd.MM.yyyy"
                If k_type = KBotValueType.Number Then k_new.TextAlign = ContentAlignment.MiddleRight
                For k_index = 0 To k_raw.Count - 1
                    k_cells(k_index, k_column) = CellOf(k_raw(k_index), k_type)
                Next
            Next

            For k_index = 0 To k_rows.Count - 1
                Dim k_row = k_grid.AddRow()
                For Each k_lead In k_first
                    k_row(k_lead.Key) = k_lead.TextAt(k_index)
                Next
                For k_column = 0 To k_names.Count - 1
                    k_row(KeyOf(k_column)) = k_cells(k_index, k_column)
                Next
            Next
        Finally
            k_grid.EndUpdate()
        End Try
    End Sub

    Private Shared Function KeyOf(k_column As Integer) As String
        Return "c" & k_column.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function AddColumn(k_grid As KBotDataView, k_key As String, k_caption As String) As KBotDataColumn
        Dim k_column = k_grid.AddColumn(k_key, k_caption, KBotColumnType.Text, 100)
        k_column.ReadOnly = True
        k_column.MaxWidth = MaxColumnWidth
        k_column.ShowColumnFilter = True
        Return k_column
    End Function

    ' Dates and numbers keep their type (so they sort and filter as such); anything else, or a mix, is text.
    Private Shared Function TypeOfColumn(k_values As IEnumerable(Of Object)) As KBotValueType
        Dim k_filled = k_values.Where(Function(k_v) k_v IsNot Nothing AndAlso k_v IsNot DBNull.Value).ToList()
        If k_filled.Count = 0 Then Return KBotValueType.Text
        If k_filled.All(Function(k_v) TypeOf k_v Is Date) Then Return KBotValueType.DateTime
        If k_filled.All(AddressOf IsNumber) Then Return KBotValueType.Number
        Return KBotValueType.Text
    End Function

    Private Shared Function IsNumber(k_value As Object) As Boolean
        Return TypeOf k_value Is Byte OrElse TypeOf k_value Is Short OrElse TypeOf k_value Is Integer OrElse TypeOf k_value Is Long OrElse
               TypeOf k_value Is Single OrElse TypeOf k_value Is Double OrElse TypeOf k_value Is Decimal
    End Function

    ' Access NULL = an empty cell; in a text column a Yes/No is «Da» / «Nu» and a binary value says only its size.
    Private Shared Function CellOf(k_value As Object, k_type As KBotValueType) As Object
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return Nothing
        If k_type <> KBotValueType.Text Then Return k_value
        If TypeOf k_value Is Boolean Then Return If(DirectCast(k_value, Boolean), "Da", "Nu")
        If TypeOf k_value Is Byte() Then Return $"(binar, octeți: {DirectCast(k_value, Byte()).Length})"
        If TypeOf k_value Is Date Then Return DirectCast(k_value, Date).ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
        Return Convert.ToString(k_value, CultureInfo.CurrentCulture)
    End Function

End Class
