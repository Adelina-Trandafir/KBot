---
id: contabil.ribbon
title: Ribbonul (banda de comenzi)
part: contabil
order: 21
parent: contabil
screens: AvacontMain.ribbon
keywords: aplicatie cab, adaugare angajament, jurnale conturi, ribbon, banda, file, fila, grup, comenzi, meniu, MENIU, unde e meniul, unde a disparut meniul, strange ribbonul, ascunde banda, inchide macheta, iesire, adaugare angajamente, nomenclatoare, configurare, administrare, unitate
---
<!-- slice: 0114, 0114-02, 0114-04, 0114-05, 0000-85, 0000-88, 0000-89, 0114-06, 0114-07, 0114-09, 0114-10, 0114-11, 0000-90, 0123-01, 0000-119, 0123-02, 0123-05, AV01-04, 0114-31 -->
Sus, sub bara de titlu, fereastra principală are **ribbonul**: o bandă cu **file** — **Configurări**, **Introducere date**, **Aplicație CAB**,
**E-Factura**, **VERCON**, **ADECHIT** (ultimele două apar **doar când unitatea are date** în VERCON, respectiv în ADECHIT). La pornire e aleasă fila **Aplicație CAB**. Fiecare filă are butoane strânse în **grupuri**, cu numele grupului dedesubt.
Ribbonul a luat locul butonului **MENIU**: tot ce era în meniu e acum aici. Ținând mouse-ul pe un buton vezi o
etichetă care spune ce face. În dreapta benzii cu file scrie utilizatorul conectat.

<!-- capture: ribbon-file | caption: Ribbonul, fila «Aplicație CAB», cu butonul «Închide» în dreapta | prepare: Deschideți «Lista angajamentelor» din ribbon (Aplicație CAB › Navigare), ca butonul «Închide» să se vadă. Alegeți fila «Aplicație CAB» și prindeți toată lățimea ribbonului. | redo: 2026-12-05 12:00 | why: 0114-31: fila «Angajamente» se numește «Aplicație CAB» (cu grupurile «Extrase» și «Semnare»), «Adăugare» are un singur buton, «Unitate» a plecat din Configurări; înainte, 0114-15/16: grupul vederii poate avea mai multe butoane (Rezervari, Receptii); 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor -->

## Butonul «Istoric»
<!-- slice: 0097-09 -->

În dreapta, imediat înainte de **«Închide»**, butonul **«Istoric»** deschide [istoricul navigării](topic:contabil.fereastra).
Rămâne acolo indiferent de fila sau vederea aleasă, inclusiv când grupurile machetei și ale vederii se schimbă.
Pe pagina «Acasă» rămâne vizibil chiar dacă nu ai o machetă de închis. Când ribbonul este strâns, apare în banda cu file.

Din listă revii la o machetă deschisă sau redeschizi una închisă. Afișarea butonului se schimbă din
**Setări › Aplicație › Generale › «Arată istoricul în ribbon»**, bifată implicit.

Headerul etichetei butonului este **«Istoricul navigarii (CTRL+TAB)»**. Scurtătura **Ctrl+Tab** deschide selectorul
cu miniaturile machetelor deschise, în ordinea ultimei utilizări: ții Ctrl apăsat, parcurgi cu Tab (sau Shift+Tab în
sens invers), apoi eliberezi Ctrl pentru confirmare. Esc anulează. Funcționează și când butonul este ascuns —
[Istoricul navigării](topic:contabil.fereastra).

## Filele și butoanele
<!-- slice: 0114, 0118, 0119, 0114-01, 0114-04, 0114-05, 0000-76, 0000-88, 0000-89, 0114-06, 0114-07, 0114-09, 0114-10, 0114-11, 0000-90, 0123-01, 0000-119, AV01-13, AV02-05, 0000-177, 0114-31, SC01-06, 0000-217 -->

