# SLICE-DGV0-11 - the column filter menu shows at most 10 values, then scrolls

Operator, 04.12.2026 (screenshot from `AVC.Migrator`: the filter menu of «Tabel Access» is as tall as its 33 values): at most 10 rows in
the filter window, then a vertical scrollbar.

## What changed and why
The cap was already there (`KBotFilterMenuLayout.MaxListRows = 10`, used by `AdjustHeight`). It was undone right after: `KBotFilterPopup`
is a `KBotThemedForm` with `AutoFitToTheme` on, so `ThemeFormFit.Apply` ran in `OnLoad` and grew the window to its content demand.
`KBotTableLayoutPanel.GetPreferredSize` counts the Percent row of the list at what the list asks for, which is the height of all its rows.
Found by reading the code; not reproduced in a running application.

Fix: `AutoFitToTheme = False` in the constructor of `KBotFilterPopup`. The menu keeps setting its own height from `RequiredHeight`. The
same change covers the level list of the «Grupare» tab, which goes through the same measure. The control is shared, so it applies to every
grid in every application that uses it.

## Files touched
- `src/KBot.Controls/DataView/Filter/KBotFilterPopup.vb`
- `src/KBot.Controls/KBot.Controls.vbproj` (FileVersion 1.85.18.0)

## Test results
`dotnet build src/KBot.Controls/KBot.Controls.vbproj`: 0 warnings, 0 errors. No tests run.

## Unverified / deferred
- Not run, not seen on screen: the menu with a long list (10 rows and the scrollbar), a short list, the three tabs, a larger text size.
- Help: `contabil.liste` («Capul tabelului») does not say how long the list is; not edited (a help sub-slice is needed), named in the
  «Ajutor de actualizat» line of `state/KBOT_STATUS_0000-0009.md`.
