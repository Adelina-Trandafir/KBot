Option Strict On
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

' Slice AV02-09: «Salveaza» and «Renunta» of the page, in the ribbon of the main window.
Partial Public Class OperatiiDiversePage

    Public Event RibbonStateChanged As EventHandler Implements ISablonRibbonPage.RibbonStateChanged

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this page takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        OperatiiRibbon.Answer(e,
                              _loaded AndAlso Not (_busy OrElse _salvareIncerta) AndAlso _current IsNot Nothing,
                              _loaded AndAlso Not _busy AndAlso _current IsNot Nothing)
    End Sub

    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        SaveFromRibbon()
    End Sub

    Private Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.DiscardClicked
        DiscardFromRibbon()
    End Sub

    Public Function RibbonState(k_key As String) As ViewButtonState Implements IOperatiiRibbonPage.RibbonState
        Return OperatiiRibbon.StateOf(k_key)
    End Function

    Public Sub RunRibbon(k_key As String) Implements IOperatiiRibbonPage.RunRibbon
        Throw New ArgumentException($"This page has no ribbon button of its own: '{k_key}'.", NameOf(k_key))
    End Sub

    Public Sub FlushTyped() Implements ISablonRibbonPage.FlushTyped
        Try
            If Not _loaded OrElse _busy OrElse _current Is Nothing Then Return   ' locked: nothing can be half typed
            gridLinii.CommitPendingEdit()
            ' The combos and the date keep typed text until they are left.
            cmbNota.CommitText()
            cmbFelDoc.CommitText()
            dtpData.CommitText()
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiDiversePage.FlushTyped", ex)
            Throw
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub SaveFromRibbon()
        Try
            FlushTyped()
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiDiversePage.SaveFromRibbon", ex)
        End Try
    End Sub

    ' «Renunta»: the operation in work is dropped, after a question when something was typed.
    Private Sub DiscardFromRibbon()
        Try
            FlushTyped()
            If _current Is Nothing Then Return
            If _dirty AndAlso KBotMessage.Show(Me, "Renunțați la operația în lucru?", "Operații diverse", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            ResetHeader()
            SyncSelection()
            SetStatus(String.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiDiversePage.DiscardFromRibbon", ex)
        End Try
    End Sub

End Class
