# SLICE-DISP-07 - a budget credit order added by hand

14.12.2026. Operator request: add orders by hand, to be linked to the statement lines by number / date / title when those are downloaded.

## What changed and why

«Adauga» now also stands on the list of the existing orders: an empty order (number, date, chapter, all classifications of the chapter). The server already
links by number, year, sector+source, title and amount; another date is asked about.

## Files touched

- `src/KBot.App/Avacont/IntroducereDate/DispozitiiBugetare/Views/DispozitiiForm{,.Edit,.Ribbon}.vb`
- `src/KBot.App/Avacont/AvacontMain.Designer.vb` (tooltip)

## Test results

`KBot.App` compiles (compile target only: the running application holds the output files). Not run.

## Left unverified or deferred

- The window was not tried.
