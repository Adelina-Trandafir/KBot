# PLAN RBB0 - default editing and transfer buttons in KBotRibbon

Operator request, 14.12.2026. Slice family **RBB** (custom ribbon), first sub-slice **RBB0-01**.

## Decisions

- Two groups in the ribbon, **EDITARE** (Adaugare, Modificare, Salvare, Renunta) and **Import / Export**.
- The buttons live in a designer-editable collection of the ribbon (`ExtraRightGroups`): position, icon, caption,
  tooltip and shortcut are all set in the designer. The only fixed thing in code is the list of actions.
- Shortcuts: Inchide Ctrl+W, Adaugare Ctrl+N, Modificare Ctrl+M, Salvare Ctrl+S, Renunta Ctrl+Q, Import Ctrl+O,
  Export Ctrl+E. A shortcut works only while its button is visible and enabled.
- Where a page has ONE button of a kind, it becomes the default one. Where it has two of the same kind:
  Salarii in operations mode - «Adauga document» is the default, «Stat nou» keeps its own button;
  Transport cadre - «Adauga luna» is the default, «Persoana noua» keeps its own button.
- The windows decide which buttons show and listen to the events raised for them.
- Buttons inside dialogs move in a later step, not here.

## Design

- `KBot.Controls/Ribbon`: enum `KBotRibbonAction`; `KBotRibbonButton.Action` and `.ShortcutKeys`;
  `KBotRibbon.Shortcuts.vb` (keyboard filter, `ShortcutScope`, shortcut written after the tooltip title).
- `KBot.App/Views/Comune/ViewRibbonActions.vb`: the object a window owns. It asks the window how each action looks
  (`QueryState`) and raises `AddClicked`, `ModifyClicked`, `SaveClicked`, `DiscardClicked`, `ImportClicked`,
  `ExportClicked`. `IRibbonActionsView` exposes it to the main window.
- `AvacontMain`: shows the default buttons from the window on screen and hands the click to it.
- A window that hosts pages hands over the actions of the page on screen.

## Windows moved

Parteneri, Contari (facturi primite), Sabloane, Dispozitii bugetare, OP cod de bare, Operatii contabile
(diverse, facturi si plati, salarii, burse), Clasificatii, Stat burse, Transport cadre, Modificare operatii,
Rezervari, editor DDF, editor ordonantare, Setari unitate, Jurnal activitate, Plan de conturi.

## Also

- Help: tutorials that point at the old ribbon keys, and the topics that name the old captions.
- No tests (operator rule); verification is a clean build.
