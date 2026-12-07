# SLICE-DGV0-12 - grid header on two rows (group titles over neighbouring columns)

Operator, 04.12.2026 (screenshot of an Excel sheet: «Prevedere bugetara» over two columns, «Rezervari initiale» over two, and so on, on a
second header row; plain columns like «Cod indicator» take both rows). Decisions: two rows of `HeaderHeight` (adjustable, not constants),
titles centred vertically, no sort / resize on the group cell, the group title uses the alignment system that already exists.

## What changed and why
- New `KBotDataColumn.HeaderGroup` (string, default empty, designer category «K-BOT: Header»). Neighbouring VISIBLE columns with the same
  text (ordinal compare) form one group cell in an upper header row. Columns that are not neighbours do not join; a group never crosses the
  frozen / scrolled boundary (each side draws its own piece, so a title is never doubled). Hiding every column of a group removes the group.
- Band height = upper row (`HeaderHeight`, DPI scaled; only when some visible column has a group) + the lower row, which is what the single
  row measured before (`MeasureHeaderRowHeight`, the old body of `MeasureHeaderBandHeight`: `HeaderHeight` raised by multi-line titles,
  capped by `MaxHeaderHeight`). `MaxHeaderHeight` caps the lower row only. Nothing else needed to change for the rows, the bars, the
  footer: they already read `HeaderBandHeight()`. The footer still follows `HeaderHeight` (one row).
- A column with a group: its title cell is the lower row. A column without one: the whole band, title centred on it, as before. One source
  for that rectangle, `HeaderCellRect`, used by painting, the right icon, the funnel and their hit tests.
- Group title: font = `HeaderFontFor` of the first column of the group, alignment = that column's `HeaderTextAlign` (no new alignment
  property: the operator said the existing system is enough). Kept inside the part of the cell that is on screen.
- Group cell is not a column: no `HeaderClick` (no sort), no resize edge in the upper row (a grouped column's edge only in the lower row;
  an ungrouped column's edge on the whole height), no funnel hover, no title tip, no Debug width probe.
- Lines: the same inner-line pen as the columns (`_pHeaderColSep`), under the title and on the right edge of the cell. No new colour, no
  new theme property.

## Files touched
- `src/KBot.Controls/DataView/KBotDataView.HeaderTiers.vb` (new: spans, tier height, `HeaderCellRect`, `IsOnHeaderGroupCell`, painting of the group cells)
- `src/KBot.Controls/DataView/KBotDataColumn.vb` (`HeaderGroup`)
- `src/KBot.Controls/DataView/KBotDataView.Layout.vb` (band = tier + row)
- `src/KBot.Controls/DataView/KBotDataView.Painting.vb` (group pass in `DrawHeader`, title cell, separator top)
- `src/KBot.Controls/DataView/KBotDataView.Input.vb` (header click, resize edge)
- `src/KBot.Controls/DataView/KBotDataView.HeaderIcons.vb`, `KBotDataView.FilterIcon.vb`, `KBotDataView.ButtonTips.vb`, `KBotDataView.WidthProbe.vb`
- `src/KBot.Controls/KBot.Controls.vbproj` (new `<Compile Update>`, FileVersion 1.86.1.0)
- `src/KBot.Controls/DataView/KBotDataView.md`

## Test results
`dotnet build src/KBot.Controls/KBot.Controls.vbproj`: 0 warnings, 0 errors. No tests run, nothing run on screen.

## Unverified / deferred
- Not run, not seen on screen: the two rows at 100 % / 125 % / 150 %, frozen columns with a group, horizontal scroll with a group half out of
  view, a group whose columns are hidden, multi-line titles under groups, the designer surface, themes other than Classic.
- Not used yet by any grid (it needs `HeaderGroup` set on the columns of a grid). Help: no operator-visible change until a grid uses it;
  the topic of that grid is to be updated then.
- Known simplification: a multi-line title of a column WITHOUT a group is measured against the lower row, so the band can be a little taller
  than that title needs.
- Excel / clipboard export of a header was not checked for the second row.
