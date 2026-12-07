Option Strict On

''' <summary>
''' One column of a <see cref="KBotDataView"/> sort order (slice DGV0-13): the column key and the direction it is sorted in.
''' The grid keeps a LIST of these, in priority order (the first one is the main key, the next ones break its ties).
''' A direction of <see cref="KBotSortDirection.None"/> means «not sorted» and is never kept in the list.
''' </summary>
Public Structure KBotSortColumn

    Public Sub New(k_columnKey As String, k_direction As KBotSortDirection)
        ColumnKey = k_columnKey
        Direction = k_direction
    End Sub

    ''' <summary>Key of the sorted column.</summary>
    Public ReadOnly Property ColumnKey As String

    ''' <summary>Direction the column is sorted in.</summary>
    Public ReadOnly Property Direction As KBotSortDirection

End Structure
