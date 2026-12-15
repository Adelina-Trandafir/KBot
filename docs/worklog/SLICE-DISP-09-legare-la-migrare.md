# SLICE-DISP-09 - AVC.Migrator links the migrated orders to the statement lines

14.12.2026. Operator request. It replaces the sentence of plan section 7 that left all linking to K-BOT.

## What changed and why

After the orders are written, the unlinked `DB` lines of the target are matched with the migrated orders by the rules of the server (number, year,
sector+source of the statement unit, title, one-sided amount, same date; two candidates = no link). Another date is not linked and is listed: in K-BOT
«Modifica» then «Salveaza» asks. The verification says how many would be linked, how many have another date and how many do not fit.

The rules are written twice (Python in the server, VB here): a change of one must change the other.

## Files touched

- `src/AVC.Migrator/IntroducereDate/DispozitiiBugetare/AvcDispExtrase.vb` (new), `AvcDispStep.vb`
- `src/AVC.Migrator/README.md`, `docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md`

## Test results

`dotnet build src\AVC.Migrator\AVC.Migrator.vbproj`: 0 warnings, 0 errors. Not run.

## Left unverified or deferred

- Not run on any database. No real `DB` line was seen: which side holds the amount is not known.
