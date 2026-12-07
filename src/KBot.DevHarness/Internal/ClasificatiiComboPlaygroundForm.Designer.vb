<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ClasificatiiComboPlaygroundForm
    Inherits KBot.Theming.KBotThemedForm

    ' The ClasificatiiCombo bench (slice CC00-01): the control on the right with a readout of what it did, a property grid on the left bound to it
    ' (or to the settings of one of the two classification columns of the grid below), and under the control a KBotDataView whose two combo
    ' columns use the same tree as their cell editor. House rule: every control is declared here.

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents btnClassic As System.Windows.Forms.Button
    Friend WithEvents btnDark As System.Windows.Forms.Button
    Friend WithEvents btnModern As System.Windows.Forms.Button

    Friend WithEvents pnlButtons As System.Windows.Forms.Panel
    Friend WithEvents btnPass As System.Windows.Forms.Button
    Friend WithEvents btnFail As System.Windows.Forms.Button

    Friend WithEvents pnlLeft As System.Windows.Forms.Panel
    Friend WithEvents prop As System.Windows.Forms.PropertyGrid
    Friend WithEvents btnClearText As System.Windows.Forms.Button
    Friend WithEvents btnPartialText As System.Windows.Forms.Button
    Friend WithEvents btnPickOne As System.Windows.Forms.Button
    Friend WithEvents btnClearSelection As System.Windows.Forms.Button
    Friend WithEvents btnReload As System.Windows.Forms.Button
    Friend WithEvents cboTarget As System.Windows.Forms.ComboBox
    Friend WithEvents lblTarget As System.Windows.Forms.Label

    Friend WithEvents pnlRight As System.Windows.Forms.Panel
    Friend WithEvents gridClsf As KBot.Controls.KBotDataView
    Friend WithEvents lblGrid As System.Windows.Forms.Label
    Friend WithEvents lblReadout As System.Windows.Forms.Label
    Friend WithEvents cbo As KBot.Controls.ClasificatiiCombo
    Friend WithEvents lblCombo As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlTop = New Panel()
        btnClassic = New Button()
        btnDark = New Button()
        btnModern = New Button()
        pnlButtons = New Panel()
        btnPass = New Button()
        btnFail = New Button()
        pnlLeft = New Panel()
        prop = New PropertyGrid()
        btnClearText = New Button()
        btnPartialText = New Button()
        btnPickOne = New Button()
        btnClearSelection = New Button()
        btnReload = New Button()
        cboTarget = New ComboBox()
        lblTarget = New Label()
        pnlRight = New Panel()
        gridClsf = New Controls.KBotDataView()
        lblGrid = New Label()
        lblReadout = New Label()
        cbo = New Controls.ClasificatiiCombo()
        lblCombo = New Label()
        pnlTop.SuspendLayout()
        pnlButtons.SuspendLayout()
        pnlLeft.SuspendLayout()
        pnlRight.SuspendLayout()
        SuspendLayout()
        '
        ' pnlTop
        '
        pnlTop.Controls.Add(btnModern)
        pnlTop.Controls.Add(btnDark)
        pnlTop.Controls.Add(btnClassic)
        pnlTop.Dock = DockStyle.Top
        pnlTop.Location = New Point(0, 0)
        pnlTop.Name = "pnlTop"
        pnlTop.Padding = New Padding(6)
        pnlTop.Size = New Size(1100, 48)
        pnlTop.TabIndex = 0
        '
        ' btnClassic
        '
        btnClassic.Dock = DockStyle.Left
        btnClassic.Name = "btnClassic"
        btnClassic.Size = New Size(90, 36)
        btnClassic.TabIndex = 0
        btnClassic.Text = "Classic"
        btnClassic.UseVisualStyleBackColor = True
        '
        ' btnDark
        '
        btnDark.Dock = DockStyle.Left
        btnDark.Name = "btnDark"
        btnDark.Size = New Size(90, 36)
        btnDark.TabIndex = 1
        btnDark.Text = "Dark"
        btnDark.UseVisualStyleBackColor = True
        '
        ' btnModern
        '
        btnModern.Dock = DockStyle.Left
        btnModern.Name = "btnModern"
        btnModern.Size = New Size(90, 36)
        btnModern.TabIndex = 2
        btnModern.Text = "Modern"
        btnModern.UseVisualStyleBackColor = True
        '
        ' pnlButtons
        '
        pnlButtons.Controls.Add(btnFail)
        pnlButtons.Controls.Add(btnPass)
        pnlButtons.Dock = DockStyle.Bottom
        pnlButtons.Location = New Point(0, 612)
        pnlButtons.Name = "pnlButtons"
        pnlButtons.Padding = New Padding(6)
        pnlButtons.Size = New Size(1100, 48)
        pnlButtons.TabIndex = 3
        '
        ' btnPass
        '
        btnPass.DialogResult = DialogResult.OK
        btnPass.Dock = DockStyle.Right
        btnPass.Name = "btnPass"
        btnPass.Size = New Size(90, 36)
        btnPass.TabIndex = 0
        btnPass.Text = "Pass"
        btnPass.UseVisualStyleBackColor = True
        '
        ' btnFail
        '
        btnFail.DialogResult = DialogResult.Cancel
        btnFail.Dock = DockStyle.Right
        btnFail.Name = "btnFail"
        btnFail.Size = New Size(90, 36)
        btnFail.TabIndex = 1
        btnFail.Text = "Fail"
        btnFail.UseVisualStyleBackColor = True
        '
        ' pnlLeft
        '
        ' The property grid fills; the switches sit above it (Fill added first, then the Top ones from the bottom up).
        pnlLeft.Controls.Add(prop)
        pnlLeft.Controls.Add(btnClearText)
        pnlLeft.Controls.Add(btnPartialText)
        pnlLeft.Controls.Add(btnPickOne)
        pnlLeft.Controls.Add(btnClearSelection)
        pnlLeft.Controls.Add(btnReload)
        pnlLeft.Controls.Add(cboTarget)
        pnlLeft.Controls.Add(lblTarget)
        pnlLeft.Dock = DockStyle.Left
        pnlLeft.Location = New Point(0, 48)
        pnlLeft.Name = "pnlLeft"
        pnlLeft.Padding = New Padding(6)
        pnlLeft.Size = New Size(400, 564)
        pnlLeft.TabIndex = 1
        '
        ' prop
        '
        ' The grid IS the complete list of properties: the "K-BOT Clasificatii" and "K-BOT Combo" categories come off the control's own attributes.
        prop.Dock = DockStyle.Fill
        prop.HelpVisible = True
        prop.Name = "prop"
        prop.PropertySort = PropertySort.CategorizedAlphabetical
        prop.TabIndex = 7
        prop.ToolbarVisible = True
        '
        ' btnClearText
        '
        btnClearText.Dock = DockStyle.Top
        btnClearText.Name = "btnClearText"
        btnClearText.Size = New Size(388, 32)
        btnClearText.TabIndex = 6
        btnClearText.Text = "Goleste textul (fara selectie)"
        btnClearText.UseVisualStyleBackColor = True
        '
        ' btnPartialText
        '
        btnPartialText.Dock = DockStyle.Top
        btnPartialText.Name = "btnPartialText"
        btnPartialText.Size = New Size(388, 32)
        btnPartialText.TabIndex = 5
        btnPartialText.Text = "Scrie in text doar 20.01 (neales)"
        btnPartialText.UseVisualStyleBackColor = True
        '
        ' btnPickOne
        '
        btnPickOne.Dock = DockStyle.Top
        btnPickOne.Name = "btnPickOne"
        btnPickOne.Size = New Size(388, 32)
        btnPickOne.TabIndex = 4
        btnPickOne.Text = "Alege din cod 65.02.04.02.20.01.03"
        btnPickOne.UseVisualStyleBackColor = True
        '
        ' btnClearSelection
        '
        btnClearSelection.Dock = DockStyle.Top
        btnClearSelection.Name = "btnClearSelection"
        btnClearSelection.Size = New Size(388, 32)
        btnClearSelection.TabIndex = 3
        btnClearSelection.Text = "Fara selectie"
        btnClearSelection.UseVisualStyleBackColor = True
        '
        ' btnReload
        '
        btnReload.Dock = DockStyle.Top
        btnReload.Name = "btnReload"
        btnReload.Size = New Size(388, 32)
        btnReload.TabIndex = 2
        btnReload.Text = "Reincarca lista de proba"
        btnReload.UseVisualStyleBackColor = True
        '
        ' cboTarget
        '
        cboTarget.Dock = DockStyle.Top
        cboTarget.DropDownStyle = ComboBoxStyle.DropDownList
        cboTarget.Name = "cboTarget"
        cboTarget.Size = New Size(388, 33)
        cboTarget.TabIndex = 1
        '
        ' lblTarget
        '
        lblTarget.Dock = DockStyle.Top
        lblTarget.Name = "lblTarget"
        lblTarget.Size = New Size(388, 26)
        lblTarget.TabIndex = 0
        lblTarget.Text = "Proprietatile arata:"
        lblTarget.TextAlign = ContentAlignment.BottomLeft
        '
        ' pnlRight
        '
        pnlRight.Controls.Add(gridClsf)
        pnlRight.Controls.Add(lblGrid)
        pnlRight.Controls.Add(lblReadout)
        pnlRight.Controls.Add(cbo)
        pnlRight.Controls.Add(lblCombo)
        pnlRight.Dock = DockStyle.Fill
        pnlRight.Location = New Point(400, 48)
        pnlRight.Name = "pnlRight"
        pnlRight.Padding = New Padding(12)
        pnlRight.Size = New Size(700, 564)
        pnlRight.TabIndex = 2
        '
        ' gridClsf
        '
        ' No header / footer property is set here: the look is the control's (house rule). The two combo columns are added in code.
        gridClsf.Dock = DockStyle.Fill
        gridClsf.Name = "gridClsf"
        gridClsf.TabIndex = 4
        '
        ' lblGrid
        '
        lblGrid.Dock = DockStyle.Top
        lblGrid.Name = "lblGrid"
        lblGrid.Size = New Size(676, 28)
        lblGrid.TabIndex = 3
        lblGrid.Text = "In grila (dublu clic / F2 pe o celula de clasificatie): doua coloane, fiecare cu setarile ei"
        lblGrid.TextAlign = ContentAlignment.BottomLeft
        '
        ' lblReadout
        '
        lblReadout.Dock = DockStyle.Top
        lblReadout.Font = New Font("Consolas", 9.0F)
        lblReadout.Name = "lblReadout"
        lblReadout.Padding = New Padding(4)
        lblReadout.Size = New Size(676, 150)
        lblReadout.TabIndex = 2
        '
        ' cbo
        '
        ' The control under test, docked Top with a fixed height like every combo on a real form. Nothing is set here: a freshly dropped one writes no property line.
        cbo.Dock = DockStyle.Top
        cbo.Name = "cbo"
        cbo.Size = New Size(676, 33)
        cbo.TabIndex = 1
        '
        ' lblCombo
        '
        lblCombo.Dock = DockStyle.Top
        lblCombo.Name = "lblCombo"
        lblCombo.Size = New Size(676, 28)
        lblCombo.TabIndex = 0
        lblCombo.Text = "ClasificatiiCombo"
        lblCombo.TextAlign = ContentAlignment.BottomLeft
        '
        ' ClasificatiiComboPlaygroundForm
        '
        AcceptButton = btnPass
        AutoScaleDimensions = New SizeF(144.0F, 144.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnFail
        ClientSize = New Size(1100, 660)
        Controls.Add(pnlRight)
        Controls.Add(pnlLeft)
        Controls.Add(pnlButtons)
        Controls.Add(pnlTop)
        Name = "ClasificatiiComboPlaygroundForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "ClasificatiiCombo - harness (CC00-01)"
        pnlTop.ResumeLayout(False)
        pnlButtons.ResumeLayout(False)
        pnlLeft.ResumeLayout(False)
        pnlRight.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
End Class
