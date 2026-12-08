# SLICE-MB01-16 - KBOT Mobil: ordonantari for the director

## What changed and why

Operator, 08.12.2026. The signature order of an ordonantare, which is also its minimum:
1 specialist department, 2 the person with CAB / Forexebug access, 3 own preventive financial
control, 4 approval of the credit orderer (form fields 1, 2, 3, 5). Anything else written in the
files before was wrong.

- KBOT Mobil lists an ordonantare for the Director only: PDF on the server, fields 1, 2 and 3
  signed, no «Ordonator». The notifications follow the same list.
- The list is the director's own query; its rule is in ORD0-01.
- The card: «Ordonanțare», unit, commitment name and code, date. No author: `FX_ORD` records none.
- Ordonantari already waiting are announced at the first pass after the publish.
- Corrected: the MB01-10 plan and the help (CFP propriu was shown as optional).

## Files touched

- `PYTHON/KbotMobil/documents.py`
- `PYTHON/KbotMobil/__init__.py`
- `PYTHON/KbotMobil/web/app.js`
- `PYTHON/KbotMobil/README.md`
- `docs/PLANS/SLICE-MB01-10-lista-documentelor-semnabile.md`
- Help (0000-237): `contabil/vederi/ord.md`, `tours/tur-ord.md`

## Test results

Syntax check, help check and build of `KBot.App`. Nothing run.

## Left unverified or deferred

- The list on a phone, until the operator publishes and tries it.
- A signature put outside KBOT is not in the log, so that ordonantare is not listed.
