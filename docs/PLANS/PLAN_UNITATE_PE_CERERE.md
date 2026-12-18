# PLAN 0097-20 - unitatea fiecarei cereri a robotului, verificata de server

Cererea operatorului (18.12.2026): robotul sa scrie unde a cerut operatorul, nu unde arata tokenul. 0097-19 a fixat tinta in
aplicatie; aici serverul primeste tinta pe fiecare cerere si o verifica. Cache-ul accesului: **pe durata sesiunii** (decis de
operator, 18.12.2026).

Planul nu tine progresul; progresul e in `state/KBOT_STATUS_0090-0099.md`, linia 0097-20.

## 1. Ce exista (citit in cod)

| Ce | Unde | Fapt |
|----|------|------|
| Unitatea unei cereri | `routes/auth/guard.py` `_resolve` | `g.session = sess`; rutele citesc `g.session.db_name` / `g.session.ctx` (279 de locuri). |
| `switch-unit` | `routes/auth/auth.py` ~410-460 | Verifica `Unitati_Utilizatori` (UN, DC), creeaza un token NOU si il revoca pe cel vechi; contextul = `{DbName, NumeUnitate, CF, Role}`. |
| Revocare | `guard.py` + `account_state.current_version` | Sesiunea nascuta sub o `AuthVersion` veche e revocata la urmatoarea cerere (parola schimbata / resetata de administrator). |
| Cache pe token | `session_store.py` `put_note` / `get_note` (in-memory si Redis) | Perechi `(token, nume) -> valoare` cu TTL. |
| Client | `ApiClient.*.vb` | 84 de locuri pun `Authorization: Bearer _session.Token`; `HttpClient` e primit in constructor (`ApiClient.vb:44`). |
| Tinta robotului | 0097-19 | `WorkScope.Current` = copia sesiunii operatiei din coada (unitatea ei in `DbName`). |

Tabelele (din `MariaDB_Schema/AVACONT_COMUN.sql`, citite): `Unitati_Utilizatori(UN, DC, Rol, LastSS)`, cheie (UN, DC);
`Unitati(DC, NumeUnitate, CF)`; toate `utf8mb3 / utf8mb3_general_ci`.

## 2. Ce aduce si ce NU aduce

- Aduce: orice cerere facuta de o operatie din coada poarta unitatea ei, iar serverul o verifica si lucreaza pe ea; nu mai depinde
  de unitatea tokenului. Si audit (`actiuni.py`) scrie unitatea ceruta.
- NU scoate refuzul din 0097-19 de la schimbarea unitatii: sesiunea FOREXE a robotului (browser, certificat) apartine unitatii si se
  inchide la schimbare, deci o sarcina in asteptare nu ar avea oricum robot pe unitatea veche. Refuzul ramane.

## 3. Proiectul

### Client (KBot.Api / KBot.App)
- Un `DelegatingHandler` pe `HttpClient` (un singur loc, nu cele 84 de cereri): daca `WorkScope.Current` nu e `Nothing`, pune pe
  cerere antetul `X-Unit: <DbName al copiei>`. In afara unei operatii din coada nu pune nimic.
- Handler-ul ruleaza in contextul apelantului (AsyncLocal curge prin `SendAsync`), deci vede copia operatiei.
- Se inregistreaza in `Program.vb` (~474-482), unde se construieste singurul `HttpClient` al aplicatiei: acolo exista deja lantul
  `ServerGateHandler(gate, timeout, New HttpClientHandler())`; noul handler (`UnitHeaderHandler`, in `KBot.Api`, ca `ServerGateHandler`)
  se pune intre ele: `ServerGateHandler(..., UnitHeaderHandler(HttpClientHandler()))`. Citit 18.12.2026; ceilalti `HttpClient` (login cu certificat,
  ANAF, Tray) nu duc cereri catre rutele robotului si ramân neatinsi.

