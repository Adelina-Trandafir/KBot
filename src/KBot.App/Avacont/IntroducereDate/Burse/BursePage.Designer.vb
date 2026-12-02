Imports KBot.Controls

' «Burse» page (slice AV20-08; plan docs/PLANS/PLAN_AV_BURSE.md §8): the months and the banks of the month on the left, the beneficiaries of the chosen bank on the right,
' the status line below. Reading only here; the import has its own window and a button in the ribbon. All controls are declared HERE (docs/kbot-forms-ui-convention.md).
' Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BursePage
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
        Dim KBotDataColumn8 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn9 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn10 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn11 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn12 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn13 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn14 As KBotDataColumn = New KBotDataColumn()
        tips = New KBotToolTip(components)
        tlyPagina = New KBotTableLayoutPanel()
        tlyStanga = New KBotTableLayoutPanel()
        lblLuni = New KBotLabel()
        lstLuni = New KBotDataView()
        lblBanci = New KBotLabel()
        lstBanci = New KBotDataView()
        lblBeneficiari = New KBotLabel()
        gridBeneficiari = New KBotDataView()
        tlyJos = New KBotTableLayoutPanel()
        lblStare = New KBotLabel()
        tlyPagina.SuspendLayout()
        tlyStanga.SuspendLayout()
        CType(lstLuni, ComponentModel.ISupportInitialize).BeginInit()
        CType(lstBanci, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridBeneficiari, ComponentModel.ISupportInitialize).BeginInit()
        tlyJos.SuspendLayout()
        SuspendLayout()
        '
        ' tlyPagina
        '
        tlyPagina.ColumnCount = 2
        tlyPagina.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 560F))
        tlyPagina.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyPagina.Controls.Add(tlyStanga, 0, 0)
        tlyPagina.Controls.Add(lblBeneficiari, 1, 0)
        tlyPagina.Controls.Add(gridBeneficiari, 1, 1)
        tlyPagina.Controls.Add(tlyJos, 0, 2)
        tlyPagina.SetRowSpan(tlyStanga, 2)
        tlyPagina.SetColumnSpan(tlyJos, 2)
        tlyPagina.Dock = DockStyle.Fill
        tlyPagina.Location = New Point(0, 0)
        tlyPagina.Margin = New Padding(0)
        tlyPagina.Name = "tlyPagina"
        tlyPagina.RowCount = 3
        tlyPagina.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tlyPagina.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyPagina.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tlyPagina.Size = New Size(1685, 900)
        tlyPagina.TabIndex = 0
        '
        ' tlyStanga
        '
        tlyStanga.ColumnCount = 1
        tlyStanga.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyStanga.Controls.Add(lblLuni, 0, 0)
        tlyStanga.Controls.Add(lstLuni, 0, 1)
        tlyStanga.Controls.Add(lblBanci, 0, 2)
        tlyStanga.Controls.Add(lstBanci, 0, 3)
        tlyStanga.Dock = DockStyle.Fill
        tlyStanga.Location = New Point(0, 0)
        tlyStanga.Margin = New Padding(0)
        tlyStanga.Name = "tlyStanga"
        tlyStanga.RowCount = 4
        tlyStanga.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tlyStanga.RowStyles.Add(New RowStyle(SizeType.Percent, 38F))
        tlyStanga.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tlyStanga.RowStyles.Add(New RowStyle(SizeType.Percent, 62F))
        tlyStanga.Size = New Size(560, 864)
        tlyStanga.TabIndex = 0
        '
        ' lblLuni
        '
        lblLuni.BorderWidth = 0
        lblLuni.Dock = DockStyle.Fill
        lblLuni.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblLuni.Location = New Point(0, 0)
        lblLuni.Margin = New Padding(0, 0, 6, 3)
        lblLuni.Name = "lblLuni"
        lblLuni.Size = New Size(554, 33)
        lblLuni.TabIndex = 0
        lblLuni.Text = "Luni"
        lblLuni.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lstLuni
        '
        lstLuni.AutoSizeColumnsMode = KBotAutoSizeMode.None
        lstLuni.BackColor = SystemColors.Window
        lstLuni.ColumnFillMode = KBotFillMode.SpecificColumn
        KBotDataColumn1.AggregateFormatString = Nothing
        KBotDataColumn1.FormatString = Nothing
        KBotDataColumn1.HeaderText = "Luna"
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Key = "luna"
        KBotDataColumn1.OptionGroup = Nothing
        KBotDataColumn1.ReadOnly = True
        KBotDataColumn1.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Width = 140
        KBotDataColumn2.AggregateFormatString = Nothing
        KBotDataColumn2.DecimalPlaces = 0
        KBotDataColumn2.Format = KBotFormat.Standard
        KBotDataColumn2.FormatString = Nothing
        KBotDataColumn2.HeaderText = "Burse"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "copii"
        KBotDataColumn2.OptionGroup = Nothing
        KBotDataColumn2.ReadOnly = True
        KBotDataColumn2.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn2.ValueType = KBotValueType.Number
        KBotDataColumn2.Width = 90
        KBotDataColumn3.AggregateFormatString = Nothing
        KBotDataColumn3.DecimalPlaces = 0
        KBotDataColumn3.Format = KBotFormat.Standard
        KBotDataColumn3.FormatString = Nothing
        KBotDataColumn3.HeaderText = "Operate"
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Key = "operati"
        KBotDataColumn3.OptionGroup = Nothing
        KBotDataColumn3.ReadOnly = True
        KBotDataColumn3.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn3.ValueType = KBotValueType.Number
        KBotDataColumn3.Width = 100
        KBotDataColumn4.AggregateFormatString = Nothing
        KBotDataColumn4.DecimalPlaces = 2
        KBotDataColumn4.Format = KBotFormat.Standard
        KBotDataColumn4.FormatString = Nothing
        KBotDataColumn4.HeaderText = "Total"
        KBotDataColumn4.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn4.Key = "total"
        KBotDataColumn4.OptionGroup = Nothing
        KBotDataColumn4.ReadOnly = True
        KBotDataColumn4.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn4.ValueType = KBotValueType.Number
        KBotDataColumn4.Width = 200
        lstLuni.Columns.Add(KBotDataColumn1)
        lstLuni.Columns.Add(KBotDataColumn2)
        lstLuni.Columns.Add(KBotDataColumn3)
        lstLuni.Columns.Add(KBotDataColumn4)
        lstLuni.Dock = DockStyle.Fill
        lstLuni.Enabled = False
        lstLuni.FillColumnKey = "total"
        lstLuni.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstLuni.Location = New Point(0, 36)
        lstLuni.Margin = New Padding(0, 0, 6, 6)
        lstLuni.Name = "lstLuni"
        lstLuni.ReadOnlyGrid = True
        lstLuni.Size = New Size(554, 320)
        lstLuni.TabIndex = 1
        '
        ' lblBanci
        '
        lblBanci.BorderWidth = 0
        lblBanci.Dock = DockStyle.Fill
        lblBanci.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblBanci.Location = New Point(0, 362)
        lblBanci.Margin = New Padding(0, 0, 6, 3)
        lblBanci.Name = "lblBanci"
        lblBanci.Size = New Size(554, 33)
        lblBanci.TabIndex = 2
        lblBanci.Text = "Băncile lunii"
        lblBanci.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lstBanci
        '
        lstBanci.AutoSizeColumnsMode = KBotAutoSizeMode.None
        lstBanci.BackColor = SystemColors.Window
        lstBanci.ColumnFillMode = KBotFillMode.SpecificColumn
        KBotDataColumn5.AggregateFormatString = Nothing
        KBotDataColumn5.FormatString = Nothing
        KBotDataColumn5.HeaderText = "Banca"
        KBotDataColumn5.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn5.Key = "banca"
        KBotDataColumn5.OptionGroup = Nothing
        KBotDataColumn5.ReadOnly = True
        KBotDataColumn5.Width = 200
        KBotDataColumn6.AggregateFormatString = Nothing
        KBotDataColumn6.DecimalPlaces = 0
        KBotDataColumn6.Format = KBotFormat.Standard
        KBotDataColumn6.FormatString = Nothing
        KBotDataColumn6.HeaderText = "Burse"
        KBotDataColumn6.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Key = "copii"
        KBotDataColumn6.OptionGroup = Nothing
        KBotDataColumn6.ReadOnly = True
        KBotDataColumn6.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn6.ValueType = KBotValueType.Number
        KBotDataColumn6.Width = 90
        KBotDataColumn7.AggregateFormatString = Nothing
        KBotDataColumn7.DecimalPlaces = 0
        KBotDataColumn7.Format = KBotFormat.Standard
        KBotDataColumn7.FormatString = Nothing
        KBotDataColumn7.HeaderText = "De operat"
        KBotDataColumn7.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn7.HeaderTooltip = "Câte burse ale băncii nu au încă operații contabile."
        KBotDataColumn7.Key = "neoperati"
        KBotDataColumn7.OptionGroup = Nothing
        KBotDataColumn7.ReadOnly = True
        KBotDataColumn7.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn7.ValueType = KBotValueType.Number
        KBotDataColumn7.Width = 110
        KBotDataColumn8.AggregateFormatString = Nothing
        KBotDataColumn8.DecimalPlaces = 2
        KBotDataColumn8.Format = KBotFormat.Standard
        KBotDataColumn8.FormatString = Nothing
        KBotDataColumn8.HeaderText = "Suma de operat"
        KBotDataColumn8.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn8.HeaderTooltip = "Suma burselor băncii care nu au încă operații contabile."
        KBotDataColumn8.Key = "total_neoperat"
        KBotDataColumn8.OptionGroup = Nothing
        KBotDataColumn8.ReadOnly = True
        KBotDataColumn8.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn8.ValueType = KBotValueType.Number
        KBotDataColumn8.Width = 170
        lstBanci.Columns.Add(KBotDataColumn5)
        lstBanci.Columns.Add(KBotDataColumn6)
        lstBanci.Columns.Add(KBotDataColumn7)
        lstBanci.Columns.Add(KBotDataColumn8)
        lstBanci.Dock = DockStyle.Fill
        lstBanci.Enabled = False
        lstBanci.FillColumnKey = "banca"
        lstBanci.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstBanci.Location = New Point(0, 398)
        lstBanci.Margin = New Padding(0, 0, 6, 6)
        lstBanci.Name = "lstBanci"
        lstBanci.ReadOnlyGrid = True
        lstBanci.Size = New Size(554, 460)
        lstBanci.TabIndex = 3
        '
        ' lblBeneficiari
        '
        lblBeneficiari.BorderWidth = 0
        lblBeneficiari.Dock = DockStyle.Fill
        lblBeneficiari.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblBeneficiari.Location = New Point(560, 0)
        lblBeneficiari.Margin = New Padding(0, 0, 0, 3)
        lblBeneficiari.Name = "lblBeneficiari"
        lblBeneficiari.Size = New Size(1125, 33)
        lblBeneficiari.TabIndex = 4
        lblBeneficiari.Text = "Beneficiari"
        lblBeneficiari.TextAlign = ContentAlignment.MiddleCenter
        '
        ' gridBeneficiari
        '
        gridBeneficiari.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridBeneficiari.BackColor = SystemColors.Window
        gridBeneficiari.ColumnFillMode = KBotFillMode.SpecificColumn
        KBotDataColumn9.AggregateFormatString = Nothing
        KBotDataColumn9.DecimalPlaces = 0
        KBotDataColumn9.Format = KBotFormat.GeneralNumber
        KBotDataColumn9.FormatString = Nothing
        KBotDataColumn9.HeaderText = "Nr."
        KBotDataColumn9.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn9.Key = "nrcrt"
        KBotDataColumn9.OptionGroup = Nothing
        KBotDataColumn9.ReadOnly = True
        KBotDataColumn9.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn9.ValueType = KBotValueType.Number
        KBotDataColumn9.Width = 70
        KBotDataColumn10.AggregateFormatString = Nothing
        KBotDataColumn10.FormatString = Nothing
        KBotDataColumn10.HeaderText = "Nume titular"
        KBotDataColumn10.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn10.Key = "titular"
        KBotDataColumn10.OptionGroup = Nothing
        KBotDataColumn10.ReadOnly = True
        KBotDataColumn10.Width = 280
        KBotDataColumn11.AggregateFormatString = Nothing
        KBotDataColumn11.FormatString = Nothing
        KBotDataColumn11.HeaderText = "Nume copil"
        KBotDataColumn11.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn11.Key = "copil"
        KBotDataColumn11.OptionGroup = Nothing
        KBotDataColumn11.ReadOnly = True
        KBotDataColumn11.Width = 260
        KBotDataColumn12.AggregateFormatString = Nothing
        KBotDataColumn12.FormatString = Nothing
        KBotDataColumn12.HeaderText = "CNP"
        KBotDataColumn12.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn12.Key = "cnp"
        KBotDataColumn12.OptionGroup = Nothing
        KBotDataColumn12.ReadOnly = True
        KBotDataColumn12.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn12.Width = 170
        KBotDataColumn13.AggregateFormatString = Nothing
        KBotDataColumn13.FormatString = Nothing
        KBotDataColumn13.HeaderText = "IBAN"
        KBotDataColumn13.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn13.Key = "iban"
        KBotDataColumn13.OptionGroup = Nothing
        KBotDataColumn13.ReadOnly = True
        KBotDataColumn13.Width = 290
        KBotDataColumn14.Aggregate = KBotAggregate.Sum
        KBotDataColumn14.AggregateFormatString = Nothing
        KBotDataColumn14.DecimalPlaces = 2
        KBotDataColumn14.Format = KBotFormat.Standard
        KBotDataColumn14.FormatString = Nothing
        KBotDataColumn14.HeaderText = "Suma"
        KBotDataColumn14.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn14.Key = "suma"
        KBotDataColumn14.OptionGroup = Nothing
        KBotDataColumn14.ReadOnly = True
        KBotDataColumn14.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn14.ValueType = KBotValueType.Number
        KBotDataColumn14.Width = 140
        gridBeneficiari.Columns.Add(KBotDataColumn9)
        gridBeneficiari.Columns.Add(KBotDataColumn10)
        gridBeneficiari.Columns.Add(KBotDataColumn11)
        gridBeneficiari.Columns.Add(KBotDataColumn12)
        gridBeneficiari.Columns.Add(KBotDataColumn13)
        gridBeneficiari.Columns.Add(KBotDataColumn14)
        gridBeneficiari.Dock = DockStyle.Fill
        gridBeneficiari.Enabled = False
        gridBeneficiari.FillColumnKey = "titular"
        gridBeneficiari.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gridBeneficiari.FooterVisible = True
        gridBeneficiari.Location = New Point(560, 36)
        gridBeneficiari.Margin = New Padding(0, 0, 0, 6)
        gridBeneficiari.Name = "gridBeneficiari"
        gridBeneficiari.ReadOnlyGrid = True
        gridBeneficiari.Size = New Size(1125, 822)
        gridBeneficiari.TabIndex = 5
        '
        ' tlyJos
        '
        tlyJos.ColumnCount = 1
        tlyJos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyJos.Controls.Add(lblStare, 0, 0)
        tlyJos.Dock = DockStyle.Fill
        tlyJos.Location = New Point(0, 864)
        tlyJos.Margin = New Padding(0)
        tlyJos.Name = "tlyJos"
        tlyJos.RowCount = 1
        tlyJos.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyJos.Size = New Size(1685, 36)
        tlyJos.TabIndex = 6
        '
        ' lblStare
        '
        lblStare.BorderWidth = 0
        lblStare.Dock = DockStyle.Fill
        lblStare.Font = New Font("Calibri", 9F)
        lblStare.Location = New Point(0, 0)
        lblStare.Margin = New Padding(0, 0, 8, 0)
        lblStare.Name = "lblStare"
        lblStare.Size = New Size(1677, 36)
        lblStare.TabIndex = 7
        lblStare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' BursePage
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyPagina)
        Margin = New Padding(4)
        Name = "BursePage"
        Size = New Size(1685, 900)
        tlyPagina.ResumeLayout(False)
        tlyStanga.ResumeLayout(False)
        CType(lstLuni, ComponentModel.ISupportInitialize).EndInit()
        CType(lstBanci, ComponentModel.ISupportInitialize).EndInit()
        CType(gridBeneficiari, ComponentModel.ISupportInitialize).EndInit()
        tlyJos.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyPagina As KBotTableLayoutPanel
    Friend WithEvents tlyStanga As KBotTableLayoutPanel
    Friend WithEvents lblLuni As KBotLabel
    Friend WithEvents lstLuni As KBotDataView
    Friend WithEvents lblBanci As KBotLabel
    Friend WithEvents lstBanci As KBotDataView
    Friend WithEvents lblBeneficiari As KBotLabel
    Friend WithEvents gridBeneficiari As KBotDataView
    Friend WithEvents tlyJos As KBotTableLayoutPanel
    Friend WithEvents lblStare As KBotLabel
End Class
