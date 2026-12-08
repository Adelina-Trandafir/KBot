Option Strict On
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Theming
Imports System.IO
Imports System.Threading

''' <summary>
''' «Sumar Angajamente» (slice 0097-14), the shell's side: after every connection to FOREXE the robot downloads the Excel of the active
''' angajamente (<c>adlop - Sumar Angajamente.wfl</c>, one task of the robot queue); the shell reads it and sends its lines to the server, which
''' keeps a NEW VERSION only when the list changed against the last one (a check that finds nothing new makes none). This happens whether
''' or not the page is open: the history must not have holes. The window is <see cref="SumarAngajamenteForm"/> (a modal window since slice 0097-15, opened from the ribbon: tab «Angajamente», group «Navigare»), and the same view
''' also lives in the main «Sumar» view while no angajament is selected; here is the download and the storing, the window's opening with its two callbacks («Descarca din nou», and the button of a row = the whole
''' download of that angajament, the node's right icon).
''' </summary>
Partial Public Class KbotForm

    Friend Const MachetaSumarAngajamente As String = "sumar_angajamente"

    ' The window «Sumar Angajamente» while it is open (a modal window since slice 0097-15); Nothing otherwise.
    Private _sumarAngajamenteForm As SumarAngajamenteForm

    ''' <summary>The API of the page behind the shell's re-login net (<c>WithReauth</c>): one policy, in one place, for every call of the feature.</summary>
    Private NotInheritable Class SumarReauthApi
        Implements ISumarAngajamenteApi

        Private ReadOnly _owner As KbotForm
        Private ReadOnly _inner As ISumarAngajamenteApi

        Friend Sub New(k_owner As KbotForm, k_inner As ISumarAngajamenteApi)
            ArgumentNullException.ThrowIfNull(k_owner)
            ArgumentNullException.ThrowIfNull(k_inner)
            _owner = k_owner
            _inner = k_inner
        End Sub

        Public Function GetSumarAngajamenteAsync(k_coduri As IReadOnlyCollection(Of String), k_ct As CancellationToken) _
            As Task(Of SumarAngajamenteKbot) Implements ISumarAngajamenteApi.GetSumarAngajamenteAsync
            Return _owner.WithReauth(Function() _inner.GetSumarAngajamenteAsync(k_coduri, k_ct))
        End Function

        Public Function SaveSumarVersiuneAsync(k_linii As IReadOnlyList(Of SumarAngajamentFx), k_ct As CancellationToken) _
            As Task(Of SumarAngajamenteSalvare) Implements ISumarAngajamenteApi.SaveSumarVersiuneAsync
            Return _owner.WithReauth(Function() _inner.SaveSumarVersiuneAsync(k_linii, k_ct))
        End Function

        Public Function GetSumarVersiuniAsync(k_ct As CancellationToken) _
            As Task(Of List(Of SumarAngajamenteVersiune)) Implements ISumarAngajamenteApi.GetSumarVersiuniAsync
            Return _owner.WithReauth(Function() _inner.GetSumarVersiuniAsync(k_ct))
        End Function

        Public Function GetSumarVersiuneAsync(k_idVersiune As Integer, k_ct As CancellationToken) _
            As Task(Of SumarAngajamenteVersiuneCompleta) Implements ISumarAngajamenteApi.GetSumarVersiuneAsync
            Return _owner.WithReauth(Function() _inner.GetSumarVersiuneAsync(k_idVersiune, k_ct))
        End Function
    End Class

    ' The API of the feature behind the re-login net; Nothing when the client does not implement it (a model error, thrown by the caller).
    Private Function SumarApi() As ISumarAngajamenteApi
        Dim k_api As ISumarAngajamenteApi = TryCast(_apiClient, ISumarAngajamenteApi)
        If k_api Is Nothing Then Throw New InvalidOperationException("The API client does not implement ISumarAngajamenteApi.")
        Return New SumarReauthApi(Me, k_api)
    End Function

    ''' <summary>
    ''' «Sumar Angajamente»: the window of the active angajamente next to K-BOT (slice 0097-15: a modal window, no longer a page; the ribbon's right end works for it).
    ''' UI boundary (async Sub): logs and tells the operator.
    ''' </summary>
    Friend Async Sub DeschideSumarAngajamente()
        Try
            If _sumarAngajamenteForm IsNot Nothing AndAlso Not _sumarAngajamenteForm.IsDisposed Then Return   ' already open
            If String.IsNullOrWhiteSpace(_session.DbName) OrElse _session.An = 0 Then
                KBotMessage.Show(Me, "Nu există o unitate deschisă: autentificați-vă întâi.",
                                 "Sumar Angajamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Using k_form As New SumarAngajamenteForm()
                k_form.Bind(SumarApi(), AddressOf SincronizeazaDinSumarAsync, AddressOf DescarcaSumarAngajamenteAsync, AddressOf SelecteazaDinSumar)
                _sumarAngajamenteForm = k_form
                Try
                    ' The list follows the source of the title bar. The versions live on the server: the window shows them whenever it is opened, the connection need not be recent.
                    k_form.View.SetSursa(_session.SourceFilter)
                    IncarcaVersiunileVederii(k_form.View)
                    Await ShowModalAsync(k_form, MachetaRef.Create(MachetaSumarAngajamente))
                Finally
                    _sumarAngajamenteForm = Nothing
                End Try
            End Using
            ' «Selecteaza in K-BOT» from the window: it closed itself, now the shell (opened if it was not on screen) selects the angajament.
            Dim k_dupa As String = _selectDupaSumar
            _selectDupaSumar = String.Empty
            If k_dupa.Length > 0 Then Await SelecteazaInKbotAsync(k_dupa)
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.DeschideSumarAngajamente", ex)
            KBotMessage.Show(Me, "Fereastra «Sumar Angajamente» nu a putut fi deschisă. Detalii în jurnalul de erori.",
                             "Sumar Angajamente", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' UI boundary (async Sub, started without waiting from the window's opening): LoadVersionsAsync shows its own failures; a surprise is logged.
    Private Async Sub IncarcaVersiunileVederii(k_vedere As SumarAngajamenteView)
        Try
            Await k_vedere.LoadVersionsAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.IncarcaVersiunileVederii", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Posted by <c>Controller_Connected</c> (KbotForm.Parallel.vb) right after a successful connection. ONCE A DAY (slice 0097-15): when the
    ''' newest version on the server was last checked TODAY, nothing is downloaded (the list was already looked at; «Sincronizeaza» in the tree footer
    ''' of the page forces it any time). A check that cannot be read does not stop the download. UI boundary (async Sub): a failure is logged;
    ''' the download task itself already said what it had to on the console and in the view.
    ''' </summary>
    Private Async Sub PornesteSumarAngajamente()
        Try
            If IsDisposed OrElse Disposing Then Return
            If Await AFostVerificatAstaziAsync() Then Return
            Await DescarcaSumarAngajamenteAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.PornesteSumarAngajamente", ex)
        End Try
    End Sub

    ' True when the newest stored version was last checked today; False when there is none, or when the versions cannot be read (the download then goes on and says why it cannot be stored).
    Private Async Function AFostVerificatAstaziAsync() As Task(Of Boolean)
        Try
            Dim k_versiuni As List(Of SumarAngajamenteVersiune) = Await SumarApi().GetSumarVersiuniAsync(CancellationToken.None)
            Return k_versiuni.Count > 0 AndAlso k_versiuni(0).UltimaVerificare.Date = Date.Today
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.AFostVerificatAstaziAsync", ex)
            Return False
        End Try
    End Function

    ''' <summary>Slice 0097-15: the ribbon's «Descarca lista» (the view «Sumar» with no angajament selected): the manual download, at any time. UI boundary (async Sub).</summary>
    Friend Async Sub DescarcaListaSumarDinRibbon()
        Try
            Await DescarcaSumarAngajamenteAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DescarcaListaSumarDinRibbon", ex)
        End Try
    End Sub

    ''' <summary>The download as one robot queue task (like the list refresh and a node's download): in order with the others, one at a time.</summary>
    Private Async Function DescarcaSumarAngajamenteAsync() As Task
        Try
            Await _robotQueue.RunAsync("sumar_ang", "Sumar angajamente", AddressOf DescarcaSumarAngajamenteTaskAsync)
        Catch ex As RobotTaskDroppedException
            ' Duplicate or taken out of the queue: the console already said it.
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DescarcaSumarAngajamenteAsync", ex)
            For Each k_v As SumarAngajamenteView In VederileSumarAngajamente() : k_v.ShowDownloadFailed(ex.Message) : Next
        End Try
    End Function

    Private Async Function DescarcaSumarAngajamenteTaskAsync() As Task
        Try
            Dim k_fisier As String
            busyBar.Running = True
            Try
                k_fisier = Await _controller.DownloadSumarAngajamenteAsync()
            Finally
                busyBar.Running = False
            End Try

            ' Nothing = the robot did not start or failed; the console has the reason (LastFailure is empty when the operator cancelled).
            If k_fisier Is Nothing Then
                For Each k_v As SumarAngajamenteView In VederileSumarAngajamente() : k_v.ShowDownloadFailed(_controller.LastFailure) : Next
                Return
            End If

            Await PastreazaVersiuneaAsync(k_fisier)
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DescarcaSumarAngajamenteTaskAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' The downloaded Excel -> the server: a new version only when the list changed (see the head of the file). Silent on success, as every
    ''' FOREXE download; a failure (a file of another shape, the server) is said to the operator, because a version that is not kept is a hole
    ''' in the history. The page, when open, reads the versions again.
    ''' </summary>
    Private Async Function PastreazaVersiuneaAsync(k_fisier As String) As Task
        Try
            Dim k_linii As List(Of SumarAngajamentFx) = Await Task.Run(Function() SumarAngajamenteExcel.Read(k_fisier)).ConfigureAwait(True)
            Await SumarApi().SaveSumarVersiuneAsync(k_linii, CancellationToken.None).ConfigureAwait(True)
            For Each k_vedere As SumarAngajamenteView In VederileSumarAngajamente()
                Await k_vedere.NoteSavedAsync().ConfigureAwait(True)
            Next
        Catch ex As Exception When TypeOf ex Is ApiException OrElse TypeOf ex Is InvalidDataException
            ' Both carry a sentence in Romanian made for the operator: said on the page (when open) and in a box.
            GlobalErrorLog.Write("MainForm.PastreazaVersiuneaAsync", ex)
            Dim k_sentence As String = "Lista angajamentelor active nu a putut fi păstrată: " & ex.Message
            For Each k_v As SumarAngajamenteView In VederileSumarAngajamente() : k_v.ShowProblem(k_sentence) : Next
            KBotMessage.Show(Me, k_sentence, "Sumar Angajamente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Function

    ' The views of the list that exist now (slice 0097-15): the one of the page, when the operator has opened it (otherwise it reads the versions when it
    ' opens), and the one inside the main «Sumar» view, once that view was created. Both are told what the shell learns (a version stored, a failure, the source).
    Private Function VederileSumarAngajamente() As List(Of SumarAngajamenteView)
        Dim k_list As New List(Of SumarAngajamenteView)()
        If _sumarAngajamenteForm IsNot Nothing AndAlso Not _sumarAngajamenteForm.IsDisposed Then k_list.Add(_sumarAngajamenteForm.View)
        Dim k_view As IAngajamentView = Nothing
        If _state.Views.TryGetValue("sumar", k_view) Then
            Dim k_sumar As SumarView = TryCast(k_view, SumarView)
            If k_sumar IsNot Nothing Then k_list.Add(k_sumar.Overview)
        End If
        Return k_list
    End Function

    ' The source of the title bar, to every view of the list.
    Private Sub AnuntaSursaSumarAngajamente(k_ss As String)
        For Each k_v As SumarAngajamenteView In VederileSumarAngajamente()
            k_v.SetSursa(k_ss)
        Next
    End Sub

    ''' <summary>
    ''' The button of a row: the whole download of that angajament, exactly as the right icon of its node in the tree does (same robot queue,
    ''' same questions, same failures shown). Returns when the task has finished.
    ''' </summary>
    Private Async Function SincronizeazaDinSumarAsync(k_cod As String) As Task
        Await PuneNodulInCoadaAsync(k_cod)
    End Function

    ' The angajament to select once the «Sumar Angajamente» window has closed (see SelecteazaDinSumar).
    Private _selectDupaSumar As String = String.Empty

    ''' <summary>
    ''' «Selecteaza in K-BOT» of the menu of a group row: the main window comes to the front (the shell, opened if a page or the opening page was on screen)
    ''' and the angajament is selected in its tree, as a click on its row does. From the window «Sumar Angajamente» the window closes first (it covers the main one).
    ''' UI boundary (async Sub): logs and tells the operator.
    ''' </summary>
    Friend Async Sub SelecteazaDinSumar(k_cod As String)
        Try
            If String.IsNullOrWhiteSpace(k_cod) Then Return
            If _sumarAngajamenteForm IsNot Nothing AndAlso Not _sumarAngajamenteForm.IsDisposed Then
                ' DeschideSumarAngajamente goes on from here when the window is gone.
                _selectDupaSumar = k_cod
                _sumarAngajamenteForm.Close()
                Return
            End If
            Await SelecteazaInKbotAsync(k_cod)
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.SelecteazaDinSumar", ex)
            KBotMessage.Show(Me, "Angajamentul nu a putut fi selectat în K-BOT. Detalii în jurnalul de erori.",
                             "Sumar Angajamente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' Shell to the front + the angajament selected in the tree (PrepareAngajamentAsync tells the operator why when it cannot be done).
    Private Async Function SelecteazaInKbotAsync(k_cod As String) As Task
        Await PrepareAngajamentAsync(CodRef(ViewPrefix & "sumar", k_cod))
    End Function

End Class
