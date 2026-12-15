# SLICE-ME23-05 - KBotAdmin: DELETE / ALTER din «Interogari pe baze», cu jurnal local

## What changed and why

Operator request (11.12.2026): run DELETE and ALTER from «Interogări pe baze» too, and keep a log, local only, of what ran and on which database.

- **Server, new verb `query-exec-many`** (`PYTHON/routes/admin_cli/admin_exec.py`, registered in `admin_cli.py`). `admin_query.py` stays read-only. Accepts only `DELETE ...` and `ALTER [ONLINE] [IGNORE] TABLE ...`
  (one statement per text, comments removed, no `/*! */`, no INTO OUTFILE, none of the protected schemas named: the text runs INSIDE each database). Databases by name, unit databases only (`_resolve_db`).
  Database by database, statements in order, autocommit; a statement that fails stops THAT database (the rest of its statements are «Sarita») and the other databases go on. Each success is a one-row table «Randuri afectate»,
  so the page shows it in the same grid. NOT in `admin_ops.WRITE_VERBS` on purpose: the operator wants the log local, not in the server's operation journal.
- **Page** (`MultiQueryView.vb`): a text is all reads or all writes (mixed is refused with a message); other first words (UPDATE, INSERT, CREATE...) still point to «Interogări unice». Before a write: `UiRun.Confirm`
  (default «Nu») naming the statements (cut), the databases, a warning for a DELETE with no WHERE, and that it cannot be undone. «Verifică SQL» says it checks reads only.
- **Log** (`KBotAdmin/Logging/MultiQueryLog.vb`): `<AppDir>\Logs\interogari_baze.log`, local only. Written in steps: START (run id, Windows user, machine, databases, the exact statements) BEFORE the call, and if it cannot be
  written the run does not start; then one line per database and statement (OK with rows affected, or the error); then the end line. A declined confirmation is logged too; a failed call is logged with the note that the state
  is unknown unless the server refused the text. ASCII text. Reads are not logged.
- `SqlSplitter.IsWrite` / `IsDeleteWithoutWhere`, `MultiQueryRunner.ExecAsync`, `MultiQueryResult.AffectedRows`.

## Files touched

`PYTHON/routes/admin_cli/admin_exec.py` (new), `admin_cli.py`; `KBotAdmin/Server/MultiQueryRunner.vb`, `KBotAdmin/Logging/MultiQueryLog.vb` (new), `KBotAdmin/Views/MultiQueryView.vb`; `KBotAdmin/README.md`, status files.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 warnings, 0 errors. `py_compile` of `admin_exec.py` and `admin_cli.py` clean. Nothing run, nothing seen on screen (no tests, by the operator's rule).

## Unverified / deferred

- Server: `admin_exec.py` and `admin_cli.py` must be pushed by hand; until then a write answers «verb necunoscut» (and the log shows APEL ESUAT).
- The first real run must be on `000_DEMO` or a copy: not seen how MariaDB reports `rowcount` for ALTER (shown as 0) or for a DELETE blocked by a foreign key (the server's text is shown as it is).
- UPDATE / INSERT are not accepted on this page (not asked); adding them is one regex on each side (`SqlSplitter.WriteStart`, `admin_exec._RX_WRITE`).
- Help: KBotAdmin has no help pages; the README is the record.
