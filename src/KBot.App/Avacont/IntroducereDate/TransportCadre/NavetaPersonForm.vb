Option Strict On
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain

''' <summary>A new person in <c>Persoane</c>, opened from the ribbon of «Transport cadre» (slice SC01-06).</summary>
Friend Class NavetaPersonForm

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private _busy As Boolean

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If _busy AndAlso e.CloseReason = CloseReason.UserClosing Then e.Cancel = True
        MyBase.OnFormClosing(e)
    End Sub

    ' UI boundary.
    Private Async Sub BtnConfirma_Click(sender As Object, e As EventArgs) Handles btnConfirma.Click
        Try
            Dim k_person As New NavetaPersoanaNoua With {.Cnp = txtCnp.Text.Trim(), .Nume = txtNume.Text.Trim(), .Adresa = txtAdresa.Text.Trim()}
            If k_person.Cnp = "" OrElse k_person.Nume = "" Then
                Avertizeaza(Me, "Completați CNP-ul și numele.")
                Return
            End If
            _busy = True
            btnConfirma.Enabled = False
            UseWaitCursor = True
            Try
                Await _gate.RunAsync(Function() _api.AddNavetaPersoanaAsync(_sid, k_person, CancellationToken.None))
            Finally
                _busy = False
                If Not IsDisposed Then
                    btnConfirma.Enabled = True
                    UseWaitCursor = False
                End If
            End Try
            If Not IsDisposed Then DialogResult = DialogResult.OK
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaPersonForm.Save")
        End Try
    End Sub
End Class
