# SLICE-BRS0-07 - Stat burse: the working days of the month include the legal holidays

Committed 18.12.2026 (`1e8e26629`, «from Codex's uncommitted work», together with BRS0-08). **This worklog was written afterwards (19.12.2026)** from that commit and the
deployment registry (reason: «Calculul statului de burse scade doar zilele din vacantele elevilor si poate porni fara lista sarbatorilor legale»).

## What changed and why

Operator decision: the scholarship statement starts from ALL days Monday to Friday of the month, legal holidays included (NZL); only the days Monday to Friday that fall
in a vacation of the pupil are subtracted (NZV). The list of legal holidays is no longer needed for the calculation.

- `PYTHON/routes/avacont/introducere_date/burse_stat/reguli.py`: `zile_lucratoare(an, luna)` has no `sarbatori` argument and keeps every Monday-Friday;
  `calculeaza_pozitia` lost the `sarbatori` argument and the blocking reason «Zilele libere din <an> nu sunt descarcate»; module docstring updated.
- `PYTHON/routes/avacont/introducere_date/burse_stat/stat.py`: `holidays()` (read of `ZileLibere`) removed; `compute` passes only the vacations.
- `PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json`: regenerated, one statement fewer (the `ZileLibere` SELECT).
- Help `contabil/nomenclatoare/stat-burse.md` («Calculul si validarea», «Vacante»): states the rule and that downloading the holidays list is optional (tags + `BRS0-07`).

## Not verified

- Not run; the server was not published from this record. No test of the Python suite was found that names the old signatures (`grep` of `PYTHON` finds only these two modules and unrelated holiday code of other families); the suite was not run.
- The decisions line of 12.12.2026 («zilele libere nu se numara de doua ori») is superseded by this rule; `KBOT_STATUS_BRS0.md` now says so.
