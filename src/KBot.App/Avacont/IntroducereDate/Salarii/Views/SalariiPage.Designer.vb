Imports KBot.Controls

' «Salarii» page (slice AV03-04; the Access forms Salarii2015 and, AV03-06, Salarii2019): the tree of the pay rolls on the left; on the right the
' the ANG grid, then the VA / PC / PN grid of the chosen article under a horizontal list of the three kinds (AV03-12).
' A saved pay roll has a bar on top (AV03-06): «Stat Salarii» / «Operatii Contabile», the second one filling the same two grids with the operations
' of a document, picked on the right of the bar.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SalariiPage
    Inherits Global.KBot.Theming.KBotThemedUserControl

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
        Dim colAngStare As KBotDataColumn = New KBotDataColumn()
        Dim colAngClsf As KBotDataColumn = New KBotDataColumn()
        Dim colAngExpl As KBotDataColumn = New KBotDataColumn()
        Dim colAngContD As KBotDataColumn = New KBotDataColumn()
        Dim colAngPartD As KBotDataColumn = New KBotDataColumn()
        Dim colAngContC As KBotDataColumn = New KBotDataColumn()
        Dim colAngPartC As KBotDataColumn = New KBotDataColumn()
        Dim colAngStat As KBotDataColumn = New KBotDataColumn()
        Dim colAngSuma As KBotDataColumn = New KBotDataColumn()
        Dim colLinStare As KBotDataColumn = New KBotDataColumn()
        Dim colLinClsf As KBotDataColumn = New KBotDataColumn()
        Dim colLinExpl As KBotDataColumn = New KBotDataColumn()
        Dim colLinContD As KBotDataColumn = New KBotDataColumn()
        Dim colLinPartD As KBotDataColumn = New KBotDataColumn()
        Dim colLinContC As KBotDataColumn = New KBotDataColumn()
        Dim colLinPartC As KBotDataColumn = New KBotDataColumn()
        Dim colLinStat As KBotDataColumn = New KBotDataColumn()
        Dim colLinSuma As KBotDataColumn = New KBotDataColumn()
        Dim itemStat As KBotNavItem = New KBotNavItem()
        Dim itemOperatii As KBotNavItem = New KBotNavItem()
        Dim itemAng As KBotNavItem = New KBotNavItem()
        Dim itemVa As KBotNavItem = New KBotNavItem()
        Dim itemPc As KBotNavItem = New KBotNavItem()
        Dim itemPn As KBotNavItem = New KBotNavItem()
        tips = New KBotToolTip(components)
        tlyRadacina = New KBotTableLayoutPanel()
        treeState = New AdvancedTreeControl()
        pnlDreapta = New Panel()
        tlyAng = New KBotTableLayoutPanel()
        navAng = New KBotNavList()
        navDocAng = New KBotNavList()
        navDocFel = New KBotNavList()
        tlyTotaluri = New KBotTableLayoutPanel()
        tlySus = New KBotTableLayoutPanel()
        navVedere = New KBotNavList()
        navDoc = New KBotNavList()
        tlyPagina = New KBotTableLayoutPanel()
        gridAng = New KBotDataView()
        lblArticol = New KBotLabel()
        tlyFeluri = New KBotTableLayoutPanel()
        navFel = New KBotNavList()
        gridLinii = New KBotDataView()
        lblTotaluri = New KBotLabel()
        tlyJos = New KBotTableLayoutPanel()
        chkZecimale = New KBotCheckBox()
        lblStare = New KBotLabel()
        btnLasate = New KBotButton()
        tlyRadacina.SuspendLayout()
        pnlDreapta.SuspendLayout()
        tlyAng.SuspendLayout()
        CType(navAng, ComponentModel.ISupportInitialize).BeginInit()
        CType(navDocAng, ComponentModel.ISupportInitialize).BeginInit()
        CType(navDocFel, ComponentModel.ISupportInitialize).BeginInit()
        tlyTotaluri.SuspendLayout()
        tlySus.SuspendLayout()
        CType(navVedere, ComponentModel.ISupportInitialize).BeginInit()
        CType(navDoc, ComponentModel.ISupportInitialize).BeginInit()
        tlyPagina.SuspendLayout()
        CType(gridAng, ComponentModel.ISupportInitialize).BeginInit()
        tlyFeluri.SuspendLayout()
        CType(navFel, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridLinii, ComponentModel.ISupportInitialize).BeginInit()
        tlyJos.SuspendLayout()
        SuspendLayout()
        '
        ' tlyRadacina
        '
        tlyRadacina.AutoFitToTheme = False
        tlyRadacina.ColumnCount = 2
        tlyRadacina.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 440F))
        tlyRadacina.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyRadacina.Controls.Add(treeState, 0, 0)
        tlyRadacina.Controls.Add(pnlDreapta, 1, 0)
        tlyRadacina.Dock = DockStyle.Fill
        tlyRadacina.Location = New Point(0, 0)
        tlyRadacina.Margin = New Padding(0)
        tlyRadacina.Name = "tlyRadacina"
        tlyRadacina.RowCount = 1
        tlyRadacina.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyRadacina.ScaleAbsoluteStyles = False
        tlyRadacina.Size = New Size(1685, 900)
        tlyRadacina.TabIndex = 0
        '
        ' treeState
        '
        treeState.Dock = DockStyle.Fill
        treeState.HeaderCaption = " STATE DE SALARII"
        treeState.HeaderVisible = True
        treeState.Indent = 14
        treeState.PaddingIconGap = 8
        treeState.PaddingTreeEnd = 10
        treeState.LeftIconSize = New Size(16, 16)
        treeState.Location = New Point(0, 0)
        treeState.Margin = New Padding(0, 0, 6, 0)
        treeState.Name = "treeState"
        treeState.RightIconSize = New Size(16, 16)
        treeState.Size = New Size(434, 900)
        treeState.TabIndex = 0
        '
        ' pnlDreapta
        '
        pnlDreapta.Controls.Add(tlyPagina)
        pnlDreapta.Controls.Add(tlySus)
        pnlDreapta.Controls.Add(tlyAng)
        pnlDreapta.Dock = DockStyle.Fill
        pnlDreapta.Location = New Point(440, 0)
        pnlDreapta.Margin = New Padding(0)
        pnlDreapta.Name = "pnlDreapta"
        pnlDreapta.Size = New Size(1245, 900)
        pnlDreapta.TabIndex = 1
        '
        ' tlyAng
        '
        tlyAng.AutoFitToTheme = False
        tlyAng.ColumnCount = 2
        tlyAng.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 220F))
        tlyAng.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyAng.Controls.Add(navAng, 0, 0)
        tlyAng.Controls.Add(navDocAng, 1, 0)
        tlyAng.Dock = DockStyle.Top
        tlyAng.Location = New Point(0, 0)
        tlyAng.Margin = New Padding(0)
        tlyAng.Name = "tlyAng"
        tlyAng.RowCount = 1
        tlyAng.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyAng.ScaleAbsoluteStyles = False
        tlyAng.Size = New Size(1245, 45)
        tlyAng.TabIndex = 0
        '
        ' navAng
        '
        navAng.Dock = DockStyle.Fill
        navAng.FooterBorderVisible = False
        navAng.IconSize = 16
        navAng.ItemCornerRadius = 2
        navAng.ItemPadding = New Padding(3)
        itemAng.AutoSize = True
        itemAng.Image = My.Resources.Resources.Ang
        itemAng.Key = "ang"
        itemAng.Text = "Angajamente"
        navAng.Items.Add(itemAng)
        navAng.SelectedKey = "ang"
        navAng.Location = New Point(0, 0)
        navAng.Margin = New Padding(0)
        navAng.Name = "navAng"
        navAng.Orientation = KBotNavOrientation.Horizontal
        navAng.Size = New Size(220, 44)
        navAng.TabIndex = 0
        '
        ' navDocAng
        '
        navDocAng.Dock = DockStyle.Fill
        navDocAng.FooterBorderVisible = False
        navDocAng.IconSize = 16
        navDocAng.ItemCornerRadius = 2
        navDocAng.ItemPadding = New Padding(3, 3, 0, 3)
        navDocAng.ItemSidePadding = 4
        navDocAng.BoldItems = True
        navDocAng.Location = New Point(220, 0)
        navDocAng.Margin = New Padding(0)
        navDocAng.Name = "navDocAng"
        navDocAng.Orientation = KBotNavOrientation.Horizontal
        navDocAng.Size = New Size(1025, 44)
        navDocAng.TabIndex = 1
        '
        ' tlySus
        '
        tlySus.AutoFitToTheme = False
        tlySus.ColumnCount = 2
        tlySus.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 360F))
        tlySus.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlySus.Controls.Add(navVedere, 0, 0)
        tlySus.Controls.Add(navDoc, 1, 0)
        tlySus.Dock = DockStyle.Top
        tlySus.Location = New Point(0, 0)
        tlySus.Margin = New Padding(0)
        tlySus.Name = "tlySus"
        tlySus.RowCount = 1
        tlySus.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlySus.ScaleAbsoluteStyles = False
        tlySus.Size = New Size(1245, 45)
        tlySus.TabIndex = 0
        tlySus.Visible = False
        '
        ' navVedere
        '
        navVedere.Dock = DockStyle.Fill
        navVedere.FooterBorderVisible = False
        navVedere.ItemCornerRadius = 2
        navVedere.ItemPadding = New Padding(3)
        itemStat.AutoSize = True
        itemStat.Key = "stat"
        itemStat.Text = "Stat Salarii"
        itemOperatii.AutoSize = True
        itemOperatii.Key = "op"
        itemOperatii.Text = "Operații Contabile"
        navVedere.Items.Add(itemStat)
        navVedere.Items.Add(itemOperatii)
        navVedere.Location = New Point(0, 0)
        navVedere.Margin = New Padding(0)
        navVedere.Name = "navVedere"
        navVedere.Orientation = KBotNavOrientation.Horizontal
        navVedere.Size = New Size(360, 45)
        navVedere.TabIndex = 0
        '
        ' navDoc
        '
        navDoc.Dock = DockStyle.Fill
        navDoc.FooterBorderVisible = False
        navDoc.ItemCornerRadius = 2
        navDoc.ItemPadding = New Padding(3)
        navDoc.Location = New Point(360, 0)
        navDoc.Margin = New Padding(0)
        navDoc.Name = "navDoc"
        navDoc.Orientation = KBotNavOrientation.Horizontal
        navDoc.Size = New Size(885, 45)
        navDoc.TabIndex = 1
        '
        ' tlyPagina
        '
        tlyPagina.AutoFitToTheme = False
        tlyPagina.ColumnCount = 1
        tlyPagina.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyPagina.Controls.Add(gridAng, 0, 0)
        tlyPagina.Controls.Add(tlyFeluri, 0, 1)
        tlyPagina.Controls.Add(gridLinii, 0, 2)
        tlyPagina.Controls.Add(tlyTotaluri, 0, 3)
        tlyPagina.Controls.Add(tlyJos, 0, 4)
        tlyPagina.Dock = DockStyle.Fill
        tlyPagina.Location = New Point(0, 0)
        tlyPagina.Margin = New Padding(0)
        tlyPagina.Name = "tlyPagina"
        tlyPagina.RowCount = 5
        tlyPagina.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        tlyPagina.RowStyles.Add(New RowStyle(SizeType.Absolute, 48F))
        tlyPagina.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        tlyPagina.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tlyPagina.RowStyles.Add(New RowStyle(SizeType.Absolute, 48F))
        tlyPagina.ScaleAbsoluteStyles = False
        tlyPagina.Size = New Size(1245, 900)
        tlyPagina.TabIndex = 1
        '
        ' gridAng
        '
        gridAng.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridAng.BackColor = SystemColors.Window
        gridAng.ColumnFillMode = KBotFillMode.SpecificColumn
        colAngStare.AggregateFormatString = Nothing
        colAngStare.FormatString = Nothing
        colAngStare.HeaderText = ""
        colAngStare.HeaderTooltip = "Verde: operațiile acoperă suma. Portocaliu: numai o parte. Roșu: operațiile trec de sumă. Rândul cu eroare are semnul ei."
        colAngStare.Key = "stare"
        colAngStare.OptionGroup = Nothing
        colAngStare.ReadOnly = True
        colAngStare.TextAlign = ContentAlignment.MiddleCenter
        colAngStare.CellPadding = New Padding(2, 0, 2, 0)
        colAngStare.MinWidth = 24
        colAngStare.MaxWidth = 30
        colAngStare.WidthPercent = New Decimal(New Integer() {4, 0, 0, 0})
        colAngClsf.AggregateFormatString = Nothing
        colAngClsf.FormatString = Nothing
        colAngClsf.HeaderText = "Articol"
        colAngClsf.HeaderTextAlign = ContentAlignment.MiddleCenter
        colAngClsf.Key = "clsf"
        colAngClsf.OptionGroup = Nothing
        colAngClsf.ReadOnly = True
        colAngClsf.TextAlign = ContentAlignment.MiddleCenter
        colAngClsf.MinWidth = 62
        colAngClsf.WidthPercent = New Decimal(New Integer() {9, 0, 0, 0})
        colAngClsf.CellPadding = New Padding(2, 0, 2, 0)
        colAngExpl.AggregateFormatString = Nothing
        colAngExpl.FormatString = Nothing
        colAngExpl.HeaderText = "Explicație operație"
        colAngExpl.HeaderTextAlign = ContentAlignment.MiddleCenter
        colAngExpl.Key = "explicatie"
        colAngExpl.OptionGroup = Nothing
        colAngExpl.ReadOnly = True
        colAngExpl.Width = 120
        colAngExpl.CellPadding = New Padding(2, 0, 2, 0)
        colAngContD.AggregateFormatString = Nothing
        colAngContD.FormatString = Nothing
        colAngContD.HeaderText = "Cont debit"
        colAngContD.HeaderTextAlign = ContentAlignment.MiddleCenter
        colAngContD.Key = "contd"
        colAngContD.OptionGroup = Nothing
        colAngContD.ReadOnly = True
        colAngContD.TextAlign = ContentAlignment.MiddleCenter
        colAngContD.MinWidth = 100
        colAngContD.WidthPercent = New Decimal(New Integer() {24, 0, 0, 0})
        colAngContD.CellPadding = New Padding(2, 0, 2, 0)
        colAngPartD.AggregateFormatString = Nothing
        colAngPartD.FormatString = Nothing
        colAngPartD.HeaderText = "P.D."
        colAngPartD.HeaderTooltip = "Partener debit (codul)."
        colAngPartD.HeaderTextAlign = ContentAlignment.MiddleCenter
        colAngPartD.Key = "partd"
        colAngPartD.OptionGroup = Nothing
        colAngPartD.ReadOnly = True
        colAngPartD.TextAlign = ContentAlignment.MiddleCenter
        colAngPartD.CellPadding = New Padding(2, 0, 2, 0)
        colAngPartD.MinWidth = 36
        colAngPartD.MaxWidth = 60
        colAngPartD.WidthPercent = New Decimal(New Integer() {65, 0, 0, 65536})
        colAngContC.AggregateFormatString = Nothing
        colAngContC.FormatString = Nothing
        colAngContC.HeaderText = "Cont credit"
        colAngContC.HeaderTextAlign = ContentAlignment.MiddleCenter
        colAngContC.Key = "contc"
        colAngContC.OptionGroup = Nothing
        colAngContC.ReadOnly = True
        colAngContC.TextAlign = ContentAlignment.MiddleCenter
        colAngContC.MinWidth = 100
        colAngContC.WidthPercent = New Decimal(New Integer() {24, 0, 0, 0})
        colAngContC.CellPadding = New Padding(2, 0, 2, 0)
        colAngPartC.AggregateFormatString = Nothing
        colAngPartC.FormatString = Nothing
        colAngPartC.HeaderText = "P.C."
        colAngPartC.HeaderTooltip = "Partener credit (codul)."
        colAngPartC.HeaderTextAlign = ContentAlignment.MiddleCenter
        colAngPartC.Key = "partc"
        colAngPartC.OptionGroup = Nothing
        colAngPartC.ReadOnly = True
        colAngPartC.TextAlign = ContentAlignment.MiddleCenter
        colAngPartC.CellPadding = New Padding(2, 0, 2, 0)
        colAngPartC.MinWidth = 36
        colAngPartC.MaxWidth = 60
        colAngPartC.WidthPercent = New Decimal(New Integer() {65, 0, 0, 65536})
        colAngSuma.Aggregate = KBotAggregate.Sum
        colAngSuma.AggregateFormatString = Nothing
        colAngSuma.DecimalPlaces = 0
        colAngSuma.Format = KBotFormat.Standard
        colAngSuma.FormatString = Nothing
        colAngSuma.HeaderText = "Valoare"
        colAngSuma.HeaderTextAlign = ContentAlignment.MiddleCenter
        colAngSuma.Key = "suma"
        colAngSuma.OptionGroup = Nothing
        colAngSuma.TextAlign = ContentAlignment.MiddleRight
        colAngSuma.ValueType = KBotValueType.Number
        colAngSuma.MinWidth = 80
        colAngSuma.WidthPercent = New Decimal(New Integer() {13, 0, 0, 0})
        colAngSuma.CellPadding = New Padding(2, 0, 2, 0)
        colAngStat.Aggregate = KBotAggregate.Sum
        colAngStat.AggregateFormatString = Nothing
        colAngStat.DecimalPlaces = 0
        colAngStat.Format = KBotFormat.Standard
        colAngStat.FormatString = Nothing
        colAngStat.HeaderText = "Ștat"
        colAngStat.HeaderTextAlign = ContentAlignment.MiddleCenter
        colAngStat.Key = "stat"
        colAngStat.OptionGroup = Nothing
        colAngStat.ReadOnly = True
        colAngStat.TextAlign = ContentAlignment.MiddleRight
        colAngStat.ValueType = KBotValueType.Number
        colAngStat.Visible = KBotColumnVisibility.Hidden
        colAngStat.CellPadding = New Padding(2, 0, 2, 0)
        colAngStat.MinWidth = 70
        colAngStat.WidthPercent = New Decimal(New Integer() {11, 0, 0, 0})
        gridAng.Columns.Add(colAngStare)
        gridAng.Columns.Add(colAngClsf)
        gridAng.Columns.Add(colAngExpl)
        gridAng.Columns.Add(colAngContD)
        gridAng.Columns.Add(colAngPartD)
        gridAng.Columns.Add(colAngContC)
        gridAng.Columns.Add(colAngPartC)
        gridAng.Columns.Add(colAngStat)
        gridAng.Columns.Add(colAngSuma)
        gridAng.Dock = DockStyle.Fill
        gridAng.FillColumnKey = "explicatie"
        gridAng.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridAng.FooterCaption = "Total stat de plată"
        gridAng.FooterVisible = True
        gridAng.Location = New Point(0, 0)
        gridAng.Margin = New Padding(0)
        gridAng.Name = "gridAng"
        gridAng.Size = New Size(1245, 384)
        gridAng.TabIndex = 0
        '
        ' tlyFeluri
        '
        tlyFeluri.AutoFitToTheme = False
        tlyFeluri.ColumnCount = 2
        tlyFeluri.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 440F))
        tlyFeluri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyFeluri.Controls.Add(navFel, 0, 0)
        tlyFeluri.Controls.Add(navDocFel, 1, 0)
        tlyFeluri.Dock = DockStyle.Fill
        tlyFeluri.Location = New Point(0, 384)
        tlyFeluri.Margin = New Padding(0, 4, 0, 0)
        tlyFeluri.Name = "tlyFeluri"
        tlyFeluri.RowCount = 1
        tlyFeluri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyFeluri.ScaleAbsoluteStyles = False
        tlyFeluri.Size = New Size(1685, 44)
        tlyFeluri.TabIndex = 1
        '
        ' navFel
        '
        navFel.Dock = DockStyle.Fill
        navFel.FooterBorderVisible = False
        navFel.IconSize = 16
        navFel.ItemCornerRadius = 2
        navFel.ItemPadding = New Padding(3)
        itemVa.AutoSize = True
        itemVa.Image = My.Resources.Resources.retineri
        itemVa.Key = "VA"
        itemVa.Text = "Rețineri"
        itemPc.AutoSize = True
        itemPc.Image = My.Resources.Resources.card
        itemPc.Key = "PC"
        itemPc.Text = "Plată Card"
        itemPn.AutoSize = True
        itemPn.Image = My.Resources.Resources.numerar
        itemPn.Key = "PN"
        itemPn.Text = "Numerar"
        navFel.Items.Add(itemVa)
        navFel.Items.Add(itemPc)
        navFel.Items.Add(itemPn)
        navFel.Location = New Point(0, 0)
        navFel.Margin = New Padding(0)
        navFel.Name = "navFel"
        navFel.Orientation = KBotNavOrientation.Horizontal
        navFel.Size = New Size(560, 44)
        navFel.TabIndex = 0
        tips.SetToolTipHeader(navFel, "Rândurile articolului")
        tips.SetToolTipText(navFel, "Tastele din grile: R = Rețineri, V = Plată Card, N = Numerar.")
        '
        ' lblArticol
        '
        lblArticol.BorderWidth = 0
        lblArticol.Dock = DockStyle.Fill
        lblArticol.Font = New Font("Calibri", 10F, FontStyle.Bold)
        lblArticol.Location = New Point(560, 0)
        lblArticol.Margin = New Padding(0)
        lblArticol.Name = "lblArticol"
        lblArticol.Size = New Size(1125, 44)
        lblArticol.TabIndex = 1
        lblArticol.TextAlign = ContentAlignment.MiddleLeft
        '
        ' navDocFel
        '
        navDocFel.Dock = DockStyle.Fill
        navDocFel.FooterBorderVisible = False
        navDocFel.IconSize = 16
        navDocFel.ItemCornerRadius = 2
        navDocFel.ItemPadding = New Padding(3, 3, 0, 3)
        navDocFel.ItemSidePadding = 4
        navDocFel.BoldItems = True
        navDocFel.Location = New Point(440, 0)
        navDocFel.Margin = New Padding(0)
        navDocFel.Name = "navDocFel"
        navDocFel.Orientation = KBotNavOrientation.Horizontal
        navDocFel.Size = New Size(805, 44)
        navDocFel.TabIndex = 1
        '
        ' gridLinii
        '
        gridLinii.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridLinii.BackColor = SystemColors.Window
        gridLinii.ColumnFillMode = KBotFillMode.SpecificColumn
        colLinStare.AggregateFormatString = Nothing
        colLinStare.FormatString = Nothing
        colLinStare.HeaderText = ""
        colLinStare.HeaderTooltip = "Verde: operațiile acoperă suma. Portocaliu: numai o parte. Roșu: operațiile trec de sumă. Rândul cu eroare are semnul ei."
        colLinStare.Key = "stare"
        colLinStare.OptionGroup = Nothing
        colLinStare.ReadOnly = True
        colLinStare.TextAlign = ContentAlignment.MiddleCenter
        colLinStare.CellPadding = New Padding(2, 0, 2, 0)
        colLinStare.MinWidth = 24
        colLinStare.MaxWidth = 30
        colLinStare.WidthPercent = New Decimal(New Integer() {4, 0, 0, 0})
        colLinExpl.AggregateFormatString = Nothing
        colLinExpl.FormatString = Nothing
        colLinExpl.HeaderText = "Explicație operație"
        colLinExpl.HeaderTextAlign = ContentAlignment.MiddleCenter
        colLinExpl.Key = "explicatie"
        colLinExpl.OptionGroup = Nothing
        colLinExpl.ReadOnly = True
        colLinExpl.Width = 120
        colLinExpl.CellPadding = New Padding(2, 0, 2, 0)
        colLinContD.AggregateFormatString = Nothing
        colLinContD.FormatString = Nothing
        colLinContD.HeaderText = "Cont debit"
        colLinContD.HeaderTextAlign = ContentAlignment.MiddleCenter
        colLinContD.Key = "contd"
        colLinContD.OptionGroup = Nothing
        colLinContD.ReadOnly = True
        colLinContD.TextAlign = ContentAlignment.MiddleCenter
        colLinContD.MinWidth = 100
        colLinContD.WidthPercent = New Decimal(New Integer() {26, 0, 0, 0})
        colLinContD.CellPadding = New Padding(2, 0, 2, 0)
        colLinPartD.AggregateFormatString = Nothing
        colLinPartD.FormatString = Nothing
        colLinPartD.HeaderText = "P.D."
        colLinPartD.HeaderTooltip = "Partener debit (codul)."
        colLinPartD.HeaderTextAlign = ContentAlignment.MiddleCenter
        colLinPartD.Key = "partd"
        colLinPartD.OptionGroup = Nothing
        colLinPartD.ReadOnly = True
        colLinPartD.TextAlign = ContentAlignment.MiddleCenter
        colLinPartD.CellPadding = New Padding(2, 0, 2, 0)
        colLinPartD.MinWidth = 36
        colLinPartD.MaxWidth = 60
        colLinPartD.WidthPercent = New Decimal(New Integer() {65, 0, 0, 65536})
        colLinContC.AggregateFormatString = Nothing
        colLinContC.FormatString = Nothing
        colLinContC.HeaderText = "Cont credit"
        colLinContC.HeaderTextAlign = ContentAlignment.MiddleCenter
        colLinContC.Key = "contc"
        colLinContC.OptionGroup = Nothing
        colLinContC.ReadOnly = True
        colLinContC.TextAlign = ContentAlignment.MiddleCenter
        colLinContC.MinWidth = 100
        colLinContC.WidthPercent = New Decimal(New Integer() {26, 0, 0, 0})
        colLinContC.CellPadding = New Padding(2, 0, 2, 0)
        colLinPartC.AggregateFormatString = Nothing
        colLinPartC.FormatString = Nothing
        colLinPartC.HeaderText = "P.C."
        colLinPartC.HeaderTooltip = "Partener credit (codul)."
        colLinPartC.HeaderTextAlign = ContentAlignment.MiddleCenter
        colLinPartC.Key = "partc"
        colLinPartC.OptionGroup = Nothing
        colLinPartC.ReadOnly = True
        colLinPartC.TextAlign = ContentAlignment.MiddleCenter
        colLinPartC.CellPadding = New Padding(2, 0, 2, 0)
        colLinPartC.MinWidth = 36
        colLinPartC.MaxWidth = 60
        colLinPartC.WidthPercent = New Decimal(New Integer() {65, 0, 0, 65536})
        colLinSuma.AggregateFormatString = Nothing
        colLinSuma.DecimalPlaces = 0
        colLinSuma.Format = KBotFormat.Standard
        colLinSuma.FormatString = Nothing
        colLinSuma.HeaderText = "Valoare"
        colLinSuma.HeaderTextAlign = ContentAlignment.MiddleCenter
        colLinSuma.Key = "suma"
        colLinSuma.OptionGroup = Nothing
        colLinSuma.TextAlign = ContentAlignment.MiddleRight
        colLinSuma.ValueType = KBotValueType.Number
        colLinSuma.MinWidth = 80
        colLinSuma.WidthPercent = New Decimal(New Integer() {13, 0, 0, 0})
        colLinSuma.CellPadding = New Padding(2, 0, 2, 0)
        colLinClsf.AggregateFormatString = Nothing
        colLinClsf.FormatString = Nothing
        colLinClsf.HeaderText = "Articol"
        colLinClsf.HeaderTextAlign = ContentAlignment.MiddleCenter
        colLinClsf.Key = "clsf"
        colLinClsf.OptionGroup = Nothing
        colLinClsf.ReadOnly = True
        colLinClsf.TextAlign = ContentAlignment.MiddleCenter
        colLinClsf.Visible = KBotColumnVisibility.Hidden
        colLinClsf.CellPadding = New Padding(2, 0, 2, 0)
        colLinClsf.MinWidth = 62
        colLinClsf.WidthPercent = New Decimal(New Integer() {9, 0, 0, 0})
        colLinStat.Aggregate = KBotAggregate.Sum
        colLinStat.AggregateFormatString = Nothing
        colLinStat.DecimalPlaces = 0
        colLinStat.Format = KBotFormat.Standard
        colLinStat.FormatString = Nothing
        colLinStat.HeaderText = "Ștat"
        colLinStat.HeaderTextAlign = ContentAlignment.MiddleCenter
        colLinStat.Key = "stat"
        colLinStat.OptionGroup = Nothing
        colLinStat.ReadOnly = True
        colLinStat.TextAlign = ContentAlignment.MiddleRight
        colLinStat.ValueType = KBotValueType.Number
        colLinStat.Visible = KBotColumnVisibility.Hidden
        colLinStat.CellPadding = New Padding(2, 0, 2, 0)
        colLinStat.MinWidth = 70
        colLinStat.WidthPercent = New Decimal(New Integer() {11, 0, 0, 0})
        gridLinii.Columns.Add(colLinStare)
        gridLinii.Columns.Add(colLinClsf)
        gridLinii.Columns.Add(colLinExpl)
        gridLinii.Columns.Add(colLinContD)
        gridLinii.Columns.Add(colLinPartD)
        gridLinii.Columns.Add(colLinContC)
        gridLinii.Columns.Add(colLinPartC)
        gridLinii.Columns.Add(colLinStat)
        gridLinii.Columns.Add(colLinSuma)
        gridLinii.Dock = DockStyle.Fill
        gridLinii.FillColumnKey = "explicatie"
        gridLinii.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridLinii.FooterVisible = True
        gridLinii.Location = New Point(0, 432)
        gridLinii.Margin = New Padding(0)
        gridLinii.Name = "gridLinii"
        gridLinii.Size = New Size(1245, 384)
        gridLinii.TabIndex = 2
        '
        ' tlyTotaluri
        '
        tlyTotaluri.AutoFitToTheme = False
        tlyTotaluri.ColumnCount = 2
        tlyTotaluri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyTotaluri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyTotaluri.Controls.Add(lblArticol, 0, 0)
        tlyTotaluri.Controls.Add(lblTotaluri, 1, 0)
        tlyTotaluri.Dock = DockStyle.Fill
        tlyTotaluri.Location = New Point(0, 816)
        tlyTotaluri.Margin = New Padding(0)
        tlyTotaluri.Name = "tlyTotaluri"
        tlyTotaluri.RowCount = 1
        tlyTotaluri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyTotaluri.ScaleAbsoluteStyles = False
        tlyTotaluri.Size = New Size(1245, 36)
        tlyTotaluri.TabIndex = 3
        '
        ' lblTotaluri
        '
        lblTotaluri.BorderWidth = 0
        lblTotaluri.Dock = DockStyle.Fill
        lblTotaluri.Font = New Font("Calibri", 9F)
        lblTotaluri.Location = New Point(0, 816)
        lblTotaluri.Margin = New Padding(0)
        lblTotaluri.Name = "lblTotaluri"
        lblTotaluri.Size = New Size(1685, 36)
        lblTotaluri.TabIndex = 3
        lblTotaluri.TextAlign = ContentAlignment.MiddleRight
        '
        ' tlyJos
        '
        tlyJos.AutoFitToTheme = False
        tlyJos.ColumnCount = 3
        tlyJos.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180F))
        tlyJos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyJos.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 320F))
        tlyJos.Controls.Add(chkZecimale, 0, 0)
        tlyJos.Controls.Add(lblStare, 1, 0)
        tlyJos.Controls.Add(btnLasate, 2, 0)
        tlyJos.Dock = DockStyle.Fill
        tlyJos.Location = New Point(0, 852)
        tlyJos.Margin = New Padding(0)
        tlyJos.Name = "tlyJos"
        tlyJos.RowCount = 1
        tlyJos.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyJos.ScaleAbsoluteStyles = False
        tlyJos.Size = New Size(1685, 48)
        tlyJos.TabIndex = 4
        '
        ' chkZecimale
        '
        chkZecimale.Dock = DockStyle.Fill
        chkZecimale.Enabled = False
        chkZecimale.Font = New Font("Calibri", 10F)
        chkZecimale.Location = New Point(0, 0)
        chkZecimale.Margin = New Padding(0)
        chkZecimale.Name = "chkZecimale"
        chkZecimale.Size = New Size(180, 48)
        chkZecimale.TabIndex = 0
        chkZecimale.Text = "2 zecimale"
        tips.SetToolTipText(chkZecimale, "Se alege numai la un stat nou. Debifată, sumele se rotunjesc la leu.")
        '
        ' lblStare
        '
        lblStare.BorderWidth = 0
        lblStare.Dock = DockStyle.Fill
        lblStare.Font = New Font("Calibri", 9F)
        lblStare.Location = New Point(180, 0)
        lblStare.Margin = New Padding(0, 0, 8, 0)
        lblStare.Name = "lblStare"
        lblStare.Size = New Size(1177, 48)
        lblStare.TabIndex = 1
        lblStare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnLasate
        '
        btnLasate.Dock = DockStyle.Fill
        btnLasate.Location = New Point(1365, 4)
        btnLasate.Margin = New Padding(0, 4, 0, 4)
        btnLasate.Name = "btnLasate"
        btnLasate.Size = New Size(320, 40)
        btnLasate.TabIndex = 2
        btnLasate.Text = "Articole lăsate afară"
        tips.SetToolTipText(btnLasate, "Articolele din șablon care nu apar în stat și de ce.")
        btnLasate.Visible = False
        '
        ' SalariiPage
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyRadacina)
        Margin = New Padding(4)
        Name = "SalariiPage"
        Size = New Size(1685, 900)
        tlyRadacina.ResumeLayout(False)
        pnlDreapta.ResumeLayout(False)
        tlyAng.ResumeLayout(False)
        CType(navAng, ComponentModel.ISupportInitialize).EndInit()
        CType(navDocAng, ComponentModel.ISupportInitialize).EndInit()
        CType(navDocFel, ComponentModel.ISupportInitialize).EndInit()
        tlyTotaluri.ResumeLayout(False)
        tlySus.ResumeLayout(False)
        CType(navVedere, ComponentModel.ISupportInitialize).EndInit()
        CType(navDoc, ComponentModel.ISupportInitialize).EndInit()
        tlyPagina.ResumeLayout(False)
        CType(gridAng, ComponentModel.ISupportInitialize).EndInit()
        tlyFeluri.ResumeLayout(False)
        CType(navFel, ComponentModel.ISupportInitialize).EndInit()
        CType(gridLinii, ComponentModel.ISupportInitialize).EndInit()
        tlyJos.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyRadacina As KBotTableLayoutPanel
    Friend WithEvents treeState As AdvancedTreeControl
    Friend WithEvents pnlDreapta As Panel
    Friend WithEvents tlyAng As KBotTableLayoutPanel
    Friend WithEvents navAng As KBotNavList
    Friend WithEvents navDocAng As KBotNavList
    Friend WithEvents navDocFel As KBotNavList
    Friend WithEvents tlyTotaluri As KBotTableLayoutPanel
    Friend WithEvents tlySus As KBotTableLayoutPanel
    Friend WithEvents navVedere As KBotNavList
    Friend WithEvents navDoc As KBotNavList
    Friend WithEvents tlyPagina As KBotTableLayoutPanel
    Friend WithEvents gridAng As KBotDataView
    Friend WithEvents lblArticol As KBotLabel
    Friend WithEvents tlyFeluri As KBotTableLayoutPanel
    Friend WithEvents navFel As KBotNavList
    Friend WithEvents gridLinii As KBotDataView
    Friend WithEvents lblTotaluri As KBotLabel
    Friend WithEvents tlyJos As KBotTableLayoutPanel
    Friend WithEvents chkZecimale As KBotCheckBox
    Friend WithEvents lblStare As KBotLabel
    Friend WithEvents btnLasate As KBotButton
End Class
