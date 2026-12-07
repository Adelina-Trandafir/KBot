' Slice 0097-15: «Sumar Angajamente» as a modal window (it replaced the page of the ribbon).
' Every control is declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi, AutoScaleDimensions (144, 144) goes with them.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SumarAngajamenteForm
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
        sumarView = New SumarAngajamenteView()
        tlyMain.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(sumarView, 0, 1)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(1, 1)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = New Size(2098, 998)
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
        capBar.Size = New Size(2098, 66)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Sumar Angajamente"
        '
        ' sumarView
        '
        sumarView.CompactGrid = True
        sumarView.Dock = DockStyle.Fill
        sumarView.Location = New Point(0, 66)
        sumarView.Margin = New Padding(0)
        sumarView.Name = "sumarView"
        sumarView.Size = New Size(2098, 932)
        sumarView.TabIndex = 1
        '
        ' SumarAngajamenteForm
        '
        AutoScaleDimensions = New SizeF(144.0F, 144.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(2100, 1000)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(1200, 600)
        Name = "SumarAngajamenteForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Sumar Angajamente"
        tlyMain.ResumeLayout(False)
        tlyMain.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlyMain As Global.KBot.Controls.KBotTableLayoutPanel
    Friend WithEvents capBar As Global.KBot.Controls.KBotCaptionBar
    Friend WithEvents sumarView As SumarAngajamenteView
End Class