| Fila | Grupul | Butoanele |
|------|--------|-----------|
| **Configurări** | Date | **Clasificații**, **Parteneri**, **Plan de conturi**, **Jurnale Conturi** (jurnalele contabile ale unității), **Șabloane** — [Nomenclatoare](topic:contabil.nomenclatoare), [Jurnale](topic:contabil.nomenclatoare.jurnale) |
| | Configurare | **Jurnal activitate** — [Jurnal activitate](topic:contabil.jurnal); **Configurare K-BOT** — [Setări și aspect](topic:contabil.setari); **Istoric versiuni** — [Actualizarea K-BOT](topic:contabil.actualizare) |
| **Introducere date** | Introducere Date | **Operații** — operații diverse, facturi și plăți — [Operații contabile](topic:contabil.nomenclatoare.operatii); **Transport cadre** — pontaj și deconturi de navetă — [Transport cadre](topic:contabil.nomenclatoare.transport-cadre) |
| | Modificare Date | **Modificare operații** — lista operațiilor contabile, cu filtre și ștergere — [Modificare operații](topic:contabil.nomenclatoare.modificare-operatii) |
| **Aplicație CAB** | Navigare | **Lista angajamentelor** — arborele de angajamente cu vederile lor — [Fereastra principală](topic:contabil.fereastra); **Sumar Angajamente** — lista angajamentelor active din FOREXE, comparată cu K-BOT — [Sumar Angajamente](topic:contabil.vederi.sumar-angajamente) |
| | Adăugare | **Adăugare Angajament** (cu «+») — un clic deschide un meniu cu **Creează în FOREXE** — [Vederea «Browser FOREXE»](topic:contabil.forexe.browser) — și **Creează în K-BOT** — [Angajament nou](topic:contabil.ddf.nou) |
| | Verificări | **Operațiuni necorelate** — **apare doar când ai operațiuni necorelate de rezolvat** — [Operațiuni necorelate](topic:contabil.notecab) |
| | Extrase | **Extrase** — toate extrasele de cont ale unității — [Extrase de cont](topic:contabil.vederi.extrase) |
| | Semnare | **Documente de semnat** — **apare doar când ai documente care așteaptă semnătura ta**, ultimul buton al filei — [Documente de semnat](topic:director.lista) |
| **E-Factura** | E-Factura | **Cumpărare** (facturile primite), **Vânzare** (facturile emise) — [E-Factura](topic:contabil.efactura) |
| | ANAF | **Token ANAF** — [Tokenul ANAF](topic:contabil.efactura.token); **Sincronizează facturi primite** a trecut în grupul din dreapta al machetei «Cumpărare» (vezi mai jos) |
| **VERCON** | Vercon | **Rapoarte** — rapoartele gestiunii, cu perioadă, selecția datelor, previzualizare PDF și export Excel — [VERCON: Rapoarte](topic:contabil.vercon.rapoarte); **Trimite la Vercon** — trimite facturile primite la Vercon — [Trimiterea la Vercon](topic:contabil.efactura) |
| **ADECHIT** | ADECHIT | **Rapoarte** — rapoartele evidenței, cu previzualizare PDF și export Excel — [ADECHIT: Rapoarte](topic:contabil.adechit) |

Un buton care lucrează pe lista angajamentelor («Creează în K-BOT», «Creează în FOREXE», «Operațiuni necorelate») o
aduce întâi pe ecran.

Datele unității ca emitent de facturi și conturile ei (fostele «Date Unitate» și «Conturi Unitate» din Configurări) sunt acum pe o pagină a Setărilor, **Setări › Unitate** — [Setări](topic:contabil.setari).

<!-- capture: ribbon-configurari | caption: Fila «Configurări» a ribbonului | prepare: Alegeți fila «Configurări» a ribbonului. | redo: 2026-12-05 12:00 | why: 0114-31: «Jurnale» se numește «Jurnale Conturi», grupul «Unitate» a plecat din Configurări; înainte, 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor -->

## Strângerea ribbonului
<!-- slice: 0114, 0114-02, 0000-85, 0114-24, 0000-100 -->

Ca să ai mai mult loc pentru lucru, ribbonul se poate **strânge**: **dublu clic** pe numele unei file sau clic pe
**săgeata** din dreapta lui. Rămân doar numele filelor, iar butoanele din dreapta («Închide» și, când e cazul, «Asociază parteneri») se fac mici, lângă ele.
Cât ribbonul e strâns, un **clic pe o filă** îi arată butoanele **doar pentru o clipă**, peste fereastră, fără să mute ce ai deschis dedesubt, ca în Office. Panoul se închide singur după ce ai apăsat un buton, la un clic în altă parte, la **Esc** sau când treci în altă fereastră; un clic pe o casetă din panou (de exemplu perioada de adus la facturile primite) îl ține deschis. Alt clic pe aceeași filă îl închide, iar un clic pe altă filă îi arată butoanele ei.
Ca să desfaci ribbonul la loc, dă **dublu clic** pe o filă sau clic pe **săgeata** din dreapta. K-BOT ține minte cum l-ai lăsat și pornește data viitoare la fel.

<!-- capture: ribbon-strans | caption: Ribbonul strâns: doar numele filelor, cu «Închide» mic | prepare: Deschideți «Lista angajamentelor», apoi dați dublu clic pe numele unei file din ribbon. După captură, desfaceți ribbonul la loc cu dublu clic pe o filă. | redo: 2026-12-05 12:00 | why: 0114-31: fila «Angajamente» se numește «Aplicație CAB» (cu grupurile «Extrase» și «Semnare»), «Adăugare» are un singur buton, «Unitate» a plecat din Configurări; înainte, 0114-15/16: grupul vederii poate avea mai multe butoane (Rezervari, Receptii); 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor -->

