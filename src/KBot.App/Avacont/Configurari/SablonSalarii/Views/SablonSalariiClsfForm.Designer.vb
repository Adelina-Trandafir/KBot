Imports KBot.Controls

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SablonSalariiClsfForm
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
        tree = New AdvancedTreeControl()
        pnlJos = New Panel()
        lblIndiciu = New Label()
        btnRenunta = New Button()
        capBar = New KBotCaptionBar()
        pnlCard.SuspendLayout()
        pnlJos.SuspendLayout()
        SuspendLayout()
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tree)
        pnlCard.Controls.Add(pnlJos)
        pnlCard.Controls.Add(capBar)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(2, 2)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(896, 896)
        pnlCard.TabIndex = 0
        pnlCard.Tag = "Card"
        '
        ' tree
        '
        tree.Dock = DockStyle.Fill
        tree.HeaderCaption = " CLASIFICAȚII"
        tree.HeaderIconSize = New Size(18, 18)
        tree.HeaderLeftIcon = My.Resources.Resources.folder_open
        tree.HeaderVisible = True
        tree.Indent = 14
        tree.LeftIconSize = New Size(16, 16)
        tree.Location = New Point(0, 66)
        tree.Margin = New Padding(0)
        tree.Name = "tree"
        tree.SearchBackColor = SystemColors.Control
        tree.SearchDefaultText = "… căutare clasificație …"
        tree.SearchSeparatorColor = SystemColors.ActiveBorder
        tree.SearchSeparatorWidth = 2
        tree.SearchShow = True
        tree.Size = New Size(896, 746)
        tree.TabIndex = 0
        '
        ' pnlJos
        '
        pnlJos.Controls.Add(lblIndiciu)
        pnlJos.Controls.Add(btnRenunta)
        pnlJos.Dock = DockStyle.Bottom
        pnlJos.Location = New Point(0, 812)
        pnlJos.Margin = New Padding(0)
        pnlJos.Name = "pnlJos"
        pnlJos.Padding = New Padding(21, 12, 21, 12)
        pnlJos.Size = New Size(896, 84)
        pnlJos.TabIndex = 1
        pnlJos.Tag = "Card"
        '
        ' lblIndiciu
        '
        lblIndiciu.AutoEllipsis = True
        lblIndiciu.Dock = DockStyle.Fill
        lblIndiciu.Location = New Point(201, 12)
        lblIndiciu.Margin = New Padding(0)
        lblIndiciu.Name = "lblIndiciu"
        lblIndiciu.Padding = New Padding(18, 0, 0, 0)
        lblIndiciu.Size = New Size(674, 60)
        lblIndiciu.TabIndex = 0
        lblIndiciu.Text = "Dublu clic pe o clasificație de pe ultimul nivel o alege."
        lblIndiciu.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnRenunta
        '
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.Dock = DockStyle.Left
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Location = New Point(21, 12)
        btnRenunta.Margin = New Padding(0)
        btnRenunta.Name = "btnRenunta"
        btnRenunta.Size = New Size(180, 60)
        btnRenunta.TabIndex = 1
        btnRenunta.Text = "Renunță"
        btnRenunta.UseVisualStyleBackColor = True
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Top
        capBar.IconImage = My.Resources.Resources.folder_open
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(896, 66)
        capBar.TabIndex = 2
        capBar.TabStop = False
        capBar.Text = "Clasificația articolului"
        '
        ' SablonSalariiClsfForm
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(900, 900)
        Controls.Add(pnlCard)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "SablonSalariiClsfForm"
        Padding = New Padding(2, 2, 2, 2)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Clasificația articolului"
        pnlCard.ResumeLayout(False)
        pnlJos.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlCard As Panel
    Friend WithEvents tree As AdvancedTreeControl
    Friend WithEvents pnlJos As Panel
    Friend WithEvents lblIndiciu As Label
    Friend WithEvents btnRenunta As Button
    Friend WithEvents capBar As KBotCaptionBar
End Class
