Imports System.Drawing.Drawing2D

Partial Public Class AdvancedTreeControl
    Protected Overrides Sub OnFontChanged(e As EventArgs)
        Try
            MyBase.OnFontChanged(e)
            RecalculateItemHeight()
            UpdateSearchTextBoxFont()
            RefreshSearchBarMetrics()
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.OnFontChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Designerul (InitializeComponent) scrie proprietățile într-o ordine pe care controlul
    ''' n-o alege — SearchShow poate ajunge înaintea fontului sau a iconițelor de antet. Aici,
    ''' cu instanța complet configurată, banda de căutare se aplică o dată, corect.
    ''' </summary>
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        Try
            MyBase.OnHandleCreated(e)
            ' ÎNAINTE de banda de căutare: ea se dimensionează după înălțimea rândului, iar
            ' aceea abia acum află DPI-ul real (vezi AdvancedTreeControl.Dpi.vb).
            SyncDpiScale()
            ApplySearchShow()
            If _isSearchMode Then
                RecomputeSearchBarHeight()
                PositionSearchTextBox()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.OnHandleCreated", ex)
        End Try
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
      ' Boundary de paint: un throw din corpul OnPaint dărâmă procesul — logăm și înghițim.
      Try
        MyBase.OnPaint(e)

        e.Graphics.Clear(Me.BackColor)
        e.Graphics.SmoothingMode = SmoothingMode.None
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half
        ' TEXTUL, explicit — nu pe SystemDefault. Controlul e DoubleBuffered, deci pictăm într-un
        ' bitmap 32bppPArgb, iar acolo GDI+ pe «implicit de sistem» coboară la antialiasing în
        ' tonuri de gri: exact aspectul «litere spălăcite, ca fără antialiasing» care se vedea la
        ' 150%. ClearTypeGridFit cere subpixelii ȘI potrivirea pe grila de pixeli. Perechea lui e
        ' linia de bază ÎNTREAGĂ din TextTop (vezi .Painting) — cu ClearType, un y la jumătate de
        ' pixel readuce moliciunea pe care hintul tocmai a scos-o.
        e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim headerOff As Integer = TotalHeaderOffset
        Dim footerOff As Integer = FooterOffset
        Dim zonaNoduri As Integer = Math.Max(0, Me.Height - headerOff - footerOff)

        ' ── 1. Items (cu clip) — se desenează PRIMII ──────────────────────
        Dim visibleItems = GetVisibleItems()
        Dim contentH As Integer = visibleItems.Count * _itemHeight + PaddingTreeTopPx

        Dim oldClip = e.Graphics.Clip.Clone()
        e.Graphics.SetClip(New Rectangle(0, headerOff, Me.Width, zonaNoduri))

        Dim y As Integer = -_vScroll.Value + PaddingTreeTopPx + headerOff
        For Each it In visibleItems
            If y + _itemHeight > headerOff AndAlso y < headerOff + zonaNoduri Then
                DrawItem(e.Graphics, it, y)
            End If
            y += _itemHeight
        Next

        e.Graphics.Clip = oldClip

        ' ── 2. Header + SearchBar + Footer desenate DUPĂ items — acoperă orice bleeding ──
        If _headerVisible Then DrawHeader(e.Graphics)
        If _isSearchMode Then DrawSearchBar(e.Graphics)
        If _footerVisible Then DrawFooter(e.Graphics)
        ' ── 2b. Column headers (TreeListView) — deseneaza DUPA items, DUPA header ──
        If _treeListViewEnabled AndAlso _treeListView Then DrawColumnHeaders(e.Graphics)

        ' ── 2c. Ținta tragerii (felia 0048-04) — peste rânduri, sub bordură. Își pune singură
        ' clip-ul pe zona de noduri, deci nu poate scrie peste antet sau subsol.
        ' Radacina previzualizata se aprinde PRIMA: e un bloc intreg, iar chenarul randului de
        ' sub cursor trebuie sa ramana deasupra lui, nu sub el.
        DrawDropPreviewRoot(e.Graphics)
        DrawDropTarget(e.Graphics)

        ' ── 3. Scrollbar visibility (BeginInvoke — nu din interiorul OnPaint) ──
        Dim viewport As Integer = Math.Max(1, zonaNoduri)
        Dim needsScroll As Boolean = contentH > viewport
        If _vScroll.Visible <> needsScroll Then
            Me.BeginInvoke(New Action(AddressOf RefreshScrollVisibility))
        ElseIf needsScroll Then
            ' Actualizează Maximum și Value fără să schimbe Visible
            _vScroll.LargeChange = viewport
            _vScroll.Maximum = Math.Max(viewport, contentH - 1)   ' ← FIX bug 3
            Dim maxVal As Integer = Math.Max(0, contentH - viewport)
            If _vScroll.Value > maxVal Then _vScroll.Value = maxVal
        End If

        ' ── 4. Disabled mask ──────────────────────────────────────────────
        If Not Me.Enabled Then
            Using brush As New SolidBrush(Color.FromArgb(120, Color.WhiteSmoke))
                e.Graphics.FillRectangle(brush, Me.ClientRectangle)
            End Using
        End If

        ' ── 5. Border ─────────────────────────────────────────────────────
        ' Same geometry as KBotDataView: GDI+ centres the stroke on the rectangle, so the path
        ' is pulled in by half the thickness or the right/bottom edges land outside the control.
        Dim grosChenar As Integer = BorderDevicePx()
        If grosChenar > 0 Then
            Dim inset As Integer = grosChenar \ 2
            Using pen As New Pen(Me.BorderColor, grosChenar)
                e.Graphics.DrawRectangle(pen, New Rectangle(inset, inset,
                                                            Math.Max(1, Me.Width - 1 - 2 * inset),
                                                            Math.Max(1, Me.Height - 1 - 2 * inset)))
            End Using
        End If
      Catch ex As Exception
        GlobalErrorLog.Write("AdvancedTreeControl.OnPaint", ex)
      End Try
    End Sub

    ' ======================================================
    ' 7. LOGICA MOUSE & INTERACȚIUNE
    ' ======================================================
    Protected Overrides Sub OnMouseDown(p_e As MouseEventArgs)
      Try
        MyBase.OnMouseDown(p_e)
        HideAllTooltips()
        Me.Focus()

        ' ── Footer area clicks (butonul de strângere / iconița din dreapta) ──
        If HandleFooterMouseDown(p_e.Location, p_e) Then Return

        ' ── Header area clicks ───────────────────────────────────────────────
        If _headerVisible AndAlso p_e.Y < _headerHeight Then
            If HeaderSearchButtonRect.Contains(p_e.Location) AndAlso _headerSearchIcon IsNot Nothing Then
                If _isSearchMode Then
                    CloseSearchMode()
                Else
                    ' The operator opened the band to type: the caret goes straight into the box.
                    OpenSearchMode(focusTree:=False)
                    FocusSearchBox()
                End If
            ElseIf HeaderRightButtonRect.Contains(p_e.Location) AndAlso _headerRightIcon IsNot Nothing Then
                RaiseEvent HeaderRightIconClicked(p_e)
            End If
            Return
        End If

        ' ── Column header area clicks (TreeListView) ─────────────────────────────
        If _treeListViewEnabled AndAlso _treeListView AndAlso _columns.Count > 0 Then
            Dim colHdrTop As Integer = TotalHeaderOffset - ColumnHeaderHeightPx
            If p_e.Y >= colHdrTop AndAlso p_e.Y < TotalHeaderOffset Then
                Dim colIdx As Integer = GetColumnAtX(p_e.X)
                If colIdx >= 0 Then
                    ' Verifică dacă click-ul e pe indicatorul de filtru activ (●)
                    Dim indRect As Rectangle = GetColFilterIndicatorRect(colIdx)
                    If Not indRect.IsEmpty AndAlso indRect.Contains(p_e.Location) Then
                        ' Click pe indicator → șterge filtrul acelei coloane
                        _activeColFilters.Remove(_columns(colIdx).Name)
                        ApplyColumnFilters()
                    Else
                        ' Click pe header → deschide popup de filtrare
                        Dim colRect As Rectangle = GetColumnRect(colIdx)
                        Dim screenPt As Point = PointToScreen(New Point(colRect.Left, TotalHeaderOffset))
                        ShowColumnFilterPopup(colIdx, screenPt)
                    End If
                End If
                Return
            End If
        End If

        ' Slice 0078-08: a document is still opening -- the rows do not take a new selection.
        _pressWhileLocked = _selectionLocked
        If _pressWhileLocked Then Return

        Dim it = HitTestItem(p_e.Location)

        ' Slice 0107: with RightClickSelects off, a right press that would change the selection
        ' (a row outside it, or empty space) is refused whole; its release is swallowed too.
        _rightPressIgnored = False
        If p_e.Button = MouseButtons.Right AndAlso Not RightClickSelects AndAlso Not IsRowSelected(it) Then
            _rightPressIgnored = True
            Return
        End If

        ' Se reține DE UNDE s-ar putea porni o tragere (felia 0048-04). Nu pornește nimic:
        ' pragul sistemului se măsoară abia în OnMouseMove, altfel orice clic cu un pixel de
        ' tremur ar deveni o tragere.
        ArmDrag(it, p_e.Location, p_e.Button)

        If it Is Nothing Then
            ResetSelectionTo(Nothing)
            Me.Invalidate()
            Return
        End If

        Try
            If it IsNot Nothing Then
                it.LastClickedColumnIndex = -1
                it.LastClickedColumnName = ""
            End If
        Catch
        End Try

        ' Feature 2 — actualizează coloanele dinamice la click pe nod (doar mod dinamic)
        If _treeListViewEnabled AndAlso _dynamicColumns Then ApplyDynamicColumns(it)

        ' ── NODE INSPECTOR ──────────────────────────────────────────────
        If p_e.Button = MouseButtons.Right Then
            Dim _expR As Rectangle = GetExpanderRect(it)
            If _expR <> Rectangle.Empty AndAlso _expR.Contains(p_e.Location) Then
                ShowNodeInspector(it) : Return
            End If
        End If
        ' ────────────────────────────────────────────────────────────────

        ' --- 1. LOGICĂ ZONĂ MOARTĂ (Folosind constantele din AdvancedTreeControl.vb) ---
        If it IsNot Nothing Then
            ' Calculăm punctul de start exact ca în Painting.vb
            Dim gridLeft As Integer = (it.Level * m_Indent) + Me.AutoScrollPosition.X + PaddingTreeStartPx

            ' Considerăm zona activă începând de la linia expanderului/indentării
            ' Tot ce e în stânga alinierii nivelului → Toggle Expand dacă are copii/LazyNode
            If p_e.X < gridLeft Then
                If it.Children.Count > 0 OrElse it.LazyNode Then
                    ' A. Protecție Root
                    If it.Level = 0 AndAlso Not _RootExpander Then
                        Return
                    End If

                    ' B. Lazy Load (identic cu logica expanderului)
                    If it.LazyNode AndAlso it.Children.Count = 0 Then
                        Dim loader As New TreeItem With {
                    .Key = "LOADER_" & Guid.NewGuid().ToString(),
                    .Caption = "Loading...",
                    .Level = it.Level + 1,
                    .Parent = it,
                    .IsLoader = True
                }
                        it.Children.Add(loader)
                        it.Expanded = True
                        If Not LoadingTimer.Enabled Then LoadingTimer.Start()
                        Me.Invalidate()
                        RaiseEvent RequestLazyLoad(Me, it)
                        Return
                    End If

                    ' C. Toggle standard
                    it.Expanded = Not it.Expanded
                    Me.Invalidate()
                End If
                ' NICIODATĂ selecție în zona moartă
                Return
            End If
        End If
        ' -------------------------------------------------------------------------------

        ' --- Logica Nod Loader (Nu permitem interacțiuni cu nodurile loader) ---
        If it.IsLoader Then Return

        ' =================================================================
        ' 2. PRIORITATE ZERO: EXPANDER (+/-)
        ' =================================================================
        ' GetExpanderRect folosește deja PaddingTreeStartPx intern
        Dim expRect = GetExpanderRect(it)

        ' Verificăm dacă click-ul e în zona expanderului (și dacă are copii)
        If expRect.Contains(p_e.Location) AndAlso (it.Children.Count > 0 OrElse it.LazyNode) Then

            ' A. Verificare Protecție Root (dacă e activă)
            If it.Level = 0 AndAlso Not _RootExpander Then
                Return
            End If

            If pSelectedItem IsNot it Then
                SelectSingle(it)
                RaiseEvent NodeMouseUp(it, p_e)
            End If

            ' B. LOGICĂ LAZY LOAD (Interception)
            If it.LazyNode AndAlso it.Children.Count = 0 Then

                ' 1. Creăm nodul temporar de încărcare
                Dim loader As New TreeItem With {
                    .Key = "LOADER_" & Guid.NewGuid().ToString(),
                    .Caption = "Loading...",
                    .Level = it.Level + 1,
                    .Parent = it,
                    .IsLoader = True
                }
                it.Children.Add(loader)

                ' 2. Expandăm vizual părintele imediat
                it.Expanded = True

                ' 3. Pornim animația dacă nu merge deja
                If Not LoadingTimer.Enabled Then LoadingTimer.Start()

                ' 4. Forțăm redesenarea pentru a apărea loaderul
                Me.Invalidate()

                ' 5. Trimitem cererea la VBA
                RaiseEvent RequestLazyLoad(Me, it)

                Return
            End If

            ' C. Acțiunea propriu-zisă (Standard) 
            it.Expanded = Not it.Expanded
            Me.Invalidate()

            ' D. CRITIC: Oprim execuția aici!  
            Return
        End If

        ' =================================================================
        ' 3. PRIORITATE UNU: CHECKBOX / RADIOBUTTON
        ' =================================================================
        If NodeHasCheckControl(it) Then
            Dim chkRect = GetCheckBoxRect(it)
            If chkRect.Contains(p_e.Location) AndAlso Not it.CheckLocked Then

                If _radioButtonLevel >= 0 AndAlso it.Level = _radioButtonLevel Then
                    ' --- RADIO: deselectăm frații, ștergem checkboxurile copiilor nodeOff ---
                    Dim siblings As List(Of TreeItem) = If(it.Parent IsNot Nothing, it.Parent.Children, Me.Items)

                    ' Capturăm nodeOff ÎNAINTE
                    Dim nodeOff As TreeItem = Nothing
                    For Each sibling In siblings
                        If sibling.Level = _radioButtonLevel AndAlso sibling IsNot it AndAlso sibling.IsRadioSelected Then
                            nodeOff = sibling
                            Exit For
                        End If
                    Next

                    ' Ștergem checkboxurile copiilor lui nodeOff
                    If nodeOff IsNot Nothing Then
                        ClearChildrenCheckboxes(nodeOff)
                    End If

                    ' Deselectăm toți frații
                    For Each sibling In siblings
                        If sibling.Level = _radioButtonLevel Then
                            sibling.IsRadioSelected = False
                        End If
                    Next

                    ' Selectăm nodul curent
                    CheckChildrenRecursive(it)
                    it.IsRadioSelected = True

                    RaiseEvent NodeRadioSelected(it, nodeOff)
                    Me.Invalidate()

                Else
                    ' --- CHECKBOX STANDARD ---
                    Dim newState As TreeCheckState = If(it.CheckState = TreeCheckState.Checked,
                                                 TreeCheckState.Unchecked,
                                                 TreeCheckState.Checked)
                    SetNodeStateWithPropagation(it, newState)
                    RaiseEvent NodeChecked(it)
                    Me.Invalidate()
                End If

                SelectSingle(it)
                If pSelectedItem IsNot pOldSelectedItem Then RaiseEvent NodeMouseDown(it, p_e)
                Return
            End If
        End If

        ' =================================================================
        ' 4. PRIORITATE DOI: SELECȚIE RÂND (TEXT / ICON)
        ' =================================================================
        ' Ctrl/Shift, grupul si amanarea strangerii lui stau in partiala .MultiSelect; aici
        ' ramane doar gestul. Cu MultiSelect stins face exact ce facea inainte.
        ApplyMouseSelection(it, p_e)
        RaiseEvent NodeMouseDown(it, p_e)

        ' =================================================================
        ' 5. PRIORITATE: RIGHT ICON CLICK
        ' =================================================================
        If it.RightIcon IsNot Nothing Then
            Dim scrollW As Integer = ScrollBarWidth 'If(Me.VerticalScroll.Visible, SystemInformation.VerticalScrollBarWidth, 0)
            ' Reconstituim dreptunghiul iconiței exact ca în Painting.vb
            Dim rIconRect As New Rectangle(Me.Width - _rightIconSize.Width - RightIconRightPaddingPx - scrollW,
                                           (it.Level * m_Indent) + Me.AutoScrollPosition.Y + (_itemHeight - _rightIconSize.Height) \ 2, ' Aici trebuie calculat Y-ul vizual, nu logic
                                           _rightIconSize.Width,
                                           _rightIconSize.Height)

            ' Nota: Calculul Y de mai sus e complex pentru ca OnMouseDown nu ne da Y-ul desenat direct.
            ' Mai simplu: stim ca e in dreapta. Verificam doar X-ul.
            ' Padding-ul e CITIT, nu presupus: era scris «6» aici, adică implicitul lui
            ' RightIconRightPaddingPx, deci zona de clic se despărțea de cea desenată de îndată ce
            ' cineva schimba proprietatea.
            Dim minX As Integer = Me.Width - _rightIconSize.Width - RightIconRightPaddingPx - scrollW

            If p_e.X >= minX AndAlso p_e.X <= (minX + _rightIconSize.Width) Then
                ' Aici ridici un eveniment special
                RaiseEvent RightIconClicked(it, p_e)
                'Return ' Oprim selecția rândului
            End If
        End If

        ' Selecția tocmai s-a mutat. Dacă eticheta plutitoare ieșise chiar peste rândul care a
        ' devenit selectat, o retragem — vezi FlyoutSelectedNode.
        EnsureCollapsedFlyoutStillAllowed()

        Me.Invalidate()
      Catch ex As Exception
        GlobalErrorLog.Write("AdvancedTreeControl.OnMouseDown", ex)
      End Try
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
      Try
        MyBase.OnMouseUp(e)

        ' Apăsarea s-a terminat fără să se depărteze: nu mai e nimic de tras de aici.
        _dragCandidate = Nothing

        ' Slice 0078-08: the release of a press that was refused goes with it.
        If _pressWhileLocked Then
            _pressWhileLocked = False
            Return
        End If

        ' Slice 0107: same for a right press refused because the row was not selected.
        If _rightPressIgnored Then
            _rightPressIgnored = False
            Return
        End If

        ' Un clic simplu in interiorul unui grup il stringe la randul apasat — ABIA acum, ca
        ' apasarea sa fi putut porni o tragere a intregului grup (vezi partiala .MultiSelect).
        SettlePendingSelection()

        Dim it = HitTestItem(e.Location)

        ' --- Logică Zonă Moartă ---
        If it IsNot Nothing Then
            Dim gridLeft As Integer = (it.Level * m_Indent) + Me.AutoScrollPosition.X + PaddingTreeStartPx
            If e.X < gridLeft Then
                it = Nothing
            End If
        End If
        ' --------------------------

        Dim expRect = GetExpanderRect(it)
        If expRect.Contains(e.Location) AndAlso it.Children.Count > 0 Then
            Return
        End If

        If Not Me.ReRaiseClickOnSameNode Then
            If pSelectedItem Is pOldSelectedItem AndAlso e.Button = MouseButtons.Left Then Return
        End If

        ' SCHIMBARE:
        ' Daca e activat RaiseLeftClickOnRightClick, se permite trigger-ul orice ar fi
        ' Daca NU e activat, atunci la Click Dreapta, daca nodul selectat NU e cel pe care am dat click,
        ' atunci se ridica trigger-ul left, orice ar fi, ca sa se selecteze nodul curent mai intai  
        'If Not RaiseLeftClickOnRightClick AndAlso e.Button = MouseButtons.Right Then
        '    If it IsNot Nothing AndAlso it IsNot pSelectedItem Then
        '        pSelectedItem = it
        '        RaiseEvent NodeMouseDown(it, New MouseEventArgs(MouseButtons.Left, 1, e.X, e.Y, 0))
        '    End If
        'End If

        If it IsNot Nothing Then
            ' ── TreeListView: detecteaza daca click-ul a cazut pe o coloana ─────────
            ' Mod static: doar randurile de pe ColumnsLevel au coloane; pe celelalte
            ' click-ul in zona X a coloanelor ramane click normal pe caption.
            If _treeListView AndAlso RowHasColumns(it) Then
                Try
                    Dim rowCols As List(Of ColumnDef) = GetRowColumns(it)
                    Dim colStartX As Integer = GetColumnStartX(rowCols)
                    Dim clickedColIdx As Integer = GetColumnAtX(e.X, rowCols, colStartX)
                    it.LastClickedColumnIndex = clickedColIdx
                    it.LastClickedColumnName = If(clickedColIdx >= 0 AndAlso clickedColIdx < rowCols.Count,
                                                   rowCols(clickedColIdx).Name, "")
                Catch
                    it.LastClickedColumnIndex = -1
                    it.LastClickedColumnName = ""
                End Try
            End If
            ' ─────────────────────────────────────────────────────────────────────────

            _pendingClickItem = it
            _pendingMouseArgs = e
            ClickDelayTimer.Start()
        End If
      Catch ex As Exception
        GlobalErrorLog.Write("AdvancedTreeControl.OnMouseUp", ex)
      End Try
    End Sub

    Protected Overrides Sub OnMouseDoubleClick(e As MouseEventArgs)
      Try
        MyBase.OnMouseDoubleClick(e)
        If _selectionLocked Then Return              ' slice 0078-08
        Dim it = HitTestItem(e.Location)
        If it Is Nothing Then Return

        ' --- 1. LOGICĂ ZONĂ MOARTĂ (Folosind constantele din AdvancedTreeControl.vb) ---
        If it IsNot Nothing Then
            ' Calculăm punctul de start exact ca în Painting.vb
            Dim gridLeft As Integer = (it.Level * m_Indent) + Me.AutoScrollPosition.X + PaddingTreeStartPx

            ' Considerăm zona activă începând de la linia expanderului/indentării
            ' Tot ce e în stânga alinierii nivelului este ignorat
            If e.X < gridLeft Then
                Return
            End If
        End If
        ' -------------------------------------------------------------------------------

        ' Dublu click oriunde pe rând face Toggle Expand
        If it.Children.Count > 0 OrElse it.LazyNode Then

            ' --- PROTECȚIE ROOT ---
            If it.Level = 0 AndAlso Not _RootExpander Then
                Return
            End If

            ' --- LOGICĂ LAZY LOAD (Interception și la Dublu Click) ---
            If it.LazyNode AndAlso it.Children.Count = 0 Then
                RaiseEvent RequestLazyLoad(Me, it)
                Return
            End If
            ' ---------------------------------------------------------

            it.Expanded = Not it.Expanded
            Me.Invalidate()
        End If

        ' Nu triggerează dublu click dacă e în zona moartă sau pe expander, dar dacă e dublu click pe text/icon, atunci da:
        If Not Me.IsPopupTree Then RaiseEvent NodeDoubleClicked(it, e)
      Catch ex As Exception
        GlobalErrorLog.Write("AdvancedTreeControl.OnMouseDoubleClick", ex)
      End Try
    End Sub

    Protected Overrides Sub OnMouseMove(p_e As MouseEventArgs)
      Try
        MyBase.OnMouseMove(p_e)

        ' Tragerea, dacă butonul stâng s-a depărtat destul de locul apăsării (felia 0048-04).
        ' MaybeBeginDrag intră în bucla MODALĂ a sistemului și se întoarce abia la aruncare
        ' sau la anulare — de-asta se iese aici: survolarea și eticheta de sub cursor descriu
        ' o stare de dinaintea buclei și nu mai au ce spune despre cea de acum.
        If MaybeBeginDrag(p_e.Location, p_e.Button) Then Return

        ' Subsolul își ia întâi partea (hover pe buton + eticheta plutitoare a arborelui strâns);
        ' cursorul în bandă înseamnă că niciun nod nu e survolat.
        If HandleFooterMouseMove(p_e.Location) Then
            If pHoveredItem IsNot Nothing Then
                pHoveredItem = Nothing
                HideAllTooltips()
                TooltipTimer.Stop()
                Me.Invalidate()
            End If
            ' Cursorul e în subsol: niciun buton de antet și nicio iconiță de nod nu mai e
            ' survolată. Ambele răspund False aici, deci steagurile se sting singure.
            UpdateHeaderButtonHover(p_e.Location)
            UpdateNodeRightIconHover(p_e.Location)
            _lastMouseX = p_e.X
            Return
        End If

        Dim it = HitTestItem(p_e.Location)

        ' --- Logică Zonă Moartă ---
        If it IsNot Nothing Then
            ' Folosim constanta PaddingTreeStartPx definită în AdvancedTreeControl.vb
            Dim gridLeft As Integer = (it.Level * m_Indent) + Me.AutoScrollPosition.X + PaddingTreeStartPx

            ' Opțional: Dacă vrei să ignori mouse-over chiar și pe indentare:
            ' Dim activeAreaStart As Integer = gridLeft ' Sau gridLeft + m_Indent

            If p_e.X < gridLeft Then
                it = Nothing
            End If
        End If
        ' --------------------------

        If it IsNot pHoveredItem Then
            pHoveredItem = it
            ResetTooltip(it, p_e.X)
            Me.Invalidate()
        ElseIf (_tooltipShowOnlyOnLeftIcon OrElse _tooltipShowOnlyOnRightIcon) AndAlso it IsNot Nothing _
               AndAlso Not TooltipTimer.Enabled _
               AndAlso TooltipPopupHandle = IntPtr.Zero Then
            ' Tooltip nu rulează și nu e vizibil — re-evaluăm zona iconului
            ' fără să oprim ceva activ (HideAllTooltips/Stop sunt în ResetTooltip,
            ' dar sunt inofensive dacă nu e nimic activ)
            ResetTooltip(it, p_e.X)
        End If

        ' Butoanele desenate de noi (antet + iconița din dreapta nodului) se aprind la survolare —
        ' vezi .ButtonHover. DUPĂ stabilirea lui pHoveredItem: plaja nodului depinde de el.
        UpdateHeaderButtonHover(p_e.Location)
        UpdateNodeRightIconHover(p_e.Location)

        ' Și stocăm întotdeauna X-ul curent (indiferent de hover change):
        _lastMouseX = p_e.X
      Catch ex As Exception
        GlobalErrorLog.Write("AdvancedTreeControl.OnMouseMove", ex)
      End Try
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        Try
            MyBase.OnMouseLeave(e)
            HandleFooterMouseLeave()
            ClearButtonHover()
            pHoveredItem = Nothing
            HideAllTooltips()
            TooltipTimer.Stop()
            Me.Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.OnMouseLeave", ex)
        End Try
    End Sub

    Protected Overrides Sub OnScroll(se As ScrollEventArgs)
        Try
            MyBase.OnScroll(se)
            If _isSearchMode Then PositionSearchTextBox()
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.OnScroll", ex)
        End Try
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        Try
            MyBase.OnResize(e)
            RememberExpandedWidth()       ' lățimea la care se întoarce butonul de strângere
            CancelCollapsedFlyout()       ' eticheta plutitoare nu supraviețuiește unei mutări
            RefreshScrollVisibility()     ' also re-places the bar inside the border frame
            If _isSearchMode Then PositionSearchTextBox()
            Me.Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.OnResize", ex)
        End Try
    End Sub

    Protected Overrides Sub OnMouseWheel(p_e As MouseEventArgs)
        Try
            Dim notches As Integer = p_e.Delta \ 120
            If notches = 0 Then Return
            If _nodeTooltip IsNot Nothing AndAlso _nodeTooltip.ScrollTable(-notches) Then Return
            HideAllTooltips()
            Dim headerOff As Integer = If(_headerVisible, _headerHeight, 0) +
                                   If(_isSearchMode, _searchBarHeight, 0)
            Dim viewport As Integer = Math.Max(1, Me.Height - headerOff - FooterOffset)
            Dim contentH As Integer = GetVisibleItems().Count * _itemHeight + PaddingTreeTopPx
            If contentH <= viewport Then Return

            Dim lines As Integer = SystemInformation.MouseWheelScrollLines
            Dim delta As Integer = -notches * lines * _itemHeight
            Dim maxVal As Integer = Math.Max(0, contentH - viewport)
            _vScroll.Value = Math.Max(0, Math.Min(_vScroll.Value + delta, maxVal))
            CancelCollapsedFlyout()   ' rândul de sub etichetă s-a mutat — eticheta n-o urmează
            Me.Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.OnMouseWheel", ex)
        End Try
    End Sub

End Class
