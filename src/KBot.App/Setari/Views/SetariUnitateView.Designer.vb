Imports KBot.Controls

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SetariUnitateView
    Inherits Global.KBot.Theming.KBotThemedUserControl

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
        Dim KBotNavItem1 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem2 As KBotNavItem = New KBotNavItem()
        navPagini = New KBotNavList()
        pnlDate = New Panel()
        splitUnitate = New SplitContainer()
        pnlDateHost = New Panel()
        lblDate = New Label()
        pnlConturiHost = New Panel()
        lblConturi = New Label()
        pnlSemnare = New Panel()
        CType(navPagini, ComponentModel.ISupportInitialize).BeginInit()
        pnlDate.SuspendLayout()
        CType(splitUnitate, ComponentModel.ISupportInitialize).BeginInit()
        splitUnitate.Panel1.SuspendLayout()
        splitUnitate.Panel2.SuspendLayout()
        splitUnitate.SuspendLayout()
        SuspendLayout()
        '
        ' navPagini (slice 0114-32: «Date unitate» | «Semnare DDF»)
        '
        navPagini.Dock = DockStyle.Top
        navPagini.ItemCornerRadius = 8
        navPagini.ItemPadding = New Padding(6)
        KBotNavItem1.Image = My.Resources.Resources.kbot_64
        KBotNavItem1.Key = "date"
        KBotNavItem1.Text = "Date unitate"
        KBotNavItem2.Image = My.Resources.Resources.Umut_Pulat_Tulliana_2_File_locked_32
        KBotNavItem2.Key = "semnareddf"
        KBotNavItem2.Text = "Semnare DDF"
        navPagini.Items.Add(KBotNavItem1)
        navPagini.Items.Add(KBotNavItem2)
        navPagini.Location = New Point(0, 0)
        navPagini.Margin = New Padding(0)
        navPagini.Name = "navPagini"
        navPagini.Orientation = KBotNavOrientation.Horizontal
        navPagini.SelectedKey = Nothing
        navPagini.Size = New Size(1200, 60)
        navPagini.TabIndex = 0
        '
        ' pnlDate
        '
        pnlDate.Controls.Add(splitUnitate)
        pnlDate.Dock = DockStyle.Fill
        pnlDate.Location = New Point(0, 60)
        pnlDate.Margin = New Padding(0)
        pnlDate.Name = "pnlDate"
        pnlDate.Size = New Size(1200, 580)
        pnlDate.TabIndex = 1
        '
        ' splitUnitate (slice 0114-32: the data of the unit on top, its accounts under them)
        '
        splitUnitate.Dock = DockStyle.Fill
        splitUnitate.Location = New Point(0, 0)
        splitUnitate.Margin = New Padding(0)
        splitUnitate.Name = "splitUnitate"
        splitUnitate.Orientation = Orientation.Horizontal
        splitUnitate.Panel1.Controls.Add(pnlDateHost)
        splitUnitate.Panel1.Controls.Add(lblDate)
        splitUnitate.FixedPanel = FixedPanel.Panel1
        splitUnitate.Panel1MinSize = 230
        splitUnitate.Panel2.Controls.Add(pnlConturiHost)
        splitUnitate.Panel2.Controls.Add(lblConturi)
        splitUnitate.Panel2MinSize = 140
        splitUnitate.Size = New Size(1200, 580)
        splitUnitate.SplitterDistance = 250
        splitUnitate.SplitterWidth = 6
        splitUnitate.TabIndex = 0
        '
        ' pnlDateHost
        '
        pnlDateHost.Dock = DockStyle.Fill
        pnlDateHost.Location = New Point(0, 34)
        pnlDateHost.Margin = New Padding(0)
        pnlDateHost.Name = "pnlDateHost"
        pnlDateHost.Size = New Size(1200, 326)
        pnlDateHost.TabIndex = 1
        '
        ' lblDate
        '
        lblDate.Dock = DockStyle.Top
        lblDate.Font = New Font("Segoe UI Semibold", 10.5F)
        lblDate.Location = New Point(0, 0)
        lblDate.Margin = New Padding(0)
        lblDate.Name = "lblDate"
        lblDate.Padding = New Padding(2, 0, 0, 0)
        lblDate.Size = New Size(1200, 34)
        lblDate.TabIndex = 0
        lblDate.Text = "Date unitate"
        lblDate.TextAlign = ContentAlignment.MiddleLeft
        '
        ' pnlConturiHost
        '
        pnlConturiHost.Dock = DockStyle.Fill
        pnlConturiHost.Location = New Point(0, 34)
        pnlConturiHost.Margin = New Padding(0)
        pnlConturiHost.Name = "pnlConturiHost"
        pnlConturiHost.Size = New Size(1200, 180)
        pnlConturiHost.TabIndex = 1
        '
        ' lblConturi
        '
        lblConturi.Dock = DockStyle.Top
        lblConturi.Font = New Font("Segoe UI Semibold", 10.5F)
        lblConturi.Location = New Point(0, 0)
        lblConturi.Margin = New Padding(0)
        lblConturi.Name = "lblConturi"
        lblConturi.Padding = New Padding(2, 0, 0, 0)
        lblConturi.Size = New Size(1200, 34)
        lblConturi.TabIndex = 0
        lblConturi.Text = "Conturi unitate"
        lblConturi.TextAlign = ContentAlignment.MiddleLeft
        '
        ' pnlSemnare (the page «Semnare DDF», built at the first click on its tab)
        '
        pnlSemnare.Dock = DockStyle.Fill
        pnlSemnare.Location = New Point(0, 60)
        pnlSemnare.Margin = New Padding(0)
        pnlSemnare.Name = "pnlSemnare"
        pnlSemnare.Size = New Size(1200, 580)
        pnlSemnare.TabIndex = 2
        pnlSemnare.Visible = False
        '
        ' SetariUnitateView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(pnlSemnare)
        Controls.Add(pnlDate)
        Controls.Add(navPagini)
        Name = "SetariUnitateView"
        Size = New Size(1200, 640)
        CType(navPagini, ComponentModel.ISupportInitialize).EndInit()
        splitUnitate.Panel1.ResumeLayout(False)
        splitUnitate.Panel2.ResumeLayout(False)
        CType(splitUnitate, ComponentModel.ISupportInitialize).EndInit()
        splitUnitate.ResumeLayout(False)
        pnlDate.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents navPagini As KBotNavList
    Friend WithEvents pnlDate As Panel
    Friend WithEvents splitUnitate As SplitContainer
    Friend WithEvents pnlDateHost As Panel
    Friend WithEvents lblDate As Label
    Friend WithEvents pnlConturiHost As Panel
    Friend WithEvents lblConturi As Label
    Friend WithEvents pnlSemnare As Panel
End Class
