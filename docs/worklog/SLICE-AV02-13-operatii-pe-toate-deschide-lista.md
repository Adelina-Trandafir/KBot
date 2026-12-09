# SLICE-AV02-13 — «Operații contabile» on «Toate»: warning + subunit list dropped down

09.12.2026. Operator: on «Toate» the message was an Information box and the window did not open. Make it a Warning, and
open the window with the subunit list dropped down so the operator sees where to choose from.

## What changed and why
- `KbotForm.Operatii.vb`: no longer refuses on «Toate». Only a director (who has no subunit list) is still refused, now with a Warning icon.
- `OperatiiSabloaneForm.Subunitate.vb` / `.vb`: `_mustPickSubunit` (application on «Toate», the window has choices). In `OnShown` the
  window shows the same text as before with a Warning icon, then (BeginInvoke) `DropSubunitList` drops the list down: on its own bar, or
  on the application's bar when the window is maximised and its own bar is hidden. A pick goes through the existing AV02-12 path.
- `KBotCaptionBar.Selectors.vb`: new public `OpenSelector(selector)` (opens the list as a click would, only when it can open).
- `KBotCaptionBar.PopupWindow.vb`: `CanOpenSelector` also lets a single-choice selector open while nothing is chosen (a unit with one
  subunit on «Toate» could not be picked otherwise).
- help: `contabil/nomenclatoare/operatii.md` (0000-241).

## Files touched
`KbotForm.Operatii.vb`, `OperatiiSabloaneForm.vb`, `OperatiiSabloaneForm.Subunitate.vb`, `KBotCaptionBar.Selectors.vb`, `KBotCaptionBar.PopupWindow.vb`, help page.

## Test results
`KBot.App` compiles, 0 errors, 0 warnings (into a scratch folder: the app was running). Not run, not seen on screen.

## Left unverified / deferred
The drop-down timing (list opens after the warning is closed) and the maximised-window path (list opens on the application's bar) were not seen on screen.
