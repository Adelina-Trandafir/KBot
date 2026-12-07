Option Strict On

''' <summary>
''' Which button a <see cref="KBotColumnType.Button"/> column shows (slice 0010-09).
''' </summary>
Public Enum KBotButtonKind

    ''' <summary>The button as the other Button properties of the column describe it (default).</summary>
    Custom = 0

    ''' <summary>
    ''' The standard delete button of K-BOT, the same in every grid: the glyph «✕», filling the whole cell (no margin, no padding, no
    ''' border), flat so it shows the colour of the row it sits on, a wash of the theme's error colour and the hand cursor while the mouse
    ''' is over it. The other Button properties of the column are ignored.
    ''' </summary>
    Delete = 1

    ''' <summary>
    ''' The standard synchronise button of K-BOT (slice 0097-15), the sister of <see cref="Delete"/>: no caption, the column's
    ''' <see cref="KBotDataColumn.ButtonImage"/> filling the whole cell, flat so it shows the colour of the row it sits on, a wash of the
    ''' theme's accent colour and the hand cursor while the mouse is over it. The other Button properties of the column (except the picture) are ignored.
    ''' </summary>
    Sync = 2

    ''' <summary>
    ''' The standard row-options button of K-BOT (slice SC01-07): three parallel horizontal lines, the whole cell (no margin, no padding,
    ''' no border), flat, a wash of the theme's accent colour and the hand cursor while the mouse is over it. The host opens its menu
    ''' from <c>ButtonClick</c>. The other Button properties of the column are ignored.
    ''' </summary>
    Options = 3

End Enum
