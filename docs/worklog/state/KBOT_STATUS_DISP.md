# K-BOT - STATUS, slice DISP (dispozitii bugetare, AVACONT etapa 5)

Plan: [PLAN_AV_DISPOZITII_BUGETARE](../../PLANS/PLAN_AV_DISPOZITII_BUGETARE.md) (differences from Access approved 14.12.2026).

## Registry row

| Slice | What | Status | Worklog |
|---|---|---|---|
| DISP-01 | 14.12.2026: tables `TZ_Disp_Capitol`, `TZ_Disp_Titlu`, `TZ_Disp_Articol` on `AVACONT_SURSA` | Script written, not run | [SLICE-DISP-01](../SLICE-DISP-01-tabele-dispozitii-bugetare.md) |
| DISP-02 | 14.12.2026: KBotAdmin shows the family AVACONT > Disp | Build 0/0, not run | [SLICE-DISP-02](../SLICE-DISP-02-kbotadmin-familia-tz-disp.md) |
| DISP-03 | 14.12.2026: `AVC.Migrator` step «Dispozitii bugetare» | Build 0/0, not run | [SLICE-DISP-03](../SLICE-DISP-03-migrare-dispozitii-avc-migrator.md) |
| DISP-04 | 14.12.2026: server routes `/api/avacont/dispozitii`; the statement import says the new «DB» lines | Files parse; not run, not deployed | [SLICE-DISP-04](../SLICE-DISP-04-server-dispozitii-bugetare.md) |
| DISP-05 | 14.12.2026: models in `KBot.Domain`, `IDispozitiiApi` in `KBot.Api` | Build 0/0, not run | [SLICE-DISP-05](../SLICE-DISP-05-domain-api-dispozitii.md) |
| DISP-06 | 14.12.2026: the window «Dispozitii bugetare», as the operator drew it; help 0000-266 | Build 0/0, never opened | [SLICE-DISP-06](../SLICE-DISP-06-fereastra-dispozitii-bugetare.md) |
| DISP-07 | 14.12.2026: an order can be added by hand (list of the existing ones) | Compiles, not run | [SLICE-DISP-07](../SLICE-DISP-07-adaugare-de-mana.md) |
| DISP-08 | 14.12.2026: linking after a statement download (plan step 6) | Compiles, not run | [SLICE-DISP-08](../SLICE-DISP-08-legare-dupa-descarcare.md) |
| DISP-09 | 14.12.2026: the migrator links the migrated orders to the statement lines already there | Build 0/0, not run | [SLICE-DISP-09](../SLICE-DISP-09-legare-la-migrare.md) |

## Current focus

Next: the operator tries the window, the download and the migration.

## Open threads

- The operator runs `sql/AVACONT/IntroducereDate/DispozitiiBugetare/DISP_01_dispozitii.sql` on SURSA, then schema sync.
- Window layouts are agreed with the operator before the window is coded.
- How a credit withdrawal shows in the bank statement is not known yet; not handled.
