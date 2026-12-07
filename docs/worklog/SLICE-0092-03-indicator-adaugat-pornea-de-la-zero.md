# SLICE-0092-03 — indicatorul adăugat după definitivare pornea de la 0 (07.12.2026)

## Ce s-a schimbat și de ce

018_GRRS, AAB2MN2DC25: trei rezervări (AA2 și AA4 pe 24.11, AA2 pe 04.12.2026) au ieșit cu anterior 0 și
mărirea egală cu totalul; revizia 31 (IDREV 339) a fost salvată cu aceste cifre.

La descărcare, un indicator era socotit deja existent doar dacă avea un rând `Rez_Definitiva`. Un
indicator adăugat după definitivare («adaugare rand») are numai rânduri `Rez_Influenta`, deci primul lui
rând din fiecare descărcare nouă era tratat ca indicator nou. Acum contează și `Rez_Influenta`.
«Reanalizează rezervările» parcurge istoricul de la început și nu avea defectul.

## Fișiere atinse

- `PYTHON/routes/forexe/prelucrare_pasi.py` — `_calculeaza_val_rezervare_dif`, ce indicatori sunt deja existenți.
- `sql/0092_03_018_GRRS_AAB2MN2DC25_corectie.sql` — corecția datelor (istoric, rezervări, revizia 31), pe loc.
- `sql/0092_03_cauta_rezervari_pornite_de_la_zero.sql` — doar citire: alte rezervări cu același defect.

## Verificare

Codul: doar sintaxa fișierului Python (`ast.parse` cu `PYTHON\.venv`), teste nerulate.

Datele: corecția rulată de operator pe 018_GRRS (07.12.2026, 20:42) și verificată: istoricul, rezervările și
revizia 31 au cifrele corecte. Revizia pentru 04.12 (IDREV 346) există și are în secțiunea A
77.002,42 + 14.329,22 = 91.331,64, adică corect.

## Neverificat / rămas

- Serverul: fișierul Python îl urcă operatorul. Până atunci, o descărcare nouă poate strica iar.
- Documentul reviziei 31 trebuie refăcut, dacă a fost deja generat cu cifrele greșite.
- Secțiunea B a reviziei IDREV 346 nu s-a citit.
- Alte baze și angajamente cu același defect nu s-au căutat.
- Nu s-a lămurit de ce rândurile AA2 de până la 18.11.2026 sunt corecte.
- Fără schimbare de ecran, deci fără ajutor.
- Fără commit/push.
