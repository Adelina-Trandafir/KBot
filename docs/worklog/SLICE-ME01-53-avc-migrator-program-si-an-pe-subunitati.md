# SLICE-ME01-53 -- AVC.Migrator: codul program si anul pe subunitati

## What changed and why

`TZ_Subunitati` now has `CodProgram` and `An` (operator, 08.12.2026): the program is deduced from the
subunit, so the migrator has to write them. Operator rule: every source of sector 01 has `0000002510`.

- The subunits step gives every ticked unit's subunit (new or existing) the program code and the year of
  its `Unitati` row, only where the subunit has none. A value already there is never changed.
- Warnings at verification: the unit row has no program code; there is no unit row and the step
  «Unitati si clasificatii» is not ticked; subunit and unit row hold different program codes.
- Blocking: `TZ_Subunitati` without `CodProgram` / `An`.
- A new `Unitati` row with no `UNIT.CodProgram` in Access gets `0000002510` for every sector 01 source
  (before: only 01A).

## Files touched

- `src/AVC.Migrator/Configurari/Subunitati/AvcProgramStore.vb` (new), `AvcSubunitsStep.vb`
- `src/AVC.Migrator/Configurari/Unitati/AvcUnitatiStep.vb`

## Test results

`dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 warnings, 0 errors. Not run.

## Left unverified or deferred

- Not run against a real registry or database.
- The rule «only 01A» is still in `PYTHON/routes/forexe/ddf_program.py` and
  `src/KBot.Domain/DdfSectiuneaAReguli.vb` (`docs/PLANS/PLAN_SUBUNITATE_SURSA.md`, step 9).
