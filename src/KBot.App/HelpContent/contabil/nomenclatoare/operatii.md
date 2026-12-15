---
id: contabil.nomenclatoare.operatii
title: Operații contabile - operații diverse, facturi și plăți, salarii
part: contabil
order: 46
parent: contabil.nomenclatoare
screens: OperatiiSabloaneForm, OperatiiDiversePage, FacturiPlatiPage, SalariiPage, SalariiStatNouForm, SalariiDocumentForm, BursePage, BurseImportForm
keywords: operații diverse, facturi, plăți, ordin de plată, OP, factură nouă, notă contabilă, introducere operații, OP9, OPuri, salarii, stat de salarii, ștat, ANG, VA, PC, PN, rețineri, plată card, numerar, arbore state, stat nou, redenumire stat, ștergere stat, document de salarii, document nou, modifică document, șterge document, burse, bursa, import Excel, beneficiari burse, elevi, titular cont
---
<!-- slice: AV02-03, AV02-04, 0000-176, AV02-05, 0000-177, 0000-178, AV02-06, 0000-180, AV02-09, 0000-191, AV03-04, 0000-195, AV03-12, 0000-196, AV03-06, 0000-197, AV20-08, AV20-09, AV20-10, 0000-205, AV20-12, AV20-13, 0000-206, AV20-14, 0000-207, 0113-07, AV02-11, 0000-235, AV02-12, 0000-236, 0133-01, 0000-239, AV02-13, 0000-241, RBB0-01, 0000-268 -->
Din ribbon, fila **Introducere date › Introducere Date › Operații** se deschide fereastra **«Operații contabile»**, în care înregistrezi operațiile contabile pornind de la șabloane.
Ca și **«Șabloane»**, se deschide peste fereastra principală și lucrează în **anul** ales în bara de titlu în clipa deschiderii.
Partenerul se alege dintr-o listă în care poți și **scrie** ca să o restrângi. În bara de titlu a ferestrei apare lista **«Subunitate»**, **aceeași** ca în fereastra principală (fiecare alegere vine cu sursa și programul ei), dar fără «Toate»: aici lucrezi pe **o singură subunitate** odată, ca să nu vezi aceiași parteneri de mai multe ori. Fereastra se deschide pe subunitatea aleasă în fereastra principală; dacă acolo e «Toate», fereastra se deschide totuși: un avertisment îți cere să alegi o subunitate în bara de titlu, iar lista **«Subunitate»** se desface singură, ca să vezi de unde alegi (până alegi, paginile rămân goale). Când alegi altă subunitate, ea se schimbă **și în fereastra principală** (și rămâne așa după închidere), iar paginile se citesc din nou pentru ea (și te întreabă dacă salvezi ce ai lăsat necompletat).
Dacă la deschidere nu există o subunitate pe care să lucreze, fereastra afișează **o singură dată** un avertisment cu cauza, iar paginile rămân goale: unitatea nu are nicio subunitate activă pentru anul ales (o creezi sau o activezi în [«Plan de conturi»](topic:contabil.nomenclatoare.plan-conturi)) sau lista de subunități nu a fost citită (închizi și deschizi din nou fereastra).
Bara verticală din stânga alege pagina; dacă ai ceva necompletat și treci la altă pagină sau închizi fereastra, aplicația te întreabă dacă salvezi.

**«Salvare»** și **«Renunță»** nu sunt în fereastră, ci în **ribbonul ferestrei principale, în dreapta**, în grupul **EDITARE**, lângă **«Închide»** — [Ribbonul](topic:contabil.ribbon). Lucrează pentru **pagina din față**; cât nu ai ce salva sau la ce renunța, butonul stă stins. Pe **«Operații diverse»**, «Renunță» părăsește operația în lucru și golește formularul; pe **«Facturi și plăți»**, șterge ce ai completat și citește din nou datele partenerului; pe **«Salarii»**, închide statul deschis. Dacă ai completat ceva, te întreabă întâi. Pagina «Salarii» mai are în același grup **«Stat nou»**, **«Modifică denumire»** și **«Șterge stat»**.

