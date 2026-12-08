Imports System.IO
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' Persistență + descoperire scheme (JSON în %AppData%\AVACONT). Stochează DOAR
''' alegerea (numele schemei active), nu schema întreagă. Schemele utilizator (pentru
''' editorul viitor) trăiesc ca fișiere complete în …\AVACONT\Themes\*.json. Orice I/O
''' e învelit în Try/Catch care LOGHează (niciodată catch gol) și cade elegant.
''' </summary>
Public Module ThemeStore

    Private Const AppFolderName As String = "AVACONT"
    Private Const ThemesSubfolder As String = "Themes"
    Private Const ActiveFileName As String = "theme.json"

    Private ReadOnly _jsonOptions As New JsonSerializerOptions With {
        .WriteIndented = True,
        .PropertyNameCaseInsensitive = True
    }

    ' Rădăcină alternativă pentru teste (înlocuiește %AppData%). Nothing în producție.
    Private _overrideRoot As String = Nothing

    ''' <summary>Doar pentru teste: redirijează rădăcina AVACONT către un director temporar.</summary>
    Friend Property OverrideRootForTests As String
        Get
            Return _overrideRoot
        End Get
        Set(value As String)
            _overrideRoot = value
        End Set
    End Property

    ''' <summary>…\AVACONT (sau rădăcina de test, dacă e setată)</summary>
    Public ReadOnly Property AppDataFolder As String
        Get
            Dim root As String = If(_overrideRoot,
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData))
            Return Path.Combine(root, AppFolderName)
        End Get
    End Property

    ''' <summary>…\AVACONT\theme.json</summary>
    Public ReadOnly Property ActiveFilePath As String
        Get
            Return Path.Combine(AppDataFolder, ActiveFileName)
        End Get
    End Property

    ''' <summary>…\AVACONT\Themes</summary>
    Public ReadOnly Property ThemesFolder As String
        Get
            Return Path.Combine(AppDataFolder, ThemesSubfolder)
        End Get
    End Property

    ''' <summary>
    ''' Citește theme.json ÎNTREG. Fișierul ține de la felia 0036 două lucruri fără legătură între
    ''' ele — schema activă și setările de scalare — iar cele două se scriu din locuri diferite;
    ''' de aceea fiecare scriere trece prin citire-modificare-scriere, ca <c>SaveActive</c> să nu
    ''' calce peste scalare și invers. Nothing = fișier lipsă sau corupt.
    ''' </summary>
    Private Function LoadConfig() As ActiveConfig
        Try
            If Not File.Exists(ActiveFilePath) Then Return Nothing
            Dim json As String = File.ReadAllText(ActiveFilePath)
            Return JsonSerializer.Deserialize(Of ActiveConfig)(json, _jsonOptions)
        Catch ex As Exception
            GlobalErrorLog.Write("ThemeStore.LoadConfig", ex)
            Return Nothing
        End Try
    End Function

    Private Sub SaveConfig(cfg As ActiveConfig)
        Try
            Directory.CreateDirectory(AppDataFolder)
            Dim json As String = JsonSerializer.Serialize(cfg, _jsonOptions)
            File.WriteAllText(ActiveFilePath, json)
        Catch ex As Exception
            GlobalErrorLog.Write("ThemeStore.SaveConfig", ex)
        End Try
    End Sub

    ''' <summary>Salvează numele schemei active, PĂSTRÂND setările de scalare. Eșecul se loghează, nu propagă.</summary>
    Public Sub SaveActive(schemeName As String)
        Dim cfg As ActiveConfig = If(LoadConfig(), New ActiveConfig())
        cfg.ActiveScheme = schemeName
        SaveConfig(cfg)
    End Sub

    ''' <summary>
    ''' Citește numele schemei active persistate; Nothing dacă lipsește/corupt
    ''' (apelantul cade pe schema default documentată = Classic).
    ''' </summary>
    Public Function LoadActiveName() As String
        Dim cfg As ActiveConfig = LoadConfig()
        Return If(cfg IsNot Nothing, cfg.ActiveScheme, Nothing)
    End Function

    ''' <summary>Salvează setările de scalare, PĂSTRÂND numele schemei active.</summary>
    Public Sub SaveScaling(mode As ScalingMode, manualFactor As Single, dpiUnaware As Boolean,
                           textScale As Single)
        Dim cfg As ActiveConfig = If(LoadConfig(), New ActiveConfig())
        cfg.ScalingMode = CInt(mode)
        cfg.ScalingFactor = manualFactor
        cfg.DpiUnaware = dpiUnaware
        cfg.TextScale = textScale
        SaveConfig(cfg)
    End Sub

    ''' <summary>
    ''' Duce setările de scalare persistate în <see cref="AppScaling"/>. Un fișier lipsă sau
    ''' corupt lasă implicitele (automat, factor 1, conștient de DPI) — adică EXACT
    ''' comportamentul dinaintea feliei 0036, care e și cel corect pentru un operator care n-a
    ''' atins niciodată setarea.
    ''' </summary>
    Public Sub LoadScaling()
        Dim cfg As ActiveConfig = LoadConfig()
        If cfg Is Nothing Then Return
        Dim mode As ScalingMode = ScalingMode.Automatic
        If [Enum].IsDefined(GetType(ScalingMode), cfg.ScalingMode) Then
            mode = CType(cfg.ScalingMode, ScalingMode)
        Else
            GlobalErrorLog.Write("ThemeStore.LoadScaling",
                New InvalidDataException($"Mod de scalare necunoscut în theme.json: {cfg.ScalingMode}. Se folosește «automat»."))
        End If
        AppScaling.LoadFrom(mode, cfg.ScalingFactor, cfg.DpiUnaware, cfg.TextScale)
    End Sub

    ''' <summary>
    ''' Salvează comutatorul «tema scrie fontul formularului», PĂSTRÂND tot restul fișierului.
    ''' Aceeași citire-modificare-scriere ca <see cref="SaveActive"/> și <see cref="SaveScaling"/>,
    ''' din același motiv: cele trei se scriu din locuri diferite și n-au voie să se calce.
    ''' </summary>
    Public Sub SaveThemeWritesFormFont(value As Boolean)
        Dim cfg As ActiveConfig = If(LoadConfig(), New ActiveConfig())
        cfg.ThemeWritesFormFont = value
        SaveConfig(cfg)
    End Sub

    ''' <summary>
    ''' Citește comutatorul de mai sus. Fișier lipsă sau corupt ⇒ True, adică implicitul
    ''' documentat: tema scrie fontul, ca înainte de felia 0052.
    ''' </summary>
    Public Function LoadThemeWritesFormFont() As Boolean
        Dim cfg As ActiveConfig = LoadConfig()
        Return If(cfg Is Nothing, True, cfg.ThemeWritesFormFont)
    End Function

    ''' <summary>
    ''' Saves how a form's base size follows the scale (slice 0062), keeping the rest of the file.
    ''' Same read-modify-write as the other three writers, for the same reason: the active scheme,
    ''' the scaling and this key are written from different places and must not tread on each other.
    ''' </summary>
    Public Sub SaveFormFitBaseline(value As FormFitBaseline)
        Dim cfg As ActiveConfig = If(LoadConfig(), New ActiveConfig())
        cfg.FormFitBaseline = CInt(value)
        SaveConfig(cfg)
    End Sub

    ''' <summary>
    ''' Reads the key above. Missing file, missing key or an unknown number all land on
    ''' <see cref="FormFitBaseline.Scaled"/> -- the documented default, which is also what a
    ''' theme.json written before the slice deserializes to. An unknown number is logged.
    ''' </summary>
    Public Function LoadFormFitBaseline() As FormFitBaseline
        Dim cfg As ActiveConfig = LoadConfig()
        If cfg Is Nothing Then Return FormFitBaseline.Scaled
        If [Enum].IsDefined(GetType(FormFitBaseline), cfg.FormFitBaseline) Then
            Return CType(cfg.FormFitBaseline, FormFitBaseline)
        End If
        GlobalErrorLog.Write("ThemeStore.LoadFormFitBaseline",
            New InvalidDataException($"Unknown formFitBaseline in theme.json: {cfg.FormFitBaseline}. Using Scaled."))
        Return FormFitBaseline.Scaled
    End Function

    ''' <summary>
    ''' Scrie o schemă ÎNTREAGĂ în …\AVACONT\Themes\&lt;Nume&gt;.json. Așa se persistă și editarea
    ''' unei scheme built-in: fișierul are numele ei, iar <c>ThemeManager</c> îl pune PESTE cea
    ''' compilată la pornire (vezi <c>MergeSchemes</c>). Ștergerea fișierului readuce implicitul —
    ''' de aceea nu se scrie niciodată nimic peste codul sursă.
    '''
    ''' Metodă de frontieră (I/O): loghează ȘI aruncă — cel care a apăsat «Salvează» trebuie să
    ''' afle dacă n-a mers.
    ''' </summary>
    Public Sub SaveScheme(scheme As ThemeScheme)
        If scheme Is Nothing Then Throw New ArgumentNullException(NameOf(scheme))
        If String.IsNullOrWhiteSpace(scheme.Name) Then Throw New ArgumentException(
            "O schemă fără nume nu poate fi salvată — numele e cheia fișierului.", NameOf(scheme))
        Try
            Directory.CreateDirectory(ThemesFolder)
            Dim json As String = JsonSerializer.Serialize(scheme, _jsonOptions)
            File.WriteAllText(SchemeFilePath(scheme.Name), json)
            RemoveAccentedFile(scheme.Name)
        Catch ex As Exception
            GlobalErrorLog.Write("ThemeStore.SaveScheme", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Șterge fișierul unei scheme. Întoarce True dacă a existat ceva de șters — un False nu e o
    ''' eroare, e răspunsul la «readu implicitul» pentru o schemă care n-a fost niciodată editată.
    ''' </summary>
    Public Function DeleteScheme(schemeName As String) As Boolean
        If String.IsNullOrWhiteSpace(schemeName) Then Return False
        Try
            Dim removedOld As Boolean = RemoveAccentedFile(schemeName)
            Dim path As String = SchemeFilePath(schemeName)
            If Not File.Exists(path) Then Return removedOld
            File.Delete(path)
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("ThemeStore.DeleteScheme", ex)
            Throw
        End Try
    End Function

    ' Slice 0132-01: deletes the file a scheme with diacritics in its name was saved under before. True when there was one.
    Private Function RemoveAccentedFile(schemeName As String) As Boolean
        Dim k_old As String = schemeName.Trim()
        If String.Equals(k_old, AsciiNames.Fold(k_old), StringComparison.Ordinal) Then Return False
        For Each k_bad As Char In Path.GetInvalidFileNameChars()
            k_old = k_old.Replace(k_bad, "_"c)
        Next
        Dim k_path As String = Path.Combine(ThemesFolder, k_old & ".json")
        If Not File.Exists(k_path) Then Return False
        File.Delete(k_path)
        Return True
    End Function

    ''' <summary>…\AVACONT\Themes\&lt;Nume&gt;.json — numele curățat de ce n-are voie într-un nume de fișier.</summary>
    Public Function SchemeFilePath(schemeName As String) As String
        Dim safe As String = AsciiNames.Fold(schemeName).Trim()
        For Each bad As Char In Path.GetInvalidFileNameChars()
            safe = safe.Replace(bad, "_"c)
        Next
        Return Path.Combine(ThemesFolder, safe & ".json")
    End Function

    ''' <summary>
    ''' Încarcă toate schemele utilizator din …\AVACONT\Themes\*.json. Un fișier
    ''' malformat e SĂRIT + logat, nu oprește pornirea și nu contaminează restul.
    ''' </summary>
    Public Function LoadUserSchemes() As List(Of ThemeScheme)
        Dim result As New List(Of ThemeScheme)()
        Try
            If Not Directory.Exists(ThemesFolder) Then Return result
            For Each filePath As String In Directory.EnumerateFiles(ThemesFolder, "*.json")
                Try
                    Dim json As String = File.ReadAllText(filePath)
                    Dim scheme As ThemeScheme = JsonSerializer.Deserialize(Of ThemeScheme)(json, _jsonOptions)
                    If scheme IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(scheme.Name) Then
                        result.Add(scheme)
                    Else
                        GlobalErrorLog.Write("ThemeStore.LoadUserSchemes",
                            New InvalidDataException($"Schemă utilizator invalidă (nume gol): {filePath}"))
                    End If
                Catch exFile As Exception
                    ' Un fișier corupt nu blochează restul; logăm și continuăm.
                    GlobalErrorLog.Write($"ThemeStore.LoadUserSchemes({Path.GetFileName(filePath)})", exFile)
                End Try
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("ThemeStore.LoadUserSchemes(enumerate)", ex)
        End Try
        Return result
    End Function

    ''' <summary>
    ''' Contract JSON pentru theme.json: alegerea activă + scalarea (felia 0036).
    '''
    ''' Scalarea stă AICI, lângă schema activă, nu în <c>ThemeStyleOptions</c>: e o proprietate a
    ''' ECRANULUI pe care lucrează operatorul, nu a temei. Pusă în schemă, o trecere de la
    ''' «Modern» la «Întunecat» ar redimensiona tăcut toată aplicația.
    '''
    ''' Valorile implicite sunt exact comportamentul dinaintea feliei: automat, factor 1,
    ''' conștient de DPI. Un theme.json vechi (fără câmpurile noi) le primește pe astea.
    ''' </summary>
    Private NotInheritable Class ActiveConfig
        <JsonPropertyName("activeScheme")>
        Public Property ActiveScheme As String

        <JsonPropertyName("scalingMode")>
        Public Property ScalingMode As Integer = 0

        <JsonPropertyName("scalingFactor")>
        Public Property ScalingFactor As Single = 1.0F

        <JsonPropertyName("dpiUnaware")>
        Public Property DpiUnaware As Boolean = False

        ''' <summary>Mărimea textului și a controalelor (1 = 100%). Felia 0036-01.</summary>
        <JsonPropertyName("textScale")>
        Public Property TextScale As Single = 1.0F

        ''' <summary>
        ''' «Tema are voie să scrie fontul formularului?» (felia 0052). Implicit True, adică exact
        ''' comportamentul dinaintea feliei — un theme.json vechi, fără câmpul ăsta, îl primește pe
        ''' el, ca la toate celelalte câmpuri adăugate ulterior.
        ''' </summary>
        <JsonPropertyName("themeWritesFormFont")>
        Public Property ThemeWritesFormFont As Boolean = True

        ''' <summary>
        ''' How a themed form's base size follows the scale (slice 0062); the number is
        ''' <see cref="KBot.Theming.FormFitBaseline"/>. 0 = Scaled, the default an older file
        ''' without the key receives.
        ''' </summary>
        <JsonPropertyName("formFitBaseline")>
        Public Property FormFitBaseline As Integer = 0
    End Class

End Module
