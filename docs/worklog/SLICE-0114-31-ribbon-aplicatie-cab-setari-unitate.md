# SLICE-0114-31 - Ribbon «Aplicatie CAB», «Jurnale Conturi», «Administrare» in Debug only, Setari › Unitate (05.12.2026)

Slice choice (operator, 05.12.2026): 0114-31.

## What changed and why
Operator request, four items:

1. **Setari › Unitate** (new page of the settings window, after «Aplicatie»): «Date unitate» (left) and «Conturi unitate» (right) on ONE page, a splitter between them. The two ribbon buttons (group «Unitate» of the tab «Configurari») are gone.
   - New `SetariUnitateView` (+ Designer). It holds the two existing dialogs inside its panels: `DateUnitateForm` and `ConturiForm` got `EmbedIn(host)` (TopLevel off, no title bar, no «Iesire» / «Inchide»), `CanLeave()` (the unsaved-changes question, now shared with `FormClosing`) and `CancelPending()`. The dialogs still serve the issued-invoices window. No logic was copied.
   - Built at first activation; built again if the open unit changed (what is on the page must not be saved into another unit). Closing the Setari window asks about unsaved changes of either form (`ISetariView.CanClose`).
   - The issued-invoices window used to hear what the ribbon dialogs saved. It still does: both forms raise an event after a save (`FurnizorChanged`, `ConturiSaved`), the page calls `KbotForm.NotifyUnitDataSaved` / `NotifyUnitAccountsSaved`. `KbotForm.RunUnitCommand` (only the two ribbon buttons used it) was removed.
2. **Ribbon «Configurari»**: «Jurnale» → «Jurnale Conturi», icon `Surse/ICONS/Jurnale_Conta.png`. Group «Administrare» only in a Debug build: the three rows are tied to `#If DEBUG` (`KbotForm.HelpCaptureAvailable` joins the tutorial designer and the message catalog); the Setari switch «Mod capturi pentru ajutor» and `AppSettings.HelpCaptureMode` were removed (an old settings file with that key is ignored on load).
3. **Tab «Angajamente» → «Aplicatie CAB»**:
   - «Adaugare»: one button «Adaugare Angajament» (the «+» icon) that opens a `CustomPopup` under it: «Creeaza in FOREXE» (icon `CAB.png`) and «Creeaza in K-BOT» (K-BOT icon). Same work as the two old buttons (`angajament_forexe`, `angajament_nou`): shell to the front, then `RunMenuEntry`. New file `AvacontMain.Adauga.vb`.
   - «Documente de semnat»: now its own last group, shown only while the open unit has documents waiting for this login. `AvacontMain.RefreshToSign` asks the server (`KbotForm.CountToSignAsync`, which reuses `DirectorForm.CitesteListaAsync`, now shared) when the window opens, after every `ServerSettings.Changed` (login / change of unit) and after the list was closed. Icon `doc_semnat.png`.
4. **Tab «Extrase» removed**; its button «Extrase» is a group «Extrase» of «Aplicatie CAB», before «Documente de semnat» (the button keeps its own icon).

The three icons were copied to `src/KBot.App/Resources/` and added to the resources (`CAB`, `Jurnale_Conta`, `doc_semnat`).

## Assumptions to confirm
- The icon `doc_semnat.png` is for «Documente de semnat» (the order of the sentence could also mean «Extrase»).
- The group that holds «Documente de semnat» is named «Semnare» (the name was mine; a button needs a group).
- The Setari page uses `ReauthGate.Direct` (like the other Setari pages that call the API); the ribbon dialogs used the shell's re-login net.
- «Date unitate» still fetches the name from ANAF by itself when it is empty (it did so when the dialog opened; now when the page is first shown).

## Files touched
`src/KBot.App/Avacont/AvacontMain.Designer.vb`, `AvacontMain.vb`, `AvacontMain.Adauga.vb` (new), `AvacontMain.Tutorial.vb` (comment), `src/KBot.App/KBot.App.vbproj`, `src/KBot.App/My Project/Resources.resx` + `Resources.Designer.vb`, `src/KBot.App/Resources/{CAB,Jurnale_Conta,doc_semnat}.png` (new), `src/KBot.App/Setari/SetariForm.vb` + `.Designer.vb`, `Setari/Views/SetariUnitateView.vb` + `.Designer.vb` (new), `Setari/Views/SetariAplicatieView.vb` + `.Designer.vb`, `src/KBot.App/EFactura/Forms/DateUnitateForm.vb`, `ConturiForm.vb`, `FacturiVanzareForm.Furnizor.vb` (comments), `src/KBot.App/Director/DirectorForm.vb`, `src/KBot.App/KBotForm/Integrations/KbotForm.Director.vb`, `KbotForm.EFactura.vb`, `src/KBot.App/KBotForm/Help/KbotForm.HelpCapture.vb`, `src/KBot.Common/AppSettings.vb`.
Help (tag `0114-31`): `contabil/ribbon.md`, `contabil/setari.md`, `contabil/acasa.md`, `contabil/ddf/nou.md`, `contabil/efactura/index.md`, `contabil/efactura/conturi.md`, `contabil/nomenclatoare/jurnale.md`, `director/index.md`, `director/lista.md`, `tutorials/tutorial-pornire.md` (the step «Fila Extrase» removed, «Fila Angajamente» → «Fila Aplicatie CAB», anchor `ribbon-tab.aplicatie-cab`), `README.md`; `docs/HELP_SYSTEM.md`.

## Test results
`dotnet build src/KBot.App/KBot.App.vbproj` (output to a scratch folder, because K-BOT was running from Visual Studio): 0 warnings, 0 errors. No tests run (operator rule). `Check-Help.ps1` run: the 399 errors it lists are old (unknown old slice numbers); nothing new about the files above except that `0114-31` was not yet in the status when it ran.

## Unverified / deferred
- Nothing was seen on screen: the ribbon, the popup, the Setari page (two forms in a splitter, DPI, theme), «Documente de semnat» appearing / disappearing.
- Help: no `0000-NN` row recorded (the number is the operator's); the text is tagged `0114-31`. The captures `ribbon-file`, `ribbon-configurari`, `ribbon-strans`, `conturi-unitate`, `date-unitate` are stale (their `redo:` was moved to 05.12.2026 12:00).
- The tutorial `tutorial-pornire` was not run after the change.
- Not committed (operator rule: no git writes).
