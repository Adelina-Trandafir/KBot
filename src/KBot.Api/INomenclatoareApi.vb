Option Strict On
Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

''' <summary>
''' The «Clasificatii bugetare» and «Parteneri» windows (slice 0087):
''' <c>/api/forexe/nomenclatoare/...</c> in <c>routes/forexe/clasificatii_edit.py</c> and
''' <c>routes/forexe/parteneri_edit.py</c>. Kept out of <see cref="IApiClient"/>, like
''' <see cref="IMarcajApi"/>: only those two windows call it, and every fake of the big interface
''' would otherwise have to learn it. <see cref="ApiClient"/> implements both. Every method throws
''' <see cref="ApiException"/> on a non-2xx, with the server's Romanian message.
''' </summary>
Public Interface INomenclatoareApi

    ''' <summary>Every classification of the session's database and the names of the tree levels.</summary>
    Function GetClasificatiiAsync(ct As CancellationToken) As Task(Of ClasificatiiCatalog)

    ''' <summary>The budget versions of one classification for <paramref name="an"/> and that year's corrections.</summary>
    Function GetBugetClasificatieAsync(idClsf As Integer, an As Integer,
                                       ct As CancellationToken) As Task(Of BugetClasificatie)

    ''' <summary>
    ''' The last budget version and the corrections total of every classification for
    ''' <paramref name="an"/> (what a non-leaf tree node shows).
    ''' </summary>
    Function GetBudgetSummaryAsync(an As Integer, ct As CancellationToken) As Task(Of IReadOnlyList(Of BudgetSummaryRow))

    ''' <summary>
    ''' The angajamente that lead to the classifications <paramref name="idClsfs"/> (one row per indicator), with their reservation,
    ''' reception and payment totals (slice 0126-01).
    ''' </summary>
    Function GetClasificatiiAngajamenteAsync(idClsfs As IReadOnlyList(Of Integer),
                                             ct As CancellationToken) As Task(Of IReadOnlyList(Of ClasificatieAngajament))

    ''' <summary>
    ''' Slice 0126-05: the budget versions and the corrections of EVERY classification that has any, for the year, in one answer (the window
    ''' reads them once when it opens and keeps them in memory). A classification not in the answer has none.
    ''' </summary>
    Function GetAllBudgetsAsync(an As Integer, ct As CancellationToken) As Task(Of IReadOnlyDictionary(Of Integer, BugetClasificatie))

    ''' <summary>
    ''' Slice 0126-05: the same rows for EVERY classification at once (each row says which one it is on), read once when the window
    ''' opens so a click on the tree needs no round trip.
    ''' </summary>
    Function GetAllClasificatiiAngajamenteAsync(ct As CancellationToken) As Task(Of IReadOnlyList(Of ClasificatieAngajament))

    ''' <summary>
    ''' Saves the budget versions and the corrections of one classification in one transaction and
    ''' returns them as read back from the database. <paramref name="deletedBudgetIds"/> and
    ''' <paramref name="deletedIds"/> are the versions and the corrections removed in the window.
    ''' </summary>
    Function SaveBugetClasificatieAsync(idClsf As Integer, an As Integer,
                                        budgets As IReadOnlyList(Of BudgetVersion),
                                        deletedBudgetIds As IReadOnlyList(Of Integer),
                                        corrections As IReadOnlyList(Of RectificareBugetara),
                                        deletedIds As IReadOnlyList(Of Integer),
                                        ct As CancellationToken) As Task(Of BugetClasificatie)

    ''' <summary>
    ''' Slice AV25-06: writes the chosen rows of the window «Finantare.Org - diferente» into the budget versions / rectifications of
    ''' Clasificatii, with the source «din Finantare.Org». All rows or none (the server refuses the whole request and names the row).
    ''' Every row must point at a classification.
    ''' </summary>
    Function PreiaFinantareAsync(an As Integer, randuri As IReadOnlyList(Of FinantareDiferenta),
                                 ct As CancellationToken) As Task(Of FinantarePreluare)

    ''' <summary>
    ''' FOREXE's credit against the K-BOT budget (+ rectifications) of every classification on
    ''' <paramref name="day"/> (slice 0103-04).
    ''' </summary>
    ''' <paramref name="codAngajament"/> limits the check to that angajament's classifications.
    Function GetBudgetCheckAsync(day As Date, ct As CancellationToken,
                                 Optional codAngajament As String = Nothing) As Task(Of BudgetCheck)

    ''' <summary>The sector-sources of this database and the functional / economic dictionaries.</summary>
    Function GetClasificatiiNomenclatorAsync(an As Integer, ct As CancellationToken) As Task(Of ClasificatiiNomenclator)

    ''' <summary>Adds every sector-source x functional x economic combination not present yet.</summary>
    Function AddClasificatiiAsync(an As Integer, sectorSources As IReadOnlyList(Of String),
                                  functionalCodes As IReadOnlyList(Of String),
                                  economicCodes As IReadOnlyList(Of String),
                                  ct As CancellationToken) As Task(Of ClasificatiiAddResult)

    ''' <summary>Every partner of the session's database, with its codes and the combo lists.</summary>
    Function GetParteneriAsync(ct As CancellationToken) As Task(Of ParteneriCatalog)

    ''' <summary>Adds or updates one partner and its codes; returns its id.</summary>
    Function SavePartenerAsync(request As PartenerSaveRequest, ct As CancellationToken) As Task(Of Integer)


    ''' <summary>Deletes a partner no document uses (the server refuses the others with a 409).</summary>
    Function DeletePartenerAsync(idPartener As Integer, ct As CancellationToken) As Task

    ''' <summary>
    ''' Name and address of a fiscal code, asked of ANAF through the server (slice 0093). Throws
    ''' <see cref="ApiException"/> when the code is invalid, unknown to ANAF, or ANAF is down.
    ''' </summary>
    Function GetPartenerAnafAsync(codFiscal As String, ct As CancellationToken) As Task(Of PartenerAnaf)

    ''' <summary>
    ''' Slice 0093-02: reads the name and the address of ONE partner again from ANAF and stores them (one ANAF request). An ordinary refusal (code unknown to
    ''' ANAF, code not a number) is an answer, not an error; <see cref="ApiException"/> only when ANAF is down or the call itself fails.
    ''' </summary>
    Function SyncPartenerWithAnafAsync(k_idPartener As Integer, ct As CancellationToken) As Task(Of PartenerAnafSync)

End Interface
