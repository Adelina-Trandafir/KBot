Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' English (slice 0013): column auto-sizing for <see cref="KBotDataView"/>. Two grid-wide
''' knobs run as one pass inside <c>UpdateLayout</c>, before the offsets and scrollbars are
''' recomputed:
'''
'''  1. <see cref="AutoSizeColumnsMode"/> — measure each visible column to its content
'''     (header vs a bounded sample of cells) and clamp to [MinWidth, MaxWidth].
'''  2. <see cref="ColumnFillMode"/> — then spend the leftover space (or absorb the overflow)
'''     so the fill modes never leave an empty strip nor a scrollbar (except the honest
'''     sum(MinWidth) &gt; available fallback). Absorbing the overflow is the half that
'''     <see cref="ShrinkColumnsToFit"/> can switch off: cu ea stinsă, coloanele își păstrează
'''     lățimile și apare bara orizontală.
'''
'''  Between the two, the pass also spends leftover on the columns that asked to be shown only
'''  when there is room (<see cref="KBotColumnVisibility.WhenRoom"/>, gated by
'''  <see cref="ShowColumnsWhenRoom"/>) — they come BEFORE the fill column, so the fill column
'''  gets what they leave, not the other way round.
'''
'''  English (slice 0028-04): knob 1 is no longer grid-wide only. Every column carries its own
'''  <see cref="KBotDataColumn.AutoSizeMode"/> and IT TAKES PRECEDENCE over the grid's — the grid
'''  setting is what a column falls back on, not what it obeys. The default column value is
'''  <see cref="KBotAutoSizeMode.Inherit"/> ("no opinion"), so a grid nobody has touched behaves
'''  exactly as it did before. Two consequences worth naming, both deliberate:
'''
'''  • the pass now runs even when the GRID says <c>None</c>, as long as one column asks for
'''    <c>ToContent</c> — otherwise the per-column knob would be a no-op in the one arrangement
'''    (measure just this column, leave the others alone) it exists for;
'''  • precedence covers MEASURING only. Knob 2 (fill / shrink) still spreads across every visible
'''    column, including a column pinned at <c>None</c> — same rule as a column the operator has
'''    drag-resized (<c>UserSized</c>), which ToContent skips but fill still moves. A column that
'''    must not move at all is pinned with <c>MinWidth = MaxWidth</c>, which the clamp enforces.
'''
'''  The vertical scrollbar's visibility depends only on row count and body height, never on
'''  column widths, so it is decided first and there is no circular dependency. A re-entrancy
'''  guard (<c>_inAutoLayout</c>) makes doubly sure a pass can never trigger itself.
'''
'''  Measuring never raises <c>CellFormatting</c> (it would be expensive and re-entrant): a
'''  handler that widens the displayed text past the measured width will ellipsize. Cells are
'''  sampled (<see cref="AutoSizeSampleRows"/>, default 200) to keep the pass O(sample), not
'''  O(rows) — a wider value further down the grid ellipsizes; set 0 on small grids for exact.
''' </summary>
Partial Class KBotDataView

    ' ── State (grid-wide) ────────────────────────────────────────────────────────
    Private _autoSizeMode As KBotAutoSizeMode = KBotAutoSizeMode.ToContent
    Private _fillMode As KBotFillMode = KBotFillMode.None
    Private _autoSizeSampleRows As Integer = 200
    Private _shrinkColumnsToFit As Boolean = True
    Private _fillColumnKey As String = String.Empty
    Private _showColumnsWhenRoom As Boolean = True

    ' Re-entrancy guard: the pass mutates column widths, so it must never re-enter itself.
    Private _inAutoLayout As Boolean = False

    ' ── Public properties ────────────────────────────────────────────────────────

    ''' <summary>
    ''' English (slice 0013): how columns are measured. Default <c>ToContent</c>.
    '''
    ''' English (slice 0028-04): this is the FALLBACK now — it decides only for the columns whose
    ''' own <see cref="KBotDataColumn.AutoSizeMode"/> is <c>Inherit</c>.
    ''' <see cref="KBotAutoSizeMode.Inherit"/> itself is rejected here: there is nothing above the
    ''' grid to inherit from, so accepting it would silently have to mean something else.
    ''' </summary>
    <Category("K-BOT")>
    <Description("Cum se măsoară coloanele: None (lățimi fixe) sau ToContent (după conținut).")>
    <DefaultValue(KBotAutoSizeMode.ToContent)>
    Public Property AutoSizeColumnsMode As KBotAutoSizeMode
        Get
            Return _autoSizeMode
        End Get
        Set(value As KBotAutoSizeMode)
            If value = KBotAutoSizeMode.Inherit Then
                Throw New ArgumentException(
                    "«Inherit» e doar pentru coloane (nu există nimic deasupra grilei de moștenit).", NameOf(value))
            End If
            If Not [Enum].IsDefined(GetType(KBotAutoSizeMode), value) Then
                Throw New ArgumentException($"Mod de auto-dimensionare necunoscut: «{value}».", NameOf(value))
            End If
            _autoSizeMode = value
            LayoutChanged()
        End Set
    End Property

    ''' <summary>English (slice 0013): how leftover/overflow space is spent. Default <c>None</c>.</summary>
    <Category("K-BOT")>
    <Description("Cum se cheltuie spațiul rămas: None, FirstColumn, LastColumn, Proportional sau SpecificColumn (coloana din FillColumnKey).")>
    <DefaultValue(KBotFillMode.None)>
    Public Property ColumnFillMode As KBotFillMode
        Get
            Return _fillMode
        End Get
        Set(value As KBotFillMode)
            If Not [Enum].IsDefined(GetType(KBotFillMode), value) Then
                Throw New ArgumentException($"Mod de umplere necunoscut: «{value}».", NameOf(value))
            End If
            _fillMode = value
            LayoutChanged()
        End Set
    End Property

    ''' <summary>
    ''' Coloana care absoarbe spațiul rămas când <see cref="ColumnFillMode"/> e
    ''' <see cref="KBotFillMode.SpecificColumn"/> — cheia ei (<see cref="KBotDataColumn.Key"/>),
    ''' nu poziția: o coloană mutată sau ascunsă între timp nu trebuie să întindă altă coloană
    ''' decât cea aleasă.
    '''
    ''' <para>Se citește DOAR în modul <c>SpecificColumn</c>; în rest e metadata inertă, ca să
    ''' poată fi scrisă în designer înainte de a comuta modul. O cheie necunoscută e o greșeală de
    ''' model, deci se reclamă zgomotos la <c>EndInit</c> (ca la nivelurile de grupare), nu dintr-o
    ''' trecere de layout: coloana ascunsă în momentul întinderii nu e o greșeală, e o stare, și
    ''' atunci pur și simplu nu se întinde nimic.</para>
    ''' </summary>
    <Category("K-BOT")>
    <Description("Cheia coloanei care absoarbe spațiul rămas când ColumnFillMode = SpecificColumn.")>
    <DefaultValue("")>
    Public Property FillColumnKey As String
        Get
            Return _fillColumnKey
        End Get
        Set(value As String)
            Dim nou As String = If(value, String.Empty)
            If String.Equals(_fillColumnKey, nou, StringComparison.Ordinal) Then Return
            _fillColumnKey = nou
            LayoutChanged()
        End Set
    End Property

    ''' <summary>
    ''' Verificarea zgomotoasă de la <c>EndInit</c>: în modul <c>SpecificColumn</c>, o cheie goală
    ''' sau necunoscută înseamnă un mod de umplere care n-are ce umple.
    ''' </summary>
    Friend Sub ValidateFillColumn()
        If _fillMode <> KBotFillMode.SpecificColumn Then Return
        If String.IsNullOrEmpty(_fillColumnKey) Then
            Throw New ArgumentException(
                "«ColumnFillMode = SpecificColumn» cere o coloană: FillColumnKey e gol.", NameOf(FillColumnKey))
        End If
        If Not _columnIndex.ContainsKey(_fillColumnKey) Then
            Throw New ArgumentException(
                $"FillColumnKey arată către o coloană inexistentă: '{_fillColumnKey}'.", NameOf(FillColumnKey))
        End If
    End Sub

    ''' <summary>
    ''' Când coloanele nu încap în lățimea grilei, li se ia din lățime ca să încapă (implicit
    ''' <c>True</c>), sau se lasă așa cum au fost calculate și apare bara orizontală?
    '''
    ''' <para><c>False</c> înseamnă: fiecare coloană rămâne cu lățimea ei — cea cerută de apelant
    ''' sau cea măsurată la conținut — chiar dacă suma lor depășește fereastra. Bara de derulare
    ''' e atunci răspunsul corect, nu o scăpare: o coloană strâmtată până la podea își taie
    ''' valorile cu elipsă, iar într-o listă de sume o cifră lipsă e mai rea decât o bară.
    ''' Trecerea de UMPLERE (<see cref="ColumnFillMode"/>) nu e atinsă: spațiul rămas se cheltuie
    ''' mai departe la fel — se stinge doar strâmtarea, adică jumătatea cealaltă.</para>
    ''' </summary>
    <Category("K-BOT")>
    <Description("La depășire, coloanele se strâmtează ca să încapă (True) sau își păstrează lățimile și apare bara orizontală (False).")>
    <DefaultValue(True)>
    Public Property ShrinkColumnsToFit As Boolean
        Get
            Return _shrinkColumnsToFit
        End Get
        Set(value As Boolean)
            If _shrinkColumnsToFit = value Then Return
            _shrinkColumnsToFit = value
            LayoutChanged()
        End Set
    End Property

    ''' <summary>
    ''' The grid-wide switch for the columns that say <see cref="KBotColumnVisibility.WhenRoom"/>:
    ''' with it on (default) the layout pass shows them whenever the visible columns leave enough
    ''' room — at least the column's <c>MinWidth</c> — and hides them again when the room goes;
    ''' with it off they simply stay hidden, as if they said <c>Hidden</c>.
    '''
    ''' <para><b>Order of precedence.</b> Revealed columns are served FIRST, in column order, at
    ''' their measured or authored width when it fits and at whatever is left (never under
    ''' <c>MinWidth</c>) when it does not; only the room still left afterwards goes to the fill
    ''' column of <see cref="ColumnFillMode"/>. Otherwise a fill column would swallow the whole
    ''' leftover and no column could ever be revealed. A grid with no fill mode gains the same
    ''' behaviour on its own: the leftover strip is spent on the hidden columns instead of staying
    ''' empty.</para>
    ''' </summary>
    <Category("K-BOT")>
    <Description("Coloanele cu Visible = WhenRoom apar când coloanele vizibile lasă loc cel puțin pentru MinWidth-ul lor (True) sau rămân ascunse (False).")>
    <DefaultValue(True)>
    Public Property ShowColumnsWhenRoom As Boolean
        Get
            Return _showColumnsWhenRoom
        End Get
        Set(value As Boolean)
            If _showColumnsWhenRoom = value Then Return
            _showColumnsWhenRoom = value
            LayoutChanged()
        End Set
    End Property

    ''' <summary>
    ''' English (slice 0013): how many rows (from the top) are measured when sizing to content.
    ''' Default 200; 0 measures every row. Clamped to be non-negative.
    ''' </summary>
    <Category("K-BOT")>
    <Description("Câte rânduri (de sus) se măsoară la dimensionarea după conținut. 0 = toate.")>
    <DefaultValue(200)>
    Public Property AutoSizeSampleRows As Integer
        Get
            Return _autoSizeSampleRows
        End Get
        Set(value As Integer)
            _autoSizeSampleRows = Math.Max(0, value)
            LayoutChanged()
        End Set
    End Property

    ' ── Public methods ───────────────────────────────────────────────────────────

    ''' <summary>English (slice 0013): force a full auto-size pass on demand.</summary>
    Public Sub AutoSizeColumns()
        Try
            LayoutChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.AutoSizeColumns", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' English (slice 0013): clear every column's <c>UserSized</c> flag (undo the operator's
    ''' manual drags) and force a fresh auto-size pass.
    ''' </summary>
    Public Sub ResetColumnSizing()
        Try
            For Each c In _columns
                c.UserSized = False
            Next
            LayoutChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.ResetColumnSizing", ex)
            Throw
        End Try
    End Sub

    ' ── The pass ─────────────────────────────────────────────────────────────────

    ''' <summary>
    ''' English (slice 0013): measure (ToContent) then fill/shrink. Called from
    ''' <c>UpdateLayout</c>, ahead of <c>RecalcColumnLayout</c>/<c>UpdateScrollBars</c>.
    ''' Layout/measure boundary: log and swallow — a measurement glitch must not blow up
    ''' column setup; the widths simply stay as they were.
    ''' </summary>
    Private Sub PerformAutoSize()
        If _inAutoLayout Then Return
        If _updateDepth > 0 Then Return                 ' deferred until EndUpdate

        For Each c In _columns
            c.PreviewWidthPx = 0                          ' slice DGV0-05: only the pass below sets it again
        Next

        ' Slice AV02-05: a grid with percent columns has its own pass; that one also runs during a drag, and (slice DGV0-05)
        ' in the designer, where it only previews and leaves the authored widths alone.
        If UsesPercentWidths() Then
            PerformPercentLayout()
            Return
        End If

        ' English (slice 0028-05): the pass NEVER runs inside the Visual Studio designer. It
        ' writes `Width`, and the designer serializes whatever it finds afterwards — so a measured
        ' or stretched width lands in `.Designer.vb` as if the operator had typed it, and then
        ' outlives the layout that produced it. That is exactly how `IstoricView` ended up with
        ' `KBotDataColumn1.Width = 747`: the four widths summed to the design surface's own width,
        ' which no human types. It is the same trap the house rule describes for
        ' `ShouldSerialize*`, one level down — here the value is not a property default but the
        ' output of a layout pass, and a layout pass has no business authoring the form.
        ' The designer therefore shows the widths as AUTHORED; fill and measuring happen live.
        If KBotDesignTime.IsDesignTime(Me) Then Return

        ' Slice DGV0-04: with shrinking on, the whole pass is suspended while a column edge is being dragged. Run on every mouse
        ' move it shrank the dragged column together with the others, so the edge did not follow the mouse. Skipping only the
        ' shrink step would not do: the pass starts by putting the authored widths back, and the other columns would jump.
        ' EndColumnResize runs the pass again once the drag is over.
        If _shrinkColumnsToFit AndAlso _resizingColumn IsNot Nothing Then Return

        Dim anyAutoHide As Boolean = AnyColumnCanAutoHide()
        Dim anyWhenRoom As Boolean = AnyColumnShowsWhenRoom()

        ' Manual-only (Case 3) AND nothing to auto-hide or reveal: keep the caller's widths/visibility.
        ' English (slice 0028-04): «manual-only» is now decided per column — a grid set to None
        ' still runs the pass when a single column asks for ToContent on its own.
        If _fillMode = KBotFillMode.None AndAlso Not anyAutoHide AndAlso Not anyWhenRoom AndAlso
           Not AnyColumnSizesToContent() Then Return

        _inAutoLayout = True
        Try
            ' Step 0 — reset the auto-hidden / auto-shown state so a widened grid re-shows columns
            ' that now fit (and a narrowed one drops the ones it revealed), and put every width back
            ' to what the CALLER asked for. English (slice 0028-05): without that second reset the
            ' pass compounds its own output — a grid that was briefly narrow shrank a column to its
            ' floor, and widening the window afterwards could only ever grow the fill target, so the
            ' caller's 200px column stayed at 65px for the rest of the session. A pass must be a
            ' function of (authored widths, available space), nothing else.
            ClearAutoHiddenState()
            RestoreAuthoredWidths()

            Dim vis As List(Of KBotDataColumn) = VisibleColumns()
            If vis.Count = 0 AndAlso Not anyWhenRoom Then Return

            ' Step 1 — size to content (skipping columns the operator has dragged). The mode is
            ' asked PER COLUMN: the column's own knob wins, the grid's answers for Inherit.
            For Each c In vis
                If c.UserSized Then Continue For
                If EffectiveAutoSizeMode(c) <> KBotAutoSizeMode.ToContent Then Continue For
                c.SetLayoutWidthAtLeast(MeasureColumnToContent(c))   ' clamps to [Min, Max]
            Next

            ' Step 1b — reveal the WhenRoom columns the leftover can pay for. They are served BEFORE
            ' the fill column (step 3): what they take is what the fill column does not get.
            If anyWhenRoom Then
                PerformRevealWhenRoom(vis)                ' may set AutoShown on some columns
                vis = VisibleColumns()                    ' recompute after revealing
                If vis.Count = 0 Then Return
            End If

            ' Step 2 — auto-hide overflowing columns to avoid the horizontal scrollbar. Once
            ' auto-hide is engaged, unresolved overflow shows the scrollbar (it does NOT shrink):
            ' hiding a column is the caller's chosen response, not squeezing the survivors.
            Dim autoHideEngaged As Boolean = False
            If anyAutoHide Then
                PerformAutoHide(vis)                      ' may set AutoHidden on some columns
                vis = VisibleColumns()                    ' recompute after hiding
                If vis.Count = 0 Then Return
                autoHideEngaged = True
            End If

            ' Step 3 — spend the leftover (fill the gap a hidden column left), or absorb overflow.
            If _fillMode <> KBotFillMode.None Then DistributeOrShrink(vis, suppressShrink:=autoHideEngaged)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.PerformAutoSize", ex)
        Finally
            _inAutoLayout = False
        End Try
    End Sub

    ' ── Per-column precedence (slice 0028-04) ────────────────────────────────────

    ''' <summary>
    ''' English (slice 0028-04): the mode that actually applies to one column — its own, unless it
    ''' says <c>Inherit</c>, in which case the grid-wide setting answers. This is THE place the
    ''' precedence lives; nothing else may read <c>_autoSizeMode</c> to decide a column's fate.
    ''' </summary>
    Friend Function EffectiveAutoSizeMode(col As KBotDataColumn) As KBotAutoSizeMode
        If col Is Nothing Then Return _autoSizeMode
        If col.AutoSizeMode = KBotAutoSizeMode.Inherit Then Return _autoSizeMode
        Return col.AutoSizeMode
    End Function

    ' Does anything at all want measuring? Gates the pass together with fill / auto-hide. Hidden
    ' columns do not count: they take no space, so measuring them would change nothing on screen.
    Private Function AnyColumnSizesToContent() As Boolean
        For Each c In _columns
            If c.Visible <> KBotColumnVisibility.Visible Then Continue For
            If c.UserSized Then Continue For              ' a dragged column is skipped anyway
            If EffectiveAutoSizeMode(c) = KBotAutoSizeMode.ToContent Then Return True
        Next
        Return False
    End Function

    ' ── Reveal when there is room (Visible = WhenRoom) ────────────────────────────

    ' Any WhenRoom column, with the grid switch on? Gates the whole pass, like auto-hide does.
    Private Function AnyColumnShowsWhenRoom() As Boolean
        If Not _showColumnsWhenRoom Then Return False
        For Each c In _columns
            If c.Visible = KBotColumnVisibility.WhenRoom Then Return True
        Next
        Return False
    End Function

    ''' <summary>
    ''' Show the <c>WhenRoom</c> columns the leftover can pay for, in column order. Each one is
    ''' measured like a visible column (ToContent when its mode says so, otherwise its authored
    ''' width) and then asks for that much; if the leftover is short of it but still covers the
    ''' column's floor, the column is shown at the leftover (the floor is the operator's own
    ''' «still readable» line, so a column at it is not a defect); below the floor it stays hidden
    ''' and so does every later one that needs more than what is left. What the revealed columns
    ''' take is gone for the fill column, by design — see <see cref="ShowColumnsWhenRoom"/>.
    ''' </summary>
    Private Sub PerformRevealWhenRoom(vis As List(Of KBotDataColumn))
        Dim leftover As Integer = AutoSizeAvailableWidth() - SumWidths(vis)
        If leftover <= 0 Then Return

        For Each c In _columns
            If c.Visible <> KBotColumnVisibility.WhenRoom Then Continue For
            If leftover <= 0 Then Exit For

            ' Baseline first (RestoreAuthoredWidths already ran), then measure if asked.
            If Not c.UserSized AndAlso EffectiveAutoSizeMode(c) = KBotAutoSizeMode.ToContent Then
                c.SetLayoutWidthAtLeast(MeasureColumnToContent(c))
            End If

            Dim floor As Integer = c.EffectiveMinWidthPx
            If leftover < floor Then Continue For         ' not even the floor fits: stays hidden

            If c.WidthPx > leftover Then c.SetLayoutWidthAtMost(leftover)   ' clamps at the floor
            ' The logical/device round trip can land one pixel over the floor (see
            ' SetLayoutWidthAtMost); a revealed column must never cost a horizontal bar.
            If c.WidthPx > leftover Then Continue For
            c.AutoShown = True
            leftover -= c.WidthPx
        Next
    End Sub

    ' ── Auto-hide (slice 0016) ────────────────────────────────────────────────────

    ' Any auto-hideable column the caller currently shows? Gates the whole pass.
    Private Function AnyColumnCanAutoHide() As Boolean
        For Each c In _columns
            If c.AutoHide AndAlso c.Visible = KBotColumnVisibility.Visible Then Return True
        Next
        Return False
    End Function

    ' Baseline of the pass: every column back to the width the caller authored. That includes a column the operator has
    ' drag-resized (slice DGV0-04): the drag is written through Width, so it IS its authored width. Skipping such a column
    ' left it at the width the previous pass had shrunk it to, and every further pass shrank it again.
    Private Sub RestoreAuthoredWidths()
        For Each c In _columns
            c.RestoreAuthoredWidth()
        Next
    End Sub

    ' Clear the pass-owned auto-hidden / auto-shown state (the caller's Visible is never touched).
    Private Sub ClearAutoHiddenState()
        For Each c In _columns
            c.AutoHidden = False
            c.AutoShown = False
            c.LayoutExtraPx = 0     ' slice DGV0-01: the rounding remainder is recomputed by every pass
        Next
    End Sub

    ' Hide auto-hideable columns until the rest fit, or none are left (then the scrollbar shows).
    ' Order: rightmost hideable first (collapse from the right). The fill target is protected —
    ' if a column is BOTH auto-hideable and the fill target, stretching wins and it stays.
    Private Sub PerformAutoHide(vis As List(Of KBotDataColumn))
        Dim available As Integer = AutoSizeAvailableWidth()
        Dim total As Integer = SumWidths(vis)
        If total <= available Then Return                ' already fits — hide nothing

        Dim expander As KBotDataColumn = FillTargetColumn(vis)

        For i As Integer = vis.Count - 1 To 0 Step -1
            If total <= available Then Exit For
            Dim c As KBotDataColumn = vis(i)
            If Not c.AutoHide Then Continue For
            If ReferenceEquals(c, expander) Then Continue For   ' expanding takes precedence
            c.AutoHidden = True
            total -= c.WidthPx
        Next
    End Sub

    ' The single column a First/Last/Specific fill grows — protected from auto-hide. Proportional /
    ' None has no single protected expander (Nothing), so its auto-hideable columns can all disappear.
    Private Function FillTargetColumn(vis As List(Of KBotDataColumn)) As KBotDataColumn
        If vis.Count = 0 Then Return Nothing
        Select Case _fillMode
            Case KBotFillMode.FirstColumn
                Return vis(0)
            Case KBotFillMode.LastColumn
                Return vis(vis.Count - 1)
            Case KBotFillMode.SpecificColumn
                ' Se caută printre coloanele VIZIBILE, nu în index: o coloană ascunsă n-are lățime
                ' pe ecran, deci n-are ce absorbi — atunci spațiul rămâne gol, ca la «None».
                If String.IsNullOrEmpty(_fillColumnKey) Then Return Nothing
                For Each c In vis
                    If String.Equals(c.Key, _fillColumnKey, StringComparison.Ordinal) Then Return c
                Next
                Return Nothing
            Case Else
                Return Nothing
        End Select
    End Function

    ' ── Measuring (ToContent) ────────────────────────────────────────────────────

    ' Width = max(header need, content need), then clamped to [MinWidth, MaxWidth]. Header and
    ' cells are measured with the same fonts the painter uses, so the result does not ellipsize.
    Private Function MeasureColumnToContent(col As KBotDataColumn) As Integer
        ' Toate trei sunt TOTALURI (stânga + dreapta), nu valori pe o latură: retragerea celulei
        ' se cere acum pe coloană (KBotDataColumn.CellPadding) și poate fi asimetrică.
        '
        ' Retragerea CERUTĂ, nu una fixată aici: altfel o coloană cu retragere mare ar fi măsurată
        ' pe o lățime și scrisă pe alta, adică tăiată cu elipsă exact pe textul pentru care tocmai
        ' fusese lărgită.
        Dim cellPadX As Integer = ScaleDpi(col.CellPadding.Left) + ScaleDpi(col.CellPadding.Right)
        Dim headerPadX As Integer = 2 * ScaleDpi(KBotDataColumn.HeaderTextPad)   ' vezi HeaderLayoutFor
        Dim footerPadX As Integer = 2 * ScaleDpi(8)                              ' vezi DrawFooterCell

        ' Header text always participates (semibold header font), plus whatever the column's
        ' header icons take (slice 0028-02) — measuring only the caption would size the column so
        ' the icons eat the text back, which is a defect, not a limitation.
        '
        ' Pe o coloană cu titlul pe mai multe linii se măsoară doar cel mai lung CUVÂNT al lui:
        ' altfel trecerea ar lărgi coloana exact atât cât textul să încapă pe un rând, adică ar
        ' anula ruperea pentru care a fost aprinsă proprietatea. Cuvântul rămâne totuși un prag
        ' real — sub el nici ruperea n-ar avea unde să se facă.
        Dim need As Integer = MeasureHeaderCaption(col) + headerPadX + HeaderIconsExtent(col)

        ' English (slice 0017-01): the footer cell participates in measuring too — a wide total
        ' that was never measured would ellipsize, which is a defect not a limitation. It is
        ' painted with the footer band's own font and padding, so measure it the same way.
        If _showFooter AndAlso col.Aggregate <> KBotAggregate.None Then
            need = Math.Max(need, MeasureText(FooterTextFor(col), ResolvedFooterFont()) + footerPadX)
        End If

        Select Case col.ColumnType
            Case KBotColumnType.CheckBox, KBotColumnType.OptionButton
                ' No text content: the centered glyph box plus padding (see DrawCheckCell).
                need = Math.Max(need, ScaleDpi(14) + cellPadX)

            Case KBotColumnType.ProgressBar
                ' No intrinsic content: keep the caller's width; header still participates.
                ' Retragerea nu-l atinge (desenează o formă, vezi KBotDataColumn.CellPadding).
                need = Math.Max(need, col.WidthPx)

            Case KBotColumnType.Combo
                ' Widest formatted cell plus padding plus the chevron zone (see DrawComboCell).
                need = Math.Max(need, MeasureSampledCells(col) + cellPadX + ScaleDpi(ComboChevronZone))

            Case KBotColumnType.Button
                ' The button draws its own margin and padding, not the column's CellPadding
                ' (slice 0085-02: caption + picture + button padding + button margin).
                need = Math.Max(need, ButtonColumnNeed(col))

            Case Else
                ' Text: widest formatted cell plus the column's own padding (and the calendar button of a date column).
                need = Math.Max(need, MeasureSampledCells(col) + cellPadX + If(col.ColumnType = KBotColumnType.Text AndAlso col.ValueType = KBotValueType.DateTime AndAlso Not _readOnlyGrid AndAlso Not col.ReadOnly, ScaleDpi(DateButtonZone), 0))
        End Select

        ' EffectiveMinWidth, nu MinWidth: podeaua ține cont și de pictogramele de antet, și ea
        ' bate plafonul (vezi KBotDataColumn.ClampWidth).
        Return Math.Max(col.EffectiveMinWidthPx, Math.Min(need, col.MaxWidthPx))
    End Function

    ' Widest sampled cell for a column, measured formatted (never raising CellFormatting).
    Private Function MeasureSampledCells(col As KBotDataColumn) As Integer
        ' English (slice 0028-03): sample the VISIBLE rows. Measuring rows a filter has removed
        ' would size the column to content nobody can see — the column would stay wide and the
        ' filtered grid would look like it had lost its data off to the right.
        Dim total As Integer = ViewCount()
        Dim limit As Integer = If(_autoSizeSampleRows <= 0, total,
                                  Math.Min(_autoSizeSampleRows, total))
        ' Fontul CU CARE SE ȘI PICTEAZĂ celula (al coloanei, altfel al grilei) — vezi CellFontFor.
        ' Măsurată cu fontul grilei, o coloană cu font propriu mai mare ieșea prea îngustă și își
        ' tăia valorile cu elipsă taman în trecerea care exista ca să le facă loc.
        Dim cf As Font = CellFontFor(col)
        Dim maxW As Integer = 0
        For i As Integer = 0 To limit - 1
            Dim row As KBotDataRow = ViewRowAt(i)
            Dim text As String = DefaultCellText(row(col.Key), col)
            ' A Button paints its caption, falling back to the header when the cell is empty
            ' (and no picture is set).
            If col.ColumnType = KBotColumnType.Button Then text = ButtonCaptionFor(col, text)
            Dim w As Integer = MeasureText(text, cf)
            If w > maxW Then maxW = w
        Next
        Return maxW
    End Function

    ' Horizontal extent of a string. TextRenderer.MeasureText works headless (screen DC) and
    ' includes the same internal padding the matching DrawText uses, so we do not under-measure.
    Private Shared Function MeasureText(text As String, font As Font) As Integer
        If String.IsNullOrEmpty(text) Then Return 0
        Return TextRenderer.MeasureText(text, font).Width
    End Function

    ''' <summary>
    ''' Cât cere titlul unei coloane pe orizontală. Trei cazuri, după cum se rupe el:
    '''
    ''' <list type="bullet">
    ''' <item>rupere automată (<see cref="KBotDataColumn.MultiLine"/>): doar cel mai lung CUVÂNT —
    ''' altfel trecerea ar lărgi coloana exact atât cât să nu mai fie nevoie de rupere;</item>
    ''' <item>doar rupturi scrise cu Enter: cea mai lată LINIE — acolo se rupe, și nicăieri
    ''' altundeva, deci linia e bucata care chiar trebuie să încapă;</item>
    ''' <item>un singur rând: tot titlul, ca până acum.</item>
    ''' </list>
    ''' </summary>
    Private Function MeasureHeaderCaption(col As KBotDataColumn) As Integer
        Dim hf As Font = HeaderFontFor(col)
        If col.MultiLine Then Return MeasureWidestPiece(col.HeaderText, hf, dupaCuvinte:=True)
        If HeaderIsMultiLine(col) Then Return MeasureWidestPiece(col.HeaderText, hf, dupaCuvinte:=False)
        Return MeasureText(col.HeaderText, hf)
    End Function

    ' Lățimea celei mai late bucăți dintr-un text: cuvânt (dupaCuvinte) sau linie.
    Private Shared Function MeasureWidestPiece(text As String, font As Font, dupaCuvinte As Boolean) As Integer
        If String.IsNullOrEmpty(text) Then Return 0
        Dim separatori As Char() = If(dupaCuvinte,
                                      New Char() {" "c, ControlChars.Tab, ControlChars.Cr, ControlChars.Lf},
                                      New Char() {ControlChars.Cr, ControlChars.Lf})
        Dim maxW As Integer = 0
        For Each bucata In text.Split(separatori, StringSplitOptions.RemoveEmptyEntries)
            Dim w As Integer = TextRenderer.MeasureText(bucata, font).Width
            If w > maxW Then maxW = w
        Next
        Return maxW
    End Function

    ' ── Fill / shrink ────────────────────────────────────────────────────────────

    ' The available width mirrors what UpdateScrollBars uses, so a fill mode makes the totals
    ' match the viewport exactly and no horizontal scrollbar appears.
    Private Function AutoSizeAvailableWidth() As Integer
        Dim vw As Integer = If(WillVScrollBeVisible() OrElse _reserveVScrollSpace, ScrollBarThicknessPx(), 0)
        Return Math.Max(0, ClientSize.Width - vw - RowSelectorWidth())
    End Function

    ' The vertical scrollbar depends only on row count and body height (never on column widths).
    ' English (slice 0017-01): the pinned totals band eats body height too, so subtract it here
    ' as well — otherwise the auto-size vscroll prediction and UpdateScrollBars would disagree.
    Private Function WillVScrollBeVisible() As Boolean
        ' Aceleași BENZI pe care le socotește UpdateScrollBars (cele care trec de filtre, plus
        ' antetele/subsolurile de grup, minus rândurile din grupurile strânse), altfel predicția
        ' și bara adevărată s-ar contrazice. Un singur loc le știe: ContentHeight().
        Dim contentH As Integer = ContentHeight()
        Dim availH As Integer = Math.Max(0, ClientSize.Height - HeaderBandHeight() - FooterBandHeight())
        Return contentH > availH
    End Function

    ' suppressShrink (auto-hide engaged): on overflow, do NOT shrink the survivors — let the
    ' horizontal scrollbar appear. The leftover branch (fill the gap a hidden column left) still runs.
    '
    ' A doua cale spre aceeași purtare e ShrinkColumnsToFit = False, cerut de operator o dată
    ' pentru totdeauna, nu dedus dintr-o ascundere automată. Ambele stâng DOAR strâmtarea:
    ' cheltuirea spațiului rămas rămâne cum era.
    Private Sub DistributeOrShrink(vis As List(Of KBotDataColumn), Optional suppressShrink As Boolean = False)
        Dim available As Integer = AutoSizeAvailableWidth()
        Dim total As Integer = SumWidths(vis)

        If total = available Then Return
        If total < available Then
            DistributeLeftover(vis, available - total)
            AbsorbRoundingGap(vis, available)
        ElseIf Not suppressShrink AndAlso _shrinkColumnsToFit Then
            ShrinkToFit(vis, available)
            AbsorbRoundingGap(vis, available, afterShrink:=True)
        Else
            ' Strâmtarea GENERALĂ e stinsă — dar coloana de umplere rămâne elastică. Vezi
            ' ShrinkFillTarget: ea e singura care cedează, și doar până la podeaua ei.
            ShrinkFillTarget(vis, available)
            AbsorbRoundingGap(vis, available, afterShrink:=True)
        End If
    End Sub

    ' Slice DGV0-01: after the leftover was handed out, a few device pixels can still be missing (every logical width is rounded to the screen on its own, and the
    ' fill column is written with the rounding that never goes over). They are the fill column's, so the last column of the grid ends on the border instead of a few
    ' pixels before it. Only a REMAINDER of that size is taken (at most one pixel per column plus one logical pixel): a real leftover (a column capped by MaxWidth, no
    ' fill column) is not ours to spend and stays empty.
    '
    ' After a SHRINK (the columns together were wider than the viewport) the missing pixels are always rounding: every column was lowered with the rounding that never goes
    ' over, one logical pixel at most each, so the loss adds up over the columns (this is the gap seen on grids whose authored widths are wider than the window). There the
    ' whole remainder is taken; after a GROW only a remainder of the size of the rounding is.
    Private Sub AbsorbRoundingGap(vis As List(Of KBotDataColumn), available As Integer, Optional afterShrink As Boolean = False)
        Dim rest As Integer = available - SumWidths(vis)
        If rest <= 0 Then Return
        If Not afterShrink AndAlso rest > vis.Count + CInt(Math.Ceiling(DpiScaleX)) Then Return
        Dim target As KBotDataColumn = FillTargetColumn(vis)
        If target Is Nothing AndAlso _fillMode = KBotFillMode.Proportional Then target = vis(vis.Count - 1)
        If target Is Nothing Then Return
        target.LayoutExtraPx = rest
    End Sub

    ''' <summary>
    ''' Deficitul îl absoarbe SINGURĂ coloana de umplere, până la podeaua ei.
    '''
    ''' <para><b>De ce există.</b> <see cref="ColumnFillMode"/> numește o coloană ca fiind cea
    ''' elastică, dar trecerea o lăsa doar să CREASCĂ. Când spațiul scade — tipic: apare bara
    ''' verticală și înghite lățimea ei, adică 17px — se declara depășire, iar cu
    ''' <see cref="ShrinkColumnsToFit"/> = False nimeni nu ceda: apărea bara ORIZONTALĂ, deși
    ''' coloana elastică avea încă zeci de pixeli deasupra propriului minim. Exact cazul din
    ''' <c>DdfValoriPage</c>: 420 - 17 = 403 disponibili pentru 410 autorați, cu «Clasificație»
    ''' la 120 și MinWidth 50.</para>
    '''
    ''' <para><b>Ce NU face.</b> Nu atinge nicio altă coloană — pe acelea operatorul a spus «nu le
    ''' strâmta», și motivul lui stă în picioare: o coloană de sume strâmtată la podea își taie
    ''' cifrele cu elipsă. Comutatorul acela vorbește despre coloanele pe care operatorul NU le-a
    ''' numit elastice; cea numită își face treaba în ambele sensuri. Iar dacă nici cedarea ei nu
    ''' ajunge, bara orizontală apare — atunci e răspunsul corect, nu o scăpare.</para>
    '''
    ''' <para>La <see cref="KBotFillMode.Proportional"/> nu există o singură coloană elastică
    ''' (toate sunt), deci nu cedează niciuna: acolo «nu strâmta» rămâne întreg.</para>
    ''' </summary>
    Private Sub ShrinkFillTarget(vis As List(Of KBotDataColumn), available As Integer)
        Dim tinta As KBotDataColumn = FillTargetColumn(vis)
        If tinta Is Nothing Then Return

        Dim deficit As Integer = SumWidths(vis) - available
        If deficit <= 0 Then Return

        ' Podeaua e EffectiveMinWidth, ca la ShrinkToFit: o coloană cu pictograme de antet nu poate
        ' coborî sub cât cer ele, iar MinWidth singur n-ar ști asta.
        tinta.SetLayoutWidthAtMost(Math.Max(tinta.EffectiveMinWidthPx, tinta.WidthPx - deficit))
    End Sub

    ' available > total: hand the leftover to first / last / all columns.
    Private Sub DistributeLeftover(vis As List(Of KBotDataColumn), leftover As Integer)
        Select Case _fillMode
            Case KBotFillMode.FirstColumn
                GrowColumn(vis(0), leftover)             ' MaxWidth may cap; surplus unused
            Case KBotFillMode.LastColumn
                GrowColumn(vis(vis.Count - 1), leftover)
            Case KBotFillMode.Proportional
                DistributeProportional(vis, leftover)
            Case KBotFillMode.SpecificColumn
                ' Coloana aleasă poate lipsi (ascunsă acum): atunci nu crește nimeni, iar restul
                ' rămâne gol. Nu se cade pe ultima coloană — ar întinde taman coloana pe care
                ' operatorul a ocolit-o alegând alta.
                Dim tinta As KBotDataColumn = FillTargetColumn(vis)
                If tinta IsNot Nothing Then GrowColumn(tinta, leftover)
        End Select
    End Sub

    ' Add extra to a single column. The Width setter clamps at MaxWidth, so an over-cap
    ' remainder is silently dropped (it must not spill into a neighbour).
    '
    ' Scrierea e cea care NU depășește (SetLayoutWidthAtMost): coloana asta primește taman spațiul
    ' rămas, deci un pixel câștigat la rotunjirea logic/scalat ar fi exact un pixel de bară
    ' orizontală. Vezi nota de la SetLayoutWidthAtMost.
    Private Shared Sub GrowColumn(col As KBotDataColumn, extra As Integer)
        col.SetLayoutWidthAtMost(col.WidthPx + extra)
    End Sub

    ' Split the leftover in proportion to each column's current width. Integer division leaves
    ' a few pixels over; the whole remainder goes to the last column so the totals add up
    ' exactly (no 1–2 px gap at the right edge). MaxWidth-capped columns pass their surplus to
    ' the uncapped ones in ONE extra pass (not a loop to convergence).
    Private Sub DistributeProportional(vis As List(Of KBotDataColumn), leftover As Integer)
        Dim totalWidth As Long = SumWidths(vis)
        If totalWidth <= 0 Then Return

        Dim shares(vis.Count - 1) As Integer
        Dim assigned As Integer = 0
        For i As Integer = 0 To vis.Count - 1
            shares(i) = CInt(CLng(leftover) * vis(i).WidthPx \ totalWidth)
            assigned += shares(i)
        Next
        shares(vis.Count - 1) += (leftover - assigned)   ' exact remainder to the last column

        Dim surplus As Integer = 0
        Dim uncapped As New List(Of KBotDataColumn)()
        For i As Integer = 0 To vis.Count - 1
            Dim c As KBotDataColumn = vis(i)
            Dim want As Integer = c.WidthPx + shares(i)
            c.SetLayoutWidthAtMost(want)                       ' clamps to MaxWidth
            If c.WidthPx < want Then
                surplus += (want - c.WidthPx)              ' capped: could not take its full share
            ElseIf c.MaxWidthPx > c.WidthPx Then
                uncapped.Add(c)                          ' still has headroom
            End If
        Next

        If surplus > 0 AndAlso uncapped.Count > 0 Then RedistributeSurplus(uncapped, surplus)
    End Sub

    ' One extra proportional pass to place a capped column's surplus among the uncapped ones.
    Private Shared Sub RedistributeSurplus(cols As List(Of KBotDataColumn), surplus As Integer)
        Dim totalWidth As Long = 0
        For Each c In cols
            totalWidth += c.WidthPx
        Next
        If totalWidth <= 0 Then Return

        Dim shares(cols.Count - 1) As Integer
        Dim assigned As Integer = 0
        For i As Integer = 0 To cols.Count - 1
            shares(i) = CInt(CLng(surplus) * cols(i).WidthPx \ totalWidth)
            assigned += shares(i)
        Next
        shares(cols.Count - 1) += (surplus - assigned)
        For i As Integer = 0 To cols.Count - 1
            cols(i).SetLayoutWidthAtMost(cols(i).WidthPx + shares(i))   ' clamps; any residue is dropped
        Next
    End Sub

    ' total > available and a fill mode is active: shrink so the scrollbar does not appear.
    Private Sub ShrinkToFit(vis As List(Of KBotDataColumn), available As Integer)
        ' English (slice 0028-02): the floor is EffectiveMinWidth — a column carrying header icons
        ' cannot shrink below what they need, so the shrink pass must count that, not MinWidth.
        Dim minTotal As Integer = 0
        For Each c In vis
            minTotal += c.EffectiveMinWidthPx
        Next

        ' Honest fallback: even at MinWidth the columns overflow. Pin everything to MinWidth
        ' and let UpdateScrollBars show the horizontal scrollbar — text vanishing entirely is
        ' worse than a scrollbar the caller did not ask for.
        If minTotal >= available Then
            For Each c In vis
                c.SetLayoutWidthAtMost(c.EffectiveMinWidthPx)
            Next
            Return
        End If

        ' Remove the deficit from columns still above MinWidth, proportional to their current
        ' width, flooring at MinWidth. Bounded: each round either converges or pins at least one
        ' more column at its floor (so at most vis.Count rounds).
        Dim guard As Integer = 0
        Do
            Dim deficit As Integer = SumWidths(vis) - available
            If deficit <= 0 Then Exit Do

            Dim flex As New List(Of KBotDataColumn)()
            Dim flexWidth As Long = 0
            For Each c In vis
                If c.WidthPx > c.EffectiveMinWidthPx Then
                    flex.Add(c)
                    flexWidth += c.WidthPx
                End If
            Next
            If flex.Count = 0 OrElse flexWidth <= 0 Then Exit Do

            Dim shares(flex.Count - 1) As Integer
            Dim assigned As Integer = 0
            For i As Integer = 0 To flex.Count - 1
                shares(i) = CInt(CLng(deficit) * flex(i).WidthPx \ flexWidth)
                assigned += shares(i)
            Next
            shares(flex.Count - 1) += (deficit - assigned)   ' rounding remainder to last flex
            For i As Integer = 0 To flex.Count - 1
                Dim c As KBotDataColumn = flex(i)
                c.SetLayoutWidthAtMost(Math.Max(c.EffectiveMinWidthPx, c.WidthPx - shares(i)))   ' floor at the real min
            Next

            guard += 1
        Loop While guard <= vis.Count + 1
    End Sub

    Private Shared Function SumWidths(cols As List(Of KBotDataColumn)) As Integer
        Dim total As Integer = 0
        For Each c In cols
            total += c.WidthPx
        Next
        Return total
    End Function

End Class
