# SLICE TRAY-03 - the tray in the K-BOT package and installer (08.12.2026)

## What it does
- `publish-release.ps1` and `push-update.ps1` take `-Tray Yes|No` (default No), for both audiences. KBotAdmin has the tick (ME01-50).
- With `-Tray Yes` only `KBot.Tray.*` is put next to the app (what it references is already there); `KBot.Tray.exe` is signed (one more confirmation).
- The K-BOT installer then has a component of its own, «Iconița de lângă ceas cu documentele de semnat (pentru director)», unticked by default.
- A ticked PC gets `tray.enabled` next to K-BOT; `TrayRequestHub.StartTray` starts the tray only where that file is. K-BOT's updates carry the tray files to every PC, but nothing starts them without it.
- A tray with `KBot.App.exe` beside it never updates itself: its own package would overwrite K-BOT's libraries.
- The installer ends a running tray before writing or uninstalling; unticking or uninstalling removes the «start with Windows» entry only when it points into the K-BOT folder.
- The separate signer edition (`push-tray.ps1`, TRAY-02) is unchanged.

## Watch out
- Once a PC has the tray, keep publishing updates with `-Tray Yes`: an update without it leaves the old tray beside newer K-BOT libraries.
- A PC that already has the separate signer edition should lose it before getting the K-BOT one (same single-instance lock, same Windows start-up entry).

## Files touched
`publish-release.ps1`, `push-update.ps1`, `tools/KBotInstaller/KBot.iss`, `src/KBot.Common/TrayRequest.vb` (+ version 1.5.17.0), `src/KBot.App/Startup/TrayRequestHub.vb`, `src/KBot.Tray/TrayUpdater.vb` (+ version 1.0.2.0). Help: 0000-231 (`director/lista`).

## Test results
`KBot.Tray` (with `KBot.App`) built into a separate folder, 0 errors, 0 warnings (the usual folder was locked by a running K-BOT). The two scripts parse with no errors. The installer was NOT compiled; nothing was run or seen on screen. No tests.
