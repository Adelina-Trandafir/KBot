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
''' Slice ADB0-02: the bench of the Adobe lock at «Salvare», on an ordonantare (a bigger document, a longer wait).
''' Operator: the lock of ADB0-01 did not lock.
'''
''' <para>The real viewer and the real signing session of the application; the upload is the bench table
''' KBOT_BANC_PDF and the session waits for its answer, as it waits for the real route. The log says when Adobe is
''' locked and why it is unlocked, and for every click or Ctrl+S made while locked, which window would get it.
''' «Blocheaza acum» locks with no save running, to try the lock by itself.</para>
'''
''' <para><b>Nothing real is written.</b> Only 000_DEMO; only SIGNED documents are sent, and only to the bench table.
''' The signing session works with the ordonantare's id NEGATED, so it never touches a copy the application keeps.</para>
''' </summary>
Public NotInheritable Class AdobeLockHarnessForm

    Private Const BenchDb As String = "000_DEMO"
    Private Const DocType As String = "ORD"

    Private ReadOnly _api As IApiClient
    Private ReadOnly _session As SessionContext
    Private ReadOnly _loginFactory As Func(Of LoginForm)
    Private ReadOnly _log As Action(Of String)
    Private ReadOnly _logFile As String = Path.Combine(AppContext.BaseDirectory, "Logs", "banc_adobe_blocare.log")
    Private _logFileFailed As Boolean
    Private _logHooked As Boolean

    ' The ordonantare picked in the tree.
    Private _ord As OrdHeaderRow
    ' The document on screen and its ordonantare.
    Private _path As String
    Private _inWork As OrdHeaderRow
    Private _signing As PdfSigningSession

    ' What the probe saw at its last tick.
    Private _locked As Boolean
    Private _lockedSince As DateTime
    Private _buttonWasDown As Boolean
    Private _ctrlSWasDown As Boolean
    ' The window of the last click made over Adobe while it was not locked: the button that started the save.
    Private _lastClickWindow As IntPtr

    Public Sub New(k_api As IApiClient, k_session As SessionContext, k_loginFactory As Func(Of LoginForm),
                   k_log As Action(Of String))
        InitializeComponent()
        _api = k_api
        _session = k_session
        _loginFactory = k_loginFactory
        _log = k_log
        ' The bench signs in with its own session.
        TemplateDownloader.TokenProvider = Function() _session.Token
        cboAngajament.CaptionSelector = Function(k_item) CommitmentCaption(DirectCast(k_item, AngajamentTreeInfo))
        cboMotor.Items.AddRange(New Object() {"din setări", "fereastră găzduită", "ActiveX"})
        cboMotor.SelectedIndex = 0
        cboIntarziere.Items.AddRange(New Object() {"0", "5", "10", "20"})
        cboIntarziere.SelectedIndex = 0
        AddHandler AdobeHostLog.LineWritten, AddressOf OnAdobeLogLine
        _logHooked = True
        AddHandler preview.DocumentSaved, AddressOf OnDocumentSaved
        AddHandler preview.SaveCancelled, AddressOf OnSaveCancelled
        UpdateSessionLabel()
        Write("Banc: Adobe blocat la «Salvare», pe ordonanțare. Jurnalul acesta se scrie și în «" & _logFile & "».")
        Write("1) «Autentificare…» pe 000_DEMO, angajament, ordonanțare din arbore, «Generează și deschide».")
        Write("2) «Blochează acum», apoi clic pe «Salvare» din Adobe și Ctrl+S: nu trebuie să se întâmple nimic.")
        Write("3) «Deblochează», semnați, apăsați «Salvare»: Adobe rămâne blocat și după răspunsul serverului (voit), " &
              "până deschideți alt document sau apăsați «Deblochează».")
        tmrProba.Start()
    End Sub

    ' ── Sign-in, angajamente, ordonantari (UI boundaries: log and swallow) ──────────────────────

    Private Async Sub btnAutentificare_Click(sender As Object, e As EventArgs) Handles btnAutentificare.Click
        Try
            Using k_login As LoginForm = _loginFactory.Invoke()
                If k_login.ShowDialog(Me) <> DialogResult.OK Then Return
            End Using
            UpdateSessionLabel()
            If Not OnBenchDb() Then
                KBotMessage.Show(Me, $"Bancul lucrează doar pe baza {BenchDb}. Sunteți pe «{_session.DbName}».",
                                 "Banc blocare Adobe", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ClearOrds()
                cboAngajament.Items.Clear()
                Return
            End If
            Await LoadCommitmentsAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.btnAutentificare_Click", ex)
            Write("Autentificarea sau citirea angajamentelor a eșuat: " & ex.Message)
        End Try
    End Sub

    ' The route of the application's own tree. A bench sign-in picks no year (the main window does), so this year and
    ' the one before; only the angajamente that have ordonantari.
    Private Async Function LoadCommitmentsAsync() As Task
        Dim k_year As Integer = If(_session.An = 0, Date.Today.Year, _session.An)
        Dim k_found As New Dictionary(Of String, AngajamentTreeInfo)(StringComparer.Ordinal)
        For Each k_an As Integer In New Integer() {k_year, k_year - 1}
            Dim k_rows As IReadOnlyList(Of AngajamentTreeInfo) =
                Await _api.GetTreeAsync(k_an, ApiClient.TreeAllSources, True, CancellationToken.None).ConfigureAwait(True)
            Write($"Anul {k_an}: {k_rows.Count} angajamente, {k_rows.Where(Function(k_r) k_r.AreORD).Count()} cu ordonanțări.")
            For Each k_row As AngajamentTreeInfo In k_rows.Where(Function(k_r) k_r.AreORD)
                k_found.TryAdd(k_row.CodAngajament, k_row)
            Next
        Next
        ClearOrds()
        cboAngajament.BeginUpdate()
        Try
            cboAngajament.SelectedIndex = -1
            cboAngajament.Items.Clear()
            For Each k_row As AngajamentTreeInfo In k_found.Values.OrderBy(Function(k_a) k_a.CodAngajament)
                cboAngajament.Items.Add(k_row)
            Next
        Finally
            cboAngajament.EndUpdate()
        End Try
        Write(If(cboAngajament.Items.Count = 0, $"Pe {_session.DbName} nu există niciun angajament cu ordonanțări.",
                 $"{cboAngajament.Items.Count} angajamente cu ordonanțări în listă."))
    End Function

    Private Async Sub cboAngajament_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAngajament.SelectedIndexChanged
        Try
            ClearOrds()
            Dim k_commitment As AngajamentTreeInfo = TryCast(cboAngajament.SelectedItem, AngajamentTreeInfo)
            If k_commitment Is Nothing OrElse Not OnBenchDb() Then Return
            Dim k_info As OrdInfo = Await _api.GetOrdAsync(k_commitment.CodAngajament, CancellationToken.None).ConfigureAwait(True)
            ' The operator picked another angajament meanwhile: this answer is stale.
            If Not ReferenceEquals(cboAngajament.SelectedItem, k_commitment) Then Return
            tree.Clear()
            For Each k_ord As OrdHeaderRow In k_info.Ordonantari.OrderBy(Function(k_o) k_o.NrOrd)
                Dim k_state As String = If(k_ord.ArePdfSemnat, "semnată " & k_ord.Semnatura, "nesemnată")
                Dim k_node As AdvancedTreeControl.TreeItem = tree.AddItem(
                    $"ORD_{k_ord.Idordp}", $"Ordonanțarea {k_ord.EtichetaOrd} · {k_state}~~~{k_ord.TotalOrd:N2}")
                k_node.Tag = k_ord
            Next
            tree.Invalidate()
            Write($"Angajamentul {k_commitment.CodAngajament}: {k_info.Ordonantari.Count} ordonanțări.")
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.cboAngajament_SelectedIndexChanged", ex)
            Write("Ordonanțările angajamentului nu au putut fi citite: " & ex.Message)
        End Try
    End Sub

    Private Sub tree_NodeMouseUp(pNode As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeMouseUp
        Try
            Dim k_ord As OrdHeaderRow = TryCast(pNode?.Tag, OrdHeaderRow)
            If k_ord Is Nothing Then Return
            _ord = k_ord
            lblOrd.Text = $"Aleasă: ordonanțarea {k_ord.EtichetaOrd}, IDORDP {k_ord.Idordp}"
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.tree_NodeMouseUp", ex)
        End Try
    End Sub

    Private Sub ClearOrds()
        _ord = Nothing
        tree.Clear()
        lblOrd.Text = "Aleasă: —"
    End Sub

    ' ── Opening a document ───────────────────────────────────────────────────────────────────────

    Private Async Sub btnGenereaza_Click(sender As Object, e As EventArgs) Handles btnGenereaza.Click
        Try
            Dim k_ord As OrdHeaderRow = RequireOrd()
            Dim k_commitment As AngajamentTreeInfo = TryCast(cboAngajament.SelectedItem, AngajamentTreeInfo)
            If k_ord Is Nothing OrElse k_commitment Is Nothing Then Return
            ReleaseDocument()
            Dim k_made As String = Await OrdPdfGenerator.GenereazaAsync(
                _api, _session, k_ord, k_commitment.CodAngajament, If(k_commitment.Surse, String.Empty)).ConfigureAwait(True)
            If k_made Is Nothing Then
                Write("Documentul nu s-a generat (șablonul nu a putut fi luat).")
                Return
            End If
            OpenCopy(File.ReadAllBytes(k_made), k_ord, "generat")
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.btnGenereaza_Click", ex)
            Write("Generarea a eșuat: " & ex.Message)
        End Try
    End Sub

    Private Sub btnFisier_Click(sender As Object, e As EventArgs) Handles btnFisier.Click
        Try
            Dim k_ord As OrdHeaderRow = RequireOrd()
            If k_ord Is Nothing Then Return
            If dlgDeschide.ShowDialog(Me) <> DialogResult.OK Then Return
            ReleaseDocument()
            Write($"Copie a fișierului «{dlgDeschide.FileName}»; originalul rămâne neatins.")
            OpenCopy(SignedPdfFiles.ReadShared(dlgDeschide.FileName), k_ord, "fisier")
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.btnFisier_Click", ex)
            Write("Fișierul nu s-a putut deschide: " & ex.Message)
        End Try
    End Sub

    Private Async Sub btnDeServer_Click(sender As Object, e As EventArgs) Handles btnDeServer.Click
        Try
            Dim k_ord As OrdHeaderRow = RequireOrd()
            If k_ord Is Nothing Then Return
            Dim k_client As ApiClient = BenchClient()
            Dim k_list As BancPdfList = Await k_client.ListBancPdfAsync(CancellationToken.None).ConfigureAwait(True)
            Dim k_row As BancPdfRow = k_list?.fisiere?.
                Where(Function(k_r) String.Equals(k_r.tip, DocType, StringComparison.OrdinalIgnoreCase) AndAlso k_r.id_doc = k_ord.Idordp).
                OrderByDescending(Function(k_r) k_r.id).FirstOrDefault()
            If k_row Is Nothing Then
                Write($"Tabela de probă nu are niciun document semnat pentru IDORDP {k_ord.Idordp}.")
                Return
            End If
            Dim k_result As PdfDownloadResult = Await k_client.DownloadBancPdfAsync(k_row.id, CancellationToken.None).ConfigureAwait(True)
            If k_result.Status <> PdfDownloadStatus.Content Then
                Write($"Rândul {k_row.id} nu mai există pe server.")
                Return
            End If
            ReleaseDocument()
            Write($"DE PE SERVER: rândul {k_row.id} ({k_row.primit}).")
            OpenCopy(k_result.Bytes, k_ord, "server")
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.btnDeServer_Click", ex)
            Write("Redeschiderea de pe server a eșuat: " & ex.Message)
        End Try
    End Sub

    ' The same viewer and the same signing session as the application. A NEW name every time: Acrobat keeps an earlier
    ' file open and serves a reused name from memory. Reached from the buttons (wrapped).
    Private Sub OpenCopy(k_bytes As Byte(), k_ord As OrdHeaderRow, k_source As String)
        Dim k_file As String = Path.Combine(TempPdfStore.EnsureRoot(),
                                            $"BANC_ORD{k_ord.Idordp}_{k_source}_{DateTime.Now:HHmmss}.pdf")
        File.WriteAllBytes(k_file, k_bytes)
        _path = k_file
        _inWork = k_ord
        _lastClickWindow = IntPtr.Zero
        lblFisier.Text = Path.GetFileName(k_file)
        Dim k_engine As AdobePreviewEngine? = Nothing
        If cboMotor.SelectedIndex = 1 Then k_engine = AdobePreviewEngine.WindowHost
        If cboMotor.SelectedIndex = 2 Then k_engine = AdobePreviewEngine.ActiveXReadMode
        preview.ForcedEngine = k_engine
        Write($"Deschis «{Path.GetFileName(k_file)}», {k_bytes.Length:N0} octeți, motor: " &
              AdobeViewerSettings.EngineLabel(preview.Engine) & ".")
        _signing = New PdfSigningSession(PdfDocKind.Ord, -k_ord.Idordp, k_file, k_file, String.Empty,
                                         RecordingPdfApi.ForAwaitedUploads(AddressOf SendToBenchAsync))
        _signing.ReopenFromTree = True   ' slice ADB0-05: the bench shows what the application shows
        AddHandler _signing.Completed, AddressOf OnSigningCompleted
        _signing.Begin()
        preview.Signing = _signing
        preview.ShowDocument(k_file, exists:=True)
    End Sub

    Private Sub ReleaseDocument()
        If _path Is Nothing Then Return
        preview.Signing = Nothing
        EndSigning()
        preview.Clear()
        _path = Nothing
        lblFisier.Text = "Niciun document"
    End Sub

    Private Sub EndSigning()
        Dim k_session As PdfSigningSession = _signing
        _signing = Nothing
        If k_session Is Nothing Then Return
        RemoveHandler k_session.Completed, AddressOf OnSigningCompleted
        k_session.Dispose()
    End Sub

    ' ── The upload the session waits for ─────────────────────────────────────────────────────────

    ' Never fails towards the session: a failed upload would be kept on disk and retried at every start.
    Private Async Function SendToBenchAsync(k_docType As String, k_id As Integer, k_bytes As Byte(), k_roles As String,
                                            k_records As IReadOnlyList(Of PdfSignatureRecord)) As Task(Of PutPdfResponse)
        Dim k_ok As New PutPdfResponse With {
            .sha256 = PdfHash.Compute(k_bytes), .semnatura = k_roles, .dimensiune = k_bytes.Length}
        Try
            Dim k_started As DateTime = DateTime.Now
            Write($"TRIMITERE: {k_bytes.Length:N0} octeți, roluri «{k_roles}».")
            Dim k_delay As Integer = Integer.Parse(CStr(cboIntarziere.SelectedItem), Globalization.CultureInfo.InvariantCulture)
            If k_delay > 0 Then Await Task.Delay(k_delay * 1000).ConfigureAwait(True)
            Await BenchClient().UploadBancPdfAsync(
                "ord", Math.Abs(k_id), k_bytes, Nothing, k_roles, k_records, Path.GetFileName(If(_path, "")),
                $"ADB blocare - {k_roles}", CancellationToken.None).ConfigureAwait(True)
            Write($"SERVERUL A RĂSPUNS după {(DateTime.Now - k_started).TotalSeconds:N1} s.")
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.SendToBenchAsync", ex)
            Write("Încărcarea în tabela de probă a eșuat: " & ex.Message)
        End Try
        Return k_ok
    End Function

    Private Sub OnSigningCompleted(k_session As PdfSigningSession, k_outcome As PdfSigningOutcome)
        Try
            If k_outcome Is Nothing Then Return
            Write($"Sesiunea de semnare: {k_outcome.Status} — {k_outcome.Message}")
            If k_outcome.Status = PdfSigningStatus.Uploaded Then
                Write("K-BOT a aflat de salvare. Adobe rămâne blocat voit; în banc se redeschide cu «Redeschide de pe server (semnat)».")
            End If
            ' Slice ADB0-05: the same message the application shows.
            SigningMessages.ShowOutcome(Me, k_outcome, k_reopenFromTree:=True)
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.OnSigningCompleted", ex)
        End Try
    End Sub

    Private Sub OnDocumentSaved(k_file As String)
        Write("«Salvare ca» prins și apăsat de K-BOT: " & Path.GetFileName(k_file))
    End Sub

    Private Sub OnSaveCancelled(k_reason As String)
        Write("SALVARE ANULATĂ de K-BOT: " & k_reason)
    End Sub

    ' ── The lock: by hand, and watched ───────────────────────────────────────────────────────────

    Private Sub btnBlocheaza_Click(sender As Object, e As EventArgs) Handles btnBlocheaza.Click
        Try
            If _path Is Nothing Then
                Write("Deschideți întâi un document.")
                Return
            End If
            preview.BenchLock()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.btnBlocheaza_Click", ex)
        End Try
    End Sub

    Private Sub btnDeblocheaza_Click(sender As Object, e As EventArgs) Handles btnDeblocheaza.Click
        Try
            preview.BenchUnlock()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.btnDeblocheaza_Click", ex)
        End Try
    End Sub

    ' Every 50 ms: the state of the panel; over the SCREEN AREA of Adobe, whether a click was stopped or got through.
    Private Sub tmrProba_Tick(sender As Object, e As EventArgs) Handles tmrProba.Tick
        Try
            Dim k_panel As IntPtr = preview.BenchLockWindow
            If k_panel = IntPtr.Zero OrElse _path Is Nothing Then
                _locked = False
                lblBlocare.Text = "Adobe: —"
                Return
            End If

            Dim k_locked As Boolean = Not AdobeLockProbe.IsInputEnabled(k_panel)
            If k_locked <> _locked Then
                _locked = k_locked
                If k_locked Then
                    _lockedSince = DateTime.Now
                    Write("== Adobe BLOCAT.")
                    If _lastClickWindow <> IntPtr.Zero Then
                        Write("   Butonul apăsat înainte de salvare: " & AdobeLockProbe.Describe(k_panel, _lastClickWindow) &
                              If(AdobeLockProbe.CanReceiveInput(_lastClickWindow), " — ÎNCĂ POATE PRIMI clicuri.",
                                 " — acum NU mai poate primi clicuri."))
                    End If
                Else
                    Write($"== Adobe ACTIV din nou, după {(DateTime.Now - _lockedSince).TotalSeconds:N1} s.")
                End If
            End If
            lblBlocare.Text = If(k_locked, $"Adobe: BLOCAT de {(DateTime.Now - _lockedSince).TotalSeconds:N0} s", "Adobe: activ")

            Dim k_button As Boolean = AdobeLockProbe.IsLeftButtonDown()
            If k_button AndAlso Not _buttonWasDown AndAlso AdobeLockProbe.IsMouseOverArea(k_panel) Then
                Dim k_pointed As IntPtr = AdobeLockProbe.PointedWindow(k_panel)
                Dim k_receiver As IntPtr = AdobeLockProbe.WindowUnderMouse()
                If Not k_locked Then
                    _lastClickWindow = k_pointed
                Else
                    Write("CLIC cât e blocat, pe fereastra " & AdobeLockProbe.Describe(k_panel, k_pointed))
                    Write(If(AdobeLockProbe.IsAdobeWindow(k_panel, k_receiver), "   A TRECUT: l-a primit ",
                             "   OPRIT: nu a ajuns la ea, l-a primit ") & AdobeLockProbe.Describe(k_panel, k_receiver))
                End If
            End If
            _buttonWasDown = k_button

            Dim k_ctrlS As Boolean = AdobeLockProbe.IsCtrlSDown()
            If k_locked AndAlso k_ctrlS AndAlso Not _ctrlSWasDown Then
                Dim k_target As IntPtr = AdobeLockProbe.KeyboardWindow()
                If AdobeLockProbe.IsAdobeWindow(k_panel, k_target) Then
                    Write("CTRL+S: A TRECUT la " & AdobeLockProbe.Describe(k_panel, k_target))
                Else
                    Write("CTRL+S: OPRIT, nu a ajuns la Adobe.")
                End If
            End If
            _ctrlSWasDown = k_ctrlS
        Catch ex As Exception
            ' One failure is enough: the probe stops instead of filling the error log 20 times a second.
            tmrProba.Stop()
            GlobalErrorLog.Write("AdobeLockHarnessForm.tmrProba_Tick", ex)
            Write("Urmărirea blocării s-a oprit: " & ex.Message)
        End Try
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
            GlobalErrorLog.Write("AdobeLockHarnessForm.btnInchideAdobe_Click", ex)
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
                GlobalErrorLog.Write("AdobeLockHarnessForm.AppendLine", ex)
            End If
        End Try
    End Sub

    ' ── Helpers ──────────────────────────────────────────────────────────────────────────────────

    Private Function OnBenchDb() As Boolean
        Return _session IsNot Nothing AndAlso _session.IsAuthenticated AndAlso
               String.Equals(_session.DbName, BenchDb, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>The ordonantare picked in the tree; Nothing (with the reason written) when there is none or the database is wrong.</summary>
    Private Function RequireOrd() As OrdHeaderRow
        If Not OnBenchDb() Then
            Write($"Autentificați-vă pe {BenchDb}.")
            Return Nothing
        End If
        If _ord Is Nothing Then Write("Alegeți întâi o ordonanțare din arbore.")
        Return _ord
    End Function

    Private Function BenchClient() As ApiClient
        Dim k_client As ApiClient = TryCast(_api, ApiClient)
        If k_client Is Nothing Then Throw New InvalidOperationException("The bench needs the real API client.")
        Return k_client
    End Function

    Private Shared Function CommitmentCaption(k_commitment As AngajamentTreeInfo) As String
        Return $"{k_commitment.CodAngajament} — {k_commitment.Descriere}"
    End Function

    Private Sub UpdateSessionLabel()
        lblSesiune.Text = If(_session IsNot Nothing AndAlso _session.IsAuthenticated,
                             $"Autentificat: {_session.OperatorName} @ {_session.DbName}", "Neautentificat")
    End Sub

    ' Called from Dispose (see Designer). Must not throw there.
    Private Sub Inchide()
        Try
            tmrProba?.Stop()
            If _logHooked Then
                RemoveHandler AdobeHostLog.LineWritten, AddressOf OnAdobeLogLine
                _logHooked = False
            End If
            If preview IsNot Nothing Then preview.Signing = Nothing
            EndSigning()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockHarnessForm.Inchide", ex)
        End Try
    End Sub

End Class
