Imports KBot.Controls

' Slice SC01-12: the working days of the year, grouped by month, one row per holiday.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaZileView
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
        Dim colZ0 As KBotDataColumn = New KBotDataColumn()
        Dim colZ1 As KBotDataColumn = New KBotDataColumn()
        Dim colZ2 As KBotDataColumn = New KBotDataColumn()
        Dim colZ3 As KBotDataColumn = New KBotDataColumn()
        Dim colZ4 As KBotDataColumn = New KBotDataColumn()
        Dim colZ5 As KBotDataColumn = New KBotDataColumn()
        Dim colZ6 As KBotDataColumn = New KBotDataColumn()
        Dim colZ7 As KBotDataColumn = New KBotDataColumn()
        Dim colZ8 As KBotDataColumn = New KBotDataColumn()
        Dim lvlLuna As KBotGroupLevel = New KBotGroupLevel()
        gridZile = New KBotDataView()
        CType(gridZile, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' gridZile
        '
        gridZile.AutoSizeColumnsMode = KBotAutoSizeMode.None
        colZ0.AggregateFormatString = Nothing
        colZ0.ValueType = KBotValueType.Number
        colZ0.TextAlign = ContentAlignment.MiddleRight
        colZ0.Visible = KBotColumnVisibility.Hidden
        colZ0.FormatString = Nothing
        colZ0.HeaderText = "Nr."
        colZ0.HeaderTextAlign = ContentAlignment.MiddleCenter
        colZ0.Key = "nr"
        colZ0.OptionGroup = Nothing
        colZ0.Width = 40
        gridZile.Columns.Add(colZ0)
        colZ1.AggregateFormatString = Nothing
        colZ1.FormatString = Nothing
        colZ1.HeaderText = "Luna"
        colZ1.HeaderTextAlign = ContentAlignment.MiddleCenter
        colZ1.Key = "luna"
        colZ1.OptionGroup = Nothing
        colZ1.Width = 120
        gridZile.Columns.Add(colZ1)
        colZ2.AggregateFormatString = Nothing
        colZ2.ValueType = KBotValueType.Number
        colZ2.TextAlign = ContentAlignment.MiddleRight
        colZ2.Aggregate = KBotAggregate.Sum
        colZ2.FormatString = Nothing
        colZ2.HeaderText = "Zile calendaristice"
        colZ2.HeaderTextAlign = ContentAlignment.MiddleCenter
        colZ2.Key = "calendar"
        colZ2.OptionGroup = Nothing
        colZ2.Width = 130
        gridZile.Columns.Add(colZ2)
        colZ3.AggregateFormatString = Nothing
        colZ3.ValueType = KBotValueType.Number
        colZ3.TextAlign = ContentAlignment.MiddleRight
        colZ3.Aggregate = KBotAggregate.Sum
        colZ3.FormatString = Nothing
        colZ3.HeaderText = "Sâmbete și duminici"
        colZ3.HeaderTextAlign = ContentAlignment.MiddleCenter
        colZ3.Key = "weekend"
        colZ3.OptionGroup = Nothing
        colZ3.Width = 140
        gridZile.Columns.Add(colZ3)
        colZ4.AggregateFormatString = Nothing
        colZ4.ValueType = KBotValueType.Number
        colZ4.TextAlign = ContentAlignment.MiddleRight
        colZ4.Aggregate = KBotAggregate.Sum
        colZ4.FormatString = Nothing
        colZ4.HeaderText = "Sărbători în zile lucrătoare"
        colZ4.HeaderTextAlign = ContentAlignment.MiddleCenter
        colZ4.Key = "sarbatori"
        colZ4.OptionGroup = Nothing
        colZ4.Width = 190
        gridZile.Columns.Add(colZ4)
        colZ5.AggregateFormatString = Nothing
        colZ5.ValueType = KBotValueType.Number
        colZ5.TextAlign = ContentAlignment.MiddleRight
        colZ5.Aggregate = KBotAggregate.Sum
        colZ5.FormatString = Nothing
        colZ5.HeaderText = "Zile lucrătoare"
        colZ5.HeaderTextAlign = ContentAlignment.MiddleCenter
        colZ5.Key = "lucratoare"
        colZ5.OptionGroup = Nothing
        colZ5.Width = 120
        gridZile.Columns.Add(colZ5)
        colZ6.AggregateFormatString = Nothing
        colZ6.FormatString = Nothing
        colZ6.HeaderText = "Data"
        colZ6.HeaderTextAlign = ContentAlignment.MiddleCenter
        colZ6.Key = "data"
        colZ6.OptionGroup = Nothing
        colZ6.Width = 100
        gridZile.Columns.Add(colZ6)
        colZ7.AggregateFormatString = Nothing
        colZ7.FormatString = Nothing
        colZ7.HeaderText = "Ziua"
        colZ7.HeaderTextAlign = ContentAlignment.MiddleCenter
        colZ7.Key = "ziua"
        colZ7.OptionGroup = Nothing
        colZ7.Width = 100
        gridZile.Columns.Add(colZ7)
        colZ8.AggregateFormatString = Nothing
        colZ8.FormatString = Nothing
        colZ8.HeaderText = "Zi liberă"
        colZ8.HeaderTextAlign = ContentAlignment.MiddleCenter
        colZ8.Key = "denumire"
        colZ8.OptionGroup = Nothing
        colZ8.Width = 420
        gridZile.Columns.Add(colZ8)
        gridZile.Dock = DockStyle.Fill
        gridZile.FooterVisible = True
        lvlLuna.ColumnKey = "nr"
        lvlLuna.HeaderCaptionFormat = "{1}"
        lvlLuna.ShowFooter = False
        lvlLuna.ShowFooterAggregates = False
        lvlLuna.ShowHeaderAggregates = True
        gridZile.Groups.Add(lvlLuna)
        gridZile.Location = New Point(0, 0)
        gridZile.Margin = New Padding(0)
        gridZile.Name = "gridZile"
        gridZile.ReadOnlyGrid = True
        gridZile.RowHeight = 24
        gridZile.Size = New Size(1000, 540)
        gridZile.TabIndex = 0
        '
        ' NavetaZileView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(gridZile)
        Margin = New Padding(0)
        Name = "NavetaZileView"
        Size = New Size(1000, 540)
        CType(gridZile, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents gridZile As KBotDataView
End Class
