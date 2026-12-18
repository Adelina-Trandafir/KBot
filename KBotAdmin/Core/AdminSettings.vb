Option Strict On
Imports System.IO
Imports System.Text.Json
Imports System.Text.Json.Serialization

''' <summary>
''' How KBotAdmin reaches the server (slice ME01). The file <c>admin_settings.json</c> lives next
''' to the exe and is git-ignored. The password (or the key's passphrase) is typed every run and is
''' never written anywhere.
''' </summary>
Public Class AdminSettings
    Public Property Host As String = "89.33.25.34"
    Public Property Port As Integer = 27015
    Public Property User As String = "root"

    ''' <summary>Never persisted: the SSH password, or the passphrase of the key.</summary>
    <JsonIgnore>
    Public Property Password As String = String.Empty

    ''' <summary>Empty = ~/.ssh/config, then ~/.ssh/id_ed25519, id_ecdsa, id_rsa (see SshAuth).</summary>
    Public Property PrivateKeyPath As String = String.Empty

    Public Property RemoteRoot As String = "/root/AVACONT"
    Public Property RemotePython As String = "/root/AVACONT/.venv/bin/python"
    Public Property HostKeyFingerprint As String = String.Empty

    ''' <summary>The folder pushed to the server. Empty = the PYTHON folder next to KBot.sln (see <see cref="EffectiveLocalRoot"/>).</summary>
    Public Property LocalRoot As String = String.Empty

    ''' <summary>The folder of the queries of the group «_Interogari» (page «Tabele»). Empty = KBotAdmin\Interogari of the repository this exe sits in (see <see cref="EffectiveQueriesFolder"/>).</summary>
    Public Property QueriesFolder As String = String.Empty

    ''' <summary>After an upload the remote time is set to the local one, so a new scan sees the file as identical.</summary>
    Public Property PreserveMTime As Boolean = True

    ''' <summary>Folder of the local encrypted backup (slice ME02). Empty = not chosen yet.</summary>
    Public Property BackupRoot As String = String.Empty

    ''' <summary>How many daily / weekly / monthly copies of each database the retention keeps (ME02-08).</summary>
    Public Property BackupKeepDaily As Integer = 14
    Public Property BackupKeepWeekly As Integer = 8
    Public Property BackupKeepMonthly As Integer = 12

    ''' <summary>A periodic run is a full check (mode full) when the last full one is older than this many days (ME02-05).</summary>
    Public Property BackupFullEveryDays As Integer = 7

    ''' <summary>Flask address for the admin routes of the Login page. https only.</summary>
    Public Property ApiBaseUrl As String = "https://kbot.avatarsoft.ro"

    ''' <summary>Folders and patterns the scan skips (a plain name = any path segment, *.ext = by extension).</summary>
    Public Property IgnorePatterns As List(Of String) = New List(Of String) From {
        ".git", ".venv", "venv", "__pycache__", "*.pyc", ".vscode", ".vs", "bin", "obj", "*.sql", "AGENTS.md", "CLAUDE.md"
    }

    ''' <summary>
    ''' The switches ticked on the «Scripturi» page: script key (<see cref="ScriptDef.Key"/>) -> keys of the ticked switches. Kept between
    ''' runs and between publishes of KBotAdmin (publish-admin.ps1 keeps this file). The -Notes text is never kept.
    ''' </summary>
    Public Property ScriptSwitches As Dictionary(Of String, List(Of String)) = New Dictionary(Of String, List(Of String))(StringComparer.Ordinal)

    ''' <summary>
    ''' The file chosen last for every kind of saved dump (SLICE-ME24-01): ribbon button key -> full path. Offered again the next time,
    ''' also after a restart and after a publish of KBotAdmin.
    ''' </summary>
    Public Property DumpPaths As Dictionary(Of String, String) = New Dictionary(Of String, String)(StringComparer.Ordinal)

    ''' <summary>Local date when the August school calendar reminder was last displayed (SLICE-BRS0-08).</summary>
    Public Property p_LastSchoolCalendarReminder As Date?

    ''' <summary>The only extensions that are pushed (no leading dot).</summary>
    Public Property IncludeExtensions As List(Of String) = New List(Of String) From {
        "cfg", "css", "html", "ico", "ini", "jpg", "js", "json", "md", "png", "py", "sql", "svg", "toml", "txt", "webp", "xml", "yaml", "yml"
    }

    ''' <summary>
    ''' The queries folder: the setting, else <c>KBotAdmin\Interogari</c> next to KBot.sln (walking up from the exe, so it works from bin\Debug and from _Admin).
    ''' Empty = not found.
    ''' </summary>
    Public Function EffectiveQueriesFolder() As String
        If Not String.IsNullOrWhiteSpace(QueriesFolder) Then Return QueriesFolder.Trim()
        Dim k_dir As DirectoryInfo = New DirectoryInfo(AppContext.BaseDirectory)
        Do While k_dir IsNot Nothing
            If File.Exists(Path.Combine(k_dir.FullName, "KBot.sln")) Then Return Path.Combine(k_dir.FullName, "KBotAdmin", "Interogari")
            k_dir = k_dir.Parent
        Loop
        Return String.Empty
    End Function

    ''' <summary>The folder to push: the setting, else the PYTHON folder of the repository this exe was built in.</summary>
    Public Function EffectiveLocalRoot() As String
        If Not String.IsNullOrWhiteSpace(LocalRoot) Then Return LocalRoot.Trim()
        Dim k_dir As DirectoryInfo = New DirectoryInfo(AppContext.BaseDirectory)
        Do While k_dir IsNot Nothing
            If File.Exists(Path.Combine(k_dir.FullName, "KBot.sln")) Then Return Path.Combine(k_dir.FullName, "PYTHON")
            k_dir = k_dir.Parent
        Loop
        Return String.Empty
    End Function
