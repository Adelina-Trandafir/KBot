# SLICE-VC06-45 — Selectorul de cont din Produse la OI și MF

09.12.2026

În VERCON Online, selectorul „Categorie / cont” din Produse exclude conturile de folosință în gestiunile Obiecte de inventar și Mijloace fixe. Filtrul folosește tipul contului din nomenclator, inclusiv formele istorice ale tipului „Folosință”. Denumirile conturilor existente sunt disponibile pentru afișarea produselor deja înregistrate.

Serverul aplică aceeași regulă la crearea unui produs și la schimbarea contului. Produsele existente pot păstra contul la modificarea celorlalte câmpuri. Bonurile folosesc în continuare selecția lor de conturi.

Fișiere

- `PYTHON/routes/vercon/nomenclatoare.py`
- `VERCON/VERCON_STATUS.md`
- `implementare_vercon_v2.md`
- Acest worklog

Implementat local. Proba în aplicație și publicarea sunt în așteptare.
