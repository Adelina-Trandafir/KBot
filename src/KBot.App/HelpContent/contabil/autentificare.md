---
id: contabil.autentificare
title: Conectarea
part: contabil
order: 10
parent: contabil
screens: LoginForm
keywords: login, parola, utilizator, unitate, autentificare, sesiune expirata, reautentificare, tine minte parola, token, certificat, intra cu token, inrolare token, semnatura electronica
---
<!-- slice: 0001, 0063, 0072, 0081-06, 0097, 0097-02, 0097-13, 0000-200, 0114-32 -->
K-BOT pornește cu fereastra de conectare. Ea nu are butonul «?» în bara de titlu: pagina aceasta
se deschide cu **F1**.

<!-- capture: conectare-fereastra | caption: Fereastra de conectare | prepare: Porniți K-BOT; fereastra de conectare se fotografiază înainte de «Continuă». | redo: 2026-12-01 12:00 | why: 0097-13: sub «Continuă» a apărut butonul «Intră cu token» -->

1. Scrie **utilizatorul** (adresa de e-mail) și **parola**, apoi apasă **Continuă**.
2. Alege **unitatea** din listă. Apare doar dacă ai acces la mai multe unități.
3. Apasă **Autentificare**.

K-BOT ține minte ultimul utilizator și ultima unitate folosite pe acest calculator, așa că data
viitoare scrii doar parola. Ce se ține minte alegi în **Setări › Informații › Autentificare** —
[Setări](topic:contabil.setari).

> Dacă ai rolul **Director**, după conectare nu se deschide fereastra contabilului, ci lista
> documentelor care așteaptă semnătura ta (vezi partea a treia a ajutorului).

## Intrarea cu tokenul ANAF
<!-- slice: 0097-13, 0000-200, 0114-32 -->

În loc de utilizator și parolă poți intra cu certificatul de pe **tokenul ANAF**, dacă l-ai înrolat
o dată ([cum](topic:contabil.setari), fila «Autentificare» din pagina «Informații» a Setărilor).

1. Conectează tokenul și apasă **Intră cu token**.
2. Alege certificatul din listă și scrie **PIN-ul** în fereastra tokenului.
3. Alege **unitatea** și apasă **Autentificare**.

Certificatul cu care ai intrat rămâne **cel activ**: «Conectare» din FOREXE îl folosește fără să-l
mai alegi, iar când expiră sesiunea K-BOT te conectează din nou tot cu el. Tokenul trebuie să
rămână conectat; programul lui poate cere din nou PIN-ul.

Dacă intrarea nu reușește:

- **«Tokenul nu este înrolat»** — intră cu utilizator și parolă și înrolează-l din Setări;
- **certificat expirat sau reînnoit** — un certificat nou se înrolează din nou;
- **serverul nu acceptă certificatul** — verifică tokenul; se poate ca autoritatea care a emis
  certificatul să nu fie recunoscută de server;
- **cont cu parola inițială** — schimbă întâi parola, intrând cu utilizator și parolă;
- **certificatul nu apare în listă** — conectează tokenul (sau intră în programul lui), apoi
  reîmprospătează lista. În listă apar doar certificatele disponibile în acel moment.

> Programul din zona de notificări (documentele de semnat) intră în continuare cu utilizator și
> parolă.

## După conectare: anul și subunitatea
<!-- slice: 0001, 0086, 0097, 0097-03, 0113-07, 0113-08, 0097-18 -->

În bara de titlu a ferestrei principale alegi **An Date** (anul de lucru) și **Subunitate**.
Fiecare subunitate are sursa/sectorul ei (de exemplu 02A), așa că alegând subunitatea alegi și sursa.
Când sunt cel puțin două, lista are și **«Toate»**.
Schimbarea lor reîncarcă lista de angajamente și toate ecranele. Ultima
alegere se ține minte pentru data viitoare.

Dacă ai acces la mai multe unități, poți trece la alta fără să te conectezi din nou, din bara de
titlu — [Unitatea de lucru](topic:contabil.fereastra).

**Paginile deschise urmează bara de titlu.** La schimbarea **unității** sau a **anului**, paginile
**E-Factura** (Vânzare, Cumpărare, Trimite la Vercon) și **Extrase de cont** se deschid din nou, singure, pe
unitatea și anul noi — nu rămâne nicio listă a unității vechi. Pagina care era în față rămâne în față; cele puse
deoparte rămân deoparte.

- O factură de vânzare cu **modificări nesalvate** întreabă mai întâi: **Da** o salvează, **Nu** renunță la
  modificări, **Anulează** lasă unitatea (sau anul) neschimbat.
