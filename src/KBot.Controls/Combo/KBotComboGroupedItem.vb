Option Strict On

''' <summary>
''' A ready-made <see cref="IKBotComboGroupedItem"/>: the face text (<see cref="Text"/>, what <c>ToString()</c> and the typed search use), the group, the text of
''' its row in the list and any value the host wants back (<see cref="Tag"/>, e.g. an account id). Two items are equal when group, text and tag are.
''' </summary>
Public NotInheritable Class KBotComboGroupedItem
    Implements IKBotComboGroupedItem

    ''' <param name="k_searchRow">Slice AV04-03: True = the typed search matches the row text (e.g. «code - name») instead of the face text, so an item whose
    ''' face is only a code is also found by its name.</param>
    Public Sub New(k_text As String, k_group As String, k_rowText As String, k_tag As Object, Optional k_searchRow As Boolean = False)
        Me.Text = If(k_text, String.Empty)
        Me.GroupCaption = If(k_group, String.Empty)
        Me.RowCaption = If(k_rowText, String.Empty)
        Me.Tag = k_tag
        Me.SearchRow = k_searchRow
    End Sub

    ''' <summary>What the face shows (and what the typed search matches unless <see cref="SearchRow"/>).</summary>
    Public ReadOnly Property Text As String

    ''' <summary>The header the item is listed under.</summary>
    Public ReadOnly Property GroupCaption As String Implements IKBotComboGroupedItem.GroupCaption

    ''' <summary>What the row of the list shows; empty = <see cref="Text"/>.</summary>
    Public ReadOnly Property RowCaption As String Implements IKBotComboGroupedItem.RowCaption

    ''' <summary>The typed search matches <see cref="RowCaption"/> (when it is not empty).</summary>
    Public ReadOnly Property SearchRow As Boolean

    ''' <summary>The host's value for this item.</summary>
    Public ReadOnly Property Tag As Object

    Public Overrides Function ToString() As String
        Return Text
    End Function

    Public Overrides Function Equals(k_other As Object) As Boolean
        Dim k_item As KBotComboGroupedItem = TryCast(k_other, KBotComboGroupedItem)
        If k_item Is Nothing Then Return False
        Return String.Equals(Text, k_item.Text, StringComparison.Ordinal) AndAlso
               String.Equals(GroupCaption, k_item.GroupCaption, StringComparison.Ordinal) AndAlso
               Object.Equals(Tag, k_item.Tag)
    End Function

    Public Overrides Function GetHashCode() As Integer
        Return HashCode.Combine(Text, GroupCaption, Tag)
    End Function
End Class
