# SLICE-BRS0-03: scholarship values as editions with history

14.12.2026. Adelina updated `docs/PLANS/SLICE-SC01-13-stat-lunar-burse.md` (section 5.1) and asked to change the build where needed.

## Her decisions (asked before coding)

- Only the operator publishes an edition (a script); the application only shows the values and their history.
- Structure approved: `AVACONT_COMUN.BURSE_EDITII` + `BURSE_VALORI`, and `BurseStat_Randuri.IdEditie`.
- The scripts of BRS0-02 were not run, so they were changed in place.

## What changed and why

- SQL: `BRS0_01_00_valori_comun.sql` (register + first edition, lists differences on a second run) replaces
  `BRS0_01_02_cuantumuri_comun.sql`; `BRS0_01_01` gains `IdEditie` with its foreign key; `BRS0_editie_noua_model.sql`.
- Server: `burse_stat/editii.py` (load, edition of a month, wire); amounts and absence thresholds come from the edition;
  a position keeps the edition id; validation refuses when the edition of the month changed; `GET .../valori`.
- Client: window «Valori și reguli de calcul», opened from «Nomenclatoare» in the ribbon (in-window button for the
  secretary) and from a position of the statement.

## Differences from section 5.1

- No publishing screen (her decision).
- A month touched by two editions is blocked; no transitional rule is defined, so none is applied.
- The summer social rule and the payment dates are recorded in the edition but the calculation method (1) keeps them in
  code; the eligibility values are only shown.
- A retroactive act does not make a rectification (rectification is not built, BRS0-02).

## Files touched

`sql/AVACONT/IntroducereDate/StatBurse/`, `PYTHON/routes/avacont/introducere_date/burse_stat/`,
`src/KBot.App/Avacont/IntroducereDate/StatBurse/`, `AvacontMain(.Designer).vb`, `StatBurse.vb`, `ApiClient.StatBurse.vb`,
`KBot.App.vbproj`, help (`0000-261`).

## Test results

No tests written or run. `dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. Python: syntax check only.

## Left unverified or deferred

- Nothing was run.
- 700 lei for minor mothers is seeded as her plan says (Legea 198/2023, art. 108^1 alin. 14). The page of that act did not
  give its text when fetched on 12.12.2026, so the figure was not checked at the source.
