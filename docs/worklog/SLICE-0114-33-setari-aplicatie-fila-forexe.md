# SLICE 0114-33 - Settings > Application: the FOREXE group is a tab of its own (08.12.2026)

## What changed and why
Operator request: the group «FOREXE» of the tab «Generale» became the tab «FOREXE» of «Setari > Aplicatie», between «AVACONT» and
«Finantare.Org». Same five settings, same behaviour. A director does not get the tab (as before the group, DIR1-04).

## Files touched
`src/KBot.App/Setari/Views/SetariAplicatieView.Designer.vb`, `SetariAplicatieView.vb`, `src/KBot.App/Setari/SetariForm.vb` (comment).
Help: 0000-232.

## Test results
Build of `KBot.App`: 0 warnings, 0 errors, into a scratch output folder (the running application locked `bin`). No tests run.

## Left unverified
The tab was not looked at on screen.
