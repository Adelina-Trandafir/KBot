# SLICE-ME08-01 - revenue classifications on accounts, no chain messages

Date: 01.12.2026. Slice given by the operator (`SLICE-MEnn-mm`, first free ME number). Variant A chosen by the operator.

## Problem

- AVC.Migrator blocked 5 accounts (e.g. `461010102E331400`, `562010102E401501`): their code is a REVENUE classification
  (`AVACONT_COMUN.DefaClsfV`) kept by Access in `PlanCont.ClsfF`. Only `DefaClsfF` was looked in, and `TZ_PlanCont.ClsfF`
  had a foreign key to `DefaClsfF`.
- With a blocker, «Plan de conturi» passed no account to the steps after it: all 25 balances, the salary rows and the
  operations were reported as having no account, with «bifati pasul» while the step was ticked.

## Done

- One column, two nomenclators: `TZ_PlanCont.ClsfF` is a code of `DefaClsfF` or of `DefaClsfV`.
- `sql/AVACONT/Configurari/PlanCont/ME08_01_plancont_clsff_venituri.sql` drops `TZ_PlanCont__DefaClsfF` (AVACONT_SURSA).
- AVC.Migrator: `AvcPlanContLookups` reads `DefaClsfV`; the check refuses only a code missing from both; a new blocker names
  the script when revenue accounts are to be written and the unit database still has the foreign key
  (`AvcSql.HasForeignKey`). Salary forms still use `DefaClsfF` only.
- AVC.Migrator: `PlannedAccounts` and `PlannedPartners` are filled even when their step is blocked; the two balance messages
  no longer tell the operator to tick a step.
- Server `conturi.py`: the nomenclator `clsff` = expense codes + revenue codes not among them; the save accepts both.
  K-BOT window code unchanged (it shows what the server sends).
- Help `contabil/nomenclatoare/plan-conturi.md` (tag ME08-01). No 0000 sub-slice assigned.

## Verified

- `dotnet build src\AVC.Migrator\AVC.Migrator.vbproj -c Debug`: 0 warnings, 0 errors.
- `conturi.py`: syntax parse only.
- NOT run: the SQL script, the migrator verification, the server routes, the window.

## Order for the operator

1. Run the script on `AVACONT_SURSA`.
2. Schema sync on the unit database with destructive operations allowed.
3. Publish `conturi.py`.
4. AVC.Migrator: «Verifica» again.
