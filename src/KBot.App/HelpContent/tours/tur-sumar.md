---
id: tur-sumar
title: Vederea «Sumar»
part: contabil
topic: contabil.vederi.sumar
---
## Datele angajamentului
<!-- slice: 0011, 0000-14, 0000-20 -->
target: SumarView.pnlHeader
goto: view:sumar
Sus stau datele angajamentului selectat în arbore: codul, data din FOREXE, data creării și a definitivării, starea, dacă a fost încărcat sau preluat și descrierea.

## Asociază parteneri
<!-- slice: 0084-02, 0084-03, 0084-04, 0114-03, 0000-28, 0000-30, 0000-84, 0000-85 -->
Butonul stă în ribbon, în grupul «Sumar» din dreapta, înaintea lui «Închide», și se vede doar cât e pe ecran vederea «Sumar». E stins (gri) când angajamentul nu are un document de fundamentare (se face din vederea «Rezervări», cu semnul «+»). Deschide o fereastră popup în care asociezi angajamentul cu unul sau mai mulți parteneri: îi alegi din listă, apeși «Asociază», apoi «Salvează».

## Indicatorii
<!-- slice: 0011, 0000-20 -->
target: SumarView.grid
Câte un rând pentru fiecare indicator (clasificație): creditul bugetar și totalurile de rezervări, recepții, plăți, revizii DDF și ordonanțări.

## Tabel › Capul coloanelor
<!-- slice: 0028, 0000-23 -->
target: SumarView.grid
part: header
Titlurile coloanelor. Tragi de marginea dintre două titluri ca să lărgești sau să îngustezi o coloană.

## Tabel › Pâlnia unei coloane
<!-- slice: 0028-03, 0030, 0000-23, DGV0-03, 0000-190, DGV0-15, 0000-212 -->
target: SumarView.grid
part: header.filter
Deschide meniul coloanei, cu lista valorilor de bifat (și, unde coloana se poate grupa, un buton de grupare sus). Pe o coloană filtrată semnul se schimbă: plus verde pentru valori bifate, creion pentru o condiție, literele A și Z când e și sortată. Pâlnia apare când treci cu mouse-ul peste antetul coloanei; unde e pus un filtru rămâne la vedere.

## Tabel › TOTALURI
<!-- slice: 0017-01, 0000-23 -->
target: SumarView.grid
part: footer
Rândul de jos însumează ce se vede după filtre.
