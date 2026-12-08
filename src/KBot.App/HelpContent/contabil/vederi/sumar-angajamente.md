---
id: contabil.vederi.sumar-angajamente
title: Sumar Angajamente
part: contabil
order: 11
parent: contabil.vederi
screens: SumarAngajamenteView
keywords: angajamente active, lista angajamentelor active, versiuni, istoric, diferente, credit bugetar, buget, rezervari, receptii, plati, sincronizeaza, excel, informatii complete, verificare, grupare, sursa, inactive, rezervari zero, status
---
<!-- slice: 0097-14, 0097-15, 0000-208 -->
Lista **tuturor angajamentelor active**, așa cum le arată FOREXE, **păstrată pe versiuni**. În stânga e arborele versiunilor, în dreapta
liniile versiunii alese, **grupate pe angajament** (grupurile sunt strânse când deschizi fereastra). Versiunea curentă e pusă lângă ce are K-BOT, ca să vezi dintr-o privire **unde nu se potrivesc cifrele** și să le
repari cu un clic. Nu depinde de angajamentul ales în arbore, dar **ține cont de sursa aleasă sus, în bara ferestrei**.

**Unde o găsești:** în ribbon, fila **Angajamente**, grupul **Navigare**, butonul **Sumar Angajamente** — lângă «Lista angajamentelor». Se deschide într-o **fereastră de sine stătătoare** (popup) deasupra ferestrei principale; o închizi cu **Închide** din ribbon, în dreapta (fereastra nu are buton de închidere jos); o poți **maximiza** din bara ei de titlu.

<!-- capture: sumar-angajamente | caption: Fereastra «Sumar Angajamente», cu arborele de versiuni | prepare: Conectați-vă la FOREXE și așteptați ca lista să se încarce; apoi, din ribbon (Angajamente › Navigare), apăsați «Sumar Angajamente». Ideal, cu mai multe versiuni în arbore și cu cel puțin un rând cu semn de exclamare. -->

## Și în vederea «Sumar», fără angajament ales
<!-- slice: 0097-15 -->
Aceeași listă apare **în vederea «Sumar» a ferestrei principale** cât timp **nu e ales niciun angajament** în arbore (la deschidere, sau după ce apeși încă o dată pe angajamentul ales și îl dezalegi).
Acolo vezi **doar versiunea cea mai nouă**, **fără arborele de versiuni**, iar tabelul e mai îngust: **nu are coloanele «Stare» și «Clasificația»**. **Codul, indicatorul, descrierea și sursa** au **o singură coloană, «Angajament»**: pe rândul grupului, pe două linii, sus **numele angajamentului, îngroșat**, iar dedesubt codul și sursa sau sursele lui (de exemplu `AAB2DD35323 · 02A`, sau `· 02A, 02E` dacă are mai multe); un nume prea lung îl citești în tooltip; pe liniile grupului vezi doar indicatorul (AAB). **Pâlnia din capul coloanei caută în nume**, nu în codul angajamentului. Locul câștigat merge la coloanele de sume, ca să încapă cifrele. Linia cu starea listei e **sub tabel**.
Butonul de **meniu** al unui angajament (cele trei linii orizontale) stă tot pe rândul grupului. **Opțiunile listei** («Arată Angajamentele Inactive») sunt la **rotița din capul ultimei coloane**, cea a butoanelor de meniu.
Lista întreagă se descarcă singură o dată pe zi. **Manual** o descarci cu butonul **Descarcă lista** din ribbon (grupul **Sumar**, în dreapta), vizibil cât timp lista e pe ecran în «Sumar» și cât timp e deschisă fereastra «Sumar Angajamente»; «Sincronizează» din subsolul arborelui există doar în pagina din ribbon, care rămâne cu arborele, ca să poți citi și versiunile vechi. Iconița de sincronizare de pe rândul grupului e aceeași cu cea din dreapta nodurilor listei de angajamente.

