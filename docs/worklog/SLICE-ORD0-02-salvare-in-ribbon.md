# SLICE-ORD0-02 - the ordonantare editor saves from the ribbon

## What changed and why
Operator request (14.12.2026): in the ordonantare editor, drop the exit button from the window and put the save button in
the right end of the ribbon. The footer (`tlySubsol`, `btnRenunta`, `btnSalveaza`) is gone. `OrdEditForm` implements
`IViewRibbon` (group «Ordonanțare», key `ord_salveaza`); closing without saving is «Închide» in the ribbon or the X.
A ribbon click does not move the focus, so the save first moves it to `navSub`: a grid cell or date still being typed is
written into the draft. The editor is one window, so this holds for a new ordonantare and for «Modifică ordonanțarea».

## Files touched
- `src/KBot.App/ORD_EDIT/OrdEditForm.vb`, `OrdEditForm.Designer.vb`
- `src/KBot.App/Avacont/AvacontMain.Designer.vb` (ribbon button), `AvacontMain.vb` (`ViewGroupKeys`)
- help: see SLICE-0000-264

## Test results
`dotnet build src/KBot.App` - 0 warnings, 0 errors. No tests run, the screen not seen.

## Left unverified
- On screen: the button in the ribbon, the dimmed state while saving, a cell left in editing at the moment of save.
- The DDF editor keeps its own footer (not asked).
