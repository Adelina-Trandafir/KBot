# K-BOT - STATUS, slice family CAB0 (CAB correction notes)

Opened by the operator on 07.12.2026 («/slice CAB0-mm»). Work on the «Operatiuni necorelate» window and
the F1135 notes; the feature itself was built under slice 0088.

## Registry

| Slice | Name | Status | Worklog | Notes |
|------:|------|--------|---------|-------|
| CAB0-01 | **«Simbol cont» for any sector:** the account start comes from `AVACONT_COMUN.DefaSS` / `DefaSSS` (new `prefixe_cont` in `note-cab/pregatire`) instead of the single `02` -> `24` pair in code; the correction row copies the storno symbol only on the same SS + classification; an empty box says why | Code done 07.12.2026 (build 0/0); NOT run, server NOT published, nothing committed | [CAB0-01](../SLICE-CAB0-01-simbol-cont-orice-sector.md) | Domain 1.2.26.0, Api 1.0.36.0. Publish the server BEFORE the app update |

## Open threads

- The operator's first request («SimbolCont not mandatory until accounting data exists») is not done: both boxes are still required.
- Sectors other than 01 and 02 have no row in `DefaSSS` (dump of 22.09.2026): add them there when a unit needs them.
