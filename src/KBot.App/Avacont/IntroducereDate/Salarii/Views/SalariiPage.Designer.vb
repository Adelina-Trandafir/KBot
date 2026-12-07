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
        splitPagina = New SplitContainer()
        treeState = New AdvancedTreeControl()
        splitAngajamente = New SplitContainer()
        navAng = New KBotNavList()
        navDocAng = New KBotNavList()
        navDocFel = New KBotNavList()
        tlyTotaluri = New KBotTableLayoutPanel()
        splitVedere = New SplitContainer()
        navVedere = New KBotNavList()
        navDoc = New KBotNavList()
        splitGrile = New SplitContainer()
        gridAng = New KBotDataView()
        lblArticol = New KBotLabel()
        splitFeluri = New SplitContainer()
        navFel = New KBotNavList()
        gridLinii = New KBotDataView()
        lblTotaluri = New KBotLabel()
        tlyJos = New KBotTableLayoutPanel()
        chkZecimale = New KBotCheckBox()
        lblStare = New KBotLabel()
        btnLasate = New KBotButton()
        CType(splitPagina, ComponentModel.ISupportInitialize).BeginInit()
        splitPagina.Panel1.SuspendLayout()
        splitPagina.Panel2.SuspendLayout()
        splitPagina.SuspendLayout()
        CType(splitAngajamente, ComponentModel.ISupportInitialize).BeginInit()
        splitAngajamente.Panel1.SuspendLayout()
        splitAngajamente.Panel2.SuspendLayout()
        splitAngajamente.SuspendLayout()
        CType(navAng, ComponentModel.ISupportInitialize).BeginInit()
        CType(navDocAng, ComponentModel.ISupportInitialize).BeginInit()
        CType(navDocFel, ComponentModel.ISupportInitialize).BeginInit()
        tlyTotaluri.SuspendLayout()
        CType(splitVedere, ComponentModel.ISupportInitialize).BeginInit()
        splitVedere.Panel1.SuspendLayout()
        splitVedere.Panel2.SuspendLayout()
        splitVedere.SuspendLayout()
        CType(navVedere, ComponentModel.ISupportInitialize).BeginInit()
        CType(navDoc, ComponentModel.ISupportInitialize).BeginInit()
        CType(splitGrile, ComponentModel.ISupportInitialize).BeginInit()
        splitGrile.Panel1.SuspendLayout()
        splitGrile.Panel2.SuspendLayout()
        splitGrile.SuspendLayout()
        CType(gridAng, ComponentModel.ISupportInitialize).BeginInit()
        CType(splitFeluri, ComponentModel.ISupportInitialize).BeginInit()
        splitFeluri.Panel1.SuspendLayout()
        splitFeluri.Panel2.SuspendLayout()
        splitFeluri.SuspendLayout()
        CType(navFel, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridLinii, ComponentModel.ISupportInitialize).BeginInit()
        tlyJos.SuspendLayout()
        SuspendLayout()
        '
        ' splitPagina
        '
        splitPagina.Dock = DockStyle.Fill
        splitPagina.FixedPanel = FixedPanel.Panel1
        splitPagina.Location = New Point(0, 0)
        splitPagina.Margin = New Padding(0)
        splitPagina.Name = "splitPagina"
        splitPagina.Panel1.Controls.Add(treeState)
        splitPagina.Panel2.Controls.Add(splitGrile)
        splitPagina.Size = New Size(1685, 900)
        splitPagina.Panel1MinSize = 220
        splitPagina.Panel2MinSize = 650
        splitPagina.SplitterWidth = 6
        splitPagina.SplitterDistance = 440
        splitPagina.TabIndex = 0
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
        ' splitAngajamente
        '
        splitAngajamente.Dock = DockStyle.Top
        splitAngajamente.FixedPanel = FixedPanel.Panel1
        splitAngajamente.Location = New Point(0, 0)
        splitAngajamente.Margin = New Padding(0)
        splitAngajamente.Name = "splitAngajamente"
        splitAngajamente.Panel1.Controls.Add(navAng)
        splitAngajamente.Panel2.Controls.Add(navDocAng)
        splitAngajamente.Size = New Size(1239, 45)
        splitAngajamente.Panel1MinSize = 140
        splitAngajamente.Panel2MinSize = 180
        splitAngajamente.SplitterWidth = 6
        splitAngajamente.SplitterDistance = 220
        splitAngajamente.TabIndex = 0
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
        ' splitVedere
        '
        splitVedere.Dock = DockStyle.Top
        splitVedere.FixedPanel = FixedPanel.Panel1
        splitVedere.Location = New Point(0, 0)
        splitVedere.Margin = New Padding(0)
        splitVedere.Name = "splitVedere"
        splitVedere.Panel1.Controls.Add(navVedere)
        splitVedere.Panel2.Controls.Add(navDoc)
        splitVedere.Size = New Size(1239, 45)
        splitVedere.Panel1MinSize = 295
        splitVedere.Panel2MinSize = 180
        splitVedere.SplitterWidth = 6
        splitVedere.SplitterDistance = 360
        splitVedere.TabIndex = 1
        splitVedere.Visible = False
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
        ' splitGrile
        '
        splitGrile.Dock = DockStyle.Fill
        splitGrile.Location = New Point(0, 0)
        splitGrile.Margin = New Padding(0)
        splitGrile.Name = "splitGrile"
        splitGrile.Orientation = Orientation.Horizontal
        splitGrile.Panel1.Controls.Add(gridAng)
        splitGrile.Panel1.Controls.Add(splitVedere)
        splitGrile.Panel1.Controls.Add(splitAngajamente)
        splitGrile.Panel2.Controls.Add(gridLinii)
        splitGrile.Panel2.Controls.Add(splitFeluri)
        splitGrile.Panel2.Controls.Add(tlyTotaluri)
        splitGrile.Panel2.Controls.Add(tlyJos)
        splitGrile.Size = New Size(1239, 900)
        splitGrile.Panel1MinSize = 220
        splitGrile.Panel2MinSize = 262
        splitGrile.SplitterWidth = 6
        splitGrile.SplitterDistance = 427
        splitGrile.TabIndex = 0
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
        gridAng.TabIndex = 2
        '
        ' splitFeluri
        '
        splitFeluri.Dock = DockStyle.Top
        splitFeluri.FixedPanel = FixedPanel.Panel1
        splitFeluri.Location = New Point(0, 0)
        splitFeluri.Margin = New Padding(0)
        splitFeluri.Name = "splitFeluri"
        splitFeluri.Panel1.Controls.Add(navFel)
        splitFeluri.Panel2.Controls.Add(navDocFel)
        splitFeluri.Size = New Size(1239, 48)
        splitFeluri.Panel1MinSize = 300
        splitFeluri.Panel2MinSize = 180
        splitFeluri.SplitterWidth = 6
        splitFeluri.SplitterDistance = 440
        splitFeluri.TabIndex = 0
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
        gridLinii.TabIndex = 1
        '
        ' tlyTotaluri
        '
        tlyTotaluri.AutoFitToTheme = False
        tlyTotaluri.ColumnCount = 2
        tlyTotaluri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyTotaluri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyTotaluri.Controls.Add(lblArticol, 0, 0)
        tlyTotaluri.Controls.Add(lblTotaluri, 1, 0)
        tlyTotaluri.Dock = DockStyle.Bottom
        tlyTotaluri.Location = New Point(0, 383)
        tlyTotaluri.Margin = New Padding(0)
        tlyTotaluri.Name = "tlyTotaluri"
        tlyTotaluri.RowCount = 1
        tlyTotaluri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyTotaluri.ScaleAbsoluteStyles = False
        tlyTotaluri.Size = New Size(1245, 36)
        tlyTotaluri.TabIndex = 2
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
        tlyJos.Dock = DockStyle.Bottom
        tlyJos.Location = New Point(0, 419)
        tlyJos.Margin = New Padding(0)
        tlyJos.Name = "tlyJos"
        tlyJos.RowCount = 1
        tlyJos.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyJos.ScaleAbsoluteStyles = False
        tlyJos.Size = New Size(1685, 48)
        tlyJos.TabIndex = 3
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
        Controls.Add(splitPagina)
        Margin = New Padding(4)
        Name = "SalariiPage"
        Size = New Size(1685, 900)
        splitPagina.Panel1.ResumeLayout(False)
        splitPagina.Panel2.ResumeLayout(False)
        CType(splitPagina, ComponentModel.ISupportInitialize).EndInit()
        splitPagina.ResumeLayout(False)
        splitAngajamente.Panel1.ResumeLayout(False)
        splitAngajamente.Panel2.ResumeLayout(False)
        CType(splitAngajamente, ComponentModel.ISupportInitialize).EndInit()
        splitAngajamente.ResumeLayout(False)
        CType(navAng, ComponentModel.ISupportInitialize).EndInit()
        CType(navDocAng, ComponentModel.ISupportInitialize).EndInit()
        CType(navDocFel, ComponentModel.ISupportInitialize).EndInit()
        tlyTotaluri.ResumeLayout(False)
        splitVedere.Panel1.ResumeLayout(False)
        splitVedere.Panel2.ResumeLayout(False)
        CType(splitVedere, ComponentModel.ISupportInitialize).EndInit()
        splitVedere.ResumeLayout(False)
        CType(navVedere, ComponentModel.ISupportInitialize).EndInit()
        CType(navDoc, ComponentModel.ISupportInitialize).EndInit()
        splitGrile.Panel1.ResumeLayout(False)
        splitGrile.Panel2.ResumeLayout(False)
        CType(splitGrile, ComponentModel.ISupportInitialize).EndInit()
        splitGrile.ResumeLayout(False)
        CType(gridAng, ComponentModel.ISupportInitialize).EndInit()
        splitFeluri.Panel1.ResumeLayout(False)
        splitFeluri.Panel2.ResumeLayout(False)
        CType(splitFeluri, ComponentModel.ISupportInitialize).EndInit()
        splitFeluri.ResumeLayout(False)
        CType(navFel, ComponentModel.ISupportInitialize).EndInit()
        CType(gridLinii, ComponentModel.ISupportInitialize).EndInit()
        tlyJos.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents splitPagina As SplitContainer
    Friend WithEvents treeState As AdvancedTreeControl
    Friend WithEvents splitAngajamente As SplitContainer
    Friend WithEvents navAng As KBotNavList
    Friend WithEvents navDocAng As KBotNavList
    Friend WithEvents navDocFel As KBotNavList
    Friend WithEvents tlyTotaluri As KBotTableLayoutPanel
    Friend WithEvents splitVedere As SplitContainer
    Friend WithEvents navVedere As KBotNavList
    Friend WithEvents navDoc As KBotNavList
    Friend WithEvents splitGrile As SplitContainer
    Friend WithEvents gridAng As KBotDataView
    Friend WithEvents lblArticol As KBotLabel
    Friend WithEvents splitFeluri As SplitContainer
    Friend WithEvents navFel As KBotNavList
    Friend WithEvents gridLinii As KBotDataView
    Friend WithEvents lblTotaluri As KBotLabel
    Friend WithEvents tlyJos As KBotTableLayoutPanel
    Friend WithEvents chkZecimale As KBotCheckBox
    Friend WithEvents lblStare As KBotLabel
    Friend WithEvents btnLasate As KBotButton
End Class
