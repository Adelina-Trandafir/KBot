Option Strict On
Imports System.Drawing

''' <summary>
''' Argumentele evenimentului <c>GroupFormatting</c> (slice 0029) — ridicat O DATĂ pentru fiecare
''' bandă de grup pictată, antet sau subsol, ÎNAINTEA desenului ei.
'''
''' <para>Nivelul (<see cref="KBotGroupLevel"/>) spune cum arată TOATE grupurile lui; asta spune
''' cum arată UNUL. Aici se colorează grupul care iese din tipar — luna cu depășire pe roșu,
''' capitolul fără plăți pe gri — iar <see cref="Caption"/> se poate rescrie cu totul când șablonul
''' nivelului nu ajunge.</para>
'''
''' <para>ATENȚIE: instanța e REFOLOSITĂ de control pentru fiecare bandă pictată. Handler-ul NU
''' are voie să o rețină după ieșirea din event.</para>
''' </summary>
Public NotInheritable Class KBotGroupFormattingEventArgs
    Inherits EventArgs

    ''' <summary>Antet sau subsol de grup (niciodată <c>Data</c>).</summary>
    Public ReadOnly Property BandKind As KBotGroupBandKind
        Get
            Return _bandKind
        End Get
    End Property
    Private _bandKind As KBotGroupBandKind

    ''' <summary>Nivelul căruia îi aparține banda (0 = cel dinafară).</summary>
    Public ReadOnly Property Level As Integer
        Get
            Return _level
        End Get
    End Property
    Private _level As Integer

    ''' <summary>Definiția nivelului — pentru citirea proprietăților lui.</summary>
    Public ReadOnly Property GroupLevel As KBotGroupLevel
        Get
            Return _groupLevel
        End Get
    End Property
    Private _groupLevel As KBotGroupLevel

    ''' <summary>Valoarea BRUTĂ a grupului (cea din celulă, neformatată).</summary>
    Public ReadOnly Property Value As Object
        Get
            Return _value
        End Get
    End Property
    Private _value As Object

    ''' <summary>Valoarea grupului așa cum se AFIȘEAZĂ (formatată ca celulele coloanei).</summary>
    Public ReadOnly Property DisplayValue As String
        Get
            Return _displayValue
        End Get
    End Property
    Private _displayValue As String

    ''' <summary>Câte rânduri de date are grupul (inclusiv cele ale sub-grupurilor lui).</summary>
    Public ReadOnly Property RowCount As Integer
        Get
            Return _rowCount
        End Get
    End Property
    Private _rowCount As Integer

    ''' <summary>Grupul e strâns acum?</summary>
    Public ReadOnly Property Collapsed As Boolean
        Get
            Return _collapsed
        End Get
    End Property
    Private _collapsed As Boolean

    ''' <summary>Titlul benzii, deja compus din șablonul nivelului. Se poate rescrie.</summary>
    Public Property Caption As String

    ''' <summary>Fundalul benzii (implicit: al nivelului, sau al temei).</summary>
    Public Property BackColor As Color

    ''' <summary>Culoarea textului din bandă.</summary>
    Public Property ForeColor As Color

    ''' <summary>Fontul benzii.</summary>
    Public Property Font As Font

    ''' <summary>
    ''' Slice 0097-15. A picture drawn on a HEADER band, between the folding triangle and the title (a status mark). Nothing = none.
    ''' The picture stays the host's: the grid draws it and never disposes it. Shrunk (proportions kept) to fit the band.
    ''' </summary>
    Public Property Image As Image

    ''' <summary>Slice 0097-15. The tooltip of <see cref="Image"/> (empty = none).</summary>
    Public Property ImageTooltip As String

    ''' <summary>Slice 0097-15. Header band, columns with <c>GroupHeaderButton</c>: False = the button of THIS group is drawn faded and does nothing. Default True.</summary>
    Public Property ButtonEnabled As Boolean

    ''' <summary>Slice 0097-15. Header band, columns with <c>GroupHeaderButton</c>: False = no button at all for THIS group. Default True.</summary>
    Public Property ButtonVisible As Boolean

    ''' <summary>Slice 0097-15. The tooltip of the group's header button (empty = none).</summary>
    Public Property ButtonTooltip As String

    ''' <summary>
    ''' Slice 0097-15. Header band: the key of the column from whose left edge the TITLE starts (it then stands over that column, not right after the
    ''' folding triangle and the picture, which stay at the left). Empty (default) or a column that is not on screen = right after them.
    ''' </summary>
    Public Property TitleColumnKey As String

    Private ReadOnly _aggregateStyles As New Dictionary(Of String, KeyValuePair(Of Color, Font))(StringComparer.Ordinal)

    ''' <summary>
    ''' Slice 0097-15. The colour (and, when not Nothing, the font) of the AGGREGATE shown under one column on this header band, instead of the
    ''' band's own (a total that differs from a reference, in red). Only for the band being painted.
    ''' </summary>
    Public Sub SetAggregateStyle(columnKey As String, fore As Color, Optional font As Font = Nothing)
        If String.IsNullOrEmpty(columnKey) Then Throw New ArgumentException("Cheia coloanei este goală.", NameOf(columnKey))
        _aggregateStyles(columnKey) = New KeyValuePair(Of Color, Font)(fore, font)
    End Sub

    ''' <summary>
    ''' Slice 0097-15. Header band: the inner left and right padding (logical px) of the AGGREGATES (totals) drawn on it. -1 (default) = the grid's own 8 px.
    ''' </summary>
    Public Property AggregatePaddingX As Integer

    Private ReadOnly _cellTexts As New Dictionary(Of String, String)(StringComparer.Ordinal)

    ''' <summary>
    ''' Slice 0097-15. Header band: a TEXT drawn under one column, in that column's cell, aligned like the cells of the column (the code, the description and the source
    ''' of an angajament, each in its own column, while its lines leave those cells empty). Only for the band being painted. The title (<see cref="Caption"/>) is
    ''' usually left empty then. A text with a line feed is drawn on TWO lines (the second dimmer): the band should be tall enough (<c>KBotGroupLevel.HeaderHeight</c>).
    ''' </summary>
    Public Sub SetCellText(columnKey As String, text As String)
        If String.IsNullOrEmpty(columnKey) Then Throw New ArgumentException("Cheia coloanei este goală.", NameOf(columnKey))
        _cellTexts(columnKey) = If(text, String.Empty)
    End Sub

    ''' <summary>The text set for a column (see <see cref="SetCellText"/>); False = none.</summary>
    Friend Function TryGetCellText(columnKey As String, ByRef text As String) As Boolean
        Return _cellTexts.TryGetValue(columnKey, text)
    End Function

    ''' <summary>The style set for the aggregate of a column (see <see cref="SetAggregateStyle"/>); False = none, the band's own applies.</summary>
    Friend Function TryGetAggregateStyle(columnKey As String, ByRef fore As Color, ByRef font As Font) As Boolean
        Dim k_style As KeyValuePair(Of Color, Font) = Nothing
        If Not _aggregateStyles.TryGetValue(columnKey, k_style) Then Return False
        fore = k_style.Key
        If k_style.Value IsNot Nothing Then font = k_style.Value
        Return True
    End Function

    ''' <summary>Re-inițializează instanța refolosită înaintea unei noi ridicări.</summary>
    Friend Sub Reset(bandKind As KBotGroupBandKind, level As Integer, groupLevel As KBotGroupLevel,
                     value As Object, displayValue As String, rowCount As Integer, collapsed As Boolean,
                     caption As String, back As Color, fore As Color, font As Font)
        _bandKind = bandKind
        _level = level
        _groupLevel = groupLevel
        _value = value
        _displayValue = displayValue
        _rowCount = rowCount
        _collapsed = collapsed
        Me.Caption = caption
        Me.BackColor = back
        Me.ForeColor = fore
        Me.Font = font
        Image = Nothing
        ImageTooltip = String.Empty
        ButtonEnabled = True
        ButtonVisible = True
        ButtonTooltip = String.Empty
        TitleColumnKey = String.Empty
        AggregatePaddingX = -1
        _aggregateStyles.Clear()
        _cellTexts.Clear()
    End Sub

End Class