## De unde vin datele
<!-- slice: 0097-14, 0097-15, 0000-208 -->
**O dată pe zi, la conectarea la FOREXE**, K-BOT descarcă singur lista angajamentelor active (în coada robotului, ca orice altă
descărcare) și o păstrează, **chiar dacă fereastra nu e deschisă**. Nu trebuie să faci nimic. Dacă azi lista a fost deja verificată, la
următoarele conectări din aceeași zi nu se mai descarcă nimic. Sub tabel, fereastra scrie ce versiune vezi,
când a fost păstrată, câte linii și câte angajamente are și câte au diferențe.

Dacă vrei lista **acum**, apasă **Sincronizează** din josul arborelui de versiuni (iconița de reîmprospătare și textul de lângă ea): descărcarea se repetă fără să te reconectezi.
Dacă descărcarea sau păstrarea nu reușește, apare un mesaj, iar motivul se vede și în linia de sub tabel (descărcarea are motivul și în consola
FOREXE). Ce era deja pe ecran rămâne.

**Grupare.** Fiecare angajament e un **rând de grup** (codul și descrierea lui), strâns la deschidere; un clic pe el îi desface liniile. Un angajament cu **un singur indicator** nu se desface: rândul lui arată la fel ca celelalte (aceleași coloane și sume), dar fără triunghi, iar un clic pe el nu face nimic. Fiecare linie este
**un indicator al angajamentului**. Coloanele: starea (semnul), codul angajamentului, indicatorul (AAB, AA2…), descrierea, **sursa** (de exemplu 02E),
clasificația, apoi **perechi FOREXE / K-BOT** pentru credit bugetar, rezervări, recepții și plăți, și starea din FOREXE.
Capul tabelului are **două rânduri**: sus titlul perechii (**Credit bugetar**, **Rezervări**, **Recepții**, **Plăți**), jos cele două coloane ale ei, **FOREXE** și **K-BOT**.
Pe o versiune veche, fără coloanele K-BOT, titlul de sus stă doar peste coloana FOREXE.
**Rândul grupului arată și totalurile angajamentului**: doar sumele, pe cele opt coloane de cifre (credit bugetar, rezervări, recepții, plăți, FOREXE și K-BOT), adunate pe liniile lui.
**Totalul K-BOT care diferă de al FOREXE-ului apare cu roșu îngroșat**, ca cifra de pe linie. Rândul grupului are fundalul alb, iar **codul angajamentului începe în coloana lui**: în prima coloană, a statusului, stau doar triunghiul de desfăcut și semnul.
Cifrele din FOREXE sunt baza: **cifra din K-BOT care diferă de a FOREXE-ului apare cu roșu îngroșat**.

## Linii inactive și sursa
<!-- slice: 0097-15, 0000-208, 0133-01, 0000-239 -->
- **Liniile cu rezervări FOREXE 0 nu se arată** (sunt angajamentele inactive). Ca să le vezi, apasă iconița de opțiuni din capul arborelui de versiuni
  (rotița, în dreapta) și bifează **Arată Angajamentele Inactive**: lista arată atunci **doar** liniile ascunse de regula aceasta. Bifa se scoate la fel.
  Linia de sub tabel spune câte linii inactive sunt ascunse.
- **Sursa.** Fereastra urmează subunitatea din bara de titlu: cu o subunitate aleasă vezi doar liniile sursei ei; cu **Toate**, liniile tuturor surselor. Schimbi subunitatea sus și lista se schimbă pe loc.

## Versiunile (arborele din stânga)
<!-- slice: 0097-14, 0097-15, 0000-208 -->
Fiecare conectare **verifică** lista, dar **versiune nouă apare doar când s-a schimbat ceva** față de ultima: o linie în plus, o linie
dispărută sau orice sumă ori text schimbat pe o linie. Dacă verifici azi și lista e la fel, numărul versiunii **rămâne același**; se
mută doar data «ultima verificare» a versiunii.

