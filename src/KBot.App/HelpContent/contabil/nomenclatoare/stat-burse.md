---
id: contabil.nomenclatoare.stat-burse
title: Stat burse - elevi, absențe și statul lunar
part: contabil
order: 48
parent: contabil.nomenclatoare
screens: BurseStatForm, BurseElevForm, BurseListaImportForm, BursePreluareForm, BurseAlegeForm, BurseValoriForm
keywords: burse, bursă, stat de burse, elevi, absențe nemotivate, merit, socială, tehnologică, mame minore, vacanțe, clase, centralizator, numerar, preluare în burse, secretar
---
<!-- slice: BRS0-02, 0000-260 -->
**Stat burse** pregătește statul lunar de burse: lista de elevi, absențele, calculul și validarea. Se deschide din ribbon, **Introducere date › Stat burse**, pe subunitatea aleasă în bara de titlu. Secretarul are butonul **«Stat burse»** jos în fereastra lui și alege subunitatea chiar în fereastră.
<!-- slice: 0000-262, BRS0-05, 0000-263, BRS0-06, DGV0-18, RBB0-01, 0000-268 -->

Cât fereastra e deschisă, **«Adăugare»**, **«Import»** și **«Nomenclatoare»** stau în dreapta ribbonului. Secretarul, care nu are ribbon, le are în fereastră, unde primele două se numesc **«Adaugă»** și **«Importă lista»**.

Anul școlar este cel al **anului de date** deschis: pentru 2026 ține din septembrie 2026 până în august 2027. În stânga sunt **lunile adăugate**, fiecare cu clasele ei; în dreapta sunt paginile **«Beneficiari»**, **«Absențe»** și **«Stat de plată»**. Alegând o clasă în stânga vezi numai elevii ei. **«Reîncarcă»**, jos sub listă, citește din nou datele.

În «Beneficiari» poți **filtra** după elev, clasă, titular și bancă și poți **grupa** după clasă sau bancă (butonul din capul coloanei); clasele stau în ordinea lor, de la pregătitoare în sus. În subsol este numărul elevilor; în «Stat de plată», totalurile la **«Cuantum»** și **«Sumă»**.

## Lista de elevi
<!-- slice: BRS0-02, 0000-260, RBB0-01, 0000-268 -->

Prima listă se face cu **«Import»**: **«Citește din Excel»** ia fișierul cu burse (o foaie pe bancă), iar **«Preia din «Burse»»** ia beneficiarii deja trecuți în pagina Burse în anul școlar (aceștia nu au clasă; o completezi în fișă).

- Pentru fiecare text din coloana «Tip bursa» (de exemplu «orfan» sau «venit mic») alegi o singură dată **ce bursă este**; aplicația ține minte.
- Un copil este recunoscut după **CNP-ul titularului și numele copilului**. Dacă titularul are deja alți copii și numele nu se potrivește, alegi în coloana **«Este elevul»** dacă e unul dintre ei sau **«Copil nou»**.
- Un titular poate avea mai mulți copii.
- Un rând greșit din fișierul Excel oprește tot importul: corectezi fișierul și îl citești din nou.

Un elev se adaugă de mână cu **«Adăugare» › «Adaugă elev»**, iar fișa lui se deschide cu butonul de la capătul rândului. În fișă completezi clasa, cine primește banii (CNP, nume, IBAN, banca, virament sau numerar) și **bursele aprobate**, pe rândul gol de jos. O bursă se dă pe luni întregi și nu se șterge: o închei cu **«Până la»** și un motiv. Un **supliment** este un rând separat, cu suma lui.

## Vacanțe, clase și confirmările școlii
<!-- slice: BRS0-02, 0000-260, 0000-262, BRS0-05 -->

Înainte de primul calcul, în **«Nomenclatoare»**, paginile **«Vacanțe»** și **«Clase»** (apeși **«Salvează»** după ce le completezi):

