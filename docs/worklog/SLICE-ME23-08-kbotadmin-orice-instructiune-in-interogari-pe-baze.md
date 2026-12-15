# SLICE-ME23-08 - KBotAdmin, «Interogari pe baze»: orice instructiune

## What changed and why

Operator request (14.12.2026): run a normal query from the page, in any variant. Until now it ran reads and, as writes, only DELETE / ALTER TABLE.

| Point | Now |
|---|---|
| Statements | any (INSERT, UPDATE, CREATE, DROP TABLE, TRUNCATE, CALL, SET, transactions...). Refused only: USE, DROP DATABASE / SCHEMA |
| AVACONT_COMUN | runs there too (ME23-05 / 07 refused writes); the confirmation warns |
| Reads and writes mixed | allowed: the whole text is then a script |
| A text of plain reads | unchanged: no confirmation, READ ONLY call |
| Per database | own connection (variables, temporary tables, transactions stay inside one database); stops at its first error; an open transaction is rolled back and said |
| DELIMITER | supported by the splitter (procedures, triggers); `/*! ... */` counts as code |
| Size | a script over 30.000 bytes goes to the server as a file (`/tmp/kbot-script-*.json`, removed after), up to 2 MB and 500 statements |
| Answer | entry «Executie»: one row per database and statement (affected rows / error); statements that returned rows have their own «QueryN» |
| «Verifica SQL» | checks any statement (PREPARE only) |

The confirmation lists the statements and databases and warns: DELETE / UPDATE without WHERE, DROP / TRUNCATE, a run on AVACONT_COMUN, or a
text naming AVACONT_COMUN / AVACONT_SURSA while running once per unit database. The local log (`Logs\interogari_baze.log`) records every script
before it is sent, as before.

## Files touched

`KBotAdmin/Server/MultiQueryRunner.vb`, `Views/MultiQueryView.vb`, `.Results.vb`, `.Designer.vb`, `.Script.vb` (new), `Logging/MultiQueryLog.vb`,
`KBotAdmin.vbproj` (1.2.0.32), `README.md`; `PYTHON/routes/admin_cli/admin_exec.py` (rewritten), `admin_query.py`, `admin_cli.py`.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 warnings, 0 errors. The Python files parse. Nothing run, nothing seen on screen.

## Unverified / deferred

- Server: `admin_exec.py`, `admin_query.py`, `admin_cli.py` must be pushed by hand. With the old server a script is refused («Se accepta doar DELETE si ALTER TABLE») or the new options are unknown.
- Never run against a database: multiple result sets of CALL (only the first is shown), the rollback of an open transaction, DELIMITER bodies.
- No way to stop a script half-way; the program waits at most 30 minutes, the server 300 s per statement.
