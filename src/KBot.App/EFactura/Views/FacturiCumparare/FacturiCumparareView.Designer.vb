Imports KBot.Controls

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FacturiCumparareView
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
        tips = New KBotToolTip(components)
        tlyBody = New KBotTableLayoutPanel()
        pnlArbore = New System.Windows.Forms.Panel()
        arbore = New EFacturaTree()
        pnlDetaliu = New System.Windows.Forms.Panel()
        pgLista = New FacturiCumparareListaPage()
        detalii = New FacturiCumparareDetaliiView()
        ntfMesaj = New KBotNotice()
        angajamente = New KeAngajamenteView()
        receptii = New KeReceptiiView()
        tlyBody.SuspendLayout()
        pnlArbore.SuspendLayout()
        pnlDetaliu.SuspendLayout()
        SuspendLayout()
        ' 
        ' tlyBody
        ' 
        tlyBody.ColumnCount = 2
        tlyBody.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F))
        tlyBody.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F))
        tlyBody.Controls.Add(pnlArbore, 0, 0)
        tlyBody.Controls.Add(pnlDetaliu, 1, 0)
        tlyBody.Dock = System.Windows.Forms.DockStyle.Fill
        tlyBody.Location = New System.Drawing.Point(0, 0)
        tlyBody.Margin = New System.Windows.Forms.Padding(0)
        tlyBody.Name = "tlyBody"
        tlyBody.RowCount = 1
        tlyBody.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F))
        tlyBody.Size = New System.Drawing.Size(1500, 900)
        tlyBody.TabIndex = 0
        ' 
        ' pnlArbore
        ' 
        pnlArbore.Controls.Add(arbore)
        pnlArbore.Dock = System.Windows.Forms.DockStyle.Fill
        pnlArbore.Location = New System.Drawing.Point(0, 0)
        pnlArbore.Margin = New System.Windows.Forms.Padding(0, 0, 9, 0)
        pnlArbore.Name = "pnlArbore"
        pnlArbore.Size = New System.Drawing.Size(360, 900)
        pnlArbore.TabIndex = 0
        '
        ' arbore: the one tree of the received invoices (slice 03EF-16)
        '
        arbore.Dock = System.Windows.Forms.DockStyle.Fill
        arbore.Location = New System.Drawing.Point(0, 0)
        arbore.Margin = New System.Windows.Forms.Padding(0)
        arbore.Name = "arbore"
        arbore.Size = New System.Drawing.Size(360, 900)
        arbore.TabIndex = 0
        ' 
        ' pnlDetaliu
        ' 
        pnlDetaliu.Controls.Add(pgLista)
        pnlDetaliu.Controls.Add(detalii)
        pnlDetaliu.Controls.Add(ntfMesaj)
        pnlDetaliu.Dock = System.Windows.Forms.DockStyle.Fill
        pnlDetaliu.Location = New System.Drawing.Point(360, 0)
        pnlDetaliu.Margin = New System.Windows.Forms.Padding(0)
        pnlDetaliu.Name = "pnlDetaliu"
        pnlDetaliu.Size = New System.Drawing.Size(1140, 900)
        pnlDetaliu.TabIndex = 0
        pnlDetaliu.Tag = "Card"
        ' 
        ' pgLista
        ' 
        pgLista.Dock = System.Windows.Forms.DockStyle.Fill
        pgLista.Font = New System.Drawing.Font("Calibri", 9F)
        pgLista.Location = New System.Drawing.Point(0, 0)
        pgLista.Margin = New System.Windows.Forms.Padding(0)
        pgLista.Name = "pgLista"
        pgLista.Padding = New System.Windows.Forms.Padding(0)
        pgLista.Size = New System.Drawing.Size(1140, 856)
        pgLista.TabIndex = 3
        pgLista.Visible = False
        '
        ' detalii
        '
        detalii.Dock = System.Windows.Forms.DockStyle.Fill
        detalii.Location = New System.Drawing.Point(0, 0)
        detalii.Margin = New System.Windows.Forms.Padding(0)
        detalii.Name = "detalii"
        detalii.Size = New System.Drawing.Size(1140, 856)
        detalii.TabIndex = 2
        ' 
        ' ntfMesaj
        ' 
        ntfMesaj.BackColor = Drawing.Color.Transparent
        ntfMesaj.Dock = System.Windows.Forms.DockStyle.Bottom
        ntfMesaj.Location = New System.Drawing.Point(0, 856)
        ntfMesaj.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        ntfMesaj.Name = "ntfMesaj"
        ntfMesaj.Size = New System.Drawing.Size(1140, 44)
        ntfMesaj.TabIndex = 1
        ntfMesaj.TabStop = False
        ntfMesaj.Visible = False
        ' 
        ' angajamente
        ' 
        angajamente.Dock = System.Windows.Forms.DockStyle.Fill
        angajamente.Location = New System.Drawing.Point(0, 900)
        angajamente.Margin = New System.Windows.Forms.Padding(0)
        angajamente.Name = "angajamente"
        angajamente.Size = New System.Drawing.Size(360, 1)
        angajamente.TabIndex = 2
        angajamente.Visible = False
        ' 
        ' receptii
        ' 
        receptii.Dock = System.Windows.Forms.DockStyle.Fill
        receptii.Location = New System.Drawing.Point(0, 0)
        receptii.Margin = New System.Windows.Forms.Padding(0)
        receptii.Name = "receptii"
        receptii.Size = New System.Drawing.Size(1140, 901)
        receptii.TabIndex = 0
        receptii.Visible = False
        ' 
        ' FacturiCumparareView
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(144F, 144F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Controls.Add(receptii)
        Controls.Add(tlyBody)
        Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Name = "FacturiCumparareView"
        Size = New System.Drawing.Size(1500, 900)
        tlyBody.ResumeLayout(False)
        pnlArbore.ResumeLayout(False)
        pnlDetaliu.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyBody As KBotTableLayoutPanel
    Friend WithEvents pnlArbore As System.Windows.Forms.Panel
    Friend WithEvents arbore As EFacturaTree
    Friend WithEvents pnlDetaliu As System.Windows.Forms.Panel
    Friend WithEvents angajamente As KeAngajamenteView
    Friend WithEvents receptii As KeReceptiiView
    Friend WithEvents detalii As FacturiCumparareDetaliiView
    Friend WithEvents pgLista As FacturiCumparareListaPage
    Friend WithEvents ntfMesaj As KBotNotice
End Class