## Operații diverse
<!-- slice: AV02-03, AV02-06, 0000-180, AV08-04, 0000-182, 0113-07, RBB0-01, 0000-268 -->

Arborele din stânga grupează șabloanele de **operații diverse** ale subunității pe **jurnale**; jurnalele sunt închise la început, le deschizi cu un clic. Căutarea de deasupra arborelui găsește o operație după explicație și deschide jurnalul în care se află. Apeși pe operația dorită. În dreapta completezi:

- **Nota contabilă** – alegi una existentă sau scrii un număr nou; lăsată cu numărul propus, se folosește următorul număr liber;
- **Număr document** și **Fel document** – cum scrie pe document; felul îl poți alege din listă sau scrie;
- **Data documentului** – în anul de lucru, cel mult cu un an în urmă și după ultima lună închisă;
- **Partener** – se cere doar când șablonul are linii cu «partenerul operației»; lista arată doar partenerii sursei alese;
- **Suma** – se copiază pe fiecare linie a operației, iar în tabel o poți schimba linie cu linie.

Tabelul arată clasificația, explicația, conturile și partenerii fiecărei linii. **«Salvare»** înregistrează liniile cu sumă (cele cu suma zero se sar): câte un document și o operație pentru fiecare linie. Conturile le ia aplicația din șablon. Un șablon din jurnalul de închidere **JI** nu se poate salva aici: «Operațiile diverse nu pot fi înregistrate în jurnalul de închidere (JI).».

## Facturi și plăți
<!-- slice: AV08-07, 0000-182, AV19-01, 0000-202, RBB0-01, 0000-268 -->

Pagina lucrează pentru **un partener** odată. Sus alegi **clasificația** (apar cele care au șabloane de operații în subunitate) și **partenerul**; lângă ele vezi, doar de citit, **codul client** (dacă partenerul are unul; mai multe coduri ale aceluiași cod fiscal apar despărțite prin «;»), apoi **codul de angajament** și **contul bancar** pe care se face plata. Ele se completează singure; dacă partenerul are mai multe coduri de angajament pe clasificație, ori mai multe conturi și niciunul «implicit», le alegi tu din liste (alegerea unui cod aduce contul lui). Apoi:

- **Documente evidențiere** (lista din stânga, sus) – alegi **șablonul de evidențiere** cu care se înregistrează facturile noi; apeși din nou pe el ca să-l scoți. **Tabelul «Facturi noi» rămâne gol până alegi un șablon de evidențiere**; abia atunci apare rândul în care scrii factura. Facturile din **anul curent** și din **anul anterior** se completează când alegi partenerul;
- **Facturi noi / Facturi an curent / Facturi an anterior** – bara de deasupra tabelului alege ce vezi, câte un tabel pe fiecare:
  - **Facturi noi** – scrii de mână factura (**nota contabilă**, număr, dată, fel, valoare; nota este prima coloană) și cât plătești din ea acum, în **rândul gol** de la capătul tabelului; când îl completezi apare altul dedesubt, cu aceeași notă. **Nota contabilă este obligatorie la fiecare factură**: alegi una existentă sau scrii un număr nou (se deschide o notă nouă); fiecare factură se înregistrează în nota ei. Rândul gol rămas nu se salvează. Cu **✕** de la capătul rândului scoți factura nouă (încă nesalvată);
  - **Facturi an curent / an anterior** – facturile deja înregistrate care mai au rest de plată; în coloana **«De plată»** scrii cât plătești acum (nu poți depăși restul). Pentru anul anterior apar facturile pe care baza de date le conține;
- **Documente plată** (lista din stânga, jos) – alegi **șablonul de plată** (apeși din nou pe el ca să-l scoți). Cu el, **«Salvare»** face **plata și ordinul de plată** (O.P.) pentru tot ce ai pus în «De plată». O plată = un ordin = o operație contabilă, chiar dacă plătește mai multe facturi ale aceluiași partener.

