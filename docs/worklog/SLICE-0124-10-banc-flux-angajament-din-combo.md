# SLICE-0124-10 -- the DDF chain bench picks the angajament and the revision from combos

## What changed and why

Operator request: the bench «DDF — flux A → B → director» (`DdfFluxServerHarnessForm`) picks the
angajament from a combo, as the CAB bench does, and the revision too, instead of the code and the
IDREV typed by hand.

- After «Autentificare…» the angajament combo is filled with the angajamente that have a DDF
  (`GetTreeAsync`, this year and the one before, all sources, hidden included -- the road of the
  Adobe-lock bench). Caption: code — description.
- Picking one reads its DDF and fills the revision combo: number, date, IDREV, state. Nothing is
  preselected. Picking again reads again.
- Both combos are disabled while a step runs.
- `txtCod` / `txtIdrev` are gone; the section B fields and «Capturi de probă» moved to a second row.

## Files touched

- `src/KBot.App/HarnessTests/DdfFluxServerHarnessForm.vb`
- `src/KBot.App/HarnessTests/DdfFluxServerHarnessForm.Designer.vb`

## Test results

`dotnet build src/KBot.App/KBot.App.vbproj -c Debug`: 0 warnings, 0 errors. No tests run.

## Unverified / deferred

- The bench was not opened: layout and the two lists are not seen on screen.
- The sibling bench `DdfSectiuneaBHarnessForm` still takes the code and the IDREV typed.
- No help change: the bench exists only in Debug.
