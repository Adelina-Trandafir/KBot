Option Strict On
Imports System.Collections.Generic

' Slice AV03-06: the accounting documents of a pay roll as the server gives them (routes/avacont/introducere_date/salarii/documente_rute.py).

''' <summary>
''' A row of an operations table: of a new document, a row of the pay roll still to be booked (<see cref="Id"/> = the row; <see cref="AlteDoc"/> and
''' <see cref="Rest"/> filled); of a saved document, an operation (<see cref="Id"/> = the operation; <see cref="Curent"/> filled).
''' </summary>
Public NotInheritable Class SalariiLinieDocument
    Public Property Id As Integer
    ''' <summary>The row of the pay roll an operation of a saved document is tied to.</summary>
    Public Property IdRand As Integer?
    Public Property Clasificatie As String = String.Empty
    Public Property Explicatie As String = String.Empty
    Public Property ContDebit As String = String.Empty
    Public Property ContDebitDenumire As String = String.Empty
    Public Property PartDebit As String = String.Empty
    Public Property PartDebitDenumire As String = String.Empty
    Public Property ContCredit As String = String.Empty
    Public Property ContCreditDenumire As String = String.Empty
    Public Property PartCredit As String = String.Empty
    Public Property PartCreditDenumire As String = String.Empty
    ''' <summary>The amount of the row in the pay roll.</summary>
    Public Property Stat As Decimal?
    ''' <summary>What other documents already hold on the row.</summary>
    Public Property AlteDoc As Decimal
    ''' <summary>What is left to book on the row (new document).</summary>
    Public Property Rest As Decimal
    ''' <summary>The amount booked by the document: typed for a new one, of the operation for a saved one.</summary>
    Public Property Curent As Decimal
    ''' <summary>The row is taken into the new document.</summary>
    Public Property Ales As Boolean
End Class

''' <summary>A saved document of the pay roll, of one kind.</summary>
Public NotInheritable Class SalariiDocument
    Public Property IdDocument As Integer
    Public Property IdNota As Integer
    Public Property NumarNC As Integer
    ''' <summary>The year of its note.</summary>
    Public Property An As Integer
    Public Property Numar As String = String.Empty
    Public Property Data As Date
    Public Property FelDocument As String = String.Empty
    ''' <summary>The journal and the department of its first operation.</summary>
    Public Property IdJurnal As Integer?
    Public Property Compartiment As String = String.Empty
    Public Property Operatii As IReadOnlyList(Of SalariiLinieDocument) = New List(Of SalariiLinieDocument)()
End Class

Public NotInheritable Class SalariiNota
    Public Property IdNota As Integer
    Public Property Numar As Integer
End Class

Public NotInheritable Class SalariiJurnal
    Public Property Id As Integer
    Public Property Cod As String = String.Empty
    Public Property Denumire As String = String.Empty
End Class

''' <summary>One kind (ANG, VA, PC, PN) of a pay roll: what is left to book, its documents, and the lists of the box of a new document.</summary>
Public NotInheritable Class SalariiDocumente
    Public Property IdStat As Integer
    Public Property Fel As String = String.Empty
    Public Property Zecimale As Integer
    ''' <summary>Why no document can be added (a pay roll of an earlier year); empty when one can.</summary>
    Public Property RefuzNou As String = String.Empty
    Public Property Nou As IReadOnlyList(Of SalariiLinieDocument) = New List(Of SalariiLinieDocument)()
    Public Property Documente As IReadOnlyList(Of SalariiDocument) = New List(Of SalariiDocument)()
    Public Property Note As IReadOnlyList(Of SalariiNota) = New List(Of SalariiNota)()
    Public Property Jurnale As IReadOnlyList(Of SalariiJurnal) = New List(Of SalariiJurnal)()
    Public Property Compartimente As IReadOnlyList(Of String) = New List(Of String)()
End Class

''' <summary>An operation of a document being changed: the amount it had and the one asked; 0 = the operation is given up.</summary>
Public NotInheritable Class SalariiOperatieCerere
    Public Property IdOper As Integer
    Public Property Vechi As Decimal
    Public Property Suma As Decimal
End Class

''' <summary>
''' A document to save: its header and the chosen rows. Either an existing note (<see cref="IdNota"/>) or a number. With <see cref="IdDocument"/> a saved
''' document is changed: all of its operations are in <see cref="Operatii"/> and <see cref="Randuri"/> holds only the rows added.
''' </summary>
Public NotInheritable Class SalariiDocumentCerere
    Public Property IdStat As Integer
    ''' <summary>The saved document being changed; Nothing = a new one.</summary>
    Public Property IdDocument As Integer?
    Public Property Operatii As IReadOnlyList(Of SalariiOperatieCerere) = New List(Of SalariiOperatieCerere)()
    Public Property Fel As String = String.Empty
    ''' <summary>The work year.</summary>
    Public Property An As Integer
    Public Property IdNota As Integer?
    Public Property NumarNC As Integer?
    Public Property Numar As String = String.Empty
    Public Property Data As Date
    Public Property FelDocument As String = String.Empty
    Public Property IdJurnal As Integer
    Public Property Compartiment As String = String.Empty
    Public Property Randuri As IReadOnlyList(Of SalariiLinieDocument) = New List(Of SalariiLinieDocument)()
End Class
