# SLICE-0000-210 - help: sorting with a click on the header (06.12.2026)

Slice DGV0-13. Sub-slice 0000-210 chosen as the number after the highest in use (209); the resolver also showed a gap at 0000-160, not used.

## What changed
New section «Sortarea cu un clic pe antet» in `HelpContent/contabil/liste.md` (tag `DGV0-13, 0000-210`): click / again / again, Shift+click
(add, flip, remove), the A-Z / Z-A picture at the left of the title, grouped tables. Keywords `sorteaza, ordonare, shift` added. `help-version.txt`: 2026-12-06.
Only what the operator sees and does (the bars / size switches are for the designer, not in the help).

## Files touched
`src/KBot.App/HelpContent/contabil/liste.md`, `src/KBot.App/HelpContent/help-version.txt`.

## Captures
None new. No existing capture shows a sorted header, so none is marked for redo.

## Test results
`Check-Help.ps1 -Coverage`: no error left for `liste.md` besides the slice-number lookup that this worklog and the status row satisfy; the other
errors printed are old ones of the tutorials. Not seen in the app.
