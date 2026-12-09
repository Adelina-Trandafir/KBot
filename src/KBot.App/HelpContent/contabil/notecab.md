---
id: contabil.notecab
title: Operațiuni necorelate și note de corecție CAB
part: contabil
order: 60
parent: contabil
screens: CabNoteForm, CabNoteReceiptForm, NoteCabView, CabNoteVizualizarePage, CabNoteDocumentPage
keywords: operatiuni necorelate, necorectate, errrrrrrrrr, nota contabila, corectie cab, f1135
open: view:notecab
---
<!-- slice: 0084, 0088 -->
Când FOREXE nu poate lega o plată de un angajament, o arată în tabelul **«Operațiuni
necorectate»** de pe pagina de start, cu angajamentul **«ERRRRRRRRRR»**. K-BOT citește tabelul
la fiecare conectare și te ajută să faci **nota contabilă de corecție CAB** (formularul F1135).

## Unde le găsești
<!-- slice: 0084, 0088, 0113, 0114, 0113-01 -->

- Imediat după conectarea la FOREXE, dacă sunt operațiuni noi, se deschide singură fereastra de
  corectare.
- Oricând, din ribbon: **Angajamente › Verificări › «Operațiuni necorelate»**. Butonul apare doar cât
  există operațiuni necorelate.
- Rândurile pe care le-ai omis nu mai apar aici; se regăsesc în **«Operațiuni omise»** (vezi mai jos).
- Fereastra de corectare se deschide ca fereastră peste fereastra principală; o închizi cu «Ieșire» sau cu Esc.

<!-- capture: operatiuni-necorelate | caption: Fereastra de corectare a operațiunilor necorelate | goto: menu:operatiuni_necorelate | prepare: E nevoie de cel puțin o operațiune necorelată în baza unității. Deschideți-o din ribbon, Angajamente › Verificări › «Operațiuni necorelate». | redo: 2026-12-08 10:40 | why: 0113-01: fereastra e o fereastră cu bara ei de titlu, mai mică decât spațiul de lucru, nu o pagină a ferestrei principale; CAB0-06: un singur buton «Salvează» -->

## Cum faci nota
<!-- slice: 0088, 0113, 0088-06, 0088-09, 0000-167, CAB0-01, CAB0-06, 0000-222, CAB0-10 -->

1. Pentru fiecare operațiune alegi **angajamentul** și **indicatorul** căruia îi aparține.
   Un rând complet primește o bifă. Cele două căsuțe **«Simbol cont»** se completează singure, din
   sectorul, sursa și clasificația operațiunii, respectiv ale indicatorului ales. Dacă una rămâne
   goală, rândul de jos îți spune de ce și o scrii tu. **«Data operațiunii inițiale»** este o casetă
   de dată cu calendar: o scrii (zz.ll.aaaa) sau o alegi din calendarul care se deschide cu butonul din
   dreapta ei sau cu F4.
2. Apeși **«Salvează»**. Butonul se aprinde când cel puțin un rând este bifat și salvează **doar
   rândurile bifate**, câte o notă pentru fiecare număr de notă. Rândurile salvate dispar din tabel, iar ce
   ai completat pe celelalte rămâne. Fereastra se închide când nu mai rămâne niciun rând. Dacă un rând
   nebifat avea numărul unei note care se salvează, K-BOT te întreabă și îi dă următorul număr liber.
3. K-BOT face PDF-ul fiecărei note salvate. Nota **nu se încarcă în CAB la salvare**: nu are încă
   semnăturile. O semnezi în vederea **«Note corecție»**, apoi o trimiți de acolo cu **«Trimite în CAB»**
   (mai jos).

### Un rând care nu se corectează de aici
<!-- slice: 0088-06, CAB0-06, 0000-222 -->

Unele rânduri sunt operațiuni făcute de mână în FOREXE, fără documente în K-BOT. Pe ele nu poți
face nota de aici. Alege rândul în tabel și apasă **«Omite rândul»** (K-BOT te întreabă dacă ești sigur).
Rândul dispare din tabel.

Un rând omis **rămâne omis**: nu mai apare în fereastra de corectare, nu mai este numărat în
**«Operațiuni necorelate»** (nici în meniu, nici în ribbon) și nu mai apare la conectările următoare,
până îl reiei tu.

