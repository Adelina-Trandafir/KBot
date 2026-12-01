Imports KBot.Controls

' The «new pay roll» box (slice AV03-04; the Access form LA_STAT), and, AV03-06, the same box for «Modifica denumire». All controls are declared HERE (docs/kbot-forms-ui-convention.md).
' Coordinates are written at 144 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SalariiStatNouForm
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
        lblForma = New Label()
        cmbForma = New KBotComboBox()
        lblLuna = New Label()
        txtLuna = New KBotTextField()
        lblAn = New Label()
        txtAn = New KBotTextField()
        lblDetalii = New Label()
        txtDetalii = New KBotTextField()
        pnlJos = New Panel()
        btnRenunta = New Button()
        btnAdauga = New Button()
        capBar = New KBotCaptionBar()
        pnlCard.SuspendLayout()
        tlyCorp.SuspendLayout()
        pnlJos.SuspendLayout()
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
        pnlCard.Size = New Size(696, 410)
        pnlCard.TabIndex = 0
        pnlCard.Tag = "Card"
        '
        ' tlyCorp
        '
        tlyCorp.ColumnCount = 2
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180F))
        tlyCorp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyCorp.Controls.Add(lblForma, 0, 0)
        tlyCorp.Controls.Add(cmbForma, 1, 0)
        tlyCorp.Controls.Add(lblLuna, 0, 1)
        tlyCorp.Controls.Add(txtLuna, 1, 1)
        tlyCorp.Controls.Add(lblAn, 0, 2)
        tlyCorp.Controls.Add(txtAn, 1, 2)
        tlyCorp.Controls.Add(lblDetalii, 0, 3)
        tlyCorp.Controls.Add(txtDetalii, 1, 3)
        tlyCorp.Dock = DockStyle.Fill
        tlyCorp.Location = New Point(0, 66)
        tlyCorp.Margin = New Padding(0)
        tlyCorp.Name = "tlyCorp"
        tlyCorp.Padding = New Padding(21, 15, 21, 6)
        tlyCorp.RowCount = 5
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Absolute, 54F))
        tlyCorp.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyCorp.Size = New Size(696, 260)
        tlyCorp.TabIndex = 0
        '
        ' lblForma
        '
        lblForma.Dock = DockStyle.Fill
        lblForma.Location = New Point(21, 15)
        lblForma.Margin = New Padding(0)
        lblForma.Name = "lblForma"
        lblForma.Size = New Size(180, 54)
        lblForma.TabIndex = 0
        lblForma.Text = "Forma"
        lblForma.TextAlign = ContentAlignment.MiddleLeft
        '
        ' cmbForma
        '
        cmbForma.Dock = DockStyle.Fill
        cmbForma.FindAsYouType = True
        cmbForma.FindInItemOrder = True
        cmbForma.FitDropDownToWorkingArea = True
        cmbForma.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbForma.Location = New Point(201, 22)
        cmbForma.Margin = New Padding(0, 7, 0, 7)
        cmbForma.MaxDropDownItems = 15
        cmbForma.Name = "cmbForma"
        cmbForma.PlaceholderText = "Alegeți forma"
        cmbForma.Size = New Size(474, 40)
        cmbForma.TabIndex = 1
        tips.SetToolTipText(cmbForma, "Subcapitolul pe care se face statul.")
        '
        ' lblLuna
        '
        lblLuna.Dock = DockStyle.Fill
        lblLuna.Location = New Point(21, 69)
        lblLuna.Margin = New Padding(0)
        lblLuna.Name = "lblLuna"
        lblLuna.Size = New Size(180, 54)
        lblLuna.TabIndex = 2
        lblLuna.Text = "Luna"
        lblLuna.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtLuna
        '
        txtLuna.BackColor = Color.Transparent
        txtLuna.Dock = DockStyle.Fill
        txtLuna.Location = New Point(201, 73)
        txtLuna.Margin = New Padding(0, 4, 0, 4)
        txtLuna.MaxLength = 2
        txtLuna.Name = "txtLuna"
        txtLuna.Size = New Size(474, 46)
        txtLuna.TabIndex = 3
        txtLuna.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipText(txtLuna, "Luna statului, cu două cifre: 01, 02, 03 etc.")
        '
        ' lblAn
        '
        lblAn.Dock = DockStyle.Fill
        lblAn.Location = New Point(21, 123)
        lblAn.Margin = New Padding(0)
        lblAn.Name = "lblAn"
        lblAn.Size = New Size(180, 54)
        lblAn.TabIndex = 4
        lblAn.Text = "Anul"
        lblAn.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtAn
        '
        txtAn.BackColor = Color.Transparent
        txtAn.Dock = DockStyle.Fill
        txtAn.Location = New Point(201, 127)
        txtAn.Margin = New Padding(0, 4, 0, 4)
        txtAn.MaxLength = 4
        txtAn.Name = "txtAn"
        txtAn.Size = New Size(474, 46)
        txtAn.TabIndex = 5
        txtAn.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipText(txtAn, "Anul statului, cu patru cifre.")
        '
        ' lblDetalii
        '
        lblDetalii.Dock = DockStyle.Fill
        lblDetalii.Location = New Point(21, 177)
        lblDetalii.Margin = New Padding(0)
        lblDetalii.Name = "lblDetalii"
        lblDetalii.Size = New Size(180, 54)
        lblDetalii.TabIndex = 6
        lblDetalii.Text = "Explicație"
        lblDetalii.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtDetalii
        '
        txtDetalii.BackColor = Color.Transparent
        txtDetalii.Dock = DockStyle.Fill
        txtDetalii.Location = New Point(201, 181)
        txtDetalii.Margin = New Padding(0, 4, 0, 4)
        txtDetalii.MaxLength = 8
        txtDetalii.Name = "txtDetalii"
        txtDetalii.Size = New Size(474, 46)
        txtDetalii.TabIndex = 7
        txtDetalii.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipText(txtDetalii, "Cel mult 8 litere sau cifre. Lăsată goală, devine «SALARII».")
        '
        ' pnlJos
        '
        pnlJos.Controls.Add(btnRenunta)
        pnlJos.Controls.Add(btnAdauga)
        pnlJos.Dock = DockStyle.Bottom
        pnlJos.Location = New Point(0, 326)
        pnlJos.Margin = New Padding(0)
        pnlJos.Name = "pnlJos"
        pnlJos.Padding = New Padding(21, 12, 21, 12)
        pnlJos.Size = New Size(696, 84)
        pnlJos.TabIndex = 1
        pnlJos.Tag = "Card"
        '
        ' btnRenunta
        '
        btnRenunta.DialogResult = DialogResult.Cancel
        btnRenunta.Dock = DockStyle.Left
        btnRenunta.FlatStyle = FlatStyle.Flat
        btnRenunta.Location = New Point(21, 12)
        btnRenunta.Margin = New Padding(0)
        btnRenunta.Name = "btnRenunta"
        btnRenunta.Size = New Size(180, 60)
        btnRenunta.TabIndex = 1
        btnRenunta.Text = "Renunță"
        btnRenunta.UseVisualStyleBackColor = True
        '
        ' btnAdauga
        '
        btnAdauga.Dock = DockStyle.Right
        btnAdauga.FlatStyle = FlatStyle.Flat
        btnAdauga.Location = New Point(495, 12)
        btnAdauga.Margin = New Padding(0)
        btnAdauga.Name = "btnAdauga"
        btnAdauga.Size = New Size(180, 60)
        btnAdauga.TabIndex = 0
        btnAdauga.Text = "Adaugă"
        btnAdauga.UseVisualStyleBackColor = True
        '
        ' capBar
        '
        capBar.Dock = DockStyle.Top
        capBar.IconImage = My.Resources.Resources.table
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.ShowTextScaleSlider = False
        capBar.Size = New Size(696, 66)
        capBar.TabIndex = 2
        capBar.TabStop = False
        capBar.Text = "Stat nou de salarii"
        '
        ' SalariiStatNouForm
        '
        AcceptButton = btnAdauga
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = btnRenunta
        ClientSize = New Size(700, 414)
        Controls.Add(pnlCard)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "SalariiStatNouForm"
        Padding = New Padding(2, 2, 2, 2)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Stat nou de salarii"
        pnlCard.ResumeLayout(False)
        tlyCorp.ResumeLayout(False)
        pnlJos.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents pnlCard As Panel
    Friend WithEvents tlyCorp As KBotTableLayoutPanel
    Friend WithEvents lblForma As Label
    Friend WithEvents cmbForma As KBotComboBox
    Friend WithEvents lblLuna As Label
    Friend WithEvents txtLuna As KBotTextField
    Friend WithEvents lblAn As Label
    Friend WithEvents txtAn As KBotTextField
    Friend WithEvents lblDetalii As Label
    Friend WithEvents txtDetalii As KBotTextField
    Friend WithEvents pnlJos As Panel
    Friend WithEvents btnRenunta As Button
    Friend WithEvents btnAdauga As Button
    Friend WithEvents capBar As KBotCaptionBar
End Class
