Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls

Partial Public Class CfpSignatureForm
    Private Const p_clipboardFormat As String = "KBOT.CFPP.GraphicElement"
    Private Const p_menuCopy As String = "copy"
    Private Const p_menuPaste As String = "paste"
    Private Const p_menuDuplicate As String = "duplicate"
    Private Const p_menuDelete As String = "delete"
    Private Const p_menuAdd As String = "add"
    Private Const p_menuRatio As String = "ratio"
    Private Const p_menuZoom As String = "zoom"
    Private Const p_menuCenter As String = "center"
    Private Const p_menuCenterHorizontal As String = "group-center-horizontal"
    Private Const p_menuCenterVertical As String = "group-center-vertical"
    Private Const p_menuAlignLeft As String = "group-align-left"
    Private Const p_menuAlignRight As String = "group-align-right"
    Private Const p_menuAlignTop As String = "group-align-top"
    Private Const p_menuAlignBottom As String = "group-align-bottom"
    Private Const p_menuSameWidth As String = "group-same-width"
    Private Const p_menuSameHeight As String = "group-same-height"

    Private p_contextPopup As CustomPopup
    Private p_contextElement As KBotGraphicElement
    Private p_contextPagePoint As PointF

    Private Sub Editor_ContextRequested(p_element As KBotGraphicElement, p_screenPoint As Point, p_pagePoint As PointF) Handles graphicEditor.ContextRequested
        Try
            If _busy OrElse _layout Is Nothing OrElse CustomPopup.ClosedJustNow Then Return
            If p_contextPopup IsNot Nothing AndAlso Not p_contextPopup.IsDisposed Then p_contextPopup.Close()
            p_contextElement = p_element
            p_contextPagePoint = p_pagePoint

            Dim p_rows As New List(Of CustomPopupItem)()
            If p_element IsNot Nothing AndAlso graphicEditor.SelectedElements.Count > 1 Then
                Dim p_center As New CustomPopupItem("group-center", "Centrează", My.Resources.Resources.center) With {.Submenu = True}
                p_center.SubItems.Add(New CustomPopupItem(p_menuCenterHorizontal, "Orizontal", My.Resources.Resources.align_center_horizontal))
                p_center.SubItems.Add(New CustomPopupItem(p_menuCenterVertical, "Vertical", My.Resources.Resources.align_center_vertical))
                p_rows.Add(p_center)
                Dim p_align As New CustomPopupItem("group-align", "Aliniază", My.Resources.Resources.align_left) With {.Submenu = True}
                p_align.SubItems.Add(New CustomPopupItem(p_menuAlignRight, "La dreapta", My.Resources.Resources.align_right))
                p_align.SubItems.Add(New CustomPopupItem(p_menuAlignLeft, "La stânga", My.Resources.Resources.align_left))
                p_align.SubItems.Add(New CustomPopupItem(p_menuAlignTop, "Sus", My.Resources.Resources.align_top))
                p_align.SubItems.Add(New CustomPopupItem(p_menuAlignBottom, "Jos", My.Resources.Resources.align_bottom))
                p_rows.Add(p_align)
                p_rows.Add(New CustomPopupItem(p_menuSameHeight, "Aceeași înălțime", My.Resources.Resources.same_size_vertical))
                p_rows.Add(New CustomPopupItem(p_menuSameWidth, "Aceeași lățime", My.Resources.Resources.same_size_horizontal))
            ElseIf p_element IsNot Nothing Then
                p_rows.Add(New CustomPopupItem(p_menuCopy, "Copiază", My.Resources.Resources.copy_element))
                p_rows.Add(New CustomPopupItem(p_menuPaste, "Lipește", My.Resources.Resources.paste_element) With {.Enabled = CanPasteElement()})
                p_rows.Add(New CustomPopupItem(p_menuDuplicate, "Duplică", My.Resources.Resources.ctrl_duplicate))
                p_rows.Add(New CustomPopupItem(p_menuDelete, "Șterge", My.Resources.Resources.delete_element))
            Else
                ' The submenu is a second CustomPopup built by the popup itself (same look), not a separate menu control.
                Dim k_add As New CustomPopupItem(p_menuAdd, "Adaugă element", My.Resources.Resources.add_element) With {.Submenu = True}
                k_add.SubItems.Add(New CustomPopupItem("text", "Text", My.Resources.Resources.ctrl_text))
                k_add.SubItems.Add(New CustomPopupItem("line", "Linie", My.Resources.Resources.ctrl_line))
                k_add.SubItems.Add(New CustomPopupItem("triangle", "Triunghi", My.Resources.Resources.ctrl_triangle))
                k_add.SubItems.Add(New CustomPopupItem("circle", "Cerc", My.Resources.Resources.ctrl_circle))
                p_rows.Add(k_add)
                p_rows.Add(New CustomPopupItem(p_menuPaste, "Lipește", My.Resources.Resources.paste_element) With {.Enabled = CanPasteElement()})
                Dim p_ratioValue As Single = _layout.TargetAspectRatio.GetValueOrDefault(CfpStampPdf.p_defaultAspectRatio)
                Dim p_ratio As CustomPopupItem = CustomPopupItem.Combo(p_menuRatio,
                    "Raport semnătură (" & p_ratioValue.ToString("0.##", CultureInfo.InvariantCulture) & "/1)", New String() {"5/1", "6.2/1"})
                p_ratio.Image = My.Resources.Resources.scale
                p_rows.Add(p_ratio)
                Dim p_zoom As CustomPopupItem = CustomPopupItem.TextInput(p_menuZoom, "Zoom",
                    "Zoom (" & graphicEditor.ZoomPercent.ToString(CultureInfo.InvariantCulture) & "%)", 4, True)
                p_zoom.Image = My.Resources.Resources.zoom
                p_rows.Add(p_zoom)
                p_rows.Add(New CustomPopupItem(p_menuCenter, "Centrează", My.Resources.Resources.center))
            End If

            p_contextPopup = New CustomPopup(p_rows)
            AddHandler p_contextPopup.ItemClicked, AddressOf ContextPopup_ItemClicked
            AddHandler p_contextPopup.FormClosed, AddressOf ContextPopup_Closed
            p_contextPopup.ShowAt(graphicEditor, p_screenPoint)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.Editor_ContextRequested", p_error)
            CloseContextPopup()
        End Try
    End Sub

    Private Sub ContextPopup_ItemClicked(p_sender As Object, p_event As CustomPopupItemEventArgs)
        Try
            If _busy OrElse _layout Is Nothing Then Return
            Select Case p_event.Item.Key
                Case p_menuCopy : CopyElement(p_contextElement)
                Case p_menuPaste : PasteElement(New PointF(p_contextPagePoint.X + 2.0F, p_contextPagePoint.Y + 2.0F))
                Case p_menuDuplicate : DuplicateElement(p_contextElement)
                Case p_menuDelete : RemoveElement(p_contextElement)
                Case "text" : AddElementOfKind(1, p_contextPagePoint)
                Case "line" : AddElementOfKind(2, p_contextPagePoint)
                Case "triangle" : AddElementOfKind(3, p_contextPagePoint)
                Case "circle" : AddElementOfKind(4, p_contextPagePoint)
                Case p_menuRatio
                    Select Case p_event.Item.ComboSelectedIndex
                        Case 0 : SelectRatio(5.0F)
                        Case 1 : SelectRatio(6.2F)
                    End Select
                Case p_menuZoom
                    Dim p_percent As Integer
                    If Not Integer.TryParse(p_event.Item.InputText, NumberStyles.None, CultureInfo.InvariantCulture, p_percent) OrElse p_percent < 25 OrElse p_percent > 3200 Then
                        KBotMessage.Show(Me, "Zoomul trebuie să fie între 25 și 3200%.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    graphicEditor.SetZoomPercent(p_percent)
                Case p_menuCenter : graphicEditor.FitToView()
                Case p_menuCenterHorizontal : ApplyGroupOperation(KBotGraphicSelectionOperation.CenterHorizontal)
                Case p_menuCenterVertical : ApplyGroupOperation(KBotGraphicSelectionOperation.CenterVertical)
                Case p_menuAlignLeft : ApplyGroupOperation(KBotGraphicSelectionOperation.AlignLeft)
                Case p_menuAlignRight : ApplyGroupOperation(KBotGraphicSelectionOperation.AlignRight)
                Case p_menuAlignTop : ApplyGroupOperation(KBotGraphicSelectionOperation.AlignTop)
                Case p_menuAlignBottom : ApplyGroupOperation(KBotGraphicSelectionOperation.AlignBottom)
                Case p_menuSameWidth : ApplyGroupOperation(KBotGraphicSelectionOperation.SameWidth)
                Case p_menuSameHeight : ApplyGroupOperation(KBotGraphicSelectionOperation.SameHeight)
            End Select
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.ContextPopup_ItemClicked", p_error)
            KBotMessage.Show(Me, "Comanda nu a putut fi executată. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub ApplyGroupOperation(p_operation As KBotGraphicSelectionOperation)
        Try
            Dim p_message As String = graphicEditor.ApplySelectionOperation(p_operation)
            If p_message.Length <> 0 Then
                KBotMessage.Show(Me, p_message, "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            graphicEditor.Focus()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.ApplyGroupOperation", p_error)
            KBotMessage.Show(Me, "Comanda nu a putut fi executată. Detalii în jurnalul de erori.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub ContextPopup_Closed(p_sender As Object, p_event As FormClosedEventArgs)
        Try
            If ReferenceEquals(p_contextPopup, p_sender) Then p_contextPopup = Nothing
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.ContextPopup_Closed", p_error)
        End Try
    End Sub

    Private Sub CloseContextPopup()
        Try
            If p_contextPopup IsNot Nothing AndAlso Not p_contextPopup.IsDisposed Then p_contextPopup.Close()
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.CloseContextPopup", p_error)
        Finally
            p_contextPopup = Nothing
        End Try
    End Sub

    Private Function CanPasteElement() As Boolean
        Try
            Return Clipboard.ContainsData(p_clipboardFormat)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.CanPasteElement", p_error)
            Return False
        End Try
    End Function

    Private Sub CopyElement(p_element As KBotGraphicElement)
        Try
            Dim p_snapshot As String = CfpStampLayoutStore.SerializeElement(p_element)
            If p_snapshot Is Nothing Then
                KBotMessage.Show(Me, "Elementul nu a putut fi copiat.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim p_data As New DataObject()
            p_data.SetData(p_clipboardFormat, False, p_snapshot)
            Clipboard.SetDataObject(p_data, True)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.CopyElement", p_error)
            KBotMessage.Show(Me, "Elementul nu a putut fi copiat în clipboard.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Function CreateElementCopy(p_snapshot As String) As KBotGraphicElement
        Try
            Dim p_copy As KBotGraphicElement = CfpStampLayoutStore.DeserializeElement(p_snapshot)
            If p_copy Is Nothing Then Return Nothing
            p_copy.Key = "extra-" & Guid.NewGuid().ToString("N")
            p_copy.IsDeleted = False
            Dim p_baseCaption As String = If(String.IsNullOrWhiteSpace(p_copy.Caption), "Element", p_copy.Caption) & " (copie)"
            p_copy.Caption = p_baseCaption
            Dim p_number As Integer = 2
            While _layout.AllElements.Any(Function(p_existing) p_existing.Caption = p_copy.Caption)
                p_copy.Caption = p_baseCaption & " " & p_number.ToString(CultureInfo.InvariantCulture)
                p_number += 1
            End While
            Return p_copy
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.CreateElementCopy", p_error)
            Return Nothing
        End Try
    End Function

    Private Sub PasteElement(Optional p_center As PointF? = Nothing)
        Try
            Dim p_snapshot As String = TryCast(Clipboard.GetData(p_clipboardFormat), String)
            Dim p_copy As KBotGraphicElement = CreateElementCopy(p_snapshot)
            If p_copy Is Nothing Then
                KBotMessage.Show(Me, "Clipboardul nu conține un element grafic KBOT valid.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If Not p_center.HasValue Then
                p_copy.X += 2.0F
                p_copy.Y += 2.0F
            End If
            InsertAdditionalElement(p_copy, p_center)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.PasteElement", p_error)
            KBotMessage.Show(Me, "Elementul nu a putut fi lipit.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub DuplicateElement(p_element As KBotGraphicElement)
        Try
            Dim p_copy As KBotGraphicElement = CreateElementCopy(CfpStampLayoutStore.SerializeElement(p_element))
            If p_copy Is Nothing Then
                KBotMessage.Show(Me, "Elementul nu a putut fi duplicat.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            p_copy.X += 2.0F
            p_copy.Y += 2.0F
            InsertAdditionalElement(p_copy)
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpSignatureForm.DuplicateElement", p_error)
            KBotMessage.Show(Me, "Elementul nu a putut fi duplicat.", "Semnătura CFPP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub ContextForm_Closed(p_sender As Object, p_event As FormClosedEventArgs) Handles Me.FormClosed
        CloseContextPopup()
    End Sub
End Class
