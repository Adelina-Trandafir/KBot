# SLICE-VM01-04 — Editurile pentru ISJ2025 deja migrat

27.11.2026. [Scriptul SQL](../../sql/VM01_04_edituri_manuale_ISJ2025_deja_migrat.sql) folosește cele 30 de edituri și cele 21 de NIR-uri obișnuite din fișierul `C:\vercon\ISJ2025\tz_2025.accdb`. Identifică importul prin SHA-256 și documentele prin `VC_IdMap`. Codurile interne se calculează după aceeași regulă ca în convertor.

Scriptul adaugă editurile lipsă și completează codul pe NIR și pe factura migrată proprie. Păstrează partenerii și asocierile deja completate, omite cele 20 de documente de stoc inițial și listează documentele cu ținte incompatibile. Toate scrierile sunt în aceeași tranzacție, fără modificări permanente de structură. Dacă sursa sau unitatea rămâne ambiguă, scriptul se oprește.

La cererea Adelinei, scriptul folosește instrucțiuni SQL la nivelul sesiunii, cu delimitatorul implicit. Verificările de proveniență și commitul condiționat se păstrează. Scriptul nu a fost executat pe MariaDB. Fișiere proprii — scriptul SQL și acest jurnal.

Numerotarea convertește acum rezultatul la întreg înainte de completarea cu zerouri. Astfel, MariaDB scrie `015` pentru numărul 15.
