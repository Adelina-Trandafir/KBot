<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AvcEfDetailsForm
    Inherits KBot.Theming.KBotThemedForm

    ' Every control is declared HERE so the form renders in the VS designer (docs/kbot-forms-ui-convention.md).
    ' Pixel values are logical, saved at 96 dpi.
    Private components As System.ComponentModel.IContainer

    Friend WithEvents tlpRoot As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents dgvTabele As KBot.Controls.KBotDataView
    Friend WithEvents lblTabel As System.Windows.Forms.Label
    Friend WithEvents dgvRanduri As KBot.Controls.KBotDataView
    Friend WithEvents tlpButoane As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents btnInchide As System.Windows.Forms.Button
    Friend WithEvents lblStare As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        Dim colTabel As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colTinta As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colCitite As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colAduc As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colExista As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colLasate As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colBlocate As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colBaza As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        tlpRoot = New Global.KBot.Controls.KBotTableLayoutPanel()
        dgvTabele = New KBot.Controls.KBotDataView()
        lblTabel = New System.Windows.Forms.Label()
        dgvRanduri = New KBot.Controls.KBotDataView()
        tlpButoane = New Global.KBot.Controls.KBotTableLayoutPanel()
        btnInchide = New System.Windows.Forms.Button()
        lblStare = New System.Windows.Forms.Label()
        CType(dgvTabele, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvRanduri, System.ComponentModel.ISupportInitialize).BeginInit()
        tlpRoot.SuspendLayout()
        tlpButoane.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 1
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpRoot.Controls.Add(dgvTabele, 0, 0)
        tlpRoot.Controls.Add(lblTabel, 0, 1)
        tlpRoot.Controls.Add(dgvRanduri, 0, 2)
        tlpRoot.Controls.Add(tlpButoane, 0, 3)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(8)
        tlpRoot.RowCount = 4
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 32.0F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        tlpRoot.TabIndex = 0
        '
        ' dgvTabele
        '
        dgvTabele.AutoSizeColumnsMode = KBot.Controls.KBotAutoSizeMode.None
        dgvTabele.BackColor = SystemColors.Window
        colTabel.HeaderText = "Tabel Access"
        colTabel.Key = "tabel"
        colTabel.ReadOnly = True
        colTabel.ShowColumnFilter = True
        colTabel.Width = 150
        colTinta.HeaderText = "Tabel MariaDB"
        colTinta.Key = "tinta"
        colTinta.ReadOnly = True
        colTinta.ShowColumnFilter = True
        colTinta.Width = 220
        colCitite.HeaderText = "Citite"
        colCitite.Key = "citite"
        colCitite.ReadOnly = True
        colCitite.TextAlign = ContentAlignment.MiddleRight
        colCitite.ValueType = KBot.Controls.KBotValueType.Number
        colCitite.Width = 90
        colAduc.HeaderText = "Se aduc"
        colAduc.Key = "aduc"
        colAduc.ReadOnly = True
        colAduc.TextAlign = ContentAlignment.MiddleRight
        colAduc.ValueType = KBot.Controls.KBotValueType.Number
        colAduc.Width = 100
        colExista.HeaderText = "Există deja"
        colExista.Key = "exista"
        colExista.ReadOnly = True
        colExista.TextAlign = ContentAlignment.MiddleRight
        colExista.ValueType = KBot.Controls.KBotValueType.Number
        colExista.Width = 110
        colLasate.HeaderText = "Lăsate deoparte"
        colLasate.Key = "lasate"
        colLasate.ReadOnly = True
        colLasate.TextAlign = ContentAlignment.MiddleRight
        colLasate.ValueType = KBot.Controls.KBotValueType.Number
        colLasate.Width = 140
        colBlocate.HeaderText = "Blocate"
        colBlocate.Key = "blocate"
        colBlocate.ReadOnly = True
        colBlocate.TextAlign = ContentAlignment.MiddleRight
        colBlocate.ValueType = KBot.Controls.KBotValueType.Number
        colBlocate.Width = 90
        colBaza.HeaderText = "Acum în MariaDB"
        colBaza.Key = "baza"
        colBaza.ReadOnly = True
        colBaza.TextAlign = ContentAlignment.MiddleRight
        colBaza.ValueType = KBot.Controls.KBotValueType.Number
        colBaza.Width = 150
        dgvTabele.Columns.Add(colTabel)
        dgvTabele.Columns.Add(colTinta)
        dgvTabele.Columns.Add(colCitite)
        dgvTabele.Columns.Add(colAduc)
        dgvTabele.Columns.Add(colExista)
        dgvTabele.Columns.Add(colLasate)
        dgvTabele.Columns.Add(colBlocate)
        dgvTabele.Columns.Add(colBaza)
        dgvTabele.ColumnFillMode = KBot.Controls.KBotFillMode.SpecificColumn
        dgvTabele.FillColumnKey = "tinta"
        dgvTabele.Dock = DockStyle.Fill
        dgvTabele.Name = "dgvTabele"
        dgvTabele.ReadOnlyGrid = True
        dgvTabele.RowHeight = 24
        dgvTabele.TabIndex = 0
        '
        ' lblTabel
        '
        lblTabel.Dock = DockStyle.Fill
        lblTabel.Name = "lblTabel"
        lblTabel.TabIndex = 1
        lblTabel.TextAlign = ContentAlignment.MiddleLeft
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
        ' AvcEfDetailsForm
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnInchide
        ClientSize = New Size(1200, 780)
        Controls.Add(tlpRoot)
        MinimizeBox = False
        MinimumSize = New Size(900, 600)
        Name = "AvcEfDetailsForm"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "AVC.Migrator — detalii E-Factura"
        CType(dgvTabele, System.ComponentModel.ISupportInitialize).EndInit()
        CType(dgvRanduri, System.ComponentModel.ISupportInitialize).EndInit()
        tlpRoot.ResumeLayout(False)
        tlpButoane.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

End Class
