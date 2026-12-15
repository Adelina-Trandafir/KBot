---
id: contabil.nomenclatoare.parteneri
title: Parteneri
part: contabil
order: 20
parent: contabil.nomenclatoare
screens: ParteneriForm
keywords: parteneri, furnizori, beneficiari, poprire, plătit către, cod fiscal, cui, anaf, iban, banca, adresa, sincronizare, sincronizeaza anaf, selecteaza parteneri
open: menu:parteneri
---
<!-- slice: 0087, 0093, 0093-06, 0000-192, AV19-01, 0000-202, AV19-05, 0000-203 -->
<!-- capture: parteneri | caption: Fereastra «Parteneri» | goto: menu:parteneri | prepare: Alegeți un partener cu cod fiscal, IBAN și adresă completate; prindeți și ribbonul, cu butoanele ferestrei în dreapta. | redo: 2026-12-14 18:00 | why: RBB0-01: butoanele de adaugare / modificare / salvare / renuntare si import / export stau in ribbon in grupurile «EDITARE» si «Import / Export»; 0093-06: «Parteneri» e o fereastră peste fereastra principală, cu bara ei de titlu; butoanele ei sunt în ribbon -->

Din ribbon, **Configurări › Date › Parteneri** deschide o **fereastră** peste fereastra principală, cu bara ei de titlu,
de mărimea ferestrei «Operații contabile»; o poți maximiza. Butoanele ei sunt în **dreapta ribbonului**, care merge cât
fereastra e deschisă — [Pagini și ferestre](topic:contabil.fereastra).

La deschidere, lista din stânga pornește cu **Furnizori › Toți**. Din iconița din dreapta antetului poți alege
ce parteneri ai în listă.

<!-- slice: 0133-01, 0000-239 -->
Un **partener nou** se adaugă pe sursa unei subunități: dacă în bara de titlu a K-BOT e **«Toate»**, un mesaj îți
cere să alegi o subunitate înainte de a deschide fereastra.

- **Cod fiscal**: la Enter sau la ieșirea din câmp, K-BOT întreabă **ANAF** și completează singur
  denumirea și adresa (nu și la partenerii interni sau la beneficiarii de burse).
- **Adresa** e câmpul liber pentru adresă.
- Sub aceste câmpuri o linie arată **furnizorul** partenerului: denumirea și codul fiscal cunoscute de ANAF și data ultimei
  sincronizări. Furnizorul este **comun tuturor unităților**: denumirea și adresa lui se schimbă o singură dată, pentru toți.
  Un cod fiscal care nu e al unei firme (de exemplu un CNP) nu are furnizor.
- Sub linia furnizorului, o **listă de vederi** (Conturi, Coduri angajament, Solduri inițiale, Beneficiari) alege ce tabel
  vezi; fiecare e descris mai jos.

## Conturile partenerului
<!-- slice: AV19-01, 0000-202 -->

Un partener poate avea **mai multe conturi**, fiecare cu banca lui. Le vezi în tabelul **«Conturi»**.

- **Cont nou**: scrii IBAN-ul în **ultimul rând**, cel gol. Spațiile și literele mici nu contează.
- **Banca** se completează singură din IBAN (cât timp câmpul e gol sau a fost completat tot așa); o poți schimba.
- **Implicit**: bifezi contul care să fie propus pe ordonanțări și pe plăți. Poate fi bifat unul singur. Cu un singur
  cont, el este propus oricum; cu mai multe conturi și niciunul bifat, alegi contul de fiecare dată.
- **✕** scoate un cont. Un cont folosit la un cod de angajament nu se poate scoate: alegi întâi acolo alt cont.
- Conturile sunt ale **furnizorului**: același furnizor le are în toate unitățile. La un partener intern sau fără cod
  fiscal, conturile sunt numai ale lui.

La salvare:

- codul fiscal e **obligatoriu** și nu poate fi al unității (un partener intern își păstrează tipul și poate să nu
  aibă cod propriu);
- nu pot exista doi parteneri cu același cod fiscal. Un partener vechi cu cod dublat rămâne
  editabil cât timp nu îi schimbi codul;
- un IBAN nou sau schimbat trebuie să fie corect (K-BOT verifică și cifrele de control).

Mesajele ANAF: cod invalid, cod negăsit sau ANAF indisponibil.

