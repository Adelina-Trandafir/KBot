---
id: tur-notecab
title: Vederea «Note corecție»
part: contabil
topic: contabil.notecab
---
## Notele angajamentului
<!-- slice: 0088, 0097, 0000-20, 0000-30 -->
target: NoteCabView.tree
goto: view:notecab
Notele de corecție CAB care privesc angajamentul selectat. Vederea apare doar pe un angajament pentru care s-a făcut cel puțin o notă; altfel butonul ei nu se vede. Dacă acum nu e deschisă, alege în listă un angajament cu note și pornește turul din nou.

## Arbore › Lupa
<!-- slice: 0027, 0000-23 -->
target: NoteCabView.tree
part: header.search
Caută o notă. Esc golește căutarea și închide banda.

## Arbore › Strânge arborele
<!-- slice: 0027-02, 0000-23 -->
target: NoteCabView.tree
part: footer.collapse
Îngustează arborele la o fâșie, ca pagina din dreapta să aibă tot locul; încă un clic îl desface.

## Rândurile și documentul
<!-- slice: 0088, 0000-20 -->
target: NoteCabView.pnlPages
Nota aleasă se vede pe trei pagini. Urmează fiecare.

## Pagini › Vizualizare
<!-- slice: 0088, 0000-23, CAB0-02, 0000-220 -->
target: NoteCabView.navSub
part: item:vizualizare
Rândurile notei alese. Deasupra lor, «Generează XML» salvează XML-ul notei, pentru butonul «IMPORT XML» din formular.

## Pagini › Document
<!-- slice: 0088, 0000-23 -->
target: NoteCabView.navSub
part: item:document
Documentul notei: se generează cât timp nu e semnat și se descarcă după ce e semnat.

## Pagini › Recipisă
<!-- slice: 0088, 0000-23 -->
target: NoteCabView.navSub
part: item:recipisa
Recipisa primită din FOREXE pentru încărcarea notei. O notă fără recipisă arată butonul «Validează documentul».

## Unde faci o notă nouă
<!-- slice: 0084, 0088, 0000-20, 0000-30, 0000-31 -->
target: KbotForm.btnMeniu
reveal: menu
O notă nouă se face din MENIU › (!) Operațiuni necorelate. Meniul se deschide cu un clic pe buton; în tur îl vezi deschis. Intrarea apare doar când există operațiuni necorelate; atunci și butonul MENIU poartă semnul (!), iar fără ele intrarea lipsește.