- **Vacanțe**: toate vacanțele anului școlar, inclusiv cea de vară și vacanța mobilă a județului.
- **Clase**: clasele se adaugă pe rândul gol. La clasele terminale completezi **sfârșitul cursurilor** și **data rezultatelor** examenului.

În tabelul de beneficiari alegi, unde e cazul, **«Socială vara»** (primește sau nu în iulie și august) și **«Examen»** (prezent sau absent). Alegerea se salvează pe loc.

## Absențe
<!-- slice: BRS0-02, 0000-260 -->

Pentru fiecare lună cu cursuri treci **absențele nemotivate** ale fiecărui elev cu bursă; **0** înseamnă confirmat fără absențe, iar câmpul gol înseamnă necompletat. De la 10 absențe (60 pentru mame minore) alegi **decizia**: «Suspendată» sau «Restabilită». Apasă **«Salvează absențele»**.

## Nomenclatoare: valorile și regulile de calcul
<!-- slice: BRS0-03, 0000-261, 0000-262, BRS0-05 -->

Pagina **«Valori și reguli»** din **«Nomenclatoare»** arată cuantumurile, pragurile și termenele, fiecare cu **actul, articolul și sursa** lui. Sus sunt **edițiile**: de când și până când se aplică fiecare. Alegi o lună și vezi ediția folosită pentru ea; alegând altă ediție vezi valorile ei, iar coloana **«Înainte»** arată ce era în ediția precedentă, acolo unde s-a schimbat. Valorile sunt aceleași pentru toate unitățile și nu se modifică din aplicație.

Un stat păstrează ediția cu care a fost calculat: butonul de la capătul unui rând din «Stat de plată» o deschide. Pentru o lună mai veche se folosesc valorile lunii ei, chiar dacă plata se face mai târziu.

## Calculul și validarea
<!-- slice: BRS0-02, 0000-260, 0000-262, BRS0-05, RBB0-01, 0000-268, BRS0-07 -->

Adaugă luna cu **«Adăugare» › «Adaugă stat»**, apoi în «Stat de plată» apasă **«Calculează»**. Fiecare rând arată cuantumul, zilele, suma și explicația. Sumele sunt în lei întregi. În lunile cu vacanță, bursa de merit și cea tehnologică se dau pentru zilele de curs; bursa socială se dă întreagă.

Calculul pornește de la toate zilele de luni până vineri, inclusiv sărbătorile legale. Din acest total se scad doar zilele de luni până vineri din vacanțele elevilor. Descărcarea listei de sărbători legale este opțională pentru calcul.

Un rând cu **«DE LĂMURIT»** spune ce lipsește (absențe, clasă, vacanțe, confirmare). Cât există astfel de rânduri, statul nu se poate valida. După ce completezi, apasă din nou «Calculează», apoi **«Validează»**.

Un stat validat nu se mai modifică. Pentru o corecție, apasă **«Revizie nouă»** și scrie motivul; după ce statul a fost preluat în Burse, revizia nu mai este disponibilă.

## Preluarea în Burse
<!-- slice: BRS0-02, 0000-260 -->

Contabilul apasă **«Preia în Burse»**, bifează lunile validate, scrie **luna contabilă** și apasă **«Previzualizează»**. Pentru fiecare poziție vezi ce se întâmplă: se adaugă, se leagă de un rând deja existent, sau rămâne nepreluată (conflict de sumă ori date lipsă). **«Preia»** scrie rândurile în pagina [Burse](help:contabil.nomenclatoare.operatii#burse); operarea și ordinele de plată se fac acolo, ca de obicei. Sumele în numerar nu se preiau.

## Documentele
<!-- slice: BRS0-02, 0000-260 -->

**«Exportă în Excel»** face un fișier cu trei foi din aceeași variantă salvată: **statul nominal**, **centralizatorul** și **lista de numerar**. Un stat nevalidat este marcat «ÎN LUCRU».
