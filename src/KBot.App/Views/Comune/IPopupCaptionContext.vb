''' <summary>
''' Slice 0113-05: a modal window that works on its own year, source or subunit. While it is maximised the caption bar of
''' the application shows these in place of its own (shown only: the list does not open). A selector the window has on its
''' OWN caption bar needs nothing here: it is taken from that bar and can be picked.
''' </summary>
Friend Interface IPopupCaptionContext

    ''' <summary>The year the window works on; Nothing = the one the bar shows.</summary>
    ReadOnly Property CaptionYear As Integer?

    ''' <summary>The sector+source the window works on; empty = the one of <see cref="CaptionSubunitId"/>, else the one the bar shows.</summary>
    ReadOnly Property CaptionSs As String

    ''' <summary>The subunit the window works on; Nothing = none chosen.</summary>
    ReadOnly Property CaptionSubunitId As Integer?

End Interface
