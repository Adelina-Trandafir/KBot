Imports KBot.Controls

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SetariForm
    Inherits Global.KBot.Theming.KBotModalForm

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim KBotNavItem1 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem2 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem3 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem4 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem6 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem10 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem12 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem16 As KBotNavItem = New KBotNavItem()
        tips = New KBotToolTip(components)
        pnlRoot = New Panel()
        pnlWork = New Panel()
        viewHost = New Panel()
        navViews = New KBotNavList()
        busyBar = New KBotBusyBar()
        capBar = New KBotCaptionBar()
        pnlRoot.SuspendLayout()
        pnlWork.SuspendLayout()
        CType(navViews, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlRoot
        ' 
        pnlRoot.Controls.Add(pnlWork)
        pnlRoot.Controls.Add(busyBar)
        pnlRoot.Controls.Add(capBar)
        pnlRoot.Dock = DockStyle.Fill
        pnlRoot.Location = New Point(1, 2)
        pnlRoot.Margin = New Padding(4, 5, 4, 5)
        pnlRoot.Name = "pnlRoot"
        pnlRoot.Size = New Size(1198, 896)
        pnlRoot.TabIndex = 0
        pnlRoot.Tag = "Card"
        ' 
        ' pnlWork
        ' 
        pnlWork.Controls.Add(viewHost)
        pnlWork.Controls.Add(navViews)
        pnlWork.Dock = DockStyle.Fill
        pnlWork.Location = New Point(0, 62)
        pnlWork.Margin = New Padding(4, 5, 4, 5)
        pnlWork.Name = "pnlWork"
        pnlWork.Padding = New Padding(11, 13, 11, 13)
        pnlWork.Size = New Size(1198, 834)
        pnlWork.TabIndex = 0
        ' 
        ' viewHost
        ' 
        viewHost.Dock = DockStyle.Fill
        viewHost.Location = New Point(241, 13)
        viewHost.Margin = New Padding(4, 5, 4, 5)
        viewHost.Name = "viewHost"
        viewHost.Padding = New Padding(11, 0, 0, 0)
        viewHost.Size = New Size(946, 735)
        viewHost.TabIndex = 1
        ' 
        ' navViews
        ' 
        navViews.CollapseButtonSize = 14
        navViews.CollapseCollapsedImage = My.Resources.Resources.expand_24
        navViews.CollapseCorner = KBotNavCorner.BottomLeft
        navViews.CollapseExpandedImage = My.Resources.Resources.collapse_24
        navViews.Collapsible = True
        navViews.Dock = DockStyle.Left
        navViews.FlyoutDelay = 150
        navViews.FlyoutSlideDuration = 100
        navViews.ItemCornerRadius = 8
        navViews.ItemPadding = New Padding(0)
        KBotNavItem1.Image = My.Resources.Resources.Wefunction_Woofunction_Window_app_list_info_32
        KBotNavItem1.Key = "info"
        KBotNavItem1.Text = "Informații"
        KBotNavItem2.Image = My.Resources.Resources.settings__1_
        KBotNavItem2.Key = "aplicatie"
        KBotNavItem2.Text = "Aplicație"
        KBotNavItem16.Image = My.Resources.Resources.kbot_64
        KBotNavItem16.Key = "unitate"
        KBotNavItem16.Text = "Unitate"
        KBotNavItem3.Image = My.Resources.Resources.butonforexebug2022
        KBotNavItem3.Key = "forexe"
        KBotNavItem3.Text = "FOREXE"
        KBotNavItem12.Image = My.Resources.Resources.FX_REFRESH_32
        KBotNavItem12.Key = "multithread"
        KBotNavItem12.Text = "Descărcări multiple"
        KBotNavItem12.Visible = False
        KBotNavItem10.Image = My.Resources.Resources.binvoice
        KBotNavItem10.Key = "extrase"
        KBotNavItem10.Text = "Extrase"
        KBotNavItem4.Image = My.Resources.Resources.Papirus_Team_Papirus_Apps_Preferences_desktop_theme_24
        KBotNavItem4.Key = "tema"
        KBotNavItem4.Text = "Temă"
        KBotNavItem6.Image = My.Resources.Resources.folder_open
        KBotNavItem6.Key = "foldere"
        KBotNavItem6.Text = "Căi fișiere"
        navViews.Items.Add(KBotNavItem1)
        navViews.Items.Add(KBotNavItem2)
        navViews.Items.Add(KBotNavItem16)
        navViews.Items.Add(KBotNavItem3)
        navViews.Items.Add(KBotNavItem12)
        navViews.Items.Add(KBotNavItem10)
        navViews.Items.Add(KBotNavItem4)
        navViews.Items.Add(KBotNavItem6)
        navViews.Location = New Point(11, 13)
        navViews.Margin = New Padding(4, 5, 4, 5)
        navViews.Name = "navViews"
        navViews.SelectedKey = Nothing
        navViews.Size = New Size(230, 735)
        navViews.TabIndex = 0
        ' 
        ' busyBar
        ' 
        busyBar.Dock = DockStyle.Top
        busyBar.Location = New Point(0, 57)
        busyBar.Margin = New Padding(4, 5, 4, 5)
        busyBar.Name = "busyBar"
        busyBar.Size = New Size(1198, 5)
        busyBar.TabIndex = 2
        busyBar.TabStop = False
        ' 
        ' capBar
        ' 
        capBar.Dock = DockStyle.Top
        capBar.IconImage = My.Resources.Resources.settings__1_
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(4, 5, 4, 5)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = True
        capBar.ShowThemeButton = True
        capBar.Size = New Size(1198, 57)
        capBar.TabIndex = 3
        capBar.TabStop = False
        capBar.Text = "K-BOT — Setări"
        capBar.TintOptionButtonImage = False
        ' 
        ' SetariForm
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1900, 1000)
        Controls.Add(pnlRoot)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 5, 4, 5)
        MinimumSize = New Size(1900, 1000)
        Name = "SetariForm"
        Padding = New Padding(1, 2, 1, 2)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "K-BOT — Setări"
        pnlRoot.ResumeLayout(False)
        pnlWork.ResumeLayout(False)
        CType(navViews, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents pnlRoot As Panel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents busyBar As KBotBusyBar
    Friend WithEvents pnlWork As Panel
    Friend WithEvents navViews As KBotNavList
    Friend WithEvents viewHost As Panel
End Class