Tabelul de plată din josul paginii este **gol** până alegi un șablon în «Documente plată». După ce l-ai ales, are **un singur rând: plata pe care o faci acum**, cu (prima coloană este **Nota contabilă**):

- **Număr O.P.** – este **provizoriu**: arată numărul care ar urma acum, dar dacă între timp altcineva emite un ordin, numărul final poate fi altul. După salvare mesajul îți spune **numărul real**;
- **Data O.P.** – în anul de lucru, scrisă zz.ll.aaaa;
- **Nota contabilă** (a plății) – alegi una existentă sau scrii un număr nou; lăsată cu numărul propus, se folosește următorul număr liber;
- **Explicația O.P.** – se compune din numerele facturilor plătite și din felul scris pe șablon; o poți schimba. Are între 1 și 75 de caractere, fără diacritice și fără virgule (ANAF le refuză);
- **Valoare** – cât plătești acum, adunat din coloanele «De plată».

Data facturii, numărul ei și data O.P. se înregistrează **exact cum le-ai scris**. O dată din afara anului de lucru sau dintr-o lună închisă (ori dintr-un an închis) **nu se schimbă singură**: mesajul îți spune care dată nu e bună, iar tu o corectezi. Dacă o factură nouă este într-o **lună de după cea mai nouă operație** a subunității, K-BOT te întreabă dacă vrei să continui: **Da** salvează, **Nu** oprește salvarea și tot ce ai completat rămâne.

Dacă o dată nu e bună, un cont lipsește din planul de conturi sau o sumă depășește restul de plată, aplicația îți spune ce nu e bine și nu salvează nimic: tot ce se înregistrează la o apăsare de «Salvare» se înregistrează împreună sau deloc.

## Salarii
<!-- slice: AV03-04, AV03-03, 0000-195, AV03-12, 0000-196, AV03-06, 0000-197, RBB0-01, 0000-268 -->

Pagina ține **statele de salarii** ale subunității: în stânga arborele statelor, în dreapta statul deschis. Un stat se face după [șablonul de salarii](topic:contabil.nomenclatoare.sabloane). Salvarea statului **nu face singură note contabile**.

### Arborele statelor

Statele salvate, din toți anii, sunt grupate pe **formă**, apoi pe **lună** (cea mai nouă sus). Sub fiecare stat stau **«Angajamente»** (ANG), **«Rețineri»** (VA), **«Plată Card»** (PC) și, dacă are sume, **«Numerar»** (PN). În dreapta fiecărui rând este suma.

Iconița din dreapta arată cât este înregistrat în contabilitate:

| Iconiță | Stat | Un fel (ANG, VA, PC, PN) |
|---|---|---|
| albastră | nimic înregistrat | nimic înregistrat |
| verde | tot | tot |
| portocalie | fiecare fel este ori întreg, ori neînceput | — |
| roșie | alte sume | altă sumă decât în stat |

Un stat scris cu **roșu** are ANG diferit de PC plus PN.

- Un clic pe un **stat** îl deschide în dreapta. Dacă statul deschis are modificări nesalvate (sau este nou), te întreabă întâi dacă îl salvezi.
- Un clic pe o **formă** sau pe o **lună** doar o deschide ori o închide; statul din dreapta rămâne.
- Un clic pe **«Angajamente», «Rețineri», «Plată Card», «Numerar»** deschide statul; la «Rețineri», «Plată Card» și «Numerar», tabelul de jos trece pe acel fel.

### Stat nou

Apasă **«Adăugare»** în ribbon (cât sunt pe ecran operațiile unui stat, butonul pentru stat nou se numește **«Stat nou»**, iar «Adăugare» adaugă un document). Alegi **forma** (este completată din ce ai ales în arbore), **luna** (două cifre), **anul** (patru cifre) și **explicația** (cel mult 8 litere sau cifre; lăsată goală, devine «SALARII»). Statul se deschide în dreapta și apare în arbore după ce îl salvezi.

