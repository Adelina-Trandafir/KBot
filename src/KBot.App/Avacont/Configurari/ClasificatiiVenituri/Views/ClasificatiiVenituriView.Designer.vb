Imports KBot.Controls

' «Venituri» view of the «Clasificatii» window (slice AV01-11): the revenue classifications with their budget versions and corrections.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ClasificatiiVenituriView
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
        Dim KBotDataColumn15 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn16 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn17 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn18 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn19 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn20 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn21 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn22 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn23 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn24 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn25 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn26 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn27 As KBotDataColumn = New KBotDataColumn()
        tips =New KBotToolTip(components)
        gridBuget = New KBotDataView()
        gridRectificari = New KBotDataView()
        gridTotal = New KBotDataView()
        tlyMain = New KBotTableLayoutPanel()
        pnlCard = New Panel()
        splitMain = New SplitContainer()
        tree = New AdvancedTreeControl()
        splitRows = New SplitContainer()
        tlyRect = New KBotTableLayoutPanel()
        CType(gridBuget, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridRectificari, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridTotal, ComponentModel.ISupportInitialize).BeginInit()
        CType(splitMain, ComponentModel.ISupportInitialize).BeginInit()
        CType(splitRows, ComponentModel.ISupportInitialize).BeginInit()
        tlyMain.SuspendLayout()
        pnlCard.SuspendLayout()
        splitMain.Panel1.SuspendLayout()
        splitMain.Panel2.SuspendLayout()
        splitMain.SuspendLayout()
        splitRows.Panel1.SuspendLayout()
        splitRows.Panel2.SuspendLayout()
        splitRows.SuspendLayout()
        tlyRect.SuspendLayout()
        SuspendLayout()
        ' 
        ' gridBuget
        ' 
        gridBuget.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridBuget.ColumnFillMode = KBotFillMode.SpecificColumn
        gridBuget.FillColumnKey = "clsf"
        KBotDataColumn17.AggregateFormatString = Nothing
        KBotDataColumn17.FormatString = Nothing
        KBotDataColumn17.HeaderText = "Buget"
        KBotDataColumn17.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn17.Key = "clsf"
        KBotDataColumn17.MinWidth = 80
        KBotDataColumn17.OptionGroup = Nothing
        KBotDataColumn17.ReadOnly = True
        KBotDataColumn17.Width = 80
        KBotDataColumn15.AggregateFormatString = Nothing
        KBotDataColumn15.Format = KBotFormat.ShortDate
        KBotDataColumn15.FormatString = Nothing
        KBotDataColumn15.HeaderText = "Început"
        KBotDataColumn15.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn15.Key = "inceput"
        KBotDataColumn15.OptionGroup = Nothing
        KBotDataColumn15.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn15.ValueType = KBotValueType.DateTime
        KBotDataColumn15.Width = 100
        KBotDataColumn1.AggregateFormatString = Nothing
        KBotDataColumn1.DecimalPlaces = 2
        KBotDataColumn1.Format = KBotFormat.Standard
        KBotDataColumn1.FormatString = Nothing
        KBotDataColumn1.HeaderText = "Trim. 1"
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Key = "trim1"
        KBotDataColumn1.OptionGroup = Nothing
        KBotDataColumn1.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn1.ValueType = KBotValueType.Number
        KBotDataColumn1.WidthPercent = 18D
        KBotDataColumn1.MinWidth = 88
        KBotDataColumn2.AggregateFormatString = Nothing
        KBotDataColumn2.DecimalPlaces = 2
        KBotDataColumn2.Format = KBotFormat.Standard
        KBotDataColumn2.FormatString = Nothing
        KBotDataColumn2.HeaderText = "Trim. 2"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "trim2"
        KBotDataColumn2.OptionGroup = Nothing
        KBotDataColumn2.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn2.ValueType = KBotValueType.Number
        KBotDataColumn2.WidthPercent = 18D
        KBotDataColumn2.MinWidth = 88
        KBotDataColumn3.AggregateFormatString = Nothing
        KBotDataColumn3.DecimalPlaces = 2
        KBotDataColumn3.Format = KBotFormat.Standard
        KBotDataColumn3.FormatString = Nothing
        KBotDataColumn3.HeaderText = "Trim. 3"
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Key = "trim3"
        KBotDataColumn3.OptionGroup = Nothing
        KBotDataColumn3.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn3.ValueType = KBotValueType.Number
        KBotDataColumn3.WidthPercent = 18D
        KBotDataColumn3.MinWidth = 88
        KBotDataColumn4.AggregateFormatString = Nothing
        KBotDataColumn4.DecimalPlaces = 2
        KBotDataColumn4.Format = KBotFormat.Standard
        KBotDataColumn4.FormatString = Nothing
        KBotDataColumn4.HeaderText = "Trim. 4"
        KBotDataColumn4.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn4.Key = "trim4"
        KBotDataColumn4.OptionGroup = Nothing
        KBotDataColumn4.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn4.ValueType = KBotValueType.Number
        KBotDataColumn4.WidthPercent = 18D
        KBotDataColumn4.MinWidth = 88
        KBotDataColumn19.AggregateFormatString = Nothing
        KBotDataColumn19.DecimalPlaces = 2
        KBotDataColumn19.Format = KBotFormat.Standard
        KBotDataColumn19.FormatString = Nothing
        KBotDataColumn19.HeaderText = "Total"
        KBotDataColumn19.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn19.Key = "total"
        KBotDataColumn19.OptionGroup = Nothing
        KBotDataColumn19.ReadOnly = True
        KBotDataColumn19.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn19.ValueType = KBotValueType.Number
        KBotDataColumn19.WidthPercent = 18D
        KBotDataColumn19.MinWidth = 88
        KBotDataColumn5.AggregateFormatString = Nothing
        KBotDataColumn5.ColumnType = KBotColumnType.Button
        KBotDataColumn5.ButtonKind = KBotButtonKind.Delete
        KBotDataColumn5.FormatString = Nothing
        KBotDataColumn5.HeaderText = ""
        KBotDataColumn5.HeaderTextAlign = ContentAlignment.MiddleLeft
        KBotDataColumn5.Key = "sterge"
        KBotDataColumn5.MinWidth = 34
        KBotDataColumn5.OptionGroup = Nothing
        KBotDataColumn5.Resizable = False
        KBotDataColumn5.Width = 34
        KBotDataColumn16.AggregateFormatString = Nothing
        KBotDataColumn16.FormatString = Nothing
        KBotDataColumn16.HeaderText = "Id"
        KBotDataColumn16.HeaderTextAlign = ContentAlignment.MiddleLeft
        KBotDataColumn16.Key = "id"
        KBotDataColumn16.OptionGroup = Nothing
        KBotDataColumn16.ReadOnly = True
        KBotDataColumn16.Visible = KBotColumnVisibility.Hidden
        gridBuget.Columns.Add(KBotDataColumn17)
        gridBuget.Columns.Add(KBotDataColumn15)
        gridBuget.Columns.Add(KBotDataColumn1)
        gridBuget.Columns.Add(KBotDataColumn2)
        gridBuget.Columns.Add(KBotDataColumn3)
        gridBuget.Columns.Add(KBotDataColumn4)
        gridBuget.Columns.Add(KBotDataColumn19)
        gridBuget.Columns.Add(KBotDataColumn5)
        gridBuget.Columns.Add(KBotDataColumn16)
        gridBuget.Dock = DockStyle.Fill
        gridBuget.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridBuget.FooterCaption = "Versiuni de buget"
        gridBuget.FooterRightIcon = My.Resources.Resources.plus_green
        gridBuget.FooterRightIconTooltip = "Adaugă o versiune de buget" & vbLf & "Rândul nou se completează direct în tabel."
        gridBuget.FooterVisible = True
        gridBuget.Location = New Point(0, 45)
        gridBuget.Margin = New Padding(0)
        gridBuget.Name = "gridBuget"
        gridBuget.RowHeight = 24
        gridBuget.Size = New Size(955, 200)
        gridBuget.TabIndex = 1
        ' tips.SetToolTipHeader(gridBuget, "Bugetul clasificatiei, pe versiuni")
        ' tips.SetToolTipText(gridBuget, "Fiecare rand este bugetul de la data din «Inceput» incolo (trimestrele 1 - 4); documentul de fundamentare citeste bugetul de la data revizuirii." & vbLf & "«+» din subsol adauga o versiune; «✕» o sterge. Totul se scrie la «Salveaza».")
        ' 
        ' gridRectificari
        ' 
        gridRectificari.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridRectificari.ColumnFillMode = KBotFillMode.SpecificColumn
        gridRectificari.FillColumnKey = "document"
        KBotDataColumn18.AggregateFormatString = Nothing
        KBotDataColumn18.FormatString = Nothing
        KBotDataColumn18.HeaderText = "Rectificări bugetare"
        KBotDataColumn18.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn18.Key = "clsf"
        KBotDataColumn18.MinWidth = 80
        KBotDataColumn18.OptionGroup = Nothing
        KBotDataColumn18.ReadOnly = True
        KBotDataColumn18.Visible = KBotColumnVisibility.Hidden
        KBotDataColumn18.Width = 80
        KBotDataColumn6.AggregateFormatString = Nothing
        KBotDataColumn6.FormatString = Nothing
        KBotDataColumn6.HeaderText = "Rectificări bugetare — Nr. doc."
        KBotDataColumn6.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Key = "document"
        KBotDataColumn6.OptionGroup = Nothing
        KBotDataColumn6.MinWidth = 80
        KBotDataColumn6.Width = 80
        KBotDataColumn7.AggregateFormatString = Nothing
        KBotDataColumn7.Format = KBotFormat.ShortDate
        KBotDataColumn7.FormatString = Nothing
        KBotDataColumn7.HeaderText = "Data"
        KBotDataColumn7.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn7.Key = "data"
        KBotDataColumn7.OptionGroup = Nothing
        KBotDataColumn7.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn7.ValueType = KBotValueType.DateTime
        KBotDataColumn7.Width = 100
        KBotDataColumn8.Aggregate = KBotAggregate.Sum
        KBotDataColumn8.AggregateFormatString = Nothing
        KBotDataColumn8.DecimalPlaces = 2
        KBotDataColumn8.Format = KBotFormat.Standard
        KBotDataColumn8.FormatString = Nothing
        KBotDataColumn8.HeaderText = "Trim. 1"
        KBotDataColumn8.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn8.Key = "trim1"
        KBotDataColumn8.OptionGroup = Nothing
        KBotDataColumn8.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn8.ValueType = KBotValueType.Number
        KBotDataColumn8.WidthPercent = 18D
        KBotDataColumn8.MinWidth = 88
        KBotDataColumn9.Aggregate = KBotAggregate.Sum
        KBotDataColumn9.AggregateFormatString = Nothing
        KBotDataColumn9.DecimalPlaces = 2
        KBotDataColumn9.Format = KBotFormat.Standard
        KBotDataColumn9.FormatString = Nothing
        KBotDataColumn9.HeaderText = "Trim. 2"
        KBotDataColumn9.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn9.Key = "trim2"
        KBotDataColumn9.OptionGroup = Nothing
        KBotDataColumn9.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn9.ValueType = KBotValueType.Number
        KBotDataColumn9.WidthPercent = 18D
        KBotDataColumn9.MinWidth = 88
        KBotDataColumn10.Aggregate = KBotAggregate.Sum
        KBotDataColumn10.AggregateFormatString = Nothing
        KBotDataColumn10.DecimalPlaces = 2
        KBotDataColumn10.Format = KBotFormat.Standard
        KBotDataColumn10.FormatString = Nothing
        KBotDataColumn10.HeaderText = "Trim. 3"
        KBotDataColumn10.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn10.Key = "trim3"
        KBotDataColumn10.OptionGroup = Nothing
        KBotDataColumn10.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn10.ValueType = KBotValueType.Number
        KBotDataColumn10.WidthPercent = 18D
        KBotDataColumn10.MinWidth = 88
        KBotDataColumn11.Aggregate = KBotAggregate.Sum
        KBotDataColumn11.AggregateFormatString = Nothing
        KBotDataColumn11.DecimalPlaces = 2
        KBotDataColumn11.Format = KBotFormat.Standard
        KBotDataColumn11.FormatString = Nothing
        KBotDataColumn11.HeaderText = "Trim. 4"
        KBotDataColumn11.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn11.Key = "trim4"
        KBotDataColumn11.OptionGroup = Nothing
        KBotDataColumn11.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn11.ValueType = KBotValueType.Number
        KBotDataColumn11.WidthPercent = 18D
        KBotDataColumn11.MinWidth = 88
        KBotDataColumn12.Aggregate = KBotAggregate.Sum
        KBotDataColumn12.AggregateFormatString = Nothing
        KBotDataColumn12.DecimalPlaces = 2
        KBotDataColumn12.Format = KBotFormat.Standard
        KBotDataColumn12.FormatString = Nothing
        KBotDataColumn12.HeaderText = "Total"
        KBotDataColumn12.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn12.Key = "total"
        KBotDataColumn12.OptionGroup = Nothing
        KBotDataColumn12.ReadOnly = True
        KBotDataColumn12.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn12.ValueType = KBotValueType.Number
        KBotDataColumn12.WidthPercent = 18D
        KBotDataColumn12.MinWidth = 88
        KBotDataColumn13.AggregateFormatString = Nothing
        KBotDataColumn13.ColumnType = KBotColumnType.Button
        KBotDataColumn13.ButtonKind = KBotButtonKind.Delete
        KBotDataColumn13.FormatString = Nothing
        KBotDataColumn13.HeaderText = ""
        KBotDataColumn13.HeaderTextAlign = ContentAlignment.MiddleLeft
        KBotDataColumn13.Key = "sterge"
        KBotDataColumn13.MinWidth = 34
        KBotDataColumn13.OptionGroup = Nothing
        KBotDataColumn13.Resizable = False
        KBotDataColumn13.Width = 34
        KBotDataColumn14.AggregateFormatString = Nothing
        KBotDataColumn14.FormatString = Nothing
        KBotDataColumn14.HeaderText = "Id"
        KBotDataColumn14.HeaderTextAlign = ContentAlignment.MiddleLeft
        KBotDataColumn14.Key = "id"
        KBotDataColumn14.OptionGroup = Nothing
        KBotDataColumn14.ReadOnly = True
        KBotDataColumn14.Visible = KBotColumnVisibility.Hidden
        gridRectificari.Columns.Add(KBotDataColumn18)
        gridRectificari.Columns.Add(KBotDataColumn6)
        gridRectificari.Columns.Add(KBotDataColumn7)
        gridRectificari.Columns.Add(KBotDataColumn8)
        gridRectificari.Columns.Add(KBotDataColumn9)
        gridRectificari.Columns.Add(KBotDataColumn10)
        gridRectificari.Columns.Add(KBotDataColumn11)
        gridRectificari.Columns.Add(KBotDataColumn12)
        gridRectificari.Columns.Add(KBotDataColumn13)
        gridRectificari.Columns.Add(KBotDataColumn14)
        gridRectificari.Dock = DockStyle.Fill
        gridRectificari.EnterKeyMode = KBotEnterKeyMode.NextEditableCell
        gridRectificari.FooterCaption = "Total"
        gridRectificari.FooterRightIcon = My.Resources.Resources.plus_green
        gridRectificari.FooterRightIconTooltip = "Adaugă o rectificare" & vbLf & "Rândul nou se completează direct în tabel."
        gridRectificari.FooterVisible = True
        gridRectificari.Location = New Point(0, 192)
        gridRectificari.Margin = New Padding(0)
        gridRectificari.Name = "gridRectificari"
        gridRectificari.Size = New Size(955, 422)
        gridRectificari.TabIndex = 3
        ' tips.SetToolTipHeader(gridRectificari, "Rectificarile bugetare ale anului")
        ' tips.SetToolTipText(gridRectificari, "Nr. doc. si data sunt obligatorii; data trebuie sa fie in anul de lucru." & vbLf & "«+» din subsol adauga un rand; «✕» il sterge. Totul se scrie la «Salveaza».")
        '
        ' gridTotal
        '
        gridTotal.AutoSizeColumnsMode = KBotAutoSizeMode.None
        gridTotal.ColumnFillMode = KBotFillMode.SpecificColumn
        gridTotal.FillColumnKey = "clsf"
        KBotDataColumn20.AggregateFormatString = Nothing
        KBotDataColumn20.FormatString = Nothing
        KBotDataColumn20.HeaderText = "Clsf"
        KBotDataColumn20.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn20.Key = "clsf"
        KBotDataColumn20.MinWidth = 80
        KBotDataColumn20.OptionGroup = Nothing
        KBotDataColumn20.ReadOnly = True
        KBotDataColumn20.Width = 80
        KBotDataColumn21.AggregateFormatString = Nothing
        KBotDataColumn21.Format = KBotFormat.ShortDate
        KBotDataColumn21.FormatString = Nothing
        KBotDataColumn21.HeaderText = "Început"
        KBotDataColumn21.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn21.Key = "inceput"
        KBotDataColumn21.OptionGroup = Nothing
        KBotDataColumn21.ReadOnly = True
        KBotDataColumn21.TextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn21.ValueType = KBotValueType.DateTime
        KBotDataColumn21.Width = 100
        KBotDataColumn22.AggregateFormatString = Nothing
        KBotDataColumn22.DecimalPlaces = 2
        KBotDataColumn22.Format = KBotFormat.Standard
        KBotDataColumn22.FormatString = Nothing
        KBotDataColumn22.HeaderText = "Trim. 1"
        KBotDataColumn22.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn22.Key = "trim1"
        KBotDataColumn22.OptionGroup = Nothing
        KBotDataColumn22.ReadOnly = True
        KBotDataColumn22.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn22.ValueType = KBotValueType.Number
        KBotDataColumn22.WidthPercent = 18D
        KBotDataColumn22.MinWidth = 88
        KBotDataColumn23.AggregateFormatString = Nothing
        KBotDataColumn23.DecimalPlaces = 2
        KBotDataColumn23.Format = KBotFormat.Standard
        KBotDataColumn23.FormatString = Nothing
        KBotDataColumn23.HeaderText = "Trim. 2"
        KBotDataColumn23.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn23.Key = "trim2"
        KBotDataColumn23.OptionGroup = Nothing
        KBotDataColumn23.ReadOnly = True
        KBotDataColumn23.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn23.ValueType = KBotValueType.Number
        KBotDataColumn23.WidthPercent = 18D
        KBotDataColumn23.MinWidth = 88
        KBotDataColumn24.AggregateFormatString = Nothing
        KBotDataColumn24.DecimalPlaces = 2
        KBotDataColumn24.Format = KBotFormat.Standard
        KBotDataColumn24.FormatString = Nothing
        KBotDataColumn24.HeaderText = "Trim. 3"
        KBotDataColumn24.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn24.Key = "trim3"
        KBotDataColumn24.OptionGroup = Nothing
        KBotDataColumn24.ReadOnly = True
        KBotDataColumn24.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn24.ValueType = KBotValueType.Number
        KBotDataColumn24.WidthPercent = 18D
        KBotDataColumn24.MinWidth = 88
        KBotDataColumn25.AggregateFormatString = Nothing
        KBotDataColumn25.DecimalPlaces = 2
        KBotDataColumn25.Format = KBotFormat.Standard
        KBotDataColumn25.FormatString = Nothing
        KBotDataColumn25.HeaderText = "Trim. 4"
        KBotDataColumn25.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn25.Key = "trim4"
        KBotDataColumn25.OptionGroup = Nothing
        KBotDataColumn25.ReadOnly = True
        KBotDataColumn25.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn25.ValueType = KBotValueType.Number
        KBotDataColumn25.WidthPercent = 18D
        KBotDataColumn25.MinWidth = 88
        KBotDataColumn26.AggregateFormatString = Nothing
        KBotDataColumn26.DecimalPlaces = 2
        KBotDataColumn26.Format = KBotFormat.Standard
        KBotDataColumn26.FormatString = Nothing
        KBotDataColumn26.HeaderText = "Total"
        KBotDataColumn26.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn26.Key = "total"
        KBotDataColumn26.OptionGroup = Nothing
        KBotDataColumn26.ReadOnly = True
        KBotDataColumn26.TextAlign = ContentAlignment.MiddleRight
        KBotDataColumn26.ValueType = KBotValueType.Number
        KBotDataColumn26.WidthPercent = 18D
        KBotDataColumn26.MinWidth = 88
        KBotDataColumn27.AggregateFormatString = Nothing
        KBotDataColumn27.FormatString = Nothing
        KBotDataColumn27.HeaderText = ""
        KBotDataColumn27.HeaderTextAlign = ContentAlignment.MiddleLeft
        KBotDataColumn27.Key = "sterge"
        KBotDataColumn27.MinWidth = 34
        KBotDataColumn27.OptionGroup = Nothing
        KBotDataColumn27.ReadOnly = True
        KBotDataColumn27.Resizable = False
        KBotDataColumn27.Width = 34
        gridTotal.Columns.Add(KBotDataColumn20)
        gridTotal.Columns.Add(KBotDataColumn21)
        gridTotal.Columns.Add(KBotDataColumn22)
        gridTotal.Columns.Add(KBotDataColumn23)
        gridTotal.Columns.Add(KBotDataColumn24)
        gridTotal.Columns.Add(KBotDataColumn25)
        gridTotal.Columns.Add(KBotDataColumn26)
        gridTotal.Columns.Add(KBotDataColumn27)
        gridTotal.Dock = DockStyle.Fill
        gridTotal.Location = New Point(0, 604)
        gridTotal.Margin = New Padding(0, 12, 0, 0)
        gridTotal.Name = "gridTotal"
        gridTotal.ReadOnlyGrid = True
        gridTotal.Selectable = False
        gridTotal.RowHeight = 24
        gridTotal.ShowHeader = False
        gridTotal.Size = New Size(955, 38)
        gridTotal.TabIndex = 4
        ' tips.SetToolTipHeader(gridTotal, "Bugetul in vigoare, cu rectificari")
        ' tips.SetToolTipText(gridTotal, "Ultimul buget (cel cu data cea mai noua) plus TOATE rectificarile de mai sus, pe trimestre." & vbLf & "La un nod, insumeaza toate clasificatiile de sub el.")
        ' 
        ' tlyMain
        ' 
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(pnlCard, 0, 0)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(0, 0)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.RowCount = 1
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = New Size(1599, 710)
        tlyMain.TabIndex = 0
        ' 
        ' pnlCard
        ' 
        pnlCard.Controls.Add(splitMain)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(0, 0)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New Padding(12, 9, 12, 9)
        pnlCard.Size = New Size(1599, 710)
        pnlCard.TabIndex = 1
        pnlCard.Tag = "Card"
        ' 
        ' splitMain
        ' 
        splitMain.Dock = DockStyle.Fill
        splitMain.Location = New Point(12, 9)
        splitMain.Margin = New Padding(0)
        splitMain.Name = "splitMain"
        ' 
        ' splitMain.Panel1
        ' 
        splitMain.Panel1.Controls.Add(tree)
        ' 
        ' splitMain.Panel2
        ' 
        splitMain.Panel2.Controls.Add(splitRows)
        splitMain.Size = New Size(1575, 692)
        splitMain.Panel1MinSize = 200
        splitMain.Panel2MinSize = 400
        splitMain.SplitterWidth = 9
        splitMain.SplitterDistance = 473
        splitMain.TabIndex = 0
        ' 
        ' tree
        ' 
        tree.Dock = DockStyle.Fill
        tree.FooterCaptionStandalone = True
        tree.FooterVisible = True
        tree.HeaderCaption = " CLASIFICAȚII DE VENITURI"
        tree.HeaderIconSize = New Size(18, 18)
        tree.HeaderLeftIcon = My.Resources.Resources.folder_open
        tree.HeaderVisible = True
        tree.Indent = 14
        tree.LeftIconSize = New Size(16, 16)
        tree.LeftTextWidth = 80
        tree.Location = New Point(0, 0)
        tree.Margin = New Padding(0)
        tree.Name = "tree"
        tree.RightTextColumn = 150
        tree.SearchDefaultText = "… tastați o parte din cod sau din denumire …"
        tree.SearchShow = True
        tree.Size = New Size(473, 692)
        tree.TabIndex = 0
        ' 
        ' splitRows
        ' 
        splitRows.Dock = DockStyle.Fill
        splitRows.Location = New Point(0, 0)
        splitRows.Margin = New Padding(0)
        splitRows.Name = "splitRows"
        splitRows.Orientation = Orientation.Horizontal
        ' 
        ' splitRows.Panel1
        ' 
        splitRows.Panel1.Controls.Add(gridBuget)
        ' 
        ' splitRows.Panel2
        ' 
        splitRows.Panel2.Controls.Add(tlyRect)
        splitRows.Size = New Size(1093, 692)
        splitRows.Panel1MinSize = 90
        splitRows.Panel2MinSize = 140
        splitRows.SplitterWidth = 9
        splitRows.SplitterDistance = 256
        splitRows.TabIndex = 1
        ' 
        ' tlyRect
        ' 
        ' The corrections grid and the «Buget + rectificari» row stay together: one panel, the row glued under the grid.
        tlyRect.ColumnCount = 1
        tlyRect.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyRect.Controls.Add(gridRectificari, 0, 0)
        tlyRect.Controls.Add(gridTotal, 0, 1)
        tlyRect.Dock = DockStyle.Fill
        tlyRect.Location = New Point(0, 0)
        tlyRect.Margin = New Padding(0)
        tlyRect.Name = "tlyRect"
        tlyRect.RowCount = 2
        tlyRect.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyRect.RowStyles.Add(New RowStyle(SizeType.Absolute, 52F))
        tlyRect.Size = New Size(1093, 427)
        tlyRect.TabIndex = 0
        ' 
        ' ClasificatiiVenituriView
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyMain)
        Margin = New Padding(0)
        Name = "ClasificatiiVenituriView"
        Size = New Size(1599, 710)
        CType(gridBuget, ComponentModel.ISupportInitialize).EndInit()
        CType(gridRectificari, ComponentModel.ISupportInitialize).EndInit()
        CType(gridTotal, ComponentModel.ISupportInitialize).EndInit()
        tlyRect.ResumeLayout(False)
        splitRows.Panel1.ResumeLayout(False)
        splitRows.Panel2.ResumeLayout(False)
        splitMain.Panel1.ResumeLayout(False)
        splitMain.Panel2.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        tlyMain.ResumeLayout(False)
        CType(splitRows, ComponentModel.ISupportInitialize).EndInit()
        splitRows.ResumeLayout(False)
        CType(splitMain, ComponentModel.ISupportInitialize).EndInit()
        splitMain.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents pnlCard As Panel
    Friend WithEvents splitMain As SplitContainer
    Friend WithEvents tree As AdvancedTreeControl
    Friend WithEvents splitRows As SplitContainer
    Friend WithEvents tlyRect As KBotTableLayoutPanel
    Friend WithEvents gridBuget As KBotDataView
    Friend WithEvents gridRectificari As KBotDataView
    Friend WithEvents gridTotal As KBotDataView
End Class
