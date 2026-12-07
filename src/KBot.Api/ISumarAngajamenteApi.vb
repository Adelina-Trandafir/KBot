Option Strict On
Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

''' <summary>
''' Slice 0097-14 -- «Sumar angajamente»: <c>POST /api/forexe/sumar-angajamente</c> (K-BOT's figures) and the history of the list
''' (<c>.../versiuni</c>, routes/forexe/sumar_angajamente_versiuni.py). Kept out of <see cref="IApiClient"/>
''' on purpose (one window, one caller; every fake of the big interface would otherwise have to learn it).
''' <see cref="ApiClient"/> implements both.
''' </summary>
Public Interface ISumarAngajamenteApi

    ''' <summary>
    ''' K-BOT's budget (today) and totals for the given angajamente: which of them exist and the rows of their indicators.
    ''' A read, although it is a POST (the list travels in the body). Throws <see cref="ApiException"/> on any non-2xx.
    ''' </summary>
    Function GetSumarAngajamenteAsync(coduri As IReadOnlyCollection(Of String), ct As CancellationToken) As Task(Of SumarAngajamenteKbot)

    ''' <summary>
    ''' Stores the list as FOREXE reports it: a NEW version only when it differs from the last one (a line added, gone or changed);
    ''' otherwise only the last version's date of last check moves. A write: it waits while the robot runs (the server gate).
    ''' </summary>
    Function SaveSumarVersiuneAsync(linii As IReadOnlyList(Of SumarAngajamentFx), ct As CancellationToken) As Task(Of SumarAngajamenteSalvare)

    ''' <summary>The versions, newest first (no lines).</summary>
    Function GetSumarVersiuniAsync(ct As CancellationToken) As Task(Of List(Of SumarAngajamenteVersiune))

    ''' <summary>One version with all its lines.</summary>
    Function GetSumarVersiuneAsync(idVersiune As Integer, ct As CancellationToken) As Task(Of SumarAngajamenteVersiuneCompleta)

End Interface
