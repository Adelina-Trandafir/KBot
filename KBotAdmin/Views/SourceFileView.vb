Option Strict On
Imports System.IO
Imports System.Text.Json
Imports Microsoft.Web.WebView2.Core

''' <summary>
''' SLICE-ME23-14: a source file, read only, coloured as in VS Code: the editor Monaco (folder <c>Monaco\</c> next to the program, page
''' <c>editor.html</c>) inside WebView2. The page is served from that folder under a host name of its own and cannot go anywhere else.
''' </summary>
Public Class SourceFileView
    Implements IThemedControl

    Private Const HostName As String = "kbot-editor.local"
    Private Const HomeUrl As String = "https://" & HostName & "/editor.html"
    Private Const StartTimeoutMs As Integer = 20000

    Private _starting As Task
    Private _ready As TaskCompletionSource(Of Boolean)
    Private _isReady As Boolean
    Private _request As Integer

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>Shows the file at this line. The last call wins: an older one that is still waiting for the editor does nothing.</summary>
    Friend Async Function OpenAsync(k_path As String, k_line As Integer) As Task
        Try
            _request += 1
            Dim k_request As Integer = _request
            Dim k_text As String = Await Task.Run(Function() File.ReadAllText(k_path))
            If _starting Is Nothing OrElse _starting.IsFaulted Then _starting = StartAsync()
            Await _starting
            If k_request <> _request OrElse IsDisposed Then Return
            webSource.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(New With {
                .type = "open", .text = k_text, .language = LanguageOf(k_path), .line = k_line, .dark = ThemeManager.Current.IsDark}))
            webSource.Focus()
        Catch ex As Exception
            GlobalErrorLog.Write("SourceFileView.OpenAsync", ex)
            Throw
        End Try
    End Function

    ''' <summary>Creates the browser and waits for the page to say the editor is loaded.</summary>
    Private Async Function StartAsync() As Task
        Try
            Dim k_folder As String = Path.Combine(AppContext.BaseDirectory, "Monaco")
            If Not File.Exists(Path.Combine(k_folder, "editor.html")) Then Throw New IOException("Lipsește editorul din folderul programului: " & k_folder)
            If webSource.CoreWebView2 Is Nothing Then
                ' The browser's own files stay outside the program folder, which a publish replaces.
                Dim k_data As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KBotAdmin", "WebView2")
                Dim k_environment As CoreWebView2Environment = Await CoreWebView2Environment.CreateAsync(Nothing, k_data)
                Await webSource.EnsureCoreWebView2Async(k_environment)
                Dim k_core As CoreWebView2 = webSource.CoreWebView2
                k_core.SetVirtualHostNameToFolderMapping(HostName, k_folder, CoreWebView2HostResourceAccessKind.DenyCors)
                k_core.Settings.AreDevToolsEnabled = False
                k_core.Settings.AreBrowserAcceleratorKeysEnabled = False
                k_core.Settings.IsStatusBarEnabled = False
                AddHandler k_core.NewWindowRequested, Sub(k_sender, k_args) k_args.Handled = True
            End If
            _isReady = False
            _ready = New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
            webSource.CoreWebView2.Navigate(HomeUrl)
            If Await Task.WhenAny(_ready.Task, Task.Delay(StartTimeoutMs)) IsNot _ready.Task Then
                Throw New TimeoutException("Editorul nu a pornit în " & (StartTimeoutMs \ 1000).ToString(Globalization.CultureInfo.InvariantCulture) & " de secunde.")
            End If
            Await _ready.Task
            _isReady = True
        Catch ex As Exception
            GlobalErrorLog.Write("SourceFileView.StartAsync", ex)
            Throw
        End Try
    End Function

    Private Sub WebSource_WebMessageReceived(k_sender As Object, e As CoreWebView2WebMessageReceivedEventArgs) Handles webSource.WebMessageReceived
        Try
            Dim k_message As String = e.TryGetWebMessageAsString()
            If k_message = "ready" Then
                _ready?.TrySetResult(True)
            Else
                _ready?.TrySetException(New InvalidOperationException("Editorul nu s-a încărcat: " & k_message))
            End If
        Catch ex As Exception
            ' UI boundary (event of the page).
            GlobalErrorLog.Write("SourceFileView.WebSource_WebMessageReceived", ex)
        End Try
    End Sub

    Private Sub WebSource_NavigationStarting(k_sender As Object, e As CoreWebView2NavigationStartingEventArgs) Handles webSource.NavigationStarting
        ' Only the viewer's own page: a link clicked in a file must not leave it.
        If Not e.Uri.StartsWith("https://" & HostName & "/", StringComparison.OrdinalIgnoreCase) Then e.Cancel = True
    End Sub

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If k_scheme Is Nothing Then Return
            BackColor = k_scheme.Palette.SurfaceAltColor
            webSource.DefaultBackgroundColor = k_scheme.Palette.SurfaceAltColor
            If _isReady Then webSource.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(New With {.type = "theme", .dark = k_scheme.IsDark}))
        Catch ex As Exception
            ' UI boundary (theme broadcast).
            GlobalErrorLog.Write("SourceFileView.ApplyTheme", ex)
        End Try
    End Sub

    Private Shared Function LanguageOf(k_path As String) As String
        Select Case Path.GetExtension(k_path).ToLowerInvariant()
            Case ".py" : Return "python"
            Case ".vb", ".bas", ".cls" : Return "vb"
            Case ".js" : Return "javascript"
            Case ".sql" : Return "sql"
            Case ".json" : Return "json"
            Case ".html" : Return "html"
            Case ".md" : Return "markdown"
            Case Else : Return "plaintext"
        End Select
    End Function

End Class
