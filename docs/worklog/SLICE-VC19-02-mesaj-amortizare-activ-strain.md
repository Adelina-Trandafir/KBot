# SLICE-VC19-02 — amortizare: mesajul pentru un mijloc fix din altă gestiune

Cerut de operator (17.12.2026). Greșeală veche, găsită în timpul SLICE-SQ01-09
([lista](../SLICE-SQ01-09-erori-gasite.md)). Ramura: `SLICE-SQ01-09-etichete`.

## Ce s-a schimbat și de ce

`PYTHON/routes/vercon/depreciation_read.py` folosea `NomError` fără să îl importe: când activul cerut nu aparținea
gestiunii, apărea o eroare internă în locul mesajului «Activul nu aparține gestiunii la data aleasă.».

## Verificare (local)

Pe copia locală nu există mijloace fixe, deci ramura a fost forțată din probă (surse înlocuite în memorie): codul vechi
dă `name 'NomError' is not defined`, cel nou dă mesajul. Nu a fost probată din aplicație.

## Rămas

Nepublicat (se încarcă `depreciation_read.py`).
