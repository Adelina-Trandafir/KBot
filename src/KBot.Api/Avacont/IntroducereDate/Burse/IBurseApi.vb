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

    ''' <summary>Slice AV20-12: the months of the year, each with its banks (the tree of the page).</summary>
    Function GetBurseArboreAsync(k_idSubunitate As Integer, k_an As Integer, ct As CancellationToken) As Task(Of IReadOnlyList(Of BurseLuna))

    ''' <summary>Slice AV20-12: the rows of a bank in a month; without the bank, of the month; without the month, of the year.</summary>
    Function GetBurseBeneficiariAsync(k_idSubunitate As Integer, k_an As Integer, k_idLuna As Integer?, k_idBanca As Integer?, ct As CancellationToken) As Task(Of BurseBeneficiari)

    ''' <summary>Slice AV20-12: the evidence and payment operations a bank of a month was operated with (template, classification, note, document, value, orders).</summary>
    Function GetBurseOperatiiAsync(k_idSubunitate As Integer, k_idLuna As Integer, k_idBanca As Integer, ct As CancellationToken) As Task(Of IReadOnlyList(Of BurseOperatie))

    ''' <summary>Slice AV20-12: the names of the forms of education, by their code (<c>ClsfF</c>).</summary>
    Function GetBurseFormeAsync(ct As CancellationToken) As Task(Of IReadOnlyDictionary(Of String, String))

    ''' <summary>Slice AV20-13: associates a bank with a partner (Nothing = removes the association). Returns the name of the partner.</summary>
    Function SetBurseBancaPartenerAsync(k_idSubunitate As Integer, k_an As Integer, k_idBanca As Integer, k_idPartener As Integer?, ct As CancellationToken) As Task(Of String)

    ''' <summary>Imports the rows of an Excel file: all or nothing. A wrong row stops it all and comes back as <see cref="BurseImportRefuzatException"/>.</summary>
    Function ImportaBurseAsync(k_cerere As BurseImportCerere, ct As CancellationToken) As Task(Of BurseImportRezultat)

    ''' <summary>Slice AV20-09: the notes, the partners and the classifications with templates the save needs (the same answer as «Facturi si plati»).</summary>
    Function GetBurseSalvareContextAsync(k_idSubunitate As Integer, k_an As Integer, ct As CancellationToken) As Task(Of FacturiPlatiContext)

    ''' <summary>Slice AV20-09: the accounts and the angajament codes of a partner (the bank) on a classification, and the provisional number of the next order.</summary>
    Function GetBurseBancaAsync(k_idSubunitate As Integer, k_an As Integer, k_idPartener As Integer, k_idClsf As Integer, ct As CancellationToken) As Task(Of FacturiPartener)

    ''' <summary>Slice AV20-09: books the evidence, the payment and the orders. A warning the operator may accept comes back as <see cref="BurseConfirmareException"/>; nothing was written then.</summary>
    Function SalveazaBurseAsync(k_cerere As BurseSalveazaCerere, ct As CancellationToken) As Task(Of BurseSalveazaRezultat)

    ''' <summary>Slice AV20-10: takes beneficiaries out of their operations (the rows stay in the month, not operated).</summary>
    Function ScoateBurseAsync(k_cerere As BurseScoateCerere, ct As CancellationToken) As Task(Of BurseScoateRezultat)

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

''' <summary>The server asks before it saves (reason CONFIRMARE): <see cref="Cod"/> is LUNA_NOUA or PARTENERI_NOI. Nothing was written; the call is repeated with the code in the confirmations.</summary>
Public NotInheritable Class BurseConfirmareException
    Inherits Exception

    Public ReadOnly Property Cod As String

    Public Sub New(k_message As String, k_cod As String)
        MyBase.New(k_message)
        Cod = k_cod
    End Sub
End Class
