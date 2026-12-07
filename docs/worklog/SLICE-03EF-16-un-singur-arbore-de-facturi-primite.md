# SLICE 03EF-16 — one tree of the received invoices, `EFacturaTree` (07.12.2026)

## What changed and why

Operator request: one control «EFacturaTree» used everywhere, holding what both zones had, one sending view, and the page «Trimite la Vercon» as a simplified copy of the
section «Trimite la Vercon» of the received invoices.

Operator decisions (07.12.2026): the page has the whole header menu of the received invoices, no option written twice; with «Trimite la Vercon» on screen the month grouping is
month > supplier > invoice; the tick boxes of «Contări» were not verified by the operator before this slice.

How:
- New user control `EFactura/Views/Tree/EFacturaTree`: reads the list, filters, grouping, search, footer count, «Actualizează» (ANAF), the menu of an invoice, and the tick boxes
  of «Contări», «Recepții» and «Trimite la Vercon» (`EFacturaTickMode`). It lives in KBot.App (it uses the API and the domain, which KBot.Controls may not).
- `FacturiCumparareView` holds that control and keeps only what is beside the tree. Its public members are unchanged.
- `VerconForm` = `EFacturaTree` + `VerconTrimitereView` + a notice. No tree or sending code of its own.
- `IVerconHost` is implemented by the tree only.
- Credit notes (operator, 07.12.2026): they get a tick and are in the filter «netrimise», as the server already allows (VC14-05). Before, the client left them out. Only zero-value
  invoices stay without a tick.
- The tree sets `CheckBoxes` for every tick mode, so «Contări» now turns the boxes on (before, nothing in the code did).

What the ribbon page does differently now: starts grouped by supplier with «fără operații în AVACONT» (as the received invoices do); lists every invoice of the year (zero values
without a tick); footer «Actualizează» and invoice count instead of the TOTAL sum and the line «N facturi bifate»; right-click menu without «Adaugă operații contabile»;
a press on «Toate facturile» does nothing (the page has no list).

## Files touched

- New: `EFactura/Views/Tree/EFacturaTree.vb`, `.Build.vb`, `.Menu.vb`, `.Sync.vb`, `.Ticks.vb`, `.Vercon.vb`, `.Designer.vb`
- Removed: `FacturiCumparareView.Vercon.vb`
- `FacturiCumparareView.vb`, `.Contare.vb`, `.Receptii.vb`, `.RecepArbore.vb`, `.Lista.vb`, `.Access.vb`, `.Designer.vb`
- `EFactura/Forms/VerconForm.vb`, `VerconForm.Designer.vb`
- `KBot.App.vbproj`
- `EFactura/Views/Vercon/VerconSendings.vb`
- Help: `contabil/efactura/index.md`, `tutorials/efactura-trimite-la-vercon.md`
- No server file.

## Test results

`dotnet build KBot.sln`: 0 warnings, 0 errors. No tests run (house rule). Nothing was run or seen on screen.

## Left unverified or deferred

- Everything on screen: the received invoices (all views: ticks, filters, menus, «Actualizează», «Preia» / «Trimite» Access, the list), the «E-Factura» view of an angajament, the
  ribbon page and its tutorial.
- Sending a credit note from K-BOT was never tried: the lines grid, the sums under it and the take-over in Vercon.
- Seen while reading, kept as it was: the «E-Factura» view of an angajament gets the defaults of the window (grouped by supplier, only without operations), because
  `Initialize` runs before `AngajamentView = True`.
- In «Recepții» the header menu has both «Arată facturile fără recepții» and «Afișare facturi fără recepții» (as before).
- The 03EF-16 help change has no 0000 sub-slice yet; `help-version.txt` already holds 2026-12-07.
