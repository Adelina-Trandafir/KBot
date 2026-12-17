' SLICE-ME23-14: a source file shown in the editor of VS Code (Monaco) inside WebView2. All controls are declared HERE.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SourceFileView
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
        webSource = New Microsoft.Web.WebView2.WinForms.WebView2()
        CType(webSource, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' webSource
        '
        webSource.Dock = DockStyle.Fill
        webSource.Location = New Point(0, 0)
        webSource.Margin = New Padding(0)
        webSource.Name = "webSource"
        webSource.Size = New Size(700, 500)
        webSource.TabIndex = 0
        webSource.ZoomFactor = 1.0R
        '
        ' SourceFileView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(webSource)
        Name = "SourceFileView"
        Size = New Size(700, 500)
        CType(webSource, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents webSource As Microsoft.Web.WebView2.WinForms.WebView2
End Class
