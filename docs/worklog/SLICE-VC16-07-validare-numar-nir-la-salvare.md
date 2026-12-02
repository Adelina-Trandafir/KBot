# SLICE-VC16-07 — Verificarea numărului NIR la salvare

02.12.2026 — **Implementat local.** În fereastra **Schimbă număr NIR**, tastarea șterge doar mesajul de la încercarea anterioară. Butonul **Salvează** este disponibil cât timp fereastra poate primi o cerere. Apăsarea lui sau Enter în câmp trimite valoarea la validatorul existent. Dacă serverul refuză numărul, fereastra arată mesajul lângă câmp. **Propune Număr** completează câmpul la cerere.

- `PYTHON/static/js/vercon/receipt-number-change.js` elimină comparațiile făcute la tastare și trimite valoarea la salvare.
- `PYTHON/static/help/vercon.json` menționează când are loc validarea.
- `VERCON/VERCON_STATUS.md` și `implementare_vercon_v2.md` consemnează slice-ul.

Proba în aplicație și publicarea sunt în așteptare. Nu s-au rulat teste.
