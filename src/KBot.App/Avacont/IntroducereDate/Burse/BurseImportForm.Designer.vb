Imports KBot.Controls

' The «Import burse din Excel» window (slice AV20-08; plan docs/PLANS/PLAN_AV_BURSE.md §8): the month, the file, and the sheets of the file (one sheet = one bank) with
' the choice of the ones to take and the «Conventie» flag of each. All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BurseImportForm
    Inherits Global.KBot.Theming.KBotThemedForm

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
        tips = New KBotToolTip(components)
        dlgFisier = New OpenFileDialog()
        pnlCard = New Panel()
        tlyCorp = New KBotTableLayoutPanel()
        lblLuna = New Label()
        txtLuna = New KBotTextField()
        lblAn = New Label()
        txtAn = New KBotTextField()
        lblFisier = New Label()
        tlyFisier = New KBotTableLayoutPanel()
        lblNumeFisier = New KBotLabel()
        btnAlege = New Button()
        gridFoi = New KBotDataView()
        lblStare = New KBotLabel()
        pnlJos = New Panel()
        btnRenunta = New Button()
        btnImporta = New Button()
        capBar = New KBotCaptionBar()
        pnlCard.SuspendLayout()
        tlyCorp.SuspendLayout()
        tlyFisier.SuspendLayout()
        CType(gridFoi, ComponentModel.ISupportInitialize).BeginInit()
        pnlJos.SuspendLayout()
        SuspendLayout()
        '
        ' dlgFisier
        '
        dlgFisier.CheckFileExists = True
        dlgFisier.Filter = "Registru Excel (*.xlsx)|*.xlsx"
        dlgFisier.Multiselect = False
        dlgFisier.Title = "Fișierul cu burse"
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyCorp)
        pnlCard.Controls.Add(pnlJos)
        pnlCard.Controls.Add(capBar)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(2, 2)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(1296, 756)
        pnlCard.TabIndex = 0
        pnlCard.Tag = "Card"
        '
        ' tlyCorp
        '
        tlyCorp.ColumnCount = 2
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180F))
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyCorp.Controls.Add(lblLuna, 0, 0)
        tlyCorp.Controls.Add(txtLuna, 1, 0)
        tlyCorp.Controls.Add(lblAn, 0, 1)
        tlyCorp.Controls.Add(txtAn, 1, 1)
        tlyCorp.Controls.Add(lblFisier, 0, 2)
        tlyCorp.Controls.Add(tlyFisier, 1, 2)
        tlyCorp.Controls.Add(gridFoi, 0, 3)
        tlyCorp.Controls.Add(lblStare, 0, 4)
        tlyCorp.SetColumnSpan(gridFoi, 2)
        tlyCorp.SetColumnSpan(lblStare, 2)
        tlyCorp.Dock = DockStyle.Fill
        tlyCorp.Location = New Point(0, 66)
        tlyCorp.Margin = New Padding(0)
        tlyCorp.Name = "tlyCorp"
        tlyCorp.Padding = New Padding(21, 15, 21, 6)
        tlyCorp.RowCount = 5
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 48F))
        tlyCorp.Size = New Size(1296, 606)
        tlyCorp.TabIndex = 0
        '
        ' lblLuna
        '
        lblLuna.Dock = DockStyle.Fill
        lblLuna.Location = New Point(21, 15)
        lblLuna.Margin = New Padding(0)
        lblLuna.Name = "lblLuna"
        lblLuna.Size = New Size(180, 54)
        lblLuna.TabIndex = 0
        lblLuna.Text = "Luna"
        lblLuna.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtLuna
        '
        txtLuna.BackColor = Color.Transparent
        txtLuna.Location = New Point(201, 19)
        txtLuna.Margin = New Padding(0, 4, 0, 4)
        txtLuna.MaxLength = 2
        txtLuna.Name = "txtLuna"
        txtLuna.Size = New Size(220, 46)
        txtLuna.TabIndex = 1
        txtLuna.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipText(txtLuna, "Luna burselor din fișier, cu două cifre: 01, 02, 03 etc.")
        '
        ' lblAn
        '
        lblAn.Dock = DockStyle.Fill
        lblAn.Location = New Point(21, 69)
        lblAn.Margin = New Padding(0)
        lblAn.Name = "lblAn"
        lblAn.Size = New Size(180, 54)
        lblAn.TabIndex = 2
        lblAn.Text = "Anul"
        lblAn.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtAn
        '
        txtAn.BackColor = Color.Transparent
        txtAn.Location = New Point(201, 73)
        txtAn.Margin = New Padding(0, 4, 0, 4)
        txtAn.MaxLength = 4
        txtAn.Name = "txtAn"
        txtAn.Size = New Size(220, 46)
        txtAn.TabIndex = 3
        txtAn.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipText(txtAn, "Anul burselor din fișier, cu patru cifre.")
        '
        ' lblFisier
        '
        lblFisier.Dock = DockStyle.Fill
        lblFisier.Location = New Point(21, 123)
        lblFisier.Margin = New Padding(0)
        lblFisier.Name = "lblFisier"
        lblFisier.Size = New Size(180, 54)
        lblFisier.TabIndex = 4
        lblFisier.Text = "Fișierul"
        lblFisier.TextAlign = ContentAlignment.MiddleLeft
        '
        ' tlyFisier
        '
        tlyFisier.ColumnCount = 2
        tlyFisier.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyFisier.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200F))
        tlyFisier.Controls.Add(lblNumeFisier, 0, 0)
        tlyFisier.Controls.Add(btnAlege, 1, 0)
        tlyFisier.Dock = DockStyle.Fill
        tlyFisier.Location = New Point(201, 123)
        tlyFisier.Margin = New Padding(0)
        tlyFisier.Name = "tlyFisier"
        tlyFisier.RowCount = 1
        tlyFisier.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyFisier.Size = New Size(1074, 54)
        tlyFisier.TabIndex = 5
        '
        ' lblNumeFisier
        '
        lblNumeFisier.Dock = DockStyle.Fill
        lblNumeFisier.Font = New Font("Calibri", 9F)
        lblNumeFisier.Location = New Point(0, 0)
        lblNumeFisier.Margin = New Padding(0, 4, 8, 4)
        lblNumeFisier.Name = "lblNumeFisier"
        lblNumeFisier.Size = New Size(866, 46)
        lblNumeFisier.TabIndex = 0
        lblNumeFisier.TextAlign = ContentAlignment.MiddleLeft
        tips.SetToolTipText(lblNumeFisier, "Fișierul Excel (.xlsx) cu burse: o foaie pe bancă.")
        '
        ' btnAlege
        '
        btnAlege.Dock = DockStyle.Fill
        btnAlege.FlatStyle = FlatStyle.Flat
        btnAlege.Location = New Point(874, 0)
        btnAlege.Margin = New Padding(0, 4, 0, 4)
        btnAlege.Name = "btnAlege"
        btnAlege.Size = New Size(200, 46)
        btnAlege.TabIndex = 1
        btnAlege.Text = "Alege fișierul…"
        btnAlege.UseVisualStyleBackColor = True
        '
        ' gridFoi
        '
        gridFoi.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridFoi.BackColor = SystemColors.Window
        gridFoi.ColumnFillMode = KBotFillMode.SpecificColumn
        KBotDataColumn1.AggregateFormatString = Nothing
        KBotDataColumn1.ColumnType = KBotColumnType.CheckBox
        KBotDataColumn1.FormatString = Nothing
        KBotDataColumn1.HeaderText = "Preia"
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.HeaderTooltip = "Foile bifate se importă; fiecare foaie este o bancă."
        KBotDataColumn1.Key = "preia"
        KBotDataColumn1.MinWidth = 70
        KBotDataColumn1.OptionGroup = Nothing
        KBotDataColumn1.Resizable = False
        KBotDataColumn1.Width = 90
        KBotDataColumn2.AggregateFormatString = Nothing
        KBotDataColumn2.FormatString = Nothing
        KBotDataColumn2.HeaderText = "Foaia (banca)"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "foaie"
        KBotDataColumn2.OptionGroup = Nothing
        KBotDataColumn2.ReadOnly = True
        KBotDataColumn2.Width = 300
        KBotDataColumn3.AggregateFormatString = Nothing
        KBotDataColumn3.DecimalPlaces = 0
        KBotDataColumn3.Format = KBotFormat.Standard
        KBotDataColumn3.FormatString = Nothing
        KBotDataColumn3.HeaderText = "Rânduri"
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Key = "randuri"
        KBotDataColumn3.OptionGroup = Nothing
        KBotDataColumn3.ReadOnly = True
        KBotDataColumn3.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn3.ValueType = KBotValueType.Number
        KBotDataColumn3.Width = 120
        KBotDataColumn4.AggregateFormatString = Nothing
        KBotDataColumn4.DecimalPlaces = 2
        KBotDataColumn4.Format = KBotFormat.Standard
        KBotDataColumn4.FormatString = Nothing
        KBotDataColumn4.HeaderText = "Total"
        KBotDataColumn4.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn4.HeaderTooltip = "Suma coloanei «Suma» a foii. Comparați-o cu totalul din fișier."
        KBotDataColumn4.Key = "total"
        KBotDataColumn4.OptionGroup = Nothing
        KBotDataColumn4.ReadOnly = True
        KBotDataColumn4.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn4.ValueType = KBotValueType.Number
        KBotDataColumn4.Width = 180
        KBotDataColumn5.AggregateFormatString = Nothing
        KBotDataColumn5.ColumnType = KBotColumnType.CheckBox
        KBotDataColumn5.FormatString = Nothing
        KBotDataColumn5.HeaderText = "Convenție"
        KBotDataColumn5.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn5.HeaderTooltip = "Convenție: un singur ordin de plată, pe contul băncii (nu câte unul pe beneficiar)."
        KBotDataColumn5.Key = "conventie"
        KBotDataColumn5.MinWidth = 100
        KBotDataColumn5.OptionGroup = Nothing
        KBotDataColumn5.Resizable = False
        KBotDataColumn5.Width = 130
        KBotDataColumn6.AggregateFormatString = Nothing
        KBotDataColumn6.FormatString = Nothing
        KBotDataColumn6.HeaderText = "Observații"
        KBotDataColumn6.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Key = "probleme"
        KBotDataColumn6.OptionGroup = Nothing
        KBotDataColumn6.ReadOnly = True
        KBotDataColumn6.Width = 420
        gridFoi.Columns.Add(KBotDataColumn1)
        gridFoi.Columns.Add(KBotDataColumn2)
        gridFoi.Columns.Add(KBotDataColumn3)
        gridFoi.Columns.Add(KBotDataColumn4)
        gridFoi.Columns.Add(KBotDataColumn5)
        gridFoi.Columns.Add(KBotDataColumn6)
        gridFoi.Dock = DockStyle.Fill
        gridFoi.FillColumnKey = "probleme"
        gridFoi.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridFoi.Location = New Point(21, 183)
        gridFoi.Margin = New Padding(0, 6, 0, 6)
        gridFoi.Name = "gridFoi"
        gridFoi.ReadOnlyGrid = False
        gridFoi.Size = New Size(1254, 372)
        gridFoi.TabIndex = 6
        '
        ' lblStare
        '
        lblStare.BorderWidth = 0
        lblStare.Dock = DockStyle.Fill
        lblStare.Font = New Font("Calibri", 9F)
        lblStare.Location = New Point(21, 561)
        lblStare.Margin = New Padding(0)
        lblStare.Name = "lblStare"
        lblStare.Size = New Size(1254, 48)
        lblStare.TabIndex = 7
        lblStare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' pnlJos
        '
        pnlJos.Controls.Add(btnRenunta)
        pnlJos.Controls.Add(btnImporta)
        pnlJos.Dock = DockStyle.Bottom
        pnlJos.Location = New Point(0, 672)
        pnlJos.Margin = New Padding(0)
        pnlJos.Name = "pnlJos"
        pnlJos.Padding = New Padding(21, 12, 21, 12)
        pnlJos.Size = New Size(1296, 84)
        pnlJos.TabIndex = 1
        pnlJos.Tag = "Card"
        '
        ' btnRenunta
        '
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.Dock = DockStyle.Left
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Location = New Point(21, 12)
        btnRenunta.Margin = New Padding(0)
        btnRenunta.Name = "btnRenunta"
        btnRenunta.Size = New Size(200, 60)
        btnRenunta.TabIndex = 1
        btnRenunta.Text = "Renunță"
        btnRenunta.UseVisualStyleBackColor = True
        '
        ' btnImporta
        '
        btnImporta.Dock = DockStyle.Right
        btnImporta.Enabled = False
        btnImporta.FlatStyle = FlatStyle.Flat
        btnImporta.Location = New Point(1075, 12)
        btnImporta.Margin = New Padding(0)
        btnImporta.Name = "btnImporta"
        btnImporta.Size = New Size(200, 60)
        btnImporta.TabIndex = 0
        btnImporta.Text = "Importă"
        btnImporta.UseVisualStyleBackColor = True
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Top
        capBar.IconImage = My.Resources.Resources.cells
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(1296, 66)
        capBar.TabIndex = 2
        capBar.TabStop = False
        capBar.Text = "Import burse din Excel"
        '
        ' BurseImportForm
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(1300, 760)
        Controls.Add(pnlCard)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(1100, 640)
        Name = "BurseImportForm"
        Padding = New Padding(2, 2, 2, 2)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Import burse din Excel"
        pnlCard.ResumeLayout(False)
        tlyCorp.ResumeLayout(False)
        tlyFisier.ResumeLayout(False)
        CType(gridFoi, ComponentModel.ISupportInitialize).EndInit()
        pnlJos.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents dlgFisier As OpenFileDialog
    Friend WithEvents pnlCard As Panel
    Friend WithEvents tlyCorp As KBotTableLayoutPanel
    Friend WithEvents lblLuna As Label
    Friend WithEvents txtLuna As KBotTextField
    Friend WithEvents lblAn As Label
    Friend WithEvents txtAn As KBotTextField
    Friend WithEvents lblFisier As Label
    Friend WithEvents tlyFisier As KBotTableLayoutPanel
    Friend WithEvents lblNumeFisier As KBotLabel
    Friend WithEvents btnAlege As Button
    Friend WithEvents gridFoi As KBotDataView
    Friend WithEvents lblStare As KBotLabel
    Friend WithEvents pnlJos As Panel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnImporta As Button
    Friend WithEvents capBar As KBotCaptionBar
End Class
