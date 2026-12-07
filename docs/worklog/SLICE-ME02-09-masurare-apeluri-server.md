# SLICE-ME02-09 — Măsurarea timpilor la apelurile KBotAdmin către server

04.12.2026. **IMPLEMENTAT ȘI COMPILAT (KBotAdmin, 0 avertismente; Python `py_compile`). NERULAT: nicio conexiune la server, niciun apel măsurat.**

## Ce s-a cerut și de ce

Operatorul a observat că KBotAdmin aduce datele din MariaDB foarte încet și a cerut să se măsoare înainte de orice schimbare. Din cod, cauzele probabile sunt: fiecare apel pornește un proces Python nou pe server (pornire + importuri) și deschide o conexiune MariaDB nouă; apelurile merg unul câte unul (`_gate`); `db-table` rulează aproximativ 8 interogări pe `information_schema`; `db-rows` reia coloanele și cheia primară la fiecare pagină. **Acestea sunt presupuneri, nu dovezi**: scopul slice-ului este să arate unde se duce timpul.

## Ce s-a schimbat

- `KBotAdmin/Logging/CallTimingLog.vb` (nou) — o linie pe apel în `<AppDir>\Logs\apeluri_server.log`: verbul și doar opțiunile inofensive (`--db`, `--table`, `--offset`, `--limit`, `--mode`, `--state`, `--name`; restul argumentelor nu se scriu, pot conține parole sau SQL), apoi `total`, `gate` (așteptarea lacătului), `reconnect` (reconectarea SSH), `ssh` (comanda cap-coadă), `parse`, `out` (KB primiți) și rezultatul (`ok` / `FAIL`). Urmează partea de server, dacă există.
- `KBotAdmin/Server/AdminClient.vb` — `CallRawAsync` cronometrează fiecare etapă și scrie linia în `Finally`; `CliCommand` primește `KBOT_ADMIN_TIMING=1` doar de aici (apelurile în flux, copiile locale și sincronizarea schemei nu sunt afectate).
- `PYTHON/routes/admin_cli/admin_cli.py` — `_T0` înaintea importurilor grele; `main` cheamă `_run` și, doar dacă `KBOT_ADMIN_TIMING=1`, scrie pe **stderr** o linie `TIMING {json}` (stdout rămâne singurul JSON): `import_ms`, `run_ms`, `total_ms`, `connect_ms` (și numărul conexiunilor), `queries`/`query_ms` (interogările de metadate), cele mai lente 3.
- `PYTHON/routes/admin_cli/admin_common.py` — `TIMING` și măsurarea în `_rows`.
- `PYTHON/routes/schema_sync/schema_common.py` — `TIMING` și măsurarea în `connect` (adăugire fără efect asupra sincronizării schemei).

## Cum se citește linia

`server: import=… connect=…(n) meta=…(n) run=… total=… outside=…` (milisecunde):

- `import` — timpul de la începutul `admin_cli.py` până la `main` (importurile).
- `connect` — conectarea la MariaDB (și câte conexiuni).
- `meta` — interogările de metadate făcute prin `_rows` (și câte). Interogarea paginii de rânduri nu intră aici: ea e în `run` minus `connect` minus `meta`.
- `outside` = `ssh` − `total` al serverului: pornirea interpretorului Python (înainte de `_T0`), execuția SSH, rețeaua și transferul răspunsului.

Fără fișierul de server publicat, linia arată doar partea clientului și nota «no TIMING line».

## Ce rămâne nepublicat / neverificat

- **Cele trei fișiere Python trebuie publicate de mână** (`admin_cli.py`, `admin_common.py`, `schema_common.py`); fără restart Flask, fiind folosite doar de KBotAdmin. Până atunci se măsoară doar partea clientului.
- Nicio rulare: formatul liniei și valorile nu au fost văzute pe un apel real. Mutarea `connect` în `finally` numără și conexiunile eșuate.
- Nu s-a schimbat nimic din ce vede operatorul în interfață, deci nu se atinge ajutorul K-BOT.
- Fără teste (regula «niciodată teste fără cerere»).
