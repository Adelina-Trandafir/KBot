# SLICE-AV02-12 — «Operații contabile» uses the subunit selector of the application's bar

08.12.2026. Operator: the window is modal, so without the selector on its own bar nothing can be changed after it opens;
reuse the normal selector of the caption bar, build nothing else. The unit selector has replaced the source selector and
carries both the source and the program.

## What changed

- `OperatiiSabloaneForm` has no list of its own. Its selector takes the choices of the application's bar, without «Toate»,
  and is drawn with a single choice too.
- A pick goes to the application's bar (`KBotCaptionBar.PickSelector`): source, program, the other pages and the tree follow
  as for a pick made there, and the choice stays after the window closes. When the application's bar refuses, the window
  stays as it was.
- The opening rule is unchanged (source of the main window, 02A on «Toate»); opening moves nothing in the main window.
- Inactive subunits are now listed, as on the application's bar (before, the window left them out).
- `KbotForm.Operatii.vb` passes `capBar` to the window.
- Help: `contabil.nomenclatoare.operatii` (0000-236).

SLICE-AV02-11 was being written by another session in the same files at the same time.

## State

Build `KBot.App` 0/0 (into a scratch folder: the application was running). Not run, not seen on screen.
