# SLICE-VC08-27 — Căutare în arborii documentelor (NIR, BC, BP, BT)

14.12.2026

Deasupra arborelui documentelor salvate din **NIR**, **Bon Consum**, **Bon Predare** și **Bon Transfer** este o casetă de căutare. Caută în numele furnizorului sau al primitorului (la transfer și al predătorului) și în numele produselor de pe documente. În arbore rămân numai ramurile și documentele găsite, cu ramurile deschise; golirea casetei readuce arborele complet și ramurile deschise înainte.

- Căutarea se face pe server: `GET /api/vercon/doc/<family>/search?q=`. La NIR întoarce documentele (arborele lui se încarcă pe ramuri), la celelalte identificatorii.
- Un document se potrivește când un singur nume (partener sau produs) conține toate cuvintele scrise; nu contează literele mari și semnele diacritice.
- Pornește de la 2 caractere, cu pauza din «Setări căutare».
- După salvare sau reîncărcare rezultatul se cere din nou.
- Storno (FCS), Bon Retur și Bon Casare nu au caseta (necerute).

Fișiere modificate

- `PYTHON/routes/vercon/document_search.py` (nou)
- `PYTHON/routes/vercon/doc_routes.py`
- `PYTHON/routes/vercon/receipt_tree.py`
- `PYTHON/static/js/vercon/document-search.js` (nou)
- `PYTHON/static/js/vercon/docs.js`
- `PYTHON/static/css/vercon-document-tree.css`
- `PYTHON/static/help/vercon.json`
- `VERCON/VERCON_STATUS.md`
- `implementare_vercon_v2.md`
- Acest worklog

`docs.js` era deja peste limita de 1000 de linii (are acum 1250); logica nouă este în modulul separat.

Implementat local, fără teste și fără rulare. Proba și publicarea sunt în așteptare.
