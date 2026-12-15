<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DpiReportForm
    Inherits KBot.Theming.KBotThemedForm

    ' The window of the DPI report (slice 0066-04): a row of buttons (run the probes, delete the
    ' report, reload it, open its folder, close), the report text under it and the path of the
    ' file at the bottom. Authored at 96 dpi. Controls declared here (house rule).

    Friend tlyRoot As Global.KBot.Controls.KBotTableLayoutPanel
    Friend tlyButtons As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents btnRun As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnReload As System.Windows.Forms.Button
    Friend WithEvents btnOpenFolder As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend txtReport As System.Windows.Forms.TextBox
    Friend lblInfo As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.tlyRoot = New Global.KBot.Controls.KBotTableLayoutPanel()
        Me.tlyButtons = New Global.KBot.Controls.KBotTableLayoutPanel()
        Me.btnRun = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnReload = New System.Windows.Forms.Button()
        Me.btnOpenFolder = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.txtReport = New System.Windows.Forms.TextBox()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.tlyRoot.SuspendLayout()
        Me.tlyButtons.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlyRoot
        '
        Me.tlyRoot.ColumnCount = 1
        Me.tlyRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
        Me.tlyRoot.Controls.Add(Me.tlyButtons, 0, 0)
        Me.tlyRoot.Controls.Add(Me.txtReport, 0, 1)
        Me.tlyRoot.Controls.Add(Me.lblInfo, 0, 2)
        Me.tlyRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlyRoot.Name = "tlyRoot"
        Me.tlyRoot.Padding = New System.Windows.Forms.Padding(10)
        Me.tlyRoot.RowCount = 3
        Me.tlyRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46.0F))
        Me.tlyRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
        Me.tlyRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28.0F))
        Me.tlyRoot.TabIndex = 0
        '
        'tlyButtons
        '
        Me.tlyButtons.ColumnCount = 6
        Me.tlyButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240.0F))
        Me.tlyButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170.0F))
        Me.tlyButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130.0F))
        Me.tlyButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170.0F))
        Me.tlyButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
        Me.tlyButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110.0F))
        Me.tlyButtons.Controls.Add(Me.btnRun, 0, 0)
        Me.tlyButtons.Controls.Add(Me.btnDelete, 1, 0)
        Me.tlyButtons.Controls.Add(Me.btnReload, 2, 0)
        Me.tlyButtons.Controls.Add(Me.btnOpenFolder, 3, 0)
        Me.tlyButtons.Controls.Add(Me.btnClose, 5, 0)
        Me.tlyButtons.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlyButtons.Margin = New System.Windows.Forms.Padding(0)
        Me.tlyButtons.Name = "tlyButtons"
        Me.tlyButtons.RowCount = 1
        Me.tlyButtons.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
        Me.tlyButtons.TabIndex = 0
        '
        'btnRun
        '
        Me.btnRun.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnRun.Margin = New System.Windows.Forms.Padding(0, 0, 8, 6)
        Me.btnRun.Name = "btnRun"
        Me.btnRun.TabIndex = 0
        Me.btnRun.Text = "Rulează măsurătorile (96/120/144)"
        Me.btnRun.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(0, 0, 8, 6)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.TabIndex = 1
        Me.btnDelete.Text = "Șterge raportul"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnReload
        '
        Me.btnReload.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnReload.Margin = New System.Windows.Forms.Padding(0, 0, 8, 6)
        Me.btnReload.Name = "btnReload"
        Me.btnReload.TabIndex = 2
        Me.btnReload.Text = "Reîncarcă"
        Me.btnReload.UseVisualStyleBackColor = True
        '
        'btnOpenFolder
        '
        Me.btnOpenFolder.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnOpenFolder.Margin = New System.Windows.Forms.Padding(0, 0, 8, 6)
        Me.btnOpenFolder.Name = "btnOpenFolder"
        Me.btnOpenFolder.TabIndex = 3
        Me.btnOpenFolder.Text = "Deschide folderul"
        Me.btnOpenFolder.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnClose.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnClose.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.TabIndex = 4
        Me.btnClose.Text = "Închide"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'txtReport
        '
        Me.txtReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtReport.Font = New System.Drawing.Font("Consolas", 9.0F)
        Me.txtReport.Margin = New System.Windows.Forms.Padding(0)
        Me.txtReport.Multiline = True
        Me.txtReport.Name = "txtReport"
        Me.txtReport.ReadOnly = True
        Me.txtReport.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtReport.TabIndex = 1
        Me.txtReport.WordWrap = False
        '
        'lblInfo
        '
        Me.lblInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblInfo.Margin = New System.Windows.Forms.Padding(0)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.TabIndex = 2
        Me.lblInfo.Text = "-"
        Me.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'DpiReportForm
        '
        Me.AcceptButton = Me.btnClose
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1100, 720)
        Me.Controls.Add(Me.tlyRoot)
        Me.MinimizeBox = False
        Me.Name = "DpiReportForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Raport DPI (0066-04)"
        Me.tlyButtons.ResumeLayout(False)
        Me.tlyRoot.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

End Class
