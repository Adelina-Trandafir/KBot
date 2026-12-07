# SLICE-ME02-12 — Cheile din COMUN citite din AVACONT_SURSA, jurnalul apelurilor de tip flux, `Logs` păstrat la publicare

04.12.2026. **IMPLEMENTAT ȘI COMPILAT (KBotAdmin 0 avertismente; Python `py_compile`; `publish-admin.ps1` verificat doar ca sintaxă). NERULAT.**

## De ce

Memoria MariaDB (`/root/mariadb_mem.log`, operator, 04.12.2026, ore UTC): 432 MB la 08:35, **1,74 GB la 08:40** (după pornirea KBotAdmin și copia locală pornită la deschidere, confirmată de operator cu «Da»), **2,43 GB la 08:56** (`db-keys` pe `AVACONT_COMUN`, 6,2 s, 32 de interogări pe cele 27 de baze de unitate), aproape de `MemoryMax=2400M`; la 08:58 operatorul a repornit MariaDB (191 MB). Cauza memoriei din MariaDB (probabil tabele deschise ținute în cache) este o ipoteză, nu o dovadă.

## Ce s-a schimbat

- `PYTHON/routes/admin_cli/admin_dbview.py`: `_referencing_schemas` pentru `AVACONT_COMUN` citește cheile din `AVACONT_SURSA` (șablonul după care merg bazele de unitate), nu din toate bazele de unitate. Operatorul a ales «dintr-una», propunând SURSA. Motiv față de `000_DEMO`: dump-ul din 22.09.2026 arată în SURSA 5 chei spre `AVACONT_COMUN.Furnizori` (`Parteneri__Furnizori`, `Parteneri_Angajamente__Furnizori`, `Parteneri_Beneficiari__Beneficiar/Emitent`, `Parteneri_Conturi__Furnizori`) pe care dump-ul lui `000_DEMO` nu le are. În pagină, legăturile de «referit de» se fac doar cu cheile din baza deschisă (`InLoadedDb`), deci cheile din altă bază apar doar în textul «Referit de»; nicio legătură nu se strică.
- `KBotAdmin/Logging/CallTimingLog.vb` + `Server/AdminClient.vb`: `StreamLinesAsync` (copia locală) și `StreamAsync` (sincronizarea schemei, `CallStreamAsync`) scriu în `apeluri_server.log` o linie `START` și una de final: `total`, `gate`, `ssh`, `lines`, `out`, `exit`, `ok`/`FAIL`. Se scrie doar modulul și primul cuvânt al comenzii, nu și celelalte argumente. Fără partea de server (`TIMING`): pe aceste fluxuri stderr ajunge în același canal ca datele și nu s-a vrut riscul de a încurca copia.
- `publish-admin.ps1`: păstrează folderul `Logs` al `_Admin` (mutat într-un folder temporar și pus la loc). Înainte, o publicare șterga `Logs\apeluri_server.log` și `Logs\backup_profile\` (profilul pe tabel al copiei locale, pierdut astfel azi 04.12.2026).

## Măsurătoare (04.12.2026 11:05, după publicarea Python și KBotAdmin; MariaDB repornit la 10:58 ora locală)

`db-keys` pe `AVACONT_COMUN`: **638 ms** (3 interogări, 178 ms; înainte 6231 ms, 32 interogări), răspuns 10 KB (înainte 150 KB). Memoria MariaDB (`mariadb_mem.log`, UTC): 282 MB la 09:05:39 → 367 MB la 09:06:39, adică aproximativ **+85 MB**, față de +670 MB cu cele 27 de baze. Un eșantion.

## Ce rămâne neverificat / de făcut

- Nerulat: `admin_dbview.py` trebuie publicat pe server; abia apoi `db-keys` pe COMUN citește din SURSA. Nu s-a văzut încă timpul și memoria (se așteaptă ~0,5 s și o creștere mică).
- Presupunere: o bază de unitate care nu a ajuns încă la zi cu șablonul nu va apărea în «Referit de» al tabelelor din COMUN.
- `publish-admin.ps1` nu a fost rulat după schimbare; sintaxa e verificată. Dacă publicarea eșuează la mijloc, `Logs` rămâne în folderul temporar al utilizatorului (`kbotadmin_logs_*`).
- Fără teste (regula «niciodată teste fără cerere»).
