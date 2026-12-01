Option Strict On
Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

''' <summary>
''' Slice AV03-04: the monthly pay roll, <c>/api/avacont/salarii/...</c> in <c>routes/avacont/introducere_date/salarii/</c>.
''' Every method throws <see cref="ApiException"/> on a non-2xx, with the server's Romanian message.
''' </summary>
Public Interface ISalariiApi

    ''' <summary>The forms of the subunit in the year and the tree of its saved pay rolls.</summary>
    Function GetSalariiContextAsync(k_idSubunitate As Integer, k_an As Integer, ct As CancellationToken) As Task(Of SalariiContext)

    ''' <summary>A saved pay roll (<see cref="SalariiAntet.IdStat"/>), or a new one composed from the salary template.</summary>
    Function GetStatSalariiAsync(k_antet As SalariiAntet, ct As CancellationToken) As Task(Of SalariiStat)

    ''' <summary>What changes when <paramref name="k_suma"/> is written on the row <paramref name="k_cheie"/>. Nothing is saved.</summary>
    ''' <param name="k_sume">Every row of the pay roll as it is before the change.</param>
    Function CalculeazaSalariiAsync(k_antet As SalariiAntet, k_versiune As String, k_sume As IReadOnlyDictionary(Of String, Decimal?),
                                    k_cheie As String, k_suma As Decimal?, ct As CancellationToken) As Task(Of SalariiCalcul)

    ''' <summary>Saves the pay roll. A question the operator must answer first comes back as <see cref="SalariiConfirmareException"/>.</summary>
    Function SalveazaStatSalariiAsync(k_antet As SalariiAntet, k_versiune As String, k_sume As IReadOnlyDictionary(Of String, Decimal?),
                                      k_confirmari As IReadOnlyList(Of String), ct As CancellationToken) As Task(Of SalariiSalvare)

    ''' <summary>Changes the month, the year and the explanation of a saved pay roll.</summary>
    Function RedenumesteStatSalariiAsync(k_idStat As Integer, k_luna As Integer, k_an As Integer, k_explicatie As String,
                                         ct As CancellationToken) As Task

    ''' <summary>Deletes a saved pay roll. The server refuses one with accounting operations or EDUSAL payments.</summary>
    Function StergeStatSalariiAsync(k_idStat As Integer, ct As CancellationToken) As Task

    ''' <summary>One kind (ANG, VA, PC, PN) of a pay roll: what is left to book and its documents.</summary>
    ''' <param name="k_an">The work year.</param>
    Function GetDocumenteSalariiAsync(k_idStat As Integer, k_fel As String, k_an As Integer, ct As CancellationToken) As Task(Of SalariiDocumente)

    ''' <summary>Books a new document with the chosen rows; answers its id.</summary>
    Function AdaugaDocumentSalariiAsync(k_cerere As SalariiDocumentCerere, ct As CancellationToken) As Task(Of Integer)

    ''' <summary>Changes a saved document in place (header, amounts, operations given up, rows added); returns its number in the database.</summary>
    Function ModificaDocumentSalariiAsync(k_cerere As SalariiDocumentCerere, ct As CancellationToken) As Task(Of Integer)

    ''' <summary>Deletes an operation of a pay roll; its document goes with the last one.</summary>
    Function StergeOperatieSalariiAsync(k_idOper As Integer, ct As CancellationToken) As Task

    ''' <summary>Deletes a document of a pay roll with its operations.</summary>
    Function StergeDocumentSalariiAsync(k_idDocument As Integer, ct As CancellationToken) As Task

End Interface

''' <summary>
''' The save asks before it goes on: the message is the question, <see cref="Cod"/> goes back with the next try when the answer is «yes».
''' </summary>
Public NotInheritable Class SalariiConfirmareException
    Inherits Exception

    Public ReadOnly Property Cod As String

    Public Sub New(k_message As String, k_cod As String)
        MyBase.New(k_message)
        Cod = k_cod
    End Sub
End Class
