# SLICE-0000-204 — Ajutor: restul pentru furnizori si sume negative (01.12.2026, feliile AV19-05, AV19-07)

## Ce s-a schimbat

Turul si tutorialul «Parteneri» merg pe lista de vederi (Coduri, Solduri, Beneficiari) in loc de tabelele ascunse; `ord-editor.md` descrie lista
«Plătit către»; `efactura/index.md`: alegerea partenerului nu se mai tine minte si contarea cere partener in unitate; `plan-conturi.md` si
`parteneri.md`: sumele pot fi negative. Etichete `AV19-05, AV19-07, 0000-204`.

## Verificare

`tools\HelpCheck\Check-Help.ps1` (static): fara erori pentru fisierele atinse. Nevazut pe ecran.

## Ramas

Capturile `parteneri`, `parteneri-anaf`, `ord-editor` si `efactura-cumparare` de refacut.
