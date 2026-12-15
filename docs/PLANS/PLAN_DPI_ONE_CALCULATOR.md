# PLAN: one calculator for every DPI measure (slice 0066-04)

Operator request (15.12.2026): the same window looks right at 150% (the screen the designer was
saved on) and cropped or off at 100% / 125%. The grid (`KBotDataView`) is fine, the tables with
text boxes / combos / date boxes are not. Wanted: ALL custom controls go through ONE calculation
object, so a control can no longer be right while its neighbour is wrong.

This plan carries no progress; progress lives in `docs/worklog/state/KBOT_STATUS_0060-0069.md`.

## What was found (reading, nothing run)

- `AppScaling` (KBot.Theming) is already the single source of the FACTOR.
- Three controls each carry their own copy of the "logical in, device out" machinery:
  `KBotTableLayoutPanel.Dpi.vb`, `AdvancedTreeControl.Dpi.vb`, `KBotDataView.Dpi.vb` (own snapshot,
  own rounding, own design-dpi rule).
- The other custom controls (`KBotTextBox`, `KBotTextField`, `KBotComboBox`, `KBotDatePicker`,
  `KBotButton`, `KBotLabel`, caption bar) keep no scale of their own: the platform scales their
  Bounds, each rounded on its own, and each answers `GetPreferredSize` from its own font rule.
- A `Dock = Top` table keeps a FIXED height from the designer (`tlyAntet`: 100 px at 144 dpi) that
  the platform scales, while its rows and padding are scaled by the table itself, and the fit may
  GROW a row to what its children ask. Two scalers on one relation: band height versus rows.
- Measured from three screenshots of `DispozitiiForm` (100 / 125 / 150 %): the first row stays about
  34-36 device px at every scale instead of 23 / 28 / 34. NOT yet explained; the report (step 1)
  exists to explain it.

## Steps

1. **DPI report bench (DevHarness).** A probe window that replays the `DispozitiiForm` header
   band exactly (same stamp, same nesting: modal form > table > panel > SplitContainer > table),
   restamped as if the form had been saved at 96 / 120 / 144 dpi, plus a matrix of text box /
   combo / date box / button / label, in a table row and loose in a panel. Every run APPENDS a
   section to `<AppDir>\Logs\dpi_report.txt` (never deleted by itself; a button deletes it). Run
   at 100 / 125 / 150 %, then read the file. Each line is OK / WARN / FAIL with measured versus
   expected.
2. **The calculator.** One type in `KBot.Theming` next to `AppScaling`: design dpi -> logical ->
   device, ONE rounding rule, the way back, and the height a band needs from its rows. No control
   writes `Math.Round(x * scale)` again.
3. **Move the three controls onto it** (table, tree, grid), behaviour unchanged where it was right.
4. **Audit and move the rest** (text box, text field, combo, date picker, button, label, caption
   bar): minimum height and padding from the calculator, not from the platform's rounding.
5. **Structural fix for bands:** a table with `Dock = Top` / `Bottom` takes its height from its own
   content after every fit; the fixed designer height stops mattering.
6. Re-run the report at every scale: it must come out with no FAIL.

Steps 2-6 wait for the report; their order may change after it.

## Rules kept

Code English, no diacritics in code (RULE 0), `k_` prefix on new parameters/locals, every grid/tree
band untouched, nothing written about the Access system.
