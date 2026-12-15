Option Strict On
Imports KBot.Common

''' <summary>
''' The log and the version history as machete of their own (they used to be pages of the settings window),
''' and what the main window asks the shell when the application is about to close.
''' </summary>
Partial Public Class KbotForm

    Friend Const MachetaIstoricVersiuni As String = "istoric.versiuni"

    ' Slice 0089-05 (a trial): the window «Jurnal activitate» while it is open (a modal window; it was the page JurnalPage); Nothing otherwise.
    Private _jurnalForm As JurnalForm
    Private _istoricPage As IstoricVersiuniPage

    ''' <summary>True while an angajament is selected in the tree: the shell holds work the operator may not want to lose track of.</summary>
    Friend ReadOnly Property HasOpenWork As Boolean
        Get
            Return _state.CurrentInfo IsNot Nothing
        End Get
    End Property

    ''' <summary>
    ''' «Jurnal activitate»: the log viewer as a modal window of the main window (slice 0089-05, a trial; one at a time). The ribbon's right end
    ''' works for it (its three buttons, «Inchide»). UI boundary (async Sub): logs and tells the operator.
    ''' </summary>
    Private Async Sub DeschideJurnal()
        Try
            If _jurnalForm IsNot Nothing AndAlso Not _jurnalForm.IsDisposed Then Return   ' already open
            Using k_form As New JurnalForm(_apiClient)
                _jurnalForm = k_form
                Try
                    Await ShowModalAsync(k_form, MachetaRef.Create(MachetaJurnal))
                Finally
                    _jurnalForm = Nothing
                End Try
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.DeschideJurnal", ex)
            KBotMessage.Show(Me, "Jurnalul nu a putut fi deschis. Detalii în jurnalul de erori.",
                             "Jurnal activitate", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>«Istoric versiuni»: what each version changed, as a page of the main window (one at a time).</summary>
    Friend Sub DeschideIstoricVersiuni()
        Try
            If _istoricPage Is Nothing OrElse _istoricPage.IsDisposed Then
                _istoricPage = New IstoricVersiuniPage()
            End If
            If Not ShowMachetaPage(_istoricPage, MachetaRef.Create(MachetaIstoricVersiuni)) Then
                _istoricPage.Dispose()
                _istoricPage = Nothing
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DeschideIstoricVersiuni", ex)
            KBotMessage.Show(Me, "Istoricul versiunilor nu a putut fi deschis. Detalii în jurnalul de erori.",
                             "Istoric versiuni", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
