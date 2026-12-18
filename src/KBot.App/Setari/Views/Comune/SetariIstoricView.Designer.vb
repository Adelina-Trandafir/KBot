<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SetariIstoricView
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
        treeIstoric = New Global.KBot.Controls.KBotTextTree()
        SuspendLayout()
        '
        ' treeIstoric -- read only: version > group > change, open / close, selection and copy (slice TTRN-01)
        '
        treeIstoric.Dock = DockStyle.Fill
        treeIstoric.Location = New Point(0, 0)
        treeIstoric.Name = "treeIstoric"
        treeIstoric.Size = New Size(600, 400)
        treeIstoric.TabIndex = 0
        '
        ' SetariIstoricView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(treeIstoric)
        Name = "SetariIstoricView"
        Size = New Size(600, 400)
        ResumeLayout(False)
    End Sub

    Friend WithEvents treeIstoric As Global.KBot.Controls.KBotTextTree
End Class
