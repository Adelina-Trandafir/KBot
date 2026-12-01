Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Controls

' RootNamespace = AvacontPush, so no Namespace block here.
Partial Public Class Form1

    ' Tolerance (seconds) to absorb filesystem mtime rounding when comparing.
    Private Const MtimeToleranceSeconds As Integer = 2

    Private _settings As PushSettings
    Private _tooltipNode As TreeNode

    ' Guards tvFiles.AfterCheck while we cascade a tick down to child nodes,
    ' so the programmatic child changes do not re-enter the handler.
    Private _suppressAfterCheck As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FileTree_MouseMove(p_sender As Object, p_e As MouseEventArgs) Handles tvFiles.MouseMove
        Dim node As TreeNode = tvFiles.HitTest(p_e.Location).Node
        If p_e.Button <> MouseButtons.None OrElse node Is Nothing OrElse String.IsNullOrWhiteSpace(node.ToolTipText) Then
            HideFileTooltip()
            Return
        End If
        If ReferenceEquals(node, _tooltipNode) Then Return
        _tooltipNode = node
        Dim content As New KBotToolTipContent With {.Text = node.ToolTipText.Replace("<", "<" & ChrW(&H200B))}
        fileTooltip.ShowAt(tvFiles, content, tvFiles.PointToScreen(p_e.Location))
    End Sub

    Private Sub HideFileTooltip() Handles tvFiles.MouseLeave, tvFiles.MouseDown, tvFiles.MouseWheel,
        tvFiles.KeyDown, tvFiles.AfterCollapse, tvFiles.AfterExpand, MyBase.Deactivate
        If _tooltipNode Is Nothing Then Return
        _tooltipNode = Nothing
        fileTooltip.HideNow()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            _settings = AppConfigStore.Load()

            If String.IsNullOrWhiteSpace(_settings.LocalRoot) Then
                ' Default: the PYTHON folder next to the app folder. The EXE is deployed to
                ' <repo>\_push\, so the parent is the repo root and PYTHON sits inside it.
                Dim baseDir = New DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar))
                Dim k_parent = If(baseDir.Parent IsNot Nothing, baseDir.Parent.FullName, baseDir.FullName)
                Dim k_python = Path.Combine(k_parent, "PYTHON")
                _settings.LocalRoot = If(Directory.Exists(k_python), k_python, k_parent)
            End If

            LoadSettingsToUi()
            lblStatus.Text = "Pregătit. " & SshAuth.Describe(_settings)
        Catch ex As Exception
            MessageBox.Show("Nu s-a putut încărca configurația: " & ex.Message,
                            "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error)
            _settings = New PushSettings()
            LoadSettingsToUi()
        End Try
    End Sub

    Private Sub LoadSettingsToUi()
        txtHost.Text = _settings.Host
        txtPort.Text = _settings.Port.ToString(CultureInfo.InvariantCulture)
        txtUser.Text = _settings.User
        txtPassword.Text = _settings.Password
        txtLocalRoot.Text = _settings.LocalRoot
        txtRemoteRoot.Text = _settings.RemoteRoot
        txtRemotePython.Text = _settings.RemotePython
        txtApiUrl.Text = _settings.ApiBaseUrl
        txtApiKey.Text = _settings.ApiKey
        cmbSchemaMode.SelectedIndex = 0   ' SAFE, the tool's own default
    End Sub

    ' Copies the editable UI fields back into _settings. Throws (Romanian) on bad input.
    Private Sub ApplyUiToSettings()
        Dim port As Integer
        If Not Integer.TryParse(txtPort.Text.Trim(), port) OrElse port <= 0 OrElse port > 65535 Then
            Throw New ApplicationException("Portul introdus nu este valid.")
        End If

        _settings.Host = txtHost.Text.Trim()
        _settings.Port = port
        _settings.User = txtUser.Text.Trim()
        _settings.Password = txtPassword.Text
        _settings.LocalRoot = txtLocalRoot.Text.Trim()
        _settings.RemoteRoot = txtRemoteRoot.Text.Trim().TrimEnd("/"c)
        _settings.RemotePython = txtRemotePython.Text.Trim()
        _settings.ApiBaseUrl = txtApiUrl.Text.Trim().TrimEnd("/"c)
        _settings.ApiKey = txtApiKey.Text.Trim()

        If _settings.Host = "" Then Throw New ApplicationException("Hostul nu poate fi gol.")
        If _settings.User = "" Then Throw New ApplicationException("Utilizatorul nu poate fi gol.")
        If _settings.RemoteRoot = "" Then Throw New ApplicationException("Rădăcina server nu poate fi goală.")
        If _settings.RemotePython = "" Then Throw New ApplicationException("Interpretorul Python de pe server nu poate fi gol.")
    End Sub

    Private Sub btnBrowseLocal_Click(sender As Object, e As EventArgs) Handles btnBrowseLocal.Click
        If Directory.Exists(txtLocalRoot.Text.Trim()) Then
            dlgFolder.SelectedPath = txtLocalRoot.Text.Trim()
        End If
        If dlgFolder.ShowDialog(Me) = DialogResult.OK Then
            txtLocalRoot.Text = dlgFolder.SelectedPath
        End If
    End Sub

    ' ---------------------------------------------------------------- SCAN

    Private Async Sub btnScan_Click(sender As Object, e As EventArgs) Handles btnScan.Click
        Try
            ApplyUiToSettings()

            If Not Directory.Exists(_settings.LocalRoot) Then
                MessageBox.Show("Folderul local nu există. Verificați rădăcina locală.",
                                "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            SetBusy(True, "Se scanează...")

            Dim results As List(Of FileCompareResult) = Nothing
            Dim observedFp As String = ""

            Await Task.Run(
                Sub()
                    Using log As New RunLogger()
                        Using svc As New SftpService(_settings, log)
                            svc.Connect()
                            observedFp = svc.ObservedFingerprint
                            results = CompareFiles(svc, log)
                        End Using
                    End Using
                End Sub)

            ' Pin the host key on first successful connect, then persist.
            If _settings.HostKeyFingerprint.Trim() = "" AndAlso observedFp <> "" Then
                _settings.HostKeyFingerprint = observedFp
            End If
            AppConfigStore.Save(_settings)

            PopulateTree(results)

            ' Use Where(...).Count() so this binds to the LINQ extension, not List.Count.
            Dim toSend = results.Where(Function(r) r.State <> FileState.Identical).Count()
            SetBusy(False, If(toSend = 0,
                              $"Scanare completă: {results.Count} fișiere, nimic nou sau modificat.",
                              $"Scanare completă: {results.Count} fișiere, {toSend} noi sau modificate."))
        Catch ex As Exception
            SetBusy(False, "Scanare eșuată.")
            MessageBox.Show(ex.Message, "Eroare la scanare", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Enumerates local files recursively, skips ignored ones, and compares each to the server.
    Private Function CompareFiles(svc As SftpService, log As RunLogger) As List(Of FileCompareResult)
        Dim list As New List(Of FileCompareResult)()
        Dim localRoot = _settings.LocalRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
        Dim remoteRoot = _settings.RemoteRoot.TrimEnd("/"c)

        ' .pushignore, read from the root of the tree being pushed. It sits
        ' next to the files it talks about, so it travels with them instead
        ' of living in the app's configuration.
        Dim ignoreFile = PushIgnore.Load(localRoot)
        If ignoreFile.Count > 0 Then
            log.Write($"{PushIgnore.FileName}: {ignoreFile.Count} reguli din {ignoreFile.SourcePath}")
        End If

        For Each localFile In Directory.EnumerateFiles(localRoot, "*", SearchOption.AllDirectories)
            Dim rel = localFile.Substring(localRoot.Length + 1)

            ' .pushignore has the last word: a "!" line there can put back a
            ' file the fixed JSON list would have skipped.
            Dim ruled = ignoreFile.Match(rel)
            If ruled.HasValue Then
                If ruled.Value Then Continue For
            ElseIf IsIgnored(rel, _settings.IgnorePatterns) Then
                Continue For
            End If

            ' An explicit !path in .pushignore includes runtime assets even when their extension is unchecked.
            Dim explicitlyIncluded As Boolean = ruled.HasValue AndAlso Not ruled.Value
            If Not explicitlyIncluded AndAlso Not IsIncludedExtension(rel, _settings.IncludeExtensions) Then Continue For

            Dim relRemote = rel.Replace("\"c, "/"c)
            Dim remotePath = remoteRoot & "/" & relRemote
            Dim localUtc = File.GetLastWriteTimeUtc(localFile)

            Dim remoteUtc As DateTime
            Dim existsRemote = svc.TryGetRemoteMtimeUtc(remotePath, remoteUtc)

            Dim state As FileState
            If Not existsRemote Then
                state = FileState.NewOnServer
            ElseIf localUtc > remoteUtc.AddSeconds(MtimeToleranceSeconds) Then
                state = FileState.Modified
            Else
                state = FileState.Identical
            End If

            list.Add(New FileCompareResult With {
                .RelativePath = relRemote,
                .LocalFullPath = localFile,
                .RemotePath = remotePath,
                .State = state,
                .LocalMtimeUtc = localUtc,
                .RemoteMtimeUtc = If(existsRemote, remoteUtc, DateTime.MinValue)
            })

            log.Write($"SCAN {StateText(state)}  {relRemote}")
        Next

        Return list.OrderBy(Function(r) r.RelativePath, StringComparer.OrdinalIgnoreCase).ToList()
    End Function

    ' True when any path segment equals a plain pattern, or the file matches a "*.ext" pattern.
    Private Shared Function IsIgnored(relativePath As String, patterns As List(Of String)) As Boolean
        If patterns Is Nothing Then Return False
        Dim rel = relativePath.Replace("\"c, "/"c)
        Dim segments = rel.Split("/"c)

        For Each pat In patterns
            Dim p = If(pat, "").Trim()
            If p = "" Then Continue For

            If p.StartsWith("*.", StringComparison.Ordinal) Then
                Dim ext = p.Substring(1) ' ".pyc"
                If rel.EndsWith(ext, StringComparison.OrdinalIgnoreCase) Then Return True
            Else
                For Each seg In segments
                    If String.Equals(seg, p, StringComparison.OrdinalIgnoreCase) Then Return True
                Next
            End If
        Next
        Return False
    End Function

    ' True when the file's extension is in the allow-list (compared without the dot).
    ' Files with no extension, or an extension not listed, are excluded.
    Private Shared Function IsIncludedExtension(relativePath As String, extensions As List(Of String)) As Boolean
        If extensions Is Nothing OrElse extensions.Count = 0 Then Return False
        Dim ext = Path.GetExtension(relativePath).TrimStart("."c)
        If ext = "" Then Return False

        For Each allowed In extensions
            Dim a = If(allowed, "").Trim().TrimStart("."c)
            If a <> "" AndAlso String.Equals(a, ext, StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function

    ' Builds the folder/file tree from the flat scan results. Leaf nodes carry the
    ' FileCompareResult in .Tag; folder nodes have no tag.
    Private Sub PopulateTree(p_results As List(Of FileCompareResult))
        _suppressAfterCheck = True
        HideFileTooltip()
        tvFiles.BeginUpdate()
        Try
            tvFiles.Nodes.Clear()
            ' Only what a push would send: identical files stay out of the tree.
            For Each r In p_results
                If r.State = FileState.Identical Then Continue For
                AddResultNode(r)
            Next
            ' Set each folder's initial check from its descendants (all checked -> checked).
            For Each root As TreeNode In tvFiles.Nodes
                UpdateFolderCheckState(root)
            Next
            tvFiles.ExpandAll()
            If tvFiles.Nodes.Count > 0 Then tvFiles.Nodes(0).EnsureVisible()
        Finally
            tvFiles.EndUpdate()
            _suppressAfterCheck = False
        End Try
    End Sub

    ' Walks the relative path, creating folder nodes as needed, then adds the file leaf.
    Private Sub AddResultNode(r As FileCompareResult)
        Dim parts = r.RelativePath.Split("/"c)
        Dim nodes = tvFiles.Nodes

        ' Every segment except the last is a folder.
        For i As Integer = 0 To parts.Length - 2
            nodes = FindOrAddFolder(nodes, parts(i)).Nodes
        Next

        Dim leaf As New TreeNode(FileNodeText(parts(parts.Length - 1), r.State)) With {
            .Tag = r,
            .ToolTipText = TooltipFor(r),
            .ForeColor = ColorFor(r.State),
            .Checked = (r.State <> FileState.Identical)
        }
        nodes.Add(leaf)
    End Sub

    ' Finds an existing folder node by name (folder nodes have no tag) or creates one.
    Private Shared Function FindOrAddFolder(nodes As TreeNodeCollection, name As String) As TreeNode
        For Each n As TreeNode In nodes
            If n.Tag Is Nothing AndAlso String.Equals(n.Text, name, StringComparison.Ordinal) Then
                Return n
            End If
        Next
        Dim folder As New TreeNode(name)
        nodes.Add(folder)
        Return folder
    End Function

    ' Bottom-up: a folder is checked only when every descendant leaf is checked.
    ' Returns whether the node (leaf or folder) is fully checked.
    Private Shared Function UpdateFolderCheckState(node As TreeNode) As Boolean
        If node.Nodes.Count = 0 Then Return node.Checked

        Dim allChecked = True
        For Each child As TreeNode In node.Nodes
            If Not UpdateFolderCheckState(child) Then allChecked = False
        Next
        node.Checked = allChecked
        Return allChecked
    End Function

    ' Cascade a tick/untick to every child node, per the requested behavior.
    Private Sub tvFiles_AfterCheck(sender As Object, e As TreeViewEventArgs) Handles tvFiles.AfterCheck
        If _suppressAfterCheck Then Return
        _suppressAfterCheck = True
        Try
            SetChildrenChecked(e.Node, e.Node.Checked)
        Finally
            _suppressAfterCheck = False
        End Try
    End Sub

    Private Shared Sub SetChildrenChecked(node As TreeNode, value As Boolean)
        For Each child As TreeNode In node.Nodes
            child.Checked = value
            SetChildrenChecked(child, value)
        Next
    End Sub

    ' Collects checked file leaves (those carrying a FileCompareResult) across the tree.
    Private Shared Sub CollectCheckedFiles(nodes As TreeNodeCollection, into As List(Of FileCompareResult))
        For Each n As TreeNode In nodes
            Dim r = TryCast(n.Tag, FileCompareResult)
            If r IsNot Nothing Then
                If n.Checked Then into.Add(r)
            Else
                CollectCheckedFiles(n.Nodes, into)
            End If
        Next
    End Sub

    Private Shared Function FileNodeText(fileName As String, state As FileState) As String
        Return $"{fileName}   [{StateText(state)}]"
    End Function

    Private Shared Function TooltipFor(r As FileCompareResult) As String
        Dim loc = r.LocalMtimeUtc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
        Dim srv = If(r.RemoteMtimeUtc = DateTime.MinValue, "-",
                     r.RemoteMtimeUtc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))
        Return $"Local (UTC): {loc}    Server (UTC): {srv}"
    End Function

    Private Shared Function ColorFor(state As FileState) As Color
        Select Case state
            Case FileState.NewOnServer : Return Color.Green
            Case FileState.Modified : Return Color.FromArgb(0, 0, 160)
            Case Else : Return Color.Gray
        End Select
    End Function

    Private Shared Function StateText(s As FileState) As String
        Select Case s
            Case FileState.NewOnServer : Return "NOU pe server"
            Case FileState.Modified : Return "MODIFICAT"
            Case Else : Return "IDENTIC"
        End Select
    End Function

    ' ---------------------------------------------------------------- PUSH

    Private Async Sub btnPush_Click(sender As Object, e As EventArgs) Handles btnPush.Click
        Try
            Dim files As New List(Of FileCompareResult)()
            CollectCheckedFiles(tvFiles.Nodes, files)
            If files.Count = 0 Then
                MessageBox.Show("Nu este bifat niciun fișier pentru trimitere.",
                                "Informație", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ApplyUiToSettings()
            AppConfigStore.Save(_settings)

            SetBusy(True, "Se trimit fișierele...")
            rtbOutput.Clear()
            pbProgress.Minimum = 0
            pbProgress.Value = 0
            pbProgress.Maximum = files.Count

            Dim restart = chkRestart.Checked

            Dim progress As New Progress(Of String)(Sub(msg) AppendOutput(msg))
            Dim progressCount As New Progress(Of Integer)(Sub(n) pbProgress.Value = Math.Min(n, pbProgress.Maximum))

            Dim failed As Integer = 0

            Await Task.Run(
                Sub()
                    Using log As New RunLogger()
                        Using svc As New SftpService(_settings, log)
                            svc.Connect()
                            Dim createdDirs As New HashSet(Of String)(StringComparer.Ordinal)
                            Dim done As Integer = 0

                            For Each f In files
                                Try
                                    svc.UploadFile(f.LocalFullPath, f.RemotePath, _settings.PreserveMTime, createdDirs)
                                    log.Write($"PUSH OK      {f.RelativePath}")
                                    DirectCast(progress, IProgress(Of String)).Report($"OK      {f.RelativePath}")
                                Catch ex As Exception
                                    failed += 1
                                    log.Write($"PUSH EROARE  {f.RelativePath} :: {ex.Message}")
                                    DirectCast(progress, IProgress(Of String)).Report($"EROARE  {f.RelativePath} — {ex.Message}")
                                End Try
                                done += 1
                                DirectCast(progressCount, IProgress(Of Integer)).Report(done)
                            Next
                        End Using

                        If restart Then
                            DirectCast(progress, IProgress(Of String)).Report("")
                            DirectCast(progress, IProgress(Of String)).Report("=== Repornire serviciu avacont ===")
                            RunRestart(progress, log)
                        End If
                    End Using
                End Sub)

            Dim summary = If(failed = 0,
                             $"Trimitere completă: {files.Count} fișiere, fără erori.",
                             $"Trimitere terminată cu {failed} erori din {files.Count} fișiere.")
            SetBusy(False, summary)
        Catch ex As Exception
            SetBusy(False, "Trimitere eșuată.")
            MessageBox.Show(ex.Message, "Eroare la trimitere", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Runs daemon-reload, restart, then journalctl. journalctl always runs so a
    ' failed restart is still visible. Runs on the worker thread; reports via IProgress.
    Private Sub RunRestart(progress As IProgress(Of String), log As RunLogger)
        Using ssh As New SshCommandService(_settings)
            ssh.Connect()

            ' Loop var is cmdText, not "command": VB resolves "command" to the built-in Command() function.
            For Each cmdText In New String() {"systemctl daemon-reload", "systemctl restart avacont"}
                Dim outText As String = "", errText As String = "", status As Integer = 0
                ssh.RunCommand(cmdText, status, outText, errText)
                log.Write($"CMD {cmdText} -> exit {status}")
                progress.Report($"$ {cmdText}   (exit {status})")
                If outText.Trim() <> "" Then progress.Report(outText.TrimEnd())
                If errText.Trim() <> "" Then progress.Report(errText.TrimEnd())
                If status <> 0 Then progress.Report($"AVERTISMENT: comanda a returnat codul {status}.")
            Next

            Dim jOut As String = "", jErr As String = "", jStatus As Integer = 0
            ssh.RunCommand("journalctl -u avacont -n 30 --no-pager", jStatus, jOut, jErr)
            log.Write($"CMD journalctl -> exit {jStatus}")
            progress.Report("")
            progress.Report("$ journalctl -u avacont -n 30 --no-pager")
            If jOut.Trim() <> "" Then progress.Report(jOut.TrimEnd())
            If jErr.Trim() <> "" Then progress.Report(jErr.TrimEnd())
        End Using
    End Sub

    ' -------------------------------------------------------- SCHEMA SYNC

    ' Reads the unit databases from the server. They cannot be worked out here:
    ' schema_sync gets its credentials from config.py, which is host-only and
    ' never travels with a push.
    Private Async Sub btnSchemaTargets_Click(sender As Object, e As EventArgs) Handles btnSchemaTargets.Click
        Try
            ApplyUiToSettings()
            AppConfigStore.Save(_settings)

            SetBusy(True, "Se citesc bazele de pe server...")
            rtbOutput.Clear()
            clbTargets.Items.Clear()

            Dim svc As New SchemaSyncService(_settings)
            Dim result = Await RunRemoteAsync(svc.ListCommand())

            If result.ExitStatus <> 0 Then
                SetBusy(False, "Citirea bazelor a eșuat.")
                MessageBox.Show($"Serverul a răspuns cu codul {result.ExitStatus}. Detaliile sunt în panoul de jos.",
                                "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim targets = SchemaSyncService.ParseTargets(result.StdOut)
            FillTargets(clbTargets, targets)

            If targets.Count = 0 Then
                SetBusy(False, "Serverul nu a raportat nicio bază de unitate.")
            Else
                SetBusy(False, $"{targets.Count} baze citite de pe server; cele care există sunt bifate. Debifați ce nu sincronizați.")
            End If
        Catch ex As Exception
            SetBusy(False, "Citirea bazelor a eșuat.")
            MessageBox.Show(ex.Message, "Eroare la citirea bazelor", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Fills a list with the databases the server reported and ticks every one that REALLY exists:
    ' the ones with no «nu există pe server» note. A name CAI claims and the server does not have
    ' is shown, unticked, and cannot be ticked (clbTargets_ItemCheck).
    Private Shared Sub FillTargets(list As CheckedListBox, targets As List(Of SchemaTarget))
        list.Items.Clear()
        For Each t In targets
            Dim index = list.Items.Add(t)
            list.SetItemChecked(index, t.Exists)
        Next
    End Sub

    ' Generates the statements and shows them. Executes nothing.
    Private Async Sub btnSchemaView_Click(sender As Object, e As EventArgs) Handles btnSchemaView.Click
        Try
            Dim names = CheckedTargetNames()
            If names.Count = 0 Then
                MessageBox.Show("Nu este bifată nicio bază.",
                                "Informație", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ApplyUiToSettings()
            AppConfigStore.Save(_settings)

            SetBusy(True, "Se generează diferențele... poate dura.")
            rtbOutput.Clear()

            Dim svc As New SchemaSyncService(_settings)
            Dim result = Await RunRemoteAsync(
                svc.SyncCommand(SelectedMode(), names, view:=True, allowDestructive:=False))

            SetBusy(False, If(result.ExitStatus = 0,
                              "Generare completă. Nu s-a executat nimic.",
                              $"Generarea s-a încheiat cu codul {result.ExitStatus}."))
        Catch ex As Exception
            SetBusy(False, "Generarea a eșuat.")
            MessageBox.Show(ex.Message, "Eroare la generare", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Executes. Two passes on purpose: the first runs without
    ' --allow-destructive, so the tool itself decides whether anything
    ' destructive is involved and refuses the WHOLE run if so (exit code 2,
    ' nothing executed). Only then is the operator asked, and only then does the
    ' second pass go out with the typed DA piped in. The gate is not removed -
    ' it is answered here instead of at a terminal the SSH channel does not have.
    Private Async Sub btnSchemaRun_Click(sender As Object, e As EventArgs) Handles btnSchemaRun.Click
        Try
            Dim names = CheckedTargetNames()
            If names.Count = 0 Then
                MessageBox.Show("Nu este bifată nicio bază.",
                                "Informație", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ApplyUiToSettings()
            AppConfigStore.Save(_settings)

            Dim mode = SelectedMode()
            If MessageBox.Show(
                    $"Se modifică structura pe: {String.Join(", ", names)}" & Environment.NewLine &
                    $"Mod: {mode}." & Environment.NewLine & Environment.NewLine &
                    "Continuați?",
                    "Confirmare sincronizare", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
                Return
            End If

            SetBusy(True, "Se sincronizează structura... poate dura.")
            rtbOutput.Clear()

            Dim svc As New SchemaSyncService(_settings)
            Dim first = Await RunRemoteAsync(
                svc.SyncCommand(mode, names, view:=False, allowDestructive:=False))

            If first.ExitStatus <> SchemaSyncService.ExitDestructiveRefused Then
                SetBusy(False, SchemaRunStatus(first.ExitStatus))
                Return
            End If

            SetBusy(False, "Refuzat: operații distructive. Nimic nu s-a executat.")
            If MessageBox.Show(
                    "Sincronizarea conține operații DISTRUCTIVE (ștergeri de coloane, indexuri sau chei). " &
                    "Nu s-a executat nimic; lista lor este în panoul de jos." & Environment.NewLine & Environment.NewLine &
                    "Le executați? DDL nu se poate anula.",
                    "Confirmare operații distructive", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
                SetBusy(False, "Anulat. Nimic nu s-a executat.")
                Return
            End If

            SetBusy(True, "Se execută, inclusiv operațiile distructive...")
            Dim second = Await RunRemoteAsync(
                svc.SyncCommand(mode, names, view:=False, allowDestructive:=True))
            SetBusy(False, SchemaRunStatus(second.ExitStatus))
        Catch ex As Exception
            SetBusy(False, "Sincronizarea a eșuat.")
            MessageBox.Show(ex.Message, "Eroare la sincronizare", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Runs one remote command on a worker thread, then mirrors the whole
    ' exchange into the output pane and the run log. Nothing arrives while the
    ' command runs: the channel hands over stdout and stderr only when it ends.
    ' displayText replaces the command in the pane and the log when it is long and unreadable
    ' (a one-time query travels as base64).
    Private Async Function RunRemoteAsync(commandText As String, Optional displayText As String = Nothing) As Task(Of SshResult)
        Dim result As SshResult = Nothing
        Dim shown As String = If(displayText, commandText)
        ' Created here, on the UI thread: Report() then runs AppendOutput on the UI thread, in order, line by line.
        Dim live As New Progress(Of String)(Sub(k_line) AppendOutput(k_line))
        Dim liveLine As Action(Of String) = Sub(k_line) DirectCast(live, IProgress(Of String)).Report(k_line)

        AppendOutput($"$ {shown}")
        Await Task.Run(
            Sub()
                Using log As New RunLogger()
                    Using ssh As New SshCommandService(_settings)
                        liveLine("Conectare la server...")
                        ssh.Connect()
                        log.Write("CMD " & shown)
                        liveLine("Conectat. Se execută (rezultatul apare pe măsură ce vine)...")
                        result = ssh.RunStreaming(commandText,
                            Sub(k_line)
                                log.Write(k_line)
                                liveLine(k_line)
                            End Sub)
                        log.Write($"-> exit {result.ExitStatus}")
                        liveLine($"(exit {result.ExitStatus})")
                        liveLine("")
                    End Using
                End Using
            End Sub)

        Return result
    End Function

    Private Function SelectedMode() As String
        Return If(cmbSchemaMode.SelectedItem Is Nothing, "SAFE", cmbSchemaMode.SelectedItem.ToString())
    End Function

    Private Function CheckedTargetNames() As List(Of String)
        Return CheckedNames(clbTargets)
    End Function

    Private Shared Function CheckedNames(list As CheckedListBox) As List(Of String)
        Dim names As New List(Of String)()
        For Each item In list.CheckedItems
            Dim t = TryCast(item, SchemaTarget)
            If t IsNot Nothing AndAlso t.Exists Then names.Add(t.Name)
        Next
        Return names
    End Function

    ' A database CAI lists but the server does not have cannot be a target:
    ' the tick is refused here rather than sent out to fail on the server.
    ' CheckedListBox has no per-item disabled state, so this is what "disabled"
    ' means for those rows - the text already says why.
    Private Sub clbTargets_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles clbTargets.ItemCheck, clbOnceTargets.ItemCheck
        If e.NewValue <> CheckState.Checked Then Return

        Dim t = TryCast(DirectCast(sender, CheckedListBox).Items(e.Index), SchemaTarget)
        If t Is Nothing OrElse t.Exists Then Return

        e.NewValue = CheckState.Unchecked
        lblStatus.Text = $"«{t.Name}» este trecută în CAI, dar nu există pe server."
    End Sub

    ' The tool's exit codes, in the operator's words. 2 and 3 are refusals, not
    ' failures: in both cases nothing at all was executed.
    Private Shared Function SchemaRunStatus(exitStatus As Integer) As String
        Select Case exitStatus
            Case 0
                Return "Sincronizare completă."
            Case SchemaSyncService.ExitDestructiveRefused
                Return "Refuzat: operații distructive. Nimic nu s-a executat."
            Case 3
                Return "Anulat. Nimic nu s-a executat."
            Case Else
                Return $"Sincronizarea s-a încheiat cu codul {exitStatus}. Citiți panoul de jos."
        End Select
    End Function

    ' ------------------------------------------------------ ONE-TIME QUERIES

    ' Fills the box from a .sql file (UTF-8). The name is only suggested, from the file name, and
    ' only when it is still empty: the name is the query's identity together with its text.
    Private Sub btnOnceLoad_Click(sender As Object, e As EventArgs) Handles btnOnceLoad.Click
        Try
            If dlgOnceFile.ShowDialog(Me) <> DialogResult.OK Then Return
            txtOnceSql.Text = File.ReadAllText(dlgOnceFile.FileName, System.Text.Encoding.UTF8)
            If txtOnceName.Text.Trim() = "" Then
                txtOnceName.Text = Path.GetFileNameWithoutExtension(dlgOnceFile.FileName)
            End If
            lblStatus.Text = $"Încărcat: {Path.GetFileName(dlgOnceFile.FileName)}."
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Eroare la citirea fișierului", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Reads the databases from the server (same listing as the schema tab) and ticks every one that
    ' really exists.
    Private Async Sub btnOnceTargets_Click(sender As Object, e As EventArgs) Handles btnOnceTargets.Click
        Try
            ApplyUiToSettings()
            AppConfigStore.Save(_settings)

            SetBusy(True, "Se citesc bazele de pe server...")
            rtbOutput.Clear()
            clbOnceTargets.Items.Clear()

            Dim result = Await RunRemoteAsync(New SchemaSyncService(_settings).ListCommand())
            If result.ExitStatus <> 0 Then
                SetBusy(False, "Citirea bazelor a eșuat.")
                MessageBox.Show($"Serverul a răspuns cu codul {result.ExitStatus}. Detaliile sunt în panoul de jos.",
                                "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim targets = SchemaSyncService.ParseTargets(result.StdOut)
            FillTargets(clbOnceTargets, targets)
            SetBusy(False, If(targets.Count = 0,
                              "Serverul nu a raportat nicio bază de unitate.",
                              $"{targets.Count} baze citite; cele care există sunt bifate. AVACONT_SURSA se rulează mereu, prima."))
        Catch ex As Exception
            SetBusy(False, "Citirea bazelor a eșuat.")
            MessageBox.Show(ex.Message, "Eroare la citirea bazelor", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Shows, per database, whether the query is still to run. Writes nothing.
    Private Async Sub btnOnceView_Click(sender As Object, e As EventArgs) Handles btnOnceView.Click
        Await RunOneTimeAsync(view:=True)
    End Sub

    ' Executes on AVACONT_SURSA and on every unit of CAI, after a confirmation.
    Private Async Sub btnOnceRun_Click(sender As Object, e As EventArgs) Handles btnOnceRun.Click
        Await RunOneTimeAsync(view:=False)
    End Sub

    ' What every database's ledger already holds.
    Private Async Sub btnOnceStatus_Click(sender As Object, e As EventArgs) Handles btnOnceStatus.Click
        Try
            ApplyUiToSettings()
            AppConfigStore.Save(_settings)

            SetBusy(True, "Se citește registrul interogărilor...")
            rtbOutput.Clear()

            Dim result = Await RunRemoteAsync(New OneTimeService(_settings).StatusCommand())
            SetBusy(False, If(result.ExitStatus = 0, "Registrul a fost citit.",
                              $"Citirea s-a încheiat cu codul {result.ExitStatus}. Citiți panoul de jos."))
        Catch ex As Exception
            SetBusy(False, "Citirea registrului a eșuat.")
            MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Function RunOneTimeAsync(view As Boolean) As Task
        Try
            Dim name = txtOnceName.Text.Trim()
            Dim units = CheckedNames(clbOnceTargets)
            Dim problem = OneTimeService.CheckName(name)
            If problem = "" Then problem = OneTimeService.CheckSize(txtOnceSql.Text)
            If problem = "" AndAlso units.Count = 0 Then problem = "Citiți bazele și bifați cel puțin una."
            If problem <> "" Then
                MessageBox.Show(problem, "Informație", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ApplyUiToSettings()
            AppConfigStore.Save(_settings)

            If Not view Then
                If MessageBox.Show(
                        $"Interogarea «{name}» se rulează pe AVACONT_SURSA și pe {units.Count} unități: {String.Join(", ", units)}." & Environment.NewLine &
                        "O bază care a rulat deja textul exact este sărită; modificările nu se pot anula." & Environment.NewLine & Environment.NewLine &
                        "Ați făcut întâi «Vezi (nu execută)»? Continuați?",
                        "Confirmare interogare unică", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
                    Return
                End If
            End If

            SetBusy(True, If(view, "Se verifică bazele...", "Se rulează pe toate bazele... poate dura."))
            rtbOutput.Clear()

            Dim svc As New OneTimeService(_settings)
            Dim result = Await RunRemoteAsync(svc.RunCommand(name, txtOnceSql.Text, view, units),
                                              OneTimeService.Describe(name, view))
            SetBusy(False, OneTimeStatus(result.ExitStatus, view))
        Catch ex As Exception
            SetBusy(False, "Interogarea unică a eșuat.")
            MessageBox.Show(ex.Message, "Eroare la interogarea unică", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    ' The runner's exit codes, in the operator's words. 2 is a refusal, not a failure: nothing at
    ' all was executed.
    Private Shared Function OneTimeStatus(exitStatus As Integer, view As Boolean) As String
        Select Case exitStatus
            Case 0
                Return If(view, "Verificare completă. Nu s-a executat nimic.", "Interogare unică încheiată.")
            Case OneTimeService.ExitRefused
                Return "Refuzat. Nimic nu s-a executat. Citiți panoul de jos."
            Case OneTimeService.ExitFailed
                Return "Terminat cu erori pe unele baze (nemarcate). Citiți panoul de jos."
            Case Else
                Return $"Interogarea s-a încheiat cu codul {exitStatus}. Citiți panoul de jos."
        End Select
    End Function

    ' ------------------------------------------------------------- USERS

    ' Reads the operator list (AVACONT_COMUN) through the admin API, with the
    ' live failed-login state of each one from the running server.
    Private Async Sub btnUsersLoad_Click(sender As Object, e As EventArgs) Handles btnUsersLoad.Click
        Try
            ApplyUiToSettings()
            AppConfigStore.Save(_settings)

            SetBusy(True, "Se citesc utilizatorii...")
            Await EnsureApiKeyAsync()
            Await LoadUsersAsync()
        Catch ex As Exception
            SetBusy(False, "Citirea utilizatorilor a eșuat.")
            MessageBox.Show(ex.Message, "Eroare la citirea utilizatorilor", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Clears the failed-login counters (and lockout) of every selected user.
    ' A user on several units appears on several rows but is reset once.
    Private Async Sub btnLoginReset_Click(sender As Object, e As EventArgs) Handles btnLoginReset.Click
        Try
            Dim names = SelectedUserNames()
            If names.Count = 0 Then
                MessageBox.Show("Selectați cel puțin un utilizator.",
                                "Informație", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            If MessageBox.Show(
                    "Se resetează încercările de login pentru:" & Environment.NewLine &
                    String.Join(Environment.NewLine, names) & Environment.NewLine & Environment.NewLine &
                    "Continuați?",
                    "Confirmare resetare", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
                Return
            End If

            ApplyUiToSettings()
            AppConfigStore.Save(_settings)

            SetBusy(True, "Se resetează încercările de login...")
            Await EnsureApiKeyAsync()

            Dim api As New AdminApiService(_settings)
            Using log As New RunLogger()
                For Each un In names
                    Dim cleared = Await api.ResetLoginAsync(un)
                    log.Write($"LOGIN_RESET {un} -> {cleared}")
                    AppendOutput($"Resetat: {un}  ({cleared} contoare șterse)")
                Next
            End Using

            Await LoadUsersAsync()
            SetBusy(False, $"Încercări de login resetate pentru {names.Count} utilizatori.")
        Catch ex As Exception
            SetBusy(False, "Resetarea a eșuat.")
            MessageBox.Show(ex.Message, "Eroare la resetare", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Function LoadUsersAsync() As Task
        Dim users = Await New AdminApiService(_settings).GetUsersAsync()

        dgvUsers.Rows.Clear()
        For Each u In users
            Dim blocked = If(u.Blocked > 0, $"da ({CInt(Math.Ceiling(u.Blocked / 60.0))} min)", "")
            Dim i = dgvUsers.Rows.Add(u.Un, u.Dc, u.NumeUnitate, u.Rol, u.LastSs,
                                      If(u.Fails > 0, u.Fails.ToString(CultureInfo.InvariantCulture), ""),
                                      blocked)
            If u.Blocked > 0 Then dgvUsers.Rows(i).DefaultCellStyle.ForeColor = Color.Firebrick
        Next

        Dim blockedCount = users.Where(Function(u) u.Blocked > 0).Select(Function(u) u.Un).Distinct().Count()
        SetBusy(False, $"{users.Count} rânduri citite, {blockedCount} utilizatori blocați.")
    End Function

    ' The key is never saved. When the box is empty it is read once over SSH
    ' from the server's config.py and kept in the box for this session only.
    ' The output goes straight into the box: never to the log or the pane.
    Private Async Function EnsureApiKeyAsync() As Task
        If _settings.ApiKey <> "" Then Return

        Dim cmdText = AdminApiService.ReadKeyCommand(_settings)
        Dim result As SshResult = Nothing
        Await Task.Run(
            Sub()
                Using ssh As New SshCommandService(_settings)
                    ssh.Connect()
                    result = ssh.Run(cmdText)
                End Using
            End Sub)

        Dim key = result.StdOut.Trim()
        If result.ExitStatus <> 0 OrElse key = "" Then
            Throw New ApplicationException("Cheia API nu a putut fi citită de pe server. Introduceți-o manual.")
        End If
        _settings.ApiKey = key
        txtApiKey.Text = key
    End Function

    Private Function SelectedUserNames() As List(Of String)
        Dim names As New List(Of String)()
        For Each row As DataGridViewRow In dgvUsers.SelectedRows
            Dim un = Convert.ToString(row.Cells(colUn.Index).Value, CultureInfo.InvariantCulture).Trim()
            If un <> "" AndAlso Not names.Contains(un, StringComparer.OrdinalIgnoreCase) Then names.Add(un)
        Next
        names.Sort(StringComparer.OrdinalIgnoreCase)
        Return names
    End Function

    ' ---------------------------------------------------------------- UI helpers

    Private Sub AppendOutput(msg As String)
        rtbOutput.AppendText(msg & Environment.NewLine)
        rtbOutput.SelectionStart = rtbOutput.TextLength
        rtbOutput.ScrollToCaret()
    End Sub

    Private Sub SetBusy(busy As Boolean, status As String)
        btnScan.Enabled = Not busy
        btnPush.Enabled = Not busy
        btnBrowseLocal.Enabled = Not busy
        btnSchemaTargets.Enabled = Not busy
        btnSchemaView.Enabled = Not busy
        btnSchemaRun.Enabled = Not busy
        cmbSchemaMode.Enabled = Not busy
        clbTargets.Enabled = Not busy
        btnOnceTargets.Enabled = Not busy
        clbOnceTargets.Enabled = Not busy
        btnOnceLoad.Enabled = Not busy
        btnOnceStatus.Enabled = Not busy
        btnOnceView.Enabled = Not busy
        btnOnceRun.Enabled = Not busy
        txtOnceName.Enabled = Not busy
        txtOnceSql.Enabled = Not busy
        btnUsersLoad.Enabled = Not busy
        btnLoginReset.Enabled = Not busy
        lblStatus.Text = status
        Me.UseWaitCursor = busy
    End Sub

    Private Sub tlpRoot_Paint(sender As Object, e As PaintEventArgs) Handles tlpRoot.Paint

    End Sub
End Class
