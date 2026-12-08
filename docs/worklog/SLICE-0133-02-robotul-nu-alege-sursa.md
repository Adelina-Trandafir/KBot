# SLICE-0133-02 -- the robot chooses no source on the list download; the three test files compile again

## What changed and why

Operator, 08.12.2026: the robot chooses a source only when it creates an angajament (and on a new indicator of
«Încarcă rezervare»).

- `adlop - Lista Angajamente Curente.wfl` (V.7) has no `{{SURSA}}` block; `JobBuilder.BuildListaAngajamente` takes no
  source; the remembered «last known angajament» is per unit and year.
- `SessionContextTests`, `ForexeAnswerStoreTests`, `ForexeRunDumpTests` use `SelectSubunit`.

## Files touched

`src/KBot.Forexe/JobBuilder.vb`, `Workflows/adlop - Lista Angajamente Curente.wfl`,
`src/KBot.App/Forexe/Robot/ForexeController.vb`, the three test files.

## Test results

Apps and test projects build with 0 errors, except `KBot.Api.Tests`: 2 errors left by slice 0131 (`Salarii` removed).
No test was run; the robot was not run.

## Left unverified or deferred

The first list download of each unit after the update reads the whole list if it was only ever read per source.
