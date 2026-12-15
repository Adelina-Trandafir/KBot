Imports KBot.Controls

' One pupil: the data, the class, who is paid and the approved scholarships (slice BRS0-02).
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BurseElevForm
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
        Dim col_gridDrepturi_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridDrepturi_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridDrepturi_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridDrepturi_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridDrepturi_5 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridDrepturi_6 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridDrepturi_7 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridDrepturi_8 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridDrepturi_9 As KBotDataColumn = New KBotDataColumn()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        pnlDrepturi = New Panel()
        gridDrepturi = New KBotDataView()
        tlyCampuri = New KBotTableLayoutPanel()
        lblNume = New KBotLabel()
        txtNume = New KBotTextBox()
        lblCnpElev = New KBotLabel()
        txtCnpElev = New KBotTextBox()
        lblClasa = New KBotLabel()
        cmbClasa = New KBotComboBox()
        lblClasaDeLa = New KBotLabel()
        txtClasaDeLa = New KBotTextBox()
        lblNumeTitular = New KBotLabel()
        txtNumeTitular = New KBotTextBox()
        lblCnpTitular = New KBotLabel()
        txtCnpTitular = New KBotTextBox()
        lblIban = New KBotLabel()
        txtIban = New KBotTextBox()
        lblPlata = New KBotLabel()
        cmbPlata = New KBotComboBox()
        lblBanca = New KBotLabel()
        cmbBanca = New KBotComboBox()
        lblBancaNoua = New KBotLabel()
        txtBancaNoua = New KBotTextBox()
        tlySubsol = New KBotTableLayoutPanel()
        btnRenunta = New Button()
        btnSalveaza = New Button()
        CType(gridDrepturi, ComponentModel.ISupportInitialize).BeginInit()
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
        capBar.Text = "K-BOT — Fișa elevului"
        capBar.Name = "capBar"
        capBar.TabIndex = 1
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(pnlDrepturi)
        pnlCard.Controls.Add(tlyCampuri)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Margin = New Padding(0)
        pnlCard.Padding = New Padding(8, 6, 8, 6)
        pnlCard.Tag = "Card"
        pnlCard.Name = "pnlCard"
        pnlCard.TabIndex = 2
        '
        ' pnlDrepturi
        '
        pnlDrepturi.Controls.Add(gridDrepturi)
        pnlDrepturi.Dock = DockStyle.Fill
        pnlDrepturi.Margin = New Padding(0)
        pnlDrepturi.Name = "pnlDrepturi"
        pnlDrepturi.TabIndex = 3
        '
        ' gridDrepturi
        '
        col_gridDrepturi_1.AggregateFormatString = Nothing
        col_gridDrepturi_1.FormatString = Nothing
        col_gridDrepturi_1.HeaderText = "Bursa"
        col_gridDrepturi_1.Key = "tip"
        col_gridDrepturi_1.OptionGroup = Nothing
        col_gridDrepturi_1.Width = 130
        col_gridDrepturi_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridDrepturi_1.ColumnType = KBotColumnType.Combo
        col_gridDrepturi_1.ComboRequireExplicitSelection = True
        col_gridDrepturi_1.ComboDropDownWidth = 130
        gridDrepturi.Columns.Add(col_gridDrepturi_1)
        col_gridDrepturi_2.AggregateFormatString = Nothing
        col_gridDrepturi_2.FormatString = Nothing
        col_gridDrepturi_2.HeaderText = "Criteriu"
        col_gridDrepturi_2.Key = "criteriu"
        col_gridDrepturi_2.OptionGroup = Nothing
        col_gridDrepturi_2.Width = 120
        col_gridDrepturi_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDrepturi.Columns.Add(col_gridDrepturi_2)
        col_gridDrepturi_3.AggregateFormatString = Nothing
        col_gridDrepturi_3.FormatString = Nothing
        col_gridDrepturi_3.HeaderText = "De la"
        col_gridDrepturi_3.Key = "dela"
        col_gridDrepturi_3.OptionGroup = Nothing
        col_gridDrepturi_3.Width = 90
        col_gridDrepturi_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDrepturi.Columns.Add(col_gridDrepturi_3)
        col_gridDrepturi_4.AggregateFormatString = Nothing
        col_gridDrepturi_4.FormatString = Nothing
        col_gridDrepturi_4.HeaderText = "Până la"
        col_gridDrepturi_4.Key = "panala"
        col_gridDrepturi_4.OptionGroup = Nothing
        col_gridDrepturi_4.Width = 90
        col_gridDrepturi_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDrepturi.Columns.Add(col_gridDrepturi_4)
        col_gridDrepturi_5.AggregateFormatString = Nothing
        col_gridDrepturi_5.FormatString = Nothing
        col_gridDrepturi_5.HeaderText = "Supliment (lei)"
        col_gridDrepturi_5.Key = "suma"
        col_gridDrepturi_5.OptionGroup = Nothing
        col_gridDrepturi_5.Width = 110
        col_gridDrepturi_5.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridDrepturi_5.TextAlign = ContentAlignment.MiddleRight
        gridDrepturi.Columns.Add(col_gridDrepturi_5)
        col_gridDrepturi_6.AggregateFormatString = Nothing
        col_gridDrepturi_6.FormatString = Nothing
        col_gridDrepturi_6.HeaderText = "Sursa suplimentului"
        col_gridDrepturi_6.Key = "sursa"
        col_gridDrepturi_6.OptionGroup = Nothing
        col_gridDrepturi_6.Width = 150
        col_gridDrepturi_6.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDrepturi.Columns.Add(col_gridDrepturi_6)
        col_gridDrepturi_7.AggregateFormatString = Nothing
        col_gridDrepturi_7.FormatString = Nothing
        col_gridDrepturi_7.HeaderText = "Nr. act"
        col_gridDrepturi_7.Key = "actnumar"
        col_gridDrepturi_7.OptionGroup = Nothing
        col_gridDrepturi_7.Width = 80
        col_gridDrepturi_7.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDrepturi.Columns.Add(col_gridDrepturi_7)
        col_gridDrepturi_8.AggregateFormatString = Nothing
        col_gridDrepturi_8.FormatString = Nothing
        col_gridDrepturi_8.HeaderText = "Data act"
        col_gridDrepturi_8.Key = "actdata"
        col_gridDrepturi_8.OptionGroup = Nothing
        col_gridDrepturi_8.Width = 90
        col_gridDrepturi_8.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDrepturi.Columns.Add(col_gridDrepturi_8)
        col_gridDrepturi_9.AggregateFormatString = Nothing
        col_gridDrepturi_9.FormatString = Nothing
        col_gridDrepturi_9.HeaderText = "Motivul încetării"
        col_gridDrepturi_9.Key = "motiv"
        col_gridDrepturi_9.OptionGroup = Nothing
        col_gridDrepturi_9.Width = 170
        col_gridDrepturi_9.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDrepturi.Columns.Add(col_gridDrepturi_9)
        gridDrepturi.Dock = DockStyle.Fill
        gridDrepturi.Margin = New Padding(0)
        gridDrepturi.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridDrepturi.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridDrepturi.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridDrepturi.EscapeCancelsRow = False
        gridDrepturi.RowHeight = 24
        gridDrepturi.Name = "gridDrepturi"
        gridDrepturi.TabIndex = 4
        '
        ' tlyCampuri
        '
        tlyCampuri.Controls.Add(lblNume, 0, 0)
        tlyCampuri.Controls.Add(txtNume, 1, 0)
        tlyCampuri.Controls.Add(lblCnpElev, 2, 0)
        tlyCampuri.Controls.Add(txtCnpElev, 3, 0)
        tlyCampuri.Controls.Add(lblClasa, 0, 1)
        tlyCampuri.Controls.Add(cmbClasa, 1, 1)
        tlyCampuri.Controls.Add(lblClasaDeLa, 2, 1)
        tlyCampuri.Controls.Add(txtClasaDeLa, 3, 1)
        tlyCampuri.Controls.Add(lblNumeTitular, 0, 2)
        tlyCampuri.Controls.Add(txtNumeTitular, 1, 2)
        tlyCampuri.Controls.Add(lblCnpTitular, 2, 2)
        tlyCampuri.Controls.Add(txtCnpTitular, 3, 2)
        tlyCampuri.Controls.Add(lblIban, 0, 3)
        tlyCampuri.Controls.Add(txtIban, 1, 3)
        tlyCampuri.Controls.Add(lblPlata, 2, 3)
        tlyCampuri.Controls.Add(cmbPlata, 3, 3)
        tlyCampuri.Controls.Add(lblBanca, 0, 4)
        tlyCampuri.Controls.Add(cmbBanca, 1, 4)
        tlyCampuri.Controls.Add(lblBancaNoua, 2, 4)
        tlyCampuri.Controls.Add(txtBancaNoua, 3, 4)
        tlyCampuri.ColumnCount = 4
        tlyCampuri.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120F))
        tlyCampuri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyCampuri.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130F))
        tlyCampuri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyCampuri.RowCount = 5
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.Margin = New Padding(0)
        tlyCampuri.AutoFitToTheme = False
        tlyCampuri.Dock = DockStyle.Top
        tlyCampuri.Size = New Size(900, 170)
        tlyCampuri.Name = "tlyCampuri"
        tlyCampuri.TabIndex = 5
        '
        ' lblNume
        '
        lblNume.Dock = DockStyle.Fill
        lblNume.Margin = New Padding(0)
        lblNume.Text = "Nume elev"
        lblNume.TextAlign = ContentAlignment.MiddleLeft
        lblNume.Name = "lblNume"
        lblNume.TabIndex = 6
        '
        ' txtNume
        '
        txtNume.Dock = DockStyle.Fill
        txtNume.Margin = New Padding(0, 3, 12, 3)
        txtNume.Name = "txtNume"
        txtNume.TabIndex = 7
        '
        ' lblCnpElev
        '
        lblCnpElev.Dock = DockStyle.Fill
        lblCnpElev.Margin = New Padding(0)
        lblCnpElev.Text = "CNP elev"
        lblCnpElev.TextAlign = ContentAlignment.MiddleLeft
        lblCnpElev.Name = "lblCnpElev"
        lblCnpElev.TabIndex = 8
        '
        ' txtCnpElev
        '
        txtCnpElev.Dock = DockStyle.Fill
        txtCnpElev.Margin = New Padding(0, 3, 12, 3)
        txtCnpElev.Name = "txtCnpElev"
        txtCnpElev.TabIndex = 9
        '
        ' lblClasa
        '
        lblClasa.Dock = DockStyle.Fill
        lblClasa.Margin = New Padding(0)
        lblClasa.Text = "Clasa"
        lblClasa.TextAlign = ContentAlignment.MiddleLeft
        lblClasa.Name = "lblClasa"
        lblClasa.TabIndex = 10
        '
        ' cmbClasa
        '
        cmbClasa.Dock = DockStyle.Fill
        cmbClasa.Margin = New Padding(0, 3, 12, 3)
        cmbClasa.Editable = False
        cmbClasa.Name = "cmbClasa"
        cmbClasa.TabIndex = 11
        '
        ' lblClasaDeLa
        '
        lblClasaDeLa.Dock = DockStyle.Fill
        lblClasaDeLa.Margin = New Padding(0)
        lblClasaDeLa.Text = "În clasa nouă din"
        lblClasaDeLa.TextAlign = ContentAlignment.MiddleLeft
        lblClasaDeLa.Name = "lblClasaDeLa"
        lblClasaDeLa.TabIndex = 12
        '
        ' txtClasaDeLa
        '
        txtClasaDeLa.Dock = DockStyle.Fill
        txtClasaDeLa.Margin = New Padding(0, 3, 12, 3)
        txtClasaDeLa.Name = "txtClasaDeLa"
        txtClasaDeLa.TabIndex = 13
        '
        ' lblNumeTitular
        '
        lblNumeTitular.Dock = DockStyle.Fill
        lblNumeTitular.Margin = New Padding(0)
        lblNumeTitular.Text = "Titular cont"
        lblNumeTitular.TextAlign = ContentAlignment.MiddleLeft
        lblNumeTitular.Name = "lblNumeTitular"
        lblNumeTitular.TabIndex = 14
        '
        ' txtNumeTitular
        '
        txtNumeTitular.Dock = DockStyle.Fill
        txtNumeTitular.Margin = New Padding(0, 3, 12, 3)
        txtNumeTitular.Name = "txtNumeTitular"
        txtNumeTitular.TabIndex = 15
        '
        ' lblCnpTitular
        '
        lblCnpTitular.Dock = DockStyle.Fill
        lblCnpTitular.Margin = New Padding(0)
        lblCnpTitular.Text = "CNP titular"
        lblCnpTitular.TextAlign = ContentAlignment.MiddleLeft
        lblCnpTitular.Name = "lblCnpTitular"
        lblCnpTitular.TabIndex = 16
        '
        ' txtCnpTitular
        '
        txtCnpTitular.Dock = DockStyle.Fill
        txtCnpTitular.Margin = New Padding(0, 3, 12, 3)
        txtCnpTitular.Name = "txtCnpTitular"
        txtCnpTitular.TabIndex = 17
        '
        ' lblIban
        '
        lblIban.Dock = DockStyle.Fill
        lblIban.Margin = New Padding(0)
        lblIban.Text = "IBAN"
        lblIban.TextAlign = ContentAlignment.MiddleLeft
        lblIban.Name = "lblIban"
        lblIban.TabIndex = 18
        '
        ' txtIban
        '
        txtIban.Dock = DockStyle.Fill
        txtIban.Margin = New Padding(0, 3, 12, 3)
        txtIban.Name = "txtIban"
        txtIban.TabIndex = 19
        '
        ' lblPlata
        '
        lblPlata.Dock = DockStyle.Fill
        lblPlata.Margin = New Padding(0)
        lblPlata.Text = "Mod de plată"
        lblPlata.TextAlign = ContentAlignment.MiddleLeft
        lblPlata.Name = "lblPlata"
        lblPlata.TabIndex = 20
        '
        ' cmbPlata
        '
        cmbPlata.Dock = DockStyle.Fill
        cmbPlata.Margin = New Padding(0, 3, 12, 3)
        cmbPlata.Editable = False
        cmbPlata.Name = "cmbPlata"
        cmbPlata.TabIndex = 21
        '
        ' lblBanca
        '
        lblBanca.Dock = DockStyle.Fill
        lblBanca.Margin = New Padding(0)
        lblBanca.Text = "Banca din stat"
        lblBanca.TextAlign = ContentAlignment.MiddleLeft
        lblBanca.Name = "lblBanca"
        lblBanca.TabIndex = 22
        '
        ' cmbBanca
        '
        cmbBanca.Dock = DockStyle.Fill
        cmbBanca.Margin = New Padding(0, 3, 12, 3)
        cmbBanca.Editable = False
        cmbBanca.Name = "cmbBanca"
        cmbBanca.TabIndex = 23
        '
        ' lblBancaNoua
        '
        lblBancaNoua.Dock = DockStyle.Fill
        lblBancaNoua.Margin = New Padding(0)
        lblBancaNoua.Text = "sau bancă nouă"
        lblBancaNoua.TextAlign = ContentAlignment.MiddleLeft
        lblBancaNoua.Name = "lblBancaNoua"
        lblBancaNoua.TabIndex = 24
        '
        ' txtBancaNoua
        '
        txtBancaNoua.Dock = DockStyle.Fill
        txtBancaNoua.Margin = New Padding(0, 3, 12, 3)
        txtBancaNoua.Name = "txtBancaNoua"
        txtBancaNoua.TabIndex = 25
        '
        ' tlySubsol
        '
        tlySubsol.Controls.Add(btnRenunta, 0, 0)
        tlySubsol.Controls.Add(btnSalveaza, 2, 0)
        tlySubsol.ColumnCount = 3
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
        tlySubsol.TabIndex = 26
        '
        ' btnRenunta
        '
        btnRenunta.AutoSize = True
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Margin = New Padding(0, 0, 6, 0)
        btnRenunta.Padding = New Padding(10, 0, 10, 0)
        btnRenunta.Size = New Size(100, 34)
        btnRenunta.Text = "Renunță"
        btnRenunta.UseVisualStyleBackColor = True
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.Name = "btnRenunta"
        btnRenunta.TabIndex = 27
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
        btnSalveaza.TabIndex = 28
        '
        ' BurseElevForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1000, 560)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(760, 460)
        Name = "BurseElevForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Fișa elevului"
        CType(gridDrepturi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents pnlDrepturi As Panel
    Friend WithEvents gridDrepturi As KBotDataView
    Friend WithEvents tlyCampuri As KBotTableLayoutPanel
    Friend WithEvents lblNume As KBotLabel
    Friend WithEvents txtNume As KBotTextBox
    Friend WithEvents lblCnpElev As KBotLabel
    Friend WithEvents txtCnpElev As KBotTextBox
    Friend WithEvents lblClasa As KBotLabel
    Friend WithEvents cmbClasa As KBotComboBox
    Friend WithEvents lblClasaDeLa As KBotLabel
    Friend WithEvents txtClasaDeLa As KBotTextBox
    Friend WithEvents lblNumeTitular As KBotLabel
    Friend WithEvents txtNumeTitular As KBotTextBox
    Friend WithEvents lblCnpTitular As KBotLabel
    Friend WithEvents txtCnpTitular As KBotTextBox
    Friend WithEvents lblIban As KBotLabel
    Friend WithEvents txtIban As KBotTextBox
    Friend WithEvents lblPlata As KBotLabel
    Friend WithEvents cmbPlata As KBotComboBox
    Friend WithEvents lblBanca As KBotLabel
    Friend WithEvents cmbBanca As KBotComboBox
    Friend WithEvents lblBancaNoua As KBotLabel
    Friend WithEvents txtBancaNoua As KBotTextBox
    Friend WithEvents tlySubsol As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnSalveaza As Button
End Class
