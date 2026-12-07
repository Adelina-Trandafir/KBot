Imports KBot.Controls

' Slice SC01-06. All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaPersonForm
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
        lblCnp = New KBotLabel()
        txtCnp = New KBotTextBox()
        lblNume = New KBotLabel()
        txtNume = New KBotTextBox()
        lblAdresa = New KBotLabel()
        txtAdresa = New KBotTextBox()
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
        tlyMain.Size = New Size(598, 218)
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
        capBar.Size = New Size(598, 44)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Persoană nouă"
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyCampuri)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 44)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(12, 8, 12, 6)
        pnlCard.Size = New Size(598, 122)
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
        tlyCampuri.Controls.Add(lblCnp, 0, 0)
        tlyCampuri.Controls.Add(txtCnp, 1, 0)
        tlyCampuri.Controls.Add(lblNume, 0, 1)
        tlyCampuri.Controls.Add(txtNume, 1, 1)
        tlyCampuri.Controls.Add(lblAdresa, 0, 2)
        tlyCampuri.Controls.Add(txtAdresa, 1, 2)
        tlyCampuri.Dock = DockStyle.Fill
        tlyCampuri.Location = New Point(12, 8)
        tlyCampuri.Margin = New Padding(0)
        tlyCampuri.Name = "tlyCampuri"
        tlyCampuri.RowCount = 4
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCampuri.Size = New Size(574, 108)
        tlyCampuri.TabIndex = 0
        '
        ' lblCnp
        '
        lblCnp.Dock = DockStyle.Fill
        lblCnp.Location = New Point(0, 0)
        lblCnp.Margin = New Padding(0)
        lblCnp.Name = "lblCnp"
        lblCnp.Size = New Size(220, 34)
        lblCnp.TabIndex = 0
        lblCnp.Text = "CNP"
        lblCnp.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtCnp
        '
        txtCnp.Dock = DockStyle.Fill
        txtCnp.Location = New Point(220, 3)
        txtCnp.Margin = New Padding(0, 3, 0, 3)
        txtCnp.Name = "txtCnp"
        txtCnp.Size = New Size(354, 28)
        txtCnp.TabIndex = 1
        txtCnp.MaxLength = 13
        '
        ' lblNume
        '
        lblNume.Dock = DockStyle.Fill
        lblNume.Location = New Point(0, 34)
        lblNume.Margin = New Padding(0)
        lblNume.Name = "lblNume"
        lblNume.Size = New Size(220, 34)
        lblNume.TabIndex = 2
        lblNume.Text = "Nume și prenume"
        lblNume.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtNume
        '
        txtNume.Dock = DockStyle.Fill
        txtNume.Location = New Point(220, 37)
        txtNume.Margin = New Padding(0, 3, 0, 3)
        txtNume.Name = "txtNume"
        txtNume.Size = New Size(354, 28)
        txtNume.TabIndex = 3
        txtNume.MaxLength = 255
        '
        ' lblAdresa
        '
        lblAdresa.Dock = DockStyle.Fill
        lblAdresa.Location = New Point(0, 68)
        lblAdresa.Margin = New Padding(0)
        lblAdresa.Name = "lblAdresa"
        lblAdresa.Size = New Size(220, 34)
        lblAdresa.TabIndex = 4
        lblAdresa.Text = "Adresă"
        lblAdresa.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtAdresa
        '
        txtAdresa.Dock = DockStyle.Fill
        txtAdresa.Location = New Point(220, 71)
        txtAdresa.Margin = New Padding(0, 3, 0, 3)
        txtAdresa.Name = "txtAdresa"
        txtAdresa.Size = New Size(354, 28)
        txtAdresa.TabIndex = 5
        txtAdresa.MaxLength = 255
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
        tlySubsol.Location = New Point(0, 166)
        tlySubsol.Margin = New Padding(0)
        tlySubsol.Name = "tlySubsol"
        tlySubsol.Padding = New Padding(12, 6, 12, 6)
        tlySubsol.RowCount = 1
        tlySubsol.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlySubsol.Size = New Size(598, 52)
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
        btnConfirma.Location = New Point(430, 6)
        btnConfirma.Margin = New Padding(0)
        btnConfirma.Name = "btnConfirma"
        btnConfirma.Padding = New Padding(18, 3, 18, 3)
        btnConfirma.Size = New Size(150, 40)
        btnConfirma.TabIndex = 1
        btnConfirma.Text = "Salvează"
        btnConfirma.UseVisualStyleBackColor = True
        '
        ' NavetaPersonForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(600, 220)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(520, 220)
        Name = "NavetaPersonForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Persoană nouă"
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
    Friend WithEvents lblCnp As KBotLabel
    Friend WithEvents txtCnp As KBotTextBox
    Friend WithEvents lblNume As KBotLabel
    Friend WithEvents txtNume As KBotTextBox
    Friend WithEvents lblAdresa As KBotLabel
    Friend WithEvents txtAdresa As KBotTextBox
    Friend WithEvents tlySubsol As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnConfirma As Button
End Class
