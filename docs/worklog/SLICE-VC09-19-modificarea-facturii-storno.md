# SLICE-VC09-19 — modificarea unei facturi storno se oprea cu eroare

Cerut de operator (17.12.2026). Greșeală veche, găsită în timpul SLICE-SQ01-09
([lista](../SLICE-SQ01-09-erori-gasite.md)). Ramura: `SLICE-SQ01-09-etichete`.

## Ce s-a schimbat și de ce

`PYTHON/routes/vercon/documents.py`, `edit_storno`: calculul lunii de lucru folosea `old_day`, nedefinit în funcție, deci
orice salvare a unei facturi storno existente dădea `NameError`. Folosește acum `before['Data']`, data dinainte a
documentului, ca la modificarea bonurilor (`edit_br`).

Catalogul SQL: numai amprenta fișierului; niciun SQL schimbat.

## Verificare (local, pe `000_DEMO`, într-o tranzacție anulată)

O factură storno creată și apoi modificată: codul vechi se oprește cu `name 'old_day' is not defined`, cel nou salvează
(versiunea 2). După anulare baza are aceleași rânduri ca înainte. Fereastra din browser **nu a fost probată**.

## Rămas

Nepublicat (se încarcă `documents.py` și catalogul, odată cu restul din SQ01-09: fișierul folosește `utils/sql_text.py`).
