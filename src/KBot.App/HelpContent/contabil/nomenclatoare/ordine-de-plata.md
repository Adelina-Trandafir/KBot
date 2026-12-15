---
id: contabil.nomenclatoare.ordine-de-plata
title: Ordine de plată - OP Cod Bare
part: contabil
order: 49
parent: contabil.nomenclatoare
screens: OpuriForm, OpuriPage
keywords: arbore ordine de plată, grupează după furnizori, ordin de plată, ordine de plată, OP, OP cod bare, OPuri, adaugă OP, modifică OP, șterge OP, lista ordinelor, facturi asociate, facturi neasociate, beneficiar, plătitor, IBAN, cod angajament, indicator, cod trezorerie
---
<!-- slice: AV02-10, AV02-14, AV02-15, 0000-242, 0000-244, 0000-245, AV02-16, 0000-246, OP01-01, OP02-01 -->
Din ribbon, fila **Introducere date › Introducere Date › «Ordine de plată»** se deschide fereastra cu **ordinele de plată** ale subunității și ale anului alese în bara de titlu. Ca și **«Operații contabile»**, se deschide peste fereastra principală și lucrează în subunitatea și anul din clipa deschiderii. Dacă în bara de titlu este aleasă varianta **«Toate»**, fereastra se deschide fără niciun mesaj și arată ordinele **tuturor subunităților** anului; fiecare ordin se citește, se modifică, se tipărește și se șterge pe subunitatea lui. **«Adaugă OP»** rămâne gri pe «Toate»: un ordin nou se emite pe o singură subunitate, deci alege-o întâi: bara de titlu a ferestrei are lista **«Subunitate»** (cu «Toate»), iar alegerea se face și în fereastra principală.

Bara verticală din stânga alege pagina. Deocamdată există **«OP Cod Bare»**.

## OP Cod Bare
<!-- slice: AV02-10, AV02-14, 0000-242, 0000-244, OP01-01, OP02-01 -->

Pagina are două părți, între care poți muta bara de despărțire cu mouse-ul.

- **În stânga** vezi **arborele ordinelor**. Rădăcina este **«Toate OPurile»**, apoi lunile, cea mai nouă prima; sub fiecare lună sunt ordinele ei, cel mai nou primul, scrise ca **«OP număr / dată»**. În dreapta fiecărui rând apare **totalul** lunii (sau al tuturor ordinelor, la rădăcină), iar la un ordin valoarea lui. Alegi un ordin cu un clic și îi vezi datele în dreapta. Căutarea de sub titlu găsește un ordin după număr, după dată sau după beneficiar (tastezi cel puțin trei litere sau cifre). Butonul din dreapta titlului **«OPURI»** deschide opțiunile arborelui: **«Grupează după furnizori»** pune în loc de luni furnizorii, în ordine alfabetică, fiecare cu ordinele lui (cel mai nou primul) și cu totalul lui; apasă din nou opțiunea ca să revii la luni. Tot acolo alegi **ce beneficiari vezi**: **«Arată beneficiari Furnizori»** (implicit), **«Burse»**, **«Salarii»** sau **«Transport»**. Alegerile se exclud: arborele arată numai ordinele beneficiarilor aleși, iar titlul îți spune care sunt; opțiunea în vigoare nu mai apare în listă. Un ordin adăugat din această fereastră este un ordin de furnizor.
- **În dreapta, sus** vezi datele ordinului ales: numărul, data, valoarea (la dreapta), codul de program și explicația. Dedesubt, un singur tabel cu rândurile **Denumire**, **Cod fiscal**, **Clasificație**, **Cont IBAN** și **Banca** și cu coloanele **Plătitor** și **Beneficiar**. La alegerea unui ordin din arbore se completează și clasificația plătitorului. În coloana **Beneficiar**, rândul «Clasificație» arată **codul de angajament** al beneficiarului pe acea clasificație, cu **indicatorul** care rezultă din ea. Banca se află din IBAN: la un cont de trezorerie este unitatea de trezorerie, la oricare altul banca cu codul din IBAN. Casetele cu text sunt centrate, cu excepția valorii și a explicației.
- **În dreapta, jos**, bara de deasupra tabelului alege ce vezi:
  - **Facturi asociate** – facturile pe care le plătește ordinul ales și cât din fiecare (și pe cele din anul anterior, dacă ordinul le plătește);
  - **Facturi neasociate** – facturile beneficiarului din anul curent care mai au rest de plată și nu sunt plătite de acest ordin;
  - **Facturi an anterior** – la fel, pentru anul anterior.

Bara dintre arbore și date, cea dintre date și facturi se mută cu mouse-ul. Cu clic dreapta pe un ordin din arbore se deschide meniul lui, cu **«Modifică»** și **«Șterge»**.

Un ordin poate să nu aibă operație contabilă; el apare în listă ca oricare altul.