**«2 zecimale»** (jos, în stânga) se bifează numai la un stat nou. Debifată, sumele se rotunjesc la leu.

Dacă un articol din șablon nu apare, jos în dreapta este butonul **«Articole lăsate afară»**, care spune de ce: clasificația nu există pe forma aleasă sau articolul nu are niciun PC.

### Modificare denumire și ștergere

Amândouă lucrează pe **statul deschis** în dreapta.

- **«Modificare»** schimbă **luna, anul și explicația**, chiar dacă statul are documente. Caseta te întreabă dacă dorești redenumirea. O explicație lăsată neschimbată rămâne cum este; ștearsă, devine «Stat lunar».
- **«Șterge stat»** te întreabă întâi. Un stat cu **operații contabile** nu se șterge: șterge operațiile mai întâi. Nu se șterge nici un stat care are **plăți din fișierul EDUSAL**.

### Tabelele

Sus este tabelul **ANG**, câte un rând pentru fiecare articol. Sub el este o bară cu trei alegeri, fiecare cu iconița ei: **«Rețineri»** (VA), **«Plată Card»** (PC) și **«Numerar»** (PN); Tabelul de jos arată rândurile alegerii făcute, pentru acel articol; dedesubt, în stânga, scrie articolul ales. La articolele 10.03 se deschide întâi «Plată Card», la celelalte «Rețineri». În subsolul fiecărui tabel, sub coloana **«Valoare»**, stă totalul ei; la cel de jos scrie **«Total Rețineri»**, **«Total Plată Card»** sau **«Suma Numerar»**, după alegere. «Total Rețineri» nu cuprinde rândurile de concediu medical, iar la «Numerar» suma apare o singură dată (nu adunată pe rânduri).

Se scrie **numai în coloana «Valoare»**. Conturile și partenerii vin din șablon. La parteneri se vede doar **codul** (coloanele **«P.D.»**, partenerul de debit, și **«P.C.»**, partenerul de credit). Ții mouse-ul pe un **cont** sau pe un **cod de partener** și apare **denumirea** lui. Coloana explicației ia spațiul rămas.

Explicația statului se scrie la adăugarea statului și se schimbă cu **«Modificare»**.

Taste, cât scrii în tabele: **R** deschide «Rețineri», **V** «Plată Card», **N** «Numerar» (numai dacă articolul are asemenea rânduri), iar **Tab** trece dintr-un tabel în celălalt.

Prima coloană arată cât din suma rândului este înregistrat în contabilitate:

| Iconiță | Înseamnă |
|---|---|
| verde | operațiile acoperă exact suma |
| portocalie | există operații, dar numai pentru o parte din sumă |
| roșie | operațiile trec de suma din stat |
| niciuna | rândul nu are operații |

Un rând cu o **eroare** (de exemplu un cont care lipsește din planul de conturi) are semnul ei; pe un asemenea rând nu se poate scrie, celelalte merg. Un clic pe rând scrie în josul ferestrei ce are.

### Ce se calculează singur

- Când scrii un **VA**, PC-ul lui primește aceeași sumă. Toate VA la un loc nu pot trece de ANG.
- PC-ul de plată din contul articolului primește **ANG minus VA minus PN**.
- Suma scrisă într-un rând **PN** intră în toate rândurile PN. Dacă VA și PN trec de ANG, PN devine 0 și primești un mesaj.
- Poți scrie peste un PC calculat; primești un avertisment. Dacă schimbi apoi ANG, VA sau PN, calculul îl poate rescrie.

Sub tabelul de jos vezi ANG, **plățile articolului** și dacă sunt **egale** sau **DIFERITE**.

### Rânduri care au operații contabile

Dacă schimbarea unui rând atinge o operație contabilă, ești întrebat **imediat**:

