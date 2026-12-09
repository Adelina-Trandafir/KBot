# K-BOT - STATUS, slice family CAB0 (CAB correction notes)

Opened by the operator on 07.12.2026 («/slice CAB0-mm»). Work on the «Operatiuni necorelate» window and
the F1135 notes; the feature itself was built under slice 0088.

## Registry

| Slice | Name | Status | Worklog | Notes |
|------:|------|--------|---------|-------|
| CAB0-01 | **«Simbol cont» for any sector:** the account start comes from `AVACONT_COMUN.DefaSS` / `DefaSSS` (new `prefixe_cont` in `note-cab/pregatire`) instead of the single `02` -> `24` pair in code; the correction row copies the storno symbol only on the same SS + classification; an empty box says why | Code done 07.12.2026 (build 0/0); NOT run, server NOT published, nothing committed | [CAB0-01](../SLICE-CAB0-01-simbol-cont-orice-sector.md) | Domain 1.2.26.0, Api 1.0.36.0. Publish the server BEFORE the app update |
| CAB0-02 | **«Generează XML»** on the «Vizualizare» page of «Note corecție»: saves the note's `f1135.xml` for the «IMPORT XML» button of the F1135 form | Code done 08.12.2026 (compiles); NOT seen on screen, import into Adobe NOT tried | [CAB0-02](../SLICE-CAB0-02-genereaza-xml.md) | Help 0000-220 |
| CAB0-03 | **«Salvează rândul»** in «Operatiuni necorelate»: only the chosen row, as a note of its own; the window stays open; ticks survive when a row leaves the grid | Replaced by CAB0-06 | [CAB0-03](../SLICE-CAB0-03-salveaza-randul.md) | Help 0000-220. Server unchanged |
| CAB0-04 | **No unsigned PDF on the server; the signed note goes up after the first save** (no Ctrl+S, no wait) | Code done 08.12.2026 (compiles); NOT signed with the new build | [CAB0-04](../SLICE-CAB0-04-fara-pdf-nesemnat-incarcare-imediata.md) | Help 0000-221. DDF / ORD unchanged |
| CAB0-05 | **Bench for the CAB note** (DevHarness > Adobe/PDF, 000_DEMO): today's flow, the note written into the prepared server form (placeholder rows removed), XML + own file, reopen from the bench table | Done; tried by the operator 08.12.2026 (two signatures with a reopen between; more rows) | [CAB0-05](../SLICE-CAB0-05-banc-nota-cab.md) | [Plan](../../PLANS/PLAN_BANC_NOTA_CAB.md). Server route `/api/mfp/templates/cab` is live; mfp.py not registered |
| CAB0-06 | **One «Salvează» button** in «Operatiuni necorelate»: only the ticked rows; off when none is ticked | Code done 08.12.2026 (compiles); NOT run | [CAB0-06](../SLICE-CAB0-06-un-singur-buton-salveaza.md) | Help 0000-222 |
| CAB0-07 | **The note is written into the server's prepared form** (`CAB_V*.pdf`), no fallback to the old way | Code done 08.12.2026 (compiles); NOT run from the application | [CAB0-07](../SLICE-CAB0-07-nota-din-sablonul-serverului.md) | Help 0000-222. Xfa 1.5.1.0. A changed form needs a new file name |
| CAB0-08 | **The director signs the note first:** it is in their list as soon as saved, the PDF is made on opening, signature accepted only in S1 | Code done 08.12.2026 (compiles); NOT run, server NOT published | [CAB0-08](../SLICE-CAB0-08-directorul-semneaza-primul.md) | Help 0000-233 |
| CAB0-09 | **Delete an unsigned note** (right click in the notes tree, one note or a month); its operations are uncorrelated again; the server refuses a signed one | Code done 08.12.2026 (build 0/0); NOT run, server NOT published | [CAB0-09](../SLICE-CAB0-09-stergere-nota-nesemnata.md) | Help 0000-234. Api 1.0.39.0. Publish the server before the app |
| CAB0-10 | **«Data operațiunii inițiale»** in the correction window is the custom date control (`KBotDatePicker`, empty allowed), no longer a text box | Code done 09.12.2026 (build 0/0); NOT run | [CAB0-10](../SLICE-CAB0-10-data-operatiune-control-data.md) | Help 0000-247 |

## Open threads

- The operator's first request («SimbolCont not mandatory until accounting data exists») is not done: both boxes are still required.
- Sectors other than 01 and 02 have no row in `DefaSSS` (dump of 22.09.2026): add them there when a unit needs them.
- Signing does not by itself write the file; closing before «Salvare» loses the signature (K-BOT answers «Nu»). Automatic save proposed, not approved.
