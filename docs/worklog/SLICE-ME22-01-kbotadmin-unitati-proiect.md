# SLICE-ME22-01 - KBotAdmin: pagina «Unitati proiect»

## What changed and why

Companion of SLICE-AV24-01: the operator ticks which units are projects and moves what already points at their
classifications. New page in the ribbon group «Rulare»: the units of the chosen base with the «Proiect» tick
(«Salveaza bifele»), «Verifica» and «Actualizeaza» on the chosen base or on «TOATE BAZELE».

Server: `routes/admin_cli/unitati_proiect.py`, four commands (`unitati_proiect_lista`, `_bifa`, `unitati_proiect`,
`_repara`), hidden from the page «Comenzi».

Rules of the move:
- base unit = visible, non-project unit of the classification's sector+source; several -> those of the project's year;
  among them the one that already has the classification; none has it and there is one unit -> added there;
  anything else is listed and left;
- moved: every `IdClsf` column and every foreign key to `Clasificatii.IDClsf`, with the row's `IdUnitate` where it has
  one; rows of the project unit with no classification move to the base unit;
- not moved: `Clasificatii_Buget`, `Clasificatii_Rectificari`, revenue budgets, partners; a row whose twin is already on
  the base classification (`FX_Indicatori_Buget`, `Parteneri_Coduri`, `Salarii_EdusalLegatura`);
- one transaction per database, Jurnal with the old -> new ids; a database not converted by 0080-01 is refused.

## Files touched

`PYTHON/routes/admin_cli/unitati_proiect.py` (new), `PYTHON/routes/admin_cli/admin_cli.py`;
`KBotAdmin/Views/ProjectUnitsView.vb` + `.Designer.vb` (new), `Views/CommandsView.Names.vb`, `.Render.vb`,
`.Repairs.vb` (two helpers now `Friend`), `MainForm.vb`, `MainForm.Designer.vb`, `KBotAdmin.vbproj` (1.2.0.25).

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 warnings, 0 errors. `py_compile` clean. Nothing run, page not seen.

## Unverified / deferred

- The whole move is untested on data. First run: one base, «Verifica», read the detail, copy of the base, then
  «Actualizeaza».
