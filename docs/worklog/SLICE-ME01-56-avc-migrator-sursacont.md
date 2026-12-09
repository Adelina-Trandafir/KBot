# SLICE-ME01-56 — AVC.Migrator: the treasury code of the unit (SursaCont) on the subunit

Date: 09.12.2026. Asked for by the OP Cod Bare work (AV02-10 / AV02-14): the payer IBAN of an order of payment is built from `UNIT.SursaCont` of Access, which K-BOT did not hold.

## What changed and why
- New column `TZ_Subunitati.SursaCont varchar(3) NULL` (e.g. `24A` = prefix 24 + source A), script `sql/AVACONT/Configurari/PlanCont/ME01_56_subunitati_sursacont.sql` (NOT RUN).
- The place is the subunit, next to `CodProgram` and `An` (ME01-53). The operator first chose `Unitati`; that table is the OLD one the migrator still fills only while it exists, and the program code already moved to the subunit on 08.12.2026, so the value went where the program code lives (the operator can reverse this).
- AVC.Migrator, step «Clasificatii si programul subunitatii»: reads `UNIT.SursaCont` (trimmed, upper case) and writes it on the unit's subunit WHERE the subunit has none (a value already there is never changed). The summary finding names it («SursaCont (Access nu are)» when the file has none). A missing column is a blocking finding (the existing check of `AvcProgramStore.Columns`).
- `utils/iban_trezorerie.py` (new, in PYTHON): port of the Access `CreeazaIBAN` / `CreeazaConturiIBAN`.

## Files touched
`src/AVC.Migrator/Configurari/Unitati/AvcUnitatiSet.vb`, `AvcUnitatiStep.vb`, `src/AVC.Migrator/Configurari/Subunitati/AvcProgramStore.vb`, `sql/AVACONT/Configurari/PlanCont/ME01_56_subunitati_sursacont.sql` (new), `PYTHON/utils/iban_trezorerie.py` (new). Backups: `_undo/ME01-56/`.

## Test results
`dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 warnings, 0 errors. The IBAN function reproduces the reference IBAN GB82WEST12345698765432 and its output for a sample classification passes the ISO 13616 check. Nothing run against Access files or a database.

## Left unverified or deferred
- The migrator was not run; the Access `UNIT.SursaCont` format («24A», 3 characters) was read from the Access form `AddUnit2022`, not from a data file.
- Where a subunit has no value (created in K-BOT, or the column filled later) an order cannot be added: the server says so. A page to type the code is not built.

## Part 2 — manual edit (operator, 09.12.2026)
The operator asked to be able to edit the value by hand. `SursaCont` is per SUBUNIT, so it is edited in the subunit window («Subunitate», Plan de conturi), next to chapter and source, not in Setari > Unitate (that page is the unit as the E-Factura issuer, with no subunit dimension). Optional field «Cod trezorerie», form 24A (two digits + the letter of the chosen source), empty clears it.
- Server `PYTHON/routes/avacont/configurari/plan_cont/subunitati.py`: GET returns `sursacont` (NULL while the column is missing); POST saves it only when the body carries the key (older K-BOT versions do not clear it), validates `^\d{2}[A-Z]$` with the letter equal to the source's; a missing column gives a clear message (script ME01_56).
- Client: `SubunitateInfo.SursaCont`, `ApiClient.Conturi.vb` (wire + save), `SubunitateEditForm` (+ Designer, a new row «Cod trezorerie»).
- Help: `plan-conturi.md` (0000-243). Backups: `_undo/AV02-10/sursacont/`.
- Build `KBot.App` 0/0; Python compiled. Not run. If the operator meant the «Unitate» page of Setari, say so and it moves there.
