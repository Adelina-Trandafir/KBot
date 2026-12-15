Option Strict On
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common

''' <summary>The people of <c>Persoane</c>, only for reading (slice SC01-07).</summary>
Friend Class NavetaPersoaneView

    Private _api As ApiClient
    Private _gate As ReauthGate
    Private _sid As Integer
    Private _loaded As Boolean
    Private _busy As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub Bind(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer)
        _api = k_api
        _gate = k_gate
        _sid = k_sid
    End Sub

    ' A failed call leaves the view unloaded, so the next visit asks again. The host shows the error.
    Public Async Function LoadOnceAsync() As Task
        If _loaded OrElse _busy Then Return
        _busy = True
        UseWaitCursor = True
        Try
            Dim k_people = Await _gate.RunAsync(Function() _api.GetNavetaNomenclatorPersoaneAsync(_sid, CancellationToken.None))
            If IsDisposed Then Return
            gridPersoane.BeginUpdate()
            Try
                gridPersoane.ClearRows()
                For Each k_person In k_people.OrderBy(Function(k_item) k_item.Nume, Alfabetic)
                    Dim k_row = gridPersoane.AddRow()
                    k_row("nume") = k_person.Nume
                    k_row("cnp") = k_person.Cnp
                    k_row("adresa") = k_person.Adresa
                    k_row("oras") = k_person.Oras
                Next
            Finally
                gridPersoane.EndUpdate()
            End Try
            _loaded = True
        Finally
            _busy = False
            If Not IsDisposed Then UseWaitCursor = False
        End Try
    End Function
End Class
