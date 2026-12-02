Option Strict On
Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

''' <summary>
''' Slice AV20-07: the scholarships, <c>/api/avacont/burse/...</c> in <c>routes/avacont/introducere_date/burse/</c> (slice AV20-06).
''' Every method throws <see cref="ApiException"/> on a non-2xx, with the server's Romanian message; an import that the server refuses for wrong rows throws
''' <see cref="BurseImportRefuzatException"/>.
''' </summary>
Public Interface IBurseApi

    ''' <summary>The subunit and the months of the year.</summary>
    Function GetBurseContextAsync(k_idSubunitate As Integer, k_an As Integer, ct As CancellationToken) As Task(Of BurseContext)

    ''' <summary>The banks that have rows in the month.</summary>
    Function GetBurseBanciAsync(k_idSubunitate As Integer, k_idLuna As Integer, ct As CancellationToken) As Task(Of IReadOnlyList(Of BurseBanca))

    ''' <summary>The rows of a bank in a month.</summary>
    Function GetBurseBeneficiariAsync(k_idSubunitate As Integer, k_idLuna As Integer, k_idBanca As Integer, ct As CancellationToken) As Task(Of BurseBeneficiari)

    ''' <summary>Imports the rows of an Excel file: all or nothing. A wrong row stops it all and comes back as <see cref="BurseImportRefuzatException"/>.</summary>
    Function ImportaBurseAsync(k_cerere As BurseImportCerere, ct As CancellationToken) As Task(Of BurseImportRezultat)

End Interface

''' <summary>The server refused the import because rows of the file are wrong; nothing was written. <see cref="Erori"/> names each of them.</summary>
Public NotInheritable Class BurseImportRefuzatException
    Inherits Exception

    Public ReadOnly Property Erori As IReadOnlyList(Of BurseImportEroareRand)

    Public Sub New(k_message As String, k_erori As IReadOnlyList(Of BurseImportEroareRand))
        MyBase.New(k_message)
        Erori = k_erori
    End Sub
End Class
