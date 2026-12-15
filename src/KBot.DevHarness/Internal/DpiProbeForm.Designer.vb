Imports KBot.Controls

' The probe window of the DPI report (slice 0066-04). It replays the header band of
' «Dispozitii bugetare» exactly as that designer wrote it (modal form > table > panel >
' SplitContainer > Dock Top table of labels and fields, then a grid), and next to it a column of
' text box / text field / combo / date box / button, once inside a table with fixed rows and once
' loose in a panel with fixed sizes. Coordinates are written at 144 dpi, like the real window;
' DpiProbeForm.New restamps them to another dpi on request.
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
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.ShowMaximize = False
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(1894, 66)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "K-BOT - DPI probe"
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
        ' splitPagina
        '
        splitPagina.Dock = DockStyle.Fill
        splitPagina.FixedPanel = FixedPanel.Panel1
        splitPagina.Location = New Point(10, 14)
        splitPagina.Margin = New Padding(0)
        splitPagina.Name = "splitPagina"
        splitPagina.Panel1.Controls.Add(pnlLoose)
        splitPagina.Panel1.Controls.Add(tlyLeft)
        splitPagina.Panel2.Controls.Add(gridProbe)
        splitPagina.Panel2.Controls.Add(tlyAntet)
        splitPagina.Panel1MinSize = 270
        splitPagina.Panel2MinSize = 700
        splitPagina.Size = New Size(1874, 900)
        splitPagina.SplitterDistance = 420
        splitPagina.SplitterWidth = 12
        splitPagina.TabIndex = 0
        '
        ' gridProbe
        '
        gridProbe.Dock = DockStyle.Fill
        gridProbe.Location = New Point(0, 100)
        gridProbe.Margin = New Padding(0)
        gridProbe.Name = "gridProbe"
        gridProbe.ReadOnlyGrid = True
        gridProbe.RowHeight = 24
        gridProbe.Size = New Size(1442, 800)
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
        lblNumar.Text = "NUMAR"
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
        txtNumar.Size = New Size(345, 40)
        txtNumar.TabIndex = 4
        txtNumar.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' dtpData
        '
        dtpData.Dock = DockStyle.Fill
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
        txtCcb.Size = New Size(345, 40)
        txtCcb.TabIndex = 6
        txtCcb.TabStop = False
        txtCcb.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' cboCap
        '
        cboCap.Dock = DockStyle.Fill
        cboCap.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboCap.Location = New Point(1081, 40)
        cboCap.Margin = New Padding(0, 0, 12, 6)
        cboCap.Name = "cboCap"
        cboCap.Size = New Size(347, 40)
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
        tlyLeft.Location = New Point(0, 0)
        tlyLeft.Margin = New Padding(0)
        tlyLeft.Name = "tlyLeft"
        tlyLeft.Padding = New Padding(10, 6, 2, 8)
        tlyLeft.RowCount = 5
        tlyLeft.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tlyLeft.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tlyLeft.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tlyLeft.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tlyLeft.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tlyLeft.Size = New Size(420, 250)
        tlyLeft.TabIndex = 0
        '
        ' txtLeftBox
        '
        txtLeftBox.Dock = DockStyle.Fill
        txtLeftBox.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLeftBox.Margin = New Padding(0, 0, 12, 6)
        txtLeftBox.Multiline = False
        txtLeftBox.Name = "txtLeftBox"
        txtLeftBox.Size = New Size(396, 40)
        txtLeftBox.TabIndex = 0
        txtLeftBox.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' txtLeftField
        '
        txtLeftField.Dock = DockStyle.Fill
        txtLeftField.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLeftField.Margin = New Padding(0, 0, 12, 6)
        txtLeftField.Name = "txtLeftField"
        txtLeftField.Size = New Size(396, 40)
        txtLeftField.TabIndex = 1
        '
        ' cboLeft
        '
        cboLeft.Dock = DockStyle.Fill
        cboLeft.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboLeft.Margin = New Padding(0, 0, 12, 6)
        cboLeft.Name = "cboLeft"
        cboLeft.Size = New Size(396, 40)
        cboLeft.TabIndex = 2
        '
        ' dtpLeft
        '
        dtpLeft.Dock = DockStyle.Fill
        dtpLeft.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpLeft.Margin = New Padding(0, 0, 12, 6)
        dtpLeft.Name = "dtpLeft"
        dtpLeft.Size = New Size(396, 40)
        dtpLeft.TabIndex = 3
        dtpLeft.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' btnLeft
        '
        btnLeft.Dock = DockStyle.Fill
        btnLeft.Margin = New Padding(0, 0, 12, 6)
        btnLeft.Name = "btnLeft"
        btnLeft.Size = New Size(396, 40)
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
        pnlLoose.Location = New Point(0, 250)
        pnlLoose.Margin = New Padding(0)
        pnlLoose.Name = "pnlLoose"
        pnlLoose.Size = New Size(420, 650)
        pnlLoose.TabIndex = 1
        '
        ' txtLooseBox
        '
        txtLooseBox.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLooseBox.Location = New Point(10, 10)
        txtLooseBox.Multiline = False
        txtLooseBox.Name = "txtLooseBox"
        txtLooseBox.Size = New Size(300, 40)
        txtLooseBox.TabIndex = 0
        txtLooseBox.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' txtLooseField
        '
        txtLooseField.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLooseField.Location = New Point(10, 60)
        txtLooseField.Name = "txtLooseField"
        txtLooseField.Size = New Size(300, 40)
        txtLooseField.TabIndex = 1
        '
        ' cboLoose
        '
        cboLoose.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboLoose.Location = New Point(10, 110)
        cboLoose.Name = "cboLoose"
        cboLoose.Size = New Size(300, 40)
        cboLoose.TabIndex = 2
        '
        ' dtpLoose
        '
        dtpLoose.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpLoose.Location = New Point(10, 160)
        dtpLoose.Name = "dtpLoose"
        dtpLoose.Size = New Size(300, 40)
        dtpLoose.TabIndex = 3
        dtpLoose.TextPadding = New Padding(4, 0, 4, 0)
        '
        ' btnLoose
        '
        btnLoose.Location = New Point(10, 210)
        btnLoose.Name = "btnLoose"
        btnLoose.Size = New Size(300, 40)
        btnLoose.TabIndex = 4
        btnLoose.Text = "Button"
        '
        ' DpiProbeForm
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1900, 1000)
        Controls.Add(tlyMain)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        MinimizeBox = False
        MinimumSize = New Size(1900, 1000)
        Name = "DpiProbeForm"
        Padding = New Padding(3, 3, 3, 3)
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
        ResumeLayout(False)
    End Sub

End Class
