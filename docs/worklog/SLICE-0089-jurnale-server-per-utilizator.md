# SLICE-0089 / 01 — Jurnalele serverului pe utilizator și sesiune

Reunire documentară D001-25. Etapa inițială aduce marcarea și citirea jurnalelor; 01 le condiționează ulterior de opțiunile avansate. Exportul pe zile deschise, selecția sesiunilor, rotațiile și limitele sunt păstrate. «done» din registru rămâne un statut istoric, fără a certifica rularea pe VPS sau aspectul paginii.

[0089-jurnale](#slice-0089-baza) · [0089-01](#slice-0089-01) · [0089-02](#slice-0089-02)

## SLICE 0089 — Server journals in K-BOT, per user and per session <a id="slice-0089-baza"></a>

**Date:** 28.09.2026. **Request (operator):** wire the Flask `api_server.log` and `forexe_timing.log` into the K-BOT journal page (`SetariJurnalView`, combo `CmbTipJurnal`), tied to the current user; show only the user's **last 3 sessions**, with an option for more; split the server journal into Error / Warning / Info.

**Operator corrections during the slice (same day):**
1. `api_server.log` lines without `[forexe` are ignored — they belong to the old Access/VBA path;
2. the match is `[forexe` followed by `]` or `.` — some lines are just `[forexe]`;
3. split the log: the old VBA path writes its own file, `api_server_vba.log`.
4. the day bands of the grid show only the date (not «Ora: …»), and every day starts collapsed;
5. «Exportă» exports only the expanded days; none expanded = nothing exported (29.09.2026).

### The problem

`api_server.log` lacks user (usually IP/unit); `[forexe.ord_edit] genereaza: …` and tracebacks lack both. Shared IPs cannot identify users: tag at write time. Timing blocks usually have `dc=`/`user=`, without login/session id.

### What changed

#### Server (PYTHON)
- `utils/logger.py`: new `SessionTagFilter` on both root handlers. Every line written inside an authenticated request gets `{s=<token8> u=<user> dc=<db>} ` right after the IP (`%(session_tag)s` in the format; empty outside a session). Only the first 8 characters of the token, the same prefix the `AUTH_*` lines already log. `SERVER_LOG_PATH` / `SERVER_LOG_BACKUPS` constants shared with the reader.
- `utils/logger.py`, split (correction 3): a second rotating handler writes `api_server_vba.log` (10 MB x 5, same format). `LegacySplitFilter` sends each line to exactly one file: a request with `X-Api-Key` and no `Authorization` (the test `require_session_or_api_key` already uses) → `api_server_vba.log`; everything else — K-BOT, `AUTH_LOGIN` / `AUTH_401`, startup, lines outside a request → `api_server.log`. The console still gets every line. Checked: every route of the legacy blueprints (admin, clasificatii, ddf, ftp, mfp, migrare, nomenclatoare, ord, parteneri, salarii, tools, wfls) is behind a key guard, so the old client always sends the key. Also fixed: the file handler was opened even when the root logger already had handlers.
- `utils/timing.py`: `log_path()` + `LOG_BACKUPS` (shared with the reader); `_session_notes()` puts `session=<token8> user= dc=` first on every block header, from `g.session` (`@timed` always sits under `@require_session`, checked in angajamente/extrase/prelucrare).
- `routes/logs.py` (new, `logs_bp`, registered in `main.py`), both `@require_session`:
  - `GET /api/logs/server?sessions=N` — the caller's `[forexe]` / `[forexe.xxx]` lines (plus their traceback lines) from `api_server.log` + `.1`..`.5`, session mark removed;
  - `GET /api/logs/timing?sessions=N` — the caller's blocks from `forexe_timing.log` + rotations, `====` separators removed.
  - User comes only from session; N defaults to 3, clamped 1..50. "Last N sessions" = logins with most recent activity. Read files newest first; after finding N sessions, continue older files only while containing them. Answer cap: 4 M characters, oldest dropped (`truncated: true`).
  - Body: `text`, `truncated`, `sessions` (`session`, `dc`, `first`, `last`, `entries`, `errors`, `warnings`, newest first), `sessions_requested`, `server_time`.

#### Client
- `KBot.Api/ApiClient.GetAsync(Of T)`: implemented (was `NotImplementedException`); bearer GET, case-insensitive JSON, non-2xx → `ApiException` with the server's `error`. No interface change, so no test double had to change. FileVersion 1.0.13.0 → 1.0.14.0.
- `KBot.Common/Logging/Parsers/ForexeTimingParser.vb` (new): one entry per timing block; level from the HTTP status (2xx Info, 4xx Warn, 5xx / `EXC` Error); source = route label; server time with `ServerClock` correction. `LogFileLoader`: parser registered before `AdobeHost`, file name `forexe_timing.log` → it. `LogFileLoader.vb` comments swept to English (rule 0). FileVersion 1.5.5.0 → 1.5.6.0.
- `SetariJurnalView`:
  - `CmbTipJurnal`: «Jurnale locale» / «Server FOREXE» / «Timpi FOREXE» (the server choices only when an `IApiClient` is set);
  - new `cmbSesiuni` (3 / 5 / 10 / 20 / 50 sesiuni), enabled only for server journals;
  - the server text goes through `LogFileLoader.LoadText` under `api_server.log` / `forexe_timing.log`, so the existing level chips do the Error / Warning / Info split;
  - status line adds «3 sesiuni: 28.09 09:09–10:51 (014_SCSV), …»;
  - failures and "nothing of yours yet" go into `noticeGol`; «Deschide dosarul» / «Golește» disabled for server journals;
  - the old `/api/logs/files` + `/api/logs/tail` code removed (those routes never existed); `noticeServer` removed from the designer (it sat in the hidden file panel). Test hooks `DebugAduListaServerAsync` / `DebugNoticeServerAfisat` kept, now on the new path.
  - Filter row re-laid for the extra column (144 dpi designer numbers).
  - Day grouping (correction 4), local/server: `HeaderCaptionFormat` / `FooterCaptionFormat` = `{1}`, replacing `{0}: {1} ({2})` (`{0}` = «Ora»); `CollapsedByDefault = True` collapses only first encounters. Thus `IncarcaSelectiaAsync(strangeZilele)` calls `grila.CollapseAllGroups()` on file/kind/session-count change; refresh/page activation passes False, retaining open days.
  - Export (correction 5): `btnExporta` requires filtered rows AND expanded day, using new public `KBotDataView.IsRowShown(rowIndex)` from `RowIsOnScreen`. No expanded day: no dialog, status «Nimic de exportat: deschideți zilele pe care vreți să le exportați.». Tooltip updated; «Copiază» keeps selected row, else all filtered rows.
- `KBot.Controls`: `KBotDataView.IsRowShown` added (+ `KBotDataView.md`). FileVersion 1.54.0.0 → 1.55.0.0.

### Files touched
`PYTHON/utils/logger.py`, `PYTHON/utils/timing.py`, `PYTHON/routes/logs.py` (new), `PYTHON/main.py`; `src/KBot.Api/ApiClient.vb`, `src/KBot.Api/KBot.Api.vbproj`; `src/KBot.Common/Logging/LogFileLoader.vb`, `src/KBot.Common/Logging/Parsers/ForexeTimingParser.vb` (new), `src/KBot.Common/KBot.Common.vbproj`; `src/KBot.App/Setari/SetariJurnalView.vb`, `src/KBot.App/Setari/SetariJurnalView.Designer.vb`; `src/KBot.Controls/DataView/KBotDataView.Grouping.vb`, `src/KBot.Controls/DataView/KBotDataView.md`, `src/KBot.Controls/KBot.Controls.vbproj`

### Test results
- `dotnet build src/KBot.App/KBot.App.vbproj`: 0 errors, 0 warnings.
- Python: `py_compile` of the four files OK.
- No tests written or run (standing rule); the page was not opened on screen.

### Unverified / deferred
- **Nothing before the deploy shows up.** Lines written before this server version have no session mark, so the server journals start empty and fill as the operator works.
- After the deploy, VBA lines are only in `api_server_vba.log`; greps on the VPS must include it. The old `api_server.log` rotations still hold mixed lines until they rotate out.
- `api_server.log` format change: any other reader of that file (grep scripts, the operator's own tools) sees the extra `{s=… u=… dc=…}` field after the IP. The K-BOT parser is unaffected (the server strips the mark before sending).
- Never run against the VPS; the route, the tag and the page were checked by reading only.
- The existing `LogViewerFormTests` select rows by index (`DebugSelecteazaRand`); with the days now collapsed those rows are inside collapsed groups. Not run (standing rule) -- if one fails, that is the reason.
- Label widths in the filter row (64 / 76 px at 144 dpi) not checked on screen.
- Sessions are keyed by the 8-character token prefix; two live tokens of one user sharing a prefix would merge (1 in 64^8).

---

## SLICE-0089-01 — server journals only with «Opțiuni avansate» (operator request, 01.10.2026) <a id="slice-0089-01"></a>

### What changed and why
Operator: the server journals are tied to the advanced options switch; with it off the user must not see the combo that picks the journal type.

`SetariJurnalView`:
- `PotrivesteTipuriCuClientul`: «Server FOREXE» / «Timpi FOREXE» are listed only with an `IApiClient` AND `AppSettings.AdvancedOptions`; otherwise only «Jurnale locale» exists.
- `ArataCombinatiileDeTip`, only from `Activated` after DPI scaling (not constructor): server journals off hides `CmbTipJurnal`/`cmbSesiuni` and collapses the first two `tlyFilterActual` columns to 0 without gap. Remembers designer widths at first collapse, restoring them with the combos.
- The switch lives on another settings page, so it can only change while the journal page is away; activation re-reads it. Switching it off while a server journal was selected falls back to «Jurnale locale» and reloads.

### Assumption
Read as a requirement («the server journals are connected to the advanced options checkbox, if false the combo is not visible»): the code did not have this link before. «Jurnale locale» stays available without the switch.

### Files
`src/KBot.App/Setari/SetariJurnalView.vb`; help `avansat/jurnale.md` (see 0000-35).

### Test results
`dotnet build src\KBot.App`: no compile errors. Nothing run on screen; the collapsed columns were not seen.

## SLICE-0089-02 — row selectors on the journal grid (operator request, 10.12.2026) <a id="slice-0089-02"></a>

### What changed and why
Operator: the journal grid needs row selectors so that she can copy only some rows.

`SetariJurnalView`:
- `grila.ShowRowSelectors = True` in the Designer (the control already had the band, selection by click / drag / Shift / Ctrl, and `SelectedRows`).
- `TextulAfisat`: rows marked on the band come first (RAW text, in the order the grid shows them); then the current row; then everything shown. «Copiază» uses it.
- `ProcessCmdKey`: Ctrl+C on the grid with marked rows copies the same text. Needed because the own Ctrl+C of the grid puts its internal row format on the clipboard (a JSON with a prefix) and its key handler ignores what a KeyDown handler decided; ProcessCmdKey runs before the key reaches the grid.
- Tooltip of «Copiază» says it.

Help: `contabil/jurnal.md` (slice tag 0089-02), recorded here as the same task.

### Files
`src/KBot.App/Setari/Views/Comune/SetariJurnalView.vb`, `SetariJurnalView.Designer.vb`, `src/KBot.App/HelpContent/contabil/jurnal.md`. `KBotDataView` untouched.

### Test results
`dotnet build src\KBot.App` Debug: see the status row. Nothing run on screen; the band, the Ctrl+C and the pasted text were not seen.

## SLICE-0089-04 — journal page: ribbon buttons, «Exporta» popup, copy with the hidden column (operator request, 11.12.2026) <a id="slice-0089-04"></a>

### What changed and why
Operator: (1) the grid should carry a hidden column with the information of the entry, so Ctrl+C on a row also puts the error data on the clipboard, not only what the grid shows (the bottom panel); (2) the buttons at the bottom of the page move to the right group of the ribbon; (3) «Copiaza» is dropped completely; (4) «Exporta» shows a popup in the ribbon: «Tot jurnalul», «Ziua selectata», a separator, then three CUMULATIVE ticks - «Erorile» (ticked), «Avertismentele» (ticked), «Restul» (not ticked).

`SetariJurnalView`:
- Designer: `btnDeschideDosar`, `btnGoleste`, `btnCopiaza`, `btnExporta` removed and the footer row with them (the footer keeps the busy bar and the status line); new hidden column `mesaj` (`KBotColumnVisibility.Hidden`) filled with `LogEntry.Raw`.
- Ctrl+C (`ProcessCmdKey`, grid focused): rows marked on the selector band, else the current row. Text = one line per row: the five visible columns and the hidden `mesaj` (the whole raw block) last, tab-separated; a field with line breaks / tabs / quotes is quoted so Excel keeps it in one cell. Without a row the key is left to the base class.
- Ctrl+Shift+C (same handler): exactly the same text, only with the header line of the columns on top (operator: both keys share one base).
- Ribbon: keys `jurnal_dosar`, `jurnal_goleste`, `jurnal_exporta`; `RunRibbon`. «Exporta» opens a `CustomPopup` under the button. «Tot jurnalul» = every loaded entry (every day, the grid's search / dates / chips ignored); «Ziua selectata» = the day of the current row (the grouping key of the grid). The ticks decide which levels go in (errors, warnings, the rest = info / debug / trace / unknown) and are kept for the next opening. Nothing ticked / nothing to export / no current row for the day = a KBotMessage warning; a success says nothing (no informative bars).
- `CustomPopupItem.StaysOpen` (new, default False; `CustomPopup.ActivateItem`): a click raises `ItemClicked` and repaints without closing, so the three ticks can be set in one opening. `CustomPopup.md` updated.
- `JurnalPage` implements `IViewRibbon` (caption «Jurnal activitate»); `AvacontMain`: three buttons in the right group (Designer), routing in `Ribbon_ItemClicked`, keys in `ViewGroupKeys`.
- `tests/KBot.App.Tests/LogViewerFormTests.vb`: the existing assertion that the four footer buttons are mounted now lists only `btnReimprospateaza` (not run).

Help: `contabil/jurnal.md`, recorded as 0000-253.

### Files
`src/KBot.App/Setari/Views/Comune/SetariJurnalView.vb` + `.Designer.vb`, `src/KBot.App/KBotForm/Views/JurnalPage.vb`, `src/KBot.App/Avacont/AvacontMain.vb` + `.Designer.vb`, `src/KBot.Controls/Popup/CustomPopup.vb`, `CustomPopupItem.vb`, `CustomPopup.md`, `tests/KBot.App.Tests/LogViewerFormTests.vb`, `src/KBot.App/HelpContent/contabil/jurnal.md`, `help-version.txt`.

### Test results
`dotnet build src\KBot.App\KBot.App.vbproj`: 0 warnings, 0 errors. Nothing run on screen (standing rule): the ribbon buttons, the popup, the copied text and the exported files were not seen.

### Left unverified / deferred
- Also removed in the same slice: the second status line of `JurnalPage` (`lblStatus`, fed by `StatusChanged`), which repeated the view's own `lblStare`; the page now shows the line once.
- The standalone `LogViewerForm` (harness and the startup launcher's «Jurnale») has no ribbon, so it no longer has «Deschide dosarul», «Goleste jurnale» or «Exporta»; only the main window's page does.
- Ribbon-right group width with three more buttons not checked on screen.
- Capture `jurnal-activitate` to redo.

## SLICE-0089-05 — journal as a modal window (a TRIAL, operator request, 11.12.2026) <a id="slice-0089-05"></a>

### What changed and why
Operator: «hai sa facem jurnalul un form popup (cu defaulturile lui - latime, inaltime, capbar, maximize, butoanele in ribbon)». A trial: it can be undone with `_undo\0089-05\undo.ps1` (`-Preview` first).

- New `JurnalForm` (+ `.Designer.vb`) in `KBotForm/Views`: a `KBotModalForm` like «Sumar Angajamente» -- caption bar with maximise, opening size 1050×1000 at 144 dpi (half the width of the first try, operator 11.12.2026), cut down by `FitModal`, minimum 800×600, hosts the same `SetariJurnalView`; implements `IViewRibbon` (the three buttons of 0089-04).
- `KbotForm.DeschideJurnal` (KbotForm.Pagini.vb) opens it through `ShowModalAsync` (one at a time) instead of the page `JurnalPage`; the macheta is registered as «modal, not in the history» (KbotForm.Machete.vb), like the other modal windows.
- `AvacontMain.Modal.vb` (`HandleModalRibbonClick`): «Exporta» of a `JurnalForm` gets the button's place for its popup; the other two buttons go through the generic `IViewRibbon` branch.
- `JurnalPage` (+ Designer) is left in the project, no longer opened by anything (kept for the undo; to be deleted if the trial is kept). The `JurnalPage` case in `AvacontMain.Ribbon_ItemClicked` is now dead the same way.

### Files
`src/KBot.App/KBotForm/Views/JurnalForm.vb` + `.Designer.vb` (new), `KbotForm.Pagini.vb`, `Documents/KbotForm.Machete.vb`, `Avacont/AvacontMain.Modal.vb`; help `contabil/jurnal.md` (0000-253).

### Test results
`dotnet build src\KBot.App\KBot.App.vbproj`: no compile diagnostic (BC); the copy to `bin` failed only because K-BOT was running. Nothing run on screen.

### Left unverified / deferred
- Everything on screen: size, place, maximise, the ribbon group while the window is open, the popup of «Exporta» over a modal window.
- A modal window puts the page on screen away while open (`PutAwayFront`); the journal can no longer be read side by side with another page. That is the price of the trial.

## Repere unice din registrul 0089

Înaintea folosirii erau cerute pe VPS utils/logger.py, utils/timing.py, routes/logs.py și main.py, cu repornire; nicio executare nu este făcută aici. Ajutorul pentru condiția avansată era `avansat.jurnale`, 0000-35.
