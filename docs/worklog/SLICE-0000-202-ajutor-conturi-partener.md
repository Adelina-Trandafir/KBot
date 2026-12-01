# SLICE-0000-202 — Ajutor: conturile partenerului (01.12.2026, felia AV19-01)

## Ce s-a schimbat si de ce

Fereastra «Parteneri», ordonantarile, «Facturi si plati» si «Contari» arata altfel conturile partenerului.

## Fisiere atinse

`src/KBot.App/HelpContent/`: `contabil/nomenclatoare/parteneri.md` (sectiune noua «Conturile partenerului», cele doua
alegeri noi), `tours/tur-parteneri.md` si `tutorials/parteneri.md` (pasul de cont trece pe `gridConturi`),
`contabil/vederi/ord-editor.md`, `contabil/nomenclatoare/operatii.md`, `contabil/efactura/index.md`. Etichete
`AV19-01, 0000-202`.

## Verificare

`tools\HelpCheck\Check-Help.ps1` (static). Textul nu a fost vazut pe ecran.

## Ramas

Capturile `parteneri`, `parteneri-anaf`, `ord-editor` (daca exista), operatii «Facturi si plati» si `efactura-cumparare`
de refacut.
