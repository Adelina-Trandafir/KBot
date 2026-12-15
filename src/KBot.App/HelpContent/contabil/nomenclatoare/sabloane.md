---
id: contabil.nomenclatoare.sabloane
title: Șabloane de operații și de salarii
part: contabil
order: 45
parent: contabil.nomenclatoare
screens: SabloaneForm, SablonOperatiiView, SablonSalariiView
keywords: șabloane salarii, articole salarii, rețineri, viramente, plăți cu numerar, șabloane, sabloane, operații contabile automate, operații diverse, operații implicite, configurare operații, șablon operație
---
<!-- slice: AV01-14, AV01-15, AV01-16, AV01-17, AV01-18, AV04-01, 0000-185, AV01-20, 0000-189, 0113-07, RBB0-01, 0000-268 -->
Din ribbon, fila **Date › Șabloane** se deschide fereastra **«Șabloane»**, cu operațiile contabile pe care aplicația le face automat:
pentru fiecare operație spui care sunt conturile de la **debit** și de la **credit** și cine este partenerul. Fereastra se deschide
peste cea principală și trebuie închisă ca să lucrezi mai departe în aplicație. Bara verticală din stânga alege felul șabloanelor:

- **«Operații cu clasificație»** – operațiile legate de o clasificație (de exemplu o achiziție de tichete de vacanță);
- **«Operații diverse»** – toate celelalte operații, care pot să nu aibă nici clasificație, nici partener;
- **«Salarii»** – șabloanele de salarii, pe articole.

Pe **bara de titlu** a ferestrei este lista **«Subunitate»** (cu **«Toate»**); sursa/sectorul nu mai are listă proprie, ci este cea a subunității alese. Lista pornește de la alegerea din fereastra principală și schimbă **numai această fereastră**; și la fereastra mărită alegerea se face tot în bara aplicației. Alegând o subunitate, paginile arată șabloanele ei, iar un șablon nou se salvează în ea; șabloanele unei subunități nu se văd în alta.

Pe **«Toate»**, **«Operații cu clasificație»**, **«Operații diverse»** și **«Salarii»** se arată la fel: **subunitatea este rădăcina arborelui**, iar sub ea sunt șabloanele ei (la «Operații cu clasificație», arborele clasificațiilor sursei ei). **«+»** de pe subunitate (sau «Adăugare» din ribbon, cu un nod ales) adaugă un șablon în acea subunitate. Un jurnal nu ține de o sursă: la **«Cod jurnal»** apar toate jurnalele unității.

În toate cele trei liste arborele din stânga ocupă **40%** din lățime, iar în dreapta partea de lucru este **blocată** până apeși
**«Modifică»** pe o operație (sau adaugi una nouă).

Butoanele ferestrei sunt în **ribbonul** ferestrei principale, în dreapta, în grupul **«Șabloane»**, lângă **«Închide»**.
Apare fiecare doar când are ce face:

- **«Adăugare»** – când în arbore este ales un nod sub care se poate adăuga: la «Operații cu clasificație» un nod care are
  **«+»**, la «Salarii» un capitol; la «Operații diverse», cât nu este aleasă o operație;
- **«Modificare»** – când în arbore este aleasă o operație (la salarii, un articol); stă stins cât ea este deja deschisă pentru scris;
- **«Salvare»** și, lângă el, **«Renunță»** – cât este ceva deschis pentru scris sau ai modificări nesalvate.

Butoanele care apar în arbore la trecerea mouse-ului fac același lucru ca înainte.

## Operații cu clasificație
<!-- slice: AV01-14, AV01-16, AV01-17, 0010-08, 0113-07, RBB0-01, 0000-268 -->
În stânga este arborele: **Titlu › Articol › Alineat**, cu denumirile din nomenclatorul de clasificații. Sub clasificații sunt operațiile ei:
cele de **evidențiere** cu albastru, cele de **plată** cu verde. Nodurile care au operații sub ele sunt scrise **îngroșat**.

