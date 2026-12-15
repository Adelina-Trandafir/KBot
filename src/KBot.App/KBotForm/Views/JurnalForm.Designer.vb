' Slice 0089-05: «Jurnal activitate» as a modal window (a trial; it was the page JurnalPage).
' Every control is declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi, AutoScaleDimensions (144, 144) goes with them.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class JurnalForm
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

    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        tlyMain = New Global.KBot.Controls.KBotTableLayoutPanel()
        capBar = New Global.KBot.Controls.KBotCaptionBar()
        jurnalView = New SetariJurnalView()
        tlyMain.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(jurnalView, 0, 1)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(1, 1)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = New Size(1048, 998)
        tlyMain.TabIndex = 0
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Fill
        capBar.IconImage = My.Resources.Resources.kbot_64
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = True
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(1048, 66)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Jurnal activitate"
        '
        ' jurnalView
        '
        jurnalView.Dock = DockStyle.Fill
        jurnalView.Location = New Point(0, 66)
        jurnalView.Margin = New Padding(0)
        jurnalView.Name = "jurnalView"
        jurnalView.Size = New Size(1048, 932)
        jurnalView.TabIndex = 1
        '
        ' JurnalForm
        '
        AutoScaleDimensions = New SizeF(144.0F, 144.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1050, 1000)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(800, 600)
        Name = "JurnalForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Jurnal activitate"
        tlyMain.ResumeLayout(False)
        tlyMain.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlyMain As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents capBar As Global.KBot.Controls.KBotCaptionBar
    Friend WithEvents jurnalView As SetariJurnalView
End Class
