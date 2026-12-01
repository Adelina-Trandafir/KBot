# Plan - column widths in percent in `KBotDataView`

Operator, 28.11.2026. Replaces `ShrinkColumnsToFit`: with it, a width set by dragging does not last. Progress is NOT kept here (see the
status of the slice that does each step; the mode and the trial grid are AV02-05 / DGV0-05..07).

## Rules (agreed with the operator)

- A column has a percent with two decimals (`WidthPercent`, e.g. 13.33) OR a pixel width (`Width`); the unused one is -1. One percent column
  puts the grid in this mode.
- Elastic column = the fill column, else the last visible column. It has its `Width` plus what is left, never under its `Width`.
- Base (100 %) = available width - pixel columns - the `Width` of the elastic column. A percent column = its percent of the base, never
  under its `MinWidth`; the elastic column gets, on top of its `Width`, the rest up to 100. The percentages cannot be set above 100 together.
- Pixel columns: dates, tick boxes, state icons, amounts.
- Dragging: the room comes from the elastic column and the drag stops at its `Width`; nothing is hidden while dragging.
- Too small a window: horizontal scrollbar; only `AutoHide` columns are dropped.
- The Visual Studio designer shows the percent layout and lists the columns with their widths.

## Steps

1. The mode in the control and the trial on «Modificare operatii».
2. After the operator's trial: percentages on the other grids.
3. Remove `ShrinkColumnsToFit` (and what only it uses) once no grid depends on it.

## Open

- Whether dragged widths are remembered after the window closes (separate decision).
