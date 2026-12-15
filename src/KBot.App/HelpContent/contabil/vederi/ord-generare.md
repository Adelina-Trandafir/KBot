---
id: contabil.ord.generare
title: Ordonanțări noi (și ștergerea lor)
part: contabil
order: 71
parent: contabil.vederi.ord
screens: OrdZiuaForm
keywords: ordonantare noua, adauga ordonantare, generare in lot, plati neordonantate, ziua, sterge ordonantarea
open: view:ord
---
<!-- slice: 0049, 0049-01 -->
O ordonanțare se face **din plăți**: acoperă plățile **neordonanțate** ale unei zile. Plățile
vin din vederea [Plăți](topic:contabil.vederi.plati).

Înainte de orice ordonanțare nouă (una sau în lot), K-BOT verifică asocierea recepțiilor: dacă o
recepție are ca ultim instantaneu unul cu altă valoare decât a ei, ordonanțarea **nu se face** și
ți se oferă fereastra de asociere — vezi [Cazuri speciale](topic:contabil.asocieri.cazuri).

## O ordonanțare, pentru o zi
<!-- slice: 0049-01, 0049-02, 0107, RBB0-01, 0000-268 -->

Două drumuri:

- **Din vederea Plăți** — semnul **«+»** de pe o **zi** (apare doar pe zilele cu plăți
  neordonanțate). Ziua e chiar cea apăsată, deci nu mai e întrebată.
- **Din vederea Ordonanțare** — «Adaugă ordonanțare…» (clic dreapta pe un rând deja ales) sau iconița «Adaugă» din
  subsolul arborelui. K-BOT întreabă întâi **ziua**:

<!-- capture: ord-ziua | caption: Fereastra «Ordonanțare nouă» — alegerea zilei | goto: view:ord | prepare: Clic dreapta pe arborele ordonanțărilor › «Adaugă ordonanțare…». | redo: 2026-10-17 20:00 | why: 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor; 0114-05: arborii nu mai au iconita de descarcare a extraselor (cea cu cardul din lista angajamentelor a plecat; descarcarea e butonul din ribbon) -->

Alegi ziua și apeși **«Generează»**. K-BOT pregătește ordonanțarea din plățile zilei și o
deschide în [editor](topic:contabil.ord.editor). **Nimic nu se scrie până nu apeși «Salvare»**,
în dreapta ribbonului, cât e deschis editorul.
<!-- slice: ORD0-02, 0000-264 -->

Dacă ziua are **peste 25 de parteneri**, editorul te avertizează de la început: plățile zilei
trebuie împărțite pe mai multe ordonanțări.

## Generare în lot
<!-- slice: 0049-01, 0101, 0107 -->

**«Generare în lot…»** (clic dreapta pe un rând deja ales din vederea Ordonanțare) face câte o ordonanțare pentru
**fiecare zi** cu plăți neordonanțate a angajamentului. Semnul **«+»** de pe o **lună**, în
vederea Plăți, face același lucru doar pentru acea lună.

- K-BOT spune întâi câte zile și câte ordonanțări estimate sunt și cere confirmarea.
- Fiecare zi se generează și **se salvează direct**, fără editor și fără alte întrebări.
- Când toate zilele s-au generat, **nu apare niciun mesaj de final**: vederile Ordonanțare și Plăți se reîncarcă singure și vezi acolo rezultatul.
- **La prima eroare generarea se oprește** și spune ziua și motivul. Ordonanțările salvate până
  acolo **rămân salvate**; după ce rezolvi cauza, reiei — zilele deja acoperite nu se mai propun.

## Ștergerea
<!-- slice: 0033, 0097, 0107 -->

**«Șterge ordonanțarea»** (clic dreapta pe o ordonanțare deja aleasă) cere confirmarea cu numărul, data și
totalul. Odată cu ordonanțarea se șterg beneficiarii, rândurile de plată, documentele
justificative, atașamentele și PDF-ul semnat de pe server. **Plățile acoperite redevin
neordonanțate**, deci pot intra într-o ordonanțare nouă.

**Toate odată**: clic dreapta pe o **lună** aleasă › «Șterge TOATE ordonanțările lunii», sau pe rădăcina
«Toate ordonanțările» › «Șterge TOATE ordonanțările». K-BOT cere o singură confirmare, cu numărul și
totalul lor, apoi le șterge pe rând. Dacă una nu se poate șterge, se oprește acolo și spune câte
s-au șters până atunci; celelalte rămân.

O ordonanțare **semnată** (fie și cu o singură semnătură) nu se mai șterge: pe ea nu apare meniul,
iar pe o lună sau pe rădăcină ștergerea tuturor nu se oferă cât timp printre ele e una semnată.

După o ștergere reușită K-BOT nu mai arată niciun mesaj: ce s-a șters (beneficiari, rânduri,
documente, plăți eliberate) se scrie în jurnalul de mesaje — **Setări › Jurnal**.

După orice salvare sau ștergere, vederile «Ordonanțare» și «Plăți» se reîncarcă singure.
