# SLICE-0113 / 0114-20 — Pagini, ferestre modale și maximizare

Istoric 13–17.10.2026. 0113-01 înlocuiește regula inițială „toate machetele ca pagini, una câte una” cu pagini păstrate deschise și editoare modale; runda 2 scoate modalele din istoric. 0114-20 păstrează cele trei runde ale corecției de maximizare și baza comună KBotModalForm. Probele operatorului în KBOT_TEST preced implementările corective nevăzute pe ecran.

[0113 — arhitectura inițială](#slice-0113) · [0113-01 — pagini, Adobe și stivă](#slice-0113-01) · [0114-20 — cele trei runde modale](#slice-0114-20)

## SLICE-0113 - Fereastra principala AvacontMain si machetele ca pagini (13.10.2026) <a id="slice-0113"></a>

Construit si probat in copia `KBOT_TEST`, adus in `KBOT\src` la 13.10.2026 (~17:15); istoria rundelor e in `KBOT_TEST\MERGE_NOTES.md` (sectiunile 1, 2, 3b, 3c, 3d, 3i). Felie inregistrata dupa unire, ca lucru deja facut. Feliile surori ale aceleiasi arhitecturi: 0114 (ribbon), 0115 (Acasa + panoul lateral), 0116 (registrul de machete), 0117 (actiuni recente), 0118 (Jurnal / Istoric versiuni ca machete), 0119 (E-Factura pe ribbon), 0120 (randul de jos din editorul DDF).

### Ce s-a schimbat si de ce
1. **Fereastra principala noua, `AvacontMain`** (`KBotShellForm`): sus bara de titlu si bara de ocupat (aceleasi instante ale lui `KbotForm`, mutate la rulare prin `KbotForm.TakeHeader`, ca `Handles capBar...` sa mearga in continuare), apoi ribbonul (0114), in stanga panoul lateral (0115), restul = zona de pagini `pnlHost`. `Program.vb` porneste `AvacontMain` in loc de `KbotForm`.
2. **Lista angajamentelor (`KbotForm`) e gazduita**: `PrepareForHosting` (fara chenar, `TopLevel = False`, `Dock = Fill`, `AutoFitToTheme = False`, randul MENIU `pnlHeader` ascuns). Se incarca in spate la pornire (`OnShown`: `_kbot.Show()` sub pagina Acasa), deci selectoarele, arborele, banda FOREXE pornesc ca inainte. `KbotForm.OnLoad` maximizeaza doar cand nu e gazduit.
3. **Decizie: toate machetele se deschid ca pagini, una cate una** (`AvacontMain.ShowPage`, `ShowPageAndWaitAsync`, `ShowMachetaAsync`). Extrase, Grupe, Setari, Clasificatii, Parteneri, editoarele DDF / ORD, legaturile receptiilor (`AsociereForm`), operatiunile necorelate (`CabNoteForm`), E-Factura Vanzare / Cumparare, graficul rezervarilor, asocierea partenerilor din Sumar, catalogul de mesaje (Debug). Apelurile `ShowDialog` au devenit `Await ShowMachetaAsync(...)`: codul de dupa inchidere ruleaza exact ca inainte (citeste `SAuSalvatModificari`). Fara fereastra principala (bancul Debug) totul ramane dialog, ca inainte. **Raman ferestre separate / dialoguri:** casetele mici (alegeri, confirmari, file pickers, `OrdZiuaForm`, `CabNoteReceiptForm`, dialogurile din editoare, «Conturi Unitate», «Date Unitate», tokenul ANAF, sincronizarea facturilor primite), ferestrele de monitorizare (consola FOREXE, istoric FOREXE, coada robotului, informatii interne), `LoginForm`, `DirectorForm`, fereastra de ajutor deschisa cu F1.
4. **Titlul paginii** trece in bara de titlu a ferestrei principale (bara de titlu proprie a paginii se ascunde, `HidePageTitleBar`); la inchiderea paginii revine titlul de dinainte.
5. **Machetele si-au pierdut butoanele proprii de inchidere** (`HideCloseButtons`: `btnInchide`, `btnIesire`, `btnClose`; plus `btnRenunta` la `DdfEditForm` / `OrdEditForm` / `AsociereForm`). Se inchid din butonul «Inchide» al ribbonului (0114); **Esc** inchide in continuare (ascultat pe forma cand butonul de anulare a fost ascuns). «Renunta» al unui nomenclator sau al unei facturi ramane (anuleaza o editare, nu inchide). Inchiderea pastreaza intrebarile fiecarei machete despre modificarile nesalvate (`FormClosing` al ei); o macheta care refuza inchiderea opreste si deschiderea celei noi.
6. **Pornire marita o singura data** (`AppSettings.FullScreenOffered`): la prima pornire dupa schimbare, `StartMaximized` se pune pe True si fereastra porneste marita; apoi bifa e a operatorului.
7. **Adobe / Office gazduite**: `FindForm()` -> `TopLevelForm()` (`KBot.Controls/Adobe/AdobeTopForm.vb`, 13 locuri in 6 fisiere Adobe + `OfficeDocumentHost.vb`): fereastra de sus, nu primul `Form` din lant. Remediaza Ctrl+H, activarea si inchiderea cand lista angajamentelor e gazduita.
8. `HelpService.ShowHelpMenu`: proprietarul popup-ului «?» = fereastra de sus (`TopLevelControl`), fiindca o pagina gazduita nu e fereastra de sus.

### Fisiere
NOU: `src/KBot.App/AvacontMain.vb` + `.Designer.vb` (partea de pagini; ribbonul si panoul sunt in 0114 / 0115), `src/KBot.App/KbotForm.Host.vb` (`HostForm`, `TakeHeader`, `PrepareForHosting`), `src/KBot.Controls/Adobe/AdobeTopForm.vb`. Modificate: `KBot.App/Program.vb`, `KbotForm.vb`, `KbotForm.Chrome.vb`, `KbotForm.HelpCapture.vb`, `KbotForm.Extrase.vb`, `KbotForm.Grupe.vb`, `KbotForm.Ddf.vb`, `KbotForm.Ord.vb`, `KbotForm.Receptii.vb`, `KbotForm.Ingest.vb`, `KbotForm.MessageCatalog.vb`, `Views/SumarView.vb`, `Views/RezervariView.vb`, `Setari/SetariForm.vb` (`ShowFor`: pagina cand e gazduit), `Help/HelpService.vb` (proprietarul popup-ului); `KBot.Common/AppSettings.vb` (`FullScreenOffered` + DTO); `KBot.Controls/Adobe/AcroPdfViewer.vb`, `AcroPdfViewer.CheckLog.vb`, `.LightWatch.vb`, `.ReadMode.vb`, `.SaveTrap.vb`, `.Watch.vb`, `AdobeReaderHost.vb`, `KBot.Controls/Office/OfficeDocumentHost.vb`.

### Teste / verificare
- Dupa unire (MERGE_NOTES, «UNIT in KBOT»): `dotnet build KBot.sln` 0 erori, 0 avertismente. `dotnet test`: 99 teste picate, aceleasi ca pe codul de dinainte (mediu / cai), deci niciunul nou. Rulate de operator, nu in aceasta sesiune.
- Probat pe ecran de operator in `KBOT_TEST`; in `KBOT` nimic rulat in aceasta sesiune.

### Neverificat / amanat
- **Turul initial de ajutor nu mai porneste**: `PornesteTurulInitial` verifica `Visible`, iar shell-ul e ascuns la pornire (Acasa e pe ecran); turul e si ancorat pe `btnMeniu`, ascuns. De reparat separat (Open threads 0113).
- `menuNou` / `btnMeniu` raman in `KbotForm`, doar ascunse: ribbonul le copiaza starea si ruleaza aceleasi handlere. Sterse doar la cererea operatorului.
- FileVersion pentru `KBot.App`, `KBot.Common`, `KBot.Controls` nebumpate (de facut separat).
- `KbotForm` gazduit nu mai creste fereastra cand tema cere fonturi mai mari (`AutoFitToTheme = False`).
- Ajutorul: 0000-69 (machete ca pagini, fara butoane de inchidere).

## SLICE-0113-01 - Pages stay open; editors and answer-windows are modal windows again (16.10.2026) <a id="slice-0113-01"></a>

Corrective of 0113 (operator, 16.10.2026): "toate machetele ca pagini, una cate una" was too much. Two kinds of macheta now.

### What changed and why

1. **Pages stay open.** `AvacontMain` keeps a list of open pages (`_pages`, most recently used last) instead of one `_page`. `ShowPage` no longer closes the page on screen: it puts it away (hidden, still open, what the operator typed stays) and shows the new one; a page that is open already comes back to the front. Pages: Extrase de cont, Clasificatii, Parteneri, Setari, Jurnal, Istoric versiuni, Ajutor, E-Factura Vanzare / Cumparare.
   - `ShowShell` / `ShowHome` no longer close the page on screen either (they hide it); both always return True now.
   - A page that closes while on screen is replaced by the page used before it (`Page_FormClosed`), else by the base with the caption it had. A page closed while put away changes nothing on screen.
   - `OnFormClosing` brings every open page to the front, most recently used first, and closes it, so each one's own question about unsaved changes is seen; one that refuses cancels the closing of the application.
   - `FindPage(Of T)` (used by `SetariForm.ShowFor`), per-page caption bars in `_pageBars`.
   - `Activate()` on an open Extrase / Clasificatii / Parteneri form (a no-op on a hidden hosted page) became `ShowMachetaPage(...)`.
2. **Modal windows are real windows.** DDF / ORD editors, `AsociereForm` (both openers), `CabNoteForm` (Operatiuni necorelate), `GraficRezervariForm`, `MessageCatalogForm` (Debug) and, by its own code (it awaited the close and read `Modificat`), `GrupeForm`: `ShowMachetaAsync` is replaced by `ShowModalAsync` (`AvacontMain.ShowModalAsync`, `KbotForm.ShowModalAsync`) = `ShowDialog(AvacontMain)`: their own caption bar and buttons (not hosted, so `PrepareHosted` / `HideCloseButtons` do not touch them), `StartPosition = CenterParent` on the main window (may cover the side panel), size cut down to the work area (`pnlHost`) minus a 16 px margin (`FitModal`: `MaximumSize`/`MinimumSize`/`Size`). They do not touch `_pages`: when one closes the pages are as they were. The history still records them (`_registry.Note`); `ShowPageAndWaitAsync` and the hosted-modal path are gone.
3. **Adobe is closed before anything covers it** (`IPutAway`, new in `KBot.Common/Machete`). `AvacontMain.PutAwayFront` is called by `PutFrontAway` (new page, page brought back, base switched) and by `ShowModal` (any modal window). It puts away what is on screen: the shell -> `KbotForm.PutAway` -> the active view; a page -> its `IPutAway`. Each implementation moves the **navigation bar's selection** to a tab without a PDF (the bar is never hidden) and lets the documents go (`ReleaseDocument` = `ReaderHostPreview.Clear`, which detaches the host and clears Adobe; the local-copy deletion stays off, `LocalCopyDeleteEnabled = False`):
   | Holder | Moves to | Releases |
   |---|---|---|
   | `DdfView` | `previzualizare` (only when `document` is selected and it is not the print list) | all pages |
   | `OrdView` | `vizualizare` (same rule) | all pages |
   | `NoteCabView` | `vizualizare` (from `document` / `recipisa`) | all pages |
   | `EFacturaView` -> `PrimiteView` | `linii` (from `pdf`) | `pgPdf` |
   | `PrimiteForm` -> `PrimiteView` | same | same |
   | `FacturiForm` | `generale` (from `pdf` / `anaf` / `eroare`) | `pgPdf`, `pgAnaf`, `pgEroare` |
   A failure is logged and does not stop the navigation (`PutAwayFront` catches; the implementations log and rethrow).
   Coming back, the operator is on that tab and picks the PDF tab: the page remounts (`Stamp` / `_shownPath` were reset).

4. **Round 2 (operator, 16.10.2026): «Machete deschise» is a stack.**
   - The modal windows are **not in the history**: `MachetaType` got `InHistory` (default True; False for DDF / ORD editor, Asocieri, Operatiuni necorelate, Grafic, Grupe, Mesaje); `MachetaRegistry.Note` / `OpenAsync` skip those types; `ShowModal` no longer notes anything.
   - `MachetaEntry.IsOpen`; `MachetaHistory` keeps the OPEN entries first, in the order they were opened. An open entry never moves (asking for an open page again only refreshes its title); a new open entry goes after the last open one.
   - A page that closes goes to the END of the list as a closed entry (`MachetaHistory.MarkClosed`, from `Page_FormClosed` through `MachetaRegistry.NoteClosed`; `AvacontMain._pageRefs` remembers each page's reference). Opened again, it leaves the tail and takes its place after the last open one. A page re-asked under another reference (another year) closes the old line.
   - Capacity stays 10 lines: over the limit the CLOSED entries leave, the one closed longest ago first (`TrimClosed`); open ones are never dropped (more than 10 open are all kept). Entries loaded from a store start closed.
   - The list of angajamente (shell) is a macheta that is open while it is the base: `SwitchBase` notes it open / closed. The views of the shell (`view.*`) are NOT in the history (operator, 16.10.2026: only the pages and the list of angajamente stay): their types are registered with `InHistory = False` (`NoteViewOpened` and `OpenAsync` skip them); the reopen code of a view stays registered ("old paths stay").
   - `KBotSidePanelRow.Italic` (new, Line style) and `FillMachete`: closed lines in italics; tooltips «Deschisă…» / «Închisă…».

### Files touched
NEW: `src/KBot.Common/Machete/IPutAway.vb`. Round 2: `KBot.Common/Machete/MachetaRef.vb` (`InHistory`, `IsOpen`), `MachetaRegistry.vb`, `MachetaHistory.vb`; `KBot.Controls/SidePanel/KBotSidePanelItems.vb` + `KBotSidePanel.vb` (`Italic`); `AvacontMain.Sidebar.vb`; `KbotForm.Machete.vb` (types flagged out of the history). `src/KBot.App/AvacontMain.vb` (pages list, `OpenNewPage`, `MakeFront`, `PutFrontAway`, `PutAwayFront`, `ShowModalAsync`, `ShowModal`, `FitModal`, `SwitchBase`, `Page_FormClosed`, `OnFormClosing`, caption), `KbotForm.Machete.vb` (`ShowModalAsync`, header), `KbotForm.Views.vb` (`PutAway`), `KbotForm.Ddf.vb`, `KbotForm.Ord.vb`, `KbotForm.Receptii.vb`, `KbotForm.Ingest.vb`, `KbotForm.CabNotes.vb`, `KbotForm.MessageCatalog.vb`, `Views/RezervariView.vb` (renamed call), `KbotForm.Grupe.vb` (modal), `KbotForm.Extrase.vb`, `KbotForm.Nomenclatoare.vb` (back to front), `Setari/SetariForm.vb`. `Views/DdfView.vb`, `Views/OrdView.vb`, `Views/NoteCabView.vb`, `Views/EFactura/EFacturaView.vb` (`IPutAway`). `src/KBot.EFactura/Views/Primite/PrimiteView.vb`, `Forms/PrimiteForm.vb`, `FacturiForm.vb`, `FacturiForm.Pdf.vb` (`IPutAway`). Help: see [0000-86](SLICE-0000-69-ajutor-machete-ca-pagini.md#slice-0000-86).

### Test results
`dotnet build src\KBot.App\KBot.App.vbproj`: 0 errors, 0 warnings (before the help edits; help edits do not touch code). No tests written or run (project rule). **Nothing was run or seen on screen.**

### Unverified / deferred
- **Everything on screen**: switching between open pages, the caption, the ribbon buttons («Inchide», page buttons), the sizes and the centring of the modal windows, the cut-down size when the designer size is bigger than the work area (and the operator's text-size zoom, which can still enlarge a window past `MaximumSize`).
- **Adobe really closing** on `PutAway`: it rests on `ReaderHostPreview.Clear` detaching the host; whether the Adobe process of K-BOT ends, and how the shared Acrobat broker behaves when a modal editor opens right after, was not observed.
- A modal opened while another modal is open (the robot queue opens `AsociereForm` on its own): owner is the main window, not the first modal. Not tried.
- A running job in a put-away page (E-Factura sync, a download) keeps running while hidden; nothing tells the operator.
- **Year / unit change with pages open**: open pages are not refreshed or closed (e.g. Clasificatii holds the old year). Decision needed.
- Round 2 not seen on screen: the order of the stack, the italics, the trimming at 10. The shell line is open only while the shell is the base.
- Assumptions to confirm: `GrupeForm` is modal (its code awaited the close); Setari and Ajutor stay pages; closing a page brings back the page used before it (not the base).
- The side panel's «Machete deschise» is still the history (not "open now"); a history row of a modal reopens the angajament view, not the modal. The `DdfEditForm` / `OrdEditForm` / `AsociereForm` branch of `HideCloseButtons` is now unused (kept, "old paths stay").
- Tours / tutorials not re-walked (the `tur-ddf-editor` `btnRenunta` stale note of 0113 is now void: the button is back).

## SLICE-0114-20 - Modal windows maximise inside the area of the pages, not at the screen corner (operator report) (17.10.2026) <a id="slice-0114-20"></a>

### What changed and why
A modal window (e.g. «Legaturile receptiilor») opens with `MaximumSize` = the opening size (area of the pages minus a margin). Maximised, Windows put it at the monitor's work-area corner and cut the size to that `MaximumSize`: right size, wrong place. `AvacontMain.FitModal` now sets `MaximumSize` to the whole area of the pages (`pnlHost`, under the ribbon, beside the side panel; a smaller `MaximumSize` of the form itself still wins) and `MaximizedBounds` to that rectangle relative to the monitor (`KBotThemedForm.SetMaximizedBounds`, new public method, because `Form.MaximizedBounds` is Protected). The opening size is unchanged (margin all round).

### Files touched
`src/KBot.App/AvacontMain.vb` (`FitModal`), `src/KBot.Theming/KBotThemedForm.vb` (`SetMaximizedBounds`, `HasMaximizedBounds`), `src/KBot.Theming/Interop/NativeMethods.vb` (`ApplyMinMaxInfo`), `src/KBot.Theming/KBotModalForm.vb` (new) and the Designer base of the seven modal forms.

Second round (operator: «nu pare ca s-a schimbat NIMIC», DDF editor): the editors (DDF, ORD, chart, groups...) are `KBotShellForm`, whose `WM_GETMINMAXINFO` handler replaced the maximised place with the monitor work area after WinForms had written `MaximizedBounds`. `ApplyMinMaxInfo` now leaves the message alone when the form has maximised bounds. The first round only fixed the windows based on `KBotThemedForm` (e.g. «Legaturile receptiilor»). 

### Test results
`dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. Nothing run, nothing seen on screen.

### Unverified / deferred
- Not seen on screen: the maximised position on the main monitor and on a second monitor (`ptMaxPosition` is taken as relative to the monitor's corner, as `NativeMethods.ApplyMinMaxInfo` already does).
- A modal window dragged to another monitor keeps the bounds of the monitor of the main window.
- The operator wrote «fara right-panel»; read as the area of the pages (`pnlHost`), which already leaves out the side panel.
- A modal window can now also be dragged larger than the opening size, up to the area of the pages.

### Third round: one type for every modal window (operator: «TOATE machetele popup modal TREBUIE sa fie acelasi TIP»)
New `KBot.Theming/KBotModalForm` (inherits `KBotShellForm`): the base of every window opened through `AvacontMain.ShowModalAsync`. Moved onto it: `DdfEditForm`, `OrdEditForm`, `GrupeForm`, `GraficRezervariForm` (were `KBotShellForm`) and `AsociereForm`, `CabNoteForm`, `DevHarness.MessageCatalogForm` (were `KBotThemedForm`, so they had no resize band and no maximise handler). `ShowModalAsync` / `ShowModal` / `FitModal` now take a `KBotModalForm`, so a modal window of another type no longer compiles. Whole solution builds: 0 warnings, 0 errors. Not seen on screen: the resize band now present on «Legaturile receptiilor» and the CAB notes window.

Trasabilitate ajutor: 0113 → 0000-69; 0113-01 → 0000-86; 0114-20 → 0000-92; 0113-02 → 0000-187; 0113-05 → 0000-198.

## SLICE-0113-02 - The right end of the ribbon works while a modal window is open (27.11.2026) <a id="slice-0113-02"></a>

### What changed and why
Operator request: the custom popup windows get the right end of the ribbon, and only that. Active: the window's own buttons and «Inchide». Alt+F4, Ctrl+Tab and F1 must not close the main window or change the page under the popup.

1. **`ShowDialog` stays** (callers still wait for the window and read it afterwards). The modal code moved from `AvacontMain.vb` to the new partial `AvacontMain.Modal.vb`.
2. **Lock.** Once the window is up (`Shown`, and again on `Activated` after a dialog of its own), every direct child of the main window except the ribbon is disabled with the Windows flag and the main window is enabled. Undone when the last modal window closes.
3. **Ribbon.** New run-time property `KBotRibbon.RightEndOnly`: tabs, their groups and the fold chevron are inert. `AvacontMain` empties the form group, shows in the view group only the buttons of a modal window that implements `IViewRibbon`, keeps «Inchide» (closes the modal window) and dims «Istoric». A click is ignored while the modal window has a dialog of its own on top. A folded ribbon is unfolded only for a window with buttons of its own, and that is not saved in the settings.
4. **Main window under a modal one.** `WndProc`: a click does not activate it, no resize band, `SC_CLOSE` / `SC_MOVE` / `SC_SIZE` / `SC_MAXIMIZE` ignored. A message filter drops every key aimed at it. The Ctrl+Tab switcher stands aside. F1 aimed at it asks help for the modal window (`AvacontMain.HelpOrigin`, used by `HelpKeyFilter`).
5. **No popup has ribbon buttons yet.** To give one: the button in the designer of `AvacontMain` (view group), its key in `ViewGroupKeys`, and `IViewRibbon` on the window. Today every popup shows only «Inchide».

### Files touched
NEW: `src/KBot.App/Avacont/AvacontMain.Modal.vb`. Changed: `AvacontMain.vb`, `AvacontMain.Switcher.vb`, `KBot.App.vbproj`, `Help/HelpService.vb`, `Views/Comune/IViewRibbon.vb` (comment), `KBot.Controls/Ribbon/KBotRibbon.vb`. Help: [0000-187](SLICE-0000-187-ajutor-ribbon-sub-ferestre.md).

### Test results
`dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. No tests written or run (project rule). **Nothing run, nothing seen on screen.**

### Unverified / deferred
- Everything on screen: clicking the ribbon with the popup keeping the keyboard, «Inchide», the blocked areas, a popup opened over another popup (the robot queue opens `AsociereForm`), a message box or file picker over a popup, the docked FOREXE browser under a popup, the application brought back from the background.
- «Inchide» closes as the X of the popup does; an editor busy saving with its own buttons disabled is not guarded beyond what its `FormClosing` already does.
- `KBot.Controls` / `KBot.App` FileVersion not bumped by this slice.

## SLICE-0113-03 - A modal window opens centred under the ribbon (28.11.2026) <a id="slice-0113-03"></a>

### What changed and why
Operator request: on a short main window a popup centred on it covered the ribbon. Every popup is now centred in the space under the ribbon (full width of the main window), also when there would be room to centre it on the whole window; taller than that space, it starts right under the ribbon. A popup taller than the space is cut down with half the former margin above and below.

- The ribbon is measured as it stands while the popup is open: `FitModal` runs after `BeginModal`, which unfolds a folded ribbon for a window with ribbon buttons. Decision (operator, 28.11.2026): unfolding stays only for those windows; all popups are expected to get buttons.
- `FitModal` calls `KBotModalForm.SetOpeningPlace` (was `StartPosition = CenterParent`); the window places itself at the end of `OnLoad`, when its size is final.

### Files touched
`src/KBot.Theming/KBotModalForm.vb`, `src/KBot.App/Avacont/AvacontMain.Modal.vb`.

### Test results
`dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. No tests written or run (project rule). **Nothing run, nothing seen on screen.**

### Unverified / deferred
- On screen: a short window, a folded ribbon, a second monitor, a popup over a popup.
- A popup that the text-size zoom or the theme fit makes taller than the space under the ribbon runs past the bottom (size not changed by this slice).
- Help not updated: `HelpContent/contabil/fereastra.md`, «Pagini și ferestre» still says the popup opens in the middle of the main window (needs a 0000 sub-slice from the operator).

## SLICE-0113-04 - The blocked part of the ribbon is drawn faded under a modal window (28.11.2026) <a id="slice-0113-04"></a>

### What changed and why
Operator request: while a popup is open, the ribbon's elements should look disabled (icons without colour), except the ones at the right end, which belong to the open window. Slice 0113-02 made them inert but drew them as usual.

- While `KBotRibbon.RightEndOnly` is set: tab names, the accent line of the active tab, the fold chevron, and the buttons and captions of the tab's groups are drawn in the disabled colour taken 35% into the background; their icons are grey and see-through.
- The group of the view, the group of the form and the large pinned «Inchide» are drawn as before. A button of the right groups that the window itself dims keeps the ordinary disabled look (coloured, see-through).
- A pinned button switched off at that time («Istoric») is drawn like the blocked part.
- The fields (combo, text box) of the tab's groups were already disabled by 0113-02; they keep their own disabled look.
- The operator's name at the right of the tab strip is not a control and is unchanged.

### Files touched
`src/KBot.Controls/Ribbon/KBotRibbon.vb`; help [0000-193](SLICE-0000-193-ajutor-ribbon-estompat-sub-ferestre.md).

### Test results
`dotnet build src/KBot.Controls/KBot.Controls.vbproj -o <temp folder>`: 0 warnings, 0 errors. The `KBot.App` build could not finish: its output files were locked by a running `KBot.App` and by Visual Studio (copy errors). No tests written or run (project rule). **Nothing run, nothing seen on screen.**

### Unverified / deferred
- On screen: how faded it looks in each theme, the grey icons, the compact ribbon, a popup over a popup, the return to normal when the last popup closes.
- `KBot.Controls` FileVersion not bumped by this slice.

## SLICE-0113-05 - A maximised popup window hands its caption bar to the application's (30.11.2026) <a id="slice-0113-05"></a>

### What changed and why
Operator request. When a popup (`KBotModalForm`) is maximised: its caption bar goes, the application's caption bar works,
and a «Restaureaza» button appears in the ribbon left of «Inchide» (icon `Restore_64.png`) that brings the bar back and
restores the window. Operator decisions (30.11.2026):

- the whole application bar becomes usable; a combo the window needs is updated from the window and goes back to its first
  value on restore; **only the combos of the window can be changed** (today the source of «Operatii contabile»);
- the X of the application bar does nothing;
- the popup's title is written on the application bar in its own place (`PopupWindowTitle`), after everything else, bold.

1. **`KBotCaptionBar`** (new partial `KBotCaptionBar.PopupWindow.vb`, run-time only): `PopupWindowTitle`,
   `CloseButtonEnabled`, `HistoryButtonEnabled`, `SelectorsLocked`, `BorrowSelector` / `ClearBorrowedSelectors`,
   `BorrowedSelectorChanged`, `SelectorsStateChanged`, `IsSelectorOffered`, `GetSelectorItems`, `PickSelector`. Borrowed
   choices are drawn over the bar's own state and never written into it: `GetSelectorKey` and the session are untouched,
   so «back to the first values» needs no saved copy.
2. **`AvacontMain.Maximized.vb`** (new): follows the maximised state of the modal window on top; hides its own caption bar
   (a fixed table row is collapsed with `SetRowCollapsed`); enables the application's bar; mirrors title and selectors;
   shows the ribbon button; moves the maximised window with the main window; centres a restored window again if the main
   window moved meanwhile.
3. **`IPopupCaptionContext`** (new): year / source / subunit a window works on, shown only. Implemented by
   `OperatiiSabloaneForm` (year, subunit of the chosen source) and `NotaManualaForm` (year, subunit, its source).
4. **While maximised** the main window accepts move and maximise (`SC_MOVE`, `SC_MAXIMIZE`); close and resize stay refused.
   The popup is not activated again during the drag. The history button of the bar is off (it changes the page under the
   window, like the ribbon's «Istoric»). The «?» of the bar asks help for the popup (`HelpService.ShowHelpMenu`).
5. Pinned ribbon button `popup_restore`; added to `DirectorMode.RibbonKeys`.

### Files touched
NEW: `src/KBot.Controls/CaptionBar/KBotCaptionBar.PopupWindow.vb`, `src/KBot.App/Avacont/AvacontMain.Maximized.vb`,
`src/KBot.App/Views/Comune/IPopupCaptionContext.vb`, `src/KBot.App/Resources/Restore_64.png`.
Changed: `KBotCaptionBar.vb`, `.Selectors.vb`, `.HistoryButton.vb`, `KBotCaptionBar.md`, `KBot.Controls.vbproj`,
`AvacontMain.Modal.vb`, `AvacontMain.Designer.vb`, `KBot.App.vbproj`, `My Project/Resources.resx` + `.Designer.vb`,
`KBotForm/KbotForm.Subunit.vb`, `Help/HelpService.vb`, `OperatiiSabloaneForm.vb`, `NotaManualaForm.vb`,
`Director/DirectorMode.vb`, `KBot.Theming/KBotModalForm.vb` (`CentreIn`). Help:
[0000-198](SLICE-0000-198-ajutor-fereastra-popup-marita.md).

### Test results
`dotnet build src/KBot.App/KBot.App.vbproj -o <temp folder>` (the running K-BOT and Visual Studio held the output files):
0 warnings, 0 errors. No tests written or run (project rule).
**Tried by the operator on screen (30.11.2026): «merge corect». Closed.**

### Unverified / deferred
- Not confirmed one by one: a popup over a maximised popup, a theme or text size change while maximised, a second
  monitor, the director's window.
- A long title with all selectors on a narrow window is cut with «...».
- `KBot.Controls` / `KBot.Theming` / `KBot.App` FileVersion not bumped by this slice.

## SLICE-0113-06 - A maximised popup stays inside the main window; a window that does not fit is not an error (01.12.2026) <a id="slice-0113-06"></a>

### What changed and why
- **Report:** with the main window not maximised (or made smaller afterwards), a maximised popup reached past it.
  **Cause** (`harness_errors.log`: wanted 1910x934, got 1900x750, in an area 1616 wide):
  [AV10-02](SLICE-AV10-02-marime-ferestre-popup.md) keeps «Parteneri», «Plan de conturi», «Clasificatii», «Operatii» and
  «Sabloane» at their minimum width (1900 at 144 dpi), and applied that to the maximised window too. This section
  replaces what that worklog says about maximised windows.
- **Maximised** (any popup): the window stays inside the main window. It fills the area of the pages; when that is narrower
  than the width the window came with, it goes **over the side panel** too; what is still missing is cut off at the right.
  Not maximised, it keeps the AV10-02 minimum (`MaximizedArea`, `FillMaximizedArea` in `AvacontMain.Maximized.vb`;
  `FitModal` notes the width the window came with).
- **A window that does not fit is not an error:** `ThemeFormFit` writes the clamp only as one `Warn` line in
  `mesaje_operator.log`, for any window, so it is not listed under «Erori din sesiune».
- Trap: a limit that resizes a maximised form through WinForms (`MinimumSize` / `MaximumSize` / `Size`) changes the size
  it is restored to. The limits are therefore emptied, the window is placed with `SetWindowPos`, then the limits go back.

### Files touched
`src/KBot.App/Avacont/AvacontMain.Maximized.vb`, `AvacontMain.Modal.vb`, `src/KBot.Theming/ThemeFormFit.vb`.
Undo: `_undo/0113-06/undo.ps1` (needed before `_undo/AV10-02/undo.ps1` can run).

### Test results
`dotnet build src/KBot.App/KBot.App.vbproj -o <temp folder>`: 0 warnings, 0 errors. No tests written or run (project rule).
**Tried by the operator on screen (01.12.2026): «merge corect». Closed.**

### Unverified / deferred
- Not confirmed one by one: side panel folded or hidden, the narrower popups (DDF, ORD, reception links, Nota manuala),
  a second monitor.
- In a low main window the five wide windows are still shorter than their content asks for (750 against 934 here).
- **Help to update:** `contabil/fereastra.md`, «Pagini și ferestre»: the paragraph on the five windows still says they
  reach past the main window «și mărite la fel», and «Fereastra mărită» does not say the side panel may be covered
  (waits for its 0000 sub-slice from the operator).

---

## Slice 0113-07 — the title bar keeps only the subunit selector

*(operator, 06.12.2026; slice given by the operator)*

### What changed and why
- **Request:** on the application's title bar keep ONLY the subunit selector; every subunit belongs to a source/sector, so
  the source can be taken from it. The «Sursă/Sector» control stays (the rest depends on it), but is not drawn.
  Decisions: year and unit stay; the subunit list gets a «Toate» choice that lifts the source filter.
- **Control** (`KBotCaptionBar.Selectors.vb`): new `SetSelectorConcealed(selector, concealed)`. A concealed selector is never
  drawn or picked, but keeps its choices and key, so `GetSelectorKey/SetSelectorKey/GetSelectorItems` work as before.
  Borrowed choices the operator may PICK (the window's own selector, when a popup is maximised) are still drawn: the window
  works on them and has no bar of its own then. Shown-only borrowed choices (year / source of a window's context) are hidden.
  New help part `subunit` (`KBotCaptionBar.HelpParts.vb`).
- **Application bar** (`KbotForm.vb`, Load): `SelectorSector` is concealed. It stays the state holder: `SsAles()`, the session
  period (`SetPeriod`, `ToateSursele`), the tree request, `LastSS` all read it as before.
- **Subunit selector** (`KbotForm.Subunit.vb`): lists «Toate» (key `*`, the same key the source selector used) and every subunit
  that has a source in the year in force (`SubunitsOfYear`); drawn with two or more subunits. It shows «Toate» while the source
  filter is lifted (`Session.ToateSursele`). The subunit in force (`CurrentSubunitId`) is kept among the ones of the source in
  force, as before.
- **Picking** (`OnSubunitPickedAsync` in `KbotForm.Subunit.vb`, `ApplySourceKey` in `KbotForm.Periods.vb`):
  - a subunit: it becomes the one in force, the source moves to ITS source (session period event first, so the pages follow),
    then `SubunitPicked` is raised, then the tree is read again when the source changed (not while a group is active: a group
    spans every source);
  - «Toate»: the source filter is lifted and the tree is read again; the subunit in force stays the last concrete one and
    `SubunitPicked` is NOT raised.
- **Tree** (`KbotForm.Tree.vb`, `TreeOptions.vb`, `Grupe.vb`): the three `SetSelectorShown(SelectorSector, SectorSeVede())`
  calls and `SectorSeVede` are gone (the selector is concealed for good). A change of sort still puts the source on «Toate»
  (`PuneSursaPeToate`); the subunit selector shows it through the session's period event.
- **Maximised popup** (`AvacontMain.Maximized.vb`): the shown-only subunit now lists every subunit of the year
  (`KbotForm.SubunitChoices`, replaces `SubunitChoicesOf(ss)`).
- **Help** (tag `0113-07`): `contabil/autentificare.md`, `contabil/fereastra.md` (table, sort, groups, «Anul și subunitatea»,
  maximised list), `contabil/forexe/lista.md`, `contabil/panou-lateral.md`, tutorial `schimba-unitatea-anul` (new step
  «Subunitatea», part `subunit`; `Check-Help.ps1` and `TutorialPicker.vb` know the part).

### Files touched
`src/KBot.Controls/CaptionBar/KBotCaptionBar.Selectors.vb`, `KBotCaptionBar.HelpParts.vb`, `KBotCaptionBar.md`;
`src/KBot.App/KBotForm/KbotForm.vb`, `KbotForm.Subunit.vb`, `KbotForm.Periods.vb`, `Navigation/KbotForm.Tree.vb`,
`Navigation/KbotForm.TreeOptions.vb`, `Navigation/KbotForm.Grupe.vb`; `src/KBot.App/Avacont/AvacontMain.Maximized.vb`;
`src/KBot.App/Tutorial/TutorialPicker.vb`; `tools/HelpCheck/Check-Help.ps1`; the help files above.
Undo: `_undo/0113-07/undo.ps1` (copies in `_undo/0113-07/before/`).

### Test results
`dotnet build src/KBot.App/KBot.App.vbproj` into a temp folder (the app was running and locks `bin`): 0 warnings, 0 errors.
`Check-Help.ps1`: no message about `subunit` or the touched topics (the 399 older messages are not from this slice).
No tests written or run (project rule). **Nothing seen on screen.**

### Unverified / deferred
- **Not run on screen:** the pick of a subunit (source change + tree + pages), «Toate», year change, sort change, group active,
  unit change, a maximised popup (its own source selector must still show and open).
- **Accounting on «Toate»:** the selector says «Toate» while the accounting windows keep working on the last subunit picked
  (as when the source selector said «Toate» and the subunit selector a subunit). Confirm this is wanted.
- **A source with no subunit** can no longer be chosen (the list holds subunits only). A unit with ONE subunit draws no selector,
  so its source stays the last one remembered / the first.
- **Still showing a source as text (left as they were):** the window title of «Șabloane» («· 02A» / «· toate sursele»), the side panel
  line «Baza și perioada» (`AvacontMain.Sidebar.vb`), `SetariInfoView.vb`, the message «Nicio subunitate nu are sursa/sectorul …» in
  Plan de conturi. Say if they should show the subunit too.
- **Help left:** captures of the title bar of the main window and of the three windows to redo; its 0000 sub-slice is the operator's.

### 0113-07, second part — the popup windows show subunits too (operator, 06.12.2026)
- **Request:** «macheta operatii trebuie sa arate si ea tot subunitatile - nu sursele. si vezi pe unde mai e nevoie».
- **Operatii contabile** (`OperatiiSabloaneForm.vb`): the bar lists the active subunits whose source the window offers (no «Toate»); the source
  selector is concealed. It opens on the subunit of the main window (the source rule is unchanged: main source, else 02A). Picking a subunit puts its
  source in force and reads the pages again, as the source pick did.
- **Clasificatii** and **Plan de conturi** (`PopupPeriod.vb`, `ClasificatiiForm.vb`, `PlanContForm.vb`, `KbotForm.Nomenclatoare.vb`): the bar lists «Toate» and the
  subunits of the offered sources; the source selector is concealed. `PopupPeriod` conceals it, lists the subunits (`ShowOn`) and moves the source with a
  subunit pick (`PickSubunit`); Plan de conturi keeps its own list (`ApplySource`) and its own pick (`PickSubunitAsync`: «Toate» lifts the source, a subunit of
  another source moves it, the same source only reloads the chart).
- **Not touched:** «Sabloane» has no selector of its own (it follows the session); «Parteneri», «NotaManuala» only show context.
- Build: `KBot.App` 0 warnings, 0 errors (temp folder). Nothing run or seen on screen.
- Help (tag `0113-07`): `contabil/nomenclatoare/{clasificatii,operatii,plan-conturi}.md`.
- Undo: `_undo/0113-07/undo.ps1` now covers these files too.

### 0113-07, third part — «Șabloane»: subunit selector and subunit roots on «Toate» (operator, 06.12.2026)
- **Request:** put «Subunitate» on the bar of «Șabloane operații» and make it behave, maximised, as «Sursă» did; on «Operații cu clasificație» and «Operații diverse», with «Toate» selected, show the subunit as the ROOT of the tree with its templates under it, as «Salarii» does.
- **Window** (`SabloaneForm.vb`, `KbotForm.Sabloane.vb`): it now has a private session through `PopupPeriod` (the application's is never written), the source selector concealed and the subunit selector («Toate» + subunits of the offered sources) on its own bar. A pick settles the page in front, gives the new subunit to the two operation pages (`SetSubunit`), moves the source (`PopupPeriod.PickSubunit`) and lays the pages out again (`RebuildFromMemory`). Maximised, the application's bar borrows this selector and picks go to the window, as for the other windows.
- **Operation pages** (`SablonOperatiiView.vb`, `.Ribbon.vb`): with `Session.ToateSursele` and subunits offered (`ToateMode`) every subunit is a root (`S|id`, caption «capitol · name (source)»). Type A: its templates under it, «+» on the root adds one to that subunit. Type M: under it the classification tree of ITS source with ITS templates (`BuildTreeMUnder`; keys prefixed with the subunit so they stay unique). The subunit of the node being worked on becomes the one in force (`UseSubunit` / `UseRootOf` from a click, a template shown, «+», «Adauga»), so the accounts, classifications and the subunit of a new template keep reading `_idSubunitate` / `_subunitSs`. Not on «Toate»: as before, one subunit, no root.
- «Salarii» was not changed (it already shows chapters per subunit on «Toate»).
- Help (`0113-07`): `contabil/nomenclatoare/sabloane.md`. Build `KBot.App`: 0 warnings, 0 errors (temp folder). Nothing run or seen on screen.
- **Unverified:** a pick on each page; «Toate» with several subunits on type M (size of the tree: every subunit carries its whole classification tree); «Adauga» on type A with a template selected; saving a template made under a root; the title of the window still names the source.

### 0113-07, fourth part — every subunit selector writes the source too (operator, 07.12.2026)
- **Request:** the subunit list must also show, visually, the sector+source of each subunit, so the users do not forget it.
- One formatter, `PopupPeriod.ChoiceText`: «02A · name» (the name alone when the subunit has no source). The source stands first so a box cut with «…» still shows it. Used by the application's bar (`KbotForm.Subunit.vb`, also what a maximised window borrows), the popup windows through `PopupPeriod.ShowOn`, `PlanContForm.vb` and `OperatiiSabloaneForm.vb`. «Toate» unchanged. Subunit lists inside reports were not touched.
- Help (`0113-07`): `contabil/fereastra.md`. Build `KBot.App`: 0 warnings, 0 errors (temp folder). Not seen on screen.

## SLICE-0113-08 - The Unitati list of the title bar drives the source; the angajamente list covers every program (07.12.2026) <a id="slice-0113-08"></a>

### What changed and why
- **Already in the working copy under this number:** when `TZ_Subunitati` is empty, the bar lists the rows of the unit's `Unitati` for the year (`GET /api/avacont/subunitati?capbar=1`, `UnitateCapbarInfo`, `SetSelectorItems(..., p_showSingleChoice)`, `ResetSubunitSelector` on a unit change).
- **Reported (operator):** a pick in the bar did not reach the robot, and «Toate» was gone. Cause: that list was built without «Toate», and a pick only changed the text of the selector.
- `KbotForm.Subunit.vb`: «Toate» with two or more entries; a pick moves the session's source and program (the program of that year and source in the periods) and reads the tree again; a source the year's periods do not have is refused with a message; with no entry for the source in force nothing is selected.
- **Added by the operator while the work was under way:** «Descarca angajamente NOI» no longer fills the program in FOREXE (`JobBuilder.BuildListaAngajamente` sends `COD_PROGRAM` empty). The source is still filled unless the bar is on «Toate».
- Follows from it (`ForexeController`): the remembered «last known angajament» is keyed unit | year | * | source, and the fallback to the codes of the tree is removed, so the first read after this change takes the whole list. Without that the read would stop before the older angajamente of the other programs.

### Files touched
`KbotForm.Subunit.vb`, `KbotForm.Download.vb`, `KbotForm.ForexeWatch.vb`, `ForexeController.vb`, `JobBuilder.vb`; help `contabil/fereastra.md`, `contabil/autentificare.md`, `contabil/forexe/lista.md`, `tutorials/descarcare-angajamente-noi.md`.

### Test results
Build `KBot.App`: 0 warnings, 0 errors. No tests run.

### Unverified / deferred
- Nothing run, nothing seen on screen; no FOREXE download done without the program.
- The server route `?capbar=1` (`subunitati.py`) belongs to this slice; whether it is published was not checked.
- FileVersion not bumped. No `0000-NN` number given for the help pass.
