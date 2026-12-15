---
id: contabil.nomenclatoare.dispozitii-bugetare
title: Dispoziții bugetare
part: contabil
order: 50
parent: contabil.nomenclatoare
screens: DispozitiiForm
keywords: dispoziții bugetare, dispoziție bugetară, deschideri de credite, deschidere credite, retragere credite, repartizare credite bugetare, cont credite bugetare, CCB, capitol, titlu, DB, extras, adaugă dispoziție, modifică dispoziție
---
<!-- slice: DISP-06, 0000-266 -->
Din ribbon, fila **Introducere date › Introducere Date › «Dispoziții bugetare»** se deschide fereastra cu **deschiderile de credite** ale subunității și ale anului alese în bara de titlu. Se deschide peste fereastra principală. Dacă în bara de titlu nu este aleasă o singură subunitate, alege una din bara de titlu a ferestrei.

## Arborele din stânga
<!-- slice: DISP-06, 0000-266 -->

Arborele grupează dispozițiile pe **lună / an** (cea mai nouă prima), iar sub fiecare lună fiecare dispoziție este scrisă ca **«număr / dată»**. Butonul din dreapta titlului arborelui alege ce vezi; cele două liste se exclud:

- **«Dispoziții existente»** – cele salvate în K-BOT;
- **«Dispoziții noi (din extrase)»** – cele care apar în extrasele de cont și nu sunt încă în K-BOT. Sunt listate cele ale sursei subunității, din anul ales.

## Datele dispoziției
<!-- slice: DISP-06, 0000-266 -->

Sus sunt **numărul**, **data** (cu calendar), **CCB** (contul de credite bugetare: sectorul și sursa subunității, completat singur) și **capitolul**. Dacă subunitatea are un singur capitol, se pune singur; dacă are mai multe, îl alegi.

Dedesubt, tabelul este grupat pe **formă**, apoi pe **titlu**, cu câte un rând pentru fiecare **clasificație**: clasificația, explicația și suma. Fiecare grupă își arată totalul, iar totalul dispoziției este jos, la **«TOTAL»**. La titlu se vede explicația lui («DESCHIDERE CR. ...», iar la o sumă negativă «RETRAGERE CR. ...»). Un titlu cu clasificații în mai multe forme apare sub fiecare.

## Adaugă, modifică, salvează
<!-- slice: DISP-06, DISP-07, 0000-266, 0000-267, RBB0-01, 0000-268 -->

Butoanele ferestrei stau în **dreapta ribbonului**, lângă «Închide».

- **De mână:** în lista **«Dispoziții existente»** apasă **«Adăugare»**. Scrii numărul și data, alegi capitolul dacă sunt mai multe și completezi
  sumele pe clasificații. Se leagă de extras când acesta este descărcat.
- La o dispoziție **nouă** (din extrase) apare **«Adăugare»**: tabelul se completează cu clasificațiile titlurilor din extras, iar la fiecare titlu vezi suma din extras. Scrii sumele pe clasificații; totalul fiecărui titlu trebuie să fie egal cu suma din extras, altfel salvarea este refuzată.
- La o dispoziție **existentă** apare și **«Modificare»**: tabelul arată toate clasificațiile capitolului, cu sumele scrise deja. Un rând lăsat fără sumă nu se păstrează, iar un titlu rămas fără sume dispare din dispoziție.
- **«Salvare»** păstrează dispoziția; **«Renunță»** o lasă cum era. Cât scrii, arborele este blocat.

Numărul nu poate fi folosit de două ori în același an la aceeași subunitate.

## Legătura cu extrasul
<!-- slice: DISP-06, DISP-08, 0000-266, 0000-267 -->

La salvare, K-BOT leagă singur titlurile de liniile de extras care se potrivesc (număr, an, sursă, titlu și sumă, cu aceeași dată). Dacă numai data diferă, te întreabă, cu ambele date în mesaj. Dacă o linie nu se potrivește, mesajul îți spune de ce.

**După «Descarcă extrase»** K-BOT leagă la fel tot ce se potrivește. Despre liniile nou aduse îți spune: te întreabă dacă diferă numai data,
îți arată de ce nu s-a legat o linie și, pentru dispozițiile care nu sunt în K-BOT, îți propune să le completezi.

Un titlu legat de extras își păstrează suma și numărul: la o modificare care le-ar schimba, salvarea este refuzată.
