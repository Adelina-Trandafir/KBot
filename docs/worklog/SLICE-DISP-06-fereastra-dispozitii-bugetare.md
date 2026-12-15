# SLICE-DISP-06 - the window «Dispozitii bugetare»

14.12.2026. Layout: the operator's hand drawing (photo in chat), then the redrawn sketch she accepted. Plan: step 5 of section 10.

## What changed and why

- Modal window like «Ordine de plata». Menu button «Dispozitii bugetare» in the tab «Introducere date», group «Introducere Date» (my placement).
- Buttons at the right of the ribbon: «Adauga» (new orders) or «Modifica» (existing ones), «Salveaza», «Renunta».
- Tree at the left; its header button chooses between new orders (from the statements) and existing ones; root «Toate», then month/year, then number/date.
- Header band: number, date (custom calendar), CCB (read only), chapter. Grid grouped by form, then title, one row per classification; total in the footer.
- On save: asks about a statement line with another date; says why a line of the saved order was not linked.
- Ahead of plan step 6: the save-time questions. The check after a statement download is not done.

Not in the drawing, so not built: deleting an order, unlinking a statement line, adding by hand an order that is not in the statements. The title explanation
has no field (it shows in the title band; the server writes the default).

## Files touched

- `src/KBot.App/Avacont/IntroducereDate/DispozitiiBugetare/` (`KbotForm.Dispozitii.vb`, `DispozitiiRibbon.vb`, `Views/DispozitiiForm{.Designer,,.Tree,.Grid,.Edit,.Ribbon}.vb`; new)
- `src/KBot.App/Avacont/AvacontMain.vb`, `AvacontMain.Designer.vb`, `src/KBot.App/KBot.App.vbproj`

## Test results

`dotnet build src\KBot.App\KBot.App.vbproj`: 0 warnings, 0 errors. The window was not opened.

## Left unverified or deferred

- Never seen on screen: sizes, grid column widths, group bands, ribbon states.
- Needs DISP-01 run on the database and the server updated with DISP-04.
- The note of the operator's drawing «(0)» is not explained; taken as the folder icon of the tree header.
