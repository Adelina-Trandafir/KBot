Option Strict On
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' THE rule for the size of an input field -- text box, text field, combo box, date box (slice
''' 0066-04). No field control has a sizing rule of its own: each one asks here, and a new one only
''' has to call this too.
'''
''' <para><b>The height</b> is given by the place (the table row, the designer), the same for every
''' kind of field; no field goes under <see cref="MinimumHeight"/>: one line of its own text plus
''' <see cref="AirLogical"/> px of air, scaled.</para>
'''
''' <para><b>The answer to «how much room do you need?»</b> (<see cref="PreferredSize"/>, what a
''' table and the form fit read): that minimum height, and the width only when it is the field's
''' own. A field stretched by its cell has no width of its own -- its current width IS the cell, so
''' answering with it tells the table «I need exactly what you gave me» and a fixed column can never
''' come back from a growth. Measured twice: a text field kept a 180 px column at 297, a combo box
''' kept a column authored for 133 px at 200.</para>
'''
''' <para><b>Why it exists.</b> Each control had its own idea: the combo box forced the height its
''' font gave and ignored the row and the designer, the date box named no minimum at all, and the
''' width answer was copied in some and missing in others.</para>
''' </summary>
Public Module FieldMetrics

    ''' <summary>The air around one text line, logical px at 96 dpi (the outline and a little room).</summary>
    Public Const AirLogical As Integer = 6

    ''' <summary>
    ''' The lowest a field may be, in device px: its text line plus the air. A field whose own
    ''' padding and outline take more than the common air gets that instead; they are not added on
    ''' top of it, so fields with the same font come out alike.
    ''' </summary>
    ''' <param name="k_field">The field; its font and its DPI decide.</param>
    ''' <param name="k_textPadding">The field's own vertical air round the text, top + bottom, device px.</param>
    ''' <param name="k_outline">The thickness of its outline, one side, device px.</param>
    Public Function MinimumHeight(k_field As Control, Optional k_textPadding As Integer = 0, Optional k_outline As Integer = 0) As Integer
        ArgumentNullException.ThrowIfNull(k_field)
        Dim k_own As Integer = Math.Max(0, k_textPadding) + 2 * Math.Max(0, k_outline)
        Return k_field.Font.Height + Math.Max(ThemeShapes.ScaleDpi(k_field, AirLogical), k_own)
    End Function

    ''' <summary>
    ''' What a field answers in <c>GetPreferredSize</c>: width 0 when the cell stretches it (dock
    ''' Fill, Top or Bottom), its own width otherwise; height <see cref="MinimumHeight"/>.
    ''' </summary>
    Public Function PreferredSize(k_field As Control, Optional k_textPadding As Integer = 0, Optional k_outline As Integer = 0) As Size
        ArgumentNullException.ThrowIfNull(k_field)
        Dim k_stretched As Boolean = k_field.Dock = DockStyle.Fill OrElse k_field.Dock = DockStyle.Top OrElse k_field.Dock = DockStyle.Bottom
        Return New Size(If(k_stretched, 0, k_field.Width), MinimumHeight(k_field, k_textPadding, k_outline))
    End Function

End Module
