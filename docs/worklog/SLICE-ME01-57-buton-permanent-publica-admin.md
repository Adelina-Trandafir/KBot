# SLICE-ME01-57 -- permanent ribbon button «Publica Admin»

## What changed and why

Publishing KBotAdmin meant opening Publicare > Scripturi, finding the `publish-admin.ps1` row and pressing
«Ruleaza». The ribbon now has a button «Publica Admin» pinned at its right end (`PinnedButtons`): it is there
on every tab and every page, also when the ribbon is folded.

- The button starts `publish-admin.ps1` exactly as the «Scripturi» row does: same confirmation, same detached
  start (KBotAdmin closes, the script publishes into `_Admin`, the program starts again), same switches (the
  ones remembered in `admin_settings.json` for that script).
- No new script code: `ScriptsView.RunPublishAdmin` finds the row's definition and calls the existing `RunScript`.

## Files touched

- `KBotAdmin/MainForm.Designer.vb` (button `rbPublishAdmin`, key `publish_admin`)
- `KBotAdmin/MainForm.vb` (`Ribbon_ItemClicked`)
- `KBotAdmin/Views/ScriptsView.vb` (`RunPublishAdmin`)

## Test results

`dotnet build KBotAdmin/KBotAdmin.vbproj`: 0 warnings, 0 errors. Not run on screen.

## Left unverified or deferred

- The look of the button in the pinned strip (small button with the «publish» icon) was not seen.
- `publish-admin.ps1` has no switches today, so «current settings» means the (empty) remembered ticks.
