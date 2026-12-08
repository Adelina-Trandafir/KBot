# SLICE-ME01-52 -- AVC.Migrator: bifa «Proiect» in tabelul de unitati

## What changed and why

Operator (08.12.2026): the project mark does not exist in Access; she wants to tick it in the unit grid
before the migration.

- New check box column «Proiect» (after «Sursa»), editable on every line, ported or not. It shows the
  operator's tick, else `Unitati.Proiect`, else `TZ_Subunitati.Proiect`.
- The subunits step writes the mark of the units ticked in «Transfera» to `TZ_Subunitati.Proiect` and to
  `Unitati.Proiect` (the server still reads the unit table), after the inserts and the parent links.
- A line whose «Proiect» tick was not touched keeps the unit table's mark; it is only copied to the subunit.
- Blocking: a changed tick in a database without both `Proiect` columns.
- The tick is kept in a saved reading.

## Files touched

- `src/AVC.Migrator/Configurari/Subunitati/AvcProjectStore.vb` (new), `AvcSubunitsStep.vb`, `AvcSubunitStore.vb`
- `src/AVC.Migrator/Views/AvcMigratorForm.Designer.vb`, `AvcMigratorForm.Units.vb`, `AvcMigratorForm.ReadSnapshot.vb`

## Test results

`dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 warnings, 0 errors. Not run, window not seen.

## Left unverified or deferred

- `CodProgram` and `An` are not written by the migrator yet
  (`docs/PLANS/PLAN_SUBUNITATE_SURSA.md`, step 3).
- Marking a unit does not move the data off its classifications; that stays the KBOTADMIN action.
