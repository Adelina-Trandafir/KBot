# SLICE-0000-242 — help: the new window «Ordine de plata» (OP Cod Bare)

## What changed and why
New topic `contabil/nomenclatoare/ordine-de-plata.md` (id `contabil.nomenclatoare.ordine-de-plata`, screens `OpuriForm`, `OpuriPage`), tagged with slice AV02-10: where the window opens from, the vertical bar, the page «OP Cod Bare» (details on the left, list and the three invoice views on the right) and what is not in the window yet.

## Files touched
`src/KBot.App/HelpContent/contabil/nomenclatoare/ordine-de-plata.md` (new).

## Test results
`tools\HelpCheck\Check-Help.ps1 -Coverage`: the only error naming the new file was the missing worklog of `0000-242`, which this file answers. The other errors of the run belong to older pages.

## Left unverified / deferred
No capture. The page is written from the code, not from the screen (the window was not run). Update the text when the edit sub-slices of AV02-10 land.
