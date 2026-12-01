<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AvcRowsForm
    Inherits KBot.Theming.KBotThemedForm

    ' Every control is declared HERE so the form renders in the VS designer (docs/kbot-forms-ui-convention.md).
    ' Pixel values are logical, saved at 96 dpi.
    Private components As System.ComponentModel.IContainer

    Friend WithEvents tlpRoot As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents dgvConstatari As KBot.Controls.KBotDataView
    Friend WithEvents tlpTabel As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents lblTabel As System.Windows.Forms.Label
    Friend WithEvents cboTabel As KBot.Controls.KBotComboBox
    Friend WithEvents lblRanduri As System.Windows.Forms.Label
    Friend WithEvents dgvRanduri As KBot.Controls.KBotDataView
    Friend WithEvents tlpButoane As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents btnInchide As System.Windows.Forms.Button
    Friend WithEvents lblStare As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        Dim colSev As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colPas As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colMesaj As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colRanduri As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        tlpRoot = New Global.KBot.Controls.KBotTableLayoutPanel()
        dgvConstatari = New KBot.Controls.KBotDataView()
        tlpTabel = New Global.KBot.Controls.KBotTableLayoutPanel()
        lblTabel = New System.Windows.Forms.Label()
        cboTabel = New KBot.Controls.KBotComboBox()
        lblRanduri = New System.Windows.Forms.Label()
        dgvRanduri = New KBot.Controls.KBotDataView()
        tlpButoane = New Global.KBot.Controls.KBotTableLayoutPanel()
        btnInchide = New System.Windows.Forms.Button()
        lblStare = New System.Windows.Forms.Label()
        CType(dgvConstatari, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvRanduri, System.ComponentModel.ISupportInitialize).BeginInit()
        tlpRoot.SuspendLayout()
        tlpTabel.SuspendLayout()
        tlpButoane.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 1
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpRoot.Controls.Add(dgvConstatari, 0, 0)
        tlpRoot.Controls.Add(tlpTabel, 0, 1)
        tlpRoot.Controls.Add(dgvRanduri, 0, 2)
        tlpRoot.Controls.Add(tlpButoane, 0, 3)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(8)
        tlpRoot.RowCount = 4
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 40.0F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 60.0F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        tlpRoot.TabIndex = 0
        '
        ' dgvConstatari
        '
        dgvConstatari.AutoSizeColumnsMode = KBot.Controls.KBotAutoSizeMode.None
        dgvConstatari.BackColor = SystemColors.Window
        colSev.HeaderText = "Tip"
        colSev.Key = "sev"
        colSev.ReadOnly = True
        colSev.ShowColumnFilter = True
        colSev.TextAlign = ContentAlignment.MiddleCenter
        colSev.Width = 64
        colPas.HeaderText = "Pas"
        colPas.Key = "pas"
        colPas.ReadOnly = True
        colPas.ShowColumnFilter = True
        colPas.Width = 240
        colMesaj.HeaderText = "Constatare"
        colMesaj.Key = "mesaj"
        colMesaj.ReadOnly = True
        colMesaj.Width = 400
        colRanduri.HeaderText = "Rânduri"
        colRanduri.Key = "randuri"
        colRanduri.ReadOnly = True
        colRanduri.TextAlign = ContentAlignment.MiddleRight
        colRanduri.ValueType = KBot.Controls.KBotValueType.Number
        colRanduri.Width = 80
        dgvConstatari.Columns.Add(colSev)
        dgvConstatari.Columns.Add(colPas)
        dgvConstatari.Columns.Add(colMesaj)
        dgvConstatari.Columns.Add(colRanduri)
        dgvConstatari.ColumnFillMode = KBot.Controls.KBotFillMode.SpecificColumn
        dgvConstatari.FillColumnKey = "mesaj"
        dgvConstatari.Dock = DockStyle.Fill
        dgvConstatari.Name = "dgvConstatari"
        dgvConstatari.ReadOnlyGrid = True
        dgvConstatari.RowHeight = 24
        dgvConstatari.TabIndex = 0
        '
        ' tlpTabel
        '
        tlpTabel.ColumnCount = 3
        tlpTabel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100.0F))
        tlpTabel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 320.0F))
        tlpTabel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpTabel.Controls.Add(lblTabel, 0, 0)
        tlpTabel.Controls.Add(cboTabel, 1, 0)
        tlpTabel.Controls.Add(lblRanduri, 2, 0)
        tlpTabel.Dock = DockStyle.Fill
        tlpTabel.Name = "tlpTabel"
        tlpTabel.RowCount = 1
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpTabel.TabIndex = 1
        '
        ' lblTabel
        '
        lblTabel.Dock = DockStyle.Fill
        lblTabel.Name = "lblTabel"
        lblTabel.TabIndex = 0
        lblTabel.Text = "Tabel Access"
        lblTabel.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cboTabel
        '
        cboTabel.Dock = DockStyle.Fill
        cboTabel.Margin = New Padding(3, 6, 3, 6)
        cboTabel.Name = "cboTabel"
        cboTabel.TabIndex = 1
        '
        ' lblRanduri
        '
        lblRanduri.Dock = DockStyle.Fill
        lblRanduri.Name = "lblRanduri"
        lblRanduri.TabIndex = 2
        lblRanduri.TextAlign = ContentAlignment.MiddleLeft
        '
        ' dgvRanduri
        '
        dgvRanduri.BackColor = SystemColors.Window
        dgvRanduri.Dock = DockStyle.Fill
        dgvRanduri.FrozenColumnCount = 1
        dgvRanduri.Name = "dgvRanduri"
        dgvRanduri.ReadOnlyGrid = True
        dgvRanduri.RowHeight = 24
        dgvRanduri.ShrinkColumnsToFit = False
        dgvRanduri.TabIndex = 2
        '
        ' tlpButoane
        '
        tlpButoane.ColumnCount = 2
        tlpButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110.0F))
        tlpButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpButoane.Controls.Add(btnInchide, 0, 0)
        tlpButoane.Controls.Add(lblStare, 1, 0)
        tlpButoane.Dock = DockStyle.Fill
        tlpButoane.Name = "tlpButoane"
        tlpButoane.RowCount = 1
        tlpButoane.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpButoane.TabIndex = 3
        '
        ' btnInchide
        '
        btnInchide.DialogResult = DialogResult.Cancel
        btnInchide.Dock = DockStyle.Fill
        btnInchide.Name = "btnInchide"
        btnInchide.TabIndex = 0
        btnInchide.Text = "Închide"
        btnInchide.UseVisualStyleBackColor = True
        '
        ' lblStare
        '
        lblStare.Dock = DockStyle.Fill
        lblStare.Name = "lblStare"
        lblStare.TabIndex = 1
        lblStare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' AvcRowsForm
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnInchide
        ClientSize = New Size(1200, 780)
        Controls.Add(tlpRoot)
        MinimizeBox = False
        MinimumSize = New Size(900, 600)
        Name = "AvcRowsForm"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "AVC.Migrator — rânduri cu probleme"
        CType(dgvConstatari, System.ComponentModel.ISupportInitialize).EndInit()
        CType(dgvRanduri, System.ComponentModel.ISupportInitialize).EndInit()
        tlpRoot.ResumeLayout(False)
        tlpTabel.ResumeLayout(False)
        tlpButoane.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

End Class
