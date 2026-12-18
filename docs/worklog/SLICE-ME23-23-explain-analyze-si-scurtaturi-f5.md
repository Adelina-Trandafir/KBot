# SLICE-ME23-23 - «Interogari pe baze»: F5 / Ctrl+F5, butoanele EXPLAIN si ANALYZE

Date: 18.12.2026.

## What changed and why

Operator request: in the SQL editor «Rulează» gets F5, «Verifică SQL» gets Ctrl+F5, plus two new buttons without a shortcut, EXPLAIN and ANALYZE.

- `MainForm.Designer.vb`: `rbSqlRun.ShortcutKeys = F5`, `rbSqlCheck.ShortcutKeys = Ctrl+F5`; new `rbSqlExplain` (`sql_explain`, icon `search`) and
  `rbSqlAnalyze` (`sql_analyze`, icon `visits`) in the group «Interogare». F5 without a modifier needs RBB0-02.
- `MainForm.Queries.vb` / `MainForm.vb`: keys routed to the SQL page or the PYTHON page, enabled like «Rulează».
- `MultiQueryView.vb`: `ExplainCommand` / `AnalyzeCommand` -> `RunAsync("EXPLAIN" | "ANALYZE")`: every statement of the text gets the word in front
  (`WithPlanPrefix`) and then goes through the ordinary read path (several databases, one call, results per statement). Only a plain SELECT / WITH
  (no INTO) takes it; for anything else the operator is told the number of the statement and nothing runs. The PYTHON page forwards the two commands
  (`ApplicationSqlView.vb`) after its own marker replacement, as for «Rulează».
- `MultiQueryRunner.vb` (`SqlSplitter`): `ReadStart` knows `ANALYZE [FORMAT=..] SELECT|WITH` as a read; new `IsQuery`.
- Server `PYTHON/routes/admin_cli/admin_query.py`: `_RX_START` accepts the same form (it runs in the READ ONLY transaction, 60 s limit);
  `ANALYZE TABLE` and `ANALYZE UPDATE/DELETE` stay refused. **The server file is put by hand by the operator; until then ANALYZE gets the server's refusal message.** EXPLAIN works with no server change.

Build KBotAdmin: 0 errors. Regex checked in `PYTHON\.venv`. Not seen on screen.
