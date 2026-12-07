Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' Slice 03EF-15 (moved out of <see cref="VerconForm"/>): what became of the received invoices in VERCON, one short line per invoice that was ever sent, and the
''' words the trees write about it. Used by the page of the ribbon and by the received invoices.
''' </summary>
Friend NotInheritable Class VerconSendings

    Private _byId As New Dictionary(Of Integer, EFacturaVerconSumar)()
    Private _known As Boolean

    ''' <summary>True when the last read succeeded. False = nobody knows what was sent.</summary>
    Public ReadOnly Property Known As Boolean
        Get
            Return _known
        End Get
    End Property

    ''' <summary>Reads the state of the sendings. A server that does not know the route or any failure leaves the list empty, <see cref="Known"/> False, and is logged. Cancellation goes up.</summary>
    Public Async Function ReadAsync(k_api As IEFacturaApi, k_gate As ReauthGate, k_token As CancellationToken) As Task
        Try
            Dim k_list As List(Of EFacturaVerconSumar) = Await k_gate.RunAsync(Function() k_api.GetVerconStariAsync(k_token)).ConfigureAwait(True)
            _byId = k_list.GroupBy(Function(k_s) k_s.IdPrimita).ToDictionary(Function(k_g) k_g.Key, Function(k_g) k_g.First())
            _known = True
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("VerconSendings.ReadAsync", ex)
            _byId = New Dictionary(Of Integer, EFacturaVerconSumar)()
            _known = False
        End Try
    End Function

    Private Function Find(k_idPrimita As Integer) As EFacturaVerconSumar
        Dim k_s As EFacturaVerconSumar = Nothing
        Return If(_byId.TryGetValue(k_idPrimita, k_s), k_s, Nothing)
    End Function

    ''' <summary>The Administrator made a NIR from it (whole or partly): it can never be sent or taken back.</summary>
    Public Function IsTakenOver(k_idPrimita As Integer) As Boolean
        Dim k_s As EFacturaVerconSumar = Find(k_idPrimita)
        Return k_s IsNot Nothing AndAlso (String.Equals(k_s.Stare, EFacturaVerconStare.Preluata, StringComparison.Ordinal) OrElse
                                          String.Equals(k_s.Stare, EFacturaVerconStare.Partiala, StringComparison.Ordinal))
    End Function

    ''' <summary>It is with VERCON now: waiting for the Administrator or taken over. A returned or withdrawn one is not.</summary>
    Public Function IsSent(k_idPrimita As Integer) As Boolean
        Dim k_s As EFacturaVerconSumar = Find(k_idPrimita)
        Return IsTakenOver(k_idPrimita) OrElse (k_s IsNot Nothing AndAlso String.Equals(k_s.Stare, EFacturaVerconStare.Trimisa, StringComparison.Ordinal))
    End Function

    ''' <summary>An invoice with no value has nothing to take over. A credit note is sent like any invoice (server slice VC14-05: Vercon ties it to a storno receipt).</summary>
    Public Shared Function IsSendableDocument(k_p As EFacturaPrimita) As Boolean
        Return Math.Abs(k_p.Total) >= 0.01D
    End Function

    ''' <summary>Not sent to VERCON and it could be: never sent, returned or withdrawn.</summary>
    Public Function CanBeSent(k_p As EFacturaPrimita) As Boolean
        Return IsSendableDocument(k_p) AndAlso Not IsSent(k_p.IdPrimita)
    End Function

    ''' <summary>The whole sentence about an invoice (tooltips and notices).</summary>
    Public Function Text(k_idPrimita As Integer) As String
        Dim k_s As EFacturaVerconSumar = Find(k_idPrimita)
        If k_s Is Nothing Then Return String.Empty
        Select Case k_s.Stare
            Case EFacturaVerconStare.Trimisa : Return If(k_s.Revenita, "Trimisă din nou (NIR anulat)", "Trimisă, așteaptă Administratorul")
            Case EFacturaVerconStare.Preluata : Return "Preluată în NIR " & String.Join(", ", k_s.Nir)
            Case EFacturaVerconStare.Partiala : Return "Asociată parțial în NIR " & String.Join(", ", k_s.Nir)
            Case EFacturaVerconStare.Returnata : Return "Returnată: " & k_s.MotivReturnare
            Case Else : Return String.Empty
        End Select
    End Function

    ''' <summary>The short word that follows an invoice in the tree.</summary>
    Public Function Word(k_idPrimita As Integer) As String
        Dim k_s As EFacturaVerconSumar = Find(k_idPrimita)
        If k_s Is Nothing Then Return String.Empty
        Select Case k_s.Stare
            Case EFacturaVerconStare.Trimisa : Return If(k_s.Revenita, "Trimisă din nou în VERCON", "Trimisă în VERCON")
            Case EFacturaVerconStare.Preluata : Return "Înregistrată în VERCON"
            Case EFacturaVerconStare.Partiala : Return "asociată parțial"
            Case EFacturaVerconStare.Returnata : Return "returnată"
            Case Else : Return String.Empty
        End Select
    End Function

End Class
