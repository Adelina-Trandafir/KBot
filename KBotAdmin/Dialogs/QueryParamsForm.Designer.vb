' The parameter window of a catalog query (tree group «_Interogari» of the page «Tabele», page «SQL aplicatii»): what the query does, on
' which database it runs, and a grid with one row per parameter (name, MariaDB type, value, explanation). SLICE-ME23-15.
' All controls are declared HERE; coordinates are in the 96 dpi the form was authored at.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class QueryParamsForm
    Inherits Global.KBot.Theming.KBotThemedForm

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
        Dim colName As KBotDataColumn = New KBotDataColumn()
        Dim colType As KBotDataColumn = New KBotDataColumn()
        Dim colValue As KBotDataColumn = New KBotDataColumn()
        Dim colExplain As KBotDataColumn = New KBotDataColumn()
        tips = New KBotToolTip(components)
        tlyMain = New KBotTableLayoutPanel()
        lblDescription = New Label()
        lblDatabase = New Label()
        dgvParams = New KBotDataView()
        tlyButtons = New KBotTableLayoutPanel()
        btnCancel = New KBotButton()
        btnOk = New KBotButton()
        tlyMain.SuspendLayout()
        CType(dgvParams, ComponentModel.ISupportInitialize).BeginInit()
        tlyButtons.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.AutoFitToTheme = False
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(lblDescription, 0, 0)
        tlyMain.Controls.Add(lblDatabase, 0, 1)
        tlyMain.Controls.Add(dgvParams, 0, 2)
        tlyMain.Controls.Add(tlyButtons, 0, 3)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(0, 0)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.Padding = New Padding(16, 16, 16, 12)
        tlyMain.RowCount = 4
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 56F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 28F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 52F))
        tlyMain.Size = New Size(1080, 468)
        tlyMain.TabIndex = 0
        '
        ' lblDescription: what the query does (filled by the code)
        '
        lblDescription.Dock = DockStyle.Fill
        lblDescription.Location = New Point(16, 16)
        lblDescription.Margin = New Padding(0)
        lblDescription.Name = "lblDescription"
        lblDescription.Size = New Size(1048, 56)
        lblDescription.TabIndex = 0
        lblDescription.TextAlign = ContentAlignment.TopLeft
        '
        ' lblDatabase: the database it runs on (filled by the code)
        '
        lblDatabase.Dock = DockStyle.Fill
        lblDatabase.Location = New Point(16, 72)
        lblDatabase.Margin = New Padding(0)
        lblDatabase.Name = "lblDatabase"
        lblDatabase.Size = New Size(1048, 28)
        lblDatabase.TabIndex = 1
        lblDatabase.TextAlign = ContentAlignment.MiddleLeft
        '
        ' colName
        '
        colName.HeaderText = "Nume"
        colName.HeaderTextAlign = ContentAlignment.MiddleCenter
        colName.Key = "name"
        colName.ReadOnly = True
        colName.AllowSort = False
        colName.AllowFiltering = False
        colName.AllowGrouping = False
        colName.MinWidth = 80
        colName.WidthPercent = 20D
        '
        ' colType
        '
        colType.HeaderText = "Tip"
        colType.HeaderTextAlign = ContentAlignment.MiddleCenter
        colType.Key = "type"
        colType.ReadOnly = True
        colType.AllowSort = False
        colType.AllowFiltering = False
        colType.AllowGrouping = False
        colType.MinWidth = 70
        colType.WidthPercent = 12D
        '
        ' colValue: text by default; a row may turn it into a list or a date (KBotDataRow.SetCellKind)
        '
        colValue.HeaderText = "Valoare"
        colValue.HeaderTextAlign = ContentAlignment.MiddleCenter
        colValue.Key = "value"
        colValue.AllowSort = False
        colValue.AllowFiltering = False
        colValue.AllowGrouping = False
        colValue.ComboDropDownWidth = 440
        colValue.ComboFindInItemOrder = True
        colValue.MinWidth = 120
        colValue.WidthPercent = 20D
        '
        ' colExplain: takes all the space the others leave
        '
        colExplain.HeaderText = "Explicație"
        colExplain.HeaderTextAlign = ContentAlignment.MiddleCenter
        colExplain.Key = "explain"
        colExplain.ReadOnly = True
        colExplain.AllowSort = False
        colExplain.AllowFiltering = False
        colExplain.AllowGrouping = False
        colExplain.MinWidth = 40
        colExplain.Width = 40
        colExplain.WrapText = True
        '
        ' dgvParams
        '
        dgvParams.ColumnFillMode = KBotFillMode.LastColumn
        dgvParams.Columns.Add(colName)
        dgvParams.Columns.Add(colType)
        dgvParams.Columns.Add(colValue)
        dgvParams.Columns.Add(colExplain)
        dgvParams.Dock = DockStyle.Fill
        dgvParams.Font = New Font("Segoe UI", 11F)
        dgvParams.Location = New Point(16, 100)
        dgvParams.Margin = New Padding(0, 4, 0, 4)
        dgvParams.Name = "dgvParams"
        dgvParams.RowHeight = 46
        dgvParams.Size = New Size(1048, 300)
        dgvParams.TabIndex = 2
        '
        ' tlyButtons
        '
        tlyButtons.AutoFitToTheme = False
        tlyButtons.ColumnCount = 3
        tlyButtons.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120F))
        tlyButtons.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyButtons.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140F))
        tlyButtons.Controls.Add(btnCancel, 0, 0)
        tlyButtons.Controls.Add(btnOk, 2, 0)
        tlyButtons.Dock = DockStyle.Fill
        tlyButtons.Location = New Point(16, 404)
        tlyButtons.Margin = New Padding(0)
        tlyButtons.Name = "tlyButtons"
        tlyButtons.RowCount = 1
        tlyButtons.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyButtons.Size = New Size(1048, 52)
        tlyButtons.TabIndex = 3
        '
        ' btnCancel
        '
        tips.SetToolTipHeader(btnCancel, "Renunță")
        tips.SetToolTipText(btnCancel, "Închide fereastra: interogarea nu rulează.")
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Dock = DockStyle.Fill
        btnCancel.Location = New Point(0, 0)
        btnCancel.Margin = New Padding(0, 6, 6, 6)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(114, 40)
        btnCancel.TabIndex = 0
        btnCancel.Text = "Renunță"
        '
        ' btnOk
        '
        tips.SetToolTipHeader(btnOk, "Rulează")
        tips.SetToolTipText(btnOk, "Verifică valorile scrise și rulează interogarea pe baza aleasă. Interogarea doar citește; rezultatul apare în grila din dreapta.")
        btnOk.Dock = DockStyle.Fill
        btnOk.Location = New Point(908, 0)
        btnOk.Margin = New Padding(6, 6, 0, 6)
        btnOk.Name = "btnOk"
        btnOk.Primary = True
        btnOk.Size = New Size(140, 40)
        btnOk.TabIndex = 1
        btnOk.Text = "Rulează"
        '
        ' QueryParamsForm
        '
        AcceptButton = btnOk
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnCancel
        ClientSize = New Size(1080, 468)
        Controls.Add(tlyMain)
        MinimizeBox = False
        MinimumSize = New Size(720, 360)
        Name = "QueryParamsForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "Interogare"
        tlyMain.ResumeLayout(False)
        CType(dgvParams, ComponentModel.ISupportInitialize).EndInit()
        tlyButtons.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents lblDescription As Label
    Friend WithEvents lblDatabase As Label
    Friend WithEvents dgvParams As KBotDataView
    Friend WithEvents tlyButtons As KBotTableLayoutPanel
    Friend WithEvents btnCancel As KBotButton
    Friend WithEvents btnOk As KBotButton
End Class
