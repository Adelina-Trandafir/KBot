Imports KBot.Controls

' «Modificare operatii» (slice AV02-05, the Access form ModificareNC1280): the list of the posted operations (the info panel under it was removed in DGV0-02).
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ModificareOperatiiForm
    Inherits Global.KBot.Theming.KBotShellForm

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
        Dim KBotDataColumn4 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn5 As KBotDataColumn = New KBotDataColumn()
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
        tips = New KBotToolTip(components)
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        ntfMesaj = New KBotNotice()
        pnlCard = New Panel()
        tlyBody = New KBotTableLayoutPanel()
        gridOperatii = New KBotDataView()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        tlyBody.SuspendLayout()
        CType(gridOperatii, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tlyMain
        ' 
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(ntfMesaj, 0, 1)
        tlyMain.Controls.Add(pnlCard, 0, 2)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(2, 2)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.RowCount = 3
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = New Size(1612, 836)
        tlyMain.TabIndex = 0
        ' 
        ' capBar
        ' 
        capBar.Dock = DockStyle.Fill
        capBar.IconImage = My.Resources.Resources.cells
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = True
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(1612, 66)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Modificare operații"
        ' 
        ' ntfMesaj
        ' 
        ntfMesaj.BackColor = Color.Transparent
        ntfMesaj.Dock = DockStyle.Fill
        ntfMesaj.Location = New Point(12, 75)
        ntfMesaj.Margin = New Padding(12, 9, 12, 0)
        ntfMesaj.Name = "ntfMesaj"
        ntfMesaj.Size = New Size(1588, 60)
        ntfMesaj.TabIndex = 1
        ntfMesaj.TabStop = False
        ntfMesaj.Visible = False
        ' 
        ' pnlCard
        ' 
        pnlCard.Controls.Add(tlyBody)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 135)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(12, 9, 12, 9)
        pnlCard.Size = New Size(1612, 701)
        pnlCard.TabIndex = 2
        pnlCard.Tag = "Card"
        ' 
        ' tlyBody
        ' 
        tlyBody.ColumnCount = 1
        tlyBody.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyBody.Controls.Add(gridOperatii, 0, 0)
        tlyBody.Dock = DockStyle.Fill
        tlyBody.Location = New Point(12, 9)
        tlyBody.Margin = New Padding(0)
        tlyBody.Name = "tlyBody"
        tlyBody.RowCount = 1
        tlyBody.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyBody.Size = New Size(1588, 683)
        tlyBody.TabIndex = 0
        ' 
        ' gridOperatii
        ' 
        gridOperatii.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridOperatii.SortIconStyle = KBotSortIconStyle.BarSortIcons
        gridOperatii.BackColor = SystemColors.Window
        gridOperatii.ColumnFillMode = KBotFillMode.SpecificColumn
        KBotDataColumn1.AggregateFormatString = Nothing
        KBotDataColumn1.AllowGrouping = False
        KBotDataColumn1.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn1.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn1.FormatString = Nothing
        KBotDataColumn1.HeaderText = ""
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Key = "tip"
        KBotDataColumn1.OptionGroup = Nothing
        KBotDataColumn1.ReadOnly = True
        KBotDataColumn1.ShowColumnFilter = True
        KBotDataColumn1.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Width = 40
        KBotDataColumn2.AggregateFormatString = Nothing
        KBotDataColumn2.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn2.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn2.FormatString = Nothing
        KBotDataColumn2.HeaderText = "NC"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "nc"
        KBotDataColumn2.OptionGroup = Nothing
        KBotDataColumn2.ReadOnly = True
        KBotDataColumn2.ShowColumnFilter = True
        KBotDataColumn2.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn2.ValueType = KBotValueType.Number
        KBotDataColumn2.WidthPercent = New Decimal(New Integer() {8, 0, 0, 0})
        KBotDataColumn3.AggregateFormatString = Nothing
        KBotDataColumn3.AllowGrouping = False
        KBotDataColumn3.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn3.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn3.FormatString = Nothing
        KBotDataColumn3.HeaderText = "Doc."
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Key = "doc"
        KBotDataColumn3.OptionGroup = Nothing
        KBotDataColumn3.ReadOnly = True
        KBotDataColumn3.ShowColumnFilter = True
        KBotDataColumn3.WidthPercent = New Decimal(New Integer() {12, 0, 0, 0})
        KBotDataColumn4.AggregateFormatString = Nothing
        KBotDataColumn4.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn4.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn4.Format = KBotFormat.ShortDate
        KBotDataColumn4.FormatString = Nothing
        KBotDataColumn4.HeaderText = "Data"
        KBotDataColumn4.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn4.Key = "data"
        KBotDataColumn4.OptionGroup = Nothing
        KBotDataColumn4.ReadOnly = True
        KBotDataColumn4.ShowColumnFilter = True
        KBotDataColumn4.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn4.ValueType = KBotValueType.DateTime
        KBotDataColumn4.Width = 87
        KBotDataColumn5.AggregateFormatString = Nothing
        KBotDataColumn5.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn5.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn5.FormatString = Nothing
        KBotDataColumn5.HeaderText = "Clasificație"
        KBotDataColumn5.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn5.Key = "clsf"
        KBotDataColumn5.OptionGroup = Nothing
        KBotDataColumn5.ReadOnly = True
        KBotDataColumn5.ShowColumnFilter = True
        KBotDataColumn5.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn5.WidthPercent = New Decimal(New Integer() {14, 0, 0, 0})
        KBotDataColumn6.AggregateFormatString = Nothing
        KBotDataColumn6.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn6.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn6.FormatString = Nothing
        KBotDataColumn6.HeaderText = "Fel"
        KBotDataColumn6.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Key = "fel"
        KBotDataColumn6.OptionGroup = Nothing
        KBotDataColumn6.ReadOnly = True
        KBotDataColumn6.ShowColumnFilter = True
        KBotDataColumn6.WidthPercent = New Decimal(New Integer() {10, 0, 0, 0})
        KBotDataColumn7.AggregateFormatString = Nothing
        KBotDataColumn7.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn7.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn7.FormatString = Nothing
        KBotDataColumn7.HeaderText = "Jurn."
        KBotDataColumn7.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn7.Key = "jurnal"
        KBotDataColumn7.OptionGroup = Nothing
        KBotDataColumn7.ReadOnly = True
        KBotDataColumn7.ShowColumnFilter = True
        KBotDataColumn7.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn7.WidthPercent = New Decimal(New Integer() {10, 0, 0, 0})
        KBotDataColumn8.AggregateFormatString = Nothing
        KBotDataColumn8.AllowGrouping = False
        KBotDataColumn8.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn8.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn8.FormatString = Nothing
        KBotDataColumn8.HeaderText = "Explicație"
        KBotDataColumn8.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn8.Key = "explicatie"
        KBotDataColumn8.MinWidth = 150
        KBotDataColumn8.OptionGroup = Nothing
        KBotDataColumn8.ReadOnly = True
        KBotDataColumn8.ShowColumnFilter = True
        KBotDataColumn8.Width = 150
        KBotDataColumn9.AggregateFormatString = Nothing
        KBotDataColumn9.AllowGrouping = False
        KBotDataColumn9.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn9.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn9.FormatString = Nothing
        KBotDataColumn9.HeaderText = "Cont debit"
        KBotDataColumn9.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn9.Key = "debit"
        KBotDataColumn9.OptionGroup = Nothing
        KBotDataColumn9.ReadOnly = True
        KBotDataColumn9.ShowColumnFilter = True
        KBotDataColumn9.WidthPercent = New Decimal(New Integer() {23, 0, 0, 0})
        KBotDataColumn10.AggregateFormatString = Nothing
        KBotDataColumn10.AllowGrouping = False
        KBotDataColumn10.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn10.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn10.FormatString = Nothing
        KBotDataColumn10.HeaderText = "Cont credit"
        KBotDataColumn10.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn10.Key = "credit"
        KBotDataColumn10.OptionGroup = Nothing
        KBotDataColumn10.ReadOnly = True
        KBotDataColumn10.ShowColumnFilter = True
        KBotDataColumn10.WidthPercent = New Decimal(New Integer() {23, 0, 0, 0})
        KBotDataColumn11.Aggregate = KBotAggregate.Sum
        KBotDataColumn11.AggregateFormatString = Nothing
        KBotDataColumn11.AllowGrouping = False
        KBotDataColumn11.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn11.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn11.DecimalPlaces = 2
        KBotDataColumn11.Format = KBotFormat.Standard
        KBotDataColumn11.FormatString = Nothing
        KBotDataColumn11.HeaderText = "Sumă"
        KBotDataColumn11.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn11.Key = "suma"
        KBotDataColumn11.OptionGroup = Nothing
        KBotDataColumn11.ReadOnly = True
        KBotDataColumn11.ShowColumnFilter = True
        KBotDataColumn11.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn11.ValueType = KBotValueType.Number
        KBotDataColumn11.Width = 95
        KBotDataColumn12.AggregateFormatString = Nothing
        KBotDataColumn12.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn12.ColumnType = KBotColumnType.CheckBox
        KBotDataColumn12.FormatString = Nothing
        KBotDataColumn12.HeaderText = "Ch"
        KBotDataColumn12.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn12.Key = "chelt"
        KBotDataColumn12.MinWidth = 28
        KBotDataColumn12.OptionGroup = Nothing
        KBotDataColumn12.ReadOnly = True
        KBotDataColumn12.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn12.Width = 28
        KBotDataColumn13.AggregateFormatString = Nothing
        KBotDataColumn13.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn13.ColumnType = KBotColumnType.CheckBox
        KBotDataColumn13.FormatString = Nothing
        KBotDataColumn13.HeaderText = "Cf"
        KBotDataColumn13.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn13.Key = "cfpp"
        KBotDataColumn13.MinWidth = 28
        KBotDataColumn13.OptionGroup = Nothing
        KBotDataColumn13.ReadOnly = True
        KBotDataColumn13.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn13.Width = 28
        KBotDataColumn14.AggregateFormatString = Nothing
        KBotDataColumn14.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn14.FormatString = Nothing
        KBotDataColumn14.HeaderText = "O"
        KBotDataColumn14.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn14.Key = "ord"
        KBotDataColumn14.MinWidth = 28
        KBotDataColumn14.OptionGroup = Nothing
        KBotDataColumn14.ReadOnly = True
        KBotDataColumn14.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn14.Width = 28
        KBotDataColumn15.AggregateFormatString = Nothing
        KBotDataColumn15.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn15.ColumnType = KBotColumnType.CheckBox
        KBotDataColumn15.FormatString = Nothing
        KBotDataColumn15.HeaderText = "R"
        KBotDataColumn15.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn15.Key = "rec"
        KBotDataColumn15.MinWidth = 28
        KBotDataColumn15.NullShowsMixedCheck = True
        KBotDataColumn15.OptionGroup = Nothing
        KBotDataColumn15.ReadOnly = True
        KBotDataColumn15.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn15.Width = 28
        gridOperatii.Columns.Add(KBotDataColumn1)
        gridOperatii.Columns.Add(KBotDataColumn2)
        gridOperatii.Columns.Add(KBotDataColumn3)
        gridOperatii.Columns.Add(KBotDataColumn4)
        gridOperatii.Columns.Add(KBotDataColumn5)
        gridOperatii.Columns.Add(KBotDataColumn6)
        gridOperatii.Columns.Add(KBotDataColumn7)
        gridOperatii.Columns.Add(KBotDataColumn8)
        gridOperatii.Columns.Add(KBotDataColumn9)
        gridOperatii.Columns.Add(KBotDataColumn10)
        gridOperatii.Columns.Add(KBotDataColumn11)
        gridOperatii.Columns.Add(KBotDataColumn12)
        gridOperatii.Columns.Add(KBotDataColumn13)
        gridOperatii.Columns.Add(KBotDataColumn14)
        gridOperatii.Columns.Add(KBotDataColumn15)
        gridOperatii.Dock = DockStyle.Fill
        gridOperatii.EnableGrouping = True
        gridOperatii.FillColumnKey = "explicatie"
        gridOperatii.Font = New Font("Calibri", 9F)
        gridOperatii.FooterVisible = True
        gridOperatii.Location = New Point(0, 0)
        gridOperatii.Margin = New Padding(0)
        gridOperatii.Name = "gridOperatii"
        gridOperatii.Size = New Size(1588, 683)
        gridOperatii.TabIndex = 0
        ' 
        ' ModificareOperatiiForm
        ' 
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1616, 840)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        KeyPreview = True
        Margin = New Padding(4)
        MinimizeBox = False
        MinimumSize = New Size(1440, 840)
        Name = "ModificareOperatiiForm"
        Padding = New Padding(2)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "K-BOT — Modificare operații"
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        tlyBody.ResumeLayout(False)
        CType(gridOperatii, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents ntfMesaj As KBotNotice
    Friend WithEvents pnlCard As Panel
    Friend WithEvents tlyBody As KBotTableLayoutPanel
    Friend WithEvents gridOperatii As KBotDataView
End Class
