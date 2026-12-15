Imports KBot.Controls

' Slice SC01-06. All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaApprovalForm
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
        lblHotarare = New KBotLabel()
        txtHotarare = New KBotTextBox()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        tlyCampuri.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlCard, 0, 1)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(1, 1)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = New Size(598, 150)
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
        capBar.Text = "K-BOT — Închide luna"
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyCampuri)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 44)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(12, 8, 12, 6)
        pnlCard.Size = New Size(598, 54)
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
        tlyCampuri.Controls.Add(lblHotarare, 0, 0)
        tlyCampuri.Controls.Add(txtHotarare, 1, 0)
        tlyCampuri.Dock = DockStyle.Fill
        tlyCampuri.Location = New Point(12, 8)
        tlyCampuri.Margin = New Padding(0)
        tlyCampuri.Name = "tlyCampuri"
        tlyCampuri.RowCount = 2
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyCampuri.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCampuri.Size = New Size(574, 40)
        tlyCampuri.TabIndex = 0
        '
        ' lblHotarare
        '
        lblHotarare.Dock = DockStyle.Fill
        lblHotarare.Location = New Point(0, 0)
        lblHotarare.Margin = New Padding(0)
        lblHotarare.Name = "lblHotarare"
        lblHotarare.Size = New Size(220, 34)
        lblHotarare.TabIndex = 0
        lblHotarare.Text = "Hotărârea CA — număr și dată"
        lblHotarare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtHotarare
        '
        txtHotarare.Dock = DockStyle.Fill
        txtHotarare.Location = New Point(220, 3)
        txtHotarare.Margin = New Padding(0, 3, 0, 3)
        txtHotarare.Name = "txtHotarare"
        txtHotarare.TextPadding = New Padding(8, 0, 8, 0)
        txtHotarare.Size = New Size(354, 28)
        txtHotarare.TabIndex = 1
        txtHotarare.MaxLength = 200
        '
        ' NavetaApprovalForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(600, 100)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(520, 100)
        Name = "NavetaApprovalForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Închide luna"
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        tlyCampuri.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents tlyCampuri As KBotTableLayoutPanel
    Friend WithEvents lblHotarare As KBotLabel
    Friend WithEvents txtHotarare As KBotTextBox
End Class
