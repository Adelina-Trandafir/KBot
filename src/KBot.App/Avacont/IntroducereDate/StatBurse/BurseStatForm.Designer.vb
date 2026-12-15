Imports KBot.Controls

' «Stat burse» (slice BRS0-02): months and classes on the left; beneficiaries, absences and the statement on the right.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BurseStatForm
    Inherits Global.KBot.Theming.KBotModalForm

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim col_gridElevi_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridElevi_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridElevi_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridElevi_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridElevi_5 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridElevi_6 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridElevi_7 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridElevi_8 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridElevi_9 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridElevi_10 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridAbsente_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridAbsente_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridAbsente_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridAbsente_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridAbsente_5 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_10 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_5 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_6 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_7 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_8 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridStat_9 As KBotDataColumn = New KBotDataColumn()
        Dim item_navPagini_1 As KBotNavItem = New KBotNavItem()
        Dim item_navPagini_2 As KBotNavItem = New KBotNavItem()
        Dim item_navPagini_3 As KBotNavItem = New KBotNavItem()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        splitPagina = New SplitContainer()
        tree = New AdvancedTreeControl()
        pnlGrile = New Panel()
        gridElevi = New KBotDataView()
        gridAbsente = New KBotDataView()
        gridStat = New KBotDataView()
        tlyBare = New KBotTableLayoutPanel()
        btnAdauga = New Button()
        btnImport = New Button()
        btnSalveaza = New Button()
        btnCalculeaza = New Button()
        btnValideaza = New Button()
        btnRevizie = New Button()
        btnPreluare = New Button()
        btnExcel = New Button()
        btnNomenclatoare = New Button()
        navPagini = New KBotNavList()
        tlyFiltre = New KBotTableLayoutPanel()
        lblSubunitate = New KBotLabel()
        cmbSubunitate = New KBotComboBox()
        CType(splitPagina, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridElevi, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridAbsente, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridStat, ComponentModel.ISupportInitialize).BeginInit()
        CType(navPagini, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        splitPagina.Panel1.SuspendLayout()
        splitPagina.Panel2.SuspendLayout()
        splitPagina.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlCard, 0, 1)
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Margin = New Padding(0)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(1, 1)
        tlyMain.Name = "tlyMain"
        tlyMain.TabIndex = 0
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Fill
        capBar.Margin = New Padding(0)
        capBar.IconImage = My.Resources.Resources.cells
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = True
        capBar.ShowMinimize = False
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(400, 44)
        capBar.TabStop = False
        capBar.Text = "K-BOT — Stat burse"
        capBar.Name = "capBar"
        capBar.TabIndex = 1
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(splitPagina)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Margin = New Padding(0)
        pnlCard.Padding = New Padding(8, 6, 8, 6)
        pnlCard.Tag = "Card"
        pnlCard.Name = "pnlCard"
        pnlCard.TabIndex = 2
        '
        ' splitPagina
        '
        splitPagina.Panel1.Controls.Add(tree)
        splitPagina.Panel2.Controls.Add(pnlGrile)
        splitPagina.Panel2.Controls.Add(tlyBare)
        splitPagina.Panel2.Controls.Add(navPagini)
        splitPagina.Panel2.Controls.Add(tlyFiltre)
        splitPagina.Dock = DockStyle.Fill
        splitPagina.Margin = New Padding(0)
        splitPagina.FixedPanel = FixedPanel.Panel1
        splitPagina.Size = New Size(1262, 700)
        splitPagina.Panel1MinSize = 170
        splitPagina.Panel2MinSize = 500
        splitPagina.SplitterWidth = 6
        splitPagina.SplitterDistance = 230
        splitPagina.Name = "splitPagina"
        splitPagina.TabIndex = 3
        '
        ' tree
        '
        tree.Dock = DockStyle.Fill
        tree.Margin = New Padding(0)
        tree.FooterCaption = "Reîncarcă"
        tree.FooterRightIcon = My.Resources.Resources.Jonas_Rask_Danish_Royalty_Free_Refresh_32
        tree.FooterRightIconTooltip = "Citește din nou lunile, elevii și statul."
        tree.FooterTextAlign = ContentAlignment.MiddleRight
        tree.FooterVisible = True
        tree.Name = "tree"
        tree.TabIndex = 4
        '
        ' pnlGrile
        '
        pnlGrile.Controls.Add(gridElevi)
        pnlGrile.Controls.Add(gridAbsente)
        pnlGrile.Controls.Add(gridStat)
        pnlGrile.Dock = DockStyle.Fill
        pnlGrile.Margin = New Padding(0)
        pnlGrile.Name = "pnlGrile"
        pnlGrile.TabIndex = 5
        '
        ' gridElevi
        '
        col_gridElevi_2.AggregateFormatString = Nothing
        col_gridElevi_2.FormatString = Nothing
        col_gridElevi_2.HeaderText = "Clasa"
        col_gridElevi_2.Key = "clasa"
        col_gridElevi_2.OptionGroup = Nothing
        col_gridElevi_2.Width = 70
        col_gridElevi_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_2.ReadOnly = True
        col_gridElevi_2.TextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_2.ShowColumnFilter = True
        gridElevi.Columns.Add(col_gridElevi_2)
        col_gridElevi_1.AggregateFormatString = Nothing
        col_gridElevi_1.FormatString = Nothing
        col_gridElevi_1.HeaderText = "Elev"
        col_gridElevi_1.Key = "elev"
        col_gridElevi_1.OptionGroup = Nothing
        col_gridElevi_1.Width = 180
        col_gridElevi_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_1.ReadOnly = True
        col_gridElevi_1.ShowColumnFilter = True
        col_gridElevi_1.AllowGrouping = False
        col_gridElevi_1.Aggregate = KBotAggregate.Count
        col_gridElevi_1.MinWidth = 160
        gridElevi.Columns.Add(col_gridElevi_1)
        col_gridElevi_3.AggregateFormatString = Nothing
        col_gridElevi_3.FormatString = Nothing
        col_gridElevi_3.HeaderText = "Titular cont"
        col_gridElevi_3.Key = "titular"
        col_gridElevi_3.OptionGroup = Nothing
        col_gridElevi_3.WidthPercent = 20D
        col_gridElevi_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_3.ReadOnly = True
        col_gridElevi_3.ShowColumnFilter = True
        col_gridElevi_3.AllowGrouping = False
        col_gridElevi_3.MinWidth = 150
        gridElevi.Columns.Add(col_gridElevi_3)
        col_gridElevi_5.AggregateFormatString = Nothing
        col_gridElevi_5.FormatString = Nothing
        col_gridElevi_5.HeaderText = "Banca"
        col_gridElevi_5.Key = "banca"
        col_gridElevi_5.OptionGroup = Nothing
        col_gridElevi_5.WidthPercent = 15D
        col_gridElevi_5.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_5.ReadOnly = True
        col_gridElevi_5.ShowColumnFilter = True
        col_gridElevi_5.MinWidth = 110
        gridElevi.Columns.Add(col_gridElevi_5)
        col_gridElevi_4.AggregateFormatString = Nothing
        col_gridElevi_4.FormatString = Nothing
        col_gridElevi_4.HeaderText = "IBAN"
        col_gridElevi_4.Key = "iban"
        col_gridElevi_4.OptionGroup = Nothing
        col_gridElevi_4.WidthPercent = 15D
        col_gridElevi_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_4.ReadOnly = True
        col_gridElevi_4.MinWidth = 180
        gridElevi.Columns.Add(col_gridElevi_4)
        col_gridElevi_6.AggregateFormatString = Nothing
        col_gridElevi_6.FormatString = Nothing
        col_gridElevi_6.HeaderText = "Plată"
        col_gridElevi_6.Key = "plata"
        col_gridElevi_6.OptionGroup = Nothing
        col_gridElevi_6.Width = 80
        col_gridElevi_6.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_6.ReadOnly = True
        gridElevi.Columns.Add(col_gridElevi_6)
        col_gridElevi_7.AggregateFormatString = Nothing
        col_gridElevi_7.FormatString = Nothing
        col_gridElevi_7.HeaderText = "Burse"
        col_gridElevi_7.Key = "drepturi"
        col_gridElevi_7.OptionGroup = Nothing
        col_gridElevi_7.Width = 210
        col_gridElevi_7.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_7.ReadOnly = True
        gridElevi.Columns.Add(col_gridElevi_7)
        col_gridElevi_8.AggregateFormatString = Nothing
        col_gridElevi_8.FormatString = Nothing
        col_gridElevi_8.HeaderText = "Socială vara"
        col_gridElevi_8.Key = "vara"
        col_gridElevi_8.OptionGroup = Nothing
        col_gridElevi_8.Width = 110
        col_gridElevi_8.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_8.ColumnType = KBotColumnType.Combo
        col_gridElevi_8.ComboRequireExplicitSelection = True
        col_gridElevi_8.ComboDropDownWidth = 110
        gridElevi.Columns.Add(col_gridElevi_8)
        col_gridElevi_9.AggregateFormatString = Nothing
        col_gridElevi_9.FormatString = Nothing
        col_gridElevi_9.HeaderText = "Examen"
        col_gridElevi_9.Key = "examen"
        col_gridElevi_9.OptionGroup = Nothing
        col_gridElevi_9.Width = 110
        col_gridElevi_9.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridElevi_9.ColumnType = KBotColumnType.Combo
        col_gridElevi_9.ComboRequireExplicitSelection = True
        col_gridElevi_9.ComboDropDownWidth = 110
        gridElevi.Columns.Add(col_gridElevi_9)
        col_gridElevi_10.AggregateFormatString = Nothing
        col_gridElevi_10.FormatString = Nothing
        col_gridElevi_10.HeaderText = ""
        col_gridElevi_10.Key = "meniu"
        col_gridElevi_10.OptionGroup = Nothing
        col_gridElevi_10.Width = 34
        col_gridElevi_10.ColumnType = KBotColumnType.Button
        col_gridElevi_10.ButtonKind = KBotButtonKind.Options
        col_gridElevi_10.MinWidth = 34
        col_gridElevi_10.Resizable = False
        gridElevi.Columns.Add(col_gridElevi_10)
        gridElevi.Dock = DockStyle.Fill
        gridElevi.Margin = New Padding(0)
        gridElevi.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridElevi.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridElevi.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridElevi.EscapeCancelsRow = False
        gridElevi.RowHeight = 24
        gridElevi.ColumnFillMode = KBotFillMode.SpecificColumn
        gridElevi.FillColumnKey = "elev"
        gridElevi.EnableGrouping = True
        gridElevi.FooterVisible = True
        gridElevi.Name = "gridElevi"
        gridElevi.TabIndex = 6
        '
        ' gridAbsente
        '
        col_gridAbsente_1.AggregateFormatString = Nothing
        col_gridAbsente_1.FormatString = Nothing
        col_gridAbsente_1.HeaderText = "Elev"
        col_gridAbsente_1.Key = "elev"
        col_gridAbsente_1.OptionGroup = Nothing
        col_gridAbsente_1.Width = 230
        col_gridAbsente_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridAbsente_1.ReadOnly = True
        gridAbsente.Columns.Add(col_gridAbsente_1)
        col_gridAbsente_2.AggregateFormatString = Nothing
        col_gridAbsente_2.FormatString = Nothing
        col_gridAbsente_2.HeaderText = "Clasa"
        col_gridAbsente_2.Key = "clasa"
        col_gridAbsente_2.OptionGroup = Nothing
        col_gridAbsente_2.Width = 70
        col_gridAbsente_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridAbsente_2.ReadOnly = True
        col_gridAbsente_2.TextAlign = ContentAlignment.MiddleCenter
        gridAbsente.Columns.Add(col_gridAbsente_2)
        col_gridAbsente_3.AggregateFormatString = Nothing
        col_gridAbsente_3.FormatString = Nothing
        col_gridAbsente_3.HeaderText = "Absențe nemotivate"
        col_gridAbsente_3.Key = "nr"
        col_gridAbsente_3.OptionGroup = Nothing
        col_gridAbsente_3.Width = 140
        col_gridAbsente_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridAbsente_3.TextAlign = ContentAlignment.MiddleRight
        gridAbsente.Columns.Add(col_gridAbsente_3)
        col_gridAbsente_4.AggregateFormatString = Nothing
        col_gridAbsente_4.FormatString = Nothing
        col_gridAbsente_4.HeaderText = "Decizie"
        col_gridAbsente_4.Key = "decizie"
        col_gridAbsente_4.OptionGroup = Nothing
        col_gridAbsente_4.Width = 130
        col_gridAbsente_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridAbsente_4.ColumnType = KBotColumnType.Combo
        col_gridAbsente_4.ComboRequireExplicitSelection = True
        col_gridAbsente_4.ComboDropDownWidth = 130
        gridAbsente.Columns.Add(col_gridAbsente_4)
        col_gridAbsente_5.AggregateFormatString = Nothing
        col_gridAbsente_5.FormatString = Nothing
        col_gridAbsente_5.HeaderText = "Actul deciziei"
        col_gridAbsente_5.Key = "act"
        col_gridAbsente_5.OptionGroup = Nothing
        col_gridAbsente_5.Width = 220
        col_gridAbsente_5.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridAbsente.Columns.Add(col_gridAbsente_5)
        gridAbsente.Dock = DockStyle.Fill
        gridAbsente.Margin = New Padding(0)
        gridAbsente.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridAbsente.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridAbsente.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridAbsente.EscapeCancelsRow = False
        gridAbsente.RowHeight = 24
        gridAbsente.Visible = False
        gridAbsente.Name = "gridAbsente"
        gridAbsente.TabIndex = 7
        '
        ' gridStat
        '
        col_gridStat_1.AggregateFormatString = Nothing
        col_gridStat_1.FormatString = Nothing
        col_gridStat_1.HeaderText = "Elev"
        col_gridStat_1.Key = "elev"
        col_gridStat_1.OptionGroup = Nothing
        col_gridStat_1.Width = 220
        col_gridStat_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridStat_1.ReadOnly = True
        gridStat.Columns.Add(col_gridStat_1)
        col_gridStat_2.AggregateFormatString = Nothing
        col_gridStat_2.FormatString = Nothing
        col_gridStat_2.HeaderText = "Clasa"
        col_gridStat_2.Key = "clasa"
        col_gridStat_2.OptionGroup = Nothing
        col_gridStat_2.Width = 70
        col_gridStat_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridStat_2.ReadOnly = True
        col_gridStat_2.TextAlign = ContentAlignment.MiddleCenter
        gridStat.Columns.Add(col_gridStat_2)
        col_gridStat_3.AggregateFormatString = Nothing
        col_gridStat_3.FormatString = Nothing
        col_gridStat_3.HeaderText = "Bursa"
        col_gridStat_3.Key = "tip"
        col_gridStat_3.OptionGroup = Nothing
        col_gridStat_3.Width = 150
        col_gridStat_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridStat_3.ReadOnly = True
        gridStat.Columns.Add(col_gridStat_3)
        col_gridStat_4.AggregateFormatString = "N2"
        col_gridStat_4.FormatString = "N2"
        col_gridStat_4.HeaderText = "Cuantum"
        col_gridStat_4.Key = "cuantum"
        col_gridStat_4.OptionGroup = Nothing
        col_gridStat_4.Width = 90
        col_gridStat_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridStat_4.ReadOnly = True
        col_gridStat_4.ValueType = KBotValueType.Number
        col_gridStat_4.TextAlign = ContentAlignment.MiddleRight
        col_gridStat_4.Aggregate = KBotAggregate.Sum
        gridStat.Columns.Add(col_gridStat_4)
        col_gridStat_5.AggregateFormatString = Nothing
        col_gridStat_5.FormatString = Nothing
        col_gridStat_5.HeaderText = "Zile"
        col_gridStat_5.Key = "zile"
        col_gridStat_5.OptionGroup = Nothing
        col_gridStat_5.Width = 80
        col_gridStat_5.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridStat_5.ReadOnly = True
        col_gridStat_5.TextAlign = ContentAlignment.MiddleCenter
        gridStat.Columns.Add(col_gridStat_5)
        col_gridStat_6.AggregateFormatString = "N2"
        col_gridStat_6.FormatString = "N2"
        col_gridStat_6.HeaderText = "Sumă"
        col_gridStat_6.Key = "suma"
        col_gridStat_6.OptionGroup = Nothing
        col_gridStat_6.Width = 100
        col_gridStat_6.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridStat_6.ReadOnly = True
        col_gridStat_6.ValueType = KBotValueType.Number
        col_gridStat_6.TextAlign = ContentAlignment.MiddleRight
        col_gridStat_6.Aggregate = KBotAggregate.Sum
        gridStat.Columns.Add(col_gridStat_6)
        col_gridStat_7.AggregateFormatString = Nothing
        col_gridStat_7.FormatString = Nothing
        col_gridStat_7.HeaderText = "Plată"
        col_gridStat_7.Key = "plata"
        col_gridStat_7.OptionGroup = Nothing
        col_gridStat_7.Width = 80
        col_gridStat_7.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridStat_7.ReadOnly = True
        gridStat.Columns.Add(col_gridStat_7)
        col_gridStat_8.AggregateFormatString = Nothing
        col_gridStat_8.FormatString = Nothing
        col_gridStat_8.HeaderText = "Titular cont"
        col_gridStat_8.Key = "titular"
        col_gridStat_8.OptionGroup = Nothing
        col_gridStat_8.Width = 180
        col_gridStat_8.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridStat_8.ReadOnly = True
        gridStat.Columns.Add(col_gridStat_8)
        col_gridStat_9.AggregateFormatString = Nothing
        col_gridStat_9.FormatString = Nothing
        col_gridStat_9.HeaderText = "Explicație"
        col_gridStat_9.Key = "motiv"
        col_gridStat_9.OptionGroup = Nothing
        col_gridStat_9.Width = 380
        col_gridStat_9.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridStat_9.ReadOnly = True
        gridStat.Columns.Add(col_gridStat_9)
        col_gridStat_10.AggregateFormatString = Nothing
        col_gridStat_10.FormatString = Nothing
        col_gridStat_10.HeaderText = ""
        col_gridStat_10.Key = "valori"
        col_gridStat_10.OptionGroup = Nothing
        col_gridStat_10.Width = 34
        col_gridStat_10.ColumnType = KBotColumnType.Button
        col_gridStat_10.ButtonKind = KBotButtonKind.Options
        col_gridStat_10.MinWidth = 34
        col_gridStat_10.Resizable = False
        gridStat.Columns.Add(col_gridStat_10)
        gridStat.Dock = DockStyle.Fill
        gridStat.Margin = New Padding(0)
        gridStat.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridStat.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridStat.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridStat.EscapeCancelsRow = False
        gridStat.RowHeight = 24
        gridStat.FooterVisible = True
        gridStat.ReadOnlyGrid = True
        gridStat.Visible = False
        gridStat.Name = "gridStat"
        gridStat.TabIndex = 8
        '
        ' tlyBare
        '
        tlyBare.Controls.Add(btnAdauga, 1, 0)
        tlyBare.Controls.Add(btnImport, 2, 0)
        tlyBare.Controls.Add(btnSalveaza, 3, 0)
        tlyBare.Controls.Add(btnCalculeaza, 4, 0)
        tlyBare.Controls.Add(btnValideaza, 5, 0)
        tlyBare.Controls.Add(btnRevizie, 6, 0)
        tlyBare.Controls.Add(btnPreluare, 7, 0)
        tlyBare.Controls.Add(btnExcel, 8, 0)
        tlyBare.Controls.Add(btnNomenclatoare, 0, 0)
        tlyBare.ColumnCount = 10
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyBare.RowCount = 1
        tlyBare.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyBare.Margin = New Padding(0)
        tlyBare.AutoFitToTheme = False
        tlyBare.Padding = New Padding(0, 4, 0, 4)
        tlyBare.Size = New Size(600, 42)
        tlyBare.Dock = DockStyle.Top
        tlyBare.Name = "tlyBare"
        tlyBare.TabIndex = 9
        '
        ' btnAdauga
        '
        btnAdauga.AutoSize = True
        btnAdauga.FlatStyle = FlatStyle.Flat
        btnAdauga.Margin = New Padding(0, 0, 6, 0)
        btnAdauga.Padding = New Padding(10, 0, 10, 0)
        btnAdauga.Size = New Size(100, 34)
        btnAdauga.Text = "Adaugă"
        btnAdauga.UseVisualStyleBackColor = True
        btnAdauga.Name = "btnAdauga"
        btnAdauga.TabIndex = 10
        '
        ' btnImport
        '
        btnImport.AutoSize = True
        btnImport.FlatStyle = FlatStyle.Flat
        btnImport.Margin = New Padding(0, 0, 6, 0)
        btnImport.Padding = New Padding(10, 0, 10, 0)
        btnImport.Size = New Size(100, 34)
        btnImport.Text = "Importă lista"
        btnImport.UseVisualStyleBackColor = True
        btnImport.Name = "btnImport"
        btnImport.TabIndex = 12
        '
        ' btnSalveaza
        '
        btnSalveaza.AutoSize = True
        btnSalveaza.FlatStyle = FlatStyle.Flat
        btnSalveaza.Margin = New Padding(0, 0, 6, 0)
        btnSalveaza.Padding = New Padding(10, 0, 10, 0)
        btnSalveaza.Size = New Size(100, 34)
        btnSalveaza.Text = "Salvează absențele"
        btnSalveaza.UseVisualStyleBackColor = True
        btnSalveaza.Name = "btnSalveaza"
        btnSalveaza.TabIndex = 14
        '
        ' btnCalculeaza
        '
        btnCalculeaza.AutoSize = True
        btnCalculeaza.FlatStyle = FlatStyle.Flat
        btnCalculeaza.Margin = New Padding(0, 0, 6, 0)
        btnCalculeaza.Padding = New Padding(10, 0, 10, 0)
        btnCalculeaza.Size = New Size(100, 34)
        btnCalculeaza.Text = "Calculează"
        btnCalculeaza.UseVisualStyleBackColor = True
        btnCalculeaza.Name = "btnCalculeaza"
        btnCalculeaza.TabIndex = 15
        '
        ' btnValideaza
        '
        btnValideaza.AutoSize = True
        btnValideaza.FlatStyle = FlatStyle.Flat
        btnValideaza.Margin = New Padding(0, 0, 6, 0)
        btnValideaza.Padding = New Padding(10, 0, 10, 0)
        btnValideaza.Size = New Size(100, 34)
        btnValideaza.Text = "Validează"
        btnValideaza.UseVisualStyleBackColor = True
        btnValideaza.Name = "btnValideaza"
        btnValideaza.TabIndex = 16
        '
        ' btnRevizie
        '
        btnRevizie.AutoSize = True
        btnRevizie.FlatStyle = FlatStyle.Flat
        btnRevizie.Margin = New Padding(0, 0, 6, 0)
        btnRevizie.Padding = New Padding(10, 0, 10, 0)
        btnRevizie.Size = New Size(100, 34)
        btnRevizie.Text = "Revizie nouă"
        btnRevizie.UseVisualStyleBackColor = True
        btnRevizie.Name = "btnRevizie"
        btnRevizie.TabIndex = 17
        '
        ' btnPreluare
        '
        btnPreluare.AutoSize = True
        btnPreluare.FlatStyle = FlatStyle.Flat
        btnPreluare.Margin = New Padding(0, 0, 6, 0)
        btnPreluare.Padding = New Padding(10, 0, 10, 0)
        btnPreluare.Size = New Size(100, 34)
        btnPreluare.Text = "Preia în Burse"
        btnPreluare.UseVisualStyleBackColor = True
        btnPreluare.Name = "btnPreluare"
        btnPreluare.TabIndex = 18
        '
        ' btnExcel
        '
        btnExcel.AutoSize = True
        btnExcel.FlatStyle = FlatStyle.Flat
        btnExcel.Margin = New Padding(0, 0, 6, 0)
        btnExcel.Padding = New Padding(10, 0, 10, 0)
        btnExcel.Size = New Size(100, 34)
        btnExcel.Text = "Exportă în Excel"
        btnExcel.UseVisualStyleBackColor = True
        btnExcel.Name = "btnExcel"
        btnExcel.TabIndex = 19
        '
        ' btnNomenclatoare
        '
        btnNomenclatoare.AutoSize = True
        btnNomenclatoare.FlatStyle = FlatStyle.Flat
        btnNomenclatoare.Margin = New Padding(0, 0, 6, 0)
        btnNomenclatoare.Padding = New Padding(10, 0, 10, 0)
        btnNomenclatoare.Size = New Size(120, 34)
        btnNomenclatoare.Text = "Nomenclatoare"
        btnNomenclatoare.UseVisualStyleBackColor = True
        btnNomenclatoare.Name = "btnNomenclatoare"
        '
        ' navPagini
        '
        item_navPagini_1.AutoSize = True
        item_navPagini_1.Key = "elevi"
        item_navPagini_1.Text = "Beneficiari"
        navPagini.Items.Add(item_navPagini_1)
        item_navPagini_2.AutoSize = True
        item_navPagini_2.Key = "absente"
        item_navPagini_2.Text = "Absențe"
        navPagini.Items.Add(item_navPagini_2)
        item_navPagini_3.AutoSize = True
        item_navPagini_3.Key = "stat"
        item_navPagini_3.Text = "Stat de plată"
        navPagini.Items.Add(item_navPagini_3)
        navPagini.Dock = DockStyle.Top
        navPagini.Margin = New Padding(0)
        navPagini.Collapsible = False
        navPagini.ItemCornerRadius = 2
        navPagini.ItemGradient = 0
        navPagini.ItemPadding = New Padding(0)
        navPagini.Orientation = KBotNavOrientation.Horizontal
        navPagini.SelectedKey = "elevi"
        navPagini.Size = New Size(900, 30)
        navPagini.Name = "navPagini"
        navPagini.TabIndex = 21
        '
        ' tlyFiltre
        '
        tlyFiltre.Controls.Add(lblSubunitate, 0, 0)
        tlyFiltre.Controls.Add(cmbSubunitate, 1, 0)
        tlyFiltre.ColumnCount = 3
        tlyFiltre.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 90F))
        tlyFiltre.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 280F))
        tlyFiltre.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyFiltre.RowCount = 1
        tlyFiltre.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyFiltre.Margin = New Padding(0)
        tlyFiltre.AutoFitToTheme = False
        tlyFiltre.Dock = DockStyle.Top
        tlyFiltre.Size = New Size(900, 34)
        tlyFiltre.Name = "tlyFiltre"
        tlyFiltre.TabIndex = 22
        '
        ' lblSubunitate
        '
        lblSubunitate.Dock = DockStyle.Fill
        lblSubunitate.Margin = New Padding(0)
        lblSubunitate.Text = "Subunitate"
        lblSubunitate.TextAlign = ContentAlignment.MiddleLeft
        lblSubunitate.Name = "lblSubunitate"
        lblSubunitate.TabIndex = 25
        '
        ' cmbSubunitate
        '
        cmbSubunitate.Dock = DockStyle.Fill
        cmbSubunitate.Margin = New Padding(0, 3, 12, 3)
        cmbSubunitate.Editable = False
        cmbSubunitate.Name = "cmbSubunitate"
        cmbSubunitate.TabIndex = 26
        '
        ' BurseStatForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1280, 760)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(900, 520)
        Name = "BurseStatForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Stat burse"
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        splitPagina.Panel1.ResumeLayout(False)
        splitPagina.Panel2.ResumeLayout(False)
        CType(splitPagina, ComponentModel.ISupportInitialize).EndInit()
        splitPagina.ResumeLayout(False)
        CType(gridElevi, ComponentModel.ISupportInitialize).EndInit()
        CType(gridAbsente, ComponentModel.ISupportInitialize).EndInit()
        CType(gridStat, ComponentModel.ISupportInitialize).EndInit()
        CType(navPagini, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents splitPagina As SplitContainer
    Friend WithEvents tree As AdvancedTreeControl
    Friend WithEvents pnlGrile As Panel
    Friend WithEvents gridElevi As KBotDataView
    Friend WithEvents gridAbsente As KBotDataView
    Friend WithEvents gridStat As KBotDataView
    Friend WithEvents tlyBare As KBotTableLayoutPanel
    Friend WithEvents btnAdauga As Button
    Friend WithEvents btnImport As Button
    Friend WithEvents btnSalveaza As Button
    Friend WithEvents btnCalculeaza As Button
    Friend WithEvents btnValideaza As Button
    Friend WithEvents btnRevizie As Button
    Friend WithEvents btnPreluare As Button
    Friend WithEvents btnExcel As Button
    Friend WithEvents btnNomenclatoare As Button
    Friend WithEvents navPagini As KBotNavList
    Friend WithEvents tlyFiltre As KBotTableLayoutPanel
    Friend WithEvents lblSubunitate As KBotLabel
    Friend WithEvents cmbSubunitate As KBotComboBox
End Class
