Option Strict On
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls

' Slice 0051-05: the editor has no footer buttons. «Salveaza» stands at the right end of the main window's ribbon
' (IViewRibbon); «Inchide» there, or the X, closes without saving -- FormClosed releases the reserved numbers either way.
Partial Public Class DdfEditForm
    Implements IViewRibbon, IRibbonActionsView

    ' A save is in progress: the ribbon button is dimmed.
    Private _saving As Boolean

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Fundamentare"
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
        Throw New ArgumentException($"This window has no ribbon button of its own: '{k_key}'.", NameOf(k_key))
    End Sub

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this window takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        If e.Action = KBotRibbonAction.Save Then
            e.Show(Not _saving, "Salvează documentul", "Trimite tot documentul într-o singură tranzacție." & vbLf & "Fișierele atașate se încarcă imediat după, când rândurile lor au chei.")
        End If
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        Try
            If _saving Then Return
            ' A click on the ribbon leaves the focus where it was, so a value still being typed (a header field, a grid
            ' cell) is not in the draft yet: moving the focus writes it.
            navSub.Focus()
            SalveazaDinRibbon()
        Catch ex As Exception
            GlobalErrorLog.Write("DdfEditForm.Actions_Save", ex)
        End Try
    End Sub

    ' UI boundary (async Sub from the ribbon click): log and swallow; SalveazaAsync tells the operator what it must.
    Private Async Sub SalveazaDinRibbon()
        Try
            SetSaving(True)
            Try
                Await _numberChange.ConfigureAwait(True)   ' CUAL / revision number still on its way to the server
                Await SalveazaAsync().ConfigureAwait(True)
            Finally
                SetSaving(False)
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("DdfEditForm.SalveazaDinRibbon", ex)
        End Try
    End Sub

    Private Sub SetSaving(k_saving As Boolean)
        _saving = k_saving
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

End Class
