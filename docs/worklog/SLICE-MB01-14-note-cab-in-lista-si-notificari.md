# SLICE-MB01-14 - KBOT Mobil: CAB correction notes in the list and in the notifications

## What changed and why

Operator, 08.12.2026: a CAB note waiting for a signature produced no notification. KBOT Mobil read
DDF revisions only.

- Director: a note waits from the save until S1 (the query of the director window, CAB0-08).
- Contabil: a note waits from S1 until S2. `Imputernicit` gets no CAB note (the signers named in
  the MB01-10 plan are Director, then Contabil).
- A note already sent to FOREXE is never listed.
- The notification state of a note starts with its type («NC»), so it cannot be mistaken for a DDF
  revision with the same key. The DDF entries keep their old form.
- Notes already waiting are not in the stored state, so the first pass after the publish announces
  them.
- The phone card: «Notă de corecție CAB nr. N», unit and angajament, the first explanation, the
  note date.

## Files touched

- `PYTHON/routes/forexe/ddf_director.py`
- `PYTHON/KbotMobil/__init__.py`
- `PYTHON/KbotMobil/documents.py`
- `PYTHON/KbotMobil/push.py`
- `PYTHON/KbotMobil/routes.py`
- `PYTHON/KbotMobil/web/app.js`
- `PYTHON/KbotMobil/README.md`

## Test results

Syntax check. The server timer was seen running without errors on 08.12.2026. Adelina confirmed
the version with `/ssh` the same day.

## Left unverified or deferred

- Help: no in-app help topic covers KBOT Mobil; the only user text is the package README.
