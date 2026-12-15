# SLICE-DISP-08 - linking after a statement download (plan step 6)

14.12.2026. Plan: `docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md` section 5.

## What changed and why

After «Descarca extrase» (also when nothing new came) everything that fits is linked. About the new `DB` lines only: another date is asked, a line that does
not fit is told, an order not in K-BOT is offered for writing (the window opens on the list of the new ones). Done after the robot task, so a question does not
hold the queue. Statements loaded in ADECHIT say nothing.

## Files touched

- `src/KBot.App/Avacont/IntroducereDate/DispozitiiBugetare/KbotForm.Dispozitii.vb`, `Views/DispozitiiForm.vb` (opens on the new ones)
- `src/KBot.App/KBotForm/Operations/KbotForm.Extrase.vb`

## Test results

`KBot.App` compiles (compile target only). Not run.

## Left unverified or deferred

- Needs the server of DISP-04; with an older server a download that brought no `DB` line only logs.
- The window opened from the question shows the subunit of the title bar; lines of another source need that subunit chosen.
