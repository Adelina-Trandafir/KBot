# SLICE-DISP-01 - tables of the budget credit orders (dispozitii bugetare)

14.12.2026. Plan: `docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md` (sections 3, 4, 10 step 1).

## What changed and why

First step of the budget credit orders (AVACONT stage 5): the MariaDB tables that replace Access `Disp2020_H` / `_S` / `_T`.

The operator approved the 17 differences from Access of section 4 and decided section 9 point 1 (an order found by number
but with another date than the statement line: ask the operator).

`TZ_Disp_Capitol`, `TZ_Disp_Titlu`, `TZ_Disp_Articol`, with the links of the plan only. `Cap` and `CCB` have no foreign key
(the plan lists none). `TZ_Disp_Titlu.IDFXE` is unique.

## Files touched

- `sql/AVACONT/IntroducereDate/DispozitiiBugetare/DISP_01_dispozitii.sql` (new)
- `docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md` (approval, rows 14-17, the date decision, slice numbering)

## Test results

None. The script was not run anywhere.

## Left unverified or deferred

- The operator runs the script on `AVACONT_SURSA`, then schema sync on the unit databases.
- A linked statement line can no longer be deleted (RESTRICT), including by the cascade from `FX_Extrase_H` / `FX_Extrase_F`.
