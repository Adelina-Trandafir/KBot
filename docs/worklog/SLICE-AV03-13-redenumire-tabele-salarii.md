# SLICE-AV03-13 — tabelele salariilor redenumite in `Salarii*`

Numarul feliei si numele: confirmate de Adelina. Impreuna cu [AV01-21](SLICE-AV01-21-redenumire-tabele-sabloane.md).

| Era | Este |
|---|---|
| `TZ_Salarii` | `Salarii` |
| `TZ_Salarii_Stat` | `Salarii_Stat` |
| `TZ_Salarii_Stat_Linii` | `Salarii_Stat_Linii` |
| `TZ_SalariiEdusal` | `Salarii_Edusal` |
| `TZ_SalariiEdusalLegatura` | `Salarii_EdusalLegatura` |

`AVACONT_COMUN.TZ_SalariiCuvinteCheie` **nu** se redenumeste (Adelina: nu e cazul pe comun inca).

## Ce s-a facut

- `sql/AVACONT/IntroducereDate/Salarii/AV03_13_redenumire_salarii.sql` (nou): un singur `RENAME TABLE IF EXISTS`. Numele indecsilor si ale
  cheilor straine raman cele vechi.
- Numele noi in server (`routes/avacont/`), `AVC.Migrator`, planuri si fisele din `access-map`.
- «Golire date contabile» goleste si `Salarii` / `Salarii_*`; KBotAdmin «Tabele» are grupul «SALARII» (`Salarii` este randul grupului).
- Restul ca in AV01-21.

## Verificare

Ca in AV01-21: build 0/0, Python doar sintaxa, script NERULAT, server nepublicat.
