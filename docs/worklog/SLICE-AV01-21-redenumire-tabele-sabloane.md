# SLICE-AV01-21 — tabelele sabloanelor redenumite in `Sablon_*`

Numarul feliei si numele: confirmate de Adelina. Acelasi tipar ca AV20-15 (burse). Impreuna cu [AV03-13](SLICE-AV03-13-redenumire-tabele-salarii.md).

| Era | Este |
|---|---|
| `TZ_SablonOperatii` | `Sablon_Operatii` |
| `TZ_SablonOperatiiLinie` | `Sablon_OperatiiLinie` |
| `TZ_SablonSalarii` | `Sablon_Salarii` |
| `TZ_SablonSalariiLinie` | `Sablon_SalariiLinie` |

## Ce s-a facut

- `sql/AVACONT/Configurari/SablonOperatii/AV01_21_redenumire_sabloane.sql` (nou): un singur `RENAME TABLE IF EXISTS`. Numele indecsilor si ale
  cheilor straine raman cele vechi.
- Numele noi in server (`routes/avacont/`), `AVC.Migrator`, comentariile din `KBot.Domain`, planuri si fisele din `access-map`.
- Scripturile de stergere `AV01_18b` si `AV02_01b` folosesc numele noi (cer redenumirea facuta).
- Scripturile vechi care creeaza sau modifica tabelele au in antet «DO NOT RUN AGAIN».
- «Golire date contabile» goleste si `Sablon_*`; KBotAdmin «Tabele» are grupul «SABLOANE»; FileVersion KBotAdmin 1.2.0.22.

## Verificare

`dotnet build` `AVC.Migrator`, `KBotAdmin`, `KBot.Domain`: 0 avertismente, 0 erori. Python: doar sintaxa. Scriptul NERULAT, server nepublicat,
nimic vazut pe ecran. Fara schimbare in aplicatia operatorului, deci fara ajutor.
