# SLICE-0131-02 - tipul angajamentului: server

## Ce s-a schimbat si de ce
Serverul citește și scrie `FX_Angajamente.IdTip`; `FX_Angajamente.Salarii` și `FX_DDF.Salarii` nu mai sunt citite sau scrise.
Un corp de salvare fără cheia `id_tip` (client vechi) lasă tipul neschimbat. Pe o unitate fără coloană, citirea dă «fără tip»,
iar salvarea unui tip ales este refuzată cu mesaj.

## Fisiere
- `PYTHON/routes/forexe/tipuri_angajament.py` (nou: GET /api/forexe/ddf/tipuri-angajament)
- `PYTHON/routes/forexe/ddf_edit.py`, `ddf.py`, `tree.py`, `ddf_flux_core.py`, `__init__.py`

## Teste
`py_compile` curat. Nimic rulat, nimic publicat.

## Rămas
Testele existente `test_forexe_tree.py` și `test_forexe_ddf.py` așteaptă încă «Salarii»; nu au fost schimbate.

## Corectie 07.12.2026
`tree.py` citea coloanele in alta ordine decat le cere interogarea (`ASCUNS, IdTip, TipAngajament`): arborele nu se incarca
de indata ce un angajament avea tip, iar «ascuns» / «tip» veneau amestecate. Corectat in citirea randului.
