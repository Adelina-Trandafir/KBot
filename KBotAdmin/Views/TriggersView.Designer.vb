' The «Triggere» page of «Baze de date» (slice ME07-01): the trigger schema of the row journal, its revisions with the slices that
' brought them, the state of every database, «Aplică» on the database chosen in the tree or on all of them, and the last rows written.
' All controls are declared HERE; coordinates are in the 96 dpi it was authored at.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class TriggersView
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
        Dim gridRevCol1 As KBotDataColumn = New KBotDataColumn()
        Dim gridRevCol2 As KBotDataColumn = New KBotDataColumn()
        Dim gridRevCol3 As KBotDataColumn = New KBotDataColumn()
        Dim gridRevCol4 As KBotDataColumn = New KBotDataColumn()
        Dim gridRevCol5 As KBotDataColumn = New KBotDataColumn()
        Dim gridRevCol6 As KBotDataColumn = New KBotDataColumn()
        Dim gridRevCol7 As KBotDataColumn = New KBotDataColumn()
        Dim gridDbCol1 As KBotDataColumn = New KBotDataColumn()
        Dim gridDbCol2 As KBotDataColumn = New KBotDataColumn()
        Dim gridDbCol3 As KBotDataColumn = New KBotDataColumn()
        Dim gridDbCol4 As KBotDataColumn = New KBotDataColumn()
        Dim gridDbCol5 As KBotDataColumn = New KBotDataColumn()
        Dim gridDbCol6 As KBotDataColumn = New KBotDataColumn()
        Dim gridDbCol7 As KBotDataColumn = New KBotDataColumn()
        Dim gridDbCol8 As KBotDataColumn = New KBotDataColumn()
        Dim gridDbCol9 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol1 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol2 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol3 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol4 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol5 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol6 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol7 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol8 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol9 As KBotDataColumn = New KBotDataColumn()
        Dim gridRowsCol10 As KBotDataColumn = New KBotDataColumn()
        tips = New KBotToolTip(components)
        tlyMain = New KBotTableLayoutPanel()
        tlyBar = New KBotTableLayoutPanel()
        splitRev = New SplitContainer()
        splitDetails = New SplitContainer()
        btnReload = New KBotButton()
        btnApply = New KBotButton()
        btnRemove = New KBotButton()
        btnVerify = New KBotButton()
        btnDbs = New KBotButton()
        btnRows = New KBotButton()
        gridRev = New AdminDataView()
        pnlLower = New Panel()
        gridDb = New AdminDataView()
        gridRows = New AdminDataView()
        logBox = New KBotLogBox()
        lblState = New Label()
        CType(gridRev, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridDb, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridRows, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        tlyBar.SuspendLayout()
        pnlLower.SuspendLayout()
        CType(splitRev, ComponentModel.ISupportInitialize).BeginInit()
        splitRev.Panel1.SuspendLayout()
        splitRev.Panel2.SuspendLayout()
        splitRev.SuspendLayout()
        CType(splitDetails, ComponentModel.ISupportInitialize).BeginInit()
        splitDetails.Panel1.SuspendLayout()
        splitDetails.Panel2.SuspendLayout()
        splitDetails.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.AutoFitToTheme = False
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(tlyBar, 0, 0)
        tlyMain.Controls.Add(splitRev, 0, 1)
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
        ' splitRev
        '
        splitRev.Dock = DockStyle.Fill
        splitRev.Location = New Point(0, 0)
        splitRev.Margin = New Padding(0, 0, 0, 6)
        splitRev.Name = "splitRev"
        splitRev.Orientation = Orientation.Horizontal
        splitRev.Panel1.Controls.Add(gridRev)
        splitRev.Panel2.Controls.Add(splitDetails)
        splitRev.Size = New Size(884, 466)
        splitRev.Panel1MinSize = 65
        splitRev.Panel2MinSize = 136
        splitRev.SplitterWidth = 6
        splitRev.SplitterDistance = 147
        splitRev.TabIndex = 7
        '
        ' splitDetails
        '
        splitDetails.Dock = DockStyle.Fill
        splitDetails.Location = New Point(0, 0)
        splitDetails.Margin = New Padding(0)
        splitDetails.Name = "splitDetails"
        splitDetails.Orientation = Orientation.Horizontal
        splitDetails.Panel1.Controls.Add(pnlLower)
        splitDetails.Panel2.Controls.Add(logBox)
        splitDetails.Size = New Size(884, 313)
        splitDetails.Panel1MinSize = 65
        splitDetails.Panel2MinSize = 65
        splitDetails.SplitterWidth = 6
        splitDetails.SplitterDistance = 182
        splitDetails.TabIndex = 0
        '
        ' tlyBar
        '
        tlyBar.AutoFitToTheme = False
        tlyBar.ColumnCount = 7
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 220F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160F))
        tlyBar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyBar.Controls.Add(btnReload, 0, 0)
        tlyBar.Controls.Add(btnApply, 1, 0)
        tlyBar.Controls.Add(btnRemove, 2, 0)
        tlyBar.Controls.Add(btnVerify, 3, 0)
        tlyBar.Controls.Add(btnDbs, 4, 0)
        tlyBar.Controls.Add(btnRows, 5, 0)
        tlyBar.Dock = DockStyle.Fill
        tlyBar.Location = New Point(0, 0)
        tlyBar.Margin = New Padding(0)
        tlyBar.Name = "tlyBar"
        tlyBar.RowCount = 1
        tlyBar.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        tlyBar.Size = New Size(884, 44)
        tlyBar.TabIndex = 1
        '
        ' btnReload
        '
        btnReload.Dock = DockStyle.Fill
        btnReload.Location = New Point(0, 0)
        btnReload.Margin = New Padding(0, 2, 6, 6)
        btnReload.Name = "btnReload"
        btnReload.Size = New Size(134, 36)
        btnReload.TabIndex = 2
        btnReload.Text = "Reîncarcă"
        tips.SetToolTipHeader(btnReload, "Reîncarcă")
        tips.SetToolTipText(btnReload, "Citește din nou starea din jurnal pentru fiecare bază și reviziile schemei (rapid; triggerele reale se citesc cu «Verifică»). Dacă structura bazei SURSA s-a schimbat de la ultima revizie, se notează una nouă, cu slice-ul care a adus schimbarea.")
        '
        ' btnApply
        '
        btnApply.Dock = DockStyle.Fill
        btnApply.Location = New Point(0, 0)
        btnApply.Margin = New Padding(0, 2, 6, 6)
        btnApply.Name = "btnApply"
        btnApply.Primary = True
        btnApply.Size = New Size(214, 36)
        btnApply.TabIndex = 3
        btnApply.Text = "Aplică pe toate bazele"
        tips.SetToolTipHeader(btnApply, "Aplică")
        tips.SetToolTipText(btnApply, "Aduce la zi triggerele jurnalului pe baza aleasă în arbore, sau pe toate (unitățile și AVACONT_COMUN) cu «TOATE BAZELE»: creează ce lipsește, reface ce e în urmă, scoate ce nu se mai generează. Schimbă structura (triggerele), nu datele. Progresul apare dedesubt pe măsură ce lucrează.")
        '
        ' btnRemove
        '
        btnRemove.Dock = DockStyle.Fill
        btnRemove.Location = New Point(0, 0)
        btnRemove.Margin = New Padding(0, 2, 6, 6)
        btnRemove.Name = "btnRemove"
        btnRemove.Size = New Size(114, 36)
        btnRemove.TabIndex = 4
        btnRemove.Text = "Scoate"
        tips.SetToolTipHeader(btnRemove, "Scoate")
        tips.SetToolTipText(btnRemove, "Scoate toate triggerele jurnalului din baza aleasă în arbore (o singură bază). Ce s-a scris deja în jurnal rămâne.")
        '
        ' btnVerify
        '
        btnVerify.Dock = DockStyle.Fill
        btnVerify.Location = New Point(0, 0)
        btnVerify.Margin = New Padding(0, 2, 6, 6)
        btnVerify.Name = "btnVerify"
        btnVerify.Size = New Size(114, 36)
        btnVerify.TabIndex = 13
        btnVerify.Text = "Verifică"
        tips.SetToolTipHeader(btnVerify, "Verifică")
        tips.SetToolTipText(btnVerify, "Citește triggerele reale de pe server și le compară cu cele generate, pe baza aleasă în arbore sau pe toate. Durează; starea afișată la deschidere vine din jurnal, nu din triggerele reale. După o aplicare cu erori, verificarea se face singură pe bazele cu erori.")
        '
        ' btnDbs
        '
        btnDbs.Dock = DockStyle.Fill
        btnDbs.Location = New Point(0, 0)
        btnDbs.Margin = New Padding(0, 2, 6, 6)
        btnDbs.Name = "btnDbs"
        btnDbs.Size = New Size(104, 36)
        btnDbs.TabIndex = 5
        btnDbs.Text = "Baze"
        tips.SetToolTipHeader(btnDbs, "Baze")
        tips.SetToolTipText(btnDbs, "Arată starea triggerelor pe fiecare bază.")
        '
        ' btnRows
        '
        btnRows.Dock = DockStyle.Fill
        btnRows.Location = New Point(0, 0)
        btnRows.Margin = New Padding(0, 2, 6, 6)
        btnRows.Name = "btnRows"
        btnRows.Size = New Size(154, 36)
        btnRows.TabIndex = 6
        btnRows.Text = "Ultimele rânduri"
        tips.SetToolTipHeader(btnRows, "Ultimele rânduri")
        tips.SetToolTipText(btnRows, "Arată ultimele 200 de rânduri scrise de triggere pentru baza aleasă (sau pentru toate). Dublu clic pe un rând arată valorile întregi.")
        '
        ' gridRev
        '
        gridRev.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridRev.ColumnFillMode = KBotFillMode.SpecificColumn
        gridRevCol1.AggregateFormatString = Nothing
        gridRevCol1.FormatString = Nothing
        gridRevCol1.HeaderText = "Nr."
        gridRevCol1.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRevCol1.Key = "id"
        gridRevCol1.ValueType = KBotValueType.Number
        gridRevCol1.MinWidth = 40
        gridRevCol1.OptionGroup = Nothing
        gridRevCol1.ReadOnly = True
        gridRevCol1.TextAlign = ContentAlignment.MiddleRight
        gridRevCol1.Width = 50
        gridRevCol2.AggregateFormatString = Nothing
        gridRevCol2.FormatString = "yyyy-MM-dd HH:mm"
        gridRevCol2.HeaderText = "Văzută la"
        gridRevCol2.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRevCol2.Key = "createdat"
        gridRevCol2.ValueType = KBotValueType.DateTime
        gridRevCol2.MinWidth = 90
        gridRevCol2.OptionGroup = Nothing
        gridRevCol2.ReadOnly = True
        gridRevCol2.Width = 130
        gridRevCol3.AggregateFormatString = Nothing
        gridRevCol3.FormatString = Nothing
        gridRevCol3.HeaderText = "Adusă de"
        gridRevCol3.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRevCol3.Key = "slices"
        gridRevCol3.MinWidth = 90
        gridRevCol3.OptionGroup = Nothing
        gridRevCol3.ReadOnly = True
        gridRevCol3.Width = 220
        gridRevCol4.AggregateFormatString = Nothing
        gridRevCol4.FormatString = Nothing
        gridRevCol4.HeaderText = "Tabele"
        gridRevCol4.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRevCol4.Key = "tables"
        gridRevCol4.MinWidth = 70
        gridRevCol4.OptionGroup = Nothing
        gridRevCol4.ReadOnly = True
        gridRevCol4.Width = 180
        gridRevCol5.AggregateFormatString = Nothing
        gridRevCol5.FormatString = Nothing
        gridRevCol5.HeaderText = "+ / ~ / -"
        gridRevCol5.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRevCol5.Key = "changes"
        gridRevCol5.MinWidth = 60
        gridRevCol5.OptionGroup = Nothing
        gridRevCol5.ReadOnly = True
        gridRevCol5.TextAlign = ContentAlignment.MiddleRight
        gridRevCol5.Width = 90
        gridRevCol6.AggregateFormatString = Nothing
        gridRevCol6.FormatString = Nothing
        gridRevCol6.HeaderText = "Baze"
        gridRevCol6.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRevCol6.Key = "done"
        gridRevCol6.MinWidth = 50
        gridRevCol6.OptionGroup = Nothing
        gridRevCol6.ReadOnly = True
        gridRevCol6.TextAlign = ContentAlignment.MiddleRight
        gridRevCol6.Width = 70
        gridRevCol7.AggregateFormatString = Nothing
        gridRevCol7.FormatString = Nothing
        gridRevCol7.HeaderText = "Încă de aplicat pe"
        gridRevCol7.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRevCol7.Key = "missing"
        gridRevCol7.MinWidth = 80
        gridRevCol7.OptionGroup = Nothing
        gridRevCol7.ReadOnly = True
        gridRevCol7.Width = 200
        gridRev.Columns.Add(gridRevCol1)
        gridRev.Columns.Add(gridRevCol2)
        gridRev.Columns.Add(gridRevCol3)
        gridRev.Columns.Add(gridRevCol4)
        gridRev.Columns.Add(gridRevCol5)
        gridRev.Columns.Add(gridRevCol6)
        gridRev.Columns.Add(gridRevCol7)
        gridRev.Dock = DockStyle.Fill
        gridRev.FillColumnKey = "slices"
        gridRev.Location = New Point(0, 0)
        gridRev.Margin = New Padding(0)
        gridRev.Name = "gridRev"
        gridRev.ReadOnlyGrid = True
        gridRev.Size = New Size(884, 160)
        gridRev.TabIndex = 7
        '
        ' pnlLower
        '
        pnlLower.Controls.Add(gridRows)
        pnlLower.Controls.Add(gridDb)
        pnlLower.Dock = DockStyle.Fill
        pnlLower.Location = New Point(0, 0)
        pnlLower.Margin = New Padding(0)
        pnlLower.Name = "pnlLower"
        pnlLower.Size = New Size(884, 200)
        pnlLower.TabIndex = 8
        '
        ' gridDb
        '
        gridDb.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridDb.ColumnFillMode = KBotFillMode.SpecificColumn
        gridDbCol1.AggregateFormatString = Nothing
        gridDbCol1.FormatString = Nothing
        gridDbCol1.HeaderText = "Baza"
        gridDbCol1.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDbCol1.Key = "db"
        gridDbCol1.MinWidth = 90
        gridDbCol1.OptionGroup = Nothing
        gridDbCol1.ReadOnly = True
        gridDbCol1.Width = 160
        gridDbCol2.AggregateFormatString = Nothing
        gridDbCol2.FormatString = Nothing
        gridDbCol2.HeaderText = "Stare"
        gridDbCol2.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDbCol2.Key = "state"
        gridDbCol2.MinWidth = 80
        gridDbCol2.OptionGroup = Nothing
        gridDbCol2.ReadOnly = True
        gridDbCol2.Width = 120
        gridDbCol3.AggregateFormatString = Nothing
        gridDbCol3.FormatString = Nothing
        gridDbCol3.HeaderText = "La zi"
        gridDbCol3.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDbCol3.Key = "ok"
        gridDbCol3.ValueType = KBotValueType.Number
        gridDbCol3.MinWidth = 50
        gridDbCol3.OptionGroup = Nothing
        gridDbCol3.ReadOnly = True
        gridDbCol3.TextAlign = ContentAlignment.MiddleRight
        gridDbCol3.Width = 70
        gridDbCol4.AggregateFormatString = Nothing
        gridDbCol4.FormatString = Nothing
        gridDbCol4.HeaderText = "Lipsă"
        gridDbCol4.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDbCol4.Key = "missing"
        gridDbCol4.ValueType = KBotValueType.Number
        gridDbCol4.MinWidth = 50
        gridDbCol4.OptionGroup = Nothing
        gridDbCol4.ReadOnly = True
        gridDbCol4.TextAlign = ContentAlignment.MiddleRight
        gridDbCol4.Width = 70
        gridDbCol5.AggregateFormatString = Nothing
        gridDbCol5.FormatString = Nothing
        gridDbCol5.HeaderText = "În urmă"
        gridDbCol5.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDbCol5.Key = "stale"
        gridDbCol5.ValueType = KBotValueType.Number
        gridDbCol5.MinWidth = 50
        gridDbCol5.OptionGroup = Nothing
        gridDbCol5.ReadOnly = True
        gridDbCol5.TextAlign = ContentAlignment.MiddleRight
        gridDbCol5.Width = 70
        gridDbCol6.AggregateFormatString = Nothing
        gridDbCol6.FormatString = Nothing
        gridDbCol6.HeaderText = "În plus"
        gridDbCol6.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDbCol6.Key = "extra"
        gridDbCol6.ValueType = KBotValueType.Number
        gridDbCol6.MinWidth = 50
        gridDbCol6.OptionGroup = Nothing
        gridDbCol6.ReadOnly = True
        gridDbCol6.TextAlign = ContentAlignment.MiddleRight
        gridDbCol6.Width = 70
        gridDbCol7.AggregateFormatString = Nothing
        gridDbCol7.FormatString = Nothing
        gridDbCol7.HeaderText = "Fără jurnal"
        gridDbCol7.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDbCol7.Key = "excluded"
        gridDbCol7.ValueType = KBotValueType.Number
        gridDbCol7.MinWidth = 60
        gridDbCol7.OptionGroup = Nothing
        gridDbCol7.ReadOnly = True
        gridDbCol7.TextAlign = ContentAlignment.MiddleRight
        gridDbCol7.Width = 90
        gridDbCol8.AggregateFormatString = Nothing
        gridDbCol8.FormatString = Nothing
        gridDbCol8.HeaderText = "Revizia"
        gridDbCol8.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDbCol8.Key = "revision"
        gridDbCol8.ValueType = KBotValueType.Number
        gridDbCol8.MinWidth = 50
        gridDbCol8.OptionGroup = Nothing
        gridDbCol8.ReadOnly = True
        gridDbCol8.TextAlign = ContentAlignment.MiddleRight
        gridDbCol8.Width = 70
        gridDbCol9.AggregateFormatString = Nothing
        gridDbCol9.FormatString = "yyyy-MM-dd HH:mm"
        gridDbCol9.HeaderText = "Aplicată la"
        gridDbCol9.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridDbCol9.Key = "appliedat"
        gridDbCol9.ValueType = KBotValueType.DateTime
        gridDbCol9.MinWidth = 90
        gridDbCol9.OptionGroup = Nothing
        gridDbCol9.ReadOnly = True
        gridDbCol9.Width = 130
        gridDb.Columns.Add(gridDbCol1)
        gridDb.Columns.Add(gridDbCol2)
        gridDb.Columns.Add(gridDbCol3)
        gridDb.Columns.Add(gridDbCol4)
        gridDb.Columns.Add(gridDbCol5)
        gridDb.Columns.Add(gridDbCol6)
        gridDb.Columns.Add(gridDbCol7)
        gridDb.Columns.Add(gridDbCol8)
        gridDb.Columns.Add(gridDbCol9)
        gridDb.Dock = DockStyle.Fill
        gridDb.FillColumnKey = "db"
        gridDb.Location = New Point(0, 0)
        gridDb.Margin = New Padding(0)
        gridDb.Name = "gridDb"
        gridDb.ReadOnlyGrid = True
        gridDb.Size = New Size(884, 200)
        gridDb.TabIndex = 9
        '
        ' gridRows
        '
        gridRows.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridRows.ColumnFillMode = KBotFillMode.SpecificColumn
        gridRowsCol1.AggregateFormatString = Nothing
        gridRowsCol1.FormatString = Nothing
        gridRowsCol1.HeaderText = "Nr."
        gridRowsCol1.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol1.Key = "id"
        gridRowsCol1.ValueType = KBotValueType.Number
        gridRowsCol1.MinWidth = 50
        gridRowsCol1.OptionGroup = Nothing
        gridRowsCol1.ReadOnly = True
        gridRowsCol1.TextAlign = ContentAlignment.MiddleRight
        gridRowsCol1.Width = 70
        gridRowsCol2.AggregateFormatString = Nothing
        gridRowsCol2.FormatString = "yyyy-MM-dd HH:mm:ss"
        gridRowsCol2.HeaderText = "Moment (UTC)"
        gridRowsCol2.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol2.Key = "changedat"
        gridRowsCol2.ValueType = KBotValueType.DateTime
        gridRowsCol2.MinWidth = 90
        gridRowsCol2.OptionGroup = Nothing
        gridRowsCol2.ReadOnly = True
        gridRowsCol2.Width = 140
        gridRowsCol3.AggregateFormatString = Nothing
        gridRowsCol3.FormatString = Nothing
        gridRowsCol3.HeaderText = "Baza"
        gridRowsCol3.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol3.Key = "db"
        gridRowsCol3.MinWidth = 70
        gridRowsCol3.OptionGroup = Nothing
        gridRowsCol3.ReadOnly = True
        gridRowsCol3.Width = 110
        gridRowsCol4.AggregateFormatString = Nothing
        gridRowsCol4.FormatString = Nothing
        gridRowsCol4.HeaderText = "Tabel"
        gridRowsCol4.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol4.Key = "table"
        gridRowsCol4.MinWidth = 70
        gridRowsCol4.OptionGroup = Nothing
        gridRowsCol4.ReadOnly = True
        gridRowsCol4.Width = 150
        gridRowsCol5.AggregateFormatString = Nothing
        gridRowsCol5.FormatString = Nothing
        gridRowsCol5.HeaderText = "Fel"
        gridRowsCol5.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol5.Key = "action"
        gridRowsCol5.MinWidth = 40
        gridRowsCol5.OptionGroup = Nothing
        gridRowsCol5.ReadOnly = True
        gridRowsCol5.Width = 60
        gridRowsCol6.AggregateFormatString = Nothing
        gridRowsCol6.FormatString = Nothing
        gridRowsCol6.HeaderText = "Cascadă"
        gridRowsCol6.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol6.Key = "cascade"
        gridRowsCol6.MinWidth = 50
        gridRowsCol6.OptionGroup = Nothing
        gridRowsCol6.ReadOnly = True
        gridRowsCol6.Width = 70
        gridRowsCol7.AggregateFormatString = Nothing
        gridRowsCol7.FormatString = Nothing
        gridRowsCol7.HeaderText = "Utilizator"
        gridRowsCol7.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol7.Key = "user"
        gridRowsCol7.MinWidth = 70
        gridRowsCol7.OptionGroup = Nothing
        gridRowsCol7.ReadOnly = True
        gridRowsCol7.Width = 150
        gridRowsCol8.AggregateFormatString = Nothing
        gridRowsCol8.FormatString = Nothing
        gridRowsCol8.HeaderText = "Cheie"
        gridRowsCol8.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol8.Key = "rowkey"
        gridRowsCol8.MinWidth = 70
        gridRowsCol8.OptionGroup = Nothing
        gridRowsCol8.ReadOnly = True
        gridRowsCol8.Width = 150
        gridRowsCol9.AggregateFormatString = Nothing
        gridRowsCol9.FormatString = Nothing
        gridRowsCol9.HeaderText = "Înainte"
        gridRowsCol9.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol9.Key = "before"
        gridRowsCol9.MinWidth = 90
        gridRowsCol9.OptionGroup = Nothing
        gridRowsCol9.ReadOnly = True
        gridRowsCol9.Width = 220
        gridRowsCol10.AggregateFormatString = Nothing
        gridRowsCol10.FormatString = Nothing
        gridRowsCol10.HeaderText = "După"
        gridRowsCol10.HeaderTextAlign = ContentAlignment.MiddleCenter
        gridRowsCol10.Key = "after"
        gridRowsCol10.MinWidth = 90
        gridRowsCol10.OptionGroup = Nothing
        gridRowsCol10.ReadOnly = True
        gridRowsCol10.Width = 220
        gridRows.Columns.Add(gridRowsCol1)
        gridRows.Columns.Add(gridRowsCol2)
        gridRows.Columns.Add(gridRowsCol3)
        gridRows.Columns.Add(gridRowsCol4)
        gridRows.Columns.Add(gridRowsCol5)
        gridRows.Columns.Add(gridRowsCol6)
        gridRows.Columns.Add(gridRowsCol7)
        gridRows.Columns.Add(gridRowsCol8)
        gridRows.Columns.Add(gridRowsCol9)
        gridRows.Columns.Add(gridRowsCol10)
        gridRows.Dock = DockStyle.Fill
        gridRows.FillColumnKey = "after"
        gridRows.Location = New Point(0, 0)
        gridRows.Margin = New Padding(0)
        gridRows.Name = "gridRows"
        gridRows.ReadOnlyGrid = True
        gridRows.Size = New Size(884, 200)
        gridRows.TabIndex = 10
        gridRows.Visible = False
        '
        ' logBox
        '
        logBox.Dock = DockStyle.Fill
        logBox.Location = New Point(0, 0)
        logBox.Margin = New Padding(0)
        logBox.Name = "logBox"
        logBox.Size = New Size(884, 130)
        logBox.TabIndex = 11
        logBox.Text = ""
        '
        ' lblState
        '
        tips.SetToolTipHeader(lblState, "Starea")
        tips.SetToolTipText(lblState, "Rezultatul ultimei acțiuni, în cuvinte.")
        lblState.AutoEllipsis = True
        lblState.Dock = DockStyle.Fill
        lblState.Location = New Point(0, 0)
        lblState.Margin = New Padding(0)
        lblState.Name = "lblState"
        lblState.Size = New Size(884, 24)
        lblState.TabIndex = 12
        lblState.TextAlign = ContentAlignment.MiddleLeft
        '
        ' TriggersView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyMain)
        Name = "TriggersView"
        Size = New Size(900, 560)
        CType(gridRev, ComponentModel.ISupportInitialize).EndInit()
        CType(gridDb, ComponentModel.ISupportInitialize).EndInit()
        CType(gridRows, ComponentModel.ISupportInitialize).EndInit()
        tlyMain.ResumeLayout(False)
        tlyBar.ResumeLayout(False)
        pnlLower.ResumeLayout(False)
        splitRev.Panel1.ResumeLayout(False)
        splitRev.Panel2.ResumeLayout(False)
        CType(splitRev, ComponentModel.ISupportInitialize).EndInit()
        splitRev.ResumeLayout(False)
        splitDetails.Panel1.ResumeLayout(False)
        splitDetails.Panel2.ResumeLayout(False)
        CType(splitDetails, ComponentModel.ISupportInitialize).EndInit()
        splitDetails.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents tlyBar As KBotTableLayoutPanel
    Friend WithEvents splitRev As SplitContainer
    Friend WithEvents splitDetails As SplitContainer
    Friend WithEvents btnReload As KBotButton
    Friend WithEvents btnApply As KBotButton
    Friend WithEvents btnRemove As KBotButton
    Friend WithEvents btnVerify As KBotButton
    Friend WithEvents btnDbs As KBotButton
    Friend WithEvents btnRows As KBotButton
    Friend WithEvents gridRev As AdminDataView
    Friend WithEvents pnlLower As Panel
    Friend WithEvents gridDb As AdminDataView
    Friend WithEvents gridRows As AdminDataView
    Friend WithEvents logBox As KBotLogBox
    Friend WithEvents lblState As Label
End Class
