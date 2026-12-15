# SLICE-ME23-01 - KBotAdmin: pagina «Interogari pe baze»

## What changed and why

Adelina's sketch (10.12.2026): read-only queries on several databases at once, the answers shown per statement and per database.
New page in the ribbon group «Rasfoire» (next to «Tabele»), key `interogari-baze`. Plan: `docs/PLANS/PLAN_KBOTADMIN_INTEROGARE_PE_BAZE.md`.

Layout: the text (`KBotSqlBox`, the one of «Interogari unice») and, on its right, the tables of AVACONT_SURSA with their columns (read from
`MariaDB_Schema\AVACONT_SURSA.sql` through `SchemaScanner`, with the SAME groups and families as the tree of «Tabele» (ADECHIT, EFACTURA, FOREXE with its families, AVACONT, VERCON, PARTENERI...; the table named like a group or family is a row of its own inside it); several rows chosen with Ctrl/Shift are dragged over the text: columns qualified as `Tabel.col1, Tabel.col2`,
a table as its name). Under them: the tree of the databases that answered («TOATE» + one row per database with its rows), the bar of statements
(`KBotNavList`, shown only with more than one) and the grid.

Rules:
- Targets: the databases ticked in the main tree (tick boxes appear there only while this page is open, on «TOATE BAZELE» and on databases, never on
  accounts or users; the ticks are kept while the page is left); none ticked -> the chosen database; «TOATE BAZELE» -> all.
- Grouping by database ONLY with «TOATE» chosen in the tree of the answer (and more than one database answered); with one database chosen, no grouping. The operator takes the grouping off from the header menu of the column «Baza» (the grid's own tab «Grupare», `EnableGrouping` on as in «Tabele»); the column «Baza» stays; choosing another statement or database, or running again, groups again.
- Read only: SELECT / WITH / SHOW / DESCRIBE / EXPLAIN; the client checks every statement before calling; writes stay in «Interogari unice».
- The whole batch goes to the server in ONE call, verb `query-run-many` (`PYTHON/routes/admin_cli/admin_query.py`): one connection, every statement
  on every database, statement by statement. A statement that is not allowed refuses the whole call before anything runs; a database that cannot answer gives
  its own result with `error_text` and the rest goes on (red row in the tree, one message at the end). Limits: 5.000 rows per result, 100.000 rows for the
  batch (past it the remaining databases are not read and say so), 50 statements, 30.000 bytes of text, 60 s per statement, 600 s for the call.
- The call has no way to be stopped half-way, so the page has no «Opreste».
- Columns: the union of the columns the databases returned (first seen first); widths are the grid's own (`AutoSizeColumnsMode = ToContent`, HScroll).

## Files touched

`KBotAdmin/Views/MultiQueryView.vb`, `.Designer.vb`, `.Results.vb`, `.Source.vb` (new); `KBotAdmin/Server/MultiQueryRunner.vb` (new: `SqlSplitter`, `MultiQueryRunner`,
DTOs); `KBotAdmin/Core/QueryColumnFormat.vb` (new); `KBotAdmin/Core/TableGrouping.vb` (new: the groups and families of «Tabele», moved out of `DbBrowserView.Tree.vb`, which now calls it; `DbBrowserView.vb` takes `NoGroup` from it); `KBotAdmin/Core/AdminContext.vb` (`CheckedDatabases`); `KBotAdmin/MainForm.vb`, `MainForm.Designer.vb`
(page, ribbon button, tick boxes); `KBotAdmin/KBotAdmin.vbproj` (1.2.0.28); `KBotAdmin/README.md`; `PYTHON/routes/admin_cli/admin_query.py` (new verb, shared helpers),
`PYTHON/routes/admin_cli/admin_cli.py` (verb list in the docstring); plan in `docs/PLANS/`.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 warnings, 0 errors. `py_compile` of `admin_query.py` clean. Nothing run, page not seen.

## Unverified / deferred

- Server: `admin_query.py` and `admin_cli.py` must be pushed by hand; until then the page answers that the verb is unknown.
- Not seen on screen: the tick boxes in the main tree, the drag from the tree of SURSA over the text (the tree starts a modal drag with the Move effect; the text box
  accepts it), the grouping band and the navlist with many long statements (it does not wrap).
- The type rules of the grid (`Core/QueryColumnFormat.vb`) are a smaller copy of those in `DbBrowserView`; Joining them is open. The groups of the trees ARE shared (`Core/TableGrouping.vb`); `DbBrowserView` only had its copies replaced by calls to it (behaviour meant to be the same, not seen).
- The tree of SURSA reads the whole `MariaDB_Schema` scan (the COMUN dump is ~10 MB) once per change of the file, on a worker thread.
- No help topic: KBotAdmin has no in-app help; the page is described in `KBotAdmin/README.md`.
