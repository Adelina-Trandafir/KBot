# SLICE-ME01-59 — actualizarea programului: mesajul pentru un bloc «driver» greșit

Cerut de operator (17.12.2026). Greșeală veche, găsită în timpul SLICE-SQ01-09
([lista](../SLICE-SQ01-09-erori-gasite.md)). Ramura: `SLICE-SQ01-09-etichete`.

## Ce s-a schimbat și de ce

`PYTHON/routes/update.py`, `_validate_driver`: `block[version]` și `block[file]` în loc de `block['version']` și
`block['file']`. Pentru o valoare greșită în fișierul ultimei versiuni apărea `NameError` în locul mesajului despre ea.

## Verificare (local)

Cu o versiune greșită și cu un nume de fișier greșit: codul vechi dă `NameError`, cel nou dă `LatestInvalid` cu valoarea.

## Rămas

Nepublicat (se încarcă `update.py`).
