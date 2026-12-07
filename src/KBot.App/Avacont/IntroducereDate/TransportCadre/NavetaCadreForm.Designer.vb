Imports KBot.Controls

' «Transport cadre» (slices SC01-02 / SC01-06 / SC01-07): the modal window with the months, the attendance and the settlements.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaCadreForm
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
        Dim colP2 As KBotDataColumn = New KBotDataColumn()
        Dim colP3 As KBotDataColumn = New KBotDataColumn()
        Dim colP4 As KBotDataColumn = New KBotDataColumn()
        Dim colP5 As KBotDataColumn = New KBotDataColumn()
        Dim colP6 As KBotDataColumn = New KBotDataColumn()
        Dim colP7 As KBotDataColumn = New KBotDataColumn()
        Dim colP8 As KBotDataColumn = New KBotDataColumn()
        Dim colP9 As KBotDataColumn = New KBotDataColumn()
        Dim colD2 As KBotDataColumn = New KBotDataColumn()
        Dim colD3 As KBotDataColumn = New KBotDataColumn()
        Dim colD4 As KBotDataColumn = New KBotDataColumn()
        Dim colD5 As KBotDataColumn = New KBotDataColumn()
        Dim colD6 As KBotDataColumn = New KBotDataColumn()
        Dim colD7 As KBotDataColumn = New KBotDataColumn()
        Dim colD8 As KBotDataColumn = New KBotDataColumn()
        Dim colD9 As KBotDataColumn = New KBotDataColumn()
        Dim colD10 As KBotDataColumn = New KBotDataColumn()
        Dim colD11 As KBotDataColumn = New KBotDataColumn()
        Dim colD12 As KBotDataColumn = New KBotDataColumn()
        Dim colD13 As KBotDataColumn = New KBotDataColumn()
        Dim colD14 As KBotDataColumn = New KBotDataColumn()
        Dim colD15 As KBotDataColumn = New KBotDataColumn()
        Dim colD16 As KBotDataColumn = New KBotDataColumn()
        Dim navPrezenta As KBotNavItem = New KBotNavItem()
        Dim navDeconturi As KBotNavItem = New KBotNavItem()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlCard = New Panel()
        splitPagina = New SplitContainer()
        tree = New AdvancedTreeControl()
        navPagini = New KBotNavList()
        tlyBare = New KBotTableLayoutPanel()
        btnAdauga = New Button()
        btnReincarca = New Button()
        btnSalveaza = New Button()
        pnlGrile = New Panel()
        gridPrezenta = New KBotDataView()
        gridDeconturi = New KBotDataView()
        CType(gridPrezenta, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridDeconturi, ComponentModel.ISupportInitialize).BeginInit()
        CType(navPagini, ComponentModel.ISupportInitialize).BeginInit()
        CType(splitPagina, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        splitPagina.Panel1.SuspendLayout()
        splitPagina.Panel2.SuspendLayout()
        splitPagina.SuspendLayout()
        tlyBare.SuspendLayout()
        pnlGrile.SuspendLayout()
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
        tlyMain.Size = New Size(1118, 668)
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
        capBar.Size = New Size(1118, 44)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Transport cadre"
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(splitPagina)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 44)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(8, 6, 8, 8)
        pnlCard.Size = New Size(1118, 624)
        pnlCard.TabIndex = 1
        pnlCard.Tag = "Card"
        '
        ' splitPagina
        '
        splitPagina.Dock = DockStyle.Fill
        splitPagina.FixedPanel = FixedPanel.Panel1
        splitPagina.Location = New Point(8, 6)
        splitPagina.Margin = New Padding(0)
        splitPagina.Name = "splitPagina"
        splitPagina.Panel1.Controls.Add(tree)
        ' Reverse dock order: Fill first, then the bars from the bottom one to the top one.
        splitPagina.Panel2.Controls.Add(pnlGrile)
        splitPagina.Panel2.Controls.Add(tlyBare)
        splitPagina.Panel2.Controls.Add(navPagini)
        splitPagina.Size = New Size(1102, 610)
        splitPagina.Panel1MinSize = 160
        splitPagina.Panel2MinSize = 420
        splitPagina.SplitterWidth = 6
        splitPagina.SplitterDistance = 230
        splitPagina.TabIndex = 0
        '
        ' tree
        '
        tree.Dock = DockStyle.Fill
        tree.Location = New Point(0, 0)
        tree.Margin = New Padding(0)
        tree.Name = "tree"
        tree.Size = New Size(230, 610)
        tree.TabIndex = 0
        '
        ' navPagini
        '
        navPagini.Collapsible = False
        navPagini.Dock = DockStyle.Top
        navPagini.ItemCornerRadius = 2
        navPagini.ItemGradient = 0
        navPagini.ItemPadding = New Padding(0)
        navPrezenta.AutoSize = True
        navPrezenta.Key = "prezenta"
        navPrezenta.Text = "Prezență"
        navDeconturi.AutoSize = True
        navDeconturi.Key = "deconturi"
        navDeconturi.Text = "Deconturi"
        navPagini.Items.Add(navPrezenta)
        navPagini.Items.Add(navDeconturi)
        navPagini.Location = New Point(0, 0)
        navPagini.Margin = New Padding(0)
        navPagini.Name = "navPagini"
        navPagini.Orientation = KBotNavOrientation.Horizontal
        navPagini.SelectedKey = "prezenta"
        navPagini.Size = New Size(866, 30)
        navPagini.TabIndex = 0
        '
        ' tlyBare
        '
        tlyBare.AutoFitToTheme = False
        tlyBare.ColumnCount = 4
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyBare.ColumnStyles.Add(New ColumnStyle())
        tlyBare.Controls.Add(btnAdauga, 0, 0)
        tlyBare.Controls.Add(btnReincarca, 1, 0)
        tlyBare.Controls.Add(btnSalveaza, 3, 0)
        tlyBare.Dock = DockStyle.Top
        tlyBare.Location = New Point(0, 30)
        tlyBare.Margin = New Padding(0)
        tlyBare.Name = "tlyBare"
        tlyBare.Padding = New Padding(0, 5, 0, 5)
        tlyBare.RowCount = 1
        tlyBare.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyBare.Size = New Size(866, 30)
        tlyBare.TabIndex = 1
        '
        ' btnAdauga
        '
        btnAdauga.AutoSize = True
        btnAdauga.FlatStyle = FlatStyle.Flat
        btnAdauga.Location = New Point(0, 5)
        btnAdauga.Margin = New Padding(0, 0, 6, 0)
        btnAdauga.Name = "btnAdauga"
        btnAdauga.Padding = New Padding(14, 0, 14, 0)
        btnAdauga.Size = New Size(100, 34)
        btnAdauga.TabIndex = 0
        btnAdauga.Text = "Adaugă"
        btnAdauga.UseVisualStyleBackColor = True
        '
        ' btnReincarca
        '
        btnReincarca.AutoSize = True
        btnReincarca.FlatStyle = FlatStyle.Flat
        btnReincarca.Location = New Point(106, 5)
        btnReincarca.Margin = New Padding(0)
        btnReincarca.Name = "btnReincarca"
        btnReincarca.Padding = New Padding(14, 0, 14, 0)
        btnReincarca.Size = New Size(100, 34)
        btnReincarca.TabIndex = 1
        btnReincarca.Text = "Reîncarcă"
        btnReincarca.UseVisualStyleBackColor = True
        '
        ' btnSalveaza
        '
        btnSalveaza.AutoSize = True
        btnSalveaza.FlatStyle = FlatStyle.Flat
        btnSalveaza.Location = New Point(766, 5)
        btnSalveaza.Margin = New Padding(0)
        btnSalveaza.Name = "btnSalveaza"
        btnSalveaza.Padding = New Padding(14, 0, 14, 0)
        btnSalveaza.Size = New Size(100, 34)
        btnSalveaza.TabIndex = 2
        btnSalveaza.Text = "Salvează"
        btnSalveaza.UseVisualStyleBackColor = True
        '
        ' pnlGrile
        '
        pnlGrile.Controls.Add(gridDeconturi)
        pnlGrile.Controls.Add(gridPrezenta)
        pnlGrile.Dock = DockStyle.Fill
        pnlGrile.Location = New Point(0, 60)
        pnlGrile.Margin = New Padding(0)
        pnlGrile.Name = "pnlGrile"
        pnlGrile.Size = New Size(866, 550)
        pnlGrile.TabIndex = 2
        '
        ' gridPrezenta
        '
        gridPrezenta.AutoSizeColumnsMode = KBotAutoSizeMode.None
        colP2.AggregateFormatString = Nothing
        colP2.FormatString = Nothing
        colP2.HeaderText = "Cadru didactic"
        colP2.HeaderTextAlign = ContentAlignment.MiddleCenter
        colP2.Key = "nume"
        colP2.OptionGroup = Nothing
        colP2.Width = 230
        gridPrezenta.Columns.Add(colP2)
        colP3.AggregateFormatString = Nothing
        colP3.FormatString = Nothing
        colP3.HeaderText = "CNP"
        colP3.HeaderTextAlign = ContentAlignment.MiddleCenter
        colP3.Key = "cnp"
        colP3.OptionGroup = Nothing
        colP3.Width = 115
        gridPrezenta.Columns.Add(colP3)
        colP4.AggregateFormatString = Nothing
        colP4.ValueType = KBotValueType.Number
        colP4.TextAlign = ContentAlignment.MiddleRight
        colP4.FormatString = Nothing
        colP4.HeaderText = "Zile program"
        colP4.HeaderTextAlign = ContentAlignment.MiddleCenter
        colP4.Key = "program"
        colP4.OptionGroup = Nothing
        colP4.Width = 100
        gridPrezenta.Columns.Add(colP4)
        colP5.AggregateFormatString = Nothing
        colP5.ValueType = KBotValueType.Number
        colP5.TextAlign = ContentAlignment.MiddleRight
        colP5.FormatString = Nothing
        colP5.HeaderText = "Prezență"
        colP5.HeaderTextAlign = ContentAlignment.MiddleCenter
        colP5.Key = "prezente"
        colP5.OptionGroup = Nothing
        colP5.Width = 85
        gridPrezenta.Columns.Add(colP5)
        colP6.AggregateFormatString = Nothing
        colP6.ValueType = KBotValueType.Number
        colP6.TextAlign = ContentAlignment.MiddleRight
        colP6.FormatString = Nothing
        colP6.HeaderText = "Alte absențe"
        colP6.HeaderTextAlign = ContentAlignment.MiddleCenter
        colP6.Key = "absente"
        colP6.OptionGroup = Nothing
        colP6.Width = 105
        gridPrezenta.Columns.Add(colP6)
        colP7.AggregateFormatString = Nothing
        colP7.ValueType = KBotValueType.Number
        colP7.TextAlign = ContentAlignment.MiddleRight
        colP7.FormatString = Nothing
        colP7.HeaderText = "Concediu"
        colP7.HeaderTextAlign = ContentAlignment.MiddleCenter
        colP7.Key = "concediu"
        colP7.OptionGroup = Nothing
        colP7.Width = 90
        gridPrezenta.Columns.Add(colP7)
        colP8.AggregateFormatString = Nothing
        colP8.ValueType = KBotValueType.Number
        colP8.TextAlign = ContentAlignment.MiddleRight
        colP8.FormatString = Nothing
        colP8.HeaderText = "Suspendare"
        colP8.HeaderTextAlign = ContentAlignment.MiddleCenter
        colP8.Key = "suspendate"
        colP8.OptionGroup = Nothing
        colP8.Width = 100
        gridPrezenta.Columns.Add(colP8)
        colP9.AggregateFormatString = Nothing
        colP9.ColumnType = KBotColumnType.Button
        colP9.ButtonKind = KBotButtonKind.Options
        colP9.FormatString = Nothing
        colP9.HeaderText = ""
        colP9.Key = "meniu"
        colP9.OptionGroup = Nothing
        colP9.MinWidth = 34
        colP9.Resizable = False
        colP9.Width = 34
        gridPrezenta.Columns.Add(colP9)
        gridPrezenta.Dock = DockStyle.Fill
        gridPrezenta.Location = New Point(0, 0)
        gridPrezenta.Margin = New Padding(0)
        gridPrezenta.Name = "gridPrezenta"
        gridPrezenta.ReadOnlyGrid = True
        gridPrezenta.RowHeight = 24
        gridPrezenta.Size = New Size(866, 550)
        gridPrezenta.TabIndex = 0
        '
        ' gridDeconturi
        '
        gridDeconturi.AutoSizeColumnsMode = KBotAutoSizeMode.None
        colD2.AggregateFormatString = Nothing
        colD2.FormatString = Nothing
        colD2.HeaderText = "Cadru didactic"
        colD2.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD2.Key = "nume"
        colD2.OptionGroup = Nothing
        colD2.Width = 200
        gridDeconturi.Columns.Add(colD2)
        colD3.AggregateFormatString = Nothing
        colD3.FormatString = Nothing
        colD3.HeaderText = "CNP"
        colD3.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD3.Key = "cnp"
        colD3.OptionGroup = Nothing
        colD3.Width = 115
        gridDeconturi.Columns.Add(colD3)
        colD4.AggregateFormatString = Nothing
        colD4.FormatString = Nothing
        colD4.HeaderText = "Tip de decont"
        colD4.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD4.Key = "mod"
        colD4.OptionGroup = Nothing
        colD4.Width = 165
        gridDeconturi.Columns.Add(colD4)
        colD5.AggregateFormatString = Nothing
        colD5.FormatString = Nothing
        colD5.HeaderText = "Abonament"
        colD5.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD5.Key = "perioada"
        colD5.OptionGroup = Nothing
        colD5.Width = 95
        gridDeconturi.Columns.Add(colD5)
        colD6.AggregateFormatString = Nothing
        colD6.FormatString = Nothing
        colD6.HeaderText = "Rută"
        colD6.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD6.Key = "ruta"
        colD6.OptionGroup = Nothing
        colD6.Width = 200
        gridDeconturi.Columns.Add(colD6)
        colD7.AggregateFormatString = Nothing
        colD7.FormatString = Nothing
        colD7.HeaderText = "Document"
        colD7.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD7.Key = "document"
        colD7.OptionGroup = Nothing
        colD7.Width = 130
        gridDeconturi.Columns.Add(colD7)
        colD8.AggregateFormatString = Nothing
        colD8.ValueType = KBotValueType.Number
        colD8.TextAlign = ContentAlignment.MiddleRight
        colD8.FormatString = "N2"
        colD8.HeaderText = "Valoare document"
        colD8.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD8.Key = "valoare"
        colD8.OptionGroup = Nothing
        colD8.Width = 120
        gridDeconturi.Columns.Add(colD8)
        colD9.AggregateFormatString = Nothing
        colD9.ValueType = KBotValueType.Number
        colD9.TextAlign = ContentAlignment.MiddleRight
        colD9.FormatString = Nothing
        colD9.HeaderText = "Zile"
        colD9.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD9.Key = "zile"
        colD9.OptionGroup = Nothing
        colD9.Width = 55
        gridDeconturi.Columns.Add(colD9)
        colD10.AggregateFormatString = Nothing
        colD10.ValueType = KBotValueType.Number
        colD10.TextAlign = ContentAlignment.MiddleRight
        colD10.FormatString = Nothing
        colD10.HeaderText = "Zile de bază"
        colD10.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD10.Key = "zilebaza"
        colD10.OptionGroup = Nothing
        colD10.Width = 95
        gridDeconturi.Columns.Add(colD10)
        colD11.AggregateFormatString = Nothing
        colD11.ValueType = KBotValueType.Number
        colD11.TextAlign = ContentAlignment.MiddleRight
        colD11.FormatString = "N2"
        colD11.HeaderText = "Referință (lei)"
        colD11.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD11.Key = "referinta"
        colD11.OptionGroup = Nothing
        colD11.Width = 105
        gridDeconturi.Columns.Add(colD11)
        colD12.AggregateFormatString = Nothing
        colD12.FormatString = Nothing
        colD12.HeaderText = "Document de referință"
        colD12.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD12.Key = "docreferinta"
        colD12.OptionGroup = Nothing
        colD12.Width = 160
        gridDeconturi.Columns.Add(colD12)
        colD13.AggregateFormatString = Nothing
        colD13.FormatString = Nothing
        colD13.HeaderText = "Excepție bilete"
        colD13.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD13.Key = "exceptie"
        colD13.OptionGroup = Nothing
        colD13.Width = 180
        gridDeconturi.Columns.Add(colD13)
        colD14.AggregateFormatString = Nothing
        colD14.ValueType = KBotValueType.Number
        colD14.TextAlign = ContentAlignment.MiddleRight
        colD14.FormatString = "N2"
        colD14.Aggregate = KBotAggregate.Sum
        colD14.AggregateFormatString = "N2"
        colD14.HeaderText = "Sumă (lei)"
        colD14.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD14.Key = "suma"
        colD14.OptionGroup = Nothing
        colD14.Width = 100
        gridDeconturi.Columns.Add(colD14)
        colD15.AggregateFormatString = Nothing
        colD15.FormatString = Nothing
        colD15.HeaderText = "Sursa tarifului"
        colD15.HeaderTextAlign = ContentAlignment.MiddleCenter
        colD15.Key = "sursa"
        colD15.OptionGroup = Nothing
        colD15.Width = 230
        gridDeconturi.Columns.Add(colD15)
        colD16.AggregateFormatString = Nothing
        colD16.ColumnType = KBotColumnType.Button
        colD16.ButtonKind = KBotButtonKind.Options
        colD16.FormatString = Nothing
        colD16.HeaderText = ""
        colD16.Key = "meniu"
        colD16.OptionGroup = Nothing
        colD16.MinWidth = 34
        colD16.Resizable = False
        colD16.Width = 34
        gridDeconturi.Columns.Add(colD16)
        gridDeconturi.Dock = DockStyle.Fill
        gridDeconturi.FooterVisible = True
        gridDeconturi.Location = New Point(0, 0)
        gridDeconturi.Margin = New Padding(0)
        gridDeconturi.Name = "gridDeconturi"
        gridDeconturi.ReadOnlyGrid = True
        gridDeconturi.RowHeight = 24
        gridDeconturi.Size = New Size(866, 550)
        gridDeconturi.TabIndex = 1
        gridDeconturi.Visible = False
        '
        ' NavetaCadreForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1120, 670)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New Size(760, 460)
        Name = "NavetaCadreForm"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Transport cadre"
        CType(gridPrezenta, ComponentModel.ISupportInitialize).EndInit()
        CType(gridDeconturi, ComponentModel.ISupportInitialize).EndInit()
        CType(navPagini, ComponentModel.ISupportInitialize).EndInit()
        splitPagina.Panel1.ResumeLayout(False)
        splitPagina.Panel2.ResumeLayout(False)
        CType(splitPagina, ComponentModel.ISupportInitialize).EndInit()
        tlyMain.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        splitPagina.ResumeLayout(False)
        tlyBare.ResumeLayout(False)
        pnlGrile.ResumeLayout(False)
        tlyBare.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As Panel
    Friend WithEvents splitPagina As SplitContainer
    Friend WithEvents tree As AdvancedTreeControl
    Friend WithEvents navPagini As KBotNavList
    Friend WithEvents tlyBare As KBotTableLayoutPanel
    Friend WithEvents btnAdauga As Button
    Friend WithEvents btnReincarca As Button
    Friend WithEvents btnSalveaza As Button
    Friend WithEvents pnlGrile As Panel
    Friend WithEvents gridPrezenta As KBotDataView
    Friend WithEvents gridDeconturi As KBotDataView
End Class
