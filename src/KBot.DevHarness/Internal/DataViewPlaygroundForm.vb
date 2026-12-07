Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

' Playground KBotDataView: fiecare comutator din panoul stânga scrie într-o proprietate a grilei
' și repictează live. Fiind KBotThemedForm, butoanele de temă re-tematizează și grila.
' Toți handlerii sunt boundary UI: loghează și ÎNGHIT (nu aruncă în bucla de mesaje).
Public NotInheritable Class DataViewPlaygroundForm

    Private ReadOnly _log As Action(Of String)
    Private ReadOnly _originalScheme As ThemeScheme
    Private _loading As Boolean = True     ' cât e True, sincronizarea controale→grilă e suspendată
    Private ReadOnly _stari As String() = {"Nou", "În lucru", "Definitivat", "Anulat"}
    ' Button-column test objects (slice 0085-02); owned here, released on close.
    Private _btnTestIcon As Bitmap
    Private _btnBigFont As Font

    Public Sub New(log As Action(Of String))
        _log = log
        _originalScheme = ThemeManager.Current
        InitializeComponent()
        cboAutoSize.Items.AddRange(New Object() {"None", "ToContent"})
        ' Pe coloană există și «Inherit» (implicitul), care nu are ce căuta pe grilă — de aceea
        ' lista asta e a ei, cu alt index decât cea de sus (vezi ColumnModeAt/IndexOfColumnMode).
        cboColAutoSize.Items.AddRange(New Object() {"Inherit (decide grila)", "None", "ToContent"})
        cboFill.Items.AddRange(New Object() {"None", "FirstColumn", "LastColumn", "Proportional"})
        cboRowCount.Items.AddRange(New Object() {"12", "200", "5000"})
        BuildColumns()
        SeedRows(12)
        PopulateColumnCombo()
        PopulateGroupCombos()
        SyncGridControls()
        PopulateButtonControls()
        _loading = False
        LoadColumnInspector()
        RefreshInfo()
    End Sub

    Private Sub OnClosedRestore(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _originalScheme IsNot Nothing AndAlso Not ReferenceEquals(ThemeManager.Current, _originalScheme) Then
            ThemeManager.SetScheme(_originalScheme)
        End If
        ReleaseButtonTestObjects()
    End Sub

    ' La terminarea redimensionării ferestrei layout-ul (deci și auto-hide) e complet: abia
    ' atunci info-ul e corect. Așa se vede live cum coloanele AutoHide dispar când îngustezi.
    Private Sub OnResizeEndRefresh(sender As Object, e As EventArgs) Handles MyBase.ResizeEnd
        RefreshInfo()
    End Sub

    ' ── Construcția grilei ───────────────────────────────────────────────────────
    Private Sub BuildColumns()
        grid.BeginUpdate()
        grid.AddColumn("nr", "Nr.", KBotColumnType.Text, 70)
        grid.AddColumn("cod", "Cod indicator", KBotColumnType.Text, 150)
        ' Slice DGV0-15: a WIDE column (wider than the filter menu), to see the menu as wide as the column.
        ' The others are narrower than 340 px, so their menu stays at the minimum width.
        grid.AddColumn("descr", "Descriere (coloană lată)", KBotColumnType.Text, 480)
        Dim stare = grid.AddColumn("stare", "Stare", KBotColumnType.Combo, 120)
        stare.ComboItems = New List(Of Object)(_stari)   ' forma sigură (String() nu e IList(Of Object))
        grid.AddColumn("activ", "Activ", KBotColumnType.CheckBox, 60)
        grid.AddColumn("optA", "Var. A", KBotColumnType.OptionButton, 70).OptionGroup = "varianta"
        grid.AddColumn("optB", "Var. B", KBotColumnType.OptionButton, 70).OptionGroup = "varianta"
        grid.AddColumn("det", "Detalii", KBotColumnType.Button, 100)
        Dim prg = grid.AddColumn("prog", "Execuție", KBotColumnType.ProgressBar, 140)
        prg.ProgressMin = 0 : prg.ProgressMax = 100
        For c As Integer = 0 To 5
            Dim col = grid.AddColumn("val" & c.ToString(), "Valoare " & c.ToString(),
                                     KBotColumnType.Text, 110)
            col.FormatString = "N2"
            col.TextAlign = ContentAlignment.MiddleRight
            ' Slice 0029: coloanele purtătoare de sume alimentează ACELAȘI agregat și în subsolul
            ' grilei, și în subsolurile de grup — un raport Access scrie «=Sum([x])» o dată.
            col.ValueType = KBotValueType.Number
            col.Aggregate = KBotAggregate.Sum
        Next
        grid.FooterVisible = True
        grid.FrozenColumnCount = 1
        grid.EndUpdate()
    End Sub

    ' Reîncarcă rândurile. O valoare deliberat FOARTE lată e pusă la rândul 300, ca diferența
    ' dintre AutoSizeSampleRows = 200 (o ratează) și 0 (o prinde) să fie vizibilă.
    Private Sub SeedRows(count As Integer)
        Try
            grid.BeginUpdate()
            grid.ClearRows()
            For r As Integer = 0 To count - 1
                Dim row = grid.AddRow()
                row("nr") = r + 1
                row("cod") = If(r = 300, "COD-FOARTE-LAT-" & New String("X"c, 40), "IND-" & (r + 1).ToString("D5"))
                row("descr") = "Descriere lungă a indicatorului " & (r + 1).ToString() & If(r Mod 2 = 0, " - cu detalii", "")
                row("stare") = _stari(r Mod _stari.Length)
                row("activ") = (r Mod 3 = 0)
                row("optA") = (r Mod 2 = 0)
                row("optB") = (r Mod 2 <> 0)
                row("prog") = (r * 13) Mod 101
                For c As Integer = 0 To 5
                    Dim v As Double = (r * 7.5 + c * 1.25)
                    row("val" & c.ToString()) = If(r Mod 7 = 0, -v, v)
                Next
            Next
            grid.EndUpdate()
        Catch ex As Exception
            GlobalErrorLog.Write("DataViewPlaygroundForm.SeedRows", ex)
        End Try
    End Sub

    Private Sub PopulateColumnCombo()
        cboColumn.Items.Clear()
        For Each c In grid.Columns
            cboColumn.Items.Add(c.HeaderText & "  [" & c.Key & "]")
        Next
        If cboColumn.Items.Count > 0 Then cboColumn.SelectedIndex = 0
    End Sub

    ' ── Formatare condiționată (ca să se VADĂ Enabled/disable la runtime) ────────
    Private Sub Grid_RowFormatting(sender As Object, e As KBotRowFormattingEventArgs) Handles grid.RowFormatting
        Dim s As Object = e.Row("stare")
        If s IsNot Nothing AndAlso String.Equals(s.ToString(), "Anulat", StringComparison.Ordinal) Then
            e.Enabled = False
        End If
    End Sub

    Private Sub Grid_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles grid.CellFormatting
        ' Slice 0085-03: borders decided for ONE cell (a red box on every 4th row of "cod").
        If chkCellBorderDemo.Checked AndAlso e.RowIndex Mod 4 = 0 AndAlso
           String.Equals(e.ColumnKey, "cod", StringComparison.Ordinal) Then
            e.Borders = KBotBorderSides.All
            e.BorderColor = Color.Red
        End If
        If Not e.ColumnKey.StartsWith("val", StringComparison.Ordinal) Then Return
        Dim v As Object = e.Value
        If v Is Nothing Then Return
        Dim d As Double
        If Double.TryParse(v.ToString(), d) AndAlso d < 0 Then
            e.ForeColor = ThemeManager.Current.Palette.ErrorColor
        End If
    End Sub

    ' Feedback vizibil ca butonul de comandă să fie testabil (butonul e acțiune, rămâne activ
    ' și cu ReadOnlyGrid). Boundary UI: loghează și înghite.
    Private Sub Grid_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles grid.ButtonClick
        Try
            lblInfo.Text = $"Buton «{e.ColumnKey}» apăsat pe rândul {e.RowIndex + 1}"
            _log($"ButtonClick: {e.ColumnKey} @ rând {e.RowIndex + 1}")
        Catch ex As Exception
            GlobalErrorLog.Write("DataViewPlaygroundForm.Grid_ButtonClick", ex)
        End Try
    End Sub

    ' ── Temă ─────────────────────────────────────────────────────────────────────
    Private Sub btnClassic_Click(sender As Object, e As EventArgs) Handles btnClassic.Click
        SwitchScheme(BuiltInSchemes.Classic())
    End Sub
    Private Sub btnDark_Click(sender As Object, e As EventArgs) Handles btnDark.Click
        SwitchScheme(BuiltInSchemes.Dark())
    End Sub
    Private Sub btnModern_Click(sender As Object, e As EventArgs) Handles btnModern.Click
        SwitchScheme(BuiltInSchemes.Modern())
    End Sub
    Private Sub SwitchScheme(scheme As ThemeScheme)
        Try
            ThemeManager.SetScheme(scheme)
            _log("temă → " & scheme.Name)
            RefreshInfo()
        Catch ex As Exception
            GlobalErrorLog.Write("DataViewPlaygroundForm.SwitchScheme", ex)
        End Try
    End Sub

    ' ── Comutatoare grid-wide ────────────────────────────────────────────────────
    Private Sub cboAutoSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAutoSize.SelectedIndexChanged
        Apply(Sub() grid.AutoSizeColumnsMode = CType(cboAutoSize.SelectedIndex, KBotAutoSizeMode))
    End Sub
    Private Sub cboFill_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFill.SelectedIndexChanged
        Apply(Sub() grid.ColumnFillMode = CType(cboFill.SelectedIndex, KBotFillMode))
    End Sub
    Private Sub numSample_ValueChanged(sender As Object, e As EventArgs) Handles numSample.ValueChanged
        Apply(Sub() grid.AutoSizeSampleRows = CInt(numSample.Value))
    End Sub
    Private Sub numFrozen_ValueChanged(sender As Object, e As EventArgs) Handles numFrozen.ValueChanged
        Apply(Sub() grid.FrozenColumnCount = CInt(numFrozen.Value))
    End Sub
    Private Sub numRowH_ValueChanged(sender As Object, e As EventArgs) Handles numRowH.ValueChanged
        Apply(Sub() grid.RowHeight = CInt(numRowH.Value))
    End Sub
    Private Sub numHeaderH_ValueChanged(sender As Object, e As EventArgs) Handles numHeaderH.ValueChanged
        Apply(Sub() grid.HeaderHeight = CInt(numHeaderH.Value))
    End Sub
    Private Sub chkHeader_CheckedChanged(sender As Object, e As EventArgs) Handles chkHeader.CheckedChanged
        Apply(Sub() grid.ShowHeader = chkHeader.Checked)
    End Sub
    Private Sub chkAlt_CheckedChanged(sender As Object, e As EventArgs) Handles chkAlt.CheckedChanged
        Apply(Sub() grid.AlternatingRows = chkAlt.Checked)
    End Sub
    ' Slice DGV0-12 / DGV0-15: the value columns get a common title above them (two-row header);
    ' the filter menu must open under both rows.
    Private Sub chkHeaderGroup_CheckedChanged(sender As Object, e As EventArgs) Handles chkHeaderGroup.CheckedChanged
        Apply(Sub()
                  For k_i As Integer = 0 To 5
                      grid.Column("val" & k_i.ToString()).HeaderGroup = If(chkHeaderGroup.Checked, "Sume", String.Empty)
                  Next
              End Sub)
    End Sub
    Private Sub chkReadOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkReadOnly.CheckedChanged
        Apply(Sub() grid.ReadOnlyGrid = chkReadOnly.Checked)
    End Sub
    Private Sub btnClearFilters_Click(sender As Object, e As EventArgs) Handles btnClearFilters.Click
        Apply(Sub() grid.ClearAllFilters())
    End Sub
    Private Sub btnAutoSize_Click(sender As Object, e As EventArgs) Handles btnAutoSize.Click
        Apply(Sub() grid.AutoSizeColumns())
    End Sub
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Apply(Sub() grid.ResetColumnSizing())
    End Sub
    Private Sub cboRowCount_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboRowCount.SelectedIndexChanged
        Apply(Sub() SeedRows(Integer.Parse(CStr(cboRowCount.SelectedItem))))
    End Sub

    ' ── Grupare (slice 0029) ─────────────────────────────────────────────────────
    '
    ' Cele două combo-uri sunt cele două niveluri. «(fără)» pe primul stinge gruparea cu totul;
    ' «(fără)» pe al doilea lasă un singur nivel. Coloanele bune de grupat sunt cele cu puține
    ' valori distincte (Stare, Activ) — pe «Cod indicator» ar ieși un grup per rând, care e chiar
    ' demonstrația că gruparea nu e o sortare.
    Private Sub PopulateGroupCombos()
        For Each cbo As ComboBox In New ComboBox() {cboGroup1, cboGroup2}
            cbo.Items.Clear()
            cbo.Items.Add("(fără)")
            For Each c In grid.Columns
                cbo.Items.Add(c.HeaderText & "  [" & c.Key & "]")
            Next
            cbo.SelectedIndex = 0
        Next
    End Sub

    ' Cheia coloanei alese într-un combo de grupare, sau Nothing pentru «(fără)».
    Private Function GroupKeyOf(cbo As ComboBox) As String
        Dim i As Integer = cbo.SelectedIndex - 1          ' indexul 0 e «(fără)»
        If i < 0 OrElse i >= grid.Columns.Count Then Return Nothing
        Return grid.Columns(i).Key
    End Function

    Private Sub cboGroup1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboGroup1.SelectedIndexChanged
        Apply(AddressOf RebuildGrouping)
    End Sub

    Private Sub cboGroup2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboGroup2.SelectedIndexChanged
        Apply(AddressOf RebuildGrouping)
    End Sub

    Private Sub chkGroupHeaderAgg_CheckedChanged(sender As Object, e As EventArgs) Handles chkGroupHeaderAgg.CheckedChanged
        Apply(AddressOf ApplyGroupOptions)
    End Sub

    Private Sub chkGroupFooterAgg_CheckedChanged(sender As Object, e As EventArgs) Handles chkGroupFooterAgg.CheckedChanged
        Apply(AddressOf ApplyGroupOptions)
    End Sub

    Private Sub chkGroupCollapsed_CheckedChanged(sender As Object, e As EventArgs) Handles chkGroupCollapsed.CheckedChanged
        Apply(AddressOf ApplyGroupOptions)
    End Sub

    Private Sub chkFooter_CheckedChanged(sender As Object, e As EventArgs) Handles chkFooter.CheckedChanged
        Apply(Sub() grid.FooterVisible = chkFooter.Checked)
    End Sub

    Private Sub btnCollapseAll_Click(sender As Object, e As EventArgs) Handles btnCollapseAll.Click
        Apply(Sub() grid.CollapseAllGroups())
    End Sub

    Private Sub btnExpandAll_Click(sender As Object, e As EventArgs) Handles btnExpandAll.Click
        Apply(Sub() grid.ExpandAllGroups())
    End Sub

    ' Reconstruiește nivelurile din cele două combo-uri. Se reface lista întreagă, nu se peticește:
    ' ordinea elementelor E ierarhia, iar o mutare parțială ar lăsa nivelurile în altă ordine decât
    ' cea din panou.
    Private Sub RebuildGrouping()
        grid.Groups.Clear()
        For Each cbo As ComboBox In New ComboBox() {cboGroup1, cboGroup2}
            Dim cheie As String = GroupKeyOf(cbo)
            If cheie Is Nothing Then Continue For
            grid.Groups.Add(New KBotGroupLevel(cheie, KBotSortDirection.Ascending))
        Next
        ApplyGroupOptions()
    End Sub

    Private Sub ApplyGroupOptions()
        For Each nivel In grid.Groups
            nivel.ShowHeaderAggregates = chkGroupHeaderAgg.Checked
            nivel.ShowFooterAggregates = chkGroupFooterAgg.Checked
            nivel.CollapsedByDefault = chkGroupCollapsed.Checked
        Next
    End Sub

    ' ── Inspector de coloană ─────────────────────────────────────────────────────
    Private Sub cboColumn_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboColumn.SelectedIndexChanged
        LoadColumnInspector()
    End Sub
    Private Sub chkColVisible_CheckedChanged(sender As Object, e As EventArgs) Handles chkColVisible.CheckedChanged
        ApplyColumn()
    End Sub
    Private Sub chkColEnabled_CheckedChanged(sender As Object, e As EventArgs) Handles chkColEnabled.CheckedChanged
        ApplyColumn()
    End Sub
    Private Sub chkColReadOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkColReadOnly.CheckedChanged
        ApplyColumn()
    End Sub
    Private Sub chkColAutoHide_CheckedChanged(sender As Object, e As EventArgs) Handles chkColAutoHide.CheckedChanged
        ApplyColumn()
    End Sub
    Private Sub chkColFilterable_CheckedChanged(sender As Object, e As EventArgs) Handles chkColFilterable.CheckedChanged
        ApplyColumn()
    End Sub
    Private Sub cboColAutoSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboColAutoSize.SelectedIndexChanged
        ApplyColumn()
    End Sub
    Private Sub numColWidth_ValueChanged(sender As Object, e As EventArgs) Handles numColWidth.ValueChanged
        ApplyColumn()
    End Sub
    Private Sub numColMin_ValueChanged(sender As Object, e As EventArgs) Handles numColMin.ValueChanged
        ApplyColumn()
    End Sub
    Private Sub numColMax_ValueChanged(sender As Object, e As EventArgs) Handles numColMax.ValueChanged
        ApplyColumn()
    End Sub

    Private Function SelectedColumn() As KBotDataColumn
        Dim i As Integer = cboColumn.SelectedIndex
        If i < 0 OrElse i >= grid.Columns.Count Then Return Nothing
        Return grid.Columns(i)
    End Function

    Private Sub LoadColumnInspector()
        Dim col = SelectedColumn()
        If col IsNot Nothing Then
            _loading = True
            Try
                chkColVisible.Checked = (col.Visible <> KBotColumnVisibility.Hidden)
                chkColEnabled.Checked = col.Enabled
                chkColReadOnly.Checked = col.[ReadOnly]
                chkColAutoHide.Checked = col.AutoHide
                chkColFilterable.Checked = col.ShowColumnFilter
                cboColAutoSize.SelectedIndex = IndexOfColumnMode(col.AutoSizeMode)
                SetNum(numColWidth, col.Width)
                SetNum(numColMin, col.MinWidth)
                ' MaxWidth = Integer.MaxValue (sau peste raza numericului) => 0 «neplafonat».
                SetNum(numColMax, If(col.MaxWidth > CInt(numColMax.Maximum), 0, col.MaxWidth))
                ' Slice 0085-03: the column's cell borders.
                ' The constructor selects the first column BEFORE PopulateButtonControls fills this list (the
                ' inspector is loaded again right after it), so an empty list is skipped, not an error.
                If cboCellBorderColor.Items.Count > 0 Then
                    cboCellBorderColor.SelectedIndex = IndexOfCellBorderColor(col.CellBorderColor)
                End If
                chkCellBorderLeft.Checked = (col.CellBorders And KBotBorderSides.Left) <> 0
                chkCellBorderTop.Checked = (col.CellBorders And KBotBorderSides.Top) <> 0
                chkCellBorderRight.Checked = (col.CellBorders And KBotBorderSides.Right) <> 0
                chkCellBorderBottom.Checked = (col.CellBorders And KBotBorderSides.Bottom) <> 0
            Finally
                _loading = False
            End Try
        End If
        UpdateDependentControls()
    End Sub

    ' Activează/dezactivează controalele care NU au efect în starea curentă, ca panoul să
    ' reflecte DOAR combinațiile valide (ex. eșantionul contează doar la ToContent).
    Private Sub UpdateDependentControls()
        Dim toContent As Boolean = (grid.AutoSizeColumnsMode = KBotAutoSizeMode.ToContent)
        Dim hasFill As Boolean = (grid.ColumnFillMode <> KBotFillMode.None)

        ' Eșantionarea alimentează DOAR trecerea de măsurare la conținut.
        lblSample.Enabled = toContent
        numSample.Enabled = toContent

        ' Înălțimea antetului n-are efect dacă antetul e ascuns.
        lblHeaderH.Enabled = grid.ShowHeader
        numHeaderH.Enabled = grid.ShowHeader

        ' AutoSizeColumns() e no-op în modul pur manual (None + None fără umplere).
        btnAutoSize.Enabled = toContent OrElse hasFill
        ' ResetColumnSizing() (curăță UserSized => re-măsoară) contează doar la ToContent.
        btnReset.Enabled = toContent

        ' Lățimea manuală a coloanei e suprascrisă de măsurare => editabilă doar când coloana
        ' SELECTATĂ nu se măsoară. Se întreabă modul EFECTIV (al coloanei, altfel al grilei):
        ' de când coloana bate grila, steagul grilei singur ar minți în ambele sensuri.
        Dim colToContent As Boolean = SelectedColumnSizesToContent()
        lblColWidth.Enabled = Not colToContent
        numColWidth.Enabled = Not colToContent

        ' ReadOnly are efect doar pe coloane editabile / comutabile (nu Button/ProgressBar).
        Dim col = SelectedColumn()
        chkColReadOnly.Enabled = col IsNot Nothing AndAlso
            (col.ColumnType = KBotColumnType.Text OrElse col.ColumnType = KBotColumnType.Combo OrElse
             col.ColumnType = KBotColumnType.CheckBox OrElse col.ColumnType = KBotColumnType.OptionButton)

        ' Filtrarea nu se poate aprinde pe Button / ProgressBar (setarea ARUNCĂ) — bifa se stinge
        ' aici, ca bancul să arate regula, nu s-o descopere printr-o excepție.
        chkColFilterable.Enabled = col IsNot Nothing AndAlso
            col.ColumnType <> KBotColumnType.Button AndAlso col.ColumnType <> KBotColumnType.ProgressBar
    End Sub

    ' Lista coloanei începe cu «Inherit», deci indexul ei NU e valoarea enum-ului (Inherit = -1).
    Private Shared Function ColumnModeAt(index As Integer) As KBotAutoSizeMode
        Select Case index
            Case 1 : Return KBotAutoSizeMode.None
            Case 2 : Return KBotAutoSizeMode.ToContent
            Case Else : Return KBotAutoSizeMode.Inherit
        End Select
    End Function

    Private Shared Function IndexOfColumnMode(mode As KBotAutoSizeMode) As Integer
        Select Case mode
            Case KBotAutoSizeMode.None : Return 1
            Case KBotAutoSizeMode.ToContent : Return 2
            Case Else : Return 0
        End Select
    End Function

    ' Modul EFECTIV al coloanei selectate: al ei dacă și-a spus părerea, altfel al grilei.
    Private Function SelectedColumnSizesToContent() As Boolean
        Dim col = SelectedColumn()
        Dim mode As KBotAutoSizeMode = If(col Is Nothing OrElse col.AutoSizeMode = KBotAutoSizeMode.Inherit,
                                          grid.AutoSizeColumnsMode, col.AutoSizeMode)
        Return mode = KBotAutoSizeMode.ToContent
    End Function

    Private Sub ApplyColumn()
        If _loading Then Return
        Dim col = SelectedColumn()
        If col Is Nothing Then Return
        Try
            col.MinWidth = CInt(numColMin.Value)
            col.MaxWidth = If(numColMax.Value = 0D, Integer.MaxValue, CInt(numColMax.Value))
            col.Width = CInt(numColWidth.Value)
            col.Visible = If(chkColVisible.Checked, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
            col.Enabled = chkColEnabled.Checked
            col.[ReadOnly] = chkColReadOnly.Checked
            col.AutoHide = chkColAutoHide.Checked
            col.ShowColumnFilter = chkColFilterable.Checked
            col.AutoSizeMode = ColumnModeAt(cboColAutoSize.SelectedIndex)
            col.CellBorderColor = CellBorderColorAt(cboCellBorderColor.SelectedIndex)
            Dim k_sides As KBotBorderSides = KBotBorderSides.None
            If chkCellBorderLeft.Checked Then k_sides = k_sides Or KBotBorderSides.Left
            If chkCellBorderTop.Checked Then k_sides = k_sides Or KBotBorderSides.Top
            If chkCellBorderRight.Checked Then k_sides = k_sides Or KBotBorderSides.Right
            If chkCellBorderBottom.Checked Then k_sides = k_sides Or KBotBorderSides.Bottom
            col.CellBorders = k_sides
            grid.AutoSizeColumns()     ' modelul coloanei nu are back-reference => forțăm trecerea
            RefreshInfo()
            UpdateDependentControls()  ' re-evaluează activările (fără a rescrie valorile în curs de editare)
        Catch ex As Exception
            GlobalErrorLog.Write("DataViewPlaygroundForm.ApplyColumn", ex)
        End Try
    End Sub

    ' -- Button column "det" (slice 0085-02) ------------------------------------------
    ' Every switch in the "Button column" section writes into the Button* properties of the
    ' "det" column and the grid repaints live: caption, test icon, face / border colour, the four
    ' border sides, alignment, size, margin, padding and font.

    ' Cell border colours offered in the inspector (index 0 = Empty = the theme's grid line).
    Private Shared Function CellBorderColorAt(k_index As Integer) As Color
        Select Case k_index
            Case 1 : Return Color.Transparent
            Case 2 : Return Color.Red
            Case 3 : Return Color.RoyalBlue
            Case 4 : Return Color.DarkGreen
            Case Else : Return Color.Empty
        End Select
    End Function

    Private Shared Function IndexOfCellBorderColor(k_color As Color) As Integer
        For k_i As Integer = 1 To 4
            If CellBorderColorAt(k_i) = k_color Then Return k_i
        Next
        Return 0
    End Function

    Private Sub CellBorder_Changed(sender As Object, e As EventArgs) Handles _
        cboCellBorderColor.SelectedIndexChanged, chkCellBorderLeft.CheckedChanged,
        chkCellBorderTop.CheckedChanged, chkCellBorderRight.CheckedChanged,
        chkCellBorderBottom.CheckedChanged
        ApplyColumn()
    End Sub

    Private Sub chkCellBorderDemo_CheckedChanged(sender As Object, e As EventArgs) Handles chkCellBorderDemo.CheckedChanged
        Apply(Sub() grid.Invalidate())
    End Sub

    Private Sub PopulateButtonControls()
        cboCellBorderColor.Items.AddRange(New Object() {"Empty (grid line colour)", "Transparent", "Red", "RoyalBlue", "DarkGreen"})
        cboCellBorderColor.SelectedIndex = 0
        cboBtnBack.Items.AddRange(New Object() {"Empty (theme)", "Transparent (flat)", "LightGoldenrodYellow", "LightGreen"})
        cboBtnBorderColor.Items.AddRange(New Object() {"Empty (theme)", "Transparent (none)", "Red", "RoyalBlue"})
        cboBtnAlign.Items.AddRange([Enum].GetNames(GetType(ContentAlignment)))
        cboBtnFont.Items.AddRange(New Object() {"Not set (grid font)", "Segoe UI 14 bold"})
        cboBtnBack.SelectedIndex = 0
        cboBtnBorderColor.SelectedIndex = 0
        cboBtnAlign.SelectedIndex = cboBtnAlign.Items.IndexOf(ContentAlignment.MiddleCenter.ToString())
        cboBtnFont.SelectedIndex = 0
    End Sub

    Private Sub ButtonOption_Changed(sender As Object, e As EventArgs) Handles _
        txtBtnText.TextChanged, chkBtnImage.CheckedChanged, cboBtnBack.SelectedIndexChanged,
        cboBtnBorderColor.SelectedIndexChanged, chkBtnBorderLeft.CheckedChanged,
        chkBtnBorderTop.CheckedChanged, chkBtnBorderRight.CheckedChanged,
        chkBtnBorderBottom.CheckedChanged, cboBtnAlign.SelectedIndexChanged,
        numBtnSizeW.ValueChanged, numBtnSizeH.ValueChanged, numBtnMarginX.ValueChanged,
        numBtnMarginY.ValueChanged, numBtnPadX.ValueChanged, numBtnPadY.ValueChanged,
        cboBtnFont.SelectedIndexChanged
        Apply(AddressOf ApplyButtonOptions)
    End Sub

    Private Sub ApplyButtonOptions()
        Dim k_col As KBotDataColumn = grid.Column("det")
        k_col.ButtonText = txtBtnText.Text
        k_col.ButtonImage = If(chkBtnImage.Checked, TestIcon(), Nothing)

        Select Case cboBtnBack.SelectedIndex
            Case 1 : k_col.ButtonBackColor = Color.Transparent
            Case 2 : k_col.ButtonBackColor = Color.LightGoldenrodYellow
            Case 3 : k_col.ButtonBackColor = Color.LightGreen
            Case Else : k_col.ButtonBackColor = Color.Empty
        End Select
        Select Case cboBtnBorderColor.SelectedIndex
            Case 1 : k_col.ButtonBorderColor = Color.Transparent
            Case 2 : k_col.ButtonBorderColor = Color.Red
            Case 3 : k_col.ButtonBorderColor = Color.RoyalBlue
            Case Else : k_col.ButtonBorderColor = Color.Empty
        End Select

        Dim k_sides As KBotBorderSides = KBotBorderSides.None
        If chkBtnBorderLeft.Checked Then k_sides = k_sides Or KBotBorderSides.Left
        If chkBtnBorderTop.Checked Then k_sides = k_sides Or KBotBorderSides.Top
        If chkBtnBorderRight.Checked Then k_sides = k_sides Or KBotBorderSides.Right
        If chkBtnBorderBottom.Checked Then k_sides = k_sides Or KBotBorderSides.Bottom
        k_col.ButtonBorders = k_sides

        k_col.ButtonAlign = CType([Enum].Parse(GetType(ContentAlignment), CStr(cboBtnAlign.SelectedItem)), ContentAlignment)
        k_col.ButtonSize = New Size(CInt(numBtnSizeW.Value), CInt(numBtnSizeH.Value))
        Dim k_mx As Integer = CInt(numBtnMarginX.Value)
        Dim k_my As Integer = CInt(numBtnMarginY.Value)
        k_col.ButtonMargin = New Padding(k_mx, k_my, k_mx, k_my)
        Dim k_px As Integer = CInt(numBtnPadX.Value)
        Dim k_py As Integer = CInt(numBtnPadY.Value)
        k_col.ButtonPadding = New Padding(k_px, k_py, k_px, k_py)

        If cboBtnFont.SelectedIndex = 1 Then
            If _btnBigFont Is Nothing Then _btnBigFont = New Font("Segoe UI", 14.0F, FontStyle.Bold)
            k_col.ButtonFont = _btnBigFont
        Else
            k_col.ButtonFont = Nothing
        End If
    End Sub

    ' A small blue disc with a white plus, drawn once: the playground ships no image files.
    Private Function TestIcon() As Bitmap
        If _btnTestIcon Is Nothing Then
            Dim k_bmp As New Bitmap(16, 16)
            Using k_g As Graphics = Graphics.FromImage(k_bmp)
                k_g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                k_g.FillEllipse(Brushes.SteelBlue, 0, 0, 15, 15)
                Using k_pen As New Pen(Color.White, 2.0F)
                    k_g.DrawLine(k_pen, 8, 4, 8, 11)
                    k_g.DrawLine(k_pen, 4, 8, 11, 8)
                End Using
            End Using
            _btnTestIcon = k_bmp
        End If
        Return _btnTestIcon
    End Function

    ' The column must let go of the image / font before they are disposed, or a late repaint
    ' would draw with a dead object.
    Private Sub ReleaseButtonTestObjects()
        Try
            Dim k_col As KBotDataColumn = grid.Column("det")
            k_col.ButtonImage = Nothing
            k_col.ButtonFont = Nothing
            _btnTestIcon?.Dispose()
            _btnTestIcon = Nothing
            _btnBigFont?.Dispose()
            _btnBigFont = Nothing
        Catch ex As Exception
            GlobalErrorLog.Write("DataViewPlaygroundForm.ReleaseButtonTestObjects", ex)
        End Try
    End Sub

    ' ── Ajutoare ─────────────────────────────────────────────────────────────────
    ' Aplică o schimbare grid-wide (suprimată în timpul încărcării), apoi reîmprospătează info.
    Private Sub Apply(action As Action)
        If _loading Then Return
        Try
            action()
            RefreshInfo()
            ' O schimbare grid-wide poate re-măsura lățimile și schimba ce controale au sens:
            ' reîncarcă inspectorul (valori) + re-evaluează activările.
            LoadColumnInspector()
        Catch ex As Exception
            GlobalErrorLog.Write("DataViewPlaygroundForm.Apply", ex)
        End Try
    End Sub

    Private Sub SyncGridControls()
        cboAutoSize.SelectedIndex = CInt(grid.AutoSizeColumnsMode)
        cboFill.SelectedIndex = CInt(grid.ColumnFillMode)
        SetNum(numSample, grid.AutoSizeSampleRows)
        SetNum(numFrozen, grid.FrozenColumnCount)
        SetNum(numRowH, grid.RowHeight)
        SetNum(numHeaderH, grid.HeaderHeight)
        chkHeader.Checked = grid.ShowHeader
        chkAlt.Checked = grid.AlternatingRows
        chkReadOnly.Checked = grid.ReadOnlyGrid
        chkFooter.Checked = grid.FooterVisible
        cboRowCount.SelectedIndex = 0
    End Sub

    Private Shared Sub SetNum(n As NumericUpDown, value As Integer)
        Dim v As Decimal = value
        If v < n.Minimum Then v = n.Minimum
        If v > n.Maximum Then v = n.Maximum
        n.Value = v
    End Sub

    ' Rezumat live: câte coloane AFIȘATE (efectiv), câte ascunse automat, Σlățimi vs lățimea
    ' client (util pentru fill/overflow/auto-hide). „Afișate” = IsEffectivelyVisible.
    Private Sub RefreshInfo()
        Dim shownN As Integer = 0
        Dim autoHiddenN As Integer = 0
        Dim sumW As Integer = 0
        For Each c In grid.Columns
            If c.IsEffectivelyVisible Then
                shownN += 1
                sumW += c.Width
            ElseIf c.Visible = KBotColumnVisibility.Visible Then
                autoHiddenN += 1     ' vizibilă pentru caller, dar ascunsă automat (nu încape)
            End If
        Next
        Dim hidden As String = If(autoHiddenN > 0, $" • {autoHiddenN} ascunse auto", String.Empty)
        Dim grupuri As String = If(grid.IsGrouped, $" • {grid.GroupCount():N0} grupuri", String.Empty)
        lblInfo.Text = $"{grid.RowCount:N0} rânduri{grupuri} • {shownN} col. afișate{hidden} • Σlățimi={sumW}px • client={grid.ClientSize.Width}px"
    End Sub
End Class
