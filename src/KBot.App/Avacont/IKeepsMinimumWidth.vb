''' <summary>
''' SLICE-AV10-02: a modal window that is never made narrower than its MinimumSize, however little room the main window
''' has: it then reaches past the edge of the area of the pages. Its height is still cut to the space under the ribbon,
''' as for every modal window.
''' </summary>
Friend Interface IKeepsMinimumWidth
End Interface
