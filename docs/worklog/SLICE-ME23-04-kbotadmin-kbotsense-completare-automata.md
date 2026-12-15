# SLICE-ME23-04 - KBotSense: completare automata in editorul SQL

## What changed and why

New control `KBotSense` (`src/KBot.Controls/Sense/`), a component attached to an editor (`Editor` = `KBotSqlBox` or any `RichTextBox`). It knows nothing about SQL: it asks the host (`SenseRequested`) for the rows and the part of the text they replace,
shows them in a window that never takes the focus (`KBotSenseWindow`, `WS_EX_NOACTIVATE`, own paint: kind letter T / C / K, name, detail dimmed on the right, wheel + thin bar when there are more rows than `MaxRows`) and writes the chosen row with `KBotSqlBox.ReplaceSelectionAsEdit` (one step of Ctrl+Z).
Built on the skeleton of `KBotDropDownMenu` / `KBotMenuWindow` (window that never activates, theme palette, logical pixels), NOT reusing nor changing them (decision of Adelina, 10.12.2026). It replaces the idea of the earlier attempt in ForexeBot (`WorkflowEditorForm.Autocomplete.vb`):
a list inside the form (cut by its panel), triggered only by `<` and space, closed by a `_typingInProgress` flag, the whole text copied on each key, a private undo stack.

Keys with the list open: Up / Down / PageUp / PageDown move; Enter or Tab or a click choose; Esc closes; Left / Right / Home / End, any Ctrl or Alt key, a click in the editor, losing the focus, scrolling the editor, moving or resizing the form, hiding the page close it. Any other key goes to the editor and the list filters as you type. Ctrl+Space opens it.
It opens by itself `Delay` (120 ms) after typing when the host has rows; a change of colour of `KBotSqlBox` raises `TextChanged` too but the text is the same, so it is ignored (Esc is not undone by the next colouring).

Language side in KBotAdmin: `KBotAdmin/Core/SqlSense.vb`. Tokenizer (words, names in backticks, strings, comments, symbols, depth of parentheses). Nothing inside a comment or a string. The statement is the one between `;` around the caret.
- `tabel.|` or `alias.|`: the columns (type and PK on the right). The alias is read from `FROM` / `JOIN` / the comma list of the same statement, also when it stands after the caret (`SELECT d.| FROM FX_DDF AS d`). A name used twice, a table not in SURSA, a CTE name or a subquery give no columns.
- after `FROM`, `JOIN` or a comma of the `FROM` list: the tables of SURSA (number of columns on the right).
- Ctrl+Space elsewhere: the columns of the tables of the statement, written qualified (`alias.col`), and (from the first letter) the common words of SQL.
Filter: names that start with what is typed first, then names that hold it. Names that are not plain are written in backticks. The tables are the ones the tree of SURSA already read from the dump (`MultiQueryView.Source.vb` feeds `SqlSense.SetTables`); no dump = only the words of SQL.

## Files touched

New: `src/KBot.Controls/Sense/KBotSense.vb`, `KBotSenseWindow.vb`, `KBotSenseItem.vb`, `KBotSenseRequestEventArgs.vb`; `KBotAdmin/Core/SqlSense.vb`.
Changed: `KBotAdmin/Views/MultiQueryView.Designer.vb` (`sense`), `MultiQueryView.Source.vb` (feeds the tables, `Sense_SenseRequested`), `KBot.Controls.vbproj` (1.86.12.0), `KBotAdmin.vbproj` (1.2.0.29), `KBotAdmin/README.md`.
Also in this session (ME23-02): the lost colours of `KBotSqlBox` with `PreserveTextUndo` (see its worklog).

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 warnings, 0 errors. Nothing run, nothing seen on screen.

## Unverified / deferred

- Not seen on screen: the placement under the caret, the keys, the paint in the three themes, the scroll bar, the filtering while typing.
- Not covered on purpose: a source that is a subquery or a CTE gets no columns; `schema.table` is not read; suggestions inside `ON a.x = b.` work (the aliases of the whole statement are read), columns of a `USING (...)` do not get a special treatment.
- The window is not shown at the hand-made places of the earlier attempt (no `ListBox` in the form).
