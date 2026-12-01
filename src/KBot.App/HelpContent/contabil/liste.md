---
id: contabil.liste
title: Arborii și tabelele — butoanele din cap și din subsol
part: contabil
order: 25
parent: contabil
keywords: arbore, tabel, grila, lupa, cautare, subsol, antet, iconita, strange arborele, filtru, palnie, sortare, filtrare, grupare, totaluri, bifeaza tot, butoane
---
<!-- slice: 0025, 0027, 0028, 0000-14 -->
Aproape fiecare vedere are în stânga un **arbore** (lunile, zilele, documentele) și în dreapta un
**tabel**. Amândouă au o bandă **în cap** și una **în subsol**, cu butoane mici. Aici sunt cele care
arată și se poartă la fel peste tot; butoanele proprii fiecărei vederi sunt descrise în topicul ei
(lista de la sfârșit).

Ținând mouse-ul pe orice iconiță afli ce face: fiecare are un bilet cu explicația.

## Capul arborelui
<!-- slice: 0027, 0035 -->

| Unde | Ce este |
|------|---------|
| **stânga** — dosarul | doar semnul arborelui; nu se apasă |
| **lupa** | deschide **banda de căutare** peste arbore: scrii și arborele arată doar ce se potrivește. **Esc** golește căutarea și închide banda; un nou clic pe lupă o închide și el |
| **dreapta** (unde există) | butonul propriu vederii: opțiunile listei, graficul rezervărilor, fereastra Asocieri, modul de afișare al extraselor |

## Subsolul arborelui
<!-- slice: 0025-07, 0027-02, 0034 -->

- **Textul** din subsol («Actualizează», «Adaugă», «Perioade», «Note»...) spune la ce e bun subsolul
  în vederea respectivă.
- **Iconița din dreapta** și, unde există, **cea din stânga** sunt butoane: fac acțiunea din biletul
  lor (de exemplu reîmprospătează din FOREXE sau adaugă un document).
- **Butonul de strângere** (Istoric, Fundamentare, Ordonanțare, Note corecție) îngustează arborele
  la o fâșie, ca tabelul din dreapta să aibă tot locul. Cât e strâns, ținând mouse-ul pe un rând
  vezi rândul întreg, ieșit spre dreapta; încă un clic pe buton desface arborele.

<!-- capture: liste-subsol-arbore | caption: Subsolul unui arbore, cu butonul de strângere și iconița din dreapta | goto: view:ord | prepare: Selectați un angajament cu ordonanțări; ținteți doar subsolul arborelui. | redo: 2026-10-17 20:00 | why: 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor; 0114-05: arborii nu mai au iconita de descarcare a extraselor (cea cu cardul din lista angajamentelor a plecat; descarcarea e butonul din ribbon) -->

## Cât se deschide un document
<!-- slice: 0078-08 -->

Când alegi un rând care deschide un document PDF (în arborele angajamentelor, în Fundamentare,
Ordonanțare, Note corecție sau în lista «Fișiere»), cât timp Adobe încă îl deschide **nu poți
alege alt rând**: clicul și săgețile nu fac nimic, iar cursorul arată că programul lucrează.
Arborele se deblochează singur când Adobe a terminat — de obicei în câteva secunde, cel mult într-un
minut. Derularea, lupa și butoanele din cap și din subsol merg în continuare.

## Capul tabelului: pâlnia fiecărei coloane
<!-- slice: 0028-03, 0029, 0030, DGV0-03, 0000-190 -->

Pe coloanele care o au, **pâlnia** din dreapta capului de coloană deschide meniul coloanei, cu trei
file. Pâlnia apare când treci cu mouse-ul peste antetul coloanei; pe coloanele care au deja un filtru pus
rămâne mereu la vedere. Așa se întâmplă în toate tabelele.

| Fila | Ce poți face |
|------|--------------|
| **Sortare** | «Sortează Crescător», «Sortează Descrescător», «Resetează sortarea» |
| **Filtrare** | bifezi valorile de păstrat («(Selectează tot)», căutare «Caută…»); «Operatori filtru» pentru o condiție (mai mare decât, între două date...); «Șterge Filtrul» |
| **Grupare** | «Grupează după coloana aceasta», crescător / descrescător, bandă de antet și de subsol pentru fiecare grup, grupuri care se pot strânge |

**OK** aplică, **Anulează** renunță.

Semnul din antet spune în ce stare e coloana:

| Semnul | Înseamnă |
|--------|----------|
| pâlnie simplă | coloana nu e filtrată |
| pâlnie cu **plus verde** | e pus un filtru pe valorile bifate |
| pâlnie cu **creion** | e pusă o condiție din «Operatori filtru» |
| pâlnie cu literele **A** și **Z** | coloana e și filtrată, și sortată |

Când pe o coloană e pus un filtru, tabelul nu arată toate rândurile.

<!-- capture: liste-meniu-coloana | caption: Meniul unei coloane: Sortare, Filtrare, Grupare | goto: view:istoric | prepare: Selectați un angajament cu istoric și apăsați pâlnia unei coloane. | redo: 2026-10-17 20:00 | why: 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor; 0114-05: arborii nu mai au iconita de descarcare a extraselor (cea cu cardul din lista angajamentelor a plecat; descarcarea e butonul din ribbon) -->

## Subsolul tabelului
<!-- slice: 0017-01, 0028-02 -->

- **TOTAL / TOTALURI** — rândul de jos însumează coloanele cu sume, **doar pentru rândurile care se
  văd** (după filtre).
- **«+»** în dreapta subsolului (în Nomenclatoare: rectificări, coduri de angajament) adaugă un rând
  nou, care se completează direct în tabel.

## Esc într-un tabel în care scrii
<!-- slice: 0010-08 -->

Când scrii într-o celulă, **Esc** renunță la ce ai scris în ea și celula revine cum era. Un **al doilea Esc**, apăsat imediat după
primul, **anulează tot rândul**:

- un rând **nou**, adăugat de tine (cu «+» sau din rândul gol de la sfârșitul tabelului), **dispare**; unde nu poate dispărea,
  se golește;
- un rând care **exista deja** revine la ce avea înainte să-l modifici.

Dacă nu ai schimbat nimic în rând, Esc nu face nimic în tabel: fereastra se închide ca de obicei.

## Bifează / debifează tot
<!-- slice: 0060, 0000-07 -->

Într-un tabel cu o coloană de bife (de exemplu «Ce recepții reîmprospătez?» sau «Golește jurnale»),
iconița din **capul coloanei de bife** bifează tot; încă un clic debifează tot.

## Butoanele fiecărei vederi
<!-- slice: 0000-14, AV01-13 -->

| Vedere / fereastră | Unde sunt descrise |
|--------------------|--------------------|
| Lista angajamentelor | [Fereastra principală](topic:contabil.fereastra) |
| Rezervări | [Rezervări](topic:contabil.vederi.rezervari) |
| Recepții | [Recepții](topic:contabil.vederi.receptii) |
| Plăți, Istoric, Sumar | [Plăți](topic:contabil.vederi.plati), [Istoric](topic:contabil.vederi.istoric), [Sumar](topic:contabil.vederi.sumar) |
| Extrase de cont | [Extrase de cont](topic:contabil.vederi.extrase) |
| Ordonanțare | [Ordonanțare](topic:contabil.vederi.ord) |
| Fundamentare | [Documentul de fundamentare](topic:contabil.ddf) |
| Note corecție | [Note de corecție](topic:contabil.notecab) |
| Clasificații cheltuieli, Parteneri | [Nomenclatoare](topic:contabil.nomenclatoare) |
