# SLICE-ORD0-01 - When an ordonantare reaches its approval

## What changed and why

Operator, 08.12.2026. The signature order of an ordonantare, which is also its minimum: 1 specialist
department, 2 the person with CAB / Forexebug access, 3 own preventive financial control, then the
credit orderer (form field 5). KBOT asked for any one signature of fields 1-2 and any one of 3-4.

- One rule, in `ddf_flux_core.py`: fields 1, 2 and 3 in the signature log
  (`FX_PDF_SEMNATURI.Camp`), the marks AB and CD, no «Ordonator», PDF on the server.
- It is used by the director's «Documente de semnat» (and the tray, which reads the same route), by
  the director's ordonantare view and by KBOT Mobil.
- An ordonantare already approved stays visible to the director.
- A unit without the signature log shows the director no ordonantare waiting.
- KBOT Mobil reads the director's query; `PYTHON/KbotMobil/ord_documents.py` (MB01-16) is gone.

## Files touched

- `PYTHON/routes/forexe/ddf_flux_core.py`
- `PYTHON/routes/forexe/ddf_director.py`
- `PYTHON/KbotMobil/documents.py`
- `PYTHON/KbotMobil/ord_documents.py` (removed)
- Help (0000-238): `director/lista.md`

## Test results

Syntax check and build of `KBot.App`. Nothing run.

## Left unverified or deferred

- The lists, until the operator publishes and tries them. The field names in the signature log were
  taken from the form (`SignatureField1`..`5`), not seen in a unit database.
- A signature put outside KBOT is not in the log, so that ordonantare is not listed.
- If `ord_documents.py` was already sent to the server, it stays there unused: publishing deletes
  no file.
