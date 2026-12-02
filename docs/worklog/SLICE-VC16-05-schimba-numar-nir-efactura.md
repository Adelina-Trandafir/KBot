# SLICE-VC16-05 — Schimbarea numărului NIR preluat din e-Factura

02.12.2026 — **Implementat local.** În VERCON Online, meniul ⋮ al unui NIR preluat direct din e-Factura permite **Schimbă număr NIR**. Fereastra existentă propune și validează numărul în seria NIR/FCS. Salvarea păstrează legătura cu factura și înregistrează schimbarea în **Istoric**.

Asocierile ulterioare pe poziții sunt legate de versiunea NIR-ului, care crește la renumerotare. Pentru aceste documente se păstrează blocajul. Dreptul de recepție, exercițiul deschis, sesiunea validă și restricțiile pentru documentele anulate, cu storno sau dependente de transfer rămân condiții ale operației.

- `PYTHON/static/js/vercon/docs.js` folosește blocajul specific renumerotării în meniu și la deschiderea ferestrei.
- `PYTHON/routes/vercon/efactura_receipts.py` distinge asocierea pe poziții de preluarea directă și furnizează aceeași regulă pentru interfață și server.
- `PYTHON/routes/vercon/documents.py` și `PYTHON/routes/vercon/receipt_number_change.py` aplică regula specifică în ruta existentă de schimbare a numărului.
- `PYTHON/static/help/vercon.json` actualizează instrucțiunile comenzii.
- `VERCON/VERCON_STATUS.md` și `implementare_vercon_v2.md` consemnează slice-ul.

Proba în aplicație și publicarea sunt în așteptare. Nu s-au rulat teste.
