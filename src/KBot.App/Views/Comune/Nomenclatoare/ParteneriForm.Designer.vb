Imports KBot.Controls

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ParteneriForm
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
        Dim KBotNavItem2 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem3 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem4 As KBotNavItem = New KBotNavItem()
        tips = New KBotToolTip(components)
        filterMenu = New KBotDropDownMenu(components)
        txtCod = New KBotTextField()
        txtCodFiscal = New KBotTextField()
        txtAdresa = New KBotTextField()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        tlyBody = New KBotTableLayoutPanel()
        tlyLeft = New KBotTableLayoutPanel()
        tree = New AdvancedTreeControl()
        tlyDetalii = New KBotTableLayoutPanel()
        lblCod = New Label()
        lblCodFiscal = New Label()
        lblDenumire = New Label()
        txtDenumire = New KBotTextField()
        lblAdresa = New Label()
        chkAscuns = New CheckBox()
        lblFurnizor = New Label()
        navDetalii = New KBotNavList()
        pnlViews = New Panel()
        viewConturi = New ParteneriConturiView()
        viewCoduri = New ParteneriCoduriView()
        viewSolduri = New ParteneriSolduriView()
        viewBeneficiari = New ParteneriBeneficiariView()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        tlyBody.SuspendLayout()
        tlyLeft.SuspendLayout()
        tlyDetalii.SuspendLayout()
        pnlViews.SuspendLayout()
        CType(navDetalii, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtCod
        ' 
        txtCod.BackColor = Color.Transparent
        txtCod.Dock = DockStyle.Left
        txtCod.Font = New Font("Calibri", 10F)
        txtCod.Location = New Point(255, 4)
        txtCod.Margin = New Padding(0, 4, 0, 4)
        txtCod.MaxLength = 50
        txtCod.Name = "txtCod"
        txtCod.Size = New Size(300, 41)
        txtCod.TabIndex = 1
        txtCod.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipText(txtCod, "Unic în unitate. La «Adăugare» se propune următorul cod numeric liber.")
        ' 
        ' txtCodFiscal
        ' 
        txtCodFiscal.BackColor = Color.Transparent
        txtCodFiscal.Dock = DockStyle.Fill
        txtCodFiscal.Font = New Font("Calibri", 10F)
        txtCodFiscal.Location = New Point(255, 53)
        txtCodFiscal.Margin = New Padding(0, 4, 0, 4)
        txtCodFiscal.Name = "txtCodFiscal"
        txtCodFiscal.Size = New Size(564, 41)
        txtCodFiscal.TabIndex = 5
        txtCodFiscal.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipHeader(txtCodFiscal, "Cod fiscal")
        tips.SetToolTipText(txtCodFiscal, "La ieșirea din câmp (sau Enter) se caută codul la ANAF și se completează denumirea și adresa." & vbLf & "Un cod fiscal poate avea un singur partener.")
        ' 
        ' txtAdresa
        ' 
        txtAdresa.BackColor = Color.Transparent
        txtAdresa.Dock = DockStyle.Fill
        txtAdresa.Font = New Font("Calibri", 10F)
        txtAdresa.Location = New Point(255, 151)
        txtAdresa.Margin = New Padding(0, 4, 0, 4)
        txtAdresa.Name = "txtAdresa"
        txtAdresa.Size = New Size(564, 41)
        txtAdresa.TabIndex = 9
        txtAdresa.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipText(txtAdresa, "Adresa partenerului; se completează de la ANAF după codul fiscal.")
        ' 
        ' tlyMain
        ' 
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlCard, 0, 1)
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
        capBar.IconImage = My.Resources.Resources.binvoice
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
        capBar.Text = "K-BOT — Adăugare / editare parteneri"
        ' 
        ' pnlCard
        ' 
        pnlCard.Controls.Add(tlyBody)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 66)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(12, 9, 12, 9)
        pnlCard.Size = New Size(1894, 928)
        pnlCard.TabIndex = 1
        pnlCard.Tag = "Card"
        ' 
        ' tlyBody
        ' 
        tlyBody.ColumnCount = 2
        tlyBody.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42F))
        tlyBody.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 58F))
        tlyBody.Controls.Add(tlyLeft, 0, 0)
        tlyBody.Controls.Add(tlyDetalii, 1, 0)
        tlyBody.Dock = DockStyle.Fill
        tlyBody.Location = New Point(12, 9)
        tlyBody.Margin = New Padding(0)
        tlyBody.Name = "tlyBody"
        tlyBody.RowCount = 1
        tlyBody.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyBody.Size = New Size(1870, 910)
        tlyBody.TabIndex = 0
        ' 
        ' tlyLeft
        ' 
        tlyLeft.ColumnCount = 1
        tlyLeft.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyLeft.Controls.Add(tree, 0, 0)
        tlyLeft.Dock = DockStyle.Fill
        tlyLeft.Location = New Point(0, 0)
        tlyLeft.Margin = New Padding(0, 0, 15, 0)
        tlyLeft.Name = "tlyLeft"
        tlyLeft.RowCount = 1
        tlyLeft.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyLeft.Size = New Size(578, 752)
        tlyLeft.TabIndex = 0
        ' 
        ' tree
        ' 
        tree.ClickOnKeyNavigation = True
        tree.Dock = DockStyle.Fill
        tree.HeaderCaption = " PARTENERI"
        tree.HeaderIconSize = New Size(18, 18)
        tree.HeaderLeftIcon = My.Resources.Resources.folder_open
        tree.HeaderRightIcon = My.Resources.Resources.settings__1_
        tree.HeaderRightIconTooltip = "Filtrează lista: Furnizori, Parteneri sau Persoane fizice."
        tree.HeaderVisible = True
        tree.Location = New Point(0, 0)
        tree.Margin = New Padding(0)
        tree.Name = "tree"
        tree.RightTextColumn = 110
        tree.SearchDefaultText = "… tastați o parte din cod, din denumire sau din codul fiscal …"
        tree.SearchShow = True
        tree.Size = New Size(578, 752)
        tree.TabIndex = 0
        '
        ' tlyDetalii
        '
        tlyDetalii.ColumnCount = 2
        tlyDetalii.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 255F))
        tlyDetalii.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyDetalii.Controls.Add(lblCod, 0, 0)
        tlyDetalii.Controls.Add(txtCod, 1, 0)
        tlyDetalii.Controls.Add(lblCodFiscal, 0, 1)
        tlyDetalii.Controls.Add(txtCodFiscal, 1, 1)
        tlyDetalii.Controls.Add(lblDenumire, 0, 2)
        tlyDetalii.Controls.Add(txtDenumire, 1, 2)
        tlyDetalii.Controls.Add(lblAdresa, 0, 3)
        tlyDetalii.Controls.Add(txtAdresa, 1, 3)
        tlyDetalii.Controls.Add(chkAscuns, 1, 4)
        tlyDetalii.Controls.Add(lblFurnizor, 0, 5)
        tlyDetalii.Controls.Add(navDetalii, 0, 6)
        tlyDetalii.Controls.Add(pnlViews, 0, 7)
        tlyDetalii.Dock = DockStyle.Fill
        tlyDetalii.Location = New Point(593, 0)
        tlyDetalii.Margin = New Padding(0)
        tlyDetalii.Name = "tlyDetalii"
        tlyDetalii.RowCount = 8
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 49F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 49F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 49F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 49F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Absolute, 45F))
        tlyDetalii.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyDetalii.Size = New Size(819, 752)
        tlyDetalii.TabIndex = 1
        '
        ' lblFurnizor
        '
        tlyDetalii.SetColumnSpan(lblFurnizor, 2)
        lblFurnizor.Dock = DockStyle.Fill
        lblFurnizor.Location = New Point(0, 226)
        lblFurnizor.Margin = New Padding(0)
        lblFurnizor.Name = "lblFurnizor"
        lblFurnizor.Size = New Size(819, 34)
        lblFurnizor.TabIndex = 11
        lblFurnizor.TextAlign = ContentAlignment.MiddleLeft
        '
        ' navDetalii
        '
        tlyDetalii.SetColumnSpan(navDetalii, 2)
        navDetalii.Dock = DockStyle.Fill
        navDetalii.FooterBorderVisible = False
        navDetalii.IconSize = 16
        navDetalii.ItemCornerRadius = 2
        navDetalii.ItemPadding = New Padding(3)
        KBotNavItem1.AutoSize = True
        KBotNavItem1.Image = My.Resources.Resources.credit_card
        KBotNavItem1.Key = "conturi"
        KBotNavItem1.Text = "Conturi"
        KBotNavItem2.AutoSize = True
        KBotNavItem2.Image = My.Resources.Resources.table
        KBotNavItem2.Key = "coduri"
        KBotNavItem2.Text = "Coduri angajament"
        KBotNavItem3.AutoSize = True
        KBotNavItem3.Image = My.Resources.Resources.cells
        KBotNavItem3.Key = "solduri"
        KBotNavItem3.Text = "Solduri inițiale"
        KBotNavItem4.AutoSize = True
        KBotNavItem4.Image = My.Resources.Resources.folder_open
        KBotNavItem4.Key = "beneficiari"
        KBotNavItem4.Text = "Beneficiari"
        navDetalii.Items.Add(KBotNavItem1)
        navDetalii.Items.Add(KBotNavItem2)
        navDetalii.Items.Add(KBotNavItem3)
        navDetalii.Items.Add(KBotNavItem4)
        navDetalii.Location = New Point(0, 260)
        navDetalii.Margin = New Padding(0)
        navDetalii.Name = "navDetalii"
        navDetalii.Orientation = KBotNavOrientation.Horizontal
        navDetalii.SelectedKey = "conturi"
        navDetalii.Size = New Size(819, 45)
        navDetalii.TabIndex = 12
        '
        ' pnlViews
        '
        pnlViews.Controls.Add(viewBeneficiari)
        pnlViews.Controls.Add(viewSolduri)
        pnlViews.Controls.Add(viewCoduri)
        pnlViews.Controls.Add(viewConturi)
        tlyDetalii.SetColumnSpan(pnlViews, 2)
        pnlViews.Dock = DockStyle.Fill
        pnlViews.Location = New Point(0, 305)
        pnlViews.Margin = New Padding(0)
        pnlViews.Name = "pnlViews"
        pnlViews.Size = New Size(819, 447)
        pnlViews.TabIndex = 13
        ' 
        ' lblCod
        ' 
        lblCod.Dock = DockStyle.Fill
        lblCod.Location = New Point(0, 0)
        lblCod.Margin = New Padding(0)
        lblCod.Name = "lblCod"
        lblCod.Size = New Size(255, 49)
        lblCod.TabIndex = 0
        lblCod.Text = "Cod partener *"
        lblCod.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblCodFiscal
        ' 
        lblCodFiscal.Dock = DockStyle.Fill
        lblCodFiscal.Location = New Point(0, 49)
        lblCodFiscal.Margin = New Padding(0)
        lblCodFiscal.Name = "lblCodFiscal"
        lblCodFiscal.Size = New Size(255, 49)
        lblCodFiscal.TabIndex = 4
        lblCodFiscal.Text = "Cod fiscal *"
        lblCodFiscal.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDenumire
        ' 
        lblDenumire.Dock = DockStyle.Fill
        lblDenumire.Location = New Point(0, 98)
        lblDenumire.Margin = New Padding(0)
        lblDenumire.Name = "lblDenumire"
        lblDenumire.Size = New Size(255, 49)
        lblDenumire.TabIndex = 6
        lblDenumire.Text = "Denumire partener *"
        lblDenumire.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtDenumire
        ' 
        txtDenumire.BackColor = Color.Transparent
        txtDenumire.Dock = DockStyle.Fill
        txtDenumire.Font = New Font("Calibri", 10F)
        txtDenumire.Location = New Point(255, 102)
        txtDenumire.Margin = New Padding(0, 4, 0, 4)
        txtDenumire.Name = "txtDenumire"
        txtDenumire.Size = New Size(564, 41)
        txtDenumire.TabIndex = 7
        txtDenumire.TextPadding = New Padding(8, 0, 8, 0)
        ' 
        ' lblAdresa
        ' 
        lblAdresa.Dock = DockStyle.Fill
        lblAdresa.Location = New Point(0, 147)
        lblAdresa.Margin = New Padding(0)
        lblAdresa.Name = "lblAdresa"
        lblAdresa.Size = New Size(255, 49)
        lblAdresa.TabIndex = 8
        lblAdresa.Text = "Adresa"
        lblAdresa.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' chkAscuns
        ' 
        chkAscuns.AutoSize = True
        chkAscuns.FlatStyle = FlatStyle.Flat
        chkAscuns.Location = New Point(255, 196)
        chkAscuns.Margin = New Padding(0)
        chkAscuns.Name = "chkAscuns"
        chkAscuns.Size = New Size(307, 26)
        chkAscuns.TabIndex = 10
        chkAscuns.Text = "Partener ascuns (nu mai apare în liste)"
        '
        ' viewConturi
        '
        viewConturi.Dock = DockStyle.Fill
        viewConturi.Location = New Point(0, 0)
        viewConturi.Margin = New Padding(0)
        viewConturi.Name = "viewConturi"
        viewConturi.Size = New Size(819, 447)
        viewConturi.TabIndex = 0
        viewConturi.Visible = True
        '
        ' viewCoduri
        '
        viewCoduri.Dock = DockStyle.Fill
        viewCoduri.Location = New Point(0, 0)
        viewCoduri.Margin = New Padding(0)
        viewCoduri.Name = "viewCoduri"
        viewCoduri.Size = New Size(819, 447)
        viewCoduri.TabIndex = 1
        viewCoduri.Visible = False
        '
        ' viewSolduri
        '
        viewSolduri.Dock = DockStyle.Fill
        viewSolduri.Location = New Point(0, 0)
        viewSolduri.Margin = New Padding(0)
        viewSolduri.Name = "viewSolduri"
        viewSolduri.Size = New Size(819, 447)
        viewSolduri.TabIndex = 2
        viewSolduri.Visible = False
        '
        ' viewBeneficiari
        '
        viewBeneficiari.Dock = DockStyle.Fill
        viewBeneficiari.Location = New Point(0, 0)
        viewBeneficiari.Margin = New Padding(0)
        viewBeneficiari.Name = "viewBeneficiari"
        viewBeneficiari.Size = New Size(819, 447)
        viewBeneficiari.TabIndex = 3
        viewBeneficiari.Visible = False
        ' 
        ' ParteneriForm
        ' 
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1900, 1000)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        KeyPreview = True
        Margin = New Padding(4)
        MinimizeBox = False
        MinimumSize = New Size(1900, 1000)
        Name = "ParteneriForm"
        Padding = New Padding(3, 3, 3, 3)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Adăugare / editare parteneri"
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        tlyBody.ResumeLayout(False)
        tlyLeft.ResumeLayout(False)
        pnlViews.ResumeLayout(False)
        CType(navDetalii, ComponentModel.ISupportInitialize).EndInit()
        tlyDetalii.ResumeLayout(False)
        tlyDetalii.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Private WithEvents filterMenu As KBotDropDownMenu
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents tlyBody As KBotTableLayoutPanel
    Friend WithEvents tlyLeft As KBotTableLayoutPanel
    Friend WithEvents tree As AdvancedTreeControl
    Friend WithEvents tlyDetalii As KBotTableLayoutPanel
    Friend WithEvents lblCod As Label
    Friend WithEvents txtCod As KBotTextField
    Friend WithEvents lblCodFiscal As Label
    Friend WithEvents txtCodFiscal As KBotTextField
    Friend WithEvents lblDenumire As Label
    Friend WithEvents txtDenumire As KBotTextField
    Friend WithEvents lblAdresa As Label
    Friend WithEvents txtAdresa As KBotTextField
    Friend WithEvents chkAscuns As CheckBox
    Friend WithEvents lblFurnizor As Label
    Friend WithEvents navDetalii As KBotNavList
    Friend WithEvents pnlViews As Panel
    Friend WithEvents viewConturi As ParteneriConturiView
    Friend WithEvents viewCoduri As ParteneriCoduriView
    Friend WithEvents viewSolduri As ParteneriSolduriView
    Friend WithEvents viewBeneficiari As ParteneriBeneficiariView
End Class
