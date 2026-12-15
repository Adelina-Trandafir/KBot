---
id: contabil.nomenclatoare.plan-conturi
title: Plan de conturi
part: contabil
order: 30
parent: contabil.nomenclatoare
screens: PlanContForm, PlanContConturiView, PlanContSolduriView, SubunitateEditForm
keywords: plan de conturi, modificare, export excel, sector, sursa, conturi, cont, subunitate, subunitati, capitol, analitic, simbol, clasificatie functionala, clasificatie economica, zecimale salarii, zec2, solduri initiale, rulaje, sold initial, rulaj cumulat
---
<!-- slice: AV01-04, 0093-06, 0000-192, AV10-01, 0113-07 -->
Din ribbon, fila **Configurări › Date › Plan de conturi** se deschide planul de conturi al unei **subunități**.
O subunitate este o altă unitate subordonată, cu contabilitatea ei: de ea țin **capitolul** (de exemplu 65.01),
**sectorul și sursa** (de exemplu 01A) și numărul de zecimale al salariilor.

Fereastra se deschide **peste fereastra principală**, ca «Parteneri»: cât e deschisă, din fereastra principală merge doar capătul din dreapta al ribbonului ([Fereastra principală](topic:contabil.fereastra)).
Are două vederi, una câte una: **conturile** (arbore și câmpurile contului) și **soldurile inițiale** (un tabel). Trecerea de la una la
alta se face cu un buton din ribbon, în grupul din dreapta (vezi mai jos).

<!-- slice: AV01-07, AV01-10 -->
Mesajele ferestrei (o atenționare sau o eroare) apar într-o **casetă colorată** deasupra conținutului,
ca în ordonanțarea de plată: galben pentru o atenționare, roșu pentru o eroare. Nu arată indicații de lucru. Când nu e nimic de spus,
caseta nu se vede și nu ocupă loc. În arborele de conturi, **săgețile** de la tastatură deschid contul la care ajungi, ca un clic; pe un nod
de grupare (clasă, cont de bază, clasificație) nu se întâmplă nimic.

## Subunitatea
<!-- slice: AV01-04, AV01-06, AV04-01, 0000-185, AV10-01, 0113-07, 0133-04, 0000-240, AV02-14, 0000-243 -->

- **Cod trezorerie** (în fereastra subunității, opțional) – codul de trezorerie al unității, de forma **24A**: două cifre și litera sursei subunității. Din el se face contul IBAN al plătitorului pe [ordinele de plată](topic:contabil.nomenclatoare.ordine-de-plata). La o unitate migrată din Access se completează singur; îl poți scrie sau schimba și de mână. Fără el nu poți adăuga un ordin de plată nou.
- Același **capitol** îl pot avea doar o subunitate și copiii ei; **subunitățile de proiect** pot avea capitolul subunității principale.
- În plan se văd conturile cu **sectorul și sursa subunității**, iar subunitatea este cea aleasă în lista **«Subunitate»** din bara de titlu
  a ferestrei, cu **sursa și sectorul ei** (de exemplu 02A). Lista pornește de la alegerea din fereastra principală și schimbă numai această
  fereastră; alegând o subunitate treci și pe sursa ei, iar planul de conturi se încarcă din nou. Dacă nicio subunitate
  nu are sursa aleasă, planul rămâne gol.
- Un cont nu este numai al unei subunități: **subunitățile cu aceeași sursă văd aceleași conturi**, cu aceleași solduri inițiale. Un simbol
  de cont există o singură dată în unitate.
- Lista **«Subunitate»** de pe bara de titlu apare când sunt cel puțin două subunități și cuprinde **«Toate»** și numele lor (la deschidere, cea aleasă în fereastra principală). Pe
  **«Toate»** planul arată subunitatea rămasă pe ecran, dar sursa nu mai e limitată.
- Sectorul și sursa subunității sunt cele **propuse unui cont nou** când bara de titlu a ferestrei este pe «Toate»; fiecare cont își are propriul
  sector și propria sursă. Dacă salvezi un cont cu altă sursă decât a subunității, K-BOT îți spune cu ce sursă l-a salvat: contul nu mai
  apare în lista de pe ecran, ci la subunitățile cu sursa lui.
- Conturile scoase din uz (inactive) nu apar în arbore și în tabelul de solduri. Le arăți din **butonul din dreapta capului arborelui**
  (rotița), cu rândul **«Arată și conturile inactive»**; alegerea se aplică la ambele vederi.

