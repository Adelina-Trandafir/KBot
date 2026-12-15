Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Theming

' Slice DISP-06 -- the «Dispozitii bugetare» window (Access form Disp2020). Like «Ordine de plata», a MODAL window of the main window: answered and gone,
' not a page and not kept in the history. It works on the subunit and the year of the title bar.
' Slice DISP-08 -- after a statement download from FOREXE, the orders are linked to the new statement lines (plan section 5).
Partial Public Class KbotForm

    Friend Const MachetaDispozitii As String = "dispozitii_bugetare"

    ''' <summary>Opens the modal window of the budget credit orders; returns when it closed. UI boundary: logs and shows.</summary>
    ''' <param name="k_startNew">True = on the list of the new orders found in the statements.</param>
    Friend Async Sub DeschideDispozitii(Optional k_startNew As Boolean = False)
        Try
            If String.IsNullOrWhiteSpace(_session.DbName) OrElse _session.An = 0 Then
                KBotMessage.Show(Me, "Nu există o unitate deschisă: autentificați-vă întâi.", "Dispoziții bugetare", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_api As IDispozitiiApi = TryCast(_apiClient, IDispozitiiApi)
            If k_api Is Nothing Then Throw New InvalidOperationException("The API client does not implement IDispozitiiApi.")
            Dim k_gate As New ReauthGate(Function(k_action) WithReauth(Of Object)(k_action))
            Using k_form As New DispozitiiForm(k_api, k_gate, _session, capBar, k_startNew)
                Await ShowModalAsync(k_form, MachetaRef.Create(MachetaDispozitii)).ConfigureAwait(True)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.DeschideDispozitii", ex)
            KBotMessage.Show(Me, "Fereastra dispozițiilor bugetare nu a putut fi deschisă. Detalii în jurnalul de erori.",
                             "Dispoziții bugetare", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Links everything that fits (also when the download brought nothing new), then speaks ONLY about the «DB» lines this download brought:
    ' another date is asked about, a line that does not fit is told, an order not in K-BOT is offered for writing. A database without the orders
    ' answers that it has none and nothing is said. UI boundary of the download: logs and tells, never throws.
    Private Async Function LeagaDispozitiiDupaExtraseAsync(k_newLines As IReadOnlyCollection(Of Integer), k_owner As IWin32Window) As Task
        Const k_title As String = "Dispoziții bugetare"
        Try
            Dim k_api As IDispozitiiApi = TryCast(_apiClient, IDispozitiiApi)
            If k_api Is Nothing Then Throw New InvalidOperationException("The API client does not implement IDispozitiiApi.")
            Dim k_result As DispozitiiLegare = Await WithReauth(Of DispozitiiLegare)(
                Function() k_api.VerificaDispozitiiExtraseAsync(CancellationToken.None))
            If Not k_result.Activ OrElse k_newLines.Count = 0 Then Return
            Dim k_new As New HashSet(Of Integer)(k_newLines)

            For Each k_line As DispozitieLinieExtras In k_result.DeConfirmat.Where(Function(k_l) k_new.Contains(k_l.IdFxe)).ToList()
                Dim k_amount As String = If(k_line.Suma.HasValue, k_line.Suma.Value.ToString("N2", CultureInfo.CurrentCulture), "?")
                If KBotMessage.Show(k_owner, k_line.Mesaj & vbLf & vbLf & $"Legați linia {k_line.NrDoc} (titlul {k_line.Titlu}, {k_amount}) de dispoziție?",
                                    k_title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Continue For
                Await WithReauth(Of Boolean)(
                    Async Function() As Task(Of Boolean)
                        Await k_api.LeagaDispozitieExtrasAsync(k_line.IdTitlu, k_line.IdFxe, CancellationToken.None)
                        Return True
                    End Function)
            Next

            Dim k_wrong As List(Of String) = k_result.Nepotrivite.Where(Function(k_l) k_new.Contains(k_l.IdFxe)).Select(Function(k_l) k_l.Mesaj).ToList()
            If k_wrong.Count > 0 Then
                KBotMessage.Show(k_owner, "Aceste linii de extras nu au fost legate:" & vbLf & vbLf & String.Join(vbLf, k_wrong),
                                 k_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            Dim k_missing As List(Of DispozitieNoua) = k_result.FaraDispozitie.Where(
                Function(k_n) k_n.Titluri.Any(Function(k_t) k_new.Contains(k_t.IdFxe))).ToList()
            If k_missing.Count = 0 Then Return
            Dim k_names As String = String.Join(vbLf, k_missing.Select(
                Function(k_n) $"nr. {k_n.Numar} din {If(k_n.Data.HasValue, k_n.Data.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), "?")}, sursa {k_n.Ccb}"))
            If KBotMessage.Show(k_owner, "Extrasele au adus dispoziții care nu sunt în K-BOT:" & vbLf & vbLf & k_names & vbLf & vbLf & "Le completați acum?",
                                k_title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                DeschideDispozitii(k_startNew:=True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.LeagaDispozitiiDupaExtraseAsync", ex)
            ' Without new lines there is nothing the operator is waiting for: the log is enough.
            If k_newLines.Count > 0 Then
                KBotMessage.Show(k_owner, "Extrasele sunt importate, dar dispozițiile bugetare nu au putut fi legate: " & ex.Message,
                                 k_title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Try
    End Function

End Class