### Server (PYTHON)
- Modul nou `routes/auth/unit_access.py`:
  - `context_for_unit(username, dc)` -> `{DbName, NumeUnitate, CF, Role}` sau `None` (fara acces).
  - ONE interogare, pe `AVACONT_COMUN` (`get_kbot_comun_connection()`), `cursor(dictionary=True)`, citita pe nume:
    ```sql
    SELECT UU.Rol AS Rol, U.NumeUnitate AS NumeUnitate, U.CF AS CF
    FROM Unitati_Utilizatori AS UU
    INNER JOIN Unitati AS U ON U.DC = UU.DC
    WHERE UU.UN = %s AND UU.DC = %s
    ```
    un singur literal, doar `%s`, nicio coloana cu acelasi nume (in orice litera), nicio concatenare.
  - Cache: `STORE.put_note(token, "unit:" + dc, ctx, ttl)` cu TTL lung (24 h, peste idle-ul sesiunii); valoarea = contextul (un
    refuz NU se tine in cache). Fara rand = cerere refuzata, de fiecare data (nimic de invalidat).
  - Revocarea sesiunii (parola) face tokenul necunoscut inainte sa se ajunga la cache; notele ramase expira singure.
- `guard.py` `_resolve`, dupa verificarea `AuthVersion` si inainte de `refuza_restrans`:
  - fara antet `X-Unit` sau antet = unitatea sesiunii: nimic nu se schimba (clientii vechi merg ca pana acum);
  - antet diferit: `ctx = unit_access...`; fara acces -> 403 cu `REASON_CONTEXT_MISMATCH` («Acces interzis pentru aceasta unitate.»)
    si o linie `AUTH_403 ... X-Unit` in log; cu acces -> `g.session = dataclasses.replace(sess, db_name=dc, ctx=ctx)` (COPIE: sesiunea
    din `STORE` nu se atinge), restul gardei (rol restrans, `refuza_restrans`) lucreaza pe rolul UNITATII ceruta;
  - rutele `/api/auth/*` ignora antetul (schimbarea de unitate si perioadele raman pe unitatea tokenului).
- `routes/auth/auth.py` (`switch-unit`, login) NU se modifica: interogarile lui raman cum sunt.

## 4. Reguli SQL (din `PYTHON/CLAUDE.md`, memoria `python-query-conventions`)

- `cursor(dictionary=True)`, citire pe nume, `AS` pe fiecare coloana calculata sau aliasata; nicio citire pozitionala.
- Un statement = un literal (sau o constanta numita), numai `%s`; niciun `%%`; valorile numai ca parametri.
- In ACEEASI lucrare: `PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json` (id nou `sql-` + 24 hex, coordonate, amprentele
  fisierului, `counts`, `applications[].entries`; regulile in `docs/rules/SQL_APLICATII_CATALOG.md`), apoi
  `PYTHON\.venv\Scripts\python.exe tools\SqlLocked\generate.py` (rescrie `KBotAdmin/Json/sql_blocate.json`) si, in WSL pe baza locala,
  `bash tools/SqlReplacements/run.sh` (`sql_inlocuiri.json`, `docs/SQL_INLOCUIRI.md`) - niciodata de mana.
- Interogarea noua nu intra pe lista celor blocate (e pe nume).
- Verificare numai pe baza LOCALA (WSL `Ubuntu-24.04`, `000_DEMO`, copia `/root/kbot/PYTHON`, `config.py` doar acolo): aceleasi
  cereri, aceleasi raspunsuri, orice scriere anulata. Nu ma conectez la serverul real si nu fac deploy.

## 5. Pasi

1. `unit_access.py` + interogarea + cache-ul.
2. `guard.py`: antetul `X-Unit` (copie de sesiune, 403 fara acces, `/api/auth/*` exceptat).
3. Catalogul SQL, `sql_blocate.json`, `sql_inlocuiri.json` / `SQL_INLOCUIRI.md`.
4. Client: `DelegatingHandler` + inregistrarea lui unde se face `HttpClient`.
5. Verificare locala (WSL): fara antet = ca inainte; antet = unitatea sesiunii = ca inainte; antet cu acces = lucreaza pe unitatea
   ceruta, sesiunea din store neschimbata; antet fara acces = 403; antet pe `/api/auth/*` ignorat. Doua unitati si doi utilizatori
   din `000_DEMO` / dump-ul local. Verificari cu `curl`, nu teste scrise (regula operatorului: teste doar la cererea ei).
