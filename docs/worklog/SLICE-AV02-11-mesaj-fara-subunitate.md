# SLICE-AV02-11 — «Operații contabile»: why there is no subunit

## What changed and why
The four pages said «Sursa/Sectorul ales nu are nicio subunitate» for four different causes, about a selector that is not
shown, and the «Burse» one covered the page switch (old title and old page behind the box). Now the window warns once,
after it is on screen, with the cause: no subunit at all / none active on the window's source (named, with the existing
ones listed) / several on the source, pick one / the list was not read. The pages stay empty and silent. A subunit list
that was never read is asked for again at the next opening.

## Files touched
- `src/KBot.App/Avacont/IntroducereDate/Operatii/OperatiiSabloaneForm.Subunitate.vb` (new), `KBot.App.vbproj`
- `OperatiiSabloaneForm.vb` (summary line), `KbotForm.Operatii.vb`
- `OperatiiDiversePage.vb`, `FacturiPlatiPage.vb`, `SalariiPage.vb`, `BursePage.vb`
- help: `contabil/nomenclatoare/operatii.md` (0000-235)

## Test results
`KBot.App` compiles, 0 errors, 0 warnings (into a scratch folder: the app was running). Not run, not seen on screen.

## Left unverified / deferred
Which of the four causes the operator's unit has. The other status lines of the pages are untouched.
