Imports KBot.Controls

' Slice SC01-07: the two nomenclatures of «Transport cadre», only for reading.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaNomenclatoareForm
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
        Dim navTarife As KBotNavItem = New KBotNavItem()
        Dim navPersoane As KBotNavItem = New KBotNavItem()
        Dim navZile As KBotNavItem = New KBotNavItem()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        pnlPagini = New Panel()
        navNomenclatoare = New KBotNavList()
        viewTarife = New NavetaTarifeView()
        viewPersoane = New NavetaPersoaneView()
        viewZile = New NavetaZileView()
        CType(navNomenclatoare, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        pnlPagini.SuspendLayout()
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
        tlyMain.Size = New Size(1038, 628)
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
        capBar.ShowMaximize = True
        capBar.ShowMinimize = False
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(1038, 44)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Nomenclatoare transport cadre"
        '
        ' pnlCard
        '
        ' Reverse dock order: Fill first, then the top bar.
        pnlCard.Controls.Add(pnlPagini)
        pnlCard.Controls.Add(navNomenclatoare)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 44)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(8, 6, 8, 8)
        pnlCard.Size = New Size(1038, 584)
        pnlCard.TabIndex = 1
        pnlCard.Tag = "Card"
        '
        ' pnlPagini
        '
        pnlPagini.Controls.Add(viewZile)
        pnlPagini.Controls.Add(viewPersoane)
        pnlPagini.Controls.Add(viewTarife)
        pnlPagini.Dock = DockStyle.Fill
        pnlPagini.Location = New Point(8, 36)
        pnlPagini.Margin = New Padding(0)
        pnlPagini.Name = "pnlPagini"
        pnlPagini.Size = New Size(1022, 540)
        pnlPagini.TabIndex = 1
        '
        ' navNomenclatoare
        '
        navNomenclatoare.Collapsible = False
        navNomenclatoare.Dock = DockStyle.Top
        navNomenclatoare.ItemCornerRadius = 2
        navNomenclatoare.ItemGradient = 0
        navNomenclatoare.ItemPadding = New Padding(0)
        navTarife.AutoSize = True
        navTarife.Key = "tarife"
        navTarife.Text = "Rute și tarife"
        navPersoane.AutoSize = True
        navPersoane.Key = "persoane"
        navPersoane.Text = "Persoane"
        navZile.AutoSize = True
        navZile.Key = "zile"
        navZile.Text = "Zile lucrătoare"
        navNomenclatoare.Items.Add(navTarife)
        navNomenclatoare.Items.Add(navPersoane)
        navNomenclatoare.Items.Add(navZile)
        navNomenclatoare.Location = New Point(8, 6)
        navNomenclatoare.Margin = New Padding(0)
        navNomenclatoare.Name = "navNomenclatoare"
        navNomenclatoare.Orientation = KBotNavOrientation.Horizontal
        navNomenclatoare.SelectedKey = "tarife"
        navNomenclatoare.Size = New Size(1022, 30)
        navNomenclatoare.TabIndex = 0
        '
        ' viewTarife
        '
        viewTarife.Dock = DockStyle.Fill
        viewTarife.Location = New Point(0, 0)
        viewTarife.Margin = New Padding(0)
        viewTarife.Name = "viewTarife"
        viewTarife.Size = New Size(1022, 540)
        viewTarife.TabIndex = 0
        '
        ' viewPersoane
        '
        viewPersoane.Dock = DockStyle.Fill
        viewPersoane.Location = New Point(0, 0)
        viewPersoane.Margin = New Padding(0)
        viewPersoane.Name = "viewPersoane"
        viewPersoane.Size = New Size(1022, 540)
        viewPersoane.TabIndex = 1
        viewPersoane.Visible = False
        '
        ' viewZile
        '
        viewZile.Dock = DockStyle.Fill
        viewZile.Location = New Point(0, 0)
        viewZile.Margin = New Padding(0)
        viewZile.Name = "viewZile"
        viewZile.Size = New Size(1022, 540)
        viewZile.TabIndex = 2
        viewZile.Visible = False
        '
        ' NavetaNomenclatoareForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1040, 630)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(760, 460)
        Name = "NavetaNomenclatoareForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Nomenclatoare transport cadre"
        CType(navNomenclatoare, ComponentModel.ISupportInitialize).EndInit()
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        pnlPagini.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents pnlPagini As Panel
    Friend WithEvents navNomenclatoare As KBotNavList
    Friend WithEvents viewTarife As NavetaTarifeView
    Friend WithEvents viewPersoane As NavetaPersoaneView
    Friend WithEvents viewZile As NavetaZileView
End Class
