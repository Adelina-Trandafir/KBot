Imports KBot.Controls

' Slice SC01-06. All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaExpenseForm
    Inherits Global.KBot.Theming.KBotModalForm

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
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        tlyCampuri = New KBotTableLayoutPanel()
        lblPersoana = New KBotLabel()
        cmbPersoana = New KBotComboBox()
        lblTip = New KBotLabel()
        cmbTip = New KBotComboBox()
        lblSursa = New KBotLabel()
        cmbSursa = New KBotComboBox()
        lblPerioada = New KBotLabel()
        cmbPerioada = New KBotComboBox()
        lblRuta = New KBotLabel()
        txtRuta = New KBotTextBox()
        lblCatalog = New KBotLabel()
        btnCatalog = New Button()
        lblTarif = New KBotLabel()
        txtTarif = New KBotTextBox()
        lblDocument = New KBotLabel()
        txtDocument = New KBotTextBox()
        lblValoare = New KBotLabel()
        txtValoare = New KBotTextBox()
        lblZile = New KBotLabel()
        txtZile = New KBotTextBox()
        lblZileBaza = New KBotLabel()
        txtZileBaza = New KBotTextBox()
        lblExceptie = New KBotLabel()
        cmbExceptie = New KBotComboBox()
        lblReferinta = New KBotLabel()
        txtReferinta = New KBotTextBox()
        lblDocReferinta = New KBotLabel()
        txtDocReferinta = New KBotTextBox()
        lblAuto = New KBotLabel()
        chkAuto = New KBotCheckBox()
        tlySubsol = New KBotTableLayoutPanel()
        btnRenunta = New Button()
        btnConfirma = New Button()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        tlyCampuri.SuspendLayout()
        tlySubsol.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlCard, 0, 1)
        tlyMain.Controls.Add(tlySubsol, 0, 2)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(1, 1)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.RowCount = 3
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 52F))
        tlyMain.Size = New Size(698, 626)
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
        capBar.ShowMaximize = False
        capBar.ShowMinimize = False
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(698, 44)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Decont navetă"
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyCampuri)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 44)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(12, 8, 12, 6)
        pnlCard.Size = New Size(698, 530)
        pnlCard.TabIndex = 1
        pnlCard.Tag = "Card"
        '
        ' tlyCampuri
        '
        tlyCampuri.AutoFitToTheme = False
        tlyCampuri.AutoScroll = True
        tlyCampuri.ColumnCount = 2
        tlyCampuri.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 220F))
        tlyCampuri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyCampuri.Controls.Add(lblPersoana, 0, 0)
        tlyCampuri.Controls.Add(cmbPersoana, 1, 0)
        tlyCampuri.Controls.Add(lblTip, 0, 1)
        tlyCampuri.Controls.Add(cmbTip, 1, 1)
        tlyCampuri.Controls.Add(lblSursa, 0, 2)
        tlyCampuri.Controls.Add(cmbSursa, 1, 2)
        tlyCampuri.Controls.Add(lblPerioada, 0, 3)
        tlyCampuri.Controls.Add(cmbPerioada, 1, 3)
        tlyCampuri.Controls.Add(lblRuta, 0, 4)
        tlyCampuri.Controls.Add(txtRuta, 1, 4)
        tlyCampuri.Controls.Add(lblCatalog, 0, 5)
        tlyCampuri.Controls.Add(btnCatalog, 1, 5)
        tlyCampuri.Controls.Add(lblTarif, 0, 6)
        tlyCampuri.Controls.Add(txtTarif, 1, 6)
        tlyCampuri.Controls.Add(lblDocument, 0, 7)
        tlyCampuri.Controls.Add(txtDocument, 1, 7)
        tlyCampuri.Controls.Add(lblValoare, 0, 8)
        tlyCampuri.Controls.Add(txtValoare, 1, 8)
        tlyCampuri.Controls.Add(lblZile, 0, 9)
        tlyCampuri.Controls.Add(txtZile, 1, 9)
        tlyCampuri.Controls.Add(lblZileBaza, 0, 10)
        tlyCampuri.Controls.Add(txtZileBaza, 1, 10)
        tlyCampuri.Controls.Add(lblExceptie, 0, 11)
        tlyCampuri.Controls.Add(cmbExceptie, 1, 11)
        tlyCampuri.Controls.Add(lblReferinta, 0, 12)
        tlyCampuri.Controls.Add(txtReferinta, 1, 12)
        tlyCampuri.Controls.Add(lblDocReferinta, 0, 13)
        tlyCampuri.Controls.Add(txtDocReferinta, 1, 13)
        tlyCampuri.Controls.Add(lblAuto, 0, 14)
        tlyCampuri.Controls.Add(chkAuto, 1, 14)
        tlyCampuri.Dock = DockStyle.Fill
        tlyCampuri.Location = New Point(12, 8)
        tlyCampuri.Margin = New Padding(0)
        tlyCampuri.Name = "tlyCampuri"
        tlyCampuri.RowCount = 16
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCampuri.Size = New Size(674, 516)
        tlyCampuri.TabIndex = 0
        '
        ' lblPersoana
        '
        lblPersoana.Dock = DockStyle.Fill
        lblPersoana.Location = New Point(0, 0)
        lblPersoana.Margin = New Padding(0)
        lblPersoana.Name = "lblPersoana"
        lblPersoana.Size = New Size(220, 34)
        lblPersoana.TabIndex = 0
        lblPersoana.Text = "Cadru didactic"
        lblPersoana.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbPersoana
        '
        cmbPersoana.Dock = DockStyle.Fill
        cmbPersoana.Editable = False
        cmbPersoana.Location = New Point(220, 3)
        cmbPersoana.Margin = New Padding(0, 3, 0, 3)
        cmbPersoana.Name = "cmbPersoana"
        cmbPersoana.Size = New Size(454, 28)
        cmbPersoana.TabIndex = 1
        '
        ' lblTip
        '
        lblTip.Dock = DockStyle.Fill
        lblTip.Location = New Point(0, 34)
        lblTip.Margin = New Padding(0)
        lblTip.Name = "lblTip"
        lblTip.Size = New Size(220, 34)
        lblTip.TabIndex = 2
        lblTip.Text = "Tip de decont"
        lblTip.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbTip
        '
        cmbTip.Dock = DockStyle.Fill
        cmbTip.Editable = False
        cmbTip.Location = New Point(220, 37)
        cmbTip.Margin = New Padding(0, 3, 0, 3)
        cmbTip.Name = "cmbTip"
        cmbTip.Size = New Size(454, 28)
        cmbTip.TabIndex = 3
        '
        ' lblSursa
        '
        lblSursa.Dock = DockStyle.Fill
        lblSursa.Location = New Point(0, 68)
        lblSursa.Margin = New Padding(0)
        lblSursa.Name = "lblSursa"
        lblSursa.Size = New Size(220, 34)
        lblSursa.TabIndex = 4
        lblSursa.Text = "Sursa tarifului"
        lblSursa.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbSursa
        '
        cmbSursa.Dock = DockStyle.Fill
        cmbSursa.Editable = False
        cmbSursa.Location = New Point(220, 71)
        cmbSursa.Margin = New Padding(0, 3, 0, 3)
        cmbSursa.Name = "cmbSursa"
        cmbSursa.Size = New Size(454, 28)
        cmbSursa.TabIndex = 5
        '
        ' lblPerioada
        '
        lblPerioada.Dock = DockStyle.Fill
        lblPerioada.Location = New Point(0, 102)
        lblPerioada.Margin = New Padding(0)
        lblPerioada.Name = "lblPerioada"
        lblPerioada.Size = New Size(220, 34)
        lblPerioada.TabIndex = 6
        lblPerioada.Text = "Abonament"
        lblPerioada.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbPerioada
        '
        cmbPerioada.Dock = DockStyle.Fill
        cmbPerioada.Editable = False
        cmbPerioada.Location = New Point(220, 105)
        cmbPerioada.Margin = New Padding(0, 3, 0, 3)
        cmbPerioada.Name = "cmbPerioada"
        cmbPerioada.Size = New Size(454, 28)
        cmbPerioada.TabIndex = 7
        '
        ' lblRuta
        '
        lblRuta.Dock = DockStyle.Fill
        lblRuta.Location = New Point(0, 136)
        lblRuta.Margin = New Padding(0)
        lblRuta.Name = "lblRuta"
        lblRuta.Size = New Size(220, 34)
        lblRuta.TabIndex = 8
        lblRuta.Text = "Ruta efectuată"
        lblRuta.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtRuta
        '
        txtRuta.Dock = DockStyle.Fill
        txtRuta.Location = New Point(220, 139)
        txtRuta.Margin = New Padding(0, 3, 0, 3)
        txtRuta.Name = "txtRuta"
        txtRuta.Size = New Size(454, 28)
        txtRuta.TabIndex = 9
        txtRuta.MaxLength = 250
        txtRuta.PlaceholderText = "Localitate de plecare – localitate de destinație"
        '
        ' lblCatalog
        '
        lblCatalog.Dock = DockStyle.Fill
        lblCatalog.Location = New Point(0, 170)
        lblCatalog.Margin = New Padding(0)
        lblCatalog.Name = "lblCatalog"
        lblCatalog.Size = New Size(220, 34)
        lblCatalog.TabIndex = 10
        lblCatalog.Text = "Catalog de tarife"
        lblCatalog.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnCatalog
        '
        btnCatalog.Dock = DockStyle.Fill
        btnCatalog.FlatStyle = FlatStyle.Flat
        btnCatalog.UseVisualStyleBackColor = True
        btnCatalog.Location = New Point(220, 173)
        btnCatalog.Margin = New Padding(0, 3, 0, 3)
        btnCatalog.Name = "btnCatalog"
        btnCatalog.Size = New Size(454, 28)
        btnCatalog.TabIndex = 11
        btnCatalog.Text = "Alege tarif CJ Prahova"
        '
        ' lblTarif
        '
        lblTarif.Dock = DockStyle.Fill
        lblTarif.Location = New Point(0, 204)
        lblTarif.Margin = New Padding(0)
        lblTarif.Name = "lblTarif"
        lblTarif.Size = New Size(220, 34)
        lblTarif.TabIndex = 12
        lblTarif.Text = "Tarif ales"
        lblTarif.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtTarif
        '
        txtTarif.Dock = DockStyle.Fill
        txtTarif.Location = New Point(220, 207)
        txtTarif.Margin = New Padding(0, 3, 0, 3)
        txtTarif.Name = "txtTarif"
        txtTarif.Size = New Size(454, 28)
        txtTarif.TabIndex = 13
        txtTarif.ReadOnly = True
        '
        ' lblDocument
        '
        lblDocument.Dock = DockStyle.Fill
        lblDocument.Location = New Point(0, 238)
        lblDocument.Margin = New Padding(0)
        lblDocument.Name = "lblDocument"
        lblDocument.Size = New Size(220, 34)
        lblDocument.TabIndex = 14
        lblDocument.Text = "Document justificativ"
        lblDocument.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtDocument
        '
        txtDocument.Dock = DockStyle.Fill
        txtDocument.Location = New Point(220, 241)
        txtDocument.Margin = New Padding(0, 3, 0, 3)
        txtDocument.Name = "txtDocument"
        txtDocument.Size = New Size(454, 28)
        txtDocument.TabIndex = 15
        txtDocument.MaxLength = 200
        '
        ' lblValoare
        '
        lblValoare.Dock = DockStyle.Fill
        lblValoare.Location = New Point(0, 272)
        lblValoare.Margin = New Padding(0)
        lblValoare.Name = "lblValoare"
        lblValoare.Size = New Size(220, 34)
        lblValoare.TabIndex = 16
        lblValoare.Text = "Valoare document / bonuri (lei)"
        lblValoare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtValoare
        '
        txtValoare.Dock = DockStyle.Fill
        txtValoare.Location = New Point(220, 275)
        txtValoare.Margin = New Padding(0, 3, 0, 3)
        txtValoare.Name = "txtValoare"
        txtValoare.Size = New Size(454, 28)
        txtValoare.TabIndex = 17
        txtValoare.MaxLength = 13
        '
        ' lblZile
        '
        lblZile.Dock = DockStyle.Fill
        lblZile.Location = New Point(0, 306)
        lblZile.Margin = New Padding(0)
        lblZile.Name = "lblZile"
        lblZile.Size = New Size(220, 34)
        lblZile.TabIndex = 18
        lblZile.Text = "Zile de navetă pentru decont"
        lblZile.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtZile
        '
        txtZile.Dock = DockStyle.Fill
        txtZile.Location = New Point(220, 309)
        txtZile.Margin = New Padding(0, 3, 0, 3)
        txtZile.Name = "txtZile"
        txtZile.Size = New Size(454, 28)
        txtZile.TabIndex = 19
        txtZile.MaxLength = 2
        '
        ' lblZileBaza
        '
        lblZileBaza.Dock = DockStyle.Fill
        lblZileBaza.Location = New Point(0, 340)
        lblZileBaza.Margin = New Padding(0)
        lblZileBaza.Name = "lblZileBaza"
        lblZileBaza.Size = New Size(220, 34)
        lblZileBaza.TabIndex = 20
        lblZileBaza.Text = "Zile de bază pentru proporție"
        lblZileBaza.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtZileBaza
        '
        txtZileBaza.Dock = DockStyle.Fill
        txtZileBaza.Location = New Point(220, 343)
        txtZileBaza.Margin = New Padding(0, 3, 0, 3)
        txtZileBaza.Name = "txtZileBaza"
        txtZileBaza.Size = New Size(454, 28)
        txtZileBaza.TabIndex = 21
        txtZileBaza.MaxLength = 2
        '
        ' lblExceptie
        '
        lblExceptie.Dock = DockStyle.Fill
        lblExceptie.Location = New Point(0, 374)
        lblExceptie.Margin = New Padding(0)
        lblExceptie.Name = "lblExceptie"
        lblExceptie.Size = New Size(220, 34)
        lblExceptie.TabIndex = 22
        lblExceptie.Text = "Excepție pentru bilete zilnice"
        lblExceptie.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbExceptie
        '
        cmbExceptie.Dock = DockStyle.Fill
        cmbExceptie.Editable = False
        cmbExceptie.Location = New Point(220, 377)
        cmbExceptie.Margin = New Padding(0, 3, 0, 3)
        cmbExceptie.Name = "cmbExceptie"
        cmbExceptie.Size = New Size(454, 28)
        cmbExceptie.TabIndex = 23
        '
        ' lblReferinta
        '
        lblReferinta.Dock = DockStyle.Fill
        lblReferinta.Location = New Point(0, 408)
        lblReferinta.Margin = New Padding(0)
        lblReferinta.Name = "lblReferinta"
        lblReferinta.Size = New Size(220, 34)
        lblReferinta.TabIndex = 24
        lblReferinta.Text = "Abonament / plafon manual (lei)"
        lblReferinta.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtReferinta
        '
        txtReferinta.Dock = DockStyle.Fill
        txtReferinta.Location = New Point(220, 411)
        txtReferinta.Margin = New Padding(0, 3, 0, 3)
        txtReferinta.Name = "txtReferinta"
        txtReferinta.Size = New Size(454, 28)
        txtReferinta.TabIndex = 25
        txtReferinta.MaxLength = 13
        '
        ' lblDocReferinta
        '
        lblDocReferinta.Dock = DockStyle.Fill
        lblDocReferinta.Location = New Point(0, 442)
        lblDocReferinta.Margin = New Padding(0)
        lblDocReferinta.Name = "lblDocReferinta"
        lblDocReferinta.Size = New Size(220, 34)
        lblDocReferinta.TabIndex = 26
        lblDocReferinta.Text = "Documentul de referință"
        lblDocReferinta.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtDocReferinta
        '
        txtDocReferinta.Dock = DockStyle.Fill
        txtDocReferinta.Location = New Point(220, 445)
        txtDocReferinta.Margin = New Padding(0, 3, 0, 3)
        txtDocReferinta.Name = "txtDocReferinta"
        txtDocReferinta.Size = New Size(454, 28)
        txtDocReferinta.TabIndex = 27
        txtDocReferinta.MaxLength = 200
        '
        ' lblAuto
        '
        lblAuto.Dock = DockStyle.Fill
        lblAuto.Location = New Point(0, 476)
        lblAuto.Margin = New Padding(0)
        lblAuto.Name = "lblAuto"
        lblAuto.Size = New Size(220, 34)
        lblAuto.TabIndex = 28
        lblAuto.Text = "Autoturism"
        lblAuto.TextAlign = ContentAlignment.MiddleLeft
        '
        ' chkAuto
        '
        chkAuto.Dock = DockStyle.Fill
        chkAuto.Location = New Point(220, 479)
        chkAuto.Margin = New Padding(0, 3, 0, 3)
        chkAuto.Name = "chkAuto"
        chkAuto.Size = New Size(454, 28)
        chkAuto.TabIndex = 29
        chkAuto.Text = "Eligibilitatea pentru autoturism a fost verificată"
        '
        ' tlySubsol
        '
        tlySubsol.AutoFitToTheme = False
        tlySubsol.ColumnCount = 3
        tlySubsol.ColumnStyles.Add(New ColumnStyle())
        tlySubsol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlySubsol.ColumnStyles.Add(New ColumnStyle())
        tlySubsol.Controls.Add(btnRenunta, 0, 0)
        tlySubsol.Controls.Add(btnConfirma, 2, 0)
        tlySubsol.Dock = DockStyle.Fill
        tlySubsol.Location = New Point(0, 574)
        tlySubsol.Margin = New Padding(0)
        tlySubsol.Name = "tlySubsol"
        tlySubsol.Padding = New Padding(12, 6, 12, 6)
        tlySubsol.RowCount = 1
        tlySubsol.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlySubsol.Size = New Size(698, 52)
        tlySubsol.TabIndex = 2
        '
        ' btnRenunta
        '
        btnRenunta.AutoSize = True
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Location = New Point(12, 6)
        btnRenunta.Margin = New Padding(0)
        btnRenunta.Name = "btnRenunta"
        btnRenunta.Padding = New Padding(18, 3, 18, 3)
        btnRenunta.Size = New Size(150, 40)
        btnRenunta.TabIndex = 0
        btnRenunta.Text = "Renunță"
        btnRenunta.UseVisualStyleBackColor = True
        '
        ' btnConfirma
        '
        btnConfirma.AutoSize = True
        btnConfirma.FlatStyle = FlatStyle.Flat
        btnConfirma.Location = New Point(530, 6)
        btnConfirma.Margin = New Padding(0)
        btnConfirma.Name = "btnConfirma"
        btnConfirma.Padding = New Padding(18, 3, 18, 3)
        btnConfirma.Size = New Size(150, 40)
        btnConfirma.TabIndex = 1
        btnConfirma.Text = "Aplică decontul"
        btnConfirma.UseVisualStyleBackColor = True
        '
        ' NavetaExpenseForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(700, 628)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(520, 320)
        Name = "NavetaExpenseForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Decont navetă"
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        tlyCampuri.ResumeLayout(False)
        tlySubsol.ResumeLayout(False)
        tlySubsol.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents tlyCampuri As KBotTableLayoutPanel
    Friend WithEvents lblPersoana As KBotLabel
    Friend WithEvents cmbPersoana As KBotComboBox
    Friend WithEvents lblTip As KBotLabel
    Friend WithEvents cmbTip As KBotComboBox
    Friend WithEvents lblSursa As KBotLabel
    Friend WithEvents cmbSursa As KBotComboBox
    Friend WithEvents lblPerioada As KBotLabel
    Friend WithEvents cmbPerioada As KBotComboBox
    Friend WithEvents lblRuta As KBotLabel
    Friend WithEvents txtRuta As KBotTextBox
    Friend WithEvents lblCatalog As KBotLabel
    Friend WithEvents btnCatalog As Button
    Friend WithEvents lblTarif As KBotLabel
    Friend WithEvents txtTarif As KBotTextBox
    Friend WithEvents lblDocument As KBotLabel
    Friend WithEvents txtDocument As KBotTextBox
    Friend WithEvents lblValoare As KBotLabel
    Friend WithEvents txtValoare As KBotTextBox
    Friend WithEvents lblZile As KBotLabel
    Friend WithEvents txtZile As KBotTextBox
    Friend WithEvents lblZileBaza As KBotLabel
    Friend WithEvents txtZileBaza As KBotTextBox
    Friend WithEvents lblExceptie As KBotLabel
    Friend WithEvents cmbExceptie As KBotComboBox
    Friend WithEvents lblReferinta As KBotLabel
    Friend WithEvents txtReferinta As KBotTextBox
    Friend WithEvents lblDocReferinta As KBotLabel
    Friend WithEvents txtDocReferinta As KBotTextBox
    Friend WithEvents lblAuto As KBotLabel
    Friend WithEvents chkAuto As KBotCheckBox
    Friend WithEvents tlySubsol As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnConfirma As Button
End Class
