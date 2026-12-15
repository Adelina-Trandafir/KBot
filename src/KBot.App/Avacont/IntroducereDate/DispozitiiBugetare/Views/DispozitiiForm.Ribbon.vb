Option Strict On
Imports System.Collections.Generic
Imports KBot.Common
Imports KBot.Controls

' Slice DISP-06 -- the window's commands at the right of the ribbon of the main window (it is modal). A new order has «Adauga», an existing one
' «Modifica». Slice RBB0-01: they are the default ones.
Partial Public Class DispozitiiForm
    Implements IViewRibbon, IRibbonActionsView

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Private Sub RaiseRibbon()
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Title
        End Get
    End Property

    ''' <summary>No button of its own in the view group.</summary>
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
        If _session Is Nothing Then Return   ' designer only
        Dim k_view As Boolean = _mode = PageMode.View AndAlso Not _busy
        Select Case e.Action
            Case KBotRibbonAction.Add
                ' New orders: the one chosen in the tree. Existing ones: a blank order written by hand (slice DISP-07).
                Dim k_can As Boolean = If(_listKind = ListKind.Found, k_view AndAlso _currentFound IsNot Nothing, k_view AndAlso _context IsNot Nothing)
                e.Show(k_can, "Adaugă", "Scrie o dispoziție nouă. La cele din extrase vine completată cu numărul, data și titlurile.")
            Case KBotRibbonAction.Modify
                If _listKind = ListKind.Existing Then e.Show(k_view AndAlso _current IsNot Nothing, "Modifică", "Modifică dispoziția aleasă.")
            Case KBotRibbonAction.Save
                e.Show(_mode <> PageMode.View AndAlso Not _busy, "Salvează", "Salvează dispoziția și o leagă de liniile de extras care se potrivesc.")
            Case KBotRibbonAction.Discard
                e.Show(_mode <> PageMode.View AndAlso Not _busy, "Renunță", "Renunță la modificările nesalvate.")
        End Select
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Add(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.AddClicked
        Try
            StartAdd()
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.Actions_Add", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Modify(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.ModifyClicked
        Try
            StartModify()
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.Actions_Modify", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Async Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        Try
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.Actions_Save", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Async Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.DiscardClicked
        Try
            Await DiscardAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.Actions_Discard", ex)
        End Try
    End Sub

End Class
