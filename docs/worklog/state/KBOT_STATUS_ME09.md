# K-BOT - STATUS, slice ME09 (KBotAdmin)

## Registry row

| Slice | What | Status | Worklog |
|---|---|---|---|
| ME09-01 | 01.12.2026: «Interogări unice» scrie tot ce arată în panou și în `<AppDir>\Logs\interogari_unice.log` (eroarea unei rulări oprite rămâne după «Citește din nou») | Built (KBotAdmin 0/0), **not run**, not seen on screen | [ME09-01](../SLICE-ME09-01-jurnal-interogari-unice.md) |
| ME09-03 | 02.12.2026: «Tabele» desenează ca link și o cheie către altă bază (`IdFurnizor` → `AVACONT_COMUN.Furnizori`); clicul deschide tabelul țintă filtrat | Built (KBotAdmin 0/0), **not run**, not seen on screen | [ME09-03](../SLICE-ME09-03-link-intre-baze.md) |
| ME09-02 | 01.12.2026: «Tabele» pe radacina arata `AVACONT_COMUN`; grupuri `Parteneri_`/`Clasificatii_` (tabelul propriu = clic pe grup); `publish-avc-migrator.ps1 -Run` + bifa `run`; panouri redimensionabile in «Interogari unice» | Built (KBotAdmin 0/0), **not run**, not seen; `admin_dbview.py` neurcat pe server | [ME09-02](../SLICE-ME09-02-tabele-comun-grupuri-publicare-panouri.md) |

## Open threads

- ME09-02: `admin_dbview.py` must be put on the server by the operator; until then the root shows «Baza ceruta nu este valida».

- The log grows without a limit (like `publicare.log`); the «Jurnale» page does not clear it yet.
