---
id: tur-plati
title: Vederea «Plăți»
part: contabil
topic: contabil.vederi.plati
---
## Arborele plăților
<!-- slice: 0017, 0017-04, 0049-01 -->
target: PlatiView.tree
goto: view:plati
Lunile, apoi zilele; o zi strânge toate plățile ei. O zi verde are numai încasări.

## Arbore › Lupa
<!-- slice: 0027, 0000-23 -->
target: PlatiView.tree
part: header.search
Caută în arbore o lună sau o zi. Esc golește căutarea și închide banda.

## Arbore › Semnul «+»
<!-- slice: 0049-01, 0000-23, 0000-30 -->
target: PlatiView.tree
part: node.icon
Stă pe zilele și pe lunile care au plăți neordonanțate. Pe o zi face o ordonanțare din plățile ei; pe o lună, câte una pentru fiecare zi a lunii. Când nu mai există plăți neordonanțate, semnul nu se vede; apare din nou când intră o plată nouă, încă neordonanțată (de exemplu după o descărcare din FOREXE).

## Plățile nodului ales
<!-- slice: 0017 -->
target: PlatiView.grid
Clasificația, plătitorul, numărul documentului, data și suma fiecărei plăți a nodului ales.

## Tabel › Pâlnia unei coloane
<!-- slice: 0028-03, 0030, 0000-23, DGV0-03, 0000-190, DGV0-15, 0000-212 -->
target: PlatiView.grid
part: header.filter
Deschide meniul coloanei, cu lista valorilor de bifat (și, unde coloana se poate grupa, un buton de grupare sus). Pe o coloană filtrată semnul se schimbă: plus verde pentru valori bifate, creion pentru o condiție, literele A și Z când e și sortată. Pâlnia apare când treci cu mouse-ul peste antetul coloanei; unde e pus un filtru rămâne la vedere.

## Tabel › TOTALURI
<!-- slice: 0017-01, 0000-23 -->
target: PlatiView.grid
part: footer
Rândul de jos însumează plățile care se văd după filtre.

## Extrasul bancar
<!-- slice: 0080-02 -->
target: PlatiView.detailPane
Extrasul bancar al plății selectate. «Fără extras bancar asociat» înseamnă că plata nu are extras legat de ea.
