Option Strict On
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

' Slice AV01-04 -- the «Plan de conturi» window (subunits + the chart of accounts of one subunit). Since AV10-01 a MODAL window of the
' main window (a popup), like «Parteneri»: answered and gone, not a page and not kept in the history. It starts on the source and the
' subunit of the main window; its own title bar changes them for the window only.
Partial Public Class KbotForm
    Implements IPlanContHost, ISubunitHost

    Private _planContForm As PlanContForm

    ''' <summary>Opens the modal chart-of-accounts window; returns (the code below resumes) when it closed. UI boundary: logs and shows.</summary>
    Friend Async Sub DeschidePlanCont()
        Try
            If _planContForm IsNot Nothing AndAlso Not _planContForm.IsDisposed Then Return   ' modal: it is on screen already
            If String.IsNullOrWhiteSpace(_session.DbName) OrElse _session.An = 0 Then
                KBotMessage.Show(Me, "Nu există o unitate deschisă: autentificați-vă întâi.",
                                 "Plan de conturi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_api As IConturiApi = TryCast(_apiClient, IConturiApi)
            If k_api Is Nothing Then Throw New InvalidOperationException("The API client does not implement IConturiApi.")
            Dim k_gate As New ReauthGate(Function(k_action) WithReauth(Of Object)(k_action))
            Using k_form As New PlanContForm(k_api, k_gate, _session, capBar.GetSelectorItems(KBotCaptionBar.SelectorSector), CurrentSubunitId)
                _planContForm = k_form
                Try
                    Await ShowModalAsync(k_form, MachetaRef.Create(MachetaPlanCont)).ConfigureAwait(True)
                Finally
                    _planContForm = Nothing
                End Try
            End Using
            If _subunitati Is Nothing OrElse _subunitati.Count = 0 Then
                LoadSubunitsAsync(p_forceRefresh:=True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DeschidePlanCont", ex)
            KBotMessage.Show(Me, "Fereastra planului de conturi nu a putut fi deschisă. Detalii în jurnalul de erori.",
                             "Plan de conturi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
