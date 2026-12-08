' The «Unități proiect» page of «Rulare» (slice ME22-01): the units of the chosen database with their «Proiect» tick, and the check / update of the
' classifications of the project units. All controls are declared HERE; coordinates are in the 96 dpi it was authored at.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ProjectUnitsView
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
        Dim gridCol1 As KBotDataColumn = New KBotDataColumn()
        Dim gridCol2 As KBotDataColumn = New KBotDataColumn()
        Dim gridCol3 As KBotDataColumn = New KBotDataColumn()
        Dim gridCol4 As KBotDataColumn = New KBotDataColumn()
        Dim gridCol5 As KBotDataColumn = New KBotDataColumn()
        Dim gridCol6 As KBotDataColumn = New KBotDataColumn()
        Dim gridCol7 As KBotDataColumn = New KBotDataColumn()
        Dim gridCol8 As KBotDataColumn = New KBotDataColumn()
        tips = New KBotToolTip(components)
        tlyMain = New KBotTableLayoutPanel()
        tlyBar = New KBotTableLayoutPanel()
        btnLoad = New KBotButton()
        btnSave = New KBotButton()
        btnCheck = New KBotButton()
        btnRepair = New KBotButton()
        splitMain = New SplitContainer()
        grid = New AdminDataView()
        txtOutput = New KBotTextBox()
        CType(grid, ComponentModel.ISupportInitialize).BeginInit()
        CType(splitMain, ComponentModel.ISupportInitialize).BeginInit()
        splitMain.Panel1.SuspendLayout()
        splitMain.Panel2.SuspendLayout()
        splitMain.SuspendLayout()
        tlyMain.SuspendLayout()
        tlyBar.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.AutoFitToTheme = False
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(tlyBar, 0, 0)
        tlyMain.Controls.Add(splitMain, 0, 1)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(0, 0)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.Padding = New Padding(8)
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = New Size(900, 560)
        tlyMain.TabIndex = 0
        '
        ' tlyBar
        '
        tlyBar.AutoFitToTheme = False
        tlyBar.ColumnCount = 5
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyBar.Controls.Add(btnLoad, 0, 0)
        tlyBar.Controls.Add(btnSave, 1, 0)
        tlyBar.Controls.Add(btnCheck, 2, 0)
        tlyBar.Controls.Add(btnRepair, 3, 0)
        tlyBar.Dock = DockStyle.Fill
        tlyBar.Location = New Point(8, 8)
        tlyBar.Margin = New Padding(0)
        tlyBar.Name = "tlyBar"
        tlyBar.RowCount = 1
        tlyBar.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        tlyBar.Size = New Size(884, 44)
        tlyBar.TabIndex = 1
        '
        ' btnLoad
        '
        btnLoad.Dock = DockStyle.Fill
        btnLoad.Location = New Point(0, 0)
        btnLoad.Margin = New Padding(0, 2, 6, 6)
        btnLoad.Name = "btnLoad"
        btnLoad.Size = New Size(124, 36)
        btnLoad.TabIndex = 2
        btnLoad.Text = "Citește"
        tips.SetToolTipHeader(btnLoad, "Citește")
        tips.SetToolTipText(btnLoad, "Recitește unitățile bazei alese.")
        '
        ' btnSave
        '
        btnSave.Dock = DockStyle.Fill
        btnSave.Location = New Point(0, 0)
        btnSave.Margin = New Padding(0, 2, 6, 6)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(174, 36)
        btnSave.TabIndex = 3
        btnSave.Text = "Salvează bifele"
        tips.SetToolTipHeader(btnSave, "Salvează bifele")
        tips.SetToolTipText(btnSave, "Scrie în baza aleasă bifele «Proiect» schimbate.")
        '
        ' btnCheck
        '
        btnCheck.Dock = DockStyle.Fill
        btnCheck.Location = New Point(0, 0)
        btnCheck.Margin = New Padding(0, 2, 6, 6)
        btnCheck.Name = "btnCheck"
        btnCheck.Primary = True
        btnCheck.Size = New Size(124, 36)
        btnCheck.TabIndex = 4
        btnCheck.Text = "Verifică"
        tips.SetToolTipHeader(btnCheck, "Verifică")
        tips.SetToolTipText(btnCheck, "Arată, pe baza aleasă sau pe toate, ce mai ține de clasificațiile unităților proiect. Doar citește.")
        '
        ' btnRepair
        '
        btnRepair.Dock = DockStyle.Fill
        btnRepair.Location = New Point(0, 0)
        btnRepair.Margin = New Padding(0, 2, 6, 6)
        btnRepair.Name = "btnRepair"
        btnRepair.Size = New Size(154, 36)
        btnRepair.TabIndex = 5
        btnRepair.Text = "Actualizează"
        tips.SetToolTipHeader(btnRepair, "Actualizează")
        tips.SetToolTipText(btnRepair, "Mută totul pe clasificația unității care nu e proiect. Se aprinde după «Verifică», când are ce muta.")
        '
        ' splitMain
        '
        splitMain.Dock = DockStyle.Fill
        splitMain.Location = New Point(8, 52)
        splitMain.Margin = New Padding(0)
        splitMain.Name = "splitMain"
        splitMain.Orientation = Orientation.Horizontal
        splitMain.Panel1.Controls.Add(grid)
        splitMain.Panel1MinSize = 80
        splitMain.Panel2.Controls.Add(txtOutput)
        splitMain.Panel2MinSize = 80
        splitMain.Size = New Size(884, 500)
        splitMain.SplitterDistance = 200
        splitMain.SplitterWidth = 6
        splitMain.TabIndex = 6
        '
        ' grid
        '
        grid.AutoSizeColumnsMode = KBotAutoSizeMode.None
        grid.ColumnFillMode = KBotFillMode.SpecificColumn
        gridCol1.AggregateFormatString = Nothing
        gridCol1.ColumnType = KBotColumnType.CheckBox
        gridCol1.FormatString = Nothing
        gridCol1.HeaderText = "Proiect"
        gridCol1.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridCol1.Key = "proiect"
        gridCol1.MinWidth = 60
        gridCol1.OptionGroup = Nothing
        gridCol1.ValueType = KBotValueType.Boolean
        gridCol1.Width = 80
        gridCol2.AggregateFormatString = Nothing
        gridCol2.FormatString = Nothing
        gridCol2.HeaderText = "IdUnitate"
        gridCol2.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridCol2.Key = "idunitate"
        gridCol2.MinWidth = 60
        gridCol2.OptionGroup = Nothing
        gridCol2.ReadOnly = True
        gridCol2.Width = 90
        gridCol3.AggregateFormatString = Nothing
        gridCol3.FormatString = Nothing
        gridCol3.HeaderText = "Unitatea"
        gridCol3.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridCol3.Key = "detalii"
        gridCol3.MinWidth = 100
        gridCol3.OptionGroup = Nothing
        gridCol3.ReadOnly = True
        gridCol3.Width = 260
        gridCol4.AggregateFormatString = Nothing
        gridCol4.FormatString = Nothing
        gridCol4.HeaderText = "Sector-sursă"
        gridCol4.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridCol4.Key = "ss"
        gridCol4.MinWidth = 60
        gridCol4.OptionGroup = Nothing
        gridCol4.ReadOnly = True
        gridCol4.Width = 100
        gridCol5.AggregateFormatString = Nothing
        gridCol5.FormatString = Nothing
        gridCol5.HeaderText = "An"
        gridCol5.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridCol5.Key = "an"
        gridCol5.MinWidth = 50
        gridCol5.OptionGroup = Nothing
        gridCol5.ReadOnly = True
        gridCol5.Width = 70
        gridCol6.AggregateFormatString = Nothing
        gridCol6.FormatString = Nothing
        gridCol6.HeaderText = "Cod program"
        gridCol6.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridCol6.Key = "codprogram"
        gridCol6.MinWidth = 60
        gridCol6.OptionGroup = Nothing
        gridCol6.ReadOnly = True
        gridCol6.Width = 120
        gridCol7.AggregateFormatString = Nothing
        gridCol7.FormatString = Nothing
        gridCol7.HeaderText = "Ascunsă"
        gridCol7.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridCol7.Key = "ascuns"
        gridCol7.MinWidth = 50
        gridCol7.OptionGroup = Nothing
        gridCol7.ReadOnly = True
        gridCol7.Width = 80
        gridCol8.AggregateFormatString = Nothing
        gridCol8.FormatString = Nothing
        gridCol8.HeaderText = "Clasificații"
        gridCol8.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridCol8.Key = "clasificatii"
        gridCol8.MinWidth = 60
        gridCol8.OptionGroup = Nothing
        gridCol8.ReadOnly = True
        gridCol8.Width = 100
        grid.Columns.Add(gridCol1)
        grid.Columns.Add(gridCol2)
        grid.Columns.Add(gridCol3)
        grid.Columns.Add(gridCol4)
        grid.Columns.Add(gridCol5)
        grid.Columns.Add(gridCol6)
        grid.Columns.Add(gridCol7)
        grid.Columns.Add(gridCol8)
        grid.Dock = DockStyle.Fill
        grid.FillColumnKey = "detalii"
        grid.Location = New Point(0, 0)
        grid.Margin = New Padding(0)
        grid.Name = "grid"
        grid.Size = New Size(884, 200)
        grid.TabIndex = 7
        '
        ' txtOutput
        '
        txtOutput.CornerRadius = 0
        txtOutput.Dock = DockStyle.Fill
        txtOutput.Font = New Font("Consolas", 9.75F)
        txtOutput.Location = New Point(0, 0)
        txtOutput.Margin = New Padding(0)
        txtOutput.MaxLength = 1000000
        txtOutput.Name = "txtOutput"
        txtOutput.ReadOnly = True
        txtOutput.ScrollBars = ScrollBars.Both
        txtOutput.Size = New Size(884, 294)
        txtOutput.TabIndex = 8
        tips.SetToolTipHeader(txtOutput, "Rezultat")
        tips.SetToolTipText(txtOutput, "Ce spun verificarea și actualizarea, câte un bloc pe fiecare bază.")
        '
        ' ProjectUnitsView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyMain)
        Name = "ProjectUnitsView"
        Size = New Size(900, 560)
        CType(grid, ComponentModel.ISupportInitialize).EndInit()
        splitMain.Panel1.ResumeLayout(False)
        splitMain.Panel2.ResumeLayout(False)
        CType(splitMain, ComponentModel.ISupportInitialize).EndInit()
        splitMain.ResumeLayout(False)
        tlyMain.ResumeLayout(False)
        tlyBar.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents tlyBar As KBotTableLayoutPanel
    Friend WithEvents btnLoad As KBotButton
    Friend WithEvents btnSave As KBotButton
    Friend WithEvents btnCheck As KBotButton
    Friend WithEvents btnRepair As KBotButton
    Friend WithEvents splitMain As SplitContainer
    Friend WithEvents grid As AdminDataView
    Friend WithEvents txtOutput As KBotTextBox
End Class
