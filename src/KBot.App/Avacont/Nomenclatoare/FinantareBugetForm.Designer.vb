Imports KBot.Controls

' «Finantare.Org» (slice AV25-07): the versions on the left, their values on the right.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FinantareBugetForm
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
        Dim colData As KBotDataColumn = New KBotDataColumn()
        Dim colSs As KBotDataColumn = New KBotDataColumn()
        Dim colClsf As KBotDataColumn = New KBotDataColumn()
        Dim colTrim1 As KBotDataColumn = New KBotDataColumn()
        Dim colTrim2 As KBotDataColumn = New KBotDataColumn()
        Dim colTrim3 As KBotDataColumn = New KBotDataColumn()
        Dim colTrim4 As KBotDataColumn = New KBotDataColumn()
        Dim colTotal As KBotDataColumn = New KBotDataColumn()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        splitFinantare = New SplitContainer()
        tree = New AdvancedTreeControl()
        gridValori = New KBotDataView()
        CType(splitFinantare, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridValori, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        splitFinantare.Panel1.SuspendLayout()
        splitFinantare.Panel2.SuspendLayout()
        splitFinantare.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlCard, 0, 1)
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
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
        capBar.IconImage = My.Resources.Resources.Sekkyumu_Developpers_Web_Browser_32
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = True
        capBar.ShowMinimize = False
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(400, 44)
        capBar.TabStop = False
        capBar.Text = "K-BOT — Finantare.Org"
        capBar.Name = "capBar"
        capBar.TabIndex = 1
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(splitFinantare)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Margin = New Padding(0)
        pnlCard.Padding = New Padding(8, 6, 8, 6)
        pnlCard.Tag = "Card"
        pnlCard.Name = "pnlCard"
        pnlCard.TabIndex = 2
        '
        ' splitFinantare
        '
        splitFinantare.Panel1.Controls.Add(tree)
        splitFinantare.Panel2.Controls.Add(gridValori)
        splitFinantare.Dock = DockStyle.Fill
        splitFinantare.Margin = New Padding(0)
        splitFinantare.FixedPanel = FixedPanel.Panel1
        splitFinantare.Size = New Size(1262, 700)
        splitFinantare.Panel1MinSize = 220
        splitFinantare.Panel2MinSize = 500
        splitFinantare.SplitterWidth = 6
        splitFinantare.SplitterDistance = 380
        splitFinantare.Name = "splitFinantare"
        splitFinantare.TabIndex = 3
        '
        ' tree
        '
        tree.Dock = DockStyle.Fill
        tree.Margin = New Padding(0)
        tree.HeaderCaption = " VERSIUNI DE BUGET"
        tree.HeaderIconSize = New Size(18, 18)
        tree.HeaderLeftIcon = My.Resources.Resources.folder_open
        tree.HeaderRightIcon = My.Resources.Resources.filter
        tree.HeaderRightIconTooltip = "Ce documente arată arborele."
        tree.HeaderVisible = True
        tree.FooterCaptionStandalone = True
        tree.FooterVisible = True
        tree.Indent = 14
        tree.LeftIconSize = New Size(16, 16)
        tree.RightTextColumn = 170
        tree.Name = "tree"
        tree.TabIndex = 4
        '
        ' gridValori
        '
        gridValori.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridValori.CheckBoxes = KBotCheckBoxMode.RowsOnly
        colData.AggregateFormatString = Nothing
        colData.Format = KBotFormat.ShortDate
        colData.FormatString = Nothing
        colData.AllowGrouping = False
        colData.HeaderText = "Data"
        colData.HeaderTextAlign = ContentAlignment.MiddleCenter
        colData.Key = "data"
        colData.OptionGroup = Nothing
        colData.ReadOnly = True
        colData.ShowColumnFilter = True
        colData.TextAlign = ContentAlignment.MiddleCenter
        colData.ValueType = KBotValueType.DateTime
        colData.Width = 110
        colData.WidthPercent = 13D
        gridValori.Columns.Add(colData)
        colSs.AggregateFormatString = Nothing
        colSs.FormatString = Nothing
        colSs.HeaderText = "SS"
        colSs.HeaderTextAlign = ContentAlignment.MiddleCenter
        colSs.Key = "ss"
        colSs.OptionGroup = Nothing
        colSs.ReadOnly = True
        colSs.ShowColumnFilter = True
        colSs.TextAlign = ContentAlignment.MiddleCenter
        colSs.Width = 55
        colSs.WidthPercent = 6.5D
        gridValori.Columns.Add(colSs)
        colClsf.AggregateFormatString = Nothing
        colClsf.FormatString = Nothing
        colClsf.HeaderText = "Clasificație"
        colClsf.HeaderTextAlign = ContentAlignment.MiddleCenter
        colClsf.Key = "clsf"
        colClsf.OptionGroup = Nothing
        colClsf.ReadOnly = True
        colClsf.ShowColumnFilter = True
        colClsf.Width = 120
        gridValori.Columns.Add(colClsf)
        colTrim1.AggregateFormatString = Nothing
        colTrim1.DecimalPlaces = 2
        colTrim1.Format = KBotFormat.Standard
        colTrim1.FormatString = Nothing
        colTrim1.HeaderText = "Trim. 1"
        colTrim1.HeaderTextAlign = ContentAlignment.MiddleCenter
        colTrim1.Key = "trim1"
        colTrim1.OptionGroup = Nothing
        colTrim1.ReadOnly = True
        colTrim1.TextAlign = ContentAlignment.MiddleRight
        colTrim1.ValueType = KBotValueType.Number
        colTrim1.Width = 95
        colTrim1.WidthPercent = 11.2D
        gridValori.Columns.Add(colTrim1)
        colTrim2.AggregateFormatString = Nothing
        colTrim2.DecimalPlaces = 2
        colTrim2.Format = KBotFormat.Standard
        colTrim2.FormatString = Nothing
        colTrim2.HeaderText = "Trim. 2"
        colTrim2.HeaderTextAlign = ContentAlignment.MiddleCenter
        colTrim2.Key = "trim2"
        colTrim2.OptionGroup = Nothing
        colTrim2.ReadOnly = True
        colTrim2.TextAlign = ContentAlignment.MiddleRight
        colTrim2.ValueType = KBotValueType.Number
        colTrim2.Width = 95
        colTrim2.WidthPercent = 11.2D
        gridValori.Columns.Add(colTrim2)
        colTrim3.AggregateFormatString = Nothing
        colTrim3.DecimalPlaces = 2
        colTrim3.Format = KBotFormat.Standard
        colTrim3.FormatString = Nothing
        colTrim3.HeaderText = "Trim. 3"
        colTrim3.HeaderTextAlign = ContentAlignment.MiddleCenter
        colTrim3.Key = "trim3"
        colTrim3.OptionGroup = Nothing
        colTrim3.ReadOnly = True
        colTrim3.TextAlign = ContentAlignment.MiddleRight
        colTrim3.ValueType = KBotValueType.Number
        colTrim3.Width = 95
        colTrim3.WidthPercent = 11.2D
        gridValori.Columns.Add(colTrim3)
        colTrim4.AggregateFormatString = Nothing
        colTrim4.DecimalPlaces = 2
        colTrim4.Format = KBotFormat.Standard
        colTrim4.FormatString = Nothing
        colTrim4.HeaderText = "Trim. 4"
        colTrim4.HeaderTextAlign = ContentAlignment.MiddleCenter
        colTrim4.Key = "trim4"
        colTrim4.OptionGroup = Nothing
        colTrim4.ReadOnly = True
        colTrim4.TextAlign = ContentAlignment.MiddleRight
        colTrim4.ValueType = KBotValueType.Number
        colTrim4.Width = 95
        colTrim4.WidthPercent = 11.2D
        gridValori.Columns.Add(colTrim4)
        colTotal.AggregateFormatString = Nothing
        colTotal.DecimalPlaces = 2
        colTotal.Format = KBotFormat.Standard
        colTotal.FormatString = Nothing
        colTotal.HeaderText = "Total"
        colTotal.HeaderTextAlign = ContentAlignment.MiddleCenter
        colTotal.HeaderRightIcon = My.Resources.Resources.menu
        colTotal.HeaderRightIconTooltip = "Ce rânduri arată grila."
        colTotal.Key = "total"
        colTotal.OptionGroup = Nothing
        colTotal.ReadOnly = True
        colTotal.TextAlign = ContentAlignment.MiddleRight
        colTotal.ValueType = KBotValueType.Number
        colTotal.Width = 95
        colTotal.WidthPercent = 11.2D
        gridValori.Columns.Add(colTotal)
        ' «Clasificație» takes what the percent columns leave, so the four quarters and the total stay equal.
        gridValori.ColumnFillMode = KBotFillMode.SpecificColumn
        gridValori.FillColumnKey = "clsf"
        gridValori.Dock = DockStyle.Fill
        gridValori.EnableGrouping = True
        gridValori.FooterCaption = "Rânduri"
        gridValori.FooterVisible = True
        gridValori.Margin = New Padding(0)
        gridValori.RowHeight = 24
        gridValori.Name = "gridValori"
        gridValori.TabIndex = 5
        '
        ' FinantareBugetForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1280, 760)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(900, 520)
        Name = "FinantareBugetForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Finantare.Org"
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        splitFinantare.Panel1.ResumeLayout(False)
        splitFinantare.Panel2.ResumeLayout(False)
        CType(splitFinantare, ComponentModel.ISupportInitialize).EndInit()
        splitFinantare.ResumeLayout(False)
        CType(gridValori, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents splitFinantare As SplitContainer
    Friend WithEvents tree As AdvancedTreeControl
    Friend WithEvents gridValori As KBotDataView
End Class
