# SLICE-AV02-14 — allocations on an order that has no payment (DDL)

Date: 09.12.2026. Part of the OP Cod Bare work ([plan](../PLANS/PLAN_AV02_10_OPURI_OPME.md)).

## What changed and why
The operator chose «as in Access»: «Adauga OP» makes an order WITHOUT a payment operation and the ticked invoices are saved with it. `TZ_PlatiFacturi.IdPlata` was NOT NULL, so such allocations had nowhere to live. New script `sql/AVACONT/IntroducereDate/Operatii/AV02_14_plati_facturi_fara_plata.sql` makes it NULL-able (the foreign key stays).

## Files touched
`sql/AVACONT/IntroducereDate/Operatii/AV02_14_plati_facturi_fara_plata.sql` (new), `docs/PLANS/PLAN_AV02_10_OPURI_OPME.md` (decision 3).

## Test results
Nothing run. The readers of `TZ_PlatiFacturi` were looked at: those joining `TZ_Oper` through `IdPlata` (INNER JOIN) do not see the new rows, the rest-to-pay (sum by `IdEvidentiere`) does.

## Unverified / deferred
Script NOT RUN (the operator runs it on AVACONT_SURSA, then the schema sync). No server or client code uses it yet. `NoteC_editor.py:126` reads `WHERE IdPlata = %s OR IdEvidentiere = %s`: re-read it when the write side is built.

## Part 2 — the server WRITE of the orders (same day)
- `PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py` (new, the writes of the accounting stay in the NoteC family): `salveaza_op` (add and modify) and `sterge_op`; exported by `NoteC.py`. Rules are in the header of the file: an order added here has no payment operation; the amount is typed per invoice, limited by what is left to pay on that evidence (what this order allocated before is free); allocations are changed in place (same IdAlocare), added, or deleted when unticked; a locked order (OPME / bank statement) is refused; a payment operation moves with its order (debit, credit, number and date of the document, date of the operation) unless the period is closed, an ordonantare exists or the payment has other orders; the angajament code and indicator of an existing order are kept (a new one takes the partner's, with a Da / Nu warning when there is none); the explanation follows the 75-character ASCII rule; a typed number must be free.
- `opuri.py`: `POST /api/avacont/opuri`, `PUT /api/avacont/opuri/<idop>`, `DELETE /api/avacont/opuri/<idop>?idsubunitate&an` (body described in `_citeste_cerere`). Delete: the row of the order goes; the allocations of a payment stay on the payment (order emptied), those of an order with no payment go with it (a difference from Access, approved).
- Backups of the edited files: `_undo/AV02-10/` (`NoteC.py.orig`, `opuri.py.v1`).
- Plan: the operator's answers (per-row amounts, the lock for OPME signed and uploaded to FOREXE, the payer IBAN) are written in the plan.

### Test results
`py_compile` of the three files: clean; the module imports and exposes `salveaza_op` / `sterge_op`. Nothing run against a database; no endpoint called. No tests (rule).

### Unverified / deferred
- The script AV02_14 must be run before an order with allocations and no payment can be saved (the insert would fail on `IdPlata`).
- The «OPME signed and uploaded to FOREXE» state does not exist: any OPME locks for now.
- Payer IBAN (`ContUnitate`) and the beneficiary BIC are not written (K-BOT has no source for the treasury code of the unit); decided at the PDF sub-slice.
- No client yet: the API methods, the editable page and the ribbon group (Adauga / Modifica / Salveaza / Renunta) are the next piece.

## Part 3 — the payer IBAN (same day)
- Ported from Access: `PYTHON/utils/iban_trezorerie.py` (CreeazaIBAN, CreeazaConturiIBAN) and the treasury code `TZ_Subunitati.SursaCont` ([ME01-56](SLICE-ME01-56-avc-migrator-sursacont.md)).
- `NoteC_opuri.py`: `sursa_cont`, `iban_platitor`; a NEW order needs a classification (its treasury IBAN goes to `TZ_OPuri.ContUnitate`), a modified one keeps its IBAN unless a classification is sent. `opuri.py`: `GET /api/avacont/opuri/clasificatii?idsubunitate` lists the classifications of the subunit's source with the IBAN each gives.
- Plan: «DE FĂCUT la pasul OPME» (an OP on an unsigned OPME stays editable; only an OPME signed AND uploaded to FOREXE locks).
- Compiled and imported; not run against a database. The beneficiary BIC is still not written.

## Part 4 — one script for AVACONT_SURSA (09.12.2026)
`sql/AVACONT/IntroducereDate/Operatii/AV02_10_opuri_script_unic_sursa.sql` (new): the three table changes of the orders of payment in one run (ME01_46 `TZ_OPuri.IdOper`, AV02_14 `TZ_PlatiFacturi.IdPlata`, ME01_56 `TZ_Subunitati.SursaCont`), so the operator runs one script on AVACONT_SURSA plus AV02_15 on AVACONT_COMUN (another database, so another run). The separate files stay (other worklogs point to them). Registered under this slice by the operator's choice.
Also: the deployment registry accepts a 3-digit sub-slice (`tools/Register-DeploymentTask.ps1`, `KBotAdmin/Server/DeploymentRegistry.vb`: `-[0-9]{2,3}`), so the help slices 0000-2NN can be registered. Not built, not run.
