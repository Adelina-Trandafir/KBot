# SLICE-CC00-01 - ClasificatiiCombo: THE combo for choosing a classification

Operator, 06.12.2026: one control, `ClasificatiiCombo`, used ALWAYS where a classification is chosen. Closed 06.12.2026: the operator ran it and said it looks OK.

## What it is
A `KBotComboBox` whose list is the tree of the «Clasificatii» window (capitol > subcapitol > titlu > articol > classification), built from `ClasificatiiComboItem` objects (the control knows no domain class).
- **Opens on the current classification**: highlighted and scrolled to, its branch unfolded; no selection, no event (`HighlightCurrentOnDropDown`, on).
- **Folds**: `StartCollapsedAt` (None / Capitol / Subcapitol / Titlu / Articol).
- **Search** by code AND by name (code starts, name starts, contains; digits typed without dots find the code). A committed text resolves to ONE classification by face text, full code, name, or the only code / name that starts with it; otherwise the field goes back (`LimitToList`).
- **Text part**: `DisplayMode` = CodeOnly (default) / CodeAndName / NameOnly.
- **List look**: `IndentStep` (10 logical px per level), automatic width between `MinDropDownWidth` 240 and `MaxDropDownWidth` 480 (the box and `DropDownWidth` are still the least; while open it only grows).
- **Order**: the order of the "Clasificatii" window, or with `KeepItemOrder` the order the host gives (a branch sits where its first classification is). Every window that had an order of its own keeps it: NotaManuala (article, code, name), Burse (form, code), FacturiPlati (server's), Contari (supplier's first, article, name, code), DDF (proposed source first, the angajament's first), template lines (article, alineat, code), KE (indicators as they came).
- **"Fara clasificatie" row** (`NoneText`, `NoneTag`, `SelectNone`, `IsNoneSelected`; never found by typing) shown as pale placeholder text in the empty box that goes away on click (`NoneAsPlaceholder` + `KBotComboBox.PlaceholderInTextBox`); an empty box left by the operator = "none".
- **Preferred group** at the top (`ClasificatiiComboItem.Preferred`, `PreferredCaption`); the items stay in the tree too.
- **Select-all**: a click that gives the text box its focus, a pick and Enter select the whole text (`KBotComboBox.SelectTextOnClick`).
- `ClasificatiiComboItem.FromCode` cuts the levels from a 7-part code; a code of another shape THROWS.
- Defaults that differ from `KBotComboBox` (Editable, FindAsYouType, MaxDropDownItems 12, FitDropDownToWorkingArea, PlaceholderInTextBox, SelectTextOnClick) are shadowed with their own `DefaultValue`: a dropped control writes no property line.

## How it is built
- The behaviour is one object, `ClasificatiiComboSettings`: `ClasificatiiCombo` owns one, the grid's combo editor takes the column's while a cell of it is edited. `KBotComboBox` has a `Friend TreeSettings` (Nothing = the plain combo, unchanged). `KBotComboListRow` carries `Depth` and `HiddenBy`; `KBotComboList` indents by depth, shows a row when none of its headers is folded, measures the automatic width.
- **Grid**: `KBotDataColumn.ClasificatiiSettings` (set in code). A cell may keep something else than the item (a text, the host's object): `CellValue` (item -> cell value) and `ItemOfCell` (cell value -> item). Editing, "untouched cell stays unchanged" and row paste (`RowClipboard`) resolve against the column's list. The editor combo goes back to a plain one when the edit ends.
- **Names of the upper levels**: `ClasificatiiNamesCache` (KBot.App), one shared instance read once from the "Clasificatii" catalog, started by the first window that needs it; the shell tells it where to read from (`KbotForm.ConfigureClasificatiiNames`). Until the read ends the headers show codes only.
- `ClasificatiiComboFeed` (KBot.App) turns the domain shapes into items (the domain object stays in `Tag`).

## Where it is used
- Combos: `NotaManualaView.cmbClsf`, `BursePage.cmbClsf` (starts folded at the forms), `FacturiPlatiPage.cmbClsf`, `FacturiCumparareContarePage.cmbClsf` (supplier's classifications = preferred group).
- Grid columns (cell keeps its old value): `DdfEditSectiuneaAPage` (a `KBotComboGroupedItem`; "din angajament" = preferred), `SablonOperatiiView` (code text), `KeReceptiiView` (label; "(nealeasa)" = none row, kept as real text, only the code, no name, as decided 18.10.2026).
- NOT replaced, on purpose: `PlanContConturiView.cboClsfF` / `cboClsfE` (the functional / economic PARTS from `DefaClsfF` / `DefaClsfE`, not classifications), `DdfEditLinieAForm.cmbClasificatie` (masked text field), `CabNoteForm.cmbIndicator` (indicator).
- Bench: DevHarness, "Controls/UI", "ClasificatiiCombo - proprietati si grila (playground)" (control + property grid, which can also point at either grid column's settings, + a grid with two classification columns; made-up data).

## Files touched
- New: `src/KBot.Controls/Combo/ClasificatiiCombo.vb`, `ClasificatiiComboModels.vb`, `ClasificatiiComboSettings.vb`, `ClasificatiiComboTree.vb`, `ClasificatiiCombo.md`; `src/KBot.App/Avacont/Nomenclatoare/ClasificatiiComboFeed.vb`, `ClasificatiiNamesCache.vb`; `src/KBot.DevHarness/Internal/ClasificatiiComboPlaygroundForm.vb` + `.Designer.vb`, `src/KBot.DevHarness/Tests/ClasificatiiComboPlaygroundTest.vb`.
- Controls: `Combo/KBotComboBox.vb`, `KBotComboBox.DropDown.vb`, `KBotComboList.vb`, `KBotComboBox.md`; `DataView/KBotDataColumn.vb`, `KBotDataView.Editing.vb`, `KBotDataView.RowClipboard.vb`, `KBotDataView.md`; `CONTROLS.md`; `KBot.Controls.vbproj` (FileVersion 1.86.1.3).
- App: `Avacont/IntroducereDate/Operatii/NotaManualaView.vb` + `.Designer.vb`; `Avacont/IntroducereDate/Burse/BursePage.Salvare.vb` + `.Designer.vb`; `Avacont/IntroducereDate/Operatii/FacturiPlatiPage.vb` + `.Designer.vb`; `EFactura/Views/FacturiCumparare/FacturiCumparareContarePage.vb` + `.Designer.vb`; `DDF_EDIT/DdfEditSectiuneaAPage.vb`; `Avacont/Configurari/SablonOperatii/Views/SablonOperatiiView.vb` + `.Designer.vb`; `EFactura/Views/Receptii/KeReceptiiView.vb`, `.Lines.vb`, `.Angajamente.vb`; `KBotForm/KbotForm.vb`, `KBotForm/Navigation/KbotForm.Nomenclatoare.vb`.
- Docs: `docs/worklog/KBOT_STATUS.md`, `docs/worklog/state/KBOT_STATUS_CC00.md`. Undo: `_undo/CC00-01/` (`undo.ps1 -Preview`).

## Test results
`dotnet build` of `KBot.Controls`, `KBot.App` and `KBot.DevHarness`: 0 warnings, 0 errors. No tests (none asked). The operator ran the application and confirmed it looks OK (06.12.2026).

## Unverified / deferred
- Confirmed by the operator (06.12.2026, after running): DDF Sectiunea A, the template lines, the receptions lines (KE), the booking page (Contari), the harness, scaling at 125 / 150 %.
- NOT looked at: a plain combo column of a grid, the group-header combo of the grid and the combos with grouped items (Vercon accounts, Parteneri balances): they share the list window and the grid editor that this slice changed, and should behave as before.
- The catalog read behind `ClasificatiiNamesCache` was not checked: if it fails (log: `ClasificatiiNamesCache.EnsureLoaded`) the headers show codes only.
- No Left / Right keys to fold / unfold (Enter on a header and the click do it).
- Help: nothing to record (operator, 06.12.2026: the windows were meant to work like this from the start).

## Traps
- A K-BOT that is running locks `src\KBot.App\bin\Debug\net8.0-windows\*.dll`: the build then ends with MSB3021 "cannot copy ... used by another process" even though the code compiles. Close K-BOT, build again.
- `ClasificatiiComboItem.FromCode` throws for a code that is not 7 dotted parts; the windows rely on the database's codes being 7 parts.
- A grid cell that keeps a text must set `CellValue` / `ItemOfCell` on the column's settings, or the untouched cell counts as changed.
