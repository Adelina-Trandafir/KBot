Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports KBot.Common

' The Save As / «replace?» / «save changes?» handling of the PDFV2 trap (slice PDFV-01): ported from AdobeSaveTrap with the
' same rules, but a pressed Save is followed by EVENTS (HIDE / DESTROY / SHOW of the pending dialog) and two deadlines
' (none now: its DESTROY, or CancelPendingSave), not by a poll. Part of PdfV2SaveTrap.
Partial Public NotInheritable Class PdfV2SaveTrap

    ' One dialog, from an event or a rescan. Idempotent: the same dialog may arrive twice (SHOW then DIALOGSTART, or an
    ' event after the rescan). Reached from OnWindowAppeared / Rescan / the deadlines (all wrapped) -- transitive coverage.
    Private Sub Handle(k_hwnd As IntPtr, k_via As String)
        PdfV2Log.Count("trap.handle." & If(k_via.StartsWith("rescan", StringComparison.Ordinal), "rescan", If(k_via.StartsWith("recheck", StringComparison.Ordinal), "recheck", k_via)))
        If _targetPath Is Nothing OrElse Not AdobeNativeMethods.IsWindow(k_hwnd) Then
            Tr($"Handle {PdfV2Log.Hex(k_hwnd)} via {k_via}: no target or window gone -> skipped")
            Return
        End If
        If k_hwnd = _pending Then
            Tr($"Handle {PdfV2Log.Hex(k_hwnd)} via {k_via}: this is the pending Save As -> CheckPending")
            CheckPending("Handle via " & k_via)
            Return
        End If
        If k_hwnd = _choosing Then
            Tr($"Handle {PdfV2Log.Hex(k_hwnd)} via {k_via}: the operator is choosing where to save -> left alone")
            Return
        End If

        ' Handed to another running trap: its business, not ours.
        Dim k_owner As PdfV2SaveTrap = Nothing
        If Claims.TryGetValue(k_hwnd, k_owner) AndAlso k_owner IsNot Me AndAlso (k_owner.IsRunning OrElse k_owner.IsBusy) Then
            Tr($"Handle {PdfV2Log.Hex(k_hwnd)} via {k_via}: claimed by Trap#{k_owner._id} ({k_owner._targetPath}) -> skipped")
            Return
        End If


        ' The signature's own windows: read by TITLE only, never by text (GatherFacts would send WM_GETTEXT to every static,
        ' and the token's window is busy with the token while it appears).
        If AdobeSaveDialogFilter.StartsWithAny(AdobeNativeMethods.GetTitle(k_hwnd), SigningDialogTitles) AndAlso
           _pids.Contains(AdobeNativeMethods.OwnerPid(k_hwnd)) Then
            BringSigningDialogToFront(k_hwnd)
            Return
        End If

        Dim k_clock As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
        Dim k_facts As AdobeDialogFacts = GatherFacts(k_hwnd)
        Dim k_kind As AdobeDialogKind = AdobeSaveDialogFilter.Classify(k_facts, _pids, _pending)
        Tr($"Handle {PdfV2Log.Hex(k_hwnd)} via {k_via}: kind={k_kind} claimedByMe={k_owner Is Me} facts read in {k_clock.ElapsedMilliseconds} ms: " &
           $"{k_facts.Describe()} owner={PdfV2Log.Hex(k_facts.OwnerWindow)}")
        PdfV2Log.Count("trap.kind." & k_kind.ToString())
        Select Case k_kind
            Case AdobeDialogKind.SaveAs
                If k_owner Is Me Then
                    HandleSaveAs(k_hwnd, k_facts)
                Else
                    Arbitrate(k_hwnd, k_facts)
                End If
            Case AdobeDialogKind.ConfirmOverwrite
                HandleConfirm(k_hwnd, k_facts)
            Case AdobeDialogKind.Other
                If _closing AndAlso AdobeSaveDialogFilter.IsSaveOnClosePrompt(k_facts, _targetPath) Then
                    AnswerClosePrompt(k_hwnd, k_facts)
                ElseIf AdobeSaveDialogFilter.IsScriptNoise(k_facts.Title, ScriptAlertTitles, ScriptConsoleTitles) Then
                    DismissScriptNoise(k_hwnd, k_facts)
                Else
                    ' Adobe's own Print window is left alone like every other dialog; the print watch is only told.
                    If AdobePrintJobFilter.IsPrintDialogTitle(k_facts.Title) Then AdobePrintWatcher.NotePrintDialog(k_hwnd, k_facts.Title)
                    If _seen.Add(k_hwnd) Then Report($"Adobe dialog {AdobeSaveDialogFilter.Label(k_kind)}: 0x{k_hwnd.ToInt64():X} {k_facts.Describe()}")
                End If
            Case AdobeDialogKind.NotOurs
                If String.Equals(k_facts.ClassName, AdobeSaveDialogFilter.DialogClass, StringComparison.Ordinal) AndAlso
                   _seen.Add(k_hwnd) AndAlso PdfV2Events.IsAdobePid(k_facts.OwnerPid) Then
                    Report($"Dialog of an UNFOLLOWED Adobe process (left alone): 0x{k_hwnd.ToInt64():X} {k_facts.Describe()}")
                End If
        End Select
    End Sub

    ' The signing window or the token's PIN window: brought to the front ONCE; never moved, read or written into.
    Private Sub BringSigningDialogToFront(k_hwnd As IntPtr)
        If Not _fronted.Add(k_hwnd) Then Return
        Dim k_title As String = AdobeNativeMethods.GetTitle(k_hwnd)
        Dim k_front As Boolean = AdobeNativeMethods.SetForegroundWindow(k_hwnd)
        PdfV2Log.Count("trap.signing-window")
        Report($"Signing window «{k_title}» 0x{k_hwnd.ToInt64():X} (pid {AdobeNativeMethods.OwnerPid(k_hwnd)}) brought to the front: {If(k_front, "yes", "Windows refused (another process holds the foreground)")}. Not moved, no text read, nothing written.")
    End Sub

    ' First sight of a Save As: decide which running trap it belongs to, BEFORE anything is written into it.
    Private Sub Arbitrate(k_hwnd As IntPtr, k_facts As AdobeDialogFacts)
        MoveOffScreen(k_hwnd)
        Dim k_offered As String = AdobeNativeMethods.ReadText(FindFileNameEdit(k_hwnd))
        Dim k_how As String = Nothing
        PdfV2Log.WriteBlock($"Trap#{_id}", $"Arbitrate {PdfV2Log.Hex(k_hwnd)}: offered name «{k_offered}», dialog pid {k_facts.OwnerPid}; running traps:",
            Running.Select(Function(k_t) $"Trap#{k_t._id} running={k_t.IsRunning} busy={k_t.IsBusy} watchesPid={k_t._pids.Contains(k_facts.OwnerPid)} " &
                                         $"nameMatches={AdobeSaveDialogFilter.NameMatches(k_offered, k_t._targetPath)} onScreen={k_t.OnScreen()} target={k_t._targetPath}"))
        Dim k_chosen As PdfV2SaveTrap = ChooseOwner(k_offered, k_facts.OwnerPid, k_how)
        Tr($"Arbitrate {PdfV2Log.Hex(k_hwnd)}: chosen={If(k_chosen Is Nothing, "(nobody)", "Trap#" & k_chosen._id)} how={k_how}")
        If k_chosen Is Nothing Then
            Claims(k_hwnd) = Me
            Report($"Save As dialog 0x{k_hwnd.ToInt64():X}: {k_how}")
            Cancel(k_hwnd, $"Nu se poate stabili cărui document îi aparține salvarea (nume propus de Adobe: «{k_offered}»).")
            Return
        End If
        Claims(k_hwnd) = k_chosen
        Report($"Save As dialog 0x{k_hwnd.ToInt64():X} (offered name «{k_offered}») given to the trap of «{Path.GetFileName(k_chosen._targetPath)}» - {k_how}.")
        k_chosen.HandleSaveAs(k_hwnd, GatherFacts(k_hwnd))
    End Sub

    ' Who owns a Save As, among the traps watching its process. Nothing = nobody can be sure.
    Private Shared Function ChooseOwner(k_offered As String, k_ownerPid As Integer, ByRef k_how As String) As PdfV2SaveTrap
        Dim k_candidates As List(Of PdfV2SaveTrap) = Running.Where(Function(k_t) k_t.IsRunning AndAlso k_t._pids.Contains(k_ownerPid)).ToList()
        If k_candidates.Count = 1 Then
            k_how = "the only trap that follows the process"
            Return k_candidates(0)
        End If
        Dim k_byName As List(Of PdfV2SaveTrap) =
            k_candidates.Where(Function(k_t) AdobeSaveDialogFilter.NameMatches(k_offered, k_t._targetPath)).ToList()
        If k_byName.Count = 1 Then
            k_how = "the name Adobe offers is this document's"
            Return k_byName(0)
        End If
        Dim k_pool As List(Of PdfV2SaveTrap) = If(k_byName.Count > 1, k_byName, k_candidates)
        Dim k_shown As List(Of PdfV2SaveTrap) = k_pool.Where(Function(k_t) k_t.OnScreen()).ToList()
        If k_shown.Count = 1 Then
            k_how = "the viewer of this document is the one on screen"
            Return k_shown(0)
        End If
        k_how = $"CANCELLED - {k_candidates.Count} trap(s) follow the process, {k_byName.Count} by name, {k_shown.Count} on screen."
        Return Nothing
    End Function

    Private Sub HandleSaveAs(k_hwnd As IntPtr, k_facts As AdobeDialogFacts)
        ' Off screen FIRST: the operator must not get a chance to type a folder.
        MoveOffScreen(k_hwnd)
        ' Slice 00EF-31 behaviour (kept): the operator picks the file in K-BOT's own dialog; the save then goes on with their path.
        If ChooseSavePath IsNot Nothing AndAlso _chosenPath Is Nothing Then
            BeginChoose(k_hwnd)
            Return
        End If
        Dim k_target As String = If(_chosenPath, _targetPath)
        If k_hwnd <> _lastDialog Then _presses = 0
        _lastDialog = k_hwnd
        _presses += 1
        Report($"Save As dialog caught: 0x{k_hwnd.ToInt64():X} {k_facts.Describe()} (press {_presses})")
        PdfV2Log.Count("trap.saveas.press")
        If _presses = 1 AndAlso Not _closing AndAlso ChooseSavePath Is Nothing Then RaiseEvent Saving()
        If _presses > MaxPresses Then
            _pending = IntPtr.Zero
            Cancel(k_hwnd, $"Dialogul «Salvare ca» a reapărut după {MaxPresses} apăsări pe «Salvare».")
            Return
        End If

        Dim k_edit As IntPtr = FindFileNameEdit(k_hwnd)
        Tr($"HandleSaveAs {PdfV2Log.Hex(k_hwnd)}: moved off screen, now at {AdobeNativeMethods.RectOnScreen(k_hwnd)}; file-name edit={PdfV2Log.Hex(k_edit)}" &
           If(k_edit = IntPtr.Zero, "", $" id={AdobeNativeMethods.GetDlgCtrlID(k_edit)} parent={AdobeNativeMethods.GetClass(AdobeNativeMethods.GetParent(k_edit))} text before=«{AdobeNativeMethods.ReadText(k_edit)}»"))
        If k_edit = IntPtr.Zero Then
            TraceChildren(k_hwnd, "HandleSaveAs: no file-name edit; dialog children")
            _pending = IntPtr.Zero
            Cancel(k_hwnd, "Caseta cu numele fișierului nu a fost găsită în dialogul «Salvare ca».")
            Return
        End If
        Dim k_wrote As Boolean = AdobeNativeMethods.WriteText(k_edit, k_target)
        ' Then the same text TYPED (selection + one WM_CHAR per character): the dialog's own name handling sees typing
        ' (slice 0088-08). If typing leaves another text (an auto-complete tail), the plain write is put back.
        Dim k_typed As Boolean = AdobeNativeMethods.TypeText(k_edit, k_target)
        Dim k_readBack As String = AdobeNativeMethods.ReadText(k_edit)
        Dim k_typingNote As String = $"typed={k_typed}"
        If Not AdobeSaveDialogFilter.SamePath(k_readBack, k_target) Then
            k_typingNote = $"typing left «{k_readBack}» (typed={k_typed}), the plain write was put back"
            k_wrote = AdobeNativeMethods.WriteText(k_edit, k_target)
            k_readBack = AdobeNativeMethods.ReadText(k_edit)
        End If
        Tr($"HandleSaveAs {PdfV2Log.Hex(k_hwnd)}: WriteText -> {k_wrote}, read back «{k_readBack}», same path={AdobeSaveDialogFilter.SamePath(k_readBack, k_target)}")
        If Not AdobeSaveDialogFilter.SamePath(k_readBack, k_target) Then
            _pending = IntPtr.Zero
            Cancel(k_hwnd, $"Numele din dialog («{k_readBack}») nu a putut fi fixat pe «{k_target}».")
            Return
        End If

        Claims(k_hwnd) = Me
        _pending = k_hwnd
        _pendingDestroyed = False
        _hidden = False
        _confirmed = False
        _stampBefore = TargetStamp(k_target)
        Dim k_posted As Boolean = AdobeNativeMethods.PostMessage(k_hwnd, AdobeNativeMethods.WM_COMMAND, New IntPtr(AdobeNativeMethods.IDOK), IntPtr.Zero)
        Tr($"HandleSaveAs {PdfV2Log.Hex(k_hwnd)}: PostMessage(WM_COMMAND, IDOK) -> {k_posted}; " & StateBrief())
        LogPressed("save-as dialog", "Save", k_facts.Title, $"name typed «{k_target}»", "name written, WM_COMMAND IDOK posted")
        Report($"«Save» pressed for {k_target}. Name box 0x{k_edit.ToInt64():X} (id {AdobeNativeMethods.GetDlgCtrlID(k_edit)}, parent «{AdobeNativeMethods.GetClass(AdobeNativeMethods.GetParent(k_edit))}»), " &
               $"read back «{k_readBack}» ({k_typingNote}); target file before: {_stampBefore}.")
    End Sub

    ' The Save As is parked off screen and the operator's chooser is shown from a posted callback (never inside the hook
    ' callback: a modal dialog there would run the event path again under itself).
    Private Sub BeginChoose(k_hwnd As IntPtr)
        If _choosing <> IntPtr.Zero Then Return
        _choosing = k_hwnd
        Claims(k_hwnd) = Me
        Dim k_offered As String = AdobeNativeMethods.ReadText(FindFileNameEdit(k_hwnd))
        Report($"Save As dialog 0x{k_hwnd.ToInt64():X}: the operator chooses where to save (offered name «{k_offered}»).")
        If _syncContext Is Nothing Then _syncContext = If(Threading.SynchronizationContext.Current, New Threading.SynchronizationContext())
        _syncContext.Post(Sub(k_state) RunChooser(k_hwnd, k_offered), Nothing)
    End Sub

    ' Posted callback: UI boundary -- logs and swallows; a failure cancels Adobe's dialog so nothing is left hanging.
    Private Sub RunChooser(k_hwnd As IntPtr, k_offered As String)
        Dim k_answer As String = Nothing
        Try
            Dim k_chooser As Func(Of String, String) = ChooseSavePath
            If k_chooser IsNot Nothing Then k_answer = k_chooser.Invoke(k_offered)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.RunChooser", ex)
            k_answer = Nothing
        End Try
        Try
            _choosing = IntPtr.Zero
            If Not AdobeNativeMethods.IsWindow(k_hwnd) Then Return
            If String.IsNullOrWhiteSpace(k_answer) Then
                AdobeNativeMethods.PostMessage(k_hwnd, AdobeNativeMethods.WM_COMMAND, New IntPtr(AdobeNativeMethods.IDCANCEL), IntPtr.Zero)
                Report("Save cancelled by the operator.")
                If _paused AndAlso Not IsBusy Then HaltWatching("operator cancelled the save")
                Return
            End If
            _chosenPath = k_answer
            HandleSaveAs(k_hwnd, GatherFacts(k_hwnd))
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.RunChooser", ex)
        End Try
    End Sub

    Private Sub HandleConfirm(k_hwnd As IntPtr, k_facts As AdobeDialogFacts)
        MoveOffScreen(k_hwnd)
        _confirmed = True
        ' Answered ONCE: the prompt takes a moment to close, and any re-check would press it again.
        If Not _answered.Add(k_hwnd) Then
            Tr($"HandleConfirm {PdfV2Log.Hex(k_hwnd)}: already answered -> waiting for it to close")
            Return
        End If
        Dim k_posted As Boolean
        If k_facts.HasYesButton Then
            k_posted = AdobeNativeMethods.PostMessage(k_hwnd, AdobeNativeMethods.WM_COMMAND, New IntPtr(AdobeNativeMethods.IDYES), IntPtr.Zero)
        Else
            k_posted = AdobeNativeMethods.PostMessage(k_hwnd, AdobeNativeMethods.TDM_CLICK_BUTTON, New IntPtr(AdobeNativeMethods.IDYES), IntPtr.Zero)
        End If
        PdfV2Log.Count("trap.confirm.answered")
        LogPressed("overwrite confirmation", "Yes", k_facts.Title, k_facts.Describe(), If(k_facts.HasYesButton, "WM_COMMAND IDYES", "TDM_CLICK_BUTTON IDYES"))
        Tr($"HandleConfirm {PdfV2Log.Hex(k_hwnd)}: {If(k_facts.HasYesButton, "WM_COMMAND IDYES", "TDM_CLICK_BUTTON IDYES")} posted -> {k_posted}")
        Report($"Overwrite confirmation accepted: 0x{k_hwnd.ToInt64():X} {k_facts.Describe()}")
    End Sub

    ' Adobe's «save changes before closing?» for the document K-BOT is closing: «No», by message (never keystrokes), found by
    ' its caption and pressed a different way per attempt. NEVER WM_CLOSE (that is «Cancel»). Retried by the «close-retry»
    ' deadline. While the document closes, the quiet time of WaitClosedAsync is held back until the prompt's window is gone.
    Private Sub AnswerClosePrompt(k_hwnd As IntPtr, k_facts As AdobeDialogFacts)
        ' ONE escalating answer per question, no retry on a clock: its DESTROY (or the cap «close-max») ends the wait.
        If _closeAttempts.ContainsKey(k_hwnd) Then Return

        Dim k_no As IntPtr = IntPtr.Zero
        Dim k_children As New List(Of String)()
        For Each k_c As IntPtr In AdobeNativeMethods.Descendants(k_hwnd)
            Dim k_caption As String = AdobeNativeMethods.ReadText(k_c)
            k_children.Add($"0x{k_c.ToInt64():X} class={AdobeNativeMethods.GetClass(k_c)} id={AdobeNativeMethods.GetDlgCtrlID(k_c)} " &
                           $"visible={AdobeNativeMethods.IsVisibleStyleSet(k_c)} text=«{k_caption}»")
            If k_no = IntPtr.Zero AndAlso AdobeSaveDialogFilter.IsNoCaption(k_caption) AndAlso AdobeNativeMethods.IsVisibleStyleSet(k_c) Then k_no = k_c
        Next
        Report($"Adobe's closing question: 0x{k_hwnd.ToInt64():X} {k_facts.Describe()} - children: " &
               If(k_children.Count = 0, "(none)", String.Join(" | ", k_children)))

        _closeAttempts(k_hwnd) = 1
        Dim k_how As String
        If k_no <> IntPtr.Zero Then
            Dim k_wParam As New IntPtr((AdobeNativeMethods.BN_CLICKED << 16) Or (AdobeNativeMethods.GetDlgCtrlID(k_no) And &HFFFF))
            AdobeNativeMethods.SendWithTimeout(k_hwnd, AdobeNativeMethods.WM_COMMAND, k_wParam, k_no)
            k_how = "WM_COMMAND on the «No» button"
            If Not AdobeUiGone(k_hwnd) Then
                AdobeNativeMethods.SetForegroundWindow(k_hwnd)
                AdobeNativeMethods.SendWithTimeout(k_no, AdobeNativeMethods.BM_CLICK, IntPtr.Zero, IntPtr.Zero)
                k_how &= ", activate + BM_CLICK"
            End If
        ElseIf k_facts.HasNoButton Then
            AdobeNativeMethods.SendWithTimeout(k_hwnd, AdobeNativeMethods.WM_COMMAND, New IntPtr(AdobeNativeMethods.IDNO), IntPtr.Zero)
            k_how = "WM_COMMAND IDNO"
        Else
            AdobeNativeMethods.SendWithTimeout(k_hwnd, AdobeNativeMethods.TDM_CLICK_BUTTON, New IntPtr(AdobeNativeMethods.IDNO), IntPtr.Zero)
            k_how = "TDM_CLICK_BUTTON IDNO (no «No» button found)"
        End If
        PdfV2Log.Count("trap.close-prompt.press")
        LogPressed("closing-question (save changes?)", "No", k_facts.Title, k_facts.Describe(), k_how)
        Tr($"AnswerClosePrompt {PdfV2Log.Hex(k_hwnd)}: no button {PdfV2Log.Hex(k_no)}, {k_how}")
        Report($"Adobe's closing question: «No» pressed ({k_how}).")
        ' The close is not over while the question is on screen: its DESTROY starts the quiet time. Read now: it may be gone already.
        If AdobeUiGone(k_hwnd) Then
            StartCloseQuiet(CloseAfterPromptMs, "closing question gone right after the answer")
        Else
            HoldCloseQuiet("closing question answered, still on screen")
        End If
    End Sub

    ' The pressed Save either closes (done), stays hidden (waits for its DESTROY), shows itself again (pressed again -- it can
    ' blink while handling the click). No timeout: a dialog that never closes is cancelled when the operator asks for something
    ' else (CancelPendingSave) or when the trap stops. Called from the events about the pending window and from the waits. It
    ' reads the window's CURRENT state, so a late event is harmless.
    Private Sub CheckPending(k_via As String)
        If _pending = IntPtr.Zero Then Return
        Dim k_gone As Boolean = _pendingDestroyed OrElse Not AdobeNativeMethods.IsWindow(_pending)
        Tr($"CheckPending {PdfV2Log.Hex(_pending)} via {k_via}: exists={Not k_gone} visible={Not k_gone AndAlso AdobeNativeMethods.IsWindowVisible(_pending)}; " & StateBrief())
        If Not k_gone AndAlso Not AdobeNativeMethods.IsWindowVisible(_pending) Then
            ' Hidden but not destroyed: its DESTROY (or its coming back) decides. No «hidden for 1 s» clock.
            If Not _hidden Then
                _hidden = True
                PdfV2Log.Count("trap.pending.hidden")
                Tr("the pressed Save As is hidden; it is done when its DESTROY comes")
            End If
        ElseIf Not k_gone Then
            If _hidden AndAlso Not _confirmed Then
                ' Hidden, then back without asking «replace?»: the click did not take. Again.
                _hidden = False
                PdfV2Log.Count("trap.pending.reappeared")
                Report($"The Save As dialog 0x{_pending.ToInt64():X} reappeared - pressing again.")
                HandleSaveAs(_pending, GatherFacts(_pending))
                Return
            End If
            _hidden = False
        Else
            PdfV2Log.Count("trap.pending.done-by-destroy")
        End If
        If k_gone Then
            Dim k_path As String = If(_chosenPath, _targetPath)
            _chosenPath = Nothing
            _pending = IntPtr.Zero
            _pendingDestroyed = False
            _hidden = False
            PdfV2Log.Count("trap.saveas.finished")
            Report($"Save As finished ({If(_confirmed, "with", "without")} overwrite confirmation): {k_path}")
            ' Information only: Adobe writes the file AFTER the box closes (GR23), so «unchanged» here is not a verdict.
            Report($"Target file when the Save As closed: {TargetStamp(k_path)} (before: {_stampBefore}; Adobe may still write the file for a moment after the box closes).")
            ' Paused while the save ran: now that it is done, the watching stops too.
            If _paused Then HaltWatching("paused save finished")
            ' A save made because the document was being closed is not a signature: nobody is told.
            If _closing Then
                Report("The save made at closing is not announced further.")
            Else
                RaiseEvent Saved(k_path)
            End If
            OnBusyEnded("save finished")
            Return
        End If
    End Sub

    ''' <summary>
    ''' The operator asks for something else (another load, a close) while a pressed Save As is still pending: the dialog is
    ''' cancelled, so an invisible modal dialog never keeps Adobe frozen. An event of the operator, not a clock.
    ''' </summary>
    Public Sub CancelPendingSave(k_why As String)
        Try
            If _pending = IntPtr.Zero Then Return
            Dim k_hwnd As IntPtr = _pending
            _pending = IntPtr.Zero
            _pendingDestroyed = False
            _hidden = False
            PdfV2Log.Count("trap.saveas.cancelled-by-operator")
            Cancel(k_hwnd, "Salvarea a fost anulată: " & k_why)
            OnBusyEnded("save cancelled: " & k_why)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.CancelPendingSave", ex)
        End Try
    End Sub

    Private Sub Cancel(k_hwnd As IntPtr, k_reason As String)
        _chosenPath = Nothing
        Dim k_posted As Boolean = AdobeNativeMethods.PostMessage(k_hwnd, AdobeNativeMethods.WM_COMMAND, New IntPtr(AdobeNativeMethods.IDCANCEL), IntPtr.Zero)
        PdfV2Log.Count("trap.saveas.cancelled")
        LogPressed("save-as dialog", "Cancel", AdobeNativeMethods.ReadText(k_hwnd), k_reason, "WM_COMMAND IDCANCEL posted")
        Tr($"Cancel {PdfV2Log.Hex(k_hwnd)}: PostMessage(WM_COMMAND, IDCANCEL) -> {k_posted}; reason: {k_reason}")
        Report("CANCELLED: " & k_reason)
        If _paused AndAlso Not IsBusy Then HaltWatching("save cancelled while paused")
        RaiseEvent Failed(k_reason)
    End Sub

    Private Shared Sub MoveOffScreen(k_hwnd As IntPtr)
        AdobeNativeMethods.SetWindowPos(k_hwnd, IntPtr.Zero, -32000, -32000, 0, 0,
                                        AdobeNativeMethods.SWP_NOSIZE Or AdobeNativeMethods.SWP_NOZORDER Or AdobeNativeMethods.SWP_NOACTIVATE)
    End Sub

    Private Shared Function GatherFacts(k_hwnd As IntPtr) As AdobeDialogFacts
        Dim k_facts As New AdobeDialogFacts With {
            .ClassName = AdobeNativeMethods.GetClass(k_hwnd),
            .OwnerPid = AdobeNativeMethods.OwnerPid(k_hwnd),
            .OwnerWindow = AdobeNativeMethods.GetWindow(k_hwnd, AdobeNativeMethods.GW_OWNER),
            .Title = AdobeNativeMethods.GetTitle(k_hwnd)}
        Dim k_hasDirectUi As Boolean = False
        Dim k_texts As New List(Of String)()
        For Each k_c As IntPtr In AdobeNativeMethods.Descendants(k_hwnd)
            Dim k_cls As String = AdobeNativeMethods.GetClass(k_c)
            If String.Equals(k_cls, "Button", StringComparison.OrdinalIgnoreCase) AndAlso AdobeNativeMethods.GetParent(k_c) = k_hwnd Then
                Dim k_id As Integer = AdobeNativeMethods.GetDlgCtrlID(k_c)
                If k_id = AdobeNativeMethods.IDOK Then k_facts.HasOkButton = True
                If k_id = AdobeNativeMethods.IDYES Then k_facts.HasYesButton = True
                If k_id = AdobeNativeMethods.IDNO Then k_facts.HasNoButton = True
            ElseIf String.Equals(k_cls, "DirectUIHWND", StringComparison.OrdinalIgnoreCase) Then
                k_hasDirectUi = True
            ElseIf k_cls.StartsWith("Static", StringComparison.OrdinalIgnoreCase) Then
                Dim k_t As String = AdobeNativeMethods.ReadText(k_c).Trim()
                If k_t.Length > 0 Then k_texts.Add(k_t.Replace(vbCr, " ").Replace(vbLf, " "))
            End If
        Next
        k_facts.Text = String.Join(" ", k_texts)
        k_facts.HasFileNameEdit = FindFileNameEdit(k_hwnd) <> IntPtr.Zero
        k_facts.IsTaskDialog = k_hasDirectUi AndAlso Not k_facts.HasFileNameEdit
        Return k_facts
    End Function

    ' The file-name box: an Edit whose parent or grandparent is the combo with id 1148 / 1001, or the old edt1 (1152), or --
    ' MEASURED 23.09.2026 on Windows 11 -- an Edit with id 1001 ITSELF inside a ComboBox whose own id is 0.
    Private Shared Function FindFileNameEdit(k_dialog As IntPtr) As IntPtr
        For Each k_c As IntPtr In AdobeNativeMethods.Descendants(k_dialog)
            If Not String.Equals(AdobeNativeMethods.GetClass(k_c), "Edit", StringComparison.OrdinalIgnoreCase) Then Continue For
            Dim k_id As Integer = AdobeNativeMethods.GetDlgCtrlID(k_c)
            If k_id = AdobeSaveDialogFilter.FileNameEditId AndAlso AdobeNativeMethods.GetParent(k_c) = k_dialog Then Return k_c
            If AdobeSaveDialogFilter.FileNameComboIds.Contains(k_id) AndAlso
               AdobeNativeMethods.GetClass(AdobeNativeMethods.GetParent(k_c)).StartsWith("ComboBox", StringComparison.OrdinalIgnoreCase) Then Return k_c
            Dim k_p As IntPtr = AdobeNativeMethods.GetParent(k_c)
            Dim k_gp As IntPtr = If(k_p = IntPtr.Zero, IntPtr.Zero, AdobeNativeMethods.GetParent(k_p))
            If IsFileNameCombo(k_p) OrElse IsFileNameCombo(k_gp) Then Return k_c
        Next
        Return IntPtr.Zero
    End Function

    Private Shared Function IsFileNameCombo(k_h As IntPtr) As Boolean
        If k_h = IntPtr.Zero Then Return False
        If Not AdobeNativeMethods.GetClass(k_h).StartsWith("ComboBox", StringComparison.OrdinalIgnoreCase) Then Return False
        Return AdobeSaveDialogFilter.FileNameComboIds.Contains(AdobeNativeMethods.GetDlgCtrlID(k_h))
    End Function

    ' «size bytes, last write HH:mm:ss.fff» of a file. Never throws (a diagnostic line must not break the save).
    Private Shared Function TargetStamp(k_path As String) As String
        Try
            Dim k_info As New FileInfo(k_path)
            If Not k_info.Exists Then Return "missing"
            Return $"{k_info.Length} bytes, written {k_info.LastWriteTime:HH:mm:ss.fff}"
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveTrap.TargetStamp", ex)
            Return "unreadable"
        End Try
    End Function

    ' Every descendant of a dialog with class, id, text and visibility -- for a dialog whose shape surprised the trap.
    Private Sub TraceChildren(k_hwnd As IntPtr, k_header As String)
        PdfV2Log.WriteBlock($"Trap#{_id}", $"{k_header} ({PdfV2Log.Hex(k_hwnd)}):",
            AdobeNativeMethods.Descendants(k_hwnd).Select(
                Function(k_c) $"{PdfV2Log.Hex(k_c)} class={AdobeNativeMethods.GetClass(k_c)} id={AdobeNativeMethods.GetDlgCtrlID(k_c)} " &
                              $"parent={PdfV2Log.Hex(AdobeNativeMethods.GetParent(k_c))} visible={AdobeNativeMethods.IsVisibleStyleSet(k_c)} " &
                              $"text=«{AdobeNativeMethods.ReadText(k_c)}»"))
    End Sub

End Class
