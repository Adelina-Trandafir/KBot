# SLICE-AD23-08 — Încărcare în grile și cronometre pentru click pe copil

18.12.2026. Grila web (`datagrid.js`) are `setLoading(on)`: «Se încarcă…» peste celule, fără header și subsol, și `setRows(..., { keepHeader })` fără redesenarea headerului. Listele Grupe/Copii/Plătitori din asociere o folosesc la click pe grupă/copil. Pentru lentoarea la click pe grupă, jurnalul a arătat cauza (toate tabelele încărcate la fiecare click); cronometrele din pagină s-au scos, pe server rămân (`watch` pe cursorul ADE și pe citirea `BIC`, deci blocul `ade.bank-extract-payers` din `forexe_timing.log` arată fiecare interogare, inclusiv lacătele).

Jurnalul de timp nu arăta niciodată cererile ADECHIT: blocurile lor nu aveau marca sesiune/utilizator (ADECHIT intră prin portal, nu prin sesiunea K-BOT), iar ruta de jurnal le ignora. `utils/timing.py` le marchează acum cu sesiunea și e-mailul portalului.

Lista copiilor (`bank_children.py`) aducea toate tabelele subunității la fiecare click (~1,4 s); acum folosește `balance_data.py`: 8 interogări (un copil, o grupă sau toate grupele) în loc de 22, formula soldului neatinsă.

Fișiere: `PYTHON/routes/adechit/balance_data.py` (nou, 13 interogări în catalogul SQL), `bank_children.py`, `PYTHON/utils/timing.py`, `PYTHON/static/js/dgv/datagrid.js`, `css/dgv.css`, `js/adechit/bank-associations.js`, `PYTHON/routes/adechit/repository.py`, `bank_associations.py`, catalogul SQL (coordonate), ajutor.
Verificat: `node --check`, sintaxă Python, catalogul SQL (164 de coordonate verificate). Nevăzut în browser; nepublicat; fără măsurători încă.
