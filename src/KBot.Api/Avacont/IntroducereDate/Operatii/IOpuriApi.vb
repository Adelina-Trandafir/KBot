Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

''' <summary>
''' The orders of payment of Avacont (slices AV02-10 / AV02-14; the Access forms OPuri and OPuri_sub): <c>/api/avacont/opuri</c>, in <c>routes/avacont/introducere_date/operatii/opuri.py</c>.
''' Kept out of <see cref="IApiClient"/>: only the «Ordine de plata» window calls it. Every method throws <see cref="ApiException"/> on a non-2xx, with the server's Romanian message
''' (a warning the operator answers Da / Nu comes as reason CONFIRMARE; the save is then sent again with the code in <see cref="OpuriCerere.Confirmari"/>).
''' </summary>
Public Interface IOpuriApi

    ''' <summary>The orders of the subunit whose date is in the year, and the provisional number of the next order.</summary>
    Function GetOpuriListaAsync(k_idSubunitate As Integer, k_an As Integer, ct As CancellationToken) As Task(Of OpuriLista)

    ''' <summary>One order, the invoices it pays and the open invoices of its beneficiary.</summary>
    Function GetOpuriDetaliiAsync(k_idSubunitate As Integer, k_an As Integer, k_idOP As Integer, ct As CancellationToken) As Task(Of OpuriDetalii)

    ''' <summary>The classifications of the subunit's source with the treasury IBAN each gives to the payer.</summary>
    Function GetOpuriClasificatiiAsync(k_idSubunitate As Integer, ct As CancellationToken) As Task(Of OpuriClasificatii)

    ''' <summary>Slice OP01-01: the bank of one IBAN (a treasury IBAN gives the treasury unit, any other the bank of its code); empty when the tables do not know it.</summary>
    Function GetOpuriBancaAsync(k_iban As String, ct As CancellationToken) As Task(Of String)

    ''' <summary>Adds (<see cref="OpuriCerere.IdOP"/> Nothing) or modifies an order. The result carries the REAL number.</summary>
    Function SalveazaOpAsync(k_cerere As OpuriCerere, ct As CancellationToken) As Task(Of OpuriRezultat)

    ''' <summary>Deletes an order that is not locked.</summary>
    Function StergeOpAsync(k_idSubunitate As Integer, k_an As Integer, k_idOP As Integer, ct As CancellationToken) As Task

    ''' <summary>The data the PDF «Ordin de plata» prints for one order (slice AV02-15).</summary>
    Function GetOpuriTiparireAsync(k_idSubunitate As Integer, k_idOP As Integer, ct As CancellationToken) As Task(Of OpuriTiparire)

End Interface
