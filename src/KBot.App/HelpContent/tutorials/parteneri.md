---
id: parteneri
title: Adaugă sau editează parteneri
part: contabil
keywords: parteneri partener adaug adaugare editez editare cod fiscal cui anaf denumire iban solduri initiale coduri angajament ascuns nomenclatoare ribbon configurari
starts: AvacontMain
host-key: parteneri
---
<!-- slice: 000T-10, 000T-14 -->

## Fila «Configurări»
<!-- slice: 000T-14 -->
anchor: ribbon-tab.configurari
wait: signal:ribbon-tab:configurari
optional: yes
why: Dacă fereastra «Adăugare / editare parteneri» e deja deschisă, nu mai ai nevoie de pașii de deschidere.
În panglica de sus apasă fila <b>Configurări</b>.

## Butonul «Parteneri»
<!-- slice: 000T-14 -->
anchor: ribbon.parteneri
wait: opens:ParteneriForm
optional: yes
why: Dacă fereastra «Adăugare / editare parteneri» e deja deschisă, nu mai ai nevoie de pașii de deschidere.
Apasă <b>«Parteneri»</b>, în grupul <b>«Date»</b>. Se deschide fereastra partenerilor, peste fereastra principală; butoanele ei stau în <b>dreapta panglicii</b>.

## Lista partenerilor
<!-- slice: 000T-10, 000T-13 -->
target: ParteneriForm.tree
Aici sunt <b>partenerii unității</b>. Alegi unul ca să-i vezi datele în dreapta și ca să-l editezi. Cu <b>lupa</b> din capul listei cauți după cod, denumire sau cod fiscal. Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Ce arată lista
<!-- slice: 000T-14, AV19-01, 0000-202 -->
target: ParteneriForm.tree
part: header.right
optional: yes
why: Alegerile sunt doar filtre ale listei; nu schimbă nimic în date.
Lista arată partenerii care apar pe un document (DDF sau ORD). <b>Iconița din dreapta capului</b> adaugă în listă și partenerii <b>fără activitate</b>, cei <b>cu sold inițial</b>, cei <b>cu angajamente</b>, <b>partenerii interni</b> sau <b>beneficiarii de burse</b>. Apoi apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Adăugare
<!-- slice: 000T-10, 000T-14 -->
anchor: ribbon.parteneri_adauga
wait: signal:ribbon:parteneri_adauga
dim: ring
Pentru un partener nou apasă <b>«Adăugare»</b>, în dreapta panglicii. Câmpurile se golesc, iar la «Cod partener» se propune următorul cod numeric liber.

## Cod fiscal
<!-- slice: 000T-10 -->
target: ParteneriForm.txtCodFiscal
wait: changed
Scrie <b>codul fiscal</b> al partenerului, apoi apasă Enter sau treci în alt câmp.<BR>
<mark>La ieșirea din câmp (sau Enter) K-BOT caută codul fiscal la ANAF și completează singur denumirea și adresa. Un cod fiscal poate avea un singur partener.</mark>

## Denumirea
<!-- slice: 000T-10, 000T-13 -->
target: ParteneriForm.txtDenumire
optional: yes
why: Denumirea se completează de la ANAF; o verifici sau o corectezi doar dacă e nevoie.
Verifică <b>denumirea</b> adusă de la ANAF. Dacă codul fiscal nu a fost găsit, scrie-o tu. Apoi apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Conturile partenerului
<!-- slice: 000T-10, 000T-13, AV19-01, 0000-202 -->
target: ParteneriForm.gridConturi
optional: yes
why: Conturile nu sunt obligatorii.
Scrie, dacă le ai, <b>conturile IBAN</b> ale partenerului, câte unul pe rând, în ultimul rând gol; <b>banca</b> se completează singură. Bifează <b>«Implicit»</b> pe contul propus pe documente. Câmpurile marcate cu * sunt obligatorii. Apoi apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Codurile de angajament
<!-- slice: 000T-10, 000T-13, 0121-03, 000T-14, AV19-05, 0000-204 -->
target: ParteneriForm.navDetalii
part: item:coduri
optional: yes
why: Codurile de angajament le adaugi doar dacă partenerul are anumite angajamente.
Din lista de sub câmpuri alege <b>«Coduri angajament»</b>. Aici legi <b>furnizorul</b> partenerului de coduri de angajament, fiecare cu contul lui, ales din conturile de mai sus. Clic în tabel și apasă tasta <b>Insert</b>: apare un rând, pe care îl completezi direct în tabel; <b>«✕»</b> îl scoate.<BR>
<mark>Același cod de angajament cu același cod de indicator nu poate apărea de două ori.</mark> Clasificația se arată doar pentru citire. Apoi apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Soldurile inițiale
<!-- slice: 000T-14, AV19-05, AV19-07, 0000-204 -->
target: ParteneriForm.navDetalii
part: item:solduri
optional: yes
why: Soldurile le completezi doar dacă partenerul are sold sau rulaje de preluat în anul de lucru.
Din aceeași listă alege <b>«Solduri inițiale»</b>: soldurile partenerului, pe conturi, pentru anul de lucru. Alege un <b>cont</b> în ultimul rând, cel gol, apoi scrie sumele (pot fi și negative); <b>«✕»</b> scoate un rând. Apoi apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Beneficiarii plății
<!-- slice: AV19-05, 0000-204 -->
target: ParteneriForm.navDetalii
part: item:beneficiari
optional: yes
why: Beneficiarii se trec doar când facturile unui furnizor se plătesc altor furnizori (de exemplu o poprire).
Din aceeași listă alege <b>«Beneficiari»</b>: furnizorii care primesc plata facturilor furnizorului partenerului. Alege furnizorul în ultimul rând, cel gol. Apoi apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Partener ascuns
<!-- slice: 000T-10, 000T-13 -->
target: ParteneriForm.chkAscuns
optional: yes
why: Un partener se ascunde doar când nu mai trebuie să apară în liste.
Bifa <b>«Partener ascuns»</b> scoate partenerul din liste. E singura cale de a scăpa de un partener deja folosit pe documente, fiindcă acela nu se poate șterge. Apoi apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Salvare
<!-- slice: 000T-10, 000T-14 -->
anchor: ribbon.parteneri_salveaza
wait: signal:ribbon:parteneri_salveaza
dim: ring
Apasă <b>«Salvare»</b>, în dreapta panglicii. Se scriu în baza de date partenerul, conturile lui, codurile de angajament și soldurile.<BR>
<mark>Dacă lipsește ceva, un mesaj îți spune ce; completează și apasă din nou «Salvare». «Renunță» anulează modificările nesalvate ale partenerului.</mark>

## Editarea unui partener
<!-- slice: 000T-10 -->
target: ParteneriForm.tree
wait: select
optional: yes
why: Treci peste acest pas dacă nu ai de editat un partener existent.
Pentru <b>editare</b>, alege un partener din listă: datele lui apar în dreapta.

## Modifică și salvează
<!-- slice: 000T-10, 000T-14 -->
anchor: ribbon.parteneri_salveaza
dim: ring
Schimbă câmpurile dorite (codul fiscal se caută din nou la ANAF când îl modifici) și apasă <b>«Salvare»</b> numai dacă vrei să păstrezi modificările. Fereastra se închide cu <b>«Închide»</b> din panglică.<BR>
<mark>«Ștergere» șterge partenerul ales, dar un partener folosit pe documente nu se poate șterge, doar ascunde.</mark>
