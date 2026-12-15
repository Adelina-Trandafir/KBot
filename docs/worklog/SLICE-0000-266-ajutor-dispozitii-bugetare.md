# SLICE-0000-266 - help for the window «Dispozitii bugetare» (slice DISP-06)

14.12.2026.

## What changed and why

- New topic `contabil.nomenclatoare.dispozitii-bugetare` (screens: `DispozitiiForm`).
- `contabil.ribbon`: the buttons of the window at the right of the ribbon.
- `help-version.txt` = 2026-12-14.

## Files touched

- `src/KBot.App/HelpContent/contabil/nomenclatoare/dispozitii-bugetare.md` (new), `contabil/ribbon.md`, `help-version.txt`

## Test results

`Check-Help.ps1 -Coverage` reports errors that were there before (slice tags not listed in `KBOT_STATUS.md`); see the chat of the task for the check of the
new topic.

## Left unverified or deferred

- Written from the code; the window was not seen. No capture tag.
