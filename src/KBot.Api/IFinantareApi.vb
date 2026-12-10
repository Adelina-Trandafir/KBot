Option Strict On
Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

''' <summary>
''' The Finantare.Org account of the unit (slice ORG0-01), the routes of
''' <c>routes/forexe/finantare_cont.py</c>. Kept out of <see cref="IApiClient"/> on purpose, like
''' <see cref="IDdfSendApi"/>: a caller holding an <see cref="IApiClient"/> asks for this one with
''' <c>TryCast</c>. Every method throws <see cref="ApiException"/> on a non-2xx, carrying the server's
''' Romanian text.
''' </summary>
Public Interface IFinantareApi

    ''' <summary>The saved e-mail and whether a password is stored. Never the password.</summary>
    Function GetFinantareContAsync(ct As CancellationToken) As Task(Of FinantareCont)

    ''' <summary>
    ''' Saves the account in place. An empty <paramref name="parola"/> keeps the stored password
    ''' (the window shows the field masked and empty until the operator types a new one).
    ''' </summary>
    Function SalveazaFinantareContAsync(email As String, parola As String, ct As CancellationToken) As Task

    ''' <summary>The e-mail and the clear password, for the robot. Fails (409) when no account is saved.</summary>
    Function GetFinantareAccesAsync(ct As CancellationToken) As Task(Of FinantareAcces)

    ''' <summary>Slice ORG0-02: the unit's fiscal code and every saved budget version with its lines, the newest first.</summary>
    Function GetFinantareBugeteAsync(ct As CancellationToken) As Task(Of FinantareIstoric)

    ''' <summary>
    ''' Slice ORG0-02: saves one version, whole or not at all. False when it was already saved (nothing changes then).
    ''' Fails (409) with reason CLASIFICATIE_LIPSA when a line has no single classification (the text names the lines), or
    ''' ALTA_UNITATE when the file is not the budget of this unit.
    ''' </summary>
    Function SalveazaFinantareBugetAsync(versiune As FinantareVersiune, fisier As F1103Document,
                                         ct As CancellationToken) As Task(Of Boolean)

    ''' <summary>Slice AV25-01: the unit's fiscal code and the numbers of the versions with quarters already saved (<c>/api/forexe/finantare/bugete-trim</c>).</summary>
    Function GetFinantareTrimAsync(ct As CancellationToken) As Task(Of FinantareTrimIstoric)

    ''' <summary>
    ''' Slice AV25-01: saves one version with its quarters, whole or not at all. False when it was already saved (nothing changes then).
    ''' Fails (409) with reason CLASIFICATIE_LIPSA when a line has no single classification (the text names the lines), or
    ''' ALTA_UNITATE when the file is another unit's budget.
    ''' </summary>
    Function SalveazaFinantareTrimAsync(versiune As FinantareTrimVersiune, ct As CancellationToken) As Task(Of Boolean)

End Interface
