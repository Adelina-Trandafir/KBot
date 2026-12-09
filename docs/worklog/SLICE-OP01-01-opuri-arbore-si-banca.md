# SLICE-OP01-01 — «Ordine de plata»: the list of orders becomes a tree; new layout of the fields; the bank of each IBAN

09.12.2026. Operator (sketch + answers, 09.12.2026): in the «OP Cod Bare» page (1) the grid of orders (`gridLista`) becomes a tree on the left, grouped by month,
newest first (months and the orders of each month), with the total of every month and a root «Toate OPurile»; the header has a popup at the right with
«Grupeaza dupa furnizori» (suppliers alphabetically, their orders newest first); (2) the fields move to the right: number, date, value, explanation, the
classification (combo-tree with typing) ABOVE the row with the program / angajament / indicator, then a table payer | beneficiary (name, fiscal code, IBAN, bank);
(3) the bank comes from the IBAN: `AVACONT_COMUN.BIC` for an ordinary IBAN, `AVACONT_COMUN.CoduriBIC` for a treasury one; (4) «Modifica» and «Sterge» go on the node
of the order, and «Modifica OP» leaves the ribbon.

## What changed and why
- **Tree** (`OpuriPage.Tree.vb`, new): `treeOpuri` (`AdvancedTreeControl`) in the left panel of `splitPagina`. Root «Toate OPurile» (bold, open); months «Decembrie», «Noiembrie»…
  (newest first) with their orders «OP nr / dd.MM.yyyy» newest first (date, number, id descending); the total at the right of each row is the THIRD `~~~` part of the caption
  (slice 0126-01 mechanism). The built-in search of the tree finds an order by number/date or by beneficiary (`TreeItem.SearchExtra`). The right icon of the header opens a
  `CustomPopup` with «Grupeaza dupa furnizori» (checked while on): the same root, then suppliers alphabetically (Romanian comparer) with their total, then their orders
  newest first. A left click on an order reads its details; a right click selects it and opens a `CustomPopup` with «Modifica» and «Sterge» (the latter not on a locked order).
  Delete is the old `GridLista_ButtonClick` body, now `DeleteAsync`. The tree is disabled while an order is added or modified (as the grid was).
- **Designer** (`OpuriPage.Designer.vb`, regenerated; the blocks `tlyView`…`gridAnterior` are untouched): `splitPagina` = tree | `splitDreapta`; `splitDreapta` = `tlyDetalii`
  (3 columns, `AutoScroll` panel) over `tlyView` (nav list + the three grids of invoices). Rows of `tlyDetalii`: number / date / value; explanation; classification;
  program / angajament / indicator; `tlyParteneri` (columns label | payer | beneficiary; rows name, fiscal code, IBAN, bank). `lblCui*`/`lblIban*` removed (one label per row now).
  No header/footer property of the tree or of a grid is set (docs/rules/DGV_TREE_BANDS.md). `cmbClsf` is now a `ClasificatiiCombo` (`ClasificatiiComboFeed.FromOpuri`).
- **Bank**: server `opuri.py` — `_banca_dupa_iban` (TREZ in characters 5-8 -> `CoduriBIC` by characters 9-11; else `BIC` by characters 5-8); detail answer carries `bancaplatitor` and
  `bancabeneficiar`; new `GET /api/avacont/opuri/banca?iban=` for the account chosen while editing; the list answer carries `idpartener` (grouping). Client: `OpuriDetalii.BancaPlatitor/BancaBeneficiar`,
  `OpuriLinie.IdPartener`, `IOpuriApi.GetOpuriBancaAsync`. The page asks for the bank when the payer's classification or the beneficiary's account changes (`ShowBankAsync`).
- **Ribbon**: `OpuriRibbon.KeyModify`, the `btnOpuriModifica` button (`AvacontMain.Designer.vb`) and its entry in `AvacontMain.vb` are gone; `StateOf` lost its `k_canModify` argument.
- **Help**: `ordine-de-plata.md` rewritten for the new layout (tag `OP01-01`; no `0000-NN` number was taken for it).

## Files touched
`PYTHON/routes/avacont/introducere_date/operatii/opuri.py`; `OpuriInfo.vb` (Domain); `ApiClient.Opuri.vb`, `IOpuriApi.vb` (Api); `OpuriPage.vb`, `OpuriPage.Designer.vb`, `OpuriPage.Tree.vb` (new),
`OpuriRibbon.vb`, `ClasificatiiComboFeed.vb`, `AvacontMain.vb`, `AvacontMain.Designer.vb`, `KBot.App.vbproj` (`<Compile Update>` for the new partial); help `ordine-de-plata.md`.

## Test results
`KBot.App` builds, 0 errors, 0 warnings. `opuri.py` passes `py_compile`. No tests run, nothing seen on screen, the server was NOT touched (the operator deploys by hand).

## Left unverified / deferred
- NOT seen on screen: the layout of the right side (heights at 144 dpi were estimated; the details panel scrolls if the window is short), the tree (figures at the right, search, header popup, node menu).
- **The server must be deployed** (`opuri.py`) before the page works: the list needs `idpartener`, the detail needs the banks, `/opuri/banca` is new. Until then the bank boxes stay empty.
- The tooltip of an order node shows the beneficiary (and «Ordin blocat» when locked).
- The old width of the page's right side and the splitter distances (430 px tree, 590 px details) are first guesses.
- No tests were added or changed (rule).

---

## Second round (same day, after the operator saw the sketch)

