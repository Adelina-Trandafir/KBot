---
id: efactura-trimite-la-vercon
title: Trimite facturile primite la Vercon
part: contabil
keywords: vercon trimite trimitere factura facturi primite efactura cumparare nir administrator cont propus gestiune linii retrage schimba conturile furnizor luna
starts: AvacontMain
host-key: efactura-vercon
---
<!-- slice: 00EF-48, 0000-118 -->

## Fila VERCON
<!-- slice: 00EF-48, 0000-118, 0123-01, 0000-119 -->
anchor: ribbon-tab.vercon
wait: signal:ribbon-tab:vercon
Facturile primite de la furnizori ajung la <b>Vercon</b> prin pagina «Trimite la Vercon»: tu alegi ce se trimite, iar Administratorul le preia apoi într-un NIR.<br><br>Apasă fila <b>VERCON</b> din panglica de sus.

## Butonul «Trimite la Vercon»
<!-- slice: 00EF-48, 0000-118 -->
anchor: ribbon.efactura_vercon
wait: signal:ribbon:efactura_vercon
Apasă <b>Trimite la Vercon</b>. Se deschide o pagină care rămâne deschisă până o închizi.<BR>
<mark>Doar un utilizator cu rolul «Contabil» poate trimite facturi.</mark>

## Arborele facturilor
<!-- slice: 00EF-48, 0000-118, 03EF-16 -->
target: EFacturaTree.tree
În stânga este <b>același arbore ca în «Facturi primite»</b>. La deschidere arată facturile din anul ales <b>fără operații în AVACONT</b>, grupate după furnizor. După număr, o factură care a mai fost trimisă are un cuvânt: <b>Trimisă în VERCON</b>, <b>Înregistrată în VERCON</b> sau <b>returnată</b>; cu mouse-ul deasupra vezi starea întreagă. Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Filtre și grupare
<!-- slice: 00EF-48, 0000-118, 03EF-16 -->
target: EFacturaTree.tree
optional: yes
why: Poți trimite și fără să schimbi filtrul sau gruparea.
Butonul din <b>dreapta antetului arborelui</b> alege ce facturi vezi (de exemplu <b>«Afișare facturi netrimise în VERCON»</b>) și gruparea după lună sau după furnizor. Bifele rămân la facturile care se mai văd. Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Bifează facturile
<!-- slice: 00EF-48, 0000-118, 00EF-49, 0000-122, 03EF-16 -->
target: EFacturaTree.tree
Bifează <b>facturile de trimis</b>, ale <b>unui singur furnizor</b> odată. Bifa unui <b>furnizor</b> le bifează pe toate facturile lui, iar în dreapta apare câte un grup pentru fiecare factură.<BR>
<mark>Dacă bifezi o factură a altui furnizor, bifele primului se scot. O factură deja trimisă rămâne bifată și nu se mai poate debifa; cea înregistrată în VERCON (preluată într-un NIR) rămâne bifată în gri. La un furnizor cu multe facturi, citirea durează puțin.</mark> Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥) după ce ai bifat.

## Liniile facturilor
<!-- slice: 00EF-48, 0000-118, 03EF-15, 0000-213 -->
target: VerconTrimitereView.gridLinii
În dreapta vezi <b>liniile facturilor bifate</b>, grupate pe factură. Se trimit <b>toate</b> liniile fiecărei facturi; nu bifezi linii. Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Contul din Vercon
<!-- slice: 00EF-48, 0000-118, 00EF-49, 0000-122, 00EF-56, 0000-149, 03EF-15, 0000-213 -->
target: VerconTrimitereView.gridLinii
Pe fiecare linie poți alege, dacă vrei, <b>contul din Vercon</b>: lista arată conturile grupate pe gestiune, din toate gestiunile; un clic pe numele unei gestiuni o strânge sau o desface, iar dacă tastezi o parte din nume rămân doar rândurile potrivite. Contul ales pe <b>rândul unei facturi</b> (bara ei) se scrie pe toate liniile ei; lista <b>«Cont pentru toate liniile»</b>, de lângă notă, îl scrie pe <b>toate liniile din tabel</b>.<BR>
<mark>Contul este doar o propunere: Administratorul îl găsește ales când preia factura și îl poate schimba. «(fără cont)» lasă alegerea lui. «NU SE TRIMITE» scoate linia din ce ajunge la Vercon: Administratorul nu o vede nicăieri.</mark> Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Nota pentru Administrator
<!-- slice: 00EF-48, 0000-118, 00EF-49, 0000-122, 03EF-15, 0000-213 -->
target: VerconTrimitereView.txtNota
optional: yes
why: Nota e opțională; o scrii doar dacă ai ceva de spus Administratorului.
Aici poți scrie o <b>notă scurtă</b> pe care Administratorul o vede când preia factura. Se salvează o singură dată, la trimitere. Apasă «Înainte» (săgeata verde cu bară, jos în dreapta, ⇥).

## Trimite
<!-- slice: 00EF-48, 0000-118, 00EF-59, 0000-150, 00EF-60, 0000-154, 03EF-15, 0000-213 -->
target: VerconTrimitereView.btnTrimite
wait: click
guard: yes
Apasă <b>«Trimite la Vercon»</b>. Facturile bifate pleacă cu toate liniile și conturile alese și dispar din dreapta; în arbore primesc cuvântul «Trimisă în VERCON» și rămân bifate. Arborele se reîncarcă, dar rămâne deschis acolo unde erai: aceleași luni și aceiași furnizori deschiși, același rând ales, aceeași poziție pe ecran.<BR>
<mark>Nimic nu pleacă până la acest buton. Ca să nu trimiți din greșeală, tutorialul se oprește aici: apasă butonul tu, după ce ai ieșit din tutorial.</mark>

## Retragere sau schimbare
<!-- slice: 00EF-48, 0000-118, 00EF-59, 0000-150, 00EF-68, 0000-183 -->
O factură trimisă rămâne bifată în arbore și nu mai poate fi debifată sau trimisă din nou. Dacă dai <b>clic pe ea</b>, vezi în dreapta liniile ei, doar de citit, cu contul cu care au plecat; butonul «Trimite la Vercon» rămâne stins. Cât timp Administratorul nu a preluat-o, apare <b>«Retrage de la Vercon»</b>: după retragere factura se bifează singură și o poți trimite în altă parte (alt cont, altă gestiune). O factură preluată în NIR se poate doar vedea, nu se mai retrage. O factură returnată de Administrator se trimite din nou. Dacă un NIR făcut din ea este anulat în Vercon, factura așteaptă iarăși Administratorul.

## În Vercon
<!-- slice: 00EF-48, 0000-118 -->
Administratorul deschide în Vercon «Adăugare NIR» și apasă <b>«NIR din e-Factura…»</b>: vede facturile trimise de tine, alege una și ciorna NIR se completează cu furnizorul, numărul, data, valoarea și conturile propuse. El alege produsul fiecărei linii sau poate returna factura, cu un motiv pe care îl vezi în arbore.
