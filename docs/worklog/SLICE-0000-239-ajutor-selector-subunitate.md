# SLICE-0000-239 -- help for the subunit selector (SLICE-0133-01)

## What changed and why

The source selector is gone and «Toate» asks for a subunit where one is needed.

## Files touched

`src/KBot.App/HelpContent/`: `contabil/fereastra.md`, `contabil/nomenclatoare/` (operatii, modificare-operatii,
parteneri, clasificatii), `contabil/vederi/sumar-angajamente.md`, `contabil/efactura/index.md`,
`tours/tur-fereastra.md` (the step now points at `part: subunit`), `tutorials/` (descarcare-angajamente-noi,
ordonare-arbore, clasificatii-adaugare).

## Test results

`Check-Help.ps1 -Coverage`; app build 0 warnings, 0 errors. Not seen on screen.

## Left unverified or deferred

Pictures that show the title bar are the operator's to take again.
