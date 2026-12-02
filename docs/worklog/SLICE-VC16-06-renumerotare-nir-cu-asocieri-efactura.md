# SLICE-VC16-06 — Renumerotarea NIR-ului asociat cu e-Factura

02.12.2026 — **Implementat local.** În VERCON Online, **Schimbă număr NIR** este disponibilă și pentru NIR-urile asociate cu e-Factura după salvarea recepției, inclusiv prin legături între rândurile celor două documente.

Salvarea verifică versiunea citită de utilizator și blochează rândul NIR-ului pe durata tranzacției. Selectează asocierile valide ale acelui NIR după regula folosită deja la citire, apoi actualizează versiunea stocată în acele asocieri și salvează noul număr cu versiunea mărită. Tranzacția anulează ambele actualizări la conflict. Asocierile își păstrează ID-urile, cantitățile și prețurile. Renumerotarea este consemnată în **Istoric**.

- `PYTHON/routes/vercon/receipt_number_change.py`, `PYTHON/routes/vercon/documents.py` și `PYTHON/routes/vercon/efactura_receipts.py` coordonează salvarea și păstrarea asocierilor.
- `PYTHON/utils/vercon_efactura.py` oferă filtrul pe NIR în citirea comună a asocierilor.
- `PYTHON/static/js/vercon/docs.js` activează comanda, iar `PYTHON/static/help/vercon.json` actualizează instrucțiunile.
- `VERCON/VERCON_STATUS.md` și `implementare_vercon_v2.md` consemnează slice-ul.

Proba în aplicație și publicarea sunt în așteptare. Nu s-au rulat teste.
