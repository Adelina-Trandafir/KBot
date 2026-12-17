' The question of the day an approved budget applies from (slice AV25-07).
'
' Every control is declared HERE, like every form in K-BOT (docs/kbot-forms-ui-convention.md). Children of pnlCard are
' added in REVERSE dock order: body (Fill) first, then the bottom bar, then the title bar.
' Drawn at 96 dpi (AutoScaleDimensions = 96); AutoScaleMode.Dpi scales it to the real screen.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FinantareDataBugetForm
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
        pnlCard = New Panel()
        tlyCorp = New KBot.Controls.KBotTableLayoutPanel()
        lblIntrebare = New Label()
        dtpData = New KBot.Controls.KBotDatePicker()
        pnlJos = New Panel()
        btnRenunta = New Button()
        btnContinua = New Button()
        capBar = New KBot.Controls.KBotCaptionBar()
        pnlCard.SuspendLayout()
        tlyCorp.SuspendLayout()
        pnlJos.SuspendLayout()
        SuspendLayout()
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyCorp)
        pnlCard.Controls.Add(pnlJos)
        pnlCard.Controls.Add(capBar)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(2, 2)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(456, 216)
        pnlCard.TabIndex = 0
        pnlCard.Tag = "Card"
        '
        ' tlyCorp
        '
        tlyCorp.ColumnCount = 2
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180F))
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyCorp.Controls.Add(lblIntrebare, 0, 0)
        tlyCorp.Controls.Add(dtpData, 0, 1)
        tlyCorp.Dock = DockStyle.Fill
        tlyCorp.Location = New Point(0, 40)
        tlyCorp.Margin = New Padding(0)
        tlyCorp.Name = "tlyCorp"
        tlyCorp.Padding = New Padding(12, 8, 12, 4)
        tlyCorp.RowCount = 3
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 68F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCorp.Size = New Size(456, 120)
        tlyCorp.TabIndex = 0
        '
        ' lblIntrebare
        '
        tlyCorp.SetColumnSpan(lblIntrebare, 2)
        lblIntrebare.Dock = DockStyle.Fill
        lblIntrebare.Location = New Point(15, 8)
        lblIntrebare.Name = "lblIntrebare"
        lblIntrebare.Size = New Size(426, 68)
        lblIntrebare.TabIndex = 0
        lblIntrebare.Text = "De la ce dată se aplică bugetul aprobat?" & vbLf & "Versiunea din K-BOT cu această dată se înlocuiește; dacă nu există, se adaugă una nouă."
        lblIntrebare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' dtpData
        '
        dtpData.Dock = DockStyle.Fill
        dtpData.Location = New Point(15, 78)
        dtpData.Margin = New Padding(3, 2, 3, 2)
        dtpData.Name = "dtpData"
        dtpData.Size = New Size(174, 32)
        dtpData.TabIndex = 1
        '
        ' pnlJos
        '
        pnlJos.Controls.Add(btnRenunta)
        pnlJos.Controls.Add(btnContinua)
        pnlJos.Dock = DockStyle.Bottom
        pnlJos.Location = New Point(0, 160)
        pnlJos.Name = "pnlJos"
        pnlJos.Padding = New Padding(12, 8, 12, 14)
        pnlJos.Size = New Size(456, 56)
        pnlJos.TabIndex = 1
        pnlJos.Tag = "Card"
        '
        ' btnRenunta
        '
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.Dock = DockStyle.Left
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Location = New Point(12, 8)
        btnRenunta.Margin = New Padding(0)
        btnRenunta.Name = "btnRenunta"
        btnRenunta.Size = New Size(104, 34)
        btnRenunta.TabIndex = 1
        btnRenunta.Text = "Renunță"
        btnRenunta.UseVisualStyleBackColor = True
        '
        ' btnContinua
        '
        btnContinua.DialogResult = DialogResult.OK
        btnContinua.Dock = DockStyle.Right
        btnContinua.FlatStyle = FlatStyle.Flat
        btnContinua.Location = New Point(344, 8)
        btnContinua.Margin = New Padding(0)
        btnContinua.Name = "btnContinua"
        btnContinua.Size = New Size(100, 34)
        btnContinua.TabIndex = 0
        btnContinua.Text = "Continuă"
        btnContinua.UseVisualStyleBackColor = True
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Top
        capBar.IconImage = Nothing
        capBar.Location = New Point(0, 0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.Size = New Size(456, 40)
        capBar.TabIndex = 2
        capBar.TabStop = False
        capBar.Text = "K-BOT — Data bugetului aprobat"
        '
        ' FinantareDataBugetForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(460, 220)
        Controls.Add(pnlCard)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FinantareDataBugetForm"
        Padding = New Padding(2)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Data bugetului aprobat"
        pnlCard.ResumeLayout(False)
        tlyCorp.ResumeLayout(False)
        pnlJos.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlCard As Panel
    Friend WithEvents capBar As Global.KBot.Controls.KBotCaptionBar
    Friend WithEvents tlyCorp As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents lblIntrebare As Label
    Friend WithEvents dtpData As Global.KBot.Controls.KBotDatePicker
    Friend WithEvents pnlJos As Panel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnContinua As Button
End Class
