# SLICE-MB01-15 - KBOT Mobil: what a document card shows

## What changed and why

Operator, 08.12.2026, the card in this order:

1. The type: «Doc. Fundamentare», «Notă Corecție».
2. The unit, only for an account with more than one unit.
3. The commitment's name and code. Name = `FX_Angajamente.Alias`, else `Descriere`; a DDF without
   a commitment shows its own object.
4. The document date.
5. «Creat de» role and e-mail. No line when no author is recorded (it replaces «Autor
   neînregistrat»).

- DDF author: `KBOT_MOBIL_DDF_AUTORI` (role at creation, account).
- CAB note author: `FX_NoteCAB.UN`, with the role that account has in the unit now.
- The revision, the note number and the explanation are no longer shown. The list order is the same.

## Files touched

- `PYTHON/KbotMobil/card_details.py` (new)
- `PYTHON/KbotMobil/authors.py`
- `PYTHON/KbotMobil/documents.py`
- `PYTHON/KbotMobil/routes.py`
- `PYTHON/KbotMobil/web/app.js`
- `PYTHON/KbotMobil/README.md`

## Test results

Syntax check. Adelina confirmed the version with `/ssh` on 08.12.2026.

## Left unverified or deferred

- Ordonantari are not in KBOT Mobil: who sees them, and when, is not decided (MB01-10 plan).
- Help: no in-app help topic covers KBOT Mobil; the only user text is the package README.
