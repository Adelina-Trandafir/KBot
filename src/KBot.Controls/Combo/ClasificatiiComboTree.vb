Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq

''' <summary>
''' The pure part of <see cref="ClasificatiiCombo"/> (slice CC00-01): the rows of its list (the same tree as the "Clasificatii" window: capitol, subcapitol,
''' titlu, articol, alineat) and the search by code or name. No control, no state: it works on the items it is given.
''' </summary>
Friend NotInheritable Class ClasificatiiComboTree

    ''' <summary>Separates a code from its name in the captions.</summary>
    Public Const CodeNameSeparator As String = " - "

    ''' <summary>The depth of a classification row: it sits under four headers (capitol 0, subcapitol 1, titlu 2, articol 3).</summary>
    Public Const LeafDepth As Integer = 4

    Private Const LooseCompare As CompareOptions = CompareOptions.IgnoreCase Or CompareOptions.IgnoreNonSpace

    Private Sub New()
    End Sub

    ' ── Tree order ────────────────────────────────────────────────────────────────

    ''' <summary>The items in tree order: capitol, source, subcapitol, titlu, articol, alineat (each compared as text, like the window's tree).</summary>
    Public Shared Function Sorted(k_items As IEnumerable(Of ClasificatiiComboItem)) As List(Of ClasificatiiComboItem)
        ArgumentNullException.ThrowIfNull(k_items)
        Dim k_list As New List(Of ClasificatiiComboItem)(k_items)
        k_list.Sort(AddressOf CompareInTree)
        Return k_list
    End Function

    Private Shared Function CompareInTree(k_a As ClasificatiiComboItem, k_b As ClasificatiiComboItem) As Integer
        If k_a.IsNone <> k_b.IsNone Then Return If(k_a.IsNone, -1, 1)
        Dim k_result As Integer = String.CompareOrdinal(k_a.Capitol, k_b.Capitol)
        If k_result = 0 Then k_result = String.CompareOrdinal(k_a.Ss, k_b.Ss)
        If k_result = 0 Then k_result = String.CompareOrdinal(k_a.Subcapitol, k_b.Subcapitol)
        If k_result = 0 Then k_result = String.CompareOrdinal(TitleOf(k_a), TitleOf(k_b))
        If k_result = 0 Then k_result = String.CompareOrdinal(k_a.Articol, k_b.Articol)
        If k_result = 0 Then k_result = String.CompareOrdinal(k_a.Alineat, k_b.Alineat)
        Return k_result
    End Function

    ''' <summary>The title code: the first two digits of the articol, "10" for "10.01".</summary>
    Public Shared Function TitleOf(k_item As ClasificatiiComboItem) As String
        Return Left2(k_item.Articol)
    End Function

    Private Shared Function Left2(k_code As String) As String
        Dim k_text As String = If(k_code, String.Empty)
        Return If(k_text.Length >= 2, k_text.Substring(0, 2), k_text)
    End Function

    ' ── Rows ──────────────────────────────────────────────────────────────────────

    ''' <summary>
    ''' The rows of the items <paramref name="k_indexes"/> (positions in <paramref name="k_items"/>, which are in tree order): a header per capitol, subcapitol,
    ''' titlu and articol that is met, then the row of the classification. <paramref name="k_highlightRow"/> = the row of item <paramref name="k_highlightItem"/>,
    ''' or, when that is -1 and <paramref name="k_firstWhenNone"/>, the row of the FIRST index given (the best hit of a search); -1 otherwise.
    ''' </summary>
    Public Shared Function BuildRows(k_items As IList(Of ClasificatiiComboItem), k_names As ClasificatiiComboNames, k_preferredCaption As String, k_indexes As IList(Of Integer),
                                     k_highlightItem As Integer, k_firstWhenNone As Boolean, ByRef k_highlightRow As Integer) As List(Of KBotComboListRow)
        ArgumentNullException.ThrowIfNull(k_items)
        ArgumentNullException.ThrowIfNull(k_indexes)
        Dim k_names2 As ClasificatiiComboNames = If(k_names, New ClasificatiiComboNames())
        Dim k_rows As New List(Of KBotComboListRow)(k_indexes.Count * 2)
        k_highlightRow = -1
        Dim k_best As Integer = If(k_firstWhenNone AndAlso k_indexes.Count > 0, k_indexes(0), -1)
        Dim k_target As Integer = If(k_highlightItem >= 0, k_highlightItem, k_best)

        Dim k_ordered As New List(Of Integer)(k_indexes)
        k_ordered.Sort()
        ' The "no classification" row comes first, plain; then the group of the preferred ones (also listed in the tree below); then the tree.
        For Each k_i As Integer In k_ordered
            If Not k_items(k_i).IsNone Then Continue For
            If k_i = k_target AndAlso k_highlightRow < 0 Then k_highlightRow = k_rows.Count
            k_rows.Add(KBotComboListRow.NestedItem(k_i, k_items(k_i).Denumire, 0, Array.Empty(Of String)()))
        Next
        Const PreferredKey As String = "P|"
        Dim k_hasPreferred As Boolean = False
        For Each k_i As Integer In k_ordered
            Dim k_item As ClasificatiiComboItem = k_items(k_i)
            If k_item.IsNone OrElse Not k_item.Preferred Then Continue For
            If Not k_hasPreferred Then
                k_hasPreferred = True
                k_rows.Add(KBotComboListRow.NestedHeader(PreferredKey, If(String.IsNullOrWhiteSpace(k_preferredCaption), "Preferate", k_preferredCaption), 0, Array.Empty(Of String)()))
            End If
            If k_i = k_target AndAlso k_highlightRow < 0 Then k_highlightRow = k_rows.Count
            k_rows.Add(KBotComboListRow.NestedItem(k_i, FullCaption(k_item), 1, New String() {PreferredKey}))
        Next
        ' The tree is built in the order the items come (first appearance): for items in tree order that IS tree order; for items in the host's own order
        ' (KeepItemOrder) every branch sits where its first item is and every item keeps its place inside its article.
        Dim k_roots As New List(Of TreeNode)()
        Dim k_nodes As New Dictionary(Of String, TreeNode)(StringComparer.Ordinal)
        For Each k_i As Integer In k_ordered
            Dim k_item As ClasificatiiComboItem = k_items(k_i)
            If k_item.IsNone Then Continue For
            Dim k_keys As String() = KeysOf(k_item)
            Dim k_captions As String() = HeaderCaptions(k_item, k_names2)
            Dim k_parent As TreeNode = Nothing
            For k_level As Integer = 0 To 3
                Dim k_node As TreeNode = Nothing
                If Not k_nodes.TryGetValue(k_keys(k_level), k_node) Then
                    k_node = New TreeNode(k_keys(k_level), k_captions(k_level), k_level, k_keys.Take(k_level).ToArray())
                    k_nodes.Add(k_keys(k_level), k_node)
                    If k_parent Is Nothing Then k_roots.Add(k_node) Else k_parent.Children.Add(k_node)
                End If
                k_parent = k_node
            Next
            k_parent.Leaves.Add(k_i)
        Next
        For Each k_root As TreeNode In k_roots
            EmitNode(k_root, k_items, k_target, k_rows, k_highlightRow)
        Next
        Return k_rows
    End Function

    ' One header of the tree: its row, its branches, then its classifications.
    Private Shared Sub EmitNode(k_node As TreeNode, k_items As IList(Of ClasificatiiComboItem), k_target As Integer, k_rows As List(Of KBotComboListRow), ByRef k_highlightRow As Integer)
        k_rows.Add(KBotComboListRow.NestedHeader(k_node.Key, k_node.Caption, k_node.Depth, k_node.Ancestors))
        For Each k_child As TreeNode In k_node.Children
            EmitNode(k_child, k_items, k_target, k_rows, k_highlightRow)
        Next
        Dim k_path As New List(Of String)(k_node.Ancestors) From {k_node.Key}
        For Each k_i As Integer In k_node.Leaves
            If k_i = k_target AndAlso k_highlightRow < 0 Then k_highlightRow = k_rows.Count
            k_rows.Add(KBotComboListRow.NestedItem(k_i, LeafCaption(k_items(k_i)), LeafDepth, k_path))
        Next
    End Sub

    ' A header of the tree being built: its branches and, at the articol level, its classifications.
    Private NotInheritable Class TreeNode
        Public ReadOnly Key As String
        Public ReadOnly Caption As String
        Public ReadOnly Depth As Integer
        Public ReadOnly Ancestors As String()
        Public ReadOnly Children As New List(Of TreeNode)()
        Public ReadOnly Leaves As New List(Of Integer)()

        Public Sub New(k_key As String, k_caption As String, k_depth As Integer, k_ancestors As String())
            Key = k_key
            Caption = k_caption
            Depth = k_depth
            Ancestors = k_ancestors
        End Sub
    End Class

    ' The keys of the four headers above an item; a key holds every code above it, so two sources never share a header.
    Private Shared Function KeysOf(k_item As ClasificatiiComboItem) As String()
        Dim k_c As String = "C|" & k_item.Capitol & "|" & k_item.Ss
        Dim k_s As String = "S|" & k_item.Capitol & "|" & k_item.Ss & "|" & k_item.Subcapitol
        Dim k_t As String = "T|" & k_item.Capitol & "|" & k_item.Ss & "|" & k_item.Subcapitol & "|" & TitleOf(k_item)
        Dim k_a As String = "A|" & k_item.Capitol & "|" & k_item.Ss & "|" & k_item.Subcapitol & "|" & k_item.Articol
        Return New String() {k_c, k_s, k_t, k_a}
    End Function

    ' What each of the four headers shows: its code and its name, as in the tree of the window.
    Private Shared Function HeaderCaptions(k_item As ClasificatiiComboItem, k_names As ClasificatiiComboNames) As String()
        Dim k_chapterName As String = LookupName(k_names.Capitol, Left2(k_item.Capitol))
        Dim k_ssName As String = LookupName(k_names.Ss, k_item.Ss)
        Dim k_chapter As String = WithName(If(String.IsNullOrEmpty(k_item.Ss), k_item.Capitol, $"{k_item.Capitol} ({k_item.Ss})"), JoinNames(k_chapterName, k_ssName))
        Dim k_sub As String = WithName(k_item.Subcapitol, LookupName(k_names.Subcapitol, Left2(k_item.Capitol) & k_item.Subcapitol.Replace(".", String.Empty)))
        Dim k_title As String = WithName(TitleOf(k_item), LookupName(k_names.Titlu, TitleOf(k_item)))
        Dim k_article As String = WithName(k_item.Articol, LookupName(k_names.Articol, k_item.Articol))
        Return New String() {k_chapter, k_sub, k_title, k_article}
    End Function

    ''' <summary>The full code and the name: what a row shows outside the tree (the group of the preferred ones).</summary>
    Public Shared Function FullCaption(k_item As ClasificatiiComboItem) As String
        Return WithName(k_item.Clsf, k_item.Denumire)
    End Function

    ''' <summary>The row of a classification under its article: the article code, the alineat and the name, as in the window's tree.</summary>
    Public Shared Function LeafCaption(k_item As ClasificatiiComboItem) As String
        Return WithName(k_item.Articol & "." & k_item.Alineat, k_item.Denumire)
    End Function

    Private Shared Function WithName(k_code As String, k_name As String) As String
        Return If(String.IsNullOrWhiteSpace(k_name), k_code, k_code & CodeNameSeparator & k_name.Trim())
    End Function

    Private Shared Function JoinNames(k_first As String, k_second As String) As String
        If String.IsNullOrEmpty(k_first) Then Return k_second
        If String.IsNullOrEmpty(k_second) Then Return k_first
        Return k_first & CodeNameSeparator & k_second
    End Function

    Private Shared Function LookupName(k_names As Dictionary(Of String, String), k_key As String) As String
        Dim k_name As String = Nothing
        If k_names IsNot Nothing AndAlso k_names.TryGetValue(k_key, k_name) AndAlso Not String.IsNullOrWhiteSpace(k_name) Then Return k_name.Trim()
        Return String.Empty
    End Function

    ' ── Face text ─────────────────────────────────────────────────────────────────

    ''' <summary>What the face shows for an item in the given mode.</summary>
    Public Shared Function FaceText(k_item As ClasificatiiComboItem, k_mode As ClasificatiiDisplayMode) As String
        If k_item Is Nothing Then Return String.Empty
        If k_item.IsNone Then Return k_item.Denumire
        Select Case k_mode
            Case ClasificatiiDisplayMode.CodeOnly
                Return k_item.Clsf
            Case ClasificatiiDisplayMode.CodeAndName
                Return If(String.IsNullOrWhiteSpace(k_item.Denumire), k_item.Clsf, k_item.Clsf & CodeNameSeparator & k_item.Denumire.Trim())
            Case ClasificatiiDisplayMode.NameOnly
                Return If(String.IsNullOrWhiteSpace(k_item.Denumire), k_item.Clsf, k_item.Denumire.Trim())
            Case Else
                Throw New ArgumentOutOfRangeException(NameOf(k_mode), k_mode, "Unknown display mode.")
        End Select
    End Function

    ' ── Search ────────────────────────────────────────────────────────────────────

    ''' <summary>The result of a search: <see cref="Starts"/> = the items whose code or name STARTS with the text (best first); <see cref="All"/> = those and the ones that only contain it.</summary>
    Public NotInheritable Class SearchResult
        Public ReadOnly Property Starts As List(Of Integer)
        Public ReadOnly Property All As List(Of Integer)

        Public Sub New(k_starts As List(Of Integer), k_all As List(Of Integer))
            Starts = k_starts
            All = k_all
        End Sub
    End Class

    ''' <summary>
    ''' Finds the items by code or by name. Order: code starts with the text, then name starts with it, then code or name contains it; each group in tree order.
    ''' A text made of digits, dots and spaces only is compared with the code's DIGITS, so "650402" finds "65.04.02..." the same as "65.04.02".
    ''' Case and diacritics are ignored.
    ''' </summary>
    Public Shared Function Find(k_items As IList(Of ClasificatiiComboItem), k_typed As String) As SearchResult
        ArgumentNullException.ThrowIfNull(k_items)
        Dim k_codeStarts As New List(Of Integer)()
        Dim k_nameStarts As New List(Of Integer)()
        Dim k_contains As New List(Of Integer)()
        Dim k_text As String = If(k_typed, String.Empty).Trim()
        If k_text.Length = 0 Then Return New SearchResult(New List(Of Integer)(), New List(Of Integer)())

        Dim k_numeric As Boolean = IsNumericText(k_text)
        Dim k_digits As String = DigitsOf(k_text)
        Dim k_ci As CompareInfo = CultureInfo.CurrentCulture.CompareInfo
        For k_i As Integer = 0 To k_items.Count - 1
            Dim k_item As ClasificatiiComboItem = k_items(k_i)
            If k_item.IsNone Then Continue For
            Dim k_code As String = k_item.Clsf
            Dim k_name As String = If(k_item.Denumire, String.Empty)
            Dim k_codeStart As Boolean
            Dim k_codeHas As Boolean
            If k_numeric AndAlso k_digits.Length > 0 Then
                Dim k_codeDigits As String = DigitsOf(k_code)
                k_codeStart = k_codeDigits.StartsWith(k_digits, StringComparison.Ordinal)
                k_codeHas = k_codeDigits.Contains(k_digits, StringComparison.Ordinal)
            Else
                k_codeStart = k_ci.IsPrefix(k_code, k_text, LooseCompare)
                k_codeHas = k_ci.IndexOf(k_code, k_text, LooseCompare) >= 0
            End If
            If k_codeStart Then
                k_codeStarts.Add(k_i)
            ElseIf k_ci.IsPrefix(k_name, k_text, LooseCompare) Then
                k_nameStarts.Add(k_i)
            ElseIf k_codeHas OrElse k_ci.IndexOf(k_name, k_text, LooseCompare) >= 0 Then
                k_contains.Add(k_i)
            End If
        Next
        Dim k_starts As New List(Of Integer)(k_codeStarts)
        k_starts.AddRange(k_nameStarts)
        Dim k_all As New List(Of Integer)(k_starts)
        k_all.AddRange(k_contains)
        Return New SearchResult(k_starts, k_all)
    End Function

    ''' <summary>The one item the text names exactly: its full code (dots and spaces ignored) or its name; -1 when none or more than one does.</summary>
    Public Shared Function FindExact(k_items As IList(Of ClasificatiiComboItem), k_typed As String) As Integer
        ArgumentNullException.ThrowIfNull(k_items)
        Dim k_text As String = If(k_typed, String.Empty).Trim()
        If k_text.Length = 0 Then Return -1
        Dim k_found As Integer = -1
        If IsNumericText(k_text) Then
            Dim k_digits As String = DigitsOf(k_text)
            For k_i As Integer = 0 To k_items.Count - 1
                If k_items(k_i).IsNone OrElse Not String.Equals(DigitsOf(k_items(k_i).Clsf), k_digits, StringComparison.Ordinal) Then Continue For
                If k_found >= 0 Then Return -1
                k_found = k_i
            Next
            If k_found >= 0 Then Return k_found
        End If
        Dim k_ci As CompareInfo = CultureInfo.CurrentCulture.CompareInfo
        For k_i As Integer = 0 To k_items.Count - 1
            If k_items(k_i).IsNone OrElse k_ci.Compare(If(k_items(k_i).Denumire, String.Empty).Trim(), k_text, LooseCompare) <> 0 Then Continue For
            If k_found >= 0 Then Return -1
            k_found = k_i
        Next
        Return k_found
    End Function

    ' Digits, dots and spaces only: the operator is typing a code.
    Private Shared Function IsNumericText(k_text As String) As Boolean
        For Each k_c As Char In k_text
            If Not (Char.IsDigit(k_c) OrElse k_c = "."c OrElse k_c = " "c) Then Return False
        Next
        Return True
    End Function

    Private Shared Function DigitsOf(k_text As String) As String
        Dim k_sb As New System.Text.StringBuilder(If(k_text, String.Empty).Length)
        For Each k_c As Char In If(k_text, String.Empty)
            If Char.IsDigit(k_c) Then k_sb.Append(k_c)
        Next
        Return k_sb.ToString()
    End Function
End Class