## Adaugă, modifică, salvează, renunță
<!-- slice: AV02-10, AV02-14, 0000-244, OP01-01, OP02-01, RBB0-01, 0000-268 -->

Butoanele sunt în **ribbonul ferestrei principale, în dreapta**, lângă **«Închide»**: **«Adăugare»**, **«Salvare»**, **«Renunță»** (grupul EDITARE) și **«Tipărește OP»**. **«Modifică»** și **«Șterge»** sunt în meniul ordinului din arbore (clic dreapta pe ordin). Cât timp adaugi sau modifici un ordin, arborele este blocat și câmpurile din dreapta sunt deschise; după **«Salvează OP»** sau **«Renunță»** revii la arbore.

- **Adaugă OP** – propune numărul următor (provizoriu: numărul final îl dă salvarea; dacă diferă, aplicația îți spune) și data de azi. La apăsarea lui «+», **denumirea** și **codul fiscal** ale plătitorului (unitatea ta) apar completate. În tabel, singurele celule pe care le poți schimba în coloana **Plătitor** sunt cele ale **clasificației** (poți tasta o parte din cod sau din denumire); din clasificație se face **IBAN-ul plătitor**, care apare doar de citit. În coloana **Beneficiar** alegi **denumirea** (se pot căuta scriind), **codul de angajament** (la alegerea beneficiarului, dacă are un singur cod pe clasificație, apare completat, împreună cu indicatorul care rezultă din clasificație; dacă are mai multe sau niciunul, caseta se deschide și îl alegi tu) și **contul** (cel implicit este propus). **Banca** de lângă fiecare IBAN se completează singură. Celulele care nu se schimbă sunt doar blocate, nu înnegrite. Fără **codul de trezorerie** al subunității (câmpul «Cod trezorerie» din fereastra subunității) un ordin nou nu se poate adăuga, iar clasificația plătitorului nu se completează nici pe ordinele vechi: mesajul care te anunță are butonul **Adaugă**, care deschide fereastra subunității cu cursorul pe «Cod trezorerie»; după salvare ordinul nou continuă. Codul de angajament și indicatorul se iau din asocierea beneficiarului cu clasificația; dacă lipsesc, aplicația întreabă dacă continui fără ele.
- **Modifică** (meniul ordinului din arbore) – deschide câmpurile ordinului ales. Un ordin adăugat într-un OPME sau confirmat de un extras de cont **nu se modifică** (aplicația spune de ce). Dacă ordinul are operație contabilă, aceasta se mută odată cu el (suma, numărul și data), dacă luna nu este închisă. La **modificare** poți alege alt cod de angajament al beneficiarului (dacă are mai multe pe clasificație); asocierea angajamentelor cu partenerii se schimbă tot din fereastra partenerilor.
- **Sumele pe facturi** – în coloana **«De plată»** (sau **«Plătit pe OP»**, la facturile asociate) scrii, pe fiecare rând, cât plătește ordinul din factura respectivă. Nu poți trece de restul de plată al facturii. **0** scoate factura din ordin. **Valoarea ordinului** este totalul acestor sume; fără nicio factură, o scrii tu.
- **Beneficiarul** nu se schimbă cât timp pe facturi sunt sume de plată: pune întâi 0 pe ele.
- **Explicația** are între 1 și 75 de caractere, fără diacritice și fără virgule (ANAF le refuză); până nu o scrii tu, se face din numerele facturilor plătite.
- **Renunță** – lasă ordinul așa cum era; dacă ai scris ceva, aplicația întreabă. La închiderea ferestrei cu un ordin nesalvat aplicația întreabă dacă îl salvezi.
- **Ștergerea** (**«Șterge»** din meniul ordinului din arbore) șterge ordinul, după o întrebare. Un ordin blocat (în OPME sau confirmat de extras) nu are această opțiune. Plata ordinului rămâne; facturile ei rămân plătite.

## Tipărește OP (PDF cu cod de bare)
<!-- slice: AV02-15, 0000-245, OP02-01 -->

**«Tipărește OP»**, în ribbonul ferestrei principale, face **PDF-ul «Ordin de plată»** al ordinului ales în arbore și îl arată în aceeași fereastră, **peste datele ordinului**; arborele rămâne la locul lui. Te întorci la date cu un clic pe un ordin din arbore sau cu oricare alt buton al ferestrei. Pagina are ordinul de **două ori**, al doilea sub o linie punctată, cu **codul de bare** și suma în litere. Datele (plătitorul, beneficiarul, băncile, codul de angajament, indicatorul, programul) sunt cele ale ordinului. Banca beneficiarului la un cont de trezorerie se ia din tabelul codurilor de trezorerie; dacă tabelul nu este încărcat, câmpul «La» rămâne gol și aplicația te anunță.

Rapoartele (centralizatorul și Excelul) și tipărirea mai multor ordine odată nu sunt încă în fereastră.
