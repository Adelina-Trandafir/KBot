Imports KBot.Controls

' The «Partener asociat» window of a bank of the scholarships (slice AV20-13; plan docs/PLANS/PLAN_AV_BURSE.md §5.6): the bank and the partner it is associated with.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BurseBancaPartenerForm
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
        tips = New KBotToolTip(components)
        pnlCard = New Panel()
        tlyCorp = New KBotTableLayoutPanel()
        lblBanca = New Label()
        txtBanca = New KBotTextBox()
        lblPartener = New Label()
        cmbPartener = New KBotComboBox()
        pnlJos = New Panel()
        tlyButoane = New KBotTableLayoutPanel()
        btnRenunta = New Button()
        btnFara = New Button()
        btnSalveaza = New Button()
        capBar = New KBotCaptionBar()
        pnlCard.SuspendLayout()
        tlyCorp.SuspendLayout()
        pnlJos.SuspendLayout()
        tlyButoane.SuspendLayout()
        SuspendLayout()
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyCorp)
        pnlCard.Controls.Add(pnlJos)
        pnlCard.Controls.Add(capBar)
        pnlCard.Dock = DockStyle.Fill
        pnlCard.Location = New Point(2, 2)
        pnlCard.Margin = New Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(1096, 356)
        pnlCard.TabIndex = 0
        pnlCard.Tag = "Card"
        '
        ' tlyCorp
        '
        tlyCorp.ColumnCount = 2
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180F))
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyCorp.Controls.Add(lblBanca, 0, 0)
        tlyCorp.Controls.Add(txtBanca, 1, 0)
        tlyCorp.Controls.Add(lblPartener, 0, 1)
        tlyCorp.Controls.Add(cmbPartener, 1, 1)
        tlyCorp.Dock = DockStyle.Fill
        tlyCorp.Location = New Point(0, 66)
        tlyCorp.Margin = New Padding(0)
        tlyCorp.Name = "tlyCorp"
        tlyCorp.Padding = New Padding(21, 24, 21, 6)
        tlyCorp.RowCount = 3
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 60F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 60F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCorp.Size = New Size(1096, 206)
        tlyCorp.TabIndex = 0
        '
        ' lblBanca
        '
        lblBanca.Dock = DockStyle.Fill
        lblBanca.Location = New Point(21, 24)
        lblBanca.Margin = New Padding(0)
        lblBanca.Name = "lblBanca"
        lblBanca.Size = New Size(180, 60)
        lblBanca.TabIndex = 0
        lblBanca.Text = "Banca"
        lblBanca.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtBanca
        '
        txtBanca.Dock = DockStyle.Fill
        txtBanca.Font = New Font("Calibri", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtBanca.HorizontalScrollBarPadding = New Padding(0)
        txtBanca.Location = New Point(201, 28)
        txtBanca.Margin = New Padding(0, 4, 0, 4)
        txtBanca.Multiline = False
        txtBanca.Name = "txtBanca"
        txtBanca.ReadOnly = True
        txtBanca.ScrollBars = ScrollBars.None
        txtBanca.Size = New Size(874, 52)
        txtBanca.TabIndex = 1
        txtBanca.TextPadding = New Padding(8, 0, 8, 0)
        txtBanca.VerticalScrollBarPadding = New Padding(0)
        '
        ' lblPartener
        '
        lblPartener.Dock = DockStyle.Fill
        lblPartener.Location = New Point(21, 84)
        lblPartener.Margin = New Padding(0)
        lblPartener.Name = "lblPartener"
        lblPartener.Size = New Size(180, 60)
        lblPartener.TabIndex = 2
        lblPartener.Text = "Partener"
        lblPartener.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbPartener
        '
        cmbPartener.Dock = DockStyle.Fill
        cmbPartener.Editable = True
        cmbPartener.FindAsYouType = True
        cmbPartener.FindInItemOrder = True
        cmbPartener.FitDropDownToWorkingArea = True
        cmbPartener.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbPartener.Location = New Point(201, 88)
        cmbPartener.Margin = New Padding(0, 4, 0, 4)
        cmbPartener.MaxDropDownItems = 15
        cmbPartener.Name = "cmbPartener"
        cmbPartener.PlaceholderText = "Alegeți partenerul băncii"
        cmbPartener.Size = New Size(874, 52)
        cmbPartener.TabIndex = 3
        tips.SetToolTipHeader(cmbPartener, "Partenerul băncii")
        tips.SetToolTipText(cmbPartener, "Partenerul cu care se fac operațiile contabile ale burselor băncii și, la «un singur ordin de plată», ordinul de plată. Se pot căuta cuvinte din denumire sau codul fiscal.")
        '
        ' pnlJos
        '
        pnlJos.Controls.Add(tlyButoane)
        pnlJos.Dock = DockStyle.Bottom
        pnlJos.Location = New Point(0, 272)
        pnlJos.Margin = New Padding(0)
        pnlJos.Name = "pnlJos"
        pnlJos.Padding = New Padding(21, 12, 21, 12)
        pnlJos.Size = New Size(1096, 84)
        pnlJos.TabIndex = 1
        pnlJos.Tag = "Card"
        '
        ' tlyButoane
        '
        tlyButoane.ColumnCount = 4
        tlyButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200F))
        tlyButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 300F))
        tlyButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200F))
        tlyButoane.Controls.Add(btnRenunta, 0, 0)
        tlyButoane.Controls.Add(btnFara, 2, 0)
        tlyButoane.Controls.Add(btnSalveaza, 3, 0)
        tlyButoane.Dock = DockStyle.Fill
        tlyButoane.Location = New Point(21, 12)
        tlyButoane.Margin = New Padding(0)
        tlyButoane.Name = "tlyButoane"
        tlyButoane.RowCount = 1
        tlyButoane.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyButoane.Size = New Size(1054, 60)
        tlyButoane.TabIndex = 0
        '
        ' btnRenunta
        '
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.Dock = DockStyle.Fill
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Location = New Point(0, 0)
        btnRenunta.Margin = New Padding(0)
        btnRenunta.Name = "btnRenunta"
        btnRenunta.Size = New Size(200, 60)
        btnRenunta.TabIndex = 1
        btnRenunta.Text = "Renunță"
        btnRenunta.UseVisualStyleBackColor = True
        '
        ' btnFara
        '
        btnFara.Dock = DockStyle.Fill
        btnFara.FlatStyle = FlatStyle.Flat
        btnFara.Location = New Point(554, 0)
        btnFara.Margin = New Padding(0, 0, 12, 0)
        btnFara.Name = "btnFara"
        btnFara.Size = New Size(288, 60)
        btnFara.TabIndex = 2
        btnFara.Text = "Fără partener"
        tips.SetToolTipText(btnFara, "Scoate asocierea băncii cu un partener.")
        btnFara.UseVisualStyleBackColor = True
        '
        ' btnSalveaza
        '
        btnSalveaza.Dock = DockStyle.Fill
        btnSalveaza.FlatStyle = FlatStyle.Flat
        btnSalveaza.Location = New Point(854, 0)
        btnSalveaza.Margin = New Padding(0)
        btnSalveaza.Name = "btnSalveaza"
        btnSalveaza.Size = New Size(200, 60)
        btnSalveaza.TabIndex = 0
        btnSalveaza.Text = "Salvează"
        btnSalveaza.UseVisualStyleBackColor = True
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Top
        capBar.IconImage = My.Resources.Resources.cells
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(1096, 66)
        capBar.TabIndex = 2
        capBar.TabStop = False
        capBar.Text = "Partener asociat"
        '
        ' BurseBancaPartenerForm
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(1100, 360)
        Controls.Add(pnlCard)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(900, 340)
        Name = "BurseBancaPartenerForm"
        Padding = New Padding(2, 2, 2, 2)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Partener asociat"
        pnlCard.ResumeLayout(False)
        tlyCorp.ResumeLayout(False)
        pnlJos.ResumeLayout(False)
        tlyButoane.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents pnlCard As Panel
    Friend WithEvents tlyCorp As KBotTableLayoutPanel
    Friend WithEvents lblBanca As Label
    Friend WithEvents txtBanca As KBotTextBox
    Friend WithEvents lblPartener As Label
    Friend WithEvents cmbPartener As KBotComboBox
    Friend WithEvents pnlJos As Panel
    Friend WithEvents tlyButoane As KBotTableLayoutPanel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnFara As Button
    Friend WithEvents btnSalveaza As Button
    Friend WithEvents capBar As KBotCaptionBar
End Class
