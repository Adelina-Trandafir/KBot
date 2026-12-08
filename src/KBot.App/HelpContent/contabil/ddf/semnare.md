---
id: contabil.ddf.semnare
title: Semnarea documentului
part: contabil
order: 50
parent: contabil.ddf
keywords: semnare, semnatura, semnatura electronica, certificat digital, token, adobe, pdf, sectiunea a, sectiunea b, validez
open: view:ddf
---
<!-- slice: 0078, 0124-08 -->
Documentul se semnează în K-BOT, pe pagina **Document PDF** a vederii «Fundamentare». Pagina
arată documentul în Adobe, chiar în fereastra K-BOT.

<!-- capture: ddf-semnare | caption: Pagina «Document PDF», gata de semnare | goto: view:ddf | prepare: Alegeți o revizie în starea «Ciornă» și deschideți pagina «Document PDF». | redo: 2026-10-17 20:00 | why: 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor; 0114-05: arborii nu mai au iconita de descarcare a extraselor (cea cu cardul din lista angajamentelor a plecat; descarcarea e butonul din ribbon) -->

## PDF-ul intermediar — semnătura A
<!-- slice: 0078, 0081-02, 0097 -->

1. În document apeși **«Validez antet și secțiunea A»**.
2. Semnezi în câmpul **Semnătura A** cu certificatul tău.
3. K-BOT salvează documentul semnat pe server. Revizia trece în **«Semnat A — gata de trimis»**.

După semnătură revizia **nu se mai modifică** și nu se mai șterge: urmează trimiterea în FOREXE.
Verifică deci valorile **înainte** să semnezi.

## Documente noi, create în K-BOT: cine semnează A
<!-- slice: 0124-04, 0124-05, 0124-06, 0124-08, 0114-32 -->

La un document de fundamentare **nou**, creat în K-BOT, **cine semnează A** depinde de **compartimentul** documentului: fiecare compartiment
are un rol, stabilit în [Setări › Unitate › Semnare DDF](topic:contabil.setari). Documentul se face **doar cu Secțiunea A** (fără nimic din B) de cel care îl semnează.

- **Contabilul poate genera oricând** documentul, indiferent de compartiment, și îl semnează pe A.
- Dacă rolul compartimentului e **al tău**, documentul se generează și se semnează ca până acum.
- Dacă e **al altcuiva** (de exemplu al secretarului) și nu ești contabil, K-BOT îți spune că documentul a fost trimis spre semnare acelui rol și nu
  generează nimic. Cel cu rolul respectiv îl găsește în lista **«Documente de semnat»** (butonul din panglică; îl anunță și mesajul de
  lângă ceas), îl generează la el, pe calculatorul lui, și îl semnează.
- Dacă **compartimentul nu are un rol**, K-BOT nu salvează revizia și îți spune ce compartiment trebuie completat în Setări.
- Un **împuternicit FOREXE** vede și documentele adresate contabilului.
- Pe unitățile unde tabela de roluri nu e pregătită, documentul se face ca înainte.

După semnătura A, trimiterea în FOREXE se face **ca până acum**, din K-BOT. Opțiunea de a semna **B** apare abia după ce rezervarea există în K-BOT, adusă înapoi din FOREXE.

Rolurile **Secretar** și **Administrator** nu pot vedea alte documente de fundamentare decât pe cele care le sunt adresate:
vezi [Secretar și administrator](topic:contabil.ddf.secretar).

## După trimitere — semnătura B
<!-- slice: 0078-04, 0078-06, 0081-05, 0000-14 -->

După trimiterea în FOREXE, K-BOT **nu face alt document**: pune **Secțiunea B** (codul angajamentului
și indicatorii din FOREXE) și **capturile** în documentul **deja semnat pe A**. Semnătura A rămâne
neatinsă, iar K-BOT îți spune câte rânduri și capturi a pus.

1. Deschide revizia, pe pagina **Document PDF**.
2. Apasă **«Validez secțiunea B»** și semnează în câmpul **Semnătura B**.
3. La semnare documentul se salvează pe server; revizia trece în **«Semnat A și B — la director»**.
   Fără semnătură nu se salvează nimic.

Dacă Secțiunea B nu are încă, pe server, codurile din FOREXE, K-BOT arată documentul semnat pe A și
îți spune că B se completează după ce trimiterea le-a salvat.

> **Un document semnat nu se mai generează niciodată din nou** — nici ordonanțarea, nici documentul
> de fundamentare. Rămâne așa cum a fost semnat; ce mai trebuie adăugat se pune în el.

## Dacă ceva nu merge
<!-- slice: 0078, 0079, 0124-09, ADB0-01, ADB0-04, ADB0-05 -->

- După ce apeși «Salvare», **documentul din fereastră nu mai primește clicuri și taste**, ca să nu fie salvat a doua oară.
  Ca să lucrezi din nou în el (derulare, tipărire, altă semnătură), **redeschide-l din arbore**. K-BOT îți spune asta
  în mesajul de după semnare și apoi la fiecare clic pe documentul semnat.
- La semnare apare fereastra tokenului, în care scrii PIN-ul. K-BOT o aduce în față. Dacă nu o vezi,
  caută-o în bara de activități: documentul așteaptă PIN-ul și nu se salvează până nu îl scrii.
- Documentul semnat se păstrează pe calculator până ajunge pe server. Dacă încărcarea nu reușește,
  K-BOT o reîncearcă la următoarea pornire și îți spune ce a rămas neîncărcat.
- Dacă pe server există între timp **altă** versiune semnată, copia de pe calculator **nu** o
  înlocuiește; se arată versiunea de pe server.
- «Semnătura NU a fost aplicată» înseamnă că salvarea a fost oprită. Semnează din nou.
