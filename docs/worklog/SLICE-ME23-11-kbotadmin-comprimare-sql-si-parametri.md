# SLICE-ME23-11 - KBotSqlBox: «Comprimă SQL» si parametrii K-BOT

## What changed and why

Adelina, 16.12.2026: a minifier too, and both must know our own parameters, not only SQL (`{{COMMON_DB}}`...).

- «Comprimă SQL» (third row of the right-click menu, `KBotSqlBox.MinifySql()`): the text on one line; comments removed (executable comments `/*!` and hints `/*+` stay); spaces dropped beside commas,
  `(` `)`, `;` and comparisons, except the one before `(`. Same safety as formatting: read back and compared word by word, refused on unclosed text or DELIMITER, one Ctrl+Z.
- Parameters are one list, `KBotSqlBox.ParameterPattern`, used by the colouring and by both rewrites: `{{...}}` with anything inside (the application catalogue writes `{{` + Python expression + `}}`),
  `{name}`, `%(name)s`, `%s`, `%d`, `:name` (`?` needs nothing). Each is one piece: never split, capitalised or spaced.
- Fixes a defect of ME23-10, found while doing this: `{where}` / `{order}` were read as SQL words, so formatting could put a line break inside the braces.
  A word glued to a parameter (`{prefix}order`) is now a name too.

## Files touched

`src/KBot.Controls/RichText/KBotSqlFormatter.vb`, `KBotSqlBox.vb`.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 errors (2 warnings, not from these files). Nothing run, nothing seen on screen.

## Unverified / deferred

- Neither rewrite has been run on a query.
