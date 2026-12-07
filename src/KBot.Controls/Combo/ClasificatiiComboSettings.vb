Option Strict On
Imports System.Collections
Imports System.Collections.Generic
Imports System.Linq

''' <summary>
''' How a combo shows and finds classifications (slice CC00-01): the one place that holds the behaviour, shared by <see cref="ClasificatiiCombo"/> (which owns
''' one) and by the grid's combo editor (a <see cref="KBotDataColumn"/> hands its own to the editor while a cell of that column is edited). A
''' <see cref="KBotComboBox"/> with settings shows the list as the tree of the "Clasificatii" window and searches by code and name; without settings it
''' is the plain combo it always was.
''' </summary>
Public NotInheritable Class ClasificatiiComboSettings

    Private _displayMode As ClasificatiiDisplayMode = ClasificatiiDisplayMode.CodeOnly
    Private _startCollapsedAt As ClasificatiiLevel = ClasificatiiLevel.None
    Private _names As New ClasificatiiComboNames()
    Private _indentStep As Integer = DefaultIndentStep
    Private _minDropDownWidth As Integer = DefaultMinDropDownWidth
    Private _maxDropDownWidth As Integer = DefaultMaxDropDownWidth

    ''' <summary>The default of <see cref="MinDropDownWidth"/>, logical px.</summary>
    Public Const DefaultMinDropDownWidth As Integer = 240
    ''' <summary>The default of <see cref="MaxDropDownWidth"/>, logical px.</summary>
    Public Const DefaultMaxDropDownWidth As Integer = 480

    ''' <summary>The default of <see cref="IndentStep"/>, logical px.</summary>
    Public Const DefaultIndentStep As Integer = 10

    ''' <summary>What the text part shows for the chosen classification.</summary>
    Public Property DisplayMode As ClasificatiiDisplayMode
        Get
            Return _displayMode
        End Get
        Set(k_value As ClasificatiiDisplayMode)
            If Not [Enum].IsDefined(GetType(ClasificatiiDisplayMode), k_value) Then
                Throw New ArgumentOutOfRangeException(NameOf(k_value), k_value, "Unknown display mode.")
            End If
            _displayMode = k_value
        End Set
    End Property

    ''' <summary>The level at which the list starts folded (None = all open).</summary>
    Public Property StartCollapsedAt As ClasificatiiLevel
        Get
            Return _startCollapsedAt
        End Get
        Set(k_value As ClasificatiiLevel)
            If Not [Enum].IsDefined(GetType(ClasificatiiLevel), k_value) Then
                Throw New ArgumentOutOfRangeException(NameOf(k_value), k_value, "Unknown level.")
            End If
            _startCollapsedAt = k_value
        End Set
    End Property

    ''' <summary>On opening, scroll to and highlight the classification already in the text part (no selection event).</summary>
    Public Property HighlightCurrentOnDropDown As Boolean = True

    ''' <summary>On = the list takes its width from its widest rows, never less than <see cref="MinDropDownWidth"/> and never more than <see cref="MaxDropDownWidth"/>
    ''' (the box itself, or the host's own minimum width, is still the least it can be). Off = as wide as the box, like a plain combo.</summary>
    Public Property AutoDropDownWidth As Boolean = True

    ''' <summary>The narrowest the list is when <see cref="AutoDropDownWidth"/> is on, even under a narrow box; logical px (96 dpi, scaled at runtime).</summary>
    Public Property MinDropDownWidth As Integer
        Get
            Return _minDropDownWidth
        End Get
        Set(k_value As Integer)
            If k_value < 60 OrElse k_value > 2000 Then
                Throw New ArgumentOutOfRangeException(NameOf(k_value), k_value, "MinDropDownWidth must be between 60 and 2000.")
            End If
            _minDropDownWidth = k_value
        End Set
    End Property

    ''' <summary>The widest the list is made by <see cref="AutoDropDownWidth"/>, however long a row is (a longer row is cut with dots); logical px.
    ''' Smaller than <see cref="MinDropDownWidth"/> counts as equal to it.</summary>
    Public Property MaxDropDownWidth As Integer
        Get
            Return _maxDropDownWidth
        End Get
        Set(k_value As Integer)
            If k_value < 60 OrElse k_value > 2000 Then
                Throw New ArgumentOutOfRangeException(NameOf(k_value), k_value, "MaxDropDownWidth must be between 60 and 2000.")
            End If
            _maxDropDownWidth = k_value
        End Set
    End Property

    ''' <summary>
    ''' When not empty, the list starts with a row of this text that means "no classification" (e.g. "Fara clasificatie"): a choice, not an empty box. It is a
    ''' <see cref="ClasificatiiComboItem"/> with <see cref="ClasificatiiComboItem.IsNone"/>; its <c>Tag</c> is <see cref="NoneTag"/>.
    ''' </summary>
    Public Property NoneText As String = String.Empty

    ''' <summary>
    ''' On (default): while the "no classification" row is the chosen one, the text part is EMPTY and <see cref="NoneText"/> shows as pale placeholder text that goes
    ''' away when the box is clicked (the combo needs <c>PlaceholderInTextBox</c>); an empty box left by the operator means "no classification" too. Off: the text part
    ''' holds <see cref="NoneText"/> as real text.
    ''' </summary>
    Public Property NoneAsPlaceholder As Boolean = True

    ''' <summary>What the "no classification" row carries in its <c>Tag</c> (the host's own "none" object).</summary>
    Public Property NoneTag As Object

    ''' <summary>The header of the group the items with <see cref="ClasificatiiComboItem.Preferred"/> are also listed in, at the top.</summary>
    Public Property PreferredCaption As String = "Preferate"

    ''' <summary>
    ''' For a grid column whose cells hold something else than the item (a text, the host's own object): turns the picked classification into the
    ''' cell's value. Nothing = the cell holds the <see cref="ClasificatiiComboItem"/> itself. The cell's value goes back into the editor as TEXT (the
    ''' column's formatter), which the editor resolves by code or name.
    ''' </summary>
    Public Property CellValue As Func(Of ClasificatiiComboItem, Object)

    ''' <summary>
    ''' For a grid column whose cells hold something else than the item: the classification a cell's CURRENT value stands for (Nothing = none). The editor then opens
    ''' with it chosen and shown, so the list opens on it; leaving the cell untouched changes nothing. Without it the cell's value goes into the editor as text, which
    ''' the editor resolves by code or name.
    ''' </summary>
    Public Property ItemOfCell As Func(Of Object, ClasificatiiComboItem)

    ''' <summary>How far each level of the tree is indented in the list, logical px (96 dpi, scaled at runtime). The fold triangle of a header takes the same width.</summary>
    Public Property IndentStep As Integer
        Get
            Return _indentStep
        End Get
        Set(k_value As Integer)
            If k_value < 6 OrElse k_value > 40 Then
                Throw New ArgumentOutOfRangeException(NameOf(k_value), k_value, "IndentStep must be between 6 and 40.")
            End If
            _indentStep = k_value
        End Set
    End Property

    ''' <summary>
    ''' Off (default) = the classifications are put in the order of the "Clasificatii" window (capitol, source, subcapitol, titlu, articol, alineat). On = they stay in
    ''' the order the host gave them: every branch of the tree sits where its first classification is and the classifications keep their order inside their
    ''' article (a window with an order of its own, e.g. a proposed source first, or by name). The "no classification" row is first either way.
    ''' </summary>
    Public Property KeepItemOrder As Boolean

    ''' <summary>The names of the upper levels. Never Nothing.</summary>
    Public Property Names As ClasificatiiComboNames
        Get
            Return _names
        End Get
        Set(k_value As ClasificatiiComboNames)
            _names = If(k_value, New ClasificatiiComboNames())
        End Set
    End Property

    ''' <summary>
    ''' For a grid column: the classifications every cell of the column offers (a cell may get its own list from the grid's
    ''' <c>ComboItemsRequested</c>). Not used by <see cref="ClasificatiiCombo"/>, which holds its items itself.
    ''' </summary>
    Public Property Items As IList(Of ClasificatiiComboItem)

    ''' <summary>What the face (and a grid cell) shows for an item: the text of <see cref="DisplayMode"/>; anything that is not a classification keeps its own text.</summary>
    Public Function FaceOf(k_item As Object) As String
        Dim k_clsf As ClasificatiiComboItem = TryCast(k_item, ClasificatiiComboItem)
        If k_clsf Is Nothing Then Return If(k_item Is Nothing, String.Empty, If(k_item.ToString(), String.Empty))
        If k_clsf.IsNone AndAlso NoneAsPlaceholder Then Return String.Empty
        Return ClasificatiiComboTree.FaceText(k_clsf, _displayMode)
    End Function

    ''' <summary>
    ''' The given objects, which must all be <see cref="ClasificatiiComboItem"/>, in tree order (what a combo with these settings needs in its
    ''' <c>Items</c>). Anything else THROWS: a mixed list would give a wrong tree.
    ''' </summary>
    Public Function Prepare(k_items As IEnumerable) As List(Of Object)
        ArgumentNullException.ThrowIfNull(k_items)
        Dim k_typed As New List(Of ClasificatiiComboItem)()
        For Each k_object As Object In k_items
            Dim k_item As ClasificatiiComboItem = TryCast(k_object, ClasificatiiComboItem)
            If k_item Is Nothing Then Throw New InvalidOperationException("A classification combo holds only ClasificatiiComboItem items.")
            k_typed.Add(k_item)
        Next
        Return Arrange(k_typed).Cast(Of Object)().ToList()
    End Function

    ''' <summary>The items as the list holds them: the "no classification" row first (when <see cref="NoneText"/> is set), then the items in tree order or, with
    ''' <see cref="KeepItemOrder"/>, as given.</summary>
    Public Function Arrange(k_items As IEnumerable(Of ClasificatiiComboItem)) As List(Of ClasificatiiComboItem)
        ArgumentNullException.ThrowIfNull(k_items)
        Dim k_list As List(Of ClasificatiiComboItem) = If(KeepItemOrder, New List(Of ClasificatiiComboItem)(k_items), ClasificatiiComboTree.Sorted(k_items))
        If Not String.IsNullOrEmpty(NoneText) Then k_list.Insert(0, ClasificatiiComboItem.CreateNone(NoneText, NoneTag))
        Return k_list
    End Function

    ' ── Behaviour, called by KBotComboBox when it has these settings ──────────────

    ' The items of the combo as classifications. Anything else in the list is a mistake of the host, not something to skip.
    Friend Function TypedItems(k_combo As KBotComboBox) As List(Of ClasificatiiComboItem)
        Dim k_list As New List(Of ClasificatiiComboItem)(k_combo.Items.Count)
        For Each k_object As Object In k_combo.Items
            Dim k_item As ClasificatiiComboItem = TryCast(k_object, ClasificatiiComboItem)
            If k_item Is Nothing Then
                Throw New InvalidOperationException("A classification combo holds only ClasificatiiComboItem items; fill it with SetClasificatii.")
            End If
            k_list.Add(k_item)
        Next
        Return k_list
    End Function

    ' The tree of the window: headers per level, the classification under its article.
    Friend Function BuildRows(k_combo As KBotComboBox, k_indexes As IList(Of Integer), k_highlightItem As Integer, k_firstWhenNone As Boolean,
                              ByRef k_highlightRow As Integer) As List(Of KBotComboListRow)
        Return ClasificatiiComboTree.BuildRows(TypedItems(k_combo), _names, PreferredCaption, k_indexes, k_highlightItem, k_firstWhenNone, k_highlightRow)
    End Function

    ' Typing finds by code and by name.
    Friend Function FindHits(k_combo As KBotComboBox, k_typed As String) As List(Of Integer)
        Return ClasificatiiComboTree.Find(TypedItems(k_combo), k_typed).All
    End Function

    ' A committed text is a face text, a full code or a name; or the start of exactly one code or name.
    Friend Function ResolveTypedText(k_combo As KBotComboBox, k_typed As String) As Integer
        Dim k_match As Integer = k_combo.FindStringExact(k_typed)
        If k_match >= 0 Then Return k_match
        Dim k_list As List(Of ClasificatiiComboItem) = TypedItems(k_combo)
        k_match = ClasificatiiComboTree.FindExact(k_list, k_typed)
        If k_match >= 0 Then Return k_match
        If k_combo.FindAsYouType Then
            Dim k_found As ClasificatiiComboTree.SearchResult = ClasificatiiComboTree.Find(k_list, k_typed)
            If k_found.Starts.Count = 1 Then Return k_found.Starts(0)
        End If
        Return -1
    End Function

    ' The classification the text part names (the selected one, or the one the text stands for), else the first one it starts. Only a look.
    Friend Function OpenHighlightItem(k_combo As KBotComboBox) As Integer
        If Not HighlightCurrentOnDropDown OrElse k_combo.Items.Count = 0 Then Return -1
        Dim k_selected As Integer = k_combo.SelectedIndex
        Dim k_text As String = k_combo.Text
        If k_selected >= 0 AndAlso String.Equals(k_combo.CaptionOf(k_combo.Items(k_selected)), k_text, StringComparison.CurrentCultureIgnoreCase) Then Return k_selected
        If k_text.Trim().Length = 0 Then Return -1
        Dim k_match As Integer = ResolveTypedText(k_combo, k_text)
        If k_match >= 0 Then Return k_match
        Dim k_found As ClasificatiiComboTree.SearchResult = ClasificatiiComboTree.Find(TypedItems(k_combo), k_text)
        Return If(k_found.Starts.Count > 0, k_found.Starts(0), -1)
    End Function

    ' The pale text of the empty box while the "no classification" row is chosen (Nothing = the host's own placeholder).
    Friend Function PlaceholderOverride(k_combo As KBotComboBox) As String
        If Not NoneAsPlaceholder OrElse String.IsNullOrEmpty(NoneText) Then Return Nothing
        Dim k_selected As ClasificatiiComboItem = TryCast(k_combo.SelectedItem, ClasificatiiComboItem)
        Return If(k_selected IsNot Nothing AndAlso k_selected.IsNone, NoneText, Nothing)
    End Function

    ' What an EMPTY text stands for when the field is committed: the "no classification" row (-1 = nothing).
    Friend Function EmptyTextItem(k_combo As KBotComboBox) As Integer
        If Not NoneAsPlaceholder OrElse String.IsNullOrEmpty(NoneText) Then Return -1
        For k_i As Integer = 0 To k_combo.Items.Count - 1
            Dim k_item As ClasificatiiComboItem = TryCast(k_combo.Items(k_i), ClasificatiiComboItem)
            If k_item IsNot Nothing AndAlso k_item.IsNone Then Return k_i
        Next
        Return -1
    End Function

    ' The whole list opens folded at StartCollapsedAt; a search result is always open.
    Friend Function ListFoldDepth(k_wholeList As Boolean) As Integer
        If Not k_wholeList OrElse _startCollapsedAt = ClasificatiiLevel.None Then Return Integer.MaxValue
        ' Level 1 (capitol) folds the headers of depth 0 and below, level 2 those of depth 1 and below, ...
        Return CInt(_startCollapsedAt) - 1
    End Function
End Class
