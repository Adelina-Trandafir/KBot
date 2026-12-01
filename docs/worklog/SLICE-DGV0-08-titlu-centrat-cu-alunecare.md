# SLICE-DGV0-08 - header title centred on the whole cell, sliding aside for the funnel

**CLOSED 28.11.2026** (operator saw it: works well).

Operator, 28.11.2026: the header text centred whatever the icon's room, moving left on hover to make room for the icon, with an ellipsis
when it does not fit; if not heavy for the application, a small slide with the icon fading in and out.

## What changed and why
- Every `KBotDataView` (`KBotDataView.HeaderReveal.vb`): while the funnel is hidden the title uses the whole cell; when it shows (hover,
  filtered or grouped column, open menu, guided tour) the title makes room, moving only as much as it must, and ends in an ellipsis if it
  does not fit.
- 150 ms slide of the title and fade of the funnel (and of its hover plate and the group glyph). One timer per grid (`revealTimer`),
  running only during a change; it repaints only the header band, and `OnPaint` skips rows and footer for such a repaint.
- No animation in the designer, in a Remote Desktop session, with the Windows visual effects off, or with `FilterIconVisibility = Always`.
- Unchanged: the funnel's place and hit area, the header height, the width measured by auto-size (they still count the funnel); columns
  with a `HeaderRightIcon`; multi-line titles take the narrow room at once, without sliding.

## Files touched
- `src/KBot.Controls/DataView/`: `KBotDataView.HeaderReveal.vb` (new), `KBotDataView.Painting.vb`, `KBotDataView.FilterIcon.vb`,
  `KBotDataView.Designer.vb`, `KBotDataView.md`
- `src/KBot.Controls/KBot.Controls.vbproj` (FileVersion 1.85.15.0)

## Test results
`dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. No tests run. Operator saw it on screen: works well.

## Unverified / deferred
- The cost of the animation is not measured. Not reported one by one: the designer, Remote Desktop, the Dark scheme.
- No help text added: `contabil/liste.md` («Capul tabelului») says when the funnel appears, which still holds.
