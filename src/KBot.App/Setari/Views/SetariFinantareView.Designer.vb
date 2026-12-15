Imports KBot.Controls

' The «Finantare.Org» page of the settings window (slice ORG0-01): the account of the unit on finantare.org (e-mail + password, kept encrypted
' on the unit's database). Slice AV25-06: the history tree and the download button of the old XML robot were removed.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are in the 144 dpi the page was authored at.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SetariFinantareView
    Inherits Global.KBot.Theming.KBotThemedUserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        tips = New KBotToolTip(components)
        tlyTop = New KBotTableLayoutPanel()
        lblTitlu = New Label()
        lblHint = New Label()
        tlyCont = New KBotTableLayoutPanel()
        lblEmail = New Label()
        txtEmail = New KBotTextField()
        lblParola = New Label()
        txtParola = New KBotTextField()
        tlyButoane = New KBotTableLayoutPanel()
        btnSalveaza = New Button()
        tlyTop.SuspendLayout()
        tlyCont.SuspendLayout()
        tlyButoane.SuspendLayout()
        SuspendLayout()
        '
        ' tlyTop
        '
        tlyTop.ColumnCount = 1
        tlyTop.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyTop.Controls.Add(lblTitlu, 0, 0)
        tlyTop.Controls.Add(lblHint, 0, 1)
        tlyTop.Controls.Add(tlyCont, 0, 2)
        tlyTop.Controls.Add(tlyButoane, 0, 3)
        tlyTop.Dock = DockStyle.Fill
        tlyTop.Location = New Point(0, 0)
        tlyTop.Margin = New Padding(0)
        tlyTop.Name = "tlyTop"
        tlyTop.Padding = New Padding(24, 18, 24, 12)
        tlyTop.RowCount = 4
        tlyTop.RowStyles.Add(New RowStyle())
        tlyTop.RowStyles.Add(New RowStyle())
        tlyTop.RowStyles.Add(New RowStyle())
        tlyTop.RowStyles.Add(New RowStyle())
        tlyTop.Size = New Size(1400, 840)
        tlyTop.TabIndex = 0
        '
        ' lblTitlu
        '
        lblTitlu.AutoSize = True
        lblTitlu.Font = New Font("Segoe UI Semibold", 12F)
        lblTitlu.Location = New Point(28, 18)
        lblTitlu.Margin = New Padding(4, 0, 4, 8)
        lblTitlu.Name = "lblTitlu"
        lblTitlu.Size = New Size(330, 32)
        lblTitlu.TabIndex = 0
        lblTitlu.Text = "Contul pe finantare.org"
        '
        ' lblHint
        '
        lblHint.AutoSize = True
        lblHint.Dock = DockStyle.Fill
        lblHint.Location = New Point(28, 58)
        lblHint.Margin = New Padding(4, 0, 4, 12)
        lblHint.Name = "lblHint"
        lblHint.Size = New Size(1336, 52)
        lblHint.TabIndex = 1
        lblHint.Text = "E-mailul și parola cu care robotul intră pe finantare.org, pentru această unitate. Parola se păstrează criptat pe server și nu se mai afișează. Robotul se pornește din fereastra «Clasificații», cu butonul «Finantare.Org»."
        '
        ' tlyCont
        '
        tlyCont.AutoFitToTheme = False
        tlyCont.AutoSize = True
        tlyCont.ColumnCount = 2
        tlyCont.ColumnStyles.Add(New ColumnStyle())
        tlyCont.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyCont.Controls.Add(lblEmail, 0, 0)
        tlyCont.Controls.Add(txtEmail, 1, 0)
        tlyCont.Controls.Add(lblParola, 0, 1)
        tlyCont.Controls.Add(txtParola, 1, 1)
        tlyCont.Dock = DockStyle.Top
        tlyCont.Location = New Point(28, 122)
        tlyCont.Margin = New Padding(4, 0, 4, 12)
        tlyCont.Name = "tlyCont"
        tlyCont.RowCount = 2
        tlyCont.RowStyles.Add(New RowStyle())
        tlyCont.RowStyles.Add(New RowStyle())
        tlyCont.Size = New Size(1344, 112)
        tlyCont.TabIndex = 2
        '
        ' lblEmail
        '
        lblEmail.Anchor = AnchorStyles.Left
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(0, 12)
        lblEmail.Margin = New Padding(0, 0, 16, 8)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(80, 28)
        lblEmail.TabIndex = 0
        lblEmail.Text = "E-mail"
        '
        ' txtEmail
        '
        txtEmail.BackColor = Color.Transparent
        txtEmail.Dock = DockStyle.Fill
        txtEmail.Location = New Point(140, 0)
        txtEmail.Margin = New Padding(4, 0, 4, 8)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(1200, 44)
        txtEmail.TabIndex = 1
        tips.SetToolTipHeader(txtEmail, "E-mailul de pe finantare.org")
        tips.SetToolTipText(txtEmail, "Contul cu care intri în pagina finantare.org/accounting.")
        '
        ' lblParola
        '
        lblParola.Anchor = AnchorStyles.Left
        lblParola.AutoSize = True
        lblParola.Location = New Point(0, 64)
        lblParola.Margin = New Padding(0, 0, 16, 8)
        lblParola.Name = "lblParola"
        lblParola.Size = New Size(80, 28)
        lblParola.TabIndex = 2
        lblParola.Text = "Parola"
        '
        ' txtParola
        '
        txtParola.BackColor = Color.Transparent
        txtParola.Dock = DockStyle.Fill
        txtParola.Location = New Point(140, 52)
        txtParola.Margin = New Padding(4, 0, 4, 8)
        txtParola.Name = "txtParola"
        txtParola.Size = New Size(1200, 44)
        txtParola.TabIndex = 3
        tips.SetToolTipHeader(txtParola, "Parola de pe finantare.org")
        tips.SetToolTipText(txtParola, "Se păstrează criptat pe server și nu se mai afișează." & vbLf & "Lasă-o goală ca să rămână cea salvată.")
        txtParola.UseSystemPasswordChar = True
        '
        ' tlyButoane
        '
        tlyButoane.AutoFitToTheme = False
        tlyButoane.AutoSize = True
        tlyButoane.ColumnCount = 2
        tlyButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyButoane.ColumnStyles.Add(New ColumnStyle())
        tlyButoane.Controls.Add(btnSalveaza, 1, 0)
        tlyButoane.Dock = DockStyle.Top
        tlyButoane.Location = New Point(28, 246)
        tlyButoane.Margin = New Padding(4, 0, 4, 0)
        tlyButoane.Name = "tlyButoane"
        tlyButoane.RowCount = 1
        tlyButoane.RowStyles.Add(New RowStyle())
        tlyButoane.Size = New Size(1344, 52)
        tlyButoane.TabIndex = 3
        '
        ' btnSalveaza
        '
        btnSalveaza.AutoSize = True
        btnSalveaza.FlatStyle = FlatStyle.Flat
        btnSalveaza.Location = New Point(1188, 0)
        btnSalveaza.Margin = New Padding(0)
        btnSalveaza.Name = "btnSalveaza"
        btnSalveaza.Padding = New Padding(8, 3, 8, 3)
        btnSalveaza.Size = New Size(156, 46)
        btnSalveaza.TabIndex = 2
        btnSalveaza.Text = "Salvează"
        tips.SetToolTipHeader(btnSalveaza, "Salvează")
        tips.SetToolTipText(btnSalveaza, "Scrie contul pe server, pe această unitate." & vbLf & "Parola goală = rămâne cea salvată.")
        btnSalveaza.UseVisualStyleBackColor = True
        '
        ' SetariFinantareView
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyTop)
        Name = "SetariFinantareView"
        Size = New Size(1400, 840)
        tlyTop.ResumeLayout(False)
        tlyTop.PerformLayout()
        tlyCont.ResumeLayout(False)
        tlyCont.PerformLayout()
        tlyButoane.ResumeLayout(False)
        tlyButoane.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyTop As KBotTableLayoutPanel
    Friend WithEvents lblTitlu As Label
    Friend WithEvents lblHint As Label
    Friend WithEvents tlyCont As KBotTableLayoutPanel
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As KBotTextField
    Friend WithEvents lblParola As Label
    Friend WithEvents txtParola As KBotTextField
    Friend WithEvents tlyButoane As KBotTableLayoutPanel
    Friend WithEvents btnSalveaza As Button
End Class
