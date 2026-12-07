# SLICE-ME02-10 — Viteza citirilor din KBotAdmin (cheia primară, «referit de», lista bazelor)

04.12.2026. **IMPLEMENTAT ȘI COMPILAT (KBotAdmin 0 avertismente; Python `py_compile`). NERULAT: nicio conexiune la server, nicio măsurătoare după schimbare.**

## De ce

Logul din ME02-09 (`_Admin\Logs\apeluri_server.log`, 04.12.2026, un singur apel din fiecare fel, la prima deschidere): pornirea Python + SSH costă ~0,25 s pe apel; `gate` și `reconnect` sunt 0. Timpul se ducea în MariaDB și în loguri:

| Apel | Total | Cauza măsurată |
|---|---|---|
| `db-table` | 7,7 s | cheia primară 4,3 s (join `TABLE_CONSTRAINTS` ↔ `KEY_COLUMN_USAGE`), «referit de» 3,0 s |
| `databases` | 10,1 s | interogarea mărimilor pe `information_schema.TABLES` 5,2 s; ~4,3 s în afara `_rows` (citirea logurilor și/sau interogările `list_unit_databases`, **neatribuit exact**) |

`innodb_stats_on_metadata` = OFF (confirmat de operator), deci statisticile nu se recalculează la fiecare interogare.

## Ce s-a schimbat

- `PYTHON/routes/admin_cli/admin_dbview.py`
  - `_primary_key`: citește din `information_schema.STATISTICS` (`INDEX_NAME='PRIMARY'`, schemă și tabel fixate); `db-table` o scoate din lista de indexuri deja citită (fără interogare în plus).
  - `_referenced_by`: caută pe schema tabelului care referă, nu în toate schemele. Schemele candidate: pentru un tabel de unitate, unitatea însăși și `AVACONT_COMUN`; pentru `AVACONT_COMUN`, ea și toate bazele de unitate. **Presupunere**: din DDL-ul real din 22.09.2026 singurele chei străine între scheme merg de la bazele de unitate spre `AVACONT_COMUN` (Defa*, Furnizori). O cheie între scheme de altă formă nu s-ar mai vedea la «referit de».
  - `_table_row`: citește un singur tabel (cu `TABLE_NAME = %s`, potrivire exactă păstrată în Python), nu statisticile întregii scheme.
- `PYTHON/routes/admin_cli/admin_cli.py`: `databases --no-stats` (fără mărimi și fără numărătoarea erorilor) și verbul nou `databases-stats` (tabele, rânduri, MB, ultima scriere, erori/avertismente 24 h); `_log_counts` cronometrează citirea logurilor (`logs_ms` în linia TIMING).
- `PYTHON/routes/admin_cli/admin_logs.py`: `read_entries(min_mtime)`; `level_counts` nu mai citește fișierele nemodificate în ultimele 24 h (exact: un fișier mai vechi nu poate conține o intrare mai nouă).
- `PYTHON/routes/schema_sync/schema_common.py` și `admin_common.py`: numărătoarea și timpul interogărilor de metadate sunt acum într-un singur loc (`record_query`), inclusiv `query()` (înainte nu intra în `meta`, deci `list_unit_databases` era nemăsurat).
- `KBotAdmin/MainForm.vb` + `Server/Dtos.vb`: la reîncărcare se cere `databases --no-stats` (lista apare imediat); apoi, în fundal, `databases-stats` completează arborele (culori, tooltip) și bara de titlu (`N baze, E erori în ultimele 24 h`; până vin datele, doar `N baze`). O reîncărcare nouă invalidează răspunsul întârziat (`_statsVersion`). Dacă serverul nu cunoaște încă `--no-stats` (fișierele Python nepublicate), clientul citește lista completă ca înainte.
- `KBotAdmin/Logging/CallTimingLog.vb`: afișează și `logs=`.

## Corecție în aceeași zi (04.12.2026, după prima încercare a operatorului)

La prima rulare, apelul `databases-stats` nu s-a terminat în peste 2,5 minute (în log lipsea linia lui) și, fiind sub lacătul comun, a blocat toată aplicația (inclusiv verificarea copiei locale de la pornire). Instanța blocată a rămas în tray; o a doua pornire doar o arată (`SingleInstance`), de unde impresia că «nu se mai conectează». **Cauza lentorii serverului nu este cunoscută** (nu rezultă din cod; ipoteza neconfirmată: un lacăt de metadate sau o tranzacție lungă pe MariaDB).

- `AdminClient.CallSideAsync`: citirea mărimilor merge pe **conexiunea SSH proprie**, în afara lacătului, cu limită de 120 s (`StatsTimeoutSeconds`); după limită conexiunea se închide, aplicația afișează mesajul și restul merge mai departe.
- `CallTimingLog.WriteStart`: o linie `START` la începutul fiecărui apel, ca un apel care nu se termină să se vadă în `apeluri_server.log`.

