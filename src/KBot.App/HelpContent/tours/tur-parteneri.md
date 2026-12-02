---
id: tur-parteneri
title: Fereastra «Parteneri»
part: contabil
topic: contabil.nomenclatoare.parteneri
---
## Lista partenerilor
<!-- slice: 0087, 0093, 0000-20, 0093-06, 0000-192, AV19-01, 0000-202 -->
target: ParteneriForm.tree
goto: menu:parteneri
Furnizorii unității, câte unul pe cod fiscal. Lista arată partenerii care apar pe un document (DDF sau ORD); iconița din dreapta capului adaugă și alți parteneri, inclusiv partenerii interni și beneficiarii de burse.

## Listă › Lupa
<!-- slice: 0087, 0000-23 -->
target: ParteneriForm.tree
part: header.search
Caută după o parte din cod sau din denumire. Esc golește căutarea și închide banda.

## Codul fiscal
<!-- slice: 0087, 0000-20 -->
target: ParteneriForm.txtCodFiscal
La Enter sau la ieșirea din câmp, K-BOT întreabă ANAF și completează singur denumirea și adresa. Codul fiscal e obligatoriu, nu poate fi al unității și nu pot exista doi parteneri cu același cod.

## Conturile partenerului
<!-- slice: 0087, 0000-20, AV19-01, 0000-202 -->
target: ParteneriForm.gridConturi
Un partener poate avea mai multe conturi. Scrie IBAN-ul în ultimul rând; banca se completează singură. Bifa «Implicit» alege contul propus pe documente.

## Coduri angajament
<!-- slice: 0087, 0093, 0000-20, 0121-03, AV19-05, 0000-204 -->
target: ParteneriForm.navDetalii
part: item:coduri
Vederea «Coduri angajament»: angajamentele furnizorului, legate de codul lui fiscal: clasificația (doar de citit), contul bancar asociat, codul angajamentului și codul indicatorului. Semnul + din subsolul tabelului adaugă un rând, pe care îl completezi direct în tabel; ✕ de pe un rând îl scoate. Vederea se activează după ce codul fiscal e tastat.

## Solduri inițiale
<!-- slice: AV19-05, AV19-07, 0000-204 -->
target: ParteneriForm.navDetalii
part: item:solduri
Soldurile partenerului pe conturi, pentru anul de lucru; sumele pot fi și negative.

## Beneficiari
<!-- slice: AV19-05, 0000-204 -->
target: ParteneriForm.navDetalii
part: item:beneficiari
Furnizorii care primesc plata facturilor furnizorului partenerului (poprirea). Se aleg din furnizorii unității, în ultimul rând gol.

## Butoanele ferestrei
<!-- slice: 0087, 0000-20, 0093-06, 0000-192 -->
target: KBotRibbon
Ștergere, Renunță, Adăugare și Salvare sunt în dreapta ribbonului, lângă «Închide», care închide fereastra.
