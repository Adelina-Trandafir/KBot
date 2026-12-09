# SLICE-AV02-16 — «Toate»: Nota manuala / Transport cadre open with a warning; Modificare operatii / Ordine de plata work without a message

09.12.2026. Operator: (1) «Nota manuala» and «Transport cadre» on «Toate» behave like «Operatii contabile» (AV02-13): warning + subunit list dropped
down in the title bar, the window opens, no values while «Toate» stays. (2) «Modificare operatii» and «Ordine de plata» work on «Toate» with no message.

## What changed and why
- New `PopupSubunitPicker.vb` (KBot.App, shared by the two windows): offers the application bar's subunits (no «Toate») on the window's own bar, warns once
  the window is shown, drops the list down (own bar, or the application's when maximised), takes the pick through `_mainBar.PickSelector` as AV02-12 does,
  then freezes the list to the chosen subunit and raises `Picked`.
- `NotaManualaForm` / `NotaManualaView` / `KbotForm.Operatii.vb`: the subunit may be Nothing; then the picker is used and the lists are read only after the pick
  (`SeteazaSubunitate` + `IncarcaDateAsync`). `NotaManualaForm.Subunitate` gives the subunit worked on (the list refresh after a save uses it).
  The old «Alegeti unitatea, subunitatea si anul» box stays only for no unit / no year / a subunit list with no choice (director).
- `NavetaCadreForm` (+ `.Ribbon.vb`, `KbotForm.TransportCadre.vb`): same; months and grids stay empty until the pick; «Persoana noua» / «Nomenclatoare» dimmed while no subunit.
- «Modificare operatii»: NO server change. On «Toate» the page reads the list of each subunit of the application's selector and puts the rows together
  (`OperatieContabila.IdSubunitate` is set by the client; rows ordered by subunit, then NC); no message. The red notice bar (`ntfMesaj`) was REMOVED from the
  form and its designer: a refusal or a failure now comes through `KBotMessage`. «Modifica operatie» opens the note on the row's subunit. Info / delete work by operation id.
- «Ordine de plata»: NO server change; `OpuriPage.ReadListAsync` reads each subunit on «Toate» and puts the lines together (newest first; a subunit that refuses is
  skipped, all refusing = the first refusal is raised). `OpuriLinie.IdSubunitate` set by the client; `OpuriPage` works with `_workSid` for details, partner invoices,
  save, print and delete, and reads classifications and partners again when the order on screen belongs to another subunit (`EnsureSubunitDataAsync`).
  `OpuriForm` has the subunit selector in its caption bar (choices of the application's bar, «Toate» included); a pick goes to the application's bar and the page is
  bound again. `KbotForm.DeschideOpuri` no longer refuses. «Adauga OP» stays dimmed on «Toate», no message.
- help: `nota-manuala.md`, `transport-cadre.md`, `modificare-operatii.md`, `ordine-de-plata.md` (0000-246).

## Files touched
`OperatieContabila` (`ModificareOperatiiInfo.vb`),
`OpuriInfo.vb`, `PopupSubunitPicker.vb`, `NotaManualaForm.vb`,
`NotaManualaView.vb`, `KbotForm.Operatii.vb`, `KbotForm.Opuri.vb`, `OpuriPage.vb`, `NavetaCadreForm.vb`, `NavetaCadreForm.Ribbon.vb`, `KbotForm.TransportCadre.vb`,
`ModificareOperatiiForm.vb`, `ModificareOperatiiForm.Ribbon.vb`, four help pages.

## Test results
`KBot.App` compiles, 0 errors, 0 warnings (into a scratch folder: the app was running). No tests run, nothing seen on screen.

## Left unverified / deferred
Nothing to deploy: the server is unchanged. The list of «Modificare operatii» / «Ordine de plata» on «Toate» has no «Subunitate» column: rows of different
subunits are told apart only by their content (decide with the operator if a column is wanted). The drop-down timing and the maximised path of the two windows
were not seen on screen. «Adauga OP» on «Toate» is dimmed, not hidden (decision taken here, not asked).
