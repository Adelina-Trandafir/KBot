---
id: contabil.nomenclatoare.transport-cadre
title: Transport cadre - pontaj și deconturi de navetă
part: contabil
order: 47
parent: contabil.nomenclatoare
screens: NavetaCadreForm, NavetaPresenceForm, NavetaExpenseForm, NavetaTariffForm, NavetaApprovalForm, NavetaPersonForm, NavetaNewMonthForm, NavetaNomenclatoareForm, NavetaTarifeView, NavetaPersoaneView, NavetaZileView
keywords: naveta, navetă, decont, cadre didactice, profesori, abonament, bilete, autoturism, tren, pontaj, tarif, CJ Prahova, hotărâre CA, închidere lună, persoană nouă, CNP, adaugă lună, nomenclatoare, rute, traseu
---
<!-- slice: SC01-06, SC01-07, 0000-217, 0000-218, AV02-16, 0000-246, SC01-13, 0000-269 -->
Din ribbon, **Introducere date › Transport cadre** se deschide pagina cu pontajul și deconturile de navetă ale cadrelor didactice, pe subunitatea și anul în care lucrezi. Este o pagină simplă a ferestrei principale, nu o fereastră separată: rămâne deschisă când treci la altă pagină și o închizi cu **«Închide»** din ribbon.

Dacă în bara de titlu a aplicației este aleasă varianta **«Toate»**, pagina se deschide totuși: un avertisment îți cere să alegi o subunitate în bara de titlu a aplicației, iar lista **«Subunitate»** se desface singură. Până alegi, nu apare nicio lună și nicio valoare, iar «Persoană nouă» și «Nomenclatoare» sunt gri; după alegere se citesc lunile subunității și subunitatea rămâne aceea cât ține pagina deschisă. Dacă schimbi unitatea, anul sau subunitatea și deschizi din nou **Transport cadre**, pagina veche se închide (te întreabă dacă ai modificări nesalvate) și se deschide una nouă.

În stânga sunt **lunile adăugate** în anul de lucru, fiecare cu **Abonamente**, **Autoturism** și **Bilete**. În dreapta alegi pagina **«Prezență»** sau **«Deconturi»**. Toate butoanele sunt în **ribbon**, în dreapta: **«Adaugă pontaj»** / **«Adaugă decont»** (după pagina deschisă), **«Reîncarcă»**, **«Persoană nouă»**, **«Nomenclatoare»**, iar **«Salvare»** (Ctrl+S) este butonul obișnuit din grupul de editare. Ce modifici ajunge pe server doar la **«Salvare»**.

La capătul din dreapta al fiecărui rând sunt **trei linii**: de acolo alegi **«Fișă»** (deschide rândul) sau **«Șterge»**. Aplicația îți arată numai avertismentele și erorile.

## Adaugă lună
<!-- slice: SC01-11, SC01-07, 0000-218, 0000-258, RBB0-01, 0000-268 -->

O lună apare în arbore numai după ce o adaugi. Apasă **«Adăugare»** din ribbon, în dreapta: se adaugă luna care urmează după ultima din listă. Dacă anul nu are încă nicio lună, alegi prima lună într-o fereastră mică, dintr-o listă cu cele douăsprezece luni ale anului, de la decembrie spre ianuarie; fereastra are butoanele ei, **«Renunță»** și **«Salvează»**, nu cele din ribbon. După decembrie butonul nu mai este activ: lunile următoare se adaugă în anul de lucru următor.

## Prezență
<!-- slice: SC01-12, SC01-06, SC01-07, 0000-217, 0000-218, 0000-259 -->

Pontajul se scrie direct în tabel. Ultimul rând, gol, este rândul de adăugare: alegi **cadrul didactic** fie în coloana **«Cadru didactic»** (după nume), fie în coloana **«CNP»**. Pe măsură ce tastezi, lista arată persoanele care se potrivesc și nu au încă pontaj în lună; **Enter** ia rândul evidențiat în listă, iar **Tab** lasă ce ai scris. După alegere, persoana rândului nu se mai schimbă și apare un nou rând gol.

Dacă scrii un nume sau un CNP care nu există, se deschide fereastra **«Persoană nouă»** cu ce ai scris deja completat; după **«Salvează»**, rândul ia numele și CNP-ul salvate. La **«Renunță»** celula se golește.

