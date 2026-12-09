Imports KBot.Controls

' «Ordine de plata» window (slice AV02-10, a MODAL window like «Operatii contabile»: 1900 x 1000 px at 150 % = 1267 x 667 at 96 dpi): the shell. A vertical bar chooses
' the page: «OP Cod Bare» now (the Access forms OPuri and OPuri_sub); «OP Multiplu» (OPME) is added when it is built. The tree of the orders is HERE, beside the page
' (OP02-01): the page holds only the data of the order; the PDF of the order is shown over the page, the tree stays.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class OpuriForm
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
        Dim KBotNavItem1 As KBotNavItem = New KBotNavItem()
        tips = New KBotToolTip(components)
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlWork = New Panel()
        pnlHost = New Panel()
        splitPagina = New SplitContainer()
        treeOpuri = New AdvancedTreeControl()
        pnlPdf = New Panel()
        pageCodBare = New OpuriPage()
        navOpuri = New KBotNavList()
        tlyMain.SuspendLayout()
        pnlWork.SuspendLayout()
        pnlHost.SuspendLayout()
        CType(splitPagina, ComponentModel.ISupportInitialize).BeginInit()
        splitPagina.Panel1.SuspendLayout()
        splitPagina.Panel2.SuspendLayout()
        splitPagina.SuspendLayout()
        pnlPdf.SuspendLayout()
        CType(navOpuri, ComponentModel.ISupportInitialize).BeginInit()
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
        tlyMain.Size = New Size(1894, 994)
        tlyMain.TabIndex = 0
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Fill
        capBar.IconImage = My.Resources.Resources.credit_card
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = True
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(1894, 66)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Ordine de plată"
        '
        ' pnlWork
        '
        pnlWork.Controls.Add(pnlHost)
        pnlWork.Controls.Add(navOpuri)
        pnlWork.Dock = DockStyle.Fill
        pnlWork.Location = New Point(0, 66)
        pnlWork.Margin = New Padding(0)
        pnlWork.Name = "pnlWork"
        pnlWork.Padding = New Padding(10, 14, 10, 14)
        pnlWork.Size = New Size(1894, 928)
        pnlWork.TabIndex = 1
        pnlWork.Tag = "Card"
        '
        ' pnlHost
        '
        pnlHost.Controls.Add(splitPagina)
        pnlHost.Dock = DockStyle.Fill
        pnlHost.Location = New Point(199, 14)
        pnlHost.Margin = New Padding(0)
        pnlHost.Name = "pnlHost"
        pnlHost.Padding = New Padding(10, 0, 0, 0)
        pnlHost.Size = New Size(1685, 900)
        pnlHost.TabIndex = 1
        '
        ' splitPagina (the orders at the left, the data of the order at the right; the PDF of the order is shown over the right side only)
        '
        splitPagina.Dock = DockStyle.Fill
        splitPagina.FixedPanel = FixedPanel.Panel1
        splitPagina.Location = New Point(0, 0)
        splitPagina.Margin = New Padding(0)
        splitPagina.Name = "splitPagina"
        splitPagina.Panel1.Controls.Add(treeOpuri)
        splitPagina.Panel2.Controls.Add(pnlPdf)
        splitPagina.Panel2.Controls.Add(pageCodBare)
        splitPagina.Panel1MinSize = 300
        splitPagina.Panel2MinSize = 520
        splitPagina.Size = New Size(1675, 900)
        splitPagina.SplitterDistance = 495
        splitPagina.SplitterWidth = 10
        splitPagina.TabIndex = 0
        '
        ' treeOpuri (slice OP01-01: the orders by month or by supplier; the figure at the right of each row is the total)
        '
        treeOpuri.ClickOnKeyNavigation = True
        treeOpuri.Dock = DockStyle.Fill
        treeOpuri.HeaderCaption = " OPURI"
        treeOpuri.HeaderIconSize = New Size(18, 18)
        treeOpuri.HeaderLeftIcon = My.Resources.Resources.credit_card
        treeOpuri.HeaderRightIcon = My.Resources.Resources.settings__1_
        treeOpuri.HeaderRightIconTooltip = "Opțiunile arborelui:" & vbLf & "gruparea ordinelor de plată."
        treeOpuri.HeaderVisible = True
        treeOpuri.Indent = 14
        treeOpuri.LeftIconSize = New Size(16, 16)
        treeOpuri.Location = New Point(0, 0)
        treeOpuri.Margin = New Padding(0)
        treeOpuri.Name = "treeOpuri"
        treeOpuri.SearchBackColor = SystemColors.Control
        treeOpuri.SearchDefaultText = "… tastați numărul sau beneficiarul …"
        treeOpuri.SearchSeparatorColor = SystemColors.ActiveBorder
        treeOpuri.SearchSeparatorWidth = 2
        treeOpuri.SearchShow = True
        treeOpuri.Size = New Size(495, 900)
        treeOpuri.TabIndex = 0
        '
        ' pnlPdf (the PDF «Ordin de plata» shown over the data of the order; the tree stays; the viewer is made the first time a PDF is shown)
        '
        pnlPdf.Dock = DockStyle.Fill
        pnlPdf.Location = New Point(0, 0)
        pnlPdf.Margin = New Padding(0)
        pnlPdf.Name = "pnlPdf"
        pnlPdf.Size = New Size(1170, 900)
        pnlPdf.TabIndex = 1
        pnlPdf.Visible = False
        '
        ' pageCodBare
        '
        pageCodBare.Dock = DockStyle.Fill
        pageCodBare.Font = New Font("Calibri", 9F)
        pageCodBare.Location = New Point(0, 0)
        pageCodBare.Margin = New Padding(0)
        pageCodBare.Name = "pageCodBare"
        pageCodBare.Size = New Size(1170, 900)
        pageCodBare.TabIndex = 0
        '
        ' navOpuri
        '
        navOpuri.CollapseButtonSize = 14
        navOpuri.CollapseCollapsedImage = My.Resources.Resources.expand_24
        navOpuri.CollapseCorner = KBotNavCorner.BottomLeft
        navOpuri.CollapseExpandedImage = My.Resources.Resources.collapse_24
        navOpuri.Collapsible = True
        navOpuri.Dock = DockStyle.Left
        navOpuri.FlyoutDelay = 150
        navOpuri.FlyoutSlideDuration = 100
        navOpuri.ItemCornerRadius = 8
        navOpuri.ItemPadding = New Padding(0)
        KBotNavItem1.Image = My.Resources.Resources.credit_card
        KBotNavItem1.Key = "codbare"
        KBotNavItem1.Text = "OP Cod Bare"
        navOpuri.Items.Add(KBotNavItem1)
        navOpuri.Location = New Point(10, 14)
        navOpuri.Margin = New Padding(4, 4, 4, 4)
        navOpuri.Name = "navOpuri"
        navOpuri.SelectedKey = "codbare"
        navOpuri.Size = New Size(189, 900)
        navOpuri.TabIndex = 0
        '
        ' OpuriForm
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1900, 1000)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        MinimizeBox = False
        MinimumSize = New Size(1900, 1000)
        Name = "OpuriForm"
        Padding = New Padding(3, 3, 3, 3)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Ordine de plată"
        tlyMain.ResumeLayout(False)
        pnlWork.ResumeLayout(False)
        pnlHost.ResumeLayout(False)
        splitPagina.Panel1.ResumeLayout(False)
        splitPagina.Panel2.ResumeLayout(False)
        CType(splitPagina, ComponentModel.ISupportInitialize).EndInit()
        splitPagina.ResumeLayout(False)
        pnlPdf.ResumeLayout(False)
        CType(navOpuri, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlWork As Panel
    Friend WithEvents pnlHost As Panel
    Friend WithEvents splitPagina As SplitContainer
    Friend WithEvents treeOpuri As AdvancedTreeControl
    Friend WithEvents pnlPdf As Panel
    Friend WithEvents pageCodBare As OpuriPage
    Friend WithEvents navOpuri As KBotNavList
End Class
