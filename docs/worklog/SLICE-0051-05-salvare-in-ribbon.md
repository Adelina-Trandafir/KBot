# SLICE-0051-05 - the DDF editor saves from the ribbon

## What changed and why
Operator request (14.12.2026): the same as ORD0-02, for the DDF editor. The footer (`tlySubsol`, `btnRenunta`,
`btnSalveaza`) is gone; «Salveaza» is at the right end of the ribbon (group «Fundamentare», key `ddf_salveaza`), and
closing without saving is «Inchide» or the X (`FormClosed` releases the reserved numbers either way).
The action row of section A, which was moved to that footer while its page showed, now stays in the page
(`AttachActionsTo` / `DetachActions` removed).
A ribbon click does not move the focus, so the save first moves it to `navSub`; a CUAL or revision number still on its
way to the server is awaited (`_numberChange`) before the save.

## Files touched
- `src/KBot.App/DDF_EDIT/DdfEditForm.vb`, `.Designer.vb`, new `DdfEditForm.Ribbon.vb`, `DdfEditSectiuneaAPage.vb`
- `src/KBot.App/KBot.App.vbproj`, `Avacont/AvacontMain.Designer.vb`, `Avacont/AvacontMain.vb`
- help: see SLICE-0000-265

## Test results
`dotnet build src/KBot.App` - 0 warnings, 0 errors. No tests run, the screen not seen.

## Left unverified
On screen: the button and its dimmed state, section A's status row in the page, a header field or grid cell left in
editing at the moment of save, a changed CUAL followed directly by «Salveaza».
