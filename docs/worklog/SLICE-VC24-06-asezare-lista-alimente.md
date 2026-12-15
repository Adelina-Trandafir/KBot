# SLICE-VC24-06 — Așezarea paginii Listă de alimente

14.12.2026

După captura adnotată de operator, pagina câștigă loc pe verticală:

- «Comentarii» are caseta pe același rând cu eticheta.
- Tabelul cu depășiri urcă în locul rândului eliberat.
- «Bonuri de consum asociate» începe la nivelul titlului paginii și se termină la același nivel cu tabelul cu depășiri; bonurile în plus se derulează în tabel.
- Sub rândul Porții / Preț / Valoare nu mai rămâne fâșie goală (caseta avea 96 px, iar tabelul comun cel puțin 120 px); tabelele cu felurile primesc locul.

Așezarea este aceeași în vizualizare, adăugare și modificare. Sub 800 px lățime, tabelul de bonuri are 180 px.

Fișiere modificate

- `PYTHON/static/js/vercon/lista.js`
- `PYTHON/static/css/vercon-lista.css`
- `PYTHON/static/help/vercon.json`
- `VERCON/VERCON_STATUS.md`
- `implementare_vercon_v2.md`
- Acest worklog

Implementat local, fără teste și fără probă vizuală. Proba și publicarea sunt în așteptare.
