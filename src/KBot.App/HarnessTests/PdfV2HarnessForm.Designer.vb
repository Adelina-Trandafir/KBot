#If DEBUG Then
' Bench for slice PDFV-01: the PDFV2 viewer (event-driven Save As trap) loading a PDF the operator picks.
'
' House rule: every WinForms control is declared here, in .Designer.vb.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PdfV2HarnessForm
    Inherits KBot.Theming.KBotThemedForm

    Friend WithEvents pnlBar As Panel
    Friend WithEvents btnOpen As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnSeen As Button
    Friend WithEvents btnCopyFolder As Button
    Friend WithEvents lblFile As Label
    Friend WithEvents pnlOptions As Panel
    Friend WithEvents chkSrc As CheckBox
    Friend WithEvents chkSaveTrap As CheckBox
    Friend WithEvents chkLogAll As CheckBox
    Friend WithEvents chkChildren As CheckBox
    Friend WithEvents chkLock As CheckBox
    Friend WithEvents pnlHost As Panel
    Friend WithEvents pnlSide As Panel
    Friend WithEvents txtSummary As TextBox
    Friend WithEvents pnlSideButtons As Panel
    Friend WithEvents btnSummary As Button
    Friend WithEvents btnResetCounters As Button
    Friend WithEvents btnLogFile As Button
    Friend WithEvents btnClearLog As Button
    Friend WithEvents btnWindows As Button
    Friend WithEvents pnlVerdict As Panel
    Friend WithEvents btnPass As Button
    Friend WithEvents btnFail As Button
    Friend WithEvents dlgOpen As OpenFileDialog

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            ' The viewer (and the control it hosts) goes before the controls do.
            If disposing Then ShutDownBench()
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlBar = New Panel()
        btnOpen = New Button()
        btnClose = New Button()
        btnSeen = New Button()
        btnCopyFolder = New Button()
        lblFile = New Label()
        pnlOptions = New Panel()
        chkSrc = New CheckBox()
        chkSaveTrap = New CheckBox()
        chkLogAll = New CheckBox()
        chkChildren = New CheckBox()
        chkLock = New CheckBox()
        pnlHost = New Panel()
        pnlSide = New Panel()
        txtSummary = New TextBox()
        pnlSideButtons = New Panel()
        btnSummary = New Button()
        btnResetCounters = New Button()
        btnLogFile = New Button()
        btnClearLog = New Button()
        btnWindows = New Button()
        pnlVerdict = New Panel()
        btnPass = New Button()
        btnFail = New Button()
        dlgOpen = New OpenFileDialog()
        pnlBar.SuspendLayout()
        pnlOptions.SuspendLayout()
        pnlSide.SuspendLayout()
        pnlSideButtons.SuspendLayout()
        pnlVerdict.SuspendLayout()
        SuspendLayout()
        '
        ' pnlBar -- one strip: the label fills the left, every button is docked to the RIGHT, one after the other.
        ' Children in REVERSE dock order: the label (Fill) first, then the buttons, the LAST added being the rightmost.
        '
        pnlBar.Controls.Add(lblFile)
        pnlBar.Controls.Add(btnOpen)
        pnlBar.Controls.Add(btnClose)
        pnlBar.Controls.Add(btnSeen)
        pnlBar.Controls.Add(btnCopyFolder)
        pnlBar.Dock = DockStyle.Top
        pnlBar.Height = 40
        pnlBar.Name = "pnlBar"
        pnlBar.Padding = New Padding(8, 4, 8, 4)
        pnlBar.TabIndex = 0
        '
        ' btnOpen -- the PDF itself (a copy is loaded while the trap checkbox is on)
        '
        btnOpen.AutoSize = True
        btnOpen.Dock = DockStyle.Right
        btnOpen.Margin = New Padding(3)
        btnOpen.Name = "btnOpen"
        btnOpen.Padding = New Padding(8, 2, 8, 2)
        btnOpen.TabIndex = 0
        btnOpen.Text = "Deschide un PDF…"
        btnOpen.UseVisualStyleBackColor = True
        '
        ' btnClose -- releases the control (the next PDF gets a new one)
        '
        btnClose.AutoSize = True
        btnClose.Dock = DockStyle.Right
        btnClose.Margin = New Padding(3)
        btnClose.Name = "btnClose"
        btnClose.Padding = New Padding(8, 2, 8, 2)
        btnClose.TabIndex = 1
        btnClose.Text = "Închide documentul"
        btnClose.UseVisualStyleBackColor = True
        '
        ' btnSeen -- the moment the document LOOKS loaded, into pdfv2.log
        '
        btnSeen.AutoSize = True
        btnSeen.Dock = DockStyle.Right
        btnSeen.Margin = New Padding(3)
        btnSeen.Name = "btnSeen"
        btnSeen.Padding = New Padding(8, 2, 8, 2)
        btnSeen.TabIndex = 2
        btnSeen.Text = "Îl văd încărcat"
        btnSeen.UseVisualStyleBackColor = True
        '
        ' btnCopyFolder -- the copy in Explorer (the signed file is checked there)
        '
        btnCopyFolder.AutoSize = True
        btnCopyFolder.Dock = DockStyle.Right
        btnCopyFolder.Enabled = False
        btnCopyFolder.Margin = New Padding(3)
        btnCopyFolder.Name = "btnCopyFolder"
        btnCopyFolder.Padding = New Padding(8, 2, 8, 2)
        btnCopyFolder.TabIndex = 4
        btnCopyFolder.Text = "Arată copia"
        btnCopyFolder.UseVisualStyleBackColor = True
        '
        ' lblFile
        '
        lblFile.AutoEllipsis = True
        lblFile.AutoSize = False
        lblFile.Dock = DockStyle.Fill
        lblFile.Name = "lblFile"
        lblFile.TabIndex = 5
        lblFile.Text = "Niciun document"
        lblFile.TextAlign = ContentAlignment.MiddleLeft
        '
        ' pnlOptions -- the check boxes, one row of their own; each docked LEFT, the first added is the rightmost
        '
        pnlOptions.Controls.Add(chkLock)
        pnlOptions.Controls.Add(chkChildren)
        pnlOptions.Controls.Add(chkLogAll)
        pnlOptions.Controls.Add(chkSaveTrap)
        pnlOptions.Controls.Add(chkSrc)
        pnlOptions.Dock = DockStyle.Top
        pnlOptions.Height = 30
        pnlOptions.Name = "pnlOptions"
        pnlOptions.Padding = New Padding(8, 2, 8, 2)
        pnlOptions.TabIndex = 1
        '
        ' chkSrc -- load through the control's src property (file:///) instead of LoadFile; from the next PDF
        '
        chkSrc.AutoSize = True
        chkSrc.Checked = True
        chkSrc.CheckState = CheckState.Checked
        chkSrc.Dock = DockStyle.Left
        chkSrc.Name = "chkSrc"
        chkSrc.Padding = New Padding(0, 0, 12, 0)
        chkSrc.TabIndex = 0
        chkSrc.Text = "Încarcă prin src"
        chkSrc.UseVisualStyleBackColor = True
        '
        ' chkSaveTrap -- signing and saving as in the app: the PDF is COPIED to TempPdf and the copy is loaded, with the
        ' PDFV2 Save As trap on (the trap overwrites the file it loaded, so never the operator's original). From the next PDF.
        '
        chkSaveTrap.AutoSize = True
        chkSaveTrap.Checked = True
        chkSaveTrap.CheckState = CheckState.Checked
        chkSaveTrap.Dock = DockStyle.Left
        chkSaveTrap.Name = "chkSaveTrap"
        chkSaveTrap.Padding = New Padding(0, 0, 12, 0)
        chkSaveTrap.TabIndex = 1
        chkSaveTrap.Text = "Capcana PDFV2 «Salvare ca» (pe o copie)"
        chkSaveTrap.UseVisualStyleBackColor = True
        '
        '
        ' chkLogAll -- write EVERY top-level window event of the machine (a lot); off = Adobe, dialogs and our own windows
        '
        chkLogAll.AutoSize = True
        chkLogAll.Dock = DockStyle.Left
        chkLogAll.Name = "chkLogAll"
        chkLogAll.Padding = New Padding(0, 0, 12, 0)
        chkLogAll.TabIndex = 4
        chkLogAll.Text = "Jurnal: toate top-level"
        chkLogAll.UseVisualStyleBackColor = True
        '
        ' chkChildren -- with every Adobe window shown, write ITS child windows too (the buttons and texts of a dialog)
        '
        chkChildren.AutoSize = True
        chkChildren.Dock = DockStyle.Left
        chkChildren.Name = "chkChildren"
        chkChildren.Padding = New Padding(0, 0, 12, 0)
        chkChildren.TabIndex = 5
        chkChildren.Text = "Jurnal: și copiii ferestrelor Adobe"
        chkChildren.UseVisualStyleBackColor = True
        '
        ' chkLock -- lock Adobe after the first Save As (what the application's viewer does). Off by default in PDFV2, so
        ' the bench can sign and save more than once in one run. From the next PDF.
        '
        chkLock.AutoSize = True
        chkLock.Dock = DockStyle.Left
        chkLock.Name = "chkLock"
        chkLock.Padding = New Padding(0, 0, 12, 0)
        chkLock.TabIndex = 6
        chkLock.Text = "Blochează Adobe după salvare"
        chkLock.UseVisualStyleBackColor = True
        '
        ' pnlSide -- the scorecard, on the right
        '
        pnlSide.Controls.Add(txtSummary)
        pnlSide.Controls.Add(pnlSideButtons)
        pnlSide.Dock = DockStyle.Right
        pnlSide.Name = "pnlSide"
        pnlSide.Padding = New Padding(4)
        pnlSide.TabIndex = 2
        pnlSide.Width = 780
        '
        ' pnlSideButtons -- the three buttons of the scorecard, docked LEFT
        '
        pnlSideButtons.Controls.Add(btnWindows)
        pnlSideButtons.Controls.Add(btnClearLog)
        pnlSideButtons.Controls.Add(btnLogFile)
        pnlSideButtons.Controls.Add(btnResetCounters)
        pnlSideButtons.Controls.Add(btnSummary)
        pnlSideButtons.Dock = DockStyle.Top
        pnlSideButtons.Height = 34
        pnlSideButtons.Name = "pnlSideButtons"
        pnlSideButtons.TabIndex = 0
        '
        ' btnSummary -- reads the counters now
        '
        btnSummary.AutoSize = True
        btnSummary.Dock = DockStyle.Left
        btnSummary.Name = "btnSummary"
        btnSummary.Padding = New Padding(6, 2, 6, 2)
        btnSummary.TabIndex = 0
        btnSummary.Text = "Scorecard"
        btnSummary.UseVisualStyleBackColor = True
        '
        ' btnResetCounters -- a new run: counters back to zero
        '
        btnResetCounters.AutoSize = True
        btnResetCounters.Dock = DockStyle.Left
        btnResetCounters.Name = "btnResetCounters"
        btnResetCounters.Padding = New Padding(6, 2, 6, 2)
        btnResetCounters.TabIndex = 1
        btnResetCounters.Text = "Contoare la zero"
        btnResetCounters.UseVisualStyleBackColor = True
        '
        ' btnLogFile -- opens pdfv2.log in the default editor
        '
        btnLogFile.AutoSize = True
        btnLogFile.Dock = DockStyle.Left
        btnLogFile.Name = "btnLogFile"
        btnLogFile.Padding = New Padding(6, 2, 6, 2)
        btnLogFile.TabIndex = 2
        btnLogFile.Text = "Deschide pdfv2.log"
        btnLogFile.UseVisualStyleBackColor = True
        '
        ' btnClearLog -- empties pdfv2.log (a clean file for the next test)
        '
        btnClearLog.AutoSize = True
        btnClearLog.Dock = DockStyle.Left
        btnClearLog.Name = "btnClearLog"
        btnClearLog.Padding = New Padding(6, 2, 6, 2)
        btnClearLog.TabIndex = 3
        btnClearLog.Text = "Golește jurnalul"
        btnClearLog.UseVisualStyleBackColor = True
        '
        ' btnWindows -- every top-level window of an Adobe process now: hwnd, class, caption, process, rectangle (+ children)
        '
        btnWindows.AutoSize = True
        btnWindows.Dock = DockStyle.Left
        btnWindows.Name = "btnWindows"
        btnWindows.Padding = New Padding(6, 2, 6, 2)
        btnWindows.TabIndex = 4
        btnWindows.Text = "Ferestre Adobe acum"
        btnWindows.UseVisualStyleBackColor = True
        '
        ' txtSummary -- the verdict lines, then every counter
        '
        txtSummary.Dock = DockStyle.Fill
        txtSummary.Font = New Font("Consolas", 9.0F)
        txtSummary.Multiline = True
        txtSummary.Name = "txtSummary"
        txtSummary.ReadOnly = True
        txtSummary.ScrollBars = ScrollBars.Vertical
        txtSummary.TabIndex = 1
        txtSummary.WordWrap = False
        '
        ' pnlHost -- the panel the AcroPDF control fills
        '
        pnlHost.BorderStyle = BorderStyle.FixedSingle
        pnlHost.Dock = DockStyle.Fill
        pnlHost.Name = "pnlHost"
        pnlHost.TabIndex = 3
        '
        ' pnlVerdict -- Yes/No, docked RIGHT, so that closing with X stays «no verdict» (Cancel)
        '
        pnlVerdict.Controls.Add(btnFail)
        pnlVerdict.Controls.Add(btnPass)
        pnlVerdict.Dock = DockStyle.Bottom
        pnlVerdict.Height = 44
        pnlVerdict.Name = "pnlVerdict"
        pnlVerdict.Padding = New Padding(8, 6, 8, 6)
        pnlVerdict.TabIndex = 4
        '
        ' btnPass -- right-most: «Yes» is always on the right
        '
        btnPass.AutoSize = True
        btnPass.DialogResult = DialogResult.Yes
        btnPass.Dock = DockStyle.Right
        btnPass.Name = "btnPass"
        btnPass.Padding = New Padding(14, 2, 14, 2)
        btnPass.TabIndex = 0
        btnPass.Text = "Merge"
        btnPass.UseVisualStyleBackColor = True
        '
        ' btnFail -- «No» is always on the left of «Yes»
        '
        btnFail.AutoSize = True
        btnFail.DialogResult = DialogResult.No
        btnFail.Dock = DockStyle.Right
        btnFail.Name = "btnFail"
        btnFail.Padding = New Padding(14, 2, 14, 2)
        btnFail.TabIndex = 1
        btnFail.Text = "Nu merge"
        btnFail.UseVisualStyleBackColor = True
        '
        ' dlgOpen
        '
        dlgOpen.Filter = "Documente PDF|*.pdf|Toate fișierele|*.*"
        dlgOpen.Title = "Alege PDF-ul de deschis în PDFV2"
        '
        ' PdfV2HarnessForm
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1500, 900)
        ' Children in REVERSE dock order: Fill first, then the docked edges.
        Controls.Add(pnlHost)
        Controls.Add(pnlSide)
        Controls.Add(pnlVerdict)
        Controls.Add(pnlOptions)
        Controls.Add(pnlBar)
        Name = "PdfV2HarnessForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Banc PDFV2 — capcană pe evenimente, fără timer de sondare"
        pnlBar.ResumeLayout(False)
        pnlBar.PerformLayout()
        pnlOptions.ResumeLayout(False)
        pnlOptions.PerformLayout()
        pnlSideButtons.ResumeLayout(False)
        pnlSideButtons.PerformLayout()
        pnlSide.ResumeLayout(False)
        pnlSide.PerformLayout()
        pnlVerdict.ResumeLayout(False)
        pnlVerdict.PerformLayout()
        ResumeLayout(False)
    End Sub

End Class
#End If
