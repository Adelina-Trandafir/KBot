---
id: tur-ord
title: Ordonanțările
part: contabil
topic: contabil.vederi.ord
---
## Plățile neordonanțate
<!-- slice: 0049-01, 0000-23, 0000-30 -->
target: PlatiView.tree
part: node.icon
goto: view:plati
O ordonanțare se face din plăți. În vederea Plăți, semnul + apare pe zilele (și lunile) cu plăți neordonanțate; fără plăți neordonanțate nu se vede. Pe o zi face o ordonanțare din plățile ei și o deschide în editor; pe o lună face câte una pentru fiecare zi și le salvează direct.

## Arborele ordonanțărilor
<!-- slice: 0033, 0097 -->
target: OrdView.tree
goto: view:ord
Ordonanțările angajamentului, pe luni, sub rădăcina «Toate ordonanțările», cu data și totalul fiecăreia. Dacă vederea nu se deschide, angajamentul ales nu are încă ordonanțări: alege unul care are.

## Arbore › Lupa
<!-- slice: 0027, 0000-23 -->
target: OrdView.tree
part: header.search
Caută o ordonanțare. Esc golește căutarea și închide banda.

## Arbore › Adaugă
<!-- slice: 0049, 0000-23 -->
target: OrdView.tree
part: footer.right
Face același lucru ca «Adaugă ordonanțare…» din meniul de clic dreapta: o ordonanțare nouă, din plățile unei zile.

## Arbore › Strânge arborele
<!-- slice: 0027-02, 0000-23 -->
target: OrdView.tree
part: footer.collapse
Îngustează arborele la o fâșie, ca documentul din dreapta să aibă tot locul; încă un clic îl desface.

## Clic dreapta pe arbore
<!-- slice: 0049, 0049-01, 0097, 0107 -->
target: OrdView.tree
Dă întâi clic stânga pe rând; clicul dreapta merge doar pe rândul ales. Meniul are: Adaugă ordonanțare (întreabă ziua plăților), Modifică ordonanțarea, Șterge ordonanțarea (plățile ei redevin neordonanțate) și Generare în lot (câte una pentru fiecare zi cu plăți neordonanțate; se oprește la prima eroare). Pe o lună sau pe rădăcina «Toate ordonanțările» poți șterge toate ordonanțările de sub ea, dacă niciuna nu e semnată. Pe o ordonanțare semnată nu apare niciun meniu: nu se mai modifică și nu se mai șterge.

## Lista de tipărire
<!-- slice: 0099, 0101 -->
target: OrdView.printList
goto: view:ord
Pe o lună sau pe rădăcina «Toate ordonanțările», pagina Documente arată lista ordonanțărilor de sub rândul ales: semnăturile, data semnării, dacă a fost listat și de câte ori a fost tipărit. Lista nu se vede cât ai o ordonanțare aleasă în arbore: dă clic pe o lună sau pe rădăcină, apoi pe pagina Documente.

## Lista › Bifele
<!-- slice: 0099 -->
target: PrintListPage.grila
part: header
Bifezi rândurile cu care lucrezi. Iconița din capul primei coloane deschide meniul «Selectează / deselectează toate» și «Selectează / deselectează doar cele nelistate». Dacă bifezi «Listat» la un document cu 0 tipăriri, K-BOT întreabă dacă îl marchezi ca listat.

## Lista › Generează și imprimă
<!-- slice: 0099 -->
target: PrintListPage.btnImprima
Trimite la imprimantă documentele bifate, fără să le deschidă. Alegi imprimanta o singură dată. Fiecare document trimis se numără ca tipărit.

## Lista › Salvează local
<!-- slice: 0099 -->
target: PrintListPage.btnSalveaza
Salvează documentele bifate într-un dosar ales de tine. Nu le numără ca tipărite.

## Paginile ordonanțării
<!-- slice: 0033, 0041, 0000-14, 0101 -->
target: OrdView.navSub
Ordonanțarea aleasă se vede pe două pagini; bara lor rămâne și pe o lună sau pe «Toate ordonanțările». Urmează fiecare.

## Pagini › Vizualizare
<!-- slice: 0033, 0000-23, 0101 -->
target: OrdView.navSub
part: item:vizualizare
Rândurile ordonanțării și, pe fiecare beneficiar, codul fiscal, contul IBAN și documentele justificative. Pe o lună sau pe «Toate ordonanțările» arată rândurile tuturor ordonanțărilor de sub ea.

## Pagini › Document
<!-- slice: 0041, 0000-14, 0000-23, 0101 -->
target: OrdView.navSub
part: item:document
PDF-ul ordonanțării; dacă lipsește, butonul Generează îl face din datele salvate. Un document semnat nu se mai generează din nou. Pe o lună sau pe «Toate ordonanțările» pagina se numește Documente și arată lista de tipărire.

## Semnarea
<!-- slice: 0078, 0000-10, MB01-16, 0000-237 -->
target: OrdView.pnlPages
Pe pagina Document semnezi în Adobe, pe rând: Validare formular, semnătura 1 (compartimentul de specialitate); apoi din nou Validare formular, semnătura 2 (persoana cu acces la sistemul de control al angajamentelor); apoi semnătura 3 (control financiar preventiv propriu); la sfârșit semnătura 5 (ordonatorul). Documentul e complet cu semnăturile 1, 2, 3 și 5.
