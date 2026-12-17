# SLICE-ME23-10 - KBotSqlBox: «Formatează SQL»

## What changed and why

Adelina, 16.12.2026: a prettifier in the SQL editor. Second row of the right-click menu (ME23-09), and `KBotSqlBox.FormatSql()`.

- `KBotSqlFormatter` (own code, no new package): one clause per line; the columns of a SELECT / SET and the rows of VALUES one under another when there are several; AND / OR under WHERE / HAVING / ON;
  joins on their own lines; CASE split when it is not inside parentheses; subqueries indented; a blank line between statements. Reserved words and function names in capitals; comments, strings, names,
  `{{TABLE:...}}` and `%(name)s` stay as typed.
- Safety: the result is read back and compared word by word with the original; at any difference nothing changes and a message says so. Refused too: an unclosed string / comment, a script with DELIMITER,
  a result longer than the box allows.
- Always the whole text (a selection can start in the middle of a string). Greyed out in a read-only or empty box.
- `PreserveTextUndo` is now on by default (before: only «Interogări pe baze»), so Ctrl+Z brings the old text back on every page.

A column without an alias changes its name in the result (`count(*)` becomes `COUNT(*)`).

## Files touched

`src/KBot.Controls/RichText/KBotSqlFormatter.vb` (new), `KBotSqlBox.vb` (`KBot.Controls.vbproj` 1.86.21.0, not bumped again).

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 errors (2 warnings in `ApplicationSqlParameters.vb`, not touched here). Nothing run, nothing seen on screen.

## Unverified / deferred

- The layout itself has not been run on any query.
