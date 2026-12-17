# SLICE-AV01-23 - Planul de cont: randurile citite dupa nume (cursor dictionary=True)

17.12.2026. Cerere: trecerea pe nume a fisierelor din `routes/avacont/configurari/plan_cont`.

## Ce s-a facut

- `conturi.py`, `capitol_familie.py`, `solduri.py`, `solduri_parteneri.py`, `subunitati.py`: toate cursoarele au
  `dictionary=True`; toate citirile dupa pozitie sunt dupa nume.
- SQL schimbat numai ca sa dea nume coloanelor calculate (`AS Nr`, `AS Conturi`, `AS CLSFF`, `AS Urmator`,
  `NULL AS SursaCont` etc.) si `D.DENUMIRE AS DenumireSintetic` (altfel doua coloane se chemau la fel).
- Catalogul SQL: 54 de intrari (pozitii, amprente, 12 texte SQL) si 2 linii de dovada ale listelor de alegere.

## Verificare (pe baza locala, `000_DEMO`)

- Codul vechi si cel nou rulate cu aceleasi 521 de cereri (citiri, salvari, stergeri, refuzuri; 897 de conturi,
  4 subunitati). Raspunsurile si schimbarile din cele 4 tabele sunt aceleasi; singura diferenta: numarul dat de baza
  unei subunitati noi (contorul inaintase la prima rulare). Fiecare scriere a fost anulata.
- Toate cele 81 de citiri dupa nume au fost atinse de proba.
- Machetele probate de Adelina pe copia locala (`tools/KBotLocal`), 17.12.2026. **Nepublicat.**
