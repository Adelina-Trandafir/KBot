# SLICE-AD23-01 — Selectorul de unitate rămâne în bara de sus

18.12.2026. Combo-ul de unitate dispărea după alegere: `ensureUnit()` îl crea numai fără unitate deschisă. Acum este creat de fiecare dată când contul are mai multe unități; schimbarea este refuzată cu modificări nesalvate sau fereastră deschisă.

Fișiere: `PYTHON/static/js/adechit/app.js`, ajutor `adechit.json`, `UTILIZARE_WEB.md`.
Verificat: doar `node --check`. Nevăzut în browser; nepublicat.
