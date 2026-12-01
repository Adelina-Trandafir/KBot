# SLICE-DGV0-09 - the search box of the column filter menu at a larger text size

Operator, 28.11.2026: at text size 110 % something happens to the search box of the filter menu (screenshot: only the corners of its bottom
outline show).

## What changed and why
Cause (read in the code, not reproduced here): the rows of the «Filtrare» tab were fixed (`ScaleAbsoluteStyles = False` and
`AutoFitToTheme = False`), while the text of the box and the air around it grow with the text size, so the inner text box covered the
bottom outline of its field.

Fix: `tlyFilter` of `KBotFilterPopupFilterView` fits its rows to their content again (`AutoFitToTheme` back to its default, True); a row
grows by what its content does not fit. The menu already takes its height from these rows.

## Files touched
- `src/KBot.Controls/DataView/Filter/KBotFilterPopupFilterView.Designer.vb`
- `src/KBot.Controls/KBot.Controls.vbproj` (FileVersion 1.85.16.0)

## Test results
`dotnet build src/KBot.Controls/KBot.Controls.vbproj`: 0 warnings, 0 errors. The `KBot.App` build could not copy its files because the
application was running (files locked by it and Visual Studio); it is to be rebuilt after closing it. No tests run.

## Unverified / deferred
- Not run, not seen on screen: the box at 100 % and 110 %, and whether the other rows of the tab (the two buttons, «(Selectează tot)»)
  grow visibly.
- The «Sortare» tab has its table fit switched off too; not changed.
