# SLICE-VC08-25 — Păstrarea derulării la selecția unui nod în VERCON

02.12.2026 — **Implementat local.** În **Lista de alimente** și **Stocuri**, selectarea unui nod putea reconstrui arborele. Noul element de derulare pornea de sus, chiar dacă datele și ramura deschisă erau aceleași.

- `PYTHON/static/js/vercon/lista.js` păstrează arborele listelor montat. La selectare mută doar marcajul, iar la primirea unei liste actualizate folosește `refreshTree`.
- `PYTHON/static/js/vercon/stock.js` păstrează arborii pentru perioade și categorii montați și actualizează selecția și datele în aceleași controale.
- `VERCON/VERCON_STATUS.md` și `implementare_vercon_v2.md` consemnează slice-ul.

Se refolosesc `markSelected` și `refreshTree` din `PYTHON/static/js/vercon/ui.js`, folosite deja la documentele salvate. Poziția se păstrează în limita intervalului disponibil dacă datele se scurtează. Proba în aplicație și publicarea sunt în așteptare. Nu s-au rulat teste.