- suma se schimbă: operația primește suma nouă;
- suma se șterge sau devine 0: **operația va fi ștearsă**.

Răspunsul **Nu** păstrează sumele vechi. Un rând cu **mai multe operații** nu se poate schimba: șterge întâi operațiile.

### Salvarea

Apasă **«Salvare»** în ribbonul ferestrei principale.

- Un ANG fără nicio sumă la VA, PC sau PN pe clasificația lui **nu se păstrează în stat**.
- Un VA, PC sau PN cu sumă cere și suma de la ANG.
- Dacă un rând pe care nu l-ai atins are altă sumă decât operația lui, ești întrebat înainte de salvare.
- Salvarea este **refuzată în întregime** când o operație atinsă este într-o lună sau un an închis, este plătită ori are ordonanțare, când un PC golit are plăți din fișierul EDUSAL sau când statul ori șablonul s-au schimbat între timp.
- Dacă au rămas rânduri cu sumă fără operație contabilă, primești un mesaj care ți-o amintește.

După salvare statul rămâne deschis, citit din nou, iar arborele arată sumele noi.

### Documente contabile

Documentele contabile ale statului deschis stau în **două bare**:

- bara de sus, cu butonul **«Angajamente»**: în dreapta, documentele **ANG**;
- bara de sub tabelul de sus, cu **«Rețineri»**, **«Plată Card»** și **«Numerar»**: în dreapta, documentele felului ales.

Fiecare document este un buton cu **numărul și data** lui. Un clic pe el deschide un meniu:

- **«Modifică document»** deschide caseta documentului (mai jos);
- **«Șterge document»** te întreabă întâi și șterge documentul cu operațiile lui. Nu se șterge ce este într-o lună închisă, plătit, cu ordonanțare sau cu ordin de plată. Nota contabilă rămâne.

Ultimul buton din dreapta fiecărei bare este **«+»** (ții mouse-ul pe el și scrie «Document nou»): adaugă un document de felul barei. Dispare când toate rândurile statului de acel fel au operațiile întregi (nu mai e nimic de înregistrat). Un stat nou sau cu modificări nesalvate se salvează întâi (te întreabă). Iconițele și sumele arborelui se actualizează după fiecare schimbare.

#### Document nou

Caseta arată sus datele documentului, iar dedesubt rândurile statului care mai au ceva de înregistrat: **«Ștat»** (suma din stat), **«Alte doc.»** (ce este deja în alte documente) și **«Curent»** (ce intră în documentul nou).

- Toate rândurile vin **bifate**, cu tot ce a rămas. Debifat, rândul rămâne fără sumă; bifat din nou, primește iar restul. Un clic pe antetul bifelor le bifează sau le debifează pe toate.
- Poți **micșora** «Curent»: statul se înregistrează în mai multe documente. O sumă zero debifează rândul. O sumă peste ce a rămas este primită, cu un avertisment.
- Se cer **nota contabilă** (una existentă sau un număr nou), **numărul** documentului, **data** (în anul de lucru, într-o lună deschisă), **felul** (propus «ȘTAT PLATĂ»), **jurnalul** și **compartimentul** (propus «Secretariat»). Toate sunt obligatorii. Apoi **«Salvează»**.
- Fiecare rând bifat devine o operație, cu conturile și partenerii din stat.
- La un stat din **anul anterior** se pot adăuga doar documente de «Plată Card» și «Numerar».

#### Modificare document

Aceeași casetă, cu datele documentului. Operațiile lui vin **bifate**, cu suma lor; sub ele sunt rândurile care mai au ceva de înregistrat, **debifate**.

- O **sumă schimbată** schimbă operația.
- O **operație debifată** (sau cu suma zero) **se șterge**; la salvare ești întrebat.
- Un **rând bifat** (sau cu sumă scrisă) intră în document ca operație nouă.
- Un **jurnal** sau un **compartiment** schimbat trece pe toate operațiile documentului; o **dată** schimbată trece pe operațiile care aveau data documentului. Ce nu schimbi rămâne cum este.
- Dacă documentul rămâne fără nicio operație, folosește «Șterge document».

