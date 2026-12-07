Option Strict On
Imports KBot.Api
Imports KBot.Common

''' <summary>The nomenclatures of «Transport cadre», only for reading: routes with tariffs, and people (slice SC01-07).</summary>
Friend Class NavetaNomenclatoareForm

    Private Const PersoaneKey As String = "persoane"

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_month As Date)
        InitializeComponent()
        viewTarife.Bind(k_api, k_gate, k_sid, k_month)
        viewPersoane.Bind(k_api, k_gate, k_sid)
        AddHandler navNomenclatoare.SelectionChanged, AddressOf Nav_SelectionChanged
    End Sub

    ' UI boundary (async Sub).
    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            Await viewTarife.LoadOnceAsync()
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaNomenclatoareForm.OnShown")
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub Nav_SelectionChanged(k_key As String)
        Try
            Dim k_people = k_key = PersoaneKey
            viewPersoane.Visible = k_people
            viewTarife.Visible = Not k_people
            If k_people Then
                Await viewPersoane.LoadOnceAsync()
            Else
                Await viewTarife.LoadOnceAsync()
            End If
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaNomenclatoareForm.Nav_SelectionChanged")
        End Try
    End Sub
End Class
