Imports KBot.Controls

' Slice 03EF-16 -- the one tree of the received invoices. The tree's look is the one FacturiCumparareView had.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EFacturaTree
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
        tree = New AdvancedTreeControl()
        SuspendLayout()
        ' 
        ' tree
        ' 
        tree.CollapseButtonTooltip ="Strânge arborele la o bandă îngustă." & vbLf & "Rândurile se citesc atunci prin eticheta care iese la survolare."
        tree.Dock = System.Windows.Forms.DockStyle.Fill
        tree.DynamicColumns = False
        tree.ExpandButtonTooltip = "Desfă arborele la loc, pe toată lățimea lui."
        tree.ExpanderSize = 10
        tree.Font = New System.Drawing.Font("Calibri", 9F, Drawing.FontStyle.Regular, Drawing.GraphicsUnit.Point, CByte(0))
        tree.FooterCaption = "Actualizează"
        tree.FooterIconSize = New System.Drawing.Size(18, 18)
        tree.FooterRightIcon = My.Resources.Resources.Jonas_Rask_Danish_Royalty_Free_Refresh_32
        tree.FooterRightIconTooltip = "Aduce de la ANAF facturile noi." & vbLf & "Alegeți perioada sau scrieți numărul de zile (1-60)."
        tree.FooterTextAlign = Drawing.ContentAlignment.MiddleRight
        tree.FooterVisible = True
        tree.HeaderBackStyle = AdvancedTreeControl.En_HeaderBackStyle.GradientHorizontal
        tree.HeaderCaption = " FACTURI PRIMITE, PE LUNI"
        tree.HeaderForeColor = Drawing.Color.Black
        tree.HeaderIconSize = New System.Drawing.Size(18, 18)
        tree.HeaderRightIcon = My.Resources.Resources.filter
        tree.HeaderRightIconTooltip = "Opțiunile arborelui: filtrele și gruparea facturilor."
        tree.HeaderSearchIcon = My.Resources.Resources.search
        tree.HeaderSearchIconTooltip = "Deschide banda de căutare peste arbore." & vbLf & "ESC golește căutarea și o închide."
        tree.HeaderVisible = True
        tree.Indent = 8
        tree.ItemHeight = 24
        tree.LeftIconSize = New System.Drawing.Size(14, 14)
        tree.Location = New System.Drawing.Point(0, 0)
        tree.Margin = New System.Windows.Forms.Padding(0)
        tree.MinimumCollapsedWidth = 120
        tree.Name = "tree"
        tree.PaddingExpanderGap = 8
        tree.PaddingIconGap = 8
        tree.PaddingTreeEnd = 8
        tree.PaddingTreeStart = 8
        tree.RightClickSelects = False
        tree.RightIconSize = New System.Drawing.Size(14, 14)
        tree.RightTextWidth = 96
        tree.SearchBarFont = New System.Drawing.Font("Calibri", 9F)
        tree.SearchBoxBackColor = Drawing.SystemColors.Control
        tree.SearchClearButton = True
        tree.SearchClearButtonHoverColor = Drawing.SystemColors.Control
        tree.SearchDefaultText = "... tastează minim 3 caractere ..."
        tree.SearchSeparatorColor = Drawing.SystemColors.ActiveBorder
        tree.SearchSeparatorWidth = 2
        tree.Size = New System.Drawing.Size(360, 900)
        tree.TabIndex = 0
        '
        ' EFacturaTree
        '
        AutoScaleDimensions = New System.Drawing.SizeF(144F, 144F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Controls.Add(tree)
        Margin = New System.Windows.Forms.Padding(0)
        Name = "EFacturaTree"
        Size = New System.Drawing.Size(360, 900)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tree As AdvancedTreeControl
End Class
