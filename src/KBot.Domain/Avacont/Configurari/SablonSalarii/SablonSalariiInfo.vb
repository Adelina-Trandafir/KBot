Option Strict On
Imports System.Collections.Generic

''' <summary>The kinds of line under a salary-template article (the wire values of <c>TZ_SablonSalariiLinie.Tip</c>).</summary>
Public NotInheritable Class SablonSalariiTipuri
    Private Sub New()
    End Sub

    ''' <summary>An amount kept from the salary (its debit is the credit of the article).</summary>
    Public Const Retinere As String = "RETINERE"
    ''' <summary>The payment of what was kept, to the third party.</summary>
    Public Const Virament As String = "VIRAMENT"
    ''' <summary>Salaries paid in cash.</summary>
    Public Const Numerar As String = "NUMERAR"
End Class

''' <summary>One line under an article (slice AV01-15, <c>TZ_SablonSalariiLinie</c>): base accounts and the fixed partner of each side, if any.</summary>
Public NotInheritable Class SablonSalariiLinieInfo
    ''' <summary>0 = a line not saved yet.</summary>
    Public Property IDL As Integer
    ''' <summary>The number the window gives the line so that a virament can name the retention it pays even when that one is not saved yet (existing line: its id; new line: negative).</summary>
    Public Property Ref As Integer
    ''' <summary>The kind: <see cref="SablonSalariiTipuri"/>.</summary>
    Public Property Tip As String = SablonSalariiTipuri.Retinere
    ''' <summary>For a virament: the <see cref="Ref"/> of the retention it pays (saved as <c>IDLVA</c>); 0 = none.</summary>
    Public Property RefVA As Integer
    Public Property Explicatie As String = String.Empty
    Public Property ContDebit As Integer
    Public Property ContCredit As Integer
    ''' <summary>The fixed partner of the debit side; Nothing = no partner; 0 = a typed code that names no single partner (the server refuses the save).</summary>
    Public Property IdPartDebit As Integer?
    ''' <summary>As <see cref="IdPartDebit"/>, on the credit side.</summary>
    Public Property IdPartCredit As Integer?
    ''' <summary>Medical leave (retentions and viraments only; one per article and kind).</summary>
    Public Property EsteCM As Boolean
End Class

''' <summary>One article of the salary template (slice AV01-15, <c>TZ_SablonSalarii</c>): a classification of the pay roll with its commitment operation and its lines.</summary>
Public NotInheritable Class SablonSalariiArticolInfo
    ''' <summary>0 = an article not saved yet.</summary>
    Public Property IDS As Integer
    Public Property IdSubunitate As Integer
    ''' <summary>Article + paragraph of the pay roll, NN.NN.NN.</summary>
    Public Property Clasificatie As String = String.Empty
    Public Property Explicatie As String = String.Empty
    Public Property ContDebit As Integer
    Public Property ContCredit As Integer
    ''' <summary>The fixed partner of the debit side; Nothing = no partner; 0 = a typed code that names no single partner (the server refuses the save).</summary>
    Public Property IdPartDebit As Integer?
    ''' <summary>As <see cref="IdPartDebit"/>, on the credit side.</summary>
    Public Property IdPartCredit As Integer?
    Public Property Linii As New List(Of SablonSalariiLinieInfo)()
End Class

''' <summary>A subunit the salary templates hang on (its chapter decides the articles).</summary>
Public NotInheritable Class SablonSubunitInfo
    Public Property IdSubunitate As Integer
    Public Property Capitol As String = String.Empty
    ''' <summary>Sector + source (01A ...).</summary>
    Public Property SursaSector As String = String.Empty
    Public Property Denumire As String = String.Empty
    ''' <summary>Slice AV04-02: the unit the subunit was ported from (<c>TZ_Subunitati.IdUnitateAccess</c>); 0 = a subunit made by hand.</summary>
    Public Property IdUnitate As Integer
End Class

''' <summary>One economic classification of the unit (article + paragraph) on one sector+source, offered to a new article (slice AV04-03).</summary>
Public NotInheritable Class SablonSalariiClsfInfo
    ''' <summary>Sector + source (01A ...).</summary>
    Public Property SursaSector As String = String.Empty
    ''' <summary>The article, NN.NN.</summary>
    Public Property Articol As String = String.Empty
    ''' <summary>The paragraph, NN.</summary>
    Public Property Alineat As String = String.Empty
End Class

''' <summary>The articles of the unit database and the lists the window's combos need.</summary>
Public NotInheritable Class SabloaneSalariiCatalog
    Public Property Articole As IReadOnlyList(Of SablonSalariiArticolInfo) = New List(Of SablonSalariiArticolInfo)()
    Public Property Subunitati As IReadOnlyList(Of SablonSubunitInfo) = New List(Of SablonSubunitInfo)()
    Public Property Conturi As IReadOnlyList(Of SablonContInfo) = New List(Of SablonContInfo)()
    Public Property Parteneri As IReadOnlyList(Of SablonPartenerInfo) = New List(Of SablonPartenerInfo)()
    ''' <summary>The account classes the account list is grouped by (slice AV04-03).</summary>
    Public Property Clase As IReadOnlyList(Of ClasaCont) = New List(Of ClasaCont)()
    ''' <summary>The classifications a new article is chosen from (slice AV04-03).</summary>
    Public Property Clasificatii As IReadOnlyList(Of SablonSalariiClsfInfo) = New List(Of SablonSalariiClsfInfo)()
    ''' <summary>The names of the economic classification nomenclature, by six-digit code (slice AV04-03).</summary>
    Public Property NumeClsfE As IReadOnlyDictionary(Of String, String) = New Dictionary(Of String, String)()
End Class
