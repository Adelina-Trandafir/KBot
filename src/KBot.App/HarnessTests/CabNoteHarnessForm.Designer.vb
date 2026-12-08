' Slice CAB0-05: the bench of the CAB correction note (F1135).
'
' House rule: every WinForms control is declared here, in .Designer.vb.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CabNoteHarnessForm
    Inherits KBot.Theming.KBotThemedForm

    Friend WithEvents pnlBara As Panel
    Friend WithEvents btnAutentificare As Button
    Friend WithEvents lblAngajament As Label
    Friend WithEvents cboAngajament As KBot.Controls.KBotComboBox
    Friend WithEvents btnReincarca As Button
    Friend WithEvents lblSesiune As Label

    Friend WithEvents pnlProbe As Panel
    Friend WithEvents btnAzi As Button
    Friend WithEvents btnPregatit As Button
    Friend WithEvents btnXml As Button
    Friend WithEvents btnFisier As Button
    Friend WithEvents btnDeServer As Button
    Friend WithEvents btnFormularGol As Button
    Friend WithEvents btnInchideAdobe As Button
    Friend WithEvents btnJurnal As Button

    Friend WithEvents pnlStare As Panel
    Friend WithEvents lblNota As Label
    Friend WithEvents lblFisier As Label

    Friend WithEvents splRoot As SplitContainer
    Friend WithEvents tree As KBot.Controls.AdvancedTreeControl
    Friend WithEvents splDoc As SplitContainer
    Friend WithEvents preview As ReaderHostPreview
    Friend WithEvents txtJurnal As TextBox

    Friend WithEvents pnlVerdict As Panel
    Friend WithEvents btnPass As Button
    Friend WithEvents btnFail As Button

    Friend WithEvents dlgDeschide As OpenFileDialog
    Friend WithEvents dlgSalveaza As SaveFileDialog

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            ' The log listener goes before the controls do.
            If disposing Then Inchide()
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlBara = New Panel()
        btnAutentificare = New Button()
        lblAngajament = New Label()
        cboAngajament = New KBot.Controls.KBotComboBox()
        btnReincarca = New Button()
        lblSesiune = New Label()
        pnlProbe = New Panel()
        btnAzi = New Button()
        btnPregatit = New Button()
        btnXml = New Button()
        btnFisier = New Button()
        btnDeServer = New Button()
        btnFormularGol = New Button()
        btnInchideAdobe = New Button()
        btnJurnal = New Button()
        pnlStare = New Panel()
        lblNota = New Label()
        lblFisier = New Label()
        splRoot = New SplitContainer()
        tree = New KBot.Controls.AdvancedTreeControl()
        splDoc = New SplitContainer()
        preview = New ReaderHostPreview()
        txtJurnal = New TextBox()
        pnlVerdict = New Panel()
        btnPass = New Button()
        btnFail = New Button()
        dlgDeschide = New OpenFileDialog()
        dlgSalveaza = New SaveFileDialog()
        pnlBara.SuspendLayout()
        pnlProbe.SuspendLayout()
        pnlStare.SuspendLayout()
        CType(splRoot, ComponentModel.ISupportInitialize).BeginInit()
        splRoot.Panel1.SuspendLayout()
        splRoot.Panel2.SuspendLayout()
        splRoot.SuspendLayout()
        CType(splDoc, ComponentModel.ISupportInitialize).BeginInit()
        splDoc.Panel1.SuspendLayout()
        splDoc.Panel2.SuspendLayout()
        splDoc.SuspendLayout()
        pnlVerdict.SuspendLayout()
        SuspendLayout()
        '
        ' pnlBara -- sign-in and the angajament
        '
        pnlBara.Controls.Add(btnAutentificare)
        pnlBara.Controls.Add(lblAngajament)
        pnlBara.Controls.Add(cboAngajament)
        pnlBara.Controls.Add(btnReincarca)
        pnlBara.Controls.Add(lblSesiune)
        pnlBara.Dock = DockStyle.Top
        pnlBara.Height = 44
        pnlBara.Name = "pnlBara"
        pnlBara.TabIndex = 0
        '
        ' btnAutentificare
        '
        btnAutentificare.Location = New Point(8, 7)
        btnAutentificare.Name = "btnAutentificare"
        btnAutentificare.Size = New Size(120, 30)
        btnAutentificare.TabIndex = 0
        btnAutentificare.Text = "Autentificare…"
        btnAutentificare.UseVisualStyleBackColor = True
        '
        ' lblAngajament
        '
        lblAngajament.AutoSize = True
        lblAngajament.Location = New Point(140, 14)
        lblAngajament.Name = "lblAngajament"
        lblAngajament.TabIndex = 1
        lblAngajament.Text = "Angajament:"
        '
        ' cboAngajament
        '
        cboAngajament.DropDownWidth = 760
        cboAngajament.Location = New Point(226, 8)
        cboAngajament.MaxDropDownItems = 20
        cboAngajament.Name = "cboAngajament"
        cboAngajament.Size = New Size(620, 28)
        cboAngajament.TabIndex = 2
        '
        ' btnReincarca
        '
        btnReincarca.Location = New Point(856, 7)
        btnReincarca.Name = "btnReincarca"
        btnReincarca.Size = New Size(130, 30)
        btnReincarca.TabIndex = 3
        btnReincarca.Text = "Recitește notele"
        btnReincarca.UseVisualStyleBackColor = True
        '
        ' lblSesiune
        '
        lblSesiune.AutoSize = True
        lblSesiune.Location = New Point(1000, 14)
        lblSesiune.Name = "lblSesiune"
        lblSesiune.TabIndex = 4
        lblSesiune.Text = "Neautentificat"
        '
        ' pnlProbe -- first row: the probes; second row: the tools
        '
        pnlProbe.Controls.Add(btnAzi)
        pnlProbe.Controls.Add(btnPregatit)
        pnlProbe.Controls.Add(btnXml)
        pnlProbe.Controls.Add(btnFisier)
        pnlProbe.Controls.Add(btnDeServer)
        pnlProbe.Controls.Add(btnFormularGol)
        pnlProbe.Controls.Add(btnInchideAdobe)
        pnlProbe.Controls.Add(btnJurnal)
        pnlProbe.Dock = DockStyle.Top
        pnlProbe.Height = 86
        pnlProbe.Name = "pnlProbe"
        pnlProbe.TabIndex = 1
        '
        ' btnAzi
        '
        btnAzi.Location = New Point(8, 6)
        btnAzi.Name = "btnAzi"
        btnAzi.Size = New Size(240, 34)
        btnAzi.TabIndex = 0
        btnAzi.Text = "1. Metoda veche + semnare"
        btnAzi.UseVisualStyleBackColor = True
        '
        ' btnPregatit
        '
        btnPregatit.Location = New Point(256, 6)
        btnPregatit.Name = "btnPregatit"
        btnPregatit.Size = New Size(320, 34)
        btnPregatit.TabIndex = 1
        btnPregatit.Text = "2. Șablonul pregătit de pe server"
        btnPregatit.UseVisualStyleBackColor = True
        '
        ' btnXml
        '
        btnXml.Location = New Point(584, 6)
        btnXml.Name = "btnXml"
        btnXml.Size = New Size(180, 34)
        btnXml.TabIndex = 2
        btnXml.Text = "3. Generează XML…"
        btnXml.UseVisualStyleBackColor = True
        '
        ' btnFisier
        '
        btnFisier.Location = New Point(772, 6)
        btnFisier.Name = "btnFisier"
        btnFisier.Size = New Size(230, 34)
        btnFisier.TabIndex = 3
        btnFisier.Text = "3. Fișierul meu + semnare…"
        btnFisier.UseVisualStyleBackColor = True
        '
        ' btnDeServer
        '
        btnDeServer.Location = New Point(1010, 6)
        btnDeServer.Name = "btnDeServer"
        btnDeServer.Size = New Size(300, 34)
        btnDeServer.TabIndex = 4
        btnDeServer.Text = "Redeschide de pe server (semnătura 2)"
        btnDeServer.UseVisualStyleBackColor = True
        '
        ' btnFormularGol
        '
        btnFormularGol.Location = New Point(8, 46)
        btnFormularGol.Name = "btnFormularGol"
        btnFormularGol.Size = New Size(240, 34)
        btnFormularGol.TabIndex = 5
        btnFormularGol.Text = "Formular gol MF…"
        btnFormularGol.UseVisualStyleBackColor = True
        '
        ' btnInchideAdobe
        '
        btnInchideAdobe.Location = New Point(256, 46)
        btnInchideAdobe.Name = "btnInchideAdobe"
        btnInchideAdobe.Size = New Size(320, 34)
        btnInchideAdobe.TabIndex = 6
        btnInchideAdobe.Text = "Închide documentul și Adobe"
        btnInchideAdobe.UseVisualStyleBackColor = True
        '
        ' btnJurnal
        '
        btnJurnal.Location = New Point(584, 46)
        btnJurnal.Name = "btnJurnal"
        btnJurnal.Size = New Size(180, 34)
        btnJurnal.TabIndex = 7
        btnJurnal.Text = "Golește jurnalul"
        btnJurnal.UseVisualStyleBackColor = True
        '
        ' pnlStare
        '
        pnlStare.Controls.Add(lblNota)
        pnlStare.Controls.Add(lblFisier)
        pnlStare.Dock = DockStyle.Top
        pnlStare.Height = 26
        pnlStare.Name = "pnlStare"
        pnlStare.TabIndex = 2
        '
        ' lblNota
        '
        lblNota.AutoSize = True
        lblNota.Location = New Point(11, 5)
        lblNota.Name = "lblNota"
        lblNota.TabIndex = 0
        lblNota.Text = "Nota aleasă: —"
        '
        ' lblFisier
        '
        lblFisier.AutoSize = True
        lblFisier.Location = New Point(430, 5)
        lblFisier.Name = "lblFisier"
        lblFisier.TabIndex = 1
        lblFisier.Text = "Niciun document"
        '
        ' splRoot -- the notes on the left; the document and the log on the right
        '
        splRoot.Dock = DockStyle.Fill
        splRoot.Name = "splRoot"
        splRoot.Size = New Size(1360, 620)
        splRoot.Panel1.Controls.Add(tree)
        splRoot.Panel2.Controls.Add(splDoc)
        splRoot.SplitterDistance = 340
        splRoot.TabIndex = 3
        '
        ' tree
        '
        tree.Dock = DockStyle.Fill
        tree.Name = "tree"
        tree.TabIndex = 0
        '
        ' splDoc -- the real Adobe preview, then the live log
        '
        splDoc.Dock = DockStyle.Fill
        splDoc.Name = "splDoc"
        splDoc.Size = New Size(1016, 620)
        splDoc.Panel1.Controls.Add(preview)
        splDoc.Panel2.Controls.Add(txtJurnal)
        splDoc.SplitterDistance = 580
        splDoc.TabIndex = 0
        '
        ' preview
        '
        preview.Dock = DockStyle.Fill
        preview.Name = "preview"
        preview.TabIndex = 0
        '
        ' txtJurnal
        '
        txtJurnal.Dock = DockStyle.Fill
        txtJurnal.Multiline = True
        txtJurnal.Name = "txtJurnal"
        txtJurnal.ReadOnly = True
        txtJurnal.ScrollBars = ScrollBars.Both
        txtJurnal.TabIndex = 0
        txtJurnal.WordWrap = False
        '
        ' pnlVerdict
        '
        pnlVerdict.Controls.Add(btnPass)
        pnlVerdict.Controls.Add(btnFail)
        pnlVerdict.Dock = DockStyle.Bottom
        pnlVerdict.Height = 44
        pnlVerdict.Name = "pnlVerdict"
        pnlVerdict.Size = New Size(1360, 44)
        pnlVerdict.TabIndex = 4
        '
        ' btnPass -- Yes/No, so that closing with X stays «no verdict» (Cancel)
        '
        btnPass.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnPass.DialogResult = DialogResult.Yes
        btnPass.Location = New Point(1242, 7)
        btnPass.Name = "btnPass"
        btnPass.Size = New Size(110, 30)
        btnPass.TabIndex = 0
        btnPass.Text = "Merge"
        btnPass.UseVisualStyleBackColor = True
        '
        ' btnFail
        '
        btnFail.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnFail.DialogResult = DialogResult.No
        btnFail.Location = New Point(1122, 7)
        btnFail.Name = "btnFail"
        btnFail.Size = New Size(110, 30)
        btnFail.TabIndex = 1
        btnFail.Text = "Nu merge"
        btnFail.UseVisualStyleBackColor = True
        '
        ' dlgDeschide
        '
        dlgDeschide.Filter = "PDF|*.pdf|Toate fișierele|*.*"
        '
        ' CabNoteHarnessForm
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1360, 820)
        ' Children in REVERSE dock order: Fill first, then the docked edges.
        Controls.Add(splRoot)
        Controls.Add(pnlVerdict)
        Controls.Add(pnlStare)
        Controls.Add(pnlProbe)
        Controls.Add(pnlBara)
        Name = "CabNoteHarnessForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Banc nota de corecție CAB — semnare, formular pregătit, XML (000_DEMO)"
        pnlBara.ResumeLayout(False)
        pnlBara.PerformLayout()
        pnlProbe.ResumeLayout(False)
        pnlStare.ResumeLayout(False)
        pnlStare.PerformLayout()
        splRoot.Panel1.ResumeLayout(False)
        splRoot.Panel2.ResumeLayout(False)
        CType(splRoot, ComponentModel.ISupportInitialize).EndInit()
        splRoot.ResumeLayout(False)
        splDoc.Panel1.ResumeLayout(False)
        splDoc.Panel2.ResumeLayout(False)
        splDoc.Panel2.PerformLayout()
        CType(splDoc, ComponentModel.ISupportInitialize).EndInit()
        splDoc.ResumeLayout(False)
        pnlVerdict.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

End Class
