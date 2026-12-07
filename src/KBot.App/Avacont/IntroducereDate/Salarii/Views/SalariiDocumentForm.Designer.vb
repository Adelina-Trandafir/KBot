Imports KBot.Controls

' The box of a new document of a pay roll (slice AV03-06; the Access forms Salarii2019, new document, and SalariiSavDoc2019). All controls are declared HERE
' (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SalariiDocumentForm
    Inherits Global.KBot.Theming.KBotThemedForm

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
        Dim colNouAles As KBotDataColumn = New KBotDataColumn()
        Dim colNouClsf As KBotDataColumn = New KBotDataColumn()
        Dim colNouExpl As KBotDataColumn = New KBotDataColumn()
        Dim colNouContD As KBotDataColumn = New KBotDataColumn()
        Dim colNouPartD As KBotDataColumn = New KBotDataColumn()
        Dim colNouContC As KBotDataColumn = New KBotDataColumn()
        Dim colNouPartC As KBotDataColumn = New KBotDataColumn()
        Dim colNouStat As KBotDataColumn = New KBotDataColumn()
        Dim colNouAlte As KBotDataColumn = New KBotDataColumn()
        Dim colNouCurent As KBotDataColumn = New KBotDataColumn()
        gridNou = New KBotDataView()
        tips = New KBotToolTip(components)
        pnlCard = New Panel()
        tlyCorp = New KBotTableLayoutPanel()
        lblStat = New Label()
        lblNota = New Label()
        cmbNota = New KBotComboBox()
        lblNumar = New Label()
        txtNumar = New KBotTextField()
        lblData = New Label()
        dtpData = New KBotDatePicker()
        lblFel = New Label()
        cmbFel = New KBotComboBox()
        lblJurnal = New Label()
        cmbJurnal = New KBotComboBox()
        lblCompartiment = New Label()
        cmbCompartiment = New KBotComboBox()
        pnlJos = New Panel()
        btnRenunta = New Button()
        btnSalveaza = New Button()
        capBar = New KBotCaptionBar()
        pnlCard.SuspendLayout()
        CType(gridNou, ComponentModel.ISupportInitialize).BeginInit()
        tlyCorp.SuspendLayout()
        pnlJos.SuspendLayout()
        SuspendLayout()
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(gridNou)
        pnlCard.Controls.Add(tlyCorp)
        pnlCard.Controls.Add(pnlJos)
        pnlCard.Controls.Add(capBar)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(2, 2)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(1596, 956)
        pnlCard.TabIndex = 0
        pnlCard.Tag = "Card"
        '
        ' gridNou
        '
        gridNou.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridNou.BackColor = SystemColors.Window
        gridNou.ColumnFillMode = KBotFillMode.SpecificColumn
        colNouAles.AggregateFormatString = Nothing
        colNouAles.FormatString = Nothing
        colNouAles.HeaderText = "✓"
        colNouAles.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouAles.Key = "ales"
        colNouAles.OptionGroup = Nothing
        colNouAles.ColumnType = KBotColumnType.CheckBox
        colNouAles.AllowSort = False
        colNouAles.HeaderTooltip = "Bifat = rândul intră în document. Un clic pe antet le bifează sau le debifează pe toate."
        colNouAles.TextAlign = ContentAlignment.MiddleCenter
        colNouAles.CellPadding = New Padding(2, 0, 2, 0)
        colNouAles.MinWidth = 24
        colNouAles.MaxWidth = 34
        colNouAles.WidthPercent = New Decimal(New Integer() {3, 0, 0, 0})
        colNouClsf.AggregateFormatString = Nothing
        colNouClsf.FormatString = Nothing
        colNouClsf.HeaderText = "Articol"
        colNouClsf.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouClsf.Key = "clsf"
        colNouClsf.OptionGroup = Nothing
        colNouClsf.ReadOnly = True
        colNouClsf.TextAlign = ContentAlignment.MiddleCenter
        colNouClsf.MinWidth = 62
        colNouClsf.WidthPercent = New Decimal(New Integer() {9, 0, 0, 0})
        colNouClsf.CellPadding = New Padding(2, 0, 2, 0)
        colNouExpl.AggregateFormatString = Nothing
        colNouExpl.FormatString = Nothing
        colNouExpl.HeaderText = "Explicație operație"
        colNouExpl.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouExpl.Key = "explicatie"
        colNouExpl.OptionGroup = Nothing
        colNouExpl.ReadOnly = True
        colNouExpl.Width = 120
        colNouExpl.CellPadding = New Padding(2, 0, 2, 0)
        colNouContD.AggregateFormatString = Nothing
        colNouContD.FormatString = Nothing
        colNouContD.HeaderText = "Cont debit"
        colNouContD.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouContD.Key = "contd"
        colNouContD.OptionGroup = Nothing
        colNouContD.ReadOnly = True
        colNouContD.TextAlign = ContentAlignment.MiddleCenter
        colNouContD.MinWidth = 90
        colNouContD.WidthPercent = New Decimal(New Integer() {17, 0, 0, 0})
        colNouContD.CellPadding = New Padding(2, 0, 2, 0)
        colNouPartD.AggregateFormatString = Nothing
        colNouPartD.FormatString = Nothing
        colNouPartD.HeaderText = "P.D."
        colNouPartD.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouPartD.Key = "partd"
        colNouPartD.OptionGroup = Nothing
        colNouPartD.HeaderTooltip = "Partener debit (codul)."
        colNouPartD.ReadOnly = True
        colNouPartD.TextAlign = ContentAlignment.MiddleCenter
        colNouPartD.CellPadding = New Padding(2, 0, 2, 0)
        colNouPartD.MinWidth = 36
        colNouPartD.MaxWidth = 60
        colNouPartD.WidthPercent = New Decimal(New Integer() {5, 0, 0, 0})
        colNouContC.AggregateFormatString = Nothing
        colNouContC.FormatString = Nothing
        colNouContC.HeaderText = "Cont credit"
        colNouContC.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouContC.Key = "contc"
        colNouContC.OptionGroup = Nothing
        colNouContC.ReadOnly = True
        colNouContC.TextAlign = ContentAlignment.MiddleCenter
        colNouContC.MinWidth = 90
        colNouContC.WidthPercent = New Decimal(New Integer() {17, 0, 0, 0})
        colNouContC.CellPadding = New Padding(2, 0, 2, 0)
        colNouPartC.AggregateFormatString = Nothing
        colNouPartC.FormatString = Nothing
        colNouPartC.HeaderText = "P.C."
        colNouPartC.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouPartC.Key = "partc"
        colNouPartC.OptionGroup = Nothing
        colNouPartC.HeaderTooltip = "Partener credit (codul)."
        colNouPartC.ReadOnly = True
        colNouPartC.TextAlign = ContentAlignment.MiddleCenter
        colNouPartC.CellPadding = New Padding(2, 0, 2, 0)
        colNouPartC.MinWidth = 36
        colNouPartC.MaxWidth = 60
        colNouPartC.WidthPercent = New Decimal(New Integer() {5, 0, 0, 0})
        colNouStat.AggregateFormatString = Nothing
        colNouStat.FormatString = Nothing
        colNouStat.HeaderText = "Ștat"
        colNouStat.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouStat.Key = "stat"
        colNouStat.OptionGroup = Nothing
        colNouStat.ReadOnly = True
        colNouStat.Aggregate = KBotAggregate.Sum
        colNouStat.DecimalPlaces = 0
        colNouStat.Format = KBotFormat.Standard
        colNouStat.TextAlign = ContentAlignment.MiddleRight
        colNouStat.ValueType = KBotValueType.Number
        colNouStat.MinWidth = 70
        colNouStat.WidthPercent = New Decimal(New Integer() {10, 0, 0, 0})
        colNouStat.CellPadding = New Padding(2, 0, 2, 0)
        colNouAlte.AggregateFormatString = Nothing
        colNouAlte.FormatString = Nothing
        colNouAlte.HeaderText = "Alte doc."
        colNouAlte.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouAlte.Key = "alte"
        colNouAlte.OptionGroup = Nothing
        colNouAlte.HeaderTooltip = "Ce este deja înregistrat pe rând în alte documente."
        colNouAlte.ReadOnly = True
        colNouAlte.Aggregate = KBotAggregate.Sum
        colNouAlte.DecimalPlaces = 0
        colNouAlte.Format = KBotFormat.Standard
        colNouAlte.TextAlign = ContentAlignment.MiddleRight
        colNouAlte.ValueType = KBotValueType.Number
        colNouAlte.MinWidth = 70
        colNouAlte.WidthPercent = New Decimal(New Integer() {10, 0, 0, 0})
        colNouAlte.CellPadding = New Padding(2, 0, 2, 0)
        colNouCurent.AggregateFormatString = Nothing
        colNouCurent.FormatString = Nothing
        colNouCurent.HeaderText = "Curent"
        colNouCurent.HeaderTextAlign = ContentAlignment.MiddleCenter
        colNouCurent.Key = "curent"
        colNouCurent.OptionGroup = Nothing
        colNouCurent.Aggregate = KBotAggregate.Sum
        colNouCurent.DecimalPlaces = 0
        colNouCurent.Format = KBotFormat.Standard
        colNouCurent.TextAlign = ContentAlignment.MiddleRight
        colNouCurent.ValueType = KBotValueType.Number
        colNouCurent.MinWidth = 70
        colNouCurent.WidthPercent = New Decimal(New Integer() {10, 0, 0, 0})
        colNouCurent.CellPadding = New Padding(2, 0, 2, 0)
        gridNou.Columns.Add(colNouAles)
        gridNou.Columns.Add(colNouClsf)
        gridNou.Columns.Add(colNouExpl)
        gridNou.Columns.Add(colNouContD)
        gridNou.Columns.Add(colNouPartD)
        gridNou.Columns.Add(colNouContC)
        gridNou.Columns.Add(colNouPartC)
        gridNou.Columns.Add(colNouStat)
        gridNou.Columns.Add(colNouAlte)
        gridNou.Columns.Add(colNouCurent)
        gridNou.Dock = DockStyle.Fill
        gridNou.FillColumnKey = "explicatie"
        gridNou.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridNou.FooterVisible = True
        gridNou.Location = New Point(0, 258)
        gridNou.Margin = New Padding(0)
        gridNou.Name = "gridNou"
        gridNou.Size = New Size(1596, 610)
        gridNou.TabIndex = 1
        '
        ' tlyCorp
        '
        tlyCorp.ColumnCount = 4
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 220F))
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 220F))
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyCorp.Controls.Add(lblStat, 0, 0)
        tlyCorp.SetColumnSpan(lblStat, 4)
        tlyCorp.Controls.Add(lblNota, 0, 1)
        tlyCorp.Controls.Add(cmbNota, 1, 1)
        tlyCorp.Controls.Add(lblNumar, 2, 1)
        tlyCorp.Controls.Add(txtNumar, 3, 1)
        tlyCorp.Controls.Add(lblData, 0, 2)
        tlyCorp.Controls.Add(dtpData, 1, 2)
        tlyCorp.Controls.Add(lblFel, 2, 2)
        tlyCorp.Controls.Add(cmbFel, 3, 2)
        tlyCorp.Controls.Add(lblJurnal, 0, 3)
        tlyCorp.Controls.Add(cmbJurnal, 1, 3)
        tlyCorp.Controls.Add(lblCompartiment, 2, 3)
        tlyCorp.Controls.Add(cmbCompartiment, 3, 3)
        tlyCorp.Dock = DockStyle.Top
        tlyCorp.Location = New Point(0, 66)
        tlyCorp.Margin = New Padding(0)
        tlyCorp.Name = "tlyCorp"
        tlyCorp.Padding = New Padding(21, 12, 21, 12)
        tlyCorp.RowCount = 4
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 78F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.Size = New Size(1596, 264)
        tlyCorp.TabIndex = 0
        '
        ' lblStat
        '
        lblStat.Dock = DockStyle.Fill
        lblStat.Font = New Font("Calibri", 10F, FontStyle.Bold)
        lblStat.Location = New Point(21, 12)
        lblStat.Margin = New Padding(0)
        lblStat.Name = "lblStat"
        lblStat.Size = New Size(714, 78)
        lblStat.TabIndex = 0
        lblStat.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblNota
        '
        lblNota.Dock = DockStyle.Fill
        lblNota.Location = New Point(21, 90)
        lblNota.Margin = New Padding(0)
        lblNota.Name = "lblNota"
        lblNota.Size = New Size(220, 54)
        lblNota.TabIndex = 1
        lblNota.Text = "Notă contabilă"
        lblNota.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbNota
        '
        cmbNota.Dock = DockStyle.Fill
        cmbNota.Location = New Point(241, 95)
        cmbNota.Margin = New Padding(0, 5, 0, 5)
        cmbNota.Name = "cmbNota"
        cmbNota.Size = New Size(494, 44)
        cmbNota.TabIndex = 2
        cmbNota.Editable = True
        cmbNota.FindAsYouType = True
        cmbNota.FindInItemOrder = True
        cmbNota.LimitToList = False
        cmbNota.FitDropDownToWorkingArea = True
        cmbNota.MaxDropDownItems = 15
        cmbNota.PlaceholderText = "Alegeți nota sau scrieți un număr nou"
        cmbNota.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        '
        ' lblNumar
        '
        lblNumar.Dock = DockStyle.Fill
        lblNumar.Location = New Point(21, 144)
        lblNumar.Margin = New Padding(0)
        lblNumar.Name = "lblNumar"
        lblNumar.Size = New Size(220, 54)
        lblNumar.TabIndex = 3
        lblNumar.Text = "Număr document"
        lblNumar.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtNumar
        '
        txtNumar.Dock = DockStyle.Fill
        txtNumar.Location = New Point(241, 149)
        txtNumar.Margin = New Padding(0, 5, 0, 5)
        txtNumar.Name = "txtNumar"
        txtNumar.Size = New Size(494, 44)
        txtNumar.TabIndex = 4
        txtNumar.BackColor = Color.Transparent
        txtNumar.MaxLength = 100
        txtNumar.TextPadding = New Padding(8, 0, 8, 0)
        '
        ' lblData
        '
        lblData.Dock = DockStyle.Fill
        lblData.Location = New Point(21, 198)
        lblData.Margin = New Padding(0)
        lblData.Name = "lblData"
        lblData.Size = New Size(220, 54)
        lblData.TabIndex = 5
        lblData.Text = "Dată document"
        lblData.TextAlign = ContentAlignment.MiddleLeft
        '
        ' dtpData
        '
        dtpData.Dock = DockStyle.Fill
        dtpData.Location = New Point(241, 203)
        dtpData.Margin = New Padding(0, 5, 0, 5)
        dtpData.Name = "dtpData"
        dtpData.Size = New Size(494, 44)
        dtpData.TabIndex = 6
        dtpData.AllowEmpty = True
        dtpData.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        '
        ' lblFel
        '
        lblFel.Dock = DockStyle.Fill
        lblFel.Location = New Point(21, 252)
        lblFel.Margin = New Padding(0)
        lblFel.Name = "lblFel"
        lblFel.Size = New Size(220, 54)
        lblFel.TabIndex = 7
        lblFel.Text = "Fel document"
        lblFel.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbFel
        '
        cmbFel.Dock = DockStyle.Fill
        cmbFel.Location = New Point(241, 257)
        cmbFel.Margin = New Padding(0, 5, 0, 5)
        cmbFel.Name = "cmbFel"
        cmbFel.Size = New Size(494, 44)
        cmbFel.TabIndex = 8
        cmbFel.Editable = True
        cmbFel.LimitToList = False
        cmbFel.FitDropDownToWorkingArea = True
        cmbFel.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        '
        ' lblJurnal
        '
        lblJurnal.Dock = DockStyle.Fill
        lblJurnal.Location = New Point(21, 306)
        lblJurnal.Margin = New Padding(0)
        lblJurnal.Name = "lblJurnal"
        lblJurnal.Size = New Size(220, 54)
        lblJurnal.TabIndex = 9
        lblJurnal.Text = "Jurnal"
        lblJurnal.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbJurnal
        '
        cmbJurnal.Dock = DockStyle.Fill
        cmbJurnal.Location = New Point(241, 311)
        cmbJurnal.Margin = New Padding(0, 5, 0, 5)
        cmbJurnal.Name = "cmbJurnal"
        cmbJurnal.Size = New Size(494, 44)
        cmbJurnal.TabIndex = 10
        cmbJurnal.FindAsYouType = True
        cmbJurnal.FitDropDownToWorkingArea = True
        cmbJurnal.MaxDropDownItems = 15
        cmbJurnal.PlaceholderText = "Alegeți jurnalul"
        cmbJurnal.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        '
        ' lblCompartiment
        '
        lblCompartiment.Dock = DockStyle.Fill
        lblCompartiment.Location = New Point(21, 360)
        lblCompartiment.Margin = New Padding(0)
        lblCompartiment.Name = "lblCompartiment"
        lblCompartiment.Size = New Size(220, 54)
        lblCompartiment.TabIndex = 11
        lblCompartiment.Text = "Compartiment"
        lblCompartiment.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbCompartiment
        '
        cmbCompartiment.Dock = DockStyle.Fill
        cmbCompartiment.Location = New Point(241, 365)
        cmbCompartiment.Margin = New Padding(0, 5, 0, 5)
        cmbCompartiment.Name = "cmbCompartiment"
        cmbCompartiment.Size = New Size(494, 44)
        cmbCompartiment.TabIndex = 12
        cmbCompartiment.Editable = True
        cmbCompartiment.LimitToList = False
        cmbCompartiment.FitDropDownToWorkingArea = True
        cmbCompartiment.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        '
        ' pnlJos
        '
        pnlJos.Controls.Add(btnRenunta)
        pnlJos.Controls.Add(btnSalveaza)
        pnlJos.Dock = DockStyle.Bottom
        pnlJos.Location = New Point(0, 512)
        pnlJos.Margin = New Padding(0)
        pnlJos.Name = "pnlJos"
        pnlJos.Padding = New Padding(21, 12, 21, 12)
        pnlJos.Size = New Size(756, 84)
        pnlJos.TabIndex = 2
        pnlJos.Tag = "Card"
        '
        ' btnRenunta
        '
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.Dock = DockStyle.Left
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Location = New Point(21, 12)
        btnRenunta.Margin = New Padding(0)
        btnRenunta.Name = "btnRenunta"
        btnRenunta.Size = New Size(180, 60)
        btnRenunta.TabIndex = 1
        btnRenunta.Text = "Renunță"
        btnRenunta.UseVisualStyleBackColor = True
        '
        ' btnSalveaza
        '
        btnSalveaza.Dock = DockStyle.Right
        btnSalveaza.FlatStyle = FlatStyle.Flat
        btnSalveaza.Location = New Point(555, 12)
        btnSalveaza.Margin = New Padding(0)
        btnSalveaza.Name = "btnSalveaza"
        btnSalveaza.Size = New Size(180, 60)
        btnSalveaza.TabIndex = 0
        btnSalveaza.Text = "Salvează"
        btnSalveaza.UseVisualStyleBackColor = True
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Top
        capBar.IconImage = My.Resources.Resources.table
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(756, 66)
        capBar.TabIndex = 3
        capBar.TabStop = False
        capBar.Text = "Adăugare document"
        '
        ' SalariiDocumentForm
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(1600, 960)
        Controls.Add(pnlCard)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "SalariiDocumentForm"
        Padding = New Padding(2, 2, 2, 2)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Adăugare document"
        pnlCard.ResumeLayout(False)
        CType(gridNou, ComponentModel.ISupportInitialize).EndInit()
        tlyCorp.ResumeLayout(False)
        pnlJos.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents pnlCard As Panel
    Friend WithEvents tlyCorp As KBotTableLayoutPanel
    Friend WithEvents lblStat As Label
    Friend WithEvents lblNota As Label
    Friend WithEvents cmbNota As KBotComboBox
    Friend WithEvents lblNumar As Label
    Friend WithEvents txtNumar As KBotTextField
    Friend WithEvents lblData As Label
    Friend WithEvents dtpData As KBotDatePicker
    Friend WithEvents lblFel As Label
    Friend WithEvents cmbFel As KBotComboBox
    Friend WithEvents lblJurnal As Label
    Friend WithEvents cmbJurnal As KBotComboBox
    Friend WithEvents lblCompartiment As Label
    Friend WithEvents cmbCompartiment As KBotComboBox
    Friend WithEvents gridNou As KBotDataView
    Friend WithEvents pnlJos As Panel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnSalveaza As Button
    Friend WithEvents capBar As KBotCaptionBar
End Class