Completezi apoi **zilele din programul lunii**, **zilele de prezență**, **concediul** și **suspendarea**; toate pornesc de la 0, iar celelalte absențe se calculează singure. Prezența, concediul și suspendarea la un loc nu pot depăși zilele din program.

**«Zile program»** nu poate depăși zilele lucrătoare ale lunii: zilele de luni până vineri, fără sărbătorile legale care cad în ele. Dacă ții mouse-ul pe celulă, vezi calculul: zilele calendaristice, sâmbetele și duminicile, fiecare sărbătoare și maximul. Pentru asta, zilele libere ale anului trebuie descărcate o dată, din **«Nomenclatoare»**.

Rândul se mai poate completa și din **«Fișă»** (cele trei linii) sau cu **«Adaugă»**.

Dacă schimbi pontajul unei persoane care are deja deconturi, aplicația îți arată fiecare decont cu zilele și suma, vechi și noi, și te întreabă dacă recalculezi. La **«Nu»** nu se schimbă nimic.

> Pontajul nu se mai poate schimba dacă persoana are un decont cu operații contabile sau cu ordin de plată.

## Persoană nouă
<!-- slice: SC01-12, SC01-06, 0000-217, 0000-259, SC01-13, 0000-269 -->

Fereastra se deschide singură când scrii în tabelul de prezență un nume sau un CNP care nu există, sau cu **«Persoană nouă»** din ribbon, în dreapta. Completezi **CNP-ul**, **numele** și, dacă vrei, **adresa** și **orașul din buletin** (în caseta lui, separat de adresă). Fereastra nu are butoane: **«Salvare»** (Ctrl+S) și **«Renunță»** (Ctrl+Q) sunt în ribbon. Dacă CNP-ul scris există deja în unitate, ți se spune îndată ce ai tastat cele 13 cifre, cu numele persoanei. Un CNP greșit sau deja existent nu este primit.

## Deconturi
<!-- slice: SC01-06, 0000-217, SC01-13, 0000-269 -->

În fișa decontului alegi persoana (trebuie să aibă pontaj), **tipul de decont**, ruta, documentul și valoarea lui, zilele de navetă și zilele de bază.

- **Abonament** (auto/naval sau tren): alegi dacă este **«Lunar»** sau **«Săptămânal»**. La un abonament săptămânal scrii zilele pe care le acoperă.
- **Autoturism propriu**: baza este un abonament pentru aceeași rută, iar bonurile de carburant trebuie să acopere suma. Dacă iei din catalog un abonament **săptămânal**, suma se calculează după zilele lui (5, 6 sau 7). Cu **«Alege tarif»**, în loc de traseu alegi **localitatea de plecare** (pornește de la **orașul din buletin** al persoanei) și **localitatea de sosire**, apoi **produsul**; după **«Citește tariful»** aplicația găsește singură **traseul cel mai scurt** din nomenclator între cele două localități. Distanța nu este în kilometri: se ia traseul cu **tariful cel mai mic**.
- **Bilete zilnice**: alegi excepția care le permite.

> Un om poate avea într-o lună **un singur** abonament lunar sau decont cu autoturismul. Al doilea nu este primit, nici în altă subunitate. Abonamentele săptămânale pot fi mai multe.

**Sursa tarifului** poate fi **«Introducere manuală»** sau **«Catalog CJ Prahova»**: cu **«Alege tarif»** din ribbon alegi traseul, cele două stații și produsul, apoi **«Citește tariful»** și **«Folosește tariful»** (Salvare). **Traseul** (și stațiile) se poate **tasta**: lista se restrânge pe măsură ce scrii, fie după **denumire**, fie după **numărul rutei**. Cu tarif din catalog, caseta **«Document justificativ»** se completează singură din datele nomenclatorului CJ Prahova (luna, traseul, stațiile, fișierul și pagina) și nu se scrie de mână.

Ferestrele deconturilor nu au butoane proprii: **«Aplică decontul»** (Salvare, Ctrl+S) și **«Renunță»** (Ctrl+Q) sunt în ribbon.

În subsolul tabelului vezi **totalul** sumelor afișate.

> Un decont cu operații contabile, cu ordin de plată sau legat de un extras nu se mai modifică și nu se mai șterge. Îl poți doar deschide.

