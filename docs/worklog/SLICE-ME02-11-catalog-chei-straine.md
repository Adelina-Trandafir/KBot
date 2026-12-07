# SLICE-ME02-11 — Catalogul cheilor străine, ținut de KBotAdmin

04.12.2026. **IMPLEMENTAT ȘI COMPILAT (KBotAdmin 0 avertismente; Python `py_compile`). NERULAT: nicio conexiune la server, nicio măsurătoare.**

## De ce

După ME02-10, `db-table` pe `000_DEMO.EF_PrimiteOperatii` dura 1,7 s, din care 1,1 s era «referit de» (cheile altor tabele care pointează în tabel), o interogare pe `information_schema.KEY_COLUMN_USAGE` pe toată schema, repetată la fiecare tabel deschis. Operatorul a cerut un catalog al cheilor, ținut și reîmprospătat când e nevoie, și a precizat că cheile NU se schimbă din afara KBotAdmin (deci fără buton nou de reîmprospătare și fără afișarea vârstei listei; «Reîncarcă» al paginii, care există deja, uită catalogul bazei respective odată cu restul).

## Ce s-a schimbat

- `PYTHON/routes/admin_cli/admin_dbview.py`
  - verbul nou `db-keys --db D`: pentru fiecare schemă din `_referencing_schemas(D)` (ME02-10) o interogare pe `KEY_COLUMN_USAGE` (+ regulile de update/delete din `REFERENTIAL_CONSTRAINTS` pentru schema însăși); întoarce cheile care pornesc din D și cele care pointează în D.
  - `db-table --no-keys`: lasă `foreign_keys` și `referenced_by` goale (clientul le completează din catalog).
- `PYTHON/routes/admin_cli/admin_cli.py`: doar documentația verbelor.
- `KBotAdmin/Server/DbKeyCatalog.vb` (nou): `DbKeyEntry`, `DbKeysResult`, `DbKeyCatalog` (`Has`, `Store`, `Remove`, `Fill`). `Fill` arată un `ArgumentException` dacă baza nu a fost citită.
- `KBotAdmin/Views/DbBrowserView.vb`: la deschiderea unui tabel, dacă baza nu are încă cheile, se cere `db-keys` o dată; `db-table` se cere cu `--no-keys`, apoi catalogul completează cheile și «referit de»; `ClearCache` uită și cheile bazei.

## Măsurătoare (04.12.2026 10:55, `apeluri_server.log`, operatorul a publicat Python și KBotAdmin)

`000_DEMO`: `db-keys` **571 ms** (interogările serverului 41 ms), apoi `db-table` pe `EF_PrimiteNote` **481 ms** (interogările 4 ms; înainte de ME02-10 un `db-table` dura 7,7 s, după ME02-10 1,7 s). Rămân ~0,4 s fixe pe apel: ~95 ms importurile Python, ~115 ms SSH și pornirea interpretorului, restul execuția. Neîncercat încă: `db-keys` pe `AVACONT_COMUN` (27 de scheme) — apare în log la prima deschidere a unui tabel din COMUN.

## Ce rămâne neverificat / de făcut

- **Ordinea publicării**: fișierele Python (`admin_dbview.py`, `admin_cli.py`) trebuie să fie pe server ÎNAINTE de a folosi noul KBotAdmin; altfel `db-keys` și `--no-keys` nu există și pagina «Tabele» dă eroare la deschiderea unui tabel.
- Nemăsurat: o bază de unitate costă o interogare pe schema ei + una pe `AVACONT_COMUN`; **`AVACONT_COMUN` costă una pe fiecare bază de unitate** (27), o dată pe sesiune. Interogarea veche «referit de» pe toate schemele a durat ~3 s în măsurătoarea din 04.12.2026, deci ordinul de mărime e cunoscut, dar nu s-a rulat noul verb. Să se urmărească în `apeluri_server.log` (`verb=db-keys`).
- Presupunerea din ME02-10 rămâne: din DDL-ul din 22.09.2026, cheile între scheme merg doar de la bazele de unitate spre `AVACONT_COMUN`.
- Dacă cheile se schimbă din KBotAdmin (sincronizarea schemei) cât pagina «Tabele» e deschisă, catalogul bazei rămâne vechi până la «Reîncarcă»; nu s-a legat sincronizarea de pagină.
- Fără teste (regula «niciodată teste fără cerere»).
