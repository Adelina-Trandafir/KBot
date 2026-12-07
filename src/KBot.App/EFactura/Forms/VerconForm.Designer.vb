Imports KBot.Controls

' Slice 00EF-48 -- the page «Trimite la Vercon» of the E-Factura ribbon. All the controls are declared HERE (docs/kbot-forms-ui-convention.md).
' Slice 03EF-16: the same layout as the received invoices -- the one tree on the left (EFacturaTree), the view that sends on the right (VerconTrimitereView).
' Children are added in reverse dock order (Fill first, then the edges).
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class VerconForm
    Inherits Global.KBot.Theming.KBotShellForm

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
        components = New System.ComponentModel.Container()
        capBar = New KBotCaptionBar()
        pnlCard = New System.Windows.Forms.Panel()
        tlyBody = New KBotTableLayoutPanel()
        arbore = New EFacturaTree()
        trimitere = New VerconTrimitereView()
        ntfMesaj = New KBotNotice()
        pnlCard.SuspendLayout()
        tlyBody.SuspendLayout()
        SuspendLayout()
        '
        ' capBar
        '
        capBar.Dock = System.Windows.Forms.DockStyle.Top
        capBar.IconImage = My.Resources.Resources.kbot_e_64
        capBar.Location = New System.Drawing.Point(3, 3)
        capBar.Margin = New System.Windows.Forms.Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonPadding = 0
        capBar.ShowMaximize = True
        capBar.ShowOptionsButton = False
        capBar.ShowTextScaleSlider = False
        capBar.Size = New System.Drawing.Size(1194, 66)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "Trimite la Vercon"
        '
        ' arbore
        '
        arbore.Dock = System.Windows.Forms.DockStyle.Fill
        arbore.Location = New System.Drawing.Point(0, 0)
        arbore.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
        arbore.Name = "arbore"
        arbore.Size = New System.Drawing.Size(286, 640)
        arbore.TabIndex = 0
        '
        ' trimitere
        '
        trimitere.Dock = System.Windows.Forms.DockStyle.Fill
        trimitere.Location = New System.Drawing.Point(292, 0)
        trimitere.Margin = New System.Windows.Forms.Padding(0)
        trimitere.Name = "trimitere"
        trimitere.Size = New System.Drawing.Size(878, 640)
        trimitere.TabIndex = 1
        '
        ' tlyBody
        '
        tlyBody.ColumnCount = 2
        tlyBody.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        tlyBody.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75.0!))
        tlyBody.Controls.Add(arbore, 0, 0)
        tlyBody.Controls.Add(trimitere, 1, 0)
        tlyBody.Dock = System.Windows.Forms.DockStyle.Fill
        tlyBody.Location = New System.Drawing.Point(12, 9)
        tlyBody.Margin = New System.Windows.Forms.Padding(0)
        tlyBody.Name = "tlyBody"
        tlyBody.RowCount = 1
        tlyBody.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        tlyBody.Size = New System.Drawing.Size(1170, 640)
        tlyBody.TabIndex = 0
        '
        ' ntfMesaj: what the tree has to say (the view has its own notice)
        '
        ntfMesaj.BackColor = System.Drawing.Color.Transparent
        ntfMesaj.Dock = System.Windows.Forms.DockStyle.Bottom
        ntfMesaj.Location = New System.Drawing.Point(12, 649)
        ntfMesaj.Margin = New System.Windows.Forms.Padding(0)
        ntfMesaj.Name = "ntfMesaj"
        ntfMesaj.Size = New System.Drawing.Size(1170, 30)
        ntfMesaj.TabIndex = 1
        ntfMesaj.TabStop = False
        ntfMesaj.Visible = False
        '
        ' pnlCard
        '
        pnlCard.Controls.Add(tlyBody)
        pnlCard.Controls.Add(ntfMesaj)
        pnlCard.Dock = System.Windows.Forms.DockStyle.Fill
        pnlCard.Location = New System.Drawing.Point(3, 69)
        pnlCard.Margin = New System.Windows.Forms.Padding(0)
        pnlCard.Name = "pnlCard"
        pnlCard.Padding = New System.Windows.Forms.Padding(12, 9, 12, 9)
        pnlCard.Size = New System.Drawing.Size(1194, 688)
        pnlCard.TabIndex = 1
        pnlCard.Tag = "Card"
        '
        ' VerconForm
        '
        AutoFitToTheme = False
        AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        ClientSize = New System.Drawing.Size(1200, 760)
        Controls.Add(pnlCard)
        Controls.Add(capBar)
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        MinimizeBox = False
        MinimumSize = New System.Drawing.Size(1100, 700)
        Name = "VerconForm"
        Padding = New System.Windows.Forms.Padding(3)
        ShowInTaskbar = False
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "E-Factura — trimite la Vercon"
        pnlCard.ResumeLayout(False)
        tlyBody.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents pnlCard As System.Windows.Forms.Panel
    Friend WithEvents tlyBody As KBotTableLayoutPanel
    Friend WithEvents arbore As EFacturaTree
    Friend WithEvents trimitere As VerconTrimitereView
    Friend WithEvents ntfMesaj As KBotNotice
End Class
