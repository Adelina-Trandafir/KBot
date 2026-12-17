# SLICE-SQ01-10 - FOREXE, arbore / sumar / istoric: randurile citite dupa nume

17.12.2026. Cerere: trecerea pe `cursor(dictionary=True)` a ecranelor FOREXE care arata date.

## Ce s-a facut

- `routes/forexe/`: `tree.py`, `sumar.py`, `sumar_angajamente.py`, `sumar_angajamente_versiuni.py`, `istoric.py`,
  `istoric_luni.py`. Toate cursoarele au `dictionary=True`; toate citirile dupa pozitie sunt dupa nume. Doua dintre
  fisiere si scriu (versiunile sumarului, stergerea ultimei luni din istoric).
- SQL schimbat numai ca sa dea nume numaratorilor (`AS Nr`, `AS Ultima`).
- Catalogul SQL: 44 de intrari (pozitii, amprente, 14 texte SQL).

## Verificare (pe baza locala, `000_DEMO`)

- Codul vechi si cel nou rulate cu aceleasi 115 cereri (arborele pe ani / surse / ascunse, sumarul si istoricul fiecarui
  angajament, versiunile sumarului, ultima luna si stergerea ei). Raspunsurile si schimbarile din tabele sunt aceleasi,
  fara ora rularii si numerele date de contor. Fiecare scriere a fost anulata. Toate citirile din baza din aceste
  fisiere au fost atinse.
- `test_forexe_tree`, `_sumar`, `_istoric`, `_prelucrare_pasi`: 46 trec, 1 pica, 31 se opresc, la fel pe codul vechi si
  pe cel nou (cele care se opresc nu pot pregati randurile de proba in baza locala, deci nu verifica ecranele).
- Ecranele probate de Adelina pe copia locala (`tools/KBotLocal`), 17.12.2026. «Sumar angajamente» nu se poate proba cap-coada acolo
  (robotul FOREXE e oprit). **Nepublicat.**
