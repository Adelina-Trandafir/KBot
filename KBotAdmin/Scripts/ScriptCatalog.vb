Option Strict On
Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text.RegularExpressions

''' <summary>
''' One PowerShell script of the repository that the «Scripturi» page can start. The rows of the switch list are the keys of
''' <see cref="Flags"/>: a script has a switch when it has the key, and a ticked switch adds that key's arguments to the call.
''' </summary>
Public NotInheritable Class ScriptDef

    Public Sub New(k_group As String, k_title As String, k_relPath As String, k_fixedArgs As String(), k_description As String,
                   k_flags As IDictionary(Of String, String()), k_takesNotes As Boolean, k_detached As Boolean)
        Group = k_group
        Title = k_title
        RelPath = k_relPath
        FixedArgs = k_fixedArgs
        Description = k_description
        Flags = k_flags
        TakesNotes = k_takesNotes
        Detached = k_detached
    End Sub

    ''' <summary>The band of the list the script is under: <see cref="ScriptCatalog.GroupPush"/> or <see cref="ScriptCatalog.GroupPublish"/>.</summary>
    Public ReadOnly Property Group As String

    ''' <summary>Stable id of the row, used to keep its ticked switches in the settings (the file plus its fixed arguments, so the publish-tray rows differ).</summary>
    Public ReadOnly Property Key As String
        Get
            Return RelPath & " " & String.Join(" ", FixedArgs)
        End Get
    End Property

    ''' <summary>What the page shows in the first column (the file name, plus the fixed argument when one file has several rows).</summary>
    Public ReadOnly Property Title As String

    ''' <summary>Path of the script from the repository root.</summary>
    Public ReadOnly Property RelPath As String

    ''' <summary>Arguments the script always gets (e.g. <c>-Action Stop</c> of publish-tray).</summary>
    Public ReadOnly Property FixedArgs As String()

    Public ReadOnly Property Description As String

    ''' <summary>Switch key -> arguments added when it is ticked. Order of the dictionary = order on the command line and in the switch list.</summary>
    Public ReadOnly Property Flags As IDictionary(Of String, String())

    ''' <summary>The script has a <c>-Notes</c> parameter (the text box under the switch list).</summary>
    Public ReadOnly Property TakesNotes As Boolean

    ''' <summary>
    ''' The script replaces the running KBotAdmin (publish-admin.ps1 deletes and rewrites <c>_Admin</c>, where this program runs from): it is
    ''' started detached, waits for this program to end, and only then runs.
    ''' </summary>
    Public ReadOnly Property Detached As Boolean

End Class

''' <summary>The scripts the «Scripturi» page offers, and how a call to one is built and started.</summary>
Public NotInheritable Class ScriptCatalog

    Public Const GroupPush As String = "Push - trimit pe server"
    Public Const GroupPublish As String = "Publish - construiesc local"

    Public Const FlagMandatory As String = "mandatory"
    Public Const FlagForce As String = "force"
    Public Const FlagSkipBuild As String = "skipbuild"
    Public Const FlagSkipUpload As String = "skipupload"
    Public Const FlagAccess As String = "access"
    Public Const FlagNoAccess As String = "noaccess"
    Public Const FlagSign As String = "sign"
    Public Const FlagNoSign As String = "nosign"
    Public Const FlagDryRun As String = "dryrun"
    Public Const FlagBaseline As String = "baseline"
    Public Const FlagRestart As String = "restart"
    Public Const FlagNoRestart As String = "norestart"
    Public Const FlagForget As String = "forget"
    Public Const FlagRelease As String = "release"
    Public Const FlagDebug As String = "debug"
    Public Const FlagClean As String = "clean"
    Public Const FlagBumpMajor As String = "bumpmajor"
    Public Const FlagBumpMinor As String = "bumpminor"
    Public Const FlagBumpBuild As String = "bumpbuild"
    Public Const FlagBumpRevision As String = "bumprevision"
    Public Const FlagNoNotes As String = "nonotes"
    Public Const FlagKBotMigrator As String = "kbotmigrator"
    Public Const FlagAvcMigrator As String = "avcmigrator"
    Public Const FlagTray As String = "tray"
    Public Const FlagNoInstaller As String = "noinstaller"
    Public Const FlagRun As String = "run"

    Private Shared ReadOnly FlagHelp As New Dictionary(Of String, String)(StringComparer.Ordinal) From {
        {FlagMandatory, "Toți clienții de acest fel sub versiunea trimisă sunt obligați să se actualizeze (fără «Mai târziu»)."},
        {FlagForce, "Scrie peste fără întrebare dacă serverul are deja versiunea aceasta sau una mai nouă."},
        {FlagSkipBuild, "Nu construiește nimic; trimite cel mai nou zip din artifacts."},
        {FlagSkipUpload, "Nu urcă pachetul din nou; copia lui de pe server trebuie să fie deja acolo."},
        {FlagAccess, "Pachetul pentru clienții care folosesc și aplicația Access. Dacă nu bifați nici linia aceasta, nici pe cea fără Access, scriptul întreabă."},
        {FlagNoAccess, "Pachetul pentru clienții fără aplicația Access. Dacă nu bifați nici linia aceasta, nici pe cea cu Access, scriptul întreabă."},
        {FlagSign, "Semnează executabilele. Dacă nu bifați nici linia aceasta, nici pe cea fără semnare, scriptul întreabă."},
        {FlagNoSign, "Nu semnează nimic; jetonul de semnare nu e cerut. Dacă nu bifați nici linia aceasta, nici pe cea cu semnare, scriptul întreabă."},
        {FlagDryRun, "Arată ce s-ar trimite, fără să trimită nimic."},
        {FlagBaseline, "Notează starea de acum ca fiind deja pe server, fără să trimită nimic. Se folosește o dată, înaintea primei trimiteri."},
        {FlagRestart, "Repornește serviciul chiar dacă nu s-a schimbat niciun .py."},
        {FlagNoRestart, "Nu repornește niciodată serviciul."},
        {FlagForget, "Șterge starea ținută minte; următoarea rulare consideră toate fișierele."},
        {FlagRelease, "Configurația Release (altfel scriptul folosește Debug)."},
        {FlagDebug, "Configurația Debug (altfel scriptul folosește Release)."},
        {FlagClean, "Golește folderul de ieșire înainte de publicare."},
        {FlagBumpMajor, "Crește prima parte a versiunii (Major) înainte de construire. Doar una dintre cele patru se poate bifa; dacă nu bifați nimic, versiunea rămâne cum e și scriptul nu mai întreabă."},
        {FlagBumpMinor, "Crește a doua parte a versiunii (Minor; după 9 trece în Major). Doar una dintre cele patru se poate bifa."},
        {FlagBumpBuild, "Crește a treia parte a versiunii (Build; după 99 trece în Minor). Doar una dintre cele patru se poate bifa."},
        {FlagBumpRevision, "Crește ultima parte a versiunii (Revision; după 9 trece în Build). Doar una dintre cele patru se poate bifa."},
        {FlagNoNotes, "Acceptă o versiune fără NOUTATI: nu cere și nu așteaptă textul, deci nu mai întreabă. Ce e deja scris în NOUTATI.md se trimite oricum."},
        {FlagKBotMigrator, "Pune KBot.Migrator în pachet (în Migrare\). Nebifat, nu intră, nici în pachetul cu Access. Cere pachetul cu Access."},
        {FlagAvcMigrator, "Pune AVC.Migrator în pachet (în AvcMigrator\). Nebifat, nu intră. Cere pachetul cu Access."},
        {FlagTray, "Pune iconița de lângă ceas (KBot.Tray) în pachet. Nebifat, nu intră. La instalare are bifa ei, nebifată; pornește doar pe calculatoarele unde a fost bifată. Cu semnare: încă o confirmare."},
        {FlagRun, "Pornește programul publicat imediat după ce publicarea s-a terminat cu bine."},
        {FlagNoInstaller, "Nu construiește programul de instalare al tray-ului (KBot_Tray_Setup_*.exe) pentru semnatarii noi; nebifat, îl construiește (cu semnare: încă 2 confirmări)."}}

    ''' <summary>Groups where ticking one clears the others (the values of one parameter, or opposites): at most one of a group is ticked.</summary>
    Public Shared ReadOnly Exclusive As String()() = {
        New String() {FlagAccess, FlagNoAccess}, New String() {FlagSign, FlagNoSign}, New String() {FlagRestart, FlagNoRestart}, New String() {FlagRelease, FlagDebug},
        New String() {FlagBumpMajor, FlagBumpMinor, FlagBumpBuild, FlagBumpRevision}}

    ''' <summary>The four version parts, in the order of the script's <c>-Bump</c> value and of the version number.</summary>
    Public Shared ReadOnly BumpFlags As String() = {FlagBumpMajor, FlagBumpMinor, FlagBumpBuild, FlagBumpRevision}

    ''' <summary>
    ''' What an UNTICKED switch passes. A script left to itself asks on the console: an unticked migrator must say <c>No</c> (the
    ''' default <c>Auto</c> would still put KBot.Migrator into the Access package).
    ''' </summary>
    Private Shared ReadOnly OffArguments As New Dictionary(Of String, String())(StringComparer.Ordinal) From {
        {FlagKBotMigrator, New String() {"-KBotMigrator", "No"}},
        {FlagAvcMigrator, New String() {"-AvcMigrator", "No"}},
        {FlagTray, New String() {"-Tray", "No"}}}

    ''' <summary>The script has a version bump (its four <c>Bump*</c> switches).</summary>
    Public Shared Function HasBump(k_def As ScriptDef) As Boolean
        Return k_def.Flags.ContainsKey(FlagBumpMajor)
    End Function

    Private Shared ReadOnly ParameterName As New Regex("^-[A-Za-z]+$", RegexOptions.CultureInvariant)

    ''' <summary>What a switch does, in plain words (the last column of the switch list).</summary>
    Public Shared Function FlagDescription(k_key As String) As String
        Dim k_text As String = Nothing
        If Not FlagHelp.TryGetValue(k_key, k_text) Then Throw New ArgumentException("Switch necunoscut: " & k_key, NameOf(k_key))
        Return k_text
    End Function

    Private Shared Function Flags(ParamArray k_pairs As Object()) As IDictionary(Of String, String())
        Dim k_result As New Dictionary(Of String, String())(StringComparer.Ordinal)
        For k_i As Integer = 0 To k_pairs.Length - 1 Step 2
            k_result(CStr(k_pairs(k_i))) = DirectCast(k_pairs(k_i + 1), String())
        Next
        Return k_result
    End Function

    Private Shared Function Script(k_group As String, k_title As String, k_relPath As String, k_description As String,
                                   k_flags As IDictionary(Of String, String()), k_takesNotes As Boolean) As ScriptDef
        Return New ScriptDef(k_group, k_title, k_relPath, Array.Empty(Of String)(), k_description, k_flags, k_takesNotes, False)
    End Function

    ''' <summary>The scripts, pushes first, then the publishes.</summary>
    Public Shared Function All() As IReadOnlyList(Of ScriptDef)
        Dim k_audience As String() = {"-Audience", "Access"}
        Dim k_noAudience As String() = {"-Audience", "NonAccess"}
        Dim k_tray As String = "Construiește KBot.Tray și îl pornește / oprește pentru probe; nu face parte din livrare."
        Dim k_trayFlags As IDictionary(Of String, String()) = Flags(FlagRelease, {"-Configuration", "Release"})
        Return New List(Of ScriptDef) From {
            Script(GroupPush, "push-update.ps1", "push-update.ps1",
                   "Construiește pachetul Release (publicare, semnare, zip) și îl pune pe server ca actualizare K-BOT. Versiunea nu se mărește decât dacă bifați o parte; pentru cine e pachetul și semnarea, dacă nu le bifați, scriptul întreabă (la fel parola sftp).",
                   Flags(FlagMandatory, {"-Mandatory"}, FlagForce, {"-Force"}, FlagSkipBuild, {"-SkipBuild"},
                         FlagBumpMajor, {"-Bump", "Major"}, FlagBumpMinor, {"-Bump", "Minor"}, FlagBumpBuild, {"-Bump", "Build"}, FlagBumpRevision, {"-Bump", "Revision"},
                         FlagAccess, k_audience, FlagNoAccess, k_noAudience, FlagKBotMigrator, {"-KBotMigrator", "Yes"}, FlagAvcMigrator, {"-AvcMigrator", "Yes"}, FlagTray, {"-Tray", "Yes"},
                         FlagSign, {"-Sign", "Yes"}, FlagNoSign, {"-Sign", "No"}, FlagNoNotes, {"-ReleaseNotes", "Skip"}), True),
            Script(GroupPush, "push-last-zip.ps1", "push-last-zip.ps1",
                   "Pune pe server cel mai nou zip din artifacts\, fără să construiască nimic. Versiunea e FileVersion-ul de acum al lui KBot.App.",
                   Flags(FlagMandatory, {"-Mandatory"}, FlagForce, {"-Force"}), True),
            Script(GroupPush, "rollback-update.ps1", "rollback-update.ps1",
                   "Readuce o versiune mai veche ca actualizare pe server (clienții care s-au actualizat deja rămân pe versiunea nouă).",
                   Flags(FlagForce, {"-Force"}, FlagSkipUpload, {"-SkipUpload"}, FlagAccess, k_audience, FlagNoAccess, k_noAudience), True),
            Script(GroupPush, "push-tray.ps1", "push-tray.ps1",
                   "Doar tray-ul (ediția pentru cei care doar semnează): îl construiește, semnează DOAR KBot.Tray.exe și îl pune pe server ca pachet propriu, cu versiune proprie (FileVersion din KBot.Tray.vbproj). Nu atinge actualizarea K-BOT și nu pune în pachet niciun alt program. Construiește și programul de instalare pentru semnatarii noi (artifacts\KBot_Tray_Setup_*.exe, care NU se urcă pe server). Versiunea nu se mărește decât dacă bifați o parte; semnarea, dacă nu o bifați, scriptul întreabă (la fel parola sftp). Textul din casetă se păstrează în tray.json.",
                   Flags(FlagForce, {"-Force"},
                         FlagBumpMajor, {"-Bump", "Major"}, FlagBumpMinor, {"-Bump", "Minor"}, FlagBumpBuild, {"-Bump", "Build"}, FlagBumpRevision, {"-Bump", "Revision"},
                         FlagSign, {"-Sign", "Yes"}, FlagNoSign, {"-Sign", "No"}, FlagNoInstaller, {"-Installer", "No"}), True),
            Script(GroupPush, "Push-Changed.ps1 (PYTHON)", "tools\Push-Changed.ps1",
                   "Blocat în KBOTADMIN: folosiți pagina Publicare, care gestionează modul debugging fără Git, evidența fișierelor și finalizarea Git pe server.",
                   Flags(FlagDryRun, {"-DryRun"}, FlagBaseline, {"-Baseline"}, FlagRestart, {"-Restart"}, FlagNoRestart, {"-NoRestart"}, FlagForget, {"-Forget"}), False),
            Script(GroupPublish, "publish-release.ps1", "publish-release.ps1",
                   "Construiește pachetul Release (zip, setup, driver) în artifacts\, fără să-l trimită pe server. Versiunea nu se mărește decât dacă bifați o parte; pentru cine e pachetul și semnarea, dacă nu le bifați, scriptul întreabă.",
                   Flags(FlagBumpMajor, {"-Bump", "Major"}, FlagBumpMinor, {"-Bump", "Minor"}, FlagBumpBuild, {"-Bump", "Build"}, FlagBumpRevision, {"-Bump", "Revision"},
                         FlagAccess, k_audience, FlagNoAccess, k_noAudience, FlagKBotMigrator, {"-KBotMigrator", "Yes"}, FlagAvcMigrator, {"-AvcMigrator", "Yes"}, FlagTray, {"-Tray", "Yes"},
                         FlagSign, {"-Sign", "Yes"}, FlagNoSign, {"-Sign", "No"}, FlagNoNotes, {"-ReleaseNotes", "Skip"}), False),
            Script(GroupPublish, "publish-debug.ps1", "publish-debug.ps1",
                   "Publică KBot.App în Debug și face un zip de copiat pe alt calculator.",
                   Flags(), False),
            New ScriptDef(GroupPublish, "publish-tray.ps1 (Run)", "publish-tray.ps1", {"-Action", "Run"}, "Oprește tray-ul, îl publică și îl pornește. " & k_tray, k_trayFlags, False, False),
            New ScriptDef(GroupPublish, "publish-tray.ps1 (Publish)", "publish-tray.ps1", {"-Action", "Publish"}, "Oprește tray-ul și îl publică, fără să-l pornească.", k_trayFlags, False, False),
            New ScriptDef(GroupPublish, "publish-tray.ps1 (Start)", "publish-tray.ps1", {"-Action", "Start"}, "Pornește tray-ul deja publicat, fără să publice.", k_trayFlags, False, False),
            New ScriptDef(GroupPublish, "publish-tray.ps1 (Stop)", "publish-tray.ps1", {"-Action", "Stop"}, "Oprește tray-ul care rulează.", Flags(), False, False),
            Script(GroupPublish, "publish-vrc-migrator.ps1", "publish-vrc-migrator.ps1",
                   "Publică VRC.Migrator și ADE.Migrator în folderul _VrcMigrator (Release; «Debug» schimbă configurația, «Clean» golește folderul întâi).",
                   Flags(FlagDebug, {"-Configuration", "Debug"}, FlagClean, {"-Clean"}), False),
            Script(GroupPublish, "publish-avc-migrator.ps1", "publish-avc-migrator.ps1",
                   "Publică DOAR AVC.Migrator ca UN singur AVC.Migrator.exe mic în folderul _AvcMigrator, de copiat și instalat de mână pe calculatorul utilizatorului (Release; «-Configuration Debug» schimbă configurația, «-Clean» golește întâi). Setările și jurnalele din folder se păstrează. Semnarea, dacă nu o bifați, scriptul întreabă.",
                   Flags(FlagDebug, {"-Configuration", "Debug"}, FlagClean, {"-Clean"}, FlagSign, {"-Sign", "Yes"}, FlagNoSign, {"-Sign", "No"}, FlagRun, {"-Run"}), False),
            New ScriptDef(GroupPublish, "publish-admin.ps1", "publish-admin.ps1", Array.Empty(Of String)(),
                          "Publică KBotAdmin în _Admin. Fiind chiar acest program, el se închide, scriptul pornește după aceea, iar la final KBotAdmin pornește singur din nou din _Admin\KBotAdmin.exe.",
                          Flags(), False, True)}
    End Function

    ''' <summary>The switch as it is typed (<c>-Audience Access</c>): the arguments the switch adds to the call.</summary>
    Public Shared Function SwitchText(k_def As ScriptDef, k_key As String) As String
        Return String.Join(" ", k_def.Flags(k_key))
    End Function

    ''' <summary>The folder with KBot.sln above this program (the scripts live there). Empty when there is none.</summary>
    Public Shared Function FindRepoRoot() As String
        Dim k_dir As DirectoryInfo = New DirectoryInfo(AppContext.BaseDirectory)
        Do While k_dir IsNot Nothing
            If File.Exists(Path.Combine(k_dir.FullName, "KBot.sln")) Then Return k_dir.FullName
            k_dir = k_dir.Parent
        Loop
        Return String.Empty
    End Function

    ''' <summary>The arguments of the script: its fixed ones, then the ticked switches, then <c>-Notes</c> when text was written.</summary>
    Public Shared Function ScriptArguments(k_def As ScriptDef, k_ticked As ISet(Of String), k_notes As String) As List(Of String)
        Dim k_args As New List(Of String)(k_def.FixedArgs)
        For Each k_pair As KeyValuePair(Of String, String()) In k_def.Flags
            Dim k_off As String() = Nothing
            If k_ticked.Contains(k_pair.Key) Then
                k_args.AddRange(k_pair.Value)
            ElseIf OffArguments.TryGetValue(k_pair.Key, k_off) Then
                k_args.AddRange(k_off)
            End If
        Next
        ' No part of the version ticked = the version stays: say so, or the script asks on the console.
        If HasBump(k_def) AndAlso Not BumpFlags.Any(Function(k_f) k_ticked.Contains(k_f)) Then
            k_args.Add("-Bump")
            k_args.Add("None")
        End If
        If k_def.TakesNotes AndAlso Not String.IsNullOrWhiteSpace(k_notes) Then
            k_args.Add("-Notes")
            k_args.Add(k_notes.Trim())
        End If
        Return k_args
    End Function

    ''' <summary>The call as the operator would type it in PowerShell: what the page shows and what the confirmation repeats.</summary>
    Public Shared Function DisplayCommand(k_def As ScriptDef, k_args As IEnumerable(Of String)) As String
        Dim k_parts As New List(Of String) From {".\" & k_def.RelPath}
        k_parts.AddRange(k_args.Select(Function(k_a) Literal(k_a)))
        Return String.Join(" ", k_parts)
    End Function

    ''' <summary>A PowerShell literal: a parameter name as it is, anything else between single quotes.</summary>
    Private Shared Function Literal(k_arg As String) As String
        If ParameterName.IsMatch(k_arg) Then Return k_arg
        Return "'" & k_arg.Replace("'", "''") & "'"
    End Function

    ''' <summary>
    ''' Starts the script in its own visible PowerShell window, so its questions and the sftp password prompt work as when typed by hand.
    ''' The window closes by itself when the script ends well; when it fails it stays open until Enter is pressed, so the error can be read.
    ''' The exit code is that of the script. A detached script first waits for THIS program to end and, when it ends well, starts the
    ''' published <c>_Admin\KBotAdmin.exe</c> again before the window closes. When the script stops with an error (a <c>throw</c>, a
    ''' refused parameter), the window also writes its text to <paramref name="k_errorFile"/> so the page can show it in its log.
    ''' </summary>
    Public Shared Function Start(k_def As ScriptDef, k_root As String, k_args As IEnumerable(Of String), k_errorFile As String) As Process
        Try
            If String.Equals(k_def.RelPath.Replace("\"c, "/"c), "tools/Push-Changed.ps1", StringComparison.OrdinalIgnoreCase) Then
                Throw New ApplicationException("Folosiți pagina Publicare: permite debugging fără Git și finalizarea numai Git a versiunilor testate. Push-Changed nu păstrează această evidență și nu poate fi lansat din KBOTADMIN.")
            End If
            Dim k_script As String = Path.Combine(k_root, k_def.RelPath)
            If Not File.Exists(k_script) Then Throw New FileNotFoundException("Scriptul nu există: " & k_script)
            Dim k_onSuccess As String = "exit 0"
            If k_def.Detached Then
                Dim k_exe As String = Path.Combine(k_root, "_Admin", "KBotAdmin.exe")
                k_onSuccess = "if (Test-Path " & Literal(k_exe) & ") { Start-Process " & Literal(k_exe) & " -WorkingDirectory " & Literal(Path.GetDirectoryName(k_exe)) & " }; exit 0"
            End If
            Dim k_call As String = "$ok = $false; $code = 1; try { & " & Literal(k_script) & " " & String.Join(" ", k_args.Select(Function(k_a) Literal(k_a))) &
                                   "; $ok = $?; $code = $LASTEXITCODE } catch { $txt = ($_ | Out-String); Write-Host $txt -ForegroundColor Red; " &
                                   "try { Set-Content -LiteralPath " & Literal(k_errorFile) & " -Value $txt -Encoding UTF8 } catch { } }; " &
                                   "if ($ok) { " & k_onSuccess & " }; " &
                                   "Read-Host 'Enter = inchide fereastra' | Out-Null; if ($code) { exit $code } else { exit 1 }"
            If k_def.Detached Then
                k_call = "Write-Host 'Astept sa se inchida KBotAdmin...'; Wait-Process -Id " &
                         Environment.ProcessId.ToString(CultureInfo.InvariantCulture) & " -ErrorAction SilentlyContinue; " & k_call
            End If
            Dim k_info As New ProcessStartInfo("powershell.exe") With {.UseShellExecute = True, .WorkingDirectory = k_root}
            k_info.ArgumentList.Add("-ExecutionPolicy")
            k_info.ArgumentList.Add("Bypass")
            k_info.ArgumentList.Add("-Command")
            k_info.ArgumentList.Add(k_call)
            Dim k_process As Process = Process.Start(k_info)
            If k_process Is Nothing Then Throw New InvalidOperationException("PowerShell nu a pornit.")
            Return k_process
        Catch ex As Exception
            GlobalErrorLog.Write("ScriptCatalog.Start", ex)
            Throw
        End Try
    End Function

End Class
