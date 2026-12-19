Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' Slice 00EF-34 -- the INPUT rows of a <see cref="CustomPopup"/>: a <b>combo</b> (a list to pick from, no typing;
''' <see cref="CustomPopupItem.Combo"/>) and a <b>text box</b> (<see cref="CustomPopupItem.TextInput"/>). A row of that kind is a
''' row of its own with the real KBot control on it (icon band on the left, like any row), so the popup stays one window and one theme. Picking a row of the combo, or
''' Enter in the text box, closes the popup and raises <see cref="ItemClicked"/> for THAT item, which then carries the answer
''' (<see cref="CustomPopupItem.ComboSelectedIndex"/> / <see cref="CustomPopupItem.InputText"/>) -- the same way a row is chosen.
'''
''' <para>Keys: while an input has the focus every key is the input's own (letters, digits, arrows), except Esc, which closes the
''' popup as always. An input row is never highlighted and has no access letter.</para>
''' </summary>
Partial Public Class CustomPopup

    Private Const InputMinWidthLogical As Integer = 190
    Private Const InputGapLogical As Integer = 2   ' air above and below the control, inside its row

    Private ReadOnly _inputControls As New Dictionary(Of CustomPopupItem, Control)()
    Private _fixingInput As Boolean
    Private _inputHoverIndex As Integer = -1   ' the input row the pointer is on (-1 = none); lit like a button row

    ' Makes the real controls of the input items (once each; not at design time, nothing is sited there).
    Private Sub EnsureInputControls()
        If KBotDesignTime.IsDesignTime(Me) Then Return
        For Each k_item As CustomPopupItem In _items
            If Not k_item.IsInput OrElse _inputControls.ContainsKey(k_item) Then Continue For
            Dim k_control As Control
            If k_item.IsCombo Then
                ' The item's text is the pale text of the face while nothing is picked (it is not a row of the list).
                ' HoverLook False: the lit ROW shows the hover, the box adds no outline / face of its own.
                Dim k_combo As New KBotComboBox() With {.Editable = False, .PlaceholderText = k_item.Text, .HoverLook = False,
                                                 .TextAlign = If(BarOnRight(), HorizontalAlignment.Right, HorizontalAlignment.Left)}
                For Each k_row As String In k_item.ComboRows
                    k_combo.Items.Add(k_row)
                Next
                If k_item.ComboSelectedIndex >= 0 AndAlso k_item.ComboSelectedIndex < k_combo.Items.Count Then
                    k_combo.SelectedIndex = k_item.ComboSelectedIndex
                End If
                Dim k_comboItem As CustomPopupItem = k_item
                AddHandler k_combo.SelectedIndexChanged, Sub(k_s, k_e) InputComboPicked(k_comboItem, k_combo)
                k_control = k_combo
            Else
                Dim k_box As New KBotTextBox() With {
                    .PlaceholderText = k_item.InputPlaceholder, .PlaceholderWhileFocused = True,
                    .TextAlign = If(BarOnRight(), HorizontalAlignment.Right, HorizontalAlignment.Left),
                    .MaxLength = k_item.InputMaxLength, .Text = k_item.InputText}
                ' A text box in a popup NEVER has vertical padding: the row is only ItemHeight tall and the text must not be cut.
                k_box.TextPadding = New Padding(k_box.TextPadding.Left, 0, k_box.TextPadding.Right, 0)
                ' One line: a KBotTextBox is multiline by default, and a multiline editor fills the whole interior with the text at
                ' the TOP; a single-line one is centred vertically in the box.
                k_box.Multiline = False
                k_box.WordWrap = False
                Dim k_textItem As CustomPopupItem = k_item
                AddHandler k_box.FieldKeyDown, Sub(k_s, k_e) InputKeyDown(k_textItem, k_box, k_e)
                AddHandler k_box.TextChanged, Sub(k_s, k_e) InputTextChanged(k_textItem, k_box)
                k_control = k_box
            End If
            k_control.Enabled = k_item.Enabled
            _inputControls(k_item) = k_control
            Controls.Add(k_control)
            HookInputHover(k_control)
            Dim k_themed As IThemedControl = TryCast(k_control, IThemedControl)
            If k_themed IsNot Nothing Then k_themed.ApplyTheme(ThemeManager.Current)
        Next
    End Sub

    ' ---- Hover: the pointer over the combo / text box (or the air around it) lights the WHOLE row -------------------

    ' The real controls are child windows: the popup gets no mouse move while the pointer is over them, so each one
    ' (and its inner parts, also the ones added later) reports enter / leave here.
    Private Sub HookInputHover(k_control As Control)
        AddHandler k_control.MouseEnter, AddressOf InputControlMouseEnter
        AddHandler k_control.MouseLeave, AddressOf InputControlMouseLeave
        AddHandler k_control.ControlAdded, Sub(k_s, k_e) HookInputHover(k_e.Control)
        For Each k_child As Control In k_control.Controls
            HookInputHover(k_child)
        Next
    End Sub

    ' The index of the input row that owns this control or one of its inner parts (-1 = none).
    Private Function InputRowOf(k_control As Control) As Integer
        Dim k_top As Control = k_control
        While k_top IsNot Nothing AndAlso k_top.Parent IsNot Me
            k_top = k_top.Parent
        End While
        If k_top Is Nothing Then Return -1
        For Each k_pair As KeyValuePair(Of CustomPopupItem, Control) In _inputControls
            If k_pair.Value Is k_top Then Return _items.IndexOf(k_pair.Key)
        Next
        Return -1
    End Function

    ''' <summary>Lights the input row <paramref name="k_index"/> (-1 = none) and takes the highlight off the plain rows.</summary>
    Friend Sub SetInputHover(k_index As Integer)
        If k_index >= 0 AndAlso (k_index >= _items.Count OrElse Not _items(k_index).IsInput OrElse Not _items(k_index).Enabled) Then
            k_index = -1
        End If
        If k_index = _inputHoverIndex Then Return
        _inputHoverIndex = k_index
        If k_index >= 0 Then SelectedIndex = -1
        NoteHighlightChanged()
        Invalidate()
        InvalidateInputControls()
    End Sub

    ' UI boundary (mouse event): logs and swallows.
    Private Sub InputControlMouseEnter(k_sender As Object, k_e As EventArgs)
        Try
            Dim k_control As Control = TryCast(k_sender, Control)
            If k_control IsNot Nothing Then SetInputHover(InputRowOf(k_control))
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.InputControlMouseEnter", ex)
        End Try
    End Sub

    ' UI boundary (mouse event): logs and swallows. Leaving onto the popup itself is settled by OnMouseMove (the row's air
    ' still counts); only a pointer that left the popup altogether clears the light.
    Private Sub InputControlMouseLeave(k_sender As Object, k_e As EventArgs)
        Try
            If Not ClientRectangle.Contains(PointToClient(Cursor.Position)) Then SetInputHover(-1)
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.InputControlMouseLeave", ex)
        End Try
    End Sub

    ' The height the real control of an input row wants at the popup's font (the combo forces its own).
    Private Function InputControlHeight(k_item As CustomPopupItem) As Integer
        EnsureInputControls()
        Dim k_control As Control = Nothing
        If Not _inputControls.TryGetValue(k_item, k_control) Then
            Return Font.Height + ThemeShapes.ScaleDpi(ScaleRef, 14)   ' design time: no control
        End If
        Dim k_combo As KBotComboBox = TryCast(k_control, KBotComboBox)
        If k_combo IsNot Nothing Then Return k_combo.PreferredHeight
        Return k_control.GetPreferredSize(Size.Empty).Height
    End Function

    ''' <summary>
    ''' The height of an input row: the SAME as every other element (<see cref="ItemHeight"/>). With <c>ItemHeight = 0</c>
    ''' (from the font) it is the control and a little air above and below, never under a plain row.
    ''' </summary>
    Friend Function InputRowHeight(k_item As CustomPopupItem) As Integer
        If ItemHeight > 0 Then Return EffectiveRowHeight()
        Return Math.Max(EffectiveRowHeight(), InputControlHeight(k_item) + 2 * ThemeShapes.ScaleDpi(ScaleRef, InputGapLogical))
    End Function

    ''' <summary>The width an input row asks for (so a popup of inputs is never narrower than the control needs).</summary>
    Friend Function InputMinWidth() As Integer
        Return ThemeShapes.ScaleDpi(ScaleRef, InputMinWidthLogical)
    End Function

    ' The real controls follow the rows (the content scrolls under the window): on the row, right of the icon band, centred.
    Private Sub PlaceInputControls()
        If _inputControls.Count = 0 Then Return
        Dim k_padX As Integer = ThemeShapes.ScaleDpi(ScaleRef, PadXLogical)
        Dim k_gutter As Integer = IconGutter()
        Dim k_left As Integer = LeftInset()
        For k_i As Integer = 0 To _items.Count - 1
            Dim k_control As Control = Nothing
            If Not _inputControls.TryGetValue(_items(k_i), k_control) Then Continue For
            If k_i >= _rows.Length Then Continue For
            Dim k_row As Rectangle = _rows(k_i)
            ' With a fixed ItemHeight the control fills the row minus its air (the combo never goes below one line of text).
            Dim k_gap As Integer = ThemeShapes.ScaleDpi(ScaleRef, InputGapLogical)
            Dim k_h As Integer = If(ItemHeight > 0, Math.Max(1, k_row.Height - 2 * k_gap),
                                    Math.Min(k_row.Height, InputControlHeight(_items(k_i))))
            k_control.Bounds = New Rectangle(k_row.Left + k_padX + k_left, k_row.Top + (k_row.Height - k_h) \ 2 - _scroll,
                                             Math.Max(1, k_row.Width - 2 * k_padX - k_gutter), k_h)
            k_control.Visible = True
        Next
    End Sub

    ' An input row paints only its icon (the control itself is a child window, with its own pale text).
    Private Sub DrawInputRow(k_g As Graphics, k_index As Integer, k_row As Rectangle, k_padX As Integer)
        Dim k_item As CustomPopupItem = Items(k_index)
        ' The pointer is over the control (or the air around it): the whole row is lit, like a button row.
        If k_index = _inputHoverIndex Then FillRowHighlight(k_g, k_row)
        If IconGutter() <= 0 OrElse k_item.Image Is Nothing Then Return
        Dim k_dest As Rectangle = IconRectOf(k_row)
        KBotNavList.DrawItemImage(k_g, k_item.Image, k_dest, k_item.Enabled)
    End Sub

    ' The focus goes to the first input when the popup opens (a text box first: that is where one types).
    Private Sub FocusFirstInput()
        Try
            Dim k_first As Control = Nothing
            For Each k_item As CustomPopupItem In _items
                Dim k_control As Control = Nothing
                If Not k_item.IsInput OrElse Not _inputControls.TryGetValue(k_item, k_control) Then Continue For
                If k_item.IsTextInput Then
                    k_first = k_control
                    Exit For
                End If
                If k_first Is Nothing Then k_first = k_control
            Next
            k_first?.Focus()
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.FocusFirstInput", ex)
        End Try
    End Sub

    ' True while one of the input controls has the keyboard: its keys are its own.
    Private Function InputHasFocus() As Boolean
        If _inputControls.Count = 0 Then Return False
        For Each k_control As Control In _inputControls.Values
            If k_control.ContainsFocus Then Return True
        Next
        Return False
    End Function

    ' UI boundary (list event): logs and swallows.
    Private Sub InputComboPicked(k_item As CustomPopupItem, k_combo As KBotComboBox)
        Try
            If _closing OrElse k_combo.SelectedIndex < 0 Then Return
            k_item.ComboSelectedIndex = k_combo.SelectedIndex
            CloseWith(k_item, _items.IndexOf(k_item))
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.InputComboPicked", ex)
        End Try
    End Sub

    ' UI boundary (key event): logs and swallows. Enter answers; Esc is the popup's (ProcessCmdKey).
    Private Sub InputKeyDown(k_item As CustomPopupItem, k_box As KBotTextBox, e As KeyEventArgs)
        Try
            If e.KeyCode <> Keys.Enter OrElse _closing Then Return
            e.Handled = True
            e.SuppressKeyPress = True
            k_item.InputText = k_box.Text.Trim()
            CloseWith(k_item, _items.IndexOf(k_item))
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.InputKeyDown", ex)
        End Try
    End Sub

    ' UI boundary (text event): logs and swallows. DigitsOnly keeps only 0-9.
    Private Sub InputTextChanged(k_item As CustomPopupItem, k_box As KBotTextBox)
        Try
            If _fixingInput OrElse Not k_item.InputDigitsOnly Then Return
            Dim k_clean As String = New String(k_box.Text.Where(Function(k_c) k_c >= "0"c AndAlso k_c <= "9"c).ToArray())
            If String.Equals(k_clean, k_box.Text, StringComparison.Ordinal) Then Return
            _fixingInput = True
            Try
                k_box.Text = k_clean
            Finally
                _fixingInput = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("CustomPopup.InputTextChanged", ex)
        End Try
    End Sub

End Class
