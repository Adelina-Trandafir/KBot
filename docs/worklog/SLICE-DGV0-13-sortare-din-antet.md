# SLICE-DGV0-13 - sorting from the grid header (click, Shift+click, sort pictures)

Operator, 06.12.2026: a click on a column header sorts by that column; click again = other direction; click again = no sort.
Shift+click adds the column to the sort; the second one keeps it but flips its direction; the third takes it out of the sort.
Sorted columns show a sort picture (four PNGs from `Surse/ICONS`), with a switch on the grid between letter pictures and bar pictures.
Follow-up in the same turn: the pictures are 14x14 px (first asked 16x16), at the far left of the cell and the size is an editable parameter in the designer.

## What changed and why
- The grid keeps a LIST of sort columns (`KBotSortColumn`: key + direction, main key first) instead of one key. `SortView` compares the group
  keys first, then every sort column in order, then the model index (stable). `SortColumnKey` / `SortDirection` still answer for the MAIN
  column, so the hosts that read them (`ModificareOperatiiForm`, ribbon) keep working; they persist only the main column.
- New API: `SortColumns` (copy), `ApplySortColumns(list)` (unknown key or a column twice = `ArgumentException`), `ToggleColumnSort(key, extend)`
  (what a header click does). `ApplySort(key, dir)` is unchanged for callers: it still replaces the whole sort with one column (a group-key
  column still flips its group level).
- Header click (`KBotDataView.HeaderSort.vb`): a left press on a header cell body arms the sort; the release on the SAME column sorts (a press on
  an icon, a resize edge or a group cell arms nothing, so the funnel click no longer sorts too). Plain click: none -> ascending -> descending -> none
  (on a column while the sort has other columns: starts over with this one, ascending). Shift+click: add at the end -> flip in place -> remove.
  A grouped column has no «none» state: the click only flips its group level. `HeaderClick` is still raised as before.
- `KBotDataColumn.AllowSort` (default True): off for the tick-all column of `SalariiDocumentForm` (its header click ticks every row; designer line
  `colNouAles.AllowSort = False`). Button and ProgressBar columns never sort.
- Sort picture: `KBotDataView.SortIconStyle` = `LetterSortIcons` (default) / `BarSortIcons`; `KBotDataView.SortIconSize` = 14x14 logical px
  by default, editable in the designer (`ShouldSerialize`/`Reset`, scaled with the screen). Drawn at the far left of the cell (after the column's own left
  icon, if any) when it fits whole (`ComputeHeaderCellLayout` got an optional `sortSize`, `HeaderCellLayout.SortIcon`). It takes NO room from the title
  (operator, 06.12.2026): the title keeps its place, a centred title stays centred; where they overlap the picture wins and the title is cut there
  (`DrawHeaderCell` excludes the strip up to the picture from the text clip). No change to the measuring pass or the funnel slide. A grouped column
  shows its level's direction.
- Hover (operator, 06.12.2026): a header cell that sorts on click gets a wash of the theme accent (`_cHeaderHover`, set in `ApplyTheme` in `KBotDataView.Theming.vb`, alpha 40) while the mouse is over it (`HeaderCellHoverColor`,
  none in the designer, while an edge is dragged, or on a group cell / a column that does not sort). `SetHotHeaderCell` now always
  repaints the header band.
- The funnel of a filtered column uses the «sorted and filtered» image when the column is anywhere in the sort order (was: only the main column).
  The column menu's check mark follows the column's own place in the sort order.
- The four PNGs are copied (ASCII names) to `src/KBot.Controls/Resources/header_sort_{letters,bars}_{asc,desc}.png`, listed in `Resources.resx` and
  `Resources.Designer.vb`. Controls FileVersion 1.86.2.0.

## Files touched
`src/KBot.Controls/DataView/`: `KBotSortColumn.vb` (new), `KBotSortIconStyle.vb` (new), `KBotDataView.HeaderSort.vb` (new), `KBotDataView.Filtering.vb`,
`KBotDataView.HeaderIcons.vb`, `KBotDataView.HeaderReveal.vb`, `KBotDataView.FilterIcon.vb`, `KBotDataView.Input.vb`, `KBotDataColumn.vb`;
`src/KBot.Controls/Resources.resx`, `Resources.Designer.vb`, `Resources/header_sort_*.png` (4), `KBot.Controls.vbproj`;
`src/KBot.App/Avacont/IntroducereDate/Salarii/Views/SalariiDocumentForm.Designer.vb`, `src/KBot.App/Avacont/ModificareDate/Operatii/Views/ModificareOperatiiForm.Designer.vb` (`SortIconStyle = BarSortIcons`, kept by the operator); help: see `SLICE-0000-210-ajutor-sortare-din-antet.md`.

## Test results
`dotnet build` of KBot.Controls and KBot.App: 0 warnings, 0 errors. No tests run. The operator ran the app and checked the result by eye on
«Modificare Operatii» (06.12.2026): the click cycle, the pictures (`BarSortIcons`), the title staying centred, the hover colour: OK. Closed.

## Unverified / deferred
- Not seen on other grids, at 125 / 150 %, with frozen columns, on grouped grids, on a dark theme, or with `SortIconSize` changed.
- Every grid now sorts on a header click. A grid where row order matters while editing (draft row) will reorder on click; the draft row stays last.
- Hosts that persist the sort (`ModificareOperatiiForm`) keep only the main column; the column menu's «Sorteaza» replaces a multi-column sort with one column. Keys are not numbered on screen (the operator said: not for now).
- `KBot.App` FileVersion not bumped (the project file already holds other uncommitted changes).
