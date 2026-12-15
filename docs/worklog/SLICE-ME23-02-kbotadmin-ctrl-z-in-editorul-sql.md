# SLICE-ME23-02 - KBotSqlBox: Ctrl+Z / Ctrl+Y pentru text, nu pentru culori

## What changed and why

`KBotSqlBox.Highlight()` selects the whole text and changes colours and fonts; RichEdit records each of those changes in its undo list, so Ctrl+Z first undid the colours and the text seemed not to change.
New opt-in property `PreserveTextUndo` (default False, so every other page behaves as before; set True on the box of «Interogări pe baze»): while colouring, the undo recording of RichEdit is suspended
(`ITextDocument.Undo(tomSuspend)` ... `tomResume`, reached through `EM_GETOLEINTERFACE`; the slot of `Undo` in the vtable is 22 = 7 slots of IUnknown + IDispatch + the 15 methods before it in tom.h).
If the native switch is not available the box colours anyway (the colouring then lands in the undo list, as in a box without the property): colours are never skipped. `Undo(tomSuspend, pCount)` now counts any non-negative HRESULT as success (before, only S_OK; the cause of the lost colours was probably S_FALSE, not confirmed) and gets a valid `pCount`. Checked against `tom.h` (SDK 10.0.26100): tomSuspend = -9999995, tomResume = -9999994, `Undo` is vtable slot 22. Codex reproduced it (10.12.2026): RichEdit answers S_FALSE (1) to tomSuspend and to tomResume, with a valid pCount or NULL alike, so the old `= 0` test skipped the colouring; with the current source the text is coloured. If the native call throws, the box colours anyway and logs once. The `Modified` flag is kept across the colouring.
New `ReplaceSelectionAsEdit(text)` (`EM_REPLACESEL` with the undo flag, between two `EM_STOPGROUPTYPING`): a paste (Ctrl+V of the box) and a name dropped from the tree of SURSA are each ONE step of Ctrl+Z.

Decision (Adelina, 10.12.2026): the completion list of the next slice is a NEW control (built on the skeleton of `KBotDropDownMenu`, not reusing it). New code uses the `k_` prefix, not `p_` (the plan's `p_` is Codex's).

## Files touched

`src/KBot.Controls/RichText/KBotSqlBox.vb` (+ `KBot.Controls.vbproj` 1.86.11.0); `KBotAdmin/Views/MultiQueryView.Designer.vb` (`PreserveTextUndo = True`), `MultiQueryView.Source.vb` (drop uses `ReplaceSelectionAsEdit`).

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj` (builds KBot.Controls): 0 warnings, 0 errors. Nothing run, nothing seen on screen.

## Unverified / deferred

- The whole COM part is untried: the vtable slot and the constants were checked in `tom.h` (SDK 10.0.26100), so only the behaviour on screen is untried: first try = type, wait for the colours, Ctrl+Z, Ctrl+Y.
- Pages with `PreserveTextUndo` off (e.g. «Interogări unice») still have the old behaviour of Ctrl+Z; turning it on there is a one-line change after this one is seen working.
