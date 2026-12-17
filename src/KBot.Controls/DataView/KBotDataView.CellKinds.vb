' A row may say how ONE of its cells is edited, when that differs from its column (slice DGV0-20): the column «value» of a list of
' parameters holds a list on one row, plain text on the next and a date on a third.

Partial Class KBotDataView

    ''' <summary>How this cell is edited and drawn: the column's type, unless the row says otherwise (only for Text / Combo columns).</summary>
    Friend Function CellKind(k_col As KBotDataColumn, k_rowIndex As Integer) As KBotColumnType
        Dim k_kind As KBotColumnType = k_col.ColumnType
        Dim k_value As KBotValueType = k_col.ValueType
        RowCellKind(k_col, k_rowIndex, k_kind, k_value)
        Return k_kind
    End Function

    ''' <summary>The value type of this cell (a DateTime text cell shows the calendar button).</summary>
    Friend Function CellValueType(k_col As KBotDataColumn, k_rowIndex As Integer) As KBotValueType
        Dim k_kind As KBotColumnType = k_col.ColumnType
        Dim k_value As KBotValueType = k_col.ValueType
        RowCellKind(k_col, k_rowIndex, k_kind, k_value)
        Return k_value
    End Function

    Private Sub RowCellKind(k_col As KBotDataColumn, k_rowIndex As Integer, ByRef k_kind As KBotColumnType, ByRef k_value As KBotValueType)
        If k_col.ColumnType <> KBotColumnType.Text AndAlso k_col.ColumnType <> KBotColumnType.Combo Then Return
        If k_rowIndex < 0 OrElse k_rowIndex >= _rows.Count Then Return
        _rows(k_rowIndex).TryGetCellKind(k_col.Key, k_kind, k_value)
    End Sub

End Class
