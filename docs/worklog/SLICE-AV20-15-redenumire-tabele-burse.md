# SLICE-AV20-15 — tabelele burselor redenumite in `Burse_*`

Numarul feliei: dat de Adelina. Scop: tabelele burselor sa aiba prefixul lor si sa apara ca grup in KBotAdmin, «Tabele».

| Era | Este |
|---|---|
| `TZ_BurseLuni` | `Burse_Luni` |
| `TZ_BurseBanci` | `Burse_Banci` |
| `TZ_BurseCopii` | `Burse_Copii` |
| `TZ_BurseOper` | `Burse_Oper` |
| `TZ_BurseOpuri` | `Burse_Opuri` |

## Ce s-a facut

- `sql/AV20_15_01_redenumire_burse.sql` (nou): un singur `RENAME TABLE IF EXISTS`. Randurile, indecsii si cheile straine raman pe tabelul lor;
  NUMELE cheilor si indecsilor pastreaza textul vechi (`TZ_BurseOper__Oper`, ...).
- `sql/AV20_03_01_burse.sql`: avertisment in antet (nu se mai ruleaza dupa redenumire: ar face tabele `TZ_Burse*` goale).
- Server: numele noi in rutele de burse, `NoteC_burse*.py`, `NoteC_plati.py`, `NoteC_scriere.py`.
- «Golire date contabile» (`avacont_wipe.py`) goleste si `Burse_*`. Fara asta, randurile de burse ar ramane si, dupa o noua migrare, ar arata
  spre alte operatii si ordine (`TRUNCATE` reporneste numerotarea). Textele comenzii actualizate.
- `AVC.Migrator`: pasul de burse si README.
- KBotAdmin: grupul «BURSE» in «Tabele» (fara el tabelele ajungeau in `_Fara Grupare`: gruparea automata e doar pentru `XX_`); FileVersion 1.2.0.21.
- `PLAN_AV_BURSE.md` si planul SC01-01: numele noi.

## Verificare

- `dotnet build` `AVC.Migrator` si `KBotAdmin`: 0 avertismente, 0 erori. Fisierele Python atinse: doar sintaxa.
- Adelina, 07.12.2026: scriptul rulat, triggerele aplicate, fisierele de server publicate. Paginile neprobate; grupul «BURSE» din KBotAdmin
  apare dupa `publish-admin.ps1`.

## De facut la publicare (Adelina)

1. Scriptul prin KBotAdmin «Interogari unice», TOATE BAZELE (nu prin «Sincronizeaza unitatile»).
2. Fisierele de server in acelasi timp: fara script, noile fisiere dau eroare si la stergerea unei operatii sau plati obisnuite; cu scriptul si
   fisierele vechi, la fel.
3. «Triggere» din nou pe bazele cu jurnal.

Fara schimbare in aplicatia operatorului, deci fara ajutor.
