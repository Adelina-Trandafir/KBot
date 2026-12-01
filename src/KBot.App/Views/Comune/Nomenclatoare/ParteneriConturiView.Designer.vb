Imports KBot.Controls

' «Conturi» view of the «Parteneri» window (slice AV19-05): the title and the grid of the bank accounts. All controls are declared HERE
' (docs/kbot-forms-ui-convention.md); the behaviour is in the form (ParteneriForm.Conturi.vb). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ParteneriConturiView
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
        Dim KBotDataColumn1 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn2 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn3 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn4 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn5 As KBotDataColumn = New KBotDataColumn()
        tlyRoot = New KBotTableLayoutPanel()
        lblTitlu = New Label()
        gridConturi = New KBotDataView()
        CType(gridConturi, ComponentModel.ISupportInitialize).BeginInit()
        tlyRoot.SuspendLayout()
        SuspendLayout()
        '
        ' tlyRoot
        '
        tlyRoot.ColumnCount = 1
        tlyRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyRoot.Controls.Add(lblTitlu, 0, 0)
        tlyRoot.Controls.Add(gridConturi, 0, 1)
        tlyRoot.Dock = DockStyle.Fill
        tlyRoot.Location = New Point(0, 0)
        tlyRoot.Margin = New Padding(0)
        tlyRoot.Name = "tlyRoot"
        tlyRoot.RowCount = 2
        tlyRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        tlyRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyRoot.Size = New Size(819, 400)
        tlyRoot.TabIndex = 0
        '
        ' lblTitlu
        '
        lblTitlu.Dock = DockStyle.Fill
        lblTitlu.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblTitlu.Location = New Point(0, 0)
        lblTitlu.Margin = New Padding(0)
        lblTitlu.Name = "lblTitlu"
        lblTitlu.Size = New Size(819, 30)
        lblTitlu.TabIndex = 0
        lblTitlu.Text = "Conturi — bifați «Implicit» pe cel propus pe documente"
        lblTitlu.TextAlign = ContentAlignment.BottomLeft
        '
        ' gridConturi
        '
        gridConturi.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridConturi.ColumnFillMode = KBotFillMode.FirstColumn
        KBotDataColumn1.AggregateFormatString = Nothing
        KBotDataColumn1.FormatString = Nothing
        KBotDataColumn1.HeaderText = "Cont IBAN"
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Key = "iban"
        KBotDataColumn1.OptionGroup = Nothing
        KBotDataColumn1.Width = 260
        KBotDataColumn2.AggregateFormatString = Nothing
        KBotDataColumn2.FormatString = Nothing
        KBotDataColumn2.HeaderText = "Banca"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "banca"
        KBotDataColumn2.OptionGroup = Nothing
        KBotDataColumn2.Width = 220
        KBotDataColumn3.AggregateFormatString = Nothing
        KBotDataColumn3.ColumnType = KBotColumnType.CheckBox
        KBotDataColumn3.FormatString = Nothing
        KBotDataColumn3.HeaderText = "Implicit"
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Key = "implicit"
        KBotDataColumn3.OptionGroup = Nothing
        KBotDataColumn3.Width = 80
        KBotDataColumn4.AggregateFormatString = Nothing
        KBotDataColumn4.ButtonKind = KBotButtonKind.Delete
        KBotDataColumn4.ColumnType = KBotColumnType.Button
        KBotDataColumn4.FormatString = Nothing
        KBotDataColumn4.HeaderText = ""
        KBotDataColumn4.HeaderTextAlign = ContentAlignment.MiddleLeft
        KBotDataColumn4.Key = "sterge"
        KBotDataColumn4.MinWidth = 34
        KBotDataColumn4.OptionGroup = Nothing
        KBotDataColumn4.Resizable = False
        KBotDataColumn4.Width = 34
        KBotDataColumn5.AggregateFormatString = Nothing
        KBotDataColumn5.FormatString = Nothing
        KBotDataColumn5.HeaderText = "Id cont"
        KBotDataColumn5.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn5.Key = "id_cont"
        KBotDataColumn5.OptionGroup = Nothing
        KBotDataColumn5.ReadOnly = True
        KBotDataColumn5.Visible = KBotColumnVisibility.Hidden
        gridConturi.Columns.Add(KBotDataColumn1)
        gridConturi.Columns.Add(KBotDataColumn2)
        gridConturi.Columns.Add(KBotDataColumn3)
        gridConturi.Columns.Add(KBotDataColumn4)
        gridConturi.Columns.Add(KBotDataColumn5)
        gridConturi.Dock = DockStyle.Fill
        gridConturi.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridConturi.Location = New Point(0, 36)
        gridConturi.Margin = New Padding(0, 6, 0, 0)
        gridConturi.Name = "gridConturi"
        gridConturi.RowHeight = 24
        gridConturi.Size = New Size(819, 364)
        gridConturi.TabIndex = 1
        '
        ' ParteneriConturiView
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyRoot)
        Margin = New Padding(0)
        Name = "ParteneriConturiView"
        Size = New Size(819, 400)
        CType(gridConturi, ComponentModel.ISupportInitialize).EndInit()
        tlyRoot.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlyRoot As KBotTableLayoutPanel
    Friend WithEvents lblTitlu As Label
    Friend WithEvents gridConturi As KBotDataView
End Class