## Ribbon compact
<!-- slice: 0114-24, 0000-100, RBB0-01, 0000-268 -->

Pe un ecran mic ribbonul poate ocupa prea mult. În **Setări › Aplicație** bifezi **«Panglica din fereastra principală e compactă (iconițe și text mai mici)»**: butoanele au iconițe și text mai mici, rândurile sunt mai strânse și ribbonul ia mai puțin din înălțimea ferestrei. Se aplică imediat, fără repornire; debifat, ribbonul are mărimea obișnuită — [Setări](topic:contabil.setari).

## Grupurile «EDITARE» și «Import / Export»
<!-- slice: RBB0-01, 0000-268 -->

Când pagina sau fereastra de pe ecran are ceva de adăugat, modificat, salvat, adus sau scris într-un fișier, butoanele apar în dreapta ribbonului, mereu în aceleași două grupuri, pe orice filă:

| Grupul | Butonul | Scurtătura |
|--------|---------|------------|
| **EDITARE** | **«Adăugare»** | Ctrl+N |
| | **«Modificare»** | Ctrl+M |
| | **«Salvare»** | Ctrl+S |
| | **«Renunță»** | Ctrl+Q |
| **Import / Export** | **«Import»** | Ctrl+O |
| | **«Export»** | Ctrl+E |

**«Închide»** are scurtătura **Ctrl+W**.

- Se văd numai butoanele de care are nevoie ce e pe ecran; un buton stins (gri) există, dar nu se poate folosi acum.
- O scurtătură merge numai cât butonul ei **se vede și nu e stins**. Merge și cu ribbonul strâns. Cât e deschis un mesaj sau o casetă de alegere, scurtăturile nu fac nimic.
- Ținând mouse-ul pe buton vezi ce anume adaugă sau salvează pe pagina aceea, cu scurtătura lângă titlu.
- Butoanele din ferestrele mici (cele de jos, ca «Salvează» și «Renunță») rămân cum erau, fără scurtături.

## Butoanele din dreapta: «Închide» și cele ale paginii
<!-- slice: 0113, 0114, 0114-02, 0114-03, 0084-04, 0000-85, 0114-15, 0114-16, 0000-91, AV01-13, 03EF-01, 03EF-02, 03EF-03, 0000-171, 03EF-08, 0000-172, 0113-02, 0000-187, AV02-09, 0000-191, 0093-06, 0000-192, AV03-06, 0000-197, 0113-05, 0000-198, DISP-06, DISP-07, 0000-266, 0000-267, RBB0-01, 0000-268 -->

La fereastra **«Dispoziții bugetare»**, în dreapta stau, în grupul **EDITARE**, **«Adăugare»**, **«Modificare»** (numai la cele existente), **«Salvare»** și **«Renunță»** — [Dispoziții bugetare](topic:contabil.nomenclatoare.dispozitii-bugetare).

Butoanele din dreapta ribbonului stau pe **orice filă**, și cu ribbonul strâns. Ajutorul nu mai are buton aici: îl deschizi cu **F1** sau cu **?** din bara de titlu — [Ajutorul](topic:contabil.ajutor).

- **Grupul machetei** — în dreapta panoului, chiar lângă «Închide», pe orice filă; numele lui spune macheta de pe ecran și are doar butoanele ei: la **lista angajamentelor** (cu toate vederile ei) — «Editează grupe» și «Descarcă extrase»; la **«Extrase de cont»** — «Descarcă extrase»; la **«Facturi primite»** (E-Factura › Cumpărare) — «Sincronizează facturi primite», al cărui clic deschide sub el lista perioadelor (ca subsolul «Actualizează» al arborelui). Dispare când macheta se schimbă.
- **Grupul vederii** — un grup cu nume (numele vederii), în stânga grupului machetei, despărțit de el printr-o linie subțire; pe orice filă. Are butoane doar pentru **vederea de pe ecran** a listei angajamentelor; grupul dispare când treci la altă vedere fără butoane sau la altă machetă:
  - **Sumar** — **«Asociază parteneri»** (stins, gri, când angajamentul n-are document de fundamentare) — [Vederea «Sumar»](topic:contabil.vederi.sumar);
  - **Rezervări** — **«Grafice»**, butonul documentului de fundamentare (își schimbă numele: «Definitivează», «Derulează» sau «Generează PDF final»; când e rândul unei rezervări noi, în locul lui stă **«Adăugare»** din grupul EDITARE) și **«Repară...»** (apare doar când angajamentul are rezervări greșite) — [Vederea «Rezervări»](topic:contabil.vederi.rezervari);
  - **Contări** (în fereastra «Facturi primite») — **«Ascunde...»** (pune factura în arhivă); adăugarea, salvarea, renunțarea și exportul (arhivă ZIP sau fișier XML) sunt în grupurile **EDITARE** și **Import / Export** — [Contări](topic:contabil.efactura);
  - **Recepții** — **«Asociază recepții»** și **«Reface din istoric...»** (apare doar când angajamentul are recepții cu lanțul neînchis) — [Vederea «Recepții»](topic:contabil.vederi.receptii).
