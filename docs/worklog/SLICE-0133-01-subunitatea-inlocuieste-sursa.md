# SLICE-0133-01 -- the subunit selector replaces the source selector

## What changed and why

Operator, 08.12.2026 (`docs/PLANS/PLAN_SUBUNITATE_SURSA.md`): one choice, the subunit; the sector+source and the
program come from it; one place in VB and one in Python decide them.

- `KBot.Common/SubunitChoice.vb` is that place: the choice (a subunit or «Toate»), what a selector lists, what it
  starts on. `SessionContext` holds it; `SectorSursa`, `CodProgram`, `ToateSursele` are read only;
  `SelectSubunit` is the only way to change it. `SetPeriod` is gone.
- «Toate» leaves no source and no program behind.
- The list: every active subunit whose source the year has, project ones included (operator, 08.12.2026: the
  accounting pages take the subunit from the title bar). «Toate» stands first when there is something to choose.
- The last choice is remembered per database on the PC (`last_subunit.json`); tree sorted by date still starts on «Toate».
- The hidden source selector of the caption bar and the `Unitati` fallback list of the title bar are gone.
- Where one subunit is needed and «Toate» is chosen, a message asks for one: «Operații contabile» (not opened;
  it no longer starts on 02A), «Modificare operații», a new partner, the revenue budget, a new operation template.
- Server: the subunit list sends `codprogram`; saving a subunit writes it; registering a new unit creates one
  subunit per sector-source. `PYTHON/utils/current_source.py` holds the program rule (sector 01 = 0000002510).
  `?capbar=1` stays for the K-BOT versions already installed.

## Files touched

- New: `src/KBot.Common/SubunitChoice.vb`, `LastSubunitStore.vb`, `PYTHON/utils/current_source.py`
- `src/KBot.Common/SessionContext.vb`; `src/KBot.Domain/.../ConturiPlan.vb`
- `src/KBot.Api/Avacont/Configurari/PlanCont/ApiClient.Conturi.vb`, `IConturiApi.vb`
- `src/KBot.Controls/CaptionBar/KBotCaptionBar.Selectors.vb`, `.HelpParts.vb`, `KBotCaptionBar.md`
- `src/KBot.App`: `KBotForm/` (KbotForm.vb, .Periods, .Subunit, .Units, Tree, Views, Nomenclatoare, Machete,
  DdfDelete, SumarAngajamente), `Avacont/` (PopupPeriod, AvacontMain.Maximized, PlanCont, Sabloane,
  SablonOperatii, Operatii, NotaManualaForm, ModificareOperatii, Clasificatii, ClasificatiiVenituri),
  `Views/Comune/` (IPopupCaptionContext, ParteneriForm)
- `PYTHON/routes/avacont/configurari/plan_cont/subunitati.py`, `PYTHON/routes/inregistrare/provizionare.py`

## Test results

`dotnet build` of KBot.App, KBot.DevHarness, AVC.Migrator, KBot.Forexe.Editor: 0 warnings, 0 errors. Python syntax
check of the three server files. Nothing run.

## Left unverified or deferred

- Not run on screen or on a database.
- Three test files no longer compile (they set the source by hand): `SessionContextTests.vb`,
  `ForexeAnswerStoreTests.vb`, `ForexeRunDumpTests.vb`. Not changed.
- The server files must be published before the new K-BOT: without `codprogram` the program stays empty.
- Remaining plan steps: robot list without SURSA, «any 01» in the DDF program rules, server reads of `Unitati`,
  foreign keys, the chapter rule.
- `FileVersion` not raised; nothing in `NOUTATI.md`.
