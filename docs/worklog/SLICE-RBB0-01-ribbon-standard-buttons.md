# SLICE-RBB0-01 - default editing and transfer buttons in the ribbon, with shortcuts

Date: 14.12.2026. Family **RBB** (custom ribbon). Plan: `docs/PLANS/PLAN_RBB0_RIBBON_STANDARD_BUTTONS.md`.

## What changed and why

Operator request: one set of buttons in the ribbon for add, modify, save, discard, import and export, which the windows show or hide
and listen to, with keyboard shortcuts.

- Control: `KBotRibbonAction`; `KBotRibbonButton.Action` and `.ShortcutKeys` (designer properties); `KBotRibbon.Shortcuts.vb`
  (keyboard filter, `ShortcutScope`, `ButtonAnchor`, the shortcut written after the tooltip title).
- The groups **EDITARE** and **Import / Export** are two `ExtraRightGroups` made in the designer of `AvacontMain`: captions, icons,
  order, tooltips and shortcuts are all editable there.
- Shortcuts: Inchide Ctrl+W, Adaugare Ctrl+N, Modificare Ctrl+M, Salvare Ctrl+S, Renunta Ctrl+Q, Import Ctrl+O, Export Ctrl+E.
- `Views/Comune/ViewRibbonActions.vb` + `AvacontMain.Actions.vb`: a window owns a `ViewRibbonActions`, answers `QueryState` and
  listens to the click events.
- Moved: Parteneri, Contari, Sabloane (operatii, salarii), Dispozitii bugetare, OP cod de bare, Operatii contabile (diverse, facturi
  si plati, salarii, burse), Clasificatii (cheltuieli, venituri), Stat burse, Transport cadre, Modificare operatii, Rezervari, editor
  DDF, editor ordonantare, Setari unitate, Jurnal activitate, Plan de conturi.
- Kept as their own buttons: «Stat nou» while operations are on screen, «Persoana noua», the Rezervari button for every option other
  than «Adauga rezervare», the reception action of the received invoices, all delete buttons.
- The specific tooltips moved from the designer to the windows' code (one shared button, a different sentence per window).

## Files

`src/KBot.Controls` (Ribbon/, vbproj), `src/KBot.App` (Avacont/, Views/Comune/, KBotForm/Views/, Setari/, DDF_EDIT/, ORD_EDIT/,
EFactura/, vbproj). Deleted: `DispozitiiRibbon.vb` (nothing left in it).

## Test results

`dotnet build` of KBot.App and KBotAdmin: 0 warnings, 0 errors. No tests (operator rule). The application was not run.

## Left unverified or deferred

- Nothing was tried on screen: the buttons per window, the shortcuts (also under a modal window and with the ribbon folded), the
  popups that now open under their button.
- Buttons inside dialogs move in a later step (operator, 14.12.2026).
- `Check-Help.ps1` still reports «section has no slice tag» for `tutorials/ordonantare-din-plata.md` (blank line between heading and
  tag, not from this slice).