## Beneficiarii plății
<!-- slice: AV19-05, 0000-203 -->

Vederea **«Beneficiari»** ține cazul popririi: facturile unui furnizor se pot plăti **altor furnizori**.

- Alegi furnizorul în **ultimul rând**, cel gol (lista are furnizorii pe care îi ai în unitate); codul lui fiscal apare singur.
  **✕** scoate un beneficiar. Un furnizor poate fi trecut o singură dată, iar furnizorul însuși nu poate fi propriul beneficiar.
- Vederea se folosește doar la un partener **salvat** care are furnizor; altfel titlul ei spune ce lipsește.
- La **ordonanțare**, beneficiarul care are astfel de beneficiari are lista **«Plătit către»**: primul rând e emitentul
  facturii, apoi vin beneficiarii lui. Nimic nu se alege singur; alegerea schimbă denumirea, codul fiscal și conturile oferite.

## Lista și tabelul «Coduri angajament»
<!-- slice: 0087, 0093, 0000-14, 0113, 0121-03, AV01-08, AV01-10, 0093-03, 0000-148, 0093-06, 0000-192, AV19-01, 0000-202, AV19-05, 0000-203, AV19-07, 0000-204, AV20-12 -->

- **Lupa** caută în lista filtrată, de la 3 caractere, după cod, denumire sau cod fiscal (cu sau fără «RO»).
  Cu **săgețile** treci de la un partener la altul.
- **Iconița din dreapta antetului** deschide cele trei submeniuri. Fiecare alegere înlocuiește filtrul activ.
  - **Furnizori** cuprinde partenerii înregistrați și în nomenclatorul comun de furnizori. Poți alege **Toți**,
    **Fără activitate** (fără documente DDF sau ORD), **Cu sold inițial** (în anul de lucru), **Cu angajament** sau **Ascunși**.
  - **Parteneri** cuprinde înregistrările care nu figurează în nomenclatorul comun de furnizori. Poți alege **Toți**,
    **Interni** (tip 1), **Burse** (tip 3) sau **Ascunși**.
  - **Persoane fizice** cuprinde partenerii al căror cod fiscal corespunde unui CNP din nomenclatorul de persoane
    și care au tipul diferit de 2. Poți alege **Toți**, **Burse** (tip 3) sau **Ascunși**.
  - **Ascunși** afișează numai înregistrările ascunse din grupa aleasă. Celelalte filtre afișează numai înregistrările vizibile.
- **«Coduri angajament»** — tabelul de sub datele partenerului: angajamentele **furnizorului** (le vezi la fel oricând furnizorul apare cu același cod fiscal, în orice unitate). Un rând are
  clasificația (doar de citit, vine din FOREXE), cont bancar asociat (ales din conturile partenerului sau lăsat
  fără cont), cod angajament și cod indicator. **«+»** din subsolul tabelului adaugă un rând, pe care îl completezi direct în tabel;
  **✕** de pe un rând îl scoate. Codul angajamentului e obligatoriu; un rând fără cod indicator ține
  doar angajamentul. Același cod de angajament cu același cod de indicator nu poate apărea de două
  ori. Cât timp codul fiscal nu e tastat, nu e al unei firme (cel mult 10 cifre) sau l-ai schimbat și nu ai salvat încă, tabelul e
  dezactivat, iar titlul lui spune ce lipsește. La un partener intern tabelul nu se folosește. Ștergerea unui partener
  lasă pe loc codurile de angajament și conturile codului lui fiscal.
- **«Solduri inițiale»** — tabelul de sub «Coduri angajament»: soldurile partenerului pe conturi, pentru anul de lucru
  (titlul spune anul). Un rând are contul, soldul inițial debitor și creditor și rulajele cumulate debitor și creditor.
  **«+»** din subsol adaugă un rând: alegi contul din listă (planul de conturi al tuturor subunităților, cu
  denumirea lui; când sunt mai multe subunități apare și capitolul), apoi tastezi sumele direct în tabel; sumele
  sunt numere cu două zecimale; pot fi și negative. **✕** scoate rândul. Un cont poate apărea o singură dată la un
  partener. Tabelul se salvează odată cu partenerul, la **«Salvare»**.
