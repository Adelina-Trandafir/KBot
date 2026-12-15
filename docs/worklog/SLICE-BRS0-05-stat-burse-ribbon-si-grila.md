# SLICE-BRS0-05: «Stat burse» — data year, ribbon buttons, «Nomenclatoare», the beneficiaries grid

14.12.2026. Changes Adelina asked after opening the window.

## What changed

- The «An școlar» selector is gone: the school year is `SessionContext.An` (September of it to August of the next).
- Ribbon, right end: «Adaugă» (popup «Adaugă stat» / «Adaugă elev»), «Importă lista», «Nomenclatoare».
  The secretary's window has no ribbon, so the same three stay as buttons inside it.
- `BurseCalendarForm` is gone: vacations and classes are pages «Vacanțe» and «Clase» of the «Nomenclatoare» window
  (`BurseValoriForm` + `BurseValoriForm.Calendar.vb`), next to «Valori și reguli».
- «Reîncarcă» is at the foot of the tree.
- Grid «Beneficiari»: columns Clasa, Elev (elastic), Titular cont (20%), Banca (15%), IBAN (15%), ...; filtering on
  Elev, Clasa, Titular, Banca; grouping on Clasa, Banca; footer with the number of pupils. Minimum widths were added so
  the IBAN and the names are not cut.
- Grid «Stat de plată»: the footer totals «Cuantum» as well as «Sumă».

## Her decisions (asked before coding)

- The beneficiaries grid has no amount column: the totals go on «Stat de plată», the beneficiaries only count pupils.
- The popup entry is «Adaugă elev».

## Known limit

Grouping by «Clasa» orders the groups as text (IX before V): the grid control orders groups by the displayed text.

## Checks

`dotnet build src/KBot.App/KBot.App.vbproj -o <scratch folder>` (the application was running and held the usual output):
0 warnings, 0 errors. The windows were not opened.
