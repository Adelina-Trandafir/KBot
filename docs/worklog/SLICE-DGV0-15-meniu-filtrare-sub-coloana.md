# SLICE-DGV0-15 - the column filter menu hangs from its column and replaces the header

Closed 07.12.2026 (operator, 06-07.12.2026: «merge, am testat. inchide subslice-ul asta»). Shared control: applies to every grid.

## Final behaviour
- **Place and width:** left edge = the column's left edge; width = `max(340 px, column width)`, 340 = the designer's width, **not** dpi-scaled; too
  close to the right edge of the screen, the menu slides left. It unrolls downward (150 ms, ease-out; none when it does not fit down the screen).
  Corners are square. A column that is not drawn keeps the old placement under the funnel.
- **Column that can group:** the menu starts at the header's top and covers it. Its top is a header strip painted by the grid
  (`KBotDataView.PaintMenuHeader`): the header's fill and baseline (theme-aware, repainted on a scheme switch), the column's caption exactly where the
  grid writes it (cell = the column's own width), nothing of the next column. At the right end of the strip, a 24x24 toggle (`grouping.png`, tooltip):
  down = the grouping view, up = the filter.
- **Column that cannot group:** the menu hangs under the header, no strip. **Column that cannot filter:** opens on the grouping, toggle down and disabled.
  Neither: nothing opens.
- **Filter view:** the conditions button (icon only, tooltip) at the left of the search box; the value list; OK at bottom right; «Șterge» at bottom
  left only when the column has a filter. No «Anuleaza» (Esc closes), no nav bar, no «Sortare» (a click on the header sorts, DGV0-13).
- **`KBotButton`** gained `Image`, `IsToggleButton`, `ToggleValue`, `ToggleGroup`, `ToggleValueChanged` (`Button/KBotButton.md`).
- **`KBotThemedForm.SquareCorners`** (`Protected Friend Overridable`, default False) keeps a borderless form square.

## Traps (do not repeat)
- **Scaling means only the HEIGHT of the caption strip** (operator: «EXCLUSIV inaltimea sectiunii care tine captionul, la NIMIC altceva»). The grid already
  hands it over in device pixels. Scaling the 340 px minimum width made the menu 510 px wide at 150 %.
- **The grid draws its border LAST, over the top row of the header:** something that replaces the header starts `BorderDevicePx()` below the client top
  (`ColumnHeaderBand`), else it sits 1-2 px too high.
- **The header strip is painted, not copied:** a bitmap of the real header and a see-through window `Region` were both rejected by the operator.
- **Windows 11 rounds all four corners or none:** «only the top ones square» is not possible without a window region.
- **DevHarness playground crashed at open** (older fault, cell-border inspector of 0085-03): the constructor selects the first column before
  `cboCellBorderColor` is filled. `LoadColumnInspector` now skips the empty list.

## Files touched
- `src/KBot.Controls`: `DataView/Filter/KBotFilterPopup.vb` + `.Designer.vb`, `KBotFilterPopupFilterView.vb` + `.Designer.vb`, `IKBotFilterMenuView.vb`;
  deleted `KBotFilterPopupSortView.vb` / `.Designer.vb` / `.resx`; `DataView/KBotDataView.FilterIcon.vb`; `Button/KBotButton.vb` + `.md`; `Resources.resx`,
  `Resources.Designer.vb`, `Resources/grouping.png` (new, from `Surse/ICONS`); `KBot.Controls.vbproj` (FileVersion 1.86.10.0).
- `src/KBot.Theming`: `KBotThemedForm.vb`, `ThemeManager.vb`, `Interop/NativeMethods.vb`; `KBot.Theming.vbproj` (FileVersion 1.14.2.0).
- `src/KBot.DevHarness/Internal/DataViewPlaygroundForm.vb` + `.Designer.vb` (480 px column, «Antet pe 2 rânduri» tick box, the crash fix).
- Help: see `SLICE-0000-212-ajutor-meniu-coloana-sub-antet.md`.

## Test results
`dotnet build src/KBot.DevHarness/KBot.DevHarness.vbproj`: 0 warnings, 0 errors. No tests run. Operator tested in the application: works, and confirmed separately (07.12.2026) the three themes, 125 % / 150 %, a two-row header (the strip is
one cell over both rows) and the menu at the bottom edge of the screen.

## Unverified / deferred
- `KBotFilterEngine.SortCaption` is now unused; the popup's constructor still takes `currentSort` (the tests call it); `ToggleGroup` is not used anywhere yet.
