# SLICE-DISP-02 - KBotAdmin: the family TZ_Disp in the tree of tables

14.12.2026. Plan: `docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md` (sections 7 and 10 step 1).

## What changed and why

`TZ_Disp` added to `TableGrouping.Families`, so the new tables show as AVACONT > Disp > Capitol, Titlu, Articol in the page
«Tabele» and in the SURSA tree of «Interogari pe baze» (both use the same grouping). No help change: KBotAdmin is not in the
help of K-BOT.

## Files touched

- `KBotAdmin/Core/TableGrouping.vb`

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 warnings, 0 errors. Not run.

## Left unverified or deferred

- The tree was not seen on screen; it shows the family only after DISP-01 is run.
