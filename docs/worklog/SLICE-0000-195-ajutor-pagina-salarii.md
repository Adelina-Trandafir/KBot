# SLICE-0000-195 - ajutor: pagina «Salarii»

Data: 29.11.2026, felia AV03-04 (si regulile din AV03-03).

## Ce s-a schimbat
- `src/KBot.App/HelpContent/contabil/nomenclatoare/operatii.md`: titlu, ecranele `SalariiPage` si `SalariiStatNouForm`,
  cuvinte cheie, sectiunea noua «Salarii» (incarcare, tabele, taste, calcul, randuri cu operatii, salvare); introducerea
  vorbeste de pagini, nu de «ambele». Etichete `AV03-04, AV03-03, 0000-195`.

## Verificare
- `tools\HelpCheck\Check-Help.ps1 -Coverage -Map`. Textul nevazut pe ecran; fara capturi si fara tur ghidat.

## Ramas
- Capturi dupa ce pagina e vazuta de operator.
