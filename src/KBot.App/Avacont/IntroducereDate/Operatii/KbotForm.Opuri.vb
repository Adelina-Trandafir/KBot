Option Strict On
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

' Slice AV02-10 -- the «Ordine de plata» window (OP Cod Bare). Like «Operatii contabile», a MODAL window of the main window: answered and gone,
' not a page and not kept in the history. It works on the subunit and the year of the title bar as they are when it opens.
Partial Public Class KbotForm

    Friend Const MachetaOpuri As String = "opuri_cod_bare"

    ''' <summary>Opens the modal window of the orders of payment; returns when it closed. UI boundary: logs and shows.</summary>
    Friend Async Sub DeschideOpuri()
        Try
            If String.IsNullOrWhiteSpace(_session.DbName) OrElse _session.An = 0 Then
                KBotMessage.Show(Me, "Nu există o unitate deschisă: autentificați-vă întâi.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_api As IOpuriApi = TryCast(_apiClient, IOpuriApi)
            Dim k_opApi As IOperatiiApi = TryCast(_apiClient, IOperatiiApi)
            If k_api Is Nothing OrElse k_opApi Is Nothing Then Throw New InvalidOperationException("The API client does not implement IOpuriApi / IOperatiiApi.")
            ' Slice AV02-16: on «Toate» the window opens all the same, without a message: it lists the orders of every subunit (a new order needs one subunit).
            Dim k_gate As New ReauthGate(Function(k_action) WithReauth(Of Object)(k_action))
            Using k_form As New OpuriForm(k_api, k_opApi, k_gate, _session, capBar)
                Await ShowModalAsync(k_form, MachetaRef.Create(MachetaOpuri)).ConfigureAwait(True)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.DeschideOpuri", ex)
            KBotMessage.Show(Me, "Fereastra ordinelor de plată nu a putut fi deschisă. Detalii în jurnalul de erori.",
                             "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
