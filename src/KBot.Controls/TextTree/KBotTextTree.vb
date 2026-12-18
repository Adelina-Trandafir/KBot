Option Strict On
Imports System.ComponentModel

''' <summary>
''' A READ-ONLY tree of pre-formatted text (slice TTRN-01): header, titles, subtitles and content, each with
''' its own font and its own indent, a small expander in front of every line that has lines under it, and
''' text that can be selected with the mouse and copied (Ctrl+C plain, Ctrl+Shift+C with the indent).
'''
''' <para><b>First user:</b> the release notes. A version is a <see cref="KBotTextTreeKind.Title"/>, a group
''' (ADECHIT, VERCON, KBOT) a <see cref="KBotTextTreeKind.Subtitle"/>, one change a
''' <see cref="KBotTextTreeKind.Content"/>.</para>
'''
''' <para><b>Nesting comes from the kind and the order</b>: <see cref="AddNode"/> hangs a Subtitle under the last
''' Title, and a Content under the last Subtitle (or the last Title). No indentation is parsed anywhere.</para>
'''
''' <para><b>Right click on blank space</b> opens the menu that closes / opens whole levels. Only the OPEN rows
''' are selected and copied.</para>
'''
''' <para>Pixel metrics are LOGICAL (96 dpi), scaled at layout time (CONTROLS.md C2). Colours come from the
''' palette only. Conventions C1..C9: <c>src/KBot.Controls/CONTROLS.md</c>.</para>
''' </summary>
<ToolboxItem(True)>
<DefaultProperty("IndentWidth")>
Partial Public NotInheritable Class KBotTextTree
    Inherits Control
    Implements IThemedControl

    Private ReadOnly _roots As New List(Of KBotTextTreeNode)()
    Private _lastTitle As KBotTextTreeNode
    Private _lastSubtitle As KBotTextTreeNode
    Private _newNodesExpanded As Boolean = True
    Private _indentWidth As Integer = 18
    Private _updateDepth As Integer
    Private _scheme As ThemeScheme

    ' ── Fonts: Nothing = derived from Font (C1) ──────────────────────────────
    Private _baseFontPinned As Boolean
    Private ReadOnly _fontPinned(4) As Font
    Private ReadOnly _fontCache(4) As Font
    Private ReadOnly _fontDerived As New List(Of Font)()

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.Selectable, True)
        TabStop = True
        InitializeComponent()
        MyBase.Font = New Font("Segoe UI", 9.75F)
    End Sub

    Protected Overrides ReadOnly Property DefaultSize As Size
        Get
            Return New Size(400, 300)
        End Get
    End Property

    Protected Overrides Sub Dispose(k_disposing As Boolean)
        Try
            If k_disposing Then
                DisposeFontCache()
                If _menu IsNot Nothing AndAlso Not _menu.IsDisposed Then _menu.Dispose()
                If components IsNot Nothing Then components.Dispose()
            End If
        Finally
            MyBase.Dispose(k_disposing)
        End Try
    End Sub

    ' ═══ Data ════════════════════════════════════════════════════════════════

    ''' <summary>The rows with no parent (Headers, Titles, and anything whose parent kind never came).</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property Nodes As IReadOnlyList(Of KBotTextTreeNode)
        Get
            Return _roots
        End Get
    End Property

    ''' <summary>Adds a row at the end; its parent is decided by <paramref name="k_kind"/> and the rows before it.</summary>
    Public Function AddNode(k_kind As KBotTextTreeKind, k_text As String) As KBotTextTreeNode
        If Not [Enum].IsDefined(GetType(KBotTextTreeKind), k_kind) Then
            Throw New ArgumentException("Unknown kind: " & k_kind.ToString(), NameOf(k_kind))
        End If
        Dim k_parent As KBotTextTreeNode = Nothing
        Select Case k_kind
            Case KBotTextTreeKind.Subtitle : k_parent = _lastTitle
            Case KBotTextTreeKind.Content : k_parent = If(_lastSubtitle, _lastTitle)
        End Select
        Dim k_node As New KBotTextTreeNode(Me, k_kind, k_text, k_parent, _newNodesExpanded)
        If k_parent Is Nothing Then _roots.Add(k_node) Else k_parent.AddChild(k_node)
        If k_kind = KBotTextTreeKind.Title Then
            _lastTitle = k_node
            _lastSubtitle = Nothing
        ElseIf k_kind = KBotTextTreeKind.Subtitle Then
            _lastSubtitle = k_node
        End If
        InvalidateLayout()
        Return k_node
    End Function

    ''' <summary>Removes every row and the selection.</summary>
    Public Sub Clear()
        _roots.Clear()
        _lastTitle = Nothing
        _lastSubtitle = Nothing
        ClearSelectionCore()
        InvalidateLayout()
    End Sub

    ''' <summary>Stops the redraw / relayout while many rows are added or changed; pair with <see cref="EndUpdate"/>.</summary>
    Public Sub BeginUpdate()
        _updateDepth += 1
    End Sub

    Public Sub EndUpdate()
        If _updateDepth > 0 Then _updateDepth -= 1
        If _updateDepth = 0 Then InvalidateLayout()
    End Sub

    ''' <summary>Called by a node whose <c>Expanded</c> changed.</summary>
    Friend Sub NodeExpandedChanged()
        ClearSelectionCore()
        InvalidateLayout()
    End Sub

    ''' <summary>Every node of this kind and below closed, the kinds above it opened (what the menu «Restrange la ...» does).</summary>
    Public Sub CollapseTo(k_kind As KBotTextTreeKind)
        BeginUpdate()
        Try
            For Each k_node As KBotTextTreeNode In AllNodes()
                If Not k_node.HasChildren Then Continue For
                k_node.Expanded = (k_node.Kind < k_kind)
            Next
        Finally
            EndUpdate()
        End Try
    End Sub

    ''' <summary>Every node of this kind and above opened, the kinds below it as they are (what the menu «Desfa la ...» does).</summary>
    Public Sub ExpandTo(k_kind As KBotTextTreeKind)
        BeginUpdate()
        Try
            For Each k_node As KBotTextTreeNode In AllNodes()
                If k_node.HasChildren AndAlso k_node.Kind <= k_kind Then k_node.Expanded = True
            Next
        Finally
            EndUpdate()
        End Try
    End Sub

    Public Sub ExpandAll()
        ExpandTo(KBotTextTreeKind.Content)
    End Sub

    Private Iterator Function AllNodes() As IEnumerable(Of KBotTextTreeNode)
        Dim k_stack As New Stack(Of KBotTextTreeNode)()
        For k_i As Integer = _roots.Count - 1 To 0 Step -1
            k_stack.Push(_roots(k_i))
        Next
        While k_stack.Count > 0
            Dim k_node As KBotTextTreeNode = k_stack.Pop()
            Yield k_node
            For k_i As Integer = k_node.Children.Count - 1 To 0 Step -1
                k_stack.Push(k_node.Children(k_i))
            Next
        End While
    End Function

    ' ═══ Properties ══════════════════════════════════════════════════════════

    <Category("K-BOT")>
    <Description("Cat se intinde fiecare nivel spre dreapta, in pixeli logici (96 dpi).")>
    <DefaultValue(18)>
    Public Property IndentWidth As Integer
        Get
            Return _indentWidth
        End Get
        Set(k_value As Integer)
            k_value = Math.Max(4, Math.Min(120, k_value))
            If _indentWidth = k_value Then Return
            _indentWidth = k_value
            InvalidateLayout()
        End Set
    End Property

    <Category("K-BOT")>
    <Description("Daca randurile adaugate de aici incolo sunt deschise.")>
    <DefaultValue(True)>
    Public Property NewNodesExpanded As Boolean
        Get
            Return _newNodesExpanded
        End Get
        Set(k_value As Boolean)
            _newNodesExpanded = k_value
        End Set
    End Property

    ' ═══ Fonts (C1, C4) ══════════════════════════════════════════════════════

    Public Overrides Property Font As Font
        Get
            Return MyBase.Font
        End Get
        Set(k_value As Font)
            _baseFontPinned = (k_value IsNot Nothing)
            MyBase.Font = If(k_value, New Font("Segoe UI", 9.75F))
        End Set
    End Property

    Public Function ShouldSerializeFont() As Boolean
        Return _baseFontPinned
    End Function

    Public Overrides Sub ResetFont()
        _baseFontPinned = False
        MyBase.Font = New Font("Segoe UI", 9.75F)
    End Sub

    Protected Overrides Sub OnFontChanged(k_e As EventArgs)
        MyBase.OnFontChanged(k_e)
        DisposeFontCache()
        InvalidateLayout()
    End Sub

    <Category("K-BOT")>
    <Description("Fontul liniei de antet. Gol = derivat din Font.")>
    Public Property HeaderFont As Font
        Get
            Return KindFont(KBotTextTreeKind.Header)
        End Get
        Set(k_value As Font)
            SetKindFont(KBotTextTreeKind.Header, k_value)
        End Set
    End Property

    Public Function ShouldSerializeHeaderFont() As Boolean
        Return _fontPinned(0) IsNot Nothing
    End Function

    Public Sub ResetHeaderFont()
        SetKindFont(KBotTextTreeKind.Header, Nothing)
    End Sub

    <Category("K-BOT")>
    <Description("Fontul titlurilor. Gol = derivat din Font.")>
    Public Property TitleFont As Font
        Get
            Return KindFont(KBotTextTreeKind.Title)
        End Get
        Set(k_value As Font)
            SetKindFont(KBotTextTreeKind.Title, k_value)
        End Set
    End Property

    Public Function ShouldSerializeTitleFont() As Boolean
        Return _fontPinned(1) IsNot Nothing
    End Function

    Public Sub ResetTitleFont()
        SetKindFont(KBotTextTreeKind.Title, Nothing)
    End Sub

    <Category("K-BOT")>
    <Description("Fontul subtitlurilor. Gol = derivat din Font.")>
    Public Property SubtitleFont As Font
        Get
            Return KindFont(KBotTextTreeKind.Subtitle)
        End Get
        Set(k_value As Font)
            SetKindFont(KBotTextTreeKind.Subtitle, k_value)
        End Set
    End Property

    Public Function ShouldSerializeSubtitleFont() As Boolean
        Return _fontPinned(2) IsNot Nothing
    End Function

    Public Sub ResetSubtitleFont()
        SetKindFont(KBotTextTreeKind.Subtitle, Nothing)
    End Sub

    <Category("K-BOT")>
    <Description("Fontul continutului. Gol = Font.")>
    Public Property ContentFont As Font
        Get
            Return KindFont(KBotTextTreeKind.Content)
        End Get
        Set(k_value As Font)
            SetKindFont(KBotTextTreeKind.Content, k_value)
        End Set
    End Property

    Public Function ShouldSerializeContentFont() As Boolean
        Return _fontPinned(3) IsNot Nothing
    End Function

    Public Sub ResetContentFont()
        SetKindFont(KBotTextTreeKind.Content, Nothing)
    End Sub

    Private Sub SetKindFont(k_kind As KBotTextTreeKind, k_value As Font)
        _fontPinned(CInt(k_kind)) = k_value
        DisposeFontCache()
        InvalidateLayout()
    End Sub

    ''' <summary>The font the rows of this kind are painted with.</summary>
    Friend Function KindFont(k_kind As KBotTextTreeKind) As Font
        If k_kind = KBotTextTreeKind.Plain Then k_kind = KBotTextTreeKind.Content
        Dim k_i As Integer = CInt(k_kind)
        If _fontPinned(k_i) IsNot Nothing Then Return _fontPinned(k_i)
        If _fontCache(k_i) Is Nothing Then
            Dim k_base As Font = MyBase.Font
            Select Case k_kind
                Case KBotTextTreeKind.Header : _fontCache(k_i) = NewDerived(k_base.FontFamily, k_base.Size * 1.25F, FontStyle.Bold)
                Case KBotTextTreeKind.Title : _fontCache(k_i) = NewDerived(k_base.FontFamily, k_base.Size * 1.1F, FontStyle.Bold)
                Case KBotTextTreeKind.Subtitle : _fontCache(k_i) = NewDerived(k_base.FontFamily, k_base.Size, FontStyle.Bold Or FontStyle.Italic)
                Case Else : _fontCache(k_i) = k_base
            End Select
        End If
        Return _fontCache(k_i)
    End Function

    Private Function NewDerived(k_family As FontFamily, k_size As Single, k_style As FontStyle) As Font
        Dim k_font As New Font(k_family, k_size, k_style)
        _fontDerived.Add(k_font)
        Return k_font
    End Function

    Private Sub DisposeFontCache()
        For k_i As Integer = 0 To _fontCache.Length - 1
            _fontCache(k_i) = Nothing
        Next
        For Each k_font As Font In _fontDerived
            k_font.Dispose()
        Next
        _fontDerived.Clear()
    End Sub

    ' ═══ Theme (C5) ══════════════════════════════════════════════════════════

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            _scheme = k_scheme
            If vScroll IsNot Nothing Then vScroll.ApplyTheme(k_scheme)
            Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotTextTree.ApplyTheme", ex)
        End Try
    End Sub

    Private Function Pal() As ThemePalette
        Return If(_scheme IsNot Nothing, _scheme.Palette, ThemeManager.Current.Palette)
    End Function

    Private Function KindColor(k_kind As KBotTextTreeKind) As Color
        Dim k_pal As ThemePalette = Pal()
        Return If(k_kind = KBotTextTreeKind.Header OrElse k_kind = KBotTextTreeKind.Subtitle,
                  k_pal.AccentColor, k_pal.TextColor)
    End Function

End Class