6. Worklog, status, `_undo/0097-20/`, ajutor (fara schimbare vizibila pentru operator: nimic de scris in ajutor; se noteaza in worklog).
7. Fisierele de pus pe server (lista exacta in worklog): le urci tu; eu nu urc nimic. Aplicatia noua pe server vechi: antetul e
   ignorat, comportamentul ramane cel din 0097-19.

## 6. Presupuneri de confirmat

- Cache pe durata sesiunii (TTL 24 h, deasupra idle-ului de 30 min), legat de `AuthVersion` prin revocarea tokenului (decis).
- `403` si pe sesiunile restranse (`password_change`) raman ca azi: antetul nu le ridica restrictia.
- **Serverul real ruleaza cu Redis** (spus de operator, 18.12.2026). `RedisSessionStore` incarca sesiunea la fiecare cerere (`_load`), deci
  copia din garda e oricum o instanta noua; nota de acces se salveaza ca JSON cu TTL propriu (`kbot:sess:note:<nume>:<token>`) si e vazuta de
  toti workerii. La `revoke` se sterge doar cheia sesiunii: nota ramane pana la TTL, dar tokenul fiind necunoscut, nu se mai ajunge la ea.
  Refacerea de acces (rol schimbat / scos din unitate) se vede la sesiunea urmatoare, nu pe cea in curs (decis: cache pe durata sesiunii).

## 7. Gasit la citire (18.12.2026)

- **Toate rutele de date trec prin garda** si citesc unitatea din `g.session`: ~90 de fisiere cu `g.session`; `g.session.db_name` (de ex. `ddf_edit.py`
  22, `factura_routes.py` 22, `primite_routes.py` 12, `ord_edit.py` 11, ...) si, o data, `g.session.ctx["NumeUnitate"]`
  (`ord_edit.py:968`). Podurile `adechit/kbot_bridge.py` si `vercon/kbot_bridge.py` folosesc `require_session`, deci iau tot unitatea cerutei
  copii. `session.pcname` / `username` (audit) nu se schimba; `id_unitate` nu e citit nicaieri in rute. Fisierele `forexe/*` fara
  `require_session` sunt module ajutatoare, nu rute.
- **Rute care iau baza din cerere, nu din sesiune** (nu sunt atinse de antet): `GET /api/forexe/angajamente`, `POST /api/forexe/angajamente/upsert`
  (`routes/forexe/angajamente.py`: `require_session`, `db_name` din cerere), `routes/forexe/angajament_dump.py` (unealta de diagnostic) si
  `routes/admin.py` (`require_admin`, alta autentificare). Rutele Access (`X-Access-Key`) sunt deprecated si nu se urmaresc.
  **Lipsa pe care o vad: pentru `angajamente` si `angajament_dump`, `db_name` e verificat doar ca FORMA** (`utils/dbname.py`: litere, cifre,
  `_`); nicaieri nu se compara cu unitatile utilizatorului. Un utilizator autentificat poate numi orice unitate. Asta exista dinainte de 0097-20.
- Adechit / portal au propriul antet (`X-Ade-Unit`) si propria sesiune: nu se ating.

## 8. Decis de operator (18.12.2026)

- `GET /api/forexe/angajamente` si `POST /api/forexe/angajamente/upsert`: unitatea vine din `g.session` (cea ceruta prin `X-Unit`, sau cea a
  tokenului); `db_name` din cerere se pastreaza in contract, dar daca e alta unitate decat cea efectiva, raspunsul e **409**. Singurul apelant e
  `ApiClient` din K-BOT (`ApiClient.vb:144` si `:292`), care trimite unitatea sesiunii / a operatiei: nu se strica nimic.
- `routes/forexe/angajament_dump.py` (unealta de diagnostic, `db_name` din cerere): **ramane asa cum e**, neatinsa.
- Rutele Access (`X-Access-Key`) sunt deprecated: nu intra in plan, nu se citesc (`.rgignore` + `CLAUDE.md`).
- Interogarea de acces (`unit_access`) ramane necesara pentru antetul `X-Unit`; nu mai e folosita pe `angajament_dump`.

## 9. Neverificat

- Nimic din plan nu a fost rulat. Verificarea (pasul 5) se face doar pe baza locala (WSL).
