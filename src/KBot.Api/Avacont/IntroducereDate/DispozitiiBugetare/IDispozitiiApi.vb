Option Strict On
Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

''' <summary>
''' The budget credit orders of the unit (slice DISP-05): <c>/api/avacont/dispozitii</c> in <c>routes/avacont/introducere_date/dispozitii/</c>.
''' Kept out of <see cref="IApiClient"/>, like <see cref="IJurnaleApi"/>: only the accounting screens call it.
''' Every method throws <see cref="ApiException"/> on a non-2xx, with the server's Romanian message.
''' </summary>
Public Interface IDispozitiiApi

    ''' <summary>The chapters, titles and classifications an order of the subunit may use.</summary>
    Function GetDispozitiiContextAsync(k_idSubunitate As Integer, k_ct As CancellationToken) As Task(Of DispozitiiContext)

    ''' <summary>The orders of the subunit; <paramref name="k_an"/> 0 = every year.</summary>
    Function GetDispozitiiAsync(k_idSubunitate As Integer, k_an As Integer, k_ct As CancellationToken) As Task(Of IReadOnlyList(Of DispozitieRand))

    Function GetDispozitieAsync(k_idDisp As Integer, k_ct As CancellationToken) As Task(Of Dispozitie)

    ''' <summary>
    ''' Writes the order as a whole (<see cref="Dispozitie.IdDisp"/> 0 = new): the rows are changed in place; a title or a line that is not sent, or has no
    ''' amount, is not kept. The statement lines already waiting for it are linked.
    ''' </summary>
    Function SaveDispozitieAsync(k_dispozitie As Dispozitie, k_ct As CancellationToken) As Task(Of DispozitieSalvata)

    Function DeleteDispozitieAsync(k_idDisp As Integer, k_ct As CancellationToken) As Task

    ''' <summary>The unlinked «DB» lines; writes nothing.</summary>
    Function GetDispozitiiExtraseAsync(k_ct As CancellationToken) As Task(Of DispozitiiLegare)

    ''' <summary>The same, after linking the lines that fit exactly.</summary>
    Function VerificaDispozitiiExtraseAsync(k_ct As CancellationToken) As Task(Of DispozitiiLegare)

    ''' <summary>Links a line the operator accepted although the date differs.</summary>
    Function LeagaDispozitieExtrasAsync(k_idTitlu As Integer, k_idFxe As Integer, k_ct As CancellationToken) As Task

    Function DezleagaDispozitieExtrasAsync(k_idTitlu As Integer, k_ct As CancellationToken) As Task

End Interface
