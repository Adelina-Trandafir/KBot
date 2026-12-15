Imports KBot.Controls

' The first list of pupils, from the Excel file or from «Burse» (slice BRS0-02).
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BurseListaImportForm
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
        Dim col_gridTipuri_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridTipuri_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridTipuri_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridRanduri_1 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridRanduri_2 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridRanduri_3 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridRanduri_4 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridRanduri_5 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridRanduri_6 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridRanduri_7 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridRanduri_8 As KBotDataColumn = New KBotDataColumn()
        Dim col_gridRanduri_9 As KBotDataColumn = New KBotDataColumn()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        splitLista = New SplitContainer()
        gridTipuri = New KBotDataView()
        gridRanduri = New KBotDataView()
        tlySurse = New KBotTableLayoutPanel()
        btnExcel = New Button()
        btnDinBurse = New Button()
        tlySubsol = New KBotTableLayoutPanel()
        btnRenunta = New Button()
        btnImporta = New Button()
        CType(splitLista, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridTipuri, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridRanduri, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        splitLista.Panel1.SuspendLayout()
        splitLista.Panel2.SuspendLayout()
        splitLista.SuspendLayout()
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
        capBar.Text = "K-BOT — Importă lista de elevi"
        capBar.Name = "capBar"
        capBar.TabIndex = 1
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(splitLista)
        pnlCard.Controls.Add(tlySurse)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Margin = New Padding(0)
        pnlCard.Padding = New Padding(8, 6, 8, 6)
        pnlCard.Tag = "Card"
        pnlCard.Name = "pnlCard"
        pnlCard.TabIndex = 2
        '
        ' splitLista
        '
        splitLista.Panel1.Controls.Add(gridTipuri)
        splitLista.Panel2.Controls.Add(gridRanduri)
        splitLista.Dock = DockStyle.Fill
        splitLista.Margin = New Padding(0)
        splitLista.Orientation = Orientation.Horizontal
        splitLista.Size = New Size(1062, 500)
        splitLista.Panel1MinSize = 80
        splitLista.Panel2MinSize = 150
        splitLista.SplitterWidth = 6
        splitLista.SplitterDistance = 150
        splitLista.Name = "splitLista"
        splitLista.TabIndex = 3
        '
        ' gridTipuri
        '
        col_gridTipuri_1.AggregateFormatString = Nothing
        col_gridTipuri_1.FormatString = Nothing
        col_gridTipuri_1.HeaderText = "Textul din fișier"
        col_gridTipuri_1.Key = "text"
        col_gridTipuri_1.OptionGroup = Nothing
        col_gridTipuri_1.Width = 220
        col_gridTipuri_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridTipuri_1.ReadOnly = True
        gridTipuri.Columns.Add(col_gridTipuri_1)
        col_gridTipuri_2.AggregateFormatString = Nothing
        col_gridTipuri_2.FormatString = Nothing
        col_gridTipuri_2.HeaderText = "Ce bursă este"
        col_gridTipuri_2.Key = "tip"
        col_gridTipuri_2.OptionGroup = Nothing
        col_gridTipuri_2.Width = 160
        col_gridTipuri_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridTipuri_2.ColumnType = KBotColumnType.Combo
        col_gridTipuri_2.ComboRequireExplicitSelection = True
        col_gridTipuri_2.ComboDropDownWidth = 160
        gridTipuri.Columns.Add(col_gridTipuri_2)
        col_gridTipuri_3.AggregateFormatString = Nothing
        col_gridTipuri_3.FormatString = Nothing
        col_gridTipuri_3.HeaderText = "Criteriu"
        col_gridTipuri_3.Key = "criteriu"
        col_gridTipuri_3.OptionGroup = Nothing
        col_gridTipuri_3.Width = 180
        col_gridTipuri_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridTipuri.Columns.Add(col_gridTipuri_3)
        gridTipuri.Dock = DockStyle.Fill
        gridTipuri.Margin = New Padding(0)
        gridTipuri.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridTipuri.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridTipuri.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridTipuri.EscapeCancelsRow = False
        gridTipuri.RowHeight = 24
        gridTipuri.Name = "gridTipuri"
        gridTipuri.TabIndex = 4
        '
        ' gridRanduri
        '
        col_gridRanduri_1.AggregateFormatString = Nothing
        col_gridRanduri_1.FormatString = Nothing
        col_gridRanduri_1.HeaderText = "Foaie"
        col_gridRanduri_1.Key = "foaie"
        col_gridRanduri_1.OptionGroup = Nothing
        col_gridRanduri_1.Width = 120
        col_gridRanduri_1.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridRanduri_1.ReadOnly = True
        gridRanduri.Columns.Add(col_gridRanduri_1)
        col_gridRanduri_2.AggregateFormatString = Nothing
        col_gridRanduri_2.FormatString = Nothing
        col_gridRanduri_2.HeaderText = "Rând"
        col_gridRanduri_2.Key = "rand"
        col_gridRanduri_2.OptionGroup = Nothing
        col_gridRanduri_2.Width = 55
        col_gridRanduri_2.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridRanduri_2.ReadOnly = True
        col_gridRanduri_2.TextAlign = ContentAlignment.MiddleCenter
        gridRanduri.Columns.Add(col_gridRanduri_2)
        col_gridRanduri_3.AggregateFormatString = Nothing
        col_gridRanduri_3.FormatString = Nothing
        col_gridRanduri_3.HeaderText = "Copil"
        col_gridRanduri_3.Key = "copil"
        col_gridRanduri_3.OptionGroup = Nothing
        col_gridRanduri_3.Width = 200
        col_gridRanduri_3.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridRanduri_3.ReadOnly = True
        gridRanduri.Columns.Add(col_gridRanduri_3)
        col_gridRanduri_4.AggregateFormatString = Nothing
        col_gridRanduri_4.FormatString = Nothing
        col_gridRanduri_4.HeaderText = "Clasa"
        col_gridRanduri_4.Key = "clasa"
        col_gridRanduri_4.OptionGroup = Nothing
        col_gridRanduri_4.Width = 70
        col_gridRanduri_4.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridRanduri_4.ReadOnly = True
        col_gridRanduri_4.TextAlign = ContentAlignment.MiddleCenter
        gridRanduri.Columns.Add(col_gridRanduri_4)
        col_gridRanduri_5.AggregateFormatString = Nothing
        col_gridRanduri_5.FormatString = Nothing
        col_gridRanduri_5.HeaderText = "Titular"
        col_gridRanduri_5.Key = "titular"
        col_gridRanduri_5.OptionGroup = Nothing
        col_gridRanduri_5.Width = 180
        col_gridRanduri_5.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridRanduri_5.ReadOnly = True
        gridRanduri.Columns.Add(col_gridRanduri_5)
        col_gridRanduri_6.AggregateFormatString = Nothing
        col_gridRanduri_6.FormatString = Nothing
        col_gridRanduri_6.HeaderText = "Tip bursă"
        col_gridRanduri_6.Key = "tip"
        col_gridRanduri_6.OptionGroup = Nothing
        col_gridRanduri_6.Width = 100
        col_gridRanduri_6.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridRanduri_6.ReadOnly = True
        gridRanduri.Columns.Add(col_gridRanduri_6)
        col_gridRanduri_7.AggregateFormatString = Nothing
        col_gridRanduri_7.FormatString = Nothing
        col_gridRanduri_7.HeaderText = "Stare"
        col_gridRanduri_7.Key = "stare"
        col_gridRanduri_7.OptionGroup = Nothing
        col_gridRanduri_7.Width = 90
        col_gridRanduri_7.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridRanduri_7.ReadOnly = True
        gridRanduri.Columns.Add(col_gridRanduri_7)
        col_gridRanduri_8.AggregateFormatString = Nothing
        col_gridRanduri_8.FormatString = Nothing
        col_gridRanduri_8.HeaderText = "Este elevul"
        col_gridRanduri_8.Key = "elev"
        col_gridRanduri_8.OptionGroup = Nothing
        col_gridRanduri_8.Width = 220
        col_gridRanduri_8.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridRanduri_8.ColumnType = KBotColumnType.Combo
        col_gridRanduri_8.ComboRequireExplicitSelection = True
        col_gridRanduri_8.ComboDropDownWidth = 220
        gridRanduri.Columns.Add(col_gridRanduri_8)
        col_gridRanduri_9.AggregateFormatString = Nothing
        col_gridRanduri_9.FormatString = Nothing
        col_gridRanduri_9.HeaderText = "Probleme"
        col_gridRanduri_9.Key = "motiv"
        col_gridRanduri_9.OptionGroup = Nothing
        col_gridRanduri_9.Width = 320
        col_gridRanduri_9.HeaderTextAlign = ContentAlignment.MiddleCenter
        col_gridRanduri_9.ReadOnly = True
        gridRanduri.Columns.Add(col_gridRanduri_9)
        gridRanduri.Dock = DockStyle.Fill
        gridRanduri.Margin = New Padding(0)
        gridRanduri.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridRanduri.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridRanduri.TabKeyMode = KBotTabKeyMode.NextEditableCell
        gridRanduri.EscapeCancelsRow = False
        gridRanduri.RowHeight = 24
        gridRanduri.Name = "gridRanduri"
        gridRanduri.TabIndex = 5
        '
        ' tlySurse
        '
        tlySurse.Controls.Add(btnExcel, 0, 0)
        tlySurse.Controls.Add(btnDinBurse, 1, 0)
        tlySurse.ColumnCount = 3
        tlySurse.ColumnStyles.Add(New ColumnStyle())
        tlySurse.ColumnStyles.Add(New ColumnStyle())
        tlySurse.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlySurse.RowCount = 1
        tlySurse.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlySurse.Margin = New Padding(0)
        tlySurse.AutoFitToTheme = False
        tlySurse.Padding = New Padding(0, 4, 0, 4)
        tlySurse.Size = New Size(600, 42)
        tlySurse.Dock = DockStyle.Top
        tlySurse.Name = "tlySurse"
        tlySurse.TabIndex = 6
        '
        ' btnExcel
        '
        btnExcel.AutoSize = True
        btnExcel.FlatStyle = FlatStyle.Flat
        btnExcel.Margin = New Padding(0, 0, 6, 0)
        btnExcel.Padding = New Padding(10, 0, 10, 0)
        btnExcel.Size = New Size(100, 34)
        btnExcel.Text = "Citește din Excel"
        btnExcel.UseVisualStyleBackColor = True
        btnExcel.Name = "btnExcel"
        btnExcel.TabIndex = 7
        '
        ' btnDinBurse
        '
        btnDinBurse.AutoSize = True
        btnDinBurse.FlatStyle = FlatStyle.Flat
        btnDinBurse.Margin = New Padding(0, 0, 6, 0)
        btnDinBurse.Padding = New Padding(10, 0, 10, 0)
        btnDinBurse.Size = New Size(100, 34)
        btnDinBurse.Text = "Preia din «Burse»"
        btnDinBurse.UseVisualStyleBackColor = True
        btnDinBurse.Name = "btnDinBurse"
        btnDinBurse.TabIndex = 8
        '
        ' tlySubsol
        '
        tlySubsol.Controls.Add(btnRenunta, 0, 0)
        tlySubsol.Controls.Add(btnImporta, 2, 0)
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
        tlySubsol.TabIndex = 9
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
        btnRenunta.TabIndex = 10
        '
        ' btnImporta
        '
        btnImporta.AutoSize = True
        btnImporta.FlatStyle = FlatStyle.Flat
        btnImporta.Margin = New Padding(0, 0, 6, 0)
        btnImporta.Padding = New Padding(10, 0, 10, 0)
        btnImporta.Size = New Size(100, 34)
        btnImporta.Text = "Importă"
        btnImporta.UseVisualStyleBackColor = True
        btnImporta.Name = "btnImporta"
        btnImporta.TabIndex = 11
        '
        ' BurseListaImportForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1080, 660)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(760, 460)
        Name = "BurseListaImportForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Importă lista de elevi"
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        splitLista.Panel1.ResumeLayout(False)
        splitLista.Panel2.ResumeLayout(False)
        CType(splitLista, ComponentModel.ISupportInitialize).EndInit()
        splitLista.ResumeLayout(False)
        CType(gridTipuri, ComponentModel.ISupportInitialize).EndInit()
        CType(gridRanduri, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents splitLista As SplitContainer
    Friend WithEvents gridTipuri As KBotDataView
    Friend WithEvents gridRanduri As KBotDataView
    Friend WithEvents tlySurse As KBotTableLayoutPanel
    Friend WithEvents btnExcel As Button
    Friend WithEvents btnDinBurse As Button
    Friend WithEvents tlySubsol As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnImporta As Button
End Class
