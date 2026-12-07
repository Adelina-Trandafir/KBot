Imports System.Threading
Imports KBot.Common
Imports Newtonsoft.Json.Linq

' =============================================================================
'  Watch - the JS to .NET pipe of the floating K-BOT menu (slice 0073).
'
'  JS: Services/JavaScripts/ForexeWatch.js (Build Action = Embedded Resource)
'
'  Same two facts as the recorder shape this file:
'
'  1. ExposeFunctionAsync cannot be undone and throws on a second registration
'     of the same name, so the callback is installed once per executor
'     (_watchInstalled) and "stop" only flips a flag on both sides.
'
'  2. AddInitScriptAsync reaches FUTURE navigations only; the page already on
'     screen is injected with EvaluateAsync. The guard in the script makes the
'     second install harmless.
'
'  While a robot job drives the page the watcher is SUSPENDED: the robot's own
'  clicks would arm operations («Angajament nou» is the first thing Creare
'  Angajament.wfl presses), and a menu sitting over a target would make a
'  Playwright click fail with «element intercepts pointer events».
' =============================================================================
Partial Public Class WorkflowExecutor

    Private _watchInstalled As Boolean = False
    Private _watchActive As Boolean = False
    Private _watchSuspended As Boolean = False

    ''' <summary>Raised on the Playwright callback thread - marshal before touching UI.</summary>
    Public Event OnWatchEvent(ev As ForexeWatchEvent)

    ''' <summary>True while the floating menu is installed and its events are forwarded.</summary>
    Public ReadOnly Property WatchingActive As Boolean
        Get
            Return _watchActive
        End Get
    End Property

    ' =========================================================================
    '  StartWatchingAsync - installs the menu in the page (once) and opens the pipe
    ' =========================================================================
    Public Async Function StartWatchingAsync() As Task
        If _page Is Nothing OrElse _page.IsClosed Then Throw New InvalidOperationException(
            "Browserul nu este pornit. Nu pot instala meniul K-BOT în pagină.")

        If Not _watchInstalled Then
            Dim initEx As Exception = Nothing
            Try
                Await _page.ExposeFunctionAsync(Of String)(
                    "_kbotWatchCallback", AddressOf HandleWatchPayload)
                Await _page.AddInitScriptAsync(GetEmbeddedJs("ForexeWatch.js"))
                ' The page already on screen needs the script now. Wrapped in an arrow
                ' function so Playwright treats it as a function to call.
                Await _page.EvaluateAsync(Of Object)(
                    "() => { " & GetEmbeddedJs("ForexeWatch.js") & " }")
            Catch ex As Exception
                initEx = ex
            End Try

            If initEx IsNot Nothing Then
                GlobalErrorLog.Write("WorkflowExecutor.StartWatchingAsync", initEx)
                _logger.LogError($"[Urmărire] Eroare la instalarea meniului K-BOT: {initEx.Message}")
                Throw New InvalidOperationException(
                    "Nu am putut instala meniul K-BOT în pagină: " & initEx.Message, initEx)
            End If

            _watchInstalled = True
        End If

        _watchActive = True
        ' The operator's page choices (developer tools, CSS rules) go in every time the menu
        ' is (re)started: a change made in «Setări» reaches the page at the next dock.
        Await ApplyWatchConfigAsync(ForexeWatchConfig.JsonNow())
        ' A stale page-side suspension (a job that died mid-way) is lifted here - but NOT
        ' one a job holds right now (slice 0074: the shell's «Browser» view docks the browser
        ' while a job may be running, and waking the watcher under the robot would arm
        ' operations on its clicks). RunJobAsync lifts its own hold when it is done.
        If Not _watchSuspended Then Await SetWatchSuspendedAsync(False)
        _logger.LogInfo("[Urmărire] Meniul K-BOT e în pagină; urmăresc operațiunile FOREXE.")
    End Function

    ''' <summary>
    ''' The angajament code the page shows RIGHT NOW (its header), or an empty string when
    ''' there is none, the menu is not installed, or the page cannot answer (mid-navigation).
    ''' Slice 0074: the shell's view asks this once it has docked, before deciding whether the
    ''' selected node still has to be opened - the "page" event of the resume would arrive
    ''' too late for that decision.
    ''' </summary>
    Public Async Function ReadPageAngajamentAsync() As Task(Of String)
        If Not _watchInstalled Then Return String.Empty
        If _page Is Nothing OrElse _page.IsClosed Then Return String.Empty
        Try
            Dim cod As String = Await _page.EvaluateAsync(Of String)(
                "() => (window._kbotWatch && window._kbotWatch.getCod) ? (window._kbotWatch.getCod() || '') : ''")
            Return If(cod, String.Empty).Trim()
        Catch ex As Exception
            GlobalErrorLog.Write("WorkflowExecutor.ReadPageAngajamentAsync", ex)
            _logger.LogDebug($"[Urmărire] Nu am putut citi codul din pagină: {ex.Message}")
            Return String.Empty
        End Try
    End Function

    ''' <summary>
    ''' Hands the page the operator's choices (<see cref="ForexeWatchConfig"/>): the script
    ''' applies them at once and keeps them in the page's own storage, so the next load
    ''' starts styled before its first paint. Quiet when the menu is not in the page yet or
    ''' the page is mid-navigation: the next StartWatchingAsync sends them again.
    ''' </summary>
    Public Async Function ApplyWatchConfigAsync(json As String) As Task
        If Not _watchInstalled Then Return
        If _page Is Nothing OrElse _page.IsClosed Then Return
        If String.IsNullOrWhiteSpace(json) Then Return
        Try
            Await _page.EvaluateAsync(Of Object)(
                "(c) => { if (window._kbotWatch && window._kbotWatch.configure) { window._kbotWatch.configure(c); } }",
                json)
            _logger.LogDebug("[Urmărire] Setările paginii (stiluri, unelte dezvoltator) au fost trimise în pagină.")
        Catch ex As Exception
            GlobalErrorLog.Write("WorkflowExecutor.ApplyWatchConfigAsync", ex)
            _logger.LogDebug($"[Urmărire] Setările paginii nu au ajuns în pagină: {ex.Message}")
        End Try
    End Function

    ''' <summary>
    ''' The page's element outline as the script sees it: a JSON array of
    ''' <c>{depth, tag, selector, id, classes, text, style}</c>, for the «Din pagină» picker
    ''' of the settings window. "[]" when there is no page or the menu is not installed.
    ''' </summary>
    Public Async Function ReadPageElementsAsync() As Task(Of String)
        If Not _watchInstalled Then Return "[]"
        If _page Is Nothing OrElse _page.IsClosed Then Return "[]"
        Try
            Dim json As String = Await _page.EvaluateAsync(Of String)(
                "() => (window._kbotWatch && window._kbotWatch.listElements) ? window._kbotWatch.listElements() : '[]'")
            Return If(String.IsNullOrWhiteSpace(json), "[]", json)
        Catch ex As Exception
            GlobalErrorLog.Write("WorkflowExecutor.ReadPageElementsAsync", ex)
            _logger.LogDebug($"[Urmărire] Nu am putut citi elementele paginii: {ex.Message}")
            Return "[]"
        End Try
    End Function

    ''' <summary>
    ''' Draws the script's frame over the element at <paramref name="index"/> of the last
    ''' <see cref="ReadPageElementsAsync"/> listing, scrolled into view; a negative index
    ''' takes the frame away. Returns the script's word: "shown", "gone" (the page changed
    ''' since the listing) or "cleared"; "" when there is no page or no menu in it.
    ''' </summary>
    Public Async Function HighlightPageElementAsync(index As Integer) As Task(Of String)
        If Not _watchInstalled Then Return String.Empty
        If _page Is Nothing OrElse _page.IsClosed Then Return String.Empty
        Try
            Dim word As String = Await _page.EvaluateAsync(Of String)(
                "(i) => (window._kbotWatch && window._kbotWatch.highlightElement) ? window._kbotWatch.highlightElement(i) : ''",
                index)
            Return If(word, String.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("WorkflowExecutor.HighlightPageElementAsync", ex)
            _logger.LogDebug($"[Urmărire] Nu am putut evidenția elementul în pagină: {ex.Message}")
            Return String.Empty
        End Try
    End Function

    ''' <summary>Stops forwarding events. The page side script stays installed.</summary>
    Public Sub StopWatching()
        _watchActive = False
        _logger.LogInfo("[Urmărire] Urmărirea operațiunilor FOREXE oprită.")
    End Sub

    ' =========================================================================
    '  SetWatchSuspendedAsync - hides the menu and mutes the watcher while a job runs
    ' =========================================================================
    ''' <summary>
    ''' Suspends (True) or resumes (False) the in-page watcher. Safe to call at any time:
    ''' when the script is not installed or the page is mid-navigation it only records the
    ''' flag, which the callback reads too, so nothing the robot does is ever forwarded.
    ''' While suspended the page is covered by a solid backdrop in the theme's colour, with a card that asks the operator to wait;
    ''' <paramref name="message"/> is the card's title (the job's name), the script's own
    ''' wording when empty.
    ''' </summary>
    Public Async Function SetWatchSuspendedAsync(suspended As Boolean,
                                                 Optional message As String = Nothing) As Task
        _watchSuspended = suspended
        If Not _watchInstalled Then Return
        If _page Is Nothing OrElse _page.IsClosed Then Return
        Try
            Dim arg As String = New JObject(
                New JProperty("s", suspended),
                New JProperty("m", If(message, String.Empty))).ToString(Newtonsoft.Json.Formatting.None)
            Await _page.EvaluateAsync(Of Object)(
                "(a) => { const o = JSON.parse(a); if (window._kbotWatch) { window._kbotWatch.setSuspended(o.s, o.m); } }",
                arg)
        Catch ex As Exception
            ' The page may be navigating right now; the flag above still guards the
            ' callback, and the script re-reads sessionStorage on the next page anyway.
            GlobalErrorLog.Write("WorkflowExecutor.SetWatchSuspendedAsync", ex)
            _logger.LogDebug($"[Urmărire] Nu am putut comuta suspendarea în pagină: {ex.Message}")
        End Try
    End Function

    ' =========================================================================
    '  HandleWatchPayload - callback boundary: log and swallow, never rethrow
    ' =========================================================================
    Private Sub HandleWatchPayload(jsonArgs As String)
        If Not _watchActive OrElse _watchSuspended Then Return

        Dim ev As ForexeWatchEvent = Nothing
        Dim parseEx As Exception = Nothing
        Try
            Dim obj As JObject = JObject.Parse(jsonArgs)
            ' Slice 0076: a marker request is not an operation - answered here, never raised.
            If String.Equals(TextOf(obj, "event"), "marcaj", StringComparison.OrdinalIgnoreCase) Then
                Dim cod As String = TextOf(obj, "cod")
                If String.IsNullOrWhiteSpace(cod) Then cod = TextOf(obj, "codAtStart")
                RaspundeLaMarcaj(TextOf(obj, "requestId"), TextOf(obj, "tip"), cod)
                Return
            End If
            ' Operator, 28.09.2026: the page holds a click and asks for a picture of the
            ' page as it stands. Answered here too, never raised as an operation.
            If String.Equals(TextOf(obj, "event"), "captura", StringComparison.OrdinalIgnoreCase) Then
                RaspundeLaCaptura(TextOf(obj, "requestId"), TextOf(obj, "tip"))
                Return
            End If
            ev = BuildWatchEvent(obj)
        Catch ex As Exception
            parseEx = ex
        End Try

        If parseEx IsNot Nothing Then
            GlobalErrorLog.Write("WorkflowExecutor.HandleWatchPayload", parseEx)
            _logger.LogWarning($"[Urmărire] Mesaj ignorat (JSON invalid): {parseEx.Message}")
            Return
        End If
        If ev Is Nothing Then Return

        Select Case ev.Kind
            Case ForexeWatchEventKind.Started
                _logger.LogAction($"[Urmărire] A început «{ev.Label}»" &
                                  If(String.IsNullOrEmpty(ev.CodLaStart), "", $" pe «{ev.CodLaStart}»") & ".")
            Case ForexeWatchEventKind.Finished
                _logger.LogSuccess($"[Urmărire] «{ev.Label}» s-a salvat" &
                                   If(String.IsNullOrEmpty(ev.CodEfectiv), "", $" — angajament «{ev.CodEfectiv}»") &
                                   If(String.IsNullOrEmpty(ev.Message), "", $" ({ev.Message})") & ".")
            Case ForexeWatchEventKind.Cancelled
                _logger.LogWarning($"[Urmărire] «{ev.Label}» abandonată" &
                                   If(String.IsNullOrEmpty(ev.Message), "", $" ({ev.Message})") & ".")
            Case ForexeWatchEventKind.PageOpened
                ' Every navigation says this; Debug keeps the console readable.
                _logger.LogDebug("[Urmărire] Pagina arată " &
                                 If(String.IsNullOrEmpty(ev.CodAngajament), "niciun angajament.",
                                    $"angajamentul «{ev.CodAngajament}»."))
            Case Else
                If Not String.IsNullOrEmpty(ev.Message) Then _logger.LogDebug($"[Urmărire] {ev.Message}")
        End Select

        RaiseEvent OnWatchEvent(ev)
    End Sub

    ' =========================================================================
    '  Markers (slice 0076) - the page asks, the server reserves, the page is told
    ' =========================================================================
    ''' <summary>
    ''' Who reserves a marker: (tip = "rezervare" | "receptie", angajament code) -> the
    ''' marker text, e.g. "(IDREV: 112)". Set by the runner from what the shell registered;
    ''' Nothing = markers are not available, and the page saves without one.
    ''' </summary>
    Private _marcajProvider As Func(Of String, String, CancellationToken, Task(Of String))

    Public Sub SetMarcajProvider(provider As Func(Of String, String, CancellationToken, Task(Of String)))
        _marcajProvider = provider
    End Sub

    ' The page holds a save click until it gets an answer (or its own timeout runs out), so
    ' this ALWAYS answers - with the marker, or with an empty text and the reason.
    ' Async Sub from the Playwright callback: log and swallow, never rethrow.
    Private Async Sub RaspundeLaMarcaj(requestId As String, tip As String, cod As String)
        ' Slice 0114-26: the page asks whether a reservation may BEGIN - not a marker, answered on its own.
        If String.Equals(tip, MarcajeRecente.TipVerificaRezervare, StringComparison.Ordinal) Then
            Await RaspundeLaPoarta(requestId, cod).ConfigureAwait(False)
            Return
        End If

        Dim marcaj As String = String.Empty
        Dim motiv As String = String.Empty
        ' Slice 0097-16: the page gives up after a few seconds; with the login window on screen it must wait instead.
        Dim k_wait As EventHandler = Sub(k_sender As Object, k_e As EventArgs) SpunePaginiiSaAstepte(requestId)
        AddHandler ShellReauth.LoginWindowOpening, k_wait
        Try
            If _marcajProvider Is Nothing Then
                motiv = "K-BOT nu poate rezerva marcaje în sesiunea asta."
            ElseIf String.IsNullOrWhiteSpace(cod) Then
                motiv = "pagina nu arată codul angajamentului."
            Else
                marcaj = If(Await _marcajProvider(tip, cod.Trim(), CancellationToken.None), String.Empty)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("WorkflowExecutor.RaspundeLaMarcaj", ex)
            motiv = ex.Message
        Finally
            RemoveHandler ShellReauth.LoginWindowOpening, k_wait
        End Try

        If marcaj.StartsWith(MarcajeRecente.PrefixSalvareOprita, StringComparison.Ordinal) Then
            motiv = marcaj.Substring(MarcajeRecente.PrefixSalvareOprita.Length)
            _logger.LogWarning($"[Urmărire] Salvarea ({tip}) pe «{cod}» NU s-a trimis: {motiv}")
            CapturiLog.Write("WorkflowExecutor.RaspundeLaMarcaj", $"Salvarea ({tip}) pe angajamentul «{cod}» a fost oprită: {motiv}", KBotLogLevel.Warn)
            Await TrimiteRaspunsInPagina(requestId, "!stop", motiv).ConfigureAwait(False)
            Return
        End If

        If String.IsNullOrEmpty(marcaj) Then
            _logger.LogWarning($"[Urmărire] Salvarea ({tip}) pleacă fără marcaj K-BOT: {motiv}")
            CapturiLog.Write("WorkflowExecutor.RaspundeLaMarcaj",
                             $"Salvarea ({tip}) pe angajamentul «{cod}» pleacă FĂRĂ marcaj: {motiv} " &
                             "Capturile ei nu vor avea numărul pe care să se sprijine.", KBotLogLevel.Warn)
        Else
            _logger.LogInfo($"[Urmărire] Marcajul {marcaj} a fost pus în {If(tip = "rezervare", "motivul rezervării", "descrierea recepției")}.")
            CapturiLog.Write("WorkflowExecutor.RaspundeLaMarcaj",
                             $"Salvarea ({tip}) pe angajamentul «{cod}» primește marcajul {marcaj}.")
        End If

        Await TrimiteRaspunsInPagina(requestId, marcaj, motiv).ConfigureAwait(False)
    End Sub

    ' Slice 0114-26 (operator, 23.10.2026): no reservation is started in the FOREXE page while the angajament has
    ' reservations without a revision. The page holds the click that would start one until this answers: "ok" lets
    ' it through, an empty text + the reason keeps it out and the page shows the reason. Only the server's refusal
    ' stops the operator; a failure of the check itself lets the reservation begin (logged), because the page must
    ' not become unusable when K-BOT cannot be reached.
    Private Async Function RaspundeLaPoarta(requestId As String, cod As String) As Task
        Dim raspuns As String = "ok"
        Dim motiv As String = String.Empty
        Dim k_wait As EventHandler = Sub(k_sender As Object, k_e As EventArgs) SpunePaginiiSaAstepte(requestId)   ' slice 0097-16
        AddHandler ShellReauth.LoginWindowOpening, k_wait
        Try
            If _marcajProvider IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(cod) Then
                Dim k_text As String =
                    If(Await _marcajProvider(MarcajeRecente.TipVerificaRezervare, cod.Trim(), CancellationToken.None),
                       String.Empty)
                Const k_prefix As String = "blocat:"
                If k_text.StartsWith(k_prefix, StringComparison.Ordinal) Then
                    raspuns = String.Empty
                    motiv = k_text.Substring(k_prefix.Length).Trim()
                End If
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("WorkflowExecutor.RaspundeLaPoarta", ex)
            _logger.LogWarning($"[Urmărire] Nu am putut verifica rezervările fără revizie ale angajamentului «{cod}»: {ex.Message}. Rezervarea începe.")
        Finally
            RemoveHandler ShellReauth.LoginWindowOpening, k_wait
        End Try

        If raspuns.Length = 0 Then
            _logger.LogWarning($"[Urmărire] Rezervare oprită pe «{cod}»: {motiv}")
        End If
        Await TrimiteRaspunsInPagina(requestId, raspuns, motiv).ConfigureAwait(False)
    End Function

    ' Slice 0097-16: stops the page's own time limit for this request; the answer still comes through setMarcaj.
    ' Async Sub from an event: log and swallow, never rethrow.
    Private Async Sub SpunePaginiiSaAstepte(requestId As String)
        Try
            If _page Is Nothing OrElse _page.IsClosed Then Return
            Await _page.EvaluateAsync(Of Object)(
                "(id) => { if (window._kbotWatch && window._kbotWatch.waitMarcaj) { window._kbotWatch.waitMarcaj(id); } }",
                requestId).ConfigureAwait(False)
        Catch ex As Exception
            GlobalErrorLog.Write("WorkflowExecutor.SpunePaginiiSaAstepte", ex)
        End Try
    End Sub

    ' The answer to the page's request: its `setMarcaj(id, text, message)`.
    Private Async Function TrimiteRaspunsInPagina(requestId As String, text As String, motiv As String) As Task
        Try
            If _page Is Nothing OrElse _page.IsClosed Then Return
            Dim arg As String = New JObject(
                New JProperty("id", requestId),
                New JProperty("t", text),
                New JProperty("m", motiv)).ToString(Newtonsoft.Json.Formatting.None)
            Await _page.EvaluateAsync(Of Object)(
                "(a) => { const o = JSON.parse(a); if (window._kbotWatch && window._kbotWatch.setMarcaj) { window._kbotWatch.setMarcaj(o.id, o.t, o.m); } }",
                arg)
        Catch ex As Exception
            ' The page navigated meanwhile: its own timeout lets the save / the start through.
            GlobalErrorLog.Write("WorkflowExecutor.TrimiteRaspunsInPagina", ex)
            _logger.LogDebug($"[Urmărire] Răspunsul nu a ajuns în pagină: {ex.Message}")
        End Try
    End Function

    Private Shared Function BuildWatchEvent(obj As JObject) As ForexeWatchEvent
        Dim opName As String = TextOf(obj, "op")
        Dim detalii As JToken = obj("data")
        Return New ForexeWatchEvent With {
            .DetaliiJson = If(detalii Is Nothing OrElse detalii.Type = JTokenType.Null,
                              String.Empty, detalii.ToString(Newtonsoft.Json.Formatting.None)),
            .Kind = ForexeWatchEvent.ParseKind(TextOf(obj, "event")),
            .Operation = ForexeWatchEvent.ParseOperation(opName),
            .OperationName = opName,
            .Label = TextOf(obj, "label"),
            .CodAngajament = TextOf(obj, "cod"),
            .CodLaStart = TextOf(obj, "codAtStart"),
            .StartedAt = DateOf(obj, "startedAt"),
            .FinishedAt = DateOf(obj, "finishedAt"),
            .Url = TextOf(obj, "url"),
            .Message = TextOf(obj, "message")
        }
    End Function

    ''' <summary>ISO-8601 from the page (UTC, «Z»), turned into LOCAL time; Nothing when absent.</summary>
    Private Shared Function DateOf(obj As JObject, name As String) As Date?
        Dim text As String = TextOf(obj, name)
        If String.IsNullOrWhiteSpace(text) Then Return Nothing
        Dim parsed As DateTimeOffset
        If DateTimeOffset.TryParse(text, Globalization.CultureInfo.InvariantCulture,
                                   Globalization.DateTimeStyles.AssumeUniversal, parsed) Then
            Return parsed.LocalDateTime
        End If
        Return Nothing
    End Function

End Class
