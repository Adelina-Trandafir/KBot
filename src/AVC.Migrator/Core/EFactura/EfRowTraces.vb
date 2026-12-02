' Slice ME01-41: what the import looked at, row by row, and what it decided, for a caller that shows it (EfImportOptions.KeepRows).

''' <summary>What the import decided about one row.</summary>
Public Enum EfRowFate
    ''' <summary>The write adds it (the operation links of Access are written again).</summary>
    Brought
    ''' <summary>The target already has it: it stays as it is.</summary>
    Exists
    ''' <summary>Left out on purpose.</summary>
    LeftOut
    ''' <summary>It cannot be written: the import is refused until it is fixed.</summary>
    Blocked
End Enum

''' <summary>One row as the import saw it.</summary>
Public NotInheritable Class EfTracedRow

    Public Sub New(k_values As Object(), k_fate As EfRowFate, k_reason As String)
        Values = k_values
        Fate = k_fate
        Reason = If(k_reason, String.Empty)
    End Sub

    ''' <summary>The values as read, in the order of <see cref="EfTablePlan.Columns"/>.</summary>
    Public ReadOnly Property Values As Object()
    Public ReadOnly Property Fate As EfRowFate
    ''' <summary>Why, in words the operator reads.</summary>
    Public ReadOnly Property Reason As String

End Class
