Imports KBot.Controls

' «Ordine de plata» / OP Cod Bare page (slices AV02-10, OP01-01; the Access forms OPuri and OPuri_sub). Layout (operator's sketch, 09.12.2026):
'   left  : the tree of the orders (months, newest first, with the total of each; or grouped by supplier) with a search bar and the options of the header
'   right : the data of the order selected (number, date, value, explanation, classification, codes, payer and beneficiary with their IBAN and bank), read only until «Adauga» / «Modifica»,
'           over a nav list with three grids (invoices paid by the order / open invoices of the beneficiary / open invoices of the previous year)
' Every side sits in a user-resizable splitter (docs rule: trees and grids live in resizable panels). All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class OpuriPage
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
        Dim KBotDataColumn1 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn2 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn3 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn6 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn7 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn8 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn9 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn10 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn11 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn12 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn13 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn14 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn15 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn16 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn17 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn18 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn19 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn20 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn21 As KBotDataColumn = New KBotDataColumn()
        Dim KBotNavItem1 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem2 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem3 As KBotNavItem = New KBotNavItem()
        tips = New KBotToolTip(components)
        splitDreapta = New SplitContainer()
        tlyDetalii = New KBotTableLayoutPanel()
        lblNrOP = New KBotLabel()
        txtNrOP = New KBotTextBox()
        lblData = New KBotLabel()
        dtpData = New KBotDatePicker()
        lblValoare = New KBotLabel()
        txtValoare = New KBotTextBox()
        lblCodProgram = New KBotLabel()
        txtCodProgram = New KBotTextBox()
        lblExplicatie = New KBotLabel()
        txtExplicatie = New KBotTextBox()
        gridParteneri = New KBotDataView()
        tlyView = New KBotTableLayoutPanel()
        pnlNav = New Panel()
        navFacturi = New KBotNavList()
        pnlView = New Panel()
        gridAsociate = New KBotDataView()
        gridNeasociate = New KBotDataView()
        gridAnterior = New KBotDataView()
        CType(splitDreapta, ComponentModel.ISupportInitialize).BeginInit()
        splitDreapta.Panel1.SuspendLayout()
        splitDreapta.Panel2.SuspendLayout()
        splitDreapta.SuspendLayout()
        tlyDetalii.SuspendLayout()
        CType(gridParteneri, ComponentModel.ISupportInitialize).BeginInit()
        tlyView.SuspendLayout()
        pnlNav.SuspendLayout()
        CType(navFacturi, ComponentModel.ISupportInitialize).BeginInit()
        pnlView.SuspendLayout()
        CType(gridAsociate, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridNeasociate, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridAnterior, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' splitDreapta
        '
        splitDreapta.Dock = DockStyle.Fill
        splitDreapta.Location = New Point(0, 0)
        splitDreapta.Margin = New Padding(0)
        splitDreapta.Name = "splitDreapta"
        splitDreapta.Orientation = Orientation.Horizontal
        splitDreapta.Panel1.AutoScroll = True
        splitDreapta.Panel1.Controls.Add(tlyDetalii)
        splitDreapta.Panel2.Controls.Add(tlyView)
        splitDreapta.Panel1MinSize = 150
        splitDreapta.Panel2MinSize = 200
        splitDreapta.Size = New Size(1239, 900)
        splitDreapta.SplitterDistance = 470
        splitDreapta.SplitterWidth = 6
        splitDreapta.TabIndex = 0
        '
        ' tlyDetalii
        '
        tlyDetalii.AutoFitToTheme = False
        tlyDetalii.ColumnCount = 4
        tlyDetalii.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlyDetalii.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlyDetalii.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlyDetalii.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlyDetalii.Controls.Add(lblNrOP, 0, 0)
        tlyDetalii.Controls.Add(lblData, 1, 0)
        tlyDetalii.Controls.Add(lblValoare, 2, 0)
        tlyDetalii.Controls.Add(lblCodProgram, 3, 0)
        tlyDetalii.Controls.Add(txtNrOP, 0, 1)
        tlyDetalii.Controls.Add(dtpData, 1, 1)
        tlyDetalii.Controls.Add(txtValoare, 2, 1)
        tlyDetalii.Controls.Add(txtCodProgram, 3, 1)
        tlyDetalii.Controls.Add(lblExplicatie, 0, 2)
        tlyDetalii.Controls.Add(txtExplicatie, 0, 3)
        tlyDetalii.Controls.Add(gridParteneri, 0, 4)
        tlyDetalii.SetColumnSpan(lblExplicatie, 4)
        tlyDetalii.SetColumnSpan(txtExplicatie, 4)
        tlyDetalii.SetColumnSpan(gridParteneri, 4)
        tlyDetalii.Dock = DockStyle.Top
        tlyDetalii.Location = New Point(0, 0)
        tlyDetalii.Margin = New Padding(0)
        tlyDetalii.Name = "tlyDetalii"
        tlyDetalii.Padding = New Padding(0)
        tlyDetalii.RowCount = 5
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 70F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 268F))
        tlyDetalii.Size = New Size(1239, 458)
        tlyDetalii.TabIndex = 0
        '
        ' lblNrOP
        '
        lblNrOP.BorderWidth = 0
        lblNrOP.Dock = DockStyle.Fill
        lblNrOP.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblNrOP.Location = New Point(0, 0)
        lblNrOP.Margin = New Padding(0, 0, 8, 2)
        lblNrOP.Name = "lblNrOP"
        lblNrOP.Size = New Size(352, 32)
        lblNrOP.TabIndex = 1
        lblNrOP.Text = "Număr OP"
        lblNrOP.TextAlign = ContentAlignment.BottomLeft
        '
        ' txtNrOP
        '
        txtNrOP.Dock = DockStyle.Fill
        txtNrOP.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNrOP.HorizontalScrollBarPadding = New Padding(0)
        txtNrOP.Location = New Point(0, 0)
        txtNrOP.Margin = New Padding(0, 0, 8, 6)
        txtNrOP.Multiline = False
        txtNrOP.Name = "txtNrOP"
        txtNrOP.ReadOnly = True
        txtNrOP.ScrollBars = ScrollBars.None
        txtNrOP.Size = New Size(352, 40)
        txtNrOP.TabIndex = 2
        txtNrOP.TextAlign = HorizontalAlignment.Center
        txtNrOP.TextPadding = New Padding(4, 0, 4, 0)
        tips.SetToolTipHeader(txtNrOP, "Număr OP")
        tips.SetToolTipText(txtNrOP, "Numărul ordinului de plată.")
        txtNrOP.VerticalScrollBarPadding = New Padding(0)
        '
        ' lblData
        '
        lblData.BorderWidth = 0
        lblData.Dock = DockStyle.Fill
        lblData.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblData.Location = New Point(0, 0)
        lblData.Margin = New Padding(0, 0, 8, 2)
        lblData.Name = "lblData"
        lblData.Size = New Size(352, 32)
        lblData.TabIndex = 3
        lblData.Text = "Data emiterii"
        lblData.TextAlign = ContentAlignment.BottomLeft
        '
        ' dtpData
        '
        dtpData.Dock = DockStyle.Fill
        dtpData.Enabled = False
        dtpData.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpData.Location = New Point(0, 0)
        dtpData.Margin = New Padding(0, 0, 8, 6)
        dtpData.Name = "dtpData"
        dtpData.Size = New Size(352, 40)
        dtpData.TabIndex = 4
        dtpData.TextPadding = New Padding(4, 0, 4, 0)
        tips.SetToolTipHeader(dtpData, "Data emiterii")
        tips.SetToolTipText(dtpData, "Data ordinului. Trebuie să fie în anul de lucru și după ultima lună închisă.")
        '
        ' lblValoare
        '
        lblValoare.BorderWidth = 0
        lblValoare.Dock = DockStyle.Fill
        lblValoare.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblValoare.Location = New Point(0, 0)
        lblValoare.Margin = New Padding(0, 0, 8, 2)
        lblValoare.Name = "lblValoare"
        lblValoare.Size = New Size(352, 32)
        lblValoare.TabIndex = 5
        lblValoare.Text = "Valoare (lei)"
        lblValoare.TextAlign = ContentAlignment.BottomLeft
        '
        ' txtValoare
        '
        txtValoare.Dock = DockStyle.Fill
        txtValoare.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtValoare.HorizontalScrollBarPadding = New Padding(0)
        txtValoare.Location = New Point(0, 0)
        txtValoare.Margin = New Padding(0, 0, 8, 6)
        txtValoare.Multiline = False
        txtValoare.Name = "txtValoare"
        txtValoare.ReadOnly = True
        txtValoare.ScrollBars = ScrollBars.None
        txtValoare.Size = New Size(352, 40)
        txtValoare.TabIndex = 6
        txtValoare.TextAlign = HorizontalAlignment.Right
        txtValoare.TextPadding = New Padding(4, 0, 4, 0)
        tips.SetToolTipHeader(txtValoare, "Valoare")
        tips.SetToolTipText(txtValoare, "Suma ordinului de plată, în lei.")
        txtValoare.VerticalScrollBarPadding = New Padding(0)
        '
        ' lblCodProgram
        '
        lblCodProgram.BorderWidth = 0
        lblCodProgram.Dock = DockStyle.Fill
        lblCodProgram.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblCodProgram.Location = New Point(0, 0)
        lblCodProgram.Margin = New Padding(0, 0, 0, 2)
        lblCodProgram.Name = "lblCodProgram"
        lblCodProgram.Size = New Size(352, 32)
        lblCodProgram.TabIndex = 7
        lblCodProgram.Text = "Cod program"
        lblCodProgram.TextAlign = ContentAlignment.BottomLeft
        '
        ' txtCodProgram
        '
        txtCodProgram.Dock = DockStyle.Fill
        txtCodProgram.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCodProgram.HorizontalScrollBarPadding = New Padding(0)
        txtCodProgram.Location = New Point(0, 0)
        txtCodProgram.Margin = New Padding(0, 0, 0, 6)
        txtCodProgram.Multiline = False
        txtCodProgram.Name = "txtCodProgram"
        txtCodProgram.ReadOnly = True
        txtCodProgram.ScrollBars = ScrollBars.None
        txtCodProgram.Size = New Size(352, 40)
        txtCodProgram.TabIndex = 8
        txtCodProgram.TextAlign = HorizontalAlignment.Center
        txtCodProgram.TextPadding = New Padding(4, 0, 4, 0)
        tips.SetToolTipHeader(txtCodProgram, "Cod program")
        tips.SetToolTipText(txtCodProgram, "Codul de program al ordinului.")
        txtCodProgram.VerticalScrollBarPadding = New Padding(0)
        '
        ' lblExplicatie
        '
        lblExplicatie.BorderWidth = 0
        lblExplicatie.Dock = DockStyle.Fill
        lblExplicatie.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblExplicatie.Location = New Point(0, 0)
        lblExplicatie.Margin = New Padding(0, 0, 0, 2)
        lblExplicatie.Name = "lblExplicatie"
        lblExplicatie.Size = New Size(352, 32)
        lblExplicatie.TabIndex = 9
        lblExplicatie.Text = "Explicație"
        lblExplicatie.TextAlign = ContentAlignment.BottomLeft
        '
        ' txtExplicatie
        '
        txtExplicatie.Dock = DockStyle.Fill
        txtExplicatie.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtExplicatie.HorizontalScrollBarPadding = New Padding(0)
        txtExplicatie.Location = New Point(0, 0)
        txtExplicatie.Margin = New Padding(0, 0, 0, 6)
        txtExplicatie.Multiline = True
        txtExplicatie.Name = "txtExplicatie"
        txtExplicatie.ReadOnly = True
        txtExplicatie.ScrollBars = ScrollBars.Vertical
        txtExplicatie.Size = New Size(352, 70)
        txtExplicatie.TabIndex = 10
        txtExplicatie.TextPadding = New Padding(4, 0, 4, 0)
        tips.SetToolTipHeader(txtExplicatie, "Explicație")
        tips.SetToolTipText(txtExplicatie, "Explicația ordinului de plată, așa cum apare pe document.")
        txtExplicatie.VerticalScrollBarPadding = New Padding(0)
        '
        ' gridParteneri (slice OP01-01: payer and beneficiary in one grid; the cells are typed per row in OpuriPage.Parteneri.vb)
        '
        KBotDataColumn1.AggregateFormatString = Nothing
        KBotDataColumn1.AllowFiltering = False
        KBotDataColumn1.AllowSort = False
        KBotDataColumn1.FormatString = Nothing
        KBotDataColumn1.HeaderText = ""
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Key = "eticheta"
        KBotDataColumn1.OptionGroup = Nothing
        KBotDataColumn1.ReadOnly = True
        KBotDataColumn1.Resizable = False
        KBotDataColumn1.TextAlign = ContentAlignment.MiddleLeft
        KBotDataColumn1.Width = 110
        KBotDataColumn2.AggregateFormatString = Nothing
        KBotDataColumn2.AllowFiltering = False
        KBotDataColumn2.AllowSort = False
        KBotDataColumn2.ColumnFont = New Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        KBotDataColumn2.ColumnType = KBotColumnType.Combo
        KBotDataColumn2.CommitOnSelect = True
        KBotDataColumn2.FormatString = Nothing
        KBotDataColumn2.HeaderText = "Plătitor"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "platitor"
        KBotDataColumn2.OptionGroup = Nothing
        KBotDataColumn2.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Width = 100
        KBotDataColumn2.WidthPercent = 50D
        KBotDataColumn3.AggregateFormatString = Nothing
        KBotDataColumn3.AllowFiltering = False
        KBotDataColumn3.AllowSort = False
        KBotDataColumn3.ColumnFont = New Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        KBotDataColumn3.ColumnType = KBotColumnType.Combo
        KBotDataColumn3.CommitOnSelect = True
        KBotDataColumn3.FormatString = Nothing
        KBotDataColumn3.HeaderText = "Beneficiar"
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Key = "beneficiar"
        KBotDataColumn3.OptionGroup = Nothing
        KBotDataColumn3.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Width = 20
        gridParteneri.AlternatingRows = False
        gridParteneri.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridParteneri.BackColor = SystemColors.Window
        gridParteneri.ColumnFillMode = KBotFillMode.SpecificColumn
        gridParteneri.Columns.Add(KBotDataColumn1)
        gridParteneri.Columns.Add(KBotDataColumn2)
        gridParteneri.Columns.Add(KBotDataColumn3)
        gridParteneri.Dock = DockStyle.Fill
        gridParteneri.FillColumnKey = "beneficiar"
        gridParteneri.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridParteneri.Location = New Point(0, 0)
        gridParteneri.Margin = New Padding(0)
        gridParteneri.Name = "gridParteneri"
        gridParteneri.ReadOnlyGrid = True
        gridParteneri.Size = New Size(1231, 268)
        gridParteneri.TabIndex = 11
        '
        ' tlyView
        '
        tlyView.AutoFitToTheme = False
        tlyView.ColumnCount = 1
        tlyView.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyView.Controls.Add(pnlNav, 0, 0)
        tlyView.Controls.Add(pnlView, 0, 1)
        tlyView.Dock = DockStyle.Fill
        tlyView.Location = New Point(0, 0)
        tlyView.Margin = New Padding(0)
        tlyView.Name = "tlyView"
        tlyView.RowCount = 2
        tlyView.RowStyles.Add(New RowStyle(SizeType.Absolute, 51F))
        tlyView.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyView.Size = New Size(949, 464)
        tlyView.TabIndex = 0
        '
        ' pnlNav (the frame of the bar: its colour is set in ApplyTheme)
        '
        pnlNav.Controls.Add(navFacturi)
        pnlNav.Dock = DockStyle.Fill
        pnlNav.Margin = New Padding(0, 6, 0, 0)
        pnlNav.Name = "pnlNav"
        pnlNav.Padding = New Padding(2, 2, 2, 0)
        pnlNav.Size = New Size(949, 45)
        pnlNav.TabIndex = 0
        '
        ' navFacturi
        '
        navFacturi.Dock = DockStyle.Fill
        navFacturi.FooterBorderVisible = False
        navFacturi.IconSize = 16
        navFacturi.ItemCornerRadius = 2
        navFacturi.ItemPadding = New Padding(3)
        KBotNavItem1.AutoSize = True
        KBotNavItem1.Image = My.Resources.Resources.invoice
        KBotNavItem1.Key = "asociate"
        KBotNavItem1.Text = "Facturi asociate"
        KBotNavItem2.AutoSize = True
        KBotNavItem2.Image = My.Resources.Resources.add_fact
        KBotNavItem2.Key = "neasociate"
        KBotNavItem2.Text = "Facturi neasociate"
        KBotNavItem3.AutoSize = True
        KBotNavItem3.Image = My.Resources.Resources.istoric_32
        KBotNavItem3.Key = "anterior"
        KBotNavItem3.Text = "Facturi an anterior"
        navFacturi.Items.Add(KBotNavItem1)
        navFacturi.Items.Add(KBotNavItem2)
        navFacturi.Items.Add(KBotNavItem3)
        navFacturi.Location = New Point(2, 2)
        navFacturi.Margin = New Padding(0)
        navFacturi.Name = "navFacturi"
        navFacturi.Orientation = KBotNavOrientation.Horizontal
        navFacturi.SelectedKey = "asociate"
        navFacturi.Size = New Size(945, 43)
        navFacturi.TabIndex = 0
        '
        ' pnlView
        '
        pnlView.Controls.Add(gridAsociate)
        pnlView.Controls.Add(gridNeasociate)
        pnlView.Controls.Add(gridAnterior)
        pnlView.Dock = DockStyle.Fill
        pnlView.Location = New Point(0, 51)
        pnlView.Margin = New Padding(0)
        pnlView.Name = "pnlView"
        pnlView.Size = New Size(949, 413)
        pnlView.TabIndex = 1
        '
        ' gridAsociate
        '
        gridAsociate.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridAsociate.BackColor = SystemColors.Window
        gridAsociate.ColumnFillMode = KBotFillMode.SpecificColumn
        KBotDataColumn6.AggregateFormatString = Nothing
        KBotDataColumn6.FormatString = Nothing
        KBotDataColumn6.HeaderText = "Document"
        KBotDataColumn6.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Key = "numar"
        KBotDataColumn6.OptionGroup = Nothing
        KBotDataColumn6.ReadOnly = True
        KBotDataColumn6.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Width = 220
        KBotDataColumn7.AggregateFormatString = Nothing
        KBotDataColumn7.FormatString = Nothing
        KBotDataColumn7.HeaderText = "Data"
        KBotDataColumn7.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn7.Key = "data"
        KBotDataColumn7.OptionGroup = Nothing
        KBotDataColumn7.ReadOnly = True
        KBotDataColumn7.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn7.Width = 150
        KBotDataColumn8.AggregateFormatString = Nothing
        KBotDataColumn8.DecimalPlaces = 2
        KBotDataColumn8.Format = KBotFormat.Standard
        KBotDataColumn8.FormatString = Nothing
        KBotDataColumn8.HeaderText = "Valoare factură"
        KBotDataColumn8.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn8.Key = "valoare"
        KBotDataColumn8.OptionGroup = Nothing
        KBotDataColumn8.ReadOnly = True
        KBotDataColumn8.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn8.ValueType = KBotValueType.Number
        KBotDataColumn8.Width = 180
        KBotDataColumn9.Aggregate = KBotAggregate.Sum
        KBotDataColumn9.AggregateFormatString = Nothing
        KBotDataColumn9.DecimalPlaces = 2
        KBotDataColumn9.Format = KBotFormat.Standard
        KBotDataColumn9.FormatString = Nothing
        KBotDataColumn9.HeaderText = "Plătit pe OP"
        KBotDataColumn9.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn9.Key = "platit"
        KBotDataColumn9.OptionGroup = Nothing
        KBotDataColumn9.HeaderTooltip = "Cât din factură plătește acest ordin. Nu poate depăși restul de plată. Zero scoate factura din ordin."
        KBotDataColumn9.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn9.ValueType = KBotValueType.Number
        KBotDataColumn9.Width = 180
        gridAsociate.Columns.Add(KBotDataColumn6)
        gridAsociate.Columns.Add(KBotDataColumn7)
        gridAsociate.Columns.Add(KBotDataColumn8)
        gridAsociate.Columns.Add(KBotDataColumn9)
        gridAsociate.Dock = DockStyle.Fill
        gridAsociate.FillColumnKey = "numar"
        gridAsociate.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridAsociate.FooterVisible = True
        gridAsociate.Location = New Point(0, 0)
        gridAsociate.Margin = New Padding(0)
        gridAsociate.Name = "gridAsociate"
        gridAsociate.Size = New Size(949, 413)
        gridAsociate.TabIndex = 0
        '
        ' gridNeasociate
        '
        gridNeasociate.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridNeasociate.BackColor = SystemColors.Window
        gridNeasociate.ColumnFillMode = KBotFillMode.SpecificColumn
        KBotDataColumn10.AggregateFormatString = Nothing
        KBotDataColumn10.FormatString = Nothing
        KBotDataColumn10.HeaderText = "Document"
        KBotDataColumn10.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn10.Key = "numar"
        KBotDataColumn10.OptionGroup = Nothing
        KBotDataColumn10.ReadOnly = True
        KBotDataColumn10.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn10.Width = 220
        KBotDataColumn11.AggregateFormatString = Nothing
        KBotDataColumn11.FormatString = Nothing
        KBotDataColumn11.HeaderText = "Data"
        KBotDataColumn11.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn11.Key = "data"
        KBotDataColumn11.OptionGroup = Nothing
        KBotDataColumn11.ReadOnly = True
        KBotDataColumn11.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn11.Width = 150
        KBotDataColumn12.AggregateFormatString = Nothing
        KBotDataColumn12.FormatString = Nothing
        KBotDataColumn12.HeaderText = "Fel"
        KBotDataColumn12.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn12.Key = "fel"
        KBotDataColumn12.OptionGroup = Nothing
        KBotDataColumn12.ReadOnly = True
        KBotDataColumn12.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn12.Width = 150
        KBotDataColumn13.AggregateFormatString = Nothing
        KBotDataColumn13.DecimalPlaces = 2
        KBotDataColumn13.Format = KBotFormat.Standard
        KBotDataColumn13.FormatString = Nothing
        KBotDataColumn13.HeaderText = "Valoare"
        KBotDataColumn13.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn13.Key = "valoare"
        KBotDataColumn13.OptionGroup = Nothing
        KBotDataColumn13.ReadOnly = True
        KBotDataColumn13.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn13.ValueType = KBotValueType.Number
        KBotDataColumn13.Width = 170
        KBotDataColumn14.Aggregate = KBotAggregate.Sum
        KBotDataColumn14.AggregateFormatString = Nothing
        KBotDataColumn14.DecimalPlaces = 2
        KBotDataColumn14.Format = KBotFormat.Standard
        KBotDataColumn14.FormatString = Nothing
        KBotDataColumn14.HeaderText = "Rest de plată"
        KBotDataColumn14.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn14.Key = "rest"
        KBotDataColumn14.OptionGroup = Nothing
        KBotDataColumn14.ReadOnly = True
        KBotDataColumn14.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn14.ValueType = KBotValueType.Number
        KBotDataColumn14.Width = 170
        KBotDataColumn15.Aggregate = KBotAggregate.Sum
        KBotDataColumn15.AggregateFormatString = Nothing
        KBotDataColumn15.DecimalPlaces = 2
        KBotDataColumn15.Format = KBotFormat.Standard
        KBotDataColumn15.FormatString = Nothing
        KBotDataColumn15.HeaderText = "De plată"
        KBotDataColumn15.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn15.Key = "platit"
        KBotDataColumn15.OptionGroup = Nothing
        KBotDataColumn15.HeaderTooltip = "Cât plătește acest ordin din factură. Nu poate depăși restul de plată."
        KBotDataColumn15.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn15.ValueType = KBotValueType.Number
        KBotDataColumn15.Width = 170
        gridNeasociate.Columns.Add(KBotDataColumn10)
        gridNeasociate.Columns.Add(KBotDataColumn11)
        gridNeasociate.Columns.Add(KBotDataColumn12)
        gridNeasociate.Columns.Add(KBotDataColumn13)
        gridNeasociate.Columns.Add(KBotDataColumn14)
        gridNeasociate.Columns.Add(KBotDataColumn15)
        gridNeasociate.Dock = DockStyle.Fill
        gridNeasociate.FillColumnKey = "numar"
        gridNeasociate.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridNeasociate.FooterVisible = True
        gridNeasociate.Location = New Point(0, 0)
        gridNeasociate.Margin = New Padding(0)
        gridNeasociate.Name = "gridNeasociate"
        gridNeasociate.Size = New Size(949, 413)
        gridNeasociate.TabIndex = 1
        gridNeasociate.Visible = False
        '
        ' gridAnterior
        '
        gridAnterior.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridAnterior.BackColor = SystemColors.Window
        gridAnterior.ColumnFillMode = KBotFillMode.SpecificColumn
        KBotDataColumn16.AggregateFormatString = Nothing
        KBotDataColumn16.FormatString = Nothing
        KBotDataColumn16.HeaderText = "Document"
        KBotDataColumn16.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn16.Key = "numar"
        KBotDataColumn16.OptionGroup = Nothing
        KBotDataColumn16.ReadOnly = True
        KBotDataColumn16.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn16.Width = 220
        KBotDataColumn17.AggregateFormatString = Nothing
        KBotDataColumn17.FormatString = Nothing
        KBotDataColumn17.HeaderText = "Data"
        KBotDataColumn17.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn17.Key = "data"
        KBotDataColumn17.OptionGroup = Nothing
        KBotDataColumn17.ReadOnly = True
        KBotDataColumn17.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn17.Width = 150
        KBotDataColumn18.AggregateFormatString = Nothing
        KBotDataColumn18.FormatString = Nothing
        KBotDataColumn18.HeaderText = "Fel"
        KBotDataColumn18.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn18.Key = "fel"
        KBotDataColumn18.OptionGroup = Nothing
        KBotDataColumn18.ReadOnly = True
        KBotDataColumn18.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn18.Width = 150
        KBotDataColumn19.AggregateFormatString = Nothing
        KBotDataColumn19.DecimalPlaces = 2
        KBotDataColumn19.Format = KBotFormat.Standard
        KBotDataColumn19.FormatString = Nothing
        KBotDataColumn19.HeaderText = "Valoare"
        KBotDataColumn19.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn19.Key = "valoare"
        KBotDataColumn19.OptionGroup = Nothing
        KBotDataColumn19.ReadOnly = True
        KBotDataColumn19.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn19.ValueType = KBotValueType.Number
        KBotDataColumn19.Width = 170
        KBotDataColumn20.Aggregate = KBotAggregate.Sum
        KBotDataColumn20.AggregateFormatString = Nothing
        KBotDataColumn20.DecimalPlaces = 2
        KBotDataColumn20.Format = KBotFormat.Standard
        KBotDataColumn20.FormatString = Nothing
        KBotDataColumn20.HeaderText = "Rest de plată"
        KBotDataColumn20.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn20.Key = "rest"
        KBotDataColumn20.OptionGroup = Nothing
        KBotDataColumn20.ReadOnly = True
        KBotDataColumn20.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn20.ValueType = KBotValueType.Number
        KBotDataColumn20.Width = 170
        KBotDataColumn21.Aggregate = KBotAggregate.Sum
        KBotDataColumn21.AggregateFormatString = Nothing
        KBotDataColumn21.DecimalPlaces = 2
        KBotDataColumn21.Format = KBotFormat.Standard
        KBotDataColumn21.FormatString = Nothing
        KBotDataColumn21.HeaderText = "De plată"
        KBotDataColumn21.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn21.Key = "platit"
        KBotDataColumn21.OptionGroup = Nothing
        KBotDataColumn21.HeaderTooltip = "Cât plătește acest ordin din factură. Nu poate depăși restul de plată."
        KBotDataColumn21.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn21.ValueType = KBotValueType.Number
        KBotDataColumn21.Width = 170
        gridAnterior.Columns.Add(KBotDataColumn16)
        gridAnterior.Columns.Add(KBotDataColumn17)
        gridAnterior.Columns.Add(KBotDataColumn18)
        gridAnterior.Columns.Add(KBotDataColumn19)
        gridAnterior.Columns.Add(KBotDataColumn20)
        gridAnterior.Columns.Add(KBotDataColumn21)
        gridAnterior.Dock = DockStyle.Fill
        gridAnterior.FillColumnKey = "numar"
        gridAnterior.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridAnterior.FooterVisible = True
        gridAnterior.Location = New Point(0, 0)
        gridAnterior.Margin = New Padding(0)
        gridAnterior.Name = "gridAnterior"
        gridAnterior.Size = New Size(949, 413)
        gridAnterior.TabIndex = 2
        gridAnterior.Visible = False
        '
        ' OpuriPage
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(splitDreapta)
        Font = New Font("Calibri", 9F)
        Name = "OpuriPage"
        Size = New Size(1170, 900)
        splitDreapta.Panel1.ResumeLayout(False)
        splitDreapta.Panel2.ResumeLayout(False)
        CType(splitDreapta, ComponentModel.ISupportInitialize).EndInit()
        splitDreapta.ResumeLayout(False)
        tlyDetalii.ResumeLayout(False)
        CType(gridParteneri, ComponentModel.ISupportInitialize).EndInit()
        tlyView.ResumeLayout(False)
        pnlNav.ResumeLayout(False)
        CType(navFacturi, ComponentModel.ISupportInitialize).EndInit()
        pnlView.ResumeLayout(False)
        CType(gridAsociate, ComponentModel.ISupportInitialize).EndInit()
        CType(gridNeasociate, ComponentModel.ISupportInitialize).EndInit()
        CType(gridAnterior, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents splitDreapta As SplitContainer
    Friend WithEvents tlyDetalii As KBotTableLayoutPanel
    Friend WithEvents lblNrOP As KBotLabel
    Friend WithEvents txtNrOP As KBotTextBox
    Friend WithEvents lblData As KBotLabel
    Friend WithEvents dtpData As KBotDatePicker
    Friend WithEvents lblValoare As KBotLabel
    Friend WithEvents txtValoare As KBotTextBox
    Friend WithEvents lblCodProgram As KBotLabel
    Friend WithEvents txtCodProgram As KBotTextBox
    Friend WithEvents lblExplicatie As KBotLabel
    Friend WithEvents txtExplicatie As KBotTextBox
    Friend WithEvents gridParteneri As KBotDataView
    Friend WithEvents tlyView As KBotTableLayoutPanel
    Friend WithEvents pnlNav As Panel
    Friend WithEvents navFacturi As KBotNavList
    Friend WithEvents pnlView As Panel
    Friend WithEvents gridAsociate As KBotDataView
    Friend WithEvents gridNeasociate As KBotDataView
    Friend WithEvents gridAnterior As KBotDataView
End Class
