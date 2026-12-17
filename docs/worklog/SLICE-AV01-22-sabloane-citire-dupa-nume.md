# SLICE-AV01-22 - Sabloane: randurile citite dupa nume (cursor dictionary=True)

17.12.2026. Cerere: trecerea pe nume a celor doua fisiere de sabloane, ca prim pas al regulii din `PYTHON/CLAUDE.md`.

## Ce s-a facut

- `sablon_operatii.py`, `sablon_salarii.py`: cele 4 cursoare au `dictionary=True`; toate citirile dupa pozitie sunt dupa nume.
  Numarul de linii nu s-a schimbat.
- Singura schimbare de SQL: `MIN(Denumire) AS Denumire` (lista planului de conturi).
- `_rand_citit` primeste randul intreg in loc de cinci valori.
- Catalogul SQL: pozitiile si amprentele celor 51 de intrari din cele doua fisiere. Marcatorii si liniile nu s-au schimbat, deci
  `sql_inlocuiri.json` ramane cum era.

## Verificare (pe baza locala, `000_DEMO`)

- Codul vechi si cel nou rulate pe aceleasi date (144 sabloane de operatii cu 223 de linii, 33 articole de salarii cu 316 linii):
  citiri, salvari, adaugari, stergeri si refuzuri. Raspunsuri si continutul celor 4 tabele identice (fara ora salvarii), doua rulari
  la rand. Fiecare scriere a fost anulata; numarul de randuri din baza nu s-a schimbat.
- Toate cele 118 citiri dupa nume din liniile schimbate au fost atinse de proba.
- Nu exista teste in `PYTHON/tests` pentru cele doua fisiere. Machetele de sabloane (operatii si salarii) probate de Adelina pe copia locala (`tools/KBotLocal`), 17.12.2026: au mers ambele.
- **Nepublicat.** La publicare merg cele doua fisiere si catalogul.
