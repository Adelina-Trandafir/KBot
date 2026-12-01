# SLICE-0114-30 - Door icon on the ribbon «Inchide» button (28.11.2026)

Slice choice (operator, 28.11.2026): 0114-30.

## What changed and why
Operator request: the default icon of the button that closes the windows (first from the right in the ribbon, key `pagina_inchide`) is `Surse/ICONS/Fatcow-Farm-Fresh-Door-out.32.png`.
- The image was copied to `src/KBot.App/Resources/` and added to the project resources.
- `AvacontMain.Designer.vb`: the pinned button uses it instead of the red cancel icon. The other buttons that use the cancel icon keep it.
- Help: `contabil/acasa.md` tagged `0114-30` (the text names the button, not its icon).

## Files touched
`src/KBot.App/Resources/Fatcow-Farm-Fresh-Door-out.32.png` (new), `src/KBot.App/My Project/Resources.resx`, `src/KBot.App/My Project/Resources.Designer.vb`, `src/KBot.App/Avacont/AvacontMain.Designer.vb`, `src/KBot.App/HelpContent/contabil/acasa.md`.

## Test results
`dotnet build src/KBot.App/KBot.App.vbproj`: 0 warnings, 0 errors. No tests run (operator rule). `Check-Help.ps1` not run.

## Unverified / deferred
- Not seen on screen.
- Help screenshots that show the ribbon still have the old icon; not re-captured.
- Not committed (operator rule: no git writes).
