Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Common

' The script-alert side of the PDFV2 trap (slice PDFV-01): the «Warning: JavaScript Window» boxes the DDF / ORD forms raise on
' open, and Adobe's script console. Same rules as AdobeSaveTrap (operator, 23-24.09.2026): press OK by MESSAGE, never
' keystrokes; only alerts whose text is on the operator's list are closed; the console is hidden only when it opened itself;
' an alert that survived every press is LEFT on screen (hidden, it kept the control blank for good).
'
' What replaced the sweep: an alert is judged when its SHOW event arrives; a pressed one is looked at again by the
' «script-retry» deadline; one whose text could not be judged yet (not readable / still changing) by the «script-recheck»
' deadline, a few times. (No «burst-end»: the viewer follows the alert windows themselves, see PdfV2Viewer.Keys.)
Partial Public NotInheritable Class PdfV2SaveTrap

    ' The text each alert had when it was last judged: two equal judgements in a row = the text is final.
    Private ReadOnly _lastText As New Dictionary(Of IntPtr, String)()

    Private Sub DismissScriptNoise(k_hwnd As IntPtr, k_facts As AdobeDialogFacts)
        If Not AdobeNativeMethods.IsWindowVisible(k_hwnd) Then
            Tr($"DismissScriptNoise {PdfV2Log.Hex(k_hwnd)}: not visible -> skipped")
            Return
        End If
        Dim k_isConsole As Boolean = AdobeSaveDialogFilter.StartsWithAny(k_facts.Title, ScriptConsoleTitles)
        Dim k_now As DateTime = DateTime.UtcNow
        Tr($"DismissScriptNoise {PdfV2Log.Hex(k_hwnd)} «{k_facts.Title}»: console={k_isConsole} " &
           $"sinceLastAlert={(k_now - _lastScriptAlert).TotalMilliseconds:0} ms sinceStart={(k_now - _startedAt).TotalMilliseconds:0} ms")
        If k_isConsole Then
            Dim k_afterAlert As Boolean = (k_now - _lastScriptAlert).TotalMilliseconds <= BurstQuietMs
            Dim k_afterLoad As Boolean = (k_now - _startedAt).TotalMilliseconds <= ConsoleAfterLoadMs
            If Not k_afterAlert AndAlso Not k_afterLoad Then
                ' Opened by the operator: theirs. Logged once per showing.
                If _seen.Add(k_hwnd) Then
                    Report($"Adobe script console 0x{k_hwnd.ToInt64():X} opened without an error - left alone.")
                End If
                Return
            End If
            _seen.Remove(k_hwnd)
        Else
            _lastScriptAlert = k_now
        End If
        PdfV2Log.Count("trap.script.message")
        Dim k_okButton As IntPtr = IntPtr.Zero
        Dim k_texts As New List(Of String)()
        For Each k_c As IntPtr In AdobeNativeMethods.Descendants(k_hwnd)
            Dim k_cls As String = AdobeNativeMethods.GetClass(k_c)
            If String.Equals(k_cls, "Button", StringComparison.OrdinalIgnoreCase) Then
                If k_okButton = IntPtr.Zero AndAlso AdobeNativeMethods.IsVisibleStyleSet(k_c) AndAlso
                   AdobeSaveDialogFilter.IsOkCaption(AdobeNativeMethods.ReadText(k_c)) Then k_okButton = k_c
            ElseIf k_cls.StartsWith("Static", StringComparison.OrdinalIgnoreCase) Then
                Dim k_t As String = AdobeNativeMethods.ReadText(k_c).Trim()
                If k_t.Length > 0 Then k_texts.Add(k_t.Replace(vbCr, " ").Replace(vbLf, " "))
            End If
        Next
        Dim k_message As String = String.Join(" ", k_texts)
        Dim k_text As String = If(k_texts.Count = 0, "(no readable text)", String.Join(" | ", k_texts))
        If k_text.Length > 500 Then k_text = k_text.Substring(0, 500) & "…"
        Dim k_what As String = If(k_isConsole, "Script console", "Script message")

        ' Only alerts whose message is on the operator's list are closed: the forms also use alerts to TELL the operator
        ' something, and those must stay on screen.
        If Not k_isConsole Then
            Dim k_rule As String = AdobeScriptAlertFilter.FirstMatch(k_message, AdobeScriptAlertFilter.Current())
            If k_rule Is Nothing Then
                If LeftToOperator.Add(k_hwnd) Then
                    Report($"{k_what} Adobe 0x{k_hwnd.ToInt64():X} left to the operator (its text is not on the auto-closed list): {k_text}")
                End If
                Tr($"DismissScriptNoise {PdfV2Log.Hex(k_hwnd)}: no trapped-alert pattern matches -> left on screen (text: {k_text})")
                ScheduleRecheck(k_hwnd, k_text)
                Return
            End If
            Tr($"DismissScriptNoise {PdfV2Log.Hex(k_hwnd)}: matches trapped-alert pattern «{k_rule}»")
            _recheck.Remove(k_hwnd)
        End If

        Dim k_attempts As Integer = 0
        ScriptAttempts.TryGetValue(k_hwnd, k_attempts)
        If Not k_isConsole AndAlso k_okButton <> IntPtr.Zero Then
            If k_attempts > 0 Then
                ' Pressed already: ONE escalating press per alert, no retry on a clock.
                Tr($"DismissScriptNoise {PdfV2Log.Hex(k_hwnd)}: pressed already -> nothing more to do here")
                Return
            End If
            ScriptAttempts(k_hwnd) = 1
            Dim k_async As Boolean
            Dim k_how As String = PressOkNow(k_hwnd, k_okButton, k_async)
            PdfV2Log.Count("trap.script.ok-pressed")
            LogPressed("script alert", "OK", k_facts.Title, k_text, k_how)
            Report($"{k_what} Adobe 0x{k_hwnd.ToInt64():X}: «OK» pressed ({k_how}): {k_text}")
            ' MEASURED 24.09.2026: the alert is MODAL to Adobe's view; hiding it left the control blank for good. So an alert
            ' that survived every way of pressing OK is LEFT ON SCREEN: the operator can press OK by hand.
            If Not k_async AndAlso AdobeNativeMethods.IsWindow(k_hwnd) AndAlso AdobeNativeMethods.IsWindowVisible(k_hwnd) AndAlso Dismissed.Add(k_hwnd) Then
                PdfV2Log.Count("trap.script.stuck")
                Report($"WARNING: {k_what} Adobe 0x{k_hwnd.ToInt64():X} did not close after «OK» was pressed every way - left on screen (hidden it would block Adobe): {k_text}")
            End If
            Return
        End If

        Dim k_hid As Boolean = AdobeNativeMethods.ShowWindow(k_hwnd, AdobeNativeMethods.SW_HIDE)
        PdfV2Log.Count("trap.script.hidden")
        LogPressed(If(k_isConsole, "script console", "script alert"), "(none: window hidden)", k_facts.Title, k_text, "ShowWindow SW_HIDE")
        Tr($"DismissScriptNoise {PdfV2Log.Hex(k_hwnd)}: ShowWindow(SW_HIDE) -> {k_hid} (okButton={PdfV2Log.Hex(k_okButton)}, attempts={k_attempts}); text: {k_text}")
        If Dismissed.Add(k_hwnd) Then
            Dim k_why As String = If(k_isConsole, "the console has no «OK»", If(k_okButton = IntPtr.Zero, "no «OK» button", $"«OK» pressed {k_attempts} times without effect"))
            Report($"{k_what} Adobe 0x{k_hwnd.ToInt64():X} «{k_facts.Title}» hidden ({k_why}): {k_text}")
        End If
    End Sub

    ' An alert not on the list: its text may not have been complete the first time. Judged again a few times, until the text
    ' is the same twice in a row or MaxRechecks is reached. Reached from DismissScriptNoise (transitive coverage).
    Private Sub ScheduleRecheck(k_hwnd As IntPtr, k_text As String)
        Dim k_previous As String = Nothing
        Dim k_had As Boolean = _lastText.TryGetValue(k_hwnd, k_previous)
        _lastText(k_hwnd) = k_text
        If k_had AndAlso String.Equals(k_previous, k_text, StringComparison.Ordinal) Then
            _recheck.Remove(k_hwnd)
            PdfV2Log.Count("trap.script.recheck-final")
            Tr($"script alert {PdfV2Log.Hex(k_hwnd)}: same text twice -> judgement is final (left to the operator)")
            Return
        End If
        Dim k_n As Integer = 0
        _recheck.TryGetValue(k_hwnd, k_n)
        If k_n >= MaxRechecks Then
            _recheck.Remove(k_hwnd)
            PdfV2Log.Count("trap.script.recheck-exhausted")
            Tr($"script alert {PdfV2Log.Hex(k_hwnd)}: judged {k_n} times, the text keeps changing -> left to the operator")
            Return
        End If
        _recheck(k_hwnd) = k_n + 1
        Tr($"script alert {PdfV2Log.Hex(k_hwnd)}: judged {k_n + 1} time(s); it is judged again on the next event of its window")
    End Sub

    ' An alert whose text was not final is judged again on the next event of ITS window (no deadline), up to MaxRechecks times.
    ' Reached from OnPdfV2Event (wrapped).
    Private Sub RecheckOne(k_h As IntPtr)
        If Not AdobeNativeMethods.IsWindow(k_h) OrElse Not AdobeNativeMethods.IsWindowVisible(k_h) Then
            _recheck.Remove(k_h)
            Tr($"recheck: alert {PdfV2Log.Hex(k_h)} is gone or hidden -> dropped")
            Return
        End If
        PdfV2Log.Count("trap.script.recheck")
        Handle(k_h, "recheck#" & _recheck.GetValueOrDefault(k_h))
    End Sub

    ' MEASURED 10.12.2026 (pdfv2.log 17:07): the OK button of Adobe's script alert has control id 0, so a WM_COMMAND carrying the
    ' BUTTON's id (0) and BM_CLICK do nothing; WM_CLOSE only HID the dialog (HIDE, never DESTROY): its modal loop stayed alive and
    ' the PDF stayed blocked for 9.5 s, until the operator pressed Enter. Enter works because the dialog manager answers it with
    ' WM_COMMAND carrying the dialog's DEFAULT id (DM_GETDEFID, IDOK when it has none) -- that is what is sent first now.

    ' One press of a script alert's OK, the ways in turn, each one SYNCHRONOUS (the answer comes when Adobe has handled it), stopping
    ' at the first after which the alert is gone (state read now, nothing waited for):
    '   1: WM_COMMAND with the dialog's default id (what Enter does);
    '   2: activate the dialog, then BM_CLICK;
    '   3: the Enter key itself, after activating (the only asynchronous step: k_async is set and nothing is judged after it).
    ' NEVER WM_CLOSE: it hides the alert but leaves its modal loop alive, which is worse than an alert left on screen.
    ' Returns what was done, for the log.
    Private Function PressOkNow(k_dialog As IntPtr, k_okButton As IntPtr, ByRef k_async As Boolean) As String
        k_async = False
        Dim k_id As Integer = AdobeNativeMethods.GetDefaultDialogId(k_dialog)
        Dim k_sent As Boolean = AdobeNativeMethods.SendWithTimeout(k_dialog, AdobeNativeMethods.WM_COMMAND, New IntPtr(k_id), k_okButton)
        Tr($"PressOk {PdfV2Log.Hex(k_dialog)}: WM_COMMAND default id {k_id} (button {PdfV2Log.Hex(k_okButton)} has id {AdobeNativeMethods.GetDlgCtrlID(k_okButton)}) sent -> {k_sent}")
        If AdobeUiGone(k_dialog) Then Return $"WM_COMMAND id {k_id}"
        Dim k_front As Boolean = AdobeNativeMethods.SetForegroundWindow(k_dialog)
        Dim k_clicked As Boolean = AdobeNativeMethods.SendWithTimeout(k_okButton, AdobeNativeMethods.BM_CLICK, IntPtr.Zero, IntPtr.Zero)
        Tr($"PressOk {PdfV2Log.Hex(k_dialog)}: SetForegroundWindow -> {k_front} (foreground now {PdfV2Log.Hex(AdobeNativeMethods.GetForegroundWindow())}), BM_CLICK -> {k_clicked}")
        If AdobeUiGone(k_dialog) Then Return $"WM_COMMAND id {k_id}, then activate + BM_CLICK"
        Dim k_keys As AdobeNativeMethods.INPUT() = {
            AdobeNativeMethods.KeyInput(AdobeNativeMethods.VK_RETURN, False),
            AdobeNativeMethods.KeyInput(AdobeNativeMethods.VK_RETURN, True)}
        Dim k_typed As UInteger = AdobeNativeMethods.SendInput(CUInt(k_keys.Length), k_keys,
            Runtime.InteropServices.Marshal.SizeOf(GetType(AdobeNativeMethods.INPUT)))
        k_async = True
        Tr($"PressOk {PdfV2Log.Hex(k_dialog)}: Enter key sent ({k_typed} of {k_keys.Length} events); the dialog answers on its own thread")
        Return $"WM_COMMAND id {k_id}, activate + BM_CLICK, Enter key"
    End Function

    ' True when the window no longer exists or is no longer visible (the real state, read now).
    Private Shared Function AdobeUiGone(k_hwnd As IntPtr) As Boolean
        Return Not AdobeNativeMethods.IsWindow(k_hwnd) OrElse Not AdobeNativeMethods.IsWindowVisible(k_hwnd)
    End Function

End Class
