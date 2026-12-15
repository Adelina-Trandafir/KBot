# SLICE-DGV0-18: groups ordered by the column's sort key

14.12.2026. Asked by Adelina: the classes of «Stat burse», grouped, stood as text (IX before V).

## What changed

`KBotDataView`: a group level on a column with a `SortKeySelector` orders its groups by that key, then by the displayed text;
the groups still break on the displayed text. A level with a `KeyPattern` or a `DatePart` is ordered as before. No other grid
sets a `SortKeySelector`, so no other grid changes.

Files: `KBotDataView.Filtering.vb`, `KBotDataColumn.vb` (XML doc), `KBotDataView.md`.

## Checks

`dotnet build src/KBot.App/KBot.App.vbproj -o <scratch folder>`: 0 warnings, 0 errors. Not seen on screen.