Ca să-l reiei: **Meniu › «Operațiuni omise»** (sau din ribbon, **Angajamente › Verificări › «Operațiuni omise»**).
Butonul apare doar cât există rânduri omise. Fereastra arată doar rândurile omise; alegi unul și apeși
**«Reia rândul»**: se întoarce în «Operațiuni necorelate».

Închiderea («Închide» din ribbon sau Esc) nu salvează nimic în plus: operațiunile rămân în K-BOT și le reiei data viitoare.

## Vederea «Note corecție»
<!-- slice: 0088, 0097, 0000-14, 0078-08, 0000-137 -->

Apare doar pe un angajament pentru care s-a făcut cel puțin o notă de corecție (altfel butonul ei nu se vede în bara vederilor).
Lupa din capul arborelui caută o notă; butonul de strângere din subsol («Note») îngustează arborele.
Arată notele care privesc angajamentul selectat: arborele cu notele, rândurile lor și pagina
**Document**, unde documentul se generează cât timp nu e semnat și se descarcă după ce e semnat.
Cât Adobe încă deschide documentul, arborele nu primește altă notă —
[Cât se deschide un document](topic:contabil.liste).

Nota se trimite în CAB cu butonul **«Trimite în CAB»** din ribbon, în grupul **«Note corecție»** (în dreapta, lângă «Închide»): se aprinde când ai ales o notă în arbore (pe o lună rămâne stins) și îți cere o confirmare înainte de încărcare. Pentru o notă deja trimisă își schimbă numele în **«Trimite din nou în CAB»**. Când salvezi o notă nouă din fereastra de corectare, vederea apare singură în bara vederilor, fără să închizi aplicația.

### Ștergerea unei note
<!-- slice: CAB0-09, 0000-234 -->

O notă **nesemnată** se șterge cu clic dreapta pe ea în arbore, apoi **«Șterge nota»**. Pe o lună, **«Șterge TOATE
notele lunii»** apare doar dacă nicio notă din lună nu e semnată. K-BOT întreabă întâi; după ștergere, operațiunile
notei se întorc în **«Operațiuni necorelate»** și le poți corecta din nou. După ultima notă a angajamentului,
vederea «Note corecție» dispare din bara vederilor.

O notă cu cel puțin o semnătură nu are meniu și nu se șterge. O notă trimisă în CAB fără semnături se poate șterge
din K-BOT (întrebarea te avertizează), dar ștergerea **nu o retrage din FOREXE**.

### Semnarea notei
<!-- slice: CAB0-04, CAB0-07, CAB0-08, ADB0-04, ADB0-05, 0000-221, 0000-222, 0000-226, 0000-233 -->

**Prima semnătură este a directorului**: nota salvată apare la el, în «Documente de semnat», fără să faci
tu vreun document. A doua se pune după ce a semnat el.

Semnezi pe pagina **Document**: întâi validezi nota cu butonul din formular, apoi semnezi. Documentul semnat
trebuie **salvat** (dacă fereastra de salvare nu apare singură, apeși «Salvare» în Adobe). Cum se salvează,
K-BOT îl trimite pe server și îți spune. Nu trece la altă notă înainte de salvare: semnătura s-ar pierde.

După «Salvare», documentul din fereastră nu mai primește clicuri și taste; la fiecare clic pe documentul semnat
K-BOT îți spune că trebuie redeschis. Pentru a doua semnătură, pusă imediat sau mai târziu, **redeschide nota din
arbore**: K-BOT aduce documentul de pe server și semnezi în a doua casetă.

Până la prima semnătură, documentul există doar pe calculatorul tău: pe server nu ajunge nimic nesemnat.
Ca să faci documentul, K-BOT are nevoie de legătura cu serverul.

### XML-ul notei
<!-- slice: CAB0-02, 0000-220 -->

Pe pagina **Vizualizare**, butonul **«Generează XML»** salvează XML-ul notei alese, unde spui tu. Îl poți
aduce în formularul «Nota contabilă corecție CAB» cu butonul lui, **«IMPORT XML»**. Butonul din K-BOT se
aprinde când ai ales o notă în arbore (pe o lună rămâne stins).

<!-- capture: note-corectie | caption: Vederea «Note corecție» | goto: view:notecab | prepare: Selectați un angajament pentru care s-a făcut o notă de corecție. | redo: 2026-12-08 10:40 | why: CAB0-02: butonul «Generează XML» pe pagina Vizualizare; 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor; 0114-05: arborii nu mai au iconita de descarcare a extraselor (cea cu cardul din lista angajamentelor a plecat; descarcarea e butonul din ribbon) -->
