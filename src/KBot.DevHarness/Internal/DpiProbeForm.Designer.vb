Imports KBot.Controls

' The probe window of the DPI report (slice 0066-04). It replays the header band of
' «Dispozitii bugetare» exactly as that designer wrote it (modal form > table > panel >
' SplitContainer > Dock Top table of labels and fields, then a grid), and next to it a column of
' text box / text field / combo / date box / button, once inside a table with fixed rows and once
' loose in a panel with fixed sizes. Coordinates are written at 144 dpi, like the real window, but
' every pixel number goes through the helpers of DpiProbeForm.vb (Sz, Pt, Pd, RowAbs, S), which
' multiply it for the stamp asked for (96, 120 or 144): the form is built exactly as if it had been
' saved on that screen, stamp and numbers together, before the platform's first autoscale.
' The order of the lines is the order of the real window (leaves first, the form takes the tree
' LAST), because that order is part of what is under test.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md).
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DpiProbeForm
    Inherits Global.KBot.Theming.KBotModalForm

    Friend tlyMain As KBotTableLayoutPanel
    Friend capBar As KBotCaptionBar
    Friend pnlWork As Panel
    Friend splitPagina As SplitContainer

    ' Panel2 of the split: the band and the grid under it.
    Friend gridProbe As KBotDataView
    Friend tlyAntet As KBotTableLayoutPanel
    Friend lblNumar As KBotLabel
    Friend lblData As KBotLabel
    Friend lblCcb As KBotLabel
    Friend lblCap As KBotLabel
    Friend txtNumar As KBotTextBox
    Friend dtpData As KBotDatePicker
    Friend txtCcb As KBotTextBox
    Friend cboCap As KBotComboBox

    ' Panel1 of the split: the matrix of fields, in a table and loose.
    Friend tlyLeft As KBotTableLayoutPanel
    Friend txtLeftBox As KBotTextBox
    Friend txtLeftField As KBotTextField
    Friend cboLeft As KBotComboBox
    Friend dtpLeft As KBotDatePicker
    Friend btnLeft As KBotButton
    Friend pnlLoose As Panel
    Friend txtLooseBox As KBotTextBox
    Friend txtLooseField As KBotTextField
    Friend cboLoose As KBotComboBox
    Friend dtpLoose As KBotDatePicker
    Friend btnLoose As KBotButton

    ' Panel2 of the split, at the bottom: the navigation bars, as the real windows hold them
    ' (a vertical bar docked Left with a designer width, a horizontal one with fixed item width).
    Friend pnlNavs As Panel
    Friend navVert As KBotNavList
    Friend navHoriz As KBotNavList

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        tlyMain = New KBotTableLayoutPanel()
        capBar = New KBotCaptionBar()
        pnlWork = New Panel()
        splitPagina = New SplitContainer()
        gridProbe = New KBotDataView()
        tlyAntet = New KBotTableLayoutPanel()
        lblNumar = New KBotLabel()
        lblData = New KBotLabel()
        lblCcb = New KBotLabel()
        lblCap = New KBotLabel()
        txtNumar = New KBotTextBox()
        dtpData = New KBotDatePicker()
        txtCcb = New KBotTextBox()
        cboCap = New KBotComboBox()
        tlyLeft = New KBotTableLayoutPanel()
        txtLeftBox = New KBotTextBox()
        txtLeftField = New KBotTextField()
        cboLeft = New KBotComboBox()
        dtpLeft = New KBotDatePicker()
        btnLeft = New KBotButton()
        pnlLoose = New Panel()
        txtLooseBox = New KBotTextBox()
        txtLooseField = New KBotTextField()
        cboLoose = New KBotComboBox()
        dtpLoose = New KBotDatePicker()
        btnLoose = New KBotButton()
        pnlNavs = New Panel()
        navVert = New KBotNavList()
        navHoriz = New KBotNavList()
        tlyMain.SuspendLayout()
        pnlWork.SuspendLayout()
        CType(splitPagina, System.ComponentModel.ISupportInitialize).BeginInit()
        splitPagina.Panel1.SuspendLayout()
        splitPagina.Panel2.SuspendLayout()
        splitPagina.SuspendLayout()
        CType(gridProbe, System.ComponentModel.ISupportInitialize).BeginInit()
        tlyAntet.SuspendLayout()
        tlyLeft.SuspendLayout()
        pnlLoose.SuspendLayout()
        pnlNavs.SuspendLayout()
        CType(navVert, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(navHoriz, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' tlyMain
        '
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(capBar, 0, 0)
        tlyMain.Controls.Add(pnlWork, 0, 1)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = Pt(3, 3)
        tlyMain.Margin = Pd(0)
        tlyMain.Name = "tlyMain"
        tlyMain.RowCount = 2
        tlyMain.RowStyles.Add(New RowStyle())
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = Sz(1894, 994)
        tlyMain.TabIndex = 0
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Fill
        capBar.Location = Pt(0, 0)
        capBar.Margin = Pd(0)
        capBar.Name = "capBar"
        capBar.ShowMaximize = False
        capBar.ShowTextScaleSlider = False
        capBar.Size = Sz(1894, 66)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT - DPI probe"
        '
        ' pnlWork
        '
        pnlWork.Controls.Add(splitPagina)
        pnlWork.Dock = DockStyle.Fill
        pnlWork.Location = Pt(0, 66)
        pnlWork.Margin = Pd(0)
        pnlWork.Name = "pnlWork"
        pnlWork.Padding = Pd(10, 14, 10, 14)
        pnlWork.Size = Sz(1894, 928)
        pnlWork.TabIndex = 1
        pnlWork.Tag = "Card"
        '
        ' splitPagina
        '
        splitPagina.Dock = DockStyle.Fill
        splitPagina.FixedPanel = FixedPanel.Panel1
        splitPagina.Location = Pt(10, 14)
        splitPagina.Margin = Pd(0)
        splitPagina.Name = "splitPagina"
        splitPagina.Panel1.Controls.Add(pnlLoose)
        splitPagina.Panel1.Controls.Add(tlyLeft)
        splitPagina.Panel2.Controls.Add(gridProbe)
        splitPagina.Panel2.Controls.Add(pnlNavs)
        splitPagina.Panel2.Controls.Add(tlyAntet)
        splitPagina.Panel1MinSize = S(270)
        splitPagina.Panel2MinSize = S(700)
        splitPagina.Size = Sz(1874, 900)
        splitPagina.SplitterDistance = S(420)
        splitPagina.SplitterWidth = S(12)
        splitPagina.TabIndex = 0
        '
        ' gridProbe
        '
        gridProbe.Dock = DockStyle.Fill
        gridProbe.Location = Pt(0, 100)
        gridProbe.Margin = Pd(0)
        gridProbe.Name = "gridProbe"
        gridProbe.ReadOnlyGrid = True
        gridProbe.RowHeight = 24
        gridProbe.Size = Sz(1442, 800)
        gridProbe.TabIndex = 1
        '
        ' tlyAntet (NUMAR, DATA, CCB, CAP) -- the band that clips at 100 / 125 %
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
        tlyAntet.Location = Pt(0, 0)
        tlyAntet.Margin = Pd(0)
        tlyAntet.Name = "tlyAntet"
        tlyAntet.Padding = Pd(10, 6, 2, 8)
        tlyAntet.RowCount = 2
        tlyAntet.RowStyles.Add(RowAbs(34F))
        tlyAntet.RowStyles.Add(RowAbs(46F))
        tlyAntet.Size = Sz(1442, 100)
        tlyAntet.TabIndex = 0
        '
        ' lblNumar
        '
        lblNumar.BorderWidth = 0
        lblNumar.Dock = DockStyle.Fill
        lblNumar.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblNumar.Location = Pt(10, 6)
        lblNumar.Margin = Pd(0, 0, 12, 2)
        lblNumar.Name = "lblNumar"
        lblNumar.Size = Sz(345, 32)
        lblNumar.TabIndex = 0
        lblNumar.Text = "NUMAR"
        lblNumar.TextAlign = ContentAlignment.BottomLeft
        '
        ' lblData
        '
        lblData.BorderWidth = 0
        lblData.Dock = DockStyle.Fill
        lblData.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblData.Location = Pt(367, 6)
        lblData.Margin = Pd(0, 0, 12, 2)
        lblData.Name = "lblData"
        lblData.Size = Sz(345, 32)
        lblData.TabIndex = 1
        lblData.Text = "DATA"
        lblData.TextAlign = ContentAlignment.BottomLeft
        '
        ' lblCcb
        '
        lblCcb.BorderWidth = 0
        lblCcb.Dock = DockStyle.Fill
        lblCcb.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblCcb.Location = Pt(724, 6)
        lblCcb.Margin = Pd(0, 0, 12, 2)
        lblCcb.Name = "lblCcb"
        lblCcb.Size = Sz(345, 32)
        lblCcb.TabIndex = 2
        lblCcb.Text = "CCB"
        lblCcb.TextAlign = ContentAlignment.BottomLeft
        '
        ' lblCap
        '
        lblCap.BorderWidth = 0
        lblCap.Dock = DockStyle.Fill
        lblCap.Font = New Font("Calibri", 9F, FontStyle.Bold)
        lblCap.Location = Pt(1081, 6)
        lblCap.Margin = Pd(0, 0, 12, 2)
        lblCap.Name = "lblCap"
        lblCap.Size = Sz(347, 32)
        lblCap.TabIndex = 3
        lblCap.Text = "CAP"
        lblCap.TextAlign = ContentAlignment.BottomLeft
        '
        ' txtNumar
        '
        txtNumar.Dock = DockStyle.Fill
        txtNumar.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNumar.Location = Pt(10, 40)
        txtNumar.Margin = Pd(0, 0, 12, 6)
        txtNumar.Multiline = False
        txtNumar.Name = "txtNumar"
        txtNumar.Size = Sz(345, 40)
        txtNumar.TabIndex = 4
        txtNumar.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' dtpData
        '
        dtpData.Dock = DockStyle.Fill
        dtpData.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpData.Location = Pt(367, 40)
        dtpData.Margin = Pd(0, 0, 12, 6)
        dtpData.Name = "dtpData"
        dtpData.Size = Sz(345, 40)
        dtpData.TabIndex = 5
        dtpData.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' txtCcb
        '
        txtCcb.Dock = DockStyle.Fill
        txtCcb.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCcb.Location = Pt(724, 40)
        txtCcb.Margin = Pd(0, 0, 12, 6)
        txtCcb.Multiline = False
        txtCcb.Name = "txtCcb"
        txtCcb.Size = Sz(345, 40)
        txtCcb.TabIndex = 6
        txtCcb.TabStop = False
        txtCcb.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' cboCap
        '
        cboCap.Dock = DockStyle.Fill
        cboCap.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboCap.Location = Pt(1081, 40)
        cboCap.Margin = Pd(0, 0, 12, 6)
        cboCap.Name = "cboCap"
        cboCap.Size = Sz(347, 40)
        cboCap.TabIndex = 7
        '
        ' tlyLeft (the same fields, one per fixed row, Dock Top with a fixed height)
        '
        tlyLeft.ColumnCount = 1
        tlyLeft.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyLeft.Controls.Add(txtLeftBox, 0, 0)
        tlyLeft.Controls.Add(txtLeftField, 0, 1)
        tlyLeft.Controls.Add(cboLeft, 0, 2)
        tlyLeft.Controls.Add(dtpLeft, 0, 3)
        tlyLeft.Controls.Add(btnLeft, 0, 4)
        tlyLeft.Dock = DockStyle.Top
        tlyLeft.Location = Pt(0, 0)
        tlyLeft.Margin = Pd(0)
        tlyLeft.Name = "tlyLeft"
        tlyLeft.Padding = Pd(10, 6, 2, 8)
        tlyLeft.RowCount = 5
        tlyLeft.RowStyles.Add(RowAbs(46F))
        tlyLeft.RowStyles.Add(RowAbs(46F))
        tlyLeft.RowStyles.Add(RowAbs(46F))
        tlyLeft.RowStyles.Add(RowAbs(46F))
        tlyLeft.RowStyles.Add(RowAbs(46F))
        tlyLeft.Size = Sz(420, 250)
        tlyLeft.TabIndex = 0
        '
        ' txtLeftBox
        '
        txtLeftBox.Dock = DockStyle.Fill
        txtLeftBox.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLeftBox.Margin = Pd(0, 0, 12, 6)
        txtLeftBox.Multiline = False
        txtLeftBox.Name = "txtLeftBox"
        txtLeftBox.Size = Sz(396, 40)
        txtLeftBox.TabIndex = 0
        txtLeftBox.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' txtLeftField
        '
        txtLeftField.Dock = DockStyle.Fill
        txtLeftField.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLeftField.Margin = Pd(0, 0, 12, 6)
        txtLeftField.Name = "txtLeftField"
        txtLeftField.Size = Sz(396, 40)
        txtLeftField.TabIndex = 1
        '
        ' cboLeft
        '
        cboLeft.Dock = DockStyle.Fill
        cboLeft.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboLeft.Margin = Pd(0, 0, 12, 6)
        cboLeft.Name = "cboLeft"
        cboLeft.Size = Sz(396, 40)
        cboLeft.TabIndex = 2
        '
        ' dtpLeft
        '
        dtpLeft.Dock = DockStyle.Fill
        dtpLeft.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpLeft.Margin = Pd(0, 0, 12, 6)
        dtpLeft.Name = "dtpLeft"
        dtpLeft.Size = Sz(396, 40)
        dtpLeft.TabIndex = 3
        dtpLeft.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' btnLeft
        '
        btnLeft.Dock = DockStyle.Fill
        btnLeft.Margin = Pd(0, 0, 12, 6)
        btnLeft.Name = "btnLeft"
        btnLeft.Size = Sz(396, 40)
        btnLeft.TabIndex = 4
        btnLeft.Text = "Button"
        '
        ' pnlLoose (the same fields, no table: fixed sizes and places)
        '
        pnlLoose.Controls.Add(btnLoose)
        pnlLoose.Controls.Add(dtpLoose)
        pnlLoose.Controls.Add(cboLoose)
        pnlLoose.Controls.Add(txtLooseField)
        pnlLoose.Controls.Add(txtLooseBox)
        pnlLoose.Dock = DockStyle.Fill
        pnlLoose.Location = Pt(0, 250)
        pnlLoose.Margin = Pd(0)
        pnlLoose.Name = "pnlLoose"
        pnlLoose.Size = Sz(420, 650)
        pnlLoose.TabIndex = 1
        '
        ' txtLooseBox
        '
        txtLooseBox.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLooseBox.Location = Pt(10, 10)
        txtLooseBox.Multiline = False
        txtLooseBox.Name = "txtLooseBox"
        txtLooseBox.Size = Sz(300, 40)
        txtLooseBox.TabIndex = 0
        txtLooseBox.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' txtLooseField
        '
        txtLooseField.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLooseField.Location = Pt(10, 60)
        txtLooseField.Name = "txtLooseField"
        txtLooseField.Size = Sz(300, 40)
        txtLooseField.TabIndex = 1
        '
        ' cboLoose
        '
        cboLoose.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboLoose.Location = Pt(10, 110)
        cboLoose.Name = "cboLoose"
        cboLoose.Size = Sz(300, 40)
        cboLoose.TabIndex = 2
        '
        ' dtpLoose
        '
        dtpLoose.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpLoose.Location = Pt(10, 160)
        dtpLoose.Name = "dtpLoose"
        dtpLoose.Size = Sz(300, 40)
        dtpLoose.TabIndex = 3
        dtpLoose.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' btnLoose
        '
        btnLoose.Location = Pt(10, 210)
        btnLoose.Name = "btnLoose"
        btnLoose.Size = Sz(300, 40)
        btnLoose.TabIndex = 4
        btnLoose.Text = "Button"
        '
        ' pnlNavs (the bars, under the grid)
        '
        pnlNavs.Controls.Add(navVert)
        pnlNavs.Controls.Add(navHoriz)
        pnlNavs.Dock = DockStyle.Bottom
        pnlNavs.Location = Pt(0, 500)
        pnlNavs.Margin = Pd(0)
        pnlNavs.Name = "pnlNavs"
        pnlNavs.Size = Sz(1442, 300)
        pnlNavs.TabIndex = 2
        '
        ' navVert: Dock Left with the width the designer wrote (as the real windows do)
        '
        navVert.Dock = DockStyle.Left
        navVert.Location = Pt(0, 54)
        navVert.Margin = Pd(4, 4, 4, 4)
        navVert.Name = "navVert"
        navVert.Orientation = KBotNavOrientation.Vertical
        navVert.Size = Sz(189, 246)
        navVert.TabIndex = 1
        '
        ' navHoriz: items of one fixed width (ItemWidth is logical, so it is NOT restamped)
        '
        navHoriz.Dock = DockStyle.Top
        navHoriz.ItemWidth = 96
        navHoriz.Location = Pt(0, 0)
        navHoriz.Margin = Pd(4, 4, 4, 4)
        navHoriz.Name = "navHoriz"
        navHoriz.Orientation = KBotNavOrientation.Horizontal
        navHoriz.Size = Sz(1442, 54)
        navHoriz.TabIndex = 0
        '
        ' DpiProbeForm
        '
        AutoScaleDimensions = New SizeF(_stamp, _stamp)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = Sz(1900, 1000)
        CaptureAuthored()
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        Margin = Pd(4, 4, 4, 4)
        MinimizeBox = False
        MinimumSize = Sz(1900, 1000)
        Name = "DpiProbeForm"
        Padding = Pd(3, 3, 3, 3)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "DPI probe"
        tlyMain.ResumeLayout(False)
        pnlWork.ResumeLayout(False)
        splitPagina.Panel1.ResumeLayout(False)
        splitPagina.Panel2.ResumeLayout(False)
        CType(splitPagina, System.ComponentModel.ISupportInitialize).EndInit()
        splitPagina.ResumeLayout(False)
        CType(gridProbe, System.ComponentModel.ISupportInitialize).EndInit()
        tlyAntet.ResumeLayout(False)
        tlyLeft.ResumeLayout(False)
        pnlLoose.ResumeLayout(False)
        pnlNavs.ResumeLayout(False)
        CType(navVert, System.ComponentModel.ISupportInitialize).EndInit()
        CType(navHoriz, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

End Class
