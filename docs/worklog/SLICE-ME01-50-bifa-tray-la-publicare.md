# SLICE ME01-50 - KBotAdmin: the tray tick when publishing (08.12.2026)

«Scripturi»: `push-update.ps1` and `publish-release.ps1` have a new switch for the notification-area program. Ticked = `-Tray Yes`, unticked = `-Tray No` (`ScriptCatalog.FlagTray`). What the switch builds: slice TRAY-03.

## Files touched
`KBotAdmin/Scripts/ScriptCatalog.vb`, `KBotAdmin/KBotAdmin.vbproj` (1.2.0.26).

## Test results
`dotnet build KBotAdmin`: 0 errors, 0 warnings. Not run.
