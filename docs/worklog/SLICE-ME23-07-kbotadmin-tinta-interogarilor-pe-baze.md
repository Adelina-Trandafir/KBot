# SLICE-ME23-07 - KBotAdmin, «Interogari pe baze»: pe ce baze ruleaza

## What changed and why

Operator request (14.12.2026), the target of a run:

| In the main tree | Runs on |
|---|---|
| «TOATE BAZELE» chosen, nothing ticked | AVACONT_COMUN (was: every database) |
| nothing ticked, another row chosen | that database (unchanged; a user row still gives no target) |
| «TOATE BAZELE» ticked | the ticked databases, never AVACONT_COMUN (it has no box) |
| any other boxes ticked | those databases only (unchanged) |

DELETE / ALTER are refused on AVACONT_COMUN (client message; `query-exec-many` accepts unit databases only, unchanged). This keeps the
protection of ME23-05: allowing them was not asked.

## Files touched

`KBotAdmin/Views/MultiQueryView.vb`, `KBotAdmin/Core/AdminContext.vb` (`CommonDatabase`, `SourceDatabase`), `KBotAdmin/MainForm.Designer.vb`
(tooltip), `PYTHON/routes/admin_cli/admin_query.py` (`query-run-many` and `query-check` read AVACONT_COMUN too), `KBotAdmin/README.md`.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 warnings, 0 errors. `admin_query.py` parses. Nothing run, nothing seen on screen.

## Unverified / deferred

- Server: `admin_query.py` must be pushed by hand; until then a run on AVACONT_COMUN is refused («Baza ceruta nu este valida»).