Modificarea este **refuzată în întregime** când documentul este într-o lună închisă sau când o operație atinsă este plătită ori are ordonanțare (la o schimbare a datelor de sus sunt atinse toate). Se pot modifica documentele din anul de lucru.

## Burse
<!-- slice: AV20-08, AV20-09, AV20-10, 0000-205, AV20-12, AV20-13, 0000-206, AV20-14, 0000-207, RBB0-01, 0000-268 -->

Pagina **«Burse»** (a patra din bara verticală) arată bursele și le **operează**: din ea faci evidențierea, plata și ordinele de plată ale burselor. Nu are bară de stare: un avertisment sau o eroare apare într-o fereastră de mesaj.

- **Arborele** (stânga sus): **«Toate bursele»** → **luna/anul** → **banca**. Cu mouse-ul deasupra unui nod apare un tabel cu datele lui (câte burse, câte operate, ce sumă a rămas de operat, partenerul asociat băncii). Un clic pe un nod alege ce arată tabelul din dreapta.
- **Beneficiari** (dreapta sus): toți copiii din ce ai ales în arbore — tot anul, o lună sau o bancă. Primul rând al tabelului, după caseta de bifat, este **«Nr. OP»**. Fiecare coloană (în afară de caseta de bifat) se poate filtra și sorta din antet; **«Nume titular»** și **«Nume copil»** se pot și grupa. **«Banca»** apare doar cât timp nu e aleasă o bancă, iar **«Luna»** doar pe «Toate bursele». Jos, subsolul arată totalul sumelor: «Total burse 11/2026 / BCR». Pe o bancă fiecare rând are o **casetă de bifat** (toate bifate la început); după salvare, coloana **«Nr. OP»** arată ordinul fiecărei burse (tabelul nu mai are coloana «Nr.»).

### Partenerul băncii
Cu mouse-ul pe o bancă din arbore apare în dreapta un buton; primul punct din meniul lui este **«Partener asociat»**. Se deschide o fereastră în care alegi partenerul băncii (sau **«Fără partener»**). Partenerul rămâne băncii pentru lunile următoare. Este partenerul operațiilor și, la «un singur ordin de plată», al ordinului; contul lui bancar este contul ordinului.

### Cum operezi bursele unei bănci
1. Alegi **banca** în arbore.
2. Alegi **clasificația**, în stânga, sub arbore. Lista pornește închisă, pe forme de învățământ; ultima clasificație folosită se propune singură data viitoare.
3. Alegi **modul de lucru** cu cele două casete:
   - **«OP / Beneficiar»** debifat — **un singur ordin de plată**, în contul partenerului băncii;
   - **«OP / Beneficiar»** bifat (implicit) — **câte un ordin de plată pentru fiecare bursă**, toate pe aceeași plată; ordinul poartă titularul contului bursei;
   - **«OP / Beneficiar»** și **«Operații / Beneficiar»** bifate — **fiecare bursă are evidențierea, plata și ordinul ei**, pe partenerul titularului. Titularii care nu au încă partener primesc unul nou (tip burse), după ce confirmi.
4. Alegi **șablonul de evidențiere** și **șablonul de plată** din cele două liste din stânga (un clic îl alege, un clic pe cel ales îl scoate; dacă clasificația are un singur șablon de un fel, el e ales singur). Până alegi șablonul, tabelul lui din dreapta rămâne gol.
   - **Evidențiere** — nota contabilă, data, numărul documentului (propus: numărul lunii) și valoarea;
   - **Plată** — numărul ordinului (provizoriu până la salvare), data, nota contabilă, documentul plătit, explicația ordinului (numai la «un singur ordin»; la celelalte moduri fiecare ordin ia explicația bursei lui), valoarea și, opțional, codul de angajament și indicatorul.
   La modul cu operații pe beneficiar tabelele au **câte un rând pe bursă**; ce scrii pe primul rând se copiază pe celelalte care au încă valoarea veche.
