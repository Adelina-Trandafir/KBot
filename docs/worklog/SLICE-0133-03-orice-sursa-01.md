# SLICE-0133-03 -- every sector 01 source has program 0000002510

## What changed and why

Operator, 08.12.2026: the rule said «only 01A».

- `DdfSectiuneaAReguli.ProgramPentruSs` (VB) and `utils/current_source.program_for_source` (Python) hold the rule;
  `ddf_program.py` uses the second. Sources of both programs together still give no program.
- A new angajament starts with the program of the subunit in force (empty on «Toate»).
- The program of an existing angajament follows the source of its indicators, which gives the program of their subunit.
- The messages and the help say «sector 01».

## Files touched

`src/KBot.Domain/DdfSectiuneaAReguli.vb`, `src/KBot.App` (KbotForm.Ddf, KbotForm.Tree, AvacontMain.Designer),
`PYTHON/routes/forexe/ddf_program.py`, comments in `ddf_edit.py` and `forexe/__init__.py`.

## Test results

Build 0 errors; server modules import. Nothing run.

## Left unverified or deferred

Saved documents on 01D / 01F / 01G with program 0000000000 now show as «program greșit» in the tree; «Repară
programul» fixes the header. Not counted on any database.
