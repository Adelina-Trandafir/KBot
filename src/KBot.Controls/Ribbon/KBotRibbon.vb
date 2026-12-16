Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' The ribbon: a tab strip over a panel of captioned groups of icon buttons, like Office's. It
''' replaces the single MENIU drop-down of the main window. The tabs, groups and buttons are drawn here; the only
''' child controls are the <see cref="KBotRibbonField"/> inputs (slice 0114-01), which are the KBot combo / text box,
''' placed in the group's panel and hidden with it. It themes through <see cref="IThemedControl"/>.
'''
''' <para><b>Model.</b> <see cref="Tabs"/> -> groups -> buttons, authored in the designer through
''' the stock collection editors (see <see cref="KBotRibbonButton"/>). A tab, group or button with
''' nothing visible under it is not shown, so a runtime <c>Visible = False</c> on the last button
''' of the ADMIN group removes the group, and then the tab.</para>
'''
''' <para><b>Height.</b> The control owns its height (tab strip, plus the panel unless
''' <see cref="Collapsed"/>), scaled like every other measure: <c>ThemeShapes.ScaleDpi</c> at layout
''' time, so nothing logical is ever stored in device pixels. A request to set another height is
''' overridden (<see cref="SetBoundsCore"/>).</para>
'''
''' <para><b>Collapsing.</b> Double click on a tab, or the chevron at the right, folds the ribbon
''' to its tab names; a double click on a tab (or the chevron) while it is folded unfolds it again.
''' The owner remembers the state through <see cref="CollapsedChanged"/>.</para>
'''
''' <para><b>Fly-out (slice 0114-24).</b> A single click on a tab while the ribbon is folded opens its panel as a
''' temporary overlay (<see cref="KBotRibbonFlyout"/>) over the page under the ribbon, without moving that page, like
''' Office's collapsed ribbon. It closes after a button was used, on a click anywhere else, on Escape or when the window
''' loses the focus; a click on a field (combo, text box) keeps it open.</para>
'''
''' <para><b>Compact (slice 0114-24).</b> <see cref="Compact"/> draws smaller icons and text and tighter rows, for low
''' resolutions.</para>
'''
''' <para><b>Shortcuts and actions (slice RBB0-01).</b> A button may have <see cref="KBotRibbonButton.ShortcutKeys"/> (KBotRibbon.Shortcuts.vb)
''' and an <see cref="KBotRibbonButton.Action"/>, which tells the host which of the default commands it is.</para>
'''
''' <para><b>Not done on purpose (first version):</b> keyboard navigation (Alt key tips, arrows) and
''' drop-down buttons.</para>
''' </summary>
<DefaultEvent("ItemClicked")>
Partial Public NotInheritable Class KBotRibbon
    Inherits Control
    Implements IKBotToolTipZones
    Implements IThemedControl

    ' Logical (96 dpi) measures: the normal size, and the compact one (slice 0114-24).
    Private ReadOnly Property TabStripHeight As Integer
        Get
            Return If(_compact, 22, 28)
        End Get
    End Property

    Private ReadOnly Property LargeIcon As Integer
        Get
            Return If(_compact, 24, 32)
        End Get
    End Property

    Private ReadOnly Property SmallIcon As Integer
        Get
            Return If(_compact, 14, 16)
        End Get
    End Property

    Private ReadOnly Property SmallRowHeight As Integer
        Get
            Return If(_compact, 18, 22)
        End Get
    End Property

    Private ReadOnly Property GroupCaptionHeight As Integer
        Get
            Return If(_compact, 14, 18)
        End Get
    End Property

    Private ReadOnly _tabs As New KBotRibbonTabCollection()
    Private ReadOnly _pinned As New KBotRibbonButtonCollection()
    Private ReadOnly _rightGroup As New KBotRibbonGroup()
    Private ReadOnly _formGroup As New KBotRibbonGroup()
    Private ReadOnly _extraRightGroups As New KBotRibbonGroupCollection()   ' SLICE-ME24-01
    Private ReadOnly _standardGroups As New KBotRibbonGroupCollection()   ' SLICE-RBB0-01
    Private _selectedTab As Integer
    Private _collapsed As Boolean
    Private _compact As Boolean
    Private _rightEndOnly As Boolean
    Private _flyout As KBotRibbonFlyout
    Private _flyoutOpen As Boolean
    Private _flyoutForm As Form
    Private _flyoutFilter As KBotRibbonFlyout.OutsideClickFilter
    Private _fieldsCompactFont As Boolean
    Private _rightText As String = String.Empty
    Private _tooltip As KBotToolTip

    Private _scheme As ThemeScheme
    Private _layoutValid As Boolean
    Private _layoutKey As Integer
    Private _heightGuard As Boolean

    Private _hotTab As KBotRibbonTab
    Private _hotButton As KBotRibbonButton
    Private _pressedButton As KBotRibbonButton
    Private _hotChevron As Boolean
    Private _chevronRect As Rectangle
    Private _rightTextRect As Rectangle

    Private _bodyFont As Font
    Private _boldFont As Font
    Private _captionFont As Font
    Private _rightFont As Font

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        _tabs.Owner = Me
        _pinned.Owner = Me
        _rightGroup.SetOwner(Me)
        _formGroup.SetOwner(Me)
        _extraRightGroups.SetOwner(Me)
        _standardGroups.SetOwner(Me)
    End Sub

    ' ---- Model ------------------------------------------------------------------------------

    <Category("K-BOT")>
    <Description("The tabs of the ribbon; each has groups, each group has buttons.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property Tabs As KBotRibbonTabCollection
        Get
            Return _tabs
        End Get
    End Property

    <Category("K-BOT")>
    <Description("Buttons pinned at the right end of the tab strip: always there, whatever tab is selected and even when the ribbon is folded. Small buttons.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property PinnedButtons As KBotRibbonButtonCollection
        Get
            Return _pinned
        End Get
    End Property

    <Category("K-BOT")>
    <Description("The group at the right end of the panel, outside the tabs and before the large pinned buttons (slice 0114-03): the same on every tab, shown only while it has a visible button or field, and not shown while the ribbon is folded. A host shows and hides its buttons / fields (and sets its caption) for the view on screen. Its right edge line is the separator before the pinned buttons.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    <TypeConverter(GetType(ExpandableObjectConverter))>
    Public ReadOnly Property RightGroup As KBotRibbonGroup
        Get
            Return _rightGroup
        End Get
    End Property

    <Category("K-BOT")>
    <Description("More groups of the VIEW, slice ME24-01: they stand to the LEFT of RightGroup, in the order of the collection, when one group is not enough. Same rules as RightGroup.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property ExtraRightGroups As KBotRibbonGroupCollection
        Get
            Return _extraRightGroups
        End Get
    End Property

    <Category("K-BOT")>
    <Description("The default command groups (slice RBB0-01: EDITARE, Import / Export). They stand right after the large pinned buttons («Inchide»), left of them, in the order of the collection from left to right, so the last one is the nearest to «Inchide»; the group of the form, the group of the view and the further groups of the view come after them. Same rules as RightGroup: not shown while the ribbon is folded, shown only while a button has something to show.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property StandardGroups As KBotRibbonGroupCollection
        Get
            Return _standardGroups
        End Get
    End Property

    <Category("K-BOT")>
    <Description("The group of the FORM (macheta) on screen, slice 0114-06: at the very right of the panel, next to the large pinned buttons («Inchide»); the group of the VIEW (RightGroup) stands to its left. Same on every tab, shown only while it has a visible button or field, not shown while the ribbon is folded. A host shows and hides its buttons / fields (and sets its caption) for the form on screen.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    <TypeConverter(GetType(ExpandableObjectConverter))>
    Public ReadOnly Property FormGroup As KBotRibbonGroup
        Get
            Return _formGroup
        End Get
    End Property

    <Category("K-BOT")>
    <Description("Index of the tab whose groups are shown.")>
    <DefaultValue(0)>
    Public Property SelectedTabIndex As Integer
        Get
            Return _selectedTab
        End Get
        Set(k_value As Integer)
            If k_value = _selectedTab Then Return
            _selectedTab = k_value
            InvalidateLayout()
        End Set
    End Property

    <Category("K-BOT")>
    <Description("True = folded to the tab names.")>
    <DefaultValue(False)>
    Public Property Collapsed As Boolean
        Get
            Return _collapsed
        End Get
        Set(k_value As Boolean)
            If k_value = _collapsed Then Return
            CloseFlyout()
            _collapsed = k_value
            InvalidateLayout()
            UpdateHeight()
            RaiseEvent CollapsedChanged(Me, EventArgs.Empty)
        End Set
    End Property

    <Category("K-BOT")>
    <Description("True = smaller icons, smaller text and tighter rows (for low resolutions).")>
    <DefaultValue(False)>
    Public Property Compact As Boolean
        Get
            Return _compact
        End Get
        Set(k_value As Boolean)
            If k_value = _compact Then Return
            CloseFlyout()
            _compact = k_value
            DisposeFonts()
            InvalidateLayout()
            UpdateHeight()
        End Set
    End Property

    ''' <summary>
    ''' Slice 0113-02, set at run time while a modal window is open: only the right end of the ribbon answers -- the pinned
    ''' buttons, the group of the view and the group of the form. Tabs, the buttons and fields of their groups and the fold
    ''' chevron are inert, and (slice 0113-04) drawn faded, their icons in grey.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property RightEndOnly As Boolean
        Get
            Return _rightEndOnly
        End Get
        Set(k_value As Boolean)
            If k_value = _rightEndOnly Then Return
            CloseFlyout()
            _rightEndOnly = k_value
            _tooltip?.HideNow()
            _hotTab = Nothing
            _hotButton = Nothing
            _pressedButton = Nothing
            _hotChevron = False
            InvalidateLayout()
        End Set
    End Property

    <Category("K-BOT")>
    <Description("Text at the right end of the tab strip (the operator's name).")>
    <DefaultValue("")>
    Public Property RightText As String
        Get
            Return _rightText
        End Get
        Set(k_value As String)
            _rightText = If(k_value, String.Empty)
            InvalidateLayout()
        End Set
    End Property

    <Category("K-BOT")>
    <Description("The tooltip component that shows the buttons' tooltips. Without it no tooltip is shown.")>
    Public Property Tooltip As KBotToolTip
        Get
            Return _tooltip
        End Get
        Set(k_value As KBotToolTip)
            _tooltip = k_value
            For Each k_group As KBotRibbonGroup In AllGroups()
                For Each k_field As KBotRibbonField In k_group.Fields
                    ApplyFieldTip(k_field)
                Next
            Next
        End Set
    End Property

    Private Function ShouldSerializeTooltip() As Boolean
        Return _tooltip IsNot Nothing
    End Function

    Private Sub ResetTooltip()
        _tooltip = Nothing
    End Sub

    <Category("K-BOT")>
    <Description("Raised when a button is clicked; the key is the button's.")>
    Public Event ItemClicked As EventHandler(Of KBotRibbonItemClickedEventArgs)

    <Category("K-BOT")>
    <Description("Raised when a tab is pressed with the left button (slice 000T-13), after it was selected -- also when it was the selected one already.")>
    Public Event TabClicked As EventHandler(Of KBotRibbonTabClickedEventArgs)

    <Category("K-BOT")>
    <Description("Raised when the ribbon is folded or unfolded.")>
    Public Event CollapsedChanged As EventHandler

    ''' <summary>The rectangle of the button with this key in SCREEN coordinates; Empty when it is not on show.</summary>
    Public Function ButtonScreenBounds(k_key As String) As Rectangle
        EnsureLayout()   ' slice 000T-13: a tab just selected has not been laid out yet
        Dim k_button As KBotRibbonButton = FindButton(k_key)
        If k_button Is Nothing OrElse k_button.Bounds.IsEmpty Then Return Rectangle.Empty
        Return RectangleToScreen(k_button.Bounds)
    End Function

    ''' <summary>Slice 000T-13: the rectangle of the tab at this position in SCREEN coordinates; Empty when the tab is not shown.</summary>
    Public Function TabScreenBounds(k_index As Integer) As Rectangle
        If k_index < 0 OrElse k_index >= _tabs.Count Then Return Rectangle.Empty
        EnsureLayout()
        Dim k_tab As KBotRibbonTab = _tabs(k_index)
        If k_tab.Bounds.IsEmpty Then Return Rectangle.Empty
        Return RectangleToScreen(k_tab.Bounds)
    End Function

    ''' <summary>
    ''' Slice 000T-13: the right-hand end of the panel in SCREEN coordinates -- the group of the view, the group of the form
    ''' and the large pinned buttons («Inchide») together. Empty while the ribbon is folded or nothing is shown there.
    ''' </summary>
    Public Function RightEndScreenBounds() As Rectangle
        EnsureLayout()
        Dim k_union As Rectangle = Rectangle.Empty
        For Each k_group As KBotRibbonGroup In _standardGroups.Concat(_extraRightGroups).Concat({_rightGroup, _formGroup})
            If k_group.Bounds.IsEmpty Then Continue For
            k_union = If(k_union.IsEmpty, k_group.Bounds, Rectangle.Union(k_union, k_group.Bounds))
        Next
        For Each k_button As KBotRibbonButton In _pinned
            If Not k_button.Visible OrElse k_button.Bounds.IsEmpty Then Continue For
            k_union = If(k_union.IsEmpty, k_button.Bounds, Rectangle.Union(k_union, k_button.Bounds))
        Next
        Return If(k_union.IsEmpty, Rectangle.Empty, RectangleToScreen(k_union))
    End Function

    ''' <summary>The button with this key anywhere in the ribbon; Nothing when there is none.</summary>
    Public Function FindButton(k_key As String) As KBotRibbonButton
        For Each k_group As KBotRibbonGroup In AllGroups()
            For Each k_button As KBotRibbonButton In k_group.Buttons
                If String.Equals(k_button.Key, k_key, StringComparison.Ordinal) Then Return k_button
            Next
        Next
        For Each k_button As KBotRibbonButton In _pinned
            If String.Equals(k_button.Key, k_key, StringComparison.Ordinal) Then Return k_button
        Next
        Return Nothing
    End Function

    ''' <summary>Every key must be non-empty and unique; throws otherwise (a clash would route a click to the wrong command).</summary>
    Public Sub ValidateKeys()
        Dim k_seen As New HashSet(Of String)(StringComparer.Ordinal)
        For Each k_group As KBotRibbonGroup In AllGroups()
            For Each k_button As KBotRibbonButton In k_group.Buttons
                If String.IsNullOrWhiteSpace(k_button.Key) Then
                    Throw New InvalidOperationException("A ribbon button has no key (" & k_button.Text & ").")
                End If
                If Not k_seen.Add(k_button.Key) Then
                    Throw New InvalidOperationException("Duplicate ribbon key '" & k_button.Key & "'.")
                End If
            Next
        Next
        For Each k_button As KBotRibbonButton In _pinned
            If String.IsNullOrWhiteSpace(k_button.Key) OrElse Not k_seen.Add(k_button.Key) Then
                Throw New InvalidOperationException("A pinned ribbon button has no key or a duplicate one (" & k_button.Text & ").")
            End If
        Next
        For Each k_group As KBotRibbonGroup In AllGroups()
            For Each k_field As KBotRibbonField In k_group.Fields
                If String.IsNullOrWhiteSpace(k_field.Key) OrElse Not k_seen.Add(k_field.Key) Then
                    Throw New InvalidOperationException("A ribbon field has no key or a duplicate one (" & k_field.ToString() & ").")
                End If
            Next
        Next
    End Sub

    ''' <summary>The field with this key anywhere in the ribbon; Nothing when there is none.</summary>
    Public Function FindField(k_key As String) As KBotRibbonField
        For Each k_group As KBotRibbonGroup In AllGroups()
            For Each k_field As KBotRibbonField In k_group.Fields
                If String.Equals(k_field.Key, k_key, StringComparison.Ordinal) Then Return k_field
            Next
        Next
        Return Nothing
    End Function

    ' Every group of the ribbon: those of every tab, then the right group (slice 0114-03).
    Private Iterator Function AllGroups() As IEnumerable(Of KBotRibbonGroup)
        For Each k_tab As KBotRibbonTab In _tabs
            For Each k_group As KBotRibbonGroup In k_tab.Groups
                Yield k_group
            Next
        Next
        For Each k_group As KBotRibbonGroup In _extraRightGroups
            Yield k_group
        Next
        For Each k_group As KBotRibbonGroup In _standardGroups
            Yield k_group
        Next
        Yield _rightGroup
        Yield _formGroup
    End Function

    ' ---- Fields (slice 0114-01) ---------------------------------------------------------------

    ''' <summary>
    ''' A field was added to a group. Its real control is NOT made here: the designer adds a field to the collection BEFORE it sets
    ''' the field's kind, rows and hint (the generated code adds first, sets the properties further down), so a control made now
    ''' would be a combo with no rows whatever the field says. The control is made by <see cref="EnsureFieldControls"/> on the first
    ''' layout, when the properties are all in (slice 0114-18).
    ''' </summary>
    Friend Sub AttachField(k_field As KBotRibbonField)
        If k_field Is Nothing Then Return
        InvalidateLayout()
    End Sub

    ' Makes the real control of every field that has none yet (not at design time: nothing is sited there).
    Private Sub EnsureFieldControls()
        If KBotDesignTime.IsDesignTime(Me) Then Return
        For Each k_group As KBotRibbonGroup In AllGroups()
            For Each k_field As KBotRibbonField In k_group.Fields
                MakeFieldControl(k_field)
            Next
        Next
    End Sub

    ' Makes the real control of a field and puts it on the ribbon, hidden until placed.
    Private Sub MakeFieldControl(k_field As KBotRibbonField)
        If k_field Is Nothing OrElse k_field.Control IsNot Nothing Then Return
        Dim k_control As Control
        If k_field.Kind = KBotRibbonFieldKind.Check Then
            Dim k_check As New KBotCheckBox() With {.Text = k_field.Caption, .Checked = k_field.PendingChecked, .Visible = False}
            AddHandler k_check.CheckedChanged, Sub(k_s, k_e) FieldCheckedChanged(k_field)
            k_control = k_check
        ElseIf k_field.Kind = KBotRibbonFieldKind.Text Then
            Dim k_box As New KBotTextBox() With {
                .PlaceholderText = k_field.PlaceholderText, .MaxLength = k_field.MaxLength, .Visible = False, .Text = k_field.PendingText}
            AddHandler k_box.TextChanged, Sub(k_s, k_e) FieldTextChanged(k_field, k_box)
            k_control = k_box
        Else
            Dim k_combo As New KBotComboBox() With {.Editable = False, .Visible = False, .PlaceholderText = k_field.PlaceholderText}
            For Each k_row As String In k_field.Items
                k_combo.Items.Add(k_row)
            Next
            If k_field.PendingIndex >= 0 AndAlso k_field.PendingIndex < k_combo.Items.Count Then k_combo.SelectedIndex = k_field.PendingIndex
            k_control = k_combo
        End If
        k_control.Enabled = k_field.Enabled
        k_field.Control = k_control
        Controls.Add(k_control)
        Dim k_themed As IThemedControl = TryCast(k_control, IThemedControl)
        If k_themed IsNot Nothing AndAlso _scheme IsNot Nothing Then k_themed.ApplyTheme(_scheme)
        ApplyFieldTip(k_field)
    End Sub

    Friend Sub DetachField(k_field As KBotRibbonField)
        If k_field Is Nothing OrElse k_field.Control Is Nothing Then Return
        Dim k_control As Control = k_field.Control
        k_field.Control = Nothing
        Controls.Remove(k_control)
        k_control.Dispose()
    End Sub

    ' UI boundary (control event): a tick box of the ribbon changed.
    Private Sub FieldCheckedChanged(k_field As KBotRibbonField)
        Try
            k_field.RaiseCheckedChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.FieldCheckedChanged", ex)
        End Try
    End Sub

    ' DigitsOnly: what is not a digit is dropped as soon as it appears (typed or pasted).
    Private _fixingField As Boolean

    Private Sub FieldTextChanged(k_field As KBotRibbonField, k_box As KBotTextBox)
        Try
            If _fixingField OrElse Not k_field.DigitsOnly Then Return
            Dim k_clean As String = New String(k_box.Text.Where(Function(k_c) k_c >= "0"c AndAlso k_c <= "9"c).ToArray())
            If String.Equals(k_clean, k_box.Text, StringComparison.Ordinal) Then Return
            _fixingField = True
            Try
                k_box.Text = k_clean
            Finally
                _fixingField = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.FieldTextChanged", ex)
        End Try
    End Sub

    Private Sub ApplyFieldTip(k_field As KBotRibbonField)
        If _tooltip Is Nothing OrElse k_field.Control Is Nothing Then Return
        If String.IsNullOrEmpty(k_field.ToolTipText) AndAlso String.IsNullOrEmpty(k_field.ToolTipHeader) Then Return
        _tooltip.SetToolTipHeader(k_field.Control, k_field.ToolTipHeader)
        _tooltip.SetToolTipText(k_field.Control, k_field.ToolTipText)
    End Sub

    ''' <summary>Call after changing a button / group / tab from code (Visible, Text, Enabled, colour).</summary>
    Public Sub InvalidateLayout()
        _layoutValid = False
        If IsHandleCreated Then Invalidate()
        If _flyoutOpen AndAlso _flyout IsNot Nothing AndAlso _flyout.IsHandleCreated Then _flyout.Invalidate()
    End Sub

    ' ---- Height -----------------------------------------------------------------------------

    Private Function Px(k_logical As Integer) As Integer
        Return ThemeShapes.ScaleDpi(Me, k_logical)
    End Function

    ' The panel holds a large button (icon, two lines of caption) or three small ones, plus the group caption;
    ' the caption lines are measured from the font, so a bigger text size or another scaling never clips them.
    Private Function PanelPx() As Integer
        Dim k_large As Integer = Px(4 + LargeIcon + 2 + 6) + 2 * BodyFont().Height + Px(GroupCaptionHeight + 2)
        Dim k_small As Integer = Px(6 + 3 * SmallRowHeight + GroupCaptionHeight + 4)
        Return Math.Max(k_large, k_small)
    End Function

    Private Function DesiredHeight() As Integer
        Return Px(TabStripHeight) + If(_collapsed, 0, PanelPx()) + 1
    End Function

    Protected Overrides Sub SetBoundsCore(k_x As Integer, k_y As Integer, k_width As Integer, k_height As Integer, k_specified As BoundsSpecified)
        MyBase.SetBoundsCore(k_x, k_y, k_width, DesiredHeight(), k_specified)
    End Sub

    Private Sub UpdateHeight()
        If _heightGuard Then Return
        _heightGuard = True
        Try
            If Height <> DesiredHeight() Then SetBounds(Left, Top, Width, DesiredHeight(), BoundsSpecified.Height)
        Finally
            _heightGuard = False
        End Try
    End Sub

    Protected Overrides Sub OnHandleCreated(k_e As EventArgs)
        MyBase.OnHandleCreated(k_e)
        UpdateHeight()
        RegisterShortcuts()   ' slice RBB0-01
    End Sub

    Protected Overrides Sub OnDpiChangedAfterParent(k_e As EventArgs)
        MyBase.OnDpiChangedAfterParent(k_e)
        InvalidateLayout()
        UpdateHeight()
    End Sub

    Protected Overrides Sub OnFontChanged(k_e As EventArgs)
        MyBase.OnFontChanged(k_e)
        DisposeFonts()
        InvalidateLayout()
    End Sub

    ' The body font is also set on the field controls, which may paint once more before they are given the new one:
    ' it is retired (disposed with the ribbon), not disposed at once.
    Private ReadOnly _retiredFonts As New List(Of Font)()

    Private Sub DisposeFonts(Optional k_final As Boolean = False)
        If _bodyFont IsNot Nothing Then _retiredFonts.Add(_bodyFont)
        _bodyFont = Nothing
        If k_final Then
            For Each k_retired As Font In _retiredFonts
                k_retired.Dispose()
            Next
            _retiredFonts.Clear()
        End If
        _boldFont?.Dispose()
        _boldFont = Nothing
        _captionFont?.Dispose()
        _captionFont = Nothing
        _rightFont?.Dispose()
        _rightFont = Nothing
    End Sub

    Protected Overrides Sub OnSizeChanged(k_e As EventArgs)
        MyBase.OnSizeChanged(k_e)
        _layoutValid = False
        If _flyoutOpen AndAlso _flyout IsNot Nothing AndAlso _flyout.Width <> Width Then CloseFlyout()
    End Sub

    Protected Overrides Sub OnVisibleChanged(k_e As EventArgs)
        MyBase.OnVisibleChanged(k_e)
        If Not Visible Then CloseFlyout()
    End Sub

    Protected Overrides Sub Dispose(k_disposing As Boolean)
        If k_disposing Then
            UnregisterShortcuts()
            CloseFlyout()
            _flyout?.Dispose()
            _flyout = Nothing
            DisposeFonts(True)
        End If
        MyBase.Dispose(k_disposing)
    End Sub

    ' ---- Theme ------------------------------------------------------------------------------

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        If k_scheme Is Nothing Then Return
        _scheme = k_scheme
        BackColor = k_scheme.Palette.SurfaceColor
        For Each k_group As KBotRibbonGroup In AllGroups()
            For Each k_field As KBotRibbonField In k_group.Fields
                Dim k_themed As IThemedControl = TryCast(k_field.Control, IThemedControl)
                If k_themed IsNot Nothing Then k_themed.ApplyTheme(k_scheme)
            Next
        Next
        InvalidateLayout()
        UpdateHeight()
    End Sub

    Private Function Palette() As ThemePalette
        Dim k_scheme As ThemeScheme = If(_scheme, ThemeManager.Current)
        Return k_scheme.Palette
    End Function

    Private Function CornerRadius() As Integer
        Dim k_scheme As ThemeScheme = If(_scheme, ThemeManager.Current)
        Return Math.Max(Px(3), Math.Min(Px(8), Px(k_scheme.Style.CornerRadius)))
    End Function

    ' The font of the captions of the buttons and of the inactive tabs: the control's own, or a smaller one when compact.
    Private Function BodyFont() As Font
        If Not _compact Then Return Font
        If _bodyFont Is Nothing Then _bodyFont = New Font(Font.FontFamily, Math.Max(6.5F, Font.Size * 0.88F), Font.Style)
        Return _bodyFont
    End Function

    Private Function BoldFont() As Font
        If _boldFont Is Nothing Then _boldFont = New Font(BodyFont(), FontStyle.Bold)
        Return _boldFont
    End Function

    Private Function CaptionFont() As Font
        If _captionFont Is Nothing Then _captionFont = New Font(BodyFont().FontFamily, Math.Max(6.0F, BodyFont().Size - 1.0F), FontStyle.Regular)
        Return _captionFont
    End Function

    Private Function RightFont() As Font
        If _rightFont Is Nothing Then _rightFont = New Font(BodyFont(), FontStyle.Bold Or FontStyle.Italic)
        Return _rightFont
    End Function

    ' ---- Layout -----------------------------------------------------------------------------

    Private Shared Function TabShown(k_tab As KBotRibbonTab) As Boolean
        If Not k_tab.Visible Then Return False
        For Each k_group As KBotRibbonGroup In k_tab.Groups
            If GroupShown(k_group) Then Return True
        Next
        Return False
    End Function

    Private Shared Function GroupShown(k_group As KBotRibbonGroup) As Boolean
        If Not k_group.Visible Then Return False
        For Each k_button As KBotRibbonButton In k_group.Buttons
            If k_button.Visible Then Return True
        Next
        For Each k_field As KBotRibbonField In k_group.Fields
            If k_field.Visible Then Return True
        Next
        Return False
    End Function

    Private Function ActiveTab() As KBotRibbonTab
        Dim k_first As KBotRibbonTab = Nothing
        For k_i As Integer = 0 To _tabs.Count - 1
            If Not TabShown(_tabs(k_i)) Then Continue For
            If k_first Is Nothing Then k_first = _tabs(k_i)
            If k_i = _selectedTab Then Return _tabs(k_i)
        Next
        Return k_first
    End Function

    Private Const MeasureFlags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine

    Private Function TextWidth(k_text As String, k_font As Font) As Integer
        If String.IsNullOrEmpty(k_text) Then Return 0
        Return TextRenderer.MeasureText(k_text, k_font, New Size(Integer.MaxValue, 0), MeasureFlags).Width
    End Function

    ' The caption of a Large button, cut into lines at the spaces only: a word is never split. Greedy; a word wider
    ' than the width stays alone on its line (the drawing cuts it with an ellipsis).
    Private Function GreedyLines(k_text As String, k_width As Integer) As List(Of String)
        Dim k_lines As New List(Of String)()
        If String.IsNullOrEmpty(k_text) Then Return k_lines
        Dim k_line As String = String.Empty
        For Each k_word As String In k_text.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
            Dim k_try As String = If(k_line.Length = 0, k_word, k_line & " " & k_word)
            If k_line.Length > 0 AndAlso TextWidth(k_try, BodyFont()) > k_width Then
                k_lines.Add(k_line)
                k_line = k_word
            Else
                k_line = k_try
            End If
        Next
        If k_line.Length > 0 Then k_lines.Add(k_line)
        Return k_lines
    End Function

    ' At most k_maxLines lines: what does not fit is joined onto the last one, which the drawing ends with an ellipsis.
    Private Function WrapLines(k_text As String, k_width As Integer, k_maxLines As Integer) As List(Of String)
        Dim k_lines As List(Of String) = GreedyLines(k_text, k_width)
        If k_lines.Count > k_maxLines Then
            Dim k_rest As String = String.Join(" ", k_lines.Skip(k_maxLines - 1))
            k_lines.RemoveRange(k_maxLines - 1, k_lines.Count - (k_maxLines - 1))
            k_lines.Add(k_rest)
        End If
        Return k_lines
    End Function

    ' The narrowest width (within the limits) at which the caption takes at most two lines, every word whole.
    Private Function LargeWidth(k_text As String) As Integer
        Dim k_min As Integer = Px(64)
        Dim k_max As Integer = Px(124)
        Dim k_pad As Integer = Px(14)
        If String.IsNullOrEmpty(k_text) Then Return k_min
        If TextWidth(k_text, BodyFont()) + k_pad <= k_min Then Return k_min
        Dim k_longest As Integer = 0
        For Each k_part As String In k_text.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
            k_longest = Math.Max(k_longest, TextWidth(k_part, BodyFont()))
        Next
        Dim k_width As Integer = Math.Max(k_min, k_longest + k_pad)
        Do While k_width < k_max AndAlso GreedyLines(k_text, k_width - k_pad).Count > 2
            k_width += Px(4)
        Loop
        Return Math.Min(k_width, k_max)
    End Function

    Private Function SmallWidth(k_text As String) As Integer
        Return Px(6) + Px(SmallIcon) + Px(6) + TextWidth(k_text, BodyFont()) + Px(8)
    End Function

    ' Puts the pending small buttons into one column (three at most) and moves k_x past it.
    Private Sub PlaceSmallColumn(k_column As List(Of KBotRibbonButton), ByRef k_x As Integer, k_top As Integer)
        If k_column.Count = 0 Then Return
        Dim k_width As Integer = 0
        For Each k_button As KBotRibbonButton In k_column
            k_width = Math.Max(k_width, SmallWidth(k_button.Text))
        Next
        For k_i As Integer = 0 To k_column.Count - 1
            k_column(k_i).Bounds = New Rectangle(k_x, k_top + k_i * Px(SmallRowHeight), k_width, Px(SmallRowHeight))
        Next
        k_x += k_width
        k_column.Clear()
    End Sub

    Private Sub EnsureLayout()
        Dim k_key As Integer = Px(1000) Xor (Width << 4) Xor If(_collapsed, 1, 0) Xor If(_compact, 2, 0) Xor If(_flyoutOpen, 8, 0)
        If _layoutValid AndAlso k_key = _layoutKey Then Return
        _layoutKey = k_key
        _layoutValid = True
        EnsureFieldControls()   ' the layout needs their height; made now, not when the designer added the field (see AttachField)
        ApplyFieldFonts()
        ComputeLayout()
        ApplyFieldControls()
    End Sub

    ' Compact: the inputs take the smaller font too (their height follows it, and the layout needs that height).
    ' Back to the inherited font when not compact any more.
    Private Sub ApplyFieldFonts()
        Dim k_changed As Boolean = _fieldsCompactFont <> _compact
        _fieldsCompactFont = _compact
        For Each k_group As KBotRibbonGroup In AllGroups()
            For Each k_field As KBotRibbonField In k_group.Fields
                Dim k_control As Control = k_field.Control
                If k_control Is Nothing Then Continue For
                If _compact Then
                    k_control.Font = BodyFont()
                ElseIf k_changed Then
                    k_control.ResetFont()
                End If
            Next
        Next
    End Sub

    ' The field controls follow the slots the layout gave them: placed and shown, or hidden (hidden tab, folded ribbon, hidden field).
    Private Sub ApplyFieldControls()
        ' While the fly-out is open the fields stand in it (its coordinates), otherwise on the ribbon itself.
        Dim k_parent As Control = If(_flyoutOpen AndAlso _flyout IsNot Nothing, DirectCast(_flyout, Control), Me)
        For Each k_group As KBotRibbonGroup In AllGroups()
            Dim k_reachable As Boolean = Not GroupLocked(k_group)
            For Each k_field As KBotRibbonField In k_group.Fields
                Dim k_control As Control = k_field.Control
                If k_control Is Nothing Then Continue For
                k_control.Enabled = k_field.Enabled AndAlso k_reachable
                If k_field.Bounds.IsEmpty Then
                    k_control.Visible = False
                Else
                    If Not ReferenceEquals(k_control.Parent, k_parent) Then k_parent.Controls.Add(k_control)
                    k_control.Bounds = k_field.Bounds
                    k_control.Visible = True
                End If
            Next
        Next
    End Sub

    ' The height the real control of a field wants at its font (0 while there is none, e.g. at design time).
    Private Function FieldHeight(k_field As KBotRibbonField) As Integer
        Dim k_combo As KBotComboBox = TryCast(k_field.Control, KBotComboBox)
        If k_combo IsNot Nothing Then Return k_combo.PreferredHeight
        If k_field.Control IsNot Nothing Then Return k_field.Control.GetPreferredSize(Size.Empty).Height
        Return 0
    End Function

    Private Sub ComputeLayout()
        ' Nothing is hit-testable until placed.
        For Each k_tab As KBotRibbonTab In _tabs
            k_tab.Bounds = Rectangle.Empty
        Next
        For Each k_group As KBotRibbonGroup In AllGroups()
            ClearGroupBounds(k_group)
        Next

        For Each k_pinnedButton As KBotRibbonButton In _pinned
            k_pinnedButton.Bounds = Rectangle.Empty
            k_pinnedButton.SeparatorX = -1
        Next

        Dim k_tabH As Integer = Px(TabStripHeight)
        _chevronRect = New Rectangle(Width - Px(30), 0, Px(26), k_tabH)
        ' The pinned buttons sit left of the chevron, the last one nearest to it.
        Dim k_pinX As Integer = _chevronRect.Left - Px(4)
        For k_p As Integer = _pinned.Count - 1 To 0 Step -1
            Dim k_pinned As KBotRibbonButton = _pinned(k_p)
            ' A Large pinned button stands in the panel, at the right; folded, it shrinks into the tab strip.
            k_pinned.DrawSmall = k_pinned.Large AndAlso _collapsed
            If Not k_pinned.Visible OrElse (k_pinned.Large AndAlso Not _collapsed) Then Continue For
            Dim k_pw As Integer = SmallWidth(k_pinned.Text)
            k_pinned.Bounds = New Rectangle(k_pinX - k_pw, Px(2), k_pw, k_tabH - Px(4))
            k_pinX -= k_pw + Px(2)
            If k_pinned.SeparatorBefore AndAlso PinnedVisibleBefore(k_p) Then
                k_pinned.SeparatorX = k_pinX - Px(3)
                k_pinX -= Px(6)
            End If
        Next
        Dim k_x As Integer = Px(8)
        For Each k_tab As KBotRibbonTab In _tabs
            If Not TabShown(k_tab) Then Continue For
            Dim k_w As Integer = TextWidth(k_tab.Text, BoldFont()) + Px(28)
            k_tab.Bounds = New Rectangle(k_x, 0, k_w, k_tabH)
            k_x += k_w
        Next
        Dim k_rightW As Integer = Math.Min(TextWidth(_rightText, RightFont()) + Px(12), Math.Max(0, k_pinX - k_x - Px(8)))
        _rightTextRect = New Rectangle(k_pinX - k_rightW, 0, k_rightW, k_tabH)

        ' Folded: nothing more, unless the fly-out is open -- then the panel is laid out in the fly-out's own coordinates (top 0).
        If _collapsed AndAlso Not _flyoutOpen Then Return
        Dim k_active As KBotRibbonTab = ActiveTab()
        If k_active Is Nothing Then Return

        Dim k_panelTop As Integer = If(_collapsed, 0, k_tabH)
        Dim k_gx As Integer = Px(4)
        For Each k_group As KBotRibbonGroup In k_active.Groups
            If Not GroupShown(k_group) Then Continue For
            k_gx += PlaceGroup(k_group, k_gx, k_panelTop) + 1
        Next

        ' The Large pinned buttons: right end of the panel, a thin line to their left.
        Dim k_panelRight As Integer = Width - Px(8)
        For k_p As Integer = _pinned.Count - 1 To 0 Step -1
            Dim k_pinned As KBotRibbonButton = _pinned(k_p)
            If Not k_pinned.Visible OrElse Not k_pinned.Large OrElse _collapsed Then Continue For   ' folded: they stand in the tab strip, small
            Dim k_pw As Integer = LargeWidth(k_pinned.Text)
            k_pinned.CenterV = True
            k_pinned.Bounds = New Rectangle(k_panelRight - k_pw, k_panelTop + Px(4), k_pw, PanelPx() - Px(8))
            k_panelRight -= k_pw + Px(2)
            If k_pinned.SeparatorBefore AndAlso PinnedVisibleBefore(k_p) Then
                k_pinned.SeparatorX = k_panelRight - Px(3)
                k_panelRight -= Px(6)
            End If
        Next

        ' Right to left (slices 0114-06, RBB0-01): the large pinned buttons («Inchide»), the default groups (the last of the collection nearest),
        ' the group of the FORM, the group of the VIEW. Each group's right edge line is the separator before the one to its right.
        For k_s As Integer = _standardGroups.Count - 1 To 0 Step -1
            Dim k_standard As KBotRibbonGroup = _standardGroups(k_s)
            If Not GroupShown(k_standard) Then Continue For
            Dim k_sgW As Integer = PlaceGroup(k_standard, 0, k_panelTop)
            ShiftGroup(k_standard, k_panelRight - Px(2) - k_sgW)
            k_panelRight -= k_sgW + Px(2)
        Next
        If GroupShown(_formGroup) Then
            Dim k_fgW As Integer = PlaceGroup(_formGroup, 0, k_panelTop)
            ShiftGroup(_formGroup, k_panelRight - Px(2) - k_fgW)
            k_panelRight -= k_fgW + Px(2)
        End If
        If GroupShown(_rightGroup) Then
            Dim k_rgW As Integer = PlaceGroup(_rightGroup, 0, k_panelTop)
            ShiftGroup(_rightGroup, k_panelRight - Px(2) - k_rgW)
            k_panelRight -= k_rgW + Px(2)
        End If
        ' Slice ME24-01: the further groups of the view, the last of the collection nearest to RightGroup.
        For k_e As Integer = _extraRightGroups.Count - 1 To 0 Step -1
            Dim k_extra As KBotRibbonGroup = _extraRightGroups(k_e)
            If Not GroupShown(k_extra) Then Continue For
            Dim k_egW As Integer = PlaceGroup(k_extra, 0, k_panelTop)
            ShiftGroup(k_extra, k_panelRight - Px(2) - k_egW)
            k_panelRight -= k_egW + Px(2)
        Next
    End Sub

    Private Shared Sub ClearGroupBounds(k_group As KBotRibbonGroup)
        k_group.Bounds = Rectangle.Empty
        k_group.CaptionBounds = Rectangle.Empty
        For Each k_button As KBotRibbonButton In k_group.Buttons
            k_button.Bounds = Rectangle.Empty
            k_button.SeparatorX = -1
        Next
        For Each k_field As KBotRibbonField In k_group.Fields
            k_field.Bounds = Rectangle.Empty
        Next
    End Sub

    ' Moves a placed group (its box, caption, buttons and fields) k_dx to the right.
    Private Shared Sub ShiftGroup(k_group As KBotRibbonGroup, k_dx As Integer)
        k_group.Bounds = New Rectangle(k_group.Bounds.X + k_dx, k_group.Bounds.Y, k_group.Bounds.Width, k_group.Bounds.Height)
        k_group.CaptionBounds = New Rectangle(k_group.CaptionBounds.X + k_dx, k_group.CaptionBounds.Y, k_group.CaptionBounds.Width, k_group.CaptionBounds.Height)
        For Each k_button As KBotRibbonButton In k_group.Buttons
            If k_button.Bounds.IsEmpty Then Continue For
            k_button.Bounds = New Rectangle(k_button.Bounds.X + k_dx, k_button.Bounds.Y, k_button.Bounds.Width, k_button.Bounds.Height)
            ' Slice 03EF-11: the line after a large button is placed with the group at x = 0 and must travel with it (it was left behind, drawn over the buttons of the left).
            If k_button.SeparatorX >= 0 Then k_button.SeparatorX += k_dx
        Next
        For Each k_field As KBotRibbonField In k_group.Fields
            If k_field.Bounds.IsEmpty Then Continue For
            k_field.Bounds = New Rectangle(k_field.Bounds.X + k_dx, k_field.Bounds.Y, k_field.Bounds.Width, k_field.Bounds.Height)
        Next
    End Sub

    ' Places one group's buttons and fields with its left edge at k_gx and returns the group's width.
    Private Function PlaceGroup(k_group As KBotRibbonGroup, k_gx As Integer, k_panelTop As Integer) As Integer
        Dim k_captionH As Integer = Px(GroupCaptionHeight)
        Dim k_pad As Integer = Px(6)
        Dim k_cx As Integer = k_gx + k_pad
        Dim k_small As New List(Of KBotRibbonButton)()
        For Each k_button As KBotRibbonButton In k_group.Buttons
            If Not k_button.Visible Then Continue For
            If k_button.Large Then
                PlaceSmallColumn(k_small, k_cx, k_panelTop + Px(6))
                Dim k_w As Integer = LargeWidth(k_button.Text)
                k_button.Bounds = New Rectangle(k_cx, k_panelTop + Px(4), k_w, PanelPx() - k_captionH - Px(6))
                k_cx += k_w
                ' Slice KE12: a thin line after the button, when another button of the group follows it.
                If k_button.SeparatorAfter AndAlso VisibleButtonAfter(k_group, k_button) Then
                    k_button.SeparatorX = k_cx + Px(3)
                    k_cx += Px(6)
                End If
            Else
                k_small.Add(k_button)
                If k_small.Count = 3 Then PlaceSmallColumn(k_small, k_cx, k_panelTop + Px(6))
            End If
        Next
        PlaceSmallColumn(k_small, k_cx, k_panelTop + Px(6))
        ' The fields: one column after the buttons, a row each (three at most), the widest sets the width.
        Dim k_fields As New List(Of KBotRibbonField)()
        For Each k_field As KBotRibbonField In k_group.Fields
            If k_field.Visible AndAlso k_fields.Count < 3 Then k_fields.Add(k_field)
        Next
        If k_fields.Count > 0 Then
            Dim k_fieldW As Integer = 0
            For Each k_field As KBotRibbonField In k_fields
                k_fieldW = Math.Max(k_fieldW, Px(Math.Max(40, k_field.Width)))
            Next
            ' The KBot combo / text box keep the height their font asks for (the combo forces it), so a row is that
            ' tall, never the 22 px of a small button: the rows stack with a small gap, centred above the group caption.
            Dim k_rowH As Integer = Px(SmallRowHeight) - Px(2)
            For Each k_field As KBotRibbonField In k_fields
                k_rowH = Math.Max(k_rowH, FieldHeight(k_field))
            Next
            Dim k_gap As Integer = Px(3)
            Dim k_block As Integer = k_fields.Count * k_rowH + (k_fields.Count - 1) * k_gap
            Dim k_area As Integer = PanelPx() - k_captionH - Px(6)
            Dim k_fieldTop As Integer = k_panelTop + Px(4) + Math.Max(0, (k_area - k_block) \ 2)
            k_cx += Px(4)
            For k_i As Integer = 0 To k_fields.Count - 1
                k_fields(k_i).Bounds = New Rectangle(k_cx, k_fieldTop + k_i * (k_rowH + k_gap), k_fieldW, k_rowH)
            Next
            k_cx += k_fieldW + Px(4)
        End If
        Dim k_groupW As Integer = Math.Max(k_cx - k_gx + k_pad, TextWidth(k_group.Text, CaptionFont()) + Px(16))
        k_group.Bounds = New Rectangle(k_gx, k_panelTop, k_groupW, PanelPx())
        k_group.CaptionBounds = New Rectangle(k_gx, k_panelTop + PanelPx() - k_captionH - Px(2), k_groupW, k_captionH)
        Return k_groupW
    End Function

    ' True when a visible button of the group comes after k_button.
    Private Shared Function VisibleButtonAfter(k_group As KBotRibbonGroup, k_button As KBotRibbonButton) As Boolean
        Dim k_seen As Boolean = False
        For Each k_other As KBotRibbonButton In k_group.Buttons
            If ReferenceEquals(k_other, k_button) Then
                k_seen = True
            ElseIf k_seen AndAlso k_other.Visible Then
                Return True
            End If
        Next
        Return False
    End Function

    ' True when a pinned button earlier in the collection (to the left of the one at k_index) is visible.
    Private Function PinnedVisibleBefore(k_index As Integer) As Boolean
        For k_i As Integer = 0 To k_index - 1
            If _pinned(k_i).Visible Then Return True
        Next
        Return False
    End Function

    ' ---- Painting ---------------------------------------------------------------------------

    ' Slice 0113-04: True = the group is out of reach while a modal window is open (RightEndOnly): inert, and drawn faded.
    Private Function GroupLocked(k_group As KBotRibbonGroup) As Boolean
        Return _rightEndOnly AndAlso Not ReferenceEquals(k_group, _rightGroup) AndAlso Not ReferenceEquals(k_group, _formGroup) AndAlso
               Not _extraRightGroups.Contains(k_group) AndAlso Not _standardGroups.Contains(k_group)
    End Function

    ' Slice 0113-04: the text of what is out of reach: the disabled colour taken part of the way into the background (in some
    ' themes the disabled colour alone is the colour of the group captions, so nothing would look different).
    Private Shared Function LockedTextColor(k_p As ThemePalette, k_back As Color) As Color
        Return ThemeShapes.Blend(k_p.DisabledTextColor, k_back, 0.35)
    End Function

    Protected Overrides Sub OnPaint(k_e As PaintEventArgs)
        Try
            If UpdateHeightIfNeeded() Then Return
            EnsureLayout()
            Dim k_g As Graphics = k_e.Graphics
            Dim k_p As ThemePalette = Palette()
            k_g.SmoothingMode = SmoothingMode.AntiAlias
            k_g.Clear(k_p.SurfaceColor)

            Dim k_tabH As Integer = Px(TabStripHeight)
            If Not _collapsed Then
                Dim k_panel As New Rectangle(0, k_tabH, Width, Height - k_tabH)
                Using k_brush As New SolidBrush(k_p.SurfaceAltColor)
                    k_g.FillRectangle(k_brush, k_panel)
                End Using
            End If
            Using k_pen As New Pen(k_p.BorderColor)
                k_g.DrawLine(k_pen, 0, Height - 1, Width, Height - 1)
                If Not _collapsed Then k_g.DrawLine(k_pen, 0, k_tabH - 1, Width, k_tabH - 1)
            End Using

            PaintTabs(k_g, k_p)
            For Each k_pinnedButton As KBotRibbonButton In _pinned
                ' The pinned buttons stay as they are under a modal window; one switched off then («Istoric») is locked too.
                If Not k_pinnedButton.Bounds.IsEmpty Then PaintButton(k_g, k_p, k_pinnedButton, _rightEndOnly AndAlso Not k_pinnedButton.Enabled)
            Next
            ' The thin line left of a pinned button that asked for one (slice 0114-02).
            Using k_sepPen As New Pen(k_p.BorderColor)
                For Each k_pinnedButton As KBotRibbonButton In _pinned
                    If k_pinnedButton.SeparatorX < 0 OrElse k_pinnedButton.Bounds.IsEmpty Then Continue For
                    Dim k_y1 As Integer = If(_collapsed, Px(6), k_tabH + Px(10))
                    Dim k_y2 As Integer = If(_collapsed, k_tabH - Px(6), Height - Px(12))
                    k_g.DrawLine(k_sepPen, k_pinnedButton.SeparatorX, k_y1, k_pinnedButton.SeparatorX, k_y2)
                Next
            End Using
            If Not _collapsed Then PaintGroups(k_g, k_p)
        Catch ex As Exception
            ' UI boundary (OnPaint): log and swallow.
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotRibbon.OnPaint", ex)
        End Try
    End Sub

    ' The height is forced by SetBoundsCore; if something resized us past it, put it right and
    ' repaint on the next pass instead of drawing a stale frame.
    Private Function UpdateHeightIfNeeded() As Boolean
        If Height = DesiredHeight() Then Return False
        If Not IsHandleCreated Then Return False
        BeginInvoke(New Action(AddressOf UpdateHeight))
        Return False
    End Function

    Private Sub PaintTabs(k_g As Graphics, k_p As ThemePalette)
        Dim k_active As KBotRibbonTab = ActiveTab()
        For Each k_tab As KBotRibbonTab In _tabs
            If k_tab.Bounds.IsEmpty Then Continue For
            Dim k_isActive As Boolean = ReferenceEquals(k_tab, k_active)
            Dim k_rect As Rectangle = k_tab.Bounds
            If ReferenceEquals(k_tab, _hotTab) AndAlso Not k_isActive Then
                Using k_path As GraphicsPath = ThemeShapes.RoundedRect(Rectangle.Inflate(k_rect, -Px(2), -Px(3)), CornerRadius())
                    Using k_brush As New SolidBrush(k_p.ButtonHoverColor)
                        k_g.FillPath(k_brush, k_path)
                    End Using
                End Using
            End If
            Dim k_tabColor As Color = If(_rightEndOnly, LockedTextColor(k_p, k_p.SurfaceColor), If(k_isActive, k_p.TextColor, k_p.TextDimColor))
            TextRenderer.DrawText(k_g, k_tab.Text, If(k_isActive, BoldFont(), BodyFont()), k_rect, k_tabColor,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine)
            If k_isActive Then
                Using k_brush As New SolidBrush(If(_rightEndOnly, k_tabColor, k_p.AccentColor))
                    k_g.FillRectangle(k_brush, k_rect.Left + Px(10), k_rect.Bottom - Px(3), k_rect.Width - Px(20), Px(2))
                End Using
            End If
        Next

        If _rightTextRect.Width > 0 AndAlso Not String.IsNullOrEmpty(_rightText) Then
            TextRenderer.DrawText(k_g, _rightText, RightFont(), _rightTextRect, k_p.TextDimColor,
                                  TextFormatFlags.Right Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or
                                  TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis)
        End If

        ' Chevron: points up when unfolded (click to fold), down when folded.
        If _hotChevron Then
            Using k_path As GraphicsPath = ThemeShapes.RoundedRect(Rectangle.Inflate(_chevronRect, -Px(2), -Px(3)), CornerRadius())
                Using k_brush As New SolidBrush(k_p.ButtonHoverColor)
                    k_g.FillPath(k_brush, k_path)
                End Using
            End Using
        End If
        Dim k_cx As Integer = _chevronRect.Left + _chevronRect.Width \ 2
        Dim k_cy As Integer = _chevronRect.Top + _chevronRect.Height \ 2
        Dim k_s As Integer = Px(4)
        Dim k_chevronColor As Color = If(_rightEndOnly, LockedTextColor(k_p, k_p.SurfaceColor), k_p.TextDimColor)
        Using k_pen As New Pen(k_chevronColor, Math.Max(1.0F, Px(2) / 2.0F))
            If _collapsed Then
                k_g.DrawLines(k_pen, New Point() {New Point(k_cx - k_s, k_cy - k_s \ 2), New Point(k_cx, k_cy + k_s \ 2), New Point(k_cx + k_s, k_cy - k_s \ 2)})
            Else
                k_g.DrawLines(k_pen, New Point() {New Point(k_cx - k_s, k_cy + k_s \ 2), New Point(k_cx, k_cy - k_s \ 2), New Point(k_cx + k_s, k_cy + k_s \ 2)})
            End If
        End Using
    End Sub

    Private Sub PaintGroups(k_g As Graphics, k_p As ThemePalette)
        Dim k_active As KBotRibbonTab = ActiveTab()
        If k_active IsNot Nothing Then
            For Each k_group As KBotRibbonGroup In k_active.Groups
                PaintGroup(k_g, k_p, k_group)
            Next
        End If
        For Each k_extra As KBotRibbonGroup In _extraRightGroups
            PaintGroup(k_g, k_p, k_extra)
        Next
        PaintGroup(k_g, k_p, _rightGroup)
        PaintGroup(k_g, k_p, _formGroup)
        For Each k_standard As KBotRibbonGroup In _standardGroups
            PaintGroup(k_g, k_p, k_standard)
        Next
    End Sub

    Private Sub PaintGroup(k_g As Graphics, k_p As ThemePalette, k_group As KBotRibbonGroup)
        If k_group.Bounds.IsEmpty Then Return
        Dim k_locked As Boolean = GroupLocked(k_group)
        For Each k_button As KBotRibbonButton In k_group.Buttons
            If Not k_button.Bounds.IsEmpty Then PaintButton(k_g, k_p, k_button, k_locked)
        Next
        Using k_sepPen As New Pen(k_p.BorderColor)
            For Each k_button As KBotRibbonButton In k_group.Buttons
                If k_button.SeparatorX < 0 OrElse k_button.Bounds.IsEmpty Then Continue For
                k_g.DrawLine(k_sepPen, k_button.SeparatorX, k_group.Bounds.Top + Px(8), k_button.SeparatorX, k_group.CaptionBounds.Top - Px(2))
            Next
        End Using
        Dim k_captionColor As Color = If(k_locked, LockedTextColor(k_p, k_p.SurfaceAltColor), k_p.TextDimColor)
        TextRenderer.DrawText(k_g, k_group.Text, CaptionFont(), k_group.CaptionBounds, k_captionColor,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or
                              TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis)
        Using k_pen As New Pen(k_p.BorderColor)
            k_g.DrawLine(k_pen, k_group.Bounds.Right, k_group.Bounds.Top + Px(6), k_group.Bounds.Right, k_group.Bounds.Bottom - Px(6))
        End Using
    End Sub

    ' k_locked (slice 0113-04): out of reach while a modal window is open -- faded text, grey icon, whatever its Enabled says.
    Private Sub PaintButton(k_g As Graphics, k_p As ThemePalette, k_button As KBotRibbonButton, k_locked As Boolean)
        Dim k_rect As Rectangle = k_button.Bounds
        Dim k_inner As Rectangle = Rectangle.Inflate(k_rect, -Px(1), -Px(1))
        If k_button.Enabled AndAlso Not k_locked Then
            If ReferenceEquals(k_button, _pressedButton) AndAlso ReferenceEquals(k_button, _hotButton) Then
                FillRounded(k_g, k_inner, k_p.ButtonPressedColor)
            ElseIf ReferenceEquals(k_button, _hotButton) Then
                FillRounded(k_g, k_inner, k_p.ButtonHoverColor)
            End If
        End If

        Dim k_color As Color = If(k_button.Enabled, If(k_button.ForeColor.IsEmpty, k_p.TextColor, k_button.ForeColor), k_p.DisabledTextColor)
        If k_locked Then k_color = LockedTextColor(k_p, k_p.SurfaceAltColor)
        If k_button.Large AndAlso Not k_button.DrawSmall Then
            Dim k_icon As Integer = Px(LargeIcon)
            Dim k_lines As List(Of String) = WrapLines(k_button.Text, k_rect.Width - Px(4), 2)
            Dim k_lineH As Integer = BodyFont().Height
            ' A pinned button is centred in the whole height; the buttons of a group hang from the top (the group
            ' caption is below them).
            Dim k_top As Integer = k_rect.Top + Px(4)
            If k_button.CenterV Then
                Dim k_block As Integer = k_icon + Px(2) + k_lines.Count * k_lineH
                k_top = k_rect.Top + Math.Max(Px(2), (k_rect.Height - k_block) \ 2)
            End If
            Dim k_iconRect As New Rectangle(k_rect.Left + (k_rect.Width - k_icon) \ 2, k_top, k_icon, k_icon)
            DrawIcon(k_g, k_button, k_iconRect, k_locked)
            Dim k_y As Integer = k_iconRect.Bottom + Px(2)
            For Each k_line As String In k_lines
                TextRenderer.DrawText(k_g, k_line, BodyFont(), New Rectangle(k_rect.Left + Px(2), k_y, k_rect.Width - Px(4), k_lineH), k_color,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.Top Or TextFormatFlags.NoPadding Or
                                      TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis)
                k_y += k_lineH
            Next
        Else
            Dim k_icon As Integer = Px(SmallIcon)
            Dim k_iconRect As New Rectangle(k_rect.Left + Px(6), k_rect.Top + (k_rect.Height - k_icon) \ 2, k_icon, k_icon)
            DrawIcon(k_g, k_button, k_iconRect, k_locked)
            Dim k_textRect As New Rectangle(k_iconRect.Right + Px(6), k_rect.Top, k_rect.Right - k_iconRect.Right - Px(8), k_rect.Height)
            TextRenderer.DrawText(k_g, k_button.Text, BodyFont(), k_textRect, k_color,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or
                                  TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis)
        End If
    End Sub

    Private Sub FillRounded(k_g As Graphics, k_rect As Rectangle, k_color As Color)
        Using k_path As GraphicsPath = ThemeShapes.RoundedRect(k_rect, CornerRadius())
            Using k_brush As New SolidBrush(k_color)
                k_g.FillPath(k_brush, k_path)
            End Using
        End Using
    End Sub

    Private Shared Sub DrawIcon(k_g As Graphics, k_button As KBotRibbonButton, k_rect As Rectangle, k_locked As Boolean)
        If k_button.Image Is Nothing Then Return
        Dim k_mode As InterpolationMode = k_g.InterpolationMode
        k_g.InterpolationMode = InterpolationMode.HighQualityBicubic
        k_g.PixelOffsetMode = PixelOffsetMode.HighQuality
        Try
            If k_button.Enabled AndAlso Not k_locked Then
                k_g.DrawImage(k_button.Image, k_rect)
            Else
                ' Disabled: see-through. Locked under a modal window (slice 0113-04): see-through AND grey.
                Dim k_matrix As ColorMatrix = If(k_locked, GreyMatrix(), New ColorMatrix())
                k_matrix.Matrix33 = 0.4F
                Using k_attrs As New ImageAttributes()
                    k_attrs.SetColorMatrix(k_matrix)
                    k_g.DrawImage(k_button.Image, k_rect, 0, 0, k_button.Image.Width, k_button.Image.Height, GraphicsUnit.Pixel, k_attrs)
                End Using
            End If
        Finally
            k_g.InterpolationMode = k_mode
        End Try
    End Sub

    ' Every channel of the result is the brightness of the source (the usual luminance weights).
    Private Shared Function GreyMatrix() As ColorMatrix
        Return New ColorMatrix(New Single()() {
            New Single() {0.299F, 0.299F, 0.299F, 0F, 0F},
            New Single() {0.587F, 0.587F, 0.587F, 0F, 0F},
            New Single() {0.114F, 0.114F, 0.114F, 0F, 0F},
            New Single() {0F, 0F, 0F, 1.0F, 0F},
            New Single() {0F, 0F, 0F, 0F, 1.0F}})
    End Function

    ' ---- Fly-out (slice 0114-24) ------------------------------------------------------------

    ' Opens the panel of the selected tab over the page under the folded ribbon. The fly-out is a child of the form, on top of the
    ' other controls and outside the docking, so the page does not move.
    Private Sub OpenFlyout()
        Try
            If _flyoutOpen OrElse Not _collapsed OrElse Not IsHandleCreated OrElse KBotDesignTime.IsDesignTime(Me) Then Return
            Dim k_form As Form = FindForm()
            If k_form Is Nothing OrElse ActiveTab() Is Nothing Then Return
            If _flyout Is Nothing Then _flyout = New KBotRibbonFlyout(Me)
            _flyoutOpen = True
            _layoutValid = False
            EnsureLayout()   ' the panel is laid out in the fly-out's coordinates; the fields move into it
            If Not ReferenceEquals(_flyout.Parent, k_form) Then k_form.Controls.Add(_flyout)
            _flyout.Bounds = New Rectangle(k_form.PointToClient(PointToScreen(New Point(0, Height - 1))), New Size(Width, PanelPx() + 1))
            _flyout.Visible = True
            _flyout.BringToFront()
            _flyoutForm = k_form
            AddHandler k_form.Deactivate, AddressOf FlyoutHostChanged
            AddHandler k_form.SizeChanged, AddressOf FlyoutHostChanged
            AddHandler k_form.LocationChanged, AddressOf FlyoutHostChanged
            _flyoutFilter = New KBotRibbonFlyout.OutsideClickFilter(Me)
            Application.AddMessageFilter(_flyoutFilter)
            Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.OpenFlyout", ex)
            CloseFlyout()
        End Try
    End Sub

    ''' <summary>Closes the fly-out when it is open; the fields go back to the ribbon (hidden: the ribbon is folded).</summary>
    Private Sub CloseFlyout()
        If Not _flyoutOpen Then Return
        _flyoutOpen = False
        Try
            If _flyoutFilter IsNot Nothing Then
                Application.RemoveMessageFilter(_flyoutFilter)
                _flyoutFilter = Nothing
            End If
            If _flyoutForm IsNot Nothing Then
                RemoveHandler _flyoutForm.Deactivate, AddressOf FlyoutHostChanged
                RemoveHandler _flyoutForm.SizeChanged, AddressOf FlyoutHostChanged
                RemoveHandler _flyoutForm.LocationChanged, AddressOf FlyoutHostChanged
                _flyoutForm = Nothing
            End If
            _tooltip?.HideNow()
            _hotButton = Nothing
            _pressedButton = Nothing
            ' The fields must leave before the fly-out can ever be disposed with its children.
            For Each k_group As KBotRibbonGroup In AllGroups()
                For Each k_field As KBotRibbonField In k_group.Fields
                    Dim k_control As Control = k_field.Control
                    If k_control Is Nothing OrElse _flyout Is Nothing OrElse Not ReferenceEquals(k_control.Parent, _flyout) Then Continue For
                    k_control.Visible = False
                    Controls.Add(k_control)
                Next
            Next
            If _flyout IsNot Nothing Then _flyout.Visible = False
            _layoutValid = False
            If IsHandleCreated Then Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.CloseFlyout", ex)
        End Try
    End Sub

    Private Sub FlyoutHostChanged(k_sender As Object, k_e As EventArgs)
        CloseFlyout()
    End Sub

    ' The click that closes the fly-out: any mouse press in the form outside the fly-out and the tab strip (those two decide for
    ' themselves). A press in a window of its own (the list of a combo) is not ours to judge.
    Friend Sub FlyoutOutsideClick(k_hwnd As IntPtr)
        Try
            If Not _flyoutOpen OrElse _flyout Is Nothing Then Return
            If _flyoutForm Is Nothing OrElse Not _flyoutForm.IsHandleCreated Then
                CloseFlyout()
                Return
            End If
            If AdobeNativeMethods.GetAncestor(k_hwnd, AdobeNativeMethods.GA_ROOT) <> _flyoutForm.Handle Then Return
            Dim k_point As Point = Cursor.Position
            If _flyout.RectangleToScreen(_flyout.ClientRectangle).Contains(k_point) Then Return
            If RectangleToScreen(New Rectangle(0, 0, Width, Px(TabStripHeight))).Contains(k_point) Then Return
            CloseFlyout()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.FlyoutOutsideClick", ex)
        End Try
    End Sub

    ' Escape closes the fly-out (and only that); a list of a combo of the fly-out that is open keeps its own Escape.
    Friend Function FlyoutEscape() As Boolean
        Try
            If Not _flyoutOpen Then Return False
            For Each k_group As KBotRibbonGroup In AllGroups()
                For Each k_field As KBotRibbonField In k_group.Fields
                    Dim k_combo As KBotComboBox = TryCast(k_field.Control, KBotComboBox)
                    If k_combo IsNot Nothing AndAlso k_combo.DroppedDown Then Return False
                Next
            Next
            CloseFlyout()
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.FlyoutEscape", ex)
            Return False
        End Try
    End Function

    Friend Sub PaintFlyoutPanel(k_g As Graphics, k_size As Size)
        EnsureLayout()
        Dim k_p As ThemePalette = Palette()
        k_g.SmoothingMode = SmoothingMode.AntiAlias
        k_g.Clear(k_p.SurfaceAltColor)
        PaintGroups(k_g, k_p)
        Using k_pen As New Pen(k_p.BorderColor)
            k_g.DrawRectangle(k_pen, 0, 0, k_size.Width - 1, k_size.Height - 1)
        End Using
    End Sub

    Private Function FlyoutButtonAt(k_point As Point) As KBotRibbonButton
        Dim k_active As KBotRibbonTab = ActiveTab()
        If k_active IsNot Nothing Then
            For Each k_group As KBotRibbonGroup In k_active.Groups
                Dim k_found As KBotRibbonButton = ButtonInGroup(k_group, k_point)
                If k_found IsNot Nothing Then Return k_found
            Next
        End If
        Return RightButtonAt(k_point)
    End Function

    ' The button under the point in the groups at the right end of the panel (form, view, further view groups).
    Private Function RightButtonAt(k_point As Point) As KBotRibbonButton
        For Each k_standard As KBotRibbonGroup In _standardGroups
            Dim k_inStandard As KBotRibbonButton = ButtonInGroup(k_standard, k_point)
            If k_inStandard IsNot Nothing Then Return k_inStandard
        Next
        Dim k_inForm As KBotRibbonButton = ButtonInGroup(_formGroup, k_point)
        If k_inForm IsNot Nothing Then Return k_inForm
        For Each k_extra As KBotRibbonGroup In _extraRightGroups
            Dim k_inExtra As KBotRibbonButton = ButtonInGroup(k_extra, k_point)
            If k_inExtra IsNot Nothing Then Return k_inExtra
        Next
        Return ButtonInGroup(_rightGroup, k_point)
    End Function

    Friend Sub FlyoutMouseMove(k_point As Point)
        Try
            If Not _flyoutOpen Then Return
            EnsureLayout()
            Dim k_button As KBotRibbonButton = FlyoutButtonAt(k_point)
            If k_button IsNot Nothing AndAlso Not k_button.Enabled Then k_button = Nothing
            If ReferenceEquals(k_button, _hotButton) Then Return
            _hotButton = k_button
            _flyout.Invalidate()
            ShowButtonTip(k_button, _flyout)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.FlyoutMouseMove", ex)
        End Try
    End Sub

    Friend Sub FlyoutMouseLeave()
        Try
            _hotButton = Nothing
            _pressedButton = Nothing
            _tooltip?.HideNow()
            If _flyout IsNot Nothing Then _flyout.Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.FlyoutMouseLeave", ex)
        End Try
    End Sub

    Friend Sub FlyoutMouseDown(k_point As Point)
        Try
            If Not _flyoutOpen Then Return
            EnsureLayout()
            _tooltip?.HideNow()
            Dim k_button As KBotRibbonButton = FlyoutButtonAt(k_point)
            If k_button IsNot Nothing AndAlso k_button.Enabled Then
                _pressedButton = k_button
                _flyout.Invalidate()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.FlyoutMouseDown", ex)
        End Try
    End Sub

    ' The button is used: the fly-out goes first (so a window the command opens is not under it), then the command is raised.
    Friend Sub FlyoutMouseUp(k_point As Point)
        Try
            Dim k_pressed As KBotRibbonButton = _pressedButton
            _pressedButton = Nothing
            If _flyout IsNot Nothing Then _flyout.Invalidate()
            If k_pressed Is Nothing OrElse Not _flyoutOpen Then Return
            If Not ReferenceEquals(FlyoutButtonAt(k_point), k_pressed) Then Return
            CloseFlyout()
            RaiseEvent ItemClicked(Me, New KBotRibbonItemClickedEventArgs(k_pressed))
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.FlyoutMouseUp", ex)
        End Try
    End Sub

    ' ---- Tooltip zones (slice 0035-03) ------------------------------------------------------
    ' Both covered by the Try of the click filter.
    Private Function ToolTipObjectAt(k_point As Point) As Object Implements IKBotToolTipZones.ToolTipObjectAt
        If Not ClientRectangle.Contains(k_point) Then Return Nothing
        EnsureLayout()
        Return ButtonAt(k_point)
    End Function

    ' The same for the fly-out of the folded ribbon, in its own coordinates.
    Friend Function FlyoutToolTipObjectAt(k_point As Point) As Object
        If Not _flyoutOpen Then Return Nothing
        EnsureLayout()
        Return FlyoutButtonAt(k_point)
    End Function

    ' ---- Input ------------------------------------------------------------------------------

    Private Function ButtonAt(k_point As Point) As KBotRibbonButton
        For Each k_pinnedButton As KBotRibbonButton In _pinned
            If Not k_pinnedButton.Bounds.IsEmpty AndAlso k_pinnedButton.Bounds.Contains(k_point) Then Return k_pinnedButton
        Next
        If _collapsed Then Return Nothing
        Dim k_active As KBotRibbonTab = If(_rightEndOnly, Nothing, ActiveTab())
        If k_active IsNot Nothing Then
            For Each k_group As KBotRibbonGroup In k_active.Groups
                Dim k_found As KBotRibbonButton = ButtonInGroup(k_group, k_point)
                If k_found IsNot Nothing Then Return k_found
            Next
        End If
        Return RightButtonAt(k_point)
    End Function

    Private Shared Function ButtonInGroup(k_group As KBotRibbonGroup, k_point As Point) As KBotRibbonButton
        If k_group.Bounds.IsEmpty OrElse Not k_group.Bounds.Contains(k_point) Then Return Nothing
        For Each k_button As KBotRibbonButton In k_group.Buttons
            If Not k_button.Bounds.IsEmpty AndAlso k_button.Bounds.Contains(k_point) Then Return k_button
        Next
        Return Nothing
    End Function

    Private Function TabAt(k_point As Point) As KBotRibbonTab
        If _rightEndOnly Then Return Nothing
        For Each k_tab As KBotRibbonTab In _tabs
            If Not k_tab.Bounds.IsEmpty AndAlso k_tab.Bounds.Contains(k_point) Then Return k_tab
        Next
        Return Nothing
    End Function

    Protected Overrides Sub OnMouseMove(k_e As MouseEventArgs)
        MyBase.OnMouseMove(k_e)
        Try
            If KBotDesignTime.IsDesignTime(Me) Then Return
            EnsureLayout()
            Dim k_button As KBotRibbonButton = ButtonAt(k_e.Location)
            If k_button IsNot Nothing AndAlso Not k_button.Enabled Then k_button = Nothing
            Dim k_tab As KBotRibbonTab = TabAt(k_e.Location)
            Dim k_chevron As Boolean = Not _rightEndOnly AndAlso _chevronRect.Contains(k_e.Location)

            Dim k_changed As Boolean = Not ReferenceEquals(k_button, _hotButton) OrElse
                                       Not ReferenceEquals(k_tab, _hotTab) OrElse k_chevron <> _hotChevron
            If Not k_changed Then Return
            Dim k_buttonChanged As Boolean = Not ReferenceEquals(k_button, _hotButton)
            _hotButton = k_button
            _hotTab = k_tab
            _hotChevron = k_chevron
            Invalidate()
            If k_buttonChanged Then ShowButtonTip(k_button)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.OnMouseMove", ex)
        End Try
    End Sub

    Private Sub ShowButtonTip(k_button As KBotRibbonButton, Optional k_origin As Control = Nothing)
        If _tooltip Is Nothing Then Return
        If k_origin Is Nothing Then k_origin = Me   ' the fly-out passes itself: the button's bounds are in its coordinates
        _tooltip.HideNow()
        If k_button Is Nothing Then Return
        Dim k_header As String = k_button.ToolTipHeader
        ' Slice RBB0-01: the shortcut of the button is written after the title of its tooltip.
        If k_button.ShortcutKeys <> Keys.None Then
            k_header = If(String.IsNullOrEmpty(k_header), k_button.Text, k_header) & " (" & ShortcutText(k_button.ShortcutKeys) & ")"
        End If
        If String.IsNullOrEmpty(k_button.ToolTipText) AndAlso String.IsNullOrEmpty(k_header) Then Return
        Dim k_content As New KBotToolTipContent() With {
            .Text = k_button.ToolTipText,
            .HeaderText = If(String.IsNullOrEmpty(k_header), Nothing, k_header)
        }
        _tooltip.ShowAt(k_origin, k_content, k_origin.PointToScreen(New Point(k_button.Bounds.Left, k_button.Bounds.Bottom + Px(2))))
    End Sub

    Protected Overrides Sub OnMouseLeave(k_e As EventArgs)
        MyBase.OnMouseLeave(k_e)
        Try
            _hotButton = Nothing
            _hotTab = Nothing
            _hotChevron = False
            _pressedButton = Nothing
            _tooltip?.HideNow()
            Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.OnMouseLeave", ex)
        End Try
    End Sub

    Protected Overrides Sub OnMouseDown(k_e As MouseEventArgs)
        MyBase.OnMouseDown(k_e)
        Try
            If KBotDesignTime.IsDesignTime(Me) OrElse k_e.Button <> MouseButtons.Left Then Return
            EnsureLayout()
            _tooltip?.HideNow()
            If Not _rightEndOnly AndAlso _chevronRect.Contains(k_e.Location) Then
                Collapsed = Not _collapsed
                Return
            End If
            Dim k_tab As KBotRibbonTab = TabAt(k_e.Location)
            If k_tab IsNot Nothing Then
                If k_e.Clicks >= 2 Then Return   ' a double click: OnMouseDoubleClick folds / unfolds
                Dim k_index As Integer = _tabs.IndexOf(k_tab)
                If _collapsed Then
                    ' Folded (slice 0114-24): a click opens the tab's panel as a fly-out, a click on the tab already open closes it.
                    If _flyoutOpen AndAlso k_index = _selectedTab Then
                        CloseFlyout()
                    Else
                        SelectedTabIndex = k_index
                        OpenFlyout()
                    End If
                Else
                    SelectedTabIndex = k_index
                End If
                RaiseEvent TabClicked(Me, New KBotRibbonTabClickedEventArgs(k_tab, k_index))
                Return
            End If
            Dim k_button As KBotRibbonButton = ButtonAt(k_e.Location)
            If k_button IsNot Nothing AndAlso k_button.Enabled Then
                CloseFlyout()   ' a pinned button of the tab strip was pressed: the fly-out goes, the command runs
                _pressedButton = k_button
                Invalidate()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.OnMouseDown", ex)
        End Try
    End Sub

    Protected Overrides Sub OnMouseUp(k_e As MouseEventArgs)
        MyBase.OnMouseUp(k_e)
        Try
            If KBotDesignTime.IsDesignTime(Me) OrElse k_e.Button <> MouseButtons.Left Then Return
            Dim k_pressed As KBotRibbonButton = _pressedButton
            _pressedButton = Nothing
            Invalidate()
            If k_pressed Is Nothing Then Return
            If Not ReferenceEquals(ButtonAt(k_e.Location), k_pressed) Then Return
            RaiseEvent ItemClicked(Me, New KBotRibbonItemClickedEventArgs(k_pressed))
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.OnMouseUp", ex)
        End Try
    End Sub

    ' Double click on a tab folds the ribbon, or unfolds it for good when it is folded (a single click only opens the fly-out).
    Protected Overrides Sub OnMouseDoubleClick(k_e As MouseEventArgs)
        MyBase.OnMouseDoubleClick(k_e)
        Try
            If KBotDesignTime.IsDesignTime(Me) OrElse k_e.Button <> MouseButtons.Left Then Return
            If TabAt(k_e.Location) Is Nothing Then Return
            Collapsed = Not _collapsed
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.OnMouseDoubleClick", ex)
        End Try
    End Sub

End Class
