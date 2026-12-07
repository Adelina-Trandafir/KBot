---
id: schimba-unitatea-anul
title: Schimbă unitatea, anul sau subunitatea
part: contabil
keywords: schimb unitate unitatea an anul subunitate subunitatea sursa sector ss perioada selector bara titlu lucrez alta unitate
starts: KbotForm
host-key: schimba-unitatea-anul
---
<!-- slice: 000T-10, 0113-07 -->

## Unde se schimbă
<!-- slice: 000T-10, 000T-13, 0113-07 -->
target: KbotForm.capBar
În <b>bara de titlu</b> a ferestrei principale sunt trei selectoare: <b>unitatea</b>, <b>anul</b> și <b>subunitatea</b> (care alege și sursa/sectorul). Fiecare apare doar când ai de ales între cel puțin două variante, așa că unele pot lipsi. Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Unitatea
<!-- slice: 000T-10 -->
target: KbotForm.capBar
part: unit
when: visible
wait: signal:selector-unit
optional: yes
why: Selectorul de unitate apare doar dacă ai acces la mai multe unități.
Apasă <b>numele unității</b> din bara de titlu și alege altă unitate.<BR>
<mark>La schimbarea unității sesiunea FOREXE se închide singură (nu se poate schimba cât rulează o operație FOREXE), iar lista de angajamente se citește din nou pentru unitatea nouă.</mark>

## Anul
<!-- slice: 000T-10 -->
target: KbotForm.capBar
part: year
when: visible
wait: signal:selector-year
optional: yes
why: Selectorul de an apare doar dacă unitatea are mai mulți ani configurați.
Apasă <b>anul</b> din bara de titlu și alege anul cu care lucrezi.

## Subunitatea
<!-- slice: 000T-10, 0113-07 -->
target: KbotForm.capBar
part: subunit
when: visible
wait: signal:selector-subunit
optional: yes
why: Selectorul de subunitate apare doar dacă anul are cel puțin două subunități.
Apasă <b>«Subunitate»</b> din bara de titlu și alege subunitatea cu care lucrezi: K-BOT trece singur și pe sursa/sectorul ei.<BR>
<mark>Alegerea «Toate» arată toate sursele anului, iar ecranele contabile rămân pe ultima subunitate aleasă.</mark>

## Gata
<!-- slice: 000T-10 -->
La fiecare schimbare lista de angajamente se citește din nou pentru alegerea făcută. Apasă «Gata».
