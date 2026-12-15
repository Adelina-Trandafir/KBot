# SLICE-BRS0-02: monthly scholarship statement, implementation

12.12.2026. After Adelina approved the tables, the whole-lei rounding and the button for the secretary.
Plan: `docs/PLANS/PLAN_BRS0_STAT_BURSE_TABELE.md` (rules applied in its section 6).

## What changed and why

- SQL: nine `BurseStat_*` tables (unit databases) and `AVACONT_COMUN.BURSE_CUANTUMURI` with ME 450, SO 300, TE 300.
  No amount for minor mothers (not confirmed from the law).
- Server `routes/avacont/introducere_date/burse_stat/`: records, calculation, validation with revisions, list import
  (Excel or the «Burse» rows), takeover into `Burse_Copii`. Calculation is deterministic; anything missing blocks the position.
- Client: window «Stat burse» (ribbon «Introducere date», and a button in the secretary's window), pupil fiche,
  vacations and classes, list import, takeover preview, Excel export (statement, totals, cash list).
- Guards: «Golire date contabile» clears the links of `BurseStat_*` into the emptied `Burse_*` tables; the «Burse» Excel
  import refuses a child already taken over from a statement with another amount.
- `BurseImportRand` keeps the class column (only the statement list uses it).
- `tools/HelpCheck/Check-Help.ps1` accepts the BRS family.

## Differences from the SC01-13 plan

- No rectification after the takeover (a new revision only before it). `IdRandInitial` stays unused.
- No version number on a statement: validation recalculates and refuses when anything changed.
- The secretary cannot take a statement into «Burse» (the server refuses the role).
- Choices made while coding: section 6 of the BRS0 plan, «Alese la implementare».

## Files touched

- new: `sql/AVACONT/IntroducereDate/StatBurse/` (2), `PYTHON/routes/avacont/introducere_date/burse_stat/` (7),
  `src/KBot.App/Avacont/IntroducereDate/StatBurse/`, `src/KBot.Api/.../StatBurse/ApiClient.StatBurse.vb`,
  `src/KBot.Domain/Avacont/IntroducereDate/StatBurse.vb`
- changed: `routes/avacont/__init__.py`, `burse_import.py`, `burse_reguli.py`, `admin_cli/avacont_wipe.py`,
  `AvacontMain(.Designer).vb`, `DeSemnatRestransForm(.Designer).vb`, `BurseExcel.vb`, `BurseInfo.vb`,
  `KBot.App.vbproj`, `Check-Help.ps1`, help (`0000-260`)

## Test results

No tests written or run. `dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. Python: syntax check only.

## Left unverified or deferred

- Nothing was run: no SQL, no server call, no window seen on screen.
- Operator steps: run `BRS0_01_01_stat_burse.sql` (KBotAdmin, Interogari unice, TOATE BAZELE), then «Triggere»; run
  `BRS0_01_02_cuantumuri_comun.sql` on `AVACONT_COMUN` and grant SELECT to the service account; `ZileLibere` must hold the
  holidays; publish the server and the application.
- Document layouts (statement, totals, cash list) are a first proposal; no signatures or ISJ format.
- `KBot.App` FileVersion not bumped here (done at publish).
- Not committed (Git writes are the operator's).
