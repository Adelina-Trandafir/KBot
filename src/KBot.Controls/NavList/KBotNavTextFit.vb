Option Strict On
Imports System.Drawing

''' <summary>
''' One row of <see cref="KBotNavList.MeasureTextFit"/> (slice 0066-04): what the caption of one
''' button needs, against what the painter gives it. Plain data, no behaviour.
''' </summary>
Public NotInheritable Class KBotNavTextFit

    Public Sub New(k_key As String, k_textLength As Integer, k_selected As Boolean, k_slot As Rectangle,
                   k_availableWidth As Integer, k_neededWidth As Integer, k_neededSemiboldWidth As Integer,
                   k_font As String, k_contentWidth As Integer)
        Key = k_key
        TextLength = k_textLength
        Selected = k_selected
        Slot = k_slot
        AvailableWidth = k_availableWidth
        NeededWidth = k_neededWidth
        NeededSemiboldWidth = k_neededSemiboldWidth
        FontName = k_font
        ContentWidth = k_contentWidth
    End Sub

    ''' <summary>The key of the item.</summary>
    Public ReadOnly Property Key As String

    ''' <summary>The number of characters of the caption (the caption itself stays out of the report: it carries diacritics).</summary>
    Public ReadOnly Property TextLength As Integer

    ''' <summary>True for the selected item, drawn semibold.</summary>
    Public ReadOnly Property Selected As Boolean

    ''' <summary>The slot of the button in the bar's client coordinates.</summary>
    Public ReadOnly Property Slot As Rectangle

    ''' <summary>The width of the rectangle the caption is drawn in (after the icon, before the badge, inside the paddings).</summary>
    Public ReadOnly Property AvailableWidth As Integer

    ''' <summary>The width the caption needs in the font it is drawn in.</summary>
    Public ReadOnly Property NeededWidth As Integer

    ''' <summary>The width the caption would need if the item were selected (semibold).</summary>
    Public ReadOnly Property NeededSemiboldWidth As Integer

    ''' <summary>The font the caption is drawn in, as "name size".</summary>
    Public ReadOnly Property FontName As String

    ''' <summary>The width this button asks for when it sizes itself to its content (AutoSize).</summary>
    Public ReadOnly Property ContentWidth As Integer

    ''' <summary>True when the painter puts an ellipsis on the caption as it is drawn now.</summary>
    Public ReadOnly Property Truncated As Boolean
        Get
            Return NeededWidth > AvailableWidth
        End Get
    End Property

    ''' <summary>True when the caption would be cut once the item is selected (the semibold font is wider).</summary>
    Public ReadOnly Property TruncatedIfSelected As Boolean
        Get
            Return NeededSemiboldWidth > AvailableWidth
        End Get
    End Property

    ''' <summary>The width the SLOT would need so that the caption fits as it is drawn now (slot width plus the missing px, 0 when it fits).</summary>
    Public ReadOnly Property MissingWidth As Integer
        Get
            Return Math.Max(0, Math.Max(NeededWidth, NeededSemiboldWidth) - AvailableWidth)
        End Get
    End Property

End Class
