Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Forexe
Imports KBot.Theming

''' <summary>
''' The pictures of the FOREXE page (operator, 28.09.2026), taken while the operator works and
''' sent to the server once the ingest has written the rows they hang off. Slice 0086-02: moved
''' out of <c>KbotForm.ForexeWatch.vb</c> without any change of behaviour; the form keeps one
''' instance (<c>_captures</c>).
''' </summary>
''' <remarks>
''' Every method here is called from the UI thread and keeps the contract it had in the form:
''' a picture that cannot be taken or sent is SAID (console, <see cref="CapturiLog"/>) and never
''' thrown, because what the pictures illustrate is already saved.
''' </remarks>
Friend NotInheritable Class CaptureFlow

    Private ReadOnly _host As IShellHost
    Private ReadOnly _owner As IWin32Window
    Private ReadOnly _controller As ForexeController
    Private ReadOnly _capturiApi As IForexeCapturiApi
    Private ReadOnly _reservationSessionOpen As Func(Of String, Boolean)

    ''' <param name="k_reservationSessionOpen">
    ''' True when the angajament has reservation edits still kept (the watcher's memory): its
    ''' pictures are then NOT deleted, because the «DA» that takes the rows is yet to come.
    ''' </param>
    Friend Sub New(k_host As IShellHost, k_owner As IWin32Window, k_controller As ForexeController,
                   k_capturiApi As IForexeCapturiApi, k_reservationSessionOpen As Func(Of String, Boolean))
        If k_host Is Nothing Then Throw New ArgumentNullException(NameOf(k_host))
        If k_owner Is Nothing Then Throw New ArgumentNullException(NameOf(k_owner))
        If k_controller Is Nothing Then Throw New ArgumentNullException(NameOf(k_controller))
        If k_reservationSessionOpen Is Nothing Then Throw New ArgumentNullException(NameOf(k_reservationSessionOpen))
        _host = k_host
        _owner = k_owner
        _controller = k_controller
        _capturiApi = k_capturiApi
        _reservationSessionOpen = k_reservationSessionOpen
    End Sub

    ''' <summary>
    ''' The two pictures the ALOP guide asks for a reception (p.21-22): the Recepții tab as
    ''' the save left it, then «Informații complete contract» with its table pushed to the
    ''' right end (K-BOT presses the button itself, behind the veil, and comes back with
    ''' «Înapoi»). A picture that cannot be taken is said on the console, never thrown: the
    ''' reception is already saved in FOREXE.
    ''' </summary>
    ''' <param name="k_marcaj">
    ''' Slice 02EF-10: the snapshot number (IDRH) K-BOT itself reserved for the reception when the robot writes it from the e-invoice window; the
    ''' pictures then carry it from the start. 0 (the operator's own save in the page) = the number is filled in later from the page's marker.
    ''' </param>
    Friend Async Function TakeReceptionPicturesAsync(cod As String, Optional k_marcaj As Integer = 0) As Task
        Try
            Dim k_receptii As CapturaForexe =
                Await _controller.IaCapturaAsync(cod, CapturaStore.FelReceptie, CapturaStore.MomentReceptii)
            Dim k_info As CapturaForexe = Await _controller.IaCapturaInfoCompleteAsync(cod)
            If k_marcaj > 0 Then
                If k_receptii IsNot Nothing Then CapturaStore.PuneMarcaj(k_receptii, k_marcaj)
                If k_info IsNot Nothing Then CapturaStore.PuneMarcaj(k_info, k_marcaj)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("CaptureFlow.TakeReceptionPicturesAsync", ex)
            _controller.SpuneStare("Capturile recepției nu s-au putut face: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' The pictures waiting on disk for this angajament go to the server, each on the number
    ''' the page's marker named (the DDF revision for a reservation, the reception snapshot
    ''' for a reception). One that goes is taken off the disk. The ones that do not go are
    ''' deleted too, without asking (operator, 01.12.2026, slice 0106-02): see
    ''' <see cref="DeleteNotSent"/> for the ones that stay.
    ''' </summary>
    Friend Async Function SendAsync(cod As String, fel As String) As Task
        Const Sursa As String = "CaptureFlow.SendAsync"
        Dim ramase As New List(Of KeyValuePair(Of CapturaForexe, String))()
        Dim trimise As Integer = 0
        Try
            Dim lista As List(Of CapturaForexe) = _controller.CapturileDe(cod, fel)
            If lista.Count = 0 Then
                ' Case 1 (operator, 28.09.2026): said on the console and in the log, with what IS
                ' on disk - a picture kept under another code (or «fara_cod») shows up there.
                Dim mesaj As String = $"«{cod}»: nicio captură de {fel} de trimis — nu există niciuna în " &
                                      $"«{CapturaStore.FolderAngajament(cod)}»."
                _controller.SpuneStare(mesaj)
                CapturiLog.Write(Sursa, mesaj & $" Pe disc: {CapturaStore.Inventar()}.", KBotLogLevel.Warn)
                Return
            End If
            CapturiLog.Write(Sursa, $"«{cod}»: trimit {lista.Count} captură(i) de {fel}.")
            For Each captura As CapturaForexe In lista
                If captura.Marcaj <= 0 Then
                    ramase.Add(New KeyValuePair(Of CapturaForexe, String)(
                        captura, "nu are numărul pe care să se sprijine"))
                    CapturiLog.Write(Sursa, "NU se trimite (fără număr — marcajul nu a fost primit pentru acest cod): " &
                                            CapturaStore.Descrie(captura), KBotLogLevel.Warn)
                    Continue For
                End If
                Try
                    Dim octeti As Byte() = CapturaStore.CitesteOcteti(captura)
                    If octeti Is Nothing OrElse octeti.Length = 0 Then
                        ramase.Add(New KeyValuePair(Of CapturaForexe, String)(captura, "fișierul e gol"))
                        CapturiLog.Write(Sursa, "NU se trimite (fișier gol sau lipsă): " & CapturaStore.Descrie(captura),
                                         KBotLogLevel.Warn)
                        Continue For
                    End If
                    Dim receptie As Boolean = String.Equals(fel, CapturaStore.FelReceptie, StringComparison.OrdinalIgnoreCase)
                    CapturiLog.Write(Sursa, $"PUT /api/forexe/capturi/{If(receptie, "receptie", "rezervare")}/{captura.Marcaj} " &
                                            $"({octeti.Length \ 1024} KB): {CapturaStore.Descrie(captura)}")
                    Dim id As Integer
                    If receptie Then
                        id = Await _host.WithReauth(Of Integer)(
                            Function() _capturiApi.UrcaCapturaReceptieAsync(
                                captura.Marcaj, cod, captura.Nume, captura.Moment, octeti, CancellationToken.None))
                    Else
                        id = Await _host.WithReauth(Of Integer)(
                            Function() _capturiApi.UrcaCapturaRezervareAsync(
                                captura.Marcaj, cod, captura.Nume, captura.Moment, octeti, CancellationToken.None))
                    End If
                    If id > 0 Then
                        CapturiLog.Write(Sursa, $"Salvată pe server cu cheia {id}; se șterge de pe disc: {captura.Nume}")
                        CapturaStore.Sterge(captura)
                        trimise += 1
                    Else
                        ramase.Add(New KeyValuePair(Of CapturaForexe, String)(captura, "serverul nu a întors cheia"))
                        CapturiLog.Write(Sursa, "Serverul nu a întors cheia: " & captura.Nume, KBotLogLevel.Warn)
                    End If
                Catch ex As Exception
                    ' One picture that will not go must not stop the others.
                    GlobalErrorLog.Write(Sursa, ex)
                    ramase.Add(New KeyValuePair(Of CapturaForexe, String)(captura, ex.Message))
                    CapturiLog.Write(Sursa, $"Trimiterea a eșuat ({ex.GetType().Name}): {ex.Message} — {captura.Nume}",
                                     KBotLogLevel.Error)
                End Try
            Next
        Catch ex As Exception
            GlobalErrorLog.Write(Sursa, ex)
            _controller.SpuneCapturi(Sursa, "Capturile nu au putut fi trimise: " & ex.Message, KBotLogLevel.Error)
            Return
        End Try

        If trimise > 0 Then
            _controller.SpuneStare($"{trimise} captură(i) din FOREXE au fost salvate pentru «{cod}».")
        End If
        CapturiLog.Write(Sursa, $"«{cod}», {fel}: {trimise} trimise, {ramase.Count} netrimise.",
                         If(ramase.Count > 0, KBotLogLevel.Warn, KBotLogLevel.Info))
        If ramase.Count > 0 Then DeleteNotSent(cod, fel, ramase)
    End Function

    ''' <summary>
    ''' Deletes the pictures that did not reach the server; each one is written in
    ''' <see cref="CapturiLog"/> with the reason it was not sent. A reservation session still
    ''' being worked on is NOT touched: its «before» picture waits for the number the first
    ''' save reserves, and its rows are not in K-BOT until «DA» - deleting them now would
    ''' take them out of the document.
    ''' </summary>
    Private Sub DeleteNotSent(cod As String, fel As String,
                              ramase As List(Of KeyValuePair(Of CapturaForexe, String)))
        Try
            Dim sesiuneDeschisa As Boolean =
                String.Equals(fel, CapturaStore.FelRezervare, StringComparison.OrdinalIgnoreCase) AndAlso
                _reservationSessionOpen(cod)
            Dim k_toDelete As New List(Of KeyValuePair(Of CapturaForexe, String))()
            For Each kvp As KeyValuePair(Of CapturaForexe, String) In ramase
                Dim c As CapturaForexe = kvp.Key
                ' The «before» picture of today with no number yet: the first save is still to come.
                Dim inainteFaraNumar As Boolean =
                    String.Equals(c.Moment, CapturaStore.MomentInainte, StringComparison.OrdinalIgnoreCase) AndAlso
                    c.Marcaj <= 0 AndAlso c.LuataLa.Date = Date.Today
                If sesiuneDeschisa OrElse inainteFaraNumar Then Continue For
                k_toDelete.Add(kvp)
            Next

            Dim folder As String = CapturaStore.FolderAngajament(cod)
            Dim inLucru As Integer = ramase.Count - k_toDelete.Count
            If inLucru > 0 Then
                _controller.SpuneCapturi("CaptureFlow.DeleteNotSent",
                    $"{inLucru} captură(i) ale sesiunii de rezervări în lucru rămân pe disc ({folder}) " &
                    $"— sesiune deschisă: {If(sesiuneDeschisa, "da", "nu")}; nu se șterg.")
            End If
            If k_toDelete.Count = 0 Then Return

            CapturiLog.Write("CaptureFlow.DeleteNotSent",
                             $"Se șterg automat {k_toDelete.Count} captură(i) netrimise ale lui «{cod}».",
                             KBotLogLevel.Warn)
            For Each kvp As KeyValuePair(Of CapturaForexe, String) In k_toDelete
                CapturiLog.Write("CaptureFlow.DeleteNotSent",
                                 $"Șterg: {CapturaStore.Descrie(kvp.Key)} (motiv netrimis: {kvp.Value})")
                CapturaStore.Sterge(kvp.Key)
            Next
            ' Sterge logs and swallows; what is still on disk is said once.
            Dim neSterse As Integer = k_toDelete.Where(Function(kvp) IO.File.Exists(kvp.Key.Fisier)).Count()
            If neSterse > 0 Then
                CapturiLog.Write("CaptureFlow.DeleteNotSent",
                                 $"{neSterse} captură(i) nu s-au putut șterge din «{folder}».", KBotLogLevel.Error)
                KBotMessage.Show(_owner, $"{neSterse} captură(i) nu s-au putut șterge. Fișierele sunt în «{folder}».",
                                 "Capturi FOREXE", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("CaptureFlow.DeleteNotSent", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The pictures of this angajament are NOT sent this time, and why - on the console and in
    ''' <see cref="CapturiLog"/>, only when there is something waiting on disk (a download of an
    ''' angajament nobody photographed has nothing to say here).
    ''' </summary>
    Friend Sub SayNotSent(cod As String, motiv As String)
        Try
            Dim asteapta As List(Of CapturaForexe) = CapturaStore.AleSale(cod)
            If asteapta.Count = 0 Then Return
            _controller.SpuneCapturi("CaptureFlow.SayNotSent",
                $"«{cod}»: {asteapta.Count} captură(i) NU se trimit acum — {motiv}. Rămân în " &
                $"«{CapturaStore.FolderAngajament(cod)}» pentru următoarea descărcare.", KBotLogLevel.Warn)
        Catch ex As Exception
            GlobalErrorLog.Write("CaptureFlow.SayNotSent", ex)
        End Try
    End Sub

End Class
