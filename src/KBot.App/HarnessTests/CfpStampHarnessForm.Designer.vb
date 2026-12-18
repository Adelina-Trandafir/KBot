#If DEBUG Then
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CfpStampHarnessForm
    Inherits KBot.Theming.KBotThemedForm

    Private p_components As ComponentModel.IContainer

    <Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(p_disposing As Boolean)
        Try
            If p_disposing Then
                ShutDown()
                If p_components IsNot Nothing Then p_components.Dispose()
            End If
        Finally
            MyBase.Dispose(p_disposing)
        End Try
    End Sub

    <Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        p_bar = New FlowLayoutPanel()
        p_btnConfigure = New Button()
        p_btnOpen = New Button()
        p_btnReopen = New Button()
        p_btnRead = New Button()
        p_btnPass = New Button()
        p_btnFail = New Button()
        p_lblFile = New Label()
        p_split = New SplitContainer()
        p_host = New Panel()
        p_txtLog = New TextBox()
        p_bar.SuspendLayout()
        CType(p_split, ComponentModel.ISupportInitialize).BeginInit()
        p_split.Panel1.SuspendLayout()
        p_split.Panel2.SuspendLayout()
        p_split.SuspendLayout()
        SuspendLayout()
        p_bar.AutoSize = True
        p_bar.Name = "p_bar"
        p_bar.Dock = DockStyle.Top
        p_bar.Padding = New Padding(6)
        p_bar.Controls.Add(p_btnConfigure)
        p_bar.Controls.Add(p_btnOpen)
        p_bar.Controls.Add(p_btnReopen)
        p_bar.Controls.Add(p_btnRead)
        p_bar.Controls.Add(p_btnPass)
        p_bar.Controls.Add(p_btnFail)
        p_btnConfigure.AutoSize = True
        p_btnConfigure.Name = "p_btnConfigure"
        p_btnConfigure.Text = "Configurează ștampila CFP…"
        p_btnOpen.AutoSize = True
        p_btnOpen.Name = "p_btnOpen"
        p_btnOpen.Text = "Deschide ORD local…"
        p_btnReopen.AutoSize = True
        p_btnReopen.Name = "p_btnReopen"
        p_btnReopen.Enabled = False
        p_btnReopen.Text = "Redeschide copia"
        p_btnRead.AutoSize = True
        p_btnRead.Name = "p_btnRead"
        p_btnRead.Enabled = False
        p_btnRead.Text = "Recitește semnăturile"
        p_btnPass.AutoSize = True
        p_btnPass.Name = "p_btnPass"
        p_btnPass.Text = "Proba a reușit"
        p_btnPass.DialogResult = DialogResult.Yes
        p_btnFail.AutoSize = True
        p_btnFail.Name = "p_btnFail"
        p_btnFail.Text = "Proba a eșuat"
        p_btnFail.DialogResult = DialogResult.No
        p_lblFile.Dock = DockStyle.Top
        p_lblFile.Name = "p_lblFile"
        p_lblFile.Height = 26
        p_lblFile.Padding = New Padding(8, 3, 0, 0)
        p_lblFile.Text = "Nicio ordonanțare deschisă"
        p_split.Dock = DockStyle.Fill
        p_split.Name = "p_split"
        p_split.Size = New Size(1280, 740)
        p_split.SplitterDistance = 850
        p_split.Panel1.Controls.Add(p_host)
        p_split.Panel2.Controls.Add(p_txtLog)
        p_host.Dock = DockStyle.Fill
        p_host.Name = "p_host"
        p_txtLog.Dock = DockStyle.Fill
        p_txtLog.Name = "p_txtLog"
        p_txtLog.Multiline = True
        p_txtLog.ReadOnly = True
        p_txtLog.ScrollBars = ScrollBars.Both
        p_txtLog.WordWrap = False
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1280, 800)
        MinimumSize = New Size(850, 500)
        Controls.Add(p_split)
        Controls.Add(p_lblFile)
        Controls.Add(p_bar)
        StartPosition = FormStartPosition.CenterParent
        Text = "Banc ștampilă CFP — ORD local (ADB0-07)"
        p_split.Panel1.ResumeLayout(False)
        p_split.Panel2.ResumeLayout(False)
        p_split.Panel2.PerformLayout()
        CType(p_split, ComponentModel.ISupportInitialize).EndInit()
        p_split.ResumeLayout(False)
        p_bar.ResumeLayout(False)
        p_bar.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Private p_bar As FlowLayoutPanel
    Private WithEvents p_btnConfigure As Button
    Private WithEvents p_btnOpen As Button
    Private WithEvents p_btnReopen As Button
    Private WithEvents p_btnRead As Button
    Private p_btnPass As Button
    Private p_btnFail As Button
    Private p_lblFile As Label
    Private p_split As SplitContainer
    Private p_host As Panel
    Private p_txtLog As TextBox
End Class
#End If
