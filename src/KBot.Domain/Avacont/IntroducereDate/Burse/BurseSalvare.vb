Option Strict On
Imports System.Collections.Generic

' Slices AV20-09 / AV20-10: the save of the operations of the scholarships and taking beneficiaries out of them, as the server takes and gives them
' (routes/avacont/introducere_date/burse/burse_salvare.py). Plain data, no logic.

''' <summary>The evidence document of a save: one row in way A and B (<see cref="IdBursa"/> Nothing), one per beneficiary in way C.</summary>
Public NotInheritable Class BurseRandEvidenta
    Public Property IdBursa As Integer?
    ''' <summary>The accounting note the document goes in (mandatory, positive; a number that does not exist yet opens a new note).</summary>
    Public Property NumarNC As Integer
    Public Property IdNota As Integer?
    Public Property NotaNoua As Boolean?
    Public Property Data As Date
    Public Property Numar As String = String.Empty
End Class

''' <summary>The payment document of a save: one row in way A and B (<see cref="IdBursa"/> Nothing), one per beneficiary in way C.</summary>
Public NotInheritable Class BurseRandPlata
    Public Property IdBursa As Integer?
    Public Property NumarNC As Integer
    Public Property IdNota As Integer?
    Public Property NotaNoua As Boolean?
    Public Property Data As Date
    ''' <summary>The text of the order in way A; in B and C every order takes the explanation of its beneficiary.</summary>
    Public Property Explicatie As String = String.Empty
    ''' <summary>The angajament code and indicator typed for the payment; empty = the ones of the partner.</summary>
    Public Property CodAng As String = String.Empty
    Public Property CodInd As String = String.Empty
End Class

''' <summary>The save of the ticked scholarships of a bank and month.</summary>
Public NotInheritable Class BurseSalveazaCerere
    Public Property IdSubunitate As Integer
    Public Property An As Integer
    Public Property IdLuna As Integer
    Public Property IdBanca As Integer
    Public Property Ids As New List(Of Integer)()
    ''' <summary>«OP / beneficiar»: one order per beneficiary (else one order on the account of the bank, way A).</summary>
    Public Property OpPeBeneficiar As Boolean
    ''' <summary>«Operatii / beneficiar» (only with the first tick): one evidence and one payment per beneficiary, way C.</summary>
    Public Property OperatiiPeBeneficiar As Boolean
    Public Property IdClsf As Integer
    Public Property IdSablonE As Integer
    Public Property IdSablonP As Integer
    ''' <summary>The partner of the bank (ways A and B); Nothing in way C.</summary>
    Public Property IdPartener As Integer?
    Public Property IdCont As Integer?
    Public Property IdLegInd As Integer?
    Public Property Evidente As New List(Of BurseRandEvidenta)()
    Public Property Plati As New List(Of BurseRandPlata)()
    ''' <summary>The codes of the warnings the operator answered «Da» (LUNA_NOUA, PARTENERI_NOI).</summary>
    Public Property Confirmari As New List(Of String)()
End Class

''' <summary>An order the save made; the number is the REAL one.</summary>
Public NotInheritable Class BurseOrdinSalvat
    Public Property IdOP As Integer
    Public Property NrOP As Integer
    Public Property IdOper As Integer
End Class

Public NotInheritable Class BurseSalveazaRezultat
    Public Property NumarNC As Integer
    Public Property Note As New List(Of Integer)()
    Public Property An As Integer
    ''' <summary>A, B or C.</summary>
    Public Property ModDeLucru As String = String.Empty
    Public Property Evidente As Integer
    Public Property Plati As New List(Of BurseOrdinSalvat)()
    Public Property Valoare As Decimal
    ''' <summary>How many beneficiary partners the save created (way C).</summary>
    Public Property ParteneriNoi As Integer
End Class

''' <summary>Beneficiaries to take out of their operations.</summary>
Public NotInheritable Class BurseScoateCerere
    Public Property IdSubunitate As Integer
    Public Property IdLuna As Integer
    Public Property IdBanca As Integer
    Public Property Ids As New List(Of Integer)()
End Class

Public NotInheritable Class BurseScoateRezultat
    Public Property Eliminate As Integer
    Public Property PlatiSterse As Integer
    Public Property EvidenteSterse As Integer
End Class

''' <summary>Slice AV20-12: an operation a bank of a month was operated with (an evidence or a payment), with the rows it covers.</summary>
Public NotInheritable Class BurseOperatie
    Public Property IdOper As Integer
    ''' <summary>E = evidence, P = payment.</summary>
    Public Property Tip As String = String.Empty
    Public Property IdSablon As Integer?
    Public Property IdClsf As Integer?
    Public Property NumarNC As Integer
    Public Property Data As Date?
    Public Property Numar As String = String.Empty
    Public Property Fel As String = String.Empty
    Public Property Valoare As Decimal
    ''' <summary>The text of the order (payment); the explanation of the operation otherwise.</summary>
    Public Property Explicatie As String = String.Empty
    Public Property NrOpMin As Integer?
    Public Property NrOpMax As Integer?
    ''' <summary>How many orders the payment has.</summary>
    Public Property NrOrdine As Integer
    Public Property IdBurse As IReadOnlyList(Of Integer) = New List(Of Integer)()
End Class
