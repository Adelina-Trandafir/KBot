Option Strict On
Imports System.Collections.Generic

' Slice DISP-05 -- the budget credit orders (dispozitii bugetare; the Access form Disp2020): routes /api/avacont/dispozitii. Plain data, no logic.

''' <summary>A title of the common nomenclator.</summary>
Public NotInheritable Class DispozitieTitluNomenclator
    Public Property Titlu As String = String.Empty
    Public Property Denumire As String = String.Empty
End Class

''' <summary>A classification an order of the subunit may use.</summary>
Public NotInheritable Class DispozitieClasificatie
    Public Property IdClsf As Integer
    Public Property Clsf As String = String.Empty
    Public Property Capitol As String = String.Empty
    Public Property Titlu As String = String.Empty
    Public Property Denumire As String = String.Empty
End Class

''' <summary>What the window needs to write an order of one subunit. <see cref="Ccb"/> = the account of budget credits, i.e. the sector+source.</summary>
Public NotInheritable Class DispozitiiContext
    Public Property IdSubunitate As Integer
    Public Property Subunitate As String = String.Empty
    Public Property Ccb As String = String.Empty
    Public Property Capitole As IReadOnlyList(Of String) = New List(Of String)()
    Public Property Titluri As IReadOnlyList(Of DispozitieTitluNomenclator) = New List(Of DispozitieTitluNomenclator)()
    Public Property Clasificatii As IReadOnlyList(Of DispozitieClasificatie) = New List(Of DispozitieClasificatie)()
End Class

''' <summary>One row of the list of orders.</summary>
Public NotInheritable Class DispozitieRand
    Public Property IdDisp As Integer
    Public Property Numar As String = String.Empty
    Public Property Data As Date?
    Public Property Cap As String = String.Empty
    Public Property Ccb As String = String.Empty
    Public Property Suma As Decimal
    ''' <summary>How many titles the order has.</summary>
    Public Property Titluri As Integer
    ''' <summary>How many of them are linked to a bank statement line.</summary>
    Public Property TitluriLegate As Integer
End Class

''' <summary>The bank statement line a title is linked to.</summary>
Public NotInheritable Class DispozitieExtras
    Public Property IdFxe As Integer
    Public Property NrDoc As String = String.Empty
    Public Property Data As Date?
    Public Property Suma As Decimal
End Class

''' <summary>The amount of one classification under a title.</summary>
Public NotInheritable Class DispozitieLinie
    ''' <summary>0 = a new line.</summary>
    Public Property IdLinie As Integer
    Public Property IdClsf As Integer
    Public Property Clsf As String = String.Empty
    Public Property Denumire As String = String.Empty
    Public Property Valoare As Decimal
    Public Property Explicatie As String = String.Empty
End Class

''' <summary>One title of an order. <see cref="Suma"/> is read from the server, which computes it from the lines.</summary>
Public NotInheritable Class DispozitieTitlu
    ''' <summary>0 = a new title.</summary>
    Public Property IdTitlu As Integer
    Public Property Titlu As String = String.Empty
    Public Property Denumire As String = String.Empty
    Public Property Suma As Decimal
    ''' <summary>Empty (or still the default text) = the server writes «DESCHIDERE CR. ...» / «RETRAGERE CR. ...».</summary>
    Public Property Explicatie As String = String.Empty
    ''' <summary>Nothing = not linked. Read only: linking has its own calls.</summary>
    Public Property Extras As DispozitieExtras
    Public Property Linii As List(Of DispozitieLinie) = New List(Of DispozitieLinie)()
End Class

''' <summary>One budget credit order.</summary>
Public NotInheritable Class Dispozitie
    ''' <summary>0 = a new order.</summary>
    Public Property IdDisp As Integer
    Public Property IdSubunitate As Integer
    Public Property Numar As String = String.Empty
    Public Property Data As Date
    Public Property Cap As String = String.Empty
    ''' <summary>Set by the server; never sent.</summary>
    Public Property Ccb As String = String.Empty
    Public Property Titluri As List(Of DispozitieTitlu) = New List(Of DispozitieTitlu)()
End Class

''' <summary>A «DB» statement line with no link, and what the server found about it.</summary>
Public NotInheritable Class DispozitieLinieExtras
    Public Property IdFxe As Integer
    Public Property NrDoc As String = String.Empty
    ''' <summary>The order number written in <see cref="NrDoc"/>.</summary>
    Public Property Numar As String = String.Empty
    Public Property Data As Date?
    Public Property Titlu As String = String.Empty
    Public Property Cont As String = String.Empty
    ''' <summary>Nothing = the line has no single positive amount.</summary>
    Public Property Suma As Decimal?
    ''' <summary>0 = the statement has no known subunit.</summary>
    Public Property IdSubunitate As Integer
    Public Property Ccb As String = String.Empty
    ''' <summary>The order with this number; 0 = none, or more than one.</summary>
    Public Property IdDisp As Integer
    ''' <summary>The title of that order the line is for; 0 = none.</summary>
    Public Property IdTitlu As Integer
    ''' <summary>Only for a line to confirm: the date written on the order.</summary>
    Public Property DataDispozitie As Date?
    ''' <summary>Why the line is not linked (Romanian, from the server); empty for a linked one.</summary>
    Public Property Mesaj As String = String.Empty
End Class

''' <summary>A title of an order that is in the bank statements but not in K-BOT.</summary>
Public NotInheritable Class DispozitieNouaTitlu
    Public Property Titlu As String = String.Empty
    Public Property Suma As Decimal?
    Public Property IdFxe As Integer
End Class

''' <summary>An order found only in the bank statements: what the window fills in before the operator writes the classifications.</summary>
Public NotInheritable Class DispozitieNoua
    Public Property Numar As String = String.Empty
    Public Property Data As Date?
    Public Property Ccb As String = String.Empty
    Public Property IdSubunitate As Integer
    Public Property Titluri As IReadOnlyList(Of DispozitieNouaTitlu) = New List(Of DispozitieNouaTitlu)()
End Class

''' <summary>The «DB» statement lines with no link, sorted by the server.</summary>
Public NotInheritable Class DispozitiiLegare
    ''' <summary>False = the database has no tables for the orders (not an Avacont accounting database): nothing to show.</summary>
    Public Property Activ As Boolean = True
    ''' <summary>Linked by this call.</summary>
    Public Property Legate As IReadOnlyList(Of DispozitieLinieExtras) = New List(Of DispozitieLinieExtras)()
    ''' <summary>Everything fits but the date: the operator decides.</summary>
    Public Property DeConfirmat As IReadOnlyList(Of DispozitieLinieExtras) = New List(Of DispozitieLinieExtras)()
    Public Property Nepotrivite As IReadOnlyList(Of DispozitieLinieExtras) = New List(Of DispozitieLinieExtras)()
    Public Property FaraDispozitie As IReadOnlyList(Of DispozitieNoua) = New List(Of DispozitieNoua)()
End Class

''' <summary>What a save of an order answers.</summary>
Public NotInheritable Class DispozitieSalvata
    Public Property IdDisp As Integer
    ''' <summary>The waiting lines of the saved order that were linked, and the others still to look at.</summary>
    Public Property Legare As DispozitiiLegare = New DispozitiiLegare()
End Class
