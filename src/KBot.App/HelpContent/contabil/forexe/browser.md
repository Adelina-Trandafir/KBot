---
id: contabil.forexe.browser
title: Vederea «Browser FOREXE»
part: contabil
order: 40
parent: contabil.forexe
screens: BrowserView
keywords: browser, pagina forexe, deschide angajament, creeaza angajament in forexe, angajament nou in forexe, esti sigur, sunteti sigur, confirmare, receptie pe aceeasi data, doua receptii, mini-meniu, marire pagina, zoom
open: view:browser
---
<!-- slice: 0070, 0074 -->
Cât timp ești conectat la FOREXE, bara de vederi are **Browser FOREXE**: pagina FOREXE a
robotului, direct în fereastra K-BOT.

<!-- capture: browser-forexe | caption: Vederea «Browser FOREXE» cu un angajament deschis | goto: view:browser | prepare: Conectați-vă la FOREXE și selectați un angajament în listă. | redo: 2026-10-17 20:00 | why: 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor; 0114-05: arborii nu mai au iconita de descarcare a extraselor (cea cu cardul din lista angajamentelor a plecat; descarcarea e butonul din ribbon) -->

- Când **selectezi un angajament** în listă cu vederea deschisă, robotul îl deschide singur în
  FOREXE (pagina «Modificare» a angajamentului) și se oprește acolo.
- Când **cauți și deschizi un angajament direct în pagină**, lista din K-BOT îl selectează și ea,
  fără să pornească robotul din nou.

> Pagina este FOREXE-ul real: ce salvezi aici se salvează în FOREXE.

## Ce face K-BOT după o salvare făcută în pagină
<!-- slice: 0073, 0076, 0097-07 -->

K-BOT urmărește pagina. Când salvezi în ea **un angajament nou**, **o recepție** sau **o
rezervare**, K-BOT preia singur modificarea, fără să mai apeși iconița de descărcare:

| Ce ai salvat | Ce face K-BOT |
|--------------|---------------|
| un angajament nou | descarcă direct angajamentul nou, din pagina în care ești: antetul, indicatorii cu bugetul lor și istoricul (nu mai reîmprospătează lista de angajamente); la sfârșit, lista din stânga derulează la angajamentul nou și îl selectează, ca să vezi că s-a adăugat |
| o recepție (nouă sau modificată) | descarcă acea recepție |
| o rezervare | păstrează rândurile modificate și te întreabă «Ați terminat modificarea rezervărilor?» — **DA** le preia acum, **NU** te lasă să continui și te întreabă din nou după următoarea salvare |

### Schimbi data unei receptii
<!-- slice: 0076-01 -->

Dacă modifici în pagină **data unei recepții** (deschizi recepția cu ochiul, schimbi data și salvezi), K-BOT știe că e **aceeași recepție** și îi schimbă data, cu tot cu istoricul ei. Nu mai apare o recepție nouă lângă cea veche.

Dacă K-BOT nu poate spune care recepție din ziua veche este (de exemplu sunt mai multe în aceeași zi, cu aceeași valoare), te anunță și te întreabă dacă salvezi totuși descărcarea: la **Da**, recepția cu data nouă se creează ca recepție nouă, iar cea veche rămâne cu istoricul ei; la **Nu**, nu se salvează nimic și schimbarea rămâne păstrată pentru următoarea descărcare.

### Nu incepi o rezervare cat alta asteapta revizia
<!-- slice: 0114-26, 0000-120 -->

Dacă angajamentul are **rezervări fără revizie** de fundamentare (în vederea «Rezervări» au încă «+»), în pagină **nu poți începe o rezervare nouă** — nici cu **«Adaugă»**, nici deschizând (ochiul) o rezervare existentă. K-BOT arată un mesaj cu zilele rezervărilor care așteaptă, iar rezervarea nu începe. Mergi în vederea «Rezervări», apasă «+» pe fiecare rezervare până nu mai rămâne niciuna și abia apoi lucrezi în pagină. Dacă nu vrei această oprire, debifează din **Setări › FOREXE** «Oprește rezervarea nouă dacă angajamentul are rezervări fără revizie de fundamentare». Vezi [Rezervări](topic:contabil.vederi.rezervari).

