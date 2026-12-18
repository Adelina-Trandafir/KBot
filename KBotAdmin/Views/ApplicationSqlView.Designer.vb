Option Strict On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ApplicationSqlView
    Inherits Global.KBot.Theming.KBotThemedUserControl

    <Global.System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        p_layout = New KBotTableLayoutPanel()
        p_split = New SplitContainer()
        p_tree = New AdvancedTreeControl()
        p_executor = New MultiQueryView()
        viewFile = New SourceFileView()
        CType(p_split, ComponentModel.ISupportInitialize).BeginInit()
        p_split.Panel1.SuspendLayout()
        p_split.Panel2.SuspendLayout()
        p_split.SuspendLayout()
        p_layout.SuspendLayout()
        SuspendLayout()
        '
        ' p_layout
        '
        p_layout.AutoFitToTheme = False
        p_layout.ColumnCount = 1
        p_layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        p_layout.Controls.Add(p_split, 0, 0)
        p_layout.Dock = DockStyle.Fill
        p_layout.Padding = New Padding(8, 8, 8, 0)
        p_layout.RowCount = 1
        p_layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        '
        ' p_split
        '
        p_split.Dock = DockStyle.Fill
        p_split.Margin = New Padding(0)
        p_split.Name = "p_split"
        p_split.Panel1.Controls.Add(p_tree)
        p_split.Panel2.Controls.Add(p_executor)
        p_split.Panel2.Controls.Add(viewFile)
        p_split.Size = New Size(1000, 540)
        p_split.SplitterDistance = 225
        p_split.Panel1MinSize = 140
        p_split.Panel2MinSize = 300
        p_split.TabIndex = 3
        '
        ' p_tree
        '
        p_tree.Dock = DockStyle.Fill
        p_tree.HeaderCaption = "Aplicație / Fișier / Funcție"
        p_tree.HeaderVisible = True
        p_tree.ItemHeight = 22
        p_tree.LeftIconSize = New Size(16, 16)
        p_tree.HeaderRightIcon = AdminIcons.Get("tree_options")
        p_tree.HeaderRightIconTooltip = "Opțiuni de afișare"
        p_tree.Name = "p_tree"
        p_tree.SearchIn = AdvancedTreeControl.En_Tree_SearchIn.SearchIn_Both
        p_tree.SearchShow = True
        p_tree.SearchShowAllLeaves = True
        p_tree.TabIndex = 0
        '
        ' p_executor
        '
        p_executor.Dock = DockStyle.Fill
        p_executor.Name = "p_executor"
        p_executor.TabIndex = 0
        '
        ' viewFile: the source of an entry, in place of the SQL and its answers (double click on a leaf)
        '
        viewFile.Dock = DockStyle.Fill
        viewFile.Name = "viewFile"
        viewFile.TabIndex = 1
        viewFile.Visible = False
        '
        ' ApplicationSqlView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(p_layout)
        Name = "ApplicationSqlView"
        Size = New Size(1016, 588)
        p_split.Panel1.ResumeLayout(False)
        p_split.Panel2.ResumeLayout(False)
        CType(p_split, ComponentModel.ISupportInitialize).EndInit()
        p_split.ResumeLayout(False)
        p_layout.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Private p_layout As KBotTableLayoutPanel
    Private p_split As SplitContainer
    Private WithEvents p_tree As AdvancedTreeControl
    Private WithEvents p_executor As MultiQueryView
    Private viewFile As SourceFileView
End Class
