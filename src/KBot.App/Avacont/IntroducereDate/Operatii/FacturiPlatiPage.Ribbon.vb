Option Strict On
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

' Slice AV02-09: «Salveaza» and «Renunta» of the page, in the ribbon of the main window.
Partial Public Class FacturiPlatiPage

    Public Event RibbonStateChanged As EventHandler Implements ISablonRibbonPage.RibbonStateChanged

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this page takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        Dim k_active As Boolean = _loaded AndAlso Not _busy AndAlso _partner IsNot Nothing
        OperatiiRibbon.Answer(e,
                              k_active AndAlso Not _salvareIncerta AndAlso _classification IsNot Nothing AndAlso
                              (TypedInvoices().Count > 0 OrElse TotalToPay() <> 0D),
                              k_active)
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
            If Not _loaded OrElse _busy Then Return
            For Each k_grid As KBotDataView In {gridNoi, gridCurent, gridAnterior, gridPlata}
                k_grid.CommitPendingEdit()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiPlatiPage.FlushTyped", ex)
            Throw
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub SaveFromRibbon()
        Try
            FlushTyped()
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiPlatiPage.SaveFromRibbon", ex)
        End Try
    End Sub

    ' «Renunta»: what was typed is dropped (after a question when there is something to lose) and the partner is read again.
    ' UI boundary: started without await.
    Private Async Sub DiscardFromRibbon()
        Try
            FlushTyped()
            If _partner Is Nothing Then Return
            If _dirty AndAlso KBotMessage.Show(Me, "Renunțați la ce ați completat?", "Facturi și plăți", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            ClearEdits()
            Await LoadPartnerAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiPlatiPage.DiscardFromRibbon", ex)
        End Try
    End Sub

End Class
