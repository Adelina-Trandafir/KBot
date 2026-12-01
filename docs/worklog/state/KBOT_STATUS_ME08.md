# K-BOT - STATUS, slice ME08 (AVC.Migrator / AVACONT corrections)

## Registry row

| Slice | What | Status | Worklog |
|---|---|---|---|
| ME08-01 | 01.12.2026: an account may carry a revenue classification (`DefaClsfV`) in `ClsfF` (foreign key dropped; migrator, server and the «Conturi» list accept both); a blocked step still passes its accounts / partners to the steps after it | Built (AVC.Migrator 0/0), **not run**; SQL script not run; server not published | [ME08-01](../SLICE-ME08-01-clsfv-pe-conturi-si-mesaje-in-lant.md) |

## Open threads

- Run `ME08_01_plancont_clsff_venituri.sql`, schema sync (destructive allowed), publish `conturi.py`, verify again: only then
  is it known which refusals of the 01.12.2026 report remain.
