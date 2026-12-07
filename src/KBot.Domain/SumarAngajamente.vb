' Slice 0097-14 -- the models of the «Sumar angajamente» view: what K-BOT holds for a list of angajamente
' (the server's side) and the row the view shows after it has put it next to FOREXE's export.
' Pure models (no logic that can throw): no Try/Catch, like the other POCOs of this project.

''' <summary>
''' K-BOT's figures for ONE indicator of an angajament (a row of <c>POST /api/forexe/sumar-angajamente</c>): the
''' budget of its classification today (the latest version + its rectifications) and the three totals the «Sumar»
''' view shows.
''' </summary>
Public NotInheritable Class SumarAngajamentKbotRow
    Public Property CodAngajament As String = String.Empty
    ''' <summary>The indicator of the angajament as FOREXE names it («AAB», «AA2», ...), the key of the row next to the code.</summary>
    Public Property CodIndicator As String = String.Empty
    Public Property IdClsf As Integer
    ''' <summary>The dotted classification code; empty when the indicator has none.</summary>
    Public Property Clsf As String = String.Empty
    ''' <summary>Nothing = no budget version covers today (the classification has no budget in K-BOT).</summary>
    Public Property BugetKbot As Decimal?
    Public Property TotalRezervari As Decimal
    Public Property TotalReceptii As Decimal
    Public Property TotalPlati As Decimal
End Class

''' <summary>The whole answer: which of the asked codes exist in K-BOT, and the rows of their indicators.</summary>
Public NotInheritable Class SumarAngajamenteKbot
    ''' <summary>The asked codes that exist in K-BOT (compared without regard to case).</summary>
    Public ReadOnly Property Gasite As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Public ReadOnly Property Randuri As New List(Of SumarAngajamentKbotRow)()
End Class

''' <summary>
''' One line of FOREXE's export «informatii_complete_angajamente_active.xlsx»: an angajament on one indicator. The
''' figures are what the file carries, nothing is derived here.
''' </summary>
Public NotInheritable Class SumarAngajamentFx
    Public Property Nr As Integer
    Public Property Institutie As String = String.Empty
    Public Property CodAngajament As String = String.Empty
    ''' <summary>«Indicator angajament»: AAB, AA2, ... (the key of the row next to the code).</summary>
    Public Property CodIndicatorAng As String = String.Empty
    Public Property Descriere As String = String.Empty
    ''' <summary>The classification as FOREXE writes it: «Cod indicator» (twelve digits).</summary>
    Public Property CodIndicator As String = String.Empty
    Public Property DenumireIndicator As String = String.Empty
    Public Property CodProgram As String = String.Empty
    Public Property CodSector As String = String.Empty
    Public Property CodSursa As String = String.Empty
    Public Property DataCreare As String = String.Empty
    Public Property DataDerulare As String = String.Empty
    Public Property Stare As String = String.Empty
    ''' <summary>«Prevedere bugetara - Credit bugetar - An curent».</summary>
    Public Property CreditBugetar As Decimal
    ''' <summary>«Rezervari definitive - Credit bugetar rezervat definitiv - An curent».</summary>
    Public Property RezervariDefinitive As Decimal
    ''' <summary>Receptii: ani precedenti + an curent.</summary>
    Public Property Receptii As Decimal
    ''' <summary>Plati: Trezor + Non-Trezor, ani precedenti + an curent.</summary>
    Public Property Plati As Decimal
End Class

''' <summary>
''' One VERSION of the list of active angajamente (slice 0097-14): the list as FOREXE reported it the moment it last CHANGED.
''' A check that finds nothing new makes no version; it only moves <see cref="UltimaVerificare"/> of the last one.
''' </summary>
Public NotInheritable Class SumarAngajamenteVersiune
    Public Property IdVersiune As Integer
    ''' <summary>1, 2, 3 ...: counts the changes of the list, not the checks.</summary>
    Public Property NrVersiune As Integer
    ''' <summary>When the change was detected (the moment the version was stored).</summary>
    Public Property DataVersiune As Date
    ''' <summary>The last check that found the list exactly as this version says.</summary>
    Public Property UltimaVerificare As Date
    Public Property NrLinii As Integer
    ''' <summary>What this version changed against the previous one: lines added, lines gone, lines with another figure or text.</summary>
    Public Property Adaugate As Integer
    Public Property Scoase As Integer
    Public Property Modificate As Integer
    Public Property Un As String = String.Empty
End Class

''' <summary>The answer to «store this list»: whether it made a new version, and the version the list is now.</summary>
Public NotInheritable Class SumarAngajamenteSalvare
    ''' <summary>True = something differed from the last version: a new one was stored. False = nothing changed.</summary>
    Public Property Schimbat As Boolean
    Public Property Versiune As SumarAngajamenteVersiune
End Class

''' <summary>One stored version with all its lines (the lines in the shape of the FOREXE export: <c>Nr</c> is only their order here).</summary>
Public NotInheritable Class SumarAngajamenteVersiuneCompleta
    Public Property Versiune As SumarAngajamenteVersiune
    Public ReadOnly Property Linii As New List(Of SumarAngajamentFx)()
End Class
