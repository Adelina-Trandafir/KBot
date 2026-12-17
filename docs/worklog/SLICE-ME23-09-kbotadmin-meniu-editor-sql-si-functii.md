# SLICE-ME23-09 - KBotSqlBox: meniu la click dreapta (word-wrap) si functiile SQL

## What changed and why

Adelina, 16.12.2026: a right click on empty space of the SQL editor opens a popup menu (first option: word wrap on / off), and functions were missing from the colouring (`SUBSTR` for sure).

- Menu (`KBotDropDownMenu`, built on first use): opens on a right click where there is no visible character (white space, after the end of a line, under the last line, empty box). One row, its text following the state: «Activează word-wrap» / «Dezactivează word-wrap».
  The state is not saved: every box starts with word wrap off. It is in the control, so every page with a `KBotSqlBox` has it.
- Functions: the MariaDB function names are a second list in `KBotSqlBox`, coloured only when «(» follows, so a column with the same name stays plain. The keyword list is unchanged except `CURRENT_DATE` / `CURRENT_TIMESTAMP`.
  `KBotSqlBox.SqlFunctions` is also what `SqlSense` offers with Ctrl+Space (its own short list of functions was removed).

## Files touched

`src/KBot.Controls/RichText/KBotSqlBox.vb` (+ `KBot.Controls.vbproj` 1.86.21.0); `KBotAdmin/Core/SqlSense.vb`.

No help: KBotAdmin has none.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 errors, 2 warnings, both in `ApplicationSqlParameters.vb` (not touched here). Nothing run, nothing seen on screen.

## Unverified / deferred

- To see on screen: where the menu opens, wrapping and the two scroll bars after the switch.
- Turning word wrap on or off rebuilds the native box: text and colours stay, the Ctrl+Z list starts over.
- The list of allowed functions of the VERCON report sources (`PYTHON/routes/vercon/report_query.py`) is a different one (what the server accepts, not what is coloured); `SUBSTR` was added to it in SLICE-VC08-28.
