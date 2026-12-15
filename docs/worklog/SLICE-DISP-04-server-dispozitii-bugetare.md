# SLICE-DISP-04 - server: the routes of the budget credit orders

14.12.2026. Plan: `docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md` (sections 4, 5, 6, step 3 of section 10).

## What changed and why

New module `routes/avacont/introducere_date/dispozitii/`: context, list, one order, save, delete, unlinked statement lines, automatic linking, manual link and
unlink. All under `/api/avacont/dispozitii`, bearer session, one transaction per write. The list of routes and body fields is at the top of `routes.py`.

- Save changes rows in place (keys kept); lines with no amount and titles with no line are not kept; title total computed by the server.
- Number refused when already used in the same subunit and year. A linked title keeps the number and the amount of its statement line.
- `CCB` = sector+source of the subunit for a new order; a stored one is not changed.
- Classifications of a subunit: the parent's for a child, its own otherwise; for a project or K-BOT-made subunit, the non-project, non-child units of the source.
- The statement import (`routes/forexe/extrase.py`) also answers `linii_db_noi` (the new «DB» lines).
- Four write routes named in `routes/actiuni.py`.

Plan section 5 changed: the unit test became a sector+source test, because the import gives a statement the unit of its source.

## Files touched

- `PYTHON/routes/avacont/introducere_date/dispozitii/` (`__init__.py`, `reguli.py`, `salvare.py`, `extrase.py`, `routes.py`; new)
- `PYTHON/routes/avacont/__init__.py`
- `PYTHON/routes/forexe/extrase.py`
- `PYTHON/routes/actiuni.py`
- `docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md`

## Test results

The changed Python files parse. No test, no run, nothing deployed.

## Left unverified or deferred

- Not run against any database. Needs DISP-01.
- No real «DB» statement line was available: which side (debit / credit) carries the amount is not known, hence the one-side rule.
- A credit withdrawal line is not treated (plan section 9 point 2).
- The client (domain, API, window) is the next steps; no K-BOT screen changes yet, so no help change.
