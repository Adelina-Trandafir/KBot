Imports KBot.Controls

' Takes validated statements into «Burse»: the preview, then the confirmation (slice BRS0-02).
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BursePreluareForm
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
        Dim col_gridLuni_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridLuni_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridLuni_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridLuni_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridPrevizualizare_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridPrevizualizare_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridPrevizualizare_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridPrevizualizare_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridPrevizualizare_5 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridPrevizualizare_6 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridPrevizualizare_7 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridPrevizualizare_8 As KBotDataColumn = New KBotDataColumn()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        splitPreluare = New SplitContainer()
        gridLuni = New KBotDataView()
        gridPrevizualizare = New KBotDataView()
        tlyLuna = New KBotTableLayoutPanel()
        lblLuna = New KBotLabel()
        txtLuna = New KBotTextBox()
        lblAn = New KBotLabel()
        txtAn = New KBotTextBox()
        btnPrevizualizare = New Button()
        tlySubsol = New KBotTableLayoutPanel()
        btnRenunta = New Button()
        btnPreia = New Button()
        CType(splitPreluare, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridLuni, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridPrevizualizare, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        splitPreluare.Panel1.SuspendLayout()
        splitPreluare.Panel2.SuspendLayout()
        splitPreluare.SuspendLayout()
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
        capBar.Text = "K-BOT — Preia în Burse"
        capBar.Name = "capBar"
        capBar.TabIndex = 1
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(splitPreluare)
        pnlCard.Controls.Add(tlyLuna)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Margin = New Padding(0)
        pnlCard.Padding = New Padding(8, 6, 8, 6)
        pnlCard.Tag = "Card"
        pnlCard.Name = "pnlCard"
        pnlCard.TabIndex = 2
        '
        ' splitPreluare
        '
        splitPreluare.Panel1.Controls.Add(gridLuni)
        splitPreluare.Panel2.Controls.Add(gridPrevizualizare)
        splitPreluare.Dock = DockStyle.Fill
        splitPreluare.Margin = New Padding(0)
        splitPreluare.Orientation = Orientation.Horizontal
        splitPreluare.Size = New Size(1062, 500)
        splitPreluare.Panel1MinSize = 80
        splitPreluare.Panel2MinSize = 150
        splitPreluare.SplitterWidth = 6
        splitPreluare.SplitterDistance = 140
        splitPreluare.Name = "splitPreluare"
        splitPreluare.TabIndex = 3
        '
        ' gridLuni
        '
        col_gridLuni_1.AggregateFormatString = Nothing
        col_gridLuni_1.FormatString = Nothing
        col_gridLuni_1.HeaderText = "Preia"
        col_gridLuni_1.Key = "preia"
        col_gridLuni_1.OptionGroup = Nothing
        col_gridLuni_1.Width = 60
        col_gridLuni_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridLuni_1.ColumnType = KBotColumnType.CheckBox
        gridLuni.Columns.Add(col_gridLuni_1)
        col_gridLuni_2.AggregateFormatString = Nothing
        col_gridLuni_2.FormatString = Nothing
        col_gridLuni_2.HeaderText = "Luna de drept"
        col_gridLuni_2.Key = "luna"
        col_gridLuni_2.OptionGroup = Nothing
        col_gridLuni_2.Width = 180
        col_gridLuni_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridLuni_2.ReadOnly = True
        gridLuni.Columns.Add(col_gridLuni_2)
        col_gridLuni_3.AggregateFormatString = Nothing
        col_gridLuni_3.FormatString = "N2"
        col_gridLuni_3.HeaderText = "Total"
        col_gridLuni_3.Key = "total"
        col_gridLuni_3.OptionGroup = Nothing
        col_gridLuni_3.Width = 110
        col_gridLuni_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridLuni_3.ReadOnly = True
        col_gridLuni_3.ValueType = KBotValueType.Number
        col_gridLuni_3.TextAlign = ContentAlignment.MiddleRight
        gridLuni.Columns.Add(col_gridLuni_3)
        col_gridLuni_4.AggregateFormatString = Nothing
        col_gridLuni_4.FormatString = Nothing
        col_gridLuni_4.HeaderText = "Poziții preluate"
        col_gridLuni_4.Key = "preluate"
        col_gridLuni_4.OptionGroup = Nothing
        col_gridLuni_4.Width = 120
        col_gridLuni_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridLuni_4.ReadOnly = True
        col_gridLuni_4.TextAlign = ContentAlignment.MiddleCenter
        gridLuni.Columns.Add(col_gridLuni_4)
        gridLuni.Dock = DockStyle.Fill
        gridLuni.Margin = New Padding(0)
        gridLuni.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridLuni.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridLuni.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridLuni.EscapeCancelsRow = False
        gridLuni.RowHeight = 24
        gridLuni.Name = "gridLuni"
        gridLuni.TabIndex = 4
        '
        ' gridPrevizualizare
        '
        col_gridPrevizualizare_1.AggregateFormatString = Nothing
        col_gridPrevizualizare_1.FormatString = Nothing
        col_gridPrevizualizare_1.HeaderText = "Luna de drept"
        col_gridPrevizualizare_1.Key = "luna"
        col_gridPrevizualizare_1.OptionGroup = Nothing
        col_gridPrevizualizare_1.Width = 110
        col_gridPrevizualizare_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridPrevizualizare_1.ReadOnly = True
        gridPrevizualizare.Columns.Add(col_gridPrevizualizare_1)
        col_gridPrevizualizare_2.AggregateFormatString = Nothing
        col_gridPrevizualizare_2.FormatString = Nothing
        col_gridPrevizualizare_2.HeaderText = "Elev"
        col_gridPrevizualizare_2.Key = "elev"
        col_gridPrevizualizare_2.OptionGroup = Nothing
        col_gridPrevizualizare_2.Width = 200
        col_gridPrevizualizare_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridPrevizualizare_2.ReadOnly = True
        gridPrevizualizare.Columns.Add(col_gridPrevizualizare_2)
        col_gridPrevizualizare_3.AggregateFormatString = Nothing
        col_gridPrevizualizare_3.FormatString = Nothing
        col_gridPrevizualizare_3.HeaderText = "Titular"
        col_gridPrevizualizare_3.Key = "titular"
        col_gridPrevizualizare_3.OptionGroup = Nothing
        col_gridPrevizualizare_3.Width = 180
        col_gridPrevizualizare_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridPrevizualizare_3.ReadOnly = True
        gridPrevizualizare.Columns.Add(col_gridPrevizualizare_3)
        col_gridPrevizualizare_4.AggregateFormatString = Nothing
        col_gridPrevizualizare_4.FormatString = Nothing
        col_gridPrevizualizare_4.HeaderText = "Banca"
        col_gridPrevizualizare_4.Key = "banca"
        col_gridPrevizualizare_4.OptionGroup = Nothing
        col_gridPrevizualizare_4.Width = 120
        col_gridPrevizualizare_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridPrevizualizare_4.ReadOnly = True
        gridPrevizualizare.Columns.Add(col_gridPrevizualizare_4)
        col_gridPrevizualizare_5.AggregateFormatString = "N2"
        col_gridPrevizualizare_5.FormatString = "N2"
        col_gridPrevizualizare_5.HeaderText = "Sumă"
        col_gridPrevizualizare_5.Key = "suma"
        col_gridPrevizualizare_5.OptionGroup = Nothing
        col_gridPrevizualizare_5.Width = 90
        col_gridPrevizualizare_5.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridPrevizualizare_5.ReadOnly = True
        col_gridPrevizualizare_5.ValueType = KBotValueType.Number
        col_gridPrevizualizare_5.TextAlign = ContentAlignment.MiddleRight
        col_gridPrevizualizare_5.Aggregate = KBotAggregate.Sum
        gridPrevizualizare.Columns.Add(col_gridPrevizualizare_5)
        col_gridPrevizualizare_6.AggregateFormatString = Nothing
        col_gridPrevizualizare_6.FormatString = Nothing
        col_gridPrevizualizare_6.HeaderText = "Explicație"
        col_gridPrevizualizare_6.Key = "explicatie"
        col_gridPrevizualizare_6.OptionGroup = Nothing
        col_gridPrevizualizare_6.Width = 110
        col_gridPrevizualizare_6.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridPrevizualizare_6.ReadOnly = True
        gridPrevizualizare.Columns.Add(col_gridPrevizualizare_6)
        col_gridPrevizualizare_7.AggregateFormatString = Nothing
        col_gridPrevizualizare_7.FormatString = Nothing
        col_gridPrevizualizare_7.HeaderText = "Ce se întâmplă"
        col_gridPrevizualizare_7.Key = "actiune"
        col_gridPrevizualizare_7.OptionGroup = Nothing
        col_gridPrevizualizare_7.Width = 130
        col_gridPrevizualizare_7.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridPrevizualizare_7.ReadOnly = True
        gridPrevizualizare.Columns.Add(col_gridPrevizualizare_7)
        col_gridPrevizualizare_8.AggregateFormatString = Nothing
        col_gridPrevizualizare_8.FormatString = Nothing
        col_gridPrevizualizare_8.HeaderText = "Motiv"
        col_gridPrevizualizare_8.Key = "motiv"
        col_gridPrevizualizare_8.OptionGroup = Nothing
        col_gridPrevizualizare_8.Width = 340
        col_gridPrevizualizare_8.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridPrevizualizare_8.ReadOnly = True
        gridPrevizualizare.Columns.Add(col_gridPrevizualizare_8)
        gridPrevizualizare.Dock = DockStyle.Fill
        gridPrevizualizare.Margin = New Padding(0)
        gridPrevizualizare.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridPrevizualizare.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridPrevizualizare.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridPrevizualizare.EscapeCancelsRow = False
        gridPrevizualizare.RowHeight = 24
        gridPrevizualizare.FooterVisible = True
        gridPrevizualizare.ReadOnlyGrid = True
        gridPrevizualizare.Name = "gridPrevizualizare"
        gridPrevizualizare.TabIndex = 5
        '
        ' tlyLuna
        '
        tlyLuna.Controls.Add(lblLuna, 0, 0)
        tlyLuna.Controls.Add(txtLuna, 1, 0)
        tlyLuna.Controls.Add(lblAn, 2, 0)
        tlyLuna.Controls.Add(txtAn, 3, 0)
        tlyLuna.Controls.Add(btnPrevizualizare, 5, 0)
        tlyLuna.ColumnCount = 7
        tlyLuna.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150F))
        tlyLuna.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 60F))
        tlyLuna.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 40F))
        tlyLuna.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 80F))
        tlyLuna.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        tlyLuna.ColumnStyles.Add(New ColumnStyle())
        tlyLuna.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyLuna.RowCount = 1
        tlyLuna.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyLuna.Margin = New Padding(0)
        tlyLuna.AutoFitToTheme = False
        tlyLuna.Dock = DockStyle.Top
        tlyLuna.Size = New Size(900, 38)
        tlyLuna.Name = "tlyLuna"
        tlyLuna.TabIndex = 6
        '
        ' lblLuna
        '
        lblLuna.Dock = DockStyle.Fill
        lblLuna.Margin = New Padding(0)
        lblLuna.Text = "Luna contabilă"
        lblLuna.TextAlign = ContentAlignment.MiddleLeft
        lblLuna.Name = "lblLuna"
        lblLuna.TabIndex = 7
        '
        ' txtLuna
        '
        txtLuna.Dock = DockStyle.Fill
        txtLuna.Margin = New Padding(0, 3, 12, 3)
        txtLuna.Name = "txtLuna"
        txtLuna.TabIndex = 8
        '
        ' lblAn
        '
        lblAn.Dock = DockStyle.Fill
        lblAn.Margin = New Padding(0)
        lblAn.Text = "Anul"
        lblAn.TextAlign = ContentAlignment.MiddleLeft
        lblAn.Name = "lblAn"
        lblAn.TabIndex = 9
        '
        ' txtAn
        '
        txtAn.Dock = DockStyle.Fill
        txtAn.Margin = New Padding(0, 3, 12, 3)
        txtAn.Name = "txtAn"
        txtAn.TabIndex = 10
        '
        ' btnPrevizualizare
        '
        btnPrevizualizare.AutoSize = True
        btnPrevizualizare.FlatStyle = FlatStyle.Flat
        btnPrevizualizare.Margin = New Padding(0, 0, 6, 0)
        btnPrevizualizare.Padding = New Padding(10, 0, 10, 0)
        btnPrevizualizare.Size = New Size(100, 34)
        btnPrevizualizare.Text = "Previzualizează"
        btnPrevizualizare.UseVisualStyleBackColor = True
        btnPrevizualizare.Name = "btnPrevizualizare"
        btnPrevizualizare.TabIndex = 11
        '
        ' tlySubsol
        '
        tlySubsol.Controls.Add(btnRenunta, 0, 0)
        tlySubsol.Controls.Add(btnPreia, 2, 0)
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
        tlySubsol.TabIndex = 12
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
        btnRenunta.TabIndex = 13
        '
        ' btnPreia
        '
        btnPreia.AutoSize = True
        btnPreia.FlatStyle = FlatStyle.Flat
        btnPreia.Margin = New Padding(0, 0, 6, 0)
        btnPreia.Padding = New Padding(10, 0, 10, 0)
        btnPreia.Size = New Size(100, 34)
        btnPreia.Text = "Preia"
        btnPreia.UseVisualStyleBackColor = True
        btnPreia.Name = "btnPreia"
        btnPreia.TabIndex = 14
        '
        ' BursePreluareForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1080, 660)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(760, 460)
        Name = "BursePreluareForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Preia în Burse"
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        splitPreluare.Panel1.ResumeLayout(False)
        splitPreluare.Panel2.ResumeLayout(False)
        CType(splitPreluare, ComponentModel.ISupportInitialize).EndInit()
        splitPreluare.ResumeLayout(False)
        CType(gridLuni, ComponentModel.ISupportInitialize).EndInit()
        CType(gridPrevizualizare, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents splitPreluare As SplitContainer
    Friend WithEvents gridLuni As KBotDataView
    Friend WithEvents gridPrevizualizare As KBotDataView
    Friend WithEvents tlyLuna As KBotTableLayoutPanel
    Friend WithEvents lblLuna As KBotLabel
    Friend WithEvents txtLuna As KBotTextBox
    Friend WithEvents lblAn As KBotLabel
    Friend WithEvents txtAn As KBotTextBox
    Friend WithEvents btnPrevizualizare As Button
    Friend WithEvents tlySubsol As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnPreia As Button
End Class
