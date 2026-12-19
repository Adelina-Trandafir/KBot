# SLICE-ME25-01 - KBotAdmin, ribbon tab «Aplicatii»

## What changed and why

Operator request (19.12.2026): a new ribbon tab «Aplicatii» in KBotAdmin that starts two small tools of the project.

| Button | Starts | Icon |
|---|---|---|
| Icon Manager | `IconReader.exe` (repository root) | `Surse\ICONS\icon_editor.png` |
| XFA Extractor | `PDF_XML.exe` (repository root) | `Surse\ICONS\pdf_export.png` |

- The tab is the last one of the ribbon (after VERCON), one group «Programe». A click starts the program on its own (shell start, working folder = its folder); no page opens and KBotAdmin does not wait.
- The folder is found with `ScriptCatalog.FindRepoRoot()` (the folder with `KBot.sln` above the program). When KBotAdmin does not run from inside the repository (published to `_Admin`), the fixed folder `C:\Users\Adelina Trandafir\source\repos\KBOT` is used.
- A missing file or a failed start: logged by `GlobalErrorLog` and told to the operator with `KBotMessage` («Programul nu a putut porni: ...»).

## Files touched

- `KBotAdmin\Core\ExternalApps.vb` (new): keys, file names, path, `Launch`.
- `KBotAdmin\MainForm.Designer.vb`: tab `rtAplicatii`, group `rgPrograme`, buttons `rbIconManager` / `rbXfaExtractor`.
- `KBotAdmin\MainForm.vb`: `Ribbon_ItemClicked` case + `LaunchExternalApp`.
- `KBotAdmin\KBotAdmin.vbproj`: two embedded icons (`icon.icon_editor`, `icon.pdf_export`).
- `KBotAdmin\Images\icon_editor.png`, `pdf_export.png` (copies of `Surse\ICONS`).
- `KBotAdmin\README.md`: one line.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 errors; the 2 warnings (BC42324 in `Server\ApplicationSqlParameters.vb`) were there before this slice.

## Left unverified or deferred

Not run, not seen on screen: the tab, the icons and the two starts were not tried. Whether `IconReader.exe` and `PDF_XML.exe` themselves start was not checked (both files exist at the repository root).