- Pe ultimul nivel dinaintea operațiilor (alineatul sau, când alineatul este «00», articolul) apare la trecerea mouse-ului un **«+»** în dreapta:
  face o operație nouă, cu câte o linie pentru fiecare **formă** (subcapitol) a clasificației.
- Pe fiecare operație apare la trecerea mouse-ului un buton cu meniul **«Modifică»** / **«Șterge»**. **«Șterge»** întreabă înainte; operația
  dispare din listă, iar ștergerea se face definitiv la **«Salvare»**.
- Butonul din dreapta antetului arborelui deschide opțiunile listei: **«Arată doar clasificațiile cu operații»** (implicit nebifat).

În dreapta se completează operația aleasă:

- **Explicație document** – textul operației (obligatoriu);
- **Cod jurnal** – jurnalul în care se înregistrează;
- **Compartiment** – îl scrii sau îl alegi dintre cele folosite deja;
- **Tip operație** – **«Evidențiere»** sau **«Plată»**;
- **Fel factură (OP)** – textul adăugat la ordinul de plată; se completează doar la plată.

Mai jos este **tabelul liniilor**, cu **un rând pentru fiecare formă** a clasificației (nu se adaugă rânduri). Coloanele sunt:
**Forma** (subcapitolul rândului, de felul 04.02; nu se scrie aici), **Cont debit** și **Cont credit** (le alegi din listă sau le scrii), **Part. debit** și **Part. credit**
și bifele **O** (ordonanțare, doar la plată), **P/A** (propunere / angajament, doar la evidențiere) și **C** (cheltuială).

Când apeși **«Modifică»**, apar în tabel și rândurile **formelor care nu au încă operație**: le completezi ca să adaugi operația și pentru ele.
Un rând se salvează doar dacă are **și contul debit, și contul credit**; altfel este anulat la salvare (la fel și în tabelul «Operații diverse»).

**✕** de la capătul unui rând îi **golește** conținutul, dar rândul rămâne, pentru forma lui. Cu **Esc** renunți la ce scrii în căsuța curentă; un **al doilea Esc**, imediat după primul, golește tot rândul (forma rămâne). Vezi și [Arborii și tabelele](topic:contabil.liste).

Listele **Cont debit** / **Cont credit** arată conturile din **planul de conturi** al sursei, cu analitic dacă există: cele care nu depind de clasificație
și cele legate de clasificația rândului (de felul **401010002A650402200101**). Lista se deschide **mai lată** decât celula, ca să încapă denumirea.

**Part. debit** / **Part. credit** sunt doar bife: bifat înseamnă că se folosește **partenerul operației**, care se înlocuiește când operația este
întocmită. O operație cu clasificație are partener pe **o singură parte**, debit sau credit: dacă bifezi una, cealaltă se debifează.

## Operații diverse
<!-- slice: AV01-14, AV01-16, AV01-17, 0010-08, 0113-07 -->
Aceeași fereastră, dar lista este simplă: primul rând este **«‹ Adaugă operație diversă ›»** (un clic face o operație nouă), sub el sunt operațiile, în
ordine alfabetică, cu același buton **«Modifică»** / **«Șterge»** la trecerea mouse-ului. Tipul operației este **«Alte operații contabile»**.

**Tabelul liniilor** ocupă aici **toată lățimea** ferestrei, sub arbore și sub câmpurile operației (arborele este de aceea mai scurt). Fiecare linie are:

- **Clasificația** – se alege din lista clasificațiilor sursei, grupate pe articole (sau se scrie); poate rămâne goală;
- **Cont debit** și **Cont credit** – din planul de conturi al sursei, cu analitic. Dacă linia are o clasificație, lista arată conturile care nu depind de
  clasificație și pe cele legate de clasificația aleasă; **fără clasificație, lista arată toate conturile**. Dacă schimbi clasificația și un cont ales nu i se mai
  potrivește, contul se șterge;
