' Slice ME01-40: what the migrator read from the Access files, table by table, exactly as read. The window «Tabele citite» shows it.

''' <summary>One Access table as read: its unit, the columns the reader asked for and every row it was given.</summary>
Friend NotInheritable Class AvcReadTable

    Public Sub New(k_table As AvcSourceTable, k_allColumns As Boolean)
        Table = k_table
        AllColumns = k_allColumns
    End Sub

    ''' <summary>Unit, name and columns; replaced when the table is read again from the start.</summary>
    Public Property Table As AvcSourceTable
    ''' <summary>False when the reader asked only for some columns of the table.</summary>
    Public ReadOnly Property AllColumns As Boolean
    Public ReadOnly Property Rows As New List(Of AvcSourceRow)()
    ''' <summary>True once a reader reached the end of the table.</summary>
    Public Property Complete As Boolean
    ''' <summary>The titles of the steps that read it, in the order they first did.</summary>
    Public ReadOnly Property Steps As New List(Of String)()

End Class

''' <summary>
''' The tables of one reading, in the order they were first opened; it lives as long as the <see cref="AvcContext"/>. A table read by several
''' steps is kept once.
''' </summary>
Friend NotInheritable Class AvcReadLog

    Private ReadOnly _tables As New List(Of AvcReadTable)()

    Friend Sub RestoreTable(p_table As AvcReadTable)
        _tables.Add(p_table)
    End Sub

    ''' <summary>Set by <see cref="AvcRunner"/>: the title of the step that is reading now; empty when none is.</summary>
    Public Property CurrentStep As String = String.Empty

    Public ReadOnly Property Tables As IReadOnlyList(Of AvcReadTable)
        Get
            Return _tables
        End Get
    End Property

    ''' <summary>
    ''' A reader opened <paramref name="k_table"/>. Returns the entry it must add its rows to, or Nothing when the same table, with the same
    ''' columns, was already read to the end.
    ''' </summary>
    Public Function Start(k_table As AvcSourceTable, k_allColumns As Boolean) As AvcReadTable
        Dim k_entry = _tables.FirstOrDefault(Function(k_t) k_t.Table.IdUnitate = k_table.IdUnitate AndAlso
                                                           String.Equals(k_t.Table.Name, k_table.Name, StringComparison.OrdinalIgnoreCase) AndAlso
                                                           k_t.Table.Columns.SequenceEqual(k_table.Columns, StringComparer.OrdinalIgnoreCase))
        If k_entry Is Nothing Then
            k_entry = New AvcReadTable(k_table, k_allColumns)
            _tables.Add(k_entry)
        End If
        If CurrentStep.Length > 0 AndAlso Not k_entry.Steps.Contains(CurrentStep) Then k_entry.Steps.Add(CurrentStep)
        If k_entry.Complete Then Return Nothing
        ' An earlier reader stopped before the end: this one reads the table from the start.
        k_entry.Table = k_table
        k_entry.Rows.Clear()
        Return k_entry
    End Function

End Class
