Imports KBot.Controls

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CfpSignatureForm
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
        tips = New KBotToolTip(components)
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlWork = New Panel()
        splitMain = New SplitContainer()
        splitLeft = New SplitContainer()
        graphicEditor = New KBotGraphicEditor()
        treeExplicatii = New KBotTextTree()
        tlyRight = New KBotTableLayoutPanel()
        cmbElement = New KBotComboBox()
        propElement = New PropertyGrid()
        CType(splitMain, ComponentModel.ISupportInitialize).BeginInit()
        CType(splitLeft, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        pnlWork.SuspendLayout()
        splitMain.Panel1.SuspendLayout()
        splitMain.Panel2.SuspendLayout()
        splitMain.SuspendLayout()
        splitLeft.Panel1.SuspendLayout()
        splitLeft.Panel2.SuspendLayout()
        splitLeft.SuspendLayout()
        tlyRight.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlWork, 0, 1)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(3, 3)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = New Size(1094, 714)
        tlyMain.TabIndex = 0
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Fill
        capBar.IconImage = My.Resources.Resources.settings
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = True
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(1094, 44)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Semnătura CFPP"
        '
        ' pnlWork
        '
        pnlWork.Controls.Add(splitMain)
        pnlWork.Dock = DockStyle.Fill
        pnlWork.Location = New Point(0, 44)
        pnlWork.Margin = New Padding(0)
        pnlWork.Name = "pnlWork"
        pnlWork.Padding = New Padding(10)
        pnlWork.Size = New Size(1094, 670)
        pnlWork.TabIndex = 1
        pnlWork.Tag = "Card"
        '
        ' splitMain
        '
        splitMain.Dock = DockStyle.Fill
        splitMain.Location = New Point(10, 10)
        splitMain.Margin = New Padding(0)
        splitMain.Name = "splitMain"
        splitMain.Panel1.Controls.Add(splitLeft)
        splitMain.Panel1MinSize = 400
        splitMain.Panel2.Controls.Add(tlyRight)
        splitMain.Panel2MinSize = 220
        splitMain.Size = New Size(1074, 650)
        splitMain.SplitterDistance = 780
        splitMain.SplitterWidth = 6
        splitMain.TabIndex = 0
        '
        ' splitLeft
        '
        splitLeft.Dock = DockStyle.Fill
        splitLeft.Location = New Point(0, 0)
        splitLeft.Margin = New Padding(0)
        splitLeft.Name = "splitLeft"
        splitLeft.Orientation = Orientation.Horizontal
        splitLeft.Panel1.Controls.Add(graphicEditor)
        splitLeft.Panel1MinSize = 200
        splitLeft.Panel2.Controls.Add(treeExplicatii)
        splitLeft.Panel2MinSize = 80
        splitLeft.Size = New Size(780, 650)
        splitLeft.SplitterDistance = 322
        splitLeft.SplitterWidth = 6
        splitLeft.TabIndex = 0
        '
        ' graphicEditor
        '
        graphicEditor.Dock = DockStyle.Fill
        graphicEditor.Location = New Point(0, 0)
        graphicEditor.Margin = New Padding(0)
        graphicEditor.Name = "graphicEditor"
        graphicEditor.Size = New Size(780, 322)
        graphicEditor.TabIndex = 0
        '
        ' treeExplicatii
        '
        treeExplicatii.Dock = DockStyle.Fill
        treeExplicatii.Location = New Point(0, 0)
        treeExplicatii.Margin = New Padding(0)
        treeExplicatii.Name = "treeExplicatii"
        treeExplicatii.Size = New Size(780, 144)
        treeExplicatii.TabIndex = 0
        '
        ' tlyRight
        '
        tlyRight.ColumnCount = 1
        tlyRight.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyRight.Controls.Add(cmbElement, 0, 0)
        tlyRight.Controls.Add(propElement, 0, 1)
        tlyRight.Dock = DockStyle.Fill
        tlyRight.Location = New Point(0, 0)
        tlyRight.Margin = New Padding(0)
        tlyRight.Name = "tlyRight"
        tlyRight.RowCount = 2
        tlyRight.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tlyRight.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyRight.Size = New Size(288, 650)
        tlyRight.TabIndex = 0
        '
        ' cmbElement
        '
        cmbElement.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbElement.Location = New Point(0, 6)
        cmbElement.Margin = New Padding(0)
        cmbElement.Name = "cmbElement"
        cmbElement.Size = New Size(288, 24)
        cmbElement.TabIndex = 0
        '
        ' propElement
        '
        propElement.Dock = DockStyle.Fill
        propElement.HelpVisible = True
        propElement.Location = New Point(0, 36)
        propElement.Margin = New Padding(0)
        propElement.Name = "propElement"
        propElement.PropertySort = PropertySort.Categorized
        propElement.Size = New Size(288, 614)
        propElement.TabIndex = 1
        propElement.ToolbarVisible = False
        '
        ' CfpSignatureForm
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1100, 720)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        MinimizeBox = False
        MinimumSize = New Size(900, 600)
        Name = "CfpSignatureForm"
        Padding = New Padding(3, 3, 3, 3)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Semnătura CFPP"
        tips.SetToolTipHeader(cmbElement, "Element")
        tips.SetToolTipText(cmbElement, "Alege elementul desenului ale cărui proprietăți se văd mai jos.")
        splitMain.Panel1.ResumeLayout(False)
        splitMain.Panel2.ResumeLayout(False)
        splitLeft.Panel1.ResumeLayout(False)
        splitLeft.Panel2.ResumeLayout(False)
        tlyMain.ResumeLayout(False)
        pnlWork.ResumeLayout(False)
        tlyRight.ResumeLayout(False)
        CType(splitLeft, ComponentModel.ISupportInitialize).EndInit()
        CType(splitMain, ComponentModel.ISupportInitialize).EndInit()
        splitLeft.ResumeLayout(False)
        splitMain.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlWork As Panel
    Friend WithEvents splitMain As SplitContainer
    Friend WithEvents splitLeft As SplitContainer
    Friend WithEvents graphicEditor As KBotGraphicEditor
    Friend WithEvents treeExplicatii As KBotTextTree
    Friend WithEvents tlyRight As KBotTableLayoutPanel
    Friend WithEvents cmbElement As KBotComboBox
    Friend WithEvents propElement As PropertyGrid
End Class
