# SLICE-VC25-03 — Poziția câmpurilor facturii la Adăugare NIR

26.11.2026 — **Implementat local.** În antetul cu patru coloane, **Număr factură** și **Data facturii** ocupă coloana 2, iar **Număr NIR** și **Data NIR** ocupă coloana 3. Dispunerea compactă și navigarea prin antet folosesc deja ordinea factură, apoi NIR.

`PYTHON/static/css/vercon-receipt-destinations.css` folosește grila existentă a antetului și aplică inversarea celor două coloane în modul Adăugare NIR. Proba în aplicație și publicarea sunt în așteptare.
