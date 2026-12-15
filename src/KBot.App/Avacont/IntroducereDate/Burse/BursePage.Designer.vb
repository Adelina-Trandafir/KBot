Imports KBot.Controls

' «Burse» page (slices AV20-08, AV20-09, AV20-10, AV20-12; plan docs/PLANS/PLAN_AV_BURSE.md §8): on the left the tree (all the scholarships > month > bank), the classification and the
' templates of evidence and payment; on the right the beneficiaries of what is chosen in the tree, the two ticks of the way of working and the two documents. No label over the tables,
' no status bar (a warning or an error goes through the system of messages). All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BursePage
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
        Dim colLuna As KBotDataColumn = New KBotDataColumn()
        Dim colBanca As KBotDataColumn = New KBotDataColumn()
        Dim colTitular As KBotDataColumn = New KBotDataColumn()
        Dim colCopil As KBotDataColumn = New KBotDataColumn()
        Dim colCnp As KBotDataColumn = New KBotDataColumn()
        Dim colIban As KBotDataColumn = New KBotDataColumn()
        Dim colExplicatie As KBotDataColumn = New KBotDataColumn()
        Dim colSuma As KBotDataColumn = New KBotDataColumn()
        Dim colNrOp As KBotDataColumn = New KBotDataColumn()
        Dim colSablonE As KBotDataColumn = New KBotDataColumn()
        Dim colSablonP As KBotDataColumn = New KBotDataColumn()
        Dim colEvNota As KBotDataColumn = New KBotDataColumn()
        Dim colEvData As KBotDataColumn = New KBotDataColumn()
        Dim colEvNumar As KBotDataColumn = New KBotDataColumn()
        Dim colEvFel As KBotDataColumn = New KBotDataColumn()
        Dim colEvBenef As KBotDataColumn = New KBotDataColumn()
        Dim colEvValoare As KBotDataColumn = New KBotDataColumn()
        Dim colPlNrOp As KBotDataColumn = New KBotDataColumn()
        Dim colPlData As KBotDataColumn = New KBotDataColumn()
        Dim colPlNota As KBotDataColumn = New KBotDataColumn()
        Dim colPlDocumente As KBotDataColumn = New KBotDataColumn()
        Dim colPlExplicatie As KBotDataColumn = New KBotDataColumn()
        Dim colPlBenef As KBotDataColumn = New KBotDataColumn()
        Dim colPlValoare As KBotDataColumn = New KBotDataColumn()
        Dim colPlCodAng As KBotDataColumn = New KBotDataColumn()
        Dim colPlCodInd As KBotDataColumn = New KBotDataColumn()
        tips = New KBotToolTip(components)
        splitPagina = New SplitContainer()
        splitBeneficiari = New SplitContainer()
        splitSectiuni = New SplitContainer()
        tlyFiltre = New KBotTableLayoutPanel()
        splitEvidenta = New SplitContainer()
        splitPlata = New SplitContainer()
        tree = New AdvancedTreeControl()
        gridBeneficiari = New KBotDataView()
        tlyClsf = New KBotTableLayoutPanel()
        lblClsf = New KBotLabel()
        cmbClsf = New ClasificatiiCombo()
        tlyOptiuni = New KBotTableLayoutPanel()
        chkOpPeBeneficiar = New KBotCheckBox()
        chkOperatiiPeBeneficiar = New KBotCheckBox()
        lstEvidentiere = New KBotDataView()
        gridEvidenta = New KBotDataView()
        lstPlata = New KBotDataView()
        gridPlata = New KBotDataView()
        CType(splitPagina, ComponentModel.ISupportInitialize).BeginInit()
        splitPagina.Panel1.SuspendLayout()
        splitPagina.Panel2.SuspendLayout()
        splitPagina.SuspendLayout()
        CType(splitBeneficiari, ComponentModel.ISupportInitialize).BeginInit()
        splitBeneficiari.Panel1.SuspendLayout()
        splitBeneficiari.Panel2.SuspendLayout()
        splitBeneficiari.SuspendLayout()
        CType(splitSectiuni, ComponentModel.ISupportInitialize).BeginInit()
        splitSectiuni.Panel1.SuspendLayout()
        splitSectiuni.Panel2.SuspendLayout()
        splitSectiuni.SuspendLayout()
        tlyFiltre.SuspendLayout()
        CType(splitEvidenta, ComponentModel.ISupportInitialize).BeginInit()
        splitEvidenta.Panel1.SuspendLayout()
        splitEvidenta.Panel2.SuspendLayout()
        splitEvidenta.SuspendLayout()
        CType(splitPlata, ComponentModel.ISupportInitialize).BeginInit()
        splitPlata.Panel1.SuspendLayout()
        splitPlata.Panel2.SuspendLayout()
        splitPlata.SuspendLayout()
        CType(gridBeneficiari, ComponentModel.ISupportInitialize).BeginInit()
        tlyClsf.SuspendLayout()
        tlyOptiuni.SuspendLayout()
        CType(lstEvidentiere, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridEvidenta, ComponentModel.ISupportInitialize).BeginInit()
        CType(lstPlata, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridPlata, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' splitPagina
        '
        splitPagina.Dock = DockStyle.Fill
        splitPagina.Location = New Point(0, 0)
        splitPagina.Margin = New Padding(0)
        splitPagina.Name = "splitPagina"
        splitPagina.Orientation = Orientation.Horizontal
        splitPagina.Panel1.Controls.Add(splitBeneficiari)
        splitPagina.Panel2.Controls.Add(splitSectiuni)
        splitPagina.Panel2.Controls.Add(tlyFiltre)
        splitPagina.Size = New Size(1685, 900)
        splitPagina.Panel1MinSize = 130
        splitPagina.Panel2MinSize = 330
        splitPagina.SplitterWidth = 6
        splitPagina.SplitterDistance = 372
        splitPagina.TabIndex = 0
        '
        ' splitBeneficiari
        '
        splitBeneficiari.Dock = DockStyle.Fill
        splitBeneficiari.FixedPanel = FixedPanel.Panel1
        splitBeneficiari.Location = New Point(0, 0)
        splitBeneficiari.Margin = New Padding(0)
        splitBeneficiari.Name = "splitBeneficiari"
        splitBeneficiari.Panel1.Controls.Add(tree)
        splitBeneficiari.Panel2.Controls.Add(gridBeneficiari)
        splitBeneficiari.Size = New Size(1685, 372)
        splitBeneficiari.Panel1MinSize = 220
        splitBeneficiari.Panel2MinSize = 420
        splitBeneficiari.SplitterWidth = 6
        splitBeneficiari.SplitterDistance = 420
        splitBeneficiari.TabIndex = 0
        '
        ' splitSectiuni
        '
        splitSectiuni.Dock = DockStyle.Fill
        splitSectiuni.Location = New Point(0, 48)
        splitSectiuni.Margin = New Padding(0)
        splitSectiuni.Name = "splitSectiuni"
        splitSectiuni.Orientation = Orientation.Horizontal
        splitSectiuni.Panel1.Controls.Add(splitEvidenta)
        splitSectiuni.Panel2.Controls.Add(splitPlata)
        splitSectiuni.Size = New Size(1685, 474)
        splitSectiuni.Panel1MinSize = 130
        splitSectiuni.Panel2MinSize = 130
        splitSectiuni.SplitterWidth = 6
        splitSectiuni.SplitterDistance = 230
        splitSectiuni.TabIndex = 1
        '
        ' tlyFiltre
        '
        tlyFiltre.ColumnCount = 2
        tlyFiltre.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 426F))
        tlyFiltre.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyFiltre.Controls.Add(tlyClsf, 0, 0)
        tlyFiltre.Controls.Add(tlyOptiuni, 1, 0)
        tlyFiltre.Dock = DockStyle.Top
        tlyFiltre.Location = New Point(0, 0)
        tlyFiltre.Margin = New Padding(0)
        tlyFiltre.Name = "tlyFiltre"
        tlyFiltre.RowCount = 1
        tlyFiltre.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyFiltre.Size = New Size(1685, 48)
        tlyFiltre.TabIndex = 0
        '
        ' splitEvidenta
        '
        splitEvidenta.Dock = DockStyle.Fill
        splitEvidenta.FixedPanel = FixedPanel.Panel1
        splitEvidenta.Location = New Point(0, 0)
        splitEvidenta.Margin = New Padding(0)
        splitEvidenta.Name = "splitEvidenta"
        splitEvidenta.Panel1.Controls.Add(lstEvidentiere)
        splitEvidenta.Panel2.Controls.Add(gridEvidenta)
        splitEvidenta.Size = New Size(1685, 230)
        splitEvidenta.Panel1MinSize = 220
        splitEvidenta.Panel2MinSize = 420
        splitEvidenta.SplitterWidth = 6
        splitEvidenta.SplitterDistance = 420
        splitEvidenta.TabIndex = 0
        '
        ' splitPlata
        '
        splitPlata.Dock = DockStyle.Fill
        splitPlata.FixedPanel = FixedPanel.Panel1
        splitPlata.Location = New Point(0, 0)
        splitPlata.Margin = New Padding(0)
        splitPlata.Name = "splitPlata"
        splitPlata.Panel1.Controls.Add(lstPlata)
        splitPlata.Panel2.Controls.Add(gridPlata)
        splitPlata.Size = New Size(1685, 238)
        splitPlata.Panel1MinSize = 220
        splitPlata.Panel2MinSize = 420
        splitPlata.SplitterWidth = 6
        splitPlata.SplitterDistance = 420
        splitPlata.TabIndex = 0
        '
        ' tree
        '
        tree.Dock = DockStyle.Fill
        tree.Indent = 14
        tree.LeftIconSize = New Size(16, 16)
        tree.Location = New Point(0, 0)
        tree.Margin = New Padding(0, 0, 6, 6)
        tree.Name = "tree"
        tree.Size = New Size(414, 366)
        tree.TabIndex = 0
        '
        ' gridBeneficiari
        '
        gridBeneficiari.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridBeneficiari.BackColor = SystemColors.Window
        gridBeneficiari.CheckBoxes = KBotCheckBoxMode.RowsOnly
        gridBeneficiari.ColumnFillMode = KBotFillMode.SpecificColumn
        colLuna.AggregateFormatString = Nothing
        colLuna.FormatString = Nothing
        colLuna.HeaderText = "Luna"
        colLuna.HeaderTextAlign = ContentAlignment.MiddleCenter
        colLuna.Key = "luna"
        colLuna.AllowGrouping = False
        colLuna.OptionGroup = Nothing
        colLuna.ReadOnly = True
        colLuna.ShowColumnFilter = True
        colLuna.TextAlign = ContentAlignment.MiddleCenter
        colLuna.Visible = KBotColumnVisibility.Hidden
        colLuna.WidthPercent = 7D
        colBanca.AggregateFormatString = Nothing
        colBanca.FormatString = Nothing
        colBanca.HeaderText = "Banca"
        colBanca.HeaderTextAlign = ContentAlignment.MiddleCenter
        colBanca.Key = "banca"
        colBanca.AllowGrouping = False
        colBanca.OptionGroup = Nothing
        colBanca.ReadOnly = True
        colBanca.ShowColumnFilter = True
        colBanca.WidthPercent = 11D
        colTitular.AggregateFormatString = Nothing
        colTitular.FormatString = Nothing
        colTitular.HeaderText = "Nume titular"
        colTitular.HeaderTextAlign = ContentAlignment.MiddleCenter
        colTitular.Key = "titular"
        colTitular.OptionGroup = Nothing
        colTitular.ReadOnly = True
        colTitular.ShowColumnFilter = True
        colTitular.Width = 100
        colCopil.AggregateFormatString = Nothing
        colCopil.FormatString = Nothing
        colCopil.HeaderText = "Nume copil"
        colCopil.HeaderTextAlign = ContentAlignment.MiddleCenter
        colCopil.Key = "copil"
        colCopil.OptionGroup = Nothing
        colCopil.ReadOnly = True
        colCopil.ShowColumnFilter = True
        colCopil.WidthPercent = 22.4D
        colCnp.AggregateFormatString = Nothing
        colCnp.FormatString = Nothing
        colCnp.HeaderText = "CNP"
        colCnp.HeaderTextAlign = ContentAlignment.MiddleCenter
        colCnp.Key = "cnp"
        colCnp.AllowGrouping = False
        colCnp.OptionGroup = Nothing
        colCnp.ReadOnly = True
        colCnp.ShowColumnFilter = True
        colCnp.TextAlign = ContentAlignment.MiddleCenter
        colCnp.WidthPercent = 11.5D
        colIban.AggregateFormatString = Nothing
        colIban.FormatString = Nothing
        colIban.HeaderText = "IBAN"
        colIban.HeaderTextAlign = ContentAlignment.MiddleCenter
        colIban.Key = "iban"
        colIban.AllowGrouping = False
        colIban.OptionGroup = Nothing
        colIban.ReadOnly = True
        colIban.ShowColumnFilter = True
        colIban.WidthPercent = 20.6D
        colExplicatie.AggregateFormatString = Nothing
        colExplicatie.FormatString = Nothing
        colExplicatie.HeaderText = "Explicație"
        colExplicatie.HeaderTextAlign = ContentAlignment.MiddleCenter
        colExplicatie.Key = "explicatie"
        colExplicatie.AllowGrouping = False
        colExplicatie.OptionGroup = Nothing
        colExplicatie.ReadOnly = True
        colExplicatie.ShowColumnFilter = True
        colExplicatie.WidthPercent = 17.6D
        colSuma.Aggregate = KBotAggregate.Sum
        colSuma.AggregateFormatString = Nothing
        colSuma.DecimalPlaces = 2
        colSuma.Format = KBotFormat.Standard
        colSuma.FormatString = Nothing
        colSuma.HeaderText = "Suma"
        colSuma.HeaderTextAlign = ContentAlignment.MiddleCenter
        colSuma.Key = "suma"
        colSuma.AllowGrouping = False
        colSuma.OptionGroup = Nothing
        colSuma.ReadOnly = True
        colSuma.ShowColumnFilter = True
        colSuma.TextAlign = ContentAlignment.MiddleRight
        colSuma.ValueType = KBotValueType.Number
        colSuma.WidthPercent = 10.6D
        colNrOp.AggregateFormatString = Nothing
        colNrOp.FormatString = Nothing
        colNrOp.HeaderText = "Nr. OP"
        colNrOp.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNrOp.HeaderTooltip = "Numărul ordinului de plată al bursei, după salvare."
        colNrOp.Key = "nrop"
        colNrOp.AllowGrouping = False
        colNrOp.OptionGroup = Nothing
        colNrOp.ReadOnly = True
        colNrOp.ShowColumnFilter = True
        colNrOp.TextAlign = ContentAlignment.MiddleCenter
        colNrOp.WidthPercent = 5.2D
        gridBeneficiari.Columns.Add(colNrOp)
        gridBeneficiari.Columns.Add(colLuna)
        gridBeneficiari.Columns.Add(colBanca)
        gridBeneficiari.Columns.Add(colTitular)
        gridBeneficiari.Columns.Add(colCopil)
        gridBeneficiari.Columns.Add(colCnp)
        gridBeneficiari.Columns.Add(colIban)
        gridBeneficiari.Columns.Add(colExplicatie)
        gridBeneficiari.Columns.Add(colSuma)
        gridBeneficiari.Dock = DockStyle.Fill
        gridBeneficiari.EnableGrouping = True
        gridBeneficiari.Enabled = False
        gridBeneficiari.FillColumnKey = "titular"
        gridBeneficiari.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridBeneficiari.FooterVisible = True
        gridBeneficiari.Location = New Point(420, 0)
        gridBeneficiari.Margin = New Padding(0, 0, 0, 6)
        gridBeneficiari.Name = "gridBeneficiari"
        gridBeneficiari.Size = New Size(1265, 366)
        gridBeneficiari.TabIndex = 1
        '
        ' tlyClsf
        '
        tlyClsf.ColumnCount = 2
        tlyClsf.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150F))
        tlyClsf.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyClsf.Controls.Add(lblClsf, 0, 0)
        tlyClsf.Controls.Add(cmbClsf, 1, 0)
        tlyClsf.Dock = DockStyle.Fill
        tlyClsf.Location = New Point(0, 0)
        tlyClsf.Margin = New Padding(0, 0, 6, 0)
        tlyClsf.Name = "tlyClsf"
        tlyClsf.RowCount = 1
        tlyClsf.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyClsf.Size = New Size(420, 48)
        tlyClsf.TabIndex = 0
        '
        ' lblClsf
        '
        lblClsf.BorderWidth = 0
        lblClsf.Dock = DockStyle.Fill
        lblClsf.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblClsf.Location = New Point(0, 0)
        lblClsf.Margin = New Padding(0)
        lblClsf.Name = "lblClsf"
        lblClsf.Size = New Size(150, 48)
        lblClsf.TabIndex = 0
        lblClsf.Text = "Clasificația"
        lblClsf.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbClsf
        '
        cmbClsf.Dock = DockStyle.Fill
        cmbClsf.Enabled = False
        cmbClsf.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbClsf.KeepItemOrder = True
        cmbClsf.Location = New Point(150, 4)
        cmbClsf.Margin = New Padding(0, 4, 0, 4)
        cmbClsf.MaxDropDownItems = 15
        cmbClsf.Name = "cmbClsf"
        cmbClsf.PlaceholderText = "Alegeți clasificația"
        cmbClsf.Size = New Size(264, 40)
        cmbClsf.StartCollapsedAt = ClasificatiiLevel.Subcapitol
        cmbClsf.TabIndex = 1
        tips.SetToolTipHeader(cmbClsf, "Clasificația bugetară")
        tips.SetToolTipText(cmbClsf, "Clasificațiile cu șabloane de operații în subunitatea în lucru, pe forme de învățământ. Bursele se operează pe clasificația aleasă; ultima folosită se propune singură.")
        '
        ' tlyOptiuni
        '
        tlyOptiuni.ColumnCount = 3
        tlyOptiuni.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 290F))
        tlyOptiuni.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyOptiuni.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 340F))
        tlyOptiuni.Controls.Add(chkOpPeBeneficiar, 0, 0)
        tlyOptiuni.Controls.Add(chkOperatiiPeBeneficiar, 2, 0)
        tlyOptiuni.Dock = DockStyle.Fill
        tlyOptiuni.Location = New Point(426, 0)
        tlyOptiuni.Margin = New Padding(0)
        tlyOptiuni.Name = "tlyOptiuni"
        tlyOptiuni.RowCount = 1
        tlyOptiuni.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyOptiuni.Size = New Size(1259, 48)
        tlyOptiuni.TabIndex = 1
        '
        ' chkOpPeBeneficiar
        '
        chkOpPeBeneficiar.Checked = True
        chkOpPeBeneficiar.Dock = DockStyle.Fill
        chkOpPeBeneficiar.Enabled = False
        chkOpPeBeneficiar.Font = New Font("Calibri", 10F)
        chkOpPeBeneficiar.Location = New Point(0, 0)
        chkOpPeBeneficiar.Margin = New Padding(0)
        chkOpPeBeneficiar.Name = "chkOpPeBeneficiar"
        chkOpPeBeneficiar.Size = New Size(290, 48)
        chkOpPeBeneficiar.TabIndex = 0
        chkOpPeBeneficiar.Text = "OP / Beneficiar"
        tips.SetToolTipHeader(chkOpPeBeneficiar, "OP / Beneficiar")
        tips.SetToolTipText(chkOpPeBeneficiar, "Bifat: câte un ordin de plată pentru fiecare bursă, toate pe aceeași plată. Debifat: un singur ordin de plată, în contul partenerului băncii.")
        '
        ' chkOperatiiPeBeneficiar
        '
        chkOperatiiPeBeneficiar.Dock = DockStyle.Fill
        chkOperatiiPeBeneficiar.Enabled = False
        chkOperatiiPeBeneficiar.Font = New Font("Calibri", 10F)
        chkOperatiiPeBeneficiar.Location = New Point(785, 0)
        chkOperatiiPeBeneficiar.Margin = New Padding(0)
        chkOperatiiPeBeneficiar.Name = "chkOperatiiPeBeneficiar"
        chkOperatiiPeBeneficiar.Size = New Size(340, 48)
        chkOperatiiPeBeneficiar.TabIndex = 1
        chkOperatiiPeBeneficiar.Text = "Operații / Beneficiar"
        tips.SetToolTipHeader(chkOperatiiPeBeneficiar, "Operații / Beneficiar")
        tips.SetToolTipText(chkOperatiiPeBeneficiar, "Se poate bifa numai împreună cu «OP / Beneficiar». Fiecare bursă are evidențierea, plata și ordinul ei, pe partenerul titularului contului. Titularii fără partener primesc unul nou.")
        '
        ' lstEvidentiere
        '
        lstEvidentiere.AutoSizeColumnsMode = KBotAutoSizeMode.None
        lstEvidentiere.BackColor = SystemColors.Window
        lstEvidentiere.ColumnFillMode = KBotFillMode.SpecificColumn
        colSablonE.AggregateFormatString = Nothing
        colSablonE.FormatString = Nothing
        colSablonE.HeaderText = "Șabloane Evidențiere"
        colSablonE.HeaderTextAlign = ContentAlignment.MiddleCenter
        colSablonE.Key = "nume"
        colSablonE.OptionGroup = Nothing
        colSablonE.ReadOnly = True
        colSablonE.Width = 300
        lstEvidentiere.Columns.Add(colSablonE)
        lstEvidentiere.Dock = DockStyle.Fill
        lstEvidentiere.Enabled = False
        lstEvidentiere.FillColumnKey = "nume"
        lstEvidentiere.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstEvidentiere.Location = New Point(0, 426)
        lstEvidentiere.Margin = New Padding(0, 0, 6, 6)
        lstEvidentiere.Name = "lstEvidentiere"
        lstEvidentiere.ReadOnlyGrid = True
        lstEvidentiere.Size = New Size(414, 214)
        lstEvidentiere.TabIndex = 4
        '
        ' gridEvidenta
        '
        gridEvidenta.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridEvidenta.BackColor = SystemColors.Window
        gridEvidenta.ColumnFillMode = KBotFillMode.SpecificColumn
        colEvNota.AggregateFormatString = Nothing
        colEvNota.ColumnType = KBotColumnType.Combo
        colEvNota.CommitOnSelect = True
        colEvNota.FormatString = Nothing
        colEvNota.HeaderText = "Nota contabilă"
        colEvNota.HeaderTextAlign = ContentAlignment.MiddleCenter
        colEvNota.HeaderTooltip = "Obligatorie: nota contabilă în care se înregistrează documentul. Alegeți una existentă sau scrieți un număr nou."
        colEvNota.Key = "nota"
        colEvNota.OptionGroup = Nothing
        colEvNota.TextAlign = ContentAlignment.MiddleCenter
        colEvNota.Width = 150
        colEvData.AggregateFormatString = Nothing
        colEvData.FormatString = "dd.MM.yyyy"
        colEvData.HeaderText = "Data"
        colEvData.HeaderTextAlign = ContentAlignment.MiddleCenter
        colEvData.HeaderTooltip = "Data documentului de evidențiere (în anul de lucru), zz.ll.aaaa."
        colEvData.Key = "data"
        colEvData.OptionGroup = Nothing
        colEvData.TextAlign = ContentAlignment.MiddleCenter
        colEvData.ValueType = KBotValueType.DateTime
        colEvData.Width = 140
        colEvNumar.AggregateFormatString = Nothing
        colEvNumar.FormatString = Nothing
        colEvNumar.HeaderText = "Document"
        colEvNumar.HeaderTextAlign = ContentAlignment.MiddleCenter
        colEvNumar.HeaderTooltip = "Numărul documentului. Începe cu luna burselor."
        colEvNumar.Key = "numar"
        colEvNumar.OptionGroup = Nothing
        colEvNumar.TextAlign = ContentAlignment.MiddleCenter
        colEvNumar.Width = 160
        colEvFel.AggregateFormatString = Nothing
        colEvFel.FormatString = Nothing
        colEvFel.HeaderText = "Fel"
        colEvFel.HeaderTextAlign = ContentAlignment.MiddleCenter
        colEvFel.Key = "fel"
        colEvFel.OptionGroup = Nothing
        colEvFel.ReadOnly = True
        colEvFel.TextAlign = ContentAlignment.MiddleCenter
        colEvFel.Width = 140
        colEvBenef.AggregateFormatString = Nothing
        colEvBenef.FormatString = Nothing
        colEvBenef.HeaderText = "Beneficiar"
        colEvBenef.HeaderTextAlign = ContentAlignment.MiddleCenter
        colEvBenef.Key = "benef"
        colEvBenef.OptionGroup = Nothing
        colEvBenef.ReadOnly = True
        colEvBenef.Visible = KBotColumnVisibility.Hidden
        colEvBenef.Width = 240
        colEvValoare.Aggregate = KBotAggregate.Sum
        colEvValoare.AggregateFormatString = Nothing
        colEvValoare.DecimalPlaces = 2
        colEvValoare.Format = KBotFormat.Standard
        colEvValoare.FormatString = Nothing
        colEvValoare.HeaderText = "Valoare"
        colEvValoare.HeaderTextAlign = ContentAlignment.MiddleCenter
        colEvValoare.Key = "valoare"
        colEvValoare.OptionGroup = Nothing
        colEvValoare.ReadOnly = True
        colEvValoare.TextAlign = ContentAlignment.MiddleRight
        colEvValoare.ValueType = KBotValueType.Number
        colEvValoare.Width = 160
        gridEvidenta.Columns.Add(colEvNota)
        gridEvidenta.Columns.Add(colEvData)
        gridEvidenta.Columns.Add(colEvNumar)
        gridEvidenta.Columns.Add(colEvFel)
        gridEvidenta.Columns.Add(colEvBenef)
        gridEvidenta.Columns.Add(colEvValoare)
        gridEvidenta.Dock = DockStyle.Fill
        gridEvidenta.Enabled = False
        gridEvidenta.FillColumnKey = "benef"
        gridEvidenta.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridEvidenta.FooterVisible = True
        gridEvidenta.Location = New Point(420, 426)
        gridEvidenta.Margin = New Padding(0, 0, 0, 6)
        gridEvidenta.Name = "gridEvidenta"
        gridEvidenta.Size = New Size(1265, 214)
        gridEvidenta.TabIndex = 5
        '
        ' lstPlata
        '
        lstPlata.AutoSizeColumnsMode = KBotAutoSizeMode.None
        lstPlata.BackColor = SystemColors.Window
        lstPlata.ColumnFillMode = KBotFillMode.SpecificColumn
        colSablonP.AggregateFormatString = Nothing
        colSablonP.FormatString = Nothing
        colSablonP.HeaderText = "Șabloane Plată"
        colSablonP.HeaderTextAlign = ContentAlignment.MiddleCenter
        colSablonP.Key = "nume"
        colSablonP.OptionGroup = Nothing
        colSablonP.ReadOnly = True
        colSablonP.Width = 300
        lstPlata.Columns.Add(colSablonP)
        lstPlata.Dock = DockStyle.Fill
        lstPlata.Enabled = False
        lstPlata.FillColumnKey = "nume"
        lstPlata.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstPlata.Location = New Point(0, 646)
        lstPlata.Margin = New Padding(0, 0, 6, 0)
        lstPlata.Name = "lstPlata"
        lstPlata.ReadOnlyGrid = True
        lstPlata.Size = New Size(414, 254)
        lstPlata.TabIndex = 6
        '
        ' gridPlata
        '
        gridPlata.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridPlata.BackColor = SystemColors.Window
        gridPlata.ColumnFillMode = KBotFillMode.SpecificColumn
        colPlNrOp.AggregateFormatString = Nothing
        colPlNrOp.FormatString = Nothing
        colPlNrOp.HeaderText = "Număr O.P."
        colPlNrOp.HeaderTextAlign = ContentAlignment.MiddleCenter
        colPlNrOp.HeaderTooltip = "Numărul ordinului de plată afișat înainte de salvare este PROVIZORIU; cel real se vede după salvare."
        colPlNrOp.Key = "nrop"
        colPlNrOp.OptionGroup = Nothing
        colPlNrOp.ReadOnly = True
        colPlNrOp.TextAlign = ContentAlignment.MiddleCenter
        colPlNrOp.Width = 190
        colPlData.AggregateFormatString = Nothing
        colPlData.FormatString = "dd.MM.yyyy"
        colPlData.HeaderText = "Data O.P."
        colPlData.HeaderTextAlign = ContentAlignment.MiddleCenter
        colPlData.HeaderTooltip = "Data plății și a ordinelor de plată (în anul de lucru), zz.ll.aaaa."
        colPlData.Key = "data"
        colPlData.OptionGroup = Nothing
        colPlData.TextAlign = ContentAlignment.MiddleCenter
        colPlData.ValueType = KBotValueType.DateTime
        colPlData.Width = 140
        colPlNota.AggregateFormatString = Nothing
        colPlNota.ColumnType = KBotColumnType.Combo
        colPlNota.CommitOnSelect = True
        colPlNota.FormatString = Nothing
        colPlNota.HeaderText = "Nota contabilă"
        colPlNota.HeaderTextAlign = ContentAlignment.MiddleCenter
        colPlNota.HeaderTooltip = "Obligatorie: nota contabilă a plății. Alegeți una existentă sau scrieți un număr nou."
        colPlNota.Key = "nota"
        colPlNota.OptionGroup = Nothing
        colPlNota.TextAlign = ContentAlignment.MiddleCenter
        colPlNota.Width = 150
        colPlDocumente.AggregateFormatString = Nothing
        colPlDocumente.FormatString = Nothing
        colPlDocumente.HeaderText = "Documente"
        colPlDocumente.HeaderTextAlign = ContentAlignment.MiddleCenter
        colPlDocumente.HeaderTooltip = "Documentul de evidențiere plătit."
        colPlDocumente.Key = "documente"
        colPlDocumente.OptionGroup = Nothing
        colPlDocumente.ReadOnly = True
        colPlDocumente.TextAlign = ContentAlignment.MiddleCenter
        colPlDocumente.Width = 160
        colPlExplicatie.AggregateFormatString = Nothing
        colPlExplicatie.FormatString = Nothing
        colPlExplicatie.HeaderText = "Explicație O.P."
        colPlExplicatie.HeaderTextAlign = ContentAlignment.MiddleCenter
        colPlExplicatie.HeaderTooltip = "Textul ordinului la «un singur ordin de plată»; la celelalte moduri fiecare ordin ia explicația bursei lui."
        colPlExplicatie.Key = "explicatie"
        colPlExplicatie.OptionGroup = Nothing
        colPlExplicatie.Width = 260
        colPlBenef.AggregateFormatString = Nothing
        colPlBenef.FormatString = Nothing
        colPlBenef.HeaderText = "Beneficiar"
        colPlBenef.HeaderTextAlign = ContentAlignment.MiddleCenter
        colPlBenef.Key = "benef"
        colPlBenef.OptionGroup = Nothing
        colPlBenef.ReadOnly = True
        colPlBenef.Visible = KBotColumnVisibility.Hidden
        colPlBenef.Width = 240
        colPlValoare.Aggregate = KBotAggregate.Sum
        colPlValoare.AggregateFormatString = Nothing
        colPlValoare.DecimalPlaces = 2
        colPlValoare.Format = KBotFormat.Standard
        colPlValoare.FormatString = Nothing
        colPlValoare.HeaderText = "Valoare"
        colPlValoare.HeaderTextAlign = ContentAlignment.MiddleCenter
        colPlValoare.Key = "valoare"
        colPlValoare.OptionGroup = Nothing
        colPlValoare.ReadOnly = True
        colPlValoare.TextAlign = ContentAlignment.MiddleRight
        colPlValoare.ValueType = KBotValueType.Number
        colPlValoare.Width = 150
        colPlCodAng.AggregateFormatString = Nothing
        colPlCodAng.FormatString = Nothing
        colPlCodAng.HeaderText = "Cod angajament"
        colPlCodAng.HeaderTextAlign = ContentAlignment.MiddleCenter
        colPlCodAng.HeaderTooltip = "Opțional. Gol: se ia codul partenerului, când are unul."
        colPlCodAng.Key = "codang"
        colPlCodAng.OptionGroup = Nothing
        colPlCodAng.TextAlign = ContentAlignment.MiddleCenter
        colPlCodAng.Width = 170
        colPlCodInd.AggregateFormatString = Nothing
        colPlCodInd.FormatString = Nothing
        colPlCodInd.HeaderText = "Cod indicator"
        colPlCodInd.HeaderTextAlign = ContentAlignment.MiddleCenter
        colPlCodInd.HeaderTooltip = "Opțional. Gol: se ia indicatorul partenerului, când are unul."
        colPlCodInd.Key = "codind"
        colPlCodInd.OptionGroup = Nothing
        colPlCodInd.TextAlign = ContentAlignment.MiddleCenter
        colPlCodInd.Width = 150
        gridPlata.Columns.Add(colPlNrOp)
        gridPlata.Columns.Add(colPlData)
        gridPlata.Columns.Add(colPlNota)
        gridPlata.Columns.Add(colPlDocumente)
        gridPlata.Columns.Add(colPlExplicatie)
        gridPlata.Columns.Add(colPlBenef)
        gridPlata.Columns.Add(colPlValoare)
        gridPlata.Columns.Add(colPlCodAng)
        gridPlata.Columns.Add(colPlCodInd)
        gridPlata.Dock = DockStyle.Fill
        gridPlata.Enabled = False
        gridPlata.FillColumnKey = "explicatie"
        gridPlata.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridPlata.FooterVisible = True
        gridPlata.Location = New Point(420, 646)
        gridPlata.Margin = New Padding(0)
        gridPlata.Name = "gridPlata"
        gridPlata.Size = New Size(1265, 254)
        gridPlata.TabIndex = 7
        '
        ' BursePage
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(splitPagina)
        Margin = New Padding(4)
        Name = "BursePage"
        Size = New Size(1685, 900)
        splitPlata.Panel1.ResumeLayout(False)
        splitPlata.Panel2.ResumeLayout(False)
        CType(splitPlata, ComponentModel.ISupportInitialize).EndInit()
        splitPlata.ResumeLayout(False)
        splitEvidenta.Panel1.ResumeLayout(False)
        splitEvidenta.Panel2.ResumeLayout(False)
        CType(splitEvidenta, ComponentModel.ISupportInitialize).EndInit()
        splitEvidenta.ResumeLayout(False)
        tlyFiltre.ResumeLayout(False)
        splitSectiuni.Panel1.ResumeLayout(False)
        splitSectiuni.Panel2.ResumeLayout(False)
        CType(splitSectiuni, ComponentModel.ISupportInitialize).EndInit()
        splitSectiuni.ResumeLayout(False)
        splitBeneficiari.Panel1.ResumeLayout(False)
        splitBeneficiari.Panel2.ResumeLayout(False)
        CType(splitBeneficiari, ComponentModel.ISupportInitialize).EndInit()
        splitBeneficiari.ResumeLayout(False)
        splitPagina.Panel1.ResumeLayout(False)
        splitPagina.Panel2.ResumeLayout(False)
        CType(splitPagina, ComponentModel.ISupportInitialize).EndInit()
        splitPagina.ResumeLayout(False)
        CType(gridBeneficiari, ComponentModel.ISupportInitialize).EndInit()
        tlyClsf.ResumeLayout(False)
        tlyOptiuni.ResumeLayout(False)
        CType(lstEvidentiere, ComponentModel.ISupportInitialize).EndInit()
        CType(gridEvidenta, ComponentModel.ISupportInitialize).EndInit()
        CType(lstPlata, ComponentModel.ISupportInitialize).EndInit()
        CType(gridPlata, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents splitPagina As SplitContainer
    Friend WithEvents splitBeneficiari As SplitContainer
    Friend WithEvents splitSectiuni As SplitContainer
    Friend WithEvents tlyFiltre As KBotTableLayoutPanel
    Friend WithEvents splitEvidenta As SplitContainer
    Friend WithEvents splitPlata As SplitContainer
    Friend WithEvents tree As AdvancedTreeControl
    Friend WithEvents gridBeneficiari As KBotDataView
    Friend WithEvents tlyClsf As KBotTableLayoutPanel
    Friend WithEvents lblClsf As KBotLabel
    Friend WithEvents cmbClsf As ClasificatiiCombo
    Friend WithEvents tlyOptiuni As KBotTableLayoutPanel
    Friend WithEvents chkOpPeBeneficiar As KBotCheckBox
    Friend WithEvents chkOperatiiPeBeneficiar As KBotCheckBox
    Friend WithEvents lstEvidentiere As KBotDataView
    Friend WithEvents gridEvidenta As KBotDataView
    Friend WithEvents lstPlata As KBotDataView
    Friend WithEvents gridPlata As KBotDataView
End Class
