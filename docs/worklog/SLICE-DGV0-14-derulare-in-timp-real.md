# SLICE-DGV0-14 - the list follows the scroll bar live, with «Inregistrarea n / t»

Operator, 06.12.2026: in a grid, scrolling a list updates the vertical position only when the scroll ENDS (wheel or thumb drag), which is ugly
and counter-intuitive. Wanted: the position follows in real time, and shows «Inregistrarea {n} / {t}», n = the row at the top (the first under
the header), t = the rows that are visible (pass the filters).

## What changed and why
- **Live repaint.** `OnScrollValueChanged` (`KBotDataView.Layout.vb`) only called `Invalidate()`, which queues a WM_PAINT; Windows serves that
  only when no input message is waiting, so a drag or a run of wheel notches keeps it waiting until the input stops. Now it calls
  `PaintScrollNow` (`Update()` on the grid, then on the bar that moved, so the thumb is current too). Skipped inside a layout pass
  (`_inLayout`) and under `BeginUpdate`. Applies to both bars (the horizontal one went through the same handler).
  **Cause found by reading the code, not reproduced in a running application.**
- **The label.** New partial `KBotDataView.ScrollHint.vb`: the grid paints a small panel at the top right of the body (left of the bar, under
  the header), text «Înregistrarea n / t». n = `ViewPosition + 1` of the first data band at or below the top (a group header on top is skipped;
  only footers left = the last row); t = `ViewCount()` (rows after filters). Colours from the theme (footer band back/text, header accent line).
  Shown only for the operator's scrolling: thumb drag, arrows, rail (`KBotScrollBar.IsInteracting`, new) and vertical wheel
  (`_wheelScrolling`), never for `EnsureVisible` / reloads. Hidden 800 ms after the last step (one `Timer` in the grid's components; it keeps
  waiting while the mouse still holds the bar).
- `KBotScrollBar`: `IsInteracting` = thumb being dragged, or left button held on an arrow / the rail.
- `OnPaint` draws the label last, under the border.

## Files touched
- `src/KBot.Controls/DataView/KBotDataView.ScrollHint.vb` (new; `<Compile Update>` in the vbproj)
- `src/KBot.Controls/DataView/KBotDataView.Layout.vb`, `KBotDataView.Painting.vb`
- `src/KBot.Controls/Scroll/KBotScrollBar.vb`
- `src/KBot.Controls/KBot.Controls.vbproj` (FileVersion 1.86.3.0)
- Help: `contabil/liste.md`, see `SLICE-0000-211-ajutor-derularea-listei.md`.

## Test results
`dotnet build src/KBot.Controls/KBot.Controls.vbproj`: 0 warnings, 0 errors. No tests run (operator rule).

## Unverified / deferred
- Not run, not seen on screen: wheel, thumb drag, arrows, rail on a long grid; a grouped grid (top row a group header); a filtered grid (t);
  label position with the horizontal bar visible, 125 %/150 % DPI, dark theme.
- If the list still lags after this, the cost is in `DrawRows` itself (each step is now painted synchronously); to be measured on a grid with
  many rows.
- Label panel is square, no animation (the fade is a plain disappearance).
