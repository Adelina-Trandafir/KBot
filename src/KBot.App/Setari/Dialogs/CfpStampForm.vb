Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports KBot.Common
Imports KBot.Controls

''' <summary>ADB0-07/08. Edits the graphic and installs its native Adobe appearance.</summary>
Public NotInheritable Class CfpStampForm
    Private ReadOnly p_unitKey As String
    Private ReadOnly p_log As Action(Of String)
    Private p_cancellation As CancellationTokenSource
    Private p_stampLayout As KBotGraphicLayout
    Private p_syncEditor As Boolean
    Private p_historyState As String
    Private ReadOnly p_undoHistory As New Stack(Of String)()
    Private ReadOnly p_redoHistory As New Stack(Of String)()

    Public Sub New()
        Me.New(String.Empty, String.Empty)
    End Sub

    Public Sub New(p_institution As String, p_unit As String, Optional p_report As Action(Of String) = Nothing)
        InitializeComponent()
        p_unitKey = If(p_unit, String.Empty)
        p_log = p_report
        Try
            p_stampLayout = CfpStampLayoutStore.Load()
            p_txtInstitution.Text = If(p_institution, String.Empty)
            If Not BindEditor() Then Return
            RecordLayoutChange()
            If p_stampLayout.HasCompanionArea Then p_lblStatus.Text = "Completați instituția și numărul sigiliului. Adobe completează numele, data și ora."
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.New", p_error)
            Report(p_error.Message)
        End Try
    End Sub

    Public ReadOnly Property ResultMessage As String
        Get
            Return p_lblStatus.Text
        End Get
    End Property

    Private Function CurrentProfile() As String
        Dim p_key As String = If(String.IsNullOrWhiteSpace(p_unitKey), p_txtInstitution.Text.Trim(), p_unitKey)
        Return CfpStampPdf.ProfileName(p_key, p_txtNumber.Text)
    End Function

    Private Sub InputsChanged(p_sender As Object, p_event As EventArgs) Handles p_txtInstitution.TextChanged, p_txtHolder.TextChanged, p_txtNumber.TextChanged
        Try
            p_lblProfile.Text = CurrentProfile()
            UpdateDrawingContent()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.InputsChanged", p_error)
        End Try
    End Sub

    Private Sub UpdateDrawingContent()
        If p_stampLayout Is Nothing Then Return
        CfpStampPdf.SetContent(p_stampLayout, p_txtInstitution.Text, p_txtHolder.Text, p_txtNumber.Text, True)
        p_graphicEditor.RefreshDrawing()
    End Sub

    Private Function BindEditor(Optional p_keepViewport As Boolean = False) As Boolean
        p_syncEditor = True
        Try
            Dim p_selectedKey As String = p_graphicEditor.SelectedElement?.Key
            Dim p_selectedElement As KBotGraphicElement = p_stampLayout.Triangle
            If p_keepViewport Then
                p_selectedElement = p_stampLayout.Elements.FirstOrDefault(Function(p_element) p_element.Key = p_selectedKey)
            End If
            p_variantCombo.SelectedIndex = If(p_stampLayout.HasCompanionArea, 1, 0)
            p_lblHolder.Visible = Not p_stampLayout.HasCompanionArea
            p_txtHolder.Visible = Not p_stampLayout.HasCompanionArea
            p_graphicEditor.CompanionPreviewText = "Nume din certificat" & vbCrLf & "AAAA.LL.ZZ HH:MM:SS" & vbCrLf & "+00'00'"
            UpdateDrawingContent()
            p_graphicEditor.SetLayout(p_stampLayout, p_keepViewport)
            p_elementCombo.Items.Clear()
            p_elementCombo.Items.AddRange(p_stampLayout.Elements.Cast(Of Object)().ToArray())
            p_elementCombo.SelectedItem = p_selectedElement
            p_graphicEditor.SelectElement(p_selectedElement)
            p_properties.SelectedObject = p_selectedElement
            p_zoom.Value = Math.Clamp(p_graphicEditor.ZoomPercent, CInt(p_zoom.Minimum), CInt(p_zoom.Maximum))
            p_aspectRatio.Value = CDec(p_stampLayout.TargetAspectRatio.GetValueOrDefault(CfpStampPdf.p_defaultAspectRatio))
            Return True
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.BindEditor", p_error)
            Report("Macheta nu a putut fi afișată: " & p_error.Message)
            Return False
        Finally
            p_syncEditor = False
        End Try
    End Function

    Private Sub VariantChanged(p_sender As Object, p_event As EventArgs) Handles p_variantCombo.SelectedIndexChanged
        If p_syncEditor OrElse p_stampLayout Is Nothing OrElse p_variantCombo.SelectedIndex < 0 Then Return
        Dim p_withSignature As Boolean = (p_variantCombo.SelectedIndex = 1)
        If p_withSignature = p_stampLayout.HasCompanionArea Then Return
        Try
            Dim p_previous As KBotGraphicLayout = p_stampLayout
            Dim p_aspect As Single? = p_stampLayout.TargetAspectRatio
            p_stampLayout = CfpStampPdf.DefaultLayout(p_withSignature)
            p_stampLayout.TargetAspectRatio = p_aspect
            If Not BindEditor() Then
                p_stampLayout = p_previous
                BindEditor(p_keepViewport:=True)
                Return
            End If
            RecordLayoutChange()
            Report(If(p_withSignature, "Adobe completează numele, data și ora. Configurarea actualizează profilul existent.",
                                      "Grafica integrală folosește numele titularului CFP. Configurarea actualizează profilul existent."))
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.VariantChanged", p_error)
            Report(p_error.Message)
        End Try
    End Sub

    Private Sub RecordLayoutChange()
        Try
            If p_syncEditor OrElse p_stampLayout Is Nothing Then Return
            Dim p_snapshot As String = CfpStampLayoutStore.SerializeLayout(p_stampLayout)
            If p_snapshot Is Nothing Then
                Report("Modificarea machetei nu a putut fi înregistrată în istoricul Undo/Redo.")
                Return
            End If
            If String.Equals(p_snapshot, p_historyState, StringComparison.Ordinal) Then Return
            If p_historyState IsNot Nothing Then p_undoHistory.Push(p_historyState)
            p_historyState = p_snapshot
            p_redoHistory.Clear()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.RecordLayoutChange", p_error)
            Report("Istoricul machetei nu a putut fi actualizat: " & p_error.Message)
        End Try
    End Sub

    Private Function RestoreLayout(p_source As Stack(Of String), p_destination As Stack(Of String)) As Boolean
        If p_source.Count = 0 OrElse p_historyState Is Nothing Then Return False
        Dim p_snapshot As String = p_source.Peek()
        Dim p_restored As KBotGraphicLayout = CfpStampLayoutStore.DeserializeLayout(p_snapshot)
        If p_restored Is Nothing Then
            Report("Starea machetei nu a putut fi restaurată din istoric.")
            Return False
        End If

        Dim p_previous As KBotGraphicLayout = p_stampLayout
        Try
            p_stampLayout = p_restored
            If Not BindEditor(p_keepViewport:=True) Then
                p_stampLayout = p_previous
                BindEditor(p_keepViewport:=True)
                Return False
            End If
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.RestoreLayout", p_error)
            p_stampLayout = p_previous
            Try
                BindEditor(p_keepViewport:=True)
            Catch p_restoreError As Exception
                GlobalErrorLog.Write("CfpStampForm.RestoreLayout previous", p_restoreError)
            End Try
            Report(p_error.Message)
            Return False
        End Try

        p_destination.Push(p_historyState)
        p_source.Pop()
        p_historyState = p_snapshot
        Return True
    End Function

    Protected Overrides Function ProcessCmdKey(ByRef p_message As Message, p_keyData As Keys) As Boolean
        Try
            If p_stampLayout Is Nothing OrElse p_cancellation IsNot Nothing OrElse p_txtInstitution.ContainsFocus OrElse
               p_txtHolder.ContainsFocus OrElse p_txtNumber.ContainsFocus Then
                Return MyBase.ProcessCmdKey(p_message, p_keyData)
            End If

            Select Case p_keyData
                Case Keys.Control Or Keys.Z, Keys.Control Or Keys.Y
                    If p_graphicEditor.Capture Then Return True
                    If p_keyData = (Keys.Control Or Keys.Z) Then
                        If RestoreLayout(p_undoHistory, p_redoHistory) Then Report("Modificarea machetei a fost anulată.")
                    Else
                        If RestoreLayout(p_redoHistory, p_undoHistory) Then Report("Modificarea machetei a fost refăcută.")
                    End If
                    Return True
            End Select
            Return MyBase.ProcessCmdKey(p_message, p_keyData)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.ProcessCmdKey", p_error)
            Report(p_error.Message)
            Return False
        End Try
    End Function

    Private Sub EditorSelectionChanged(p_element As KBotGraphicElement) Handles p_graphicEditor.SelectionChanged
        If p_syncEditor Then Return
        Try
            p_syncEditor = True
            p_elementCombo.SelectedItem = p_element
            p_properties.SelectedObject = p_element
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.EditorSelectionChanged", p_error)
        Finally
            p_syncEditor = False
        End Try
    End Sub

    Private Sub ElementSelectionChanged(p_sender As Object, p_event As EventArgs) Handles p_elementCombo.SelectedIndexChanged
        If p_syncEditor Then Return
        Try
            p_syncEditor = True
            Dim p_element As KBotGraphicElement = TryCast(p_elementCombo.SelectedItem, KBotGraphicElement)
            p_graphicEditor.SelectElement(p_element)
            p_properties.SelectedObject = p_element
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.ElementSelectionChanged", p_error)
        Finally
            p_syncEditor = False
        End Try
    End Sub

    Private Sub ElementSelectionCommitted(p_sender As Object, p_event As EventArgs) Handles p_elementCombo.SelectionChangeCommitted
        Try
            ' Allow the next arrow key to edit the selected object after the combo closes.
            BeginInvoke(New Action(Sub()
                                       Try
                                           If Not IsDisposed AndAlso Not Disposing Then p_graphicEditor.Focus()
                                       Catch p_focusError As Exception
                                           GlobalErrorLog.Write("CfpStampForm.ElementSelectionCommitted focus", p_focusError)
                                       End Try
                                   End Sub))
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.ElementSelectionCommitted", p_error)
        End Try
    End Sub

    Private Sub EditorElementChanged(p_element As KBotGraphicElement) Handles p_graphicEditor.PositionChanged, p_graphicEditor.ElementResized
        Try
            If ReferenceEquals(p_properties.SelectedObject, p_element) Then p_properties.Refresh()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.EditorElementChanged", p_error)
        End Try
    End Sub

    Private Sub EditorEditCompleted() Handles p_graphicEditor.EditCompleted
        Try
            RecordLayoutChange()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.EditorEditCompleted", p_error)
        End Try
    End Sub

    Private Sub PropertyChanged(p_sender As Object, p_event As PropertyValueChangedEventArgs) Handles p_properties.PropertyValueChanged
        If p_syncEditor Then Return
        Try
            RecordLayoutChange()
            p_graphicEditor.RefreshDrawing()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.PropertyChanged", p_error)
        End Try
    End Sub

    Private Sub EditorZoomChanged(p_percent As Integer) Handles p_graphicEditor.ZoomChanged
        If p_syncEditor Then Return
        Try
            p_syncEditor = True
            p_zoom.Value = Math.Clamp(p_percent, CInt(p_zoom.Minimum), CInt(p_zoom.Maximum))
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.EditorZoomChanged", p_error)
        Finally
            p_syncEditor = False
        End Try
    End Sub

    Private Sub ZoomValueChanged(p_sender As Object, p_event As EventArgs) Handles p_zoom.ValueChanged
        If p_syncEditor Then Return
        Try
            p_graphicEditor.SetZoomPercent(CInt(p_zoom.Value))
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.ZoomValueChanged", p_error)
        End Try
    End Sub

    Private Sub FitClick(p_sender As Object, p_event As EventArgs) Handles p_btnFit.Click
        Try
            p_graphicEditor.FitToView()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.FitClick", p_error)
        End Try
    End Sub

    Private Sub AspectRatioChanged(p_sender As Object, p_event As EventArgs) Handles p_aspectRatio.ValueChanged
        If p_syncEditor OrElse p_stampLayout Is Nothing Then Return
        Try
            p_stampLayout.TargetAspectRatio = CSng(p_aspectRatio.Value)
            RecordLayoutChange()
            p_graphicEditor.FitToView()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.AspectRatioChanged", p_error)
        End Try
    End Sub

    Private Sub SaveLayoutClick(p_sender As Object, p_event As EventArgs) Handles p_btnSaveLayout.Click
        Try
            Dim p_message As String = CfpStampLayoutStore.Save(p_stampLayout)
            Report(If(p_message.Length = 0, "Macheta CFP a fost salvată.", "Macheta nu s-a putut salva: " & p_message))
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.SaveLayoutClick", p_error)
            Report(p_error.Message)
        End Try
    End Sub

    Private Sub ResetLayoutClick(p_sender As Object, p_event As EventArgs) Handles p_btnResetLayout.Click
        Try
            Dim p_previous As KBotGraphicLayout = p_stampLayout
            If p_previous Is Nothing Then Return
            p_stampLayout = CfpStampPdf.DefaultLayout(p_stampLayout.HasCompanionArea)
            If Not BindEditor() Then
                p_stampLayout = p_previous
                BindEditor(p_keepViewport:=True)
                Return
            End If
            RecordLayoutChange()
            Report("Macheta implicită este afișată. Apăsați «Salvează macheta» pentru a o păstra.")
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.ResetLayoutClick", p_error)
            Report(p_error.Message)
        End Try
    End Sub

    Private Sub ExportClick(p_sender As Object, p_event As EventArgs) Handles p_btnExport.Click
        Try
            Using p_dialog As New SaveFileDialog With {.Filter = "PDF (*.pdf)|*.pdf", .DefaultExt = "pdf", .AddExtension = True,
                                                       .FileName = SafeFileName(CurrentProfile()) & ".pdf"}
                If p_dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                Dim p_message As String = CfpStampPdf.Write(p_dialog.FileName, p_stampLayout, p_txtInstitution.Text, p_txtHolder.Text, p_txtNumber.Text)
                If p_message.Length <> 0 Then
                    Report(p_message)
                    Return
                End If
                Report(If(p_stampLayout.HasCompanionArea, "Grafica pentru jumătatea stângă a rubricii a fost exportată: ", "Grafica a fost exportată: ") & p_dialog.FileName)
            End Using
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.ExportClick", p_error)
            Report(p_error.Message)
        End Try
    End Sub

    Private Async Sub ConfigureClick(p_sender As Object, p_event As EventArgs) Handles p_btnConfigure.Click
        Dim p_path As String = Nothing
        Dim p_graphicReady As Boolean = False
        Try
            TempPdfStore.EnsureRoot()
            p_path = TempPdfStore.PathFor("KBOT-CFP-" & Guid.NewGuid().ToString("N") & ".pdf")
            Dim p_graphicMessage As String = CfpStampPdf.Write(p_path, p_stampLayout, p_txtInstitution.Text, p_txtHolder.Text, p_txtNumber.Text)
            If p_graphicMessage.Length <> 0 Then
                Report(p_graphicMessage)
                Return
            End If
            p_graphicReady = True
            Dim p_profile As String = CurrentProfile()
            p_cancellation = New CancellationTokenSource()
            SetBusy(True)
            Report("Se configurează «" & p_profile & "» în Adobe. Grafica: " & p_path)
            Dim p_message As String = Await AdobeSignatureAppearanceInstaller.ConfigureAsync(p_profile, p_path, AddressOf Report, p_cancellation.Token, p_stampLayout.HasCompanionArea)
            If String.IsNullOrEmpty(p_message) Then
                Dim p_saveMessage As String = CfpStampLayoutStore.Save(p_stampLayout)
                Report("Aspectul este disponibil în Adobe: " & p_profile & If(p_saveMessage.Length = 0, Environment.NewLine & "Macheta a fost salvată.",
                    Environment.NewLine & "Macheta nu s-a putut salva: " & p_saveMessage))
            Else
                Dim p_status As String = "Configurarea nu s-a încheiat: " & p_message & Environment.NewLine & "Grafică disponibilă: " & p_path &
                    Environment.NewLine & ManualAppearanceInstructions()
                Report(p_status)
                KBotMessage.Show(Me, p_status, "Configurare ștampilă CFP", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch p_cancelled As OperationCanceledException
            Report("Configurarea a fost întreruptă. Verificați profilul în Adobe înainte de reluare.")
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.ConfigureClick", p_error)
            If p_graphicReady Then
                Report("Configurarea nu s-a încheiat: " & p_error.Message & Environment.NewLine & "Grafică disponibilă: " & p_path &
                       Environment.NewLine & ManualAppearanceInstructions())
            Else
                Report("Grafica CFP nu a putut fi generată: " & p_error.Message)
            End If
        Finally
            Try
                If p_cancellation IsNot Nothing Then p_cancellation.Dispose()
            Catch p_cleanupError As Exception
                GlobalErrorLog.Write("CfpStampForm.ConfigureClick.DisposeCancellation", p_cleanupError)
            Finally
                p_cancellation = Nothing
                SetBusy(False)
            End Try
        End Try
    End Sub

    Private Function ManualAppearanceInstructions() As String
        Return "Manual în Adobe: Preferences → Signatures → Creation & Appearance → More. " &
               "Alegeți «" & CurrentProfile() & "» și Edit (New dacă profilul lipsește). Importați grafica și " &
               If(p_stampLayout IsNot Nothing AndAlso p_stampLayout.HasCompanionArea, "activați Name și Date.", "dezactivați Name și Date.")
    End Function

    Private Sub SetBusy(p_busy As Boolean)
        Try
            If IsDisposed OrElse Disposing Then Return
            p_variantCombo.Enabled = Not p_busy
            p_txtInstitution.Enabled = Not p_busy
            p_txtHolder.Enabled = Not p_busy
            p_txtNumber.Enabled = Not p_busy
            p_graphicEditor.Enabled = Not p_busy
            p_properties.Enabled = Not p_busy
            p_elementCombo.Enabled = Not p_busy
            p_zoom.Enabled = Not p_busy
            p_aspectRatio.Enabled = Not p_busy
            p_btnFit.Enabled = Not p_busy
            p_btnSaveLayout.Enabled = Not p_busy
            p_btnResetLayout.Enabled = Not p_busy
            p_btnExport.Enabled = Not p_busy
            p_btnConfigure.Enabled = Not p_busy
            p_btnClose.Text = If(p_busy, "Oprește configurarea", "Închide")
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.SetBusy", p_error)
            Report("Comenzile formularului nu au putut fi actualizate: " & p_error.Message)
        End Try
    End Sub

    Private Sub Report(p_message As String)
        Try
            If IsDisposed OrElse Disposing Then Return
            If InvokeRequired Then
                If IsHandleCreated Then BeginInvoke(New Action(Of String)(AddressOf Report), p_message)
                Return
            End If
            p_lblStatus.Text = p_message
            p_log?.Invoke(p_message)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.Report", p_error)
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            If p_properties Is Nothing Then Return
            ' Match the property sheets used by ThemeEditorForm and SetariTemaView.
            Dim p_palette As ThemePalette = ThemeManager.Current.Palette
            p_properties.BackColor = p_palette.SurfaceColor
            p_properties.ViewBackColor = p_palette.InputBackColor
            p_properties.ViewForeColor = p_palette.InputTextColor
            p_properties.LineColor = p_palette.BorderColor
            p_properties.CategoryForeColor = p_palette.TextColor
            p_properties.CategorySplitterColor = p_palette.BorderColor
            p_properties.ViewBorderColor = p_palette.BorderColor
            p_properties.HelpBackColor = p_palette.SurfaceColor
            p_properties.HelpForeColor = p_palette.TextDimColor
            p_properties.HelpBorderColor = p_palette.BorderColor
            p_properties.SelectedItemWithFocusBackColor = p_palette.AccentColor
            p_properties.SelectedItemWithFocusForeColor = p_palette.AccentTextColor
            p_properties.DisabledItemForeColor = p_palette.DisabledTextColor
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.OnThemeChanged", p_error)
        End Try
    End Sub

    Private Sub CloseClick(p_sender As Object, p_event As EventArgs) Handles p_btnClose.Click
        Try
            If p_cancellation IsNot Nothing Then
                p_cancellation.Cancel()
                Return
            End If
            Close()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.CloseClick", p_error)
            Report(p_error.Message)
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(p_event As FormClosingEventArgs)
        Try
            If p_cancellation IsNot Nothing Then
                p_event.Cancel = True
                p_cancellation.Cancel()
            End If
            MyBase.OnFormClosing(p_event)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampForm.OnFormClosing", p_error)
            Report(p_error.Message)
        End Try
    End Sub

    Private Shared Function SafeFileName(p_text As String) As String
        For Each p_invalid As Char In Path.GetInvalidFileNameChars()
            p_text = p_text.Replace(p_invalid, "_"c)
        Next
        Return p_text
    End Function
End Class