- La schimbarea **unității**, celelalte pagini care depind de unitate (de exemplu «Modificare operații», «Transport
  cadre», rapoartele ADECHIT și VERCON) se **închid**. Una care nu se închide, pentru că are modificări
  nesalvate, oprește schimbarea, cu un mesaj; salvezi sau renunți la modificări și încerci din nou.
- **Ajutorul** și **Istoricul versiunilor** rămân deschise.
- Schimbarea **subunității** nu redeschide paginile.

## Când expiră sesiunea
<!-- slice: 0097, 0097-13, 0000-200, 0114-32, 0097-16, 0000-219, 0097-17, 0000-227 -->

Sesiunea cu serverul K-BOT expiră după **30 de minute fără activitate**. Cât timp lucrezi, nu expiră. La următoarea acțiune
K-BOT te conectează din nou, pe **aceeași unitate**, în unul din două feluri:

- **singur, fără nicio fereastră**, oricând, dacă parola e ținută minte
  (**«Ține minte parola până la repornirea calculatorului»**, mai jos);
- **singur, fără nicio fereastră**, cu parola scrisă la intrare (sau cu tokenul, dacă așa ai intrat), dacă ultima conectare în
  fereastră e mai nouă decât intervalul ales în **Setări › Informații › Autentificare** (implicit 30 de minute);
- **cu fereastra de conectare**, altfel. Scrii din nou parola și continui de unde ai rămas.

Dacă serverul refuză reconectarea singură (de exemplu parola s-a schimbat între timp ori tokenul a fost scos), apare
fereastra. La **pornirea** K-BOT fereastra de conectare apare întotdeauna.

La fel se întâmplă și în fereastra **Setări**. Dacă acolo te conectezi din nou pe **altă unitate**, nu se salvează nimic și
apare mesajul «Unitatea de lucru s-a schimbat la reautentificare. Închideți «Setări» și deschideți-le din nou.»

**Cât lucrează robotul FOREXE, sesiunea nu expiră.** Cele 30 de minute încep din nou când robotul termină sau se oprește cu eroare.

**Când lucrezi tu în pagina FOREXE** și sesiunea a expirat, la începerea unei rezervări sau la salvarea unei rezervări ori
recepții K-BOT se reconectează. Dacă apare fereastra de conectare, pagina așteaptă. Dacă o închizi fără să te conectezi,
rezervarea nu începe, iar salvarea nu se trimite («Salvarea nu s-a trimis.»): apeși din nou și te conectezi.

La fel se reconectează fereastra notei de corecție și încărcarea pe server a unui document semnat.

## «Ține minte parola până la repornirea calculatorului»
<!-- slice: 0097, 0097-04, 0114-32, 0097-17, 0000-227 -->

Bifa aceasta apare sub parolă, indiferent dacă [opțiunile avansate](topic:avansat) sunt pornite sau
nu, atât timp cât nu a fost ascunsă din Setări › Informații › Autentificare. Starea ei se schimbă doar cu
opțiunile avansate pornite.

- Bifată: parola se păstrează **criptată, pentru contul tău Windows**, până la repornirea
  calculatorului sau ieșirea din Windows. Până atunci, la pornire, fereastra de conectare vine cu
  utilizatorul și parola deja completate: apeși doar «Continuă».
- Cât lucrezi în K-BOT, cu parola ținută minte fereastra de conectare **nu mai apare**: K-BOT se reconectează singur.
  Apare doar dacă serverul refuză parola, de exemplu pentru că a fost schimbată.
- Debifată la conectare: parola memorată se șterge.
- Fără această bifă, parola **nu se păstrează** niciodată pe calculator.

## Prima conectare: schimbarea parolei inițiale
<!-- slice: 0000-67 -->

Dacă parola contului este încă cea primită de la administrator, după **Continuă** nu se mai
deschide lista de unități, ci fereastra **Schimbarea parolei**. Aplicația nu pornește până nu
schimbi parola.

1. Pe adresa de e-mail a contului primești un **cod de confirmare**. Dacă nu a sosit, apasă
   **Trimite din nou codul**.
2. Scrie codul, apoi **parola nouă** și confirmarea ei.
3. Sub câmpuri vezi cerințele parolei (lungime, cifre, majuscule, minuscule, caractere speciale),
   fiecare bifat când este îndeplinit. Dacă lipsește ceva, scrie ce anume lipsește.
4. Apasă butonul din dreapta. Te conectezi apoi normal, cu **parola nouă**.

Dacă închizi fereastra fără să schimbi parola, rămâi la fereastra de conectare. Aceleași cerințe
se aplică și la schimbarea parolei din **Setări**.
