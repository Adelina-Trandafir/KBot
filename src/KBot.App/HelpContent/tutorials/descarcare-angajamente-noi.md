---
id: descarcare-angajamente-noi
title: Descarcă angajamentele noi din FOREXE
part: contabil
keywords: descarc descarcare angajamente noi lista forexe actualizez reimprospatez adaug nou arbore sfarsit
starts: KbotForm
host-key: descarcare-angajamente-noi
---
<!-- slice: 000T-10 -->

## Iconița din dreapta jos
<!-- slice: 000T-10, 0114-12, 0000-90 -->
target: KbotForm.tree
part: footer.right
wait: click
Apasă <b>iconița de reîmprospătare</b> din dreapta jos, sub lista de angajamente (sau textul «Actualizează» de lângă ea). Se deschide un meniu mic, deasupra ei.

## «Descarcă angajamente NOI»
<!-- slice: 0114-12, 0000-90, 0097-10, 0113-08 -->
anchor: popup.noi
wait: signal:footer-menu:noi
Alege <b>«Descarcă angajamente NOI»</b>. K-BOT citește din FOREXE lista angajamentelor curente, de pe toate programele, până la cel mai nou angajament adus data trecută (prima dată citește toată lista).<BR>
<mark>Cele noi se adaugă goale, doar cu antetul (fără indicatori, recepții sau plăți); cele existente rămân neatinse. Se trece prin «Coada robotului», dacă mai e o lucrare în curs.</mark>

## Urmărește progresul
<!-- slice: 000T-10 -->
target: KbotForm.forexeFooter
În banda de jos vezi progresul. La sfârșit nu apare nicio fereastră: o descărcare reușită e tăcută, iar cifrele (câte sunt în FOREXE, câte s-au adăugat) merg doar în jurnalul mesajelor.

## Unde apar cele noi (după nume)
<!-- slice: 000T-10, 000T-13, 0133-01, 0000-239 -->
target: KbotForm.tree
when: condition:sort-name
Arborele e sortat <b>după nume</b>: angajamentele noi apar la locul lor <b>alfabetic</b>, printre celelalte, pentru sursa subunității alese în bara de titlu.<BR>
<mark>Dacă angajamentul nou e pe altă sursă, nu-l vei vedea: alege în bara de titlu altă subunitate sau «Toate».</mark> Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Unde apar cele noi (după data creării)
<!-- slice: 000T-10, 000T-13 -->
target: KbotForm.tree
when: condition:sort-date
Arborele e sortat <b>după data creării</b>. Un angajament abia adăugat nu are încă dată de creare (ea vine odată cu descărcarea lui completă), așa că stă la <b>sfârșitul listei</b>, în ordine alfabetică, după cele cu dată.<BR>
<mark>Arborele arată toate sursele anului, deci nu trebuie schimbată nicio sursă ca să-l găsești.</mark> Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Descarcă-l complet
<!-- slice: 000T-10 -->
target: KbotForm.tree
wait: click
optional: yes
why: Un angajament nou poate fi descărcat complet și mai târziu.
Ca să aduci <b>tot angajamentul</b> (indicatori, recepții, plăți), selectează-l și apasă butonul din dreapta rândului lui, care apare la survolare.<BR>
<mark>Dacă descărcarea pe mai multe taburi e activată în Setări, K-BOT te întreabă după reîmprospătare dacă vrei să le descarce chiar acum pe cele noi.</mark>
