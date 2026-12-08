Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.App
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' The signer edition (slice TRAY-02): the windows where the user sees and signs the documents, opened by the tray itself.
''' They are the windows of K-BOT (<see cref="DirectorForm"/> for a director, <see cref="DeSemnatRestransForm"/> for a Secretar or an
''' Administrator), taken from <c>KBot.App.dll</c>; there is no <c>KBot.App.exe</c> next to the tray, so nothing else of K-BOT can be
''' opened from here. They talk to the server through the tray's own session (<see cref="TrayChecker"/>).
''' </summary>
Friend NotInheritable Class SignerWindows

    Private Const Caption As String = "K-BOT — documente de semnat"

    Private ReadOnly _checker As TrayChecker
    Private _open As Boolean
    Private _director As DirectorForm

    Friend Sub New(k_checker As TrayChecker)
        ArgumentNullException.ThrowIfNull(k_checker)
        _checker = k_checker
    End Sub

    ''' <summary>Is a signing window open? The tray does not read the list or sign out underneath it.</summary>
    Friend ReadOnly Property IsOpen As Boolean
        Get
            Return _open
        End Get
    End Property

    ''' <summary>
    ''' Opens the window of the signed-in role, with <paramref name="k_document"/> picked when there is one (the click on a row of the
    ''' message above the clock). DIR1-05: the director's window holds every unit of the director and moves the session itself. A
    ''' document signed with another role moves the session to its unit first, and back when the window is closed. The task ends
    ''' when the window is closed. UI boundary: logged and shown.
    ''' </summary>
    Friend Async Function OpenAsync(Optional k_document As DdfDeSemnat = Nothing) As Task
        Try
            TrayLog.Write("window", $"open requested, document {k_document?.Kind} {k_document?.Idrev} of unit {k_document?.DbName}, already open={_open}")
            Dim k_session As SessionContext = _checker.Session
            If _open Then
                If _director Is Nothing OrElse k_document Is Nothing Then Return
                If Not DirectorForm.EsteDocumentAlDirectorului(k_document) Then
                    KBotMessage.Show($"Documentul este al unității «{k_document.NumeUnitate}». Închideți fereastra deschisă, apoi alegeți-l din nou.",
                                     Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                _director.SelecteazaRevizia(k_document.Idrev, k_document.Kind, k_document.DbName)
                Return
            End If
            If Not k_session.IsAuthenticated Then
                TrayLog.Write("window", "not opened: the tray has no signed-in session")
                KBotMessage.Show("Autentificați-vă mai întâi: faceți clic pe iconiță.", Caption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Set before the first await: no check and no second window while the unit is being changed.
            _open = True
            Try
                Dim k_homeDc As String = Nothing
                Dim k_directorDoes As Boolean = DirectorForm.EsteDirector(k_session) AndAlso DirectorForm.EsteDocumentAlDirectorului(k_document)
                If k_document IsNot Nothing AndAlso Not k_directorDoes AndAlso Not IsSessionUnit(k_document) Then
                    Dim k_before As String = k_session.DbName
                    If Not Await _checker.SwitchToUnitAsync(k_document.DbName, CancellationToken.None).ConfigureAwait(True) Then
                        KBotMessage.Show($"Documentul unității «{k_document.NumeUnitate}» nu se poate deschide de aici. Deschideți-l din K-BOT.",
                                         Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    k_homeDc = k_before
                End If
                Try
                    ShowSigningWindow(k_session, k_document)
                Catch ex As Exception
                    GlobalErrorLog.Write("SignerWindows.OpenAsync", ex)
                    KBotMessage.Show("Fereastra documentelor de semnat nu a putut fi deschisă. Detalii în jurnalul de erori.", Caption,
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
                _director = Nothing
                If k_homeDc IsNot Nothing Then Await ReturnHomeAsync(k_homeDc).ConfigureAwait(True)
            Finally
                _director = Nothing
                _open = False
                TrayLog.Write("window", "the window was closed")
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("SignerWindows.OpenAsync", ex)
            KBotMessage.Show("Fereastra documentelor de semnat nu a putut fi deschisă. Detalii în jurnalul de erori.", Caption,
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Function IsSessionUnit(k_document As DdfDeSemnat) As Boolean
        Return String.IsNullOrEmpty(k_document.DbName) OrElse
               String.Equals(k_document.DbName, _checker.Session.DbName, StringComparison.OrdinalIgnoreCase)
    End Function

    ' The window of the role, modal. Reached only through OpenAsync, which logs.
    Private Sub ShowSigningWindow(k_session As SessionContext, k_document As DdfDeSemnat)
        TrayLog.Write("window", $"role {k_session.Role} on unit {k_session.DbName}")
        If DeSemnatRestransForm.EsteRolRestrans(k_session) Then
            TrayLog.Write("window", "opening the restricted window (Secretar / Administrator)")
            Using k_form As New DeSemnatRestransForm(_checker.Api, k_session, _checker.Auth, AddressOf NewSignIn)
                k_form.ShowDialog()
            End Using
        ElseIf DirectorForm.EsteDirector(k_session) Then
            TrayLog.Write("window", "opening the director's window")
            Using k_form As New DirectorForm(_checker.Api, k_session, _checker.Auth, AddressOf NewSignIn)
                If k_document IsNot Nothing Then
                    k_form.IdrevInitial = k_document.Idrev
                    k_form.KindInitial = k_document.Kind
                    k_form.DcInitial = k_document.DbName
                End If
                _director = k_form
                k_form.ShowDialog()
            End Using
        Else
            TrayLog.Write("window", "not opened: the role has no list in this program")
            KBotMessage.Show("Rolul dvs. nu are documente de semnat în această aplicație.", Caption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Back on the unit the tray was on. A failure is logged only: the next check works on whatever unit the session is left on.
    Private Async Function ReturnHomeAsync(k_homeDc As String) As Task
        Try
            Await _checker.SwitchToUnitAsync(k_homeDc, CancellationToken.None).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SignerWindows.ReturnHomeAsync", ex)
        End Try
    End Function

    ' The sign-in window the signing windows open when the session expired or a document of another unit asks for it: the same window as
    ' K-BOT's, but without the K-BOT update service (Nothing) -- it only signs in, on the tray's session.
    Private Function NewSignIn() As LoginForm
        Return New LoginForm(_checker.Auth, _checker.Session, Nothing)
    End Function
End Class