### Motivul unei rezervări se păstrează pentru revizie
<!-- slice: 0127-01, 0000-151 -->

La salvarea unei rezervări, FOREXE cere un **motiv**. Dacă lucrezi în această vedere, K-BOT păstrează motivul
pe care l-ai scris, pe angajament și pe indicatorul salvat. Când generezi apoi revizia din vederea «Rezervări»
(«+»), câmpul **Descriere scurtă** al editorului DDF vine completat cu el; îl poți schimba.

- Dacă ai salvat **același indicator** de mai multe ori înainte de revizie, motivele lui se unesc cu «; ».
- Dacă revizia cuprinde **indicatori diferiți** cu motive diferite, motivele nu se amestecă: fiecare apare cu
  codul indicatorului, despărțite prin « | ».
- «Descriere scurtă» ține cel mult 255 de caractere. Un motiv mai lung se taie, iar K-BOT te avertizează; textul
  întreg rămâne în descrierea lungă.
- Rezervările făcute în alt fel (de exemplu de robot, sau în FOREXE deschis în alt browser) nu au motiv păstrat:
  revizia primește descrierea obișnuită (tipul operației).

Robotul lucrează la o singură preluare odată. Dacă salvezi altceva cât încă preia, K-BOT îți spune
și nu preia a doua operațiune: descarcă angajamentul din iconița lui după ce se termină.

## Un angajament nou făcut direct în FOREXE
<!-- slice: 0097-02, 0114 -->

Din ribbon, **Angajamente › Adăugare › «Creează în FOREXE»** te duce la formularul
«Angajament nou» din pagina FOREXE:

1. în lista de angajamente nu mai rămâne nimic selectat;
2. se deschide vederea **Browser FOREXE**;
3. robotul duce pagina la formularul «Angajament nou» și se oprește acolo.

De aici completezi și salvezi tu, ca în FOREXE. După salvare, K-BOT preia singur angajamentul nou
(vezi tabelul de mai sus).

Dacă nu ești conectat la FOREXE, K-BOT îți cere întâi conectarea. Cât robotul lucrează la altceva,
aștepți să termine și alegi din nou.

## Întrebările «Sunteți sigur...?» din pagină
<!-- slice: 0097-02 -->

Când lucrezi tu în pagină și FOREXE te întreabă dacă ești sigur (de exemplu la «Renunță»), K-BOT
răspunde singur **«Da»**, iar fereastra cu întrebarea se închide.

Ferestrele în care ai **ceva de completat** (de exemplu motivul unei rezervări) rămân deschise:
le completezi și le confirmi tu.

## Două recepții pe aceeași dată
<!-- slice: 0097-02 -->

Când adaugi o **recepție nouă** în pagină și alegi o dată pe care angajamentul are deja o
recepție, K-BOT te întreabă — după ce ieși din câmpul datei sau, cel târziu, când apeși
«Salvează»:

> «Angajamentul are deja o recepție cu data ... NU este recomandat să aveți mai multe recepții
> pe aceeași dată. Continuați cu această dată?»

- **«Nu, schimb data»** te lasă în formular, cu cursorul în câmpul datei;
- **«Da, continui»** păstrează data; pentru data aceea nu mai ești întrebat a doua oară.

Poți salva și așa, dar e mai bine să alegi altă dată.

## Mini-meniul K-BOT din pagină
<!-- slice: 0073, 0097-02, 0114-32 -->

În colțul paginii FOREXE stă un mic meniu **K-BOT**: **−**, **+** și **100%** micșorează și
măresc pagina, iar rândul de sub ele spune dacă K-BOT urmărește o operațiune începută de tine.
Îl poți muta trăgându-l de titlu și îl poți strânge din săgeata de lângă titlu.

Dacă te încurcă, îl ascunzi din **Setări › FOREXE › Browser**: «Arată mini-meniul K-BOT în pagina
FOREXE...» — [Setări și aspect](topic:contabil.setari). K-BOT urmărește în continuare ce salvezi.
