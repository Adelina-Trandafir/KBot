# SLICE-ME23-03 - KBotAdmin: «Verifica SQL» (fara sa ruleze interogarea)

## What changed and why

A button «Verifică SQL» next to «Rulează» on «Interogări pe baze». It asks the server (new verb `query-check`, `PYTHON/routes/admin_cli/admin_query.py`) whether each statement parses and resolves on ONE database,
with `PREPARE` + `DEALLOCATE PREPARE`: nothing is executed, the connection is READ ONLY. Each text passes the same rules as `query-run` first (kind «rule»). The text travels as a parameter of a fixed `SET` command.
Kinds: rule, syntax (errno 1064, 1149), schema (1054, 1146), server (anything else). Errno 1295 (a form the server cannot PREPARE, e.g. some SHOW) is reported as «nu se poate verifica», not as an error.

Database: the only target; with several targets, the one chosen in the tree when it is among them; else the operator is told to choose one. It never goes to all databases.
The problems are listed in one message (statement number, kind, the server's text); then the cursor goes to the first statement with a problem, only if the text is still the one that was checked. No problems: «Verificate N instrucțiuni pe BAZA: fără probleme».
A verb not yet on the server, or a failed call, shows the error and the line «Verificarea nu s-a putut face»; nothing else is tried (no fallback to running).
`SqlSplitter.SplitWithSpans` gives each statement with its start in the text (`Split` now projects it).

## Files touched

`PYTHON/routes/admin_cli/admin_query.py`, `admin_cli.py` (docstring); `KBotAdmin/Server/MultiQueryRunner.vb` (`SqlStatementSpan`, `SqlCheckResult`, `CheckAsync`), `KBotAdmin/Views/MultiQueryView.vb`, `.Designer.vb`.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 warnings, 0 errors. `py_compile` of `admin_query.py` clean. Nothing run, nothing seen on screen.

## Unverified / deferred

- Server: `admin_query.py` must be pushed by hand; until then the button answers that the check could not be done.
- Not seen: which MariaDB versions accept which forms in PREPARE; the position of the error inside a statement is not mapped (the server's text is shown as it is).
