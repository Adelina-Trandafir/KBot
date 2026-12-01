Imports KBot.Controls

' «Beneficiari» view of the «Parteneri» window (slice AV19-05, plan H28-H32): the suppliers that receive the payment of the invoices of the
' supplier of the partner (the garnishment case). All controls are declared HERE (docs/kbot-forms-ui-convention.md); the behaviour is in the
' form (ParteneriForm.Beneficiari.vb). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ParteneriBeneficiariView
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
        tlyRoot = New KBotTableLayoutPanel()
        lblTitlu = New Label()
        gridBeneficiari = New KBotDataView()
        CType(gridBeneficiari, ComponentModel.ISupportInitialize).BeginInit()
        tlyRoot.SuspendLayout()
        SuspendLayout()
        '
        ' tlyRoot
        '
        tlyRoot.ColumnCount = 1
        tlyRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyRoot.Controls.Add(lblTitlu, 0, 0)
        tlyRoot.Controls.Add(gridBeneficiari, 0, 1)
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
        lblTitlu.Text = "Beneficiari ai plății"
        lblTitlu.TextAlign = ContentAlignment.BottomLeft
        '
        ' gridBeneficiari
        '
        gridBeneficiari.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridBeneficiari.ColumnFillMode = KBotFillMode.FirstColumn
        KBotDataColumn1.AggregateFormatString = Nothing
        KBotDataColumn1.ColumnType = KBotColumnType.Combo
        KBotDataColumn1.CommitOnSelect = True
        KBotDataColumn1.ComboSelectOnly = True
        KBotDataColumn1.FormatString = Nothing
        KBotDataColumn1.HeaderText = "Beneficiar"
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Key = "beneficiar"
        KBotDataColumn1.OptionGroup = Nothing
        KBotDataColumn1.Width = 420
        KBotDataColumn2.AggregateFormatString = Nothing
        KBotDataColumn2.FormatString = Nothing
        KBotDataColumn2.HeaderText = "Cod fiscal"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "cod_fiscal"
        KBotDataColumn2.OptionGroup = Nothing
        KBotDataColumn2.ReadOnly = True
        KBotDataColumn2.Width = 160
        KBotDataColumn3.AggregateFormatString = Nothing
        KBotDataColumn3.ButtonKind = KBotButtonKind.Delete
        KBotDataColumn3.ColumnType = KBotColumnType.Button
        KBotDataColumn3.FormatString = Nothing
        KBotDataColumn3.HeaderText = ""
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleLeft
        KBotDataColumn3.Key = "sterge"
        KBotDataColumn3.MinWidth = 34
        KBotDataColumn3.OptionGroup = Nothing
        KBotDataColumn3.Resizable = False
        KBotDataColumn3.Width = 34
        gridBeneficiari.Columns.Add(KBotDataColumn1)
        gridBeneficiari.Columns.Add(KBotDataColumn2)
        gridBeneficiari.Columns.Add(KBotDataColumn3)
        gridBeneficiari.Dock = DockStyle.Fill
        gridBeneficiari.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridBeneficiari.Location = New Point(0, 36)
        gridBeneficiari.Margin = New Padding(0, 6, 0, 0)
        gridBeneficiari.Name = "gridBeneficiari"
        gridBeneficiari.RowHeight = 24
        gridBeneficiari.Size = New Size(819, 364)
        gridBeneficiari.TabIndex = 1
        '
        ' ParteneriBeneficiariView
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyRoot)
        Margin = New Padding(0)
        Name = "ParteneriBeneficiariView"
        Size = New Size(819, 400)
        CType(gridBeneficiari, ComponentModel.ISupportInitialize).EndInit()
        tlyRoot.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlyRoot As KBotTableLayoutPanel
    Friend WithEvents lblTitlu As Label
    Friend WithEvents gridBeneficiari As KBotDataView
End Class
