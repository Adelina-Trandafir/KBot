---
id: contabil.liste
title: Arborii și tabelele — butoanele din cap și din subsol
part: contabil
order: 25
parent: contabil
keywords: arbore, tabel, grila, lupa, cautare, subsol, antet, iconita, strange arborele, filtru, palnie, sortare, sorteaza, ordonare, shift, filtrare, grupare, totaluri, bifeaza tot, butoane
---
<!-- slice: 0025, 0027, 0028, 0000-14, 0035-03, 0000-270 -->
Aproape fiecare vedere are în stânga un **arbore** (lunile, zilele, documentele) și în dreapta un
**tabel**. Amândouă au o bandă **în cap** și una **în subsol**, cu butoane mici. Aici sunt cele care
arată și se poartă la fel peste tot; butoanele proprii fiecărei vederi sunt descrise în topicul ei
(lista de la sfârșit).

Ținând mouse-ul pe orice iconiță afli ce face: fiecare are un bilet cu explicația.

Când dai **clic** (cu orice buton al mouse-ului), biletul dispare imediat și nu mai apare cât rămâi cu
mouse-ul pe același lucru; îl vezi din nou dacă pleci de pe el și revii. Regula e aceeași pentru toate
biletele din K-BOT: butoane, rânduri din arbore, celule din tabel, grafice.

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
<!-- slice: 0028-03, 0029, 0030, DGV0-03, 0000-190, DGV0-15, 0000-212 -->

Pe coloanele care o au, **pâlnia** din dreapta capului de coloană deschide meniul coloanei. Pâlnia apare când treci cu mouse-ul peste antetul coloanei; pe coloanele care au deja un filtru pus
rămâne mereu la vedere. Așa se întâmplă în toate tabelele.

Meniul începe de la marginea din stânga a coloanei și are lățimea ei (dacă coloana e foarte îngustă, meniul
își păstrează lățimea minimă). Se desfășoară în jos, iar colțurile lui sunt drepte.

Meniul se deschide pe **filtru**: sus, caseta de căutare, cu butonul de filtre după condiție în stânga ei
(o condiție în loc de valori bifate: mai mare decât, între două date, conține...; ține cursorul peste el ca să
vezi ce face); dedesubt, lista valorilor de bifat, cu «(Selectează tot)». **OK** aplică filtrul. **Șterge**,
în stânga lui OK, scoate filtrul și apare doar pe coloanele care au deja un filtru pus.

Dacă coloana se poate și grupa, meniul pornește de sus și acoperă capul tabelului: sus rămâne capul coloanei, cu
aceleași culori și același titlu, ca și cum numai el s-ar fi extins în jos, iar în dreapta lui e un buton pătrat de
grupare. Apăsat, arată opțiunile de grupare (grupează după coloana aceasta, crescător / descrescător, bandă de antet
și de subsol pentru fiecare grup, grupuri care se pot strânge); apăsat încă o dată, te întoarce la filtru.
Dacă coloana nu se poate grupa, meniul se deschide chiar sub capul coloanei.

Sortarea se face cu un clic pe numele coloanei (vezi mai jos).

Semnul din antet spune în ce stare e coloana:

| Semnul | Înseamnă |
|--------|----------|
| pâlnie simplă | coloana nu e filtrată |
| pâlnie cu **plus verde** | e pus un filtru pe valorile bifate |
| pâlnie cu **creion** | e pusă o condiție din butonul de filtre după condiție |
| pâlnie cu literele **A** și **Z** | coloana e și filtrată, și sortată |

Când pe o coloană e pus un filtru, tabelul nu arată toate rândurile.

<!-- capture: liste-meniu-coloana | caption: Meniul unei coloane: Sortare, Filtrare, Grupare | goto: view:istoric | prepare: Selectați un angajament cu istoric și apăsați pâlnia unei coloane. | redo: 2026-10-17 20:00 | why: 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor; 0114-05: arborii nu mai au iconita de descarcare a extraselor (cea cu cardul din lista angajamentelor a plecat; descarcarea e butonul din ribbon) -->

## Sortarea cu un clic pe antet
<!-- slice: DGV0-13, 0000-210 -->

Un clic pe **numele unei coloane** sortează tabelul după ea. Așa se întâmplă în toate tabelele, în afară de coloanele cu butoane
sau cu bară de progres și de coloana de bife care bifează tot.

| Ce faci | Ce se întâmplă |
|---------|----------------|
| un clic | tabelul se sortează **crescător** după coloana aceasta (orice altă sortare dispare) |
| încă un clic | se sortează **descrescător** |
| încă un clic | sortarea dispare, iar rândurile revin în ordinea de la început |
| **Shift** + clic | coloana se **adaugă** la sortare, după cele de dinainte: ele rămân cheile principale, iar ea ordonează rândurile care au aceeași valoare în ele |
| **Shift** + clic pe o coloană deja adăugată | coloana rămâne în sortare, dar **își schimbă sensul** (crescător ↔ descrescător) |
| încă un **Shift** + clic | coloana **iese** din sortare |

Fiecare coloană sortată are în antet, în colțul din stânga, un semn mic (titlul rămâne unde era; dacă se ating, semnul acoperă o parte din titlu): literele **A–Z** cu o săgeată în jos pentru crescător,
literele **Z–A** pentru descrescător (în «Modificare operații» semnul e făcut din bare: săgeată în sus și bare
crescătoare pentru crescător, săgeată în jos pentru descrescător).

Dacă tabelul e **grupat**, grupurile rămân întregi: un clic pe coloana după care e grupat schimbă doar sensul grupurilor
(crescător ↔ descrescător), iar o sortare pe altă coloană ordonează rândurile **în interiorul** fiecărui grup.

## Derularea unei liste lungi
<!-- slice: DGV0-14, 0000-211 -->

Când derulezi un tabel mai lung decât fereastra, rândurile **urmează bara de derulare pe loc**, fie că trăgi de cursorul ei, fie că
apeși o săgeată sau șina ei, fie că învârți rotița mouse-ului. Cât derulezi, în colțul din dreapta-sus al tabelului, sub antet, apare
mesajul **«Înregistrarea n / t»**:

| Cifra | Înseamnă |
|-------|----------|
| **n** | numărul rândului de sus (primul de sub antet) |
| **t** | câte rânduri are tabelul, **după filtre** |

Mesajul dispare singur cât timp nu mai derulezi (după aproape o secundă; cât ții cursorul apăsat rămâne). Nu apare când tabelul se
mută singur, de exemplu când te muți cu tastele pe un rând care nu se vedea.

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
| Sumar Angajamente | [Sumar Angajamente](topic:contabil.vederi.sumar-angajamente) |
| Extrase de cont | [Extrase de cont](topic:contabil.vederi.extrase) |
| Ordonanțare | [Ordonanțare](topic:contabil.vederi.ord) |
| Fundamentare | [Documentul de fundamentare](topic:contabil.ddf) |
| Note corecție | [Note de corecție](topic:contabil.notecab) |
| Clasificații cheltuieli, Parteneri | [Nomenclatoare](topic:contabil.nomenclatoare) |
