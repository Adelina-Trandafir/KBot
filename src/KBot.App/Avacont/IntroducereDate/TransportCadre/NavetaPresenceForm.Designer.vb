Imports KBot.Controls

' Slice SC01-06. All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaPresenceForm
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
        lblCautare = New KBotLabel()
        txtCautare = New KBotTextBox()
        btnCauta = New Button()
        lblProgram = New KBotLabel()
        txtProgram = New KBotTextBox()
        lblPrezente = New KBotLabel()
        txtPrezente = New KBotTextBox()
        lblConcediu = New KBotLabel()
        txtConcediu = New KBotTextBox()
        lblSuspendare = New KBotLabel()
        txtSuspendare = New KBotTextBox()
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
        tlyMain.Size = New Size(638, 354)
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
        capBar.Size = New Size(638, 44)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Pontaj lunar"
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyCampuri)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 44)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(12, 8, 12, 6)
        pnlCard.Size = New Size(638, 258)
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
        tlyCampuri.Controls.Add(lblCautare, 0, 1)
        tlyCampuri.Controls.Add(txtCautare, 1, 1)
        tlyCampuri.Controls.Add(btnCauta, 1, 2)
        tlyCampuri.Controls.Add(lblProgram, 0, 3)
        tlyCampuri.Controls.Add(txtProgram, 1, 3)
        tlyCampuri.Controls.Add(lblPrezente, 0, 4)
        tlyCampuri.Controls.Add(txtPrezente, 1, 4)
        tlyCampuri.Controls.Add(lblConcediu, 0, 5)
        tlyCampuri.Controls.Add(txtConcediu, 1, 5)
        tlyCampuri.Controls.Add(lblSuspendare, 0, 6)
        tlyCampuri.Controls.Add(txtSuspendare, 1, 6)
        tlyCampuri.Dock = DockStyle.Fill
        tlyCampuri.Location = New Point(12, 8)
        tlyCampuri.Margin = New Padding(0)
        tlyCampuri.Name = "tlyCampuri"
        tlyCampuri.RowCount = 8
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCampuri.Size = New Size(614, 244)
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
        cmbPersoana.Size = New Size(394, 28)
        cmbPersoana.TabIndex = 1
        '
        ' lblCautare
        '
        lblCautare.Dock = DockStyle.Fill
        lblCautare.Location = New Point(0, 34)
        lblCautare.Margin = New Padding(0)
        lblCautare.Name = "lblCautare"
        lblCautare.Size = New Size(220, 34)
        lblCautare.TabIndex = 2
        lblCautare.Text = "Nume pentru căutare"
        lblCautare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtCautare
        '
        txtCautare.Dock = DockStyle.Fill
        txtCautare.Location = New Point(220, 37)
        txtCautare.Margin = New Padding(0, 3, 0, 3)
        txtCautare.Name = "txtCautare"
        txtCautare.Size = New Size(394, 28)
        txtCautare.TabIndex = 3
        txtCautare.MaxLength = 120
        '
        ' btnCauta
        '
        btnCauta.Dock = DockStyle.Fill
        btnCauta.FlatStyle = FlatStyle.Flat
        btnCauta.UseVisualStyleBackColor = True
        btnCauta.Location = New Point(220, 71)
        btnCauta.Margin = New Padding(0, 3, 0, 3)
        btnCauta.Name = "btnCauta"
        btnCauta.Size = New Size(394, 28)
        btnCauta.TabIndex = 4
        btnCauta.Text = "Caută în Persoane"
        '
        ' lblProgram
        '
        lblProgram.Dock = DockStyle.Fill
        lblProgram.Location = New Point(0, 102)
        lblProgram.Margin = New Padding(0)
        lblProgram.Name = "lblProgram"
        lblProgram.Size = New Size(220, 34)
        lblProgram.TabIndex = 5
        lblProgram.Text = "Zile din programul lunii"
        lblProgram.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtProgram
        '
        txtProgram.Dock = DockStyle.Fill
        txtProgram.Location = New Point(220, 105)
        txtProgram.Margin = New Padding(0, 3, 0, 3)
        txtProgram.Name = "txtProgram"
        txtProgram.Size = New Size(394, 28)
        txtProgram.TabIndex = 6
        txtProgram.MaxLength = 2
        '
        ' lblPrezente
        '
        lblPrezente.Dock = DockStyle.Fill
        lblPrezente.Location = New Point(0, 136)
        lblPrezente.Margin = New Padding(0)
        lblPrezente.Name = "lblPrezente"
        lblPrezente.Size = New Size(220, 34)
        lblPrezente.TabIndex = 7
        lblPrezente.Text = "Zile de prezență la unitate"
        lblPrezente.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtPrezente
        '
        txtPrezente.Dock = DockStyle.Fill
        txtPrezente.Location = New Point(220, 139)
        txtPrezente.Margin = New Padding(0, 3, 0, 3)
        txtPrezente.Name = "txtPrezente"
        txtPrezente.Size = New Size(394, 28)
        txtPrezente.TabIndex = 8
        txtPrezente.MaxLength = 2
        '
        ' lblConcediu
        '
        lblConcediu.Dock = DockStyle.Fill
        lblConcediu.Location = New Point(0, 170)
        lblConcediu.Margin = New Padding(0)
        lblConcediu.Name = "lblConcediu"
        lblConcediu.Size = New Size(220, 34)
        lblConcediu.TabIndex = 9
        lblConcediu.Text = "Zile de concediu"
        lblConcediu.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtConcediu
        '
        txtConcediu.Dock = DockStyle.Fill
        txtConcediu.Location = New Point(220, 173)
        txtConcediu.Margin = New Padding(0, 3, 0, 3)
        txtConcediu.Name = "txtConcediu"
        txtConcediu.Size = New Size(394, 28)
        txtConcediu.TabIndex = 10
        txtConcediu.MaxLength = 2
        '
        ' lblSuspendare
        '
        lblSuspendare.Dock = DockStyle.Fill
        lblSuspendare.Location = New Point(0, 204)
        lblSuspendare.Margin = New Padding(0)
        lblSuspendare.Name = "lblSuspendare"
        lblSuspendare.Size = New Size(220, 34)
        lblSuspendare.TabIndex = 11
        lblSuspendare.Text = "Zile de suspendare"
        lblSuspendare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtSuspendare
        '
        txtSuspendare.Dock = DockStyle.Fill
        txtSuspendare.Location = New Point(220, 207)
        txtSuspendare.Margin = New Padding(0, 3, 0, 3)
        txtSuspendare.Name = "txtSuspendare"
        txtSuspendare.Size = New Size(394, 28)
        txtSuspendare.TabIndex = 12
        txtSuspendare.MaxLength = 2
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
        tlySubsol.Location = New Point(0, 302)
        tlySubsol.Margin = New Padding(0)
        tlySubsol.Name = "tlySubsol"
        tlySubsol.Padding = New Padding(12, 6, 12, 6)
        tlySubsol.RowCount = 1
        tlySubsol.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlySubsol.Size = New Size(638, 52)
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
        btnConfirma.Location = New Point(470, 6)
        btnConfirma.Margin = New Padding(0)
        btnConfirma.Name = "btnConfirma"
        btnConfirma.Padding = New Padding(18, 3, 18, 3)
        btnConfirma.Size = New Size(150, 40)
        btnConfirma.TabIndex = 1
        btnConfirma.Text = "Aplică"
        btnConfirma.UseVisualStyleBackColor = True
        '
        ' NavetaPresenceForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(640, 356)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(520, 320)
        Name = "NavetaPresenceForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Pontaj lunar"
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
    Friend WithEvents lblCautare As KBotLabel
    Friend WithEvents txtCautare As KBotTextBox
    Friend WithEvents btnCauta As Button
    Friend WithEvents lblProgram As KBotLabel
    Friend WithEvents txtProgram As KBotTextBox
    Friend WithEvents lblPrezente As KBotLabel
    Friend WithEvents txtPrezente As KBotTextBox
    Friend WithEvents lblConcediu As KBotLabel
    Friend WithEvents txtConcediu As KBotTextBox
    Friend WithEvents lblSuspendare As KBotLabel
    Friend WithEvents txtSuspendare As KBotTextBox
    Friend WithEvents tlySubsol As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnConfirma As Button
End Class
