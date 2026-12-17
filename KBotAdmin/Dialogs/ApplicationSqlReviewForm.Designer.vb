Option Strict On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ApplicationSqlReviewForm
    Inherits Global.KBot.Theming.KBotThemedForm

    <Global.System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        p_layout = New KBotTableLayoutPanel()
        p_info = New Label()
        p_split = New SplitContainer()
        p_beforePane = New Panel()
        p_afterPane = New Panel()
        p_beforeTitle = New Label()
        p_afterTitle = New Label()
        p_beforeBox = New KBotSqlBox()
        p_afterBox = New KBotSqlBox()
        p_buttons = New FlowLayoutPanel()
        p_accept = New KBotButton()
        p_cancel = New KBotButton()
        dgvMarkers = New KBotDataView()
        Dim colMarker As KBotDataColumn = New KBotDataColumn()
        Dim colValue As KBotDataColumn = New KBotDataColumn()
        Dim colMeaning As KBotDataColumn = New KBotDataColumn()
        CType(dgvMarkers, ComponentModel.ISupportInitialize).BeginInit()
        CType(p_split, ComponentModel.ISupportInitialize).BeginInit()
        p_split.Panel1.SuspendLayout()
        p_split.Panel2.SuspendLayout()
        p_split.SuspendLayout()
        p_layout.SuspendLayout()
        SuspendLayout()
        '
        ' p_layout
        '
        p_layout.AutoFitToTheme = False
        p_layout.ColumnCount = 1
        p_layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        p_layout.Controls.Add(p_info, 0, 0)
        p_layout.Controls.Add(p_split, 0, 1)
        p_layout.Controls.Add(p_buttons, 0, 2)
        p_layout.Dock = DockStyle.Fill
        p_layout.Padding = New Padding(10)
        p_layout.RowCount = 3
        p_layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 48F))
        p_layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        p_layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        '
        ' p_info
        '
        p_info.Dock = DockStyle.Fill
        p_info.TextAlign = ContentAlignment.MiddleLeft
        '
        ' p_split
        '
        p_split.Dock = DockStyle.Fill
        p_split.Margin = New Padding(0)
        p_split.Panel1.Controls.Add(p_beforePane)
        p_split.Panel2.Controls.Add(p_afterPane)
        p_split.Size = New Size(976, 420)
        p_split.SplitterDistance = 486
        '
        ' p_beforePane
        '
        p_beforePane.Controls.Add(p_beforeBox)
        p_beforePane.Controls.Add(dgvMarkers)
        p_beforePane.Controls.Add(p_beforeTitle)
        p_beforePane.Dock = DockStyle.Fill
        '
        ' p_afterPane
        '
        p_afterPane.Controls.Add(p_afterBox)
        p_afterPane.Controls.Add(p_afterTitle)
        p_afterPane.Dock = DockStyle.Fill
        '
        ' p_beforeTitle
        '
        p_beforeTitle.Dock = DockStyle.Top
        p_beforeTitle.Height = 27
        p_beforeTitle.Text = "Sursa actuală"
        p_beforeTitle.TextAlign = ContentAlignment.MiddleLeft
        '
        ' p_afterTitle
        '
        p_afterTitle.Dock = DockStyle.Top
        p_afterTitle.Height = 27
        p_afterTitle.Text = "Sursa propusă"
        p_afterTitle.TextAlign = ContentAlignment.MiddleLeft
        '
        ' p_beforeBox
        '
        p_beforeBox.Dock = DockStyle.Fill
        p_beforeBox.ReadOnly = True
        p_beforeBox.WordWrap = False
        '
        ' colMarker / colValue / colMeaning: the table of the {{markers}} (trial window only, slice ME23-16)
        '
        colMarker.HeaderText = "Parametru"
        colMarker.HeaderTextAlign = ContentAlignment.MiddleCenter
        colMarker.Key = "marker"
        colMarker.ReadOnly = True
        colMarker.AllowSort = False
        colMarker.AllowFiltering = False
        colMarker.AllowGrouping = False
        colMarker.MinWidth = 110
        colMarker.WidthPercent = 20D
        colMarker.WrapText = True
        colValue.HeaderText = "Se înlocuiește cu"
        colValue.HeaderTextAlign = ContentAlignment.MiddleCenter
        colValue.Key = "value"
        colValue.ColumnType = KBotColumnType.Combo
        colValue.AllowSort = False
        colValue.AllowFiltering = False
        colValue.AllowGrouping = False
        colValue.ComboDropDownWidth = 760
        colValue.MinWidth = 160
        colValue.WidthPercent = 34D
        colMeaning.HeaderText = "Ce este"
        colMeaning.HeaderTextAlign = ContentAlignment.MiddleCenter
        colMeaning.Key = "meaning"
        colMeaning.ReadOnly = True
        colMeaning.AllowSort = False
        colMeaning.AllowFiltering = False
        colMeaning.AllowGrouping = False
        colMeaning.MinWidth = 40
        colMeaning.Width = 40
        colMeaning.WrapText = True
        '
        ' dgvMarkers
        '
        dgvMarkers.ColumnFillMode = KBotFillMode.LastColumn
        dgvMarkers.Columns.Add(colMarker)
        dgvMarkers.Columns.Add(colValue)
        dgvMarkers.Columns.Add(colMeaning)
        dgvMarkers.Dock = DockStyle.Fill
        dgvMarkers.Font = New Font("Segoe UI", 11F)
        dgvMarkers.Name = "dgvMarkers"
        dgvMarkers.RowHeight = 52
        dgvMarkers.TabIndex = 0
        dgvMarkers.Visible = False
        '
        ' p_afterBox
        '
        p_afterBox.Dock = DockStyle.Fill
        p_afterBox.ReadOnly = True
        p_afterBox.WordWrap = False
        '
        ' p_buttons
        '
        p_buttons.Controls.Add(p_cancel)
        p_buttons.Controls.Add(p_accept)
        p_buttons.Dock = DockStyle.Fill
        p_buttons.FlowDirection = FlowDirection.RightToLeft
        p_buttons.Margin = New Padding(0)
        '
        ' p_accept
        '
        p_accept.DialogResult = DialogResult.OK
        p_accept.Margin = New Padding(4, 6, 4, 0)
        p_accept.Primary = True
        p_accept.Size = New Size(144, 34)
        p_accept.Text = "Aplică local"
        '
        ' p_cancel
        '
        p_cancel.DialogResult = DialogResult.Cancel
        p_cancel.Margin = New Padding(4, 6, 0, 0)
        p_cancel.Size = New Size(100, 34)
        p_cancel.Text = "Renunță"
        '
        ' ApplicationSqlReviewForm
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = p_cancel
        ClientSize = New Size(996, 530)
        Controls.Add(p_layout)
        MinimumSize = New Size(580, 350)
        Name = "ApplicationSqlReviewForm"
        StartPosition = FormStartPosition.CenterParent
        CType(dgvMarkers, ComponentModel.ISupportInitialize).EndInit()
        p_split.Panel1.ResumeLayout(False)
        p_split.Panel2.ResumeLayout(False)
        CType(p_split, ComponentModel.ISupportInitialize).EndInit()
        p_split.ResumeLayout(False)
        p_layout.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Private p_layout As KBotTableLayoutPanel
    Private p_info As Label
    Private p_split As SplitContainer
    Private p_beforePane As Panel
    Private p_afterPane As Panel
    Private p_beforeTitle As Label
    Private p_afterTitle As Label
    Private p_beforeBox As KBotSqlBox
    Private p_afterBox As KBotSqlBox
    Private p_buttons As FlowLayoutPanel
    Private p_accept As KBotButton
    Private p_cancel As KBotButton
    Friend WithEvents dgvMarkers As KBotDataView
End Class
