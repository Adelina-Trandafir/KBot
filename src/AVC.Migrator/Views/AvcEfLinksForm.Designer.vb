<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AvcEfLinksForm
    Inherits KBot.Theming.KBotThemedForm

    ' Every control is declared HERE so the form renders in the VS designer (docs/kbot-forms-ui-convention.md).
    ' Pixel values are logical, saved at 96 dpi. The two grids sit in the two panels of a splitter the operator can drag.
    Private components As System.ComponentModel.IContainer

    Friend WithEvents tlpRoot As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents lblIntro As System.Windows.Forms.Label
    Friend WithEvents splitLegaturi As System.Windows.Forms.SplitContainer
    Friend WithEvents dgvOperatii As KBot.Controls.KBotDataView
    Friend WithEvents dgvFacturi As KBot.Controls.KBotDataView
    Friend WithEvents lblDetaliu As System.Windows.Forms.Label
    Friend WithEvents tlpButoane As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents btnInchide As System.Windows.Forms.Button
    Friend WithEvents lblStare As System.Windows.Forms.Label
    Friend WithEvents btnRenunta As System.Windows.Forms.Button
    Friend WithEvents btnAlege As System.Windows.Forms.Button
    Friend WithEvents btnSalveaza As System.Windows.Forms.Button
    Friend WithEvents tipLegaturi As KBot.Controls.KBotToolTip

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        Dim colUnitate As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colOperatie As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colNota As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colDocument As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colExplicatie As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colPartener As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colNrFacturi As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colAlegere As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colFactura As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colData As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colFurnizor As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colCui As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colTotal As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colPotrivire As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        Dim colStareFactura As KBot.Controls.KBotDataColumn = New KBot.Controls.KBotDataColumn()
        tlpRoot = New Global.KBot.Controls.KBotTableLayoutPanel()
        lblIntro = New System.Windows.Forms.Label()
        splitLegaturi = New System.Windows.Forms.SplitContainer()
        dgvOperatii = New KBot.Controls.KBotDataView()
        dgvFacturi = New KBot.Controls.KBotDataView()
        lblDetaliu = New System.Windows.Forms.Label()
        tlpButoane = New Global.KBot.Controls.KBotTableLayoutPanel()
        btnInchide = New System.Windows.Forms.Button()
        lblStare = New System.Windows.Forms.Label()
        btnRenunta = New System.Windows.Forms.Button()
        btnAlege = New System.Windows.Forms.Button()
        btnSalveaza = New System.Windows.Forms.Button()
        tipLegaturi = New KBot.Controls.KBotToolTip(components)
        CType(dgvOperatii, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvFacturi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(splitLegaturi, System.ComponentModel.ISupportInitialize).BeginInit()
        tlpRoot.SuspendLayout()
        splitLegaturi.Panel1.SuspendLayout()
        splitLegaturi.Panel2.SuspendLayout()
        splitLegaturi.SuspendLayout()
        tlpButoane.SuspendLayout()
        SuspendLayout()
        '
        ' tlpRoot
        '
        tlpRoot.ColumnCount = 1
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpRoot.Controls.Add(lblIntro, 0, 0)
        tlpRoot.Controls.Add(splitLegaturi, 0, 1)
        tlpRoot.Controls.Add(lblDetaliu, 0, 2)
        tlpRoot.Controls.Add(tlpButoane, 0, 3)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Name = "tlpRoot"
        tlpRoot.Padding = New Padding(8)
        tlpRoot.RowCount = 4
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 92.0F))
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        tlpRoot.TabIndex = 0
        '
        ' lblIntro
        '
        lblIntro.Dock = DockStyle.Fill
        lblIntro.Name = "lblIntro"
        lblIntro.TabIndex = 0
        lblIntro.Text = "Fiecare operație de mai jos este legată în Access de mai multe e-facturi, iar K-BOT păstrează o singură legătură pe operație. " &
                        "Alegeți factura care rămâne; celelalte nu se mai leagă de operație (Access nu se schimbă)."
        lblIntro.TextAlign = ContentAlignment.MiddleLeft
        '
        ' splitLegaturi
        '
        splitLegaturi.Dock = DockStyle.Fill
        splitLegaturi.Name = "splitLegaturi"
        splitLegaturi.Orientation = Orientation.Horizontal
        splitLegaturi.Panel1.Controls.Add(dgvOperatii)
        splitLegaturi.Panel2.Controls.Add(dgvFacturi)
        splitLegaturi.Size = New Size(1184, 540)
        splitLegaturi.SplitterDistance = 260
        splitLegaturi.SplitterWidth = 6
        splitLegaturi.TabIndex = 1
        '
        ' dgvOperatii
        '
        dgvOperatii.AutoSizeColumnsMode = KBot.Controls.KBotAutoSizeMode.None
        dgvOperatii.BackColor = SystemColors.Window
        colUnitate.HeaderText = "Unitate"
        colUnitate.Key = "unitate"
        colUnitate.ReadOnly = True
        colUnitate.ShowColumnFilter = True
        colUnitate.Width = 120
        colOperatie.HeaderText = "Operație"
        colOperatie.Key = "operatie"
        colOperatie.ReadOnly = True
        colOperatie.TextAlign = ContentAlignment.MiddleRight
        colOperatie.ValueType = KBot.Controls.KBotValueType.Number
        colOperatie.Width = 90
        colNota.HeaderText = "Nota"
        colNota.Key = "nota"
        colNota.ReadOnly = True
        colNota.TextAlign = ContentAlignment.MiddleRight
        colNota.Width = 70
        colDocument.HeaderText = "Document"
        colDocument.Key = "document"
        colDocument.ReadOnly = True
        colDocument.ShowColumnFilter = True
        colDocument.Width = 200
        colExplicatie.HeaderText = "Explicație"
        colExplicatie.Key = "explicatie"
        colExplicatie.ReadOnly = True
        colExplicatie.Width = 220
        colPartener.HeaderText = "Furnizor găsit pe operație"
        colPartener.Key = "partener"
        colPartener.ReadOnly = True
        colPartener.ShowColumnFilter = True
        colPartener.Width = 300
        colNrFacturi.HeaderText = "Facturi"
        colNrFacturi.Key = "facturi"
        colNrFacturi.ReadOnly = True
        colNrFacturi.TextAlign = ContentAlignment.MiddleRight
        colNrFacturi.ValueType = KBot.Controls.KBotValueType.Number
        colNrFacturi.Width = 70
        colAlegere.HeaderText = "Alegere"
        colAlegere.Key = "alegere"
        colAlegere.ReadOnly = True
        colAlegere.ShowColumnFilter = True
        colAlegere.Width = 200
        dgvOperatii.Columns.Add(colUnitate)
        dgvOperatii.Columns.Add(colOperatie)
        dgvOperatii.Columns.Add(colNota)
        dgvOperatii.Columns.Add(colDocument)
        dgvOperatii.Columns.Add(colExplicatie)
        dgvOperatii.Columns.Add(colPartener)
        dgvOperatii.Columns.Add(colNrFacturi)
        dgvOperatii.Columns.Add(colAlegere)
        dgvOperatii.ColumnFillMode = KBot.Controls.KBotFillMode.SpecificColumn
        dgvOperatii.FillColumnKey = "alegere"
        dgvOperatii.Dock = DockStyle.Fill
        dgvOperatii.Name = "dgvOperatii"
        dgvOperatii.ReadOnlyGrid = True
        dgvOperatii.RowHeight = 24
        dgvOperatii.TabIndex = 0
        '
        ' dgvFacturi
        '
        dgvFacturi.AutoSizeColumnsMode = KBot.Controls.KBotAutoSizeMode.None
        dgvFacturi.BackColor = SystemColors.Window
        colFactura.HeaderText = "Factură"
        colFactura.Key = "factura"
        colFactura.ReadOnly = True
        colFactura.ShowColumnFilter = True
        colFactura.Width = 160
        colData.HeaderText = "Data"
        colData.Key = "data"
        colData.ReadOnly = True
        colData.Width = 100
        colFurnizor.HeaderText = "Furnizor"
        colFurnizor.Key = "furnizor"
        colFurnizor.ReadOnly = True
        colFurnizor.ShowColumnFilter = True
        colFurnizor.Width = 330
        colCui.HeaderText = "CUI"
        colCui.Key = "cui"
        colCui.ReadOnly = True
        colCui.Width = 110
        colTotal.HeaderText = "Total"
        colTotal.Key = "total"
        colTotal.ReadOnly = True
        colTotal.TextAlign = ContentAlignment.MiddleRight
        colTotal.Width = 120
        colPotrivire.HeaderText = "Ca furnizorul găsit"
        colPotrivire.Key = "potrivire"
        colPotrivire.ReadOnly = True
        colPotrivire.Width = 150
        colStareFactura.HeaderText = "Ce se întâmplă cu ea"
        colStareFactura.Key = "stare"
        colStareFactura.ReadOnly = True
        colStareFactura.ShowColumnFilter = True
        colStareFactura.Width = 260
        dgvFacturi.Columns.Add(colFactura)
        dgvFacturi.Columns.Add(colData)
        dgvFacturi.Columns.Add(colFurnizor)
        dgvFacturi.Columns.Add(colCui)
        dgvFacturi.Columns.Add(colTotal)
        dgvFacturi.Columns.Add(colPotrivire)
        dgvFacturi.Columns.Add(colStareFactura)
        dgvFacturi.ColumnFillMode = KBot.Controls.KBotFillMode.SpecificColumn
        dgvFacturi.FillColumnKey = "stare"
        dgvFacturi.Dock = DockStyle.Fill
        dgvFacturi.Name = "dgvFacturi"
        dgvFacturi.ReadOnlyGrid = True
        dgvFacturi.RowHeight = 24
        dgvFacturi.TabIndex = 0
        '
        ' lblDetaliu
        '
        lblDetaliu.Dock = DockStyle.Fill
        lblDetaliu.Name = "lblDetaliu"
        lblDetaliu.TabIndex = 2
        lblDetaliu.TextAlign = ContentAlignment.MiddleLeft
        '
        ' tlpButoane
        '
        tlpButoane.ColumnCount = 5
        tlpButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110.0F))
        tlpButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190.0F))
        tlpButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 250.0F))
        tlpButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190.0F))
        tlpButoane.Controls.Add(btnInchide, 0, 0)
        tlpButoane.Controls.Add(lblStare, 1, 0)
        tlpButoane.Controls.Add(btnRenunta, 2, 0)
        tlpButoane.Controls.Add(btnAlege, 3, 0)
        tlpButoane.Controls.Add(btnSalveaza, 4, 0)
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
        ' btnRenunta
        '
        btnRenunta.Dock = DockStyle.Fill
        btnRenunta.Name = "btnRenunta"
        btnRenunta.TabIndex = 2
        btnRenunta.Text = "Renunță la alegere"
        tipLegaturi.SetToolTipHeader(btnRenunta, "Renunță la alegere")
        tipLegaturi.SetToolTipText(btnRenunta, "Șterge alegerea operației selectate. La salvare, toate legăturile ei se aduc din nou la migrare și operația rămâne blocată până alegeți.")
        btnRenunta.UseVisualStyleBackColor = True
        '
        ' btnAlege
        '
        btnAlege.Dock = DockStyle.Fill
        btnAlege.Name = "btnAlege"
        btnAlege.TabIndex = 3
        btnAlege.Text = "Păstrează factura selectată"
        tipLegaturi.SetToolTipHeader(btnAlege, "Păstrează factura selectată")
        tipLegaturi.SetToolTipText(btnAlege, "Factura selectată în tabelul de jos rămâne legată de operație. Celelalte facturi ale operației nu se mai leagă de ea la migrare.")
        btnAlege.UseVisualStyleBackColor = True
        '
        ' btnSalveaza
        '
        btnSalveaza.Dock = DockStyle.Fill
        btnSalveaza.Name = "btnSalveaza"
        btnSalveaza.TabIndex = 4
        btnSalveaza.Text = "Salvează alegerile"
        tipLegaturi.SetToolTipHeader(btnSalveaza, "Salvează alegerile")
        tipLegaturi.SetToolTipText(btnSalveaza, "Scrie în baza țintă alegerile făcute sau propuse (tabelul EF_PrimiteOperatiiExcluse). Access nu se schimbă. Migrarea citește alegerile și nu aduce legăturile lăsate deoparte.")
        btnSalveaza.UseVisualStyleBackColor = True
        '
        ' AvcEfLinksForm
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnInchide
        ClientSize = New Size(1200, 760)
        Controls.Add(tlpRoot)
        MinimizeBox = False
        MinimumSize = New Size(960, 600)
        Name = "AvcEfLinksForm"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "AVC.Migrator — legături e-factură"
        CType(dgvOperatii, System.ComponentModel.ISupportInitialize).EndInit()
        CType(dgvFacturi, System.ComponentModel.ISupportInitialize).EndInit()
        splitLegaturi.Panel1.ResumeLayout(False)
        splitLegaturi.Panel2.ResumeLayout(False)
        CType(splitLegaturi, System.ComponentModel.ISupportInitialize).EndInit()
        tlpRoot.ResumeLayout(False)
        splitLegaturi.ResumeLayout(False)
        tlpButoane.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

End Class