- **«Salvare»** scrie denumirea și adresa și la același furnizor din **alte unități**, adică la
  partenerii cu același cod fiscal, ca să nu rămână în alte locuri din K-BOT datele vechi. Codul partenerului, ascunderea și restul rămân ale fiecărei unități.
- **«Adăugare»**, **«Salvare»**, **«Ștergere»**, **«Renunță»** (anulează modificările nesalvate ale
  partenerului) — în ribbon, în grupul **«Parteneri»** din dreapta. Fereastra se închide cu **«Închide»** din
  ribbon sau cu **X**-ul din bara ei de titlu; dacă ai modificări nesalvate, te întreabă dacă le salvezi.

## Sincronizarea partenerilor cu ANAF
<!-- slice: 0093-02, 0000-147, 0093-06, 0000-192 -->
<!-- capture: parteneri-anaf | caption: Parteneri: alegerea partenerilor pentru sincronizarea cu ANAF | goto: menu:parteneri | prepare: Apăsați «Selectează Parteneri Sincronizare Anaf» din ribbon (grupul din dreapta) și bifați câțiva parteneri; lăsați deschis meniul de la iconița din capul listei. | redo: 2026-12-14 18:00 | why: RBB0-01: butoanele de adaugare / modificare / salvare / renuntare si import / export stau in ribbon in grupurile «EDITARE» si «Import / Export» -->

Cât timp fereastra «Parteneri» e deschisă, ribbonul (în dreapta, într-un al doilea grup «Parteneri») are butonul **«Selectează Parteneri Sincronizare Anaf»**.
Cu el poți aduce de la **ANAF** denumirea și adresa mai multor parteneri deodată, fără să-i deschizi pe rând:

1. Apeși **«Selectează Parteneri Sincronizare Anaf»**. Lista îi arată pe **toți** furnizorii — și pe cei ascunși, și pe cei fără activitate —
   fiecare cu o **căsuță de bifat**. Butonul dispare, locul lui îl ia **«Sincronizează ANAF»**. Capul listei spune câți sunt bifați.
   Dacă fereastra are modificări nesalvate, te întreabă întâi dacă le salvezi.
2. Bifezi partenerii doriți, unul câte unul, sau folosești **iconița din dreapta capului listei**: în acest timp ea deschide un meniu cu trei alegeri
   rapide, care **înlocuiesc** bifele de până atunci: **«Selectează DOAR partenerii folosiți»** (cei care apar pe un document, DDF sau ORD),
   **«Selectează TOȚI partenerii»** și **«Selectează TOȚI partenerii NESINCRONIZAȚI»** (cei pe care nu i-ai sincronizat încă niciodată).
   Ținând mouse-ul pe un partener, vezi când a fost sincronizat ultima dată.
3. Apeși **«Sincronizează ANAF»**. Dacă nu e bifat niciun partener, nu se întâmplă nimic. Altfel K-BOT cere confirmarea, apoi citește de la ANAF
   partenerii bifați, **unul după altul** (cam o secundă pe partener; linia de stare arată câți au rămas), și **scrie denumirea și adresa
   primite de la ANAF în locul celor de acum**, la furnizor (deci pentru toate unitățile). Restul datelor partenerului (cod, conturi, coduri de angajament) rămân neschimbate.
4. La sfârșit lista se citește din nou și revine la felul ei obișnuit (meniul capului are iar cele trei alegeri de mai înainte), iar un mesaj spune
   câți parteneri au fost sincronizați, câți aveau date schimbate și pentru care codul fiscal nu a fost găsit la ANAF — aceștia rămân **nesincronizați**.

**Care parteneri se pot sincroniza:** doar cei al căror cod fiscal este un **număr de 2 până la 10 cifre** (un «RO» la început nu contează). Câmpul «Cod fiscal»
mai conține uneori CNP-uri sau alte texte: partenerii cu astfel de coduri au căsuța **gri**, nu se pot bifa și nu sunt luați de nicio alegere rapidă.
Partenerii interni și beneficiarii de burse nu se sincronizează cu ANAF.

Dacă serverul ANAF nu răspunde, sincronizarea **se oprește**: cei deja sincronizați rămân sincronizați, ceilalți **rămân bifați**, iar apăsând din nou
**«Sincronizează ANAF»** se continuă cu ei.
