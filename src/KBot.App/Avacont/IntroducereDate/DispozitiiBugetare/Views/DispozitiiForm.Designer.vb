Imports KBot.Controls

' «Dispozitii bugetare» window (slice DISP-06, a MODAL window like «Ordine de plata»: 1900 x 1000 px at 150 % = 1267 x 667 at 96 dpi).
' The operator's sketch: the tree of the orders at the left; at the right a band with number / date / CCB / chapter and under it the grid of the order,
' grouped by form, then by title, one row per classification, with the total at the bottom. The buttons stand in the ribbon of the main window.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi; the widths of the grid columns are logical.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DispozitiiForm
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
        Dim colForma As KBotDataColumn = New KBotDataColumn()
        Dim colTitlu As KBotDataColumn = New KBotDataColumn()
        Dim colClsf As KBotDataColumn = New KBotDataColumn()
        Dim colExplicatie As KBotDataColumn = New KBotDataColumn()
        Dim colSuma As KBotDataColumn = New KBotDataColumn()
        Dim lvlForma As KBotGroupLevel = New KBotGroupLevel()
        Dim lvlTitlu As KBotGroupLevel = New KBotGroupLevel()
        tips = New KBotToolTip(components)
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlWork = New Panel()
        splitPagina = New SplitContainer()
        treeDisp = New AdvancedTreeControl()
        gridDisp = New KBotDataView()
        tlyAntet = New KBotTableLayoutPanel()
        lblNumar = New KBotLabel()
        lblData = New KBotLabel()
        lblCcb = New KBotLabel()
        lblCap = New KBotLabel()
        txtNumar = New KBotTextBox()
        dtpData = New KBotDatePicker()
        txtCcb = New KBotTextBox()
        cboCap = New KBotComboBox()
        tlyMain.SuspendLayout()
        pnlWork.SuspendLayout()
        CType(splitPagina, ComponentModel.ISupportInitialize).BeginInit()
        splitPagina.Panel1.SuspendLayout()
        splitPagina.Panel2.SuspendLayout()
        splitPagina.SuspendLayout()
        CType(gridDisp, ComponentModel.ISupportInitialize).BeginInit()
        tlyAntet.SuspendLayout()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlWork, 0, 1)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(3, 3)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = New Size(1894, 994)
        tlyMain.TabIndex = 0
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Fill
        capBar.IconImage = My.Resources.Resources.credit_card
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = True
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(1894, 66)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT — Dispoziții bugetare"
        '
        ' pnlWork
        '
        pnlWork.Controls.Add(splitPagina)
        pnlWork.Dock = DockStyle.Fill
        pnlWork.Location = New Point(0, 66)
        pnlWork.Margin = New Padding(0)
        pnlWork.Name = "pnlWork"
        pnlWork.Padding = New Padding(10, 14, 10, 14)
        pnlWork.Size = New Size(1894, 928)
        pnlWork.TabIndex = 1
        pnlWork.Tag = "Card"
        '
        ' splitPagina (the tree at the left, the order at the right)
        '
        splitPagina.Dock = DockStyle.Fill
        splitPagina.FixedPanel = FixedPanel.Panel1
        splitPagina.Location = New Point(10, 14)
        splitPagina.Margin = New Padding(0)
        splitPagina.Name = "splitPagina"
        splitPagina.Panel1.Controls.Add(treeDisp)
        splitPagina.Panel2.Controls.Add(gridDisp)
        splitPagina.Panel2.Controls.Add(tlyAntet)
        splitPagina.Panel1MinSize = 270
        splitPagina.Panel2MinSize = 700
        splitPagina.Size = New Size(1874, 900)
        splitPagina.SplitterDistance = 420
        splitPagina.SplitterWidth = 12
        splitPagina.TabIndex = 0
        '
        ' treeDisp (the header button chooses the list: new orders from the statements, or the existing ones)
        '
        treeDisp.ClickOnKeyNavigation = True
        treeDisp.Dock = DockStyle.Fill
        treeDisp.HeaderCaption = " DISPOZIȚII"
        treeDisp.HeaderIconSize = New Size(18, 18)
        treeDisp.HeaderLeftIcon = My.Resources.Resources.folder_open
        treeDisp.HeaderRightIcon = My.Resources.Resources.menu
        treeDisp.HeaderRightIconTooltip = "Ce arată arborele:" & vbLf & "dispoziții noi (din extrase) sau dispoziții existente."
        treeDisp.HeaderVisible = True
        treeDisp.Indent = 14
        treeDisp.LeftIconSize = New Size(16, 16)
        treeDisp.Location = New Point(0, 0)
        treeDisp.Margin = New Padding(0)
        treeDisp.Name = "treeDisp"
        treeDisp.Size = New Size(420, 900)
        treeDisp.TabIndex = 0
        '
        ' gridDisp (grouped by form, then by title; one row per classification; total in the footer)
        '
        gridDisp.AutoSizeColumnsMode = KBotAutoSizeMode.None
        colForma.FormatString = Nothing
        colForma.HeaderText = "Forma"
        colForma.HeaderTextAlign = ContentAlignment.MiddleCenter
        colForma.Key = "forma"
        colForma.OptionGroup = Nothing
        colForma.ReadOnly = True
        colForma.Visible = KBotColumnVisibility.Hidden
        colForma.Width = 80
        gridDisp.Columns.Add(colForma)
        colTitlu.FormatString = Nothing
        colTitlu.HeaderText = "Titlu"
        colTitlu.HeaderTextAlign = ContentAlignment.MiddleCenter
        colTitlu.Key = "titlu"
        colTitlu.OptionGroup = Nothing
        colTitlu.ReadOnly = True
        colTitlu.Visible = KBotColumnVisibility.Hidden
        colTitlu.Width = 80
        gridDisp.Columns.Add(colTitlu)
        colClsf.FormatString = Nothing
        colClsf.HeaderText = "Clasificație"
        colClsf.HeaderTextAlign = ContentAlignment.MiddleCenter
        colClsf.Key = "clsf"
        colClsf.OptionGroup = Nothing
        colClsf.ReadOnly = True
        colClsf.Width = 220
        gridDisp.Columns.Add(colClsf)
        colExplicatie.FormatString = Nothing
        colExplicatie.HeaderText = "Explicație"
        colExplicatie.HeaderTextAlign = ContentAlignment.MiddleCenter
        colExplicatie.Key = "explicatie"
        colExplicatie.OptionGroup = Nothing
        colExplicatie.Width = 460
        gridDisp.Columns.Add(colExplicatie)
        colSuma.ValueType = KBotValueType.Number
        colSuma.TextAlign = ContentAlignment.MiddleRight
        colSuma.Aggregate = KBotAggregate.Sum
        colSuma.FormatString = "N2"
        colSuma.AggregateFormatString = "N2"
        colSuma.HeaderText = "Suma"
        colSuma.HeaderTextAlign = ContentAlignment.MiddleCenter
        colSuma.Key = "suma"
        colSuma.OptionGroup = Nothing
        colSuma.Width = 160
        gridDisp.Columns.Add(colSuma)
        gridDisp.Dock = DockStyle.Fill
        gridDisp.FooterCaption = "TOTAL"
        gridDisp.FooterVisible = True
        lvlForma.ColumnKey = "forma"
        lvlForma.HeaderCaptionFormat = "Forma {1}"
        lvlForma.ShowFooter = False
        lvlForma.ShowFooterAggregates = False
        lvlForma.ShowHeaderAggregates = True
        gridDisp.Groups.Add(lvlForma)
        lvlTitlu.ColumnKey = "titlu"
        lvlTitlu.HeaderCaptionFormat = "Titlu {1}"
        lvlTitlu.ShowFooter = False
        lvlTitlu.ShowFooterAggregates = False
        lvlTitlu.ShowHeaderAggregates = True
        gridDisp.Groups.Add(lvlTitlu)
        gridDisp.Location = New Point(0, 100)
        gridDisp.Margin = New Padding(0)
        gridDisp.Name = "gridDisp"
        gridDisp.ReadOnlyGrid = True
        gridDisp.RowHeight = 24
        gridDisp.Size = New Size(1442, 800)
        gridDisp.TabIndex = 1
        '
        ' tlyAntet (NUMAR, DATA, CCB, CAP)
        '
        tlyAntet.AutoFitToTheme = False
        tlyAntet.ColumnCount = 4
        tlyAntet.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlyAntet.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlyAntet.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlyAntet.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlyAntet.Controls.Add(lblNumar, 0, 0)
        tlyAntet.Controls.Add(lblData, 1, 0)
        tlyAntet.Controls.Add(lblCcb, 2, 0)
        tlyAntet.Controls.Add(lblCap, 3, 0)
        tlyAntet.Controls.Add(txtNumar, 0, 1)
        tlyAntet.Controls.Add(dtpData, 1, 1)
        tlyAntet.Controls.Add(txtCcb, 2, 1)
        tlyAntet.Controls.Add(cboCap, 3, 1)
        tlyAntet.Dock = DockStyle.Top
        tlyAntet.Location = New Point(0, 0)
        tlyAntet.Margin = New Padding(0)
        tlyAntet.Name = "tlyAntet"
        tlyAntet.Padding = New Padding(10, 6, 2, 8)
        tlyAntet.RowCount = 2
        tlyAntet.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        tlyAntet.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tlyAntet.Size = New Size(1442, 100)
        tlyAntet.TabIndex = 0
        '
        ' lblNumar
        '
        lblNumar.BorderWidth = 0
        lblNumar.Dock = DockStyle.Fill
        lblNumar.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblNumar.Location = New Point(10, 6)
        lblNumar.Margin = New Padding(0, 0, 12, 2)
        lblNumar.Name = "lblNumar"
        lblNumar.Size = New Size(345, 32)
        lblNumar.TabIndex = 0
        lblNumar.Text = "NUMĂR"
        lblNumar.TextAlign = ContentAlignment.BottomLeft
        '
        ' lblData
        '
        lblData.BorderWidth = 0
        lblData.Dock = DockStyle.Fill
        lblData.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblData.Location = New Point(367, 6)
        lblData.Margin = New Padding(0, 0, 12, 2)
        lblData.Name = "lblData"
        lblData.Size = New Size(345, 32)
        lblData.TabIndex = 1
        lblData.Text = "DATA"
        lblData.TextAlign = ContentAlignment.BottomLeft
        '
        ' lblCcb
        '
        lblCcb.BorderWidth = 0
        lblCcb.Dock = DockStyle.Fill
        lblCcb.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblCcb.Location = New Point(724, 6)
        lblCcb.Margin = New Padding(0, 0, 12, 2)
        lblCcb.Name = "lblCcb"
        lblCcb.Size = New Size(345, 32)
        lblCcb.TabIndex = 2
        lblCcb.Text = "CCB"
        lblCcb.TextAlign = ContentAlignment.BottomLeft
        tips.SetToolTipHeader(lblCcb, "Cont credite bugetare")
        tips.SetToolTipText(lblCcb, "Sectorul și sursa subunității.")
        '
        ' lblCap
        '
        lblCap.BorderWidth = 0
        lblCap.Dock = DockStyle.Fill
        lblCap.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblCap.Location = New Point(1081, 6)
        lblCap.Margin = New Padding(0, 0, 12, 2)
        lblCap.Name = "lblCap"
        lblCap.Size = New Size(347, 32)
        lblCap.TabIndex = 3
        lblCap.Text = "CAP"
        lblCap.TextAlign = ContentAlignment.BottomLeft
        '
        ' txtNumar
        '
        txtNumar.Dock = DockStyle.Fill
        txtNumar.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNumar.Location = New Point(10, 40)
        txtNumar.Margin = New Padding(0, 0, 12, 6)
        txtNumar.Multiline = False
        txtNumar.Name = "txtNumar"
        txtNumar.ReadOnly = True
        txtNumar.Size = New Size(345, 40)
        txtNumar.TabIndex = 4
        txtNumar.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' dtpData
        '
        dtpData.Dock = DockStyle.Fill
        dtpData.Enabled = False
        dtpData.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpData.Location = New Point(367, 40)
        dtpData.Margin = New Padding(0, 0, 12, 6)
        dtpData.Name = "dtpData"
        dtpData.Size = New Size(345, 40)
        dtpData.TabIndex = 5
        dtpData.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' txtCcb
        '
        txtCcb.Dock = DockStyle.Fill
        txtCcb.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCcb.Location = New Point(724, 40)
        txtCcb.Margin = New Padding(0, 0, 12, 6)
        txtCcb.Multiline = False
        txtCcb.Name = "txtCcb"
        txtCcb.ReadOnly = True
        txtCcb.Size = New Size(345, 40)
        txtCcb.TabIndex = 6
        txtCcb.TabStop = False
        txtCcb.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' cboCap
        '
        cboCap.Dock = DockStyle.Fill
        cboCap.Enabled = False
        cboCap.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboCap.Location = New Point(1081, 40)
        cboCap.Margin = New Padding(0, 0, 12, 6)
        cboCap.Name = "cboCap"
        cboCap.Size = New Size(347, 40)
        cboCap.TabIndex = 7
        '
        ' DispozitiiForm
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1900, 1000)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        MinimizeBox = False
        MinimumSize = New Size(1900, 1000)
        Name = "DispozitiiForm"
        Padding = New Padding(3, 3, 3, 3)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "K-BOT — Dispoziții bugetare"
        tlyMain.ResumeLayout(False)
        pnlWork.ResumeLayout(False)
        splitPagina.Panel1.ResumeLayout(False)
        splitPagina.Panel2.ResumeLayout(False)
        CType(splitPagina, ComponentModel.ISupportInitialize).EndInit()
        splitPagina.ResumeLayout(False)
        CType(gridDisp, ComponentModel.ISupportInitialize).EndInit()
        tlyAntet.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlWork As Panel
    Friend WithEvents splitPagina As SplitContainer
    Friend WithEvents treeDisp As AdvancedTreeControl
    Friend WithEvents gridDisp As KBotDataView
    Friend WithEvents tlyAntet As KBotTableLayoutPanel
    Friend WithEvents lblNumar As KBotLabel
    Friend WithEvents lblData As KBotLabel
    Friend WithEvents lblCcb As KBotLabel
    Friend WithEvents lblCap As KBotLabel
    Friend WithEvents txtNumar As KBotTextBox
    Friend WithEvents dtpData As KBotDatePicker
    Friend WithEvents txtCcb As KBotTextBox
    Friend WithEvents cboCap As KBotComboBox
End Class
