# SLICE-0133-05 -- TZ_Subunitati replaces the per-database table Unitati

## What changed and why

Operator, 08.12.2026. The numbers stay: `IdUnitate` everywhere = `TZ_Subunitati.IdUnitateAccess`.

- Every server read of the table goes through `utils/current_source.UNITS_SQL`; Vercon falls back to `Unitati` in a
  database that has only that (`units_source`, for 100_ISJP).
- A new unit gets its subunits before its classifications; `Unitati` rows are written only while the template has the
  table. A new subunit gets a unit number only when its source has none yet.
- The `?capbar=1` fallback of the subunit list is gone.
- `Ascuns` becomes «subunit inactive» (script 3 copies it once).
- AVC.Migrator part: SLICE-ME01-55.
- Scripts for the operator: `docs/PLANS/PLAN_SUBUNITATE_SURSA_script_3.sql` (move the foreign keys) and `_4.sql`
  (drop the table).

## Order on the server

1. Publish the server files. 2. Run script 3. 3. Use K-BOT on a few units. 4. Run script 4. 5. KBotAdmin: «Triggere»
on all databases, then schema compare.

## Files touched

`PYTHON/utils/` (current_source, unitati_proiect); `routes/forexe/` (clasificatii_edit, parteneri_edit,
prelucrare_unitate, prelucrare_pasi, extrase, finantare_buget, operatiuni, ord_edit); `routes/avacont/`
(clasificatii_venituri, sablon_salarii, subunitati, NoteC_burse, NoteC_tranzactie); `routes/admin_cli/`
(facturi_plati_cui, admin_demo, unitati_proiect); `routes/vercon/` (supplier_create, bu_catalog);
`routes/inregistrare/provizionare.py`; the two SQL scripts.

## Test results

Server modules import. No query was run on a database; the SQL scripts were not run.

## Left unverified or deferred

- Every changed query is untested against MariaDB.
- Python tests that read `Unitati` on a live database need it until script 4.
- `routes/migrare` (the deprecated KBot.Migrator) still describes `Unitati`; not changed.
