Option Strict On
Imports System.ComponentModel
Imports System.Drawing

''' <summary>
''' Setările eticheteti plutitoare de celulă a <see cref="KBotDataView"/> (slice 0028) —
''' „obiectul de tooltip” expus de grilă, prin <see cref="KBotDataView.CellTooltip"/>.
'''
''' Grila afișează eticheta prin KBotToolTip. Proprietățile se pot
''' autoriza din grila de proprietăți a designerului (obiect imbricat, serializat pe conținut),
''' fără ca designerul să încerce vreodată să instanțieze o fereastră.
'''
''' <para><b>Culorile goale înseamnă „din temă”</b>, ca peste tot în K-BOT: grila le rezolvă la
''' pictare din schema activă, iar o culoare pusă explicit câștigă. Perechile
''' ShouldSerialize/Reset sunt obligatorii — vezi regula casei despre valorile rezolvate pe care
''' Visual Studio le îngheață în <c>.Designer.vb</c>.</para>
''' </summary>
<TypeConverter(GetType(ExpandableObjectConverter))>
Public NotInheritable Class KBotCellTooltipOptions

    Private _enabled As Boolean = True
    Private _delay As Integer = 450
    Private _maxWidth As Integer = 480
    Private _backColor As Color = Color.Empty
    Private _foreColor As Color = Color.Empty
    Private _borderColor As Color = Color.Empty
    Private _font As Font = Nothing
    Private _cornerRadius As Integer = 4
    Private _overlayCell As Boolean = True

    ''' <summary>Grila care ne deține — ca o schimbare de setare să repicteze/închidă eticheta.</summary>
    Friend Property Owner As KBotDataView

    ''' <summary>
    ''' Eticheta apare deloc? Implicit True. Stinsă, o celulă tăiată rămâne tăiată — ceea ce e
    ''' alegerea corectă pentru o grilă cu coloane oricum auto-dimensionate.
    ''' </summary>
    <Category("K-BOT")>
    <Description("Afișează eticheta plutitoare peste celulele al căror text nu încape.")>
    <DefaultValue(True)>
    Public Property Enabled As Boolean
        Get
            Return _enabled
        End Get
        Set(value As Boolean)
            If _enabled = value Then Return
            _enabled = value
            If Not _enabled Then Owner?.CancelCellTooltip()
        End Set
    End Property

    ''' <summary>
    ''' Eticheta se așază EXACT PESTE celulă — același colț stânga-sus, aceeași înălțime cât
    ''' timp textul încape pe un rând — și se întinde spre dreapta până la marginea grilei, ca și
    ''' cum celula însăși s-ar fi lățit. Ce nu încape nici așa coboară pe rânduri noi, tot de la
    ''' colțul stânga-sus al celulei. Implicit True.
    '''
    ''' <para>Stinsă, eticheta revine la purtarea de balon: sub celulă, lată cât
    ''' <see cref="MaxWidth"/>, întoarsă deasupra dacă n-are loc. <see cref="MaxWidth"/> NU se aplică
    ''' peste celulă — acolo marginea din dreapta a grilei e singura limită.</para>
    ''' </summary>
    <Category("K-BOT")>
    <Description("Eticheta stă peste celulă și se întinde până la marginea grilei. Stinsă = balon sub celulă.")>
    <DefaultValue(True)>
    Public Property OverlayCell As Boolean
        Get
            Return _overlayCell
        End Get
        Set(value As Boolean)
            If _overlayCell = value Then Return
            _overlayCell = value
            ' O etichetă deja ieșită a fost așezată după regula veche — se închide, nu se mută.
            Owner?.CancelCellTooltip()
        End Set
    End Property

    ''' <summary>Cât stă cursorul pe celulă înainte să iasă eticheta (ms). Implicit 450.</summary>
    <Category("K-BOT")>
    <Description("Întârzierea (ms) după care apare eticheta. Implicit 450.")>
    <DefaultValue(450)>
    Public Property Delay As Integer
        Get
            Return _delay
        End Get
        Set(value As Integer)
            _delay = Math.Max(1, value)
        End Set
    End Property

    ''' <summary>
    ''' Lățimea maximă (px) a etichetei. Un text mai lung se rupe pe mai multe rânduri, nu se
    ''' taie: eticheta există tocmai ca să arate ce nu încăpea.
    ''' </summary>
    <Category("K-BOT")>
    <Description("Lățimea maximă (px) a etichetei; peste ea, textul se rupe pe rânduri. Implicit 480.")>
    <DefaultValue(480)>
    Public Property MaxWidth As Integer
        Get
            Return _maxWidth
        End Get
        Set(value As Integer)
            _maxWidth = Math.Max(80, value)
        End Set
    End Property

    ''' <summary>Fundalul etichetei. Gol (implicit) = din schema activă.</summary>
    <Category("K-BOT")>
    <Description("Fundalul etichetei. Gol = culoarea din schema activă.")>
    Public Property BackColor As Color
        Get
            Return _backColor
        End Get
        Set(value As Color)
            _backColor = value
        End Set
    End Property

    Private Function ShouldSerializeBackColor() As Boolean
        Return _backColor <> Color.Empty
    End Function

    Private Sub ResetBackColor()
        _backColor = Color.Empty
    End Sub

    ''' <summary>Culoarea textului. Gol (implicit) = din schema activă.</summary>
    <Category("K-BOT")>
    <Description("Culoarea textului din etichetă. Gol = culoarea din schema activă.")>
    Public Property ForeColor As Color
        Get
            Return _foreColor
        End Get
        Set(value As Color)
            _foreColor = value
        End Set
    End Property

    Private Function ShouldSerializeForeColor() As Boolean
        Return _foreColor <> Color.Empty
    End Function

    Private Sub ResetForeColor()
        _foreColor = Color.Empty
    End Sub

    ''' <summary>Culoarea conturului. Gol (implicit) = din schema activă.</summary>
    <Category("K-BOT")>
    <Description("Culoarea conturului etichetei. Gol = culoarea din schema activă.")>
    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
        End Set
    End Property

    Private Function ShouldSerializeBorderColor() As Boolean
        Return _borderColor <> Color.Empty
    End Function

    Private Sub ResetBorderColor()
        _borderColor = Color.Empty
    End Sub

    ''' <summary>
    ''' Fontul etichetei. <c>Nothing</c> (implicit) = fontul CELULEI, ceea ce e și ideea: eticheta
    ''' arată același text, cu aceleași litere, doar întreg.
    ''' </summary>
    <Category("K-BOT")>
    <Description("Fontul etichetei. Nesetat = fontul celulei peste care stă cursorul.")>
    Public Property Font As Font
        Get
            Return _font
        End Get
        Set(value As Font)
            _font = value
        End Set
    End Property

    Private Function ShouldSerializeFont() As Boolean
        Return _font IsNot Nothing
    End Function

    Private Sub ResetFont()
        _font = Nothing
    End Sub

    ''' <summary>Raza colțurilor rotunjite (px). Implicit 4; 0 = colțuri drepte.</summary>
    <Category("K-BOT")>
    <Description("Raza colțurilor etichetei (px). 0 = colțuri drepte.")>
    <DefaultValue(4)>
    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = Math.Max(0, value)
        End Set
    End Property

    Public Overrides Function ToString() As String
        Return If(_enabled, "Pornit", "Stins")
    End Function

End Class
