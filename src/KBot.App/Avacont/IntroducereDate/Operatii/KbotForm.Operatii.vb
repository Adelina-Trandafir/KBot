Option Strict On
Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Controls
Imports KBot.Theming

' Slices AV02-03 / AV02-04 -- the «OperatiiSabloane» window (the pages «Operatii diverse», «Facturi si plati» and, AV03-04, «Salarii»). Like «Sabloane», a MODAL window of the main window:
' answered and gone, not a page and not kept in the history. It follows the year of the title bar as it was when it opened; the subunit selector is the one
' of the title bar (slice AV02-12), so a pick made in the window moves the application too.
Partial Public Class KbotForm

    Friend Const MachetaOperatiiSabloane As String = "operatii_sabloane"
    Friend Const MachetaNotaManuala As String = "nota_manuala"

    ''' <summary>SLICE-AV08-08 — deschide editorul modal, la fel ca fereastra «Facturi și plăți».</summary>
    Friend Async Function DeschideNotaManualaAsync(Optional idOper As Integer? = Nothing, Optional subunitate As Integer? = Nothing,
                                                   Optional an As Integer? = Nothing) As Task(Of Boolean)
        Try
            Dim sid As Integer? = If(subunitate, CurrentSubunitId)
            Dim anLucru As Integer = If(an, _session.An)
            Dim baza As String = _session.DbName
            ' Slice AV02-16: no subunit (the title bar on «Toate») does not stop the window: it opens, warns and drops the subunit list down.
            If String.IsNullOrWhiteSpace(baza) OrElse anLucru <= 0 OrElse (Not sid.HasValue AndAlso SubunitChoices().Count = 0) Then
                KBotMessage.Show(Me, "Alegeți unitatea, subunitatea și anul de lucru.", "Notă manuală", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return False
            End If
            Dim api As INotaManualaApi = DirectCast(_apiClient, INotaManualaApi)
            Dim gate As New ReauthGate(Function(action) WithReauth(Of Object)(
                Function()
                    If Not String.Equals(_session.DbName, baza, StringComparison.Ordinal) Then
                        Throw New ApiException("Reveniți la unitatea în care a fost deschisă nota manuală.", 409)
                    End If
                    Return action()
                End Function))
            Using editor As New NotaManualaForm(api, gate, sid, anLucru, idOper, capBar, _session)
                If Not Await ShowModalAsync(editor, MachetaRef.Create(MachetaNotaManuala)).ConfigureAwait(True) Then Return False
                Dim sidLucrat As Integer = editor.Subunitate.GetValueOrDefault()
                If editor.Salvat AndAlso _modificareOperatiiForm IsNot Nothing AndAlso Not _modificareOperatiiForm.IsDisposed AndAlso
                    String.Equals(_session.DbName, baza, StringComparison.Ordinal) AndAlso (Not CurrentSubunitId.HasValue OrElse CurrentSubunitId.Value = sidLucrat) AndAlso
                    _session.An = anLucru Then
                    _modificareOperatiiForm.LoadList(editor.Rezultat.IdOper)
                End If
                Return True
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.DeschideNotaManuala", ex)
            KBotMessage.Show(Me, "Editorul operației contabile nu a putut fi deschis.", "Notă manuală", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Function RedeschideNotaManualaAsync(referinta As MachetaRef) As Task(Of Boolean)
        If Not String.Equals(_session.DbName, referinta.Arg("baza"), StringComparison.Ordinal) Then
            KBotMessage.Show(Me, "Alegeți unitatea în care a fost deschisă nota manuală.", "Notă manuală",
                             MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return Task.FromResult(False)
        End If
        Dim sid, an, idOper As Integer
        If Not Integer.TryParse(referinta.Arg("subunitate"), sid) OrElse Not Integer.TryParse(referinta.Arg("an"), an) Then Return Task.FromResult(False)
        Dim operatie As Integer? = If(Integer.TryParse(referinta.Arg("operatie"), idOper), CType(idOper, Integer?), Nothing)
        Return DeschideNotaManualaAsync(operatie, sid, an)
    End Function

    ''' <summary>Opens the modal window of the accounting operations; returns (the code below resumes) when it closed. UI boundary: logs and shows.</summary>
    Friend Async Sub DeschideOperatiiSabloane()
        Try
            If String.IsNullOrWhiteSpace(_session.DbName) OrElse _session.An = 0 Then
                KBotMessage.Show(Me, "Nu există o unitate deschisă: autentificați-vă întâi.",
                                 "Operații contabile", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_api As IOperatiiApi = TryCast(_apiClient, IOperatiiApi)
            Dim k_sablonApi As ISablonOperatiiApi = TryCast(_apiClient, ISablonOperatiiApi)
            Dim k_salariiApi As ISalariiApi = TryCast(_apiClient, ISalariiApi)
            Dim k_burseApi As IBurseApi = TryCast(_apiClient, IBurseApi)
            If k_api Is Nothing OrElse k_sablonApi Is Nothing OrElse k_salariiApi Is Nothing OrElse k_burseApi Is Nothing Then
                Throw New InvalidOperationException("The API client does not implement IOperatiiApi / ISablonOperatiiApi / ISalariiApi / IBurseApi.")
            End If
            Dim k_gate As New ReauthGate(Function(k_action) WithReauth(Of Object)(k_action))
            ' Slice AV02-11: a subunit list that was never read is asked for again, so opening the window a second time can help.
            If _subunitati Is Nothing Then LoadSubunitsAsync()
            ' Slice 0133-01: the window works on one subunit. Slice AV02-13: on «Toate» it opens all the same: the window warns and drops its
            ' subunit list down (OperatiiSabloaneForm.Subunitate.vb). A director has no subunit list to choose from, so there it is not opened.
            If _session.ToateSursele AndAlso ModDirector AndAlso SubunitChoices().Count > 0 Then
                KBotMessage.Show(Me, "Alegeți o subunitate în bara de titlu: operațiile contabile se salvează pe o subunitate.",
                                 "Operații contabile", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Using k_form As New OperatiiSabloaneForm(k_api, k_sablonApi, k_salariiApi, k_burseApi, k_gate, _session, _subunitati,
                                                   Function(k_oper, k_subunit, k_year) DeschideNotaManualaAsync(k_oper, k_subunit, k_year), capBar)
                Await ShowModalAsync(k_form, MachetaRef.Create(MachetaOperatiiSabloane)).ConfigureAwait(True)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.DeschideOperatiiSabloane", ex)
            KBotMessage.Show(Me, "Fereastra operațiilor contabile nu a putut fi deschisă. Detalii în jurnalul de erori.",
                             "Operații contabile", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
