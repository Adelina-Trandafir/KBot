#If DEBUG Then
Option Strict On
Imports System.IO
Imports System.Text
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' The bench for slice PDFV-01: ONLY the PDFV2 viewer (<see cref="PdfV2Viewer"/>, a copy of the ActiveX viewer with an
''' event-driven Save As trap) loading the PDF the operator picks -- no signing session, no server. «Capcana PDFV2» loads a COPY
''' with the trap on, as the app does, and reads the copy back when Adobe writes it. Everything the control sees and does is
''' written to <c>Logs\pdfv2.log</c>; the right-hand panel shows the SCORECARD (events received, dialogs announced by an
''' event, dialogs found only by a rescan, deadlines armed / fired) -- that is what tells whether events alone are enough.
''' Nothing here touches the viewer the application uses.
''' </summary>
Public NotInheritable Class PdfV2HarnessForm

    Private ReadOnly _viewer As PdfV2Viewer
    ' The copy loaded while the trap checkbox is checked (Nothing otherwise), and its SHA-256 at load time.
    Private _copyPath As String
    Private _copyHashAtLoad As String
    ' ONE watcher for the bench's whole life, re-pointed at each new copy and switched off between documents (no timer).
    Private _copyWatcher As FileSystemWatcher
    ' The sha last reported for the copy: a change event that leaves the content as it was writes nothing.
    Private _lastSeenHash As String

    Public Sub New()
        InitializeComponent()
        ' No bench log action: the viewer writes everything to pdfv2.log itself (adobe_preview.log stays the old control's).
        _viewer = New PdfV2Viewer(pnlHost, Nothing)
        If Not _viewer.IsAvailable Then lblFile.Text = "Controlul Adobe (AcroPDF) nu este înregistrat pe această mașină."
        AddHandler _viewer.DocumentSaved, AddressOf OnDocumentSaved
        AddHandler _viewer.SaveTrapFailed, AddressOf OnSaveTrapFailed
        PdfV2Log.Write("Bench", "PdfV2HarnessForm created; log file " & PdfV2Log.FilePath())
    End Sub

    ' ── Buttons (UI boundaries: log and swallow) ────────────────────────────────
    Private Async Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        Try
            If dlgOpen.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim k_path As String = dlgOpen.FileName
            _copyPath = Nothing
            _copyHashAtLoad = Nothing
            StopCopyWatch()
            PdfV2Log.LogAllTopLevel = chkLogAll.Checked
            If chkSaveTrap.Checked Then
                _copyPath = MakeCopy(k_path)
                _copyHashAtLoad = PdfHash.ComputeFile(_copyPath)
                PdfV2Log.Write("Bench", $"copy for signing «{_copyPath}» (from «{k_path}»), sha {_copyHashAtLoad}")
                k_path = _copyPath
                _lastSeenHash = _copyHashAtLoad
                WatchCopy(_copyPath)
            End If
            btnCopyFolder.Enabled = _copyPath IsNot Nothing
            _viewer.SaveTrapEnabled = chkSaveTrap.Checked
            _viewer.LoadThroughSrc = chkSrc.Checked
            _viewer.LockAfterSave = chkLock.Checked
            PdfV2Log.LogChildren = chkChildren.Checked
            _viewer.FitWidthAfterReadMode = AppSettings.Current.AcroPdfFitWidth
            PdfV2Log.Write("Bench", $"OPEN «{k_path}» src={chkSrc.Checked} trap={chkSaveTrap.Checked} logAll={chkLogAll.Checked} children={chkChildren.Checked} lockAfterSave={chkLock.Checked}")
            lblFile.Text = "Se încarcă «" & Path.GetFileName(k_path) & "»" & If(chkSrc.Checked, " prin src", " prin LoadFile") &
                           If(_copyPath IsNot Nothing, ", copie cu capcana PDFV2", "") & "…"
            Dim k_result As AcroPdfResult = Await _viewer.ShowDocumentAsync(k_path)
            lblFile.Text = If(k_result.Succeeded, k_path, k_result.Message)
            RefreshSummary()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.btnOpen_Click", ex)
        End Try
    End Sub

    Private Async Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Try
            PdfV2Log.Write("Bench", "CLOSE document")
            btnClose.Enabled = False
            Await _viewer.ClearAsync()
            StopCopyWatch()
            lblFile.Text = "Niciun document"
            RefreshSummary()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.btnClose_Click", ex)
        Finally
            btnClose.Enabled = True
        End Try
    End Sub

    Private Sub btnSeen_Click(sender As Object, e As EventArgs) Handles btnSeen.Click
        Try
            _viewer.MarkOperatorSeen()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.btnSeen_Click", ex)
        End Try
    End Sub

    Private Sub btnSummary_Click(sender As Object, e As EventArgs) Handles btnSummary.Click
        Try
            PdfV2Log.WriteSummary("operator asked")
            RefreshSummary()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.btnSummary_Click", ex)
        End Try
    End Sub

    Private Sub btnResetCounters_Click(sender As Object, e As EventArgs) Handles btnResetCounters.Click
        Try
            PdfV2Log.Write("Bench", "counters reset by the operator (a new run)")
            PdfV2Log.ResetCounters()
            RefreshSummary()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.btnResetCounters_Click", ex)
        End Try
    End Sub

    Private Sub btnLogFile_Click(sender As Object, e As EventArgs) Handles btnLogFile.Click
        Try
            PdfV2Log.Flush()
            Dim k_file As String = PdfV2Log.FilePath()
            If Not File.Exists(k_file) Then
                KBotMessage.Show(Me, $"Nu există încă «{k_file}».", "Jurnal PDFV2", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Process.Start(New ProcessStartInfo(k_file) With {.UseShellExecute = True})?.Dispose()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.btnLogFile_Click", ex)
        End Try
    End Sub

    ' Empties pdfv2.log: the file starts again from nothing (the rolled copies are left alone). No question: it is a test log.
    Private Sub btnClearLog_Click(sender As Object, e As EventArgs) Handles btnClearLog.Click
        Try
            If Not PdfV2Log.ClearFile() Then
                KBotMessage.Show(Me, "Jurnalul nu a putut fi golit (fișierul e folosit de alt program?).", "Jurnal PDFV2", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.btnClearLog_Click", ex)
        End Try
    End Sub

    ' Every top-level window of an Adobe process now (hwnd, class, caption, process, rectangle), in the side box and in the log.
    Private Sub btnWindows_Click(sender As Object, e As EventArgs) Handles btnWindows.Click
        Try
            Dim k_lines As List(Of String) = PdfV2Events.SnapshotAdobeWindows("operator asked", chkChildren.Checked)
            Dim k_text As New StringBuilder()
            k_text.AppendLine($"== FERESTRE ADOBE ACUM ({DateTime.Now:HH:mm:ss}) : {k_lines.Count} ==")
            If k_lines.Count = 0 Then k_text.AppendLine("(nicio fereastră top-level a unui proces Adobe)")
            For Each k_line As String In k_lines
                k_text.AppendLine(k_line)
                k_text.AppendLine()
            Next
            If chkChildren.Checked Then k_text.AppendLine("Copiii fiecărei ferestre sunt în pdfv2.log.")
            txtSummary.Text = k_text.ToString()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.btnWindows_Click", ex)
        End Try
    End Sub

    Private Sub chkChildren_CheckedChanged(sender As Object, e As EventArgs) Handles chkChildren.CheckedChanged
        Try
            PdfV2Log.LogChildren = chkChildren.Checked
            PdfV2Log.Write("Bench", $"log CHILDREN of Adobe windows = {chkChildren.Checked}")
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.chkChildren_CheckedChanged", ex)
        End Try
    End Sub

    Private Sub chkLogAll_CheckedChanged(sender As Object, e As EventArgs) Handles chkLogAll.CheckedChanged
        Try
            PdfV2Log.LogAllTopLevel = chkLogAll.Checked
            PdfV2Log.Write("Bench", $"log ALL top-level windows = {chkLogAll.Checked}")
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.chkLogAll_CheckedChanged", ex)
        End Try
    End Sub

    ' The copy: <AppDir>\TempPdf\<name>_pdfv2_<HHmmss>.pdf (the app's unsigned work area, wiped at every start).
    ' Reached from btnOpen_Click (wrapped).
    Private Shared Function MakeCopy(k_source As String) As String
        Dim k_target As String = Path.Combine(TempPdfStore.EnsureRoot(),
            $"{Path.GetFileNameWithoutExtension(k_source)}_pdfv2_{DateTime.Now:HHmmss}.pdf")
        File.Copy(k_source, k_target, overwrite:=True)
        Return k_target
    End Function

    ' ── The scorecard ───────────────────────────────────────────────────────────

    ' The verdict lines first (the questions of the experiment), then every counter. Reached from wrapped handlers.
    Private Sub RefreshSummary()
        Dim k_text As New StringBuilder()
        Dim k_announced As Long = SumOf("trap.announced.", "trap.announced.again.")
        Dim k_unannounced As Long = PdfV2Log.CountOf("trap.unannounced")
        Dim k_late As Long = PdfV2Log.CountOf("trap.late-event-after-rescan")
        k_text.AppendLine("== ÎNTREBĂRILE EXPERIMENTULUI ==")
        k_text.AppendLine($"Dialoguri Adobe anunțate de un eveniment : {k_announced}")
        k_text.AppendLine($"Găsite de rescanare FĂRĂ eveniment        : {k_unannounced}")
        k_text.AppendLine($"  din care evenimentul a venit după (cursă): {k_late}")
        k_text.AppendLine($"  = PIERDUTE de evenimente                : {Math.Max(0L, k_unannounced - k_late)}")
        k_text.AppendLine($"Deja deschise la pornire (fără eveniment) : {PdfV2Log.CountOf("trap.found-preexisting")}")
        k_text.AppendLine($"Evenimente primite de hub (obiect/prim-pl): {SumOf("evt.recv.", Nothing)}")
        k_text.AppendLine($"Termene armate / declanșate / anulate     : {SumOf("deadline.armed.", Nothing) + SumOf("deadline.rearmed.", Nothing)} / {SumOf("deadline.fired.", Nothing)} / {SumOf("deadline.cancelled.", Nothing)}")
        k_text.AppendLine($"Rescanări (start, reluare, închidere)     : {SumOf("trap.rescan.", Nothing)}")
        k_text.AppendLine($"Salvări ca încheiate / anulate / timeout  : {PdfV2Log.CountOf("trap.saveas.finished")} / {PdfV2Log.CountOf("trap.saveas.cancelled")} / {PdfV2Log.CountOf("trap.saveas.timeout")}")
        k_text.AppendLine($"Alerte script: OK apăsat / blocate / ascunse: {PdfV2Log.CountOf("trap.script.ok-pressed")} / {PdfV2Log.CountOf("trap.script.stuck")} / {PdfV2Log.CountOf("trap.script.hidden")}")
        k_text.AppendLine()
        k_text.AppendLine("== TOATE CONTOARELE ==")
        k_text.Append(PdfV2Log.Summary())
        txtSummary.Text = k_text.ToString()
    End Sub

    ' The sum of the counters whose name starts with k_prefix, minus those that start with k_except. Reads the scorecard text
    ' (the log module owns the counters).
    Private Shared Function SumOf(k_prefix As String, k_except As String) As Long
        Dim k_total As Long = 0
        For Each k_line As String In PdfV2Log.Summary().Split({Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)
            If Not k_line.StartsWith(k_prefix, StringComparison.Ordinal) Then Continue For
            If k_except IsNot Nothing AndAlso k_line.StartsWith(k_except, StringComparison.Ordinal) Then Continue For
            Dim k_eq As Integer = k_line.LastIndexOf(" = ", StringComparison.Ordinal)
            Dim k_value As Long
            If k_eq > 0 AndAlso Long.TryParse(k_line.Substring(k_eq + 3), k_value) Then k_total += k_value
        Next
        Return k_total
    End Function

    ' ── The trap's answers ──────────────────────────────────────────────────────

    ' The trap reports the Save As dialog closed -- Adobe writes the file AFTER that, so the file is read by the watcher on
    ' the copy when it changes; this event only says the dialog closed.
    Private Sub OnDocumentSaved(k_path As String)
        Try
            lblFile.Text = $"Salvare raportată la {DateTime.Now:HH:mm:ss}; fișierul se citește când Adobe îl scrie…"
            PdfV2Log.Write("Bench", $"SAVED reported for «{k_path}»")
            RefreshSummary()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.OnDocumentSaved", ex)
        End Try
    End Sub

    ' The same box the app shows when no signing session is running.
    Private Sub OnSaveTrapFailed(k_reason As String)
        Try
            lblFile.Text = "Salvare oprită de K-BOT: " & k_reason
            PdfV2Log.Write("Bench", "SAVE FAILED: " & k_reason)
            RefreshSummary()
            KBotMessage.Show(Me,
                             "Salvarea documentului a fost oprită de K-BOT, ca fișierul să nu ajungă în alt loc." &
                             Environment.NewLine & k_reason,
                             "Salvare oprită", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.OnSaveTrapFailed", ex)
        End Try
    End Sub

    Private Sub btnCopyFolder_Click(sender As Object, e As EventArgs) Handles btnCopyFolder.Click
        Try
            If _copyPath Is Nothing OrElse Not File.Exists(_copyPath) Then Return
            Process.Start("explorer.exe", $"/select,""{_copyPath}""")?.Dispose()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.btnCopyFolder_Click", ex)
        End Try
    End Sub

    ' ── Read-back by FileSystemWatcher (no timer) ───────────────────────────────

    ' Points the bench's one watcher at the copy (creates it the first time). Reached from btnOpen_Click (wrapped).
    Private Sub WatchCopy(k_copy As String)
        If _copyWatcher Is Nothing Then
            ' Events come on the UI thread (SynchronizingObject). Adobe may write the file in place or replace it
            ' (temporary file + rename): Changed, Created and Renamed all lead to a re-read.
            _copyWatcher = New FileSystemWatcher() With {
                .NotifyFilter = NotifyFilters.FileName Or NotifyFilters.Size Or NotifyFilters.LastWrite,
                .IncludeSubdirectories = False,
                .SynchronizingObject = Me}
            AddHandler _copyWatcher.Changed, AddressOf OnCopyChanged
            AddHandler _copyWatcher.Created, AddressOf OnCopyChanged
            AddHandler _copyWatcher.Renamed, AddressOf OnCopyChanged
        End If
        _copyWatcher.EnableRaisingEvents = False
        _copyWatcher.Path = Path.GetDirectoryName(k_copy)
        _copyWatcher.Filter = Path.GetFileName(k_copy)
        _copyWatcher.EnableRaisingEvents = True
    End Sub

    ' Off between documents; the same watcher is pointed at the next copy.
    Private Sub StopCopyWatch()
        If _copyWatcher IsNot Nothing Then _copyWatcher.EnableRaisingEvents = False
    End Sub

    ' Watcher event (UI thread): log and swallow.
    Private Sub OnCopyChanged(sender As Object, e As FileSystemEventArgs)
        Try
            If _copyPath Is Nothing OrElse Not String.Equals(e.FullPath, _copyPath, StringComparison.OrdinalIgnoreCase) Then Return
            ReadCopyBack()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.OnCopyChanged", ex)
        End Try
    End Sub

    ' Re-reads the copy after a change. A read that fails while Adobe writes is skipped -- the end of the write raises
    ' another event. Reached from OnCopyChanged (wrapped).
    Private Sub ReadCopyBack()
        Dim k_info As New FileInfo(_copyPath)
        If Not k_info.Exists Then Return
        ' Adobe truncates the file first and writes it a moment later (measured: 0 bytes, then the whole file 15 ms after).
        ' A 0-byte read is «still writing», never a result: the next change event carries the real content.
        If k_info.Length = 0 Then
            PdfV2Log.Write("Bench", "copy changed but is 0 bytes (Adobe is writing) - waiting for the next change")
            Return
        End If
        Dim k_hash As String
        Try
            k_hash = PdfHash.Compute(ReadSharedQuiet(_copyPath))
        Catch ex As IOException
            lblFile.Text = $"{DateTime.Now:HH:mm:ss}: fișierul se schimbă, citirea a picat (Adobe încă scrie?) — aștept următoarea schimbare."
            PdfV2Log.Write("Bench", "copy changed but could not be read yet: " & ex.Message)
            Return
        End Try
        If PdfHash.AreEqual(k_hash, _lastSeenHash) Then Return
        _lastSeenHash = k_hash
        Dim k_changed As Boolean = Not PdfHash.AreEqual(k_hash, _copyHashAtLoad)
        lblFile.Text = $"Scris la {k_info.LastWriteTime:HH:mm:ss}: «{k_info.Name}», {k_info.Length:N0} octeți, " &
                       If(k_changed, "conținut schimbat față de încărcare.", "conținut IDENTIC cu cel încărcat!")
        PdfV2Log.Write("Bench", $"COPY CHANGED ON DISK «{_copyPath}», {k_info.Length} bytes, written {k_info.LastWriteTime:HH:mm:ss.fff}, sha {k_hash} (at load {_copyHashAtLoad}) -> {If(k_changed, "content changed", "content IDENTICAL")}")
    End Sub

    ' Reads the copy WITHOUT ever blocking Adobe (FileShare.ReadWrite|Delete) and without an error-log entry: a lock while
    ' Adobe writes is expected here. Throws IOException.
    Private Shared Function ReadSharedQuiet(k_path As String) As Byte()
        Using k_stream As New FileStream(k_path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
            Dim k_bytes(CInt(k_stream.Length) - 1) As Byte
            Dim k_read As Integer = 0
            While k_read < k_bytes.Length
                Dim k_n As Integer = k_stream.Read(k_bytes, k_read, k_bytes.Length - k_read)
                If k_n <= 0 Then Throw New IOException($"Short read on {k_path}: {k_read}/{k_bytes.Length}.")
                k_read += k_n
            End While
            Return k_bytes
        End Using
    End Function

    ' Called from Dispose (see Designer). Must not throw there.
    Private Sub ShutDownBench()
        Try
            If _copyWatcher IsNot Nothing Then
                _copyWatcher.EnableRaisingEvents = False
                RemoveHandler _copyWatcher.Changed, AddressOf OnCopyChanged
                RemoveHandler _copyWatcher.Created, AddressOf OnCopyChanged
                RemoveHandler _copyWatcher.Renamed, AddressOf OnCopyChanged
                _copyWatcher.Dispose()
                _copyWatcher = Nothing
            End If
            If _viewer Is Nothing Then Return
            RemoveHandler _viewer.DocumentSaved, AddressOf OnDocumentSaved
            RemoveHandler _viewer.SaveTrapFailed, AddressOf OnSaveTrapFailed
            _viewer.Dispose()
            PdfV2Log.WriteSummary("bench closed")
            PdfV2Log.Flush()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessForm.ShutDownBench", ex)
        End Try
    End Sub

End Class
#End If
