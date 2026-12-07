Option Strict On
Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

''' <summary>
''' Slice 0131: the types of angajament (<c>GET</c> / <c>POST /api/forexe/ddf/tipuri-angajament</c>). Kept out of
''' <see cref="IApiClient"/> like <see cref="IDdfProgramApi"/>, so the test fakes of the big interface need not
''' learn it; the callers ask for it with <c>TryCast</c>. Throws <see cref="ApiException"/> on a non-2xx.
''' </summary>
Public Interface IDdfTipApi
    Function GetTipuriAngajamentAsync(ct As CancellationToken) As Task(Of List(Of TipAngajament))

    ''' <summary>Slice 0131-04: writes the type of one angajament; Nothing clears it. Returns True.</summary>
    Function SaveTipAngajamentAsync(cod As String, idTip As Integer?, ct As CancellationToken) As Task(Of Boolean)
End Interface
