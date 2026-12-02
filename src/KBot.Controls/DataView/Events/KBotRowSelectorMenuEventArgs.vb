Option Strict On
Imports System.ComponentModel

Public NotInheritable Class KBotRowSelectorMenuEventArgs
    Inherits CancelEventArgs

    Public ReadOnly Property AnchorRow As KBotDataRow
    Public ReadOnly Property SelectedRows As IReadOnlyList(Of KBotDataRow)
    Public ReadOnly Property Items As KBotMenuItemCollection

    Public Sub New(p_anchorRow As KBotDataRow, p_selectedRows As IReadOnlyList(Of KBotDataRow),
                   p_items As KBotMenuItemCollection)
        AnchorRow = p_anchorRow
        SelectedRows = p_selectedRows
        Items = p_items
    End Sub
End Class
