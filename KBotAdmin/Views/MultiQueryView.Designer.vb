' The «Interogări pe baze» page (SLICE-ME23-01): a SELECT text run on the databases ticked in the main tree (or the chosen one, or all), the answers shown by statement and by database.
' All controls are declared HERE; coordinates are in the 96 dpi it was authored at.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MultiQueryView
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
        components = New ComponentModel.Container()
        tips = New KBotToolTip(components)
        tipsQuery = New KBotToolTip(components)
        tipsQuery.AutoPopDelay = 0
        tipsQuery.InitialDelay = 300
        sense = New KBotSense(components)
        tlyMain = New KBotTableLayoutPanel()
        tlyBar = New KBotTableLayoutPanel()
        btnRun = New KBotButton()
        btnCheckSql = New KBotButton()
        lblTargets = New Label()
        splitMain = New SplitContainer()
        splitTop = New SplitContainer()
        txtSql = New KBotSqlBox()
        treeSurse = New AdvancedTreeControl()
        splitBottom = New SplitContainer()
        treeBaze = New AdvancedTreeControl()
        pnlResult = New Panel()
        gridRes = New AdminDataView()
        navQueries = New KBotNavList()
        lblState = New Label()
        CType(gridRes, ComponentModel.ISupportInitialize).BeginInit()
        CType(navQueries, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        tlyBar.SuspendLayout()
        CType(splitMain, ComponentModel.ISupportInitialize).BeginInit()
        splitMain.Panel1.SuspendLayout()
        splitMain.Panel2.SuspendLayout()
        splitMain.SuspendLayout()
        CType(splitTop, ComponentModel.ISupportInitialize).BeginInit()
        splitTop.Panel1.SuspendLayout()
        splitTop.Panel2.SuspendLayout()
        splitTop.SuspendLayout()
        CType(splitBottom, ComponentModel.ISupportInitialize).BeginInit()
        splitBottom.Panel1.SuspendLayout()
        splitBottom.Panel2.SuspendLayout()
        splitBottom.SuspendLayout()
        pnlResult.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.AutoFitToTheme = False
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(tlyBar, 0, 0)
        tlyMain.Controls.Add(splitMain, 0, 1)
        tlyMain.Controls.Add(lblState, 0, 2)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(0, 0)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.Padding = New Padding(8)
        tlyMain.RowCount = 3
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 28F))
        tlyMain.Size = New Size(900, 560)
        tlyMain.TabIndex = 0
        '
        ' tlyBar
        '
        tlyBar.AutoFitToTheme = False
        tlyBar.ColumnCount = 3
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyBar.Controls.Add(btnRun, 0, 0)
        tlyBar.Controls.Add(btnCheckSql, 1, 0)
        tlyBar.Controls.Add(lblTargets, 2, 0)
        tlyBar.Dock = DockStyle.Fill
        tlyBar.Location = New Point(0, 0)
        tlyBar.Margin = New Padding(0)
        tlyBar.Name = "tlyBar"
        tlyBar.RowCount = 1
        tlyBar.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        tlyBar.Size = New Size(884, 44)
        tlyBar.TabIndex = 1
        '
        ' btnRun
        '
        btnRun.Dock = DockStyle.Fill
        btnRun.Location = New Point(0, 0)
        btnRun.Margin = New Padding(0, 2, 6, 6)
        btnRun.Name = "btnRun"
        btnRun.Primary = True
        btnRun.Size = New Size(124, 36)
        btnRun.TabIndex = 2
        btnRun.Text = "Rulează"
        tips.SetToolTipHeader(btnRun, "Rulează")
        tips.SetToolTipText(btnRun, "Rulează instrucțiunile din text, în ordine, pe fiecare bază țintă, într-un singur apel către server. Doar citiri (SELECT, WITH, SHOW, DESCRIBE, EXPLAIN): pornesc direct și nu pot modifica nimic. Orice altceva: după confirmare, trecut în Logs\interogari_baze.log; o instrucțiune care eșuează oprește baza ei. Pentru proceduri și triggere folosiți DELIMITER. USE și DROP DATABASE nu se rulează. Cel mult 5000 de rânduri pe rezultat (100.000 în total).")
        '
        ' btnCheckSql: asks the server whether each statement is valid on ONE database, without running it
        '
        btnCheckSql.Dock = DockStyle.Fill
        btnCheckSql.Location = New Point(0, 0)
        btnCheckSql.Margin = New Padding(0, 2, 6, 6)
        btnCheckSql.Name = "btnCheckSql"
        btnCheckSql.Size = New Size(144, 36)
        btnCheckSql.TabIndex = 3
        btnCheckSql.Text = "Verifică SQL"
        tips.SetToolTipHeader(btnCheckSql, "Verifică SQL")
        tips.SetToolTipText(btnCheckSql, "Cere serverului să pregătească fiecare instrucțiune pe O SINGURĂ bază (cea bifată sau aleasă în arbore), fără s-o ruleze: arată erorile de sintaxă și tabelele sau coloanele care lipsesc, și duce cursorul la prima instrucțiune cu probleme.")
        '
        ' lblTargets
        '
        lblTargets.AutoEllipsis = True
        lblTargets.Dock = DockStyle.Fill
        lblTargets.Location = New Point(0, 0)
        lblTargets.Margin = New Padding(8, 0, 0, 0)
        lblTargets.Name = "lblTargets"
        lblTargets.Size = New Size(618, 44)
        lblTargets.TabIndex = 4
        lblTargets.TextAlign = ContentAlignment.MiddleLeft
        '
        ' splitMain: the query text and the source tables on top, the answers under them (moved with the mouse)
        '
        splitMain.Dock = DockStyle.Fill
        splitMain.Location = New Point(0, 0)
        splitMain.Margin = New Padding(0, 0, 0, 6)
        splitMain.Name = "splitMain"
        splitMain.Orientation = Orientation.Horizontal
        splitMain.Panel1.Controls.Add(splitTop)
        splitMain.Panel1MinSize = 80
        splitMain.Panel2.Controls.Add(splitBottom)
        splitMain.Panel2MinSize = 120
        splitMain.Size = New Size(884, 466)
        splitMain.SplitterDistance = 190
        splitMain.SplitterWidth = 6
        splitMain.TabIndex = 5
        '
        ' splitTop: the SQL text | the tables of SURSA with their columns
        '
        splitTop.Dock = DockStyle.Fill
        splitTop.Location = New Point(0, 0)
        splitTop.Margin = New Padding(0)
        splitTop.Name = "splitTop"
        splitTop.Panel1.Controls.Add(txtSql)
        splitTop.Panel1MinSize = 200
        splitTop.Panel2.Controls.Add(treeSurse)
        splitTop.Panel2MinSize = 150
        splitTop.Size = New Size(884, 190)
        splitTop.SplitterDistance = 600
        splitTop.SplitterWidth = 6
        splitTop.TabIndex = 6
        '
        ' txtSql
        '
        txtSql.AcceptsTab = True
        txtSql.AllowDrop = True
        txtSql.Dock = DockStyle.Fill
        txtSql.Location = New Point(0, 0)
        txtSql.Margin = New Padding(0)
        txtSql.MaxLength = 100000
        txtSql.PreserveTextUndo = True
        txtSql.Name = "txtSql"
        txtSql.Size = New Size(600, 190)
        txtSql.TabIndex = 7
        txtSql.WordWrap = False
        sense.Editor = txtSql
        '
        ' treeSurse: the tables of AVACONT_SURSA (the dump on disk) with their columns; several rows are dragged over the text
        '
        treeSurse.DragEnabled = True
        treeSurse.Dock = DockStyle.Fill
        treeSurse.FooterVisible = False
        treeSurse.HeaderCaption = "Tabele SURSA"
        treeSurse.HeaderVisible = True
        treeSurse.ItemHeight = 22
        treeSurse.Location = New Point(0, 0)
        treeSurse.Margin = New Padding(0)
        treeSurse.MultiSelect = True
        treeSurse.Name = "treeSurse"
        treeSurse.RootExpander = True
        treeSurse.SearchDefaultText = "Tabel sau coloană (minim 3 caractere)"
        treeSurse.SearchIn = AdvancedTreeControl.En_Tree_SearchIn.SearchIn_Both
        treeSurse.SearchShow = True
        treeSurse.Size = New Size(278, 190)
        treeSurse.TabIndex = 8
        '
        ' splitBottom: the databases of the answer | the statements and their rows
        '
        splitBottom.Dock = DockStyle.Fill
        splitBottom.Location = New Point(0, 0)
        splitBottom.Margin = New Padding(0)
        splitBottom.Name = "splitBottom"
        splitBottom.Panel1.Controls.Add(treeBaze)
        splitBottom.Panel1MinSize = 120
        splitBottom.Panel2.Controls.Add(pnlResult)
        splitBottom.Panel2MinSize = 200
        splitBottom.Size = New Size(884, 270)
        splitBottom.SplitterDistance = 220
        splitBottom.SplitterWidth = 6
        splitBottom.TabIndex = 9
        '
        ' treeBaze: «TOATE» and the databases that answered, with their number of rows
        '
        treeBaze.Dock = DockStyle.Fill
        treeBaze.FooterVisible = False
        treeBaze.HeaderCaption = "Bazele rezultatului"
        treeBaze.HeaderVisible = True
        treeBaze.ItemHeight = 22
        treeBaze.Location = New Point(0, 0)
        treeBaze.Margin = New Padding(0)
        treeBaze.Name = "treeBaze"
        treeBaze.Size = New Size(220, 270)
        treeBaze.TabIndex = 10
        '
        ' pnlResult: the bar of statements (only with more than one) over the grid
        '
        pnlResult.Controls.Add(gridRes)
        pnlResult.Controls.Add(navQueries)
        pnlResult.Dock = DockStyle.Fill
        pnlResult.Location = New Point(0, 0)
        pnlResult.Margin = New Padding(0)
        pnlResult.Name = "pnlResult"
        pnlResult.Size = New Size(658, 270)
        pnlResult.TabIndex = 11
        '
        ' gridRes: the columns are made from each answer; wide columns scroll sideways
        '
        gridRes.AutoSizeColumnsMode = KBotAutoSizeMode.ToContent
        gridRes.Dock = DockStyle.Fill
        gridRes.EnableGrouping = True
        gridRes.Location = New Point(0, 40)
        gridRes.Margin = New Padding(0)
        gridRes.Name = "gridRes"
        gridRes.ReadOnlyGrid = True
        gridRes.Size = New Size(658, 230)
        gridRes.TabIndex = 13
        '
        ' navQueries: one entry per statement; hidden when the text has just one
        '
        navQueries.Dock = DockStyle.Top
        navQueries.IconSize = 0
        navQueries.Location = New Point(0, 0)
        navQueries.Margin = New Padding(0)
        navQueries.Name = "navQueries"
        navQueries.Orientation = KBotNavOrientation.Horizontal
        navQueries.Size = New Size(658, 40)
        navQueries.TabIndex = 12
        navQueries.Visible = False
        '
        ' lblState
        '
        lblState.AutoEllipsis = True
        lblState.Dock = DockStyle.Fill
        lblState.Location = New Point(0, 0)
        lblState.Margin = New Padding(0)
        lblState.Name = "lblState"
        lblState.Size = New Size(884, 24)
        lblState.TabIndex = 14
        lblState.TextAlign = ContentAlignment.MiddleLeft
        '
        ' MultiQueryView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyMain)
        Name = "MultiQueryView"
        Size = New Size(900, 560)
        CType(gridRes, ComponentModel.ISupportInitialize).EndInit()
        CType(navQueries, ComponentModel.ISupportInitialize).EndInit()
        tlyMain.ResumeLayout(False)
        tlyBar.ResumeLayout(False)
        splitMain.Panel1.ResumeLayout(False)
        splitMain.Panel2.ResumeLayout(False)
        CType(splitMain, ComponentModel.ISupportInitialize).EndInit()
        splitMain.ResumeLayout(False)
        splitTop.Panel1.ResumeLayout(False)
        splitTop.Panel2.ResumeLayout(False)
        CType(splitTop, ComponentModel.ISupportInitialize).EndInit()
        splitTop.ResumeLayout(False)
        splitBottom.Panel1.ResumeLayout(False)
        splitBottom.Panel2.ResumeLayout(False)
        CType(splitBottom, ComponentModel.ISupportInitialize).EndInit()
        splitBottom.ResumeLayout(False)
        pnlResult.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    ''' <summary>The label of the bar of statements (ME23-06): it shows the whole query and stays until the cursor leaves the button (AutoPopDelay = 0).</summary>
    Friend WithEvents tipsQuery As KBotToolTip
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents tlyBar As KBotTableLayoutPanel
    Friend WithEvents btnRun As KBotButton
    Friend WithEvents btnCheckSql As KBotButton
    Friend WithEvents lblTargets As Label
    Friend WithEvents splitMain As SplitContainer
    Friend WithEvents splitTop As SplitContainer
    Friend WithEvents txtSql As KBotSqlBox
    Friend WithEvents sense As KBotSense
    Friend WithEvents treeSurse As AdvancedTreeControl
    Friend WithEvents splitBottom As SplitContainer
    Friend WithEvents treeBaze As AdvancedTreeControl
    Friend WithEvents pnlResult As Panel
    Friend WithEvents gridRes As AdminDataView
    Friend WithEvents navQueries As KBotNavList
    Friend WithEvents lblState As Label
End Class
