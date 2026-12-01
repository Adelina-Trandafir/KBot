# SLICE-AV02-09 — Butoanele ferestrei «Operatii contabile» in ribbon (28.11.2026)

## Ce s-a schimbat si de ce
Cererea operatorului: butoanele din fereastra trec in dreapta ribbonului, ca la «Sabloane» ([AV01-20](SLICE-AV01-20-butoane-sabloane-in-ribbon.md)).

- Doua butoane in grupul vederii (`operatii_salveaza`, `operatii_renunta`); butoanele de jos ale paginilor «Operatii diverse» si «Facturi si plati»
  sunt scoase; randul de jos ramane doar cu linia de stare, mai scund (64 → 36).
- Se vad cat e deschisa fereastra; stinse cand butonul de jos era dezactivat (aceleasi conditii).
- `OperatiiSabloaneForm` implementeaza `IViewRibbon`; paginile implementeaza `ISablonRibbonPage`; regula in `OperatiiRibbon.StateOf`.
- Ribbonul nu ia focusul: `FlushTyped` inchide celula in editare (si casetele combo / data pe «Operatii diverse») la «Salveaza», «Renunta»
  si la inchiderea ferestrei.
- «Nota manuala» are butoanele ei in fereastra; neschimbata.

## Fisiere
Noi (in `Avacont/IntroducereDate/Operatii/`): `OperatiiRibbon.vb`, `OperatiiSabloaneForm.Ribbon.vb`, `OperatiiDiversePage.Ribbon.vb`,
`FacturiPlatiPage.Ribbon.vb`.
Schimbate: `OperatiiSabloaneForm.vb`, `OperatiiDiversePage.vb` + `.Designer.vb`, `FacturiPlatiPage.vb` + `.Designer.vb`, `ISablonPagina.vb`
(comentarii), `AvacontMain.vb` (`ViewGroupKeys`), `AvacontMain.Designer.vb`, `KBot.App.vbproj`.

## Teste / verificare
`dotnet build src/KBot.App/KBot.App.vbproj`: 0 avertismente, 0 erori. Fara teste (regula proiectului). **Nimic rulat, nimic vazut pe ecran.**

## Neverificat / amanat
Totul pe ecran: starea butoanelor pe cele doua pagini, salvarea cu o celula inca in editare, «Renunta», inchiderea din ribbon cu date nesalvate.
FileVersion nebumpat de aceasta felie.
