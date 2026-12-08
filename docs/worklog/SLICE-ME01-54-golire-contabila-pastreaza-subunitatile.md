# SLICE-ME01-54 -- «Golire date contabile» pastreaza subunitatile

## What changed and why

The wipe emptied every `TZ_` table, `TZ_Subunitati` included. The subunits are becoming the units of the
database (`docs/PLANS/PLAN_SUBUNITATE_SURSA.md`): source, program code, project mark, parent. With the
foreign keys moved onto them, a wipe (it runs with the key checks off) would leave the unit data pointing
at nothing.

- `TZ_Subunitati` is no longer a target; every other `TZ_`, `Burse_`, `Sablon_`, `Salarii` table and
  `EF_PrimiteOperatii` are emptied as before.
- The command texts, the confirmation and the result say that the subunits are not touched.
- KBotAdmin 1.2.0.27.

## Files touched

- `PYTHON/routes/admin_cli/avacont_wipe.py`, `PYTHON/routes/admin_cli/admin_cli.py`
- `KBotAdmin/Views/CommandsView.vb`, `CommandsView.Names.vb`, `KBotAdmin/KBotAdmin.vbproj`

## Test results

Python syntax check of the two files; `dotnet build KBotAdmin/KBotAdmin.vbproj`: 0 warnings, 0 errors.
Not run on a database.

## Left unverified or deferred

- The server keeps the old wipe until the two Python files are published.
- A migration run after a wipe finds the subunits there: it does not rewrite their denomination, chapter
  or salary decimals.
