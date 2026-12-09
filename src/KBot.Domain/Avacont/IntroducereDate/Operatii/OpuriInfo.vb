Option Strict On
Imports System.Collections.Generic

' Slice AV02-10 -- «Ordine de plata» / OP Cod Bare (the Access forms OPuri and OPuri_sub): the orders of payment of a subunit and year. Plain data, no logic.

''' <summary>One row of the list of orders (the Access OPuri_sub).</summary>
Public NotInheritable Class OpuriLinie
    Public Property IdOP As Integer
    ''' <summary>The subunit the order belongs to (slice AV02-16: set by the client, which reads each subunit's list when the title bar is on «Toate»).</summary>
    Public Property IdSubunitate As Integer
    Public Property NrOP As Integer
    Public Property DataOP As Date?
    ''' <summary>Slice OP01-01: the beneficiary partner; the tree groups the orders by it. Nothing = an order with no partner.</summary>
    Public Property IdPartener As Integer?
    Public Property DenPartener As String = String.Empty
    Public Property Valoare As Decimal
    ''' <summary>Slice OP01-01: the kind of beneficiary: F suppliers (the default), B scholarships, S salaries, T transport.</summary>
    Public Property Tip As String = "F"
    ''' <summary>The multiple order (OPME) this order was added to; Nothing = a simple order.</summary>
    Public Property IdOPME As Integer?
    ''' <summary>True when the order sits in an OPME or a bank statement line confirms it: it can no longer be changed or deleted.</summary>
    Public Property Blocat As Boolean
End Class

''' <summary>The orders of the subunit and year, and the number the next order would get (PROVISIONAL: the real one comes back from the save).</summary>
Public NotInheritable Class OpuriLista
    Public Property Opuri As IReadOnlyList(Of OpuriLinie) = New List(Of OpuriLinie)()
    Public Property NumarOP As Integer
End Class

''' <summary>An invoice an order pays («Facturi asociate»).</summary>
Public NotInheritable Class OpuriAlocare
    Public Property IdAlocare As Integer
    ''' <summary>The evidence operation of the invoice; Nothing = an invoice of the previous year kept only as a number.</summary>
    Public Property IdOper As Integer?
    Public Property Numar As String = String.Empty
    Public Property Data As Date?
    Public Property Valoare As Decimal
    ''' <summary>The amount of the order allocated on this invoice.</summary>
    Public Property Platit As Decimal
    ''' <summary>The most this order may pay on the invoice: what is left to pay plus what the order paid already.</summary>
    Public Property Limita As Decimal
    ''' <summary>True for an invoice evidenced in the previous year.</summary>
    Public Property Anterior As Boolean
End Class

''' <summary>One order with the invoices it pays and the open invoices of its beneficiary that it does not pay.</summary>
Public NotInheritable Class OpuriDetalii
    Public Property IdOP As Integer
    ''' <summary>The payment operation; Nothing = an order with no accounting operation.</summary>
    Public Property IdOper As Integer?
    Public Property IdOPME As Integer?
    Public Property NrOP As Integer
    Public Property DataOP As Date?
    Public Property Valoare As Decimal
    Public Property Explicatie As String = String.Empty
    Public Property Documente As String = String.Empty
    Public Property IdPartener As Integer?
    Public Property DenPartener As String = String.Empty
    Public Property CFPartener As String = String.Empty
    Public Property ContBeneficiar As String = String.Empty
    Public Property BBic As String = String.Empty
    Public Property DenUnitate As String = String.Empty
    Public Property CFUnitate As String = String.Empty
    Public Property ContUnitate As String = String.Empty
    Public Property PBic As String = String.Empty
    ''' <summary>Slice OP01-01: the bank of the payer's IBAN (treasury unit or bank, by the IBAN).</summary>
    Public Property BancaPlatitor As String = String.Empty
    ''' <summary>Slice OP01-01: the bank of the beneficiary's IBAN.</summary>
    Public Property BancaBeneficiar As String = String.Empty
    Public Property CodAngajament As String = String.Empty
    Public Property CodIndicator As String = String.Empty
    Public Property CodProgram As String = String.Empty
    Public Property Blocat As Boolean
    ''' <summary>Why the order is locked (Romanian, from the server); empty when it is not.</summary>
    Public Property Motiv As String = String.Empty
    Public Property Asociate As IReadOnlyList(Of OpuriAlocare) = New List(Of OpuriAlocare)()
    Public Property NeasociateCurent As IReadOnlyList(Of FacturaDeschisa) = New List(Of FacturaDeschisa)()
    Public Property NeasociateAnterior As IReadOnlyList(Of FacturaDeschisa) = New List(Of FacturaDeschisa)()
End Class

''' <summary>A classification of the subunit's source with the treasury IBAN of the payer it gives (Access: the list of the payer's accounts).</summary>
Public NotInheritable Class OpuriClasificatie
    Public Property IdClsf As Integer
    Public Property Clsf As String = String.Empty
    Public Property Denumire As String = String.Empty
    ''' <summary>Empty while the subunit has no treasury code (SursaCont).</summary>
    Public Property Iban As String = String.Empty
End Class

''' <summary>The classifications of the source of the subunit, for the payer account of a new order.</summary>
Public NotInheritable Class OpuriClasificatii
    ''' <summary>True when the subunit has no treasury code: no IBAN can be made and an order cannot be added.</summary>
    Public Property FaraSursaCont As Boolean
    Public Property Clasificatii As IReadOnlyList(Of OpuriClasificatie) = New List(Of OpuriClasificatie)()
End Class

''' <summary>The amount of the order paid on one invoice (evidence operation).</summary>
Public NotInheritable Class OpuriAlocareCerere
    Public Property IdOper As Integer
    Public Property Platit As Decimal
