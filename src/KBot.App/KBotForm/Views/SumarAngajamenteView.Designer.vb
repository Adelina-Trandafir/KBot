<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SumarAngajamenteView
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
        Dim KBotDataColumn1 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn2 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn3 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn4 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn5 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn6 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn7 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn8 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn9 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn10 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn11 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn12 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn13 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn14 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn15 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotDataColumn16 As KBot.Controls.KBotDataColumn = New Controls.KBotDataColumn()
        Dim KBotGroupLevel1 As KBot.Controls.KBotGroupLevel = New Controls.KBotGroupLevel()
        pnlTop = New Panel()
        lblStatus = New Label()
        splitTree = New SplitContainer()
        tree = New Controls.AdvancedTreeControl()
        grid = New Controls.KBotDataView()
        lblEmpty = New Label()
        pnlTop.SuspendLayout()
        CType(splitTree, ComponentModel.ISupportInitialize).BeginInit()
        splitTree.Panel1.SuspendLayout()
        splitTree.Panel2.SuspendLayout()
        splitTree.SuspendLayout()
        CType(grid, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlTop
        '
        pnlTop.Controls.Add(lblStatus)
        pnlTop.Dock = DockStyle.Top
        pnlTop.Location = New Point(0, 0)
        pnlTop.Margin = New Padding(4, 5, 4, 5)
        pnlTop.Name = "pnlTop"
        pnlTop.Padding = New Padding(12, 8, 12, 8)
        pnlTop.Size = New Size(1142, 56)
        pnlTop.TabIndex = 0
        '
        ' lblStatus
        '
        lblStatus.Dock = DockStyle.Fill
        lblStatus.Location = New Point(12, 8)
        lblStatus.Margin = New Padding(4, 0, 4, 0)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(1118, 40)
        lblStatus.TabIndex = 0
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        '
        ' splitTree
        '
        splitTree.Dock = DockStyle.Fill
        splitTree.Location = New Point(0, 56)
        splitTree.Margin = New Padding(0)
        splitTree.Name = "splitTree"
        '
        ' splitTree.Panel1
        '
        splitTree.Panel1.Controls.Add(tree)
        splitTree.Panel1MinSize = 100
        '
        ' splitTree.Panel2
        '
        splitTree.Panel2.Controls.Add(grid)
        splitTree.Panel2.Controls.Add(lblEmpty)
        splitTree.Size = New Size(1142, 670)
        splitTree.SplitterDistance = 140
        splitTree.SplitterWidth = 6
        splitTree.TabIndex = 1
        '
        ' tree
        '
        tree.Dock = DockStyle.Fill
        tree.Font = New Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tree.FooterCaption = "Sincronizează"
        tree.FooterRightIcon = My.Resources.Resources.Jonas_Rask_Danish_Royalty_Free_Refresh_32
        tree.FooterRightIconTooltip = "Descarcă din nou din FOREXE lista angajamentelor active" & vbLf & "și o compară cu ce are K-BOT." & vbLf & "Se face și singură, o dată pe zi, la conectare."
        tree.FooterTextAlign = ContentAlignment.MiddleRight
        tree.FooterVisible = True
        tree.HeaderCaption = " VERSIUNI"
        tree.HeaderIconSize = New Size(18, 18)
        tree.HeaderLeftIcon = My.Resources.Resources.folder_open
        tree.HeaderRightIcon = My.Resources.Resources.settings__1_
        tree.HeaderRightIconTooltip = "Opțiunile listei:" & vbLf & "arată și angajamentele inactive (cu rezervări FOREXE 0)."
        tree.HeaderVisible = True
        tree.Indent = 8
        tree.ItemHeight = 20
        tree.LeftIconSize = New Size(14, 14)
        tree.Location = New Point(0, 0)
        tree.Margin = New Padding(0)
        tree.Name = "tree"
        tree.PaddingExpanderGap = 10
        tree.PaddingIconGap = 10
        tree.PaddingTreeStart = 8
        tree.ReserveRightIconSpace = True
        tree.RightTextWidth = 50
        tree.Size = New Size(140, 670)
        tree.TabIndex = 0
        '
        ' grid
        '
        grid.AutoSizeColumnsMode = KBot.Controls.KBotAutoSizeMode.None
        grid.AutoSizeHeaderHeight = False
        grid.ColumnFillMode = KBot.Controls.KBotFillMode.SpecificColumn
        KBotDataColumn1.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn1.ColumnFilterIconSize = New Size(14, 14)
        KBotDataColumn1.HeaderText = "Status"
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Key = "status"
        KBotDataColumn1.MinWidth = 56
        KBotDataColumn1.ReadOnly = True
        KBotDataColumn1.ShowColumnFilter = True
        KBotDataColumn1.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Width = 56
        KBotDataColumn2.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn2.ColumnFilterIconSize = New Size(14, 14)
        KBotDataColumn2.ColumnFont = New Font("Calibri", 9F, FontStyle.Bold)
        KBotDataColumn2.Frozen = True
        KBotDataColumn2.HeaderText = "Cod angajament"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "cod"
        KBotDataColumn2.MinWidth = 100
        KBotDataColumn2.ReadOnly = True
        KBotDataColumn2.ShowColumnFilter = True
        KBotDataColumn2.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Width = 110
        KBotDataColumn3.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn3.ColumnFilterIconSize = New Size(14, 14)
        KBotDataColumn3.HeaderText = "Ind."
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Key = "ind"
        KBotDataColumn3.MinWidth = 50
        KBotDataColumn3.ReadOnly = True
        KBotDataColumn3.ShowColumnFilter = True
        KBotDataColumn3.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Width = 54
        KBotDataColumn4.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn4.ColumnFilterIconSize = New Size(14, 14)
        KBotDataColumn4.HeaderText = "Descriere"
        KBotDataColumn4.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn4.Key = "descriere"
        KBotDataColumn4.MinWidth = 140
        KBotDataColumn4.ReadOnly = True
        KBotDataColumn4.ShowColumnFilter = True
        KBotDataColumn4.Width = 200
        KBotDataColumn5.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn5.ColumnFilterIconSize = New Size(14, 14)
        KBotDataColumn5.HeaderText = "Sursa"
        KBotDataColumn5.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn5.Key = "sursa"
        KBotDataColumn5.MinWidth = 50
        KBotDataColumn5.ReadOnly = True
        KBotDataColumn5.ShowColumnFilter = True
        KBotDataColumn5.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn5.Width = 56
        KBotDataColumn6.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn6.ColumnFilterIconSize = New Size(14, 14)
        KBotDataColumn6.HeaderText = "Clasificația"
        KBotDataColumn6.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Key = "clsf"
        KBotDataColumn6.MinWidth = 110
        KBotDataColumn6.ReadOnly = True
        KBotDataColumn6.ShowColumnFilter = True
        KBotDataColumn6.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Width = 120
        KBotDataColumn7.Aggregate = KBot.Controls.KBotAggregate.Sum
        KBotDataColumn7.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn7.DecimalPlaces = 2
        KBotDataColumn7.Format = KBot.Controls.KBotFormat.Standard
        KBotDataColumn7.HeaderGroup = "Credit bugetar"
        KBotDataColumn7.HeaderText = "FOREXE"
        KBotDataColumn7.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn7.Key = "cb_fx"
        KBotDataColumn7.ReadOnly = True
        KBotDataColumn7.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn7.ValueType = KBot.Controls.KBotValueType.Number
        KBotDataColumn7.Width = 100
        KBotDataColumn8.Aggregate = KBot.Controls.KBotAggregate.Sum
        KBotDataColumn8.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn8.DecimalPlaces = 2
        KBotDataColumn8.Format = KBot.Controls.KBotFormat.Standard
        KBotDataColumn8.HeaderGroup = "Credit bugetar"
        KBotDataColumn8.HeaderText = "K-BOT"
        KBotDataColumn8.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn8.Key = "cb_kbot"
        KBotDataColumn8.ReadOnly = True
        KBotDataColumn8.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn8.ValueType = KBot.Controls.KBotValueType.Number
        KBotDataColumn8.Width = 100
        KBotDataColumn9.Aggregate = KBot.Controls.KBotAggregate.Sum
        KBotDataColumn9.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn9.DecimalPlaces = 2
        KBotDataColumn9.Format = KBot.Controls.KBotFormat.Standard
        KBotDataColumn9.HeaderGroup = "Rezervări"
        KBotDataColumn9.HeaderText = "FOREXE"
        KBotDataColumn9.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn9.Key = "rez_fx"
        KBotDataColumn9.ReadOnly = True
        KBotDataColumn9.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn9.ValueType = KBot.Controls.KBotValueType.Number
        KBotDataColumn9.Width = 100
        KBotDataColumn10.Aggregate = KBot.Controls.KBotAggregate.Sum
        KBotDataColumn10.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn10.DecimalPlaces = 2
        KBotDataColumn10.Format = KBot.Controls.KBotFormat.Standard
        KBotDataColumn10.HeaderGroup = "Rezervări"
        KBotDataColumn10.HeaderText = "K-BOT"
        KBotDataColumn10.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn10.Key = "rez_kbot"
        KBotDataColumn10.ReadOnly = True
        KBotDataColumn10.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn10.ValueType = KBot.Controls.KBotValueType.Number
        KBotDataColumn10.Width = 100
        KBotDataColumn11.Aggregate = KBot.Controls.KBotAggregate.Sum
        KBotDataColumn11.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn11.DecimalPlaces = 2
        KBotDataColumn11.Format = KBot.Controls.KBotFormat.Standard
        KBotDataColumn11.HeaderGroup = "Recepții"
        KBotDataColumn11.HeaderText = "FOREXE"
        KBotDataColumn11.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn11.Key = "rec_fx"
        KBotDataColumn11.ReadOnly = True
        KBotDataColumn11.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn11.ValueType = KBot.Controls.KBotValueType.Number
        KBotDataColumn11.Width = 100
        KBotDataColumn12.Aggregate = KBot.Controls.KBotAggregate.Sum
        KBotDataColumn12.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn12.DecimalPlaces = 2
        KBotDataColumn12.Format = KBot.Controls.KBotFormat.Standard
        KBotDataColumn12.HeaderGroup = "Recepții"
        KBotDataColumn12.HeaderText = "K-BOT"
        KBotDataColumn12.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn12.Key = "rec_kbot"
        KBotDataColumn12.ReadOnly = True
        KBotDataColumn12.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn12.ValueType = KBot.Controls.KBotValueType.Number
        KBotDataColumn12.Width = 100
        KBotDataColumn13.Aggregate = KBot.Controls.KBotAggregate.Sum
        KBotDataColumn13.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn13.DecimalPlaces = 2
        KBotDataColumn13.Format = KBot.Controls.KBotFormat.Standard
        KBotDataColumn13.HeaderGroup = "Plăți"
        KBotDataColumn13.HeaderText = "FOREXE"
        KBotDataColumn13.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn13.Key = "plt_fx"
        KBotDataColumn13.ReadOnly = True
        KBotDataColumn13.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn13.ValueType = KBot.Controls.KBotValueType.Number
        KBotDataColumn13.Width = 100
        KBotDataColumn14.Aggregate = KBot.Controls.KBotAggregate.Sum
        KBotDataColumn14.CellPadding = New Padding(2, 0, 2, 0)
        KBotDataColumn14.DecimalPlaces = 2
        KBotDataColumn14.Format = KBot.Controls.KBotFormat.Standard
        KBotDataColumn14.HeaderGroup = "Plăți"
        KBotDataColumn14.HeaderText = "K-BOT"
        KBotDataColumn14.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn14.Key = "plt_kbot"
        KBotDataColumn14.ReadOnly = True
        KBotDataColumn14.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn14.ValueType = KBot.Controls.KBotValueType.Number
        KBotDataColumn14.Width = 100
        KBotDataColumn15.ColumnFilterIcon = My.Resources.Resources.filter
        KBotDataColumn15.ColumnFilterIconSize = New Size(14, 14)
        KBotDataColumn15.HeaderText = "Stare"
        KBotDataColumn15.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn15.Key = "stare"
        KBotDataColumn15.MinWidth = 80
        KBotDataColumn15.ReadOnly = True
        KBotDataColumn15.ShowColumnFilter = True
        KBotDataColumn15.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn15.Width = 90
        KBotDataColumn16.ButtonImage = My.Resources.Resources.Jonas_Rask_Danish_Royalty_Free_Refresh_32
        KBotDataColumn16.ButtonKind = KBot.Controls.KBotButtonKind.Sync
        KBotDataColumn16.ColumnType = KBot.Controls.KBotColumnType.Button
        KBotDataColumn16.GroupHeaderButton = True
        KBotDataColumn16.HeaderText = ""
        KBotDataColumn16.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn16.Key = "sync"
        KBotDataColumn16.MinWidth = 44
        KBotDataColumn16.Width = 44
        grid.Columns.Add(KBotDataColumn1)
        grid.Columns.Add(KBotDataColumn2)
        grid.Columns.Add(KBotDataColumn3)
        grid.Columns.Add(KBotDataColumn4)
        grid.Columns.Add(KBotDataColumn5)
        grid.Columns.Add(KBotDataColumn6)
        grid.Columns.Add(KBotDataColumn7)
        grid.Columns.Add(KBotDataColumn8)
        grid.Columns.Add(KBotDataColumn9)
        grid.Columns.Add(KBotDataColumn10)
        grid.Columns.Add(KBotDataColumn11)
        grid.Columns.Add(KBotDataColumn12)
        grid.Columns.Add(KBotDataColumn13)
        grid.Columns.Add(KBotDataColumn14)
        grid.Columns.Add(KBotDataColumn15)
        grid.Columns.Add(KBotDataColumn16)
        KBotGroupLevel1.CollapsedByDefault = True
        KBotGroupLevel1.MinRowsToCollapse = 2
        KBotGroupLevel1.ColumnKey = "cod"
        KBotGroupLevel1.HeaderBorder = True
        KBotGroupLevel1.HeaderCaptionFormat = "{1}"
        KBotGroupLevel1.ShowHeaderAggregates = True
        KBotGroupLevel1.ShowFooter = False
        KBotGroupLevel1.ShowFooterAggregates = False
        KBotGroupLevel1.SortDirection = KBot.Controls.KBotSortDirection.Ascending
        grid.Groups.Add(KBotGroupLevel1)
        grid.Dock = DockStyle.Fill
        grid.FillColumnKey = "descriere"
        grid.FilterIconSize = New Size(14, 14)
        grid.FrozenColumnCount = 2
        grid.Location = New Point(0, 0)
        grid.Margin = New Padding(0)
        grid.Name = "grid"
        grid.ReadOnlyGrid = True
        grid.RowHeight = 24
        grid.Size = New Size(856, 670)
        grid.TabIndex = 0
        '
        ' lblEmpty
        '
        lblEmpty.Dock = DockStyle.Fill
        lblEmpty.Font = New Font("Segoe UI", 10F)
        lblEmpty.Location = New Point(0, 0)
        lblEmpty.Margin = New Padding(4, 0, 4, 0)
        lblEmpty.Name = "lblEmpty"
        lblEmpty.Size = New Size(856, 670)
        lblEmpty.TabIndex = 1
        lblEmpty.Text = "Versiunile listei angajamentelor active se păstrează după fiecare conectare la FOREXE."
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter
        '
        ' SumarAngajamenteView
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(splitTree)
        Controls.Add(pnlTop)
        Margin = New Padding(4, 5, 4, 5)
        Name = "SumarAngajamenteView"
        Size = New Size(1142, 726)
        pnlTop.ResumeLayout(False)
        splitTree.Panel1.ResumeLayout(False)
        splitTree.Panel2.ResumeLayout(False)
        CType(splitTree, ComponentModel.ISupportInitialize).EndInit()
        splitTree.ResumeLayout(False)
        CType(grid, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As Panel
    Friend WithEvents lblStatus As Label
    Friend WithEvents splitTree As SplitContainer
    Friend WithEvents tree As Global.KBot.Controls.AdvancedTreeControl
    Friend WithEvents grid As Global.KBot.Controls.KBotDataView
    Friend WithEvents lblEmpty As Label
End Class