- **«Închide»** — închide **macheta de pe ecran** (Extrase de cont, Clasificații cheltuieli, un editor, Setări…). Dacă ai
  modificări nesalvate, macheta te întreabă, ca înainte. Din **lista angajamentelor** te întoarce la
  [«Acasă»](topic:contabil.acasa), fără să piardă angajamentul și vederea alese. Pe pagina «Acasă» butonul nu
  există: **K-BOT se închide doar din X-ul ferestrei**, din dreapta sus.

- **«Restaurează»** — apare în stânga lui «Închide» **doar cât o fereastră e mărită**: o readuce la mărimea ei, cu
  bara ei de titlu — [Pagini și ferestre](topic:contabil.fereastra).

Tasta **Esc** închide macheta, la fel ca înainte.

Cât e deschisă o **fereastră** peste pagină (un editor, graficul rezervărilor, «Grupe de angajamente»…), ribbonul
răspunde **doar în dreapta**: **«Închide»** închide fereastra, nu pagina de sub ea, iar grupurile machetei și vederii de
dedesubt dispar până se închide. **«Istoric»** stă stins — [Pagini și ferestre](topic:contabil.fereastra).
La fereastra **«Operații contabile»**, în dreapta stau **«Salvare»** și **«Renunță»** din grupul **EDITARE**, pentru pagina din față, iar pe pagina
«Salarii» **«Adăugare»** (stat nou sau document nou), **«Modificare»** și **«Șterge stat»** —
[Operații contabile](topic:contabil.nomenclatoare.operatii).
La [editorul de ordonanțare](topic:contabil.ord.editor) și la [editorul DDF](topic:contabil.ddf.editor), în dreapta stă **«Salvare»**, în grupul
**EDITARE**.
<!-- slice: ORD0-02, 0000-264, 0051-05, 0000-265, RBB0-01, 0000-268 -->
La fereastra **«Parteneri»** stau în dreapta **«Ștergere»** și, în grupul EDITARE, **«Adăugare»**, **«Salvare»** și **«Renunță»**, plus grupul
ei de sincronizare cu ANAF — [Parteneri](topic:contabil.nomenclatoare.parteneri).

## Unde găsești ce era în MENIU
<!-- slice: 0114, 0118, 0119, AV01-13, 0114-31 -->

| Înainte | Acum, în ribbon |
|---------|-----------------|
| MENIU › Adăugare angajamente... › Angajament nou | Aplicație CAB › Adăugare › **Adăugare Angajament › Creează în K-BOT** |
| MENIU › Adăugare angajamente... › Creează angajament în FOREXE | Aplicație CAB › Adăugare › **Adăugare Angajament › Creează în FOREXE** |
| MENIU › (!) Operațiuni necorelate | Aplicație CAB › Verificări › **Operațiuni necorelate** |
| MENIU › Extrase | Aplicație CAB › Extrase › **Extrase** |
| MENIU › Nomenclatoare › Clasificații cheltuieli / Parteneri | Configurări › Date |
| pictograma din stânga a arborelui › descarcă extrasele | grupul din dreapta al ribbonului › **Descarcă extrase** (cât e pe ecran lista angajamentelor sau «Extrase de cont») |
| MENIU › E-Factura | E-Factura › E-Factura › **Vânzare** |
| MENIU › Jurnal activitate | Configurări › Configurare › **Jurnal activitate** |
| MENIU › Configurare K-BOT | Configurări › Configurare › **Configurare K-BOT** |
| Setări › pagina «Istoric versiuni» | Configurări › Configurare › **Istoric versiuni** |
| butonul din bara de titlu a ferestrei de facturi › Date Unitate / Conturi Unitate | Setări › **Unitate** |
| fereastra de facturi › Token ANAF | E-Factura › ANAF |
| fereastra de facturi › Sincronizează facturi primite | grupul din dreapta al machetei «Cumpărare»; clicul deschide lista perioadelor |
| rotița listei › Editează grupe... | grupul din dreapta al listei angajamentelor › **Editează grupe** |
| pictogramele din capul și din subsolul arborelui de rezervări (grafic, document de fundamentare, repară) | grupul **Rezervări** din dreapta ribbonului › **Grafice**, butonul documentului, **Repară...** |
| pictogramele din capul și din stânga subsolului arborelui de recepții (legături, refacere din istoric) | grupul **Recepții** din dreapta ribbonului › **Asociază recepții**, **Reface din istoric...** |
| fereastra de facturi › Facturi primite | E-Factura › E-Factura › **Cumpărare** |
