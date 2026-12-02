<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class VerconSfpView
    Inherits Global.KBot.Theming.KBotThemedUserControl

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim lblCode As Label = New Label()
        Dim lblLabel As Label = New Label()
        Dim lblReport As Label = New Label()
        Dim lblParent As Label = New Label()
        Dim lblOptionHint As Label = New Label()
        Dim tlyMain As KBotTableLayoutPanel = New KBotTableLayoutPanel()
        Dim splitCatalog As SplitContainer = New SplitContainer()
        Dim tlyTree As KBotTableLayoutPanel = New KBotTableLayoutPanel()
        Dim tlyEditor As KBotTableLayoutPanel = New KBotTableLayoutPanel()
        Dim tlyAdd As KBotTableLayoutPanel = New KBotTableLayoutPanel()
        Dim tlyActions As KBotTableLayoutPanel = New KBotTableLayoutPanel()
        treeNodes = New AdvancedTreeControl()
        tlyDetails = New KBotTableLayoutPanel()
        txtNewCode = New KBotTextField()
        txtCode = New TextBox()
        txtLabel = New KBotTextField()
        txtReport = New KBotTextField()
        cmbParent = New KBotComboBox()
        chkChildren = New KBotCheckBox()
        chkVisible = New KBotCheckBox()
        gridOptions = New AdminDataView()
        lblState = New Label()
        btnAddNode = New KBotButton()
        btnRead = New KBotButton()
        btnSave = New KBotButton()
        tlyMain.SuspendLayout()
        CType(splitCatalog, ComponentModel.ISupportInitialize).BeginInit()
        splitCatalog.Panel1.SuspendLayout()
        splitCatalog.Panel2.SuspendLayout()
        splitCatalog.SuspendLayout()
        tlyTree.SuspendLayout()
        tlyEditor.SuspendLayout()
        tlyAdd.SuspendLayout()
        tlyDetails.SuspendLayout()
        tlyActions.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(splitCatalog, 0, 0)
        tlyMain.Controls.Add(tlyActions, 0, 1)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Padding = New Padding(10)
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        '
        ' splitCatalog
        '
        splitCatalog.Dock = DockStyle.Fill
        splitCatalog.Location = New Point(0, 0)
        splitCatalog.Margin = New Padding(0)
        splitCatalog.Name = "splitCatalog"
        splitCatalog.Panel1.Controls.Add(tlyTree)
        splitCatalog.Panel2.Controls.Add(tlyEditor)
        splitCatalog.Size = New Size(942, 455)
        splitCatalog.Panel1MinSize = 166
        splitCatalog.Panel2MinSize = 200
        splitCatalog.SplitterWidth = 6
        splitCatalog.SplitterDistance = 290
        splitCatalog.TabIndex = 0
        '
        ' tlyTree
        '
        tlyTree.AutoFitToTheme = False
        tlyTree.ColumnCount = 1
        tlyTree.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyTree.Controls.Add(tlyAdd, 0, 0)
        tlyTree.Controls.Add(treeNodes, 0, 1)
        tlyTree.Dock = DockStyle.Fill
        tlyTree.Location = New Point(0, 0)
        tlyTree.Margin = New Padding(0)
        tlyTree.Name = "tlyTree"
        tlyTree.RowCount = 2
        tlyTree.RowStyles.Add(New RowStyle(SizeType.Absolute, 39F))
        tlyTree.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyTree.Size = New Size(290, 455)
        tlyTree.TabIndex = 0
        '
        ' tlyEditor
        '
        tlyEditor.AutoFitToTheme = False
        tlyEditor.ColumnCount = 1
        tlyEditor.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyEditor.Controls.Add(lblState, 0, 0)
        tlyEditor.Controls.Add(tlyDetails, 0, 1)
        tlyEditor.Dock = DockStyle.Fill
        tlyEditor.Location = New Point(0, 0)
        tlyEditor.Margin = New Padding(0)
        tlyEditor.Name = "tlyEditor"
        tlyEditor.RowCount = 2
        tlyEditor.RowStyles.Add(New RowStyle(SizeType.Absolute, 39F))
        tlyEditor.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyEditor.Size = New Size(646, 455)
        tlyEditor.TabIndex = 0
        '
        ' tlyAdd
        '
        tlyAdd.ColumnCount = 2
        tlyAdd.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyAdd.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 112F))
        tlyAdd.Controls.Add(txtNewCode, 0, 0)
        tlyAdd.Controls.Add(btnAddNode, 1, 0)
        tlyAdd.Dock = DockStyle.Fill
        tlyAdd.Margin = New Padding(0)
        tlyAdd.RowCount = 1
        tlyAdd.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        '
        ' txtNewCode
        '
        txtNewCode.Dock = DockStyle.Fill
        txtNewCode.PlaceholderText = "Cod nod nou"
        txtNewCode.TextPadding = New Padding(8, 0, 8, 0)
        '
        ' btnAddNode
        '
        btnAddNode.Dock = DockStyle.Fill
        btnAddNode.Text = "Adaugă nod"
        '
        ' lblState
        '
        lblState.Dock = DockStyle.Fill
        lblState.Text = "Catalog comun · AVACONT_COMUN"
        lblState.TextAlign = ContentAlignment.MiddleLeft
        '
        ' treeNodes
        '
        treeNodes.ClickOnKeyNavigation = True
        treeNodes.Dock = DockStyle.Fill
        treeNodes.HeaderCaption = "Tipul raportului"
        treeNodes.HeaderRightIcon = AdminIcons.Get("tree_options")
        treeNodes.HeaderRightIconTooltip = "Opțiuni de afișare"
        treeNodes.HeaderSearchIcon = AdminIcons.Get("search")
        treeNodes.HeaderSearchIconTooltip = "Caută în arbore"
        treeNodes.HeaderVisible = True
        treeNodes.RepositionBetweenNodes = True
        treeNodes.RepositionByDND = True
        treeNodes.SearchShow = True
        '
        ' tlyDetails
        '
        tlyDetails.ColumnCount = 4
        tlyDetails.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 91F))
        tlyDetails.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyDetails.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 87F))
        tlyDetails.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlyDetails.Controls.Add(lblCode, 0, 0)
        tlyDetails.Controls.Add(txtCode, 1, 0)
        tlyDetails.Controls.Add(lblReport, 2, 0)
        tlyDetails.Controls.Add(txtReport, 3, 0)
        tlyDetails.Controls.Add(lblLabel, 0, 1)
        tlyDetails.Controls.Add(txtLabel, 1, 1)
        tlyDetails.Controls.Add(lblParent, 0, 2)
        tlyDetails.Controls.Add(cmbParent, 1, 2)
        tlyDetails.Controls.Add(chkChildren, 2, 3)
        tlyDetails.Controls.Add(chkVisible, 0, 3)
        tlyDetails.Controls.Add(gridOptions, 0, 4)
        tlyDetails.Controls.Add(lblOptionHint, 0, 5)
        tlyDetails.SetColumnSpan(txtLabel, 3)
        tlyDetails.SetColumnSpan(cmbParent, 3)
        tlyDetails.SetColumnSpan(chkChildren, 2)
        tlyDetails.SetColumnSpan(chkVisible, 2)
        tlyDetails.SetColumnSpan(gridOptions, 4)
        tlyDetails.SetColumnSpan(lblOptionHint, 4)
        tlyDetails.Dock = DockStyle.Fill
        tlyDetails.Margin = New Padding(8, 3, 0, 3)
        tlyDetails.RowCount = 6
        tlyDetails.RowStyles.Add(New RowStyle(SizeType.Absolute, 33F))
        tlyDetails.RowStyles.Add(New RowStyle(SizeType.Absolute, 33F))
        tlyDetails.RowStyles.Add(New RowStyle(SizeType.Absolute, 33F))
        tlyDetails.RowStyles.Add(New RowStyle(SizeType.Absolute, 33F))
        tlyDetails.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyDetails.RowStyles.Add(New RowStyle(SizeType.Absolute, 32F))
        '
        ' Nodul selectat
        '
        lblCode.Dock = DockStyle.Fill
        lblCode.Text = "Cod nod"
        lblCode.TextAlign = ContentAlignment.MiddleLeft
        txtCode.Dock = DockStyle.Fill
        txtCode.Margin = New Padding(3, 5, 3, 3)
        txtCode.ReadOnly = True
        lblReport.Dock = DockStyle.Fill
        lblReport.Text = "Cod raport"
        lblReport.TextAlign = ContentAlignment.MiddleLeft
        txtReport.Dock = DockStyle.Fill
        txtReport.TextPadding = New Padding(8, 0, 8, 0)
        lblLabel.Dock = DockStyle.Fill
        lblLabel.Text = "Denumire"
        lblLabel.TextAlign = ContentAlignment.MiddleLeft
        txtLabel.Dock = DockStyle.Fill
        txtLabel.TextPadding = New Padding(8, 0, 8, 0)
        lblParent.Dock = DockStyle.Fill
        lblParent.Text = "Părinte"
        lblParent.TextAlign = ContentAlignment.MiddleLeft
        cmbParent.Dock = DockStyle.Fill
        cmbParent.Editable = False
        chkChildren.Dock = DockStyle.Fill
        chkChildren.Text = "Are copii"
        chkVisible.Dock = DockStyle.Fill
        chkVisible.Text = "Vizibil"
        '
        ' Opțiuni
        '
        gridOptions.ColumnFillMode = KBotFillMode.SpecificColumn
        gridOptions.Dock = DockStyle.Fill
        gridOptions.FillColumnKey = "value"
        gridOptions.ShowRowSelectors = True
        lblOptionHint.Dock = DockStyle.Fill
        lblOptionHint.Text = "În opțiunile de tip LISTA, separați valorile prin virgulă."
        lblOptionHint.TextAlign = ContentAlignment.MiddleLeft
        '
        ' Salvare
        '
        tlyActions.AutoSize = True
        tlyActions.ColumnCount = 3
        tlyActions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyActions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlyActions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlyActions.Controls.Add(btnRead, 1, 0)
        tlyActions.Controls.Add(btnSave, 2, 0)
        tlyActions.Dock = DockStyle.Fill
        tlyActions.RowCount = 1
        tlyActions.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        btnSave.AutoSize = True
        btnSave.Text = "Salvează modificările"
        btnRead.AutoSize = True
        btnRead.Text = "Recitește"
        '
        ' VerconSfpView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyMain)
        Name = "VerconSfpView"
        Size = New Size(962, 512)
        tlyActions.ResumeLayout(False)
        tlyActions.PerformLayout()
        tlyDetails.ResumeLayout(False)
        tlyDetails.PerformLayout()
        tlyAdd.ResumeLayout(False)
        tlyTree.ResumeLayout(False)
        tlyEditor.ResumeLayout(False)
        splitCatalog.Panel1.ResumeLayout(False)
        splitCatalog.Panel2.ResumeLayout(False)
        CType(splitCatalog, ComponentModel.ISupportInitialize).EndInit()
        splitCatalog.ResumeLayout(False)
        tlyMain.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents treeNodes As AdvancedTreeControl
    Friend WithEvents tlyDetails As KBotTableLayoutPanel
    Friend WithEvents txtNewCode As KBotTextField
    Friend WithEvents txtCode As TextBox
    Friend WithEvents txtLabel As KBotTextField
    Friend WithEvents txtReport As KBotTextField
    Friend WithEvents cmbParent As KBotComboBox
    Friend WithEvents chkChildren As KBotCheckBox
    Friend WithEvents chkVisible As KBotCheckBox
    Friend WithEvents gridOptions As AdminDataView
    Friend WithEvents lblState As Label
    Friend WithEvents btnAddNode As KBotButton
    Friend WithEvents btnRead As KBotButton
    Friend WithEvents btnSave As KBotButton
End Class