Operator: (1) text boxes centred except the value and the explanation; (2) value to the right; (3) 4 px inner left/right padding on every text box; (4) payer and beneficiary in ONE
grid (first column = row label, then «Platitor» and «Beneficiar»); (5) the classification, the angajament code and the indicator leave the layout: a new row «Clasificatie» in the
grid, before «Cont IBAN»; on the payer the classification (tree combo), on the beneficiary the angajament codes of the partner on that classification (a list when there are
several, text when one; the indicator detected is shown with the code, as the sketch asked); (6) choosing an order in the tree fills the classification; (7) in «Platitor» only
the «Clasificatie» cell is editable, the others LOCKED, never disabled; (8) header options of the tree: «Arata beneficiari Furnizori / Burse / Salarii / Transport», exclusive,
the one in force is not offered, the default is Furnizori.

### What changed and why
- **Designer** (regenerated): `tlyDetalii` has 4 columns (number, date, value, program), then the explanation, then `gridParteneri` (`KBotDataView`: columns `eticheta`, `platitor`,
  `beneficiar`, both of the last two Combo columns with `CommitOnSelect`; rows Denumire, Cod fiscal, Clasificatie, Cont IBAN, Banca). `cmbClsf`, `txtCodAng`, `txtCodInd`, `tlyParteneri`
  and every box/combo of the old table are gone. Every `KBotTextBox` has `TextPadding (4, 0, 4, 0)` and `TextAlign` centre (value: right, explanation: left); `dtpData` has the same padding
  (the date picker has no text alignment, so it stays left).
- **Grid** (`OpuriPage.Parteneri.vb`, new): the cells are typed per ROW through `ComboItemsRequested` (lists of the beneficiary's cells: partners, codes, accounts, as `Pick` objects) and
  `ClasificatiiSettings` on the `platitor` column (the tree of the classifications opens in its Clasificatie cell). `CellFormatting.ReadOnlyCell` locks the cells that cannot be edited
  (look normal, no editor); `ReadOnlyGrid` locks everything outside add/modify. A text typed in a cell that is not a choice of the list goes back to what the cell had.
  The classification of an existing order is found by its payer IBAN (the order keeps no classification): the item whose treasury IBAN is `ContUnitate`.
  Choosing a beneficiary / a classification reads the partner again (`LoadPartnerAsync`: accounts, codes, invoices) and the bank of each IBAN comes from `/opuri/banca`.
- **Angajament code on save**: `OpuriCerere.IdLegInd` (wire `idleg`); the server (`NoteC_opuri.salveaza_op`) passes it to `cont_si_coduri` (refuses a code that is not the partner's) and,
  on a MODIFIED order, writes `CodAngajament` / `CodIndicator` when a code was chosen (until now a modified order kept its own).
- **Tip of the order** (`TZ_OPuri.Tip`, script `sql/AVACONT/IntroducereDate/Operatii/OP01_01_opuri_tip.sql`): F suppliers (default), B scholarships (structure-only script, no UPDATE, so KBotAdmin schema sync can run it; the column is NULL-able: new orders WRITE their Tip (F here, B in the scholarship flow), an old order has NULL and the list derives it (B when it sits in `Burse_Opuri`, else F); new:
  `NoteC_burse.antet_op` writes it through `creeaza_op`), S salaries, T transport (nothing writes them yet). The list answer carries `tip`; the tree builds only the kind in force
  (`_kind`, default F), the header title says which, the header popup lists the OTHER kinds («Arata beneficiari ...») and the «Grupeaza dupa furnizori» switch. An order added here is F, so
  after the save the tree goes back to Furnizori.

### Files touched (this round)
`OpuriPage.Designer.vb` (regenerated), `OpuriPage.vb`, `OpuriPage.Parteneri.vb` (new), `OpuriPage.Tree.vb`, `KBot.App.vbproj` (second `<Compile Update>`), `OpuriInfo.vb`, `ApiClient.Opuri.vb`,
`opuri.py`, `NoteC_opuri.py`, `NoteC_plati.py`, `NoteC_burse.py`, `OP01_01_opuri_tip.sql` (new), help `ordine-de-plata.md`.

### Test results
`KBot.App` builds, 0 errors, 0 warnings (into a scratch folder: K-BOT was running and locks `bin`). The four Python files pass `py_compile`. No tests run; nothing seen on screen.

### Left unverified / deferred
- **Order of deployment**: run `OP01_01_opuri_tip.sql` (one ADD COLUMN) on AVACONT_SURSA, schema sync on every unit database, THEN deploy the server. The list query reads `TZ_OPuri.Tip`; without the column it fails.
- Not seen on screen: the combo cells in the grid (tree editor in «Platitor / Clasificatie»; partner, code and account lists in «Beneficiar»), the locked look, the 4 px padding, the grid
  columns (`WidthPercent` on «Platitor» with a fill column «Beneficiar», so the two may differ by a few pixels), the height of the details area (458 px at 144 dpi).
- **Salarii and Transport are empty** until their flows write `Tip` S / T (nothing makes orders for them yet).
- The tooltips of the old boxes (e.g. «Beneficiarul nu se schimba cat timp...») are gone with the boxes; the grid has no tooltip of its own (rule).
- The code of the beneficiary is shown as «Cod (indicator Ind)»; the choice is by code, the indicator is the one of that code on the classification. Say if the sketch meant it in another place.
- The partner list shows «Denumire (CUI)» as before, so a partner can still be found by typing the fiscal code.
