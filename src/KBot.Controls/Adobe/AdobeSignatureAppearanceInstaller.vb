Option Strict On
Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Automation

''' <summary>ADB0-07. Creates/updates one named appearance through Adobe's own preferences.</summary>
Public NotInheritable Class AdobeSignatureAppearanceInstaller
    Private Const p_timeoutMs As Integer = 15000
    ' Re-enable if Adobe stops persisting appearance changes reliably.
    Private Shared ReadOnly p_verifyAfterSave As Boolean = False
    Private Shared ReadOnly p_gate As New SemaphoreSlim(1, 1)

    Private ReadOnly p_log As Action(Of String)
    Private ReadOnly p_token As CancellationToken
    Private ReadOnly p_showSignatureText As Boolean
    Private p_main As IntPtr
    Private p_failure As String = String.Empty

    Private Sub New(p_report As Action(Of String), p_cancellation As CancellationToken, p_includeSignatureText As Boolean)
        p_log = p_report
        p_token = p_cancellation
        p_showSignatureText = p_includeSignatureText
    End Sub

    Public Shared Function ConfigureAsync(p_profileName As String, p_graphicPdfPath As String,
                                         p_report As Action(Of String), p_cancellationToken As CancellationToken) As Task(Of String)
        Return ConfigureAsync(p_profileName, p_graphicPdfPath, p_report, p_cancellationToken, False)
    End Function

    Public Shared Async Function ConfigureAsync(p_profileName As String, p_graphicPdfPath As String,
                                                p_report As Action(Of String), p_cancellationToken As CancellationToken,
                                                p_includeSignatureText As Boolean) As Task(Of String)
        Dim p_acquired As Boolean = False
        Try
            If String.IsNullOrWhiteSpace(p_profileName) Then Return "Denumirea profilului CFP lipsește."
            If Not File.Exists(p_graphicPdfPath) Then Return "Grafica CFP lipsește: " & p_graphicPdfPath
            If p_cancellationToken.IsCancellationRequested Then Return "Configurarea a fost întreruptă."
            p_acquired = Await p_gate.WaitAsync(0).ConfigureAwait(False)
            If Not p_acquired Then Return "O configurare Adobe este deja în curs."
            Return Await Task.Run(Function()
                                      Dim p_installer As New AdobeSignatureAppearanceInstaller(p_report, p_cancellationToken, p_includeSignatureText)
                                      Return p_installer.Configure(p_profileName, p_graphicPdfPath)
                                  End Function).ConfigureAwait(False)
        Catch p_cancelled As OperationCanceledException When p_cancellationToken.IsCancellationRequested
            Return "Configurarea a fost întreruptă."
        Catch p_error As Exception
            GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller.ConfigureAsync", p_error)
            Return "Configurarea Adobe nu s-a putut executa: " & p_error.Message
        Finally
            If p_acquired Then p_gate.Release()
        End Try
    End Function

    Private Function Configure(p_profileName As String, p_graphicPdfPath As String) As String
        Try
            If ConfigureCore(p_profileName, p_graphicPdfPath) Then Return String.Empty
        Catch p_error As Exception
            GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller.Configure", p_error)
            Fail(p_error.Message)
        End Try
        If p_failure.Length = 0 Then Fail("Configurarea Adobe nu s-a putut încheia.")
        If p_main <> IntPtr.Zero Then ReportWindows()
        AdobeHostLog.Write("CFP: configurare oprită: " & p_failure)
        Return p_failure
    End Function

    Private Function ConfigureCore(p_profileName As String, p_graphicPdfPath As String) As Boolean
        Try
            If Cancelled() Then Return False
            Dim p_exe As String = AdobeReaderHost.ResolveAdobePath()
            If String.IsNullOrEmpty(p_exe) Then Return Fail("Adobe Reader nu este instalat.")
            Report(AdobeProductInfo.Read(p_exe).Describe())
            Report("Deschid grafica CFP într-o fereastră Adobe separată.")
            ProcessAdobeLauncher.Instance.Start(p_exe, "/n """ & p_graphicPdfPath & """")
            Dim p_fileTitle As String = Path.GetFileNameWithoutExtension(p_graphicPdfPath)
            Dim p_document As AutomationElement = WaitFor("fereastra graficii CFP",
                Function() FindWindow(Function(p_handle) AdobeNativeMethods.GetTitle(p_handle).IndexOf(p_fileTitle, StringComparison.OrdinalIgnoreCase) >= 0 AndAlso IsAdobe(p_handle)))
            If p_document Is Nothing Then Return False
            p_main = New IntPtr(p_document.Current.NativeWindowHandle)
            If Not OpenPreferences() Then Return False

            Dim p_prefs As AutomationElement = WaitDialog("Preferences", "Preferințe")
            If p_prefs Is Nothing Then Return False
            Report("Preferințe → Signatures.")
            If Not SelectItem(WaitControl(p_prefs, Nothing, "Signatures", "Semnături")) Then Return False
            Dim p_more As AutomationElement = WaitFor("Creation & Appearance → More", Function() FindCreationMore(p_prefs))
            If Not Invoke(p_more) Then Return False

            Dim p_list As AutomationElement = WaitDialog("Digital Signature Creation and Appearance", "Creation and Appearance", "Creare și aspect")
            If p_list Is Nothing Then Return False
            Dim p_entries As AutomationElement = WaitFor("lista aspectelor Adobe", Function() FindProfileList(p_list))
            If p_entries Is Nothing Then Return False
            Dim p_existing As AutomationElement = FindProfile(p_entries, p_profileName)
            If p_failure.Length <> 0 Then Return False
            If p_existing Is Nothing Then
                Report("Creez profilul «" & p_profileName & "».")
                If Not Invoke(WaitControl(p_list, ControlType.Button, "New", "Nou")) Then Return False
            Else
                Report("Actualizez profilul «" & p_profileName & "».")
                If Not SelectItem(p_existing) Then Return False
                If Not Invoke(WaitControl(p_list, ControlType.Button, "Edit", "Editare", "Modificare")) Then Return False
            End If

            Dim p_editor As AutomationElement = WaitDialog("Configure Signature Appearance", "Configure Appearance", "Configurare aspect semnătură")
            If p_editor Is Nothing Then Return False
            Dim p_title As AutomationElement = WaitFor("Titlul aspectului", Function() FindEdit(p_editor, "Title", "Titlu"))
            If Not SetValue(p_title, p_profileName) Then Return False
            If Not SelectItem(WaitControl(p_editor, ControlType.RadioButton, "Imported graphic", "Grafică importată", "Imagine importată")) Then Return False
            If Not Invoke(WaitControl(p_editor, ControlType.Button, "File", "Fișier")) Then Return False
            If Not ImportGraphic(p_editor, p_graphicPdfPath) Then Return False

            Report(If(p_showSignatureText, "Configurez aspectul CFP cu grafica importată și numele, data și ora din semnătura Adobe.",
                                          "Configurez aspectul CFP numai cu grafica importată."))
            If Not SetChecked(WaitControl(p_editor, ControlType.CheckBox, "Name", "Nume"), p_showSignatureText) Then Return False
            If Not SetChecked(WaitControl(p_editor, ControlType.CheckBox, "Date", "Data", "Dată"), p_showSignatureText) Then Return False
            If Not SetIfPresent(p_editor, False, "Distinguished name", "Nume distinctiv") Then Return False
            If Not SetIfPresent(p_editor, False, "Location", "Locație") Then Return False
            If Not SetIfPresent(p_editor, False, "Reason", "Motiv") Then Return False
            If Not SetIfPresent(p_editor, False, "Logo", "Siglă") Then Return False
            If Not SetIfPresent(p_editor, False, "Labels", "Etichete") Then Return False
            If Not InvokeAndWaitClosed(p_editor, "OK") Then Return False
            If Not InvokeAndWaitClosed(p_list, "OK") Then Return False
            If Not InvokeAndWaitClosed(p_prefs, "OK") Then Return False

            If p_verifyAfterSave AndAlso Not VerifySavedProfile(p_profileName) Then Return False
            Report("Profil CFP configurat în Adobe: «" & p_profileName & "».")
            CloseConfigurationWindow(p_fileTitle)
            Return True
        Catch p_error As Exception
            Return FailOperation("ConfigureCore", "configurarea profilului nu a putut continua", p_error)
        End Try
    End Function

    Private Function VerifySavedProfile(p_profileName As String) As Boolean
        Try
            If Not OpenPreferences() Then Return False
            Dim p_prefs As AutomationElement = WaitDialog("Preferences", "Preferințe")
            If p_prefs Is Nothing Then Return False
            If Not SelectItem(WaitControl(p_prefs, Nothing, "Signatures", "Semnături")) Then Return False
            If Not Invoke(WaitFor("Creation & Appearance → More", Function() FindCreationMore(p_prefs))) Then Return False
            Dim p_list As AutomationElement = WaitDialog("Digital Signature Creation and Appearance", "Creation and Appearance", "Creare și aspect")
            If p_list Is Nothing Then Return False
            Dim p_entries As AutomationElement = WaitFor("lista aspectelor Adobe", Function() FindProfileList(p_list))
            If p_entries Is Nothing Then Return False
            Dim p_saved As AutomationElement = WaitFor("profilul «" & p_profileName & "»", Function() FindProfile(p_entries, p_profileName))
            If Not SelectItem(p_saved) Then Return False
            If Not Invoke(WaitControl(p_list, ControlType.Button, "Edit", "Editare", "Modificare")) Then Return False
            Dim p_editor As AutomationElement = WaitDialog("Configure Signature Appearance", "Configure Appearance", "Configurare aspect semnătură")
            If p_editor Is Nothing Then Return False
            If Not RequireChecked(WaitControl(p_editor, ControlType.RadioButton, "Imported graphic", "Grafică importată", "Imagine importată")) Then Return False
            If Not RequireChecked(WaitControl(p_editor, ControlType.CheckBox, "Name", "Nume"), p_showSignatureText) Then Return False
            If Not RequireChecked(WaitControl(p_editor, ControlType.CheckBox, "Date", "Data", "Dată"), p_showSignatureText) Then Return False
            If Not InvokeAndWaitClosed(p_editor, "Cancel", "Anulare", "Revocare") Then Return False
            If Not InvokeAndWaitClosed(p_list, "OK") Then Return False
            If Not InvokeAndWaitClosed(p_prefs, "OK") Then Return False
            Report("Profil CFP recitit din Adobe: «" & p_profileName & "».")
            Return True
        Catch p_error As Exception
            Return FailOperation("VerifySavedProfile", "recitirea profilului salvat nu a putut continua", p_error)
        End Try
    End Function

    Private Sub CloseConfigurationWindow(p_fileTitle As String)
        Try
            If p_main = IntPtr.Zero OrElse Not AdobeNativeMethods.IsWindow(p_main) Then Return
            If Not IsAdobe(p_main) OrElse AdobeNativeMethods.GetTitle(p_main).IndexOf(p_fileTitle, StringComparison.OrdinalIgnoreCase) < 0 Then
                Report("Fereastra PDF de configurare nu mai este identificabilă pentru închidere.")
                Return
            End If
            Report("Închid fereastra Adobe folosită pentru configurare.")
            Dim p_teardown As New AdobeWindowTeardown()
            Dim p_outcome As AdobeTeardownOutcome = p_teardown.Run(p_main, AdobeNativeMethods.OwnerPid(p_main), Nothing,
                                                                     AdobeDetachMode.CloseWindow, p_timeoutMs)
            If p_outcome.Action = AdobeTeardownAction.Closed Then
                p_main = IntPtr.Zero
                Report("Fereastra Adobe de configurare s-a închis.")
            Else
                Report("Profilul este configurat, dar fereastra Adobe nu s-a închis: " & p_outcome.Message)
            End If
        Catch p_error As Exception
            GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller.CloseConfigurationWindow", p_error)
            Report("Profilul este configurat, dar închiderea ferestrei Adobe a întâmpinat o eroare: " & p_error.Message)

        End Try
    End Sub

    Private Function OpenPreferences() As Boolean
        Try
            If Cancelled() Then Return False
            If WaitFor("fereastra Adobe activă", Function()
                If Not AdobeNativeMethods.IsWindow(p_main) Then Return Nothing
                AdobeNativeMethods.SetForegroundWindow(p_main)
                Return If(AdobeNativeMethods.GetForegroundWindow() = p_main, AutomationElement.FromHandle(p_main), Nothing)
            End Function) Is Nothing Then Return False
            Dim p_inputs As AdobeNativeMethods.INPUT() = {
                AdobeNativeMethods.KeyInput(&H11US, False), AdobeNativeMethods.KeyInput(&H4BUS, False),
                AdobeNativeMethods.KeyInput(&H4BUS, True), AdobeNativeMethods.KeyInput(&H11US, True)}
            If AdobeNativeMethods.SendInput(CUInt(p_inputs.Length), p_inputs, Marshal.SizeOf(Of AdobeNativeMethods.INPUT)()) <> CUInt(p_inputs.Length) Then
                Return Fail("Nu s-a putut deschide fereastra de preferințe Adobe (Ctrl+K).")
            End If
            Return True
        Catch p_error As Exception
            Return FailOperation("OpenPreferences", "preferințele nu au putut fi deschise", p_error)
        End Try
    End Function

    Private Function ImportGraphic(p_editor As AutomationElement, p_path As String) As Boolean
        Try
            Dim p_dialog As AutomationElement = WaitDialog("Select Picture", "Select Graphic", "Open", "Deschidere", "Selectați imaginea", "Selectare imagine")
            If p_dialog Is Nothing Then Return False
            Dim p_browse As AutomationElement = Find(p_dialog, ControlType.Button, "Browse", "Răsfoire", "Parcurgere")
            Dim p_wrapper As AutomationElement = Nothing
            If p_browse IsNot Nothing Then
                p_wrapper = p_dialog
                If Not Invoke(p_browse) Then Return False
                p_dialog = WaitDialog("Open", "Deschidere", "Select File", "Selectați fișierul")
                If p_dialog Is Nothing Then Return False
            End If
            Dim p_fileDialogHandle As New IntPtr(p_dialog.Current.NativeWindowHandle)
            If p_fileDialogHandle = IntPtr.Zero Then Return Fail("Selectorul de fișiere Adobe nu are o fereastră identificabilă.")
            Report("Selector fișier Adobe: «" & AdobeNativeMethods.GetTitle(p_fileDialogHandle) & "», clasă " & AdobeNativeMethods.GetClass(p_fileDialogHandle) & ".")
            Dim p_name As AutomationElement = WaitFor("Nume fișier grafică", Function() FindEdit(p_dialog, "File name", "Nume fișier", "Numele fișierului"))
            If Not SetFilePickerPath(p_name, p_path) Then Return False
            If Not ConfirmFilePicker(p_dialog, p_fileDialogHandle) Then Return False
            If p_wrapper IsNot Nothing Then
                ' The Adobe wrapper may already have loaded the graphic by the time the native file chooser disappears.
                If WaitFor("grafică preluată în Select Picture", Function()
                    Dim p_file As AutomationElement = FindEdit(p_wrapper, "File", "Fișier", "RichEdit Control")
                    If p_file Is Nothing Then Return Nothing
                    Dim p_selected As String = ReadValue(p_file).Trim().Trim(""""c)
                    Return If(String.Equals(p_selected, p_path, StringComparison.OrdinalIgnoreCase) OrElse
                              p_selected.EndsWith(Path.GetFileName(p_path), StringComparison.OrdinalIgnoreCase), p_file, Nothing)
                End Function) Is Nothing Then Return False
                Report("Select Picture a preluat grafica: " & p_path)
                If Not InvokeAndWaitClosed(p_wrapper, "OK") Then Return False
            End If
            If WaitControl(p_editor, ControlType.CheckBox, "Name", "Nume") Is Nothing Then Return False
            Report("Grafica importată în aspect.")
            Return True
        Catch p_error As Exception
            Return FailOperation("ImportGraphic", "grafica nu a putut fi importată", p_error)
        End Try
    End Function

    Private Function SetFilePickerPath(p_element As AutomationElement, p_path As String) As Boolean
        Try
            If p_element Is Nothing OrElse Cancelled() Then Return False
            Dim p_handle As New IntPtr(p_element.Current.NativeWindowHandle)
            If p_handle <> IntPtr.Zero AndAlso AdobeNativeMethods.GetClass(p_handle).Equals("Edit", StringComparison.OrdinalIgnoreCase) Then
                ' Same native typing and read-back used by the PDFV2 Save As trap.
                If AdobeNativeMethods.TypeText(p_handle, p_path) AndAlso
                   String.Equals(AdobeNativeMethods.ReadText(p_handle), p_path, StringComparison.OrdinalIgnoreCase) Then Return True
            End If
            Return SetValue(p_element, p_path)
        Catch p_error As Exception
            Return FailOperation("SetFilePickerPath", "calea graficii nu a putut fi completată", p_error)
        End Try
    End Function

    Private Function ConfirmFilePicker(p_dialog As AutomationElement, p_handle As IntPtr) As Boolean
        Try
            If Cancelled() Then Return False
            If DialogClosed(p_handle) Then
                Report("Selectorul de fișiere s-a închis după completarea căii.")
                Return True
            End If

            ' The common Windows Open dialog accepts the same WM_COMMAND/IDOK as Save As.
            ' Restrict this route to the captured file picker with a live and enabled IDOK button.
            If AdobeNativeMethods.GetClass(p_handle).Equals("#32770", StringComparison.Ordinal) Then
                Dim p_hasOk As Boolean = AdobeNativeMethods.Descendants(p_handle).Any(Function(p_child)
                    Return AdobeNativeMethods.GetDlgCtrlID(p_child) = AdobeNativeMethods.IDOK AndAlso
                           AdobeNativeMethods.GetClass(p_child).Equals("Button", StringComparison.OrdinalIgnoreCase) AndAlso
                           AdobeNativeMethods.IsWindowVisible(p_child) AndAlso AdobeNativeMethods.IsWindowEnabled(p_child)
                End Function)
                If p_hasOk Then
                    Report("Confirm deschiderea fișierului grafic prin butonul nativ IDOK.")
                    If Not AdobeNativeMethods.PostMessage(p_handle, AdobeNativeMethods.WM_COMMAND, New IntPtr(AdobeNativeMethods.IDOK), IntPtr.Zero) Then
                        Return Fail("Adobe: comanda Open nu a putut fi trimisă selectorului de fișiere.")
                    End If
                    Return WaitFor("închiderea selectorului de fișiere", Function() If(DialogClosed(p_handle), AutomationElement.RootElement, Nothing)) IsNot Nothing
                End If
            End If

            Dim p_open As AutomationElement = WaitFor("Open / Deschidere / OK", Function()
                If DialogClosed(p_handle) Then Return AutomationElement.RootElement
                Return Find(p_dialog, ControlType.Button, "Open", "Deschidere", "OK")
            End Function)
            If p_open Is Nothing Then Return False
            If DialogClosed(p_handle) Then Return True
            If Not Invoke(p_open) Then Return False
            Return WaitFor("închiderea selectorului de fișiere", Function() If(DialogClosed(p_handle), AutomationElement.RootElement, Nothing)) IsNot Nothing
        Catch p_error As Exception
            Return FailOperation("ConfirmFilePicker", "selectorul de fișiere nu a putut fi confirmat", p_error)
        End Try
    End Function

    Private Shared Function DialogClosed(p_handle As IntPtr) As Boolean
        Return Not AdobeNativeMethods.IsWindow(p_handle) OrElse Not AdobeNativeMethods.IsWindowVisible(p_handle)
    End Function

    Private Shared Function ReadValue(p_element As AutomationElement) As String
        Dim p_pattern As Object = Nothing
        If p_element.TryGetCurrentPattern(ValuePattern.Pattern, p_pattern) Then
            Dim p_value As String = DirectCast(p_pattern, ValuePattern).Current.Value
            If Not String.IsNullOrEmpty(p_value) Then Return p_value
        End If
        If p_element.TryGetCurrentPattern(TextPattern.Pattern, p_pattern) Then
            Dim p_text As String = DirectCast(p_pattern, TextPattern).DocumentRange.GetText(-1)
            If Not String.IsNullOrEmpty(p_text) Then Return p_text
        End If
        Return AdobeNativeMethods.ReadText(New IntPtr(p_element.Current.NativeWindowHandle))
    End Function

    Private Function WaitDialog(ParamArray p_titles As String()) As AutomationElement
        Return WaitFor(String.Join(" / ", p_titles), Function() FindWindow(Function(p_handle) BelongsToAdobe(p_handle) AndAlso
            p_titles.Any(Function(p_title) DialogTitleMatches(AdobeNativeMethods.GetTitle(p_handle), p_title))))
    End Function

    Private Shared Function DialogTitleMatches(p_actual As String, p_expected As String) As Boolean
        Dim p_actualName As String = Normal(p_actual)
        Dim p_expectedName As String = Normal(p_expected)
        Return p_actualName = p_expectedName OrElse (p_expectedName.Length >= 18 AndAlso p_actualName.Contains(p_expectedName, StringComparison.Ordinal))
    End Function

    Private Function InvokeAndWaitClosed(p_dialog As AutomationElement, ParamArray p_buttons As String()) As Boolean
        Try
            If p_dialog Is Nothing OrElse Cancelled() Then Return False
            Dim p_handle As New IntPtr(p_dialog.Current.NativeWindowHandle)
            If p_handle = IntPtr.Zero Then Return Fail("Dialogul Adobe nu are o fereastră identificabilă.")
            If Not Invoke(WaitControl(p_dialog, ControlType.Button, p_buttons)) Then Return False
            Return WaitFor("închiderea dialogului", Function() If(Not AdobeNativeMethods.IsWindow(p_handle) OrElse Not AdobeNativeMethods.IsWindowVisible(p_handle),
                                                              AutomationElement.RootElement, Nothing)) IsNot Nothing
        Catch p_error As Exception
            Return FailOperation("InvokeAndWaitClosed", "dialogul nu a putut fi închis", p_error)
        End Try
    End Function

    Private Function WaitControl(p_root As AutomationElement, p_type As ControlType, ParamArray p_names As String()) As AutomationElement
        Return WaitFor(String.Join(" / ", p_names), Function() Find(p_root, p_type, p_names))
    End Function

    Private Function WaitFor(p_step As String, p_find As Func(Of AutomationElement)) As AutomationElement
        Dim p_clock As Stopwatch = Stopwatch.StartNew()
        Do
            If Cancelled() OrElse p_failure.Length <> 0 Then Return Nothing
            Try
                Dim p_found As AutomationElement = p_find()
                If p_found IsNot Nothing Then Return p_found
            Catch p_stale As ElementNotAvailableException
                ' Adobe may rebuild a dialog while it is opening.
            Catch p_error As Exception
                FailOperation("WaitFor", "eroare la identificarea «" & p_step & "»", p_error)
                Return Nothing
            End Try
            p_token.WaitHandle.WaitOne(150)
        Loop While p_clock.ElapsedMilliseconds < p_timeoutMs
        If Not Cancelled() Then Fail("Adobe: nu am identificat «" & p_step & "».")
        Return Nothing
    End Function

    Private Function Fail(p_message As String) As Boolean
        Interlocked.CompareExchange(p_failure, p_message, String.Empty)
        Return False
    End Function

    Private Function FailOperation(p_method As String, p_description As String, p_error As Exception) As Boolean
        GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller." & p_method, p_error)
        Return Fail("Adobe: " & p_description & ". " & p_error.Message)
    End Function

    Private Function Cancelled() As Boolean
        If Not p_token.IsCancellationRequested Then Return False
        Fail("Configurarea a fost întreruptă. Verificați profilul în Adobe înainte de reluare.")
        Return True
    End Function

    Private Shared Function FindWindow(p_predicate As Func(Of IntPtr, Boolean)) As AutomationElement
        Dim p_handles As New List(Of IntPtr)()
        AdobeNativeMethods.EnumWindows(Function(p_handle, p_extra)
            Try
                If AdobeNativeMethods.IsWindowVisible(p_handle) AndAlso p_predicate(p_handle) Then p_handles.Add(p_handle)
            Catch p_error As Exception
                GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller.FindWindow", p_error)
            End Try
            Return True
        End Function, IntPtr.Zero)
        If p_handles.Count <> 1 Then Return Nothing
        Return AutomationElement.FromHandle(p_handles(0))
    End Function

    Private Function BelongsToAdobe(p_handle As IntPtr) As Boolean
        If p_handle = p_main Then Return False
        If AdobeNativeMethods.OwnerPid(p_handle) = AdobeNativeMethods.OwnerPid(p_main) Then Return True
        Dim p_owner As IntPtr = AdobeNativeMethods.GetWindow(p_handle, 4UI) ' GW_OWNER
        While p_owner <> IntPtr.Zero
            If p_owner = p_main Then Return True
            p_owner = AdobeNativeMethods.GetWindow(p_owner, 4UI)
        End While
        Return False
    End Function

    Private Shared Function IsAdobe(p_handle As IntPtr) As Boolean
        Try
            Using p_process As Process = Process.GetProcessById(AdobeNativeMethods.OwnerPid(p_handle))
                Return String.Equals(p_process.ProcessName, "Acrobat", StringComparison.OrdinalIgnoreCase) OrElse
                       String.Equals(p_process.ProcessName, "AcroRd32", StringComparison.OrdinalIgnoreCase)
            End Using
        Catch p_error As ArgumentException
            Return False
        Catch p_error As InvalidOperationException
            Return False
        End Try
    End Function

    Private Shared Function Elements(p_root As AutomationElement, p_type As ControlType) As List(Of AutomationElement)
        Dim p_condition As Condition = If(p_type Is Nothing, Condition.TrueCondition,
            New PropertyCondition(AutomationElement.ControlTypeProperty, p_type))
        Return p_root.FindAll(TreeScope.Descendants, p_condition).Cast(Of AutomationElement)().
            Where(Function(p_element) p_element.Current.IsEnabled AndAlso Not p_element.Current.IsOffscreen).ToList()
    End Function

    Private Shared Function Find(p_root As AutomationElement, p_type As ControlType, ParamArray p_names As String()) As AutomationElement
        Dim p_matches As List(Of AutomationElement) = Elements(p_root, p_type).
            Where(Function(p_element) p_names.Any(Function(p_name) Normal(p_name) = Normal(p_element.Current.Name))).ToList()
        If p_matches.Count = 1 Then Return p_matches(0)
        ' Some providers expose both a list item and an identically named text element.
        Dim p_items As List(Of AutomationElement) = p_matches.Where(Function(p_element)
            Dim p_pattern As Object = Nothing
            Return p_element.TryGetCurrentPattern(SelectionItemPattern.Pattern, p_pattern)
        End Function).ToList()
        Return If(p_items.Count = 1, p_items(0), Nothing)
    End Function

    Private Shared Function FindEdit(p_root As AutomationElement, ParamArray p_names As String()) As AutomationElement
        Dim p_labeled As AutomationElement = Find(p_root, ControlType.Edit, p_names)
        If p_labeled IsNot Nothing Then Return p_labeled
        Dim p_edits As List(Of AutomationElement) = Elements(p_root, ControlType.Edit)
        Return If(p_edits.Count = 1, p_edits(0), Nothing)
    End Function

    Private Function FindProfile(p_root As AutomationElement, p_name As String) As AutomationElement
        Dim p_matches As List(Of AutomationElement) = Elements(p_root, Nothing).
            Where(Function(p_element) String.Equals(p_element.Current.Name, p_name, StringComparison.OrdinalIgnoreCase)).ToList()
        If p_matches.Count = 1 Then Return p_matches(0)
        Dim p_items As List(Of AutomationElement) = p_matches.Where(Function(p_element)
            Dim p_pattern As Object = Nothing
            Return p_element.TryGetCurrentPattern(SelectionItemPattern.Pattern, p_pattern)
        End Function).ToList()
        If p_items.Count = 1 Then Return p_items(0)
        If p_matches.Count > 1 Then Fail("Adobe afișează mai multe profiluri cu numele «" & p_name & "».")
        Return Nothing
    End Function

    Private Shared Function FindProfileList(p_root As AutomationElement) As AutomationElement
        ' Acrobat 26.3 exposes Appearances as a Tree with TreeItem profile entries.
        Dim p_appearances As AutomationElement = Find(p_root, ControlType.Tree, "Appearances", "Aspecte")
        If p_appearances IsNot Nothing Then Return p_appearances
        Dim p_lists As List(Of AutomationElement) = Elements(p_root, ControlType.Tree)
        If p_lists.Count = 0 Then p_lists = Elements(p_root, ControlType.List)
        If p_lists.Count = 0 Then p_lists = Elements(p_root, ControlType.DataGrid)
        If p_lists.Count = 0 Then p_lists = Elements(p_root, ControlType.Table)
        Return If(p_lists.Count = 1, p_lists(0), Nothing)
    End Function

    Private Shared Function FindCreationMore(p_root As AutomationElement) As AutomationElement
        Dim p_buttons As List(Of AutomationElement) = Elements(p_root, ControlType.Button).
            Where(Function(p_item) {"More", "Mai multe", "Mai mult"}.Any(Function(p_name) Normal(p_item.Current.Name) = Normal(p_name))).ToList()
        If p_buttons.Count = 1 Then Return p_buttons(0)
        Dim p_label As AutomationElement = Find(p_root, Nothing, "Creation & Appearance", "Creation and Appearance", "Creare și aspect")
        If p_label Is Nothing OrElse p_buttons.Count = 0 Then Return Nothing
        Dim p_y As Double = p_label.Current.BoundingRectangle.Top
        Dim p_ordered As List(Of AutomationElement) = p_buttons.OrderBy(Function(p_button) Math.Abs(p_button.Current.BoundingRectangle.Top - p_y)).ToList()
        If p_ordered.Count > 1 AndAlso Math.Abs(p_ordered(0).Current.BoundingRectangle.Top - p_y) = Math.Abs(p_ordered(1).Current.BoundingRectangle.Top - p_y) Then Return Nothing
        Return p_ordered(0)
    End Function

    Private Shared Function Normal(p_text As String) As String
        Return If(p_text, "").Replace("&", "").Trim().TrimEnd("."c, "…"c, ":"c).Trim().ToUpper(CultureInfo.InvariantCulture)
    End Function

    Private Function Invoke(p_element As AutomationElement) As Boolean
        Try
            If p_element Is Nothing OrElse Cancelled() Then Return False
            Dim p_pattern As Object = Nothing
            If p_element.TryGetCurrentPattern(InvokePattern.Pattern, p_pattern) Then
                Dim p_invoke As InvokePattern = DirectCast(p_pattern, InvokePattern)
                Dim p_name As String = p_element.Current.Name
                ' A modal dialog can block Invoke until it closes. Continue to locate the resulting dialog on our worker.
                Task.Run(Sub()
                    Try
                        If Not p_token.IsCancellationRequested Then p_invoke.Invoke()
                    Catch p_stale As ElementNotAvailableException
                        ' The modal action may have removed the control. The caller waits for the resulting window.
                        GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller.Invoke.Stale", p_stale)
                    Catch p_error As Exception
                        GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller.Invoke.Worker", p_error)
                        AdobeHostLog.Write("CFP: eroare la comanda «" & p_name & "»: " & p_error.Message)
                    End Try
                End Sub)
                Return True
            End If
            Dim p_handle As New IntPtr(p_element.Current.NativeWindowHandle)
            If p_handle <> IntPtr.Zero AndAlso AdobeNativeMethods.GetClass(p_handle).Equals("Button", StringComparison.OrdinalIgnoreCase) Then
                If AdobeNativeMethods.PostMessage(p_handle, AdobeNativeMethods.BM_CLICK, IntPtr.Zero, IntPtr.Zero) Then Return True
            End If
            Return Fail("Control Adobe fără acțiune accesibilă: " & p_element.Current.Name)
        Catch p_error As Exception
            Return FailOperation("Invoke", "comanda Adobe nu a putut fi executată", p_error)
        End Try
    End Function

    Private Function SelectItem(p_element As AutomationElement) As Boolean
        Try
            If p_element Is Nothing OrElse Cancelled() Then Return False
            Dim p_pattern As Object = Nothing
            If p_element.TryGetCurrentPattern(SelectionItemPattern.Pattern, p_pattern) Then
                DirectCast(p_pattern, SelectionItemPattern).Select()
                Return True
            ElseIf p_element.TryGetCurrentPattern(TogglePattern.Pattern, p_pattern) Then
                Return SetChecked(p_element, True)
            Else
                Return Invoke(p_element)
            End If
        Catch p_error As Exception
            Return FailOperation("SelectItem", "opțiunea nu a putut fi selectată", p_error)
        End Try
    End Function

    Private Function SetValue(p_element As AutomationElement, p_text As String) As Boolean
        Try
            If p_element Is Nothing OrElse Cancelled() Then Return False
            Dim p_pattern As Object = Nothing
            If p_element.TryGetCurrentPattern(ValuePattern.Pattern, p_pattern) Then
                Dim p_value As ValuePattern = DirectCast(p_pattern, ValuePattern)
                p_value.SetValue(p_text)
                If String.Equals(p_value.Current.Value, p_text, StringComparison.Ordinal) Then Return True
            Else
                Dim p_handle As New IntPtr(p_element.Current.NativeWindowHandle)
                If p_handle <> IntPtr.Zero AndAlso AdobeNativeMethods.WriteText(p_handle, p_text) AndAlso
                   String.Equals(AdobeNativeMethods.ReadText(p_handle), p_text, StringComparison.Ordinal) Then Return True
            End If
            Return Fail("Adobe nu a acceptat textul pentru «" & p_element.Current.Name & "».")
        Catch p_error As Exception
            Return FailOperation("SetValue", "valoarea controlului nu a putut fi modificată", p_error)
        End Try
    End Function

    Private Function SetChecked(p_element As AutomationElement, p_value As Boolean) As Boolean
        Try
            If p_element Is Nothing OrElse Cancelled() Then Return False
            Dim p_pattern As Object = Nothing
            If Not p_element.TryGetCurrentPattern(TogglePattern.Pattern, p_pattern) Then Return Fail("Bifă Adobe inaccesibilă: " & p_element.Current.Name)
            Dim p_toggle As TogglePattern = DirectCast(p_pattern, TogglePattern)
            If (p_toggle.Current.ToggleState = ToggleState.On) <> p_value Then p_toggle.Toggle()
            If p_toggle.Current.ToggleState <> If(p_value, ToggleState.On, ToggleState.Off) Then Return Fail("Bifa Adobe nu s-a modificat: " & p_element.Current.Name)
            Return True
        Catch p_error As Exception
            Return FailOperation("SetChecked", "bifa nu a putut fi modificată", p_error)
        End Try
    End Function

    Private Function SetIfPresent(p_root As AutomationElement, p_value As Boolean, ParamArray p_names As String()) As Boolean
        Try
            If Cancelled() Then Return False
            Dim p_element As AutomationElement = Find(p_root, ControlType.CheckBox, p_names)
            Return p_element Is Nothing OrElse SetChecked(p_element, p_value)
        Catch p_error As Exception
            Return FailOperation("SetIfPresent", "opțiunea «" & String.Join(" / ", p_names) & "» nu a putut fi accesată", p_error)
        End Try
    End Function

    Private Function RequireChecked(p_element As AutomationElement, Optional p_value As Boolean = True) As Boolean
        Try
            If p_element Is Nothing OrElse Cancelled() Then Return False
            Dim p_pattern As Object = Nothing
            If p_element.TryGetCurrentPattern(TogglePattern.Pattern, p_pattern) AndAlso
               DirectCast(p_pattern, TogglePattern).Current.ToggleState = If(p_value, ToggleState.On, ToggleState.Off) Then Return True
            If p_element.TryGetCurrentPattern(SelectionItemPattern.Pattern, p_pattern) AndAlso
               DirectCast(p_pattern, SelectionItemPattern).Current.IsSelected = p_value Then Return True
            Return Fail("Opțiunea Adobe nu a păstrat starea cerută pentru «" & p_element.Current.Name & "».")
        Catch p_error As Exception
            Return FailOperation("RequireChecked", "starea opțiunii nu a putut fi verificată", p_error)
        End Try
    End Function

    Private Sub ReportWindows()
        Try
            AdobeNativeMethods.EnumWindows(Function(p_handle, p_extra)
                Try
                    If Not AdobeNativeMethods.IsWindowVisible(p_handle) OrElse Not BelongsToAdobe(p_handle) OrElse
                       AdobeNativeMethods.GetWindow(p_handle, 4UI) = IntPtr.Zero Then Return True
                    Report("Dialog Adobe: " & AdobeNativeMethods.GetTitle(p_handle))
                    For Each p_element As AutomationElement In Elements(AutomationElement.FromHandle(p_handle), Nothing).Take(100)
                        Report("  " & p_element.Current.ControlType.ProgrammaticName & " | " & p_element.Current.Name & " | " & p_element.Current.AutomationId)
                    Next
                Catch p_error As Exception
                    GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller.ReportWindows.Window", p_error)
                End Try
                Return True
            End Function, IntPtr.Zero)
        Catch p_error As Exception
            GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller.ReportWindows", p_error)
        End Try
    End Sub

    Private Sub Report(p_message As String)
        Try
            AdobeHostLog.Write("CFP: " & p_message)
            p_log?.Invoke(p_message)
        Catch p_error As Exception
            GlobalErrorLog.Write("AdobeSignatureAppearanceInstaller.Report", p_error)
        End Try
    End Sub
End Class
