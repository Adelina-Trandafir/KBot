Imports KBot.Controls

' «Valori si reguli de calcul»: the editions of the national values, only for reading (slice BRS0-03).
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BurseValoriForm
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
        Dim col_gridVacante_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridVacante_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridVacante_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridVacante_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridClase_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridClase_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridClase_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridClase_4 As KBotDataColumn = New KBotDataColumn()
        Dim item_navPagini_1 As KBotNavItem = New KBotNavItem()
        Dim item_navPagini_2 As KBotNavItem = New KBotNavItem()
        Dim item_navPagini_3 As KBotNavItem = New KBotNavItem()
        Dim col_gridEditii_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridEditii_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridEditii_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridEditii_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridEditii_5 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridValori_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridValori_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridValori_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridValori_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridValori_5 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridValori_6 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridValori_7 As KBotDataColumn = New KBotDataColumn()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        pnlPagini = New Panel()
        pnlValori = New Panel()
        splitValori = New SplitContainer()
        gridEditii = New KBotDataView()
        gridValori = New KBotDataView()
        tlyAlege = New KBotTableLayoutPanel()
        lblLuna = New KBotLabel()
        cmbLuna = New KBotComboBox()
        gridVacante = New KBotDataView()
        gridClase = New KBotDataView()
        navPagini = New KBotNavList()
        tlySubsol = New KBotTableLayoutPanel()
        btnRenunta = New Button()
        btnZileLibere = New Button()
        btnSalveaza = New Button()
        CType(gridVacante, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridClase, ComponentModel.ISupportInitialize).BeginInit()
        CType(navPagini, ComponentModel.ISupportInitialize).BeginInit()
        CType(splitValori, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridEditii, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridValori, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        pnlPagini.SuspendLayout()
        pnlValori.SuspendLayout()
        splitValori.Panel1.SuspendLayout()
        splitValori.Panel2.SuspendLayout()
        splitValori.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlCard, 0, 1)
        tlyMain.Controls.Add(tlySubsol, 0, 2)
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.RowCount = 3
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 52F))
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
        capBar.Text = "K-BOT — Nomenclatoare burse"
        capBar.Name = "capBar"
        capBar.TabIndex = 1
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(pnlPagini)
        pnlCard.Controls.Add(navPagini)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Margin = New Padding(0)
        pnlCard.Padding = New Padding(8, 6, 8, 6)
        pnlCard.Tag = "Card"
        pnlCard.Name = "pnlCard"
        pnlCard.TabIndex = 2
        '
        ' pnlPagini
        '
        pnlPagini.Controls.Add(pnlValori)
        pnlPagini.Controls.Add(gridVacante)
        pnlPagini.Controls.Add(gridClase)
        pnlPagini.Dock = DockStyle.Fill
        pnlPagini.Margin = New Padding(0)
        pnlPagini.Name = "pnlPagini"
        pnlPagini.TabIndex = 3
        '
        ' pnlValori
        '
        pnlValori.Controls.Add(splitValori)
        pnlValori.Controls.Add(tlyAlege)
        pnlValori.Dock = DockStyle.Fill
        pnlValori.Margin = New Padding(0)
        pnlValori.Name = "pnlValori"
        pnlValori.TabIndex = 4
        '
        ' splitValori
        '
        splitValori.Panel1.Controls.Add(gridEditii)
        splitValori.Panel2.Controls.Add(gridValori)
        splitValori.Dock = DockStyle.Fill
        splitValori.Margin = New Padding(0)
        splitValori.Orientation = Orientation.Horizontal
        splitValori.Size = New Size(1062, 470)
        splitValori.Panel1MinSize = 60
        splitValori.Panel2MinSize = 150
        splitValori.SplitterWidth = 6
        splitValori.SplitterDistance = 110
        splitValori.Name = "splitValori"
        splitValori.TabIndex = 5
        '
        ' gridEditii
        '
        col_gridEditii_1.AggregateFormatString = Nothing
        col_gridEditii_1.FormatString = Nothing
        col_gridEditii_1.HeaderText = "Se aplică din"
        col_gridEditii_1.Key = "dela"
        col_gridEditii_1.OptionGroup = Nothing
        col_gridEditii_1.Width = 110
        col_gridEditii_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridEditii_1.ReadOnly = True
        col_gridEditii_1.TextAlign = ContentAlignment.MiddleCenter
        gridEditii.Columns.Add(col_gridEditii_1)
        col_gridEditii_2.AggregateFormatString = Nothing
        col_gridEditii_2.FormatString = Nothing
        col_gridEditii_2.HeaderText = "Până la"
        col_gridEditii_2.Key = "panala"
        col_gridEditii_2.OptionGroup = Nothing
        col_gridEditii_2.Width = 110
        col_gridEditii_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridEditii_2.ReadOnly = True
        col_gridEditii_2.TextAlign = ContentAlignment.MiddleCenter
        gridEditii.Columns.Add(col_gridEditii_2)
        col_gridEditii_3.AggregateFormatString = Nothing
        col_gridEditii_3.FormatString = Nothing
        col_gridEditii_3.HeaderText = "Actul publicat"
        col_gridEditii_3.Key = "dataact"
        col_gridEditii_3.OptionGroup = Nothing
        col_gridEditii_3.Width = 110
        col_gridEditii_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridEditii_3.ReadOnly = True
        col_gridEditii_3.TextAlign = ContentAlignment.MiddleCenter
        gridEditii.Columns.Add(col_gridEditii_3)
        col_gridEditii_4.AggregateFormatString = Nothing
        col_gridEditii_4.FormatString = Nothing
        col_gridEditii_4.HeaderText = "Actul"
        col_gridEditii_4.Key = "descriere"
        col_gridEditii_4.OptionGroup = Nothing
        col_gridEditii_4.Width = 420
        col_gridEditii_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridEditii_4.ReadOnly = True
        gridEditii.Columns.Add(col_gridEditii_4)
        col_gridEditii_5.AggregateFormatString = Nothing
        col_gridEditii_5.FormatString = Nothing
        col_gridEditii_5.HeaderText = "În luna aleasă"
        col_gridEditii_5.Key = "aplicata"
        col_gridEditii_5.OptionGroup = Nothing
        col_gridEditii_5.Width = 110
        col_gridEditii_5.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridEditii_5.ReadOnly = True
        col_gridEditii_5.TextAlign = ContentAlignment.MiddleCenter
        gridEditii.Columns.Add(col_gridEditii_5)
        gridEditii.Dock = DockStyle.Fill
        gridEditii.Margin = New Padding(0)
        gridEditii.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridEditii.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridEditii.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridEditii.EscapeCancelsRow = False
        gridEditii.RowHeight = 24
        gridEditii.ReadOnlyGrid = True
        gridEditii.Name = "gridEditii"
        gridEditii.TabIndex = 6
        '
        ' gridValori
        '
        col_gridValori_1.AggregateFormatString = Nothing
        col_gridValori_1.FormatString = Nothing
        col_gridValori_1.HeaderText = "Valoarea"
        col_gridValori_1.Key = "nume"
        col_gridValori_1.OptionGroup = Nothing
        col_gridValori_1.Width = 360
        col_gridValori_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridValori_1.ReadOnly = True
        gridValori.Columns.Add(col_gridValori_1)
        col_gridValori_2.AggregateFormatString = Nothing
        col_gridValori_2.FormatString = Nothing
        col_gridValori_2.HeaderText = "Cât"
        col_gridValori_2.Key = "valoare"
        col_gridValori_2.OptionGroup = Nothing
        col_gridValori_2.Width = 70
        col_gridValori_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridValori_2.ReadOnly = True
        col_gridValori_2.ValueType = KBotValueType.Number
        col_gridValori_2.TextAlign = ContentAlignment.MiddleRight
        gridValori.Columns.Add(col_gridValori_2)
        col_gridValori_3.AggregateFormatString = Nothing
        col_gridValori_3.FormatString = Nothing
        col_gridValori_3.HeaderText = "Unitate"
        col_gridValori_3.Key = "unitate"
        col_gridValori_3.OptionGroup = Nothing
        col_gridValori_3.Width = 80
        col_gridValori_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridValori_3.ReadOnly = True
        gridValori.Columns.Add(col_gridValori_3)
        col_gridValori_4.AggregateFormatString = Nothing
        col_gridValori_4.FormatString = Nothing
        col_gridValori_4.HeaderText = "Înainte"
        col_gridValori_4.Key = "inainte"
        col_gridValori_4.OptionGroup = Nothing
        col_gridValori_4.Width = 70
        col_gridValori_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridValori_4.ReadOnly = True
        col_gridValori_4.ValueType = KBotValueType.Number
        col_gridValori_4.TextAlign = ContentAlignment.MiddleRight
        gridValori.Columns.Add(col_gridValori_4)
        col_gridValori_5.AggregateFormatString = Nothing
        col_gridValori_5.FormatString = Nothing
        col_gridValori_5.HeaderText = "Actul"
        col_gridValori_5.Key = "act"
        col_gridValori_5.OptionGroup = Nothing
        col_gridValori_5.Width = 240
        col_gridValori_5.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridValori_5.ReadOnly = True
        gridValori.Columns.Add(col_gridValori_5)
        col_gridValori_6.AggregateFormatString = Nothing
        col_gridValori_6.FormatString = Nothing
        col_gridValori_6.HeaderText = "Articol"
        col_gridValori_6.Key = "articol"
        col_gridValori_6.OptionGroup = Nothing
        col_gridValori_6.Width = 150
        col_gridValori_6.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridValori_6.ReadOnly = True
        gridValori.Columns.Add(col_gridValori_6)
        col_gridValori_7.AggregateFormatString = Nothing
        col_gridValori_7.FormatString = Nothing
        col_gridValori_7.HeaderText = "Sursa"
        col_gridValori_7.Key = "sursa"
        col_gridValori_7.OptionGroup = Nothing
        col_gridValori_7.Width = 340
        col_gridValori_7.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridValori_7.ReadOnly = True
        gridValori.Columns.Add(col_gridValori_7)
        gridValori.Dock = DockStyle.Fill
        gridValori.Margin = New Padding(0)
        gridValori.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridValori.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridValori.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridValori.EscapeCancelsRow = False
        gridValori.RowHeight = 24
        gridValori.ReadOnlyGrid = True
        gridValori.Name = "gridValori"
        gridValori.TabIndex = 7
        '
        ' tlyAlege
        '
        tlyAlege.Controls.Add(lblLuna, 0, 0)
        tlyAlege.Controls.Add(cmbLuna, 1, 0)
        tlyAlege.ColumnCount = 3
        tlyAlege.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 60F))
        tlyAlege.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 220F))
        tlyAlege.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyAlege.RowCount = 1
        tlyAlege.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyAlege.Margin = New Padding(0)
        tlyAlege.AutoFitToTheme = False
        tlyAlege.Dock = DockStyle.Top
        tlyAlege.Size = New Size(900, 38)
        tlyAlege.Name = "tlyAlege"
        tlyAlege.TabIndex = 8
        '
        ' lblLuna
        '
        lblLuna.Dock = DockStyle.Fill
        lblLuna.Margin = New Padding(0)
        lblLuna.Text = "Luna"
        lblLuna.TextAlign = ContentAlignment.MiddleLeft
        lblLuna.Name = "lblLuna"
        lblLuna.TabIndex = 7
        '
        ' cmbLuna
        '
        cmbLuna.Dock = DockStyle.Fill
        cmbLuna.Margin = New Padding(0, 3, 12, 3)
        cmbLuna.Editable = False
        cmbLuna.Name = "cmbLuna"
        cmbLuna.TabIndex = 8
        '
        ' gridVacante
        '
        col_gridVacante_1.AggregateFormatString = Nothing
        col_gridVacante_1.FormatString = Nothing
        col_gridVacante_1.HeaderText = "Vacanța"
        col_gridVacante_1.Key = "denumire"
        col_gridVacante_1.OptionGroup = Nothing
        col_gridVacante_1.Width = 230
        col_gridVacante_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridVacante.Columns.Add(col_gridVacante_1)
        col_gridVacante_2.AggregateFormatString = Nothing
        col_gridVacante_2.FormatString = Nothing
        col_gridVacante_2.HeaderText = "Prima zi"
        col_gridVacante_2.Key = "dela"
        col_gridVacante_2.OptionGroup = Nothing
        col_gridVacante_2.Width = 110
        col_gridVacante_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridVacante.Columns.Add(col_gridVacante_2)
        col_gridVacante_3.AggregateFormatString = Nothing
        col_gridVacante_3.FormatString = Nothing
        col_gridVacante_3.HeaderText = "Ultima zi"
        col_gridVacante_3.Key = "panala"
        col_gridVacante_3.OptionGroup = Nothing
        col_gridVacante_3.Width = 110
        col_gridVacante_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridVacante.Columns.Add(col_gridVacante_3)
        col_gridVacante_4.AggregateFormatString = Nothing
        col_gridVacante_4.FormatString = Nothing
        col_gridVacante_4.HeaderText = ""
        col_gridVacante_4.Key = "sterge"
        col_gridVacante_4.OptionGroup = Nothing
        col_gridVacante_4.Width = 34
        col_gridVacante_4.ColumnType = KBotColumnType.Button
        col_gridVacante_4.ButtonKind = KBotButtonKind.Delete
        col_gridVacante_4.MinWidth = 34
        col_gridVacante_4.Resizable = False
        gridVacante.Columns.Add(col_gridVacante_4)
        gridVacante.Dock = DockStyle.Fill
        gridVacante.Margin = New Padding(0)
        gridVacante.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridVacante.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridVacante.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridVacante.EscapeCancelsRow = False
        gridVacante.RowHeight = 24
        gridVacante.Name = "gridVacante"
        gridVacante.Visible = False
        gridVacante.TabIndex = 9
        '
        ' gridClase
        '
        col_gridClase_1.AggregateFormatString = Nothing
        col_gridClase_1.FormatString = Nothing
        col_gridClase_1.HeaderText = "Nivel (0 = pregătitoare)"
        col_gridClase_1.Key = "nivel"
        col_gridClase_1.OptionGroup = Nothing
        col_gridClase_1.Width = 160
        col_gridClase_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridClase_1.TextAlign = ContentAlignment.MiddleRight
        gridClase.Columns.Add(col_gridClase_1)
        col_gridClase_2.AggregateFormatString = Nothing
        col_gridClase_2.FormatString = Nothing
        col_gridClase_2.HeaderText = "Litera"
        col_gridClase_2.Key = "litera"
        col_gridClase_2.OptionGroup = Nothing
        col_gridClase_2.Width = 90
        col_gridClase_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridClase.Columns.Add(col_gridClase_2)
        col_gridClase_3.AggregateFormatString = Nothing
        col_gridClase_3.FormatString = Nothing
        col_gridClase_3.HeaderText = "Sfârșit cursuri (terminale)"
        col_gridClase_3.Key = "sfarsit"
        col_gridClase_3.OptionGroup = Nothing
        col_gridClase_3.Width = 180
        col_gridClase_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridClase.Columns.Add(col_gridClase_3)
        col_gridClase_4.AggregateFormatString = Nothing
        col_gridClase_4.FormatString = Nothing
        col_gridClase_4.HeaderText = "Rezultate examen"
        col_gridClase_4.Key = "rezultate"
        col_gridClase_4.OptionGroup = Nothing
        col_gridClase_4.Width = 150
        col_gridClase_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridClase.Columns.Add(col_gridClase_4)
        gridClase.Dock = DockStyle.Fill
        gridClase.Margin = New Padding(0)
        gridClase.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridClase.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridClase.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridClase.EscapeCancelsRow = False
        gridClase.RowHeight = 24
        gridClase.Visible = False
        gridClase.Name = "gridClase"
        gridClase.TabIndex = 10
        '
        ' navPagini
        '
        item_navPagini_1.AutoSize = True
        item_navPagini_1.Key = "valori"
        item_navPagini_1.Text = "Valori și reguli"
        navPagini.Items.Add(item_navPagini_1)
        item_navPagini_2.AutoSize = True
        item_navPagini_2.Key = "vacante"
        item_navPagini_2.Text = "Vacanțe"
        navPagini.Items.Add(item_navPagini_2)
        item_navPagini_3.AutoSize = True
        item_navPagini_3.Key = "clase"
        item_navPagini_3.Text = "Clase"
        navPagini.Items.Add(item_navPagini_3)
        navPagini.Dock = DockStyle.Top
        navPagini.Margin = New Padding(0)
        navPagini.Collapsible = False
        navPagini.ItemCornerRadius = 2
        navPagini.ItemGradient = 0
        navPagini.ItemPadding = New Padding(0)
        navPagini.Orientation = KBotNavOrientation.Horizontal
        navPagini.SelectedKey = "valori"
        navPagini.Size = New Size(900, 30)
        navPagini.Name = "navPagini"
        navPagini.TabIndex = 2
        '
        ' tlySubsol
        '
        tlySubsol.Controls.Add(btnRenunta, 0, 0)
        tlySubsol.Controls.Add(btnZileLibere, 1, 0)
        tlySubsol.Controls.Add(btnSalveaza, 3, 0)
        tlySubsol.ColumnCount = 4
        tlySubsol.ColumnStyles.Add(New ColumnStyle())
        tlySubsol.ColumnStyles.Add(New ColumnStyle())
        tlySubsol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlySubsol.ColumnStyles.Add(New ColumnStyle())
        tlySubsol.RowCount = 1
        tlySubsol.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlySubsol.Margin = New Padding(0)
        tlySubsol.AutoFitToTheme = False
        tlySubsol.Padding = New Padding(10, 8, 6, 8)
        tlySubsol.Size = New Size(600, 52)
        tlySubsol.Dock = DockStyle.Fill
        tlySubsol.Name = "tlySubsol"
        tlySubsol.TabIndex = 11
        '
        ' btnRenunta
        '
        btnRenunta.AutoSize = True
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Margin = New Padding(0, 0, 6, 0)
        btnRenunta.Padding = New Padding(10, 0, 10, 0)
        btnRenunta.Size = New Size(100, 34)
        btnRenunta.Text = "Închide"
        btnRenunta.UseVisualStyleBackColor = True
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.Name = "btnRenunta"
        btnRenunta.TabIndex = 12
        '
        ' btnZileLibere
        '
        btnZileLibere.AutoSize = True
        btnZileLibere.FlatStyle = FlatStyle.Flat
        btnZileLibere.Margin = New Padding(0, 0, 6, 0)
        btnZileLibere.Padding = New Padding(10, 0, 10, 0)
        btnZileLibere.Size = New Size(100, 34)
        btnZileLibere.Text = "Descarcă zile libere"
        btnZileLibere.UseVisualStyleBackColor = True
        btnZileLibere.Name = "btnZileLibere"
        btnZileLibere.Visible = False
        btnZileLibere.TabIndex = 13
        '
        ' btnSalveaza
        '
        btnSalveaza.AutoSize = True
        btnSalveaza.FlatStyle = FlatStyle.Flat
        btnSalveaza.Margin = New Padding(0, 0, 6, 0)
        btnSalveaza.Padding = New Padding(10, 0, 10, 0)
        btnSalveaza.Size = New Size(100, 34)
        btnSalveaza.Text = "Salvează"
        btnSalveaza.UseVisualStyleBackColor = True
        btnSalveaza.Name = "btnSalveaza"
        btnSalveaza.Visible = False
        btnSalveaza.TabIndex = 14
        '
        ' BurseValoriForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1080, 640)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(760, 420)
        Name = "BurseValoriForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Nomenclatoare burse"
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        pnlPagini.ResumeLayout(False)
        pnlValori.ResumeLayout(False)
        splitValori.Panel1.ResumeLayout(False)
        splitValori.Panel2.ResumeLayout(False)
        CType(splitValori, ComponentModel.ISupportInitialize).EndInit()
        splitValori.ResumeLayout(False)
        CType(gridEditii, ComponentModel.ISupportInitialize).EndInit()
        CType(gridValori, ComponentModel.ISupportInitialize).EndInit()
        CType(gridVacante, ComponentModel.ISupportInitialize).EndInit()
        CType(gridClase, ComponentModel.ISupportInitialize).EndInit()
        CType(navPagini, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents splitValori As SplitContainer
    Friend WithEvents gridEditii As KBotDataView
    Friend WithEvents gridValori As KBotDataView
    Friend WithEvents tlyAlege As KBotTableLayoutPanel
    Friend WithEvents lblLuna As KBotLabel
    Friend WithEvents cmbLuna As KBotComboBox
    Friend WithEvents pnlPagini As Panel
    Friend WithEvents pnlValori As Panel
    Friend WithEvents gridVacante As KBotDataView
    Friend WithEvents gridClase As KBotDataView
    Friend WithEvents navPagini As KBotNavList
    Friend WithEvents tlySubsol As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnZileLibere As Button
    Friend WithEvents btnSalveaza As Button
End Class
