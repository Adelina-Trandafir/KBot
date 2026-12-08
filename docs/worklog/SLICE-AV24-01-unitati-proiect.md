# SLICE-AV24-01 - unitatile proiect nu mai au clasificatii in folosinta

## What changed and why

Operator request (08.12.2026): a unit can be a project; its classifications are not used any more, only the same
classification of the unit that is not a project (same sector+source), except for the data the Migrator brings.

Operator decisions:
- the tick is set in KBotAdmin (SLICE-ME22-01);
- a project indicator takes the base unit AND its classification (the project is not proposed anywhere);
- the project keeps no classification of its own: every link moves, accounting included;
- budgets and corrections already on project classifications stay where they are (so the project's rows of
  `Clasificatii` are kept, only unused).

Column: `Unitati.Proiect` (`sql/AV24_01_unitati_proiect.sql`). One condition for the server: `utils/unitati_proiect.py`.

Left out of every choice / match: FOREXE ingest (unit candidates, registering a missing classification), bank
statements, unmatched operations, finantare.org budget, «Clasificatii bugetare» (tree, budget check, add, linking),
revenue budgets, DDF section A pickers (same title, manual), partner window classification list, operation templates,
salary templates, pay rolls, manual note, e-invoice booking, the caption bar unit list.

Left as they were, on purpose:
- the routes that bring Access data (`routes/clasificatii.py`, `routes/efactura/primite_access.py`,
  `routes/migrare`) and AVC.Migrator;
- partners (kept per unit, also those of project units);
- reads by id of a row already saved, and the DDF list of the angajament's own classifications.

## Files touched

`sql/AV24_01_unitati_proiect.sql`, `PYTHON/utils/unitati_proiect.py` (new); `PYTHON/routes/forexe/`:
`prelucrare_unitate.py`, `extrase.py`, `operatiuni.py`, `finantare_buget.py`, `clasificatii_edit.py`, `ddf_edit.py`,
`parteneri_edit.py`; `PYTHON/routes/avacont/`: `configurari/clasificatii_venituri/clasificatii_venituri.py`,
`configurari/plan_cont/subunitati.py`, `configurari/sablon_operatii/sablon_operatii.py`,
`configurari/sablon_salarii/sablon_salarii.py`, `introducere_date/operatii/NoteC_contari_ajutatoare.py`,
`introducere_date/operatii/note_manuale.py`, `introducere_date/salarii/stat_incarcare.py`.

## Test results

`py_compile` on the changed Python files: clean. Nothing run (no tests, no server, no database).

## Unverified / deferred

- Script not run, server not published. ORDER: the script on SURSA + sync FIRST, then the server files (the routes
  read the column and fail without it).
