Imports KBot.Controls

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SetariAplicatieView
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
        Dim KBotNavItem1 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem2 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem3 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem4 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem5 As KBotNavItem = New KBotNavItem()
        Dim KBotNavItem6 As KBotNavItem = New KBotNavItem()
        tips = New KBotToolTip(components)
        pnlFinantare = New Panel()
        cboVerbose = New KBotComboBox()
        chkRibbonCompact = New CheckBox()
        chkSidebarInSpate = New CheckBox()
        chkHistoryCaption = New CheckBox()
        chkHistoryRibbon = New CheckBox()
        chkShowBrowser = New CheckBox()
        chkReceptii = New CheckBox()
        chkStartMaximized = New CheckBox()
        chkTutorialInitial = New CheckBox()
        chkAvertismentAdobe = New CheckBox()
        chkAvansate = New CheckBox()
        chkKeZi = New CheckBox()
        chkProtectiePlati = New CheckBox()
        cboAdobeMotor = New KBotComboBox()
        btnAdobeGazduire = New Button()
        chkAdobeClasic = New CheckBox()
        chkAdobeHover = New CheckBox()
        chkAdobeSemnareModerna = New CheckBox()
        chkAcroTrace = New CheckBox()
        chkAcroNou = New CheckBox()
        chkAcroLatime = New CheckBox()
        btnMesajeAdobe = New Button()
        p_btnCfpStamp = New Button()
        cboExcelRibbon = New KBotComboBox()
        cboSortare = New KBotComboBox()
        cboOrdine = New KBotComboBox()
        chkNumeCod = New CheckBox()
        chkNumeSurse = New CheckBox()
        chkDataCod = New CheckBox()
        chkDataSurse = New CheckBox()
        txtLatimeCod = New KBotTextField()
        txtLatimeSurse = New KBotTextField()
        navPagini = New KBotNavList()
        tlyGenerale = New KBotTableLayoutPanel()
        lblTitluComutatoare = New Label()
        tlyComutatoare = New KBotTableLayoutPanel()
        lblVerbose = New Label()
        lblGrupFereastra = New Label()
        lblGrupAvansat = New Label()
        tlyPaginaForexe = New KBotTableLayoutPanel()
        lblTitluForexe = New Label()
        tlyForexe = New KBotTableLayoutPanel()
        tlyPaginaDocumente = New KBotTableLayoutPanel()
        lblTitluDocumente = New Label()
        tlyDocumente = New KBotTableLayoutPanel()
        lblAdobeMotor = New Label()
        lblExcelRibbon = New Label()
        tlyPaginaKbot = New KBotTableLayoutPanel()
        lblTitluArbore = New Label()
        tlyArbore = New KBotTableLayoutPanel()
        lblSortare = New Label()
        lblOrdine = New Label()
        lblColoaneNume = New Label()
        lblColoaneData = New Label()
        lblLatimeCod = New Label()
        lblLatimeSurse = New Label()
        tlyPaginaAvacont = New KBotTableLayoutPanel()
        lblTitluAvacont = New Label()
        chkProtectieOperatii = New CheckBox()
        CType(navPagini, ComponentModel.ISupportInitialize).BeginInit()
        tlyGenerale.SuspendLayout()
        tlyComutatoare.SuspendLayout()
        tlyPaginaForexe.SuspendLayout()
        tlyForexe.SuspendLayout()
        tlyPaginaDocumente.SuspendLayout()
        tlyDocumente.SuspendLayout()
        tlyPaginaKbot.SuspendLayout()
        tlyArbore.SuspendLayout()
        tlyPaginaAvacont.SuspendLayout()
        SuspendLayout()
        '
        ' cboVerbose
        '
        cboVerbose.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboVerbose.Location = New Point(404, 0)
        cboVerbose.Margin = New Padding(4, 0, 4, 10)
        cboVerbose.Name = "cboVerbose"
        cboVerbose.Size = New Size(496, 37)
        cboVerbose.TabIndex = 7
        tips.SetToolTipHeader(cboVerbose, "Cât scrie consola FOREXE")
        tips.SetToolTipText(cboVerbose, "«Implicit» = pornit pe Debug, oprit pe Release (felia 0071)." & vbLf & "Pornit arată pașii, așteptările, andocarea și stivele; oprit arată doar <Log> și erorile." & vbLf & "Fișierul-jurnal primește oricum tot.")
        '
        ' chkShowBrowser
        '
        chkShowBrowser.AutoSize = True
        tlyForexe.SetColumnSpan(chkShowBrowser, 2)
        chkShowBrowser.Location = New Point(4, 83)
        chkShowBrowser.Margin = New Padding(4, 0, 4, 10)
        chkShowBrowser.Name = "chkShowBrowser"
        chkShowBrowser.Size = New Size(359, 26)
        chkShowBrowser.TabIndex = 8
        chkShowBrowser.Text = "Butonul «Arată browserul» în banda FOREXE"
        tips.SetToolTipHeader(chkShowBrowser, "Butonul de browser")
        tips.SetToolTipText(chkShowBrowser, "Debifat, operatorul nu mai poate deschide vizualizatorul browserului FOREXE." & vbLf & "Robotul rulează la fel; doar butonul dispare.")
        chkShowBrowser.UseVisualStyleBackColor = True
        '
        ' chkReceptii
        '
        chkReceptii.AutoSize = True
        tlyForexe.SetColumnSpan(chkReceptii, 2)
        chkReceptii.Location = New Point(4, 119)
        chkReceptii.Margin = New Padding(4, 0, 4, 10)
        chkReceptii.Name = "chkReceptii"
        chkReceptii.Size = New Size(462, 26)
        chkReceptii.TabIndex = 9
        chkReceptii.Text = "Selectorul de recepții se deschide cu toate recepțiile bifate"
        tips.SetToolTipHeader(chkReceptii, "Recepțiile de descărcat")
        tips.SetToolTipText(chkReceptii, "Bifat: apăsarea obișnuită aduce tot; debifat: nimic până nu alegi." & vbLf & "Cerut configurabil de operator la 10.09.2026.")
        chkReceptii.UseVisualStyleBackColor = True
        '
        ' chkKeZi
        '
        chkKeZi.AutoSize = True
        tlyForexe.SetColumnSpan(chkKeZi, 2)
        chkKeZi.Location = New Point(4, 155)
        chkKeZi.Margin = New Padding(4, 0, 4, 10)
        chkKeZi.Name = "chkKeZi"
        chkKeZi.Size = New Size(462, 26)
        chkKeZi.TabIndex = 13
        chkKeZi.Text = "La o factură primită, nu permite a doua recepție nouă în aceeași zi"
        tips.SetToolTipHeader(chkKeZi, "O recepție pe zi")
        tips.SetToolTipText(chkKeZi, "Bifat: dacă angajamentul are deja o recepție la data aleasă, «Recepție nouă» nu merge; se modifică recepția existentă." & vbLf & "Debifat: se poate face și a doua recepție în aceeași zi.")
        chkKeZi.UseVisualStyleBackColor = True
        '
        ' chkProtectiePlati
        '
        chkProtectiePlati.AutoSize = True
        tlyForexe.SetColumnSpan(chkProtectiePlati, 2)
        chkProtectiePlati.Location = New Point(4, 191)
        chkProtectiePlati.Margin = New Padding(4, 0, 4, 10)
        chkProtectiePlati.Name = "chkProtectiePlati"
        chkProtectiePlati.Size = New Size(462, 26)
        chkProtectiePlati.TabIndex = 60
        chkProtectiePlati.Text = "Protectie contari Plati/Receptii"
        tips.SetToolTipHeader(chkProtectiePlati, "Plată fără recepție")
        tips.SetToolTipText(chkProtectiePlati, "Bifat: în «Contări», o plată pentru o factură care nu are o recepție activă asociată nu se poate salva (evidențierea se poate salva oricum)." & vbLf & "Debifat: lipsa recepției doar avertizează, iar plata se poate salva.")
        chkProtectiePlati.UseVisualStyleBackColor = True
        '
        ' chkRibbonCompact
        '
        chkRibbonCompact.AutoSize = True
        tlyComutatoare.SetColumnSpan(chkRibbonCompact, 2)
        chkRibbonCompact.Location = New Point(4, 83)
        chkRibbonCompact.Margin = New Padding(4, 0, 4, 10)
        chkRibbonCompact.Name = "chkRibbonCompact"
        chkRibbonCompact.Size = New Size(462, 26)
        chkRibbonCompact.TabIndex = 14
        chkRibbonCompact.Text = "Panglica din fereastra principală e compactă (iconițe și text mai mici)"
        tips.SetToolTipHeader(chkRibbonCompact, "Panglica compactă")
        tips.SetToolTipText(chkRibbonCompact, "Bifat: butoanele panglicii au iconițe și text mai mici, iar panglica ocupă mai puțin din ecran. Se potrivește pe rezoluții mici." & vbLf & "Debifat: panglica are mărimea obișnuită." & vbLf & "Se aplică imediat.")
        chkRibbonCompact.UseVisualStyleBackColor = True
        '
        ' Navigation history shortcuts (0097-09)
        '
        chkHistoryCaption.AutoSize = True
        tlyComutatoare.SetColumnSpan(chkHistoryCaption, 2)
        chkHistoryCaption.Margin = New Padding(4, 0, 4, 10)
        chkHistoryCaption.Name = "chkHistoryCaption"
        chkHistoryCaption.TabIndex = 16
        chkHistoryCaption.Text = "Arată istoricul în CAPBAR"
        tips.SetToolTipHeader(chkHistoryCaption, "Istoric în bara de titlu")
        tips.SetToolTipText(chkHistoryCaption, "Arată istoricul navigării primul din stânga în grupul butoanelor barei de titlu. Implicit debifat. Se aplică imediat și se păstrează la repornire.")
        chkHistoryCaption.UseVisualStyleBackColor = True
        chkHistoryRibbon.AutoSize = True
        tlyComutatoare.SetColumnSpan(chkHistoryRibbon, 2)
        chkHistoryRibbon.Margin = New Padding(4, 0, 4, 10)
        chkHistoryRibbon.Name = "chkHistoryRibbon"
        chkHistoryRibbon.TabIndex = 17
        chkHistoryRibbon.Text = "Arată istoricul în ribbon"
        tips.SetToolTipHeader(chkHistoryRibbon, "Istoric în ribbon")
        tips.SetToolTipText(chkHistoryRibbon, "Arată butonul «Istoric» înainte de «Închide», indiferent de vederea aleasă. Implicit bifat. Se aplică imediat și se păstrează la repornire.")
        chkHistoryRibbon.UseVisualStyleBackColor = True
        '
        ' chkSidebarInSpate
        '
        chkSidebarInSpate.AutoSize = True
        tlyComutatoare.SetColumnSpan(chkSidebarInSpate, 2)
        chkSidebarInSpate.Location = New Point(4, 119)
        chkSidebarInSpate.Margin = New Padding(4, 0, 4, 10)
        chkSidebarInSpate.Name = "chkSidebarInSpate"
        chkSidebarInSpate.Size = New Size(462, 26)
        chkSidebarInSpate.TabIndex = 15
        chkSidebarInSpate.Text = "Meniul lateral stă în spatele machetelor"
        tips.SetToolTipHeader(chkSidebarInSpate, "Meniul lateral")
        tips.SetToolTipText(chkSidebarInSpate, "Bifat: meniul lateral (machete deschise, acțiuni recente, informații, erori) se vede doar când nu e nicio machetă pe ecran (pagina «Acasă»); cât o machetă e deschisă, el stă în spatele ei și macheta ocupă toată lățimea ferestrei. Excepție: lângă «Modificare operații» meniul rămâne mereu la vedere." & vbLf & "Debifat: meniul lateral se vede tot timpul, în stânga ferestrei." & vbLf & "Se aplică imediat.")
        chkSidebarInSpate.UseVisualStyleBackColor = True
        '
        ' chkStartMaximized
        '
        chkStartMaximized.AutoSize = True
        tlyComutatoare.SetColumnSpan(chkStartMaximized, 2)
        chkStartMaximized.Location = New Point(4, 155)
        chkStartMaximized.Margin = New Padding(4, 0, 4, 10)
        chkStartMaximized.Name = "chkStartMaximized"
        chkStartMaximized.Size = New Size(462, 26)
        chkStartMaximized.TabIndex = 2
        chkStartMaximized.Text = "Fereastra principală pornește mărită (pe tot ecranul)"
        tips.SetToolTipHeader(chkStartMaximized, "Fereastra la pornire")
        tips.SetToolTipText(chkStartMaximized, "Bifat: la pornirea K-BOT fereastra principală se deschide mărită pe tot ecranul." & vbLf & "Debifat: se deschide la mărimea ei obișnuită, în mijlocul ecranului." & vbLf & "Se aplică de la următoarea pornire.")
        chkStartMaximized.UseVisualStyleBackColor = True
        '
        ' chkTutorialInitial
        '
        chkTutorialInitial.AutoSize = True
        tlyComutatoare.SetColumnSpan(chkTutorialInitial, 2)
        chkTutorialInitial.Location = New Point(4, 191)
        chkTutorialInitial.Margin = New Padding(4, 0, 4, 10)
        chkTutorialInitial.Name = "chkTutorialInitial"
        chkTutorialInitial.Size = New Size(462, 26)
        chkTutorialInitial.TabIndex = 13
        chkTutorialInitial.Text = "Arată tutorialul de început la pornirea K-BOT"
        tips.SetToolTipHeader(chkTutorialInitial, "Tutorialul de început")
        tips.SetToolTipText(chkTutorialInitial, "Bifat: la pornire K-BOT îți arată, pe scurt, panglica de sus: filele, tokenul ANAF, lista angajamentelor și butoanele din dreapta." & vbLf & "Îl poți opri oricând din bula lui." & vbLf & "Se debifează singur după ce l-ai văzut până la capăt sau ai bifat «Nu mai arăta tutorialul de început» pe bula lui.")
        chkTutorialInitial.UseVisualStyleBackColor = True
        '
        ' chkAvertismentAdobe
        '
        chkAvertismentAdobe.AutoSize = True
        tlyComutatoare.SetColumnSpan(chkAvertismentAdobe, 2)
        chkAvertismentAdobe.Location = New Point(4, 263)
        chkAvertismentAdobe.Margin = New Padding(4, 0, 4, 10)
        chkAvertismentAdobe.Name = "chkAvertismentAdobe"
        chkAvertismentAdobe.Size = New Size(462, 26)
        chkAvertismentAdobe.TabIndex = 14
        chkAvertismentAdobe.Text = "Avertizează dacă Adobe e mai vechi de 2025"
        tips.SetToolTipHeader(chkAvertismentAdobe, "Avertisment Adobe")
        tips.SetToolTipText(chkAvertismentAdobe, "Bifat: la pornire, K-BOT te avertizează dacă Adobe de pe acest calculator" & vbLf & "este mai vechi de versiunea 2025 (recomandat: Adobe Acrobat Reader gratuit)." & vbLf & "Se debifează singur dacă ai ales «Da» la «Nu mai primești acest avertisment».")
        chkAvertismentAdobe.UseVisualStyleBackColor = True
        '
        ' chkAvansate
        '
        chkAvansate.AutoSize = True
        tlyComutatoare.SetColumnSpan(chkAvansate, 2)
        chkAvansate.Location = New Point(4, 227)
        chkAvansate.Margin = New Padding(4, 0, 4, 10)
        chkAvansate.Name = "chkAvansate"
        chkAvansate.Size = New Size(260, 26)
        chkAvansate.TabIndex = 11
        chkAvansate.Text = "Activează opțiuni avansate"
        tips.SetToolTipHeader(chkAvansate, "Opțiuni avansate")
        tips.SetToolTipText(chkAvansate, "Bifat: apar paginile «Documente» (aici), «Pagina FOREXE», «Temă» și «Căi fișiere»." & vbLf & "Bifarea cere parola; debifarea nu.")
        chkAvansate.UseVisualStyleBackColor = True
        '
        ' lblGrupFereastra
        '
        lblGrupFereastra.AutoSize = True
        tlyComutatoare.SetColumnSpan(lblGrupFereastra, 2)
        lblGrupFereastra.Font = New Font("Segoe UI Semibold", 10.5F)
        lblGrupFereastra.Location = New Point(4, 0)
        lblGrupFereastra.Margin = New Padding(4, 12, 4, 8)
        lblGrupFereastra.Name = "lblGrupFereastra"
        lblGrupFereastra.Size = New Size(200, 28)
        lblGrupFereastra.TabIndex = 1
        lblGrupFereastra.Text = "Fereastra principală"
        '
        ' lblGrupAvansat
        '
        lblGrupAvansat.AutoSize = True
        tlyComutatoare.SetColumnSpan(lblGrupAvansat, 2)
        lblGrupAvansat.Font = New Font("Segoe UI Semibold", 10.5F)
        lblGrupAvansat.Location = New Point(4, 0)
        lblGrupAvansat.Margin = New Padding(4, 12, 4, 8)
        lblGrupAvansat.Name = "lblGrupAvansat"
        lblGrupAvansat.Size = New Size(200, 28)
        lblGrupAvansat.TabIndex = 10
        lblGrupAvansat.Text = "Avansat"
        '
        ' cboAdobeMotor
        '
        cboAdobeMotor.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboAdobeMotor.Location = New Point(404, 0)
        cboAdobeMotor.Margin = New Padding(4, 0, 4, 10)
        cboAdobeMotor.Name = "cboAdobeMotor"
        cboAdobeMotor.Size = New Size(496, 37)
        cboAdobeMotor.TabIndex = 1
        tips.SetToolTipHeader(cboAdobeMotor, "Motorul de previzualizare PDF")
        tips.SetToolTipText(cboAdobeMotor, "«Fereastră găzduită» = fereastra Adobe mutată în panoul K-BOT (singura rulată în aplicație)." & vbLf & "«ActiveX» = controlul AcroPDF, în proces, cu barele ascunse prin modul citire (Ctrl+H).")
        '
        ' btnAdobeGazduire
        '
        btnAdobeGazduire.AutoSize = True
        btnAdobeGazduire.Dock = DockStyle.Left
        btnAdobeGazduire.FlatStyle = FlatStyle.Flat
        btnAdobeGazduire.Location = New Point(404, 47)
        btnAdobeGazduire.Margin = New Padding(4, 0, 4, 10)
        btnAdobeGazduire.Name = "btnAdobeGazduire"
        btnAdobeGazduire.Padding = New Padding(12, 4, 12, 4)
        btnAdobeGazduire.Size = New Size(320, 45)
        btnAdobeGazduire.TabIndex = 2
        btnAdobeGazduire.Text = "Opțiuni fereastră găzduită…"
        tips.SetToolTipHeader(btnAdobeGazduire, "Fereastra găzduită Adobe")
        tips.SetToolTipText(btnAdobeGazduire, "Comutatorul /n și eliberarea ferestrei." & vbLf & "Se deschide singur când alegi «Fereastră găzduită»; de aici le poți revedea oricând.")
        btnAdobeGazduire.UseVisualStyleBackColor = True
        '
        ' chkAdobeClasic
        '
        chkAdobeClasic.AutoSize = True
        chkAdobeClasic.Location = New Point(404, 102)
        chkAdobeClasic.Margin = New Padding(4, 0, 4, 10)
        chkAdobeClasic.Name = "chkAdobeClasic"
        chkAdobeClasic.Size = New Size(462, 26)
        chkAdobeClasic.TabIndex = 3
        chkAdobeClasic.Text = "Adobe pornește în interfața clasică"
        tips.SetToolTipHeader(chkAdobeClasic, "Interfața clasică Adobe")
        tips.SetToolTipText(chkAdobeClasic, "Bifat: la deschiderea unui PDF, K-BOT pune Adobe pe interfața clasică (bara din dreapta, meniurile vechi)." & vbLf & "Valoarea ta din Adobe se pune la loc când închizi K-BOT, deci Adobe-ul tău obișnuit nu se schimbă." & vbLf & "Se aplică de la următorul document deschis; un Adobe deja pornit rămâne cum era.")
        chkAdobeClasic.UseVisualStyleBackColor = True
        '
        ' chkAdobeHover
        '
        chkAdobeHover.AutoSize = True
        chkAdobeHover.Location = New Point(404, 138)
        chkAdobeHover.Margin = New Padding(4, 0, 4, 10)
        chkAdobeHover.Name = "chkAdobeHover"
        chkAdobeHover.Size = New Size(462, 26)
        chkAdobeHover.TabIndex = 4
        chkAdobeHover.Text = "Adobe — chenar colorat când treci cu mouse-ul peste câmpuri"
        tips.SetToolTipHeader(chkAdobeHover, "Chenar la trecerea mouse-ului")
        tips.SetToolTipText(chkAdobeHover, "Este bifa «Show border hover color for fields» din preferințele Adobe (Forms)." & vbLf & "Se citește și se scrie direct în Adobe, deci vezi mereu ce are Adobe acum." & vbLf & "Se aplică de la următorul Adobe pornit; un Adobe deja deschis rămâne cum era.")
        chkAdobeHover.UseVisualStyleBackColor = True
        '
        ' chkAdobeSemnareModerna
        '
        chkAdobeSemnareModerna.AutoSize = True
        chkAdobeSemnareModerna.Location = New Point(404, 174)
        chkAdobeSemnareModerna.Margin = New Padding(4, 0, 4, 10)
        chkAdobeSemnareModerna.Name = "chkAdobeSemnareModerna"
        chkAdobeSemnareModerna.Size = New Size(462, 26)
        chkAdobeSemnareModerna.TabIndex = 5
        chkAdobeSemnareModerna.Text = "Adobe — interfața modernă pentru semnare și ID digital"
        tips.SetToolTipHeader(chkAdobeSemnareModerna, "Interfața modernă pentru semnare")
        tips.SetToolTipText(chkAdobeSemnareModerna, "Este bifa «Use modern user interface for signing and Digital ID configuration» din preferințele Adobe (Signatures)." & vbLf & "Se citește și se scrie direct în Adobe, deci vezi mereu ce are Adobe acum." & vbLf & "Se aplică de la următorul Adobe pornit; un Adobe deja deschis rămâne cum era.")
        chkAdobeSemnareModerna.UseVisualStyleBackColor = True
        '
        ' chkAcroTrace
        '
        chkAcroTrace.AutoSize = True
        chkAcroTrace.Location = New Point(404, 210)
        chkAcroTrace.Margin = New Padding(4, 0, 4, 10)
        chkAcroTrace.Name = "chkAcroTrace"
        chkAcroTrace.Size = New Size(462, 26)
        chkAcroTrace.TabIndex = 6
        chkAcroTrace.Text = "ActiveX — jurnal de diagnostic detaliat (activex_check.log)"
        tips.SetToolTipHeader(chkAcroTrace, "Jurnal de diagnostic ActiveX")
        tips.SetToolTipText(chkAcroTrace, "Bifat: vizualizatorul ActiveX scrie în Logs\activex_check.log tot ce vede și tot ce face (evenimente de fereastră, structura ferestrelor)." & vbLf & "Înregistrează de la deschiderea fiecărui document, cât timp bifa e pornită." & vbLf & "Nu se salvează: la fiecare pornire a aplicației este oprit.")
        chkAcroTrace.UseVisualStyleBackColor = True
        '
        ' chkAcroNou
        '
        chkAcroNou.AutoSize = True
        chkAcroNou.Location = New Point(404, 246)
        chkAcroNou.Margin = New Padding(4, 0, 4, 10)
        chkAcroNou.Name = "chkAcroNou"
        chkAcroNou.Size = New Size(462, 26)
        chkAcroNou.TabIndex = 7
        chkAcroNou.Text = "ActiveX — control Adobe nou la fiecare document"
        tips.SetToolTipHeader(chkAcroNou, "Control Adobe nou la fiecare document")
        tips.SetToolTipText(chkAcroNou, "Bifat: la alegerea altei revizii (DDF și ORD) controlul Adobe se închide și se distruge, iar documentul nou se deschide într-un control nou." & vbLf & "Debifat: documentul nou se încarcă în același control." & vbLf & "Doar pentru motoarele ActiveX.")
        chkAcroNou.UseVisualStyleBackColor = True
        '
        ' chkAcroLatime -- ActiveX only: Ctrl+2 (page width) after Read Mode
        '
        chkAcroLatime.AutoSize = True
        chkAcroLatime.Location = New Point(404, 282)
        chkAcroLatime.Margin = New Padding(4, 0, 4, 10)
        chkAcroLatime.Name = "chkAcroLatime"
        chkAcroLatime.Size = New Size(462, 26)
        chkAcroLatime.TabIndex = 11
        chkAcroLatime.Text = "ActiveX — pagina pe toată lățimea la deschidere"
        tips.SetToolTipHeader(chkAcroLatime, "Pagina pe toată lățimea")
        tips.SetToolTipText(chkAcroLatime, "Bifat: după ce documentul se deschide, K-BOT îl potrivește pe toată lățimea ferestrei (ca Ctrl+2 în Adobe)." & vbLf & "Debifat: documentul rămâne la mărimea aleasă de Adobe." & vbLf & "Doar pentru motorul ActiveX. Se aplică de la următorul document deschis.")
        chkAcroLatime.UseVisualStyleBackColor = True
        '
        ' btnMesajeAdobe
        '
        btnMesajeAdobe.AutoSize = True
        btnMesajeAdobe.Dock = DockStyle.Left
        btnMesajeAdobe.FlatStyle = FlatStyle.Flat
        btnMesajeAdobe.Location = New Point(404, 354)
        btnMesajeAdobe.Margin = New Padding(4, 0, 4, 10)
        btnMesajeAdobe.Name = "btnMesajeAdobe"
        btnMesajeAdobe.Padding = New Padding(12, 4, 12, 4)
        btnMesajeAdobe.Size = New Size(320, 45)
        btnMesajeAdobe.TabIndex = 8
        btnMesajeAdobe.Text = "Mesaje de script Adobe…"
        tips.SetToolTipHeader(btnMesajeAdobe, "Mesaje de script Adobe")
        tips.SetToolTipText(btnMesajeAdobe, "Lista mesajelor «Warning: JavaScript Window» pe care K-BOT le închide singur (expresii regulate)." & vbLf & "Un mesaj care nu se potrivește cu lista rămâne pe ecran, pentru tine." & vbLf & "Se arată doar pentru motorul ActiveX.")
        btnMesajeAdobe.UseVisualStyleBackColor = True
        '
        ' p_btnCfpStamp
        '
        p_btnCfpStamp.AutoSize = True
        p_btnCfpStamp.Dock = DockStyle.Left
        p_btnCfpStamp.FlatStyle = FlatStyle.Flat
        p_btnCfpStamp.Location = New Point(404, 409)
        p_btnCfpStamp.Margin = New Padding(4, 0, 4, 10)
        p_btnCfpStamp.Name = "p_btnCfpStamp"
        p_btnCfpStamp.Padding = New Padding(12, 4, 12, 4)
        p_btnCfpStamp.Size = New Size(320, 45)
        p_btnCfpStamp.TabIndex = 9
        p_btnCfpStamp.Text = "Configurează ștampila CFP…"
        tips.SetToolTipHeader(p_btnCfpStamp, "Ștampilă CFP")
        tips.SetToolTipText(p_btnCfpStamp, "Generează grafică vectorială și configurează aspectul de semnare CFP în Adobe.")
        p_btnCfpStamp.UseVisualStyleBackColor = True
        '
        ' cboExcelRibbon
        '
        cboExcelRibbon.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboExcelRibbon.Location = New Point(404, 409)
        cboExcelRibbon.Margin = New Padding(4, 0, 4, 10)
        cboExcelRibbon.Name = "cboExcelRibbon"
        cboExcelRibbon.Size = New Size(496, 37)
        cboExcelRibbon.TabIndex = 10
        tips.SetToolTipHeader(cboExcelRibbon, "Panglica Excel în previzualizare")
        tips.SetToolTipText(cboExcelRibbon, "Macro: Excel își ascunde singur panglica (poate fi refuzat de o politică)." & vbLf & "Fereastră: se ascunde fereastra panglicii, ca la Word — nu poate fi refuzat." & vbLf & "Word are o singură metodă și nu se configurează.")
        '
        ' cboSortare
        '
        cboSortare.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tlyArbore.SetColumnSpan(cboSortare, 2)
        cboSortare.Location = New Point(404, 0)
        cboSortare.Margin = New Padding(4, 0, 4, 10)
        cboSortare.Name = "cboSortare"
        cboSortare.Size = New Size(496, 37)
        cboSortare.TabIndex = 1
        tips.SetToolTipHeader(cboSortare, "Ordinea arborelui de angajamente")
        tips.SetToolTipText(cboSortare, "«După nume» = după descrierea angajamentului." & vbLf & "«După data creării» = din TOATE sursele anului (nu doar SS-ul ales); cele fără dată descărcată vin la urmă, după nume." & vbLf & "Aceeași alegere e și în meniul iconiței din antetul arborelui.")
        '
        ' cboOrdine
        '
        cboOrdine.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tlyArbore.SetColumnSpan(cboOrdine, 2)
        cboOrdine.Location = New Point(404, 47)
        cboOrdine.Margin = New Padding(4, 0, 4, 10)
        cboOrdine.Name = "cboOrdine"
        cboOrdine.Size = New Size(496, 37)
        cboOrdine.TabIndex = 2
        tips.SetToolTipHeader(cboOrdine, "Ordinea sortării")
        tips.SetToolTipText(cboOrdine, "«Crescătoare» = A…Z, respectiv de la cel mai vechi (implicit)." & vbLf & "«Descrescătoare» = Z…A, respectiv de la cel mai nou." & vbLf & "Cele fără dată descărcată rămân oricum la urmă.")
        '
        ' lblOrdine
        '
        lblOrdine.AutoSize = True
        lblOrdine.Dock = DockStyle.Fill
        lblOrdine.Location = New Point(4, 47)
        lblOrdine.Margin = New Padding(4, 0, 4, 10)
        lblOrdine.Name = "lblOrdine"
        lblOrdine.Size = New Size(392, 37)
        lblOrdine.TabIndex = 1
        lblOrdine.Text = "Ordine"
        lblOrdine.TextAlign = ContentAlignment.MiddleLeft
        '
        ' chkNumeCod
        '
        chkNumeCod.AutoSize = True
        chkNumeCod.Location = New Point(404, 47)
        chkNumeCod.Margin = New Padding(4, 0, 4, 10)
        chkNumeCod.Name = "chkNumeCod"
        chkNumeCod.Size = New Size(180, 26)
        chkNumeCod.TabIndex = 3
        chkNumeCod.Text = "CODANGAJAMENT"
        tips.SetToolTipHeader(chkNumeCod, "Coloana CODANGAJAMENT")
        tips.SetToolTipText(chkNumeCod, "Afișată cât timp arborele e sortat după nume." & vbLf & "Implicit: afișată.")
        chkNumeCod.UseVisualStyleBackColor = True
        '
        ' chkNumeSurse
        '
        chkNumeSurse.AutoSize = True
        chkNumeSurse.Location = New Point(684, 47)
        chkNumeSurse.Margin = New Padding(4, 0, 4, 10)
        chkNumeSurse.Name = "chkNumeSurse"
        chkNumeSurse.Size = New Size(90, 26)
        chkNumeSurse.TabIndex = 4
        chkNumeSurse.Text = "SURSE"
        tips.SetToolTipHeader(chkNumeSurse, "Coloana SURSE")
        tips.SetToolTipText(chkNumeSurse, "Afișată cât timp arborele e sortat după nume." & vbLf & "Implicit: ascunsă.")
        chkNumeSurse.UseVisualStyleBackColor = True
        '
        ' chkDataCod
        '
        chkDataCod.AutoSize = True
        chkDataCod.Location = New Point(404, 83)
        chkDataCod.Margin = New Padding(4, 0, 4, 10)
        chkDataCod.Name = "chkDataCod"
        chkDataCod.Size = New Size(180, 26)
        chkDataCod.TabIndex = 6
        chkDataCod.Text = "CODANGAJAMENT"
        tips.SetToolTipHeader(chkDataCod, "Coloana CODANGAJAMENT")
        tips.SetToolTipText(chkDataCod, "Afișată cât timp arborele e sortat după data creării." & vbLf & "Implicit: ascunsă.")
        chkDataCod.UseVisualStyleBackColor = True
        '
        ' chkDataSurse
        '
        chkDataSurse.AutoSize = True
        chkDataSurse.Location = New Point(684, 83)
        chkDataSurse.Margin = New Padding(4, 0, 4, 10)
        chkDataSurse.Name = "chkDataSurse"
        chkDataSurse.Size = New Size(90, 26)
        chkDataSurse.TabIndex = 7
        chkDataSurse.Text = "SURSE"
        tips.SetToolTipHeader(chkDataSurse, "Coloana SURSE")
        tips.SetToolTipText(chkDataSurse, "Afișată cât timp arborele e sortat după data creării." & vbLf & "Implicit: afișată.")
        chkDataSurse.UseVisualStyleBackColor = True
        '
        ' navPagini
        '
        navPagini.Dock = DockStyle.Top
        navPagini.ItemCornerRadius = 8
        navPagini.ItemPadding = New Padding(6)
        KBotNavItem1.Image = My.Resources.Resources.settings__1_
        KBotNavItem1.Key = "generale"
        KBotNavItem1.Text = "Generale"
        KBotNavItem2.Image = My.Resources.Resources.Fatcow_Farm_Fresh_Pdf_exports_24
        KBotNavItem2.Key = "documente"
        KBotNavItem2.Text = "Documente"
        KBotNavItem3.Image = My.Resources.Resources.kbot_64
        KBotNavItem3.Key = "kbot"
        KBotNavItem3.Text = "KBOT"
        navPagini.Items.Add(KBotNavItem1)
        navPagini.Items.Add(KBotNavItem2)
        KBotNavItem4.Image = My.Resources.Resources.cells
        KBotNavItem4.Key = "avacont"
        KBotNavItem4.Text = "AVACONT"
        navPagini.Items.Add(KBotNavItem3)
        navPagini.Items.Add(KBotNavItem4)
        KBotNavItem6.Image = My.Resources.Resources.butonforexebug2022
        KBotNavItem6.Key = "forexe"
        KBotNavItem6.Text = "FOREXE"
        navPagini.Items.Add(KBotNavItem6)
        KBotNavItem5.Image = My.Resources.Resources.Sekkyumu_Developpers_Web_Browser_32
        KBotNavItem5.Key = "finantare"
        KBotNavItem5.Text = "Finantare.Org"
        navPagini.Items.Add(KBotNavItem5)
        navPagini.Location = New Point(0, 0)
        navPagini.Margin = New Padding(0)
        navPagini.Name = "navPagini"
        navPagini.Orientation = KBotNavOrientation.Horizontal
        navPagini.SelectedKey = Nothing
        navPagini.Size = New Size(960, 60)
        navPagini.TabIndex = 0
        '
        ' tlyGenerale
        '
        tlyGenerale.AutoScroll = True
        tlyGenerale.ColumnCount = 1
        tlyGenerale.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyGenerale.Controls.Add(lblTitluComutatoare, 0, 0)
        tlyGenerale.Controls.Add(tlyComutatoare, 0, 1)
        tlyGenerale.Dock = DockStyle.Fill
        tlyGenerale.Location = New Point(0, 60)
        tlyGenerale.Margin = New Padding(0)
        tlyGenerale.Name = "tlyGenerale"
        tlyGenerale.Padding = New Padding(24, 18, 24, 18)
        tlyGenerale.RowCount = 3
        tlyGenerale.RowStyles.Add(New RowStyle())
        tlyGenerale.RowStyles.Add(New RowStyle())
        tlyGenerale.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        tlyGenerale.Size = New Size(960, 397)
        tlyGenerale.TabIndex = 1
        '
        ' lblTitluComutatoare
        '
        lblTitluComutatoare.AutoSize = True
        lblTitluComutatoare.Font = New Font("Segoe UI Semibold", 12F)
        lblTitluComutatoare.Location = New Point(28, 18)
        lblTitluComutatoare.Margin = New Padding(4, 0, 4, 8)
        lblTitluComutatoare.Name = "lblTitluComutatoare"
        lblTitluComutatoare.Size = New Size(158, 32)
        lblTitluComutatoare.TabIndex = 0
        lblTitluComutatoare.Text = "Comutatoare"
        '
        ' tlyComutatoare
        '
        tlyComutatoare.AutoFitToTheme = False
        tlyComutatoare.AutoSize = True
        tlyComutatoare.ColumnCount = 2
        tlyComutatoare.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 400F))
        tlyComutatoare.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyComutatoare.Controls.Add(lblGrupFereastra, 0, 0)
        tlyComutatoare.Controls.Add(chkStartMaximized, 0, 1)
        tlyComutatoare.Controls.Add(chkTutorialInitial, 0, 2)
        tlyComutatoare.Controls.Add(chkAvertismentAdobe, 0, 3)
        tlyComutatoare.Controls.Add(chkRibbonCompact, 0, 4)
        tlyComutatoare.Controls.Add(chkSidebarInSpate, 0, 5)
        tlyComutatoare.Controls.Add(chkHistoryCaption, 0, 6)
        tlyComutatoare.Controls.Add(chkHistoryRibbon, 0, 7)
        tlyComutatoare.Controls.Add(lblGrupAvansat, 0, 8)
        tlyComutatoare.Controls.Add(chkAvansate, 0, 9)
        tlyComutatoare.Dock = DockStyle.Top
        tlyComutatoare.Location = New Point(28, 58)
        tlyComutatoare.Margin = New Padding(4, 0, 4, 24)
        tlyComutatoare.Name = "tlyComutatoare"
        tlyComutatoare.RowCount = 11
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.RowStyles.Add(New RowStyle())
        tlyComutatoare.Size = New Size(904, 748)
        tlyComutatoare.TabIndex = 1
        '
        ' lblVerbose
        '
        lblVerbose.AutoSize = True
        lblVerbose.Dock = DockStyle.Fill
        lblVerbose.Location = New Point(4, 0)
        lblVerbose.Margin = New Padding(4, 0, 4, 10)
        lblVerbose.Name = "lblVerbose"
        lblVerbose.Size = New Size(392, 37)
        lblVerbose.TabIndex = 6
        lblVerbose.Text = "Consola FOREXE detaliată (VerboseLogging)"
        lblVerbose.TextAlign = ContentAlignment.MiddleLeft
        '
        ' tlyPaginaForexe
        '
        tlyPaginaForexe.AutoScroll = True
        tlyPaginaForexe.ColumnCount = 1
        tlyPaginaForexe.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyPaginaForexe.Controls.Add(lblTitluForexe, 0, 0)
        tlyPaginaForexe.Controls.Add(tlyForexe, 0, 1)
        tlyPaginaForexe.Dock = DockStyle.Fill
        tlyPaginaForexe.Location = New Point(0, 60)
        tlyPaginaForexe.Margin = New Padding(0)
        tlyPaginaForexe.Name = "tlyPaginaForexe"
        tlyPaginaForexe.Padding = New Padding(24, 18, 24, 18)
        tlyPaginaForexe.RowCount = 3
        tlyPaginaForexe.RowStyles.Add(New RowStyle())
        tlyPaginaForexe.RowStyles.Add(New RowStyle())
        tlyPaginaForexe.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        tlyPaginaForexe.Size = New Size(960, 397)
        tlyPaginaForexe.TabIndex = 6
        tlyPaginaForexe.Visible = False
        '
        ' lblTitluForexe
        '
        lblTitluForexe.AutoSize = True
        lblTitluForexe.Font = New Font("Segoe UI Semibold", 12F)
        lblTitluForexe.Location = New Point(28, 18)
        lblTitluForexe.Margin = New Padding(4, 0, 4, 8)
        lblTitluForexe.Name = "lblTitluForexe"
        lblTitluForexe.Size = New Size(97, 32)
        lblTitluForexe.TabIndex = 0
        lblTitluForexe.Text = "FOREXE"
        '
        ' tlyForexe
        '
        tlyForexe.AutoFitToTheme = False
        tlyForexe.AutoSize = True
        tlyForexe.ColumnCount = 2
        tlyForexe.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 400F))
        tlyForexe.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyForexe.Controls.Add(lblVerbose, 0, 0)
        tlyForexe.Controls.Add(cboVerbose, 1, 0)
        tlyForexe.Controls.Add(chkShowBrowser, 0, 1)
        tlyForexe.Controls.Add(chkReceptii, 0, 2)
        tlyForexe.Controls.Add(chkKeZi, 0, 3)
        tlyForexe.Controls.Add(chkProtectiePlati, 0, 4)
        tlyForexe.Dock = DockStyle.Top
        tlyForexe.Location = New Point(28, 58)
        tlyForexe.Margin = New Padding(4, 0, 4, 24)
        tlyForexe.Name = "tlyForexe"
        tlyForexe.RowCount = 5
        tlyForexe.RowStyles.Add(New RowStyle())
        tlyForexe.RowStyles.Add(New RowStyle())
        tlyForexe.RowStyles.Add(New RowStyle())
        tlyForexe.RowStyles.Add(New RowStyle())
        tlyForexe.RowStyles.Add(New RowStyle())
        tlyForexe.Size = New Size(904, 191)
        tlyForexe.TabIndex = 1
        '
        ' tlyPaginaDocumente
        '
        tlyPaginaDocumente.AutoScroll = True
        tlyPaginaDocumente.ColumnCount = 1
        tlyPaginaDocumente.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyPaginaDocumente.Controls.Add(lblTitluDocumente, 0, 0)
        tlyPaginaDocumente.Controls.Add(tlyDocumente, 0, 1)
        tlyPaginaDocumente.Dock = DockStyle.Fill
        tlyPaginaDocumente.Location = New Point(0, 60)
        tlyPaginaDocumente.Margin = New Padding(0)
        tlyPaginaDocumente.Name = "tlyPaginaDocumente"
        tlyPaginaDocumente.Padding = New Padding(24, 18, 24, 18)
        tlyPaginaDocumente.RowCount = 3
        tlyPaginaDocumente.RowStyles.Add(New RowStyle())
        tlyPaginaDocumente.RowStyles.Add(New RowStyle())
        tlyPaginaDocumente.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        tlyPaginaDocumente.Size = New Size(960, 397)
        tlyPaginaDocumente.TabIndex = 2
        tlyPaginaDocumente.Visible = False
        '
        ' lblTitluDocumente
        '
        lblTitluDocumente.AutoSize = True
        lblTitluDocumente.Font = New Font("Segoe UI Semibold", 12F)
        lblTitluDocumente.Location = New Point(28, 18)
        lblTitluDocumente.Margin = New Padding(4, 0, 4, 8)
        lblTitluDocumente.Name = "lblTitluDocumente"
        lblTitluDocumente.Size = New Size(343, 32)
        lblTitluDocumente.TabIndex = 0
        lblTitluDocumente.Text = "Documente (PDF, Word, Excel)"
        '
        ' tlyDocumente
        '
        tlyDocumente.AutoFitToTheme = False
        tlyDocumente.AutoSize = True
        tlyDocumente.ColumnCount = 2
        tlyDocumente.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 400F))
        tlyDocumente.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyDocumente.Controls.Add(lblAdobeMotor, 0, 0)
        tlyDocumente.Controls.Add(cboAdobeMotor, 1, 0)
        tlyDocumente.Controls.Add(btnAdobeGazduire, 1, 1)
        tlyDocumente.Controls.Add(chkAdobeClasic, 1, 2)
        tlyDocumente.Controls.Add(chkAdobeHover, 1, 3)
        tlyDocumente.Controls.Add(chkAdobeSemnareModerna, 1, 4)
        tlyDocumente.Controls.Add(chkAcroTrace, 1, 5)
        tlyDocumente.Controls.Add(chkAcroNou, 1, 6)
        tlyDocumente.Controls.Add(chkAcroLatime, 1, 7)
        tlyDocumente.Controls.Add(btnMesajeAdobe, 1, 8)
        tlyDocumente.Controls.Add(p_btnCfpStamp, 1, 9)
        tlyDocumente.Controls.Add(lblExcelRibbon, 0, 10)
        tlyDocumente.Controls.Add(cboExcelRibbon, 1, 10)
        tlyDocumente.Dock = DockStyle.Top
        tlyDocumente.Location = New Point(28, 58)
        tlyDocumente.Margin = New Padding(4, 0, 4, 24)
        tlyDocumente.Name = "tlyDocumente"
        tlyDocumente.RowCount = 11
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.RowStyles.Add(New RowStyle())
        tlyDocumente.Size = New Size(904, 439)
        tlyDocumente.TabIndex = 1
        '
        ' lblAdobeMotor
        '
        lblAdobeMotor.AutoSize = True
        lblAdobeMotor.Dock = DockStyle.Fill
        lblAdobeMotor.Location = New Point(4, 0)
        lblAdobeMotor.Margin = New Padding(4, 0, 4, 10)
        lblAdobeMotor.Name = "lblAdobeMotor"
        lblAdobeMotor.Size = New Size(392, 37)
        lblAdobeMotor.TabIndex = 0
        lblAdobeMotor.Text = "PDF — motor de previzualizare"
        lblAdobeMotor.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblExcelRibbon
        '
        lblExcelRibbon.AutoSize = True
        lblExcelRibbon.Dock = DockStyle.Fill
        lblExcelRibbon.Location = New Point(4, 409)
        lblExcelRibbon.Margin = New Padding(4, 0, 4, 10)
        lblExcelRibbon.Name = "lblExcelRibbon"
        lblExcelRibbon.Size = New Size(392, 37)
        lblExcelRibbon.TabIndex = 9
        lblExcelRibbon.Text = "Excel — cum se ascunde panglica"
        lblExcelRibbon.TextAlign = ContentAlignment.MiddleLeft
        '
        ' tlyPaginaKbot
        '
        tlyPaginaKbot.AutoScroll = True
        tlyPaginaKbot.ColumnCount = 1
        tlyPaginaKbot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyPaginaKbot.Controls.Add(lblTitluArbore, 0, 0)
        tlyPaginaKbot.Controls.Add(tlyArbore, 0, 1)
        tlyPaginaKbot.Dock = DockStyle.Fill
        tlyPaginaKbot.Location = New Point(0, 60)
        tlyPaginaKbot.Margin = New Padding(0)
        tlyPaginaKbot.Name = "tlyPaginaKbot"
        tlyPaginaKbot.Padding = New Padding(24, 18, 24, 18)
        tlyPaginaKbot.RowCount = 3
        tlyPaginaKbot.RowStyles.Add(New RowStyle())
        tlyPaginaKbot.RowStyles.Add(New RowStyle())
        tlyPaginaKbot.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        tlyPaginaKbot.Size = New Size(960, 397)
        tlyPaginaKbot.TabIndex = 3
        tlyPaginaKbot.Visible = False
        '
        ' lblTitluArbore
        '
        lblTitluArbore.AutoSize = True
        lblTitluArbore.Font = New Font("Segoe UI Semibold", 12F)
        lblTitluArbore.Location = New Point(28, 18)
        lblTitluArbore.Margin = New Padding(4, 0, 4, 8)
        lblTitluArbore.Name = "lblTitluArbore"
        lblTitluArbore.Size = New Size(300, 32)
        lblTitluArbore.TabIndex = 0
        lblTitluArbore.Text = "Arborele de angajamente"
        '
        ' tlyArbore
        '
        tlyArbore.AutoFitToTheme = False
        tlyArbore.AutoSize = True
        tlyArbore.ColumnCount = 3
        tlyArbore.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 400F))
        tlyArbore.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 280F))
        tlyArbore.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyArbore.Controls.Add(lblSortare, 0, 0)
        tlyArbore.Controls.Add(cboSortare, 1, 0)
        tlyArbore.Controls.Add(lblOrdine, 0, 1)
        tlyArbore.Controls.Add(cboOrdine, 1, 1)
        tlyArbore.Controls.Add(lblColoaneNume, 0, 2)
        tlyArbore.Controls.Add(chkNumeCod, 1, 2)
        tlyArbore.Controls.Add(chkNumeSurse, 2, 2)
        tlyArbore.Controls.Add(lblColoaneData, 0, 3)
        tlyArbore.Controls.Add(chkDataCod, 1, 3)
        tlyArbore.Controls.Add(chkDataSurse, 2, 3)
        tlyArbore.Controls.Add(lblLatimeCod, 0, 4)
        tlyArbore.Controls.Add(txtLatimeCod, 1, 4)
        tlyArbore.Controls.Add(lblLatimeSurse, 0, 5)
        tlyArbore.Controls.Add(txtLatimeSurse, 1, 5)
        tlyArbore.Dock = DockStyle.Top
        tlyArbore.Location = New Point(28, 58)
        tlyArbore.Margin = New Padding(4, 0, 4, 24)
        tlyArbore.Name = "tlyArbore"
        tlyArbore.RowCount = 6
        tlyArbore.RowStyles.Add(New RowStyle())
        tlyArbore.RowStyles.Add(New RowStyle())
        tlyArbore.RowStyles.Add(New RowStyle())
        tlyArbore.RowStyles.Add(New RowStyle())
        tlyArbore.RowStyles.Add(New RowStyle())
        tlyArbore.RowStyles.Add(New RowStyle())
        tlyArbore.Size = New Size(904, 266)
        tlyArbore.TabIndex = 1
        '
        ' lblSortare
        '
        lblSortare.AutoSize = True
        lblSortare.Dock = DockStyle.Fill
        lblSortare.Location = New Point(4, 0)
        lblSortare.Margin = New Padding(4, 0, 4, 10)
        lblSortare.Name = "lblSortare"
        lblSortare.Size = New Size(392, 37)
        lblSortare.TabIndex = 0
        lblSortare.Text = "Sortare"
        lblSortare.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblColoaneNume
        '
        lblColoaneNume.AutoSize = True
        lblColoaneNume.Dock = DockStyle.Fill
        lblColoaneNume.Location = New Point(4, 47)
        lblColoaneNume.Margin = New Padding(4, 0, 4, 10)
        lblColoaneNume.Name = "lblColoaneNume"
        lblColoaneNume.Size = New Size(392, 26)
        lblColoaneNume.TabIndex = 2
        lblColoaneNume.Text = "Coloane afișate la sortarea după nume"
        lblColoaneNume.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblColoaneData
        '
        lblColoaneData.AutoSize = True
        lblColoaneData.Dock = DockStyle.Fill
        lblColoaneData.Location = New Point(4, 83)
        lblColoaneData.Margin = New Padding(4, 0, 4, 10)
        lblColoaneData.Name = "lblColoaneData"
        lblColoaneData.Size = New Size(392, 26)
        lblColoaneData.TabIndex = 5
        lblColoaneData.Text = "Coloane afișate la sortarea după dată"
        lblColoaneData.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblLatimeCod
        '
        lblLatimeCod.AutoSize = True
        lblLatimeCod.Dock = DockStyle.Fill
        lblLatimeCod.Location = New Point(4, 119)
        lblLatimeCod.Margin = New Padding(4, 0, 4, 10)
        lblLatimeCod.Name = "lblLatimeCod"
        lblLatimeCod.Size = New Size(392, 40)
        lblLatimeCod.TabIndex = 8
        lblLatimeCod.Text = "Lățimea coloanei CODANGAJAMENT (px)"
        lblLatimeCod.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtLatimeCod
        '
        txtLatimeCod.Anchor = AnchorStyles.Left
        txtLatimeCod.BackColor = Color.Transparent
        txtLatimeCod.Location = New Point(404, 119)
        txtLatimeCod.Margin = New Padding(4, 0, 4, 10)
        txtLatimeCod.MaxLength = 3
        txtLatimeCod.Name = "txtLatimeCod"
        txtLatimeCod.PlaceholderText = "100"
        txtLatimeCod.Size = New Size(150, 40)
        txtLatimeCod.TabIndex = 9
        txtLatimeCod.TextAlign = HorizontalAlignment.Center
        txtLatimeCod.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipHeader(txtLatimeCod, "Lățimea coloanei CODANGAJAMENT")
        tips.SetToolTipText(txtLatimeCod, "În pixeli la 100% (se mărește singură pe ecranele scalate)." & vbLf & "Între 30 și 600. Se salvează la Enter sau când ieși din câmp.")
        '
        ' lblLatimeSurse
        '
        lblLatimeSurse.AutoSize = True
        lblLatimeSurse.Dock = DockStyle.Fill
        lblLatimeSurse.Location = New Point(4, 169)
        lblLatimeSurse.Margin = New Padding(4, 0, 4, 10)
        lblLatimeSurse.Name = "lblLatimeSurse"
        lblLatimeSurse.Size = New Size(392, 40)
        lblLatimeSurse.TabIndex = 10
        lblLatimeSurse.Text = "Lățimea coloanei SURSE (px)"
        lblLatimeSurse.TextAlign = ContentAlignment.MiddleLeft
        '
        ' txtLatimeSurse
        '
        txtLatimeSurse.Anchor = AnchorStyles.Left
        txtLatimeSurse.BackColor = Color.Transparent
        txtLatimeSurse.Location = New Point(404, 169)
        txtLatimeSurse.Margin = New Padding(4, 0, 4, 10)
        txtLatimeSurse.MaxLength = 3
        txtLatimeSurse.Name = "txtLatimeSurse"
        txtLatimeSurse.PlaceholderText = "70"
        txtLatimeSurse.Size = New Size(150, 40)
        txtLatimeSurse.TabIndex = 11
        txtLatimeSurse.TextAlign = HorizontalAlignment.Center
        txtLatimeSurse.TextPadding = New Padding(8, 0, 8, 0)
        tips.SetToolTipHeader(txtLatimeSurse, "Lățimea coloanei SURSE")
        tips.SetToolTipText(txtLatimeSurse, "În pixeli la 100% (se mărește singură pe ecranele scalate)." & vbLf & "Între 30 și 600. Se salvează la Enter sau când ieși din câmp.")
        '
        ' tlyPaginaAvacont
        '
        tlyPaginaAvacont.AutoScroll = True
        tlyPaginaAvacont.ColumnCount = 1
        tlyPaginaAvacont.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyPaginaAvacont.Controls.Add(lblTitluAvacont, 0, 0)
        tlyPaginaAvacont.Controls.Add(chkProtectieOperatii, 0, 1)
        tlyPaginaAvacont.Dock = DockStyle.Fill
        tlyPaginaAvacont.Location = New Point(0, 60)
        tlyPaginaAvacont.Margin = New Padding(0)
        tlyPaginaAvacont.Name = "tlyPaginaAvacont"
        tlyPaginaAvacont.Padding = New Padding(24, 18, 24, 18)
        tlyPaginaAvacont.RowCount = 3
        tlyPaginaAvacont.RowStyles.Add(New RowStyle())
        tlyPaginaAvacont.RowStyles.Add(New RowStyle())
        tlyPaginaAvacont.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        tlyPaginaAvacont.Size = New Size(960, 397)
        tlyPaginaAvacont.TabIndex = 4
        tlyPaginaAvacont.Visible = False
        '
        ' lblTitluAvacont
        '
        lblTitluAvacont.AutoSize = True
        lblTitluAvacont.Font = New Font("Segoe UI Semibold", 12F)
        lblTitluAvacont.Location = New Point(28, 18)
        lblTitluAvacont.Margin = New Padding(4, 0, 4, 8)
        lblTitluAvacont.Name = "lblTitluAvacont"
        lblTitluAvacont.Size = New Size(222, 32)
        lblTitluAvacont.TabIndex = 0
        lblTitluAvacont.Text = "Operații contabile"
        '
        ' chkProtectieOperatii
        '
        chkProtectieOperatii.AutoSize = True
        chkProtectieOperatii.Location = New Point(28, 58)
        chkProtectieOperatii.Margin = New Padding(4, 0, 4, 10)
        chkProtectieOperatii.Name = "chkProtectieOperatii"
        chkProtectieOperatii.Size = New Size(209, 26)
        chkProtectieOperatii.TabIndex = 1
        chkProtectieOperatii.Text = "Protecție operații"
        tips.SetToolTipHeader(chkProtectieOperatii, "Protecție operații")
        tips.SetToolTipText(chkProtectieOperatii, "Bifat: în nota manuală și la modificarea unei operații, lista de conturi arată doar conturile potrivite clasificației alese, iar salvarea refuză un cont nepotrivit." & vbLf & "Debifat: se pot alege toate conturile subunității." & vbLf & "Nu se aplică operațiilor de închidere.")
        chkProtectieOperatii.UseVisualStyleBackColor = True
        '
        ' pnlFinantare (slice 0114-32: the page «Finantare.Org», built at its first tab click)
        '
        pnlFinantare.Dock = DockStyle.Fill
        pnlFinantare.Location = New Point(0, 60)
        pnlFinantare.Margin = New Padding(0)
        pnlFinantare.Name = "pnlFinantare"
        pnlFinantare.Size = New Size(960, 397)
        pnlFinantare.TabIndex = 5
        pnlFinantare.Visible = False
        '
        ' SetariAplicatieView
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyGenerale)
        Controls.Add(tlyPaginaForexe)
        Controls.Add(tlyPaginaDocumente)
        Controls.Add(tlyPaginaKbot)
        Controls.Add(tlyPaginaAvacont)
        Controls.Add(pnlFinantare)
        Controls.Add(navPagini)
        Name = "SetariAplicatieView"
        Size = New Size(960, 457)
        CType(navPagini, ComponentModel.ISupportInitialize).EndInit()
        tlyGenerale.ResumeLayout(False)
        tlyGenerale.PerformLayout()
        tlyComutatoare.ResumeLayout(False)
        tlyComutatoare.PerformLayout()
        tlyPaginaForexe.ResumeLayout(False)
        tlyPaginaForexe.PerformLayout()
        tlyForexe.ResumeLayout(False)
        tlyForexe.PerformLayout()
        tlyPaginaDocumente.ResumeLayout(False)
        tlyPaginaDocumente.PerformLayout()
        tlyDocumente.ResumeLayout(False)
        tlyDocumente.PerformLayout()
        tlyPaginaKbot.ResumeLayout(False)
        tlyPaginaKbot.PerformLayout()
        tlyArbore.ResumeLayout(False)
        tlyArbore.PerformLayout()
        tlyPaginaAvacont.ResumeLayout(False)
        tlyPaginaAvacont.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents pnlFinantare As Panel
    Friend WithEvents navPagini As KBotNavList
    Friend WithEvents tlyGenerale As KBotTableLayoutPanel
    Friend WithEvents lblTitluComutatoare As Label
    Friend WithEvents tlyComutatoare As KBotTableLayoutPanel
    Friend WithEvents lblVerbose As Label
    Friend WithEvents cboVerbose As KBotComboBox
    Friend WithEvents chkRibbonCompact As CheckBox
    Friend WithEvents chkSidebarInSpate As CheckBox
    Friend WithEvents chkHistoryCaption As CheckBox
    Friend WithEvents chkHistoryRibbon As CheckBox
    Friend WithEvents chkShowBrowser As CheckBox
    Friend WithEvents chkReceptii As CheckBox
    Friend WithEvents chkStartMaximized As CheckBox
    Friend WithEvents chkTutorialInitial As CheckBox
    Friend WithEvents chkAvertismentAdobe As CheckBox
    Friend WithEvents chkAvansate As CheckBox
    Friend WithEvents chkKeZi As CheckBox
    Friend WithEvents chkProtectiePlati As CheckBox
    Friend WithEvents lblGrupFereastra As Label
    Friend WithEvents lblGrupAvansat As Label
    Friend WithEvents tlyPaginaForexe As KBotTableLayoutPanel
    Friend WithEvents lblTitluForexe As Label
    Friend WithEvents tlyForexe As KBotTableLayoutPanel
    Friend WithEvents tlyPaginaDocumente As KBotTableLayoutPanel
    Friend WithEvents lblTitluDocumente As Label
    Friend WithEvents tlyDocumente As KBotTableLayoutPanel
    Friend WithEvents lblAdobeMotor As Label
    Friend WithEvents cboAdobeMotor As KBotComboBox
    Friend WithEvents btnAdobeGazduire As Button
    Friend WithEvents chkAdobeClasic As CheckBox
    Friend WithEvents chkAdobeHover As CheckBox
    Friend WithEvents chkAdobeSemnareModerna As CheckBox
    Friend WithEvents chkAcroTrace As CheckBox
    Friend WithEvents chkAcroNou As CheckBox
    Friend WithEvents chkAcroLatime As CheckBox
    Friend WithEvents btnMesajeAdobe As Button
    Friend WithEvents p_btnCfpStamp As Button
    Friend WithEvents lblExcelRibbon As Label
    Friend WithEvents cboExcelRibbon As KBotComboBox
    Friend WithEvents tlyPaginaKbot As KBotTableLayoutPanel
    Friend WithEvents lblTitluArbore As Label
    Friend WithEvents tlyArbore As KBotTableLayoutPanel
    Friend WithEvents lblSortare As Label
    Friend WithEvents cboSortare As KBotComboBox
    Friend WithEvents lblOrdine As Label
    Friend WithEvents cboOrdine As KBotComboBox
    Friend WithEvents lblColoaneNume As Label
    Friend WithEvents chkNumeCod As CheckBox
    Friend WithEvents chkNumeSurse As CheckBox
    Friend WithEvents lblColoaneData As Label
    Friend WithEvents chkDataCod As CheckBox
    Friend WithEvents chkDataSurse As CheckBox
    Friend WithEvents lblLatimeCod As Label
    Friend WithEvents txtLatimeCod As KBotTextField
    Friend WithEvents lblLatimeSurse As Label
    Friend WithEvents txtLatimeSurse As KBotTextField
    Friend WithEvents tlyPaginaAvacont As KBotTableLayoutPanel
    Friend WithEvents lblTitluAvacont As Label
    Friend WithEvents chkProtectieOperatii As CheckBox
End Class