## INCIDENT 04.12.2026 (~09:50) și retragerea citirii mărimilor

După publicarea în `_Admin`, serverul a devenit nerăspunzător (nici MariaDB, nici VS Code, nici K-BOT; Navicat, deschis dinainte, a răspuns după ~3 minute). `SHOW FULL PROCESSLIST` (lipit de operator) a arătat **interogarea mărimilor din `databases-stats`** (`SELECT TABLE_SCHEMA ... FROM information_schema.TABLES WHERE TABLE_SCHEMA IN (27 de baze)`), pornită de KBotAdmin la 09:45, rulând de 522 s în starea «Opening tables»; alături interogări K-BOT (`VC_Produse`, 104 s «Sending data») și ale operatorului, încetinite. Oprirea ei s-a făcut de mână cu `KILL`. **De ce a durat 522 s când prima dată a durat 5 s, nu se știe.** Închiderea aplicației nu oprește interogarea de pe server.

Lecție: interogarea pe `information_schema.TABLES` cu `TABLE_ROWS`/`DATA_LENGTH` pe toate bazele deschide toate tabelele; pe un server de producție, sub încărcare, poate ține serverul ocupat minute. Exista și înainte în `databases` (la fiecare pornire), nu doar în felia aceasta, dar felia a mutat-o în fundal și a lăsat-o să ruleze nesupravegheată.

Retras în cod (local, fără contact cu serverul):
- `MainForm.vb`: pornirea citește doar `databases --no-stats`; **nicio** citire automată de mărimi sau erori, **fără** revenire la lista completă; bara de titlu arată doar numărul bazelor; tooltipul nu mai afișează zerouri inventate.
- `BackupHeadless.vb`: tot `--no-stats` (înainte `--no-counts`, care păstra interogarea mărimilor).
- Rămân, nefolosite de pornire: verbul `databases-stats`, `AdminClient.CallSideAsync` și `DatabaseStatsResult`. Orice întrebuințare viitoare trebuie să limiteze interogarea (de exemplu o bază odată, la cerere, cu limită de timp pe server).
- Rămân valabile și nu încarcă serverul: cheia primară din `STATISTICS`, «referit de» pe schema tabelului, `_table_row` pe un singur tabel, logul de timpi. Nemăsurate încă.

## Măsurătoare după incident (04.12.2026 10:17, după repornirea serverului și `MemoryMax=2400M` pentru MariaDB, pus de operator)

Primul apel din fiecare fel, după schimbări (înainte → după): `databases` 10130 → **617 ms**; `db-table` (000_DEMO.EF_PrimiteOperatii) 7737 → **1683 ms** (cheia primară dispărută din top; «referit de» 2987 → 1109 ms pe 000_DEMO, 48 ms pe COMUN); `db-tables` 723 → 792 ms (nemodificat); `accounts` 481 ms, `backups` 552 ms. Pornirea Python + SSH rămâne ~0,2 s pe apel. Eșantioane unice (un singur apel din fiecare), pe un server repornit, deci cache-urile erau reci.

Reper pe server (operator, 04.12.2026): 3,8 GB RAM, 2 GB swap; MariaDB omorât de nucleu pentru memorie la 02.12 14:11, 17:55, 19:47 și 03.12 19:58, înainte de incident; `performance_schema` oprit, `table_open_cache` 2000, `table_definition_cache` 400, buffer InnoDB 128 MB. Serverul VS Code rămâne în memorie pe server după închiderea clientului (~0,4–0,9 GB) și s-a oprit de mână.

## Ce rămâne neverificat / de făcut

- **Cele fișiere Python se publică de mână**: `admin_cli.py`, `admin_dbview.py`, `admin_logs.py`, `admin_common.py`, `schema_common.py`. Până atunci KBotAdmin merge pe calea veche.
- Nicio rulare: câștigul așteptat (cheia primară ~4 s → ms, «referit de» ~3 s → sub 1 s, lista bazelor ~0,4 s) este o așteptare, nu o măsurătoare. Se verifică în `apeluri_server.log`.
- `databases-stats` rămâne lent (~5 s mărimi + loguri) și, apelurile mergând unul câte unul, un clic făcut în acest timp așteaptă să se termine. Idei neimplementate: cache scurt pe server, mărimile din `mysql.innodb_table_stats`, apeluri de citire în paralel.
- Neatribuit: cei ~4,3 s ai `databases` din afara `_rows`; noul `logs=` și `meta=` (care include acum `list_unit_databases`) arată la următoarea măsurătoare.
- `BackupHeadless` folosește tot `databases --no-counts` (mărimile rămân în el).
- Vizibil pentru operator: lista bazelor apare fără mărimi, bara de titlu are la început doar numărul bazelor, iar tooltipul se completează după câteva secunde. Ajutorul K-BOT nu are în `HelpContent` o secțiune KBotAdmin verificată aici; de verificat dacă descrie bara de titlu.
- Fără teste (regula «niciodată teste fără cerere»).
