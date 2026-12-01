Imports KBot.Controls

' «Coduri» view of the «Parteneri» window (slice AV19-05): the title and the grid of the angajament codes of the supplier. All controls are
' declared HERE (docs/kbot-forms-ui-convention.md); the behaviour is in the form (ParteneriForm.Coduri.vb). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ParteneriCoduriView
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
        Dim KBotDataColumn6 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn7 As KBotDataColumn = New KBotDataColumn()
        tlyRoot = New KBotTableLayoutPanel()
        lblTitlu = New Label()
        gridCoduri = New KBotDataView()
        CType(gridCoduri, ComponentModel.ISupportInitialize).BeginInit()
        tlyRoot.SuspendLayout()
        SuspendLayout()
        '
        ' tlyRoot
        '
        tlyRoot.ColumnCount = 1
        tlyRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyRoot.Controls.Add(lblTitlu, 0, 0)
        tlyRoot.Controls.Add(gridCoduri, 0, 1)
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
        lblTitlu.Text = "Coduri angajament"
        lblTitlu.TextAlign = ContentAlignment.BottomLeft
        '
        ' gridCoduri
        '
        gridCoduri.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridCoduri.ColumnFillMode = KBotFillMode.FirstColumn
        KBotDataColumn1.AggregateFormatString = Nothing
        KBotDataColumn1.FormatString = Nothing
        KBotDataColumn1.HeaderText = "Clasificație"
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Key = "clasificatie"
        KBotDataColumn1.OptionGroup = Nothing
        KBotDataColumn1.ReadOnly = True
        KBotDataColumn1.Width = 170
        KBotDataColumn2.AggregateFormatString = Nothing
        KBotDataColumn2.ColumnType = KBotColumnType.Combo
        KBotDataColumn2.CommitOnSelect = True
        KBotDataColumn2.ComboSelectOnly = True
        KBotDataColumn2.FormatString = Nothing
        KBotDataColumn2.HeaderText = "Cont bancar asociat"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "cont_bancar"
        KBotDataColumn2.OptionGroup = Nothing
        KBotDataColumn2.Width = 230
        KBotDataColumn3.AggregateFormatString = Nothing
        KBotDataColumn3.FormatString = Nothing
        KBotDataColumn3.HeaderText = "Cod ang."
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Key = "cod_ang"
        KBotDataColumn3.OptionGroup = Nothing
        KBotDataColumn3.Width = 90
        KBotDataColumn4.AggregateFormatString = Nothing
        KBotDataColumn4.FormatString = Nothing
        KBotDataColumn4.HeaderText = "Cod ind."
        KBotDataColumn4.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn4.Key = "cod_ind"
        KBotDataColumn4.OptionGroup = Nothing
        KBotDataColumn4.Width = 90
        KBotDataColumn5.AggregateFormatString = Nothing
        KBotDataColumn5.ButtonKind = KBotButtonKind.Delete
        KBotDataColumn5.ColumnType = KBotColumnType.Button
        KBotDataColumn5.FormatString = Nothing
        KBotDataColumn5.HeaderText = ""
        KBotDataColumn5.HeaderTextAlign = ContentAlignment.MiddleLeft
        KBotDataColumn5.Key = "sterge"
        KBotDataColumn5.MinWidth = 34
        KBotDataColumn5.OptionGroup = Nothing
        KBotDataColumn5.Resizable = False
        KBotDataColumn5.Width = 34
        KBotDataColumn6.AggregateFormatString = Nothing
        KBotDataColumn6.FormatString = Nothing
        KBotDataColumn6.HeaderText = "Id"
        KBotDataColumn6.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Key = "id"
        KBotDataColumn6.OptionGroup = Nothing
        KBotDataColumn6.ReadOnly = True
        KBotDataColumn6.Visible = KBotColumnVisibility.Hidden
        KBotDataColumn7.AggregateFormatString = Nothing
        KBotDataColumn7.FormatString = Nothing
        KBotDataColumn7.HeaderText = "Id legătură"
        KBotDataColumn7.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn7.Key = "id_leg"
        KBotDataColumn7.OptionGroup = Nothing
        KBotDataColumn7.ReadOnly = True
        KBotDataColumn7.Visible = KBotColumnVisibility.Hidden
        gridCoduri.Columns.Add(KBotDataColumn1)
        gridCoduri.Columns.Add(KBotDataColumn2)
        gridCoduri.Columns.Add(KBotDataColumn3)
        gridCoduri.Columns.Add(KBotDataColumn4)
        gridCoduri.Columns.Add(KBotDataColumn5)
        gridCoduri.Columns.Add(KBotDataColumn6)
        gridCoduri.Columns.Add(KBotDataColumn7)
        gridCoduri.Dock = DockStyle.Fill
        gridCoduri.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridCoduri.Location = New Point(0, 36)
        gridCoduri.Margin = New Padding(0, 6, 0, 0)
        gridCoduri.Name = "gridCoduri"
        gridCoduri.RowHeight = 24
        gridCoduri.Size = New Size(819, 364)
        gridCoduri.TabIndex = 1
        '
        ' ParteneriCoduriView
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyRoot)
        Margin = New Padding(0)
        Name = "ParteneriCoduriView"
        Size = New Size(819, 400)
        CType(gridCoduri, ComponentModel.ISupportInitialize).EndInit()
        tlyRoot.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlyRoot As KBotTableLayoutPanel
    Friend WithEvents lblTitlu As Label
    Friend WithEvents gridCoduri As KBotDataView
End Class