Arborele arată versiunile, **cea mai nouă prima** (scrisă îngroșat, e cea curentă). Pe fiecare nod: numărul versiunii, data la care
s-a schimbat lista (ora e în tooltip) și, în dreapta, numărul de linii. Ține cursorul pe un nod: tooltipul spune data păstrării, **ultima verificare** care a găsit lista
așa, câte linii are și **ce s-a schimbat față de versiunea dinainte** (câte linii adăugate, scoase, modificate).

Un clic pe o versiune îi arată liniile în dreapta. La deschiderea ferestrei vezi versiunea curentă. Arborele stă într-un panou pe care îl
poți lărgi sau strânge trăgând de marginea lui.

**Versiunile vechi** arată doar ce raporta FOREXE atunci. Coloanele K-BOT, semnul de status și butonul de meniu al grupurilor lipsesc: K-BOT-ul de azi nu
spune nimic despre ziua aceea, deci nu se compară nimic. Comparația cu K-BOT (semnul de status, cifrele roșii și meniul de mai jos) se face doar pe versiunea curentă.

## Semnul din coloana «Status»
<!-- slice: 0097-14, 0097-15, 0000-208 -->
Pe versiunea curentă, **o singură coloană** spune dacă linia are probleme. Semnul **roșu** înseamnă că **creditul bugetar din FOREXE** (anul curent) nu este egal cu **bugetul clasificației în K-BOT**;
semnul **portocaliu** înseamnă că **rezervările, recepțiile sau plățile** din FOREXE nu sunt aceleași cu cele din K-BOT. Dacă o linie are **mai multe probleme**, semnul e cel roșu, iar **toate problemele sunt în tooltip**:
ține cursorul pe semn și citești cele două sume și diferența pentru fiecare.

Același semn apare și **pe rândul grupului**, înaintea titlului: este cel mai greu dintre semnele liniilor lui, iar tooltipul lui înșiră (cel mult șase) liniile cu diferențe.

Bugetul din K-BOT este **ultima variantă de buget** a clasificației plus **rectificările** ei, la data de azi — exact ce arată formularul clasificației
([Clasificații bugetare](topic:contabil.nomenclatoare.clasificatii)). Dacă clasificația nu are niciun buget valabil azi în K-BOT, semnul apare tot, iar tooltipul spune asta. Se repară în
«Clasificații bugetare» (adăugând varianta de buget sau rectificarea lipsă), nu aici.

## Meniul unui angajament
<!-- slice: 0097-14, 0097-15, 0000-208 -->
Butonul cu **trei linii orizontale** **stă doar pe rândul grupului**, în dreapta, și deschide un meniu cu două rânduri:

- **Actualizează** — un angajament se actualizează **întreg**, nu un singur indicator. Rândul e activ **doar când angajamentul are diferențe la rezervări, recepții sau plăți**. Descarcă din nou din FOREXE **tot angajamentul** — același lucru ca iconița din dreapta nodului lui din listă — și apoi liniile lui se compară iar. Descărcarea intră în coada robotului și pune aceleași întrebări ca la lista de angajamente (de exemplu ce recepții se citesc), iar rezultatul, ca peste tot, apare în consolă.
- **Selectează în K-BOT** — aduce în față fereastra principală K-BOT (o deschide dacă nu era pe ecran; din fereastra «Sumar Angajamente», aceasta se închide întâi) și selectează angajamentul în arborele din stânga, ca un clic pe rândul lui.

- Dacă după sincronizare semnul rămâne, FOREXE are încă alte cifre decât ce s-a putut aduce: caută diferența în vederile
  «Rezervări», «Recepții» și «Plăți» ale angajamentului.
- Un angajament **care nu există deloc în K-BOT** are semnul portocaliu, dar rândul **Actualizează** din meniu rămâne stins (gri): întâi descarcă
  angajamentele noi din lista angajamentelor — [Lista angajamentelor](topic:contabil.liste).

## Sortare și filtrare
<!-- slice: 0097-14, 0097-15, 0000-208 -->
Ca în orice tabel din K-BOT: pâlnia din capul coloanei sortează și filtrează. Filtrând coloana **Status**, vezi doar liniile cu probleme — [Arborii și tabelele](topic:contabil.liste).
