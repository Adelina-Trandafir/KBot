# SLICE-DGV0-04 - column resizing with ShrinkColumnsToFit on

**CLOSED 28.11.2026** (operator: satisfied with the grid work of that day). Operator: with `ShrinkColumnsToFit` on, resizing columns
behaves strangely; shrinking must stop from the moment a resize starts until it ends.

## Final state (grids without percent widths)
- With `ShrinkColumnsToFit` on, the whole layout pass is suspended while a column edge is dragged. Only the dragged column changes; offsets
  and scrollbars are still recomputed. The fill column does not grow either, so a gap or the horizontal scrollbar can show until release.
- The drag ends in `EndColumnResize` (mouse up, or mouse capture lost), which runs the pass again. If the columns no longer fit, all of
  them shrink proportionally, the dragged one included.

## Traps
- A layout pass on every mouse move shrinks the dragged column too: its edge stops following the mouse.
- `RestoreAuthoredWidths` must restore drag-resized columns too (the drag is written through `Width`); skipping them shrank them further on
  every pass.
- The re-fit on release makes a drag useless on a grid wider than its window: that is what the percent mode answers
  (`SLICE-DGV0-07-latimi-in-procente.md`).

## Files touched
- `src/KBot.Controls/DataView/KBotDataView.AutoSize.vb`, `KBotDataView.Input.vb`
- `src/KBot.Controls/KBot.Controls.vbproj`

## Test results
`dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. No tests run. Operator tried it on screen.

## Unverified / deferred
- No help text (operator: not needed).
