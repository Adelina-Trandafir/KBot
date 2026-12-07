Imports KBot.Controls

' Slice SC01-06. All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaTariffForm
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
        lblTraseu = New KBotLabel()
        cmbTraseu = New KBotComboBox()
        lblPlecare = New KBotLabel()
        cmbPlecare = New KBotComboBox()
        lblSosire = New KBotLabel()
        cmbSosire = New KBotComboBox()
        lblProdus = New KBotLabel()
        cmbProdus = New KBotComboBox()
        btnCiteste = New Button()
        lblTarif = New KBotLabel()
        txtTarif = New KBotTextBox()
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
        tlyMain.Size = New Size(698, 320)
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
        capBar.Text = "K-BOT — Tarife CJ Prahova"
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyCampuri)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 44)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(12, 8, 12, 6)
        pnlCard.Size = New Size(698, 224)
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
        tlyCampuri.Controls.Add(lblTraseu, 0, 0)
        tlyCampuri.Controls.Add(cmbTraseu, 1, 0)
        tlyCampuri.Controls.Add(lblPlecare, 0, 1)
        tlyCampuri.Controls.Add(cmbPlecare, 1, 1)
        tlyCampuri.Controls.Add(lblSosire, 0, 2)
        tlyCampuri.Controls.Add(cmbSosire, 1, 2)
        tlyCampuri.Controls.Add(lblProdus, 0, 3)
        tlyCampuri.Controls.Add(cmbProdus, 1, 3)
        tlyCampuri.Controls.Add(btnCiteste, 1, 4)
        tlyCampuri.Controls.Add(lblTarif, 0, 5)
        tlyCampuri.Controls.Add(txtTarif, 1, 5)
        tlyCampuri.Dock = DockStyle.Fill
        tlyCampuri.Location = New Point(12, 8)
        tlyCampuri.Margin = New Padding(0)
        tlyCampuri.Name = "tlyCampuri"
        tlyCampuri.RowCount = 7
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCampuri.Size = New Size(674, 210)
        tlyCampuri.TabIndex = 0
        '
        ' lblTraseu
        '
        lblTraseu.Dock = DockStyle.Fill
        lblTraseu.Location = New Point(0, 0)
        lblTraseu.Margin = New Padding(0)
        lblTraseu.Name = "lblTraseu"
        lblTraseu.Size = New Size(220, 34)
        lblTraseu.TabIndex = 0
        lblTraseu.Text = "Traseu"
        lblTraseu.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbTraseu
        '
        cmbTraseu.Dock = DockStyle.Fill
        cmbTraseu.Editable = False
        cmbTraseu.Location = New Point(220, 3)
        cmbTraseu.Margin = New Padding(0, 3, 0, 3)
        cmbTraseu.Name = "cmbTraseu"
        cmbTraseu.Size = New Size(454, 28)
        cmbTraseu.TabIndex = 1
        '
        ' lblPlecare
        '
        lblPlecare.Dock = DockStyle.Fill
        lblPlecare.Location = New Point(0, 34)
        lblPlecare.Margin = New Padding(0)
        lblPlecare.Name = "lblPlecare"
        lblPlecare.Size = New Size(220, 34)
        lblPlecare.TabIndex = 2
        lblPlecare.Text = "Stație de plecare"
        lblPlecare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbPlecare
        '
        cmbPlecare.Dock = DockStyle.Fill
        cmbPlecare.Editable = False
        cmbPlecare.Location = New Point(220, 37)
        cmbPlecare.Margin = New Padding(0, 3, 0, 3)
        cmbPlecare.Name = "cmbPlecare"
        cmbPlecare.Size = New Size(454, 28)
        cmbPlecare.TabIndex = 3
        '
        ' lblSosire
        '
        lblSosire.Dock = DockStyle.Fill
        lblSosire.Location = New Point(0, 68)
        lblSosire.Margin = New Padding(0)
        lblSosire.Name = "lblSosire"
        lblSosire.Size = New Size(220, 34)
        lblSosire.TabIndex = 4
        lblSosire.Text = "Stație de sosire"
        lblSosire.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbSosire
        '
        cmbSosire.Dock = DockStyle.Fill
        cmbSosire.Editable = False
        cmbSosire.Location = New Point(220, 71)
        cmbSosire.Margin = New Padding(0, 3, 0, 3)
        cmbSosire.Name = "cmbSosire"
        cmbSosire.Size = New Size(454, 28)
        cmbSosire.TabIndex = 5
        '
        ' lblProdus
        '
        lblProdus.Dock = DockStyle.Fill
        lblProdus.Location = New Point(0, 102)
        lblProdus.Margin = New Padding(0)
        lblProdus.Name = "lblProdus"
        lblProdus.Size = New Size(220, 34)
        lblProdus.TabIndex = 6
        lblProdus.Text = "Produs tarifar"
        lblProdus.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbProdus
        '
        cmbProdus.Dock = DockStyle.Fill
        cmbProdus.Editable = False
        cmbProdus.Location = New Point(220, 105)
        cmbProdus.Margin = New Padding(0, 3, 0, 3)
        cmbProdus.Name = "cmbProdus"
        cmbProdus.Size = New Size(454, 28)
        cmbProdus.TabIndex = 7
        '
        ' btnCiteste
        '
        btnCiteste.Dock = DockStyle.Fill
        btnCiteste.FlatStyle = FlatStyle.Flat
        btnCiteste.UseVisualStyleBackColor = True
        btnCiteste.Location = New Point(220, 139)
        btnCiteste.Margin = New Padding(0, 3, 0, 3)
        btnCiteste.Name = "btnCiteste"
        btnCiteste.Size = New Size(454, 28)
        btnCiteste.TabIndex = 8
        btnCiteste.Text = "Citește tariful"
        '
        ' lblTarif
        '
        lblTarif.Dock = DockStyle.Fill
        lblTarif.Location = New Point(0, 170)
        lblTarif.Margin = New Padding(0)
        lblTarif.Name = "lblTarif"
        lblTarif.Size = New Size(220, 34)
        lblTarif.TabIndex = 9
        lblTarif.Text = "Tarif"
        lblTarif.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtTarif
        '
        txtTarif.Dock = DockStyle.Fill
        txtTarif.Location = New Point(220, 173)
        txtTarif.Margin = New Padding(0, 3, 0, 3)
        txtTarif.Name = "txtTarif"
        txtTarif.Size = New Size(454, 28)
        txtTarif.TabIndex = 10
        txtTarif.ReadOnly = True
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
        tlySubsol.Location = New Point(0, 268)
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
        btnConfirma.Text = "Folosește tariful"
        btnConfirma.UseVisualStyleBackColor = True
        '
        ' NavetaTariffForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(700, 322)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(520, 320)
        Name = "NavetaTariffForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Tarife CJ Prahova"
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
    Friend WithEvents lblTraseu As KBotLabel
    Friend WithEvents cmbTraseu As KBotComboBox
    Friend WithEvents lblPlecare As KBotLabel
    Friend WithEvents cmbPlecare As KBotComboBox
    Friend WithEvents lblSosire As KBotLabel
    Friend WithEvents cmbSosire As KBotComboBox
    Friend WithEvents lblProdus As KBotLabel
    Friend WithEvents cmbProdus As KBotComboBox
    Friend WithEvents btnCiteste As Button
    Friend WithEvents lblTarif As KBotLabel
    Friend WithEvents txtTarif As KBotTextBox
    Friend WithEvents tlySubsol As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnConfirma As Button
End Class
