# SLICE-ME23-06 - KBotAdmin: butoanele barei de interogari = Query1, Query2..., cu eticheta interogarii

## What changed and why

Operator request (11.12.2026): the captions of the buttons of the bar of statements («Interogări pe baze») become `Query1`, `Query2`...; on hover a custom label shows the WHOLE query, coloured if possible, and does not disappear after a while.

- `MultiQueryView.Results.vb`: `StatementCaption` = «Query» + number (the row count left the caption; it is the footer of the label now: «N rânduri (toate bazele)», or «rânduri afectate» after a DELETE / ALTER).
  `NavQueries_HoverItemChanged` shows the label with `tipsQuery.ShowAt` and hides it with `HideNow` (also at the start of a new run). Header = «QueryN»; body = the statement. Over 6000 characters the text is cut with a note (the label must fit a screen).
- `MultiQueryView.Designer.vb`: a second `KBotToolTip`, `tipsQuery`, with `AutoPopDelay = 0` (no self-hide: it goes only when the cursor leaves the button) and `InitialDelay = 300`. The shared `tips` (buttons «Rulează», «Verifică SQL») keeps its 8 s. The tooltip of «Rulează» now also names DELETE / ALTER (it said «Doar citire»).
- `KBotSqlBox.ToRichMarkup(sql, palette)` (KBot.Controls/RichText): the text as `KBotRichText` markup, coloured by the SAME tokens and palette colours as the editor (keywords accent + bold, strings, numbers, comments, parameters, `names` bold).
- `KBotNavList.HoverItemChanged(key, itemBounds)` (new event; the bar had no per-item tooltips): raised when the hovered item changes or the cursor leaves. `KBotNavList.md` updated. No other page uses it yet.

## Files touched

`KBotAdmin/Views/MultiQueryView.vb`, `.Results.vb`, `.Designer.vb`; `src/KBot.Controls/RichText/KBotSqlBox.vb`; `src/KBot.Controls/NavList/KBotNavList.vb`, `KBotNavList.md`; status files.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj` (builds KBot.Controls too): 0 warnings, 0 errors. Nothing run, nothing seen on screen (no tests, by the operator's rule).

## Unverified / deferred

- Not seen on screen: the colours in the three themes, the width of the label for a long query (default `MaxWidth` 420 px wraps long lines; the font is that of the bar, not monospace), and that the label stays while the cursor moves between two buttons.
- The label position follows the cursor (the component places it there); the position passed to `ShowAt` is not used by it.
- A query that contains the markup words themselves (`<b>`, `<i>`, `<u>`, `<color=..>`) would be read as markup in the label.
