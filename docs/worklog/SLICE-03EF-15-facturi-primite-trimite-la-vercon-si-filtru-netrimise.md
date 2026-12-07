# SLICE 03EF-15 — «Trimite la Vercon» in the received invoices + filter «netrimise in VERCON» (07.12.2026)

## What changed and why

Operator request: one more option in the header menu of the tree of the received invoices («Afișare facturi netrimise în VERCON»), and the view of «Trimite la Vercon», with its options, among the views of the same window.

Operator decisions (07.12.2026):
- «netrimisă» = can be sent and is not with VERCON now: never sent, returned or withdrawn. Credit notes and zero-value invoices are left out (credit notes are included since 03EF-16).
- The filter belongs to the one-choice group of the other «Afișare» options.
- In the new view the invoices are chosen with ticks in the tree, as in the page (one supplier at a time, sent ones ticked and locked, click shows them read-only).
- The ribbon page «Trimite la Vercon» stays; both places use the same code.

How:
- The right side of `VerconForm` moved to the user control `VerconTrimitereView` (lines, accounts, note, send, take back). The window that holds the tree implements `IVerconHost`.
- What became of the invoices in VERCON (states and their words) moved to `VerconSendings`.
- `FacturiCumparareView` hosts the view as the page `vercon` of the bar (hidden in the view of an angajament). While it is on screen the tree has the ticks; leaving it puts the tree back.
- The filter reads the sendings with the list and again when it is chosen. When they cannot be read, the filter lists nothing and says why.
- One difference from the ribbon page: in the received invoices, ticking or unticking a supplier does not take the tick off its sent (locked) invoices.

## Files touched

- New: `EFactura/Views/Vercon/VerconTrimitereView.vb`, `.Write.vb`, `.Designer.vb`, `IVerconHost.vb`, `VerconSendings.vb`
- New: `EFactura/Views/FacturiCumparare/FacturiCumparareView.Vercon.vb`
- `EFactura/Forms/VerconForm.vb`, `VerconForm.Designer.vb`
- `EFactura/Views/FacturiCumparare/FacturiCumparareView.vb`, `.Contare.vb`, `FacturiCumparareDetaliiView.vb`, `.Designer.vb`
- `KBot.App.vbproj`
- Help (0000-213): `HelpContent/contabil/efactura/index.md`
- No server file.

## Test results

`dotnet build src\KBot.App` : 0 warnings, 0 errors. No tests run (house rule). Nothing was run or seen on screen.

## Left unverified or deferred

- Everything on screen: the new page, the ticks, the filter, and the ribbon page after the split (its code was moved, not run).
- The tutorial «Trimite la Vercon» now points at the controls in `VerconTrimitereView` (changed with 0000-213); not played.
- Seen while reading, not changed: `FacturiCumparareView` never sets `tree.CheckBoxes = True` for «Contări», and the tree draws a tick box only when it is True (`AdvancedTreeControl.NodeHasCheckControl`). To check on screen.
