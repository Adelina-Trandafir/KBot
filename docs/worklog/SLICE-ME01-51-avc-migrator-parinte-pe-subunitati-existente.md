# SLICE-ME01-51 -- AVC.Migrator: parintele pe subunitatile existente

## What changed and why

The subunits step skipped every unit that already was a subunit, so a subunit created without its parent
(for instance by `docs/PLANS/PLAN_SUBUNITATE_SURSA_script_2.sql`) never got it. Operator (08.12.2026):
when the subunit exists in MariaDB without a parent and the Access unit has one, make it a child of that parent.

- For a ticked unit whose subunit has `IdSubunitateParinte` NULL and whose `cai.IdUnitateParinte` is set,
  the step now sets the parent in place (`UPDATE`, the subunit keeps its number), after the new subunits
  are added, inside the run's transaction and in the SQL journal.
- A subunit that already has a parent is not changed. Denomination, chapter and decimals are not changed.
- Blocking at verification: the parent is neither a subunit nor ticked, is outside the DC, or the links
  go in a circle.
- The verification of the later steps already sees the parents that will be set
  (`AvcContext.PlannedParentLinks`).
- The unit grid says «fara parinte, bifati pentru legare» on such a line.

## Files touched

- `src/AVC.Migrator/Configurari/Subunitati/AvcSubunitsStep.vb`, `AvcSubunitStore.vb`, `AvcSubunitRules.vb`
- `src/AVC.Migrator/AvcContext.vb`, `AvcRunner.vb`
- `src/AVC.Migrator/IntroducereDate/Operatii/AvcOperatiiLookups.vb`
- `src/AVC.Migrator/Views/AvcMigratorForm.Units.vb`

## Test results

`dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 warnings, 0 errors. Not run.

## Left unverified or deferred

- Not run against a real registry or database.
- The «Proiect» tick in the unit grid and writing `CodProgram` / `An` / `Proiect` are not part of this slice
  (`docs/PLANS/PLAN_SUBUNITATE_SURSA.md`, step 3).