- **Partener debit** și **Partener credit** – **«(fără partener)»**, **«VARIABIL»** (partenerul operației, înlocuit când operația este întocmită) sau un partener anume;
- bifele **O**, **P/A** și **C**, ca la operațiile cu clasificație; se pot bifa doar când linia are clasificație.

Ultimul rând al tabelului este **gol**: cum scrii în el, devine o linie și apare altul gol dedesubt. **✕** de la capătul unei linii o scoate (o operație are cel puțin una). **Esc** renunță la ce scrii în căsuța curentă; un **al doilea Esc**, imediat după primul, scoate tot rândul (rândul gol de la sfârșit rămâne).

## Rânduri din care s-au făcut operații
<!-- slice: AV04-01, 0000-185, RBB0-01, 0000-268 -->
Este valabil pentru **«Operații cu clasificație»** și pentru **«Operații diverse»**. Un rând din care s-au înregistrat deja operații **nu se mai poate șterge**:

- **✕** de la capătul lui (sau al doilea **Esc**) arată un mesaj care numește rândul, iar rândul rămâne;
- **«Șterge»** pe operația care are un asemenea rând arată un mesaj, iar operația rămâne;
- la **«Salvare»**, rândul trebuie să aibă în continuare și contul debit, și contul credit.

Rândul **se poate modifica**, inclusiv conturile. Operațiile înregistrate deja rămân cu debitul și creditul lor; cele înregistrate de acum
înainte le folosesc pe cele noi.

## Salarii
<!-- slice: AV01-15, AV01-16, AV01-19, AV04-02, AV04-03, AV03-11, 0000-186, 0000-188, 0000-194, AV04-04, 0000-199, ME10-01, 0000-156 -->
În stânga este arborele **capitolelor** (ale subunităților sursei din bara de titlu), cu **articolele de salarii** sub ele, de felul **«10.01.01 - Înregistrare
salarii de bază»**. Capitolele cu articole sunt scrise **îngroșat**. Pe un capitol apare la trecerea mouse-ului un **«+»**, care face un articol nou; pe un
articol, un buton cu meniul **«Modifică»** / **«Șterge»** (**«Șterge»** scoate articolul cu toate liniile lui, după o întrebare).

La **«+»** se deschide mai întâi fereastra **«Clasificația articolului»**, cu arborele **Titlu › Articol › Alineat** al clasificațiilor de pe sursa capitolului și
cu o căutare. **Dublu clic** pe o clasificație de pe ultimul nivel o alege, iar articolul nou apare în listă cu ea. La **«Renunță»** nu se face niciun
articol. Clasificația se alege doar aici; în tabele nu se schimbă.

În dreapta, deasupra, este o bară cu patru tabele, fiecare cu locul lui, pe toată înălțimea: **«Angajamente»**, **«Rețineri»**, **«Viramente»** și **«Numerar»**.

- **Angajamente** – un singur rând: explicația, contul și partenerul de la debit (**C. Debit** / **P. Debit**), contul și partenerul de la credit
  (**C. Credit** / **P. Credit**). Clasificația articolului este cea scrisă în listă, în dreptul lui;
- **Rețineri** – sumele reținute din salariu. Debitul unei rețineri noi este creditul articolului: îl vezi scris, dar nu îl poți schimba aici. Când schimbi contul
  sau partenerul de credit al articolului, debitul reținerilor se schimbă după el. O reținere salvată deja cu **alt debit** decât creditul articolului
  **îl păstrează**: nu se schimbă odată cu creditul și se salvează așa cum este. Rândul de stare spune la câte rânduri s-a schimbat debitul și câte și-l
  păstrează pe al lor. Un articol salvat apare exact cum este salvat. Bifa **CM** (concediu medical) se poate pune la o singură reținere: dacă încerci a doua bifă, un mesaj numește rândul deja bifat, iar bifa
  nu se pune. Un articol care are deja mai multe rânduri bifate rămâne așa și se poate salva. Dacă ștergi o reținere pe care o plătește un virament, aplicația spune
  care virament este și întreabă: la **«Da»** reținerea se șterge, iar viramentul rămâne fără legătură cu o reținere; la **«Nu»** nu se șterge nimic;
