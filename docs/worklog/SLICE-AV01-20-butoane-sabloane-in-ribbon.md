# SLICE-AV01-20 — Butoanele ferestrei «Sabloane» in ribbon (27.11.2026)

## Ce s-a schimbat si de ce
Cererea operatorului, peste [0113-02](SLICE-0113-fereastra-principala-machete-pagini.md#slice-0113-02): adaugarea cand e ales un nod, modificarea cand
e ales un leaf, salvarea cand e nevoie, cu «Renunta» langa ea. Hotarat: butonul «Salveaza» de jos se scoate; «Renunta» anuleaza tot ce nu e salvat.

- Patru butoane in grupul vederii al ribbonului (`sabloane_adauga`, `sabloane_modifica`, `sabloane_salveaza`, `sabloane_renunta`).
- `ISablonRibbonPage` (mosteneste `ISablonPagina`, folosita si de fereastra de operatii, care ramane neschimbata) + regula comuna `SablonRibbon.StateOf`.
- `SabloaneForm` implementeaza `IViewRibbon` si trimite intrebarile si clicurile paginii din fata.
- «Adauga»: operatii cu clasificatie — nod cu «+» (mai multe clasificatii = lista, ca la «+»); salarii — capitol; operatii diverse — cat nu e aleasa o
  operatie (singurul nod al listei adauga la clic, deci nu ramane ales).
- «Modifica»: operatia / articolul ales; stins cat e deja deschis pentru scris.
- «Salveaza» / «Renunta»: cat e ceva deschis pentru scris sau nesalvat. «Renunta» intreaba daca e ceva de pierdut si reciteste pagina.
- Ribbonul nu ia focusul: `FlushTyped` citeste ce se scrie inca (casetele combo, celula in editare) la «Salveaza», «Renunta» si la inchidere.
- Butoanele de la trecerea mouse-ului raman.

## Fisiere
Noi: `Sabloane/Views/SabloaneForm.Ribbon.vb`, `SablonOperatii/Views/SablonOperatiiView.Ribbon.vb`, `SablonSalarii/Views/SablonSalariiView.Ribbon.vb`.
Schimbate: `ISablonPagina.vb`, `SabloaneForm.vb`, `SablonOperatiiView.vb` + `.Designer.vb`, `SablonSalariiView.vb` + `.Designer.vb` (subsol fara buton,
mai scund), `AvacontMain.vb` (`ViewGroupKeys`), `AvacontMain.Designer.vb`, `KBot.App.vbproj`.

## Teste / verificare
`dotnet build src/KBot.App/KBot.App.vbproj`: 0 avertismente, 0 erori. Fara teste (regula proiectului). **Nimic rulat, nimic vazut pe ecran.**

## Corectie (27.11.2026, gasita de operator)
La clic pe un nod «Adauga» nu aparea. Butoanele ascultau `SelectedNodesChanged`, pe care un arbore cu selectie simpla nu il ridica la clic
(`AdvancedTreeControl.ApplyMouseSelection`); numai clicul pe o operatie improspata ribbonul, prin deschiderea ei. Acum ambele pagini asculta
`NodeMouseDown`, `NodeMouseUp` si `KeyUp`. Controlul de arbore e neschimbat. Build 0/0; nevazut pe ecran.

## Neverificat / amanat
Totul pe ecran: aparitia butoanelor la selectie (mouse si tastatura), lista de clasificatii deschisa din ribbon, fereastra «Clasificatia articolului»
deschisa din ribbon, salvarea cu o celula sau o caseta combo inca in editare, «Renunta», inchiderea din ribbon cu modificari nesalvate.
FileVersion nebumpat de aceasta felie.
