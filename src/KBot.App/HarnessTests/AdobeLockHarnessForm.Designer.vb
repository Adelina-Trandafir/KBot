' Slice ADB0-02: the bench of the Adobe lock at «Salvare».
'
' House rule: every WinForms control is declared here, in .Designer.vb.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AdobeLockHarnessForm
    Inherits KBot.Theming.KBotThemedForm

    Friend WithEvents pnlBara As Panel
    Friend WithEvents btnAutentificare As Button
    Friend WithEvents lblAngajament As Label
    Friend WithEvents cboAngajament As KBot.Controls.KBotComboBox
    Friend WithEvents lblSesiune As Label

    Friend WithEvents pnlProbe As Panel
    Friend WithEvents btnGenereaza As Button
    Friend WithEvents btnFisier As Button
    Friend WithEvents btnDeServer As Button
    Friend WithEvents lblMotor As Label
    Friend WithEvents cboMotor As KBot.Controls.KBotComboBox
    Friend WithEvents lblIntarziere As Label
    Friend WithEvents cboIntarziere As KBot.Controls.KBotComboBox
    Friend WithEvents btnBlocheaza As Button
    Friend WithEvents btnDeblocheaza As Button
    Friend WithEvents btnInchideAdobe As Button
    Friend WithEvents btnJurnal As Button

    Friend WithEvents pnlStare As Panel
    Friend WithEvents lblOrd As Label
    Friend WithEvents lblFisier As Label
    Friend WithEvents lblBlocare As Label

    Friend WithEvents splRoot As SplitContainer
    Friend WithEvents tree As KBot.Controls.AdvancedTreeControl
    Friend WithEvents splDoc As SplitContainer
    Friend WithEvents preview As ReaderHostPreview
    Friend WithEvents txtJurnal As TextBox

    Friend WithEvents pnlVerdict As Panel
    Friend WithEvents btnPass As Button
    Friend WithEvents btnFail As Button

    Friend WithEvents dlgDeschide As OpenFileDialog
    Friend WithEvents tmrProba As Timer

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            ' The log listener and the probe go before the controls do.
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
        lblSesiune = New Label()
        pnlProbe = New Panel()
        btnGenereaza = New Button()
        btnFisier = New Button()
        btnDeServer = New Button()
        lblMotor = New Label()
        cboMotor = New KBot.Controls.KBotComboBox()
        lblIntarziere = New Label()
        cboIntarziere = New KBot.Controls.KBotComboBox()
        btnBlocheaza = New Button()
        btnDeblocheaza = New Button()
        btnInchideAdobe = New Button()
        btnJurnal = New Button()
        pnlStare = New Panel()
        lblOrd = New Label()
        lblFisier = New Label()
        lblBlocare = New Label()
        splRoot = New SplitContainer()
        tree = New KBot.Controls.AdvancedTreeControl()
        splDoc = New SplitContainer()
        preview = New ReaderHostPreview()
        txtJurnal = New TextBox()
        pnlVerdict = New Panel()
        btnPass = New Button()
        btnFail = New Button()
        dlgDeschide = New OpenFileDialog()
        tmrProba = New Timer(components)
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
        ' lblSesiune
        '
        lblSesiune.AutoSize = True
        lblSesiune.Location = New Point(864, 14)
        lblSesiune.Name = "lblSesiune"
        lblSesiune.TabIndex = 3
        lblSesiune.Text = "Neautentificat"
        '
        ' pnlProbe -- first row: the document; second row: the lock and the tools
        '
        pnlProbe.Controls.Add(btnGenereaza)
        pnlProbe.Controls.Add(btnFisier)
        pnlProbe.Controls.Add(btnDeServer)
        pnlProbe.Controls.Add(lblMotor)
        pnlProbe.Controls.Add(cboMotor)
        pnlProbe.Controls.Add(lblIntarziere)
        pnlProbe.Controls.Add(cboIntarziere)
        pnlProbe.Controls.Add(btnBlocheaza)
        pnlProbe.Controls.Add(btnDeblocheaza)
        pnlProbe.Controls.Add(btnInchideAdobe)
        pnlProbe.Controls.Add(btnJurnal)
        pnlProbe.Dock = DockStyle.Top
        pnlProbe.Height = 86
        pnlProbe.Name = "pnlProbe"
        pnlProbe.TabIndex = 1
        '
        ' btnGenereaza
        '
        btnGenereaza.Location = New Point(8, 6)
        btnGenereaza.Name = "btnGenereaza"
        btnGenereaza.Size = New Size(220, 34)
        btnGenereaza.TabIndex = 0
        btnGenereaza.Text = "Generează și deschide"
        btnGenereaza.UseVisualStyleBackColor = True
        '
        ' btnFisier
        '
        btnFisier.Location = New Point(236, 6)
        btnFisier.Name = "btnFisier"
        btnFisier.Size = New Size(170, 34)
        btnFisier.TabIndex = 1
        btnFisier.Text = "Fișierul meu…"
        btnFisier.UseVisualStyleBackColor = True
        '
        ' btnDeServer
        '
        btnDeServer.Location = New Point(414, 6)
        btnDeServer.Name = "btnDeServer"
        btnDeServer.Size = New Size(300, 34)
        btnDeServer.TabIndex = 2
        btnDeServer.Text = "Redeschide de pe server (semnat)"
        btnDeServer.UseVisualStyleBackColor = True
        '
        ' lblMotor
        '
        lblMotor.AutoSize = True
        lblMotor.Location = New Point(730, 13)
        lblMotor.Name = "lblMotor"
        lblMotor.TabIndex = 3
        lblMotor.Text = "Afișare:"
        '
        ' cboMotor
        '
        cboMotor.Location = New Point(790, 8)
        cboMotor.Name = "cboMotor"
        cboMotor.Size = New Size(190, 28)
        cboMotor.TabIndex = 4
        '
        ' lblIntarziere
        '
        lblIntarziere.AutoSize = True
        lblIntarziere.Location = New Point(996, 13)
        lblIntarziere.Name = "lblIntarziere"
        lblIntarziere.TabIndex = 5
        lblIntarziere.Text = "Server mai lent cu (s):"
        '
        ' cboIntarziere
        '
        cboIntarziere.Location = New Point(1140, 8)
        cboIntarziere.Name = "cboIntarziere"
        cboIntarziere.Size = New Size(80, 28)
        cboIntarziere.TabIndex = 6
        '
        ' btnBlocheaza
        '
        btnBlocheaza.Location = New Point(8, 46)
        btnBlocheaza.Name = "btnBlocheaza"
        btnBlocheaza.Size = New Size(220, 34)
        btnBlocheaza.TabIndex = 7
        btnBlocheaza.Text = "Blochează acum"
        btnBlocheaza.UseVisualStyleBackColor = True
        '
        ' btnDeblocheaza
        '
        btnDeblocheaza.Location = New Point(236, 46)
        btnDeblocheaza.Name = "btnDeblocheaza"
        btnDeblocheaza.Size = New Size(170, 34)
        btnDeblocheaza.TabIndex = 8
        btnDeblocheaza.Text = "Deblochează"
        btnDeblocheaza.UseVisualStyleBackColor = True
        '
        ' btnInchideAdobe
        '
        btnInchideAdobe.Location = New Point(414, 46)
        btnInchideAdobe.Name = "btnInchideAdobe"
        btnInchideAdobe.Size = New Size(300, 34)
        btnInchideAdobe.TabIndex = 9
        btnInchideAdobe.Text = "Închide documentul și Adobe"
        btnInchideAdobe.UseVisualStyleBackColor = True
        '
        ' btnJurnal
        '
        btnJurnal.Location = New Point(730, 46)
        btnJurnal.Name = "btnJurnal"
        btnJurnal.Size = New Size(180, 34)
        btnJurnal.TabIndex = 10
        btnJurnal.Text = "Golește jurnalul"
        btnJurnal.UseVisualStyleBackColor = True
        '
        ' pnlStare
        '
        pnlStare.Controls.Add(lblOrd)
        pnlStare.Controls.Add(lblFisier)
        pnlStare.Controls.Add(lblBlocare)
        pnlStare.Dock = DockStyle.Top
        pnlStare.Height = 50
        pnlStare.Name = "pnlStare"
        pnlStare.TabIndex = 2
        '
        ' lblOrd
        '
        lblOrd.AutoSize = True
        lblOrd.Location = New Point(11, 5)
        lblOrd.Name = "lblOrd"
        lblOrd.TabIndex = 0
        lblOrd.Text = "Aleasă: —"
        '
        ' lblFisier
        '
        lblFisier.AutoSize = True
        lblFisier.Location = New Point(430, 5)
        lblFisier.Name = "lblFisier"
        lblFisier.TabIndex = 1
        lblFisier.Text = "Niciun document"
        '
        ' lblBlocare
        '
        lblBlocare.AutoSize = True
        lblBlocare.Location = New Point(11, 28)
        lblBlocare.Name = "lblBlocare"
        lblBlocare.TabIndex = 2
        lblBlocare.Text = "Adobe: —"
        '
        ' splRoot -- the ordonantari on the left; the document and the log on the right
        '
        splRoot.Dock = DockStyle.Fill
        splRoot.Name = "splRoot"
        splRoot.Size = New Size(1360, 640)
        splRoot.Panel1.Controls.Add(tree)
        splRoot.Panel2.Controls.Add(splDoc)
        splRoot.SplitterDistance = 300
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
        splDoc.Size = New Size(1056, 640)
        splDoc.Panel1.Controls.Add(preview)
        splDoc.Panel2.Controls.Add(txtJurnal)
        splDoc.SplitterDistance = 640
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
        dlgDeschide.Title = "Alege fișierul tău (se lucrează pe o copie)"
        '
        ' tmrProba
        '
        tmrProba.Interval = 50
        '
        ' AdobeLockHarnessForm
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1360, 860)
        ' Children in REVERSE dock order: Fill first, then the docked edges.
        Controls.Add(splRoot)
        Controls.Add(pnlVerdict)
        Controls.Add(pnlStare)
        Controls.Add(pnlProbe)
        Controls.Add(pnlBara)
        Name = "AdobeLockHarnessForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Banc Adobe blocat la «Salvare» — ordonanțare (000_DEMO)"
        pnlBara.ResumeLayout(False)
        pnlBara.PerformLayout()
        pnlProbe.ResumeLayout(False)
        pnlProbe.PerformLayout()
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
