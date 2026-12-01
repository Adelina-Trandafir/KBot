# SLICE-VC25-02 — Data și numărul la Adăugare NIR

26.11.2026 — **Implementat local.** [Plan](../plans/PLAN_SLICE-VC25-02_ADAUGARE_NIR_DATA_NUMAR.md)

La schimbarea datei facturii, Data NIR preia aceeași valoare. Schimbarea directă a Datei NIR păstrează data facturii și acceptă o dată egală cu sau ulterioară acesteia. După oricare dintre cele două schimbări, formularul cere o propunere pentru data NIR rezultată și completează numărul și subnumărul primite.

Când există documente la o dată ulterioară, propunerea caută mai întâi un întreg liber și apoi un subnumăr liber în intervalul cronologic. La capătul seriei, propunerea folosește maximul părții întregi plus unu. Repartizarea calculează cu aceeași regulă numărul automat pentru fiecare destinație.

## Fișiere

- `PYTHON/static/js/vercon/docs.js` — sincronizarea datelor, limita pentru Data NIR și aplicarea răspunsului înainte de salvare.
- `PYTHON/static/js/vercon/document-number.js` — cererea unei perechi noi la schimbarea datei și ignorarea răspunsurilor devenite depășite.
- `PYTHON/routes/vercon/doc_routes.py` — transmiterea opțiunii de propunere pentru Adăugare NIR prin ruta existentă.
- `PYTHON/routes/vercon/receipt_number.py` — adaptarea propunerii în seria existentă.
- `PYTHON/routes/vercon/receipt_distribution.py` — verificarea relației dintre date și folosirea propunerii în atribuirea automată.
- `docs/plans/PLAN_SLICE-VC25-02_ADAUGARE_NIR_DATA_NUMAR.md`, `VERCON/VERCON_STATUS.md`, `implementare_vercon_v2.md` și acest worklog — planul și trasabilitatea slice-ului.

Proba în aplicație, publicarea și înregistrarea pentru deployment sunt în așteptare. Analiza a fost făcută pe cod.
