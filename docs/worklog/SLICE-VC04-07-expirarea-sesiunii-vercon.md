# SLICE-VC04-07 — Expirarea sesiunii VERCON cu formular deschis

26.11.2026 — **Implementat local.** Cererea periodică de menținere a rezervării gestiunii repornea și termenul de inactivitate al sesiunii de autentificare.

- `PYTHON/routes/portal/portal.py` păstrează validarea sesiunii și permite apelantului să dezactiveze reînnoirea termenului. Reînnoirea rămâne comportamentul implicit.
- `PYTHON/routes/vercon/__init__.py` folosește opțiunea pentru `/api/vercon/lock/heartbeat`. Ruta verifică sesiunea, unitatea și drepturile, apoi prelungește numai rezervarea. La expirarea sesiunii răspunde cu `401 SESIUNE_EXPIRATA`.

Proba în aplicație și publicarea sunt în așteptare. Cele două module Python se publică împreună.
