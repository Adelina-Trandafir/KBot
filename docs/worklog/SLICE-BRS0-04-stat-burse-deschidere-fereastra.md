# SLICE-BRS0-04: «Stat burse» crashed on opening

14.12.2026. Reported by Adelina: `InvalidOperationException` on `SplitterDistance`, raised by
`CType(splitPagina, ISupportInitialize).EndInit()` in `BurseStatForm.InitializeComponent`.

## Cause

The designer did not suspend the parents of the `SplitContainer`. With `Dock = Fill` set, `pnlCard` (still 200x100)
shrank the splitter, so at `EndInit` it was smaller than `Panel2MinSize`. The build does not catch it.

## What changed

The same missing lines were in all four windows with a splitter: `BurseStatForm`, `BursePreluareForm`,
`BurseListaImportForm`, `BurseValoriForm` (`.Designer.vb`). `tlyMain`, `pnlCard` and the splitter with its panels are now
suspended until `EndInit`, as in `NavetaCadreForm.Designer.vb`.

No visible change, so no help change.

## Checks

`dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. The windows were not opened.
