# SLICE-0000-211 - help: scrolling a long list (06.12.2026)

Slice DGV0-14. Sub-slice 0000-211 = the number after the highest in use (210), as 0000-210 did; the resolver also shows the old gap 0000-165, not used.

## What changed
New section «Derularea unei liste lungi» in `HelpContent/contabil/liste.md` (tag `DGV0-14, 0000-211`): rows follow the scroll bar live
(thumb, arrows, rail, wheel); the message «Înregistrarea n / t» (n = top row, t = rows after filters) and when it shows / goes away.
`help-version.txt` stays 2026-12-06 (same day as 0000-210).

## Files touched
`src/KBot.App/HelpContent/contabil/liste.md`.

## Captures
None new, none to redo (no capture shows the label).

## Test results
`Check-Help.ps1 -Coverage` not run in this pass; not seen in the app.
