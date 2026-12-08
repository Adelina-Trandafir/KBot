# SLICE-0000-237 - Help: the signatures of an ordonantare

## What changed and why

Operator, 08.12.2026 (decided in MB01-16): own preventive financial control (signature 3) is part of
the minimum. The help showed it as optional. A complete document has signatures 1, 2, 3 and 5.

## Files touched

- `src/KBot.App/HelpContent/contabil/vederi/ord.md`
- `src/KBot.App/HelpContent/tours/tur-ord.md`

## Test results

Build of `KBot.App`: 0 warnings, 0 errors. `Check-Help.ps1 -Coverage` reports errors that were not
made here (E-Factura controls, old slice tags); it also reports the tag `MB01-16` as unknown,
although its worklog exists.

## Left unverified or deferred

- Nothing read on screen.
