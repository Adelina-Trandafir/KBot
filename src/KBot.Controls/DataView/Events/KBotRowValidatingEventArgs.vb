Option Strict On
Imports System.ComponentModel

Public NotInheritable Class KBotRowValidatingEventArgs
    Inherits CancelEventArgs

    Public ReadOnly Property RowIndex As Integer
    Public ReadOnly Property Row As KBotDataRow
    Public Property ErrorMessage As String

    Public Sub New(p_rowIndex As Integer, p_row As KBotDataRow)
        RowIndex = p_rowIndex
        Row = p_row
    End Sub
End Class
