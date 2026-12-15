Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>A new person in <c>Persoane</c>, opened from the ribbon of «Transport cadre» (slice SC01-06) or from a person cell
''' of the attendance grid, with what was typed there (slice SC01-12). A CNP that is already in the unit is told as it is typed.
''' Slice SC01-13: the city of the identity card is a field of its own, and the window has no buttons: «Salvare» and «Renunță» are the ribbon's own.</summary>
Friend Class NavetaPersonForm
    Implements IViewRibbon, IRibbonActionsView

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private _people As List(Of NavetaPersoanaNomenclator)
    Private _toldCnp As String = ""   ' the CNP the operator was already told about
    Private _busy As Boolean
    Private ReadOnly _ribbon As NavetaDialogRibbon

    ''' <summary>The person saved, as the server gave it back.</summary>
    Public Property Result As NavetaPersoana

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer,
                   Optional k_cnp As String = "", Optional k_name As String = "")
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        txtCnp.Text = k_cnp
        txtNume.Text = k_name
        _ribbon = New NavetaDialogRibbon(Me, "Salvează persoana", "Adaugă persoana în nomenclatorul Persoane.",
                                         AddressOf Confirm, Function() Not _busy)
    End Sub

    ' UI boundary (async Sub). The persons of the unit, so a CNP can be checked while it is typed.
    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            If txtCnp.Text.Length > 0 AndAlso txtNume.Text.Length = 0 Then
                txtNume.FocusInput()
            Else
                txtCnp.FocusInput()
            End If
            Dim k_found = Await _gate.RunAsync(Function() _api.GetNavetaNomenclatorPersoaneAsync(_sid, CancellationToken.None))
            If IsDisposed Then Return
            _people = k_found
            CheckCnp()
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaPersonForm.OnShown")
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If _busy AndAlso e.CloseReason = CloseReason.UserClosing Then e.Cancel = True
        MyBase.OnFormClosing(e)
    End Sub

    ' UI boundary.
    Private Sub TxtCnp_TextChanged(sender As Object, e As EventArgs) Handles txtCnp.TextChanged
        Try
            CheckCnp()
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaPersonForm.TxtCnp_TextChanged", ex)
        End Try
    End Sub

    ' The person of the typed CNP, or Nothing (also while the list was not read: the server refuses a duplicate at saving).
    Private Function ExistingPerson() As NavetaPersoanaNomenclator
        Dim k_cnp = txtCnp.Text.Trim()
        If k_cnp.Length <> 13 Then Return Nothing
        Return _people?.FirstOrDefault(Function(k_item) k_item.Cnp = k_cnp)
    End Function

    Private Sub CheckCnp()
        Dim k_existing = ExistingPerson()
        If k_existing Is Nothing OrElse k_existing.Cnp = _toldCnp OrElse Not IsHandleCreated Then Return
        _toldCnp = k_existing.Cnp
        BeginInvoke(Sub()
                        Try
                            Avertizeaza(Me, ExistingText(k_existing))
                        Catch ex As Exception
                            GlobalErrorLog.Write("NavetaPersonForm.CheckCnp", ex)
                        End Try
                    End Sub)
    End Sub

    Private Shared Function ExistingText(k_person As NavetaPersoana) As String
        Return $"CNP-ul {k_person.Cnp} există deja în unitate: {k_person.Nume}."
    End Function

    ' UI boundary (ribbon «Salvare»).
    Private Async Sub Confirm()
        Try
            If _busy Then Return
            Dim k_person As New NavetaPersoanaNoua With {.Cnp = txtCnp.Text.Trim(), .Nume = txtNume.Text.Trim(),
                .Adresa = txtAdresa.Text.Trim(), .Oras = txtOras.Text.Trim()}
            If k_person.Cnp = "" OrElse k_person.Nume = "" Then
                Avertizeaza(Me, "Completați CNP-ul și numele.")
                Return
            End If
            Dim k_existing = ExistingPerson()
            If k_existing IsNot Nothing Then
                Avertizeaza(Me, ExistingText(k_existing))
                Return
            End If
            Dim k_saved As NavetaPersoana = Nothing
            _busy = True
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
            UseWaitCursor = True
            Try
                k_saved = Await _gate.RunAsync(Function() _api.AddNavetaPersoanaAsync(_sid, k_person, CancellationToken.None))
            Finally
                _busy = False
                If Not IsDisposed Then
                    UseWaitCursor = False
                    RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
                End If
            End Try
            If IsDisposed Then Return
            Result = k_saved
            DialogResult = DialogResult.OK
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaPersonForm.Save")
        End Try
    End Sub

    ' ── Ribbon (slice SC01-13): only the default Save / Discard ─────────────────

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Titlu
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return Array.Empty(Of String)()
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        Return ViewButtonState.Hidden
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Throw New ArgumentException($"Unknown ribbon key: {k_key}.", NameOf(k_key))
    End Sub

    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _ribbon.Actions
        End Get
    End Property
End Class
