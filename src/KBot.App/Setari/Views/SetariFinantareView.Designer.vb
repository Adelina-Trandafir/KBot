Imports KBot.Controls

' The «Finantare.Org» page of the settings window (slice ORG0-01): the account of the unit on finantare.org (e-mail + password, kept encrypted
' on the unit's database) and the history of the budget versions the robot downloads, shown as a tree (slice ORG0-02).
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
        splitPagina = New SplitContainer()
        tlyTop = New KBotTableLayoutPanel()
        lblTitlu = New Label()
        lblHint = New Label()
        tlyCont = New KBotTableLayoutPanel()
        lblEmail = New Label()
        txtEmail = New KBotTextField()
        lblParola = New Label()
        txtParola = New KBotTextField()
        tlyButoane = New KBotTableLayoutPanel()
        btnDescarca = New Button()
        lblIstoric = New Label()
        btnSalveaza = New Button()
        tree = New AdvancedTreeControl()
        CType(splitPagina, ComponentModel.ISupportInitialize).BeginInit()
        splitPagina.Panel1.SuspendLayout()
        splitPagina.Panel2.SuspendLayout()
        splitPagina.SuspendLayout()
        tlyTop.SuspendLayout()
        tlyCont.SuspendLayout()
        tlyButoane.SuspendLayout()
        SuspendLayout()
        '
        ' splitPagina
        '
        splitPagina.Dock = DockStyle.Fill
        splitPagina.Location = New Point(0, 0)
        splitPagina.Margin = New Padding(0)
        splitPagina.Name = "splitPagina"
        splitPagina.Orientation = Orientation.Horizontal
        splitPagina.Panel1.Controls.Add(tlyTop)
        splitPagina.Panel2.Controls.Add(tree)
        splitPagina.Panel1MinSize = 300
        splitPagina.Panel2MinSize = 200
        splitPagina.Size = New Size(1400, 840)
        splitPagina.SplitterDistance = 330
        splitPagina.SplitterWidth = 6
        splitPagina.TabIndex = 0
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
        tlyTop.Size = New Size(1400, 330)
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
        lblHint.Text = "E-mailul și parola cu care robotul intră pe finantare.org, pentru această unitate. Parola se păstrează criptat pe server și nu se mai afișează. «Descarcă bugetele» adaugă în istoricul de mai jos versiunile de buget cu dată ale acestei unități, cu toate sursele; ce e deja descărcat nu se mai descarcă."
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
        tlyButoane.ColumnCount = 3
        tlyButoane.ColumnStyles.Add(New ColumnStyle())
        tlyButoane.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyButoane.ColumnStyles.Add(New ColumnStyle())
        tlyButoane.Controls.Add(btnDescarca, 0, 0)
        tlyButoane.Controls.Add(lblIstoric, 1, 0)
        tlyButoane.Controls.Add(btnSalveaza, 2, 0)
        tlyButoane.Dock = DockStyle.Top
        tlyButoane.Location = New Point(28, 246)
        tlyButoane.Margin = New Padding(4, 0, 4, 0)
        tlyButoane.Name = "tlyButoane"
        tlyButoane.RowCount = 1
        tlyButoane.RowStyles.Add(New RowStyle())
        tlyButoane.Size = New Size(1344, 52)
        tlyButoane.TabIndex = 3
        '
        ' btnDescarca
        '
        btnDescarca.AutoSize = True
        btnDescarca.FlatStyle = FlatStyle.Flat
        btnDescarca.Location = New Point(0, 0)
        btnDescarca.Margin = New Padding(0, 0, 12, 0)
        btnDescarca.Name = "btnDescarca"
        btnDescarca.Padding = New Padding(8, 3, 8, 3)
        btnDescarca.Size = New Size(230, 46)
        btnDescarca.TabIndex = 0
        btnDescarca.Text = "Descarcă bugetele"
        tips.SetToolTipHeader(btnDescarca, "Descarcă bugetele")
        tips.SetToolTipText(btnDescarca, "Salvează versiunile deja descărcate, apoi robotul intră pe finantare.org și aduce doar versiunile cu dată care lipsesc." & vbLf & "Contul trebuie să fie salvat.")
        btnDescarca.UseVisualStyleBackColor = True
        '
        ' lblIstoric
        '
        lblIstoric.Anchor = AnchorStyles.Left
        lblIstoric.AutoSize = True
        lblIstoric.Location = New Point(254, 9)
        lblIstoric.Margin = New Padding(4, 0, 4, 0)
        lblIstoric.Name = "lblIstoric"
        lblIstoric.Size = New Size(20, 28)
        lblIstoric.TabIndex = 1
        lblIstoric.Text = "—"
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
        ' tree
        '
        tree.Dock = DockStyle.Fill
        tree.HeaderCaption = " ISTORICUL BUGETELOR DE PE FINANTARE.ORG"
        tree.HeaderVisible = True
        tree.Indent = 14
        tree.LeftIconSize = New Size(16, 16)
        tree.LeftTextWidth = 110
        tree.Location = New Point(0, 0)
        tree.Margin = New Padding(0)
        tree.Name = "tree"
        tree.RightTextColumn = 150
        tree.SearchDefaultText = "… tastați o parte din cod sau din text …"
        tree.SearchShow = True
        tree.Size = New Size(1400, 504)
        tree.TabIndex = 0
        '
        ' SetariFinantareView
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(splitPagina)
        Name = "SetariFinantareView"
        Size = New Size(1400, 840)
        splitPagina.Panel1.ResumeLayout(False)
        splitPagina.Panel2.ResumeLayout(False)
        CType(splitPagina, ComponentModel.ISupportInitialize).EndInit()
        splitPagina.ResumeLayout(False)
        tlyTop.ResumeLayout(False)
        tlyTop.PerformLayout()
        tlyCont.ResumeLayout(False)
        tlyCont.PerformLayout()
        tlyButoane.ResumeLayout(False)
        tlyButoane.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents splitPagina As SplitContainer
    Friend WithEvents tlyTop As KBotTableLayoutPanel
    Friend WithEvents lblTitlu As Label
    Friend WithEvents lblHint As Label
    Friend WithEvents tlyCont As KBotTableLayoutPanel
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As KBotTextField
    Friend WithEvents lblParola As Label
    Friend WithEvents txtParola As KBotTextField
    Friend WithEvents tlyButoane As KBotTableLayoutPanel
    Friend WithEvents btnDescarca As Button
    Friend WithEvents lblIstoric As Label
    Friend WithEvents btnSalveaza As Button
    Friend WithEvents tree As AdvancedTreeControl
End Class
