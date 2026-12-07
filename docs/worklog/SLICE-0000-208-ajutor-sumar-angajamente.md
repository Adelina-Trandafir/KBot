# SLICE-0000-208 - ajutor: vederea «Sumar Angajamente» (04.12.2026)

Felia 0097-14. Numarul `0000-208` l-a dat Adelina (04.12.2026).

## Ce s-a schimbat si de ce

Subiect nou `HelpContent/contabil/vederi/sumar-angajamente.md` (`contabil.vederi.sumar-angajamente`, `screens: SumarAngajamenteView`; fără `open:`, butonul fiind în ribbon, nu o vedere a barii din stanga): unde se gaseste (ribbon, Angajamente › Navigare), de unde vin datele (descarcarea automata dupa fiecare conectare, butonul «Descarca din nou»), versiunile si arborele din stanga (versiune noua doar cand lista s-a schimbat; versiunile vechi arata doar partea FOREXE), semnul din coloana «Buget» (credit bugetar FOREXE fata de ultima varianta de buget + rectificari), semnul din coloana «Oper.» si butonul «Sincronizeaza» pe rand, sortarea si filtrarea. Toate sectiunile poarta eticheta `0097-14, 0000-208`.

Completate: `contabil/vederi/index.md`, `contabil/liste.md`, `contabil/ribbon.md` (randul fila «Angajamente»). `help-version.txt`: 2026-12-04.

Scris doar ce vede si face operatorul (fara fisierul Excel, fara selectoare, fara rute).

## Fisiere atinse

`src/KBot.App/HelpContent/contabil/vederi/sumar-angajamente.md` (nou), `contabil/vederi/index.md`, `contabil/liste.md`, `contabil/ribbon.md`, `help-version.txt`.

## Capturi

- **Nouă, de făcut:** `sumar-angajamente` (cu arborele de versiuni; eticheta e în subiect, fara `goto:`: ribbonul nu se poate atinge prin `goto`; `prepare:` spune pasii).
- **De refăcut:** capturile cu fila «Angajamente» a ribbonului (`ribbon-file`, `ribbon-strans`): grupul «Navigare» are un buton in plus.

## Test results

`Check-Help.ps1 -Coverage`: nicio eroare noua pentru fisierele atinse (erorile ramase sunt ale tutorialelor, anterioare). Build KBot.App: vezi 0097-14.

## Ramas

- Turul ghidat nu a fost scris (necerut).
- Subiectul descrie cifrele comparate asa cum sunt in cod; maparea (rezervari / receptii / plati) e inca de confirmat cu operatorul (0097-14), iar vederea nu a fost vazuta pe ecran.
