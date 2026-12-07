# SLICE-DGV0-10 - dragging the edge between two columns that are not the elastic one (percent grids)

Operator, 03.12.2026 (screenshot of Operatii / Burse, grid of the scholarships): "Nume titular" (the elastic column) was dragged to its minimum;
dragging the edge between "Nume copil" and "CNP" to the left then did nothing, although "Nume titular" is not touched by shrinking "Nume copil".
Operator: suspend the rule that always takes the room from the elastic column.

## What changed and why
Cause (read in the code, not run): in percent mode (AV02-05) an edge right of the elastic column resized the column on ITS RIGHT (CNP grew as the
mouse went left) and took the room from the elastic column. With the elastic column at its Width the room was 0, so nothing moved.

Now an edge between two columns that are NOT the elastic one (both visible, the right one `Resizable`) moves width from one to the other:
the column on the left of the edge grows as the mouse goes right, the other shrinks by the same amount. Their sum is fixed at the start of the
drag (`_resizePairTotalPx`, so rounding cannot drift); the drag stops only at the `MinWidth` / `MaxWidth` of the two. The elastic column is not
touched. A percent column gets its new percent from the same base; a pixel column is written in `Width`, and then the other percent columns get
percentages that keep their width on screen (as before).

Unchanged: an edge with the elastic column on a side (left of the elastic column: the left column resizes; at or right of it: the right column
resizes, mouse counts backwards, room from the elastic column); the right edge of the last column; grids without percent widths.

## Files touched
- `src/KBot.Controls/DataView/KBotDataView.PercentWidths.vb` (`PairPartnerOf`, `ResizePairInPercentMode`, `PercentResizeColumn`, `BeginPercentResize`, header comment)
- `src/KBot.Controls/DataView/KBotDataView.Input.vb` (`EndColumnResize` clears the partner)
- `src/KBot.Controls/KBot.Controls.vbproj` (FileVersion 1.85.17.0)

## Test results
`dotnet build src/KBot.Controls/KBot.Controls.vbproj`: 0 warnings, 0 errors. No tests run.

## Unverified / deferred
- Not run, not seen on screen: Copil<->CNP on Burse with "Nume titular" at its minimum; a pair of a pixel column and a percent column; a pair
  with `MaxWidth` set; 125 % / 150 %.
- Help: no change. The existing sentence of the tours («Tragi de marginea dintre doua titluri ca sa largesti sau sa ingustezi o coloana») stays true.
