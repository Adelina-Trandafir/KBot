Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' SORTING FROM THE HEADER (slice DGV0-13): a click on a column header sorts the grid by it, and a sorted column shows a picture.
'''
''' <para><b>Click</b> on a header: this column ascending → click again: descending → click again: the sort is gone. A click on a
''' column while the sort has other columns starts over with this one alone, ascending.</para>
'''
''' <para><b>Shift+click</b> adds the column to the sort order (it ends up the last, i.e. the least important key); Shift+click again
''' keeps it but flips its direction (its place stays); a third Shift+click takes it out of the sort order.</para>
'''
''' <para>A GROUPED column has no «no sort» state (its groups must stay together): a click only flips the direction of its group level.
''' Columns of type Button / ProgressBar, and columns with <see cref="KBotDataColumn.AllowSort"/> off, do not sort.</para>
'''
''' <para><b>The picture</b> (<see cref="SortIconStyle"/>: letters or bars, ascending or descending) is drawn at the far left of the cell, before the title
''' of the sorted column, when it fits whole; see <c>ComputeHeaderCellLayout</c>. It is the picture for the direction of THAT column; the
''' order of the columns in a multi-column sort is the order they were added in.</para>
''' </summary>
Partial Class KBotDataView

    ' The header images, loaded once (every read of My.Resources makes a new bitmap).
    Private Shared ReadOnly LettersAscImage As Image = My.Resources.Resources.header_sort_letters_asc
    Private Shared ReadOnly LettersDescImage As Image = My.Resources.Resources.header_sort_letters_desc
    Private Shared ReadOnly BarsAscImage As Image = My.Resources.Resources.header_sort_bars_asc
    Private Shared ReadOnly BarsDescImage As Image = My.Resources.Resources.header_sort_bars_desc

    Private _sortIconStyle As KBotSortIconStyle = KBotSortIconStyle.LetterSortIcons

    ' The column a left press armed for sorting (by KEY); Nothing = the press was not a plain press on a sortable header cell
    ' (an icon, an edge to drag, a group cell, the body...), so the release sorts nothing.
    Private _headerSortArmedKey As String = Nothing

    ''' <summary>
    ''' Slice DGV0-13: which pictures a sorted column shows in its header — <see cref="KBotSortIconStyle.LetterSortIcons"/> (default) or
    ''' <see cref="KBotSortIconStyle.BarSortIcons"/>. Same on every column of the grid.
    ''' </summary>
    <Category("K-BOT: Filtrare")>
    <Description("Pictograma de sortare din antetul unei coloane sortate: LetterSortIcons = litere A-Z, BarSortIcons = bare.")>
    <DefaultValue(KBotSortIconStyle.LetterSortIcons)>
    Public Property SortIconStyle As KBotSortIconStyle
        Get
            Return _sortIconStyle
        End Get
        Set(value As KBotSortIconStyle)
            If Not [Enum].IsDefined(GetType(KBotSortIconStyle), value) Then
                Throw New ArgumentException("Unknown SortIconStyle: " & value.ToString(), NameOf(value))
            End If
            If _sortIconStyle = value Then Return
            _sortIconStyle = value
            Invalidate()
        End Set
    End Property

    Private Shared ReadOnly DefaultSortIconSize As New Size(14, 14)

    ' Size of the sort picture for the whole grid, in LOGICAL px (96 dpi); scaled at use, like FilterIconSize.
    Private _sortIconSize As Size = DefaultSortIconSize

    ''' <summary>
    ''' Slice DGV0-13: size (px at 96 dpi) of the sort picture in the header of a sorted column, same on every column. Default 14×14.
    ''' The value stays logical (it is what the designer writes); it is scaled to the screen when drawn.
    ''' </summary>
    <Category("K-BOT: Filtrare")>
    <Description("Marimea (px @96dpi) a pictogramei de sortare din antetul unei coloane sortate. Implicit 14x14.")>
    Public Property SortIconSize As Size
        Get
            Return _sortIconSize
        End Get
        Set(value As Size)
            Dim k_new As New Size(Math.Max(1, value.Width), Math.Max(1, value.Height))
            If _sortIconSize = k_new Then Return
            _sortIconSize = k_new
            OnColumnIconsChanged()      ' the picture changes the room a sorted column needs, so everything is measured again
        End Set
    End Property

    ' Size cannot carry <DefaultValue>: without this pair the designer would write 14x14 into every host form.
    Private Function ShouldSerializeSortIconSize() As Boolean
        Return _sortIconSize <> DefaultSortIconSize
    End Function

    Private Sub ResetSortIconSize()
        SortIconSize = DefaultSortIconSize
    End Sub

    ''' <summary>The picture for a sort direction in the current <see cref="SortIconStyle"/>; Nothing for None.</summary>
    Private Function SortIconFor(k_direction As KBotSortDirection) As Image
        Select Case k_direction
            Case KBotSortDirection.Ascending
                Return If(_sortIconStyle = KBotSortIconStyle.BarSortIcons, BarsAscImage, LettersAscImage)
            Case KBotSortDirection.Descending
                Return If(_sortIconStyle = KBotSortIconStyle.BarSortIcons, BarsDescImage, LettersDescImage)
            Case Else
                Return Nothing
        End Select
    End Function

    ''' <summary>
    ''' The size of the sort picture on a column: empty while the column is not sorted, else <see cref="SortIconSize"/>
    ''' (scaled to the screen). Covered by the boundary of OnPaint / the layout pass.
    ''' </summary>
    Friend Function SortIconSizeFor(k_col As KBotDataColumn) As Size
        If k_col Is Nothing OrElse SortDirectionOfColumn(k_col.Key) = KBotSortDirection.None Then Return Size.Empty
        Return New Size(ScaleDpi(_sortIconSize.Width), ScaleDpi(_sortIconSize.Height))
    End Function

    ' A click on this column's header may sort (Button / ProgressBar hold nothing to sort; AllowSort is the host's switch).
    Private Shared Function IsHeaderSortable(k_col As KBotDataColumn) As Boolean
        Return k_col IsNot Nothing AndAlso k_col.AllowSort AndAlso
               k_col.ColumnType <> KBotColumnType.Button AndAlso k_col.ColumnType <> KBotColumnType.ProgressBar
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' CLICK (called from .Input: OnMouseDown arms, OnMouseUp finishes)
    ' ══════════════════════════════════════════════════════════════════════════

    ' The header cell under the mouse is one that sorts on click (and the mouse is not dragging an edge): it gets the hover colour.
    Private Function IsHeaderCellHot(k_col As KBotDataColumn) As Boolean
        If _hotHeaderCellKey Is Nothing OrElse _resizingColumn IsNot Nothing OrElse Not IsHeaderSortable(k_col) Then Return False
        If KBotDesignTime.IsDesignTime(Me) Then Return False
        Return String.Equals(_hotHeaderCellKey, k_col.Key, StringComparison.Ordinal)
    End Function

    ' The hover wash is a role colour of the theme (the accent, see ApplyTheme in KBotDataView.Theming.vb): it follows every scheme and
    ' every theme change, nothing is pinned here.
    Private Function HeaderCellHoverColor() As Color
        Return _cHeaderHover
    End Function

    ' A left press that reached the header cell body (icons, edges to drag and group cells were handled before this) arms the sort.
    Friend Sub ArmHeaderSort(k_pt As Point)
        _headerSortArmedKey = Nothing
        If Not _showHeader OrElse k_pt.Y < 0 OrElse k_pt.Y >= HeaderBandHeight() Then Return
        If IsOnHeaderGroupCell(k_pt) Then Return
        Dim k_col As KBotDataColumn = ColumnAtX(k_pt.X)
        If Not IsHeaderSortable(k_col) Then Return
        _headerSortArmedKey = k_col.Key
    End Sub

    ' The release over the same header cell sorts. The press and the release must be on the SAME column: a drag that ends elsewhere is not a click.
    Friend Sub FinishHeaderSort(k_col As KBotDataColumn)
        Dim k_armed As String = _headerSortArmedKey
        _headerSortArmedKey = Nothing
        If k_armed Is Nothing OrElse k_col Is Nothing OrElse Not String.Equals(k_armed, k_col.Key, StringComparison.Ordinal) Then Return
        ' In the designer the header shows, but does not sort: the rows there are the design-time sample.
        If KBotDesignTime.IsDesignTime(Me) Then Return
        ToggleColumnSort(k_col.Key, (ModifierKeys And Keys.Shift) = Keys.Shift)
    End Sub

    ''' <summary>
    ''' Slice DGV0-13: what a click on a header does — public, so a host can bind the same command to a key or a menu.
    ''' <paramref name="k_extend"/> = Shift+click (add to the sort order, flip, remove); otherwise a plain click (this column alone,
    ''' flip, remove). Unknown key, or a column that does not sort (<see cref="KBotDataColumn.AllowSort"/>, Button, ProgressBar) =>
    ''' <see cref="ArgumentException"/>.
    ''' </summary>
    Public Sub ToggleColumnSort(k_colKey As String, k_extend As Boolean)
        Try
            Dim k_col As KBotDataColumn = Column(k_colKey)      ' unknown key => ArgumentException
            If Not IsHeaderSortable(k_col) Then
                Throw New ArgumentException($"Column '{k_colKey}' does not sort (AllowSort off, or a Button / ProgressBar column).", NameOf(k_colKey))
            End If

            ' A grouped column: its groups must stay together, so only the direction of its level flips.
            Dim k_level As KBotGroupLevel = GroupLevelFor(k_colKey)
            If k_level IsNot Nothing Then
                ApplySort(k_colKey, If(k_level.SortDirection = KBotSortDirection.Ascending, KBotSortDirection.Descending, KBotSortDirection.Ascending))
                Return
            End If

            Dim k_current As KBotSortDirection = RowSortDirectionOf(k_colKey)
            Dim k_next As KBotSortDirection
            Select Case k_current
                Case KBotSortDirection.None
                    k_next = KBotSortDirection.Ascending
                Case KBotSortDirection.Ascending
                    k_next = KBotSortDirection.Descending
                Case Else
                    k_next = KBotSortDirection.None
            End Select

            Dim k_order As New List(Of KBotSortColumn)()
            If k_extend Then
                ' Shift+click: the other columns stay; this one is added at the end / flipped in its place / taken out.
                For Each k_sc As KBotSortColumn In _sortColumns
                    If String.Equals(k_sc.ColumnKey, k_colKey, StringComparison.Ordinal) Then
                        If k_next <> KBotSortDirection.None Then k_order.Add(New KBotSortColumn(k_colKey, k_next))
                    Else
                        k_order.Add(k_sc)
                    End If
                Next
                If k_current = KBotSortDirection.None Then k_order.Add(New KBotSortColumn(k_colKey, k_next))
            ElseIf k_current <> KBotSortDirection.None AndAlso _sortColumns.Count = 1 Then
                ' Plain click on the only sorted column: ascending → descending → none.
                If k_next <> KBotSortDirection.None Then k_order.Add(New KBotSortColumn(k_colKey, k_next))
            Else
                ' Plain click on any other column (or on one of several): the sort starts over with this column alone.
                k_order.Add(New KBotSortColumn(k_colKey, KBotSortDirection.Ascending))
            End If
            ApplySortColumns(k_order)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.ToggleColumnSort", ex)
            Throw
        End Try
    End Sub

End Class
