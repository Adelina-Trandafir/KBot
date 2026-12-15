# SLICE-VC26-02 — Rapoarte VERCON cu peste 1000 de poziții bifate

14.12.2026

La **Balanța** din magazia unei gestiuni de obiecte de inventar, generarea răspundea «Selecția variant este invalidă» (422). Serverul refuza orice listă bifată cu mai mult de 1000 de poziții și folosea același mesaj ca pentru un identificator greșit. Cauza este dedusă din cod: cererea trimisă din browser nu a fost văzută.

- Limita comună a selecțiilor (produse, conturi, furnizori, primitori, documente, poziții compuse) este 20000, în `report_limits.py`.
- La depășire, mesajul spune câte poziții sunt bifate și care este limita.
- Listele de identificatori sunt păstrate ca mulțimi: se verifică o dată pe fiecare rând de raport.
- Corpul cererii rămâne limitat de Flask la 500 kB de date de formular.

Fișiere modificate

- `PYTHON/routes/vercon/report_limits.py` (nou)
- `PYTHON/routes/vercon/report_routes.py`
- `PYTHON/routes/vercon/report_mf.py`
- `PYTHON/static/help/vercon.json`
- `VERCON/VERCON_STATUS.md`
- `implementare_vercon_v2.md`
- Acest worklog

Implementat local, fără teste și fără rulare. Proba și publicarea sunt în așteptare.
