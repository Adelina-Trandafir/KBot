# SLICE-0000-213 - help: «Trimite la Vercon» in the received invoices and the filter «netrimise» (07.12.2026)

Slice 03EF-15. Sub-slice 0000-213, given by the operator.

## What changed
- `HelpContent/contabil/efactura/index.md`, «Facturile primite»: the header menu of the tree gains «Afișare facturi netrimise în VERCON» (the one choice
  is now out of five).
- Same file, new section «Vederea «Trimite la Vercon»»: where it is, the ticks (one supplier at a time, sent ones locked), «Retrage de la Vercon», the lines,
  accounts, note and button, who may send.
- Tutorial `tutorials/efactura-trimite-la-vercon.md`: four steps point at the controls in `VerconTrimitereView` (they left `VerconForm` in 03EF-15).
- Tags `03EF-15, 0000-213`; `help-version.txt` moved to 2026-12-07.

## Files touched
`src/KBot.App/HelpContent/contabil/efactura/index.md`, `src/KBot.App/HelpContent/help-version.txt`, `src/KBot.App/HelpContent/tutorials/efactura-trimite-la-vercon.md`.

## Captures
None made.

## Test results
`dotnet build src\KBot.App` : 0 warnings, 0 errors. `Check-Help.ps1 -Coverage`: no missing-control error for the «Trimite la Vercon» tutorial any more. The script
still reports 405 errors across the help (among them «slice is not in KBOT_STATUS.md» for the 03EF numbers, this one included); not handled here.
Nothing seen on screen, the tutorial was not played.
