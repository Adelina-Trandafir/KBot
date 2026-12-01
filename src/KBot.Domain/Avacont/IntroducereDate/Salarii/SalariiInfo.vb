Option Strict On
Imports System.Collections.Generic

' Slice AV03-04: the monthly pay roll as the server gives it (routes/avacont/introducere_date/salarii/stat.py).

''' <summary>A form (subchapter) the subunit can have a pay roll on: the functional classification chapter + subchapter.</summary>
Public NotInheritable Class SalariiForma
    Public Property ClsfF As String = String.Empty
    Public Property Denumire As String = String.Empty
End Class

''' <summary>The header of a pay roll. <see cref="IdStat"/> Nothing = not saved yet.</summary>
Public NotInheritable Class SalariiAntet
    Public Property IdStat As Integer?
    Public Property IdSubunitate As Integer
    Public Property ClsfF As String = String.Empty
    Public Property An As Integer
    Public Property Luna As Integer
    Public Property Explicatie As String = String.Empty
    ''' <summary>0 or 2.</summary>
    Public Property Zecimale As Integer
End Class

''' <summary>
''' A saved pay roll in the tree (AV03-06; Access Salarii2019): its amounts of each kind and how much of them is booked. A state is «nimic», «tot»,
''' «partial» or «diferit», computed by the server.
''' </summary>
Public NotInheritable Class SalariiStatArbore
    Public Property Antet As SalariiAntet = New SalariiAntet()
    Public Property FormaDenumire As String = String.Empty
    Public Property Ang As Decimal
    Public Property Va As Decimal
    Public Property Pc As Decimal
    ''' <summary>The one amount of the PN rows (their sum divided by 3).</summary>
    Public Property Pn As Decimal
    ''' <summary>The pay roll has PN amounts: only then the tree shows their node.</summary>
    Public Property ArePn As Boolean
    ''' <summary>The ANG is not covered by PC + PN.</summary>
    Public Property Diferit As Boolean
    Public Property Stare As String = String.Empty
    ''' <summary>Kind (ANG, VA, PC, PN) -> state.</summary>
    Public Property Frunze As IReadOnlyDictionary(Of String, String) = New Dictionary(Of String, String)()
End Class

''' <summary>The forms of the subunit in the year (for a new pay roll) and its saved pay rolls of every year, in the order of the tree.</summary>
Public NotInheritable Class SalariiContext
    Public Property Forme As IReadOnlyList(Of SalariiForma) = New List(Of SalariiForma)()
    Public Property State As IReadOnlyList(Of SalariiStatArbore) = New List(Of SalariiStatArbore)()
End Class

''' <summary>One row of the pay roll. <see cref="Fel"/> is ANG, VA, PC or PN; the key names the template article or line.</summary>
Public NotInheritable Class SalariiRand
    Public Property Cheie As String = String.Empty
    Public Property Fel As String = String.Empty
    Public Property Explicatie As String = String.Empty
    Public Property ContDebit As String = String.Empty
    Public Property ContDebitDenumire As String = String.Empty
    ''' <summary>The code of the debit partner; empty without a partner.</summary>
    Public Property PartDebit As String = String.Empty
    Public Property PartDebitDenumire As String = String.Empty
    Public Property ContCredit As String = String.Empty
    Public Property ContCreditDenumire As String = String.Empty
    ''' <summary>The code of the credit partner; empty without a partner.</summary>
    Public Property PartCredit As String = String.Empty
    Public Property PartCreditDenumire As String = String.Empty
    Public Property Cm As Boolean
    Public Property Suma As Decimal?
    ''' <summary>How many accounting operations are booked on the row.</summary>
    Public Property Operatii As Integer
    ''' <summary>The sum of those operations; Nothing when there are none.</summary>
    Public Property Inregistrat As Decimal?
    ''' <summary>Why the row cannot take an amount; empty when it can.</summary>
    Public Property Eroare As String = String.Empty
End Class

''' <summary>The totals of one article, computed by the server.</summary>
Public NotInheritable Class SalariiTotaluri
    ''' <summary>The VA rows without the medical leave ones.</summary>
    Public Property Va As Decimal
    ''' <summary>All PC rows plus the PN paid from the account of the ANG.</summary>
    Public Property Plati As Decimal
    ''' <summary>The payments are not the amount of the ANG.</summary>
    Public Property Diferit As Boolean
End Class

''' <summary>One article of the pay roll: the first row is the ANG, the others its VA, PC and PN rows.</summary>
Public NotInheritable Class SalariiArticol
    Public Property Ids As Integer
    Public Property Clasificatie As String = String.Empty
    Public Property Explicatie As String = String.Empty
    ''' <summary>Why nothing of the article can be changed; empty when it can.</summary>
    Public Property Eroare As String = String.Empty
    Public Property Randuri As IReadOnlyList(Of SalariiRand) = New List(Of SalariiRand)()
    Public Property Totaluri As SalariiTotaluri = New SalariiTotaluri()
End Class

''' <summary>A template article the pay roll does not offer, with the reason.</summary>
Public NotInheritable Class SalariiLasatAfara
    Public Property Clasificatie As String = String.Empty
    Public Property Explicatie As String = String.Empty
    Public Property Motiv As String = String.Empty
End Class

''' <summary>A loaded pay roll. <see cref="Versiune"/> goes back with every calculation and with the save.</summary>
Public NotInheritable Class SalariiStat
    Public Property Antet As SalariiAntet = New SalariiAntet()
    Public Property Versiune As String = String.Empty
    Public Property Articole As IReadOnlyList(Of SalariiArticol) = New List(Of SalariiArticol)()
    Public Property LasateAfara As IReadOnlyList(Of SalariiLasatAfara) = New List(Of SalariiLasatAfara)()
End Class

''' <summary>What changes when one amount is written.</summary>
Public NotInheritable Class SalariiCalcul
    ''' <summary>Key -> new amount, only for the rows the window must change besides the amount written.</summary>
    Public Property Sume As IReadOnlyDictionary(Of String, Decimal?) = New Dictionary(Of String, Decimal?)()
    Public Property Avertismente As IReadOnlyList(Of String) = New List(Of String)()
    ''' <summary>Article (IDS) -> totals.</summary>
    Public Property Totaluri As IReadOnlyDictionary(Of Integer, SalariiTotaluri) = New Dictionary(Of Integer, SalariiTotaluri)()
    ''' <summary>The question about the booked operations, asked at once; empty when there is none.</summary>
    Public Property Intrebare As String = String.Empty
    ''' <summary>The codes kept when the question is answered «yes», sent back with the save.</summary>
    Public Property Confirmari As IReadOnlyList(Of String) = New List(Of String)()
End Class

''' <summary>The answer of a save.</summary>
Public NotInheritable Class SalariiSalvare
    Public Property IdStat As Integer
    Public Property OperatiiModificate As Integer
    Public Property OperatiiSterse As Integer
    ''' <summary>A notice to show after the save; empty when there is none.</summary>
    Public Property Mesaj As String = String.Empty
End Class