End Class

''' <summary>The request that adds or modifies an order (the server's POST / PUT body).</summary>
Public NotInheritable Class OpuriCerere
    Public Property IdSubunitate As Integer
    Public Property An As Integer
    ''' <summary>Nothing = a new order.</summary>
    Public Property IdOP As Integer?
    Public Property IdPartener As Integer
    Public Property DataOP As Date
    Public Property Explicatie As String = String.Empty
    Public Property CodProgram As String = String.Empty
    ''' <summary>The beneficiary account chosen among the partner's accounts; Nothing = the default / the one the order has.</summary>
    Public Property IdCont As Integer?
    ''' <summary>The classification of the payer's account; required for a new order.</summary>
    Public Property IdClsf As Integer?
    ''' <summary>Slice OP01-01: the angajament code chosen among those of the beneficiary on the classification (<c>PlataCodAngajament.IdLegInd</c>); Nothing = the server's own choice (the only one), or the one the order has.</summary>
    Public Property IdLegInd As Integer?
    ''' <summary>Counts only when there is no allocation.</summary>
    Public Property Valoare As Decimal?
    ''' <summary>A number typed by the operator; Nothing = the next free one.</summary>
    Public Property NumarOP As Integer?
    Public ReadOnly Property Confirmari As New List(Of String)()
    Public ReadOnly Property Alocari As New List(Of OpuriAlocareCerere)()
End Class

''' <summary>What the save answers: the REAL number of the order.</summary>
Public NotInheritable Class OpuriRezultat
    Public Property IdOP As Integer
    Public Property NrOP As Integer
    Public Property Valoare As Decimal
End Class

''' <summary>Everything the PDF «Ordin de plata» prints for one order (slice AV02-15; the Access report rptOP2). The bar code and the drawing are made by the client.</summary>
Public NotInheritable Class OpuriTiparire
    Public Property NrOP As Integer
    Public Property Valoare As Decimal
    Public Property DataOP As Date?
    Public Property Explicatie As String = String.Empty
    Public Property DenUnitate As String = String.Empty
    Public Property CFUnitate As String = String.Empty
    Public Property Adresa As String = String.Empty
    Public Property ContUnitate As String = String.Empty
    Public Property PBic As String = String.Empty
    Public Property BancaPlatitor As String = String.Empty
    Public Property DenPartener As String = String.Empty
    Public Property CFPartener As String = String.Empty
    Public Property ContBeneficiar As String = String.Empty
    Public Property BBic As String = String.Empty
    Public Property BancaBeneficiar As String = String.Empty
    Public Property CodAngajament As String = String.Empty
    Public Property CodIndicator As String = String.Empty
    Public Property CodProgram As String = String.Empty
    ''' <summary>True while the table of the treasury units was not loaded (script AV02_15): the bank of the beneficiary is then empty.</summary>
    Public Property FaraCoduriBic As Boolean
End Class
