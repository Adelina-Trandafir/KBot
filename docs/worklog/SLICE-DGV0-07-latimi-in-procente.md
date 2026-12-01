# SLICE-DGV0-07 (with AV02-05, DGV0-05, DGV0-06) - column widths in percent in `KBotDataView`

**CLOSED 28.11.2026** (operator: satisfied). Plan for the other grids: `docs/PLANS/PLAN_DGV_LATIMI_PROCENTE.md`.

## Why
With `ShrinkColumnsToFit`, a width the operator set by dragging does not last: the grid shrinks or grows the columns back.

## Final state
**The mode** (`KBotDataView.PercentWidths.vb`): on as soon as one column has a percent; grids with none behave as before. It replaces
auto-size / fill / shrink for that grid.
- Elastic column = the fill column, else the last visible column.
- Base (100 %) = available width - pixel columns - the `Width` of the elastic column.
- A percent column = its percent of the base, never under its `MinWidth`.
- The elastic column = its `Width` PLUS what the percent columns leave of 100; never under its `Width` (or `MinWidth`, if larger). Its
  own percent is ignored.
- No room left: `AutoHide` columns are dropped (rightmost first), then the horizontal scrollbar.
- Drag: the room comes from the elastic column and stops at its `Width` (at a total of 100 a column can only be narrowed). An edge left of
  the elastic column resizes the column on its left, an edge at or right of it the column on its right; the last right edge is fixed.
  Dragging a pixel column rewrites the percentages so the percent columns keep their width on screen.

**The properties** (`KBotDataColumn`)
- `Width` and `WidthPercent` (Decimal, two decimals, 0.01..100) exclude each other: the unused one is -1. Writing one turns off the other;
  `RefreshProperties(All)` shows it at once.
- `WidthPercent = -1` turns the column back to pixels at its present width. `Width = -1` on a pixel column = `ArgumentException`.
- A percent that would take the visible percent columns above 100 = `ArgumentException`, with what is left (not checked while a column is
  not in a grid, so designer code loads).
- Read only: `PercentBaseInfo` (the base, e.g. «928 px») and `PercentTotalInfo` (taken by the percent columns, e.g. «75,46 %»).

**Designer**
- The form surface shows the percent layout, with the two figures in the lower left corner of the grid.
- The `Columns` dialog lists each column with its width (`14,00 %`, `87 px`; the elastic one `150 px`, plus `+ umplere x %` when its
  share is not 0).

**«Modificare operatii»** (`gridOperatii`; values as the operator left them): pixels Tip 40, Data 87, Suma 95, Ch / Cf / O / R 28;
percent NC 8, Doc. 12, Clasificatie 14, Fel 10, Jurn. 10, Cont debit 23, Cont credit 23 (100); fill Explicatie `Width` 150, `MinWidth` 150.

## Traps
- The elastic column's `Width` must stay out of the base: counted inside the 100 %, a total of 100 left it no room and the grid overflowed.
- In the designer the computed widths are kept in `PreviewWidthPx` and `Width` is restored: the designer saves whatever `Width` says.
- `Width` is saved through `ShouldSerializeWidth` / `ResetWidth`, not `DefaultValue`: the -1 must never be written to designer code.

## Files touched
- `src/KBot.Controls/DataView/`: `KBotDataView.PercentWidths.vb` (new), `KBotDataColumn.vb`, `KBotDataView.vb`, `KBotDataView.AutoSize.vb`,
  `KBotDataView.Input.vb`, `KBotDataView.Painting.vb`, `KBotDataView.WidthProbe.vb`, `KBotDataView.md`
- `src/KBot.Controls/KBot.Controls.vbproj` (FileVersion 1.85.14.0)
- `src/KBot.App/Avacont/ModificareDate/Operatii/Views/ModificareOperatiiForm.Designer.vb`
- `docs/PLANS/PLAN_DGV_LATIMI_PROCENTE.md` (new)

## Test results
`dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. No tests run. Operator tried it in the application and the designer.

## Unverified / deferred
- Not reported by the operator one by one: the refusal above 100, dragging a pixel column of a percent grid, the Dark scheme.
- Dragged widths are not remembered after the window closes.
- Percentages are set by hand on each grid; `ShrinkColumnsToFit` stays for the grids without them.
- A column made visible by code can take the total above 100; the grid then scrolls.
- Code reading `Width` of a percent column gets -1 (in `src` only the Debug width probe did, and it shows the percent).
- No separate window like `TableLayoutPanel`'s «Column and Row Styles»: it needs a design-time assembly on
  `Microsoft.WinForms.Designer.SDK`, avoided since slice 0025.
- No help text.