5. **«Salvare»** din ribbonul ferestrei principale înregistrează **evidențierea și plata împreună** — niciodată una singură — pentru bursele **bifate și încă neoperate**. Dacă data iese din luna operațiilor existente, sau trebuie create parteneri, aplicația întreabă înainte. **«Salvare»** merge numai când e aleasă o **bancă**; pe «Toate bursele» sau pe o lună bifele nu există.

**«Renunță»** readuce tabelele la ce propune pagina.

### O bancă deja operată
Când alegi o bancă ale cărei burse sunt **toate operate**, pagina arată **ce s-a folosit la operare**: clasificația, șabloanele de evidențiere și de plată (marcate în liste), cele două documente cu notele, datele, numerele, valorile și ordinele de plată, și modul de lucru (cele două casete). Totul este **doar de citit**.

### Scoaterea burselor din operații
Pe o bancă deja operată bursele apar bifate. **Debifezi** cele pe care vrei să le scoți și apeși **«Elimină debifații»** (ribbonul ferestrei principale). Bursele scoase **rămân în lună, neoperate**, și le poți opera din nou; ordinele lor de plată se șterg, iar sumele evidențierii și ale plății se micșorează. Dacă scoți **toate** bursele unei plăți, se șterg plata, ordinele ei și evidențierea. Nu se poate când plata sau evidențierea este într-o lună închisă, are ordonanțare, sau un ordin este într-un OPME ori confirmat printr-un extras de cont — mesajul spune care.

Pe o plată cu mai multe ordine de plată (burse), «Șterge operație» din **«Modificare operații»** este refuzat: o scoți de aici, debifând bursele ei.

### Importul din Excel
Butonul **«Import»** din ribbonul ferestrei principale (în dreapta, lângă «Închide») deschide un meniu cu două alegeri: **«Import din Excel»** și **«Import din OPME»**. Importul din OPME nu este încă disponibil (un mesaj o spune). **«Import din Excel»** deschide fereastra de import.

1. Scrii **luna** (două cifre) și **anul** (patru cifre) ale burselor din fișier.
2. Alegi fișierul **.xlsx**. Fiecare **foaie** este o **bancă**; foile ascunse nu apar.
3. Prima linie a fiecărei foi trebuie să aibă coloanele: **Nr. Crt., Nume si prenume copil, Clasa, Tip bursa, Cont IBAN, Nume si prenume titular cont, CNP Titular, Suma** (în orice ordine). O foaie căreia îi lipsește o coloană nu se poate importa; fereastra spune care.
4. Bifezi foile de importat. **«Convenție»** înseamnă un singur ordin de plată, pe contul băncii, nu câte unul pe beneficiar. Coloana **«Total»** este suma foii: compar-o cu totalul din fișier.
5. **«Importă»**.

Se citesc rândurile care au **nume de copil sau de titular**; rândul de total al fișierului nu are niciunul și se sare, la fel rândurile cu suma zero. Numele rămân cum sunt scrise în fișier.

**Importul se face în întregime sau deloc.** Dacă **un singur rând** are CNP-ul invalid, IBAN-ul greșit (un IBAN românesc are 24 de caractere; spațiile din el se ignoră) sau suma care nu e număr cu cel mult două zecimale, **nu se importă nimic** și un mesaj spune clar «IMPORTUL NU S-A FĂCUT», cu foaia, rândul, coloana și motivul fiecărei greșeli. Corectezi fișierul și îl imporți din nou.

Același fișier importat a doua oară **nu adaugă din nou** rândurile care sunt deja în lună (se recunosc după CNP, nume copil, IBAN, sumă și tipul bursei); la sfârșit mesajul spune câte burse noi au intrat și câte erau deja.
