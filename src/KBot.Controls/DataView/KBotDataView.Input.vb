Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' Partea de INPUT + SELECȚIE a <see cref="KBotDataView"/> (slice 0010-05): hit-testing,
''' celula curentă, navigație de la tastatură în stil Access, click/dublu-click, comutarea
''' bifelor și a opțiunilor, acționarea butoanelor și redimensionarea coloanelor din antet.
'''
''' Toți handler-ii de input sunt boundary UI: loghează și ÎNGHIT (nu aruncă în bucla de
''' mesaje). Logica de date pe care o cheamă (SetOptionValue etc.) își face propriul
''' log + rethrow, deci eroarea nu se pierde.
''' </summary>
Partial Class KBotDataView

    ' Starea redimensionării de coloană (drag pe marginea din antet).
    Private _resizingColumn As KBotDataColumn
    Private _resizeStartX As Integer
    Private _resizeStartWidth As Integer
    ' Slice AV02-05: -1 when the dragged edge is on the LEFT of the column being resized (percent mode).
    Private _resizeDirection As Integer = 1

    ' ========================================================================
    ' SELECȚIE
    ' ========================================================================

    Private _selectable As Boolean = True

    ''' <summary>
    ''' Slice 0107: False => no row or cell is ever chosen (no highlight, no keyboard cursor); the grid only shows
    ''' its rows. Default True.
    ''' </summary>
    <Category("K-BOT: Body")>
    <Description("False => nicio celulă sau rând nu se selectează (grilă doar de afișare).")>
    <DefaultValue(True)>
    Public Property Selectable As Boolean
        Get
            Return _selectable
        End Get
        Set(value As Boolean)
            If _selectable = value Then Return
            _selectable = value
            If Not value Then SetCurrentCell(-1, Nothing)
        End Set
    End Property

    ''' <summary>Indexul rândului curent (-1 = fără selecție). Setarea derulează la el.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CurrentRowIndex As Integer
        Get
            Return _currentRowIndex
        End Get
        Set(value As Integer)
            Dim clamped As Integer = If(value < 0 OrElse value >= _rows.Count, -1, value)
            If ShowDataColumnMenus AndAlso IsFiltered AndAlso clamped >= 0 AndAlso ViewPositionOf(clamped) < 0 Then clamped = -1
            SetCurrentCell(clamped, _currentColumnKey)
        End Set
    End Property

    ''' <summary>Cheia coloanei curente (Nothing = niciuna).</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CurrentColumnKey As String
        Get
            Return _currentColumnKey
        End Get
        Set(value As String)
            ' Cheie necunoscută => excepție (fără no-op tăcut); Nothing e permis (deselectare).
            If value IsNot Nothing Then Column(value)
            SetCurrentCell(_currentRowIndex, value)
        End Set
    End Property

    ''' <summary>Rândul curent, sau Nothing dacă nu e niciunul selectat.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property CurrentRow As KBotDataRow
        Get
            If _currentRowIndex < 0 OrElse _currentRowIndex >= _rows.Count Then Return Nothing
            Return _rows(_currentRowIndex)
        End Get
    End Property

    ' Punctul UNIC prin care se schimbă selecția: derulează, repictează și ridică evenimentul
    ' o singură dată, doar la o schimbare reală.
    Private Sub SetCurrentCell(p_rowIndex As Integer, p_colKey As String,
                               Optional p_fromSelector As Boolean = False,
                               Optional p_selectionChanged As Boolean = False)
        If Not _selectable AndAlso p_rowIndex >= 0 Then Return
        Dim currentChanged As Boolean = p_rowIndex <> _currentRowIndex OrElse
                                        Not String.Equals(p_colKey, _currentColumnKey, StringComparison.Ordinal)
        If Not currentChanged AndAlso Not p_selectionChanged AndAlso (p_fromSelector OrElse _selectedRows.Count = 0) Then Return
        ' Mutarea celulei curente comite editarea deschisă. Dacă handler-ul de validare a
        ' respins valoarea, mutarea NU are loc — editorul rămâne deschis pe celula lui.
        If currentChanged AndAlso _editing AndAlso Not CommitEdit() Then Return
        If Not p_fromSelector Then ClearRowSelectorSelection()
        _escArmed = False
        _currentRowIndex = p_rowIndex
        _currentColumnKey = p_colKey
        If currentChanged AndAlso p_rowIndex >= 0 Then EnsureVisible(p_rowIndex)
        Invalidate()
        RaiseEvent SelectionChanged(Me, EventArgs.Empty)
    End Sub

    ' ========================================================================
    ' HIT-TESTING
    ' ========================================================================

    ''' <summary>
    ''' Indexul BENZII de sub un punct client, sau -1 (antet/subsol/gol/în afara zonei de date).
    ''' Punctul dă un offset în conținut — traducerea se face aici, o singură dată.
    ''' </summary>
    Private Function BandAtPoint(pt As Point) As Integer
        Dim top As Integer = HeaderBandHeight()
        If pt.Y < top Then Return -1
        If pt.Y >= top + ViewportHeight() Then Return -1
        Return BandIndexAtOffset(pt.Y - top + VScrollOffset())
    End Function

    ''' <summary>
    ''' Indexul de MODEL al rândului de sub un punct client, sau -1. De la slice 0029, «-1»
    ''' înseamnă și «acolo e o bandă de grup, nu un rând» — o bandă de grup nu are index de model,
    ''' deci nu se selectează, nu se editează și nu ridică <c>CellClick</c>.
    ''' </summary>
    Private Function RowAtPoint(pt As Point) As Integer
        Dim bi As Integer = BandAtPoint(pt)
        If bi < 0 Then Return -1
        Dim banda As KBotBand = BandAt(bi)
        If banda.Kind <> KBotGroupBandKind.Data Then Return -1
        Return ModelIndexAt(banda.ViewPosition)
    End Function

    ''' <summary>
    ''' Indexul de MODEL al randului de sub un punct client, sau -1 (antet, subsol, banda de
    ''' grup, gol). Versiunea PUBLICA a hit-testului pe randuri, pentru gazdele care conduc
    ''' singure mouse-ul peste grila — tragerea unui rand ca sa-i schimbe locul, de pilda
    ''' (migratorul rearanjeaza asa ordinea de scriere a tabelelor). Grila nu muta randuri
    ''' singura: modelul e al gazdei, deci si rearanjarea.
    ''' </summary>
    Public Function RowIndexAt(pt As Point) As Integer
        Try
            Return RowAtPoint(pt)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.RowIndexAt", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice 0008-02: cheia coloanei de sub un punct client (X), sau Nothing. Pereche cu
    ''' <see cref="RowIndexAt"/>, pentru gazdele care conduc singure mouse-ul peste grila
    ''' (o etichetă proprie pe o singură coloană, de pildă).
    ''' </summary>
    Public Function ColumnKeyAt(pt As Point) As String
        Try
            Dim col As KBotDataColumn = ColumnAtX(pt.X)
            Return If(col Is Nothing, Nothing, col.Key)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.ColumnKeyAt", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Apăsare pe o bandă de ANTET de grup: strânge/desface. True = a fost consumată, deci grila
    ''' nu mai caută nicio celulă sub ea.
    '''
    ''' <para>Ținta e TOATĂ banda, nu doar triunghiul: într-un raport care se citește dintr-o
    ''' privire, o țintă de nouă pixeli e o țintă ratată. Subsolul de grup nu e apăsabil — el nu are
    ''' ce comuta, dar tot consumă apăsarea, ca un click alături de un total să nu mute selecția
    ''' pe un rând pe care operatorul nu-l țintea.</para>
    ''' </summary>
    Private Function HandleGroupBandMouseDown(location As Point) As Boolean
        Dim bi As Integer = BandAtPoint(location)
        If bi < 0 Then Return False
        Dim banda As KBotBand = BandAt(bi)
        If banda.Kind = KBotGroupBandKind.Data Then Return False
        ' Slice KE12-03: the tick box of a header (CheckBoxes = All) ticks the whole group instead of folding it.
        If banda.Kind = KBotGroupBandKind.GroupHeader AndAlso TryToggleGroupCheck(bi, location) Then Return True
        ' Slice 0097-15: the button of a header cell acts (or, faded, does nothing) instead of folding the group.
        If banda.Kind = KBotGroupBandKind.GroupHeader AndAlso TryClickGroupHeaderButton(location) Then Return True
        ' Slice KE11: a header cell with a combo opens the combo instead of folding the group.
        If banda.Kind = KBotGroupBandKind.GroupHeader AndAlso TryOpenGroupHeaderCombo(bi, location.X) Then Return True
        ' Slice 02EF-02: a header cell whose aggregate can be typed over opens the number box instead of folding the group.
        If banda.Kind = KBotGroupBandKind.GroupHeader AndAlso TryOpenGroupHeaderEdit(bi, location.X) Then Return True
        If banda.Kind = KBotGroupBandKind.GroupHeader AndAlso Not KBotDesignTime.IsDesignTime(Me) Then
            ToggleBandCollapse(bi)
        End If
        Return True
    End Function

    ''' <summary>Coloana de sub un X client, sau Nothing. Ține cont de banda înghețată.</summary>
    Private Function ColumnAtX(x As Integer) As KBotDataColumn
        If x < _frozenBandWidth Then
            For Each cl In _frozenLayout
                If x >= cl.X AndAlso x < cl.X + cl.Column.WidthPx Then Return cl.Column
            Next
            Return Nothing
        End If
        Dim vx As Integer = x - _frozenBandWidth + HScrollOffset()
        For Each cl In _scrollLayout
            If vx >= cl.X AndAlso vx < cl.X + cl.Column.WidthPx Then Return cl.Column
        Next
        Return Nothing
    End Function

    ' Coloanele vizibile în ordinea VIZUALĂ. Cum banda înghețată e formată din primele
    ' FrozenColumnCount coloane vizibile, ordinea din _columns e deja cea corectă.
    Private Function VisibleColumns() As List(Of KBotDataColumn)
        Dim list As New List(Of KBotDataColumn)()
        For Each c In _columns
            If c.IsEffectivelyVisible Then list.Add(c)
        Next
        Return list
    End Function

    ' ========================================================================
    ' NAVIGAȚIE
    ' ========================================================================

    ''' <summary>
    ''' Următoarea coloană ACTIVĂ în direcția dată (+1/-1), pornind de la cea curentă.
    ''' Sare peste coloanele dezactivate; fără wrap. Nothing => nu există.
    ''' </summary>
    Friend Function NextEnabledColumn(fromKey As String, direction As Integer) As KBotDataColumn
        Dim cols As List(Of KBotDataColumn) = VisibleColumns()
        If cols.Count = 0 Then Return Nothing

        Dim start As Integer = -1
        For i As Integer = 0 To cols.Count - 1
            If String.Equals(cols(i).Key, fromKey, StringComparison.Ordinal) Then
                start = i
                Exit For
            End If
        Next

        ' Fără punct de plecare: prima/ultima coloană activă, după direcție.
        If start < 0 Then
            If direction >= 0 Then
                For Each c In cols
                    If c.Enabled Then Return c
                Next
            Else
                For i As Integer = cols.Count - 1 To 0 Step -1
                    If cols(i).Enabled Then Return cols(i)
                Next
            End If
            Return Nothing
        End If

        Dim idx As Integer = start + direction
        While idx >= 0 AndAlso idx < cols.Count
            If cols(idx).Enabled Then Return cols(idx)
            idx += direction
        End While
        Return Nothing
    End Function

    ' Prima / ultima coloană activă (Home / End).
    Private Function EdgeEnabledColumn(first As Boolean) As KBotDataColumn
        Dim cols As List(Of KBotDataColumn) = VisibleColumns()
        If first Then
            For Each c In cols
                If c.Enabled Then Return c
            Next
        Else
            For i As Integer = cols.Count - 1 To 0 Step -1
                If cols(i).Enabled Then Return cols(i)
            Next
        End If
        Return Nothing
    End Function

    ' Mută rândul curent cu delta, limitat la intervalul valid.
    '
    ' English (slice 0028-03): the step is taken in VIEW positions, not model indices. Down-arrow
    ' means "the row drawn under this one" — under a filter or a sort, that is almost never the
    ' next model index, and stepping through the model would make the selection jump around the
    ' screen and stop on rows nobody can see.
    '
    ' English (slice 0029): and now the step is taken over BANDS, skipping the ones that are not
    ' data rows. Two things fall out of that, both of them the point: a group header/footer is
    ' never "selected" (it has no model row to select), and a row inside a collapsed group is
    ' never reached — it has no band at all, so Down-arrow walks past the whole group in one step,
    ' exactly like the eye does.
    Private Sub MoveRow(delta As Integer)
        Dim n As Integer = BandCount()
        If n = 0 OrElse delta = 0 Then Return

        Dim pas As Integer = If(delta > 0, 1, -1)
        Dim ramase As Integer = Math.Abs(delta)

        ' Ancora, nu banda: dacă rândul curent e închis într-un grup strâns, pasul pleacă de la
        ' antetul acelui grup — adică sare peste tot grupul, exact ca ochiul.
        Dim curent As Integer = -1
        If _currentRowIndex >= 0 Then curent = AnchorBandOfRow(_currentRowIndex)
        ' Fără selecție (sau cu una tocmai ascunsă) se pleacă din afara capătului potrivit, ca
        ' primul pas să cadă chiar pe primul / ultimul rând de date.
        Dim i As Integer = If(curent >= 0, curent, If(pas > 0, -1, n))

        ' Un salt mai mare decât grila (Ctrl+Home / Ctrl+End) e chiar «du-te la capăt»: se merge
        ' direct acolo, ca o singură apăsare să nu plimbe o buclă prin sute de mii de benzi.
        If ramase >= n Then
            i = If(pas > 0, -1, n)
            ramase = 1
            Dim capat As Integer = EdgeDataBand(pas > 0)
            If capat >= 0 Then
                SetCurrentCell(ModelIndexAt(BandAt(capat).ViewPosition), _currentColumnKey)
            End If
            Return
        End If

        Dim ultimaData As Integer = -1
        While ramase > 0
            i += pas
            If i < 0 OrElse i >= n Then Exit While
            If BandAt(i).Kind <> KBotGroupBandKind.Data Then Continue While
            ultimaData = i
            ramase -= 1
        End While

        If ultimaData < 0 Then Return
        SetCurrentCell(ModelIndexAt(BandAt(ultimaData).ViewPosition), _currentColumnKey)
    End Sub

    ' Prima (sau ultima) bandă de DATE, sau -1 dacă grila n-are niciun rând desenat — se poate
    ' întâmpla cu tot ce e vizibil strâns, caz în care săgețile n-au unde să ducă.
    Private Function EdgeDataBand(prima As Boolean) As Integer
        Dim n As Integer = BandCount()
        If prima Then
            For i As Integer = 0 To n - 1
                If BandAt(i).Kind = KBotGroupBandKind.Data Then Return i
            Next
        Else
            For i As Integer = n - 1 To 0 Step -1
                If BandAt(i).Kind = KBotGroupBandKind.Data Then Return i
            Next
        End If
        Return -1
    End Function

    ' Mută coloana curentă în direcția dată, dacă există o coloană activă acolo.
    Private Sub MoveColumn(direction As Integer)
        Dim target As KBotDataColumn = NextEnabledColumn(_currentColumnKey, direction)
        If target Is Nothing Then Return
        ' Fără rând curent, coloana se mută pe PRIMUL rând DESENAT, nu pe modelul 0 — acela poate
        ' fi tocmai unul filtrat afară sau închis într-un grup strâns.
        Dim rand As Integer = _currentRowIndex
        If rand < 0 Then
            Dim capat As Integer = EdgeDataBand(True)
            If capat < 0 Then Return
            rand = ModelIndexAt(BandAt(capat).ViewPosition)
        End If
        SetCurrentCell(rand, target.Key)
    End Sub

    ' Câte rânduri intră într-o „pagină” (PageUp/PageDown).
    Private Function PageRows() As Integer
        Return Math.Max(1, ViewportHeight() \ _rowHeight)
    End Function

    ' ========================================================================
    ' TASTATURĂ
    ' ========================================================================

    ' Fără asta, WinForms ar da săgețile/Tab/Enter mai departe (schimbare de focus).
    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        ' The second Esc is ours only while it is armed; otherwise Esc keeps going to the form (CancelButton).
        If _escArmed AndAlso (keyData And Keys.KeyCode) = Keys.Escape AndAlso RowCanBeCancelled() Then Return True
        Select Case (keyData And Keys.KeyCode)
            Case Keys.Left, Keys.Right, Keys.Up, Keys.Down, Keys.Tab, Keys.Enter,
                 Keys.F2, Keys.PageUp, Keys.PageDown, Keys.Home, Keys.End, Keys.Space
                Return True
        End Select
        Return MyBase.IsInputKey(keyData)
    End Function

    ' The second Esc belongs to the grid only when the operator changed something in the current row; otherwise it goes on to the form.
    Private Function RowCanBeCancelled() As Boolean
        Return _currentRowIndex >= 0 AndAlso _currentRowIndex < _rows.Count AndAlso _rows(_currentRowIndex).HasBaseline
    End Function

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        Try
            Dim ctrl As Boolean = (e.Modifiers And Keys.Control) = Keys.Control
            Dim shift As Boolean = (e.Modifiers And Keys.Shift) = Keys.Shift
            If HandleRowSelectorKey(e) Then Return

            ' Slice 0010-08: the second Esc in a row (the first one closed the editor) cancels the row; any other key disarms it.
            Dim k_cancelRow As Boolean = _escArmed AndAlso e.KeyCode = Keys.Escape AndAlso RowCanBeCancelled()
            _escArmed = False
            If k_cancelRow Then
                CancelRow(_currentRowIndex, _currentColumnKey)
                e.Handled = True
                e.SuppressKeyPress = True
                Return
            End If

            Select Case e.KeyCode
                Case Keys.Up
                    MoveRow(-1)
                Case Keys.Down
                    MoveRow(1)
                Case Keys.Left
                    ' Ctrl+Stânga strânge grupul rândului curent — echivalentul de la tastatură al
                    ' apăsării pe antetul lui. Fără Ctrl rămâne mutarea de coloană, ca până acum:
                    ' săgețile simple sunt navigație prin celule și n-au voie să-și schimbe rostul
                    ' pentru că grila s-a întâmplat să fie grupată.
                    If ctrl Then
                        If _currentRowIndex >= 0 Then SetGroupCollapsedForRow(_currentRowIndex, True)
                    Else
                        MoveColumn(-1)
                    End If
                Case Keys.Right
                    If ctrl Then
                        If _currentRowIndex >= 0 Then SetGroupCollapsedForRow(_currentRowIndex, False)
                    Else
                        MoveColumn(1)
                    End If
                Case Keys.Enter
                    ' Fără editor deschis, Enter duce în același loc ca din editor (EnterKeyMode),
                    ' dar nu deschide nimic acolo: navigație, nu completare.
                    MoveAfterEnter(False)
                Case Keys.Tab
                    MoveColumn(If(shift, -1, 1))
                Case Keys.PageUp
                    MoveRow(-PageRows())
                Case Keys.PageDown
                    MoveRow(PageRows())
                Case Keys.Home
                    If ctrl Then
                        MoveRow(-ViewCount())        ' Ctrl+Home => primul rând
                    Else
                        Dim c = EdgeEnabledColumn(True)
                        If c IsNot Nothing Then SetCurrentCell(_currentRowIndex, c.Key)
                    End If
                Case Keys.End
                    If ctrl Then
                        MoveRow(ViewCount())         ' Ctrl+End => ultimul rând
                    Else
                        Dim c = EdgeEnabledColumn(False)
                        If c IsNot Nothing Then SetCurrentCell(_currentRowIndex, c.Key)
                    End If
                Case Keys.F2
                    If _currentRowIndex >= 0 AndAlso Not String.IsNullOrEmpty(_currentColumnKey) Then
                        BeginEdit(_currentColumnKey, _currentRowIndex)
                    End If
                Case Keys.Space
                    ActivateCurrentCell()
                Case Else
                    Return
            End Select
            e.Handled = True
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnKeyDown", ex)
        End Try
    End Sub

    ' ========================================================================
    ' COMUTARE / ACȚIONARE
    ' ========================================================================

    ' Space pe celula curentă: comută bifa/opțiunea, sau apasă butonul.
    Private Sub ActivateCurrentCell()
        If _currentRowIndex < 0 OrElse String.IsNullOrEmpty(_currentColumnKey) Then Return
        ActivateCell(_currentColumnKey, _currentRowIndex)
    End Sub

    ''' <summary>
    ''' Comută/acționează o celulă, respectând activarea EFECTIVĂ (celulă inertă => nimic).
    ''' Punct comun pentru click și pentru Space. Friend: testele îl folosesc ca punct de
    ''' intrare headless (nu se pot trimite taste fără buclă de mesaje).
    ''' </summary>
    Friend Sub ActivateCell(colKey As String, rowIndex As Integer)
        If colKey = CheckColumnKey AndAlso _rows(rowIndex).IsDraft Then Return
        If Not IsCellEnabled(colKey, rowIndex) Then Return
        Dim col As KBotDataColumn = Column(colKey)

        ' English: a CheckBox/OptionButton toggle mutates the row's value, so it is blocked when
        ' the grid or the column is read-only — same contract as text/combo editing (see CanEdit).
        ' A Button is a pure action (no value, no dirty), so it stays active even when read-only.
        Dim valueMutating As Boolean =
            col.ColumnType = KBotColumnType.CheckBox OrElse col.ColumnType = KBotColumnType.OptionButton
        If valueMutating AndAlso (_readOnlyGrid OrElse col.ReadOnly) Then Return

        Select Case col.ColumnType
            Case KBotColumnType.CheckBox
                Dim oldValue As Object = _rows(rowIndex)(colKey)
                Dim newValue As Boolean = Not ToBool(oldValue)
                _rows(rowIndex).CaptureBaseline()
                _rows(rowIndex)(colKey) = newValue
                _rows(rowIndex).IsDirty = True      ' comutare de operator => „editat”
                Dim promoted As Boolean = PromoteManagedDraft(_rows(rowIndex))
                InvalidateRow(rowIndex)
                RaiseEvent CellValueChanged(Me, New KBotCellValueEventArgs(colKey, rowIndex, oldValue, newValue))
                ' Slice KE12-03: the tick box the grid itself offers (CheckBoxes) also says so with RowChecked.
                If String.Equals(colKey, CheckColumnKey, StringComparison.Ordinal) Then RaiseEvent RowChecked(Me, New KBotRowCheckedEventArgs(rowIndex, newValue, 0))
                If promoted OrElse ColumnEditChangesView(colKey) Then AfterViewStateChanged()

            Case KBotColumnType.OptionButton
                Dim oldValue As Object = _rows(rowIndex)(colKey)
                If ToBool(oldValue) Then Return          ' deja bifată: radio nu se de-bifează
                SetOptionValue(colKey, rowIndex, True)   ' stinge și surorile din grup
                If PromoteManagedDraft(_rows(rowIndex)) Then AfterViewStateChanged()
                RaiseEvent CellValueChanged(Me, New KBotCellValueEventArgs(colKey, rowIndex, oldValue, True))

            Case KBotColumnType.Button
                RaiseEvent ButtonClick(Me, New KBotButtonClickEventArgs(colKey, rowIndex))
        End Select
    End Sub

    ' ========================================================================
    ' MOUSE
    ' ========================================================================

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        Try
            _escArmed = False
            _headerSortArmedKey = Nothing      ' slice DGV0-13: only a plain press on a header cell arms the sort (see below)
            ' Any press closes the cell tooltip: the operator is working now, not reading.
            CancelCellTooltip()
            If HandleRowSelectorCornerMouseDown(e) Then Return
            If HandleRowSelectorMouseDown(e) Then Return

            ' Slice 0085: a left press on the cell already being edited (its padding, around the
            ' one-line editor) keeps the edit and just moves the caret -- taking focus to the grid
            ' first would commit and reopen it, losing the caret.
            If e.Button = MouseButtons.Left AndAlso HandleMouseDownOnEditingCell(e.Location) Then Return

            Focus()

