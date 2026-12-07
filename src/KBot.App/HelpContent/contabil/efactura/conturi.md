---
id: contabil.efactura.conturi
title: Conturile unității emitente
part: contabil
order: 77
parent: contabil.efactura
screens: ConturiForm
keywords: conturi, conturile unitatii, cont emitent, iban, banca, cont bancar, cont nou, date unitate, unitate emitenta
---
<!-- slice: 00EF-12, 00EF-13, 0000-56, 0000-58, 0119, 0114-31, 0114-32 -->
Secțiunea **«Conturi unitate»** ține lista conturilor bancare (IBAN) ale **unității care emite facturile**. Sunt conturile tale, nu ale partenerilor cărora le plătești. O găsești în **Setări › Unitate**, fila **Date unitate**, **sub** datele unității (vezi [E-Factura: facturile emise](topic:contabil.efactura)), fără să ai nevoie de macheta facturilor. Dacă macheta facturilor e deschisă, lista ei de conturi se actualizează singură. Pe o factură, contul se alege în vederea **Generale**.

<!-- capture: conturi-unitate | caption: Secțiunea «Conturi unitate» din Setări › Unitate | redo: 2026-12-05 18:00 | why: 0114-32: tabelul de conturi e sub datele unității, fără butoanele «Cont nou», «Salvează» și fără «✕», cu «+» în subsolul tabelului; înainte, 0114-31: conturile unității sunt pe pagina «Unitate» a Setărilor, nu într-o fereastră a ribbonului | prepare: Din Setări › Unitate, pe o unitate care are deja două-trei conturi salvate. -->

## Ce vezi
<!-- slice: 00EF-12, 0000-56 -->

Un tabel cu câte un cont pe rând:

- **Cont (IBAN)** — se scrie direct în tabel;
- **Banca (dedusă din cont)** — o completează K-BOT, nu o scrii tu: banca se află din codul băncii din IBAN și apare după ce salvezi. Dacă codul nu e în lista băncilor, rândul spune «— banca nu este în listă —»; contul se salvează oricum.

## Cum lucrezi
<!-- slice: 00EF-12, 0000-56, 0114-32 -->

1. **«+»** din subsolul tabelului adaugă un rând gol la sfârșit; scrie IBAN-ul. Spațiile și literele mici nu contează: K-BOT le aduce la forma corectă. Un rând nou pe care nu-l vrei îl scoți apăsând Esc de două ori pe el.
2. Un cont **se poate modifica, dar nu se șterge** și nu se poate lăsa gol: scrii alt IBAN în locul lui. Facturile deja emise nu se schimbă: fiecare își păstrează contul scris pe ea.
3. **«Salvează»**, din ribbon (în dreapta, cât timp pagina **Unitate** e pe ecran), verifică conturile schimbate și le scrie, odată cu datele unității dacă și ele s-au schimbat. Până atunci nimic nu se schimbă pe server.
4. Când închizi fereastra Setărilor (**«Închide»** din ribbon sau Esc), dacă ai conturi nesalvate K-BOT întreabă dacă le închizi fără salvare.

## Ce refuză K-BOT
<!-- slice: 00EF-12, 0000-56, 0114-32 -->

- **Un rând fără cont** — scrie IBAN-ul sau apasă Esc de două ori pe rând, ca să renunți la el;
- **Un IBAN greșit** (cifrele de control nu se potrivesc, de obicei o cifră greșită) — mesajul arată rândul și contul;
- **Același cont de două ori**;
- **Mai mult de 50 de conturi**.

Dacă apare mesajul că **tabelele E-Factura ale unității lipsesc**, unitatea nu are încă pregătit locul pentru conturi: anunță administratorul K-BOT.