- **Viramente** – plata a ceea ce s-a reținut, către terți. La un virament nou contul de credit se completează cu **7700000**, dacă există în nomenclator;
  poți să-l schimbi. Bifa **CM** se poate pune la un singur virament, după aceeași regulă ca la rețineri;
- **Numerar** – salariile plătite în numerar.

Legătura dintre o reținere și viramentul care o plătește se vede și se schimbă din coloana de dinaintea butonului **✕**: **«Virament»** în tabelul
**«Rețineri»** și **«Reținere»** în tabelul **«Viramente»**. În aceste căsuțe nu se scrie: un clic deschide lista, iar rândul ales se ține minte pe loc.
**«(niciun virament)»**, respectiv **«(nicio reținere)»**, desface legătura. O reținere este plătită de un singur virament:

- în **«Rețineri»**, alegerea unui virament **mută** legătura; rândul de stare spune ce virament a rămas fără reținere și ce reținere a rămas fără virament;
- în **«Viramente»**, o reținere plătită deja de alt virament **nu este primită**: mesajul numește acel virament, la care alegi întâi **«(nicio reținere)»**.

Un articol care are deja mai multe viramente pe aceeași reținere le arată pe toate în căsuța reținerii și rămâne așa până alegi altceva.

În ultimele trei tabele ultimul rând este **gol**: cum scrii în el, devine o linie și apare altul gol dedesubt. **✕** de la capătul unui rând îl scoate.
Contul se alege din lista conturilor (sau îl tastezi), iar partenerul este **codul** lui sau gol când nu e partener.

Lista conturilor este un arbore pe **clase** (un clic pe numele clasei o strânge sau o deschide); fiecare cont apare cu **simbolul și denumirea** și îl poți căuta
după oricare. Lista partenerilor arată **codul și denumirea**, iar căutarea merge și după denumire. În tabel rămâne scris doar **simbolul**, respectiv **codul**;
ca să vezi denumirea, ții mouse-ul pe căsuță.

Lista de parteneri arată codurile de pe **sursa capitolului**; dacă pe sursă sunt mai multe unități, se arată cele ale unității capitolului. Un partener deja salvat
rămâne același cât timp nu îi schimbi codul. Un cod care nu există pe sursa capitolului nu este primit. Nu este primit nici un cod care există de mai multe ori pe sursă
când nu se poate ști care este; în ambele cazuri rândul de stare spune de ce.

Un articol **nu se salvează fără cel puțin un virament**; un articol nou vine cu un rând de virament gol, pe care îl completezi. Mesajul de la salvare spune ce lipsește.

## Salvare
<!-- slice: AV01-14, AV01-16, AV01-19, AV01-20, 0000-189, ME10-01, 0000-156, RBB0-01, 0000-268 -->
- **«Salvare»** din ribbon scrie toate modificările de pe lista de pe ecran (operațiile sau articolele schimbate, adăugate și șterse).
- **«Renunță»** anulează tot ce nu este salvat pe lista de pe ecran, după o întrebare, și citește lista din nou. Dacă n-ai
  schimbat nimic, doar blochează la loc partea de lucru.
- Dacă încerci să închizi fereastra (și cu **«Închide»** din ribbon) sau să treci la altă listă cu modificări nesalvate, aplicația întreabă dacă le salvează.
- Mesajul care apare la salvare spune ce lipsește: o operație trebuie să aibă explicație, jurnal, cel puțin o linie cu ambele conturi,
  iar un partener anume trebuie ales cu adevărat.
- La salarii, aplicația nu schimbă singură nimic din ce ai scris. Dacă o reținere ajunge să aibă alt debit decât creditul articolului (în afară de cele
  salvate deja așa) sau un virament plătește o reținere care nu mai este în articol, **nu se salvează nimic**, iar mesajul numește linia.