## Nomenclatoare
<!-- slice: SC01-12, SC01-10, SC01-09, SC01-08, SC01-07, 0000-218, 0000-255, 0000-257, 0000-259 -->

Butonul **«Nomenclatoare»** din ribbon, în dreapta, deschide o fereastră în care doar consulți. Cât timp e deschisă, ribbon-ul din dreapta arată butoanele ei: **«Descarcă nomenclatoare»**, **«Descarcă zile libere»** și **«Închide»**.

**«Descarcă zile libere»** aduce sărbătorile legale ale anului pe care ai deschis Transport cadre. Din ele se calculează maximul din «Zile program». Se apasă o dată pe an (și din nou dacă se anunță o zi liberă nouă); sărbătorile sunt comune pentru toți utilizatorii. Dacă serviciul de zile libere nu răspunde, primești un mesaj și nu se schimbă nimic.

**«Descarcă nomenclatoare»** aduce tarifele lunii pe care ai deschis Transport cadre de pe site-ul CJ Prahova. Dacă luna are deja tarife în K-BOT, nu se descarcă nimic: se încarcă cele existente. Dacă în K-BOT nu există încă niciun tarif, se aduc mai întâi toate lunile anului, câte are site-ul, și abia apoi se verifică luna cerută; dacă site-ul nu o are încă, primești un mesaj și rămân tarifele lunilor aduse. O lună ale cărei fișiere nu pot fi citite este lăsată pe dinafară și ți se spune care. Descărcarea durează cam un minut pe lună; vezi cât a ajuns în bara de progres și în subsolul arborelui. Când se termină, luna apare în arbore, aleasă. Tarifele sunt comune: odată aduse, le văd toți utilizatorii. Dacă altcineva descarcă în același timp, primești mesajul «Descărcarea nomenclatoarelor este în curs. Așteptați finalizarea.»; după ce se termină, apeși din nou. Dacă site-ul nu are încă luna, sau fișierele lui nu sunt cele așteptate, ți se spune și nu se salvează nimic.

- **«Rute și tarife»**: în stânga alegi anul și luna publicației, sus alegi traseul, iar jos vezi fiecare pereche de stații cu prețul pe bilet și pe abonamente. O căsuță goală înseamnă că publicația nu are preț acolo.
  - **Traseele** (sus) pornesc grupate după **«Plecare»**, localitatea cu care începe numele traseului, cu grupele strânse: apeși pe antetul grupei ca să o desfaci. Toate coloanele se filtrează din antet.
  - **Tarifele** (jos) pornesc grupate după **«Plecare Oraș»**, iar înăuntru după **«Plecare Zonă»** (ce urmează după cratimă), tot strânse. Se filtrează «Plecare Oraș», «Plecare Zonă», «Plecare» și «Sosire». Prețurile lunare și cele săptămânale au câte un titlu comun, **«Lunar»** și **«Săptămânal»**, cu «L–V», «L–S» și «L–D» dedesubt.
  - Dacă nu vrei gruparea, o scoți din meniul coloanei respective (pâlnia din antet), fila **«Grupare»**.
- **«Persoane»**: oamenii din nomenclator, cu CNP și adresă. Cauți din antetul coloanei.
- **«Zile lucrătoare»**: anul pe care ai deschis Transport cadre, **grupat pe luni**. Pe antetul fiecărei luni vezi zilele calendaristice, sâmbetele și duminicile, sărbătorile care cad în zile de lucru și **zilele lucrătoare**; dedesubt, **câte un rând pentru fiecare zi liberă**: data, ziua săptămânii și denumirea. Apeși pe antetul lunii ca să o strângi sau să o desfaci. Subsolul tabelului adună anul. Dacă zilele libere ale anului nu au fost descărcate, ești avertizat, iar sărbătorile și zilele lucrătoare nu se arată.

## Închiderea lunii
<!-- slice: SC01-06, 0000-217 -->

Pe lună, în arbore, apare butonul de meniu: **«Reîncarcă luna»** și **«Închide luna»**. La închidere scrii **hotărârea consiliului de administrație** (număr și dată). Luna închisă apare cu «închisă» (ții mouse-ul pe ea ca să vezi hotărârea) și se poate doar consulta: fișele se deschid pentru citire, iar «Șterge» nu mai apare.
