# SLICE-POP0-02 - custom popup: the submenu is a second CustomPopup

Date: 19.12.2026. Family **POP**.

## What changed and why

The «Adauga element» submenu of the CFPP editor used `KBotDropDownMenu`, a different control, so it did not look like its parent. Now a row with
`Submenu = True` and rows in `CustomPopupItem.SubItems` opens a SECOND `CustomPopup` beside it (`CustomPopup.Submenu.vb`), copying the parent's look.

- Opens on click, Enter, or Right (keyboard: first row lit). Left or Esc closes only the submenu; moving to another row of the parent closes it.
- A row picked in the submenu closes both and raises `ItemClicked` on the PARENT with that row (the host tells it by key).
- The child is OWNED by the parent (closing it hands the activation back to the parent, not to the form below); while it is up the parent ignores `Deactivate`.
  A child dismissed by a click elsewhere closes the parent too (checked after the activation messages settle, `CloseIfNotActive`).
- `Submenu = True` with empty `SubItems` keeps the old way (host opens its own menu): «Grupe» (KbotForm.Grupe.vb) and the Avacont history are not touched.
- `CfpSignatureForm.ContextMenu.vb`: `KBotDropDownMenu`, `OpenAddSubmenu`, `AddSubmenu_*` removed; the four elements are `SubItems`, handled in `ContextPopup_ItemClicked`.

## Files touched

`src/KBot.Controls/Popup/CustomPopup.Submenu.vb` (new), `CustomPopup.vb`, `CustomPopup.Input.vb`, `CustomPopupItem.vb`, `CustomPopup.md`, `KBot.Controls.vbproj`;
`src/KBot.App/Setari/Dialogs/CfpSignatureForm.ContextMenu.vb`.

## Test results

Build KBot.App: 0 errors. Tested by the operator on screen (19.12.2026). No unit tests written (rule).

## Known limits

- No open-on-hover for submenus (click / Enter / Right only).
