Option Strict On
Imports System.Windows.Forms

''' <summary>
''' Designer half of <see cref="KBotFilterPopup"/> (slice 0028-06; tabs in 0030; each view a
''' control of its own; no nav bar since DGV0-15). By the house rule ALL child controls are
''' declared HERE, not built in code.
'''
''' <para><b>The frame only.</b> The two views -- the filter and the grouping -- are
''' UserControls of their own (<c>KBotFilterPopupFilterView</c>, <c>KBotFilterPopupGroupView</c>,
''' each with its own designer file next to this one), created lazily by <c>KBotFilterPopup.vb</c>
''' at first activation and docked <c>Fill</c> in <c>viewHost</c>, one visible at a time. What
''' stays here is what every view shares: the header strip (painted by the grid: the column's caption on the header's own
''' fill, as if only that header had grown; the grouping toggle sits at its right; hidden unless the column can group), the host
''' panel, and the command bar at the bottom («Sterge» on the left, shown only when the column has
''' a filter, and OK on the right; shown only under the filter view).</para>
'''
''' <para><b>Dock order is the REVERSE of the visual order</b> (the house rule for a card
''' panel): the last <c>Dock = Top</c> added ends up highest. So <c>InitializeComponent</c> adds
''' bottom-up: the frame with the host and the command bar (Fill), then the header band (Top,
''' outside the frame, so it runs edge to edge like the header).</para>
'''
''' <para>The window is borderless (it is a menu); the 1px «frame» is the padding of <c>pnlFrame</c>
''' plus its background, coloured from the theme in <c>OnThemeChanged</c> -- no colour is
''' written here. Under the header band the frame has no top edge.</para>
''' </summary>
Partial Class KBotFilterPopup
    Inherits KBot.Theming.KBotThemedForm

    Private components As System.ComponentModel.IContainer

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        pnlFrame = New Panel()
        pnlBody = New Panel()
        viewHost = New Panel()
        pnlCommands = New Panel()
        btnOk = New Button()
        btnClear = New Button()
        pnlHeader = New Panel()
        btnGrouping = New KBotButton()
        rollTimer = New Timer(components)
        tips = New KBotToolTip(components)
        pnlFrame.SuspendLayout()
        pnlBody.SuspendLayout()
        pnlCommands.SuspendLayout()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        '
        ' pnlFrame (the 1px frame: its padding + the border colour; the code takes the top edge away under the header band)
        '
        pnlFrame.Controls.Add(pnlBody)
        pnlFrame.Dock = DockStyle.Fill
        pnlFrame.Location = New Point(0, 0)
        pnlFrame.Margin = New Padding(0)
        pnlFrame.Name = "pnlFrame"
        pnlFrame.Padding = New Padding(1)
        pnlFrame.Size = New Size(340, 560)
        pnlFrame.TabIndex = 0
        '
        ' pnlBody
        '
        pnlBody.Controls.Add(viewHost)
        pnlBody.Controls.Add(pnlCommands)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(1, 1)
        pnlBody.Margin = New Padding(0)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(2)
        pnlBody.Size = New Size(338, 558)
        pnlBody.TabIndex = 0
        '
        ' viewHost
        '
        viewHost.Dock = DockStyle.Fill
        viewHost.Location = New Point(2, 2)
        viewHost.Margin = New Padding(0)
        viewHost.Name = "viewHost"
        viewHost.Size = New Size(334, 491)
        viewHost.TabIndex = 2
        '
        ' pnlCommands
        '
        pnlCommands.Controls.Add(btnOk)
        pnlCommands.Controls.Add(btnClear)
        pnlCommands.Dock = DockStyle.Bottom
        pnlCommands.Location = New Point(2, 493)
        pnlCommands.Margin = New Padding(0)
        pnlCommands.Name = "pnlCommands"
        pnlCommands.Padding = New Padding(8)
        pnlCommands.Size = New Size(334, 63)
        pnlCommands.TabIndex = 3
        '
        ' btnOk
        '
        btnOk.Dock = DockStyle.Right
        btnOk.Location = New Point(206, 8)
        btnOk.Name = "btnOk"
        btnOk.Size = New Size(120, 47)
        btnOk.TabIndex = 0
        btnOk.Text = "OK"
        btnOk.UseVisualStyleBackColor = True
        '
        ' btnClear (slice DGV0-15: where «Anuleaza» was; shown only when the column has a filter)
        '
        btnClear.Dock = DockStyle.Left
        btnClear.Image = My.Resources.Resources.filter_clear_24
        btnClear.ImageAlign = ContentAlignment.MiddleLeft
        btnClear.Location = New Point(8, 8)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(120, 47)
        btnClear.TabIndex = 1
        btnClear.Text = " Șterge"
        btnClear.TextAlign = ContentAlignment.MiddleRight
        btnClear.TextImageRelation = TextImageRelation.ImageBeforeText
        btnClear.UseVisualStyleBackColor = True
        '
        ' pnlHeader (slice DGV0-15: the header strip, painted by the grid; hidden unless the column can group; as tall as the header)
        '
        pnlHeader.Controls.Add(btnGrouping)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Margin = New Padding(0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(340, 42)
        pnlHeader.TabIndex = 1
        '
        ' btnGrouping (the code puts it at the right end of the strip)
        '
        btnGrouping.Image = My.Resources.Resources.grouping
        btnGrouping.IsToggleButton = True
        btnGrouping.Location = New Point(308, 9)
        btnGrouping.Name = "btnGrouping"
        btnGrouping.Size = New Size(24, 24)
        btnGrouping.TabIndex = 0
        btnGrouping.TabStop = False
        '
        ' rollTimer (slice DGV0-15: the roll-down; runs only while the menu opens)
        '
        rollTimer.Interval = 15
        '
        ' tips
        '
        tips.SetToolTipHeader(btnGrouping, "Grupare")
        tips.SetToolTipText(btnGrouping, "Grupează tabelul după această coloană și alege nivelurile de grupare. Apasă încă o dată ca să te întorci la filtre.")
        '
        ' KBotFilterPopup
        '
        AutoScaleMode = AutoScaleMode.None
        ClientSize = New Size(340, 560)
        ControlBox = False
        Controls.Add(pnlFrame)
        Controls.Add(pnlHeader)
        FormBorderStyle = FormBorderStyle.None
        KeyPreview = True
        MaximizeBox = False
        MinimizeBox = False
        Name = "KBotFilterPopup"
        Padding = New Padding(0)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.Manual
        pnlFrame.ResumeLayout(False)
        pnlBody.ResumeLayout(False)
        pnlCommands.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlFrame As Panel
    Friend WithEvents pnlBody As Panel
    Friend WithEvents viewHost As Panel
    Friend WithEvents pnlCommands As Panel
    Friend WithEvents btnOk As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents btnGrouping As KBotButton
    Friend WithEvents rollTimer As Timer
    Friend WithEvents tips As KBotToolTip

End Class
