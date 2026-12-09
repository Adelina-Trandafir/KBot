---
id: contabil.nomenclatoare.transport-cadre
title: Transport cadre - pontaj și deconturi de navetă
part: contabil
order: 47
parent: contabil.nomenclatoare
screens: NavetaCadreForm, NavetaPresenceForm, NavetaExpenseForm, NavetaTariffForm, NavetaApprovalForm, NavetaPersonForm, NavetaNewMonthForm, NavetaNomenclatoareForm, NavetaTarifeView, NavetaPersoaneView
keywords: naveta, navetă, decont, cadre didactice, profesori, abonament, bilete, autoturism, tren, pontaj, tarif, CJ Prahova, hotărâre CA, închidere lună, persoană nouă, CNP, adaugă lună, nomenclatoare, rute, traseu
---
<!-- slice: SC01-06, SC01-07, 0000-217, 0000-218, AV02-16, 0000-246 -->
Din ribbon, **Introducere date › Transport cadre** se deschide fereastra cu pontajul și deconturile de navetă ale cadrelor didactice, pe subunitatea și anul în care lucrezi. Fereastra se poate **mări** din bara ei de titlu.

Dacă în bara de titlu a aplicației este aleasă varianta **«Toate»**, fereastra se deschide totuși: un avertisment îți cere să alegi o subunitate în bara ei de titlu, iar lista **«Subunitate»** se desface singură. Până alegi, nu apare nicio lună și nicio valoare, iar «Persoană nouă» și «Nomenclatoare» sunt gri; după alegere se citesc lunile subunității (alegerea se face și în fereastra principală) și subunitatea rămâne aceea cât ține fereastra deschisă.

În stânga sunt **lunile adăugate** în anul de lucru, fiecare cu **Abonamente**, **Autoturism** și **Bilete**. În dreapta alegi pagina **«Prezență»** sau **«Deconturi»**. Butoanele **«Adaugă»**, **«Reîncarcă»** și **«Salvează»** sunt deasupra tabelului. Ce modifici ajunge pe server doar la **«Salvează»**.

La capătul din dreapta al fiecărui rând sunt **trei linii**: de acolo alegi **«Fișă»** (deschide rândul) sau **«Șterge»**. Aplicația îți arată numai avertismentele și erorile.

## Adaugă lună
<!-- slice: SC01-07, 0000-218 -->

O lună apare în arbore numai după ce o adaugi. Apasă **«Adaugă lună»** din ribbon, în dreapta: se adaugă luna care urmează după ultima din listă. Dacă anul nu are încă nicio lună, scrii într-o fereastră mică numărul primei luni (1–12). După decembrie butonul nu mai este activ: lunile următoare se adaugă în anul de lucru următor.

## Prezență
<!-- slice: SC01-06, SC01-07, 0000-217, 0000-218 -->

Pentru fiecare persoană completezi **zilele din programul lunii**, **zilele de prezență**, **concediul** și **suspendarea**; celelalte absențe se calculează singure. Persoana o cauți după nume: lista arată și **CNP-ul**, ca să deosebești oamenii cu același nume.

Dacă schimbi pontajul unei persoane care are deja deconturi, aplicația îți arată fiecare decont cu zilele și suma, vechi și noi, și te întreabă dacă recalculezi. La **«Nu»** nu se schimbă nimic.

> Pontajul nu se mai poate schimba dacă persoana are un decont cu operații contabile sau cu ordin de plată.

## Persoană nouă
<!-- slice: SC01-06, 0000-217 -->

Dacă omul lipsește din căutare, închide fișa și apasă **«Persoană nouă»** din ribbon, în dreapta. Completezi **CNP-ul**, **numele** și, dacă vrei, **adresa**. Un CNP greșit sau deja existent nu este primit.

## Deconturi
<!-- slice: SC01-06, 0000-217 -->

În fișa decontului alegi persoana (trebuie să aibă pontaj), **tipul de decont**, ruta, documentul și valoarea lui, zilele de navetă și zilele de bază.

- **Abonament** (auto/naval sau tren): alegi dacă este **«Lunar»** sau **«Săptămânal»**. La un abonament săptămânal scrii zilele pe care le acoperă.
- **Autoturism propriu**: baza este un abonament pentru aceeași rută, iar bonurile de carburant trebuie să acopere suma. Dacă iei din catalog un abonament **săptămânal**, suma se calculează după zilele lui (5, 6 sau 7).
- **Bilete zilnice**: alegi excepția care le permite.

> Un om poate avea într-o lună **un singur** abonament lunar sau decont cu autoturismul. Al doilea nu este primit, nici în altă subunitate. Abonamentele săptămânale pot fi mai multe.

**Sursa tarifului** poate fi **«Introducere manuală»** sau **«Catalog CJ Prahova»**: alegi traseul, cele două stații și produsul, apoi **«Citește tariful»** și **«Folosește tariful»**.

În subsolul tabelului vezi **totalul** sumelor afișate.

> Un decont cu operații contabile, cu ordin de plată sau legat de un extras nu se mai modifică și nu se mai șterge. Îl poți doar deschide.

## Nomenclatoare
<!-- slice: SC01-07, 0000-218 -->

Butonul **«Nomenclatoare»** din ribbon, în dreapta, deschide o fereastră în care doar consulți.

- **«Rute și tarife»**: în stânga alegi anul și luna publicației, sus alegi traseul, iar jos vezi fiecare pereche de stații cu prețul pe bilet și pe abonamente. O căsuță goală înseamnă că publicația nu are preț acolo.
- **«Persoane»**: oamenii din nomenclator, cu CNP și adresă. Cauți din antetul coloanei.

## Închiderea lunii
<!-- slice: SC01-06, 0000-217 -->

Pe lună, în arbore, apare butonul de meniu: **«Reîncarcă luna»** și **«Închide luna»**. La închidere scrii **hotărârea consiliului de administrație** (număr și dată). Luna închisă apare cu «închisă» (ții mouse-ul pe ea ca să vezi hotărârea) și se poate doar consulta: fișele se deschid pentru citire, iar «Șterge» nu mai apare.
