Option Strict On
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Linq
Imports System.Drawing
Imports KBot.Common

''' <summary>
''' Un element al unui <see cref="CustomPopup"/>: fie un rând (cheie, text, pictogramă,
''' <see cref="Enabled"/>), fie un separator (<see cref="IsSeparator"/>), niciodată amândouă.
'''
''' UN SINGUR tip poartă ambele roluri, ca la <c>KBotNavItem</c> și din exact același motiv: două
''' tipuri într-o colecție ordonată ar cere un editor de colecții propriu, iar un editor propriu ar
''' cere un assembly de design-time compilat pe Microsoft.WinForms.Designer.SDK. Prețul e
''' <see cref="IsSeparator"/> ca steag și un <see cref="ToString"/> care face diferența vizibilă.
'''
''' <para><b>Textul poartă litera de acces.</b> «&amp;Salvează» se desenează «Salvează» cu S
''' subliniat și răspunde la tasta S; «&amp;&amp;» e un ampersand literal. Regula e a Windows-ului
''' și stă în <see cref="PopupMnemonic"/>.</para>
'''
''' Elementul NU deține <see cref="Image"/> și nu o eliberează niciodată — e a apelantului sau a
''' resurselor formularului, exact ca la <c>KBotNavItem.Image</c> și <c>KBotCaptionBar.IconImage</c>.
''' </summary>
Public NotInheritable Class CustomPopupItem

    ''' <summary>Constructor fără parametri — cerut de editorul de colecții al designerului.</summary>
    Public Sub New()
    End Sub

    ''' <summary>Comoditate pentru cod: rând cu cheie și text.</summary>
    Public Sub New(key As String, text As String)
        Me.New(key, text, Nothing)
    End Sub

    ''' <summary>Comoditate pentru cod: rând cu cheie, text și pictogramă.</summary>
    Public Sub New(key As String, text As String, image As Image)
        ' «Me.» e OBLIGATORIU: VB e case-insensitive, parametrii ar umbri proprietățile și
        ' atribuirea necalificată ar scrie parametrul (capcana din feliile 0010 / 0019).
        Me.Key = key
        Me.Text = If(text, String.Empty)
        Me.Image = image
    End Sub

    ''' <summary>Separator: o linie fină, neselectabilă, care nu răspunde nici la mouse nici la taste.</summary>
    Public Shared Function Separator() As CustomPopupItem
        Return New CustomPopupItem() With {.IsSeparator = True}
    End Function

    ''' <summary>
    ''' CURSOR: un rând care se TRAGE în loc să se apese (felia 0036-01) — eticheta la stânga,
    ''' șina pe restul lățimii, valoarea la dreapta.
    '''
    ''' <para>E al treilea rol al aceluiași tip, din exact motivul pentru care <see cref="IsSeparator"/>
    ''' e un steag și nu o clasă: mai multe tipuri într-o colecție ordonată ar cere un editor de
    ''' colecții propriu, deci un assembly de design-time.</para>
    '''
    ''' <para><b>Un cursor NU închide meniul.</b> Toată ideea e să vezi efectul în timp ce tragi;
    ''' un meniu care se închide la prima mișcare ar trebui redeschis pentru fiecare pas. De aceea
    ''' cursorul nu trece prin <c>ItemClicked</c>, ci prin <c>SliderValueChanged</c>.</para>
    '''
    ''' <para>Valorile sunt ÎNTREGI, iar apelantul le dă înțelesul (procente, pași de 5, …): un
    ''' cursor cu virgulă ar fi cerut o formatare a valorii pe care meniul n-are de unde s-o
    ''' știe.</para>
    ''' </summary>
    Public Shared Function Slider(key As String, text As String,
                                  minimum As Integer, maximum As Integer, value As Integer) As CustomPopupItem
        If maximum <= minimum Then Throw New ArgumentException(
            "Un cursor cere maximum > minimum.", NameOf(maximum))
        Dim it As New CustomPopupItem() With {
            .Key = key,
            .Text = If(text, String.Empty),
            .IsSlider = True,
            .SliderMinimum = minimum,
            .SliderMaximum = maximum
        }
        it.SliderValue = value       ' prin setter, ca să se limiteze
        Return it
    End Function

    ''' <summary>
    ''' CURSOR cu puncte de OPRIRE: ca <see cref="Slider(String, String, Integer, Integer, Integer)"/>,
    ''' plus o listă de valori la care degetul se lipește când trece pe lângă ele (vezi
    ''' <see cref="SliderSnapPoints"/>). Punctele din afara intervalului se ignoră — nu pot fi
    ''' atinse, deci n-ar fi decât o liniuță desenată degeaba.
    ''' </summary>
    Public Shared Function Slider(key As String, text As String,
                                  minimum As Integer, maximum As Integer, value As Integer,
                                  snapPoints As IEnumerable(Of Integer)) As CustomPopupItem
        Dim it As CustomPopupItem = Slider(key, text, minimum, maximum, value)
        If snapPoints IsNot Nothing Then
            Dim jos As Integer = Math.Min(minimum, maximum)
            Dim sus As Integer = Math.Max(minimum, maximum)
            Dim curate As New List(Of Integer)()
            For Each p As Integer In snapPoints
                If p >= jos AndAlso p <= sus AndAlso Not curate.Contains(p) Then curate.Add(p)
            Next
            curate.Sort()
            it.SliderSnapPoints = curate.ToArray()
        End If
        Return it
    End Function

    ''' <summary>
    ''' Slice 00EF-34: a COMBO row -- one row with a KBot combo box to pick from (no typing); <paramref name="text"/> is the pale text on its face while nothing is picked (not a row of the list). Picking a row closes the
    ''' popup and raises <c>ItemClicked</c> for this item; <see cref="ComboSelectedIndex"/> is then the row picked. It starts with no row
    ''' picked, so picking the first row counts too.
    ''' </summary>
    Public Shared Function Combo(key As String, text As String, rows As IEnumerable(Of String)) As CustomPopupItem
        ArgumentNullException.ThrowIfNull(rows)
        Return New CustomPopupItem() With {
            .Key = key, .Text = If(text, String.Empty), .IsCombo = True, .ComboRows = rows.ToArray()}
    End Function

    ''' <summary>
    ''' Slice 00EF-34: a TEXT row -- one row with a KBot text box showing <paramref name="placeholder"/> in pale text while it is empty (also while it has the focus). ENTER closes the popup and raises <c>ItemClicked</c>
    ''' for this item; <see cref="InputText"/> is then what was written (trimmed, may be empty). <paramref name="digitsOnly"/> keeps
    ''' only 0-9; the range of the number is the caller's to check.
    ''' </summary>
    Public Shared Function TextInput(key As String, text As String, placeholder As String,
                                     maxLength As Integer, digitsOnly As Boolean) As CustomPopupItem
        Return New CustomPopupItem() With {
            .Key = key, .Text = If(text, String.Empty), .IsTextInput = True, .InputPlaceholder = If(placeholder, String.Empty),
            .InputMaxLength = Math.Max(0, maxLength), .InputDigitsOnly = digitsOnly}
    End Function

    <Category("K-BOT")>
    <Description("Identificatorul folosit de SelectedKey / ItemByKey. Trebuie să fie nevid și unic. Ignorat pe separatori.")>
    Public Property Key As String

    <Category("K-BOT")>
    <Description("Textul afișat. Un «&» marchează litera de acces («&Salvează» → S); «&&» e un ampersand literal.")>
    Public Property Text As String

    <Category("K-BOT")>
    <Description("Pictograma desenată la stânga textului. Ignorată pe separatori. Elementul nu o deține și nu o eliberează.")>
    Public Property Image As Image

    <Category("K-BOT"), DefaultValue(False)>
    <Description("Draw this command in italics. Used for closed navigation-history entries.")>
    Public Property Italic As Boolean

    ''' <summary>Borrowed snapshot shown only by a popup in preview-tile mode.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property PreviewImage As Image

    ' Fără perechea asta, editorul de colecții ar scrie «Item.Image = Nothing» pentru FIECARE
    ' element fără pictogramă. Un tip referință n-are <DefaultValue> utilizabil în VB (atributul
    ' primește un string convertit, iar Nothing nu e unul), deci ShouldSerialize/Reset e singurul
    ' fel de a spune «nesetat». Private: TypeDescriptor le găsește după nume, inclusiv nepublice.
    Private Function ShouldSerializeImage() As Boolean
        Return Image IsNot Nothing
    End Function

    Private Sub ResetImage()
        Image = Nothing
    End Sub

    <Category("K-BOT")>
    <Description("False => rândul e desenat șters, nu se poate selecta și litera lui de acces nu răspunde (dar ocupă spațiu).")>
    <DefaultValue(True)>
    Public Property Enabled As Boolean = True

    ''' <summary>
    ''' Slice 0777: a check mark is drawn at the right end of the row -- the state of an option
    ''' (a column shown, the sort in force) seen without opening another window. The popup
    ''' reserves the band only when at least one row is checked. Clicking does NOT flip it: the
    ''' popup closes, and the caller decides what the click means.
    ''' </summary>
    <Category("K-BOT")>
    <Description("True => a check mark is drawn at the right end of the row. A click does not flip it.")>
    <DefaultValue(False)>
    Public Property Checked As Boolean

    ''' <summary>
    ''' Slice 0089-04: a click raises <c>ItemClicked</c> but does NOT close the popup -- for a row that is a tick the operator
    ''' flips several times in one opening (the host flips <see cref="Checked"/> in the handler; the popup repaints). Default
    ''' False: every other row closes the popup as before.
    ''' </summary>
    <Category("K-BOT")>
    <Description("True => un clic ridică ItemClicked dar NU închide meniul (o bifă pe care operatorul o schimbă de mai multe ori).")>
    <DefaultValue(False)>
    Public Property StaysOpen As Boolean

    <Category("K-BOT")>
    <Description("True => linie fină neselectabilă în locul unui rând. Cheia, textul și pictograma sunt ignorate.")>
    <DefaultValue(False)>
    Public Property IsSeparator As Boolean

    ''' <summary>
    ''' Slice 0008-02: the row opens a SUBMENU that the host shows beside it. A chevron is drawn at the
    ''' right end and a click raises <c>ItemClicked</c> WITHOUT closing the popup: the host opens the
    ''' second menu next to <c>RowScreenBounds</c> and closes the popup when that menu closes.
    ''' </summary>
    <Category("K-BOT")>
    <Description("True => a chevron is drawn at the right end of the row and a click keeps the popup open (the host shows a submenu).")>
    <DefaultValue(False)>
    Public Property Submenu As Boolean

    ''' <summary>
    ''' The rows of a SUBMENU the popup opens itself, beside this row, as a second <see cref="CustomPopup"/> with the same look. Used with
    ''' <see cref="Submenu"/> = True. A row picked there closes both menus and raises <c>ItemClicked</c> on the FIRST popup with THAT row
    ''' (the host tells it by its key). Empty = the old way: the host opens its own second menu (<c>RowScreenBounds</c>).
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property SubItems As List(Of CustomPopupItem) = New List(Of CustomPopupItem)()

    <Category("K-BOT")>
    <Description("True => rândul e un CURSOR care se trage, nu un rând care se apasă. Nu închide meniul; ridică SliderValueChanged.")>
    <DefaultValue(False)>
    Public Property IsSlider As Boolean

    <Category("K-BOT")>
    <Description("True => rândul e o listă (combo) din care se alege, fără tastare. Alegerea închide meniul și ridică ItemClicked.")>
    <DefaultValue(False)>
    Public Property IsCombo As Boolean

    <Category("K-BOT")>
    <Description("True => rândul e o casetă de text. Enter închide meniul și ridică ItemClicked.")>
    <DefaultValue(False)>
    Public Property IsTextInput As Boolean

    ''' <summary>True for the combo and text rows: they hold a control, are never highlighted and have no access letter.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property IsInput As Boolean
        Get
            Return IsCombo OrElse IsTextInput
        End Get
    End Property

    ''' <summary>Combo rows: the rows of the list.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property ComboRows As String() = Array.Empty(Of String)()

    ''' <summary>Combo rows: the row picked (-1 = none yet). Read it in <c>ItemClicked</c>.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property ComboSelectedIndex As Integer = -1

    ''' <summary>Text rows: the grey hint of the empty box.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property InputPlaceholder As String = String.Empty

    ''' <summary>Text rows: the longest text (0 = no limit).</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property InputMaxLength As Integer

    ''' <summary>Text rows: only 0-9 stay in the box.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property InputDigitsOnly As Boolean

    ''' <summary>Text rows: what is written (the starting text, then what Enter answered). Read it in <c>ItemClicked</c>.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property InputText As String = String.Empty

    <Category("K-BOT")>
    <Description("Capătul de jos al cursorului. Ignorat dacă IsSlider e False.")>
    <DefaultValue(0)>
    Public Property SliderMinimum As Integer = 0

    <Category("K-BOT")>
    <Description("Capătul de sus al cursorului. Ignorat dacă IsSlider e False.")>
    <DefaultValue(100)>
    Public Property SliderMaximum As Integer = 100

    ''' <summary>
    ''' Valoarea curentă, LIMITATĂ între capete la fiecare scriere. Se limitează în loc să arunce
    ''' fiindcă sursa e o tragere de mouse și o săgeată de tastatură: o excepție la marginea șinei
    ''' ar fi o cădere produsă chiar de folosirea normală a controlului.
    ''' </summary>
    <Category("K-BOT")>
    <Description("Valoarea curentă a cursorului; se limitează singură între SliderMinimum și SliderMaximum.")>
    <DefaultValue(0)>
    Public Property SliderValue As Integer
        Get
            Return _sliderValue
        End Get
        Set(value As Integer)
            Dim jos As Integer = Math.Min(SliderMinimum, SliderMaximum)
            Dim sus As Integer = Math.Max(SliderMinimum, SliderMaximum)
            _sliderValue = Math.Max(jos, Math.Min(sus, value))
        End Set
    End Property
    Private _sliderValue As Integer

    ''' <summary>
    ''' Punctele de OPRIRE ale cursorului: valori la care degetul se lipește când tragerea trece
    ''' la mai puțin de <see cref="SliderSnapTolerance"/> de ele, desenate ca liniuțe pe șină.
    ''' Gol = cursor liber. Sunt ale unui cursor construit din cod (mărimea textului are 100 /
    ''' 110 / 125), nu ale designerului: un tablou de întregi n-are editor de colecții util.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SliderSnapPoints As Integer() = Array.Empty(Of Integer)()

    ''' <summary>
    ''' Cât de aproape (în unități ale cursorului) trebuie să fie degetul de un punct de oprire
    ''' ca să se lipească de el. 3 la un cursor în procente: destul ca «102» să devină «100» fără
    ''' să te lupți cu șina, prea puțin ca 105 să nu mai poată fi ales.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SliderSnapTolerance As Integer = 3

    ''' <summary>
    ''' Valoarea trecută prin punctele de oprire: cel mai apropiat punct aflat în toleranță, sau
    ''' valoarea neschimbată. Pură, ca să poată fi ținută fix fără ecran.
    ''' </summary>
    Public Function SnapSliderValue(value As Integer) As Integer
        Dim puncte As Integer() = SliderSnapPoints
        If puncte Is Nothing OrElse puncte.Length = 0 Then Return value
        Dim celMaiApropiat As Integer = value
        Dim distanta As Integer = Integer.MaxValue
        For Each p As Integer In puncte
            Dim d As Integer = Math.Abs(p - value)
            If d <= SliderSnapTolerance AndAlso d < distanta Then
                distanta = d
                celMaiApropiat = p
            End If
        Next
        Return celMaiApropiat
    End Function

    ''' <summary>Poziția valorii pe șină, 0..1. 0 dacă intervalul e degenerat.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property SliderFraction As Double
        Get
            Dim interval As Integer = SliderMaximum - SliderMinimum
            If interval <= 0 Then Return 0.0
            Return (SliderValue - SliderMinimum) / CDbl(interval)
        End Get
    End Property

    ''' <summary>Sac liber pentru apelant (nu e citit de popup).</summary>
    <Category("K-BOT")>
    <Description("Valoare liberă a apelantului; popup-ul nu o citește niciodată.")>
    Public Property Tag As Object

    ''' <summary>
    ''' Litera de acces derivată din <see cref="Text"/>, sau <see cref="PopupMnemonic.None"/>.
    ''' Un separator și un element dezactivat NU au literă de acces — altfel tasta ar «răspunde»
    ''' fără să se întâmple nimic, care e chiar no-op-ul tăcut interzis de regula casei.
    '''
    ''' Nici o literă care nu se poate TASTA nu contează (vezi <see cref="PopupMnemonic.IsTypable"/>):
    ''' «&amp;Închide» marchează «Î», care nu e nicio tastă, deci n-ar răspunde niciodată. Aici
    ''' răspunsul e cinstit — «nu are literă de acces» — în loc de una care pare să existe.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property Mnemonic As Char
        Get
            ' Un CURSOR n-are literă de acces: litera ALEGE un rând, iar un cursor nu se alege, se
            ' trage. O literă care doar mută evidențierea pe el ar promite o alegere inexistentă.
            If IsSeparator OrElse IsSlider OrElse IsInput OrElse Not Enabled Then Return PopupMnemonic.None
            Dim litera As Char = PopupMnemonic.Extract(Text)
            If Not PopupMnemonic.IsTypable(litera) Then Return PopupMnemonic.None
            Return litera
        End Get
    End Property

    ''' <summary>Ce arată lista din stânga dialogului de colecții.</summary>
    Public Overrides Function ToString() As String
        If IsSeparator Then Return "──────── separator ────────"
        If IsInput Then
            Return If(String.IsNullOrWhiteSpace(Key), "<fără cheie>", Key) & " — " & If(IsCombo, "listă", "casetă") &
                   " «" & PopupMnemonic.Strip(If(Text, String.Empty)) & "»"
        End If
        If IsSlider Then
            Dim cheieCursor As String = If(String.IsNullOrWhiteSpace(Key), "<fără cheie>", Key)
            Return cheieCursor & " — cursor «" & PopupMnemonic.Strip(If(Text, String.Empty)) & "» " &
                   SliderMinimum & "…" & SliderMaximum & " = " & SliderValue
        End If
        Dim cheie As String = If(String.IsNullOrWhiteSpace(Key), "<fără cheie>", Key)
        Dim eticheta As String = PopupMnemonic.Strip(If(Text, String.Empty))
        Dim litera As Char = Mnemonic
        Dim acces As String = If(litera = PopupMnemonic.None, String.Empty, " [" & litera & "]")
        Return cheie & " — «" & eticheta & "»" & acces & If(Enabled, String.Empty, " (dezactivat)")
    End Function

End Class

''' <summary>
''' Colecția ordonată din spatele <see cref="CustomPopup.Items"/>. Orice mutație cere popup-ului
''' să-și recalculeze geometria, ca o editare făcută după construcție (adaugă / șterge /
''' reordonează) să se vadă imediat.
'''
''' Validarea cheilor NU stă aici, din același motiv ca la <c>KBotNavItemCollection</c>: un editor
''' de colecții inserează elementul în clipa în care apeși «Add», cu mult înainte să fi tastat ceva
''' în el. Cheia se validează acolo unde e chiar folosită — <see cref="CustomPopup.SelectedKey"/>
''' și <see cref="CustomPopup.ItemByKey"/> ARUNCĂ pe o cheie necunoscută.
''' </summary>
Public NotInheritable Class CustomPopupItemCollection
    Inherits Collection(Of CustomPopupItem)

    ''' <summary>Popup-ul care deține colecția (Nothing pentru o instanță liberă).</summary>
    Friend Property Owner As CustomPopup

    ' Cei patru mutatori sunt PUNCTE DE INTRARE (codul îi cheamă direct), deci își poartă propriul
    ' Try/Catch. Clasificarea e «frontieră»: loghează și RE-ARUNCĂ — un meniu care pierde tăcut un
    ' element e chiar felul de eșec pe care regula casei îl interzice.
    Protected Overrides Sub InsertItem(index As Integer, item As CustomPopupItem)
        Try
            ArgumentNullException.ThrowIfNull(item)
            MyBase.InsertItem(index, item)
            Owner?.InvalidateLayout()
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopupItemCollection.InsertItem", ex)
            Throw
        End Try
    End Sub

    Protected Overrides Sub SetItem(index As Integer, item As CustomPopupItem)
        Try
            ArgumentNullException.ThrowIfNull(item)
            MyBase.SetItem(index, item)
            Owner?.InvalidateLayout()
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopupItemCollection.SetItem", ex)
            Throw
        End Try
    End Sub

    Protected Overrides Sub RemoveItem(index As Integer)
        Try
            MyBase.RemoveItem(index)
            Owner?.InvalidateLayout()
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopupItemCollection.RemoveItem", ex)
            Throw
        End Try
    End Sub

    Protected Overrides Sub ClearItems()
        Try
            MyBase.ClearItems()
            Owner?.InvalidateLayout()
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopupItemCollection.ClearItems", ex)
            Throw
        End Try
    End Sub

End Class

''' <summary>Elementul ales, plus poziția lui în colecție.</summary>
Public NotInheritable Class CustomPopupItemEventArgs
    Inherits EventArgs

    Public Sub New(item As CustomPopupItem, index As Integer)
        ' Câmpurile din spatele proprietăților ReadOnly: în VB proprietatea în sine nu se poate
        ' atribui nici măcar din constructor (spre deosebire de C#).
        _Item = item
        _Index = index
    End Sub

    ''' <summary>Elementul (niciodată Nothing pentru <c>ItemClicked</c>).</summary>
    Public ReadOnly Property Item As CustomPopupItem

    ''' <summary>Poziția lui în <see cref="CustomPopup.Items"/>.</summary>
    Public ReadOnly Property Index As Integer

End Class