## Conturile
<!-- slice: AV01-04, 0123-06, AV01-06, AV10-01, ME08-01, RBB0-01, 0000-268 -->

Arborele din stânga are conturile subunității, pe **clase**, apoi pe **cont de bază**, apoi (când contul le are) pe
**clasificație funcțională** și **economică**; frunza este contul complet. Un cont fără clasificație economică (sau fără
niciuna) apare direct sub nivelul cel mai de jos pe care îl are. Cu **lupa** din capul arborelui cauți după
o parte din simbol sau din denumire. Când denumirea din dreapta nu încape pe rând, ea nu dispare: se taie și se încheie cu «...».

La dreapta, câmpurile contului ales. **Ele nu se pot schimba până nu apeși «Modificare»** (sau «Adăugare», pentru un cont nou):
așa nu se mai schimbă un cont din greșeală.

- **Cont de bază** — din nomenclatorul comun (7 cifre); tastezi o parte din cifre sau din denumire și lista se restrânge.
  El spune dacă contul poate avea clasificație funcțională și / sau economică.
- **Sector** și **Sursă** — urmează alegerea din **bara de titlu** a ferestrei: un cont nou le ia de acolo și câmpurile
  doar le arată. Când acolo este **«Toate»**, le alegi chiar aici, pe cont (la un cont nou apar cele ale subunității).
- **Clsf. funcțională** / **Clsf. economică** — bifa se poate pune doar când contul de bază admite clasificația; ea este
  **opțională**. Când o bifezi, devine activ câmpul de lângă ea și îl completezi tu (nu se propune nimic). Când o debifezi, câmpul
  se golește și se oprește. Clasificația economică nu merge fără cea funcțională. Când contul nu admite clasificația, bifa este oprită.
  Lista **«Clsf. funcțională»** cuprinde atât clasificațiile de cheltuieli, cât și pe cele de **venituri** (de exemplu 331400,
  pentru un cont de venituri).
- **Analitic** — cifre, litere mari și «_», cel mult 10 caractere; gol = cont sintetic. Pentru conturile de furnizori (401),
  cheltuieli și venituri K-BOT întreabă o dată dacă ești sigur.
- **Fel cont** (A activ, B bifuncțional, P pasiv) și **Denumire cont** — la un cont nou se propun din nomenclator.
- **Sold inițial debitor / creditor** și **Rulaj cumul. debitor / creditor** — ale contului, pentru anul de lucru.
- Simbolul contului (de exemplu 117000001A) se compune singur: cont + sector și sursă + clasificații + analitic. Jos, lângă butoane,
  vezi doar previzualizarea; la **«Salvare»** îl scrie serverul.

Butoane: **«Modificare»** deblochează câmpurile contului ales, **«Adăugare»** golește câmpurile pentru un cont nou,
**«Salvare»** scrie contul și soldurile lui (apoi câmpurile se blochează la loc), **«Renunță»** renunță la modificări,
**«Ștergere»** șterge contul ales. **«Export»** (în ribbon, grupul «Import / Export») salvează planul subunității, cu soldurile inițiale și rulajele, în
ordinea **debit, apoi credit**, cu sumele în format cu două zecimale.

Un cont care are **operații**, apare într-un **șablon** sau are **sold inițial** nu se șterge niciodată: K-BOT spune unde este
folosit. Simbolul unui cont folosit nu se mai poate schimba.

## Soldurile inițiale
<!-- slice: AV01-04, AV01-06, AV04-01, 0000-185, AV19-07, 0000-204 -->

Butonul **«Afișează solduri inițiale»** (în ribbon, în grupul din dreapta, cât timp fereastra este deschisă) schimbă vederea: arborele **și câmpurile contului dispar**, iar în loc apare un
tabel cu câte un rând pentru fiecare cont din plan: **Simbol Cont, S.I. Debitor, S.I. Creditor, R.P. Debitor, R.P. Creditor**
(rulajele precedente; mereu debit înaintea creditului). Nu există rând gol de adăugat: conturile vin din plan.

- Tastezi direct în tabel; sumele sunt numere cu două zecimale; pot fi și negative.
- **Un rând modificat se salvează singur** când treci pe alt rând (și când închizi vederea sau fereastra). Dacă serverul refuză, ești
  adus înapoi pe rând, cu mesajul.
- **«Ascunde soldurile inițiale»** aduce înapoi arborele și câmpurile.
- Soldurile sunt ale **anului de lucru** al ferestrei (se vede în titlu).