#If DEBUG Then
            ' Width probe (Debug only): right click on a header reports the column's width.
            ' See KBotDataView.WidthProbe.vb.
            If e.Button = MouseButtons.Right AndAlso HandleHeaderWidthProbe(e.Location) Then Return
#End If

            If e.Button <> MouseButtons.Left Then Return

            ' 0) Banda de subsol (butonul de strângere) — nu e un rând, deci consumă apăsarea.
            If HandleFooterMouseDown(e.Location) Then Return

            ' 0b) Pictograma din dreapta unui antet de coloană (slice 0028-02). Se caută ÎNAINTEA
            ' redimensionării, deși cele două zone nu se ating: pictograma e o acțiune, iar o
            ' apăsare pe ea nu are voie să pornească o tragere de margine.
            If HandleHeaderIconMouseDown(e.Location) Then Return

            ' 0c) Pictograma de FILTRARE (slice 0028-03), din același motiv: e o acțiune, nu o
            ' margine de tras. Se caută după cea din dreapta, fiindcă ele nu se suprapun niciodată
            ' (așezarea le dă sloturi separate) — ordinea aici e doar cea a citirii.
            If HandleFilterIconMouseDown(e.Location) Then Return

            ' 1) Început de redimensionare pe marginea unei coloane din antet.
            Dim k_direction As Integer = 1
            Dim resizeTarget As KBotDataColumn = HeaderResizeTarget(e.Location, k_direction)
            If resizeTarget IsNot Nothing Then
                _resizingColumn = resizeTarget
                _resizeDirection = k_direction
                BeginPercentResize()
                _resizeStartX = e.X
                ' Lățimea PICTATĂ, nu cea logică: tragerea se măsoară în pixeli de ecran (`e.X`),
                ' deci reperul de pornire trebuie să fie în aceleași unități. Conversia înapoi la
                ' logic se face la scriere — vezi mai jos (felia 0035-01).
                _resizeStartWidth = resizeTarget.WidthPx
                Return
            End If

            ' 1a) Slice DGV0-13: a press that got this far on a header cell is a click that sorts, once released on the same column.
            ArmHeaderSort(e.Location)

            ' 1b) O bandă de grup (slice 0029) — se strânge/desface și consumă apăsarea; nu e
            ' un rând, deci nu are ce selecta sub ea.
            If HandleGroupBandMouseDown(e.Location) Then Return

            ' 2) Selection in the data area.
            Dim rowIndex As Integer = RowAtPoint(e.Location)
            If rowIndex < 0 Then Return
            Dim col As KBotDataColumn = ColumnAtX(e.X)
            If col Is Nothing Then Return
            SetCurrentCell(rowIndex, col.Key)

            ' 3) Slice 0085: a single click on an editable cell starts editing right away, with the
            ' whole text selected (BeginEdit selects it). SetCurrentCell refuses the move when the
            ' previous edit was rejected -- then the old editor stays, and nothing opens here.
            If _currentRowIndex = rowIndex AndAlso
               String.Equals(_currentColumnKey, col.Key, StringComparison.Ordinal) AndAlso
               Not _editing AndAlso CanEdit(col.Key, rowIndex) Then
                ' Slice 0094: a click on a combo cell's chevron also opens the list.
                If BeginEdit(col.Key, rowIndex) Then
                    ' Slice AV04-04: a pick-only combo opens from anywhere in its cell.
                    If IsOnComboChevron(col, rowIndex, e.Location) OrElse (CellKind(col, rowIndex) = KBotColumnType.Combo AndAlso col.ComboSelectOnly) Then
                        editCombo.DroppedDown = True
                    ElseIf IsOnDateButton(col, rowIndex, e.Location) Then
                        ' A click on a date cell's calendar button also opens the calendar.
                        ShowDateCalendar()
                    End If
                End If
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnMouseDown", ex)
        End Try
    End Sub

    ' A left press inside the cell currently being edited (around the one-line editor): keep the
    ' edit, refocus the editor and select the whole text, like the click that opened it. False
    ' when the point is not on that cell (the normal path runs).
    Private Function HandleMouseDownOnEditingCell(pt As Point) As Boolean
        If Not _editing Then Return False
        If RowAtPoint(pt) <> _editRowIndex Then Return False
        Dim col As KBotDataColumn = ColumnAtX(pt.X)
        If col Is Nothing OrElse Not String.Equals(col.Key, _editColumnKey, StringComparison.Ordinal) Then Return False
        ' A date cell's calendar button opens the calendar instead of selecting the text.
        If IsOnDateButton(col, _editRowIndex, pt) Then
            ShowDateCalendar()
            Return True
        End If
        FocusActiveEditor()
        If editText.Visible Then editText.SelectAll()
        If editCombo.Visible Then
            ' Slice 0094: the chevron opens / closes the list; elsewhere in the cell the text is
            ' selected, like a click on a text cell.
            If IsOnComboChevron(col, _editRowIndex, pt) OrElse col.ComboSelectOnly Then
                editCombo.DroppedDown = Not editCombo.DroppedDown
            Else
                editCombo.SelectAll()
            End If
        End If
        Return True
    End Function

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Try
            If HandleRowSelectorMouseMove(e) Then Return
            UpdateButtonHover(e.Location, True)
            ' Banda de subsol: hover-ul butonului de strângere. Cât timp cursorul e acolo, nicio
            ' celulă nu e survolată, deci nici etichetă.
            If HandleFooterMouseMove(e.Location) Then
                CancelCellTooltip()
                Cursor = If(FooterIconHovered OrElse FooterRightIconHovered, Cursors.Hand, Cursors.Default)
                Return
            End If

            ' Redimensionare în curs: lățimea urmărește mouse-ul (limitată de MinWidth).
            If _resizingColumn IsNot Nothing Then
                ' Tragerea e în pixeli de ECRAN; `Width` e în pixeli LOGICI (ea e ce a cerut
                ' operatorul și ce s-ar serializa). Se scrie deci lățimea nescalată — altfel, la
                ' 150%, o coloană trasă la 300 px pe ecran s-ar ține minte ca 300 logici, adică
                ' 450 pe ecran la următoarea așezare, și ar sări de sub cursor.
                Dim nouaPx As Integer = _resizeStartWidth + (e.X - _resizeStartX) * _resizeDirection
                If UsesPercentWidths() Then
                    ResizeInPercentMode(_resizingColumn, nouaPx)
                Else
                    ' Slice DGV0-04: the start width already holds the fill remainder, and the suspended pass will not clear it.
                    _resizingColumn.LayoutExtraPx = 0
                    _resizingColumn.Width = UnscaleX(nouaPx)
                    ' English (slice 0013): a manual drag pins this column — a ToContent pass must
                    ' not undo it. Fill/shrink still applies (via ResetColumnSizing to restore auto).
                    _resizingColumn.UserSized = True
                End If
                LayoutChanged()
                Return
            End If

            ' Slice DGV0-02: antetul de sub cursor decide când se arată pâlnia de filtrare.
            UpdateHeaderCellHover(e.Location)

            ' Pictogramele din antet: hover + cursor de mână. Cât timp cursorul e peste una, nu
            ' se mai caută nici margine de redimensionare, nici etichetă de celulă.
            If UpdateHeaderIconHover(e.Location) Then
                ' Cele două pictograme sunt VECINE: trecând direct de pe una pe alta, cea părăsită
                ' n-ar mai apuca să afle că a rămas fără cursor și ar rămâne aprinsă.
                ClearFilterIconHover()
                CancelCellTooltip()
                Cursor = Cursors.Hand
                Return
            End If

            ' Pictograma de filtrare — aceeași regulă.
            If UpdateFilterIconHover(e.Location) Then
                CancelCellTooltip()
                Cursor = Cursors.Hand
                Return
            End If

            ' O bandă de grup (slice 0029): cursor de mână peste antetele care se pot strânge,
            ' și nicio etichetă de celulă — acolo nu e nicio celulă.
            Dim bandaGrup As Integer = BandAtPoint(e.Location)
            If bandaGrup >= 0 AndAlso BandAt(bandaGrup).Kind <> KBotGroupBandKind.Data Then
                CancelCellTooltip()
                Cursor = If(BandAt(bandaGrup).Kind = KBotGroupBandKind.GroupHeader AndAlso
                            GroupBandIsCollapsible(bandaGrup), Cursors.Hand, Cursors.Default)
                ' Slice 0097-15: the picture and the button of a header band (cursor + tooltip).
                If BandAt(bandaGrup).Kind = KBotGroupBandKind.GroupHeader Then
                    UpdateGroupHeaderHover(e.Location)
                Else
                    ClearGroupHeaderHover()
                End If
                Return
            End If
            ClearGroupHeaderHover()

            ' Cursor de redimensionare când suntem pe o margine redimensionabilă din antet.
            Dim peMargine As Boolean = HeaderResizeTarget(e.Location) IsNot Nothing
            Cursor = If(peMargine, Cursors.SizeWE, Cursors.Default)

            ' Eticheta celulei de sub cursor (doar dacă textul ei chiar nu încape). Pe marginea
            ' de redimensionare nu se cere: acolo operatorul trage, nu citește.
            If peMargine Then
                CancelCellTooltip()
                Return
            End If
            Dim tipRow As Integer = RowAtPoint(e.Location)
            Dim tipCol As KBotDataColumn = If(tipRow < 0, Nothing, ColumnAtX(e.X))
            ' Slice 0085: an I-beam over a cell a click would edit (read-only / disabled cells keep
            ' the arrow), so the operator sees where typing is possible before clicking.
            ' Slice 0094: the chevron of a combo cell is a button, not text.
            If tipCol IsNot Nothing AndAlso CanEdit(tipCol.Key, tipRow) Then
                Cursor = If(IsOnComboChevron(tipCol, tipRow, e.Location) OrElse IsOnDateButton(tipCol, tipRow, e.Location),
                            Cursors.Default, Cursors.IBeam)
            End If
            ' ME01-08: the host may choose the cursor over a data cell (the hand over a link cell).
            If tipCol IsNot Nothing Then
                Dim k_cursorArgs As New KBotCellCursorEventArgs(tipCol.Key, tipRow, Cursor)
                RaiseEvent CellCursor(Me, k_cursorArgs)
                If k_cursorArgs.Cursor IsNot Nothing Then Cursor = k_cursorArgs.Cursor
            End If
            ' Slice 0010-09: the hand over a button that reacts to the mouse (the standard delete button).
            If _hoverButtonRow >= 0 Then Cursor = Cursors.Hand
            UpdateCellTooltip(If(tipCol Is Nothing, Nothing, tipCol.Key), If(tipCol Is Nothing, -1, tipRow))
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnMouseMove", ex)
        End Try
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        Try
            If HandleRowSelectorMouseUp(e) Then Return
            If _resizingColumn IsNot Nothing Then
                EndColumnResize()
                Return
            End If

            If e.Button <> MouseButtons.Left Then Return
            If _showHeader AndAlso e.Y >= 0 AndAlso e.Y < HeaderBandHeight() Then
                ' Slice DGV0-12: a group cell is not a column; its click raises nothing (no sort).
                If IsOnHeaderGroupCell(e.Location) Then Return
                Dim headerColumn As KBotDataColumn = ColumnAtX(e.X)
                If headerColumn IsNot Nothing Then RaiseEvent HeaderClick(Me, New KBotCellEventArgs(headerColumn.Key, -1))
                ' Slice DGV0-13: the click also sorts (plain = this column; Shift = adds to the sort order).
                FinishHeaderSort(headerColumn)
                Return
            End If
            Dim rowIndex As Integer = RowAtPoint(e.Location)
            If rowIndex < 0 Then Return
            Dim col As KBotDataColumn = ColumnAtX(e.X)
            If col Is Nothing Then Return

            ' Comutare/acționare (respectă dezactivarea), apoi evenimentul de click.
            ' Slice 0085-02: a button acts only when the click lands on its face (it can be
            ' smaller than the cell now); the keyboard (Space) still acts on the current cell.
            If col.ColumnType <> KBotColumnType.Button OrElse IsOnCellButton(col, rowIndex, e.Location) Then
                ActivateCell(col.Key, rowIndex)
            End If
            RaiseEvent CellClick(Me, New KBotCellEventArgs(col.Key, rowIndex))
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnMouseUp", ex)
        End Try
    End Sub

    ' Slice DGV0-04: the drag can end without a MouseUp (another window takes the mouse); the pass must not stay suspended.
    Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
        MyBase.OnMouseCaptureChanged(e)
        Try
            If Not Capture Then
                EndColumnResize()
                EndRowSelectorGesture()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnMouseCaptureChanged", ex)
        End Try
    End Sub

    ' Slice DGV0-04: the one place a column drag ends. The layout pass suspended during the drag runs now.
    Private Sub EndColumnResize()
        If _resizingColumn Is Nothing Then Return
        _resizingColumn = Nothing
        _resizePartner = Nothing
        _resizeStartPercentPx.Clear()
        LayoutChanged()
    End Sub

    Protected Overrides Sub OnMouseDoubleClick(e As MouseEventArgs)
        MyBase.OnMouseDoubleClick(e)
        Try
            If e.Button <> MouseButtons.Left Then Return
            Dim rowIndex As Integer = RowAtPoint(e.Location)
            If rowIndex < 0 Then Return
            Dim col As KBotDataColumn = ColumnAtX(e.X)
            If col Is Nothing Then Return
            RaiseEvent CellDoubleClick(Me, New KBotCellEventArgs(col.Key, rowIndex))
            ' Slice 0085: the first click already opened the editor; only open it here if it is
            ' not open on this cell (e.g. a host handler closed it). Non-editable cells are
            ' refused by CanEdit.
            If Not IsEditingCell(col.Key, rowIndex) Then BeginEdit(col.Key, rowIndex)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnMouseDoubleClick", ex)
        End Try
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        Cursor = Cursors.Default
        UpdateButtonHover(Point.Empty, False)
        HandleFooterMouseLeave()
        ClearHeaderIconHover()
        ClearFilterIconHover()
        ClearHeaderCellHover()
        ClearGroupHeaderHover()
        CancelCellTooltip()
    End Sub

    ' Coloana a cărei margine dreaptă din antet e sub punct (toleranță ~4px), dacă e
    ' redimensionabilă. Nothing în rest.
    ' Slice AV02-05: in percent mode the edge may resize the column on its RIGHT; k_direction is then -1.
    ' Slice DGV0-10: between two columns that are not the elastic one the edge moves width from one to the other (k_direction 1).
    Private Function HeaderResizeTarget(pt As Point, Optional ByRef k_direction As Integer = 1) As KBotDataColumn
        Dim k_target As KBotDataColumn = HeaderEdgeColumn(pt)
        If k_target IsNot Nothing AndAlso UsesPercentWidths() Then k_target = PercentResizeColumn(k_target, k_direction)
        Return If(k_target IsNot Nothing AndAlso k_target.Resizable, k_target, Nothing)
    End Function

    ' The column whose right edge, in the header, is under the point.
    Private Function HeaderEdgeColumn(pt As Point) As KBotDataColumn
        ' Banda EFECTIVĂ: cu un titlu pe mai multe linii ea e mai înaltă, iar marginea trebuie să
        ' se poată apuca pe toată înălțimea ei, nu doar pe primii 30 de pixeli.
        If Not _showHeader OrElse pt.Y >= HeaderBandHeight() Then Return Nothing
        Dim tol As Integer = ScaleDpi(4)
        ' Slice DGV0-12: in the upper row the edge of a grouped column is the edge of a group cell, which does not resize; a column
        ' without a group has no upper row of its own, so its edge is grabbed on the whole height.
        Dim k_inTier As Boolean = pt.Y < HeaderGroupTierHeight()

        For Each cl In _frozenLayout
            Dim edge As Integer = cl.X + cl.Column.WidthPx
            If Math.Abs(pt.X - edge) <= tol AndAlso Not (k_inTier AndAlso IsHeaderGrouped(cl.Column)) Then Return cl.Column
        Next

        Dim hOffset As Integer = HScrollOffset()
        For Each cl In _scrollLayout
            Dim edge As Integer = _frozenBandWidth + cl.X + cl.Column.WidthPx - hOffset
            If Math.Abs(pt.X - edge) <= tol AndAlso Not (k_inTier AndAlso IsHeaderGrouped(cl.Column)) Then Return cl.Column
        Next

        Return Nothing
    End Function

End Class
