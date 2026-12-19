' The main window (slice ME01, ribbon since ME01-05): a ribbon on top, ONE tree on the left (the databases and, under each,
' the accounts linked to it; or the users and, under each, their databases: the bar above the tree chooses; a search box
' always on top of the tree), the pages on the right.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md); coordinates are in the 96 dpi the
' form was authored at and AutoScaleDimensions carries the same stamp.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits Global.KBot.Theming.KBotShellForm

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
        Dim rbComenzi As KBotRibbonButton = New KBotRibbonButton()
        Dim rbUnice As KBotRibbonButton = New KBotRibbonButton()
        Dim rbSursa As KBotRibbonButton = New KBotRibbonButton()
        Dim rbTriggere As KBotRibbonButton = New KBotRibbonButton()
        Dim rbProiecte As KBotRibbonButton = New KBotRibbonButton()
        Dim rbSincronizare As KBotRibbonButton = New KBotRibbonButton()
        Dim rbDemo As KBotRibbonButton = New KBotRibbonButton()
        Dim rbTabele As KBotRibbonButton = New KBotRibbonButton()
        Dim rbMulti As KBotRibbonButton = New KBotRibbonButton()
        Dim rbDrepturi As KBotRibbonButton = New KBotRibbonButton()
        Dim rbRightsAd As KBotRibbonButton = New KBotRibbonButton()
        Dim rbRightsVr As KBotRibbonButton = New KBotRibbonButton()
        Dim rbAcctAdd As KBotRibbonButton = New KBotRibbonButton()
        Dim rbAcctGrant As KBotRibbonButton = New KBotRibbonButton()
        Dim rbAcctRole As KBotRibbonButton = New KBotRibbonButton()
        Dim rbCereri As KBotRibbonButton = New KBotRibbonButton()
        Dim rbLogin As KBotRibbonButton = New KBotRibbonButton()
        Dim rbLoguri As KBotRibbonButton = New KBotRibbonButton()
        Dim rbAudit As KBotRibbonButton = New KBotRibbonButton()
        Dim rbVizite As KBotRibbonButton = New KBotRibbonButton()
        Dim rbServer As KBotRibbonButton = New KBotRibbonButton()
        Dim rbIstoricMd As KBotRibbonButton = New KBotRibbonButton()
        Dim rbSchemaGraf As KBotRibbonButton = New KBotRibbonButton()
        Dim rbSchemaIstoric As KBotRibbonButton = New KBotRibbonButton()
        Dim rbCopii As KBotRibbonButton = New KBotRibbonButton()
        Dim rbCopiiLocale As KBotRibbonButton = New KBotRibbonButton()
        Dim rbPublicare As KBotRibbonButton = New KBotRibbonButton()
        Dim rbRapoarte As KBotRibbonButton = New KBotRibbonButton()
        Dim rbCatalogRapoarte As KBotRibbonButton = New KBotRibbonButton()
        Dim rbImportMf As KBotRibbonButton = New KBotRibbonButton()
        Dim rbInventoryCompare As KBotRibbonButton = New KBotRibbonButton()
        Dim rbScripturi As KBotRibbonButton = New KBotRibbonButton()
        Dim rbNoutati As KBotRibbonButton = New KBotRibbonButton()
        Dim rgRasfoire As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgRulare As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgSchema As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgPagina As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgAplicatii As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgConturi As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgCereri As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgJurnale As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgServer As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgProiect As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgPeServer As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgPeCalculator As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgFisiere As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgVercon As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgScripturi As KBotRibbonGroup = New KBotRibbonGroup()
        Dim fldNavLog As KBotRibbonField = New KBotRibbonField()
        Dim rbSqlRun As KBotRibbonButton = New KBotRibbonButton()
        Dim rbSqlCheck As KBotRibbonButton = New KBotRibbonButton()
        Dim rbSqlExplain As KBotRibbonButton = New KBotRibbonButton()
        Dim rbSqlAnalyze As KBotRibbonButton = New KBotRibbonButton()
        Dim rbPyOpen As KBotRibbonButton = New KBotRibbonButton()
        Dim rbPyDefinition As KBotRibbonButton = New KBotRibbonButton()
        Dim rbPyDiff As KBotRibbonButton = New KBotRibbonButton()
        Dim rbPyClose As KBotRibbonButton = New KBotRibbonButton()
        Dim rgQueryCatalog As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgQueryRun As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rbDumpTableSchema As KBotRibbonButton = New KBotRibbonButton()
        Dim rbDumpTableData As KBotRibbonButton = New KBotRibbonButton()
        Dim rbDumpDbSchema As KBotRibbonButton = New KBotRibbonButton()
        Dim rbDumpDbData As KBotRibbonButton = New KBotRibbonButton()
        Dim rbDumpSourceSchema As KBotRibbonButton = New KBotRibbonButton()
        Dim rgDumpSource As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rgDumpDb As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rbPublishAdmin As KBotRibbonButton = New KBotRibbonButton()
        Dim rtBaze As KBotRibbonTab = New KBotRibbonTab()
        Dim rtDrepturi As KBotRibbonTab = New KBotRibbonTab()
        Dim rtMonitorizare As KBotRibbonTab = New KBotRibbonTab()
        Dim rtCopii As KBotRibbonTab = New KBotRibbonTab()
        Dim rtPublicare As KBotRibbonTab = New KBotRibbonTab()
        Dim rtVercon As KBotRibbonTab = New KBotRibbonTab()
        Dim rtAplicatii As KBotRibbonTab = New KBotRibbonTab()
        Dim rgPrograme As KBotRibbonGroup = New KBotRibbonGroup()
        Dim rbIconManager As KBotRibbonButton = New KBotRibbonButton()
        Dim rbXfaExtractor As KBotRibbonButton = New KBotRibbonButton()
        tips = New KBotToolTip(components)
        notify = New NotifyIcon(components)
        mnuTray = New ContextMenuStrip(components)
        mnuShow = New ToolStripMenuItem()
        mnuExit = New ToolStripMenuItem()
        mnuTray.SuspendLayout()
        pnlRoot = New Panel()
        capBar = New KBotCaptionBar()
        ribbon = New KBotRibbon()
        pnlStatus = New Panel()
        busy = New KBotBusyBar()
        lblStatus = New Label()
        tlyMain = New KBotTableLayoutPanel()
        splMain = New SplitContainer()
        tlyLeft = New KBotTableLayoutPanel()
        navMode = New KBotNavList()
        treeDb = New AdvancedTreeControl()
        pnlViews = New Panel()
        navQuery = New KBotNavList()
        viewCommands = New CommandsView()
        viewSync = New SyncView()
        viewRights = New RightsView()
        viewLogs = New LogsView()
        viewAudit = New AuditView()
        viewVisits = New VisitsView()
        viewServer = New ServerView()
        viewBackups = New BackupsView()
        viewRequests = New RequestsView()
        viewPublish = New PushFilesView()
        viewOnce = New OnceQueryView()
        viewSource = New SourceQueryView()
        viewTriggers = New TriggersView()
        viewProjectUnits = New ProjectUnitsView()
        viewLogin = New LoginResetView()
        viewVerconReports = New VerconReportsView()
        viewVerconSfp = New VerconSfpView()
        viewMfImport = New MfImportView()
        viewInventoryCompare = New InventoryCompareView()
        viewDemo = New DemoCloneView()
        viewLocalBackup = New LocalBackupView()
        viewMdHistory = New MdHistoryView()
        viewScripts = New ScriptsView()
        viewReleaseNotes = New ReleaseNotesView()
        viewSchemaGraph = New SchemaGraphView()
        viewSchemaHistory = New SchemaHistoryView()
        viewDbBrowser = New DbBrowserView()
        viewMulti = New MultiQueryView()
        p_viewApplicationSql = New ApplicationSqlView()
        CType(navMode, ComponentModel.ISupportInitialize).BeginInit()
        CType(navQuery, ComponentModel.ISupportInitialize).BeginInit()
        pnlRoot.SuspendLayout()
        pnlStatus.SuspendLayout()
        tlyMain.SuspendLayout()
        CType(splMain, ComponentModel.ISupportInitialize).BeginInit()
        splMain.Panel1.SuspendLayout()
        splMain.Panel2.SuspendLayout()
        splMain.SuspendLayout()
        tlyLeft.SuspendLayout()
        pnlViews.SuspendLayout()
        SuspendLayout()
        '
        ' pnlRoot (children in reverse dock order: Fill first, then the Top / Bottom ones, the caption bar last = outermost)
        '
        pnlRoot.Controls.Add(tlyMain)
        pnlRoot.Controls.Add(ribbon)
        pnlRoot.Controls.Add(pnlStatus)
        pnlRoot.Controls.Add(capBar)
        pnlRoot.Dock = DockStyle.Fill
        pnlRoot.Location = New Point(1, 2)
        pnlRoot.Margin = New Padding(0)
        pnlRoot.Name = "pnlRoot"
        pnlRoot.Size = New Size(1278, 716)
        pnlRoot.TabIndex = 0
        pnlRoot.Tag = "Card"
        '
        ' capBar
        '
        tips.SetToolTipHeader(capBar, "KBotAdmin")
        tips.SetToolTipText(capBar, "Program privat de administrare. Nu face parte din K-BOT și nu ajunge la clienți.")
        capBar.Dock = DockStyle.Top
        capBar.IconImage = Nothing
        capBar.Location = New Point(0, 0)
        capBar.Margin = New Padding(0)
        capBar.Name = "capBar"
        capBar.OptionButtonImage = Nothing
        capBar.OptionButtonPadding = 0
        capBar.OnCloseMinimizeToTray = True
        capBar.ShowMaximize = True
        capBar.ShowMinimize = True
        capBar.ShowThemeButton = True
        capBar.Size = New Size(1278, 44)
        capBar.TabIndex = 0
        capBar.TabStop = False
        capBar.Text = "KBotAdmin"
        '
        ' ribbon: the pages and the actions, grouped by what they are for
        '
        rbTabele.Image = AdminIcons.Get("database")
        rbTabele.Key = "tabele"
        rbTabele.Text = "Tabele"
        rbTabele.ToolTipHeader = "Tabele"
        rbTabele.ToolTipText = "Deschide, doar pentru citire, tabelele bazei alese: rândurile, informațiile despre tabel și despre coloana aleasă, cu cheile primare și străine."
        rgRasfoire.Buttons.Add(rbTabele)
        rbMulti.Image = AdminIcons.Get("database")
        rbMulti.Key = "interogari-baze"
        rbMulti.Text = "Interogări pe baze"
        rbMulti.ToolTipHeader = "Interogări pe baze"
        rbMulti.ToolTipText = "Rulează una sau mai multe interogări pe bazele bifate în arbore («TOATE BAZELE» bifat = toate). Fără bife: pe baza aleasă, iar cu «TOATE BAZELE» ales, pe AVACONT_COMUN." & vbLf & "Rezultatul fiecăreia e grupat pe bază cu «TOATE» ales."
        rgRasfoire.Buttons.Add(rbMulti)
        rgRasfoire.Text = "Răsfoire"
        rbComenzi.Image = AdminIcons.Get("database")
        rbComenzi.Key = "comenzi"
        rbComenzi.Text = "Comenzi"
        rbComenzi.ToolTipHeader = "Comenzi"
        rbComenzi.ToolTipText = "Interogări sigure, hotărâte pe server, pe baza aleasă sau pe toate."
        rbUnice.Image = AdminIcons.Get("once")
        rbUnice.Key = "unice"
        rbUnice.Text = "Interogări unice"
        rbUnice.ToolTipHeader = "Interogări unice"
        rbUnice.ToolTipText = "Rulează o dată un text SQL pe AVACONT_SURSA și pe baza aleasă în arbore (sau pe toate, cu «TOATE BAZELE»), cu istoricul a ce a rulat."
        rbSursa.Image = AdminIcons.Get("once")
        rbSursa.Key = "sursa"
        rbSursa.Text = "Interogare pe SURSA"
        rbSursa.ToolTipHeader = "Interogare pe SURSA"
        rbSursa.ToolTipText = "Dai calea unui fișier .sql: se citește, rulează pe AVACONT_SURSA, se verifică în structura ei, apare în graf și bare, iar la confirmare se sincronizează unitățile."
        rbTriggere.Image = AdminIcons.Get("journal")
        rbTriggere.Key = "triggere"
        rbTriggere.Text = "Triggere"
        rbTriggere.ToolTipHeader = "Triggere"
        rbTriggere.ToolTipText = "Triggerele jurnalului de rânduri: reviziile schemei lor, cu slice-ul care le-a adus, starea pe fiecare bază și aducerea la zi pe baza aleasă sau pe toate."
        rgRulare.Buttons.Add(rbComenzi)
        rgRulare.Buttons.Add(rbUnice)
        rgRulare.Buttons.Add(rbSursa)
        rbProiecte.Image = AdminIcons.Get("database")
        rbProiecte.Key = "proiecte"
        rbProiecte.Text = "Unități proiect"
        rbProiecte.ToolTipHeader = "Unități proiect"
        rbProiecte.ToolTipText = "Bifa «Proiect» pe unitățile bazei alese și mutarea clasificațiilor lor pe unitatea care nu e proiect, pe o bază sau pe toate."
        rgRulare.Buttons.Add(rbTriggere)
        rgRulare.Buttons.Add(rbProiecte)
        rgRulare.Text = "Rulare"
        rbSincronizare.Image = AdminIcons.Get("sync")
        rbSincronizare.Key = "sincronizare"
        rbSincronizare.Text = "Sincronizare"
        rbSincronizare.ToolTipHeader = "Sincronizare schemă"
        rbSincronizare.ToolTipText = "Aduce schema bazelor la schema din AVACONT_SURSA. Previzualizarea e implicită; execuția cere confirmare."
        rbDemo.Image = AdminIcons.Get("clone")
        rbDemo.Key = "demo"
        rbDemo.Text = "Clonare DEMO"
        rbDemo.ToolTipHeader = "Clonare DEMO"
        rbDemo.ToolTipText = "Golește 000_DEMO și copiază în el o altă bază, păstrând codul fiscal și DC-ul lui 000_DEMO."
        rgSchema.Buttons.Add(rbSincronizare)
        rgSchema.Buttons.Add(rbDemo)
        rgSchema.Text = "Schemă și date"
        rtBaze.Groups.Add(rgRasfoire)
        rtBaze.Groups.Add(rgRulare)
        rtBaze.Groups.Add(rgSchema)
        rtBaze.Text = "Baze de date"
        rbDrepturi.Image = AdminIcons.Get("rights")
        rbDrepturi.Key = "drepturi"
        rbDrepturi.Text = "Conturi și drepturi"
        rbDrepturi.ToolTipHeader = "Conturi și drepturi"
        rbDrepturi.ToolTipText = "Lista conturilor-în-baze și rolul K-BOT al fiecăruia."
        rgPagina.Buttons.Add(rbDrepturi)
        rgPagina.Text = "Pagina"
        rbRightsAd.Image = AdminIcons.Get("rights_ad")
        rbRightsAd.Key = "rights_ad"
        rbRightsAd.Text = "Drepturi ADECHIT"
        rbRightsAd.ToolTipHeader = "Drepturi ADECHIT"
        rbRightsAd.ToolTipText = "Deschide fereastra cu drepturile ADECHIT ale contului din rândul ales."
        rbRightsVr.Image = AdminIcons.Get("rights_vr")
        rbRightsVr.Key = "rights_vr"
        rbRightsVr.Text = "Drepturi VERCON"
        rbRightsVr.ToolTipHeader = "Drepturi VERCON"
        rbRightsVr.ToolTipText = "Deschide fereastra cu drepturile VERCON ale contului din rândul ales."
        rgAplicatii.Buttons.Add(rbRightsAd)
        rgAplicatii.Buttons.Add(rbRightsVr)
        rgAplicatii.Text = "Drepturi pe aplicații"
        rbAcctAdd.Image = AdminIcons.Get("account_add")
        rbAcctAdd.Key = "acct_add"
        rbAcctAdd.Text = "Adaugă cont"
        rbAcctAdd.ToolTipHeader = "Adaugă cont"
        rbAcctAdd.ToolTipText = "Leagă un cont de o bază, cu un rol K-BOT."
        rbAcctGrant.Image = AdminIcons.Get("account_grant")
        rbAcctGrant.Key = "acct_grant"
        rbAcctGrant.Text = "Acces la o bază"
        rbAcctGrant.ToolTipHeader = "Dă acces la o bază"
        rbAcctGrant.ToolTipText = "Dă unui cont existent acces la încă o bază; se oferă doar bazele la care nu are deja acces."
        rbAcctRole.Image = AdminIcons.Get("account_role")
        rbAcctRole.Key = "acct_role"
        rbAcctRole.Text = "Rol K-BOT"
        rbAcctRole.ToolTipHeader = "Rol K-BOT"
        rbAcctRole.ToolTipText = "Schimbă rolul K-BOT al contului din rândul ales, în baza lui."
        rgConturi.Buttons.Add(rbAcctAdd)
        rgConturi.Buttons.Add(rbAcctGrant)
        rgConturi.Buttons.Add(rbAcctRole)
        rgConturi.Text = "Conturi"
        rbCereri.Image = AdminIcons.Get("requests")
        rbCereri.Key = "cereri"
        rbCereri.Text = "Cereri"
        rbCereri.ToolTipHeader = "Cereri de conturi"
        rbCereri.ToolTipText = "Cereri de conturi noi, de aprobat sau respins."
        rbLogin.Image = AdminIcons.Get("login")
        rbLogin.Key = "login"
        rbLogin.Text = "Resetare Login"
        rbLogin.ToolTipHeader = "Resetare Login"
        rbLogin.ToolTipText = "Șterge încercările de login eșuate ale utilizatorilor și cere schimbarea parolei."
        rgCereri.Buttons.Add(rbCereri)
        rgCereri.Buttons.Add(rbLogin)
        rgCereri.Text = "Conturi noi și login"
        rtDrepturi.Groups.Add(rgPagina)
        rtDrepturi.Groups.Add(rgAplicatii)
        rtDrepturi.Groups.Add(rgConturi)
        rtDrepturi.Groups.Add(rgCereri)
        rtDrepturi.Text = "Drepturi"
        rbLoguri.Image = AdminIcons.Get("logs")
        rbLoguri.Key = "loguri"
        rbLoguri.Text = "Loguri"
        rbLoguri.ToolTipHeader = "Loguri"
        rbLoguri.ToolTipText = "Jurnalele serverului, colorate: api, vba, forexe, asociere, schema_sync, gunicorn, ajutor."
        rbAudit.Image = AdminIcons.Get("journal")
        rbAudit.Key = "audit"
        rbAudit.Text = "Jurnal"
        rbAudit.ToolTipHeader = "Jurnal"
        rbAudit.ToolTipText = "Ce s-a făcut în conturi: autentificări, eșecuri, acțiunile KBotAdmin."
        rbVizite.Image = AdminIcons.Get("visits")
        rbVizite.Key = "vizite"
        rbVizite.Text = "Vizite"
        rbVizite.ToolTipHeader = "Vizite"
        rbVizite.ToolTipText = "Cine a deschis pagina de prezentare."
        rgJurnale.Buttons.Add(rbLoguri)
        rgJurnale.Buttons.Add(rbAudit)
        rgJurnale.Buttons.Add(rbVizite)
        rgJurnale.Text = "Jurnale"
        rbServer.Image = AdminIcons.Get("server")
        rbServer.Key = "server"
        rbServer.Text = "Server"
        rbServer.ToolTipHeader = "Server"
        rbServer.ToolTipText = "Disc, memorie, certificat, servicii."
        rgServer.Buttons.Add(rbServer)
        rgServer.Text = "Server"
        rbIstoricMd.Image = AdminIcons.Get("md_history")
        rbIstoricMd.Key = "istoric-md"
        rbIstoricMd.Text = "Istoric md"
        rbIstoricMd.ToolTipHeader = "Istoric md"
        rbIstoricMd.ToolTipText = "Cum a evoluat proiectul, doar din fișierele md: cronologie pe felii și graf al legăturilor, cu un cursor de timp."
        rgProiect.Buttons.Add(rbIstoricMd)
        rbSchemaGraf.Image = AdminIcons.Get("database")
        rbSchemaGraf.Key = "schema-graf"
        rbSchemaGraf.Text = "Schema bazelor"
        rbSchemaGraf.ToolTipHeader = "Schema bazelor"
        rbSchemaGraf.ToolTipText = "Tabelele schemelor SURSA și COMUN ca graf, cu cheile străine drept linii (din dump-urile din MariaDB_Schema)."
        rgProiect.Buttons.Add(rbSchemaGraf)
        rbSchemaIstoric.Image = AdminIcons.Get("sync")
        rbSchemaIstoric.Key = "schema-istoric"
        rbSchemaIstoric.Text = "Evoluția schemei"
        rbSchemaIstoric.ToolTipHeader = "Evoluția schemei"
        rbSchemaIstoric.ToolTipText = "Ce a schimbat sincronizarea schemei într-o bază, în timp: un rând pe tabel, un punct pe instrucțiune DDL (jurnalul schema_diff_log din dump-ul COMUN)."
        rgProiect.Buttons.Add(rbSchemaIstoric)
        rgProiect.Text = "Proiect"
        rtMonitorizare.Groups.Add(rgJurnale)
        rtMonitorizare.Groups.Add(rgServer)
        rtMonitorizare.Groups.Add(rgProiect)
        rtMonitorizare.Text = "Monitorizare"
        rbCopii.Image = AdminIcons.Get("backup_server")
        rbCopii.Key = "copii"
        rbCopii.Text = "Copii server"
        rbCopii.ToolTipHeader = "Copii server"
        rbCopii.ToolTipText = "Copiile de siguranță ale bazelor, făcute și păstrate pe server."
        rgPeServer.Buttons.Add(rbCopii)
        rgPeServer.Text = "Pe server"
        rbCopiiLocale.Image = AdminIcons.Get("backup_local")
        rbCopiiLocale.Key = "copii-locale"
        rbCopiiLocale.Text = "Copii locale"
        rbCopiiLocale.ToolTipHeader = "Copii locale"
        rbCopiiLocale.ToolTipText = "Copii criptate ale bazelor de unitate, păstrate pe acest calculator, cu istoric."
        rgPeCalculator.Buttons.Add(rbCopiiLocale)
        rgPeCalculator.Text = "Pe acest calculator"
        rtCopii.Groups.Add(rgPeServer)
        rtCopii.Groups.Add(rgPeCalculator)
        rtCopii.Text = "Copii de siguranță"
        rbPublicare.Image = AdminIcons.Get("publish")
        rbPublicare.Key = "publicare"
        rbPublicare.Text = "Publicare"
        rbPublicare.ToolTipHeader = "Publicare"
        rbPublicare.ToolTipText = "Trimite fișierele din PYTHON pe server și repornește serviciul."
        rgFisiere.Buttons.Add(rbPublicare)
        rgFisiere.Text = "Fișiere"
        rbRapoarte.Image = AdminIcons.Get("reports")
        rbRapoarte.Key = "vercon-reports"
        rbRapoarte.Text = "Rapoarte VERCON"
        rbRapoarte.ToolTipHeader = "Rapoarte VERCON"
        rbRapoarte.ToolTipText = "SQL-ul, antetul și machetele rapoartelor VERCON ale unei unități."
        rgVercon.Buttons.Add(rbRapoarte)
        rbCatalogRapoarte.Image = AdminIcons.Get("tree_options")
        rbCatalogRapoarte.Key = "vercon-sfp"
        rbCatalogRapoarte.Text = "Catalog rapoarte"
        rbCatalogRapoarte.ToolTipHeader = "Catalog rapoarte VERCON"
        rbCatalogRapoarte.ToolTipText = "Editează arborele și opțiunile comune ale rapoartelor din VERCON Online. Trage nodurile pentru a le reordona."
        rgVercon.Buttons.Add(rbCatalogRapoarte)
        rbImportMf.Image = AdminIcons.Get("database")
        rbImportMf.Key = "mf-import"
        rbImportMf.Text = "Import MF din Access"
        rbImportMf.ToolTipHeader = "Import MF din Access"
        rbImportMf.ToolTipText = "Aduce mijloacele fixe active dintr-un mf.mdb vechi într-o gestiune MF a unei unități, în contul de magazie ales, fără primitor."
        rgVercon.Buttons.Add(rbImportMf)
        rbInventoryCompare.Image = AdminIcons.Get("database")
        rbInventoryCompare.Key = "inventory-compare"
        rbInventoryCompare.Text = "Compară inventar Excel"
        rbInventoryCompare.ToolTipHeader = "Compară inventar Excel cu VERCON"
        rbInventoryCompare.ToolTipText = "Compară denumirea, codul și prețul din inventarul Excel cu nomenclatorul din Gestiune / Subgestiune / Cont. Arată candidații și exportă CSV, fără import sau modificări în bază."
        rgVercon.Buttons.Add(rbInventoryCompare)
        rgVercon.Text = "VERCON"
        rbScripturi.Image = AdminIcons.Get("publish")
        rbScripturi.Key = "scripturi"
        rbScripturi.Text = "Scripturi"
        rbScripturi.ToolTipHeader = "Scripturi"
        rbScripturi.ToolTipText = "Pornește scripturile push-*.ps1 și publish-*.ps1 ale proiectului, cu parametrii bifați, într-o fereastră PowerShell."
        rgScripturi.Buttons.Add(rbScripturi)
        rbNoutati.Image = AdminIcons.Get("logs")
        rbNoutati.Key = "noutati"
        rbNoutati.Text = "NOUTATI"
        rbNoutati.ToolTipHeader = "NOUTATI"
        rbNoutati.ToolTipText = "Adaugă și mută noutăți între versiunile K-BOT."
        rgScripturi.Buttons.Add(rbNoutati)
        rgScripturi.Text = "Scripturi"
        rtPublicare.Groups.Add(rgFisiere)
        rtPublicare.Groups.Add(rgScripturi)
        rtPublicare.Text = "Publicare"
        rtVercon.Groups.Add(rgVercon)
        rtVercon.Text = "VERCON"
        rbIconManager.Image = AdminIcons.Get("icon_editor")
        rbIconManager.Key = "app-icon-manager"
        rbIconManager.Text = "Icon Manager"
        rbIconManager.ToolTipHeader = "Icon Manager"
        rbIconManager.ToolTipText = "Pornește IconReader.exe din rădăcina proiectului."
        rgPrograme.Buttons.Add(rbIconManager)
        rbXfaExtractor.Image = AdminIcons.Get("pdf_export")
        rbXfaExtractor.Key = "app-xfa-extractor"
        rbXfaExtractor.Text = "XFA Extractor"
        rbXfaExtractor.ToolTipHeader = "XFA Extractor"
        rbXfaExtractor.ToolTipText = "Pornește PDF_XML.exe din rădăcina proiectului."
        rgPrograme.Buttons.Add(rbXfaExtractor)
        rgPrograme.Text = "Programe"
        rtAplicatii.Groups.Add(rgPrograme)
        rtAplicatii.Text = "Aplicații"
        ribbon.Dock = DockStyle.Top
        ribbon.Location = New Point(0, 44)
        fldNavLog.Caption = "Jurnal navigare"
        fldNavLog.Key = "tabele_log"
        fldNavLog.Kind = KBotRibbonFieldKind.Check
        fldNavLog.ToolTipHeader = "Jurnal navigare"
        fldNavLog.ToolTipText = "Scrie în Logs\tabele_navigare.log tot ce face pagina la plimbarea prin tabele: clicurile pe celulele legate, legăturile găsite, valorile cerute, ce se citește din memorie sau de pe server, listele de înapoi / înainte și istoricul." & vbLf & "Oprit la fiecare pornire a programului."
        fldNavLog.Visible = False
        fldNavLog.Width = 150
        ribbon.RightGroup.Fields.Add(fldNavLog)
        rbDumpTableSchema.Image = AdminIcons.Get("backup_server")
        rbDumpTableSchema.Key = "dump_table_schema"
        rbDumpTableSchema.Large = False
        rbDumpTableSchema.Text = "Salvează schema"
        rbDumpTableSchema.ToolTipHeader = "Salvează schema tabelului"
        rbDumpTableSchema.ToolTipText = "Salvează într-un fișier .sql structura tabelului ales în arborele paginii «Tabele», fără rânduri."
        rbDumpTableSchema.Visible = False
        rbDumpTableData.Image = AdminIcons.Get("backup_local")
        rbDumpTableData.Key = "dump_table_data"
        rbDumpTableData.Large = False
        rbDumpTableData.Text = "Salvează schema + date"
        rbDumpTableData.ToolTipHeader = "Salvează tabelul cu date"
        rbDumpTableData.ToolTipText = "Salvează într-un fișier .sql structura și rândurile tabelului ales în arborele paginii «Tabele»."
        rbDumpTableData.Visible = False
        ribbon.RightGroup.Buttons.Add(rbDumpTableSchema)
        ribbon.RightGroup.Buttons.Add(rbDumpTableData)
        rbDumpSourceSchema.Image = AdminIcons.Get("backup_server")
        rbDumpSourceSchema.Key = "dump_source_schema"
        rbDumpSourceSchema.Text = "Salvează schema"
        rbDumpSourceSchema.ToolTipHeader = "Salvează schema AVACONT_SURSA"
        rbDumpSourceSchema.ToolTipText = "Salvează într-un fișier .sql structura bazei AVACONT_SURSA, oricare ar fi baza sau tabelul alese."
        rbDumpSourceSchema.Visible = False
        rgDumpSource.Buttons.Add(rbDumpSourceSchema)
        rgDumpSource.Text = "Avacont_Sursa"
        rbDumpDbSchema.Image = AdminIcons.Get("backup_server")
        rbDumpDbSchema.Key = "dump_db_schema"
        rbDumpDbSchema.Large = False
        rbDumpDbSchema.Text = "Salvează schema"
        rbDumpDbSchema.ToolTipHeader = "Salvează schema bazei"
        rbDumpDbSchema.ToolTipText = "Salvează într-un fișier .sql structura bazei alese în arborele din stânga (cu «TOATE BAZELE»: AVACONT_COMUN), fără rânduri."
        rbDumpDbSchema.Visible = False
        rbDumpDbData.Image = AdminIcons.Get("backup_local")
        rbDumpDbData.Key = "dump_db_data"
        rbDumpDbData.Large = False
        rbDumpDbData.Text = "Salvează schema + date"
        rbDumpDbData.ToolTipHeader = "Salvează baza cu date"
        rbDumpDbData.ToolTipText = "Salvează într-un fișier .sql structura și rândurile bazei alese în arborele din stânga (cu «TOATE BAZELE»: AVACONT_COMUN)."
        rbDumpDbData.Visible = False
        rgDumpDb.Buttons.Add(rbDumpDbSchema)
        rgDumpDb.Buttons.Add(rbDumpDbData)
        rgDumpDb.Text = "Baza de date"
        ribbon.ExtraRightGroups.Add(rgDumpSource)
        ribbon.ExtraRightGroups.Add(rgDumpDb)
        rbPyOpen.Image = AdminIcons.Get("backup_local")
        rbPyOpen.Key = "py_open"
        rbPyOpen.Text = "Deschide JSON…"
        rbPyOpen.ToolTipHeader = "Deschide JSON"
        rbPyOpen.ToolTipText = "Alege catalogul JSON cu SQL-ul aplicațiilor."
        rbPyOpen.Visible = False
        rbPyDefinition.Image = AdminIcons.Get("search")
        rbPyDefinition.Key = "py_definition"
        rbPyDefinition.Text = "Definiție"
        rbPyDefinition.ToolTipHeader = "Definiție"
        rbPyDefinition.ToolTipText = "Sare la definiția SQL-ului ales, când are una singură."
        rbPyDefinition.Visible = False
        rbPyDiff.Image = AdminIcons.Get("journal")
        rbPyDiff.Key = "py_diff"
        rbPyDiff.Text = "Vezi diferența"
        rbPyDiff.ToolTipHeader = "Vezi diferența"
        rbPyDiff.ToolTipText = "Arată diferența față de sursă și o aplică local, după confirmare."
        rbPyDiff.Visible = False
        rgQueryCatalog.Buttons.Add(rbPyOpen)
        rgQueryCatalog.Buttons.Add(rbPyDefinition)
        rgQueryCatalog.Buttons.Add(rbPyDiff)
        rbPyClose.Image = AdminIcons.Get("back")
        rbPyClose.Key = "py_close"
        rbPyClose.Text = "Închide fișierul"
        rbPyClose.ToolTipHeader = "Închide fișierul"
        rbPyClose.ToolTipText = "Închide fișierul deschis cu dublu-clic în arbore și arată din nou SQL-ul și rezultatele."
        rbPyClose.Visible = False
        rgQueryCatalog.Buttons.Add(rbPyClose)
        rgQueryCatalog.Text = "Catalog SQL"
        rbSqlRun.Image = AdminIcons.Get("play")
        rbSqlRun.Key = "sql_run"
        rbSqlRun.ShortcutKeys = Keys.F5
        rbSqlRun.Text = "Rulează"
        rbSqlRun.ToolTipHeader = "Rulează"
        rbSqlRun.ToolTipText = "Rulează instrucțiunile din text, în ordine, pe fiecare bază țintă, într-un singur apel către server. Doar citiri (SELECT, WITH, SHOW, DESCRIBE, EXPLAIN): pornesc direct și nu pot modifica nimic. Orice altceva: după confirmare, trecut în Logs\interogari_baze.log; o instrucțiune care eșuează oprește baza ei. Pentru proceduri și triggere folosiți DELIMITER. USE și DROP DATABASE nu se rulează. Cel mult 5000 de rânduri pe rezultat (100.000 în total)."
        rbSqlRun.Visible = False
        rbSqlCheck.Image = AdminIcons.Get("play_check")
        rbSqlCheck.Key = "sql_check"
        rbSqlCheck.ShortcutKeys = Keys.Control Or Keys.F5
        rbSqlCheck.Text = "Verifică SQL"
        rbSqlCheck.ToolTipHeader = "Verifică SQL"
        rbSqlCheck.ToolTipText = "Cere serverului să pregătească fiecare instrucțiune pe O SINGURĂ bază (cea bifată sau aleasă în arbore), fără s-o ruleze: arată erorile de sintaxă și tabelele sau coloanele care lipsesc, și duce cursorul la prima instrucțiune cu probleme."
        rbSqlCheck.Visible = False
        rbSqlExplain.Image = AdminIcons.Get("search")
        rbSqlExplain.Key = "sql_explain"
        rbSqlExplain.Text = "EXPLAIN"
        rbSqlExplain.ToolTipHeader = "EXPLAIN"
        rbSqlExplain.ToolTipText = "Pune EXPLAIN în fața fiecărei interogări din text (doar SELECT sau WITH) și o rulează pe bazele țintă: arată planul serverului (tabele, chei folosite, rânduri estimate), fără să citească datele."
        rbSqlExplain.Visible = False
        rbSqlAnalyze.Image = AdminIcons.Get("visits")
        rbSqlAnalyze.Key = "sql_analyze"
        rbSqlAnalyze.Text = "ANALYZE"
        rbSqlAnalyze.ToolTipHeader = "ANALYZE"
        rbSqlAnalyze.ToolTipText = "Pune ANALYZE în fața fiecărei interogări din text (doar SELECT sau WITH) și o rulează de-adevăratelea pe bazele țintă: arată planul cu cifrele reale (rânduri citite, timp, filtrare). Interogarea se execută, deci poate dura cât ea însăși."
        rbSqlAnalyze.Visible = False
        rgQueryRun.Buttons.Add(rbSqlRun)
        rgQueryRun.Buttons.Add(rbSqlCheck)
        rgQueryRun.Buttons.Add(rbSqlExplain)
        rgQueryRun.Buttons.Add(rbSqlAnalyze)
        rgQueryRun.Text = "Interogare"
        ribbon.ExtraRightGroups.Add(rgQueryCatalog)
        ribbon.ExtraRightGroups.Add(rgQueryRun)
        rbPublishAdmin.Image = AdminIcons.Get("publish")
        rbPublishAdmin.Key = "publish_admin"
        rbPublishAdmin.Text = "Publică Admin"
        rbPublishAdmin.ToolTipHeader = "Publică KBotAdmin"
        rbPublishAdmin.ToolTipText = "Pornește publish-admin.ps1 cu bifele memorate pentru el în pagina «Scripturi». După confirmare, KBotAdmin se închide, scriptul publică în _Admin și programul pornește singur din nou."
        ribbon.PinnedButtons.Add(rbPublishAdmin)
        ribbon.Margin = New Padding(0)
        ribbon.Name = "ribbon"
        ribbon.SelectedTabIndex = 0
        ribbon.Size = New Size(1278, 120)
        ribbon.TabIndex = 3
        ribbon.Tabs.Add(rtBaze)
        ribbon.Tabs.Add(rtDrepturi)
        ribbon.Tabs.Add(rtMonitorizare)
        ribbon.Tabs.Add(rtCopii)
        ribbon.Tabs.Add(rtPublicare)
        ribbon.Tabs.Add(rtVercon)
        ribbon.Tabs.Add(rtAplicatii)
        ribbon.Tooltip = tips
        '
        ' pnlStatus
        '
        pnlStatus.Controls.Add(lblStatus)
        pnlStatus.Controls.Add(busy)
        pnlStatus.Dock = DockStyle.Bottom
        pnlStatus.Location = New Point(0, 688)
        pnlStatus.Margin = New Padding(0)
        pnlStatus.Name = "pnlStatus"
        pnlStatus.Size = New Size(1278, 28)
        pnlStatus.TabIndex = 2
        '
        ' busy
        '
        tips.SetToolTipHeader(busy, "Lucrează")
        tips.SetToolTipText(busy, "Bara se mișcă cât timp serverul execută o comandă.")
        busy.Dock = DockStyle.Top
        busy.Location = New Point(0, 0)
        busy.Margin = New Padding(0)
        busy.Name = "busy"
        busy.Size = New Size(1278, 3)
        busy.TabIndex = 0
        busy.TabStop = False
        '
        ' lblStatus
        '
        tips.SetToolTipHeader(lblStatus, "Starea")
        tips.SetToolTipText(lblStatus, "Ultimul lucru făcut sau ultima eroare. Detaliile erorilor sunt în Logs\harness_errors.log.")
        lblStatus.AutoEllipsis = True
        lblStatus.Dock = DockStyle.Fill
        lblStatus.Location = New Point(0, 3)
        lblStatus.Margin = New Padding(0)
        lblStatus.Name = "lblStatus"
        lblStatus.Padding = New Padding(8, 0, 8, 0)
        lblStatus.Size = New Size(1278, 25)
        lblStatus.TabIndex = 1
        lblStatus.Text = "Gata."
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        '
        ' tlyMain
        '
        tlyMain.AutoFitToTheme = False
        tlyMain.ColumnCount = 1
        tlyMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyMain.Controls.Add(splMain, 0, 0)
        tlyMain.Dock = DockStyle.Fill
        tlyMain.Location = New Point(0, 164)
        tlyMain.Margin = New Padding(0)
        tlyMain.Name = "tlyMain"
        tlyMain.Padding = New Padding(8, 8, 8, 4)
        tlyMain.RowCount = 1
        tlyMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyMain.Size = New Size(1278, 524)
        tlyMain.TabIndex = 1
        '
        ' splMain: the operator drags the bar between the tree and the pages to resize them
        '
        splMain.Dock = DockStyle.Fill
        splMain.FixedPanel = FixedPanel.Panel1
        splMain.Location = New Point(8, 8)
        splMain.Margin = New Padding(0)
        splMain.Name = "splMain"
        splMain.Panel1.Controls.Add(tlyLeft)
        splMain.Panel1MinSize = 180
        splMain.Panel2.Controls.Add(pnlViews)
        splMain.Panel2MinSize = 400
        splMain.Size = New Size(1262, 512)
        splMain.SplitterDistance = 300
        splMain.SplitterWidth = 8
        splMain.TabIndex = 0
        tips.SetToolTipHeader(splMain, "Lățimea arborelui")
        tips.SetToolTipText(splMain, "Trage de bara dintre arbore și pagini ca să le lărgești sau să le îngustezi.")
        '
        ' tlyLeft: the mode bar glued on top of the tree
        '
        tlyLeft.AutoFitToTheme = False
        tlyLeft.ColumnCount = 1
        tlyLeft.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyLeft.Controls.Add(navMode, 0, 0)
        tlyLeft.Controls.Add(treeDb, 0, 1)
        tlyLeft.Dock = DockStyle.Fill
        tlyLeft.Location = New Point(0, 0)
        tlyLeft.Margin = New Padding(0)
        tlyLeft.Name = "tlyLeft"
        tlyLeft.RowCount = 2
        tlyLeft.RowStyles.Add(New RowStyle(SizeType.Absolute, 48F))
        tlyLeft.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyLeft.Size = New Size(292, 512)
        tlyLeft.TabIndex = 0
        '
        ' navMode: what the tree shows first: the databases (left) or the users (right)
        '
        KBotNavItem1.AutoSize = True
        KBotNavItem1.Key = "baze"
        KBotNavItem1.Text = "Baze de date"
        KBotNavItem2.Align = KBotNavAlign.Far
        KBotNavItem2.AutoSize = True
        KBotNavItem2.Key = "utilizatori"
        KBotNavItem2.Text = "Utilizatori"
        navMode.Dock = DockStyle.Fill
        navMode.IconSize = 0
        navMode.Items.Add(KBotNavItem1)
        navMode.Items.Add(KBotNavItem2)
        navMode.Location = New Point(0, 0)
        navMode.Margin = New Padding(0)
        navMode.Name = "navMode"
        navMode.Orientation = KBotNavOrientation.Horizontal
        navMode.SelectedKey = "baze"
        navMode.Size = New Size(292, 48)
        navMode.TabIndex = 0
        tips.SetToolTipHeader(navMode, "Ce arată arborele")
        tips.SetToolTipText(navMode, "Baze date: bazele primele, conturile lor dedesubt." & vbLf & "Utilizatori: conturile primele, bazele lor dedesubt.")
        '
        ' treeDb: databases and accounts, no tick boxes, search box always on top (code, name, accounts; no title above it)
        '
        treeDb.Dock = DockStyle.Fill
        treeDb.FooterCaption = "Reîncarcă"
        treeDb.FooterRightIconTooltip = "Reîncarcă" & vbLf & "Citește din nou bazele de date și conturile de pe server."
        treeDb.FooterVisible = True
        treeDb.HeaderVisible = False
        treeDb.ItemHeight = 22
        treeDb.Location = New Point(0, 48)
        treeDb.Margin = New Padding(0)
        treeDb.Name = "treeDb"
        treeDb.RootExpander = False
        treeDb.SearchDefaultText = "… cod, denumire sau cont (minim 3 caractere) …"
        treeDb.SearchShow = True
        treeDb.Size = New Size(292, 464)
        treeDb.TabIndex = 1
        '
        ' pnlViews
        '
        pnlViews.Controls.Add(viewCommands)
        pnlViews.Controls.Add(viewSync)
        pnlViews.Controls.Add(viewRights)
        pnlViews.Controls.Add(viewLogs)
        pnlViews.Controls.Add(viewAudit)
        pnlViews.Controls.Add(viewVisits)
        pnlViews.Controls.Add(viewServer)
        pnlViews.Controls.Add(viewBackups)
        pnlViews.Controls.Add(viewRequests)
        pnlViews.Controls.Add(viewPublish)
        pnlViews.Controls.Add(viewOnce)
        pnlViews.Controls.Add(viewSource)
        pnlViews.Controls.Add(viewTriggers)
        pnlViews.Controls.Add(viewProjectUnits)
        pnlViews.Controls.Add(viewLogin)
        pnlViews.Controls.Add(viewVerconReports)
        pnlViews.Controls.Add(viewVerconSfp)
        pnlViews.Controls.Add(viewMfImport)
        pnlViews.Controls.Add(viewInventoryCompare)
        pnlViews.Controls.Add(viewDemo)
        pnlViews.Controls.Add(viewLocalBackup)
        pnlViews.Controls.Add(viewMdHistory)
        pnlViews.Controls.Add(viewScripts)
        pnlViews.Controls.Add(viewReleaseNotes)
        pnlViews.Controls.Add(viewSchemaGraph)
        pnlViews.Controls.Add(viewSchemaHistory)
        pnlViews.Controls.Add(viewDbBrowser)
        pnlViews.Controls.Add(viewMulti)
        pnlViews.Controls.Add(p_viewApplicationSql)
        pnlViews.Controls.Add(navQuery)
        '
        ' navQuery: the two pages of «Interogări pe baze»; shown only while one of them is on screen
        '
        KBotNavItem3.AutoSize = True
        KBotNavItem3.Image = AdminIcons.Get("sql")
        KBotNavItem3.Key = "interogari-baze"
        KBotNavItem3.Text = "SQL"
        KBotNavItem4.AutoSize = True
        KBotNavItem4.Image = AdminIcons.Get("python")
        KBotNavItem4.Key = "interogari-aplicatii"
        KBotNavItem4.Text = "PYTHON"
        navQuery.Dock = DockStyle.Top
        navQuery.Items.Add(KBotNavItem3)
        navQuery.Items.Add(KBotNavItem4)
        navQuery.Location = New Point(0, 0)
        navQuery.Margin = New Padding(0)
        navQuery.Name = "navQuery"
        navQuery.Orientation = KBotNavOrientation.Horizontal
        navQuery.SelectedKey = "interogari-baze"
        navQuery.Size = New Size(962, 48)
        navQuery.TabIndex = 42
        navQuery.Visible = False
        viewMulti.Dock = DockStyle.Fill
        viewMulti.Location = New Point(0, 0)
        viewMulti.Margin = New Padding(0)
        viewMulti.Name = "viewMulti"
        viewMulti.Size = New Size(962, 512)
        viewMulti.TabIndex = 43
        viewMulti.Visible = False
        p_viewApplicationSql.Dock = DockStyle.Fill
        p_viewApplicationSql.Location = New Point(0, 0)
        p_viewApplicationSql.Margin = New Padding(0)
        p_viewApplicationSql.Name = "p_viewApplicationSql"
        p_viewApplicationSql.Size = New Size(962, 512)
        p_viewApplicationSql.TabIndex = 44
        p_viewApplicationSql.Visible = False
        viewDbBrowser.Dock = DockStyle.Fill
        viewDbBrowser.Visible = False
        viewSchemaHistory.Dock = DockStyle.Fill
        viewSchemaHistory.Visible = False
        viewSchemaGraph.Dock = DockStyle.Fill
        viewSchemaGraph.Visible = False
        viewScripts.Dock = DockStyle.Fill
        viewScripts.Visible = False
        viewReleaseNotes.Dock = DockStyle.Fill
        viewReleaseNotes.Visible = False
        viewMdHistory.Dock = DockStyle.Fill
        viewMdHistory.Visible = False
        viewLocalBackup.Dock = DockStyle.Fill
        viewLocalBackup.Visible = False
        viewDemo.Dock = DockStyle.Fill
        viewDemo.Visible = False
        viewVerconReports.Dock = DockStyle.Fill
        viewVerconReports.Visible = False
        viewVerconSfp.Dock = DockStyle.Fill
        viewVerconSfp.Visible = False
        viewMfImport.Dock = DockStyle.Fill
        viewMfImport.Visible = False
        viewInventoryCompare.Dock = DockStyle.Fill
        viewInventoryCompare.Visible = False
        pnlViews.Dock = DockStyle.Fill
        pnlViews.Location = New Point(0, 0)
        pnlViews.Margin = New Padding(0)
        pnlViews.Name = "pnlViews"
        pnlViews.Size = New Size(962, 512)
        pnlViews.TabIndex = 1
        pnlViews.Tag = "Card"
        '
        ' viewCommands
        '
        viewCommands.Dock = DockStyle.Fill
        viewCommands.Location = New Point(0, 0)
        viewCommands.Margin = New Padding(0)
        viewCommands.Name = "viewCommands"
        viewCommands.Size = New Size(962, 512)
        viewCommands.TabIndex = 0
        viewCommands.Visible = False
        '
        ' viewSync
        '
        viewSync.Dock = DockStyle.Fill
        viewSync.Location = New Point(0, 0)
        viewSync.Margin = New Padding(0)
        viewSync.Name = "viewSync"
        viewSync.Size = New Size(962, 512)
        viewSync.TabIndex = 2
        viewSync.Visible = False
        '
        ' viewRights
        '
        viewRights.Dock = DockStyle.Fill
        viewRights.Location = New Point(0, 0)
        viewRights.Margin = New Padding(0)
        viewRights.Name = "viewRights"
        viewRights.Size = New Size(962, 512)
        viewRights.TabIndex = 3
        viewRights.Visible = False
        '
        ' viewLogs
        '
        viewLogs.Dock = DockStyle.Fill
        viewLogs.Location = New Point(0, 0)
        viewLogs.Margin = New Padding(0)
        viewLogs.Name = "viewLogs"
        viewLogs.Size = New Size(962, 512)
        viewLogs.TabIndex = 4
        viewLogs.Visible = False
        '
        ' viewAudit
        '
        viewAudit.Dock = DockStyle.Fill
        viewAudit.Location = New Point(0, 0)
        viewAudit.Margin = New Padding(0)
        viewAudit.Name = "viewAudit"
        viewAudit.Size = New Size(962, 512)
        viewAudit.TabIndex = 5
        viewAudit.Visible = False
        '
        ' viewVisits
        '
        viewVisits.Dock = DockStyle.Fill
        viewVisits.Location = New Point(0, 0)
        viewVisits.Margin = New Padding(0)
        viewVisits.Name = "viewVisits"
        viewVisits.Size = New Size(962, 512)
        viewVisits.TabIndex = 6
        viewVisits.Visible = False
        '
        ' viewServer
        '
        viewServer.Dock = DockStyle.Fill
        viewServer.Location = New Point(0, 0)
        viewServer.Margin = New Padding(0)
        viewServer.Name = "viewServer"
        viewServer.Size = New Size(962, 512)
        viewServer.TabIndex = 7
        viewServer.Visible = False
        '
        ' viewBackups
        '
        viewBackups.Dock = DockStyle.Fill
        viewBackups.Location = New Point(0, 0)
        viewBackups.Margin = New Padding(0)
        viewBackups.Name = "viewBackups"
        viewBackups.Size = New Size(962, 512)
        viewBackups.TabIndex = 8
        viewBackups.Visible = False
        '
        ' viewRequests
        '
        viewRequests.Dock = DockStyle.Fill
        viewRequests.Location = New Point(0, 0)
        viewRequests.Margin = New Padding(0)
        viewRequests.Name = "viewRequests"
        viewRequests.Size = New Size(962, 512)
        viewRequests.TabIndex = 9
        viewRequests.Visible = False
        '
        ' viewPublish
        '
        viewPublish.Dock = DockStyle.Fill
        viewPublish.Location = New Point(0, 0)
        viewPublish.Margin = New Padding(0)
        viewPublish.Name = "viewPublish"
        viewPublish.Size = New Size(962, 512)
        viewPublish.TabIndex = 10
        viewPublish.Visible = False
        '
        ' viewOnce
        '
        viewOnce.Dock = DockStyle.Fill
        viewOnce.Location = New Point(0, 0)
        viewOnce.Margin = New Padding(0)
        viewOnce.Name = "viewOnce"
        viewOnce.Size = New Size(962, 512)
        viewOnce.TabIndex = 11
        viewOnce.Visible = False
        '
        ' viewSource
        '
        viewSource.Dock = DockStyle.Fill
        viewSource.Location = New Point(0, 0)
        viewSource.Margin = New Padding(0)
        viewSource.Name = "viewSource"
        viewSource.Size = New Size(962, 512)
        viewSource.TabIndex = 40
        viewSource.Visible = False
        '
        ' viewTriggers
        '
        viewTriggers.Dock = DockStyle.Fill
        viewTriggers.Location = New Point(0, 0)
        viewTriggers.Margin = New Padding(0)
        viewTriggers.Name = "viewTriggers"
        viewTriggers.Size = New Size(962, 512)
        viewTriggers.TabIndex = 41
        viewTriggers.Visible = False
        '
        ' viewProjectUnits
        '
        viewProjectUnits.Dock = DockStyle.Fill
        viewProjectUnits.Location = New Point(0, 0)
        viewProjectUnits.Margin = New Padding(0)
        viewProjectUnits.Name = "viewProjectUnits"
        viewProjectUnits.Size = New Size(962, 512)
        viewProjectUnits.TabIndex = 42
        viewProjectUnits.Visible = False
        '
        ' viewLogin
        '
        viewLogin.Dock = DockStyle.Fill
        viewLogin.Location = New Point(0, 0)
        viewLogin.Margin = New Padding(0)
        viewLogin.Name = "viewLogin"
        viewLogin.Size = New Size(962, 512)
        viewLogin.TabIndex = 12
        viewLogin.Visible = False
        '
        ' notify
        '
        notify.ContextMenuStrip = mnuTray
        notify.Text = "KBotAdmin"
        '
        ' mnuTray
        '
        mnuTray.Items.AddRange(New ToolStripItem() {mnuShow, mnuExit})
        mnuTray.Name = "mnuTray"
        mnuTray.Size = New Size(180, 52)
        '
        ' mnuShow
        '
        mnuShow.Name = "mnuShow"
        mnuShow.Size = New Size(179, 24)
        mnuShow.Text = "Afișează fereastra"
        '
        ' mnuExit
        '
        mnuExit.Name = "mnuExit"
        mnuExit.Size = New Size(179, 24)
        mnuExit.Text = "Închide"
        '
        ' MainForm
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1500, 760)
        Controls.Add(pnlRoot)
        FormBorderStyle = FormBorderStyle.None
        MinimumSize = New Size(1000, 640)
        Name = "MainForm"
        Padding = New Padding(1, 2, 1, 2)
        StartPosition = FormStartPosition.CenterScreen
        Text = "KBotAdmin"
        WindowState = FormWindowState.Maximized
        CType(navMode, ComponentModel.ISupportInitialize).EndInit()
        CType(navQuery, ComponentModel.ISupportInitialize).EndInit()
        pnlRoot.ResumeLayout(False)
        pnlStatus.ResumeLayout(False)
        tlyMain.ResumeLayout(False)
        splMain.Panel1.ResumeLayout(False)
        splMain.Panel2.ResumeLayout(False)
        CType(splMain, ComponentModel.ISupportInitialize).EndInit()
        splMain.ResumeLayout(False)
        tlyLeft.ResumeLayout(False)
        pnlViews.ResumeLayout(False)
        mnuTray.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents pnlRoot As Panel
    Friend WithEvents capBar As KBotCaptionBar
    Friend WithEvents ribbon As KBotRibbon
    Friend WithEvents pnlStatus As Panel
    Friend WithEvents busy As KBotBusyBar
    Friend WithEvents lblStatus As Label
    Friend WithEvents tlyMain As KBotTableLayoutPanel
    Friend WithEvents splMain As SplitContainer
    Friend WithEvents tlyLeft As KBotTableLayoutPanel
    Friend WithEvents navMode As KBotNavList
    Friend WithEvents treeDb As AdvancedTreeControl
    Friend WithEvents pnlViews As Panel
    Friend WithEvents viewCommands As CommandsView
    Friend WithEvents viewSync As SyncView
    Friend WithEvents viewRights As RightsView
    Friend WithEvents viewLogs As LogsView
    Friend WithEvents viewAudit As AuditView
    Friend WithEvents viewVisits As VisitsView
    Friend WithEvents viewServer As ServerView
    Friend WithEvents viewBackups As BackupsView
    Friend WithEvents viewRequests As RequestsView
    Friend WithEvents notify As NotifyIcon
    Friend WithEvents mnuTray As ContextMenuStrip
    Friend WithEvents mnuShow As ToolStripMenuItem
    Friend WithEvents mnuExit As ToolStripMenuItem
    Friend WithEvents viewPublish As PushFilesView
    Friend WithEvents viewOnce As OnceQueryView
    Friend WithEvents viewSource As SourceQueryView
    Friend WithEvents viewTriggers As TriggersView
    Friend WithEvents viewProjectUnits As ProjectUnitsView
    Friend WithEvents viewLogin As LoginResetView
    Friend WithEvents viewVerconReports As VerconReportsView
    Friend WithEvents viewVerconSfp As VerconSfpView
    Friend WithEvents viewMfImport As MfImportView
    Friend WithEvents viewInventoryCompare As InventoryCompareView
    Friend WithEvents viewDemo As DemoCloneView
    Friend WithEvents viewLocalBackup As LocalBackupView
    Friend WithEvents viewMdHistory As MdHistoryView
    Friend WithEvents viewScripts As ScriptsView
    Friend viewReleaseNotes As ReleaseNotesView
    Friend WithEvents viewSchemaGraph As SchemaGraphView
    Friend WithEvents viewSchemaHistory As SchemaHistoryView
    Friend WithEvents viewDbBrowser As DbBrowserView
    Friend WithEvents viewMulti As MultiQueryView
    Friend WithEvents navQuery As KBotNavList
    Friend p_viewApplicationSql As ApplicationSqlView
End Class
