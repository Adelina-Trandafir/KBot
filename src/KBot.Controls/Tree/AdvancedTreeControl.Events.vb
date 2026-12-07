Partial Public Class AdvancedTreeControl
    Public Event NodeMouseDown(pNode As TreeItem, e As MouseEventArgs)
    Public Event NodeMouseUp(pNode As TreeItem, e As MouseEventArgs)
    Public Event NodeDoubleClicked(pNode As TreeItem, e As MouseEventArgs)
    Public Event NodeChecked(pNode As TreeItem)
    Public Event NodeRadioSelected(nodeOn As TreeItem, nodeOff As TreeItem)
    Public Event RequestLazyLoad(sender As Object, item As TreeItem)
    Public Event RightIconClicked(pNode As TreeItem, e As MouseEventArgs)
    Public Event HeaderRightIconClicked(e As MouseEventArgs)
    Public Event FooterRightIconClicked(e As MouseEventArgs)
    Public Event FooterLeftIconClicked(e As MouseEventArgs)

    Public Event SearchFinished(matchingItems As List(Of TreeItem), searchText As String)

    ''' <summary>
    ''' Slice 0123-02: the pause after typing is over and the search is about to run on the rows loaded so far. A host whose branches load on
    ''' demand reads the rest here and calls <see cref="RerunSearch"/> when they are in.
    ''' </summary>
    Public Event SearchStarting(searchText As String)

    ''' <summary>
    ''' Slice 0093-08: the search filter of the tree turned on, changed or went off (a search ran, the text dropped under 3 characters, the
    ''' search band closed). <see cref="SearchFinished"/> fires only when a search runs; this one also covers the end of it. A host that
    ''' counts the rows on screen reads <see cref="SearchFilterActive"/> / <see cref="IsShownBySearch"/> when it fires.
    ''' </summary>
    Public Event SearchFilterChanged()
End Class
