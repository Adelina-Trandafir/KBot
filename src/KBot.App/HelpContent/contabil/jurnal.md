---
id: contabil.jurnal
title: Jurnal activitate
part: contabil
order: 85
parent: contabil
screens: JurnalPage, SetariJurnalView, LogViewerForm, LogClearDialog
keywords: jurnal, jurnale, log, jurnal activitate, erori, mesaje, ce mi-a spus k-bot, goleste jurnale, sterge jurnale, exporta jurnal, copiaza, detaliu, separator
open: menu:jurnal
---
<!-- slice: 0118, 0089-03, 0089-04, 0089-05, 0000-253 -->
**Jurnal activitate** arată ce a scris K-BOT în jurnalele lui: erorile, mesajele pe care ți le-a arătat și ce a
făcut. Se deschide din ribbon, **Configurări › Configurare › «Jurnal activitate»**, ca **fereastră** deasupra ferestrei principale (cu bara ei de titlu, buton de maximizare și margini de tras)
și este disponibil tuturor utilizatorilor.

<!-- capture: jurnal-activitate | caption: Macheta «Jurnal activitate», cu ziua de azi desfăcută și detaliul sub separator | goto: menu:jurnal | prepare: Alegeți jurnalul de erori, lăsați zilele strânse și selectați un rând din ziua de azi, ca mesajul lui să apară dedesubt. | redo: 2026-12-14 18:00 | why: RBB0-01: butoanele de adaugare / modificare / salvare / renuntare si import / export stau in ribbon in grupurile «EDITARE» si «Import / Export»; 0089-04: butoanele din subsol s-au mutat in ribbon -->

## Ce vezi
<!-- slice: 0118, 0072-01, 0089-02, 0089-04, 0000-253, RBB0-01, 0000-268 -->

- Lista **fișierelor de jurnal**: alegi pe care îl citești.
- Sus: **Caută:** (textul se caută pe măsură ce scrii), intervalul **De la:** / **Până la:**, nivelurile afișate
  (eroare, avertisment, informație) și **«Reîmprospătează»**, care recitește fișierul.
- Tabelul cu intrările, **cele mai noi sus**, grupate pe zile. În stânga fiecărui rând e **banda de selectare**: un clic pe ea marchează rândul, tragerea sau **Shift** marchează un interval, **Ctrl** adaugă sau scoate rânduri. **Ctrl+C** copiază rândurile marcate sau, fără rânduri marcate, rândul ales: în clipboard ajung coloanele pe care le vezi **și mesajul întreg** al rândului (cel din panoul de dedesubt, cu urma de stivă). **Ctrl+Shift+C** copiază exact același text, cu numele coloanelor deasupra (se lipește bine în Excel). Când zilele sunt strânse, **ziua de azi rămâne
  desfăcută**: e cea pe care o citești de obicei.
- Sub tabel, **mesajul întreg** al rândului ales. Între tabel și mesaj e un **separator**: îl tragi cu mouse-ul în
  sus sau în jos ca să dai mai mult loc tabelului sau mesajului.
- În **ribbon**, în grupul din dreapta, cât timp fereastra e deschisă (**«Închide»**, tot din ribbon, o închide): **«Deschide dosarul»** (dosarul cu jurnale, în Explorer),
  **«Golește jurnale…»** ([mai jos](#golirea-jurnalelor)) și **«Export»** ([mai jos](#exportul-jurnalului)).

Jurnalele serverului se văd aici doar cu [opțiunile avansate](topic:avansat) pornite —
[Când ceva nu merge: jurnalele](topic:avansat.jurnale).

## Mesajele K-BOT
<!-- slice: fara-felie, 0118 -->

Orice mesaj pe care ți-l arată K-BOT se scrie și în jurnalul de mesaje, așa că îl poți regăsi după ce ai apăsat OK:
**Configurări › Configurare › «Jurnal activitate»**.

## Exportul jurnalului
<!-- slice: 0089-04, 0000-253, RBB0-01, 0000-268 -->

**«Export»**, din ribbon, deschide un meniu sub buton:

- **Tot jurnalul** — toate zilele jurnalului afișat (fișierul ales sau toate fișierele), oricum ai strâns sau desfăcut zilele.
- **Ziua selectată** — doar ziua rândului ales în tabel. Fără un rând ales, K-BOT te roagă să alegi unul.
- Sub separator, trei bife care se **adună**: **Erorile** și **Avertismentele** (bifate la început) și **Restul mesajelor**
  (nebifat la început: informații, depanare, urmărire). Bifele se schimbă fără ca meniul să se închidă, iar alegerea rămâne
  pentru următoarea deschidere. Fără nicio bifă nu se exportă nimic.

După **Tot jurnalul** sau **Ziua selectată** alegi unde se salvează fișierul text. Mesajele ies în aceeași ordine ca în tabel,
cele mai noi primele, exact cum au fost scrise în fișier.

## Golirea jurnalelor
<!-- slice: 0031-04, 0000-07, 0118 -->

**«Golește jurnale…»** deschide lista fișierelor de jurnal de pe calculatorul tău, cu mărimea și numărul de intrări
ale fiecăruia. La deschidere nu e nimic bifat.

1. Bifează fișierele de șters.
2. Apasă **«Șterge»**. K-BOT îți spune exact ce dispare și cât ocupă, și cere confirmarea.

**Ștergerea nu se poate anula.** Un fișier folosit chiar acum de K-BOT nu se poate șterge; unul ținut deschis de alt
program se golește în loc să se șteargă. Jurnalele serverului nu se ating de aici.

> Înainte să golești jurnalele după o problemă, trimite-le întâi cui te ajută.
