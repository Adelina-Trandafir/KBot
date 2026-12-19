Option Strict On
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' SLICE-PDF01-03: the visual editor of ONE signature (unit, role, holder, variant, seal number), a modal window of the main
''' window. The commands (default layout, Adobe configuration, save) are in the ribbon of the main window
''' (<c>CfpSignatureForm.Ribbon.vb</c>); the drawing commands are in the context menus. The window contains the drawing,
''' the element chooser with its properties, and the explanations. Replaces <c>CfpStampForm</c>.
''' </summary>
Public Class CfpSignatureForm

    Private ReadOnly _unit As String
    Private ReadOnly _role As String
    Private ReadOnly _holder As String
    Private ReadOnly _variant As Integer
    Private ReadOnly _seal As String
    Private ReadOnly _key As String
    Private _layout As KBotGraphicLayout
    Private _sync As Boolean
    Private _busy As Boolean
    Private _cancellation As CancellationTokenSource
    Private _historyState As String
    Private _savedState As String
    Private ReadOnly _undoHistory As New Stack(Of String)()
    Private ReadOnly _redoHistory As New Stack(Of String)()

    ''' <summary>Designer only.</summary>
    Public Sub New()
        Me.New(String.Empty, String.Empty, String.Empty, 1, String.Empty)
    End Sub

    ''' <param name="k_variant">1 = whole graphic, 2 = graphic with the Adobe signature area.</param>
    Public Sub New(k_unit As String, k_role As String, k_holder As String, k_variant As Integer, k_seal As String)
        InitializeComponent()
        _unit = If(k_unit, String.Empty)
        _role = If(k_role, String.Empty)
        _holder = If(k_holder, String.Empty)
        _variant = If(k_variant = 2, 2, 1)
        _seal = If(k_seal, String.Empty)
        _key = CfpStampLayoutStore.KeyFor(_unit, _role, _holder, _variant)
        Try
            Dim k_title As String = "Semnătura CFPP — " & JoinNonEmpty(_unit, _role, _holder, "varianta " & _variant.ToString(CultureInfo.InvariantCulture))
            Text = "K-BOT — " & k_title
            capBar.Text = Text
            _layout = CfpStampLayoutStore.Load(_key, _variant = 2)
            If _layout.HasCompanionArea <> (_variant = 2) Then _layout = CfpStampPdf.DefaultLayout(_variant = 2)
            FillExplanations()
            If BindEditor() Then
                RecordLayoutChange()
                _savedState = _historyState
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.New", ex)
            KBotMessage.Show("Macheta semnăturii nu a putut fi pregătită. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Shared Function JoinNonEmpty(ParamArray k_parts As String()) As String
        Return String.Join(" / ", k_parts.Where(Function(k_part) Not String.IsNullOrWhiteSpace(k_part)))
    End Function

    Private Sub FillExplanations()
        treeExplicatii.BeginUpdate()
        Try
            treeExplicatii.Clear()
            treeExplicatii.AddNode(KBotTextTreeKind.Title, "Desenul")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Click pe un element pentru proprietăți, tragere pentru poziționare.")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Ctrl + click adaugă sau scoate elemente din selecție. Conturul continuu marchează ultimul element selectat, folosit ca referință. Trage grupul sau folosește săgețile pentru deplasare.")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Click dreapta pe un element din grup pentru centrare, aliniere sau egalizarea dimensiunilor. Proprietățile afișate sunt ale elementului de referință.")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Trage colțurile pătrate pentru redimensionare și mânerul rotund pentru rotire. Textul se redimensionează proporțional.")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Editează Text și Unghi (°) în proprietăți. Cu Text automat activ, alege câmpul preluat din semnătură.")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Click dreapta pe un element selectat individual pentru copiere, lipire, duplicare și ștergere. Click dreapta pe fundalul editorului pentru adăugare, lipire, raport, zoom și centrare.")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Rotița mouse-ului = zoom; tragerea fundalului = deplasare.")
            treeExplicatii.AddNode(KBotTextTreeKind.Title, "Tastatura")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Săgeți = deplasare (0,5 pt); cu Ctrl = deplasare fină (0,1 pt).")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Pentru un element selectat individual, Shift + săgeți = redimensionare (0,5 pt); Ctrl + Shift + săgeți = redimensionare fină (0,1 pt).")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Alt + săgeți = rotire (1°); Alt + Shift + săgeți = rotire fină (0,1°). Stânga/sus scade unghiul, dreapta/jos îl mărește.")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Ctrl + V = lipește. Pentru un element selectat individual, Ctrl + C = copiază, Ctrl + D = duplică, Del = șterge.")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "Ctrl + Z = anulează modificarea; Ctrl + Y = o reface.")
            treeExplicatii.AddNode(KBotTextTreeKind.Title, If(_variant = 2, "Varianta 2 — grafică și semnătură Adobe", "Varianta 1 — grafică integrală"))
            treeExplicatii.AddNode(KBotTextTreeKind.Content, If(_variant = 2,
                "Adobe completează numele, data și ora în jumătatea din dreapta a rubricii.",
                "Grafica folosește numele titularului din tabelul «Semnare DDF»."))
            treeExplicatii.AddNode(KBotTextTreeKind.Title, "Butoanele din ribbon")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "«Macheta implicită» aduce macheta de la început; se păstrează numai după «Salvare».")
            treeExplicatii.AddNode(KBotTextTreeKind.Content, "«Config. în Adobe» scrie grafica în profilul Adobe al semnăturii.")
            treeExplicatii.ExpandAll()
        Finally
            treeExplicatii.EndUpdate()
        End Try
    End Sub

    ' ── The layout on screen ────────────────────────────────────────────────────

    Private Sub UpdateDrawingContent()
        If _layout Is Nothing Then Return
        CfpStampPdf.SetContent(_layout, _unit, _holder, _seal, True)
        graphicEditor.RefreshDrawing()
    End Sub

    Private Function BindEditor(Optional k_keepViewport As Boolean = False, Optional p_selectionKey As String = Nothing) As Boolean
        _sync = True
        Try
            Dim p_selectionKeys As String() = graphicEditor.SelectedElements.Select(Function(p_element) p_element.Key).ToArray()
            Dim k_selected As KBotGraphicElement = _layout.Elements.FirstOrDefault()
            If p_selectionKey IsNot Nothing Then
                k_selected = _layout.Elements.FirstOrDefault(Function(p_element) p_element.Key = p_selectionKey)
            End If
            graphicEditor.CompanionPreviewText = "Nume din certificat" & vbCrLf & "AAAA.LL.ZZ HH:MM:SS" & vbCrLf & "+00'00'"
            UpdateDrawingContent()
            graphicEditor.SetLayout(_layout, k_keepViewport)
            cmbElement.Items.Clear()
            For Each k_element As KBotGraphicElement In _layout.Elements
                cmbElement.Items.Add(k_element)
            Next
            If k_keepViewport AndAlso p_selectionKey Is Nothing Then
                graphicEditor.SelectElements(p_selectionKeys.Select(Function(p_key) _layout.Elements.FirstOrDefault(Function(p_element) p_element.Key = p_key)))
            Else
                graphicEditor.SelectElement(k_selected)
            End If
            cmbElement.SelectedItem = graphicEditor.SelectedElement
            propElement.SelectedObject = graphicEditor.SelectedElement
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.BindEditor", ex)
            KBotMessage.Show(Me, "Macheta nu a putut fi afișată. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        Finally
            _sync = False
        End Try
    End Function

    Private Sub SelectRatio(p_value As Single)
        Try
            If _sync OrElse _layout Is Nothing OrElse _busy Then Return
            If _layout.TargetAspectRatio.HasValue AndAlso Math.Abs(_layout.TargetAspectRatio.Value - p_value) < 0.005F Then Return
            _layout.TargetAspectRatio = p_value
            RecordLayoutChange()
            graphicEditor.FitToView()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.SelectRatio", p_error)
        End Try
    End Sub

    ' ── Undo / redo ─────────────────────────────────────────────────────────────

    Private Sub RecordLayoutChange()
        Try
            If _sync OrElse _layout Is Nothing Then Return
            Dim k_snapshot As String = CfpStampLayoutStore.SerializeLayout(_layout)
            If k_snapshot Is Nothing Then Return
            If String.Equals(k_snapshot, _historyState, StringComparison.Ordinal) Then Return
            If _historyState IsNot Nothing Then _undoHistory.Push(_historyState)
            _historyState = k_snapshot
            _redoHistory.Clear()
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.RecordLayoutChange", ex)
        End Try
    End Sub

    Private Function RestoreLayout(k_source As Stack(Of String), k_destination As Stack(Of String)) As Boolean
        If k_source.Count = 0 OrElse _historyState Is Nothing Then Return False
        Dim k_snapshot As String = k_source.Peek()
        Dim k_restored As KBotGraphicLayout = CfpStampLayoutStore.DeserializeLayout(k_snapshot)
        If k_restored Is Nothing Then Return False
        Dim k_previous As KBotGraphicLayout = _layout
        _layout = k_restored
        If Not BindEditor(k_keepViewport:=True) Then
            _layout = k_previous
            BindEditor(k_keepViewport:=True)
            Return False
        End If
        k_destination.Push(_historyState)
        k_source.Pop()
        _historyState = k_snapshot
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Return True
    End Function

    ' UI boundary (key handling): log and let the base decide.
    Protected Overrides Function ProcessCmdKey(ByRef k_message As Message, k_keyData As Keys) As Boolean
        Try
            If _layout Is Nothing OrElse _busy Then Return MyBase.ProcessCmdKey(k_message, k_keyData)
            If k_keyData = (Keys.Control Or Keys.Z) OrElse k_keyData = (Keys.Control Or Keys.Y) Then
                If graphicEditor.Capture Then Return True
                If k_keyData = (Keys.Control Or Keys.Z) Then
                    RestoreLayout(_undoHistory, _redoHistory)
                Else
                    RestoreLayout(_redoHistory, _undoHistory)
                End If
                Return True
            End If
            If graphicEditor.ContainsFocus Then
                Select Case k_keyData
                    Case Keys.Control Or Keys.C, Keys.Control Or Keys.V, Keys.Control Or Keys.D, Keys.Delete
                        If graphicEditor.Capture Then Return True
                        If graphicEditor.SelectedElements.Count > 1 AndAlso k_keyData <> (Keys.Control Or Keys.V) Then Return True
                        Dim p_element As KBotGraphicElement = graphicEditor.SelectedElement
                        Select Case k_keyData
                            Case Keys.Control Or Keys.C
                                If p_element IsNot Nothing Then CopyElement(p_element)
                            Case Keys.Control Or Keys.V
                                PasteElement()
                            Case Keys.Control Or Keys.D
                                If p_element IsNot Nothing Then DuplicateElement(p_element)
                            Case Keys.Delete
                                If p_element IsNot Nothing Then RemoveElement(p_element)
                        End Select
                        Return True
                End Select
            End If
            Return MyBase.ProcessCmdKey(k_message, k_keyData)
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.ProcessCmdKey", ex)
            Return False
        End Try
    End Function

    ' ── Events of the controls (UI boundaries: log and swallow) ─────────────────

    Private Sub Editor_SelectionChanged(k_element As KBotGraphicElement) Handles graphicEditor.SelectionChanged
        If _sync Then Return
        Try
            _sync = True
            cmbElement.SelectedItem = k_element
            propElement.SelectedObject = k_element
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.Editor_SelectionChanged", ex)
        Finally
            _sync = False
        End Try
    End Sub

    Private Sub Element_Changed(sender As Object, e As EventArgs) Handles cmbElement.SelectedIndexChanged
        If _sync Then Return
        Try
            _sync = True
            Dim k_element As KBotGraphicElement = TryCast(cmbElement.SelectedItem, KBotGraphicElement)
            graphicEditor.SelectElement(k_element)
            propElement.SelectedObject = k_element
            If k_element IsNot Nothing Then
                BeginInvoke(New Action(Sub()
                                           Try
                                               If Not IsDisposed AndAlso Not Disposing Then graphicEditor.Focus()
                                           Catch p_focusError As Exception
                                               GlobalErrorLog.Write("CfpSignatureForm.Element_Changed.Focus", p_focusError)
                                           End Try
                                       End Sub))
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.Element_Changed", ex)
        Finally
            _sync = False
        End Try
    End Sub

    Private Sub Editor_ElementChanged(k_element As KBotGraphicElement) Handles graphicEditor.PositionChanged, graphicEditor.ElementResized, graphicEditor.ElementRotated
        Try
            If ReferenceEquals(propElement.SelectedObject, k_element) Then propElement.Refresh()
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.Editor_ElementChanged", ex)
        End Try
    End Sub

    Private Sub Editor_EditCompleted() Handles graphicEditor.EditCompleted
        RecordLayoutChange()
    End Sub

    Private Sub Properties_Changed(sender As Object, e As PropertyValueChangedEventArgs) Handles propElement.PropertyValueChanged
        If _sync Then Return
        Try
            UpdateDrawingContent()
            RecordLayoutChange()
            If TypeOf propElement.SelectedObject Is KBotGraphicText AndAlso
               e.ChangedItem?.PropertyDescriptor?.Name = NameOf(KBotGraphicText.UseAutomaticText) Then
                TypeDescriptor.Refresh(propElement.SelectedObject)
            End If
            propElement.Refresh()
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.Properties_Changed", ex)
        End Try
    End Sub

    Private Function CreateAdditionalElement(p_kind As Integer) As KBotGraphicElement
        Try
            Dim p_centerX As Single = _layout.CanvasWidth / 2.0F
            Dim p_centerY As Single = _layout.CanvasHeight / 2.0F
            Dim p_color As Color = If(graphicEditor.SelectedElement Is Nothing, Color.Black, graphicEditor.SelectedElement.InkColor)
            Dim p_element As KBotGraphicElement
            Dim p_caption As String
            Select Case p_kind
                Case 1
                    p_caption = "Text"
                    p_element = New KBotGraphicText With {.X = p_centerX, .Y = p_centerY, .FontSize = 8.0F,
                        .Alignment = KBotGraphicTextAlignment.Center, .Text = "Text nou", .Bold = False}
                Case 2
                    p_caption = "Linie"
                    p_element = New KBotGraphicLine With {.X = p_centerX - 10.0F, .Y = p_centerY, .Length = 20.0F}
                Case 3
                    p_caption = "Triunghi"
                    p_element = New KBotGraphicTriangle With {.X = p_centerX - 6.0F, .Y = p_centerY - 6.0F, .Width = 12.0F, .Height = 12.0F}
                Case 4
                    p_caption = "Cerc"
                    Dim p_height As Single = 12.0F / _layout.VerticalScale
                    p_element = New KBotGraphicCircle With {.X = p_centerX - 6.0F, .Y = p_centerY - p_height / 2.0F, .Width = 12.0F, .Height = p_height}
                Case Else
                    Return Nothing
            End Select
            Dim p_number As Integer = 1
            While _layout.AllElements.Any(Function(p_existing) p_existing.Caption = p_caption & " " & p_number.ToString(CultureInfo.InvariantCulture))
                p_number += 1
            End While
            p_element.Key = "extra-" & Guid.NewGuid().ToString("N")
            p_element.Caption = p_caption & " " & p_number.ToString(CultureInfo.InvariantCulture)
            p_element.InkColor = p_color
            Return p_element
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.CreateAdditionalElement", p_error)
            Return Nothing
        End Try
    End Function

    Private Sub AddElementOfKind(p_kind As Integer, Optional p_center As PointF? = Nothing)
        Try
            If _busy OrElse _layout Is Nothing Then Return
            Dim p_element As KBotGraphicElement = CreateAdditionalElement(p_kind)
            If p_element Is Nothing Then
                KBotMessage.Show(Me, "Elementul nu a putut fi creat. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            InsertAdditionalElement(p_element, p_center)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.AddElementOfKind", p_error)
            KBotMessage.Show(Me, "Elementul nu a putut fi adăugat. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub InsertAdditionalElement(p_element As KBotGraphicElement, Optional p_center As PointF? = Nothing)
        Dim p_added As Boolean = False
        Try
            _layout.AdditionalElements.Add(p_element)
            p_added = True
            ' Resolve automatic text in this signature before measuring its bounds for placement.
            CfpStampPdf.SetContent(_layout, _unit, _holder, _seal, True)
            PlaceElementOnPage(p_element, p_center)
            If Not BindEditor(k_keepViewport:=True, p_selectionKey:=p_element.Key) Then
                Return
            End If
            RecordLayoutChange()
            p_added = False
            graphicEditor.Focus()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.InsertAdditionalElement", p_error)
            KBotMessage.Show(Me, "Elementul nu a putut fi adăugat. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            If p_added Then
                Try
                    _layout.AdditionalElements.Remove(p_element)
                    BindEditor(k_keepViewport:=True)
                Catch p_restoreError As Exception
                    GlobalErrorLog.Write("CfpSignatureForm.InsertAdditionalElement.Restore", p_restoreError)
                End Try
            End If
        End Try
    End Sub

    Private Sub PlaceElementOnPage(p_element As KBotGraphicElement, p_center As PointF?)
        Try
            Dim p_path As GraphicsPath = Nothing
            If _layout.CreateElementPath(p_element, p_path).Length <> 0 Then Return
            Using p_path
                If p_path.PointCount = 0 Then Return
                Dim p_bounds As RectangleF = p_path.GetBounds()
                Dim p_stroked As KBotGraphicStrokedElement = TryCast(p_element, KBotGraphicStrokedElement)
                If p_stroked IsNot Nothing Then p_bounds.Inflate(p_stroked.StrokeWidth / 2.0F, p_stroked.StrokeWidth / 2.0F)
                Dim p_dx As Single = 0
                Dim p_dy As Single = 0
                If p_center.HasValue Then
                    p_dx = p_center.Value.X - (p_bounds.Left + p_bounds.Width / 2.0F)
                    p_dy = p_center.Value.Y - (p_bounds.Top + p_bounds.Height / 2.0F)
                    p_bounds.Offset(p_dx, p_dy)
                End If
                p_element.X += p_dx + Math.Clamp(p_bounds.Left, 0.0F, Math.Max(0.0F, _layout.CanvasWidth - p_bounds.Width)) - p_bounds.Left
                p_element.Y += p_dy + Math.Clamp(p_bounds.Top, 0.0F, Math.Max(0.0F, _layout.CanvasHeight - p_bounds.Height)) - p_bounds.Top
            End Using
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.PlaceElementOnPage", p_error)
        End Try
    End Sub

    Private Sub RemoveElement(p_element As KBotGraphicElement)
        Try
            If _busy OrElse _layout Is Nothing OrElse p_element Is Nothing OrElse Not _layout.Elements.Contains(p_element) Then Return
            Dim p_index As Integer = _layout.AdditionalElements.IndexOf(p_element)
            If p_index >= 0 Then
                _layout.AdditionalElements.RemoveAt(p_index)
            Else
                p_element.IsDeleted = True
            End If
            If Not BindEditor(k_keepViewport:=True, p_selectionKey:=_layout.Elements.FirstOrDefault()?.Key) Then
                If p_index >= 0 Then
                    _layout.AdditionalElements.Insert(p_index, p_element)
                Else
                    p_element.IsDeleted = False
                End If
                BindEditor(k_keepViewport:=True, p_selectionKey:=p_element.Key)
                Return
            End If
            RecordLayoutChange()
            graphicEditor.Focus()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.RemoveElement", p_error)
            KBotMessage.Show(Me, "Elementul nu a putut fi eliminat. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ── The commands of the ribbon ──────────────────────────────────────────────

    Private ReadOnly Property IsDirty As Boolean
        Get
            Return Not String.Equals(_historyState, _savedState, StringComparison.Ordinal)
        End Get
    End Property

    Private Sub SaveLayout()
        Try
            Dim k_message As String = CfpStampLayoutStore.Save(_layout, _key)
            If k_message.Length <> 0 Then
                KBotMessage.Show(Me, "Macheta nu s-a putut salva: " & k_message, "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            _savedState = _historyState
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.SaveLayout", ex)
            KBotMessage.Show(Me, "Macheta nu s-a putut salva. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub ResetLayout()
        Try
            Dim k_previous As KBotGraphicLayout = _layout
            If k_previous Is Nothing Then Return
            _layout = CfpStampPdf.DefaultLayout(_variant = 2)
            If Not BindEditor() Then
                _layout = k_previous
                BindEditor(k_keepViewport:=True)
                Return
            End If
            RecordLayoutChange()
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.ResetLayout", ex)
            KBotMessage.Show(Me, "Macheta implicită nu a putut fi afișată. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Async Sub ConfigureAdobe()
        Dim k_path As String = Nothing
        Dim k_graphicReady As Boolean = False
        Try
            TempPdfStore.EnsureRoot()
            k_path = TempPdfStore.PathFor("KBOT-CFP-" & Guid.NewGuid().ToString("N") & ".pdf")
            Dim k_graphicMessage As String = CfpStampPdf.Write(k_path, _layout, _unit, _holder, _seal)
            If k_graphicMessage.Length <> 0 Then
                KBotMessage.Show(Me, k_graphicMessage, "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            k_graphicReady = True
            Dim k_profile As String = CfpStampPdf.ProfileName(_unit, _seal)
            _cancellation = New CancellationTokenSource()
            SetBusy(True)
            Dim k_message As String = Await AdobeSignatureAppearanceInstaller.ConfigureAsync(k_profile, k_path, Sub(k_progress As String) Return, _cancellation.Token, _layout.HasCompanionArea)
            If String.IsNullOrEmpty(k_message) Then
                Dim k_saveMessage As String = CfpStampLayoutStore.Save(_layout, _key)
                If k_saveMessage.Length = 0 Then _savedState = _historyState
                KBotMessage.Show(Me, "Aspectul este disponibil în Adobe: " & k_profile & If(k_saveMessage.Length = 0, vbCrLf & "Macheta a fost salvată.", vbCrLf & "Macheta nu s-a putut salva: " & k_saveMessage),
                                 "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                KBotMessage.Show(Me, "Configurarea nu s-a încheiat: " & k_message & vbCrLf & "Grafică disponibilă: " & k_path & vbCrLf & ManualInstructions(k_profile),
                                 "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch k_cancelled As OperationCanceledException
            KBotMessage.Show(Me, "Configurarea a fost întreruptă. Verificați profilul în Adobe înainte de reluare.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.ConfigureAdobe", ex)
            If k_graphicReady Then
                KBotMessage.Show(Me, "Configurarea nu s-a încheiat: " & ex.Message & vbCrLf & "Grafică disponibilă: " & k_path & vbCrLf & ManualInstructions(CfpStampPdf.ProfileName(_unit, _seal)),
                                 "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                KBotMessage.Show(Me, "Grafica CFP nu a putut fi generată. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Finally
            Try
                If _cancellation IsNot Nothing Then _cancellation.Dispose()
            Catch ex As Exception
                GlobalErrorLog.Write("CfpSignatureForm.ConfigureAdobe.Dispose", ex)
            Finally
                _cancellation = Nothing
                If Not IsDisposed AndAlso Not Disposing Then SetBusy(False)
            End Try
        End Try
    End Sub

    Private Function ManualInstructions(k_profile As String) As String
        Return "Manual în Adobe: Preferences → Signatures → Creation & Appearance → More. Alegeți «" & k_profile &
               "» și Edit (New dacă profilul lipsește). Importați grafica și " &
               If(_layout IsNot Nothing AndAlso _layout.HasCompanionArea, "activați Name și Date.", "dezactivați Name și Date.")
    End Function

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        pnlWork.Enabled = Not k_busy
        UseWaitCursor = k_busy
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    ' ── Closing and theme ───────────────────────────────────────────────────────

    ' A configuration in Adobe is stopped first; the window closes when it has stopped.
    Protected Overrides Sub OnFormClosing(k_event As FormClosingEventArgs)
        Try
            If _cancellation IsNot Nothing Then
                k_event.Cancel = True
                _cancellation.Cancel()
            End If
            MyBase.OnFormClosing(k_event)
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.OnFormClosing", ex)
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            If propElement Is Nothing Then Return
            Dim k_palette As ThemePalette = ThemeManager.Current.Palette
            propElement.BackColor = k_palette.SurfaceColor
            propElement.ViewBackColor = k_palette.InputBackColor
            propElement.ViewForeColor = k_palette.InputTextColor
            propElement.LineColor = k_palette.BorderColor
            propElement.CategoryForeColor = k_palette.TextColor
            propElement.CategorySplitterColor = k_palette.BorderColor
            propElement.ViewBorderColor = k_palette.BorderColor
            propElement.HelpBackColor = k_palette.SurfaceColor
            propElement.HelpForeColor = k_palette.TextDimColor
            propElement.HelpBorderColor = k_palette.BorderColor
            propElement.SelectedItemWithFocusBackColor = k_palette.AccentColor
            propElement.SelectedItemWithFocusForeColor = k_palette.AccentTextColor
            propElement.DisabledItemForeColor = k_palette.DisabledTextColor
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
