# SLICE-DISP-03 - AVC.Migrator: the step for the budget credit orders

14.12.2026. Plan: `docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md` (sections 3, 4, 7, step 2 of section 10).

## What changed and why

New step «Dispozitii bugetare» (key `Dispozitii`): Access `Disp2020_H` / `_S` / `_T` -> `TZ_Disp_Capitol` / `_Titlu` / `_Articol`.

- After «Subunitati» and «Unitati si clasificatii»; listed before «E-Factura».
- One Access row = one target row, every year the file holds. `CreatedAt` = `DTQ` (empty stays NULL), `UN` stays NULL.
- Classification: `Clasificatii.IdClsfAcc` of the unit, else of its parent unit (`AvcOperatiiLookups.TryClassification`).
- Stops the migration, naming the rows: a mandatory cell that is empty or too long, an amount with a third decimal, a title with no order, a line with no title,
  a title not in `AVACONT_COMUN.DefaTitlu`, a classification not found, a unit with no subunit.
- A repeat: an order found by subunit + `IdDispAccess` is skipped whole.
- No statement line is linked (plan section 7). A difference between a title total and the sum of its lines is carried as it is, with no warning.

## Files touched

- `src/AVC.Migrator/IntroducereDate/DispozitiiBugetare/AvcDispSet.vb` (new)
- `src/AVC.Migrator/IntroducereDate/DispozitiiBugetare/AvcDispStep.vb` (new)
- `src/AVC.Migrator/AvcCatalog.vb`
- `src/AVC.Migrator/README.md`

## Test results

`dotnet build src\AVC.Migrator\AVC.Migrator.vbproj`: 0 warnings, 0 errors. Not run.

## Left unverified or deferred

- Not run on any Access file or database. Needs DISP-01 run on `AVACONT_SURSA` and schema sync first.
- A reading saved by an earlier build is refused (the list of steps changed): read the files again.
- `KBot` help: nothing to change (the migrator is not in the K-BOT help).
