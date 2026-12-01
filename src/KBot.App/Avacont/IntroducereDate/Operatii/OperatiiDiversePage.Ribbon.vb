Option Strict On
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

' Slice AV02-09: «Salveaza» and «Renunta» of the page, in the ribbon of the main window.
Partial Public Class OperatiiDiversePage

    Public Event RibbonStateChanged As EventHandler Implements ISablonRibbonPage.RibbonStateChanged

    Public Function RibbonState(k_key As String) As ViewButtonState Implements ISablonRibbonPage.RibbonState
        Return OperatiiRibbon.StateOf(k_key,
                                      _loaded AndAlso Not (_busy OrElse _salvareIncerta) AndAlso _current IsNot Nothing,
                                      _loaded AndAlso Not _busy AndAlso _current IsNot Nothing)
    End Function

    ' UI boundary (ribbon click, passed by the window): log and swallow.
    Public Sub RunRibbon(k_key As String) Implements ISablonRibbonPage.RunRibbon
        Try
            If RibbonState(k_key) <> ViewButtonState.Enabled Then Return
            Select Case k_key
                Case OperatiiRibbon.KeySave
                    SaveFromRibbon()
                Case OperatiiRibbon.KeyDiscard
                    DiscardFromRibbon()
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiDiversePage.RunRibbon", ex)
        End Try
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
