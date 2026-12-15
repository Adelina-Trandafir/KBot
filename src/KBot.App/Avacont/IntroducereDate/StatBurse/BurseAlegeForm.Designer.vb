Imports KBot.Controls

' Asks for one value: a month to add, or why a new revision is made (slice BRS0-02).
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BurseAlegeForm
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
        components = New ComponentModel.Container()

        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        tlyCampuri = New KBotTableLayoutPanel()
        lblEticheta = New KBotLabel()
        pnlValoare = New Panel()
        cmbValoare = New KBotComboBox()
        txtValoare = New KBotTextBox()
        tlySubsol = New KBotTableLayoutPanel()
        btnRenunta = New Button()
        btnConfirma = New Button()

        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlCard, 0, 1)
        tlyMain.Controls.Add(tlySubsol, 0, 2)
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.RowCount = 3
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 52F))
        tlyMain.Margin = New Padding(0)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(1, 1)
        tlyMain.Name = "tlyMain"
        tlyMain.TabIndex = 0
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Fill
        capBar.Margin = New Padding(0)
        capBar.IconImage = My.Resources.Resources.cells
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = False
        capBar.ShowMinimize = False
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(400, 44)
        capBar.TabStop = False
        capBar.Text = "K-BOT — Stat burse"
        capBar.Name = "capBar"
        capBar.TabIndex = 1
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyCampuri)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Margin = New Padding(0)
        pnlCard.Padding = New Padding(8, 6, 8, 6)
        pnlCard.Tag = "Card"
        pnlCard.Name = "pnlCard"
        pnlCard.TabIndex = 2
        '
        ' tlyCampuri
        '
        tlyCampuri.Controls.Add(lblEticheta, 0, 0)
        tlyCampuri.Controls.Add(pnlValoare, 1, 0)
        tlyCampuri.ColumnCount = 2
        tlyCampuri.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 90F))
        tlyCampuri.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyCampuri.RowCount = 2
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCampuri.Margin = New Padding(0)
        tlyCampuri.AutoFitToTheme = False
        tlyCampuri.Dock = DockStyle.Fill
        tlyCampuri.Name = "tlyCampuri"
        tlyCampuri.TabIndex = 3
        '
        ' lblEticheta
        '
        lblEticheta.Dock = DockStyle.Fill
        lblEticheta.Margin = New Padding(0)
        lblEticheta.Text = "Luna"
        lblEticheta.TextAlign = ContentAlignment.MiddleLeft
        lblEticheta.Name = "lblEticheta"
        lblEticheta.TabIndex = 4
        '
        ' pnlValoare
        '
        pnlValoare.Controls.Add(cmbValoare)
        pnlValoare.Controls.Add(txtValoare)
        pnlValoare.Dock = DockStyle.Fill
        pnlValoare.Margin = New Padding(0)
        pnlValoare.Name = "pnlValoare"
        pnlValoare.TabIndex = 5
        '
        ' cmbValoare
        '
        cmbValoare.Dock = DockStyle.Fill
        cmbValoare.Margin = New Padding(0, 3, 12, 3)
        cmbValoare.Editable = False
        cmbValoare.Name = "cmbValoare"
        cmbValoare.TabIndex = 6
        '
        ' txtValoare
        '
        txtValoare.Dock = DockStyle.Fill
        txtValoare.Margin = New Padding(0, 3, 12, 3)
        txtValoare.Name = "txtValoare"
        txtValoare.TabIndex = 7
        '
        ' tlySubsol
        '
        tlySubsol.Controls.Add(btnRenunta, 0, 0)
        tlySubsol.Controls.Add(btnConfirma, 2, 0)
        tlySubsol.ColumnCount = 3
        tlySubsol.ColumnStyles.Add(New ColumnStyle())
        tlySubsol.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlySubsol.ColumnStyles.Add(New ColumnStyle())
        tlySubsol.RowCount = 1
        tlySubsol.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlySubsol.Margin = New Padding(0)
        tlySubsol.AutoFitToTheme = False
        tlySubsol.Padding = New Padding(10, 8, 6, 8)
        tlySubsol.Size = New Size(600, 52)
        tlySubsol.Dock = DockStyle.Fill
        tlySubsol.Name = "tlySubsol"
        tlySubsol.TabIndex = 8
        '
        ' btnRenunta
        '
        btnRenunta.AutoSize = True
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Margin = New Padding(0, 0, 6, 0)
        btnRenunta.Padding = New Padding(10, 0, 10, 0)
        btnRenunta.Size = New Size(100, 34)
        btnRenunta.Text = "Renunță"
        btnRenunta.UseVisualStyleBackColor = True
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.Name = "btnRenunta"
        btnRenunta.TabIndex = 9
        '
        ' btnConfirma
        '
        btnConfirma.AutoSize = True
        btnConfirma.FlatStyle = FlatStyle.Flat
        btnConfirma.Margin = New Padding(0, 0, 6, 0)
        btnConfirma.Padding = New Padding(10, 0, 10, 0)
        btnConfirma.Size = New Size(100, 34)
        btnConfirma.Text = "Confirmă"
        btnConfirma.UseVisualStyleBackColor = True
        btnConfirma.Name = "btnConfirma"
        btnConfirma.TabIndex = 10
        '
        ' BurseAlegeForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(420, 152)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(320, 152)
        Name = "BurseAlegeForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Stat burse"

        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents tlyCampuri As KBotTableLayoutPanel
    Friend WithEvents lblEticheta As KBotLabel
    Friend WithEvents pnlValoare As Panel
    Friend WithEvents cmbValoare As KBotComboBox
    Friend WithEvents txtValoare As KBotTextBox
    Friend WithEvents tlySubsol As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnConfirma As Button
End Class
