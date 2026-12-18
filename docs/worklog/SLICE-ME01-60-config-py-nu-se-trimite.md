# SLICE-ME01-60 - Publicare: config.py de pe PC nu se mai trimite

17.12.2026. Gasit la pregatirea publicarii: `PYTHON/config.py` (fals, local) nu era scos nici de `.pushignore`, nici de lista fixa din
KBOTADMIN, deci aparea in «Publicare» ca modificat si bifat. Serverul refuza doar stergerea lui.

- `PYTHON/.pushignore`: regula `/config.py`. Se citeste la «Scaneaza», fara recompilare.
- **ÎNCHIS 18.12.2026.** Scanarea din KBOTADMIN nu a fost verificată separat pentru această regulă (cere serverul).
