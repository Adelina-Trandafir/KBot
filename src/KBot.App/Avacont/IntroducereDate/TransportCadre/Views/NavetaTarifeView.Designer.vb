Imports KBot.Controls

' Slice SC01-07: the published routes and tariffs, by year and month.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaTarifeView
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
        Dim lvlRutaPlecare As KBotGroupLevel = New KBotGroupLevel()
        Dim lvlTarifOras As KBotGroupLevel = New KBotGroupLevel()
        Dim lvlTarifZona As KBotGroupLevel = New KBotGroupLevel()
        Dim colR0 As KBotDataColumn = New KBotDataColumn()
        Dim colR1 As KBotDataColumn = New KBotDataColumn()
        Dim colR2 As KBotDataColumn = New KBotDataColumn()
        Dim colR3 As KBotDataColumn = New KBotDataColumn()
        Dim colT10 As KBotDataColumn = New KBotDataColumn()
        Dim colT11 As KBotDataColumn = New KBotDataColumn()
        Dim colT1 As KBotDataColumn = New KBotDataColumn()
        Dim colT2 As KBotDataColumn = New KBotDataColumn()
        Dim colT3 As KBotDataColumn = New KBotDataColumn()
        Dim colT4 As KBotDataColumn = New KBotDataColumn()
        Dim colT5 As KBotDataColumn = New KBotDataColumn()
        Dim colT6 As KBotDataColumn = New KBotDataColumn()
        Dim colT7 As KBotDataColumn = New KBotDataColumn()
        Dim colT8 As KBotDataColumn = New KBotDataColumn()
        Dim colT9 As KBotDataColumn = New KBotDataColumn()
        splitArbore = New SplitContainer()
        tree = New AdvancedTreeControl()
        splitRute = New SplitContainer()
        gridRute = New KBotDataView()
        gridTarife = New KBotDataView()
        CType(splitArbore, ComponentModel.ISupportInitialize).BeginInit()
        CType(splitRute, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridRute, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridTarife, ComponentModel.ISupportInitialize).BeginInit()
        splitArbore.Panel1.SuspendLayout()
        splitArbore.Panel2.SuspendLayout()
        splitArbore.SuspendLayout()
        splitRute.Panel1.SuspendLayout()
        splitRute.Panel2.SuspendLayout()
        splitRute.SuspendLayout()
        SuspendLayout()
        '
        ' splitArbore
        '
        splitArbore.Dock = DockStyle.Fill
        splitArbore.FixedPanel = FixedPanel.Panel1
        splitArbore.Location = New Point(0, 0)
        splitArbore.Margin = New Padding(0)
        splitArbore.Name = "splitArbore"
        splitArbore.Panel1.Controls.Add(tree)
        splitArbore.Panel2.Controls.Add(splitRute)
        splitArbore.Size = New Size(1000, 540)
        splitArbore.Panel1MinSize = 140
        splitArbore.Panel2MinSize = 360
        splitArbore.SplitterWidth = 6
        splitArbore.SplitterDistance = 210
        splitArbore.TabIndex = 0
        '
        ' tree
        '
        tree.Dock = DockStyle.Fill
        tree.FooterCaptionStandalone = True
        tree.FooterVisible = True
        tree.Location = New Point(0, 0)
        tree.Margin = New Padding(0)
        tree.Name = "tree"
        tree.Size = New Size(210, 540)
        tree.TabIndex = 0
        '
        ' splitRute
        '
        splitRute.Dock = DockStyle.Fill
        splitRute.Location = New Point(0, 0)
        splitRute.Margin = New Padding(0)
        splitRute.Name = "splitRute"
        splitRute.Orientation = Orientation.Horizontal
        splitRute.Panel1.Controls.Add(gridRute)
        splitRute.Panel2.Controls.Add(gridTarife)
        splitRute.Size = New Size(784, 540)
        splitRute.Panel1MinSize = 100
        splitRute.Panel2MinSize = 120
        splitRute.SplitterWidth = 6
        splitRute.SplitterDistance = 210
        splitRute.TabIndex = 0
        '
        ' gridRute
        '
        gridRute.AutoSizeColumnsMode = KBotAutoSizeMode.None
        colR0.AggregateFormatString = Nothing
        colR0.FormatString = Nothing
        colR0.HeaderText = "Plecare"
        colR0.HeaderTextAlign = ContentAlignment.MiddleCenter
        colR0.Key = "plecare"
        colR0.OptionGroup = Nothing
        colR0.ShowColumnFilter = True
        colR0.Width = 140
        gridRute.Columns.Add(colR0)
        colR1.AggregateFormatString = Nothing
        colR1.FormatString = Nothing
        colR1.HeaderText = "Traseu"
        colR1.HeaderTextAlign = ContentAlignment.MiddleCenter
        colR1.Key = "denumire"
        colR1.OptionGroup = Nothing
        colR1.ShowColumnFilter = True
        colR1.Width = 360
        gridRute.Columns.Add(colR1)
        colR2.AggregateFormatString = Nothing
        colR2.FormatString = Nothing
        colR2.HeaderText = "Cod"
        colR2.HeaderTextAlign = ContentAlignment.MiddleCenter
        colR2.Key = "cod"
        colR2.OptionGroup = Nothing
        colR2.ShowColumnFilter = True
        colR2.Width = 90
        gridRute.Columns.Add(colR2)
        colR3.AggregateFormatString = Nothing
        colR3.FormatString = Nothing
        colR3.HeaderText = "Grupa"
        colR3.HeaderTextAlign = ContentAlignment.MiddleCenter
        colR3.Key = "grupa"
        colR3.OptionGroup = Nothing
        colR3.ShowColumnFilter = True
        colR3.Width = 70
        gridRute.Columns.Add(colR3)
        gridRute.ColumnFillMode = KBotFillMode.SpecificColumn
        gridRute.Dock = DockStyle.Fill
        gridRute.EnableGrouping = True
        gridRute.FillColumnKey = "denumire"
        lvlRutaPlecare.CollapsedByDefault = True
        lvlRutaPlecare.ColumnKey = "plecare"
        lvlRutaPlecare.ShowFooter = False
        lvlRutaPlecare.ShowFooterAggregates = False
        gridRute.Groups.Add(lvlRutaPlecare)
        gridRute.Location = New Point(0, 0)
        gridRute.Margin = New Padding(0)
        gridRute.Name = "gridRute"
        gridRute.ReadOnlyGrid = True
        gridRute.RowHeight = 24
        gridRute.Size = New Size(784, 210)
        gridRute.TabIndex = 0
        '
        ' gridTarife
        '
        gridTarife.AutoSizeColumnsMode = KBotAutoSizeMode.None
        colT10.AggregateFormatString = Nothing
        colT10.FormatString = Nothing
        colT10.HeaderText = "Plecare Oraș"
        colT10.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT10.Key = "plecare_oras"
        colT10.OptionGroup = Nothing
        colT10.ShowColumnFilter = True
        colT10.Width = 140
        gridTarife.Columns.Add(colT10)
        colT11.AggregateFormatString = Nothing
        colT11.FormatString = Nothing
        colT11.HeaderText = "Plecare Zonă"
        colT11.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT11.Key = "plecare_zona"
        colT11.OptionGroup = Nothing
        colT11.ShowColumnFilter = True
        colT11.Width = 150
        gridTarife.Columns.Add(colT11)
        colT1.AggregateFormatString = Nothing
        colT1.FormatString = Nothing
        colT1.HeaderText = "Plecare"
        colT1.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT1.Key = "plecare"
        colT1.OptionGroup = Nothing
        colT1.ShowColumnFilter = True
        colT1.Width = 190
        gridTarife.Columns.Add(colT1)
        colT2.AggregateFormatString = Nothing
        colT2.FormatString = Nothing
        colT2.HeaderText = "Sosire"
        colT2.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT2.Key = "sosire"
        colT2.OptionGroup = Nothing
        colT2.ShowColumnFilter = True
        colT2.Width = 190
        gridTarife.Columns.Add(colT2)
        colT3.AggregateFormatString = Nothing
        colT3.ValueType = KBotValueType.Number
        colT3.TextAlign = ContentAlignment.MiddleRight
        colT3.FormatString = "N2"
        colT3.HeaderText = "Bilet"
        colT3.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT3.Key = "bilet"
        colT3.OptionGroup = Nothing
        colT3.Width = 60
        gridTarife.Columns.Add(colT3)
        colT4.AggregateFormatString = Nothing
        colT4.ValueType = KBotValueType.Number
        colT4.TextAlign = ContentAlignment.MiddleRight
        colT4.FormatString = "N2"
        colT4.HeaderGroup = "Lunar"
        colT4.HeaderText = "L–V"
        colT4.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT4.Key = "lunar-L-V"
        colT4.OptionGroup = Nothing
        colT4.Width = 66
        gridTarife.Columns.Add(colT4)
        colT5.AggregateFormatString = Nothing
        colT5.ValueType = KBotValueType.Number
        colT5.TextAlign = ContentAlignment.MiddleRight
        colT5.FormatString = "N2"
        colT5.HeaderGroup = "Lunar"
        colT5.HeaderText = "L–S"
        colT5.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT5.Key = "lunar-L-S"
        colT5.OptionGroup = Nothing
        colT5.Width = 66
        gridTarife.Columns.Add(colT5)
        colT6.AggregateFormatString = Nothing
        colT6.ValueType = KBotValueType.Number
        colT6.TextAlign = ContentAlignment.MiddleRight
        colT6.FormatString = "N2"
        colT6.HeaderGroup = "Lunar"
        colT6.HeaderText = "L–D"
        colT6.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT6.Key = "lunar-L-D"
        colT6.OptionGroup = Nothing
        colT6.Width = 66
        gridTarife.Columns.Add(colT6)
        colT7.AggregateFormatString = Nothing
        colT7.ValueType = KBotValueType.Number
        colT7.TextAlign = ContentAlignment.MiddleRight
        colT7.FormatString = "N2"
        colT7.HeaderGroup = "Săptămânal"
        colT7.HeaderText = "L–V"
        colT7.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT7.Key = "saptamanal-L-V"
        colT7.OptionGroup = Nothing
        colT7.Width = 66
        gridTarife.Columns.Add(colT7)
        colT8.AggregateFormatString = Nothing
        colT8.ValueType = KBotValueType.Number
        colT8.TextAlign = ContentAlignment.MiddleRight
        colT8.FormatString = "N2"
        colT8.HeaderGroup = "Săptămânal"
        colT8.HeaderText = "L–S"
        colT8.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT8.Key = "saptamanal-L-S"
        colT8.OptionGroup = Nothing
        colT8.Width = 66
        gridTarife.Columns.Add(colT8)
        colT9.AggregateFormatString = Nothing
        colT9.ValueType = KBotValueType.Number
        colT9.TextAlign = ContentAlignment.MiddleRight
        colT9.FormatString = "N2"
        colT9.HeaderGroup = "Săptămânal"
        colT9.HeaderText = "L–D"
        colT9.HeaderTextAlign = ContentAlignment.MiddleCenter
        colT9.Key = "saptamanal-L-D"
        colT9.OptionGroup = Nothing
        colT9.Width = 66
        gridTarife.Columns.Add(colT9)
        gridTarife.Dock = DockStyle.Fill
        gridTarife.EnableGrouping = True
        lvlTarifOras.CollapsedByDefault = True
        lvlTarifOras.ColumnKey = "plecare_oras"
        lvlTarifOras.ShowFooter = False
        lvlTarifOras.ShowFooterAggregates = False
        gridTarife.Groups.Add(lvlTarifOras)
        lvlTarifZona.CollapsedByDefault = True
        lvlTarifZona.ColumnKey = "plecare_zona"
        lvlTarifZona.ShowFooter = False
        lvlTarifZona.ShowFooterAggregates = False
        gridTarife.Groups.Add(lvlTarifZona)
        gridTarife.Location = New Point(0, 0)
        gridTarife.Margin = New Padding(0)
        gridTarife.Name = "gridTarife"
        gridTarife.ReadOnlyGrid = True
        gridTarife.RowHeight = 24
        gridTarife.Size = New Size(784, 324)
        gridTarife.TabIndex = 0
        '
        ' NavetaTarifeView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(splitArbore)
        Margin = New Padding(0)
        Name = "NavetaTarifeView"
        Size = New Size(1000, 540)
        CType(gridRute, ComponentModel.ISupportInitialize).EndInit()
        CType(gridTarife, ComponentModel.ISupportInitialize).EndInit()
        splitArbore.Panel1.ResumeLayout(False)
        splitArbore.Panel2.ResumeLayout(False)
        CType(splitArbore, ComponentModel.ISupportInitialize).EndInit()
        splitArbore.ResumeLayout(False)
        splitRute.Panel1.ResumeLayout(False)
        splitRute.Panel2.ResumeLayout(False)
        CType(splitRute, ComponentModel.ISupportInitialize).EndInit()
        splitRute.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents splitArbore As SplitContainer
    Friend WithEvents tree As AdvancedTreeControl
    Friend WithEvents splitRute As SplitContainer
    Friend WithEvents gridRute As KBotDataView
    Friend WithEvents gridTarife As KBotDataView
End Class