End Class

Public Module AdminSettingsStore

    Private Const FileNameOnly As String = "admin_settings.json"

    Public Function SettingsPath() As String
        Return Path.Combine(AppContext.BaseDirectory, FileNameOnly)
    End Function

    ''' <summary>Defaults when the file is absent. A file that exists but cannot be read throws.</summary>
    Public Function Load() As AdminSettings
        Try
            Dim k_path As String = SettingsPath()
            If Not File.Exists(k_path) Then Return New AdminSettings()
            Dim k_options As New JsonSerializerOptions With {.PropertyNameCaseInsensitive = True}
            Dim k_result As AdminSettings = JsonSerializer.Deserialize(Of AdminSettings)(File.ReadAllText(k_path), k_options)
            If k_result Is Nothing Then Return New AdminSettings()
            Dim k_defaults As New AdminSettings()
            If String.IsNullOrWhiteSpace(k_result.RemoteRoot) Then k_result.RemoteRoot = k_defaults.RemoteRoot
            If String.IsNullOrWhiteSpace(k_result.RemotePython) Then k_result.RemotePython = k_defaults.RemotePython
            If k_result.IgnorePatterns Is Nothing OrElse k_result.IgnorePatterns.Count = 0 Then k_result.IgnorePatterns = k_defaults.IgnorePatterns
            If k_result.IncludeExtensions Is Nothing OrElse k_result.IncludeExtensions.Count = 0 Then k_result.IncludeExtensions = k_defaults.IncludeExtensions
            If k_result.ScriptSwitches Is Nothing Then k_result.ScriptSwitches = k_defaults.ScriptSwitches
            If k_result.DumpPaths Is Nothing Then k_result.DumpPaths = k_defaults.DumpPaths
            If String.IsNullOrWhiteSpace(k_result.ApiBaseUrl) Then k_result.ApiBaseUrl = k_defaults.ApiBaseUrl
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AdminSettingsStore.Load", ex)
            Throw
        End Try
    End Function

    Public Sub Save(k_settings As AdminSettings)
        Try
            Dim k_options As New JsonSerializerOptions With {.WriteIndented = True}
            File.WriteAllText(SettingsPath(), JsonSerializer.Serialize(k_settings, k_options))
        Catch ex As Exception
            GlobalErrorLog.Write("AdminSettingsStore.Save", ex)
            Throw
        End Try
    End Sub

End Module
