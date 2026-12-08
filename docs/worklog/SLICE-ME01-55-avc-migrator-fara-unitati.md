# SLICE-ME01-55 -- AVC.Migrator no longer depends on the table Unitati

## What changed and why

SLICE-0133-05: the foreign keys move to the subunits and the table goes away.

- The step «Subunități» runs first; the step after it («Clasificații și programul subunității») writes the
  classifications and fills the subunit's program code and year (from `UNIT`, else the sector rule).
- Partners, classifications and E-Factura check the unit's subunit, not `Unitati`.
- `Unitati` is still written while the database has it.

## Files touched

`src/AVC.Migrator`: AvcCatalog, AvcContext, AvcRunner, AvcProgramStore, AvcProjectStore, AvcSubunitsStep,
AvcUnitatiStep, AvcParteneriStep, EfImporter.

## Test results

Build 0 warnings, 0 errors. Not run.

## Left unverified or deferred

No migration was run, neither before nor after the keys move.
