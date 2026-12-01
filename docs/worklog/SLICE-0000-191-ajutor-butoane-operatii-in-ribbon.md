# SLICE-0000-191 — Ajutor: butoanele ferestrei «Operatii contabile» sunt in ribbon (28.11.2026)

## Ce s-a schimbat si de ce
Felia [AV02-09](SLICE-AV02-09-butoane-operatii-in-ribbon.md). `contabil/nomenclatoare/operatii.md` (introducerea) si `contabil/ribbon.md`
(«Butoanele din dreapta»). Etichete `AV02-09, 0000-191`.

## Fisiere
`src/KBot.App/HelpContent/contabil/nomenclatoare/operatii.md`, `src/KBot.App/HelpContent/contabil/ribbon.md`.

## Teste / verificare
`Check-Help.ps1 -Coverage`: 404 erori in tot ajutorul (de ex. etichete de felii negasite in `KBOT_STATUS.md`); niciuna despre `operatii.md`, `AV02-09` sau
`0000-191`. `help-version.txt` era deja `2026-11-28`.

## Neverificat / amanat
Textul urmeaza codul; nimic vazut pe ecran.
