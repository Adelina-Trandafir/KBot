<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CfpStampForm
    Inherits KBot.Theming.KBotThemedForm

    Private p_components As ComponentModel.IContainer

    <Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(p_disposing As Boolean)
        Try
            If p_disposing AndAlso p_components IsNot Nothing Then p_components.Dispose()
        Finally
            MyBase.Dispose(p_disposing)
        End Try
    End Sub

    <Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        p_layout = New TableLayoutPanel()
        p_lblVariant = New Label()
        p_variantCombo = New ComboBox()
        p_lblInstitution = New Label()
        p_txtInstitution = New TextBox()
        p_lblHolder = New Label()
        p_txtHolder = New TextBox()
        p_lblNumber = New Label()
        p_txtNumber = New TextBox()
        p_lblProfile = New Label()
        p_editorSplit = New SplitContainer()
        p_graphicEditor = New KBot.Controls.KBotGraphicEditor()
        p_properties = New PropertyGrid()
        p_elementCombo = New ComboBox()
        p_zoomBar = New FlowLayoutPanel()
        p_lblZoom = New Label()
        p_zoom = New NumericUpDown()
        p_btnFit = New Button()
        p_lblAspectRatio = New Label()
        p_aspectRatio = New NumericUpDown()
        p_lblHelp = New Label()
        p_lblStatus = New Label()
        p_commands = New FlowLayoutPanel()
        p_btnConfigure = New Button()
        p_btnExport = New Button()
        p_btnSaveLayout = New Button()
        p_btnResetLayout = New Button()
        p_btnClose = New Button()
        p_layout.SuspendLayout()
        CType(p_editorSplit, ComponentModel.ISupportInitialize).BeginInit()
        p_editorSplit.Panel1.SuspendLayout()
        p_editorSplit.Panel2.SuspendLayout()
        p_editorSplit.SuspendLayout()
        CType(p_zoom, ComponentModel.ISupportInitialize).BeginInit()
        CType(p_aspectRatio, ComponentModel.ISupportInitialize).BeginInit()
        p_zoomBar.SuspendLayout()
        p_commands.SuspendLayout()
        SuspendLayout()
        p_layout.ColumnCount = 2
        p_layout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 135.0F))
        p_layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        p_layout.RowCount = 9
        p_layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        p_layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        p_layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        p_layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        p_layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        p_layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        p_layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        p_layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 66.0F))
        p_layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        p_layout.Dock = DockStyle.Fill
        p_layout.Name = "p_layout"
        p_layout.Padding = New Padding(12)
        p_layout.Controls.Add(p_lblVariant, 0, 0)
        p_layout.Controls.Add(p_variantCombo, 1, 0)
        p_layout.Controls.Add(p_lblInstitution, 0, 1)
        p_layout.Controls.Add(p_txtInstitution, 1, 1)
        p_layout.Controls.Add(p_lblHolder, 0, 2)
        p_layout.Controls.Add(p_txtHolder, 1, 2)
        p_layout.Controls.Add(p_lblNumber, 0, 3)
        p_layout.Controls.Add(p_txtNumber, 1, 3)
        p_layout.Controls.Add(p_lblProfile, 0, 4)
        p_layout.SetColumnSpan(p_lblProfile, 2)
        p_layout.Controls.Add(p_editorSplit, 0, 5)
        p_layout.SetColumnSpan(p_editorSplit, 2)
        p_layout.Controls.Add(p_lblHelp, 0, 6)
        p_layout.SetColumnSpan(p_lblHelp, 2)
        p_layout.Controls.Add(p_lblStatus, 0, 7)
        p_layout.SetColumnSpan(p_lblStatus, 2)
        p_layout.Controls.Add(p_commands, 0, 8)
        p_layout.SetColumnSpan(p_commands, 2)
        p_lblVariant.AutoSize = True
        p_lblVariant.Name = "p_lblVariant"
        p_lblVariant.Anchor = AnchorStyles.Left
        p_lblVariant.Text = "Variantă"
        p_variantCombo.Dock = DockStyle.Fill
        p_variantCombo.Name = "p_variantCombo"
        p_variantCombo.DropDownStyle = ComboBoxStyle.DropDownList
        p_variantCombo.Items.AddRange(New Object() {"1 — Grafică integrală", "2 — Grafică și semnătură Adobe"})
        p_variantCombo.TabIndex = 0
        p_lblInstitution.AutoSize = True
        p_lblInstitution.Name = "p_lblInstitution"
        p_lblInstitution.Anchor = AnchorStyles.Left
        p_lblInstitution.Text = "Instituția"
        p_txtInstitution.Dock = DockStyle.Fill
        p_txtInstitution.Name = "p_txtInstitution"
        p_txtInstitution.TabIndex = 1
        p_lblHolder.AutoSize = True
        p_lblHolder.Name = "p_lblHolder"
        p_lblHolder.Anchor = AnchorStyles.Left
        p_lblHolder.Text = "Titular CFP"
        p_txtHolder.Dock = DockStyle.Fill
        p_txtHolder.Name = "p_txtHolder"
        p_txtHolder.TabIndex = 2
        p_lblNumber.AutoSize = True
        p_lblNumber.Name = "p_lblNumber"
        p_lblNumber.Anchor = AnchorStyles.Left
        p_lblNumber.Text = "Număr sigiliu"
        p_txtNumber.Width = 100
        p_txtNumber.Name = "p_txtNumber"
        p_txtNumber.Anchor = AnchorStyles.Left
        p_txtNumber.TabIndex = 3
        p_lblProfile.Dock = DockStyle.Fill
        p_lblProfile.Name = "p_lblProfile"
        p_lblProfile.AutoSize = True
        p_lblProfile.Margin = New Padding(3, 10, 3, 4)
        p_lblProfile.Text = "Profil Adobe CFP"
        p_editorSplit.Dock = DockStyle.Fill
        p_editorSplit.Name = "p_editorSplit"
        p_editorSplit.Size = New Size(1052, 420)
        p_editorSplit.SplitterDistance = 716
        p_editorSplit.Panel1MinSize = 320
        p_editorSplit.Panel2MinSize = 210
        p_editorSplit.Panel1.Controls.Add(p_graphicEditor)
        p_editorSplit.Panel1.Controls.Add(p_zoomBar)
        p_editorSplit.Panel2.Controls.Add(p_properties)
        p_editorSplit.Panel2.Controls.Add(p_elementCombo)
        p_graphicEditor.Dock = DockStyle.Fill
        p_graphicEditor.Name = "p_graphicEditor"
        p_graphicEditor.TabIndex = 8
        p_zoomBar.Dock = DockStyle.Top
        p_zoomBar.Name = "p_zoomBar"
        p_zoomBar.Height = 36
        p_zoomBar.AutoSize = True
        p_zoomBar.AutoSizeMode = AutoSizeMode.GrowAndShrink
        p_zoomBar.Padding = New Padding(3)
        p_zoomBar.Controls.Add(p_lblZoom)
        p_zoomBar.Controls.Add(p_zoom)
        p_zoomBar.Controls.Add(p_btnFit)
        p_zoomBar.Controls.Add(p_lblAspectRatio)
        p_zoomBar.Controls.Add(p_aspectRatio)
        p_lblZoom.AutoSize = True
        p_lblZoom.Name = "p_lblZoom"
        p_lblZoom.Text = "Zoom (%)"
        p_lblZoom.Margin = New Padding(3, 5, 3, 3)
        p_zoom.Name = "p_zoom"
        p_zoom.Minimum = 25
        p_zoom.Maximum = 3200
        p_zoom.Increment = 25
        p_zoom.Value = 100
        p_zoom.Width = 85
        p_zoom.TabIndex = 4
        p_btnFit.AutoSize = True
        p_btnFit.Name = "p_btnFit"
        p_btnFit.Text = "Încadrează"
        p_btnFit.TabIndex = 5
        p_lblAspectRatio.AutoSize = True
        p_lblAspectRatio.Name = "p_lblAspectRatio"
        p_lblAspectRatio.Text = "Raport rubrică (L/Î)"
        p_lblAspectRatio.Margin = New Padding(12, 5, 3, 3)
        p_aspectRatio.Name = "p_aspectRatio"
        p_aspectRatio.DecimalPlaces = 2
        p_aspectRatio.Minimum = 1D
        p_aspectRatio.Maximum = 20D
        p_aspectRatio.Increment = 0.1D
        p_aspectRatio.Value = 5D
        p_aspectRatio.Width = 72
        p_aspectRatio.TabIndex = 6
        p_elementCombo.Dock = DockStyle.Top
        p_elementCombo.Name = "p_elementCombo"
        p_elementCombo.DropDownStyle = ComboBoxStyle.DropDownList
        p_elementCombo.TabIndex = 7
        p_properties.Dock = DockStyle.Fill
        p_properties.Name = "p_properties"
        p_properties.PropertySort = PropertySort.Categorized
        p_properties.ToolbarVisible = False
        p_properties.HelpVisible = True
        p_properties.TabIndex = 9
        p_lblHelp.AutoSize = True
        p_lblHelp.Name = "p_lblHelp"
        p_lblHelp.Dock = DockStyle.Fill
        p_lblHelp.Margin = New Padding(3, 10, 3, 8)
        p_lblHelp.Text = "Click pe element pentru proprietăți, trageți pentru poziționare. Rotița = zoom, tragerea fundalului = deplasare." & vbCrLf &
                         "Săgeți = deplasare (0,5 pt), Ctrl + săgeți = deplasare fină (0,1 pt)." & vbCrLf &
                         "Shift + săgeți = redimensionare (0,5 pt), Ctrl + Shift + săgeți = redimensionare fină (0,1 pt)." & vbCrLf &
                         "Ctrl + Z = anulează modificarea, Ctrl + Y = reface modificarea. La semnare alegeți profilul CFP din Appearance."
        p_lblStatus.Dock = DockStyle.Fill
        p_lblStatus.Name = "p_lblStatus"
        p_lblStatus.Text = "Completați instituția, titularul și numărul sigiliului."
        p_commands.AutoSize = True
        p_commands.Name = "p_commands"
        p_commands.Dock = DockStyle.Fill
        p_commands.FlowDirection = FlowDirection.RightToLeft
        p_commands.Controls.Add(p_btnClose)
        p_commands.Controls.Add(p_btnConfigure)
        p_commands.Controls.Add(p_btnExport)
        p_commands.Controls.Add(p_btnSaveLayout)
        p_commands.Controls.Add(p_btnResetLayout)
        p_btnClose.AutoSize = True
        p_btnClose.Name = "p_btnClose"
        p_btnClose.Text = "Închide"
        p_btnClose.TabIndex = 5
        p_btnConfigure.AutoSize = True
        p_btnConfigure.Name = "p_btnConfigure"
        p_btnConfigure.Text = "Configurează în Adobe"
        p_btnConfigure.TabIndex = 4
        p_btnExport.AutoSize = True
        p_btnExport.Name = "p_btnExport"
        p_btnExport.Text = "Exportă PDF…"
        p_btnExport.TabIndex = 3
        p_btnSaveLayout.AutoSize = True
        p_btnSaveLayout.Name = "p_btnSaveLayout"
        p_btnSaveLayout.Text = "Salvează macheta"
        p_btnSaveLayout.TabIndex = 8
        p_btnResetLayout.AutoSize = True
        p_btnResetLayout.Name = "p_btnResetLayout"
        p_btnResetLayout.Text = "Macheta implicită"
        p_btnResetLayout.TabIndex = 9
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1100, 720)
        MinimumSize = New Size(850, 560)
        Controls.Add(p_layout)
        StartPosition = FormStartPosition.CenterParent
        Text = "Ștampilă CFP"
        p_zoomBar.ResumeLayout(False)
        p_zoomBar.PerformLayout()
        CType(p_zoom, ComponentModel.ISupportInitialize).EndInit()
        CType(p_aspectRatio, ComponentModel.ISupportInitialize).EndInit()
        p_editorSplit.Panel1.ResumeLayout(False)
        p_editorSplit.Panel2.ResumeLayout(False)
        CType(p_editorSplit, ComponentModel.ISupportInitialize).EndInit()
        p_editorSplit.ResumeLayout(False)
        p_commands.ResumeLayout(False)
        p_commands.PerformLayout()
        p_layout.ResumeLayout(False)
        p_layout.PerformLayout()
        ResumeLayout(False)
    End Sub

    Private p_layout As TableLayoutPanel
    Private p_lblVariant As Label
    Private WithEvents p_variantCombo As ComboBox
    Private p_lblInstitution As Label
    Private WithEvents p_txtInstitution As TextBox
    Private p_lblHolder As Label
    Private WithEvents p_txtHolder As TextBox
    Private p_lblNumber As Label
    Private WithEvents p_txtNumber As TextBox
    Private p_lblProfile As Label
    Private p_editorSplit As SplitContainer
    Private WithEvents p_graphicEditor As KBot.Controls.KBotGraphicEditor
    Private WithEvents p_properties As PropertyGrid
    Private WithEvents p_elementCombo As ComboBox
    Private p_zoomBar As FlowLayoutPanel
    Private p_lblZoom As Label
    Private WithEvents p_zoom As NumericUpDown
    Private WithEvents p_btnFit As Button
    Private p_lblAspectRatio As Label
    Private WithEvents p_aspectRatio As NumericUpDown
    Private p_lblHelp As Label
    Private p_lblStatus As Label
    Private p_commands As FlowLayoutPanel
    Private WithEvents p_btnConfigure As Button
    Private WithEvents p_btnExport As Button
    Private WithEvents p_btnSaveLayout As Button
    Private WithEvents p_btnResetLayout As Button
    Private WithEvents p_btnClose As Button
End Class
