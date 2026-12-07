# SLICE-0092-02 — «Angajament nou.» primul la acelasi Rez_Ord (07.12.2026)

## Ce s-a schimbat si de ce

045_CTER, AAB2MB9FMAH: in «Rezervari» primul nod era o rezervare de 0 cu «+», iar reviziile pentru
21.08, 20.09, 18.10 si 19.11.2026 nu se puteau adauga.

- Randul de istoric «Initializare angajament» (28747) si «Angajament nou.» (28748) au aceeasi secunda.
- Indicatorul are `NrCrt` gol, deci ambele au `Rez_Ord = 0`; departajarea dupa `ID` il punea primul pe
  cel de contract, inainte sa se stie ca angajamentul e nou: a ajuns `Rez_Influenta` si a facut un rand
  `FX_Rezervari` cu `R_Valoare = 0`, fara tip (IDRZ 2061).
- «+» sta pe cea mai veche rezervare fara revizie, iar propunerea (`_SQL_GEN_REZERVARI`) arunca sumele 0,
  deci nu ramanea nicio linie si nimic de dupa nu se putea adauga.

Acum, la acelasi `Rez_Ord`, «Angajament nou.» se prelucreaza primul, la descarcare si la reanalizare.
Valorile `Rez_Ord` nu se schimba.

## Fisiere atinse

- `PYTHON/routes/forexe/prelucrare_pasi.py` — `_TIPRAND_RANDURI_SQL` (ordinea).
- `PYTHON/routes/forexe/rezervari_reanaliza.py` — cheia de sortare + docstring.

## Verificare

Doar sintaxa celor doua fisiere (`ast.parse` cu `PYTHON\.venv`). Teste nerulate, nimic pe MariaDB.

## Neverificat / ramas

- Serverul: cele doua fisiere le urca operatorul.
- Randurile deja gresite nu se repara singure. Pentru AAB2MB9FMAH, in `045_CTER` (operator, KBotAdmin):

```sql
UPDATE FX_Istoric SET TipRand = 'Rez_Initiala'
 WHERE ID = 28747 AND CodAngajament = 'AAB2MB9FMAH' AND TipRand = 'Rez_Influenta';

DELETE FROM FX_Rezervari
 WHERE IDRZ = 2061 AND IDH = 28747 AND IDREV IS NULL AND AreDDF = 0 AND R_Valoare = 0;
```

- Pana ajung fisierele pe server, «Repara» pe acest angajament ar pune la loc `Rez_Influenta`.
- Cate alte angajamente au un astfel de rand de 0 nu s-a cautat.
- Fara schimbare de ecran, deci fara ajutor.
