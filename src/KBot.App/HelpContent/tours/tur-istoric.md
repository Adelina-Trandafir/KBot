---
id: tur-istoric
title: Vederea «Istoric»
part: contabil
topic: contabil.vederi.istoric
---
## Filtrele
<!-- slice: 0022, 0000-20 -->
target: IstoricView.pnlFiltre
goto: view:istoric
Clasificație ▾ lasă doar clasificațiile bifate, Tip rând ▾ doar rândurile de un anumit tip (rezervări, plăți, recepții...), Data ▾ doar anumite luni sau zile. Reset renunță la toate filtrele.

## Arborele
<!-- slice: 0022, 0095, 0000-20 -->
target: IstoricView.tree
«Tot istoricul», apoi lunile și zilele. Clic pe o lună sau o zi restrânge lista la ea; clic pe «Tot istoricul» o arată întreagă.

## Arbore › Lupa
<!-- slice: 0027, 0000-23 -->
target: IstoricView.tree
part: header.search
Caută în arbore o lună sau o zi. Esc golește căutarea și închide banda.

## Arbore › Strânge arborele
<!-- slice: 0027-02, 0000-23 -->
target: IstoricView.tree
part: footer.collapse
Îngustează arborele la o fâșie, ca lista din dreapta să aibă tot locul. Cât e strâns, ținând mouse-ul pe un rând îl vezi întreg; încă un clic îl desface.

## Rândurile de istoric
<!-- slice: 0022, 0000-20 -->
target: IstoricView.grid
Fiecare rezervare, recepție și plată a angajamentului, așa cum le are FOREXE.

## Tabel › Pâlnia unei coloane
<!-- slice: 0028-03, 0030, 0000-23, DGV0-03, 0000-190, DGV0-15, 0000-212 -->
target: IstoricView.grid
part: header.filter
Deschide meniul coloanei, cu lista valorilor de bifat (și, unde coloana se poate grupa, un buton de grupare sus). Bifezi valorile pe care vrei să le vezi; fără nicio bifă se văd toate. Pe o coloană filtrată semnul se schimbă: plus verde pentru valori bifate, creion pentru o condiție, literele A și Z când e și sortată. Pâlnia apare când treci cu mouse-ul peste antetul coloanei; unde e pus un filtru rămâne la vedere.

## Tabel › Totaluri
<!-- slice: 0022, 0000-23 -->
target: IstoricView.grid
part: footer
Rândul de jos însumează rezervările, recepțiile și plățile care se văd.

## Descrierea și observațiile
<!-- slice: 0022, 0000-20 -->
target: IstoricView.pnlDetaliu
Aici se văd întregi descrierea și observațiile rândului selectat.
