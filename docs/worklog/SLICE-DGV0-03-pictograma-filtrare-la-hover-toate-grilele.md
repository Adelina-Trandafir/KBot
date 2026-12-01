# SLICE-DGV0-03 - the filter funnel on hover in every grid, with an icon per state

**CLOSED 28.11.2026** (operator: the look is OK; asked to close the slice). Operator: every DGV of K-BOT (KBotAdmin included) shows the filter button only on hover, a filtered column keeps it and shows another icon. Help: `SLICE-0000-190-ajutor-filtru-la-hover-toate-tabelele.md`.

## Final state
- Default of `KBotDataView.FilterIconVisibility` = `OnHoverOrFiltered`. One place covers every grid, because all of them are `KBotDataView` or inherit it. **Never set it per grid.**
- Header image (`FilterImageFor`, `KBotDataView.FilterIcon.vb`), in order:

| Column | Image (`Surse/ICONS`) | Resource |
|---|---|---|
| not filtered | the column's `ColumnFilterIcon`, else `Filter` | `filter_funnel` |
| filtered and sorted (wins over a condition) | `Table-sort-filter` | `filter_sorted` |
| filtered with a condition | `Filter-advanced` | `filter_advanced` |
| filtered by picked values | `Filter-add` | `filter_applied` |
| grouped, not filtered | drawn group glyph (DGV0-02) | - |

- A filtered column ignores its own `ColumnFilterIcon`; otherwise a column with its own image would never show that it is filtered.
- A column with no image of its own shows `Filter`; the hand-drawn funnel is removed.
- Column menu: «Operatori filtru» = `filter_advanced_24`, «Sterge Filtrul» = `filter_clear_24` (24 px copies of the 32 px sources).
- Guided tours: the `header.filter` step points at a funnel that is hidden without hover, so `SetHelpPartDemo("header.filter", True)` keeps the funnels drawn while the step is on screen.
- `KBot.Controls` FileVersion 1.85.9.0.

## Files touched
- `src/KBot.Controls/DataView/`: `KBotDataView.FilterIcon.vb`, `KBotDataView.HelpParts.vb`, `KBotDataColumn.vb`, `KBotFilterIconVisibility.vb`, `KBotDataView.md`, `Filter/KBotFilterPopupFilterView.Designer.vb`.
- `src/KBot.Controls/`: `Resources.resx`, `Resources.Designer.vb`, `KBot.Controls.vbproj`, `Resources/filter_{funnel,applied,advanced,sorted,advanced_24,clear_24}.png`.
- Per-grid `FilterIconVisibility` lines removed: `ModificareOperatiiForm.Designer.vb`, `AVC.Migrator/Views/` `AvcEfDetailsForm`, `AvcRowsForm`, `AvcTablesForm` designers.

## Test results
`dotnet build` of `KBot.App`, `KBotAdmin`, `AVC.Migrator`: 0 warnings, 0 errors. No tests run. Operator saw it on screen: OK.

## Unverified / deferred
- The operator did not say which screens were seen: the tour step and the Dark scheme are not confirmed.
- `VRC.Migrator`, `ADE.Migrator`, `KBot.Migrator`, `KBot.DevHarness` not built on their own (no change in their files).
- A test that paints the header and expects the old funnel, or a funnel without hover, would now differ.
- The old `filter_edit` / `filter_delete` resources are unused and were left in place; `Filter-delete` and `Filter-reapply` from the folder are not used.
