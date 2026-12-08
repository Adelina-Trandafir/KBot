Option Strict On
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Xfa

''' <summary>How one signing check ended (slice 0078).</summary>
Public Enum PdfSigningStatus
    ''' <summary>The server has the signed PDF and its roles.</summary>
    Uploaded = 0
    ''' <summary>409: somebody else stored a signed PDF first. Our copy is kept in PdfDeIncarcat.</summary>
    Conflict = 1
    ''' <summary>The upload failed (network, server). Our copy is kept in PdfDeIncarcat for a retry.</summary>
    Queued = 2
    ''' <summary>Adobe's «Save As» had to be cancelled -- the signature was NOT applied.</summary>
    SaveCancelled = 3
    ''' <summary>The saved file could not be read or checked.</summary>
    Failed = 4
    ''' <summary>A signature in a field the signer may not sign: the document was NOT sent to the server.</summary>
    Refused = 5
End Enum

''' <summary>The result of one signing check. POCO -&gt; no Try/Catch.</summary>
Public NotInheritable Class PdfSigningOutcome
    Public Property Status As PdfSigningStatus
    ''' <summary>Roles now on the server ("A,Ordonator"), on <see cref="PdfSigningStatus.Uploaded"/>.</summary>
    Public Property Semnatura As String = String.Empty
    ''' <summary>The server's new sha, on <see cref="PdfSigningStatus.Uploaded"/>.</summary>
    Public Property NewSha As String = String.Empty
    ''' <summary>Romanian, for the operator.</summary>
    Public Property Message As String = String.Empty
End Class

''' <summary>
''' Watches ONE document on screen while the operator may sign it (slice 0078), and uploads it the
''' moment a new signature is saved.
'''
''' TWO SIGNALS: <see cref="NotifySaved"/> (the Save As trap reports Adobe closed the dialog) and a
''' FileSystemWatcher on the file itself (catches a save that did not go through a dialog). Both
''' only SCHEDULE a check; the check waits until the file stops changing, reads it (Adobe keeps it
''' open), and decides.
'''
''' WHAT COUNTS AS NEW: the set of SIGNED FIELD NAMES, not the role set -- a DDF role «A» has several
''' fields (SignatureField11..16), and a second A-field signature changes the PDF without changing
''' the roles. A save whose signed fields did not change (a plain form edit) is NOT uploaded; the
''' next open replaces it with the server copy, which is the rule of the slice.
'''
''' The session is created and used on the UI thread; FileSystemWatcher callbacks are posted back
''' to it through the captured SynchronizationContext.
''' </summary>
Public NotInheritable Class PdfSigningSession
    Implements IDisposable

    Private ReadOnly _api As IApiClient
    Private ReadOnly _ui As SynchronizationContext
    Private _watcher As FileSystemWatcher
    Private _baselineTask As Task(Of String)
    Private _baselineKey As String
    Private _checking As Boolean
    Private _again As Boolean
    Private _disposed As Boolean
    ' Slice 0078-05: since when the file has held a signature Adobe has not finished writing
    ' (Nothing = not waiting on one).
    Private _unfinishedSince As DateTime?

    ' How long a half-written signature is waited for: the token's PIN is typed AFTER the «Save As».
    Private Const UnfinishedMaxMs As Integer = 180000
    Private Const UnfinishedRetryMs As Integer = 1000
    ' Option B: how long the save K-BOT asked for may take to change the file -- long enough for
    ' the operator to save by hand when the keys could not be sent (the viewer then says so).
    Private Const SaveRequestWaitMs As Integer = 60000

    ' Option B: the field key a save was asked for, when, and the file's sha at that moment.
    Private _saveRequestedKey As String
    Private _saveRequestedAt As DateTime
    Private _saveRequestedSha As String
    ' When the viewer reported Ctrl+S actually sent (Nothing = not yet / could not be sent).
    Private _saveSentAt As DateTime?
    ' After the keys went out, a save that changes nothing (e.g. after the LAST signature there is
    ' nothing left for the form to unlock) is not waited on for the full minute.
    Private Const SaveSentWaitMs As Integer = 8000

    Public ReadOnly Property Kind As PdfDocKind
    ''' <summary>IDREV (DDF) or IDORDP (ORD).</summary>
    Public ReadOnly Property Id As Integer
    ''' <summary>The file Adobe shows -- the one the trap overwrites.</summary>
    Public ReadOnly Property DisplayedPath As String
    ''' <summary>Where the signed copy lives in the persistent cache (may equal DisplayedPath).</summary>
    Public ReadOnly Property CachePath As String
    ''' <summary>The sha the server has now ("" = no signed PDF on the server yet).</summary>
    Public Property ServerSha As String

    ''' <summary>Raised on the UI thread after every check that did something.</summary>
    Public Event Completed As Action(Of PdfSigningSession, PdfSigningOutcome)

    ''' <summary>
    ''' Slice 0078-05 (proven on the bench 29.09.2026, A -> B -> Ordonator with the token). After a
    ''' signature Adobe runs the form's postSign scripts, which change the document AFTER it was saved
    ''' -- the change that unlocks the next signer. Once a new signature is fully written, the session
    ''' calls this (the viewer's «save now», Ctrl+S) and waits for the file to change BEFORE uploading,
    ''' so the uploaded file holds that change: 8 s once the keys went out
    ''' (<see cref="NotifySaveKeysSent"/>), 60 s when they could not be sent (the operator is asked to
    ''' save by hand). False = the save could not be asked for; the upload goes ahead as is.
    ''' Slice ADB0-03: switched OFF -- <see cref="ReaderHostPreview"/> leaves it Nothing, so nothing is asked or waited for.
    ''' </summary>
    Public Property SaveAfterSignature As Func(Of Boolean)

    ''' <summary>
    ''' The roles a signature added in this session may have (the director signs only as «Ordonator», see DirectorMode).
    ''' Nothing = no limit. A save that adds a signature of any other role (or of a field with no known role) is NOT uploaded:
    ''' the session ends it with <see cref="PdfSigningStatus.Refused"/>.
    ''' </summary>
    Public Property AllowedNewRoles As IReadOnlyCollection(Of String)

    ''' <summary>
    ''' Slice ADB0-05: the window showing the document has a tree to reopen it from. After a signature the viewer then
    ''' answers every click on the locked document with «reopen it from the tree».
    ''' </summary>
    Public Property ReopenFromTree As Boolean

    ' The signed-field key already refused, so the same file is not refused again on every file event.
    Private _refusedKey As String

    ' DIR1-05: the unit of the document, fixed when the session starts: the window's unit may change underneath it.
    Private ReadOnly _unitDb As String

    Public Sub New(kind As PdfDocKind, id As Integer, displayedPath As String, cachePath As String,
                   serverSha As String, api As IApiClient)
        ArgumentNullException.ThrowIfNull(api)
        If String.IsNullOrWhiteSpace(displayedPath) Then Throw New ArgumentException("Empty path.", NameOf(displayedPath))
        Me.Kind = kind
        Me.Id = id
        Me.DisplayedPath = displayedPath
        Me.CachePath = If(cachePath, String.Empty)
        Me.ServerSha = If(serverSha, String.Empty)
        _api = api
        _unitDb = PendingPdfUploads.UnitOf(api)
        _ui = If(SynchronizationContext.Current, New SynchronizationContext())
    End Sub

    Private ReadOnly Property DocType As String
        Get
            Return PendingPdfUploads.DocType(Kind)
        End Get
    End Property

    ''' <summary>Same document, same file? Used by the views to keep a session across re-renders.</summary>
    Public Function Matches(kind As PdfDocKind, id As Integer, displayedPath As String) As Boolean
        Return Me.Kind = kind AndAlso Me.Id = id AndAlso
               String.Equals(Me.DisplayedPath, displayedPath, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>
    ''' Same document, same file AND the same server version (slice 0078-04). A session is kept
    ''' across re-renders only while the server still holds the sha it started from: a reload that
    ''' brings a newer server sha (the final PDF uploaded over the A-signed one, another save) must
    ''' replace it, or the next save is sent with a stale precedent and refused with 409.
    ''' Both empty = no signed PDF on the server on either side.
    ''' </summary>
    Public Function Matches(kind As PdfDocKind, id As Integer, displayedPath As String, serverSha As String) As Boolean
        If Not Matches(kind, id, displayedPath) Then Return False
        ' Me. -- VB is case-insensitive: the bare name is the parameter.
        If String.IsNullOrWhiteSpace(Me.ServerSha) AndAlso String.IsNullOrWhiteSpace(serverSha) Then Return True
        Return PdfHash.AreEqual(Me.ServerSha, serverSha)
    End Function

    ''' <summary>
    ''' Starts watching: reads the signed-field baseline of the file as it is NOW (in the
    ''' background), and arms the FileSystemWatcher.
    ''' </summary>
    Public Sub Begin()
        Try
            Dim path As String = DisplayedPath
            Dim docType As String = Me.DocType
            _baselineTask = Task.Run(Function() ReadFieldKey(path, docType))
            Dim dir As String = IO.Path.GetDirectoryName(path)
            If Directory.Exists(dir) Then
                _watcher = New FileSystemWatcher(dir, IO.Path.GetFileName(path)) With {
                    .NotifyFilter = NotifyFilters.LastWrite Or NotifyFilters.Size Or NotifyFilters.FileName}
                AddHandler _watcher.Changed, AddressOf OnFileEvent
                AddHandler _watcher.Created, AddressOf OnFileEvent
                AddHandler _watcher.Renamed, AddressOf OnFileEvent
                _watcher.EnableRaisingEvents = True
            End If
            AdobeHostLogLine($"Sesiune de semnare pornită: {DocType} {Id}, fișier {path}.")
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.Begin", ex)
            Throw
        End Try
    End Sub

    ' The signed-field key of a file; "" when it does not exist, has no signature or cannot be read
    ' (a file that cannot be read now is treated as «nothing signed yet» -- the check after the next
    ' save reads it again and is the one that decides).
    Private Shared Function ReadFieldKey(path As String, docType As String) As String
        Try
            If Not File.Exists(path) Then Return ""
            Return PdfSignatures.Read(SignedPdfFiles.ReadShared(path), docType).FieldKey()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.ReadFieldKey", ex)
            Return ""
        End Try
    End Function

    ''' <summary>The Save As trap reports Adobe saved <paramref name="path"/>.</summary>
    Public Sub NotifySaved(path As String)
        Try
            If Not String.Equals(path, DisplayedPath, StringComparison.OrdinalIgnoreCase) Then Return
            ScheduleCheck()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.NotifySaved", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0078-05: the viewer sent the Ctrl+S asked for through <see cref="SaveAfterSignature"/>.
    ''' From now on a file that does not change is not waited on for long.
    ''' </summary>
    Public Sub NotifySaveKeysSent()
        Try
            If _saveRequestedSha IsNot Nothing Then _saveSentAt = DateTime.UtcNow
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.NotifySaveKeysSent", ex)
        End Try
    End Sub

    ''' <summary>The Save As trap had to cancel: the signature was not applied.</summary>
    Public Sub NotifySaveCancelled(reason As String)
        Try
            RaiseCompleted(New PdfSigningOutcome With {
                .Status = PdfSigningStatus.SaveCancelled,
                .Message = "Semnătura NU a fost aplicată: salvarea documentului a fost oprită de K-BOT, " &
                           "ca fișierul să nu ajungă în alt loc." & Environment.NewLine & reason &
                           Environment.NewLine & "Încercați din nou semnarea."})
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.NotifySaveCancelled", ex)
        End Try
    End Sub

    ' FileSystemWatcher thread -> UI thread.
    Private Sub OnFileEvent(sender As Object, e As FileSystemEventArgs)
        Try
            If _disposed Then Return
            _ui.Post(Sub(state) ScheduleCheck(), Nothing)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.OnFileEvent", ex)
        End Try
    End Sub

    Private Sub ScheduleCheck()
        If _disposed Then Return
        If _checking Then
            _again = True
            Return
        End If
        CheckAsync()
    End Sub

    ' UI-thread async boundary: log and swallow. Loops while new save signals arrived meanwhile.
    Private Async Sub CheckAsync()
        _checking = True
        Try
            Do
                _again = False
                If Await CheckOnceAsync().ConfigureAwait(True) AndAlso Not _disposed Then
                    ' A signature still being written: look again shortly, even without a file event.
                    Await Task.Delay(UnfinishedRetryMs).ConfigureAwait(True)
                    _again = True
                End If
            Loop While _again AndAlso Not _disposed
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.CheckAsync", ex)
        Finally
            _checking = False
        End Try
    End Sub

    ' True = a new signature is in the file but not finished yet: the caller checks again.
    Private Async Function CheckOnceAsync() As Task(Of Boolean)
        If _baselineKey Is Nothing AndAlso _baselineTask IsNot Nothing Then
            _baselineKey = Await _baselineTask.ConfigureAwait(True)
        End If
        If _baselineKey Is Nothing Then _baselineKey = ""

        Dim bytes As Byte() = Await SignedPdfFiles.ReadWhenSettledAsync(DisplayedPath).ConfigureAwait(True)
        If bytes Is Nothing OrElse _disposed Then
            If Not _disposed Then AdobeHostLogLine("Verificare după salvare: fișierul nu a putut fi citit (încă blocat de Adobe sau lipsă) — nu s-a verificat nimic.")
            Return False
        End If

        ' Exactly the server copy: nothing to do (e.g. the watcher fired on our own cache write).
        Dim sha As String = PdfHash.Compute(bytes)
        If PdfHash.AreEqual(sha, ServerSha) Then
            AdobeHostLogLine("Verificare după salvare: fișierul de pe disc e identic cu cel de pe server — nu s-a scris nicio semnătură nouă în el.")
            Return False
        End If

        Dim docType As String = Me.DocType
        Dim info As PdfSignatureInfo
        Try
            info = Await Task.Run(Function() PdfSignatures.Read(bytes, docType)).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.CheckOnceAsync.Read", ex)
            RaiseCompleted(New PdfSigningOutcome With {
                .Status = PdfSigningStatus.Failed,
                .Message = "Documentul salvat de Adobe nu a putut fi citit, deci semnăturile nu au putut fi verificate. " &
                           "Detalii în jurnalul de erori."})
            Return False
        End Try

        If Not info.IsSigned Then
            AdobeHostLogLine("Verificare după salvare: documentul de pe disc nu are nicio semnătură.")
            Return False
        End If
        Dim key As String = info.FieldKey()
        If String.Equals(key, _baselineKey, StringComparison.Ordinal) Then
            AdobeHostLogLine($"Verificare după salvare: aceleași câmpuri semnate ca înainte ({info.FieldNames.Count}) — nicio semnătură nouă.")
            Return False
        End If
        AdobeHostLogLine($"Verificare după salvare: câmpuri semnate acum: {String.Join(", ", info.FieldNames)}.")

        ' A signature in a field this signer may not sign: nothing goes to the server, and the operator is told.
        If AllowedNewRoles IsNot Nothing Then
            If String.Equals(key, _refusedKey, StringComparison.Ordinal) Then Return False
            Dim wrong As List(Of PdfSignatureRecord) = SignatureRecords.Added(info, _baselineKey) _
                .Where(Function(k_rec) Not AllowedNewRoles.Contains(k_rec.rol, StringComparer.Ordinal)).ToList()
            If wrong.Count > 0 Then
                _refusedKey = key
                _unfinishedSince = Nothing
                Dim k_where As String = String.Join(", ", wrong.Select(Function(k_rec) If(String.IsNullOrEmpty(k_rec.rol), "câmp necunoscut", k_rec.rol)))
                AdobeHostLogLine($"Semnătură în câmp nepermis ({k_where}) — documentul NU se încarcă.")
                RaiseCompleted(New PdfSigningOutcome With {
                    .Status = PdfSigningStatus.Refused,
                    .Message = If(Kind = PdfDocKind.Nc,
                        "Semnătura NU a fost trimisă pe server: ați semnat în alt câmp decât prima semnătură a notei (" & k_where & ")." &
                        Environment.NewLine & Environment.NewLine & "Directorul semnează doar prima semnătură a notei de corecție.",
                        "Semnătura NU a fost trimisă pe server: ați semnat în alt câmp decât cel al ordonatorului (" & k_where & ")." &
                        Environment.NewLine & Environment.NewLine & "Directorul semnează doar în câmpul «Ordonator».")})
                Return False
            End If
        End If

        ' Slice 0078-05, measured on the bench 29.09.2026: Adobe writes the file TWICE. First with
        ' the new signature field and an EMPTY placeholder («can't decode PKCS7SignedData»), right
        ' after the «Save As» -- before the token's PIN --, then the signature bytes into that
        ' placeholder, in place (same size). The placeholder already counts as «signed» by field
        ' name, so without this wait the half-written file was uploaded and the real one, whose
        ' field key no longer changes, never was.
        Dim unfinished As List(Of String) = Await Task.Run(Function() UnfinishedSignatures(bytes)).ConfigureAwait(True)
        If unfinished.Count > 0 Then
            If Not _unfinishedSince.HasValue Then
                _unfinishedSince = DateTime.UtcNow
                AdobeHostLogLine($"Semnătura încă se scrie în fișier ({String.Join(", ", unfinished)}) — aștept s-o termine Adobe.")
            End If
            If (DateTime.UtcNow - _unfinishedSince.Value).TotalMilliseconds < UnfinishedMaxMs Then Return True
            _unfinishedSince = Nothing
            AdobeHostLogLine($"Semnătura nu a fost terminată în {UnfinishedMaxMs \ 1000} s: {String.Join(", ", unfinished)}.")
            RaiseCompleted(New PdfSigningOutcome With {
                .Status = PdfSigningStatus.Failed,
                .Message = "Adobe nu a terminat de scris semnătura în document, deci documentul NU a fost încărcat pe server. " &
                           "Semnați din nou."})
            Return False
        End If
        _unfinishedSince = Nothing

        ' The signature is written; let Adobe save its postSign change before uploading.
        ' Slice CAB0-04 (operator, 08.12.2026): NOT for a CAB correction note -- no Ctrl+S and no waiting, the
        ' file as the signing saved it goes to the server at once.
        If SaveAfterSignature IsNot Nothing AndAlso Kind <> PdfDocKind.Nc Then
            If Not String.Equals(_saveRequestedKey, key, StringComparison.Ordinal) Then
                If SaveAfterSignature.Invoke() Then
                    _saveRequestedKey = key
                    _saveRequestedAt = DateTime.UtcNow
                    _saveRequestedSha = sha
                    _saveSentAt = Nothing
                    AdobeHostLogLine("Semnătura e scrisă; K-BOT cere salvarea documentului înainte de încărcare.")
                    Return True
                End If
                AdobeHostLogLine("Salvarea după semnătură nu a putut fi cerută — se încarcă documentul așa cum e.")
                _saveRequestedKey = key
            ElseIf PdfHash.AreEqual(sha, _saveRequestedSha) Then
                If _saveSentAt.HasValue Then
                    If (DateTime.UtcNow - _saveSentAt.Value).TotalMilliseconds < SaveSentWaitMs Then Return True
                    AdobeHostLogLine($"Ctrl+S nu a schimbat fișierul în {SaveSentWaitMs \ 1000} s (nimic de salvat) — se încarcă documentul așa cum e.")
                Else
                    If (DateTime.UtcNow - _saveRequestedAt).TotalMilliseconds < SaveRequestWaitMs Then Return True
                    AdobeHostLogLine($"Salvarea cerută nu a schimbat fișierul în {SaveRequestWaitMs \ 1000} s — se încarcă documentul așa cum e.")
                End If
                _saveRequestedSha = Nothing
            ElseIf _saveRequestedSha IsNot Nothing Then
                AdobeHostLogLine($"Documentul a fost salvat după semnătură ({(DateTime.UtcNow - _saveRequestedAt).TotalSeconds:N1} s) — se încarcă.")
                _saveRequestedSha = Nothing
            End If
        End If

        If info.Unclassified.Count > 0 Then
            AdobeHostLogLine($"ATENȚIE: câmpuri semnate fără rol cunoscut: {String.Join(", ", info.Unclassified)}.")
        End If
        Dim semnatura As String = info.ToSemnatura()
        ' Slice 0079: only the fields signed since the baseline go to the signature log -- plus the
        ' ones a kept copy of this document added and never managed to report.
        Dim records As List(Of PdfSignatureRecord) = SignatureRecords.Added(info, _baselineKey)
        Try
            Dim kept As PendingPdfUpload = PendingPdfUploads.TryGet(Kind, Id, _unitDb)
            If kept IsNot Nothing Then records = SignatureRecords.Merge(records, kept.Semnaturi)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.CheckOnceAsync.Pending", ex)
        End Try
        Await UploadAsync(bytes, key, semnatura, records).ConfigureAwait(True)
        Return False
    End Function

    ' The signed fields whose signature cannot be decoded or does not verify yet -- Adobe's
    ' placeholder before the PIN. Any read failure counts as «not finished» for this pass.
    Friend Shared Function UnfinishedSignatures(bytes As Byte()) As List(Of String)
        Dim result As New List(Of String)()
        Try
            For Each c As PdfSignatureCheck In XfaSignedDocument.CheckSignatures(bytes)
                If c.ErrorText.Length > 0 OrElse Not c.IntegrityOk Then result.Add(c.FieldName)
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.UnfinishedSignatures", ex)
            result.Add("(fișierul nu a putut fi verificat)")
        End Try
        Return result
    End Function

    Private Async Function UploadAsync(bytes As Byte(), key As String, semnatura As String,
                                       records As List(Of PdfSignatureRecord)) As Task
        Dim precedent As String = If(String.IsNullOrWhiteSpace(ServerSha), ApiClient.ShaFaraRand, ServerSha)
        Dim roles As String = If(String.IsNullOrEmpty(semnatura), Nothing, semnatura)
        Try
            Dim resp As PutPdfResponse
            ' DIR1-05: the same key in another unit is another document. Not sent; kept for its own unit (below).
            If Not String.Equals(PendingPdfUploads.UnitOf(_api), _unitDb, StringComparison.OrdinalIgnoreCase) Then
                Throw New InvalidOperationException($"The session left unit {_unitDb} before the upload.")
            End If
            resp = Await PendingPdfUploads.UploadToServerAsync(_api, Kind, Id, bytes, precedent, roles, records).ConfigureAwait(True)

            ServerSha = resp.sha256
            _baselineKey = key
            ' The persistent cache gets the signed copy when the document on screen is elsewhere
            ' (the unsigned TempPdf copy, or a PdfDeIncarcat copy). Not fatal if it fails: the next
            ' open downloads it from the server anyway.
            If Not String.IsNullOrWhiteSpace(CachePath) AndAlso
               Not String.Equals(CachePath, DisplayedPath, StringComparison.OrdinalIgnoreCase) Then
                Try
                    SignedPdfFiles.WriteCache(CachePath, bytes)
                Catch ex As Exception
                    GlobalErrorLog.Write("PdfSigningSession.UploadAsync.Cache", ex)
                End Try
            End If
            ' A kept copy of this document is now obsolete: the server has a newer signed version.
            Try
                Dim k_old As PendingPdfUpload = PendingPdfUploads.TryGet(Kind, Id, _unitDb)
                If k_old IsNot Nothing Then PendingPdfUploads.Remove(Kind, Id, k_old.UnitDb)
            Catch ex As Exception
                GlobalErrorLog.Write("PdfSigningSession.UploadAsync.Pending", ex)
            End Try

            Dim stored As String = If(String.IsNullOrEmpty(resp.semnatura), semnatura, resp.semnatura)
            AdobeHostLogLine($"Document semnat încărcat: {DocType} {Id}, roluri «{stored}», sha {Left8(resp.sha256)}.")
            RaiseCompleted(New PdfSigningOutcome With {
                .Status = PdfSigningStatus.Uploaded,
                .Semnatura = If(stored, String.Empty),
                .NewSha = resp.sha256,
                .Message = $"Semnătura a fost salvată pe server ({If(String.IsNullOrEmpty(stored), "fără rol recunoscut", stored.Replace(",", ", "))})."})
        Catch ex As ApiException When ex.StatusCode.GetValueOrDefault() = 409
            GlobalErrorLog.Write("PdfSigningSession.UploadAsync", ex)
            Keep(bytes, precedent, semnatura, records, conflict:=True)
            RaiseCompleted(New PdfSigningOutcome With {
                .Status = PdfSigningStatus.Conflict,
                .Message = "Între timp altcineva a salvat pe server o altă versiune semnată a acestui document. " &
                           $"Semnătura dumneavoastră NU a fost încărcată; copia ei se păstrează în «{PendingPdfUploads.Root}». " &
                           "Se afișează versiunea de pe server."})
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.UploadAsync", ex)
            Keep(bytes, precedent, semnatura, records, conflict:=False)
            RaiseCompleted(New PdfSigningOutcome With {
                .Status = PdfSigningStatus.Queued,
                .Message = "Documentul semnat NU a putut fi încărcat pe server acum" &
                           If(TypeOf ex Is ApiException, $" ({ex.Message})", "") & ". " &
                           $"Copia semnată se păstrează în «{PendingPdfUploads.Root}» și se încarcă automat " &
                           "la următoarea deschidere a documentului sau la următoarea pornire."})
        End Try
    End Function

    Private Sub Keep(bytes As Byte(), precedent As String, semnatura As String,
                     records As List(Of PdfSignatureRecord), conflict As Boolean)
        Try
            Dim entry As New PendingPdfUpload With {
                .Kind = Kind, .Id = Id, .UnitDb = _unitDb, .ShaPrecedent = precedent, .Semnatura = If(semnatura, String.Empty),
                .CachePath = CachePath, .Created = DateTime.Now, .Conflict = conflict,
                .Semnaturi = If(records, New List(Of PdfSignatureRecord)())}
            PendingPdfUploads.Save(entry, bytes)
        Catch ex As Exception
            ' Already logged by Save. The operator still gets the message; the file on screen keeps
            ' the signature until the next open.
            GlobalErrorLog.Write("PdfSigningSession.Keep", ex)
        End Try
    End Sub

    Private Sub RaiseCompleted(outcome As PdfSigningOutcome)
        If _disposed Then Return
        RaiseEvent Completed(Me, outcome)
    End Sub

    Private Shared Function Left8(s As String) As String
        If String.IsNullOrEmpty(s) Then Return ""
        Return If(s.Length > 8, s.Substring(0, 8), s)
    End Function

    Private Shared Sub AdobeHostLogLine(line As String)
        AdobeHostLog.Write(line)
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Try
            _disposed = True
            If _watcher IsNot Nothing Then
                _watcher.EnableRaisingEvents = False
                RemoveHandler _watcher.Changed, AddressOf OnFileEvent
                RemoveHandler _watcher.Created, AddressOf OnFileEvent
                RemoveHandler _watcher.Renamed, AddressOf OnFileEvent
                _watcher.Dispose()
                _watcher = Nothing
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("PdfSigningSession.Dispose", ex)
        End Try
    End Sub

End Class
