Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming
Imports KBot.Xfa

''' <summary>
''' Slice CAB0-05: the bench of the CAB correction note (F1135). Why does a note made by K-BOT lose
''' Adobe's extended features once signed, and why did a signature not reach the server?
'''
''' <para><b>Probes</b>, on the note picked in the tree:
''' (1) the old way (<see cref="CabNotePdf.Build"/>), for comparison -- the application left it in slice CAB0-07;
''' (2) the prepared form of the server (saved by Adobe with placeholder rows, so it has its «form»
''' element): the note is written into it (<see cref="CabNotePdf.FillDataOnly"/>);
''' (3) the note's XML, imported by hand into the blank form, then that file signed here.</para>
'''
''' <para><b>Nothing real is written.</b> Only 000_DEMO; only SIGNED documents are sent, and only to the
''' bench table KBOT_BANC_PDF. The signing session works with the note's id NEGATED, so it can never
''' touch the copy the application keeps for a note whose upload failed.</para>
''' </summary>
Public NotInheritable Class CabNoteHarnessForm

    Private Const BenchDb As String = "000_DEMO"
    Private Const DocType As String = "NC"

    Private ReadOnly _api As IApiClient
    Private ReadOnly _session As SessionContext
    Private ReadOnly _loginFactory As Func(Of LoginForm)
    Private ReadOnly _log As Action(Of String)
    Private ReadOnly _logFile As String = Path.Combine(AppContext.BaseDirectory, "Logs", "banc_nota_cab.log")
    Private _logFileFailed As Boolean
    Private _logHooked As Boolean

    ' The note picked in the tree.
    Private _note As CabCorrectionNote
    ' The document on screen: its file, its note, which probe made it, its sum when opened.
    Private _path As String
    Private _inWork As CabCorrectionNote
    Private _probe As String = String.Empty
    Private _openedSha As String = String.Empty
    Private _sentSha As String = String.Empty
    Private _signing As PdfSigningSession
    Private _timeline As PdfSaveTimeline

    Public Sub New(k_api As IApiClient, k_session As SessionContext, k_loginFactory As Func(Of LoginForm),
                   k_log As Action(Of String))
        InitializeComponent()
        _api = k_api
        _session = k_session
        _loginFactory = k_loginFactory
        _log = k_log
        ' The bench signs in with its own session; the template is always the one the server holds now.
        TemplateDownloader.TokenProvider = Function() _session.Token
        TemplateDownloader.UseLocalCache = False
        cboAngajament.CaptionSelector = Function(k_item) CommitmentCaption(DirectCast(k_item, CabCommitment))
        AddHandler AdobeHostLog.LineWritten, AddressOf OnAdobeLogLine
        _logHooked = True
        AddHandler preview.DocumentSaved, AddressOf OnDocumentSaved
        AddHandler preview.SaveCancelled, AddressOf OnSaveCancelled
        UpdateSessionLabel()
        Write("Banc nota de corecție CAB. Jurnalul acesta se scrie și în «" & _logFile & "».")
        Write("Autentificați-vă pe 000_DEMO, alegeți angajamentul, apoi nota din arbore.")
        Write("Proba 2 ia șablonul CAB pregătit de pe server; dacă serverul nu îl dă încă, alegeți fișierul de pe calculator.")
    End Sub

    ' ── Sign-in, angajamente, notes (UI boundaries: log and swallow) ─────────────────────────────

    Private Async Sub btnAutentificare_Click(sender As Object, e As EventArgs) Handles btnAutentificare.Click
        Try
            Using k_login As LoginForm = _loginFactory.Invoke()
                If k_login.ShowDialog(Me) <> DialogResult.OK Then Return
            End Using
            UpdateSessionLabel()
            If Not OnBenchDb() Then
                KBotMessage.Show(Me, $"Bancul lucrează doar pe baza {BenchDb}. Sunteți pe «{_session.DbName}».",
                                 "Banc nota CAB", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ClearNotes()
                cboAngajament.Items.Clear()
                Return
            End If
            Await LoadCommitmentsAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.btnAutentificare_Click", ex)
            Write("Autentificarea sau citirea angajamentelor a eșuat: " & ex.Message)
        End Try
    End Sub

    Private Async Function LoadCommitmentsAsync() As Task
        Dim k_data As CabNotePreparation = Await NotesApi().GetCabNotePreparationAsync(CancellationToken.None).ConfigureAwait(True)
        ClearNotes()
        cboAngajament.BeginUpdate()
        Try
            cboAngajament.SelectedIndex = -1
            cboAngajament.Items.Clear()
            For Each k_commitment As CabCommitment In k_data.Commitments.OrderBy(Function(k_c) k_c.Code)
                cboAngajament.Items.Add(k_commitment)
            Next
        Finally
            cboAngajament.EndUpdate()
        End Try
        Write($"{cboAngajament.Items.Count} angajamente citite din {_session.DbName}.")
    End Function

    Private Async Sub cboAngajament_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAngajament.SelectedIndexChanged
        Try
            Await LoadNotesAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.cboAngajament_SelectedIndexChanged", ex)
            Write("Notele angajamentului nu au putut fi citite: " & ex.Message)
        End Try
    End Sub

    Private Async Sub btnReincarca_Click(sender As Object, e As EventArgs) Handles btnReincarca.Click
        Try
            Await LoadNotesAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.btnReincarca_Click", ex)
            Write("Notele angajamentului nu au putut fi citite: " & ex.Message)
        End Try
    End Sub

    Private Async Function LoadNotesAsync() As Task
        ClearNotes()
        Dim k_commitment As CabCommitment = TryCast(cboAngajament.SelectedItem, CabCommitment)
        If k_commitment Is Nothing OrElse Not OnBenchDb() Then Return
        Dim k_notes As List(Of CabCorrectionNote) =
            Await NotesApi().GetCabNotesAsync(k_commitment.Code, CancellationToken.None).ConfigureAwait(True)
        ' The operator picked another angajament meanwhile: this answer is stale.
        If Not ReferenceEquals(cboAngajament.SelectedItem, k_commitment) Then Return
        tree.Clear()
        For Each k_note As CabCorrectionNote In k_notes.OrderBy(Function(k_n) k_n.NoteNumber)
            Dim k_state As String = If(k_note.IsSigned, "semnată " & k_note.Signature, "nesemnată")
            Dim k_root As AdvancedTreeControl.TreeItem = tree.AddItem(
                $"NC_{k_note.IdNc}",
                $"Nota {k_note.NoteNumber} · {k_note.NoteDate:dd.MM.yyyy} · IDNC {k_note.IdNc} · {k_state}~~~{k_note.Total:N2}",
                pExpanded:=True)
            k_root.Tag = k_note
            For Each k_row As CabNoteRow In CabCorrectionNoteRules.Rows(k_note)
                Dim k_amount As String = If(k_row.Debit <> 0D, "D " & CabCorrectionNoteRules.FormAmount(k_row.Debit),
                                            "C " & CabCorrectionNoteRules.FormAmount(k_row.Credit))
                Dim k_leaf As AdvancedTreeControl.TreeItem = tree.AddItem(
                    $"NC_{k_note.IdNc}_{k_row.RowNumber}",
                    $"{k_row.RowNumber}. {k_row.AccountSymbol} · {k_row.CommitmentCode} {k_row.IndicatorCode}~~~{k_amount}",
                    k_root)
                k_leaf.Tag = k_note
            Next
        Next
        tree.Invalidate()
        Write($"Angajamentul {k_commitment.Code}: {k_notes.Count} note.")
    End Function

    Private Sub tree_NodeMouseUp(pNode As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeMouseUp
        Try
            Dim k_note As CabCorrectionNote = TryCast(pNode?.Tag, CabCorrectionNote)
            If k_note Is Nothing Then Return
            _note = k_note
            lblNota.Text = $"Nota aleasă: nr. {k_note.NoteNumber}, IDNC {k_note.IdNc}, {CabCorrectionNoteRules.Rows(k_note).Count} rânduri"
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.tree_NodeMouseUp", ex)
        End Try
    End Sub

    Private Sub ClearNotes()
        _note = Nothing
        tree.Clear()
        lblNota.Text = "Nota aleasă: —"
    End Sub

    ' ── Probe 1: the old way ───────────────────────────────────────────────────────────────────────

    Private Async Sub btnAzi_Click(sender As Object, e As EventArgs) Handles btnAzi.Click
        Try
            Dim k_note As CabCorrectionNote = RequireNote()
            If k_note Is Nothing Then Return
            ReleaseDocument()
            Dim k_target As String = StampedPath(k_note, "azi")
            Await Task.Run(Sub() CabNotePdf.Write(k_note, k_target)).ConfigureAwait(True)
            Write($"PROBA 1 — metoda veche, nota {k_note.NoteNumber}.")
            OpenForSigning(k_target, k_note, "1 metoda veche")
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.btnAzi_Click", ex)
            Write("Proba 1 a eșuat: " & ex.Message)
        End Try
    End Sub

    ' ── Probe 2: the note written into the prepared form ────────────────────────────────────────

    Private Async Sub btnPregatit_Click(sender As Object, e As EventArgs) Handles btnPregatit.Click
        Try
            Dim k_note As CabCorrectionNote = RequireNote()
            If k_note Is Nothing Then Return
            Dim k_source As String = Await PreparedFormAsync().ConfigureAwait(True)
            If k_source Is Nothing Then Return
            ReleaseDocument()
            Dim k_prepared As Byte() = SignedPdfFiles.ReadShared(k_source)
            Write($"PROBA 2 — formular pregătit «{k_source}».")
            WriteAll(CabNoteBenchReport.Lines("  Pregătit", k_prepared))
            Dim k_anatomy As CabPdfAnatomy = CabNoteBenchReport.Read(k_prepared)
            If Not k_anatomy.HasDatasets OrElse k_anatomy.SingleStream Then
                Write("Formularul nu are datele într-o bucată separată: nu a fost salvat de Adobe.")
                Return
            End If
            If Not k_anatomy.HasForm Then Write("ATENȚIE: formularul nu are elementul «form»; proba continuă, dar nu e cea cerută.")
            Dim k_summary As String = String.Empty
            Dim k_filled As Byte() = Await Task.Run(Function() CabNotePdf.FillDataOnly(k_prepared, k_note, k_summary)).ConfigureAwait(True)
            Dim k_prefixKept As Boolean = k_filled.Length > k_prepared.Length AndAlso
                                          k_filled.AsSpan(0, k_prepared.Length).SequenceEqual(k_prepared)
            Write("Nota scrisă în formular: " & k_summary & " Octeții formularului pregătit " &
                  If(k_prefixKept, "păstrați neatinși.", "MODIFICAȚI!"))
            Dim k_target As String = StampedPath(k_note, "pregatit")
            File.WriteAllBytes(k_target, k_filled)
            OpenForSigning(k_target, k_note, "2 formular pregatit")
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.btnPregatit_Click", ex)
            Write("Proba 2 a eșuat: " & ex.Message)
        End Try
    End Sub

    ' The server's prepared form; when the server cannot give it (route not published yet, no CAB_V*.pdf),
    ' the operator picks a local copy. Nothing = given up. Reached from btnPregatit_Click (wrapped).
    Private Async Function PreparedFormAsync() As Task(Of String)
        Try
            Dim k_path As String = Await Task.Run(Function() TemplateDownloader.GetTemplatePath("CAB")).ConfigureAwait(True)
            If k_path IsNot Nothing Then Return k_path
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.PreparedFormAsync", ex)
            Write("Serverul nu a dat șablonul CAB: " & ex.Message)
        End Try
        dlgDeschide.Title = "Alege șablonul CAB pregătit (CAB_V….pdf)"
        Return If(dlgDeschide.ShowDialog(Me) = DialogResult.OK, dlgDeschide.FileName, Nothing)
    End Function

    ' ── Probe 3: XML imported by hand ────────────────────────────────────────────────────────────

    Private Sub btnXml_Click(sender As Object, e As EventArgs) Handles btnXml.Click
        Try
            Dim k_note As CabCorrectionNote = RequireNote()
            If k_note Is Nothing Then Return
            dlgSalveaza.Title = "Salvează XML-ul notei"
            dlgSalveaza.Filter = "XML (*.xml)|*.xml"
            dlgSalveaza.FileName = Path.ChangeExtension(k_note.FileName, ".xml")
            If dlgSalveaza.ShowDialog(Me) <> DialogResult.OK Then Return
            CabNoteFiles.WriteXml(k_note, dlgSalveaza.FileName)
            Write($"PROBA 3 — XML scris: «{dlgSalveaza.FileName}». Aduceți-l în formularul gol cu «IMPORT XML», salvați, " &
                  "apoi «Fișierul meu…».")
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.btnXml_Click", ex)
            Write("XML-ul nu s-a putut scrie: " & ex.Message)
        End Try
    End Sub

    Private Sub btnFisier_Click(sender As Object, e As EventArgs) Handles btnFisier.Click
        Try
            Dim k_note As CabCorrectionNote = RequireNote()
            If k_note Is Nothing Then Return
            dlgDeschide.Title = "Alege fișierul tău (se lucrează pe o copie)"
            If dlgDeschide.ShowDialog(Me) <> DialogResult.OK Then Return
            ReleaseDocument()
            Dim k_target As String = StampedPath(k_note, "fisier")
            File.WriteAllBytes(k_target, SignedPdfFiles.ReadShared(dlgDeschide.FileName))
            Write($"PROBA 3 — copie a fișierului «{dlgDeschide.FileName}»; originalul rămâne neatins.")
            OpenForSigning(k_target, k_note, "3 fisier ales")
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.btnFisier_Click", ex)
            Write("Fișierul nu s-a putut deschide: " & ex.Message)
        End Try
    End Sub

    Private Sub btnFormularGol_Click(sender As Object, e As EventArgs) Handles btnFormularGol.Click
        Try
            dlgSalveaza.Title = "Salvează formularul gol F1135"
            dlgSalveaza.Filter = "PDF (*.pdf)|*.pdf"
            dlgSalveaza.FileName = "F1135_gol.pdf"
            If dlgSalveaza.ShowDialog(Me) <> DialogResult.OK Then Return
            File.WriteAllBytes(dlgSalveaza.FileName, CabNotePdf.TemplateBytes())
            Write($"Formularul gol de la MF (cel din K-BOT) salvat: «{dlgSalveaza.FileName}».")
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.btnFormularGol_Click", ex)
            Write("Formularul gol nu s-a putut salva: " & ex.Message)
        End Try
    End Sub

    ' ── Back from the server, for the second signature ──────────────────────────────────────────

    Private Async Sub btnDeServer_Click(sender As Object, e As EventArgs) Handles btnDeServer.Click
        Try
            Dim k_note As CabCorrectionNote = RequireNote()
            If k_note Is Nothing Then Return
            Dim k_client As ApiClient = BenchClient()
            Dim k_list As BancPdfList = Await k_client.ListBancPdfAsync(CancellationToken.None).ConfigureAwait(True)
            Dim k_row As BancPdfRow = k_list?.fisiere?.
                Where(Function(k_r) String.Equals(k_r.tip, DocType, StringComparison.OrdinalIgnoreCase) AndAlso k_r.id_doc = k_note.IdNc).
                OrderByDescending(Function(k_r) k_r.id).FirstOrDefault()
            If k_row Is Nothing Then
                Write($"Tabela de probă nu are niciun document semnat pentru IDNC {k_note.IdNc}.")
                Return
            End If
            Dim k_result As PdfDownloadResult = Await k_client.DownloadBancPdfAsync(k_row.id, CancellationToken.None).ConfigureAwait(True)
            If k_result.Status <> PdfDownloadStatus.Content Then
                Write($"Rândul {k_row.id} nu mai există pe server.")
                Return
            End If
            ' As after closing the application: the viewer lets go and the Adobe K-BOT started is stopped.
            ReleaseDocument()
            Await Task.Run(Sub() AdobeProcessRegistry.Shutdown()).ConfigureAwait(True)
            Dim k_target As String = StampedPath(k_note, "server")
            File.WriteAllBytes(k_target, k_result.Bytes)
            Write($"DE PE SERVER: rândul {k_row.id} ({k_row.primit}, «{k_row.pas}»), sha {PdfSignatureReport.ShortSha(k_result.Sha256)}. " &
                  "Semnați în a doua casetă.")
            OpenForSigning(k_target, k_note, "redeschis de pe server")
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.btnDeServer_Click", ex)
            Write("Redeschiderea de pe server a eșuat: " & ex.Message)
        End Try
    End Sub

    ' ── The document on screen ───────────────────────────────────────────────────────────────────

    ' The same viewer and the same signing session as the application; the session's upload is caught
    ' by OnUpload. Reached from the buttons (wrapped).
    Private Sub OpenForSigning(k_file As String, k_note As CabCorrectionNote, k_probe As String)
        _path = k_file
        _inWork = k_note
        _probe = k_probe
        _sentSha = String.Empty
        Dim k_bytes As Byte() = SignedPdfFiles.ReadShared(k_file)
        _openedSha = PdfHash.Compute(k_bytes)
        lblFisier.Text = $"Proba {k_probe}: {Path.GetFileName(k_file)}"
        WriteAll(CabNoteBenchReport.Lines("Deschis", k_bytes))
        WriteAll(PdfSignatureReport.Lines("Deschis", k_bytes, DocType))
        _timeline = New PdfSaveTimeline(k_file, DocType, AddressOf Write)
        _timeline.Start()
        _signing = New PdfSigningSession(PdfDocKind.Nc, -k_note.IdNc, k_file, k_file, String.Empty,
                                         RecordingPdfApi.ForCabUploads(AddressOf OnUpload))
        AddHandler _signing.Completed, AddressOf OnSigningCompleted
        _signing.Begin()
        preview.Signing = _signing
        preview.ShowDocument(k_file, exists:=True)
    End Sub

    ' Lets the document go and says what Adobe left in the file: the answer to «was it ever saved?».
    Private Sub ReleaseDocument()
        If _path Is Nothing Then Return
        Dim k_file As String = _path
        preview.Signing = Nothing
        EndSigning()
        preview.Clear()
        _path = Nothing
        _timeline?.Dispose()
        _timeline = Nothing
        lblFisier.Text = "Niciun document"
        Try
            Dim k_bytes As Byte() = SignedPdfFiles.ReadShared(k_file)
            Dim k_sha As String = PdfHash.Compute(k_bytes)
            If PdfHash.AreEqual(k_sha, _openedSha) Then
                Write("La închidere: Adobe NU a scris nimic în fișier de la deschidere.")
            Else
                Write("La închidere: fișierul s-a schimbat" &
                      If(PdfHash.AreEqual(k_sha, _sentSha), " și este cel trimis pe server.",
                         If(_sentSha.Length = 0, ", dar NU s-a trimis nimic pe server.", " după ultima trimitere.")))
                WriteAll(CabNoteBenchReport.Lines("  La închidere", k_bytes))
                WriteAll(PdfSignatureReport.Lines("  La închidere", k_bytes, DocType))
            End If
        Catch ex As IOException
            GlobalErrorLog.Write("CabNoteHarnessForm.ReleaseDocument", ex)
            Write("La închidere: fișierul nu poate fi citit încă: " & ex.Message)
        End Try
    End Sub

    Private Sub EndSigning()
        Dim k_session As PdfSigningSession = _signing
        _signing = Nothing
        If k_session Is Nothing Then Return
        RemoveHandler k_session.Completed, AddressOf OnSigningCompleted
        k_session.Dispose()
    End Sub

    ' The recording client got an upload from the session (UI thread).
    Private Sub OnUpload(k_docType As String, k_id As Integer, k_bytes As Byte(), k_roles As String,
                         k_records As IReadOnlyList(Of PdfSignatureRecord))
        Try
            Write($"SEMNĂTURĂ SCRISĂ: aplicația ar trimite acum {k_bytes.Length:N0} octeți, roluri «{k_roles}».")
            WriteAll(CabNoteBenchReport.Lines("  Semnat", k_bytes))
            WriteAll(PdfSignatureReport.Lines("  Semnat", k_bytes, DocType))
            If _inWork Is Nothing Then Return
            SendToBenchAsync(_inWork.IdNc, k_bytes, k_roles, k_records, _path, _probe)
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.OnUpload", ex)
            Write("Prelucrarea semnăturii a eșuat: " & ex.Message)
        End Try
    End Sub

    ' UI-thread async boundary: log and swallow.
    Private Async Sub SendToBenchAsync(k_idNc As Integer, k_bytes As Byte(), k_roles As String,
                                       k_records As IReadOnlyList(Of PdfSignatureRecord), k_localPath As String, k_probe As String)
        Try
            Dim k_resp As PutPdfResponse = Await BenchClient().UploadBancPdfAsync(
                "nc", k_idNc, k_bytes, Nothing, k_roles, k_records, Path.GetFileName(If(k_localPath, "")),
                $"CAB proba {k_probe} - {k_roles}", CancellationToken.None).ConfigureAwait(True)
            Dim k_same As Boolean = PdfHash.AreEqual(k_resp.sha256, PdfHash.Compute(k_bytes))
            If k_same Then _sentSha = k_resp.sha256
            Write($"ÎNCĂRCAT în tabela de probă: {k_resp.dimensiune:N0} octeți, sha {PdfSignatureReport.ShortSha(k_resp.sha256)} " &
                  If(k_same, "— identic cu ce s-a trimis.", "— DIFERIT de ce s-a trimis!"))
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.SendToBenchAsync", ex)
            Write("Încărcarea în tabela de probă a eșuat: " & ex.Message)
        End Try
    End Sub

    Private Sub OnSigningCompleted(k_session As PdfSigningSession, k_outcome As PdfSigningOutcome)
        Try
            If k_outcome Is Nothing Then Return
            Write($"Sesiunea de semnare: {k_outcome.Status} — {k_outcome.Message}")
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.OnSigningCompleted", ex)
        End Try
    End Sub

    Private Sub OnDocumentSaved(k_file As String)
        Try
            _timeline?.MarkDialogClosed()
            Write("«Salvare ca» prins de K-BOT: " & k_file)
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.OnDocumentSaved", ex)
        End Try
    End Sub

    Private Sub OnSaveCancelled(k_reason As String)
        Write("SALVARE ANULATĂ de K-BOT: " & k_reason)
    End Sub

    ' ── Adobe, log ───────────────────────────────────────────────────────────────────────────────

    Private Sub btnInchideAdobe_Click(sender As Object, e As EventArgs) Handles btnInchideAdobe.Click
        Try
            ReleaseDocument()
            Dim k_pids As List(Of Integer) = AdobeWindowHosting.AdobeProcessIds()
            If k_pids.Count = 0 Then
                Write("Niciun proces Adobe pornit.")
                Return
            End If
            If KBotMessage.Show(Me, $"Se închid TOATE procesele Adobe de pe calculator ({k_pids.Count}), " &
                                    "inclusiv documentele deschise în afara K-BOT, fără salvare." &
                                    Environment.NewLine & Environment.NewLine & "Continuați?",
                                "Închide Adobe", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            For Each k_pid As Integer In k_pids
                AdobeWindowHosting.KillPid(k_pid)
            Next
            Write($"Închise {k_pids.Count} procese Adobe.")
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.btnInchideAdobe_Click", ex)
            Write("Închiderea Adobe a eșuat: " & ex.Message)
        End Try
    End Sub

    Private Sub btnJurnal_Click(sender As Object, e As EventArgs) Handles btnJurnal.Click
        txtJurnal.Clear()
    End Sub

    ' Raised on the writer's thread.
    Private Sub OnAdobeLogLine(k_line As String)
        If IsDisposed OrElse Not IsHandleCreated Then Return
        If InvokeRequired Then
            BeginInvoke(New Action(Of String)(AddressOf AppendLine), "[Adobe] " & k_line)
        Else
            AppendLine("[Adobe] " & k_line)
        End If
    End Sub

    Private Sub Write(k_line As String)
        AppendLine(k_line)
        _log?.Invoke(k_line)
    End Sub

    Private Sub WriteAll(k_lines As IEnumerable(Of String))
        For Each k_line As String In k_lines
            Write(k_line)
        Next
    End Sub

    Private Sub AppendLine(k_line As String)
        If IsDisposed Then Return
        Dim k_stamped As String = DateTime.Now.ToString("HH:mm:ss.fff") & "  " & k_line & Environment.NewLine
        txtJurnal.AppendText(k_stamped)
        Try
            Directory.CreateDirectory(Path.GetDirectoryName(_logFile))
            File.AppendAllText(_logFile, DateTime.Now.ToString("yyyy-MM-dd ") & k_stamped)
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            If Not _logFileFailed Then
                _logFileFailed = True
                GlobalErrorLog.Write("CabNoteHarnessForm.AppendLine", ex)
            End If
        End Try
    End Sub

    ' ── Helpers ──────────────────────────────────────────────────────────────────────────────────

    Private Function OnBenchDb() As Boolean
        Return _session IsNot Nothing AndAlso _session.IsAuthenticated AndAlso
               String.Equals(_session.DbName, BenchDb, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>The note picked in the tree; Nothing (with the reason written) when there is none or the database is wrong.</summary>
    Private Function RequireNote() As CabCorrectionNote
        If Not OnBenchDb() Then
            Write($"Autentificați-vă pe {BenchDb}.")
            Return Nothing
        End If
        If _note Is Nothing Then Write("Alegeți întâi o notă din arbore.")
        Return _note
    End Function

    Private Function NotesApi() As ICabNotesApi
        Dim k_api As ICabNotesApi = TryCast(_api, ICabNotesApi)
        If k_api Is Nothing Then Throw New InvalidOperationException("The API client does not implement ICabNotesApi.")
        Return k_api
    End Function

    Private Function BenchClient() As ApiClient
        Dim k_client As ApiClient = TryCast(_api, ApiClient)
        If k_client Is Nothing Then Throw New InvalidOperationException("The bench needs the real API client.")
        Return k_client
    End Function

    ' A NEW name every time: Acrobat keeps an earlier file open and serves a reused name from memory.
    Private Shared Function StampedPath(k_note As CabCorrectionNote, k_probe As String) As String
        Dim k_folder As String = TempPdfStore.EnsureRoot()
        Dim k_base As String = $"BANC_CAB{k_note.IdNc}_{k_probe}_{DateTime.Now:HHmmss}"
        Dim k_candidate As String = Path.Combine(k_folder, k_base & ".pdf")
        Dim k_n As Integer = 2
        While File.Exists(k_candidate)
            k_candidate = Path.Combine(k_folder, $"{k_base}_{k_n}.pdf")
            k_n += 1
        End While
        Return k_candidate
    End Function

    Private Shared Function CommitmentCaption(k_commitment As CabCommitment) As String
        Return $"{k_commitment.Code} — {k_commitment.Description}"
    End Function

    Private Sub UpdateSessionLabel()
        lblSesiune.Text = If(_session IsNot Nothing AndAlso _session.IsAuthenticated,
                             $"Autentificat: {_session.OperatorName} @ {_session.DbName}", "Neautentificat")
    End Sub

    ' Called from Dispose (see Designer). Must not throw there.
    Private Sub Inchide()
        Try
            If _logHooked Then
                RemoveHandler AdobeHostLog.LineWritten, AddressOf OnAdobeLogLine
                _logHooked = False
            End If
            preview.Signing = Nothing
            EndSigning()
            _timeline?.Dispose()
            _timeline = Nothing
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessForm.Inchide", ex)
        End Try
    End Sub

End Class
